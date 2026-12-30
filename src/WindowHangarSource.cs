using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading;
using System.Threading.Tasks;
using Windows.Graphics.Capture;
using Windows.Graphics.DirectX;
using Windows.Graphics.DirectX.Direct3D11;
using Windows.Graphics.Imaging;
using WinRT;

namespace Clin.FlightAssist;

// An opt-in Windows Graphics Capture session for precisely one foreground game HWND.
// No monitor fallback. No frame or COM object crosses into the WPF dispatcher.
internal sealed class WindowHangarSource : IDisposable
{
    [ComImport,Guid("3628E81B-3CAC-4C60-B7F4-23CE0E0C3356"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IGraphicsCaptureItemInterop
    {
        [PreserveSig] int CreateForWindow(IntPtr hwnd,in Guid iid,out IntPtr item);
    }
    [DllImport("d3d11.dll",ExactSpelling=true)]
    static extern int D3D11CreateDevice(IntPtr adapter,int driver,IntPtr software,uint flags,IntPtr levels,uint count,
        uint sdk,out IntPtr device,IntPtr level,IntPtr context);
    [DllImport("d3d11.dll",ExactSpelling=true)]
    static extern int CreateDirect3D11DeviceFromDXGIDevice(IntPtr dxgi,out IntPtr inspectable);
    [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr hwnd,out uint pid);
    [DllImport("user32.dll")]static extern bool IsIconic(IntPtr hwnd);
    [StructLayout(LayoutKind.Sequential)]struct Rect {public int Left,Top,Right,Bottom;}
    [StructLayout(LayoutKind.Sequential)]struct Origin {public int X,Y;}
    [DllImport("dwmapi.dll")]static extern int DwmGetWindowAttribute(IntPtr hwnd,int attr,out Rect r,int size);
    [DllImport("user32.dll")]static extern bool ClientToScreen(IntPtr hwnd,ref Origin point);
    static GraphicsCaptureItem Item(IntPtr hwnd)
    {
        var interop=GraphicsCaptureItem.As<IGraphicsCaptureItemInterop>();
        Guid iid=new("79C3F95B-31F7-4EC2-A464-632EF5D30760");
        Marshal.ThrowExceptionForHR(interop.CreateForWindow(hwnd,in iid,out var raw));
        try{return GraphicsCaptureItem.FromAbi(raw)??throw new InvalidOperationException();}
        finally{if(raw!=IntPtr.Zero)Marshal.Release(raw);}
    }
    static IDirect3DDevice Device()
    {
        // Hardware device, BGRA support, D3D11_SDK_VERSION.
        Marshal.ThrowExceptionForHR(D3D11CreateDevice(IntPtr.Zero,1,IntPtr.Zero,0x20,IntPtr.Zero,0,7,
            out var device,IntPtr.Zero,IntPtr.Zero));
        IntPtr dxgi=IntPtr.Zero,winrt=IntPtr.Zero;
        try
        {
            Guid iid=new("54EC77FA-1377-44E6-8C32-88FD5F44C84C");
            Marshal.ThrowExceptionForHR(Marshal.QueryInterface(device,ref iid,out dxgi));
            Marshal.ThrowExceptionForHR(CreateDirect3D11DeviceFromDXGIDevice(dxgi,out winrt));
            return MarshalInterface<IDirect3DDevice>.FromAbi(winrt);
        }
        finally
        {
            if(winrt!=IntPtr.Zero)Marshal.Release(winrt);
            if(dxgi!=IntPtr.Zero)Marshal.Release(dxgi);
            Marshal.Release(device);
        }
    }

    readonly IntPtr hwnd;
    readonly uint process;
    readonly int width,height;
    readonly CancellationTokenSource stop=new();
    readonly Task worker;
    internal sealed record Result(long Timestamp,HudLabel? Label,string Status);
    internal volatile Result? Latest;
    internal sealed record Reader(PipLayout Layout);
    internal sealed record Measurement(Reader Owner,PipObservation Reading);
    internal volatile Reader? ReadPips;
    internal volatile Measurement? Measured;
    readonly bool pipsOnly;
    internal volatile string? Error;
    internal volatile bool Denied,BorderRejected;
    internal bool Finished=>worker.IsCompleted;
    internal bool Matches(IntPtr window,int w,int h)=>window==hwnd&&w==width&&h==height&&StillFront();
    bool StillFront()=>hwnd!=IntPtr.Zero&&GetForegroundWindow()==hwnd&&!IsIconic(hwnd)&&
        GetWindowThreadProcessId(hwnd,out var id)!=0&&id==process;
    internal WindowHangarSource(IntPtr window,uint pid,int w,int h,double offset,bool pipsOnly=false,bool omitBorder=false)
    {
        this.pipsOnly=pipsOnly;
        hwnd=window;process=pid;width=w;height=h;
        var token=stop.Token;
        worker=Task.Run(()=>Run(offset,token,omitBorder));
    }
    int disposed;
    public void Dispose()
    {
        if(Interlocked.Exchange(ref disposed,1)!=0)return;
        ReadPips=null;Measured=null;stop.Cancel();
        _=worker.ContinueWith(_=>stop.Dispose(),TaskScheduler.Default);
    }
    async Task Run(double offset,CancellationToken cancel,bool omitBorder)
    {
        byte[]? pixels=null;
        try
        {
            if(cancel.IsCancellationRequested||!StillFront())return;
            using(var game=Process.GetProcessById((int)process))
                if(!game.ProcessName.Equals("StarCitizen",StringComparison.OrdinalIgnoreCase))return;
            if(!GraphicsCaptureSession.IsSupported())throw new NotSupportedException();
            if(cancel.IsCancellationRequested||!StillFront())return;
            var item=Item(hwnd);
            var size=item.Size;
            if(size.Width<320||size.Height<200||(long)size.Width*size.Height>36000000)
                throw new NotSupportedException();
            using var device=Device();
            using var pool=Direct3D11CaptureFramePool.CreateFreeThreaded(device,DirectXPixelFormat.B8G8R8A8UIntNormalized,2,size);
            using var session=pool.CreateCaptureSession(item);
            session.IsCursorCaptureEnabled=false;
#if WINDOWS10_0_22621_0_OR_GREATER
            if(omitBorder&&!pipsOnly&&OperatingSystem.IsWindowsVersionAtLeast(10,0,20348)){
                try{session.IsBorderRequired=false;BorderRejected=session.IsBorderRequired;}
                catch(Exception){BorderRejected=true;}
            }
#else
            BorderRejected=omitBorder;
#endif
            if(cancel.IsCancellationRequested||!StillFront())return;
            session.StartCapture();
            var finder=pipsOnly?null:new AutoHangarFinder();
            Reader? owner=null;
            var filter=new PipStability();
            pixels=new byte[checked(size.Width*size.Height*4)];
            var bytes=pixels.AsBuffer();
            var last=Stopwatch.GetTimestamp();
            long previous=-1;
            while(!cancel.IsCancellationRequested&&StillFront())
            {
                if(Stopwatch.GetElapsedTime(last).TotalSeconds>3)throw new TimeoutException();
                await Task.Delay(pipsOnly?116:76,cancel).ConfigureAwait(false);
                if(cancel.IsCancellationRequested||!StillFront())break;
                using var first=pool.TryGetNextFrame();
                if(first==null)continue;
                using var second=pool.TryGetNextFrame();
                var frame=second??first;
                if(frame.ContentSize.Width!=size.Width||frame.ContentSize.Height!=size.Height)return;
                long stamp=frame.SystemRelativeTime.Ticks;
                if(stamp<=previous)continue;
                previous=stamp;
                long now=Stopwatch.GetTimestamp();
                double age=now/(double)Stopwatch.Frequency-stamp/(double)TimeSpan.TicksPerSecond;
                if(age is < -.05 or >.35)continue;
                long produced=now-(long)(Math.Max(0,age)*Stopwatch.Frequency);
                using(var copy=await SoftwareBitmap.CreateCopyFromSurfaceAsync(frame.Surface))
                {
                    if(cancel.IsCancellationRequested||!StillFront())break;
                    if(copy.PixelWidth!=size.Width||copy.PixelHeight!=size.Height||copy.BitmapPixelFormat!=BitmapPixelFormat.Bgra8)
                        throw new NotSupportedException();
                    copy.CopyToBuffer(bytes);
                }
                int left=0,top=0;
                if(size.Width!=width||size.Height!=height)
                {
                    Origin origin=new();
                    if(!ClientToScreen(hwnd,ref origin)||DwmGetWindowAttribute(hwnd,9,out var bounds,16)!=0||
                        Math.Abs(bounds.Right-bounds.Left-size.Width)>2||Math.Abs(bounds.Bottom-bounds.Top-size.Height)>2)
                        throw new NotSupportedException();
                    left=origin.X-bounds.Left;top=origin.Y-bounds.Top;
                    if(left<0||top<0||left+width>size.Width||top+height>size.Height)throw new NotSupportedException();
                }
                var mark=finder?.Scan(pixels,size.Width,left,top,width,height,stamp/(double)TimeSpan.TicksPerSecond,offset);
                if(cancel.IsCancellationRequested||!StillFront())break;
                var reader=ReadPips;
                if(!ReferenceEquals(owner,reader)){
                    owner=reader;Measured=null;filter=new PipStability();
                }
                if(reader!=null){
                    var found=new PipVision(pixels,size.Width,left,top,width,height).Scan(reader.Layout);
                    if(cancel.IsCancellationRequested||!StillFront())break;
                    if(ReferenceEquals(reader,ReadPips))Measured=new(reader,filter.Push(produced,found));
                }
                last=Stopwatch.GetTimestamp();
                Latest=new(produced,mark,finder?.Status??"");
            }
            GC.KeepAlive(item);
        }
        catch(OperationCanceledException) when(cancel.IsCancellationRequested){}
        catch(UnauthorizedAccessException)
        {
            Denied=true;
            Error="Windows hat die Fensteraufnahme abgelehnt. Nach Klärung „Automatik fortsetzen“ wählen.";
        }
        catch(Exception ex){if(!cancel.IsCancellationRequested)Error=$"Fensteraufnahme nicht verfügbar ({ex.HResult:X8}). Randlosen Modus oder manuelle Auswahl prüfen.";}
        finally{Measured=null;Latest=null;if(pixels!=null)Array.Clear(pixels);}
    }
}

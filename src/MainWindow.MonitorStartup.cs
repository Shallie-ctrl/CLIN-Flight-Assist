using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Controls;
using Forms=System.Windows.Forms;

namespace Clin.FlightAssist;

public partial class MainWindow
{
    private readonly MonitorStartup startScreens=new();
    private readonly Dictionary<string,MonitorStart> openedScreens=new();

    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]
    private struct MonitorDevice
    {
        public uint Size;
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)] public string Name;
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)] public string Description;
        public uint Flags;
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)] public string Id;
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)] public string Key;
    }
    [DllImport("user32.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
    private static extern bool EnumDisplayDevicesW(string name,uint index,ref MonitorDevice device,uint flags);

    private static MonitorTarget TargetOf(Forms.Screen screen)
    {
        // EDD_GET_DEVICE_INTERFACE_NAME. Store only a local digest, never the device path.
        var device=new MonitorDevice{Size=(uint)Marshal.SizeOf<MonitorDevice>()};
        string identity=EnumDisplayDevicesW(screen.DeviceName,0,ref device,1)&&!string.IsNullOrWhiteSpace(device.Id)
            ?Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(device.Id.ToUpperInvariant()))):"";
        return new(screen.DeviceName,identity,screen.Primary,screen.Bounds);
    }
    private MonitorStart? SavedTarget(string key)=>displayPrefs.Monitors?.GetValueOrDefault(key);

    private bool SaveStart(string key,MonitorStart? setting)
    {
        var map=new Dictionary<string,MonitorStart>(displayPrefs.Monitors??new());
        if(setting==null)map.Remove(key);else map[key]=setting;
        var keys=setting==null?displayPrefs.Startup.Where(x=>x!=key):displayPrefs.Startup.Append(key).Distinct();
        if(!SaveDisplayPrefs(displayPrefs with{Startup=keys.ToArray(),Monitors=map}))return false;
        startScreens.Cancel(key);
        Dispatcher.BeginInvoke(new Action(()=>Screens(true)));
        return true;
    }

    private void StartOptions(WrapPanel row,MonitorTarget target)
    {
        var key=target.Key;
        bool selected=displayPrefs.Startup.Contains(key);
        var saved=SavedTarget(key);
        DisplayOption(row,T("Beim Start öffnen","Open at startup"),selected,
            on=>SaveStart(key,on?target.Bind(false):null));
        if(!selected)return;
        if(!target.Accepts(saved))
        {
            row.Children.Add(LabelOps(T("Start pausiert · Zuordnung prüfen","Startup paused · check assignment")));
            Cmd(row,T("Ziel bestätigen","Confirm target"),()=>SaveStart(key,target.Bind(saved?.Windowed==true)));
            return;
        }
        DisplayOption(row,T("Im Fenster starten","Start windowed"),saved?.Windowed==true,
            value=>SaveStart(key,target.Bind(value)));
    }

    private void StartPendingScreens()
    {
        var screens=Forms.Screen.AllScreens;
        foreach(var key in displayPrefs.Startup)
        {
            if(!startScreens.Pending(key)||closing||!displaysOn)continue;
            var screen=screens.FirstOrDefault(x=>x.DeviceName==key);
            var target=screen==null?null:TargetOf(screen);
            var saved=SavedTarget(key);
            if(!startScreens.Ready(key,target,saved)||screen==null||target==null)continue;
            var binding=target.Bind(saved?.Windowed==true);
            if(!string.IsNullOrEmpty(binding.Identity)&&string.IsNullOrEmpty(saved?.Identity))
                SaveStart(key,binding);
            OpenDisplay(screen,!binding.Windowed,expected:target);
        }
    }
}

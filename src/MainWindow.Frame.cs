using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Shell;
using System.Text.Json;
namespace Clin.FlightAssist;
public partial class MainWindow
{
    private static void FrameControls(Panel parent,Window w)
    {
        void Toggle()=>w.WindowState=w.WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized;
        Cmd(parent,"—",()=>w.WindowState=WindowState.Minimized).ToolTip="Minimieren";
        Cmd(parent,"□",Toggle).ToolTip="Maximieren / Wiederherstellen";
        Cmd(parent,"×",w.Close).ToolTip="Schließen und andocken";
    }
    private void FrameTelemetry(Window w)
    {
        w.WindowStyle=WindowStyle.None;
        WindowChrome.SetWindowChrome(w,new WindowChrome{CaptionHeight=0,ResizeBorderThickness=new Thickness(6),
            GlassFrameThickness=new Thickness(0),CornerRadius=new CornerRadius(0),UseAeroCaptionButtons=false});
        var path=Path.Combine(dataDir,"telemetry-window.json");
        try
        {
            if(File.Exists(path)&&JsonSerializer.Deserialize<double[]>(File.ReadAllText(path)) is [var x,var y,var width,var height]
                &&width>=590&&height>=400&&width<32000&&height<32000&&Math.Abs(x)<100000&&Math.Abs(y)<100000)
            {w.Left=x;w.Top=y;w.Width=width;w.Height=height;}
        }catch(Exception e){Log(e.Message);}
        var root=new DockPanel{Background=charcoal,Margin=new Thickness(6)};
        var bar=new DockPanel{Background=charcoal};
        var buttons=new StackPanel{Orientation=Orientation.Horizontal};
        DockPanel.SetDock(buttons,Dock.Right);bar.Children.Add(buttons);FrameControls(buttons,w);
        var title=new TextBlock{Text="Flight Assist   /   "+T("Telemetrie","Telemetry"),Foreground=ivory,
            Background=charcoal,Padding=new Thickness(10),FontWeight=FontWeights.SemiBold};
        title.MouseLeftButtonDown+=(_,e)=>{
            if(e.ClickCount==2)w.WindowState=w.WindowState==WindowState.Normal?WindowState.Maximized:WindowState.Normal;
            else if(e.LeftButton==System.Windows.Input.MouseButtonState.Pressed)w.DragMove();
        };
        bar.Children.Add(title);DockPanel.SetDock(bar,Dock.Top);root.Children.Add(bar);
        root.Children.Add(Deck);w.Content=new Border{Child=root,BorderBrush=bronze,BorderThickness=new Thickness(1)};
        w.Loaded+=(_,_)=>{
            if(GetWindowRect(new WindowInteropHelper(w).Handle,out var r)&&
                !Array.Exists(System.Windows.Forms.Screen.AllScreens,s=>s.WorkingArea.IntersectsWith(new System.Drawing.Rectangle(r.Left,r.Top,80,40))))
            {w.Left=SystemParameters.WorkArea.Left+20;w.Top=SystemParameters.WorkArea.Top+20;}
        };
        w.Closing+=(_,_)=>{
            var b=w.RestoreBounds;
            if(w.WindowState==WindowState.Normal)b=new Rect(w.Left,w.Top,w.ActualWidth,w.ActualHeight);
            try{if(!b.IsEmpty)Atomic(path,JsonSerializer.Serialize(new[]{b.X,b.Y,b.Width,b.Height}));}
            catch(Exception e){Log(e.Message);}
        };
        w.Closed+=(_,_)=>root.Children.Remove(Deck);
    }
}

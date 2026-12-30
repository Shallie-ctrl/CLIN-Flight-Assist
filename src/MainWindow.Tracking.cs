using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;

namespace Clin.FlightAssist;

public partial class MainWindow
{
    const string TrackingPage="https://hangar.flight-assist.invalid/index.html";
    Window? trackingWindow;
    HangarTracking tracking=new();
    readonly CockpitOverlay cockpitOverlay=new();
    Action<string,bool>? overlayMessage;
    string OverlayBlock=>!TrackingAllowed?"Hangar Assist aktivieren und speichern. Privatmodus und Simulation beenden.":
        !hangarOptions.Overlay?"Cockpit-Overlay im Hangar Assist einschalten und speichern.":
        hideAll?"Widgets sind ausgeblendet. Unter Hangar Assist „Widgets einschalten“ drücken.":"";
    void TestCockpit()
    {
        string error=OverlayBlock;
        if(tracking.Sharing||hangar.Active)error="Zuerst die Fensterfreigabe und den aktuellen Anflug beenden.";
        if(error!="")
        {
            hangarNote.Text=error;overlayMessage?.Invoke(error,true);
            if(trackingWindow==null&&!IsVisible){ShowWindow();if(hangarTab!=null)hangarTab.IsSelected=true;}
            return;
        }
        ReleaseWindow();cockpitOverlay.Start(clock.Elapsed.TotalSeconds);SetTrackingInterval();
        trackingState.Visibility=Visibility.Visible;
        trackingState.Text="Overlay-Test bereit · Binnen 45 s zu Star Citizen wechseln. Dort läuft der Test 15 s.";
        overlayMessage?.Invoke(trackingState.Text,false);
    }
    void StopCockpitTest()
    {
        if(!cockpitOverlay.Testing)return;
        cockpitOverlay.Stop();SetTrackingInterval();approachWindow?.Hide();
        trackingState.Text="Overlay-Test beendet.";
        overlayMessage?.Invoke(trackingState.Text,true);
    }
    readonly TextBlock trackingState=new(){Margin=new Thickness(5),Foreground=Brushes.Aquamarine,TextWrapping=TextWrapping.Wrap,
        Text="Fensterfreigabe aus · Die manuelle Peilung ist verfügbar."};
    bool TrackingAllowed=>!closing&&hangarOptions.Enabled&&!demo&&PrivateView.IsChecked!=true;
    void SetTrackingInterval()=>timer.Interval=TimeSpan.FromMilliseconds(cockpitOverlay.Testing?50:IsVisible||tracking.Sharing||autoCapture!=null?100:250);
    void DropTracking(bool wasLive)
    {
        tracking.End();SetTrackingInterval();
        if(wasLive)approachWindow?.Hide();
        trackingState.Text="Fensterfreigabe aus · Die manuelle Peilung ist verfügbar.";
        if(wasLive){if(hangar.Active)EndHangar();hangarNote.Text="Fensterfreigabe beendet.";}
    }
    void CloseTracking(){StopCockpitTest();trackingWindow?.Close();}
    Aim? TrackedPoint(double now)
    {
        if(!tracking.Sharing)return null;
        bool front=GameFront();
        double ratio=front&&GetClientRect(GetForegroundWindow(),out var r)&&r.Right>=320&&r.Bottom>=200?
            (double)r.Right/r.Bottom:0;
        var point=tracking.Current(now,ratio,hangarOptions.Fov,front);
        trackingState.Text=OverlayBlock!=""?OverlayBlock:!front?"Fenster aktiv · Zur Führung ins Spiel wechseln.":
            point==null?"Fenster aktiv · Suche Hangarschrift. Bei Abweichungen Fensterformat prüfen.":
            "Fenster aktiv · Beschriftung erkannt. Ohne Flugdaten wird nur der Bildwinkel angezeigt.";
        return point;
    }
    async void OpenTracking()
    {
        if(!TrackingAllowed){hangarNote.Text="Hangar Assist einschalten und speichern. Simulation und Privatmodus beenden.";return;}
        if(trackingWindow is {} existing)
        {
            if(existing.WindowState==WindowState.Minimized)existing.WindowState=WindowState.Normal;
            existing.Activate();return;
        }
        ReleaseWindow();
        var win=new Window{Title="Flight Assist · Hangarverfolgung",Background=Brushes.Black,
            WindowStartupLocation=WindowStartupLocation.CenterScreen,Width=Math.Min(1060,SystemParameters.WorkArea.Width),
            Height=Math.Min(820,SystemParameters.WorkArea.Height),MinWidth=480,MinHeight=420};
        var web=new WebView2();
        trackingWindow=win;
        var session=tracking=new HangarTracking();
        win.Closed+=(_,_)=>{
            overlayMessage=null;StopCockpitTest();trackingWindow=null;
            DropTracking(session.Sharing);
            win.Content=null;web.Dispose();
        };
        bool Alive()=>trackingWindow==win&&TrackingAllowed;
        try
        {
            web.AllowExternalDrop=false;win.Content=web;win.Show();
            using var page=typeof(MainWindow).Assembly.GetManifestResourceStream("FlightAssist.Tracker.html")
                ??throw new IOException("Die eingebettete Vorschau fehlt.");
            using var reader=new StreamReader(page,System.Text.Encoding.UTF8);
            var html=System.Text.Encoding.UTF8.GetBytes(reader.ReadToEnd().Replace("35/*GuideWidth45*/",
                hangarOptions.GuideWidth.ToString(System.Globalization.CultureInfo.InvariantCulture)));
            var env=await CoreWebView2Environment.CreateAsync(null,Path.Combine(dataDir,"HangarBrowser"));
            if(!Alive())return;
            await web.EnsureCoreWebView2Async(env);
            if(!Alive())return;
            var core=web.CoreWebView2;
            core.Settings.AreDefaultContextMenusEnabled=false;
            core.Settings.AreDevToolsEnabled=false;
            core.Settings.AreHostObjectsAllowed=false;
            core.Settings.AreBrowserAcceleratorKeysEnabled=false;
            core.Settings.IsStatusBarEnabled=false;
            core.Settings.IsWebMessageEnabled=true;
            core.NewWindowRequested+=(_,e)=>e.Handled=true;
            core.DownloadStarting+=(_,e)=>e.Cancel=true;
            core.NavigationStarting+=(_,e)=>{if(!Alive()||e.Uri!=TrackingPage)e.Cancel=true;};
            core.PermissionRequested+=(_,e)=>{
                if(e.PermissionKind!=CoreWebView2PermissionKind.Autoplay)e.State=CoreWebView2PermissionState.Deny;
            };
            // Use the system picker with a fresh user gesture on every capture.
            core.ScreenCaptureStarting+=(_,e)=>{if(!Alive()||core.Source!=TrackingPage||session.Sharing)e.Cancel=true;};
            // Provide one embedded page from a private secure origin, with no external server.
            core.AddWebResourceRequestedFilter("*",CoreWebView2WebResourceContext.All);
            core.WebResourceRequested+=(_,e)=>{
                if(e.Request.Uri.StartsWith("blob:https://hangar.flight-assist.invalid/",StringComparison.Ordinal))return;
                e.Response=e.Request.Uri==TrackingPage&&Alive()?
                    env.CreateWebResourceResponse(new MemoryStream(html,false),200,"OK","Content-Type: text/html; charset=utf-8\r\nCache-Control: no-store"):
                    env.CreateWebResourceResponse(null,403,"Forbidden","");
            };
            overlayMessage=(text,done)=>{
                if(Alive())core.PostWebMessageAsJson(System.Text.Json.JsonSerializer.Serialize(new{kind="overlayStatus",text,done}));
            };
            core.WebMessageReceived+=(_,e)=>{
                if(!Alive()||e.Source!=TrackingPage)return;
                string json=e.WebMessageAsJson;
                if(json=="\"overlay-test\""){TestCockpit();return;}
                if(json=="\"overlay-stop\""){StopCockpitTest();return;}
                bool before=session.Sharing;
                if(!session.Read(json,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),clock.Elapsed.TotalSeconds))
                {
                    if(!before)Dispatcher.BeginInvoke(new Action(()=>{if(Alive())win.Close();}));
                    return;
                }
                if(before&&!session.Sharing)DropTracking(true);
                if(!before&&session.Sharing)
                {
                    autoGate.Release();StopCockpitTest();
                    overlayMessage?.Invoke(OverlayBlock!=""?OverlayBlock:"Mit Alt + Tab ins Spiel wechseln. Ohne Telemetrie erscheint nur die Bildrichtung.",false);
                    hangar.Forget();exercise=null;showRangeUntil=quickIndex=0;
                    StopHangarAudio();SetTrackingInterval();
                    hangarNote.Text="Fenster gewählt · Zurück ins Cockpit. Ein stabiler Treffer startet den Anflug.";
                }
            };
            core.ProcessFailed+=(_,_)=>Dispatcher.BeginInvoke(new Action(()=>{
                if(trackingWindow==win){win.Close();hangarNote.Text="Bildverfolgung unterbrochen. Bitte neu öffnen.";}
            }));
            core.Navigate(TrackingPage);
        }
        catch(Exception ex)
        {
            if(trackingWindow==win){win.Close();hangarNote.Text="Zielverfolgung · WebView2 Runtime prüfen · "+ex.Message;}
        }
    }
}

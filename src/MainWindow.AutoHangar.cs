using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    readonly AutoHangarGate autoGate=new();
    WindowHangarSource? autoCapture;
    HudLabel? autoLabel;
    string detectionText="";
    double nextCapture;
    string captureProblem="";
    readonly TextBlock autoInfo=new(){Margin=new Thickness(5),Foreground=System.Windows.Media.Brushes.Aquamarine,
        TextWrapping=TextWrapping.Wrap};

    void ReleaseWindow()
    {
        autoLabel=null;
        if(autoCapture==null)return;
        autoCapture.Dispose();autoCapture=null;
        tray.Text="Flight Assist";
        SetTrackingInterval();
    }
    void PauseAutomatic()
    {
        if(!hangarOptions.AutoTrack)return;
        bool following=autoGate.Following;
        autoGate.Pause();ReleaseWindow();
        if(following)EndHangar();
        else if(!hangar.Active)approachWindow?.Hide();
        autoInfo.Text="Automatische Verfolgung pausiert · Fortsetzen über diese Seite oder das Tray.";
    }
    void StopAllTracking(){PauseAutomatic();CloseTracking();}
    void ResumeAutomatic()
    {
        if(!hangarOptions.AutoTrack||!hangarOptions.Enabled)
        {
            ShowWindow();if(hangarTab!=null)hangarTab.IsSelected=true;
            hangarNote.Text="Hangar Assist und „Hangar automatisch verfolgen“ einschalten und speichern.";
            return;
        }
        CloseTracking();
        autoGate.Resume();nextCapture=0;captureProblem="";
        autoInfo.Text="Automatik bereit · Ins Spiel wechseln.";
    }
    Aim? AutoPoint(double now,bool noTelemetry,bool menu,FlightSample? pilot)
    {
        autoLabel=null;detectionText="Verbinde Spielfenster";
        trackingState.Visibility=hangarOptions.AutoTrack&&trackingWindow==null&&!cockpitOverlay.Testing?
            Visibility.Collapsed:Visibility.Visible;
        bool busy=trackingWindow!=null||tracking.Sharing||cockpitOverlay.Testing||exercise!=null;
        if(!autoGate.Ready(hangarOptions,TrackingAllowed&&!hideAll,busy,menu,!noTelemetry,pilot))
        {
            ReleaseWindow();
            autoInfo.Text=!hangarOptions.AutoTrack?"":autoGate.Paused?"Automatik pausiert · Über „Automatik fortsetzen“ wieder aktivieren.":
                busy?"Automatik wartet auf das Ende der Vorschau, Übung oder manuellen Auswahl.":
                hideAll?"Automatik pausiert · Widgets einschalten.":noTelemetry&&autoGate.HadFeed?
                "Automatik wartet auf die Telemetrie. Für reinen Bildbetrieb „Automatik fortsetzen“ wählen.":
                "Automatik wartet auf einen Flug im Pilotensitz.";
            return null;
        }
        var game=GetForegroundWindow();
        if(game==IntPtr.Zero||!GameFront()||GetForegroundWindow()!=game||!GetClientRect(game,out var b)||
            b.Right<320||b.Bottom<200||GetWindowThreadProcessId(game,out var pid)==0)
        {
            ReleaseWindow();
            autoInfo.Text=captureProblem!=""?captureProblem:"Automatik bereit · Warte auf Star Citizen im Vordergrund.";
            return null;
        }
        if(autoCapture!=null&&(!autoCapture.Matches(game,b.Right,b.Bottom)||autoCapture.Finished))
        {
            string? error=autoCapture.Error;
            bool autoDenied=autoCapture.Denied;
            ReleaseWindow();
            if(error!=null)
            {
                captureProblem=error;
                if(autoDenied)MeterDenied();
                nextCapture=autoDenied?double.PositiveInfinity:now+12;
            }
            else nextCapture=now+.25;
        }
        if(autoCapture==null)
        {
            if(now<nextCapture){autoInfo.Text=captureProblem;return null;}
            ReleaseMeterWindow();
            autoCapture=new(game,pid,b.Right,b.Bottom,hangarOptions.AutoOffset/100d,omitBorder:omitHangarBorder);
            tray.Text="Flight Assist · Automatische Hangarsuche aktiv";
            SetTrackingInterval();
        }
        var result=autoCapture.Latest;
        if(result==null){autoInfo.Text="Automatik · Verbinde Spielfenster …";return null;}
        captureProblem="";
        autoLabel=AutoHangarGate.Fresh(result.Label,Stopwatch.GetElapsedTime(result.Timestamp).TotalSeconds,
            autoCapture.Matches(game,b.Right,b.Bottom));
        detectionText=autoLabel.HasValue||result.Label==null&&Stopwatch.GetElapsedTime(result.Timestamp).TotalSeconds<.4?
            result.Status:"Warte auf aktuelles Bild";
        autoInfo.Text="Automatik · "+detectionText+(autoCapture.BorderRejected?" · Windows behält den Rahmen":"");
        if(autoLabel is not {} a)return null;
        return Aim.FromImage(a.X,a.Y,(double)b.Right/b.Bottom,hangarOptions.Fov,null);
    }
}

using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Interop;
using System.Windows.Threading;
using Sc.Game.Telemetry.V1;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    readonly HangarAssist hangar=new();
    readonly LandingWatch landingWatch=new();
    HangarView? presentedHangar;
    HangarOptions hangarOptions=new();
    string HangarFile=>Path.Combine(dataDir,"hangar-v1.json");
    readonly HangarCanvas approachBoard=new(),approachHud=new(true);
    readonly TextBlock hangarStatus=new(){Foreground=Brushes.Aquamarine,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(5)},
        hangarNote=new(){Foreground=Brushes.Wheat,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(5)};
    Window? approachWindow;
    TabItem? hangarTab;
    bool hangarGrant,hangarBad,hangarFault;
    TextBlock? assignedProfiles;
    string? hangarPlayer;
    ulong hangarSeq;
    double hangarHeading=double.NaN;
    readonly InputButtons approachKeys=new();
    OpsConfig approachBindings=new();
    readonly DispatcherTimer approachTimer=new(){Interval=TimeSpan.FromMilliseconds(35)};
    readonly TextBox sightRange=new(){Width=88,Margin=new Thickness(4),MaxLength=6},sightYaw=new(){Width=64,Margin=new Thickness(4),Text="0",MaxLength=7},
        sightPitch=new(){Width=64,Margin=new Thickness(4),Text="0",MaxLength=7};
    readonly int[] quickDistances={0,50,100,200,500,1000,2000,5000,10000};
    int quickIndex;
    double showRangeUntil;
    HangarDrill? exercise;
    bool playingExercise;
    WrapPanel? steering27;
    double exerciseTime;
    Action? clearHangarPhoto;
    [DllImport("user32.dll")]static extern bool GetClientRect(IntPtr h,out BoundsPx r);
    [StructLayout(LayoutKind.Sequential)]struct HangarOrigin{public int X,Y;}
    [DllImport("user32.dll")]static extern bool ClientToScreen(IntPtr h,ref HangarOrigin p);
    static OpsConfig Bindings27(HangarOptions o)
    {
        var c=new OpsConfig{Tastatur=true,Joystick=true,Bestätigen=o.Mark,Abbrechen=o.Cancel,
            Abläufe=new(){new Procedure{Taste=o.Range}}};
        InputButtons.Validate(c);return c;
    }
    void BindHangar()
    {
        approachTimer.Stop();approachKeys.Reset();approachBindings=Bindings27(hangarOptions);
        if(hangarOptions.Enabled&&hangarOptions.Mark+hangarOptions.Cancel+hangarOptions.Range!="")approachTimer.Start();
    }
    void SaveHangar(HangarOptions next)
    {
        var raw=JsonSerializer.Serialize(next);
        HangarOptions.Parse(raw);Bindings27(next);
        if(hangarBad&&File.Exists(HangarFile))File.Copy(HangarFile,HangarFile+"."+Guid.NewGuid().ToString("N")+".bak");
        Atomic(HangarFile,raw);hangarBad=false;
        if(next.Fov!=hangarOptions.Fov)clearHangarPhoto?.Invoke();
        if(!next.Enabled||next.Estimate!=hangarOptions.Estimate||next.Fov!=hangarOptions.Fov)EndHangar();
        if(next.AutoTrack!=hangarOptions.AutoTrack||next.AutoOffset!=hangarOptions.AutoOffset||!next.Enabled)
        {
            if(autoGate.Following)EndHangar();
            ReleaseWindow();autoGate.Resume();nextCapture=0;captureProblem="";
        }
        hangarOptions=next;BindHangar();
        if(!next.Announce)StopHangarAudio();
        if(!next.Overlay){StopCockpitTest();approachWindow?.Hide();}
        if(!next.Enabled){CloseTracking();clearHangarPhoto?.Invoke();exercise=null;approachBoard.Show(null);if(steering27!=null)steering27.Visibility=Visibility.Collapsed;}
        hangarNote.Text=next.Enabled?"Gespeichert · Das Bremsprofil gilt ab dem nächsten Anflug.":"Hangar Assist ist aus.";
    }
    void StopHangarAudio()
    {
        backlog.RemoveAll(b=>HangarCalls.Is(b.Call.Key));
        if(liveAudio&&HangarCalls.Is(speakingKey))StopSpeech();
        if(HangarCalls.Is(signalKey))StopSignal();
    }
    void EndHangar(bool cancel=false)
    {
        presentedHangar=null;landingWatch.Reset(cancel);
        autoGate.Release();ReleaseWindow();StopCockpitTest();hangar.Stop();hangarGrant=false;
        if(tracking.Sharing)CloseTracking();
        quickIndex=0;showRangeUntil=0;approachWindow?.Hide();
        StopHangarAudio();approachBoard.Show(null);
    }
    void CloseHangar()
    {
        approachTimer.Stop();ReleaseWindow();CloseTracking();EndHangar();approachWindow?.Close();approachWindow=null;clearHangarPhoto?.Invoke();
    }
    bool StartHangar()
    {
        if(PrivateView.IsChecked==true||demo||!hangarOptions.Enabled)return false;
        lock(gate)
        {
            if(status!="Verbunden"||clock.Elapsed.TotalSeconds-received>=1.5||
               operationPacket?.Actor?.State?.Locomotion!=ActorLocomotionState.Seated||
               !hangar.Begin(latest,hangarOptions,clock.Elapsed.TotalSeconds,false))return false;
            hangarHeading=operationPacket.Vehicle?.State?.Flight?.Instruments?.Heading??double.NaN;
            hangarPlayer=operationPacket.Actor.State.PlayerName;hangarSeq=sequence;
        }
        exercise=null;StopHangarAudio();hangarNote.Text="Anflug aktiv · Ziel bei Bedarf neu peilen.";return true;
    }
    void Sight(Aim a)
    {
        if(PrivateView.IsChecked==true||demo||!hangarOptions.Enabled)throw new IOException("Hangar Assist ist inaktiv.");
        if(tracking.Sharing)throw new IOException("Für die manuelle Peilung zuerst die Zielverfolgung beenden.");
        if(!a.Valid)throw new IOException("Winkel oder Distanz außerhalb des Bereichs.");
        if(!hangar.Active&&!StartHangar())throw new IOException("Assist aktivieren und im Pilotensitz abheben. Aktuelle Live-Daten erforderlich.");
        lock(gate)
        {
            if(clock.Elapsed.TotalSeconds-received>=.55||!HangarAssist.CanStart(latest)||latest?.ShipClass!=hangar.Model)
                throw new IOException("Keine frischen Flugdaten für die Peilung.");
            hangarHeading=operationPacket?.Vehicle?.State?.Flight?.Instruments?.Heading??double.NaN;
        }
        if(!hangar.SetMark(a,hangarHeading,clock.Elapsed.TotalSeconds))throw new IOException("Kein gültiger Kompasskurs.");
        if(hangarOptions.AutoTrack){autoGate.Pause();ReleaseWindow();StopHangarAudio();}
        showRangeUntil=0;quickIndex=0;
        hangarNote.Text=a.Range!=null&&!hangarOptions.Estimate?
            "Peilung übernommen · Ohne Streckenschätzung entfällt die Distanz im Flug.":
            "Peilung übernommen · Nach Versatz oder Drehung des Blicks neu markieren.";
    }
    void PollHangar()
    {
        if(closing||PrivateView.IsChecked==true||demo)return;
        var key=approachKeys.Poll(approachBindings,clock.Elapsed.TotalMilliseconds);
        if(key==null)return;
        if(key==hangarOptions.Cancel){PauseAutomatic();EndHangar(true);return;}
        if(tracking.Sharing)return;
        if(key==hangarOptions.Range)
        {
            if(!hangar.Active&&!StartHangar())return;
            quickIndex=(quickIndex+1)%quickDistances.Length;showRangeUntil=clock.Elapsed.TotalSeconds+8;return;
        }
        if(key==hangarOptions.Mark)
        {
            int m=clock.Elapsed.TotalSeconds<showRangeUntil?quickDistances[quickIndex]:0;
            Sight(new Aim(0,0,m>0?m:null));
        }
    }
    void FloatingHangar(HangarView? view,FlightSample? s,double? radar,double now,Aim? point,bool imageAllowed)
    {
        if(view==null&&!tracking.Sharing&&autoLabel==null&&!cockpitOverlay.Testing){approachWindow?.Hide();return;}
        IntPtr game=GetForegroundWindow();HangarOrigin p=new();BoundsPx b=default;
        bool front=GameFront()&&game==GetForegroundWindow()&&GetClientRect(game,out b)&&ClientToScreen(game,ref p)&&b.Right>=320&&b.Bottom>=200;
        bool testing=cockpitOverlay.Testing;
        var layer=cockpitOverlay.Render(now,front,front?(double)b.Right/b.Bottom:0,hangarOptions,hideAll,
            tracking.Sharing||autoLabel!=null,view,point,tracking.Sharing?tracking.Label:autoLabel,imageAllowed);
        if(testing&&!cockpitOverlay.Testing)
        {
            SetTrackingInterval();trackingState.Text="Overlay-Test beendet.";
            overlayMessage?.Invoke(trackingState.Text,true);
        }
        if(layer==null||!front||game!=GetForegroundWindow()){approachWindow?.Hide();return;}
        if(approachWindow==null)
        {
            var w=new Window{Topmost=true,ShowInTaskbar=false,ShowActivated=false,WindowStyle=WindowStyle.None,
                ResizeMode=ResizeMode.NoResize,AllowsTransparency=true,Background=Brushes.Transparent,Content=approachHud,
                Width=360,Height=240,Left=-30000,Top=-30000,Focusable=false};
            w.SourceInitialized+=(_,_)=>{var h=new WindowInteropHelper(w).Handle;PanelSet(h,-20,PanelGet(h,-20)|0x20|0x08000000|0x80);};
            w.Closed+=(_,_)=>{w.Content=null;approachWindow=null;};
            approachWindow=w;
        }
        var win=approachWindow;
        approachHud.Show(layer.Guide,s?.Speed??0,s?.Vertical??0,s?.Gear??0,radar,layer.Label,layer.ImageOnly);
        if(!win.IsVisible)win.Show();
        var handle=new WindowInteropHelper(win).Handle;
        if(!GetWindowRect(handle,out var actual)||actual.Left!=p.X||actual.Top!=p.Y||actual.Right-p.X!=b.Right||actual.Bottom-p.Y!=b.Bottom)
            SetWindowPos(handle,new IntPtr(-1),p.X,p.Y,b.Right,b.Bottom,0x10);
    }
    void HangarTick(FlightSample? sample,TelemetryStreamResponse? packet,double now,ulong seq)
    {
        try
        {
            presentedHangar=null;
            bool hidden=PrivateView.IsChecked==true;
            bool page=hangarTab?.IsSelected==true&&IsVisible&&WindowState!=WindowState.Minimized;
            if(hidden){clearHangarPhoto?.Invoke();exercise=null;if(assignedProfiles!=null)assignedProfiles.Text="";approachBoard.Show(null);}
            if(!hangarOptions.Enabled||hidden||demo||closing)
            {
                landingWatch.Reset();ReleaseWindow();autoInfo.Text="";CloseTracking();
                if(exercise!=null){exercise=null;approachBoard.Show(null);}
                if(steering27!=null)steering27.Visibility=Visibility.Collapsed;
                if(hangar.Active||HangarCalls.Is(signalKey)||liveAudio&&HangarCalls.Is(speakingKey))EndHangar();
                hangarGrant=false;
                if(page)hangarStatus.Text=hidden?"Privatmodus":demo?"Simulation · Anflug aus":"Deaktiviert · Oben einschalten und speichern.";
                return;
            }
            bool noTelemetry=sample==null;
            var actor=packet?.Actor?.State;
            if(actor?.Locomotion!=ActorLocomotionState.Seated||packet?.Vehicle?.State?.Flight?.Instruments==null)sample=null;
            if(hangar.Active&&(sample==null||seq<hangarSeq||actor?.PlayerName!=hangarPlayer||sample.ShipClass!=hangar.Model))
                EndHangar();
            // Use the very same frame and timestamp as Tick. A second clock read here
            // would make the first interval negative and immediately cancel the approach.
            var native=AutoPoint(now,noTelemetry,packet?.Game?.MenuOpen==true,sample);
            var fix=tracking.Sharing?TrackedPoint(now):native;
            bool optical=tracking.Sharing||native!=null||autoGate.Following;
            bool startAtc=hangarGrant&&hangarOptions.Automatic;
            if((startAtc||fix.HasValue)&&!hangar.Active&&hangar.Begin(sample,hangarOptions,now,startAtc))
            {
                hangarPlayer=actor?.PlayerName;exercise=null;StopHangarAudio();
                hangarNote.Text=optical?"Optische Führung · Hangarzuweisung und Tor selbst prüfen.":
                    "Freigabe erkannt · Marker anvisieren und Peilung setzen.";
            }
            if(native!=null&&hangar.Active&&!autoGate.Following)
            {
                autoGate.Acquire();hangar.Forget();showRangeUntil=0;quickIndex=0;StopHangarAudio();
            }
            bool updated=seq!=hangarSeq||hangar.View==null||optical;
            hangarGrant=false;hangarSeq=seq;hangarHeading=packet?.Vehicle?.State?.Flight?.Instruments?.Heading??double.NaN;
            if(hangar.Active&&updated)
            {
                var prior=hangar.View;
                hangar.Tick(sample,hangarOptions,hangarHeading,now,greetings.Callsign,optical,fix);
                if(optical&&prior?.Yaw is double oldBearing&&
                    (fix==null||Math.Abs(fix.Value.Yaw)<4||Math.Sign(fix.Value.Yaw)!=Math.Sign(oldBearing)))
                {
                    static bool Direction(string key)=>key is "ops.Hangar.left" or "ops.Hangar.right";
                    backlog.RemoveAll(b=>Direction(b.Call.Key));
                    if(liveAudio&&Direction(speakingKey))StopSpeech();
                    if(Direction(signalKey))StopSignal();
                }
                if(!hangar.Active){
                    autoGate.Release();ReleaseWindow();
                    if(tracking.Sharing)CloseTracking();
                    StopHangarAudio();quickIndex=0;showRangeUntil=0;
                    hangarNote.Text=sample?.Landed==true?"Bodenkontakt · Anflug beendet.":"Anflug beendet.";
                }
                if(hangar.Grade is {} grade&&reviewOptions.Record&&sample!=null)
                {lock(gate)review.AddHangar(grade,now,sample.ShipClass);refreshReview?.Invoke();}
                if(prefs.Enabled)foreach(var a in hangar.Calls)Enqueue(a,epoch,now,false);
            }
            var view=hangar.View;
            if(view is {Yaw:null}&&!tracking.Sharing){
                if(!hangarOptions.AutoTrack||autoGate.Paused)
                    view=view with{Mode=autoGate.Paused?"AUTOMATIK PAUSIERT":"AUTOMATIK AUS",Cue="Manuell anvisieren"};
                else if(autoCapture==null)
                    view=view with{Mode="AUTOMATIK",Cue=captureProblem==""?"Warte auf Spielfenster":"Aufnahme prüfen · Hangar Assist"};
                else
                    view=view with{Mode="AUTOMATIK",Cue=detectionText};
            }
            if(view!=null&&now<showRangeUntil)view=view with{Mode="VORWAHL",Cue=(quickIndex==0?"Nur Peilung":quickDistances[quickIndex]+" m")+" · Markiertaste drücken",Meters=null};
            if(now>=showRangeUntil)quickIndex=0;
            double? radar=sample!=null&&FlightValidity.Radar(sample.Radar,sample.Data?.Quantum??0)?sample.Radar:null;
            view=landingWatch.Update(hangarOptions,exercise==null&&!cockpitOverlay.Testing?sample:null,actor?.PlayerName,seq,now,view);
            if(view?.Mode=="LANDEANFLUG"&&autoCapture!=null)view=view with{Cue=detectionText};
            presentedHangar=view;
            if(steering27!=null)steering27.Visibility=exercise==null?Visibility.Collapsed:Visibility.Visible;
            if(!page)playingExercise=false;
            else if(exercise is {} run)
            {
                if(playingExercise)run.Step(now-exerciseTime);
                exerciseTime=now;
                var test=HangarAssist.Build(hangarOptions,hangarOptions.Profile,Math.Sqrt(run.Speed*run.Speed+run.Sink*run.Sink),run.Gear?3:1,run.Target,true);
                approachBoard.Show(test,Math.Sqrt(run.Speed*run.Speed+run.Sink*run.Sink),-run.Sink,run.Gear?3:1,Math.Max(0,run.Down));
                hangarStatus.Text=run.Finished?"Übung beendet · "+run.Result:("ÜBUNG · "+(playingExercise?"Läuft":"Pause")+" · "+test.Cue+" · "+HangarView.Dist(test.Meters));
            }
            else
            {
                approachBoard.Show(view,sample?.Speed??0,sample?.Vertical??0,sample?.Gear??0,radar);
                hangarStatus.Text=view!=null?(view.Mode=="LANDEANFLUG"?"Flugdaten · ":hangar.FromAtc?"ATC · ":optical?"Bild · ":"Manuell · ")+view.Summary:
                    hangarOptions.AutoTrack&&!tracking.Sharing?"Automatik · "+(autoGate.Paused?"Pausiert":noTelemetry?"Bildbetrieb":"Flugdaten verbunden"):
                    !HangarAssist.CanStart(sample)?"Warte auf Flug im Pilotensitz · Übung ist verfügbar.":
                    tracking.Sharing?"Fenster aktiv · Warte auf sichtbare Hangarschrift im Spiel.":
                    !hangarOptions.Automatic?"Bereit für manuellen Start":!ops.Enabled||!ops.ATC||!ops.LogLesen?
                    "Für Automatik im Bordcomputer Game.log und ATC einschalten.":"Warte auf neue Hangarfreigabe · "+logTail.State;
            }
            FloatingHangar(view,sample,radar,now,fix,noTelemetry&&packet?.Game?.MenuOpen!=true);
        }
        catch(Exception e)
        {
            ReleaseWindow();EndHangar();
            if(!hangarFault){Log("Hangar Assist · "+e.Message);hangarFault=true;}
        }
    }
    void HangarTry(Action action)
    {
        try{action();}catch(Exception e){hangarNote.Text=e.Message;}
    }
    static TextBox Entry27(Panel row,string label,string value)
    {
        Info23(row,label);var field=new TextBox{Text=value,Width=114,MaxLength=40,Margin=new Thickness(4)};
        row.Children.Add(field);return field;
    }
    static double Number27(TextBox field)
    {
        if(!double.TryParse(field.Text.Replace(',','.'),NumberStyles.Float,CultureInfo.InvariantCulture,out double n)||!double.IsFinite(n))
            throw new IOException("Bitte eine gültige Zahl eintragen.");
        return n;
    }
    TabItem HangarPage()
    {
        try{if(File.Exists(HangarFile))hangarOptions=HangarOptions.Parse(File.ReadAllText(HangarFile));BindHangar();}
        catch{hangarBad=true;hangarOptions=new();hangarNote.Text="Hangarprofil unlesbar. Beim Speichern wird eine Sicherung angelegt.";}
        approachTimer.Tick+=(_,_)=>HangarTry(PollHangar);
        var body=new StackPanel{Margin=new Thickness(10)};
        hangarTab=Page("Hangar Assist",body);
        var main=Section(body,"01   Hangar Assist    /    Anflug");
        var switches=Band(main);
        var draft=hangarOptions;
        Option(switches,"Hangar Assist aktiv",draft.Enabled,v=>draft=draft with{Enabled=v});
        Option(switches,"Hangar automatisch verfolgen",draft.AutoTrack,v=>draft=draft with{AutoTrack=v});
        Option(switches,"Automatisch nach ATC",draft.Automatic,v=>draft=draft with{Automatic=v});
        Option(switches,"Landeansicht nach Flugdaten",draft.LandingWatch,v=>draft=draft with{LandingWatch=v});
        Option(switches,"Cockpit-Overlay",draft.Overlay,v=>draft=draft with{Overlay=v});
        Option(switches,"Ansagen und Warntöne",draft.Announce,v=>draft=draft with{Announce=v});
        Option(switches,"Auf Displays umschalten",draft.Devices,v=>draft=draft with{Devices=v});
        Info23(main,"Die Landeansicht öffnet, wenn du im Flug das Fahrwerk ausfährst oder unter 600 m Radarhöhe langsam sinkst. Eine Peilung erscheint erst mit einem Ziel.");
        var actions=Band(main);
        Action save=()=>{};
        Cmd(actions,"Einstellungen speichern",()=>save());
        Cmd(actions,"Anflug starten",()=>{if(hangar.Active){hangarNote.Text="Anflug läuft bereits.";return;}if(!StartHangar())hangarNote.Text="Aktivieren, speichern und mit Live-Telemetrie abheben.";});
        Cmd(actions,"Anflug beenden",()=>{exercise=null;PauseAutomatic();EndHangar(true);hangarNote.Text="Beendet";});
        var trackingActions=Band(main);
        Cmd(trackingActions,"Zielverfolgung öffnen",OpenTracking);
        Cmd(trackingActions,"Overlay testen · 15 s",TestCockpit);
        Cmd(trackingActions,"Zielverfolgung beenden",StopAllTracking);
        Cmd(trackingActions,"Automatik fortsetzen",ResumeAutomatic);
        var enableWidgets=Cmd(trackingActions,"Widgets einschalten",()=>SetWidgets(true));
        enableWidgets.Visibility=hideAll?Visibility.Visible:Visibility.Collapsed;
        trackingActions.IsVisibleChanged+=(_,_)=>enableWidgets.Visibility=hideAll?Visibility.Visible:Visibility.Collapsed;
        widgetMenu.CheckedChanged+=(_,_)=>enableWidgets.Visibility=hideAll?Visibility.Visible:Visibility.Collapsed;
        main.Children.Add(autoInfo);
        CaptureBorderOptions(main);
        main.Children.Add(trackingState);
        Info23(main,"Einmal „Hangar automatisch verfolgen“ aktivieren und speichern. Die Automatik sucht im HUD nach „HANGAR“, auch in blauen XL-Markern. Der Spielername wird nicht gelesen. Markierung und Tor selbst prüfen. Die App wertet danach das aktive Star-Citizen-Fenster lokal aus, auch nach einem Neustart. Keine Bilder werden gespeichert. Beim Fensterwechsel pausiert sie. „Zielverfolgung öffnen“ ist nur für Vorschau und manuelle Auswahl nötig.");
        main.Children.Add(hangarNote);main.Children.Add(hangarStatus);
        approachBoard.Height=288;approachBoard.Margin=new Thickness(5);main.Children.Add(approachBoard);Drill27(main);
        Info23(main,"ATC meldet die Freigabe. Wähle die optische oder die manuelle Peilung. Der Korridor zeigt die geschätzte Sichtlinie. Hindernisse und Toröffnung immer selbst prüfen.");
        var sight=Section(body,"02   Ziel manuell markieren    /    Cockpit gerade ausrichten");
        Info23(sight,"Bei zentriertem Marker beide Winkel auf 0 lassen. Positive Werte bedeuten rechts und unten. Entfernung vom HUD optional eintragen. Im Flug geht das auch per Taste.");
        var angles=Band(sight);
        Info23(angles,"Rechts °");angles.Children.Add(sightYaw);Info23(angles,"Abwärts °");angles.Children.Add(sightPitch);
        Info23(angles,"Distanz m");angles.Children.Add(sightRange);
        Cmd(angles,"Peilung setzen",()=>HangarTry(()=>Sight(new Aim(Number27(sightYaw),Number27(sightPitch),
            string.IsNullOrWhiteSpace(sightRange.Text)?null:Number27(sightRange)))));
        Cmd(angles,"Ziel lösen",()=>{StopAllTracking();hangar.Forget();sightRange.Clear();sightYaw.Text=sightPitch.Text="0";});
        Option(sight,"Strecke schätzen · nur bei gekoppeltem Vorwärtsflug ohne seitliche Drift",draft.Estimate,v=>draft=draft with{Estimate=v});
        Info23(sight,"Die Peilung verfällt nach 45 s. Ohne Streckenschätzung werden bei Bewegung nur Kursabweichungen gezeigt. Bei Rückwärtsflug, Rollen, Versatz und nach Kurven neu peilen.");
        Photo27(sight);
        var config=Section(body,"03   Anzeige und Bremsprofil");
        var styles=Band(config);
        Choices(styles,new[]{"Rahmen","Trichter"},draft.Funnel?1:0,n=>draft=draft with{Funnel=n==1});
        Choices(styles,new[]{"Türkis","Blau","Violett","Weiß"},draft.Palette,n=>draft=draft with{Palette=n});
        Option(styles,"Nachtmodus",draft.Night,v=>draft=draft with{Night=v});
        Option(styles,"Draufsicht",draft.Plan,v=>draft=draft with{Plan=v});
        var scales=Band(config);
        var opacity=Dial23(scales,"Deckkraft %",20,100,draft.Opacity,1);
        var guideWidth=Dial23(scales,"Linienstärke %",20,100,draft.GuideWidth,5);
        Info23(config,"35 % für feine Führungslinien, 100 % für die bisherige Stärke. Speichern und mit „Overlay testen · 15 s“ im Spiel prüfen.");
        var shift=Dial23(scales,"Auto · Versatz in % der Schrifthöhe",0,400,draft.AutoOffset,25);
        var fov=Dial23(scales,"Sichtfeld horizontal °",45,150,draft.Fov);
        Info23(config,"R = rechts, V = vorwärts, U = unter dir. Angaben in Metern zur geschätzten Marke. Grün gilt für Landetempo, Gelb bis Rot für Überschreitungen. Die Bremswerte sind einstellbare Richtwerte.");
        var modelRow=Band(config);
        Info23(modelRow,"Standardprofil");
        Choices(modelRow,HangarOptions.Names,draft.Profile,n=>draft=draft with{Profile=n});
        var ship=assignedProfiles=Info23(config,"");
        var assign=Band(config);
        var choice=Choices(assign,HangarOptions.Names,draft.Profile,_=>{});
        void Assign(bool remove)
        {
            var id=latest?.ShipClass;
            if(string.IsNullOrWhiteSpace(id)||demo||PrivateView.IsChecked==true||latest?.Data?.Pilot!=true||clock.Elapsed.TotalSeconds-received>=1.5)
                throw new IOException("Aktuellen Pilotensitz prüfen.");
            var list=new Dictionary<string,int>(draft.Models??new());
            if(remove)list.Remove(id);else list[id]=choice.SelectedIndex;
            draft=draft with{Models=list};ship.Text=id+" · "+(remove?"Standard":HangarOptions.Names[choice.SelectedIndex])+" vorgemerkt. Einstellungen speichern.";
        }
        Cmd(assign,"Aktuellem Schiff zuordnen",()=>HangarTry(()=>Assign(false)));
        Cmd(assign,"Zuordnung lösen",()=>HangarTry(()=>Assign(true)));
        Cmd(assign,"Profile anzeigen",()=>ship.Text=PrivateView.IsChecked==true?"Privatmodus":string.Join("\n",draft.Models?.Select(i=>i.Key+"   ·   "+HangarOptions.Names[i.Value])??Array.Empty<string>()));
        var keys=Section(body,"04   Tastatur und Joystick    /    nur bei aktivem Spiel");
        Info23(keys,"Eine freie Taste je Funktion, etwa J2:B4 oder Ctrl+F8. Vorwahl schaltet von 50 m bis 10 km. Binnen acht Sekunden mit der Markiertaste bestätigen. Ohne Vorwahl gilt nur der Kurs. Leer lässt die Taste frei.");
        var buttons=Band(keys);
        var mark=Entry27(buttons,"Markieren",draft.Mark);var range=Entry27(buttons,"Vorwahl",draft.Range);var cancel=Entry27(buttons,"Beenden",draft.Cancel);
        var feedback=Info23(keys,"");
        save=()=>{
            HangarTry(()=>SaveHangar(draft with{Mark=mark.Text.Trim(),Cancel=cancel.Text.Trim(),Range=range.Text.Trim(),Opacity=(int)opacity.Value,GuideWidth=(int)guideWidth.Value,Fov=(int)fov.Value,AutoOffset=(int)shift.Value}));
            feedback.Text=hangarNote.Text;
        };
        Cmd(keys,"Einstellungen speichern",()=>save());

        return hangarTab;
    }
    void Drill27(Panel host)
    {
        var row=Band(host);
        var steer=steering27=Band(host);steer.Visibility=Visibility.Collapsed;
        Cmd(row,"Übung starten / neu",()=>{
            if(!hangarOptions.Enabled||PrivateView.IsChecked==true||demo||hangar.Active||tracking.Sharing)
            {hangarNote.Text="Aktivieren und speichern, Privatmodus, Verfolgung und Anflug beenden.";return;}
            exercise=new();steer.Visibility=Visibility.Visible;playingExercise=false;exerciseTime=clock.Elapsed.TotalSeconds;
            hangarNote.Text="Übung · Steuere das Dreieck zur Marke. Vor dem Aufsetzen auf 5 m/s und 2 m/s Sinken oder weniger abbremsen.";
        });
        Cmd(row,"Start / Pause",()=>{playingExercise=!playingExercise;exerciseTime=clock.Elapsed.TotalSeconds;});
        Cmd(row,"Übung schließen",()=>{exercise=null;steer.Visibility=Visibility.Collapsed;playingExercise=false;hangarNote.Text="";});
        void Do(string text,Action<HangarDrill> change)=>Cmd(steer,text,()=>{if(exercise is {Finished:false} run)change(run);});
        Do("← 2°",r=>r.Heading-=2);Do("2° →",r=>r.Heading+=2);
        Do("−5 m/s",r=>r.Speed=Math.Max(0,r.Speed-5));Do("+5 m/s",r=>r.Speed=Math.Min(160,r.Speed+5));
        Do("Steigen +1",r=>r.Sink=Math.Max(-8,r.Sink-1));Do("Sinken +1",r=>r.Sink=Math.Min(15,r.Sink+1));
        Do("Fahrwerk",r=>r.Gear=!r.Gear);
    }
    void Photo27(Panel host)
    {
        var exp=new Expander{Header="Einzelbild prüfen   /   experimentelle Markersuche",Foreground=ivory,Margin=new Thickness(5)};
        var panel=new StackPanel();exp.Content=panel;host.Children.Add(exp);
        Info23(panel,"Lokales, unbeschnittenes PNG oder JPEG bei stillstehendem Schiff und geradem Blick wählen. Vorschläge markieren farbige Schrift. Klicke den tatsächlichen Marker im Bild an. Erst „Peilung setzen“ übernimmt die Winkel. Keine automatische Bildaufnahme.");
        var row=Band(panel);var note=Info23(panel,"");
        var picture=new Image{Stretch=Stretch.Fill,Width=960,Height=540};
        var paper=new Canvas{Width=960,Height=540,Background=Brushes.Black};
        var scale=new Viewbox{Child=paper,MaxHeight=380,Stretch=Stretch.Uniform,Visibility=Visibility.Collapsed};
        panel.Children.Add(scale);
        var cursor=new System.Windows.Shapes.Ellipse{Width=18,Height=18,Stroke=Brushes.Gold,StrokeThickness=2,IsHitTestVisible=false};
        bool angleFromImage=false;
        clearHangarPhoto=()=>{
            if(picture.Source==null)return;
            picture.Source=null;paper.Children.Clear();scale.Visibility=Visibility.Collapsed;note.Text="";
            if(angleFromImage){sightYaw.Text=sightPitch.Text="0";angleFromImage=false;}
        };
        Cmd(row,"Bild auswählen",()=>HangarTry(()=>{
            if(PrivateView.IsChecked==true||!hangarOptions.Enabled)throw new IOException("Hangar Assist aktivieren und Privatmodus beenden.");
            var file=new Microsoft.Win32.OpenFileDialog{Filter="Cockpitbild|*.png;*.jpg;*.jpeg",CheckFileExists=true};
            if(file.ShowDialog(this)!=true)return;
            var info=new FileInfo(file.FileName);
            if(!new[]{".png",".jpg",".jpeg"}.Any(s=>LogReader.Local(info.FullName,s))||info.Length>32000000)throw new IOException("Lokales Bild bis 32 MB wählen.");
            clearHangarPhoto();
            using var stream=File.OpenRead(info.FullName);
            var decoder=BitmapDecoder.Create(stream,BitmapCreateOptions.DelayCreation,BitmapCacheOption.None);
            if(decoder is not (PngBitmapDecoder or JpegBitmapDecoder))throw new IOException("PNG oder JPEG verwenden.");
            var frame=decoder.Frames[0];
            if(frame.PixelWidth is <160 or >10000||frame.PixelHeight is <120 or >10000||
               (long)frame.PixelWidth*frame.PixelHeight>42000000||frame.PixelWidth/(double)frame.PixelHeight is <.4 or >6)
                throw new IOException("Ungeeignete Bildgröße.");
            double factor=Math.Min(1,2048.0/Math.Max(frame.PixelWidth,frame.PixelHeight));
            BitmapSource source=factor==1?frame:new TransformedBitmap(frame,new ScaleTransform(factor,factor));
            var converted=new FormatConvertedBitmap(source,PixelFormats.Bgra32,null,0);
            int w=converted.PixelWidth,h=converted.PixelHeight;
            var pixels=new byte[w*h*4];converted.CopyPixels(pixels,w*4,0);
            picture.Source=BitmapSource.Create(w,h,96,96,PixelFormats.Bgra32,null,pixels,w*4);
            paper.Height=picture.Height=960d*h/w;paper.Children.Add(picture);scale.Visibility=Visibility.Visible;
            var guesses=HangarImage.Find(pixels,w,h);
            double zoom=960d/w;
            foreach(var hit in guesses)
            {
                var outline=new System.Windows.Shapes.Rectangle{Width=hit.Width*zoom+8,Height=hit.Height*zoom+8,
                    Stroke=Brushes.Aquamarine,StrokeThickness=1.6,IsHitTestVisible=false};
                Canvas.SetLeft(outline,hit.X*zoom-4);Canvas.SetTop(outline,hit.Y*zoom-4);paper.Children.Add(outline);
            }
            note.Text=guesses.Length+" mögliche Beschriftungen · Marker anklicken. Auch andere HUD-Texte können umrahmt sein.";
        }));
        Cmd(row,"Bild entfernen",()=>clearHangarPhoto());
        paper.MouseLeftButtonDown+=(_,e)=>{
            var p=e.GetPosition(paper);
            if(picture.Source==null)return;
            var a=Aim.FromImage(Math.Clamp(p.X/paper.Width,0,1),Math.Clamp(p.Y/paper.Height,0,1),paper.Width/paper.Height,hangarOptions.Fov,null);
            paper.Children.Remove(cursor);paper.Children.Add(cursor);Canvas.SetLeft(cursor,p.X-9);Canvas.SetTop(cursor,p.Y-9);
            sightYaw.Text=a.Yaw.ToString("0.0");sightPitch.Text=a.Pitch.ToString("0.0");angleFromImage=true;
            note.Text=$"Bildwinkel {a.Yaw:+0.0;-0.0;0}° rechts, {a.Pitch:+0.0;-0.0;0}° abwärts · FOV {hangarOptions.Fov}° · Entfernung oben ergänzen und Peilung prüfen.";
        };
    }
}

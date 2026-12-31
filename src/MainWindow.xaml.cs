using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Speech.Synthesis;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Forms=System.Windows.Forms;

namespace Clin.FlightAssist;

public partial class MainWindow : Window
{
    private static readonly string regularDir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"CLIN","FlightAssist");
#if CLIN_DESKTOP_TRIAL
    private readonly string dataDir=regularDir+"-Desktop0547T1";
#else
    private readonly string dataDir=regularDir;
#endif
    private readonly Telemetry connection=new();
    private readonly FlightRules rules=new();
    private readonly FlightRules liveRules=new();
    private long epoch;
    private bool ruleErrorLogged;
    private string priorMode="";
    private readonly SystemRules extras=new();
    private void ResetRules(){rules.Reset();lock(gate){liveRules.Reset();extras.Reset();epoch++;}}
    private void Receive(FlightSample frame,ulong seq)
    {
        lock(gate)
        {
            double at=clock.Elapsed.TotalSeconds;
            var resolved=ResolveShip(frame);if(resolved!=frame.ShipClass)frame=frame with {ShipClass=resolved};
            if(at-received>=1.5 || latest?.ShipClass!=frame.ShipClass || latest?.Data?.Pilot!=frame.Data?.Pilot)
            {liveRules.Reset();extras.Reset();epoch++;}
            latest=frame;sequence=seq;received=at;
            ObserveBoarding(at);
            if(connection.Current is {} packet){operationPacket=packet;if(crewSampling)crewSource.Put(frame,packet,at);if(displaysOn)displayFeed.Put(frame,packet);inspector.Accept(packet,at);CaptureFinance(packet,at);}
            var chosen=custom.Select(frame);
            var measured=session.Feed(frame,at,custom.Learn);
            if(measured is double value)
            {
                string key=frame.ShipClass;
                Dispatcher.BeginInvoke(new Action(()=>AcceptOffset(key,value)));
            }
            var calls=extras.Evaluate(frame.Data,prefs,at,chosen);
            var landing=liveRules.Evaluate(frame,prefs,at);
            if(connection.Current is {} actual)
            {
                try{ScanRules(actual,at);}
                catch(Exception ex)
                {
                    engineRules.Reset();ruleDelta=null;
                    if(!ruleErrorLogged){ruleErrorLogged=true;Dispatcher.BeginInvoke(new Action(()=>Log("Regelprüfung · "+ex.Message)));}
                }
            }
            if(landing!=null && custom.Allows(chosen,landing,prefs))calls.Insert(0,landing);
            CaptureReview(frame,at,calls);
            if(calls.Count==0)return;
            long generation=epoch;
            Dispatcher.BeginInvoke(DispatcherPriority.Normal,new Action(()=>{
                lock(gate)
                {
                    if(closing || demo || generation!=epoch || clock.Elapsed.TotalSeconds-at>=1.5 ||
                        latest==null || !prefs.Enabled)return;
                    if(landing?.Key=="height" && (clock.Elapsed.TotalSeconds-at>.45 ||
                        FlightRules.Clearance(latest,prefs) is not double clearance ||
                        !int.TryParse(landing.English.Split(' ')[0],out int height) || (frame.Vertical>0?latest.Vertical<0||clearance<height-1:latest.Vertical>0||clearance<=height-1 && height<=5)))calls.Remove(landing);
                    if(landing!=null && (!latest.Active||latest.Landed!=frame.Landed||!Checklist.Current(landing,latest,prefs)))calls.Remove(landing);
                }
                foreach(var c in calls.OrderByDescending(VoicePolicy.Rank))Enqueue(c,generation,at,frame.Vertical>0);
                Drain();
            }));
        }
    }
    private readonly Stopwatch clock=Stopwatch.StartNew();
    private readonly DispatcherTimer timer=new(DispatcherPriority.Normal){Interval=TimeSpan.FromMilliseconds(100)};
    private readonly object gate=new();
    private readonly Forms.NotifyIcon tray=new();
    private Preferences prefs=new();
    private SpeechSynthesizer? speech;

    private FlightSample? latest;
    private double received=-100;
    private ulong sequence;
    private ulong? processed;
    private string status="Nicht verbunden";
    private bool ready, demo, closing, wasActive;
    private double demoStart;
    private bool resumeDemo;
    private string shipClass="";
    private static readonly double[] demoLaunch={.5,1,2,3,4,5,10,20,30,40,50,100,200,500,1000};
    private static readonly double[] demoHeights={1100,990,490,190,95,48,38,28,18,8,5,4,3,2,1,0.5,0.5};
    private readonly List<InstalledVoice> voices=new();

    public MainWindow()
    {
        existingProfile=File.Exists(Path.Combine(dataDir,"settings.json"));
        InitializeComponent();
        Title="Flight Assist • "+RunningVersion;
        if(StatusText.Parent is Panel header)
            foreach(var text in header.Children.OfType<TextBlock>())
                if(text.Text.StartsWith("v0."))text.Text="v"+RunningVersion;
#if CLIN_DESKTOP_TRIAL
        Title+=" · Test T1";
        Login.IsEnabled=false;
        string? toneOrigin=null,voiceOrigin=null;
        try
        {
            if(!Directory.Exists(dataDir))
            {
                Directory.CreateDirectory(dataDir);
                // Import just the previous trial's monitor layouts. Never copy LAN credentials or permissions.
                var previous=Path.Combine(regularDir+"-Desktop0546T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0545T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0544T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0543T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0542T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0541T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0540T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0539T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0538T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0537T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0536T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0535T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0534T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0533T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0532T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0531T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0530T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0529T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0528T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0527T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0526T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0525T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0524T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0523T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0522T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0521T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0520T1","Displays");
                if(!Directory.Exists(previous))previous=Path.Combine(regularDir+"-Desktop0519T1","Displays");
                try{
                    if(Directory.Exists(previous))
                    foreach(var layout in Directory.EnumerateFiles(previous,"screen-*.json"))
                    {
                        var name=Path.GetFileName(layout);
                        if(!System.Text.RegularExpressions.Regex.IsMatch(name,@"^screen-[A-F0-9]{16}\.json$")||new FileInfo(layout).Length>180000)continue;
                        Directory.CreateDirectory(Path.Combine(dataDir,"Displays"));
                        File.Copy(layout,DisplayPath(name),false);
                    }
                }catch(Exception ex){Log("Monitorprofile · "+ex.Message);}
                foreach(var file in new[]{"settings.json","voice-studio-v1.json","procedures-v1.json","flight-panels-v1.json","companion-v1.json","flight-voices-v1.json","greetings-v1.json","tutorial-v1.done","sound-presets.json","widgets-v2.json","telemetry-window.json","custom-hud.json","hud-library.json","alerts-v1.json","cockpit-v25.json","flight-review-options.json","user-rules-v1.json","hangar-v1.json"})
                {
                    var path=Path.Combine(regularDir,file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0546T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0545T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0544T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0543T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0542T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0541T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0540T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0539T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0538T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0537T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0536T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0535T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0534T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0533T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0532T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0531T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0530T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0529T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0528T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0527T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0526T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0525T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0524T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0523T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0522T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0521T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0520T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0519T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0518T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0517T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop0516T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-Desktop058T1",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-DesktopT23",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-DesktopT22",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-DesktopT21",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-DesktopT2",file);
                    if(!File.Exists(path))path=Path.Combine(regularDir+"-DesktopT1",file);
                    if(file=="flight-voices-v1.json"&&!File.Exists(path))
                    {
                        // A folder import alone does not write the voice switch file.
                        voiceOrigin=new[]{regularDir,regularDir+"-Desktop0546T1",regularDir+"-Desktop0545T1",regularDir+"-Desktop0544T1",regularDir+"-Desktop0543T1",regularDir+"-Desktop0542T1",regularDir+"-Desktop0541T1",regularDir+"-Desktop0540T1",regularDir+"-Desktop0539T1",regularDir+"-Desktop0538T1",regularDir+"-Desktop0537T1",regularDir+"-Desktop0536T1",regularDir+"-Desktop0535T1",regularDir+"-Desktop0534T1",regularDir+"-Desktop0533T1",regularDir+"-Desktop0532T1",regularDir+"-Desktop0531T1",regularDir+"-Desktop0530T1",regularDir+"-Desktop0529T1",regularDir+"-Desktop0528T1",regularDir+"-Desktop0527T1",regularDir+"-Desktop0526T1",regularDir+"-Desktop0525T1",regularDir+"-Desktop0524T1",regularDir+"-Desktop0523T1",regularDir+"-Desktop0522T1",regularDir+"-Desktop0521T1",regularDir+"-Desktop0520T1",regularDir+"-Desktop0519T1",
                            regularDir+"-Desktop0518T1",regularDir+"-Desktop0517T1",regularDir+"-Desktop0516T1"}
                            .FirstOrDefault(dir=>Directory.Exists(Path.Combine(dir,"VoicePacks","Aegis")));
                    }
                    if(!File.Exists(path))continue;
                    File.Copy(path,Path.Combine(dataDir,file),false);
                    if(file=="settings.json")toneOrigin=Path.GetDirectoryName(path);
                    if(file=="flight-voices-v1.json")voiceOrigin=Path.GetDirectoryName(path);
                }
            }
        }
        catch(Exception ex){Log("Testprofil · "+ex.Message);}
#endif
        LoadPrefs();
#if CLIN_DESKTOP_TRIAL
        TrialAudio.Copy(toneOrigin,voiceOrigin,dataDir,prefs.BoostSteps,reason=>Log("Testprofil · "+reason));
#endif
        english=custom.EnglishUI;if(english)Localize(this);
        NormalMix.ValueChanged+=(_,_)=>UpdateMix();AlertMix.ValueChanged+=(_,_)=>UpdateMix();
        try
        {
            speech=new SpeechSynthesizer();
            voices.AddRange(speech.GetInstalledVoices().Where(x=>x.Enabled));
        }
        catch { speech?.Dispose(); speech=null; }
        ReadSettingsToUi();
        SetupPersonal();SetupChecks();ReloadEditors();LoadSource();
        BuildCues();
        SourceInitialized+=(_,_)=>InstallKey();
        InitOperations();InitFinance();InitStudio();InitKeys();LoadCockpit();InitDesktop();
        connection.Sample+=Receive;
        connection.Status+=s=>{ lock(gate){status=s;if(s!="Verbunden"){crewSource.Reset();displayFeed.Reset();review.Gap();boarding.Gap();inspector.Gap();cashTracker.Break();latest=null;operationPacket=null;received=-100;liveRules.Reset();extras.Reset();epoch++;}} };
        using(var resource=System.Windows.Application.GetResourceStream(new Uri("FlightAssist-Tray.ico",UriKind.Relative))!.Stream)
        using(var icon=new System.Drawing.Icon(resource,16,16))clinIcon=(System.Drawing.Icon)icon.Clone();
        tray.Icon=clinIcon; tray.Text="Flight Assist";
        var menu=new Forms.ContextMenuStrip();
        menu.Items.Add(Translate("Öffnen"),null,(_,_)=>Dispatcher.BeginInvoke(new Action(ShowWindow)));
        menu.Items.Add(Translate("Ansagen ein/aus"),null,(_,_)=>Dispatcher.BeginInvoke(new Action(()=>EnabledBox.IsChecked=EnabledBox.IsChecked!=true)));
        widgetMenu.Click+=(_,_)=>Dispatcher.BeginInvoke(new Action(()=>SetWidgets(hideAll)));
        menu.Items.Add(widgetMenu);
        menu.Items.Add(WidgetTray());
        menu.Items.Add(T("Hangar-Overlay testen","Test hangar overlay"),null,(_,_)=>Dispatcher.BeginInvoke(new Action(()=>TestCockpit())));
        menu.Items.Add(T("Hangar-Automatik fortsetzen","Resume hangar tracking"),null,(_,_)=>Dispatcher.BeginInvoke(new Action(ResumeAutomatic)));
        menu.Items.Add(T("Zielverfolgung beenden","Stop hangar tracking"),null,(_,_)=>Dispatcher.BeginInvoke(new Action(StopAllTracking)));
        menu.Items.Add("Displays …",null,(_,_)=>Dispatcher.BeginInvoke(new Action(()=>{ShowWindow();displayTab.IsSelected=true;})));
        menu.Items.Add(T("Displays schließen","Close displays"),null,(_,_)=>Dispatcher.BeginInvoke(new Action(CloseDisplays)));
        menu.Items.Add(Translate("Beenden"),null,(_,_)=>Dispatcher.BeginInvoke(new Action(()=>{closing=true;Close();})));
        tray.ContextMenuStrip=menu;
        tray.DoubleClick+=(_,_)=>Dispatcher.BeginInvoke(new Action(ShowWindow));
        tray.Visible=true;
        IsVisibleChanged+=(_,_)=>{if(ready)Log(IsVisible?Translate("Fenster sichtbar"):Translate("Hintergrundbetrieb"));};
        StateChanged+=(_,_)=>{ShellPanel.Margin=WindowState==WindowState.Maximized?new Thickness(22,10,22,18):new Thickness(18,6,18,14);};
        Closing+=OnClosing;
        ready=true;
        timer.Tick+=Tick;
        piper=VoiceCache(prefs.Rate,custom.Model);
        ContentRendered+=(_,_)=>{if(!booted){Warm(true);StartOnce();}};
        IsVisibleChanged+=(_,_)=>SetTrackingInterval();
        timer.Start();
    }
    private void LoadPrefs()
    {
        try
        {
            var path=Path.Combine(dataDir,"settings.json");
            if(File.Exists(path)&&!File.Exists(path+".before-053")){try{File.Copy(path,path+".before-053");}catch{Log("Backup failed");}}
            if(File.Exists(path)) prefs=JsonSerializer.Deserialize<Preferences>(File.ReadAllText(path))??new();
            if(prefs.Personalization?.Valid()!=true)prefs.Personalization=new();
            if(!BoostStep.Valid(prefs.BoostSteps))prefs.BoostSteps=BoostStep.Defaults();
            if(!prefs.PlansValid())prefs.Plans=new();
            prefs.Options??=new();prefs.Offsets??=new(); prefs.Heights??="1000,500,200,100,50,40,30,20,10";
        }
        catch { prefs=new(); }
    }
    private void Persist()
    {
        Directory.CreateDirectory(dataDir);
        var path=Path.Combine(dataDir,"settings.json");
        File.WriteAllText(path+".tmp",JsonSerializer.Serialize(prefs,new JsonSerializerOptions{WriteIndented=true}));
        File.Move(path+".tmp",path,true);
    }
    private void ReadSettingsToUi()
    {
        EnabledBox.IsChecked=prefs.Enabled;AltBox.IsChecked=prefs.Altitude;SinkBox.IsChecked=prefs.Sink;
        PullBox.IsChecked=prefs.PullUp;GearBox.IsChecked=prefs.Gear;TouchBox.IsChecked=prefs.Touchdown;
        ProxBox.IsChecked=prefs.Proximity;MissileBox.IsChecked=prefs.Missile;
        FillBoost(prefs.BoostSteps);
        TakeoffBox.IsChecked=prefs.TakeoffHeights;CountFive.IsChecked=prefs.Countdown;HeightsBox.Text=prefs.Heights;SinkLimitBox.Text=Format(prefs.SinkLimit);WarnHeightBox.Text=Format(prefs.WarningHeight);
        PullTimeBox.Text=Format(prefs.PullUpSeconds);GearHeightBox.Text=Format(prefs.GearHeight);RepeatBox.Text=Format(prefs.RepeatSeconds);
        LanguageBox.SelectedIndex=prefs.German?1:0;VolumeBox.Value=Math.Clamp(prefs.Volume,0,100);
        PopulateVoices(prefs.Voice);
        HfcBox.IsChecked=prefs.UseHfc;RateBox.Value=prefs.Rate;
    }
    private static string Format(double value)=>value.ToString("0.##",CultureInfo.CurrentCulture);
    private void PopulateVoices(string preferred)
    {
        var lang=LanguageBox.SelectedIndex==1?"de":"en";
        var matching=voices.Where(v=>v.VoiceInfo.Culture.TwoLetterISOLanguageName==lang).ToList();
        VoiceBox.ItemsSource=matching.Select(v=>v.VoiceInfo.Name).ToList();
        var voice=matching.FirstOrDefault(v=>v.VoiceInfo.Name==preferred)??matching.FirstOrDefault(v=>v.VoiceInfo.Gender==VoiceGender.Female)??matching.FirstOrDefault();
        VoiceBox.SelectedItem=voice?.VoiceInfo.Name;
        VoiceNote.Text=voice==null?Translate("Keine passende SAPI-Stimme installiert. Weitere Stimmen über die Windows-Sprachausgabe installieren."):Translate("Diese Auswahl gilt nur für die Windows-Sprachausgabe.");
    }
    private void Language_Changed(object sender,SelectionChangedEventArgs e)
    { if(ready)PopulateVoices(""); }
    private double Number(TextBox b,double min,double max,string name)
    {
        if(!double.TryParse(b.Text,NumberStyles.Float,CultureInfo.CurrentCulture,out var n) &&
           !double.TryParse(b.Text,NumberStyles.Float,CultureInfo.InvariantCulture,out n))
           throw new ArgumentException(name+T(" · Zahl eingeben."," · enter a number."));
        if(!double.IsFinite(n)||n<min||n>max)throw new ArgumentException(name+T(" · Wert zwischen "," · value between ")+min+T(" und "," and ")+max+".");
        return n;
    }
    private bool ApplySettings(bool save)
    {
        try
        {
            var candidate=new Preferences
            {
                Personalization=custom,Checks=prefs.Checks,Plans=prefs.Plans,Options=prefs.Options,Enabled=EnabledBox.IsChecked==true,Altitude=AltBox.IsChecked==true,Sink=SinkBox.IsChecked==true,
                PullUp=PullBox.IsChecked==true,Gear=GearBox.IsChecked==true,Touchdown=TouchBox.IsChecked==true,
                Proximity=ProxBox.IsChecked==true,Missile=MissileBox.IsChecked==true,
                BoostSteps=ReadBoost(),TakeoffHeights=TakeoffBox.IsChecked==true,Countdown=CountFive.IsChecked==true,Heights=HeightsBox.Text,SinkLimit=Number(SinkLimitBox,1,1000,Translate("Sinkrate")),
                WarningHeight=Number(WarnHeightBox,10,10000,Translate("Warnbereich")),
                PullUpSeconds=Number(PullTimeBox,1,20,"Pull up"),GearHeight=Number(GearHeightBox,5,10000,Translate("Fahrwerk")),
                RepeatSeconds=(int)Number(RepeatBox,2,120,Translate("Wiederholung")),
                German=LanguageBox.SelectedIndex==1,Voice=VoiceBox.SelectedItem as string??"",
                UseHfc=HfcBox.IsChecked==true,Rate=(int)RateBox.Value,Volume=(int)VolumeBox.Value,Offsets=prefs.Offsets
            };
            if(!BoostStep.Valid(candidate.BoostSteps))throw new ArgumentException(T("Boost: Jede Warnstufe nur einmal (0–99 %), eine Erholung (1–100 %). Beide Texte ausfüllen.","Boost: unique alerts (0–99%), one recovery (1–100%). Fill in both texts."));
            var raw=candidate.Heights.Split(new[]{',',';',' '},StringSplitOptions.RemoveEmptyEntries);
            if(raw.Length==0 || raw.Length>100 || candidate.Heights.Length>1000 || raw.Any(s=>!int.TryParse(s,out var n)||n<1||n>10000))throw new ArgumentException(Translate("Höhenstufen: ganze Meter von 1 bis 10000."));
            candidate.Heights=string.Join(",",candidate.Levels().Reverse());
            if(save)ReadPersonal();
            if(candidate.Plans.TryGetValue("*",out var plan))
                candidate.Plans=new Dictionary<string,Limits>(candidate.Plans){["*"]=plan with {Sink=candidate.SinkLimit,Pull=candidate.PullUpSeconds,Zone=candidate.WarningHeight}};
            piper=VoiceCache(candidate.Rate,custom.Model);
            lock(gate){prefs=candidate;ResetRules();}StopSpeech();Warm(false);
            if(save){LoadLimits();Persist();Log(Translate("Einstellungen gespeichert."));}
            return true;
        }
        catch(Exception ex){MessageBox.Show(this,ex.Message,Translate("Einstellungen"),MessageBoxButton.OK,MessageBoxImage.Warning);return false;}
    }
    private void Save_Click(object sender,RoutedEventArgs e)=>ApplySettings(true);
    private void Enabled_Changed(object sender,RoutedEventArgs e)
    { if(!ready)return;lock(gate){prefs.Enabled=EnabledBox.IsChecked==true;ResetRules();}StopSpeech();StopSignal();repeating.Clear();backlog.Clear();try{Persist();}catch{Log(Translate("Einstellungen konnten nicht gespeichert werden."));} }
    private void Connect_Click(object sender,RoutedEventArgs e)
    {
        string p=Pass.Password;
        if(p.Length==0)p=ReadSecret();
        if(p.Length<1 || p.Length>128 || p!=p.Trim() || p.Any(c=>c<32||c>126))
        {MessageBox.Show(this,Translate("Bitte die aktuelle Telemetrie-Passphrase aus Star Citizen eingeben."));return;}
        if(!ApplySettings(false))return;
        ResetSession();
        lock(gate)status="Verbinde …";
        pendingSecret=Remember.IsChecked==true?p:null;
        if(Remember.IsChecked!=true)RemoveSecret();
        connection.Start(p);
        Pass.Clear();
        Log(Translate("Lokaler Verbindungsversuch gestartet."));
    }
    private void ResetSession()
    {
        pendingSecret=null;backlog.Clear();connection.Stop();crewSource.Reset();displayFeed.Reset();inspector.Gap();lock(gate){session.Break();boarding.Gap();}demo=false;checkDemo=false;ResetRules();StopSpeech();processed=null;wasActive=false;shipClass="";ProfileText.Text=Translate("Kein Schiff erkannt");OffsetBox.Text="0";
        lock(gate){latest=null;operationPacket=null;received=-100;status="Nicht verbunden";}
    }
    private void Disconnect_Click(object sender,RoutedEventArgs e){ResetSession();Log(Translate("Verbindung getrennt."));}
    private void Demo_Click(object sender,RoutedEventArgs e)
    {
        if(demo){EndDemo();return;}
        if(status!="Nicht verbunden" && MessageBox.Show(this,Translate("Der Testflug trennt die Live-Verbindung. Simulation starten?"),Translate("Testflug"),MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
        if(!ApplySettings(false))return;
        resumeDemo=Remember.IsChecked==true && File.Exists(SecretFile) && status=="Verbunden";
        ResetSession();demo=true;demoStart=clock.Elapsed.TotalSeconds;Log(Translate("SIMULATION gestartet – keine Spieldaten."));
    }
    private void EndDemo()
    {
        ResetSession();Log(Translate("SIMULATION beendet."));
        if(resumeDemo && Remember.IsChecked==true && ReadSecret() is {Length:>0} key)connection.Start(key);
        resumeDemo=false;
    }
    private void Tick(object? sender,EventArgs e)
    {
        double now=clock.Elapsed.TotalSeconds;
        FlightSample? s;string state;ulong seq;double age;
        (long Revision,Sc.Game.Telemetry.V1.TelemetryStreamResponse? Frame) basis;
        lock(gate){s=latest;state=status;seq=sequence;age=now-received;basis=displaysOn?displayFeed.Snapshot():(0L,operationPacket);}
        if(liveAudio&&Greeting.Is(speakingKey)&&!BoardingValid(speakingKey))StopSpeech();
        if(state=="Verbunden" && pendingSecret!=null && s!=null && age<1.5)
        {
            LinkPanel.IsExpanded=false;var value=pendingSecret;pendingSecret=null;
            if(Remember.IsChecked==true)SaveSecret(value);
        }
        if(state.StartsWith("Passphrase ungültig",StringComparison.Ordinal)){pendingSecret=null;SecretLabel.Text=Translate("Passphrase abgelehnt · aktuelle Passphrase einfügen");}
        if(demo && checkDemo)
        {
            var n=(int)((now-demoStart)/2.5);
            if(n>=18){EndDemo();CheckFeedback.Text=T("Simulation beendet.","Simulation finished.");return;}
            s=TrialFrame(n);state="SIMULATION";age=0;seq=(ulong)((now-demoStart)*10);
        }
        else if(demo)
        {
            int index=(int)((now-demoStart)/2.3);
            int step=index-(prefs.TakeoffHeights?demoLaunch.Length:0);
            if(step>=demoHeights.Length){EndDemo();return;}
            bool launch=step<0;
            bool landed=(launch&&index==0)||step>=demoHeights.Length-2;
            s=new("RSI Galaxy (SIMULATION)","DEMO_Galaxy",true,landed,true,launch?demoLaunch[index]:demoHeights[step],
                landed?0:launch?2:step>=7?-1:step==3?-20:-4,landed?0:10,launch?1:step<=3?1:3,0,0);
            seq=(ulong)index;state="SIMULATION";age=0;
        }
        bool fresh=s!=null&&age<1.5;
        CheckStages(fresh&&!demo?s:null,seq,now);
        CashStatus(fresh&&!demo);
        UpdateOperations(fresh&&!demo?s:null,now,basis.Frame);
        HangarTick(fresh&&!demo&&state=="Verbunden"?s:null,basis.Frame,now,seq);
        var meter=MeterTick(fresh&&!demo&&state=="Verbunden"?s:null,now,basis.Revision);
        bool showTrip=fresh&&!demo&&s?.Data?.Quantum==4&&ops.Enabled&&ops.Quantum;
        if(displaysOn)displayFeed.Update(showTrip?monitor.Trip.Eta:null,showTrip?monitor.Trip.Km:null,
            fresh&&!demo&&ops.Enabled&&ops.Finanzen&&PrivateView.IsChecked!=true?shownBalance:null,basis.Revision,hangarOptions.Devices&&PrivateView.IsChecked!=true?presentedHangar:null,meter);
        try{RenderHover(fresh&&!demo&&state=="Verbunden"?s:null,now,now-age);}
        catch(Exception ex){hoverPanel.Float?.Hide();if(!hoverFault){hoverFault=true;Log("Hover · "+ex.Message);}}
        try{RenderPanels(fresh&&!demo?s:null,now);}catch(Exception ex){if(!panelError){panelError=true;Log("Instrumente · "+ex.Message);}}
        RefreshInspector(fresh&&!demo,now);
        demoMeter=demo?s:null;if(IsVisible||satellite!=null)ShowLive(fresh,now);
        if(IsVisible){ShowStats(fresh?s:null);RefreshChecks(fresh?s:null);}
        if(!IsVisible&&!demo&&fresh&&s!=null){if(!s.Active&&wasActive&&flightAudio)StopSpeech();wasActive=s.Active;Drain();return;}
        StatusText.Text=state=="Verbunden"&&!fresh?Translate("Warte auf aktuelle Daten"):Translate(state);
        StatusText.Foreground=fresh && !demo?System.Windows.Media.Brushes.MediumAquamarine:System.Windows.Media.Brushes.Khaki;
        if(s is null || !fresh)
        {
            backlog.RemoveAll(b=>!b.Call.Key.StartsWith("ops.")&&!ChannelGreeting(b.Call.Key));
            // Clear stale flight state before starting pending independent Game.log audio.
            if(liveAudio&&!speakingKey.StartsWith("ops.")&&!ChannelGreeting(speakingKey))StopSpeech();
            if(wasActive||processed.HasValue){rules.Reset();processed=null;wasActive=false;}
            Drain();
            if(priorMode!=StatusText.Text){priorMode=StatusText.Text;Log(priorMode);}
            ShipText.Text=Translate("Kein Schiff");ModeText.Text=Translate("Keine aktuellen Flugdaten");shipClass="";ProfileText.Text=Translate("Kein Schiff erkannt");OffsetBox.Text="0";
            RadarText.Text=VerticalText.Text=SpeedText.Text=GearText.Text="—";return;
        }
        if(!s.Active&&wasActive){if(flightAudio)StopSpeech();rules.Reset();}
        Drain();
        wasActive=s.Active;
        ShipText.Text=string.IsNullOrEmpty(s.Ship)?Translate("Kein Schiff"):s.Ship;
        string mode=!prefs.Enabled?Translate("Ansagen stumm"):!s.Active?Translate("Flugansagen pausiert · ")+Translate(s.Pause):s.Landed?Translate("Gelandet"):
            FlightRules.Clearance(s,prefs)==null?Translate("Aktiv · keine gültige Radarhöhe"):Translate("Flugassistenz aktiv");
        if(s.Menu)mode+=Translate(" · Menü offen");
        if(mode!=priorMode){priorMode=mode;Log(Translate(state)+" · "+mode);}
        ModeText.Text=mode;
        if(!demo&&ops.Enabled&&ops.ShowPhase)ModeText.Text+="   ·   "+PhaseLabel;
        RadarText.Text=FlightRules.Clearance(s,prefs)!=null?Format(s.Radar)+" m":"—";
        VerticalText.Text=double.IsFinite(s.Vertical)?Format(s.Vertical)+" m/s":"—";
        SpeedText.Text=double.IsFinite(s.Speed)?Format(s.Speed)+" m/s":"—";
        GearText.Text=s.Gear switch {1=>Translate("Eingefahren"),2=>Translate("Fährt aus"),3=>Translate("Ausgefahren"),4=>Translate("Fährt ein"),_=>"—"};
        if(shipClass!=s.ShipClass)
        {
            shipClass=s.ShipClass;ShipMap.SelectedIndex=Array.IndexOf(Personal.Names,custom.Ships.GetValueOrDefault(shipClass,""))+1;ProfileText.Text=string.IsNullOrEmpty(shipClass)?Translate("Kein Schiff erkannt"):s.Ship;
            OffsetBox.Text=Format(prefs.Offsets.TryGetValue(shipClass,out var o)?o:0);
        }
        if(!demo || processed==seq)return;
        processed=seq;
        var a=rules.Evaluate(s,checkDemo?trial:prefs,now);
        if(a!=null&&(checkDemo||custom.Allows(custom.Select(s),a,prefs))){Enqueue(a,epoch,now,s.Vertical>0);Drain();}
    }
    private void Profile_Click(object sender,RoutedEventArgs e)
    {
        if(string.IsNullOrEmpty(shipClass)||demo||shipClass=="DEMO_Galaxy"){MessageBox.Show(this,Translate("Zuerst ein echtes Schiff per Telemetrie erkennen."));return;}
        try{lock(gate){prefs.Offsets[shipClass]=Number(OffsetBox,0,500,Translate("Radar-Offset"));
        if(ShipMap.SelectedIndex>0)custom.Ships[shipClass]=Personal.Names[ShipMap.SelectedIndex-1];else custom.Ships.Remove(shipClass);
        ResetRules();}Persist();FleetItems.ItemsSource=custom.Ships.Keys.Union(prefs.Offsets.Keys).OrderBy(x=>x).ToArray();StopSpeech();Log(Translate("Schiffsprofil gespeichert."));}
        catch(Exception ex){MessageBox.Show(this,ex.Message);}
    }
    private void VoiceTest_Click(object sender,RoutedEventArgs e)
    {if(!busy&&ApplySettings(false))Speak(new("test","Flight assist ready. One hundred meters.","Flugassistent bereit. Hundert Meter.",1),true);}
    private void WarningTest_Click(object sender,RoutedEventArgs e)
    {if(!busy&&ApplySettings(false))Speak(new("test","Warning. Pull up.","Warnung. Hochziehen.",3),true);}
    private void Log(string message)
    {LogBox.Items.Insert(0,DateTime.Now.ToString("HH:mm:ss")+"   "+message);while(LogBox.Items.Count>200)LogBox.Items.RemoveAt(LogBox.Items.Count-1);}
    private void Clear_Click(object sender,RoutedEventArgs e)=>LogBox.Items.Clear();
    private void Tray_Click(object sender,RoutedEventArgs e)=>Hide();
    internal void ShowWindow(){Show();if(WindowState==WindowState.Minimized)WindowState=WindowState.Normal;Activate();}
    private void OnClosing(object? sender,CancelEventArgs e)
    {
        closing=true;StopCrew();
        noticeTimer.Stop();HideNotice();
        Debrief? final;lock(gate){final=review.End()??pendingReport;pendingReport=null;}if(final!=null)SaveReport(final,false);
        CloseHangar();StopSignal();StopDisplays();StopPanels();satellite?.Close();RemoveKey();audioLife.Cancel();timer.Stop();connection.Dispose();inspector.Stop();StopSpeech();speech?.Dispose();tray.Visible=false;tray.ContextMenuStrip?.Dispose();tray.Dispose();clinIcon?.Dispose();
    }
}

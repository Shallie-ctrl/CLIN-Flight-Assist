using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NAudio.Wave;
using Microsoft.Win32;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    AlertBook signals=new();
    string SignalFile=>Path.Combine(dataDir,"alerts-v1.json");
    readonly SignalStages stages=new();
    readonly Dictionary<string,(Announcement Call,double At)> repeating=new();
    readonly Queue<string> reasons=new();
    WaveOutEvent? signalWave;
    RawSourceWaveStream? signalStream;
    VolumeWaveProvider16? speechVolume;
    int signalRank=-1;
    string signalKey="";
    bool ducking;
    bool HasStages=>signals.Routes.Keys.Any(k=>k.StartsWith("stage.",StringComparison.Ordinal));
    long stageEpoch=-1;
    ulong? stageSequence;
    void Reason(Announcement a,string why)
    {
        if(Greeting.Is(a.Key))boardingInfo.Text=(a.Key==Greeting.First?"Begrüßung":"Rückkehr")+" · "+why;
        if(PrivateView.IsChecked==true&&VoicePolicy.Private(a))return;
        if(reasons.Count>=120)reasons.Dequeue();
        reasons.Enqueue($"{DateTime.Now:HH:mm:ss}   {a.Key}   ·   {why}");
    }
    string RouteKey(Announcement a)=>a.User==null?a.Key:"ops.rule."+activeRuleBook.Active+"."+a.User.Name;
    AlertRoute? RouteFor(Announcement a)=>signals.Routes.GetValueOrDefault(RouteKey(a));
    bool FilterCall(Announcement a)
    {
        if(a.Key.StartsWith("stage.")&&RouteFor(a)==null)return true;
        if(RouteFor(a)?.Mode==3){Reason(a,"Ausgabe deaktiviert");return true;}
        if(!signals.Allow(a,latest)){Reason(a,"Adaptiver Copilot · "+CopilotPhase.Phase(latest));return true;}
        return false;
    }
    void StopSignal()
    {
        alertMirror?.Dispose();alertMirror=null;
        var old=signalWave;signalWave=null;signalRank=-1;signalKey="";ducking=false;
        if(speechVolume!=null)speechVolume.Volume=1;
        try{old?.Stop();old?.Dispose();}catch{}
        signalStream?.Dispose();signalStream=null;
    }
    void PlaySignal(Signal t,AlertRoute r,Announcement? a=null,int previewRank=0,bool blind=false)
    {
        int rank=a==null?0:VoicePolicy.Rank(a);
        if(a!=null)drillEpoch++;
        if(a==null&&(signalRank>0||busy&&activeRank>=4)){VoiceRoute.Text="Bitte laufende Warnung abwarten.";return;}
        if(a!=null&&(signalRank>rank||busy&&activeRank>=4&&activeRank>rank)){ArmRepeat(a,r);Reason(a,"Höhere Priorität aktiv");return;}
        StopSignal();
        try
        {
            var pcm=t.Render(r);
            float gain=a==null?prefs.Volume/100f:custom.Gain(a,prefs.Volume)*(a.User?.Volume??100)/100f;
            gain*=cockpit25.ToneLevel/100f;
            int speechIndex=custom.Device==""?-1:Array.IndexOf(Devices(),custom.Device);
            var devices=AudioBus.Outputs(speechIndex,WarnDevice(speechIndex),cockpit25.Both,a==null?previewRank:rank);
            var device=devices[0];
            WaveOutEvent Begin(int target)
            {
                var player=signalWave=new WaveOutEvent{DeviceNumber=target,DesiredLatency=90};
                signalStream=new(new MemoryStream(pcm),new WaveFormat(22050,16,1));
                player.Init(new VolumeWaveProvider16(signalStream){Volume=gain});return player;
            }
            WaveOutEvent wave;
            try{wave=Begin(device);}
            catch when(device>=0){StopSignal();device=-1;wave=Begin(-1);Log("Ausweichgerät · Windows-Standard");}
            if(devices.Length==2&&!SameOutput(device,speechIndex))
                try{alertMirror=new(speechIndex,pcm,22050,gain);}catch(Exception ex){Log("Zweiter Ausgang · "+ex.Message);}
            signalRank=rank;signalKey=a?.Key??"";ducking=r.Duck;
            if(ducking&&speechVolume!=null)speechVolume.Volume=.28f;
            wave.PlaybackStopped+=(_,_)=>Dispatcher.BeginInvoke(new Action(()=>{if(signalWave!=wave)return;
                if(a!=null&&repeating.ContainsKey(a.Key))
                    repeating[a.Key]=(a,clock.Elapsed.TotalSeconds+Math.Max(.5,r.Interval/1000d));
                StopSignal();}));
            wave.Play();
            if(a!=null){Reason(a,"Warnton · "+t.Name);ArmRepeat(a,r);}
            else VoiceRoute.Text=blind?"Hörtraining · Welcher Ton war das?":"Vorhören · "+t.Name;
        }
        catch(Exception ex)
        {
            StopSignal();VoiceRoute.Text=ex.Message;
            if(a==null)MessageBox.Show(this,ex.Message,"Warntöne");
            else
            {
                repeating.Remove(a.Key);Reason(a,"Tonfehler");
                if(rank>=4)System.Media.SystemSounds.Exclamation.Play();
            }
        }
    }
    static bool Sustained(string k)=>k.StartsWith("stage.")||k is "missile" or "prox" or "proxHigh" or "sink" or "pullup" or "gearwarn" or "gearCritical" or "gearWarn" or "o10" or "o25" or "h10" or "q10" or "shield0" or "shield25" or "shield50"||k.StartsWith("reserve");
    bool Danger(string key,FlightSample s)
    {
        if(s.Menu||s.Data is not {} d)return false;
        if(key.StartsWith("stage."))return stages.Current(key);
        if(key is "o10" or "o25")return extras.Current(key);
        if(!d.Pilot||!s.Active)return false;
        if(key is "pullup" or "sink" or "gearwarn")
        {
            if(s.Landed||s.Vertical>=0||FlightRules.Clearance(s,prefs) is not double h)return false;
            var risk=FlightRules.DescentRisk(h,-s.Vertical,prefs.ForShip(s.ShipClass));
            return key=="pullup"?prefs.PullUp&&risk.Pull:key=="sink"?prefs.Sink&&risk.Sink:prefs.Gear&&h<=prefs.GearHeight&&s.Gear==1;
        }
        return key switch{
            "gearCritical" or "gearWarn"=>Checklist.Current(Cue.ById[key].Call(),s,prefs),
            "missile"=>s.Missile>=3&&!s.Landed,
            "prox" or "proxHigh"=>s.Proximity>=5&&!s.Landed&&!liveRules.Quiet,
            "h10"=>d.Hydrogen is >=0 and <=.100001&&extras.Current(key),
            "q10"=>d.Fuel is >=0 and <=.100001&&extras.Current(key),
            "shield0" or "shield25" or "shield50"=>extras.CombatValid&&d.ShieldPower==true&&!FlightValidity.Suppress(d.Master,d.Quantum)&&SignalOrder.CurrentShield(key,d.Shield),
            _=>key.StartsWith("reserve")&&extras.Current(key)};
    }
    void ArmRepeat(Announcement a,AlertRoute r)
    {
        if(!demo&&r.Loop&&Sustained(a.Key))repeating[a.Key]=(a,clock.Elapsed.TotalSeconds+Math.Max(.5,r.Interval/1000d));
    }
    void CheckStages(FlightSample? s,ulong seq,double now)
    {
        lock(gate)
        {
            if(stageEpoch!=epoch||s?.Data==null||s.Menu||!prefs.Enabled||demo)
            {
                repeating.Clear();stages.Reset();stageEpoch=epoch;stageSequence=null;
                if(signalKey is not ("" or "online" or "manual"))StopSignal();
                if(s?.Data==null||s.Menu||!prefs.Enabled||demo)return;
            }
            if(stageSequence!=seq&&HasStages)
            {
                stageSequence=seq;
                // Respect the same transition guards as the original system warnings.
                var d=s.Data!;
                var safe=d with{Shield=extras.CombatValid?d.Shield:null,Health=extras.CombatValid?d.Health:null,
                    Hydrogen=extras.FuelValid?d.Hydrogen:null,Fuel=extras.FuelValid?d.Fuel:null,
                    Reserve=d.Power==false||d.Engines==false||d.Quantum==4||d.Spooled==false?null:d.Reserve};
                foreach(var c in stages.Feed(s with{Data=safe},now))
                    if(RouteFor(c)!=null)Enqueue(c,epoch,now,false);
            }
            foreach(var (key,entry) in repeating.ToArray())
            {
                var r=RouteFor(entry.Call);
                if(r?.Loop!=true||!Danger(key,s)||!signals.Allow(entry.Call,s))
                {
                    repeating.Remove(key);if(key==signalKey)StopSignal();continue;
                }
            }
            if(repeating.Count==0||busy||backlog.Count>0)return;
            var due=SignalOrder.Due(repeating.Values,now);
            if(due==null||signalWave!=null&&VoicePolicy.Rank(due)<=signalRank)return;
            if(RouteFor(due) is {} route)PlaySignal(signals.Sound(route.Tone),route,due);
        }
    }
    IEnumerable<Announcement> SignalEvents()
    {
        foreach(var a in Personal.Landing.Concat(Cue.All.Select(c=>c.Call())).Concat(prefs.BoostSteps.Select(x=>x.Call())))yield return a;
        foreach(var k in phrases.Keys.Concat(new[]{"Buchung","HoverHeight","Landung","Trainer"}))yield return new("ops."+k,k,k,1);
        foreach(var a in HangarCalls.All)yield return a;
        yield return new("proxHigh","Proximity","Annäherung kritisch",4);
        yield return new("manual","Checklist","Manuelle Checkliste",0);
        yield return new("online","Online","Startansage",0);
        yield return Greeting.Call(Greeting.First);yield return Greeting.Call(Greeting.Return);
        foreach(var id in CrewMessages.Lines.Keys)yield return CrewMessages.Call(id);
        foreach(var u in activeRuleBook.Profiles[activeRuleBook.Active])yield return new Announcement("ops.rule.","",u.Name,u.Priority){User=u};
        for(int i=0;i<SignalStages.Sensors.Length;i++)foreach(int l in SignalStages.Levels)yield return SignalStages.Call(i,l);
    }
    static WrapPanel Band(Panel host){var line=new WrapPanel{Margin=new Thickness(2)};host.Children.Add(line);return line;}
    static TextBlock Info23(Panel host,string text)
    {
        var label=new TextBlock{Text=text,Foreground=ivory,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(5),VerticalAlignment=VerticalAlignment.Center};
        host.Children.Add(label);return label;
    }
    static Slider Dial23(Panel host,string text,int min,int max,int value,int tick=1)
    {
        var col=new StackPanel{Width=183,Margin=new Thickness(4)};host.Children.Add(col);
        var label=Info23(col,text+" · "+value);
        var s=new Slider{Minimum=min,Maximum=max,TickFrequency=tick,IsSnapToTickEnabled=true,Value=value,Margin=new Thickness(5)};
        s.ValueChanged+=(_,_)=>label.Text=text+" · "+Math.Round(s.Value);
        col.Children.Add(s);return s;
    }
    TabItem AlertPage()
    {
        var host=new StackPanel{Margin=new Thickness(10)};
        var tab=Page("Warntöne",host);
        var box=Section(host,"01   Ereignisse und Ausgabe");
        var note=Info23(box,"Mehrfachauswahl mit Strg oder Umschalt. Die Auslöser bleiben unter Copilot und Bordcomputer einstellbar.");
        bool damaged=false;
        try{if(File.Exists(SignalFile))signals=AlertBook.Parse(File.ReadAllText(SignalFile));}
        catch{badSounds=damaged=true;note.Text="Profil beschädigt · Original bleibt bis zur Sicherung geschützt.";}
        void Save(AlertBook book)
        {
            string json=JsonSerializer.Serialize(book);var checkedBook=AlertBook.Parse(json);
            if(damaged&&File.Exists(SignalFile))File.Copy(SignalFile,SignalFile+"."+Guid.NewGuid().ToString("N")+".bak");
            Atomic(SignalFile,json);badSounds=damaged=false;signals=checkedBook;
            repeating.Clear();StopSignal();stageSequence=null;stages.Reset();note.Text="Gespeichert · "+signals.Routes.Count+" Zuweisungen";
        }
        AlertBook Copy()=>AlertBook.Parse(JsonSerializer.Serialize(signals));
        void Safe(Action work){try{work();}catch(Exception ex){note.Text=ex.Message;MessageBox.Show(this,ex.Message,"Warntöne");}}
        Info23(box,"Ereignis suchen · z. B. Fahrwerk, Rakete, Boost oder Gefahrenstufe");
        var search=new TextBox{Margin=new Thickness(4),ToolTip="Ereignis suchen"};box.Children.Add(search);
        var list=new ListBox{Height=154,SelectionMode=SelectionMode.Extended,Margin=new Thickness(4)};
        box.Children.Add(list);
        var row=Band(box);
        var mode=Choices(row,new[]{"Nur Sprache","Nur Warnton","Ton + Sprache","Deaktiviert"},2,_=>{});
        var tone=new ComboBox{Width=245,Margin=new Thickness(3)};row.Children.Add(tone);
        var favorites=new CheckBox{Content="Nur Favoriten",Margin=new Thickness(6)};row.Children.Add(favorites);
        void Sounds(int pick)
        {
            tone.Items.Clear();
            for(int i=0;i<40+signals.Own.Count;i++)
            {
                bool star=signals.Stars.Contains(i);
                if(!star&&favorites.IsChecked==true)continue;
                var entry=new ComboBoxItem{Content=(star?"★ ":"")+signals.Sound(i).Name,Tag=i};tone.Items.Add(entry);
                if(i==pick)tone.SelectedItem=entry;
            }
            if(tone.SelectedIndex<0&&tone.Items.Count>0)tone.SelectedIndex=0;
        }
        int Pick()=>tone.SelectedItem is ComboBoxItem {Tag:int n}?n:throw new IOException("Bitte einen Ton auswählen.");
        favorites.Click+=(_,_)=>Sounds(0);
        Cmd(row,"★",()=>Safe(()=>{int i=Pick();var b=Copy();if(!b.Stars.Remove(i))b.Stars.Add(i);Save(b);Sounds(i);}));
        var sliders=Band(box);
        var vol=Dial23(sliders,"Pegel %",0,100,70);var pitch=Dial23(sliders,"Tonhöhe · Halbtöne",-12,12,0);
        var tempo=Dial23(sliders,"Tempo %",50,180,100);var repeat=Dial23(sliders,"Durchläufe",1,6,1);
        var interval=Dial23(sliders,"Abstand ms",50,2000,200,10);var delay=Dial23(sliders,"Bis Sprache ms",0,2000,120,10);
        var flags=Band(box);
        var loop=new CheckBox{Content="Bei anhaltender Gefahr wiederholen",Margin=new Thickness(6)};
        var duck=new CheckBox{Content="Laufende Sprache bei Einzelton absenken",IsChecked=true,Margin=new Thickness(6)};
        flags.Children.Add(loop);flags.Children.Add(duck);
        AlertRoute Route()=>new(mode.SelectedIndex,Pick(),(int)vol.Value,(int)pitch.Value,(int)tempo.Value,(int)repeat.Value,(int)interval.Value,(int)delay.Value,loop.IsChecked==true,duck.IsChecked==true);
        void LoadRoute(AlertRoute r)
        {
            favorites.IsChecked=false;Sounds(r.Tone);mode.SelectedIndex=r.Mode;vol.Value=r.Volume;pitch.Value=r.Pitch;tempo.Value=r.Speed;
            repeat.Value=r.Repeat;interval.Value=r.Interval;delay.Value=r.Delay;loop.IsChecked=r.Loop;duck.IsChecked=r.Duck;
        }
        void Events()
        {
            list.Items.Clear();
            foreach(var a in SignalEvents().DistinctBy(RouteKey))
            {
                string k=RouteKey(a);var r=RouteFor(a);
                string text=(k.StartsWith("stage.")?"Gefahrenstufe · ":"")+a.German+"   /   "+k+"   ·   "+(r==null?"Standard":mode.Items[r.Mode]+(r.Mode is 1 or 2?" · "+signals.Sound(r.Tone).Name:""));
                if(text.Contains(search.Text,StringComparison.CurrentCultureIgnoreCase))list.Items.Add(new ListBoxItem{Content=text,Tag=a});
            }
        }
        search.TextChanged+=(_,_)=>Events();
        list.SelectionChanged+=(_,_)=>{
            if(list.SelectedItems.Count==1&&list.SelectedItem is ListBoxItem {Tag:Announcement a})
            {
                LoadRoute(RouteFor(a)??new(a.Key.StartsWith("stage.")?1:0));
                note.Text=RouteFor(a)==null?"Standard aktiv · bisheriges Verhalten. Zum Ändern Ausgabe wählen und zuweisen.":"Zuweisung geladen";
            }
        };
        var actions=Band(box);
        void Apply(bool clear)=>Safe(()=>{
            if(list.SelectedItems.Count==0)throw new IOException("Zuerst Ereignisse auswählen.");
            var b=Copy();
            foreach(ListBoxItem item in list.SelectedItems)
            {
                var a=(Announcement)item.Tag;
                if(clear)b.Routes.Remove(RouteKey(a));
                else{
                    var r=Route();
                    if(r.Loop&&(!Sustained(a.Key)||r.Mode is not (1 or 2)))throw new IOException("Dauerwiederholung erfordert einen Ton und eine messbare Gefahr, z. B. Rakete, Boost oder Gefahrenstufe.");
                    b.Routes[RouteKey(a)]=r;
                }
            }
            Save(b);Events();
        });
        Cmd(actions,"▶ Ton",()=>Safe(()=>PlaySignal(signals.Sound(Pick()),Route())));
        Cmd(actions,"■ Stopp",()=>{if(signalKey=="")StopSignal();});
        Cmd(actions,"Zuweisen",()=>Apply(false));Cmd(actions,"Standard wiederherstellen",()=>Apply(true));
        var dyn=Band(box);
        var sensor=Choices(dyn,SignalStages.Sensors,0,_=>{});
        Cmd(dyn,"Fünf Gefahrenstufen einrichten",()=>Safe(()=>{
            var b=Copy();int j=0;
            foreach(int l in SignalStages.Levels)b.Routes[SignalStages.Key(sensor.SelectedIndex,l)]=new(l==0?2:1,new[]{0,1,2,15,20}[j++],Loop:l<=5);
            Save(b);Events();search.Text="Gefahrenstufe · "+SignalStages.Sensors[sensor.SelectedIndex];
        }));
        Info23(box,"Stufen bei 50 / 30 / 15 / 5 / 0 %. Zusätzliche Auslöser neben den bestehenden Ansagen. Einzelne Stufen in der Liste anpassen oder auf Standard zurücksetzen. Dauerwiederholung betrifft nur den Ton.");
        var design=Section(host,"02   Warnton-Designer");
        var shape=Band(design);var name=new TextBox{Width=190,MaxLength=46,Text="Eigener Warnton",Margin=new Thickness(4)};shape.Children.Add(name);
        var wave=Choices(shape,Signal.Waves,0,_=>{});
        var paramsRow=Band(design);
        var first=Dial23(paramsRow,"Start Hz",80,3200,880,10);var end=Dial23(paramsRow,"Ende Hz",80,3200,880,10);
        var length=Dial23(paramsRow,"Länge ms",30,1200,170,10);var gap=Dial23(paramsRow,"Pause ms",0,800,80,10);var count=Dial23(paramsRow,"Impulse",1,6,2);
        Signal Designed()=>new(name.Text.Trim(),wave.SelectedIndex,(int)first.Value,(int)end.Value,(int)length.Value,(int)gap.Value,(int)count.Value);
        void Add(Signal t)
        {
            var b=Copy();b.Own.Add(t);Save(b);favorites.IsChecked=false;Sounds(39+b.Own.Count);mode.SelectedIndex=1;note.Text="Ton hinzugefügt · oben mit „Zuweisen“ bestätigen.";
        }
        var buttons=Band(design);
        Cmd(buttons,"▶ Entwurf",()=>Safe(()=>PlaySignal(Designed(),new(Volume:(int)vol.Value))));
        Cmd(buttons,"Zur Bibliothek",()=>Safe(()=>Add(Designed())));
        Cmd(buttons,"WAV / MP3 importieren",()=>Safe(()=>{
            var dlg=new OpenFileDialog{Filter="Audio|*.wav;*.mp3"};
            if(dlg.ShowDialog(this)!=true)return;
            var bytes=ReadClip(dlg.FileName);if(bytes.Length>132300)throw new IOException("Warntöne bis 3 Sekunden.");
            Add(Designed() with{Clip=bytes,Name=Path.GetFileNameWithoutExtension(dlg.FileName)});
        }));
        Cmd(buttons,"Eigenen Ton entfernen",()=>Safe(()=>{
            int id=Pick();if(id<40)throw new IOException("Nur eigene Töne können entfernt werden.");
            if(signals.Routes.Values.Any(r=>r.Tone==id))throw new IOException("Zuerst bestehende Zuweisungen ändern.");
            if(MessageBox.Show(this,signals.Sound(id).Name+" entfernen?","Warntöne",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
            var b=Copy();b.Own.RemoveAt(id-40);
            b.Stars=b.Stars.Where(i=>i!=id).Select(i=>i>id?i-1:i).ToList();
            foreach(var k in b.Routes.Keys.ToArray())if(b.Routes[k].Tone>id)b.Routes[k]=b.Routes[k] with{Tone=b.Routes[k].Tone-1};
            Save(b);Sounds(0);Events();
        }));
        Cmd(buttons,"Profil exportieren",()=>Safe(()=>{
            var dlg=new SaveFileDialog{Filter="Warntonprofil|*.json",FileName="FlightAssist-Warntöne.json"};
            if(dlg.ShowDialog(this)==true)File.WriteAllText(dlg.FileName,JsonSerializer.Serialize(signals));
        }));
        var adaptive=Section(host,"03   Adaptiver Copilot");var phaseRow=Band(adaptive);
        Cmd(buttons,"Profil importieren",()=>Safe(()=>{
            var dlg=new OpenFileDialog{Filter="Warntonprofil|*.json"};if(dlg.ShowDialog(this)!=true)return;
            if(new FileInfo(dlg.FileName).Length>10000000)throw new IOException("Maximal 10 MB.");
            var b=AlertBook.Parse(File.ReadAllText(dlg.FileName));
            if(MessageBox.Show(this,"Gespeicherte Warntöne, Favoriten und Phasen ersetzen?","Import",MessageBoxButton.YesNo)==MessageBoxResult.Yes)
            {Save(b);Refresh();}
        }));

        Info23(adaptive,"Pro Phase festlegen, wie viel gesprochen wird. Dringende Warnungen bleiben zugelassen. Einzelne deaktivierte Ereignisse bleiben aus.");

        void Refresh()
        {
            Sounds(0);Events();phaseRow.Children.Clear();
            for(int i=0;i<CopilotPhase.Phases.Length;i++)
            {
                var k=CopilotPhase.Phases[i];if(k=="eva")continue;
                var col=new StackPanel();phaseRow.Children.Add(col);Info23(col,CopilotPhase.Labels[i]);
                Choices(col,new[]{"Standard","Situativ","Nur dringend","Weniger"},signals.Adaptive.GetValueOrDefault(k),n=>Safe(()=>{var b=Copy();b.Adaptive[k]=n;Save(b);}));
            }
        }
        Refresh();
        AudioTools(host,tab);
        Tabs.SelectionChanged+=(_,e)=>{if(e.OriginalSource==Tabs&&tab.IsSelected)Events();};
        return tab;
    }
}

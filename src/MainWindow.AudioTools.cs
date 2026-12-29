using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using NAudio.Wave;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    private sealed class AuxiliaryLine : IDisposable
    {
        readonly WaveOutEvent wave=new(){DesiredLatency=100};
        readonly RawSourceWaveStream stream;
        public AuxiliaryLine(int device,byte[] samples,int rate,float volume)
        {
            stream=new(new MemoryStream(samples),new WaveFormat(rate,16,1));
            try{wave.DeviceNumber=device;wave.Init(new VolumeWaveProvider16(stream){Volume=volume});wave.Play();}
            catch{Dispose();throw;}
        }
        public void Dispose(){try{wave.Stop();wave.Dispose();}catch{}stream.Dispose();}
    }
    AuxiliaryLine? alertMirror,speechAux;
    int WarnDevice(int speechIndex)
    {
        var name=cockpit25.AlertDevice;
        if(name=="")return speechIndex;
        if(name=="*")return -1;
        var id=Array.IndexOf(Devices(),name);
        if(id<0){Log("Warntongerät fehlt · Sprachausgang aktiv.");return speechIndex;}
        return id;
    }
    bool SameOutput(int a,int b)
    {
        if(a==b)return true;
        if(a>=0&&b>=0)return false;
        try{
            using var api=new NAudio.CoreAudioApi.MMDeviceEnumerator();
            using var current=api.GetDefaultAudioEndpoint(NAudio.CoreAudioApi.DataFlow.Render,NAudio.CoreAudioApi.Role.Multimedia);
            return current.FriendlyName.StartsWith(WaveOut.GetCapabilities(Math.Max(a,b)).ProductName,StringComparison.OrdinalIgnoreCase);
        }catch{return false;}
    }
    int drillEpoch;
    void ClearPractice()
    {
        drillEpoch++;
        if(signalKey=="")StopSignal();
        if(speakingKey is "practice" or "preflight")StopSpeech();
    }
    void AudioTools(Panel host,TabItem tab)
    {
        var bus=Section(host,"Audioausgänge");
        Info23(bus,"Sprache folgt dem vorhandenen Ausgabegerät. Für Töne einen eigenen Ausgang wählen. Kritische Töne ab Priorität 4 können zusätzlich am Sprachausgang laufen. Die Regler wirken zusätzlich zur Gesamtlautstärke.");
        var line=Band(bus);var speaker=Info23(line,"");var targets=new ComboBox{Margin=new Thickness(5),MaxWidth=340};line.Children.Add(targets);
        var both=new CheckBox{Content="Kritische Töne auf beiden",Margin=new Thickness(6),Foreground=ivory,IsChecked=cockpit25.Both};line.Children.Add(both);
        string[] names=Array.Empty<string>();
        void Reload()
        {
            speaker.Text="Sprache · "+(custom.Device==""?"Windows-Standard":custom.Device);
            var selected=targets.SelectedIndex>=0&&targets.SelectedIndex<names.Length?names[targets.SelectedIndex]:cockpit25.AlertDevice;
            var live=Devices();
            names=new[]{"","*"}.Concat(live).ToArray();
            if(!names.Contains(selected))names=names.Append(selected).ToArray();
            targets.ItemsSource=new[]{"Wie Sprache","Windows-Standard"}.Concat(names.Skip(2).Select(n=>live.Contains(n)?n:n+" · fehlt")).ToArray();
            targets.SelectedIndex=Array.IndexOf(names,selected);
        }
        Reload();Cmd(line,"Geräte einlesen",Reload);
        var controls=Band(bus);
        var voice=Dial23(controls,"Sprache %",0,100,cockpit25.SpeechLevel,5);
        var tone=Dial23(controls,"Töne %",0,100,cockpit25.ToneLevel,5);
        var busNote=Info23(bus,"");
        void Pending()=>busNote.Text="Änderungen vor der Hörprobe übernehmen.";
        targets.SelectionChanged+=(_,_)=>{if(targets.SelectedIndex>=0&&targets.SelectedIndex<names.Length&&names[targets.SelectedIndex]!=cockpit25.AlertDevice)Pending();};
        both.Click+=(_,_)=>Pending();tone.ValueChanged+=(_,_)=>Pending();voice.ValueChanged+=(_,_)=>Pending();
        Cmd(controls,"Übernehmen",()=>Guard25(()=>{
            SaveCockpit(cockpit25 with{AlertDevice=names[targets.SelectedIndex],Both=both.IsChecked==true,
                SpeechLevel=(int)voice.Value,ToneLevel=(int)tone.Value});
            busNote.Text=cockpit25.AlertDevice is not ("" or "*")&&!Devices().Contains(cockpit25.AlertDevice)?
                "Gerät fehlt · Töne laufen vorübergehend über den Sprachausgang.":"Für die nächste Ausgabe gespeichert.";
        }));
        Cmd(controls,"Sprache testen",()=>{if(!busy&&signalWave==null)Speak(new("practice","Voice output ready.","Sprachausgabe bereit.",0),true);});
        Cmd(controls,"Ton testen",()=>PlaySignal(Signal.Bank[0],new(Volume:45)));
        Cmd(controls,"Kritischen Ton testen",()=>PlaySignal(Signal.Bank[2],new(Volume:45),null,5));
        var test=Section(host,"Warnton-Konfliktsimulator");
        Info23(test,"Mindestens zwei Gefahren wählen. Der Test spielt ihre Töne in Prioritätsfolge und zeigt die Reihenfolge. Ohne Tonzuweisung wird ein Beispielton verwendet. Deaktivierte Gefahren bleiben stumm. Die echten Einstellungen bleiben erhalten.");
        string[] keys={"missile","pullup","prox","gearwarn","sink","o10","shield25","h10"};
        string[] labels={"Rakete","Hochziehen","Annäherung","Fahrwerk","Sinkrate","Sauerstoff","Schild 25 %","Wasserstoff"};
        int[] defaults={23,20,16,7,8,22,10,3};
        var grid=Band(test);
        for(int i=0;i<keys.Length;i++)Option(grid,labels[i],i is 0 or 4 or 6,_=>{});
        var feedback=Info23(test,"");var buttons=Band(test);bool duckTest=true;
        Option(buttons,"Mit Testansage",true,v=>duckTest=v);
        Cmd(buttons,"Konflikt abspielen",async()=>{
            try{
                if(busy||signalRank>0){feedback.Text="Laufende Ausgabe abwarten.";return;}
                ClearPractice();int ticket=drillEpoch;
                var all=SignalEvents().ToArray();var selected=new List<DrillItem>();
                int i=-1;
                foreach(var c in grid.Children.OfType<CheckBox>())
                {
                    i++;if(c.IsChecked!=true)continue;
                    var a=all.FirstOrDefault(x=>x.Key==keys[i])??new Announcement(keys[i],"",labels[i],2);
                    var route=RouteFor(a);if(route?.Mode==3)continue;
                    bool example=route?.Mode is not (1 or 2);
                    if(example)route=new(Mode:1,Tone:defaults[i],Volume:50);
                    selected.Add(new(a.Key,labels[i]+(example?" (Beispiel)":""),route!.Tone,a,route with{Loop=false}));
                }
                var ordered=AudioDrill.Order(selected);
                if(ordered.Length<2){feedback.Text="Mindestens zwei aktive Gefahren auswählen. Deaktivierte bleiben stumm.";return;}
                var book=signals;
                feedback.Text=string.Join("   →   ",ordered.Select(x=>$"{x.Name} · P{VoicePolicy.Rank(x.Call)}"));
                if(duckTest){
                    Speak(new("practice","Flight Assist. Simulated approach, system check in progress.","Flight Assist. Simulierter Anflug. Die Systemprüfung läuft.",0),true);
                    for(int j=0;j<100&&busy&&output==null&&ticket==drillEpoch;j++)await Task.Delay(50);
                }
                foreach(var x in ordered)
                {
                    if(ticket!=drillEpoch||closing||signalRank>0||busy&&speakingKey!="practice"||!tab.IsSelected||book!=signals)return;
                    PlaySignal(book.Sound(x.Tone),x.Route,null,VoicePolicy.Rank(x.Call));
                    var wave=signalWave;
                    while(wave!=null&&wave==signalWave&&ticket==drillEpoch)await Task.Delay(50);
                    await Task.Delay(180);
                }
            }catch(Exception e){feedback.Text=e.Message;}
        });
        Cmd(buttons,"Test beenden",ClearPractice);
        var quiz=Section(host,"Hörtraining");
        Info23(quiz,"Zwei bis acht Töne mit Strg oder Umschalt markieren. Favoriten und eine Startauswahl sind markiert. Verwechslungen zählen bis zum Zurücksetzen.");
        var bank=new ListBox{Height=132,SelectionMode=SelectionMode.Extended,Margin=new Thickness(4)};quiz.Children.Add(bank);
        var answers=Band(quiz);var stats=Info23(quiz,"");var actions=Band(quiz);
        int right=0,total=0,current=-1,last=-1;var errors=new Dictionary<string,int>();AlertBook? snapshot=null;
        void Populate()
        {
            snapshot=signals;bank.Items.Clear();answers.Children.Clear();current=last=-1;
            foreach(var item in Signal.Bank.Concat(signals.Own))bank.Items.Add(new ListBoxItem{Content=item.Name});
            foreach(var id in signals.Stars.Distinct().Take(8).Concat(new[]{0,7,16,23}).Distinct().Take(Math.Max(4,Math.Min(8,signals.Stars.Count))))((ListBoxItem)bank.Items[id]).IsSelected=true;
        }
        void Hear(){if(busy||signalRank>0){stats.Text="Laufende Ausgabe abwarten.";return;}if(snapshot!=signals){Populate();stats.Text="Tonliste geändert. Neue Runde starten.";return;}if(current>=0)PlaySignal(signals.Sound(current),new(Volume:55),blind:true);}
        void Next()
        {
            if(busy||signalRank>0){stats.Text="Laufende Ausgabe abwarten.";return;}
            if(snapshot!=signals){Populate();stats.Text="Tonliste aktualisiert. Auswahl prüfen.";return;}
            var ids=bank.SelectedItems.Cast<ListBoxItem>().Select(x=>bank.Items.IndexOf(x)).ToArray();
            if(ids.Length is <2 or >8){stats.Text="Bitte zwei bis acht Töne wählen.";return;}
            ClearPractice();
            current=last=ids[AudioDrill.Pick(ids.Length,Array.IndexOf(ids,last),Random.Shared)];
            answers.Children.Clear();stats.Text="Welcher Ton war das?";
            foreach(int id in ids)Cmd(answers,signals.Sound(id).Name,()=>{
                if(current<0)return;
                if(signals!=snapshot){Populate();stats.Text="Tonliste geändert. Neue Runde starten.";return;}
                total++;
                if(id==current)right++;
                else{
                    string pair=signals.Sound(current).Name+" → "+signals.Sound(id).Name;
                    errors[pair]=errors.GetValueOrDefault(pair)+1;
                }
                stats.Text=(id==current?"Richtig":"Gesucht war "+signals.Sound(current).Name)+$"   ·   {right} / {total} richtig"+
                    (errors.Count>0?"\nHäufig verwechselt · "+errors.MaxBy(x=>x.Value).Key:"");
                current=-1;answers.Children.Clear();
            });
            Hear();
        }
        Populate();
        Cmd(actions,"Nächster Ton",Next);Cmd(actions,"Wiederholen",Hear);
        Cmd(actions,"Zurücksetzen",()=>{ClearPractice();errors.Clear();right=total=0;stats.Text="";Populate();});
        Tabs.SelectionChanged+=(_,e)=>{if(e.OriginalSource!=Tabs)return;if(!tab.IsSelected){if(speakingKey!="preflight")ClearPractice();}else{Reload();if(snapshot!=signals)Populate();}};
    }
}

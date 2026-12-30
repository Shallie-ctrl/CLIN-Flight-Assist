using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    private OpsConfig ops=new(),draft=new();

    private Snapshot? snapshot;
    private MonitorData monitor=new();
    private LogReader logTail=new();
    private double pollAt,opsTime=-100;
    private long opsEpoch=-1;
    private string opsShip="",atc="";
    private readonly TextBlock opStatus=new(){TextWrapping=TextWrapping.Wrap,Foreground=Brushes.MediumTurquoise,FontSize=16};
    private readonly TextBlock opNote=new(){TextWrapping=TextWrapping.Wrap,Foreground=Brushes.Khaki};
    private readonly TextBlock opLive=new(){TextWrapping=TextWrapping.Wrap};
    private readonly ListBox opEvents=new(),journalView=new(){Height=270};
    private readonly TextBox query=new();
    private readonly List<JournalRow> journal=new();
    private string OpsFile=>Path.Combine(dataDir,"procedures-v1.json");
    private string JournalFile=>Path.Combine(dataDir,"journal-v1.json");
    private bool badJournal;
    private static readonly Dictionary<string,string> phrases=new(){
        ["Reisedauer"]="Voraussichtliche Reisedauer {0}",["Restzeit"]="Noch {0}",["Distanz"]="Noch {0}",["Flugzeit"]="Flugzeit {0}",
        ["Türen"]="Türen {0}",["Schloss"]="Türen {0}",["Türwarnung"]="Türstatus offen. Bitte prüfen.",
        ["Mission"]="Mission aktualisiert. {0}",["Frist"]="Missionszeit noch {0}",["Kontostand"]="Kontostand {0}",
        ["ATC"]="Hangaranfrage genehmigt",["Stop"]="Prozedur abgebrochen",["Ende"]="Checkliste beendet"};
    private void OpsSay(string key,string value)
    {
        if(!prefs.Enabled||demo||!ops.Enabled||closing)return;
        if(PrivateView.IsChecked==true&&VoicePolicy.PrivateKey("ops."+key))return;
        if(key is "Reisedauer" or "Restzeit" or "Flugzeit" && int.TryParse(value,out int seconds))
        {
            var call=VoiceStudio.TimeCall(key,seconds,ops.Texte.GetValueOrDefault(key));
            if(!string.IsNullOrWhiteSpace(call.English))Enqueue(call,epoch,clock.Elapsed.TotalSeconds,false);
            return;
        }
        if(key=="Kontostand"&&long.TryParse(value,out var balance))
        {
            var call=BalanceSpeech.Call(balance,ops.Texte.GetValueOrDefault(key));
            if(!string.IsNullOrWhiteSpace(call.English))Enqueue(call,epoch,clock.Elapsed.TotalSeconds,false);
            return;
        }
        if(key=="ATC"&&(!ops.Texte.TryGetValue(key,out var atcText)||atcText==phrases[key]))
        {
            Enqueue(FlightVoices.Atc,epoch,clock.Elapsed.TotalSeconds,false);
            return;
        }
        var phrase=ops.Texte.GetValueOrDefault(key,phrases.GetValueOrDefault(key,"{0}"))?.Replace("{0}",value);
        if(string.IsNullOrWhiteSpace(phrase))return;
        Enqueue(new("ops."+key,phrase,phrase,1),epoch,clock.Elapsed.TotalSeconds,false);
    }
    private void TraceOps(string message)
    {
        opEvents.Items.Insert(0,$"{DateTime.Now:HH:mm:ss}   {message}");
        if(opEvents.Items.Count>300)opEvents.Items.RemoveAt(300);
        Log(message);
    }
    private void ResetMonitor()
    {
        monitor=new(){SpeakBooking=SpeakBooking,Say=OpsSay,Add=r=>{if(ops.Verlauf)Record(r);}};
        opsTime=-100;snapshot=null;
    }
    static void Atomic(string path,string text)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try
        {
            File.WriteAllText(temp,text);
            if(File.Exists(path))File.Replace(temp,path,path+".bak");else File.Move(temp,path);
        }
        finally{if(File.Exists(temp))File.Delete(temp);}
    }
    private void InitOperations()
    {
        try{if(File.Exists(OpsFile)){ops=OpsConfig.Parse(File.ReadAllText(OpsFile));}}
        catch{opNote.Text="Konfiguration fehlerhaft. Ersatzwerte aktiv. Vor dem Speichern Original sichern.";ops=new(){Enabled=false};}
        try{if(File.Exists(JournalFile))journal.AddRange(ReadRows(JournalFile));}
        catch{badJournal=true;opNote.Text="Journal unlesbar. Schreibzugriff gesperrt.";}
        draft=OpsConfig.Parse(OpsConfig.Write(ops));
        liveRules.Config=ops;
        ResetMonitor();
        BuildOperations();
    }
    private void UpdateOperations(FlightSample? s,double now,Sc.Game.Telemetry.V1.TelemetryStreamResponse? source)
    {
        if(s?.Data?.Quantum!=4)jumpVoice=null;
        if(liveAudio&&speakingKey=="ops.Reisedauer"&&(s?.Data?.Quantum!=4||!ops.Enabled||!ops.QuantumZeitansagen||!ops.DauerAnsagen||!ops.Quantum))StopSpeech();
        if(!ops.Enabled||!ops.LogLesen||demo||PrivateView.IsChecked==true)displayFeed.ClearHint();
        if(!ops.Enabled){OpsSummary.Text=opLive.Text="";opStatus.Text="Deaktiviert";return;}
        if(now>=pollAt&&ops.LogLesen&&!demo)
        {
            pollAt=now+1;
            List<ShipChannelNotice> notices=new();
            var approvals=logTail.Read(ops.GameLog,displaysOn||crewChannels||greetings.ShipChannel&&(greetings.First||greetings.Return)?notices.Add:null);
            foreach(var stamp in approvals.Distinct())
            {
                if(!ops.ATC||stamp<=lastApproval||stamp>DateTimeOffset.UtcNow.AddMinutes(1))continue;
                lastApproval=stamp;
                if(HangarAssist.CurrentGrant(stamp,DateTimeOffset.UtcNow)&&hangarOptions is {Enabled:true,Automatic:true})hangarGrant=true;
                atc=$"Letzte Hangargenehmigung {stamp.LocalDateTime:dd.MM. HH:mm:ss} · Tor unbekannt";
                TraceOps(atc);
                if(ops.Verlauf)Record(new(stamp,"ATC","Hangaranfrage genehmigt","","Game.log"));
                if(ops.ATCAnsagen&&(DateTimeOffset.UtcNow-stamp).Duration().TotalSeconds<15)OpsSay("ATC","");
            }
            foreach(var notice in notices){if(displaysOn)displayFeed.Boarding(notice,DateTimeOffset.UtcNow);OnShipChannel(notice);if(crewChannels)crewSource.Notice(notice,DateTimeOffset.UtcNow);}
            if(welcomeSection?.IsExpanded==true)refreshGreetingStatus?.Invoke();
        }
        if(s?.Data==null||source is not {} f)
        {
            if(opsTime>=0)
            {
                ResetMonitor();liveRules.Intent="";
                backlog.RemoveAll(b=>b.Call.Key.StartsWith("ops.")&&b.Call.Key!="ops.ATC");
            }
        }
        else
        {
            if(now-opsTime>=1.5||opsEpoch!=epoch||opsShip!=s.ShipClass||s.Data.Pilot!=snapshot?.Flight.Data?.Pilot)
            {

                ResetMonitor();opsEpoch=epoch;opsShip=s.ShipClass;liveRules.Intent="";
            }
            opsTime=now;
            var doors=f.Vehicle?.State?.Doors;
            snapshot=new(s,ops.Select(s.ShipClass+" "+s.Ship),FlightRules.Clearance(s,prefs),ops.Türen?(int?)doors?.OpenState??0:0,ops.Türen?(int?)doors?.LockState??0:0,liveRules.Phase);
            monitor.Feed(f,snapshot,now,ops,false);
        }
        if(!IsVisible)return;
        bool hide=PrivateView.IsChecked==true;
        static string Component(int? value)=>value switch{1=>"eingefahren",2=>"fährt aus",3=>"ausgefahren",4=>"fährt ein",_=>"—"};
        var lines=new List<string>{monitor.Door,hide?"":monitor.Destination,monitor.Trip.View,atc,hide?"":monitor.Mission,hide||!ops.Finanzen||shownBalance==null?"":$"{shownBalance:N0} aUEC"};
        OpsSummary.Text=string.Join("\n",lines.Where(x=>x!=""));
        opLive.Text=(snapshot==null?"Keine aktuellen Daten":$"{snapshot.Hull.Name}   ·   {PhaseLabel}   ·   PROX {s?.Proximity} {(liveRules.Quiet?"(gefiltert)":"")}   ·   Fahrwerk {Component(s?.Gear)}   ·   VTOL {Component(s?.Data?.Vtol)}   ·   Motor {(s?.Data?.Engines switch{true=>"an",false=>"aus",_=>"—"})}   ·   {(s?.Data?.Master switch{1=>"NAV",2=>"SCM",3=>"Stealth",_=>"—"})}")+
            "\n"+OpsSummary.Text+"\nGame.log · "+(ops.LogLesen?logTail.State:"Aus");
    }
    private string PhaseLabel=>liveRules.Intent==""?"Auto · "+liveRules.Phase:"Manuell · "+liveRules.Intent+" / "+liveRules.Phase;
    private DateTimeOffset lastApproval;
    private void SaveOps()
    {
        draft.Validate();
        var text=OpsConfig.Write(draft);
        var copy=OpsConfig.Parse(text);
        Atomic(OpsFile,text);liveRules.Intent="";
        bool resetChannel=ops.GameLog!=copy.GameLog||ops.LogLesen!=copy.LogLesen||ops.Enabled!=copy.Enabled;
        lock(gate){if(ops.Finanzen!=copy.Finanzen||ops.Enabled!=copy.Enabled)cashTracker.Break();ops=copy;liveRules.Config=ops;}
        AutoFinance.IsChecked=ops.Finanzen;StoreCash.IsChecked=ops.GeldSpeichern;
        backlog.RemoveAll(b=>b.Call.Key.StartsWith("ops."));
        if(speakingKey.StartsWith("ops."))StopSpeech();
        if(resetChannel){crewSource.Reset();lock(gate)boarding.ResetChannel();}
        BuildOperations();ResetMonitor();logTail=new();atc="";RefreshRows();
        opNote.Text="Gespeichert · Änderungen aktiv";
    }
    private void SafeOps(Action action)
    {
        try{action();}catch(Exception e){opNote.Text=e.Message;}
    }
    private static TextBlock LabelOps(string text)=>new(){Text=text,TextWrapping=TextWrapping.Wrap,VerticalAlignment=VerticalAlignment.Center};
    private Button Btn(Panel parent,string title,Action action)
    {
        var b=new Button{Content=title,Margin=new Thickness(0,3,7,3),Padding=new Thickness(10,6,10,6)};
        b.Click+=(_,_)=>SafeOps(action);parent.Children.Add(b);return b;
    }
    private void ChooseGameLog()
    {
        var dlg=new OpenFileDialog{Filter="Game.log|*.log"};
        if(dlg.ShowDialog(this)!=true)return;
        if(!LogReader.Local(dlg.FileName,".log"))throw new IOException("Lokale Logdatei auswählen");
        var next=OpsConfig.Parse(OpsConfig.Write(ops));
        next.LogLesen=true;
        next.GameLog=dlg.FileName;
        Atomic(OpsFile,OpsConfig.Write(next));
        lock(gate){ops=next;liveRules.Config=next;}
        draft.LogLesen=true;draft.GameLog=next.GameLog;
        lock(gate)boarding.ResetChannel();
        crewSource.Reset();logTail=new();pollAt=0;
        BuildOperations();opNote.Text="Game.log gespeichert · "+next.GameLog+(ops.Enabled?"":" · Erweiterungen deaktiviert");
    }
    private void BuildOperations()
    {
        OpsHost.Children.Clear();HullHost.Children.Clear();PhraseHost.Children.Clear();JournalHost.Children.Clear();
        var bar=new WrapPanel();
        OpsHost.Children.Add(opLive);OpsHost.Children.Add(bar);OpsHost.Children.Add(opNote);
        Btn(bar,"Speichern",SaveOps);
        Btn(bar,"Export",()=>ExportJson(OpsConfig.Write(draft)));
        Btn(bar,"Import",()=>{
            if(PickJson() is {} file)
            {
                var imported=OpsConfig.Parse(File.ReadAllText(file));
                imported.Sounds=imported.LogLesen=imported.Joystick=imported.Tastatur=false;
                draft=imported;BuildOperations();opNote.Text="Entwurf geladen · Game.log zur Prüfung ausgeschaltet";
            }
        });
        var modeBar=new WrapPanel();
        OpsHost.Children.Add(new Expander{Foreground=ivory,Margin=new Thickness(14,7,6,7),Header="Erweiterte Einstellungen · Flugphase manuell wählen",Content=modeBar});
        Btn(modeBar,"Automatik",()=>{liveRules.Intent="";opNote.Text="Automatische Flugphase aktiv";});
        foreach(var mode in Enum.GetValues<Mode>())Btn(modeBar,mode.ToString(),()=>{
            if(snapshot?.Flight.Active==true&&ops.Enabled){liveRules.Intent=mode.ToString();opNote.Text="Modus · "+mode;}
            else opNote.Text="Aktuelle Pilotendaten erforderlich.";
        });
        void SaveHere(StackPanel host)
        {
            var msg=LabelOps("");
            Btn(host,"Änderungen speichern",()=>{try{SaveOps();MessageBox.Show(this,"Gespeichert","Flight Assist");}catch(Exception e){msg.Text=e.Message;}});
            host.Children.Add(msg);
        }
        SaveHere(HullHost);
        Editor(HullHost,draft.Profile,Defaults.Hulls);
        JournalPage(JournalHost);
        var settings=OpsHost;
        settings.Children.Add(LabelOps("Geschwindigkeiten in m/s, Höhen in Metern. Schwellen mit Komma trennen. WiederholenSek = 0 meldet einmal. Buchführung direkt unter Finanzen aktivieren."));
        Btn(settings,"Game.log wählen",ChooseGameLog);
        BookingControls.Children.Clear();FormOps(settings,draft);Btn(settings,"Überwachung speichern",SaveOps);
        var speechPage=PhraseHost;SaveHere(speechPage);
        speechPage.Children.Add(LabelOps("{0} übernimmt den Messwert. Für Quantum-Zeiten auch {duration}. Sprachabhängige Standardtexte im Reiter Stimme. Leerer Text schaltet die Ansage aus."));
        foreach(var kv in phrases.Where(x=>x.Key is not ("Stop" or "Ende")))
        {
            var t=new TextBox{Text=draft.Texte.GetValueOrDefault(kv.Key,kv.Value)};
            t.TextChanged+=(_,_)=>draft.Texte[kv.Key]=t.Text;
            speechPage.Children.Add(LabelOps(kv.Key));speechPage.Children.Add(t);
        }
        if(opEvents.Parent is Panel parent)parent.Children.Remove(opEvents);
        opEvents.Height=150;JournalHost.Children.Add(opEvents);Btn(JournalHost,"Protokoll leeren",()=>opEvents.Items.Clear());
    }
    private void ExportJson(string text)
    {
        var d=new SaveFileDialog{Filter="JSON|*.json",DefaultExt=".json"};
        if(d.ShowDialog(this)==true)File.WriteAllText(d.FileName,text);
    }
    private string? PickJson()
    {
        var d=new OpenFileDialog{Filter="JSON|*.json"};
        if(d.ShowDialog(this)!=true)return null;
        if(new FileInfo(d.FileName).Length>16000000)throw new IOException("Datei zu groß");
        return d.FileName;
    }
    private static string CaptionOps(string name)=>name switch{
        "Buchungsansage"=>"Ansageinhalt","SaldoAnsagen"=>"Buchungen ansagen","Mindestbetrag"=>"Ab Betrag (aUEC)","EinnahmenAnsagen"=>"Einnahmen","AusgabenAnsagen"=>"Ausgaben",
        "QuantumZeitansagen"=>"Quantum-Zeitansagen aktivieren",
        "DauerAnsagen"=>"Voraussichtliche Reisedauer ansagen",
        "RestzeitAnsagen"=>"Verbleibende Reisezeit ansagen",
        "FlugzeitAnsagen"=>"Flugzeit am Ende ansagen",
        "Enabled"=>"Erweiterungen aktiv","ShowPhase"=>"Flugphase anzeigen","Filter"=>"PROX nach Flugphase filtern",
        "Start"=>"PROX beim Abheben filtern","Landung"=>"PROX beim Landeanflug filtern","Übergabe"=>"PROX beim Absetzen und Aufnehmen filtern",
        "NiedrigM"=>"Tiefflug bis (m)","LangMs"=>"Langdruck (ms)","DoppeltMs"=>"Doppeldruck (ms)",
        "Muster"=>"Schiffsnamen, durch Komma getrennt","Taste"=>"Taste / Joystick","NurProfil"=>"Nur Profil (leer für alle)",
        "GameLog"=>"Game.log (leer für automatische Suche)","Verlauf"=>"Missions- und ATC-Verlauf lokal speichern",
        _=>System.Text.RegularExpressions.Regex.Replace(name,"([a-zäöü])([A-ZÄÖÜ])","$1 $2")};
    private void FormOps(Panel parent,object obj)
    {
        CheckBox? timeSwitch=null;
        foreach(var prop in obj.GetType().GetProperties())
        {
            if(obj is OpsConfig && prop.Name is "Prozeduren" or "SchritteAnsagen" or "Sounds" or "Tastatur" or "Joystick" or "Abbrechen" or "Bestätigen" or "LangMs" or "DoppeltMs" or "Finanzen" or "GeldSpeichern")continue;
            var value=prop.GetValue(obj);var type=prop.PropertyType;
            if(type.IsGenericType)continue;
            if(obj is OpsConfig&&prop.Name is "Enabled" or "Filter" or "Automatik" or "Türen" or "Quantum" or "Missionen" or "SaldoAnsagen" or "LogLesen" or "Prozeduren" or "Tastatur")
            {
                var heading=LabelOps(prop.Name switch{"Enabled"=>"ALLGEMEIN","Filter"=>"FLUGPHASEN","Automatik"=>"SCHIFFSPROFIL","SaldoAnsagen"=>"BUCHUNGEN","Missionen"=>"MISSION UND JOURNAL","LogLesen"=>"GAME.LOG","Tastatur"=>"BELEGUNG",_=>prop.Name.ToUpperInvariant()});
                heading.Foreground=Brushes.MediumTurquoise;heading.Margin=new Thickness(0,14,0,4);parent.Children.Add(heading);
            }
            var row=new DockPanel{Margin=new Thickness(0,3,8,3)};
            string title=CaptionOps(prop.Name);
            void Mirror(System.Windows.Controls.Control source,System.Windows.DependencyProperty property,Control target)
            {
                if(obj is not OpsConfig||prop.Name is not ("SaldoAnsagen" or "Buchungsansage" or "EinnahmenAnsagen" or "AusgabenAnsagen" or "Mindestbetrag"))return;
                target.Margin=new Thickness(5);
                if(target is not CheckBox)BookingControls.Children.Add(LabelOps(title));
                target.SetBinding(property,new System.Windows.Data.Binding(property.Name){Source=source,Mode=System.Windows.Data.BindingMode.TwoWay,UpdateSourceTrigger=System.Windows.Data.UpdateSourceTrigger.PropertyChanged});
                BookingControls.Children.Add(target);
                if(prop.Name=="Mindestbetrag")Cmd(BookingControls,"Speichern",()=>{try{SaveOps();BookState.Text="Überwachung gespeichert";}catch(Exception e){BookState.Text=e.Message;}});
            }
            parent.Children.Add(row);
            if(value is bool flag)
            {
                var check=new CheckBox{Content=title,IsChecked=flag};
                if(prop.Name==nameof(OpsConfig.QuantumZeitansagen))timeSwitch=check;
                else if(timeSwitch!=null&&prop.Name is nameof(OpsConfig.DauerAnsagen) or nameof(OpsConfig.RestzeitAnsagen) or nameof(OpsConfig.FlugzeitAnsagen))
                {
                    check.Margin=new Thickness(22,4,0,4);
                    check.SetBinding(IsEnabledProperty,new System.Windows.Data.Binding("IsChecked"){Source=timeSwitch});
                }
                check.Checked+=(_,_)=>prop.SetValue(obj,true);
                check.Unchecked+=(_,_)=>prop.SetValue(obj,false);
                Mirror(check,CheckBox.IsCheckedProperty,new CheckBox{Content=title});
                row.Children.Add(check);continue;
            }
            var label=LabelOps(title);label.Width=200;row.Children.Add(label);
            if(type.IsEnum)
            {
                var combo=new ComboBox{ItemsSource=Enum.GetValues(type),SelectedItem=value};
                combo.SelectionChanged+=(_,_)=>prop.SetValue(obj,combo.SelectedItem);
                row.Children.Add(combo);Mirror(combo,ComboBox.SelectedItemProperty,new ComboBox{ItemsSource=combo.ItemsSource,Width=130});
            }
            else
            {
                var box=new TextBox{Text=value?.ToString()??""};
                box.TextChanged+=(_,_)=>{
                    if(type==typeof(int))
                    {
                        bool ok=int.TryParse(box.Text,out var n);
                        prop.SetValue(obj,ok?n:int.MinValue);
                        box.Foreground=ok?Brushes.White:Brushes.Salmon;
                    }
                    else prop.SetValue(obj,box.Text);
                };
                row.Children.Add(box);Mirror(box,TextBox.TextProperty,new TextBox{Width=95});
            }
        }
    }
    private void Editor<T>(StackPanel page,List<T> list,Func<List<T>> defaults) where T:class,new()
    {
        page.Children.Add(LabelOps(typeof(T)==typeof(Hull)?"Erster aktiver Treffer gilt. Fähigkeiten bei Unsicherheit auf Unbekannt lassen. Geschwindigkeiten in m/s.":
            "Belegung z. B. Ctrl+F8, J1:B3, J2:B4/Long oder J1:B5/Double. Schritte ziehen oder mit den Pfeilen verschieben. Test simuliert alle aktiven Schritte."));
        var pick=new ComboBox();page.Children.Add(pick);
        var bar=new WrapPanel();page.Children.Add(bar);
        var detail=new StackPanel();page.Children.Add(detail);
        void Reload(int i)
        {
            pick.ItemsSource=null;pick.ItemsSource=list;pick.SelectedIndex=Math.Min(list.Count-1,Math.Max(0,i));
        }
        pick.SelectionChanged+=(_,_)=>{
            detail.Children.Clear();
            if(pick.SelectedItem is not T current)return;
            FormOps(detail,current);

        };
        Btn(bar,"Neu",()=>{list.Add(new T());Reload(list.Count-1);});
        Btn(bar,"Duplizieren",()=>{
            if(pick.SelectedItem is not T current)return;
            var copy=JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(current))!;
            if(copy is Hull h)h.Name+=" Kopie";
            if(copy is Procedure p){p.Name+=" Kopie";p.Taste="";}
            list.Add(copy);Reload(list.Count-1);
        });
        Btn(bar,"Löschen",()=>{if(pick.SelectedIndex>=0){int i=pick.SelectedIndex;list.RemoveAt(i);Reload(i);}});
        Btn(bar,"Standards ergänzen",()=>{
            foreach(var x in defaults())if(!list.Any(v=>v.ToString()==x.ToString()))list.Add(x);
            Reload(0);
        });
        Reload(0);
    }
    private static List<JournalRow> ReadRows(string path)
    {
        var rows=JsonSerializer.Deserialize<List<JournalRow>>(File.ReadAllText(path))??throw new InvalidDataException();
        if(rows.Any(r=>r==null||r.Zeit==default||r.Eintrag==null||r.Mission==null||r.Bereich==null||r.Quelle==null||r.Wert is >1e18m or < -1e18m)||rows.Count>50000)throw new InvalidDataException();
        return rows;
    }
    private void StoreRows(IEnumerable<JournalRow> rows)
    {
        if(badJournal)throw new IOException("Journal schreibgeschützt");
        var next=rows.Distinct().OrderByDescending(x=>x.Zeit).ToList();
        if(next.Count>50000)throw new IOException("Journal voll");
        Atomic(JournalFile,OpsConfig.Write(next));journal.Clear();journal.AddRange(next);RefreshRows();
    }
    private void Record(JournalRow row)=>SafeOps(()=>StoreRows(journal.Append(row)));
    private readonly TextBlock totals=LabelOps("");
    private readonly ComboBox area=new(){ItemsSource=new[]{"Alle","Mission","Ruf","Blaupause","ATC"},SelectedIndex=0};
    private JournalRow[] opsRows=Array.Empty<JournalRow>();
    private bool AreaEnabled(string name)=>ops.Enabled&&(name switch{"Ruf"=>ops.Ruf,"Blaupause"=>ops.Blaupausen,"Mission"=>ops.Missionen,"Finanzen"=>false,"ATC"=>ops.ATC,_=>true});
    private void RefreshRows()
    {
        opsRows=journal.Where(r=>(area.SelectedIndex<=0||r.Bereich==area.SelectedItem as string)&&
            AreaEnabled(r.Bereich)&&
            r.ToString().Contains(query.Text,StringComparison.OrdinalIgnoreCase)).OrderByDescending(r=>r.Zeit).ToArray();
        totals.Text=$"{opsRows.Length} Einträge   ·   {opsRows.Count(r=>r.Bereich=="Blaupause")} Blaupausen";
        journalView.ItemsSource=opsRows.Select(r=>$"{r.Zeit.LocalDateTime:dd.MM.yy HH:mm}   {r.Bereich}   {r.Eintrag}   {r.Wert}   {r.Mission}   ·   {r.Quelle}").ToArray();
    }
    private SelectionChangedEventHandler? previousRowHandler;
    private bool journalBound;
    private void JournalPage(StackPanel page)
    {
        page.Children.Add(LabelOps("Missionen, Ruf, Blaupausen und ATC · Alle Geldbewegungen findest du unter Finanzen."));
        foreach(var x in new FrameworkElement[]{area,query,totals,journalView})
        {if(x.Parent is Panel old)old.Children.Remove(x);page.Children.Add(x);}
        if(!journalBound){area.SelectionChanged+=(_,_)=>RefreshRows();query.TextChanged+=(_,_)=>RefreshRows();journalBound=true;}
        var title=new TextBox();var mission=new TextBox();var amount=new TextBox();
        foreach(var pair in new[]{("Name / Kategorie / Notiz",title),("Mission / Auftraggeber",mission),("Wert oder Änderung (optional)",amount)})
        {page.Children.Add(LabelOps(pair.Item1));page.Children.Add(pair.Item2);}
        if(previousRowHandler!=null)journalView.SelectionChanged-=previousRowHandler;
        previousRowHandler=(_,_)=>{
            if(journalView.SelectedIndex<0)return;
            var r=opsRows[journalView.SelectedIndex];title.Text=r.Eintrag;mission.Text=r.Mission;amount.Text=r.Wert?.ToString()??"";
        };
        journalView.SelectionChanged+=previousRowHandler;
        void SaveRow(bool replace)
        {
            var prev=replace?opsRows.ElementAtOrDefault(journalView.SelectedIndex):null;
            if(replace&&prev==null||prev==null&&area.SelectedIndex<=0||title.Text.Trim()=="")throw new InvalidDataException("Bereich und Eintrag wählen");
            var row=new JournalRow(prev?.Zeit??DateTimeOffset.Now,prev?.Bereich??(string)area.SelectedItem,title.Text.Trim(),mission.Text,"Manuell",amount.Text==""?null:decimal.Parse(amount.Text));
            if(!AreaEnabled(row.Bereich))throw new InvalidDataException("Bereich ist deaktiviert");
            if(row.Wert is >1e18m or < -1e18m)throw new InvalidDataException();
            if(row.Bereich=="Blaupause"&&journal.Any(r=>r!=prev&&r.Bereich==row.Bereich&&r.Eintrag.Equals(row.Eintrag,StringComparison.OrdinalIgnoreCase)))throw new InvalidDataException("Blaupause bereits erfasst");
            StoreRows(journal.Where(r=>r!=prev).Append(row));
        }
        var bar=new WrapPanel();page.Children.Add(bar);
        Btn(bar,"Eintragen",()=>SaveRow(false));Btn(bar,"Korrigieren",()=>SaveRow(true));
        Btn(bar,"Entfernen",()=>{if(opsRows.ElementAtOrDefault(journalView.SelectedIndex) is {} r&&MessageBox.Show(this,"Eintrag entfernen?","Flight Assist",MessageBoxButton.YesNo)==MessageBoxResult.Yes)StoreRows(journal.Where(x=>x!=r));});
        Btn(bar,"Auswahl exportieren",()=>ExportJson(OpsConfig.Write(opsRows)));
        Btn(bar,"Zusammenführen",()=>{if(PickJson() is {} file){var rows=ReadRows(file);ImportLegacy(rows);StoreRows(journal.Concat(rows.Where(x=>x.Bereich!="Finanzen")));}});
        RefreshRows();
    }
}

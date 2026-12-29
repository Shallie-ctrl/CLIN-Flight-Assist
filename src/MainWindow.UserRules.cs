using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    readonly RuleEngine engineRules=new();
    readonly StackPanel ruleHost=new(){Margin=new Thickness(16)};
    readonly TextBlock ruleInfo=LabelOps("");
    RuleBook editing=new(),activeRuleBook=new();
    readonly SortedSet<string> ruleCatalog=new(RuleEngine.Aliases.Keys.Concat(RuleEngine.Labels.Keys).Concat(RuleEngine.Local));
    string RulesFile=>Path.Combine(dataDir,"user-rules-v1.json");
    double ruleScan=-100;
    long ruleGeneration=-1;
    volatile bool rulePrivacy;
    decimal? ruleDelta;
    string rulePilot="";
    int selectedRule;
    bool recovery;
    Dictionary<string,string> currentValues=new();

    // Called with gate held. Do not retain protobuf messages or touch WPF objects here.
    void ScanRules(Sc.Game.Telemetry.V1.TelemetryStreamResponse f,double now)
    {
        var delta=ruleDelta;ruleDelta=null;
        if(now-ruleScan<.2&&delta==null&&ruleGeneration==epoch)return;
        ruleScan=now;
        if(epoch!=ruleGeneration||f.Actor?.State?.PlayerName!=rulePilot)
        {
            engineRules.Reset();ruleGeneration=epoch;rulePilot=f.Actor?.State?.PlayerName??"";
        }
        if(rulePrivacy||(int?)f.Game?.State!=3||f.Actor?.State==null){currentValues=new();engineRules.Reset();return;}
        var values=Inspector.Fields(f);
        RuleEngine.Normalize(values);
        values.Remove("actor.state.uec_balance");
        if(ops.Enabled&&ops.Finanzen&&!bookLocked&&cashTracker.Stable is long balance)
        {
            values["Kontostand (aUEC)"]=balance.ToString(CultureInfo.InvariantCulture);
            if(delta.HasValue)values[RuleEngine.Delta]=delta.Value.ToString(CultureInfo.InvariantCulture);
        }
        values["Laufzeit (min)"]=(now/60).ToString(CultureInfo.InvariantCulture);
        values["Uhrzeit (HH:mm)"]=DateTime.Now.ToString("HH:mm",CultureInfo.InvariantCulture);
        if(liveRules.Phase!="—")values["Flugphase"]=liveRules.Phase;
        currentValues=values;
        ruleCatalog.UnionWith(values.Keys);
        var book=activeRuleBook;
        var entries=book.Profiles[book.Active];
        for(int i=0;i<entries.Count;i++)
        {
            var r=entries[i];
            if(!engineRules.Fire(r,values,now,out var data))continue;
            var call=RuleCall(r,i,data);
            long generation=epoch;
            Dispatcher.BeginInvoke(new Action(()=>{
                if(closing||demo||activeRuleBook!=book||epoch!=generation||clock.Elapsed.TotalSeconds-now>=1.5||PrivateView.IsChecked==true)return;
                if(r.Visual)
                {
                    try{tray.ShowBalloonTip(4500,r.Name,prefs.German?call.German:call.English,System.Windows.Forms.ToolTipIcon.Info);}
                    catch(Exception ex){Log("Regelhinweis · "+ex.Message);}
                }
                if(r.Speech&&prefs.Enabled)Enqueue(call,generation,now,false);
            }));
        }
    }
    static Announcement RuleCall(UserRule r,int index,string[] values)=>
        new("ops.rule."+index,r.Format(false,values),r.Format(true,values),r.Priority){User=r};

    TabItem RulePage()
    {
        try
        {
            rulePrivacy=PrivateView.IsChecked==true;
            if(File.Exists(RulesFile))editing=RuleBook.Read(File.ReadAllText(RulesFile));
            activeRuleBook=RuleBook.Read(editing.Json());
        }
        catch(Exception e){recovery=true;ruleInfo.Text="Laden fehlgeschlagen · Original geschützt · "+e.Message;}
        void Collect(Google.Protobuf.Reflection.MessageDescriptor d,string prefix,int depth)
        {
            if(depth>10)return;
            foreach(var field in d.Fields.InFieldNumberOrder())
            {
                if(field.IsRepeated||field.Name is "player_name" or "shard_id" or "shard_name" or "contract_id" or "uec_balance")continue;
                string path=prefix+field.Name;
                if(field.FieldType==Google.Protobuf.Reflection.FieldType.Message)Collect(field.MessageType,path+".",depth+1);
                else ruleCatalog.Add(path);
            }
        }
        Collect(Sc.Game.Telemetry.V1.TelemetryStreamResponse.Descriptor,"",0);
        DrawRules();
        return new TabItem{Header="Eigene Regeln",Content=new ScrollViewer{Content=ruleHost,VerticalScrollBarVisibility=ScrollBarVisibility.Auto}};
    }

    void DrawRules()
    {
        var root=ruleHost;
        root.Children.Clear();
        var list=editing.Profiles[editing.Active];
        WrapPanel Row(){var row=new WrapPanel{Margin=new Thickness(0,3,0,3)};root.Children.Add(row);return row;}
        void Heading(string s)=>root.Children.Add(new TextBlock{Text=s,FontSize=17,Foreground=Brushes.MediumTurquoise,Margin=new Thickness(0,9,0,5)});
        Button ButtonFor(Panel p,string title,Action action)=>Cmd(p,title,()=>{
            try{action();}catch(Exception e){ruleInfo.Text=e.Message;ruleInfo.BringIntoView();}
        });
        TextBox Input(Panel p,string title,string value,Action<string> changed,int width=155)
        {
            p.Children.Add(LabelOps("  "+title+"  "));
            var t=new TextBox{Text=value,Width=width,Margin=new Thickness(3),VerticalContentAlignment=VerticalAlignment.Center};
            t.TextChanged+=(_,_)=>changed(t.Text.Trim());p.Children.Add(t);return t;
        }
        void Num(Panel p,string label,double value,Action<double> change)=>
            Input(p,label,value.ToString(CultureInfo.InvariantCulture),s=>change(Criterion.Number(s,out double x)?x:-1),65);
        void Int(Panel p,string label,int value,Action<int> change)=>
            Input(p,label,value.ToString(),s=>change(int.TryParse(s,out int x)?x:-1),58);
        ComboBox Pick(Panel p,string[] choices,string current,Action<string> select,int width=180)
        {
            var box=new ComboBox{ItemsSource=choices,SelectedItem=current,Width=width,Margin=new Thickness(4),MaxDropDownHeight=330};
            box.SelectionChanged+=(_,_)=>{if(box.SelectedItem is string s)select(s);};
            p.Children.Add(box);return box;
        }
        Heading("Regelprofile");
        var top=Row();
        Pick(top,editing.Profiles.Keys.ToArray(),editing.Active,s=>{editing.Active=s;selectedRule=0;DrawRules();});
        var name=Input(top,"Name",editing.Active,_=>{});
        void AddProfile(bool rename,bool clone)
        {
            string key=name.Text.Trim();
            if(key.Length is 0 or >80||editing.Profiles.ContainsKey(key))throw new IOException("Neuen, eindeutigen Profilnamen eingeben");
            editing.Profiles.Add(key,rename?list:clone?RuleBook.Read(editing.Json()).Profiles[editing.Active]:new());
            if(rename)editing.Profiles.Remove(editing.Active);
            editing.Active=key;selectedRule=0;DrawRules();
        }
        ButtonFor(top,"Neu",()=>AddProfile(false,false));ButtonFor(top,"Kopieren",()=>AddProfile(false,true));
        ButtonFor(top,"Umbenennen",()=>AddProfile(true,false));
        ButtonFor(top,"Profil löschen",()=>{
            if(editing.Profiles.Count==1)throw new IOException("Ein Profil muss erhalten bleiben");
            if(MessageBox.Show("Profil mit allen Regeln löschen?","Flight Assist",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
            editing.Profiles.Remove(editing.Active);editing.Active=editing.Profiles.Keys.First();selectedRule=0;DrawRules();
        });
        var bar=Row();
        void ActivateRules(){
            string json=editing.Json();var next=RuleBook.Read(json);
            if(recovery){File.Copy(RulesFile,RulesFile+"."+Guid.NewGuid().ToString("N")+".invalid");recovery=false;}
            Atomic(RulesFile,json);
            lock(gate){activeRuleBook=next;engineRules.Reset();}
            backlog.RemoveAll(x=>x.Call.User!=null);
            if(speakingKey.StartsWith("ops.rule."))StopSpeech();
            ruleInfo.Text="Aktiv · "+next.Active+" · "+list.Count(x=>x.Enabled)+" Regeln";DrawRules();
        }
        ButtonFor(bar,"Speichern und aktivieren",ActivateRules).Background=bronze;
        ButtonFor(bar,"Export",()=>{
            string json=editing.Json();RuleBook.Read(json);
            var d=new SaveFileDialog{Filter="Flight Assist Regeln|*.json",FileName="FlightAssist-Regeln.json"};
            if(d.ShowDialog(this)==true)File.WriteAllText(d.FileName,json);
        });
        ButtonFor(bar,"Import",()=>{
            var d=new OpenFileDialog{Filter="Flight Assist Regeln|*.json"};
            if(d.ShowDialog(this)!=true)return;
            if(new FileInfo(d.FileName).Length>16000000)throw new IOException("Datei zu groß");
            var incoming=RuleBook.Read(File.ReadAllText(d.FileName));
            foreach(var pair in incoming.Profiles)
            {
                string key=pair.Key;int n=1;
                while(editing.Profiles.ContainsKey(key))key=pair.Key[..Math.Min(68,pair.Key.Length)]+" ("+(n++)+")";
                editing.Profiles.Add(key,pair.Value);
                if(pair.Key==incoming.Active)editing.Active=key;
            }
            selectedRule=0;ruleInfo.Text="Import als Entwurf · vor Aktivierung prüfen";DrawRules();
        });
        ButtonFor(bar,"Livewerte aktualisieren",DrawRules);
        root.Children.Add(ruleInfo);
        root.Children.Add(LabelOps("Aktiv: "+activeRuleBook.Active+" · Änderungen und Profilwechsel gelten erst nach dem Speichern. Privatmodus pausiert eigene Ausgaben."));
        Heading("Regeln");
        var tools=Row();
        void Add(UserRule item){list.Add(item);selectedRule=list.Count-1;DrawRules();}
        ButtonFor(tools,"+ Regel",()=>Add(new UserRule{Name="Neue Regel",De="Wert {1}",En="Value {1}",Hold=0}));
        ButtonFor(tools,"+ Essen",()=>Add(new UserRule{Name="Essen",Conditions=new(){new(){Field="Essen (%)"}},De="Essen empfohlen. Noch {1} Prozent.",En="Nutrition at {1} percent."}));
        ButtonFor(tools,"+ Trinken",()=>Add(new UserRule()));
        if(list.Count==0){root.Children.Add(LabelOps("Starte mit einer Vorlage oder wähle für eine neue Regel ein beliebiges SDK-Feld."));return;}
        selectedRule=Math.Clamp(selectedRule,0,list.Count-1);
        var r=list[selectedRule];
        var picker=new ComboBox{ItemsSource=list.Select((a,i)=>$"{i+1} · {(a.Enabled?"●":"○")} {a.Name}").ToArray(),SelectedIndex=selectedRule,Width=255};
        picker.SelectionChanged+=(_,_)=>{if(picker.SelectedIndex>=0){selectedRule=picker.SelectedIndex;DrawRules();}};
        tools.Children.Add(picker);
        ButtonFor(tools,"Duplizieren",()=>{
            var copy=RuleBook.Read(editing.Json()).Profiles[editing.Active][selectedRule];
            copy.Enabled=false;Add(copy);
        });
        ButtonFor(tools,"Löschen",()=>{if(MessageBox.Show("Regel löschen?","Flight Assist",MessageBoxButton.YesNo)==MessageBoxResult.Yes){list.Remove(r);DrawRules();}});
        var tags=Row();Input(tags,"Name",r.Name,s=>r.Name=s,210);Option(tags,"Aktiv",r.Enabled,b=>r.Enabled=b);
        Pick(tags,new[]{"UND · alle","ODER · mindestens eine"},r.Any?"ODER · mindestens eine":"UND · alle",s=>r.Any=s.StartsWith("ODER"),210);
        var limits=Row();Input(limits,"Schiff / Klasse",r.Ship,s=>r.Ship=s);Input(limits,"Flugphase",r.Phase,s=>r.Phase=s);
        limits.Children.Add(LabelOps("  leer = alle"));
        Heading("Bedingungen");
        string[] fields;Dictionary<string,string> live;
        lock(gate){fields=RuleEngine.Aliases.Keys.Concat(RuleEngine.Labels.Keys).Concat(RuleEngine.Local).Concat(ruleCatalog).Distinct().ToArray();live=clock.Elapsed.TotalSeconds-ruleScan<1.5&&PrivateView.IsChecked!=true?currentValues:new();}
        int i=0;
        foreach(var c in r.Conditions)
        {
            var row=Row();row.Children.Add(LabelOps("{"+(++i)+"} "));
            var readout=LabelOps("");
            void Display()
            {
                string val=live.GetValueOrDefault(c.Field,"—");
                readout.Text="  "+(val.Length>60?val[..60]+"…":val);
            }
            var box=Pick(row,fields.Append(c.Field).Distinct().ToArray(),c.Field,s=>{c.Field=s;Display();},395);
            Input(row,"Suche","",query=>{
                box.ItemsSource=fields.Where(x=>x.Contains(query,StringComparison.OrdinalIgnoreCase)).Prepend(c.Field).Distinct().ToArray();
                box.SelectedItem=c.Field;
            },110);
            row.Children.Add(readout);Display();
            var condition=Row();
            Pick(condition,Enum.GetNames<Comparison>(),c.Op.ToString(),s=>c.Op=Enum.Parse<Comparison>(s),130);
            Input(condition,"Wert",c.Target,s=>c.Target=s);Num(condition,"Hysterese",c.Margin,x=>c.Margin=x);
            if(r.Conditions.Count>1)ButtonFor(condition,"Entfernen",()=>{r.Conditions.Remove(c);DrawRules();});
        }
        var timing=Row();
        ButtonFor(timing,"+ Bedingung",()=>{r.Conditions.Add(new());DrawRules();});
        Num(timing,"Mindestdauer (s)",r.Hold,x=>r.Hold=x);Num(timing,"Wiederholen (s)",r.Repeat,x=>r.Repeat=x);
        root.Children.Add(LabelOps("0 = einmal je Auslösung. Bei Geändert und Buchung die Mindestdauer auf 0 stellen. Ohne gültigen Wert bleibt die Bedingung inaktiv."));
        Heading("Ausgabe");
        var switches=Row();Option(switches,"Sprache",r.Speech,b=>r.Speech=b);Option(switches,"Windows-Hinweis",r.Visual,b=>r.Visual=b);
        Int(switches,"Priorität 0–2",r.Priority,x=>r.Priority=x);
        Int(switches,"Lautstärke %",r.Volume,x=>r.Volume=x);Int(switches,"Tempo 75–135 %",r.Speed,x=>r.Speed=x);
        var voicesRow=Row();voicesRow.Children.Add(LabelOps("Stimme  "));
        const string standard="Copilot";
        Pick(voicesRow,available.Where(a=>a.Source!="").Select(a=>a.Id).Prepend(standard).Append(r.Voice==""?standard:r.Voice).Distinct().ToArray(),
            r.Voice==""?standard:r.Voice,s=>r.Voice=s==standard?"":s,310);
        root.Children.Add(LabelOps("Platzhalter {1}, {2} … folgen der Reihenfolge der Bedingungen. Optionale IPA ersetzt den gesamten gesprochenen Text."));
        Input(Row(),"DE",r.De,s=>r.De=s,465);Input(Row(),"EN",r.En,s=>r.En=s,465);
        Input(Row(),"IPA DE",r.IpaDe,s=>r.IpaDe=s,435);Input(Row(),"IPA EN",r.IpaEn,s=>r.IpaEn=s,435);
        var bottom=Row();
        ButtonFor(bottom,"Test mit Zielwerten",()=>{
            r.Validate();if(busy&&r.Speech)throw new IOException("Bitte laufende Ansage abwarten");var call=RuleCall(r,selectedRule,r.Conditions.Select(x=>x.Target).ToArray());
            if(r.Visual)tray.ShowBalloonTip(4000,"TEST · "+r.Name,prefs.German?call.German:call.English,System.Windows.Forms.ToolTipIcon.Info);
            if(r.Speech)Speak(call,true);
        });
        ButtonFor(bottom,"Speichern und aktivieren",ActivateRules);
    }
}

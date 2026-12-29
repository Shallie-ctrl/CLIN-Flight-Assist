using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Interop;
using System.Windows.Threading;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    CockpitOptions cockpit25=new();
    string Options25=>Path.Combine(dataDir,"cockpit-v25.json");
    string TrainingFile=>Path.Combine(dataDir,"trainer-v1.json");
    bool badOptions,badTraining,badSounds;
    LandingLog archive=new();
    readonly BackupWatch backupWatch=new();
    readonly InputButtons markButton=new();
    readonly DispatcherTimer markClock=new(){Interval=TimeSpan.FromMilliseconds(35)};
    readonly DispatcherTimer startupCheck=new(){Interval=TimeSpan.FromSeconds(6)};
    OpsConfig markConfig=new(){Tastatur=true,Joystick=true,Abläufe=new(),Bestätigen="",Abbrechen=""};
    Window? backupWindow;
    readonly TextBlock backupValues=new(){Foreground=Brushes.Aquamarine,FontSize=18,Margin=new Thickness(14),LineHeight=28};
    Action? refreshCoach;
    string trainerMessage="";
    volatile int trainingGeneration;
    void LoadCockpit()
    {
        try{if(File.Exists(Options25))cockpit25=CockpitOptions.Parse(File.ReadAllText(Options25));SetMarker(cockpit25.Marker);}
        catch(Exception ex){badOptions=true;cockpit25=new();Log("Cockpit · "+ex.Message);}
        try{if(File.Exists(TrainingFile))archive=LandingLog.Parse(File.ReadAllText(TrainingFile));}
        catch{badTraining=true;trainerMessage="Trainingsarchiv unlesbar. Vor dem Löschen extern sichern.";}
        markClock.Tick+=(_,_)=>{
            if(!closing&&markButton.Poll(markConfig,clock.Elapsed.TotalMilliseconds)!=null)MarkFlight();
        };
        Closed+=(_,_)=>{markClock.Stop();startupCheck.Stop();HideBackup();};
    }
    void SaveCockpit(CockpitOptions value)
    {
        var raw=JsonSerializer.Serialize(value);
        CockpitOptions.Parse(raw);
        if(badOptions&&File.Exists(Options25))File.Copy(Options25,Options25+"."+Guid.NewGuid().ToString("N")+".bak");
        Atomic(Options25,raw);badOptions=false;
        lock(gate)cockpit25=value;
    }
    void SetMarker(string key)
    {
        var config=new OpsConfig{Tastatur=true,Joystick=true,Abläufe=new(),Bestätigen=key,Abbrechen=""};
        InputButtons.Validate(config);
        if(key.Contains('/')||key.Length>40)throw new IOException("Eine einzelne Taste oder Kombination verwenden.");
        markClock.Stop();markButton.Reset();markConfig=config;
        if(key!="")markClock.Start();
    }
    string MarkFlight()
    {
        if(PrivateView.IsChecked==true||demo||!reviewOptions.Record)return "Marke nur im Liveflug mit Aufzeichnung verfügbar.";
        lock(gate)
        {
            if(!review.Mark(clock.Elapsed.TotalSeconds))return "Keine aktuellen Pilotendaten.";
        }
        refreshReview?.Invoke();return "Marke gesetzt · "+DateTime.Now.ToString("HH:mm:ss");
    }

    static readonly string[] fieldNames={"Radarhöhe","Vertikal","Tempo","Schild","Hülle","Fahrwerk","Boost","Wasserstoff","Quantum-Fuel","Sauerstoff"};
    void BackupSettings(Panel body)
    {
        var section=Section(body,"Geräteübergabe   /   Ersatzanzeige am PC");
        Info23(section,"Nach sechs Sekunden ohne Gerätestatus erscheinen die gewählten Werte auf dem Hauptmonitor. Bei Rückkehr verschwinden sie automatisch. Nur zuvor aktive Browser zählen.");
        var checks=Band(section);
        var enabled=new CheckBox{Content="Ersatzanzeige aktiv",Foreground=ivory,IsChecked=cockpit25.Backup,Margin=new Thickness(6)};
        checks.Children.Add(enabled);
        var fields=Band(section);
        for(int i=0;i<fieldNames.Length;i++)
            Option(fields,fieldNames[i],cockpit25.Selected().Contains(CockpitOptions.Fields[i]),_=>{});
        var msg=Info23(section,"");
        Cmd(section,"Übergabe speichern",()=>Guard25(()=>{
            var keys=fields.Children.OfType<CheckBox>().Select((c,i)=>c.IsChecked==true?CockpitOptions.Fields[i]:"").Where(x=>x!="").ToArray();
            if(keys.Length is <1 or >6)throw new IOException("Ein bis sechs Instrumente auswählen.");
            SaveCockpit(cockpit25 with{Backup=enabled.IsChecked==true,BackupFields=keys});BackupTick();msg.Text="Gespeichert";
        }));
    }
    void HideBackup(){if(backupWindow!=null){backupWindow.Content=null;backupWindow.Close();backupWindow=null;}}
    void BackupTick()
    {
        bool on=cockpit25.Backup&&displaysOn&&displayServer!=null&&displayAccess!=null&&!closing;
        var ids=on?displayAccess!.Devices.Select(d=>d.Id).ToArray():Array.Empty<string>();
        if(!backupWatch.Update(on,ids,id=>fleetControl.Latest(id)!=null)||PrivateView.IsChecked==true){HideBackup();return;}
        using var packet=JsonDocument.Parse(displayFeed.Read(false));var row=packet.RootElement;
        if(row.GetProperty("state").GetString()!="live"){HideBackup();return;}
        var values=new List<string>{"ERSATZANZEIGE"};
        foreach(string k in cockpit25.Selected())
        {
            string s="—";
            if(row.TryGetProperty(k,out var v))
            {
                if(v.ValueKind==JsonValueKind.Number)s=v.GetDouble().ToString("0.#")+(k=="radar"?" m":k is "vertical" or "speed"?" m/s":" %");
                else if(k=="gear")s=v.GetString() switch{"IN"=>"oben","OUT"=>"unten","↑"=>"fährt ein","↓"=>"fährt aus",_=>"—"};
            }
            values.Add(fieldNames[Array.IndexOf(CockpitOptions.Fields,k)]+"   "+s);
        }
        backupValues.Text=string.Join("\n",values);
        if(backupWindow!=null)return;
        var area=SystemParameters.WorkArea;
        var w=new Window{Topmost=true,ShowActivated=false,ShowInTaskbar=false,WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,
            AllowsTransparency=true,Background=new SolidColorBrush(Color.FromArgb(229,12,23,30)),Content=backupValues,
            Width=270,SizeToContent=SizeToContent.Height,Left=area.Right-290,Top=area.Top+40};
        w.SourceInitialized+=(_,_)=>{var h=new WindowInteropHelper(w).Handle;PanelSet(h,-20,PanelGet(h,-20)|0x20|0x08000000|0x80);};
        w.Closed+=(_,_)=>{w.Content=null;if(backupWindow==w)backupWindow=null;};
        backupWindow=w;w.Show();
    }
    void SaveLanding(Approach a,int generation)
    {
        if(generation!=trainingGeneration||badTraining||!cockpit25.Train||!reviewOptions.Record||PrivateView.IsChecked==true)return;
        if(!archive.Add(a,DateTime.Now))return;
        try{Atomic(TrainingFile,JsonSerializer.Serialize(archive));trainerMessage="";}
        catch(Exception ex){trainerMessage="Nur im Arbeitsspeicher · "+ex.Message;}
        refreshCoach?.Invoke();
        if(!cockpit25.Coach||!prefs.Enabled||closing||archive.Stats(a.Model,cockpit25.Goal,cockpit25.SideGoal)?.Change is not int delta)return;
        string de=delta==0?"Deine mittlere Sinkrate ist gleich geblieben.":$"Deine mittlere Sinkrate ist um {Math.Abs(delta)} Prozent "+(delta<0?"gesunken.":"gestiegen.");
        string en=delta==0?"Average descent rate unchanged.":$"Average descent rate "+(delta<0?"decreased":"increased")+$" by {Math.Abs(delta)} percent.";
        lock(gate)
        {
            if(latest?.Landed==true&&clock.Elapsed.TotalSeconds-received<1.5)
                Enqueue(new("ops.Trainer",en,de,0),epoch,clock.Elapsed.TotalSeconds,false);
        }
    }
    void CockpitSwitch(Panel panel,string title,Func<CockpitOptions,bool> read,Func<CockpitOptions,bool,CockpitOptions> change,Action? saved=null)
    {
        var control=new CheckBox{Content=title,IsChecked=read(cockpit25),Margin=new Thickness(6),Foreground=ivory};
        control.Click+=(_,_)=>Guard25(()=>{
            try{SaveCockpit(change(cockpit25,control.IsChecked==true));saved?.Invoke();}
            finally{control.IsChecked=read(cockpit25);}
        });
        panel.Children.Add(control);
    }
    void TrainingControls(Panel host)
    {
        var box=Section(host,"Persönlicher Flugtrainer");
        Info23(box,"Speichert bis zu 2.000 vollständige Landungen lokal. Die Ziele gelten für alle Modelle. Für den Trend werden je Modell die letzten fünf mit den fünf vorherigen Landungen verglichen.");
        var opts=Band(box);
        CockpitSwitch(opts,"Über Sitzungen speichern",o=>o.Train,(o,v)=>o with{Train=v},()=>{trainingGeneration++;refreshCoach?.Invoke();});
        CockpitSwitch(opts,"Trend ansagen",o=>o.Coach,(o,v)=>o with{Coach=v});
        var goals=Band(box);
        Info23(goals,"Sinkziel");
        Choices(goals,Enumerable.Range(1,12).Select(i=>$"{i*.5:0.0} m/s").ToArray(),(int)(cockpit25.Goal*2)-1,
            i=>Guard25(()=>{SaveCockpit(cockpit25 with{Goal=(i+1)*.5});refreshCoach?.Invoke();}));
        Info23(goals,"Horizontal bis");
        Choices(goals,Enumerable.Range(1,15).Select(i=>$"{i} m/s").ToArray(),(int)cockpit25.SideGoal-1,
            i=>Guard25(()=>{SaveCockpit(cockpit25 with{SideGoal=i+1});refreshCoach?.Invoke();}));
        var models=new ComboBox{Margin=new Thickness(5),MinWidth=185};goals.Children.Add(models);
        var result=Info23(box,"");var recent=Info23(box,"");
        void Stats()
        {
            string model=models.SelectedItem as string??"";
            var stats=archive.Stats(model,cockpit25.Goal,cockpit25.SideGoal);
            result.Text=trainerMessage+"\n"+(stats?.Summary()??"Noch keine vollständigen Landungen.");
            recent.Text=string.Join("\n",archive.Rows.Where(x=>x.Model==model).Reverse().Take(5)
                .Select(x=>$"{x.At:dd.MM.yy HH:mm}     ↓ {x.Sink:0.00} m/s     → {x.Side:0.00} m/s   "+(x.Sink<=cockpit25.Goal&&x.Side<=cockpit25.SideGoal?"✓":"")));
        }
        models.SelectionChanged+=(_,_)=>Stats();
        bool hidden=false;
        refreshCoach=()=>{
            hidden=PrivateView.IsChecked==true;
            models.Visibility=result.Visibility=recent.Visibility=hidden?Visibility.Collapsed:Visibility.Visible;
            if(hidden)return;
            var old=models.SelectedItem as string;
            var all=archive.Rows.AsEnumerable().Reverse().Select(x=>x.Model).Distinct().ToArray();
            models.ItemsSource=all;models.SelectedIndex=old!=null&&all.Contains(old)?Array.IndexOf(all,old):all.Length>0?0:-1;Stats();
        };
        PrivateView.Checked+=(_,_)=>refreshCoach();PrivateView.Unchecked+=(_,_)=>refreshCoach();refreshCoach();
        Cmd(box,"Trainingsdaten löschen",()=>Guard25(()=>{
            if(MessageBox.Show(this,"Alle gespeicherten Trainingswerte und die Sicherung löschen?","Flugtrainer",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
            trainingGeneration++;File.Delete(TrainingFile);File.Delete(TrainingFile+".bak");archive=new();badTraining=false;trainerMessage="";refreshCoach();
        }));
    }
    void MarkerControls(Panel box,Action goLive)
    {
        Info23(box,"Marke im Spiel · z. B. J2:B4 oder Ctrl+F8. Leeres Feld deaktiviert die Taste. Nur bei Star Citizen im Vordergrund. In der Ereignisliste springt eine Marke fünf Sekunden zurück.");
        var row=Band(box);var key=new TextBox{Text=cockpit25.Marker,Width=130,Margin=new Thickness(4)};row.Children.Add(key);
        var result=Info23(box,"");
        Cmd(row,"Taste speichern",()=>Guard25(()=>{
            var k=key.Text.Trim();var old=cockpit25.Marker;
            try{SetMarker(k);SaveCockpit(cockpit25 with{Marker=k});}catch{SetMarker(old);throw;}
            result.Text=k==""?"Taste deaktiviert":"Aktiv · "+k;
        }));
        Cmd(row,"Marke setzen",()=>{goLive();result.Text=MarkFlight();});
    }
}

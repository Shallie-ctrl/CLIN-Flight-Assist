using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
namespace Clin.FlightAssist;
public partial class MainWindow
{
    private WorkspaceOptions workspace=new();
    private string WorkspaceFile=>Path.Combine(dataDir,"hud-library.json");
    private bool libraryBlocked;
    private string autoHull="",lastContract="";
    private double missionUntil;
    private long checkedTimers=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    private IEnumerable<KeyValuePair<int,ScreenPanel>> HudItems()=>hud.Append(new(17,panels[0])).Append(new(18,panels[1]));
    private void ReadWorkspace()
    {
        try
        {
            if(File.Exists(WorkspaceFile)){workspace=WorkspaceOptions.Parse(File.ReadAllText(WorkspaceFile));return;}
            foreach(int id in new[]{22,23,28})
            {
                var c=hud[id].Config;
                if(c.Due is long due)workspace.Timers.Add(new(Guid.NewGuid(),id,c.TimerName??"",due));
            }
            StoreWorkspace(workspace);
        }
        catch(Exception ex){libraryBlocked=true;Log("HUD · "+ex.Message);}
    }
    private void StoreWorkspace(WorkspaceOptions next)
    {
        if(libraryBlocked)throw new IOException("HUD-Bibliothek ist schreibgeschützt. Datei prüfen.");
        var json=JsonSerializer.Serialize(next);
        var validated=WorkspaceOptions.Parse(json);
        Atomic(WorkspaceFile,json);workspace=validated;
    }
    private void EditWorkspace(Action<WorkspaceOptions> edit)
    {
        var next=WorkspaceOptions.Parse(JsonSerializer.Serialize(workspace));
        edit(next);StoreWorkspace(next);
    }
    private static HudLook Snapshot(PanelOptions c)=>new(c.Style,c.X,c.Y,c.Scale,c.Alpha,c.BackgroundAlpha,c.Color,
        c.Locked,c.Game,c.Heading,c.Symbol,c.Back,c.Frame,c.Seconds,c.Date,c.Day,c.AutoStart,c.AutoEnd,c.AutoLanding,
        c.Detail,c.Arrival,c.Distance,c.Percent,c.Group,c.LastStyle);
    private void RecallLayout(string key,bool initial=false)
    {
        var layout=workspace.Layouts[key];workspace.Active=key;
        foreach(var (id,p) in HudItems())
        {
            var c=p.Config;var v=layout[id];
            c.LastStyle=v.LastStyle;c.Group=v.Group;c.Style=v.Style;c.Scale=v.Size;c.Color=v.Color;c.Alpha=v.Text;c.BackgroundAlpha=v.Background;
            c.Locked=v.Locked;c.Game=v.Game;c.Symbol=v.Symbol;c.Heading=v.Heading;c.Frame=v.Frame;c.Back=v.Back;
            c.Seconds=v.Seconds;c.Date=v.Date;c.Day=v.Day;c.AutoStart=v.AutoStart;c.AutoEnd=v.AutoEnd;
            c.AutoLanding=v.AutoLanding;c.Detail=v.Detail;c.Distance=v.Distance;c.Percent=v.Percent;c.Arrival=v.Arrival;
            p.Manual=p.Hidden=p.Preview=p.WasFlying=false;
            c.X=v.X;c.Y=v.Y;
            if(p.Float is Window w){w.Left=v.X;w.Top=v.Y;StylePanel(p);}
        }
        if(!initial){RecallHover();SavePanels();BuildWidgets();}
    }
    private void LayoutEditor(Panel host)
    {
        var area=Section(host,"HUD-Profile");
        var note=LabelOps(libraryBlocked?"Bibliothek gesperrt · hud-library.json prüfen":"Änderungen werden im aktiven HUD gespeichert. Timer und Tastenkürzel gelten für alle HUDs.");
        area.Children.Add(note);
        if(libraryBlocked)return;
        var row=new WrapPanel();area.Children.Add(row);
        void Run(Action a){try{a();}catch(Exception e){note.Text=e.Message;}}
        void Refresh()=>BuildWidgets();
        string Key()=>workspace.Active;
        var keys=workspace.Layouts.Keys.OrderBy(x=>x).ToArray();
        Choices(row,keys,Array.IndexOf(keys,Key()),i=>Run(()=>RecallLayout(keys[i])));
        var name=new TextBox{MaxLength=60,Width=185,Margin=new Thickness(4),Text=Key(),ToolTip="Name für neues oder umbenanntes HUD"};
        row.Children.Add(name);
        string NewName()
        {
            var key=name.Text.Trim();
            if(key.Length==0||key.Any(char.IsControl))throw new InvalidDataException("Namen eingeben");
            return workspace.FreeName(key);
        }
        void Add(string key,Dictionary<int,HudLook> layout,HoverOptions? settings=null)
        {
            EditWorkspace(w=>{w.Layouts.Add(key,layout);w.HoverProfiles[key]=settings?.Profile()??new HoverOptions{Enabled=false};});RecallLayout(key);
        }
        Cmd(row,"Neu · leer",()=>Run(()=>Add(NewName(),DefaultLayout(Array.Empty<int>()))));
        Cmd(row,"Duplizieren",()=>Run(()=>Add(NewName(),CaptureHud(),hover)));
        Cmd(row,"Umbenennen",()=>Run(()=>{EditWorkspace(w=>w.Rename(Key(),name.Text.Trim()));Refresh();}));
        Cmd(row,"Löschen",()=>Run(()=>{
            var key=Key();
            if(workspace.Layouts.Count==1)throw new InvalidDataException("Letztes Profil kann nicht gelöscht werden.");
            if(MessageBox.Show(this,key+" und seine Zuordnungen löschen?","Flight Assist",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
            EditWorkspace(w=>{w.Layouts.Remove(key);w.HoverProfiles.Remove(key);w.Active=w.Layouts.Keys.First();
                foreach(var ship in w.Ships.Where(x=>x.Value==key).Select(x=>x.Key).ToList())w.Ships.Remove(ship);});
            RecallLayout(Key());
        }));
        Cmd(row,"Importieren",()=>Run(()=>{
            var pick=new Microsoft.Win32.OpenFileDialog{Filter="HUD (*.json)|*.json"};
            if(pick.ShowDialog(this)!=true)return;
            if(new FileInfo(pick.FileName).Length>262144)throw new InvalidDataException("Maximal 256 KB");
            var data=HudExchange.Read(File.ReadAllText(pick.FileName));
            Add(workspace.FreeName(data.Name),data.Items,data.Hover);
        }));
        Cmd(row,"Exportieren",()=>Run(()=>{
            var pick=new Microsoft.Win32.SaveFileDialog{Filter="HUD (*.json)|*.json",FileName="FlightAssist-HUD.json",OverwritePrompt=true};
            if(pick.ShowDialog(this)==true)Atomic(pick.FileName,JsonSerializer.Serialize(new HudExchange(1,Key(),CaptureHud()){Hover=hover.Profile()}));
        }));
        var templates=HudRules.Layouts.Keys.ToArray();
        var defaults=Choices(row,templates,Math.Max(0,Array.IndexOf(templates,Key())),_=>{});
        defaults.ToolTip="Standardprofil zum Zurücksetzen wählen";
        Cmd(row,"Standard wiederherstellen",()=>Run(()=>{
            var key=templates[defaults.SelectedIndex];
            if(workspace.Layouts.ContainsKey(key)&&MessageBox.Show(this,key+" zurücksetzen? Der bisherige Stand bleibt als Kopie erhalten.","Flight Assist",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
            EditWorkspace(w=>{
                if(w.Layouts.TryGetValue(key,out var old))
                {
                    var backup=w.FreeName(key+" · Sicherung");w.Layouts.Add(backup,old);
                    if(w.HoverProfiles.TryGetValue(key,out var look))w.HoverProfiles[backup]=look.Profile();
                }
                w.HoverProfiles[key]=new HoverOptions();
                w.Layouts[key]=DefaultLayout(HudRules.Layouts[key]);
            });
            RecallLayout(key);
        }));
        var panel=new StackPanel();
        area.Children.Add(new Expander{Foreground=ivory,Margin=new Thickness(14,9,6,9),Header="Meine HUD-Layouts und Schiffszuordnung",Content=panel});
        row=new WrapPanel();panel.Children.Add(row);
        Option(panel,"Bei Schiffswechsel automatisch laden",workspace.Automatic,x=>Run(()=>{EditWorkspace(w=>w.Automatic=x);autoHull="";}));
        Cmd(row,"Aktivem Schiff zuordnen",()=>Run(()=>{
            if(demo||latest?.Data?.Pilot!=true||clock.Elapsed.TotalSeconds-received>=1.5||string.IsNullOrWhiteSpace(activeShip)||latest.ShipClass!=activeShip)throw new InvalidDataException("Keine Schiffskennung verfügbar");
            EditWorkspace(w=>w.Ships[activeShip]=Key());autoHull="";Refresh();
        }));
        foreach(var pair in workspace.Ships)
            Cmd(panel,pair.Key+"  →  "+pair.Value+"   ·   Zuordnung lösen",()=>Run(()=>{EditWorkspace(w=>w.Ships.Remove(pair.Key));Refresh();}));
        Option(panel,"Auftrag nur nach Änderungen für 12 Sekunden zeigen",workspace.MissionPopup,x=>Run(()=>EditWorkspace(w=>w.MissionPopup=x)));
        Option(panel,"Fällige Timer zusätzlich im Windows-Tray melden",workspace.TimerNotice,x=>Run(()=>EditWorkspace(w=>w.TimerNotice=x)));
    }
    private void TimerEditor(Panel area,int type,TextBlock note)
    {
        var tools=new WrapPanel();area.Children.Add(LabelOps("Bezeichnung und Minuten · der Stil unten steuert die Sichtbarkeit"));
        area.Children.Add(tools);
        var title=new TextBox{Width=175,MaxLength=36,Margin=new Thickness(3)};
        var minutes=new TextBox{Text="60",Width=75,Margin=new Thickness(3)};
        if(type==28)area.Children.Add(LabelOps("Raffinerie · Auftrag manuell starten. Titel und verbleibende Zeit in Minuten eingeben. 42 Stunden entsprechen 2520 Minuten."));
        title.ToolTip="Titel";minutes.ToolTip="Restlaufzeit in Minuten";
        tools.Children.Add(title);tools.Children.Add(minutes);
        var list=new StackPanel();area.Children.Add(list);
        void Change(Action<WorkspaceOptions> action)
        {
            try{EditWorkspace(action);note.Text="Timer gespeichert";Draw();}
            catch(Exception e){note.Text=e.Message;}
        }
        void Draw()
        {
            list.Children.Clear();
            foreach(var t in workspace.Timers.Where(t=>t.Type==type).OrderBy(t=>t.End))
            {
                var row=new WrapPanel();list.Children.Add(row);
                row.Children.Add(LabelOps(t.Label+"  ·  "+DateTimeOffset.FromUnixTimeMilliseconds(t.End).LocalDateTime.ToString("g")));
                Cmd(row,"Entfernen",()=>Change(w=>w.Timers.RemoveAll(x=>x.Id==t.Id)));
            }
        }
        Cmd(tools,"Hinzufügen",()=>Change(w=>{
            if(!int.TryParse(minutes.Text,out int n))throw new InvalidDataException("Ganze Minuten eingeben");
            w.Timers.Add(CountdownEntry.Create(type,title.Text,n,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()));
        }));
        Cmd(tools,"Erledigte entfernen",()=>Change(w=>w.Timers.RemoveAll(x=>x.Type==type&&x.End<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())));
        Draw();
    }
    private void WorkspaceTick(FlightSample? s,string contract,double now,long ms,bool priv)
    {
        if(s!=null)
        {
            if(contract!=lastContract){lastContract=contract;missionUntil=now+12;}
            if(workspace.Automatic&&!editingWidgets&&s.Data?.Pilot==true&&autoHull!=s.ShipClass)
            {
                autoHull=s.ShipClass;
                if(workspace.Ships.TryGetValue(autoHull,out var key)&&key!=workspace.Active)RecallLayout(key);
            }
        }
        if(s?.Data?.Pilot==false)autoHull="";
        var count=workspace.Timers.Count(x=>x.End>checkedTimers&&x.End<=ms);
        checkedTimers=Math.Max(checkedTimers,ms);
        if(count>0&&!priv&&!hideAll&&workspace.TimerNotice)
            tray.ShowBalloonTip(5000,"Flight Assist",count+" Timer abgelaufen",System.Windows.Forms.ToolTipIcon.Info);
    }
}

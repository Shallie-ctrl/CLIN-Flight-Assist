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
        c.Detail,c.Arrival,c.Distance,c.Percent,c.Group);
    private void RecallLayout(string key)
    {
        var layout=workspace.Layouts[key];
        foreach(var (id,p) in HudItems())
        {
            var c=p.Config;var v=layout[id];
            c.Group=v.Group;c.Style=v.Style;c.Scale=v.Size;c.Color=v.Color;c.Alpha=v.Text;c.BackgroundAlpha=v.Background;
            c.Locked=v.Locked;c.Game=v.Game;c.Symbol=v.Symbol;c.Heading=v.Heading;c.Frame=v.Frame;c.Back=v.Back;
            c.Seconds=v.Seconds;c.Date=v.Date;c.Day=v.Day;c.AutoStart=v.AutoStart;c.AutoEnd=v.AutoEnd;
            c.AutoLanding=v.AutoLanding;c.Detail=v.Detail;c.Distance=v.Distance;c.Percent=v.Percent;c.Arrival=v.Arrival;
            p.Manual=p.Hidden=p.Preview=p.WasFlying=false;
            c.X=v.X;c.Y=v.Y;
            if(p.Float is Window w){w.Left=v.X;w.Top=v.Y;StylePanel(p);}
        }
        SavePanels();BuildWidgets();
    }
    private void LayoutEditor(Panel host)
    {
        var panel=new StackPanel();
        host.Children.Add(new Expander{Header="Meine HUD-Layouts und Schiffszuordnung",Content=panel});
        var note=LabelOps(libraryBlocked?"Bibliothek konnte nicht geladen werden":"Speichert Positionen, Stile und Sichtbarkeit. Tasten und laufende Timer bleiben unabhängig.");
        panel.Children.Add(note);
        var row=new WrapPanel();panel.Children.Add(row);
        var keys=workspace.Layouts.Keys.OrderBy(x=>x).ToArray();
        var name=new TextBox{MaxLength=60,Width=190,Margin=new Thickness(4)};
        var list=Choices(row,keys,keys.Length==0?-1:0,i=>name.Text=keys[i]);
        name.Text=keys.FirstOrDefault()??"";row.Children.Add(name);
        string Key()=>list.SelectedItem as string??throw new InvalidDataException("Layout auswählen");
        void Run(Action a){try{a();}catch(Exception e){note.Text=e.Message;}}
        void Refresh(){BuildWidgets();}
        Cmd(row,"Speichern unter",()=>Run(()=>{
            var key=name.Text.Trim();
            if(key.Length==0)throw new InvalidDataException("Namen eingeben");
            if(workspace.Layouts.ContainsKey(key)&&MessageBox.Show(this,key+" ersetzen?","CLIN",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
            EditWorkspace(w=>w.Layouts[key]=HudItems().ToDictionary(x=>x.Key,x=>Snapshot(x.Value.Config)));
            Refresh();
        }));
        Cmd(row,"Laden",()=>Run(()=>RecallLayout(Key())));
        Cmd(row,"Löschen",()=>Run(()=>{
            string key=Key();
            if(MessageBox.Show(this,key+" und seine Zuordnungen löschen?","CLIN",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
            EditWorkspace(w=>{w.Layouts.Remove(key);foreach(var ship in w.Ships.Where(x=>x.Value==key).Select(x=>x.Key).ToList())w.Ships.Remove(ship);});
            Refresh();
        }));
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
                if(workspace.Ships.TryGetValue(autoHull,out var key))RecallLayout(key);
            }
        }
        if(s?.Data?.Pilot==false)autoHull="";
        var count=workspace.Timers.Count(x=>x.End>checkedTimers&&x.End<=ms);
        checkedTimers=Math.Max(checkedTimers,ms);
        if(count>0&&!priv&&!hideAll&&workspace.TimerNotice)
            tray.ShowBalloonTip(5000,"CLIN",count+" Timer abgelaufen",System.Windows.Forms.ToolTipIcon.Info);
    }
}

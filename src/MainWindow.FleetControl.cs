using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    volatile bool displaysOn;
    Sc.Game.Telemetry.V1.TelemetryStreamResponse? operationPacket;
    readonly DisplayFleet fleetControl=new();
    string fleetLast="",fleetList="",fleetCandidate="";
    double fleetSince;
    CockpitGroups groups=new();
    readonly WrapPanel thumbnails=new();
    readonly ComboBox fleetSource=new(){MinWidth=150,Margin=new Thickness(4)},fleetTarget=new(){MinWidth=150,Margin=new Thickness(4)};
    Action? updateFleetPick;
    readonly TextBlock fleetStatus=LabelOps("");
    string GroupFile=>DisplayPath("cockpit-groups.json");
    Dictionary<string,string> FleetNames()
    {
        var devices=displayWindows.Keys.ToDictionary(k=>k,k=>k.Replace(@"\\.\DISPLAY","Monitor "));
        if(displayServer!=null&&displayAccess!=null)
            foreach(var d in displayAccess.Devices.Where(d=>displayAccess.Online(d.Id)))devices[d.Id]=d.Name+" · "+d.Id[..4];
        return devices;
    }
    void FleetControls(Panel host)
    {
        try{if(File.Exists(GroupFile))groups=CockpitGroups.Parse(File.ReadAllText(GroupFile));}
        catch{displayNote.Text="Cockpitprofile unlesbar. Vor dem Speichern Sicherung prüfen.";}
        var body=Section(host,"Display-Manager   /   Cockpitprofile");
        Info23(body,"Aktive Anzeigen erscheinen hier mit Browsergröße, Verbindung und vereinfachter Live-Vorschau. Wähle je Tätigkeit die gewünschte Seite für jedes Ziel. „Eigene Automatik“ gibt die Anzeige wieder frei. Kopiert wird die Kachelseite, auch wenn gerade eine Großansicht sichtbar ist.");
        body.Children.Add(thumbnails);body.Children.Add(fleetStatus);
        void Save(CockpitGroups next)
        {
            var json=JsonSerializer.Serialize(next);var validated=CockpitGroups.Parse(json);
            Atomic(GroupFile,json);groups=validated;fleetLast="";FleetTick();
        }
        CockpitGroups Copy()=>CockpitGroups.Parse(JsonSerializer.Serialize(groups));
        var controls=Band(body);Info23(controls,"Profil");
        var group=Choices(controls,CopilotPhase.Labels,Math.Max(0,Array.IndexOf(CopilotPhase.Phases,groups.Active)),_=>updateFleetPick?.Invoke());
        string Name()=>CopilotPhase.Phases[group.SelectedIndex];
        Info23(controls,"Ziel");controls.Children.Add(fleetTarget);
        var page=Choices(controls,new[]{"Eigene Automatik"}.Concat(CopilotPhase.Labels).Append("Systeme").Append("Control Deck").Append("Energie").Append("Flight Deck").ToArray(),0,_=>{});
        string? Selected(ComboBox c)=>(c.SelectedItem as ComboBoxItem)?.Tag as string;
        updateFleetPick=()=>{if(Selected(fleetTarget) is string id)page.SelectedIndex=Math.Max(0,Array.IndexOf(DisplayFleet.Pages,groups.Page(Name(),id)));};
        fleetTarget.SelectionChanged+=(_,_)=>updateFleetPick();
        Cmd(controls,"Seite zuweisen",()=>SafeOps(()=>{
            if(Selected(fleetTarget) is not string id)throw new IOException("Zielgerät auswählen.");
            var next=Copy();if(!next.Groups.ContainsKey(Name()))next.Groups[Name()]=new();
            if(page.SelectedIndex==0)next.Groups[Name()].Remove(id);
            else next.Groups[Name()][id]=DisplayFleet.Pages[page.SelectedIndex];
            Save(next);displayNote.Text="Seite gespeichert · Profil aktivieren oder automatisch umschalten.";
        }));
        var actions=Band(body);
        var auto=new CheckBox{Content="Automatisch nach Flugphase",IsChecked=groups.Auto,Margin=new Thickness(6),Foreground=ivory};
        actions.Children.Add(auto);
        auto.Click+=(_,_)=>{SafeOps(()=>{var n=Copy();n.Auto=auto.IsChecked==true;Save(n);});auto.IsChecked=groups.Auto;};
        void Select(string key){SafeOps(()=>{var n=Copy();n.Active=key;n.Auto=false;Save(n);});auto.IsChecked=groups.Auto;}
        Cmd(actions,"Profil auf allen aktivieren",()=>Select(Name()));Cmd(actions,"Freigeben",()=>Select(""));
        var cp=Band(body);Info23(cp,"Kachelseite von");cp.Children.Add(fleetSource);
        Cmd(cp,"An gewähltes Ziel kopieren",()=>{
            displayNote.Text=Selected(fleetSource) is string a&&Selected(fleetTarget) is string b&&fleetControl.Copy(a,b)?
                "Kopie angeboten · auf dem Zielgerät bestätigen.":"Zwei verschiedene aktive Geräte mit Vorschau auswählen.";
        });
    }
    void FleetTick()
    {
        if(!displaysOn)return;
        var devices=FleetNames();string ids=string.Join("|",devices.Keys);
        var basis=displayFeed.Snapshot().Frame;
        string phase=latest?.Data==null||clock.Elapsed.TotalSeconds-received>=1.5||latest.Menu?"":
            basis?.Actor?.State?.Locomotion is Sc.Game.Telemetry.V1.ActorLocomotionState.OnFoot or Sc.Game.Telemetry.V1.ActorLocomotionState.Eva?"eva":CopilotPhase.Phase(latest);
        if(phase!=fleetCandidate){fleetCandidate=phase;fleetSince=clock.Elapsed.TotalSeconds;}
        string mode=groups.Auto?phase:groups.Active;
        var key=mode+"#"+ids;
        if(fleetLast!=key&&(!groups.Auto||clock.Elapsed.TotalSeconds-fleetSince>=.55))
        {
            foreach(var id in devices.Keys)fleetControl.Show(id,groups.Page(mode,id));
            fleetLast=key;
        }
        if(!displayTab.IsSelected||!IsVisible)return;
        if(fleetList!=ids)
        {
            fleetList=ids;
            foreach(var c in new[]{fleetTarget,fleetSource})
            {
                string? old=(c.SelectedItem as ComboBoxItem)?.Tag as string;
                c.Items.Clear();foreach(var (id,name) in devices)
                {
                    var item=new ComboBoxItem{Content=name,Tag=id};c.Items.Add(item);if(old==id)c.SelectedItem=item;
                }
                if(c.SelectedIndex<0&&c.Items.Count>0)c.SelectedIndex=c==fleetSource?0:c.Items.Count-1;
            }
            updateFleetPick?.Invoke();
        }
        fleetStatus.Text=devices.Count+" aktiv   ·   "+(groups.Auto?"Automatik":"Manuell")+"   ·   "+(mode==""?"Geräte frei":CopilotPhase.Labels[Array.IndexOf(CopilotPhase.Phases,mode)]);
        thumbnails.Children.Clear();
        using var doc=JsonDocument.Parse(displayFeed.Read(false));
        foreach(var (id,name) in devices)
        {
            var card=new StackPanel{Width=278,Margin=new Thickness(5)};thumbnails.Children.Add(card);
            var view=fleetControl.Latest(id);
            if(view==null){Info23(card,name+" · warte auf Gerät");continue;}
            var title=view.visual switch{"flightdeck"=>"Flight Deck","ship"=>"Schiffsübersicht","final"=>"Endanflug","hangar"=>"Hangar Assist",_=>view.page};
            Info23(card,name+"   "+view.width+" × "+view.height+"\n"+view.quality+" · "+title+" · "+view.theme);
            var cells=DisplayFleet.Preview(view);
            var canvas=new Canvas{Width=264,Height=148,Background=Brushes.Black,ClipToBounds=true};card.Children.Add(canvas);
            double cw=264d/cells.Max(t=>t.x+t.w),ch=148d/cells.Max(t=>t.y+t.h);
            var accent=view.theme switch{"tactical"=>Brushes.Orange,"glass"=>Brushes.Aquamarine,"minimal"=>Brushes.White,_=>Brushes.LightSkyBlue};
            foreach(var cell in cells)
            {
                var value=doc.RootElement.TryGetProperty(cell.id,out var v)&&v.ValueKind!=JsonValueKind.Null?v.ToString():"—";
                int face=Array.IndexOf(new[]{"front","back","port","starboard"},cell.id);
                if(face>=0&&doc.RootElement.TryGetProperty("faces",out var faces)&&faces.ValueKind==JsonValueKind.Array&&faces.GetArrayLength()>=2&&faces.GetArrayLength()>face&&faces[face].ValueKind==JsonValueKind.Number)
                    value=faces[face].ToString()+"%";
                if(view.visual=="final"&&cell.id=="vertical"&&
                    (doc.RootElement.TryGetProperty("landed",out var landed)&&landed.ValueKind==JsonValueKind.True||
                     doc.RootElement.TryGetProperty("phase",out var phaseName)&&phaseName.GetString()=="quantum"))value="—";
                if(cell.id=="mode"&&doc.RootElement.TryGetProperty("phase",out var current))value=current.ToString();
                if(cell.id=="arrival"&&doc.RootElement.TryGetProperty("eta",out var eta)&&eta.ValueKind==JsonValueKind.Number&&eta.GetDouble() is >=0 and <86400)
                    value=DateTime.Now.AddSeconds(eta.GetDouble()).ToString("HH:mm");
                if(cell.id=="clock")value=DateTime.Now.ToString("HH:mm");
                var tile=new Border{BorderThickness=new Thickness(1),BorderBrush=accent,Width=cw*cell.w-2,Height=Math.Max(2,ch*cell.h-2),
                    Child=new Viewbox{StretchDirection=StretchDirection.DownOnly,Child=new TextBlock{Foreground=accent,TextAlignment=TextAlignment.Center,Text=cell.id+"\n"+value,Margin=new Thickness(3)}}};
                canvas.Children.Add(tile);Canvas.SetLeft(tile,cell.x*cw);Canvas.SetTop(tile,cell.y*ch);
            }
        }
    }
}

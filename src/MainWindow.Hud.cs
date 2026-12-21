using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Diagnostics;
namespace Clin.FlightAssist;
public partial class MainWindow
{
    private readonly Dictionary<int,ScreenPanel> hud=new();
    private IEnumerable<ScreenPanel> AllWidgets=>panels.Take(2).Concat(hud.Values);
    private string HudPath=>Path.Combine(dataDir,"widgets-v2.json");
    private readonly Stopwatch manualWatch=new();
    private TextBlock? hudSample;
    private int hudChoice=1;
    private double sessionTime,flightTime,hudTick=-1,transferUntil;
    private bool inSession,inFlight;
    private decimal transfer,netIncome;
    private string lastSpoken="";
    private void InitHud()
    {
        Dictionary<int,PanelOptions>? previous=null;
        try{if(File.Exists(HudPath))previous=JsonSerializer.Deserialize<Dictionary<int,PanelOptions>>(File.ReadAllText(HudPath));}
        catch(Exception e){Log("HUD · "+e.Message);}
        for(int i=1;i<=36;i++)
        {
            if(i is 2 or 17 or 18)continue;
            var c=previous?.GetValueOrDefault(i);
            if(c==null||c.Style is <0 or >3||c.Scale is <.5 or >3||c.Alpha is <0 or >1||c.BackgroundAlpha is <0 or >1)
                c=new PanelOptions{X=40+280*((i-1)/8),Y=50+85*((i-1)%8)};
            c.Name=i==36?"Schilde":HudRules.Names[i];
            hud.Add(i,new ScreenPanel{Config=c});
        }
    }
    private void HudEditor(Panel host)
    {
        LayoutEditor(host);
        InstrumentsEditor(host);
        HoverEditor();
        var ids=hud.Keys.ToArray();
        var area=Section(host,"HUD   /   Zusatzanzeigen");
        area.Children.Add(LabelOps("Auswahlvorlage ändert nur die Instrumente im aktuellen HUD. Für ein eigenes HUD einzelne Anzeigen auswählen und aktivieren. Fluglage ist mangels bestätigter Lagewinkel gesperrt."));
        var row=new WrapPanel();
        area.Children.Add(new Expander{Foreground=ivory,Margin=new Thickness(14,7,6,7),Header="Auswahlvorlagen und bisheriges Custom HUD",Content=row});
        var hudMessage=LabelOps("");area.Children.Add(hudMessage);
        void Attempt(Action run){try{run();}catch(Exception e){hudMessage.Text=e.Message;}}
        var options=HudRules.Layouts.Keys.Append("Custom HUD").ToArray();
        var preset=Choices(row,options,0,_=>{});
        var file=Path.Combine(dataDir,"custom-hud.json");
        Cmd(row,"Anwenden",()=>Attempt(()=>{
            var key=options[preset.SelectedIndex];
            var selection=HudRules.Layouts.TryGetValue(key,out var arr)?arr:
                File.Exists(file)?JsonSerializer.Deserialize<int[]>(File.ReadAllText(file)):null;
            if(selection==null||selection.Any(id=>id is <1 or >36 or 2))throw new InvalidDataException("Custom HUD zuerst speichern");
            foreach(var pair in hud.Append(new(17,panels[0])).Append(new(18,panels[1])))
            {
                var p=pair.Value;
                SwitchWidget(p,selection.Contains(pair.Key),false);
                p.Preview=p.Hidden=p.WasFlying=p.Manual=false;
            }
            SavePanels();BuildWidgets();
        }));
        Cmd(row,"Auswahl als Custom HUD speichern",()=>Attempt(()=>Atomic(file,JsonSerializer.Serialize(
            hud.Append(new(17,panels[0])).Append(new(18,panels[1])).Where(x=>x.Value.Config.Style>0).Select(x=>x.Key)))));
        area.Children.Add(LabelOps("Aktiv · "+string.Join(" · ",AllWidgets.Where(x=>x.Config.Style>0).Select(x=>x.Config.Name))));
        Choices(area,ids.Select(i=>hud[i].Config.Name).ToArray(),Array.IndexOf(ids,hudChoice),i=>{hudChoice=ids[i];BuildWidgets();});
        HudKeyEditor(area,hudChoice);
        if(hudChoice==21)
        {
            var buttons=new WrapPanel();area.Children.Add(buttons);
            Cmd(buttons,"Start",manualWatch.Start);Cmd(buttons,"Pause",manualWatch.Stop);Cmd(buttons,"Null",manualWatch.Reset);
        }
        if(hudChoice is 22 or 23 or 28)TimerEditor(area,hudChoice,hudMessage);
        if(hudChoice==1)Option(area,"Nur bei erkanntem Landeanflug",hud[1].Config.AutoLanding,x=>{hud[1].Config.AutoLanding=x;SavePanels();});
    }
    private void RenderHud(FlightSample? s,double now,double?[] vals,string[] units,bool game)
    {
        var frame=s==null?null:connection.Current;
        static string Component(int? value)=>value switch{1=>"eingefahren",2=>"fährt aus",3=>"ausgefahren",4=>"fährt ein",_=>"—"};
        var actor=frame?.Actor;
        var contract=actor?.State?.TrackedContract?.Details;
        var stats=frame?.Game?.Debug;
        var ann=frame?.Vehicle?.State?.Annunciators;
        bool play=(int?)frame?.Game?.State==3;
        bool flying=play&&s is {Data.Pilot:true,Landed:false};
        double dt=hudTick<0?0:Math.Clamp(now-hudTick,0,1.5);hudTick=now;
        if(play&&inSession)sessionTime+=dt;
        if(flying&&inFlight)flightTime+=dt;
        if(s is {Landed:true})flightTime=0;
        inSession=play;inFlight=flying;
        bool priv=PrivateView.IsChecked==true;
        long ms=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        string Show(int i)=>vals[i] is double v?v.ToString(i==2?"N1":"N0")+" "+units[i]:"—";
        string Num(double? n)=>n is double x&&double.IsFinite(x)?x.ToString("N0"):"—";
        WorkspaceTick(s,contract==null?"":$"{contract.ContractId}/{contract.Title}/{contract.ObjectivesCompleted}/{contract.ObjectivesTotal}/{contract.CurrentObjective}",now,ms,priv);
        var warnings=new Dictionary<int,string>();
        if(HudRules.Threat(s,true,false))warnings[12]="Raketenalarm";
        if(s is {Active:true,Landed:false}&&FlightRules.Clearance(s,prefs) is double clearance)
        {
            var risk=FlightRules.DescentRisk(clearance,-s.Vertical,prefs.ForShip(s.ShipClass));
            if(risk.Pull||risk.Sink)warnings[13]=(risk.Pull?"Hochziehen":"Sinkrate zu hoch")+" · "+clearance.ToString("N0")+" m";
        }
        if(HudRules.Threat(s,false,liveRules.Quiet))warnings[13]=warnings.TryGetValue(13,out var vertical)?vertical+" · PROX":"Nähe · PROX";
        if(s!=null)
        {
            lock(gate)
            {
                if(extras.Current("o10")||extras.Current("o25"))warnings[15]="O₂ "+Show(7);
                if(extras.Current("h10")||extras.Current("h25")||extras.Current("q10")||extras.Current("q25"))
                    warnings[14]="H₂ "+Show(5)+" · QT "+Show(6);
            }
            if(ann!=null)
            {
                var names=new[]{"Strom","Waffen","Antrieb","Schilde","Kühlung","Quantum","Radar"};
                var issues=new[]{ann.Pwr,ann.Wpn,ann.Thr,ann.Shld,ann.Cool,ann.Qdrv,ann.Radr};
                var line=string.Join(" · ",names.Where((_,i)=>(int)issues[i]>=3));
                if(line!="")warnings[16]=line;
            }
        }
        if(warnings.Count>0)warnings[11]=string.Join("\n",warnings.Values);
        foreach(var (id,p) in hud)
        {
            var c=p.Config;
            bool preview=p.Preview||editingWidgets&&c.Style!=0;
            bool visible=c.Style!=0&&!hideAll&&!p.Hidden&&(!c.Game||game||p.Float?.IsActive==true);
            if(id is >=11 and <=16)visible&=warnings.ContainsKey(id);
            if(id==1&&c.AutoLanding)visible&=s!=null&&liveRules.Phase=="Landeanflug";
            if(id==25)visible&=now<transferUntil&&play&&ops.Finanzen&&ops.Enabled;
            if(id==23)visible&=workspace.Timers.Any(t=>t.Type==23&&t.Visible(ms));
            if(id==29&&workspace.MissionPopup)visible&=contract!=null&&now<missionUntil;
            bool showSample=id==hudChoice&&hudSample?.IsVisible==true;
            if(priv&&id is 32 or 22 or 23 or 28 or 24 or 25 or 26 or 27 or 29 or 30 or 34)
            {
                visible=false;preview=false;p.Text.Text="";
                if(showSample)hudSample!.Text="Privat";
                showSample=false;
            }
            bool suppressed=!WidgetSwitch.Visible(hideAll,c.Style,preview,visible);
            if(suppressed){if(p.Float?.IsVisible==true)p.Float.Hide();if(!showSample)continue;}
            string split=c.Style==2?"\n":"  ·  ";
            string money(decimal n)=>n.ToString("N0")+" aUEC";
            string value=id switch{
                1=>"RAD "+Show(1)+split+"V/S "+Show(2)+split+"Gear "+Component(s?.Gear)+split+"VTOL "+Component(s?.Data?.Vtol),
                3=>Show(0),4=>"ALT "+Show(14)+split+"RAD "+Show(1),5=>Show(2),6=>Show(3),
                7=>"H₂ "+Show(5)+split+"QT "+Show(6),8=>vals[15] switch{1=>"NAV",2=>"SCM",3=>"Stealth",_=>"—"},
                9=>s==null?"—":PhaseLabel,
                10=>"Gear "+Component(s?.Gear)+split+"VTOL "+Component(s?.Data?.Vtol)+split+"Türen "+(vals[16] switch{1=>"offen",2=>"zu",_=>"—"})+split+"Motor "+(vals[12] switch{1=>"an",0=>"aus",_=>"—"}),
                >=11 and <=16=>warnings.GetValueOrDefault(id,"—"),
                19=>HudRules.Time(sessionTime),20=>flying?HudRules.Time(flightTime):"—",21=>HudRules.Time(manualWatch.Elapsed.TotalSeconds),
                22 or 23 or 28=>CountdownEntry.Display(workspace.Timers,id,ms,c.Style==2?10:c.Style==3?3:1),
                24=>shownBalance is long balance?money(balance):"—",25=>now<transferUntil?(transfer>0?"+":"")+money(transfer):"—",
                26=>shownBalance.HasValue?money(netIncome):"—",
                27=>shownBalance.HasValue&&sessionTime>=1?money(netIncome*3600/(decimal)sessionTime)+"/h":"—",
                29=>contract==null?"—":contract.Title+(contract.ObjectivesTotal>0?split+contract.ObjectivesCompleted+"/"+contract.ObjectivesTotal:""),
                30=>HudRules.Remaining(contract?.HasEndsAtUnixMs==true?contract.EndsAtUnixMs:null,ms),
                31=>Num(stats?.Fps)+" FPS"+split+Num(stats?.Network?.PingMs)+" ms",
                32=>(frame==null?"SDK —":"SDK live")+split+"Game.log "+(ops.LogLesen?logTail.State:"aus"),
                33=>prefs.Enabled?"Aktiv":"Stumm",34=>lastSpoken==""?"—":lastSpoken,
                35=>"HP "+ShowHealth()+split+"O₂ "+Show(7)+split+Num(actor?.Vitals?.HeartRate)+" bpm",36=>Show(4),_=>"—"};
            string ShowHealth()=>s?.Data?.Vital?.ToString("P0")??"—";
            if(showSample)hudSample!.Text=(c.Symbol?"◈ ":"")+(c.Heading?c.Name+(c.Style==3?"  ":"\n"):"")+value;
            if(suppressed)continue;
            p.Text.MaxWidth=520;p.Text.TextWrapping=TextWrapping.Wrap;
            p.Text.Text=(preview?"VORSCHAU\n":"")+(c.Symbol?"◈ ":"")+(c.Heading?c.Name+(c.Style==3?"  ":"\n"):"")+value;
            p.Progress.Visibility=Visibility.Collapsed;
            if(p.Float==null)FloatPanel(p,true);else if(!p.Float.IsVisible)p.Float.Show();
        }
    }
}

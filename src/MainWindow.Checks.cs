using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    private bool populating;
    private string availableShip="";
    private sealed record ShipOption(string Key,string Label)
    {
        public override string ToString()=>Label;
    }
    private string Scope=>(ScopeBox.SelectedItem as ShipOption)?.Key??"*";
    private void SetupChecks()
    {
        AssistBox.IsChecked=prefs.Checks;
        SetScope("");
        GearHeightBox.IsEnabled=!prefs.Checks;
    }
    private void SetScope(string name)
    {
        var old=Scope;
        populating=true;availableShip=name;
        var choices=new System.Collections.Generic.List<ShipOption>{new("*",T("Alle Schiffe","All ships"))};
        if(name.Length>0)choices.Add(new(name,"LIVE · "+name));
        choices.AddRange(catalog.Select(x=>new ShipOption(x.Key,x.ToString()+" · "+x.Key)));
        choices.AddRange(prefs.Plans.Keys.Concat(custom.Ships.Keys).Concat(prefs.Offsets.Keys).Select(x=>new ShipOption(x,x)));
        var options=choices.DistinctBy(x=>x.Key).ToList();
        ScopeBox.ItemsSource=options;
        ScopeBox.SelectedIndex=Math.Max(0,options.FindIndex(x=>x.Key==old));
        populating=false;if(!ready||old!=Scope)LoadLimits();
    }
    private void LoadLimits()
    {
        var l=prefs.ForShip(Scope);
        EarlyBox.Text=Format(l.Early);WarnBox.Text=Format(l.Warn);UrgentBox.Text=Format(l.Critical);
        ClimbBox.Text=Format(l.Climb);SpeedBox.Text=Format(l.Speed);CheckSink.Text=Format(l.Sink);
        CheckPull.Text=Format(l.Pull);CheckZone.Text=Format(l.Zone);
    }
    private void ScopeChanged(object sender,SelectionChangedEventArgs e){if(!populating&&ready)LoadLimits();}
    private void RefreshChecks(FlightSample? frame)
    {
        string id=frame?.Active==true&&!demo?frame.ShipClass:"";
        if(id!=availableShip)SetScope(id);
        var prox=frame?.Proximity switch{
            1=>T("Normal","Nominal"),2=>T("Aus","Off"),3 or 4=>T("Warnung","Warning"),5 or 6=>T("Kritisch","Critical"),
            _=>T("Keine Daten","No data")};
        var h=frame==null?null:FlightRules.Clearance(frame,prefs);
        ProxInfo.Text="PROX · "+prox+"    /    "+T("Boden","Ground")+" · "+(h.HasValue?Format(h.Value)+" m":"—");
    }
    private void ToggleChecks(object sender,RoutedEventArgs e)
    {
        lock(gate){prefs.Checks=AssistBox.IsChecked==true;ResetRules();}
        GearHeightBox.IsEnabled=!prefs.Checks;
        backlog.Clear();PersistSafe();
    }
    private void StoreLimits(Limits? limits)
    {
        lock(gate)
        {
            if(limits==null)prefs.Plans.Remove(Scope);else prefs.Plans[Scope]=limits;
            if(Scope=="*")
            {
                var l=limits??new Limits();
                prefs.SinkLimit=l.Sink;prefs.PullUpSeconds=l.Pull;prefs.WarningHeight=l.Zone;
                SyncBaseLimits();
            }
            ResetRules();
        }
        LoadLimits();Persist();CheckFeedback.Text=T("Gespeichert · ","Saved · ")+ScopeBox.SelectedItem;
    }
    private void SyncBaseLimits()
    {
        SinkLimitBox.Text=Format(prefs.SinkLimit);PullTimeBox.Text=Format(prefs.PullUpSeconds);WarnHeightBox.Text=Format(prefs.WarningHeight);
    }
    private void ClearChecks(object sender,RoutedEventArgs e)
    {
        try{StoreLimits(null);}catch(Exception ex){CheckFeedback.Text=ex.Message;}
    }
    private void SaveChecks(object sender,RoutedEventArgs e)
    {
        try
        {
            var l=new Limits(Number(EarlyBox,5,10000,"1"),Number(WarnBox,2,10000,"2"),Number(UrgentBox,1,10000,"3"),
                Number(ClimbBox,5,10000,"↑"),Number(SpeedBox,1,1000,"m/s"),Number(CheckSink,1,1000,"VSI"),
                Number(CheckPull,1,20,"Pull up"),Number(CheckZone,10,10000,"m"));
            if(!l.Valid())throw new ArgumentException(T("Erste Höhe > Warnhöhe > kritische Höhe erforderlich.","Use descending gear thresholds."));
            StoreLimits(l);
        }
        catch(Exception ex){CheckFeedback.Text=ex.Message;}
    }
    private void CheckNow(object sender,RoutedEventArgs e)
    {
        FlightSample? f;
        lock(gate)f=clock.Elapsed.TotalSeconds-received<1.5?latest:null;
        if(f==null||!f.Active||!f.Landed||demo){CheckFeedback.Text=T("Startprüfung nur gelandet im Pilotensitz.","Preflight requires a landed ship and pilot seat.");return;}
        var cue=Cue.ById[Checklist.Preflight(f)];
        CheckFeedback.Text=english?cue.En:cue.De;
        if(prefs.Enabled&&!(liveAudio&&priority>=3)){StopSpeech();Speak(cue.Call(),true);}
    }
    private void TestChecks(object sender,RoutedEventArgs e)
    {
        if(demo){EndDemo();return;}
        if(status!="Nicht verbunden"){CheckFeedback.Text=T("Zuerst die Live-Verbindung trennen.","Disconnect live telemetry first.");return;}
        ResetSession();checkDemo=true;demo=true;demoStart=clock.Elapsed.TotalSeconds;
        CheckFeedback.Text=T("Simulation · 45 Sekunden mit Standardgrenzen","Simulation · 45 seconds with default limits");
    }
    private bool checkDemo;
    private readonly Preferences trial=new(){Altitude=false,Proximity=true};
    private static FlightSample TrialFrame(int n)
    {
        double[] heights={5,5,5,10,65,180,145,72,29,25,20,15,12,10,8,7,6,6};
        bool landed=n<3||n>=15;
        return new("CLIN · SIM","DEMO",true,landed,true,heights[n],landed?0:n<=5?4:-2,
            landed?0:15,n>=5&&n<=8?1:3,n==11?3:n==12?5:1,0,Data:new Systems(Pilot:true,Engines:n>0,
            ShieldPower:true,Hydrogen:.8,Fuel:.6,Health:1,Vtol:3));
    }
}

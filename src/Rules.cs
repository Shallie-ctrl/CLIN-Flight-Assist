using System;
using System.Collections.Generic;
using System.Linq;

namespace Clin.FlightAssist;

public sealed class Preferences
{
    public Dictionary<string,bool> Options {get;set;}=new();
    public Personal Personalization {get;set;}=new();
    public bool Checks {get;set;}=true;
    public Dictionary<string,Limits> Plans {get;set;}=new();
    public Limits ForShip(string ship)=>Plans.GetValueOrDefault(ship)??Plans.GetValueOrDefault("*")??new Limits(Sink:SinkLimit,Pull:PullUpSeconds,Zone:WarningHeight);
    public bool PlansValid()=>Plans!=null&&Plans.All(k=>k.Value!=null&&k.Value.Valid());
    public bool Enabled { get; set; } = true;
    public bool Altitude { get; set; } = true;
    public bool Sink { get; set; } = true;
    public bool PullUp { get; set; } = true;
    public bool Gear { get; set; } = true;
    public bool Touchdown { get; set; } = true;
    public bool Proximity { get; set; } = false;
    public bool Missile { get; set; } = false;
    public bool UseHfc {get;set;} = true;
    public int Rate {get;set;} = 100;
    public bool German { get; set; }
    public string Voice { get; set; } = "";
    public int Volume { get; set; } = 80;
    public double SinkLimit { get; set; } = 15;
    public double WarningHeight { get; set; } = 150;
    public double PullUpSeconds { get; set; } = 3;
    public double GearHeight { get; set; } = 80;
    public int RepeatSeconds { get; set; } = 6;
    public bool TakeoffHeights { get; set; }
    public BoostStep[] BoostSteps {get;set;}=BoostStep.Defaults();
    public bool Countdown { get; set; }
    public int[] ActiveLevels()=>Countdown?Levels().Concat(Enumerable.Range(1,5)).Distinct().OrderBy(x=>x).ToArray():Levels();
    public string AltitudeText(int n,bool german)=>Countdown&&n<=5?n.ToString():n+(german?" Meter":n==1?" meter":" meters");
    public string Heights { get; set; } = "1000,500,200,100,50,40,30,20,10";
    public Dictionary<string,double> Offsets { get; set; } = new();
    public int[] Levels() => Heights.Split(new[]{',',';',' '}, StringSplitOptions.RemoveEmptyEntries)
        .Select(s=>int.TryParse(s,out var v)?v:0).Where(v=>v>0 && v<=10000).Distinct().OrderBy(v=>v).ToArray();
}

public sealed record FlightSample(string Ship, string ShipClass, bool Active, bool Landed,
    bool NearPlanet, double Radar, double Vertical, double Speed, int Gear, int Proximity, int Missile, string Pause="", bool Menu=false, Systems? Data=null);
public sealed record Announcement(string Key, string English, string German, int Priority, int? Seconds=null){public string? CrewPerson {get;init;} public BoardingNames? Boarding {get;init;} public UserRule? User {get;init;} public long? Balance {get;init;} public decimal? Movement {get;init;} public bool IncludeTotal {get;init;}}

public sealed class FlightRules
{
    public OpsConfig? Config;
    public volatile string Intent="";
    public string Phase {get;private set;}="—";
    public bool Quiet {get;private set;}
    private bool departing;
    private readonly Checklist checklist=new();
    private FlightSample? previous;
    private double? previousHeight;
    private readonly HashSet<int> spoken = new();
    private readonly Dictionary<string,double> last = new();
    private int? pendingLevel;
    private bool takingOff;
    private double? descendingSince;
    private int highestDeparture;
    public void Reset() { departing=Quiet=false;Phase="—";takingOff=false;descendingSince=null;highestDeparture=0;checklist.Reset();previous=null; previousHeight=null; spoken.Clear(); last.Clear(); pendingLevel=null; }
    public static double? Clearance(FlightSample s, Preferences p)
    {
        if(!FlightValidity.Radar(s.Radar,s.Data?.Quantum??0)) return null;
        var offset=p.Offsets.TryGetValue(s.ShipClass,out var o) && double.IsFinite(o)? Math.Clamp(o,0,500):0;
        return Math.Max(0,s.Radar-offset);
    }
    public static (bool Pull,bool Sink) DescentRisk(double clearance,double sink,Limits limits)
    {
        if(!double.IsFinite(clearance)||!double.IsFinite(sink)||clearance<0||clearance>limits.Zone||sink<=0)return (false,false);
        return (sink>=Math.Max(5,limits.Sink*.5)&&clearance/sink<limits.Pull,sink>=limits.Sink);
    }
    public Announcement? Evaluate(FlightSample s, Preferences p, double now)
    {
        if(!s.Active) { Reset();if(s.Data?.Quantum==4)Phase="Quantum";return null; }
        if(previous is not null && previous.ShipClass!=s.ShipClass) Reset();
        string selected=p.Personalization.Select(s);
        bool Allowed(string key)=>p.Personalization.Allows(selected,Personal.Landing.First(a=>a.Key==key),p);
        var limits=p.ForShip(s.ShipClass);
        var old=previous;
        var h=Clearance(s,p);
        if(s.Landed||s.Vertical< -1||s.Gear==1||h>limits.Zone)departing=false;
        else if(old?.Landed==true)departing=true;
        (Phase,Quiet)=FlightContext.Resolve(s,h,limits,Config,Intent,departing);
        if(!p.Enabled){previous=s;previousHeight=h;return null;}
        var prevH=previousHeight;
        int? departureLevel=null;
        if(s.Landed)
        {
            takingOff=false;highestDeparture=0;descendingSince=null;
        }
        else if(old?.Landed==true && p.TakeoffHeights)takingOff=true;
        if(takingOff)
        {
            // Require a real ground-to-air transition. Ignore short vertical jitter.
            if(s.Vertical<-.5)descendingSince??=now;else descendingSince=null;
            if(descendingSince is double since && now-since>=1)takingOff=false;
            if(takingOff && h is double up && prevH is double from && up>from &&
               double.IsFinite(s.Vertical) && s.Vertical>.05 && Allowed("height"))
            {
                int alreadyCalled=highestDeparture;
                foreach(int level in p.Levels())
                    if(level>highestDeparture && from<level && up>=level)
                        highestDeparture=level;
                if(highestDeparture>alreadyCalled)
                    departureLevel=highestDeparture;
            }
        }
        previous=s;
        previousHeight=h;
        // A missing radar reading must never become a crossing of every altitude threshold.
        if(h is null || s.Landed || old?.Landed==true) { spoken.Clear(); pendingLevel=null; prevH=null; }
        bool descending=double.IsFinite(s.Vertical) && s.Vertical < (p.Countdown && h<=6 ? -0.05 : -0.5);
        if(!s.Landed && h is double height)
        {
            var levels=p.ActiveLevels();
            foreach(var level in levels)
                if(height > level+Math.Max(5,level*.08)) spoken.Remove(level);
            if(p.Altitude && Allowed("height") && descending && prevH is double before)
            {
                var crossed=levels.Where(v=>before>v && height<=v && !spoken.Contains(v)).ToArray();
                foreach(var v in crossed) spoken.Add(v);
                if(crossed.Length>0) pendingLevel=crossed.Min();
            }
            if(!descending || (pendingLevel.HasValue && height > pendingLevel.Value+5)) pendingLevel=null;
        }
        Announcement? Emit(string key,string en,string de,int priority,bool repeat=false)
        {
            if(last.TryGetValue(key,out var t) && now-t < (repeat?Math.Max(2,p.RepeatSeconds):0.7)) return null;
            last[key]=now;
            return new(key,en,de,priority);
        }
        // Only one announcement per evaluation. Critical messages supersede routine events.
        // On first sample, do not announce a fictitious landing or gear transition.
        if(!s.Landed && p.Missile && Allowed("missile") && s.Missile>=3)
        {
            var a=Emit("missile","Missile warning","Raketenwarnung",4,true); if(a!=null){pendingLevel=null;return a;}
        }
        if(!s.Landed && h is double r && descending)
        {
            var risk=DescentRisk(r,-s.Vertical,limits);
            if(p.PullUp && Allowed("pullup") && risk.Pull)
            {
                pendingLevel=null; return Emit("pullup","Pull up","Hochziehen",4,true);
            }
            if(p.Sink && Allowed("sink") && risk.Sink)
            {
                pendingLevel=null; return Emit("sink","Sink rate","Sinkrate zu hoch",3,true);
            }
            if(!p.Checks && p.Gear && Allowed("gearwarn") && r<=p.GearHeight && s.Gear==1)
            {
                var a=Emit("gearwarn","Check landing gear","Fahrwerk prüfen",2,true);
                if(a!=null){pendingLevel=null;return a;}
            }
        }
        if(!s.Landed && !Quiet && p.Proximity && s.Proximity>=3)
        {
            var high=Cue.ById["proxHigh"].Call();
            var a=s.Proximity>=5&&p.Personalization.Allows(selected,high,p)?Emit(high.Key,high.English,high.German,4,true):
                Allowed("prox")?Emit("prox","Warning!","Warnung!",3,true):null; if(a!=null){pendingLevel=null;return a;}
        }
        var advice=checklist.Evaluate(s,old,p,now,h,limits);
        if(advice!=null){pendingLevel=null;return advice;}
        if(p.Touchdown && Allowed("touchdown") && old is {Landed:false} && s.Landed) return Emit("touchdown","Touchdown","Aufgesetzt",1);
        if(p.Gear && old!=null && s.Gear!=old.Gear)
        {
            if(s.Gear==3 && Allowed("geardown")) return Emit("geardown","Landing gear deployed","Fahrwerk ausgefahren",1);
            if(s.Gear==1 && Allowed("gearup")) return Emit("gearup","Landing gear retracted","Fahrwerk eingefahren",1);
        }
        if(departureLevel is int upLevel)
            return new("height",upLevel+(upLevel==1?" meter":" meters"),upLevel+" Meter",1);
        if(p.Altitude && Allowed("height") && pendingLevel is int n && !s.Landed)
        {
            pendingLevel=null;
            return new("height",p.AltitudeText(n,false),p.AltitudeText(n,true),1);
        }
        return null;
    }
}

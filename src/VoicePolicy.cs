using System;
using System.Collections.Generic;
using System.Linq;
namespace Clin.FlightAssist;

public sealed record BoostStep(int Percent,bool Enabled,string En,string De,bool Recovery=false)
{
    public int Tone {get;init;}
    public bool ToneOnly {get;init;}
    public string ClipId {get;init;}="";
    public static BoostStep[] Defaults()=>new BoostStep[]{
        new(50,true,"Boost fifty percent","Boost fünfzig Prozent"),
        new(25,true,"Boost low","Boost niedrig"),
        new(10,true,"Boost critical","Boost kritisch"),
        new(0,true,"Boost depleted","Boost erschöpft"),
        new(100,false,"Boost restored","Boost wiederhergestellt",true)
    };
    public static bool Valid(BoostStep[]? steps)=>steps!=null && steps.Length<=101 &&
        steps.All(s=>s!=null && s.Tone is >=0 and <=3 && (!s.ToneOnly||s.Tone!=0)
            && (s.Tone!=3||Guid.TryParseExact(s.ClipId,"N",out _)) && s.Percent>=(s.Recovery?1:0) && s.Percent<=(s.Recovery?100:99)
            && !string.IsNullOrWhiteSpace(s.En)&&!string.IsNullOrWhiteSpace(s.De)&&s.En.Length<=120&&s.De.Length<=120)
        && steps.Count(s=>s.Recovery)<=1 && steps.Select(s=>(s.Percent,s.Recovery)).Distinct().Count()==steps.Length;
    public Announcement Call()=>new(Recovery?"refilled":"reserve"+Percent,En,De,Recovery?1:Percent<=10?3:2);
    public static bool IsBoost(string id)=>id=="refilled"||id.StartsWith("reserve",StringComparison.Ordinal);
    public static string Sound(string phrase,bool de)=>BoostAudio.Sound(phrase,de);
}
public sealed class BoostMonitor
{
    private readonly HashSet<int> fired=new();
    private bool canRecover;
    private double? previous;
    public void Reset(){previous=null;fired.Clear();canRecover=false;}
    public Announcement? Feed(double? reserve,BoostStep[] steps)
    {
        if(reserve is not (>=0 and <=1)){previous=null;return null;}
        double level=Math.Round(reserve.Value*100,4);
        var before=previous; previous=level;
        BoostStep? hit=null;
        foreach(var step in steps)
        {
            if(!step.Enabled)continue;
            int n=step.Percent;
            if(step.Recovery)
            {
                if(level<=Math.Max(0,n-5))canRecover=true;
                if(canRecover&&level>=n)
                {
                    canRecover=false;
                    if(before<n)hit=step;
                }
                continue;
            }
            if(level>=Math.Min(100,n+5))fired.Remove(n);
            if(before>n && level<=n && fired.Add(n) && (hit==null||n<hit.Percent))hit=step;
        }
        return hit?.Call();
    }
    public bool Current(string key,BoostStep[] steps)=>previous is double level &&
        steps.Any(x=>x.Enabled&&x.Call().Key==key&&(x.Recovery?level>=x.Percent:level<=x.Percent));
}
public static class VoicePolicy
{
    // One policy at scheduling, dequeue, synthesis completion and playback.
    public static bool PrivateKey(string key)=>key is "ops.Hangar.start" or "ops.Trainer" or "ops.Mission" or "ops.Frist" or "ops.Kontostand" or "ops.Buchung"
        ||key.StartsWith("ops.crew.",StringComparison.Ordinal)||key.StartsWith("ops.rule.",StringComparison.Ordinal);
    public static bool Private(Announcement a)=>a.User!=null||a.Balance!=null||a.Boarding!=null||PrivateKey(a.Key);

    public static int Rank(Announcement a)=>a.Key switch
    {
        _ when a.User!=null=>a.User.Priority,
        "proxHigh" or "pullup" or "missile"=>6,
        "prox" or "gearCritical" or "vital" or "o10"=>5,
        "sink" or "gearwarn" or "gearWarn" or "gearEarly" or "slow" or "retract"=>4,
        "touchdown" or "height"=>3,
        "ops.Reisedauer" or Greeting.First or Greeting.Return=>0,
        "jump" or "exit" or "ready" or "spool" or "calStart" or "calDone" or "calLost"
        or "nav" or "scm" or "salvage" or "mine" or "flight" or "scan" or "combat" or "refuel"=>1,
        _=>a.Priority>=3||a.Key.StartsWith("damage",StringComparison.Ordinal)||a.Key.StartsWith("reserve",StringComparison.Ordinal)?4:2
    };
    public static bool MayStart(int rank,bool busy,int current,double now,double finished,double pause=.2)
        =>busy ? rank>=4&&rank>current : rank>=5||now-finished>=(rank>=3?.2:pause);
    public static double Lifetime(string key)=>key switch
    {
        Greeting.First or Greeting.Return=>10,
        "ops.Hangar.left" or "ops.Hangar.right" or "ops.Hangar.slow" or "ops.Hangar.brake"=>1.5,
        "ops.Buchung" or "ops.Kontostand"=>45,"ops.Reisedauer"=>12,
        "height"=>.36,"prox" or "proxHigh" or "pullup" or "sink" or "missile"=>1.2,
        "touchdown" or "calStart" or "calLost"=>2.5,_=>6
    };
}

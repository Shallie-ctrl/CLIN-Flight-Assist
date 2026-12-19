using System;
using System.Collections.Generic;
namespace Clin.FlightAssist;

public sealed record Limits(double Early=150,double Warn=75,double Critical=30,double Climb=60,
    double Speed=30,double Sink=15,double Pull=3,double Zone=150)
{
    public bool Valid()=>Early is >=5 and <=10000 && Warn>Critical && Early>Warn && Critical>=1 &&
        Climb is >=5 and <=10000 && Speed is >=1 and <=1000 && Sink is >=1 and <=1000 &&
        Pull is >=1 and <=20 && Zone is >=10 and <=10000;
}

public sealed class Checklist
{
    private bool launched,arrived,pre,speed,vtol;
    private double landTime,approach=-1,departure=-1;
    private int stage;
    public void Reset(){launched=arrived=pre=speed=vtol=false;stage=0;landTime=0;approach=departure=-1;}
    public static string Preflight(FlightSample s)
    {
        if(!s.Active||!s.Landed||s.Data==null)return "incomplete";
        var d=s.Data;
        if(d.Engines==false)return "preEngine";
        if(s.Gear==1)return "preGear";
        if(d.ShieldPower==false&&!FlightValidity.Suppress(d.Master,d.Quantum))return "preShield";
        if(d.Hydrogen is >0 and <=.1 || d.Fuel is >0 and <=.1)return "preFuel";
        if(d.Health is <=.25)return "preDamage";
        if(d.Engines!=true || s.Gear!=3 || d.ShieldPower!=true || d.Hydrogen is not (>0 and <=1) ||
           d.Fuel is not (>0 and <=1) || d.Health is not (>0 and <=1))return "incomplete";
        return "preDone";
    }
    public static bool Current(Announcement a,FlightSample? f,Preferences prefs)
    {
        if(a.Key=="proxHigh")return f is {Active:true,Landed:false,Proximity:>=5}&&prefs.Proximity;
        if(a.Key=="prox")return f is {Active:true,Landed:false,Proximity:>=3}&&prefs.Proximity;
        if(!Cue.ById.TryGetValue(a.Key,out var c)||c.Group!="Checklisten")return true;
        if(f==null||!f.Active||!prefs.Checks)return false;
        var h=FlightRules.Clearance(f,prefs);
        var l=prefs.ForShip(f.ShipClass);
        bool descending=!f.Landed&&f.Vertical<-.5&&h.HasValue&&h<=l.Early;
        return a.Key switch
        {
            "gearEarly"=>descending&&f.Gear==1&&h>l.Warn&&f.Speed<=l.Speed,
            "gearWarn"=>descending&&f.Gear==1&&h<=l.Warn&&h>l.Critical,
            "gearCritical"=>descending&&f.Gear==1&&h<=l.Critical,
            "retract"=>!f.Landed&&f.Gear==3&&f.Vertical>.5&&h>=l.Climb,
            "slow"=>descending&&f.Speed>l.Speed,
            "vtolCheck"=>descending&&f.Data?.Vtol==1&&f.Gear==3,
            "park"=>f.Landed&&f.Data?.Engines==true,
            _=>f.Landed&&Preflight(f)==a.Key
        };
    }
    public Announcement? Evaluate(FlightSample s,FlightSample? old,Preferences p,double now,double? h,Limits l)
    {
        if(!p.Checks||!s.Active||!p.Enabled){Reset();return null;}
        Announcement? Call(string id)
        {
            var a=Cue.ById[id].Call();
            return p.Personalization.Allows(p.Personalization.Select(s),a,p)?a:null;
        }
        if(s.Landed)
        {
            if(old?.Landed!=true)
            {
                Reset();landTime=now;arrived=old!=null;
            }
            if(arrived&&now-landTime>=5)
            {
                arrived=false;
                if(s.Data?.Engines==true)return Call("park");
            }
            if(old is {Landed:true}&&old.Data?.Engines==false&&s.Data?.Engines==true)
            {pre=true;landTime=now;arrived=false;}
            if(pre&&now-landTime>=2)
            {
                pre=false;
                if(s.Data?.Engines==true)return Call(Preflight(s));
            }
            return null;
        }
        if(old?.Landed==true){Reset();launched=true;departure=now;}
        if(launched&&(s.Gear==1||s.Vertical<-.5||now-departure>90))launched=false;
        if(!h.HasValue||!double.IsFinite(s.Vertical)||!double.IsFinite(s.Speed)||s.Speed<0)
        {approach=-1;return null;}
        double r=h.Value;
        if(launched&&s.Gear==3&&s.Vertical>.5&&r>=l.Climb&&p.Gear)
        {launched=false;return Call("retract");}
        if(r>l.Early+Math.Max(10,l.Early*.1)){stage=0;speed=vtol=false;}
        if(s.Gear==3)stage=0;
        if(s.Vertical>=-.5||r>l.Early){approach=-1;return null;}
        if(approach<0){approach=now;return null;}
        if(now-approach<.35)return null;
        if(s.Gear==1 && p.Gear)
        {
            int target=r<=l.Critical?3:r<=l.Warn?2:s.Speed<=l.Speed?1:0;
            if(target>stage)
            {
                stage=target;
                return Call(target==3?"gearCritical":target==2?"gearWarn":"gearEarly");
            }
        }
        if(s.Speed>l.Speed&&!speed&&r>l.Critical&&(s.Gear==3||s.Speed<=2*l.Speed))
        {speed=true;return Call("slow");}
        if(!vtol&&s.Data?.Vtol==1&&s.Gear==3&&s.Speed<=l.Speed&&r>l.Critical)
        {vtol=true;return Call("vtolCheck");}
        return null;
    }
}

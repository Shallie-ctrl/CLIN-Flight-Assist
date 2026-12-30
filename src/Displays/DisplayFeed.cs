using System;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using Sc.Game.Telemetry.V1;

namespace Clin.FlightAssist;

// The display boundary is a whitelist. No raw protobuf, logs, actor IDs,
// passphrases, contract text or commands cross it.
public sealed class DisplayFeed
{
    private sealed record Source(long Stamp,FlightSample Sample,TelemetryStreamResponse Frame);
    private sealed record Extra(double? Eta,double? Km,long? Balance,long Stamp,HangarView? Guide=null,PipObservation? Meter=null);
    private Source? sample;
    private Extra extras=new(null,null,null,0);
    public static readonly string Html=ReadPanel();
    private static string ReadPanel()
    {
        using var r=new StreamReader(typeof(DisplayFeed).Assembly.GetManifestResourceStream("CLIN.Panel.html")!);
        return r.ReadToEnd();
    }
    private readonly object sync=new();
    private readonly OxygenSignal oxygen=new();
    private long revision;
    public (long Revision,TelemetryStreamResponse? Frame) Snapshot()
    {
        lock(sync)return (revision,sample?.Frame);
    }
    private static bool Active(TelemetryStreamResponse f)=>f.Game?.State==GameState.InGame&&!f.Game.MenuOpen&&f.Actor?.State!=null;
    public void Put(FlightSample s,TelemetryStreamResponse f)
    {
        lock(sync)
        {
            long now=Stopwatch.GetTimestamp();
            if(sample==null||!Active(f)||!Active(sample.Frame)||Stopwatch.GetElapsedTime(sample.Stamp,now).TotalSeconds>=1.5||
                sample.Frame.Actor.State.PlayerName!=f.Actor.State.PlayerName||sample.Frame.Header?.Sequence>f.Header?.Sequence)
            {
                oxygen.Reset();extras=new(null,null,null,0);revision++;
            }
            else if(sample.Sample.Active!=s.Active||sample.Sample.Ship!=s.Ship||sample.Frame.Actor.State.Locomotion!=f.Actor.State.Locomotion||
                sample.Frame.Actor.State.CrewRole!=f.Actor.State.CrewRole||sample.Sample.ShipClass!=s.ShipClass||sample.Sample.Data?.Pilot!=s.Data?.Pilot||
                sample.Sample.Data?.Quantum!=s.Data?.Quantum||sample.Sample.Data?.Target!=s.Data?.Target)
            {
                extras=extras with{Eta=null,Km=null,Guide=null,Meter=null};revision++;
            }
            // Only independent SDK frames count, never repeated reads by multiple screens.
            if(Active(f)&&s.Data is {} d)
            {
                oxygen.Sample(d,now/(double)Stopwatch.Frequency);
                if(!oxygen.Confirmed)s=s with{Data=d with{Oxygen=null}};
            }
            sample=new(now,s,f);
        }
    }
    public void Reset()
    {
        lock(sync){sample=null;extras=new(null,null,null,0);oxygen.Reset();revision++;}
    }
    public void ClearMeter(){lock(sync)extras=extras with{Meter=null};}
    public void Update(double? eta,double? km,long? balance,long? basis=null,HangarView? guide=null,PipObservation? meter=null)
    {
        lock(sync)
        {
            if(basis.HasValue&&basis!=revision)return;
            extras=new(eta,km,balance,Stopwatch.GetTimestamp(),guide,meter);
        }
    }
    public string Read(bool money)
    {
        Source? row;Extra e;
        lock(sync){row=sample;e=extras;}
        if(row==null||Stopwatch.GetElapsedTime(row.Stamp).TotalSeconds>=1.5)return "{\"state\":\"offline\"}";
        bool fresh=Stopwatch.GetElapsedTime(e.Stamp).TotalSeconds<1.5;
        return Encode(row.Sample,row.Frame,fresh?e.Eta:null,fresh?e.Km:null,fresh&&money?e.Balance:null,fresh?e.Guide:null,fresh?e.Meter:null);
    }
    private static double? Num(double? n)=>n.HasValue&&double.IsFinite(n.Value)?Math.Round(n.Value,2):null;
    private static double? Pct(double? n)=>n is >=0 and <=1?Num(n*100):null;
    private static string? State(int? n)=>n switch{1=>"IN",2=>"↓",3=>"OUT",4=>"↑",_=>null};
    public static string Encode(FlightSample s,TelemetryStreamResponse f,double? eta,double? km,long? balance,HangarView? guide=null,PipObservation? meter=null)
    {
        var actor=f.Actor?.State;var v=f.Vehicle?.State;var d=s.Data;
        if(f.Game?.State!=GameState.InGame||f.Game.MenuOpen||actor==null||d==null)return "{\"state\":\"standby\"}";
        bool pilot=d.Pilot&&actor.Locomotion==ActorLocomotionState.Seated&&actor.CrewRole==ActorCrewRole.Pilot&&v?.Type==VehicleType.Spaceship;
        bool foot=actor.Locomotion is ActorLocomotionState.OnFoot or ActorLocomotionState.Eva;
        var i=pilot?v?.Flight?.Instruments:null;
        bool jump=pilot&&d.Quantum==4;
        if(!pilot||jump||!s.Active||s.Menu)meter=null;
        string phase=foot?"eva":!pilot?"crew":jump?"quantum":d.Mode==11?"salvage":d.Mode==7?"mining":
            s.Gear is 2 or 3?"landing":d.Mode==3?"combat":"flight";
        string model=pilot?BoardingModel.Resolve(v?.Name,v?.Manufacturer,v?.ClassName):"";
        var warnings=new System.Collections.Generic.List<string>();
        if(pilot&&!s.Landed&&!jump)
        {
            if(s.Missile>=3)warnings.Add("missile");
            if(s.Proximity>=5)warnings.Add("proximity");
            if(i?.Boost?.Critical==true)warnings.Add("boost");
        }
        if(d.Oxygen is >=0 and <=OxygenSignal.Critical)warnings.Add("oxygen");
        return JsonSerializer.Serialize(new{
            state="live",phase,model,warnings,
            mfd=meter!=null,mfdStatus=meter?.Status.ToString(),
            pips=meter is {Current:true,Values:{} values}
                ?new{weapons=values.Weapons,engines=values.Engines,shields=values.Shields}:null,
            hangar=pilot&&!s.Landed&&!jump&&i!=null&&s.Active&&guide is {Practice:false}?guide:null,landed=pilot&&s.Landed,
            speed=i==null?null:Num(s.Speed),radar=i!=null&&FlightValidity.Radar(s.Radar,d.Quantum)?Num(s.Radar):null,
            altitude=i?.HasAltitude==true?Num(i.Altitude):null,vertical=i==null?null:Num(s.Vertical),
            heading=Num(i?.Heading),boost=pilot?Pct(d.Reserve):null,
            shield=pilot?Pct(d.Shield):null,hull=pilot?Pct(d.Health):null,
            faces=pilot&&v?.Shields?.Faces is {Count:1 or 2 or 4} faces?faces.Select(n=>Pct(n)).ToArray():null,
            h2=i==null?null:Pct(d.Hydrogen),fuel=i==null?null:Pct(d.Fuel),
            gear=pilot?State(s.Gear):null,vtol=pilot?State(d.Vtol):null,
            master=pilot?d.Master switch{1=>"NAV",2=>"SCM",3=>"STEALTH",_=>null}:null,
            shields=pilot?d.ShieldPower:null,power=pilot?d.Power:null,engines=pilot?d.Engines:null,weapons=pilot?d.Weapons:null,
            coupled=pilot?d.Coupled:null,doors=pilot?(int?)v?.Doors?.OpenState switch{1=>"OPEN",2=>"CLOSED",_=>null}:null,
            eta=jump&&eta>=0?Num(eta):null,km=jump&&km>=0?Num(km):null,calibration=pilot?Pct(d.Calibration):null,
            oxygen=Pct(d.Oxygen),health=Pct(d.Vital),food=Pct(d.Eat),drink=Pct(d.Drink),balance
        });
    }
}

using System;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using Sc.Game.Telemetry.V1;

namespace Clin.FlightAssist;

// The display boundary is a whitelist. No raw protobuf, logs, actor IDs,
// passphrases, contract IDs or commands cross it.
public sealed class DisplayFeed
{
    private sealed record Source(long Stamp,FlightSample Sample,TelemetryStreamResponse Frame);
    private sealed record Extra(double? Eta,double? Km,long? Balance,long Stamp,HangarView? Guide=null,PipObservation? Meter=null);
    private Source? sample;
    // Details are sent once per SDK revision, sometimes one frame later.
    public sealed record Mission(string title,string giver,string objective,uint done,uint total,long? end);
    private Mission? mission;
    private uint? missionRevision;
    static string Label(string? s,int limit=96)=>s!=null&&s.Length<=limit&&!s.Any(char.IsControl)?s.Trim():"";
    private Extra extras=new(null,null,null,0);
    public static readonly string Html=ReadPanel();
    private static string ReadPanel()
    {
        using var r=new StreamReader(typeof(DisplayFeed).Assembly.GetManifestResourceStream("CLIN.Panel.html")!);
        return FleetLibrary.Populate(r.ReadToEnd());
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
                oxygen.Reset();mission=null;missionRevision=null;extras=new(null,null,null,0);revision++;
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
            var track=Active(f)?f.Actor.State.TrackedContract:null;
            if(track==null||track.Revision!=missionRevision)mission=null;
            missionRevision=track?.Revision;
            if(track?.Details is {} m)
                mission=new(Label(m.Title,160),Label(m.GiverName),Label(m.CurrentObjective?.Text,420),
                    m.ObjectivesCompleted,m.ObjectivesTotal,m.HasEndsAtUnixMs&&m.EndsAtUnixMs is >0 and <4102444800000L?m.EndsAtUnixMs:null);
            sample=new(now,s,f);
        }
    }
    public void Reset()
    {
        lock(sync){channelId=modelHint=null;sample=null;mission=null;missionRevision=null;extras=new(null,null,null,0);oxygen.Reset();revision++;}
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
    readonly System.Collections.Concurrent.ConcurrentDictionary<string,byte> commanders=new();
    internal bool Permitted(string id)=>commanders.ContainsKey(id);
    internal void Permit(string id,bool yes){if(yes)commanders[id]=1;else commanders.TryRemove(id,out _);}
    internal void RevokePlans()=>commanders.Clear();
    string? channelId,modelHint;
    DateTimeOffset channelStamp;
    long channelTime;
    internal void ClearHint(){lock(sync){channelId=modelHint=null;}}
    internal void Boarding(ShipChannelNotice n,DateTimeOffset now)
    {
        lock(sync)
        {
            if(PrivateView||n.Stamp<=channelStamp||n.ChannelId==null||(now-n.Stamp).TotalSeconds is < -2 or >12)return;
            channelStamp=n.Stamp;
            if(n.Joined){channelId=n.ChannelId;modelHint=Label(n.Model,64);channelTime=Stopwatch.GetTimestamp();}
            else if(channelId==n.ChannelId)channelId=modelHint=null;
        }
    }
    internal volatile string? CrewJson;
    internal volatile bool PrivateView;
    internal string ForDisplay(bool money,bool navigation=false,bool missions=false,string device="")
    {
        string json=Read(money,navigation,missions);
        var crew=PrivateView?null:CrewJson;
        if(!PrivateView&&json.StartsWith("{\"state\":\"live\"",StringComparison.Ordinal))
        {
            lock(sync)
            {
                if(modelHint!=null&&Stopwatch.GetElapsedTime(channelTime).TotalSeconds<=20)
                    json=json[..^1]+",\"boardingModel\":"+JsonSerializer.Serialize(modelHint)+"}";
            }
        }
        if(crew!=null&&Permitted(device))json=json[..^1]+",\"commandEnabled\":true}";
        return crew==null?json:json[..^1]+",\"crewLink\":"+crew+"}";
    }
    public string Read(bool money,bool navigation=false,bool missions=false)
    {
        Source? row;Extra e;Mission? job;
        lock(sync){row=sample;e=extras;job=mission;}
        if(row==null||Stopwatch.GetElapsedTime(row.Stamp).TotalSeconds>=1.5)return "{\"state\":\"offline\"}";
        bool fresh=Stopwatch.GetElapsedTime(e.Stamp).TotalSeconds<1.5;
        return Encode(row.Sample,row.Frame,fresh?e.Eta:null,fresh?e.Km:null,fresh&&money&&!PrivateView?e.Balance:null,fresh&&!PrivateView?e.Guide:null,fresh&&!PrivateView?e.Meter:null,navigation&&!PrivateView,missions&&!PrivateView,job);
    }
    private static double? Num(double? n)=>n.HasValue&&double.IsFinite(n.Value)?Math.Round(n.Value,2):null;
    private static double? Pct(double? n)=>n is >=0 and <=1?Num(n*100):null;
    private static string? State(int? n)=>n switch{1=>"IN",2=>"↓",3=>"OUT",4=>"↑",_=>null};
    public static string Encode(FlightSample s,TelemetryStreamResponse f,double? eta,double? km,long? balance,HangarView? guide=null,PipObservation? meter=null,bool navigation=false,bool missions=false,Mission? job=null)
    {
        var actor=f.Actor?.State;var v=f.Vehicle?.State;var d=s.Data;
        if(f.Game?.State!=GameState.InGame||f.Game.MenuOpen)return "{\"state\":\"standby\"}";
        var vit=f.Actor?.Vitals;
        double? pulse=vit?.HeartRate is >0 and <=400?Num(vit.HeartRate):null;
        double? temperature=vit?.BodyTemperature?.Current is >0 and <100?Num(vit.BodyTemperature.Current):null;
        if(actor==null||d==null)
        {
            // ActorVitals can arrive before ActorState. Never extrapolate a pilot, ship,
            // balance or warning from this partial frame. Keep the oxygen alarm filter.
            if(vit==null)return "{\"state\":\"standby\"}";
            static double? Ratio(Gauge? g)=>g!=null&&g.Max>0&&float.IsFinite(g.Max)?Pct(g.Current/(double)g.Max):null;
            return JsonSerializer.Serialize(new{state="live",phase="crew",model="",pulse,temperature,
                warnings=Array.Empty<string>(),health=Ratio(vit.Health),drink=Ratio(vit.Thirst),food=Ratio(vit.Hunger),
                oxygen=Ratio(vit.Oxygen) is >25 and var o?o:(double?)null});
        }
        bool pilot=d.Pilot&&actor.Locomotion==ActorLocomotionState.Seated&&actor.CrewRole==ActorCrewRole.Pilot&&v?.Type==VehicleType.Spaceship;
        bool foot=actor.Locomotion is ActorLocomotionState.OnFoot or ActorLocomotionState.Eva;
        var i=pilot?v?.Flight?.Instruments:null;
        bool jump=pilot&&d.Quantum==4;
        if(!pilot||jump||!s.Active||s.Menu)meter=null;
        string phase=foot?"eva":!pilot?"crew":jump?"quantum":d.Mode==11?"salvage":d.Mode==7?"mining":
            s.Gear is 2 or 3?"landing":d.Mode==3?"combat":"flight";
        var debug=f.Game.Debug;
        var settings=pilot?v?.Flight?.Settings:null;
        var st=pilot?v?.Flight?.State:null;
        // Only bounded display labels. No game IDs or player names.
        var location=navigation?actor.Location?.Hierarchy.Select(l=>l.DisplayName.Trim())
            .Where(s=>s.Length>0&&s.Length<=96&&!s.Any(char.IsControl)).Take(6).ToArray():null;
        var maker=pilot&&v?.Manufacturer is {Length:>0 and <=64} m?m:null;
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
            state="live",phase,model,warnings,pulse,temperature,maker,
            fleetModel=pilot?FleetLibrary.Resolve(v?.ClassName):null,
            destination=pilot&&navigation?Label(v?.QuantumTravel?.Destination?.DisplayName):null,
            missions,mission=missions?job:null,
            location,crime=navigation?(uint?)actor.CrimeStat:null,
            fps=Num(debug?.Fps),serverFps=Num(debug?.Server?.Fps),ping=Num(debug?.Network?.PingMs),
            gpu=debug?.HasGpuMs==true?Num(debug.GpuMs):null,vram=debug?.Vram?.UsedMb,
            main=Num(debug?.MainThreadMs),render=Num(debug?.RenderThreadMs),
            gForce=Num(i?.GMeter?.Current),gPeak=Num(i?.GMeter?.Max),
            lights=pilot?(bool?)v?.LightsEnabled:null,night=settings?.FlightLightAmplification,
            safe=settings?.IfcsGSafe?.Active,limit=settings?.IfcsSpeedLimiter?.Active,
            scanning=pilot&&actor.HasOperatorMode?(bool?)((int)actor.OperatorMode==6):null,
            safeAvailable=settings?.IfcsGSafe?.Enabled,limitAvailable=settings?.IfcsSpeedLimiter?.Enabled,
            coupledAvailable=settings?.IfcsCoupled?.Enabled,
            transform=st?.HasTransformation==true?State((int)st.Transformation):null,
            locked=pilot?(int?)v?.Doors?.LockState switch{1=>false,2=>true,_=>(bool?)null}:null,
            quantumState=pilot&&v?.QuantumTravel!=null?(int?)v.QuantumTravel.State:null,
            crewRole=actor.Locomotion==ActorLocomotionState.Seated?actor.CrewRole switch{
                ActorCrewRole.Pilot=>"Pilot",ActorCrewRole.Gunner=>"Schütze",ActorCrewRole.Crew=>"Crew",_=>null}:null,
            // These switches carry no numeric pip count or capacity.
            energySystems=pilot&&v?.Power is {} groups?new{
                coolers=groups.Coolers,radar=groups.Sensors,life=groups.LifeSupport,gravity=groups.GravityGenerators
            }:null,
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

using System;
using System.Collections.Generic;
using System.Linq;
namespace Clin.FlightAssist;
public sealed class Personal
{
    public string Model {get;set;}="";
    public string[] Layout {get;set;}=Array.Empty<string>();
    public bool Fold {get;set;}=true;
    public HashSet<string> Favorites {get;set;}=new();
    public HashSet<string> Fleet {get;set;}=new();
    public HashSet<string> Folded {get;set;}=new();
    public string Profile {get;set;}="Standard";
    public bool AutoMode {get;set;}
    public bool Learn {get;set;}
    public bool Chime {get;set;}
    public bool Hotkey {get;set;}
    public int[] Keys {get;set;}=Shortcut.Defaults();
    public bool EnglishUI {get;set;}
    public string Device {get;set;}="";
    public int Routine {get;set;}=100;
    public int Critical {get;set;}=100;
    public Dictionary<string,string> Ships {get;set;}=new();
    public Dictionary<string,bool> Choices {get;set;}=new();
    public Dictionary<string,string> Texts {get;set;}=new();
    public Dictionary<string,string> Lists {get;set;}=new();
    public Dictionary<string,string> Ipa {get;set;}=new();
    public static string[] SplitSteps(string text)=>text.Split('\n',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries);
    public static bool ValidList(string text)=>!string.IsNullOrWhiteSpace(text)&&text.Length<=4000&&SplitSteps(text).All(s=>s.Length<=160);
    public Dictionary<string,int> Gains {get;set;}=new();
    public static readonly string[] Names={"Standard","Combat","Salvage","Mining","Transport","Minimal","Custom"};
    public static readonly Announcement[] Landing={
        new("height","{m} meters","{m} Meter",1),new("touchdown","Touchdown","Aufgesetzt",1),
        new("geardown","Landing gear deployed","Fahrwerk ausgefahren",1),new("gearup","Landing gear retracted","Fahrwerk eingefahren",1),
        new("gearwarn","Check landing gear","Fahrwerk prüfen",2),new("sink","Sink rate","Sinkrate zu hoch",3),
        new("pullup","Pull up","Hochziehen",4),new("prox","Warning!","Warnung!",3),
        new("missile","Missile warning","Raketenwarnung",4)};
    public string Select(FlightSample? frame)
    {
        if(frame==null)return Profile;
        if(Ships.TryGetValue(frame.ShipClass,out var mapped))return mapped;
        if(!AutoMode)return Profile;
        return frame.Data?.Mode switch{3 or 4 or 5=>"Combat",7=>"Mining",11=>"Salvage",8 or 9=>"Transport",_=>Profile};
    }
    public bool Allows(string profile,Announcement a,Preferences p)
    {
        if(Choices.TryGetValue(profile+"/"+a.Key,out bool on))return on;
        var id=a.Key;
        var cue=Cue.ById.GetValueOrDefault(id);
        if(profile=="Standard" || profile=="Custom")return cue==null || p.Options.GetValueOrDefault(id,cue.Default);
        if(a.Priority>=3)return true;
        if(profile=="Minimal")return false;
        if(cue==null||cue.Group=="Checklisten")return true;
        if(id is "jump" or "exit" or "gearwarn" or "engineOff" or "vital" or "o25")return true;
        if(profile=="Combat")return cue.Group=="Schilde"||id.StartsWith("damage")||id is "combat" or "scm" or "nav" or "weaponOff" or "weaponOn";
        if(cue.Group=="Quantum"||cue.Group=="Schäden und Treibstoff")return true;
        if(id is "scan" or "flight" or "refuel" or "nav" or "scm" or "vtolOn" or "vtolOff" or "shieldOff")return true;
        return profile=="Salvage"&&id=="salvage"||profile=="Mining"&&id=="mine";
    }
    public string Phrase(Announcement a,bool de)
    {
        var original=de?a.German:a.English;
        if(a.Key=="online" || a.Key=="height" && original.Length==1)return original;
        return Texts.TryGetValue((de?"de/":"en/")+a.Key,out var value)?value.Replace("{m}",original.Split(' ')[0]):original;
    }
    public float Gain(Announcement a,int volume)=>Math.Clamp(volume/100f*(a.Priority>=3?Critical:Routine)/100f*Gains.GetValueOrDefault(a.Key,100)/100f,0,1);
    public bool Valid()=>Model!=null&&Layout!=null&&Favorites!=null&&Fleet!=null&&Folded!=null&&Names.Contains(Profile)&&Device is {Length:<=256}&&Routine is >=0 and <=100&&Critical is >=0 and <=100&&
        Lists!=null&&Lists.Count<=32&&Lists.All(x=>x.Key.Length is >0 and <=120&&ValidList(x.Value))&&
        Ipa!=null&&Ipa.All(x=>!string.IsNullOrWhiteSpace(x.Value)&&x.Value.Length<=200)&&
        Ships!=null&&Ships.All(x=>Names.Contains(x.Value))&&Choices!=null&&Gains!=null&&Gains.All(x=>x.Value>=0&&x.Value<=100)&&
        Texts!=null&&Texts.All(x=>!string.IsNullOrWhiteSpace(x.Value)&&x.Value.Length<=160&&(!x.Key.EndsWith("/height")||x.Value.Contains("{m}")));
}
public sealed class FlightSession
{
    public double Seconds,Metres,Max;
    private double time=-1,previous;
    private string ship="";
    private bool moving,learned;
    private readonly List<double> samples=new();
    private double since;
    public void Break(){time=-1;moving=false;learned=false;samples.Clear();}
    public double? Feed(FlightSample f,double now,bool learn)
    {
        var dt=now-time;
        if(ship!=f.ShipClass||time<0||dt>1.5||dt<=0){Break();ship=f.ShipClass;}
        time=now;
        bool flying=f.Active&&!f.Landed&&double.IsFinite(f.Speed)&&f.Speed>=0;
        if(flying)
        {
            if(moving){Seconds+=dt;Metres+=dt*(previous+f.Speed)*.5;}
            Max=Math.Max(Max,f.Speed);previous=f.Speed;
        }
        moving=flying;
        if(!f.Landed)learned=false;
        if(!learn||!f.Active||!f.Landed||f.Gear!=3||ship.Length==0||!(f.Speed>=0&&f.Speed<.4)||
            !(Math.Abs(f.Vertical)<.25)||!(f.Radar>0&&f.Radar<=500)||learned)
        {samples.Clear();return null;}
        if(samples.Count==0)since=now;
        samples.Add(f.Radar);
        if(samples.Max()-samples.Min()>.4){samples.Clear();return null;}
        if(samples.Count<15||now-since<3)return null;
        learned=true; samples.Sort();return Math.Round(samples[samples.Count/2],2);
    }
}

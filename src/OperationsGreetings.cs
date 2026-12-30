using System;
using System.Collections.Generic;
using System.Text.Json;
using Sc.Game.Telemetry.V1;

namespace Clin.FlightAssist;

public sealed record GreetingOptions(bool First=false,bool Return=false,bool Room=true,int Minutes=1,
    bool Manual=false,string Callsign="",bool IncludeModel=true,bool ShipChannel=true)
{
    public static GreetingOptions Parse(string json)
    {
        var g=JsonSerializer.Deserialize<GreetingOptions>(json);
        if(g==null||g.Minutes is not (1 or 3 or 5 or 10)||g.Callsign==null||g.Callsign.Length>32||
           !System.Linq.Enumerable.All(g.Callsign,c=>char.IsLetterOrDigit(c)||c is ' ' or '-' or '.' or '_'))
            throw new JsonException("Begrüßung · Einstellungen ungültig");
        return g with{Callsign=g.Callsign.Trim()};
    }
    public bool Enabled(string key)=>key switch{Greeting.First=>First,Greeting.Return=>Return,_=>false};
}

public static class Greeting
{
    public const string First="welcome.first",Return="welcome.return";
    public static bool Is(string key)=>key is First or Return;
    public static Announcement Call(string key,string name="",string model="",bool limitedPiper=false)
    {
        name=name.Trim();
        if(name.StartsWith("Commander ",StringComparison.OrdinalIgnoreCase))name=name[10..].Trim();
        if(key==Return)return new(Return,"Welcome back.","Willkommen zurück.",0);
        if(limitedPiper)
        {
            if(!ModelPhones.English.ContainsKey(model))model="";
        }
        string who=name.Length>0?"Commander "+name:"Commander";
        if(name==""&&model=="")return new(First,"Welcome aboard, Commander.","Willkommen an Bord, Commander.",0);
        string en=model==""?"":" the "+model;
        string de=model==""?"":" der "+model;
        return new(First,"Welcome aboard"+en+", "+who+".","Willkommen an Bord"+de+", "+who+".",0)
            {Boarding=new(model,name){SpellUnknown=limitedPiper}};
    }
    public static Announcement Preview(string key,GreetingOptions options,string currentModel,bool privacy,bool limitedPiper)
    {
        string model=currentModel.Length>0?currentModel:"Asgard";
        return Call(key,privacy?"":options.Callsign,privacy||!options.IncludeModel?"":model,limitedPiper);
    }
    public static string Sound(Announcement call,string phrase,bool de)
    {
        if(call.Boarding is not {} names)return Sound(call.Key,phrase,de);
        if(phrase!=(de?call.German:call.English))return "free:"+phrase;
        return names.Phones(de) is string ipa?"ipa:"+ipa:"free:"+phrase;
    }
    public static string Sound(string key,string phrase,bool de)
    {
        var line=Call(key);
        if(phrase!=(de?line.German:line.English))return "free:"+phrase;
        var aboard=Audition.Set[6];
        return "ipa:"+(key==Return?(de?"vɪlkˈɔmən tsuːʁˈʏk.":"wˈɛlkəm bˈæk."):
            de?aboard.GermanPhones:aboard.EnglishPhones);
    }

    // Mono signed 16-bit. Early reflections and a quiet, damped diffuse tail.
    public static byte[] LightRoom(byte[] dry,int rate)
    {
        if(dry.Length<2||dry.Length%2!=0||rate<8000||rate>192000)return dry;
        int n=dry.Length/2;
        int[] ms={17,23,31,37,44,53,61,73,82,94,109,127,148,174,203,237};
        var mix=new float[n+rate*ms[^1]/1000];
        float low=0;
        for(int i=0;i<n;i++)
        {
            short sample=BitConverter.ToInt16(dry,i*2);
            low+=.52f*(sample-low);
            mix[i]+=sample*.965f;
            for(int j=0;j<ms.Length;j++)
            {
                float gain=Gains[j];
                mix[i+rate*ms[j]/1000]+=low*gain;
            }
        }
        var wet=new byte[mix.Length*2];
        for(int i=0;i<mix.Length;i++)
            BitConverter.TryWriteBytes(wet.AsSpan(i*2),(short)Math.Clamp(MathF.Round(mix[i]),short.MinValue,short.MaxValue));
        return wet;
    }
    private static readonly float[] Gains={.085f,-.069f,.066f,.055f,-.048f,.047f,-.043f,.038f,
        -.033f,.027f,.022f,-.018f,.014f,-.011f,.008f,.004f};
}

// A fresh seat transition and a verified channel notice share one visit. Neither an open door
// nor time spent on foot tells us which side of a ramp the player is on.
public sealed partial class BoardingMonitor
{
    private readonly Dictionary<string,double?> visits=new(StringComparer.OrdinalIgnoreCase);
    private string? seated,candidate;
    private double lastFoot=double.NegativeInfinity;
    private double since,prior=double.NegativeInfinity;
    private double? approaching,away;
    private bool walking,armed,manualPending;
    private ulong? sequence;
    public string? CurrentKey {get;private set;}
    private string model="";
    public string CurrentModel=>seated!=null&&candidate==seated&&!walking?model:"";
    public bool Walking=>walking;
    public void Gap()
    {
        sequence=null;candidate=null;walking=armed=false;approaching=null;CurrentKey=null;
    }
    public void Reset()
    {
        Gap();ResetChannel();seatModels.Clear();visits.Clear();seated=null;away=null;manualPending=false;
    }
    public string? Manual(double now,int minutes,bool firstEnabled=true,bool returnEnabled=true)
    {
        if(!walking||manualPending||channelModel!=""||now<prior||now-prior>=1.5)return null;
        var key=visits.Count==0?Greeting.First:
            away.HasValue&&now-away.Value>=minutes*60?Greeting.Return:null;
        if(key==null||!(key==Greeting.First?firstEnabled:returnEnabled))return null;
        manualPending=true;
        return CurrentKey=key;
    }
    public string? Observe(TelemetryStreamResponse? f,double now,int minutes)
    {
        if(f?.Header==null){Gap();return null;}
        if(f.Game?.State==GameState.FrontEnd){Reset();return null;}
        var a=f.Actor?.State;var v=f.Vehicle?.State;
        if(f.Game?.State!=GameState.InGame){Gap();return null;}
        if(now-prior>=1.5||now<prior||sequence>f.Header.Sequence)Gap();
        if(sequence==f.Header.Sequence)return null;
        sequence=f.Header.Sequence;prior=now;
        // Seat animations sometimes contain intermediate frames with no locomotion
        // or a short menu. Preserve only a recent on-foot edge, never arm at login.
        if(f.Game.MenuOpen||a==null||a.Locomotion==ActorLocomotionState.Unspecified)
        {
            armed=armed&&now-lastFoot<=6;
            walking=false;candidate=null;CurrentKey=null;
            return null;
        }
        if(a.Locomotion is ActorLocomotionState.OnFoot or ActorLocomotionState.Eva)
        {
            if(seated!=null){visits[seated]=now;away=now;seated=null;}
            if(!walking)CurrentKey=null;
            lastFoot=now;walking=armed=true;approaching=null;candidate=null;
            return null;
        }
        if(walking)CurrentKey=null;
        walking=false;
        if(a.Locomotion!=ActorLocomotionState.Seated){Gap();return null;}
        approaching??=now;
        if(now-approaching>15)armed=false;
        if(a.CrewRole==ActorCrewRole.Unspecified||a.CrewRole==ActorCrewRole.Pilot&&
           (v==null||v.Type==VehicleType.Unspecified||string.IsNullOrWhiteSpace(v.ClassName)&&string.IsNullOrWhiteSpace(v.Name)))
        {candidate=null;CurrentKey=null;return null;}
        if(a.CrewRole!=ActorCrewRole.Pilot||v?.Type!=VehicleType.Spaceship)
        {armed=false;candidate=null;CurrentKey=null;return null;}
        var ship=string.IsNullOrWhiteSpace(v.ClassName)?"label:"+Catalog.Norm(v.Name):v.ClassName;
        if(ship=="label:"){candidate=null;return null;}
        if(candidate!=ship){candidate=ship;since=now;CurrentKey=null;return null;}
        if(now-since<.75||seated==ship)return null;
        model=BoardingModel.Resolve(v.Name,v.Manufacturer,ship);
        if(model!=""&&channelModel!=""&&model!=channelModel)channelModel=channelKey="";
        bool seen=visits.TryGetValue(ship,out var left);
        if(model!=""&&!seatModels.Add(model)&&!seen)seen=true;
        var key=!seen?Greeting.First:left.HasValue&&approaching.Value-left.Value>=minutes*60?Greeting.Return:null;
        // A channel join and the following seat confirmation describe one visit.
        bool play=armed&&!manualPending&&channelModel=="";
        visits[ship]=null;seated=ship;armed=false;manualPending=false;away=null;
        return CurrentKey=play?key:null;
    }
}

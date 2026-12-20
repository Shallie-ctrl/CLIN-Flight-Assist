using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;

namespace Clin.FlightAssist;
public sealed class Companion
{
    public bool UseClips {get;set;}
    public bool VoiceAttack {get;set;}
    public Dictionary<string,string> Clips {get;set;}=new();
    public static readonly string[] Commands={"cockpit","telemetrie","widgets","hilfe","uhr-an","uhr-aus","widgets-an","widgets-aus"};
    public static string? Command(string[] args)=>args.Length==2&&args[0]=="--clin"&&Commands.Contains(args[1])?args[1]:null;
    public static readonly Announcement[] Calls=Cue.All.Select(c=>c.Call()).Concat(Personal.Landing)
        .Where(c=>c.Priority<3&&VoicePolicy.Rank(c)<4&&c.Key is not ("height" or "jump")&&!c.German.Contains('{'))
        .Append(new("online","Online","Startansage",0)).DistinctBy(c=>c.Key).OrderBy(c=>c.German).ToArray();
    public static bool LocalClip(string path)=>!string.IsNullOrEmpty(path)&&
        (LogReader.Local(path,".wav")||LogReader.Local(path,".mp3"))&&!path.Contains('\0');
    public string? Get(Announcement call)=>UseClips&&VoicePolicy.Rank(call)<4&&call.Priority<3&&call.Seconds==null&&call.Balance==null&&
        Calls.Any(c=>c.Key==call.Key)&&Clips.TryGetValue(call.Key,out var path)&&LocalClip(path)?path:null;
    public static Companion Parse(string text)
    {
        var c=JsonSerializer.Deserialize<Companion>(text)??throw new InvalidDataException();
        if(c.Clips==null||c.Clips.Any(x=>!LocalClip(x.Value)||!Calls.Any(a=>a.Key==x.Key)))throw new InvalidDataException("Aufnahme-Zuordnungen prüfen");
        return c;
    }
    public static bool Match(string line,string search)=>search.Split(' ',StringSplitOptions.RemoveEmptyEntries)
        .All(term=>line.Contains(term,StringComparison.OrdinalIgnoreCase));
}

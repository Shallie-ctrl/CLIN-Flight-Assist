using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text.Json;

namespace Clin.FlightAssist;

public sealed record CockpitOptions(bool Backup=false,string AlertDevice="",bool Both=false,int SpeechLevel=100,int ToneLevel=100,
    string Marker="",bool SpokenCheck=false,bool Train=false,bool Coach=false,double Goal=2,double SideGoal=5,
    string[]? BackupFields=null)
{
    public static readonly string[] Fields={"radar","vertical","speed","shield","hull","gear","boost","h2","fuel","oxygen"};
    public string[] Selected()=>BackupFields??Fields.Take(4).ToArray();
    public static CockpitOptions Parse(string json)
    {
        var o=JsonSerializer.Deserialize<CockpitOptions>(json);
        if(o is not {AlertDevice.Length:<=200,Marker.Length:<=60,SpeechLevel:>=0 and <=100,ToneLevel:>=0 and <=100,
            Goal:>=.5 and <=6,SideGoal:>=1 and <=15}||o.Selected().Length is <1 or >6||
            o.Selected().Distinct().Count()!=o.Selected().Length||o.Selected().Any(k=>!Fields.Contains(k)))
            throw new InvalidDataException("Einstellungen prüfen.");
        return o;
    }
}

public static class PreflightState
{
    public static bool Current(FlightSample? frame,double age,bool simulation)=>
        !simulation&&age is >=0 and <1.5&&frame is {Menu:false,Data:not null};
}

// A display has to report once before a connection loss can trigger the backup.
public sealed class BackupWatch
{
    readonly HashSet<string> seen=new();
    public bool Update(bool enabled,IEnumerable<string> paired,Func<string,bool> reporting)
    {
        if(!enabled){seen.Clear();return false;}
        seen.IntersectWith(paired);
        bool show=false;
        foreach(var id in paired)
        {
            if(reporting(id))seen.Add(id);
            else if(seen.Contains(id))show=true;
        }
        return show;
    }
}

public record DrillItem(string Key,string Name,int Tone,Announcement Call,AlertRoute Route);
public static class AudioDrill
{
    public static DrillItem[] Order(IEnumerable<DrillItem> items)=>items.Where(i=>i.Route.Mode is 1 or 2)
        .OrderByDescending(i=>VoicePolicy.Rank(i.Call)).ToArray();
    public static int Pick(int count,int previous,Random rng)
    {
        if(count<2)throw new ArgumentException("Mindestens zwei Töne auswählen.");
        if(previous<0||previous>=count)return rng.Next(count);
        int n=rng.Next(count-1);return n<previous?n:n+1;
    }
}
public static class AudioBus
{
    public static int[] Outputs(int speech,int tone,bool both,int rank)=>
        both&&rank>=4&&tone!=speech?new[]{tone,speech}:new[]{tone};
    // Keep the speech sample clock intact while routing the leading warning separately.
    public static (byte[] Main,byte[]? Aux) Route(byte[] pcm,int prefix,bool separate,bool mirror,double voice,double tone)
    {
        if(prefix<0||prefix>pcm.Length||prefix%2!=0||pcm.Length%2!=0)throw new ArgumentException();
        byte[]? aux=separate&&prefix>0?new byte[prefix]:null;
        for(int i=0;i<pcm.Length;i+=2)
        {
            var n=(short)Math.Clamp(BitConverter.ToInt16(pcm,i)*(i<prefix?tone:voice),short.MinValue,short.MaxValue);
            if(aux!=null&&i<prefix){aux[i]=(byte)n;aux[i+1]=(byte)(n>>8);if(!mirror)n=0;}
            pcm[i]=(byte)n;pcm[i+1]=(byte)(n>>8);
        }
        return (pcm,aux);
    }
}
public record RunwaySample(string Model,DateTime At,double Sink,double Side);
public record TrainingStats(int Count,double Mean,double Best,double Side,int Hits,int? Change)
{
    public string Summary()=>$"{Count} Landungen   ·   Sinken Ø {Mean:0.00} m/s   ·   Bestwert {Best:0.00} m/s   ·   Horizontal Ø {Side:0.00} m/s\nZiel erreicht {Hits} / {Count}   ·   "+
        (Change is int n?$"Sinkrate zuletzt {n:+0;-0;0} % gegenüber den fünf davor":"Trend nach zehn Landungen mit messbarem Ausgangswert");
}
public sealed class LandingLog
{
    public List<RunwaySample> Rows {get;set;}=new();
    public static LandingLog Parse(string json)
    {
        var log=JsonSerializer.Deserialize<LandingLog>(json);
        if(log?.Rows==null||log.Rows.Count>2000||log.Rows.Any(x=>x is not {Model.Length:>0 and <=150,Sink:>=0 and <100000,Side:>=0 and <100000}))
            throw new InvalidDataException("Ungültiges Trainingsarchiv.");
        return log;
    }
    public bool Add(Approach a,DateTime at)
    {
        if(a.Grade=="Unvollständig"||string.IsNullOrWhiteSpace(a.Model)||a.Model.Length>150||
           a.Sink is not (>=0 and <100000)||a.Horizontal is not (>=0 and <100000))return false;
        Rows.Add(new(a.Model,at,a.Sink.Value,a.Horizontal.Value));
        if(Rows.Count>2000)Rows.RemoveAt(0);return true;
    }
    public TrainingStats? Stats(string model,double goal,double side)
    {
        var items=Rows.Where(x=>x.Model==model).ToArray();
        if(items.Length==0)return null;
        int? change=null;
        if(items.Length>=10)
        {
            double before=items[^10..^5].Average(x=>x.Sink);
            if(before>=.01)change=(int)Math.Round(100*(items[^5..].Average(x=>x.Sink)/before-1));
        }
        return new(items.Length,items.Average(x=>x.Sink),items.Min(x=>x.Sink),items.Average(x=>x.Side),
            items.Count(x=>x.Sink<=goal&&x.Side<=side),change);
    }
}

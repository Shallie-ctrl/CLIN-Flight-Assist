using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
namespace Clin.FlightAssist;

public sealed record CountdownEntry(Guid Id,int Type,string Label,long End)
{
    public static CountdownEntry Create(int type,string label,int minutes,long now)
    {
        if(type is not (22 or 23 or 28)||minutes is <1 or >525600||label.Length>36||label.Any(char.IsControl))
            throw new InvalidDataException("Titel bis 36 Zeichen und 1–525600 Minuten eingeben.");
        return new(Guid.NewGuid(),type,label.Trim(),checked(now+minutes*60000L));
    }
    public bool Visible(long now)=>Type!=23||End<=now&&now-End<30000;
    public string Line(long now)=>Label+"  "+(now>=End?"Fertig":HudRules.Remaining(End,now));
    public static string Display(IEnumerable<CountdownEntry> all,int type,long now,int limit)
    {
        var list=all.Where(x=>x.Type==type&&x.Visible(now)).OrderBy(x=>x.End<=now?0:1)
            .ThenBy(x=>x.End<=now?-x.End:x.End).ToArray();
        if(list.Length==0)return "—";
        return string.Join("\n",list.Take(limit).Select(x=>x.Line(now)))+(list.Length>limit?"\n+ "+(list.Length-limit):"");
    }
}
public sealed record HudLook(int Style,double X,double Y,double Size,double Text,double Background,string Color,
    bool Locked,bool Game,bool Heading,bool Symbol,bool Back,bool Frame,bool Seconds,bool Date,bool Day,
    bool AutoStart,bool AutoEnd,bool AutoLanding,bool Detail,bool Arrival,bool Distance,bool Percent,string Group="")
{
    public bool Valid()=>Style is >=0 and <=3&&Math.Abs(X)<100000&&Math.Abs(Y)<100000&&
        Size is >=.5 and <=3&&Text is >=0 and <=1&&Background is >=0 and <=1&&Color is {Length:>0 and <=50}&&Group is {Length:<=36};
}
public sealed class WorkspaceOptions
{
    public List<CountdownEntry> Timers {get;set;}=new();
    public Dictionary<string,Dictionary<int,HudLook>> Layouts {get;set;}=new();
    public Dictionary<string,string> Ships {get;set;}=new();
    public bool Automatic {get;set;}
    public bool MissionPopup {get;set;}
    public bool TimerNotice {get;set;}
    public static WorkspaceOptions Parse(string json)
    {
        var v=JsonSerializer.Deserialize<WorkspaceOptions>(json)??throw new InvalidDataException();
        if(v.Timers==null||v.Ships==null||v.Layouts==null||v.Timers.Count>500||
            v.Timers.Any(x=>x==null||x.Label==null||x.Label.Length>36||x.Type is not (22 or 23 or 28)||x.End<=0||x.End>253402300799999)||
            v.Timers.Select(x=>x.Id).Distinct().Count()!=v.Timers.Count||
            v.Layouts.Any(x=>string.IsNullOrWhiteSpace(x.Key)||x.Key.Length>60||x.Value==null||x.Value.Count!=35||
                x.Value.Any(p=>p.Key is <1 or >36 or 2||p.Value?.Valid()!=true))||
            v.Ships.Any(x=>string.IsNullOrWhiteSpace(x.Key)||x.Value==null||!v.Layouts.ContainsKey(x.Value)))
            throw new InvalidDataException("HUD-Daten prüfen");
        return v;
    }
}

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
    bool AutoStart,bool AutoEnd,bool AutoLanding,bool Detail,bool Arrival,bool Distance,bool Percent,string Group="",int LastStyle=1)
{
    public bool Valid()=>LastStyle is >=1 and <=3&&Style is >=0 and <=3&&Math.Abs(X)<100000&&Math.Abs(Y)<100000&&
        Size is >=.5 and <=3&&Text is >=0 and <=1&&Background is >=0 and <=1&&Color is {Length:>0 and <=50}&&Group is {Length:<=36};
}
public sealed class WorkspaceOptions
{
    public List<CountdownEntry> Timers {get;set;}=new();
    public Dictionary<string,Dictionary<int,HudLook>> Layouts {get;set;}=new();
    public Dictionary<string,string> Ships {get;set;}=new();
    public Dictionary<string,HoverOptions> HoverProfiles {get;set;}=new();
    public bool WidgetsOff {get;set;}
    public bool Compact {get;set;}
    public string Active {get;set;}="";
    public string FreeName(string basis)
    {
        string key=basis;
        for(int i=2;Layouts.Keys.Contains(key,StringComparer.OrdinalIgnoreCase);i++)
            key=basis[..Math.Min(45,basis.Length)]+" ("+i+")";
        return key;
    }
    public void Rename(string key,string target)
    {
        if(target.Length is 0 or >60||target.Any(char.IsControl)||Layouts.Keys.Any(x=>x!=key&&x.Equals(target,StringComparison.OrdinalIgnoreCase)))
            throw new InvalidDataException("Eindeutigen Namen eingeben");
        var layout=Layouts[key];Layouts.Remove(key);Layouts.Add(target,layout);
        if(HoverProfiles.Remove(key,out var hover))HoverProfiles[target]=hover;
        foreach(var ship in Ships.Keys.ToArray())if(Ships[ship]==key)Ships[ship]=target;
        if(Active==key)Active=target;
    }
    public bool Automatic {get;set;}
    public bool MissionPopup {get;set;}
    public bool TimerNotice {get;set;}
    public static WorkspaceOptions Parse(string json)
    {
        var v=JsonSerializer.Deserialize<WorkspaceOptions>(json)??throw new InvalidDataException();
        if(v.Active==null||v.Timers==null||v.Ships==null||v.Layouts==null||v.Timers.Count>500||
            v.Timers.Any(x=>x==null||x.Label==null||x.Label.Length>36||x.Type is not (22 or 23 or 28)||x.End<=0||x.End>253402300799999)||
            v.Timers.Select(x=>x.Id).Distinct().Count()!=v.Timers.Count||
            v.Active!=""&&!v.Layouts.ContainsKey(v.Active)||v.Layouts.Any(x=>string.IsNullOrWhiteSpace(x.Key)||x.Key.Length>60||x.Value==null||x.Value.Count!=35||
                x.Value.Any(p=>p.Key is <1 or >36 or 2||p.Value?.Valid()!=true))||
            v.Ships.Any(x=>string.IsNullOrWhiteSpace(x.Key)||x.Value==null||!v.Layouts.ContainsKey(x.Value)))
            throw new InvalidDataException("HUD-Daten prüfen");
        v.HoverProfiles??=new();
        foreach(var key in v.HoverProfiles.Keys.ToArray())
            if(!v.Layouts.ContainsKey(key)||v.HoverProfiles[key]?.Valid()!=true)v.HoverProfiles.Remove(key);
        return v;
    }
}

public sealed record HudExchange(int Version,string Name,Dictionary<int,HudLook> Items)
{
    public HoverOptions? Hover {get;init;}
    public static HudExchange Read(string json)
    {
        var data=JsonSerializer.Deserialize<HudExchange>(json);
        if(data==null||data.Hover?.Valid()==false||data.Version!=1||string.IsNullOrWhiteSpace(data.Name)||data.Name.Length>60||
           data.Name.Any(char.IsControl)||data.Items?.Count!=35||data.Items.Any(p=>
           p.Key is <1 or >36 or 2||p.Value?.Valid()!=true||
           !System.Text.RegularExpressions.Regex.IsMatch(p.Value.Color,@"\A#[0-9a-fA-F]{6}([0-9a-fA-F]{2})?\z")||
           p.Value.Group.Any(char.IsControl)))throw new InvalidDataException("Ungültiges CLIN HUD-Profil.");
        return data;
    }
}

public static class WidgetSwitch
{
    public static bool Visible(bool off,int style,bool preview,bool normal)=>!off&&style>0&&(preview||normal);
    public static int Style(bool on,int remembered)=>on?Math.Clamp(remembered,1,3):0;
}

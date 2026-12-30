using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Clin.FlightAssist;

// The device can report only the layout of its visible page. No browser text,
// telemetry values, commands or profile names are accepted.
public sealed class DisplayFleet
{
    public sealed record Tile(string id,string type,int size,int x,int y,int w,int h);
    public sealed record Overview(int width,int height,string quality,string page,string theme,Tile[] tiles,string visual="tiles");
    public sealed record Command(string seq,string page,string? copy=null,Tile[]? tiles=null);
    static readonly string[] Ids="speed radar vertical heading altitude shield hull boost h2 fuel gear vtol master power engines weapons coupled doors eta arrival km clock calibration oxygen health food drink balance front back port starboard mode ctlGear ctlVtol ctlDoors ctlPower ctlShields ctlWeapons ctlEngines ctlAtc ctlLights pipWeapons pipShields pipEngines pipCoolers pipRadar".Split();
    public static readonly string[] Pages={"","flight","landing","combat","quantum","salvage","mining","eva","crew","systems","deck","pips","flightdeck"};
    readonly object gate=new();
    readonly Dictionary<string,(long Tick,Overview Data)> previews=new();
    readonly Dictionary<string,(long Tick,Command Value)> commands=new();
    public bool Report(string id,Overview? p)
    {
        if(p==null||p.visual is not ("tiles" or "ship" or "final" or "hangar" or "flightdeck")||p.width is <50 or >20000||p.height is <50 or >20000||p.tiles is not {Length:>0 and <=47}||
           p.quality is not ("Stabil" or "Unterbrochen" or "Verzögert" or "Schwankend")||p.theme is not ("classic" or "tactical" or "glass" or "minimal")||
           string.IsNullOrEmpty(p.page)||(!Pages.Contains(p.page)&&!(p.page.Length is >1 and <=15&&p.page[0]=='p'&&p.page[1..].All(char.IsAsciiDigit)))||
           p.tiles.Any(t=>t==null||!Ids.Contains(t.id)||t.type is not ("g" or "d" or "b" or "t")||t.size is <0 or >2||
              t.x is <0 or >3||t.y is <0 or >66||t.w is <1 or >2||t.h is <1 or >2)||p.tiles.DistinctBy(t=>t.id).Count()!=p.tiles.Length)return false;
        lock(gate)previews[id]=(Environment.TickCount64,p);return true;
    }
    public static Tile[] Preview(Overview p)
    {
        if(p.visual=="tiles")return p.tiles;
        string[] fields=p.visual=="flightdeck"?new[]{"speed","boost","hull","shield","h2","fuel"}:
            p.visual=="ship"?new[]{"hull","shield","power","engines","weapons"}:
            new[]{"radar","vertical","gear","speed"};
        return fields.Select((key,i)=>new Tile(key,"d",0,i%2,i/2,1,1)).ToArray();
    }
    public Overview? Latest(string id)
    {
        lock(gate)return previews.TryGetValue(id,out var p)&&Environment.TickCount64-p.Tick<6000?p.Data:null;
    }
    public Command? Read(string id)
    {
        lock(gate)
        {
            if(!commands.TryGetValue(id,out var c))return null;
            if(c.Value.copy!=null&&Environment.TickCount64-c.Tick>6000)
                commands[id]=c=(c.Tick,c.Value with{copy=null,tiles=null});
            return c.Value;
        }
    }
    public void Show(string id,string page)
    {
        if(!Pages.Contains(page))throw new InvalidDataException();
        lock(gate)commands[id]=(Environment.TickCount64,new(Guid.NewGuid().ToString("N"),page));
    }
    public bool Copy(string from,string to)
    {
        lock(gate)
        {
            if(from==to||Latest(from) is not {} p||Latest(to)==null)return false;
            var cmd=Read(to)??new Command("","");
            commands[to]=(Environment.TickCount64,cmd with{copy=Guid.NewGuid().ToString("N"),tiles=p.tiles});
            return true;
        }
    }
    public void Forget(string id){lock(gate){previews.Remove(id);commands.Remove(id);}}
    public void Clear(){lock(gate){previews.Clear();commands.Clear();}}
}
public sealed class CockpitGroups
{
    public string Active {get;set;}="";
    public bool Auto {get;set;}
    public Dictionary<string,Dictionary<string,string>> Groups {get;set;}=new();
    public static CockpitGroups Parse(string text)
    {
        var g=JsonSerializer.Deserialize<CockpitGroups>(text);
        if(g==null||g.Groups==null||g.Active==null||g.Active!=""&&!g.Groups.ContainsKey(g.Active)||g.Groups.Any(k=>!CopilotPhase.Phases.Contains(k.Key)||k.Value==null||k.Value.Count>64||
            k.Value.Any(p=>p.Key.Length is 0 or >100||!DisplayFleet.Pages.Contains(p.Value))))throw new InvalidDataException("Cockpitprofile prüfen");
        return g;
    }
    public string Page(string group,string device)=>Groups.GetValueOrDefault(group)?.GetValueOrDefault(device)??"";
}

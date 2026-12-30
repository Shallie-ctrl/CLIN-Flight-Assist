using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;

namespace Clin.FlightAssist.Link;

// One current mission per crew room. Never a source of input to the game.
public sealed record StationOrder(string Member,int Point,string Role,string Job,string Status);
public sealed record PlanMark(int Point,string Kind,string By);
public sealed record ShipPlan(string Session,int Revision,string Ship,string Module,int ModuleAt,string Mode,int Muster,
    StationOrder[] Orders,PlanMark[] Marks,string[] Profiles);
public sealed record PlanEdit(string Session,int Revision,string Op,string Ship="",int Point=-1,string Member="",string Value="",string Role="");
internal static class PlanCatalog
{
    internal static readonly string Json=Load();
    internal static readonly Dictionary<string,(string Name,string[] Places)> Ships=Index();
    static string Load()
    {
        using var s=typeof(PlanCatalog).Assembly.GetManifestResourceStream("Flight.Commander.Atlas44.json")!;
        using var r=new StreamReader(s);
        return r.ReadToEnd().Trim();
    }
    static Dictionary<string,(string,string[])> Index()
    {
        var result=new Dictionary<string,(string,string[])>();
        using var doc=JsonDocument.Parse(Json);
        foreach(var p in doc.RootElement.EnumerateArray())
        {
            int area=p.GetProperty("w").GetInt32()*p.GetProperty("h").GetInt32();
            var places=p.GetProperty("points").EnumerateArray().Select(x=>x[0].GetString()+", Deck "+(1+x[1].GetInt32()/area)).ToArray();
            result.Add(p.GetProperty("id").GetString()!,(p.GetProperty("name").GetString()!,places));
        }
        return result;
    }
    internal static string Place(string ship,int point)=>Ships.TryGetValue(ship,out var v)&&point>=0&&point<v.Places.Length?v.Places[point]:"";
    internal static bool Valid(PlanEdit e)=>e.Session is {Length:32}&&e.Ship is {Length:>0 and <=60}&&Ships.ContainsKey(e.Ship)
        && e.Member is {Length:<=32}&&e.Role is {Length:<=16}&&e.Value is {Length:<=60}&& e.Op is
        "select" or "assign" or "release" or "report" or "mark" or "clear" or "save" or "restore" or "delete" or "evac" or "normal" or "combat" or "module";
}

internal sealed partial class CrewRoom
{
    // All operations run under CrewRoom.gate. Profiles are keyed by room-local member IDs,
    // contain no vitals or reports and are stored only on explicit request.
    ShipPlan plan=new(Guid.NewGuid().ToString("N"),0,"","",-1,"normal",-1,[],[],[]);
    string ProfilesFile=>Path.Combine(Path.GetDirectoryName(file)!,"ship-profiles-44.bin");
    Dictionary<string,StationOrder[]>? profiles;
    Dictionary<string,StationOrder[]> Profiles=>profiles??=File.Exists(ProfilesFile)
        ?JsonSerializer.Deserialize<Dictionary<string,StationOrder[]>>(Vault.Read(ProfilesFile))??throw new InvalidDataException():new();
    static readonly string[] ProfileNames={"Flug","Gefecht","Industrie","Rettung"};
    string ProfileKey(string which)=>plan.Ship+"/"+plan.Module+"/"+plan.ModuleAt+"/"+which;
    ShipPlan WithProfiles(ShipPlan next)
    {
        var prefix=next.Ship+"/"+next.Module+"/"+next.ModuleAt+"/";
        return next with{Profiles=ProfileNames.Where(x=>Profiles.ContainsKey(prefix+x)).ToArray()};
    }
    void RemoveOrders(string id)
    {
        if(plan.Orders.Any(o=>o.Member==id))plan=plan with{Revision=plan.Revision+1,Orders=plan.Orders.Where(o=>o.Member!=id).ToArray()};
    }
    string Edit(Contact me,PlanEdit? e)
    {
        if(e==null||!PlanCatalog.Valid(e)||e.Session!=plan.Session||e.Revision!=plan.Revision)
            return "Plan veraltet oder ungültig. Erneut prüfen.";
        if(!me.Admin&&e.Op is not ("report" or "mark"))return "Nur für die Crew-Leitung.";
        if(e.Op!="select"&&e.Ship!=plan.Ship)return "Anderes Schiff aktiv.";
        var next=plan;
        var orders=plan.Orders.ToList();
        bool valid=PlanCatalog.Place(e.Ship,e.Point)!="";
        bool known(string id)=>book.Any(k=>k.Value.Id==id&&!k.Value.Blocked&&!waiting.ContainsKey(k.Key));
        try
        {
            switch(e.Op)
            {
                case "select" when plan.Ship!=e.Ship:
                    next=WithProfiles(plan with{Ship=e.Ship,Mode="normal",Module="",ModuleAt=-1,Muster=-1,Orders=[],Marks=[]});break;
                case "module" when plan.Ship=="rsi_galaxy"&&(e.Value==""&&e.Point==-1||valid&&e.Value is "Raffinerie" or "Fracht" or "Medizin"):
                    next=WithProfiles(plan with{Module=e.Value,ModuleAt=e.Point});break;
                case "assign" when valid&&known(e.Member)&&Rules.Roles.Contains(e.Role):
                    orders.RemoveAll(o=>o.Member==e.Member);
                    if(orders.Count>=32)return "Alle 32 Plätze geplant.";
                    if(orders.Exists(o=>o.Point==e.Point))return "Station bereits vergeben.";
                    orders.Add(new(e.Member,e.Point,e.Role,Rules.Label(e.Value,60),"Zugewiesen"));
                    next=plan with{Orders=orders.ToArray()};break;
                case "release" when orders.RemoveAll(o=>o.Member==e.Member)>0:next=plan with{Orders=orders.ToArray()};break;
                case "report" when e.Value is "Unterwegs" or "Besetzt" or "Erledigt" or "Hilfe nötig":
                    int i=orders.FindIndex(o=>o.Member==me.Id&&o.Point==e.Point);
                    if(i<0)return "Keine eigene Zuweisung.";
                    orders[i]=orders[i] with{Status=e.Value};next=plan with{Orders=orders.ToArray()};break;
                case "mark" when valid&&e.Value is "Schaden" or "Brand" or "Medic" or "Gesperrt":
                    var marks=plan.Marks.Where(m=>m.Point!=e.Point||m.Kind!=e.Value).ToList();
                    if(marks.Count>=48)return "Meldeliste voll.";
                    marks.Add(new(e.Point,e.Value,me.Name));next=plan with{Marks=marks.ToArray()};break;
                case "clear" when valid:next=plan with{Marks=plan.Marks.Where(m=>m.Point!=e.Point).ToArray()};break;
                case "evac" when valid:next=plan with{Mode="evac",Muster=e.Point};break;
                case "combat":next=plan with{Mode="combat",Muster=-1};break;
                case "normal":next=plan with{Mode="normal",Muster=-1};break;
                case "save" or "delete" when ProfileNames.Contains(e.Value):
                    var saved=new Dictionary<string,StationOrder[]>(Profiles);
                    if(e.Op=="delete")saved.Remove(ProfileKey(e.Value));
                    else
                    {
                        if(orders.Count==0)return "Erst eine Station vergeben.";
                        saved[ProfileKey(e.Value)]=orders.Select(o=>o with{Status="Zugewiesen"}).ToArray();
                        if(saved.Count>400)return "Profilspeicher voll.";
                    }
                    Vault.Save(ProfilesFile,JsonSerializer.SerializeToUtf8Bytes(saved));profiles=saved;next=WithProfiles(plan);break;
                case "restore" when ProfileNames.Contains(e.Value)&&Profiles.TryGetValue(ProfileKey(e.Value),out var savedOrders):
                    if(savedOrders.Any(o=>!known(o.Member)||PlanCatalog.Place(plan.Ship,o.Point)==""))return "Profil enthält unbekannte Mitglieder oder Stationen.";
                    next=plan with{Mode=e.Value=="Gefecht"?"combat":"normal",Muster=-1,Orders=savedOrders.ToArray()};break;
                default:return "Änderung nicht zulässig.";
            }
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or JsonException or System.Security.Cryptography.CryptographicException)
        {return "Profil konnte nicht gelesen oder gespeichert werden.";}
        plan=next with{Revision=plan.Revision+1};
        return "Ship Commander · übernommen";
    }
}

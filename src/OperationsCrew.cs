using System;
using System.Linq;
using System.Text.Json;
using System.Collections.Generic;
using Clin.FlightAssist.Link;
using Sc.Game.Telemetry.V1;

namespace Clin.FlightAssist;

internal sealed class CrewSource
{
    readonly object sync=new();
    readonly OxygenSignal oxygen=new();
    double last=-100;
    string channel="",channelModel="";
    DateTimeOffset channelStamp;
    Report local=new();
    internal void Reset()
    {
        lock(sync){last=-100;oxygen.Reset();channel=channelModel="";local=new();channelStamp=default;}
    }
    internal void Notice(ShipChannelNotice notice,DateTimeOffset now)
    {
        lock(sync)
        {
            if(notice.Stamp<=channelStamp||notice.ChannelId==null||(now-notice.Stamp).TotalSeconds is < -2 or >12)return;
            channelStamp=notice.Stamp;
            if(notice.Joined){channel=notice.ChannelId;channelModel=notice.Model;}
            else if(channel==notice.ChannelId)channel=channelModel="";
        }
    }
    internal void Put(FlightSample s,TelemetryStreamResponse f,double at)
    {
        lock(sync)
        {
            if(f.Game?.State!=GameState.InGame||f.Game.MenuOpen)
            {
                if(f.Game?.State==GameState.FrontEnd)Reset();
                local=new();oxygen.Reset();return;
            }
            if(at-last>=1.5||at<last)oxygen.Reset();
            last=at;
            static double? P(double? v)=>v is >=0 and <=1?Math.Round(v.Value*100,1):null;
            static double? Ratio(Gauge? g)=>g!=null&&g.Max>0&&float.IsFinite(g.Max)?P(g.Current/(double)g.Max):null;
            var vit=f.Actor?.Vitals;var a=f.Actor?.State;var v=f.Vehicle?.State;var d=s.Data;
            if(d!=null)oxygen.Sample(d,at);else oxygen.Reset();
            Vitals? own=vit==null?null:new(Ratio(vit.Health),oxygen.Confirmed?P(d?.Oxygen):null,Ratio(vit.Hunger),Ratio(vit.Thirst),
                vit.HeartRate,vit.BodyTemperature?.Current,vit.Gravity,vit.Pressure,vit.IntoxicationLevel);
            string seat=a?.Locomotion==ActorLocomotionState.Seated?a.CrewRole switch{
                ActorCrewRole.Pilot=>"Pilot",ActorCrewRole.Gunner=>"Schütze",ActorCrewRole.Crew=>"Crew",_=>""}:"";
            VesselData? pilot=null;
            if(seat=="Pilot"&&v?.Type==VehicleType.Spaceship&&d?.Pilot==true)
            {
                string model=BoardingModel.Resolve(v.Name,v.Manufacturer,v.ClassName);
                if(channelModel.Length>0&&model!=""&&!model.Equals(channelModel,StringComparison.OrdinalIgnoreCase))channel=channelModel="";
                pilot=new(model,P(d.Shield),P(d.Health),P(d.Hydrogen),P(d.Fuel),v.Flight?.Instruments==null?null:s.Speed,
                    d.Quantum==4?"Quantum":s.Landed?"Gelandet":s.Gear==3?"Landung":"Flug");
            }
            local=new Report(own,pilot,Seat:seat).Clean();
        }
    }
    internal Report Read(double now,string pin,bool medic,bool ship,bool group)
    {
        lock(sync)
        {
            if(now-last>=1.5||now<last)return new();
            bool link=group&&channel!=""&&Rules.Key(pin)&&local!=new Report();
            return new(medic?local.Medic:null,ship?local.Pilot:null,link?Rules.Hash(pin+channel):"",link?channelModel:"",ship?local.Seat:"");
        }
    }
    internal static string Panel(Board b,string feedback="")=>JsonSerializer.Serialize(new{b.Room,b.Members,b.Round,b.Tasks,b.Self,b.Admin,b.Plan,feedback},new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase});
}

public static class CrewMessages
{
    internal static readonly Dictionary<string,(string De,string En,string IpaDe,string IpaEn)> Lines=new()
    {
        ["station"]=("Commander, neue Station zugewiesen.","Commander, new station assigned.","kəmˈændɜ, nˈɔɪə ʃtat͡sjˈoːn t͡suːɡəvˈiːzən.","kəmˈændɚ, nuː stˈeɪʃən əsˈaɪnd."),
        ["evac"]=("Evakuierung. Zum Sammelpunkt.","Evacuate. Proceed to the assembly point.","evakuˈiːʁʊŋ. t͡sʊm zˈaməlpʊŋkt.","ɪvˈækjuːˌeɪt. pɹəsˈiːd tə ði əsˈɛmbli pˈɔɪnt."),
        ["combat"]=("Gefechtsstationen besetzen.","Man battle stations.","ɡəfˈɛçtsʃtat͡sjˌoːnən bəzˈɛt͡sən.","mæn bˈætəl stˈeɪʃənz."),
        ["sos"]=("Commander, Notruf aus der Crew.","Commander, crew distress call.","kəmˈændɜ, nˈoːtʁuːf aʊs dɛɐ kɹˈuː.","kəmˈændɚ, kɹˈuː dɪstɹˈɛs kˈɔːl."),
        ["medic"]=("Commander, ein Crewmitglied benötigt medizinische Hilfe.","Commander, a crew member needs medical assistance.","kəmˈændɜ, aɪn kɹˈuːmɪtɡliːt bənˈøːtɪçt meditsiːnˈɪʃə hˈɪlfə.","kəmˈændɚ, ɐ kɹˈuː mˈɛmbɚ nˈiːdz mˈɛdɪkəl ɐsˈɪstəns."),
        ["oxygen"]=("Sauerstoff eines Crewmitglieds kritisch.","Crew oxygen critical.","zˈaʊɐʃtɔf aɪnəs kɹˈuːmɪtɡliːts kʁˈɪtɪʃ.","kɹˈuː ˈɑːksɪdʒən kɹˈɪɾɪkəl."),
        ["join"]=("Crewmitglied verbunden.","Crew member connected.","kɹˈuːmɪtɡliːt fɛɐbˈʊndən.","kɹˈuː mˈɛmbɚ kənˈɛktɪd."),
        ["left"]=("Verbindung zu einem Crewmitglied verloren.","Crew member disconnected.","fɛɐbˈɪndʊŋ tsuː aɪnəm kɹˈuːmɪtɡliːt fɛɐlˈoːʁən.","kɹˈuː mˈɛmbɚ dɪskənˈɛktɪd."),
        ["stable"]=("Alle gemeldeten Vitalwerte wieder stabil.","Reported vital signs stable again.","ˈalə ɡəmˈɛldətən vitˈaːlvɛʁtə viːdɐ ʃtˈaːbiːl.","ɹɪpˈɔːɹtɪd vˈaɪtəl sˈaɪnz stˈeɪbəl ɐɡˈɛn."),
        ["ready"]=("Alle verbundenen Crewmitglieder sind bereit.","All connected crew members ready.","ˈalə fɛɐbˈʊndənən kɹˈuːmɪtɡliːdɐ zɪnt bəʁˈaɪt.","ˈɔːl kənˈɛktɪd kɹˈuː mˈɛmbɚ ɹˈɛdi.")
    };
    public static IEnumerable<string> Events=>Lines.Keys;
    public static Announcement Call(string id)=>new("ops.crew."+id,Lines[id].En,Lines[id].De,1);
    internal static Announcement Event(string id,Board? prior,Board current)
    {
        if(id is "station" or "evac"&&current.Plan is {} p)
        {
            var point=id=="evac"?p.Muster:p.Orders.FirstOrDefault(x=>x.Member==current.Self)?.Point??-1;
            var where=PlanCatalog.Place(p.Ship,point);
            var prompt=Call(id);
            if(where!="")return prompt with{CrewPerson=where,German=prompt.German+" "+where+".",English=prompt.English+" "+where+"."};
        }
        var before=prior?.Members.Where(m=>m.Online).ToDictionary(m=>m.Id)??new();
        var online=current.Members.Where(m=>m.Online).ToArray();
        var people=id=="left"?before.Values.Where(m=>online.All(n=>n.Id!=m.Id)):
            online.Where(m=>m.Id!=current.Self&&Changed(id,m,before.GetValueOrDefault(m.Id)));
        var names=people.Select(m=>m.Name).Distinct().Take(2).ToArray();
        var call=Call(id);
        if(names.Length!=1||names[0].Length>20||CallsignVoice.Phones(names[0],true,true)==null)return call;
        string name=names[0];
        return call with{CrewPerson=name,English=name+". "+call.English,German=name+". "+call.German};
    }
    static bool Changed(string id,Member m,Member? prior)=>id switch
    {
        "sos"=>m.Sos&&prior?.Sos!=true,
        "medic"=>m.Data.Medic?.Health is <=25&&prior?.Data.Medic?.Health is not <=25,
        "oxygen"=>m.Data.Medic?.Oxygen is <=20&&prior?.Data.Medic?.Oxygen is not <=20,
        "join"=>prior==null,_=>false
    };
    internal static string Sound(Announcement a,string phrase,bool de,string fallback)
    {
        if(!a.Key.StartsWith("ops.crew.")||!Lines.TryGetValue(a.Key[9..],out var l)||phrase!=(de?a.German:a.English))return fallback;
        if(a.CrewPerson!=null&&a.Key is "ops.crew.evac" or "ops.crew.station")return "free:"+phrase;
        string prefix=a.CrewPerson is string who?CallsignVoice.Phones(who,de,true)+". ":"";
        return "ipa:"+prefix+(de?l.IpaDe:l.IpaEn);
    }
    internal static bool StillCurrent(Announcement a,Board? b)
    {
        if(b==null)return false;
        if(a.Key=="ops.crew.combat")return b.Plan?.Mode=="combat";
        if(a.Key=="ops.crew.evac")return b.Plan is {Mode:"evac"} ep&&PlanCatalog.Place(ep.Ship,ep.Muster)==a.CrewPerson;
        if(a.Key=="ops.crew.station")return b.Plan is {} sp&&sp.Mode!="evac"&&sp.Orders.Any(o=>o.Member==b.Self&&PlanCatalog.Place(sp.Ship,o.Point)==a.CrewPerson);
        var active=b.Members.Where(m=>m.Online);
        var matches=active.Where(m=>m.Id!=b.Self&&(a.CrewPerson==null||a.CrewPerson==m.Name));
        return a.Key[9..] switch
        {
            "sos"=>matches.Any(m=>m.Sos),"medic"=>matches.Any(m=>m.Data.Medic?.Health is <=25),
            "oxygen"=>matches.Any(m=>m.Data.Medic?.Oxygen is <=20),
            "left"=>a.CrewPerson==null||!matches.Any(),"join"=>matches.Any(),
            "ready"=>active.All(m=>m.Ready==true),"stable"=>active.All(m=>m.Data.Medic is {Health:>25,Oxygen:>20}),
            _=>false
        };
    }
    internal static IEnumerable<string> Delta(Board? old,Board next)
    {
        if(next.Plan is {} plan)
        {
            var was=old?.Plan;
            if(plan.Mode=="evac"&&(was?.Mode!="evac"||was.Muster!=plan.Muster||was.Ship!=plan.Ship))yield return "evac";
            if(plan.Mode=="combat"&&was?.Mode!="combat")yield return "combat";
            var mine=plan.Orders.FirstOrDefault(o=>o.Member==next.Self);
            var prev=was?.Orders.FirstOrDefault(o=>o.Member==next.Self);
            if(mine!=null&&plan.Mode!="evac"&&(was?.Ship!=plan.Ship||mine.Point!=prev?.Point||mine.Job!=prev.Job))yield return "station";
        }
        var before=old?.Members.Where(m=>m.Online).ToDictionary(m=>m.Id)??new();
        var online=next.Members.Where(m=>m.Online).ToArray();
        foreach(var m in online.Where(m=>m.Id!=next.Self))
        {
            before.TryGetValue(m.Id,out var prior);
            if(m.Sos&&prior?.Sos!=true)yield return "sos";
            if(m.Data.Medic?.Oxygen is <=20&&prior?.Data.Medic?.Oxygen is not <=20)yield return "oxygen";
            if(m.Data.Medic?.Health is <=25&&prior?.Data.Medic?.Health is not <=25)yield return "medic";
            if(old!=null&&prior==null)yield return "join";
        }
        if(old==null)yield break;
        bool lost=before.Keys.Except(online.Select(m=>m.Id)).Any();
        if(lost)yield return "left";
        if(!lost&&online.Length>0&&before.Values.Any(m=>m.Data.Medic?.Critical()==true)&&
            online.All(m=>m.Data.Medic is {Health:>25,Oxygen:>20}))yield return "stable";
        if(!lost&&next.Round!=0&&online.Length>0&&online.All(m=>m.Ready==true)&&
            (old.Round!=next.Round||before.Values.Any(m=>m.Ready!=true)))yield return "ready";
    }
}

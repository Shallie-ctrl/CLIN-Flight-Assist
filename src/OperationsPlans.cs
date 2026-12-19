using System;
using System.Collections.Generic;
using System.Linq;

namespace Clin.FlightAssist;
public static class Defaults
{
    public static List<Hull> Hulls()=>new(){
        new(),new(){Name="Transport",Muster="Asgard,Valkyrie",VTOL=Capability.Ja,Rampe=Capability.Ja,TempoLimit=30},
        new(){Name="Fracht",Muster="Hull_C,Hull C,Caterpillar,Freelancer,C2 Hercules"},
        new(){Name="Salvage",Muster="Reclaimer,Moth,Fortune,Vulture"},
        new(){Name="Mining",Muster="Prospector,MOLE"},
        new(){Name="Jäger",Muster="Gladius,Arrow,Hornet"},
        new(){Name="Rettung",Muster="Apollo,Cutlass Red,Cutlass_Red,Medivac"},
        new(){Name="Betankung",Muster="Starfarer"},
        new(){Name="Großschiff",Muster="Polaris,890 Jump,890Jump,Idris",MindesthöheM=100,TempoLimit=35}};
    public static List<Procedure> Plans()
    {
        var list=new List<Procedure>();
        void Add(string name,Mode mode,params string[] steps)
        {
            var p=new Procedure{Name=name,Modus=mode};
            foreach(var text in steps)
            {
                var a=text.Split('|');
                var s=new Step{Text=a[^1],Ziel=a.Length>1?Enum.Parse<Goal>(a[0]):Goal.Manuell};
                if(text.StartsWith("Rampe öffnen")){s.Rampe=true;s.Wenn=Guard.SichereÜbergabe;s.Sonst=Policy.Abbrechen;}
                if(s.Ziel==Goal.FahrwerkEin){s.Wenn=Guard.ÜberMindesthöhe;s.Sonst=Policy.Überspringen;}
                if(s.Ziel is Goal.MotorAus or Goal.StromAus){s.Wenn=Guard.AmBoden;s.Sonst=Policy.Abbrechen;}
                if(s.Ziel==Goal.TürenZu)s.ImmerBestätigen=true;
                p.Schritte.Add(s);
            }
            list.Add(p);
        }
        const string power="StromAn|Systeme einschalten", engines="MotorAn|Triebwerke einschalten", close="TürenZu|Außentüren und Rampen schließen und prüfen",
            vtol="VTOLAn|VTOL aktivieren",scm="SCM|SCM wählen",gear="FahrwerkAus|Fahrwerk ausfahren",up="FahrwerkEin|Fahrwerk einfahren",
            lights="Landelichter einschalten",limit="Tempo begrenzen",request="Startfreigabe anfordern",off="MotorAus|Triebwerke ausschalten";
        Add("Normalstart",Mode.Start,power,engines,close,vtol,request);
        Add("Alarmstart",Mode.Start,"Alarmstart. Startbereich prüfen",power,engines,close,request);
        Add("Landung",Mode.Landung,scm,vtol,gear,lights,limit);
        list[^1].Schritte[^1].Aktiv=false;
        Add("Stationslandung",Mode.Landung,scm,gear,"Landefreigabe anfordern",lights,"Hangar und Toröffnung prüfen");
        Add("Durchstarten",Mode.Durchstarten,"Steigflug einleiten","HöheErreicht|Sichere Höhe erreichen",up);
        foreach(var type in new[]{"Truppen","Fahrzeuge"})
        {
            Add(type+" absetzen",Mode.Absetzen,scm,vtol,limit,"Langsam|Position stabilisieren","Rampe öffnen und prüfen","Absetzen bestätigen");
            Add(type+" aufnehmen",Mode.Aufnahme,scm,vtol,limit,"Langsam|Position stabilisieren","Rampe öffnen und prüfen","Aufnahme abgeschlossen und Rampe frei bestätigen",close);
        }
        Add("Kampfbereitschaft",Mode.Normal,scm,close,"Waffenmodus aktivieren");
        Add("Reiseflug",Mode.Normal,up,"VTOLAus|VTOL deaktivieren",close,"NAV|NAV aktivieren");
        Add("Parkposition",Mode.Normal,off,"StromAn|Bordsysteme eingeschaltet lassen");
        Add("Shutdown",Mode.Normal,off,"StromAus|Systeme ausschalten");
        Add("Preflight",Mode.Normal,"Treibstoff und Schäden prüfen",gear,power,engines,close);
        Add("Postflight",Mode.Normal,off,"Ladung prüfen","Verriegelt|Türen verriegeln");
        Add("Quantum",Mode.Normal,close,"NAV|NAV aktivieren","Reiseziel, Treibstoff und Kalibrierung prüfen");
        Add("Andocken",Mode.Andocken,scm,"Andockfreigabe anfordern","Andockpunkt und Abstand prüfen");
        Add("Abdocken",Mode.Abdocken,close,"Abdockfreigabe anfordern","Abstand prüfen");
        Add("Schweben",Mode.Schweben,scm,vtol,"Position halten");
        Add("Tiefflug",Mode.Tiefflug,scm,"Flugweg prüfen");
        Add("Fracht",Mode.Normal,"Ladefläche prüfen","Fracht sichern",close);
        Add("Salvage",Mode.Normal,scm,"Ziel prüfen","Salvage-Modus wählen","Lagerplatz prüfen");
        Add("Mining",Mode.Normal,scm,"Scan durchführen","Mining-Modus wählen","Laderaum prüfen");
        Add("Betankung",Mode.Normal,"Treibstoffvorrat prüfen","Freigabe bestätigen","Verbindung prüfen");
        Add("Medizin",Mode.Normal,"Patient sichern","Medizinische Versorgung prüfen");
        Add("Notlandung",Mode.Landung,scm,gear,"Landefläche prüfen","Besatzung informieren");
        Add("Schiff sichern",Mode.Normal,close,"Verriegelt|Verriegelung prüfen");
        return list;
    }
}
public record Snapshot(FlightSample Flight,Hull Hull,double? Height,int Doors,int Lock,string Phase)
{
    public bool Slow=>Flight.Speed>=0&&Flight.Speed<=Hull.ÜbergabeTempo;
    public bool Check(Guard g)=>g switch{
        Guard.Immer=>true,Guard.AmBoden=>Flight.Landed,Guard.InDerLuft=>!Flight.Landed,
        Guard.Langsam=>Slow,Guard.ÜberMindesthöhe=>!Flight.Landed&&Height>=Hull.MindesthöheM,
        Guard.SichereÜbergabe=>Slow&&(Flight.Landed||Height<=Hull.ÜbergabeHöheM&&Math.Abs(Flight.Vertical)<=1),
        Guard.KeineWarnung=>Flight.Proximity is 1 or 2&&Flight.Missile is 1 or 2&&Phase!="Hohe Sinkrate",
        Guard.ImAnflug=>Phase=="Landeanflug",_=>false};
    public bool Unsupported(Step s)=>s.Rampe&&Hull.Rampe==Capability.Nein||s.Ziel switch{
        Goal.VTOLAn or Goal.VTOLAus=>Hull.VTOL==Capability.Nein,
        Goal.TürenZu or Goal.TürenAuf or Goal.Verriegelt=>Hull.Türen==Capability.Nein,
        _=>false};
    public bool? Reached(Goal g)
    {
        var d=Flight.Data;
        static bool? Is(int? n,int v)=>n is null or 0?null:n==v;
        return g switch{
            Goal.StromAn=>d?.Power,Goal.StromAus=>!d?.Power,Goal.MotorAn=>d?.Engines,Goal.MotorAus=>!d?.Engines,
            Goal.TürenZu=>Is(Doors,2),Goal.TürenAuf=>Is(Doors,1),Goal.Verriegelt=>Is(Lock,2),
            Goal.VTOLAn=>Is(d?.Vtol,3),Goal.VTOLAus=>Is(d?.Vtol,1),
            Goal.FahrwerkEin=>Is(Flight.Gear,1),Goal.FahrwerkAus=>Is(Flight.Gear,3),
            Goal.SCM=>Is(d?.Master,2),Goal.NAV=>Is(d?.Master,1),
            Goal.HöheErreicht=>Height==null?null:Check(Guard.ÜberMindesthöhe),
            Goal.Langsam=>double.IsFinite(Flight.Speed)?Slow:null,_=>null};
    }
}
public sealed class Guide
{
    public Procedure? Plan {get;private set;}
    public bool Test {get;private set;}
    public int Index {get;private set;}
    public string Status {get;private set;}="Bereit";
    public Step? Current=>Plan?.Schritte.ElementAtOrDefault(Index);
    public Action<string> Report=_=>{};
    public Action<Step> Prompt=_=>{};
    public bool RequiresVoice {get;private set;}
    private string ship="";
    private double since;
    private bool prompted;
    public bool Start(Procedure p,Snapshot? s,double now,bool test)
    {
        if(Plan!=null||!p.Aktiv||p.Schritte.Count==0||!test&&(s?.Flight.Active!=true||s.Flight.Menu||p.NurProfil!=""&&s.Hull.Name!=p.NurProfil))return false;
        Plan=p;Test=test;ship=s?.Flight.ShipClass??"";Move(0,now);
        Report((test?"TEST · ":"")+p.Name+" gestartet");return true;
    }
    public void Stop(string reason="Notabbruch")
    {
        if(Plan!=null)Report(Plan.Name+" · "+reason);
        Plan=null;Status=reason;Test=false;prompted=false;
    }
    private void Move(int i,double now){Index=i;since=now;prompted=false;Status="Warten";}
    public void Back(double now){if(Plan!=null)Move(Math.Max(0,Index-1),now);}
    public void Repeat(){if(prompted&&Current is {} s)Prompt(s);}
    public void Tick(Snapshot? snap,double now,bool confirm=false,bool skip=false)
    {
        if(Plan==null)return;
        if(!Test&&(snap?.Flight.Active!=true||snap.Flight.Menu||snap.Flight.ShipClass!=ship||Plan.AbbruchBeiRakete&&snap.Flight.Missile>=3))
        {Stop("Abbruch · Flugzustand oder Verbindung");return;}
        if(Current is not {} step){Stop("Liste beendet");return;}
        void Next(string result){Report(step.Text+" · "+result);Move(Index+1,now);}
        if(!step.Aktiv||skip){Next("Übersprungen");return;}
        if(now-since<step.WartenMs/1000d)return;
        if(now-since>=step.TimeoutSek+step.WartenMs/1000d)
        {if(step.BeiTimeoutWeiter)Next("Zeitlimit");else Stop("Zeitlimit · "+step.Text);return;}
        if(!Test&&snap!.Unsupported(step)){Next("Nicht unterstützt");return;}
        bool guard=Test||snap!.Check(step.Wenn);
        bool? reached=Test?null:snap!.Reached(step.Ziel);
        if(guard&&reached==true&&!step.ImmerBestätigen){Next("Bestätigt");return;}
        var policy=Test?Policy.Bestätigen:!guard?step.Sonst:reached==null&&step.Ziel!=Goal.Manuell?step.Unbekannt:Policy.Bestätigen;
        if(policy==Policy.Abbrechen){Stop("Bedingung fehlt · "+step.Text);return;}
        if(policy==Policy.Überspringen){Next("Übersprungen");return;}
        Status=$"{Index+1}/{Plan.Schritte.Count}   {step.Text}   ·   "+(!guard?"Bedingung fehlt":reached==null?"Unbekannt":reached==true?"Zusatzprüfung":"Ziel offen");
        if(!prompted){prompted=true;RequiresVoice=policy==Policy.Ansagen;Report(Status);Prompt(step);return;}
        if(confirm)Next(Test?"Test":reached==true&&guard?"Bestätigt":"Angenommen · manuell");
    }
}

using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Clin.FlightAssist;

public sealed class RuleBook
{
    public int Format {get;set;}=1;
    public string Active {get;set;}="Standard";
    public Dictionary<string,List<UserRule>> Profiles {get;set;}=new() {["Standard"]=new()};
    public string Json()=>JsonSerializer.Serialize(this,new JsonSerializerOptions{WriteIndented=true});
    public static RuleBook Read(string json)
    {
        if(json.Length>4000000)throw new InvalidDataException("Regeldatei zu groß");
        var book=JsonSerializer.Deserialize<RuleBook>(json,new JsonSerializerOptions{UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow});
        if(book is not {Format:1,Profiles:not null}||!book.Profiles.ContainsKey(book.Active))
            throw new InvalidDataException("Regelprofil fehlt oder Version unbekannt");
        foreach(var (name,list) in book.Profiles)
        {
            if(string.IsNullOrWhiteSpace(name)||name.Length>80||list==null)throw new InvalidDataException("Profilname prüfen");
            foreach(var r in list)(r??throw new InvalidDataException("Leere Regel")).Validate();
        }
        return book;
    }
}

public enum Comparison { Unter, Über, Gleich, Ungleich, Höchstens, Mindestens, Geändert }
public sealed class Criterion
{
    public string Field {get;set;}="Trinken (%)";
    public Comparison Op {get;set;}=Comparison.Unter;
    public string Target {get;set;}="25";
    public double Margin {get;set;}=2;
    internal static bool Number(string s,out double n)=>double.TryParse(s.Replace(',','.'),NumberStyles.Float,CultureInfo.InvariantCulture,out n)&&double.IsFinite(n);
    internal bool Check(string s,bool latched,string? old)
    {
        if(Op==Comparison.Geändert)return old!=null&&s!=old;
        bool numeric=Number(s,out double x);
        bool hasLimit=Number(Target,out double limit);
        bool same=numeric&&hasLimit?x==limit:s.Equals(Target,StringComparison.OrdinalIgnoreCase);
        if(Op==Comparison.Gleich)return same;
        if(Op==Comparison.Ungleich)return !same;
        if(!numeric||!hasLimit)return false;
        double h=latched?Margin:0;
        return Op switch{
            Comparison.Unter=>x<limit+h, Comparison.Höchstens=>x<=limit+h,
            Comparison.Über=>x>limit-h, Comparison.Mindestens=>x>=limit-h,_=>false};
    }
}
public sealed class UserRule
{
    public string Name {get;set;}="Trinkerinnerung";
    public bool Enabled {get;set;}
    public bool Any {get;set;}
    public List<Criterion> Conditions {get;set;}=new(){new()};
    public string Ship {get;set;}="";
    public string Phase {get;set;}="";
    public string De {get;set;}="Trinken empfohlen. Noch {1} Prozent.";
    public string En {get;set;}="Hydration at {1} percent.";
    public string IpaDe {get;set;}="";
    public string IpaEn {get;set;}="";
    public string Voice {get;set;}="";
    public int Volume {get;set;}=100;
    public int Speed {get;set;}=100;
    public int Priority {get;set;}=1;
    public bool Speech {get;set;}=true;
    public bool Visual {get;set;}=true;
    public double Hold {get;set;}=2;
    public double Repeat {get;set;}
    public void Validate()
    {
        if(Conditions==null||Conditions.Any(x=>x==null)||string.IsNullOrWhiteSpace(Name)||Name.Length>80||Conditions.Count==0||(!Speech&&!Visual)||
            Volume is <0 or >100||Speed is <75 or >135||Priority is <0 or >2||
            Hold is <0 or >86400||Repeat is <0 or >86400||Repeat is >0 and <1||
            new[]{De,En,IpaDe,IpaEn,Voice,Ship,Phase}.Any(s=>s==null||s.Length>400)||
            string.IsNullOrWhiteSpace(De)||string.IsNullOrWhiteSpace(En))
            throw new InvalidDataException("Regel prüfen · "+Name+" · Texte, Ausgabe, Zeit oder Wertebereich");
        foreach(var c in Conditions)
        {
            if(string.IsNullOrWhiteSpace(c.Field)||c.Field.Length>240||c.Target==null||c.Target.Length>200||
               !Enum.IsDefined(c.Op)||c.Margin<0||
               (c.Op is not (Comparison.Gleich or Comparison.Ungleich or Comparison.Geändert)&&!Criterion.Number(c.Target,out _)))
                throw new InvalidDataException("Bedingung prüfen · "+Name);
            if((c.Op==Comparison.Geändert||c.Field==RuleEngine.Delta)&&Hold>0)
                throw new InvalidDataException("Bei Änderung oder Buchung die Mindestdauer auf 0 setzen");
        }
    }
    public string Format(bool de,string[] values)
    {
        var text=de?De:En;
        for(int i=0;i<values.Length;i++)
        {
            string s=values[i];
            if(Criterion.Number(s,out double n))s=n.ToString("0.##",de?CultureInfo.GetCultureInfo("de-DE"):CultureInfo.InvariantCulture);
            text=text.Replace("{"+(i+1)+"}",s.Length<=100?s:"…");
        }
        return text.Length>500?text[..500]:text;
    }
}

public sealed class RuleEngine
{
    public const string Delta="Buchung (± aUEC)";
    public static readonly Dictionary<string,string> Aliases=new(){
        ["Essen (%)"]="hunger",["Trinken (%)"]="thirst",["Gesundheit (%)"]="health",["Sauerstoff (%)"]="oxygen"};
    public static readonly string[] Local={Delta,"Kontostand (aUEC)","Flugphase","Laufzeit (min)","Uhrzeit (HH:mm)","Boost (%)"};
    public static readonly Dictionary<string,string> Labels=new(){
        ["Geschwindigkeit (m/s)"]="vehicle.state.flight.instruments.speed",
        ["Radarhöhe (m)"]="vehicle.state.flight.instruments.radar_altitude",
        ["Vertikalgeschwindigkeit (m/s)"]="vehicle.state.flight.instruments.vertical_speed_indicator",
        ["Fahrwerk"]="vehicle.state.flight.state.gear",["Gelandet"]="vehicle.state.flight.state.is_landed",
        ["Schiff"]="vehicle.state.name",["Türstatus"]="vehicle.state.doors.open_state",
        ["Quantum-Status"]="vehicle.state.quantum_travel.state",["Raketenwarnung"]="vehicle.state.annunciators.misl",
        ["Schilde · Meldung"]="vehicle.state.annunciators.shld",["Puls"]="actor.vitals.heart_rate",
        ["Körpertemperatur"]="actor.vitals.body_temperature.current",["Bewegung"]="actor.state.locomotion",
        ["Atmosphäre atembar"]="actor.environment.breathable_atmosphere"};
    public static void Normalize(Dictionary<string,string> f)
    {
        if(f.TryGetValue("vehicle.state.flight.instruments.radar_altitude",out var height)&&
            (!Criterion.Number(height,out var h)||h<=0||h>1000000||f.GetValueOrDefault("vehicle.state.quantum_travel.state")=="Traveling"))
            f.Remove("vehicle.state.flight.instruments.radar_altitude");
        foreach(var pair in Labels)if(f.TryGetValue(pair.Value,out var val))f[pair.Key]=val;
        foreach(var (name,key) in Aliases)
        {
            string path="actor.vitals."+key;
            if(f.TryGetValue(path+".current",out var a)&&f.TryGetValue(path+".max",out var b)&&
               Criterion.Number(a,out var x)&&Criterion.Number(b,out var m)&&m>0&&x>=0&&x<=m)
                f[name]=(100*x/m).ToString(CultureInfo.InvariantCulture);
            else {f.Remove(path+".current");f.Remove(path+".max");f.Remove(name);}
        }
        if(f.TryGetValue("vehicle.state.flight.instruments.boost.reserves",out var s)&&Criterion.Number(s,out var boost)&&boost is >=0 and <=1)
            f["Boost (%)"]=(boost*100).ToString(CultureInfo.InvariantCulture);
    }
    sealed class State
    {
        public double? Since,Last;
        public Dictionary<int,string> Previous=new();
        public HashSet<int> Latched=new();
    }
    readonly Dictionary<UserRule,State> states=new();
    double previous=-100;
    public void Reset(){states.Clear();previous=-100;}
    public bool Fire(UserRule r,Dictionary<string,string> f,double at,out string[] values)
    {
        if(at<previous||at-previous>=1.5)Reset();
        previous=at;
        values=new string[r.Conditions.Count];
        if(!r.Enabled||!Matches("vehicle.state.class_name",r.Ship)&&!Matches("vehicle.state.name",r.Ship)||!Matches("Flugphase",r.Phase))
        {states.Remove(r);return false;}
        bool Matches(string k,string filter)=>filter==""||f.TryGetValue(k,out var val)&&val.Equals(filter,StringComparison.OrdinalIgnoreCase);
        if(!states.TryGetValue(r,out var st))states[r]=st=new();
        bool hit=!r.Any,edge=false;
        for(int i=0;i<values.Length;i++)
        {
            var c=r.Conditions[i];
            bool known=f.TryGetValue(c.Field,out var s)&&!string.IsNullOrWhiteSpace(s)&&s is not ("NaN" or "Infinity" or "-Infinity" or "—" or "Unknown");
            values[i]=known?s!:"—";
            bool ok=known&&c.Check(s!,st.Latched.Contains(i),st.Previous.GetValueOrDefault(i));
            if(ok&&(c.Op==Comparison.Geändert||c.Field==Delta))edge=true;
            if(known)st.Previous[i]=s!;else st.Previous.Remove(i);
            if(ok)st.Latched.Add(i);else st.Latched.Remove(i);
            hit=r.Any?hit||ok:hit&&ok;
        }
        if(!hit){st.Since=st.Last=null;return false;}
        st.Since??=at;
        if(at-st.Since<r.Hold||!edge&&st.Last.HasValue&&(r.Repeat==0||at-st.Last.Value<r.Repeat))return false;
        st.Last=at;return true;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.IO;

namespace Clin.FlightAssist;

public enum Buchungsmodus { Betrag, Kontostand, Beides }
public enum Goal { Manuell, StromAn, StromAus, MotorAn, MotorAus, TürenZu, TürenAuf, Verriegelt, VTOLAn, VTOLAus, FahrwerkAus, FahrwerkEin, SCM, NAV, HöheErreicht, Langsam }
public enum Guard { Immer, AmBoden, InDerLuft, Langsam, ÜberMindesthöhe, SichereÜbergabe, KeineWarnung, ImAnflug }
public enum Policy { Bestätigen, Überspringen, Ansagen, Abbrechen }
public enum Mode { Normal, Start, Landung, Durchstarten, Absetzen, Aufnahme, Schweben, Tiefflug, Andocken, Abdocken }
public enum Capability { Unbekannt, Ja, Nein }
public class Hull
{
    public string Name {get;set;}="Standard";
    public string Muster {get;set;}="";
    public bool Aktiv {get;set;}=true;
    public Capability VTOL {get;set;}
    public Capability Türen {get;set;}
    public Capability Rampe {get;set;}
    public Capability Außendock {get;set;}
    public int TempoLimit {get;set;}=25;
    public int Türtempo {get;set;}=45;
    public int MindesthöheM {get;set;}=60;
    public int ÜbergabeHöheM {get;set;}=6;
    public int ÜbergabeTempo {get;set;}=2;
    public bool Türwarnung {get;set;}=true;
    public override string ToString()=>Name;
}
public class Step
{
    public bool Aktiv {get;set;}=true;
    public string Text {get;set;}="Manuell prüfen";
    public Goal Ziel {get;set;}
    public Guard Wenn {get;set;}
    public Policy Sonst {get;set;}=Policy.Überspringen;
    public Policy Unbekannt {get;set;}
    public int WartenMs {get;set;}
    public int TimeoutSek {get;set;}=90;
    public bool BeiTimeoutWeiter {get;set;}
    public bool Rampe {get;set;}
    public bool ImmerBestätigen {get;set;}
    public bool Sprechen {get;set;}=true;
    public string Ansage {get;set;}="";
    public string WavDatei {get;set;}="";
    public override string ToString()=>(Aktiv?"":"○  ")+Text+"   ·   "+Ziel;
}
public class Procedure
{
    public string Name {get;set;}="Neu";
    public bool Aktiv {get;set;}=true;
    public Mode Modus {get;set;}
    public string NurProfil {get;set;}="";
    public string Taste {get;set;}="";
    public bool AbbruchBeiRakete {get;set;}
    public List<Step> Schritte {get;set;}=new();
    public override string ToString()=>(Aktiv?"":"○ ")+Name+(Taste==""?"":"   ·   "+Taste);
}
public class OpsConfig
{
    public bool Enabled {get;set;}=true;
    public bool ShowPhase {get;set;}=true;
    public bool Filter {get;set;}=true;
    public bool Start {get;set;}=true;
    public bool Landung {get;set;}=true;
    public bool Schweben {get;set;}=true;
    public bool Tiefflug {get;set;}=true;
    public bool Übergabe {get;set;}=true;
    public int MaxSinkrate {get;set;}=10;
    public int NiedrigM {get;set;}=35;
    public int Schwebetempo {get;set;}=3;
    public bool Automatik {get;set;}=true;
    public string Profil {get;set;}="Standard";
    public bool Türen {get;set;}=true;
    public bool Türwechsel {get;set;}=true;
    public bool Schlosswechsel {get;set;}=true;
    public bool Türwarnung {get;set;}
    public int WiederholenSek {get;set;}=0;
    public bool Quantum {get;set;}=true;
    public bool ZielAnzeigen {get;set;}=true;
    public bool RestzeitAnzeigen {get;set;}=true;
    public bool ETAAnzeigen {get;set;}=true;
    public bool KilometerAnzeigen {get;set;}=true;
    public bool FortschrittAnzeigen {get;set;}=true;
    public bool FlugzeitAnzeigen {get;set;}=true;
    public bool QuantumZeitansagen {get;set;}=true;
    public bool DauerAnsagen {get;set;}=true;
    public bool FlugzeitAnsagen {get;set;}
    public bool RestzeitAnsagen {get;set;}
    public string Sekunden {get;set;}="60,30,10";
    public bool EntfernungAnsagen {get;set;}
    public string Kilometer {get;set;}="1000000,100000,10000";
    public bool Missionen {get;set;}=true;
    public bool Missionswechsel {get;set;}
    public bool FristAnsagen {get;set;}
    public string FristenSek {get;set;}="600,300,60";
    public bool Finanzen {get;set;}=true;
    public bool GeldSpeichern {get;set;}=true;
    public bool SaldoAnsagen {get;set;}
    public Buchungsmodus Buchungsansage {get;set;}
    public bool EinnahmenAnsagen {get;set;}=true;
    public bool AusgabenAnsagen {get;set;}=true;
    public int Mindestbetrag {get;set;}
    public bool Ruf {get;set;}=true;
    public bool Blaupausen {get;set;}=true;
    public bool Verlauf {get;set;}
    public bool LogLesen {get;set;}
    public string GameLog {get;set;}="";
    public bool ATC {get;set;}=true;
    public bool ATCAnsagen {get;set;}=true;
    public bool Prozeduren {get;set;}
    public bool SchritteAnsagen {get;set;}=true;
    public bool Sounds {get;set;}
    public bool Tastatur {get;set;}
    public bool Joystick {get;set;}
    public string Bestätigen {get;set;}="Ctrl+F9";
    public string Abbrechen {get;set;}="Ctrl+F12";
    public int LangMs {get;set;}=700;
    public int DoppeltMs {get;set;}=320;
    public List<Hull> Profile {get;set;}=Defaults.Hulls();
    public List<Procedure> Abläufe {get;set;}=Defaults.Plans();
    public Dictionary<string,string> Texte {get;set;}=new();
    public Hull Select(string ship)
    {
        var list=Profile.Where(x=>x.Aktiv);
        return (Automatik?list.FirstOrDefault(x=>x.Muster.Split(',',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries)
            .Any(m=>ship.Contains(m,StringComparison.OrdinalIgnoreCase))):list.FirstOrDefault(x=>x.Name==Profil))
            ??list.FirstOrDefault(x=>x.Name=="Standard")??new Hull();
    }
    public static IEnumerable<int> Levels(string s)=>s.Split(',',StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).Distinct().OrderBy(x=>x);
    public void Validate()
    {
        if(Mindestbetrag<0||!Enum.IsDefined(Buchungsansage)||Texte.Any(x=>x.Value==null||x.Value.Length>400)||MaxSinkrate is <1 or >50||NiedrigM is <1 or >1000||Schwebetempo is <1 or >50||WiederholenSek is <0 or >3600||
           LangMs is <200 or >5000||DoppeltMs is <100 or >1000||Profile.Count>200||Abläufe.Count>200||
           new[]{Sekunden,Kilometer,FristenSek}.Any(s=>Levels(s).Any(i=>i<=0))||
           Profile.Any(h=>string.IsNullOrWhiteSpace(h.Name)||h.TempoLimit is <1 or >200||h.Türtempo is <1 or >5000||h.MindesthöheM is <1 or >10000||h.ÜbergabeTempo is <0 or >100||h.ÜbergabeHöheM is <0 or >500)||
           Profile.Select(h=>h.Name).Distinct().Count()!=Profile.Count||
           Abläufe.Any(p=>string.IsNullOrWhiteSpace(p.Name)||p.Schritte.Count>150||p.Schritte.Any(s=>string.IsNullOrWhiteSpace(s.Text)||s.WartenMs is <0 or >600000||s.TimeoutSek is <1 or >3600)))
            throw new InvalidDataException("Namen, Grenzen und Zeitwerte prüfen.");
        var keys=Abläufe.Where(p=>p.Aktiv).Select(p=>p.Taste).Append(Bestätigen).Append(Abbrechen).Where(k=>k!="").ToArray();
        if(keys.Distinct(StringComparer.OrdinalIgnoreCase).Count()!=keys.Length)throw new InvalidDataException("Doppelte Tastenbelegung.");
        foreach(var item in Profile.Cast<object>().Concat(Abläufe).Concat(Abläufe.SelectMany(p=>p.Schritte)).Append(this))
            if(item.GetType().GetProperties().Any(p=>p.GetValue(item)==null))throw new InvalidDataException("Leeres Feld.");
    }
    static readonly JsonSerializerOptions json=new(){WriteIndented=true,Converters={new JsonStringEnumConverter(null,false)}};
    public static string Write<T>(T value)=>JsonSerializer.Serialize(value,json);
    public static OpsConfig Parse(string data)
    {
        var c=JsonSerializer.Deserialize<OpsConfig>(data,json)??throw new InvalidDataException();
        using var root=JsonDocument.Parse(data);
        if(!root.RootElement.TryGetProperty(nameof(QuantumZeitansagen),out _) && c.DauerAnsagen && c.RestzeitAnsagen && c.FlugzeitAnsagen)
            c.RestzeitAnsagen=c.FlugzeitAnsagen=false;
        if(!root.RootElement.TryGetProperty(nameof(GeldSpeichern),out _)&&root.RootElement.TryGetProperty(nameof(Verlauf),out _))
            c.GeldSpeichern=c.Verlauf;
        c.Validate();return c;
    }
}
public static class FlightContext
{
    public static (string,bool) Resolve(FlightSample s,double? h,Limits l,OpsConfig? c,string intent,bool launch)
    {
        if(!s.Active)return ("—",false);
        if(s.Landed)return (s.Data?.Engines==true?"Startvorbereitung":"Geparkt",false);
        if(c==null||!c.Enabled)return ("—",false);
        var hull=c.Select(s.ShipClass+" "+s.Ship);
        bool slow=s.Speed>=0&&s.Speed<=hull.TempoLimit;
        bool safe=slow&&double.IsFinite(s.Vertical)&&s.Vertical>=-c.MaxSinkrate&&s.Vertical> -l.Sink&&
            (s.Vertical> -Math.Max(5,l.Sink*.5)||h/(-s.Vertical)>=l.Pull);
        bool low=h<=c.NiedrigM;
        bool approach=s.Gear is 2 or 3 && (h==null||h<=l.Zone);
        if(s.Vertical<=-l.Sink&&h<=l.Zone)return ("Hohe Sinkrate",false);
        bool quiet=c.Filter&&safe;
        if(intent is "Absetzen" or "Aufnahme" && low && slow)return (intent,quiet&&c.Übergabe);
        if((launch||low&&s.Gear is 3 or 4&&s.Vertical>1||intent is "Start" or "Durchstarten")&&s.Vertical>=0&&(h==null||h<=l.Zone)&&slow)return (intent=="Durchstarten"?intent:"Abheben",quiet&&c.Start);
        if(low&&s.Speed<=c.Schwebetempo&&Math.Abs(s.Vertical)<=1)return ("Schwebeflug",quiet&&c.Schweben);
        if((approach||intent is "Landung" or "Andocken")&&slow&&(s.Vertical<=1||h==null))return ("Landeanflug",quiet&&c.Landung);
        if(low&&slow&&intent=="Tiefflug")return ("Tiefflug",quiet&&c.Tiefflug);
        return (s.Data?.Quantum==3?"Quantum-Vorbereitung":s.Vertical>1?"Steigflug":s.Vertical< -1?"Sinkflug":s.Data?.Master==1?"Reiseflug":"Normalflug",false);
    }
}

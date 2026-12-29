using System;
using System.Collections.Generic;
using System.Linq;
namespace Clin.FlightAssist;

public record Cue(string Group,string Id,string En,string De,string Ipa,int Priority=1,bool Default=true)
{
    public Announcement Call()=>new(Id,En,De,Priority);
    public static readonly Cue[] All={
        new("Checklisten","gearEarly","Deploy landing gear","Fahrwerk ausfahren","dɪplˈɔɪ lˈændɪŋ ɡˈɪɹ.",2),
        new("Checklisten","gearWarn","Warning, landing gear","Warnung, Fahrwerk prüfen","wˈɔːɹnɪŋ, lˈændɪŋ ɡˈɪɹ!",3),
        new("Checklisten","gearCritical","Landing gear critical","Fahrwerk kritisch","lˈændɪŋ ɡˈɪɹ kɹˈɪɾɪkəl!",4),
        new("Checklisten","retract","Retract landing gear","Fahrwerk einfahren","ɹɪtɹˈækt lˈændɪŋ ɡˈɪɹ.",2),
        new("Checklisten","slow","Reduce approach speed","Anfluggeschwindigkeit reduzieren","ɹɪdˈuːs ɐpɹˈoʊtʃ spˈiːd.",2),
        new("Checklisten","vtolCheck","Check V T O L","Vertikalflug prüfen","tʃˈɛk vˈiː tˈiː ˈoʊ ˈɛl.",1),
        new("Checklisten","park","Check engine power","Triebwerke nach Landung prüfen","tʃˈɛk ˈɛndʒɪn pˈaʊɚ.",1),
        new("Checklisten","preEngine","Check engines","Triebwerke prüfen","tʃˈɛk ˈɛndʒɪnz.",2),
        new("Checklisten","preGear","Check gear position","Fahrwerkstellung prüfen","tʃˈɛk ɡˈɪɹ pəzˈɪʃən.",2),
        new("Checklisten","preShield","Check shields","Schilde prüfen","tʃˈɛk ʃˈiːldz.",2),
        new("Checklisten","preFuel","Check fuel","Treibstoff prüfen","tʃˈɛk fjˈuːəl.",2),
        new("Checklisten","preDamage","Check ship integrity","Schiffszustand prüfen","tʃˈɛk ʃˈɪp ɪntˈɛɡɹɪɾi.",2),
        new("Checklisten","preDone","Preflight checks complete","Startprüfung abgeschlossen","pɹˈiːflaɪt tʃˈɛks kəmplˈiːt.",1),
        new("Checklisten","incomplete","Preflight data incomplete","Startdaten unvollständig","pɹˈiːflaɪt dˈeɪɾə ɪnkəmplˈiːt.",1),
        new("Näherung","proxHigh","Danger!","Gefahr!","dˈeɪndʒɚ!",4),

        new("Quantum","spool","Quantum drive spooling","Quantum-Antrieb startet","kwˈɑːntəm dɹˈaɪv spˈuːlɪŋ."),
        new("Quantum","ready","Quantum drive ready","Quantum-Antrieb bereit","kwˈɑːntəm dɹˈaɪv ɹˈɛdi."),
        new("Quantum","jump","Quantum jump initiated","Quantumsprung gestartet","kwˈɑːntəm dʒˈʌmp ɪnˈɪʃieɪɾɪd.",2),
        new("Quantum","exit","Quantum travel ended","Quantumflug beendet","kwˈɑːntəm tɹˈævəl ˈɛndɪd.",2),
        new("Betriebsarten","salvage","Salvage mode","Bergungsmodus","sˈælvɪdʒ mˈoʊd.",2),
        new("Betriebsarten","mine","Mining mode","Bergbaumodus","mˈaɪnɪŋ mˈoʊd.",2),
        new("Betriebsarten","refuel","Refueling mode","Betankungsmodus","ɹiːfjˈuːəlɪŋ mˈoʊd.",2),
        new("Betriebsarten","scan","Scanning mode","Scanmodus","skˈænɪŋ mˈoʊd."),
        new("Betriebsarten","flight","Flight mode","Flugmodus","flˈaɪt mˈoʊd."),
        new("Betriebsarten","combat","Weapons mode","Waffenmodus","wˈɛpənz mˈoʊd.",1,false),
        new("Betriebsarten","nav","Navigation mode","Navigationsmodus","nævɪɡˈeɪʃən mˈoʊd."),
        new("Betriebsarten","scm","S C M mode","SCM-Modus","ˈɛs sˈiː ˈɛm mˈoʊd."),
        new("Schilde","shieldOn","Shields online","Schilde eingeschaltet","ʃˈiːldz ˈɑːnlaɪn.",2),
        new("Schilde","shieldOff","Shields offline","Schilde ausgeschaltet","ʃˈiːldz ˈɔːflaɪn.",2),
        new("Schilde","shield50","Shields at fifty percent","Schilde bei fünfzig Prozent","ʃˈiːldz æt fˈɪfti pɚsˈɛnt.",2),
        new("Schilde","shield25","Shields critical","Schilde kritisch","ʃˈiːldz kɹˈɪɾɪkəl!",3),
        new("Schilde","shield0","Shields down","Schilde ausgefallen","ʃˈiːldz dˈaʊn!",3),
        new("Schilde","restore","Shields restored","Schilde wiederhergestellt","ʃˈiːldz ɹɪstˈɔːɹd."),
        new("Schiffssysteme","engineOn","Engines online","Triebwerke eingeschaltet","ˈɛndʒɪnz ˈɑːnlaɪn."),
        new("Schiffssysteme","engineOff","Engines offline","Triebwerke ausgeschaltet","ˈɛndʒɪnz ˈɔːflaɪn.",2),
        new("Schiffssysteme","weaponOn","Weapons online","Waffen eingeschaltet","wˈɛpənz ˈɑːnlaɪn.",1,false),
        new("Schiffssysteme","weaponOff","Weapons offline","Waffen ausgeschaltet","wˈɛpənz ˈɔːflaɪn.",1,false),
        new("Schiffssysteme","vtolOn","V T O L enabled","Vertikalflug aktiviert","vˈiː tˈiː ˈoʊ ˈɛl ɪnˈeɪbəld."),
        new("Schiffssysteme","vtolOff","V T O L disabled","Vertikalflug deaktiviert","vˈiː tˈiː ˈoʊ ˈɛl dɪsˈeɪbəld."),
        new("Schiffssysteme","coupled","Coupled mode","Gekoppelter Flug","kˈʌpəld mˈoʊd."),
        new("Schiffssysteme","decoupled","Decoupled mode","Entkoppelter Flug","diːkˈʌpəld mˈoʊd."),
        new("Quantum","calStart","Calibrating","Kalibrierung läuft","kˈælɪbɹˌeɪɾɪŋ."),
        new("Quantum","calDone","Calibration complete","Kalibrierung abgeschlossen","kˌælɪbɹˈeɪʃən kəmplˈiːt."),
        new("Quantum","calLost","Calibration lost","Kalibrierung verloren","kˌælɪbɹˈeɪʃən lˈɔːst.",2),
        new("Schäden und Treibstoff","damage75","Ship damage detected","Schiff beschädigt","ʃˈɪp dˈæmɪdʒ dɪtˈɛktɪd.",2),
        new("Schäden und Treibstoff","damage50","Ship integrity fifty percent","Schiffszustand fünfzig Prozent","ʃˈɪp ɪntˈɛɡɹɪɾi fˈɪfti pɚsˈɛnt.",2),
        new("Schäden und Treibstoff","damage25","Ship integrity critical","Schiffszustand kritisch","ʃˈɪp ɪntˈɛɡɹɪɾi kɹˈɪɾɪkəl!",3),
        new("Schäden und Treibstoff","h25","Hydrogen fuel low","Wasserstoff knapp","hˈaɪdɹədʒən fjˈuːəl lˈoʊ.",2),
        new("Schäden und Treibstoff","h10","Hydrogen fuel critical","Wasserstoff kritisch","hˈaɪdɹədʒən fjˈuːəl kɹˈɪɾɪkəl!",3),
        new("Schäden und Treibstoff","q25","Quantum fuel low","Quantumtreibstoff knapp","kwˈɑːntəm fjˈuːəl lˈoʊ.",2),
        new("Schäden und Treibstoff","q10","Quantum fuel critical","Quantumtreibstoff kritisch","kwˈɑːntəm fjˈuːəl kɹˈɪɾɪkəl!",3),
        new("Vitalwerte","vital","Vital signs critical","Vitalwerte kritisch","vˈaɪɾəl sˈaɪnz kɹˈɪɾɪkəl!",4),
        new("Vitalwerte","o25","Oxygen low","Sauerstoff niedrig","ˈɑːksɪdʒən lˈoʊ.",2),
        new("Vitalwerte","o10","Oxygen critical","Sauerstoff kritisch","ˈɑːksɪdʒən kɹˈɪɾɪkəl!",4),
        new("Vitalwerte","drink","Hydration low","Flüssigkeit niedrig","haɪdɹˈeɪʃən lˈoʊ."),
        new("Vitalwerte","eat","Nutrition low","Nahrung niedrig","nuːtɹˈɪʃən lˈoʊ."),
        new("Vitalwerte","air","Atmosphere not breathable","Atmosphäre nicht atembar","ˈætməsfɪɹ nɑːt bɹˈiːðəbəl.",2,false)
    };
    public static readonly Dictionary<string,Cue> ById=All.ToDictionary(c=>c.Id);
}
public record Systems(bool Pilot=false,int Quantum=0,bool Ready=false,int Mode=0,int Master=0,
    bool? ShieldPower=null,double? Shield=null,bool? Engines=null,bool? Weapons=null,int Vtol=0,
    bool? Coupled=null,double? Reserve=null,double? Calibration=null,string? Target=null,double? Health=null,double? Hydrogen=null,double? Fuel=null,
    double? Vital=null,double? Oxygen=null,double? Drink=null,double? Eat=null,bool? Air=null,bool Landed=false,bool? Power=null,bool? Spooled=null);
internal sealed class OxygenSignal
{
    internal const double Critical=.100001;
    private double? suspectAt;
    public double? Level {get;private set;}
    public bool Confirmed {get;private set;}
    public void Reset(){Level=suspectAt=null;Confirmed=false;}
    public void Sample(Systems s,double now)
    {
        Confirmed=false;
        if(s.Oxygen is not (>=0 and <=1)){suspectAt=null;return;}
        double level=s.Oxygen.Value;
        // A sudden collapse in breathable air or an isolated zero needs a second sample.
        // Never delay an ongoing decline or a confirmed hostile atmosphere.
        if(level<=.250001 && (level==0||s.Air==true) &&
           (Level==null||Level>.5) && !(suspectAt is double t&&now>t&&now-t<=2))
        {suspectAt=now;return;}
        suspectAt=null;
        Confirmed=true;
        Level=level;
    }
}
public sealed class SystemRules
{
    private Systems? prior;
    private readonly OxygenSignal oxygen=new();
    private void CheckOxygen(Systems s,double now,Action<string> say)
    {
        var before=oxygen.Level;
        oxygen.Sample(s,now);
        if(!oxygen.Confirmed||oxygen.Level is not double level)return;
        if(level>.13)latched.Remove("o10");
        if(level>.28)latched.Remove("o25");
        if(level<=OxygenSignal.Critical)
        {
            latched.Add("o25");
            if(latched.Add("o10"))say("o10");
        }
        else if(level<=.250001 && before>.25 && latched.Add("o25"))say("o25");
    }
    private readonly BoostMonitor boostMonitor=new();
    private BoostStep[] steps=Array.Empty<BoostStep>();
    private bool calibrating,complete;
    private void Calibration(Systems? old,Systems s,Action<string> say)
    {
        if(!s.Pilot||s.Quantum==4||s.Power==false||s.Engines==false)
        {calibrating=complete=false;return;}
        if(s.Calibration is not (>=0 and <=1) || s.Quantum==0)return;
        bool active=s.Quantum==3 && s.Calibration>.0001;
        bool done=active&&s.Calibration>=.999;
        bool newTarget=!string.IsNullOrEmpty(old?.Target)&&!string.IsNullOrEmpty(s.Target)&&old.Target!=s.Target;
        if(old!=null && old.Pilot)
        {
            if((!active||newTarget||complete&&s.Calibration<.95)&&calibrating)say("calLost");
            if(active && !done && (!calibrating||newTarget))say("calStart");
            if(done && (!complete||newTarget))say("calDone");
        }
        calibrating=active;
        complete=done || (active&&!newTarget&&complete&&s.Calibration>=.95);
    }
    private readonly HashSet<string> latched=new();
    private readonly Dictionary<string,double> last=new();
    // Keep the last accepted level across brief gaps. A zero needs longer
    // confirmation because the instrument can clear before power cuts out.
    private sealed class Tank
    {
        public double? Level;
        private double? since;
        private int pending;
        public void Pause(){since=null;}
        public void Reset(){Level=null;Pause();}
        public void Sample(double? reading,double now)
        {
            if(reading is not (>=0 and <=1)){Pause();return;}
            static int Band(double? x)=>x switch {0=>3,<=.100001=>2,<=.250001=>1,_=>0};
            int next=Band(reading);
            if(Level!=null && next!=Band(Level))
            {
                if(since==null||pending!=next){since=now;pending=next;return;}
                if(now-since.Value<(next==3?2.5:.8))return;
            }
            Level=reading;Pause();
        }
    }
    private readonly Tank hydrogen=new(),quantumFuel=new();
    private double settle;
    private bool damaged;
    public bool FuelValid { get; private set; }
    public bool CombatValid { get; private set; }
    public bool HydrogenCritical=>FuelValid && hydrogen.Level is <=.100001;
    public bool Current(string id)=>BoostStep.IsBoost(id)?boostMonitor.Current(id,steps):id switch
    {
        "calStart"=>calibrating&&!complete,"calDone"=>complete,"calLost"=>!complete&&prior?.Quantum!=4,
        "ready"=>prior is {Quantum:3,Ready:true},"spool"=>prior is {Quantum:3,Ready:false},
        "jump"=>prior?.Quantum==4,"exit"=>prior?.Quantum!=4,
        "engineOn"=>prior?.Engines==true,"engineOff"=>prior?.Engines==false,
        "o10"=>oxygen.Confirmed && oxygen.Level<=OxygenSignal.Critical,
        "o25"=>oxygen.Confirmed && oxygen.Level is >OxygenSignal.Critical and <=.250001,
        "h10"=>HydrogenCritical,"h25"=>FuelValid&&hydrogen.Level is >.100001 and <=.250001,
        "q10"=>FuelValid&&quantumFuel.Level is <=.100001,"q25"=>FuelValid&&quantumFuel.Level is >.100001 and <=.250001,
        "shieldOn"=>CombatValid&&prior?.ShieldPower==true,"shieldOff"=>CombatValid&&prior?.ShieldPower==false,
        "weaponOn"=>CombatValid&&prior?.Weapons==true,"weaponOff"=>CombatValid&&prior?.Weapons==false,
        "shield50" or "shield25" or "shield0" or "restore"=>CombatValid,
        _=>true
    };
    public void Reset(){boostMonitor.Reset();calibrating=complete=false;prior=null;oxygen.Reset();latched.Clear();last.Clear();damaged=false;settle=0;hydrogen.Reset();quantumFuel.Reset();FuelValid=CombatValid=false;}
    public List<Announcement> Evaluate(Systems? s,Preferences p,double now,string selected="Standard")
    {
        var calls=new List<Announcement>();
        if(s==null||!p.Enabled){Reset();return calls;}
        var a=prior;
        // A missing optional field is not a transition to "off".
        if(a!=null && a.Pilot && s.Pilot && s.Quantum==0)s=s with {Quantum=a.Quantum,Ready=a.Ready,Calibration=a.Calibration,Target=a.Target};
        if(a!=null && s.Mode==0)s=s with {Mode=a.Mode};
        bool missingMaster=a?.Master>0 && s.Master==0;
        if(missingMaster)s=s with {Master=a!.Master};
        prior=s;
        bool switching=missingMaster || s.Spooled==false || s.Quantum==4 ||
            (a!=null && (a.Master!=s.Master || a.Quantum!=s.Quantum || a.Spooled!=s.Spooled ||
                         a.Engines!=s.Engines || a.Power!=s.Power || a.Landed!=s.Landed || a.Pilot!=s.Pilot));
        if(switching)settle=now+2;
        bool stable=s.Pilot && s.Power!=false && now>=settle && !switching;
        CombatValid=stable && !FlightValidity.Suppress(s.Master,s.Quantum);
        FuelValid=stable && !s.Landed && s.Engines!=false;
        var oldH=hydrogen.Level;var oldQ=quantumFuel.Level;
        if(FuelValid){hydrogen.Sample(s.Hydrogen,now);quantumFuel.Sample(s.Fuel,now);}
        else {hydrogen.Pause();quantumFuel.Pause();}
        steps=p.BoostSteps;
        if(!s.Pilot||s.Power==false||s.Engines==false||s.Quantum==4||s.Spooled==false||switching&&a?.Master!=s.Master)
            boostMonitor.Reset();
        else if(boostMonitor.Feed(s.Reserve,steps) is Announcement boostCall && a!=null &&
                p.Personalization.Allows(selected,boostCall,p))calls.Add(boostCall);
        Calibration(a,s,Say);
        CheckOxygen(s,now,Say);
        if(a==null)return calls;
        void Say(string key)
        {
            var c=Cue.ById[key];
            if(!p.Personalization.Allows(selected,c.Call(),p))return;
            if(key!="o10" && last.TryGetValue(key,out var t)&&now-t<(key is "jump" or "exit" ? 0.5 : 2))return;
            last[key]=now;calls.Add(c.Call());
        }
        void Toggle(bool? before,bool? after,string on,string off)
        {
            if(before.HasValue&&after.HasValue&&before!=after)Say(after.Value?on:off);
        }
        void Drop(double? old,double? current,params (double limit,string key)[] thresholds)
        {
            if(current is not (>=0 and <=1))return;
            bool fired=false;
            foreach(var (limit,key) in thresholds)
            {
                if(current>limit+.03)latched.Remove(key);
                if(old is >=0 and <=1 && old>limit+1e-6 && current<=limit+1e-6 && latched.Add(key) && !fired)
                {Say(key);fired=true;}
            }
        }

        Drop(a.Vital,s.Vital,(.25,"vital"));
        Drop(a.Drink,s.Drink,(.2,"drink"));Drop(a.Eat,s.Eat,(.2,"eat"));
        if(a.Air==true&&s.Air==false)Say("air");
        if(a.Mode>0 && s.Mode!=a.Mode)
        {
            var id=s.Mode switch{2=>"flight",3=>"combat",6=>"scan",7=>"mine",9=>"refuel",11=>"salvage",_=>""};
            if(id!="")Say(id);
        }
        if(!a.Pilot||!s.Pilot)return calls;
        if(a.Quantum!=0&&s.Quantum!=0)
        {
            if(a.Quantum==4&&s.Quantum!=4)Say("exit");
            else if(s.Quantum==4&&a.Quantum!=4)Say("jump");
            else if(s.Quantum==3&&s.Ready&&(!a.Ready||a.Quantum!=3))Say("ready");
            else if(s.Quantum==3&&a.Quantum!=3)Say("spool");
        }
        Toggle(a.Engines,s.Engines,"engineOn","engineOff");
        if(s.Quantum==4){damaged=false;return calls;}
        if(a.Master!=0&&s.Master!=a.Master&&s.Master is 1 or 2)Say(s.Master==1?"nav":"scm");
        if(!CombatValid)
        {
            damaged=false;
            if(s.Shield is >.53){latched.Remove("shield0");latched.Remove("shield25");latched.Remove("shield50");}
        }
        else
        {
        Toggle(a.ShieldPower,s.ShieldPower,"shieldOn","shieldOff");
        if(s.ShieldPower!=false && a.ShieldPower!=false)
        {
            Drop(a.Shield,s.Shield,(.001,"shield0"),(.25,"shield25"),(.5,"shield50"));
            if(s.Shield is <=.9 && s.Shield<a.Shield)damaged=true;
            if(damaged&&a.Shield is <.999&&s.Shield is >=.999){Say("restore");damaged=false;}
        }
        else damaged=false;
        Toggle(a.Weapons,s.Weapons,"weaponOn","weaponOff");
        }
        Toggle(a.Coupled,s.Coupled,"coupled","decoupled");
        if(a.Vtol>0&&a.Vtol!=s.Vtol&&s.Vtol is 1 or 3)Say(s.Vtol==3?"vtolOn":"vtolOff");

        Drop(a.Health,s.Health,(.25,"damage25"),(.5,"damage50"),(.75,"damage75"));
        Drop(oldH,hydrogen.Level,(.1,"h10"),(.25,"h25"));
        Drop(oldQ,quantumFuel.Level,(.1,"q10"),(.25,"q25"));
        return calls;
    }
}

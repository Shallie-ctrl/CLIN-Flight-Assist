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
        new("Näherung","proxHigh","Proximity critical","Kritische Annäherung","pɹɑːksˈɪmɪɾi kɹˈɪɾɪkəl!",4),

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
        new("Schiffssysteme","boost","Boost critical","Boost kritisch","bˈuːst kɹˈɪɾɪkəl.",2,false),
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
    bool? Coupled=null,bool? Boost=null,double? Health=null,double? Hydrogen=null,double? Fuel=null,
    double? Vital=null,double? Oxygen=null,double? Drink=null,double? Eat=null,bool? Air=null);
public sealed class SystemRules
{
    private Systems? prior;
    private readonly HashSet<string> latched=new();
    private readonly Dictionary<string,double> last=new();
    private bool damaged;
    public void Reset(){prior=null;latched.Clear();last.Clear();damaged=false;}
    public List<Announcement> Evaluate(Systems? s,Preferences p,double now,string selected="Standard")
    {
        var calls=new List<Announcement>();
        if(s==null||!p.Enabled){Reset();return calls;}
        var a=prior;
        // A missing optional field is not a transition to "off".
        if(a!=null && a.Pilot && s.Pilot && s.Quantum==0)s=s with {Quantum=a.Quantum,Ready=a.Ready};
        if(a!=null && s.Mode==0)s=s with {Mode=a.Mode};
        prior=s;
        if(a==null){damaged=s.Shield is <=.9;return calls;}
        void Say(string key)
        {
            var c=Cue.ById[key];
            if(!p.Personalization.Allows(selected,c.Call(),p))return;
            if(last.TryGetValue(key,out var t)&&now-t<(key is "jump" or "exit" ? 0.5 : 2))return;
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
        Drop(a.Oxygen,s.Oxygen,(.1,"o10"),(.25,"o25"));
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
        if(s.Quantum==4){damaged=false;return calls;}
        if(a.Master!=0&&s.Master!=a.Master&&s.Master is 1 or 2)Say(s.Master==1?"nav":"scm");
        if(FlightValidity.Suppress(s.Master,s.Quantum)||FlightValidity.Suppress(a.Master,a.Quantum))damaged=false;
        else
        {
        Toggle(a.ShieldPower,s.ShieldPower,"shieldOn","shieldOff");
        if(s.ShieldPower!=false && a.ShieldPower!=false)
        {
            Drop(a.Shield,s.Shield,(.001,"shield0"),(.25,"shield25"),(.5,"shield50"));
            if(s.Shield is <=.9)damaged=true;
            if(damaged&&a.Shield is <.999&&s.Shield is >=.999){Say("restore");damaged=false;}
        }
        }
        Toggle(a.Engines,s.Engines,"engineOn","engineOff");
        Toggle(a.Weapons,s.Weapons,"weaponOn","weaponOff");
        Toggle(a.Coupled,s.Coupled,"coupled","decoupled");
        if(a.Vtol>0&&a.Vtol!=s.Vtol&&s.Vtol is 1 or 3)Say(s.Vtol==3?"vtolOn":"vtolOff");
        if(a.Boost==false&&s.Boost==true)Say("boost");
        Drop(a.Health,s.Health,(.25,"damage25"),(.5,"damage50"),(.75,"damage75"));
        Drop(a.Hydrogen,s.Hydrogen,(.1,"h10"),(.25,"h25"));
        Drop(a.Fuel,s.Fuel,(.1,"q10"),(.25,"q25"));
        return calls;
    }
}

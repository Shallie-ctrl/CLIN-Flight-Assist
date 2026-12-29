using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace Clin.FlightAssist;

// All generated sounds are non-musical cockpit signals. Samples use mono PCM16 at 22,050 Hz.
public sealed record Signal(string Name,int Wave,int Hz,int End,int Ms,int Pause,int Count,byte[]? Clip=null)
{
    public static readonly string[] Waves={"Sinus","Dreieck","Rechteck weich","Impuls","Wechsel","Metall","Sirene","Abklingend"};
    public static readonly Signal[] Bank=Factory();
    static Signal[] Factory()
    {
        string[] groups={"Klassisch","Luftfahrt","Science-Fiction","Militär","Kritisch","Hinweis","Mechanik","Elektronik"};
        string[] labels={"Einfach|Doppelt|Dreifach|Tief|Kurz","Anflug|Achtung|Fahrwerk|Sinken|Höhe","Impuls|Scan|Orbit|Plasma|Andocken","Wechsel|Alarm|Ziel|Kontakt|Start","Sirene|Gefahr|Druck|Rakete|Feuer","Bestätigung|Ankunft|Freigabe|Eingang|Gespeichert","Relais|Schalter|Klack|Ventil|Riegel","Ping|Radar|Sender|Daten|Energie"};
        int[] wave={0,1,3,4,6,7,5,2};
        return Enumerable.Range(0,40).Select(i=>{
            int g=i/5,n=i%5,h=new[]{830,940,1100,390,1450}[n]+g*23;
            return new Signal(groups[g]+" · "+labels[g].Split('|')[n],wave[g],h,g==0?h:g==4?h+470:g==6?h/2:h+220-n*95,
                g==6?43+n*14:g==4?420:140+n*17-(n==4?120:0),65+12*n,g==0?(n<3?n+1:1):g==5?1:1+(n+g)%3);
        }).ToArray();
    }
    public bool Valid()=>!string.IsNullOrWhiteSpace(Name)&&Name.Length<=70&&!Name.Any(char.IsControl)&&Wave is >=0 and <8&&Hz is >=80 and <=3200&&End is >=80 and <=3200&&
        Ms is >=30 and <=1200&&Pause is >=0 and <=800&&Count is >=1 and <=6&&(Clip==null||Clip.Length is >=440 and <=132300&&Clip.Length%2==0&&Clip.Any(x=>x!=0));
    public byte[] Render(AlertRoute r)
    {
        if(!Valid()||!r.Valid())throw new InvalidDataException("Warnton prüfen");
        const int sr=22050;
        double pitch=Math.Pow(2,r.Pitch/12d),speed=r.Speed/100d;
        int n=(int)((Clip==null?Ms*22.05:Clip.Length/2)/speed);
        int pulses=Clip==null?Count:1;
        int step=n+(int)(Pause*22.05/speed);
        int total=n+(pulses-1)*step,cycle=total+(int)(22.05*r.Interval);
        if((long)cycle*(r.Repeat-1)+total>sr*15)throw new InvalidDataException("Tonfolge auf höchstens 15 Sekunden kürzen");
        var pcm=new byte[2*(cycle*(r.Repeat-1)+total)];
        for(int p=0;p<pulses;p++)
        {
            double phase=0;
            for(int j=0;j<n;j++)
            {
                double x=(double)j/n,v;
                if(Clip!=null)
                {
                    // Overlap two offset grains to vary pitch independently of the timeline.
                    double Read(double pos)=>BitConverter.ToInt16(Clip,2*Math.Clamp((int)pos,0,Clip.Length/2-1))/32768d;
                    int grain=Math.Min(512,Math.Max(16,n/5));int a=j%grain,b=(j+grain/2)%grain;
                    double w=.5-.5*Math.Cos(2*Math.PI*a/grain);
                    v=Read(j*speed+(a-grain/2)*(pitch-speed))*w+Read(j*speed+(b-grain/2)*(pitch-speed))*(1-w);
                }
                else
                {
                    double f=Wave switch{4=>(p+(int)(x*2))%2==0?Hz:End,6=>Hz+(End-Hz)*(.5-.5*Math.Cos(4*Math.PI*x)),_=>Hz+(End-Hz)*x};
                    phase+=2*Math.PI*f*pitch/sr;
                    double sin=Math.Sin(phase);
                    v=.44*(Wave switch{1=>Math.Asin(sin)*.64,2=>Math.Tanh(3*sin),3=>sin*(.55+.45*Math.Cos(38*x)),5=>(sin+.43*Math.Sin(phase*1.83))*.68*Math.Exp(-5*x),7=>sin*Math.Exp(-3*x),_=>sin});
                }
                short val=(short)(Math.Clamp(v,-1,1)*32767*(r.Volume/100d)*Math.Min(1,Math.Min(j,n-1-j)/75d));
                int pos=2*(p*step+j);pcm[pos]=(byte)val;pcm[pos+1]=(byte)(val>>8);
            }
        }
        for(int i=1;i<r.Repeat;i++)Buffer.BlockCopy(pcm,0,pcm,2*i*cycle,total*2);
        return pcm;
    }
    public static byte[] Combine(byte[] tone,byte[] speech,int rate,AlertRoute r)
    {
        int count=(int)((long)(tone.Length/2)*rate/22050),offset=count+r.Delay*rate/1000;
        var result=new byte[2*offset+speech.Length];
        for(int i=0;i<count;i++){
            int at=2*(int)((long)i*22050/rate);
            result[2*i]=tone[at];result[2*i+1]=tone[at+1];
        }
        speech.CopyTo(result,offset*2);return result;
    }
}
public sealed record AlertRoute(int Mode=2,int Tone=0,int Volume=70,int Pitch=0,int Speed=100,int Repeat=1,int Interval=200,int Delay=120,bool Loop=false,bool Duck=true)
{
    public bool Valid()=>Mode is >=0 and <=3&&Tone>=0&&Volume is >=0 and <=100&&Pitch is >=-12 and <=12&&Speed is >=50 and <=180&&
        Repeat is >=1 and <=6&&Interval is >=50 and <=2000&&Delay is >=0 and <=2000;
}
public sealed class AlertBook
{
    public int Version {get;set;}=1;
    public List<Signal> Own {get;set;}=new();
    public List<int> Stars {get;set;}=new();
    public Dictionary<string,AlertRoute> Routes {get;set;}=new();
    public Dictionary<string,int> Adaptive {get;set;}=new();
    public Signal Sound(int n)=>n<40?Signal.Bank[n]:Own[n-40];
    public static AlertBook Parse(string json)
    {
        if(json.Length>10000000)throw new InvalidDataException("Profil zu groß");
        var b=JsonSerializer.Deserialize<AlertBook>(json);
        if(b is not {Version:1,Own:not null,Stars:not null,Routes:not null,Adaptive:not null}||b.Own.Count>64||b.Own.Any(t=>t==null||!t.Valid())||
           b.Stars.Any(n=>n<0||n>=40+b.Own.Count)||b.Adaptive.Any(x=>!CopilotPhase.Phases.Contains(x.Key)||x.Value is <0 or >3)||
           b.Routes.Count>1500||b.Routes.Any(x=>x.Key.Length is 0 or >250||x.Value==null||!x.Value.Valid()||x.Value.Tone>=40+b.Own.Count))
            throw new InvalidDataException("Ungültiges Warntonprofil");
        foreach(var r in b.Routes.Values.Distinct())
        {
            var t=b.Sound(r.Tone);
            if(((t.Clip?.Length/44.1??(t.Ms*t.Count+t.Pause*(t.Count-1)))*100/r.Speed*r.Repeat+r.Interval*(r.Repeat-1))>15000)
                throw new InvalidDataException("Tonfolge auf 15 s kürzen");
        }
        return b;
    }
    public bool Allow(Announcement a,FlightSample? s)
    {
        int level=Adaptive.GetValueOrDefault(CopilotPhase.Phase(s));
        if(s?.Data==null||level==0||VoicePolicy.Rank(a)>=4||a.Priority>=3||a.Key.StartsWith("stage."))return true;
        if(level==2)return false;
        if(level==3)return VoicePolicy.Rank(a)>=2;
        return CopilotPhase.Phase(s) switch{
            "combat"=>a.Key.StartsWith("shield")||a.Key.StartsWith("damage")||BoostStep.IsBoost(a.Key),
            "landing"=>Personal.Landing.Any(x=>x.Key==a.Key)||a.Key.StartsWith("gear")||a.Key=="ops.HoverHeight"||a.Key=="ops.ATC"||HangarCalls.Is(a.Key),
            "quantum"=>a.Key is "jump" or "exit" or "ops.Reisedauer" or "ops.Restzeit" or "ops.Distanz" or "ops.Frist"||a.User!=null,
            "salvage" or "mining"=>!a.Key.StartsWith("ops.")||a.User!=null,
            _=>true};
    }
}
public static class CopilotPhase
{
    public static readonly string[] Phases={"flight","landing","combat","quantum","salvage","mining","eva","crew"};
    public static readonly string[] Labels={"Flug","Landung","Kampf","Quantum","Salvage","Mining","Zu Fuß / EVA","Crew"};
    public static string Phase(FlightSample? s)=>s?.Data is not {Pilot:true} d?"crew":d.Quantum==4?"quantum":d.Mode==11?"salvage":d.Mode==7?"mining":
        s.Gear is 2 or 3?"landing":d.Mode==3?"combat":"flight";
}
public static class SignalOrder
{
    public static Announcement? Due(IEnumerable<(Announcement Call,double At)> entries,double now)=>
        entries.Where(x=>x.At<=now).OrderByDescending(x=>VoicePolicy.Rank(x.Call))
            .ThenBy(x=>x.At).Select(x=>x.Call).FirstOrDefault();

    public static bool CurrentShield(string key,double? level)=>key switch
    {
        "shield0"=>level is >=0 and <=.001,
        "shield25"=>level is >.001 and <=.25,
        "shield50"=>level is >.25 and <=.5,
        _=>false
    };
}
public sealed class SignalStages
{
    public static readonly string[] Sensors={"Schild","Boost","Sauerstoff","Wasserstoff","Quantum-Fuel","Hülle"};
    public static readonly int[] Levels={50,30,15,5,0};
    readonly int[] active=Enumerable.Repeat(-1,6).ToArray();
    // Keep the re-arm threshold separate from the live condition for a repeating tone.
    readonly int[] latched=Enumerable.Repeat(-1,6).ToArray();
    readonly double[] validAt=Enumerable.Repeat(double.NegativeInfinity,6).ToArray();
    readonly OxygenSignal air=new();
    readonly double?[] emptySince=new double?[6];
    public void Reset(){Array.Fill(active,-1);Array.Fill(latched,-1);Array.Fill(validAt,double.NegativeInfinity);Array.Clear(emptySince);air.Reset();}
    public static string Key(int sensor,int level)=>"stage."+sensor+"."+level;
    public static Announcement Call(int sensor,int level)=>new(Key(sensor,level),
        new[]{"Shield","Boost","Oxygen","Hydrogen","Quantum fuel","Hull"}[sensor]+" "+level+" percent",Sensors[sensor]+" "+level+" Prozent",level<=5?3:2);
    public IEnumerable<Announcement> Feed(FlightSample? s,double now)
    {
        if(s?.Data is not {} d||s.Menu){Reset();yield break;}
        air.Sample(d,now);
        double?[] values={d.ShieldPower==true&&!FlightValidity.Suppress(d.Master,d.Quantum)?d.Shield:null,d.Reserve,air.Confirmed?air.Level:null,d.Hydrogen,d.Fuel,d.Health};
        for(int i=0;i<values.Length;i++)
        {
            if((i!=2&&!d.Pilot)||values[i] is not (>=0 and <=1)){
                active[i]=-1;emptySince[i]=null;
                if((i!=2&&!d.Pilot)||now-validAt[i]>=1.5)latched[i]=-1;
                continue;
            }
            double v=values[i]!.Value*100;
            if(i is 3 or 4&&v==0)
            {
                emptySince[i]??=now;
                if(now-emptySince[i]<2.5){active[i]=-1;continue;}
            }
            else emptySince[i]=null;
            int stage=Levels.LastOrDefault(x=>v<=x+.0001,-1),old=latched[i];
            validAt[i]=now;
            active[i]=stage;
            if(old>=0&&(stage==-1||stage>old)&&v<old+2)continue;
            latched[i]=stage;
            if(stage>=0&&(old<0||stage<old))yield return Call(i,stage);
        }
    }
    public bool Current(string key)=>active.Where((v,i)=>v>=0&&Key(i,v)==key).Any();
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Clin.FlightAssist;

public sealed record SpeechEdit(string Text="",string Ipa="",int Speed=0,int Pitch=0,int Pause=300,int Gain=100);
public sealed class VoiceStudio
{
    public static readonly string[] Profiles={"Original","Flight Computer","Starship","Radio","Custom","CLIN Ship Computer","CLIN AI Assistant"};
    public int Tempo(int global,int individual)=>individual!=0?individual:
        Profile==5?Math.Clamp((int)Math.Round(global*.95),75,135):global;
    public ToneMix Tone {get;set;}=new();
    public VoiceSelection? Selection {get;set;}
    public int Profile {get;set;}
    public int Strength {get;set;}=55;
    public int Pitch {get;set;}
    public int Echo {get;set;}=15;
    public int Filter {get;set;}=40;
    public bool AllowWindowsFallback {get;set;}
    public bool DictionaryEnabled {get;set;}=true;
    public string Dictionary {get;set;}="";
    public Dictionary<string,SpeechEdit> Edits {get;set;}=new();
    public static string Id(string key,bool de)=>(de?"de/":"en/")+key;
    public SpeechEdit Get(string key,bool de)=>Edits.GetValueOrDefault(Id(key,de))??new();
    public string Json()=>JsonSerializer.Serialize(this,new JsonSerializerOptions{WriteIndented=true});
    public static VoiceStudio Parse(string json)
    {
        if(json.Length>500000)throw new InvalidDataException();
        var v=JsonSerializer.Deserialize<VoiceStudio>(json)??throw new InvalidDataException();
        if(v.Tone?.Valid()!=true||v.Selection?.Valid()==false||v.Profile is <0 or >6||v.Strength is <0 or >100||v.Pitch is <-6 or >6||
           v.Echo is <0 or >100||v.Filter is <0 or >100||v.Dictionary==null||v.Dictionary.Length>4000||
           v.Edits==null||v.Edits.Count>500||v.Edits.Values.Any(e=>e==null||e.Text==null||e.Ipa==null||
           e.Text.Length>300||e.Ipa.Length>500||e.Speed!=0&&e.Speed is <75 or >135||e.Pause is <0 or >2000||
           e.Pitch is <-6 or >6||e.Gain is <0 or >100))throw new InvalidDataException("Stimmwerte prüfen");
        v.Rules();
        return v;
    }
    private Dictionary<string,string> Rules()
    {
        var entries=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        foreach(var line in Dictionary.Split('\n',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries))
        {
            var pair=line.Split('=',2,StringSplitOptions.TrimEntries);
            if(pair.Length!=2||pair.Any(s=>s.Length is 0 or >80)||!entries.TryAdd(pair[0],pair[1]))
                throw new InvalidDataException("Wörterbuch prüfen · je Zeile ein eindeutiger Begriff=Aussprache");
        }
        return entries;
    }
    public string Rewrite(string phrase)
    {
        if(!DictionaryEnabled||Dictionary.Length==0)return phrase;
        var entries=Rules();
        if(entries.Count==0)return phrase;
        var pattern=@"(?<![\p{L}\p{N}])(?:"+string.Join("|",entries.Keys.OrderByDescending(x=>x.Length).Select(Regex.Escape))+@")(?![\p{L}\p{N}])";
        var result=Regex.Replace(phrase,pattern,m=>entries[m.Value],RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
        return result.Length<=800?result:phrase;
    }
    public static string Duration(int seconds,bool de,bool ipa=false)
    {
        int n=Math.Clamp(seconds,0,86400);
        var parts=new List<string>();
        void Add(int count,string en,string german,string enIpa,string deIpa)
        {
            if(count==0&&!(n==0&&en=="second"))return;
            var number=ipa?(de?(count==1?"aɪnə":GermanSpeech.Number(count)):Pronunciation.Number(count)):count.ToString();
            var unit=ipa?(de?deIpa:enIpa):(de?german:en);
            parts.Add(number+" "+unit+(count==1?"":de?"n":ipa&&en!="minute"?"z":"s"));
        }
        Add(n/3600,"hour","Stunde","ˈaʊɚ","ʃtˈʊndə");
        Add(n/60%60,"minute","Minute","mˈɪnɪt","minˈuːtə");
        Add(n%60,"second","Sekunde","sˈɛkənd","zekˈʊndə");
        return string.Join(" ",parts);
    }
    public static string Template(string key,bool de,bool ipa=false)=>key switch
    {
        "ops.Reisedauer"=>ipa?(de?"fˌoːɐaʊszˈɪçtlɪçə ʁˈaɪzədaʊɐ":"ˈɛstɪmeɪtɪd tɹˈævəl tˈaɪm"):(de?"Voraussichtliche Reisedauer":"Estimated travel time"),
        "ops.Restzeit"=>ipa?(de?"nˈɔx":"tˈaɪm ɹɪmˈeɪnɪŋ"):(de?"Noch":"Time remaining"),
        _=>ipa?(de?"flˈuːktsaɪt":"flˈaɪt tˈaɪm"):(de?"Flugzeit":"Flight time")
    }+" {duration}.";
    public static string Fill(string template,int seconds,bool de,bool ipa=false)
    {
        var value=Duration(seconds,de,ipa);
        return template.Replace("{duration}",value).Replace("{0}",value);
    }
    public static Announcement TimeCall(string key,int seconds,string? text=null)
    {
        string Format(bool de)=>Fill(text??Template("ops."+key,de),seconds,de);
        return new("ops."+key,Format(false),Format(true),1,seconds);
    }
    public string Phrase(Announcement a,string original,bool de)
    {
        var edit=Get(a.Key,de);
        var text=edit.Text.Length==0?original:edit.Text.Replace("{m}",original.Split(' ')[0]).Replace("{text}",original);
        return Rewrite(a.Seconds is int n?Fill(text,n,de):text);
    }
    public string Sound(Announcement a,string phrase,bool de,string fallback)
    {
        var edit=Get(a.Key,de);
        if(edit.Ipa.Length>0)return "ipa:"+(a.Seconds is int t?Fill(edit.Ipa,t,de,true):edit.Ipa);
        if(a.Seconds is int n&&phrase==Fill(Template(a.Key,de),n,de))
            return "ipa:"+Fill(Template(a.Key,de,true),n,de,true);
        return BalanceSpeech.Sound(a,phrase,de)??fallback;
    }
    public void Process(byte[] pcm,int rate)
    {
        Tone.Apply(pcm,rate);
        if(Profile==0||Strength==0)return;
        var (filter,echo)=Profile switch{1=>(35,8),2=>(55,30),3=>(100,0),_=>(Filter,Echo)};
        // Different delay times and frequency bands for each preset. Raw Piper files stay untouched.
        int delay=rate*(Profile==1?23:Profile==2?88:47)/1000;
        double highCut=1-Math.Exp(-2*Math.PI*(Profile==3?2350:Profile==2?3300:4000)/rate);
        double lowCut=1-Math.Exp(-2*Math.PI*(Profile==3?460:Profile==1?290:160)/rate);
        var history=new double[Math.Max(delay,1)];
        double low=0,baseLine=0;
        for(int i=0;i<pcm.Length/2;i++)
        {
            double x=BitConverter.ToInt16(pcm,i*2);
            low+=highCut*(x-low);baseLine+=lowCut*(low-baseLine);
            double band=1.22*(low-baseLine);
            double tap=history[i%history.Length];
            double y=Profile switch
            {
                1=>band*1.08+.24*tap,
                2=>.68*low+.42*tap+.15*(low-baseLine),
                3=>11200*Math.Tanh(band/6600),
                5=>.55*x+.50*band+.045*tap,
                6=>.82*x+.21*low+.06*baseLine+.025*tap,
                _=>x+filter*.01*(band-x)+echo*.005*tap
            };
            history[i%history.Length]=x;
            short s=(short)Math.Clamp(x+(y-x)*Strength*.01,-32768,32767);
            pcm[i*2]=(byte)s;pcm[i*2+1]=(byte)(s>>8);
        }
    }
}

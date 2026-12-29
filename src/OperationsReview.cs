using System;
using System.Collections.Generic;
using System.Linq;

namespace Clin.FlightAssist;
public record ReviewPrefs(bool Record=true,bool Comment=false,bool Report=true,bool Money=false);
public record FlightPoint(double Time,string Model,double? Speed,double? Radar,double? Vertical,double? Shield,int Gear,string Event);
public record Approach(string Model,double Time,double? Sink,double? Horizontal,double? GearLead,double? Scatter,string Grade)
{
    public HangarGrade? Hangar {get;init;}
    public static string Value(double? v)=>v?.ToString("0.0")??"—";
    public string Summary()=>$"{Model}   ·   {Grade}   ·   Sinken {Value(Sink)} m/s   ·   Horizontal ≈ {Value(Horizontal)} m/s   ·   Fahrwerk seit {Value(GearLead)} s   ·   Streuung {Value(Scatter)} m/s"+(Hangar==null?"":"\n"+Hangar.Text);
    public Announcement? Comment()=>Grade=="Unvollständig"?null:new("ops.Landung",Grade=="Sanft"?"Smooth landing, Commander.":Grade=="Hart"?"Hard landing, Commander.":"Landing recorded, Commander.",
        Grade=="Sanft"?"Saubere Landung, Commander.":Grade=="Hart"?"Harte Landung, Commander.":"Landung erfasst, Commander.",0);
}
public record Debrief(DateTime At,double Flight,int Jumps,int Landings,int Warnings,string[] Models,decimal? Income,decimal? Expenses)
{
    public HangarGrade? LastHangar {get;init;}
    public string Summary(bool hide)=>$"{At:dd.MM. HH:mm}   ·   Flugzeit {TimeSpan.FromSeconds(Flight):g}\nSchiffe   {string.Join(", ",Models)}\nQuantum-Starts   {Jumps}     Landungen   {Landings}     Kritische Meldungen   {Warnings}"+
        (hide||Income==null?"":$"\nErfasst   +{Income:N0} / −{Expenses:N0} aUEC")+(LastHangar==null?"":"\n"+LastHangar.Text);
}
// Called under the receive lock. No raw messages, account IDs, locations or mission text.
public sealed class FlightReview
{
    readonly Queue<FlightPoint> points=new();
    readonly List<Approach> landings=new();
    readonly HashSet<string> ships=new();
    FlightSample? last;
    double prior=-100,stored=-100,flight;
    double? gear;
    int jumps,count,warnings;
    decimal? income,expenses;
    bool session;
    double lastMark=-100;
    public bool Mark(double now)
    {
        if(!double.IsFinite(now)||!session||last==null||now-prior is <0 or >=1.5||points.Count==0||now-lastMark<.4)return false;
        lastMark=now;
        // The marker is an event, never a new sensor sample. Do not shift the sampling clock.
        points.Enqueue(new(now,points.Last().Model,null,null,null,null,0,"Marke"));
        while(points.Count>12000)points.Dequeue();
        return true;
    }
    public static int Seek(FlightPoint[] frames,int index)
    {
        if(frames[index].Event!="Marke")return index;
        double target=frames[index].Time-5;
        while(index>0&&frames[index-1].Time>=target&&!frames[index].Event.Contains("Signalstart"))index--;
        return index;
    }
    public static int PlaybackIndex(FlightPoint[] frames,int from,double time)
    {
        if(frames.Length==0)return -1;
        int i=Math.Clamp(from,0,frames.Length-1);
        while(i+1<frames.Length&&frames[i+1].Time<=time)i++;
        return i;
    }
    public FlightPoint[] Points()=>points.ToArray();
    public bool AddHangar(HangarGrade grade,double time,string model)
    {
        if(!session||landings.Count==0||last is not {Landed:true}||last.ShipClass!=model||
           time-landings[^1].Time is <0 or >.55||landings[^1].Hangar!=null)return false;
        landings[^1]=landings[^1] with{Hangar=grade};return true;
    }
    public Approach[] Landings()=>landings.ToArray();
    public bool Active=>session;
    public Debrief Snapshot()=>new(DateTime.Now,flight,jumps,count,warnings,ships.Order().ToArray(),income,expenses){LastHangar=landings.LastOrDefault(x=>x.Hangar!=null)?.Hangar};
    public void Transfer(decimal delta)
    {
        // CaptureFinance runs before Feed, including immediately after manual session close.
        if(!session){Reset();session=true;}
        income=(income??0)+Math.Max(0,delta);expenses=(expenses??0)+Math.Max(0,-delta);
    }
    public void ForgetMoney()=>income=expenses=null;
    public void Gap(){last=null;gear=null;prior=-100;}
    public void Reset(){Gap();stored=lastMark=-100;session=false;points.Clear();landings.Clear();ships.Clear();flight=0;jumps=count=warnings=0;ForgetMoney();}
    public Debrief? End()
    {
        if(!session)return null;
        Gap();session=false;return Snapshot();
    }
    public void Trim(double now){while(points.Count>0&&now-points.Peek().Time>600)points.Dequeue();}
    public Approach? Feed(FlightSample s,double time,IEnumerable<Announcement> calls)
    {
        Trim(time);
        if(s.Data==null||s.Menu){Gap();return null;}
        if(!s.Data.Pilot||(!s.Active&&s.Data.Quantum!=4)){Gap();return null;}
        if(!session){Reset();session=true;}
        var model=BoardingModel.Resolve(s.Ship,"",s.ShipClass);
        if(string.IsNullOrEmpty(model))model=string.IsNullOrEmpty(s.ShipClass)?"Schiff":s.ShipClass;
        ships.Add(model);
        double dt=time-prior;
        if(dt>=1.5||dt<0||last?.ShipClass!=s.ShipClass)Gap();
        var events=calls.Where(a=>!VoicePolicy.Private(a)).ToArray();
        warnings+=events.Count(a=>VoicePolicy.Rank(a)>=4);
        var labels=events.Select(a=>a.Key).ToList();
        bool touchdown=false;
        if(last!=null)
        {
            if(!last.Landed)flight+=dt;
            if(last.Data?.Quantum!=4&&s.Data.Quantum==4){jumps++;labels.Add("Quantum");}
            if(last.Landed&&!s.Landed)labels.Add("Start");
            if(!last.Landed&&!s.Landed&&s.Gear==3&&last.Gear is 1 or 2 or 4){gear=time;labels.Add("Fahrwerk unten");}
            if(last.Landed||s.Gear!=3)gear=null;
            touchdown=last.Active&&s.Active&&!last.Landed&&s.Landed;
        }
        Approach? approach=null;
        if(touchdown&&last!=null)
        {
            count++;labels.Add("Landung");
            var v=last.Vertical;
            double? sink=double.IsFinite(v)&&v<=0&&dt>0&&dt<=.55?Math.Abs(v):null;
            double? horizontal=sink!=null&&double.IsFinite(last.Speed)&&last.Speed>=Math.Abs(v)?Math.Sqrt((last.Speed-Math.Abs(v))*(last.Speed+Math.Abs(v))):null;
            if(horizontal.HasValue&&!double.IsFinite(horizontal.Value))horizontal=null;
            var recent=points.Reverse().TakeWhile(p=>p.Model==model&&time-p.Time<=5&&!p.Event.Contains("Landung")&&!p.Event.Contains("Signalstart")&&!p.Event.Contains("Start"))
                .Where(p=>p.Event!="Marke"&&p.Vertical.HasValue).Select(p=>p.Vertical!.Value).Take(50).ToArray();
            double? spread=recent.Length<5?null:Math.Sqrt(recent.Average(x=>Math.Pow(x-recent.Average(),2)));
            string grade=sink==null||horizontal==null?"Unvollständig":sink<=2&&horizontal<=5?"Sanft":sink>=6?"Hart":"Normal";
            approach=new(model,time,sink,horizontal,gear.HasValue?time-gear:null,spread,grade);
            landings.Add(approach);if(landings.Count>100)landings.RemoveAt(0);
            gear=null;
        }
        if(last==null)labels.Add("Signalstart");
        if(time-stored>=.1||labels.Count>0)
        {
            points.Enqueue(new(time,model,s.Active&&double.IsFinite(s.Speed)?s.Speed:null,s.Active&&FlightValidity.Radar(s.Radar,s.Data.Quantum)?s.Radar:null,
                s.Active&&double.IsFinite(s.Vertical)?s.Vertical:null,s.Data.Shield is >=0 and <=1?s.Data.Shield*100:null,s.Gear,string.Join(" · ",labels)));
            stored=time;while(points.Count>12000)points.Dequeue();
        }
        last=s;prior=time;return approach;
    }
}

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace Clin.FlightAssist;

// All speeds in m/s. These are pilot preferences, not ratings supplied by the game.
public sealed record HangarOptions(bool Enabled=false,bool Automatic=true,bool Overlay=true,bool Devices=false,
    bool Announce=true,bool Night=false,bool Funnel=false,bool Plan=true,int Opacity=78,int Palette=0,
    int Fov=90,int Profile=1,Dictionary<string,int>? Models=null,string Mark="",string Cancel="",string Range="",
    bool Estimate=false,bool AutoTrack=false,int AutoOffset=150,bool LandingWatch=false)
{
    // A property initializer also applies to profiles saved before 0.5.45.
    public int GuideWidth {get;init;}=35;
    public static readonly string[] Names={"Leicht","Mittel","Schwer","Sehr schwer"};
    public int Select(string key)=>Models?.GetValueOrDefault(key,Profile)??Profile;
    public static HangarOptions Parse(string raw)
    {
        if(raw.Length>64000)throw new InvalidDataException("Profil zu groß.");
        var h=JsonSerializer.Deserialize<HangarOptions>(raw);
        if(h is not {GuideWidth:>=20 and <=100,Opacity:>=20 and <=100,Palette:>=0 and <=3,Fov:>=45 and <=150,Profile:>=0 and <=3,
            AutoOffset:>=0 and <=400,Mark.Length:<=40,Cancel.Length:<=40,Range.Length:<=40}||h.Models?.Count>300||
            h.Models?.Any(x=>string.IsNullOrWhiteSpace(x.Key)||x.Key.Length>180||x.Value is <0 or >3)==true)
            throw new InvalidDataException("Hangarprofil ungültig.");
        var keys=new[]{h.Mark,h.Cancel,h.Range}.Where(x=>x!="").ToArray();
        if(keys.Any(x=>x.Contains('/'))||keys.Distinct(StringComparer.OrdinalIgnoreCase).Count()!=keys.Length)
            throw new InvalidDataException("Je Aktion eine eigene Taste ohne Zusatzfunktion verwenden.");
        return h;
    }
}
public readonly record struct Aim(double Yaw,double Pitch,double? Range)
{
    public bool Valid=>Yaw is >=-180 and <=180&&Pitch is >=-90 and <=90&&(Range==null||Range is >=1 and <=100000);
    // Rectilinear projection. Only a centred, level, uncropped cockpit image with matching FOV is meaningful.
    public static Aim FromImage(double x,double y,double aspect,int fov,double? range)
    {
        if(!(x is >=0 and <=1&&y is >=0 and <=1&&aspect is >0 and <=10&&fov is >=45 and <=150))
            throw new ArgumentOutOfRangeException();
        double t=Math.Tan(fov*Math.PI/360),right=(2*x-1)*t,down=(2*y-1)*t/aspect;
        return new(Math.Atan(right)*180/Math.PI,Math.Atan2(down,Math.Sqrt(1+right*right))*180/Math.PI,range);
    }
}
public sealed record HangarView(string Mode,string Cue,string SpeedHint,string Color,double Limit,double Stop,
    double? Yaw,double? Pitch,double? Meters,double? Right,double? Forward,double? Down,
    double Alpha,bool Funnel,bool Plan,bool Night,int Fov,int Level,bool Practice)
{
    public int GuideWidth {get;init;}=35;
    public string? LandingHint {get;init;}
    public static string Dist(double? n)=>n==null?"—":n>=1000?$"{n/1000:0.00} km":$"{n:0} m";
    public string Summary=>Mode+"   ·   "+Cue+"   ·   "+SpeedHint+"   ·   Richtwert "+Limit.ToString("0.#")+" m/s";
}
public sealed record HangarGrade(int Seconds,int Percent,int Brakes,string Profile)
{
    public string Text=>"Hangar · "+Profile+" · "+Seconds+" s · "+Percent+" % im Tempobereich · "+Brakes+" rote Phasen";
}
public static class HangarCalls
{
    const string Prefix="ops.Hangar.";
    public static bool Is(string key)=>key.StartsWith(Prefix,StringComparison.Ordinal);
    public static readonly Announcement[] All={
        new(Prefix+"start","Approach assist active.","Anflugassistent aktiviert.",1),
        new(Prefix+"slow","Approach speed high.","Anfluggeschwindigkeit zu hoch.",2),
        new(Prefix+"brake","Brake now.","Jetzt abbremsen.",3),
        new(Prefix+"left","Reference left.","Peilung links.",1),
        new(Prefix+"right","Reference right.","Peilung rechts.",1),
        new(Prefix+"near","About fifty meters to the mark.","Noch etwa fünfzig Meter bis zur Marke.",1),
        new(Prefix+"gear","About fifty meters to the mark. Check gear.","Noch etwa fünfzig Meter bis zur Marke. Fahrwerk prüfen.",2),
        new(Prefix+"landed","Approach complete. Welcome, Commander.","Anflug beendet. Willkommen, Commander.",1)
    };
    public static Announcement Start(string name)
    {
        if(string.IsNullOrWhiteSpace(name))return All[0];
        return All[0] with{German=$"Commander {name}, Anflugassistent aktiviert.",English=$"Commander {name}, approach assist active."};
    }
    public static Announcement Turn(double degrees)
    {
        int n=(int)Math.Round(Math.Abs(degrees));
        return All[degrees<0?3:4] with{German=$"Peilung etwa {n} Grad "+(degrees<0?"links.":"rechts."),
            English=$"Bearing approximately {n} degrees "+(degrees<0?"left.":"right.")};
    }
}
public sealed class HangarAssist
{
    const double Rad=Math.PI/180;
    static readonly double[] Decel={12,8,5,3},Cruise={150,120,90,65},Final={30,24,18,12};
    static readonly string[] Colors={"#46E4E0","#77BAFF","#CE9AFF","#F3F4FF","#5CF599","#FFD65F","#FF943D","#FF515C"};
    static readonly string[] Hints={"Im Bereich","Landetempo","Tempo reduzieren","Zu schnell","Jetzt abbremsen"};
    public static double Wrap(double angle)=>angle-360*Math.Floor((angle+180)/360);
    public static bool Usable(FlightSample? s)=>s is {Active:true,Menu:false,Data.Pilot:true,Speed:>=0 and <10000,Vertical:>=-10000 and <=10000}
        &&s.Data.Quantum!=4;
    public static bool CanStart(FlightSample? s)=>Usable(s)&&!s!.Landed;
    public static bool CurrentGrant(DateTimeOffset stamp,DateTimeOffset now)=>(now-stamp).TotalSeconds is >=-2 and <15;
    public string? Model {get;private set;}
    public bool Active=>Model!=null;
    public bool FromAtc {get;private set;}
    public HangarView? View {get;private set;}
    public HangarGrade? Grade {get;private set;}
    public readonly List<Announcement> Calls=new();
    double previous,start,marked,yaw,pitch,course,east,north,down,total,normal,warningAt,turnAt,original;
    bool located,rangeKnown,near,wasRed,started;
    int warning,brakes,profile;
    double? lastRange;
    public void Stop()
    {
        Model=null;FromAtc=false;View=null;located=false;rangeKnown=false;Calls.Clear();Grade=null;
        previous=start=marked=total=normal=brakes=warning=0;lastRange=null;
        near=wasRed=started=false;warningAt=turnAt=-100;
    }
    public bool Begin(FlightSample? sample,HangarOptions o,double now,bool atc)
    {
        if(!double.IsFinite(now)||!o.Enabled||!CanStart(sample)||atc&&!o.Automatic)return false;
        Stop();Model=sample!.ShipClass;FromAtc=atc;start=previous=now;profile=o.Select(Model);
        return true;
    }
    public void Forget(){located=rangeKnown=false;lastRange=null;near=false;}
    public bool SetMark(Aim aim,double heading,double now)
    {
        if(!Active||!double.IsFinite(now)||!aim.Valid||!(heading is >=0 and <=360))return false;
        marked=now;located=true;course=heading+aim.Yaw;pitch=aim.Pitch;
        original=aim.Range??0;rangeKnown=aim.Range.HasValue;
        north=original*Math.Cos(pitch*Rad)*Math.Cos(course*Rad);
        east=original*Math.Cos(pitch*Rad)*Math.Sin(course*Rad);
        down=original*Math.Sin(pitch*Rad);
        near=false;lastRange=aim.Range;return true;
    }
    // A manually sighted bearing, never an ATC coordinate. Integrate only under the explicit forward-flight assumption.
    void UpdateMark(FlightSample s,double heading,double dt,double now,bool estimate)
    {
        if(!located)return;
        if(!(heading is >=0 and <=360)||now-marked>45||dt>.55){Forget();return;}
        yaw=Wrap(course-heading);
        if(!rangeKnown)return;
        if(!estimate)
        {
            // A stationary sighting does not survive translation.
            if(s.Speed>1||now-marked>5){rangeKnown=false;lastRange=null;}
            return;
        }
        if(s.Data?.Coupled!=true||Math.Abs(s.Vertical)>s.Speed+1||Math.Abs(yaw)>65&&s.Speed>5)
        {Forget();return;}
        double travel=Math.Sqrt(Math.Max(0,s.Speed*s.Speed-s.Vertical*s.Vertical))*Math.Min(dt,Math.Max(0,now-marked));
        double oldRange=Math.Sqrt(east*east+north*north+down*down);
        north-=travel*Math.Cos(heading*Rad);east-=travel*Math.Sin(heading*Rad);
        down+=s.Vertical*Math.Min(dt,Math.Max(0,now-marked));
        double flat=Math.Sqrt(east*east+north*north);
        double range=Math.Sqrt(flat*flat+down*down);
        if(range<2||range>original*1.12+5||travel>=oldRange||Math.Abs(Wrap(Math.Atan2(east,north)/Rad-heading))>90&&flat>2)
        {Forget();return;}
        course=flat<1?heading:Math.Atan2(east,north)/Rad;yaw=Wrap(course-heading);pitch=Math.Atan2(down,flat)/Rad;
    }
    public static HangarView Build(HangarOptions o,int index,double speed,int gear,Aim? point,bool practice=false,bool optical=false)
    {
        if(optical)point=point is {Valid:true} v?v with{Range=null}:null;
        double? distance=point?.Range;
        double accel=Decel[index],cap=gear is 2 or 3?Final[index]:Cruise[index];
        // Include one second of pilot reaction and a buffer. No prediction of collision or actual available thrust.
        double limit=distance is double d?Math.Min(cap,Math.Max(2,Math.Sqrt(accel*accel+2*accel*Math.Max(0,d-8))-accel)):cap;
        double stop=speed+speed*speed/(2*accel);
        int level=speed>limit*1.5?4:speed>limit*1.2?3:speed>limit?2:gear==3&&speed<=5?1:0;
        double? flat=distance*Math.Cos((point?.Pitch??0)*Rad);
        string mode=practice?"ÜBUNG":optical?"HUD · OPTISCH":point==null?"OHNE ZIEL":distance==null?"PEILUNG":"SCHÄTZUNG";
        string cue=point==null?(optical?"Suche Hangarschrift":"Hangar anvisieren"):
            Math.Abs(point.Value.Yaw)<2?(optical?"Horizontal mittig":"Kurs gehalten"):
            $"{Math.Abs(point.Value.Yaw):0}° "+(point.Value.Yaw<0?"links":"rechts");
        if(point!=null&&(optical||distance!=null)&&Math.Abs(point.Value.Pitch)>=2)cue+=$" · {Math.Abs(point.Value.Pitch):0}° "+(point.Value.Pitch<0?"auf":"ab");
        return new(mode,cue,Hints[level],Colors[level==0?o.Palette:level+3],Math.Round(limit,1),Math.Round(stop,1),
            point?.Yaw,distance==null&&!optical?null:point?.Pitch,distance,flat*Math.Sin((point?.Yaw??0)*Rad),
            flat*Math.Cos((point?.Yaw??0)*Rad),distance*Math.Sin((point?.Pitch??0)*Rad),
            o.Opacity/100d*(o.Night?.52:1),o.Funnel,o.Plan,o.Night,o.Fov,level,practice){GuideWidth=o.GuideWidth};
    }
    public void Tick(FlightSample? sample,HangarOptions o,double heading,double now,string name="",bool optical=false,Aim? imagePoint=null)
    {
        Calls.Clear();Grade=null;
        if(!Active)return;
        double dt=now-previous;
        if(!double.IsFinite(now)||!o.Enabled||!Usable(sample)||sample!.ShipClass!=Model||dt<0||dt>=1.5||now-start>900)
        {Stop();return;}
        var s=sample;previous=now;
        if(s.Landed)
        {
            var grade=total>=2?new HangarGrade((int)Math.Round(total),(int)Math.Round(normal*100/total),brakes,HangarOptions.Names[profile]):null;
            Stop();Grade=grade;if(o.Announce)Calls.Add(HangarCalls.All[7]);return;
        }
        // Camera-relative fixes are never extrapolated through heading, speed or a previous manual range.
        if(optical)Forget();
        else UpdateMark(s,heading,dt,now,o.Estimate);
        double? range=rangeKnown?Math.Round(Math.Sqrt(north*north+east*east+down*down),3):null;
        var view=Build(o,profile,s.Speed,s.Gear,optical?imagePoint:located?new Aim(yaw,pitch,range):null,optical:optical);
        View=view;
        if(dt<=.55){total+=dt;if(view.Level<2)normal+=dt;}
        if(view.Level==4&&!wasRed)brakes++;
        wasRed=view.Level==4;
        if(o.Announce)
        {
            if(!started)Calls.Add(HangarCalls.Start(name));
            int danger=view.Level==4?2:view.Level>=2?1:0;
            if(warning==2&&danger==1)warning=1;
            if(danger>warning&&(danger==2?now-warningAt>=2||warning==1:now-warningAt>=8))
            {Calls.Add(HangarCalls.All[danger]);warningAt=now;warning=danger;}
            if(s.Speed<view.Limit*.9)warning=0;
            if(!near&&range is >=35 and <=50&&lastRange>50)
            {near=true;Calls.Add(HangarCalls.All[s.Gear==1?6:5]);}
            else if(view.Yaw is double bearing&&Math.Abs(bearing)>=6&&now-turnAt>=10&&view.Level<3)
            {Calls.Add(HangarCalls.Turn(bearing));turnAt=now;}
        }
        lastRange=range;started=true;
    }
    public bool Current(Announcement a,FlightSample? s)
    {
        if(!Usable(s))return false;
        if(a.Key==HangarCalls.All[7].Key)return s!.Landed&&!Active;
        if(!Active||s!.Landed||s.ShipClass!=Model||View==null)return false;
        return a.Key switch{
            "ops.Hangar.start"=>true,
            "ops.Hangar.brake"=>View.Level==4,
            "ops.Hangar.slow"=>View.Level is 2 or 3,
            "ops.Hangar.gear"=>View.Meters is >=35 and <=50&&s.Gear==1,
            "ops.Hangar.near"=>View.Meters is >=35 and <=50,
            _=>View.Yaw is double angle&&Math.Abs(angle)>=4&&HangarCalls.Turn(angle)==a
        };
    }
}

// Standalone local exercise. No SDK, recorder, sound queue or network input.
public sealed class HangarDrill
{
    public double Forward=780,Right=130,Down=80,Speed=45,Sink=3,Heading;
    public bool Gear,Finished;
    public string Result="";
    public Aim Target=>new(HangarAssist.Wrap(Math.Atan2(Right,Forward)*180/Math.PI-Heading),
        Math.Atan2(Down,Math.Sqrt(Forward*Forward+Right*Right))*180/Math.PI,
        Math.Sqrt(Right*Right+Forward*Forward+Down*Down));
    public void Step(double dt)
    {
        if(Finished||dt is <=0 or >.55||!double.IsFinite(dt))return;
        Forward-=dt*Speed*Math.Cos(Heading*Math.PI/180);
        Right-=dt*Speed*Math.Sin(Heading*Math.PI/180);
        Down-=dt*Sink;
        if(Down<=0||Forward< -150)
        {
            Finished=true;
            Result=Down>0?"Ziel passiert":Math.Sqrt(Forward*Forward+Right*Right)>14?"Außerhalb der Fläche":
                !Gear?"Fahrwerk vergessen":Speed>5||Sink>2?"Zu schnell aufgesetzt":"Sanfte Landung";
        }
    }
}

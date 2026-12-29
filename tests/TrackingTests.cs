using Clin.FlightAssist;
using Sc.Game.Telemetry.V1;
using System.Text.Json;

internal static class TrackingTests
{
    // Exercise the real JavaScript message contract, using a synthetic seated pilot.
    internal static void CheckMessages()
    {
        var stream=new HangarTracking();
        var h=new HangarAssist();
        var prefs=new HangarOptions(Enabled:true);
        var pilot=new FlightSample("Asgard","ANVL_Asgard",true,false,true,300,-2,10,1,0,0,
            Data:new Systems(Pilot:true,Coupled:true));
        long first=0;
        while(Console.ReadLine() is {} line)
        {
            using var doc=JsonDocument.Parse(line);
            long utc=doc.RootElement.GetProperty("utc").GetInt64();
            if(first==0)first=utc;
            double now=(utc-first)/1000d;
            if(!stream.Read(line,utc,now))throw new InvalidDataException("Invalid tracking message");
            var point=stream.Current(now,16.0/9,90,true);
            if(!stream.Sharing)h.Stop();
            if(!h.Active&&point.HasValue)h.Begin(pilot,prefs,now,false);
            if(h.Active)h.Tick(pilot,prefs,double.NaN,now,optical:true,imagePoint:point);
            Console.WriteLine(JsonSerializer.Serialize(h.View));
        }
    }

    internal static void Run(Action<bool,string> check)
    {
        void Test(bool ok,string name)=>check(ok,"Tracking · "+name);
        const double ratio=16.0/9;
        var stream=new HangarTracking();
        long seq=0;
        bool Send(string kind="lock",double x=.75,double y=.25,double aspect=ratio,long stamp=5000,double now=10)=>
            stream.Read(JsonSerializer.Serialize(new{kind,seq=++seq,x,y,aspect,utc=stamp}),5000,now);
        Aim? Point(double now=10,bool front=true,double aspect=ratio,int fov=90)=>stream.Current(now,aspect,fov,front);
        Test(!Send()&&Point()==null&&!stream.Sharing,"requires explicit window start");
        Test(Send("start")&&stream.Sharing&&Point()==null,"start carries no fix");
        Test(!Send("preview")&&!Send("file"),"preview cannot supply a position");
        Test(!Send(stamp:4599)&&!Send(stamp:5100),"delayed and future timestamps");
        Test(!Send(x:1.2)&&!Send(y:-.1)&&!Send(aspect:0)&&!Send(aspect:6.1),"out of bounds data");
        Test(!stream.Read("{",5000,10)&&!stream.Read(new string('x',500),5000,10)&&
            !stream.Read("[{}]",5000,10)&&!stream.Read("{\"seq\":\"01\",\"kind\":\"lock\"}",5000,10),"malformed input");
        Test(Send()&&Point() is {Pitch:<0,Yaw:>0,Range:null},"positive right and negative up");
        var aim=Point()!.Value;
        const double rad=Math.PI/180;
        Test(Math.Abs(Math.Tan(aim.Yaw*rad)-.5)<1e-8&&
            Math.Abs(Math.Tan(aim.Pitch*rad)*ratio/Math.Cos(aim.Yaw*rad)+.5)<1e-8,"reprojects to the HUD");
        Test(Point(10.39)!=null&&Point(10.401)==null,"watchdog");
        Test(Send(stamp:4800)&&Point(10.15)!=null&&Point(10.201)==null,"IPC delay consumes freshness");
        Test(Send()&&Point(front:false)==null&&Point()==null,"focus loss clears old fix");
        Test(Send()&&Point(aspect:1)==null&&Point()==null,"wrong aspect");
        Test(Send()&&Point(aspect:ratio*.97)!=null&&Point(fov:160)==null,"window tolerance and FOV");
        Test(Send()&&Send("search")&&Point()==null,"search clears instantly");
        Test(Send()&&!stream.Read("{\"kind\":\"lock\",\"seq\":2,\"utc\":5000}",5000,10)&&Point()==null,"reordered frame");
        Test(Send()&&Send("stop",stamp:0)&&!stream.Sharing&&Point()==null&&!Send(),"stop always wins");
        Test(Send("start")&&Send()&&Point()!=null,"explicit restart");
        stream.End();
        Test(!stream.Sharing&&Point()==null,"close");
        var prefs=new HangarOptions(Enabled:true,Estimate:true,Devices:true,Automatic:false);
        var frame=new FlightSample("Asgard","ANVL_Asgard",true,false,true,300,-2,10,1,0,0,
            Data:new Systems(Pilot:true,Coupled:true));
        var h=new HangarAssist();
        Test(!h.Begin(frame,prefs,0,true)&&h.Begin(frame,prefs,0,false),"optical start independent of ATC toggle");
        Test(h.SetMark(new(-22,5,52),10,0),"previous manual bearing");
        h.Tick(frame,prefs,double.NaN,.1,optical:true,imagePoint:aim with{Range=48});
        var fix=h.View!;
        Test(fix is {Mode:"HUD · OPTISCH",Meters:null,Right:null,Forward:null,Down:null,Pitch:<0,Yaw:>0}
            &&fix.Cue.Contains("auf")&&fix.Limit==120,"no artificial distance or speed cap");
        Test(h.Calls.All(c=>!c.Key.EndsWith("gear")&&!c.Key.EndsWith("near")),"no invented proximity");
        var turn=h.Calls.Single(c=>c.Key.EndsWith("right"));
        Test(h.Current(turn,frame),"voice for current direction");
        h.Tick(frame,prefs,89,.2,optical:true);
        Test(h.View is {Yaw:null,Pitch:null,Meters:null}&&!h.Current(turn,frame),"no extrapolation or queued bearing");
        h.Tick(frame,prefs,89,.3,optical:true,imagePoint:new(-14,7,null));
        Test(h.View is {Yaw:-14,Pitch:7}&&!h.Calls.Any(c=>c.Key.EndsWith("left")),"smooth voice cooldown on reacquisition");
        h.Tick(frame,prefs,89,.4);
        Test(h.View is {Mode:"OHNE ZIEL",Meters:null,Yaw:null},"no resurrected manual bearing");
        Test(h.SetMark(new(0,0,200),90,.4),"manual operation remains");
        h.Tick(frame,prefs,90,.5);
        Test(h.View!.Meters>190,"manual distance restored");
        h.Tick(frame with{Landed=true},prefs,90,.6,optical:true,imagePoint:aim);
        Test(!h.Active&&h.View==null,"touchdown");
        Test(HangarAssist.Build(prefs,1,20,1,new(double.NaN,0,null),optical:true).Yaw==null,"reject invalid fix");
        var sdk=new TelemetryStreamResponse{
            Header=new(){Sequence=1},Game=new(){State=GameState.InGame},
            Actor=new(){State=new(){Locomotion=ActorLocomotionState.Seated,CrewRole=ActorCrewRole.Pilot,PlayerName="NO_EXPORT"}},
            Vehicle=new(){State=new(){Type=VehicleType.Spaceship,Flight=new(){Instruments=new(){Heading=80}}}}};
        var feed=new DisplayFeed();feed.Put(frame,sdk);feed.Update(null,null,null,guide:fix);
        var data=feed.Read(false);
        var remote=JsonSerializer.Deserialize<JsonElement>(data).GetProperty("hangar");
        Test(remote.GetProperty("Mode").GetString()=="HUD · OPTISCH"&&remote.GetProperty("Pitch").GetDouble()<0&&
            !data.Contains("NO_EXPORT")&&!data.Contains("data:image")&&!data.Contains("aspect"),"device only receives guide");
        feed.Update(null,null,null,guide:null);
        Test(JsonSerializer.Deserialize<JsonElement>(feed.Read(false)).GetProperty("hangar").ValueKind==JsonValueKind.Null,"clear remote guide");
        foreach(string term in new[]{"Hangar Assist Fensterfreigabe","Zielverfolgung","Hangar Assist Zielversatz",
            "Hangar Assist Video","Hangar Assist WebView2","Displays optische Zielverfolgung","Hangar Assist Bild stockt"})
            Test(HelpCatalog.Search(term).Any(),"help "+term);
    }
}

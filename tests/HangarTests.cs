using Clin.FlightAssist;
using Sc.Game.Telemetry.V1;
using System.Text.Json;

internal static class HangarTests
{
    internal static void Run(Action<bool,string> check)
    {
        void Test(bool ok,string name)=>check(ok,"Hangar · "+name);
        var prefs=new HangarOptions(Enabled:true,Estimate:true);
        check(HangarOptions.Parse("{}").GuideWidth==35,"thin approach default for previous profiles");
        foreach(int width in new[]{20,35,100}){
            var thin=HangarOptions.Parse(JsonSerializer.Serialize(prefs with{GuideWidth=width}));
            var projected=HangarAssist.Build(thin,1,25,1,new Aim(4,3,200));
            check(projected.GuideWidth==width&&projected.Yaw==4&&projected.Meters==200,"approach width independent of projection "+width);
        }
        var frame=new FlightSample("Asgard","ANVL_Asgard",true,false,true,300,-2,10,1,0,0,
            Data:new Systems(Pilot:true,Coupled:true));
        var h=new HangarAssist();
        Test(!h.Begin(frame,new(),0,true),"explicit opt-in");
        Test(!h.Begin(frame,prefs with{Automatic=false},0,true),"manual mode blocks grant");
        Test(!h.Begin(frame with{Landed=true},prefs,0,true),"no launch on pad");
        Test(!h.Begin(frame with{Data=null},prefs,0,false),"no exercise entering live path");
        Test(!h.Begin(frame with{Menu=true},prefs,0,false),"menu");
        Test(!h.Begin(frame with{Data=frame.Data! with{Pilot=false}},prefs,0,false),"crew");
        var now=DateTimeOffset.UtcNow;
        Test(!HangarAssist.CurrentGrant(now.AddSeconds(-15),now)&&!HangarAssist.CurrentGrant(now.AddSeconds(3),now)
            &&HangarAssist.CurrentGrant(now.AddSeconds(-1),now),"grant freshness");
        string log=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".log");
        try{
            var tail=new LogReader();File.WriteAllText(log,"");
            Test(!tail.Read(log).Any(),"empty log at startup");
            File.AppendAllText(log,$"<{now:O}> [Notice] <SHUDEvent_OnNotification> Added notification \"Hangaranfrage genehmigt: \" [77] to queue.\n");
            double tick=11.05;
            var grant=tail.Read(log).Any(stamp=>HangarAssist.CurrentGrant(stamp,now));
            Test(grant&&h.Begin(frame,prefs,tick,true),"grant from appended line");
            h.Tick(frame,prefs,10,tick);
            Test(h.View!=null&&h.Active&&h.Calls.Count==1&&!tail.Read(log).Any(),"automatic start and update share clock");
        }finally{File.Delete(log);}
        Test(h.Begin(frame,prefs,0,true)&&h.FromAtc,"ATC approach");
        h.Tick(frame,prefs,359,.1,"Entrophie");
        Test(h.View is {Mode:"OHNE ZIEL",Meters:null,Yaw:null}&&h.Calls.Single().German.Contains("Entrophie"),"no invented coordinates or range from radar");
        Test(VoicePolicy.Private(h.Calls.Single()),"callsign private");
        Test(!h.SetMark(new(0,0,-1),0,.1)&&!h.SetMark(new(0,0,1),double.NaN,.1),"invalid marks");
        Test(h.SetMark(new(0,0,null),359,.1),"bearing only");
        h.Tick(frame,prefs,3,.2);
        Test(h.View is {Yaw:-4,Pitch:null,Meters:null}&&!h.Calls.Any(),"north rollover");
        h.Tick(frame,prefs,12,.3);
        Test(h.View!.Cue.Contains("13° links")&&h.Current(h.Calls.Single(),frame),"spoken deviation");
        var turn=h.Calls.Single();
        h.Tick(frame,prefs,359,.4);
        Test(!h.Current(turn,frame)&&h.Calls.Count==0,"discard outdated voice");
        h.Tick(frame,prefs,359,1);
        Test(h.Active&&h.View!.Yaw==null,"mark cleared on missing samples");
        h.Tick(frame,prefs,0,2.5);
        Test(!h.Active&&h.View==null,"offline");
        h.Begin(frame,prefs,0,false);h.SetMark(new(0,0,100),0,0);
        h.Tick(frame with{ShipClass="different"},prefs,0,.2);
        Test(!h.Active&&!h.Calls.Any(),"model change");
        h.Begin(frame,prefs,0,false);h.Tick(frame with{Data=frame.Data with{Quantum=4}},prefs,0,.1);
        Test(!h.Active,"quantum");
        h.Begin(frame,prefs,0,false);h.Tick(frame with{Speed=double.NaN},prefs,0,.1);
        Test(!h.Active,"bad instrument");
        h.Begin(frame,prefs,0,false);h.Tick(frame,prefs with{Enabled=false},0,.1);
        Test(!h.Active,"disabled mid flight");
        var level=frame with{Vertical=0};
        h.Begin(level,prefs,0,false);
        h.SetMark(new(0,0,100),90,0);
        h.Tick(level,prefs,90,.5);
        Test(h.View!.Meters==95&&h.View.Forward==95&&h.View.Down==0,"projected east");
        h.Tick(level,prefs,90,1);
        Test(h.View.Meters==90,"projection continues");
        h.Tick(level,prefs,90,1);
        Test(h.View.Meters==90,"same time no motion");
        h.Tick(level with{Data=frame.Data with{Coupled=false}},prefs,90,1.1);
        Test(h.View.Yaw==null&&h.View.Meters==null,"uncoupled clears estimate");
        h.SetMark(new(0,0,600),75,1.1);
        h.Tick(level with{Data=frame.Data with{Coupled=null}},prefs,75,1.13);
        Test(h.View.Meters==null,"no range in unknown coupling state");
        h.SetMark(new(0,0,600),75,1.15);h.Tick(level,prefs with{Estimate=false},75,1.2);
        Test(h.View.Meters==null&&h.View.Yaw==0,"explicit estimate required");
        h.SetMark(new(0,0,200),90,1.2);h.Tick(level,prefs,190,1.3);
        Test(h.View.Meters==null,"turn invalidates dead reckoning");
        h.SetMark(new(0,0,null),90,1.3);h.Tick(level,prefs,double.NaN,1.4);
        Test(h.View.Yaw==null,"invalid heading");
        h.SetMark(new(0,0,null),90,1.4);
        for(int i=1;i<=91;i++)h.Tick(level,prefs,90,1.4+i*.5);
        Test(h.View.Yaw==null,"timed out mark");
        h.Begin(level,prefs,0,false);h.SetMark(new(0,0,60),60,0);
        h.Tick(level,prefs,60,.5);h.Tick(level,prefs,60,1);
        Test(h.View!.Meters==50&&h.Calls.Single().Key=="ops.Hangar.gear","fifty meter warning on crossing");
        h.Tick(level,prefs,60,1.5);
        Test(!h.Calls.Any(),"no repeated 50 m call");
        h.Tick(level,prefs,60,2);
        h.Tick(level with{Landed=true},prefs,60,2.1);
        Test(!h.Active&&h.View==null&&h.Grade is {Seconds:2,Percent:100,Brakes:0}&&h.Calls.Single().Key=="ops.Hangar.landed","touchdown ends and grades");
        var book=new FlightReview();
        book.Feed(frame,2,Array.Empty<Announcement>());book.Feed(frame with{Landed=true},2.1,Array.Empty<Announcement>());
        Test(!book.AddHangar(h.Grade!,2.2,"other")&&book.AddHangar(h.Grade!,2.2,frame.ShipClass)
            &&book.Landings().Single().Summary().Contains("100 %")&&!book.AddHangar(h.Grade!,2.3,frame.ShipClass),"linked only once to matching landing");
        Test(JsonSerializer.Deserialize<Debrief>(JsonSerializer.Serialize(book.Snapshot()))!.Summary(true).Contains("100 %"),"report contains grade");
        book.Reset();Test(book.Landings().Length==0,"delete");
        h.Begin(level,prefs,0,false);
        h.Tick(level with{Speed=150},prefs,0,.1);
        Test(h.Calls.Last().Key=="ops.Hangar.slow","intermediate warning");
        h.Tick(level with{Speed=200},prefs,0,.2);
        Test(h.Calls.Single().Key=="ops.Hangar.brake","urgent escalation");
        h.Tick(level with{Speed=200},prefs,0,.3);
        Test(h.Calls.Count==0,"no continuous warning");
        h.Tick(level,prefs,0,.4);
        Test(!h.Current(HangarCalls.All[2],level),"no stale brake message");
        h.Begin(level,prefs,0,false);h.Tick(level with{Speed=200},prefs with{Announce=false},0,.1);
        Test(h.Calls.Count==0&&h.View!.Level==4,"visual even when silent");
        var painted=new[]{(30,1),(3,3),(130,1),(160,1),(200,1)}.Select(x=>HangarAssist.Build(prefs,1,x.Item1,x.Item2,null)).ToArray();
        Test(painted.Select(x=>x.Level).SequenceEqual(Enumerable.Range(0,5))&&painted.Select(x=>x.Color).Distinct().Count()==5,"five speed colours");
        Test(HangarAssist.Build(prefs,0,50,1,null).Stop<HangarAssist.Build(prefs,3,50,1,null).Stop,"different braking profiles");
        var profile=prefs with{Models=new(){[frame.ShipClass]=3},Night=true,Funnel=true};
        var parsed=HangarOptions.Parse(JsonSerializer.Serialize(profile));
        Test(parsed.Select(frame.ShipClass)==3&&parsed.Select("no")==1&&HangarAssist.Build(parsed,1,1,1,null) is {Alpha:<.5,Funnel:true},"custom model, night and funnel");
        foreach(var bad in new[]{prefs with{Fov=5},prefs with{Models=new(){["abc"]=5}},prefs with{Range="F11",Mark="F11"},prefs with{Opacity=110},prefs with{GuideWidth=19},prefs with{GuideWidth=101}})
        {
            bool refused=false;try{HangarOptions.Parse(JsonSerializer.Serialize(bad));}catch(InvalidDataException){refused=true;}
            Test(refused,"bad settings rejected");
        }
        var center=Aim.FromImage(.5,.5,2,90,null);
        var corner=Aim.FromImage(1,1,2,90,50);
        Test(center is {Yaw:0,Pitch:0}&&corner.Yaw is >44.9 and <45.1&&corner.Pitch is >19 and <20,"calibrated image angles");
        var image=new byte[320*180*4];
        Test(HangarImage.Find(image,320,180).Length==0&&HangarImage.Find(image,4097,180).Length==0,"empty and incompatible images");
        for(int y=40;y<48;y++)for(int x=180;x<240;x++)
            if((x-180)%5<3){int i=4*(320*y+x);image[i]=196;image[i+1]=226;image[i+2]=73;image[i+3]=255;}
        Test(HangarImage.Find(image,320,180).First() is {X:180,Y:40},"isolated cyan label");
        var drill=new HangarDrill{Forward=1,Right=0,Down=.5,Gear=true,Speed=2,Sink=1};
        drill.Step(.5);Test(drill.Finished&&drill.Result=="Sanfte Landung","exercise success");
        var missed=new HangarDrill{Down=1};missed.Step(.5);
        Test(missed.Finished&&missed.Result=="Außerhalb der Fläche","practice miss");
        foreach(var term in new[]{"Hangar Assist Bremsprofil","Hangar Assist Einzelbild","Hangar Assist Warntöne","Hangar Assist Joystick","Hangar Assist Flugbuch","Displays Hangar Assist","Hangar Assist Übungsmodus"})
            Test(HelpCatalog.Search(term).Any(),"help "+term);
        var sdk=new TelemetryStreamResponse{
            Header=new(){Sequence=1},Game=new(){State=GameState.InGame},
            Actor=new(){State=new(){Locomotion=ActorLocomotionState.Seated,CrewRole=ActorCrewRole.Pilot,PlayerName="NO_EXPORT"}},
            Vehicle=new(){State=new(){Type=VehicleType.Spaceship,Flight=new(){Instruments=new(){Heading=80}}}}};
        var guide=HangarAssist.Build(prefs,1,20,1,new Aim(-5,9,10));
        bool Visible(FlightSample s,HangarView v)=>JsonSerializer.Deserialize<JsonElement>(DisplayFeed.Encode(s,sdk,null,null,null,v))
            .GetProperty("hangar").ValueKind==JsonValueKind.Object;
        Test(Visible(frame,guide)&&!Visible(frame,guide with{Practice=true})&&!Visible(frame with{Landed=true},guide),"no practice or landed device guide");
        var feed=new DisplayFeed();feed.Put(frame,sdk);long v=feed.Snapshot().Revision;
        feed.Update(null,null,null,v,guide);Test(feed.Read(false).Contains("SCHÄTZUNG".Replace("Ä","\\u00C4"))&&!feed.Read(false).Contains("NO_EXPORT"),"whitelist");
        feed.Put(frame with{ShipClass="other"},sdk);feed.Update(null,null,null,v,guide);
        Test(feed.Read(false).Contains("\"hangar\":null"),"old display update discarded");
    }
}

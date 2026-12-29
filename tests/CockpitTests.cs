using Clin.FlightAssist;
using System.Text.Json;

internal static class CockpitTests
{
    internal static void Run(Action<bool,string> check)
    {
        foreach(var word in new[]{"Geräteübergabe","Instrumentenzeile","Schiffsübersicht","Endanflug","Konfliktsimulator","Hörtraining","Audioausgänge","Ereignismarker","Systemcheck","Flugtrainer"})
            check(HelpCatalog.Search(word).Any(),"help "+word);
        var opt=CockpitOptions.Parse("{}");
        check(!opt.Train&&!opt.Backup&&opt.Marker==""&&opt.ToneLevel==100&&opt.SpeechLevel==100,"non-invasive defaults");
        var custom=opt with{AlertDevice="speaker",BackupFields=new[]{"radar","h2"},Goal=3};
        check(CockpitOptions.Parse(JsonSerializer.Serialize(custom)).Selected().SequenceEqual(new[]{"radar","h2"}),"backup settings");
        foreach(var invalid in new[]{opt with{BackupFields=new[]{"balance"}},opt with{BackupFields=Array.Empty<string>()},opt with{BackupFields=new[]{"h2","h2"}},opt with{ToneLevel=-1},opt with{Goal=9}})
        {
            bool refused=false;try{CockpitOptions.Parse(JsonSerializer.Serialize(invalid));}catch(InvalidDataException){refused=true;}
            check(refused,"reject invalid options");
        }
        var watch=new BackupWatch();
        bool Status(string online,bool active=true)=>watch.Update(active,new[]{"a","b"},id=>online.Contains(id));
        check(!Status("")&&!Status("a"),"unused pairing does not activate backup");
        check(Status("")&&!Status("ab")&&Status("b"),"loss recovery and loss while second display online");
        check(!watch.Update(true,new[]{"b"},_=>true),"revoked device forgotten");
        check(!Status("",false)&&!Status(""),"stop clears backup until device reports again");
        var s1=new DrillItem("shield50","",1,new("shield50","","",1),new());
        var s2=new DrillItem("missile","",2,new("missile","","",4),new());
        check(AudioDrill.Order(new[]{s1,s2,s2 with{Route=new(Mode:3)}}).SequenceEqual(new[]{s2,s1}),"priority and muted route");
        var random=new Random(25);
        check(Enumerable.Range(0,200).All(i=>AudioDrill.Pick(5,i%5,random)!=i%5),"no immediate repeats");
        check(AudioBus.Outputs(1,2,true,4).SequenceEqual(new[]{2,1})&&AudioBus.Outputs(1,2,true,3).Length==1,"critical mirror only");
        check(AudioBus.Outputs(2,2,true,5).Length==1,"no self mirror");
        byte[] Frame()=>new byte[]{100,0,80,0,60,0};
        var (main,aux)=AudioBus.Route(Frame(),2,true,false,.5,.75);
        check(main.SequenceEqual(new byte[]{0,0,40,0,30,0})&&aux!.SequenceEqual(new byte[]{75,0}),"split gain and identical speech timing");
        var both=AudioBus.Route(Frame(),2,true,true,1,1);
        check(both.Main.SequenceEqual(Frame())&&both.Aux![0]==100,"combined mirroring");
        var single=AudioBus.Route(Frame(),6,false,false,0,1);
        check(single.Main.SequenceEqual(Frame())&&single.Aux==null,"tone only follows tone gain");
        var clipped=AudioBus.Route(new byte[]{0,128,255,127},0,false,false,2,1);
        check(clipped.Main.SequenceEqual(new byte[]{0,128,255,127}),"PCM saturation avoids rollover");
        var log=new LandingLog();
        bool Add(double? sink,string model="Asgard")=>log.Add(new(model,1,sink,3,null,null,"Normal"),DateTime.Now);
        check(!Add(null)&&!Add(double.NaN)&&!Add(-1),"skip missing or malformed sink");
        for(int i=0;i<5;i++){Add(2);Add(.3,"Galaxy");}
        check(log.Stats("Asgard",2,4) is {Count:5,Change:null,Hits:5},"separate model statistics");
        for(int i=0;i<5;i++)Add(1.5);
        var loaded=LandingLog.Parse(JsonSerializer.Serialize(log));
        check(loaded.Stats("Asgard",1.5,4) is {Best:1.5,Hits:5,Mean:1.75,Change:-25},"trend persisted and goal applied");
        check(loaded.Stats("Asgard",3,2)!.Hits==0,"horizontal goal applied");
        for(int i=0;i<2010;i++)Add(0);
        check(log.Rows.Count==2000&&log.Stats("Asgard",2,4)!.Change==null,"archive bounded and no division by zero");
        var f=new FlightSample("Asgard","ANVL_Asgard",true,false,true,14,-1,2,3,0,0,Data:new Systems(Pilot:true));
        var review=new FlightReview();
        check(!review.Mark(1),"no marker without pilot");
        for(int i=0;i<=12;i++)review.Feed(f,i,Array.Empty<Announcement>());
        check(review.Mark(12)&&!review.Mark(12.1),"deliberate marker with debounce");
        var frames=review.Points();
        check(frames[FlightReview.Seek(frames,frames.Length-1)].Time==7,"marker seeks five seconds back");
        check(!review.Mark(14),"no stale marker");
        review.Feed(f,20,Array.Empty<Announcement>());review.Mark(20.3);
        frames=review.Points();
        check(frames[FlightReview.Seek(frames,frames.Length-1)].Time==20,"seek stays in current segment");
        check(VoicePolicy.PrivateKey("ops.Trainer"),"trainer respects private mode");
        check(frames[^1] is {Speed:null,Radar:null,Vertical:null,Shield:null,Event:"Marke"},"marker has no invented telemetry");
        check(!review.Mark(double.NaN),"reject nonfinite marker");
        review.Feed(f,20.31,Array.Empty<Announcement>());
        check(review.Points()[^1] is {Event:"",Vertical:-1},"marker does not delay telemetry");
        review.End();
        int retained=review.Points().Length;
        review.Feed(f with{Active=false,Data=new Systems(Pilot:false)},21,Array.Empty<Announcement>());
        check(!review.Active&&retained==review.Points().Length,"foot movement after close does not wipe the replay");
        review.Transfer(640);review.Feed(f,21.5,Array.Empty<Announcement>());
        check(review.Snapshot().Income==640,"first transfer survives session initialization");
        review.End();review.Transfer(-123);
        check(review.Snapshot() is {Expenses:123,Income:0},"financial totals do not carry across closed sessions");
        check(!PreflightState.Current(f with{Menu=true},.1,false)&&!PreflightState.Current(f with{Data=null},0,false),"preflight rejects menus and no session");
        check(!PreflightState.Current(f,.1,true)&&!PreflightState.Current(f,1.5,false)&&PreflightState.Current(f,.5,false),"preflight needs fresh real data");
        var stages=new SignalStages();
        Announcement[] Level(double? x,double t)=>stages.Feed(f with{Data=f.Data! with{ShieldPower=true,Shield=x}},t).ToArray();
        check(Level(0,0).Single().Key=="stage.0.0"&&stages.Current("stage.0.0"),"zero warned");
        check(!Level(.01,.1).Any()&&!stages.Current("stage.0.0"),"zero no longer active at one percent");
        check(!Level(0,.2).Any(),"hysteresis suppresses immediate repeat");
        Level(.7,.3);Level(.14,.4);
        check(!Level(null,.5).Any()&&!stages.Current("stage.0.15"),"gap breaks live stage");
        check(!Level(.14,.6).Any(),"no duplicate after short sensor gap");
        check(!Level(null,3).Any()&&Level(.14,3.2).Single().Key=="stage.0.15","rearm after long gap");
        var item=new DisplayFleet.Tile("clock","d",0,0,0,1,1);
        var overview=new DisplayFleet.Overview(390,830,"Stabil","flight","glass",new[]{item});
        var fleet=new DisplayFleet();
        check(fleet.Report("a",overview)&&DisplayFleet.Preview(overview).Single().id=="clock","keep classic tile preview");
        check(DisplayFleet.Preview(overview with{visual="ship"}).Any(t=>t.id=="hull")&&DisplayFleet.Preview(overview with{visual="final"}).Any(t=>t.id=="vertical"),"preview reflects actual large screen");
        check(!fleet.Report("a",overview with{visual="random"}),"invalid manager view refused");
    }
}

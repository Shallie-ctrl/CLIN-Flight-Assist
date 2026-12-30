using Clin.FlightAssist;
using System.Text.Json;

internal static class AutomaticHangarTests
{
    internal static void Run(Action<bool,string> check)
    {
        void Test(bool ok,string name)=>check(ok,"Auto window · "+name);
        var o=new HangarOptions(Enabled:true,Automatic:false,AutoTrack:true);
        var gate=new AutoHangarGate();
        FlightSample pilot=new("Asgard","ANVL_Asgard",true,false,true,300,0,33,1,0,0,
            Data:new Systems(Pilot:true,Coupled:true));
        bool Ready(FlightSample? frame=null,bool allowed=true,bool busy=false,bool menu=false,bool has=false)=>
            gate.Ready(o,allowed,busy,menu,has||frame!=null,frame);
        Test(!new HangarOptions().AutoTrack,"default no automatic capture");
        var old=HangarOptions.Parse("{\"Enabled\":true,\"Automatic\":true}");
        Test(!old.AutoTrack&&old.AutoOffset==150,"old ATC option never implies screen access");
        Test(HangarOptions.Parse(JsonSerializer.Serialize(o))==o,"persisted opt-in");
        bool bad=false;
        try{HangarOptions.Parse(JsonSerializer.Serialize(o with{AutoOffset=425}));}catch(InvalidDataException){bad=true;}
        Test(bad,"offset cap");
        Test(!gate.Ready(old,true,false,false,false,null),"manual mode");
        Test(!gate.Ready(o with{Enabled=false},true,false,false,false,null),"disabled module");
        Test(Ready(),"standalone image mode");
        Test(!Ready(allowed:false)&&!Ready(busy:true)&&!Ready(menu:true),"privacy, preview and menu");
        Test(!Ready(has:true),"no instruments");
        Test(!Ready(pilot with{Landed=true}),"idle on ground");
        Test(!Ready(pilot with{Data=new Systems(Pilot:false)}),"crew");
        Test(!Ready(pilot with{Data=new Systems(Pilot:true,Quantum:4)}),"jump");
        Test(Ready(pilot),"auto window independent of ATC");
        Test(!Ready(),"link loss cannot silently become standalone");
        Test(Ready(pilot),"link resumed");
        gate.Pause();
        Test(!Ready(pilot)&&!Ready()&&gate.Paused,"operator pause survives ticks");
        gate.Resume();
        Test(Ready()&&!gate.Paused,"explicit image-only resume");
        HudLabel a=new(.62,.54,.51,.10,.02,.78);
        var b=a with{X=.31};
        Test(AutoHangarGate.Fresh(a,.39,true)==a&&AutoHangarGate.Fresh(a,.40,true)==null,"age limit");
        Test(AutoHangarGate.Fresh(a,.01,false)==null&&AutoHangarGate.Fresh(a,-.1,true)==null,"window identity and time");
        var f=new AutoHangarFinder();
        Test(f.Track(1,[a])==null&&f.Track(1,[a])==null&&f.Track(1.1,[a])==null,"no duplicate acquisition");
        Test(f.Track(1.2,[a])==a,"three stable frames");
        Test(f.Track(1.3,[])==null&&f.Track(1.4,[a])==a,"short occlusion hides direction");
        Test(f.Track(1.5,[a,b])==null&&f.Track(1.6,[b])==null,"ambiguity resets lock");
        Test(f.Track(2,[a])==null&&f.Track(2.1,[a])==null&&f.Track(2.2,[a])!=null,"reacquire");
        Test(f.Track(2.3,[b])==null,"jump rejected");
        Test(f.Track(2.4,[a with{Score=.46}])==null,"low contrast rejected");
        Test(f.Track(double.NaN,[a])==null,"non-finite time");
        Test(f.Scan([],1920,0,0,1920,1080,1,1.5)==null&&f.Scan(new byte[320*180*4],320,1,0,320,180,1,1.5)==null,"invalid buffer and crop");
        Test(f.Scan(new byte[320*180*4],320,0,0,320,180,2,1.5)==null,"black surface");
        CompactHangarTests.Run(Test);
        var assist=new HangarAssist();
        for(int i=1;i<=2;i++)
        {
            double at=i*10;
            var finder=new AutoHangarFinder();
            finder.Track(at,[a]);finder.Track(at+.1,[a]);var label=finder.Track(at+.2,[a]);
            var hit=AutoHangarGate.Fresh(label,.01,true)!.Value;
            var aim=Aim.FromImage(hit.X,hit.Y,16.0/9,o.Fov,null);
            Test(Ready(pilot)&&assist.Begin(pilot,o,at+.2,false),"start flight "+i);
            gate.Acquire();assist.Tick(pilot,o,0,at+.2,optical:gate.Following,imagePoint:aim);
            Test(assist.View is {Yaw:>0,Pitch:>0,Meters:null},"optical guide "+i);
            assist.Tick(pilot,o,0,at+.3,optical:true);
            Test(assist.View is {Yaw:null,Pitch:null},"target loss "+i);
            assist.Tick(pilot with{Landed=true},o,0,at+.4,optical:true);
            gate.Release();
            Test(!assist.Active&&!gate.Following&&!gate.Paused&&!Ready(pilot with{Landed=true}),"land and rearm "+i);
        }
        foreach(string term in new[]{"Hangar automatisch verfolgen","Hangar Assist Automatik fortsetzen","Hangar Assist Fensterwechsel"})
            Test(HelpCatalog.Search(term).Any(),"help "+term);
    }
}

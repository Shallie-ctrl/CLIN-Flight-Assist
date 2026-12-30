using Clin.FlightAssist;
using System.Text.Json;

internal static class LandingWatchTests
{
    internal static void Run(Action<bool,string> check)
    {
        void Test(bool ok,string name)=>check(ok,"Landeansicht · "+name);
        var w=new LandingWatch();
        var o=new HangarOptions(Enabled:true,Automatic:false,LandingWatch:true);
        var f=new FlightSample("Asgard","ANVL_Asgard",true,false,true,300,0,10,1,0,0,Data:new Systems(Pilot:true));
        var down=f with{Gear=3};
        HangarView? Tick(FlightSample? frame,ulong seq,double t,string player="A")=>w.Update(o,frame,player,seq,t,null);
        Test(!HangarOptions.Parse("{\"Enabled\":true}").LandingWatch&&HangarOptions.Parse(JsonSerializer.Serialize(o)).LandingWatch,"profile compatibility");
        Test(Tick(down,1,0)==null&&Tick(down,2,.1)==null,"no opening on takeoff");
        Test(Tick(f,3,.2)==null&&Tick(f with{Gear=2,Radar=double.NaN},4,.3) is {Mode:"LANDEANFLUG",Yaw:null,Pitch:null,Meters:null,LandingHint:null},"gear extension without radar or ATC");
        Test(Tick(down,5,.4)!=null&&Tick(f,6,.5)==null,"gear retraction");
        Test(Tick(down,7,.6)!=null&&Tick(down with{Vertical=6},8,.7)==null,"climb");
        w.Reset();
        var sink=f with{Vertical=-3};
        Test(Tick(sink,9,1)==null&&Tick(sink,9,1.75)==null,"duplicate sample cannot start");
        Test(Tick(sink,10,1.8) is {Yaw:null,Meters:null},"confirmed descent");
        for(int i=1;i<=7;i++)Test((Tick(f,(ulong)(10+i),1.8+i)!=null)==(i<7),"hold "+i);
        w.Reset(true);
        Test(Tick(sink,21,10)==null&&Tick(sink,22,10.8)==null,"cancel in descent");
        Test(Tick(f,23,11)==null&&Tick(down,24,11.1)!=null,"deliberate return");
        Test(Tick(down,25,11.2,"B")==null,"pilot changed");
        Test(Tick(f,26,12)==null&&Tick(down,27,12.2)!=null&&Tick(down,28,13.3)==null,"stale feed");
        foreach(var bad in new FlightSample?[]{null,down with{Menu=true},down with{Active=false},down with{Landed=true},down with{Data=null},
            down with{Data=new Systems(Pilot:false)},down with{Data=new Systems(Pilot:true,Quantum:4)},down with{ShipClass="Other"}}){
            w.Reset();
            Test(Tick(f,1,0)==null&&Tick(down,2,.1)!=null&&Tick(bad,3,.2)==null,"invalid session");
        }
        foreach(var bad in new[]{sink with{Radar=600},sink with{Radar=0},sink with{Vertical=-2},sink with{Speed=120},sink with{Speed=1}}){
            w.Reset();Test(Tick(bad,1,0)==null&&Tick(bad,2,.8)==null,"outside descent envelope");
        }
        var near=sink with{Radar=120};
        Test(LandingWatch.Trend(near with{Speed=2,Vertical=-1})=="Aufsetztendenz · sanft"&&LandingWatch.Trend(near)=="Aufsetztendenz · normal"&&
            LandingWatch.Trend(near with{Vertical=-6})=="Aufsetztendenz · hart","trends");
        Test(LandingWatch.Trend(near with{Radar=150})==null&&LandingWatch.Trend(near with{Vertical=0})==null&&
            LandingWatch.Trend(near with{Speed=1})==null,"no invalid trend");
        var actual=HangarAssist.Build(o,1,10,1,new Aim(13,-6,null),optical:true);
        Test(w.Update(o,near,"A",8,5,actual) is {Yaw:13,Pitch:-6,LandingHint:not null},"real fix takes precedence");
        Test(w.Update(o with{LandingWatch=false},near,"A",9,6,actual)==actual,"disabled leaves guidance alone");
        var hud=new CockpitOverlay();
        w.Reset();Tick(f,1,0);
        var page=Tick(down,2,.2);
        Test(hud.Render(.2,true,1.8,o,false,false,page,null,null,false) is {Guide.Yaw:null,ImageOnly:false}&&
            hud.Render(.2,false,1.8,o,false,false,page,null,null,false)==null&&hud.Render(.2,true,1.8,o,true,false,page,null,null,false)==null,"foreground overlay only");
    }
}

using Clin.FlightAssist;
using System.Text.Json;
using System.Globalization;
static class HoverTests
{
    internal static void Run(Action<bool,string> check)
    {
        var p=new Preferences();
        var o=new HoverOptions{Target=1};
        var f=new FlightSample("Asgard","ANVL_Asgard",true,false,true,1,0,0,3,0,0,Data:new Systems(Pilot:true,Vtol:3));
        HoverReading? Read(FlightSample? frame,bool? manual=null)=>HoverLogic.Read(frame,p,o,manual);
        check(o.Valid()&&Read(f) is {Stable:true,Travel:0},"hover aligned at one metre");
        check(Read(f with{Radar=1.25,Vertical=-.3})?.Stable==true,"hover inclusive upper limit");
        check(Read(f with{Radar=.75,Vertical=.3})?.Stable==true,"hover inclusive lower limit");
        check(Read(f with{Radar=1.5}) is {Travel:>0,Within:false},"hover too high");
        check(Read(f with{Radar=.65}) is {Travel:<0,Within:false},"hover too low");
        check(Read(f with{Radar=30})?.Travel==1&&Read(f with{Radar=30.1})==null,"hover max range");
        check(Read(f with{Vertical=.31}) is {Within:true,Stable:false},"hover excessive rate");
        check(Read(f with{Vertical=double.NaN})?.Stable==false,"hover missing rate");
        foreach(double h in new[]{double.NaN,double.PositiveInfinity,-1,0})
            check(Read(f with{Radar=h})==null,"hover invalid radar "+h);
        check(Read(null)==null&&Read(f with{Active=false})==null,"hover stale or inactive");
        check(Read(f with{Menu=true})==null&&Read(f with{Landed=true})==null,"hover menu and touchdown");
        check(Read(f with{Data=f.Data! with{Pilot=false}})==null,"hover pilot only");
        check(Read(f with{Data=f.Data! with{Quantum=4}},true)==null,"hover no quantum");
        foreach(int state in new[]{0,1,2,4})
            check(Read(f with{Data=f.Data! with{Vtol=state}})==null,"hover not deployed "+state);
        check(Read(f with{Data=f.Data! with{Vtol=0}},true)!=null&&Read(f,false)==null,"hover manual overrides");
        p.Offsets[f.ShipClass]=2;
        check(Read(f with{Radar=3})?.Stable==true,"hover profile reference");
        o.Zero[f.ShipClass]=3;
        check(Read(f with{Radar=4})?.Stable==true&&FlightRules.Clearance(f with{Radar=4},p)==2,"hover independent offset");
        check(Read(f with{ShipClass="M80"})?.Stable==true,"hover ship isolation");
        check(HoverLogic.CanZero(f with{Landed=true})&&!HoverLogic.CanZero(f)&&!HoverLogic.CanZero(f with{Landed=true,Speed=5}),"hover calibration guards");
        var stable=Read(f with{Radar=4});
        var latch=new HoverLatch();
        check(!latch.Step("A",stable,0)&&!latch.Step("A",stable,0)&&!latch.Step("A",stable,.9),"hover hold fresh samples");
        check(latch.Step("A",stable,1)&&!latch.Step("A",stable,1.1),"hover single call");
        check(latch.Held,"hover held after voice trigger");
        check(!latch.Step("A",stable!.Value with{Stable=false},1.15)&&!latch.Held,"hover immediately loses stable flag on excessive rate");
        check(!latch.Step("B",stable,1.2)&&!latch.Step("B",stable,3),"hover reset after change or gap");
        check(!latch.Step("B",null,3.8)&&!latch.Step("B",stable,4.1),"hover reset after signal loss");
        check(!new HoverOptions{Target=1,Band=1}.Valid()&&!new HoverOptions{Limit=.9}.Valid(),"hover reject impossible targets");
        var path=Environment.GetEnvironmentVariable("CLIN_LONG_REPLAY");
        if(string.IsNullOrEmpty(path))return;
        int matches=0,landed=0;
        o=new();p=new();
        foreach(var line in File.ReadLines(path))
        {
            using var doc=JsonDocument.Parse(line);
            var d=doc.RootElement.GetProperty("Fields");
            if(d.ValueKind!=JsonValueKind.Object)continue;
            string? Field(string k)=>d.TryGetProperty(k,out var v)?v.GetString():null;
            const string flight="vehicle.state.flight.";
            if(Field(flight+"state.vtol")!="Deployed"||Field("vehicle.state.class_name")!="ANVL_Asgard")continue;
            double Num(string k)=>double.TryParse(Field(flight+"instruments."+k),NumberStyles.Float,CultureInfo.InvariantCulture,out double n)?n:double.NaN;
            var frame=f with{Radar=Num("radar_altitude"),Vertical=Num("vertical_speed_indicator"),Speed=Num("speed"),
                Landed=Field(flight+"state.is_landed")=="True",Active=Field("actor.state.crew_role")=="Pilot"};
            if(Read(frame)!=null)matches++;
            if(frame.Landed&&Read(frame)==null)landed++;
        }
        check(matches>0&&landed>0,$"hover Asgard replay: {matches} visible, {landed} landed hidden");
    }
}

using Clin.FlightAssist;
using System.Text.Json;

static class Hover14Tests
{
    internal static void Run(Action<bool,string> check)
    {
        var o=new HoverOptions();
        check(o.Valid()&&o.Target==2&&o.Range==20&&o.Limit==30&&o.Adaptive,"hover 14 defaults");
        var f=new FlightSample("Asgard","ANVL_Asgard",true,false,true,2,0,0,3,0,0,Data:new Systems(Pilot:true,Vtol:3));
        var prefs=new Preferences();
        HoverReading? Read(double h)=>HoverLogic.Read(f with {Radar=h},prefs,o,null);
        check(Read(2) is {Stable:true,Travel:0},"hover target 2 m");
        check(Read(1.75)?.Within==true&&Read(2.25)?.Within==true&&Read(1.74)?.Within==false,"hover 2 m band");
        check(Read(20)?.Travel==1&&Read(19.99)?.Travel<1&&Read(30)?.Travel==1&&Read(30.1)==null,"hover begins at 20 m");
        var trace=Enumerable.Range(1,2000).Select(n=>Read(n/100d)!.Value.Travel).ToArray();
        check(trace.Zip(trace.Skip(1)).All(pair=>pair.Second>pair.First&&pair.Second-pair.First<.011),"continuous and monotonic every cm");
        check(Read(3)?.Travel>Read(20)?.Travel-Read(19)?.Travel,"fine adjustment near target");
        check((Read(20)!.Value.Travel-Read(10)!.Value.Travel)*45>14,"visible travel from 20 to 10 m");
        o.Adaptive=false;
        check(Read(11)?.Travel==.5&&Read(1)?.Travel==-.5,"linear mode");
        o.Range=10;
        check(Read(6)?.Travel==.5&&Read(10)?.Travel==1,"custom dynamic start");
        check(!new HoverOptions{Range=1}.Valid()&&!new HoverOptions{Range=31}.Valid(),"reject invalid dynamic span");
        check(!new HoverOptions{Hold=-.1}.Valid()&&!new HoverOptions{BarColor="#XXXXXX"}.Valid(),"reject invalid style and hold");
        var latch=new HoverLatch();
        check(!latch.Step("A",Read(2),0,2)&&!latch.Step("A",Read(2),1,2)&&latch.Step("A",Read(2),2,2),"custom stabilization");
        var off=f with{Data=new Systems(Pilot:true,Vtol:1)};
        var mode=new HoverActivation();
        check(!mode.Automatic(off,o)&&mode.Automatic(f,o)&&!mode.Automatic(off,o),"VTOL on and off");
        o.AutoHide=false;
        check(!mode.Automatic(off,o)&&mode.Automatic(f,o)&&mode.Automatic(off,o),"stay visible after VTOL");
        check(!mode.Automatic(off with{Landed=true},o)&&!mode.Automatic(off,o),"landing clears automatic latch");
        check(mode.Automatic(f,o)&&!mode.Automatic(off with{ShipClass="M80"},o),"new ship clears latch");
        check(mode.Automatic(f,o)&&!mode.Automatic(null,o)&&!mode.Automatic(off,o),"signal loss clears latch");
        var migrated=HoverOptions.Load("""{"Target":1,"X":-280,"Hotkey":true,"Zero":{"Asgard":3.03}}""");
        check(migrated.Target==2&&migrated.X==-280&&migrated.Hotkey&&migrated.Zero["Asgard"]==3.03,"legacy defaults preserve local calibration");
        check(HoverOptions.Load("""{"Target":4,"Limit":10}""") is {Target:4,Range:10},"preserve custom target and limit");
        check(HoverOptions.Load("""{"Target":1,"Range":20}""").Target==1,"explicit 1 m retained on restart");
        var look=new HudLook(2,-450,150,1,.85,.2,"#897257",true,false,true,true,true,true,true,false,false,true,true,false,true,true,false,true,"Flug",3);
        var items=Enumerable.Range(1,36).Where(i=>i!=2).ToDictionary(i=>i,i=>look);
        var w=new WorkspaceOptions{Active="A",Layouts={{"A",items},{"B",items}}};
        w.HoverProfiles["A"]=migrated.Profile();
        w.HoverProfiles["B"]=o.Profile();
        w.HoverProfiles["B"].Enabled=false;
        w.Rename("A","Landing");
        var copy=WorkspaceOptions.Parse(JsonSerializer.Serialize(w));
        check(copy.HoverProfiles["Landing"].Enabled&&!copy.HoverProfiles["B"].Enabled&&copy.Active=="Landing","profile rename and isolation");
        var json=JsonSerializer.Serialize(new HudExchange(1,"Landing",items){Hover=migrated.Profile()});
        var restored=HudExchange.Read(json).Hover!;
        check(!json.Contains("Asgard")&&!restored.Hotkey&&restored.X==-280,"export excludes calibration and binding");
        check(restored.WithLocal(migrated).Zero["Asgard"]==3.03&&restored.WithLocal(migrated).Hotkey,"profile recall restores local values");
        check(HudExchange.Read(JsonSerializer.Serialize(new HudExchange(1,"Old",items))).Hover==null,"legacy HUD import");
    }
}

using Clin.FlightAssist;
using Sc.Game.Telemetry.V1;
static class DeckTests
{
    internal static void Run(Action<bool,string> check){
        foreach(var status in Enum.GetValues<TriggerGameActionStatus>()){
            var fb=DeckFeedback.From(new(){Status=status,Message="example detail"},"");
            check((status==TriggerGameActionStatus.Ok)==(fb.Summary=="Vom Spiel angenommen")&&!fb.Summary.Contains("example detail"),"SDK result "+status);
        }
        var failed=DeckFeedback.From(new(){Status=TriggerGameActionStatus.Failed,Message="detail\npass123"},"pass123");
        check(failed.Detail.Contains("detail")&&!failed.Detail.Contains("pass123")&&!failed.Detail.Contains('\n')&&failed.Summary.Contains("Failed (5)"),"failed detail local, single line, secret removed");
        check(DeckFeedback.From(new(){Status=TriggerGameActionStatus.Failed},"").Detail.Contains("Kein weiterer"),"failed empty detail");
        check(!DeckFeedback.From(new(){Message="Bearer testsecret"},"").Detail.Contains("testsecret"),"SDK no bearer");
        check(DeckFeedback.From(new(){Status=(TriggerGameActionStatus)500,Message=new string('x',1000)},"").Detail.Length<300,"unknown and long SDK result");
        var d=new Deck();
        var ids=new[]{"v_power_set_on","v_power_set_off","v_power_increase_shields","v_self_destruct","v_weapon_pip_fade_on"};
        d.Configure("A",ids,new(){["pipShields+"]=ids[2],["pipWeapons+"]=ids[4]});
        string Token()=>d.Accept("A",new(),1000,out _).Ticket;
        check(d.Accept("A",new(),1000,out _).Slots.Length==3,"deck discovered actions intersect PC slots");
        check(!Deck.Increment(ids[4],true)&&!Deck.Increment("v_power_set_on",true),"target pips and system switches are not power steps");
        check(!Deck.Increment(ids[2],false)&&!Deck.Increment("v_power_increase_all",true),"wrong direction and all excluded");
        var token=Token();
        d.Accept("B",new("power+",token),1000,out var x);check(x==null,"ticket tied to device");
        d.Accept("A",new(ids[3],token),1000,out x);check(x==null,"no raw SDK requests");
        var req=new Deck.Request("power+",Token());
        d.Accept("A",req,1000,out x);check(x==ids[0],"one touch");
        d.Accept("A",req,1400,out x);check(x==null,"replay");
        d.Accept("A",new("power-",Token(),true),1500,out x);check(x==null,"direct confirmation blocked");
        var ask=d.Accept("A",new("power-",Token()),1700,out x);
        check(x==null&&ask.Ask,"first critical touch sends nothing");
        d.Accept("A",new("power-",ask.Ticket,true),2200,out x);check(x==ids[1],"second critical touch");
        d.Accept("A",new("power+",Token()),2300,out x);check(x==null,"global debounce");
        d.Accept("A",new("pipShields+",Token()),2600,out x);check(x==ids[2],"synthetic discovered pip step");
        token=Token();d.Accept("A",new("power+",token),8000,out x);check(x==null,"stale button");
        token=Token();d.Configure("new ship",ids,new());d.Accept("A",new("power+",token),8100,out x);check(x==null,"ship changed");
        token=Token();d.Revoke("A");d.Accept("A",new("power+",token),8200,out x);check(x==null,"device revoked");
        var extended=new Deck();
        var catalog=Deck.Known.Values.ToArray();
        check(catalog.Distinct().Count()==53&&catalog.Contains("v_flightready")&&catalog.Contains("v_scanning_trigger_scan"),"fd43 individual sdk slot count");
        check(Deck.Known["limit+"]=="v_ifcs_speed_limiter_on"&&!Deck.Critical("limit+")&&Deck.Critical("limit-"),"limit restore uses explicit ON");
        check(Deck.Known["scanMode+"]=="v_set_scan_mode"&&Deck.Known["flightMode+"]=="v_set_flight_mode","selecting scan mode is separate from scan");
        check(Deck.Critical("portLock-")&&Deck.Critical("doorToggle+")&&Deck.Critical("lock-"),"unlock commands still require confirmation");
        extended.Configure("fd42",catalog,new());
        long clock=10000;
        foreach(var pair in Deck.Known){
            clock+=1000;
            var t=extended.Accept("fd",new(),clock,out _);
            var view=extended.Accept("fd",new(pair.Key,t.Ticket),clock,out var command);
            if(Deck.Critical(pair.Key)){
                check(command==null&&view.Ask,"fd42 confirm "+pair.Key);
                extended.Accept("fd",new(pair.Key,view.Ticket,true),clock+450,out command);
            }
            check(command==pair.Value,"fd42 single action "+pair.Key);
        }
        extended.Configure("new",new[]{"v_invoke_ping"},new());
        check(extended.Accept("fd",new(),clock+2000,out _).Slots.SequenceEqual(new[]{"ping+"}),"fd42 sdk catalog limits");
        d.Clear();check(d.Accept("A",new(),8500,out _).Slots.Length==0,"reset clears commands");
    }
}

using Clin.FlightAssist;
using System.Text.Json;
using System.Globalization;
static class CustomRuleTests
{
    internal static void Run(Action<bool,string> check)
    {
        var rule=new UserRule{Enabled=true};
        var engine=new RuleEngine();
        Dictionary<string,string> data=new();
        bool Fire(double at,string x){
            data["Trinken (%)"]=x;
            return engine.Fire(rule,data,at,out _);
        }
        check(!Fire(0,"24")&&!Fire(1,"24")&&Fire(2,"24"),"user hold");
        check(!Fire(3,"26")&&!Fire(4,"24"),"hysteresis prevents repetition");
        check(!Fire(5,"27")&&!Fire(6,"22")&&!Fire(7,"22")&&Fire(8,"22"),"reset after recovery");
        rule.Repeat=2;
        check(!Fire(9,"20")&&Fire(10,"20"),"timed reminder");
        check(!Fire(13,"20"),"hold reset on stream gap");
        rule.Hold=0;rule.Conditions.Add(new(){Field="Essen (%)"});
        check(!Fire(14,"15"),"missing second field fails AND");
        rule.Any=true;
        check(Fire(15,"15"),"OR tolerates missing input");
        rule.Ship="ANVL_Asgard";rule.Phase="Quantum";
        check(!Fire(16,"15"),"ship filter");
        data["vehicle.state.class_name"]="ANVL_Asgard";
        check(!Fire(17,"15"),"phase filter");
        data["Flugphase"]="Quantum";
        check(Fire(18,"15"),"ship and phase match");
        rule.Conditions=new(){new(){Op=Comparison.Geändert}};
        engine.Reset();
        check(!Fire(19,"10")&&Fire(20,"11"),"change requires previous sample");
        check(Fire(21,"12"),"consecutive changes");
        check(rule.Format(true,new[]{"20.234"}).Contains("20,23"),"localized dynamic value");
        var book=new RuleBook();book.Profiles[book.Active].Add(rule);
        check(RuleBook.Read(book.Json()).Profiles["Standard"][0].Ship==rule.Ship,"roundtrip");
        rule.Volume=-1;
        try{RuleBook.Read(book.Json());check(false,"validation");}catch(InvalidDataException){check(true,"invalid import rejected");}
        var empty=new Dictionary<string,string>{{"actor.vitals.hunger.current","0"},{"actor.vitals.hunger.max","0"}};
        RuleEngine.Normalize(empty);
        check(!empty.ContainsKey("Essen (%)")&&!empty.ContainsKey("actor.vitals.hunger.current"),"no false hunger");
        var t=new BalanceTracker();
        BalanceChange? Cash(long n,double at)=>t.Feed("local",n,at,DateTimeOffset.UnixEpoch,"","");
        check(Cash(100,0)==null&&Cash(100,.5)==null&&Cash(200,2.1)==null&&Cash(200,2.6)==null,"no phantom deposit after gap");
        check(Cash(160,3)==null&&Cash(160,3.5)?.Delta==-40&&Cash(160,4)==null,"one debit after gap");
        var cfg=new OpsConfig{SaldoAnsagen=true};
        var call=BalanceSpeech.BookingCall(new(DateTimeOffset.UnixEpoch,1275673,2391230,"",""),cfg)!;
        Console.WriteLine(call.German+" / "+call.English);
        check(call.Movement==1115557&&call.English.Contains("million")&&call.German.Contains("Million")&&
            BalanceSpeech.Sound(call,call.English,false)!.StartsWith("ipa:"),"million text and phoneme path");
        check(VoicePolicy.Rank(new Announcement("ops.rule.1","a","b",2){User=rule})<VoicePolicy.Rank(new("pullup","a","b",3)),"safety priority");
        var path=Environment.GetEnvironmentVariable("CLIN_LONG_REPLAY");
        if(!string.IsNullOrEmpty(path))Replay(path,check);
    }
    static void Replay(string path,Action<bool,string> check)
    {
        var ledger=new List<Booking>();
        var moves=new List<decimal>();
        var config=new OpsConfig{SaldoAnsagen=true};
        var trip=new Travel();int starts=0,frames=0,gaps=0,valid=0,low=0;
        var review=new FlightReview();int approaches=0,observedJumps=0;bool pilotBefore=false,landedBefore=false;string modelBefore="";double before=-99;int prevQ=0;
        var ships=new List<string>();
        int drink=0,food=0;
        var drinkRule=new UserRule{Enabled=true,Conditions=new(){new(){Target="60"}}};
        var foodRule=new UserRule{Enabled=true,Conditions=new(){new(){Field="Essen (%)",Target="80"}}};
        var periods=new List<double>();double? start=null;
        var engine=new RuleEngine();
        var rule=new UserRule{Enabled=true,Any=true,Conditions=new(){new(),new(){Field="Essen (%)"}}};
        foreach(var line in File.ReadLines(path))
        {
            using var doc=JsonDocument.Parse(line);var e=doc.RootElement;
            string kind=e.GetProperty("Kind").GetString()!;
            if(kind=="GAP"){review.Gap();pilotBefore=false;engine.Reset();gaps++;continue;}
            if(kind=="aUEC"){
                var change=e.GetProperty("Change").Deserialize<BalanceChange>()!;
                var item=Booking.From(change,"SDK");
                if(!FinanceStore.Insert(ledger,item)||FinanceStore.Insert(ledger,item))throw new Exception("duplicate");
                moves.Add(BalanceSpeech.BookingCall(change,config)!.Movement!.Value);continue;
            }
            if(kind!="FRAME")continue;
            frames++;
            var f=e.GetProperty("Fields").Deserialize<Dictionary<string,string>>()!;
            double at=e.GetProperty("Time").GetDateTimeOffset().ToUnixTimeMilliseconds()/1000d;
            RuleEngine.Normalize(f);
            if(f.ContainsKey("Trinken (%)")&&f.ContainsKey("Essen (%)"))valid++;
            if(engine.Fire(rule,f,at,out _))low++;
            if(engine.Fire(drinkRule,f,at,out _))drink++;
            if(engine.Fire(foodRule,f,at,out _))food++;
            if(f.TryGetValue("vehicle.state.class_name",out var ship)&&ships.LastOrDefault()!=ship)ships.Add(ship);
            string V(string key)=>f.GetValueOrDefault("vehicle.state.quantum_travel."+key,"");
            double? N(string key)=>Criterion.Number(V(key),out var n)?n:null;
            int q=V("state") switch{"Traveling"=>4,""=>0,_=>2};
            bool pilot=f.GetValueOrDefault("actor.state.crew_role")=="Pilot"&&f.GetValueOrDefault("game.menu_open")!="True";
            string id=f.GetValueOrDefault("vehicle.state.class_name")??"";
            bool landed=f.GetValueOrDefault("vehicle.state.flight.state.is_landed")=="True";
            if(pilotBefore&&pilot&&id==modelBefore&&at-before is >=0 and <1.5)
            {
                if(!landedBefore&&landed&&q!=4&&prevQ!=4)approaches++;
                if(prevQ!=4&&q==4)observedJumps++;
            }
            double Instrument(string name)=>double.TryParse(f.GetValueOrDefault("vehicle.state.flight.instruments."+name),
                System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var number)?number:double.NaN;
            review.Feed(new(id,id,pilot&&q!=4,landed,true,Instrument("radar_altitude"),Instrument("vertical_speed_indicator"),Instrument("speed"),
                0,0,0,Data:new Systems(Pilot:pilot,Quantum:q)),at,Array.Empty<Announcement>());
            pilotBefore=pilot;modelBefore=id;landedBefore=landed;before=at;prevQ=q;
            if(q==4)start??=at;
            else if(start is double from){periods.Add(at-from);start=null;}
            trip.Feed(q,N("eta_seconds"),N("remaining_distance_m"),at,config,(key,_)=>{if(key=="Reisedauer")starts++;});
        }
        Console.WriteLine($"frames={frames} gaps={gaps} valid={valid} alerts={low} drink={drink} food={food} durations={starts} seconds={string.Join(",",periods.Select(x=>Math.Round(x,2)))}");
        check(review.Snapshot().Landings==approaches&&approaches>0,$"real replay · {approaches} continuous touchdown transitions");
        check(review.Snapshot().Jumps==observedJumps&&observedJumps>0,$"real replay · {observedJumps} continuous jump starts");
        check(review.Points().All(x=>before-x.Time<=600),"real replay · blackbox time limit");
        check(frames==19252&&gaps==6&&valid>17000,"full session and valid vitals");
        check(ships.SequenceEqual(new[]{"ANVL_Asgard","ORIG_m80","ANVL_Asgard"}),"ship sequence");
        check(ledger.Count==10&&moves.Sum()==1167504&&moves.TakeLast(3).SequenceEqual(new decimal[]{-1242,-40,-154}),"all ten changes and final rapid debits");
        check(periods.Count==6&&periods.Zip(new[]{276,142,211,179,35,39}).All(x=>Math.Abs(x.First-x.Second)<1),"quantum windows");
        check(low==0&&drink>0&&food>0,"real life thresholds");
        check(starts==6,"no excess duration announcements");
    }
}

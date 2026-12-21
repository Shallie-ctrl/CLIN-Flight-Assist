using Clin.FlightAssist;
using System.Text.Json;

static class Boost15Tests
{
    internal static void Run(Action<bool,string> check)
    {
        var steps=new[]{new BoostStep(30,true,"Boost thirty percent","Boost dreißig Prozent"),
            new BoostStep(15,true,"Boost low","Boost niedrig"),
            new BoostStep(20,true,"Boost twenty percent","Boost zwanzig Prozent")};
        var rules=new SystemRules();var prefs=new Preferences{Enabled=true,BoostSteps=steps};
        var frame=new Systems(Pilot:true,Power:true,Engines:true,Spooled:true,Reserve:.5);
        rules.Evaluate(frame,prefs,0);
        foreach(int percent in new[]{30,20,15})
            check(rules.Evaluate(frame with{Reserve=percent/100d},prefs,40-percent).Any(x=>x.Key=="reserve"+percent)&&rules.Current("reserve"+percent),"boost live rule "+percent);
        var monitor=new BoostMonitor();
        monitor.Feed(.35,steps);
        foreach(int n in new[]{30,20,15})
        {
            var a=monitor.Feed(n/100d,steps)!;
            check(a.Key=="reserve"+n&&monitor.Current(a.Key,steps),"boost threshold "+n);
            check(!BoostStep.Sound(a.English,false).StartsWith("free:")&&!BoostStep.Sound(a.German,true).StartsWith("free:"),"boost offline "+n);
        }
        check(Enumerable.Range(0,101).All(n=>BoostStep.Sound($"Boost {n} %",true).Contains(GermanSpeech.Number(n))&&BoostStep.Sound($"Boost {n}%",false).Contains(Pronunciation.Number(n))),"boost 0–100 IPA");
        check(BoostStep.Sound("Boost twenty-one percent",false)==BoostStep.Sound("Boost 21%",false)&&BoostStep.Sound("Boost einundzwanzig Prozent",true)==BoostStep.Sound("Boost 21%",true),"boost word numbers");
        check(BoostStep.Sound("Boost low now",false)=="free:Boost low now","boost free text preserved");
        var one=BoostAudio.Beep(false);var two=BoostAudio.Beep(true);
        check(one.Any(x=>x!=0)&&two.Length>one.Length&&two.Skip(one.Length).Any(x=>x!=0),"boost beep patterns");
        check(BoostAudio.Prefix(two,one,16000).TakeLast(one.Length).SequenceEqual(one),"boost speech intact");
        var opt=steps[0] with{Tone=3,ToneOnly=true,ClipId=Guid.NewGuid().ToString("N")};
        check(BoostStep.Valid(new[]{opt})&&JsonSerializer.Deserialize<BoostStep>(JsonSerializer.Serialize(opt))==opt,"boost save custom tone");
        check(!BoostStep.Valid(new[]{opt with{ClipId="../test"}})&&!BoostStep.Valid(new[]{opt with{Tone=0}}),"boost reject invalid tone");
        check(HoverOptions.Load("""{"Frame":true,"Background":0.8,"Range":20}""") is {Frame:false,Background:0},"hover default migration");
        check(JsonSerializer.Deserialize<HoverOptions>("""{"Frame":true,"Background":0.35}""") is {Frame:true,Background:.35},"hover custom preserved");
        check(HoverOptions.Load(JsonSerializer.Serialize(new HoverOptions{Frame=true,Background=.8})) is {Frame:true,Background:.8},"hover explicit choice persists");

        var replay=Environment.GetEnvironmentVariable("CLIN_LONG_REPLAY");
        if(string.IsNullOrEmpty(replay))return;
        var replayMonitor=new BoostMonitor();
        var counts=new Dictionary<string,int>();
        foreach(var line in File.ReadLines(replay))
        {
            using var doc=JsonDocument.Parse(line);
            var fields=doc.RootElement.GetProperty("Fields");
            if(fields.ValueKind!=JsonValueKind.Object||
               !fields.TryGetProperty("vehicle.state.flight.instruments.boost.reserves",out var field)||
               !double.TryParse(field.GetString(),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out double level))continue;
            if(replayMonitor.Feed(level,steps) is {} call)counts[call.Key]=counts.GetValueOrDefault(call.Key)+1;
        }
        foreach(var n in new[]{30,20,15})
        {
            int hits=counts.GetValueOrDefault("reserve"+n);
            check(hits>0,$"boost replay {n} percent · {hits} calls");
        }
    }
}

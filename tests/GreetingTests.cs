using Clin.FlightAssist;
using Sc.Game.Telemetry.V1;
using System.Text.Json;

internal static class GreetingTests
{
    static TelemetryStreamResponse Frame(ulong seq,ActorLocomotionState motion,ActorCrewRole role=0,
        VehicleType type=0,string ship="",GameState state=GameState.InGame,bool menu=false)=>new(){
        Header=new(){Sequence=seq},Game=new(){State=state,MenuOpen=menu},
        Actor=new(){State=new(){Locomotion=motion,CrewRole=role}},
        Vehicle=type==0?null:new(){State=new(){Type=type,ClassName=ship}}};
    internal static void Run(Action<bool,string> check)
    {
        const ActorLocomotionState foot=ActorLocomotionState.OnFoot,seat=ActorLocomotionState.Seated;
        const ActorCrewRole pilot=ActorCrewRole.Pilot;
        const VehicleType ship=VehicleType.Spaceship;
        var root=Directory.CreateTempSubdirectory("FlightAssist-").FullName;
        try
        {
            var old=Path.Combine(root,"old");var dest=Path.Combine(root,"new");
            var tones=Directory.CreateDirectory(Path.Combine(old,"BoostTones")).FullName;
            var voices=Directory.CreateDirectory(Path.Combine(old,"VoicePacks","Aegis")).FullName;
            string id=Guid.NewGuid().ToString("N"),invalid=Guid.NewGuid().ToString("N");
            File.WriteAllBytes(Path.Combine(tones,id+".pcm"),new byte[882]);
            File.WriteAllBytes(Path.Combine(tones,invalid+".pcm"),new byte[441]);
            File.WriteAllBytes(Path.Combine(tones,Guid.NewGuid().ToString("N")+".pcm"),new byte[882]);
            File.WriteAllBytes(Path.Combine(voices,"GearDown.wav"),new byte[200]);
            File.WriteAllBytes(Path.Combine(voices,"Other.mp3"),new byte[200]);
            var steps=new[]{id,id,invalid,"../other"}.Select(k=>new BoostStep(10,true,"A","B"){Tone=3,ClipId=k}).ToArray();
            var notices=new List<string>();
            TrialAudio.Copy(old,old,dest,steps,notices.Add);
            var tone=Path.Combine(dest,"BoostTones",id+".pcm");
            check(File.Exists(tone)&&Directory.GetFiles(Path.GetDirectoryName(tone)!).Length==1,"only named valid tones copied");
            check(notices.Count==1,"invalid audio reported once");
            check(Directory.GetFiles(dest,"*",SearchOption.AllDirectories).Length==2&&File.Exists(Path.Combine(dest,"VoicePacks","Aegis","GearDown.wav")),"only known Aegis clips copied");
            File.WriteAllBytes(tone,new byte[1000]);TrialAudio.Copy(old,old,dest,steps,notices.Add);
            check(new FileInfo(tone).Length==1000&&new FileInfo(Path.Combine(tones,id+".pcm")).Length==882,"no changes to previous installation or existing tones");
        }
        finally{Directory.Delete(root,true);}
        var b=new BoardingMonitor();ulong seq=0;
        string? Foot(double t)=>b.Observe(Frame(++seq,foot),t,1);
        string? Sit(double t,string id="A",int min=1)=>b.Observe(Frame(++seq,seat,pilot,ship,id),t,min);
        check(Sit(0)==null&&Sit(1)==null,"no greeting connecting seated");
        b.Reset();
        check(Foot(2)==null&&b.Observe(Frame(++seq,seat),3,1)==null&&Sit(4)==null&&Sit(4.5)==null&&Sit(5)==Greeting.First,"stable pilot after delayed seat role");
        check(Sit(6)==null&&Sit(7)==null&&b.CurrentKey==Greeting.First,"no repeat while seated");
        check(Foot(8)==null&&b.CurrentKey==null,"standing invalidates speech");
        check(Sit(9)==null&&Sit(10)==null,"short seat change silent");
        for(int i=11;i<311;i++)Foot(i);
        check(Sit(311)==null&&Sit(312)==Greeting.Return,"five minutes away gives return only");
        Foot(313);Sit(314,"B");check(Sit(315,"B")==Greeting.First,"separate ship model");
        Foot(316);Sit(317);check(Sit(318)==null,"remember first model across switches");
        b.Gap();Sit(320);check(Sit(321)==null,"reconnect does not repeat");
        Foot(322);Sit(324,"C");check(Sit(325,"C")==null,"missing data breaks transition");
        Foot(326);b.Observe(Frame(++seq,seat,ActorCrewRole.Gunner,ship,"D"),327,1);
        Sit(328,"D");check(Sit(329,"D")==null,"gunner cannot trigger greeting");
        Foot(330);b.Observe(Frame(++seq,seat,pilot,VehicleType.Ground,"Truck"),331,1);
        check(b.Observe(Frame(++seq,seat,pilot,VehicleType.Ground,"Truck"),332,1)==null,"ground vehicle ignored");
        b.Observe(Frame(++seq,foot,state:GameState.FrontEnd),333,1);Foot(334);Sit(335);
        check(Sit(336)==Greeting.First,"main menu starts fresh session");
        Foot(337);for(int i=338;i<397;i++)Foot(i);
        b.Observe(Frame(++seq,seat),396.5,1);Sit(397);
        check(Sit(398)==null,"delay while sitting down does not count towards absence");
        Foot(399);for(int i=400;i<461;i++)Foot(i);
        Sit(461,"A",3);check(Sit(462,"A",3)==null,"longer configured threshold");
        b.Reset();Foot(500);
        check(b.Manual(500,1)==Greeting.First&&b.Manual(500.5,1)==null,"manual once per boarding");
        Sit(501);check(Sit(502)==null&&b.Manual(502,1)==null,"manual and seat deduplicated");
        Foot(503);Foot(803);check(b.Manual(803,1)==Greeting.Return,"manual return after absence");
        b.Reset();Foot(804);
        var packet=Frame(++seq,seat,pilot,ship,"Test");
        check(b.Observe(packet,805,1)==null&&b.Observe(packet,806,1)==null,"duplicate sequence cannot confirm");
        check(b.Observe(Frame(++seq,seat,pilot,ship,"Test",menu:true),806,1)==null&&b.CurrentKey==null,"menu suppresses");
        b.Reset();b.Observe(Frame(++seq,ActorLocomotionState.Eva),807,1);Sit(808);
        check(Sit(809)==Greeting.First,"EVA to pilot seat");
        b.Reset();Foot(820);Sit(821);Sit(822);Foot(823);
        check(b.Manual(823,1)==null,"no manual welcome after short seat change");
        Foot(883);check(b.Manual(883,1)==Greeting.Return,"early key does not consume later return");
        b.Reset();Foot(900);Sit(901);Sit(902);Foot(903);b.Manual(903,1);Sit(904,"B");
        check(Sit(905,"B")==Greeting.First,"early key cannot block new ship");
        b.Reset();Foot(906);check(b.Manual(906,1,false,true)==null&&b.Manual(906,1)==Greeting.First,"disabled key does not consume visit");
        foreach(var key in new[]{"ops.Mission","ops.Frist","ops.rule.5","ops.Kontostand","ops.Buchung"})
            check(VoicePolicy.Private(new(key,"","",1)),"privacy during playback "+key);
        check(!VoicePolicy.Private(Greeting.Call(Greeting.First))&&VoicePolicy.Private(Greeting.Call(Greeting.First,"Entrophie","Asgard")),"anonymous greeting remains available");
        check(!VoicePolicy.Private(new("o10","","",4)),"privacy preserves oxygen call");
        b.Reset();Foot(824);Sit(825);Sit(826);
        b.Observe(Frame(++seq,foot,state:GameState.Loading),827,1);
        Foot(828);Sit(829);check(Sit(830)==null,"loading is not a new game session");
        b.Reset();Foot(840);Sit(841);Sit(842);Foot(843);Foot(1142);
        Sit(1143,"A",5);check(Sit(1144,"A",5)==Greeting.Return,"exact five minute threshold");
        b.Reset();Foot(1200);Sit(1201);
        check(b.Observe(null,1201.5,1)==null&&Sit(1202)==null&&Sit(1203)==null,"dropout during seat confirmation");
        var settings=GreetingOptions.Parse("{}");
        check(!settings.First&&!settings.Return&&!settings.Manual&&settings.Room&&settings.Minutes==1,"opt-in, room on by default");
        var first=settings with {First=true};var back=settings with {Return=true};
        check(first.Enabled(Greeting.First)&&!first.Enabled(Greeting.Return)&&!back.Enabled(Greeting.First)&&back.Enabled(Greeting.Return),"independent switches");
        check(GreetingOptions.Parse(JsonSerializer.Serialize(back))==back,"settings round trip");
        foreach(var json in new[]{"null","{\"Callsign\":null}","{\"Callsign\":\"<test>\"}","{\"Minutes\":0}"})
        {bool invalid=false;try{GreetingOptions.Parse(json);}catch(JsonException){invalid=true;}check(invalid,"bad greeting settings rejected");}
        foreach(var key in new[]{Greeting.First,Greeting.Return})
        {
            var a=Greeting.Call(key);
            check(VoicePolicy.Rank(a)==0&&VoicePolicy.MayStart(4,true,VoicePolicy.Rank(a),0,0)&&VoicePolicy.Lifetime(key)==10,"warnings preempt "+key);
            foreach(bool de in new[]{true,false})
                check(SpeechRoute.Resolve(a,de?a.German:a.English,de,new(),new(),"").StartsWith("ipa:"),"no eSpeak required "+key+" "+de);
        }
        check(Greeting.Sound(Greeting.First,Greeting.Call(Greeting.First,"Test").German,true).StartsWith("free:"),"callsign route");
        var dry=new byte[200];BitConverter.TryWriteBytes(dry.AsSpan(),(short)30000);
        foreach(int hz in new[]{16000,22050,48000})
        {
            var wet=Greeting.LightRoom(dry,hz);
            check(wet.Length==dry.Length+2*(hz*237/1000)&&wet.Skip(dry.Length).Any(x=>x!=0)&&BitConverter.ToInt16(dry)==30000,"short room reflections "+hz);
        }
        var dir=Environment.GetEnvironmentVariable("CLIN_BOARDING_REPLAYS");
        if(!string.IsNullOrEmpty(dir))Replay(dir,check);
    }
    static void Replay(string dir,Action<bool,string> check)
    {
        foreach(var (suffix,expected) in new[]{("183240","F"),("184336",""),("192511",""),("153837","FRFRFRRR")})
        {
            var monitor=new BoardingMonitor();ulong n=0;string actual="";var models=new List<string>();
            var file=Directory.GetFiles(dir,"CLIN-*-"+suffix+".jsonl",SearchOption.AllDirectories).Single();
            foreach(var line in File.ReadLines(file))
            {
                using var doc=JsonDocument.Parse(line);var r=doc.RootElement;
                if(!r.TryGetProperty("Fields",out var fields)||fields.ValueKind!=JsonValueKind.Object)continue;
                string Get(string k)=>fields.TryGetProperty(k,out var v)?v.ToString():"";
                T Value<T>(string k) where T:struct=>Enum.TryParse<T>(Get(k),true,out var value)?value:default;
                double t=r.GetProperty("Time").GetDateTimeOffset().ToUnixTimeMilliseconds()/1000d;
                var frame=Frame(++n,Value<ActorLocomotionState>("actor.state.locomotion"),Value<ActorCrewRole>("actor.state.crew_role"),
                    Value<VehicleType>("vehicle.state.type"),Get("vehicle.state.class_name"),Value<GameState>("game.state"),Get("game.menu_open")=="True");
                if(frame.Vehicle!=null)
                {
                    frame.Vehicle.State.Name=Get("vehicle.state.name");
                    frame.Vehicle.State.Manufacturer=Get("vehicle.state.manufacturer");
                }
                if(monitor.Observe(frame,t,1) is string key)
                {
                    actual+=key==Greeting.First?"F":"R";
                    if(key==Greeting.First)models.Add(monitor.CurrentModel);
                }
            }
            check(string.Join(",",models)==(suffix switch{"183240"=>"Asgard","153837"=>"Asgard,M80,Asgard",_=>""}),"models in "+suffix);
            check(actual==expected,$"boarding replay {suffix} [{actual}] expected [{expected}]");
        }
    }
}

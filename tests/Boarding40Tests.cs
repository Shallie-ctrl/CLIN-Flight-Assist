using Clin.FlightAssist;
using Sc.Game.Telemetry.V1;
using System.Text.Json;

internal static class Boarding40Tests
{
    const string Line="<2026-12-19T16:40:33.990Z> [Notice] <SHUDEvent_OnNotification> Added notification \"Du bist Kanal [ Anvil Asgard : Test_42 ] beigetreten";
    internal static void Run(Action<bool,string> check)
    {
        check(ShipChannelNotice.TryParse(Line+"\r",out var join)&&join.Joined&&join.Model=="Asgard","canonical German ship join");
        check(ShipChannelNotice.TryParse(Line.Replace("bist","hast").Replace("beigetreten","verlassen"),out var leave)&&!leave.Joined,"canonical German ship leave");
        check(ShipChannelNotice.TryParse(Line.Replace("Anvil Asgard","RSI Galaxy"),out var galaxy)&&galaxy.Model=="Galaxy","Galaxy join");
        check(!JsonSerializer.Serialize(join).Contains("Test_42"),"channel owner never used for speech");
        foreach(var invalid in new[]{Line.Replace("Anvil Asgard","Party"),Line.Replace("Anvil Asgard","Global"),
            Line.Replace("Test_42",""),Line.Replace("beigetreten","verlassen"),Line.Replace("SHUDEvent_OnNotification","UpdateNotificationItem"),
            "chat "+Line,Line+" extra",Line.Replace("Test_42","bad ] text"),Line.Replace("2026-","invalid-")})
            check(!ShipChannelNotice.TryParse(invalid,out _),"ignore unrelated notification");
        string file=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".log");
        try
        {
            var tail=new LogReader();var list=new List<ShipChannelNotice>();
            File.WriteAllText(file,Line+"\n");tail.Read(file,list.Add);
            File.AppendAllText(file,Line[..50]);tail.Read(file,list.Add);
            check(list.Count==0,"no historical or incomplete boarding");
            File.AppendAllText(file,Line[50..]+"\r\n<2026-12-19T16:40:33.990Z> : \" [9] to queue.\r\n");
            tail.Read(file,list.Add);tail.Read(file,list.Add);
            check(list.SequenceEqual(new[]{join}),"split lines and repeated poll produce one join");
        }
        finally{File.Delete(file);}
        var b=new BoardingMonitor();
        string? Read(ShipChannelNotice n,int sec,int delay=0)
        {
            var stamp=join.Stamp.AddSeconds(sec);
            return b.Channel(n with{Stamp=stamp},stamp.AddSeconds(delay),sec,5);
        }
        ulong seq=0;
        string? Move(double time,ActorLocomotionState motion,bool menu=false,bool noId=false)
        {
            var packet=new TelemetryStreamResponse{
                Header=new(){Sequence=++seq},Game=new(){State=GameState.InGame,MenuOpen=menu},
                Actor=new(){State=new(){Locomotion=motion,CrewRole=motion==ActorLocomotionState.Seated?ActorCrewRole.Pilot:0}},
                Vehicle=new(){State=new(){Type=VehicleType.Spaceship,ClassName=noId?"":"ANVL_Asgard",Name="Anvil Asgard"}}};
            return b.Observe(packet,time,5);
        }
        const ActorLocomotionState foot=ActorLocomotionState.OnFoot,seat=ActorLocomotionState.Seated;
        check(Read(join,0,20)==null&&Read(join,0,-10)==null,"no expired or future channel");
        check(Read(join,1)==Greeting.First&&b.ChannelValid(Greeting.First,2),"channel welcome without pilot data");
        check(Read(join,1)==null&&Read(join,3)==null,"deduplicate join and HUD repeats");
        Move(3,foot);Move(4,seat);
        check(Move(5,seat)==null&&b.ChannelValid(Greeting.First,5),"join before pilot seat keeps only one greeting");
        Move(6,foot);Read(leave,7);
        check(!b.ChannelValid(Greeting.First,8)&&Read(join,306)==null,"leave cancels and 299 seconds stays silent");
        Read(leave,307);Read(leave,309);
        check(Read(join,607)==Greeting.Return,"return at five minutes from actual leave");
        check(Read(galaxy,610)==Greeting.First,"new ship has its own welcome");
        b.Reset();Move(1,foot);Move(1.5,ActorLocomotionState.Unspecified);Move(2,seat,true);Move(3,seat);
        check(Move(4,seat)==Greeting.First&&Read(join,5)==null,"animation and short menu keep on-foot edge, delayed channel silent");
        b.Reset();Move(1,foot);Move(2,seat,noId:true);
        check(Move(3,seat,noId:true)==Greeting.First&&b.CurrentModel=="Asgard","pilot model when class arrives late");
        check(Move(4,seat)==null&&Move(5,seat)==null,"no repeat after class arrives");
        b.Reset();Move(1,foot);Read(join,2);
        check(b.Manual(2,5)==null,"channel suppresses manual duplicate");
        b.Reset();Move(1,foot);b.Manual(1,5);
        check(Read(join,2)==null,"manual suppresses channel duplicate");
        foreach(string name in new[]{"Entrophie","ENTROPHIE","Benni","Ax-42","Fox_1","Müller","Commander Entrophie"})
        foreach(bool de in new[]{true,false})
        {
            var a=Greeting.Call(Greeting.First,name,"Asgard",true);
            string phrase=de?a.German:a.English;
            string audio=SpeechRoute.Resolve(a,phrase,de,new(),new(),"en_US-hfc_female-medium");
            var anon=Greeting.Call(Greeting.First,"","Asgard",true);
            check(phrase.Contains(name)&&!phrase.Contains("Commander Commander")&&audio.StartsWith("ipa:")&&
                audio!=Greeting.Sound(anon,de?anon.German:anon.English,de),"personalized offline preview "+name+" "+de);
        }
        var opt=new GreetingOptions(Callsign:"Entrophie");
        check(Audition.Set.Count(x=>x.IsWelcome)==1&&Audition.Set.Single(x=>x.IsWelcome).De==Greeting.Call(Greeting.First).German,"voice studio routes only the welcome sample");
        var preview=Greeting.Preview(Greeting.First,opt,"",false,true);
        check(preview.German=="Willkommen an Bord der Asgard, Commander Entrophie."&&VoicePolicy.Private(preview),"studio preview with name and preview ship");
        check(Greeting.Preview(Greeting.First,opt,"Galaxy",false,true).German.Contains("der Galaxy, Commander Entrophie."),"studio uses confirmed model");
        check(Greeting.Preview(Greeting.First,opt,"Galaxy",true,true).Boarding==null,"studio private preview");
        check(Greeting.Preview(Greeting.First,opt with{IncludeModel=false},"Galaxy",false,true).German=="Willkommen an Bord, Commander Entrophie.","studio respects model toggle");
        check(Greeting.Preview(Greeting.Return,opt,"Galaxy",false,true).German=="Willkommen zurück.","studio return stays short");
        check(GreetingOptions.Parse("{}").ShipChannel&& !GreetingOptions.Parse("{\"ShipChannel\":false}").ShipChannel,"channel toggle migration and opt-out");
    }
    internal static void Replay(string path)
    {
        var b=new BoardingMonitor();
        int joins=0,leaves=0,first=0,returns=0;
        foreach(var line in File.ReadLines(path))
            if(ShipChannelNotice.TryParse(line,out var item))
            {
                if(item.Joined)joins++;else leaves++;
                var result=b.Channel(item,item.Stamp,item.Stamp.ToUnixTimeMilliseconds()/1000d,5);
                if(result==Greeting.First)first++;
                if(result==Greeting.Return)returns++;
            }
        Console.WriteLine($"joins={joins} leaves={leaves} first={first} returns={returns}");
    }
}

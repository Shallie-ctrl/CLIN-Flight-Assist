using Clin.FlightAssist;
using Clin.FlightAssist.Link;
using Sc.Game.Telemetry.V1;
using System.Net;
using System.Security.Authentication;
using System.Text.Json;

internal static class CrewLinkTests
{
    internal static async Task Run(Action<bool,string> check)
    {
        using var limit=new CancellationTokenSource(TimeSpan.FromSeconds(80));
        var ct=limit.Token;
        var path=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        string Key()=>Rules.Secret();
        try
        {
            long ms=100;
            var fake=new CrewRoom(Path.Combine(path,"fake"),"Room",3,()=>ms);
            var exp=fake.Issue();ms+=600001;
            check(fake.Join(new("Pilot",Key(),exp),out _)=="invalid","crew ticket expires");
            check(fake.Join(new("Pilot",Key(),fake.Issue()),out var wait)=="pending","crew guest needs approval");
            ms+=120001;
            check(fake.Status(wait)=="denied","crew unanswered join expires");
            var dir=Path.Combine(path,"host");
            string device=Key(),guest=Key(),pin="",name="Entrophie";
            using(var host=new CrewHost(dir,"Asgard",6,0,IPAddress.Loopback))
            {
                pin=host.Pin;
                var admin=host.Invite("127.0.0.1",true);
                check(Target.Parse(admin.Encode())==admin,"crew invitation roundtrip");
                using(var bad=new Peer())
                {
                    bool rejected=false;
                    try{await bad.Connect(admin with{Pin=Key()},Key(),"Pilot",_=>{},ct);}
                    catch(AuthenticationException){rejected=true;}
                    check(rejected,"crew rejects unexpected certificate");
                }
                using var captain=new Peer();
                await captain.Connect(admin,device,name,_=>{},ct);
                async Task<Board> Do(Peer p,ActionMsg? op=null,Report? data=null)=>await p.Exchange(new(data??new(),op),ct);
                var board=await Do(captain,new("invite"));
                check(board.Admin&&board.Remembered&&board.Ticket.Length==64,"crew host admin pairing");
                using var second=new Peer();
                var invite=admin with{Ticket=board.Ticket};
                var accepted=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                var task=second.Connect(invite,guest,"Piepey",_=>accepted.TrySetResult(),ct);
                await accepted.Task.WaitAsync(ct);
                board=await Do(captain);
                check(board.Members.Length==1&&board.Access.Any(x=>x.State=="Anfrage"),"crew pending has no live access");
                var id=board.Access.Single(x=>x.Name=="Piepey").Id;
                check(host.Room.Join(new("Other",Key(),invite.Ticket),out _)=="invalid","crew one use ticket");
                await Do(captain,new("trust",id));
                await task;
                var no=await Do(second,new("invite"));
                check(!no.Admin&&no.Access.Length==0&&no.Ticket==""&&no.Remembered,"crew non-admin cannot invite");
                check((await Do(second,new("role",id,"Engineer"))).Members.Single(x=>x.Id==id).Role=="Crew","crew role requires admin");
                board=await Do(captain,new("role",id,"Medic"));
                check(board.Members.Single(x=>x.Id==id).Role=="Medic","crew role assigned");
                await CommanderTests.RoundTrip(captain,second,board,id,check,ct);
                board=await Do(captain,new("round"));
                await Do(second,new("ready",Value:"yes",Round:board.Round));
                var all=await Do(captain,new("ready",Value:"yes",Round:board.Round));
                check(all.Members.All(x=>x.Ready==true)&&CrewMessages.Delta(board,all).Contains("ready"),"crew all ready");
                await Do(captain,new("round"));
                check((await Do(second,new("ready",Value:"yes",Round:board.Round))).Members.All(m=>m.Ready==null),"crew rejects old readiness round");
                var add=await Do(captain,new("add",Value:"Verladung"));
                var done=await Do(second,new("check",add.Tasks.Last().Id,"yes"));
                check(done.Tasks.Last().By=="Piepey","crew task attribution");
                check((await Do(captain,new("reset"))).Tasks.All(t=>t.By==""),"crew task reset");
                check((await Do(captain,new("remove",add.Tasks.Last().Id))).Tasks.Length==4,"crew remove task");
                var channel=Key();
                var own=new Report(null,new("Asgard",84,93,78,56,123,"Flug"),channel,"Asgard","Pilot");
                var other=new Report(new(18,16,92,76,108,36.8,1,1,0),null,channel,"Asgard","Crew");
                await Do(second,new("sos",Value:"on"),other);
                var emergency=await Do(captain,null,own);
                var alerts=CrewMessages.Delta(all,emergency).ToArray();
                check(alerts.Contains("sos")&&alerts.Contains("medic")&&alerts.Contains("oxygen"),"crew distress medic oxygen");
                check(emergency.Members.All(m=>m.Group==emergency.Self&&m.Data.Channel==""),"crew channel joins one ship");
                var alert=CrewMessages.Event("sos",all,emergency);
                check(alert.CrewPerson=="Piepey"&&alert.German.Contains("Piepey")&&VoicePolicy.Private(alert)&&CrewMessages.StillCurrent(alert,emergency),"crew personal private alert");
                check(!CrewMessages.StillCurrent(alert,all),"crew clear stale alert");
                var safe=CrewSource.Panel(emergency);
                check(!safe.Contains(device)&&!safe.Contains(channel)&&!safe.Contains("access")&&!safe.Contains("ticket")&&safe.Contains("Piepey"),"crew display whitelist");
                var feed=new DisplayFeed{CrewJson=safe};
                check(feed.ForDisplay(false).Contains("crewLink")&&!feed.Read(false).Contains("crewLink"),"crew separate display transport");
                feed.CrewJson=null;
                check(!feed.ForDisplay(true).Contains("Piepey"),"crew revoke tablets");
                var split=await Do(second,new("sos",Value:"off"),other with{Channel=Key()});
                check(split.Members.Single(x=>x.Id==id) is {Sos:false,Group:""},"crew same model alone insufficient");
                var ambiguous=await Do(second,null,own);
                check(ambiguous.Members.All(m=>m.Group=="")&&ambiguous.Members.Count(m=>m.Data.Pilot!=null)==2,"crew ambiguous pilots separate");
                var revoked=await Do(second);
                check(revoked.Members.Single(x=>x.Id==id).Data.Medic==null,"crew sharing withdrawn");
                second.Dispose();
                await Task.Delay(350,ct);
                var left=await Do(captain);
                check(!left.Members.Single(x=>x.Id==id).Online&&CrewMessages.Delta(emergency,left).Contains("left"),"crew disconnect clears telemetry");
                var code=host.Invite("127.0.0.1");
                host.Room.CancelTickets();
                check(host.Room.Join(new("Other",Key(),code.Ticket),out _)=="invalid","crew revoke invitations");
            }
            using(var again=new CrewHost(dir,"Asgard",6,0,IPAddress.Loopback))
            {
                check(again.Pin==pin,"crew persistent TLS identity");
                var address=new Target("127.0.0.1",again.Port,pin);
                using var leader=new Peer();using var client=new Peer();
                await leader.Connect(address,device,name,_=>{},ct);
                await client.Connect(address,guest,"Piepey",_=>{},ct);
                var v=await client.Exchange(new(new()),ct);
                check(v.Members.Single(x=>x.Id==v.Self).Role=="Medic"&&v.Round==0,"crew trusted participant after restart, no stale round");
                await leader.Exchange(new(new(),new("block",v.Self)),ct);
                bool denied=false;try{await client.Exchange(new(new()),ct);}catch(Denied){denied=true;}
                check(denied&&again.Room.Join(new("Piepey",guest,""),out _)=="blocked","crew immediate block");
            }
            check(new CrewRoom(dir,"Asgard",6).Join(new("Piepey",guest,""),out _)=="blocked","crew block after restart");
            var sample=new FlightSample("Asgard","ANVL_Asgard",true,false,true,487,-3.4,184,1,0,0,Data:new Systems(Pilot:true,Shield:.84,Oxygen:.97));
            var frame=new TelemetryStreamResponse{
                Game=new(){State=GameState.InGame},Actor=new(){State=new(){Locomotion=ActorLocomotionState.Seated,CrewRole=ActorCrewRole.Pilot},
                Vitals=new(){Health=new(){Max=100,Current=96},HeartRate=84,BodyTemperature=new(){Current=36.8f},Pressure=1,Gravity=1}},
                Vehicle=new(){State=new(){Name="Anvil Asgard",ClassName="ANVL_Asgard",Type=VehicleType.Spaceship}}};
            var source=new CrewSource();source.Put(sample,frame,10);
            const string line="<2026-12-19T16:40:33.990Z> [Notice] <SHUDEvent_OnNotification> Added notification \"Du bist Kanal [ Anvil Asgard : Test_42 ] beigetreten";
            ShipChannelNotice.TryParse(line,out var join);source.Notice(join,join.Stamp);
            check(source.Read(10,pin,false,false,false)==new Report(),"crew opt-in default");
            var actual=source.Read(10,pin,true,true,true);
            check(actual.Medic is {Health:96,Pulse:84,Temp:36.8}&&actual.Pilot?.Shield==84&&Rules.Key(actual.Channel),"crew SDK vitals and pilot");
            check(actual.Channel!=source.Read(10,Key(),true,true,true).Channel&&!JsonSerializer.Serialize(actual).Contains("Test_42"),"crew room scoped channel");
            source.Notice(join with {Joined=false,Stamp=join.Stamp.AddSeconds(1)},join.Stamp.AddSeconds(1));
            check(source.Read(10,pin,true,true,true).Channel=="","crew channel exit removes association");
            check(source.Read(11.5,pin,true,true,true)==new Report(),"crew stale report");
            frame.Game.MenuOpen=true;source.Put(sample,frame,11);
            check(source.Read(11,pin,true,true,true)==new Report(),"crew menu hides data");
            check(CrewLease.Map(38441,0,0).SequenceEqual(new byte[]{0,2,0,0,150,41,0,0,0,0,0,0}),"crew NAT-PMP removal only one port");
            foreach(string k in CrewMessages.Lines.Keys)
            {
                var call=CrewMessages.Call(k);
                check(SpeechRoute.Resolve(call,call.German,true,new(),new(),"").StartsWith("ipa:"),"crew voice "+k);
            }
            var home=Path.Combine(path,"client");
            var a=new CrewHost(Path.Combine(path,"a"),"A",4,0,IPAddress.Loopback);
            async Task Wait(Func<bool> ok){while(!ok())await Task.Delay(100,ct);}
            SavedHost saved;
            using(var b=new CrewHost(CrewHost.LocalPath(path,"Ersatz"),"Ersatz",7,0,IPAddress.Loopback))
            {
                using var prepare=new CrewClient(home,b.Invite("127.0.0.1",true),"Benni",true,true,localSeats:b.Capacity);
                await Wait(()=>prepare.View?.Admin==true);
                saved=CrewClient.Known(home).Single();
                check(saved.LocalSeats==7&&saved.Address.Ticket=="","crew local capacity retained without invitation");
                prepare.Dispose();await prepare.Running;
            }
            bool mismatch=false;
            try{using var wrong=CrewHost.Standby(path,saved with{Address=saved.Address with{Pin=Key()}});}
            catch(AuthenticationException){mismatch=true;}
            check(mismatch,"crew standby rejects other identity before binding");
            CrewHost? standby=null;
            try
            {
                using var failover=new CrewClient(home,a.Invite("127.0.0.1",true),"Benni",true,true,saved.Address,()=>{
                    standby??=CrewHost.Standby(path,saved);return Task.CompletedTask;
                });
                await Wait(()=>failover.View?.Room=="A");
                check(CrewClient.Known(home).Length==2&&standby==null,"crew saved primary with standby off");
                a.Dispose();
                await Wait(()=>failover.View?.Room=="Ersatz");
                check(failover.Status.Contains("Ersatz")&&CrewClient.Known(home).Length==2,"crew TLS failover");
                check(failover.View?.Admin==true&&standby?.Pin==saved.Address.Pin&&standby?.Capacity==7&&
                    CrewClient.Load(home,saved.Address)?.LocalSeats==7,"crew cold standby restores correct host, seats and authority");
                failover.Dispose();await failover.Running;
            }
            finally{standby?.Dispose();a.Dispose();}
        }
        finally{Directory.Delete(path,true);}
    }
}

using Clin.FlightAssist;
using Clin.FlightAssist.Link;
using Sc.Game.Telemetry.V1;
using System.Net;
using System.Text.Json;

internal static class DisplayTests
{
    static TelemetryStreamResponse Frame(string name="Asgard")=>new(){
        Header=new(){Sequence=1},Game=new(){State=GameState.InGame},
        Actor=new(){State=new(){Locomotion=ActorLocomotionState.Seated,CrewRole=ActorCrewRole.Pilot,SeatName="SENSITIVE-SEAT"}},
        Vehicle=new(){State=new(){Name="Anvil "+name,ClassName="ANVL_"+name,Manufacturer="ANVIL AEROSPACE",Type=VehicleType.Spaceship,
            Flight=new(){Instruments=new(){Altitude=1300,Heading=87}},Shields=new(){Faces={.5f,.75f,.8f,.9f}}}}};
    static FlightSample S(int mode=2,int gear=1,int jump=0)=>new("Test","ANVL_Asgard",true,false,true,487,-3.4,184,gear,0,0,
        Data:new Systems(Pilot:true,Quantum:jump,Mode:mode,Master:2,Shield:.84,Engines:true,Weapons:true,Vtol:1,Reserve:.72,Target:"SECRET",
            Health:.98,Hydrogen:.64,Fuel:.91,Oxygen:.97,Vital:.99,Drink:.89,Eat:.82,Power:true));
    internal static void Run(Action<bool,string> check)
    {
        JsonElement Read(string s)=>JsonSerializer.Deserialize<JsonElement>(s);
        var signal=new DisplayFeed();
        var boardingNow=DateTimeOffset.UtcNow;
        signal.Put(S(),Frame());
        var enter=new ShipChannelNotice(boardingNow,"Asgard",true){ChannelId="private-channel-id"};
        signal.Boarding(enter,boardingNow);
        check(Read(signal.ForDisplay(false)).GetProperty("boardingModel").GetString()=="Asgard"&&!signal.ForDisplay(false).Contains("private-channel-id"),"commander channel model only");
        signal.PrivateView=true;check(!signal.ForDisplay(false).Contains("boardingModel"),"commander hides boarding in private mode");
        signal.PrivateView=false;
        signal.Boarding(enter with{Joined=false,Stamp=boardingNow.AddMilliseconds(10)},boardingNow);
        signal.Boarding(enter,boardingNow);
        check(!signal.ForDisplay(false).Contains("boardingModel"),"commander leave and stale join");
        check(HelpCatalog.Intro.Length==40&&HelpCatalog.Tour.Length==77,"guide paths");
        foreach(var topic in new[]{"Energie","Scanner","Speed-Limit","Flight Deck","Kamera","Missionen","Karte","Finder","Industrie","Crew Planner","Ship Commander","Wege an Bord","Plan teilen","Station und Auftrag","Lage und Rettung","Besatzungsprofile","Android","Editor","PC-Designer","Heimnetz","Crew","Automatisch wiederverbinden","Vertrauenswürdiges Gerät merken","Control Deck merken","Pips dauerhaft erlauben","Letzte Ansicht wiederherstellen","Zugriff entziehen"})
            check(HelpCatalog.TourStep(topic) is int target&&target>=0&&HelpCatalog.Tour[target].StartsWith(topic+" · "),"tour shortcut "+topic);
        foreach(var term in new[]{"Flight Deck Scanner","Flight Deck Speed-Limit","Flight Deck Ports","Flight Deck Türschloss","Energieverwaltung","Lokale Sollwerte","Flight Deck Kamera","Flight Deck Industrie","Flight Deck Karte","Flight Deck Crew Planner","Flight Deck Missionen","Flight Deck Steuerung","Flight Deck OBJ","Flight Deck G-Last","Flight Deck CrimeStat","Flight Deck Ereignisse","Crew Link Vertrauen","Crew Link Ubuntu","Crew Link Ersatzhost","Crew Link Notruf","Crew Link Medic","Schiffskanal Game.log","Crew Party Puls","Begrüßung fehlt","Android T80","Android CA-Zertifikat","Landeansicht nach Flugdaten","Aufsetztendenz","Kontrastsuche","iPad Safari","Zertifikatsvertrauenseinstellungen","Hangar Assist HANGAR im HUD","MFD kalibrieren","Pips vom MFD lesen","Warnton-Designer","Gefahrenstufen","Blackbox","Nachflugbericht","Landungsbewertung","Ansagendiagnose","Adaptiver Copilot","Displays Zusatzanzeigen ausschalten","Displays Cockpitprofile","Displays Hochformat","Displays fehlende Werte","Displays Dynamische Instrumentengröße","Displays Display-Manager","Displays PC-Designer","Displays Live-Vorschau","Displays Großwarnung","Displays Landeassistent","Displays Vorlagenbibliothek","Displays Verlaufskurven","Displays Verbindungsdiagnose","Displays Helligkeit","Displays Bildschirm wachhalten","Displays QR","Displays Monitor","Displays Vollbild","Displays Heimnetz","Displays Smart","Displays Editor","Displays Import","Displays Schiffsprofil","Displays Nachtmodus","Displays Standby","Displays automatisch erneut","Displays Kontostand","Displays Tray","Displays Warnleiste","Displays Simulation","Displays Radarhöhe","Displays Schild hinten","Displays Reaktoren","Displays Quantum-Fuel","Displays Classic Glass Tactical Minimal","Begrüßung Asgard","Rückkehr Hall","F9","Boost Warntöne","Aegis","Piper","VoiceAttack","Updates","Raffinerie"})
            check(HelpCatalog.Search(term).Any(),"help "+term);
        check(!HelpCatalog.Search("unbekannterbegriff").Any(),"empty search");
        var fd=Frame();
        fd.Game.Debug=new(){Fps=89,MainThreadMs=6.3f,RenderThreadMs=4.7f,GpuMs=9.2f,
            Vram=new(){UsedMb=10600},Network=new(){PingMs=45},Server=new(){Fps=19}};
        fd.Vehicle.State.Flight.Instruments.GMeter=new(){Current=2.2f,Max=4};
        fd.Actor.Vitals=new(){Gravity=.91f};
        fd.Vehicle.State.Flight.Settings=new(){IfcsGSafe=new(){Enabled=true,Active=false},
            IfcsSpeedLimiter=new(){Enabled=true,Active=true},FlightLightAmplification=true};
        fd.Actor.State.CrimeStat=3;
        fd.Actor.State.OperatorMode=ActorOperatorMode.Scanning;
        fd.Vehicle.State.Power=new(){Coolers=true,Sensors=false,LifeSupport=true,GravityGenerators=false};
        fd.Actor.State.Location=new(){Hierarchy={new LocationName{DisplayName="Riker Memorial",Id="private-id"}}};
        var privateFeed=new DisplayFeed();privateFeed.Put(S(),fd);privateFeed.Update(null,null,93543);
        var deckView=Read(privateFeed.ForDisplay(true));
        check(deckView.GetProperty("scanning").GetBoolean(),"pilot scan mode feedback");
        var systems=deckView.GetProperty("energySystems");
        check(systems.GetProperty("coolers").GetBoolean()&&!systems.GetProperty("radar").GetBoolean()&&systems.GetProperty("life").GetBoolean()&&!systems.GetProperty("gravity").GetBoolean(),"energy switches are booleans, not counts");
        check(deckView.GetProperty("gForce").GetDouble()==2.2&&deckView.GetProperty("gPeak").GetDouble()==4,"fd42 g meter separate from gravity");
        check(deckView.GetProperty("fps").GetInt32()==89&&deckView.GetProperty("serverFps").GetInt32()==19&&deckView.GetProperty("ping").GetInt32()==45&&
              deckView.GetProperty("vram").GetInt32()==10600&&deckView.GetProperty("gpu").GetDouble()==9.2,"fd42 real debug fields");
        check(!deckView.GetProperty("safe").GetBoolean()&&deckView.GetProperty("limit").GetBoolean()&&deckView.GetProperty("night").GetBoolean(),"fd42 IFCS feedback");
        check(deckView.GetProperty("location").ValueKind==JsonValueKind.Null&&deckView.GetProperty("crime").ValueKind==JsonValueKind.Null,"fd42 no navigation from balance grant");
        var nav=privateFeed.ForDisplay(false,true);
        check(nav.Contains("Riker Memorial")&&!nav.Contains("private-id")&&!nav.Contains("93543")&&Read(nav).GetProperty("crime").GetInt32()==3,"fd42 navigation whitelist");
        privateFeed.PrivateView=true;
        var hidden=privateFeed.ForDisplay(true,true);
        check(!hidden.Contains("93543")&&!hidden.Contains("Riker")&&Read(hidden).GetProperty("crime").ValueKind==JsonValueKind.Null,"fd42 privacy override");
        var active=Frame();var jobFeed=new DisplayFeed();
        active.Actor.State.TrackedContract=new(){Revision=9,Details=new(){Title="Rettungsflug",
            ContractId="INTERNAL",GiverName="Stanton",CurrentObjective=new(){Text="Landung"},ObjectivesTotal=3, ObjectivesCompleted=1}};
        jobFeed.Put(S(),active);
        check(!jobFeed.ForDisplay(true,true).Contains("Rettungsflug"),"fd43 separate mission grant");
        string mission=jobFeed.ForDisplay(false,false,true);
        check(mission.Contains("Rettungsflug")&&mission.Contains("Landung")&&!mission.Contains("INTERNAL"),"fd43 filtered mission");
        active.Actor.State.TrackedContract.Details=null;jobFeed.Put(S(),active);
        check(jobFeed.ForDisplay(false,false,true).Contains("Landung"),"fd43 sparse SDK revision");
        jobFeed.PrivateView=true;
        check(!jobFeed.ForDisplay(true,true,true).Contains("Rettungsflug"),"fd43 mission privacy");
        jobFeed.PrivateView=false;active.Actor.State.TrackedContract.Revision++;jobFeed.Put(S(),active);
        check(!jobFeed.ForDisplay(false,false,true).Contains("Landung"),"fd43 expire stale objective");
        active.Actor.State.TrackedContract.Details=new(){Title="Zweiter"};jobFeed.Put(S(),active);
        active.Actor.State.TrackedContract=null;jobFeed.Put(S(),active);
        check(!jobFeed.ForDisplay(false,false,true).Contains("Zweiter"),"fd43 untrack");
        check(FleetLibrary.Resolve("anvl_ASGARD")==29&&FleetLibrary.Resolve("unknown")==null&&
              FleetLibrary.Resolve("RSI_Hermes")==215&&FleetLibrary.Resolve("ARGO_MOTH")==68,"fd43 vehicle lookup");
        for(int ordinal=0;ordinal<FleetLibrary.Count;ordinal++)
        {
            using var stream=new MemoryStream(FleetLibrary.Packet(ordinal));
            using var gz=new System.IO.Compression.GZipStream(stream,System.IO.Compression.CompressionMode.Decompress);
            using var unpacked=new MemoryStream();gz.CopyTo(unpacked);var b=unpacked.GetBuffer();
            var points=BitConverter.ToInt32(b,4);var triangles=BitConverter.ToInt32(b,8);
            check(BitConverter.ToUInt32(b)==0x31444146&&points is >=3 and <=65535&&triangles is >=1 and <=51000&&
                  unpacked.Length==12+points*7+triangles*6,"fd43 validated packed mesh "+ordinal);
        }
        check(DisplayFeed.Html.Contains("rsi_hermes")&&DisplayFeed.Html.Contains("Levski")&&DisplayFeed.Html.Contains("Omnisky III Cannon"),"fd43 embedded catalogs");
        var absent=Read(DisplayFeed.Encode(S(),Frame(),null,null,null));
        foreach(var k in new[]{"safe","limit","gpu","ping","gForce","serverFps","locked","transform"})
            check(absent.GetProperty(k).ValueKind==JsonValueKind.Null,"fd42 unknown "+k);
        fd.Actor.State.CrewRole=ActorCrewRole.Gunner;
        check(Read(DisplayFeed.Encode(S(),fd,null,null,null)).GetProperty("gForce").ValueKind==JsonValueKind.Null,"fd42 no pilot G value outside pilot seat");
        var bundle=new DisplayFleet();bundle.Show("d","flightdeck");
        check(bundle.Read("d")?.page=="flightdeck","fd42 profile command");
        var paused=Frame();paused.Game.MenuOpen=true;
        check(DisplayFeed.Encode(S(),paused,null,null,98765)=="{\"state\":\"standby\"}","pause hides live and private values");
        var invalid=Read(DisplayFeed.Encode(S(jump:4),Frame(),-1,-1,null));
        check(invalid.GetProperty("eta").ValueKind==JsonValueKind.Null&&invalid.GetProperty("km").ValueKind==JsonValueKind.Null,"negative trip values hidden");
        var designer=new DisplayDesigner();
        string client=Guid.NewGuid().ToString("N");
        var request=designer.Begin("tablet");
        var reading=new PipObservation(System.Diagnostics.Stopwatch.GetTimestamp(),new(2,3,8));
        var meters=new DisplayFeed();meters.Put(S(),Frame());meters.Update(null,null,null,meter:reading);
        var read=Read(meters.Read(false)).GetProperty("pips");
        check(read.GetProperty("weapons").GetInt32()==2&&read.GetProperty("engines").GetInt32()==3&&
              read.GetProperty("shields").GetInt32()==8&&read.EnumerateObject().Count()==3,"MFD independent of money and key permissions, values only");
        meters.Update(null,null,null,meter:reading with{Stamp=reading.Stamp-System.Diagnostics.Stopwatch.Frequency});
        check(Read(meters.Read(true)).GetProperty("pips").ValueKind==JsonValueKind.Null,"MFD stale values cleared");
        var old=meters.Snapshot();meters.Put(S() with{ShipClass="Other"},Frame("Other"));
        meters.Update(null,null,null,old.Revision,meter:reading);
        check(!Read(meters.Read(true)).GetProperty("mfd").GetBoolean(),"MFD rejects stale update after ship change");
        var noSeat=Frame();noSeat.Actor.State.Locomotion=ActorLocomotionState.OnFoot;
        check(Read(DisplayFeed.Encode(S(),noSeat,null,null,null,meter:reading)).GetProperty("pips").ValueKind==JsonValueKind.Null,"MFD removed on leaving seat");
        noSeat.Game.MenuOpen=true;
        check(!DisplayFeed.Encode(S(),noSeat,null,null,null,meter:reading).Contains("pips"),"MFD omitted in game menu");
        meters.Update(null,null,null,meter:reading);meters.ClearMeter();
        check(!Read(meters.Read(false)).GetProperty("mfd").GetBoolean(),"MFD disabled immediately");
        var template=Read("{\"version\":1}");
        var reply=new DisplayDesigner.Reply(request.Id,"ready",client,template,390,844);
        check(!designer.Respond("phone",reply)&&designer.Read("phone")==null,"designer isolates devices");
        check(!designer.Edit("tablet",request.Id,template,true),"cannot commit before profile");
        check(!designer.Respond("tablet",reply with{Width=-1})&&!designer.Respond("tablet",reply with{Profile=null}),"invalid designer response ignored");
        check(designer.Respond("tablet",reply)&&designer.Read("tablet")?.Height==844,"paired device supplies profile");
        check(!designer.Respond("tablet",reply)&&!designer.Respond("tablet",reply with{Action="saved"}),"no duplicate or premature acceptance");
        check(designer.Edit("tablet",request.Id,template,false)&&designer.Edit("tablet",request.Id,template,true),"preview then explicit commit");
        check(!designer.Edit("tablet",request.Id,template,false),"commit freezes preview");
        check(!designer.Respond("tablet",reply with{Action="saved",Client=Guid.NewGuid().ToString("N")}),"only original browser acknowledges");
        check(designer.Respond("tablet",reply with{Action="saved"})&&designer.Read("tablet")?.Profile==null,"saved acknowledgement releases draft");
        var secondDraft=designer.Begin("tablet");
        designer.End("tablet",request.Id);
        check(designer.Read("tablet")==secondDraft&&!designer.Respond("tablet",reply),"late cancellation and stale responses isolated");
        designer.Respond("tablet",reply with{Id=secondDraft.Id});
        designer.Disconnect("tablet","other-tab");
        check(designer.Read("tablet")?.Action=="preview","unrelated tab closure isolated");
        designer.Disconnect("tablet",client);
        check(designer.Read("tablet")?.Action=="cancel","designer released on device stream end");
        designer.Clear();check(designer.Read("tablet")==null,"stop clears designer");
        foreach(var value in new[]{double.NaN,0,-1,1000001})
            check(Read(DisplayFeed.Encode(S() with{Radar=value},Frame(),null,null,null)).GetProperty("radar").ValueKind==JsonValueKind.Null,"no invalid landing height "+value);
        check(Read(DisplayFeed.Encode(S(jump:4),Frame(),null,null,null)).GetProperty("radar").ValueKind==JsonValueKind.Null,"no approach in quantum");
        foreach(int n in new[]{0,1,2,3,4,5})
        {
            var shields=Frame().Vehicle.State.Shields;
            shields.Faces.Clear();
            for(int i=0;i<n;i++)shields.Faces.Add(.4f);
            var view=Frame();view.Vehicle.State.Shields=shields;
            var data=Read(DisplayFeed.Encode(S(),view,null,null,null)).GetProperty("faces");
            check(n is 1 or 2 or 4?data.GetArrayLength()==n:data.ValueKind==JsonValueKind.Null,"SDK shield layout "+n);
        }
        var noSea=Frame();noSea.Vehicle.State.Flight.Instruments.ClearAltitude();
        var height=Read(DisplayFeed.Encode(S() with{NearPlanet=false},noSea,null,null,null));
        check(height.GetProperty("radar").GetDouble()==487&&height.GetProperty("altitude").ValueKind==JsonValueKind.Null,"independent radar and altitude");
        var feed=new DisplayFeed();
        check(Read(feed.Read(false)).GetProperty("state").GetString()=="offline","display starts offline");
        foreach(var (s,p) in new[]{(S(),"flight"),(S(3),"combat"),(S(7),"mining"),(S(11),"salvage"),(S(2,3),"landing"),(S(2,3,4),"quantum")})
        {
            var json=DisplayFeed.Encode(s,Frame(),62,100,null);
            check(Read(json).GetProperty("phase").GetString()==p,"display phase "+p);
            check(!json.Contains("SENSITIVE")&&!json.Contains("SECRET")&&!json.Contains("ANVL_"),"private fields filtered "+p);
            check(Read(json).GetProperty("eta").ValueKind==(p=="quantum"?JsonValueKind.Number:JsonValueKind.Null),"ETA validity "+p);
        }
        FlightSample Oxygen(double level,bool air=true)=>S() with{Data=S().Data! with{Oxygen=level,Air=air}};
        bool Alarm()=>Read(feed.Read(false)).GetProperty("warnings").EnumerateArray().Any(k=>k.GetString()=="oxygen");
        feed.Put(Oxygen(.96),Frame());feed.Put(Oxygen(0),Frame());
        check(!Alarm()&&!Alarm()&&Read(feed.Read(true)).GetProperty("oxygen").ValueKind==JsonValueKind.Null,"one suspect oxygen sample hidden on all screens");
        feed.Put(Oxygen(0),Frame());check(Alarm(),"oxygen confirmed by next sensor sample");
        feed.Put(Oxygen(.95),Frame());check(!Alarm(),"oxygen clear on recovery");
        feed.Put(Oxygen(.1f,false),Frame());check(Alarm(),"SDK float ten percent critical");
        feed.Put(S(jump:4),Frame());feed.Update(111,222,333);
        var basis=feed.Snapshot();feed.Put(S(),Frame());feed.Put(S(jump:4),Frame());feed.Update(111,222,333,basis.Revision);
        check(Read(feed.Read(true)).GetProperty("eta").ValueKind==JsonValueKind.Null&&feed.Read(true).Contains("333"),"rapid jump transition clears ETA and rejects late UI update");
        feed.Put(S(),paused);feed.Put(S(),Frame());check(!feed.Read(true).Contains("333"),"pause cannot restore old balance");
        feed.Update(null,null,333);var other=Frame();other.Actor.State.PlayerName="OTHER";feed.Put(S(),other);
        check(!feed.Read(true).Contains("333")&&!feed.Read(true).Contains("OTHER"),"actor change removes balance immediately");
        var packet=Frame();feed.Put(S(),packet);feed.Update(12,21,987654);
        check(!feed.Read(false).Contains("987654")&&feed.Read(true).Contains("987654"),"balance per display");
        check(Read(feed.Read(false)).GetProperty("faces")[1].GetDouble()==75,"shield percentages");
        check(Read(feed.Read(false)).GetProperty("model").GetString()=="Asgard","display model");
        check(Read(DisplayFeed.Encode(S() with{Speed=double.NaN},packet,null,null,null)).GetProperty("speed").ValueKind==JsonValueKind.Null,"no invalid numbers");
        check(Read(DisplayFeed.Encode(S() with{Missile=3},packet,null,null,null)).GetProperty("warnings")[0].GetString()=="missile","missile alarm");
        packet.Actor.State.Locomotion=ActorLocomotionState.OnFoot;
        var foot=Read(DisplayFeed.Encode(S(),packet,null,null,null));
        check(foot.GetProperty("phase").GetString()=="eva"&&foot.GetProperty("model").GetString()==""&&foot.GetProperty("speed").ValueKind==JsonValueKind.Null,"no old ship on foot");
        packet.Actor.State.Locomotion=ActorLocomotionState.Seated;packet.Actor.State.CrewRole=ActorCrewRole.Gunner;
        check(Read(DisplayFeed.Encode(S(),packet,null,null,null)).GetProperty("phase").GetString()=="crew","gunner display");
        packet.Game.State=GameState.FrontEnd;
        check(!DisplayFeed.Encode(S(),packet,null,null,987654).Contains("987654"),"standby clears data");
        feed.Reset();check(!feed.Read(true).Contains("987654"),"disconnect clears private data");
        packet.Game.State=GameState.InGame;
        check(Read(DisplayFeed.Encode(S(),packet,null,null,null)).GetProperty("crewRole").GetString()=="Schütze","crew role without seat name");
        packet.Actor.State.Locomotion=ActorLocomotionState.OnFoot;
        check(Read(DisplayFeed.Encode(S(),packet,null,null,null)).GetProperty("crewRole").ValueKind==JsonValueKind.Null,"clear stale crew role on foot");
        packet.Actor.Vitals=new(){HeartRate=81,BodyTemperature=new(){Current=36.8f},
            Health=new(){Current=88,Max=100},Hunger=new(){Current=4,Max=5},Thirst=new(){Current=3,Max=4}};
        var vital=Read(DisplayFeed.Encode(S(),packet,null,null,null));
        check(vital.GetProperty("pulse").GetDouble()==81&&vital.GetProperty("temperature").GetDouble()==36.8,"crew uses SDK pulse and current body temperature");
        packet.Actor.State=null;
        var partial=Read(DisplayFeed.Encode(S() with{Data=null},packet,null,null,11111));
        check(partial.GetProperty("health").GetDouble()==88&&partial.GetProperty("food").GetDouble()==80&&
            !partial.TryGetProperty("balance",out _)&&!partial.TryGetProperty("speed",out _),"own crew vitals before actor state without flight data");
        packet.Actor.Vitals.HeartRate=float.NaN;packet.Actor.Vitals.BodyTemperature.Current=0;
        var missing=Read(DisplayFeed.Encode(S(),packet,null,null,null));
        check(missing.GetProperty("pulse").ValueKind==JsonValueKind.Null&&missing.GetProperty("temperature").ValueKind==JsonValueKind.Null,"crew unknown vital signs are not zero");
        packet.Game.MenuOpen=true;
        check(DisplayFeed.Encode(S(),packet,null,null,null)=="{\"state\":\"standby\"}","crew privacy during menu");
        string saved="[]";var a=new DisplayAccess(saved,v=>saved=v);
        var now=DateTimeOffset.UtcNow;
        check(!a.Devices.Any()&&!a.Invited,"no default network permission");
        var first=a.Invite(now);
        check(a.Pair(first,"A",now.AddMinutes(2))==null,"expired QR");
        var second=a.Invite(now);a.Cancel();check(a.Pair(second,"A",now)==null,"cancel QR");
        var third=a.Invite(now);var fourth=a.Invite(now);
        check(a.Pair(third,"A",now)==null,"single active invite");
        var token=a.Pair(fourth,"A",now)!;
        check(token.Length==64&&!saved.Contains(token)&&!saved.Contains(fourth),"persistent token fingerprint only");
        check(a.Pair(fourth,"B",now)==null,"no QR replay");
        var t2=a.Pair(a.Invite(now),"B",now)!;
        check(!a.Find(token)!.Money&&!a.Find(t2)!.Money,"financial opt-in required");
        string id=a.Find(token)!.Id;
        check(!a.Find(token)!.Navigation,"fd42 opt in required");
        a.AllowNavigation(id,true);
        check(new DisplayAccess(saved,_=>{}).Find(token)!.Navigation&&!a.Find(t2)!.Navigation&&!a.Find(token)!.Money,"fd42 independent navigation persistence");
        a.AllowMoney(id,true);check(a.Find(token)!.Money&&!a.Find(t2)!.Money,"separate permissions");
        check(new DisplayAccess(saved,_=>{}).Find(t2)!=null,"device persists");
        a.Revoke(id);check(a.Find(token)==null&&a.Active(id)==null&&a.Find(t2)!=null,"selective revocation");
        var oldId=a.Find(t2)!.Id;a.AllowMoney(oldId,true);
        var replacement=a.Pair(a.Invite(now),"B2",now,t2);
        check(a.Devices.Length==1&&a.Find(t2)==null&&a.Active(oldId)==null,"repeat pairing replaces old connection");
        check(a.Find(replacement) is {Money:false,Name:"B2"},"pairing never inherits monetary permissions");
        string shared=a.Invite(now);
        check(Enumerable.Range(0,8).AsParallel().Count(i=>a.Pair(shared,"simultaneous",now)!=null)==1,"concurrent scans consume once");
        foreach(string ip in new[]{"10.10.1.1","172.16.0.4","192.168.10.20"})check(DisplayAccess.Private(IPAddress.Parse(ip)),"allow private address "+ip);
        foreach(string ip in new[]{"0.0.0.0","::","8.8.8.8","172.32.0.2","169.254.0.2"})check(!DisplayAccess.Private(IPAddress.Parse(ip)),"refuse non-private adapter "+ip);
        check(DisplayAccess.Qr("https://127.0.0.1:2943/#join="+first).Take(4).SequenceEqual(new byte[]{137,80,78,71}),"QR PNG generated");
        check(!DisplayFeed.Html.Contains("CLIN")&&!HelpCatalog.Search("").Any(s=>s.Contains("CLIN")),"neutral display and help");
        check(Companion.Command(new[]{"--flight-assist","cockpit"})=="cockpit","neutral command alias");
        check(DisplayFeed.Html.Contains("Classic")&&DisplayFeed.Html.Contains("Tactical")&&DisplayFeed.Html.Contains("Glass")&&DisplayFeed.Html.Contains("Minimal"),"all four themes embedded");
    }

    // Explicit, loopback-only browser smoke test with synthetic data. Never loaded by the application.
    internal static async Task Host()
    {
        string saved="[]";var access=new DisplayAccess(saved,v=>saved=v);var feed=new DisplayFeed();
        using var cert=DisplayAccess.Certificate(IPAddress.Loopback);
        var server=new DisplayServer(access,feed);
        string path=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
        var room=new CrewRoom(path,"Test",5);
        room.Join(new("Captain",Rules.Secret(),room.Issue(true)),out var user);
        var board=room.Poll(user,new(new())).Board!;
        server.Commander=(id,e)=>{
            var reply=room.Poll(user,new(new(),new("plan",Edit:e))).Board!;
            bool changed=reply.Plan!.Revision!=board.Plan!.Revision;
            board=reply;feed.CrewJson=CrewSource.Panel(board);
            return Task.FromResult(changed);
        };
        var pip=new PipPad();var sent=new List<string>();
        server.Pips=(id,req,ct)=>{
            lock(pip) return Task.FromResult(pip.Handle(id,req,"test-pilot",Environment.TickCount64,
                button=>PipKeyboard.Submit(button,()=>true,k=>false,events=>{
                    sent.Add(PipPad.Key(button));
                    return (uint)events.Length;
                })));
        };
        var deck=new Deck();
        deck.Configure("fixture",new[]{"v_power_set_on","v_power_set_off"},new());
        server.Control=(id,req)=>{
            lock(deck){
                if(id!=access.Devices.FirstOrDefault()?.Id)return Task.FromResult(new Deck.View("",Array.Empty<string>(),"Locked"));
                var view=deck.Accept(id,req,Environment.TickCount64,out var action);
                return Task.FromResult(action==null?view:view with{Message="TEST "+action});
            }
        };
        await server.Start(IPAddress.Loopback,0,cert);
        int port=new Uri(server.Origin).Port;
        Console.WriteLine(server.Origin);
        string phase="flight";
        using var timer=new System.Threading.Timer(_=>{
            var p=Volatile.Read(ref phase);if(p=="pause")return;
            var frame=Frame(p=="other"?"Carrack":"Asgard");
            frame.Actor.State.Location=new(){Hierarchy={new LocationName{DisplayName="Riker Memorial"}}};
            frame.Actor.State.CrimeStat=3;
            if(p=="switches"||p=="scanner"){
                frame.Actor.State.OperatorMode=p=="scanner"?ActorOperatorMode.Scanning:ActorOperatorMode.Flight;
                frame.Vehicle.State.Flight.Settings=new(){IfcsSpeedLimiter=new(){Enabled=false,Active=false},IfcsGSafe=new(){Enabled=false,Active=false}};
            }
            frame.Actor.State.TrackedContract=new(){Revision=1,Details=new(){Title="Testauftrag",CurrentObjective=new(){Text="Fracht 3/5"}}};
            if(p=="gunner"){
                frame.Actor.State.CrewRole=ActorCrewRole.Gunner;
                frame.Actor.Vitals=new(){HeartRate=81,BodyTemperature=new(){Current=36.8f}};
            }
            if(p=="eva")frame.Actor.State.Locomotion=ActorLocomotionState.OnFoot;
            feed.Put(p switch{"landing"=>S(2,3),"quantum"=>S(2,3,4),"combat"=>S(3),"mining"=>S(7),"salvage"=>S(11),_=>S()},frame);
            feed.Update(137,1234567,87654321,meter:p switch{
                "meter"=>new(System.Diagnostics.Stopwatch.GetTimestamp(),new(2,3,8)),
                "change"=>new(System.Diagnostics.Stopwatch.GetTimestamp(),new(1,4,8)),
                "blocked"=>new(System.Diagnostics.Stopwatch.GetTimestamp(),new(1,null,8)),
                "missing"=>new(System.Diagnostics.Stopwatch.GetTimestamp(),null),
                _=>null},guide:p=="hangar"
                ?HangarAssist.Build(new HangarOptions(Funnel:true),1,184,1,new Aim(-12,5,500)):
                p=="descent"?HangarAssist.Build(new(),1,12,3,null) with{Mode="LANDEANFLUG",Cue="Suche Hangarschrift",LandingHint="Aufsetztendenz · normal"}:
                p is "optical" or "lost"?HangarAssist.Build(new(),1,184,1,
                    p=="optical"?new Aim(12,-5,null):null,optical:true):null);
        },null,0,50);
        try{
            while(Console.ReadLine() is string line&&line!="stop")
            {
                if(line=="sdk45"){lock(deck)deck.Configure("sdk45",Deck.Known.Values.ToArray(),new());Console.WriteLine("OK");continue;}
                if(line=="plan:enable"){feed.CrewJson=CrewSource.Panel(board);feed.Permit(access.Devices.First().Id,true);Console.WriteLine("OK");continue;}
                if(line=="plan:disable"){feed.RevokePlans();Console.WriteLine("OK");continue;}
                if(line=="plan:off"){feed.RevokePlans();feed.CrewJson=null;Console.WriteLine("OK");continue;}
                if(line=="pip:history"){lock(pip)Console.WriteLine(JsonSerializer.Serialize(sent));continue;}
                if(line is "pip:allow" or "pip:off"){
                    lock(pip)pip.Permit(access.Devices.First().Id,line=="pip:allow");
                    Console.WriteLine("OK");continue;
                }
                if(line=="qr"){Console.WriteLine(Convert.ToBase64String(DisplayAccess.Qr(server.Origin+"/#join="+access.Invite(DateTimeOffset.UtcNow))));continue;}
                if(line=="status"){Console.WriteLine(JsonSerializer.Serialize(access.Devices.Select(x=>server.Fleet.Latest(x.Id))));continue;}
                if(line=="groups"){server.Fleet.Show(access.Devices[0].Id,"systems");server.Fleet.Show(access.Devices[1].Id,"landing");}
                else if(line=="release"){foreach(var item in access.Devices)server.Fleet.Show(item.Id,"");}
                else if(line=="copy"){if(!server.Fleet.Copy(access.Devices[0].Id,access.Devices[1].Id))throw new Exception();}
                else if(line.StartsWith("design:"))
                {
                    var id=access.Devices.First().Id;
                    var d=server.Designer.Read(id);
                    if(line=="design:state"){Console.WriteLine(DisplayDesigner.Wire(d));continue;}
                    if(line=="design:begin")server.Designer.Begin(id);
                    else if(line=="design:end")server.Designer.End(id,d!.Id);
                    else if(!server.Designer.Edit(id,d!.Id,JsonSerializer.Deserialize<JsonElement>(line.Split(':',3)[2]),line.StartsWith("design:commit:")))
                        throw new InvalidOperationException();
                }
                else if(line=="memory:reboot"){
                    await server.DisposeAsync();
                    access=new DisplayAccess(saved,v=>saved=v);
                    server=new DisplayServer(access,feed);
                    await server.Start(IPAddress.Loopback,port,cert);
                }
                else if(line.StartsWith("memory:"))access.Configure(access.Devices.First().Id,d=>line switch{
                    "memory:on"=>d with{Trusted=true,Reconnect=true,RestoreView=true,RememberDeck=true,RememberPips=true},
                    "memory:off"=>d with{Trusted=false},
                    "memory:manual"=>d with{Reconnect=false},
                    "memory:norestore"=>d with{RestoreView=false},
                    _=>throw new InvalidOperationException()
                });
                else if(line=="revoke")access.Revoke(access.Devices.First().Id);
                else if(line is "job:on" or "job:off")access.AllowMissions(access.Devices.First().Id,line=="job:on");
                else if(line is "nav:on" or "nav:off")access.AllowNavigation(access.Devices.First().Id,line=="nav:on");
                else if(line=="money")access.AllowMoney(access.Devices.First().Id,true);
                else if(line=="disable")await server.DisableAsync();
                else if(line=="enable"){server=new DisplayServer(access,feed);await server.Start(IPAddress.Loopback,port,cert);}
                else if(line=="restart")
                {
                    await server.DisposeAsync();await Task.Delay(350);
                    server=new DisplayServer(access,feed);await server.Start(IPAddress.Loopback,port,cert);
                }
                else Volatile.Write(ref phase,line);
                Console.WriteLine("OK");
            }
        }finally{await server.DisposeAsync();if(Directory.Exists(path))Directory.Delete(path,true);}
    }
}

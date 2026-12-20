using Clin.FlightAssist;
using System.Text.Json;
using System.Globalization;
using Sc.Game.Telemetry.V1;
static class OperationsTests
{
    public static void Run(string[] args,Action<bool,string> check)
    {
        var c=OpsConfig.Parse(OpsConfig.Write(new OpsConfig()));
        var hull=c.Select("ANVL_Asgard");
        check(c.Abläufe.Count>=25&&hull.Name=="Transport"&&c.Select("?").Name=="Standard","profile mapping and JSON");
        var p=new Preferences{Proximity=true,Missile=true};
        var r=new FlightRules{Config=c};
        var s=new FlightSample("Asgard","ANVL_Asgard",true,false,true,8,2,9,3,6,0);
        r.Evaluate(s with{Landed=true},p,0);
        check(r.Evaluate(s,p,1)==null&&r.Quiet,"safe takeoff");
        check(r.Evaluate(s with{Vertical=-20},p,2)?.Key=="pullup","PROX cannot mask pull up");
        check(r.Evaluate(s with{Radar=120,Vertical=-17},p,3)?.Key=="sink","sink overrides PROX");
        check(r.Evaluate(s with{Speed=110},p,4)?.Key=="proxHigh","fast approach still warned");
        check(r.Evaluate(s with{Radar=float.MaxValue,Vertical=0,Missile=6},p,5)?.Key=="missile","missile during station landing");
        r.Reset();c.Filter=false;
        check(r.Evaluate(s,p,0)?.Key=="proxHigh","filter opt out");
        c.Filter=true;r.Intent="Absetzen";
        check(r.Evaluate(s with{Gear=1,Vertical=0,Speed=1},p,1)?.Key!="proxHigh"&&r.Quiet,"controlled drop");
        var snap=new Snapshot(s,hull,8,1,1,"Abheben");
        var g=new Guide();var report=new List<string>();g.Report=report.Add;
        var proc=new Procedure{Schritte=new(){new(){Ziel=Goal.FahrwerkAus},new(){Ziel=Goal.TürenZu}}};
        check(g.Start(proc,snap,0,false)&&!g.Start(proc,snap,0,false),"single procedure lock");
        g.Tick(snap,1);check(g.Index==1&&report[^1].EndsWith("Bestätigt"),"telemetry confirms gear");
        g.Tick(snap,2);g.Tick(snap,3,true);check(report[^1].Contains("Angenommen"),"manual never confirms telemetry");
        g.Stop();g.Start(proc,snap,0,false);g.Tick(null,1);check(g.Plan==null,"disconnect aborts");
        g.Start(proc,snap,0,false);g.Tick(snap,100);check(g.Plan==null,"step timeout");
        check(!snap.Check(Guard.SichereÜbergabe)&&!snap.Check(Guard.ÜberMindesthöhe),"guard limits");
        var prior=OpsConfig.Parse("""{"DauerAnsagen":true,"RestzeitAnsagen":false,"FlugzeitAnsagen":true,"Sekunden":"45,20"}""");
        check(prior.QuantumZeitansagen&&prior.DauerAnsagen&&!prior.RestzeitAnsagen&&prior.FlugzeitAnsagen&&prior.Sekunden=="45,20","0.5.6 selections preserved");
        var quiet=new OpsConfig{QuantumZeitansagen=false,EntfernungAnsagen=true,Kilometer="50"};
        var muted=new Travel();var calls=new List<string>();
        void Speak(string key,string value)=>calls.Add(key);
        muted.Feed(2,null,null,0,quiet,Speak);
        muted.Feed(4,70,60000,1,quiet,Speak);
        muted.Feed(4,58,49000,13,quiet,Speak);
        check(muted.View.Contains("Rest 00:00:58")&&muted.View.Contains("ETA ")&&muted.View.Contains("Flugzeit"),"ETA and time remain visible");
        muted.Feed(2,null,null,71,quiet,Speak);
        check(calls.SequenceEqual(new[]{"Distanz"})&&muted.View.Contains("00:01:10"),"only enabled distance spoken, final duration visible");
        calls.Clear();muted=new Travel();
        muted.Feed(4,45,null,0,quiet,Speak);
        check(calls.Count==0,"joining mid-flight stays silent");
        prior.QuantumZeitansagen=true;prior=OpsConfig.Parse(OpsConfig.Write(prior));
        muted=new Travel();muted.Feed(4,50,null,0,prior,Speak);muted.Feed(4,19,null,31,prior,Speak);
        check(calls.Count==0,"mid-flight uses remaining time preference");
        muted=new Travel();muted.Feed(2,null,null,0,prior,Speak);muted.Feed(4,50,null,1,prior,Speak);
        muted.Feed(4,19,null,32,prior,Speak);muted.Feed(2,null,null,51,prior,Speak);
        check(calls.SequenceEqual(new[]{"Reisedauer","Flugzeit"}),"re-enable respects individual switches after restart");
        c.QuantumZeitansagen=c.RestzeitAnsagen=true;
        var trip=new Travel();var messages=new List<string>();
        void Feed(int state,double? t,double now)=>trip.Feed(state,t,null,now,c,(k,v)=>messages.Add(k));
        Feed(2,null,0);Feed(4,70,1);Feed(4,59,12);Feed(4,61,13);Feed(4,58,14);Feed(2,null,15);
        check(messages.Count(x=>x=="Restzeit")==1&&trip.View.Contains("unbestätigt"),"ETA hysteresis and premature stop");
        var m=new MonitorData();var data=TelemetryStreamResponse.Parser.ParseJson("""
        {"actor":{"state":{"playerName":"test","uecBalance":"100","trackedContract":{"details":{"title":"Auftrag","objectivesCompleted":1,"objectivesTotal":1}}}}}
        """);
        var events=new List<JournalRow>();m.Add=events.Add;c.Finanzen=true;
        var pilot=snap with{Flight=s with{Data=new Systems(Pilot:true)}};
        m.Say=(key,val)=>messages.Add(key);
        m.Feed(data,pilot,0,c);m.Feed(data,pilot,1,c);
        data.Actor.State.TrackedContract=null;data.Actor.State.UecBalance=110;
        m.Feed(data,pilot with{Doors=2},2,c);m.Feed(data,pilot with{Doors=2},3,c);
        check(events.Count==2&&events[^1].Wert==10&&m.Mission==""&&messages.Count(k=>k=="Türen")==1,"door transition, mission disappears, stable balance");
        var path=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".log");
        try
        {
            var tail=new LogReader();string line="<2026-12-19T18:35:12.667Z> [Notice] <SHUDEvent_OnNotification> Added notification \"Hangaranfrage genehmigt: \" [77] to queue.";
            File.WriteAllText(path,line+"\n");check(tail.Read(path).Count==0,"ignore old log");
            File.AppendAllText(path,line);check(tail.Read(path).Count==0,"buffer partial line");
            File.AppendAllText(path,"\n");check(tail.Read(path).Count==1&&tail.Read(path).Count==0,"one grant");
            File.WriteAllText(path,"ATC\n"+line+"\n");check(tail.Read(path).Count==1,"rotation and no ATC inference");
        }finally{File.Delete(path);}
        c.Enabled=false; r.Reset();
        check(r.Evaluate(s,p,0)?.Key=="proxHigh","master off restores raw warning");
        c.Enabled=true;
        var bad=OpsConfig.Parse(OpsConfig.Write(c));bad.Abläufe[0].Taste=bad.Abbrechen;
        bool rejected=false;try{bad.Validate();}catch(InvalidDataException){rejected=true;}
        check(rejected,"duplicate emergency binding rejected");
        g.Start(proc,snap,0,false);g.Tick(snap with{Flight=s with{ShipClass="other"}},1);
        check(g.Plan==null,"ship switch aborts procedure");
        g.Start(proc,snap,0,false);g.Tick(snap with{Flight=s with{Menu=true}},1);
        check(g.Plan==null,"menu interrupts live guide");
        g.Start(proc,null,0,true);g.Tick(null,1);check(g.Index==0&&g.Test,"dry run waits for pilot");
        g.Stop();g.Tick(snap,2,true);check(g.Plan==null,"abort discards next step");
        check(!snap.Check(Guard.SichereÜbergabe)&&!(snap with{Height=null,Flight=s with{Speed=0}}).Check(Guard.SichereÜbergabe),"unknown height blocks airborne ramp");
        var missing=snap with{Hull=new Hull{VTOL=Capability.Nein}};
        check(missing.Unsupported(new Step{Ziel=Goal.VTOLAn}),"unsupported VTOL skipped");
        check(c.Abläufe.SelectMany(x=>x.Schritte).Count(x=>x.Rampe&&x.Wenn==Guard.SichereÜbergabe)==4,"ramp guards in all transport procedures");
        foreach(var file in args)
        {
            if(file.EndsWith(".log")){check(File.ReadLines(file).Count(LogReader.Granted)==1,"one real hangar grant");continue;}
            if(!file.EndsWith(".jsonl"))continue;
            int frames=0,prox=0,before=0,after=0,missions=0;
            var defaultTrip=new Travel();var defaultConfig=new OpsConfig();int voiceCount=0,visibleTime=0;
            var balances=new BalanceTracker();decimal delta=0;var raw=new FlightRules();r=new FlightRules{Config=c};trip=new Travel();messages.Clear();
            foreach(var line in File.ReadLines(file))
            {
                using var doc=JsonDocument.Parse(line);var root=doc.RootElement;
                if(root.GetProperty("Kind").GetString()!="FRAME")continue;
                frames++;
                double at=root.GetProperty("Time").GetDateTimeOffset().ToUnixTimeMilliseconds()/1000d;
                var fields=root.GetProperty("Fields");
                string Get(string k)=>fields.TryGetProperty(k,out var val)?val.ToString():"";
                if(Get("actor.state.tracked_contract.details.title")!="")missions++;
                if(long.TryParse(Get("actor.state.uec_balance"),out var cash))
                    delta+=balances.Feed("anonymous",cash,at,DateTimeOffset.UnixEpoch,"","")?.Delta??0;
                string V(string k)=>Get("vehicle.state."+k);
                double N(string k)=>double.TryParse(V(k),NumberStyles.Float,CultureInfo.InvariantCulture,out var num)?num:double.NaN;
                int q=V("quantum_travel.state") switch{"Traveling"=>4,""=>0,_=>2};
                defaultTrip.Feed(q,N("quantum_travel.eta_seconds"),N("quantum_travel.remaining_distance_m"),at,defaultConfig,(k,v)=>voiceCount++);
                if(q==4&&defaultTrip.View.Contains("Rest ")&&defaultTrip.View.Contains("ETA "))visibleTime++;
                trip.Feed(q,N("quantum_travel.eta_seconds"),N("quantum_travel.remaining_distance_m"),at,c,(k,v)=>messages.Add(k));
                var frame=new FlightSample(V("name"),V("class_name"),Get("actor.state.crew_role")=="Pilot"&&q!=4,V("flight.state.is_landed")=="True",true,
                    N("flight.instruments.radar_altitude"),N("flight.instruments.vertical_speed_indicator"),N("flight.instruments.speed"),
                    V("flight.state.gear") switch{"Deployed"=>3,"Retracting"=>4,"Deploying"=>2,_=>1},V("annunciators.prox") switch{"MinorOn"=>4,"MajorOn"=>6,_=>0},0);
                if(frame.Proximity>0)prox++;
                if(raw.Evaluate(frame,p,at)?.Key is "prox" or "proxHigh")before++;
                if(r.Evaluate(frame,p,at)?.Key is "prox" or "proxHigh")after++;
            }
            Console.WriteLine($"Frames {frames}, PROX {prox}, raw {before}, filtered {after}, mission frames {missions}, delta {delta}");
            if(visibleTime>0)Console.WriteLine($"Quantum replay: {visibleTime} frames with ETA, {voiceCount} default calls");
            if(messages.Contains("Reisedauer"))check(visibleTime>0&&voiceCount==1,"recorded flight default once with visible ETA");
            if(messages.Contains("Reisedauer"))check(before>0&&after==0&&messages.Count(k=>k=="Reisedauer")==1&&messages.Count(k=>k=="Restzeit")==3,"Asgard replay and QT");
            else check(before>0&&after==0&&missions>0,"recorded mission fields");
        }
    }
}

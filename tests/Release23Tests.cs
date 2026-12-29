using Clin.FlightAssist;
using System.Text.Json;
internal static class Release23Tests
{
    internal static void Run(Action<bool,string> check)
    {
        static FlightSample F(double v=-1,int gear=3,bool land=false)=>new("Asgard","ANVL_Asgard",true,land,true,18,v,2,gear,0,0,
            Data:new Systems(Pilot:true,ShieldPower:true,Shield:.9,Reserve:.9,Oxygen:.97,Air:true));
        var shield=new Announcement("shield50","","",1);
        var missile=new Announcement("missile","","",4);
        var pull=new Announcement("pullup","","",4);
        var pending=new[]{(shield,1d),(missile,3d),(pull,2d)};
        check(SignalOrder.Due(pending,.5)==null&&SignalOrder.Due(pending,1)==shield,"only due tones");
        check(SignalOrder.Due(pending,4)==pull&&SignalOrder.Due(pending.Reverse(),4)==pull,"rank then longest wait breaks tie");
        check(SignalOrder.CurrentShield("shield25",.25)&&!SignalOrder.CurrentShield("shield50",.25),"only current shield warning repeats");
        check(SignalOrder.CurrentShield("shield0",0)&&!SignalOrder.CurrentShield("shield25",0)&&!SignalOrder.CurrentShield("shield0",null),"empty shield distinct from absent");
        var samples=new List<byte[]>();var names=new HashSet<string>();
        foreach(var t in Signal.Bank)
        {
            var pcm=t.Render(new());
            check(t.Valid()&&pcm.Length>100&&pcm.Length%2==0&&pcm.Any(x=>x!=0)&&!samples.Any(x=>x.SequenceEqual(pcm))&&names.Add(t.Name),"unique PCM "+t.Name);
            samples.Add(pcm);
        }
        check(samples.Count==40,"forty factory alerts");
        var sig=Signal.Bank[0];
        check(sig.Render(new(Volume:0)).All(x=>x==0),"gain zero");
        check(sig.Render(new(Pitch:12)).Length==samples[0].Length&&!sig.Render(new(Pitch:12)).SequenceEqual(samples[0]),"pitch independent of length");
        check(sig.Render(new(Speed:150)).Length<samples[0].Length,"speed shorter");
        check(sig.Render(new(Repeat:2,Interval:100)).Length==2*samples[0].Length+4410,"repeat with exact spacing");
        var clip=sig with{Clip=samples[0]};
        var b=new AlertBook{Own=new(){clip},Stars=new(){40},Routes=new(){{"missile",new(Tone:40,Loop:true)}}};
        var c=AlertBook.Parse(JsonSerializer.Serialize(b));
        check(c.Stars.Contains(40)&&c.Sound(40).Render(c.Routes["missile"]).Any(x=>x!=0),"PCM import round trip and favourite");
        check(Signal.Combine(samples[0],samples[1],22050,new(Delay:100)).Length==samples[0].Length+samples[1].Length+4410,"speech gap");
        void Invalid(AlertBook book,string name){try{AlertBook.Parse(JsonSerializer.Serialize(book));}catch(InvalidDataException){check(true,name);return;}check(false,name);}
        b.Routes["missile"]=new(Tone:41);Invalid(b,"unknown clip rejected");
        b.Routes["missile"]=new(Pitch:13);Invalid(b,"invalid pitch");
        b.Routes["missile"]=new(Tone:40,Speed:50,Repeat:6);b.Own[0]=sig with{Count=6,Ms=1200};Invalid(b,"long sequence rejected");
        var adaptive=new AlertBook{Adaptive=new(){{"landing",1},{"combat",2},{"quantum",1}}};
        check(!adaptive.Allow(new("ops.Mission","","",1),F())&&adaptive.Allow(Personal.Landing[0],F()),"approach focus");
        var combat=F(gear:1) with{Data=new Systems(Pilot:true,Mode:3)};
        check(!adaptive.Allow(new("scan","","",1),combat)&&adaptive.Allow(new("missile","","",4),combat),"combat retains critical");
        check(adaptive.Allow(new("ops.Reisedauer","","",1),combat with{Data=new Systems(Pilot:true,Quantum:4)}),"quantum keeps ETA");
        var stages=new SignalStages();
        Announcement[] Phase(double value,double seconds)=>stages.Feed(F() with{Data=F().Data! with{Shield=value}},seconds).ToArray();
        check(!Phase(1,1).Any(),"safe start");
        check(Phase(.5,2).Single().Key=="stage.0.50","stage 50");
        check(!Phase(.51,3).Any()&&!Phase(.5,4).Any(),"stage hysteresis");
        check(Phase(.05,5).Single().Key=="stage.0.5"&&stages.Current("stage.0.5"),"skip stale stages");
        check(Phase(0,6).Single().Key=="stage.0.0"&&!stages.Current("stage.0.5"),"zero active");
        check(!Phase(.95,7).Any()&&!stages.Current("stage.0.0"),"recovery cancels loop");
        check(!stages.Feed(F() with{Data=F().Data! with{Shield=0,Master=1}},8).Any(),"NAV suppresses shield alert");
        check(!stages.Feed(F() with{Data=F().Data! with{Oxygen=0}},9).Any(),"one oxygen outlier ignored");
        var empty=F() with{Data=F().Data! with{Fuel=0}};
        check(!stages.Feed(empty,10).Any()&&!stages.Feed(empty,12).Any(),"empty tank transient held");
        check(stages.Feed(empty,12.6).Single().Key=="stage.4.0","persistent empty tank confirmed");
        var review=new FlightReview();
        Approach? Push(FlightSample s,double time,params Announcement[] calls)=>review.Feed(s,time,calls);
        check(Push(F(land:true),0)==null,"no startup landing");
        Push(F(gear:1),1);Push(F(),2,new Announcement("missile","","",4));
        for(int i=1;i<=9;i++)Push(F(),2+i*.1);
        var landing=Push(F(land:true),3);
        check(landing is {Grade:"Sanft",Sink:1,GearLead:1,Scatter:0}&&landing.Comment()!=null,"touchdown metrics and comment");
        check(Math.Abs(landing!.Horizontal!.Value-Math.Sqrt(3))<.001,"horizontal estimate");
        check(Push(F(land:true),3.2)==null,"no repeat on ground");
        Push(F(),4);check(Push(F(land:true),5)?.Grade=="Unvollständig","stale touchdown incomplete");
        Push(F(),6);check(Push(F(land:true),9)==null,"gap never infers touchdown");
        Push(F(),9.2);Push(F() with{Data=new Systems(Pilot:true,Quantum:4)},9.3);
        review.Transfer(500);review.Transfer(-200);
        check(review.Snapshot() is {Jumps:1,Warnings:1,Landings:2,Income:500,Expenses:200},"session summary");
        review.ForgetMoney();check(review.Snapshot().Income==null,"opt out removes totals");
        check(review.End()!=null&&review.End()==null,"session ends once");
        review.Trim(611);check(review.Points().Length==0,"rolling ten minutes");
        Push(F(1) with{NearPlanet=false},620);
        check(review.Points().Last().Radar==18,"independent radar in replay");
        check(Push(F(land:true),620.1) is {Grade:"Unvollständig",Sink:null} climb&&climb.Comment()==null,"no soft landing after climb");
        Push(F(),621);check(Push(F(land:true),621)?.Sink==null,"simultaneous samples not graded");
        Push(F(gear:1,land:true),622);Push(F(land:true),623);Push(F(),624);
        check(Push(F(land:true),624.2)?.GearLead==null,"ground gear change excluded");
        var history=review.Points();
        check(FlightReview.PlaybackIndex(history,0,620.9)==1,"replay waits during time gap");
        check(FlightReview.PlaybackIndex(history,1,624.3)==history.Length-1,"delayed tick catches up");
        var fleet=new DisplayFleet();
        var tile=new DisplayFleet.Tile("radar","d",0,0,0,1,1);
        var status=new DisplayFleet.Overview(390,830,"Stabil","landing","classic",new[]{tile});
        check(fleet.Report("a",status)&&fleet.Report("b",status),"layout status");
        check(!fleet.Report("a",status with{tiles=new[]{tile with{id="unknown"}}}),"unknown tile blocked");
        check(fleet.Copy("a","b")&&fleet.Read("b")!.tiles![0].id=="radar"&&fleet.Read("a")==null,"one target only");
        fleet.Show("a","flight");check(fleet.Read("a")!.page=="flight"&&!fleet.Copy("a","a"),"independent page selection");
        fleet.Clear();check(fleet.Latest("a")==null&&fleet.Read("b")==null,"display master clears preview state");
        var group=new CockpitGroups{Groups=new(){{"salvage",new(){{"phone","systems"},{"tablet","salvage"}}}}};
        var copy=CockpitGroups.Parse(JsonSerializer.Serialize(group));
        check(copy.Page("salvage","phone")=="systems"&&copy.Page("salvage","tablet")=="salvage"&&copy.Page("combat","phone")=="","independent profiles");
    }
    public static void Samples(string path)
    {
        var entries=Signal.Bank.Select(t=>{
            var pcm=t.Render(new());using var ms=new MemoryStream();using var w=new BinaryWriter(ms);
            w.Write("RIFF"u8);w.Write(pcm.Length+36);w.Write("WAVEfmt "u8);w.Write(16);w.Write((short)1);w.Write((short)1);
            w.Write(22050);w.Write(44100);w.Write((short)2);w.Write((short)16);w.Write("data"u8);w.Write(pcm.Length);w.Write(pcm);
            return new{t.Name,Audio=Convert.ToBase64String(ms.ToArray())};
        });
        File.WriteAllText(path,JsonSerializer.Serialize(entries));
    }
}

using Clin.FlightAssist;
using System.Text.Json;
static class Desktop23Tests
{
    internal static void Run(Action<bool,string> check)
    {
        void Reject(Action run,string label)
        {
            try{run();check(false,label);}catch(InvalidDataException){check(true,label);}
        }
        long now=1770000000000;
        var refinery=CountdownEntry.Create(28," Auftrag 1 ",2520,now);
        var second=CountdownEntry.Create(28,"Auftrag 2",3,now);
        var reminder=CountdownEntry.Create(23,"Treffen",1,now);
        var jobs=new[]{refinery,second,reminder};
        check(refinery.Label=="Auftrag 1"&&refinery.End==now+151200000,"42h refinery UTC");
        check(CountdownEntry.Display(jobs,28,now,1)=="Auftrag 2  00:03:00\n+ 1","compact next job");
        check(CountdownEntry.Display(jobs,28,now,10).EndsWith("42:00:00"),"long job visible");
        check(CountdownEntry.Display(jobs,23,now,3)=="—","no early reminder");
        check(reminder.Visible(reminder.End)&&reminder.Visible(reminder.End+29999)&&!reminder.Visible(reminder.End+30000),"reminder exact boundaries");
        check(CountdownEntry.Display(jobs,28,now+180000,10).StartsWith("Auftrag 2  Fertig"),"completed refinery");
        check(CountdownEntry.Display(jobs,22,now,3)=="—","no cross-category clocks");
        foreach(var n in new[]{-1,0,525601})Reject(()=>CountdownEntry.Create(28,"Job",n,now),"timer invalid minutes "+n);
        Reject(()=>CountdownEntry.Create(2,"Job",1,now),"invalid clock type");
        Reject(()=>CountdownEntry.Create(22,"Job\n1",1,now),"control character");
        var look=new HudLook(1,-500,150,1,.85,.2,"#897257",true,false,true,true,true,true,true,false,false,true,true,false,true,true,false,true,"Flug");
        var w=new WorkspaceOptions{Timers=jobs.ToList(),Automatic=true,TimerNotice=true,MissionPopup=true};
        w.Layouts["Crew"]=Enumerable.Range(1,36).Where(i=>i!=2).ToDictionary(i=>i,i=>look);
        w.Ships["Moth"]="Crew";
        var copy=WorkspaceOptions.Parse(JsonSerializer.Serialize(w));
        check(copy.Timers.SequenceEqual(jobs),"timer reload");
        check(copy.Layouts["Crew"][17]==look&&copy.Layouts["Crew"][18].X<0,"secondary screen coordinates and group");
        check(copy.Automatic&&copy.MissionPopup&&copy.TimerNotice&&copy.Ships["Moth"]=="Crew","automatic mapping reload");
        check(!new WorkspaceOptions().Automatic&&!new WorkspaceOptions().TimerNotice&&!new WorkspaceOptions().MissionPopup,"no implicit automations");
        check(!(look with{Text=1.1}).Valid()&&!(look with{Size=.4}).Valid()&&!(look with{Style=4}).Valid(),"invalid look ranges");
        w.Ships["Moth"]="missing";
        Reject(()=>WorkspaceOptions.Parse(JsonSerializer.Serialize(w)),"no orphan mapping");
        w.Ships.Clear();w.Layouts["Crew"].Remove(1);
        Reject(()=>WorkspaceOptions.Parse(JsonSerializer.Serialize(w)),"reject incomplete layout");
        w.Layouts.Clear();w.Timers.Add(second);
        Reject(()=>WorkspaceOptions.Parse(JsonSerializer.Serialize(w)),"reject duplicate timers");
        var limits=new Limits();
        check(FlightRules.DescentRisk(10,10,limits)==(true,false),"short time to impact");
        check(FlightRules.DescentRisk(100,20,limits)==(false,true),"sink without pull");
        check(FlightRules.DescentRisk(10,20,limits)==(true,true),"pull outranks sink");
        check(FlightRules.DescentRisk(30,10,limits)==(false,false),"exact pull boundary");
        check(FlightRules.DescentRisk(500,100,limits)==(false,false),"outside radar zone");
        check(FlightRules.DescentRisk(2,-40,limits)==(false,false),"climbing");
        check(FlightRules.DescentRisk(double.NaN,40,limits)==(false,false),"radar dropout");
        var original=Enumerable.Range(0,11025).SelectMany(i=>BitConverter.GetBytes((short)(12500*Math.Sin(i*.04)+4000*Math.Sin(i*2)))).ToArray();
        var neutral=original.ToArray();new ToneMix().Apply(neutral,22050);
        check(neutral.SequenceEqual(original),"neutral tone bit exact");
        foreach(var effect in new[]{new ToneMix(Bass:6),new ToneMix(Treble:-6),new ToneMix(Warmth:40),new ToneMix(Robot:80),new ToneMix(Radio:70)})
        {
            var a=original.ToArray();var b=original.ToArray();
            effect.Apply(a,22050);effect.Apply(b,22050);
            check(!a.SequenceEqual(original)&&a.SequenceEqual(b),"deterministic tone "+effect);
        }
        var silence=new byte[32000];new ToneMix(12,12,100,100,100).Apply(silence,16000);
        check(silence.All(v=>v==0),"no noise in silence");
        var route=new VoiceSelection(true,true,"de_DE-kerstin-medium","",95,88);
        var studio=new VoiceStudio{Profile=5,Tone=new(2,-3,40,5,8),Selection=route};
        var reload=VoiceStudio.Parse(studio.Json());
        check(reload.Tone==studio.Tone&&reload.Selection==route,"voice, language and mix round trip");
        check(VoiceStudio.Parse("""{"Profile":4}""").Tone==new ToneMix(),"T2.2 mix compatible");
        check(!(route with{Model="../test"}).Valid()&&!(route with{Speed=200}).Valid(),"no path or bad rate");
        Reject(()=>VoiceStudio.Parse("""{"Tone":{"Robot":101}}"""),"invalid effect");
        Reject(()=>VoiceStudio.Parse("""{"Selection":{"Piper":true,"Model":"","WindowsName":"","Speed":95,"Volume":100}}"""),"missing model");
    }
}

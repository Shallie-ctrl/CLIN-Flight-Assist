using Clin.FlightAssist;
static class StudioTests
{
    public static void Run(Action<bool,string> check)
    {
        var c=OpsConfig.Parse("""{"DauerAnsagen":true,"RestzeitAnsagen":true,"FlugzeitAnsagen":true}""");
        check(c.QuantumZeitansagen&&c.DauerAnsagen&&!c.RestzeitAnsagen&&!c.FlugzeitAnsagen,"legacy defaults become start only");
        check(!OpsConfig.Parse("""{"QuantumZeitansagen":false}""").QuantumZeitansagen,"saved mute respected");
        var trip=new Travel();var output=new List<string>();
        void Feed(int q,double? eta,double t)=>trip.Feed(q,eta,null,t,c,(k,v)=>output.Add(k+" "+v));
        Feed(4,23,0);Feed(2,null,23);
        check(output.Count==0,"joining mid-flight has no start time");
        Feed(4,double.NaN,24);Feed(4,0,25);Feed(4,137,26);Feed(4,59,104);Feed(2,null,163);
        check(output.SequenceEqual(new[]{"Reisedauer 137"}),"first valid ETA once and no time on exit");
        Feed(4,null,170);Feed(4,21,181);
        check(output.Count==1,"discard late ETA");
        var a=VoiceStudio.TimeCall("Reisedauer",137);
        check(VoicePolicy.Rank(a)<VoicePolicy.Rank(Cue.ById["jump"].Call()),"jump precedes duration");
        check(!VoicePolicy.MayStart(0,true,1,100,0,.3)&&!VoicePolicy.MayStart(0,false,0,1.29,1,.3)&&VoicePolicy.MayStart(0,false,0,1.31,1,.3),"playback completion plus pause");
        check(VoicePolicy.MayStart(6,true,0,1,1,2),"danger preempts ETA");
        check(VoiceStudio.Duration(3661,false)=="1 hour 1 minute 1 second"&&VoiceStudio.Duration(3661,true)=="1 Stunde 1 Minute 1 Sekunde","singular units");
        check(a.English=="Estimated travel time 2 minutes 17 seconds."&&a.German.EndsWith("2 Minuten 17 Sekunden."),"localized template");
        var v=new VoiceStudio();
        foreach(bool de in new[]{true,false})
        {
            var sound=v.Sound(a,de?a.German:a.English,de,"free:");
            check(sound.StartsWith("ipa:")&&!sound.Any(char.IsDigit)&&!sound.Contains('{'),"offline dynamic IPA "+de);
        }
        check(VoiceStudio.TimeCall("Reisedauer",60,"ETA {0}").English=="ETA 1 minute","legacy placeholder");
        v.Dictionary="CLIN=Klinn\nKlinn=K\nC.L=See ell";
        check(v.Rewrite("clin CLINIC C.L")=="Klinn CLINIC See ell","whole words literal nonrecursive");
        v.Edits["en/ops.Reisedauer"]=new("CLIN {duration}","kliːn {duration}",90,-1,500,65);
        var saved=VoiceStudio.Parse(v.Json());
        check(saved.Phrase(a,a.English,false)=="Klinn 2 minutes 17 seconds"&&saved.Get(a.Key,false).Gain==65,"profile persistence and dictionary");
        check(saved.Sound(a,"",false,"").StartsWith("ipa:kliːn tˈuː"),"custom IPA with time");
        bool rejected=false;
        try{VoiceStudio.Parse("""{"Dictionary":"broken"}""");}catch(InvalidDataException){rejected=true;}
        check(rejected,"invalid profile rejected");
        var pcm=new byte[6000];pcm[1]=100;
        var copy=pcm.ToArray();v.Process(copy,22050);
        check(copy.SequenceEqual(pcm),"original PCM untouched");
        for(int p=1;p<=6;p++){v.Profile=p;copy=pcm.ToArray();v.Process(copy,22050);check(!copy.SequenceEqual(pcm),"sound profile "+p);}
    }
}

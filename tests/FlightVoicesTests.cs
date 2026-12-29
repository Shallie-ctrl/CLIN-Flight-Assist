using Clin.FlightAssist;
using System.Text.Json;

internal static class FlightVoicesTests
{
    internal static void Run(Action<bool,string> check)
    {
        var settings=new FlightVoices(true,true);
        var studio=new VoiceStudio();
        var personal=new Personal();
        var gear=Companion.Calls.Single(c=>c.Key=="geardown");
        var atc=FlightVoices.Atc;
        check(!new FlightVoices().CanPlay(gear,gear.English,false,personal,studio)&&
              !FlightVoices.Parse("{}").MaleAtc,"no automatic voice switch on update");
        check(FlightVoices.Parse(JsonSerializer.Serialize(settings))==settings,"voice switches round trip");
        check(Companion.Parse("""{"UseClips":true,"VoiceAttack":true,"Clips":{}}""").VoiceAttack,"legacy companion still readable");
        check(FlightVoices.AegisNames.Count==9,"only confirmed Aegis events");
        foreach(var key in FlightVoices.AegisNames.Keys)
        {
            var a=Companion.Calls.Single(x=>x.Key==key);
            check(settings.CanPlay(a,a.English,false,personal,studio)&&settings.CanPlay(a,a.German,true,personal,studio),"Aegis opt-in "+key);
        }
        check(!settings.CanPlay(gear with{Priority=4},gear.English,false,personal,studio)&&
            !settings.CanPlay(gear with{Seconds=2},gear.English,false,personal,studio)&&
            !settings.CanPlay(gear with{Balance=1},gear.English,false,personal,studio)&&
            !settings.CanPlay(gear with{Movement=1},gear.English,false,personal,studio),"dynamic and critical calls protected");
        check(!settings.CanPlay(gear,"custom",false,personal,studio),"preserve personalized text");
        personal.Ipa["geardown"]="abc";
        check(!settings.CanPlay(gear,gear.English,false,personal,studio),"preserve English IPA");
        studio.Edits["de/geardown"]=new(Ipa:"test");
        check(!settings.CanPlay(gear,gear.German,true,personal,studio),"preserve studio IPA");
        check(new FlightVoices(false,true).CanPlay(atc,atc.German,true,personal,studio)&&
             !new FlightVoices(true,false).CanPlay(atc,atc.English,false,personal,studio),"ATC independent of cockpit");
        check(!settings.CanPlay(atc,"Landebahn 2",true,personal,studio),"no invented ATC value");
        var own=new Companion{UseClips=true};
        own.Clips[atc.Key]=Path.GetFullPath("test.wav");
        check(Companion.Parse(JsonSerializer.Serialize(own)).Get(atc)==own.Clips[atc.Key],"personal hangar recording");
        foreach(var de in new[]{true,false})
            check(SpeechRoute.Resolve(atc,de?atc.German:atc.English,de,studio,personal,"").StartsWith("ipa:"),"ATC without eSpeak "+de);
        string dir=Directory.CreateTempSubdirectory("CLIN16").FullName;
        try
        {
            foreach(var name in FlightVoices.AegisNames.Values.Append("FlightReady").Append("LaunchComplete").Append("SystemsGreen").Append("SystemsOffline"))
                File.WriteAllBytes(Path.Combine(dir,name+".mp3"),Array.Empty<byte>());
            var map=FlightVoices.Discover(dir);
            check(map.Count==9&&map["shieldOn"].EndsWith("SheildOnline.mp3"),"exclude other statements and recognize source spelling");
            check(FlightVoices.MatchName(Path.Combine(dir,"ShieldOFFLINE.WAV"))=="shieldOff"&&
                FlightVoices.MatchName(Path.Combine(dir,"GearDown.exe"))==null,"case and type validation");
            File.WriteAllText(Path.Combine(dir,"GearDown.wav"),"");
            try{FlightVoices.Discover(dir);check(false,"duplicate");}
            catch(InvalidDataException){check(true,"ambiguous clips rejected");}
        }
        finally{Directory.Delete(dir,true);}
        var pull=Personal.Landing.Single(x=>x.Key=="pullup");
        personal.Ipa[pull.Key]="pʊl";
        studio.Profile=5;
        check(studio.Tempo(100,0)==95&&SpeechRoute.Resolve(pull,pull.English,false,studio,personal,"model")=="ipa:pʊl","alternate speed respects personal alert IPA");
        studio.Edits["en/pullup"]=new(Ipa:"aː",Speed:110);
        check(SpeechRoute.Resolve(pull,pull.English,false,studio,personal,"model")=="ipa:aː","studio override wins in warning preparation");
        var boost=new BoostStep(15,true,"Boost 15%","Boost 15%").Call();
        check(SpeechRoute.Resolve(boost,boost.German,true,studio,personal,"")==BoostStep.Sound("Boost 15%",true),"boost cache and live route agree");
        var vtol=Cue.ById["vtolOn"].Call();
        check(SpeechRoute.Resolve(vtol,vtol.English,false,studio,personal,"en_US-hfc_female-medium")=="ipa:ˈviːtɑːl ɛnˈeɪɪbəld.","accepted HFC preserved");
        check(GermanSpeech.For("1 Meter")=="ˈaɪn mˈeːtɐ."&&GermanSpeech.For("1")=="ˈaɪns.","German singular vs countdown");
        var rules=new SystemRules();
        var prefs=new Preferences();
        var frame=new Systems(Pilot:true,Power:true,Master:2,ShieldPower:true,Weapons:true);
        rules.Evaluate(frame,prefs,0);
        check(rules.Current("shieldOn")&&rules.Current("weaponOn")&&!rules.Current("shieldOff"),"match actual powered state");
        rules.Evaluate(frame with{ShieldPower=false,Weapons=false},prefs,1);
        check(!rules.Current("shieldOn")&&!rules.Current("weaponOn")&&rules.Current("shieldOff")&&rules.Current("weaponOff"),"discard outdated system calls");
        rules.Evaluate(frame with{ShieldPower=null,Weapons=null},prefs,2);
        check(!rules.Current("shieldOff")&&!rules.Current("weaponOff"),"unknown never implies offline");
        var speech=new byte[]{3,7,9,10};
        var combined=BoostAudio.Prefix(new byte[88200],speech,96000);
        check(combined.Length==(192000+6000)*2+speech.Length&&combined.TakeLast(4).SequenceEqual(speech),"2s tone + 48 kHz at +12 semitones");
    }
}

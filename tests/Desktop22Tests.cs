using Clin.FlightAssist;
using System.Text.Json;
static class Desktop22Tests
{
    internal static void Run(Action<bool,string> check)
    {
        check(Shortcut.ValidSet(Shortcut.Defaults()),"legacy key defaults");
        check(Shortcut.ValidSet(new[]{0,0,0,0}),"all shortcuts off");
        check(!Shortcut.ValidSet(new[]{0,0,65,65}),"duplicate hotkeys");
        check(!Shortcut.ValidSet(new[]{0,0,65,123}),"F12 reserved");
        check(!Shortcut.ValidSet(null)&&!Shortcut.ValidSet(new int[5]),"bad settings shape");
        check(!Shortcut.Valid(16)&&!Shortcut.Valid(0x84D),"modifier only and Windows key blocked");
        check(JsonSerializer.Deserialize<Personal>("{}")!.Keys.SequenceEqual(Shortcut.Defaults()),"legacy settings");
        check(Pronunciation.For("Flight System On.").EndsWith("ɑːn."),"new startup phones");
        check(!Companion.Parse("""{"Aurora":true,"VoiceAttack":true}""").UseClips,"legacy clips disabled until selected");
        check(Companion.Parse("""{"VoiceAttack":true}""").VoiceAttack,"local command option retained");
        check(Audition.Set.Length==8&&Audition.Set.Select(a=>a.En).Distinct().Count()==8,"eight test pairs");
        foreach(var a in Audition.Set)
        {
            check(a.De.Length>0&&a.En.Length>0&&a.EnglishPhones.Length>5&&a.GermanPhones.Length>5,"dual preview "+a.En);
        }
        var ship=VoiceStudio.Parse("""{"Profile":5}""");
        check(ship.Tempo(100,0)==95&&ship.Tempo(75,0)==75&&ship.Tempo(100,120)==120,"profile tempo and override");
        var ai=VoiceStudio.Parse("""{"Profile":6}""");
        check(ai.Tempo(100,0)==100,"assistant tempo");
        byte[] signal=Enumerable.Range(0,22050).SelectMany(i=>BitConverter.GetBytes((short)(9500*Math.Sin(i*.13)))).ToArray();
        var a1=signal.ToArray();var a2=signal.ToArray();ship.Process(a1,22050);ai.Process(a2,22050);
        check(!a1.SequenceEqual(a2)&&!a1.SequenceEqual(signal)&&!a2.SequenceEqual(signal),"new profiles distinct PCM");
        check(HudRules.Names.Length==36&&HudRules.Names.Skip(1).Distinct().Count()==35,"widget catalog");
        check(HudRules.Layouts.Count==6&&HudRules.Layouts.Values.All(ids=>ids.Distinct().Count()==ids.Length&&ids.All(n=>n is >=1 and <=36 and not 2)),"six built-in HUD sets exclude unsupported attitude");
        check(HudRules.Time(42*3600)=="42:00:00","refinery over 24 h");
        check(HudRules.Time(double.NaN)=="—","invalid duration");
        check(HudRules.Remaining(null,1000)=="—"&&HudRules.Remaining(0,1000)=="—","untimed mission");
        check(HudRules.Remaining(1001,1000)=="00:00:01"&&HudRules.Remaining(1000,2000)=="00:00:00","mission deadline rounding and expiry");
        var s=new FlightSample("Test","test",true,false,true,20,-1,50,3,3,3);
        check(HudRules.Threat(s,true,true)&&!HudRules.Threat(s,false,true),"quiet approach keeps missile alert");
        check(!HudRules.Threat(s with{Landed=true},true,false)&&!HudRules.Threat(null,false,false),"no landed or offline alerts");
        check(!HudRules.Threat(s with{Missile=2},true,false)&&HudRules.Threat(s,false,false),"annunciator thresholds");
    }
}

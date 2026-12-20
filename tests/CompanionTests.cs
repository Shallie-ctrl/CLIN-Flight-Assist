using Clin.FlightAssist;
using System.Text.Json;

internal static class CompanionTests
{
    internal static void Run(Action<bool,string> check)
    {
        foreach(string name in Companion.Commands)
            check(Companion.Command(new[]{"--clin",name})==name,"CLIN allows "+name);
        check(Companion.Commands.Distinct().Count()==8,"eight distinct CLIN commands");
        check(Companion.Command(new[]{"--clin","launch"})==null&&Companion.Command(new[]{"--clin","cockpit","extra"})==null&&Companion.Command(Array.Empty<string>())==null,"reject unknown and additional arguments");
        var c=new Companion();
        check(!c.VoiceAttack&&!c.UseClips,"companion opt-in");
        var a=Companion.Calls.First(x=>x.Key=="geardown");
        var path=Path.GetFullPath("Fahrwerk.WAV");
        c.Clips.Add(a.Key,path);
        check(c.Get(a)==null,"no recording when disabled");
        c.UseClips=true;
        check(c.Get(a)==path&&c.Get(a with{Key="gearup"})==null,"exact clip routing");
        check(c.Get(a with{Priority=4})==null&&c.Get(a with{Balance=5})==null&&c.Get(a with{Seconds=10})==null,"protected alerts and dynamic values");
        check(!Companion.Calls.Any(x=>VoicePolicy.Rank(x)>=4||x.Key is "jump" or "height"),"no critical or variable calls in editor");
        check(Companion.LocalClip(Path.ChangeExtension(path,"mp3"))&&!Companion.LocalClip("relative.wav")&&!Companion.LocalClip(@"\\host\share\demo.wav")&&!Companion.LocalClip(path+".exe"),"only local wave and mp3 paths");
        c.VoiceAttack=true;
        var copy=Companion.Parse(JsonSerializer.Serialize(c));
        check(copy.Get(a)==path&&copy.VoiceAttack,"clip mapping and opt-in round trip");
        c.Clips["height"]=path;
        try{Companion.Parse(JsonSerializer.Serialize(c));check(false,"bad mapping rejected");}catch(InvalidDataException){check(true,"bad mapping rejected");}
        check(Companion.Match("Uhr und Widgets","WIDGETS uhr")&&!Companion.Match("Uhr","Uhr quantum")&&Companion.Match("Test",""),"help search case keywords and empty");
        Console.WriteLine("Static recording targets: "+Companion.Calls.Length);
    }
}

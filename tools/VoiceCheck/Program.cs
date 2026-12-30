using Clin.FlightAssist;
using System.Buffers.Binary;

// Separate from the normal test suite. Only use trusted local Piper models.
if(args.Length!=2)throw new ArgumentException("VoiceCheck <model directory> <new output directory>");
var output=Path.GetFullPath(args[1]);
if(Directory.Exists(output))throw new IOException("Choose a new directory.");
Directory.CreateDirectory(output);
var files=Directory.GetFiles(args[0],"*.onnx").Order().ToArray();
if(files.Length==0)throw new FileNotFoundException("No models");
foreach(var file in files)
{
    var model=Path.GetFileNameWithoutExtension(file);
    bool de=model.StartsWith("de_");
    var cache=new PiperCache(output,100,Path.GetFullPath(file),de);
    var phrases=Audition.Set.Select(a=>"ipa:"+(de?a.GermanPhones:a.EnglishPhones))
        .Append(de?"100 Meter":"100 meters").Append(BoostStep.Sound("Boost 15 %",de))
        .Append(de?"Hochziehen":"Pull up").Distinct().ToArray();
    await cache.Prepare(phrases,CancellationToken.None);
    for(int i=0;i<phrases.Length;i++)
    {
        var wav=File.ReadAllBytes(cache.Find(phrases[i])!);
        var rate=BinaryPrimitives.ReadInt32LittleEndian(wav.AsSpan(24));
        if(rate is <8000 or >48000 || wav.Length<44+rate/5 ||
            BinaryPrimitives.ReadInt32LittleEndian(wav.AsSpan(40))!=wav.Length-44 ||
            !wav.Skip(44).Any(b=>b!=0))throw new InvalidDataException(model+" / "+i);
        File.WriteAllBytes(Path.Combine(output,$"{model}-{i:D2}.wav"),wav);
    }
    if(model is "de_DE-thorsten-high" or "en_US-john-medium")
    {
        var call=FlightVoices.Atc;
        var phrase=SpeechRoute.Resolve(call,de?call.German:call.English,de,new(),new(),model);
        var audio=await cache.Transient(phrase,CancellationToken.None);
        File.WriteAllBytes(Path.Combine(output,de?"ATC-Thorsten.wav":"ATC-John.wav"),audio);
    }
    // Exercise the same personalized transient route as preview and live audio.
    foreach(var name in new[]{"","Entrophie","Benni","Ax-42"})
    {
        var call=Greeting.Call(Greeting.First,name,"Asgard",true);
        var phrase=SpeechRoute.Resolve(call,de?call.German:call.English,de,new(),new(),model);
        var clip=await cache.Transient(phrase,CancellationToken.None);
        if(clip.Length<10000||!clip.Skip(44).Any(x=>x!=0)||cache.Find(phrase)!=null)
            throw new InvalidDataException("Personal greeting audio or cache");
        File.WriteAllBytes(Path.Combine(output,$"{model}-greeting-{name}.wav"),clip);
    }
    foreach(string id in CrewMessages.Events)
    {
        var call=CrewMessages.Call(id);
        var phrase=SpeechRoute.Resolve(call,de?call.German:call.English,de,new(),new(),model);
        var clip=await cache.Transient(phrase,CancellationToken.None);
        if(clip.Length<10000||!clip.Skip(44).Any(x=>x!=0))throw new InvalidDataException(id);
        Console.WriteLine($"PASS {model} Crew {id}");
    }
    Console.WriteLine($"PASS {model} {phrases.Length} WAV");
}

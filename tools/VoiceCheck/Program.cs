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
    Console.WriteLine($"PASS {model} {phrases.Length} WAV");
}

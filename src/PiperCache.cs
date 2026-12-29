using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using System.Threading;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Collections.Generic;

namespace Clin.FlightAssist;
internal sealed class PiperCache
{
    private static readonly string root=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,".."));
    private readonly string model;

    private readonly string cache;
    private readonly SemaphoreSlim mutex=new(1,1);
    public const string Greeting="Flight System On.";
    private readonly int tempo;
    public bool German {get;}
    public string Label=>Path.GetFileNameWithoutExtension(model);
    public static string Legacy()=>new[]{AppContext.BaseDirectory,root,@"C:\CLIN-Flight-Assist"}
        .Select(d=>Path.Combine(d,"Voices","HFC-Female","en_US-hfc_female-medium.onnx"))
        .FirstOrDefault(f=>File.Exists(f)&&File.Exists(f+".json"))??"";
    public PiperCache(string data,int speed,string path,bool german)
    {
        tempo=Math.Clamp(speed,75,135);German=german;model=path;
        cache=Path.Combine(data,"VoiceCache",tempo.ToString(),model==""?"missing":Name(model+File.GetLastWriteTimeUtc(model).Ticks+"-"+File.GetLastWriteTimeUtc(model+".json").Ticks)[..24]);
    }
    public string Problem=>model==""?"ONNX / JSON fehlt":"";
    private static string Name(string phrase)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(phrase)))+".wav";
    // Only invalidate the corrected German singular. Keep all other cached alerts.
    private string CacheName(string phrase)=>Name(German&&phrase=="1 Meter"?"v2:1 Meter":phrase);
    public string? Find(string phrase)
    {
        var path=Path.Combine(cache,CacheName(phrase));
        return File.Exists(path)?path:null;
    }
    public IEnumerable<string> Phrases(Preferences p)=>German?
        new[]{"Flugassistent bereit. Hundert Meter.","Warnung. Hochziehen."}.Concat(Personal.Landing.Where(a=>a.Key!="height").Select(a=>a.German)).Concat(Cue.All.Select(c=>c.De)).Concat(p.ActiveLevels().Select(n=>p.AltitudeText(n,true))).Concat(p.Levels().Where(n=>p.TakeoffHeights).Select(n=>n+" Meter")):new[]{
        Greeting,"Flight assist ready. One hundred meters.","Warning. Pull up.","Missile warning","Pull up","Sink rate",
        "Check landing gear","Warning!","Touchdown","Landing gear deployed","Landing gear retracted"
    }.Concat(Cue.All.Select(c=>c.En)).Concat(p.ActiveLevels().Select(n=>p.AltitudeText(n,false))).Concat(p.Levels().Where(n=>p.TakeoffHeights).Select(n=>n+(n==1?" meter":" meters")));
    public async Task Prepare(IEnumerable<string> phrases,CancellationToken cancel)
    {
        await mutex.WaitAsync(cancel);
        try
        {
            var missing=phrases.Distinct().Where(t=>Find(t)==null).ToArray();
            if(missing.Length==0)return;
            Directory.CreateDirectory(cache);
            await Task.Run(()=>Render(missing,cancel),cancel);
        }
        finally{mutex.Release();}
    }
    public async Task<byte[]> Transient(string phrase,CancellationToken cancel)
    {
        using var buffer=new MemoryStream();
        await mutex.WaitAsync(cancel);
        try{await Task.Run(()=>Render(new[]{phrase},cancel,buffer),cancel);}
        finally{mutex.Release();}
        return buffer.ToArray();
    }
    private void Render(string[] missing,CancellationToken cancel,MemoryStream? buffer=null)
    {
        if(new FileInfo(model).Length<1000000)throw new IOException("ONNX-Datei zu klein. Bitte Modell prüfen.");
        using var config=JsonDocument.Parse(File.ReadAllBytes(model+".json"));
        var doc=config.RootElement;
        var map=doc.GetProperty("phoneme_id_map").Deserialize<Dictionary<string,long[]>>()!;
        int rate=doc.GetProperty("audio").GetProperty("sample_rate").GetInt32();
        var inference=doc.GetProperty("inference");
        float[] scales=new[]{"noise_scale","length_scale","noise_w"}.Select(k=>inference.GetProperty(k).GetSingle()).ToArray();
        scales[1]*=100f/tempo;
        using var options=new SessionOptions{IntraOpNumThreads=2,InterOpNumThreads=1};
        using var session=new InferenceSession(model,options);
        foreach(var phrase in missing)
        {
            cancel.ThrowIfCancellationRequested();
            string inputText=phrase;
            if(phrase.StartsWith("free:",StringComparison.Ordinal))
            {
                var phones=GermanSpeech.ConvertText(phrase[5..],German);
                inputText="ipa:"+new string(phones.Where(ch=>map.ContainsKey(ch.ToString())).ToArray());
            }
            else if(German&&phrase!=Greeting&&!phrase.StartsWith("ipa:",StringComparison.Ordinal))
                inputText="ipa:"+(GermanSpeech.For(phrase)??throw new IOException(phrase));
            long[] ids=Pronunciation.Tokens(inputText,map);
            var input=new List<NamedOnnxValue>{
                NamedOnnxValue.CreateFromTensor("input",new DenseTensor<long>(ids,new[]{1,ids.Length})),
                NamedOnnxValue.CreateFromTensor("input_lengths",new DenseTensor<long>(new long[]{ids.Length},new[]{1})),
                NamedOnnxValue.CreateFromTensor("scales",new DenseTensor<float>(scales,new[]{3}))};
            if(session.InputMetadata.ContainsKey("sid"))
                input.Add(NamedOnnxValue.CreateFromTensor("sid",new DenseTensor<long>(new long[]{0},new[]{1})));
            using var result=session.Run(input);
            var samples=result.First().AsTensor<float>().ToArray();
            if(samples.Length<100||samples.Any(x=>!float.IsFinite(x)))throw new IOException("Ungültiges Sprachsignal");
            float peak=samples.Max(x=>Math.Abs(x));
            if(peak<0.00001f)throw new IOException("Stummes Sprachsignal");
            string dest=Path.Combine(cache,CacheName(phrase)),tmp=dest+Guid.NewGuid().ToString("N");
            try
            {
                using(var w=new BinaryWriter(buffer is null?File.Create(tmp):buffer,Encoding.UTF8,buffer!=null))
                {
                    w.Write("RIFF"u8);w.Write(36+samples.Length*2);w.Write("WAVEfmt "u8);w.Write(16);
                    w.Write((short)1);w.Write((short)1);w.Write(rate);w.Write(rate*2);w.Write((short)2);w.Write((short)16);
                    w.Write("data"u8);w.Write(samples.Length*2);
                    foreach(float sample in samples)w.Write((short)(sample/peak*29500));
                }
                if(buffer==null)File.Move(tmp,dest,true);
            }
            finally{if(buffer==null)File.Delete(tmp);}
        }
    }
}

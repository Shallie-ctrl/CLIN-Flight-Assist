using NAudio.Wave;
using System.IO;
using System.Text;
using System;
using System.Linq;
using System.Windows.Media;
using System.Threading;
using System.Threading.Tasks;
using System.Speech.Synthesis;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    private readonly CancellationTokenSource audioLife=new();
    private PiperCache piper=null!;
    private System.Drawing.Icon? clinIcon;
    private bool started;
    private async void Warm(bool startup)
    {
        if(startup && started)return;
        if(startup)started=true;
        var settings=prefs;var cache=piper;
        bool use=settings.UseHfc && (settings.German==cache.German||startup);
        if(use && cache.Problem=="")
        {
            EngineStatus.Text=cache.Label+" · "+T("Vorbereitung …","Preparing …");
            try
            {
                if(startup)await cache.Prepare(new[]{PiperCache.Greeting},audioLife.Token);
                if(cache!=piper)return;
                if(startup && !closing && prefs.Enabled && !busy)
                    Speak(new("online",PiperCache.Greeting,PiperCache.Greeting,0));
                var boostSounds=settings.BoostSteps.Select(x=>BoostStep.Sound(cache.German?x.De:x.En,cache.German)).ToArray();
                await cache.Prepare(cache.Phrases(settings).Concat(boostSounds.Where(x=>!x.StartsWith("free:"))),audioLife.Token);
                if(GermanSpeech.Tool!=null)
                {
                    var texts=settings.Personalization.Texts.Where(x=>x.Key.StartsWith(cache.German?"de/":"en/")&&!x.Value.Contains("{m}")).Select(x=>"free:"+x.Value).Concat(boostSounds.Where(x=>x.StartsWith("free:"))).ToArray();
                    try{await cache.Prepare(texts,audioLife.Token);}catch{Log("Freitext · Windows");}
                }
                if(!cache.German)foreach(var ipa in settings.Personalization.Ipa.Values.ToArray())
                    await PrepareIpa(ipa,cache);
                if(cache==piper && !closing && prefs.UseHfc)EngineStatus.Text=cache.Label+" · "+T("bereit","ready");
                return;
            }
            catch(Exception e)
            {
                if(closing||piper!=cache)return;
                EngineStatus.Text=Translate("Windows-Ersatzstimme · ")+e.Message.Replace(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"%USERPROFILE%");
                Log(EngineStatus.Text);
                if(startup && piper.Find(PiperCache.Greeting)!=null)return;
            }
        }
        else EngineStatus.Text=use?Translate("Windows-Ersatzstimme · ")+piper.Problem:Translate("Windows-Stimme");
        if(startup && !closing && prefs.Enabled && !busy)
            Speak(new("online",PiperCache.Greeting,PiperCache.Greeting,0));
    }
    private WaveOutEvent? output;
    private RawSourceWaveStream? source;
    private int serial;
    private bool busy;
    private double finishedVoice=-100;
    private int activeRank;
    private string speakingKey="";
    private static string[] Devices()
    {
        try{return Enumerable.Range(0,WaveOut.DeviceCount).Select(n=>WaveOut.GetCapabilities(n).ProductName).ToArray();}
        catch{return Array.Empty<string>();}
    }
    private static byte[] Synthesize(string text,string voice,int rate)
    {
        using var buffer=new MemoryStream();
        using var engine=new SpeechSynthesizer();
        engine.SelectVoice(voice);engine.Rate=Math.Clamp((rate-100)/10,-5,5);
        engine.SetOutputToAudioStream(buffer,new System.Speech.AudioFormat.SpeechAudioFormatInfo(22050,
            System.Speech.AudioFormat.AudioBitsPerSample.Sixteen,System.Speech.AudioFormat.AudioChannel.Mono));
        engine.Speak(text);engine.SetOutputToNull();
        return buffer.ToArray();
    }
    private async void Speak(Announcement a,bool preview=false,PiperCache? sample=null,double? queuedAt=null,bool up=false)
    {
        if(closing||!preview&&!prefs.Enabled || busy&&(preview||VoicePolicy.Rank(a)<=activeRank))return;
        var cache=sample??piper;bool german=sample?.German??(prefs.German&&a.Key!="online");
        string phrase=custom.Phrase(a,german);
        StopSpeech();
        int id=serial;busy=true;activeRank=preview?0:VoicePolicy.Rank(a);speakingKey=a.Key;
        flightAudio=!preview && a.Key!="online" && !a.Key.StartsWith("ops.") && !Cue.ById.ContainsKey(a.Key);
        liveAudio=!preview && !demo && a.Key!="online";
        priority=a.Priority;
        LastText.Text=phrase;
        var logPhrase=(preview?"TEST: ":demo?"SIM: ":"")+phrase;
        try
        {
            byte[] pcm;
            int rate=22050;
            bool use=sample!=null||(prefs.UseHfc&&cache.Problem==""&&(cache.German==german||a.Key=="online"));
            string sound=phrase==(german?a.German:a.English)&&a.Key!="manual"?phrase:"free:"+phrase;
            if(BoostStep.IsBoost(a.Key))sound=BoostStep.Sound(phrase,german);
            if(!german&&a.Key!="online"&&a.Key!="manual"&&custom.Ipa.TryGetValue(a.Key,out var ipa))sound="ipa:"+ipa;
            var file=use?cache.Find(sound):null;
            if(file==null&&use&&(!BoostStep.IsBoost(a.Key)||!sound.StartsWith("free:")||GermanSpeech.Tool!=null)&&(preview||a.Priority<3&&sound.StartsWith("free:")&&GermanSpeech.Tool!=null))
            {
                try{await cache.Prepare(new[]{sound},audioLife.Token);file=cache.Find(sound);}
                catch{if(sample!=null)throw;}
                if(id!=serial||closing)return;
            }
            if(file!=null)
            {
                using var reader=new WaveFileReader(file);
                using var mem=new MemoryStream();
                reader.CopyTo(mem);
                pcm=mem.ToArray();rate=reader.WaveFormat.SampleRate;
                Log(logPhrase+" · "+cache.Label);
            }
            else
            {
                var options=voices.Where(v=>v.VoiceInfo.Culture.TwoLetterISOLanguageName==(german?"de":"en")).ToList();
                var voice=options.FirstOrDefault(v=>v.VoiceInfo.Name==prefs.Voice)??options.FirstOrDefault(v=>v.VoiceInfo.Gender==VoiceGender.Female)??options.FirstOrDefault();
                if(voice==null)throw new IOException(T("Keine passende Windows-Stimme","No matching Windows voice"));
                var name=voice.VoiceInfo.Name;int speed=prefs.Rate;
                Log(logPhrase+" · "+name);
                pcm=await Task.Run(()=>Synthesize(phrase,name,speed));
                if(id!=serial||closing)return;
            }
            if(liveAudio && (Suppressed(a)||a.Key=="height" && queuedAt is double at &&
               (clock.Elapsed.TotalSeconds-at>VoicePolicy.Lifetime("height")||!FreshCall(a,up))))
            {StopSpeech();return;}
            if(pcm.Length==0)throw new IOException("PCM");
            if(custom.Chime&&a.Priority>=3)
            {
                int n=rate/8;
                var all=new byte[pcm.Length+2*n];
                for(int i=0;i<n;i++)
                {
                    short chimeValue=(short)(5600*Math.Sin(2*Math.PI*880*i/rate)*Math.Sin(Math.PI*i/n));
                    all[2*i]=(byte)chimeValue;all[2*i+1]=(byte)(chimeValue>>8);
                }
                Buffer.BlockCopy(pcm,0,all,2*n,pcm.Length);pcm=all;
            }
            float gain=custom.Gain(a,sample==null?prefs.Volume:(int)VolumeBox.Value);
            for(int i=0;i+1<pcm.Length;i+=2)
            {
                short scaled=(short)(BitConverter.ToInt16(pcm,i)*gain);
                pcm[i]=(byte)scaled;pcm[i+1]=(byte)(scaled>>8);
            }
            int device=custom.Device==""?-1:Array.IndexOf(Devices(),custom.Device);
            if(device<0 && custom.Device!="")Log(T("Gerät fehlt · Windows-Standard","Device missing · Windows default"));
            void Play(int index)
            {
                var wave=new WaveOutEvent{DeviceNumber=index,DesiredLatency=120};
                output=wave;
                source=new RawSourceWaveStream(new MemoryStream(pcm),new WaveFormat(rate,16,1));
                wave.Init(source);
                wave.PlaybackStopped+=(_,e)=>Dispatcher.BeginInvoke(new Action(()=>{
                    if(output!=wave)return;
                    if(e.Exception!=null)Log(e.Exception.Message);
                    StopSpeech();
                }));
                wave.Play();
            }
            try{Play(device);}
            catch when(device>=0){ReleaseOutput();Log(T("Wechsel auf Standardgerät","Switching to default output"));Play(-1);}
        }
        catch(Exception e){if(serial==id){StopSpeech();Log(T("Audiofehler · ","Audio error · ")+e.Message);}}
    }
    private void ReleaseOutput()
    {
        var old=output;output=null;
        try{old?.Stop();old?.Dispose();}catch{}
        source?.Dispose();source=null;
    }
    private void StopSpeech()
    {
        if(busy)finishedVoice=clock.Elapsed.TotalSeconds;
        serial++;busy=false;activeRank=0;speakingKey="";flightAudio=false;liveAudio=false;priority=0;ReleaseOutput();
    }
}

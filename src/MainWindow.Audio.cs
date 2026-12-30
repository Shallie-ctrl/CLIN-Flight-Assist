using System.Windows;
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
                await PrepareAlerts();
                if(cache!=piper||closing)return;
                var boostSounds=settings.BoostSteps.Select(x=>BoostStep.Sound(cache.German?x.De:x.En,cache.German)).ToArray();
                await cache.Prepare(Cue.All.Where(c=>c.Priority>=3).Select(c=>cache.German?c.De:c.En).Concat(boostSounds.Where(x=>!x.StartsWith("free:"))),audioLife.Token);
                if(greetings.First||greetings.Return)await PrepareGreetings(cache);
                await cache.Prepare(cache.Phrases(settings),audioLife.Token);
                if(GermanSpeech.Tool!=null)
                {
                    var texts=settings.Personalization.Texts.Where(x=>x.Key.StartsWith(cache.German?"de/":"en/")&&!x.Value.Contains("{m}")).Select(x=>"free:"+x.Value).Concat(boostSounds.Where(x=>x.StartsWith("free:"))).ToArray();
                    try{await cache.Prepare(texts,audioLife.Token);}catch{Log("Freitext · eSpeak NG prüfen");}
                }
                if(!cache.German)foreach(var ipa in settings.Personalization.Ipa.Values.ToArray())
                    await PrepareIpa(ipa,cache);
                if(cache==piper && !closing && prefs.UseHfc)EngineStatus.Text=cache.Label+" · "+T("bereit","ready");
                return;
            }
            catch(Exception e)
            {
                if(closing||piper!=cache)return;
                EngineStatus.Text=(voiceStudio.AllowWindowsFallback?Translate("Windows-Ersatzstimme · "):"Piper · ")+e.Message.Replace(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"%USERPROFILE%");
                Log(EngineStatus.Text);
                if(startup && piper.Find(PiperCache.Greeting)!=null)return;
            }
        }
        else EngineStatus.Text=use?(voiceStudio.AllowWindowsFallback?Translate("Windows-Ersatzstimme · "):"Piper · ")+piper.Problem:Translate("Windows-Stimme");
        if(startup && !closing && prefs.Enabled && !busy)
            Speak(new("online",PiperCache.Greeting,PiperCache.Greeting,0));
    }
    // Never wait on cold inference in the critical warning path.
    private async void WarmEditedAlerts()
    {
        try{await PrepareAlerts();}
        catch(Exception ex){if(!closing)Log("Piper · "+ex.Message);}
    }
    private async Task PrepareAlerts()
    {
        if(!prefs.UseHfc||piper.Problem!=""||piper.German!=prefs.German)return;
        var sourceStudio=voiceStudio;
        var model=piper;
        bool de=prefs.German;
        var calls=Cue.All.Select(c=>c.Call()).Concat(Personal.Landing).Concat(HangarCalls.All)
            .Concat(prefs.BoostSteps.Where(x=>x.Enabled&&!x.ToneOnly).Select(x=>x.Call()));
        var jobs=calls.Where(x=>VoicePolicy.Rank(x)>=4)
            .OrderByDescending(VoicePolicy.Rank)
            .GroupBy(a=>sourceStudio.Tempo(prefs.Rate,sourceStudio.Get(a.Key,de).Speed)).ToArray();
        foreach(var group in jobs)
        {
            if(closing||piper!=model||voiceStudio!=sourceStudio)return;
            var cache=group.Key==prefs.Rate?model:VoiceCache(group.Key,custom.Model);
            var sounds=group.Select(a=>{
                var phrase=sourceStudio.Phrase(a,custom.Phrase(a,de),de);
                return SpeechRoute.Resolve(a,phrase,de,sourceStudio,custom,cache.Label);
            }).Distinct().ToArray();
            foreach(bool free in new[]{false,true})
            {
                if(free&&GermanSpeech.Tool==null)continue;
                var batch=sounds.Where(t=>t.StartsWith("free:")==free).ToArray();
                try{await cache.Prepare(batch,audioLife.Token);}
                catch(Exception) when(!closing)
                {
                    // A malformed personal IPA must not block unrelated warnings.
                    foreach(var sound in batch)
                    {
                        if(closing||piper!=model||voiceStudio!=sourceStudio)return;
                        try{await cache.Prepare(new[]{sound},audioLife.Token);}
                        catch(Exception){if(!closing)Log("Piper · Warnansage konnte nicht vorbereitet werden");}
                    }
                }
            }
        }
    }
    private WaveOutEvent? output;
    private RawSourceWaveStream? source;
    private int serial;
    private bool busy,lastWasGreeting;
    private double finishedVoice=-100,lastPause=.2;
    private (long Epoch,string Route)? jumpVoice;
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
    private async void Speak(Announcement a,bool preview=false,PiperCache? sample=null,double? queuedAt=null,bool up=false,VoiceStudio? trial=null,string? clipPreview=null,BoostStep? boostPreview=null,bool packPreview=false)
    {
        bool manualStep=preview&&a.Key=="manual"&&trial==null&&sample==null;
        var assignment=preview&&!manualStep?null:RouteFor(a);
        if(manualStep&&assignment is {Mode:3})return;
        if(manualStep&&assignment is {Mode:1}){PlaySignal(signals.Sound(assignment.Tone),assignment,a);return;}
        if(!preview&&!closing&&prefs.Enabled&&!(PrivateView.IsChecked==true&&VoicePolicy.Private(a)))
        {
            if(FilterCall(a))return;
            if(assignment is {Mode:1}){PlaySignal(signals.Sound(assignment.Tone),assignment,a);return;}
        }
        if(closing||busy&&(preview||VoicePolicy.Rank(a)<=activeRank))return;
        if(!preview&&(!prefs.Enabled||PrivateView.IsChecked==true&&VoicePolicy.Private(a)))return;
        if(!preview&&signalWave!=null&&VoicePolicy.Rank(a)>=4&&VoicePolicy.Rank(a)>signalRank)StopSignal();
        var cache=sample??piper;bool german=sample?.German??(prefs.German&&a.Key!="online");
        if(preview&&trial==null&&previewSettings!=null&&a.Key=="test")
        {
            try{trial=previewSettings();}
            catch(Exception ex){VoiceRoute.Text=studioNote.Text=ex.Message;return;}
        }
        var studio=trial??voiceStudio;
        var edit=studio.Get(a.Key,german);
        int speed=studio.Tempo(prefs.Rate,edit.Speed);
        if(a.User is {} rule)
        {
            speed=rule.Speed;
            if(rule.Voice!="")
            {
                var pack=available.FirstOrDefault(x=>x.Id==rule.Voice&&x.Source!="");
                if(pack==null){Log("Regelstimme fehlt · "+rule.Voice);return;}
                german=pack.German;edit=studio.Get(a.Key,german);
                cache=VoiceCache(speed,pack.Id);
            }
            else if(speed!=prefs.Rate)cache=VoiceCache(speed,custom.Model);
        }
        else if(sample==null&&speed!=prefs.Rate)cache=VoiceCache(speed,custom.Model);
        string phrase=studio.Phrase(a,custom.Phrase(a,german),german);
        bool duration=!preview&&a.Key=="ops.Reisedauer";
        string? pinned=duration&&jumpVoice?.Epoch==epoch?jumpVoice.Value.Route:null;
        if(!preview&&a.Key=="jump")jumpVoice=null;
        if(!preview)drillEpoch++;
        StopSpeech();
        lastPause=edit.Pause/1000d;
        int id=serial;busy=true;activeRank=preview?0:VoicePolicy.Rank(a);speakingKey=a.Key;
        flightAudio=!preview && !Greeting.Is(a.Key) && a.Key!="online" && !a.Key.StartsWith("ops.") && !Cue.ById.ContainsKey(a.Key);
        liveAudio=!preview && !demo && a.Key!="online";
        string display=a.Key=="ops.Hangar.start"?"Hangar Assist":a.Key=="ops.Trainer"?"Flugtrainer":Greeting.Is(a.Key)?(german?Greeting.Call(a.Key).German:Greeting.Call(a.Key).English):phrase;
        // Keep the log anonymous. The local user can verify the exact spoken phrase.
        if(a.CrewPerson!=null)display="Crew Link · "+a.Key[9..];
        lastWasGreeting=Greeting.Is(a.Key)||a.CrewPerson!=null;
        LastText.Text=lastWasGreeting&&PrivateView.IsChecked!=true?phrase:display;
        var logPhrase=(preview?"TEST: ":demo?"SIM: ":"")+display;
        try
        {
            byte[] pcm;int prefix=0;
            int rate=22050;
            string route;
            var boost=boostPreview??(BoostStep.IsBoost(a.Key)?prefs.BoostSteps.FirstOrDefault(x=>x.Call().Key==a.Key):null);
            byte[]? tone=null;
            if(assignment!=null)boost=null;
            if(assignment is {Mode:2})
            {
                var soundItem=signals.Sound(assignment.Tone);
                tone=await Task.Run(()=>soundItem.Render(assignment),audioLife.Token);
                if(id!=serial||closing)return;
            }
            if(boost is {Tone:>0})
            {
                try{tone=await Task.Run(()=>ReadTone(boost),audioLife.Token);}
                catch(Exception ex)
                {
                    if(closing||id!=serial)return;
                    tone=BoostAudio.Beep(false);
                    Log("Warnton · "+ex.Message);
                    if(preview)MessageBox.Show(this,T("Warnton fehlt. Ersatzton aktiv.","Missing tone. Using default beep."));
                }
                if(closing||id!=serial)return;
            }
            byte[]? clip=null;
            string? clipPath=clipPreview??(!preview?companion.Get(a):null);
            bool packClip=packPreview;
            if(clipPath==null&&!preview)
            {
                clipPath=PackFile(a,phrase,german,studio);
                packClip=clipPath!=null;
            }
            if(clipPath!=null)
            {
                try{clip=await Task.Run(()=>ReadClip(clipPath),audioLife.Token);}
                catch(Exception ex) when(clipPreview==null){Log("Aufnahme · normale Stimme · "+ex.Message);}
                if(id!=serial||closing)return;
            }
            if(tone!=null&&boost?.ToneOnly==true)
            {
                pcm=tone;prefix=pcm.Length;route=T("Warnton","Warning tone");
                Log(logPhrase+" · "+route);
            }
            else if(clip!=null)
            {
                pcm=clip;
                route=packClip?(a.Key==FlightVoices.AtcKey?(german?"Piper · Thorsten · ATC":"Piper · John · ATC"):"Aegis · Cockpit"):"Eigene Aufnahme";
                Log(logPhrase+" · "+route);
            }
            else
            {
            try
            {
            bool use=sample!=null||a.User is {Voice.Length:>0}&&cache.Problem==""||(prefs.UseHfc&&cache.Problem==""&&(cache.German==german||a.Key=="online"));
            string sound=SpeechRoute.Resolve(a,phrase,german,studio,custom,cache.Label);
            if(pinned?.StartsWith("Windows · ")==true)use=false;
            var file=use?cache.Find(sound):null;
            bool dynamicText=sound.StartsWith("free:");
            bool privateText=VoicePolicy.Private(a)||Greeting.Is(a.Key)&&dynamicText;
            byte[]? transient=null;
            if(file==null&&use&&(!dynamicText||GermanSpeech.Tool!=null)&&(preview||VoicePolicy.Rank(a)<4))
            {
                try
                {
                    if(privateText||a.Seconds!=null)
                        transient=await cache.Transient(sound,audioLife.Token);
                    else
                    {
                        await cache.Prepare(new[]{sound},audioLife.Token);
                        file=cache.Find(sound);
                    }
                }
                catch(Exception ex){if(sample!=null||!studio.AllowWindowsFallback)throw;Log("Piper · "+ex.GetType().Name);}
                if(id!=serial||closing)return;
            }
            if(file!=null||transient!=null)
            {
                route="Piper · "+cache.Label;
                using var reader=transient!=null?new WaveFileReader(new MemoryStream(transient)):new WaveFileReader(file!);
                using var mem=new MemoryStream();
                reader.CopyTo(mem);
                pcm=mem.ToArray();rate=reader.WaveFormat.SampleRate;
                Log(logPhrase+" · "+cache.Label);
            }
            else
            {
                if(sample!=null||a.User is {Voice.Length:>0}||prefs.UseHfc&&!studio.AllowWindowsFallback||pinned?.StartsWith("Piper · ")==true)
                    throw new IOException("Piper · "+(cache.Problem!=""?cache.Problem:cache.German!=german?"Sprache prüfen":dynamicText&&GermanSpeech.Tool==null?"Freitext benötigt eSpeak NG":"Sprachsignal nicht bereit"));
                var options=voices.Where(v=>v.VoiceInfo.Culture.TwoLetterISOLanguageName==(german?"de":"en")).ToList();
                var voice=options.FirstOrDefault(v=>v.VoiceInfo.Name==prefs.Voice)??options.FirstOrDefault(v=>v.VoiceInfo.Gender==VoiceGender.Female)??options.FirstOrDefault();
                if(voice==null)throw new IOException(T("Keine passende Windows-Stimme","No matching Windows voice"));
                var name=voice.VoiceInfo.Name;
                route="Windows · "+name;
                Log(logPhrase+" · "+name);
                pcm=await Task.Run(()=>Synthesize(phrase,name,speed));
                if(id!=serial||closing)return;
            }
            }
            catch(Exception err) when(tone!=null)
            {
                if(closing||id!=serial)return;
                pcm=tone;prefix=pcm.Length;rate=22050;tone=null;
                route=T("Nur Warnton · ","Tone only · ")+err.Message;
                Log(route);
                if(preview)MessageBox.Show(this,route);
                if(closing||id!=serial)return;
            }
            if(!preview&&VoicePolicy.Private(a)&&PrivateView.IsChecked==true){StopSpeech();return;}
            }
            if(pinned!=null&&route!=pinned)throw new IOException("Quantum · Stimme gewechselt, Dauer verworfen");
            if(liveAudio&&(HangarCalls.Is(a.Key)||Greeting.Is(a.Key)||BoostStep.IsBoost(a.Key)||FlightVoices.AegisNames.ContainsKey(a.Key)||a.Key==FlightVoices.AtcKey)&&
                queuedAt is double sentAt&&(clock.Elapsed.TotalSeconds-sentAt>VoicePolicy.Lifetime(a.Key)||
                a.Key!=FlightVoices.AtcKey&&!ChannelGreeting(a.Key)&&clock.Elapsed.TotalSeconds-received>=1.5||!FreshCall(a,up)))
            {StopSpeech();return;}
            if(!preview&&(a.Key is "ops.HoverHeight" or "ops.Trainer")&&!FreshCall(a,up)){StopSpeech();return;}
            if(!preview&&a.Key.StartsWith("ops.crew.")&&!FreshCall(a,up)){StopSpeech();return;}
            if(duration&&(!FreshCall(a,up)||queuedAt is double time&&clock.Elapsed.TotalSeconds-time>VoicePolicy.Lifetime(a.Key)))
            {StopSpeech();return;}
            if(liveAudio && (Suppressed(a)||a.Key=="height" && queuedAt is double at &&
               (clock.Elapsed.TotalSeconds-at>VoicePolicy.Lifetime("height")||!FreshCall(a,up))))
            {StopSpeech();return;}
            if(!preview&&a.Key.StartsWith("stage.")&&(!stages.Current(a.Key)||clock.Elapsed.TotalSeconds-received>=1.5))
            {StopSpeech();return;}
            if(pcm.Length==0)throw new IOException("PCM");
            VoiceRoute.Text=(prefs.UseHfc&&route.StartsWith("Windows")?"Ersatzstimme · ":"")+route;
            if(trial!=null)studioNote.Text=VoiceRoute.Text+" · "+VoiceStudio.Profiles[studio.Profile]+(studio.Profile==0?"":" · "+studio.Strength+" %");
            if(!(assignment is {Mode:2}&&tone==null)&&!(packClip&&clip!=null)&&boost?.ToneOnly!=true&&(boost is not {Tone:>0}||tone!=null))
            {
            studio.Process(pcm,rate);
            if(Greeting.Is(a.Key)&&greetings.Room)pcm=Greeting.LightRoom(pcm,rate);
            rate=(int)Math.Round(rate*Math.Pow(2,(studio.Pitch+edit.Pitch)/12.0));
            if(tone!=null&&assignment==null){int len=pcm.Length;pcm=BoostAudio.Prefix(tone,pcm,rate);prefix=pcm.Length-len;}
            }
            if(assignment is {Mode:2}&&tone!=null){int len=pcm.Length;pcm=Signal.Combine(tone,pcm,rate,assignment);prefix=pcm.Length-len;}
            if(assignment==null&&custom.Chime&&a.Priority>=3&&boost is not {Tone:>0})
            {
                int n=rate/8;
                var all=new byte[pcm.Length+2*n];
                for(int i=0;i<n;i++)
                {
                    short chimeValue=(short)(5600*Math.Sin(2*Math.PI*880*i/rate)*Math.Sin(Math.PI*i/n));
                    all[2*i]=(byte)chimeValue;all[2*i+1]=(byte)(chimeValue>>8);
                }
                Buffer.BlockCopy(pcm,0,all,2*n,pcm.Length);pcm=all;prefix+=2*n;
            }
            if(!preview&&VoicePolicy.Private(a)&&PrivateView.IsChecked==true){StopSpeech();return;}
            if(!preview&&a.User!=null&&queuedAt is double ruleTime&&
                (clock.Elapsed.TotalSeconds-ruleTime>VoicePolicy.Lifetime(a.Key)||clock.Elapsed.TotalSeconds-received>=1.5))
                {StopSpeech();return;}
            float gain=(a.User?.Volume??100)/100f*edit.Gain/100f*custom.Gain(a,sample==null?prefs.Volume:(int)VolumeBox.Value);
            int device=custom.Device==""?-1:Array.IndexOf(Devices(),custom.Device);
            if(device<0 && custom.Device!="")Log(T("Gerät fehlt · Windows-Standard","Device missing · Windows default"));
            var original=pcm;
            void Play(int index)
            {
                int warn=prefix>0?WarnDevice(index):index;
                bool separate=warn!=index&&!SameOutput(index,warn);
                bool mirror=cockpit25.Both&&VoicePolicy.Rank(a)>=4;
                var routed=AudioBus.Route((byte[])original.Clone(),prefix,separate,mirror,gain*cockpit25.SpeechLevel/100d,gain*cockpit25.ToneLevel/100d);
                pcm=routed.Main;
                if(routed.Aux!=null)
                {
                    try{speechAux=new(warn,routed.Aux,rate,1);}
                    catch(Exception ex){Buffer.BlockCopy(routed.Aux,0,pcm,0,prefix);Log("Warnton über Sprachausgang · "+ex.Message);}
                }
                var wave=new WaveOutEvent{DeviceNumber=index,DesiredLatency=120};
                output=wave;
                source=new RawSourceWaveStream(new MemoryStream(pcm),new WaveFormat(rate,16,1));
                speechVolume=new VolumeWaveProvider16(source){Volume=ducking?.28f:1f};
                wave.Init(speechVolume);
                wave.PlaybackStopped+=(_,e)=>Dispatcher.BeginInvoke(new Action(()=>{
                    if(output!=wave)return;
                    if(e.Exception!=null)Log(e.Exception.Message);
                    StopSpeech();
                }));
                wave.Play();
                if(!preview){Reason(a,assignment is {Mode:2}?"Ton und Sprache":"Sprache");if(assignment is {Mode:2})ArmRepeat(a,assignment);}
                if(!preview&&!demo)lastSpoken=PrivateView.IsChecked==true?"":phrase;
                if(!preview&&a.Key=="jump")jumpVoice=(epoch,route);
            }
            try{Play(device);}
            catch when(device>=0){ReleaseOutput();Log(T("Wechsel auf Standardgerät","Switching to default output"));Play(-1);}
        }
        catch(Exception e){if(serial==id){StopSpeech();
            if(!preview&&VoicePolicy.Rank(a)>=4)
            {
                System.Media.SystemSounds.Exclamation.Play();
                tray.ShowBalloonTip(2500,"Flight Assist · "+phrase,e.Message,System.Windows.Forms.ToolTipIcon.Warning);
            }
            if(preview&&BoostStep.IsBoost(a.Key))MessageBox.Show(this,e.Message+"\n"+T("Voice Studio · Windows-Ersatzstimme prüfen.","Voice Studio · check Windows fallback."));
            if(Greeting.Is(a.Key))boardingInfo.Text="Begrüßung · "+e.Message;
            VoiceRoute.Text=e.Message;if(trial!=null)studioNote.Text=e.Message;Log(T("Audiofehler · ","Audio error · ")+e.Message);}}
    }
    private void ReleaseOutput()
    {
        speechAux?.Dispose();speechAux=null;
        var old=output;output=null;speechVolume=null;
        try{old?.Stop();old?.Dispose();}catch{}
        source?.Dispose();source=null;
    }
    private void StopSpeech()
    {
        if(busy)finishedVoice=clock.Elapsed.TotalSeconds;
        serial++;busy=false;activeRank=0;speakingKey="";flightAudio=false;liveAudio=false;ReleaseOutput();
    }
}

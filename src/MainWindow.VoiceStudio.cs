using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    private VoiceStudio voiceStudio=new();
    private Func<VoiceStudio>? previewSettings;
    private readonly TextBlock studioNote=LabelOps("");
    private string StudioFile=>Path.Combine(dataDir,"voice-studio-v1.json");
    private void InitStudio()
    {
        try{if(File.Exists(StudioFile))voiceStudio=VoiceStudio.Parse(File.ReadAllText(StudioFile));}
        catch(Exception ex){studioNote.Text="Stimmprofil konnte nicht geladen werden · "+ex.Message;}
        var draft=VoiceStudio.Parse(voiceStudio.Json());
        var dirty=LabelOps("");bool changing=false;
        var host=VoiceStudioHost;
        void Note(string line)=>host.Children.Add(LabelOps(line));
        TextBox Field(string caption,int size=300)
        {
            Note(caption);
            var box=new TextBox{MaxLength=size,Margin=new Thickness(0,4,0,9)};
            host.Children.Add(box);return box;
        }
        ComboBox Pick(string label,string[] items)
        {
            Note(label);
            var box=new ComboBox{ItemsSource=items,SelectedIndex=0,Margin=new Thickness(0,4,0,9)};
            host.Children.Add(box);return box;
        }
        Slider Scale(string name,int min,int max,int step=1)
        {
            var row=new DockPanel();var label=LabelOps("");label.Width=260;
            var control=new Slider{Minimum=min,Maximum=max,TickFrequency=step,IsSnapToTickEnabled=true};
            void Show()=>label.Text=name+"   "+(int)control.Value;
            control.ValueChanged+=(_,_)=>Show();Show();
            row.Children.Add(label);row.Children.Add(control);host.Children.Add(row);return control;
        }
        host.Children.Add(new TextBlock{Text=T("Klang und Aussprache","Sound and pronunciation"),FontSize=18,FontWeight=FontWeights.SemiBold});
        var profile=Pick(T("Klangprofil","Sound profile"),VoiceStudio.Profiles);
        var strength=Scale(T("Effektstärke %","Effect %"),0,100);
        var pitch=Scale(T("Tonhöhe · Halbtöne","Pitch · semitones"),-6,6);
        var toneBox=new StackPanel();
        host.Children.Add(new Expander{Foreground=ivory,Margin=new Thickness(14,7,6,7),Header="Equalizer und Effekte",Content=toneBox});
        Slider ToneControl(string label,int min,int max)
        {
            var control=Scale(label,min,max);var row=(Panel)control.Parent;
            host.Children.Remove(row);toneBox.Children.Add(row);return control;
        }
        var bass=ToneControl("Bass · dB",-12,12);
        var highs=ToneControl("Höhen · dB",-12,12);
        var warmth=ToneControl("Wärme · %",0,100);
        var robot=ToneControl("Roboter · %",0,100);
        var radio=ToneControl("Funk · %",0,100);
        Cmd(toneBox,"Equalizer und Effekte zurücksetzen",()=>bass.Value=highs.Value=warmth.Value=robot.Value=radio.Value=0);
        var echo=Scale("Custom · Echo %",0,100);
        var filter=Scale("Custom · Filter %",0,100);
        void CustomMix()=>echo.IsEnabled=filter.IsEnabled=profile.SelectedIndex==4;
        profile.SelectionChanged+=(_,_)=>{
            CustomMix();
            if(profile.SelectedIndex is 5 or 6)pitch.Value=profile.SelectedIndex==5?1:0;
        };
        var testText=Field(T("Hörprobe · leer für ausgewählte Ansage","Test text · blank for selected call"));
        var quick=new WrapPanel();host.Children.Add(quick);
        var quickNote=LabelOps("");host.Children.Add(quickNote);
        quickNote.SetBinding(TextBlock.TextProperty,new System.Windows.Data.Binding("Text"){Source=studioNote});
        var rescue=new CheckBox{Content=T("Windows-Ersatzstimme bei Piper-Ausfall erlauben","Allow Windows fallback if Piper fails")};
        host.Children.Add(rescue);
        var enabled=new CheckBox{Content=T("Wörterbuch aktiv","Enable dictionary")};host.Children.Add(enabled);
        var dictionary=Field(T("Je Zeile Begriff=Aussprache, z. B. Asgard=Asgart","One word=pronunciation per line, e.g. Asgard=Azgard"),4000);
        dictionary.AcceptsReturn=true;dictionary.Height=82;dictionary.VerticalScrollBarVisibility=ScrollBarVisibility.Auto;
        var lang=Pick(T("Sprache der Ansage","Announcement language"),new[]{"English","Deutsch"});
        lang.SelectedIndex=prefs.German?1:0;
        var calls=new List<Announcement>{VoiceStudio.TimeCall("Reisedauer",137),Cue.ById["jump"].Call(),
            VoiceStudio.TimeCall("Restzeit",65),VoiceStudio.TimeCall("Flugzeit",121),new("online",PiperCache.Greeting,PiperCache.Greeting,0)};
        calls.Add(Greeting.Call(Greeting.First));calls.Add(Greeting.Call(Greeting.Return));
        calls.AddRange(CrewMessages.Lines.Keys.Select(CrewMessages.Call));
        calls.Add(FlightVoices.Atc);calls.AddRange(HangarCalls.All);
        calls.AddRange(Cue.All.Select(c=>c.Call()));calls.AddRange(Personal.Landing);
        calls.AddRange(prefs.BoostSteps.Select(x=>x.Call()));
        foreach(var kv in phrases.Where(x=>x.Key is not ("Stop" or "Ende" or "ATC")))
        {
            string line=ops.Texte.GetValueOrDefault(kv.Key,kv.Value).Replace("{0}","100");
            calls.Add(new("ops."+kv.Key,line,line,1));
        }
        calls=calls.DistinctBy(x=>x.Key).ToList();
        var picker=Pick(T("Ansage","Announcement"),calls.Select(a=>a.Key+" · "+a.English).ToArray());
        var example=Field(T("Testwert · Kontostand in Credits, Zeit in Sekunden oder Höhe in Metern","Sample balance in credits, time in seconds or altitude in meters"),20);
        var original=LabelOps("");host.Children.Add(original);
        var text=Field(T("Eigener Text · leer übernimmt bisherigen Text · {duration} für Zeit, {m} für Höhe, {text} für Original","Custom text · blank inherits previous text · {duration} for time, {m} for altitude, {text} for original"));
        var ipa=Field(T("Piper-Lautschrift (IPA) hat Vorrang · ˈ für Betonung · {duration} für Zeit","Piper IPA overrides text · ˈ for stress · {duration} for time"),500);
        Note(T("Für eigenen Piper-Text und Wörterbuch eSpeak NG installieren. Bei Windows gilt der Text. Tonhöhe verändert auch die Wiedergabedauer.","Install eSpeak NG for custom Piper text and dictionary entries. Windows uses text. Pitch also affects playback duration."));
        var inherit=new CheckBox{Content=T("Globales Tempo übernehmen","Use global speed")};host.Children.Add(inherit);
        var speed=Scale(T("Tempo %","Speed %"),75,135,5);
        inherit.ToolTip="Bei globaler Übernahme gilt das Tempo der Stimme. Haken entfernen, um die Ansage einzeln anzupassen.";
        inherit.Click+=(_,_)=>{speed.IsEnabled=inherit.IsChecked!=true;if(!speed.IsEnabled)speed.Value=prefs.Rate;};
        var tune=Scale(T("Tonhöhe zusätzlich","Pitch adjustment"),-6,6);
        var pause=Scale(T("Pause danach · ms","Gap after · ms"),0,2000,50);
        var gain=Scale(T("Lautstärke relativ %","Relative volume %"),0,100);
        string current="";
        void Capture()
        {
            if(current=="")return;
            var settings=new SpeechEdit(text.Text.Trim(),ipa.Text.Trim(),inherit.IsChecked==true?0:(int)speed.Value,(int)tune.Value,(int)pause.Value,(int)gain.Value);
            if(settings==new SpeechEdit())draft.Edits.Remove(current);else draft.Edits[current]=settings;
        }
        void LoadCall()
        {
            var wasChanging=changing;changing=true;
            var a=calls[picker.SelectedIndex];bool de=lang.SelectedIndex==1;
            current=VoiceStudio.Id(a.Key,de);
            example.IsEnabled=a.Key is "ops.Kontostand" or "height"||a.Seconds!=null;
            example.Text=a.Key=="ops.Kontostand"?"1309854":a.Key=="height"?"100":a.Seconds?.ToString()??"";
            original.Text=custom.Phrase(a,de);
            var e=draft.Get(a.Key,de);
            text.Text=e.Text;ipa.Text=e.Ipa;speed.IsEnabled=e.Speed!=0;inherit.IsChecked=e.Speed==0;
            speed.Value=e.Speed==0?prefs.Rate:e.Speed;tune.Value=e.Pitch;pause.Value=e.Pause;gain.Value=e.Gain;changing=wasChanging;
        }
        picker.SelectionChanged+=(_,_)=>{Capture();LoadCall();};
        lang.SelectionChanged+=(_,_)=>{Capture();LoadCall();};
        var routeText=LabelOps("");host.Children.Insert(1,routeText);
        var routes=new WrapPanel();host.Children.Insert(2,routes);
        void RouteNote()=>routeText.Text="Stimme im Entwurf · "+(draft.Selection?.Summary??"aktuelle Stimme beim Speichern");
        Cmd(routes,"Aktive Stimme in Entwurf übernehmen",()=>{draft.Selection=CurrentVoice();RouteNote();dirty.Text="Stimme im Entwurf geändert";});
        Cmd(routes,"Profilstimme aktivieren",()=>{
            try
            {
                if(draft.Selection==null){studioNote.Text="Keine Stimme im Entwurf";return;}
                SelectVoice(draft.Selection);studioNote.Text="Stimme aktiviert · Klangänderungen separat speichern";
            }catch(Exception e){studioNote.Text=e.Message;}
        });
        void LoadDraft()
        {
            changing=true;RouteNote();
            bass.Value=draft.Tone.Bass;highs.Value=draft.Tone.Treble;warmth.Value=draft.Tone.Warmth;
            robot.Value=draft.Tone.Robot;radio.Value=draft.Tone.Radio;
            profile.SelectedIndex=draft.Profile;strength.Value=draft.Strength;pitch.Value=draft.Pitch;
            echo.Value=draft.Echo;filter.Value=draft.Filter;CustomMix();
            rescue.IsChecked=draft.AllowWindowsFallback;dictionary.Text=draft.Dictionary;enabled.IsChecked=draft.DictionaryEnabled;LoadCall();changing=false;dirty.Text=draft.Json()==voiceStudio.Json()?"":"Entwurf · zum Aktivieren speichern";
        }
        VoiceStudio Read()
        {
            Capture();draft.Tone=new((int)bass.Value,(int)highs.Value,(int)warmth.Value,(int)robot.Value,(int)radio.Value);
            draft.AllowWindowsFallback=rescue.IsChecked==true;draft.Profile=profile.SelectedIndex;draft.Strength=(int)strength.Value;draft.Pitch=(int)pitch.Value;
            draft.Echo=(int)echo.Value;draft.Filter=(int)filter.Value;draft.Dictionary=dictionary.Text;draft.DictionaryEnabled=enabled.IsChecked==true;
            var result=VoiceStudio.Parse(draft.Json());result.Selection??=CurrentVoice();return result;
        }
        var buttons=new WrapPanel();host.Children.Add(buttons);host.Children.Add(studioNote);
        void ActionButton(string caption,Action run)
        {
            var b=new Button{Content=caption};
            b.Click+=(_,_)=>{try{run();}catch(Exception ex){studioNote.Text=ex.Message;}};
            buttons.Children.Add(b);
        }
        previewSettings=Read;
        var samples=new StackPanel();
        host.Children.Insert(host.Children.IndexOf(quickNote),samples);
        Auditions(samples,Read,v=>{draft=v;LoadDraft();});
        void Listen(bool dry,bool useText)
        {
            if(busy){studioNote.Text=T("Ansage läuft","Audio busy");return;}
            if(useText&&testText.Text.Trim() is string line&&line.Length>0)
            {
                var customMix=Read();
                if(dry){customMix.Profile=0;customMix.Tone=new();customMix.Pitch=0;}
                Speak(new("manual",line,line,0),true,trial:customMix);
                return;
            }
            var a=calls[picker.SelectedIndex];
            if(Greeting.Is(a.Key))a=PreviewGreeting(a.Key);
            long val=0;
            if(example.IsEnabled&&!long.TryParse(example.Text,out val))throw new InvalidDataException("Ganze Zahl eingeben");
            if(a.Key=="ops.Kontostand")a=BalanceSpeech.Call(val,ops.Texte.GetValueOrDefault("Kontostand"));
            if(a.Key=="height")
            {
                if(val is <1 or >10000)throw new InvalidDataException("1–10000 m");
                a=new("height",val+(val==1?" meter":" meters"),val+" Meter",1);
            }
            if(a.Seconds!=null&&val is <1 or >86399)throw new InvalidDataException("1–86399 s");
            if(a.Key is "ops.Reisedauer" or "ops.Restzeit" or "ops.Flugzeit")
                a=VoiceStudio.TimeCall(a.Key[4..],(int)val,ops.Texte.GetValueOrDefault(a.Key[4..]));
            if((lang.SelectedIndex==1)!=(prefs.German&&a.Key!="online"))
            {studioNote.Text=T("Passende Sprache und Stimme oben aktivieren. Startansage ist Englisch.","Activate matching language and voice above. Startup uses English.");return;}
            var mix=Read();
            if(dry){mix.Profile=0;mix.Tone=new();mix.Pitch=0;}

            Speak(a,true,trial:mix);
        }
        void Quick(string title,Action run)
        {
            var b=new Button{Content=title};
            b.Click+=(_,_)=>{try{run();}catch(Exception ex){studioNote.Text=ex.Message;}};
            quick.Children.Add(b);
        }
        Quick("Original",()=>Listen(true,true));
        Quick("Klangprofil vorhören",()=>Listen(false,true));
        Quick("Stoppen",()=>{auditionRun++;if(busy&&activeRank==0&&!liveAudio)StopSpeech();});
        ActionButton(T("Vorhören","Preview"),()=>Listen(false,false));
        ActionButton(T("Ansage zurücksetzen","Reset call"),()=>{draft.Edits.Remove(current);LoadCall();dirty.Text="Ansage im Entwurf zurückgesetzt";});
        ActionButton(T("Klang und Aussprache speichern","Save sound and pronunciation"),()=>{
            var v=Read();Atomic(StudioFile,v.Json());voiceStudio=v;dirty.Text="";WarmEditedAlerts();studioNote.Text=T("Gespeichert","Saved");
        });
        ActionButton("Export",()=>ExportJson(Read().Json()));
        ActionButton("Import",()=>{
            if(PickJson() is string path)
            {
                var json=File.ReadAllText(path);
                if(!json.Contains("\"Edits\""))throw new InvalidDataException("voice-studio-v1.json");
                draft=VoiceStudio.Parse(json);LoadDraft();studioNote.Text=T("Entwurf geladen · zum Übernehmen speichern","Draft loaded · save to apply");
            }
        });
        ActionButton(T("Änderungen verwerfen","Undo edits"),()=>{draft=VoiceStudio.Parse(voiceStudio.Json());LoadDraft();});
        void FoldRange(UIElement first,UIElement last,string heading)
        {
            int index=host.Children.IndexOf(first),length=host.Children.IndexOf(last)-index+1;
            var content=new StackPanel();
            for(int i=0;i<length;i++){var part=host.Children[index];host.Children.RemoveAt(index);content.Children.Add(part);}
            host.Children.Insert(index,new Expander{Foreground=ivory,Margin=new Thickness(14,7,6,7),Header=heading,Content=content});
        }
        FoldRange(enabled,dictionary,T("Wörterbuch","Dictionary"));
        FoldRange(host.Children[host.Children.IndexOf(lang)-1],(UIElement)gain.Parent,T("Aussprache und individuelle Ansagen","Pronunciation and individual calls"));
        FoldRange((UIElement)echo.Parent,(UIElement)filter.Parent,T("Custom · Echo und Filter","Custom · Echo and filter"));
        host.Children.Insert(1,dirty);
        void MarkDraft()
        {
            if(!changing&&ready)dirty.Text=T("Entwurf · Änderungen noch nicht gespeichert","Draft · unsaved changes");
        }
        host.AddHandler(System.Windows.Controls.Primitives.RangeBase.ValueChangedEvent,new RoutedPropertyChangedEventHandler<double>((_,e)=>{if(e.OriginalSource is Slider)MarkDraft();}));
        foreach(var box in new[]{text,ipa,dictionary})box.TextChanged+=(_,_)=>MarkDraft();
        foreach(var box in new[]{rescue,enabled,inherit})box.Click+=(_,_)=>MarkDraft();
        profile.SelectionChanged+=(_,_)=>MarkDraft();
        LoadDraft();
    }
}

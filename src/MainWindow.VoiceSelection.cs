using System;
using System.Linq;
using System.IO;
namespace Clin.FlightAssist;
public partial class MainWindow
{
    private VoiceSelection CurrentVoice()=>new(prefs.UseHfc,prefs.German,custom.Model==""?packs[0].Id:custom.Model,prefs.Voice,prefs.Rate,prefs.Volume);
    private void SelectVoice(VoiceSelection selection)
    {
        if(!selection.Valid())throw new InvalidDataException("Ungültiges Stimmprofil");
        var pack=available.FirstOrDefault(x=>x.Id==selection.Model&&x.German==selection.German&&File.Exists(x.Source)&&File.Exists(x.Source+".json"));
        if(selection.Piper&&pack==null)throw new InvalidDataException("Piper-Modell zuerst installieren · "+selection.Model);
        if(!selection.Piper&&!voices.Any(x=>x.VoiceInfo.Name==selection.WindowsName&&x.VoiceInfo.Culture.TwoLetterISOLanguageName==(selection.German?"de":"en")))
            throw new InvalidDataException("Windows-Stimme fehlt · "+selection.WindowsName);
        var previous=CurrentVoice();var previousModel=custom.Model;
        void Set(VoiceSelection v,string model)
        {
            lock(gate){prefs.UseHfc=v.Piper;prefs.German=v.German;prefs.Rate=v.Speed;prefs.Volume=v.Volume;
            prefs.Voice=v.WindowsName;custom.Model=model;}
        }
        try{Set(selection,selection.Piper?selection.Model:previousModel);Persist();}
        catch{Set(previous,previousModel);throw;}
        StopSpeech();auditionRun++;
        LanguageBox.SelectedIndex=selection.German?1:0;PopulateVoices(selection.WindowsName);
        HfcBox.IsChecked=selection.Piper;RateBox.Value=selection.Speed;VolumeBox.Value=selection.Volume;
        if(selection.Piper)Models.SelectedItem=pack;
        piper=VoiceCache(prefs.Rate,custom.Model);Warm(false);
    }
}

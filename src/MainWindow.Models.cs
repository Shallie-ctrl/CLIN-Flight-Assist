using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    private sealed record Pack(string Id,string Title,string Terms,string Source="")
    {
        public override string ToString()=>Title;
        public bool German=>Id.StartsWith("de_");
        public string Folder=>Id[..2]+"/"+Id.Replace('-','/')+"/";
    }
    private static readonly Pack[] packs={
        new("en_US-hfc_female-medium","HFC Female · EN ♀","CC BY-NC-SA 4.0"),
        new("en_GB-alba-medium","Alba · UK ♀","CC BY 4.0 · MODEL_CARD"),
        new("en_GB-cori-medium","Cori Medium · UK ♀","NVIDIA Hi-Fi TTS · CC BY 4.0"),
        new("en_GB-cori-high","Cori High · UK ♀","LibriVox · Datensatz gemeinfrei · Piper-Repository MIT"),
        new("en_GB-jenny_dioco-medium","Jenny · UK ♀","Dioco · MODEL_CARD prüfen"),
        new("en_US-amy-medium","Amy · US ♀","Datensatzbedingungen im MODEL_CARD prüfen"),
        new("en_US-lessac-low","Lessac Low · US ♀","Blizzard 2013 · Freigabe offen"),
        new("en_US-lessac-medium","Lessac Medium · US ♀","Blizzard 2013 · Freigabe offen"),
        new("en_US-lessac-high","Lessac High · US ♀","Blizzard 2013 · Freigabe offen"),
        new("en_US-ljspeech-medium","LJ Speech · EN ♀","Public domain"),
        new("en_US-hfc_male-medium","HFC Male · EN ♂","CC BY-NC-SA 4.0"),
        new("en_US-ryan-medium","Ryan · EN ♂","CC BY-NC-SA 4.0"),
        new("de_DE-kerstin-low","Kerstin Low · DE ♀","CC0"),
        new("de_DE-kerstin-medium","Kerstin Medium · DE ♀","rhasspy · Kerstin CC0 · MODEL_CARD vor Download prüfen"),
        new("de_DE-eva_k-x_low","Eva K · X-Low · DE ♀","M-AILABS © 2017–2019 · Lizenzhinweise in STIMMEN.md"),
        new("de_DE-ramona-low","Ramona Low · DE ♀","M-AILABS © 2017–2019 · Lizenzhinweise in STIMMEN.md"),
        new("de_DE-thorsten-medium","Thorsten · DE ♂","CC0"),
        new("de_DE-thorsten-high","Thorsten High · DE ♂","Thorsten · CC0 · MODEL_CARD"),
        new("de_DE-karlsson-low","Karlsson Low · DE","M-AILABS · Bedingungen in STIMMEN.md"),
        new("de_DE-pavoque-low","Pavoque Low · DE","CC BY-NC-SA 4.0 · nicht kommerziell"),
        new("en_US-kristin-medium","Kristin · US ♀","LibriVox · Public domain"),
        new("en_US-john-medium","John · US ♂","LibriVox · Public domain"),
        new("en_US-bryce-medium","Bryce · US ♂","Bryce Beattie · Public domain"),
        new("en_US-ljspeech-high","LJ Speech High · US ♀","LJ Speech · Public domain")};
    private const string Hub="https://huggingface.co/rhasspy/piper-voices/";
    private string ModelDir=>Path.Combine(dataDir,"Models");
    private Pack? Choice=>Models.SelectedItem as Pack;
    private List<Pack> available=new();
    private PiperCache VoiceCache(int speed,string id)
    {
        var pack=available.FirstOrDefault(x=>x.Id==(string.IsNullOrEmpty(id)?packs[0].Id:id));
        return new PiperCache(dataDir,speed,pack?.Source??"",pack?.German==true);
    }
    private void LoadModels(string? pick=null)
    {
        Models.ItemsSource=null;available.Clear();
        foreach(var pack in packs)
        {
            string path=Path.Combine(ModelDir,pack.Id+".onnx");
#if CLIN_DESKTOP_TRIAL
            var installed=Path.Combine(regularDir,"Models",pack.Id+".onnx");
            if(!File.Exists(installed)||!File.Exists(installed+".json"))installed=Path.Combine(regularDir+"-Desktop0525T1","Models",pack.Id+".onnx");
            if(!File.Exists(installed)||!File.Exists(installed+".json"))installed=Path.Combine(regularDir+"-Desktop0524T1","Models",pack.Id+".onnx");
            if(!File.Exists(installed)||!File.Exists(installed+".json"))installed=Path.Combine(regularDir+"-Desktop0523T1","Models",pack.Id+".onnx");
            if(!File.Exists(installed)||!File.Exists(installed+".json"))installed=Path.Combine(regularDir+"-Desktop0522T1","Models",pack.Id+".onnx");
            if(!File.Exists(installed)||!File.Exists(installed+".json"))installed=Path.Combine(regularDir+"-Desktop0521T1","Models",pack.Id+".onnx");
            if(!File.Exists(installed)||!File.Exists(installed+".json"))installed=Path.Combine(regularDir+"-Desktop0520T1","Models",pack.Id+".onnx");
            if(!File.Exists(installed)||!File.Exists(installed+".json"))installed=Path.Combine(regularDir+"-Desktop0519T1","Models",pack.Id+".onnx");
            if(!File.Exists(installed)||!File.Exists(installed+".json"))installed=Path.Combine(regularDir+"-Desktop0518T1","Models",pack.Id+".onnx");
            if(!File.Exists(installed)||!File.Exists(installed+".json"))installed=Path.Combine(regularDir+"-Desktop0517T1","Models",pack.Id+".onnx");
            if(!File.Exists(installed)||!File.Exists(installed+".json"))installed=Path.Combine(regularDir+"-Desktop0516T1","Models",pack.Id+".onnx");
            if(!File.Exists(installed)||!File.Exists(installed+".json"))installed=Path.Combine(regularDir+"-DesktopT23","Models",pack.Id+".onnx");
            if(!File.Exists(installed)||!File.Exists(installed+".json"))installed=Path.Combine(regularDir+"-DesktopT22","Models",pack.Id+".onnx");
            if(!File.Exists(installed)||!File.Exists(installed+".json"))installed=Path.Combine(regularDir+"-DesktopT21","Models",pack.Id+".onnx");
            if(!File.Exists(installed)||!File.Exists(installed+".json"))installed=Path.Combine(regularDir+"-DesktopT2","Models",pack.Id+".onnx");
            if(!File.Exists(installed)||!File.Exists(installed+".json"))installed=Path.Combine(regularDir+"-DesktopT1","Models",pack.Id+".onnx");
            if(!File.Exists(path)&&File.Exists(installed)&&File.Exists(installed+".json"))path=installed;
#endif
            if((!File.Exists(path)||!File.Exists(path+".json"))&&pack==packs[0])path=PiperCache.Legacy();
            available.Add(pack with{Source=File.Exists(path)&&File.Exists(path+".json")?path:""});
        }
        try
        {
            var folders=new List<string>{ModelDir};
#if CLIN_DESKTOP_TRIAL
            folders.Add(Path.Combine(regularDir,"Models"));
            folders.Add(Path.Combine(regularDir+"-Desktop0525T1","Models"));
            folders.Add(Path.Combine(regularDir+"-Desktop0524T1","Models"));
            folders.Add(Path.Combine(regularDir+"-Desktop0523T1","Models"));
            folders.Add(Path.Combine(regularDir+"-Desktop0522T1","Models"));
            folders.Add(Path.Combine(regularDir+"-Desktop0521T1","Models"));
            folders.Add(Path.Combine(regularDir+"-Desktop0520T1","Models"));
            folders.Add(Path.Combine(regularDir+"-Desktop0519T1","Models"));
            folders.Add(Path.Combine(regularDir+"-Desktop0518T1","Models"));
            folders.Add(Path.Combine(regularDir+"-Desktop0517T1","Models"));
            folders.Add(Path.Combine(regularDir+"-Desktop0516T1","Models"));
            folders.Add(Path.Combine(regularDir+"-DesktopT23","Models"));
            folders.Add(Path.Combine(regularDir+"-DesktopT22","Models"));
            folders.Add(Path.Combine(regularDir+"-DesktopT21","Models"));
#endif
            foreach(string folder in folders.Where(Directory.Exists))
            foreach(string path in Directory.GetFiles(folder,"*.onnx"))
            {
                string key=Path.GetFileNameWithoutExtension(path);
                if(!File.Exists(path+".json")||available.Any(x=>x.Id==key))continue;
                available.Add(new(key,key,"Import",path));
            }
        }
        catch{Transfer.Text=T("Modellordner nicht lesbar.","Cannot read model directory.");}
        Models.DisplayMemberPath="Title";Models.ItemsSource=available;
        Models.SelectedItem=available.FirstOrDefault(x=>x.Id==(pick??custom.Model))??available[0];
    }
    private void ModelChanged(object sender,SelectionChangedEventArgs e)
    {
        if(Choice is not Pack m||ModelNote==null)return;
        ModelNote.Text=(m.Source==""&&m.Id.StartsWith("en_US-lessac-",StringComparison.Ordinal)?"Lizenzprüfung offen":m.Source==""?T("Zum Download","Available"):T("Installiert","Installed"))+"   ·   "+T("Datensatz","Dataset")+" "+m.Terms+
            (m.Source!=""&&prefs.UseHfc&&(custom.Model==m.Id||custom.Model==""&&m.Id==packs[0].Id)?T("   ·   Aktiv","   ·   Active"):"");
    }
    private static bool Inspect(string path)
    {
        if(new FileInfo(path).Length is <1000000 or >200000000||new FileInfo(path+".json").Length>1000000)throw new IOException("ONNX / JSON");
        using var doc=JsonDocument.Parse(File.ReadAllBytes(path+".json"));
        var root=doc.RootElement;
        string lang=root.GetProperty("espeak").GetProperty("voice").GetString()??"";
        if(!lang.StartsWith("en")&&!lang.StartsWith("de"))throw new IOException("EN / DE");
        if(root.GetProperty("phoneme_id_map").ValueKind!=JsonValueKind.Object||root.GetProperty("audio").GetProperty("sample_rate").GetInt32() is <8000 or >48000||
            (root.TryGetProperty("num_speakers",out var speakers)&&speakers.GetInt32()!=1))throw new IOException("Piper · Single speaker");
        return lang.StartsWith("de");
    }
    private async Task InstallPair(string temp,string id,bool german)
    {
        if(Inspect(temp)!=german)throw new IOException("Sprache / Language");
        var trial=new PiperCache(dataDir,100,temp,german);
        await trial.Transient(german?"100 Meter":"100 meters",audioLife.Token);
        var dest=Path.Combine(ModelDir,id+".onnx");
        if(File.Exists(dest)||File.Exists(dest+".json"))throw new IOException("Bereits vorhanden / Already installed");
        File.Move(temp+".json",dest+".json");
        try{File.Move(temp,dest);}catch{File.Delete(dest+".json");throw;}
        LoadModels(id);Transfer.Text=T("Installiert · Hörprobe oder Aktivieren wählen.","Installed · Preview or activate.");
    }
    private bool transferring;
    private void ModelCard(object sender,RoutedEventArgs e)
    {
        if(Choice is not Pack m||m.Terms=="Import")return;
        try{System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(Hub+"blob/main/"+m.Folder+"MODEL_CARD"){UseShellExecute=true});}
        catch{Transfer.Text=Hub+"blob/main/"+m.Folder+"MODEL_CARD";}
    }
    private async void DownloadModel(object sender,RoutedEventArgs e)
    {
        if(transferring||Choice is not Pack m||m.Source!=""){Transfer.Text=T("Bitte eine fehlende Stimme auswählen.","Select an uninstalled voice.");return;}
        if(m.Id.StartsWith("en_US-lessac-",StringComparison.Ordinal))
        {Transfer.Text="Lessac · Modellrechte noch offen. Kein automatischer Download.";return;}
        string link=Hub+"blob/main/"+m.Folder+"MODEL_CARD";
        if(MessageBox.Show(this,m.Title+" · "+m.Terms+"\n"+link+"\n\n"+T("Hinweise zum Datensatz beachten. Modell und JSON von Hugging Face herunterladen?","Review dataset terms. Download model and JSON from Hugging Face?"),"Flight Assist",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
        string tmp=Path.Combine(ModelDir,Guid.NewGuid()+".part");
        try
        {
            transferring=true;Directory.CreateDirectory(ModelDir);
            using var http=new HttpClient{Timeout=TimeSpan.FromMinutes(6),MaxResponseContentBufferSize=200000000};
            foreach(string suffix in new[]{".json",""})
            {
                Transfer.Text=m.Title+" · Download …";
                byte[] bytes=await http.GetByteArrayAsync(Hub+"resolve/main/"+m.Folder+m.Id+".onnx"+suffix,audioLife.Token);
                await File.WriteAllBytesAsync(tmp+suffix,bytes,audioLife.Token);
            }
            Transfer.Text=T("Modell prüfen …","Checking model …");await InstallPair(tmp,m.Id,m.German);
        }
        catch(Exception ex){Transfer.Text="Piper · "+m.Id+" · "+ex.GetBaseException().Message;}
        finally{transferring=false;try{File.Delete(tmp);File.Delete(tmp+".json");}catch{}}
    }
    private async void ImportModel(object sender,RoutedEventArgs e)
    {
        if(transferring)return;
        var dialog=new OpenFileDialog{Filter="Piper ONNX|*.onnx",Title=T("Nur vertrauenswürdige Modelle mit .onnx.json","Trusted models with .onnx.json only")};
        if(dialog.ShowDialog(this)!=true)return;
        string tmp=Path.Combine(ModelDir,Guid.NewGuid()+".part");
        try
        {
            transferring=true;bool de=Inspect(dialog.FileName);Directory.CreateDirectory(ModelDir);
            string id=(de?"de_":"en_")+"local_"+Path.GetFileNameWithoutExtension(dialog.FileName);
            await Task.Run(()=>{File.Copy(dialog.FileName,tmp);File.Copy(dialog.FileName+".json",tmp+".json");});
            await InstallPair(tmp,id,de);
        }
        catch(Exception ex){Transfer.Text=ex.Message;}
        finally{transferring=false;try{File.Delete(tmp);File.Delete(tmp+".json");}catch{}}
    }
    private void DeleteModel(object sender,RoutedEventArgs e)
    {
        if(transferring||Choice is not Pack m||m.Source=="")return;
        if(Path.GetDirectoryName(m.Source)!=ModelDir){Transfer.Text=T("Externe Originaldateien bleiben erhalten.","External originals are protected.");return;}
        if(prefs.UseHfc&&(custom.Model==m.Id||custom.Model==""&&m.Id==packs[0].Id)){Transfer.Text=T("Zuerst eine andere Stimme aktivieren.","Activate another voice first.");return;}
        if(!ConfirmDelete(m.Title))return;
        try{File.Delete(m.Source);File.Delete(m.Source+".json");LoadModels();Transfer.Text=T("Modell entfernt.","Model removed.");}
        catch(Exception ex){Transfer.Text=ex.Message;}
    }
    private async void PreviewModel(object sender,RoutedEventArgs e)
    {
        if(Choice is not Pack m||m.Source==""){Transfer.Text=T("Zuerst herunterladen oder importieren.","Download or import first.");return;}
        try
        {
            var cache=VoiceCache((int)RateBox.Value,m.Id);
            await cache.Prepare(new[]{m.German?"100 Meter":"100 meters"},audioLife.Token);
            if(Choice!=m||closing)return;
            if(liveAudio||busy&&activeRank>0){Transfer.Text="Aktive Warnung · bitte erneut testen";return;}
            StopSpeech();Speak(new("preview","100 meters","100 Meter",0),true,cache,trial:previewSettings?.Invoke());
        }
        catch(Exception ex){Transfer.Text=ex.Message;}
    }
    private async void ActivateModel(object sender,RoutedEventArgs e)
    {
        if(Choice is not Pack m||m.Source==""){Transfer.Text=T("Bitte zuerst herunterladen oder importieren.","Download or import first.");return;}
        if(transferring)return;
        try
        {
            transferring=true;Transfer.Text="Piper · "+m.Id+" · Modelltest …";
            var test=VoiceCache((int)RateBox.Value,m.Id);
            await test.Transient(m.German?"100 Meter":"100 meters",audioLife.Token);
            if(Choice!=m||closing)return;
        }
        catch(Exception ex)
        {
            Transfer.Text="Piper · "+m.Id+" · "+ex.GetBaseException().Message;
            return;
        }
        finally{transferring=false;}
        string old=custom.Model;custom.Model=m.Id;LanguageBox.SelectedIndex=m.German?1:0;HfcBox.IsChecked=true;
        if(!ApplySettings(true)){custom.Model=old;LanguageBox.SelectedIndex=prefs.German?1:0;HfcBox.IsChecked=prefs.UseHfc;return;}
        ModelChanged(sender,null!);Transfer.Text=T("Aktiv · ","Active · ")+m.Title;
    }
}

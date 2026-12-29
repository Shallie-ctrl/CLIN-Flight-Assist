using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Threading.Tasks;
using System.Text.Json;
using System.Collections.Generic;
using Microsoft.Win32;

namespace Clin.FlightAssist;

public partial class MainWindow
{
    private FlightVoices flightVoices=new();
    private Dictionary<string,string> aegisFiles=new();
    private string VoicePackRoot=>Path.Combine(AppContext.BaseDirectory,"Voices","FlightAssist");
    private string LocalAegis=>Path.Combine(dataDir,"VoicePacks","Aegis");
    private string AtcFile(bool german)=>Path.Combine(VoicePackRoot,german?"ATC-Thorsten.wav":"ATC-John.wav");
    private string? PackFile(Announcement call,string phrase,bool de,VoiceStudio studio)
    {
        if(!flightVoices.CanPlay(call,phrase,de,custom,studio))return null;
        return call.Key==FlightVoices.AtcKey?AtcFile(de):aegisFiles.GetValueOrDefault(call.Key);
    }
    private void InitFlightVoices(StackPanel host)
    {
        var body=new StackPanel();
        host.Children.Add(new Expander{Header=T("Star Citizen · Cockpit und Hangar","Star Citizen · cockpit and hangar"),
            Content=body,Foreground=ivory,Margin=new Thickness(10,6,6,8)});
        string file=Path.Combine(dataDir,"flight-voices-v1.json");
        var status=LabelOps("");status.TextWrapping=TextWrapping.Wrap;
        var message=LabelOps("");message.TextWrapping=TextWrapping.Wrap;
        void Note(string line){var t=LabelOps(line);t.TextWrapping=TextWrapping.Wrap;body.Children.Add(t);}
        try{if(File.Exists(file))flightVoices=FlightVoices.Parse(File.ReadAllText(file));}
        catch(Exception ex){message.Text=ex.Message;body.IsEnabled=false;}
        void Scan()
        {
            var next=FlightVoices.Discover(Path.Combine(VoicePackRoot,"Aegis"));
            foreach(var pair in FlightVoices.Discover(LocalAegis))next[pair.Key]=pair.Value;
            aegisFiles=next;
            status.Text=$"Aegis   {next.Count} / {FlightVoices.AegisNames.Count}     ·     ATC DE   {(File.Exists(AtcFile(true))?"✓":"–")}     ·     ATC EN   {(File.Exists(AtcFile(false))?"✓":"–")}";
        }
        try{Scan();}catch(Exception ex){message.Text=ex.Message;}
        body.Children.Add(status);
        Note(T("Eigene Zuordnungen und persönliche Texte haben Vorrang. Warnungen und Zahlen bleiben bei der gewählten Stimme.",
               "Personal recordings and edited lines take precedence. Alerts and numbers keep your selected voice."));
        var cockpit=new CheckBox{Content=T("Aegis · englische Cockpit-Aufnahmen","Aegis · English cockpit recordings"),IsChecked=flightVoices.Aegis,Margin=new Thickness(4)};
        var hangar=new CheckBox{Content=T("Hangargenehmigung · Piper, männlich (DE Thorsten / EN John)","Hangar approval · male Piper (DE Thorsten / EN John)"),IsChecked=flightVoices.MaleAtc,Margin=new Thickness(4)};
        body.Children.Add(cockpit);body.Children.Add(hangar);
        void Save(object sender,RoutedEventArgs e)
        {
            try
            {
                var next=new FlightVoices(cockpit.IsChecked==true,hangar.IsChecked==true);
                Atomic(file,JsonSerializer.Serialize(next));flightVoices=next;
                message.Text=T("Gespeichert. Fehlende Aufnahmen nutzen die normale Stimme.","Saved. Missing clips use the normal voice.");
            }
            catch(Exception ex){cockpit.IsChecked=flightVoices.Aegis;hangar.IsChecked=flightVoices.MaleAtc;message.Text=ex.Message;}
        }
        cockpit.Click+=Save;hangar.Click+=Save;
        var calls=FlightVoices.AegisNames.Keys.Select(k=>Companion.Calls.Single(a=>a.Key==k)).ToArray();
        var pick=Choices(body,calls.Select(a=>english?a.English:a.German).ToArray(),0,_=>{});
        var row=new WrapPanel();body.Children.Add(row);
        void Listen(Announcement a,string? path)
        {
            if(busy){message.Text=T("Audio läuft bereits.","Audio busy.");return;}
            if(path==null||!File.Exists(path)){message.Text=T("Aufnahme fehlt.","Recording unavailable.");return;}
            message.Text=Path.GetFileName(path);
            Speak(a,true,clipPreview:path,packPreview:true);
        }
        Cmd(row,T("Aegis vorhören","Preview Aegis"),()=>{
            var a=calls[pick.SelectedIndex];Listen(a,aegisFiles.GetValueOrDefault(a.Key));});
        Cmd(row,T("Hangar vorhören","Preview hangar"),()=>Listen(FlightVoices.Atc,AtcFile(prefs.German)));
        var import=new Button{Content=T("Aegis-Ordner laden","Import Aegis folder"),Margin=new Thickness(3)};
        row.Children.Add(import);
        import.Click+=async (_,_)=>{
            var dlg=new OpenFolderDialog{Title=T("Ordner mit Aegis-Aufnahmen","Folder with Aegis recordings")};
            if(dlg.ShowDialog(this)!=true)return;
            body.IsEnabled=false;
            try
            {
                var folder=dlg.FolderName;
                int count=await Task.Run(()=>ImportAegis(folder));
                if(closing)return;
                Scan();message.Text=T("Neu übernommen · ","Added · ")+count+T("   Vorhandene Dateien bleiben erhalten.","   Existing files kept.");
            }
            catch(Exception ex){message.Text=ex.Message;}
            finally{body.IsEnabled=true;}
        };
        Note(T("Die Hangarstimme ist synthetisch. Für eine eigene Aufnahme unten „ops.ATC“ wählen. Die Freigabe stammt aus Game.log.",
               "The hangar voice is synthetic. Assign your own file to ops.ATC below. Approval requires a Game.log event."));
        body.Children.Add(message);
    }
    private int ImportAegis(string folder)
    {
        var files=FlightVoices.Discover(folder);
        if(files.Count==0)throw new IOException("Keine passenden Aegis-Dateien gefunden.");
        var existing=FlightVoices.Discover(LocalAegis);
        Directory.CreateDirectory(LocalAegis);
        var created=new List<string>();
        try
        {
            foreach(var (key,path) in files)
            {
                if(existing.ContainsKey(key))continue;
                if(new FileInfo(path).Length>12*1024*1024)throw new IOException("Max. 12 MB");
                var dest=Path.Combine(LocalAegis,FlightVoices.AegisNames[key]+Path.GetExtension(path));
                File.Copy(path,dest,false);
                created.Add(dest);
                ReadClip(dest);
            }
            return created.Count;
        }
        catch
        {
            foreach(var path in created)File.Delete(path);
            throw;
        }
    }
}

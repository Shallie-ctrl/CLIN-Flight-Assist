using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Windows;
using System.Diagnostics;
namespace Clin.FlightAssist;
public partial class MainWindow
{
    private const string OfficialRepo="Shallie-ctrl/CLIN-Flight-Assist";
    private Version? verifiedCandidate;
    private string UpdateFlag=>Path.Combine(dataDir,"updates.flag");
    private void SetAutoCheck(object sender,RoutedEventArgs e)
    {
        try
        {
            Directory.CreateDirectory(dataDir);
            if(AutoCheck.IsChecked==true)File.WriteAllText(UpdateFlag,OfficialRepo);
            else File.Delete(UpdateFlag);
        }
        catch{AutoCheck.IsChecked=File.Exists(UpdateFlag);UpdateState.Text=T("Option nicht gespeichert.","Option not saved.");}
    }
    private void StartUpdateCheck()
    {
        AutoCheck.IsChecked=File.Exists(UpdateFlag);
        if(AutoCheck.IsChecked==true && IsOfficial(UpdateUrl.Text))
            CheckVersion(UpdateCheckButton,new RoutedEventArgs());
    }
    private static bool IsOfficial(string source)
    {
        var value=source.Trim().TrimEnd('/');
        return value.Equals(OfficialRepo,StringComparison.OrdinalIgnoreCase)||
            value.Equals("https://github.com/"+OfficialRepo,StringComparison.OrdinalIgnoreCase);
    }
    private async void FetchSetup(object sender,RoutedEventArgs e)
    {
        if(verifiedCandidate is not Version v || !IsOfficial(UpdateUrl.Text) || closing)return;
        if(inspector.Active){UpdateState.Text=T("Zuerst SDK-Aufnahme stoppen.","Stop recording first.");return;}
        string filename=$"CLIN-Flight-Assist-{v}-Setup.exe";
        string url=$"https://github.com/{OfficialRepo}/releases/download/v{v}/{filename}";
        string folder=Path.Combine(dataDir,"Updates",Guid.NewGuid().ToString("N"));
        string path=Path.Combine(folder,filename);
        UpdateCheckButton.IsEnabled=UpdateUrl.IsEnabled=DownloadUpdate.IsEnabled=false;
        UpdateState.Text=T("Lade Setup und prüfe SHA-256 …","Downloading and checking SHA-256 …");
        try
        {
            using var client=new HttpClient(new HttpClientHandler{UseCookies=false}){Timeout=TimeSpan.FromMinutes(8),MaxResponseContentBufferSize=1024};
            var token=audioLife.Token;
            var expected=(await client.GetStringAsync(url+".sha256",token)).Trim();
            if(expected.Length!=64||!expected.All(Uri.IsHexDigit))throw new InvalidDataException();
            Directory.CreateDirectory(folder);
            using var response=await client.GetAsync(url,HttpCompletionOption.ResponseHeadersRead,token);
            response.EnsureSuccessStatusCode();
            await using(var input=await response.Content.ReadAsStreamAsync(token))
            await using(var output=new FileStream(path+".part",FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None,81920,true))
            {
                var buffer=new byte[81920];
                int n;
                while((n=await input.ReadAsync(buffer.AsMemory(),token))>0)
                {
                    if(output.Length+n>512L*1024*1024)throw new InvalidDataException();
                    await output.WriteAsync(buffer.AsMemory(0,n),token);
                }
                output.Position=0;
                var hash=Convert.ToHexString(await SHA256.HashDataAsync(output,token));
                if(!hash.Equals(expected,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException();
            }
            if(closing)return;
            File.Move(path+".part",path);
            UpdateState.Text=T("SHA-256 stimmt überein. ","SHA-256 matches. ")+path;
            if(inspector.Active || MessageBox.Show(this,OfficialRepo+" · v"+v+"\n"+
                T("Prüfsumme stimmt. Das Setup ist unsigniert. CLIN beenden und Setup starten?",
                  "Checksum matches. Installer is unsigned. Close CLIN and start setup?"),
                "CLIN",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
            if(Process.Start(new ProcessStartInfo(path){UseShellExecute=true,WorkingDirectory=folder})!=null)
            {closing=true;Close();}
        }
        catch(InvalidDataException){UpdateState.Text=T("Ungültiges Update oder Prüfsumme falsch. Abgebrochen.","Invalid update or checksum mismatch. Stopped.");}
        catch(Exception ex){if(!closing)UpdateState.Text=T("Update fehlgeschlagen. ","Update failed. ")+ex.Message;}
        finally
        {
            try{File.Delete(path+".part");}catch{}
            UpdateCheckButton.IsEnabled=UpdateUrl.IsEnabled=DownloadUpdate.IsEnabled=true;
        }
    }
}

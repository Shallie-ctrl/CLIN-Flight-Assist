using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Net.Http;

using System.Windows;
using System.Diagnostics;
namespace Clin.FlightAssist;
public partial class MainWindow
{
    private const string OfficialRepo=UpdateOffer.Repo;
    private UpdateOffer? offer;
    private readonly TextBlock versionInfo=LabelOps(""),lastCheck=LabelOps(""),installedInfo=LabelOps("");
    private static Version RunningVersion=>Version.Parse(typeof(MainWindow).Assembly.GetName().Version!.ToString(3));
    private System.Threading.CancellationTokenSource? fetch;
    private void CancelFetch(object sender,RoutedEventArgs e)=>fetch?.Cancel();
    private string PendingVersion=>Path.Combine(dataDir,"pending-version.txt");
    private void CheckInstalledVersion()
    {
        try
        {
            if(!File.Exists(PendingVersion))return;
            var expected=Version.Parse(File.ReadAllText(PendingVersion));
            bool ok=RunningVersion>=expected;
            installedInfo.Text=$"Flight Assist {RunningVersion} · "+(ok?"Update bestätigt":"Installation von "+expected+" ausstehend");
            Log(installedInfo.Text);
            if(ok)
            {
                File.Delete(PendingVersion);
                if(notices.Success)ShowNotice(T("Update erfolgreich","Update installed"),"Flight Assist "+RunningVersion);
            }
        }
        catch{Log("Update-Status nicht lesbar");}
    }
    private string UpdateFlag=>Path.Combine(dataDir,"updates.flag");
    private void SetAutoCheck(object sender,RoutedEventArgs e)
    {
        try
        {
            Directory.CreateDirectory(dataDir);
            if(AutoCheck.IsChecked==true)File.WriteAllText(UpdateFlag,OfficialRepo);
            else File.Delete(UpdateFlag);
            notices.Startup=AutoCheck.IsChecked==true;
            if(!SaveNotices())throw new IOException();
        }
        catch{AutoCheck.IsChecked=File.Exists(UpdateFlag);UpdateState.Text=T("Option nicht gespeichert.","Option not saved.");}
    }
    private void StartUpdateCheck()
    {
        var host=(Panel)UpdateCheckButton.Parent;
        var jump=new Button{Content=T("Zu den Updates","Go to updates"),HorizontalAlignment=HorizontalAlignment.Left,Margin=new Thickness(0,6,0,10)};
        jump.Click+=(_,_)=>{UpdateCheckButton.Focus();ReleaseNotes.BringIntoView();};
        host.Children.Insert(1,jump);
        int index=host.Children.IndexOf(UpdateCheckButton);
        versionInfo.Foreground=ivory;versionInfo.FontWeight=FontWeights.SemiBold;
        host.Children.Insert(index++,versionInfo);host.Children.Insert(index++,lastCheck);host.Children.Insert(index++,installedInfo);
        host.Children.Remove(UpdateState);host.Children.Insert(index,UpdateState);
        DownloadUpdate.Content=T("Jetzt aktualisieren","Update now");
        DownloadUpdate.Visibility=Visibility.Visible;
        DownloadUpdate.Background=bronze;
        DownloadUpdate.Padding=new Thickness(18,10,18,10);
        DownloadUpdate.FontWeight=FontWeights.SemiBold;
        DownloadUpdate.Margin=new Thickness(0,0,0,8);
        versionInfo.Margin=new Thickness(0,12,0,4);
        UpdateState.Margin=new Thickness(0,6,0,0);
        ReleaseNotes.Margin=new Thickness(0,8,0,10);
        host.Children.Remove(ReleasePage);host.Children.Add(ReleasePage);
        if(Directory.Exists(UpdateInstaller.Root))
            Cmd(host,T("Sicherungen öffnen","Open backups"),()=>{
                try{Process.Start(new ProcessStartInfo(UpdateInstaller.Root){UseShellExecute=true});}
                catch(Exception ex){UpdateState.Text=ex.Message;}
            });
        UpdateUrl.TextChanged+=(_,_)=>{ResetOffer();lastCheck.Text="";};
        ResetOffer();
        InitNotices(host);
        CheckInstalledVersion();
        if(AutoCheck.IsChecked==true && UpdateOffer.Official(UpdateUrl.Text))
            CheckVersion(UpdateCheckButton,new RoutedEventArgs());
    }
    private async void FetchSetup(object sender,RoutedEventArgs e)
    {
        if(fetch!=null||closing||dataDir!=regularDir||offer is not {State:ReleaseState.Ready} item||
            !UpdateOffer.Official(UpdateUrl.Text)||item.Version<=RunningVersion)return;
        if(inspector.Active){UpdateState.Text=T("Zuerst SDK-Aufnahme stoppen.","Stop recording first.");ShowNotice("Flight Assist Update",UpdateState.Text);return;}
        string id=Guid.NewGuid().ToString("N"),url=UpdateOffer.Download(item.Version);
        string folder=Path.Combine(UpdateInstaller.Root,id);
        string path=Path.Combine(folder,UpdateOffer.Filename(item.Version));
        bool handoff=false;
        progressDismissed=false;
        HideNotice();
        UpdateCheckButton.IsEnabled=UpdateUrl.IsEnabled=DownloadUpdate.IsEnabled=false;
        fetch=CancellationTokenSource.CreateLinkedTokenSource(audioLife.Token);
        var token=fetch.Token;
        try
        {
            var target=UpdateInstaller.Target();
            UpdateInstaller.CheckTarget(target,item.Version);
            using var client=new HttpClient(new HttpClientHandler{UseCookies=false}){Timeout=TimeSpan.FromMinutes(8),MaxResponseContentBufferSize=1024};
            client.DefaultRequestHeaders.UserAgent.ParseAdd("CLIN-Flight-Assist/"+RunningVersion);
            fetch.CancelAfter(TimeSpan.FromMinutes(12));
            CancelUpdate.Visibility=UpdateProgress.Visibility=Visibility.Visible;
            UpdateProgress.Value=0;UpdateProgress.IsIndeterminate=false;
            UpdateState.Text=T("Lade Prüfsumme …","Fetching checksum …");
            DownloadNotice(UpdateState.Text);
            Directory.CreateDirectory(folder);
            UpdateSession.Record(folder,"Fetching checksum");
            string expected=UpdateOffer.Checksum(await client.GetStringAsync(url+".sha256",token));
            UpdateSession.Record(folder,"Release "+item.Version+" / verify cache");
            UpdateState.Text=T("Prüfe vorhandenen Installer …","Checking cached setup …");
            DownloadNotice(UpdateState.Text);
            if(await UpdateSession.Restore(UpdateInstaller.Root,path,item.Bytes,expected,token))
                UpdateSession.Record(folder,"Cached setup verified");
            else
            {
                using var response=await client.GetAsync(url,HttpCompletionOption.ResponseHeadersRead,token);
                response.EnsureSuccessStatusCode();
                if(response.Content.Headers.ContentLength is long length&&length!=item.Bytes)throw new InvalidDataException();
                await using(var input=await response.Content.ReadAsStreamAsync(token))
                await using(var output=new FileStream(path+".part",FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None,81920,true))
                    await UpdateOffer.Receive(input,output,item.Bytes,expected,pct=>{
                        UpdateProgress.Value=pct/100d;
                        UpdateState.Text=pct==100?T("Prüfe SHA-256 …","Checking SHA-256 …"):$"Download   {pct} %";
                        DownloadNotice(UpdateState.Text);
                    },token);
                token.ThrowIfCancellationRequested();
                File.Move(path+".part",path);
                UpdateSession.Record(folder,"Download verified");
            }
            UpdateState.Text=T("Sichere Programmdateien …","Backing up program files …");
            DownloadNotice(UpdateState.Text);
            var backup=Path.Combine(folder,"App");
            await Task.Run(()=>{
                UpdateOffer.Backup(AppContext.BaseDirectory,backup,token);
                if(!Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory).Equals(target,StringComparison.OrdinalIgnoreCase)
                    &&File.Exists(Path.Combine(target,UpdateInstaller.Exe)))
                    UpdateOffer.Backup(target,Path.Combine(folder,"Installation"),token);
            },token);
            token.ThrowIfCancellationRequested();
            if(closing||inspector.Active)throw new OperationCanceledException();
            UpdateState.Text=T("Bereite Neustart vor …","Preparing restart …");
            DownloadNotice(UpdateState.Text);
            using var ready=new EventWaitHandle(false,EventResetMode.ManualReset,UpdateInstaller.Signal(id));
            using var commit=new EventWaitHandle(false,EventResetMode.ManualReset,UpdateInstaller.Signal(id)+".Commit");
            var start=new ProcessStartInfo(Path.Combine(backup,UpdateInstaller.Exe)){UseShellExecute=false,WorkingDirectory=backup};
            foreach(string arg in new[]{UpdateInstaller.Switch,id,Environment.ProcessId.ToString(),item.Version.ToString(),expected,target})
                start.ArgumentList.Add(arg);
            using var worker=Process.Start(start)??throw new IOException("Update-Helfer konnte nicht starten.");
            UpdateSession.Record(folder,"Started helper PID "+worker.Id);
            await Task.Run(()=>UpdateSession.WaitReady(worker,ready,token),token);
            token.ThrowIfCancellationRequested();
            UpdateSession.Record(folder,"Ready received");
            if(closing||inspector.Active)throw new OperationCanceledException();
            if(!commit.Set())throw new IOException("Update-Freigabe fehlgeschlagen.");
            handoff=true;closing=true;Close();
        }
        catch(OperationCanceledException){UpdateSession.Record(folder,"Cancelled");if(!closing)UpdateState.Text=T("Abgebrochen, Aufnahme aktiv oder Zeitlimit erreicht.","Cancelled, recording active or timed out.");}
        catch(InvalidDataException){UpdateSession.Record(folder,"Invalid data");UpdateState.Text=T("Größe oder SHA-256 stimmt nicht. Installation abgebrochen.","Size or SHA-256 mismatch. Installation stopped.");}
        catch(Exception ex)
        {
            UpdateSession.Record(folder,ex.ToString());
            var log=Path.Combine(folder,"Update.log");
            if(!closing)UpdateState.Text=T("Update fehlgeschlagen. ","Update failed. ")+ex.Message+
                (File.Exists(log)?"\n"+log:"");
        }
        finally
        {
            fetch.Dispose();fetch=null;
            if(!handoff)
            {
                HideNotice();
                if(!closing)ShowNotice(T("Update angehalten","Update stopped"),UpdateState.Text);
                try{File.Delete(path+".part");}catch{}
                CancelUpdate.Visibility=UpdateProgress.Visibility=Visibility.Collapsed;
                UpdateCheckButton.IsEnabled=UpdateUrl.IsEnabled=true;
                DownloadUpdate.IsEnabled=offer==item;
            }
        }
    }
}

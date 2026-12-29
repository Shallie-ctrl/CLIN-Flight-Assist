using System;
using System.IO;
using System.Threading;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Reflection;
using System.Windows;
using Microsoft.Win32;

namespace Clin.FlightAssist;

// The saved executable runs outside the installation while Inno replaces the live files.
internal static class UpdateInstaller
{
    internal const string Switch="--clin-install";
    internal const string Exe="CLIN.FlightAssist.exe";
    static string Local=>Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    internal static string Root=>Path.Combine(Local,"CLIN","UpdateBackups");
    static string Profile=>Path.Combine(Local,"CLIN","FlightAssist");
    internal static string Target()
    {
        using var key=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\CLIN.FlightAssist_is1");
        string? path=key?.GetValue("InstallLocation") as string;
        return Path.TrimEndingDirectorySeparator(Path.GetFullPath(string.IsNullOrWhiteSpace(path)?
            Path.Combine(Local,"Programs","CLIN Flight Assist"):path));
    }
    internal static void CheckTarget(string path,Version candidate)
    {
        var dll=Path.Combine(path,"CLIN.FlightAssist.dll");
        if(File.Exists(dll)&&UpdateSession.Release(AssemblyName.GetAssemblyName(dll).Version!)>=UpdateSession.Release(candidate))
            throw new IOException("Im Ziel liegt bereits dieselbe oder eine neuere Version.");
        if(Directory.Exists(path)&&!File.Exists(dll)&&Directory.GetFileSystemEntries(path).Length>0)
            throw new IOException("Zielordner ist keine Flight-Assist-Installation.");
    }
    internal static string Signal(string id)=>@"Local\CLIN.Update."+id;
    internal static int Run(string[] args)
    {
        string folder=Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory))!;
        string pending=Path.Combine(Profile,"pending-version.txt");
        bool marker=false,installed=false,approved=false;
        try
        {
            if(args.Length!=6||!Guid.TryParseExact(args[1],"N",out _)||
                !folder.Equals(Path.Combine(Root,args[1]),StringComparison.OrdinalIgnoreCase))return 2;
            UpdateSession.Record(folder,"Helper entered");
            var version=Version.Parse(args[3]);
            if(version<=UpdateSession.Release(typeof(App).Assembly.GetName().Version!)||version.Revision!=-1||version.Build<0)throw new InvalidDataException("Ungültige Zielversion.");
            using var parent=Process.GetProcessById(int.Parse(args[2]));
            using var ready=EventWaitHandle.OpenExisting(Signal(args[1]));
            using var commit=EventWaitHandle.OpenExisting(Signal(args[1])+".Commit");
            string path=Path.Combine(folder,UpdateOffer.Filename(version));
            using var locked=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
            if(!Convert.ToHexString(SHA256.HashData(locked)).Equals(UpdateOffer.Checksum(args[4]),StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("SHA-256 stimmt nicht überein.");
            if(!Target().Equals(args[5],StringComparison.OrdinalIgnoreCase))throw new IOException("Installationspfad geändert.");
            UpdateSession.Record(folder,"Helper verified setup and target");
            if(!ready.Set())throw new IOException("Bereitschaftssignal fehlgeschlagen.");
            if(!commit.WaitOne(35000)){UpdateSession.Record(folder,"No commit");return 2;}
            approved=true;
            UpdateSession.Record(folder,"Commit received");
            if(!parent.WaitForExit(60000))throw new IOException("Flight Assist wurde nicht beendet.");
            using var mutex=new Mutex(false,App.InstanceName+".Single");
            bool owner;
            try{owner=mutex.WaitOne(0);}catch(AbandonedMutexException){owner=true;}
            if(!owner)throw new IOException("Flight Assist wurde erneut gestartet.");
            try
            {
                CheckTarget(args[5],version);
                UpdateOffer.Backup(Profile,Path.Combine(folder,"Profil"));
                UpdateSession.Record(folder,"Profile saved");
                File.WriteAllText(pending,version.ToString());marker=true;
                var start=new ProcessStartInfo(path){WorkingDirectory=folder,UseShellExecute=false};
                foreach(string arg in new[]{"/VERYSILENT","/SUPPRESSMSGBOXES","/SP-","/NORESTART","/NOCLOSEAPPLICATIONS",
                    "/RESTARTEXITCODE=3010","/DIR="+args[5],"/LOG="+Path.Combine(folder,"Setup.log")})
                    start.ArgumentList.Add(arg);
                using var process=Process.Start(start)??throw new IOException("Setup konnte nicht starten.");
                process.WaitForExit();
                UpdateSession.Record(folder,"Setup exit "+process.ExitCode);
                if(process.ExitCode==3010)throw new IOException("Windows-Neustart erforderlich.");
                if(process.ExitCode!=0)throw new IOException("Setup-Fehler "+process.ExitCode);
                var actual=AssemblyName.GetAssemblyName(Path.Combine(args[5],"CLIN.FlightAssist.dll")).Version!;
                if(actual.ToString(3)!=version.ToString())throw new IOException("Installierte Version stimmt nicht überein.");
                installed=true;
            }
            finally{mutex.ReleaseMutex();}
            using var app=Process.Start(new ProcessStartInfo(Path.Combine(args[5],Exe)){WorkingDirectory=args[5],UseShellExecute=false})
                ??throw new IOException("Neustart fehlgeschlagen.");
            if(app.WaitForExit(3000)&&File.Exists(pending))throw new IOException("Flight Assist hat sich vorzeitig beendet.");
            UpdateSession.Record(folder,"Restart requested");
            return 0;
        }
        catch(Exception ex)
        {
            UpdateSession.Record(folder,ex.ToString());
            if(!approved)return 1;
            if(marker&&!installed)try{File.Delete(pending);}catch{}
            string error=(installed?"Installiert, Neustart prüfen.":"Update nicht abgeschlossen.")+"\n"+ex.Message+
                "\n\nSicherung öffnen? Die bisherige Version liegt unter App\\CLIN.FlightAssist.exe.\n"+folder;
            if(MessageBox.Show(error,"Flight Assist",MessageBoxButton.YesNo,MessageBoxImage.Warning)==MessageBoxResult.Yes)
                try{Process.Start(new ProcessStartInfo(folder){UseShellExecute=true});}catch{}
            return 1;
        }
    }
}

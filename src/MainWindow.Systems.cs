using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    private bool booted,flightAudio,liveAudio;
    private string? pendingSecret;
    private string SecretFile=>Path.Combine(dataDir,"telemetry.dpapi");
    private string TrayFile=>Path.Combine(dataDir,"tray.flag");
    private const string RunPath=@"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string RunName="CLIN.FlightAssist";
    private readonly List<(Announcement Call,long Epoch,double Time)> backlog=new();
    private void StartOnce()
    {
        if(booted)return;
        booted=true;
        StartTray.IsChecked=File.Exists(TrayFile);
        try
        {
            using var k=Registry.CurrentUser.OpenSubKey(RunPath);
            Login.IsChecked=k?.GetValue(RunName) is string;
        }
        catch{Log(Translate("Autostart konnte nicht geprüft werden."));}
        if(File.Exists(SecretFile))
        {
            var secret=ReadSecret();
            if(secret.Length>0)
            {
                SecretLabel.Text=Translate("Passphrase gespeichert · zum Ändern neu eingeben");
                LinkPanel.IsExpanded=false;
                connection.Start(secret);
                Log(Translate("Automatische Verbindung gestartet."));
            }
        }
        if(StartTray.IsChecked==true)Hide();
    }
    private void Startup_Click(object sender,RoutedEventArgs e)
    {
        try
        {
            if(sender==StartTray)
            {
                Directory.CreateDirectory(dataDir);
                if(StartTray.IsChecked==true)File.WriteAllText(TrayFile,"1");else File.Delete(TrayFile);
            }
            else
            {
                using var k=Registry.CurrentUser.CreateSubKey(RunPath);
                if(Login.IsChecked==true)
                    k.SetValue(RunName,"\""+(Environment.ProcessPath??throw new IOException())+"\"");
                else k.DeleteValue(RunName,false);
            }
        }
        catch
        {
            var box=(CheckBox)sender;box.IsChecked=box.IsChecked!=true;
            MessageBox.Show(this,Translate("Startoption konnte nicht gespeichert werden."));
        }
    }
    private string ReadSecret()
    {
        if(!File.Exists(SecretFile))return "";
        try
        {
            byte[] data=ProtectedData.Unprotect(File.ReadAllBytes(SecretFile),null,DataProtectionScope.CurrentUser);
            try{return Encoding.UTF8.GetString(data);}finally{CryptographicOperations.ZeroMemory(data);}
        }
        catch{SecretLabel.Text=Translate("Gespeicherte Passphrase unlesbar · neu eingeben");return "";}
    }
    private void SaveSecret(string value)
    {
        byte[] raw=Encoding.UTF8.GetBytes(value);
        try
        {
            Directory.CreateDirectory(dataDir);
            File.WriteAllBytes(SecretFile+".tmp",ProtectedData.Protect(raw,null,DataProtectionScope.CurrentUser));
            File.Move(SecretFile+".tmp",SecretFile,true);
            SecretLabel.Text=Translate("Passphrase gespeichert · zum Ändern neu eingeben");
            Log(Translate("Automatische Verbindung gespeichert."));
        }
        catch{SecretLabel.Text=Translate("Speichern fehlgeschlagen · nur diese Sitzung");}
        finally{CryptographicOperations.ZeroMemory(raw);}
    }
    private void Forget_Checked(object sender,RoutedEventArgs e){if(ready)RemoveSecret();}
    private void RemoveSecret()
    {
        pendingSecret=null;
        try
        {
            File.Delete(SecretFile);File.Delete(SecretFile+".tmp");
            SecretLabel.Text=Translate("Telemetrie-Passphrase · 127.0.0.1:2942");
        }
        catch{MessageBox.Show(this,Translate("Gespeicherte Passphrase konnte nicht vollständig gelöscht werden."));}
    }
    private static string Family(string key)=>key switch
    {
        "gearEarly" or "gearWarn" or "gearCritical" or "retract"=>"gearAdvice",
        "jump" or "exit" or "spool" or "ready"=>"quantum",
        "salvage" or "mine" or "refuel" or "flight" or "combat" or "scan"=>"operator",
        "nav" or "scm"=>"master",
        "shieldOn" or "shieldOff" or "shield50" or "shield25" or "shield0" or "restore"=>"shield",
        "engineOn" or "engineOff"=>"engines","weaponOn" or "weaponOff"=>"weapons",
        "h10" or "h25"=>"hydrogen","q10" or "q25"=>"fuel","o10" or "o25"=>"oxygen",
        "damage75" or "damage50" or "damage25"=>"damage",
        "coupled" or "decoupled"=>"coupling","vtolOn" or "vtolOff"=>"vtol",_=>key
    };
    private bool Suppressed(Announcement call)=> (Family(call.Key)=="shield"||call.Key=="preShield")&&latest?.Data is Systems info&&FlightValidity.Suppress(info.Master,info.Quantum);
    private void Enqueue(Announcement call,long generation,double at)
    {
        if(Suppressed(call)||!custom.Allows(custom.Select(latest),call,prefs))return;
        backlog.RemoveAll(b=>Family(b.Call.Key)==Family(call.Key));
        if(call.Priority>=3)backlog.RemoveAll(b=>b.Call.Priority<3);
        if(!busy || call.Priority>priority){Speak(call);return;}
        if(!Cue.ById.ContainsKey(call.Key))return;
        if(backlog.Count<8)backlog.Add((call,generation,at));
    }
    private void Drain()
    {
        if(backlog.Count==0)return;
        double now=clock.Elapsed.TotalSeconds;
        lock(gate)backlog.RemoveAll(b=>Suppressed(b.Call)||!Checklist.Current(b.Call,latest,prefs) || b.Epoch!=epoch || now-b.Time>3.5 || !prefs.Enabled || !custom.Allows(custom.Select(latest),b.Call,prefs));
        if(busy||backlog.Count==0)return;
        var next=backlog.OrderByDescending(b=>b.Call.Priority).First();
        backlog.Remove(next);Speak(next.Call);
    }
}

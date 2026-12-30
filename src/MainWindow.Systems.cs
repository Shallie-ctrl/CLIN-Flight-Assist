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
    private readonly List<(Announcement Call,long Epoch,double Time,bool Up)> backlog=new();
    private void StartOnce()
    {
        if(booted)return;
        booted=true;StartUpdateCheck();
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
        "ops.Hangar.brake" or "ops.Hangar.slow"=>"approachSpeed",
        "ops.Hangar.left" or "ops.Hangar.right"=>"approachYaw",
        "prox" or "proxHigh"=>"proximity",
        "calStart" or "calDone" or "calLost"=>"calibration",
        "geardown" or "gearup"=>"gear",
        _ when BoostStep.IsBoost(key)=>"boost",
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
    private bool Suppressed(Announcement call)
    {
        lock(gate)return (call.Key is "prox" or "proxHigh" && liveRules.Quiet) || !extras.Current(call.Key) || call.Key=="preShield"&&latest?.Data is Systems info&&FlightValidity.Suppress(info.Master,info.Quantum);
    }
    private void Enqueue(Announcement call,long generation,double at,bool up)
    {
        if(!demo&&FilterCall(call))return;
        if(!demo&&(Suppressed(call)||!custom.Allows(custom.Select(latest),call,prefs))){Reason(call,"Flugzustand oder Schiffsprofil");return;}
        if(!demo&&(speakingKey is "preflight" or "practice"||signalWave!=null&&signalKey==""))ClearPractice();
        if(!demo&&RouteFor(call) is {Mode:1} only)
        {
            if(generation!=epoch||!prefs.Enabled||!FreshCall(call,up)){Reason(call,"Stumm oder Bedingung entfallen");return;}
            PlaySignal(signals.Sound(only.Tone),only,call);return;
        }
        var group=Family(call.Key);
        if(call.Balance==null)backlog.RemoveAll(b=>{
            if(Family(b.Call.Key)!=group)return false;
            Reason(b.Call,"Durch neuere Meldung ersetzt");return true;});
        if(call.Key=="touchdown" || VoicePolicy.Rank(call)>=4)backlog.RemoveAll(b=>b.Call.Key=="height");
        if(call.Balance==null&&busy&&speakingKey==call.Key&&call.Key!="height"){Reason(call,"Bereits aktiv");return;}
        if(backlog.Count>=24)
        {
            var lowest=backlog.OrderBy(x=>VoicePolicy.Rank(x.Call)).First();
            if(VoicePolicy.Rank(lowest.Call)>VoicePolicy.Rank(call)){Reason(call,"Warteschlange voll");return;}
            Reason(lowest.Call,"Durch höhere Priorität ersetzt");
            backlog.Remove(lowest);
        }
        backlog.Add((call,generation,at,up));
    }
    private bool FreshCall(Announcement call,bool up)
    {
        if(HangarCalls.Is(call.Key))return !demo&&hangarOptions.Enabled&&hangarOptions.Announce&&PrivateView.IsChecked!=true&&clock.Elapsed.TotalSeconds-received<1.5&&hangar.Current(call,latest);
        if(call.Key.StartsWith("ops.crew."))return !demo&&PrivateView.IsChecked!=true&&CrewMessages.StillCurrent(call,crewClient?.View);
        if(demo)return true;
        if(call.Key.StartsWith("stage.")&&!stages.Current(call.Key))return false;
        if(Suppressed(call)||!Checklist.Current(call,latest,prefs)||!custom.Allows(custom.Select(latest),call,prefs))return false;
        if(PrivateView.IsChecked==true&&VoicePolicy.Private(call))return false;
        if(call.User!=null&&clock.Elapsed.TotalSeconds-received>=1.5)return false;
        if(call.Balance!=null&&(PrivateView.IsChecked==true||!ops.Enabled||!ops.Finanzen||!ops.SaldoAnsagen))return false;
        if(Greeting.Is(call.Key))return BoardingValid(call.Key);
        if(call.Key==FlightVoices.AtcKey)return ops.Enabled&&ops.ATC&&ops.ATCAnsagen;
        if(call.Key=="ops.Reisedauer")return ops.Enabled&&ops.Quantum&&ops.QuantumZeitansagen&&ops.DauerAnsagen&&latest?.Data?.Quantum==4;
        if(call.Key=="ops.HoverHeight")return hoverLatch.Held&&hover.Speak&&!hideAll&&!hoverEdit&&!editingWidgets&&HoverLogic.Read(HoverSample(),prefs,hover,hoverManual??hoverAuto)?.Stable==true;
        if(call.Key=="ops.Trainer")return latest?.Landed==true&&cockpit25.Train&&cockpit25.Coach&&reviewOptions.Record;
        if(call.Key is "touchdown" or "ops.Landung")return latest?.Landed==true;
        if(call.Key is "geardown" or "gearup")return latest is {Active:true} fGear&&fGear.Gear==(call.Key=="geardown"?3:1);
        if(call.Key=="missile")return latest?.Missile>=3;
        if(call.Key!="height")return true;
        if(latest is not {Active:true,Landed:false} f || FlightRules.Clearance(f,prefs) is not double h ||
           !int.TryParse(call.English.Split(' ')[0],out int n))return false;
        return up?f.Vertical>0 && h>=n && !prefs.Levels().Any(v=>v>n&&v<=h):
            f.Vertical<0 && h<=n && !prefs.ActiveLevels().Any(v=>v<n&&v>=h);
    }
    private void Drain()
    {
        if(backlog.Count==0||closing)return;
        double now=clock.Elapsed.TotalSeconds;
        lock(gate)backlog.RemoveAll(b=>{
            var why=b.Epoch!=epoch&&!Greeting.Is(b.Call.Key)?"Signalwechsel":!prefs.Enabled?"Stumm":now-b.Time>VoicePolicy.Lifetime(b.Call.Key)?"Wartezeit abgelaufen":!FreshCall(b.Call,b.Up)?"Bedingung entfallen":"";
            if(why=="")return false;Reason(b.Call,why);return true;});
        if(backlog.Count==0)return;
        var next=backlog.OrderByDescending(b=>VoicePolicy.Rank(b.Call)).First();
        if(!VoicePolicy.MayStart(VoicePolicy.Rank(next.Call),busy,activeRank,now,finishedVoice,lastPause))return;
        if(next.Call.Key=="ops.Reisedauer"&&now-next.Time<.3)return;
        backlog.Remove(next);
        Speak(next.Call,queuedAt:next.Time,up:next.Up);
    }
}

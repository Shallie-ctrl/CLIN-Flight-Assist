using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    void Guard25(Action action)
    {
        try{action();}catch(Exception e){MessageBox.Show(this,e.Message,"Flight Assist");}
    }
    void Preflight(Panel host)
    {
        var box=Section(host,"Systemcheck   /   automatisch nach dem Start");
        var detail=Info23(box,"Prüfung startet nach dem Laden …");
        var row=Band(box);
        void Check()
        {
            if(closing)return;
            double age;bool fresh;
            lock(gate){age=clock.Elapsed.TotalSeconds-received;fresh=PreflightState.Current(latest,age,demo);}
            bool localized=voices.Any(v=>v.VoiceInfo.Culture.TwoLetterISOLanguageName==(prefs.German?"de":"en"));
            bool neural=prefs.UseHfc&&piper!=null&&piper.Problem==""&&piper.German==prefs.German;
            bool speechOk=neural||localized&&(!prefs.UseHfc||voiceStudio.AllowWindowsFallback);
            var devices=Devices();
            bool sound=devices.Length>0&&(custom.Device==""||devices.Contains(custom.Device))&&
                (cockpit25.AlertDevice is "" or "*"||devices.Contains(cockpit25.AlertDevice));
            bool profileOk=!badSounds;
            try{
                if(File.Exists(SignalFile))AlertBook.Parse(File.ReadAllText(SignalFile));
                else if(signals.Routes.Count>0)profileOk=false;
            }catch{profileOk=false;}
            int clients=displayServer==null?0:displayAccess?.Devices.Count(d=>displayAccess.Online(d.Id)&&fleetControl.Latest(d.Id)!=null)??0;
            bool screensOk=!displaysOn||(!displayPrefs.StartNetwork||displayServer!=null)&&displayPrefs.Startup.All(x=>displayWindows.ContainsKey(x));
            string screens=displaysOn?$"{displayWindows.Count} Monitore · {clients} Browser · Heimnetz "+(displayServer!=null?"aktiv":"aus"):"ausgeschaltet";
            bool ok=!badOptions&&fresh&&sound&&speechOk&&profileOk&&screensOk&&prefs.Enabled&&prefs.Volume>0&&cockpit25.SpeechLevel>0&&cockpit25.ToneLevel>0;
            detail.Text=(badOptions?"Cockpiteinstellungen prüfen · Ersatzwerte aktiv.\n":"")+$"{DateTime.Now:HH:mm:ss}   ·   "+(ok?"Bereit":"Hinweise prüfen")+
                "\nTelemetrie   ·   "+(fresh?$"empfangen vor {age*1000:0} ms":age is >=1.5 and <100?$"veraltet · {age:0.0} s":"warte auf aktive Spielsitzung")+
                "\nStimme   ·   "+(neural?"Piper verfügbar":speechOk?"Windows verfügbar":"Sprachmodell prüfen")+
                "\nAudio   ·   "+(sound?"Geräte vorhanden":"Ausgänge prüfen")+"   ·   "+(!prefs.Enabled?"stumm":$"Gesamt {prefs.Volume} % · Sprache {cockpit25.SpeechLevel} % · Töne {cockpit25.ToneLevel} %")+
                "\nWarntonprofil   ·   "+(profileOk?$"{signals.Routes.Count} Zuweisungen · {signals.Own.Count} eigene Töne":"Datei prüfen")+
                "\nZusatzanzeigen   ·   "+screens+(screensOk?"":" · Autostart prüfen");
            if(cockpit25.SpokenCheck&&prefs.Enabled&&prefs.Volume>0&&cockpit25.SpeechLevel>0&&sound&&speechOk&&!busy&&signalWave==null&&!demo&&backlog.Count==0)
                Speak(new("preflight",ok?"Systems ready.":"System check. See flight log.",ok?"Systeme bereit.":"Systemprüfung. Bitte Flugbuch prüfen.",0),true);
        }
        Cmd(row,"Erneut prüfen",()=>Guard25(Check));
        CockpitSwitch(row,"Ergebnis bei freiem Sprachkanal ansagen",o=>o.SpokenCheck,(o,v)=>o with{SpokenCheck=v});
        startupCheck.Tick+=(_,_)=>{startupCheck.Stop();try{Check();}catch(Exception e){detail.Text="Prüfung · "+e.Message;}};
        Loaded+=(_,_)=>startupCheck.Start();
    }
}

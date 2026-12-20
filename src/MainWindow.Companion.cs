using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Win32;
using NAudio.Wave;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    private Companion companion=new();
    private string CompanionFile=>Path.Combine(dataDir,"companion-v1.json");
    private readonly Dictionary<string,TabItem> destinations=new();
    private static TabItem Page(string title,StackPanel body)=>new(){Header=title,Content=new ScrollViewer{Content=body,VerticalScrollBarVisibility=ScrollBarVisibility.Auto}};
    internal void CompanionCommand(string command)
    {
        if(!companion.VoiceAttack||closing)return;
        if(destinations.TryGetValue(command,out var tab)){ShowWindow();tab.IsSelected=true;return;}
        if(command is "widgets-an" or "widgets-aus")SetWidgets(command=="widgets-an");
        if(command is "uhr-an" or "uhr-aus")SwitchWidget(panels[1],command=="uhr-an");
    }

    private static byte[] ReadClip(string path)
    {
        if(!Companion.LocalClip(path)||new FileInfo(path).Length>12*1024*1024)throw new IOException("Lokale WAV oder MP3 bis 12 MB auswählen.");
        using var audio=new AudioFileReader(path);
        ISampleProvider provider=audio;
        if(provider.WaveFormat.Channels==2)provider=new NAudio.Wave.SampleProviders.StereoToMonoSampleProvider(provider);
        if(provider.WaveFormat.Channels!=1)throw new IOException("Mono oder Stereo erforderlich.");
        var resampled=new NAudio.Wave.SampleProviders.WdlResamplingSampleProvider(provider,22050);
        using var buffer=new MemoryStream();
        using var writer=new BinaryWriter(buffer);
        var samples=new float[2048];
        int n;
        while((n=resampled.Read(samples,0,samples.Length))>0)
        {
            if(buffer.Length+n*2>22050*2*15)throw new IOException("Maximal 15 Sekunden pro Ansage.");
            for(int i=0;i<n;i++)writer.Write((short)(Math.Clamp(samples[i],-1f,1f)*32767));
        }
        if(buffer.Length<440)throw new IOException("Aufnahme ist leer oder zu kurz.");
        return buffer.ToArray();
    }
    private TabItem CompanionPage()
    {
        var host=new StackPanel();
        ((Panel)VoiceStudioHost.Parent).Children.Remove(VoiceStudioHost);
        host.Children.Add(VoiceStudioHost);
        var area=Section(host,"Eigene Aufnahmen");
        var note=LabelOps(""); note.TextWrapping=TextWrapping.Wrap;
        try{if(File.Exists(CompanionFile))companion=Companion.Parse(File.ReadAllText(CompanionFile));}
        catch(Exception ex){note.Text="Konfiguration nicht geladen · "+ex.Message;}
        void Save()
        {
            Atomic(CompanionFile,JsonSerializer.Serialize(companion));
            note.Text="Gespeichert · "+companion.Clips.Count+" Zuordnungen";
        }
        void Text(Panel panel,string line){var t=LabelOps(line);t.TextWrapping=TextWrapping.Wrap;panel.Children.Add(t);}
        Text(area,"Wähle eine passende lokale Aufnahme je Ansage. Nur Dateien verwenden, die du dafür nutzen darfst. Die normale Stimme bleibt für freie Texte, Zahlen, Warnungen hoher Priorität und fehlende Aufnahmen aktiv.");
        Option(area,"Eigene Aufnahmen für zugeordnete Ansagen verwenden",companion.UseClips,v=>SafeOps(()=>{companion.UseClips=v;Save();}));
        var calls=Companion.Calls;
        var pathLabel=LabelOps("");pathLabel.TextWrapping=TextWrapping.Wrap;
        var selected=calls[0];
        void Refresh()=>pathLabel.Text=companion.Clips.GetValueOrDefault(selected.Key,"Keine Aufnahme · normale Stimme");
        Choices(area,calls.Select(a=>a.German+"  ·  "+a.Key).ToArray(),0,i=>{selected=calls[i];Refresh();});
        area.Children.Add(pathLabel);Refresh();
        var buttons=new WrapPanel();area.Children.Add(buttons);
        var choose=new Button{Content="Aufnahme zuordnen",Margin=new Thickness(3)};
        buttons.Children.Add(choose);
        choose.Click+=async (_,_)=>{
            var dlg=new OpenFileDialog{Filter="Aufnahmen|*.wav;*.mp3"};
            if(dlg.ShowDialog(this)!=true)return;
            var target=selected;
            choose.IsEnabled=false;
            try
            {
                await Task.Run(()=>ReadClip(dlg.FileName));
                if(closing)return;
                companion.Clips[target.Key]=dlg.FileName;Save();Refresh();
            }catch(Exception ex){note.Text=ex.Message;}
            finally{choose.IsEnabled=true;}
        };
        Cmd(buttons,"Vorhören",()=>{
            if(busy){note.Text="Audio läuft bereits.";return;}
            if(!companion.Clips.TryGetValue(selected.Key,out var file)){note.Text="Erst eine Aufnahme zuordnen.";return;}
            note.Text="Hörprobe · "+selected.German;
            Speak(selected,true,clipPreview:file);
        });
        Cmd(buttons,"Zuordnung lösen",()=>SafeOps(()=>{companion.Clips.Remove(selected.Key);Save();Refresh();}));
        area.Children.Add(note);
        var va=Section(host,"Lokale CLIN-Befehle");
        Option(va,"Lokale CLIN-Befehle zulassen",companion.VoiceAttack,v=>SafeOps(()=>{companion.VoiceAttack=v;Save();}));
        Text(va,"Optionaler Programmaufruf mit den angezeigten Argumenten. CLIN muss laufen. Nur für lokale Anwendungen aktivieren, denen du vertraust.");
        void CopyField(string value){va.Children.Add(new TextBox{IsReadOnly=true,Text=value,Margin=new Thickness(3)});}
        CopyField(Environment.ProcessPath??"CLIN.FlightAssist.exe");
        string[] labels={"Cockpit öffnen","Telemetrie öffnen","Widgets öffnen","Hilfe öffnen","Uhr anzeigen","Uhr ausblenden","Widgets anzeigen","Widgets ausblenden"};
        var arg=new TextBox{IsReadOnly=true,Text="--clin cockpit",Margin=new Thickness(3)};
        Choices(va,labels,0,i=>arg.Text="--clin "+Companion.Commands[i]);va.Children.Add(arg);
        Text(va,"Die Uhr braucht ein aktives Layout. „Alle ausblenden“ und „Nur im Spiel“ bleiben wirksam. Kein Import fremder Makros und keine Eingaben ins Spiel.");
        return Page("Voice Studio",host);
    }
    private TabItem HelpPage(TabItem home,TabItem integration)
    {
        var body=new StackPanel();
        var page=Page("Hilfe",body);
        var tour=Section(body,"Erste Schritte");
        var text=LabelOps("");text.TextWrapping=TextWrapping.Wrap;tour.Children.Add(text);
        var nav=new WrapPanel();tour.Children.Add(nav);
        string[] steps={
            "Willkommen bei CLIN. Öffne das Cockpit und verbinde die lokale Telemetrie. Ohne Verbindung zeigen Instrumente fehlende Werte als Strich.",
            "Unter Bordcomputer kannst du Game.log auswählen. Der Pfad wird gespeichert. Prüfe bei mehreren Installationen den richtigen Spielzweig.",
            "Unter Copilot kannst du die Stimme vorhören. Unter Voice Studio lassen sich lokale Aufnahmen zuordnen und CLIN-Befehle aktivieren.",
            "Unter Widgets ein HUD anwenden oder Zusatzanzeigen einzeln aktivieren. Mit „Widget-Positionen bearbeiten“ platzieren und anschließend sperren. Tastenkürzel findest du unter Einstellungen und je Zusatzanzeige."
        };
        int index=0;
        var marker=Path.Combine(dataDir,"tutorial-v1.done");
        void Finish()=>SafeOps(()=>{Atomic(marker,"1");tour.Visibility=Visibility.Collapsed;home.IsSelected=true;});
        void Draw()
        {
            text.Text=$"{index+1} / {steps.Length}    {steps[index]}";
            nav.Children.Clear();
            if(index>0)Cmd(nav,"Zurück",()=>{index--;Draw();});
            if(index+1<steps.Length)Cmd(nav,"Weiter",()=>{index++;Draw();});
            Cmd(nav,index+1==steps.Length?"Zum Cockpit":"Überspringen",Finish);
        }
        Draw();
        if(File.Exists(marker))tour.Visibility=Visibility.Collapsed;
        else Loaded+=(_,_)=>page.IsSelected=true;
        var area=Section(body,"Hilfe durchsuchen");
        Cmd(area,"Tutorial erneut starten",()=>{index=0;Draw();tour.Visibility=Visibility.Visible;});
        var search=new TextBox{Margin=new Thickness(4),ToolTip="Suchbegriff eingeben"};
        area.Children.Add(search);
        var results=new StackPanel();area.Children.Add(results);
        string[] topics={
            "Telemetrie · Verbindung und Passphrase im Cockpit prüfen. Unter Aktiv wechselst du das Instrumentenlayout. Neue Gruppe fügt eine weitere Ansicht hinzu.",
            "Updates · Einstellungen → Zu den Updates → Version prüfen. Jetzt aktualisieren sichert das Profil, installiert das offizielle Update und startet CLIN neu. Die Prüfung beim Start ist optional.",
            "Game.log · Unter Bordcomputer die lokale Datei für LIVE, PTU oder EPTU wählen. Für die automatische Suche das Feld leeren und die Überwachung speichern.",
            "Gruppen · Gleichen Namen bei mehreren Widgets zuordnen. Beim Loslassen bewegen sich sichtbare, entsperrte Gruppenmitglieder mit. Leerer Name löst die Zuordnung.",
            "Layout · Unter Widgets ein HUD wählen oder duplizieren. Änderungen werden im aktiven HUD gespeichert. Unter Schiffszuordnung optional an das aktuelle Schiff binden. Die Automatik ist zunächst aus.",
            "Sprachprofil · Im Voice Studio die aktive Stimme in den Entwurf übernehmen. Profilstimme aktivieren lädt Sprache, Modell, Tempo und Lautstärke. Fehlende Modelle zuerst installieren.",
            "Stimmen · Kerstin Medium, Eva K, Ramona und Cori High kannst du unter Stimme einzeln auswählen. Modelle werden nur auf Wunsch geladen. Lessac wartet auf Lizenzklärung.",
            "Equalizer · Bass, Höhen, Wärme, Roboter und Funk sind getrennt regelbar. Original und Mit Profil vergleichen.",
            "HUD · Häkchen schalten einzelne Instrumente. Ein Klick auf den Namen öffnet die Einstellungen. Widgets AUS im Fenster oder Tray hat Vorrang. Ansagen bleiben aktiv.",
            "Zeit · Stoppuhr, Countdown, Erinnerung und Raffinerie unter Widgets auswählen. Minuten eingeben, hinzufügen und Stil wählen. Mehrere Timer sind möglich. Tray-Hinweise optional unter Meine HUD-Layouts aktivieren. Erinnerung erscheint für 30 Sekunden.",
            "Eigene Regeln · Bordcomputer → Eigene Regeln. Vorlage Essen oder Trinken wählen, Schwelle und Ansage anpassen, Aktiv anhaken und speichern. Zahlen in geschweiften Klammern übernehmen Messwerte. Fehlende Werte lösen keine Warnung aus.",
            "Buchungen · Verwaltung → Finanzen → Buchungsansagen. Alternativ unter Bordcomputer → Flugüberwachung und Quantum → Buchungen den Betrag, den Kontostand oder beides wählen und speichern. Erfassung unter Finanzen aktivieren.",
            "Ertrag · Bestätigte SDK-Änderungen während dieser CLIN-Laufzeit. Der Stundenertrag bezieht sich auf beobachtete Spielzeit. Privatmodus verbirgt Geld, Auftrag und letzte Ansage.",
            "Widgets · Uhr und Quantum benötigen ein Layout A, B oder C. Zum Verschieben entsperren oder die Positionen bearbeiten. Gesperrte Widgets lassen Klicks durch.",
            "Stimme · Für individuelles Tempo die globale Übernahme abwählen. Original und Klangprofil mit derselben Ansage vergleichen.",
            "Voice Studio · Eigene WAV- oder MP3-Dateien zuordnen. Im Klangbereich acht Hörproben vergleichen und eigene Klangprofile speichern.",
            "Tastenkürzel · Einstellungen öffnen, Belegung anklicken und Kombination drücken. Esc bricht ab. Die Taste für Ansagen schaltet nur CLIN stumm.",
            "Flugphase · Der Bordcomputer verwendet die Automatik. Manuelle Auswahl und Rückkehr zur Automatik findest du unter Erweiterte Einstellungen.",
            "Beenden · CLIN im Infobereich der Windows-Taskleiste mit Rechtsklick vollständig beenden, bevor du die Testversion wechselst."
        };
        void Find()
        {
            results.Children.Clear();
            foreach(var topic in topics.Where(t=>Companion.Match(t,search.Text)))
            {
                var t=LabelOps(topic);t.TextWrapping=TextWrapping.Wrap;t.Margin=new Thickness(5,9,5,9);results.Children.Add(t);
            }
            if(results.Children.Count==0)results.Children.Add(LabelOps("Keine Treffer. Versuche ein kürzeres Suchwort."));
        }
        search.TextChanged+=(_,_)=>Find();Find();
        Cmd(area,"Voice Studio öffnen",()=>integration.IsSelected=true);
        return page;
    }
}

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
        var result=buffer.ToArray();
        if(!result.Any(b=>b!=0))throw new IOException("Aufnahme enthält nur Stille.");
        return result;
    }
    private TabItem CompanionPage()
    {
        var host=new StackPanel();
        ((Panel)VoiceStudioHost.Parent).Children.Remove(VoiceStudioHost);
        InitFlightVoices(host);
        InitGreetings(host);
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
        var va=Section(host,"Lokale Befehle");
        Option(va,"Lokale Befehle zulassen",companion.VoiceAttack,v=>SafeOps(()=>{companion.VoiceAttack=v;Save();}));
        Text(va,"Optionaler Programmaufruf mit den angezeigten Argumenten. Flight Assist muss laufen. Nur für lokale Anwendungen aktivieren, denen du vertraust.");
        void CopyField(string value){va.Children.Add(new TextBox{IsReadOnly=true,Text=value,Margin=new Thickness(3)});}
        CopyField(Environment.ProcessPath??"CLIN.FlightAssist.exe");
        string[] labels={"Cockpit öffnen","Telemetrie öffnen","Widgets öffnen","Hilfe öffnen","Uhr anzeigen","Uhr ausblenden","Widgets anzeigen","Widgets ausblenden"};
        var arg=new TextBox{IsReadOnly=true,Text="--flight-assist cockpit",Margin=new Thickness(3)};
        Choices(va,labels,0,i=>arg.Text="--flight-assist "+Companion.Commands[i]);va.Children.Add(arg);
        Text(va,"Die Uhr braucht ein aktives Layout. „Alle ausblenden“ und „Nur im Spiel“ bleiben wirksam. Kein Import fremder Makros und keine Eingaben ins Spiel.");
        return Page("Voice Studio",host);
    }
    private Action? showDisplayTour;
    private TabItem HelpPage(TabItem home,TabItem integration)
    {
        var body=new StackPanel();
        var page=Page("Hilfe",body);
        var links=new WrapPanel{Margin=new Thickness(5)};body.Children.Add(links);
        var tour=Section(body,"Tutorial");
        var card=(Border)tour.Parent;
        var title=LabelOps("");title.Foreground=bronze;tour.Children.Add(title);
        var text=LabelOps("");text.TextWrapping=TextWrapping.Wrap;tour.Children.Add(text);
        var nav=new WrapPanel();tour.Children.Add(nav);
        var steps=HelpCatalog.Intro;
        int index=0;
        var marker=Path.Combine(dataDir,"tutorial-v1.done");
        void Finish()
        {
            if(steps==HelpCatalog.Intro)SafeOps(()=>Atomic(marker,"1"));
            card.Visibility=Visibility.Collapsed;
            if(steps==HelpCatalog.Intro)home.IsSelected=true;else displayTab.IsSelected=true;
        }
        void Draw()
        {
            title.Text=(steps==HelpCatalog.Intro?"Erste Schritte":"Displays")+"   ·   "+(index+1)+" / "+steps.Length;
            text.Text=steps[index];nav.Children.Clear();
            if(index>0)Cmd(nav,"Zurück",()=>{index--;Draw();});
            if(index+1<steps.Length)Cmd(nav,"Weiter",()=>{index++;Draw();});
            if(steps==HelpCatalog.Tour&&index==0){
                void Shortcut(string title,string topic){
                    int target=HelpCatalog.TourStep(topic);
                    if(target>=0)Cmd(nav,title,()=>{index=target;Draw();});
                }
                Shortcut("Heimnetz merken","Heimnetz");
                Shortcut("Android-Zertifikat","Android");
                Shortcut("Direkt zum Editor","Editor");
                Shortcut("Zum PC-Designer","PC-Designer");Shortcut("Crew Link","Crew Link");Shortcut("Flight Deck","Flight Deck");Shortcut("Energie","Energie");Shortcut("Ship Commander","Ship Commander");
            }
            if(steps==HelpCatalog.Intro&&index==steps.Length-1)Cmd(nav,"Displays-Tour",()=>{
                SafeOps(()=>Atomic(marker,"1"));Start(HelpCatalog.Tour);
            });
            Cmd(nav,index+1<steps.Length?"Überspringen":steps==HelpCatalog.Intro?"Zum Cockpit":"Zu Displays",Finish);
        }
        void Start(string[] list)
        {
            steps=list;index=0;card.Visibility=Visibility.Visible;Draw();
            page.IsSelected=true;((ScrollViewer)page.Content).ScrollToTop();
        }
        showDisplayTour=()=>Start(HelpCatalog.Tour);
        Cmd(links,"Tutorial erneut starten",()=>Start(HelpCatalog.Intro));
        Cmd(links,"Displays-Tour",showDisplayTour);
        Cmd(links,"Displays öffnen",()=>displayTab.IsSelected=true);
        foreach(var label in new[]{"Warntöne","Flugbuch"})Cmd(links,label+" öffnen",()=>{
            if(Tabs.Items.OfType<TabItem>().FirstOrDefault(t=>t.Header?.ToString()==label) is {} target)target.IsSelected=true;
        });
        Cmd(links,"Voice Studio öffnen",()=>integration.IsSelected=true);
        Cmd(links,"Begrüßung öffnen",()=>OpenGreetings(integration));
        Draw();
        if(File.Exists(marker))card.Visibility=Visibility.Collapsed;
        else Loaded+=(_,_)=>page.IsSelected=true;
        Cmd(links,T("Programminfos","About"),()=>MessageBox.Show(this,
            "Flight Assist "+RunningVersion+"\n\n"+T("Von und für CLIN entwickelt.\nInoffizielle Begleitsoftware für Star Citizen. Lokale Telemetrie und separate Freigaben für manuelle SDK-Aktionen und Windows-Pip-Tasten.",
            "Built by and for CLIN.\nUnofficial companion for Star Citizen. Local telemetry and separate permissions for manual SDK actions and Windows pip keys."),
            T("Programminfos","About"),MessageBoxButton.OK,MessageBoxImage.Information));
        var area=Section(body,"Hilfe durchsuchen");
        var search=new TextBox{Margin=new Thickness(4),ToolTip="Mehrere Suchwörter möglich"};
        System.Windows.Automation.AutomationProperties.SetName(search,"Hilfe durchsuchen");
        area.Children.Add(search);
        var chips=new WrapPanel();area.Children.Add(chips);
        foreach(var key in new[]{"Alle","Flight Deck","Ship Commander","Crew Link","Warntöne","Warnton-Designer","Flugbuch","Blackbox","Nachflugbericht","Ansagendiagnose","Displays","PC-Designer","Vorlagen","Verlauf","Landeassistent","QR","Automatik","Begrüßung","Stimme","Boost","Widgets"})
            Cmd(chips,key,()=>{search.Text=key=="Alle"?"":key;search.Focus();search.SelectAll();});
        var count=LabelOps("");area.Children.Add(count);
        var results=new StackPanel();area.Children.Add(results);
        void Find()
        {
            results.Children.Clear();
            foreach(var topic in HelpCatalog.Search(search.Text))
            {
                var t=LabelOps(topic);t.TextWrapping=TextWrapping.Wrap;t.Margin=new Thickness(5,9,5,9);results.Children.Add(t);
            }
            count.Text=results.Children.Count==0?"Keine Treffer. Versuche ein kürzeres Suchwort.":results.Children.Count+" Hilfetexte";
        }
        search.TextChanged+=(_,_)=>Find();Find();
        return page;
    }
}

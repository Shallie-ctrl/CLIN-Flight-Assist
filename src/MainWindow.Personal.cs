using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using Microsoft.Win32;
using System.Net.Http;
namespace Clin.FlightAssist;
public partial class MainWindow
{
    private Personal custom=>prefs.Personalization;
    private FlightSession session=new();
    private bool configuring,english;
    private string T(string de,string en)=>english?en:de;
    private string Label(string profile)=>profile=="Custom"?T("Benutzerdefiniert","Custom"):profile;
    private void SetupPersonal()
    {
        configuring=true;
        Presets.ItemsSource=Personal.Names.Select(Label).ToList();
        Presets.SelectedIndex=Array.IndexOf(Personal.Names,custom.Profile);
        ShipMap.ItemsSource=new[]{T("Automatisch / Standardprofil","Automatic / base profile")}.Concat(Personal.Names.Select(Label)).ToArray();
        ShipMap.SelectedIndex=Array.IndexOf(Personal.Names,custom.Ships.GetValueOrDefault(shipClass,""))+1;
        LearnBox.IsChecked=custom.Learn;ModeAuto.IsChecked=custom.AutoMode;KeyBox.IsChecked=custom.Hotkey;
        ChimeBox.IsChecked=custom.Chime;UiEN.IsChecked=custom.EnglishUI;
        ReloadDevices(this,new RoutedEventArgs());
        NormalMix.Value=custom.Routine;AlertMix.Value=custom.Critical;
        UpdateMix();
        configuring=false;
    }
    private void UpdateMix()
    {
        MixLabel.Text=T("Status","Status")+" · "+NormalMix.Value+" %";
        CriticalLabel.Text=T("Warnungen","Warnings")+" · "+AlertMix.Value+" %";
    }
    private void ReloadDevices(object sender,RoutedEventArgs e)
    {
        var devices=Devices();
        AudioDevice.ItemsSource=new[]{T("Windows-Standard","Windows default")}.Concat(devices).ToArray();
        AudioDevice.SelectedIndex=Array.IndexOf(devices,custom.Device)+1;
    }
    private void ReadPersonal()
    {
        custom.Hotkey=KeyBox.IsChecked==true;custom.Chime=ChimeBox.IsChecked==true;
        custom.Routine=(int)NormalMix.Value;custom.Critical=(int)AlertMix.Value;
        custom.Device=AudioDevice.SelectedIndex>0?AudioDevice.SelectedItem?.ToString()??"":"";
        custom.EnglishUI=UiEN.IsChecked==true;InstallKey();
        if(custom.EnglishUI!=english)MessageBox.Show(this,T("Sprache nach Neustart aktiv.","Language changes after restart."));
    }
    private void PersistSafe()
    {
        try{Persist();}catch{MessageBox.Show(this,T("Speichern fehlgeschlagen.","Could not save settings."));}
    }
    private void PresetChanged(object sender,SelectionChangedEventArgs e)
    {
        if(configuring||!ready||Presets.SelectedIndex<0)return;
        lock(gate){custom.Profile=Personal.Names[Presets.SelectedIndex];epoch++;}
        backlog.Clear();BuildCues();PersistSafe();
    }
    private void QuickSave(object sender,RoutedEventArgs e)
    {
        lock(gate){custom.AutoMode=ModeAuto.IsChecked==true;custom.Learn=LearnBox.IsChecked==true;epoch++;}
        PersistSafe();
    }
    private void AcceptOffset(string ship,double value)
    {
        lock(gate)
        {
            if(!custom.Learn||closing||demo||latest?.ShipClass!=ship||!latest.Landed||clock.Elapsed.TotalSeconds-received>=1.5)return;
            prefs.Offsets[ship]=value;
        }
        if(shipClass==ship)OffsetBox.Text=Format(value);
        PersistSafe();Log(T("Radar-Offset gelernt","Learned radar offset")+" · "+ship+" · "+Format(value)+" m");
    }
    private void ClearStats(object sender,RoutedEventArgs e){lock(gate)session=new();}
    private void ShowStats(FlightSample? frame)
    {
        lock(gate)
        {
            var name=Label(custom.Select(frame));
            Actual.Text=T("Aktiv","Active")+" · "+name+"   /   "+T("Bearbeitung","Editing")+" · "+Label(custom.Profile);
            SessionLabel.Text=name+"   ·   "+T("Flugzeit","Flight time")+" "+TimeSpan.FromSeconds(session.Seconds).ToString(@"hh\:mm\:ss")+
                "   ·   ≈ "+(session.Metres/1000).ToString("N1")+" km   ·   Max "+session.Max.ToString("N1")+" m/s";
        }
    }
    private void BuildCues()
    {
        filters.Clear();CuePanel.Children.Clear();
        var all=Personal.Landing.Concat(Cue.All.Select(c=>c.Call()));
        foreach(var group in all.GroupBy(a=>Cue.ById.TryGetValue(a.Key,out var c)?c.Group:"Landeassistent"))
        {
            var panel=new StackPanel{Margin=new Thickness(7,3,0,5)};
            var exp=new Expander{Header=Translate(group.Key),Content=panel,IsExpanded=group.Key=="Quantum",
                Foreground=Brushes.PaleTurquoise,Margin=new Thickness(0,4,0,3)};
            CuePanel.Children.Add(exp);
            foreach(var a in group)
            {
                string choice=custom.Profile+"/"+a.Key;
                var row=new DockPanel{Margin=new Thickness(0,1,0,1)};
                var check=new CheckBox{Content=english?a.English:a.German,IsChecked=custom.Allows(custom.Profile,a,prefs)};
                var test=new Button{Content=T("Anhören","Listen"),Padding=new Thickness(9,4,9,4)};
                var edit=new Button{Content=T("Bearbeiten","Edit"),Padding=new Thickness(9,4,9,4)};
                var sub=new StackPanel{Visibility=Visibility.Collapsed,Margin=new Thickness(14,3,12,12)};
                var en=new TextBox{Text=custom.Texts.GetValueOrDefault("en/"+a.Key,a.English),MaxLength=160};
                var de=new TextBox{Text=custom.Texts.GetValueOrDefault("de/"+a.Key,a.German),MaxLength=160};
                var gain=new Slider{Maximum=100,Value=custom.Gains.GetValueOrDefault(a.Key,100),TickFrequency=5,IsSnapToTickEnabled=true};
                var caption=new TextBlock{Text=T("Lautstärke","Volume")+" · "+gain.Value+" %"};
                gain.ValueChanged+=(_,_)=>caption.Text=T("Lautstärke","Volume")+" · "+gain.Value+" %";
                var save=new Button{Content=T("Übernehmen","Apply")};
                var reset=new Button{Content=T("Zurücksetzen","Reset")};
                sub.Children.Add(new TextBlock{Text="English"});sub.Children.Add(en);
                sub.Children.Add(new TextBlock{Text="Deutsch"});sub.Children.Add(de);
                var ipa=new TextBox{MaxLength=200,Text=custom.Ipa.GetValueOrDefault(a.Key,"")};
                if(a.Key!="height")
                {
                    var copy=new Button{Content=T("Original-Lautschrift einsetzen","Insert original IPA"),HorizontalAlignment=HorizontalAlignment.Left};
                    copy.Click+=(_,_)=>ipa.Text=Pronunciation.For(a.English);
                    sub.Children.Add(new TextBlock{Text=T("HFC · Englische Lautschrift (IPA) hat Vorrang vor Freitext","HFC · English IPA overrides free text")});
                    sub.Children.Add(ipa);sub.Children.Add(copy);
                }
                var block=new StackPanel();block.Children.Add(row);block.Children.Add(sub);
                filters.Add(term=>{
                    var match=string.Join(" ",a.Key,a.English,a.German,group.Key,Translate(group.Key),en.Text,de.Text,ipa.Text).Contains(term,StringComparison.OrdinalIgnoreCase);
                    block.Visibility=match?Visibility.Visible:Visibility.Collapsed;
                });
                sub.Children.Add(caption);sub.Children.Add(gain);
                var actions=new WrapPanel{Margin=new Thickness(0,8,0,0)};actions.Children.Add(save);actions.Children.Add(reset);sub.Children.Add(actions);
                check.Click+=(_,_)=>{
                    lock(gate)custom.Choices[choice]=check.IsChecked==true;
                    backlog.RemoveAll(b=>b.Call.Key==a.Key);PersistSafe();
                };
                edit.Click+=(_,_)=>sub.Visibility=sub.Visibility==Visibility.Visible?Visibility.Collapsed:Visibility.Visible;
                save.Click+=async (_,_)=>{
                    string phonemes=ipa.Text.Trim();
                    if(a.Key=="height"&&(!en.Text.Contains("{m}")||!de.Text.Contains("{m}"))){MessageBox.Show(this,T("Bitte {m} für die Höhe einsetzen.","Include {m} for altitude."));return;}
                    if(phonemes.Length>0)
                    {
                        if(!await PrepareIpa(phonemes,piper)){MessageBox.Show(this,T("Lautschrift oder HFC-Modell prüfen.","Check IPA or HFC model."));return;}
                        custom.Ipa[a.Key]=phonemes;
                    }
                    else custom.Ipa.Remove(a.Key);
                    void Set(string key,string value,string standard)
                    {
                        if(string.IsNullOrWhiteSpace(value)||value.Trim()==standard)custom.Texts.Remove(key);else custom.Texts[key]=value.Trim();
                    }
                    Set("en/"+a.Key,en.Text,a.English);Set("de/"+a.Key,de.Text,a.German);
                    custom.Gains[a.Key]=(int)gain.Value;PersistSafe();sub.Visibility=Visibility.Collapsed;
                };
                reset.Click+=(_,_)=>{
                    ipa.Clear();custom.Ipa.Remove(a.Key);en.Text=a.English;de.Text=a.German;gain.Value=100;
                    lock(gate)custom.Choices.Remove(choice);
                    check.IsChecked=custom.Allows(custom.Profile,a,prefs);
                    custom.Texts.Remove("en/"+a.Key);custom.Texts.Remove("de/"+a.Key);custom.Gains.Remove(a.Key);
                    PersistSafe();
                };
                test.Click+=(_,_)=>{
                    if(liveAudio&&priority>=3)return;
                    StopSpeech();Speak(a.Key=="height"?new("height","100 meters","100 Meter",1):a,true);
                };
                DockPanel.SetDock(test,Dock.Right);DockPanel.SetDock(edit,Dock.Right);
                row.Children.Add(test);row.Children.Add(edit);row.Children.Add(check);panel.Children.Add(block);
            }
        }
        RunSearch();
    }
    private async System.Threading.Tasks.Task<bool> PrepareIpa(string ipa,PiperCache cache)
    {
        try
        {
            if(cache.Problem.Length>0||ipa.IndexOfAny(new[]{'^','$','_'})>=0)return false;
            await cache.Prepare(new[]{"ipa:"+ipa},audioLife.Token);
            return !closing&&cache==piper;
        }
        catch{return false;}
    }
    [DllImport("user32.dll",SetLastError=true)] private static extern bool RegisterHotKey(IntPtr hwnd,int id,uint modifiers,uint key);
    [DllImport("user32.dll")]private static extern bool UnregisterHotKey(IntPtr hwnd,int id);
    private HwndSource? keySource;
    private void RemoveKey()
    {
        if(keySource==null)return;
        UnregisterHotKey(keySource.Handle,3217);keySource.RemoveHook(KeyEvent);keySource=null;
    }
    private void InstallKey()
    {
        RemoveKey();KeyLabels();if(!custom.Hotkey||custom.Keys[0]==0)return;
        var source=HwndSource.FromHwnd(new WindowInteropHelper(this).Handle);
        if(source==null||!Bind(source.Handle,3217,custom.Keys[0]))
        {
            KeyBox.IsChecked=false;custom.Hotkey=false;
            MessageBox.Show(this,KeyName(custom.Keys[0])+T(" ist bereits belegt."," is unavailable."));return;
        }
        keySource=source;source.AddHook(KeyEvent);
    }
    private IntPtr KeyEvent(IntPtr hwnd,int message,IntPtr w,IntPtr l,ref bool handled)
    {
        if(listening<0&&message==0x312&&w.ToInt32()==3217)
        {
            handled=true;EnabledBox.IsChecked=EnabledBox.IsChecked!=true;
            tray.ShowBalloonTip(1000,"CLIN",prefs.Enabled?T("Ansagen aktiv","Voice on"):T("Stumm","Muted"),System.Windows.Forms.ToolTipIcon.Info);
        }
        return IntPtr.Zero;
    }
    private void Export(object sender,RoutedEventArgs e)
    {
        var dialog=new SaveFileDialog{Filter="JSON|*.json",FileName="CLIN-Flight-Assist.json"};
        if(dialog.ShowDialog(this)!=true)return;
        try{File.WriteAllText(dialog.FileName,JsonSerializer.Serialize(prefs,new JsonSerializerOptions{WriteIndented=true}));}
        catch(Exception ex){MessageBox.Show(this,ex.Message);}
    }
    private void Import(object sender,RoutedEventArgs e)
    {
        var dialog=new OpenFileDialog{Filter="JSON|*.json"};
        if(dialog.ShowDialog(this)!=true)return;
        try
        {
            if(new FileInfo(dialog.FileName).Length>1048576)throw new InvalidDataException();
            var json=File.ReadAllText(dialog.FileName);
            using var doc=JsonDocument.Parse(json);
            if(!doc.RootElement.TryGetProperty("Heights",out _))throw new InvalidDataException();
            var p=JsonSerializer.Deserialize<Preferences>(json)??throw new InvalidDataException();
            if(!BoostStep.Valid(p.BoostSteps)||!p.PlansValid()||p.Personalization?.Valid()!=true||p.Options==null||p.Offsets==null||p.Heights==null||p.Heights.Length>1000||
                p.Levels().Length is 0 or >100||p.Offsets.Values.Any(v=>v<0||v>500)||p.Volume is <0 or >100||p.Rate is <75 or >135||
                p.SinkLimit is <1 or >1000||p.WarningHeight is <10 or >10000||p.GearHeight is <5 or >10000||
                p.PullUpSeconds is <1 or >20||p.RepeatSeconds is <2 or >120)throw new InvalidDataException();
            if(MessageBox.Show(this,T("Gespeicherte Einstellungen ersetzen?","Replace saved settings?"),"CLIN",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
            lock(gate){prefs=p;ResetRules();}
            ready=false;ReadSettingsToUi();SetupPersonal();SetupChecks();ReloadEditors();BuildCues();ready=true;InstallKey();BindWidgets();
            OffsetBox.Text=Format(prefs.Offsets.GetValueOrDefault(shipClass));
            StopSpeech();piper=VoiceCache(prefs.Rate,custom.Model);Warm(false);PersistSafe();
            MessageBox.Show(this,T("Importiert. Bei Sprachwechsel neu starten.","Imported. Restart if the interface language changed."));
        }
        catch{ready=true;MessageBox.Show(this,T("Import fehlgeschlagen. JSON prüfen.","Import failed. Check the JSON file."));}
    }
    private Uri? releaseUri;
    private void OpenRelease(object sender,RoutedEventArgs e)
    {
        if(releaseUri==null)return;
        if(MessageBox.Show(this,releaseUri.AbsoluteUri,T("Im Browser öffnen?","Open in browser?"),MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
        try{System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(releaseUri.AbsoluteUri){UseShellExecute=true});}
        catch{UpdateState.Text=T("Browser nicht verfügbar.","Browser unavailable.");}
    }
    private string SourcePath=>Path.Combine(dataDir,"github.txt");
    private void LoadSource()
    {
        try
        {
            var path=File.Exists(SourcePath)?SourcePath:Path.Combine(AppContext.BaseDirectory,"github.txt");
            UpdateUrl.Text=File.Exists(path)?File.ReadAllText(path).Trim():OfficialRepo;
        }
        catch{UpdateState.Text=T("Quelle nicht lesbar.","Cannot read source.");}
    }
    private void ResetOffer()
    {
        releaseUri=null;offer=null;
        DownloadUpdate.IsEnabled=false;ReleasePage.Visibility=Visibility.Collapsed;
        ReleaseNotes.Inlines.Clear();UpdateState.Text="";
        ShowVersion(null);
    }
    private void ShowVersion(UpdateOffer? current)
    {
        var size=current?.Bytes>0?$"    ·    {current.Bytes/1048576d:N1} MiB":"";
        versionInfo.Text=T("Installiert","Installed")+$"   {RunningVersion}     ·     "+
            T("Veröffentlicht","Published")+"   "+(current?.Version.ToString()??"—")+size;
    }
    private async void CheckVersion(object sender,RoutedEventArgs e)
    {
        if(!UpdateCheckButton.IsEnabled||fetch!=null||closing)return;
        ResetOffer();
        var text=UpdateUrl.Text.Trim().TrimEnd('/');
        const string prefix="https://github.com/";
        var repo=text.StartsWith(prefix,StringComparison.OrdinalIgnoreCase)?text[prefix.Length..]:text;
        bool github=System.Text.RegularExpressions.Regex.IsMatch(repo,@"\A[A-Za-z0-9][A-Za-z0-9-]{0,38}/[A-Za-z0-9_][A-Za-z0-9_.-]{0,99}\z");
        var target=github?$"https://api.github.com/repos/{repo}/releases/latest":text;
        if(!Uri.TryCreate(target,UriKind.Absolute,out var uri)||uri.Scheme!="https"||uri.UserInfo.Length!=0)
        {UpdateState.Text=T("GitHub-Konto/Repository oder HTTPS-Adresse angeben.","Enter GitHub owner/repo or HTTPS address.");return;}
        UpdateCheckButton.IsEnabled=UpdateUrl.IsEnabled=false;
        UpdateState.Text=T("Prüfe …","Checking …");
        try
        {
            using var client=new HttpClient(new HttpClientHandler{AllowAutoRedirect=false,UseCookies=false}){Timeout=TimeSpan.FromSeconds(15),MaxResponseContentBufferSize=524288};
            client.DefaultRequestHeaders.UserAgent.ParseAdd("CLIN-Flight-Assist/"+RunningVersion);
            client.DefaultRequestHeaders.CacheControl=new System.Net.Http.Headers.CacheControlHeaderValue{NoCache=true};
            using var data=JsonDocument.Parse(await client.GetStringAsync(uri,audioLife.Token));
            if(closing)return;
            var current=UpdateOffer.Parse(data.RootElement,RunningVersion,github,repo);
            if(github)
            {
                releaseUri=new Uri($"https://github.com/{repo}/releases/latest");
                try{Directory.CreateDirectory(dataDir);File.WriteAllText(SourcePath,repo);}catch{Log(T("Quelle nicht gespeichert.","Source not saved."));}
            }
            else if(data.RootElement.TryGetProperty("page",out var page)&&
                Uri.TryCreate(page.GetString(),UriKind.Absolute,out var address)&&address.Scheme=="https"&&
                address.UserInfo.Length==0&&address.IdnHost==uri.IdnHost&&address.Port==uri.Port)releaseUri=address;
            if(releaseUri!=null)ReleasePage.Visibility=Visibility.Visible;
            ShowVersion(current);
            if(current.Notes.Length>0&&current.State!=ReleaseState.LocalAhead)
            {
                ReleaseNotes.Inlines.Add(new System.Windows.Documents.Bold(new System.Windows.Documents.Run(T("Änderungen in ","Changes in ")+current.Version)));
                foreach(var line in current.Notes.Split('\n'))
                {
                    ReleaseNotes.Inlines.Add(new System.Windows.Documents.LineBreak());
                    int split=line.IndexOf("https://",StringComparison.Ordinal);
                    if(split>0&&line[..split].TrimEnd().EndsWith(":"))
                    {
                        ReleaseNotes.Inlines.Add(new System.Windows.Documents.Bold(new System.Windows.Documents.Run(line[..split])));
                        ReleaseNotes.Inlines.Add(new System.Windows.Documents.Run(line[split..]));
                    }
                    else ReleaseNotes.Inlines.Add(new System.Windows.Documents.Run(line));
                }
            }
            UpdateState.Text=current.State switch{
                ReleaseState.Current=>T("Du verwendest die aktuelle Version.","You are up to date."),
                ReleaseState.LocalAhead=>T("Deine lokale Version ist neuer als die veröffentlichte Version.","Your local version is newer than the published release."),
                ReleaseState.Waiting=>T("Update noch nicht verfügbar. Installer oder Prüfsumme fehlt oder ist ungültig.","Installer or checksum unavailable or invalid."),
                ReleaseState.External=>T("Neuere Version gemeldet. Installation nur aus dem offiziellen Repository.","Newer version reported. Only official releases can be installed."),
                _=>T("Update verfügbar. Ein Klick sichert deine Daten, installiert das unsignierte Setup und startet CLIN neu. Änderungen vorher speichern.",
                     "Update available. One click backs up your data, installs the unsigned setup and restarts CLIN. Save edits first.")};
            if(current.State==ReleaseState.Ready)
            {
                if(dataDir!=regularDir){UpdateState.Text=T("Update verfügbar · Installation im Testprofil gesperrt.","Update available · installation disabled in test profile.");return;}
                var installPath=UpdateInstaller.Target();
                UpdateInstaller.CheckTarget(installPath,current.Version);
                UpdateState.Text+="\n"+T("Installationsziel · ","Install location · ")+installPath;
                offer=current;DownloadUpdate.IsEnabled=true;
                if(AutoCheck.IsChecked==true)tray.ShowBalloonTip(5000,"CLIN Flight Assist",T("Update verfügbar · Einstellungen · ","Update available · Settings · ")+current.Version,System.Windows.Forms.ToolTipIcon.Info);
            }
        }
        catch(IOException ex) when(releaseUri!=null)
        {
            offer=null;DownloadUpdate.IsEnabled=false;
            UpdateState.Text=ex.Message;
        }
        catch(Exception ex)
        {
            ResetOffer();
            UpdateState.Text=T("Update-Prüfung derzeit nicht möglich. Verbindung und Quelle prüfen.","Update check unavailable. Check connection and source.");
            Log("Update · "+ex.GetType().Name);
        }
        finally
        {
            lastCheck.Text=T("Letzte Prüfung · ","Last check · ")+DateTime.Now.ToString("g");
            UpdateCheckButton.IsEnabled=UpdateUrl.IsEnabled=true;
        }
    }
}

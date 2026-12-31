using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using Forms=System.Windows.Forms;

namespace Clin.FlightAssist;

public partial class MainWindow
{
    private sealed record DisplayPrefs(string[] Startup,bool Money=false,string Address="",bool StartNetwork=false,bool Enabled=true,bool Navigation=false,bool Missions=false,Dictionary<string,MonitorStart>? Monitors=null);
    private DisplayPrefs displayPrefs=new(Array.Empty<string>());
    private readonly DisplayFeed displayFeed=new();
    private bool SubmitPlan(string device,Link.PlanEdit edit)
    {
        if(!displaysOn||closing||demo||PrivateView.IsChecked==true||displayFeed.CrewJson==null||
            !displayFeed.Permitted(device)||!Link.PlanCatalog.Valid(edit)||crewClient?.View is not {Plan:{} p} b||
            !b.Admin&&edit.Op is not ("report" or "mark")||edit.Session!=p.Session||edit.Revision!=p.Revision)return false;
        return crewClient.Send(new("plan",Edit:edit));
    }
    private readonly Dictionary<string,Window> displayWindows=new();
    private readonly Dictionary<string,Window> designWindows=new();
    private DisplayServer? displayServer;
    private DisplayAccess? displayAccess;
    private X509Certificate2? displayCertificate;
    private readonly TextBlock displayNote=LabelOps("");
    private readonly StackPanel displayScreens=new(),displayDevices=new();
    private readonly DispatcherTimer displayTicker=new(){Interval=TimeSpan.FromSeconds(1)};
    private readonly Image displayQr=new(){Width=246,Height=246,HorizontalAlignment=HorizontalAlignment.Left,Visibility=Visibility.Collapsed};
    private readonly TextBlock displayCountdown=LabelOps(""),displayPin=LabelOps("");
    private readonly ComboBox displayAddress=new(){MinWidth=185,Margin=new Thickness(4)};
    private DateTimeOffset displayExpiry;
    private Button startDisplay=null!,inviteDisplay=null!,clearDisplay=null!;
    private bool displayBusy,refreshingAddresses;
    private TabItem displayTab=null!;
    private string displaySignature="",deviceSignature="";
    private string DisplayPath(string file)=>Path.Combine(dataDir,"Displays",file);
    private bool displayReadOnly;
    private static void DisplayOption(Panel host,string title,bool initial,Func<bool,bool> apply)
    {
        var box=new CheckBox{Content=title,IsChecked=initial,Margin=new Thickness(6),Foreground=ivory};
        box.Click+=(_,_)=>{if(!apply(box.IsChecked==true))box.IsChecked=box.IsChecked!=true;};
        host.Children.Add(box);
    }
    private bool SaveDisplayPrefs(DisplayPrefs next)
    {
        if(displayReadOnly){displayNote.Text=T("Displayeinstellungen schreibgeschützt.","Display settings read-only.");return false;}
        try{Atomic(DisplayPath("settings.json"),JsonSerializer.Serialize(next));displayPrefs=next;return true;}
        catch(Exception ex){displayNote.Text=ex.Message;return false;}
    }
    private static string[] PrivateInterfaces()=>NetworkInterface.GetAllNetworkInterfaces()
        .Where(x=>x.OperationalStatus==OperationalStatus.Up&&x.NetworkInterfaceType is NetworkInterfaceType.Ethernet or NetworkInterfaceType.Wireless80211)
        .SelectMany(x=>x.GetIPProperties().UnicastAddresses).Select(x=>x.Address)
        .Where(DisplayAccess.Private).Select(x=>x.ToString()).Distinct().ToArray();
    private void RefreshAddresses()
    {
        try{
            refreshingAddresses=true;
            string? old=displayAddress.SelectedItem as string??displayPrefs.Address;
            var addresses=PrivateInterfaces();
            displayAddress.ItemsSource=addresses;
            displayAddress.SelectedItem=addresses.Contains(old)?old:string.IsNullOrEmpty(old)?addresses.FirstOrDefault():null;
            if(displayAddress.SelectedItem==null&&addresses.Length>0)displayNote.Text=T("Bisherige IP fehlt. Bitte Heimnetzadresse neu auswählen.","Previous address missing. Select the LAN address.");
        }catch(Exception ex){displayNote.Text=ex.Message;}
        finally{refreshingAddresses=false;}
    }
    private TabItem DisplaysPage()
    {
        var outer=new StackPanel{Margin=new Thickness(14)};
        var host=new StackPanel();
        var tab=new TabItem{Header="Displays",Content=new ScrollViewer{Content=outer,VerticalScrollBarVisibility=ScrollBarVisibility.Auto}};
        displayTab=tab;
        void Note(Panel parent,string line){var t=LabelOps(line);t.TextWrapping=TextWrapping.Wrap;parent.Children.Add(t);}
        foreach(var t in new[]{displayNote,displayPin,displayCountdown})t.TextWrapping=TextWrapping.Wrap;
        outer.Children.Add(displayNote);
        var quick=new WrapPanel();host.Children.Add(quick);
        Cmd(quick,T("Displays-Tour","Display tutorial"),()=>showDisplayTour?.Invoke());
        try{
            var path=DisplayPath("settings.json");
            if(!File.Exists(path))displayPrefs=new(Array.Empty<string>(),Enabled:false);
            else displayPrefs=JsonSerializer.Deserialize<DisplayPrefs>(File.ReadAllText(path))??throw new InvalidDataException();
            if(displayPrefs.Startup==null||displayPrefs.Startup.Length>32||displayPrefs.Startup.Any(string.IsNullOrWhiteSpace)||displayPrefs.Address==null)throw new InvalidDataException();
        }
        catch(Exception ex)
        {
            displayPrefs=new(Array.Empty<string>(),Enabled:false);
            // Never overwrite an unreadable file or start the network on fallback values.
            var backup="settings.damaged-"+Guid.NewGuid().ToString("N")+".json";
            try
            {
                if(ex is not (JsonException or InvalidDataException))throw new IOException(ex.Message);
                File.Copy(DisplayPath("settings.json"),DisplayPath(backup),false);
                displayNote.Text=T("Displayeinstellungen ungültig. Sicherung unter Displays/","Invalid display settings. Backup in Displays/")+backup;
            }
            catch(Exception copy){displayReadOnly=true;displayNote.Text=T("Displayeinstellungen schreibgeschützt · ","Display settings read-only · ")+copy.Message;}
        }
        try{
            var devicePath=DisplayPath("devices.json");
            displayAccess=new DisplayAccess(File.Exists(devicePath)?File.ReadAllText(devicePath):"[]",json=>Atomic(devicePath,json));
        }
        catch(Exception ex){displayNote.Text="Heimnetz deaktiviert · devices.json · "+ex.Message;}
        displaysOn=displayPrefs.Enabled;
        var master=new CheckBox{Content="Zusatzanzeigen aktivieren · Monitor, Tablet und Handy",Margin=new Thickness(8),IsChecked=displaysOn,Foreground=ivory};
        outer.Children.Add(master);outer.Children.Add(host);
        host.Visibility=displaysOn?Visibility.Visible:Visibility.Collapsed;
        master.Click+=async (_,_)=>{
            bool enabled=master.IsChecked==true;
            bool stored=SaveDisplayPrefs(displayPrefs with{Enabled=enabled});
            if(!stored&&enabled){master.IsChecked=false;return;}
            master.IsEnabled=false;
            lock(gate){displaysOn=enabled;displayFeed.Reset();}
            host.Visibility=enabled?Visibility.Visible:Visibility.Collapsed;
            try
            {
                if(enabled){RefreshAddresses();Screens(true);Devices(true);displayTicker.Start();displayNote.Text="Zusatzanzeigen aktiv · Geräte und Monitore auswählen.";await ArmNetwork();}
                else
                {
                    lanStartup.Cancel();ClearLiveControls();ClearDisplayQr();displayTicker.Stop();HideBackup();CloseDesigners();CloseDisplays();fleetControl.Clear();fleetLast="";
                    if(displayServer!=null)await ToggleNetwork();
                    fleetControl.Clear();thumbnails.Children.Clear();
                    displayNote.Text=stored?"Zusatzanzeigen aus · Profile bleiben erhalten.":"Für diese Sitzung aus. Einstellung konnte nicht gespeichert werden.";
                }
            }
            finally{master.IsEnabled=true;}
        };
        DeckSettings(host);FleetControls(host);BackupSettings(host);
        var desktop=Section(host,T("Monitore · unabhängig vom Hauptfenster","Displays · separate windows"));
        Note(desktop,T("Display öffnen und über „Bearbeiten“ einrichten. F11 wechselt das Vollbild, Esc verlässt es. Jedes Display speichert seine eigenen Seiten.",
            "Open a display to edit its independent pages. F11 toggles full screen, Esc exits full screen."));
        Note(desktop,T("„Beim Start öffnen“ am gewünschten Monitor setzen. Optional „Im Fenster starten“ wählen. Fehlt der Monitor, wartet Flight Assist. Bei „Start pausiert“ die Zuordnung prüfen und nur das gewünschte Ziel bestätigen.",
            "Select Open at startup on the desired monitor. Start windowed is optional. Flight Assist waits for missing displays. If paused, check the assignment before confirming the target."));
        desktop.Children.Add(displayScreens);
        DisplayOption(desktop,T("Missionsdetails auf lokalen Monitoren","Mission details on local monitors"),displayPrefs.Missions,v=>SaveDisplayPrefs(displayPrefs with{Missions=v}));
        DisplayOption(desktop,T("Standort und CrimeStat auf lokalen Monitoren","Location and CrimeStat on local monitors"),displayPrefs.Navigation,v=>SaveDisplayPrefs(displayPrefs with{Navigation=v}));
        DisplayOption(desktop,T("Kontostand auf lokalen Monitoren erlauben","Allow balance on local monitors"),displayPrefs.Money,v=>SaveDisplayPrefs(displayPrefs with{Money=v}));
        var row=new WrapPanel();desktop.Children.Add(row);
        Cmd(row,T("Bildschirme aktualisieren","Refresh screens"),()=>{Screens(true);if(displayServer==null)RefreshAddresses();});
        Cmd(row,T("Alle Displays schließen","Close all displays"),CloseDisplays);
        Cmd(row,T("Hauptfenster in den Tray","Hide to tray"),Hide);
        var net=Section(host,T("Tablet und Handy · privates Heimnetz","Tablet and phone · private LAN"));
        Note(net,T("Standardmäßig nur Anzeige. Steuerung pro Gerät freigeben. Die Spielpassphrase bleibt auf diesem PC. Nur den gewünschten privaten Netzwerkadapter wählen. Keine Portweiterleitung.",
            "Read-only by default. Game passphrase stays on this PC. Select a trusted private network. No port forwarding."));
        var controls=new WrapPanel();net.Children.Add(controls);controls.Children.Add(displayAddress);
        startDisplay=Cmd(controls,T("Heimnetz starten","Start LAN"),async()=>await ToggleNetwork());
        inviteDisplay=Cmd(controls,T("Gerät koppeln","Pair device"),InviteDisplay);
        clearDisplay=Cmd(controls,T("QR-Code verwerfen","Cancel invitation"),ClearDisplayQr);
        inviteDisplay.IsEnabled=clearDisplay.IsEnabled=false;
        var startup=new CheckBox{Content=T("Heimnetz bei Programmstart automatisch starten · gespeicherte private IP","Start LAN on startup with the same private IP"),
            Margin=new Thickness(6),Foreground=ivory,IsChecked=displayPrefs.StartNetwork};
        net.Children.Add(startup);
        startup.Click+=(_,_)=>{
            if(startup.IsChecked==true&&displayAddress.SelectedItem==null)
            {
                displayNote.Text=T("Zuerst eine private IP auswählen.","Select a private address first.");
                startup.IsChecked=false;return;
            }
            if(!SaveDisplayPrefs(displayPrefs with{StartNetwork=startup.IsChecked==true,Address=displayAddress.SelectedItem as string??displayPrefs.Address}))
                startup.IsChecked=displayPrefs.StartNetwork;
            if(!displayPrefs.StartNetwork)lanStartup.Cancel();
        };
        net.IsEnabled=displayAccess!=null;
        Note(net,T("HTTPS mit lokalem Zertifikat. Vor dem Koppeln die angezeigte Adresse und den SHA-256-Fingerabdruck am Gerät prüfen. Bei Abweichung abbrechen. QR-Code privat halten.",
            "Local HTTPS certificate. Verify address and SHA-256 fingerprint on the device before pairing. Cancel on mismatch. Keep the QR private."));
        TrustSettings(net);
        net.Children.Add(displayPin);net.Children.Add(displayQr);net.Children.Add(displayCountdown);
        Note(net,T("PC-Designer · Gerät im Vordergrund lassen, Menü und Editor dort schließen. Änderungen erscheinen als Live-Vorschau. Erst „Übernehmen“ speichert auf diesem Gerät.",
            "PC designer · Keep the device in the foreground with settings and editor closed. Only Apply saves the preview on the device."));
        Note(net,T("Eigenes Tablet oder Handy einmal koppeln. Für Pausen und Neustarts Gerät merken und automatische Verbindung aktivieren. Im selben Browser die HTTPS-Adresse als Lesezeichen speichern. Bei verspätetem WLAN wartet der PC auf die gespeicherte IP.",
            "Pair your own tablet or phone once. Trust the device and enable reconnect for breaks and restarts. Bookmark the HTTPS address in the same browser. The PC waits for the saved IP."));
        Note(net,T("Ship Commander erlaubt diesem Gerät Eingaben mit deiner Crew-Rolle. Nur für diese Sitzung und nur auf eigenen Geräten aktivieren.","Ship Commander acts with your crew rights. Only enable it for this session on your own devices."));
        Note(net,T("Steuerung und Pips im Spiel gelten bis zum Heimnetz-Stopp. Nur auf eigenen Geräten dauerhaft erlauben. Abwählen löscht die jeweilige Freigabe. „Alle sperren“ löscht alle Steuerfreigaben. „Zugriff entziehen“ entfernt das Gerät.",
            "Controls and pips last until LAN stops. Only remember them on your own devices. Uncheck to remove permission. Lock all clears control grants. Revoke removes a device."));
        net.Children.Add(displayDevices);
        Note(net,T("Auf dem Gerät im Browser öffnen. Über ☰ lassen sich Design, Nachtmodus, Standby und automatische Seiten pro Schiff einstellen. Kontostand je Gerät separat freigeben.",
            "Open in a browser. Use ☰ to select theme, standby, night mode and per-ship pages. Allow balance separately for each device."));
        if(displaysOn){RefreshAddresses();Screens(true);Devices(true);}
        displayAddress.SelectionChanged+=(_,_)=>{
            if(!refreshingAddresses&&displayPrefs.StartNetwork&&displayServer==null&&displayAddress.SelectedItem is string addr)
                {lanStartup.Cancel();SaveDisplayPrefs(displayPrefs with{Address=addr});}
        };
        Tabs.SelectionChanged+=(_,e)=>{if(e.OriginalSource==Tabs&&!displayTab.IsSelected&&displayQr.Source!=null)ClearDisplayQr();};
        IsVisibleChanged+=(_,_)=>{if(!IsVisible&&displayQr.Source!=null)ClearDisplayQr();};
        displayTicker.Tick+=async (_,_)=>{
            if(closing)return;
            if(displayQr.Source!=null)
            {
                var left=(int)Math.Ceiling((displayExpiry-DateTimeOffset.UtcNow).TotalSeconds);
                if(left<=0||displayAccess?.Invited!=true||PrivateView.IsChecked==true||!IsVisible||!displayTab.IsSelected)ClearDisplayQr();
                else displayCountdown.Text=T("Einmalig · noch ","Single use · ")+left+" s";
            }
            if(displayTab.IsSelected||displayWindows.Count>0||startScreens.Waiting)Screens();
            if(startScreens.Waiting)StartPendingScreens();
            DeckInfo();FleetTick();BackupTick();
            if(displayTab.IsSelected)Devices();
            await TryAutoNetwork();
        };
        if(displaysOn)displayTicker.Start();
        Loaded+=async (_,_)=>{
            if(closing||!displaysOn)return;
            startScreens.Arm(displayPrefs.Startup);
            if(displayAccess==null)return;
            await ArmNetwork();
        };
        return tab;
    }

    private void Screens(bool force=false)
    {
        var screens=Forms.Screen.AllScreens;
        var signature=string.Join("|",screens.Select(s=>s.DeviceName+s.Primary+s.Bounds.ToString()))+string.Join("|",displayWindows.Keys);
        if(!force&&displaySignature==signature)return;
        displaySignature=signature;
        var targets=screens.ToDictionary(x=>x.DeviceName,TargetOf);
        foreach(var pair in displayWindows.ToArray())
            if(!targets.TryGetValue(pair.Key,out var now)||openedScreens.TryGetValue(pair.Key,out var original)&&!now.Accepts(original))
                pair.Value.Close();
        displayScreens.Children.Clear();
        foreach(var screen in screens)
        {
            string key=screen.DeviceName;
            var row=new WrapPanel();displayScreens.Children.Add(row);
            row.Children.Add(LabelOps(key.Replace(@"\\.\DISPLAY","Monitor ")+" · "+screen.Bounds.Width+" × "+screen.Bounds.Height+(screen.Primary?T(" · Hauptmonitor"," · Main"):"")));
            Permit(row,key);
            if(displayWindows.TryGetValue(key,out var open))Cmd(row,T("Schließen","Close"),open.Close);
            else
            {
                Cmd(row,T("Vollbild","Fullscreen"),()=>OpenDisplay(screen,true));
                Cmd(row,T("Fenster","Window"),()=>OpenDisplay(screen,false));
            }
            StartOptions(row,targets[key]);
        }
        foreach(var key in displayPrefs.Startup.Where(x=>!targets.ContainsKey(x)))
        {
            var row=new WrapPanel();displayScreens.Children.Add(row);
            row.Children.Add(LabelOps(key+T(" · Monitor fehlt"," · Monitor unavailable")));
            Cmd(row,T("Start abwählen","Remove startup"),()=>SaveStart(key,null));
        }
    }
    private void CloseDisplays(){startScreens.Clear();foreach(var win in displayWindows.Values.ToArray())win.Close();}
    private void CloseDesigners(){foreach(var win in designWindows.Values.ToArray())win.Close();}
    private async void OpenDisplay(Forms.Screen screen,bool full,PairedDisplay? device=null,MonitorTarget? expected=null)
    {
        bool design=device!=null;
        var windows=design?designWindows:displayWindows;
        string key=device?.Id??screen.DeviceName;
        if(closing||!displaysOn)return;
        if(windows.TryGetValue(key,out var existing)){existing.Activate();return;}
        if(!design)startScreens.Cancel(key);
        var original=expected??TargetOf(screen);
        var bridge=design?displayServer?.Designer:null;
        if(design&&(bridge==null||displayAccess?.Online(key)!=true))return;
        string? session=null;
        DisplayFleet.Command? lastCommand=null;
        bool initialized=false,pending=false;
        long deadline=0;
        var win=new Window{Title=design?"Display-Designer · "+device!.Name:"Flight Assist · Display",Icon=Icon,WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,
            Background=charcoal,Width=1024,Height=680,ShowActivated=design,WindowStartupLocation=WindowStartupLocation.Manual};
        var web=new WebView2();
        var timer=new DispatcherTimer(DispatcherPriority.Background){Interval=TimeSpan.FromMilliseconds(50)};
        bool loaded=false,disposed=false;
        string config=DisplayPath("screen-"+Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(key)))[..16]+".json");
        bool Position(bool value)
        {
            var target=Forms.Screen.AllScreens.FirstOrDefault(x=>x.DeviceName==screen.DeviceName);
            if(target==null)return false;
            var current=TargetOf(target);
            if(!design&&!current.Accepts(original.Bind(!value)))return false;
            full=value;win.WindowState=WindowState.Normal;
            win.WindowStyle=full?WindowStyle.None:WindowStyle.SingleBorderWindow;win.ResizeMode=full?ResizeMode.NoResize:ResizeMode.CanResize;
            var rect=current.Place(full,target.WorkingArea);
            var handle=new WindowInteropHelper(win).EnsureHandle();
            // The first move can trigger a DPI change. Recheck in desktop pixels after Windows has resized.
            for(int attempt=0;attempt<2;attempt++)
            {
                if(!SetWindowPos(handle,IntPtr.Zero,rect.Left,rect.Top,rect.Width,rect.Height,0x14))continue;
                if(Forms.Screen.FromHandle(handle).DeviceName==target.DeviceName&&
                    (!full||GetWindowRect(handle,out var actual)&&actual.Left==rect.Left&&actual.Top==rect.Top&&
                        actual.Right==rect.Right&&actual.Bottom==rect.Bottom))return true;
            }
            return false;
        }
        void PlacementFailed()
        {
            if(!disposed)win.Close();
            displayNote.Text=T("Monitor nicht verfügbar. Unter Displays die Zuordnung prüfen.","Monitor unavailable. Check the assignment under Displays.");
        }
        void Message(string kind,object? value)=>web.CoreWebView2.PostWebMessageAsJson(JsonSerializer.Serialize(new{kind,value}));
        void EndDesign(string reason)
        {
            pending=false;timer.Stop();displayNote.Text=reason;
            Dispatcher.BeginInvoke(new Action(()=>{if(!disposed)win.Close();}));
        }
        win.Closing+=(_,e)=>{
            // Allow the in-flight acknowledgement (or its timeout) to reach this window.
            if(displaysOn&&!closing&&pending&&Environment.TickCount64<deadline&&bridge?.Read(key)?.Action=="commit")
            {
                e.Cancel=true;
                displayNote.Text=T("Speicherbestätigung vom Gerät ausstehend …","Waiting for device confirmation …");
            }
        };
        win.Closed+=(_,_)=>{
            disposed=true;timer.Stop();windows.Remove(key);if(!design){openedScreens.Remove(key);fleetControl.Forget(key);fleetLast="";}
            if(session!=null)bridge?.End(key,session);
            web.Dispose();
        };
        try
        {
            windows.Add(key,win);win.Content=web;
            if(!design)openedScreens[key]=original.Bind(!full);
            if(!Position(full)){PlacementFailed();return;}
            win.Show();
            if(!Position(full)){PlacementFailed();return;}
            Screens(true);
            if(disposed)return;
            if(!design)
            {
                await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.Loaded);
                if(disposed)return;
                if(!Position(full)){PlacementFailed();return;}
            }
            var env=await CoreWebView2Environment.CreateAsync(null,DisplayPath("Browser"));
            if(disposed)return;
            await web.EnsureCoreWebView2Async(env);
            if(disposed)return;
            var core=web.CoreWebView2;
            core.Settings.AreDefaultContextMenusEnabled=false;core.Settings.AreDevToolsEnabled=false;
            core.Settings.AreHostObjectsAllowed=false;core.Settings.IsStatusBarEnabled=false;
            core.NewWindowRequested+=(_,e)=>e.Handled=true;
            core.PermissionRequested+=(_,e)=>e.State=CoreWebView2PermissionState.Deny;
            core.NavigationStarting+=(_,e)=>{
                if(loaded||e.Uri!="about:blank"&&!e.Uri.StartsWith("data:text/html",StringComparison.OrdinalIgnoreCase))e.Cancel=true;
            };
            core.WebMessageReceived+=async (_,e)=>{
                if(disposed||e.Source!="about:blank")return;
                try
                {
                    if(e.WebMessageAsJson.Length>180000)return;
                    using var doc=JsonDocument.Parse(e.WebMessageAsJson);
                    var root=doc.RootElement;
                    switch(root.GetProperty("kind").GetString())
                    {
                        case "fleetModel":
                            if(loaded&&root.GetProperty("value").TryGetInt32(out int ordinal)&&ordinal is >=0 and <FleetLibrary.Count)
                                Message("fleetModel",new{ordinal,blob=FleetLibrary.Packet(ordinal)});
                            break;
                        case "commander":
                            if(!design&&loaded&&root.GetProperty("value").Deserialize<Link.PlanEdit>(
                                new JsonSerializerOptions{PropertyNameCaseInsensitive=true}) is {} command)
                                Message("commander",SubmitPlan("desktop",command));
                            break;
                        case "deck":
                            if(!design&&loaded&&root.GetProperty("value").Deserialize<Deck.Request>() is {} req){
                                var view=await DeckCall(key,req);
                                if(!disposed)Message("deck",view);
                            }
                            break;
                        case "overview":
                            if(!design&&displaysOn)fleetControl.Report(key,root.GetProperty("value").Deserialize<DisplayFleet.Overview>());
                            break;
                        case "ready":
                            if(loaded)return;
                            loaded=true;
                            if(bridge!=null)
                            {
                                session=bridge.Begin(key).Id;deadline=Environment.TickCount64+12000;
                                Message("waiting",device!.Name);timer.Start();break;
                            }
                            object? profile=null;
                            if(File.Exists(config))
                            {
                                try{
                                    if(new FileInfo(config).Length>180000)throw new InvalidDataException();
                                    profile=JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(config));
                                    if(((JsonElement)profile).ValueKind!=JsonValueKind.Object)throw new InvalidDataException();
                                }
                                catch(Exception ex){profile=false;displayNote.Text="Displayprofil · "+ex.Message;}
                            }
                            Message("init",profile);timer.Start();break;
                        case "save":
                        case "commit":
                            if(bridge==null)
                            {
                                if(root.GetProperty("kind").GetString()=="save")Atomic(config,root.GetProperty("value").GetRawText());
                                break;
                            }
                            if(session==null||!initialized||pending)return;
                            bool commit=root.GetProperty("kind").GetString()=="commit";
                            if(!bridge.Edit(key,session,root.GetProperty("value"),commit))
                            {EndDesign("Designer · Vorschau beendet. Keine Speicherung bestätigt.");break;}
                            if(commit){pending=true;deadline=Environment.TickCount64+8000;}
                            break;
                        case "export":
                            var dialog=new Microsoft.Win32.SaveFileDialog{FileName="FlightAssist-Display.json",Filter="Flight Assist Display|*.json"};
                            if(dialog.ShowDialog(win)==true)File.WriteAllText(dialog.FileName,root.GetProperty("value").GetRawText());break;
                        case "exit":await Dispatcher.BeginInvoke(new Action(win.Close));break;
                        case "full":if(!Position(!full))PlacementFailed();break;
                        case "window":if(full&&!Position(false))PlacementFailed();break;
                    }
                }
                catch(Exception ex){displayNote.Text=ex.Message;if(!disposed)Message("note",T("Profil konnte nicht gespeichert werden","Profile could not be saved"));}
            };
            timer.Tick+=(_,_)=>{
                if(!loaded||disposed)return;
                try
                {
                    if(!displaysOn)return;
                    if(!design&&fleetControl.Read(key) is {} cmd&&!ReferenceEquals(lastCommand,cmd))
                    {lastCommand=cmd;Message("fleet",cmd);}
                    bool money=displayPrefs.Money,navigation=displayPrefs.Navigation,missions=displayPrefs.Missions;
                    if(bridge!=null)
                    {
                        var draft=bridge.Read(key);
                        if(draft?.Id==session&&draft?.Action=="saved"){EndDesign("Auf "+device!.Name+" gespeichert.");return;}
                        if(draft?.Id!=session||draft==null||draft.Action=="cancel"||displayAccess?.Online(key)!=true)
                        {EndDesign("Designer · Verbindung beendet oder Gerät gesperrt. Keine Speicherung bestätigt.");return;}
                        if((!initialized||pending)&&Environment.TickCount64>=deadline)
                        {EndDesign(pending?"Keine Speicherbestätigung. Profil am Gerät prüfen.":"Keine Antwort. Gerät im Vordergrund öffnen und Seite neu laden.");return;}
                        if(!initialized)
                        {
                            if(draft.Action!="preview")return;
                            initialized=true;
                            Message("designer",new{name=device!.Name,width=draft.Width,height=draft.Height,profile=draft.Profile});
                        }
                        var targetDevice=displayAccess.Devices.FirstOrDefault(x=>x.Id==key);
                        money=targetDevice?.Money==true;
                        navigation=targetDevice?.Navigation==true;
                        missions=targetDevice?.Missions==true;
                    }
                    core.PostWebMessageAsJson("{\"kind\":\"data\",\"value\":"+displayFeed.ForDisplay(money&&PrivateView.IsChecked!=true,navigation&&PrivateView.IsChecked!=true,missions&&PrivateView.IsChecked!=true,design?"":"desktop")+"}");
                }
                catch(Exception ex){if(design)EndDesign(ex.Message);else{timer.Stop();displayNote.Text=ex.Message;}}
            };
            core.NavigateToString(DisplayFeed.Html);
        }
        catch(Exception ex)
        {
            if(!disposed){win.Close();displayNote.Text="Display · WebView2 Runtime · "+ex.Message;}
        }
    }
    private void Devices(bool force=false)
    {
        if(displayAccess==null)return;
        var list=displayAccess.Devices;
        string signature=string.Join("|",list.Select(d=>d.Id+d.Money+d.Navigation+d.Missions+displayFeed.Permitted(d.Id)+(displayFeed.CrewJson!=null)+d.Trusted+d.Reconnect+d.RestoreView+d.RememberDeck+d.RememberPips+displayAccess.Online(d.Id)));
        if(!force&&signature==deviceSignature)return;
        deviceSignature=signature;displayDevices.Children.Clear();
        foreach(var d in list)
        {
            var group=new StackPanel{Margin=new Thickness(0,6,0,9)};displayDevices.Children.Add(group);
            var row=new WrapPanel();group.Children.Add(row);
            row.Children.Add(LabelOps(d.Name+" · "+(displayServer!=null&&displayAccess.Online(d.Id)?"Online":"Offline")));
            DeviceOptions(group,d);
            var planOption=new CheckBox{Content=T("Ship Commander · für diese Verbindung","Ship Commander · this connection"),
                Margin=new Thickness(4),IsChecked=displayFeed.Permitted(d.Id),IsEnabled=displayFeed.CrewJson!=null&&displayAccess.Online(d.Id)};
            planOption.Click+=(_,_)=>displayFeed.Permit(d.Id,planOption.IsChecked==true&&displayFeed.CrewJson!=null&&displayAccess.Online(d.Id));
            row.Children.Add(planOption);
            Option(row,T("Missionsdetails","Mission details"),d.Missions,v=>{try{displayAccess.AllowMissions(d.Id,v);}catch(Exception ex){displayNote.Text=ex.Message;Devices(true);}});
            Option(row,T("Standort und CrimeStat","Location and CrimeStat"),d.Navigation,v=>{try{displayAccess.AllowNavigation(d.Id,v);}catch(Exception ex){displayNote.Text=ex.Message;Devices(true);}});
            Option(row,T("Kontostand","Balance"),d.Money,v=>{try{displayAccess.AllowMoney(d.Id,v);}catch(Exception ex){displayNote.Text=ex.Message;Devices(true);}});
            Cmd(row,T("PC-Designer","PC designer"),()=>OpenDisplay(Forms.Screen.FromHandle(new WindowInteropHelper(this).Handle),false,d))
                .IsEnabled=displayServer!=null&&displayAccess.Online(d.Id);
            Cmd(row,T("Zugriff entziehen","Revoke"),async ()=>{
                try{displayFeed.Permit(d.Id,false);displayAccess.Revoke(d.Id);}
                catch(Exception ex)
                {
                    if(displayServer!=null)await ToggleNetwork();
                    ControlSaveError(ex,true);return;
                }
                SetDeviceControl(d.Id,false,false);SetDeviceControl(d.Id,true,false);
                fleetControl.Forget(d.Id);
                if(designWindows.TryGetValue(d.Id,out var w))w.Close();
                Devices(true);
            });
        }
    }
    private void ClearDisplayQr()
    {
        displayAccess?.Cancel();displayQr.Source=null;displayQr.Visibility=Visibility.Collapsed;displayCountdown.Text="";clearDisplay.IsEnabled=false;
    }
    private void InviteDisplay()
    {
        if(!displaysOn||displayServer==null||displayAccess==null)return;
        if(PrivateView.IsChecked==true){displayNote.Text=T("Kopplung im Privatmodus gesperrt.","Pairing disabled in privacy mode.");return;}
        try
        {
            var now=DateTimeOffset.UtcNow;
            var code=displayAccess.Invite(now);
            using var stream=new MemoryStream(DisplayAccess.Qr(displayServer.Origin+"/#join="+code));
            var image=new BitmapImage();image.BeginInit();image.CacheOption=BitmapCacheOption.OnLoad;image.StreamSource=stream;image.EndInit();image.Freeze();
            displayExpiry=now.AddMinutes(2);displayQr.Source=image;displayQr.Visibility=Visibility.Visible;clearDisplay.IsEnabled=true;
            Dispatcher.BeginInvoke(new Action(()=>displayQr.BringIntoView()));
            displayCountdown.Text=T("Einmalig · 120 s","Single use · 120 s");
        }
        catch(Exception ex){ClearDisplayQr();displayNote.Text=ex.Message;}
    }
    private X509Certificate2 LanCertificate(IPAddress ip)
    {
        var path=DisplayPath("lan-"+ip+".bin");
        if(File.Exists(path))
        {
            var old=new X509Certificate2(ProtectedData.Unprotect(Convert.FromBase64String(File.ReadAllText(path)),null,DataProtectionScope.CurrentUser),
                (string?)null,X509KeyStorageFlags.UserKeySet);
            if(old.NotAfter.ToUniversalTime()>DateTime.UtcNow.AddDays(1))return old;
            old.Dispose();
        }
        var cert=DisplayAccess.Certificate(ip);
        Atomic(path,Convert.ToBase64String(ProtectedData.Protect(cert.Export(X509ContentType.Pfx),null,DataProtectionScope.CurrentUser)));
        return cert;
    }
    private async Task ToggleNetwork()
    {
        if(displayBusy||closing||displayAccess==null)return;
        lanStartup.Cancel();displayBusy=true;startDisplay.IsEnabled=false;
        try
        {
            if(displayServer!=null)
            {
                foreach(var d in displayAccess.Devices){displayFeed.Permit(d.Id,false);deck.Revoke(d.Id);pipPad.Permit(d.Id,false);allowedDecks.Remove(d.Id);}
                meterEnabled.IsChecked=false;ClearDisplayQr();CloseDesigners();var server=displayServer;displayServer=null;BackupTick();await server.DisableAsync();foreach(var peer in displayAccess.Devices)fleetControl.Forget(peer.Id);fleetLast="";
                displayCertificate?.Dispose();displayCertificate=null;displayPin.Text="";
                displayNote.Text=T("Heimnetz aus.","LAN off.");return;
            }
            if(!displaysOn)return;
            if(displayAddress.SelectedItem is not string addr||!PrivateInterfaces().Contains(addr)||!IPAddress.TryParse(addr,out var ip))
            {displayNote.Text=T("Keine private IPv4-Adresse. LAN oder WLAN prüfen.","No private IPv4 address.");return;}
            displayAddress.IsEnabled=false;
            var next=new DisplayServer(displayAccess,displayFeed,fleetControl);
            next.Commander=(id,e)=>Dispatcher.InvokeAsync(()=>displayServer==next&&displayAccess.Online(id)&&displayAccess.Devices.Any(d=>d.Id==id)&&SubmitPlan(id,e)).Task;
            next.Pips=(id,req,ct)=>Dispatcher.InvokeAsync(()=>PipTap(next,id,req,ct),DispatcherPriority.Normal,ct).Task;
            next.Control=(id,req)=>Dispatcher.InvokeAsync(()=>displayServer==next&&displayAccess.Online(id)&&displayAccess.Devices.Any(d=>d.Id==id)
                ?DeckCall(id,req):Task.FromResult(Locked("Gesperrt"))).Task.Unwrap();
            byte[]? issuer=null;
            string file=TrustFile(ip);
            var cert=await Task.Run(()=>File.Exists(file)?ReadTabletIdentity(file,ip,out issuer):LanCertificate(ip));
            if(!displaysOn||closing){cert.Dispose();return;}
            try{await next.Start(ip,2943,cert);}
            catch{cert.Dispose();throw;}
            if(closing||!displaysOn){await next.DisposeAsync();cert.Dispose();return;}
            displayServer=next;displayCertificate=cert;
            if(!blockSavedControls)displayAccess.RestoreControls(allowedDecks,pipPad);
            displayPin.Text=next.Origin+"   ·   Server · SHA-256\n"+cert.GetCertHashString(HashAlgorithmName.SHA256)+
                "\nGültig bis "+cert.NotAfter.ToString("d")+(issuer==null?" · Standard · selbst signiert":"\n"+TrustDescription(issuer));
            trustInfo.Text=issuer==null?"":"Tablet-Zertifikat aktiv · Stammfingerabdruck unten prüfen.";
            displayNote.Text=T("Heimnetz aktiv · verschlüsselt · Rechte pro Gerät","LAN on · encrypted · per-device permissions");
            SaveDisplayPrefs(displayPrefs with{Address=addr});
        }
        catch(Exception ex){displayNote.Text="HTTPS · "+ex.Message;}
        finally
        {
            displayBusy=false;startDisplay.IsEnabled=true;
            displayAddress.IsEnabled=displayServer==null;inviteDisplay.IsEnabled=displayServer!=null;
            startDisplay.Content=displayServer==null?T("Heimnetz starten","Start LAN"):T("Heimnetz stoppen","Stop LAN");Devices(true);
        }
    }
    private void StopDisplays()
    {
        ClearMeter();
        displaysOn=false;pipPad.Reset();fleetControl.Clear();
        displayTicker.Stop();HideBackup();displayFeed.Reset();CloseDesigners();CloseDisplays();
        if(displayServer!=null)_=displayServer.DisposeAsync();
    }
}

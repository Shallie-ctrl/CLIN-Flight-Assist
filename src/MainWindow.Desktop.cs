using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Interop;
using System.Runtime.InteropServices;
using Polyline=System.Windows.Shapes.Polyline;
using System.Diagnostics;
using System.Windows.Input;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    public sealed class PanelOptions
    {
        public string Name {get;set;}="";
        public int Style {get;set;}
        public int LastStyle {get;set;}=1;
        public bool Locked {get;set;}=true;
        public bool Top {get;set;}=true;
        public bool Game {get;set;}
        public string Group {get;set;}="";
        public int ShortcutKey {get;set;}
        public long? Due {get;set;}
        public string TimerName {get;set;}="";
        public bool AutoLanding {get;set;}
        public bool AutoStart {get;set;}=true;
        public bool AutoEnd {get;set;}=true;
        public bool Detail {get;set;}=true;
        public bool Arrival {get;set;}=true;
        public bool Distance {get;set;}=true;
        public bool Percent {get;set;}=true;
        public bool Back {get;set;}=true;
        public Dictionary<string,List<int>> Layouts {get;set;}=new();
        public bool Symbol {get;set;}=true;
        public bool Heading {get;set;}=true;
        public double BackgroundAlpha {get;set;}=.95;
        public bool Frame {get;set;}=true;
        public bool Seconds {get;set;}
        public bool Date {get;set;}
        public bool Day {get;set;}
        public bool Detached {get;set;}
        public double X {get;set;}=80;
        public double Y {get;set;}=90;
        public double Width {get;set;}=510;
        public double Height {get;set;}=340;
        public double Scale {get;set;}=1;
        public double Alpha {get;set;}=.95;
        public string Color {get;set;}="#897257";
        public string Ship {get;set;}="";
        public List<int> Items {get;set;}=new();
    }
    private sealed class ScreenPanel
    {
        public PanelOptions Config=new();
        public Window? Float;
        public bool Preview,Hidden,Manual,WasFlying;
        public StackPanel Body=new();
        public Border Shell=new();
        public Dictionary<int,(TextBlock Value,Polyline Chart)> Readings=new();
        public TextBlock Text=new(){TextAlignment=TextAlignment.Center,FontSize=21,FontWeight=FontWeights.SemiBold};
        public ProgressBar Progress=new(){Height=5,Maximum=1,Margin=new Thickness(0,8,0,0)};
    }
    private readonly List<ScreenPanel> panels=new();
    private readonly StackPanel board=new(),widgetHost=new();
    private readonly List<(double Time,double?[] Values)> history=new();
    private readonly string[] instruments={"Geschwindigkeit","Radarhöhe","Vertikalrate","Boost","Schilde","Wasserstoff","Quantum-Treibstoff","Sauerstoff","Quantum-Restzeit","Reststrecke","Fahrwerk","VTOL","Triebwerke","Flugphase","Absolute Höhe","Master Mode","Türen","Kurs","Quantum-Tempo"};
    private readonly Dictionary<string,int[]> presets=new(){
        ["Standard"]=new[]{0,1,2,3,13},["Cockpit"]=new[]{0,1,2,14,3,10,11},["Landing"]=new[]{1,2,0,10,11},
        ["Quantum"]=new[]{8,9,6,18},["Systeme"]=new[]{3,4,5,6,7,10,11,12,16},["Minimal"]=new[]{0,1},["Benutzerdefiniert"]=Array.Empty<int>()};
    private string PanelFile=>Path.Combine(dataDir,"flight-panels-v1.json");
    private bool hideAll,editingWidgets,panelError;

    private bool Editable(ScreenPanel p)=>DesktopPolicy.Editable(editingWidgets,p.Config.Locked);
    private static string Caption(PanelOptions c,bool clock,int mode)
    {
        string icon=c.Symbol?(clock?"◷ ":"◈ "):"";
        string title=mode==3?(clock?"":"QT "):(clock?"LOCAL TIME":"QUANTUM TRAVEL")+"\n";
        return icon+(c.Heading?title:"");
    }
    private double lastDraw=-1;
    private string activeShip="";
    private int span=60;
    private static readonly Brush bronze=new SolidColorBrush(Color.FromRgb(137,114,87));
    private static readonly Brush charcoal=new SolidColorBrush(Color.FromRgb(20,27,34));
    private static readonly Brush ivory=new SolidColorBrush(Color.FromRgb(239,227,207));
    private static Button Cmd(Panel host,string text,Action action)
    {
        var b=new Button{Content=text,Margin=new Thickness(3),Padding=new Thickness(9,6,9,6)};
        b.Click+=(_,_)=>action();host.Children.Add(b);return b;
    }
    private static void Option(Panel host,string title,bool initial,Action<bool> apply)
    {
        var b=new CheckBox{Content=title,IsChecked=initial,Margin=new Thickness(6),Foreground=ivory};
        b.Click+=(_,_)=>apply(b.IsChecked==true);host.Children.Add(b);
    }
    private static ComboBox Choices(Panel host,string[] names,int index,Action<int> change)
    {
        var c=new ComboBox{ItemsSource=names,SelectedIndex=index,Margin=new Thickness(4),MinWidth=105};
        c.SelectionChanged+=(_,_)=>{if(c.SelectedIndex>=0)change(c.SelectedIndex);};host.Children.Add(c);return c;
    }
    private static StackPanel Section(Panel host,string name)
    {
        var content=new StackPanel{Margin=new Thickness(12)};
        content.Children.Add(new TextBlock{Text=name,FontSize=18,FontWeight=FontWeights.SemiBold,Foreground=ivory,Margin=new Thickness(4,0,4,10)});
        host.Children.Add(new Border{Background=charcoal,BorderBrush=bronze,BorderThickness=new Thickness(2,0,0,0),Margin=new Thickness(6),Child=content});
        return content;
    }
    private void SavePanels()
    {
        try{if(hud.Count>0)Atomic(HudPath,JsonSerializer.Serialize(hud.ToDictionary(x=>x.Key,x=>x.Value.Config)));Atomic(PanelFile,JsonSerializer.Serialize(panels.Select(x=>x.Config)));SaveActiveHud();}
        catch(Exception ex){Log("Layout · "+ex.Message);}
    }
    private void InitDesktop()
    {
        if(dataDir!=regularDir)
        {
            var badge=new TextBlock{Text="TEST   /   0.5.47 DESKTOP T1",Foreground=ivory,Background=bronze,Padding=new Thickness(10,4,10,4)};
            DockPanel.SetDock(badge,Dock.Top);
            ShellPanel.Children.Insert(ShellPanel.Children.IndexOf(Tabs),badge);
        }
        var saved=new List<PanelOptions>();
        try
        {
            if(File.Exists(PanelFile))saved=JsonSerializer.Deserialize<List<PanelOptions>>(File.ReadAllText(PanelFile))??new();
            if(saved.Count<2||saved.Count>40||saved.Any(c=>c==null||c.Items==null||c.Name==null||c.Ship==null||
                c.Style is <0 or >3||c.Scale is <.5 or >3||c.Layouts==null||c.Layouts.Values.Any(l=>l==null||l.Any(i=>i<0||i>=instruments.Length))||c.BackgroundAlpha is <0 or >1||c.Alpha is <0 or >1||c.Width is <100 or >20000||c.Height is <80 or >20000||
                c.Items.Any(i=>i<0||i>=instruments.Length)))saved.Clear();
        }
        catch(Exception ex){saved=new();Log("Layout · "+ex.Message);}
        if(saved.Count==0)saved.AddRange(new[]{new PanelOptions{Name="Quantum Travel"},new PanelOptions{Name="Lokale Uhr",Y=300},
            new PanelOptions{Name="Standard",Items=presets["Standard"].ToList(),Locked=false,Top=false}});
        foreach(var c in saved)panels.Add(new(){Config=c});
        var instrumentsTab=new TabItem{Header="Instrumente",Content=new ScrollViewer{Content=board,VerticalScrollBarVisibility=ScrollBarVisibility.Auto}};
        var widgetsTab=new TabItem{Header="Widgets",Content=new ScrollViewer{Content=widgetHost,VerticalScrollBarVisibility=ScrollBarVisibility.Auto}};
        var old=Tabs.Items.Cast<TabItem>().ToArray();
        Tabs.Items.Add(instrumentsTab);Tabs.Items.Add(widgetsTab);
        Tabs.Items.Add(DisplaysPage());
        var hangarPage=HangarPage();Tabs.Items.Add(hangarPage);
        var integration=CompanionPage();
        var linkPage=CrewPage();Tabs.Items.Add(linkPage);
        var help=HelpPage(old[0],integration);
        var rulePage=RulePage();Tabs.Items.Add(rulePage);Tabs.Items.Add(integration);Tabs.Items.Add(help);
        var tones=AlertPage();var review=ReviewPage();Tabs.Items.Add(tones);Tabs.Items.Add(review);
        destinations["cockpit"]=old[0];destinations["telemetrie"]=instrumentsTab;
        destinations["widgets"]=widgetsTab;destinations["hilfe"]=help;
        InitHud();ReadWorkspace();PrepareHuds();
        if(old.Length==12)
        {
            var nav=new StackPanel{Width=174};
            var scroll=new ScrollViewer{Content=nav,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};
            DockPanel.SetDock(scroll,Dock.Left);ShellPanel.Children.Insert(ShellPanel.Children.IndexOf(Tabs),scroll);
            var menu=new List<(Button B,string Name,TabItem[] Pages)>();
            var sub=new WrapPanel();
            DockPanel.SetDock(sub,Dock.Top);ShellPanel.Children.Insert(ShellPanel.Children.IndexOf(Tabs),sub);
            foreach(TabItem t in Tabs.Items){t.Height=0;t.Width=0;t.Padding=new Thickness(0);t.Focusable=false;}
            bool compact=workspace.Compact;
            nav.Width=compact?62:174;
            Cmd(nav,"☰",()=>{
                compact=!compact;nav.Width=compact?62:174;Select();
                try{EditWorkspace(w=>w.Compact=compact);}catch(Exception e){Log("Navigation · "+e.Message);}
            }).ToolTip="Navigation ein- oder ausklappen";
            void Entry(string name,params TabItem[] pages)
            {
                var b=Cmd(nav,name,()=>pages[0].IsSelected=true);b.ToolTip=name;b.HorizontalContentAlignment=HorizontalAlignment.Left;
                menu.Add((b,name,pages));
            }
            Entry("Cockpit",old[0]);Entry("Telemetrie",instrumentsTab,old[1]);Entry("Bordcomputer",old[3],rulePage,old[4]);
            Entry("Hangar Assist",hangarPage);Entry("Copilot",old[2],old[5],integration);Entry("Schiffsprofile",old[6]);Entry("Widgets",widgetsTab);Entry("Displays",displayTab);Entry("Crew Link",linkPage);
            Entry("Warntöne",tones);Entry("Flugbuch",review);Entry("Verwaltung",old[8],old[10]);Entry("Diagnose",old[9],old[11]);Entry("Einstellungen",old[7]);Entry("Hilfe",help);
            void Select()
            {
                sub.Children.Clear();
                foreach(var x in menu)
                {
                    bool selected=x.Pages.Any(t=>t.IsSelected);
                    x.B.Content=NavigationItem(x.Name,compact,selected);
                    System.Windows.Automation.AutomationProperties.SetName(x.B,x.Name);
                    x.B.BorderBrush=selected?bronze:charcoal;
                    x.B.Background=selected?new SolidColorBrush(Color.FromRgb(61,50,40)):charcoal;
                    if(selected&&x.Pages.Length>1)foreach(var t in x.Pages)
                    {
                        var b=Cmd(sub,t.Header.ToString()??"",()=>t.IsSelected=true);
                        b.Background=t.IsSelected?bronze:charcoal;
                        if(t==integration)Cmd(sub,T("Begrüßung","Welcome"),()=>OpenGreetings(integration));
                    }
                }
            }
            Tabs.SelectionChanged+=(_,e)=>{if(e.OriginalSource==Tabs)Select();};Select();
        }
        InitHover();
        BuildWidgets();BuildBoard();
        SourceInitialized+=(_,_)=>PanelKeys();
        Loaded+=(_,_)=>{foreach(var p in panels.Skip(2).Where(x=>x.Config.Detached))FloatPanel(p,false);BuildBoard();};
    }
    private void BuildWidgets()
    {
        widgetSections.Clear();overview=null;hudSample=null;widgetHost.Children.Clear();
        var global=Section(widgetHost,"Widgets   /   Desktop");
        var power=Cmd(global,hideAll?"Widgets   AUS":"Widgets   AN",()=>SetWidgets(hideAll));
        power.Background=hideAll?Brushes.DimGray:Brushes.SeaGreen;
        power.FontWeight=FontWeights.Bold;
        power.ToolTip="Alle Desktop-Widgets umschalten · Ansagen bleiben unverändert";
        void SetLocks(bool value)
        {
            bool finish=editingWidgets;
            editingWidgets=false;
            hoverEdit=false;hover.Locked=value;ApplyHoverStyle();SaveHover();
            foreach(var item in AllWidgets){if(finish)item.Preview=false;item.Config.Locked=value;StylePanel(item);}
            SavePanels();BuildWidgets();
        }
        Option(global,"Alle sperren",hover.Locked&&AllWidgets.All(p=>p.Config.Locked),SetLocks);
        Cmd(global,"Alle entsperren",()=>SetLocks(false));
        Cmd(global,editingWidgets?"Positionen speichern und sperren":"Widget-Positionen bearbeiten",()=>{
            if(editingWidgets){SetLocks(true);return;}
            editingWidgets=true;
            ApplyHoverStyle();
            foreach(var item in AllWidgets)StylePanel(item);
            BuildWidgets();
        });
        global.Children.Add(LabelOps("Tasten ändern unter Einstellungen → Tastenkürzel"));
        Cmd(global,"Hover Assist · Einstellungen",OpenHover);
        GroupActions(global);
        HudEditor(widgetHost);
        foreach(var p in panels.Take(2).Prepend(hud[hudChoice]))
        {
            var c=p.Config;bool qt=p==panels[0],extra=!qt&&p!=panels[1];
            var area=Section(widgetHost,c.Name);widgetSections[p]=area;
            Option(area,"Instrument aktiv",c.Style>0,on=>SwitchWidget(p,on));
            GroupEditor(area,p);
            var row=new WrapPanel();area.Children.Add(row);
            var sample=new TextBlock{FontSize=21,FontWeight=FontWeights.SemiBold,TextAlignment=TextAlignment.Center};
            if(extra)hudSample=sample;
            var box=new Border{Child=sample,Padding=new Thickness(14,8,14,8),BorderBrush=bronze,HorizontalAlignment=HorizontalAlignment.Left};
            area.Children.Add(LabelOps(extra?"VORSCHAU · aktuelle Werte, sofern verfügbar":"VORSCHAU · Beispieldaten"));
            area.Children.Add(box);
            void Preview()
            {
                int mode=Math.Max(1,c.Style);
                sample.Text=extra?(c.Symbol?"◈ ":"")+(c.Heading?c.Name+"  ":"")+"—":Caption(c,!qt,mode)+(qt?"02:17"+(c.Percent?"    48 %":"")+
                    (mode==2?(c.Detail?"\nFlugzeit   02:06   /   04:23":"")+(c.Arrival?"\nAnkunft   10:11":"")+(c.Distance?"\n15.240.000 km":""):""):
                    (c.Seconds?"10:09:24":"10:09")+(c.Day||c.Date?"\n"+(c.Day?"Sonntag ":"")+(c.Date?"20.12.2026":""):""));
                Decorate(c,box,sample,false);
            }
            Preview();
            void Update(){StylePanel(p);Preview();SavePanels();}
            Choices(row,new[]{"Aus","A · Minimal","B · Details","C · Kompakt"},c.Style,i=>{
                if(c.Style>0)c.LastStyle=c.Style;
                c.Style=i;p.Hidden=false;p.WasFlying=false;p.Manual=false;if(i==0)p.Preview=false;
                if(!qt&&!extra&&i!=0)c.Seconds=c.Day=c.Date=i==2;Update();BuildWidgets();
            });
            Cmd(row,"Desktop-Vorschau an / aus",()=>{p.Preview=!p.Preview;p.Hidden=false;}).IsEnabled=!hideAll&&c.Style!=0;
            if(!editingWidgets)Option(row,"Sperren",c.Locked,x=>{c.Locked=x;Update();BuildWidgets();});
            Option(row,"Symbol",c.Symbol,x=>{c.Symbol=x;Update();});
            Option(row,"Überschrift",c.Heading,x=>{c.Heading=x;Update();});
            Option(row,"Nur im Spiel",c.Game,x=>{c.Game=x;Update();});
            Option(row,"Hintergrund",c.Back,x=>{c.Back=x;Update();});
            Option(row,"Rahmen",c.Frame,x=>{c.Frame=x;Update();});
            if(qt)
            {
                Option(row,"Bei Start zeigen",c.AutoStart,x=>{c.AutoStart=x;Update();});
                Option(row,"Bei Ende ausblenden",c.AutoEnd,x=>{c.AutoEnd=x;Update();});
                Option(row,"Fortschritt",c.Percent,x=>{c.Percent=x;Update();});
                Option(row,"Flugzeit B",c.Detail,x=>{c.Detail=x;Update();});
                Option(row,"Ankunft B",c.Arrival,x=>{c.Arrival=x;Update();});
                Option(row,"Distanz B",c.Distance,x=>{c.Distance=x;Update();});
            }
            else if(!extra)
            {
                Option(row,"Sekunden",c.Seconds,x=>{c.Seconds=x;Update();});
                Option(row,"Datum",c.Date,x=>{c.Date=x;Update();});
                Option(row,"Wochentag",c.Day,x=>{c.Day=x;Update();});
            }
            var tools=new WrapPanel();area.Children.Add(tools);
            void SliderRow(string name,double value,int min,int max,Action<double> set)
            {
                var label=LabelOps(name+" "+Math.Round(value*100)+" %");
                var slider=new Slider{Minimum=min,Maximum=max,Value=value*100,Width=135,TickFrequency=1,IsSnapToTickEnabled=true,Margin=new Thickness(6)};
                slider.ValueChanged+=(_,_)=>{set(slider.Value/100);label.Text=name+" "+Math.Round(slider.Value)+" %";Preview();StylePanel(p);DrawOverview();};
                slider.LostMouseCapture+=(_,_)=>SavePanels();
                slider.KeyUp+=(_,_)=>SavePanels();
                tools.Children.Add(label);tools.Children.Add(slider);
            }
            SliderRow("Größe",c.Scale,50,300,x=>c.Scale=x);
            SliderRow("Schrift",c.Alpha,0,100,x=>c.Alpha=x);
            SliderRow("Hintergrund",c.BackgroundAlpha,0,100,x=>c.BackgroundAlpha=x);
            Cmd(tools,"Farbe",()=>{using var d=new System.Windows.Forms.ColorDialog();if(d.ShowDialog()==System.Windows.Forms.DialogResult.OK){c.Color=$"#{d.Color.R:X2}{d.Color.G:X2}{d.Color.B:X2}";Update();}});
            var screens=System.Windows.Forms.Screen.AllScreens;
            Choices(tools,new[]{"Monitor wählen"}.Concat(screens.Select(x=>x.DeviceName)).ToArray(),0,i=>{
                if(i==0||hideAll||c.Style==0)return;
                var screen=screens[i-1].WorkingArea;
                p.Preview=true;p.Hidden=false;
                if(p.Float==null)FloatPanel(p,true);
                var h=new WindowInteropHelper(p.Float!).Handle;
                SetWindowPos(h,IntPtr.Zero,screen.Left+50,screen.Top+50,0,0,0x15);
                Update();
            });
            Cmd(tools,"Hierher holen",()=>{c.X=Left+60;c.Y=Top+90;if(p.Float is Window w){w.Left=c.X;w.Top=c.Y;}Update();});
        }
    }
    private void BuildBoard()
    {
        foreach(var x in panels.Skip(2))if(x.Body.Parent is Panel former)former.Children.Remove(x.Body);
        board.Children.Clear();
        var library=Section(board,"Instrumente   /   Layouts");
        var tools=new WrapPanel();library.Children.Add(tools);
        var names=presets.Keys.ToArray();
        var primary=panels.Skip(2).FirstOrDefault();
        tools.Children.Add(LabelOps("Aktiv"));
        var template=Choices(tools,names,primary==null?-1:Array.IndexOf(names,primary.Config.Name),i=>{
            string name=names[i];
            if(primary==null)panels.Add(new(){Config=new(){Name=name,Items=presets[name].ToList(),Locked=false,Top=false}});
            else
            {
                var cfg=primary.Config;
                cfg.Items=DesktopPolicy.Switch(cfg.Layouts,cfg.Name,cfg.Items,name,presets[name]);
                cfg.Name=name;

                if(primary.Float!=null)primary.Float.Title="Flight Assist   /   "+name;
            }
            SavePanels();BuildBoard();
        });
        tools.Children.Add(LabelOps("Neue Gruppe"));
        var groupChoice=Choices(tools,names,0,_=>{});
        groupChoice.ToolTip="Vorlage für zusätzliche Gruppe";
        template.ToolTip="Aktives Layout der ersten Gruppe";
        Cmd(tools,"Gruppe hinzufügen",()=>{
            if(panels.Count>=40)return;
            string name=(string)groupChoice.SelectedItem;
            panels.Add(new(){Config=new(){Name=name,Items=presets[name].ToList(),Locked=false,Top=false}});
            SavePanels();BuildBoard();
        });
        int[] periods={30,60,300,900,int.MaxValue};
        Choices(tools,new[]{"30 s","1 min","5 min","15 min","Sitzung"},Array.IndexOf(periods,span),i=>span=periods[i]);
        Cmd(tools,"Layout ↺",()=>{
            if(MessageBox.Show(this,"Nur Instrumentengruppen zurücksetzen?","Flight Assist",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
            foreach(var x in panels.Skip(2).ToArray()){panels.Remove(x);x.Float?.Close();}
            panels.Add(new(){Config=new(){Name="Standard",Items=presets["Standard"].ToList(),Locked=false,Top=false}});
            SavePanels();BuildBoard();
        });
        foreach(var p in panels.Skip(2))
        {
            var c=p.Config;
            var area=Section(board,c.Name+(c.Ship==""?"":"   /   "+c.Ship));
            var bar=new WrapPanel();area.Children.Add(bar);
            void Refresh(){SavePanels();BuildBoard();}
            Option(bar,"Sperren",c.Locked,x=>{c.Locked=x;StylePanel(p);Refresh();});
            Option(bar,"Vordergrund",c.Top,x=>{c.Top=x;StylePanel(p);SavePanels();});
            Cmd(bar,p.Float==null?"Abdocken":"Andocken",()=>{
                if(c.Locked)return;
                if(p.Float!=null){p.Float.Close();return;}
                area.Children.Remove(p.Body);FloatPanel(p,false);Refresh();
            });
            if(!c.Locked)
            {
                var pick=Choices(bar,instruments,0,_=>{});
                Cmd(bar,"+ Modul",()=>{if(!c.Items.Contains(pick.SelectedIndex))c.Items.Add(pick.SelectedIndex);Refresh();});
                Cmd(bar,c.Ship==""?"Für aktives Schiff":"Alle Schiffe",()=>{c.Ship=c.Ship==""?activeShip:"";Refresh();});
                Cmd(bar,"−",()=>{c.Scale=Math.Max(.6,c.Scale-.1);Refresh();});
                Cmd(bar,"+",()=>{c.Scale=Math.Min(2,c.Scale+.1);Refresh();});
                Cmd(bar,"Auflösen",()=>{
                    if(panels.Count+c.Items.Count-1>40)return;
                    foreach(int i in c.Items)panels.Add(new(){Config=new(){Name=instruments[i],Items=new(){i},Locked=false,Top=false,Ship=c.Ship}});
                    panels.Remove(p);p.Float?.Close();Refresh();
                });
                Cmd(bar,"Entfernen",()=>{panels.Remove(p);p.Float?.Close();Refresh();});
            }
            p.Body.LayoutTransform=new ScaleTransform(c.Scale,c.Scale);p.Readings.Clear();p.Body.Children.Clear();
            if(p.Float==null)area.Children.Add(p.Body);
            if(p.Float!=null&&!c.Locked)
            {
                var controls=new WrapPanel();p.Body.Children.Add(controls);
                Cmd(controls,"Andocken",()=>p.Float?.Close());
                FrameControls(controls,p.Float);
                Cmd(controls,"Sperren",()=>{c.Locked=true;StylePanel(p);Refresh();});
            }
            var wrap=new WrapPanel();p.Body.Children.Add(wrap);
            foreach(int i in c.Items.Distinct())
            {
                var card=new StackPanel{Width=203,Margin=new Thickness(5),Background=new SolidColorBrush(Color.FromRgb(28,38,47))};
                wrap.Children.Add(card);
                card.Children.Add(new TextBlock{Text=instruments[i],Margin=new Thickness(10,8,6,0),Foreground=ivory});
                var val=new TextBlock{Text="—",FontSize=23,Margin=new Thickness(9,4,0,4),Foreground=Brushes.White};
                var line=new Polyline{Stroke=bronze,StrokeThickness=2};
                card.Children.Add(val);
                var graph=new Canvas{Width=185,Height=46,ClipToBounds=true};
                graph.Children.Add(line);if(i<10||i is 14 or 17 or 18)card.Children.Add(graph);
                p.Readings[i]=(val,line);
                if(!c.Locked)
                {
                    var editor=new WrapPanel();card.Children.Add(editor);
                    Cmd(editor,"→",()=>{
                        int at=c.Items.IndexOf(i);if(at>=0&&at<c.Items.Count-1){c.Items.RemoveAt(at);c.Items.Insert(at+1,i);Refresh();}
                    });
                    Cmd(editor,"←",()=>{int at=c.Items.IndexOf(i);if(at>0){c.Items.RemoveAt(at);c.Items.Insert(at-1,i);Refresh();}});
                    Cmd(editor,"×",()=>{c.Items.Remove(i);Refresh();});
                    Cmd(editor,"↗",()=>{
                        if(panels.Count>=40)return;
                        c.Items.Remove(i);
                        var child=new ScreenPanel{Config=new(){Name=instruments[i],Items=new(){i},Locked=false,Top=false,Width=270,Height=225,Ship=c.Ship}};
                        panels.Add(child);FloatPanel(child,false);Refresh();
                    });
                }
            }
        }
    }
    [DllImport("user32.dll",EntryPoint="GetWindowLongW")]static extern int PanelGet(IntPtr hwnd,int field);
    [DllImport("user32.dll",EntryPoint="SetWindowLongW")]static extern int PanelSet(IntPtr hwnd,int field,int value);
    [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr hwnd,out uint pid);
    private static bool GameFront()
    {
        try{GetWindowThreadProcessId(GetForegroundWindow(),out var pid);using var proc=Process.GetProcessById((int)pid);
            return proc.ProcessName.Equals("StarCitizen",StringComparison.OrdinalIgnoreCase);}
        catch{return false;}
    }
    private HwndSource? panelSource;
    [DllImport("user32.dll")]static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int width,int height,uint flags);
    private void PanelKeys()
    {
        panelSource=HwndSource.FromHwnd(new WindowInteropHelper(this).Handle);
        if(panelSource==null)return;
        panelSource.AddHook(PanelKey);
        BindWidgets();
        BindHover();
        BindBoarding();
        foreach(var (id,p) in hud)
            if(p.Config.ShortcutKey is int k&&k!=0&&(!Shortcut.Valid(k)||!Bind(panelSource.Handle,3400+id,k)))
                keyStatus.Text=p.Config.Name+" · Taste belegt";
    }
    private IntPtr PanelKey(IntPtr hwnd,int msg,IntPtr key,IntPtr value,ref bool handled)
    {
        if(listening<0&&msg==0x312&&key.ToInt32()==BoardingId){ManualBoarding();handled=true;return IntPtr.Zero;}
        if(listening<0&&msg==0x312&&key.ToInt32()==3490){ToggleHover();handled=true;return IntPtr.Zero;}
        if(listening<0&&msg==0x312&&hud.TryGetValue(key.ToInt32()-3400,out var item))
        {
            SwitchWidget(item,item.Config.Style==0);
            handled=true;return IntPtr.Zero;
        }
        if(listening<0&&msg==0x312&&key.ToInt32() is >=3350 and <=3352)
        {
            int id=key.ToInt32()-3350;
            if(id==2)SetWidgets(hideAll);else
            {
                var panel=panels[id];
                SwitchWidget(panel,panel.Config.Style==0||id==0&&!hideAll&&!panel.Manual&&panel.Float?.IsVisible!=true);
            }
            handled=true;
        }
        return IntPtr.Zero;
    }
    private void StopPanels()
    {
        if(panelSource!=null){foreach(int id in hud.Keys)UnregisterHotKey(panelSource.Handle,3400+id);for(int i=0;i<3;i++)UnregisterHotKey(panelSource.Handle,3350+i);panelSource.RemoveHook(PanelKey);}
        if(boardingBound&&panelSource!=null)UnregisterHotKey(panelSource.Handle,BoardingId);
        if(hoverKeyBound&&panelSource!=null)UnregisterHotKey(panelSource.Handle,3490);
        hoverPanel.Float?.Close();
        SavePanels();foreach(var p in panels.Concat(hud.Values))p.Float?.Close();
    }
    private static void Decorate(PanelOptions c,Border shell,TextBlock text,bool edit)
    {
        shell.LayoutTransform=new ScaleTransform(c.Scale,c.Scale);
        shell.Background=new SolidColorBrush(Color.FromArgb((byte)Math.Max(edit?8:0,c.Back?255*c.BackgroundAlpha:0),20,27,34));
        shell.BorderThickness=new Thickness(edit?2:c.Frame?1:0);
        text.Opacity=c.Alpha;
        try{text.Foreground=(Brush)new BrushConverter().ConvertFromString(c.Color)!;}catch{text.Foreground=ivory;}
    }
    private void StylePanel(ScreenPanel p)
    {
        if(p.Float is not Window w)return;
        var c=p.Config;bool locked=c.Locked;
        w.Topmost=c.Top||w.AllowsTransparency&&editingWidgets;
        if(!w.AllowsTransparency)
        {
            w.ResizeMode=locked?ResizeMode.NoResize:ResizeMode.CanResize;
            w.WindowStyle=WindowStyle.None;
            System.Windows.Shell.WindowChrome.SetWindowChrome(w,new System.Windows.Shell.WindowChrome{CaptionHeight=0,ResizeBorderThickness=new Thickness(locked?0:6),GlassFrameThickness=new Thickness(0),CornerRadius=new CornerRadius(0)});
            return;
        }
        locked=!Editable(p);
        Decorate(c,p.Shell,p.Text,!locked);
        p.Progress.Opacity=c.Alpha;
        w.IsHitTestVisible=!locked;
        w.Cursor=locked?Cursors.Arrow:Cursors.SizeAll;
        var h=new WindowInteropHelper(w).Handle;
        if(h!=IntPtr.Zero)
        {
            int flags=PanelGet(h,-20);
            int next=DesktopPolicy.WindowFlags(flags,locked);
            if(next!=flags){PanelSet(h,-20,next);SetWindowPos(h,IntPtr.Zero,0,0,0,0,0x37);}
        }
    }
    private void FloatPanel(ScreenPanel p,bool widget)
    {
        var c=p.Config;
        var w=new Window{Title="Flight Assist   /   "+c.Name,ShowActivated=false,ShowInTaskbar=!widget,Icon=Icon,Background=charcoal,Foreground=ivory};
        p.Float=w;
        w.Left=c.X;w.Top=c.Y;
        if(widget)
        {
            w.WindowStyle=WindowStyle.None;w.ResizeMode=ResizeMode.NoResize;w.AllowsTransparency=true;
            w.Background=Brushes.Transparent;w.SizeToContent=SizeToContent.WidthAndHeight;
            var stack=new StackPanel();stack.Children.Add(p.Text);stack.Children.Add(p.Progress);
            if(p==hoverPanel){stack.Children.Clear();stack.Children.Add(p.Body);}
            p.Shell=new Border{Child=stack,BorderBrush=bronze,Padding=new Thickness(14,8,14,8)};
            w.Content=p.Shell;
            w.SourceInitialized+=(_,_)=>{
                var source=HwndSource.FromHwnd(new WindowInteropHelper(w).Handle);
                source.AddHook((IntPtr hwnd,int message,IntPtr wp,IntPtr lp,ref bool handled)=>{
                    if(message==0x84) // WM_NCHITTEST: the whole widget is a native drag surface
                    {
                        handled=true;
                        return new IntPtr(Editable(p)?2:-1);
                    }
                    if(message==0x231)StartGroupMove(p);
                    if(message==0x232){FinishGroupMove(p);if(p==hoverPanel)SaveHover();else SavePanels();} // WM_EXITSIZEMOVE
                    return IntPtr.Zero;
                });
            };
            w.PreviewMouseLeftButtonDown+=(_,e)=>{
                if(!Editable(p)||e.LeftButton!=MouseButtonState.Pressed)return;
                e.Handled=true;
                try{w.DragMove();}finally{if(p==hoverPanel)SaveHover();else SavePanels();}
            };
            w.IsVisibleChanged+=(_,_)=>{if(w.IsVisible)StylePanel(p);};
            w.ContentRendered+=(_,_)=>StylePanel(p);
            w.Closing+=(_,e)=>{if(!closing){e.Cancel=true;w.Hide();if(p==hoverPanel){hoverManual=false;hoverEdit=false;ApplyHoverStyle();}else SwitchWidget(p,false);}};
        }
        else
        {
            foreach(var type in new[]{typeof(Button),typeof(System.Windows.Controls.Primitives.ScrollBar)})
                if(TryFindResource(type) is Style style)w.Resources[type]=style;
            c.Detached=true;w.Width=c.Width;w.Height=c.Height;w.MinWidth=260;w.MinHeight=145;
            w.MouseLeftButtonDown+=(_,e)=>{if(!c.Locked&&!e.Handled&&e.LeftButton==MouseButtonState.Pressed){w.DragMove();SavePanels();}};
            w.Content=new ScrollViewer{Padding=new Thickness(6),Content=p.Body,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
            w.Closed+=(_,_)=>{
                ((ScrollViewer)w.Content).Content=null;p.Float=null;
                if(!closing){c.Detached=false;BuildBoard();SavePanels();}
            };
            w.SizeChanged+=(_,_)=>{if(w.WindowState==WindowState.Normal){c.Width=w.ActualWidth;c.Height=w.ActualHeight;}};
        }
        w.LocationChanged+=(_,_)=>{if(w.WindowState==WindowState.Normal){c.X=w.Left;c.Y=w.Top;}};
        w.SourceInitialized+=(_,_)=>StylePanel(p);
        w.Loaded+=(_,_)=>{
            var h=new WindowInteropHelper(w).Handle;
            if(GetWindowRect(h,out var r)&&!System.Windows.Forms.Screen.AllScreens.Any(s=>s.WorkingArea.IntersectsWith(new System.Drawing.Rectangle(r.Left,r.Top,60,35))))
            {w.Left=SystemParameters.WorkArea.Left+35;w.Top=SystemParameters.WorkArea.Top+35;}
        };
        StylePanel(p);if(!widget||!hideAll&&c.Style!=0)w.Show();
    }
    [StructLayout(LayoutKind.Sequential)]private struct BoundsPx{public int Left,Top,Right,Bottom;}
    [DllImport("user32.dll")]static extern bool GetWindowRect(IntPtr h,out BoundsPx r);
    private void RenderPanels(FlightSample? s,double now)
    {
        if(now-lastDraw<.45)return;
        lastDraw=now;
        var d=s?.Data;
        bool qt=d is {Pilot:true,Quantum:4}&&ops.Enabled&&ops.Quantum;
        var trip=monitor.Trip;
        var local=DateTime.Now;
        var game=AllWidgets.Any(x=>x.Config.Game&&x.Config.Style>0)&&GameFront();
        foreach(var p in panels.Take(2))
        {
            var c=p.Config;
            bool clockWidget=p==panels[1];
            if(!clockWidget&&p.WasFlying!=qt)
            {
                if(qt&&c.AutoStart){p.Manual=true;p.Hidden=false;}
                if(!qt&&c.AutoEnd)p.Manual=false;
                p.WasFlying=qt;
            }
            if(!WidgetSwitch.Visible(hideAll,c.Style,editingWidgets||p.Preview,!p.Hidden&&(!c.Game||game||p.Float?.IsActive==true)&&(clockWidget||p.Manual)))
            {if(p.Float?.IsVisible==true)p.Float.Hide();continue;}
            string text;
            int mode=Math.Max(1,c.Style);
            p.Progress.Foreground=bronze;p.Progress.Visibility=Visibility.Collapsed;
            if(clockWidget)
            {
                text=Caption(c,true,mode)+local.ToString(c.Seconds?"HH:mm:ss":"HH:mm");
                if(c.Day||c.Date)text+="\n"+(c.Day?local.ToString("dddd")+" ":"")+(c.Date?local.ToString("dd.MM.yyyy"):"");
            }
            else
            {
                bool example=p.Preview||editingWidgets&&!qt;
                double? eta=example?137:qt?trip.Eta:null,percent=example?.48:qt?trip.Progress:null,elapsed=example?126:qt?trip.Elapsed(now):null,km=example?15240000:qt?trip.Km:null;
                string Time(double? n)=>n==null?"—":TimeSpan.FromSeconds(Math.Ceiling(n.Value)).ToString(n>=3600?@"hh\:mm\:ss":@"mm\:ss");
                text=Caption(c,false,mode)+Time(eta)+(c.Percent?"    "+(percent?.ToString("P0")??"—"):"");
                if(mode==2)
                {
                    if(c.Detail)text+="\nFlugzeit   "+Time(elapsed)+"   /   "+Time(eta+elapsed);
                    if(c.Arrival)text+="\nAnkunft   "+(eta.HasValue?local.AddSeconds(eta.Value).ToString("HH:mm"):"—");
                    if(c.Distance)text+="\n"+(km?.ToString("N0")??"—")+" km";
                }
                if(mode!=3&&c.Percent&&percent.HasValue){p.Progress.Value=percent.Value;p.Progress.Visibility=Visibility.Visible;}
            }
            p.Text.Text=(editingWidgets?"BEARBEITEN · VORSCHAU\n":p.Preview?"VORSCHAU\n":"")+text;
            if(p.Float==null)FloatPanel(p,true);else if(!p.Float.IsVisible)p.Float.Show();
        }
        if(s!=null&&s.ShipClass!=activeShip){activeShip=s.ShipClass;history.Clear();}
        var flight=demo?null:connection.Current?.Vehicle?.State?.Flight?.Instruments;
        double? Ratio(double? v)=>v is >=0 and <=1?v*100:null;
        double?[] vals={s?.Speed,s!=null&&FlightValidity.Radar(s.Radar,d?.Quantum??0)?s.Radar:null,s?.Vertical,Ratio(d?.Reserve),Ratio(d?.Shield),
            Ratio(d?.Hydrogen),Ratio(d?.Fuel),Ratio(d?.Oxygen),qt?trip.Eta:null,qt?trip.Km:null,s?.Gear,d?.Vtol,
            d?.Engines==null?null:d.Engines.Value?1:0,null,s!=null&&flight?.HasAltitude==true?flight.Altitude:null,d?.Master,
            s==null?null:(int?)connection.Current?.Vehicle?.State?.Doors?.OpenState,
            s==null?null:flight?.Heading,qt&&s!=null?s.Speed/1000:null};
        for(int i=0;i<vals.Length;i++)if(vals[i] is double n&&!double.IsFinite(n))vals[i]=null;
        if(s!=null||history.Count>0&&history[^1].Values.Any(x=>x!=null))history.Add((now,vals));
        if(history.Count>172800)history.RemoveRange(0,1200);
        string[] units={"m/s","m","m/s","%","%","%","%","%","s","km","","","","","m","","","°","km/s"};
        RenderHud(s,now,vals,units,game);
        foreach(var p in panels.Skip(2))
        {
            bool applies=p.Config.Ship==""||p.Config.Ship==activeShip;
            if(p.Float is Window w&&w.IsVisible!=applies){if(applies)w.Show();else w.Hide();}
            p.Body.Visibility=applies?Visibility.Visible:Visibility.Collapsed;
            if(!p.Body.IsVisible)continue;
            foreach(var (i,pair) in p.Readings)
            {
                var v=vals[i];
                pair.Value.Text=i==13&&s!=null?PhaseLabel:v==null?"—":i is 10 or 11?v switch{1=>"Eingefahren",2=>"Fährt aus",3=>"Ausgefahren",4=>"Fährt ein",_=>"—"}:
                    i==15?v switch{1=>"NAV",2=>"SCM",3=>"Stealth",_=>"—"}:
                    i==16?v switch{1=>"Offen",2=>"Geschlossen",_=>"—"}:
                    i==12?v==1?"Ein":"Aus":v.Value.ToString(i==2?"N1":"N0")+" "+units[i];
                if(i is >=10 and <=13 or 15 or 16)continue;
                var points=new PointCollection();
                int start=Math.Max(0,history.Count-(int)Math.Min(int.MaxValue,span*2.0));
                var samples=new List<(double T,double V)>();
                for(int j=history.Count-1;j>=start;j-=Math.Max(1,(history.Count-start)/180))
                {
                    if(now-history[j].Time>span||history[j].Values[i] is not double y)break;
                    samples.Add((history[j].Time,y));
                }
                if(samples.Count>1)
                {
                    var min=samples.Min(x=>x.V);var range=Math.Max(.01,samples.Max(x=>x.V)-min);
                    foreach(var sample in samples)points.Add(new Point(183-181*(now-sample.T)/Math.Max(1,now-samples[^1].T),42-39*(sample.V-min)/range));
                }
                pair.Chart.Points=points;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Sc.Game.Telemetry.V1;
namespace Clin.FlightAssist;
public partial class MainWindow
{
    private void MinWin(object sender,RoutedEventArgs e)=>SystemCommands.MinimizeWindow(this);
    private void MaxWin(object sender,RoutedEventArgs e)
    {
        if(WindowState==WindowState.Maximized)SystemCommands.RestoreWindow(this);
        else SystemCommands.MaximizeWindow(this);
    }
    private void CloseWin(object sender,RoutedEventArgs e)=>Close();
    private void GoSearch(object sender,RoutedEventArgs e)
    {
        SearchCue.Text=FastSearch.Text;ComputerTab.IsSelected=true;
        Dispatcher.BeginInvoke(new Action(()=>{SearchCue.BringIntoView();SearchCue.Focus();SearchCue.SelectAll();}));
    }
    private void RefreshPrivacy(object sender,RoutedEventArgs e)
    {
        rulePrivacy=PrivateView.IsChecked==true;
        displayFeed.PrivateView=rulePrivacy;
        refreshReview?.Invoke();
        if(rulePrivacy)
        {
            HideBackup();
            lock(gate){currentValues=new();engineRules.Reset();}
            backlog.RemoveAll(b=>VoicePolicy.Private(b.Call));
            boardingInfo.Text="";displayFeed.Update(null,null,null);
            if(displayQr.Source!=null)ClearDisplayQr();
            lastSpoken="";reasons.Clear();if(VoicePolicy.PrivateKey(signalKey)||signalKey==Greeting.First)StopSignal();
            if(speakingKey==Greeting.First||VoicePolicy.PrivateKey(speakingKey))StopSpeech();
            DrawRules();
        }
        refreshAt=0;
        var now=clock.Elapsed.TotalSeconds;
        bool fresh;
        lock(gate)fresh=latest!=null&&now-received<1.5;
        ShowLive(fresh,now);
    }
    private FlightSample? demoMeter;
    private void SearchEnter(object sender,System.Windows.Input.KeyEventArgs e){if(e.Key==System.Windows.Input.Key.Enter)GoSearch(sender,e);}
    private double refreshAt;
    private Window? satellite;
    private Button? bringBack;
    private void Detach(object sender,RoutedEventArgs e)
    {
        if(satellite!=null){satellite.Close();return;}
        LiveHost.Children.Remove(Deck);
        var win=new Window{Title="Flight Assist   /   Telemetrie",Width=1120,Height=690,MinWidth=590,MinHeight=400,
            Background=Background,Foreground=Foreground,FontFamily=FontFamily,FontSize=FontSize,Icon=Icon};
        win.Resources.MergedDictionaries.Add(Resources);
        satellite=win;FrameTelemetry(win);DetachBtn.Content=T("Andocken","Dock");
        bringBack=new Button{Content=T("Telemetrie zurückholen","Dock telemetry"),HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
        bringBack.Click+=Detach;LiveHost.Children.Add(bringBack);
        win.Closed+=(_,_)=>{win.Content=null;LiveHost.Children.Clear();LiveHost.Children.Add(Deck);satellite=null;DetachBtn.Content=T("Zweites Fenster","Separate window");};
        win.Show();
    }
    private sealed record Tile(Border Box,Expander Body,TextBlock[] Values,ProgressBar[] Bars);
    private readonly Dictionary<string,Tile> cards=new();
    private readonly List<(TextBlock Text,ProgressBar Scale)> meters=new();
    private bool arranging;
    private void ResizeDeck(object sender,SizeChangedEventArgs e)
    {
        double w=e.NewSize.Width;
        Tiles.ItemWidth=Math.Max(1,Math.Floor(w/(w>=840?3:w>=530?2:1))-.5);
    }
    private void LayoutChange(object sender,RoutedEventArgs e){custom.Fold=FoldBox.IsChecked==true;PersistSafe();}
    private void ResetLayout(object sender,RoutedEventArgs e)
    {
        custom.Layout=Array.Empty<string>();custom.Folded.Clear();Tiles.Children.Clear();cards.Clear();PersistSafe();
    }
    private void ArrangeTiles()
    {
        Tiles.Children.Clear();
        foreach(var k in custom.Layout.Concat(cards.Keys).Distinct())
            if(cards.TryGetValue(k,out var tile))Tiles.Children.Add(tile.Box);
    }
    private void MoveCard(string key,int dir)
    {
        var order=Tiles.Children.Cast<Border>().Select(b=>(string)b.Tag).ToList();
        var index=order.IndexOf(key);int dest=index+dir;
        if(index<0||dest<0||dest>=order.Count)return;
        order.RemoveAt(index);order.Insert(dest,key);custom.Layout=order.ToArray();ArrangeTiles();PersistSafe();
    }
    private static SolidColorBrush Ink(byte r,byte g,byte b)=>new(Color.FromRgb(r,g,b));
    private static Border PanelBox(UIElement child)=>new(){Child=child,Background=Ink(22,37,46),CornerRadius=new CornerRadius(5),Margin=new Thickness(4),Padding=new Thickness(11,7,11,8)};
    private static ProgressBar Scale()=>new(){Height=4,Maximum=100,Foreground=Brushes.MediumTurquoise,Background=Ink(40,61,72),BorderThickness=new Thickness(0)};
    private void Meter(int n,string label,string? value,double? ratio)
    {
        if(meters.Count<=n)
        {
            var body=new DockPanel();
            var text=new TextBlock{FontFamily=new FontFamily("Consolas"),FontSize=23,Foreground=Brushes.PaleTurquoise,FontWeight=FontWeights.SemiBold};
            var bar=Scale();
            if(n==1){bar.Orientation=Orientation.Vertical;bar.Width=6;bar.Height=56;DockPanel.SetDock(bar,Dock.Right);}
            else DockPanel.SetDock(bar,Dock.Bottom);
            body.Children.Add(bar);
            var stack=new StackPanel();
            stack.Children.Add(new TextBlock{Text=label,FontSize=11,Foreground=Brushes.LightSteelBlue});stack.Children.Add(text);
            body.Children.Add(stack);Instruments.Children.Add(PanelBox(body));meters.Add((text,bar));
        }
        var meter=meters[n];meter.Text.Text=value??"—";
        meter.Scale.Value=ratio is double x&&double.IsFinite(x)?Math.Clamp(x*100,0,100):0;
        meter.Scale.Foreground=n==2&&ratio<0?Brushes.Goldenrod:Brushes.MediumTurquoise;
        if(n==2)meter.Scale.Value=ratio is double z&&double.IsFinite(z)?Math.Clamp(Math.Abs(z)*100,0,100):0;
    }
    private void Card(string title,params (string Label,string? Value)[] rows)
    {
        if(!cards.TryGetValue(title,out var tile))
        {
            var head=new StackPanel{Orientation=Orientation.Horizontal};
            head.Children.Add(new TextBlock{Text=title.ToUpperInvariant(),Foreground=Brushes.PaleTurquoise,FontSize=12,FontWeight=FontWeights.Bold,VerticalAlignment=VerticalAlignment.Center});
            foreach(int dir in new[]{-1,1})
            {
                var move=new Button{Content=dir<0?"‹":"›",FontSize=14,Padding=new Thickness(6,0,6,0),Margin=new Thickness(4,0,0,0),Background=Brushes.Transparent,BorderThickness=new Thickness(0)};
                move.Click+=(_,_)=>MoveCard(title,dir);head.Children.Add(move);
            }
            var body=new StackPanel{Margin=new Thickness(0,5,0,0)};
            var exp=new Expander{Foreground=ivory,Margin=new Thickness(14,7,6,7),Header=head,Content=body};
            var box=PanelBox(exp);box.Tag=title;box.VerticalAlignment=VerticalAlignment.Top;
            tile=new Tile(box,exp,new TextBlock[rows.Length],new ProgressBar[rows.Length]);cards[title]=tile;
            for(int j=0;j<rows.Length;j++)
            {
                var row=new DockPanel{Margin=new Thickness(0,2,0,1)};
                row.Children.Add(new TextBlock{Text=rows[j].Label,Foreground=Brushes.LightSteelBlue,FontSize=12,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,1,8,1)});
                row.Children.Add(tile.Values[j]=new TextBlock{TextAlignment=TextAlignment.Right,TextWrapping=TextWrapping.Wrap,FontSize=13,Margin=new Thickness(0,1,0,1)});
                body.Children.Add(row);body.Children.Add(tile.Bars[j]=Scale());
            }
            exp.Collapsed+=(_,_)=>{if(!arranging){custom.Folded.Add(title);PersistSafe();}};
            exp.Expanded+=(_,_)=>{if(!arranging){custom.Folded.Remove(title);PersistSafe();}};
            ArrangeTiles();
        }
        bool empty=rows.All(r=>string.IsNullOrWhiteSpace(r.Value));
        arranging=true;tile.Body.IsExpanded=!custom.Folded.Contains(title)&&!(empty&&custom.Fold);
        tile.Box.Opacity=empty ? 0.62 : 1;arranging=false;
        for(int j=0;j<rows.Length;j++)
        {
            var v=rows[j].Value;var bar=tile.Bars[j];
            tile.Values[j].Text=string.IsNullOrWhiteSpace(v)?"—":v;
            if(v!=null&&v.EndsWith("%")&&double.TryParse(v.TrimEnd('%').Trim(),out double percent)&&double.IsFinite(percent))
            {
                bar.Visibility=Visibility.Visible;bar.Value=Math.Clamp(percent,0,100);
                bar.Foreground=rows[j].Label=="Spool"?Brushes.MediumTurquoise:percent<=15?Brushes.Salmon:percent<35?Brushes.Goldenrod:Brushes.MediumAquamarine;
            }
            else bar.Visibility=Visibility.Collapsed;
        }
    }
    private void ShowLive(bool fresh,double now)
    {
        if((!LiveTab.IsSelected&&satellite==null)||now<refreshAt)return;
        refreshAt=now+.25;
        var f=fresh&&!demo?connection.Current:null;
        var g=f?.Game;var d=g?.Debug;var a=f?.Actor?.State;var v=f?.Vehicle?.State;
        var i=v?.Flight?.Instruments;var st=v?.Flight?.State;var q=v?.QuantumTravel;
        var vit=f?.Actor?.Vitals;var loc=a?.Location;var c=a?.TrackedContract?.Details;
        bool hide=PrivateView.IsChecked==true;
        static string? Loc(LocationName? l)=>string.IsNullOrWhiteSpace(l?.DisplayName)?l?.Id:l.DisplayName;
        static string? Num(double? n,string unit)=>n is double x&&double.IsFinite(x)?x.ToString("N1")+" "+unit:null;
        static string? Pct(double? n)=>n?.ToString("P0");
        static string? Ratio(Gauge? x)=>x!=null&&x.Max>0?Pct((double)x.Current/x.Max):null;
        string? Flag(bool? b)=>b==null?null:b.Value?T("Ja","Yes"):T("Nein","No");
        StreamState.Text=f==null?(demo?T("Simulation · Instrumententest","Simulation · instrument test"):Translate("Warte auf Telemetrie")):"LIVE   /   127.0.0.1:2942    ·    #"+f.Header.Sequence;
        Card(T("Spielsitzung","Session"),("Status",g?.State.ToString()),(T("Modus","Mode"),g?.GameMode),(T("Menü offen","Menu open"),Flag(g?.MenuOpen)));
        Card(T("Leistung","Performance"),("FPS",Num(d?.Fps,"fps")),("GPU",d?.HasGpuMs==true?Num(d.GpuMs,"ms"):null),("Ping",Num(d?.Network?.PingMs,"ms")),("Server",Num(d?.Server?.Fps,"fps")));
        Card(T("Vitalwerte","Vitals"),(T("Gesundheit","Health"),Ratio(vit?.Health)),("O₂",Ratio(vit?.Oxygen)),(T("Puls","Heart rate"),Num(vit?.HeartRate,"bpm")),(T("Atemluft","Breathable"),Flag(f?.Actor?.Environment?.BreathableAtmosphere)));
        var test=demo?demoMeter:null;
        double? speed=test?.Speed??(double?)i?.Speed;
        double? radar=test?.Radar??(double?)i?.RadarAltitude;
        double? vsi=test?.Vertical??(double?)i?.VerticalSpeedIndicator;
        if(!FlightValidity.Radar(radar??0,(int?)q?.State??0))radar=null;
        Meter(0,T("TEMPO · 0–1 000","SPEED · 0–1 000"),Num(speed,"m/s"),speed/1000);
        Meter(1,T("RADAR · 0–500","RADAR · 0–500"),radar>0?Num(radar,"m"):null,radar/500);
        Meter(2,T("VERTIKAL · ±50","VERTICAL · ±50"),(vsi>0?"↑ ":vsi<0?"↓ ":"")+ (Num(vsi,"m/s")??"—"),vsi/50);
        int gear=test?.Gear??(st?.HasGear==true?(int)st.Gear:0);
        string gs=gear switch{1=>T("△ Eingefahren","△ Up"),2=>T("↓ Fährt aus","↓ Deploying"),3=>T("● Ausgefahren","● Down"),4=>T("↑ Fährt ein","↑ Retracting"),_=>"—"};
        int prox=(int?)v?.Annunciators?.Prox??0, missile=(int?)v?.Annunciators?.Misl??0;
        var warnings=new List<string>();
        if(missile>=3)warnings.Add(T("RAKETE","MISSILE"));
        if(prox>=3&&!liveRules.Quiet)warnings.Add(T("ANNÄHERUNG","PROXIMITY"));
        lock(gate)if(extras.CombatValid && v?.Shields?.Level<=.15)warnings.Add(T("SCHILD NIEDRIG","LOW SHIELD"));
        lock(gate)if(f!=null && extras.HydrogenCritical)warnings.Add(T("H₂ NIEDRIG","LOW H₂"));
        Alerts.Foreground=warnings.Count>0?Brushes.Salmon:Brushes.MediumAquamarine;
        Alerts.Text=string.Join("    /    ",new[]{test?.Ship??v?.Name??a?.Locomotion.ToString()??"—",T("Fahrwerk ","Gear ")+gs}.Concat(warnings));
        Card(T("Systeme","Systems"),("Master",v?.MasterMode?.Mode.ToString()),(T("Schilde","Shields"),Pct(v?.Shields?.Level)),(T("Zustand","Condition"),v?.HasHealth==true?Pct(v.Health):null),("H₂",Pct(i?.HydrogenFuel)),("Boost",Pct(i?.Boost?.Reserves)),("PROX",v?.Annunciators?.Prox.ToString()));
        Card("Quantum",("Status",q?.State.ToString()),("Spool",Pct(q?.SpoolRatio)),(T("Kalibrierung","Calibration"),Pct(q?.CalibrationRatio)),(T("Ziel","Destination"),hide?null:Loc(q?.Destination)),("Quantum Fuel",i?.HasQuantumFuel==true?Pct(i.QuantumFuel):null));
        Card(T("Navigation","Navigation"),(T("Ort","Location"),hide||loc==null?null:string.Join("  ›  ",loc.Hierarchy.Select(Loc))),(T("Gebiet","Jurisdiction"),hide?null:Loc(loc?.Jurisdiction)),("Armistice",Flag(loc?.ArmisticeZone)));
        Card(T("Spielerstatus","Actor status"),(T("Bewegung","Movement"),a?.Locomotion.ToString()),("Crew",a?.CrewRole.ToString()),("Operator",a?.HasOperatorMode==true?a.OperatorMode.ToString():null),
            ("UEC",hide?null:a?.UecBalance.ToString("N0")));
        Card(T("Pilot & Recht","Pilot & law"),("Pilot",hide?null:a?.PlayerName),("CrimeStat",a?.CrimeStat.ToString()));
        Card(T("Verfolgter Auftrag","Tracked contract"),(T("Titel","Title"),hide?null:c?.Title),(T("Auftraggeber","Giver"),hide?null:c?.GiverName),(T("Ziel","Objective"),hide?null:c?.CurrentObjective?.Text),(T("Fortschritt","Progress"),hide||c==null?null:$"{c.ObjectivesCompleted} / {c.ObjectivesTotal}"));
    }
}

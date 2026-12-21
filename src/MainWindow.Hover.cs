using System;
using System.IO;
using System.Linq;
using System.Windows.Input;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Line=System.Windows.Shapes.Line;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    private HoverOptions hover=new();
    private readonly ScreenPanel hoverPanel=new(){Config=new(){Name="Hover Assist",Style=1}};
    private HoverLatch hoverLatch=new();
    private HoverActivation hoverActivation=new();
    private bool hoverAuto;
    private readonly TextBlock hoverMessage=LabelOps("");
    private readonly HoverFace liveFace=new();
    private HoverFace? sampleFace;
    private Border? sampleBox;
    private StackPanel? hoverArea;
    private HoverOptions hoverDefaults=new();
    private sealed class HoverFace
    {
        public readonly StackPanel Body=new(){Width=300};
        public readonly TextBlock Values=LabelOps(""),Status=LabelOps("");
        public readonly Line Bar=new();
        public HoverFace()
        {
            Body.Effect=new System.Windows.Media.Effects.DropShadowEffect{BlurRadius=3,ShadowDepth=1,Opacity=.9,Color=Colors.Black};
            var canvas=new Canvas{Width=300,Height=106};
            for(int i=-4;i<=4;i++)
            {
                double y=53+i*11;
                canvas.Children.Add(new Line{X1=143,X2=157,Y1=y,Y2=y,Stroke=bronze,StrokeThickness=1});
            }
            canvas.Children.Add(new Line{X1=4,X2=296,Y1=53,Y2=53,Stroke=ivory,StrokeThickness=2,StrokeDashArray=new DoubleCollection{5,3}});
            canvas.Children.Add(Bar);
            Body.Children.Add(new TextBlock{Text="CLIN     /     HOVER ASSIST",Foreground=Brushes.Wheat,FontWeight=FontWeights.SemiBold});
            Values.Margin=new Thickness(0,6,0,0);Values.Foreground=ivory;Status.FontWeight=FontWeights.Bold;
            Body.Children.Add(Values);Body.Children.Add(canvas);Body.Children.Add(Status);
        }
    }
    private bool? hoverManual;
    private bool hoverEdit,hoverKeyBound,hoverFault;
    private string hoverShip="";
    private string HoverPath=>Path.Combine(dataDir,"hover-assist.json");
    private void InitHover()
    {
        try
        {
            if(File.Exists(HoverPath))
            {
                hover=HoverOptions.Load(File.ReadAllText(HoverPath));
            }
            hoverDefaults=hover.Profile();
            if(!libraryBlocked&&workspace.Active!=""&&workspace.Layouts.Keys.Any(k=>!workspace.HoverProfiles.ContainsKey(k)))
                EditWorkspace(w=>{foreach(var key in w.Layouts.Keys)w.HoverProfiles.TryAdd(key,hover.Profile());});
        }
        catch(Exception ex){hoverMessage.Text=ex.Message;hover.Enabled=false;hoverDefaults=hover.Profile();}
        var note=LabelOps(T("Nur Höhe · Bug, Heck und Rollwinkel unbekannt","Height only · nose, tail and bank unknown"));
        note.Foreground=Brushes.Silver;note.FontSize=12;liveFace.Body.Children.Add(note);
        hoverPanel.Body.Children.Add(liveFace.Body);
        RecallHover();
    }
    private void RecallHover()
    {
        var next=workspace.HoverProfiles.TryGetValue(workspace.Active,out var config)?config:hoverDefaults;
        hover=next.WithLocal(hover);
        hoverManual=null;hoverEdit=false;hoverLatch=new();hoverActivation=new();hoverAuto=false;
        hoverPanel.Config.X=hover.X;hoverPanel.Config.Y=hover.Y;
        if(hoverPanel.Float is Window w){w.Hide();w.Left=hover.X;w.Top=hover.Y;}
        ApplyHoverStyle();
    }
    private void OpenHover()
    {
        Dispatcher.BeginInvoke(new Action(()=>{
            if(hoverArea==null||!hoverArea.IsLoaded)return;
            widgetHost.UpdateLayout();
            if(widgetHost.Parent is ScrollViewer scroll)
                scroll.ScrollToVerticalOffset(Math.Max(0,hoverArea.TranslatePoint(new Point(),widgetHost).Y-14));
            else hoverArea.BringIntoView();
        }));
    }
    private void EnableHover(bool active)
    {
        hover.Enabled=active;hoverManual=null;hoverEdit=false;hoverActivation=new();hoverLatch=new();
        ApplyHoverStyle();SaveHover();BuildWidgets();
    }
    private Brush hoverInk=Brushes.White;
    private void ApplyHoverStyle()
    {
        hoverPanel.Config.Style=hover.Enabled?1:0;
        hoverPanel.Config.Color=hover.BarColor;
        hoverPanel.Config.Frame=hover.Frame;
        hoverPanel.Config.Alpha=hover.Alpha;
        hoverInk=(Brush)new BrushConverter().ConvertFromString(hover.BarColor)!;
        if(sampleBox!=null)
        {
            sampleBox.BorderThickness=new Thickness(hover.Frame?1:0);
            sampleBox.Background=new SolidColorBrush(Color.FromArgb((byte)(255*hover.Background),20,27,34));
            sampleBox.LayoutTransform=new ScaleTransform(hover.Scale,hover.Scale);
        }
        hoverPanel.Config.Scale=hover.Scale;
        hoverPanel.Config.Locked=hover.Locked&&!hoverEdit;
        hoverPanel.Config.BackgroundAlpha=hover.Background;
        hoverPanel.Body.Opacity=1;
        StylePanel(hoverPanel);
    }
    private void SaveHover()
    {
        try
        {
            hover.X=hoverPanel.Config.X;hover.Y=hoverPanel.Config.Y;
            if(!hover.Valid())throw new InvalidDataException("Hover Assist · Werte prüfen");
            if(!libraryBlocked&&workspace.Active!="")EditWorkspace(w=>w.HoverProfiles[w.Active]=hover.Profile());
            Atomic(HoverPath,JsonSerializer.Serialize(hover));
            DrawOverview();
        }
        catch(Exception ex){hoverMessage.Text=ex.Message;Log("Hover · "+ex.Message);}
    }
    private void BindHover()
    {
        if(panelSource==null)return;
        if(hoverKeyBound)UnregisterHotKey(panelSource.Handle,3490);
        hoverKeyBound=hover.Hotkey&&Bind(panelSource.Handle,3490,hover.Key);
        if(hover.Hotkey&&!hoverKeyBound)hoverMessage.Text=KeyName(hover.Key)+T(" ist belegt"," already in use");
    }
    private FlightSample? HoverSample()
    {
        lock(gate)return !demo&&status=="Verbunden"&&clock.Elapsed.TotalSeconds-received<1.5?latest:null;
    }
    private void ToggleHover()
    {
        if(!hover.Enabled||hideAll||HoverSample() is not {Active:true,Landed:false})
        {hoverMessage.Text=T("Widget und Flugdaten prüfen. Nur im Flug verfügbar.","Check widget and telemetry. Flight only.");return;}
        hoverManual=!(hoverManual??hoverAuto);
        hoverMessage.Text=hoverManual==true?"Manuell · AN":"Manuell · AUS";
    }
    private void HoverEditor()
    {
        var area=Section(widgetHost,"Hover Assist   /   "+workspace.Active);
        hoverArea=area;
        sampleFace=new HoverFace();
        sampleBox=new Border{Child=sampleFace.Body,BorderBrush=bronze,Padding=new Thickness(14,8,14,8)};
        area.Children.Add(new Viewbox{Child=sampleBox,StretchDirection=StretchDirection.DownOnly,MaxHeight=280,HorizontalAlignment=HorizontalAlignment.Left});
        ApplyHoverStyle();
        var flags=new WrapPanel();area.Children.Add(flags);
        void Flag(string name,bool value,Action<bool> apply)=>Option(flags,name,value,b=>{apply(b);ApplyHoverStyle();SaveHover();});
        Option(flags,T("Aktiv","Enabled"),hover.Enabled,EnableHover);
        Flag(T("Automatisch mit VTOL","Automatic with VTOL"),hover.AutoVtol,b=>{hover.AutoVtol=b;hoverManual=null;});
        Flag(T("Zielhöhe ansagen","Call target height"),hover.Speak,b=>hover.Speak=b);
        Flag(T("Höhe","Height"),hover.Height,b=>hover.Height=b);
        Flag(T("Vertikalrate","Vertical speed"),hover.Rate,b=>hover.Rate=b);
        Flag(T("Automatischer Farbwechsel","Dynamic colors"),hover.Color,b=>hover.Color=b);
        Flag(T("Ohne VTOL ausblenden","Hide without VTOL"),hover.AutoHide,b=>hover.AutoHide=b);
        Flag(T("Adaptive Skalierung","Adaptive scale"),hover.Adaptive,b=>hover.Adaptive=b);
        Flag(T("Rahmen","Frame"),hover.Frame,b=>hover.Frame=b);
        Flag(T("Position sperren","Lock position"),hover.Locked,b=>{hover.Locked=b;hoverEdit=false;});
        HoverShortcut(area);
        area.Children.Add(LabelOps(T("Flugwerte und Darstellung · Zahlen mit „Werte speichern“ übernehmen","Flight and appearance · select Save values after editing")));
        var row=new WrapPanel();area.Children.Add(row);
        TextBox Input(string label,double v)
        {
            var box=new StackPanel{Margin=new Thickness(4)};
            box.Children.Add(LabelOps(label));
            var field=new TextBox{Text=v.ToString("0.##"),Width=98};
            box.Children.Add(field);row.Children.Add(box);return field;
        }
        var target=Input(T("Ziel (m)","Target (m)"),hover.Target);
        var band=Input(T("Toleranz ± m","Tolerance ± m"),hover.Band);
        var limit=Input(T("Einblenden ≤ m","Show ≤ m"),hover.Limit);
        var rate=Input(T("Max. ± m/s","Max. ± m/s"),hover.MaxRate);
        var scale=Input(T("Größe %","Size %"),hover.Scale*100);
        var alpha=Input(T("Textdeckkraft %","Text opacity %"),hover.Alpha*100);
        var range=Input(T("Dynamisch ab (m)","Range (m)"),hover.Range);
        var hold=Input(T("Stabil (s)","Hold (s)"),hover.Hold);
        var font=Input(T("Schriftgröße","Font size"),hover.Font);
        var length=Input(T("Strichlänge","Line length"),hover.Length);
        var stroke=Input(T("Strichstärke","Line width"),hover.Stroke);
        var bg=Input(T("Hintergrund %","Background opacity %"),hover.Background*100);
        var ink=Input(T("Strichfarbe","Line color"),0);ink.Text=hover.BarColor;
        area.Children.Add(LabelOps(T("Farbe als #RRGGBB. Für eine durchgehend eigene Farbe den automatischen Farbwechsel ausschalten.","Enter #RRGGBB. Disable automatic colors for a fixed color.")));
        var tools=new WrapPanel();area.Children.Add(tools);
        Cmd(tools,T("Werte speichern","Save values"),()=>{
            try
            {
                double h=Number(target,.1,50,"Ziel"),b=Number(band,.01,5,"± m"),m=Number(limit,.1,200,"Limit"),
                    v=Number(rate,.01,5,"± m/s"),z=Number(scale,50,300,"%"),a=Number(alpha,20,100,"%");
                if(b>=h||m<h+b)throw new ArgumentException(T("Toleranz kleiner als Ziel wählen und Anzeigebereich vergrößern.","Check target tolerance and display range."));
                var next=hover.WithLocal(hover);
                next.Target=h;next.Band=b;next.Limit=m;next.MaxRate=v;next.Scale=z/100;next.Alpha=a/100;
                next.Range=Number(range,h+b,m,"Dynamik");next.Hold=Number(hold,0,15,"Stabil");
                next.Font=Number(font,10,32,"Schrift");next.Length=Number(length,40,294,"Länge");
                next.Stroke=Number(stroke,1,10,"Stärke");next.Background=Number(bg,0,100,"%")/100;
                next.BarColor=ink.Text.Trim().ToUpperInvariant();
                if(!next.Valid())throw new ArgumentException("Strichfarbe · #RRGGBB");
                hover=next;hoverLatch=new();
                ApplyHoverStyle();hoverMessage.Text=T("Übernommen","Applied");SaveHover();
            }
            catch(Exception ex){hoverMessage.Text=ex.Message;}
        });
        Cmd(tools,T("Manuell an/aus","Toggle manually"),ToggleHover);
        Cmd(tools,T("Zur Automatik","Resume auto"),()=>{hoverManual=null;hoverMessage.Text="Auto";});
        Cmd(tools,T("Vorschau / verschieben","Preview / move"),()=>{
            hoverEdit=!hoverEdit;ApplyHoverStyle();SaveHover();
            hoverMessage.Text=hoverEdit?T("Vorschau aktiv · erneut klicken zum Beenden","Preview · click again to finish"):T("Vorschau beendet","Preview ended");
        });
        Cmd(tools,T("Bodenhöhe merken","Set ground reference"),()=>{
            var f=HoverSample();
            if(f==null||!HoverLogic.CanZero(f)){hoverMessage.Text=T("Auf ebener Fläche landen und stillstehen. Gültige Radarhöhe erforderlich.","Land and stop on flat ground with valid radar.");return;}
            hover.Zero[f.ShipClass]=f.Radar;hoverMessage.Text=$"{f.ShipClass} · −{f.Radar:F2} m";SaveHover();
        });
        Cmd(tools,T("Kalibrierung zurücksetzen","Reset calibration"),()=>{
            if(HoverSample() is not {Active:true} f){hoverMessage.Text=T("Kein aktives Schiff","No active ship");return;}
            hover.Zero.Remove(f.ShipClass);hoverMessage.Text=f.ShipClass+" · Profil";SaveHover();
        });
        Cmd(tools,T("Standard wiederherstellen","Restore defaults"),()=>{
            if(MessageBox.Show(this,T("Hover Assist im aktuellen HUD zurücksetzen? Kalibrierungen bleiben erhalten.","Reset this HUD’s Hover Assist? Keep calibration."),"CLIN",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
            hover=new HoverOptions{Zero=hover.Zero};BindHover();
            hoverPanel.Config.X=hover.X;hoverPanel.Config.Y=hover.Y;
            SaveHover();RecallHover();BuildWidgets();OpenHover();
        });
        area.Children.Add(LabelOps(T("Gestrichelt = Ziel. Die dicke Linie folgt der Höhe. Bodenreferenz nur für diesen Schiffstyp. Keine Messung an der Rampe.",
            "Dashed = target. Thick line = height. Reference applies to this ship type only. Ramp clearance unknown.")));
        if(hoverMessage.Parent is Panel old)old.Children.Remove(hoverMessage);
        area.Children.Add(hoverMessage);
    }
    private void HoverShortcut(Panel area)
    {
        var row=new WrapPanel();area.Children.Add(row);
        string Caption()=>"Hotkey · "+(hover.Hotkey?KeyName(hover.Key):"—");
        var key=Cmd(row,Caption(),()=>{listening=490;hoverMessage.Text=T("Taste drücken · Esc bricht ab","Press shortcut · Esc cancels");});
        key.LostKeyboardFocus+=(_,_)=>{if(listening==490){listening=-1;hoverMessage.Text="";}};
        key.PreviewKeyDown+=(_,e)=>{
            if(listening!=490)return;
            e.Handled=true;
            var k=e.Key==Key.System?e.SystemKey:e.Key;
            if(k is Key.LeftCtrl or Key.RightCtrl or Key.LeftAlt or Key.RightAlt or Key.LeftShift or Key.RightShift)return;
            listening=-1;hoverMessage.Text="";
            if(k==Key.Escape)return;
            int value=((int)Keyboard.Modifiers<<8)|KeyInterop.VirtualKeyFromKey(k);
            if(value==0||!Shortcut.Valid(value)||custom.Keys.Contains(value)||hud.Values.Any(x=>x.Config.ShortcutKey==value))
            {hoverMessage.Text=T("Belegt oder unzulässig","In use or invalid");return;}
            int old=hover.Key;bool on=hover.Hotkey;
            hover.Hotkey=true;hover.Key=value;BindHover();
            if(!hoverKeyBound){hover.Key=old;hover.Hotkey=on;BindHover();return;}
            key.Content=Caption();SaveHover();
        };
        Cmd(row,T("Hotkey löschen","Clear shortcut"),()=>{hover.Hotkey=false;BindHover();key.Content=Caption();SaveHover();});
    }
    private void PaintHover(HoverFace face,HoverReading h,string mode,bool held)
    {
        face.Body.Opacity=hover.Alpha;
        face.Values.FontSize=hover.Font;face.Status.FontSize=hover.Font;
        face.Bar.X1=150-hover.Length/2;face.Bar.X2=150+hover.Length/2;
        face.Bar.StrokeThickness=hover.Stroke;
        face.Bar.Y1=face.Bar.Y2=53-45*h.Travel;
        var color=!hover.Color?hoverInk:held?Brushes.MediumAquamarine:
            h.Error< -hover.Band?Brushes.Salmon:h.Error>5?hoverInk:h.Error>1?Brushes.Khaki:Brushes.Orange;
        face.Bar.Stroke=face.Status.Foreground=color;
        string vs=double.IsFinite(h.Rate)?$"{h.Rate:+0.00;-0.00;0.00} m/s":"—";
        string height=h.Height<0?"< 0":h.Height.ToString("F2");
        face.Values.Text=mode+"   "+(hover.Height?$"{height} m    ":"")+(hover.Rate?vs:"")+
            $"\n{T("Ziel","Target")} {hover.Target:F2} m    ·    Offset {h.Offset:F2} m";
        face.Status.Text=held?T("ZIELHÖHE STABIL","HEIGHT STABLE"):
            h.Stable?T("ZIELHÖHE HALTEN","HOLD HEIGHT"):
            h.Within?T("IM BAND · RATE PRÜFEN","IN BAND · CHECK RATE"):
            (h.Error>0?T("ZU HOCH","HIGH"):T("ZU TIEF","LOW"))+$"   {Math.Abs(h.Error):F2} m";
    }
    private void RenderHover(FlightSample? f,double now,double stamp)
    {
        if(f!=null&&hoverShip!=f.ShipClass){hoverShip=f.ShipClass;hoverManual=null;}
        if(f==null||!f.Active||f.Landed)hoverManual=null;
        hoverAuto=hoverActivation.Automatic(f,hover);
        bool preview=hoverEdit||editingWidgets;
        var reading=hideAll||preview?null:HoverLogic.Read(f,prefs,hover,hoverManual??hoverAuto);
        if(hoverLatch.Step(hoverShip,reading,stamp,hover.Hold)&&hover.Speak&&prefs.Enabled)
            Enqueue(new("ops.HoverHeight","Target height reached.","Zielhöhe erreicht.",1),epoch,now,false);
        double amplitude=(hover.Range-hover.Target)/2;
        double error=amplitude*(1+Math.Cos(now*.7));
        double demoRate=-amplitude*.7*Math.Sin(now*.7);
        var example=new HoverReading(hover.Target+error,error,demoRate,0,error<=hover.Band,false)
            {Travel=HoverReading.Position(error,hover)};
        if(sampleFace?.Body.IsVisible==true)
        {
            var live=reading??HoverLogic.Read(f,prefs,hover,true);
            PaintHover(sampleFace,live??example,live==null?"DEMO":"LIVE",reading!=null&&hoverLatch.Held);
        }
        if(hideAll||(!preview&&reading==null))
        {
            if(hoverPanel.Float?.IsVisible==true)hoverPanel.Float.Hide();
            return;
        }
        PaintHover(liveFace,reading??example,preview?"DEMO":f?.Data?.Vtol==3?"VTOL":"MAN",hoverLatch.Held);
        if(hoverPanel.Float==null)FloatPanel(hoverPanel,true);
        else if(!hoverPanel.Float.IsVisible)hoverPanel.Float.Show();
    }
}

using System;
using System.IO;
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
    private readonly HoverLatch hoverLatch=new();
    private readonly TextBlock hoverMessage=LabelOps("");
    private readonly TextBlock hoverStatus=LabelOps("");
    private readonly TextBlock hoverValues=LabelOps("");
    private readonly Line hoverBar=new(){X1=53,X2=247,StrokeThickness=4};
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
                var saved=JsonSerializer.Deserialize<HoverOptions>(File.ReadAllText(HoverPath));
                if(saved?.Valid()!=true)throw new InvalidDataException("Hover Assist · Optionen prüfen");
                hover=saved;
            }
        }
        catch(Exception ex){hoverMessage.Text=ex.Message;hover.Enabled=false;}
        hoverPanel.Config.X=hover.X;hoverPanel.Config.Y=hover.Y;
        var canvas=new Canvas{Width=300,Height=106};
        for(int i=-4;i<=4;i++)
        {
            double y=53+i*11;
            canvas.Children.Add(new Line{X1=143,X2=157,Y1=y,Y2=y,Stroke=bronze,StrokeThickness=1});
        }
        canvas.Children.Add(new Line{X1=4,X2=296,Y1=53,Y2=53,Stroke=ivory,StrokeThickness=2,StrokeDashArray=new DoubleCollection{5,3}});
        canvas.Children.Add(hoverBar);
        var body=new StackPanel{Width=300};
        var heading=LabelOps("CLIN     /     HOVER ASSIST");
        heading.Foreground=Brushes.Wheat;heading.FontWeight=FontWeights.SemiBold;
        body.Children.Add(heading);
        hoverValues.FontSize=16;hoverValues.Margin=new Thickness(0,6,0,0);
        body.Children.Add(hoverValues);body.Children.Add(canvas);
        hoverStatus.FontWeight=FontWeights.Bold;hoverStatus.FontSize=15;
        body.Children.Add(hoverStatus);
        var note=LabelOps(T("Nur Höhe · Bug, Heck und Rollwinkel unbekannt","Height only · nose, tail and bank unknown"));
        note.Foreground=Brushes.Silver;note.FontSize=12;body.Children.Add(note);
        hoverPanel.Body.Children.Add(body);
        ApplyHoverStyle();
    }
    private void ApplyHoverStyle()
    {
        hoverPanel.Config.Scale=hover.Scale;
        hoverPanel.Config.Locked=!hoverEdit;
        hoverPanel.Config.BackgroundAlpha=.85*hover.Alpha;
        hoverPanel.Body.Opacity=hover.Alpha;
        StylePanel(hoverPanel);
    }
    private void SaveHover()
    {
        try
        {
            hover.X=hoverPanel.Config.X;hover.Y=hoverPanel.Config.Y;
            if(!hover.Valid())throw new InvalidDataException("Hover Assist · Werte prüfen");
            Atomic(HoverPath,JsonSerializer.Serialize(hover));
        }
        catch(Exception ex){hoverMessage.Text=ex.Message;Log("Hover · "+ex.Message);}
    }
    private void BindHover()
    {
        if(panelSource==null)return;
        if(hoverKeyBound)UnregisterHotKey(panelSource.Handle,3490);
        hoverKeyBound=hover.Hotkey&&Bind(panelSource.Handle,3490,0x348);
        if(hover.Hotkey&&!hoverKeyBound)hoverMessage.Text=T("Strg + Alt + H ist belegt","Ctrl + Alt + H already in use");
    }
    private FlightSample? HoverSample()
    {
        lock(gate)return !demo&&status=="Verbunden"&&clock.Elapsed.TotalSeconds-received<1.5?latest:null;
    }
    private void ToggleHover()
    {
        if(!hover.Enabled||hideAll||HoverSample() is not {Active:true,Landed:false})
        {hoverMessage.Text=T("Widget und Flugdaten prüfen. Nur im Flug verfügbar.","Check widget and telemetry. Flight only.");return;}
        hoverManual=!(hoverManual??(hover.AutoVtol&&HoverSample()?.Data?.Vtol==3));
        hoverMessage.Text=hoverManual==true?"Manuell · AN":"Manuell · AUS";
    }
    private void HoverEditor()
    {
        var area=Section(widgetHost,"Hover Assist   /   VTOL");
        var flags=new WrapPanel();area.Children.Add(flags);
        void Flag(string name,bool value,Action<bool> apply)=>Option(flags,name,value,b=>{apply(b);SaveHover();});
        Flag(T("Aktiv","Enabled"),hover.Enabled,b=>{hover.Enabled=b;hoverManual=null;});
        Flag(T("Automatisch mit VTOL","Automatic with VTOL"),hover.AutoVtol,b=>{hover.AutoVtol=b;hoverManual=null;});
        Flag(T("Zielhöhe ansagen","Call target height"),hover.Speak,b=>hover.Speak=b);
        Flag(T("Höhe","Height"),hover.Height,b=>hover.Height=b);
        Flag(T("Vertikalrate","Vertical speed"),hover.Rate,b=>hover.Rate=b);
        Flag(T("Farben","Colors"),hover.Color,b=>hover.Color=b);
        Flag("Ctrl + Alt + H",hover.Hotkey,b=>{hover.Hotkey=b;BindHover();});
        var row=new WrapPanel();area.Children.Add(row);
        TextBox Input(string label,double v)
        {
            var box=new StackPanel{Margin=new Thickness(4)};
            box.Children.Add(LabelOps(label));
            var field=new TextBox{Text=v.ToString("0.##"),Width=98};
            box.Children.Add(field);row.Children.Add(box);return field;
        }
        var target=Input(T("Ziel (m)","Target (m)"),hover.Target);
        var band=Input("± m",hover.Band);
        var limit=Input(T("Einblenden ≤ m","Show ≤ m"),hover.Limit);
        var rate=Input("± m/s",hover.MaxRate);
        var scale=Input(T("Größe %","Size %"),hover.Scale*100);
        var alpha=Input(T("Deckkraft %","Opacity %"),hover.Alpha*100);
        var tools=new WrapPanel();area.Children.Add(tools);
        Cmd(tools,T("Werte speichern","Save values"),()=>{
            try
            {
                double h=Number(target,.1,50,"Ziel"),b=Number(band,.01,5,"± m"),m=Number(limit,.1,200,"Limit"),
                    v=Number(rate,.01,5,"± m/s"),z=Number(scale,50,300,"%"),a=Number(alpha,20,100,"%");
                if(b>=h||m<h+b)throw new ArgumentException(T("Toleranz kleiner als Ziel wählen und Anzeigebereich vergrößern.","Check target tolerance and display range."));
                hover.Target=h;hover.Band=b;hover.Limit=m;hover.MaxRate=v;hover.Scale=z/100;hover.Alpha=a/100;
                ApplyHoverStyle();hoverMessage.Text=T("Übernommen","Applied");SaveHover();
            }
            catch(Exception ex){hoverMessage.Text=ex.Message;}
        });
        Cmd(tools,T("Manuell an/aus","Toggle manually"),ToggleHover);
        Cmd(tools,T("Zur Automatik","Resume auto"),()=>{hoverManual=null;hoverMessage.Text="Auto";});
        Cmd(tools,T("Vorschau / verschieben","Preview / move"),()=>{
            hoverEdit=!hoverEdit;ApplyHoverStyle();SaveHover();
            hoverMessage.Text=hoverEdit?T("Vorschau aktiv · erneut klicken zum Sperren","Preview · click again to lock"):T("Gesperrt","Locked");
        });
        Cmd(tools,T("Bodenhöhe merken","Set ground reference"),()=>{
            var f=HoverSample();
            if(f==null||!HoverLogic.CanZero(f)){hoverMessage.Text=T("Auf ebener Fläche landen und stillstehen. Gültige Radarhöhe erforderlich.","Land and stop on flat ground with valid radar.");return;}
            hover.Zero[f.ShipClass]=f.Radar;hoverMessage.Text=$"{f.ShipClass} · −{f.Radar:F2} m";SaveHover();
        });
        Cmd(tools,T("Profilwert verwenden","Use profile offset"),()=>{
            if(HoverSample() is not {Active:true} f)return;
            hover.Zero.Remove(f.ShipClass);hoverMessage.Text=f.ShipClass+" · Profil";SaveHover();
        });
        area.Children.Add(LabelOps(T("Gestrichelt = Ziel. Die dicke Linie folgt der Höhe. Bodenreferenz nur für diesen Schiffstyp. Keine Messung an der Rampe.",
            "Dashed = target. Thick line = height. Reference applies to this ship type only. Ramp clearance unknown.")));
        if(hoverMessage.Parent is Panel old)old.Children.Remove(hoverMessage);
        area.Children.Add(hoverMessage);
    }
    private void RenderHover(FlightSample? f,double now,double stamp)
    {
        if(f!=null&&hoverShip!=f.ShipClass){hoverShip=f.ShipClass;hoverManual=null;}
        if(f==null||!f.Active||f.Landed)hoverManual=null;
        bool preview=hoverEdit||editingWidgets;
        var reading=hideAll||preview?null:HoverLogic.Read(f,prefs,hover,hoverManual);
        if(hoverLatch.Step(hoverShip,reading,stamp)&&hover.Speak&&prefs.Enabled)
            Enqueue(new("ops.HoverHeight","Target height reached.","Zielhöhe erreicht.",1),epoch,now,false);
        if(hideAll||(!preview&&reading==null))
        {
            if(hoverPanel.Float?.IsVisible==true)hoverPanel.Float.Hide();
            return;
        }
        var h=reading??new HoverReading(hover.Target+.6,.6,-.2,0,false,false);
        hoverBar.Y1=hoverBar.Y2=53-45*h.Travel;
        var color=!hover.Color?ivory:hoverLatch.Held?Brushes.MediumAquamarine:
            h.Error< -hover.Band?Brushes.Salmon:h.Error>5?ivory:h.Error>1?Brushes.Khaki:Brushes.Orange;
        hoverBar.Stroke=hoverStatus.Foreground=color;
        string vs=double.IsFinite(h.Rate)?$"{h.Rate:+0.00;-0.00;0.00} m/s":"—";
        string height=h.Height<0?"< 0":h.Height.ToString("F2");
        hoverValues.Text=(preview?"DEMO   ":f?.Data?.Vtol==3?"VTOL   ":"MAN   ")+
            (hover.Height?$"{height} m    ":"")+(hover.Rate?vs:"")+
            $"\n{T("Ziel","Target")} {hover.Target:F2} m    ·    Offset {h.Offset:F2} m";
        hoverStatus.Text=hoverLatch.Held?T("ZIELHÖHE STABIL","HEIGHT STABLE"):
            h.Stable?T("ZIELHÖHE HALTEN","HOLD HEIGHT"):
            h.Within?T("IM BAND · RATE PRÜFEN","IN BAND · CHECK RATE"):
            (h.Error>0?T("ZU HOCH","HIGH"):T("ZU TIEF","LOW"))+$"   {Math.Abs(h.Error):F2} m";
        if(hoverPanel.Float==null)FloatPanel(hoverPanel,true);
        else if(!hoverPanel.Float.IsVisible)hoverPanel.Float.Show();
    }
}

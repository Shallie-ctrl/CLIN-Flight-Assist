using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Sc.Game.Telemetry.V1;

namespace Clin.FlightAssist;

public partial class MainWindow
{
    readonly CheckBox meterEnabled=new(){Content="Pips vom MFD lesen · für diese Sitzung",Foreground=ivory,Margin=new Thickness(5)};
    readonly TextBlock meterInfo=LabelOps("Ablesen aus · keine Fensteraufnahme für Pips");
    readonly TextBlock meterProfile=LabelOps("");
    WindowHangarSource? meterWindow;
    WindowHangarSource.Reader? meterReader;
    PipLayout? meterLayout;
    string meterSession="",meterShip="",meterModel="";
    long meterRevision;
    double meterRetry;
    string MeterFile=>DisplayPath("mfd-"+Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(meterShip)))[..24]+".json");

    void MeterSettings(Panel section)
    {
        section.Children.Add(meterEnabled);
        DeckNote(section,"Experimentell · Liest die blauen Balken über den drei Symbolen im aktiven Star-Citizen-Fenster. Nur Werte gehen an die verbundenen Anzeigen. Ablesen funktioniert ohne Tastenfreigabe. Halte die Energieverwaltung sichtbar.");
        section.Children.Add(meterInfo);
        var row=new WrapPanel();
        section.Children.Add(row);
        Cmd(row,"MFD kalibrieren …",CalibrateMeter);
        Cmd(row,"Standardansicht",()=>{
            if(meterShip==""){meterInfo.Text="Zuerst im Pilotensitz verbinden.";return;}
            try{
                if(File.Exists(MeterFile))File.Move(MeterFile,MeterFile+".bak",true);
                ClearMeter();LoadMeter();
            }catch{meterInfo.Text="Kalibrierung konnte nicht zurückgesetzt werden.";}
        });
        section.Children.Add(meterProfile);
        meterEnabled.Checked+=(_,_)=>{meterRetry=0;meterInfo.Text="Ablesen bereit · ins Cockpit wechseln";};
        meterEnabled.Unchecked+=(_,_)=>{ClearMeter();meterInfo.Text="Ablesen aus";};
        PrivateView.Checked+=(_,_)=>{ClearMeter();meterProfile.Visibility=Visibility.Collapsed;};
        PrivateView.Unchecked+=(_,_)=>meterProfile.Visibility=Visibility.Visible;
    }
    void LoadMeter()
    {
        meterLayout=PipLayout.Cockpit;
        try{
            if(File.Exists(MeterFile)){
                if(new FileInfo(MeterFile).Length>4096)throw new InvalidDataException();
                var layout=JsonSerializer.Deserialize<PipLayout>(File.ReadAllText(MeterFile));
                if(layout==null||!layout.Fits((int)Math.Round(layout.Aspect*1440),1440))throw new InvalidDataException();
                meterLayout=layout;
            }
            meterProfile.Text=meterModel+" · "+(meterLayout==PipLayout.Cockpit?"Standardansicht 2,41∶1 · MFD links unten":"Eigene Kalibrierung");
        }catch{meterLayout=null;meterProfile.Text="Kalibrierung unlesbar · neu kalibrieren oder Standardansicht wählen.";}
    }
    void ReleaseMeterWindow()
    {
        meterWindow?.Dispose();meterWindow=null;
    }
    void ClearMeter()
    {
        if(autoCapture!=null)autoCapture.ReadPips=null;
        meterReader=null;meterSession="";
        ReleaseMeterWindow();displayFeed.ClearMeter();
    }
    void MeterDenied()
    {
        if(meterEnabled.IsChecked==true){
            meterEnabled.IsChecked=false;
            meterInfo.Text="Windows hat die Fensteraufnahme abgelehnt. Einstellungen prüfen und Ablesen erneut einschalten.";
        }
    }
    PipObservation? MeterTick(FlightSample? pilot,double now,long revision)
    {
        if(displaysOn&&pilot is {Active:true,Data.Pilot:true}&&PrivateView.IsChecked!=true&&
            !string.IsNullOrWhiteSpace(pilot.ShipClass)&&meterShip!=pilot.ShipClass){
            ClearMeter();meterShip=pilot.ShipClass;meterModel=pilot.Ship;LoadMeter();
        }
        if(!displaysOn||closing||meterEnabled.IsChecked!=true)return null;
        PipObservation Wait(string reason,MeterStatus status=MeterStatus.Seek){
            ClearMeter();meterInfo.Text=reason;
            return new(0,null,status);
        }
        if(demo||PrivateView.IsChecked==true||trackingWindow!=null||tracking.Sharing||exercise!=null||cockpitOverlay.Testing){
            ClearMeter();meterInfo.Text="Ablesen pausiert · Privatmodus, Übung oder Vorschau aktiv";return null;
        }
        if(pilot is not {Active:true,Menu:false,Data.Pilot:true}||meterShip==""||meterShip!=pilot.ShipClass||
            connection.Current?.Actor?.State?.Locomotion!=ActorLocomotionState.Seated||connection.DeckSession() is not {} session)
            return Wait("Telemetrie verbinden und im Pilotensitz das Menü schließen.");
        var game=GetForegroundWindow();
        if(game==IntPtr.Zero||!GameFront()||GetForegroundWindow()!=game||!GetClientRect(game,out var b)||
            GetWindowThreadProcessId(game,out var pid)==0)return Wait("Star Citizen in den Vordergrund holen.",MeterStatus.Foreground);
        if(meterLayout==null||!meterLayout.Fits(b.Right,b.Bottom))return Wait("Bildformat abweichend · MFD mit einem vollständigen Spielbild kalibrieren.",MeterStatus.Calibration);
        if(meterSession!=session||meterRevision!=revision){
            ClearMeter();meterSession=session;meterRevision=revision;
        }
        if(autoCapture!=null)ReleaseMeterWindow();
        var source=autoCapture??meterWindow;
        if(source!=null&&(source.Finished||!source.Matches(game,b.Right,b.Bottom))){
            if(source.Denied){MeterDenied();return null;}
            if(source.Error!=null)meterRetry=now+10;
            return Wait(source.Error??"Warte auf Spielfenster …",MeterStatus.Window);
        }
        if(source==null){
            if(now<meterRetry)return new(0,null,MeterStatus.Window);
            source=meterWindow=new(game,pid,b.Right,b.Bottom,0,pipsOnly:true);
        }
        meterReader??=new(meterLayout);
        source.ReadPips=meterReader;
        var reading=source.Measured;
        if(reading==null||!ReferenceEquals(reading.Owner,meterReader)||!reading.Reading.Current){
            meterInfo.Text="MFD wird gesucht …";return new(0,null);
        }
        var values=reading.Reading.Values;
        meterInfo.Text=values==null?"Energieverwaltung sichtbar halten · bei anderer Sicht kalibrieren.":
            $"Optisch · Waffen {values.Weapons?.ToString()??"—"} · Triebwerke {values.Engines?.ToString()??"—"} · Schilde {values.Shields?.ToString()??"—"}";
        return reading.Reading;
    }

    // Only the user-selected local calibration picture is shown. WGC frames stay on the worker.
    void CalibrateMeter()
    {
        if(meterShip==""||PrivateView.IsChecked==true){meterInfo.Text="Zuerst mit dem Schiff verbinden und Privatmodus beenden.";return;}
        string ship=meterShip,model=meterModel;
        var file=new Microsoft.Win32.OpenFileDialog{Title="Vollständiges Spielbild mit Energieverwaltung öffnen",
            Filter="Spielbild|*.png;*.jpg;*.jpeg;*.bmp"};
        if(file.ShowDialog(this)!=true)return;
        byte[]? pixels=null;
        try{
            using var stream=File.OpenRead(file.FileName);
            if(stream.Length>100_000_000)throw new InvalidDataException();
            var raw=BitmapDecoder.Create(stream,BitmapCreateOptions.IgnoreColorProfile,BitmapCacheOption.None).Frames[0];
            int w=raw.PixelWidth,h=raw.PixelHeight;
            if(w<320||h<200||(long)w*h>36000000)throw new InvalidDataException();
            var frame=new FormatConvertedBitmap(raw,PixelFormats.Bgra32,null,0);
            pixels=new byte[w*h*4];frame.CopyPixels(pixels,4*w,0);
            var detector=new PipVision(pixels,w,0,0,w,h);
            var window=new Window{Owner=this,Title="MFD kalibrieren · "+model,Background=charcoal,Foreground=ivory,
                Width=Math.Min(1100,SystemParameters.WorkArea.Width*.92),Height=Math.Min(760,SystemParameters.WorkArea.Height*.94),
                WindowStartupLocation=WindowStartupLocation.CenterOwner};
            var root=new DockPanel{Margin=new Thickness(14)};window.Content=root;
            var top=new StackPanel();DockPanel.SetDock(top,Dock.Top);root.Children.Add(top);
            DeckNote(top,"Vollständiges Spielbild · Jede Säule muss blau gefüllt sein. Klicke nacheinander mittig auf die drei weißen Symbole unter den Balken. Prüfe danach die Pip-Zahlen. Nur Positionen und Balkenmaß werden je Schiff gespeichert.");
            var note=LabelOps("");top.Children.Add(note);
            var controls=new WrapPanel();top.Children.Add(controls);
            string[] names={"Waffen","Triebwerke","Schilde"};
            var fields=new TextBox[3];
            for(int i=0;i<3;i++){
                controls.Children.Add(LabelOps(names[i]));
                fields[i]=new(){Width=45,Margin=new Thickness(5),MaxLength=2,VerticalContentAlignment=VerticalAlignment.Center};
                controls.Children.Add(fields[i]);
            }
            var image=new Image{Source=frame,Stretch=Stretch.Fill,Cursor=System.Windows.Input.Cursors.Cross};
            var canvas=new Canvas();canvas.Children.Add(image);
            var scroll=new ScrollViewer{Content=canvas,HorizontalScrollBarVisibility=ScrollBarVisibility.Auto,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
            root.Children.Add(scroll);
            var points=new Point[3];int next=0;
            void Render(double zoom){
                canvas.Width=image.Width=(window.Width-60)*zoom;canvas.Height=image.Height=image.Width*h/w;
                while(canvas.Children.Count>1)canvas.Children.RemoveAt(1);
                for(int i=0;i<next;i++){
                    var pin=new System.Windows.Shapes.Ellipse{Width=18,Height=18,Stroke=Brushes.Orange,StrokeThickness=2,IsHitTestVisible=false};
                    Canvas.SetLeft(pin,points[i].X*image.Width-9);Canvas.SetTop(pin,points[i].Y*image.Height-9);canvas.Children.Add(pin);
                }
            }
            void Reset(){next=0;foreach(var field in fields)field.Clear();note.Text="1 / 3 · Waffensymbol anklicken";Render(1);}
            Reset();
            Cmd(controls,"1×",()=>Render(1));Cmd(controls,"3×",()=>Render(3));Cmd(controls,"Neu",Reset);
            PipLayout Layout(){
                MeterAnchor Anchor(int i)=>new(points[i].X,points[i].Y,0);
                return PipLayout.FromIcons(w/(double)h,Anchor(0),Anchor(1),Anchor(2));
            }
            image.MouseLeftButtonDown+=(_,e)=>{
                if(next>=3)return;
                var pos=e.GetPosition(image);points[next++]=new(pos.X/image.Width,pos.Y/image.Height);
                Render(image.Width/(window.Width-60));
                if(next<3){note.Text=$"{next+1} / 3 · {names[next]} anklicken";return;}
                var found=detector.Scan(Layout());
                fields[0].Text=found?.Weapons?.ToString()??"";
                fields[1].Text=found?.Engines?.ToString()??"";
                fields[2].Text=found?.Shields?.ToString()??"";
                note.Text="Zahlen mit dem MFD vergleichen und ggf. berichtigen. Doppelte Höhe zählt hier doppelt.";
            };
            Cmd(controls,"Für Schiff speichern",()=>{
                if(ship!=meterShip||PrivateView.IsChecked==true){note.Text="Schiff oder Sitzung geändert. Fenster schließen.";return;}
                if(next!=3||!int.TryParse(fields[0].Text,out int a)||!int.TryParse(fields[1].Text,out int b)||!int.TryParse(fields[2].Text,out int c)){
                    note.Text="Alle Symbole markieren und drei Referenzwerte von 1 bis 20 eingeben.";return;
                }
                var reference=new PipValues(a,b,c);
                detector.Measure(Layout(),reference,out var layout);
                if(layout==null||detector.Scan(layout)!=reference){
                    note.Text="Messung nicht reproduzierbar. Mit „Neu“ Markierungen, Füllung und Referenzwerte prüfen.";return;
                }
                try{Atomic(MeterFile,JsonSerializer.Serialize(layout));ClearMeter();LoadMeter();window.DialogResult=true;}
                catch{note.Text="Kalibrierung konnte nicht gespeichert werden.";}
            });
            window.ShowDialog();
        }catch{meterInfo.Text="Das Spielbild konnte nicht geöffnet werden. Bitte ein vollständiges PNG, JPG oder BMP wählen.";}
        finally{if(pixels!=null)Array.Clear(pixels);}
    }
}

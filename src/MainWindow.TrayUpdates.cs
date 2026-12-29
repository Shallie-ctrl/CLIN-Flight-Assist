using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Clin.FlightAssist;

public partial class MainWindow
{
    private TrayUpdates notices=new();
    private string NoticeFile=>Path.Combine(dataDir,"tray-updates.json");
    private readonly DispatcherTimer noticeTimer=new(){Interval=TimeSpan.FromSeconds(5)};
    private DateTimeOffset nextPoll;
    private Window? popup;
    private TextBlock? downloadLine;
    private bool offerVisible,progressDismissed;
    private bool existingProfile;
    private bool SaveNotices()
    {
        try
        {
            Directory.CreateDirectory(dataDir);
            File.WriteAllText(NoticeFile+".tmp",JsonSerializer.Serialize(notices));
            File.Move(NoticeFile+".tmp",NoticeFile,true);
            return true;
        }
        catch(Exception ex){Log("Tray update settings: "+ex.Message);return false;}
    }
    private void InitNotices(Panel host)
    {
        bool legacy=File.Exists(UpdateFlag)||!existingProfile;
        notices=new(){Startup=legacy};
        if(File.Exists(NoticeFile))
        {
            try{notices=JsonSerializer.Deserialize<TrayUpdates>(File.ReadAllText(NoticeFile))??notices;}
            catch(Exception ex){Log("Tray update settings: "+ex.Message);}
        }
        notices.Normalize();
        if(notices.Reminder!=null&&(!Version.TryParse(notices.Seen,out var seen)||seen<=RunningVersion))
        {notices.Reminder=null;SaveNotices();}
        AutoCheck.IsChecked=notices.Startup;
        var options=new StackPanel{Margin=new Thickness(10,4,0,10)};
        var section=new Expander{Header=T("Update-Benachrichtigungen","Update notifications"),Content=options,Foreground=ivory};
        host.Children.Insert(host.Children.IndexOf(UpdateCheckButton),section);
        var warning=new TextBlock{Foreground=ivory};
        void Changed()
        {
            warning.Text=SaveNotices()?"":T("Speichern fehlgeschlagen","Save failed");
            nextPoll=DateTimeOffset.UtcNow.AddMinutes(notices.Minutes);
            HideNotice();
        }
        void Toggle(string label,bool value,Action<bool> apply)
        {
            var box=new CheckBox{Content=label,Foreground=ivory,IsChecked=value,Margin=new Thickness(0,4,0,3)};
            box.Click+=(_,_)=>{apply(box.IsChecked==true);Changed();};
            options.Children.Add(box);
        }
        void Number(string label,int value,int min,int max,Action<int> apply)
        {
            var row=new StackPanel{Orientation=Orientation.Horizontal};
            var input=new TextBox{Text=value.ToString(),Width=65,MaxLength=4};
            input.LostFocus+=(_,_)=>{
                if(int.TryParse(input.Text,out int n))n=Math.Clamp(n,min,max);else n=value;
                input.Text=n.ToString();
                if(n!=value){value=n;apply(n);Changed();}
            };
            row.Children.Add(input);
            row.Children.Add(new TextBlock{Text=$"  {label} ({min}–{max})",Foreground=ivory,VerticalAlignment=VerticalAlignment.Center});
            options.Children.Add(row);
        }
        Toggle(T("Regelmäßig nach Updates suchen","Check periodically"),notices.Periodic,v=>notices.Periodic=v);
        Number(T("Prüfintervall in Minuten","Interval in minutes"),notices.Minutes,5,1440,v=>notices.Minutes=v);
        Toggle(T("Tray-Benachrichtigungen","Tray notifications"),notices.Enabled,v=>notices.Enabled=v);
        Toggle(T("Während des Spielens anzeigen","Show while playing"),notices.InGame,v=>notices.InGame=v);
        Toggle(T("Benachrichtigungston","Notification sound"),notices.Sound,v=>notices.Sound=v);
        Toggle(T("Downloadfortschritt anzeigen","Show download progress"),notices.Progress,v=>notices.Progress=v);
        Toggle(T("Erfolgreiches Update melden","Notify on success"),notices.Success,v=>notices.Success=v);
        Number(T("Anzeigedauer in Sekunden","Duration in seconds"),notices.Seconds,5,120,v=>notices.Seconds=v);
        Number(T("Später erinnern nach Stunden","Remind after hours"),notices.Hours,1,168,v=>notices.Hours=v);
        Cmd(options,T("Vorschau ohne Installation","Preview without installing"),()=>
            ShowNotice(T("Vorschau · Update verfügbar","Preview · Update available"),
                T("Beispiel für eine neue Version. Diese Vorschau startet keinen Download.","Example only. No download will start."),preview:true));
        options.Children.Add(warning);
        nextPoll=DateTimeOffset.UtcNow.AddMinutes(notices.Minutes);
        noticeTimer.Tick+=(_,_)=>{
            if(closing)return;
            var now=DateTimeOffset.UtcNow;
            if(popup!=null&&!notices.InGame&&GameFront())HideNotice();
            if(fetch!=null||!UpdateCheckButton.IsEnabled||!UpdateOffer.Official(UpdateUrl.Text))return;
            if(popup!=null)return;
            bool remind=notices.Enabled&&notices.Reminder<=now&&(notices.InGame||!GameFront());
            if((notices.Periodic&&now>=nextPoll)||(remind&&now>=retryReminder))
            {
                nextPoll=now.AddMinutes(notices.Minutes);
                retryReminder=now.AddMinutes(5);
                CheckVersion(UpdateCheckButton,new RoutedEventArgs());
            }
            else if(offer!=null&&!remind)NotifyOffer(offer);
        };
        noticeTimer.Start();
    }
    private DateTimeOffset retryReminder;
    private void NotifyOffer(UpdateOffer item)
    {
        if(popup!=null||closing||!UpdateOffer.Official(UpdateUrl.Text)||
           !notices.Due(item,DateTimeOffset.UtcNow,!notices.InGame&&GameFront()))return;
        if(ShowNotice(T("Update verfügbar","Update available"),
            $"{RunningVersion}  →  {item.Version}    ·    {item.Bytes/1048576d:N1} MiB\n"+
            T("Unsigniertes Setup · Flight Assist startet neu.","Unsigned setup · Flight Assist will restart.")+"\n"+item.Notes.Trim(),item))
        {
            notices.Mark(item.Version,DateTimeOffset.UtcNow,false);
            SaveNotices();
        }
    }
    private void HideNotice()
    {
        var old=popup;
        popup=null;downloadLine=null;offerVisible=false;
        old?.Close();
    }
    private void DownloadNotice(string text)
    {
        if(progressDismissed||!notices.Progress||closing)return;
        if(downloadLine!=null){downloadLine.Text=text;return;}
        ShowNotice(T("Aktualisierung","Updating"),text,progress:true);
    }

    [DllImport("user32.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
    private static extern IntPtr FindWindowW(string cls,string? caption);
    private bool ShowNotice(string title,string text,UpdateOffer? item=null,bool preview=false,bool progress=false)
    {
        if(closing||(!preview&&(!notices.Enabled||(!notices.InGame&&GameFront()))))return false;
        try
        {
            HideNotice();
            var card=new StackPanel();
            var win=new Window{WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,
                ShowActivated=false,ShowInTaskbar=false,Topmost=true,Focusable=false,
                Width=370,SizeToContent=SizeToContent.Height,Opacity=0,Background=Brushes.Transparent,
                AllowsTransparency=true,Content=new Border{Child=card,CornerRadius=new CornerRadius(10),
                Background=new SolidColorBrush(Color.FromRgb(16,24,32)),BorderBrush=bronze,
                BorderThickness=new Thickness(1),Padding=new Thickness(17)}};
            popup=win;offerVisible=item!=null;
            var header=new DockPanel();
            card.Children.Add(header);
            Button ActionButton(string caption,Action action)
            {
                var b=new Button{Content=caption,Padding=new Thickness(10,5,10,5),Focusable=false,
                    Background=bronze,Foreground=Brushes.Black,BorderThickness=new Thickness(0)};
                b.Click+=(_,_)=>{if(popup==win){HideNotice();action();}};
                return b;
            }
            var close=ActionButton("×",()=>{if(progress)progressDismissed=true;});
            DockPanel.SetDock(close,Dock.Right);header.Children.Add(close);
            header.Children.Add(new Image{Width=24,Height=24,Margin=new Thickness(0,0,10,0),
                Source=new System.Windows.Media.Imaging.BitmapImage(new Uri("pack://application:,,,/FlightAssist-Tray.ico"))});
            header.Children.Add(new TextBlock{Text="FLIGHT ASSIST",FontSize=12,Foreground=Brushes.Wheat,VerticalAlignment=VerticalAlignment.Center});
            card.Children.Add(new TextBlock{Text=title,FontSize=19,FontWeight=FontWeights.SemiBold,Foreground=ivory,Margin=new Thickness(0,10,0,4)});
            var line=new TextBlock{Text=text,Foreground=ivory,TextWrapping=TextWrapping.Wrap,TextTrimming=TextTrimming.CharacterEllipsis,
                FontSize=13,LineHeight=18,MaxHeight=90};
            card.Children.Add(line);
            if(progress)downloadLine=line;
            if(item!=null||preview)
            {
                var buttons=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(0,12,0,0)};
                card.Children.Add(buttons);
                var go=ActionButton(T("Jetzt aktualisieren","Update now"),()=>{
                    if(item!=null&&offer==item&&DownloadUpdate.IsEnabled)FetchSetup(DownloadUpdate,new RoutedEventArgs());
                });
                go.IsEnabled=!preview;
                buttons.Children.Add(go);
                var later=ActionButton(T("Später","Later"),()=>{
                    if(item==null)return;
                    notices.Mark(item.Version,DateTimeOffset.UtcNow,true);SaveNotices();
                });
                later.Margin=new Thickness(10,0,0,0);
                buttons.Children.Add(later);
            }
            win.SourceInitialized+=(_,_)=>{
                var h=new WindowInteropHelper(win).Handle;
                PanelSet(h,-20,PanelGet(h,-20)|0x08000000|0x80);
            };
            win.Loaded+=(_,_)=>{
                var work=System.Windows.Forms.Screen.FromHandle(FindWindowW("Shell_TrayWnd",null)).WorkingArea;
                var dpi=VisualTreeHelper.GetDpi(win);
                SetWindowPos(new WindowInteropHelper(win).Handle,new IntPtr(-1),
                    work.Right-(int)Math.Ceiling(win.ActualWidth*dpi.DpiScaleX)-14,
                    work.Bottom-(int)Math.Ceiling(win.ActualHeight*dpi.DpiScaleY)-14,0,0,0x11);
                win.BeginAnimation(OpacityProperty,new DoubleAnimation(0,1,TimeSpan.FromMilliseconds(180)));
            };
            var lifetime=new DispatcherTimer{Interval=TimeSpan.FromSeconds(notices.Seconds)};
            lifetime.Tick+=(_,_)=>{
                if(win.IsMouseOver)return;
                lifetime.Stop();
                var fade=new DoubleAnimation(1,0,TimeSpan.FromMilliseconds(200));
                fade.Completed+=(_,_)=>{if(popup==win)HideNotice();};
                win.BeginAnimation(OpacityProperty,fade);
            };
            win.Closed+=(_,_)=>lifetime.Stop();
            win.Show();
            if(!progress)lifetime.Start();
            if(notices.Sound&&!progress)System.Media.SystemSounds.Asterisk.Play();
            return true;
        }
        catch(Exception ex){HideNotice();Log("Tray: "+ex.Message);return false;}
    }
}

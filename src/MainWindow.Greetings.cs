using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Clin.FlightAssist;

public partial class MainWindow
{
    private readonly BoardingMonitor boarding=new();
    private GreetingOptions greetings=new();
    private const int BoardingKey=0x678,BoardingId=3491; // Ctrl+Shift+F9
    private bool boardingBound;
    private readonly TextBlock boardingInfo=LabelOps("");

    private void BindBoarding()
    {
        if(panelSource==null)return;
        if(boardingBound)UnregisterHotKey(panelSource.Handle,BoardingId);
        boardingBound=false;
        if(!greetings.Manual||!(greetings.First||greetings.Return))return;
        boardingBound=!custom.Keys.Contains(BoardingKey)&&!(hover.Hotkey&&hover.Key==BoardingKey)&&
            !hud.Values.Any(x=>x.Config.ShortcutKey==BoardingKey)&&Bind(panelSource.Handle,BoardingId,BoardingKey);
        if(!boardingBound)boardingInfo.Text=T("Strg + Umschalt + F9 ist belegt. Automatik bleibt verfügbar.",
            "Ctrl + Shift + F9 is busy. Automatic greetings remain available.");
    }

    private async Task PrepareGreetings(PiperCache cache)
    {
        if(!prefs.UseHfc||cache.Problem!=""||cache.German!=prefs.German||closing)return;
        var keys=new[]{Greeting.First,Greeting.Return}.Where(greetings.Enabled).ToArray();
        // Pre-render only static lines. Personal names stay out of the disk cache.
        try
        {
            await cache.Prepare(keys.Select(k=>{
                var a=Greeting.Call(k);
                return Greeting.Sound(k,cache.German?a.German:a.English,cache.German);
            }),audioLife.Token);
        }
        catch(Exception ex){if(!closing)Log("Piper · "+ex.GetType().Name);}
    }
    private Announcement BoardingCall(string key,string model)
    {
        bool allowed=PrivateView.IsChecked!=true;
        return Greeting.Call(key,allowed?greetings.Callsign:"",
            allowed&&greetings.IncludeModel?model:"",prefs.UseHfc&&GermanSpeech.Tool==null);
    }

    // Receive holds gate. Dispatch only a confirmed edge, never every frame.
    private void ObserveBoarding(double at)
    {
        var key=boarding.Observe(connection.Current,at,greetings.Minutes);
        if(key==null||!greetings.Enabled(key)||!prefs.Enabled)return;
        long generation=epoch;string model=boarding.CurrentModel;
        Dispatcher.BeginInvoke(new Action(()=>QueueBoarding(key,generation,at,model)));
    }
    private void QueueBoarding(string key,long generation,double at,string model="")
    {
        if(closing||demo||!prefs.Enabled||generation!=epoch||clock.Elapsed.TotalSeconds-at>=1.5)return;
        var call=BoardingCall(key,model);
        if(FreshCall(call,false))Enqueue(call,generation,at,false);
    }
    private bool BoardingValid(string key)
    {
        lock(gate)return !demo&&prefs.Enabled&&status=="Verbunden"&&clock.Elapsed.TotalSeconds-received<1.5&&
            greetings.Enabled(key)&&boarding.CurrentKey==key;
    }
    private void ManualBoarding()
    {
        if(!boardingBound||demo||!prefs.Enabled||closing)return;
        lock(gate)
        {
            double at=clock.Elapsed.TotalSeconds;
            if(status!="Verbunden"||at-received>=1.5||!boarding.Walking)return;
            if(boarding.Manual(at,greetings.Minutes,greetings.First,greetings.Return) is string key)QueueBoarding(key,epoch,at);
        }
    }

    private void InitGreetings(StackPanel host)
    {
        var body=new StackPanel{Margin=new Thickness(10,3,4,8)};
        host.Children.Add(new Expander{Header=T("Begrüßung und Rückkehr · Pilotensitz","Welcome and return · pilot seat"),
            Content=body,Foreground=ivory,Margin=new Thickness(10,4,6,6)});
        string file=Path.Combine(dataDir,"greetings-v1.json");
        boardingInfo.TextWrapping=TextWrapping.Wrap;
        try{if(File.Exists(file))greetings=GreetingOptions.Parse(File.ReadAllText(file));}
        catch(Exception ex){body.Children.Add(LabelOps(ex.Message));body.IsEnabled=false;return;}
        void Note(string line){var t=LabelOps(line);t.TextWrapping=TextWrapping.Wrap;body.Children.Add(t);}
        CheckBox Option(string title,bool on)
        {
            var c=new CheckBox{Content=title,IsChecked=on,Margin=new Thickness(4)};
            body.Children.Add(c);return c;
        }
        Note(T("Automatisch nach dem Wechsel zu Fuß oder aus EVA auf den Pilotensitz. Die Rampe liefert kein eindeutiges Signal.",
            "Automatic when moving from on foot or EVA to the pilot seat. Crossing a ramp cannot be detected reliably."));
        var first=Option(T("Erste Begrüßung pro Schiffsklasse und Spielsitzung","First welcome per ship class and game session"),greetings.First);
        var includeModel=Option(T("Schiffsmodell in der Begrüßung nennen","Include ship model in the welcome"),greetings.IncludeModel);
        var back=Option(T("Kurze Rückkehransage im selben Schiffsmodell","Short welcome back in the same ship model"),greetings.Return);
        var row=new WrapPanel();body.Children.Add(row);
        row.Children.Add(LabelOps(T("Mindestens außerhalb des Sitzes","Minimum time away from the seat")));
        int[] values={1,3,5,10};
        var wait=Choices(row,values.Select(n=>n+" min").ToArray(),Array.IndexOf(values,greetings.Minutes),_=>{});
        var room=Option(T("Leichter Hall für beide Ansagen","Light reverb on both greetings"),greetings.Room);
        var manual=Option(T("Einstieg zu Fuß selbst melden · Strg + Umschalt + F9","Manually mark boarding while on foot · Ctrl + Shift + F9"),greetings.Manual);
        Note(T("Die optionale Taste ist global. Sie ersetzt die nächste Sitzansage. Zu Fuß ist die Schiffsklasse unbekannt.",
            "The optional global shortcut replaces the next seat greeting. Ship class is unknown on foot."));
        var nameRow=new WrapPanel();body.Children.Add(nameRow);
        nameRow.Children.Add(LabelOps(T("Rufname nach „Commander“","Callsign after “Commander”")));
        var name=new TextBox{Text=greetings.Callsign,Width=165,MaxLength=32,Margin=new Thickness(4)};
        nameRow.Children.Add(name);
        Note(T("Ohne aktiven Pilotensitz verwendet die Hörprobe die Asgard. Piper kennt die Katalogmodelle und den Rufnamen Entrophie. Für weitere Namen ist eSpeak NG erforderlich.",
            "The preview uses Asgard when no pilot seat is active. Piper supports catalog models and the callsign Entrophie. Other names require eSpeak NG."));
        bool saving=false;
        void Save()
        {
            if(saving)return;
            saving=true;
            try
            {
                var next=GreetingOptions.Parse(JsonSerializer.Serialize(new GreetingOptions(first.IsChecked==true,
                    back.IsChecked==true,room.IsChecked==true,values[wait.SelectedIndex],manual.IsChecked==true,name.Text.Trim(),includeModel.IsChecked==true)));
                Atomic(file,JsonSerializer.Serialize(next));
                lock(gate)greetings=next;
                name.Text=next.Callsign;
                backlog.RemoveAll(b=>Greeting.Is(b.Call.Key));
                if(Greeting.Is(speakingKey))StopSpeech();
                boardingInfo.Text=T("Gespeichert.","Saved.");BindBoarding();
                if(next.First||next.Return)_=PrepareGreetings(piper);
            }
            catch(Exception ex)
            {
                first.IsChecked=greetings.First;back.IsChecked=greetings.Return;room.IsChecked=greetings.Room;
                includeModel.IsChecked=greetings.IncludeModel;manual.IsChecked=greetings.Manual;
                if(wait.SelectedIndex!=Array.IndexOf(values,greetings.Minutes))wait.SelectedIndex=Array.IndexOf(values,greetings.Minutes);
                boardingInfo.Text=ex.Message;
            }
            finally{saving=false;}
        }
        foreach(var c in new[]{first,includeModel,back,room,manual})c.Click+=(_,_)=>Save();
        wait.SelectionChanged+=(_,_)=>Save();
        name.LostKeyboardFocus+=(_,_)=>{if(name.Text!=greetings.Callsign)Save();};
        Cmd(nameRow,T("Speichern","Save"),Save);
        var tests=new WrapPanel();body.Children.Add(tests);
        void Listen(string key)
        {
            if(busy||!prefs.Enabled){boardingInfo.Text=T("Audio läuft oder ist stumm.","Audio is busy or muted.");return;}
            string model;
            lock(gate)model=status=="Verbunden"&&clock.Elapsed.TotalSeconds-received<1.5?boarding.CurrentModel:"";
            var call=BoardingCall(key,model==""?"Asgard":model);
            boardingInfo.Text=prefs.German?call.German:call.English;Speak(call,true);
        }
        Cmd(tests,T("Begrüßung vorhören","Preview welcome"),()=>Listen(Greeting.First));
        Cmd(tests,T("Rückkehr vorhören","Preview return"),()=>Listen(Greeting.Return));
        body.Children.Add(boardingInfo);
    }
}

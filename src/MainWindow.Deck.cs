using ControlDeck=Clin.FlightAssist.Deck;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.IO;
using System.Text.Json;
namespace Clin.FlightAssist;

public partial class MainWindow
{
    readonly Deck deck=new();
    readonly PipPad pipPad=new();
    PipPad.Reply PipTap(DisplayServer source,string id,PipPad.Request tap,System.Threading.CancellationToken ct){
        bool CurrentDevice()=>!ct.IsCancellationRequested&&displayServer==source&&displayAccess?.Online(id)==true&&
            displayAccess.Devices.Any(d=>d.Id==id)&&!designWindows.ContainsKey(id)&&source.Designer.Read(id)==null;
        if(!displaysOn||closing||demo||PrivateView.IsChecked==true||!CurrentDevice())
            return pipPad.Pause(id,"Live-Verbindung prüfen · Privatmodus, Übung und Designer schließen");
        if(!pipPad.Permitted(id))return pipPad.Pause(id,"Am PC unter Displays beim Gerät „Pips im Spiel“ aktivieren.");
        var game=GetForegroundWindow();
        if(game==IntPtr.Zero||!GameFront()||GetForegroundWindow()!=game)
            return pipPad.Pause(id,"Star Citizen in den Vordergrund holen");
        bool Seated()=>connection.Current?.Actor?.State?.Locomotion==Sc.Game.Telemetry.V1.ActorLocomotionState.Seated;
        var pilot=Seated()?connection.DeckSession():null;
        var result=pipPad.Handle(id,tap,pilot==null?null:pilot+"|"+game,Environment.TickCount64,
            button=>PipKeyboard.Tap(button,()=>CurrentDevice()&&pilot!=null&&Seated()&&connection.DeckSession()==pilot&&
                GameFront()&&GetForegroundWindow()==game&&!ct.IsCancellationRequested));
        if(tap.Slot!="")deckResult.Text="Pip-Pad · "+result.Message;
        return result;
    }
    readonly HashSet<string> allowedDecks=new();
    readonly Dictionary<string,string> pipKeys=new(),joySlots=new();
    readonly TextBlock deckStatus=LabelOps(""),deckResult=LabelOps("");
    readonly StackPanel deckMappings=new();
    readonly InputButtons deckButtons=new();
    readonly DispatcherTimer joyTimer=new(){Interval=TimeSpan.FromMilliseconds(30)};
    readonly CheckBox joyEnabled=new(){Content="Joystick / Buttonbox für diese Sitzung aktivieren",Foreground=ivory};
    OpsConfig joyConfig=new();
    long shownCatalog=-1;
    bool deckBusy;
    string DeckFile=>DisplayPath("control-deck.json");
    static void DeckNote(Panel parent,string line){var t=LabelOps(line);t.TextWrapping=TextWrapping.Wrap;parent.Children.Add(t);}
    void DeckSettings(Panel host){
        var section=Section(host,"Control Deck · SDK und Pip-Pad");
        MeterSettings(section);
        DeckNote(section,"Tablet und Handy · Weiter unten beim gekoppelten Gerät „Pips im Spiel“ aktivieren. Auf einem gemerkten Gerät optional „Pips dauerhaft erlauben“ wählen. Dann Flight Deck → Energie öffnen. Systeme auswählen speichert die Ansicht für das Schiff. Jeder Tipp sendet genau ein Windows-Tastenkürzel an das aktive Spiel. Keine Zusatzsoftware. Vorher Belegung prüfen und Chat schließen.");
        DeckNote(section,"Waffen F5 · Triebwerke F6 · Schilde F7 · Zum Verringern jeweils Alt links dazu. Für das Pip-Pad genügt die verbundene Spieltelemetrie. Am Schiffsdisplay prüfen, ob der Wert übernommen wurde.");
        DeckNote(section,"Für SDK-Schalter im Spiel Game Telemetry Actions einschalten. Gerät oder Monitor einzeln freigeben. Optional „Control Deck merken“ für eigene Tablets und Handys aktivieren. Auf der Anzeige Flight Deck oder Control Deck wählen. Standort und CrimeStat bei Bedarf getrennt erlauben. Kritische Schalter zweimal bestätigen. Privatmodus, Simulation und Spielmenü sperren Befehle.");
        section.Children.Add(deckStatus);
        section.Children.Add(deckResult);
        DeckNote(section,"Bei Failed im Spiel Game Telemetry Actions prüfen. Menü schließen, im Pilotensitz Licht testen. Der angezeigte Fensterfokus ist eine Beobachtung und kein Fehlergrund.");
        var tools=new WrapPanel();section.Children.Add(tools);
        Cmd(tools,"SDK neu prüfen",()=>connection.Probe());
        Cmd(tools,"SDK-Liste kopieren",()=>{
            try{
                var info=connection.Actions;
                if(info.Names.Length==0){deckResult.Text="Noch keine Aktionen gemeldet";return;}
                Clipboard.SetText(string.Join(Environment.NewLine,info.Names));
                deckResult.Text="Aktionsnamen kopiert · keine Zugangsdaten";
            }catch{deckResult.Text="Zwischenablage belegt";}
        });
        Cmd(tools,"Alle sperren",ResetDeck);
        var details=new Expander{Header="Diagnose · Energie-Pips und Eingabegeräte",Content=deckMappings,Foreground=ivory};
        section.Children.Add(details);
        try{
            if(File.Exists(DeckFile)){
                var values=JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(DeckFile))!;
                foreach(var (k,v) in values){
                    if(string.IsNullOrEmpty(v))continue;
                    if(k.StartsWith("pip")&&ControlDeck.Increment(v,k.EndsWith('+')))pipKeys[k]=v;
                    if(System.Text.RegularExpressions.Regex.IsMatch(k,@"^J([1-9]|1[0-6]):B([1-9]|[12][0-9]|3[0-2])$")&&JoyChoices().Contains(v))joySlots[k]=v;
                }
            }
        }catch{pipKeys.Clear();joySlots.Clear();deckResult.Text="Zuordnungen nicht lesbar.";}
        joyEnabled.Click+=(_,_)=>UpdateJoy();
        joyTimer.Tick+=(_,_)=>{
            if(!displaysOn||closing||demo||PrivateView.IsChecked==true||connection.DeckSession()==null){deckButtons.Reset();return;}
            if(deckButtons.Poll(joyConfig,clock.Elapsed.TotalMilliseconds) is string key&&joySlots.TryGetValue(key,out var slot))
                _=DeckCall("@joy",new(slot),true);
        };
        Closed+=(_,_)=>joyTimer.Stop();
        DeckInfo();
    }
    void ClearLiveControls(){
        deckResult.Text="";displayFeed.RevokePlans();
        meterEnabled.IsChecked=false;pipPad.Reset();deck.Clear();allowedDecks.Clear();joyEnabled.IsChecked=false;UpdateJoy();
        Screens(true);Devices(true);
    }
    void ResetDeck(){
        ClearLiveControls();
        try{displayAccess?.ForgetControls();blockSavedControls=false;}
        catch(Exception ex){ControlSaveError(ex);return;}
        Devices(true);deckResult.Text="Alle aktiven und gespeicherten Steuerfreigaben entfernt";
    }
    static IEnumerable<string> JoyChoices()=>ControlDeck.Known.Keys.Where(k=>!ControlDeck.Critical(k))
        .Concat(ControlDeck.Pools.SelectMany(pool=>new[]{"pip"+pool+"+","pip"+pool+"-"}));
    void UpdateJoy(){
        joyTimer.Stop();deckButtons.Reset();
        joyConfig=new(){Tastatur=false,Joystick=true,Abläufe=new(),Bestätigen="",Abbrechen=""};
        foreach(var k in joySlots.Keys)joyConfig.Abläufe.Add(new(){Aktiv=true,Taste=k});
        if(joyEnabled.IsChecked==true&&joySlots.Count>0)joyTimer.Start();
    }
    void DeckInfo(){
        var info=connection.Actions;
        if(shownCatalog==info.Serial)return;
        shownCatalog=info.Serial;deck.Clear();
        deckStatus.Text=info.State+" · "+ControlDeck.Known.Values.Count(info.Names.Contains)+" von "+ControlDeck.Known.Count+" Deck-Schaltern verfügbar";
        deckStatus.Text+=" · "+info.Names.Count(n=>ControlDeck.Increment(n,true)||ControlDeck.Increment(n,false))+" SDK-Energieschritte · Pip-Pad separat";
        deckStatus.TextWrapping=TextWrapping.Wrap;
        deckMappings.Children.Clear();
        var report=new TextBox{IsReadOnly=true,Height=125,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Text=string.Join(Environment.NewLine,info.Names)};
        deckMappings.Children.Add(report);
        DeckNote(deckMappings,"Optionaler SDK-Weg · Nur vom Spiel gemeldete Einzelschritte zuordnen. Belegung vorher prüfen. Die Planung am Gerät bleibt getrennt.");
        var boxes=new Dictionary<string,ComboBox>();
        foreach(var pool in ControlDeck.Pools){
            var row=new WrapPanel();deckMappings.Children.Add(row);
            row.Children.Add(LabelOps(pool));
            foreach(string sign in new[]{"-","+"}){
                string id="pip"+pool+sign;
                var list=info.Names.Where(n=>ControlDeck.Increment(n,sign=="+")).Prepend("—").ToArray();
                var box=boxes[id]=new(){ItemsSource=list,SelectedIndex=Math.Max(0,Array.IndexOf(list,pipKeys.GetValueOrDefault(id))),MinWidth=115,IsEnabled=list.Length>1,Margin=new Thickness(4)};
                row.Children.Add(LabelOps(sign));row.Children.Add(box);
            }
        }
        DeckNote(deckMappings,"Joystick · Je Zeile ein freier Knopf, z. B. J1:B8=gear+ . Doppelte Belegung im Spiel vermeiden. Pip-Kürzel benötigen eine SDK-Zuordnung. Erlaubte Kürzel · "+string.Join(", ",JoyChoices()));
        var editor=new TextBox{Text=string.Join(Environment.NewLine,joySlots.Select(p=>p.Key+"="+p.Value)),AcceptsReturn=true,MinHeight=58,MaxHeight=145,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
        deckMappings.Children.Add(editor);
        Cmd(deckMappings,"Zuordnungen speichern",()=>{
            try{
                var next=new Dictionary<string,string>();
                foreach(var line in editor.Text.Split('\n',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries)){
                    var pair=line.Split('=',StringSplitOptions.TrimEntries);
                    if(pair.Length!=2||!System.Text.RegularExpressions.Regex.IsMatch(pair[0],@"^J([1-9]|1[0-6]):B([1-9]|[12][0-9]|3[0-2])$")||!JoyChoices().Contains(pair[1])||!next.TryAdd(pair[0],pair[1]))throw new IOException("Belegung prüfen · "+line);
                }
                var saved=new Dictionary<string,string>(pipKeys);
                foreach(var (slot,box) in boxes)if(box.IsEnabled){
                    saved.Remove(slot);if(box.SelectedIndex>0)saved[slot]=(string)box.SelectedItem;
                }
                Atomic(DeckFile,JsonSerializer.Serialize(saved.Concat(next).ToDictionary(x=>x.Key,x=>x.Value)));
                joySlots.Clear();foreach(var p in next)joySlots.Add(p.Key,p.Value);
                pipKeys.Clear();foreach(var p in saved)pipKeys.Add(p.Key,p.Value);
                deck.Clear();UpdateJoy();deckResult.Text="Zuordnungen gespeichert";
            }catch(Exception ex){deckResult.Text=ex.Message;}
        });
        deckMappings.Children.Add(joyEnabled);
    }
    void Permit(Panel row,string id){
        Option(row,"Steuerung",allowedDecks.Contains(id),v=>{
            if(v)allowedDecks.Add(id);else{allowedDecks.Remove(id);deck.Revoke(id);}
        });
    }
    static ControlDeck.View Locked(string text)=>new("",Array.Empty<string>(),text);
    async Task<ControlDeck.View> DeckCall(string id,ControlDeck.Request req,bool joystick=false){
        if(!displaysOn||closing||demo||PrivateView.IsChecked==true||
           (joystick?joyEnabled.IsChecked!=true||!GameFront():!allowedDecks.Contains(id))||
           designWindows.ContainsKey(id)||displayServer?.Designer.Read(id)!=null){
            deck.Revoke(id);return Locked("Steuerung am PC gesperrt");
        }
        var session=connection.DeckSession();
        if(session==null){deck.Revoke(id);return Locked("Live-Pilot erforderlich");}
        deck.Configure(session,connection.Actions.Names,pipKeys);
        long now=Environment.TickCount64;
        if(joystick){
            if(ControlDeck.Critical(req.Slot))return Locked("Gesperrt");
            req=req with{Ticket=deck.Accept(id,new(),now,out _).Ticket};
        }
        var view=deck.Accept(id,req,now,out var action);
        if(action==null)return view;
        if(deckBusy)return view with{Message="Bitte kurz warten"};
        deckBusy=true;
        try{
            bool front=GameFront();
            var result=await connection.Press(action,session);
            if(!closing&&PrivateView.IsChecked!=true&&displaysOn)
                deckResult.Text=$"{DateTime.Now:HH:mm:ss} · {action} · "+(front?"Spiel im Vordergrund":"Spiel nicht im Vordergrund erkannt")+
                    Environment.NewLine+(result.Detail.Length==0?result.Summary:result.Detail);
            return view with{Message=result.Summary};
        }finally{deckBusy=false;}
    }
}

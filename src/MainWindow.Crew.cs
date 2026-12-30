using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using System.Net;
using Clin.FlightAssist.Link;

namespace Clin.FlightAssist;

public partial class MainWindow
{
    readonly CrewSource crewSource=new();
    readonly DispatcherTimer crewTimer=new(){Interval=TimeSpan.FromMilliseconds(420)};
    volatile bool crewSampling;
    bool crewChannels;
    CrewHost? crewHost;
    CrewLease? crewLease;
    CrewClient? crewClient;
    Board? lastCrew;
    Window? crewOverlay;
    readonly TextBlock crewHud=LabelOps("");
    readonly Dictionary<string,double> crewSpoken=new();
    string CrewFolder=>Path.Combine(dataDir,"CrewLink","peers");
    void LeaveCrew()
    {
        crewClient?.Dispose();crewClient=null;crewChannels=crewSampling=false;
        displayFeed.RevokePlans();crewSource.Reset();lastCrew=null;displayFeed.CrewJson=null;crewHud.Text="";
        crewOverlay?.Close();
        backlog.RemoveAll(b=>b.Call.Key.StartsWith("ops.crew."));
        if(speakingKey.StartsWith("ops.crew."))StopSpeech();
        if(signalKey.StartsWith("ops.crew."))StopSignal();
    }
    void StopCrew()
    {
        crewTimer.Stop();LeaveCrew();crewHost?.Dispose();crewHost=null;crewLease?.Dispose();crewLease=null;
    }
    void ShowCrewOverlay()
    {
        if(crewOverlay!=null){crewOverlay.Close();return;}
        if(PrivateView.IsChecked==true||crewClient?.View==null)return;
        crewHud.Foreground=Brushes.Aquamarine;crewHud.Margin=new Thickness(10);crewHud.FontSize=14;
        var panel=new Border{Child=crewHud,Background=new SolidColorBrush(Color.FromArgb(205,6,20,30)),CornerRadius=new CornerRadius(7)};
        var w=new Window{WindowStyle=WindowStyle.None,AllowsTransparency=true,Background=Brushes.Transparent,ResizeMode=ResizeMode.NoResize,
            Content=panel,Topmost=true,ShowInTaskbar=false,ShowActivated=false,SizeToContent=SizeToContent.Height,Width=335,MaxHeight=520,
            Title="Flight Assist · Crew Link",Left=24,Top=100};
        panel.MouseLeftButtonDown+=(_,_)=>{try{w.DragMove();}catch(InvalidOperationException){}};
        panel.MouseRightButtonUp+=(_,_)=>w.Close();
        w.Closed+=(_,_)=>{panel.Child=null;crewOverlay=null;};crewOverlay=w;w.Show();
    }
    TabItem CrewPage()
    {
        var host=new StackPanel{Margin=new Thickness(16,8,16,24)};
        var page=new TabItem{Header="Crew Link",Content=new ScrollViewer{Content=host,VerticalScrollBarVisibility=ScrollBarVisibility.Auto}};
        TextBlock state=LabelOps("Aus · keine Übertragung"),note=LabelOps(""),net=LabelOps("");
        state.FontSize=17;state.Foreground=Brushes.Aquamarine;note.Foreground=Brushes.Khaki;
        WrapPanel Row(Panel parent){var r=new WrapPanel();parent.Children.Add(r);return r;}
        StackPanel Section(string label,bool open=false)
        {
            var p=new StackPanel{Margin=new Thickness(8,5,4,9)};
            host.Children.Add(new Expander{Header=label,Content=p,Foreground=ivory,IsExpanded=open,Margin=new Thickness(0,7,0,2)});
            return p;
        }
        CheckBox Flag(Panel p,string label,bool on=false)
        {
            var b=new CheckBox{Content=label,IsChecked=on,Margin=new Thickness(3,5,12,4)};
            p.Children.Add(b);return b;
        }
        Button Do(Panel p,string label,Action fn)
        {
            return Btn(p,label,()=>{try{note.Text="";fn();}catch(Exception e){note.Text=e.Message;}});
        }
        TextBox Input(Panel p,string label,string initial,int width,int max)
        {
            p.Children.Add(LabelOps(label));
            var field=new TextBox{Text=initial,Width=width,MaxLength=max,Margin=new Thickness(4,4,10,5),HorizontalAlignment=HorizontalAlignment.Left};
            p.Children.Add(field);return field;
        }
        ComboBox Pick(Panel p,int width)
        {
            var c=new ComboBox{Width=width,Margin=new Thickness(3,3,7,4)};
            p.Children.Add(c);return c;
        }
        void Send(string op,string id="",string value="")
        {
            if(crewClient?.Send(new(op,id,value,crewClient.View?.Round??0))!=true)note.Text="Keine aktive Crew oder Warteschlange voll";
        }
        host.Children.Add(state);host.Children.Add(note);
        var quick=Row(host);
        Do(quick,"Notruf senden",()=>Send("sos",value:"on")).Foreground=Brushes.Salmon;
        Do(quick,"Entwarnung",()=>Send("sos",value:"off"));
        Do(quick,"Bereit",()=>Send("ready",value:"yes"));Do(quick,"Nicht bereit",()=>Send("ready",value:"no"));
        Do(quick,"Overlay",ShowCrewOverlay);
        var live=LabelOps("");host.Children.Add(live);
        var personal=Section("Verbindung und eigene Freigaben",true);
        var who=Row(personal);
        var name=Input(who,"Rufname",greetings.Callsign,177,24);
        var retry=Flag(who,"Automatisch wiederverbinden",true);
        var remember=Flag(who,"Zugang auf diesem PC merken");
        personal.Children.Add(LabelOps("Du teilst Rufname, Crew-Rolle, deine Antworten und den Notruf im Raum. Zusätzliche Freigaben gelten nur für diese Verbindung. Privatmodus trennt die Verbindung."));
        var fields=Row(personal);
        CheckBox medic=Flag(fields,"Vitalwerte"),ship=Flag(fields,"Pilotendaten und Sitz"),channel=Flag(fields,"Schiffskanal abgleichen");
        CheckBox panel=Flag(fields,"Crew auf eigenen Zusatzanzeigen"),speak=Flag(fields,"Crew-Ansagen",true);
        var desktop=Flag(fields,"Ship Commander auf lokalen Monitoren");
        var planStatus=LabelOps("");personal.Children.Add(planStatus);
        personal.Children.Add(LabelOps("Ship Commander · Auf der Anzeige im Crew Planner öffnen. Für Änderungen Crew auf eigenen Zusatzanzeigen aktivieren und das Tablet unter Displays einzeln freigeben. Stationen sind Aufträge, keine georteten Spieler."));
        desktop.IsEnabled=false;
        desktop.Click+=(_,_)=>displayFeed.Permit("desktop",desktop.IsChecked==true&&panel.IsChecked==true&&crewClient?.View?.Plan!=null);
        panel.Unchecked+=(_,_)=>{displayFeed.RevokePlans();desktop.IsChecked=false;displayFeed.CrewJson=null;};
        Do(fields,"Game.log wählen",ChooseGameLog);
        var join=Row(personal);
        var input=Input(join,"Einladung","",320,1600);
        Do(join,"Einfügen",()=>input.Text=Clipboard.GetText().Trim());
        var saved=Row(personal);
        saved.Children.Add(LabelOps("Hauptserver"));
        var primary=Pick(saved,235);
        saved.Children.Add(LabelOps("Ausfallschutz"));
        var backup=Pick(saved,207);
        List<SavedHost> known=new();
        void Refresh()
        {
            known=CrewClient.Known(CrewFolder).ToList();
            var labels=known.Select(s=>s.Room+" · "+s.Name+" · "+(s.LocalSeats>0?"Dieser PC":s.Address.Host)).ToArray();
            primary.ItemsSource=labels;primary.SelectedIndex=labels.Length==0?-1:0;
            backup.ItemsSource=new[]{"Kein Ersatzhost"}.Concat(labels);backup.SelectedIndex=0;
        }
        try{Refresh();}catch{note.Text="Gerätezugänge nicht lesbar · Windows-Profil prüfen";}
        string hostRoot=Path.Combine(dataDir,"CrewLink");
        string BackupHint(SavedHost? standby)=>standby==null?"":standby.LocalSeats>0?
            "\nBei Ausfall startet dieser PC den Ersatzhost auf allen Netzwerkschnittstellen (TCP "+standby.Address.Port+"). Keine automatische Routerfreigabe.":
            "\nBei Ausfall mit "+standby.Address.Host+" verbinden.";
        void Connect(Target dest,bool local=false,bool automatic=false)
        {
            if(PrivateView.IsChecked==true||demo)throw new IOException("Privatmodus oder Testflug aktiv");
            string alias=Rules.Name(name.Text);
            SavedHost? standby=local||backup.SelectedIndex<=0?null:known[backup.SelectedIndex-1];
            Target? alt=standby?.Address;
            if(alt?.Pin==dest.Pin)throw new IOException("Anderen Ersatzhost wählen");
            if(!local&&!automatic&&MessageBox.Show(this,"Crew verbinden mit "+dest.Host+" · TCP "+dest.Port+"\nHost-ID "+dest.Pin[..16]+
                BackupHint(standby)+"\nNur Einladungen von bekannten Absendern verwenden. Die gewählten Daten werden an den jeweiligen Host und die Teilnehmer übertragen.",
                "Crew Link",MessageBoxButton.OKCancel,MessageBoxImage.Question)!=MessageBoxResult.OK)return;
            LeaveCrew();
            CrewClient? owner=null;
            bool launched=false;
            System.Threading.Tasks.Task StartBackup()=>Dispatcher.InvokeAsync(()=>{
                if(owner!=crewClient||closing||PrivateView.IsChecked==true||demo||launched)return;
                if(crewHost!=null)
                {
                    if(crewHost.Pin!=standby!.Address.Pin)throw new IOException("Anderer lokaler Host bereits aktiv");
                    return;
                }
                crewHost=CrewHost.Standby(hostRoot,standby!);
                launched=true;
            }).Task;
            crewClient=owner=new(CrewFolder,dest,alias,retry.IsChecked==true,local||remember.IsChecked==true,alt,
                standby?.LocalSeats>0?StartBackup:null,local?crewHost?.Capacity??0:0);
            input.Clear();crewSampling=true;crewTimer.Start();
        }
        Do(join,"Beitreten",()=>Connect(Target.Parse(input.Text.Trim())));
        Do(saved,"Verbinden",()=>{
            if(primary.SelectedIndex<0)throw new IOException("Gespeicherten Host wählen");
            var link=known[primary.SelectedIndex];name.Text=link.Name;remember.IsChecked=true;Connect(link.Address);
        });
        Do(saved,"Neu laden",Refresh);
        var startup=Row(personal);
        var startupStatus=LabelOps("");
        string startupPath=Path.Combine(CrewFolder,"startup.dat");
        void DisableStartup()
        {
            File.Delete(startupPath);
            startupStatus.Text="Automatische Anmeldung aus";
        }
        Do(startup,"Beim Start anmelden",()=>{
            if(primary.SelectedIndex<0)throw new IOException("Zuerst Neu laden und einen gespeicherten Server wählen");
            var first=known[primary.SelectedIndex];
            var other=backup.SelectedIndex>0?known[backup.SelectedIndex-1]:null;
            if(first.Address.Pin==other?.Address.Pin||first.Address.Host=="127.0.0.1")
                throw new IOException("Externen Server und gegebenenfalls einen anderen Ersatzhost wählen");
            if(MessageBox.Show(this,"Bei jedem Start als "+first.Name+" bei "+first.Address.Host+
                " anmelden?"+BackupHint(other)+"\nDie Freigaben für Spielwerte bleiben beim Start ausgeschaltet.",
                "Crew Link",MessageBoxButton.YesNo,MessageBoxImage.Question)!=MessageBoxResult.Yes)return;
            Vault.Save(startupPath,System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(new[]{first.Address.Pin,other?.Address.Pin??""}));
            startupStatus.Text="Beim Start · "+first.Room+" · "+first.Address.Host;
        });
        Do(startup,"Autostart aus",DisableStartup);personal.Children.Add(startupStatus);
        void AutoJoin()
        {
            if(closing||crewClient!=null||!File.Exists(startupPath)||PrivateView.IsChecked==true||demo)return;
            try
            {
                var pins=System.Text.Json.JsonSerializer.Deserialize<string[]>(Vault.Read(startupPath));
                if(pins is not {Length:2})throw new InvalidDataException();
                int a=known.FindIndex(x=>x.Address.Pin==pins[0]),b=known.FindIndex(x=>x.Address.Pin==pins[1]);
                if(a<0||pins[1]!=""&&b<0)throw new IOException("Gespeicherter Host fehlt");
                var first=known[a];
                startupStatus.Text="Beim Start · "+first.Room+" · "+first.Address.Host;
                name.Text=first.Name;primary.SelectedIndex=a;backup.SelectedIndex=b+1;
                remember.IsChecked=true;retry.IsChecked=true;
                Connect(first.Address,automatic:true);
            }
            catch(Exception e){startupStatus.Text="Anmeldung prüfen · "+e.Message;}
        }
        Loaded+=(_,_)=>Dispatcher.BeginInvoke(DispatcherPriority.Background,new Action(AutoJoin));
        Do(saved,"Lokal vergessen",()=>{
            if(primary.SelectedIndex<0)return;
            if(crewClient!=null)throw new IOException("Erst die Verbindung trennen");
            var dest=known[primary.SelectedIndex].Address;
            if(File.Exists(startupPath)&&System.Text.Encoding.UTF8.GetString(Vault.Read(startupPath)).Contains(dest.Pin))DisableStartup();
            File.Delete(CrewClient.SecretPath(CrewFolder,dest));Refresh();
        });
        personal.Children.Add(LabelOps("Links den Mietserver wählen, rechts den separat gekoppelten Ersatz. „Dieser PC“ startet bei zwei Verbindungsfehlern den lokalen Host. Automatische Wiederverbindung einschalten. Zurück zum Mietserver mit Verbinden. Anschließend den lokalen Host stoppen."));
        var server=Section("Crew erstellen und Gäste einladen");
        var settings=Row(server);
        var title=Input(settings,"Crewname","Crew",140,24);
        var port=Input(settings,"TCP","38441",72,5);
        var count=Input(settings,"Plätze","12",50,2);
        var nat=Flag(settings,"NAT-PMP für diesen Host anfragen");
        server.Children.Add(LabelOps("Der Host lauscht auf allen Netzwerkschnittstellen. Nur den Crew-Port freigeben. Deine Adresse wird in der Einladung mitgeteilt. Keine automatische Routerfreigabe ohne Haken."));
        var addressRow=Row(server);
        var address=Input(addressRow,"Erreichbare IP oder DNS-Name","",220,253);
        var hostStatus=LabelOps("");server.Children.Add(hostStatus);
        Do(addressRow,"Netz prüfen",()=>net.Text=CrewNetwork.Diagnose());
        server.Children.Add(net);
        var start=Row(server);
        Do(start,"Host starten",()=>{
            if(crewHost!=null||PrivateView.IsChecked==true||demo)throw new IOException("Host läuft bereits oder Privatmodus bzw. Testflug aktiv");
            Rules.Name(name.Text);
            int p=int.Parse(port.Text);
            if(p<1024||p>65535)throw new IOException("TCP-Port 1024–65535");
            crewHost=new(CrewHost.LocalPath(hostRoot,title.Text),title.Text,int.Parse(count.Text),p);
            crewTimer.Start();
            try{Connect(crewHost.Invite("127.0.0.1",true),true);}
            catch{crewHost.Dispose();crewHost=null;throw;}
            if(nat.IsChecked==true)crewLease=new(p);
        });
        Do(start,"Zur lokalen Leitung",()=>{if(crewHost!=null)Connect(crewHost.Invite("127.0.0.1",true),true);});
        Do(start,"Host stoppen",()=>{
            if(crewHost!=null&&crewClient?.Current?.Pin==crewHost.Pin)LeaveCrew();
            crewHost?.Dispose();crewHost=null;crewLease?.Dispose();crewLease=null;
            hostStatus.Text="Host aus";
        });
        var code=Input(server,"Einmalige Einladung · 10 Minuten","",380,1600);
        code.IsReadOnly=true;
        var codes=Row(server);
        Do(codes,"Einladung erstellen",()=>Send("invite"));
        Do(codes,"Kopieren",()=>{if(code.Text!="")Clipboard.SetText(code.Text);});
        Do(codes,"Offene Einladungen widerrufen",()=>{Send("cancel");code.Clear();});
        server.Children.Add(LabelOps("Beim Mietserver zuerst Leitung.txt als Einladung verwenden. „Einladung erstellen“ nutzt den verbundenen Host. Im LAN ggf. die von außen erreichbare Adresse eintragen."));
        var members=Section("Mitglieder, Vertrauen und Rollen",true);
        var admins=Row(members);
        var access=Pick(admins,244);string[] ids=Array.Empty<string>();
        string Selected()=>access.SelectedIndex>=0&&access.SelectedIndex<ids.Length?ids[access.SelectedIndex]:throw new IOException("Mitglied auswählen");
        Do(admins,"Einmal zulassen",()=>Send("approve",Selected()));
        Do(admins,"Dauerhaft vertrauen",()=>Send("trust",Selected()));
        Do(admins,"Entfernen",()=>Send("forget",Selected()));Do(admins,"Sperren",()=>Send("block",Selected()));
        var roles=Row(members);
        var role=Pick(roles,152);role.ItemsSource=Rules.Roles;role.SelectedIndex=0;
        Do(roles,"Rolle zuweisen",()=>Send("role",Selected(),(string)role.SelectedItem));
        Do(roles,"Bereitschaft abfragen",()=>Send("round"));
        members.Children.Add(LabelOps("Für gespeicherten Zugang muss der Gast ebenfalls „Zugang auf diesem PC merken“ wählen. „Entfernen“ löscht auch eine Sperre. Nur die Leitung verwaltet Zugänge."));
        var med=Section("Medic · Vitalwerte der Spielfiguren",true);
        var vitals=LabelOps("");med.Children.Add(vitals);
        var ships=Section("Flotte · verbundene Piloten",true);
        var fleet=LabelOps("");ships.Children.Add(fleet);
        var checks=Section("Gemeinsame Checkliste",true);
        var list=new StackPanel();checks.Children.Add(list);
        var edit=Row(checks);var entry=Input(edit,"Aufgabe","",220,60);
        Do(edit,"Ergänzen",()=>{Send("add",value:entry.Text);entry.Clear();});Do(edit,"Zurücksetzen",()=>Send("reset"));
        var bottom=Row(host);
        void Clear()
        {
            displayFeed.RevokePlans();desktop.IsChecked=desktop.IsEnabled=false;planStatus.Text="";
            code.Clear();lastCrew=null;live.Text=vitals.Text=fleet.Text="";access.ItemsSource=null;
            list.Children.Clear();crewHud.Text="";displayFeed.CrewJson=null;
        }
        Do(quick,"Trennen",()=>{LeaveCrew();Clear();state.Text="Getrennt";Refresh();});
        Do(bottom,"Alle Verbindungen und Host beenden",()=>{StopCrew();Clear();hostStatus.Text="";state.Text="Aus";Refresh();});
        PrivateView.Checked+=(_,_)=>{StopCrew();Clear();input.Clear();state.Text="Privatmodus · Crew Link aus";hostStatus.Text="";};
        foreach(var opt in new[]{medic,ship,channel,panel})opt.Click+=(_,_)=>{
            if(opt.IsChecked==true)return;
            crewClient?.Update(new());
            displayFeed.CrewJson=null;
            if(opt==channel){crewChannels=false;crewSource.Reset();}
        };
        retry.Click+=(_,_)=>{if(crewClient!=null)crewClient.Retry=retry.IsChecked==true;};
        remember.Click+=(_,_)=>{if(crewClient!=null)crewClient.Remember=remember.IsChecked==true;};
        string response="";
        void Show(Board b)
        {
            CrewSummary(b,live,vitals,fleet);
            if(lastCrew==null||!lastCrew.Access.SequenceEqual(b.Access))
            {
                string? old=access.SelectedIndex>=0?ids.ElementAtOrDefault(access.SelectedIndex):null;
                ids=b.Access.Select(x=>x.Id).ToArray();
                access.ItemsSource=b.Access.Select(a=>a.Name+" · "+a.State).ToArray();
                access.SelectedIndex=Array.IndexOf(ids,old);
                if(access.SelectedIndex<0)access.SelectedIndex=Array.FindIndex(b.Access,x=>x.State=="Anfrage");
            }
            if(lastCrew==null||!lastCrew.Tasks.SequenceEqual(b.Tasks))
            {
                list.Children.Clear();
                foreach(var task in b.Tasks)
                {
                    var r=Row(list);var check=Flag(r,task.Title+(task.By!=""?"  ·  "+task.By:""),task.By!="");
                    check.Click+=(_,_)=>{Send("check",task.Id,check.IsChecked==true?"yes":"no");check.IsChecked=task.By!="";};
                    if(b.Admin)Do(r,"Entfernen",()=>Send("remove",task.Id));
                }
            }
            if(speak.IsChecked==true&&prefs.Enabled)
            foreach(string message in CrewMessages.Delta(lastCrew,b).Distinct())
            {
                double now=clock.Elapsed.TotalSeconds;
                if(crewSpoken.TryGetValue(message,out var last)&&now-last<7)continue;
                crewSpoken[message]=now;Enqueue(CrewMessages.Event(message,lastCrew,b),epoch,now,false);
            }
            lastCrew=b;
        }
        crewTimer.Tick+=(_,_)=>{
            try
            {
                if(closing||PrivateView.IsChecked==true||demo){StopCrew();Clear();state.Text="Crew Link aus";hostStatus.Text="";return;}
                hostStatus.Text=crewHost==null?"":("Lokaler Host · TCP "+crewHost.Port+" · "+crewHost.Pin[..16]+" · "+(crewLease?.Info??"manuelle Freigabe"));
                var c=crewClient;var b=c?.View;
                state.Text=(c?.Status??"Getrennt")+(b?.Admin==true?" · Leitung":"");
                if(c==null||b==null||c.Current==null){Clear();return;}
                if(lastCrew!=null&&(lastCrew.Self!=b.Self||lastCrew.Plan?.Session!=b.Plan?.Session)){Clear();response="";}
                desktop.IsEnabled=panel.IsChecked==true&&b.Plan!=null;
                desktop.IsChecked=displayFeed.Permitted("desktop");
                var mission=b.Plan;
                var myOrder=mission?.Orders.FirstOrDefault(o=>o.Member==b.Self);
                planStatus.Text=mission==null?"Ship Commander benötigt CrewServer 0.5.44":!PlanCatalog.Ships.TryGetValue(mission.Ship,out var craft)?"Kein gemeinsamer Lageplan":
                    "Ship Commander · "+craft.Name+" · "+(mission.Mode=="evac"?"EVAKUIEREN · "+PlanCatalog.Place(mission.Ship,mission.Muster):mission.Mode=="combat"?"Gefecht":"Flug")+
                    (myOrder==null?"":" · "+myOrder.Role+" · "+PlanCatalog.Place(mission.Ship,myOrder.Point)+" · "+myOrder.Job+" · "+myOrder.Status);
                if(lastCrew==null)response="";
                if(b.Notice!=""&&b.Ticket==""&&b.Notice.StartsWith("Plan · "))response=b.Notice;
                crewChannels=channel.IsChecked==true;
                c.Update(crewSource.Read(clock.Elapsed.TotalSeconds,c.Current.Pin,medic.IsChecked==true,ship.IsChecked==true,crewChannels&&ops.Enabled&&ops.LogLesen));
                if(b.Admin&&!remember.IsChecked.GetValueOrDefault()&&crewHost?.Pin!=c.Current.Pin)
                    note.Text="Leitung · Zugang auf diesem PC merken aktivieren, bevor du trennst.";
                if(c.Note!=""){note.Text=c.Note;c.Note="";}
                string token=c.TakeTicket();
                if(token!="")
                {
                    code.Clear();var t=c.Current;
                    bool here=crewHost?.Pin==t.Pin;
                    var ip=here?address.Text.Trim():t.Host;
                    if(ip=="")ip=here?crewLease?.Address??"":t.Host;
                    if(ip==""){note.Text="Erreichbare Adresse eintragen und Einladung erneut erstellen";code.Clear();}
                    else code.Text=(t with{Host=ip,Ticket=token,Port=here&&crewLease?.External>0&&ip==crewLease.Address?crewLease.External:t.Port}).Encode();
                }
                Show(b);
                displayFeed.CrewJson=panel.IsChecked==true?CrewSource.Panel(b,response):null;
            }
            catch(Exception e){note.Text=e.Message;displayFeed.CrewJson=null;}
        };
        return page;
    }
    void CrewSummary(Board b,TextBlock live,TextBlock vitals,TextBlock fleet)
    {
        string N(double? v,string unit="%")=>v?.ToString("0.#")+ (v.HasValue?unit:"—");
        var online=b.Members.Where(m=>m.Online).ToArray();
        string Line(Member m)=>m.Name+" · "+m.Role+" · "+(!m.Online?"Offline":m.Sos?"SOS":m.Data.Medic?.Critical()==true?"Hilfe erforderlich":
            b.Round==0?"Online":m.Ready==true?"Bereit":m.Ready==false?"Wartet":"Antwort offen");
        var lines=b.Members.OrderByDescending(m=>m.Sos).ThenByDescending(m=>m.Online).Select(Line);
        live.Text=online.Length+" online   ·   "+(b.Round==0?"Keine Abfrage":online.Count(m=>m.Ready==true)+" / "+online.Length+" bereit")+
            (b.Access.Any(x=>x.State=="Anfrage")?"   ·   Beitrittsanfrage":"")+"\n"+string.Join("\n",lines);
        live.Foreground=online.Any(m=>m.Sos||m.Data.Medic?.Critical()==true)?Brushes.Salmon:ivory;
        crewHud.Text=b.Room+"   /   "+online.Length+" online\n"+string.Join("\n",lines.Take(15));
        crewHud.Foreground=live.Foreground;
        vitals.Text=string.Join("\n",online.Select(m=>m.Name+"   ·   "+(m.Data.Medic is {} v?
            "Vitalität "+N(v.Health)+"   O₂ "+N(v.Oxygen)+"   Puls "+N(v.Pulse," bpm")+"   "+N(v.Temp," °C")+
            "\nWasser "+N(v.Drink)+"   Nahrung "+N(v.Food)+"   "+N(v.Gravity," g")+"   "+N(v.Pressure," atm")+"   Intoxikation "+(v.Intoxication?.ToString()??"—"):"Keine freigegebenen Messwerte")));
        fleet.Text=string.Join("\n",online.Where(m=>m.Data.Pilot!=null).Select(m=>{
            var p=m.Data.Pilot!;
            return (p.Model==""?"Schiff":p.Model)+" · "+m.Name+" · "+p.Phase+" · "+N(p.Speed," m/s")+"\nSchilde "+N(p.Shield)+"   Hülle "+N(p.Hull)+
            "   H₂ "+N(p.Hydrogen)+"   QT "+N(p.Quantum)+"\nKanal · "+string.Join(", ",online.Where(a=>a.Group==m.Id).Select(x=>x.Name));}));
        if(fleet.Text=="")fleet.Text="Keine freigegebenen Pilotendaten";
    }
}

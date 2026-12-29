using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Globalization;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Windows;
using Microsoft.Win32;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    private List<Booking> accounts=new();
    private Booking[] displayed=Array.Empty<Booking>();
    private readonly BalanceTracker cashTracker=new();
    private volatile bool bookLocked;
    private bool loadingRows;
    private long? shownBalance;
    private DateTime ledgerDay;
    private string AccountPath=>Path.Combine(dataDir,"finance-v2.json");
    private string NotesPath=>Path.Combine(dataDir,"finance-notes.json");
    private Dictionary<string,string[]> notes=new();
    private void InitFinance()
    {
        PeriodBox.ItemsSource=new[]{T("Alle","All"),T("Heute","Today"),T("Gestern","Yesterday"),T("Diese Woche","This week"),T("Dieser Monat","This month"),T("Dieses Jahr","This year")};
        PeriodBox.SelectedIndex=0;
        Direction.ItemsSource=new[]{"Alle Beträge","Einnahmen","Ausgaben"};Direction.SelectedIndex=0;
        SortBook.ItemsSource=new[]{"Neueste zuerst","Älteste zuerst","Betrag ↓","Betrag ↑","Kategorie"};SortBook.SelectedIndex=0;
        AutoFinance.IsChecked=ops.Finanzen;StoreCash.IsChecked=ops.GeldSpeichern;
        try
        {
            if(File.Exists(NotesPath))notes=JsonSerializer.Deserialize<Dictionary<string,string[]>>(File.ReadAllText(NotesPath))??new();
        }
        catch{BookState.Text="Alte Notizen nicht lesbar. Original bleibt erhalten.";}
        try
        {
            if(File.Exists(AccountPath))accounts=FinanceStore.Read(AccountPath);
            else
            {
                if(badJournal)throw new IOException("Journal konnte nicht übernommen werden.");
                foreach(var r in journal.Where(x=>x.Bereich=="Finanzen"&&x.Wert!=null))
                    FinanceStore.Insert(accounts,Booking.Legacy(r));
                if(accounts.Count>0)FinanceStore.Save(AccountPath,accounts);
            }
        }
        catch(Exception ex){bookLocked=true;BookState.Text="Schreibschutz · "+ex.Message;}
        FilterBook(this,new RoutedEventArgs());
    }
    private void ImportLegacy(IEnumerable<JournalRow> rows)
    {
        var next=new List<Booking>(accounts);
        foreach(var r in rows.Where(x=>x.Bereich=="Finanzen"&&x.Wert!=null))FinanceStore.Insert(next,Booking.Legacy(r));
        if(next.Count!=accounts.Count)CommitBook(next,"Journal übernommen");
    }
    private void ToggleCash(object sender,RoutedEventArgs e)
    {
        bool on=AutoFinance.IsChecked==true;
        bool save=StoreCash.IsChecked==true;
        if(sender==StoreCash&&save)on=true;
        if(!on)save=false;
        try
        {
            var next=OpsConfig.Parse(OpsConfig.Write(ops));next.Finanzen=on;next.GeldSpeichern=save;
            Atomic(OpsFile,OpsConfig.Write(next));
            lock(gate){ops=next;liveRules.Config=next;cashTracker.Break();}
            draft.Finanzen=on;draft.GeldSpeichern=save;AutoFinance.IsChecked=on;StoreCash.IsChecked=save;
            BookState.Text=on?(save?"Automatische Speicherung eingeschaltet.":"Nur Live-Anzeige. Keine neuen Buchungen."):"Erfassung pausiert. Historie bleibt verfügbar.";
        }
        catch(Exception error){AutoFinance.IsChecked=ops.Finanzen;StoreCash.IsChecked=ops.GeldSpeichern;BookState.Text=error.Message;}
    }
    // Called under gate on arrival of real SDK frames. Never use simulated values or UI polling for balances.
    private void CaptureFinance(Sc.Game.Telemetry.V1.TelemetryStreamResponse f,double at)
    {
        var a=f.Actor?.State;
        if(!ops.Enabled||!ops.Finanzen||bookLocked||a==null||(int?)f.Game?.State!=3){cashTracker.Break();return;}
        string place=a.Location==null?"":string.Join(" › ",a.Location.Hierarchy.Select(x=>string.IsNullOrEmpty(x.DisplayName)?x.Id:x.DisplayName));
        var change=cashTracker.Feed(a.PlayerName,a.UecBalance,at,DateTimeOffset.Now,place,ops.Missionen?a.TrackedContract?.Details?.Title??"":"");
        if(change==null)return;
        if(reviewOptions.Record&&reviewOptions.Money&&!rulePrivacy)review.Transfer(change.Delta);
        ruleDelta=change.Delta;
        bool save=ops.GeldSpeichern;
        Dispatcher.BeginInvoke(new Action(()=>{
            try
            {
                if(!demo&&ops.Finanzen){transfer=change.Delta;netIncome+=transfer;transferUntil=clock.Elapsed.TotalSeconds+7;}
                if(BalanceSpeech.BookingCall(change,ops) is {} call)SpeakBooking(call);
                if(!save||bookLocked)return;
                var copy=new List<Booking>(accounts);
                if(FinanceStore.Insert(copy,Booking.From(change,"SDK")))
                {
                    CommitBook(copy,"Automatisch gespeichert · "+change.When.LocalDateTime.ToString("T"));

                }
            }
            catch(Exception ex){bookLocked=true;BookState.Text="Speicherfehler · "+ex.Message;Log(BookState.Text);}
        }));
    }
    private void CashStatus(bool fresh)
    {
        long? amount;
        lock(gate)amount=cashTracker.Stable;
        shownBalance=fresh&&ops.Enabled&&ops.Finanzen&&!bookLocked&&PrivateView.IsChecked!=true?amount:null;
        CashLive.Text=bookLocked?"Speicherfehler · Erfassung gesperrt":!ops.Enabled?"Erweiterungen aus":!ops.Finanzen?"Erfassung aus":
            !fresh||amount==null?"Warte auf stabilen SDK-Kontostand":(ops.GeldSpeichern?"Aufzeichnung":"Nur Anzeige")+(PrivateView.IsChecked==true?" · Privat":$"   ·   {amount:N0} aUEC");
        if(ledgerDay!=DateTime.Today)FilterBook(this,new RoutedEventArgs());
    }
    private void CommitBook(List<Booking> next,string status)
    {
        if(bookLocked)throw new IOException("Finanzen schreibgeschützt");
        FinanceStore.Save(AccountPath,next);accounts=next;FilterBook(this,new RoutedEventArgs());BookState.Text=status;
    }
    private async void ImportBook(object sender,RoutedEventArgs e)
    {
        var dialog=new OpenFileDialog{Filter="Flight Assist SDK / Sicherung|*.jsonl;*.json",Multiselect=true};
        if(dialog.ShowDialog(this)!=true)return;
        var paths=dialog.FileNames;
        ImportButton.IsEnabled=false;BookState.Text="Lese Aufnahmen …";
        try
        {
            var incoming=new Dictionary<string,BalanceChange>();
            var backup=new List<Booking>();
            int invalid=await Task.Run(()=>{
                int bad=0;
                foreach(string path in paths)
                    if(path.EndsWith(".jsonl",StringComparison.OrdinalIgnoreCase))bad+=Ledger.Import(File.ReadLines(path),incoming);
                    else backup.AddRange(FinanceStore.Read(path));
                return bad;
            });
            foreach(var pair in incoming)
            {
                var b=Booking.From(pair.Value,"Import");
                if(notes.TryGetValue(pair.Key,out var memo)&&memo is {Length:2})b=b with{Category=memo[0]??"",Note=memo[1]??""};
                backup.Add(b);
            }
            var next=new List<Booking>(accounts);
            foreach(var row in backup)FinanceStore.Insert(next,row);
            CommitBook(next,$"{next.Count-accounts.Count} übernommen · Ungültige Zeilen {invalid}");
        }
        catch(Exception ex){BookState.Text=ex.Message;}
        finally{ImportButton.IsEnabled=true;}
    }
    private Booking? SelectedBooking=>displayed.ElementAtOrDefault(BookRows.SelectedIndex);
    private void FilterBook(object sender,RoutedEventArgs e)
    {
        if(BookRows==null||BookSearch==null||Direction==null||SortBook==null||BookTotal==null)return;
        ledgerDay=DateTime.Today;
        var selected=SelectedBooking?.Id;
        string search=BookSearch.Text.Trim();
        var filtered=accounts.Where(x=>Ledger.InPeriod(x.When.LocalDateTime,ledgerDay,PeriodBox.SelectedIndex)&&
            (Direction.SelectedIndex!=1||x.Amount>0)&&(Direction.SelectedIndex!=2||x.Amount<0)&&
            $"{x.Category} {x.Note} {x.Location} {x.Contract} {x.Source} {x.Amount}".Contains(search,StringComparison.OrdinalIgnoreCase));
        displayed=(SortBook.SelectedIndex switch{
            1=>filtered.OrderBy(x=>x.When),2=>filtered.OrderByDescending(x=>x.Amount),3=>filtered.OrderBy(x=>x.Amount),
            4=>filtered.OrderBy(x=>x.Category),_=>filtered.OrderByDescending(x=>x.When)}).ToArray();
        decimal plus=displayed.Where(x=>x.Amount>0).Sum(x=>x.Amount),minus=displayed.Where(x=>x.Amount<0).Sum(x=>x.Amount);
        BookTotal.Text=$"{displayed.Length} Buchungen    +{plus:N0}    −{-minus:N0}    Netto  {plus+minus:N0} aUEC";
        loadingRows=true;
        BookRows.ItemsSource=displayed.Select(x=>$"{x.When.LocalDateTime:dd.MM.yy HH:mm:ss}   {x.Amount,14:+#,0;-#,0;0}   {x.Category}   {x.Note}   {x.Location}   {x.Contract}   ·   {x.Source}").ToArray();
        BookRows.SelectedIndex=Array.FindIndex(displayed,b=>b.Id==selected);loadingRows=false;
    }
    private void SpeakBooking(Announcement call)
    {
        if(!closing&&prefs.Enabled&&!demo&&PrivateView.IsChecked!=true&&!string.IsNullOrWhiteSpace(call.English))
            Enqueue(call,epoch,clock.Elapsed.TotalSeconds,false);
    }
    private void PickEntry(object sender,RoutedEventArgs e)
    {
        if(loadingRows||CategoryBox==null||MemoBox==null||CashValue==null)return;
        var b=SelectedBooking;
        CategoryBox.Text=b?.Category??"";MemoBox.Text=b?.Note??"";CashValue.Text=b?.Amount.ToString(CultureInfo.CurrentCulture)??"";
        CashDetail.Text=b?.Before!=null?$"SDK   {b.Before:N0} → {b.After:N0} aUEC   ·   Originaländerung {(decimal)b.After!.Value-b.Before.Value:+#,0;-#,0;0}":"Betrag mit Vorzeichen · Kategorie · Notiz";
    }
    private void SaveEntry(object sender,RoutedEventArgs e)
    {
        try
        {
            var previous=SelectedBooking;
            if(sender==SaveMemo&&previous==null)throw new IOException("Buchung auswählen");
            if(!decimal.TryParse(CashValue.Text.Trim(),NumberStyles.AllowLeadingSign,CultureInfo.CurrentCulture,out var amount)||Math.Abs(amount)>1e19m)
                throw new IOException("Ganze aUEC ohne Tausendertrennzeichen eingeben, z. B. -12500");
            var category=CategoryBox.Text.Trim();if(category=="")category="Unbekannt";
            var note=MemoBox.Text.Trim();
            var next=new List<Booking>(accounts);
            if(sender==SaveMemo&&previous!=null)
            {
                if(previous.Amount!=amount&&MessageBox.Show(this,"Betrag im lokalen Buch ändern? Der SDK-Kontostand bleibt unverändert.","Flight Assist",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
                next[next.IndexOf(previous)]=previous with{Category=category,Note=note,Amount=amount};
            }
            else
            {
                if(amount==0)throw new IOException("Bitte Betrag ungleich null eingeben.");
                next.Add(new(Guid.NewGuid().ToString("N"),DateTimeOffset.Now,amount,"Manuell",category,note,"",""));
            }
            CommitBook(next,"Lokal gespeichert");
            BookRows.SelectedIndex=-1;PickEntry(sender,e);
        }
        catch(Exception ex){BookState.Text=ex.Message;}
    }
    private void BackupCash(object sender,RoutedEventArgs e)
    {
        var dialog=new SaveFileDialog{Filter="Flight Assist Finanzen|*.json",FileName=$"FlightAssist-Finanzen-{DateTime.Now:yyyyMMdd-HHmmss}.json"};
        if(dialog.ShowDialog(this)!=true)return;
        try{FinanceStore.Save(dialog.FileName,accounts);BookState.Text="Alle Buchungen gesichert.";}
        catch(Exception ex){BookState.Text=ex.Message;}
    }
    private void CsvBook(object sender,RoutedEventArgs e)
    {
        var d=new SaveFileDialog{Filter="CSV|*.csv",FileName="FlightAssist-Finanzen.csv"};
        if(d.ShowDialog(this)!=true)return;
        static string Q(string value)
        {
            var s=value.Replace('\r',' ').Replace('\n',' ').Trim();
            if(s.Length>0&&"=+-@".Contains(s[0]))s="'"+s;
            return "\""+s.Replace("\"","\"\"")+"\"";
        }
        try
        {
            using var file=new StreamWriter(d.FileName,false,new UTF8Encoding(true));
            file.WriteLine("Zeit;Vorher;Nachher;Differenz;Ort;Auftrag (Kontext);Kategorie;Notiz;Quelle");
            foreach(var x in displayed)file.WriteLine($"{x.When:O};{x.Before};{x.After};{x.Amount};{Q(x.Location)};{Q(x.Contract)};{Q(x.Category)};{Q(x.Note)};{Q(x.Source)}");
        }
        catch(Exception error){BookState.Text=error.Message;}
    }
}

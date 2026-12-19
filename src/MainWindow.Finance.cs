using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Windows;
using Microsoft.Win32;
namespace Clin.FlightAssist;
public partial class MainWindow
{
    private readonly Dictionary<string,BalanceChange> book=new();
    private BalanceChange[] visibleEntries=Array.Empty<BalanceChange>();
    private Dictionary<string,string[]> notes=new();
    private string NotesPath=>Path.Combine(dataDir,"finance-notes.json");
    private void InitFinance()
    {
        PeriodBox.ItemsSource=new[]{T("Alle","All"),T("Heute","Today"),T("Gestern","Yesterday"),T("Diese Woche","This week"),T("Dieser Monat","This month"),T("Dieses Jahr","This year")};
        PeriodBox.SelectedIndex=0;
        try
        {
            if(File.Exists(NotesPath))
            {
                var saved=JsonSerializer.Deserialize<Dictionary<string,string[]>>(File.ReadAllText(NotesPath));
                if(saved==null||saved.Values.Any(v=>v==null||v.Length!=2||v.Any(t=>t==null)))throw new InvalidDataException();
                notes=saved;
            }
        }
        catch{SaveMemo.IsEnabled=false;BookState.Text=T("Notizen unlesbar. Speichern gesperrt.","Cannot read notes. Saving disabled.");}
    }
    private async void ImportBook(object sender,RoutedEventArgs e)
    {
        var dialog=new OpenFileDialog{Filter="CLIN SDK|*.jsonl",Multiselect=true};
        if(dialog.ShowDialog(this)!=true)return;
        var paths=dialog.FileNames;
        ImportButton.IsEnabled=false;BookState.Text=T("Lese Aufnahmen …","Reading recordings …");
        try
        {
            var incoming=new Dictionary<string,BalanceChange>();
            int invalid=await Task.Run(()=>paths.Sum(path=>Ledger.Import(File.ReadLines(path),incoming)));
            int count=book.Count;
            foreach(var pair in incoming)book.TryAdd(pair.Key,pair.Value);
            BookState.Text=$"+{book.Count-count}   ·   "+T("Ungültige Zeilen","Invalid lines")+$"  {invalid}";
            FilterBook(sender,e);
        }
        catch(Exception ex){BookState.Text=ex.Message;}
        finally{ImportButton.IsEnabled=true;}
    }
    private string[] Memo(BalanceChange x)=>notes.GetValueOrDefault(Ledger.Key(x))??new[]{"",""};
    private void FilterBook(object sender,RoutedEventArgs e)
    {
        if(BookRows==null||BookSearch==null)return;
        var query=BookSearch.Text.Trim();
        visibleEntries=book.Values.Where(x=>Ledger.InPeriod(x.When.LocalDateTime,DateTime.Today,PeriodBox.SelectedIndex)&&
            (query=="" || (x.Location+" "+x.Contract+" "+string.Join(" ",Memo(x))).Contains(query,StringComparison.OrdinalIgnoreCase)))
            .OrderByDescending(x=>x.When).ToArray();
        decimal plus=visibleEntries.Where(x=>x.Delta>0).Sum(x=>x.Delta);
        decimal minus=visibleEntries.Where(x=>x.Delta<0).Sum(x=>x.Delta);
        BookTotal.Text=$"{visibleEntries.Length}   /   +{plus:N0}     −{(-minus):N0}     ·     {T("Netto","Net")}  {plus+minus:N0} aUEC";
        BookRows.ItemsSource=visibleEntries.Select(x=>$"{x.When.LocalDateTime:dd.MM.yy HH:mm:ss}     {x.Delta,13:+#,0;-#,0;0}    {Memo(x)[0]}    {x.Location}    {x.Contract}    {Memo(x)[1]}").ToArray();
        PickEntry(sender,e);
    }
    private void PickEntry(object sender,RoutedEventArgs e)
    {
        int i=BookRows.SelectedIndex;
        var memo=i<0||i>=visibleEntries.Length?new[]{"",""}:Memo(visibleEntries[i]);
        CategoryBox.Text=memo[0];MemoBox.Text=memo[1];
    }
    private void SaveEntry(object sender,RoutedEventArgs e)
    {
        int i=BookRows.SelectedIndex;
        if(i<0){BookState.Text=T("Zeile auswählen.","Select a row.");return;}
        var copy=new Dictionary<string,string[]>(notes){[Ledger.Key(visibleEntries[i])]=new[]{CategoryBox.Text.Trim(),MemoBox.Text.Trim()}};
        try
        {
            Directory.CreateDirectory(dataDir);
            File.WriteAllText(NotesPath+".tmp",JsonSerializer.Serialize(copy));
            File.Move(NotesPath+".tmp",NotesPath,true);notes=copy;
            FilterBook(sender,e);BookState.Text=T("Lokal gespeichert.","Saved locally.");
        }
        catch(Exception ex){BookState.Text=ex.Message;}
    }
}

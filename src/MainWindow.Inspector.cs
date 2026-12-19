using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    private readonly Inspector inspector=new();
    private double nextInspect;
    private string traceName="";
    private void MarkSdk(object sender,RoutedEventArgs e)
    {
        if(!inspector.Active||string.IsNullOrWhiteSpace(TraceMark.Text))
        {MessageBox.Show(this,T("Aufnahme starten und einen kurzen Hinweis eingeben.","Start recording and enter a note."));return;}
        inspector.Mark(TraceMark.Text.Trim());TraceMark.Clear();TraceMode.SelectedIndex=1;nextInspect=0;
    }
    private void RecordSdk(object sender,RoutedEventArgs e)
    {
        if(inspector.Active){inspector.Stop();InspectTab.Header="SDK";nextInspect=0;return;}
        if(demo){MessageBox.Show(this,T("Testflug zuerst beenden.","End the simulation first."));return;}
        var dialog=new SaveFileDialog{FileName="CLIN-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".jsonl",Filter="JSON Lines|*.jsonl"};
        if(dialog.ShowDialog(this)!=true)return;
        try
        {
            inspector.Start(dialog.FileName);InspectTab.Header="SDK ● REC";traceName=Path.GetFileName(dialog.FileName);
            nextInspect=0;
        }
        catch(Exception ex){MessageBox.Show(this,T("Bitte einen neuen Dateinamen wählen. ","Choose a new file name. ")+ex.Message);}
    }
    private void RefreshInspector(bool fresh,double now)
    {
        if(now<nextInspect)return;
        nextInspect=now+.4;
        if(!InspectTab.IsSelected||!IsVisible)return;
        var view=inspector.Read();
        var rows=view.Entries;
        RecordButton.Content=view.Running?T("Aufnahme stoppen","Stop recording"):T("Aufnahme starten","Start recording");
        TraceState.Text=view.Error??((view.Running?"● REC   ":"")+traceName+(fresh?"  ·  LIVE":T("  ·  Keine Live-Daten","  ·  No live data")));
        CashSummary.Text=$"{rows.Length} Δ   /   +{rows.Where(x=>x.Delta>0).Sum(x=>x.Delta):N0}   /   −{-rows.Where(x=>x.Delta<0).Sum(x=>x.Delta):N0}   /   {T("Netto","Net")} {rows.Sum(x=>x.Delta):N0} aUEC";
        var f=fresh?connection.Current:null;
        var filter=TraceQuery.Text.Trim();
        try
        {
            var list=TraceMode.SelectedIndex switch
            {
                1=>view.Log.AsEnumerable(),
                2=>rows.Reverse().Select(x=>$"{x.When:dd.MM. HH:mm:ss}    {x.Delta:+#,0;-#,0;0}   →   {x.After:N0}   ·   {x.Location}   ·   {x.Contract}"),
                _=>f==null?Enumerable.Empty<string>():Inspector.Fields(f).Select(pair=>pair.Key+"    =    "+pair.Value)
            };
            var text=string.Join(Environment.NewLine,list.Where(x=>x.Contains(filter,StringComparison.OrdinalIgnoreCase)));
            if(TraceValues.Text!=text)
            {
                var scroll=TraceValues.VerticalOffset;
                TraceValues.Text=text;TraceValues.ScrollToVerticalOffset(scroll);
            }
        }
        catch(Exception ex){TraceState.Text=ex.Message;}
    }
    private void ExportCash(object sender,RoutedEventArgs e)
    {
        bool finance=sender==ExportBook;
        var rows=finance?visibleEntries:inspector.Read().Entries;
        if(rows.Length==0){MessageBox.Show(this,T("Noch keine Änderungen erfasst.","No changes yet."));return;}
        var dialog=new SaveFileDialog{Filter="CSV|*.csv",FileName="CLIN-UEC-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".csv"};
        if(dialog.ShowDialog(this)!=true)return;
        static string Quote(string value)
        {
            string s=value.Replace('\r',' ').Replace('\n',' ').Trim();
            if(s.Length>0&&"=+-@".Contains(s[0]))s="'"+s;
            return "\""+s.Replace("\"","\"\"")+"\"";
        }
        try
        {
            using var file=new StreamWriter(dialog.FileName,false,new UTF8Encoding(true));
            file.WriteLine("Zeit;Vorher;Nachher;Differenz;Ort;Verfolgter Auftrag (Kontext)"+(finance?";Kategorie;Notiz":""));
            foreach(var x in rows)file.WriteLine($"{x.When:O};{x.Before};{x.After};{x.Delta.ToString(CultureInfo.InvariantCulture)};{Quote(x.Location)};{Quote(x.Contract)}"+(finance?$";{Quote(Memo(x)[0])};{Quote(Memo(x)[1])}":""));
        }
        catch(Exception ex){MessageBox.Show(this,ex.Message);}
    }
}

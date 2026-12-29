using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    readonly FlightReview review=new();
    ReviewPrefs reviewOptions=new();
    Debrief? previousReport;
    int reportGeneration;
    Debrief? pendingReport;
    Action? refreshReview;
    string ReviewFile=>Path.Combine(dataDir,"flight-review-options.json");
    string ReportFile=>Path.Combine(dataDir,"last-report.json");
    void SaveReport(Debrief report,bool notify)
    {
        if(!reviewOptions.Money)report=report with{Income=null,Expenses=null};
        previousReport=report;
        if(!reviewOptions.Report)return;
        try{Atomic(ReportFile,JsonSerializer.Serialize(report));}
        catch(Exception e){Log("Nachflugbericht · "+e.Message);}
        if(notify&&!closing&&PrivateView.IsChecked!=true)
            try{tray.ShowBalloonTip(4500,"Flight Assist · Nachflugbericht","Deine Auswertung liegt im Flugbuch.",System.Windows.Forms.ToolTipIcon.Info);}catch{}
    }
    void CaptureReview(FlightSample s,double time,System.Collections.Generic.List<Announcement> calls)
    {
        if(!reviewOptions.Record)return;
        if(connection.Current?.Game?.State==Sc.Game.Telemetry.V1.GameState.FrontEnd)
        {
            if(review.End() is {} report)
            {
                var generation=++reportGeneration;
                pendingReport=report;
                Dispatcher.BeginInvoke(new Action(()=>{
                    lock(gate)
                    {
                        if(closing||generation!=reportGeneration)return;
                        pendingReport=null;
                    }
                    SaveReport(report,true);
                }));
            }
            return;
        }
        var a=review.Feed(s,time,calls);
        if(cockpit25.Train&&!rulePrivacy&&a is {Sink:not null,Horizontal:not null})
        {
            var generation=trainingGeneration;
            Dispatcher.BeginInvoke(new Action(()=>SaveLanding(a,generation)));
        }
        if(reviewOptions.Comment&&a?.Comment() is {} comment)calls.Add(comment);
    }
    TabItem ReviewPage()
    {
        var host=new StackPanel{Margin=new Thickness(10)};var tab=Page("Flugbuch",host);
        try{
            if(File.Exists(ReviewFile))reviewOptions=JsonSerializer.Deserialize<ReviewPrefs>(File.ReadAllText(ReviewFile))??new();
            if(File.Exists(ReportFile))previousReport=JsonSerializer.Deserialize<Debrief>(File.ReadAllText(ReportFile));
            if(previousReport is not {Models:not null,Flight:>=0 and <1e9})previousReport=null;
        }catch(Exception e){Log("Flugbuch · "+e.Message);}
        Preflight(host);
        var report=Section(host,"Nachflugbericht");
        var switches=Band(report);
        var saveMessage=Info23(report,"");
        void Change(ReviewPrefs next)
        {
            try{
            saveMessage.Text="";
            Atomic(ReviewFile,JsonSerializer.Serialize(next));
            lock(gate){reviewOptions=next;if(!next.Record){review.Reset();pendingReport=null;reportGeneration++;trainingGeneration++;}if(!next.Money)review.ForgetMoney();}
            refreshReview?.Invoke();
            }
            catch(Exception e)
            {
                saveMessage.Text="Speichern fehlgeschlagen · "+e.Message;
                int index=0;
                foreach(var opt in switches.Children.OfType<CheckBox>())
                    opt.IsChecked=new[]{reviewOptions.Record,reviewOptions.Comment,reviewOptions.Report,reviewOptions.Money}[index++];
            }
        }
        Option(switches,"Lokale Aufzeichnung",reviewOptions.Record,v=>Change(reviewOptions with{Record=v}));
        Option(switches,"Landung kommentieren",reviewOptions.Comment,v=>Change(reviewOptions with{Comment=v}));
        Option(switches,"Letzten Bericht speichern",reviewOptions.Report,v=>Change(reviewOptions with{Report=v}));
        Option(switches,"Finanzsummen",reviewOptions.Money,v=>Change(reviewOptions with{Money=v}));
        var current=Info23(report,"");var previous=Info23(report,"");
        bool follow=true,updating=false,playing=false;
        var act=Band(report);
        Cmd(act,"Sitzung abschließen",()=>{
            Debrief? result;lock(gate){result=review.End();if(result!=null){pendingReport=null;reportGeneration++;}}
            if(result!=null)SaveReport(result,false);refreshReview?.Invoke();
        });
        Cmd(act,"Aufzeichnung und Bericht löschen",()=>Guard25(()=>{
            if(MessageBox.Show(this,"Verlauf, letzte Auswertung und Berichtssicherung löschen?","Flugbuch",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
            lock(gate){review.Reset();pendingReport=null;reportGeneration++;}
            playing=false;follow=true;previousReport=null;refreshReview?.Invoke();
            File.Delete(ReportFile);File.Delete(ReportFile+".bak");
        }));
        var box=Section(host,"Blackbox   /   letzte zehn Minuten");
        MarkerControls(box,()=>{playing=false;follow=true;refreshReview?.Invoke();});
        var metric=Choices(box,new[]{"Radarhöhe · m","Tempo · m/s","Vertikal · m/s","Schild · %"},0,_=>refreshReview?.Invoke());
        var graph=new Canvas{Background=Brushes.Black,Height=118,ClipToBounds=true,Margin=new Thickness(5)};box.Children.Add(graph);
        var cursor=new Slider{Minimum=0,Maximum=0,Margin=new Thickness(6)};box.Children.Add(cursor);
        var detail=Info23(box,"");
        FlightPoint[] frames=Array.Empty<FlightPoint>();double playbackOrigin=0;
        var timeline=Info23(box,"");
        Info23(box,"Beim Pausieren bleibt der gewählte Ausschnitt bis zu Live oder zum Seitenwechsel im Arbeitsspeicher.");
        var playback=Band(box);var player=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(100)};
        var events=new ListBox{Height=90,Margin=new Thickness(4)};box.Children.Add(events);
        var marker=new System.Windows.Shapes.Rectangle{Width=2,Height=118,Fill=bronze};
        void Point()
        {
            if(frames.Length==0){detail.Text="Keine aktuellen Flugdaten.";return;}
            int index=(int)cursor.Value;
            var p=frames[index];
            if(p.Event=="Marke"){
                detail.Text=$"−{frames[^1].Time-p.Time:0.0} s   ·   {p.Model}   ·   Marke";
                Canvas.SetLeft(marker,graph.ActualWidth*(p.Time-frames[0].Time)/Math.Max(.1,frames[^1].Time-frames[0].Time));
                return;
            }
            detail.Text=$"−{frames[^1].Time-p.Time:0.0} s   ·   {p.Model}   ·   Radar {Approach.Value(p.Radar)} m   ·   Tempo {Approach.Value(p.Speed)} m/s   ·   Vertikal {Approach.Value(p.Vertical)} m/s   ·   Schild {Approach.Value(p.Shield)} %   ·   Fahrwerk {(p.Gear==3?"unten":p.Gear==1?"oben":"—")}   {p.Event}";
            Canvas.SetLeft(marker,graph.ActualWidth*(p.Time-frames[0].Time)/Math.Max(.1,frames[^1].Time-frames[0].Time));
        }
        cursor.ValueChanged+=(_,_)=>{if(!updating){follow=false;playing=false;Point();}};
        Cmd(playback,"▶ Wiedergabe",()=>{
            if(frames.Length==0)return;
            follow=false;if(cursor.Value>=cursor.Maximum)cursor.Value=0;
            playbackOrigin=clock.Elapsed.TotalSeconds-frames[(int)cursor.Value].Time;playing=true;
        });
        Cmd(playback,"Pause",()=>{follow=playing=false;});Cmd(playback,"Live",()=>{follow=true;playing=false;refreshReview?.Invoke();});
        player.Tick+=(_,_)=>{
            if(!playing||frames.Length==0)return;
            int i=FlightReview.PlaybackIndex(frames,(int)cursor.Value,clock.Elapsed.TotalSeconds-playbackOrigin);
            if(i==(int)cursor.Value&&i<frames.Length-1)return;
            updating=true;cursor.Value=Math.Min(i,frames.Length-1);updating=false;Point();if(i>=frames.Length-1)playing=false;
        };
        events.SelectionChanged+=(_,_)=>{if(!updating&&events.SelectedItem is ListBoxItem {Tag:int i}){playing=follow=false;cursor.Value=FlightReview.Seek(frames,i);Point();}};
        var land=Section(host,"Landungsbewertung");
        Info23(land,"Letzte Probe vor Bodenkontakt, horizontal aus Gesamt- und Vertikaltempo geschätzt. Sanft bis 2 m/s Sinken und 5 m/s horizontal, hart ab 6 m/s Sinken. Streuung der letzten fünf Sekunden, kleine Werte bedeuten gleichmäßigeres Sinken.");
        Info23(land,"Hangar Assist · Der Anteil im Tempobereich und rote Phasen beziehen sich auf das gewählte Bremsprofil. Die Messung beginnt beim Aktivieren und benötigt mindestens zwei Sekunden.");
        var approaches=Info23(land,"");
        TrainingControls(host);
        var diag=Section(host,"Ansagendiagnose   /   letzte 120 Entscheidungen");
        var log=new ListBox{Height=183,Margin=new Thickness(5)};diag.Children.Add(log);
        Cmd(diag,"Protokoll leeren",()=>{reasons.Clear();log.Items.Clear();});
        refreshReview=()=>{
            if(!tab.IsSelected)return;
            bool priv=PrivateView.IsChecked==true;
            Approach[] history;Debrief state;bool active;
            lock(gate)
            {
                review.Trim(clock.Elapsed.TotalSeconds);history=review.Landings();state=review.Snapshot();active=review.Active;
                if(follow||!reviewOptions.Record||priv)
                {
                    if(priv||!reviewOptions.Record){follow=true;playing=false;}
                    frames=priv?Array.Empty<FlightPoint>():review.Points();
                }
            }
            current.Text=priv?"Privatmodus":!reviewOptions.Record?"Aufzeichnung aus":active?"Aktuell   "+state.Summary(!reviewOptions.Money):"Keine aktive Sitzung";
            previous.Text=priv||previousReport==null?"":"Letzter Bericht   "+previousReport.Summary(!reviewOptions.Money);
            if(priv||!reviewOptions.Record){events.Items.Clear();frames=Array.Empty<FlightPoint>();}
            log.ItemsSource=priv?Array.Empty<string>():reasons.Reverse().ToArray();
            approaches.Text=priv?"":history.Length==0?"Noch keine Landung":string.Join("\n",history.Where(a=>a.Model==history[^1].Model).Reverse().Take(5).Select(x=>x.Summary()));
            updating=true;cursor.Maximum=Math.Max(0,frames.Length-1);if(follow)cursor.Value=cursor.Maximum;
            if(follow||frames.Length==0){
                events.Items.Clear();
                for(int i=frames.Length-1;i>=0&&events.Items.Count<100;i--)if(frames[i].Event!="")
                    events.Items.Add(new ListBoxItem{Content=$"−{frames[^1].Time-frames[i].Time:0.0} s   {frames[i].Event}",Tag=i});
            }
            updating=false;
            graph.Children.Clear();graph.Children.Add(marker);Point();
            var values=frames.Select(p=>metric.SelectedIndex switch{0=>p.Radar,1=>p.Speed,2=>p.Vertical,_=>p.Shield}).ToArray();
            timeline.Text="";if(!values.Any(v=>v!=null))return;
            double lo=values.Min()!.Value,hi=values.Max()!.Value;
            timeline.Text=$"Minimum {lo:0.0}   ·   Maximum {hi:0.0}   ·   Verlauf {frames[^1].Time-frames[0].Time:0} s";
            System.Windows.Shapes.Polyline? part=null;
            for(int i=0;i<values.Length;i++)
            {
                if(frames[i].Event=="Marke")continue;
                if(values[i] is not double y){part=null;continue;}
                if(part==null||frames[i].Event.Contains("Signalstart")||i>0&&frames[i].Time-frames[i-1].Time>1.5)
                {part=new(){Stroke=Brushes.Turquoise,StrokeThickness=1.6};graph.Children.Add(part);}
                part.Points.Add(new System.Windows.Point(graph.ActualWidth*(frames[i].Time-frames[0].Time)/Math.Max(.1,frames[^1].Time-frames[0].Time),110-100*(y-lo)/Math.Max(.01,hi-lo)));
            }
        };
        var tick=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};tick.Tick+=(_,_)=>refreshReview();
        void VisibilityChanged()
        {
            if(IsVisible&&tab.IsSelected){tick.Start();player.Start();refreshReview();}
            else{tick.Stop();player.Stop();playing=false;follow=true;frames=Array.Empty<FlightPoint>();}
        }
        Tabs.SelectionChanged+=(_,e)=>{if(e.OriginalSource==Tabs)VisibilityChanged();};
        IsVisibleChanged+=(_,_)=>VisibilityChanged();
        Closed+=(_,_)=>{tick.Stop();player.Stop();};
        return tab;
    }
}

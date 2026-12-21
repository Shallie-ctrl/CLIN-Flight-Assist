using System.IO;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    private string ToneFile(string id)
    {
        if(!Guid.TryParseExact(id,"N",out var key))throw new IOException("Warnton-ID");
        return Path.Combine(dataDir,"BoostTones",key.ToString("N")+".pcm");
    }
    private byte[] ReadTone(BoostStep item)
    {
        if(item.Tone!=3)return BoostAudio.Beep(item.Tone==2);
        var path=ToneFile(item.ClipId);
        if(new FileInfo(path).Length is <440 or >88200)throw new IOException("Warnton fehlt oder ungültig");
        return File.ReadAllBytes(path);
    }
    private void FillBoost(BoostStep[] steps)
    {
        BoostRows.Children.Clear();
        foreach(var step in steps.OrderBy(x=>x.Recovery).ThenByDescending(x=>x.Percent))AddBoostRow(step);
    }
    private void AddBoostRow(BoostStep step)
    {
        var row=new DockPanel{Margin=new Thickness(0,2,0,2)};
        var enabled=new CheckBox{IsChecked=step.Enabled,Width=48,Content=step.Recovery?"↑":"↓",VerticalAlignment=VerticalAlignment.Center};
        var percent=new TextBox{Text=step.Percent.ToString(),Width=55,MaxLength=3};
        var en=new TextBox{Text=step.En,MaxLength=120,ToolTip="English"};
        var de=new TextBox{Text=step.De,MaxLength=120,ToolTip="Deutsch"};
        var remove=new Button{Content="×",ToolTip=T("Entfernen","Remove")};
        var play=new Button{Content="▶",ToolTip=T("Anhören","Listen")};
        var tone=new Button{ToolTip=T("Warnton auswählen","Choose warning tone")};
        var menu=new ContextMenu();
        int choice=step.Tone;
        bool only=step.ToneOnly;
        string clipId=step.ClipId;
        void SelectTone(int n,bool solo)
        {
            choice=n;only=solo;
            string label=n switch{1=>"♪",2=>"♫",3=>"WAV/MP3",_=>T("Ton…","Tone…")};
            tone.Content=n==0?label:label+(solo?"":" + "+T("Stimme","Voice"));
        }
        SelectTone(choice,only);
        void AddTone(int n,bool solo,string title)
        {
            var entry=new MenuItem{Header=title};
            entry.Click+=async (_,_)=>{
                if(n==3)
                {
                    var dlg=new Microsoft.Win32.OpenFileDialog{Filter="WAV / MP3|*.wav;*.mp3"};
                    if(dlg.ShowDialog(this)!=true)return;
                    try
                    {
                        var data=await Task.Run(()=>ReadClip(dlg.FileName));
                        if(data.Length>88200)throw new IOException(T("Warnton maximal 2 Sekunden","Warning tone maximum 2 seconds"));
                        var id=Guid.NewGuid().ToString("N");
                        var path=ToneFile(id);
                        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                        File.WriteAllBytes(path,data);
                        clipId=id;
                    }
                    catch(Exception ex){MessageBox.Show(this,ex.Message);return;}
                }
                SelectTone(n,solo);
            };
            menu.Items.Add(entry);
        }
        AddTone(0,false,T("Nur Ansage","Voice only"));
        foreach(bool solo in new[]{false,true})
        {
            var suffix=solo?T(" · ohne Ansage"," · tone only"):T(" + Ansage"," + voice");
            AddTone(1,solo,T("Einzelton","Single beep")+suffix);
            AddTone(2,solo,T("Doppelton","Double beep")+suffix);
            AddTone(3,solo,T("Eigene WAV/MP3 …","Custom WAV/MP3 …")+suffix);
        }
        tone.Click+=(_,_)=>{menu.PlacementTarget=tone;menu.IsOpen=true;};
        DockPanel.SetDock(tone,Dock.Right);
        BoostStep Read()
        {
            if(!int.TryParse(percent.Text,out var value))value=-1;
            return new(value,enabled.IsChecked==true,en.Text.Trim(),de.Text.Trim(),step.Recovery){Tone=choice,ToneOnly=only,ClipId=choice==3?clipId:""};
        }
        row.Tag=(Func<BoostStep>)Read;
        remove.Click+=(_,_)=>BoostRows.Children.Remove(row);
        play.Click+=(_,_)=>{
            if(busy&&activeRank>0){MessageBox.Show(this,T("Ansage läuft. Danach erneut testen.","Audio busy. Try again after playback."));return;}
            if(busy)StopSpeech();
            var item=Read();
            if(BoostStep.Valid(new[]{item}))Speak(item.Call(),true,boostPreview:item);
            else MessageBox.Show(this,T("Prozent und beide Texte prüfen.","Check level and both texts."));
        };
        DockPanel.SetDock(remove,Dock.Right);DockPanel.SetDock(play,Dock.Right);
        row.Children.Add(remove);row.Children.Add(play);row.Children.Add(tone);row.Children.Add(enabled);row.Children.Add(percent);
        var texts=new System.Windows.Controls.Primitives.UniformGrid{Columns=2};
        texts.Children.Add(en);texts.Children.Add(de);row.Children.Add(texts);
        BoostRows.Children.Add(row);
    }
    private BoostStep[] ReadBoost()=>BoostRows.Children.Cast<DockPanel>().Select(r=>((Func<BoostStep>)r.Tag)()).ToArray();
    private void AddBoost(object sender,RoutedEventArgs e)
    {
        bool recovery=sender==NewRecovery;
        if(recovery&&ReadBoost().Any(x=>x.Recovery)){MessageBox.Show(this,T("Die Ladestufe ist schon vorhanden.","Recovery level already exists."));return;}
        AddBoostRow(recovery?BoostStep.Defaults().Last() with {Enabled=true}:new BoostStep(15,true,"Boost low","Boost niedrig"));
    }
}

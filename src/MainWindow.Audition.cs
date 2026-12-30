using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
namespace Clin.FlightAssist;
public partial class MainWindow
{
    private int auditionRun;
    private void Auditions(Panel host,Func<VoiceStudio> read,Action<VoiceStudio> load)
    {
        bool usePicked=false;
        Option(host,"In „Stimme“ ausgewähltes Piper-Modell testen, ohne es zu aktivieren",false,x=>usePicked=x);
        var list=Choices(host,Audition.Set.Select(a=>a.En+"   /   "+a.De).ToArray(),0,_=>{});
        var row=new WrapPanel();host.Children.Add(row);
        async void Play(bool plain,bool all)
        {
            if(busy){studioNote.Text="Audio läuft bereits";return;}
            int run=++auditionRun;
            try
            {
                var mix=plain?new VoiceStudio():read();
                var picked=usePicked?Choice:null;
                if(usePicked&&(picked==null||picked.Source=="")){studioNote.Text="Erst unter Stimme ein installiertes Modell wählen.";return;}
                var sample=picked==null?null:VoiceCache(mix.Tempo((int)RateBox.Value,0),picked.Id);
                bool de=sample?.German??prefs.German;
                int first=all?0:list.SelectedIndex;
                for(int i=first;i<(all?Audition.Set.Length:first+1);i++)
                {
                    if(run!=auditionRun||closing||busy||(sample==null?prefs.German!=de:picked!=Choice))return;
                    var item=Audition.Set[i];list.SelectedIndex=i;
                    var a=item.IsWelcome?PreviewGreeting(Greeting.First,sample!=null):new Announcement("audition",item.En,item.De,0);
                    if(!item.IsWelcome)mix.Edits[VoiceStudio.Id(a.Key,de)]=new SpeechEdit(Ipa:de?item.GermanPhones:item.EnglishPhones);
                    Speak(a,true,sample,trial:mix);
                    int token=serial;
                    while(run==auditionRun&&!closing&&busy&&token==serial)await Task.Delay(80);
                    if(run!=auditionRun||closing||serial!=token+1||busy)return;
                    await Task.Delay(450);
                }
            }catch(Exception e){studioNote.Text=e.Message;}
        }
        Cmd(row,"Original",()=>Play(true,false));
        Cmd(row,"Mit Profil",()=>Play(false,false));
        Cmd(row,"Alle 8 abspielen",()=>Play(false,true));
        Cmd(row,"Stopp",()=>{auditionRun++;if(busy&&!liveAudio&&(speakingKey=="audition"||speakingKey==Greeting.First))StopSpeech();});
        var bank=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        var path=Path.Combine(dataDir,"sound-presets.json");
        var area=new StackPanel();
        host.Children.Add(new Expander{Foreground=ivory,Margin=new Thickness(14,7,6,7),Header="Eigene Klangprofile · Effekte, Aussprache und Wörterbuch",Content=area});
        var pick=new ComboBox{Margin=new Thickness(3)};area.Children.Add(pick);
        var name=new TextBox{MaxLength=60,Margin=new Thickness(3)};area.Children.Add(name);
        pick.SelectionChanged+=(_,_)=>{if(pick.SelectedItem is string key)name.Text=key;};
        try
        {
            if(File.Exists(path))foreach(var pair in JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText(path))!)
                bank.Add(pair.Key,VoiceStudio.Parse(pair.Value).Json());
        }catch(Exception e){area.Children.Add(LabelOps("Lesefehler · "+e.Message));return;}
        void Refresh(string? key){pick.ItemsSource=bank.Keys.OrderBy(x=>x).ToArray();pick.SelectedItem=key;}
        Refresh(bank.Keys.FirstOrDefault());
        var actions=new WrapPanel();area.Children.Add(actions);
        void Change(string mode)
        {
            try
            {
                var next=new Dictionary<string,string>(bank,StringComparer.OrdinalIgnoreCase);
                string key=name.Text.Trim();
                if(mode!="delete"&&(key.Length==0||VoiceStudio.Profiles.Contains(key,StringComparer.OrdinalIgnoreCase)))
                    throw new InvalidDataException("Eigenen Namen wählen");
                if(mode=="save")next.Add(key,read().Json());
                else
                {
                    if(pick.SelectedItem is not string old)return;
                    if(mode=="load"){load(VoiceStudio.Parse(bank[old]));studioNote.Text="Entwurf geladen · zum Aktivieren speichern";return;}
                    if(mode=="delete"&&MessageBox.Show(this,old+" löschen?","Flight Assist",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
                    if(mode!="duplicate")next.Remove(old);
                    if(mode=="rename")next.Add(key,bank[old]);
                    if(mode=="duplicate")next.Add(key,bank[old]);
                    if(mode=="replace"){key=old;next.Add(old,read().Json());}
                }
                Atomic(path,JsonSerializer.Serialize(next));bank=next;Refresh(mode=="delete"?null:key);
                studioNote.Text="Profilbibliothek gespeichert";
            }catch(Exception e){studioNote.Text=e.Message;}
        }
        Cmd(actions,"Als Entwurf laden",()=>Change("load"));
        Cmd(actions,"Speichern unter",()=>Change("save"));
        Cmd(actions,"Auswahl aktualisieren",()=>Change("replace"));
        Cmd(actions,"Duplizieren",()=>Change("duplicate"));
        Cmd(actions,"Umbenennen",()=>Change("rename"));
        Cmd(actions,"Löschen",()=>Change("delete"));
    }
}

using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Clin.FlightAssist;
public partial class MainWindow
{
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
        BoostStep Read()
        {
            if(!int.TryParse(percent.Text,out var value))value=-1;
            return new(value,enabled.IsChecked==true,en.Text.Trim(),de.Text.Trim(),step.Recovery);
        }
        row.Tag=(Func<BoostStep>)Read;
        remove.Click+=(_,_)=>BoostRows.Children.Remove(row);
        play.Click+=(_,_)=>{
            if(busy)return;
            var item=Read();
            if(BoostStep.Valid(new[]{item}))Speak(item.Call(),true);
            else MessageBox.Show(this,T("Prozent und beide Texte prüfen.","Check level and both texts."));
        };
        DockPanel.SetDock(remove,Dock.Right);DockPanel.SetDock(play,Dock.Right);
        row.Children.Add(remove);row.Children.Add(play);row.Children.Add(enabled);row.Children.Add(percent);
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

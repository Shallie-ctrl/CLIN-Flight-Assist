using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
namespace Clin.FlightAssist;
public partial class MainWindow
{
    private Dictionary<ScreenPanel,(double X,double Y)>? groupStart;
    private void StartGroupMove(ScreenPanel source)
    {
        groupStart=null;
        if(!Editable(source)||string.IsNullOrWhiteSpace(source.Config.Group))return;
        groupStart=AllWidgets.Where(p=>p.Config.Group==source.Config.Group&&p.Float?.IsVisible==true&&Editable(p))
            .ToDictionary(p=>p,p=>(p.Float!.Left,p.Float!.Top));
    }
    private void FinishGroupMove(ScreenPanel source)
    {
        var before=groupStart;groupStart=null;
        if(before==null||!before.TryGetValue(source,out var start)||source.Float==null)return;
        var dx=source.Float.Left-start.X;var dy=source.Float.Top-start.Y;
        foreach(var (panel,pos) in before)
        {
            if(panel==source||panel.Float is not Window w||!Editable(panel))continue;
            w.Left=pos.X+dx;w.Top=pos.Y+dy;
        }
    }
    private void GroupEditor(Panel host,ScreenPanel p)
    {
        var row=new WrapPanel();host.Children.Add(row);
        var name=new TextBox{Text=p.Config.Group,MaxLength=36,Width=140,Margin=new Thickness(4)};
        row.Children.Add(LabelOps("Gruppe"));row.Children.Add(name);
        Cmd(row,"Zuordnen",()=>{p.Config.Group=name.Text.Trim();SavePanels();BuildWidgets();});
        Cmd(row,"Lösen",()=>{p.Config.Group="";SavePanels();BuildWidgets();});
    }
    private void GroupActions(Panel host)
    {
        foreach(var group in AllWidgets.Where(p=>!string.IsNullOrWhiteSpace(p.Config.Group)).GroupBy(p=>p.Config.Group))
        {
            var row=new WrapPanel();host.Children.Add(row);
            row.Children.Add(LabelOps(group.Key+" · "+group.Count()+" Anzeigen"));
            Cmd(row,"Zeigen",()=>{foreach(var p in group)SwitchWidget(p,true,false);SavePanels();BuildWidgets();});
            Cmd(row,"Ausblenden",()=>{foreach(var p in group)SwitchWidget(p,false,false);SavePanels();BuildWidgets();});
            Cmd(row,"Gruppe auflösen",()=>{foreach(var p in group)p.Config.Group="";SavePanels();BuildWidgets();});
        }
    }
}

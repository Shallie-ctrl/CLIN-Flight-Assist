using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
namespace Clin.FlightAssist;
public partial class MainWindow
{
    private readonly System.Windows.Forms.ToolStripMenuItem widgetMenu=new("Widgets ein / aus");
    private Viewbox? overview;
    private System.Windows.Forms.ToolStripMenuItem WidgetTray()
    {
        var list=new System.Windows.Forms.ToolStripMenuItem("Einzelne Widgets");
        var assist=new System.Windows.Forms.ToolStripMenuItem("Hover Assist");
        assist.Click+=(_,_)=>Dispatcher.BeginInvoke(new Action(()=>EnableHover(!hover.Enabled)));
        list.DropDownItems.Add(assist);
        list.DropDownOpening+=(_,_)=>assist.Checked=hover.Enabled;
        foreach(var p in AllWidgets.OrderBy(x=>x.Config.Name))
        {
            var entry=new System.Windows.Forms.ToolStripMenuItem(p.Config.Name);
            entry.Click+=(_,_)=>Dispatcher.BeginInvoke(new Action(()=>SwitchWidget(p,p.Config.Style==0)));
            list.DropDownItems.Add(entry);
            list.DropDownOpening+=(_,_)=>entry.Checked=p.Config.Style>0;
        }
        return list;
    }
    private Dictionary<int,HudLook> CaptureHud()=>HudItems().ToDictionary(x=>x.Key,x=>Snapshot(x.Value.Config));
    private Dictionary<int,HudLook> DefaultLayout(int[] selection)
    {
        var result=new Dictionary<int,HudLook>();
        foreach(var (id,p) in HudItems())
        {
            int index=Array.IndexOf(selection,id);
            int slot=index<0?id-1:index;
            result[id]=Snapshot(new PanelOptions{Style=index<0?0:1,X=40+280*(slot/7),Y=48+92*(slot%7)});
        }
        return result;
    }
    private void PrepareHuds()
    {
        hideAll=workspace.WidgetsOff;widgetMenu.Checked=!hideAll;
        if(libraryBlocked)return;
        try
        {
            if(workspace.Active=="")
                EditWorkspace(w=>{
                    w.Active=w.FreeName("Bisherige Auswahl");
                    w.Layouts.Add(w.Active,CaptureHud());
                    foreach(var preset in HudRules.Layouts)w.Layouts.TryAdd(preset.Key,DefaultLayout(preset.Value));
                });
            else RecallLayout(workspace.Active,true);
        }
        catch(Exception ex){libraryBlocked=true;Log("HUD · "+ex.Message);}
    }
    private void SaveActiveHud()
    {
        if(libraryBlocked||workspace.Active=="")return;
        var current=CaptureHud();
        var last=workspace.Layouts[workspace.Active];
        if(current.Any(x=>last[x.Key]!=x.Value)||savedActive!=workspace.Active)
        {
            EditWorkspace(w=>w.Layouts[w.Active]=current);
            savedActive=workspace.Active;
        }
        DrawOverview();
    }
    private string savedActive="";
    private void SetWidgets(bool enabled)
    {
        hideAll=!enabled;widgetMenu.Checked=enabled;
        if(!enabled)foreach(var p in AllWidgets){p.Preview=false;p.Float?.Hide();}
        try{EditWorkspace(w=>w.WidgetsOff=hideAll);}catch(Exception e){Log("Widgets · "+e.Message);}
        BuildWidgets();
    }
    private void SwitchWidget(ScreenPanel p,bool enabled,bool refresh=true)
    {
        var c=p.Config;
        if(c.Style>0)c.LastStyle=c.Style;
        c.Style=WidgetSwitch.Style(enabled,c.LastStyle);
        p.Hidden=p.Preview=p.WasFlying=false;p.Manual=enabled&&p==panels[0];
        if(!enabled)p.Float?.Hide();
        if(refresh){SavePanels();BuildWidgets();}
    }
    private void InstrumentsEditor(Panel host)
    {
        var area=Section(host,"Instrumente   /   "+workspace.Active);
        area.Children.Add(LabelOps("Häkchen schalten Instrumente ein und aus. Ereignisanzeigen erscheinen bei Bedarf. Zum Einstellen den Namen rechts neben dem Häkchen anklicken."));
        var list=new WrapPanel();area.Children.Add(list);
        foreach(var (id,p) in HudItems().OrderBy(x=>x.Key))
        {
            if(id==3)
            {
                var cell=new DockPanel{Width=195};list.Children.Add(cell);
                var enabled=new CheckBox{IsChecked=hover.Enabled,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(5),ToolTip="Hover Assist"};
                System.Windows.Automation.AutomationProperties.SetName(enabled,"Hover Assist");
                enabled.Click+=(_,_)=>EnableHover(enabled.IsChecked==true);
                cell.Children.Add(enabled);
                var open=Cmd(cell,"Hover Assist",OpenHover);
                open.Padding=new Thickness(3,5,3,5);
                open.Background=charcoal;
                open.ToolTip="Hover Assist konfigurieren";
            }
            var row=new DockPanel{Width=195};
            list.Children.Add(row);
            var check=new CheckBox{IsChecked=p.Config.Style>0,VerticalAlignment=VerticalAlignment.Center,ToolTip=p.Config.Name,Margin=new Thickness(5)};
            System.Windows.Automation.AutomationProperties.SetName(check,p.Config.Name);
            check.Click+=(_,_)=>SwitchWidget(p,check.IsChecked==true);
            row.Children.Add(check);
            var button=Cmd(row,p.Config.Name,()=>{
                if(hud.ContainsKey(id)){hudChoice=id;BuildWidgets();}
                if(widgetSections.TryGetValue(p,out var target))
                    Dispatcher.BeginInvoke(new Action(()=>target.BringIntoView()));
            });
            button.Content=new TextBlock{Text=p.Config.Name,TextTrimming=TextTrimming.CharacterEllipsis,MaxWidth=145};
            button.Padding=new Thickness(3,5,3,5);
            button.Background=id==hudChoice?bronze:charcoal;
            button.ToolTip=p.Config.Name+" konfigurieren";
        }
        area.Children.Add(LabelOps("Gesamtvorschau · Positionen und Darstellung, ohne Live-Daten"));
        overview=new Viewbox{Height=210,Stretch=Stretch.Uniform};
        area.Children.Add(new Border{Background=new SolidColorBrush(Color.FromRgb(10,17,23)),Child=overview,Padding=new Thickness(8)});
        DrawOverview();
    }
    private readonly Dictionary<ScreenPanel,StackPanel> widgetSections=new();
    private void DrawOverview()
    {
        if(overview==null)return;
        var canvas=new Canvas();
        var screen=SystemParameters.WorkArea;
        double x=screen.Left,y=screen.Top,right=screen.Right,bottom=screen.Bottom;
        var items=AllWidgets.Append(hoverPanel).Where(p=>p.Config.Style>0).Select(p=>p.Config).ToArray();
        foreach(var c in items){x=Math.Min(x,c.X);y=Math.Min(y,c.Y);}
        foreach(var c in items)
        {
            var label=new TextBlock{FontSize=21,Text=(c.Symbol?"◈ ":"")+(c.Heading?c.Name:"—")+(c.Style==2?"\n—":"")};
            var card=new Border{ToolTip=c.Name,Child=label,BorderBrush=bronze,Padding=new Thickness(14,8,14,8)};
            Decorate(c,card,label,false);
            card.Measure(new Size(double.PositiveInfinity,double.PositiveInfinity));
            Canvas.SetLeft(card,c.X-x);Canvas.SetTop(card,c.Y-y);canvas.Children.Add(card);
            right=Math.Max(right,c.X+card.DesiredSize.Width);bottom=Math.Max(bottom,c.Y+card.DesiredSize.Height);
        }
        canvas.Width=right-x;canvas.Height=bottom-y;
        overview.Child=items.Length==0?new TextBlock{Text="Keine Instrumente ausgewählt",Foreground=ivory,Margin=new Thickness(30)}:canvas;
    }
}

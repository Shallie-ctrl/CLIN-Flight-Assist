using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    private readonly List<Action<string>> filters=new();
    private void ClearSearch(object sender,RoutedEventArgs e)=>SearchCue.Clear();
    private void FilterCues(object sender,TextChangedEventArgs e)=>RunSearch();
    private void RunSearch()
    {
        if(Matches==null||CuePanel==null)return;
        var term=SearchCue.Text.Trim();
        foreach(var filter in filters)filter(term);
        int count=0;
        foreach(Expander exp in CuePanel.Children)
        {
            int n=((StackPanel)exp.Content).Children.OfType<StackPanel>().Count(row=>row.Visibility==Visibility.Visible);
            count+=n;
            exp.Visibility=n>0?Visibility.Visible:Visibility.Collapsed;
            exp.IsExpanded=term.Length>0||exp.Header.ToString()=="Quantum";
        }
        Matches.Text=count+" / "+filters.Count;
    }
    private void ReloadEditors()
    {
        FoldBox.IsChecked=custom.Fold;LoadFleet();LoadModels();cards.Clear();Tiles.Children.Clear();
        FleetProfile.ItemsSource=new[]{T("Automatisch","Automatic")}.Concat(Personal.Names.Select(Label)).ToArray();
        FleetProfile.SelectedIndex=0;
        FleetItems.ItemsSource=custom.Ships.Keys.Union(prefs.Offsets.Keys).OrderBy(x=>x).ToArray();
        ListItems.ItemsSource=custom.Lists.Keys.OrderBy(x=>x).ToArray();
        ListKey.Clear();Steps.Clear();FleetKey.Clear();FleetOffset.Text="0";
        ListStop(this,new RoutedEventArgs());
    }
    private void SetFleet(string key)
    {
        FleetKey.Text=key;
        FleetProfile.SelectedIndex=Array.IndexOf(Personal.Names,custom.Ships.GetValueOrDefault(key,""))+1;
        FleetOffset.Text=Format(prefs.Offsets.GetValueOrDefault(key));
    }
    private void FleetPick(object sender,SelectionChangedEventArgs e)
    {if(FleetItems.SelectedItem is string key)SetFleet(key);}
    private void TakeShip(object sender,RoutedEventArgs e)
    {
        if(!demo&&shipClass.Length>0)SetFleet(shipClass);
        else MessageBox.Show(this,Translate("Kein Schiff erkannt"));
    }
    private void FleetSave(object sender,RoutedEventArgs e)=>ChangeFleet(false);
    private void FleetDelete(object sender,RoutedEventArgs e)=>ChangeFleet(true);
    private bool ConfirmDelete(string key)=>MessageBox.Show(this,key+" · "+T("Wirklich löschen?","Delete?"),"Flight Assist",MessageBoxButton.YesNo)==MessageBoxResult.Yes;
    private void ChangeFleet(bool remove)
    {
        string key=FleetKey.Text.Trim();
        if(key.Length==0||key=="*"||key=="DEMO_Galaxy"){MessageBox.Show(this,T("Schiffsklasse angeben.","Enter ship class."));return;}
        if(remove&&!ConfirmDelete(key))return;
        try
        {
            var value=remove?0:Number(FleetOffset,0,500,"Offset");
            lock(gate)
            {
                if(remove)prefs.Offsets.Remove(key);else prefs.Offsets[key]=value;
                if(remove||FleetProfile.SelectedIndex<1)custom.Ships.Remove(key);
                else custom.Ships[key]=Personal.Names[FleetProfile.SelectedIndex-1];
                ResetRules();
            }
            if(key==shipClass){OffsetBox.Text=Format(value);ShipMap.SelectedIndex=remove?0:FleetProfile.SelectedIndex;}
            Persist();
            FleetItems.ItemsSource=custom.Ships.Keys.Union(prefs.Offsets.Keys).OrderBy(x=>x).ToArray();
            if(remove)SetFleet("");else FleetItems.SelectedItem=key;
            if(remove||!catalog.Any(v=>v.Key==key))LoadFleet();
            CatalogNote.Text=remove?T("Profil zurückgesetzt","Profile reset"):T("Profil gespeichert · ","Profile saved · ")+key;
        }
        catch(Exception ex){MessageBox.Show(this,ex.Message);}
    }
    private string[] running=Array.Empty<string>();
    private int stepIndex;
    private void ListPick(object sender,SelectionChangedEventArgs e)
    {
        if(ListItems.SelectedItem is not string key)return;
        ListStop(sender,e);ListKey.Text=key;Steps.Text=custom.Lists[key];
    }
    private void ListSave(object sender,RoutedEventArgs e)
    {
        string key=ListKey.Text.Trim();
        if(key.Length==0||!Personal.ValidList(Steps.Text)||(!custom.Lists.ContainsKey(key)&&custom.Lists.Count>=32))
        {MessageBox.Show(this,T("Name und Schritte prüfen. Maximal 32 Listen, 160 Zeichen je Schritt.","Check name and steps. Up to 32 lists, 160 characters per step."));return;}
        custom.Lists[key]=Steps.Text.Trim();PersistSafe();
        ListItems.ItemsSource=custom.Lists.Keys.OrderBy(x=>x).ToArray();ListItems.SelectedItem=key;
    }
    private void ListDelete(object sender,RoutedEventArgs e)
    {
        string key=ListKey.Text.Trim();
        if(!custom.Lists.ContainsKey(key)||!ConfirmDelete(key))return;
        ListStop(sender,e);custom.Lists.Remove(key);PersistSafe();
        ListItems.ItemsSource=custom.Lists.Keys.OrderBy(x=>x).ToArray();Steps.Clear();ListKey.Clear();
    }
    private int listSerial=-1;
    private void ListStop(object sender,RoutedEventArgs e)
    {
        if(signalKey=="manual")StopSignal();
        if(listSerial==serial)StopSpeech();
        running=Array.Empty<string>();ProgressLabel.Text="";
    }
    private void ListStart(object sender,RoutedEventArgs e)
    {
        if(!Personal.ValidList(Steps.Text)){MessageBox.Show(this,T("Schritte prüfen (1–160 Zeichen).","Check steps (1–160 characters)."));return;}
        running=Personal.SplitSteps(Steps.Text);stepIndex=0;ListRepeat(sender,e);
    }
    private void ListNext(object sender,RoutedEventArgs e)
    {
        if(running.Length==0)return;
        if(++stepIndex<running.Length)ListRepeat(sender,e);
        else {ListStop(sender,e);ProgressLabel.Text=T("Abgeschlossen","Completed");}
    }
    private void ListRepeat(object sender,RoutedEventArgs e)
    {
        if(running.Length==0)return;
        var line=running[stepIndex];ProgressLabel.Text=$"{stepIndex+1} / {running.Length}   ·   {line}";
        if(signalKey=="manual")StopSignal();
        if(listSerial==serial)StopSpeech();
        if(!busy&&prefs.Enabled){Speak(new("manual",line,line,0),true);listSerial=serial;}
    }
}

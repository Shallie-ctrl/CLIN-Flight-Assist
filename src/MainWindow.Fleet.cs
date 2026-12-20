using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    private string CatalogPath=>Path.Combine(dataDir,"vehicles.json");
    private Vessel[] catalog=Array.Empty<Vessel>();
    private Vessel[] shown=Array.Empty<Vessel>();
    private Vessel? SelectedVessel {get{int n=ShipResults.SelectedIndex;return n>=0&&n<shown.Length?shown[n]:null;}}
    private void LoadFleet()
    {
        var list=Catalog.Base().ToList();
        try
        {
            if(File.Exists(CatalogPath))
            {
                var update=JsonSerializer.Deserialize<Vessel[]>(File.ReadAllText(CatalogPath))!;
                var names=update.Select(x=>Catalog.Norm(x.Name)).ToHashSet();
                list.RemoveAll(x=>names.Contains(Catalog.Norm(x.Name))&&!custom.Fleet.Contains(x.Key)&&!custom.Favorites.Contains(x.Key)&&!prefs.Plans.ContainsKey(x.Key)&&!prefs.Offsets.ContainsKey(x.Key));
                list.InsertRange(0,update);
            }
        }
        catch{CatalogNote.Text=T("Offline-Katalog aktiv.","Offline catalog active.");}
        foreach(var k in prefs.Offsets.Keys.Union(custom.Ships.Keys).Union(custom.Fleet).Union(custom.Favorites))
            if(!list.Any(v=>v.Key==k))list.Add(new(T("Eigene","Custom"),k,k));
        catalog=list.DistinctBy(x=>x.Key).OrderBy(x=>x.Maker).ThenBy(x=>x.Name).ToArray();
        SetScope(availableShip);
        Maker.ItemsSource=new[]{T("Alle Hersteller","All manufacturers")}.Concat(catalog.Select(x=>x.Maker).Distinct()).ToArray();Maker.SelectedIndex=0;
        FilterFleet(this,new RoutedEventArgs());
    }
    private void FilterFleet(object sender,RoutedEventArgs e)
    {
        if(ShipResults==null||CatalogCount==null)return;
        var term=Catalog.Norm(ShipQuery.Text);
        shown=catalog.Where(x=>(Maker.SelectedIndex<1||x.Maker==Maker.SelectedItem as string)
            &&(StarsOnly.IsChecked!=true||custom.Favorites.Contains(x.Key))&&(MyOnly.IsChecked!=true||custom.Fleet.Contains(x.Key))
            &&Catalog.Norm(x.Maker+x.Name+x.Key).Contains(term)).ToArray();
        ShipResults.ItemsSource=shown.Select(x=>(custom.Favorites.Contains(x.Key)?"★   ":"      ")+x+(custom.Fleet.Contains(x.Key)?"   • "+T("Flotte","Fleet"):"")).ToArray();
        CatalogCount.Text=shown.Length+" / "+catalog.Length;
    }
    private void ChooseShip(object sender,SelectionChangedEventArgs e)
    {
        if(SelectedVessel is not Vessel v)return;
        SetFleet(v.Key);CatalogNote.Text=v.Name+(v.Key.StartsWith("@")?T(" · Offline-Profil. Bei abweichendem Namen mit Live-Klasse verknüpfen."," · Local profile. Link live class if name differs."):" · "+v.Key);
    }
    private void StarShip(object sender,RoutedEventArgs e)=>ToggleShip(custom.Favorites);
    private void OwnShip(object sender,RoutedEventArgs e)=>ToggleShip(custom.Fleet);
    private void ToggleShip(HashSet<string> set)
    {
        if(SelectedVessel is not Vessel v)return;
        if(!set.Add(v.Key))set.Remove(v.Key);
        PersistSafe();FilterFleet(this,new RoutedEventArgs());ShipResults.SelectedIndex=Array.IndexOf(shown,v);
    }
    private (int Profile,string Offset)? copied;
    private void CopyShip(object sender,RoutedEventArgs e)
    {copied=(FleetProfile.SelectedIndex,FleetOffset.Text);CatalogNote.Text=T("Profil und Offset kopiert.","Profile and offset copied.");}
    private void PasteShip(object sender,RoutedEventArgs e)
    {if(copied is {} c){FleetProfile.SelectedIndex=c.Profile;FleetOffset.Text=c.Offset;CatalogNote.Text=T("Zum Übernehmen speichern.","Save to apply.");}}
    private void LinkClass(object sender,RoutedEventArgs e)
    {
        if(demo||shipClass.Length==0){MessageBox.Show(this,Translate("Kein Schiff erkannt"));return;}
        FleetKey.Text=connection.Current?.Vehicle?.State?.ClassName??shipClass;CatalogNote.Text=T("Klasse übernommen. Profil speichern.","Class linked. Save profile.");
    }
    private static readonly Dictionary<string,string> seedLabels=Catalog.Base().ToDictionary(x=>x.Key,x=>Catalog.Norm(x.Maker+x.Name));
    private string ResolveShip(FlightSample frame)
    {
        string id=frame.ShipClass;
        if(id.Length==0||prefs.Offsets.ContainsKey(id)||prefs.Plans.ContainsKey(id)||custom.Ships.ContainsKey(id))return id;
        var label=Catalog.Norm(frame.Ship);var code=Catalog.Norm(id);
        foreach(var key in prefs.Offsets.Keys.Union(prefs.Plans.Keys))
        {
            if(!key.StartsWith("@")||!key.Contains('_'))continue;
            var model=key[(key.IndexOf('_')+1)..];
            if(Catalog.Norm(key)==code||label==model||label==Catalog.Norm(key)||seedLabels.GetValueOrDefault(key)==label)return key;
        }
        return id;
    }
    private async void UpdateShips(object sender,RoutedEventArgs e)
    {
        var button=(Button)sender;button.IsEnabled=false;
        try
        {
            using var http=new HttpClient{Timeout=TimeSpan.FromSeconds(45),MaxResponseContentBufferSize=64000000};
            http.DefaultRequestHeaders.UserAgent.ParseAdd("CLIN-Flight-Assist/0.5.10");
            var list=new Dictionary<string,Vessel>();
            for(int page=1;page<=100;page++)
            {
                CatalogNote.Text=T("Wiki-Katalog · Seite ","Wiki catalog · page ")+page;
                using var doc=JsonDocument.Parse(await http.GetByteArrayAsync("https://api.star-citizen.wiki/api/vehicles?page="+page,audioLife.Token));
                var root=doc.RootElement;int before=list.Count;
                foreach(var x in Catalog.Read(root))list[x.Key]=x;
                if(root.TryGetProperty("links",out var links)&&links.ValueKind==JsonValueKind.Object&&links.TryGetProperty("next",out var next))
                {if(next.ValueKind==JsonValueKind.Null)break;}
                else if(root.TryGetProperty("meta",out var meta)&&meta.TryGetProperty("last_page",out var last))
                {if(page>=last.GetInt32())break;}
                else if(root.GetProperty("data").GetArrayLength()==0)break;
                if(list.Count==before||page==100)throw new InvalidDataException();
            }
            if(list.Count<100)throw new InvalidDataException();
            Directory.CreateDirectory(dataDir);File.WriteAllText(CatalogPath+".tmp",JsonSerializer.Serialize(list.Values));File.Move(CatalogPath+".tmp",CatalogPath,true);
            LoadFleet();CatalogNote.Text=list.Count+T(" Klassen aktualisiert · Star Citizen Wiki"," classes updated · Star Citizen Wiki");
        }
        catch{CatalogNote.Text=T("Abruf fehlgeschlagen. Bisheriger Katalog bleibt erhalten.","Update failed. Previous catalog retained.");}
        finally{button.IsEnabled=true;}
    }
    private void StepChanged(object sender,TextChangedEventArgs e)
    {if(StepList!=null)StepList.ItemsSource=Personal.SplitSteps(Steps.Text);}
    private void PickStep(object sender,SelectionChangedEventArgs e)
    {if(StepList.SelectedItem is string line)StepDraft.Text=line;}
    private void AddStep(object s,RoutedEventArgs e)=>ModifyStep(2);
    private void EditStep(object s,RoutedEventArgs e)=>ModifyStep(0);
    private void DropStep(object s,RoutedEventArgs e)=>ModifyStep(3);
    private void UpStep(object s,RoutedEventArgs e)=>ModifyStep(-1);
    private void DownStep(object s,RoutedEventArgs e)=>ModifyStep(1);
    private void NewList(object s,RoutedEventArgs e){ListStop(s,e);ListItems.SelectedIndex=-1;ListKey.Clear();Steps.Clear();StepDraft.Clear();}
    private void ModifyStep(int op)
    {
        var items=Personal.SplitSteps(Steps.Text).ToList();var n=StepList.SelectedIndex;string v=StepDraft.Text.Trim();
        if((op==2||op==0)&&v.Length==0)return;
        if(op==2){items.Add(v);n=items.Count-1;}
        else if(n<0)return;
        else if(op==0)items[n]=v;
        else if(op==3)items.RemoveAt(n);
        else if(n+op>=0&&n+op<items.Count){(items[n],items[n+op])=(items[n+op],items[n]);n+=op;}
        var value=string.Join(Environment.NewLine,items);
        if(value.Length>4000){MessageBox.Show(this,"Max. 4000");return;}
        Steps.Text=value;StepList.SelectedIndex=Math.Min(n,items.Count-1);
        if(op==2||op==3)StepDraft.Clear();
    }
}

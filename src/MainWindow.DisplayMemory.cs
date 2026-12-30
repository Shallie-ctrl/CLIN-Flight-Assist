using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Clin.FlightAssist;

public partial class MainWindow
{
    readonly DisplayStartup lanStartup=new();
    bool blockSavedControls;

    async Task ArmNetwork()
    {
        lanStartup.Arm(displaysOn,displayPrefs.StartNetwork,displayPrefs.Address);
        await TryAutoNetwork();
    }

    async Task TryAutoNetwork()
    {
        long now=Environment.TickCount64;
        if(!lanStartup.Due(now)||closing||!displaysOn||displayBusy||displayServer!=null||displayAccess==null)return;
        RefreshAddresses();
        if(lanStartup.Ready(now,displayAddress.Items.Cast<string>())&&displayAddress.SelectedItem as string==displayPrefs.Address)
            await ToggleNetwork();
        else displayNote.Text=T("Warte auf gespeicherte Heimnetz-IP · ","Waiting for saved LAN IP · ")+displayPrefs.Address;
    }

    void SetDeviceControl(string id,bool pips,bool on)
    {
        if(pips)pipPad.Permit(id,on);
        else if(on)allowedDecks.Add(id);
        else{allowedDecks.Remove(id);deck.Revoke(id);}
    }

    void ControlSaveError(Exception ex,bool revoking=false)
    {
        blockSavedControls=true;
        ClearLiveControls();
        deckResult.Text=displayNote.Text=revoking
            ?T("Zugriff konnte nicht dauerhaft entzogen werden. Heimnetz auslassen und Entzug erneut versuchen. ",
               "Revocation could not be saved. Leave LAN off and retry revocation. ")+ex.Message
            :T("Steuerung gesperrt. Speichern fehlgeschlagen! Vor Neustart „Alle sperren“ erneut versuchen. ",
            "Controls locked. Save failed! Retry lock all before restarting. ")+ex.Message;
        Devices(true);
    }

    void DeviceOptions(StackPanel group,PairedDisplay d)
    {
        if(displayAccess==null)return;
        bool Save(Func<PairedDisplay,PairedDisplay> change,Action? apply=null)
        {
            try
            {
                displayAccess.Configure(d.Id,change);
                apply?.Invoke();
                Devices(true);return true;
            }
            catch(Exception ex){ControlSaveError(ex);return false;}
        }
        void Permission(Panel panel,string title,bool pips,bool remember)
        {
            var active=pips?pipPad.Permitted(d.Id):allowedDecks.Contains(d.Id);
            var saved=pips?d.RememberPips:d.RememberDeck;
            DisplayOption(panel,title,remember?saved:active,on=>Save(x=>
                !remember&&on ? x : (pips ? x with{RememberPips=on} : x with{RememberDeck=on}),()=>{
                    SetDeviceControl(d.Id,pips,on);
                    deckResult.Text=d.Name+" · "+title+(on?" ✓":" –");
                }));
        }
        var options=new WrapPanel();
        group.Children.Add(options);
        DisplayOption(options,T("Vertrauenswürdiges Gerät merken","Remember trusted device"),d.Trusted,on=>
            Save(x=>x with{Trusted=on},()=>{
                if(!on){SetDeviceControl(d.Id,false,false);SetDeviceControl(d.Id,true,false);}
            }));
        DisplayOption(options,T("Automatisch wiederverbinden","Reconnect automatically"),d.Reconnect,on=>Save(x=>x with{Reconnect=on}));
        DisplayOption(options,T("Letzte Ansicht wiederherstellen","Restore last view"),d.RestoreView,on=>Save(x=>x with{RestoreView=on}));
        var controls=new WrapPanel{IsEnabled=!blockSavedControls};
        group.Children.Add(controls);
        Permission(controls,T("Steuerung","Control Deck"),false,false);
        Permission(controls,T("Pips im Spiel","In-game pips"),true,false);
        var saved=new WrapPanel{IsEnabled=d.Trusted};
        controls.Children.Add(saved);
        Permission(saved,T("Control Deck merken","Remember Control Deck"),false,true);
        Permission(saved,T("Pips dauerhaft erlauben","Remember pip permission"),true,true);
    }
}

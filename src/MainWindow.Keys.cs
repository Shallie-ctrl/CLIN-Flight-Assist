using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Input;
namespace Clin.FlightAssist;
public partial class MainWindow
{
    private readonly TextBlock keyStatus=LabelOps("");
    private readonly Button[] keyButtons=new Button[4];
    private int listening=-1;
    private static string KeyName(int k)=>k==0?"—":((k&512)!=0?"Ctrl + ":"")+((k&256)!=0?"Alt + ":"")+
        ((k&1024)!=0?"Shift + ":"")+KeyInterop.KeyFromVirtualKey(k&255);
    private void KeyLabels()
    {
        if(!Shortcut.ValidSet(custom.Keys))custom.Keys=Shortcut.Defaults();
        KeyBox.Content=T("Ansagen global ein/aus","Global mute toggle")+" · "+KeyName(custom.Keys[0]);
        for(int i=0;i<4;i++)if(keyButtons[i]!=null)keyButtons[i].Content=i==listening?"Taste drücken …":KeyName(custom.Keys[i]);
    }
    private void InitKeys()
    {
        var host=(StackPanel)KeyBox.Parent;
        var block=new StackPanel();
        block.Children.Add(LabelOps(T("Belegung anklicken, dann Tastenkombination drücken. Esc bricht ab. Globale Einzeltasten können im Spiel fehlen.","Select a binding, then press a shortcut. Esc cancels. Single keys can be blocked in-game.")));
        host.Children.Insert(host.Children.IndexOf(KeyBox)+1,new Expander{Foreground=ivory,Margin=new Thickness(14,7,6,7),Header=T("Tastenkürzel","Shortcuts"),Content=block});
        string[] names={T("Ansagen","Voice"),"Quantum",T("Uhr","Clock"),T("Alle Widgets","All widgets")};
        for(int j=0;j<4;j++)
        {
            int i=j;
            var row=new WrapPanel();block.Children.Add(row);
            var label=LabelOps(names[i]);label.Width=130;row.Children.Add(label);
            var b=keyButtons[i]=Cmd(row,"",()=>{listening=i;keyButtons[i].Focus();KeyLabels();keyStatus.Text="Esc · Abbrechen";});
            b.MinWidth=145;
            b.LostKeyboardFocus+=(_,_)=>{if(listening==i){listening=-1;KeyLabels();keyStatus.Text="";}};
            b.PreviewKeyDown+=(_,e)=>{
                if(listening!=i)return;
                e.Handled=true;
                var k=e.Key==Key.System?e.SystemKey:e.Key;
                if(k==Key.Escape){listening=-1;KeyLabels();keyStatus.Text="";return;}
                if(k is Key.LeftCtrl or Key.RightCtrl or Key.LeftAlt or Key.RightAlt or Key.LeftShift or Key.RightShift)return;
                SetShortcut(i,((int)Keyboard.Modifiers<<8)|KeyInterop.VirtualKeyFromKey(k));
            };
            Cmd(row,T("Löschen","Clear"),()=>SetShortcut(i,0));
            Cmd(row,"Standard",()=>SetShortcut(i,Shortcut.Defaults()[i]));
        }
        block.Children.Add(keyStatus);KeyLabels();
    }
    private void SetShortcut(int i,int value)
    {
        listening=-1;KeyLabels();
        var next=(int[])custom.Keys.Clone();next[i]=value;
        if(!Shortcut.ValidSet(next)||value!=0&&hud.Values.Any(x=>x.Config.ShortcutKey==value)){keyStatus.Text="Doppelt oder unzulässig · F12 ist reserviert";return;}
        var h=new WindowInteropHelper(this).Handle;
        int id=i==0?3217:3349+i;
        int old=custom.Keys[i];
        bool active=i==0?keySource!=null:old!=0;
        if(value!=0&&(!active||value!=old))
        {
            if(!Bind(h,3399,value)){keyStatus.Text=KeyName(value)+" · bereits belegt";return;}
            UnregisterHotKey(h,3399);
        }
        if(i==0)
        {
            RemoveKey();custom.Keys=next;custom.Hotkey=value!=0;
            KeyBox.IsChecked=custom.Hotkey;InstallKey();
        }
        else
        {
            UnregisterHotKey(h,id);
            if(value!=0&&!Bind(h,id,value)){if(old!=0)Bind(h,id,old);keyStatus.Text="Belegung fehlgeschlagen";return;}
            custom.Keys=next;
        }
        KeyLabels();
        if(i==0&&value!=0&&keySource==null){keyStatus.Text="Belegung fehlgeschlagen";return;}
        try{Persist();keyStatus.Text=T("Gespeichert","Saved");}catch{keyStatus.Text="Speichern fehlgeschlagen";}
    }
    private static bool Bind(IntPtr h,int id,int k)=>RegisterHotKey(h,id,0x4000u|(uint)(k>>8),(uint)(k&255));
    private void BindWidgets()
    {
        if(panelSource==null)return;
        for(int i=0;i<3;i++)
        {
            UnregisterHotKey(panelSource.Handle,3350+i);
            int k=custom.Keys[i+1];
            if(k!=0&&!Bind(panelSource.Handle,3350+i,k))keyStatus.Text=KeyName(k)+" · bereits belegt";
        }
    }
    private void HudKeyEditor(Panel host,int id)
    {
        var c=hud[id].Config;
        var row=new WrapPanel();host.Children.Add(row);
        var note=LabelOps("");
        var b=Cmd(row,"Hotkey · "+KeyName(c.ShortcutKey),()=>{listening=100+id;note.Text="Kombination drücken · Esc bricht ab";});
        void Assign(int k)
        {
            listening=-1;note.Text="";
            if(k!=0&&(!Shortcut.Valid(k)||Array.IndexOf(custom.Keys,k)>=0||hud.Any(x=>x.Key!=id&&x.Value.Config.ShortcutKey==k)))
            {note.Text="Bereits zugewiesen oder nicht zulässig";return;}
            if(panelSource==null||k==c.ShortcutKey)return;
            var h=panelSource.Handle;
            if(c.ShortcutKey!=0)UnregisterHotKey(h,3400+id);
            if(k!=0&&!Bind(h,3400+id,k))
            {
                if(c.ShortcutKey!=0)Bind(h,3400+id,c.ShortcutKey);
                note.Text="Taste bereits belegt";return;
            }
            c.ShortcutKey=k;SavePanels();b.Content="Hotkey · "+KeyName(k);
        }
        b.LostKeyboardFocus+=(_,_)=>{if(listening==100+id){listening=-1;note.Text="";}};
        b.PreviewKeyDown+=(_,e)=>{
            if(listening!=100+id)return;
            e.Handled=true;
            var k=e.Key==Key.System?e.SystemKey:e.Key;
            if(k==Key.Escape){listening=-1;note.Text="";return;}
            if(k is Key.LeftCtrl or Key.RightCtrl or Key.LeftAlt or Key.RightAlt or Key.LeftShift or Key.RightShift)return;
            Assign(((int)Keyboard.Modifiers<<8)|KeyInterop.VirtualKeyFromKey(k));
        };
        Cmd(row,"Hotkey löschen",()=>Assign(0));row.Children.Add(note);
    }
}

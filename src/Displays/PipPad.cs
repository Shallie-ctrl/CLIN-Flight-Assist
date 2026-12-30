using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Clin.FlightAssist;

// Only a human tap on one of the six power controls has an output.
// A paired browser cannot submit keystrokes, delays, counts or an action list.
public sealed class PipPad
{
    public sealed record Request(string Slot="",string Ticket="");
    public sealed record Reply(string Ticket,string Message,bool Sent=false);
    public enum Button { WeaponsDown,WeaponsUp,ShieldsDown,ShieldsUp,EnginesDown,EnginesUp }
    private static readonly Dictionary<string,Button> Buttons=new(StringComparer.Ordinal){
        ["weapons-"]=Button.WeaponsDown,["weapons+"]=Button.WeaponsUp,
        ["shields-"]=Button.ShieldsDown,["shields+"]=Button.ShieldsUp,
        ["engines-"]=Button.EnginesDown,["engines+"]=Button.EnginesUp
    };
    public static string Key(Button b)=>b switch {
        Button.WeaponsUp=>"F5",Button.WeaponsDown=>"Alt links + F5",
        Button.EnginesUp=>"F6",Button.EnginesDown=>"Alt links + F6",
        Button.ShieldsUp=>"F7",Button.ShieldsDown=>"Alt links + F7",
        _=>throw new ArgumentOutOfRangeException(nameof(b))
    };
    // These are ephemeral, separate from the SDK and balance permissions.
    readonly HashSet<string> allowed=new();
    readonly record struct Grant(string Session,string Token,long Since,string? Previous=null,long OldSince=0);
    readonly Dictionary<string,Grant> tickets=new();
    long last=-1000;
    public void Permit(string id,bool enabled){
        tickets.Remove(id);
        if(enabled)allowed.Add(id);else allowed.Remove(id);
    }
    public bool Permitted(string id)=>allowed.Contains(id);
    public void Reset(){allowed.Clear();tickets.Clear();}
    public Reply Pause(string id,string reason){tickets.Remove(id);return new("",reason);}
    public Reply Handle(string id,Request req,string? session,long now,Func<Button,bool> press)
    {
        if(!Permitted(id))return Pause(id,"Am PC unter Displays beim Gerät „Pips im Spiel“ aktivieren.");
        if(string.IsNullOrEmpty(session))return Pause(id,"Im Pilotensitz das Spielmenü schließen und die Telemetrie prüfen.");
        tickets.TryGetValue(id,out var t);
        bool valid=t.Token!=null&&session==t.Session&&now>=t.Since&&now-t.Since<2200;
        Reply Fresh(string message,bool sent=false){
            var token=Guid.NewGuid().ToString("N");
            // A touch can cross a status refresh on the LAN. Either ticket
            // may win that race. Accepting either consumes both.
            tickets[id]=valid&&req.Slot==""?new(session,token,now,t.Token,t.Since):new(session,token,now);
            return new(token,message,sent);
        }
        if(req.Slot=="")return valid&&now-t.Since<1200?new(t.Token!,"Bereit"):Fresh("Bereit");
        bool previous=t.Previous!=null&&req.Ticket==t.Previous&&now-t.OldSince<2200;
        if(!valid||(req.Ticket!=t.Token&&!previous)||req.Slot==null||!Buttons.TryGetValue(req.Slot,out var button))
            return new("","Eingabe verworfen · Verbindung aktualisieren");
        tickets.Remove(id);
        if(now-last<120)return Fresh("Zu schnell · Kein Tastendruck");
        last=now;
        if(!press(button))return Pause(id,"Keine Bestätigung von Windows · Fokus und gedrückte Tasten prüfen");
        return Fresh(Key(button)+" an Windows gesendet",true);
    }
}

// One Windows keyboard shortcut in one SendInput call. Never repeat or queue a tap.
// The Windows return code confirms delivery to the input stream only.
internal static class PipKeyboard
{
    [StructLayout(LayoutKind.Explicit,Size=40)]
    internal struct Input64 {
        [FieldOffset(0)] public uint Type;
        [FieldOffset(10)] public ushort Scan;
        [FieldOffset(12)] public uint Flags;
    }
    [DllImport("user32.dll")] static extern uint SendInput(uint count,[In] Input64[] events,int size);
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
    const uint ScanCode=8,KeyUp=2;
    static Input64 Key(ushort code,bool up=false)=>new(){Type=1,Scan=code,Flags=ScanCode|(up?KeyUp:0)};
    internal static Input64[] Stroke(PipPad.Button button)
    {
        ushort key=button switch{
            PipPad.Button.WeaponsUp or PipPad.Button.WeaponsDown=>0x3f,
            PipPad.Button.EnginesUp or PipPad.Button.EnginesDown=>0x40,
            PipPad.Button.ShieldsUp or PipPad.Button.ShieldsDown=>0x41,
            _=>throw new ArgumentOutOfRangeException(nameof(button))
        };
        bool alt=button is PipPad.Button.WeaponsDown or PipPad.Button.EnginesDown or PipPad.Button.ShieldsDown;
        return alt?new[]{Key(0x38),Key(key),Key(key,true),Key(0x38,true)}:new[]{Key(key),Key(key,true)};
    }
    internal static bool Tap(PipPad.Button button,Func<bool> active)=>
        OperatingSystem.IsWindows()&&Environment.Is64BitProcess&&
        Submit(button,active,k=>GetAsyncKeyState(k)<0,events=>SendInput((uint)events.Length,events,Marshal.SizeOf<Input64>()));
    internal static bool Submit(PipPad.Button button,Func<bool> active,Func<int,bool> held,Func<Input64[],uint> write)
    {
        var stroke=Stroke(button);
        // Never combine the request with an existing modifier, or release a user's key.
        foreach(int vk in new[]{0x10,0x11,0x12,0x5b,0x5c,0x74,0x75,0x76})
            if(held(vk))return false;
        if(!active())return false;
        uint sent=write(stroke);
        if(sent==stroke.Length)return true;
        // Partial insertion: release only keys whose down event was accepted.
        if(sent>0&&sent<stroke.Length){
            int remaining=Math.Min((int)sent,stroke.Length-(int)sent);
            write(stroke[^remaining..]);
        }
        return false;
    }
}

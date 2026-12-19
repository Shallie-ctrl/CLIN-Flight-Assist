using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Input;
using System.Linq;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
namespace Clin.FlightAssist;

// Poll only configured shortcuts. No hooks, input injection, or SDK actions.
internal sealed class InputButtons
{
    [DllImport("winmm.dll")]static extern int joyGetPosEx(uint id,ref Joy state);
    [StructLayout(LayoutKind.Sequential)]struct Joy{public uint Size,Flags,X,Y,Z,R,U,V,Buttons,Number,Pov,Reserved1,Reserved2;}
    [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr handle,out uint process);
    [DllImport("user32.dll")]static extern short GetAsyncKeyState(int key);
    readonly Dictionary<string,(bool Down,double Start,double Released)> states=new();
    private uint lastPid;
    private bool eligible;
    public void Reset(){states.Clear();lastPid=0;eligible=false;}
    static IEnumerable<string> Keys(OpsConfig c)=>c.Abläufe.Where(p=>p.Aktiv).Select(p=>p.Taste).Append(c.Bestätigen).Prepend(c.Abbrechen).Where(k=>k!="");
    static bool IsJoy(string k)=>Regex.IsMatch(k,@"^J([1-9]|1[0-6]):B([1-9]|[12][0-9]|3[0-2])$");
    static bool KeyCode(string key,out Key code)=>Enum.TryParse<Key>(key,out code)&&Enum.IsDefined(code)&&code!=Key.None&&KeyInterop.VirtualKeyFromKey(code)>0;
    public static void Validate(OpsConfig c)
    {
        if(c.Abbrechen!=""&&Keys(c).Any(k=>k!=c.Abbrechen&&k.Split('/')[0]==c.Abbrechen.Split('/')[0]))
            throw new InvalidDataException("Notabbruch benötigt eine eigene Taste.");
        foreach(string value in Keys(c))
        {
            var a=value.Split('/');var k=a[0].Split('+');
            if(a.Length>2||a.Length==2&&a[1] is not ("Double" or "Long")||
              !IsJoy(a[0])&&(!KeyCode(k[^1],out _)||k.SkipLast(1).Any(m=>m is not ("Ctrl" or "Alt" or "Shift"))))
                throw new InvalidDataException("Belegung prüfen · "+value);
        }
    }
    private static bool Down(int key)=>GetAsyncKeyState(key)<0;
    public string? Poll(OpsConfig c,double now)
    {
        if(!c.Tastatur&&!c.Joystick)return null;
        GetWindowThreadProcessId(GetForegroundWindow(),out var pid);
        if(pid!=lastPid)
        {
            Reset();lastPid=pid;
            try{using var process=Process.GetProcessById((int)pid);eligible=process.ProcessName.Equals("StarCitizen",StringComparison.OrdinalIgnoreCase);}catch{return null;}
        }
        if(!eligible)return null;
        string? command=null;
        foreach(var group in Keys(c).GroupBy(k=>k.Split('/')[0]))
        {
            var key=group.Key;bool down;
            if(IsJoy(key))
            {
                if(!c.Joystick)continue;
                int index=key.IndexOf(':');
                var state=new Joy{Size=52,Flags=128};
                if(joyGetPosEx(uint.Parse(key[1..index])-1,ref state)!=0){states.Remove(key);continue;}
                down=(state.Buttons&(1u<<(int.Parse(key[(index+2)..])-1)))!=0;
            }
            else
            {
                var parts=key.Split('+');
                if(!c.Tastatur||!KeyCode(parts[^1],out var code))continue;
                down=Down(KeyInterop.VirtualKeyFromKey(code))&&Down(17)==parts.Contains("Ctrl")&&Down(18)==parts.Contains("Alt")&&Down(16)==parts.Contains("Shift");
            }
            if(!states.TryGetValue(key,out var old)){states[key]=(down,-1,-1);continue;}
            var (_,start,release)=old;
            if(down&&!old.Down)
            {
                start=now;
                if(key==c.Abbrechen){command=key;start=-1;}
                else if(release>=0&&now-release<=c.DoppeltMs&&group.Contains(key+"/Double")){command??=key+"/Double";start=release=-1;}
            }
            if(down&&start>=0&&now-start>=c.LangMs&&group.Contains(key+"/Long")){command??=key+"/Long";start=-1;}
            if(!down&&old.Down&&start>=0)release=now;
            if(release>=0&&(!group.Contains(key+"/Double")||now-release>c.DoppeltMs))
            {if(group.Contains(key))command??=key;release=-1;}
            states[key]=(down,start,release);
        }
        return command;
    }
}

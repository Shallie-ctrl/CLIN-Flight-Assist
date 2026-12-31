using System;
using System.Collections.Generic;
using System.Drawing;

namespace Clin.FlightAssist;

internal sealed record MonitorStart(string Identity,bool PrimaryAllowed,bool Windowed);
internal sealed record MonitorTarget(string Key,string Identity,bool Primary,Rectangle Bounds)
{
    internal MonitorStart Bind(bool windowed)=>new(Identity,Primary,windowed);
    // A legacy DISPLAY number alone is never permission to cover the primary screen.
    internal bool Accepts(MonitorStart? saved)=>
        (!Primary||saved?.PrimaryAllowed==true) &&
        (string.IsNullOrEmpty(saved?.Identity)||saved.Identity==Identity) &&
        Bounds.Width>0&&Bounds.Height>0;

    internal Rectangle Place(bool full,Rectangle work)
    {
        if(full)return Bounds;
        int w=Math.Min(work.Width,1150),h=Math.Min(work.Height,760);
        return new Rectangle(work.Left+(work.Width-w)/2,work.Top+(work.Height-h)/2,w,h);
    }
}

// One ticket per saved display per launch. A manual close must not reopen on the next tick.
internal sealed class MonitorStartup
{
    private readonly Dictionary<string,MonitorTarget?> pending=new();
    internal bool Waiting=>pending.Count!=0;
    internal void Arm(IEnumerable<string> names)
    {
        Clear();
        foreach(var name in names)pending[name]=null;
    }
    internal void Clear()=>pending.Clear();
    internal void Cancel(string key)=>pending.Remove(key);
    internal bool Pending(string key)=>pending.ContainsKey(key);
    internal bool Ready(string key,MonitorTarget? target,MonitorStart? saved)
    {
        if(!pending.TryGetValue(key,out var previous))return false;
        if(target==null||target.Key!=key||!target.Accepts(saved))
        {
            pending[key]=null;
            return false;
        }
        if(previous==target)return pending.Remove(key);
        pending[key]=target;
        return false;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace Clin.FlightAssist;

// Only a launch request may start the listener. Never use a replacement interface
// after a manual stop or silently switch IP when DHCP changes it.
internal sealed class DisplayStartup
{
    string? address;
    long next;
    public bool Waiting=>address!=null;
    public void Cancel()=>address=null;
    public void Arm(bool enabled,bool start,string ip)
    {
        next=0;
        address=enabled&&start&&IPAddress.TryParse(ip,out var parsed)&&DisplayAccess.Private(parsed)&&
            parsed.ToString()==ip?ip:null;
    }
    public bool Due(long now)=>Waiting&&now>=next;
    public bool Ready(long now,IEnumerable<string> available)
    {
        if(!Due(now))return false;
        next=now+5000;
        if(!available.Contains(address))return false;
        Cancel();
        return true;
    }
}

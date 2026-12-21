using System;

namespace Clin.FlightAssist;

internal sealed class TrayUpdates
{
    public bool Startup {get;set;}=true;
    public bool Periodic {get;set;}=true;
    public bool Enabled {get;set;}=true;
    public bool InGame {get;set;}=true;
    public bool Sound {get;set;}
    public bool Progress {get;set;}=true;
    public bool Success {get;set;}=true;
    public int Minutes {get;set;}=60;
    public int Seconds {get;set;}=15;
    public int Hours {get;set;}=24;
    public string Seen {get;set;}="";
    public DateTimeOffset? Reminder {get;set;}
    public void Normalize()
    {
        Minutes=Math.Clamp(Minutes,5,1440);
        Seconds=Math.Clamp(Seconds,5,120);
        Hours=Math.Clamp(Hours,1,168);
    }
    public bool Visible(bool playing)=>Enabled&&(InGame||!playing);
    public bool Due(UpdateOffer item,DateTimeOffset now,bool playing)=>
        Visible(playing)&&item.State==ReleaseState.Ready&&
        (Seen!=item.Version.ToString()||Reminder<=now);
    public void Mark(Version version,DateTimeOffset now,bool later)
    {
        Seen=version.ToString();
        Reminder=later?now.AddHours(Hours):null;
    }
}

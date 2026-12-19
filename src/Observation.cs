using System;
namespace Clin.FlightAssist;
public static class FlightValidity
{
    public static bool Radar(double value,int quantum)=>quantum!=4&&value is >0 and <=1000000;
    public static bool Suppress(int master,int quantum)=>master==1||quantum==4;
}
public sealed record BalanceChange(DateTimeOffset When,long Before,long After,string Location,string Contract)
{
    public decimal Delta=>(decimal)After-Before;
}
public sealed class BalanceTracker
{
    private string identity="";
    private double last=-100,first;
    private long? candidate;
    public long? Stable {get;private set;}
    public void Break(){Stable=null;candidate=null;last=-100;}
    public BalanceChange? Feed(string player,long value,double seconds,DateTimeOffset time,string location,string contract)
    {
        if(string.IsNullOrWhiteSpace(player)||value<0){Break();return null;}
        if(identity!=player||seconds<last||seconds-last>=1.5)Break();
        identity=player;last=seconds;
        if(value==Stable){candidate=null;return null;}
        if(value!=candidate){candidate=value;first=seconds;return null;}
        if(seconds-first<(value==0?2:.4))return null;
        var previous=Stable;Stable=value;candidate=null;
        return previous.HasValue?new BalanceChange(time,previous.Value,value,location,contract):null;
    }
}

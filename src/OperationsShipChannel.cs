using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
namespace Clin.FlightAssist;

// The German client puts the end of the HUD notification on a second log line.
// Read only the first, canonical event. Ignore animation updates and chat text.
public readonly record struct ShipChannelNotice(DateTimeOffset Stamp,string Model,bool Joined)
{
    internal string? ChannelId {get;init;}
    const string Prefix="> [Notice] <SHUDEvent_OnNotification> Added notification \"";
    const string Join="Du bist Kanal [ ",Leave="Du hast Kanal [ ";
    static readonly Dictionary<string,string> Ships=Catalog.Base()
        .GroupBy(v=>v.Maker+" "+v.Name,StringComparer.OrdinalIgnoreCase)
        .ToDictionary(g=>g.Key,g=>g.First().Name,StringComparer.OrdinalIgnoreCase);

    public static bool TryParse(string line,out ShipChannelNotice notice)
    {
        notice=default;
        if(!line.StartsWith('<')||line.Length>512)return false;
        int split=line.IndexOf('>');
        if(split is <18 or >40||!line.AsSpan(split).StartsWith(Prefix,StringComparison.Ordinal))return false;
        string body=line[(split+Prefix.Length)..].TrimEnd();
        bool join=body.StartsWith(Join,StringComparison.Ordinal);
        if(!join&&!body.StartsWith(Leave,StringComparison.Ordinal))return false;
        string suffix=join?" ] beigetreten":" ] verlassen";
        if(!body.EndsWith(suffix,StringComparison.Ordinal))return false;
        int from=join?Join.Length:Leave.Length;
        int separator=body.IndexOf(" : ",from,StringComparison.Ordinal);
        if(separator<=from||separator+3>=body.Length-suffix.Length||
           !Ships.TryGetValue(body[from..separator],out var model))return false;
        // Never store or announce the channel owner, who can be another player.
        ReadOnlySpan<char> owner=body.AsSpan(separator+3,body.Length-suffix.Length-separator-3);
        if(owner.Length>64)return false;
        foreach(char c in owner)if(!char.IsLetterOrDigit(c)&&c is not ('_' or '-'))return false;
        if(!DateTimeOffset.TryParseExact(line[1..split],"yyyy-MM-dd'T'HH:mm:ss.fff'Z'",
            CultureInfo.InvariantCulture,DateTimeStyles.AssumeUniversal|DateTimeStyles.AdjustToUniversal,out var stamp))return false;
        notice=new(stamp,model,join){ChannelId=Link.Rules.Hash(body[from..(body.Length-suffix.Length)].ToUpperInvariant())};return true;
    }
}

public sealed partial class BoardingMonitor
{
    readonly Dictionary<string,DateTimeOffset?> channelVisits=new(StringComparer.OrdinalIgnoreCase);
    readonly HashSet<string> seatModels=new(StringComparer.OrdinalIgnoreCase);
    DateTimeOffset channelStamp;
    double channelAt;
    string channelModel="",channelKey="";
    public bool ChannelValid(string key,double now)=>channelKey==key&&channelModel!=""&&now>=channelAt&&now-channelAt<20;
    public void ResetChannel()
    {
        channelVisits.Clear();channelKey=channelModel="";channelStamp=default;
    }

    public string? Channel(ShipChannelNotice notice,DateTimeOffset utc,double now,int minutes)
    {
        if(notice.Stamp<=channelStamp||(utc-notice.Stamp).TotalSeconds is < -2 or > 12)return null;
        channelStamp=notice.Stamp;
        string ship=notice.Model;
        if(!notice.Joined)
        {
            if(channelModel!=ship&&!seatModels.Contains(ship))return null;
            if(channelModel==ship){channelKey=channelModel="";manualPending=false;}
            if(!channelVisits.TryGetValue(ship,out var old)||old==null)channelVisits[ship]=notice.Stamp;
            return null;
        }
        if(channelModel==ship)return null;
        bool seen=channelVisits.TryGetValue(ship,out var departed)||seatModels.Contains(ship);
        channelVisits[ship]=null;
        channelModel=ship;channelKey="";
        if(CurrentModel==ship||manualPending)return null;
        string? key=!seen?Greeting.First:departed.HasValue&&
            notice.Stamp-departed.Value>=TimeSpan.FromMinutes(minutes)?Greeting.Return:null;
        if(key==null)return null;
        channelAt=now;
        return channelKey=key;
    }
}

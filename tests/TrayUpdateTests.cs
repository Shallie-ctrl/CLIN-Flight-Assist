using Clin.FlightAssist;
using System.Text.Json;

static class TrayUpdateTests
{
    internal static void Run(Action<bool,string> check)
    {
        var p=new TrayUpdates();
        var now=DateTimeOffset.UnixEpoch;
        var item=new UpdateOffer(new Version(0,5,13),4096,"notes",ReleaseState.Ready);
        check(p.Enabled&&p.InGame&&p.Periodic&&p.Startup&&!p.Sound&&p.Progress&&p.Success,"tray defaults");
        check(p.Seconds==15&&p.Minutes==60&&p.Hours==24,"tray timing");
        check(p.Due(item,now,true),"allow during play");
        p.InGame=false;
        check(!p.Due(item,now,true)&&p.Due(item,now,false),"defer while playing");
        p.Enabled=false;
        check(!p.Due(item,now,false),"tray disabled");
        p.Enabled=true;
        foreach(var state in Enum.GetValues<ReleaseState>().Where(x=>x!=ReleaseState.Ready))
            check(!p.Due(item with{State=state},now,false),"ignore "+state);
        p.Mark(item.Version,now,false);
        check(!p.Due(item,now.AddDays(10),false),"no duplicate after timeout");
        p.Mark(item.Version,now,true);
        p=JsonSerializer.Deserialize<TrayUpdates>(JsonSerializer.Serialize(p))!;
        check(!p.Due(item,now.AddHours(24).AddSeconds(-1),false),"snooze survives restart");
        check(p.Due(item,now.AddHours(24),false),"snooze boundary");
        check(p.Due(item with{Version=new Version(0,5,14)},now,false),"new version during snooze");
        p.Mark(item.Version,now.AddDays(1),false);
        check(!p.Due(item,now.AddDays(2),false),"single reminder");
        p.Minutes=0;p.Seconds=999;p.Hours=-1;p.Normalize();
        check(p.Minutes==5&&p.Seconds==120&&p.Hours==1,"safe persisted limits");
    }
}

using Clin.FlightAssist;
using System.Drawing;
using System.Text.Json;

internal static class MonitorStartupTests
{
    internal static void Run(Action<bool,string> check)
    {
        const string key=@"\\.\DISPLAY2";
        var screen=new MonitorTarget(key,"b",false,new Rectangle(-1920,-200,1920,1080));
        var primary=screen with{Primary=true};
        var saved=screen.Bind(false);
        var queue=new MonitorStartup();
        queue.Arm(new[]{key});
        check(!queue.Ready(key,null,null)&&queue.Waiting,"monitor waits while absent");
        check(!queue.Ready(key,primary,null)&&!queue.Ready(key,primary,null),"legacy startup cannot cover primary");
        check(!queue.Ready(key,screen,null)&&queue.Ready(key,screen,null),"legacy secondary after two identical samples");
        check(!queue.Ready(key,screen,null)&&!queue.Waiting,"startup once per session");
        queue.Arm(new[]{key});
        check(!queue.Ready(key,primary,saved)&&!primary.Accepts(saved),"saved secondary becoming primary blocked");
        check(!queue.Ready(key,screen with{Key="other"},saved),"no permission transfer to another display number");
        check(!(screen with{Identity="a"}).Accepts(saved)&&!(screen with{Identity=""}).Accepts(saved),"changed or missing known identity blocked");
        check(!queue.Ready(key,screen,saved)&&!queue.Ready(key,null,saved)&&!queue.Ready(key,screen,saved),"missing frame resets stability");
        var above=screen with{Bounds=new Rectangle(50,-1080,1920,1080)};
        check(!queue.Ready(key,above,saved)&&queue.Ready(key,above,saved),"new geometry waits for stability");
        check(screen.Place(true,Rectangle.Empty)==screen.Bounds&&above.Place(true,Rectangle.Empty)==above.Bounds,"fullscreen honours left and upper negative origins");
        check(screen.Place(false,new(-1920,-200,1920,1040))==new Rectangle(-1535,-60,1150,760),"center window on work area of secondary");
        check(screen.Place(false,new(-800,20,800,550))==new Rectangle(-800,20,800,550),"window fits compact work area");
        var intentional=JsonSerializer.Deserialize<MonitorStart>(JsonSerializer.Serialize(primary.Bind(true)));
        check(intentional is {Windowed:true}&&primary.Accepts(intentional),"explicit primary window preference round trip");
        queue.Arm(new[]{key,"other"});
        queue.Cancel(key);
        check(!queue.Ready(key,screen,saved)&&!queue.Ready(key,screen,saved)&&queue.Pending("other"),"manual opening cancels only its own startup");
        queue.Clear();
        check(!queue.Waiting,"close all cancels delayed starts");
    }
}

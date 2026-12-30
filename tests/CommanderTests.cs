using Clin.FlightAssist;
using Clin.FlightAssist.Link;
using System.Text.Json;

internal static class CommanderTests
{
    internal static async Task RoundTrip(Peer captain,Peer guest,Board board,string id,Action<bool,string> check,CancellationToken ct)
    {
        const string ship="rsi_galaxy";

        PlanEdit E(string op,int point=-1,string member="",string value="",string role="Crew")=>
            new(board.Plan!.Session,board.Plan.Revision,op,ship,point,member,value,role);
        async Task<Board> Do(Peer p,PlanEdit e)=>(await p.Exchange(new(new(),new("plan",Edit:e)),ct));
        using var atlas=JsonDocument.Parse(PlanCatalog.Json);
        check(PlanCatalog.Ships.Count==88&&atlas.RootElement.EnumerateArray().Sum(x=>x.GetProperty("grid").GetArrayLength())==190,"atlas all 88 ships / 190 decks");
        check(PlanCatalog.Place(ship,38)=="Pilot, Deck 2"&&PlanCatalog.Place(ship,10)=="Hangar, Deck 1","atlas station anchors");
        check((await Do(guest,E("select"))).Plan!.Revision==0,"plan no guest takeover");
        board=await Do(captain,E("select"));
        check(board.Plan!.Ship==ship&&board.Plan.Revision==1,"plan shared by captain");
        var bad=E("assign",3,id,"Test","Engineer");
        foreach(var invalid in new[]{bad with{Session=new string('x',32)},bad with{Revision=0},bad with{Ship="asgard"},
            bad with{Point=8000},bad with{Op="invite"},bad with{Member="nobody"},bad with{Role="Owner"},bad with{Value=new string('x',61)}})
            check((await Do(captain,invalid)).Plan!.Revision==1,"plan rejects invalid edit "+invalid.Op);
        check((await Do(guest,bad)).Plan!.Orders.Length==0,"plan guest cannot assign");
        board=await Do(captain,bad);
        var g=(await guest.Exchange(new(new()),ct));
        check(g.Plan!.Orders.Single() is {Point:3,Role:"Engineer",Job:"Test"}&&g.Members.Single(x=>x.Id==id).Role=="Medic","plan independent assignment over TLS");
        var prompt=CrewMessages.Event("station",null,g);
        check(CrewMessages.Delta(null,g).Contains("station")&&prompt.German.Contains("Technik, Deck 1")&&CrewMessages.StillCurrent(prompt,g),"station voice and destination");
        check((await Do(captain,E("assign",3,board.Self))).Plan!.Orders.Single().Member==id,"plan double booking blocked");
        check((await Do(captain,E("report",3,id,"Besetzt"))).Plan!.Orders.Single().Status=="Zugewiesen","report bound to self");
        board=await Do(guest,E("report",3,id,"Unterwegs"));
        check(board.Plan!.Orders.Single().Status=="Unterwegs","member response");
        board=await Do(guest,E("mark",10,value:"Brand"));
        check(board.Plan!.Marks.Single() is {Point:10,Kind:"Brand",By:"Piepey"},"fire report at Hangar");
        check((await Do(guest,E("clear",10))).Plan!.Marks.Length==1,"guest cannot clear");
        board=await Do(captain,E("clear",10));
        check(board.Plan!.Marks.Length==0,"clear fire");
        board=await Do(captain,E("module",10,value:"Raffinerie"));
        board=await Do(captain,E("save",value:"Gefecht"));
        check(board.Plan!.Profiles.SequenceEqual(new[]{"Gefecht"})&&board.Plan.ModuleAt==10,"plan module profiles");
        board=await Do(captain,E("release",member:id));
        check(board.Plan!.Orders.Length==0,"plan unassign");
        board=await Do(captain,E("restore",value:"Gefecht"));
        check(board.Plan!.Orders.Single().Status=="Zugewiesen"&&board.Plan.Mode=="combat","battle profile rearmed");
        var evacuation=await Do(captain,E("evac",10));
        check(CrewMessages.Delta(board,evacuation).Contains("evac")&&CrewMessages.StillCurrent(CrewMessages.Event("evac",board,evacuation),evacuation),"evacuation and muster");
        board=evacuation;
        board=await Do(captain,E("normal"));
        board=await Do(captain,E("delete",value:"Gefecht"));
        check(board.Plan!.Mode=="normal"&&board.Plan.Muster<0&&board.Plan.Profiles.Length==0,"plan cancel and delete");
        board=await Do(captain,E("select") with{Ship="moth"});
        check(board.Plan!.Orders.Length+board.Plan.Marks.Length==0&&board.Plan.Module==""&&!CrewMessages.StillCurrent(prompt,board),"switch ships clears orders");
        var feed=new DisplayFeed{CrewJson=CrewSource.Panel(board)};
        feed.Permit("T80",true);
        check(feed.ForDisplay(false,device:"T80").Contains("commandEnabled")&&!feed.ForDisplay(false,device:"Other").Contains("commandEnabled"),"commander device isolation");
        feed.PrivateView=true;
        check(!feed.ForDisplay(false,device:"T80").Contains("crewLink")&&!feed.ForDisplay(false,device:"T80").Contains("commandEnabled"),"commander privacy");
        feed.RevokePlans();check(!feed.Permitted("T80"),"commander revoke");
    }
}

using Clin.FlightAssist;
using System.Text.Json;

internal static class DisplayMemoryTests
{
    internal static void Run(Action<bool,string> check)
    {
        const string ip="192.168.10.8";
        var lan=new DisplayStartup();
        foreach(var address in new[]{"","127.0.0.1","0.0.0.0","8.8.8.8","::1","10.1","0xc0a80008"})
        {
            lan.Arm(true,true,address);check(!lan.Waiting,"startup rejects "+address);
        }
        lan.Arm(false,true,ip);check(!lan.Waiting,"display master off blocks automatic LAN");
        lan.Arm(true,false,ip);check(!lan.Waiting,"manual-only LAN stays off");
        lan.Arm(true,true,ip);
        check(!lan.Ready(1,new[]{"192.168.10.9"})&&lan.Waiting,"startup never substitutes another IP");
        check(!lan.Due(5000)&&lan.Ready(5001,new[]{ip})&&!lan.Waiting,"late wireless startup on saved address");
        check(!lan.Ready(10001,new[]{ip}),"only one launch");
        lan.Arm(true,true,ip);lan.Cancel();check(!lan.Ready(10,new[]{ip}),"manual stop cancels pending startup");

        string saved="[]";bool deny=false;
        DisplayAccess Load()=>new(saved,json=>{if(deny)throw new IOException();saved=json;});
        var access=Load();var now=DateTimeOffset.UtcNow;
        string Pair(string? prior=null)=>access.Pair(access.Invite(now),"T80",now,prior)!;
        string one=Pair(),two=Pair();
        var d=access.Find(one)!;
        var legacy=JsonSerializer.Serialize(new[]{new{d.Id,d.Name,d.Hash,Money=true}});
        check(new DisplayAccess(legacy,_=>{}).Find(one) is {Trusted:false,Reconnect:true,RestoreView:true,Money:true,RememberPips:false,RememberDeck:false},"0.5.38 pairing and balance migrate without control grant");
        check(!saved.Contains(one)&&!saved.Contains(two),"no clear cookie in device settings");
        var bad=JsonSerializer.Serialize(new[]{d with{RememberDeck=true,RememberPips=true}});
        check(new DisplayAccess(bad,_=>{}).Find(one) is {RememberDeck:false,RememberPips:false},"ignore persistent permissions without trust");
        bool invalid=false;
        try{_ = new DisplayAccess(JsonSerializer.Serialize(new[]{d,d}),_=>{});}catch(InvalidDataException){invalid=true;}
        check(invalid,"duplicate identity rejected");
        access.Configure(d.Id,x=>x with{Trusted=true,Reconnect=false,RestoreView=false,RememberPips=true});
        access=Load();
        check(access.Find(one) is {Trusted:true,Reconnect:false,RestoreView:false,RememberPips:true,RememberDeck:false},"independent pip grant and manual resume survive reboot");
        var allowed=new HashSet<string>();var pad=new PipPad();
        access.RestoreControls(allowed,pad);
        check(pad.Permitted(d.Id)&&!pad.Permitted(access.Find(two)!.Id)&&allowed.Count==0,"restore only saved pip permission on the correct device");
        check(access.Find(two) is {Trusted:false,Reconnect:true,RestoreView:true,RememberPips:false,RememberDeck:false},"no trust shared between same-name tablets");
        access.Configure(d.Id,x=>x with{RememberDeck=true,RememberPips=false});
        check(Load().Find(one) is {RememberDeck:true,RememberPips:false},"independent control deck grant");
        pad.Reset();Load().RestoreControls(allowed,pad);
        check(!pad.Permitted(d.Id)&&allowed.SetEquals(new[]{d.Id}),"restore only deck permission");
        var output=access.Find(one)!.BrowserOptions();
        check(!output.Contains(d.Hash)&&!output.Contains(d.Name)&&!output.Contains("Remember")&&!output.Contains("Money"),"no private credentials or permissions in resume payload");
        deny=true;
        try{access.Configure(d.Id,x=>x with{RememberPips=true});}catch(IOException){}
        check(!access.Find(one)!.RememberPips&&!Load().Find(one)!.RememberPips,"failed write grants nothing");
        deny=false;
        access.Configure(d.Id,x=>x with{Trusted=false});
        check(Load().Find(one) is {Trusted:false,RememberDeck:false,RememberPips:false},"trust off clears control permissions");
        foreach(var item in access.Devices)access.Configure(item.Id,x=>x with{Trusted=true,RememberDeck=true,RememberPips=true});
        access.AllowMoney(d.Id,true);access.ForgetControls();
        check(Load().Devices.All(x=>x.Trusted&&!x.RememberPips&&!x.RememberDeck)&&Load().Find(one)!.Money,"global lock retains pairings and separate balance setting");
        allowed.Clear();Load().RestoreControls(allowed,pad);
        check(allowed.Count==0&&access.Devices.All(x=>!pad.Permitted(x.Id)),"no control grants reappear after global lock");
        foreach(var term in new[]{"Heimnetz merken","Crew Schütze","Pips dauerhaft","Automatisch wiederverbinden","Control Deck merken","Letzte Ansicht","Zugriff entziehen","Begrüßung Rückkehr"})
            check(HelpCatalog.Search(term).Any(),"help search "+term);
        access.Configure(d.Id,x=>x with{RememberDeck=true,RememberPips=true});
        string replacement=Pair(one);
        check(Load().Find(one)==null&&Load().Find(replacement) is {Trusted:false,RememberDeck:false,RememberPips:false,Money:false},"re-pair resets all permissions");
        access.Revoke(access.Find(replacement)!.Id);
        check(Load().Find(replacement)==null&&Load().Find(two)!=null,"per-device revocation persists on restart");
    }
}

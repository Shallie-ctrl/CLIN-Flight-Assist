using Clin.FlightAssist;
static class FinanceTests
{
    public static void Run(Action<bool,string> check)
    {
        var old=OpsConfig.Parse("""{"Finanzen":true,"Verlauf":false}""");
        check(old.Finanzen&&!old.GeldSpeichern,"0.5.4 display only preserved");
        check(OpsConfig.Parse("""{"Finanzen":true,"Verlauf":true}""").GeldSpeichern,"0.5.4 recording migrated");
        check(new OpsConfig() is {Finanzen:true,GeldSpeichern:true},"new installation automatic capture");
        old.GeldSpeichern=true;
        check(OpsConfig.Parse(OpsConfig.Write(old)).GeldSpeichern,"finance independent from event history");
        var now=DateTimeOffset.UtcNow;
        var list=new List<Booking>();
        var legacy=Booking.Legacy(new(now,"Finanzen","Grund unbekannt","Test","SDK",23625));
        check(FinanceStore.Insert(list,legacy)&&!FinanceStore.Insert(list,legacy),"journal migration idempotent");
        var match=Booking.From(new(now.AddSeconds(.3),10,23635,"Ort","Test"),"Import");
        check(!FinanceStore.Insert(list,match),"recording overlaps journal");
        var change=Booking.From(new(now.AddSeconds(3),23635,23535,"Ort","Test"),"SDK");
        check(FinanceStore.Insert(list,change)&&change.Amount==-100&&change.Category=="Unbekannt","negative amount and unknown reason");
        check(!FinanceStore.Insert(list,change with{Id="other",When=change.When.AddMilliseconds(120),Source="Import"}),"SDK and inspector deduplication");
        check(FinanceStore.Insert(list,change with{Id="later",When=change.When.AddSeconds(30),Source="Import"}),"later payment preserved");
        check(FinanceStore.Insert(list,new("manual",now,50,"Manuell","Handel","Waren","","")),"manual income");
        string dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
        string path=Path.Combine(dir,"cash.json");
        try
        {
            FinanceStore.Save(path,list);
            check(FinanceStore.Read(path).SequenceEqual(list),"restart restores ledger");
            list[1]=change with{Amount=-50,Category="Transfer",Note="Korrektur"};
            FinanceStore.Save(path,list);
            check(FinanceStore.Read(path+".bak")[1].Amount==-100,"backup original amount");
            var saved=FinanceStore.Read(path);
            check(saved[1].After==23535&&saved[1].Amount==-50&&saved.Sum(x=>x.Amount)==23525,"correction keeps SDK and updates net");
            File.WriteAllText(path,"[{}]");
            bool blocked=false;
            try{FinanceStore.Read(path);}catch(InvalidDataException){blocked=true;}
            check(blocked,"invalid ledger rejected");
        }
        finally{if(Directory.Exists(dir))Directory.Delete(dir,true);}
    }
}

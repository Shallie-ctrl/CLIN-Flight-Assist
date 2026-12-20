using Clin.FlightAssist;
using System.Text.Json;

static class Desktop58Tests
{
    public static void Run(Action<bool,string> check)
    {
        void Reject(Action run,string label)
        {
            try{run();}catch(InvalidDataException){check(true,label);return;}
            check(false,label);
        }
        var config=OpsConfig.Parse("""{"SaldoAnsagen":true,"Finanzen":true}""");
        Announcement? Call(long before,long after)=>BalanceSpeech.BookingCall(new(DateTimeOffset.UnixEpoch,before,after,"",""),config);
        var plus=Call(50000,75000)!;
        check(plus.German=="fünfundzwanzigtausend Credits erhalten.","confirmed credit only DE");
        check(plus.English=="Received twenty-five thousand credits.","confirmed credit only EN");
        var minus=Call(75000,62500)!;
        check(minus.German=="zwölftausend fünfhundert Credits abgezogen.","debit amount only DE");
        check(minus.English=="Twelve thousand five hundred credits deducted.","debit amount only EN");
        check(minus.Balance==62500&&minus.Movement==-12500,"transfer privacy marker");
        check(BalanceSpeech.Sound(minus,minus.German,true)!.StartsWith("ipa:"),"German debit IPA");
        check(BalanceSpeech.Sound(plus,plus.English,false)!.StartsWith("ipa:"),"English credit IPA");
        check(BalanceSpeech.Sound(plus,"custom",false)==null,"no stale pronunciation");
        check(Call(5,5)==null,"zero delta silent");
        check(Call(10,9)!.German=="ein Credit abgezogen.","singular credit");
        check(Call(0,long.MaxValue)!.Movement==long.MaxValue,"large deposit");
        config.Mindestbetrag=500;
        check(Call(50,549)==null&&Call(500,0)!=null,"absolute threshold inclusive");
        config.EinnahmenAnsagen=false;
        check(Call(10,600)==null&&Call(600,10)!=null,"income disabled independently");
        config.AusgabenAnsagen=false;
        check(Call(600,10)==null,"expenses disabled");
        config.AusgabenAnsagen=true;
        config.Buchungsansage=Buchungsmodus.Beides;
        check(Call(600,10)!.German.EndsWith("Kontostand zehn Credits."),"both mode");
        config.Buchungsansage=Buchungsmodus.Kontostand;
        check(Call(600,10)==BalanceSpeech.Call(10),"legacy total mode");
        config.SaldoAnsagen=false;
        check(Call(600,10)==null,"master finance voice off");
        config.Mindestbetrag=-1;
        Reject(config.Validate,"reject negative minimum");
        var legacy=WorkspaceOptions.Parse("{}");
        check(!legacy.WidgetsOff&&!legacy.Compact&&legacy.Active=="","legacy workspace defaults");
        var look=new HudLook(2,-450,150,1,.85,.2,"#897257",true,false,true,true,true,true,true,false,false,true,true,false,true,true,false,true,"Flug",3);
        var all=Enumerable.Range(1,36).Where(i=>i!=2).ToDictionary(i=>i,i=>look);
        legacy.Layouts.Add("Flight",all);legacy.Active="Flight";legacy.Ships.Add("Moth","Flight");
        legacy.Compact=legacy.WidgetsOff=true;
        legacy.Rename("Flight","Industrial");
        check(legacy.Active=="Industrial"&&legacy.Ships["Moth"]=="Industrial","ship binding follows rename");
        check(legacy.FreeName("industrial")=="industrial (2)","avoid case insensitive collision");
        var w=WorkspaceOptions.Parse(JsonSerializer.Serialize(legacy));
        check(w.Compact&&w.WidgetsOff&&w.Layouts[w.Active][3]==look,"workspace roundtrip");
        var file=new HudExchange(1,"Industrial",all);
        string Export(HudExchange x)=>JsonSerializer.Serialize(x);
        var imported=HudExchange.Read(Export(file));
        imported.Items[3]=look with{Size=2,Color="#abcdef"};
        check(all[3]==look,"duplicate independent styles");
        check(!Export(file).Contains("Moth")&&!Export(file).Contains("Timers"),"export visual data only");
        Reject(()=>HudExchange.Read(Export(file with{Version=3})),"reject unknown HUD version");
        Reject(()=>HudExchange.Read(Export(file with{Name=""})),"reject empty profile name");
        all[3]=look with{Color="url(test)"};
        Reject(()=>HudExchange.Read(Export(file)),"reject non-hex colors");
        all[3]=look with{Size=4};
        Reject(()=>HudExchange.Read(Export(file)),"reject excessive scale");
        all[3]=look;all.Remove(36);
        Reject(()=>HudExchange.Read(Export(file)),"reject incomplete import");
        all.Add(2,look);
        Reject(()=>HudExchange.Read(Export(file)),"reject unsupported attitude");
        check(!WidgetSwitch.Visible(true,1,true,true),"global off overrides preview and automatic");
        check(!WidgetSwitch.Visible(false,0,true,true),"individual off overrides preview and automatic");
        check(WidgetSwitch.Visible(false,2,true,false),"preview active instrument");
        check(!WidgetSwitch.Visible(false,2,false,false),"conditional display waits for event");
        check(WidgetSwitch.Style(false,3)==0&&WidgetSwitch.Style(true,3)==3,"restore prior detail style");
    }
}

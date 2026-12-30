using Clin.FlightAssist;
using Sc.Game.Telemetry.V1;
using System.Text.Json;

internal static class ModelGreetingTests
{
    internal static void Run(Action<bool,string> check)
    {
        foreach(var (label,maker,id,model) in new[]{
            ("Anvil Asgard","ANVIL AEROSPACE","ANVL_Asgard","Asgard"),
            ("Anvil Aerospace Asgard","","ANVL_Asgard","Asgard"),
            ("Origin M80","ORIGIN JUMPWORKS","ORIG_m80","M80"),
            ("  RSI   Galaxy ","Roberts Space Industries","RSI_Galaxy","Galaxy"),
            ("MISC Fortune","","MISC_Fortune","Fortune"),
            ("Drake Cutlass Black","","DRAK_Cutlass_Black","Cutlass Black"),
            ("Aegis Dynamics Reclaimer","AEGIS DYNAMICS","AEGS_Reclaimer","Reclaimer"),
            ("Anvil F7C-M Super Hornet Mk II","Anvil","ANVL_F7CM","F7C-M Super Hornet Mk II"),
            ("ARGO Moth","ARGO","ARGO_Moth","Moth"),
            ("Banu Merchantman","","BANU_Merchantman","Merchantman"),
            ("ANVL_Asgard","","ANVL_Asgard","Asgard"),
            ("","ANVIL","ANVL_ASGARD","Asgard"),
            ("INTERNAL_Unlisted","","INTERNAL_Unlisted",""),
            ("Unknown","","XX_U",""),
            ("ACME Twilight 2","Acme","ZZ_Twilight","Twilight 2"),
            ("Anvil\nAsgard","","ANVL_Asgard",""),
            ("@vehicle_Anvil","","ANVL_Custom_123",""),
            ("Anvil Asgard","Anvil","","")})
            check(BoardingModel.Resolve(label,maker,id)==model,"model resolution "+id+" / "+model);

        var names=Greeting.Call(Greeting.First,"Entrophie","Asgard",true);
        check(names.German=="Willkommen an Bord der Asgard, Commander Entrophie.","requested German sentence");
        check(names.English=="Welcome aboard the Asgard, Commander Entrophie.","English welcome");
        foreach(bool de in new[]{true,false})
        {
            var phrase=de?names.German:names.English;
            var route=SpeechRoute.Resolve(names,phrase,de,new(),new(),"");
            check(route.StartsWith("ipa:")&&route.Contains("ɡ")&&route.Contains("fˈiː"),"model and callsign offline phones "+de);
            check(Greeting.Sound(names,"Edited",de)=="free:Edited","edited line takes precedence "+de);
        }
        check(Greeting.Call(Greeting.Return,"Entrophie","Asgard")==Greeting.Call(Greeting.Return),"return unchanged");
        check(Greeting.Call(Greeting.First,"Entrophie","").German=="Willkommen an Bord, Commander Entrophie.","no model manual");
        check(Greeting.Call(Greeting.First,"Pilot","M80",true).German=="Willkommen an Bord der M80, Commander Pilot.","offline callsign preserves model");
        check(Greeting.Call(Greeting.First,"Entrophie","Unknown Model",true).German=="Willkommen an Bord, Commander Entrophie.","unavailable ship preserves callsign");
        var custom=Greeting.Call(Greeting.First,"Pilot","Twilight");
        check(Greeting.Sound(custom,custom.German,true)=="free:"+custom.German,"free names when eSpeak is enabled");
        var previous=GreetingOptions.Parse("{\"First\":true,\"Callsign\":\"Entrophie\",\"Minutes\":5,\"Room\":false}");
        check(previous.IncludeModel&&previous.First&&!previous.Room&&previous.Minutes==5&&previous.Callsign=="Entrophie","upgrade retains settings");
        check(!GreetingOptions.Parse(JsonSerializer.Serialize(previous with{IncludeModel=false})).IncludeModel,"model opt out persisted");
        var all=Catalog.Base().ToList();
        check(all.All(v=>BoardingModel.Resolve(v.Maker+" "+v.Name,v.Maker,v.Key)==v.Name),"all catalog names preserve variants");
        check(all.All(v=>new BoardingNames(v.Name,"Entrophie").Phones(true)?.Length>30&&
            new BoardingNames(v.Name,"Entrophie").Phones(false)?.Length>30),"all catalog names have local DE and EN phones");
        var b=new BoardingMonitor();
        var f=new TelemetryStreamResponse{Game=new(){State=GameState.InGame},Header=new(){Sequence=1},
            Actor=new(){State=new(){Locomotion=ActorLocomotionState.OnFoot}}};
        b.Observe(f,0,1);
        f.Header.Sequence++;f.Actor.State.Locomotion=ActorLocomotionState.Seated;f.Actor.State.CrewRole=ActorCrewRole.Pilot;
        f.Vehicle=new(){State=new(){Type=VehicleType.Spaceship,ClassName="ANVL_Asgard",Name="Anvil Asgard"}};
        b.Observe(f,1,1);f.Header.Sequence++;
        check(b.Observe(f,2,1)==Greeting.First&&b.CurrentModel=="Asgard","confirmed Asgard");
        f.Header.Sequence++;f.Actor.State.Locomotion=ActorLocomotionState.OnFoot;b.Observe(f,3,1);
        check(b.CurrentModel==""&&b.Manual(3,1)==null,"no stale model after standing");
        b.Gap();check(b.CurrentModel=="","no model across gaps");
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
namespace Clin.FlightAssist;
public record Vessel(string Maker,string Name,string Key)
{
    public override string ToString()=>Maker+"   /   "+Name;
}
public static class Catalog
{
    // Display labels are local identifiers until a game class is received.
    private const string Seed="""
AEGS|Aegis|Avenger Titan,Avenger Titan Renegade,Avenger Stalker,Avenger Warlock,Eclipse,Gladius,Gladius Valiant,Gladius Pirate,Hammerhead,Idris-M,Idris-P,Javelin,Nautilus,Reclaimer,Redeemer,Retaliator,Sabre,Sabre Comet,Sabre Firebird,Sabre Peregrine,Sabre Raven,Vanguard Harbinger,Vanguard Hoplite,Vanguard Sentinel,Vanguard Warden,Vulcan
ANVL|Anvil|Arrow,Asgard,Auxilia,Ballista,C8 Pisces,C8R Pisces Rescue,C8X Pisces Expedition,Carrack,Carrack Expedition,Centurion,F7A Hornet Mk I,F7A Hornet Mk II,F7C Hornet Mk I,F7C Hornet Mk II,F7C-M Super Hornet Mk I,F7C-M Super Hornet Mk II,F7C-R Hornet Tracker Mk I,F7C-R Hornet Tracker Mk II,F7C-S Hornet Ghost Mk I,F7C-S Hornet Ghost Mk II,F8C Lightning,Gladiator,Hawk,Hurricane,Liberator,Paladin,Spartan,Terrapin,Terrapin Medic,Valkyrie,Valkyrie Liberator
ARGO|Argo|ATLS,ATLS GEO,ATLS IKTI,CSV-SM,CSV-FM,MOLE,MOLE Carbon,MOLE Talus,Moth,MPUV Cargo,MPUV Personnel,MPUV Tractor,RAFT,SRV
BANU|Banu|Defender,Merchantman
CNOU|Consolidated Outland|Mustang Alpha,Mustang Alpha Vindicator,Mustang Beta,Mustang Delta,Mustang Gamma,Mustang Omega,Nomad,Pioneer
CRUS|Crusader|A1 Spirit,A2 Hercules,C1 Spirit,C2 Hercules,E1 Spirit,Intrepid,M2 Hercules,Mercury Star Runner,Ares Inferno,Ares Ion,Genesis Starliner
DRAK|Drake|Buccaneer,Caterpillar,Caterpillar Pirate,Caterpillar Best In Show,Corsair,Cutlass Black,Cutlass Blue,Cutlass Red,Cutlass Steel,Cutter,Cutter Rambler,Cutter Scout,Dragonfly Black,Dragonfly Yellowjacket,Golem,Herald,Ironclad,Ironclad Assault,Kraken,Kraken Privateer,Mule,Vulture
GRIN|Greycat|PTV,ROC,ROC-DS,STV,UTV,MDU,MFC
ESPR|Esperia|Blade,Glaive,Prowler,Prowler Utility,Talon,Talon Shrike
GAMA|Gatac|Railen,Syulen
KRIG|Kruger|P-52 Merlin,P-72 Archimedes,P-72 Archimedes Emerald,L-21 Wolf
MISC|MISC|Endeavor,Expanse,Fortune,Freelancer,Freelancer DUR,Freelancer MAX,Freelancer MIS,Hull A,Hull B,Hull C,Hull D,Hull E,Odyssey,Prospector,Reliant Kore,Reliant Mako,Reliant Sen,Reliant Tana,Starfarer,Starfarer Gemini,Starlancer MAX,Starlancer TAC,Starlancer BLD
MRAI|Mirai|Fury,Fury LX,Fury MX,Guardian,Guardian QI,Guardian MX,Pulse,Pulse LX,Razor,Razor EX,Razor LX
ORIG|Origin|85X,100i,125a,135c,300i,315p,325a,350r,400i,600i Explorer,600i Touring,890 Jump,G12,G12a,G12r,M50,X1,X1 Force,X1 Velocity
RSI|RSI|Apollo Medivac,Apollo Triage,Arrastra,Aurora CL,Aurora ES,Aurora LN,Aurora LX,Aurora MR,Constellation Andromeda,Constellation Aquila,Constellation Phoenix,Constellation Phoenix Emerald,Constellation Taurus,Galaxy,Lynx,Mantis,Meteor,Orion,Perseus,Polaris,Salvation,Scorpius,Scorpius Antares,Ursa,Ursa Fortuna,Ursa Medivac,Zeus Mk II CL,Zeus Mk II ES,Zeus Mk II MR
TMBL|Tumbril|Cyclone,Cyclone AA,Cyclone MT,Cyclone RC,Cyclone RN,Cyclone TR,Nova,Ranger CV,Ranger RC,Ranger TR,Storm,Storm AA
XNAA|Aopoa|Khartu-al,Nox,Nox Kue,San'tok.yāi
VNCL|Vanduul|Scythe
""";
    public static string Norm(string text)=>new string(text.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
    public static IEnumerable<Vessel> Base()
    {
        foreach(string row in Seed.Split('\n'))
        {
            var f=row.Trim().Split('|');
            foreach(string name in f[2].Split(','))yield return new(f[1],name,"@"+f[0]+"_"+Norm(name));
        }
    }
    public static IEnumerable<Vessel> Read(JsonElement root)
    {
        foreach(var row in root.GetProperty("data").EnumerateArray())
        {
            string? Field(string k)=>row.TryGetProperty(k,out var v)&&v.ValueKind==JsonValueKind.String?v.GetString():null;
            var key=Field("class_name");var name=Field("name")??Field("game_name");
            if(key is not {Length:>0 and <=120}||name is not {Length:>0 and <=160}||!key.Contains('_'))continue;
            var maker=key.Split('_')[0];
            if(row.TryGetProperty("manufacturer",out var m)&&m.ValueKind==JsonValueKind.Object&&m.TryGetProperty("name",out var label)&&label.ValueKind==JsonValueKind.String)maker=label.GetString()!;
            yield return new(maker,name,key);
        }
    }
}

using System;
using System.Collections.Generic;
namespace Clin.FlightAssist;
public static class HudRules
{
    public static readonly string[] Names={"","Landeassistent","Fluglage","Geschwindigkeit","Höhenmesser","Vertikalgeschwindigkeit","Boost","Treibstoff","Flugmodus","Flugphase","Schiffsstatus","Gefahren","Raketenwarnung","Annäherung","Treibstoffwarnung","Sauerstoffwarnung","Systemwarnung","Quantum Travel","Lokale Uhr","Sitzungsdauer","Flugzeit","Stoppuhr","Countdown","Erinnerung","Kontostand","Geldtransfer","Sitzungsertrag","Stundenertrag","Raffinerie","Mission","Missionszeit","Performance","Verbindung","Copilot","Letzte Ansage","Vitalwerte"};
    public static readonly Dictionary<string,int[]> Layouts=new(){
        ["Landing HUD"]=new[]{1},["Flight HUD"]=new[]{3,4,6,8},["Quantum HUD"]=new[]{17,18},
        ["Industrial HUD"]=new[]{24,26,27,28},["Combat HUD"]=new[]{6,11,36},["Minimal HUD"]=new[]{18,11}};
    public static string Time(double seconds)
    {
        if(!double.IsFinite(seconds)||seconds>3155760000)return "—";
        long n=(long)Math.Ceiling(Math.Max(0,seconds));
        return $"{n/3600:00}:{n/60%60:00}:{n%60:00}";
    }
    public static string Remaining(long? end,long now)=>end is >0?Time((end.Value-(double)now)/1000):"—";
    public static bool Threat(FlightSample? s,bool missile,bool quiet)=>s is {Active:true,Landed:false}&&
        (missile?s.Missile>=3:!quiet&&s.Proximity>=3);
}

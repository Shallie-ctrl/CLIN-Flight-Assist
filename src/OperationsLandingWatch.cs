using System;

namespace Clin.FlightAssist;

// An informational landing page. Never begin a HangarAssist session, create
// a mark, record an ATC grant, fire a call or request a window capture here.
internal sealed class LandingWatch
{
    string? ship,pilot;
    int gear;
    ulong previous;
    double last=-1,descent=-1,until=-1;
    bool gearApproach,suppressed;

    public void Reset(bool cancel=false)
    {
        ship=pilot=null;gear=0;previous=0;last=descent=until=-1;
        gearApproach=false;suppressed=cancel;
    }

    // Same thresholds as the flight log. Only a trend at the current velocity.
    internal static string? Trend(FlightSample s)
    {
        if(!HangarAssist.CanStart(s)||!FlightValidity.Radar(s.Radar,s.Data!.Quantum)||s.Radar>=150||
           s.Vertical>=0||s.Speed < -s.Vertical)return null;
        double sink=-s.Vertical,horizontal=Math.Sqrt((s.Speed-sink)*(s.Speed+sink));
        return "Aufsetztendenz · "+(sink<=2&&horizontal<=5?"sanft":sink>=6?"hart":"normal");
    }

    public HangarView? Update(HangarOptions o,FlightSample? frame,string? player,ulong seq,double now,HangarView? active)
    {
        if(!o.Enabled||!o.LandingWatch||!HangarAssist.CanStart(frame)||!double.IsFinite(now)||now<0){
            Reset();return active;
        }
        var s=frame!;
        if(last>=0&&(now<last||now-last>1.001||seq<previous||s.ShipClass!=ship||pilot!=player))
            Reset();
        if(last<0||seq!=previous){
            bool extending=gear is 1 or 4&&s.Gear is 2 or 3;
            bool retracting=gear is 2 or 3&&s.Gear is 1 or 4;
            last=now;previous=seq;ship=s.ShipClass;pilot=player;gear=s.Gear;
            bool low=FlightValidity.Radar(s.Radar,s.Data!.Quantum)&&s.Radar<600;
            bool descending=low&&s.Speed<120&&s.Vertical< -2&&s.Speed>=-s.Vertical;
            if(retracting||s.Vertical>5){
                until=descent=-1;gearApproach=suppressed=false;
            }else{
                if(!descending||extending)suppressed=false;
                if(extending)gearApproach=true;
                if(!descending||suppressed)descent=-1;
                else if(descent<0)descent=now;
                if(gear is not (2 or 3))gearApproach=false;
                if(gearApproach||descent>=0&&now-descent>=.7)until=now+7;
            }
        }
        string? hint=Trend(s);
        if(active!=null)return active with{LandingHint=hint};
        if(now>=until)return null;
        var view=HangarAssist.Build(o,o.Select(s.ShipClass),s.Speed,s.Gear,null);
        return view with{Mode="LANDEANFLUG",Cue=gearApproach?"Fahrwerk · ohne Peilung":"Sinkflug · ohne Peilung",LandingHint=hint};
    }
}

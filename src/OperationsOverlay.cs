using System;

namespace Clin.FlightAssist;

// Local rendering metadata only. Never part of HangarView or the device feed.
internal readonly record struct HudLabel(double X,double Y,double CenterY,double Width,double Height,double Score)
{
    internal bool Valid=>X is >=0 and <=1&&Y is >=0 and <=1&&CenterY is >=0 and <=1&&
        Width is >0 and <=.65&&Height is >0 and <=.25&&Score is >=0 and <=1;
    internal string Offset
    {
        get
        {
            static string Axis(double v,string low,string high)=>Math.Abs(v-.5)<.008?"mittig":
                $"{Math.Abs(v-.5)*100:0.0} % "+(v<.5?low:high);
            return Axis(X,"links","rechts")+"  ·  "+Axis(Y,"oben","unten");
        }
    }
}

internal sealed record CockpitLayer(HangarView Guide,HudLabel? Label,bool ImageOnly);
internal sealed class CockpitOverlay
{
    double? armed,started;
    public bool Testing=>armed.HasValue;
    public void Start(double now){if(double.IsFinite(now)){armed=now;started=null;}}
    public void Stop()=>armed=started=null;
    public CockpitLayer? Render(double now,bool front,double aspect,HangarOptions options,bool hidden,
        bool sharing,HangarView? live,Aim? point,HudLabel? label,bool imageAllowed)
    {
        if(!options.Enabled||!options.Overlay||hidden||!double.IsFinite(now)){Stop();return null;}
        if(sharing||live!=null||armed is double since&&(now<since||now-since>=45&&started==null))Stop();
        if(started is double t&&(now<t||now-t>=15))Stop();
        if(!front||!(aspect is >0 and <=10))return null;
        if(Testing)
        {
            started??=now;
            double seconds=now-started.Value;
            var mark=new HudLabel(.5+.235*Math.Sin(.8*seconds),.5-.14*Math.Cos(seconds),
                .465-.14*Math.Cos(seconds),.115,.021,1);
            var aim=Aim.FromImage(mark.X,mark.Y,aspect,options.Fov,null);
            var demo=HangarAssist.Build(options,options.Profile,0,0,aim,practice:true,optical:true)
                with{Mode="OVERLAY-TEST",Cue=$"Beispielziel · {Math.Ceiling(15-seconds):0} s",Color="#FFCF80"};
            return new(demo,mark,true);
        }
        if(live!=null)return new(live,sharing&&point!=null&&live.Yaw!=null?label:null,false);
        if(!sharing||!imageAllowed)return null;
        var local=HangarAssist.Build(options,options.Profile,0,0,point,optical:true) with{Mode="NUR BILD"};
        return new(local,point==null?null:label,true);
    }
}

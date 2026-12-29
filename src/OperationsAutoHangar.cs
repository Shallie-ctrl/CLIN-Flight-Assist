using System;
using System.Collections.Generic;
using System.Linq;

namespace Clin.FlightAssist;

// BGRA counterpart of the manual preview detector. No external OCR or browser is needed.
internal sealed class AutoHangarFinder
{
    // The two normalized HANGAR templates match those used by Displays/Tracker.html.
    static readonly double[] Word=Filter("454464577547756668986336752589855667768a967aa8989a987459a738a898789988aba88bbaa99989957ab969a8998aaaaaabba9baabaaa89a79bbb79bab7789abbbbbbbaa9ba9a9aa8bb9a8a9797668aaa8679a98997789a9897577863665556763245666753345543343323212265334432346764322111111333210000"),Printed=Filter("b339626c525b53954aca4228b428ccb6b339628b725c83958a698339b528969ab43a6398835ba496a52442498728725bcbbc649593599696a435535969389699c87b65a7a4596996a45bb37a7a38bbb5b33967bab6594aa6a535a49bab5875a5b3396963785938c58a68a4a539787398b3397a425a6936c54aca55a32789726b");
    static readonly double[] Fractions={.45,.485,.515,.54,.56,.58,.61,.66,.69,.715,.735};
    static double[] Filter(string text)
    {
        var v=text.Select(c=>(double)Convert.ToInt32(c.ToString(),16)).ToArray();
        for(int j=0;j<256;j+=32)
        {
            double mean=0;
            for(int i=j;i<j+32;i++)mean+=v[i]/32;
            for(int i=j;i<j+32;i++)v[i]-=mean;
        }
        double norm=Math.Sqrt(v.Sum(x=>x*x));
        return v.Select(x=>x/norm).ToArray();
    }
    sealed class Region
    {
        public int L,R,T,B,Count,Tint;
        public int Width=>R-L+1;
        public int Height=>B-T+1;
    }
    readonly List<Region> lines=new(),regions=new();
    readonly List<HudLabel> hits=new();
    HudLabel? prior;
    double last=-1,seen=-1,vx,vy;
    int count;
    void Reset(){prior=null;vx=vy=count=0;}
    internal HudLabel? Track(double t,IReadOnlyList<HudLabel> candidates)
    {
        if(!double.IsFinite(t)||t<0){Reset();return null;}
        if(t==last)return null;
        if(t<last||t-seen>.28)Reset();
        last=t;
        double dt=t-seen;
        bool locked=count>=3;
        HudLabel? best=null;
        foreach(var c in candidates)
        {
            if(!c.Valid||c.Score<(locked?.50:.52))continue;
            if(prior is {} old)
            {
                double dx=c.X-old.X-vx*dt,dy=c.CenterY-old.CenterY-vy*dt;
                if(Math.Abs(c.Height-old.Height)>=old.Height*.65||Math.Abs(c.Width-old.Width)>=old.Width*.55||
                   Math.Sqrt(dx*dx+dy*dy)>=Math.Min(.16,.035+.65*dt))continue;
            }
            if(best==null||best.Value.Score<c.Score)best=c;
        }
        if(best is not {} hit){if(!locked)Reset();return null;}
        foreach(var c in candidates)
        {
            double dx=c.X-hit.X,dy=c.CenterY-hit.CenterY;
            if(c.Valid&&c.Score>=.50&&hit.Score-c.Score<.08&&dx*dx+dy*dy>.035*.035){Reset();return null;}
        }
        if(prior is {} prev&&dt>0)
        {
            double dx=hit.X-prev.X,dy=hit.CenterY-prev.CenterY;
            vx=Math.Clamp(.65*vx+.35*dx/dt,-.7,.7);
            vy=Math.Clamp(.65*vy+.35*dy/dt,-.7,.7);
            if(locked)hit=hit with{X=hit.X-.22*dx,CenterY=hit.CenterY-.22*dy,Y=hit.Y-.22*dy};
        }
        if(!hit.Valid){Reset();return null;}
        prior=hit;seen=t;count=Math.Min(3,count+1);
        return count==3?hit:null;
    }

    public HudLabel? Scan(byte[] p,int stride,int left,int top,int width,int height,double stamp,double offset)
    {
        if(width<160||height<120||stride<width||left<0||left>stride-width||top<0||
           (long)top+height>p.Length/4/stride||!(offset is >=0 and <=4)){Reset();return null;}
        // Keep the label spacing comparable on 1440p, ultrawide and 4K without allocating another frame.
        int step=Math.Max(1,Math.Max(width/1280,height/960)),w=width/step,h=height/step;
        int gap=w<640?5:Math.Clamp((int)Math.Round(w/48d),14,32);
        lines.Clear();regions.Clear();hits.Clear();
        for(int y=0;y<=h;y++)
        {
            for(int k=lines.Count-1;k>=0;k--)
            {
                var a=lines[k];
                if(y!=h&&a.B>=y-1)continue;
                lines.RemoveAt(k);
                int bw=a.Width,bh=a.Height;
                double density=(double)a.Count/(bw*bh);
                if(bh>=5&&bh<=Math.Max(28,w/17)&&bw>=5.35*bh&&bw<=14.2*bh&&density is >=.13 and <=.91&&
                    a.Tint>=16*a.Count&&regions.Count<512)regions.Add(a);
            }
            if(y==h)break;
            int l=-1,r=-1,n=0,tint=0;
            for(int x=0,i=((top+y*step)*stride+left)*4;x<=w;x++,i+=4*step)
            {
                if(x<w)
                {
                    int g=p[i+1],red=p[i+2],b=p[i];
                    if(g>=141&&g-red>49&&b-red>34&&g>=b-9)
                    {
                        if(l<0)l=x;
                        n++;r=x;tint+=g-b;continue;
                    }
                    if(x-r<gap)continue;
                }
                if(l<0)continue;
                if(n>=4&&r-l>=9&&r-l<=Math.Max(112,w*.34))
                {
                    Region? found=null;
                    for(int j=lines.Count-1;j>=0;j--)
                    {
                        var z=lines[j];
                        if(z.B==y||Math.Min(z.R,r)-Math.Max(z.L,l)<(r-l)*.4||
                            Math.Abs(z.L-l)+Math.Abs(z.R-r)>Math.Max(9,(r-l)*.69))continue;
                        found=z;break;
                    }
                    if(found==null){found=new(){L=l,R=r,T=y};lines.Add(found);}
                    found.L=Math.Min(found.L,l);found.R=Math.Max(found.R,r);found.B=y;
                    found.Count+=n;found.Tint+=tint;
                }
                l=-1;n=tint=0;
            }
        }
        foreach(var a in regions.OrderBy(a=>Math.Abs((double)a.Tint/a.Count-32)).Take(40))
        {
            int bw=a.Width,bh=a.Height;
            double best=0;
            foreach(double f in Fractions)
            {
                double tw=f*bw;
                if(tw<24||tw/bh is <3 or >6.8)continue;
                for(int dx=-1;dx<=1;dx++)for(int dy=-1;dy<=1;dy++)
                {
                    double sq=0,d0=0,d1=0;
                    for(int j=0,k=0;j<8;j++)
                    {
                        int row=(top+Math.Clamp(a.T+dy+(int)((j+.5)*bh/8),0,h-1)*step)*stride+left;
                        double sum=0;
                        for(int q=0;q<32;q++,k++)
                        {
                            int col=Math.Clamp((int)Math.Floor(a.L+bw+dx-tw+(q+.5)*tw/32),0,w-1);
                            int i=(row+col*step)*4;
                            double v=p[i+1]-.28*p[i+2];
                            sum+=v;sq+=v*v;d0+=Word[k]*v;d1+=Printed[k]*v;
                        }
                        sq-=sum*sum/32;
                    }
                    if(sq>=190*190)best=Math.Max(best,Math.Max(d0,d1)/Math.Sqrt(sq));
                }
            }
            if(best<.5)continue;
            double cy=(a.T+bh*.5)/h;
            hits.Add(new((a.L+bw*.5)/w,cy+offset*bh/h,cy,(double)bw/w,(double)bh/h,Math.Min(1,best)));
        }
        return Track(stamp,hits);
    }
}

// Automatic capture is independent of the ATC preference and never owns manual preview sessions.
internal sealed class AutoHangarGate
{
    internal bool Paused {get;private set;}
    internal bool Following {get;private set;}
    internal bool HadFeed {get;private set;}
    internal void Pause(){Paused=true;Following=false;}
    internal void Resume(){Paused=false;HadFeed=false;}
    internal void Release()=>Following=false;
    internal void Acquire()=>Following=true;
    internal bool Ready(HangarOptions o,bool allowed,bool otherSource,bool menu,bool hasFeed,FlightSample? pilot)
    {
        if(!o.AutoTrack||!o.Enabled||!allowed||Paused||otherSource||menu)return false;
        if(hasFeed)HadFeed=true;
        return hasFeed?HangarAssist.CanStart(pilot):!HadFeed;
    }
    internal static HudLabel? Fresh(HudLabel? mark,double age,bool sameWindow)=>
        sameWindow&&age is >=0 and <.4&&mark is {Valid:true}?mark:null;
}

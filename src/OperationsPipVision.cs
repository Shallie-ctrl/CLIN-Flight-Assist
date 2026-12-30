using System;
using System.Diagnostics;

namespace Clin.FlightAssist;

// Coordinates are relative to the game client. No image, window handle or key state in a layout.
public sealed record MeterAnchor(double X,double Y,double Unit);
public sealed record PipLayout(double Aspect,MeterAnchor Weapons,MeterAnchor Engines,MeterAnchor Shields)
{
    public static readonly PipLayout Cockpit=new(1568d/650,
        new(294d/1568,590d/650,8.05/650),new(350d/1568,583d/650,7.88/650),new(403d/1568,576d/650,7.58/650));
    public static PipLayout FromIcons(double aspect,MeterAnchor weapons,MeterAnchor engines,MeterAnchor shields)
    {
        // Perspective can change the spacing across the panel. Keep separate first
        // estimates for the left and right columns until the pilot confirms the scale.
        double left=(engines.X-weapons.X)*aspect/7,right=(shields.X-engines.X)*aspect/7;
        return new(aspect,weapons with{Unit=left},engines with{Unit=(left+right)*.5},shields with{Unit=right});
    }
    public bool Fits(int w,int h)
    {
        bool InView(MeterAnchor? m)=>m!=null&&m.X is >.01 and <.99&&m.Y is >.03 and <.99&&
            m.Unit*h is >=4 and <=200&&m.Unit<.075;
        bool Pair(MeterAnchor l,MeterAnchor r)=>(r.X-l.X)*Aspect/l.Unit is >4.3 and <10.5&&
            Math.Abs((r.Y-l.Y)/(r.X-l.X)/Aspect)<.36&&l.Unit/r.Unit is >.72 and <1.4;
        return Aspect is >.4 and <6&&Math.Abs(w/(double)h/Aspect-1)<.025&&
            InView(Weapons)&&InView(Engines)&&InView(Shields)&&Pair(Weapons,Engines)&&Pair(Engines,Shields);
    }
}
public sealed record PipValues(int? Weapons,int? Engines,int? Shields);
public enum MeterStatus { Seek, Calibration, Foreground, Window }
public sealed record PipObservation(long Stamp,PipValues? Values,MeterStatus Status=MeterStatus.Seek)
{
    public bool Current=>Stopwatch.GetElapsedTime(Stamp).TotalMilliseconds is >=0 and <650;
}

// A changed or missing reading blanks that column at once. Three successive independent
// frames are needed to republish it. Calibrations and seat sessions never share history.
internal sealed class PipStability
{
    PipValues? a,b;
    long previous;
    public PipObservation Push(long stamp,PipValues? v)
    {
        if(stamp<=previous||Stopwatch.GetElapsedTime(previous,stamp).TotalSeconds>.55)a=b=null;
        previous=stamp;
        static int? Stable(int? x,int? y,int? z)=>x==y&&y==z?z:null;
        var result=v==null?null:new PipValues(Stable(a?.Weapons,b?.Weapons,v.Weapons),
            Stable(a?.Engines,b?.Engines,v.Engines),Stable(a?.Shields,b?.Shields,v.Shields));
        a=b;b=v;
        return new(stamp,result is {Weapons:null,Engines:null,Shields:null}?null:result);
    }
}

// Read only the three blue stacks above the white subsystem icons. The height of
// an ordinary slot is the unit. Dividers can disappear inside a multi-unit block.
internal sealed class PipVision
{
    readonly byte[] pixels;
    readonly int stride,left,top,w,h;
    readonly bool valid;
    public PipVision(byte[] bgra,int stride,int x,int y,int width,int height)
    {
        pixels=bgra;this.stride=stride;left=x;top=y;w=width;h=height;
        valid=x>=0&&y>=0&&width>=320&&height>=200&&(long)x+width<=stride&&
            ((long)y+height)*stride<=bgra.Length/4;
    }
    int Offset(double x,double y)
    {
        int col=(int)Math.Round(x),row=(int)Math.Round(y);
        return (uint)col<w&&(uint)row<h?4*((top+row)*stride+left+col):-1;
    }
    bool White(double x,double y)
    {
        int i=Offset(x,y);
        return i>=0&&pixels[i]>170&&pixels[i+1]>151&&pixels[i+2]>136;
    }
    // Fit a compact bright symbol surrounded by a dark button. No global scene search.
    (double X,double Y)? Icon(MeterAnchor m)
    {
        double u=m.Unit*h,px=m.X*w,py=m.Y*h,step=Math.Max(1,u*.19);
        double best=0,bx=0,by=0;
        for(int dy=-10;dy<=10;dy++)
        for(int dx=-13;dx<=13;dx++){
            double x=px+dx*step,y=py+dy*step;
            if(x<3*u||x>=w-3*u||y>=h-u||y<3*u)continue;
            int center=0,outer=0;
            for(int j=-2;j<=2;j++){
                double row=y+j*u*.235;
                for(int k=-2;k<=2;k++)if(White(x+k*u*.23,row))center++;
                for(int dir=-1;dir<=1;dir+=2)
                    if(White(x+dir*1.45*u,row)||White(x+dir*2.08*u,row))outer++;
            }
            if(center<6||outer>1)continue;
            double score=center-outer*4-.045*(dx*dx+dy*dy);
            if(score>best){best=score;bx=x;by=y;}
        }
        return best>2?(bx,by):null;
    }
    // Sample seven parallel lanes along the perspective of the panel. Require blue
    // fill, not just brightness. Ignore thin selection outlines and the side gauges.
    (int Blue,int Light,int Mean) Row(double cx,double y,double u,double slope)
    {
        int blue=0,light=0,luma=0;
        for(int k=-3;k<=3;k++){
            double offset=k*.475*u;
            int i=Offset(cx+offset,y+offset*slope);
            if(i<0)continue;
            int b=pixels[i],g=pixels[i+1],r=pixels[i+2];
            if(b>=155&&g>=124&&b-r>=29&&g-r>=14&&b+10>=g)blue++;
            if(g>=126&&b>=145)light++;
            luma+=g;
        }
        return (blue,light,luma/7);
    }
    double Height(double x,double y,double u,double slope)
    {
        if(x-2*u<0||x+2*u>=w)return 0;
        int bottom=-1,last=-1,bright=0;
        int end=Math.Max(1,(int)(y-22.8*u)),gap=(int)Math.Ceiling(.4*u);
        for(int row=(int)Math.Round(y-.65*u);row>=end;row--){
            var line=Row(x,row,u,slope);
            if(bottom<0){
                if(row<y-2*u)return 0;
                if(line.Blue<5)continue;
                if(row>y-.83*u||Row(x,row+.38*u,u,slope).Light>2)return 0;
                bottom=row;
            }
            if(line.Blue>=5){
                last=row;bright++;
            }else if(row<last-gap)break;
        }
        if(last<=end+gap||bottom<0||last<0)return 0;
        // A missing band followed by another blue band is an occlusion, not a shorter stack.
        for(int i=1;i<=32;i++)
            if(Row(x,last-u*i*.33,u,slope).Blue>=5)return 0;
        int height=bottom-last+1;
        if(height<.45*u||bright<height*.55||height>20.4*u)return 0;
        // Thin separators often survive downsampling only as a dip in green.
        // Look inside the stack, excluding its two outer edges.
        if(height>2.5*u){
            bool divided=false;
            for(int row=last+(int)Math.Ceiling(.5*u);row<=bottom-.5*u;row++){
                int flank=Math.Min(Row(x,row-.35*u,u,slope).Mean,Row(x,row+.35*u,u,slope).Mean);
                if(flank-Row(x,row,u,slope).Mean>=17){divided=true;break;}
            }
            if(!divided)return 0;
        }
        return height;
    }
    public PipValues? Scan(PipLayout profile)=>Measure(profile,null,out _);
    // Optional manual reference counts are used only during calibration, never at runtime.
    public PipValues? Measure(PipLayout profile,PipValues? reference,out PipLayout? adjusted)
    {
        adjusted=null;
        if(!valid||!profile.Fits(w,h))return null;
        var m=new[]{profile.Weapons,profile.Engines,profile.Shields};
        var expected=new[]{reference?.Weapons,reference?.Engines,reference?.Shields};
        var values=new int?[3];double dx=0,dy=0;int good=0;
        double slope=(m[2].Y-m[0].Y)*h/((m[2].X-m[0].X)*w);
        for(int j=0;j<3;j++){
            var a=m[j];double u=a.Unit*h;
            if(Icon(a) is not {} point)return null;
            double tx=point.X-a.X*w,ty=point.Y-a.Y*h;
            if(j==0){dx=tx;dy=ty;}
            else if(Math.Abs(tx-dx)>1.05*u||Math.Abs(ty-dy)>.86*u)return null;
            double height=Height(point.X,point.Y,u,slope);
            if(height==0)continue;
            // Each stack loses a fraction of a slot to the dark edge at its base.
            double levels=height/u+.103;
            if(reference!=null){
                if(expected[j] is not (>=1 and <=20))return null;
                int n=expected[j]!.Value;
                double calibrated=height/(n-.103);
                if(calibrated/u is <.75 or >1.28)return null;
                // With only one or two active slots the edge error dominates.
                double refined=n<=2&&Math.Abs(levels-n)<.2?u:calibrated;
                m[j]=new(point.X/w,point.Y/h,refined/h);
                levels=n;
            }
            int rounded=(int)Math.Round(levels);
            if(rounded is <1 or >20||Math.Abs(levels-rounded)>.30)continue;
            values[j]=rounded;good++;
        }
        if(reference!=null&&good==3)adjusted=new(profile.Aspect,m[0],m[1],m[2]);
        return good<2?null:new(values[0],values[1],values[2]);
    }
}

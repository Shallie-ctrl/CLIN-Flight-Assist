using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace Clin.FlightAssist;

// An external WPF instrument. The drawing is never attached to the game's renderer.
internal sealed class HangarCanvas:FrameworkElement
{
    HangarView? view;
    double speed,vertical;
    int gear;
    double? radar;
    readonly bool desktop;
    HudLabel? label;
    bool imageOnly;
    public HangarCanvas(bool desktop=false){this.desktop=desktop;ClipToBounds=true;IsHitTestVisible=false;}
    public void Show(HangarView? value,double v=0,double vz=0,int g=0,double? height=null,HudLabel? mark=null,bool only=false)
    {
        if(value==view&&v==speed&&vertical==vz&&g==gear&&height==radar&&label==mark&&imageOnly==only)return;
        label=mark;imageOnly=only;
        view=value;speed=v;vertical=vz;gear=g;radar=height;InvalidateVisual();
    }
    static readonly Typeface Face=new(new FontFamily("Segoe UI"),FontStyles.Normal,FontWeights.SemiBold,FontStretches.Normal);
    static readonly Brush Panel=new SolidColorBrush(Color.FromArgb(210,5,17,26)),Line=new SolidColorBrush(Color.FromArgb(110,149,190,218));
    protected override void OnRender(DrawingContext dc)
    {
        double w=ActualWidth,h=ActualHeight;
        if(w<160||h<100)return;
        if(!desktop)dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(6,17,27)),null,new Rect(0,0,w,h));
        double cx=w/2,cy=h/2,unit=Math.Clamp(Math.Min(w/920,h/480),.75,2.4);
        void Text(string s,double x,double y,double size,Brush ink,double width)
        {
            var t=new FormattedText(s,CultureInfo.CurrentCulture,FlowDirection.LeftToRight,Face,size,ink,
                VisualTreeHelper.GetDpi(this).PixelsPerDip){MaxTextWidth=width,MaxLineCount=1,Trimming=TextTrimming.CharacterEllipsis,TextAlignment=TextAlignment.Center};
            dc.DrawText(t,new Point(x-width/2,y-t.Height/2));
        }
        if(view is not {} a){Text("Hangar Assist   /   Bereit für die Übung",cx,cy,15,Brushes.LightSteelBlue,w);return;}
        var color=new SolidColorBrush((Color)ColorConverter.ConvertFromString(a.Color));
        double ratio=Math.Clamp(a.GuideWidth/100d,.2,1);
        // Keep a visible subpixel outline in the small preview. Scale only the corridor.
        var corridor=new Pen(color,Math.Max(.7,1.8*unit*ratio));
        var pen=new Pen(color,Math.Max(1,1.8*unit*Math.Max(.62,ratio)));var rim=new Pen(Line,unit);
        dc.PushOpacity(a.Alpha);
        double focal=cx/Math.Tan(a.Fov*Math.PI/360);
        if(a.Yaw is double yaw)
        {
            double factor=Math.PI/180;
            double endX=cx+Math.Tan(Math.Clamp(yaw,-85,85)*factor)*focal;
            double endY=cy+Math.Tan(Math.Clamp(a.Pitch??0,-85,85)*factor)*focal/Math.Cos(Math.Min(85,Math.Abs(yaw))*factor);
            bool outside=endX<12||endX>w-12||endY<12||endY>h-12||Math.Abs(yaw)>85;
            double x=Math.Clamp(endX,20,w-20),y=Math.Clamp(endY,20,h-20);
            if(outside)
            {
                bool vert=(endY<12||endY>h-12)&&endX>=12&&endX<=w-12;
                double d=vert?Math.Sign(endY-cy):Math.Sign(yaw==0?1:yaw);
                if(vert)dc.PushTransform(new RotateTransform(90,x,y));
                for(int i=0;i<3;i++)
                {
                    double px=x-i*11*unit*d;
                    dc.DrawLine(pen,new Point(px-8*unit*d,y-9*unit),new Point(px,y));
                    dc.DrawLine(pen,new Point(px-8*unit*d,y+9*unit),new Point(px,y));
                }
                if(vert)dc.Pop();
            }
            else
            {
                double size=label!=null?Math.Min(w,h)*.23:cy*(desktop?.62:.5);
                double gate=a.Meters is double m?Math.Clamp(60/Math.Max(1,m),.09,.52):.12;
                dc.PushOpacity(.62+.38*ratio);
                for(int j=0;j<7;j++)
                {
                    double u=j/6d,k=1/(1+u*(1/gate-1)),t=(1-k)/(1-gate);
                    dc.PushOpacity(.48+t*.52);
                    dc.DrawRoundedRectangle(null,corridor,new Rect(cx+(x-cx)*t-size*k*1.35,cy+(y-cy)*t-size*k,2.7*size*k,2*size*k),4,4);
                    dc.Pop();
                }
                if(a.Funnel)foreach(int sx in new[]{-1,1})foreach(int sy in new[]{-1,1})
                    dc.DrawLine(corridor,new Point(cx+sx*size*1.35,cy+sy*size),new Point(x+sx*size*gate*1.35,y+sy*size*gate));
                dc.Pop();
                if(label is {} box)
                {
                    double bx=w*box.X,by=h*box.CenterY,rx=w*box.Width/2+6*unit,ry=h*box.Height/2+5*unit;
                    for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)
                    {
                        var corner=new Point(bx+i*rx,by+j*ry);
                        dc.DrawLine(pen,corner,new Point(corner.X-i*10*unit,corner.Y));
                        dc.DrawLine(pen,corner,new Point(corner.X,corner.Y-j*6*unit));
                    }
                    if(a.Practice)Text("TEST",bx,by,12*unit,color,rx*2);
                }
                dc.DrawEllipse(null,label!=null?new Pen(Brushes.LightGoldenrodYellow,pen.Thickness):pen,new Point(x,y),6*unit,6*unit);
            }
        }
        dc.DrawLine(pen,new Point(cx-14*unit,cy),new Point(cx-5*unit,cy));
        dc.DrawLine(pen,new Point(cx+5*unit,cy),new Point(cx+14*unit,cy));
        dc.DrawLine(pen,new Point(cx,cy-5*unit),new Point(cx,cy+5*unit));
        if(a.Plan&&a.Right is double side&&a.Forward is double front&&w>=420)
        {
            double r=Math.Min(w*.115,72*unit),px=w-r-12*unit,py=cy;
            dc.DrawRoundedRectangle(Panel,rim,new Rect(px-r,py-r-22*unit,2*r,2*r+44*unit),8,8);
            dc.DrawEllipse(null,rim,new Point(px,py),r*.78,r*.78);
            dc.DrawLine(rim,new Point(px-r*.8,py),new Point(px+r*.8,py));
            dc.DrawLine(rim,new Point(px,py-r*.8),new Point(px,py+r*.8));
            double scale=r*.72/Math.Max(10,Math.Sqrt(side*side+front*front));
            dc.DrawRectangle(null,pen,new Rect(px+side*scale-5,py-front*scale-5,10,10));
            Text("▲",px,py,14*unit,Brushes.White,2*r);
            Text($"R {side:+0;-0;0}   V {front:+0;-0;0}",px,py-r-5*unit,11*unit,color,2*r);
            Text($"U {a.Down:+0;-0;0} m",px,py+r+4*unit,11*unit,color,2*r);
        }
        double band=Math.Min(620*unit,w-14),top=desktop?h*.105:24;
        dc.DrawRoundedRectangle(Panel,null,new Rect(cx-band/2,top-16*unit,band,32*unit),5,5);
        Text(a.Mode+"    /    "+a.Cue+(a.Meters==null?"":"    ·    ≈ "+HangarView.Dist(a.Meters)),cx,top,16*unit,color,band);
        if(label is {} sight)
        {
            double baseline=top+32*unit;
            string detail=sight.Offset+(a.Practice?"":$"  ·  Schrift {sight.Score*100:0}/100");
            dc.DrawRoundedRectangle(Panel,null,new Rect(cx-band/2,baseline-14*unit,band,28*unit),5,5);
            Text(detail,cx,baseline,14*unit,Brushes.White,band);
        }
        if(imageOnly){dc.Pop();return;}
        double bottom=desktop?h*.835:h-31;
        if(a.LandingHint is {} hint){
            double y=bottom-44*unit;
            dc.DrawRoundedRectangle(Panel,rim,new Rect(cx-band/2,y-13*unit,band,26*unit),5,5);
            Text(hint,cx,y,14*unit,hint.EndsWith("hart")?Brushes.Orange:Brushes.White,band);
        }
        dc.DrawRoundedRectangle(Panel,rim,new Rect(cx-band/2,bottom-27*unit,band,54*unit),5,5);
        Text($"{a.SpeedHint}    ·    {speed:0.#} / {a.Limit:0.#} m/s    ·    Bremsweg ≈ {a.Stop:0} m",cx,bottom-10*unit,16*unit,color,band);
        string state=gear switch{1=>"oben",2=>"fährt aus",3=>"unten",4=>"fährt ein",_=>"—"};
        Text($"Radar  {HangarView.Dist(radar)}    /    Vertikal  {vertical:+0.0;-0.0;0} m/s    /    Fahrwerk  {state}",cx,bottom+11*unit,13*unit,Brushes.White,band);
        dc.Pop();
    }
}

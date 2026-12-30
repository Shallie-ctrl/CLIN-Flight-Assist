using System;

namespace Clin.FlightAssist;

// Second pass for small HUD labels on unevenly lit surfaces. All coordinates
// are relative to the captured client, never to the desktop or a second screen.
internal sealed partial class AutoHangarFinder
{
    // Contrast pattern of the German suffix HANGAR VON only. No prefix or second line.
    static readonly double[] Small=Filter("98673bc77c9bbddd77d76bdb856969acbb8ba9899894ab88cacca7879c8797a85697989579cba79a886bdcb9ceba7badec8999656aca9957a99c7788a97abb9bebdcebcaaaa8a8659d98bac998c8",39);

    static double SmallScore(byte[] p,int stride,int x,int y,int w,int h)
    {
        double energy=0,compact=0,original=0,printed=0;
        for(int j=0,k=0;j<4;j++){
            int row=((y+(2*j+1)*h/8)*stride+x)*4+1;
            double sum=0;
            for(int q=0;q<39;q++,k++){
                int v=p[row+4*((2*q+1)*w/78)];
                sum+=v;energy+=v*v;
                compact+=Small[k]*v;original+=GermanMask[k]*v;printed+=GermanPrint[k]*v;
            }
            energy-=sum*sum/39;
        }
        // Normalize each row to remove overlaid lighting without amplifying flat noise.
        return energy<11000?0:Math.Max(compact,Math.Max(original,printed))/Math.Sqrt(energy);
    }

    // Distinguish a centered broken second line from a solid light bar.
    // A compact four-sided HUD marker may stand in for the second line.
    static bool Support(byte[] p,int stride,int x,int y,int h,out bool symbol)
    {
        symbol=false;
        int rows=0;
        int G(int u,int v)=>p[4*((y+v)*stride+x+u)+1];
        for(int j=h;j<3*h;j++){
            int transitions=0,mid=0;
            for(int dx=-2*h;dx<2*h;dx++){
                int g=G(dx,j);
                if(g>=55&&g-G(dx,j-h/2)>=12&&g-G(dx,j+h/2)>=12&&Math.Abs(dx)<=h)mid++;
                if(Math.Abs(g-G(dx+1,j))>=13)transitions++;
            }
            if(mid>=1&&transitions>=4)rows++;
        }
        for(int r=Math.Max(2,h/2);r<=h;r++)
        for(int cy=h+r;cy<=3*h;cy++)
        for(int cx=-h/2;cx<=h/2;cx++){
            int center=G(cx,cy),n=0;
            for(int k=0;k<4;k++){
                int dx=k==0?r:k==1?-r:0,dy=k==2?r:k==3?-r:0;
                int v=G(cx+dx,cy+dy);
                if(v>=75&&v>=center+24&&v>=G(cx+dx*2,cy+dy*2)+18)n++;
            }
            if(n==4){symbol=true;return true;}
        }
        return rows>=Math.Max(2,h/4);
    }

    byte[] scaled=Array.Empty<byte>();
    void Compact(byte[] p,int stride,int left,int top,int width,int height,double offset)
    {
        compact=true;
        // Bound search cost across window sizes. Preserve aspect and use the native
        // samples around 1:1, otherwise interpolate into a reusable client-only buffer.
        int h=Math.Min(854,(int)(3500L*height/width));
        if(height is >=760 and <=980 && width<=3500){
            Rows(p,stride,left,top,width,height,offset);
            return;
        }
        if(h<120)return;
        int w=(int)((long)width*h/height);
        if(w<160)return;
        if(scaled.Length!=4*w*h)scaled=new byte[4*w*h];
        Span<int> cols=stackalloc int[w];
        for(int x=0;x<w;x++)cols[x]=Math.Clamp((int)((x+.5)*width/w*256)-128,0,(width-1)*256-1);
        for(int y=0;y<h;y++){
            int v=Math.Clamp((int)((y+.5)*height/h*256)-128,0,(height-1)*256-1);
            int row=4*((top+(v>>8))*stride+left);
            int fy=v&255;
            for(int x=0;x<w;x++){
                int u=cols[x],fx=u&255,i=row+4*(u>>8);
                for(int c=0;c<3;c++,i++){
                    int a=p[i]*(256-fx)+p[i+4]*fx,b=p[i+stride*4]*(256-fx)+p[i+stride*4+4]*fx;
                    scaled[4*(y*w+x)+c]=(byte)((a*(256-fy)+b*fy+32768)>>16);
                }
            }
        }
        Rows(scaled,w,0,0,w,h,offset);
        Array.Clear(scaled);
    }
    bool compact,limited,possible;
    void Rows(byte[] p,int stride,int left,int top,int width,int height,double offset)
    {
        int budget=65000;
        const int d=4;
        for(int y=d;y<height-d;y++){
            int first=-1,last=-1,lit=0;
            for(int x=0,i=((top+y)*stride+left)*4;x<=width;x++,i+=4){
                if(x<width){
                    int g=p[i+1];
                    if(g>=52&&p[i]>=g-9&&p[i+2]<=g+14&&
                        g-p[i+1-4*d*stride]>=14&&g-p[i+1+4*d*stride]>=14){
                        if(first<0)first=x;
                        last=x;lit++;continue;
                    }
                    if(x-last<8)continue;
                }
                if(first<0)continue;
                int span=last-first+1;
                if(span>=36&&span<=96&&lit>=span*.32&&lit<=span*.96){
                    int h=Math.Max(4,(int)Math.Round(span/11d));
                    int cx=(first+last)/2;
                    if(cx>=3*h&&cx+3*h<width&&y>=h&&y+6*h<height&&
                        Support(p,stride,left+cx,top+y,h,out bool symbol)){
                        double best=0;
                        int bx=0,by=0,bw=0,bh=0;
                        int nominal=(int)Math.Round(span*.815);
                        for(int w=nominal-3;w<=nominal+3;w++)
                        for(int end=last-1;end<=Math.Min(width-1,last+2);end++){
                            int start=end-w+1;
                            if(start<0)continue;
                            for(int th=Math.Max(4,h-1);th<=h+1;th++)
                            for(int t=y-th/2-1;t<=y-th/2+1;t++){
                                if(t<0)continue;
                                if(--budget<0){limited=true;hits.Clear();return;}
                                double score=SmallScore(p,stride,left+start,top+t,w,th);
                                if(score>best){best=score;bx=start;by=t;bw=w;bh=th;}
                            }
                        }
                        possible|=best>=.46;
                        if(best>=(symbol?.57:.60)){
                            double mid=bx+bw*.38,cy=by+bh*1.3;
                            hits.Add(new(mid/width,(cy+(.82+offset)*bh)/height,cy/height,
                                bw*1.24/width,bh*2.6/height,Math.Min(1,best)));
                        }
                    }
                }
                first=-1;lit=0;
            }
        }
    }
}

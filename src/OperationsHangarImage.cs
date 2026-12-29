using System;
using System.Collections.Generic;
using System.Linq;

namespace Clin.FlightAssist;

// Local, user-selected still image only. Look for an isolated cyan-green label,
// not a particular ship, player or serial number. Never apply without confirmation.
public static class HangarImage
{
    public readonly record struct Candidate(int X,int Y,int Width,int Height,double Score);
    public static Candidate[] Find(byte[] bgra,int width,int height)
    {
        if(width is <32 or >4096||height is <32 or >4096||bgra.Length!=4*width*height)return Array.Empty<Candidate>();
        // Joined horizontal runs on adjacent rows. Skip large solid HUD areas and rails.
        var bands=new List<Band>();var found=new List<Candidate>();
        int gap=Math.Clamp(width/135,7,24),min=Math.Max(4,width/300);
        void Finish(Band b)
        {
            int w=b.Right-b.Left+1,h=b.Bottom-b.Top+1;
            if(h<min||h>Math.Max(14,width/18)||w<4*h||w>12*h||b.Rows<h-1)return;
            double fill=b.Count/(double)(w*h);
            double tint=b.Green/(double)b.Count;
            if(fill is <.16 or >.9||w<5.4*h||tint<16)return;
            double score=Math.Abs(w/(double)h-8.3)*.06+Math.Abs(fill-.57)*.5+Math.Max(0,7-h)*.07+Math.Abs(tint-32)*.013;
            found.Add(new(b.Left,b.Top,w,h,score));
        }
        for(int y=0;y<height;y++)
        {
            for(int j=bands.Count-1;j>=0;j--)
                if(bands[j].Bottom<y-1){Finish(bands[j]);bands.RemoveAt(j);}
            int left=-1,right=-1,count=0,green=0;
            for(int x=0;x<=width;x++)
            {
                if(x<width)
                {
                    int i=(y*width+x)*4,b=bgra[i],g=bgra[i+1],r=bgra[i+2];
                    if(g>=145&&g-r>55&&b-r>=42&&g>=b-8&&bgra[i+3]>=150)
                    {
                        if(left<0)left=x;
                        right=x;count++;green+=g-b;continue;
                    }
                    if(x-right<gap)continue;
                }
                if(left<0)continue;
                if(count>=min&&right-left>=min*2&&right-left<=width*.32)
                {
                    Band? hit=null;
                    for(int j=bands.Count-1;j>=0;j--){
                        var band=bands[j];
                        if(band.Bottom==y||Math.Min(band.Right,right)-Math.Max(band.Left,left)<(right-left)*.45||
                           Math.Abs(band.Left-left)+Math.Abs(band.Right-right)>Math.Max(10,(right-left)*.65))continue;
                        hit=band;break;
                    }
                    if(hit==null){hit=new Band{Left=left,Right=right,Top=y};bands.Add(hit);}
                    hit.Left=Math.Min(hit.Left,left);hit.Right=Math.Max(hit.Right,right);hit.Bottom=y;
                    hit.Count+=count;hit.Rows++;hit.Green+=green;
                }
                count=green=0;left=-1;
            }
        }
        foreach(var band in bands)Finish(band);
        return found.OrderBy(x=>x.Score).Take(5).ToArray();
    }
    sealed class Band{public int Left,Right,Top,Bottom,Count,Rows,Green;}
}

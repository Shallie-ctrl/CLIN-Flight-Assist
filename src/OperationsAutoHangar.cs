using System;
using System.Collections.Generic;
using System.Linq;

namespace Clin.FlightAssist;

// BGRA counterpart of the manual preview detector. No external OCR or browser is needed.
internal sealed partial class AutoHangarFinder
{
    // The two normalized HANGAR templates match those used by Displays/Tracker.html.
    static readonly double[] Word=Filter("454464577547756668986336752589855667768a967aa8989a987459a738a898789988aba88bbaa99989957ab969a8998aaaaaabba9baabaaa89a79bbb79bab7789abbbbbbbaa9ba9a9aa8bb9a8a9797668aaa8679a98997789a9897577863665556763245666753345543343323212265334432346764322111111333210000"),Printed=Filter("b339626c525b53954aca4228b428ccb6b339628b725c83958a698339b528969ab43a6398835ba496a52442498728725bcbbc649593599696a435535969389699c87b65a7a4596996a45bb37a7a38bbb5b33967bab6594aa6a535a49bab5875a5b3396963785938c58a68a4a539787398b3397a425a6936c54aca55a32789726b");
    static readonly double[] Fractions={.45,.485,.515,.54,.56,.58,.61,.66,.69,.715,.735};
    static double[] Filter(string text,int columns=32)
    {
        var v=text.Select(c=>(double)Convert.ToInt32(c.ToString(),16)).ToArray();
        for(int j=0;j<v.Length;j+=columns)
        {
            double mean=0;
            for(int i=j;i<j+columns;i++)mean+=v[i]/columns;
            for(int i=j;i<j+columns;i++)v[i]-=mean;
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
    int count,misses;
    internal string Status {get;private set;}="Suche Hangarschrift";
    bool enhanced;
    int passStart;
    void Reset(){prior=null;vx=vy=count=misses=0;}
    internal HudLabel? Track(double t,IReadOnlyList<HudLabel> candidates)
    {
        Status=limited?"Zu viele Details · Blick eingrenzen":possible?"Schrift unsicher · näher heran":"Kein Ziel · HANGAR im Blick halten";
        if(!double.IsFinite(t)||t<0){Reset();return null;}
        if(t==last)return null;
        // Hide guidance immediately on a miss. Keep only the identity for a
        // narrow reacquisition window, never a predicted bearing.
        double gap=t-seen;
        bool reacquire=count==3&&gap>.28&&gap<=.55&&t>=last;
        if(t<last||gap>.28&&!reacquire)Reset();
        last=t;
        double dt=t-seen;
        bool locked=count>=3;
        HudLabel? best=null;
        foreach(var c in candidates)
        {
            if(!c.Valid||c.Score<(locked?.50:.52))continue;
            if(prior is {} old)
            {
                if(reacquire&&(c.Score<.58||Math.Abs(c.X-old.X)>.025||
                   Math.Abs(c.CenterY-old.CenterY)>.025||Math.Abs(c.Width-old.Width)>old.Width*.08||
                   Math.Abs(c.Height-old.Height)>old.Height*.15))continue;
                double dx=c.X-old.X-vx*dt,dy=c.CenterY-old.CenterY-vy*dt;
                if(Math.Abs(c.Height-old.Height)>=old.Height*.65||Math.Abs(c.Width-old.Width)>=old.Width*.55||
                   !reacquire&&Math.Sqrt(dx*dx+dy*dy)>=Math.Min(.16,.035+.65*dt))continue;
            }
            if(best==null||best.Value.Score<c.Score)best=c;
        }
        if(best is not {} hit){
            if(!locked)Reset();
            else{
                if(++misses>=3||limited)Reset();
                Status="Ziel verdeckt · neu erfassen";
            }
            return null;
        }
        foreach(var c in candidates)
        {
            double dx=c.X-hit.X,dy=c.CenterY-hit.CenterY;
            if(c.Valid&&c.Score>=.50&&(compact||hit.Score-c.Score<.08)&&dx*dx+dy*dy>.035*.035){Reset();Status="Mehrere mögliche Ziele";return null;}
        }
        if(reacquire){
            count=1;vx=vy=0;
        }
        else if(prior is {} prev&&dt>0)
        {
            double dx=hit.X-prev.X,dy=hit.CenterY-prev.CenterY;
            vx=Math.Clamp(.65*vx+.35*dx/dt,-.7,.7);
            vy=Math.Clamp(.65*vy+.35*dy/dt,-.7,.7);
            if(locked)hit=hit with{X=hit.X-.22*dx,CenterY=hit.CenterY-.22*dy,Y=hit.Y-.22*dy};
        }
        if(!hit.Valid){Reset();return null;}
        prior=hit;seen=t;misses=0;count=Math.Min(3,count+1);
        Status=reacquire?"Ziel erneut prüfen · 2/3":count<3?"Schrift prüfen · "+count+"/3":compact?"Erfasst · HUD-Marker":enhanced?"Erfasst · Kontrast":"Hangarschrift erfasst";
        return count==3?hit:null;
    }

    // Four rows of quantized brightness for "HANGAR VON" only. No player name.
    const string German="b35528628648599634923a9833653859883a393b5753bb39a6975343996492a32594864392c793b79569a5a89875793c7a3b98233875632929ab3b36588989498675b5989483a3338a3575a385c3";
    static readonly double[] GermanMask=Filter(German,39),GermanPrint=Filter("801508409306286800a30a67302504376745707a56626807807800103570914600808260095638912687a271878127597b0a5a0005462700951888016700770471868360258044000b007674511c",39);
    static double MatchGerman(byte[] p,int stride,int x,int y,int width,int height,int gain)
    {
        double energy=0,dot=0,print=0;
        for(int j=0,k=0;j<4;j++){
            int i=((y+(2*j+1)*height/8)*stride+x)*4+1;
            double sum=0;
            for(int q=0;q<39;q++,k++){
                int v=p[i+4*((2*q+1)*width/78)];
                sum+=v;energy+=v*v;dot+=GermanMask[k]*v;print+=GermanPrint[k]*v;
            }
            energy-=sum*sum/39;
        }
        return energy*gain*gain<80000?0:Math.Max(dot,print)/Math.Sqrt(energy);
    }
    // Match just HANGAR. The comparison region never includes the pilot's name.
    // The full line supplies the center, so the prefix does not move the aim point.
    static readonly double[] BlueWord=Filter("d74b938ea46c969aaddd943ae848efebd96b95ada67cb9aaba77645cd958c79bddbe97abb77bcbbbb978967bbb68dacbddbfa9ccda9abddbb97ab89ccd89dce9c96cabedebaaacecba7acabedda9bab7c74abcb89bbb9becbddeecdb8abaa699"),WhiteWord=Filter("e20a603e705e41b24cdc400bc00bedd5e30a607ba05e91b3b727702bb30b628bfbad60a5b25bb4b4c2032068860b95b9e86c62d9d5596ab4c23bb1abba1bbbc1e20a66b699591cd3b826c3c77c3b52c4e20a6a603b6907e24cdc65b00a5b508b");
    static readonly double[] RegularWord=Filter("c105702e504e20834cbc6007d10bcbc6c105705a904c7084a402600aa40a304be87b7093a2489385b0032039480a6379d65972d7b6474995b029c28a7c1aaac2c10576957a4709c3a401a3b65a4a31a3c1058a300a6703f33cbc7490049a305a");
    static double WordMatch(byte[] p,int stride,int x,int y,int width,int height,int gain)
    {
        double energy=0,blue=0,print=0,regular=0;
        for(int j=0,k=0;j<6;j++){
            int i=((y+(2*j+1)*height/12)*stride+x)*4+1;
            double sum=0;
            for(int q=0;q<32;q++,k++){
                int v=p[i+4*((2*q+1)*width/64)];
                sum+=v;energy+=v*v;blue+=BlueWord[k]*v;print+=WhiteWord[k]*v;regular+=RegularWord[k]*v;
            }
            energy-=sum*sum/32;
        }
        return energy*gain*gain<65000?0:Math.Max(regular,Math.Max(blue,print))/Math.Sqrt(energy);
    }
    // Approximate left edge and width of HANGAR in compact HUD label layouts.
    static readonly (double Left,double Width)[] WordWindows={
        (.207,.505),(.134,.55),(.27,.73),(.18,.82),(0,1),(0,.64),(.49,.51),(.407,.593)};
    void FindWord(byte[] p,int stride,int left,int top,int width,int height,int start,int end,int y,double offset,ref int budget,int gain)
    {
        int span=end-start+1,cx=(start+end)/2;
        // A centered second line or small marker below the word distinguishes HUD labels
        // from the ATC notification. Discard lines that flow into surrounding prose.
        int maxH=Math.Min(42,span/4+2),h=1;
        if(y+maxH>=height)return;
        for(;h<maxH;h++){
            int bright=0;
            for(int col=start;col<=end;col++){
                int i=((top+y+h)*stride+left+col)*4;
                if(p[i+1]*gain>=105&&(p[i+1]-p[i])*gain<=10)bright++;
            }
            if(bright<span*.15)break;
        }
        if(h<4||h==maxH||y+3*h>=height||span<h*4||span>h*15)return;
        // The very first row may lose the ends of XL or VON to antialiasing.
        // Recover the horizontal extent from the body of this same line.
        int a=start,b=end;
        for(int dir=-1;dir<=1;dir+=2){
            int edge=dir<0?start:end;
            for(int d=1;d<=h*4;d++){
                int x=edge+dir*d;
                if(x<0||x>=width||x-b>1.22*h||a-x>1.22*h)break;
                int lit=0;
                for(int j=1;j<h;j++){
                    int i=((top+y+j)*stride+left+x)*4;
                    int g=p[i+1];
                    if(g*gain>=109&&(g-p[i])*gain<=9&&(p[i+2]-g)*gain<=2)lit++;
                }
                if(lit>=Math.Max(2,h/6)){a=Math.Min(a,x);b=Math.Max(b,x);}
            }
        }
        if(b-a+1>h*15)return;
        start=a;end=b;span=end-start+1;cx=(start+end)/2;
        int lower=0,centered=0;
        for(int row=y+h+1;row<=y+3*h;row++){
            int n=0,mid=0;
            for(int x=Math.Max(0,cx-2*h);x<=Math.Min(width-1,cx+2*h);x++){
                int i=((top+row)*stride+left+x)*4;
                if(p[i+1]*gain>=98&&(p[i+1]-p[i])*gain<=8&&(p[i]-p[i+2])*gain>=9){
                    n++;
                    if(Math.Abs(x-cx)<=h*.52)mid++;
                }
            }
            lower=Math.Max(lower,n);
            if(mid>0)centered++;
        }
        if(centered<2||lower<2)return;
        double best=0;
        foreach(var window in WordWindows){
            int nominal=(int)Math.Round(span*window.Width);
            if(nominal<20||nominal<h*3.9||nominal>h*7.7)continue;
            int edge=start+(int)Math.Round(span*window.Left);
            for(int delta=-2;delta<=2;delta++){
                int tw=nominal+delta;
                for(int l=Math.Max(0,edge-2);l<=Math.Min(edge+2,width-tw);l++){
                    for(int t=y-1;t<=y;t++)
                    for(int th=Math.Max(4,h-1);th<=h+1;th++){
                        if(--budget<0)return;
                        best=Math.Max(best,WordMatch(p,stride,left+l,top+t,tw,th,gain));
                    }
                }
            }
        }
        if(best<.64)return;
        bool twoLines=lower>=h*1.1;
        double center=y+h*(twoLines?1.32:.5);
        HudLabel label=new((cx+.5)/width,(center+(twoLines?.82:0)*h+offset*h)/height,center/height,
            (double)span/width,h*(twoLines?2.64:1d)/height,Math.Min(1,best));
        // Two adjacent scan lines can match the very same word pixels. Prefer the
        // full line including the size prefix, keeping separate targets independent.
        for(int i=hits.Count-1;i>=passStart;i--){
            var other=hits[i];
            if(label.Score!=other.Score||Math.Abs(label.CenterY-other.CenterY)*height>h*.55||
                Math.Abs(label.X-other.X)>.22*Math.Max(label.Width,other.Width))continue;
            if(label.Width>other.Width)hits[i]=label;
            return;
        }
        hits.Add(label);
    }

    void GermanLines(byte[] p,int stride,int left,int top,int width,int height,double offset,int gain)
    {
        // Use the original pixels even on ultrawide displays. A glyph can be only four rows tall.
        // At low contrast, nearby cockpit edges can join the word to the ship display.
        int gap=gain==1?Math.Clamp(height/42,22,56):Math.Clamp(height/62,14,34);
        int budget=900,wordBudget=24000;
        for(int y=1;y<height-9;y++){
            int start=-1,end=-1,count=0;
            for(int x=0,i=((top+y)*stride+left)*4;x<=width;x++,i+=4){
                if(x<width){
                    int g=p[i+1];
                    if(g*gain>=109&&(g-p[i])*gain<=9&&(p[i+2]-g)*gain<=2){
                        if(start<0)start=x;
                        end=x;count++;continue;
                    }
                    if(x-end<gap)continue;
                }
                if(start<0)continue;
                int span=end-start+1;
                if(span>=22&&span<=Math.Min(360,Math.Max(200,height/7))&&count>=span*.285&&count<=span*.86){
                    int unit=Math.Max(4,(int)Math.Round(span/11.0));
                    int above=0;
                    for(int n=start;n<=end;n++)if(p[((top+y-1)*stride+left+n)*4+1]*gain>=112)above++;
                    if(above<span*.285&&wordBudget>0)
                        FindWord(p,stride,left,top,width,height,start,end,y,offset,ref wordBudget,gain);
                    if(span>=36&&above<span*.285&&y+unit*4<height){
                        if(--budget<0)return;
                        int cx=(start+end)/2;
                        // Require contrast where the second line should be. Do not compare its text.
                        int lower=0;
                        for(int j=unit*2;j<=unit*2+unit/2;j++){
                            int bright=0;
                            for(int n=cx-unit*3;n<cx+unit*3;n++)
                                if(p[((top+y+j)*stride+left+n)*4+1]*gain>=110)bright++;
                            lower=Math.Max(lower,bright);
                        }
                        if(lower>=unit*2){
                            if((budget-=unit)<0)return;
                            int nominal=(int)Math.Round(span*39d/45);
                            double score=0;
                            int bx=0,by=0,bw=0,bh=0;
                            int delta=Math.Clamp(unit/3,2,5);
                            for(int tw=Math.Min(nominal-delta,(int)(span*.795));tw<=nominal+delta;tw++)
                            for(int right=end-1;right<=Math.Min(end+2,width-1);right++){
                                int l=right-tw+1;
                                if(l<0)continue;
                                for(int th=Math.Max(4,unit-2);th<=unit+Math.Max(1,unit/5);th++)
                                for(int t=y-1;t<=y+1;t++){
                                    double s=MatchGerman(p,stride,left+l,top+t,tw,th,gain);
                                    if(s>score){score=s;bx=l;by=t;bw=tw;bh=th;}
                                }
                            }
                            if(score>=.56){
                                double cy=by+bh*.5+bw*3.5/39;
                                double center=bx+bw*.43;
                                hits.Add(new(center/width,(cy+bw*3.5/39+offset*bh)/height,cy/height,
                                    bw*1.16/width,(bh+bw*7d/39)/height,Math.Min(1,score)));
                            }
                        }
                    }
                }
                start=-1;count=0;
            }
        }
    }

    void GreenLines(byte[] p,int stride,int left,int top,int width,int height,double offset,int gain)
    {
        // Keep the label spacing comparable on 1440p, ultrawide and 4K without allocating another frame.
        int step=Math.Max(1,Math.Max(width/1280,height/960)),w=width/step,h=height/step;
        int gap=w<640?5:Math.Clamp((int)Math.Round(w/48d),14,32);
        lines.Clear();regions.Clear();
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
                    a.Tint*gain>=16*a.Count&&regions.Count<512)regions.Add(a);
            }
            if(y==h)break;
            int l=-1,r=-1,n=0,tint=0;
            for(int x=0,i=((top+y*step)*stride+left)*4;x<=w;x++,i+=4*step)
            {
                if(x<w)
                {
                    int g=p[i+1],red=p[i+2],b=p[i];
                    if(g*gain>=141&&(g-red)*gain>49&&(b-red)*gain>34&&(b-g)*gain<=9)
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
        foreach(var a in regions.OrderBy(a=>Math.Abs((double)a.Tint*gain/a.Count-32)).Take(40))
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
                    if(sq*gain*gain>=190*190)best=Math.Max(best,Math.Max(d0,d1)/Math.Sqrt(sq));
                }
            }
            if(best<.5)continue;
            double cy=(a.T+bh*.5)/h;
            hits.Add(new((a.L+bw*.5)/w,cy+offset*bh/h,cy,(double)bw/w,(double)bh/h,Math.Min(1,best)));
        }
    }

    public HudLabel? Scan(byte[] p,int stride,int left,int top,int width,int height,double stamp,double offset)
    {
        if(width<160||height<120||stride<width||left<0||left>stride-width||top<0||
           (long)top+height>p.Length/4/stride||!(offset is >=0 and <=4)){Reset();return null;}
        hits.Clear();passStart=0;compact=limited=possible=false;
        GreenLines(p,stride,left,top,width,height,offset,1);
        GermanLines(p,stride,left,top,width,height,offset,1);
        // Faint HUD labels. Scale intensity, tint differences and squared energy
        // together. Never scale the correlation score or count two passes as frames.
        // Always check for a competing faint marker, even with a normal hit.
        // Preserve the original aim for a label that is present in both passes.
        passStart=hits.Count;
        GreenLines(p,stride,left,top,width,height,offset,2);
        GermanLines(p,stride,left,top,width,height,offset,2);
        enhanced=passStart==0;
        for(int i=hits.Count-1;i>=passStart&&passStart>0;i--){
            var candidate=hits[i];
            for(int j=0;j<passStart;j++){
                double dx=hits[j].X-candidate.X,dy=hits[j].CenterY-candidate.CenterY;
                if(dx*dx+dy*dy<=.035*.035){hits.RemoveAt(i);break;}
            }
        }
        if(!hits.Exists(c=>c.Valid&&c.Score>=(count>=3?.50:.52))){
            hits.Clear();
            Compact(p,stride,left,top,width,height,offset);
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

using System.Diagnostics;
using Clin.FlightAssist;
internal static class PipVisionTests
{
    internal static void Replay(int w,int h)
    {
        if(w<320||h<200||(long)w*h>36000000)throw new ArgumentOutOfRangeException();
        var bytes=new byte[w*h*4];
        using var input=Console.OpenStandardInput();input.ReadExactly(bytes);
        var detector=new PipVision(bytes,w,0,0,w,h);
        var profile=PipLayout.Cockpit;
        // Repeat the calibration UI with the three reference icon positions.
        var selected=PipLayout.FromIcons(w/(double)h,profile.Weapons,profile.Engines,profile.Shields);
        var actual=detector.Scan(profile);
        var initial=detector.Scan(selected);
        detector.Measure(selected,actual,out var calibrated);
        var after=calibrated==null?null:detector.Scan(calibrated);
        Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{actual,initial,after}));
    }
    internal static void Run(Action<bool,string> check)
    {
        const int W=800,H=500,Step=10,Base=409,Stride=825,X=11,Y=15;
        byte[] raw=new byte[4*Stride*(H+31)];
        var reader=new PipVision(raw,Stride,X,Y,W,H);
        MeterAnchor Point(int n)=>new((220+n*70d)/W,422d/H,Step/(double)H);
        var layout=new PipLayout(W/(double)H,Point(0),Point(1),Point(2));
        void Fill(int x0,int y0,int width,int height,int b,int g,int r){
            for(int x=x0;x<x0+width;x++)for(int y=y0;y<y0+height;y++){
                int i=((y+Y)*Stride+x+X)*4;
                raw[i]=(byte)b;raw[i+1]=(byte)g;raw[i+2]=(byte)r;raw[i+3]=255;
            }
        }
        void Scene(int a=2,int b=5,int c=8,int dx=0,int dy=0){
            Array.Clear(raw);
            for(int col=0;col<3;col++){
                int x=220+col*70+dx;
                Fill(x-4,418+dy,9,9,255,255,255);
                int n=col==0?a:col==1?b:c;
                for(int k=0;k<n;k++)Fill(x-22,Base-8-k*Step+dy,45,9,254,217,155);
                // Merged base units on shields.
                if(col==2&&c>=4)Fill(x-22,Base-38+dy,45,39,254,217,155);
            }
        }
        check(reader.Scan(layout)==null,"MFD black screen");
        Scene();var expected=new PipValues(2,5,8);
        check(reader.Scan(layout)==expected,"MFD pitched BGRA with nonzero client origin and merged slots");
        reader.Measure(layout,expected,out var calibration);
        check(calibration!=null&&reader.Scan(calibration)==expected,"MFD reproduce icon calibration");
        reader.Measure(layout,new(15,1,1),out var invalid);
        check(invalid==null,"MFD invalid reference cannot save");
        check(reader.Scan(layout with{Aspect=2.4})==null,"MFD incompatible aspect");
        check(reader.Scan(layout with{Weapons=Point(2)})==null,"MFD rejects swapped icons");
        check(reader.Scan(layout with{Shields=Point(2) with{Unit=double.NaN}})==null,"MFD invalid pitch");
        check(new PipVision(raw,Stride,60,10,W,H).Scan(layout)==null,"MFD invalid bounds");
        Scene(1,6,9,9,-7);
        check(reader.Scan(layout)==new PipValues(1,6,9),"MFD translates with small view motion");
        Scene(4,0,9);
        check(reader.Scan(layout)==new PipValues(4,null,9),"MFD dark column stays unknown");
        Scene();Fill(265,378,50,12,0,0,0);
        check(reader.Scan(layout)==new PipValues(2,null,8),"MFD reject covered middle band");
        Scene();Fill(266,358,50,52,240,200,138);
        check(reader.Scan(layout)==new PipValues(2,null,8),"MFD no false values from solid rectangle");
        Scene();Fill(200,414,40,19,0,0,0);
        check(reader.Scan(layout)==null,"MFD reject lost icon");
        Scene(0,0,0);
        check(reader.Scan(layout)==null,"MFD icons without bars");
        var stable=new PipStability();long tick=Stopwatch.Frequency;
        PipValues? Next(PipValues? v)=>stable.Push(tick+=Stopwatch.Frequency/9,v).Values;
        check(Next(expected)==null&&Next(expected)==null&&Next(expected)==expected,"MFD require three frames");
        var changed=expected with{Engines=4};
        check(Next(changed)==expected with{Engines=null}&&Next(changed)==expected with{Engines=null}&&Next(changed)==changed,"MFD independent change confirmation");
        check(Next(null)==null&&Next(changed)==null,"MFD immediate loss and rearm");
        Next(changed);tick+=Stopwatch.Frequency;
        check(Next(changed)==null,"MFD no confirmation across gaps");
    }
}

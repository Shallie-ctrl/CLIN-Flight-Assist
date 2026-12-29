using Clin.FlightAssist;

// Optional local regression input. Raw BGRA frames on stdin, no images written.
internal static class NativeTrackingReplay
{
    internal static void Run(int width,int height,int fps)
    {
        if(width is <160 or >8192||height is <120 or >4320||fps is <1 or >120)throw new ArgumentOutOfRangeException();
        using var input=Console.OpenStandardInput();
        var data=new byte[checked(width*height*4)];
        var search=new AutoHangarFinder();
        int n=0,hits=0;
        while(input.ReadAtLeast(data,data.Length,false)==data.Length)
        {
            double at=(double)n++/fps;
            if(search.Scan(data,width,0,0,width,height,at,1.5) is not {} a)continue;
            hits++;
            Console.WriteLine(FormattableString.Invariant($"{at:F3} {a.X*width:F1} {a.CenterY*height:F1} {a.Score:F3}"));
        }
        Console.Error.WriteLine($"{n} frames / {hits} tracked");
    }
}

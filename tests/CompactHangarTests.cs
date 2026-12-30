using Clin.FlightAssist;

internal static class CompactHangarTests
{
    // Only the 80 x 12 BGR strip above the player line from the submitted frame.
    // The lower row in these tests is entirely synthetic.
    const string Strip="R0w2SE04SE04SE04SE04S045S045SUo4Skg4SEY5SEY5S0k6Skw5QkYsNToeKC0RIygOKi4WOj0meHtm3+HO7O3dl5iITE47NzolJScSHyEMLS4eTU4+aGZXamlZZ2hYXmFRYGZaa3NobXJoY2dbZmlba2tba25ebG5gbG5iamphaGlgZmdeZWVeaGhjbGpoZmVjXl1ZW1tUW1pRW1tPXl5QXl5QXVxRXVxRW1pRWllQWFZNV1VMVlRLWFRLWFJKVlBIT0tDTUlBTEdBTEg/S0c+TEY8SEM2SEQ1R0M0RUM0RkU1R0Y2R0Y2REU1Q0M1QEUvQUYxQUYxQUYxQUYxREcyRUUxRUQyR0M0SEM2SkY5S0k6Tk46SEwyO0AkJywQIiYNKCsUNTghbm5Zvbyqvr+vdHVlP0ItMDQcIycPIiUQMzMjU1NGbmtecG5gbWpdZWVXY2lfam9obW9qbm5oc3FodHNodHdnd3hoeHZpdnNocG9mbG1kampja2pmamhmY2FfYGBaYGFYYmJWYmJWYmJVYWFUYWFUYF9UYWBVYWBVYWBVYWBVYmJWZGBYaV5XZ1tWXldRWlVPWVNPWVNPW1ROXFNLWVJGWlRFWVNEVlJDVFBBUU0+UEw9TUw8S0s9NTolNjsmNjsmNjsmNjsmOjwnOjsmOzgmQD0rQT0uRUExSUY0UEs4UUszRkInMywSLCcMLS0UOTchXFpFentmdHhlT1NAPDspNzIhMysaNCscOzMpWFJKb2pkcm5mb2lea2VbbmxlcnFtcW1scWtqdGxpdm9neHRleXZke3Vmd3JldHBlcG9mb21mbWpma2RlaWBfb2RdbWVbaWdha2hibmtgb2pdb2labmhZbGVYa2RXamJWaGFVaWBUa15VblxWbllTZVdLYVVJXlJNXlBQXlFOXFNLWlNHXFVGWlRFWVNEWFJDVFBBVFBBVFBBUU5BLjIfLzQhLzQhLzUiMTUiNDYhNjYhLisaRD8tUU49R0EwTUU0c2RSgWpVdFlFWDslQysTOi0WQzokVUw5VVM+U1pEVFpHRTwuSzcvWz87SCoqUDQ2g21xjYKGfXN0fHJomY2Bi312hnp1g3l2jH9+inh5uKSe28q6taiTjYNyfHNldGxijIV9jIeBdm5qdWZpkXl7xaaduJ+Yi4KIbmpve29qfW1gjXlqkHprfmdZhG5gl4Fyi3Vnoop7tpqPrY2Jk3Nrim5VinJahGxkcltdeGZkc2diW1JGWlFDWlJBWVFAVk9BVU4/VFBBU08/UU5BMjYjMjYjLzQhLDMfKzIeLTIdLzIdMC0bSEUzdnJhcWtah3tot6KOoH1qpnxqgllEVjIdRS8aWks0V0cyYVhDipB4g4ZvYU9AhGVapn55YDc3ckxQ1ra918LKhXR3kX933Me81sC4qJONyrq4wbGyybS18d3X5tTF3tC8s6qXg3tqgXpt1tHG0s7FenJvfm1w27/B9NDI4sW+wbnBiYiRZlxZgm9iv6WVtJWGhGVWtJWGxqaXw6SV5MKz476y17KsxqGVroxr3LybxqaZkXRyq5eUj4N8WVJGVk9BVU8+U049U00+UU0+UU0+UU0+Tkw/REg2REg2QkYzP0UyPkQxPkUvQEUvQ0UxPT0oaGVRpZ6Kyraln4Fve1E/pHZke046XjUgVjsmXUYxZEs4alVCmJN5npd9f2VMrIhzuZF/a0E2j2hjy6em0rW1qY6MnYF46MzB6c/Gvaaf18bC0sXDysC9raSdg31ukYx6jox4fntpnJuLzMy/wsS4iIV/f3J0rpmalHpxhnJqqKarf4OKW1hUbWBSuZyNvZqJk3BfvZqJwZ6Nr4x7tJOCfFpLnnlzyqaXwp955sOc4r+npId5t6adh352VVBDUU8/UU49UU49U08/UU8/T04+T04+T01AQ0c0REg2REg2REo3REo3Q0w2RUw2REcyRkMvXlZDrZ+NzbGfeVFAgE4/om9ekWBPYTsmbE46jnNeupmHq499tKWO2civ68uy88mys4tzeVE/pIFwtZOEyKmZzq6hq4t+2bms6cq/7dXM38/Jxry3y8O+ubWvtK+k1NDBwLqpgnxrvbmowLyttLCjpJuTh3h2yLSy6dHH9eHZxL/CcG5zWlVPa11RoIV1yqeUxKGOvZqHm3lln3xpwaCOgWJSon53zamazKaD2LGK2bOXy6uXy7apiX9zU08/T04+T089UU49UU8/UU8/T04+T04+TU1AOUAsOUAsOD4rOD4rNT4qNT4qNz0qQEAtSkIxeWlXx6qa1KudnmtfklpMp3BihFhGUi8cZ045kXhjrYx7kXNhqpWCt6CNjmVXtYZ3sop5jm1XvaGI1b2f8Ne05Mep1LSh17Wmu56Q4srA+OjhzcO+wrq3tKypiH93vbOpybyur6CQ7NrL++na8d/S2cO5qIyIvJybv5+ZzLCspJGUeWhrZlVRdWJXhGtdya2b4seywKWQeFpGspOCtJiIdFdJnXxx0a2eyqGFxZl6v5R44Luj4su4iHtrU049T089UVA+UVA+UVA+T1A+UFE/UFFBT08/MjklMjklMTckLzgkLjcjLjcjMDYjMC8dU0g4oo99nH9vnHNlroBzmGlaxZiJ0q+cvqOOk4FrY085WjwqZ0k3lX9upop9c0g/sIF3xaGSr5N/p5N3hHJQtqB71byZ2Lul0rWluJ2PzLOq+ufhxLe1wre25NnX1c7I7eTd4dXJx7ep3cq5v6mYtJuNwqaaxKagxKOfpoaFoIKDxq+xmoaFdGJbaFhNaFZHsZ6N69bDq5eBbVlDpI98x7Ggwauc38W6zrCjv5yLwJmEpoBpuJmD28exlot2U087UU49U08+UVA+UVA+UVA+UlE/UFE/UFFBNz0qNz0qNjwpNDwpMjsoMDwoMjsoNTcjTkk1a19MXUo5b1VDd1tJbVNAbldEkn5qkIBrg3pke3BbiXRhk3xpno17nYd4jGZcn3dulHxtfWxaUUcwOi4UdWVIoI5zoo54nYd2kn5vloF3rpmTlYF/kX+AtaentK6qr62mnpmOlIx9iX1rcGBMd2RRnIZ1ln9znIJ9iXJxjnl6l4WFhHRycGVeZ19VbmVXeXBdjoNucGVOYFY/bmZOjINuraGPnY1/gnBofWdkhnFseWdaeWlXj4FtZ15JVU85VlE9VlE9VFE9VVJAVVJAVlNBVVVCVVVCRkw5Rkw5RUs4Q0w4Qko3Qk05RE05SE04UlI9R0IuS0EuX1E+UkQyNy0aMScVMiYTNSsYR0IuiYJt2Mi06NXC4dPB28u5oYN2fV1SVD8zRToqNDEfTUw6bGRTdmtcdmpeeWxlg3RwfnFxfG1wkoWKh3mAhHuBcnR2a29waGpsdnVzc2thdWlZeGhWe2lab11Xe2lqdWNof3B1cmZmcmpna2tkZ2ldZmNWYFtJWVVBXllFY15KWFNAVlE9Uk07U0xAXlVNV0xLU0pJV05GWVNEVU8+VVA8VVA8V1I+VVM+VVJAVlNBVlJDVVREVlVFVlVFTlVBT1ZCT1ZCTlZFT1hGTldETVZCUlhFUFRBVFZEVFNBVVJAU08+Pz4sMS4cOjQjSUEwSD4tSD8sZ1lHYVNBZFhFWkw6VkAvVj0vUj0wPTElODsyNj85XWFhaWpucWt1b2h3a2V2amZ5Zmd5X2R2X2Z5ZG5/WV9uWWFyWmV6aHCBZmNmbWFccWJZdGReb2Joe256dGNsemxzcWdpYWFcVmBXY21iZmVabGRaa2RXaGNWZWBUZF9SYl1QYF1SXl1SXlxTXVlTXFdRW1dPWldMWVdIWVhGVVVCVFNBVVVCVVREVFVFVFRHVFRHVFRHVFZI";
    internal static void Run(Action<bool,string> check)
    {
        const int W=1483,H=854;
        var pixels=new byte[W*H*4];
        var bytes=Convert.FromBase64String(Strip);
        void Draw(int x,int y,int contrast=100,int back=0,bool diamond=false,bool lower=true)
        {
            for(int j=0,k=0;j<12;j++)for(int i=0;i<80;i++)
            for(int c=0;c<3;c++)
                pixels[((y+j)*W+x+i)*4+c]=(byte)(back+bytes[k++]*contrast/100);
            if(!lower)return;
            for(int j=-4;j<=4;j++)
            for(int i=-12;i<=12;i++){
                if(diamond?Math.Abs(j)+Math.Abs(i)!=3:Math.Abs(j)>2||(i+j)%4==0)continue;
                int q=((y+16+j)*W+x+40+i)*4;
                for(int c=0;c<3;c++)pixels[q+c]=(byte)(back+(225-c*25)*contrast/100);
            }
        }
        HudLabel? RunFrames(int n=3)
        {
            var finder=new AutoHangarFinder();
            HudLabel? label=null;
            for(int i=0;i<n;i++)label=finder.Scan(pixels,W,0,0,W,H,i*.10,1.5);
            return label;
        }
        foreach(var (contrast,back) in new[]{(100,0),(60,0),(56,85)}){
            Array.Clear(pixels);
            Draw(705,477,contrast,back);
            check(RunFrames(2)==null,"no premature corridor "+contrast);
            var result=RunFrames();
            check(result is {} pt&&Math.Abs(pt.X*W-745)<5&&Math.Abs(pt.CenterY*H-488)<5,"compact backlit label "+contrast);
        }
        Array.Clear(pixels);
        Draw(310,200,diamond:true);
        check(RunFrames() is {X:>.22 and <.25},"offset diamond marker");
        Draw(920,360);
        check(RunFrames()==null,"ambiguous compact markers");
        Array.Clear(pixels);
        Draw(705,477,lower:false);
        check(RunFrames()==null,"single heading insufficient");
        Array.Clear(pixels);
        Draw(705,477,diamond:true);
        Array.Clear(pixels,477*W*4,12*W*4);
        check(RunFrames()==null,"lone symbol insufficient");
        var tracker=new AutoHangarFinder();
        HudLabel a=new(.62,.54,.51,.10,.02,.78);
        tracker.Track(1,[a]);tracker.Track(1.1,[a]);tracker.Track(1.2,[a]);
        check(tracker.Track(1.32,[])==null&&tracker.Status.Contains("verdeckt"),"immediate loss");
        check(tracker.Track(1.6,[a])==null&&tracker.Status.Contains("erneut")&&tracker.Track(1.7,[a])!=null,"narrow reacquisition");
        check(tracker.Track(2.1,[a with{X=.71}])==null,"no switch on gap");
        check(tracker.Track(2.3,[a])==null&&tracker.Track(2.4,[a])==null&&tracker.Track(2.5,[a])!=null,"long gap three frames");
        tracker.Track(2.6,[]);tracker.Track(2.7,[]);tracker.Track(2.8,[]);
        check(tracker.Track(2.9,[a])==null&&tracker.Track(3.0,[a])==null&&tracker.Track(3.1,[a])!=null,"three misses force full confirmation");
        check(tracker.Track(3.45,[a with{Width=.115}])==null&&!tracker.Status.Contains("erneut"),"different size cannot shortcut");
        foreach(string term in new[]{"Hangar Assist Gelber Rahmen","Hangar Assist Ziel verdeckt","Hangar Assist Ohne Aufnahme peilen"})
            check(HelpCatalog.Search(term).Any(),"help "+term);
    }
}

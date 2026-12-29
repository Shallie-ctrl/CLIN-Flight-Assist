using Clin.FlightAssist;
using System.Text.Json;

internal static class OverlayTests
{
    internal static void Run(Action<bool,string> check)
    {
        void Test(bool ok,string name)=>check(ok,"Cockpit overlay · "+name);
        var settings=new HangarOptions(Enabled:true);
        var hud=new CockpitOverlay();
        var right=new HudLabel(.735,.58,.55,.09,.02,.78);
        var point=Aim.FromImage(right.X,right.Y,16.0/9,90,null);
        var guide=HangarAssist.Build(settings,1,55,1,point,optical:true);
        CockpitLayer? Draw(double at,bool focus=true,bool share=false,HangarView? live=null,bool hidden=false,
            bool lockOn=false,bool allow=true,double aspect=16.0/9,HangarOptions? options=null)=>
            hud.Render(at,focus,aspect,options??settings,hidden,share,live,lockOn?point:null,lockOn?right:null,allow);
        Test(Draw(0)==null,"no automatic demo");
        hud.Start(1);
        Test(Draw(25,false)==null&&hud.Testing,"waiting for Star Citizen");
        Test(Draw(26,aspect:0)==null,"invalid client bounds");
        var demo=Draw(32);
        Test(demo is {ImageOnly:true,Guide.Practice:true,Guide.Mode:"OVERLAY-TEST",Label:not null},"marked local example");
        Test(Draw(33)?.Label?.X>demo!.Label?.X,"moving corridor");
        Test(Draw(33.5,false)==null,"alt tab");
        Test(Draw(46.99)!=null&&Draw(47)==null&&!hud.Testing,"15 seconds since game focus");
        hud.Start(48);
        Test(Draw(93)==null&&!hud.Testing,"expired waiting after 45 seconds");
        hud.Start(94);
        Test(Draw(95,hidden:true)==null&&!hud.Testing,"master off");
        hud.Start(96);
        Test(Draw(97,options:settings with{Overlay=false})==null&&!hud.Testing,"overlay off");
        hud.Start(98);
        Test(Draw(99,options:settings with{Enabled=false})==null&&!hud.Testing,"module off");
        hud.Start(100);
        Test(Draw(101,live:guide) is {ImageOnly:false,Label:null}&&!hud.Testing,"active approach wins");
        hud.Start(102);
        Test(Draw(103,share:true) is {ImageOnly:true,Guide.Yaw:null,Label:null}&&!hud.Testing,"window supersedes test");
        var image=Draw(104,share:true,lockOn:true);
        Test(image is {ImageOnly:true,Guide.Mode:"NUR BILD",Guide.Meters:null,Guide.Pitch:>0,Guide.Yaw:>0}&&image.Label==right,
            "projected image without telemetry");
        Test(Draw(105,share:true) is {Label:null,Guide.Yaw:null,Guide.Pitch:null},"target loss clears label");
        Test(Draw(106,share:true,lockOn:true,allow:false)==null,"no fallback in blocked game state");
        Test(Draw(107,focus:false,share:true,lockOn:true)==null,"live focus guard");
        Test(Draw(108,share:true,lockOn:true,live:guide) is {ImageOnly:false,Guide.Limit:120,Label:not null},"telemetry preserved");
        Test(Draw(109)==null,"stop clears overlay");
        Test(right.Offset.Contains("rechts")&&right.Offset.Contains("unten")&&
            (right with{X=.23,Y=.35}).Offset.Contains("oben"),"direction offsets");
        Test(!(right with{X=double.NaN}).Valid&&!(right with{Width=-1}).Valid&&!(right with{Score=1.1}).Valid,"bounds");
        var link=new HangarTracking();
        bool Msg(int seq,double[] box)=>link.Read(JsonSerializer.Serialize(new{kind=seq==1?"start":"lock",seq,utc=5000,x=.735,y=.58,aspect=16.0/9,box}),5000,10);
        Test(Msg(1,[])&&Msg(2,[.55,.09,.02,.78])&&link.Label==right,"metadata bridge");
        Test(!Msg(3,[.55,.09,.02,100])&&link.Label==null,"invalid similarity clears old label");
        Test(!Msg(4,[1,2]),"truncated box");
        Test(Msg(5,[.55,.09,.02,.78])&&link.Current(10.5,16.0/9,90,true)==null&&link.Label==null,"stale label disappears");
        foreach(double aspect in new[]{4.0/3,16.0/9,21.0/9,32.0/9})
        {
            hud.Start(120);var probe=Draw(121,aspect:aspect);probe=Draw(122,aspect:aspect);
            var target=probe!.Label!.Value;double factor=Math.PI/180,angle=probe.Guide.Yaw!.Value*factor;
            double f=.5/Math.Tan(probe.Guide.Fov*factor/2);
            Test(Math.Abs(.5+f*Math.Tan(angle)-target.X)<.00001&&
                Math.Abs(.5+aspect*f*Math.Tan(probe.Guide.Pitch!.Value*factor)/Math.Cos(angle)-target.Y)<.00001,
                "position round-trip "+aspect);
        }
        foreach(string term in new[]{"Hangar Assist Overlay-Test","Hangar Assist Nur Bild","Hangar Assist Widgets einschalten"})
            Test(HelpCatalog.Search(term).Any(),"help "+term);
    }
}

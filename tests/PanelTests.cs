using Clin.FlightAssist;
static class PanelTests
{
    public static void Run(Action<bool,string> check)
    {
        T2Tests.Run(check);
        CompanionTests.Run(check);
        Desktop22Tests.Run(check);
        Desktop23Tests.Run(check);
        Desktop58Tests.Run(check);
        Update59Tests.Run(check);
        var rules=new SystemRules();
        var prefs=new Preferences();
        double now=0;
        string Read(double? v,bool? air=true,bool pilot=false)=>string.Join(",",rules.Evaluate(new Systems(Oxygen:v,Air:air,Pilot:pilot),prefs,now+=.2).Where(x=>x.Key.StartsWith("o")).Select(x=>x.Key));
        check(Read(1)==""&&Read(0)==""&&Read(1)=="","hangar single zero");
        check(Read(0.06,true,true)==""&&Read(1,true,false)=="","seat transition transient");
        foreach(double? v in new double?[]{null,double.NaN,-1,1.4,double.PositiveInfinity})
            check(Read(v)==""&&!rules.Current("o10"),"invalid oxygen "+v);
        check(Read(0)==""&&Read(0)=="o10"&&rules.Current("o10"),"confirmed zero in breathable air");
        check(Read(0)==""&&Read(.11)==""&&Read(.09)=="","oxygen hysteresis");
        check(Read(.7)==""&&!rules.Current("o10"),"stale oxygen call removed");
        check(Read(.06,false)=="o10","hostile atmosphere immediate");
        check(Read(.9)==""&&Read(.4)==""&&Read(.2)=="o25"&&Read(.09)=="o10","real decline even in hangar");
        rules.Reset();
        check(Read(.08)==""&&Read(.08)=="o10","critical on initial confirmation");
        check(Read(null)==""&&!rules.Current("o10"),"lost signal cancels queued call");
        var studio=new VoiceStudio();
        foreach(var n in new long[]{0,1,-1,500,1250,1309854,1500000,long.MinValue,long.MaxValue})
        {
            var a=BalanceSpeech.Call(n);
            foreach(bool de in new[]{false,true})
            {
                var t=studio.Phrase(a,de?a.German:a.English,de);
                var sound=studio.Sound(a,t,de,"free:"+t);
                check(sound.StartsWith("ipa:")&&!sound.Any(char.IsDigit)&&!t.Any(char.IsDigit),"direct balance IPA "+n+" "+de);
            }
        }
        check(BalanceSpeech.Call(1309854).English=="Balance one million three hundred and nine thousand eight hundred and fifty-four credits","Zira example exact");
        check(BalanceSpeech.Call(1500000).German=="Kontostand eine Million fünfhunderttausend credits","German million");
        check(BalanceSpeech.Call(1).English=="Balance one credit","one credit");
        check(BalanceSpeech.Call(1250,"Saldo {0}").English=="Saldo one thousand two hundred and fifty","template preserved");
        check(studio.Sound(BalanceSpeech.Call(1),"custom",false,"free:custom")=="free:custom","custom pronunciation protected");
        check(!VoiceStudio.Parse("{}").AllowWindowsFallback,"no implicit Windows");
        studio.AllowWindowsFallback=true;
        check(VoiceStudio.Parse(studio.Json()).AllowWindowsFallback,"explicit fallback stored");
        var h="en_US-hfc_female-medium";
        check(HfcDefaults.Sound(h,"V T O L enabled","V T O L enabled")=="ipa:ˈviːtɑːl ɛnˈeɪɪbəld.","HFC enabled");
        check(HfcDefaults.Sound(h,"V T O L disabled","V T O L disabled")=="ipa:ˈviːtɑːl dɪsˈeɪɪbəld.","HFC disabled");
        check(HfcDefaults.Sound(h,"V T O L enabled","ipa:user")=="ipa:user","personal IPA protected");
        var trip=new Travel();
        void Feed(int state,double? eta,double? metres,int at)=>trip.Feed(state,eta,metres,at,new OpsConfig(),(_,_)=>{});
        Feed(4,20,4000,0);
        check(trip.Elapsed(1)==null&&trip.Progress==null,"midflight no invented start");
        Feed(1,null,null,2);Feed(4,100,10000,3);Feed(4,50,5000,53);
        check(trip.Progress==.5&&trip.Eta==50&&trip.Elapsed(53)==50&&trip.Km==5,"widget shared travel data");
        Feed(4,null,null,54);
        check(trip.Eta==null&&trip.Km==null&&trip.Progress==null,"no stale display");
        Feed(1,null,null,55);
        check(trip.Elapsed(55)==null&&trip.Progress==null,"abort clears data");
    }
}

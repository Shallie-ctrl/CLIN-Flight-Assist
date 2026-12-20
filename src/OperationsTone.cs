using System;
using System.IO;
namespace Clin.FlightAssist;
public sealed record VoiceSelection(bool Piper,bool German,string Model,string WindowsName,int Speed,int Volume)
{
    public bool Valid()=>Model is {Length:<=256}&&WindowsName is {Length:<=256}&&Speed is >=75 and <=135&&Volume is >=0 and <=100&&
        (!Piper||!string.IsNullOrWhiteSpace(Model))&&Model.IndexOfAny(new[]{'/','\\',':','\0'})<0;
    public string Summary=>(German?"DE":"EN")+" · "+(Piper?"Piper "+Model:"Windows "+WindowsName)+" · "+Speed+" % · Vol "+Volume+" %";
}
public sealed record ToneMix(int Bass=0,int Treble=0,int Warmth=0,int Robot=0,int Radio=0)
{
    public bool Valid()=>Bass is >=-12 and <=12&&Treble is >=-12 and <=12&&Warmth is >=0 and <=100&&Robot is >=0 and <=100&&Radio is >=0 and <=100;
    public void Apply(byte[] pcm,int rate)
    {
        if(this==new ToneMix())return;
        if(!Valid()||rate<8000)throw new InvalidDataException("Klangparameter prüfen");
        double Band(double hz)=>1-Math.Exp(-2*Math.PI*hz/rate);
        double bass=0,mid=0,rfLow=0,rfHigh=0;
        double a=Band(180),b=Band(3500),c=Band(300),d=Band(2800);
        double lo=Math.Pow(10,Bass/20d)-1,hi=Math.Pow(10,Treble/20d)-1;
        double warm=Warmth*.01,robot=Robot*.01,radio=Radio*.01;
        for(int i=0;i+1<pcm.Length;i+=2)
        {
            double x=BitConverter.ToInt16(pcm,i)/32768d;
            bass+=a*(x-bass);mid+=b*(x-mid);
            x+=lo*bass+hi*(x-mid);
            if(warm>0)x+=warm*(.78*Math.Tanh(1.7*x)+.12*bass-x);
            if(robot>0)x*=1-robot*.55+robot*.55*Math.Cos(Math.PI*56*i/rate);
            if(radio>0)
            {
                rfLow+=c*(x-rfLow);rfHigh+=d*(x-rfHigh);
                x+=radio*(.52*Math.Tanh(2.8*(rfHigh-rfLow))-x);
            }
            short value=(short)Math.Clamp(Math.Round(x*32768),-32768,32767);
            pcm[i]=(byte)value;pcm[i+1]=(byte)(value>>8);
        }
    }
}

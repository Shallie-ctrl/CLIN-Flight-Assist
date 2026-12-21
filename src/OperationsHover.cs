using System;
using System.Collections.Generic;

namespace Clin.FlightAssist;

public sealed class HoverOptions
{
    public bool Enabled {get;set;}=true;
    public bool AutoVtol {get;set;}=true;
    public bool Speak {get;set;}=true;
    public bool Color {get;set;}=true;
    public bool Height {get;set;}=true;
    public bool Rate {get;set;}=true;
    public bool Hotkey {get;set;}
    public double Target {get;set;}=1;
    public double Band {get;set;}=.25;
    public double Limit {get;set;}=30;
    public double MaxRate {get;set;}=.3;
    public double Scale {get;set;}=1;
    public double Alpha {get;set;}=.95;
    public double X {get;set;}=120;
    public double Y {get;set;}=260;
    public Dictionary<string,double> Zero {get;set;}=new();
    public bool Valid()=>Target is >=.1 and <=50 && Band is >=.01 and <=5 && Band<Target &&
        Limit>=Target+Band&&Limit<=200&&MaxRate is >=.01 and <=5 &&
        Scale is >=.5 and <=3 && Alpha is >=.2 and <=1 && Math.Abs(X)<100000&&Math.Abs(Y)<100000&&Zero!=null;
}

public readonly record struct HoverReading(double Height,double Error,double Rate,double Offset,bool Within,bool Stable)
{
    // Bounded nonlinear travel leaves room for fine corrections around the reference.
    public double Travel=>Math.Clamp(Math.Asinh(Error*2)/Math.Asinh(10),-1,1);
}
public static class HoverLogic
{
    public static HoverReading? Read(FlightSample? f,Preferences prefs,HoverOptions opt,bool? manual)
    {
        if(!opt.Enabled||!opt.Valid()||f is not {Active:true,Landed:false,Menu:false,Data.Pilot:true}||
           !(manual??(opt.AutoVtol&&f.Data.Vtol==3))||!FlightValidity.Radar(f.Radar,f.Data.Quantum))return null;
        if(!opt.Zero.TryGetValue(f.ShipClass,out double zero))prefs.Offsets.TryGetValue(f.ShipClass,out zero);
        if(!double.IsFinite(zero)||zero<0||zero>500)return null;
        double height=f.Radar-zero;
        if(height>opt.Limit)return null;
        double error=height-opt.Target;
        bool within=Math.Abs(error)<=opt.Band;
        return new(height,error,f.Vertical,zero,within,within&&Math.Abs(f.Vertical)<=opt.MaxRate);
    }
    public static bool CanZero(FlightSample? f)=>f is {Active:true,Landed:true,Menu:false,Data.Pilot:true}&&
        !string.IsNullOrWhiteSpace(f.ShipClass)&&f.Radar is >0 and <=500&&Math.Abs(f.Vertical)<=.3&&
        f.Speed is >=0 and <=.5&&f.Data.Quantum!=4;
}
public sealed class HoverLatch
{
    private double since=double.NaN,last=double.NaN;
    private bool announced;
    public bool Held {get;private set;}
    private string ship="";
    public bool Step(string id,HoverReading? reading,double stamp)
    {
        Held=false;
        if(id!=ship||stamp-last>=1.5||stamp<last||reading==null)
        {
            since=double.NaN;announced=false;ship=id;
        }
        last=stamp;
        if(reading is not {Stable:true})
        {
            since=double.NaN;
            if(reading is not {Within:true})announced=false;
            return false;
        }
        if(double.IsNaN(since))since=stamp;
        Held=stamp-since>=1;
        if(announced||!Held)return false;
        announced=true;
        return true;
    }
}

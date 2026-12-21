using System;
using System.Collections.Generic;

namespace Clin.FlightAssist;

public sealed class HoverOptions : System.Text.Json.Serialization.IJsonOnDeserializing, System.Text.Json.Serialization.IJsonOnDeserialized
{
    public int AppearanceVersion {get;set;}=1;
    void System.Text.Json.Serialization.IJsonOnDeserializing.OnDeserializing()=>AppearanceVersion=0;
    void System.Text.Json.Serialization.IJsonOnDeserialized.OnDeserialized()
    {
        if(AppearanceVersion!=0)return;
        if(Frame&&(Background==.8||Math.Abs(Background-.8075)<.00001))
        {
            Frame=false;
            Background=0;
        }
        AppearanceVersion=1;
    }
    public bool Enabled {get;set;}=true;
    public bool AutoVtol {get;set;}=true;
    public bool Speak {get;set;}=true;
    public bool Color {get;set;}=true;
    public bool Height {get;set;}=true;
    public bool Rate {get;set;}=true;
    public bool Hotkey {get;set;}
    public int Key {get;set;}=0x348;
    public bool AutoHide {get;set;}=true;
    public bool Adaptive {get;set;}=true;
    public bool Frame {get;set;}
    public bool Locked {get;set;}=true;
    public double Range {get;set;}=20;
    public double Hold {get;set;}=1;
    public double Font {get;set;}=16;
    public double Length {get;set;}=194;
    public double Stroke {get;set;}=4;
    public double Background {get;set;}
    public string BarColor {get;set;}="#EFE3CF";
    public double Target {get;set;}=2;
    public double Band {get;set;}=.25;
    public double Limit {get;set;}=30;
    public double MaxRate {get;set;}=.3;
    public double Scale {get;set;}=1;
    public double Alpha {get;set;}=.95;
    public double X {get;set;}=120;
    public double Y {get;set;}=260;
    public Dictionary<string,double> Zero {get;set;}=new();
    public HoverOptions Profile()
    {
        var result=(HoverOptions)MemberwiseClone();
        result.Zero=new();result.Hotkey=false;result.Key=0x348;
        return result;
    }
    public HoverOptions WithLocal(HoverOptions local)
    {
        var result=Profile();
        result.Zero=local.Zero;result.Hotkey=local.Hotkey;result.Key=local.Key;
        return result;
    }
    public static HoverOptions Load(string json)
    {
        using var doc=System.Text.Json.JsonDocument.Parse(json);
        var o=System.Text.Json.JsonSerializer.Deserialize<HoverOptions>(json)??throw new System.IO.InvalidDataException();
        if(!doc.RootElement.TryGetProperty("Range",out _))
        {
            if(o.Target==1&&o.Limit>=2+o.Band)o.Target=2;
            o.Range=Math.Min(o.Limit,Math.Max(o.Target+o.Band,20));
        }
        if(!o.Valid())throw new System.IO.InvalidDataException("Hover Assist · Optionen prüfen");
        return o;
    }
    public bool Valid()=>Shortcut.Valid(Key)&&(!Hotkey||Key!=0)&&Range>=Target+Band&&Range<=Limit&&
        Hold is >=0 and <=15&&Font is >=10 and <=32&&Length is >=40 and <=294&&Stroke is >=1 and <=10&&
        Background is >=0 and <=1&&BarColor is {Length:7}&&BarColor[0]=='#'&&
        int.TryParse(BarColor.AsSpan(1),System.Globalization.NumberStyles.AllowHexSpecifier,null,out _)&&Target is >=.1 and <=50 && Band is >=.01 and <=5 && Band<Target &&
        Limit>=Target+Band&&Limit<=200&&MaxRate is >=.01 and <=5 &&
        Scale is >=.5 and <=3 && Alpha is >=.2 and <=1 && Math.Abs(X)<100000&&Math.Abs(Y)<100000&&Zero!=null;
}

public readonly record struct HoverReading(double Height,double Error,double Rate,double Offset,bool Within,bool Stable)
{
    // Bounded nonlinear travel leaves room for fine corrections around the reference.
    public double Travel {get;init;}
    public static double Position(double error,HoverOptions opt)
    {
        double span=error<0?opt.Target:opt.Range-opt.Target;
        double delta=Math.Min(Math.Abs(error),span);
        // Preserve visible movement on approach while enlarging the final metres.
        double linear=delta/span;
        double fraction=opt.Adaptive ? .4*linear+.6*Math.Asinh(2*delta)/Math.Asinh(2*span):linear;
        return Math.CopySign(fraction,error);
    }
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
        return new(height,error,f.Vertical,zero,within,within&&Math.Abs(f.Vertical)<=opt.MaxRate){Travel=HoverReading.Position(error,opt)};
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
    public bool Step(string id,HoverReading? reading,double stamp,double hold=1)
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
        Held=stamp-since>=hold;
        if(announced||!Held)return false;
        announced=true;
        return true;
    }
}


public sealed class HoverActivation
{
    private bool latched;
    private string ship="";
    public bool Automatic(FlightSample? frame,HoverOptions options)
    {
        if(frame is not {Active:true,Landed:false,Data.Pilot:true}||!options.Enabled||!options.AutoVtol)
        {latched=false;ship="";return false;}
        if(ship!=frame.ShipClass){latched=false;ship=frame.ShipClass;}
        if(frame.Data.Vtol==3)latched=true;
        else if(options.AutoHide)latched=false;
        return latched;
    }
}

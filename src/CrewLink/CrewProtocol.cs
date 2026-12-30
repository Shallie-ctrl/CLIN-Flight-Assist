using System;
using System.IO;
using System.Net;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Collections.Generic;

namespace Clin.FlightAssist.Link;

// Explicit wire types. No SDK frame, raw identifier, paths or executable operations.
public sealed record Vitals(double? Health=null,double? Oxygen=null,double? Food=null,double? Drink=null,
    double? Pulse=null,double? Temp=null,double? Gravity=null,double? Pressure=null,int? Intoxication=null)
{
    internal static double? Range(double? v,double min=0,double max=100)=>
        v is double n&&double.IsFinite(n)&&n>=min&&n<=max?Math.Round(n,2):null;
    public Vitals Clean()=>new(Range(Health),Range(Oxygen),Range(Food),Range(Drink),Range(Pulse,1,400),
        Range(Temp,1,99),Range(Gravity,-200,200),Range(Pressure,0,500),Intoxication is >=0 and <=3?Intoxication:null);
    public bool Critical()=>Health is <=25||Oxygen is <=20;
}
public sealed record VesselData(string Model,double? Shield=null,double? Hull=null,double? Hydrogen=null,
    double? Quantum=null,double? Speed=null,string Phase="")
{
    internal VesselData Clean()=>new(Rules.Label(Model,48),Vitals.Range(Shield),Vitals.Range(Hull),
        Vitals.Range(Hydrogen),Vitals.Range(Quantum),Vitals.Range(Speed,0,300000000),Rules.Label(Phase,16));
}
public sealed record Report(Vitals? Medic=null,VesselData? Pilot=null,string Channel="",string Ship="",string Seat="")
{
    internal Report Clean()
    {
        bool channel=Rules.Key(Channel);
        return new(Medic?.Clean(),Pilot?.Clean(),channel?Channel:"",channel?Rules.Label(Ship,48):"",
            Seat is "Pilot" or "Schütze" or "Crew"?Seat:"");
    }
}
public sealed record Member(string Id,string Name,string Role,bool Online,bool? Ready,bool Sos,Report Data,string Group);
public sealed record Access(string Id,string Name,string State);
public sealed record TaskItem(string Id,string Title,string By="");
public sealed record Board(string Room,string Self,bool Admin,Member[] Members,Access[] Access,TaskItem[] Tasks,
    int Round,string Notice="",string Ticket="",bool Remembered=false,ShipPlan? Plan=null);
public sealed record ActionMsg(string Op="",string Id="",string Value="",int Round=0,PlanEdit? Edit=null);
internal sealed record Hello(string Name,string Device,string Ticket,int Version=1);
internal sealed record Tick(Report Data,ActionMsg? Action=null);
internal sealed record Reply(string State,Board? Board=null);
public sealed record Target(string Host,int Port,string Pin,string Ticket="")
{
    public Target Check()
    {
        if(string.IsNullOrEmpty(Host)||Host.Length>253||Uri.CheckHostName(Host)==UriHostNameType.Unknown||
           Host.Contains('%')||Host.Contains('/')||Host.Contains('@')||Port is <1024 or >65535||
           !Rules.Key(Pin)||Ticket!=""&&!Rules.Key(Ticket))throw new InvalidDataException("Ungültige Adresse oder Einladung");
        return this;
    }
    public string Encode()=>"FA41-"+Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(Check())).TrimEnd('=').Replace('+','-').Replace('/','_');
    public static Target Parse(string code)
    {
        if(code.Length<=5||code.Length>1600||!code.StartsWith("FA41-",StringComparison.Ordinal))throw new InvalidDataException("Crew-Einladung prüfen");
        string s=code[5..].Replace('-','+').Replace('_','/');
        return (JsonSerializer.Deserialize<Target>(Convert.FromBase64String(s.PadRight((s.Length+3)/4*4,'=')))??throw new InvalidDataException()).Check();
    }
}
internal static class Rules
{
    internal static readonly string[] Roles={"Crew","Pilot","Copilot","Schütze","Engineer","Medic","Navigation","Sicherung","Fracht","Bergung","Raffinerie","Captain"};
    internal static string Secret()=>Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    internal static bool Key(string? key)=>key is {Length:64}&&key.All(c=>char.IsAsciiHexDigitUpper(c));
    internal static string Hash(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
    internal static string Label(string? s,int max)=>new string((s??"").Where(c=>char.IsLetterOrDigit(c)||
        c is ' ' or '-' or '_' or '.' or '(' or ')' or '+' or '/' or 'ä' or 'ö' or 'ü').Take(max).ToArray()).Trim();
    internal static string Name(string? s)
    {
        string v=Label(s,24);
        if(!v.Any(char.IsLetterOrDigit)||v!=s?.Trim())throw new InvalidDataException("Rufname oder Crewname prüfen (1–24 Zeichen)");
        return v;
    }
}
internal static class Vault
{
    internal static byte[] Read(string path)
    {
        var b=File.ReadAllBytes(path);
        if(OperatingSystem.IsWindows())return ProtectedData.Unprotect(b,null,DataProtectionScope.CurrentUser);
        if((File.GetUnixFileMode(path)&(UnixFileMode)63)!=0)throw new IOException("Crew-Datei benötigt chmod 600");
        return b;
    }
    internal static void Save(string path,byte[] bytes)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        string tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try
        {
            var options=new FileStreamOptions{Mode=FileMode.CreateNew,Access=FileAccess.Write,Share=FileShare.None};
            if(OperatingSystem.IsWindows())bytes=ProtectedData.Protect(bytes,null,DataProtectionScope.CurrentUser);
            else options.UnixCreateMode=UnixFileMode.UserRead|UnixFileMode.UserWrite;
            using(var file=new FileStream(tmp,options)){file.Write(bytes);file.Flush(true);}
            File.Move(tmp,path,true);
        }
        finally{if(File.Exists(tmp))File.Delete(tmp);}
    }
}

using System;
using System.Linq;
using System.Text.Json;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Net;
using System.IO;
using QRCoder;
using System.Collections.Generic;

namespace Clin.FlightAssist;

public sealed record PairedDisplay(string Id,string Name,string Hash,bool Money=false,
    bool Trusted=false,bool Reconnect=true,bool RestoreView=true,bool RememberDeck=false,bool RememberPips=false,bool Navigation=false,bool Missions=false)
{
    internal PairedDisplay Checked()=>Trusted?this:this with{RememberDeck=false,RememberPips=false};
    // Never serialize the credentials or saved control permissions to the browser.
    internal string BrowserOptions()=>JsonSerializer.Serialize(new{id=Id,trusted=Trusted,reconnect=Reconnect,restore=RestoreView});
}
public sealed class DisplayAccess
{
    private readonly object sync=new();
    private readonly Action<string> save;
    private PairedDisplay[] devices;
    private string? pending;
    private DateTimeOffset expires;
    private readonly Dictionary<string,DateTimeOffset> seen=new();
    public DisplayAccess(string json,Action<string> save)
    {
        this.save=save;
        devices=JsonSerializer.Deserialize<PairedDisplay[]>(json)??throw new InvalidDataException();
        if(devices.Length>16||devices.Any(x=>x==null||!Guid.TryParseExact(x.Id,"N",out _)||
            x.Hash?.Length!=64||x.Name is not {Length:>0 and <=32}||x.Name.Any(char.IsControl)))throw new InvalidDataException();
        if(devices.Select(x=>x.Id).Distinct().Count()!=devices.Length||
           devices.Select(x=>x.Hash).Distinct().Count()!=devices.Length)throw new InvalidDataException("Doppelte Gerätekennung.");
        devices=devices.Select(x=>x.Checked()).ToArray();
    }
    public PairedDisplay[] Devices{get{lock(sync)return devices.ToArray();}}
    public bool Online(string id){lock(sync)return DateTimeOffset.UtcNow-seen.GetValueOrDefault(id)<TimeSpan.FromSeconds(4);}
    private static string Random()=>Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    private static string Hash(string value)=>Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(value)));
    public string Invite(DateTimeOffset now)
    {
        lock(sync)
        {
            if(devices.Length>=16)throw new InvalidOperationException("16 Geräte · zuerst ein Gerät entfernen.");
            expires=now.AddMinutes(2);
            return pending=Random();
        }
    }
    public bool Invited{get{lock(sync)return pending!=null;}}
    public void Cancel(){lock(sync)pending=null;}
    public string? Pair(string? invitation,string? name,DateTimeOffset now,string? priorToken=null)
    {
        lock(sync)
        {
            if(pending==null||now>=expires||invitation!=pending||devices.Length>=16)return null;
            pending=null;
            string label=new((name??"").Where(c=>!char.IsControl(c)).Take(32).ToArray());
            if(string.IsNullOrWhiteSpace(label))label="Display "+(devices.Length+1);
            string token=Random();
            var prior=Find(priorToken);
            var next=new PairedDisplay(Guid.NewGuid().ToString("N"),label.Trim(),Hash(token));
            if(prior==null)Commit(devices.Append(next).ToArray());
            else
            {
                // Invalidate all streams on the old identity and require a new money opt-in.
                Commit(devices.Select(d=>d.Id==prior.Id?next:d).ToArray());
                seen.Remove(prior.Id);
            }
            return token;
        }
    }
    private void Commit(PairedDisplay[] list){save(JsonSerializer.Serialize(list));devices=list;}
    public PairedDisplay? Find(string? token)
    {
        if(token?.Length!=64)return null;
        string hash=Hash(token);
        lock(sync)return devices.FirstOrDefault(x=>x.Hash==hash);
    }
    public PairedDisplay? Active(string id)
    {
        lock(sync)
        {
            var d=devices.FirstOrDefault(x=>x.Id==id);
            if(d!=null)seen[id]=DateTimeOffset.UtcNow;
            return d;
        }
    }
    internal PairedDisplay Configure(string id,Func<PairedDisplay,PairedDisplay> change)
    {
        lock(sync)
        {
            var device=devices.SingleOrDefault(x=>x.Id==id)??throw new InvalidOperationException("Gerät ist nicht mehr gekoppelt.");
            var next=change(device).Checked();
            if(device.Id!=next.Id||device.Hash!=next.Hash||device.Name!=next.Name||device.Money!=next.Money||device.Navigation!=next.Navigation||device.Missions!=next.Missions)
                throw new InvalidOperationException("Ungültige Änderung der Kopplung.");
            if(device!=next)Commit(devices.Select(x=>x.Id==id?next:x).ToArray());
            return next;
        }
    }
    // A grant only enables future manual requests. Never restore a ticket or a pending action.
    internal void RestoreControls(ISet<string> allowedDecks,PipPad pad)
    {
        foreach(var d in Devices.Where(x=>x.Trusted))
        {
            if(d.RememberDeck)allowedDecks.Add(d.Id);
            if(d.RememberPips)pad.Permit(d.Id,true);
        }
    }
    internal void ForgetControls()
    {
        lock(sync)
            if(devices.Any(d=>d.RememberDeck||d.RememberPips))
                Commit(devices.Select(d=>d with{RememberDeck=false,RememberPips=false}).ToArray());
    }
    public void AllowMissions(string id,bool value){lock(sync)Commit(devices.Select(x=>x.Id==id?x with{Missions=value}:x).ToArray());}
    public void AllowNavigation(string id,bool value){lock(sync)Commit(devices.Select(x=>x.Id==id?x with{Navigation=value}:x).ToArray());}
    public void AllowMoney(string id,bool value){lock(sync)Commit(devices.Select(x=>x.Id==id?x with{Money=value}:x).ToArray());}
    public void Revoke(string id){lock(sync){Commit(devices.Where(x=>x.Id!=id).ToArray());seen.Remove(id);}}
    public static byte[] Qr(string url)
    {
        using var data=QRCodeGenerator.GenerateQrCode(url,QRCodeGenerator.ECCLevel.M);
        using var png=new PngByteQRCode(data);
        return png.GetGraphic(7);
    }
    public static bool Private(IPAddress ip)
    {
        var b=ip.GetAddressBytes();
        return b.Length==4&&(b[0]==10||b[0]==172&&b[1] is >=16 and <=31||b[0]==192&&b[1]==168);
    }
    public static X509Certificate2 Certificate(IPAddress ip)
    {
        using var key=RSA.Create(2048);
        var req=new CertificateRequest("CN=Flight Assist Display",key,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1);
        var names=new SubjectAlternativeNameBuilder();names.AddIpAddress(ip);
        req.CertificateExtensions.Add(names.Build());
        req.CertificateExtensions.Add(new X509BasicConstraintsExtension(false,false,0,true));
        req.CertificateExtensions.Add(new X509EnhancedKeyUsageExtension(new OidCollection(){new Oid("1.3.6.1.5.5.7.3.1")},false));
        using var cert=req.CreateSelfSigned(DateTimeOffset.UtcNow.AddMinutes(-5),DateTimeOffset.UtcNow.AddDays(360));
        return new X509Certificate2(cert.Export(X509ContentType.Pfx),(string?)null,OperatingSystem.IsWindows()?X509KeyStorageFlags.UserKeySet|X509KeyStorageFlags.Exportable:X509KeyStorageFlags.EphemeralKeySet);
    }
}

using System;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Clin.FlightAssist;

// The optional local issuer signs exactly one server certificate. Only its public
// DER is retained. The server key is never part of the tablet export.
internal static class DisplayIdentity
{
    const string ServerAuth="1.3.6.1.5.5.7.3.1";
    internal static string Fingerprint(byte[] root)=>Convert.ToHexString(SHA256.HashData(root));
    internal static bool MatchesFile(byte[] root,Stream candidate)
    {
        if(root.Length==0||root.Length>16384||!candidate.CanSeek||candidate.Position!=0||candidate.Length!=root.Length)return false;
        var contents=new byte[root.Length];
        candidate.ReadExactly(contents);
        return candidate.ReadByte()==-1&&root.AsSpan().SequenceEqual(contents);
    }
    internal static byte[] Create(IPAddress ip)
    {
        if(!DisplayAccess.Private(ip)&&!IPAddress.Loopback.Equals(ip))throw new ArgumentException("Private IPv4 benötigt.");
        var start=DateTimeOffset.UtcNow.AddMinutes(-10);
        using var rootKey=RSA.Create(3072);
        var name="Flight Assist "+ip+" "+Convert.ToHexString(RandomNumberGenerator.GetBytes(4));
        var request=new CertificateRequest("CN="+name,rootKey,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1);
        request.CertificateExtensions.Add(new X509BasicConstraintsExtension(true,true,0,true));
        request.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.KeyCertSign|X509KeyUsageFlags.CrlSign,true));
        request.CertificateExtensions.Add(new X509SubjectKeyIdentifierExtension(request.PublicKey,false));
        using var root=request.CreateSelfSigned(start,start.AddDays(365));
        using var serverKey=RSA.Create(2048);
        var leaf=new CertificateRequest("CN=Flight Assist Display",serverKey,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1);
        var names=new SubjectAlternativeNameBuilder();names.AddIpAddress(ip);
        leaf.CertificateExtensions.Add(names.Build());
        leaf.CertificateExtensions.Add(new X509BasicConstraintsExtension(false,false,0,true));
        leaf.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.DigitalSignature|X509KeyUsageFlags.KeyEncipherment,true));
        leaf.CertificateExtensions.Add(new X509EnhancedKeyUsageExtension(new OidCollection{new Oid(ServerAuth)},false));
        leaf.CertificateExtensions.Add(new X509SubjectKeyIdentifierExtension(leaf.PublicKey,false));
        using var issued=leaf.Create(root,start,start.AddDays(360),RandomNumberGenerator.GetBytes(16));
        using var server=issued.CopyWithPrivateKey(serverKey);
        using var publicOnly=new X509Certificate2(root.RawData);
        return new X509Certificate2Collection{publicOnly,server}.Export(X509ContentType.Pkcs12)??throw new InvalidDataException();
    }

    internal static X509ChainPolicy Policy(X509Certificate2 root)
    {
        var policy=new X509ChainPolicy{TrustMode=X509ChainTrustMode.CustomRootTrust,
            RevocationMode=X509RevocationMode.NoCheck,DisableCertificateDownloads=true};
        policy.ApplicationPolicy.Add(new Oid(ServerAuth));
        policy.CustomTrustStore.Add(root);
        return policy;
    }
    internal static X509Certificate2 Open(byte[] bundle,IPAddress ip,out byte[] publicDer)
    {
        // Inspect the existing PFX without installing a CA or exporting a key.
        // Complete and dispose this validation pass before opening the TLS credential.
        var certs=new X509Certificate2Collection();
        byte[] expected;
        try{
            certs.Import(bundle,(string?)null,X509KeyStorageFlags.EphemeralKeySet);
            if(certs.Count!=2||certs[0].HasPrivateKey==certs[1].HasPrivateKey)throw new InvalidDataException();
            var root=certs[0].HasPrivateKey?certs[1]:certs[0];
            var server=certs[0].HasPrivateKey?certs[0]:certs[1];
            if(server.NotAfter.ToUniversalTime()<=DateTime.UtcNow.AddHours(1))
                throw new InvalidDataException("Tablet-Zertifikat abgelaufen. Auf Standard zurückstellen und neu einrichten.");
            using var chain=new X509Chain{ChainPolicy=Policy(root)};
            if(root.Extensions["2.5.29.19"] is not X509BasicConstraintsExtension{CertificateAuthority:true,HasPathLengthConstraint:true,PathLengthConstraint:0}
                ||server.Extensions["2.5.29.19"] is not X509BasicConstraintsExtension{CertificateAuthority:false}
                ||!server.MatchesHostname(ip.ToString(),false,false)||!chain.Build(server)||chain.ChainElements.Count!=2)
                throw new InvalidDataException("Zertifikat und Heimnetzadresse stimmen nicht überein.");
            if(!chain.ChainElements[1].Certificate.RawData.AsSpan().SequenceEqual(root.RawData))
                throw new InvalidDataException("Stammzertifikat stimmt nicht überein.");
            expected=server.RawData;
            publicDer=root.RawData;
        }finally{foreach(var item in certs)item.Dispose();}

        // Schannel needs a user key. Let the OS import the original PFX directly.
        // No Exportable flag, no private-key re-export and no permanent key container.
        var identity=new X509Certificate2(bundle,(string?)null,OperatingSystem.IsWindows()?
            X509KeyStorageFlags.UserKeySet:X509KeyStorageFlags.EphemeralKeySet);
        try{
            if(!identity.HasPrivateKey||!identity.RawData.AsSpan().SequenceEqual(expected))
                throw new InvalidDataException("Das geladene Serverzertifikat stimmt nicht mit der geprüften Identität überein.");
            return identity;
        }catch{identity.Dispose();throw;}
    }
}

using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Clin.FlightAssist;
internal static class DisplayIdentityTests
{
    internal static async Task Run(Action<bool,string> check)
    {
        var address=IPAddress.Loopback;
        byte[] bundle=DisplayIdentity.Create(address);
        try{
            using var serverCert=DisplayIdentity.Open(bundle,address,out var bytes);
            bool publicRejected=false;
            try{using var noKey=DisplayIdentity.Open(bytes,address,out _);}
            catch(Exception e) when(e is InvalidDataException or CryptographicException){publicRejected=true;}
            check(publicRejected,"TLS public CA cannot serve as server bundle");
            using(var fresh=DisplayIdentity.Open(bundle,address,out var freshRoot)){
                check(freshRoot.SequenceEqual(bytes),"TLS original PFX preserves root");
                check(fresh.RawData.SequenceEqual(serverCert.RawData),"TLS original PFX preserves leaf");
            }
            using var root=new X509Certificate2(bytes);
            check(!root.HasPrivateKey&&serverCert.HasPrivateKey&&root.Subject!=serverCert.Subject,"iPad exports public issuer only");
            check(X509Certificate2.GetCertContentType(bytes)==X509ContentType.Cert,"iPad DER format");
            check(root.GetCertHashString(HashAlgorithmName.SHA256)==DisplayIdentity.Fingerprint(bytes),"iPad fingerprint is of exported file");
            check(root.NotAfter>=serverCert.NotAfter&&root.Issuer==serverCert.Issuer,"iPad validity and issuer");
            check(DisplayIdentity.MatchesFile(bytes,new MemoryStream(bytes)),"Android public DER round-trip");
            var changed=bytes.ToArray();changed[^1]^=1;
            check(!DisplayIdentity.MatchesFile(bytes,new MemoryStream(changed)),"Android file mismatch");
            check(!DisplayIdentity.MatchesFile(bytes,new MemoryStream(serverCert.RawData)),"Android wrong certificate type");
            check(!DisplayIdentity.MatchesFile(bytes,new MemoryStream(bundle)),"Android reject key bundle");
            using var again=DisplayIdentity.Open(bundle,address,out var same);
            check(same.SequenceEqual(bytes)&&again.Thumbprint==serverCert.Thumbprint,"iPad persistent identity");
            check(!serverCert.MatchesHostname("192.168.10.1",false,false),"iPad no other IP");
            bool failed=false;
            try{using var invalid=DisplayIdentity.Open(bundle,IPAddress.Parse("192.168.10.1"),out _);}
            catch(InvalidDataException){failed=true;}
            check(failed,"iPad rejects mismatched interface");
            // A second import, including a failed validation, must not invalidate
            // an already loaded server credential on Windows.
            using(var sibling=DisplayIdentity.Open(bundle,address,out _))
                check(sibling.RawData.SequenceEqual(again.RawData),"TLS repeated import retains identity");
            foreach(var loaded in new[]{serverCert,again}){
                using var signer=loaded.GetRSAPrivateKey()!;
                using var pub=loaded.GetRSAPublicKey()!;
                var challenge=RandomNumberGenerator.GetBytes(32);
                var proof=signer.SignData(challenge,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1);
                check(pub.VerifyData(challenge,proof,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1),"TLS independent server key after disposal");
            }
            using var wrong=DisplayAccess.Certificate(address);
            using var chain=new X509Chain{ChainPolicy=DisplayIdentity.Policy(wrong)};
            check(!chain.Build(serverCert),"iPad unrelated root rejected");
            await Probe(again,root,"first");
            using var reopened=DisplayIdentity.Open(bundle,address,out _);
            await Probe(reopened,root,"restart");
            async Task Probe(X509Certificate2 credential,X509Certificate2 issuer,string phase)
            {
                var access=new DisplayAccess("[]",_=>{});
                await using var server=new DisplayServer(access,new DisplayFeed());
                await server.Start(address,0,credential);
                using var handler=new SocketsHttpHandler{UseProxy=false};
                handler.SslOptions.CertificateChainPolicy=DisplayIdentity.Policy(issuer);
                using var client=new HttpClient(handler){Timeout=TimeSpan.FromSeconds(8)};
                check((await client.GetStringAsync(server.Origin+"/")).Contains("Flight Assist"),"Tablet HTTPS with custom trust and IP validation · "+phase);
                check((await client.GetStringAsync(server.Origin+"/events")).Contains("event: revoked"),"Tablet trust never grants pairing · "+phase);
            }
        }finally{CryptographicOperations.ZeroMemory(bundle);}
    }
}

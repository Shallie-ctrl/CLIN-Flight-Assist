using System;
using System.IO;
using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Net.Security;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Clin.FlightAssist.Link;

internal static class Wire
{
    internal static async Task<T> Read<T>(Stream stream,int max,CancellationToken cancel)
    {
        byte[] head=new byte[4];
        await stream.ReadExactlyAsync(head,cancel);
        int size=BinaryPrimitives.ReadInt32BigEndian(head);
        if(size<2||size>max)throw new InvalidDataException("Ungültige Crew-Nachricht");
        var data=new byte[size];
        await stream.ReadExactlyAsync(data,cancel);
        return JsonSerializer.Deserialize<T>(data)??throw new InvalidDataException();
    }
    internal static async Task Write<T>(Stream stream,T value,CancellationToken cancel)
    {
        var data=JsonSerializer.SerializeToUtf8Bytes(value);
        byte[] head=new byte[4];
        BinaryPrimitives.WriteInt32BigEndian(head,data.Length);
        await stream.WriteAsync(head,cancel);await stream.WriteAsync(data,cancel);
    }
    internal static CancellationTokenSource Limit(CancellationToken cancel,int seconds=8)
    {
        var cap=CancellationTokenSource.CreateLinkedTokenSource(cancel);
        cap.CancelAfter(TimeSpan.FromSeconds(seconds));return cap;
    }
    internal static void Verify(SslStream stream)
    {
        if(stream.SslProtocol is not (SslProtocols.Tls12 or SslProtocols.Tls13)||!stream.IsEncrypted)
            throw new AuthenticationException();
    }
}
internal sealed class CrewHost:IDisposable
{
    readonly CancellationTokenSource stop=new();
    readonly TcpListener listener;
    readonly X509Certificate2 cert;
    readonly SemaphoreSlim slots=new(52);
    internal readonly CrewRoom Room;
    internal readonly string Pin;
    internal int Port {get;}
    internal Target Invite(string host,bool admin=false,int? port=null)=>new Target(host,port??Port,Pin,Room.Issue(admin)).Check();
    internal int Capacity {get;}
    internal static string LocalPath(string root,string room)=>Path.Combine(root,"host",Rules.Hash(Rules.Name(room).ToUpperInvariant()));
    internal static CrewHost Standby(string root,SavedHost saved)
    {
        string folder=LocalPath(root,saved.Room);
        var t=saved.Address.Check();
        if(t.Host!="127.0.0.1"||saved.LocalSeats is <2 or >32||!File.Exists(Path.Combine(folder,"members.bin"))||
           !File.Exists(Path.Combine(folder,"server.bin")))throw new InvalidDataException("Lokalen Ersatzhost zuerst einrichten");
        return new CrewHost(folder,saved.Room,saved.LocalSeats,t.Port,expectedPin:t.Pin);
    }
    internal CrewHost(string dir,string room,int capacity,int port,IPAddress? bind=null,string? expectedPin=null)
    {
        Capacity=capacity;Room=new(dir,room,capacity);
        string path=Path.Combine(dir,"server.bin");
        if(!File.Exists(path))
        {
            using var rsa=RSA.Create(3072);
            var req=new CertificateRequest("CN=Flight Assist Crew Link",rsa,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1);
            req.CertificateExtensions.Add(new X509BasicConstraintsExtension(false,false,0,true));
            req.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.DigitalSignature|X509KeyUsageFlags.KeyEncipherment,true));
            req.CertificateExtensions.Add(new X509EnhancedKeyUsageExtension(new OidCollection{new Oid("1.3.6.1.5.5.7.3.1")},false));
            using var x=req.CreateSelfSigned(DateTimeOffset.UtcNow.AddMinutes(-5),DateTimeOffset.UtcNow.AddYears(5));
            Vault.Save(path,x.Export(X509ContentType.Pfx));
        }
        cert=new(Vault.Read(path),(string?)null,OperatingSystem.IsWindows()?X509KeyStorageFlags.UserKeySet:X509KeyStorageFlags.EphemeralKeySet);
        Pin=cert.GetCertHashString(HashAlgorithmName.SHA256);
        if(expectedPin!=null&&expectedPin!=Pin){cert.Dispose();throw new AuthenticationException();}
        listener=new(bind??(Socket.OSSupportsIPv6?IPAddress.IPv6Any:IPAddress.Any),port);
        try
        {
            if(bind==null&&Socket.OSSupportsIPv6)listener.Server.DualMode=true;
            listener.Start(48);Port=((IPEndPoint)listener.LocalEndpoint).Port;_=Accept();
        }
        catch{cert.Dispose();listener.Stop();throw;}
    }
    async Task Accept()
    {
        while(!stop.IsCancellationRequested)
        {
            try
            {
                var socket=await listener.AcceptTcpClientAsync(stop.Token);
                if(!slots.Wait(0)){socket.Dispose();continue;}
                _=Task.Run(()=>Session(socket));
            }
            catch when(stop.IsCancellationRequested){break;}
            catch(SocketException){await Task.Delay(500);}
        }
    }
    async Task Session(TcpClient socket)
    {
        string key="";bool joined=false;
        try
        {
            using var transport=socket;
            transport.NoDelay=true;
            using var tls=new SslStream(transport.GetStream());
            using var cap=Wire.Limit(stop.Token,10);
            await tls.AuthenticateAsServerAsync(new SslServerAuthenticationOptions{ServerCertificate=cert,AllowRenegotiation=false},cap.Token);
            Wire.Verify(tls);
            var first=await Wire.Read<Hello>(tls,1024,cap.Token);
            string state=Room.Join(first,out key);
            while(state=="pending")
            {
                using var wait=Wire.Limit(stop.Token);
                await Wire.Write(tls,new Reply(state),wait.Token);
                await Task.Delay(1000,stop.Token);
                state=Room.Status(key);
            }
            joined=state=="ok";
            using(var limit=Wire.Limit(stop.Token))await Wire.Write(tls,new Reply(state),limit.Token);
            if(!joined)return;
            while(!stop.IsCancellationRequested)
            {
                using var limit=Wire.Limit(stop.Token);
                var tick=await Wire.Read<Tick>(tls,4096,limit.Token);
                var reply=Room.Poll(key,tick);
                await Wire.Write(tls,reply,limit.Token);
                if(reply.State!="ok")break;
                await Task.Delay(160,stop.Token);
            }
        }
        catch(Exception){/* Peer disconnected, framing rejected or timeout. Never log wire content. */}
        finally{if(joined)Room.Leave(key);slots.Release();}
    }
    public void Dispose(){if(stop.IsCancellationRequested)return;stop.Cancel();listener.Stop();cert.Dispose();}
}
internal sealed class Denied:Exception
{
    internal Denied(string code):base(code switch{
        "name"=>"Rufname bereits vergeben","blocked"=>"Dieses Gerät wurde gesperrt",
        "full"=>"Crew oder Warteliste voll","invalid"=>"Einladung verbraucht oder ungültig",
        "busy"=>"Gerät bereits verbunden",_=>"Freigabe entzogen oder Anfrage abgelaufen"}){}
}
internal sealed class Peer:IDisposable
{
    readonly TcpClient socket=new();
    SslStream tls=null!;
    internal async Task Connect(Target remote,string device,string name,Action<string> progress,CancellationToken ct)
    {
        remote.Check();Rules.Name(name);
        using var limit=Wire.Limit(ct);
        await socket.ConnectAsync(remote.Host,remote.Port,limit.Token);socket.NoDelay=true;
        tls=new SslStream(socket.GetStream(),false,(_,c,_,_)=>c is X509Certificate2 x&&
            x.NotBefore.ToUniversalTime()<=DateTime.UtcNow&&x.NotAfter.ToUniversalTime()>DateTime.UtcNow&&
            x.GetCertHashString(HashAlgorithmName.SHA256)==remote.Pin);
        await tls.AuthenticateAsClientAsync(new SslClientAuthenticationOptions{TargetHost=remote.Host,AllowRenegotiation=false},limit.Token);
        Wire.Verify(tls);
        await Wire.Write(tls,new Hello(name,device,remote.Ticket),limit.Token);
        for(int i=0;i<130;i++)
        {
            using var cap=Wire.Limit(ct);
            var reply=await Wire.Read<Reply>(tls,2048,cap.Token);
            if(reply.State=="ok")return;
            if(reply.State!="pending")throw new Denied(reply.State);
            progress("Anfrage gesendet · warte auf Bestätigung");
        }
        throw new Denied("denied");
    }
    internal async Task<Board> Exchange(Tick tick,CancellationToken ct)
    {
        using var cap=Wire.Limit(ct,5);
        await Wire.Write(tls,tick,cap.Token);
        var r=await Wire.Read<Reply>(tls,196608,cap.Token);
        if(r.State!="ok"||r.Board==null)throw new Denied(r.State);
        return r.Board;
    }
    public void Dispose(){socket.Dispose();tls?.Dispose();}
}

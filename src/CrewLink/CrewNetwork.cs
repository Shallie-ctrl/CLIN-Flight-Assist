using System;
using System.Net;
using System.Net.Sockets;
using System.Net.NetworkInformation;
using System.Buffers.Binary;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using System.IO;

namespace Clin.FlightAssist.Link;

internal static class CrewNetwork
{
    static NetworkInterface[] Adapters()=>NetworkInterface.GetAllNetworkInterfaces().Where(n=>
        n.OperationalStatus==OperationalStatus.Up&&n.NetworkInterfaceType!=NetworkInterfaceType.Loopback).ToArray();
    internal static bool Public4(IPAddress ip)
    {
        if(ip.AddressFamily!=AddressFamily.InterNetwork)return false;
        byte[] b=ip.GetAddressBytes();
        return b[0] is not (0 or 10 or 127 or >=224)&&!(b[0]==100&&b[1] is >=64 and <=127)&&
            !(b[0]==172&&b[1] is >=16 and <=31)&&!(b[0]==192&&b[1]==168)&&!(b[0]==169&&b[1]==254);
    }
    internal static string Diagnose()
    {
        try{return Interfaces();}
        catch(Exception){return "Adapterdetails nicht verfügbar · Adresse manuell angeben";}
    }
    static string Interfaces()=>string.Join("\n",Adapters().SelectMany(n=>n.GetIPProperties().UnicastAddresses
        .Select(x=>x.Address).Where(x=>!x.IsIPv6LinkLocal&&!IPAddress.IsLoopback(x)).Select(ip=>
            n.Name+" · "+ip+" · "+(ip.AddressFamily==AddressFamily.InterNetwork?
                Public4(ip)?"IPv4 prüfen":"LAN · externe Adresse und TCP-Freigabe prüfen":
                (ip.GetAddressBytes()[0]&224)==32?"IPv6 · Firewallfreigabe prüfen":"lokale IPv6"))));
    internal static IPAddress Gateway()=>Adapters().SelectMany(n=>n.GetIPProperties().GatewayAddresses)
        .Select(g=>g.Address).FirstOrDefault(ip=>ip.AddressFamily==AddressFamily.InterNetwork&&!Public4(ip)&&
            !IPAddress.IsLoopback(ip)&&!ip.Equals(IPAddress.Any))??throw new IOException("Kein lokales IPv4-Gateway");
}

// NAT-PMP, TCP only. No router traffic until expressly requested. No gateway enumeration on the wire.
internal sealed class CrewLease:IDisposable
{
    readonly CancellationTokenSource stop=new();
    readonly int port;
    readonly IPAddress gateway;
    internal volatile string Info="Router wird gefragt";
    internal volatile int External;
    internal volatile string Address="";
    internal readonly Task Finished;
    internal CrewLease(int port)
    {
        this.port=port;gateway=CrewNetwork.Gateway();
        Finished=Task.Run(Run);
    }
    internal static byte[] Map(int inside,int outside,uint seconds)
    {
        if(inside is <1024 or >65535||outside is <0 or >65535)throw new InvalidDataException();
        byte[] p=new byte[12];p[1]=2;
        BinaryPrimitives.WriteUInt16BigEndian(p.AsSpan(4),(ushort)inside);
        BinaryPrimitives.WriteUInt16BigEndian(p.AsSpan(6),(ushort)outside);
        BinaryPrimitives.WriteUInt32BigEndian(p.AsSpan(8),seconds);return p;
    }
    async Task<byte[]> Ask(byte[] p,CancellationToken cancel)
    {
        using var udp=new UdpClient(AddressFamily.InterNetwork);
        udp.Connect(gateway,5351);
        for(int i=0;i<4;i++)
        {
            using var timeout=CancellationTokenSource.CreateLinkedTokenSource(cancel);
            timeout.CancelAfter(250<<i);
            await udp.SendAsync(p,cancel);
            try{
                var a=(await udp.ReceiveAsync(timeout.Token)).Buffer;
                if(a.Length!=(p[1]==0?12:16)||a[0]!=0||a[1]!=128+p[1]||a[2]!=0||a[3]!=0||
                  p[1]==2&&BinaryPrimitives.ReadUInt16BigEndian(a.AsSpan(8))!=port)
                    throw new IOException("Router hat die Anfrage abgelehnt");
                return a;
            }
            catch(OperationCanceledException) when(!cancel.IsCancellationRequested){}
        }
        throw new IOException("Keine NAT-PMP-Antwort");
    }
    async Task Run()
    {
        try
        {
            while(!stop.IsCancellationRequested)
            {
                var ip=new IPAddress((await Ask(new byte[2],stop.Token)).AsSpan(8,4));
                if(!CrewNetwork.Public4(ip))throw new IOException("Keine öffentliche IPv4");
                var a=await Ask(Map(port,External>0?External:port,600),stop.Token);
                int mapped=BinaryPrimitives.ReadUInt16BigEndian(a.AsSpan(10));
                uint ttl=BinaryPrimitives.ReadUInt32BigEndian(a.AsSpan(12));
                if(mapped<1024||ttl<10)throw new IOException();
                Address=ip.ToString();External=mapped;
                Info="Router meldet "+Address+" · TCP "+External+" · externe Erreichbarkeit separat testen";
                await Task.Delay(TimeSpan.FromSeconds(Math.Min(ttl/2,300)),stop.Token);
            }
        }
        catch(Exception){Info="Automatische Freigabe nicht verfügbar · manuelle Freigabe prüfen";}
        finally
        {
            if(External>0)try{await Ask(Map(port,0,0),CancellationToken.None);}catch{}
            External=0;Address="";
        }
    }
    public void Dispose()=>stop.Cancel();
}

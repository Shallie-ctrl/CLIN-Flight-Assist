using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Security.Authentication;

namespace Clin.FlightAssist.Link;

internal sealed record SavedHost(Target Address,string Device,string Name,string Room,int LocalSeats=0);
internal sealed class CrewClient:IDisposable
{
    readonly CancellationTokenSource stop=new();
    readonly ConcurrentQueue<ActionMsg> pending=new();
    readonly string dir;
    readonly Func<Task>? openStandby;
    readonly int localSeats;
    internal volatile string Status="Aus";
    volatile Board? current;
    long fresh;
    internal Board? View
    {
        get=>Environment.TickCount64-Interlocked.Read(ref fresh)<3400?current:null;
        private set {current=value;Interlocked.Exchange(ref fresh,Environment.TickCount64);}
    }
    internal volatile Target? Current;
    internal volatile bool Retry;
    internal volatile bool Remember;
    internal volatile string Note="";
    string ticket="";
    Report sample=new();
    long at;
    internal readonly Task Running;
    internal static string SecretPath(string dir,Target t)=>Path.Combine(dir,t.Pin+".bin");
    internal static SavedHost? Load(string dir,Target t)=>File.Exists(SecretPath(dir,t))?
        JsonSerializer.Deserialize<SavedHost>(Vault.Read(SecretPath(dir,t))):null;
    internal static SavedHost[] Known(string dir)=>Directory.Exists(dir)?Directory.EnumerateFiles(dir,"*.bin")
        .Where(p=>Rules.Key(Path.GetFileNameWithoutExtension(p))).Select(p=>JsonSerializer.Deserialize<SavedHost>(Vault.Read(p))!)
        .Where(s=>s!=null&&Rules.Key(s.Device)).ToArray():Array.Empty<SavedHost>();
    internal CrewClient(string path,Target primary,string name,bool retry,bool remember,Target? backup=null,Func<Task>? openStandby=null,int localSeats=0)
    {
        dir=path;Retry=retry;this.openStandby=openStandby;this.localSeats=localSeats;Remember=remember;
        primary.Check();backup?.Check();Rules.Name(name);
        if(backup!=null&&backup.Pin==primary.Pin)throw new IOException("Ersatz muss ein anderer Host sein");
        Running=Task.Run(()=>Loop(primary,name,backup,stop.Token));
    }
    internal bool Send(ActionMsg msg)
    {
        if(View==null||pending.Count>=10||stop.IsCancellationRequested)return false;
        pending.Enqueue(msg);return true;
    }
    internal string TakeTicket()=>Interlocked.Exchange(ref ticket,"");
    internal void Update(Report r){Volatile.Write(ref sample,r);Interlocked.Exchange(ref at,Environment.TickCount64);}
    async Task Loop(Target primary,string name,Target? backup,CancellationToken cancel)
    {
        var devices=new Dictionary<string,string>();
        int failures=0;
        Target dest=primary;
        while(!cancel.IsCancellationRequested)
        {
            Current=dest;
            try
            {
                Status=(dest==primary?"Verbinde":"Ersatzhost übernehmen")+" · "+dest.Host;
                if(!devices.TryGetValue(dest.Pin,out string? device))
                    devices[dest.Pin]=device=Load(dir,dest)?.Device??Rules.Secret();
                if(dest==backup&&openStandby!=null)
                {
                    Status="Lokalen Ersatzhost starten";
                    await openStandby();
                    cancel.ThrowIfCancellationRequested();
                }
                using var peer=new Peer();
                Update(new());
                await peer.Connect(dest,device,name,s=>Status=s,cancel);
                bool persisted=false;
                while(!cancel.IsCancellationRequested)
                {
                    pending.TryDequeue(out var cmd);
                    var data=Environment.TickCount64-Interlocked.Read(ref at)<2100?Volatile.Read(ref sample):new();
                    var view=await peer.Exchange(new Tick(data,cmd),cancel);
                    Validate(view);
                    cancel.ThrowIfCancellationRequested();
                    if(view.Remembered&&Remember&&!persisted)
                    {
                        Vault.Save(SecretPath(dir,dest),JsonSerializer.SerializeToUtf8Bytes(
                            new SavedHost(dest with{Ticket=""},device,name,view.Room,dest.Host=="127.0.0.1"?(dest==primary&&localSeats>0?localSeats:Load(dir,dest)?.LocalSeats??0):0)));
                        persisted=true;
                    }
                    failures=0;
                    if(view.Ticket!="")Interlocked.Exchange(ref ticket,view.Ticket);
                    if(view.Notice!="")Note=view.Notice;
                    Status=(dest==primary?"Verbunden":"Ersatzhost aktiv")+" · "+view.Room+" · "+(view.Remembered&&persisted?"gespeichert":"Sitzung");
                    View=view with{Ticket=""};
                    await Task.Delay(550,cancel);
                }
            }
            catch(Denied e){Status=e.Message;break;}
            catch(AuthenticationException){Status="TLS-Identität stimmt nicht · neue Einladung prüfen";break;}
            catch(Exception e) when(e is InvalidDataException or UnauthorizedAccessException or JsonException or System.Security.Cryptography.CryptographicException)
            {Status="Ungültige Crew-Daten oder lokaler Zugriff verweigert";break;}
            catch(Exception) when(cancel.IsCancellationRequested){break;}
            catch(Exception)
            {
                Status="Keine Verbindung · Adresse, Freigabe und Firewall prüfen";
                if(!Retry)break;
                if(++failures>=2&&backup!=null){dest=dest==primary?backup:primary;failures=0;Update(new());}
                Status+=" · neuer Versuch";
            }
            finally{View=null;pending.Clear();Interlocked.Exchange(ref ticket,"");}
            try{await Task.Delay(Math.Min(12000,1500*(1<<Math.Min(failures,3))),cancel);}
            catch(OperationCanceledException){break;}
        }
        View=null;
    }
    static void Validate(Board b)
    {
        if(b.Members==null||b.Access==null||b.Tasks==null||b.Members.Length>192||b.Access.Length>192||b.Tasks.Length>24||
           Rules.Label(b.Room,24)!=b.Room||b.Ticket!=""&&!Rules.Key(b.Ticket)||b.Notice==null||b.Notice.Length>128||
           b.Members.Any(m=>m==null||m.Data==null||m.Data.Clean()!=m.Data||!Rules.Roles.Contains(m.Role)||
             !Guid.TryParseExact(m.Id,"N",out _)||Rules.Label(m.Name,24)!=m.Name)||
           !b.Members.Any(m=>m.Id==b.Self)||b.Members.Select(m=>m.Id).Distinct().Count()!=b.Members.Length||
           b.Tasks.Any(t=>t==null||t.Id==null||Rules.Label(t.Title,60)!=t.Title||Rules.Label(t.By,24)!=t.By)||
           b.Access.Any(a=>a==null||a.Id==null||Rules.Label(a.Name,24)!=a.Name||Rules.Label(a.State,24)!=a.State))
            throw new InvalidDataException();
    }
    public void Dispose(){stop.Cancel();View=null;pending.Clear();Update(new());}
}

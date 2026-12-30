using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;

namespace Clin.FlightAssist;

// The optional deck callback validates individual local slots at the PC.
// No SDK reference, file APIs or settings endpoints are reachable here.
public sealed class DisplayServer: IAsyncDisposable
{
    private readonly DisplayAccess access;
    private readonly DisplayFeed feed;
    private WebApplication? app;
    private const string Cookie="__Host-CLINDisplay";
    private static CookieOptions DeviceCookie(bool trusted)=>new(){HttpOnly=true,Secure=true,Path="/",
        SameSite=SameSiteMode.Strict,MaxAge=TimeSpan.FromDays(trusted?365:180)};
    public Func<string,Deck.Request,Task<Deck.View>>? Control {get;set;}
    public Func<string,PipPad.Request,CancellationToken,Task<PipPad.Reply>>? Pips {get;set;}
    internal Func<string,Link.PlanEdit,Task<bool>>? Commander {get;set;}
    public DisplayFleet Fleet {get;}
    public DisplayDesigner Designer {get;}=new();
    public string Origin {get;private set;}="";
    public DisplayServer(DisplayAccess access,DisplayFeed feed,DisplayFleet? fleet=null){Fleet=fleet??new();this.access=access;this.feed=feed;}
    public async Task Start(IPAddress address,int port,X509Certificate2 certificate)
    {
        if(app!=null||!(DisplayAccess.Private(address)||address.Equals(IPAddress.Loopback)))throw new InvalidOperationException();
        var b=WebApplication.CreateSlimBuilder(new WebApplicationOptions{Args=Array.Empty<string>(),ContentRootPath=AppContext.BaseDirectory});
        b.Configuration.Sources.Clear();
        b.Logging.ClearProviders();
        if(IPAddress.IsLoopback(address)&&Environment.GetEnvironmentVariable("GITHUB_ACTIONS")=="true")
            b.Logging.AddConsole().AddFilter("Microsoft",LogLevel.None)
                .AddFilter("Microsoft.AspNetCore.Server.Kestrel.Https",LogLevel.Debug);
        b.WebHost.ConfigureKestrel(k=>{
            k.AddServerHeader=false;k.Limits.MaxConcurrentConnections=48;k.Limits.MaxRequestBodySize=1024;
            k.Limits.MaxRequestHeadersTotalSize=8192;k.Limits.RequestHeadersTimeout=TimeSpan.FromSeconds(8);
            k.Listen(address,port,listen=>listen.UseHttps(certificate));
        });
        var host=b.Build();
        host.Run(async ctx=>{
            var r=ctx.Request;var reply=ctx.Response;var ct=ctx.RequestAborted;
            if(disabled){reply.StatusCode=503;return;}
            var remote=ctx.Connection.RemoteIpAddress;
            if(remote==null||!(DisplayAccess.Private(remote)||IPAddress.IsLoopback(remote))||
                !r.IsHttps||"https://"+r.Host.Value!=Origin||
                r.Headers.Origin.Count>0&&r.Headers.Origin.ToString()!=Origin)
            {reply.StatusCode=403;return;}
            reply.Headers.CacheControl="no-store";
            reply.Headers["Referrer-Policy"]="no-referrer";
            reply.Headers["X-Content-Type-Options"]="nosniff";
            reply.Headers["Content-Security-Policy"]="default-src 'none'; script-src 'unsafe-inline'; style-src 'unsafe-inline'; img-src data: blob:; connect-src 'self'; frame-ancestors 'none'; base-uri 'none'; form-action 'none'";
            if(r.Method=="GET"&&r.Path=="/")
            {
                reply.ContentType="text/html; charset=utf-8";
                await reply.WriteAsync(DisplayFeed.Html,ct);return;
            }
            if(r.Method=="POST"&&r.Path=="/pair")
            {
                if(r.Headers.Origin.ToString()!=Origin||!r.HasJsonContentType()){reply.StatusCode=403;return;}
                try
                {
                    var pair=await r.ReadFromJsonAsync<Invitation>(ct);
                    var token=access.Pair(pair?.Code,pair?.Name,DateTimeOffset.UtcNow,r.Cookies[Cookie]);
                    if(token==null){reply.StatusCode=403;return;}
                    reply.Cookies.Append(Cookie,token,DeviceCookie(false));
                    reply.StatusCode=204;
                }
                catch(JsonException){reply.StatusCode=400;}
                return;
            }
            var device=access.Find(r.Cookies[Cookie]);
            if(r.Method=="GET"&&r.Path=="/fleet-model")
            {
                if(device==null){reply.StatusCode=403;return;}
                if(!int.TryParse(r.Query["index"],System.Globalization.NumberStyles.None,
                    System.Globalization.CultureInfo.InvariantCulture,out int ordinal)||ordinal is <0 or >=FleetLibrary.Count)
                {reply.StatusCode=400;return;}
                byte[] packet=FleetLibrary.Packet(ordinal);
                reply.ContentType="application/octet-stream";
                reply.Headers.ContentEncoding="gzip";
                await reply.Body.WriteAsync(packet,ct);return;
            }
            if(r.Method=="POST"&&r.Path=="/display-session")
            {
                if(device==null||r.Headers.Origin.ToString()!=Origin||r.ContentLength is >0)
                {reply.StatusCode=403;return;}
                // Renew only an existing pairing. No granting or editing rights from the browser.
                reply.Cookies.Append(Cookie,r.Cookies[Cookie]!,DeviceCookie(device.Trusted));
                reply.StatusCode=204;
                return;
            }
            if(r.Method=="POST"&&r.Path=="/pips")
            {
                if(Pips==null||device==null||r.Headers.Origin.ToString()!=Origin||!r.HasJsonContentType()||
                    r.ContentLength is >512 or 0){reply.StatusCode=403;return;}
                var size=ctx.Features.Get<Microsoft.AspNetCore.Http.Features.IHttpMaxRequestBodySizeFeature>();
                if(size is {IsReadOnly:false})size.MaxRequestBodySize=512;
                PipPad.Request? tap;
                try{tap=await r.ReadFromJsonAsync<PipPad.Request>(ct);}
                catch(JsonException){reply.StatusCode=400;return;}
                catch(Microsoft.AspNetCore.Http.BadHttpRequestException e){reply.StatusCode=e.StatusCode;return;}
                if(tap?.Slot==null||tap.Ticket==null||disabled||access.Find(r.Cookies[Cookie])?.Id!=device.Id)
                {reply.StatusCode=403;return;}
                using var expiry=CancellationTokenSource.CreateLinkedTokenSource(ct);
                expiry.CancelAfter(450);
                try{
                    var state=await Pips(device.Id,tap,expiry.Token);
                    reply.ContentType="application/json";
                    await reply.WriteAsync(JsonSerializer.Serialize(state),ct);
                }catch(OperationCanceledException){if(!reply.HasStarted)reply.StatusCode=408;}
                return;
            }
            if(r.Method=="POST"&&r.Path=="/commander")
            {
                if(Commander==null||device==null||r.Headers.Origin.ToString()!=Origin||!r.HasJsonContentType()||
                    r.ContentLength is not (>0 and <=1024)||!feed.Permitted(device.Id)){reply.StatusCode=403;return;}
                Link.PlanEdit? edit;
                try{edit=await r.ReadFromJsonAsync<Link.PlanEdit>(ct);}catch(JsonException){reply.StatusCode=400;return;}
                if(edit==null||!Link.PlanCatalog.Valid(edit)||disabled||feed.PrivateView||feed.CrewJson==null||
                    access.Find(r.Cookies[Cookie])?.Id!=device.Id||!await Commander(device.Id,edit)){reply.StatusCode=403;return;}
                reply.StatusCode=202;return;
            }
            if(r.Method=="POST"&&r.Path=="/deck")
            {
                if(Control==null||device==null||r.Headers.Origin.ToString()!=Origin||!r.HasJsonContentType()||
                   r.ContentLength is not (>0 and <=512)){reply.StatusCode=403;return;}
                Deck.Request? req;
                try{req=await r.ReadFromJsonAsync<Deck.Request>(ct);}
                catch{reply.StatusCode=400;return;}
                if(req==null||req.Slot==null||req.Ticket==null||disabled||access.Find(r.Cookies[Cookie])?.Id!=device.Id)
                {reply.StatusCode=403;return;}
                var result=await Control(device.Id,req);
                reply.ContentType="application/json";
                await reply.WriteAsync(JsonSerializer.Serialize(result),ct);return;
            }
            if(r.Method=="POST"&&r.Path=="/overview")
            {
                if(device==null||r.Headers.Origin.ToString()!=Origin||!r.HasJsonContentType()){reply.StatusCode=403;return;}
                var size=ctx.Features.Get<Microsoft.AspNetCore.Http.Features.IHttpMaxRequestBodySizeFeature>();
                if(size is {IsReadOnly:false})size.MaxRequestBodySize=10000;
                try
                {
                    var status=await r.ReadFromJsonAsync<DisplayFleet.Overview>(ct);
                    reply.StatusCode=access.Find(r.Cookies[Cookie])?.Id==device.Id&&Fleet.Report(device.Id,status)?204:400;
                }
                catch(JsonException){reply.StatusCode=400;}
                catch(Microsoft.AspNetCore.Http.BadHttpRequestException e){reply.StatusCode=e.StatusCode;}
                return;
            }
            if(r.Method=="HEAD"&&r.Path=="/ping")
            {
                reply.StatusCode=device==null?403:204;return;
            }
            if(r.Method=="POST"&&r.Path=="/design")
            {
                if(device==null||r.Headers.Origin.ToString()!=Origin||!r.HasJsonContentType()||Designer.Read(device.Id)==null)
                {reply.StatusCode=403;return;}
                var size=ctx.Features.Get<Microsoft.AspNetCore.Http.Features.IHttpMaxRequestBodySizeFeature>();
                if(size is {IsReadOnly:false})size.MaxRequestBodySize=180000;
                try
                {
                    var answer=await r.ReadFromJsonAsync<DisplayDesigner.Reply>(ct);
                    reply.StatusCode=answer!=null&&access.Find(r.Cookies[Cookie])?.Id==device.Id&&Designer.Respond(device.Id,answer)?204:409;
                }
                catch(JsonException){reply.StatusCode=400;}
                catch(Microsoft.AspNetCore.Http.BadHttpRequestException e){reply.StatusCode=e.StatusCode;}
                return;
            }
            if(r.Method!="GET"||r.Path!="/events"){reply.StatusCode=404;return;}
            reply.ContentType="text/event-stream";
            try
            {
                await reply.WriteAsync("retry: 1800\n\n",ct);
                PairedDisplay? settings=null;string last="";int idle=0;DisplayDesigner.Draft? sent=null;DisplayFleet.Command? previous=null;
                while(!ct.IsCancellationRequested&&!host.Lifetime.ApplicationStopping.IsCancellationRequested)
                {
                    if(disabled)
                    {
                        await reply.WriteAsync("event: disabled\ndata: {}\n\n",ct);
                        await reply.Body.FlushAsync(ct);return;
                    }
                    if(device==null||access.Active(device.Id) is not {} current)
                    {
                        await reply.WriteAsync("event: revoked\ndata: {}\n\n",ct);
                        await reply.Body.FlushAsync(ct);return;
                    }
                    if(settings!=current)
                    {
                        settings=current;
                        await reply.WriteAsync("event: preferences\ndata: "+current.BrowserOptions()+"\n\n",ct);
                        await reply.Body.FlushAsync(ct);
                    }
                    var command=Fleet.Read(device.Id);
                    if(command!=null&&!ReferenceEquals(command,previous))
                    {
                        previous=command;
                        await reply.WriteAsync("event: fleet\ndata: "+JsonSerializer.Serialize(command)+"\n\n",ct);
                        await reply.Body.FlushAsync(ct);
                    }
                    var draft=Designer.Read(device.Id);
                    if(!ReferenceEquals(draft,sent))
                    {
                        sent=draft;
                        await reply.WriteAsync("event: designer\ndata: "+DisplayDesigner.Wire(draft)+"\n\n",ct);
                        await reply.Body.FlushAsync(ct);
                    }
                    var line=feed.ForDisplay(current.Money,current.Navigation,current.Missions,current.Id);
                    if(line!=last||idle++>=8)
                    {
                        await reply.WriteAsync("data: "+line+"\n\n",ct);
                        await reply.Body.FlushAsync(ct);last=line;idle=0;
                    }
                    await Task.Delay(100,ct);
                }
            }
            catch(OperationCanceledException){}
            catch(IOException){}
            finally{if(device!=null)Designer.Disconnect(device.Id,r.Query["view"].ToString());}
        });
        try
        {
            await host.StartAsync().ConfigureAwait(false);
            Origin=host.Urls.Single().TrimEnd('/');
            app=host;
        }
        catch{await host.DisposeAsync().ConfigureAwait(false);throw;}
    }
    private sealed record Invitation(string Code,string Name);
    // A restart is recoverable. Only a deliberate stop should pause remote clients.
    volatile bool disabled;
    public async Task DisableAsync()
    {
        disabled=true;
        access.Cancel();Designer.Clear();
        await Task.Delay(300).ConfigureAwait(false);
        await DisposeAsync().ConfigureAwait(false);
    }
    public async ValueTask DisposeAsync()
    {
        access.Cancel();Designer.Clear();
        var host=Interlocked.Exchange(ref app,null);
        if(host==null)return;
        try{await host.StopAsync(TimeSpan.FromSeconds(2)).ConfigureAwait(false);}
        finally{await host.DisposeAsync().ConfigureAwait(false);}
    }
}

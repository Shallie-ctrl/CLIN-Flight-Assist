using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Grpc.Core;
using Sc.Game.Telemetry.V1;
using Client=Sc.Game.Telemetry.V1.GameTelemetryService.GameTelemetryServiceClient;
namespace Clin.FlightAssist;

public sealed partial class Telemetry
{
    sealed record Link(Client Client,string Pass,CancellationToken Token);
    Link? link;
    long frameAt,serial;
    public sealed record Catalog(long Serial,string[] Names,string State);
    public volatile Catalog Actions=new(0,Array.Empty<string>(),"Telemetrie verbinden");
    void DisconnectDeck(){
        link=null;Actions=new(++serial,Array.Empty<string>(),"Telemetrie verbinden");
    }
    public void Probe(){
        lock(sync)if(link!=null)_=Probe(link,++serial);
    }
    static Metadata Auth(Link l)=>new(){{"authorization","Bearer "+l.Pass}};
    async Task Probe(Link l,long epoch){
        Actions=new(epoch,Array.Empty<string>(),"Frage SDK ab …");
        try{
            using var call=l.Client.ListTriggerableActionsAsync(new(),Auth(l),DateTime.UtcNow.AddSeconds(3),l.Token);
            var result=await call.ResponseAsync.ConfigureAwait(false);
            var names=result.Actions.Select(x=>x.ActionName).Distinct().Order().ToArray();
            lock(sync)if(serial==epoch)Actions=new(++serial,names,names.Length+" SDK-Aktionen gemeldet");
        }catch{lock(sync)if(serial==epoch)Actions=new(++serial,Array.Empty<string>(),"Abfrage fehlgeschlagen · Game Telemetry Actions prüfen");}
    }
    public string? DeckSession(){
        lock(sync){
            if(link==null||link.Token.IsCancellationRequested||Environment.TickCount64-frameAt>750||Current==null)return null;
            var sample=Map(Current);
            return sample.Active&&!sample.Menu?serial+"|"+sample.ShipClass+"|"+sample.Ship:null;
        }
    }
    internal async Task<DeckFeedback> Press(string action,string session){
        try{
            AsyncUnaryCall<TriggerGameActionResponse> call;
            Link sent;
            lock(sync){
                if(link==null||DeckSession()!=session||!Actions.Names.Contains(action))return new("Sitzung geändert");
                sent=link;
                call=link.Client.TriggerGameActionAsync(new(){ActionName=action},Auth(link),DateTime.UtcNow.AddMilliseconds(800),link.Token);
            }
            using(call){
                var reply=await call.ResponseAsync.ConfigureAwait(false);
                return DeckFeedback.From(reply,sent.Pass);
            }
        }catch(RpcException ex){
            return new("Keine Bestätigung · Spiel prüfen","Verbindung zum Spiel · "+ex.StatusCode);
        }catch(Exception ex){return new("Keine Bestätigung · Spiel prüfen",ex.GetType().Name);}
    }
}

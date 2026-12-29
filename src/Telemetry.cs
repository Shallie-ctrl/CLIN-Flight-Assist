using System;
using System.Threading;
using System.Threading.Tasks;
using Grpc.Core;
using Grpc.Net.Client;
using Sc.Game.Telemetry.V1;

namespace Clin.FlightAssist;

public sealed partial class Telemetry : IDisposable
{
    public volatile TelemetryStreamResponse? Current;
    public event Action<FlightSample,ulong>? Sample;
    public event Action<string>? Status;
    private CancellationTokenSource? cancel;
    private readonly object sync=new();
    public void Start(string pass)
    {
        Stop();
        var cts = new CancellationTokenSource();
        lock(sync)cancel=cts;
        _=Task.Run(()=>Run(pass,cts));
    }
    public void Stop() { CancellationTokenSource? c;lock(sync){c=cancel;cancel=null;DisconnectDeck();} try { c?.Cancel(); } catch(ObjectDisposedException) { } }
    public void Dispose()=>Stop();
    private async Task Run(string pass,CancellationTokenSource owner)
    {
        var token=owner.Token;
        try
        {
            while(!token.IsCancellationRequested)
            {
                StatusIf("Verbinde …",owner);
                try
                {
                    using var channel=GrpcChannel.ForAddress("http://127.0.0.1:2942",new GrpcChannelOptions{DisposeHttpClient=true,HttpHandler=new System.Net.Http.SocketsHttpHandler{UseProxy=false,AllowAutoRedirect=false}});
                    var client=new GameTelemetryService.GameTelemetryServiceClient(channel);
                    using var idle=CancellationTokenSource.CreateLinkedTokenSource(token);
                    idle.CancelAfter(TimeSpan.FromSeconds(6));
                    using var call=client.TelemetryStream(new TelemetryStreamRequest(),
                        new Metadata {{"authorization","Bearer "+pass}}, cancellationToken:idle.Token);
                    Link? lastLink=null;ulong? last=null;
                    ActorContract? saved=null;
                    while(await call.ResponseStream.MoveNext(idle.Token).ConfigureAwait(false))
                    {
                        var f=call.ResponseStream.Current;
                        if(f.Header==null || last==f.Header.Sequence) continue;
                        last=f.Header.Sequence;
                        idle.CancelAfter(TimeSpan.FromSeconds(6));
                        if(token.IsCancellationRequested || cancel!=owner) break;
                        lock(sync)
                        {
                            if(cancel!=owner)break;
                            var contract=f.Actor?.State?.TrackedContract;
                            if(contract==null || saved?.Revision!=contract.Revision || contract.Details!=null)saved=contract;
                            else if(saved?.Details!=null)contract.Details=saved.Details;
                            Current=f;frameAt=Environment.TickCount64;
                            if(lastLink==null){lastLink=link=new(client,pass,idle.Token);_=Probe(link,++serial);}
                            Status?.Invoke("Verbunden");
                            Sample?.Invoke(Map(f),last.Value);
                        }
                    }
                }
                catch(RpcException e) when(e.StatusCode==StatusCode.Unauthenticated)
                { StatusIf("Passphrase ungültig – neu verbinden",owner); return; }
                catch(RpcException e) when(e.StatusCode==StatusCode.Unimplemented)
                { StatusIf("API nicht kompatibel (SDK / Spielversion)",owner); return; }
                catch(Exception) when(!token.IsCancellationRequested)
                { /* no exception contents or secret are written to logs */ }
                finally {lock(sync)if(cancel==owner)DisconnectDeck();}
                if(token.IsCancellationRequested) break;
                StatusIf("Keine Live-Daten – neuer Versuch …",owner);
                await Task.Delay(2500,token).ConfigureAwait(false);
            }
        }
        catch(OperationCanceledException) { }
        catch(Exception) { StatusIf("Verbindung beendet",owner); }
        finally { Interlocked.CompareExchange(ref cancel,null,owner); owner.Dispose(); }
    }
    private void StatusIf(string s,CancellationTokenSource owner)
    { lock(sync)if(cancel==owner && !owner.IsCancellationRequested) Status?.Invoke(s); }
    public static FlightSample Map(TelemetryStreamResponse f)
    {
        var v=f.Vehicle?.State;
        var flight=v?.Flight;
        var i=flight?.Instruments;
        var st=flight?.State;
        var actor=f.Actor?.State;
        string why=f.Game==null || (int)f.Game.State!=3?"Keine aktive Spielsitzung":
            v==null?"Keine Fahrzeugdaten":(int)v.Type!=1?"Kein Raumschiff":
            actor==null?"Spielerstatus fehlt":(int)actor.CrewRole!=1?"Keine Pilotenrolle":
            (int)actor.Locomotion==1 || (int)actor.Locomotion==2?"Pilotensitz verlassen":
            v.QuantumTravel!=null && (int)v.QuantumTravel.State==4?"Quantum-Reise":
            i==null || st==null?"Fluginstrumente fehlen":"";
        var id=string.IsNullOrWhiteSpace(v?.ClassName)?v?.Name:v.ClassName;
        var qt=v?.QuantumTravel;
        var power=v?.Power;
        var vit=f.Actor?.Vitals;
        static double? Ratio(Gauge? g)=>g!=null&&g.Max>0&&float.IsFinite(g.Max)&&g.Current>=0&&g.Current<=g.Max?(double)g.Current/g.Max:null;
        bool pilot=actor!=null && (int)actor.CrewRole==1 && v!=null && (int)v.Type==1 && (int)actor.Locomotion is not (1 or 2);
        Systems? data=f.Game==null || (int)f.Game.State!=3 || actor==null ? null : new Systems(
            Pilot:pilot,Landed:st?.IsLanded??false,Power:power?.Powerplants,Spooled:v?.MasterMode?.Spooled,Quantum:(int?)qt?.State??0,Ready:qt!=null&&qt.SpoolRatio>=.999f&&qt.CalibrationRatio>=.999f,
            Mode:actor.HasOperatorMode?(int)actor.OperatorMode:0,Master:(int?)v?.MasterMode?.Mode??0,
            ShieldPower:power==null||v?.Shields==null?null:power.ShieldGenerators&&power.ShieldEmitters,
            Shield:v?.Shields?.Level,Engines:power?.Engines,Weapons:power?.Weapons,Vtol:st?.HasVtol==true?(int)st.Vtol:0,
            Coupled:flight?.Settings?.IfcsCoupled?.Active,Reserve:i?.Boost?.Reserves,Calibration:qt?.CalibrationRatio,Target:qt?.Destination?.Id,Health:v?.HasHealth==true?v.Health:null,
            Hydrogen:i?.HydrogenFuel,Fuel:i?.HasQuantumFuel==true?i.QuantumFuel:null,
            Vital:Ratio(vit?.Health),Oxygen:Ratio(vit?.Oxygen),Drink:Ratio(vit?.Thirst),Eat:Ratio(vit?.Hunger),Air:f.Actor?.Environment?.BreathableAtmosphere);
        return new(v?.Name??"",id??"",why.Length==0,st?.IsLanded??false,i?.HasAltitude??false,
            (double?)i?.RadarAltitude??double.NaN,(double?)i?.VerticalSpeedIndicator??double.NaN,(double?)i?.Speed??double.NaN,
            st?.HasGear==true?(int)st.Gear:0,(int?)v?.Annunciators?.Prox??0,(int?)v?.Annunciators?.Misl??0,why,f.Game?.MenuOpen==true,data);
    }
}

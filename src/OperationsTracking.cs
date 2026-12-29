using System;
using System.Text.Json;

namespace Clin.FlightAssist;

// The page supplies relative image coordinates only. The flight loop owns identity,
// foreground checks, telemetry freshness and projection. Never persist a stream token.
internal sealed class HangarTracking
{
    private long sequence;
    private double received=-1,aspect,x,y;
    private bool target;
    HudLabel? label;
    public HudLabel? Label=>Sharing&&target?label:null;
    public bool Sharing {get;private set;}
    public void End()
    {
        Sharing=target=false;
        received=-1;
    }
    public bool Read(string json,long utcMilliseconds,double now)
    {
        target=false;label=null;
        if(json.Length>384||!double.IsFinite(now)||now<0)return false;
        try
        {
            using var doc=JsonDocument.Parse(json,new JsonDocumentOptions{MaxDepth=2});
            var r=doc.RootElement;
            if(r.ValueKind!=JsonValueKind.Object||!r.TryGetProperty("kind",out var k)||
               k.ValueKind!=JsonValueKind.String||!r.TryGetProperty("seq",out var q)||!q.TryGetInt64(out long seq)||
               seq<=sequence)return false;
            sequence=seq;
            string? type=k.GetString();
            if(type=="stop"){End();return true;}
            if(!r.TryGetProperty("utc",out var stamp)||!stamp.TryGetInt64(out long t)||
               (double)utcMilliseconds-t is < -50 or >400)return false;
            if(type=="start"){Sharing=true;return true;}
            if(!Sharing||now<received)return false;
            if(type=="search")return true;
            if(type!="lock"||!r.TryGetProperty("x",out var a)||!a.TryGetDouble(out x)||!(x is >=0 and <=1)||
               !r.TryGetProperty("y",out var b)||!b.TryGetDouble(out y)||!(y is >=0 and <=1)||
               !r.TryGetProperty("aspect",out var ratio)||!ratio.TryGetDouble(out aspect)||!(aspect is >=.4 and <=6))
                return false;
            if(r.TryGetProperty("box",out var box))
            {
                if(box.ValueKind!=JsonValueKind.Array||box.GetArrayLength()!=4)return false;
                var region=new HudLabel(x,y,box[0].GetDouble(),box[1].GetDouble(),box[2].GetDouble(),box[3].GetDouble());
                if(!region.Valid)return false;
                label=region;
            }
            // Delayed messages may use up part of the freshness budget in transit.
            received=now-Math.Max(0,utcMilliseconds-t)/1000d;
            return target=true;
        }
        catch(FormatException){return false;}
        catch(JsonException){return false;}
        catch(InvalidOperationException){return false;}
    }
    public Aim? Current(double now,double windowAspect,int fov,bool foreground)
    {
        if(!Sharing||!target||!foreground||!(now-received is >=0 and <.4)||
            !(windowAspect is >=.4 and <=6)||Math.Abs(aspect/windowAspect-1)>.04||fov is <45 or >150)
        {
            target=false;
            return null;
        }
        return Aim.FromImage(x,y,windowAspect,fov,null);
    }
}

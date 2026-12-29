using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Clin.FlightAssist;

// The PC owns the draft. The paired browser only supplies its current layout
// and acknowledges the result. No filesystem or SDK operations are exposed.
public sealed class DisplayDesigner
{
    public sealed record Draft(string Id,string Action,JsonElement? Profile=null,int Width=0,int Height=0,string Client="");
    public sealed record Reply(string Id,string Action,string Client,JsonElement? Profile=null,int Width=0,int Height=0);
    private readonly Dictionary<string,Draft> drafts=new();
    private readonly object gate=new();
    public Draft Begin(string device)
    {
        lock(gate)return drafts[device]=new(Guid.NewGuid().ToString("N"),"request");
    }
    public Draft? Read(string device)
    {
        lock(gate)return drafts.GetValueOrDefault(device);
    }
    public void End(string device,string id)
    {
        lock(gate)if(drafts.GetValueOrDefault(device)?.Id==id)drafts.Remove(device);
    }
    public void Disconnect(string device,string? client)
    {
        lock(gate)
        {
            if(drafts.TryGetValue(device,out var d)&&d.Action=="preview"&&d.Client==client)
                drafts[device]=d with{Action="cancel",Profile=null};
        }
    }
    public void Clear(){lock(gate)drafts.Clear();}
    private static bool Valid(JsonElement? profile)=>profile is {ValueKind:JsonValueKind.Object} p&&
        p.TryGetProperty("version",out var version)&&version.ValueKind==JsonValueKind.Number&&version.TryGetInt32(out int v)&&v==1&&
        p.GetRawText().Length<=120000;
    public bool Respond(string device,Reply r)
    {
        lock(gate)
        {
            if(!drafts.TryGetValue(device,out var d)||d.Id!=r.Id||r.Client is not {Length:32}||
               !Guid.TryParseExact(r.Client,"N",out _)||d.Client!=""&&d.Client!=r.Client)return false;
            if(r.Action=="ready"&&d.Action=="request"&&Valid(r.Profile)&&r.Width is >=100 and <=16384&&r.Height is >=100 and <=16384)
                drafts[device]=new(d.Id,"preview",r.Profile!.Value.Clone(),r.Width,r.Height,r.Client);
            else if(r.Action=="saved"&&d.Action=="commit")
                drafts[device]=d with{Action="saved",Profile=null};
            else if(r.Action=="cancel"&&d.Action is "request" or "preview" or "commit" or "cancel")
                drafts[device]=d with{Action="cancel",Profile=null};
            else return false;
            return true;
        }
    }
    public bool Edit(string device,string id,JsonElement profile,bool commit)
    {
        lock(gate)
        {
            if(!drafts.TryGetValue(device,out var d)||d.Id!=id||d.Action!="preview"||!Valid(profile))return false;
            drafts[device]=d with{Action=commit?"commit":"preview",Profile=profile.Clone()};
            return true;
        }
    }
    public static string Wire(Draft? d)=>d==null?"null":JsonSerializer.Serialize(new{id=d.Id,action=d.Action,profile=d.Profile,client=d.Client});
}

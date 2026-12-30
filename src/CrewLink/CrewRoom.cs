using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;

namespace Clin.FlightAssist.Link;

internal sealed record Contact(string Id,string Name,string Role,bool Trusted=false,bool Blocked=false,bool Admin=false);
internal sealed partial class CrewRoom
{
    sealed class State
    {
        public long Seen;
        public bool? Ready;
        public bool Sos;
        public Report Data=new();
    }
    readonly object gate=new();
    readonly Dictionary<string,Contact> book;
    readonly Dictionary<string,State> active=new();
    readonly Dictionary<string,long> waiting=new();
    readonly Dictionary<string,(long Until,bool Admin)> invites=new();
    readonly List<TaskItem> tasks=new();
    readonly string file;
    readonly string name;
    readonly int limit;
    int round;
    readonly Func<long> time;
    long Now=>time();
    internal CrewRoom(string dir,string room,int capacity,Func<long>? clock=null)
    {
        time=clock??(()=>Environment.TickCount64);
        name=Rules.Name(room);
        limit=capacity is >=2 and <=32?capacity:throw new ArgumentOutOfRangeException(nameof(capacity));
        file=Path.Combine(dir,"members.bin");
        book=File.Exists(file)?JsonSerializer.Deserialize<Dictionary<string,Contact>>(Vault.Read(file))??throw new InvalidDataException():new();
        foreach(var label in new[]{"Besatzung an Bord","Stationen besetzt","Systeme geprüft","Startfreigabe erhalten"})
            tasks.Add(new(Guid.NewGuid().ToString("N"),label));
    }
    void Save()=>Vault.Save(file,JsonSerializer.SerializeToUtf8Bytes(book.Where(p=>p.Value.Trusted||p.Value.Blocked).ToDictionary()));
    void Put(string key,Contact next)
    {
        var old=book.GetValueOrDefault(key);
        book[key]=next;
        try{Save();}catch{if(old==null)book.Remove(key);else book[key]=old;throw;}
    }
    void Purge()
    {
        foreach(var p in invites.Where(x=>x.Value.Until<=Now).ToArray())invites.Remove(p.Key);
        foreach(var p in waiting.Where(x=>x.Value<=Now).ToArray()){waiting.Remove(p.Key);book.Remove(p.Key);}
        // The socket owns its slot until Leave. Do not let an old socket close a newer one.
    }
    internal string Issue(bool admin=false)
    {
        lock(gate)
        {
            Purge();
            if(invites.Count>=48)throw new InvalidOperationException("Zu viele offene Einladungen");
            string code=Rules.Secret();invites.Add(Rules.Hash(code),(Now+600000,admin));return code;
        }
    }
    internal void CancelTickets(){lock(gate)invites.Clear();}
    internal string[] ListAccess(){lock(gate)return AccessList().Select(a=>a.Name+" · "+a.State+" · "+a.Id).ToArray();}
    internal void Revoke(string id)
    {
        lock(gate)
        {
            var key=book.Single(x=>x.Value.Id==id).Key;
            Change(key,"forget");
        }
    }
    internal string Join(Hello hello,out string key)
    {
        key="";
        if(hello.Version!=1||!Rules.Key(hello.Device))return "invalid";
        var user=Rules.Name(hello.Name);
        lock(gate)
        {
            Purge();
            key=Rules.Hash(hello.Device);
            if(book.TryGetValue(key,out var existing)&&existing.Blocked)return "blocked";
            if(active.ContainsKey(key))return "busy";
            bool admin=Rules.Key(hello.Ticket)&&invites.TryGetValue(Rules.Hash(hello.Ticket),out var invite)&&invite.Admin;
            if(existing==null||admin)
            {
                if(!Rules.Key(hello.Ticket)||!invites.ContainsKey(Rules.Hash(hello.Ticket)))return "invalid";
                if(book.Count>=192&&existing==null||waiting.Count>=16&&!admin)return "full";
                if(book.Values.Any(c=>!c.Blocked&&c.Id!=existing?.Id&&string.Equals(c.Name,user,StringComparison.OrdinalIgnoreCase)))return "name";
                var c=existing??new(Guid.NewGuid().ToString("N"),user,"Crew");
                invites.Remove(Rules.Hash(hello.Ticket));
                if(admin){Put(key,c with{Trusted=true,Admin=true});waiting.Remove(key);}
                else{book[key]=c;waiting[key]=Now+120000;}
            }
            return Status(key);
        }
    }
    internal string Status(string key)
    {
        lock(gate)
        {
            Purge();
            if(!book.TryGetValue(key,out var c)||c.Blocked)return "denied";
            if(waiting.ContainsKey(key))return "pending";
            if(active.ContainsKey(key))return "busy";
            if(active.Count>=limit||(!c.Admin&&active.Count==limit-1&&!active.Keys.Any(x=>book[x].Admin)))return "full";
            active[key]=new(){Seen=Now};
            return "ok";
        }
    }
    internal void Leave(string key){lock(gate)active.Remove(key);}
    Access[] AccessList()=>book.Select(x=>new Access(x.Value.Id,x.Value.Name,
        x.Value.Blocked?"Gesperrt":waiting.ContainsKey(x.Key)?"Anfrage":x.Value.Admin?"Leitung":x.Value.Trusted?"Vertraut":"Sitzung")).ToArray();
    void Change(string key,string op)
    {
        Contact c=book[key];
        if(op=="forget")
        {
            book.Remove(key);
            try{Save();}catch{book[key]=c;throw;}
        }
        else if(op=="block")Put(key,c with{Trusted=false,Admin=false,Blocked=true});
        else if(op is "trust" or "approve"&& !c.Blocked)
        {
            if(op=="trust")Put(key,c with{Trusted=true});
            waiting.Remove(key);return;
        }
        else return;
        RemoveOrders(c.Id);active.Remove(key);waiting.Remove(key);
    }
    (string,string) Command(string key,ActionMsg msg)
    {
        var me=book[key];var state=active[key];
        if(msg.Op=="plan")return ("Plan · "+Edit(me,msg.Edit),"");
        if(msg.Op=="sos"){state.Sos=msg.Value=="on";return ("Notruf aktualisiert","");}
        if(msg.Op=="ready"&&round>0&&msg.Round==round){state.Ready=msg.Value=="yes";return ("Antwort übermittelt","");}
        int idx=tasks.FindIndex(t=>t.Id==msg.Id);
        if(msg.Op=="check"&&idx>=0)
        {
            tasks[idx]=tasks[idx] with{By=msg.Value=="yes"?me.Name:""};return ("Checkliste aktualisiert","");
        }
        if(!me.Admin)return ("Keine Berechtigung oder veraltete Abfrage","");
        switch(msg.Op)
        {
            case "invite":return ("Einmalig · 10 Minuten gültig",Issue());
            case "cancel":invites.Clear();break;
            case "round":round++;foreach(var a in active.Values)a.Ready=null;break;
            case "reset":for(int i=0;i<tasks.Count;i++)tasks[i]=tasks[i] with{By=""};break;
            case "add" when tasks.Count<24&&Rules.Label(msg.Value,60) is {Length:>0} label:
                tasks.Add(new(Guid.NewGuid().ToString("N"),label));break;
            case "remove" when idx>=0:tasks.RemoveAt(idx);break;
            default:
                var other=book.FirstOrDefault(x=>x.Value.Id==msg.Id);
                if(other.Key==null)return ("Eintrag nicht mehr verfügbar oder Liste voll","");
                if(msg.Op=="role"&&Rules.Roles.Contains(msg.Value)&&!other.Value.Blocked)Put(other.Key,other.Value with{Role=msg.Value});
                else if(other.Key!=key&&!other.Value.Admin&&msg.Op is "trust" or "approve" or "forget" or "block")Change(other.Key,msg.Op);
                else return ("Aktion nicht zulässig","");
                break;
        }
        return ("Übernommen","");
    }
    internal Reply Poll(string key,Tick tick)
    {
        lock(gate)
        {
            Purge();
            if(!active.TryGetValue(key,out var state))return new("denied");
            state.Seen=Now;
            state.Data=tick.Data.Clean();
            var (note,ticket)=tick.Action==null?("",""):Command(key,tick.Action);
            var me=book[key];
            Report Current(string k)=>active.TryGetValue(k,out var a)&&Now-a.Seen<=3500?a.Data:new();
            var rows=new List<Member>();
            foreach(var pair in book)
            {
                string k=pair.Key;var c=pair.Value;
                if(c.Blocked||waiting.ContainsKey(k))continue;
                active.TryGetValue(k,out var a);
                if(a!=null&&Now-a.Seen>6500)a=null;
                var r=Current(k);
                string group="";
                if(r.Channel!=""&&r.Ship!="")
                {
                    var pilots=active.Keys.Where(p=>Current(p) is {Pilot:{} v} rp&&
                        rp.Channel==r.Channel&&rp.Ship==r.Ship&&string.Equals(v.Model,r.Ship,StringComparison.OrdinalIgnoreCase)).ToArray();
                    if(pilots.Length==1)group=book[pilots[0]].Id;
                }
                rows.Add(new(c.Id,c.Name,c.Role,a!=null,a?.Ready,a?.Sos??false,r with{Channel="",Ship=""},group));
            }
            return new("ok",new(name,me.Id,me.Admin,rows.ToArray(),me.Admin?AccessList():Array.Empty<Access>(),tasks.ToArray(),round,note,ticket,me.Trusted,plan));
        }
    }
}

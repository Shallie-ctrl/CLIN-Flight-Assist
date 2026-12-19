using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using Google.Protobuf;
using Sc.Game.Telemetry.V1;

namespace Clin.FlightAssist;
internal sealed class Inspector
{
    internal static Dictionary<string,string> Fields(IMessage packet)
    {
        var result=new Dictionary<string,string>();
        void Visit(string path,object? value)
        {
            if(value is IMessage message)
            {
                foreach(var field in message.Descriptor.Fields.InFieldNumberOrder())
                {
                    if(field.Name is "player_name" or "shard_id" or "shard_name" or "contract_id")continue;
                    if(field.ContainingOneof!=null&&!field.Accessor.HasValue(message))continue;
                    Visit(path.Length==0?field.Name:path+"."+field.Name,field.Accessor.GetValue(message));
                }
            }
            else if(value is string text)result[path]=text;
            else if(value is IEnumerable list)
            {
                int index=0;
                foreach(var item in list)Visit(path+"["+(index++)+"]",item);
            }
            else if(value!=null)result[path]=Convert.ToString(value,CultureInfo.InvariantCulture)??"";
        }
        Visit("",packet);return result;
    }
    private sealed record Entry(DateTimeOffset Time,string Kind,string Text,TelemetryStreamResponse? Packet=null,BalanceChange? Change=null);
    private sealed class Recording
    {
        private readonly Channel<Entry> pending=Channel.CreateBounded<Entry>(512);
        private readonly Task worker;
        public volatile string? Error;
        public Recording(string path)
        {
            var stream=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.Read);
            worker=Task.Run(async ()=>{
                try
                {
                    using var writer=new StreamWriter(stream,new UTF8Encoding(false)){AutoFlush=true};
                    await foreach(var entry in pending.Reader.ReadAllAsync())
                    {
                        var data=entry.Packet==null?null:Fields(entry.Packet);
                        await writer.WriteLineAsync(JsonSerializer.Serialize(new{entry.Time,entry.Kind,entry.Text,entry.Change,Fields=data}));
                    }
                }
                catch(Exception ex){Error=ex.Message;pending.Writer.TryComplete();}
                finally{stream.Dispose();}
            });
        }
        public void Add(Entry e)
        {
            if(Error!=null||pending.Writer.TryWrite(e))return;
            Error="Schreibpuffer voll";pending.Writer.TryComplete();
        }
        public void Finish(){pending.Writer.TryComplete();worker.GetAwaiter().GetResult();}
    }
    private readonly object sync=new();
    private readonly BalanceTracker tracker=new();
    private readonly Queue<string> lines=new();
    private readonly List<BalanceChange> changes=new();
    private Recording? output;
    private double next,last=-100;
    private string? context;
    private string? error;
    public void Start(string path)
    {
        lock(sync)
        {
            if(output!=null)return;
            output=new Recording(path);tracker.Break();context=null;last=-100;next=0;
            changes.Clear();lines.Clear();error=null;Note("START","SDK 5.0.4");
        }
    }
    public void Stop()
    {
        Recording? file;
        lock(sync)
        {
            file=output;if(file==null)return;
            Note("STOP","");output=null;tracker.Break();
        }
        file.Finish();lock(sync)error=file.Error;
    }
    private void Note(string kind,string text,BalanceChange? change=null)
    {
        var time=DateTimeOffset.Now;
        lines.Enqueue($"{time:HH:mm:ss}   {kind}   {text}");
        while(lines.Count>300)lines.Dequeue();
        output?.Add(new Entry(time,kind,text,null,change));
    }
    public void Mark(string text)
    {
        lock(sync)if(output!=null)Note("MARK",text);
    }
    public void Gap()
    {
        lock(sync)
        {
            if(last>=0)Note("GAP","Stream");
            tracker.Break();context=null;last=-100;
        }
    }
    public void Accept(TelemetryStreamResponse f,double now)
    {
        lock(sync)
        {
            try
            {
                if(last>=0&&now-last>=1.5)Gap();
                last=now;
                if(f.Events!=null)foreach(var ev in f.Events.Events)Note("SDK",ev.Type.ToString());
                var a=f.Actor?.State;var v=f.Vehicle?.State;
                var c=a?.TrackedContract;var loc=a?.Location;
                string place=loc==null?"":string.Join(" › ",loc.Hierarchy.Select(x=>string.IsNullOrEmpty(x.DisplayName)?x.Id:x.DisplayName));
                string title=c?.Details?.Title??"";
                string state=$"{f.Game?.State} · {a?.Locomotion} · {place} · {v?.ClassName} · {v?.MasterMode?.Mode} · {v?.QuantumTravel?.State} · {title} {c?.Revision}";
                if(state!=context){Note("STATE",state);context=state;}
                if(output==null||output.Error!=null)return;
                if(now>=next)
                {
                    next=now+1;
                    output.Add(new Entry(DateTimeOffset.Now,"FRAME","",f));
                }
                if(a==null||(int?)f.Game?.State!=3){tracker.Break();return;}
                var change=tracker.Feed(a.PlayerName,a.UecBalance,now,DateTimeOffset.Now,place,title);
                if(change!=null)
                {
                    changes.Add(change);Note("aUEC",$"{change.Delta:+#,0;-#,0;0}   ·   {place}",change);
                }
            }
            catch(Exception ex){error=ex.Message;tracker.Break();}
        }
    }
    public (bool Running,string? Error,string[] Log,BalanceChange[] Entries) Read()
    {
        lock(sync)return(output!=null,output?.Error??error,lines.Reverse().ToArray(),changes.ToArray());
    }
    public bool Active {get{lock(sync)return output!=null;}}
}

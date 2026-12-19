using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
namespace Clin.FlightAssist;
public static class Ledger
{
    public static string Key(BalanceChange x)=>$"{x.When.UtcTicks}_{x.Before}_{x.After}";
    public static int Import(IEnumerable<string> lines,Dictionary<string,BalanceChange> entries)
    {
        int invalid=0;
        foreach(var line in lines)
        {
            if(string.IsNullOrWhiteSpace(line))continue;
            try
            {
                using var doc=JsonDocument.Parse(line);
                var root=doc.RootElement;
                if(!root.TryGetProperty("Kind",out var kind)){invalid++;continue;}
                if(kind.GetString()!="aUEC")continue;
                if(!root.TryGetProperty("Change",out var node)||!node.TryGetProperty("Before",out _)||
                    !node.TryGetProperty("After",out _)||node.Deserialize<BalanceChange>() is not {} x ||
                    x.When==default||x.Before<0||x.After<0||x.Delta==0||x.Location==null||x.Contract==null)
                {invalid++;continue;}
                entries.TryAdd(Key(x),x);
            }
            catch(JsonException){invalid++;}
            catch(InvalidOperationException){invalid++;}
        }
        return invalid;
    }
    public static bool InPeriod(DateTime date,DateTime today,int range)
    {
        date=date.Date;today=today.Date;
        return range switch {
            1=>date==today,2=>date==today.AddDays(-1),
            3=>date>=today.AddDays(-(((int)today.DayOfWeek+6)%7))&&date<=today,
            4=>date.Year==today.Year&&date.Month==today.Month,
            5=>date.Year==today.Year,_=>true};
    }
}

public sealed record Booking(string Id,DateTimeOffset When,decimal Amount,string Source,string Category,string Note,string Location,string Contract,long? Before=null,long? After=null)
{
    public static Booking From(BalanceChange x,string source)=>new(Ledger.Key(x),x.When,x.Delta,source,"Unbekannt","",x.Location,x.Contract,x.Before,x.After);
    public static Booking Legacy(JournalRow row)=>new("journal-"+row.Zeit.UtcTicks+"-"+row.Wert?.ToString(System.Globalization.CultureInfo.InvariantCulture)+"-"+row.Quelle+"-"+row.Eintrag+"-"+row.Mission,row.Zeit,row.Wert??0,row.Quelle,"Unbekannt",row.Eintrag,"",row.Mission);
    public bool Valid()=>!string.IsNullOrWhiteSpace(Id)&&When!=default&&Source!=null&&Category!=null&&Note!=null&&Location!=null&&Contract!=null&&
        Amount is >=-1e19m and <=1e19m&&Before is not <0&&After is not <0&&Before.HasValue==After.HasValue;
}

public static class FinanceStore
{
    public static List<Booking> Read(string path)
    {
        var data=JsonSerializer.Deserialize<List<Booking>>(File.ReadAllText(path))??throw new InvalidDataException();
        var ids=new HashSet<string>();
        foreach(var b in data)if(b==null||!b.Valid()||!ids.Add(b.Id))throw new InvalidDataException("Buchungsdatei ungültig");
        return data;
    }
    public static void Save(string path,List<Booking> data)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try
        {
            File.WriteAllText(tmp,JsonSerializer.Serialize(data));
            if(File.Exists(path))File.Replace(tmp,path,path+".bak");else File.Move(tmp,path);
        }
        finally{if(File.Exists(tmp))File.Delete(tmp);}
    }
    public static bool Insert(List<Booking> data,Booking b)
    {
        if(!b.Valid())throw new InvalidDataException("Buchung ungültig");
        if(data.Exists(r=>r.Id==b.Id))return false;
        // Inspector and dashboard can observe the same stable change a few frames apart.
        if(b.Before!=null&&data.Exists(r=>r.Source!=b.Source&&
            Math.Abs((r.When-b.When).TotalSeconds)<=1.5&&
            (r.Before==b.Before&&r.After==b.After||r.Before==null&&r.Source=="SDK"&&r.Amount==b.Amount)))return false;
        data.Add(b);return true;
    }
}

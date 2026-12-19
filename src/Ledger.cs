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

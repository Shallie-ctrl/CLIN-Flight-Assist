using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Clin.FlightAssist;

// The wire protocol accepts an ordinal only. No path, URL, or user file can be requested.
public static class FleetLibrary
{
    public const int Count = 253;
    static Stream Open(string name) => typeof(FleetLibrary).Assembly.GetManifestResourceStream("Flight.Fleet."+name)
        ?? throw new InvalidDataException("Modellbestand unvollständig.");
    static string Text(string name)
    {
        using var r=new StreamReader(Open(name+".json"));
        return r.ReadToEnd().Trim();
    }
    static readonly string ships=Text("Ships");
    static readonly Dictionary<string,int> models=Index();
    static Dictionary<string,int> Index()
    {
        var index=new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase);
        using var entries=JsonDocument.Parse(ships);
        foreach(var row in entries.RootElement.EnumerateArray())index.Add(row[2].GetString()!,row[3].GetInt32());
        return index;
    }
    public static int? Resolve(string? className)=>className!=null&&models.TryGetValue(className,out var n)?n:null;
    internal static string Populate(string page)=>page.Replace("/*Commander44*/[]",Link.PlanCatalog.Json).Replace("/*Ships43*/[]",ships)
        .Replace("/*Places43*/[]",Text("Places")).Replace("/*Recipes43*/[]",Text("Recipes"));
    public static byte[] Packet(int number)
    {
        if(number<0||number>=Count)throw new ArgumentOutOfRangeException(nameof(number));
        using var part=Open("Hulls"+(number/32).ToString(System.Globalization.CultureInfo.InvariantCulture)+".pack");
        using var r=new BinaryReader(part);
        part.Position=(number%32)*4;
        int offset=r.ReadInt32(),end=r.ReadInt32();
        if(offset<0||end<=offset||end>part.Length||end-offset>1048576)throw new InvalidDataException();
        part.Position=offset;
        return r.ReadBytes(end-offset);
    }
}

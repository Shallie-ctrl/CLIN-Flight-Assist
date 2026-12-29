using System;
using System.Collections.Generic;
using System.Linq;

namespace Clin.FlightAssist;

// Only resolve the vehicle in the confirmed pilot frame. An older frame or
// a ship profile selected in the editor is not evidence of the current ship.
public static class BoardingModel
{
    private static readonly Dictionary<string,string> Models=ModelPhones.English.Keys
        .ToDictionary(Catalog.Norm,x=>x,StringComparer.Ordinal);
    private static readonly string[] Makers=Catalog.Base().SelectMany(v=>new[]{v.Maker,v.Key.Split('_')[0][1..]})
        .Concat(new[]{"Anvil Aerospace","Aegis Dynamics","Origin Jumpworks","Origin Jumpworks GmbH",
            "Drake Interplanetary","Crusader Industries","Roberts Space Industries","Argo Astronautics",
            "Musashi Industrial and Starflight Concern","Consolidated Outland","Gatac Manufacture","Kruger Intergalactic"})
        .Distinct(StringComparer.OrdinalIgnoreCase).OrderByDescending(x=>x.Length).ToArray();

    public static string Resolve(string? label,string? maker,string? id)
    {
        if(string.IsNullOrWhiteSpace(id)||id.Length>120)return "";
        string text=label?.Trim()??"";
        if(text==""||text.Equals(id,StringComparison.OrdinalIgnoreCase)||text.Contains('_')||text.StartsWith('@'))
        {
            // Never speak an internal identifier. Only exact catalog matches qualify.
            int split=id.IndexOf('_');
            return split>0?Models.GetValueOrDefault(Catalog.Norm(id[(split+1)..]),""):"";
        }
        if(text.Length>160||text.Any(char.IsControl))return "";
        text=string.Join(" ",text.Split(' ',StringSplitOptions.RemoveEmptyEntries));
        var prefix=Makers.Append(maker?.Trim()??"").Where(s=>s.Length>0&&
            text.StartsWith(s+" ",StringComparison.OrdinalIgnoreCase)).MaxBy(s=>s.Length);
        if(prefix!=null)text=text[(prefix.Length+1)..].Trim();
        if(text.Length is 0 or >64||!text.Any(char.IsLetterOrDigit)||
            !text.All(c=>char.IsLetterOrDigit(c)||c is ' ' or '-' or '.' or '\'' or '’'))return "";
        if(Makers.Contains(text,StringComparer.OrdinalIgnoreCase)||text.Equals(maker,StringComparison.OrdinalIgnoreCase)||
            text.ToLowerInvariant() is "none" or "unknown" or "unbekannt" or "null")return "";
        return Models.GetValueOrDefault(Catalog.Norm(text),text);
    }
}

public sealed record BoardingNames(string Model,string Callsign)
{
    internal static bool KnownCallsign(string name)=>name==""||name.Equals("Entrophie",StringComparison.OrdinalIgnoreCase);
    public string? Phones(bool de)
    {
        if(!KnownCallsign(Callsign))return null;
        string aboard=de?"vɪlkˈɔmən an bˈɔʁt":"wˈɛlkəm ɐbˈɔːɹd";
        if(Model!="")
        {
            if(!ModelPhones.English.TryGetValue(Model,out var model))return null;
            if(de)model=Model switch{"Asgard"=>"ˈasɡaʁt","M80"=>"ˈɛm ˈaxtsɪç",_=>model};
            bool vowel="aeiouæɛɐɪɑɔʌ".Contains(model.TrimStart('ˈ','ˌ')[0]);
            string article=de?" dɛɐ ":vowel?" ðiː ":" ðə ";
            aboard+=article+model;
        }
        aboard+=de?", kəmˈændɜ":", kəmˈændɚ";
        if(Callsign!="")aboard+=de?" ɛntroːfˈiː":" ɛntɹoʊfˈiː";
        return aboard+".";
    }
}

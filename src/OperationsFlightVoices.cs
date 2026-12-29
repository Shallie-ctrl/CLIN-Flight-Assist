using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;

namespace Clin.FlightAssist;

// Store switches separately from existing voice and companion files, so an older
// installation can still read its own settings. The files are never executable.
public sealed record FlightVoices(bool Aegis=false,bool MaleAtc=false)
{
    public const string AtcKey="ops.ATC";
    public static readonly Announcement Atc=new(AtcKey,"Your hangar request has been approved.","Ihre Anfrage für den Hangar wurde genehmigt.",1);
    public static readonly IReadOnlyDictionary<string,string> AegisNames=new Dictionary<string,string>
    {
        ["geardown"]="GearDown", ["gearup"]="GearUp", ["touchdown"]="LandingComplete",
        ["engineOn"]="EnginesOnline", ["engineOff"]="EnginesOffline",
        ["weaponOn"]="WeaponsOnline", ["weaponOff"]="WeaponsOffline",
        // The labels in the original recording set contain this typo.
        ["shieldOn"]="SheildOnline", ["shieldOff"]="SheildOffline"
    };
    public static string? MatchName(string path)
    {
        if(!Companion.LocalClip(path))return null;
        string stem=Path.GetFileNameWithoutExtension(path);
        foreach(var pair in AegisNames)
            if(pair.Value.Equals(stem,StringComparison.OrdinalIgnoreCase)||
               pair.Value.Replace("Sheild","Shield").Equals(stem,StringComparison.OrdinalIgnoreCase))
                return pair.Key;
        return null;
    }
    public static Dictionary<string,string> Discover(string folder)
    {
        var result=new Dictionary<string,string>();
        if(!Directory.Exists(folder))return result;
        foreach(var file in Directory.EnumerateFiles(folder).OrderBy(f=>f,StringComparer.OrdinalIgnoreCase))
        {
            if(MatchName(file) is not string key)continue;
            if(!result.TryAdd(key,file))throw new InvalidDataException("Doppelte Aufnahme · "+key);
        }
        return result;
    }
    public static bool Static(Announcement a)=>a.User==null&&a.Seconds==null&&a.Balance==null&&
        a.Movement==null&&a.Priority<3&&VoicePolicy.Rank(a)<4&&Companion.Calls.Any(c=>c.Key==a.Key);
    public bool CanPlay(Announcement a,string phrase,bool de,Personal personal,VoiceStudio studio)
    {
        if(!Static(a)||!(a.Key==AtcKey?MaleAtc:Aegis&&AegisNames.ContainsKey(a.Key)))return false;
        var original=Companion.Calls.First(c=>c.Key==a.Key);
        var edit=studio.Get(a.Key,de);
        return phrase==(de?original.German:original.English)&&edit.Text==""&&edit.Ipa==""&&
            !personal.Texts.ContainsKey(VoiceStudio.Id(a.Key,de))&&(de||!personal.Ipa.ContainsKey(a.Key));
    }
    public static FlightVoices Parse(string text)=>JsonSerializer.Deserialize<FlightVoices>(text)??throw new InvalidDataException();
}

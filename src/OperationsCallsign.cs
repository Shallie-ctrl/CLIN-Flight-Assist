using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
namespace Clin.FlightAssist;

// Keep the selected Piper voice even when no external text front end is installed.
// For unknown handles, pronounce letters and digits instead of deleting the name.
internal static class CallsignVoice
{
    static readonly Dictionary<string,(string German,string English)> Names=new(StringComparer.OrdinalIgnoreCase)
    {
        ["Entrophie"]=("ɛntroːfˈiː","ɛntɹoʊfˈiː"),
        ["Entropie"]=("ɛntroːpˈiː","ˈɛntɹəpi"),
        ["Entophie"]=("ɛntoːfˈiː","ɛntoʊfˈiː"),
        ["Piepey"]=("pˈiːpaɪ","pˈiːpaɪ"),["Shadow"]=("ʃˈædoʊ","ʃˈædoʊ"),
        ["Raven"]=("ɹˈeɪvən","ɹˈeɪvən"),
        ["Benni"]=("bˈɛni","bˈɛni"),["Benny"]=("bˈɛni","bˈɛni"),
        ["Ben"]=("bˈɛn","bˈɛn"),["Alex"]=("ˈalɛks","ˈælɪks"),
        ["Pilot"]=("pilˈoːt","pˈaɪlət")
    };
    const string Alphabet="ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789ÄÖÜẞ";
    static readonly string[] De="aː beː tseː deː eː ɛf ɡeː haː iː jɔt kaː ɛl ɛm ɛn oː peː kuː ɛʁ ɛs teː uː faʊ veː ɪks ʏpsilɔn tsɛt nʊl aɪns tsvaɪ dʁaɪ fiːɐ fʏnf zɛks ziːbən axt nɔʏn ɛː øː yː ɛstsɛt".Split(' ');
    static readonly string[] En="eɪ biː siː diː iː ɛf dʒiː eɪtʃ aɪ dʒeɪ keɪ ɛl ɛm ɛn oʊ piː kjuː ɑːɹ ɛs tiː juː viː dʌbəljuː ɛks waɪ ziː zɪɹoʊ wʌn tuː θɹiː foːɹ faɪv sɪks sɛvən eɪt naɪn eɪ oʊ juː ɛsɛs".Split(' ');
    internal static bool Known(string name)=>name.Length==0||Names.ContainsKey(name);
    internal static string? Phones(string name,bool de,bool spell)
    {
        if(name.Length==0)return "";
        if(Names.TryGetValue(name,out var entry))return de?entry.German:entry.English;
        if(!spell)return null;
        var parts=new List<string>();
        foreach(char c in name)
        {
            if(c is ' ' or '-' or '.' or '_')continue;
            int index=Alphabet.IndexOf(c=='ß'?'ẞ':char.ToUpperInvariant(c));
            if(index<0)
            {
                if(char.GetUnicodeCategory(c)==UnicodeCategory.NonSpacingMark)continue;
                index=Alphabet.IndexOf(char.ToUpperInvariant(c.ToString().Normalize(NormalizationForm.FormD)[0]));
            }
            if(index<0)return null;
            parts.Add((de?De:En)[index]);
        }
        return parts.Count==0?null:string.Join(" ",parts);
    }
}

using System;
using System.Collections.Generic;
namespace Clin.FlightAssist;
public static class Pronunciation
{
    static readonly string[] Small={"zˈiəɹoʊ","wˈʌn","tˈuː","θɹˈiː","fˈoːɹ","fˈaɪv","sˈɪks","sˈɛvən","ˈeɪt","nˈaɪn","tˈɛn","ɪlˈɛvən","twˈɛlv","θɜːɾˈiːn","foːɹtˈiːn","fɪftˈiːn","sɪkstˈiːn","sɛvəntˈiːn","eɪtˈiːn","naɪntˈiːn"};
    static readonly string[] Tens={"","","twˈɛnti","θˈɜːɾi","fˈoːɹɾi","fˈɪfti","sˈɪksti","sˈɛvənti","ˈeɪɾi","nˈaɪnti"};
    internal static string Number(int n)
    {
        if(n<20)return Small[n];
        int unit=n>=1000?1000:n>=100?100:10;
        string head=unit==10?Tens[n/10]:Number(n/unit)+(unit==100?" hˈʌndɹəd":" θˈaʊzənd");
        return n%unit==0?head:head+" "+Number(n%unit);
    }
    public static string For(string text)
    {
        if(text.Length==1 && text[0] is >='1' and <='5')return Number(text[0]-'0')+".";
        if(text.EndsWith(" meters",StringComparison.Ordinal) && int.TryParse(text[..^7],out int n) && n>=1 && n<=10000)
            return Number(n)+" mˈiːɾɚz.";
        var cue=Array.Find(Cue.All,c=>c.En==text);
        if(cue!=null)return cue.Ipa;
        return text switch
        {
            "Flight System On."=>Audition.Set[0].EnglishPhones,
            "Flight System Online."=>"flˈaɪt sˈɪstəm ɑːnlˈaɪn.",
            "Flight assist ready. One hundred meters."=>"flˈaɪt ɐsˈɪst ɹˈɛdi, wˈʌn hˈʌndɹəd mˈiːɾɚz.",
            "Warning. Pull up."=>"wˈɔːɹnɪŋ, pˈʊl ˈʌp!",
            "Missile warning"=>"mˈɪsəl wˈɔːɹnɪŋ!",
            "Pull up"=>"pˈʊl ˈʌp!",
            "Sink rate"=>"sˈɪŋk ɹˈeɪt!",
            "Check landing gear"=>"tʃˈɛk lˈændɪŋ ɡˈɪɹ.",
            "Warning!"=>"wˈɔːɹnɪŋ!",
            "1 meter"=>"wˈʌn mˈiːɾɚ.",
            "Boost fifty percent"=>"bˈuːst fˈɪfti pɚsˈɛnt.",
            "Boost low"=>"bˈuːst lˈoʊ.",
            "Boost critical"=>"bˈuːst kɹˈɪɾɪkəl!",
            "Boost depleted"=>"bˈuːst dɪplˈiːɾɪd.",
            "Boost restored"=>"bˈuːst ɹɪstˈɔːɹd.",
            "Proximity warning"=>"pɹɑːksˈɪmɪɾi wˈɔːɹnɪŋ!",
            "Touchdown"=>"tˈʌtʃdˌaʊn.",
            "Landing gear deployed"=>"lˈændɪŋ ɡˈɪɹ dɪplˈɔɪd.",
            "Landing gear retracted"=>"lˈændɪŋ ɡˈɪɹ ɹɪtɹˈæktɪd.",
            _=>throw new ArgumentException("Unbekannter Ansagetext")
        };
    }
    public static long[] Tokens(string text,Dictionary<string,long[]> map)
    {
        var ids=new List<long>();
        ids.AddRange(map["^"]);ids.AddRange(map["_"]);
        foreach(char ch in text.StartsWith("ipa:",StringComparison.Ordinal)?text[4..]:For(text)){ids.AddRange(map[ch.ToString()]);ids.AddRange(map["_"]);}
        ids.AddRange(map["$"]);return ids.ToArray();
    }
}

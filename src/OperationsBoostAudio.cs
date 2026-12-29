using System;
using System.Linq;
using System.Collections.Generic;

namespace Clin.FlightAssist;

public static class BoostAudio
{
    static readonly Dictionary<string,string> phrases=Build();
    static Dictionary<string,string> Build()
    {
        var result=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        var en="zero one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen sixteen seventeen eighteen nineteen".Split();
        var de="null eins zwei drei vier fünf sechs sieben acht neun zehn elf zwölf dreizehn vierzehn fünfzehn sechzehn siebzehn achtzehn neunzehn".Split();
        var tens="zero ten twenty thirty forty fifty sixty seventy eighty ninety".Split();
        var zehn="null zehn zwanzig dreißig vierzig fünfzig sechzig siebzig achtzig neunzig".Split();
        for(int n=0;n<=100;n++)
        {
            int u=n%10;
            var english=n==100?"one hundred":n<20?en[n]:tens[n/10]+(u==0?"":" "+en[u]);
            var german=n==100?"hundert":n<20?de[n]:(u==0?"":(u==1?"ein":de[u])+"und")+zehn[n/10];
            foreach(bool g in new[]{false,true})
            {
                string word=g?german:english;
                string end=g?" Prozent":" percent";
                var sound="ipa:bˈuːst "+(g?GermanSpeech.Number(n)+" pʁotsˈɛnt.":Pronunciation.Number(n)+" pɚsˈɛnt.");
                foreach(var suffix in new[]{word+end,n+end,n+" %",n+"%"})
                    result[(g?"de":"en")+"Boost "+suffix]=sound;
            }
        }
        return result;
    }
    public static string Sound(string phrase,bool de)
    {
        if(BoostStep.Defaults().Any(x=>(de?x.De:x.En)==phrase))return phrase;
        string clean=string.Join(" ",phrase.Trim().TrimEnd('.','!').Replace('-',' ').Split(' ',StringSplitOptions.RemoveEmptyEntries));
        return phrases.TryGetValue((de?"de":"en")+clean,out var sound)?sound:"free:"+phrase;
    }

    public static byte[] Beep(bool twice)
    {
        var pcm=new byte[2*(twice?6615:2646)];
        for(int i=0;i<pcm.Length/2;i++)
        {
            int j=i%3969;
            if(j>=2646)continue;
            short v=(short)(9000*Math.Sin(2*Math.PI*(i<3969?880:1175)*j/22050)*Math.Sin(Math.PI*j/2646));
            pcm[i*2]=(byte)v;pcm[i*2+1]=(byte)(v>>8);
        }
        return pcm;
    }
    public static byte[] Prefix(byte[] tone,byte[] speech,int rate)
    {
        int count=checked((int)((long)(tone.Length/2)*rate/22050));
        int offset=2*(count+rate/16);
        byte[] all=new byte[offset+speech.Length];
        for(int i=0;i<count;i++)
        {
            int j=2*(int)((long)i*22050/rate);
            all[2*i]=tone[j];all[2*i+1]=tone[j+1];
        }
        speech.CopyTo(all,offset);
        return all;
    }
}

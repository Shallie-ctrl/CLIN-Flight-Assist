using System;
using System.Collections.Generic;
using System.Globalization;
namespace Clin.FlightAssist;

public static class BalanceSpeech
{
    static readonly string[] en="zero one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen sixteen seventeen eighteen nineteen".Split();
    static readonly string[] de="null eins zwei drei vier fünf sechs sieben acht neun zehn elf zwölf dreizehn vierzehn fünfzehn sechzehn siebzehn achtzehn neunzehn".Split();
    static readonly string[] tens="x x twenty thirty forty fifty sixty seventy eighty ninety".Split();
    static readonly string[] zehn="x x zwanzig dreißig vierzig fünfzig sechzig siebzig achtzig neunzig".Split();
    static readonly string[] scales={"","thousand","million","billion","trillion","quadrillion","quintillion"};
    static readonly string[] gross={"","tausend","Million","Milliarde","Billion","Billiarde","Trillion"};
    static readonly string[] phones={"","θˈaʊzənd","mˈɪljən","bˈɪljən","tɹˈɪljən","kwɑːdɹˈɪljən","kwɪntˈɪljən"};
    static readonly string[] laut={"","taʊzənt","mɪliˈoːn","mɪliˈaʁdə","bɪliˈoːn","bɪliˈaʁdə","tʁɪliˈoːn"};
    static string Block(int n,bool german,bool ipa)
    {
        if(n>=100)
        {
            var head=german?(n<200?(ipa?"aɪn":"ein"):Block(n/100,true,ipa))+(ipa?"hʊndɐt":"hundert"):
                Block(n/100,false,ipa)+(ipa?" hˈʌndɹəd":" hundred");
            return n%100==0?head:head+(german?"":ipa?" ænd ":" and ")+Block(n%100,german,ipa);
        }
        if(ipa)return german?GermanSpeech.Number(n):Pronunciation.Number(n);
        if(n<20)return (german?de:en)[n];
        int u=n%10;
        return german?(u==0?"":(u==1?"ein":de[u])+"und")+zehn[n/10]:
            tens[n/10]+(u==0?"":"-"+en[u]);
    }
    public static string Number(long value,bool german,bool ipa=false)=>Integer(value,german,ipa);
    static string Integer(decimal value,bool german,bool ipa)
    {
        if(value==0)return Block(0,german,ipa);
        var parts=new List<string>();
        decimal left=value;
        for(int i=0;left!=0;i++,left=decimal.Truncate(left/1000))
        {
            int n=(int)Math.Abs(left%1000);
            if(n==0)continue;
            string group=Block(n,german,ipa);
            if(i>0)
            {
                if(german&&n==1)group=i==1?(ipa?"aɪn":"ein"):(ipa?"aɪnə":"eine");
                group+=(german&&i==1?"":" ")+(german?(ipa?laut:gross):(ipa?phones:scales))[i];
                if(german&&i>1&&n!=1)group+=i%2==1?"n":ipa?"ən":"en";
            }
            if(i==0&&Math.Abs(left)>=1000&&n<100&&!german)group=(ipa?"ænd ":"and ")+group;
            parts.Insert(0,group);
        }
        return (value<0?(ipa?(german?"mˈiːnʊs ":"mˈaɪnəs "):"minus "):"")+string.Join(" ",parts);
    }
    public static Announcement Call(long value,string? template=null)
    {
        var standard=template==null||template=="Kontostand {0}";
        string Format(bool german)=>standard?(german?"Kontostand ":"Balance ")+Number(value,german)+(value is 1 or -1?" credit":" credits"):
            template!.Replace("{0}",Number(value,german));
        return new("ops.Kontostand",Format(false),Format(true),1){Balance=value};
    }
    public static Announcement? BookingCall(BalanceChange change,OpsConfig config)
    {
        decimal delta=change.Delta;
        if(!config.Enabled||!config.Finanzen||!config.SaldoAnsagen||delta==0||Math.Abs(delta)<config.Mindestbetrag||
           !(delta>0?config.EinnahmenAnsagen:config.AusgabenAnsagen))return null;
        if(config.Buchungsansage==Buchungsmodus.Kontostand)return Call(change.After,config.Texte.GetValueOrDefault("Kontostand"));
        bool both=config.Buchungsansage==Buchungsmodus.Beides;
        string Line(bool german,bool ipa)=>MovementText(delta,change.After,both,german,ipa);
        return new Announcement("ops.Buchung",Line(false,false),Line(true,false),1)
            {Balance=change.After,Movement=delta,IncludeTotal=both};
    }
    static string MovementText(decimal delta,long balance,bool both,bool german,bool ipa)
    {
        var amount=Math.Abs(delta);
        var unit=ipa?" kɹˈɛdɪt":german?" Credit":" credit";
        string Units(decimal n)=>unit+(Math.Abs(n)==1?"":"s");
        var num=(german&&amount==1?(ipa?"aɪn":"ein"):Integer(amount,german,ipa))+Units(amount);
        var line=german?num+(delta>0?(ipa?" ɛɐhˈaltən.":" erhalten."):(ipa?" ˈapɡətsoːɡən.":" abgezogen.")):
            delta>0?(ipa?"ɹɪsˈiːvd ":"Received ")+num+".":num+(ipa?" dɪdˈʌktɪd.":" deducted.");
        if(!german&&!ipa)line=char.ToUpperInvariant(line[0])+line[1..];
        if(both)line+=(german?(ipa?" kˈɔntoːʃtant ":" Kontostand "):(ipa?" bˈæləns ":" Balance "))+Number(balance,german,ipa)+Units(balance)+".";
        return line;
    }
    public static string? Sound(Announcement call,string phrase,bool german)
    {
        if(call.Balance is not long value)return null;
        if(call.Movement is decimal delta)
            return phrase==(german?call.German:call.English)?"ipa:"+MovementText(delta,value,call.IncludeTotal,german,true):null;
        var normal=Call(value);
        if(phrase!=(german?normal.German:normal.English))return null;
        return "ipa:"+(german?"kˈɔntoːʃtant ":"bˈæləns ")+Number(value,german,true)+" kɹˈɛdɪt"+(value is 1 or -1?".":"s.");
    }
}

public static class HfcDefaults
{
    public static string Sound(string model,string phrase,string original)
    {
        if(model!="en_US-hfc_female-medium"||phrase!=original)return original;
        return phrase switch
        {
            "V T O L enabled"=>"ipa:ˈviːtɑːl ɛnˈeɪɪbəld.",
            "V T O L disabled"=>"ipa:ˈviːtɑːl dɪsˈeɪɪbəld.",
            "Check V T O L"=>"ipa:tʃˈɛk ˈviːtɑːl.",
            _=>original
        };
    }
}

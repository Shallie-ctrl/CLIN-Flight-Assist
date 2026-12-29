using System;
using System.IO;
using System.Diagnostics;
using System.Text;
using System.Linq;
namespace Clin.FlightAssist;
public static class GermanSpeech
{
    static readonly string[] Small={"nʊl","aɪns","tsvaɪ","dʁaɪ","fiːɐ","fʏnf","zɛks","ziːbən","axt","nɔʏn","tseːn","ɛlf","tsvœlf","dʁaɪtseːn","fiːɐtseːn","fʏnftseːn","zɛçtseːn","ziːptseːn","axtseːn","nɔʏntseːn"};
    static readonly string[] Decades={"","","tsvantsɪç","dʁaɪsɪç","fɪʁtsɪç","fʏnftsɪç","zɛçtsɪç","ziːptsɪç","axtsɪç","nɔʏntsɪç"};
    internal static string Number(int n)
    {
        if(n<20)return Small[n];
        if(n<100)return (n%10==0?"":(n%10==1?"aɪn":Small[n%10])+"ʊnt")+Decades[n/10];
        int scale=n>=1000?1000:100;
        return (n/scale==1?"aɪn":Number(n/scale))+(scale==100?"hʊndɐt":"taʊzənt")+(n%scale==0?"":Number(n%scale));
    }
    public static string? For(string text)
    {
        if(text.Length==1 && text[0] is >='1' and <='5')return "ˈ"+Number(text[0]-'0')+".";
        if(text.EndsWith(" Meter",StringComparison.Ordinal)&&int.TryParse(text[..^6],out int n)&&n is >=1 and <=10000)
            return n==1?"ˈaɪn mˈeːtɐ.":"ˈ"+Number(n)+" mˈeːtɐ.";
        return text switch
        {
            "Flugassistent bereit. Hundert Meter."=>"fluːkʔasɪstˈɛnt bəʁˈaɪt. hˈʊndɐt mˈeːtɐ.",
            "Warnung. Hochziehen."=>"vˈaʁnʊŋ. hˈoːxtsiːən!",
            "Aufgesetzt"=>"ˈaʊfɡəzɛtst.",
            "Fahrwerk ausgefahren"=>"fˈaːɐvɛʁk ˈaʊsɡəfaːʁən.",
            "Fahrwerk eingefahren"=>"fˈaːɐvɛʁk ˈaɪnɡəfaːʁən.",
            "Fahrwerk prüfen"=>"fˈaːɐvɛʁk pʁˈyːfən.",
            "Sinkrate zu hoch"=>"zˈɪŋkʁaːtə tsuː hˈoːx!",
            "Hochziehen"=>"hˈoːxtsiːən!",
            "Annäherungswarnung"=>"ˈannɛːəʁʊŋsvaʁnʊŋ!",
            "Raketenwarnung"=>"ʁakˈeːtənvaʁnʊŋ!",
            "Fahrwerk ausfahren"=>"fˈaːɐvɛʁk ˈaʊsfaːʁən.",
            "Warnung, Fahrwerk prüfen"=>"vˈaʁnʊŋ, fˈaːɐvɛʁk pʁˈyːfən!",
            "Fahrwerk kritisch"=>"fˈaːɐvɛʁk kʁˈiːtɪʃ!",
            "Fahrwerk einfahren"=>"fˈaːɐvɛʁk ˈaɪnfaːʁən.",
            "Anfluggeschwindigkeit reduzieren"=>"ˈanfluːkɡəʃvɪndɪçkaɪt ʁedutsˈiːʁən.",
            "Vertikalflug prüfen"=>"vɛʁtikˈaːlfluːk pʁˈyːfən.",
            "Triebwerke nach Landung prüfen"=>"tʁˈiːpvɛʁkə naːx lˈandʊŋ pʁˈyːfən.",
            "Triebwerke prüfen"=>"tʁˈiːpvɛʁkə pʁˈyːfən.",
            "Fahrwerkstellung prüfen"=>"fˈaːɐvɛʁkʃtɛlʊŋ pʁˈyːfən.",
            "Schilde prüfen"=>"ʃˈɪldə pʁˈyːfən.",
            "Treibstoff prüfen"=>"tʁˈaɪpʃtɔf pʁˈyːfən.",
            "Schiffszustand prüfen"=>"ʃˈɪfstsʊʃtant pʁˈyːfən.",
            "Startprüfung abgeschlossen"=>"ʃtˈaːʁtpʁyːfʊŋ ˈapɡəʃlɔsən.",
            "Startdaten unvollständig"=>"ʃtˈaːʁtdaːtən ˈʊnfɔlʃtɛndɪç.",
            "Kritische Annäherung"=>"kʁˈiːtɪʃə ˈannɛːəʁʊŋ!",
            "Quantum-Antrieb startet"=>"kvˈantʊm antʁiːp ʃtˈaːʁtət.",
            "Quantum-Antrieb bereit"=>"kvˈantʊm antʁiːp bəʁˈaɪt.",
            "Quantumsprung gestartet"=>"kvˈantʊmʃpʁʊŋ ɡəʃtˈaːʁtət.",
            "Quantumflug beendet"=>"kvˈantʊmfluːk bəˈɛndət.",
            "Bergungsmodus"=>"bˈɛʁɡʊŋsmoːdʊs.",
            "Bergbaumodus"=>"bˈɛʁkbaʊmoːdʊs.",
            "Betankungsmodus"=>"bətˈaŋkʊŋsmoːdʊs.",
            "Scanmodus"=>"skˈɛnmoːdʊs.",
            "Flugmodus"=>"flˈuːkmoːdʊs.",
            "Waffenmodus"=>"vˈafənmoːdʊs.",
            "Navigationsmodus"=>"naviɡatsjˈoːnsmoːdʊs.",
            "SCM-Modus"=>"ɛs tseː ɛm mˈoːdʊs.",
            "Schilde eingeschaltet"=>"ʃˈɪldə ˈaɪnɡəʃaltət.",
            "Schilde ausgeschaltet"=>"ʃˈɪldə ˈaʊsɡəʃaltət.",
            "Schilde bei fünfzig Prozent"=>"ʃˈɪldə baɪ fˈʏnftsɪç pʁotsˈɛnt.",
            "Schilde kritisch"=>"ʃˈɪldə kʁˈiːtɪʃ!",
            "Schilde ausgefallen"=>"ʃˈɪldə ˈaʊsɡəfalən!",
            "Schilde wiederhergestellt"=>"ʃˈɪldə vˈiːdɐheːɐɡəʃtɛlt.",
            "Triebwerke eingeschaltet"=>"tʁˈiːpvɛʁkə ˈaɪnɡəʃaltət.",
            "Triebwerke ausgeschaltet"=>"tʁˈiːpvɛʁkə ˈaʊsɡəʃaltət.",
            "Waffen eingeschaltet"=>"vˈafən ˈaɪnɡəʃaltət.",
            "Waffen ausgeschaltet"=>"vˈafən ˈaʊsɡəʃaltət.",
            "Vertikalflug aktiviert"=>"vɛʁtikˈaːlfluːk aktivˈiːɐt.",
            "Vertikalflug deaktiviert"=>"vɛʁtikˈaːlfluːk deaktivˈiːɐt.",
            "Gekoppelter Flug"=>"ɡəkˈɔpəltɐ flˈuːk.",
            "Entkoppelter Flug"=>"ɛntkˈɔpəltɐ flˈuːk.",
            "Warnung!"=>"vˈaʁnʊŋ!",
            "Gefahr!"=>"ɡəfˈaːɐ!",
            "Kalibrierung läuft"=>"kalibʁˈiːʁʊŋ lˈɔʏft.",
            "Kalibrierung abgeschlossen"=>"kalibʁˈiːʁʊŋ ˈapɡəʃlɔsən.",
            "Kalibrierung verloren"=>"kalibʁˈiːʁʊŋ fɛɐlˈoːʁən.",
            "Boost fünfzig Prozent"=>"bˈuːst fˈʏnftsɪç pʁotsˈɛnt.",
            "Boost niedrig"=>"bˈuːst nˈiːdʁɪç.",
            "Boost erschöpft"=>"bˈuːst ɛɐʃˈœpft.",
            "Boost wiederhergestellt"=>"bˈuːst vˈiːdɐheːɐɡəʃtɛlt.",
            "Boost kritisch"=>"bˈuːst kʁˈiːtɪʃ!",
            "Schiff beschädigt"=>"ʃˈɪf bəʃˈɛːdɪçt!",
            "Schiffszustand fünfzig Prozent"=>"ʃˈɪfstsʊʃtant fˈʏnftsɪç pʁotsˈɛnt.",
            "Schiffszustand kritisch"=>"ʃˈɪfstsʊʃtant kʁˈiːtɪʃ!",
            "Wasserstoff knapp"=>"vˈasɐʃtɔf knˈap.",
            "Wasserstoff kritisch"=>"vˈasɐʃtɔf kʁˈiːtɪʃ!",
            "Quantumtreibstoff knapp"=>"kvˈantʊmtʁaɪpʃtɔf knˈap.",
            "Quantumtreibstoff kritisch"=>"kvˈantʊmtʁaɪpʃtɔf kʁˈiːtɪʃ!",
            "Vitalwerte kritisch"=>"vitˈaːlvɛʁtə kʁˈiːtɪʃ!",
            "Sauerstoff niedrig"=>"zˈaʊɐʃtɔf nˈiːdʁɪç.",
            "Sauerstoff kritisch"=>"zˈaʊɐʃtɔf kʁˈiːtɪʃ!",
            "Flüssigkeit niedrig"=>"flˈʏsɪçkaɪt nˈiːdʁɪç.",
            "Nahrung niedrig"=>"nˈaːʁʊŋ nˈiːdʁɪç.",
            "Atmosphäre nicht atembar"=>"atmosfˈɛːʁə nɪçt ˈaːtəmbɑːɐ!",
            _=>null
        };
    }
    public static string? Tool=>new[]{Environment.SpecialFolder.ProgramFiles,Environment.SpecialFolder.ProgramFilesX86}
        .Select(x=>Path.Combine(Environment.GetFolderPath(x),"eSpeak NG","espeak-ng.exe")).FirstOrDefault(File.Exists);
    public static string ConvertText(string text,bool german)
    {
        var info=new ProcessStartInfo(Tool??throw new IOException("eSpeak NG fehlt")){UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=true,StandardInputEncoding=new UTF8Encoding(false),StandardOutputEncoding=Encoding.UTF8};
        foreach(var arg in new[]{"-q","--ipa","-b","1","-v",german?"de":"en-us","--stdin"})info.ArgumentList.Add(arg);
        using var p=Process.Start(info)??throw new IOException("eSpeak NG");
        var result=p.StandardOutput.ReadToEndAsync();
        p.StandardInput.WriteLine(text);p.StandardInput.Close();
        if(!p.WaitForExit(3500)){p.Kill();throw new TimeoutException();}
        string ipa=string.Join(" ",result.GetAwaiter().GetResult().Split((char[]?)null,StringSplitOptions.RemoveEmptyEntries));
        if(p.ExitCode!=0||ipa.Length is 0 or >600)throw new IOException("IPA");
        return ipa+".";
    }
}

namespace Clin.FlightAssist;

// The cache key used for live warnings must exactly match the warm-up key.
public static class SpeechRoute
{
    public static string Resolve(Announcement a,string phrase,bool german,VoiceStudio studio,Personal custom,string model)
    {
        var edit=studio.Get(a.Key,german);
        string sound=phrase==(german?a.German:a.English)&&a.Key!="manual"?phrase:"free:"+phrase;
        if(BoostStep.IsBoost(a.Key))sound=BoostStep.Sound(phrase,german);
        if(!german&&a.Key!="online"&&a.Key!="manual"&&custom.Ipa.TryGetValue(a.Key,out var ipa))sound="ipa:"+ipa;
        if(a.Key.StartsWith("ops."))sound="free:"+phrase;
        if(edit.Text.Length>0||phrase!=custom.Phrase(a,german))sound=BoostStep.IsBoost(a.Key)?BoostStep.Sound(phrase,german):"free:"+phrase;
        if(a.Key==FlightVoices.AtcKey&&phrase==(german?FlightVoices.Atc.German:FlightVoices.Atc.English))
            sound=german?"ipa:ˌiːrə ˈanfrˌɑːɡə fyːɾ deːn hˈaŋɡaːɐ vˌʊɐdə ɡənˈeːmɪçt.":"ipa:jʊɹ hˈæŋɡɚ ɹɪkwˈɛst hæz bɪn ɐpɹˈuːvd.";
        if(Greeting.Is(a.Key))sound=Greeting.Sound(a,phrase,german);
        sound=CrewMessages.Sound(a,phrase,german,sound);
        sound=studio.Sound(a,phrase,german,sound);
        if(!german)sound=HfcDefaults.Sound(model,phrase,sound);
        if(a.User is {} user)
        {
            var ipaText=german?user.IpaDe:user.IpaEn;
            sound=ipaText.Length>0?"ipa:"+ipaText:"free:"+phrase;
        }
        return sound;
    }
}

namespace Clin.FlightAssist;
public sealed record Audition(string En,string De,string EnglishPhones,string GermanPhones)
{
    public bool IsWelcome=>ReferenceEquals(this,Set[6]);
    public static readonly Audition[] Set={
        new("Flight System On.","Flugsystem aktiv.","flˈaɪt sˈɪstəm ˈɑːn.","flˈuːkzʏstˌeːm aktˈiːf."),
        new("Landing gear deployed.","Fahrwerk ausgefahren.","lˈændɪŋ ɡˈɪɹ dɪplˈɔɪd.","fˈaːɐvɛʁk ˈaʊsɡəfˌaːʁən."),
        new("VTOL enabled.","Vertikalflug aktiviert.","ˈviːtɑːl ɛnˈeɪɪbəld.","vɛʁtikˈaːlflˌuːk aktivˈiːɐt."),
        new("Warning. Oxygen critical.","Warnung. Sauerstoff kritisch.","wˈɔːɹnɪŋ. ˈɑːksɪdʒən kɹˈɪɾɪkəl!","vˈaʁnʊŋ. zˈaʊɐʃtɔf kʁˈiːtɪʃ!"),
        new("Estimated travel time: two minutes and seventeen seconds.","Geschätzte Reisezeit: zwei Minuten und siebzehn Sekunden.","ˈɛstɪmˌeɪɾɪd tɹˈævəl tˈaɪm, tˈuː mˈɪnɪts ænd sɛvəntˈiːn sˈɛkəndz.","ɡəʃˈɛtstə ʁˈaɪzətsˌaɪt, tsvˈaɪ minˈuːtən ʊnt zˈiːptsˌeːn zekˈʊndən."),
        new("Touchdown.","Aufgesetzt.","tˈʌtʃdˌaʊn.","ˈaʊfɡəzˌɛtst."),
        new("Welcome aboard, Commander.","Willkommen an Bord, Commander.","wˈɛlkəm ɐbˈɔːɹd, kəmˈændɚ.","vɪlkˈɔmən an bˈɔʁt, kɔmˈandɐ."),
        new("Account balance: one million credits.","Kontostand: eine Million Credits.","ɐkˈaʊnt bˈæləns, wˈʌn mˈɪljən kɹˈɛdɪts.","kˈɔntoːʃtˌant, ˈaɪnə mɪliˈoːn kʁˈɛdɪts.")
    };
}

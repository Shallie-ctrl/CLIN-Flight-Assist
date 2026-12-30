using System;
using System.Linq;
using Sc.Game.Telemetry.V1;

namespace Clin.FlightAssist;

// Only Summary is sent to the initiating display. SDK details stay on the PC.
internal sealed record DeckFeedback(string Summary,string Detail="")
{
    internal static DeckFeedback From(TriggerGameActionResponse reply,string pass)
    {
        if(reply.Status==TriggerGameActionStatus.Ok)return new("Vom Spiel angenommen");
        var summary=reply.Status switch {
            TriggerGameActionStatus.UnknownAction=>"Aktion unbekannt · SDK neu prüfen",
            TriggerGameActionStatus.MapInactive=>"Aktion hier inaktiv · Sitz und Modus prüfen",
            TriggerGameActionStatus.RateLimited=>"Bitte warten · Spiel begrenzt Eingaben",
            TriggerGameActionStatus.Failed=>"Spiel · Failed (5) · Details am PC unter Displays",
            TriggerGameActionStatus.HoldNotAllowed=>"Spiel erlaubt für diese Aktion kein Halten",
            TriggerGameActionStatus.Filtered=>"Spiel blockiert die Aktion · Spielmenü und Zustand prüfen",
            _=>"Unklare Spielantwort · Status "+(int)reply.Status
        };
        var detail=reply.Message;
        if(!string.IsNullOrEmpty(pass))detail=detail.Replace(pass,"[entfernt]",StringComparison.OrdinalIgnoreCase);
        if(new[]{"authorization","bearer ","passphrase","token=","FA41-"}.Any(s=>detail.Contains(s,StringComparison.OrdinalIgnoreCase)))
            detail="[Vertrauliche Meldung ausgeblendet]";
        detail=new string(detail.Select(c=>char.IsControl(c)||char.GetUnicodeCategory(c)==System.Globalization.UnicodeCategory.Format?' ':c).Take(240).ToArray()).Trim();
        if(detail.Length>0&&char.IsHighSurrogate(detail[^1]))detail=detail[..^1];
        return new(summary,$"SDK {reply.Status} ({(int)reply.Status}) · "+(detail.Length==0?"Kein weiterer Text vom Spiel.":detail));
    }
}

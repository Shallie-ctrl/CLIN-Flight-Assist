# 0.5.6 · 19.12.2026

Die Symboländerung lässt SDK-Schema, Datenquellen und Lesezugriffe unverändert.

---

# 0.5.5 · Finanzdaten

actor.state.uec_balance und die vorhandene lokale Spielerkennung dienen der Stabilitätsprüfung. Die Erfassung verarbeitet echte SDK-Pakete, auch ohne aktivierte Inspector-Aufnahme. Neue Kontostände müssen mindestens 0,4 Sekunden stabil sein, null mindestens zwei Sekunden. Ab 1,5 Sekunden Datenlücke wird neu initialisiert. Ort und verfolgte Mission sind optionaler Kontext. Der Zahlungsgrund ist unbekannt, bis er ausdrücklich ergänzt wird. Keine Erkennung von Transferpartnern und keine Spielbefehle.

---

# SDK und Datenquellen

Der Proto-Ordner ist mit dem gelieferten SDK-Paket sc-5.0.4 bytegleich. Die enthaltene ursprüngliche SDK_VERSION.md bleibt erhalten. Der Client verwendet den lokalen TelemetryStream. Keine Spielaktionen, keine TriggerAction-Ketten, keine Tastatursimulation. Die Regelklärung mit CIG für aktive Automatisierung bleibt offen.

| Quelle | Auswertung |
|---|---|
| flight.state, flight.instruments, power, master_mode | Fahrwerk, gelandet, VTOL soweit vorhanden, Tempo, Vertikalgeschwindigkeit, gültige Radarhöhe, Motor und Modus |
| annunciators.prox | Stärke der Meldung. Keine bestätigte Kollision. IFCS-Assistenten sind keine Freigaben |
| doors.open_state und lock_state | Gesamtsignal. In der Aufnahme durchgehend geöffnet und entriegelt. Keine sichere Einzelrampe |
| quantum_travel | Ziel sofern benannt, eta_seconds und remaining_distance_m nur während der Reise. Bei vorzeitigem Ende keine bestätigte Ankunft |
| actor.state.tracked_contract | Aktuell verfolgter Auftrag, Auftraggeber, sichtbares Ziel, Zähler und optional Frist. Verschwinden belegt keinen Abschluss |
| actor.state.uec_balance | Stabilitätsprüfung für Saldoänderungen. Grund und Missionsbezug bleiben unbestätigt |
| Game.log | Eine neue HUD-Benachrichtigung zur Hangargenehmigung. Weitere Funkkommunikation, Anzeige und Entfernen der Meldung sind keine neue Freigabe |

Blockiert bleiben automatische Erfassung von Ruf und Blaupausen, Quest- oder normalen Markerdistanzen, eindeutigen Transaktionsgründen, Rampen, Hangarnummern, Torstellungen, Start- und Dockingfreigaben. Dafür fehlen eindeutige Datenbeispiele. Ein Dienstname im Log reicht nicht.

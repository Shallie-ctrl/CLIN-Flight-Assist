# CLIN Flight Assist 0.5.15 · 21.12.2026

Unveränderte Telemetrie. Der Boost-Monitor nutzt vehicle.state.flight.instruments.boost.reserves im Bereich 0 bis 1. Audio und HUD werden lokal erzeugt. Keine zusätzlichen SDK-Aktionen oder Lagewerte.

---

# CLIN Flight Assist 0.5.14 · 21.12.2026

Unveränderte SDK-Basis 5.0.4. Die Skala verwendet die bereits korrigierte Radarhöhe. Vertikalrate, VTOL, Pilot, Flug- und Landestatus bleiben Grundlage. Die bewegte DEMO in der Vorschau liefert keine Telemetrie an das Programm. Keine verifizierten Lagewinkel.

---

# CLIN Flight Assist 0.5.13 · 21.12.2026

SDK 5.0.4, types.proto. VehicleFlightInstruments.radar_altitude in m und vertical_speed_indicator in m/s. VehicleFlightState.vtol = Deployed (3). ForceFeedbackFrame.angular enthält Achsenrückmeldungen, keine Lagewinkel. heading ist der Kompasskurs. Kein verifizierter Pitch/Roll oder separater Bodenabstand an Bug und Heck. Keine SDK-Aktionen.

---

# CLIN Flight Assist 0.5.12 · 21.12.2026

Keine neuen SDK-Zugriffe oder Aktionen. Die Anzeigeoption nutzt die vorhandene Erkennung des Vordergrundprozesses. Keine Änderungen an Star Citizen oder den SDK-Sperren.

---

# CLIN Flight Assist 0.5.11 · 20.12.2026

Keine Änderung an SDK, Telemetrie oder Spielsteuerung. Automatische SDK-Aktionsketten bleiben gesperrt.

---

# CLIN Flight Assist 0.5.10 · Desktop T1 · 20.12.2026

SDK 5.0.4 enthält actor.vitals.hunger und actor.vitals.thirst. Höhere Werte bedeuten größere Reserven. Prozent = 100 × current / max. Nur endliche Werte mit max > 0 und 0 ≤ current ≤ max sind zulässig. Gesundheit und Blutsauerstoff folgen derselben Berechnung. Die Feldauswahl nutzt das Protobuf-Schema und ergänzt beobachtete indizierte Felder. Der Inspector lässt Spielername und bestimmte IDs aus. Der Kontostand stammt aus der stabilisierten Buchhaltung. Zeit, Flugphase und Buchungsdifferenzen sind lokal ermittelte Werte. Keine neuen Spielaktionen.

---

# CLIN Flight Assist 0.5.9 · Desktop T1 · 20.12.2026

Lokaler Entwicklungsstand auf Grundlage des vorliegenden Quellpakets 0.5.8 Desktop T1. Frühere Abschnitte dokumentieren die Historie. Kein Tag und keine Veröffentlichung von 0.5.9. Der Git-Arbeitsbaum von main einschließlich DEPLOY.cmd und GitHub Actions lag hier nicht vor.


## Schnittstellen

Keine neue Spielschnittstelle, kein SDK-Schreibzugriff. Bestehende Aufnahme sperrt die Installation. Das offizielle Repository Shallie-ctrl/CLIN-Flight-Assist bleibt fest vorgegeben. Erwartet werden ein stabiles Release vX.Y.Z und die Dateien CLIN-Flight-Assist-X.Y.Z-Setup.exe sowie CLIN-Flight-Assist-X.Y.Z-Setup.exe.sha256 mit reinem Hexwert. Eine unvollständige Veröffentlichung lässt den Knopf gesperrt.

---

# CLIN Flight Assist 0.5.8 · Desktop T1 · 20.12.2026

Lokaler Teststand auf Grundlage von 0.5.7 Desktop T2.3. Dieser Eintrag hat Vorrang vor den historischen Abschnitten. Keine Veröffentlichung oder Windows-Abnahme. Alle übrigen angenommenen Aufgaben bleiben gültig.

## Schnittstellen und Blockaden

Die bestehende SDK-Beobachtung vergleicht bestätigte Kontostände. Der erste Wert dient als Basis. Differenzen sind Nettobewegungen, bei mehreren Buchungen zwischen zwei Messungen fehlen die Einzelbeträge. Ursache und Material werden nicht geraten. Keine Änderung der Buchführung oder der Protobuf-Definitionen. Automatische SDK-Aktionsketten bleiben gesperrt.

**Blockiert** bleibt die automatische Raffinerieerkennung. In Game(2).log mit 26.416 Zeilen liefern die untersuchten Treffer unter anderem Objekte, NPCs und zwei Shopantworten in Levski. Kein belastbarer Datensatz mit Auftragsstart, Material, Menge, Kosten und Dauer. Kein verifiziertes Auftragsfeld im vorliegenden SDK. Ein Ladenkauf startet nie einen Timer. Unter Widgets → Raffinerie einen Titel und die verbleibenden Minuten eingeben. 42 Stunden entsprechen 2520 Minuten. Mehrere manuelle Timer bleiben möglich.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.3 · 20.12.2026

Unveröffentlichter Teststand auf Desktop T2.2. Diese Angaben haben Vorrang vor früheren Statusmeldungen. Alle übrigen angenommenen Aufgaben bleiben gültig.

## Schnittstellen

Die bestehende FlightRules-Berechnung für Sinkrate und Hochziehen wird auch von W13 verwendet. Radarhöhe mit Schiffsoffset, gemessene Vertikalgeschwindigkeit und bestehende Schiffsgrenzen. PROX bleibt eine separate, ungerichtete Anzeige. Keine abgeleiteten Lagewinkel aus Steuerachsen. Schiffsklasse aus ShipClass, Mission aus TrackedContract.Details und aktueller Aufgabe. Keine zusätzlichen Schreibzugriffe oder automatischen SDK-Aktionen.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.2 · 20.12.2026

Unveröffentlichte Testkopie auf T2.1. Dieser Abschnitt und die Ergänzung T2.1 haben Vorrang vor früheren Angaben.

## Datenquellen

Vorhandene SDK-Verbindung und FlightSample, Game.Debug für FPS und Ping, Actor.Vitals für Vitalwerte, Actor.State.TrackedContract.Details mit ObjectivesCompleted, ObjectivesTotal und optionalem EndsAtUnixMs. Fahrzeugwarnungen über Vehicle.State.Annunciators, MISL und PROX ab Stufe 3. PROX ist keine eindeutige Bodenrichtung. Geld über BalanceTracker, keine zweite Buchung. Zeitmessung lokal. Keine neuen Schreibzugriffe auf das Spiel.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.1 · 20.12.2026

Keine neue SDK-Funktion. Die laufende CLIN-Instanz empfängt nur die acht festgelegten lokalen Anzeigebefehle. Kein Tastaturversand, keine Spielaktionen, kein Laden von VoiceAttack-Profilen. AURORA ist eine lokale Audioquelle für vorhandene Ereignisse.

---

# CLIN Flight Assist 0.5.7 · Desktop T2 · Fehlerkorrekturen 1 · 20.12.2026

Keine zusätzliche SDK-Schnittstelle. Vorhandene Flugphase und manuelle Übersteuerung werden getrennt angezeigt. Game.log bleibt eine lokale Lesequelle. Keine neue Fluglagenmessung, Spielsteuerung oder automatisierte SDK-Aktionskette.

---

# 0.5.7 Voice · Desktop T1 · 20.12.2026

Das mitgelieferte types.proto definiert ActorVitals.oxygen als Blutsauerstoff mit current/max. BreathableAtmosphere bezieht sich auf die Umgebung. Keine direkte Aussage über einen Hangar oder Helm. Daten aus VehicleFlightInstruments liefern Geschwindigkeit, Radarhöhe, optionale absolute Höhe und Vertikalrate. Master Mode und Sammelstatus der Türen sind enthalten. Rotationsachsen der Eingabe liefern keine bestätigte Fluglage. Quantum nutzt ausschließlich den vorhandenen Travel-Zustand, optionale ETA und Streckenwerte. Bei Einstieg während einer Reise bleiben Gesamtdauer und Gesamtfortschritt unbekannt. Quantum-Tempo zeigt die allgemeine Instrumentengeschwindigkeit während der Reise, eine eigene Quantum-Messgröße ist unbestätigt. Keine neuen SDK-Aktionen.

---

# 0.5.7 · 19.12.2026

Unveränderte SDK-Anbindung. Beim Übergang in Traveling gilt der erste gültige Wert von eta_seconds über 0 und unter 86400 innerhalb von sechs Sekunden als Schätzung. Kein Hochrechnen aus Entfernung. Eine laufende Reise ohne beobachteten Start löst keine Standardzeitansage aus. Zeit und Entfernung bleiben getrennt.

---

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

# CLIN FLIGHT ASSIST
## Verbindliche Master-Projektanweisung und Entwicklungsübergabe
Stand: 19.12.2026

# 1. Projektübernahme

Übernimm die Weiterentwicklung des bestehenden Windows-Programms **CLIN Flight Assist** für Star Citizen.

Es handelt sich ausdrücklich nicht um eine Neuentwicklung.

Das Programm existiert bereits, verfügt über einen funktionierenden Quellcode, eine GitHub-Infrastruktur, automatisierte Tests, einen Installer und einen funktionierenden Veröffentlichungsprozess.

Der zuletzt bestätigte veröffentlichte Versionsstand ist v0.5.3.

Vor Beginn der Entwicklung muss der tatsächlich aktuelle Quellcode geprüft werden.

Alle bisherigen Entscheidungen, Funktionen, Einstellungen und abgenommenen Designs sind zu erhalten.

BESTANDSSCHUTZ HAT OBERSTE PRIORITÄT.

# 2. Projektziel

CLIN Flight Assist soll sich zu einem umfangreichen, modularen Bordcomputer und persönlichen Flugassistenten für Star Citizen entwickeln.

Das Programm soll den Spieler unterstützen, ohne ihm die Kontrolle über das Spiel zu entziehen.

Die akustische Unterstützung während des Spielens ist eine zentrale Funktion.

Das Programm soll insbesondere folgende Bereiche abdecken:

- Flugüberwachung
- Akustischer Copilot
- Flugphasen
- Flugwarnungen
- Flugprozeduren
- Checklisten
- Schiffsprofile
- Schiffsüberwachung
- Navigation
- Quantum Travel
- Missionsverwaltung
- Finanzverwaltung
- Rufverwaltung
- Blaupausenverwaltung
- Game.log-Überwachung
- SDK-Telemetrie
- Ereignisprotokoll
- Individuelle Konfiguration
- Programmaktualisierung

Das Programm muss auch vollständig minimiert und im Windows-Systemtray zuverlässig funktionieren.

Der Benutzer soll während des Spielens möglichst selten das Programmfenster öffnen müssen.

# 3. Verbindliche Entwicklungsgrundsätze

- Bestehenden Quellcode weiterentwickeln.
- Keine unnötige Neuentwicklung.
- Keine bestehenden Funktionen entfernen.
- Keine bestehenden Einstellungen überschreiben.
- Keine bestehenden Benutzerdaten verlieren.
- Keine abgenommenen Designs eigenmächtig ersetzen.
- Keine funktionierenden Module ohne Grund umbauen.
- Keine Funktionen lediglich optisch vortäuschen.
- Keine erfundenen Telemetriedaten.
- Keine erfundenen SDK-Funktionen.
- Keine erfundenen Testergebnisse.
- Keine ungefragten Veröffentlichungen.
- Keine kostenpflichtigen Dienste voraussetzen.
- Keine unnötigen externen Abhängigkeiten.
- Keine künstlichen Entwicklungsverzögerungen.
- Keine unnötigen Rückfragen bei bereits angenommenen Funktionen.

Bereits angenommene Funktionen dürfen selbstständig in sinnvollen zusammenhängenden Entwicklungsblöcken umgesetzt werden.

Technisch blockierte Funktionen dürfen die Weiterentwicklung unabhängiger Funktionen nicht aufhalten.

# 4. Verbindliche Funktionsstatus

Für sämtliche bestehenden und geplanten Funktionen ist eine dauerhaft gepflegte Statusübersicht anzulegen.

| Status | Bedeutung |
|---|---|
| Vorgeschlagen | Eine Funktion wurde vorgeschlagen, aber noch nicht angenommen. |
| Angenommen | Der Benutzer hat der Funktion zugestimmt. |
| In Entwicklung | Die Funktion befindet sich tatsächlich in der Umsetzung. |
| Implementiert | Die Funktion wurde tatsächlich programmiert. |
| Getestet und abgenommen | Die Funktion wurde erfolgreich geprüft. |
| Blockiert | Eine notwendige technische oder rechtliche Voraussetzung fehlt. |
| Nicht unterstützt | Die benötigte Funktion wird von der verfügbaren Schnittstelle nicht unterstützt. |
| Verworfen | Die Funktion wurde bewusst abgelehnt. |

Die Statusdefinitionen sind verbindlich.

Eine angenommene Funktion ist nicht automatisch implementiert.

Eine implementierte Funktion ist nicht automatisch erfolgreich getestet.

Automatisierte Tests, Windows-Builds und praktische Ingame-Tests sind getrennt zu dokumentieren.

Eine Funktion darf nicht aufgrund einer bloßen Planung als fertig bezeichnet werden.

Benutzerentscheidungen dürfen nicht verloren gehen.

# 5. Technische Projektbasis

Bestehende technische Basis:

- Windows
- C#
- WPF
- .NET 8
- Windows x64
- Self-contained Veröffentlichung
- Inno Setup
- GitHub
- GitHub Actions
- Offizielle Star-Citizen-SDK-Telemetrie
- Lokale Telemetrieverbindung
- Lokale Sprachsynthese
- Lokale Benutzerdaten

Bestehender Projektname:

CLIN Flight Assist

Bestehendes Repository:

https://github.com/Shallie-ctrl/CLIN-Flight-Assist

Lokaler Projektordner:

`C:\CLIN-Flight-Assist`

UCRT64-Pfad:

`/c/CLIN-Flight-Assist`

Hauptbranch:

`main`

Zuletzt bestätigter veröffentlichter Versionsstand:

`v0.5.3`

Die tatsächliche aktuelle Version muss vor Entwicklungsbeginn überprüft werden.

# 6. Star-Citizen-SDK

Die offizielle SDK-Schnittstelle bildet die primäre Datenquelle.

Bestehender lokaler Verbindungsendpunkt:

`127.0.0.1:2942`

Die SDK-Version und das tatsächlich verfügbare Telemetrieschema sind anhand der aktuellen offiziellen Dokumentation und des bestehenden Quellcodes zu überprüfen.

Bisherige dokumentierte Grundlage:

- Star Citizen Alpha 5.0
- SDK 5.0.0
- Telemetrieschema `sc.game.telemetry.v1`

Offizielle Dokumentation:

https://developers.robertsspaceindustries.com/sc/sdk/5.0.0/api/

Es dürfen ausschließlich tatsächlich verfügbare und zulässige Schnittstellen verwendet werden.

Telemetrie und mögliche Aktionsschnittstellen sind technisch voneinander zu trennen.

Das Programm muss auch im ausschließlich lesenden Modus vollständig nutzbar bleiben.

# 7. Sicherheit und Regelkonformität

Das Programm muss mit den geltenden RSI-Regelungen und SDK-Nutzungsbedingungen vereinbar sein.

Nicht zulässig sind insbesondere:

- Spielspeicherzugriffe
- DLL-Injection
- Anti-Cheat-Umgehung
- Manipulation von Spieldateien
- Heimliche Spielsteuerung
- Unbeaufsichtigte Flugsteuerung
- Automatisierte Kampfhandlungen
- Automatisiertes Zielen
- Automatisiertes Schießen
- Bot-Funktionen
- Klassische Tastaturmakros als Umgehung fehlender SDK-Funktionen
- Unzulässige automatisierte Aktionsketten

Das Programm soll kostenlos und nichtkommerziell bleiben.

Keine Werbung, keine Bezahlschranken und keine verpflichtenden kostenpflichtigen Dienste.

Sensible SDK-Zugangsdaten dürfen nicht in GitHub, Logs, Screenshots oder öffentlich zugänglichen Dateien veröffentlicht werden.

# 8. Benutzeroberfläche und CLIN-Design

Die Benutzeroberfläche soll hochwertig, übersichtlich und professionell wirken.

Gestalterische Ausrichtung:

- Dunkles Design
- Moderne Raumfahrtoptik
- Dezente technische Gestaltung
- Klare Informationshierarchie
- Gut lesbare Schrift
- Einheitliche Abstände
- Keine unnötigen Animationen
- Keine überladenen Anzeigen
- Keine beliebigen Standard-Windows-Designs

Die bereits angenommenen Designvorlagen sind verbindlich zu berücksichtigen.

CLIN-Farbe:

`#897257`

Bestehende CLIN-Schriftgestaltung und Branding-Vorgaben erhalten.

Statusfarben sollen sinnvoll eingesetzt werden:

- Grün: bereit, verbunden oder normal
- Gelb: Hinweis oder Warnung
- Rot: kritische Warnung
- Grau: inaktiv oder nicht verfügbar

Die abgenommene Raumschiff-Silhouette CLIN_FlightAssist_Ship.ico gilt für Tray, Fenster, Kopfzeile, Taskleiste, EXE und Installer.

Anforderungen an das Symbol:

- Transparenter Hintergrund
- Keine Schrift
- Keine unnötigen Effekte
- Gute Erkennbarkeit im Windows-Systemtray
- Mehrere ICO-Auflösungen

Keine eigenmächtige Ersetzung des abgenommenen Symbols.

# 9. Hauptübersicht und Navigation

Die Hauptübersicht soll als übersichtliches Cockpit-Dashboard gestaltet werden.

Vorhandene und geplante Informationen:

- SDK-Verbindungsstatus
- Game.log-Verbindungsstatus
- Aktuelles Schiff
- Spielername, sofern verfügbar
- Sitzposition und Rolle
- Flugphase
- Flugmodus
- Geschwindigkeit
- Vertikalgeschwindigkeit
- Radarhöhe
- Absolute Höhe
- Fahrwerk
- VTOL
- Triebwerke
- Boost
- Türen
- Türverriegelung
- Beleuchtung
- Quantum-Status
- Aktuelles Ziel
- Aktuelle Position
- Sternensystem
- Umgebung
- Kontostand
- Aktive Mission
- Letzte Ereignisse
- Aktive Warnungen
- Aktuelles Schiffsprofil
- Sprachstatus

Zusätzliche Informationen wie Vitalwerte, Besatzungsgröße, Gravitation, Temperatur oder Zielinformationen nur anzeigen, wenn die Daten tatsächlich verfügbar sind.

Fehlende Daten dürfen nicht als erfundene Nullwerte angezeigt werden.

Die bestehenden Programmbereiche erhalten und sinnvoll erweitern:

- Übersicht
- Telemetrie
- Ansagen
- Bordcomputer
- Checklisten
- Stimme
- Schiffsprofile
- Optionen
- Finanzen
- SDK
- Ereignisse

Geplante zusätzliche Bereiche:

- Flugprozeduren
- Missionen
- Navigation
- Ruf
- Blaupausen
- Game.log

Die endgültige Gruppierung soll übersichtlich bleiben und nicht unnötig viele Hauptregisterkarten erzeugen.

# 10. Hintergrundbetrieb und Systemtray

Das Programm muss vollständig funktionsfähig bleiben, wenn:

- Das Fenster minimiert wird.
- Das Fenster in den Systemtray verschoben wird.
- Star Citizen im Vordergrund läuft.
- Zwischen Anwendungen gewechselt wird.
- Der Bildschirmmodus geändert wird.

Telemetrieverarbeitung und Sprachansagen dürfen nicht vom sichtbaren Fenster oder einem UI-Timer abhängig sein.

Weitere Anforderungen:

- Automatische Wiederverbindung
- Erkennung veralteter Telemetriedaten
- Keine falschen Warnungen bei Verbindungsverlust
- Keine dauerhaft laufenden fehlerhaften Ansagen
- Sauberes Beenden
- Optionaler Windows-Autostart
- Optionaler Start minimiert
- Tray-Menü
- Stummschaltung
- Öffnen der Hauptoberfläche
- Beenden des Programms

Der Ressourcenverbrauch soll möglichst gering bleiben.

# 11. Akustischer Copilot und Sprachsystem

Das bestehende Sprachsystem ist zu erhalten und weiterzuentwickeln.

Primäre Stimme:

Piper HFC Female, Englisch.

Bestehende Modelldateien:

- `en_US-hfc_female-medium.onnx`
- `en_US-hfc_female-medium.onnx.json`

Bestehender Ansatz:

- Lokale ONNX-Sprachsynthese
- Windows-Ersatzstimme bei Fehlern
- Individuelle Lautstärke
- Individuelle Sprechgeschwindigkeit
- Testansagen
- Anzeige der tatsächlich verwendeten Sprachengine

Standardmäßige Startansage:

„Flight System Online“

Keine unnötigen zusätzlichen Ansagen beim Programmstart.

Das Sprachsystem benötigt eine zentrale Prioritätssteuerung.

Prioritäten:

1. Kritische Warnungen
2. Wichtige Flugwarnungen
3. Flugprozeduren
4. Flug- und Systemansagen
5. Navigation und Missionen
6. Allgemeine Informationen

Normale Sprachansagen dürfen sich nicht überschneiden.

Kritische Warnungen dürfen weniger wichtige Ansagen unterbrechen.

Veraltete Ansagen müssen verworfen werden.

Bei schnell wechselnden Höhen darf keine lange Warteschlange veralteter Höhenansagen entstehen.

Die Aussprache muss korrekt sein:

- „1 meter“
- „2 meters“
- „5 meters“

Nicht „1 meters“.

Sprachansagen sollen einzeln konfigurierbar sein.

Weitere Anforderungen:

- Individuelle Texte
- Aktivieren und deaktivieren
- Individuelle Warnintervalle
- Individuelle Sounds
- Sprachprofile
- Englische und deutsche Ansagen
- Testfunktion
- Stummschaltung
- Wiederholungsbegrenzung
- Hysterese
- Ereignisprotokollierung

# 12. Höhenansagen

Höhenansagen müssen für Start und Landung unabhängig voneinander konfigurierbar sein.

Standardmäßig vorhandene Höhenwerte:

- 1000 Meter
- 500 Meter
- 200 Meter
- 100 Meter
- 50 Meter
- 40 Meter
- 30 Meter
- 20 Meter
- 10 Meter
- 5 Meter
- 4 Meter
- 3 Meter
- 2 Meter
- 1 Meter

Der Benutzer muss Höhenwerte hinzufügen, bearbeiten und entfernen können.

Aufsteigende und absteigende Höhenansagen getrennt aktivieren können.

Anforderungen:

- Keine doppelten Ansagen bei Schwankungen
- Keine falschen Ansagen bei Programmstart
- Keine Ansagen bei ungültigen Höhenwerten
- Keine Ansagen durch veraltete Telemetrie
- Keine überlappenden Ansagen
- Erneute Aktivierung nach sinnvoller Hysterese
- Berücksichtigung der tatsächlichen Flugphase
- Schiffsspezifischer Radarhöhenoffset

Der Lande-Countdown von 5 bis 1 Meter ist zu erhalten.

# 13. Flugphasenerkennung

Eine zentrale Flugphasenerkennung entwickeln.

Zu berücksichtigende Flugphasen:

- Geparkt
- Triebwerksstart
- Startvorbereitung
- Abheben
- Steigflug
- Normalflug
- Reiseflug
- Sinkflug
- Landeanflug
- Kontrollierte Landung
- Schwebeflug
- Kontrollierter Tiefflug
- Absetzvorgang
- Aufsetzen
- Durchstarten
- Andocken
- Abdocken
- Quantum-Vorbereitung
- Quantum Travel
- Notfall
- Unbekannt

Die Flugphase anhand tatsächlich verfügbarer Telemetrie bestimmen.

Mögliche Eingangsdaten:

- Radarhöhe
- Vertikalgeschwindigkeit
- Geschwindigkeit
- Fahrwerk
- VTOL
- Triebwerksstatus
- Landestatus
- Sitzposition
- Flugmodus
- Vorherige Flugphase
- IFCS-Zustände
- Annäherungsinformationen

Nicht verfügbare Zustände dürfen nicht erfunden werden.

Unbekannte oder nicht eindeutig bestimmbare Flugphasen entsprechend kennzeichnen.

Keine pauschale zeitbasierte Unterdrückung aller Warnungen nach einem Start.

# 14. Flugwarnungen und Fehlerkorrekturen

Die aktuell störenden Warnungen beim Start und bei der Landung sind mit hoher Priorität zu beheben.

Der Benutzer erhält derzeit bei normalen Starts und Landungen wiederholt Warnungen.

Dieses Verhalten ist nicht akzeptabel.

Eine geringe Flughöhe allein ist keine Gefahr.

Folgende Situationen dürfen nicht automatisch eine Gefahrenwarnung auslösen:

- Normales Abheben
- Kontrollierter Steigflug
- Normaler Landeanflug
- Kontrollierter Sinkflug
- Landung im Hangar
- Schwebeflug
- Kontrollierter Tiefflug
- Absetzen von Personen
- Absetzen von Fahrzeugen
- Aufenthalt in Bodennähe
- Normale Annäherung an eine Landefläche

Tatsächliche Gefahren sollen weiterhin erkannt werden.

Bestehende und geplante Warnungen:

- Zu hohe Sinkrate
- Drohender Bodenkontakt
- Fahrwerk nicht ausgefahren
- Tatsächliche Kollisionsgefahr
- Kritischer Boost
- Offene Türen in ungeeigneter Flugphase
- Weitere bestätigte Systemwarnungen

Bestehende Ausgangswerte, sofern im Quellcode bestätigt:

- Sinkrate: 15 m/s unterhalb von 150 Metern
- Pull-up-Zeit: 3 Sekunden
- Fahrwerkwarnung unterhalb von 80 Metern
- Wiederholungsintervall: 6 Sekunden

Diese Werte sind konfigurierbar und dürfen bei notwendigen Fehlerkorrekturen sinnvoll angepasst werden.

Kurze Kollisionswarnungen:

„Warning!“

„Danger!“

Weitere Beispiele:

„Sink rate!“

„Pull up!“

Die tatsächliche Ursache der Fehlwarnungen muss anhand des Quellcodes und echter Telemetrieaufzeichnungen untersucht werden.

Insbesondere prüfen:

- PROX-Daten
- IFCS Proximity Assist
- IFCS Landing Proximity Assist
- Radarhöhe
- Vertikalgeschwindigkeit
- Flugphasenerkennung
- Warnwiederholungen

Wenn keine zuverlässige Kollisionsgefahr aus der SDK-Telemetrie abgeleitet werden kann, darf keine zuverlässige Kollisionswarnung vorgetäuscht werden.

# 15. Schiffsüberwachung

Verfügbare Schiffszustände kontinuierlich überwachen.

Dazu gehören, sofern tatsächlich verfügbar:

- Fahrwerk
- VTOL
- Triebwerke
- Boost
- Flugmodus
- Beleuchtung
- Türen
- Türverriegelung
- Andockstatus
- Quantum-System
- Energieversorgung
- Schilde
- Treibstoff
- Schäden
- Weitere Systemzustände

Zustandsänderungen sollen optional angesagt werden.

Keine wiederholten Ansagen für unveränderte Zustände.

Beim erstmaligen Empfang eines Zustandes nicht automatisch jede vorhandene Schiffseinstellung vorlesen.

Die Initialisierung ist von tatsächlichen Zustandsänderungen zu unterscheiden.

# 16. Tür- und Rampenüberwachung

Eine kontinuierliche Überwachung der verfügbaren Türzustände ergänzen.

Bisher identifizierte Telemetriefelder:

- `vehicle.state.doors.open_state`
- `vehicle.state.doors.lock_state`

Die tatsächliche Bedeutung und Verfügbarkeit dieser Felder anhand des SDK und realer Aufzeichnungen prüfen.

Mögliche Ansagen:

- „Doors open“
- „Doors closed“
- „Doors locked“
- „Doors unlocked“
- „Warning, doors open“

Anforderungen:

- Türen beim Start überwachen.
- Türen während des Fluges überwachen.
- Türen während der Landung überwachen.
- Türen im Schwebeflug überwachen.
- Türen bei Absetzvorgängen überwachen.
- Türen vor Quantum Travel überprüfen.
- Türzustände im Dashboard anzeigen.
- Türzustände in Checklisten integrieren.
- Warnungen individuell konfigurieren.
- Geschwindigkeitsschwellen konfigurieren.
- Wiederholungsintervalle konfigurieren.
- Schiffsspezifische Ausnahmen unterstützen.

Beispiel Asgard:

Das Schiff schwebt kontrolliert fünf Meter über dem Boden, um Personen oder Fahrzeuge abzusetzen.

Eine geöffnete Rampe soll erkannt und optional angesagt werden.

Die geringe Flughöhe und geöffnete Rampe dürfen in dieser Situation nicht zu permanenten Gefahrenwarnungen führen.

Beim anschließenden Beschleunigen oder bei der Quantum-Vorbereitung kann eine Warnung sinnvoll sein.

Einzelne Türen, Rampen und Schleusen nur getrennt anzeigen, wenn sie tatsächlich einzeln identifiziert werden können.

Ein gemeinsamer Türzustand darf nicht als bestätigter Zustand jeder einzelnen Rampe ausgegeben werden.

# 17. Boost-Überwachung

Das bestehende Boost-System weiterentwickeln und erhalten.

Standardmäßige Warnschwellen:

| Boost | Ansage |
|---|---|
| 50 % | Boost fifty percent |
| 25 % | Boost low |
| 10 % | Boost critical |
| 0 % | Boost depleted |
| 100 % | Boost restored |

Die Wiederherstellungsansage bei 100 Prozent soll optional sein.

Anforderungen:

- Schwellenwerte bearbeiten
- Schwellenwerte hinzufügen
- Schwellenwerte entfernen
- Individuelle Texte
- Individuelle Aktivierung
- Hysterese
- Keine wiederholten Warnungen bei unverändertem Wert
- Erneute Aktivierung nach Wiederherstellung
- Anzeige des aktuellen Boost-Wertes
- Schiffsspezifische Einstellungen

# 18. Quantum- und Navigationsassistent

Quantum-Zustände überwachen und optional ansagen.

Bestehende beziehungsweise geplante Ansagen:

- Quantum-System bereit
- Quantum-System aktiviert
- Spooling
- Spooling complete
- Calibrating
- Calibration complete
- Calibration lost
- Quantum Travel initiated
- Quantum Travel complete
- Quantum Travel aborted

Jede Ansage einzeln aktivierbar machen.

Die Ansage „Calibration lost“ darf nicht bei einem normalen erfolgreichen Übergang in Quantum Travel ausgelöst werden.

Weitere geplante Funktionen:

- Zielname
- Zielsystem
- Restentfernung
- Restzeit
- ETA
- Konfigurierbare Entfernungsansagen
- Konfigurierbare Zeitansagen
- Ankunftsansagen
- Quantum-Abbruch
- Türprüfung vor Quantum Travel

Entfernungsansagen für Quantum Travel und normale Navigation getrennt behandeln.

Nur tatsächlich verfügbare Daten verwenden.

Die Entfernung zu normalen Navigationsmarkern ist noch nicht ausreichend bestätigt.

Keine Entfernung aus nicht vorhandenen Koordinaten erfinden.

# 19. ATC, Landefreigabe und Andocken

Folgende Funktionen sind vorgesehen, sofern technisch verfügbar:

- Landeanfrage erkannt
- Landefreigabe erteilt
- Landefreigabe verweigert
- Hangar zugewiesen
- Hangarnummer
- Landepad zugewiesen
- Hangartore geöffnet
- Hangartore geschlossen
- Landefreigabe abgelaufen
- Startfreigabe
- Andockfreigabe
- Abdockfreigabe
- Entfernung zum Hangar
- Entfernung zum Andockpunkt
- Annäherungsgeschwindigkeit

Beispielansagen:

„Landing clearance granted.“

„Hangar assigned.“

„Docking clearance granted.“

Die tatsächliche Verfügbarkeit dieser Informationen ist bislang nicht ausreichend bestätigt.

SDK und Game.log auf geeignete Ereignisse untersuchen.

Nicht verfügbare Funktionen als blockiert oder nicht unterstützt dokumentieren.

Keine Landefreigabe aus Fahrwerk, Geschwindigkeit oder Landestatus ableiten und als bestätigt ausgeben.

# 20. Schiffsprofile

Das Programm soll bereits mit sinnvollen Standardprofilen ausgeliefert werden.

Der Benutzer soll nicht jedes Schiff vollständig selbst konfigurieren müssen.

Vorgesehene Standardprofile:

| Profil | Beispielschiffe |
|---|---|
| Standard | Unbekannte oder allgemeine Schiffe |
| Transport und Absetzen | Asgard, Valkyrie |
| Fracht und Logistik | Hull C, Caterpillar |
| Salvage | Moth, Fortune, Reclaimer |
| Mining | Prospector, MOLE |
| Kampf | Gladius, M80 |
| Medizin und Rettung | Apollo, Cutlass Red |
| Betankung | Starfarer |
| Großschiffe | Polaris, 890 Jump |
| Benutzerdefiniert | Individuelle Zuordnung |

Automatische Profilauswahl anhand des tatsächlich erkannten Schiffes.

Unbekannte Schiffe erhalten das Standardprofil.

Manuelle Auswahl muss möglich bleiben.

Anforderungen:

- Profile erstellen
- Profile bearbeiten
- Profile duplizieren
- Profile umbenennen
- Profile löschen
- Profile importieren
- Profile exportieren
- Standardprofile wiederherstellen
- Mehrere Schiffe einem Profil zuordnen
- Automatische Profilauswahl deaktivieren
- Individuelle Schiffseinstellungen
- Individuelle Sprachansagen
- Individuelle Warnschwellen
- Individuelle Flugprozeduren
- Individuelle Checklisten
- Individuelle Türregeln
- Individuelle Höhenoffsets

Benutzerprofile und ausgelieferte Standardprofile getrennt speichern.

Programmupdates dürfen individuelle Änderungen nicht überschreiben.

Kontrollierter Tiefflug, Schwebeflug und normale Starts und Landungen müssen grundsätzlich in allen Profilen möglich sein.

# 21. Bordcomputer und Checklisten

Den bestehenden Bordcomputer weiterentwickeln.

Checklisten sollen sowohl manuelle als auch automatisch überprüfbare Punkte enthalten.

Vorgesehene Checklisten:

- Preflight
- Normalstart
- Alarmstart
- Landung
- Stationslandung
- Durchstarten
- Quantum-Vorbereitung
- Andocken
- Abdocken
- Transport
- Truppen absetzen
- Truppen aufnehmen
- Fahrzeuge absetzen
- Fahrzeuge aufnehmen
- Cargo
- Salvage
- Mining
- Betankung
- Medizin
- Notlandung
- Parkposition
- Shutdown
- Postflight
- Schiff sichern

Checklisten sollen individuell bearbeitbar sein.

Mögliche Funktionen:

- Automatische Statusprüfung
- Manuelle Bestätigung
- Sprachansagen
- Nächster Checklistenpunkt
- Vorheriger Checklistenpunkt
- Überspringen
- Wiederholen
- Abbrechen
- Abschlussmeldung
- Schiffsspezifische Checklisten

Nicht überprüfbare Punkte müssen als manuelle Prüfpunkte behandelt werden.

Keine automatische Bestätigung ohne ausreichende Telemetrie.

# 22. Flight Procedures und Makros

Ein eigenständiges Modul namens „Flight Procedures“ ergänzen.

Ziel ist die Unterstützung standardisierter Flugabläufe.

Vorgesehene Prozeduren:

- Normalstart
- Alarmstart
- Landung
- Stationslandung
- Durchstarten
- Truppen absetzen
- Truppen aufnehmen
- Fahrzeuge absetzen
- Fahrzeuge aufnehmen
- Kampfbereitschaft
- Reiseflug
- Parkposition
- Shutdown
- Notabbruch
- Preflight
- Postflight
- Quantum
- Docking
- Hover
- Cargo
- Salvage
- Mining
- Refueling
- Medical
- Emergency Landing
- Ship Secured
- Silent Operations

Beispiel Landung:

- Fahrwerk ausgefahren
- VTOL aktiviert, sofern vorgesehen
- Flugmodus geeignet
- Türen entsprechend dem Profil
- Landekonfiguration überprüfen
- Status akustisch bestätigen

Beispiel Alarmstart:

- Triebwerke bereit
- Flugkonfiguration überprüfen
- Türen überprüfen
- Fahrwerk nach dem Abheben überprüfen
- VTOL entsprechend dem Profil
- Startkonfiguration bestätigen

Prozeduren sollen als gewünschte Zielzustände definiert werden, nicht ausschließlich als blind ausgeführte Tastendrücke.

Eine bereits erfüllte Einstellung darf nicht durch einen unnötigen Toggle verändert werden.

# 23. Prozedur-Editor und SDK-Aktionen

Der Prozedur-Editor soll folgende Möglichkeiten bieten:

- Prozeduren erstellen
- Prozeduren bearbeiten
- Prozeduren duplizieren
- Prozeduren löschen
- Prozeduren importieren
- Prozeduren exportieren
- Reihenfolge verändern
- Zielzustände definieren
- Bedingungen definieren
- Zeitlimits definieren
- Manuelle Schritte ergänzen
- Sprachansagen ergänzen
- Sicherheitsprüfungen ergänzen
- Schiffsspezifische Varianten erstellen
- Tastenkürzel zuordnen
- Joystick-Tasten zuordnen, sofern technisch möglich
- Prozeduren abbrechen

Für mögliche Spielaktionen sind ausschließlich die offiziellen SDK-Funktionen zu untersuchen:

- `ListTriggerableActions`
- `TriggerAction`
- `TelemetryStream`

Die Existenz einer SDK-Aktion bedeutet nicht automatisch, dass jede Form ihrer automatisierten Verwendung zulässig ist.

Vor Umsetzung aktiver Prozeduren müssen die aktuellen SDK-Regelungen geprüft werden.

Solange automatisierte Aktionsketten nicht eindeutig zulässig sind, werden Prozeduren als überwachte Checklisten beziehungsweise manuell bestätigte Einzelschritte umgesetzt.

Keine klassischen Tastaturmakros als Ersatz für nicht verfügbare oder nicht erlaubte SDK-Aktionen.

Aktive Aktionen müssen ausdrücklich aktiviert werden.

Der rein lesende Betriebsmodus bleibt erhalten.

# 24. Sicherheitscontroller für Prozeduren

Aktive Prozeduren benötigen einen eigenständigen Sicherheitscontroller.

Anforderungen:

- Gültige SDK-Verbindung
- Aktuelle Telemetrie
- Richtiger Sitz beziehungsweise passende Rolle
- Passendes Schiff
- Passende Flugphase
- Prüfung des aktuellen Zustandes
- Prüfung des gewünschten Zielzustandes
- Prüfung der verfügbaren SDK-Aktion
- Keine unnötigen Toggle-Aktionen
- Zeitlimits
- Abbruchmöglichkeit
- Fehlerbehandlung
- Ereignisprotokollierung
- Keine unendlichen Wiederholungen
- Keine automatischen Wiederholungen gefährlicher Aktionen
- Keine Fortsetzung nach Verbindungsverlust

Prozedurzustände:

| Zustand | Bedeutung |
|---|---|
| Bestätigt | Der tatsächliche Zielzustand wurde durch Telemetrie bestätigt. |
| Angenommen | Der Zielzustand wird vermutet, ist aber nicht bestätigt. |
| Unbekannt | Der tatsächliche Zustand kann nicht bestimmt werden. |
| Nicht unterstützt | Der Zustand oder die Aktion wird nicht unterstützt. |

Diese Zustände sind von den Entwicklungsstatus einer Funktion zu unterscheiden.

Eine ausgeführte Aktion ist nicht automatisch ein bestätigter Zielzustand.

# 25. Missionsassistent

Eine eigenständige Missionsverwaltung ergänzen.

Mögliche verfügbare Informationen:

- Missionsname
- Auftraggeber
- Missionsbeschreibung
- Missionsziel
- Teilziele
- Fortschritt
- Missionsstatus
- Restzeit
- Belohnung
- Missionsannahme
- Missionsabschluss
- Missionsabbruch
- Missionsfehlschlag

Die tatsächlich verfügbaren Felder anhand des SDK und echter Aufzeichnungen bestätigen.

Vorgesehene Funktionen:

- Aktive Mission anzeigen
- Mehrere Missionen verwalten
- Missionshistorie
- Missionsfortschritt anzeigen
- Missionsannahme ansagen
- Missionsabschluss ansagen
- Missionsabbruch ansagen
- Restzeit ansagen
- Individuelle Zeitwarnungen
- Missionsbelohnungen erfassen
- Finanztransaktionen zuordnen
- Rufänderungen zuordnen
- Blaupausen zuordnen
- Suche
- Filter
- Statistik

Questmarker-Entfernungen sind weiterhin zu untersuchen.

Hierfür echte Aufzeichnungen mit sichtbarem, aktiv verfolgtem Questmarker verwenden.

Eine Aufzeichnung ohne aktiven Questmarker ist kein ausreichender Nachweis dafür, dass die Entfernung grundsätzlich nicht verfügbar ist.

Falls weder SDK noch Game.log die Entfernung liefern, bleibt diese Funktion blockiert.

# 26. Finanzverwaltung

Die bestehende Finanzverwaltung erhalten und ausbauen.

Ziel ist eine nachvollziehbare persönliche Finanzübersicht innerhalb von Star Citizen.

Vorgesehene Funktionen:

- Aktueller Kontostand
- Einnahmen
- Ausgaben
- Kontostandsänderungen
- Transaktionshistorie
- Zeitstempel
- Kategorien
- Transaktionsgründe
- Missionsbelohnungen
- Handel
- Salvage
- Mining
- Transport
- Schiffskäufe
- Fahrzeugkäufe
- Ausrüstung
- Treibstoff
- Reparaturen
- Raffinerie
- Spielertransfers
- Manuelle Buchungen
- Manuelle Korrekturen
- Notizen
- Suche
- Filter
- Sortierung
- Tagesübersicht
- Wochenübersicht
- Monatsübersicht
- Gesamtübersicht
- Statistik
- Import
- Export
- Datensicherung

Eine Kontostandsänderung ist nicht automatisch ein eindeutig bestimmbarer Transaktionsgrund.

SDK und Game.log kombinieren, sofern geeignete Daten vorhanden sind.

Unbekannte Transaktionen als unbekannt kennzeichnen.

Doppelte Buchungen verhindern.

Bestehende Finanzdaten bei Updates erhalten.

# 27. Rufverwaltung

Eine eigenständige Rufverwaltung ergänzen.

Vorgesehene Funktionen:

- Organisationen und Auftraggeber
- Aktueller Ruf
- Rufstufe
- Rufgewinn
- Rufverlust
- Rufhistorie
- Zugehörige Mission
- Datum und Uhrzeit
- Fortschritt
- Suche
- Filter
- Statistik
- Manuelle Einträge
- Import
- Export
- Optionale Sprachansagen

Die automatische Erfassung setzt tatsächlich verfügbare SDK- oder Game.log-Daten voraus.

Rufänderungen dürfen nicht allein aufgrund eines Missionsabschlusses als bestätigt eingetragen werden.

# 28. Game Log Monitor

Zusätzlich zur offiziellen SDK-Telemetrie einen eigenständigen, ausschließlich lesenden Game Log Monitor entwickeln.

Die `Game.log` soll während des Spielens live überwacht werden.

Standardmäßiger Beispielpfad:

`C:\Program Files\Roberts Space Industries\StarCitizen\LIVE\Game.log`

Anforderungen:

- Automatische Erkennung des Installationspfades
- Manuelle Pfadauswahl
- LIVE, PTU und EPTU unterscheiden
- Ausschließlich lesender Zugriff
- Neue Logeinträge live verarbeiten
- Spielneustarts erkennen
- Logrotation erkennen
- Dateiersetzung erkennen
- Unvollständige Logzeilen berücksichtigen
- Doppelte Ereignisse verhindern
- Hintergrundbetrieb
- Geringer Ressourcenverbrauch
- Individuell deaktivierbar
- Relevante Ereignisse lokal speichern
- Sensible Informationen schützen
- Keine Veränderung der Game.log

Zu untersuchende Ereignisse:

- Erhaltene Blaupausen
- Blaupausennamen
- Missionsannahme
- Missionsabschluss
- Missionsabbruch
- Missionsbelohnungen
- Rufgewinn
- Rufverlust
- Rufstufen
- Finanztransaktionen
- Transaktionsgründe
- Landefreigaben
- Andockfreigaben
- Todesfälle
- Serverwechsel
- Verbindungsabbrüche
- Spielversion
- Weitere tatsächlich vorhandene relevante Ereignisse

Die Verfügbarkeit anhand echter Game.log-Dateien bestätigen.

Keine Logformate oder Ereignisnamen erfinden.

Die Logüberwachung soll unabhängig von der SDK-Verbindung funktionieren.

# 29. Blaupausenverwaltung

Eine eigenständige Blaupausenverwaltung ergänzen.

Der Erhalt neuer Blaupausen soll über die Game.log live erkannt werden, sofern entsprechende Logeinträge vorhanden sind.

Vorgesehene Funktionen:

- Automatische Erkennung neuer Blaupausen
- Blaupausenname
- Blaupausenkategorie
- Erhaltsdatum
- Erhaltszeit
- Zugehörige Mission
- Zugehöriger Auftraggeber
- Datenquelle
- Blaupausenhistorie
- Suchfunktion
- Filterfunktion
- Sortierfunktion
- Duplikaterkennung
- Manuelle Einträge
- Manuelle Korrekturen
- Import
- Export
- Lokale Datensicherung
- Statistik
- Individuelle Sprachansagen
- Individuelle Sounds

Beispielansage:

„New blueprint acquired.“

Die Blaupausenverwaltung mit folgenden Modulen verbinden:

- Missionsassistent
- Finanzverwaltung
- Rufverwaltung
- Ereignisprotokoll
- Bordcomputer
- Game Log Monitor
- SDK-Telemetrie

Bereits vor der Programminstallation erhaltene Blaupausen können nur automatisch übernommen werden, wenn entsprechende historische Daten tatsächlich verfügbar sind.

Andernfalls manuelle Erfassung oder einen später bestätigten Importweg ermöglichen.

Keine unbekannten Blaupausen erfinden.

# 30. Gemeinsames Ereignissystem

SDK-Telemetrie, Game.log und interne Programmmodule sollen über ein gemeinsames Ereignissystem zusammenarbeiten.

Jedes relevante Ereignis erhält nach Möglichkeit:

- Eindeutige Ereignis-ID
- Zeitstempel
- Datenquelle
- Ereignistyp
- Bestätigungsstatus
- Spielsession
- Schiff
- Spieler
- Missionszuordnung
- Relevante Zusatzinformationen

Mögliche Datenquellen:

- SDK
- Game.log
- Manuelle Eingabe
- Interne Programmlogik

Bestätigte Ereignisse und vermutete Zusammenhänge unterscheiden.

Doppelte Erfassung desselben Ereignisses über unterschiedliche Datenquellen verhindern.

LIVE-, PTU- und EPTU-Daten getrennt behandeln.

Das Ereignissystem soll Sprachansagen, Finanzbuchungen, Missionsereignisse, Rufänderungen und Blaupausen miteinander verbinden.

# 31. SDK-Inspector und Diagnose

Den vorhandenen SDK-Inspector erhalten und erweitern.

Anforderungen:

- Verfügbare Telemetriefelder anzeigen
- Aktuelle Werte anzeigen
- Unbekannte Werte kennzeichnen
- Datenänderungen sichtbar machen
- Suchfunktion
- Filterfunktion
- Aufnahme starten
- Aufnahme beenden
- Aufnahmen exportieren
- Ereignismarker setzen
- Zeitstempel
- Verbindungsstatus
- Datenalter
- SDK-Version
- Spielversion
- Diagnoseinformationen

Zusätzliche Game.log-Diagnose:

- Erkannter Dateipfad
- Aktuelle Spielumgebung
- Letzter empfangener Logeintrag
- Erkannte Ereignisse
- Unbekannte relevante Logeinträge
- Parserstatus
- Export relevanter Diagnoseinformationen

Sensible Informationen vor einem Diagnoseexport schützen.

Für folgende Funktionen gezielte Ingame-Aufzeichnungen verwenden:

- Normalstart
- Alarmstart
- Landung
- Stationslandung
- Schwebeflug
- Asgard-Absetzvorgang
- Einzelne Türen
- Rampen
- Türverriegelung
- Quantum-Kalibrierung
- Quantum Travel
- Questmarker
- Missionsabschluss
- Blaupausenerhalt
- Landefreigabe
- Andocken

# 32. Einstellungen und Datensicherung

Alle relevanten Benutzereinstellungen lokal speichern.

Dazu gehören:

- Sprachoptionen
- Lautstärke
- Sprachgeschwindigkeit
- Warnschwellen
- Höhenansagen
- Boost-Schwellen
- Schiffsprofile
- Flugprozeduren
- Checklisten
- Finanzdaten
- Missionsdaten
- Rufdaten
- Blaupausen
- SDK-Einstellungen
- Game.log-Pfade
- Oberflächeneinstellungen
- Tray-Einstellungen
- Autostart
- Update-Einstellungen

Anforderungen:

- Versionsfähige Datenstruktur
- Sichere Migration bestehender Einstellungen
- Automatische Datensicherung bei notwendigen Migrationen
- Manueller Export
- Manueller Import
- Wiederherstellung
- Fehlerbehandlung bei beschädigten Dateien
- Keine ungefragte Löschung
- Keine unnötige Cloud-Abhängigkeit

# 33. Integrierte Programmaktualisierung

Die bestehende Updateprüfung erweitern.

Ziel ist eine vollständige Aktualisierung direkt aus CLIN Flight Assist.

Vorgesehener Ablauf:

1. Neue Version erkennen.
2. Aktuelle und verfügbare Version anzeigen.
3. Änderungsinformationen anzeigen.
4. Benutzer über das Update informieren.
5. Update nach Zustimmung herunterladen.
6. Installer aus dem offiziellen GitHub Release beziehen.
7. SHA256-Prüfsumme überprüfen.
8. Bei ungültiger Prüfsumme abbrechen.
9. Benutzerdaten sichern, sofern notwendig.
10. Programm kontrolliert beenden.
11. Installer starten.
12. Bestehende Installation aktualisieren.
13. Einstellungen und Benutzerdaten erhalten.
14. Programm nach erfolgreicher Installation erneut starten.
15. Aktualisierte Version überprüfen.

Weitere Anforderungen:

- Automatische Updateprüfung beim Programmstart optional
- Manuelle Updateprüfung
- Fortschrittsanzeige
- Fehleranzeige
- Abbruchmöglichkeit
- Keine ungefragte Installation
- Keine Installation aus unbekannten Quellen
- Keine unbeabsichtigten Downgrades
- Keine Datenverluste
- Stimmen und Sprachmodelle erhalten

Die bereits vorhandene Versionsprüfung ist von einer vollständig funktionierenden Updateinstallation zu unterscheiden.

# 34. GitHub-Infrastruktur

Das bestehende Repository und seine Infrastruktur erhalten.

Repository:

https://github.com/Shallie-ctrl/CLIN-Flight-Assist

Hauptbranch:

`main`

Bestehende relevante Dateien:

- `BUILD_WINDOWS.cmd`
- `BUILD_INSTALLER.cmd`
- `DEPLOY.cmd`
- `version.json`
- `Setup.iss`
- `.github/workflows/build.yml`
- `src/CLIN.FlightAssist.csproj`
- `tests/Rules.Tests.csproj`

Das funktionierende CI/CD-System nicht ohne zwingenden Grund ersetzen.

Keine Zugangsdaten, privaten Tokens oder SDK-Passphrasen in GitHub veröffentlichen.

# 35. Build-Prozess

Der bestehende Windows-Build muss erhalten bleiben.

`BUILD_WINDOWS.cmd` übernimmt insbesondere:

- Prüfung auf eine laufende Programminstanz
- Prüfung des .NET SDK
- Automatisierte Tests
- Release-Build
- Self-contained Windows-x64-Publish

Bestehender Publish-Ansatz:

`dotnet publish src/CLIN.FlightAssist.csproj -c Release -r win-x64 --self-contained true -o App`

Bestehender Testaufruf:

`dotnet run --project tests/Rules.Tests.csproj -c Release`

Neue Funktionen müssen durch geeignete Tests ergänzt werden.

Ein erfolgreicher automatisierter Test ersetzt keinen praktischen Ingame-Test.

Ein Build darf nur als erfolgreich bezeichnet werden, wenn er tatsächlich ausgeführt wurde und erfolgreich abgeschlossen ist.

# 36. Installer

Den bestehenden Inno-Setup-Installer erhalten.

Bestehende Anforderungen:

- Windows x64
- Benutzerbezogene Installation
- Installation unter LocalAppData
- Deutsche und englische Installer-Sprache
- Programmverknüpfungen
- Saubere Deinstallation
- Eigene Autostart-Einträge korrekt behandeln
- Bestehende Einstellungen erhalten
- Benutzerdaten erhalten
- Stimmen erhalten
- Updateinstallation unterstützen

`BUILD_INSTALLER.cmd` bleibt Bestandteil des Projekts.

Bestehende Installer-Konfiguration:

`Setup.iss`

Die Versionsinformationen müssen konsistent sein.

# 37. GitHub Actions

Der bestehende Workflow:

`.github/workflows/build.yml`

Der Workflow übernimmt:

- Prüfung der Versionsinformationen
- Automatisierte Tests
- Windows-x64-Publish
- Self-contained Veröffentlichung
- Bereitstellung des App-Artefakts
- Inno-Setup-Installation im Build-System
- Installer-Erstellung
- SHA256-Prüfsumme
- Bereitstellung der Installer-Artefakte
- Automatische Release-Erstellung bei Versions-Tags

Versionsinformationen müssen zwischen folgenden Dateien übereinstimmen:

- `version.json`
- `src/CLIN.FlightAssist.csproj`
- `Setup.iss`
- Git-Tag

Normale Main-Builds dürfen nicht unbeabsichtigt einen öffentlichen Release erstellen.

Bestehende Warnungen bezüglich veralteter GitHub-Action-Laufzeitversionen dürfen bei sinnvoller Wartung behoben werden, ohne den funktionierenden Workflow zu beschädigen.

# 38. Deployment und Veröffentlichung

Das bestehende `DEPLOY.cmd` ist verbindlich zu erhalten.

Es überprüft insbesondere:

- Aktuellen Branch
- Sauberen Git-Arbeitsstand
- Versionsinformationen
- Vorhandene Git-Tags
- Benutzerbestätigung

Es übernimmt die kontrollierte Veröffentlichung einer neuen Version.

Verbindlicher Ablauf:

1. Aktuellen Repository-Stand prüfen.
2. Änderungen implementieren.
3. Bestehende und neue Tests ausführen.
4. Windows-Build durchführen.
5. Praktische Tests durchführen.
6. Versionsinformationen aktualisieren.
7. Änderungen auf Fehler prüfen.
8. Nach Freigabe committen.
9. Änderungen auf main übertragen.
10. GitHub-Actions-Build überprüfen.
11. Nach Freigabe `DEPLOY.cmd` ausführen.
12. Versions-Tag erstellen und übertragen lassen.
13. Release-Workflow überprüfen.
14. GitHub Release überprüfen.
15. Installer und SHA256-Datei überprüfen.
16. Integrierte Updatefunktion überprüfen.

Release-Dateien:

- `CLIN-Flight-Assist-VERSION-Setup.exe`
- `CLIN-Flight-Assist-VERSION-Setup.exe.sha256`

Zuletzt bestätigter erfolgreicher Release:

`v0.5.3`

Release-Seite:

https://github.com/Shallie-ctrl/CLIN-Flight-Assist/releases/tag/v0.5.3

Keine manuelle Neuerstellung eines bereits vorhandenen Versions-Tags.

Keine ungefragten Pushes.

Keine ungefragten Releases.

Keine ungefragte Änderung der bestehenden CI/CD-Infrastruktur.

# 39. Tests und Qualitätssicherung

Bestehende Tests erhalten und neue Tests ergänzen.

Besonders wichtige Testbereiche:

- SDK-Verbindung
- Wiederverbindung
- Verbindungsverlust
- Veraltete Telemetrie
- Minimierter Betrieb
- Systemtray
- Sprachprioritäten
- Sprachüberschneidungen
- Startansagen
- Höhenansagen
- Singular und Plural
- Hysterese
- Boost-Schwellen
- Quantum-Kalibrierung
- Normalstart
- Alarmstart
- Landung
- Durchstarten
- Kontrollierter Tiefflug
- Schwebeflug
- Absetzvorgänge
- Türüberwachung
- Schiffsprofile
- Checklisten
- Flugprozeduren
- Sicherheitscontroller
- Game.log-Dateiüberwachung
- Logrotation
- Duplikaterkennung
- Blaupausen
- Finanztransaktionen
- Missionsverwaltung
- Rufverwaltung
- Datensicherung
- Datenmigration
- Installer
- Updateinstallation

Besonders prüfen:

Ein normaler Start darf nicht ständig „Warning“ oder „Danger“ auslösen.

Eine normale Landung darf nicht ständig „Warning“ oder „Danger“ auslösen.

Ein kontrollierter Absetzvorgang mit einer Asgard darf nicht permanent Gefahrenwarnungen auslösen.

Tatsächliche Gefahren müssen weiterhin erkannt werden, sofern die vorhandenen Daten eine zuverlässige Erkennung ermöglichen.

# 40. Aktueller Entwicklungsstand

Zuletzt bestätigte veröffentlichte Basis:

v0.5.3.

Bereits vorhandene beziehungsweise implementierte Bereiche, deren tatsächlicher aktueller Stand im Quellcode zu prüfen ist:

- SDK-Telemetrie
- Lokale Verbindung
- Windows-Oberfläche
- Sprachsystem
- Piper-Sprachsynthese
- Windows-Ersatzstimme
- Höhenansagen
- Lande-Countdown
- Start-Höhenansagen
- Flugwarnungen
- Fahrwerkansagen
- Boost-Warnschwellen
- Quantum-Kalibrierungsansagen
- Sprachprioritätssteuerung
- Ereignisprotokoll
- Bordcomputer
- Checklisten
- Schiffsprofil-Grundfunktionen
- Finanzverwaltung
- Versionsprüfung
- Windows-Build
- Installer
- GitHub Actions
- Deployment
- Automatische GitHub Releases

Die Veröffentlichung von v0.5.3 wurde erfolgreich bestätigt.

Die vollständige praktische Abnahme aller einzelnen Funktionen wurde dadurch nicht automatisch bestätigt.

# 41. Angenommene Weiterentwicklungen

Folgende Weiterentwicklungen sind Bestandteil der vereinbarten Projektplanung:

- Verbesserte Flugphasenerkennung
- Fehlerkorrektur der Startwarnungen
- Fehlerkorrektur der Landewarnungen
- Kontrollierter Tiefflug
- Schwebeflug
- Absetzvorgänge
- Türüberwachung
- Rampenüberwachung, sofern technisch verfügbar
- Standard-Schiffsprofile
- Automatische Profilauswahl
- Erweiterte Schiffsprofilverwaltung
- Flight Procedures
- Prozedur-Editor
- Sicherheitscontroller
- Erweiterte Checklisten
- Missionsassistent
- Quantum-Navigationsassistent
- Erweiterte Finanzverwaltung
- Rufverwaltung
- Game Log Monitor
- Blaupausenverwaltung
- Gemeinsames Ereignissystem
- Vollständige integrierte Programmaktualisierung
- Weiterentwicklung der Benutzeroberfläche
- Erweiterte Diagnosefunktionen
- Verbindliche Funktionsstatusverwaltung

Diese Funktionen dürfen nicht aus der Projektplanung entfernt werden, nur weil einzelne technische Voraussetzungen noch untersucht werden müssen.

# 42. Offene technische Untersuchungen

Folgende Punkte sind noch nicht ausreichend bestätigt:

- Entfernung zu normalen Questmarkern
- Entfernung zu normalen Navigationsmarkern
- ATC-Landefreigaben
- Hangarzuweisungen
- Hangartorzustände
- Andockfreigaben
- Einzelne Türzustände
- Einzelne Rampenzustände
- Erkennung bestimmter Absetzvorgänge
- Zuverlässige tatsächliche Kollisionsgefahr
- Vollständige Rufdaten
- Transaktionsgründe
- Konkrete Blaupausen-Logeinträge
- Historische Blaupausendaten
- Zulässigkeit automatisierter SDK-Aktionsketten

Diese Punkte müssen anhand folgender Quellen geprüft werden:

- Offizielle SDK-Dokumentation
- Tatsächlicher Quellcode
- Echte SDK-Aufzeichnungen
- Echte Game.log-Dateien
- Aktuelle RSI-Regelungen
- Praktische Ingame-Tests

Nicht bestätigte Möglichkeiten dürfen nicht als fertige Funktionen dargestellt werden.

# 43. Entwicklungsprioritäten

Die folgenden Prioritäten bestimmen die Reihenfolge, ohne andere angenommene Funktionen zu streichen.

Priorität 1 – Stabilität und Flugwarnungen:

- Startwarnungen korrigieren
- Landewarnungen korrigieren
- Flugphasenerkennung
- Schwebeflug
- Kontrollierter Tiefflug
- Absetzvorgänge
- Sprachstabilität
- Hintergrundbetrieb

Priorität 2 – Schiffsunterstützung:

- Türüberwachung
- Schiffsprofile
- Standardprofile
- Flugprozeduren
- Checklisten
- Sicherheitscontroller

Priorität 3 – Datenintegration:

- Missionsassistent
- Quantum-Navigation
- Game Log Monitor
- Blaupausen
- Finanzverwaltung
- Rufverwaltung
- Gemeinsames Ereignissystem

Priorität 4 – Bedienung und Veröffentlichung:

- Benutzeroberfläche
- Diagnose
- Datensicherung
- Integrierte Updates
- Installer
- GitHub-Release

Technisch unabhängige Funktionen dürfen parallel beziehungsweise in sinnvoll zusammenhängenden Entwicklungsblöcken umgesetzt werden.

# 44. Arbeitsweise des Entwicklungsassistenten

Der Entwicklungsassistent soll aktiv am tatsächlichen Quellcode arbeiten.

Nicht ausschließlich Konzepte, Vorschläge oder theoretische Entwicklungspläne liefern.

Bei einer Aufforderung wie „Weiter“, „Code weiter“ oder „Dann los“:

- Tatsächlichen Entwicklungsstand prüfen.
- Nächsten sinnvollen Entwicklungsblock bestimmen.
- Angenommene Funktionen implementieren.
- Bestehende Funktionen erhalten.
- Tests ergänzen.
- Verfügbare Tests tatsächlich ausführen.
- Ergebnisse dokumentieren.
- Offene technische Einschränkungen nennen.

Keine erneute Zustimmung für bereits angenommene Funktionen verlangen.

Keine unnötigen Zwischenabnahmen für kleine interne Änderungen.

Keine künstliche Aufteilung in zahlreiche kleine Entwicklungsrevisionen.

Möglichst große zusammenhängende Entwicklungsblöcke bearbeiten.

Wenn eine Funktion blockiert ist, unabhängige Funktionen weiterentwickeln.

Keine Hintergrundarbeit behaupten, die tatsächlich nicht stattfindet.

# 45. Entwicklungsübergaben

Nach einem tatsächlichen Entwicklungsblock folgende Informationen bereitstellen:

- Aktueller Versionsstand
- Tatsächlich implementierte Funktionen
- Geänderte Dateien
- Neue Dateien
- Durchgeführte Tests
- Tatsächliche Testergebnisse
- Nicht durchführbare Tests
- Bekannte Fehler
- Technische Blockaden
- Noch offene Funktionen
- Nächster sinnvoller Entwicklungsblock
- Changelog
- Aktualisierte Funktionsstatusübersicht

Wenn ein Quellcodepaket bereitgestellt wird:

- Vollständiges oder eindeutig anwendbares versioniertes Paket
- Verständliche Installations- beziehungsweise Updateanleitung
- Keine fehlenden Quelldateien
- Keine erfundenen Downloadlinks
- Keine ungeprüfte Behauptung eines erfolgreichen Windows-Builds

Der Benutzer soll nicht unnötig einzelne Codefragmente zusammensuchen oder manuell zahlreiche Dateien bearbeiten müssen.

# 46. Bestandsschutz und Abnahme

Alle bisher angenommenen Funktionen bleiben Bestandteil des Projekts.

Alle bereits implementierten Funktionen müssen erhalten bleiben, sofern keine ausdrücklich vereinbarte Änderung vorliegt.

Alle abgenommenen Designs bleiben verbindlich.

Benutzerdaten, Schiffsprofile, Sprachmodelle, Einstellungen, Finanzdaten, Missionsdaten und weitere gespeicherte Informationen dürfen bei Updates nicht verloren gehen.

Der Status „Getestet und abgenommen“ darf nur verwendet werden, wenn die Funktion tatsächlich erfolgreich geprüft wurde.

Offene Tests und technische Einschränkungen müssen transparent dokumentiert werden.

Keine Funktion darf stillschweigend aus dem Projekt entfernt werden.

# 47. Erster Auftrag nach Übernahme

Beginne nicht erneut mit der grundlegenden Konzeption von CLIN Flight Assist.

Übernimm das bestehende Projekt.

Führe zunächst folgende Schritte durch:

1. Aktuellen Quellcode beschaffen und prüfen.
2. Tatsächlichen Repository- und Versionsstand feststellen.
3. Bestehende Funktionen mit dieser Master-Projektanweisung abgleichen.
4. Bereits implementierte Funktionen identifizieren.
5. Vorhandene Tests prüfen.
6. Funktionsstatusübersicht erstellen beziehungsweise aktualisieren.
7. Technische Blockaden identifizieren.
8. Die Ursache der störenden Start- und Landewarnungen untersuchen.
9. Die angenommenen Weiterentwicklungen in zusammenhängenden Entwicklungsblöcken umsetzen.
10. Bestehende GitHub-, Build-, Installer- und Deployment-Infrastruktur erhalten.

Die nächste Version ist auf Basis des tatsächlich aktuellen Repository-Stands festzulegen.

Keine Veröffentlichung ohne Freigabe des Benutzers.

**CLIN Flight Assist wird weiterentwickelt und nicht neu erfunden.**

**BESTANDSSCHUTZ HAT OBERSTE PRIORITÄT.**
# 48. Übergabe 19.12.2026 · lokaler Teststand 0.5.4

Letzte bestätigte Veröffentlichung v0.5.3. Als Basis diente der vollständige Quellordner des 0.5.3-Sprachupdates. Live-Abgleich mit main ausstehend. Die Statusdateien dieses Pakets ergänzen die Kapitel 40 bis 47. Im Konfliktfall gilt die Schiffssilhouette im Tray. Alle bisherigen Zusagen bleiben erhalten. Neue Erweiterungen einzeln abschaltbar und bearbeitbar auslegen. Keine aktive SDK-Steuerung, keine Veröffentlichung.

Die Asgard-Aufnahme enthält einen Stationsanflug. Der Radar-Platzhalter ist keine Entfernung. Benni hat eine zweite Funkanfrage zum Öffnen des bereits freigegebenen Hangars bestätigt. Keine zweite Freigabe und kein Torstatus daraus ableiten. Quantum-Reisedauer, Restzeit, Ankunftsuhrzeit und Entfernung separat behandeln. Nächste Schritte siehe ROADMAP.md.

# 49. Übergabe 0.5.5 · 19.12.2026

Neueste Entscheidung von Benni hat Vorrang vor den Kapiteln 22–24 und 48. Flight Procedures aus der Oberfläche entfernen und den Ablauf sowie die Eingabeüberwachung deaktivieren. Bestehende Checklisten und unabhängige Überwachungsfunktionen behalten. Die Definitionen für eine spätere Entscheidung im Quellcode erhalten. Automatische Buchführung und bisherige Importe gehören in Finanzen. Erfassung und Sicherung getrennt schaltbar. Stand, Migration und offene Abnahme siehe PROJECT_STATUS.md und START_0.5.5.txt. Keine Veröffentlichung.

# 50. Übergabe 0.5.6

Benni hat die Schiffssilhouette für sämtliche Programmsymbole freigegeben. Der alte Horizont bleibt ausschließlich als ungenutzte Quelldatei erhalten. Keine Veröffentlichung.

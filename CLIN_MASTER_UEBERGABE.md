# Flight Assist 0.5.47 · 31.12.2026

Stand 0.5.47 auf Basis des Quellarchivs 0.5.46. Implementiert und lokal geprüft, Windows-Abnahme offen. MonitorStartup prüft zwei aufeinanderfolgende Messungen. MainWindow.MonitorStartup liest die Windows-Gerätekennung und speichert nur ihren lokalen Hash, die Hauptmonitorfreigabe und den Fenstermodus im optionalen Feld Monitors der Displayeinstellungen. Die vorhandenen Startup-Schlüssel, Layouts und Berechtigungen bleiben an der bisherigen Windows-Anzeigenummer. Keine automatische Übertragung auf eine andere Nummer. Bestehende Nebendisplays starten bei stabiler Zuordnung weiter im Vollbild. Bei altem Hauptmonitoreintrag ist eine einmalige Bestätigung nötig. Keine Veröffentlichung vorgenommen.

# Flight Assist 0.5.46 · 31.12.2026

## Übergabe

Grundlage ist das Quellarchiv 0.5.45. Am eigenen PC funktionierte die bisherige Erkennung. Beim zweiten Piloten fehlte der Korridor trotz sichtbarer XL-Beschriftung. Die alte und die neue Suche wurden mit demselben lokalen Eingabebild geprüft.

Die bisherige automatische Suche hat Vorrang. Bleibt ein Treffer aus, prüft die PC-App kompakte deutsche HUD-Marker im aktiven Spielfenster. Dabei helfen lokaler Kontrast, die Form von HANGAR VON und entweder eine zweite Zeile oder ein zentriertes Rautensymbol. Die automatische Suche liest keine Spielernamen. Die Zuordnung zum eigenen Tor bleibt eine Sichtprüfung.

Der neue Pfad betrifft die automatische Windows-Fensteraufnahme. Die bisherige manuelle WebView2-Vorschau behält ihren eigenen Detektor. Keine neuen Netzwerkfreigaben, SDK-Aktionen oder Serveränderungen. Die optische Peilung ist keine automatische Flugsteuerung. Die Testkopie verwendet Desktop0546T1.

Nächster Schritt ist der Vergleich beider Cockpits mit den bisherigen Profilen und mit dem Tablet. Die Windows-Paketberechtigung ist separat zu prüfen. Auslieferung, Tag und GitHub-Release stehen aus.

---

# Flight Assist 0.5.45 · 31.12.2026

## Arbeitsstand

Aufbau auf dem veröffentlichten Quellstand 0.5.44. Energieverwaltung im bestehenden Panel, ein direkter Rückweg zum Flight Deck, Systemauswahl pro Schiff, getrennte lokale Sollwerte und optische Messwerte. Die Freigaben für Pip-Pad und SDK bleiben getrennt. Rückmeldung und Diagnose aus dem separaten Teststand D1 übernommen. Speed-Limit, Ports, Türschloss und Scanner überarbeitet. Einführung, Displays-Tour und Hilfe erweitert.

**Implementiert, lokal geprüft.** Windows und laufendes Spiel stehen zur Abnahme aus. Quellcode, GitHub-Workflow, getrenntes Testprofil und Setup bleiben im bisherigen Verfahren. Keine Änderung des CrewServers, keine Veröffentlichung. Die Anleitung steht in START_0.5.45.txt. Grenzen und offene Aufgaben finden sich in KNOWN_ISSUES.md und ROADMAP.md.

Hangar Assist verwendet standardmäßig 35 % der bisherigen Linienstärke. Der Wert gilt für die Darstellung. Geometrie, Erkennung, Ansagen und Bremsprofil bleiben erhalten.

---

# Flight Assist 0.5.44 · 30.12.2026

## Ship Commander

Aufbau auf 0.5.43. Implementiert als zusätzlicher Bereich der bestehenden Anzeige. Die verfügbaren Messdaten des geprüften Betrachters sind als unabhängiges begehbares Raster für 88 Varianten auf 190 Decks eingebettet. Alle bisherigen Außenmodelle, Ansichten, lokalen Stationsvorschläge, SDK-Sperren, Kopplungspfade und die Trennung von Mietserver und Ausfallhost bleiben erhalten. Siehe COMMANDER.md für Bedienung, Quellen, Datenumfang und Grenzen.

Die Crew ruft einen gemeinsamen Einsatz pro Raum über den vorhandenen Host ab. Der PC gibt Eingaben pro Sitzung frei. Der Host überprüft Sitzung, Revision, Rolle und Ziel. Nur manuell gespeicherte Besatzungsprofile überleben den Hostneustart. Die Geräte können keine Spielaktionen über diesen Kanal senden. Die Windows-Testfassung nutzt Desktop0544T1 mit Layoutübernahme aus 0.5.43. Die veröffentlichte Fassung arbeitet weiter im bisherigen Profil. Kein Push oder Servereingriff.

Status **Implementiert**, lokal automatisiert geprüft. Echte Bordinnenräume, die T80-Hardware, Windows-Laufzeit und mehrteilige Internet-Sitzung stehen zur Abnahme aus. Vor öffentlicher Verteilung die Bedingungen für die abgeleiteten Community-Daten klären. Arbeitsstand, Grenzen, Folgeaufgaben und Testergebnisse stehen in PROJECT_STATUS.md, KNOWN_ISSUES.md, ROADMAP.md und TEST_RESULTS.md.

---

# Flight Assist 0.5.43 · 30.12.2026

## Modellbibliothek und sechs zusätzliche Rubriken

Auf Basis von 0.5.42 wurden alle vorliegenden FleetYards-Außenmodelle mit den zugehörigen Lichtdaten in Flight Assist eingebettet. Die App bleibt eigenständig. Es werden nur statische Projektinhalte aus THE HUB Alpha 167 wiederverwendet. Quellhinweise stehen in NOTICE. Die lokalen Daten und Freigaben früherer Installationen bleiben im normalen Profil. Die Testkopie Desktop0543T1 hat eigene Zugänge. Monitorlayouts und ausgewählte Einstellungen können aus vorigen Profilen übernommen werden.

Die acht Einträge der unteren Leiste sind Flight, Missionen, Karte, Finder, Industrie, Kamera, Crew Planner und Mehr. Der bisherige Einstieg über Displays und die Seitensteuerung auf dem PC bleiben erhalten. Die Anzeigen nutzen die bestehende Kopplung. Der PC liefert ein einzelnes Modell nach Index. Die eingebetteten Kataloge enthalten keine verbundenen Spieler. Missionsdetails werden nur nach eigener Freigabe weitergegeben. Der Spielzustand und das betrachtete Galeriemodell bleiben getrennt.

Status **Implementiert**, lokal automatisiert geprüft. Eine Abnahme auf dem echten T80 und in Star Citizen steht aus. Die vier alten Modellformen bleiben Rückfalloption. Es gibt keine Übertragung einer Spielkamera. Alle neuen SDK-Anforderungen verlangen eine zweite Bestätigung. Keine Aktionsketten. Build, Installer, regulärer Profilpfad und Tray-Symbol bleiben erhalten. Der Crew-Link-Hauptserver ist weiterhin nicht installiert. Kein GitHub-Push, Tag oder Release.

---

# Flight Assist 0.5.42 · 30.12.2026

## Flight Deck vor der Servereinrichtung

Ausgangspunkt ist das unveränderte Quellpaket 0.5.41. Flight Deck ist eine zusätzliche Seite für Tablet, Handy und Monitor. Die bisherigen Kachelseiten, Profile, die vier Designs, das Tray-Symbol und der normale Profilpfad bleiben bestehen. Die getrennte Windows-Testkopie verwendet Desktop0542T1. Sie kann vorhandene Monitorlayouts aus älteren Profilen übernehmen. Gerätezugänge und Steuerrechte müssen im Testprofil neu vergeben werden.

Die Telemetrie wird in DisplayFeed gefiltert, Berechtigungen liegen in DisplayAccess und die manuelle Befehlsauswahl in Deck. Das eingebettete Panel enthält die neuen Instrumente und lokalen 3D-Modelle. DisplayFleet und der PC-Manager kennen flightdeck als Ziel. Die vorhandenen Pfade für Crew, Pips, Hangar und die Serverreserve bleiben erhalten. Keine direkte Verbindung zwischen Tablet und Mietserver.

Status **Implementiert**. Die automatisierten Prüfungen stehen in TEST_RESULTS.md. Die Abnahme am T80 und im Spiel ist noch offen. Das Vorbild dient als Gestaltungsvorlage. Originalmodelle und Spielwerte für einzelne geschädigte Bauteile sind nicht enthalten. Keine automatischen SDK-Aktionsketten. Kein Push, Tag, Release oder Servereingriff.

---

# Flight Assist 0.5.41 · 30.12.2026

Der Quellstand basiert auf dem unveränderten Paket 0.5.40. Keine Veröffentlichung und kein Eingriff am Mietserver. Abgenommenes Programmsymbol, Schiffs-Tray, reguläre Profilpfade, Installer und Deployment bleiben bestehen. Die Internetfunktion ist ein separater freiwilliger Datenweg. Kein externer Dienst, kein Drittanbieter-Konto, keine neue SDK-Aktion. Für den Ubuntu-Mietserver ist das Paket FlightAssist-0.5.41-CrewServer-Ubuntu.zip vorgesehen. CLARA und ihre Dateien bleiben unberührt.

## Crew Link einrichten

1. Im Hauptmenü **Crew Link** öffnen. Der Bereich ist freiwillig. Ohne Verbindung werden keine Crew-Werte übertragen. Die eigenständige Windows-Testversion hat ein eigenes Profil und übernimmt keine Gerätezugänge aus der Installation.
2. Mietserver als Hauptserver. FlightAssist-0.5.41-CrewServer-Ubuntu.zip vollständig entpacken. MIETSERVER.cmd unter Windows prüft über SSH zuerst nur Ubuntu, systemd und TCP 38441. Upload und Installation einzeln bestätigen. ANLEITUNG.md erklärt den manuellen Weg, den Port und die Wiederherstellung. Am PC den Rufnamen eintragen und „Zugang auf diesem PC merken“ wählen. Persönliche Leitungseinladung aus Leitung.txt einfügen, „Beitreten“ und Host-ID prüfen. Diesen Code nie an Mitspieler schicken. Für Gäste am verbundenen Hauptserver unter „Crew erstellen und Gäste einladen“ je eine Einladung erzeugen.
3. PC für Ausfälle vorbereiten. In einer eigenen Einrichtungsrunde am vorgesehenen PC „Crew erstellen und Gäste einladen“ öffnen. Einen eindeutigen Crewnamen, 2 bis 32 Plätze und TCP-Port wählen. „Host starten“ und alle Geräte einmal zusätzlich koppeln. Nach dem Speichern auf „Host stoppen“ klicken. Ein gespeicherter PC-Ersatzhost startet erst nach zwei Verbindungsfehlern des Hauptservers, wenn die Kombination wie in Schritt 6 gewählt wurde. Flight Assist muss auf dem PC laufen. Eine von außen erreichbare Adresse und ein erreichbarer Port sind erforderlich. Der automatische Ersatzstart fordert keine Routerfreigabe an.
4. **Einladen**. Am PC-Host unter „Netz prüfen“ die verfügbaren lokalen Adressen prüfen. Im LAN die erreichbare LAN-Adresse, über Internet die von außen erreichbare Adresse oder den DNS-Namen ohne URL und Port eintragen. IPv6 ohne Klammern angeben. Der Host muss erreichbar sein. Der Haken für NAT-PMP erlaubt am kompatiblen lokalen IPv4-Router eine befristete Freigabe. Unter Ubuntu mit öffentlicher IP nur den Crew-Port gezielt freigeben. „Einladung erstellen“ wählen und den Code privat an genau einen Gast geben. Zehn Minuten gültig. Ein Hostwechsel erfordert eine getrennte Kopplung.
5. **Beitreten**. Rufnamen eintragen, bei Bedarf Zugang merken, Code einfügen, Ziel und Host-ID prüfen und den Beitritt bestätigen. Gäste warten bis zu zwei Minuten auf die Leitung. Die Leitung bestätigt die Anfrage im Bereich Mitglieder. „Einmal zulassen“ gilt für die laufende Hostsitzung. „Dauerhaft vertrauen“ gilt auch nach dem Neustart. Die Gegenseite muss zum Wiederverwenden ihren Zugang ebenfalls merken. Ein Zugang gehört zum jeweiligen Profil. Bei einem neuen Profil zuerst den alten Zugang unter Mitglieder entfernen oder einen anderen Rufnamen verwenden.
6. Ausfallschutz. Auf jedem PC „Neu laden“, links unter Hauptserver den Mietserver wählen. Rechts unter Ausfallschutz wählt die Leitung „Dieser PC“, alle Gäste wählen den vorher gekoppelten Ersatz-PC. „Automatisch wiederverbinden“ einschalten und mit „Verbinden“ übernehmen. Sperre oder Zertifikatsfehler führen zu keinem Wechsel. Der Ersatz ist ein eigener Raum. Rechte, Notrufe, Antworten und Checklisten werden nicht zwischen Hosts übertragen. Die Teilnehmer können bei Netzproblemen vorübergehend in getrennten Räumen sein. Gemeinsam über „Verbinden“ zum Mietserver zurückkehren, danach auf dem PC der Leitung „Host stoppen“ wählen.
7. **Bei Programmstart**. Für einen gespeicherten externen Server „Beim Start anmelden“ ausdrücklich bestätigen. „Autostart aus“ beendet die automatische Anmeldung. Jede neue Programmsitzung beginnt mit ausgeschalteter Freigabe von Vitalwerten, Pilotendaten, Kanal und Zusatzanzeigen. „Lokal vergessen“ löscht den Zugang am PC. Die Leitung kann Geräte entfernen oder sperren. „Entfernen“ hebt auch eine Sperre auf. Bei verlorenen Zugangsdaten immer am Host widerrufen.
8. **Werte teilen**. Die Crew sieht Rufname, Rolle und gemeinsame Aktionen. Weitere Daten einzeln freigeben. Medic zeigt vorhandene Spielwerte. Für Flotte geben die Piloten ihre Schiffsdaten frei. Für automatische Zuordnung in der deutschen Spielversion müssen Pilot und Besatzung „Schiffskanal abgleichen“ wählen, den Bordcomputer aktivieren und vor Betreten des Schiffs die laufende Game.log auswählen. Nur ein eindeutig passender Pilot mit gleichem Kanal wird zugeordnet. Ein Kontakt im Spiel ohne Crew Link ist nicht sichtbar.
9. **Start und Hilfe**. Die Leitung vergibt Rollen, startet eine Bereitschaftsabfrage und ergänzt Aufgaben. Alle können antworten, Aufgaben abhaken und ihren Notruf senden oder aufheben. Unter „Warntöne“ nach ops.crew suchen. Crew-Meldungen verwenden die vorhandene Stimme und den Warnton-Designer. Automatische Hinweise sind Spielhinweise. Ein Crew-Notruf löst keine Spielaktion aus. Bei weniger als vollständigen Daten bleibt ein Strich.
10. **T80 und zweiter Monitor**. Auf dem PC „Crew auf eigenen Zusatzanzeigen“ aktivieren. Damit erhalten alle eigenen verbundenen Zusatzanzeigen die Crew-Ansicht. Bestehende Browser einmal neu laden, unten zu Crew wechseln. Die Unterseiten Übersicht, Medic, Flotte und Checkliste sind schreibgeschützt. „Eigene Werte“ bringt das ursprüngliche Layout zurück. Das kleine PC-Overlay mit der linken Maustaste bewegen, rechts schließen.
11. **Zuerst testen**. FlightAssist-0.5.41-Crew-Link.html im Browser öffnen. Diese Vorschau ist eine Simulation mit vier Mitgliedern, zwei Schiffen und einem Notruf. Für die Verbindung zwischen verschiedenen Internetanschlüssen einen echten Gast einladen. Keine Ports des Tablet-Servers, der Spieltelemetrie oder des Control Decks ins Internet öffnen.

## Technische Übergabe

Transport, Raum, Zugänge, Server und NAT-PMP liegen in src/CrewLink. src/OperationsCrew.cs enthält Telemetrie, Freigaben, Ansagen und die reduzierte Anzeige. Die Oberfläche sitzt in src/MainWindow.Crew.cs und src/Displays/Panel.html. Der eigenständige Dienst verwendet dasselbe Protokoll und denselben Host. Anleitung unter CrewServer/ANLEITUNG.md. Tests unter tests/CrewLinkTests.cs, CrewServer/Smoke.py und tools/DisplayCheck/crewlink.py. Der normale Build bleibt unverändert. Die Serverausgabe wird separat gebaut. Lokale Nachweise, Grenzen und ausstehende Praxisabnahme sind in TEST_RESULTS.md und KNOWN_ISSUES.md dokumentiert.

---

# Flight Assist 0.5.40 · 30.12.2026

## Begrüßung und Rückkehr einrichten

1. Oben „Ansagen aktiv“ einschalten. **Copilot → Begrüßung** öffnen, „Erste Begrüßung“ aktivieren, nur den Rufnamen eintragen und speichern. Für „Willkommen an Bord der Asgard, Commander Entrophie.“ die deutsche Sprache einstellen, Schiffsmodell aktivieren und Entrophie eintragen. Im Privatmodus entfallen beide Namen.
2. „Begrüßung vorhören“ nutzt ohne erkannten Sitz die Asgard. Die Hörprobe ändert den Besuchsverlauf nicht. Auch die siebte der acht Hörproben übernimmt den Rufnamen. Im Voice Studio sind welcome.first und welcome.return einzeln auswählbar. Bei einer Abweichung die eigene Lautschrift und die Textvorlage im Voice Studio prüfen. Ohne eSpeak NG buchstabiert Piper unbekannte lateinische Rufnamen.
3. Für eine frühe Ansage „Schon beim Beitritt zum Schiffskanal begrüßen“ aktivieren. Direkt daneben „Game.log wählen“ anklicken und die laufende Datei der aktiven Star-Citizen-Installation wählen. Der Bordcomputer muss aktiviert bleiben. Der Leser beginnt am Dateiende. Ein bereits vor dem Start erfolgter Beitritt löst keine nachträgliche Ansage aus.
4. Eine neue deutsche HUD-Meldung zum Beitritt in einen erkannten Schiffskanal kann die Begrüßung bereits vor dem Pilotensitz auslösen. Ohne passenden Kanal genügt weiterhin der Wechsel von zu Fuß oder EVA zum bestätigten Pilotensitz. Die Automatik wiederholt den Gruß beim anschließenden Hinsetzen nicht.
5. „Kurze Rückkehransage“ optional aktivieren und z. B. fünf Minuten wählen. Für den Kanal gilt die Zeit zwischen Verlassen und erneutem Beitritt. Bei der Sitzautomatik zählt die Zeit außerhalb des Sitzes. Bei kürzerer Pause bleibt es still. Ein späterer Besuch desselben Modells erhält höchstens „Willkommen zurück.“
6. Bleibt es still, Status unter der Begrüßung prüfen. Zusätzlich unter Warntöne die Ausgabe für Begrüßung und Rückkehr, den adaptiven Copiloten und das aktive Profil kontrollieren. Wichtige Warnungen haben Vorrang.

## Crew am Tablet

Unten zu **Crew** wischen. Die Anzeige zeigt deine eigenen Werte. Die Sitzrolle, der Puls und die Körpertemperatur stehen bei verfügbarem Signal oben. Gesundheit, Sauerstoff, Wasser und Nahrung erscheinen im Standardlayout. Selbst erstellte Layouts bleiben erhalten. Striche bedeuten fehlende oder unplausible Werte. Wenn noch der alte Tab geöffnet ist, lade ihn einmal neu. Das mitgelieferte SDK liefert keine Liste der Party-Mitglieder und keine Vitalwerte anderer Spieler.

## Übergabe

Status implementiert und lokal geprüft. Das Windows-Spiel mit dem tatsächlichen Gerät ist noch abzunehmen. Die bestehende Infrastruktur für Deployment, HTTPS, Kopplung und Ordnerwahl bleibt erhalten. Der neue Testprofilname lautet FlightAssist-Desktop0540T1.

OperationsShipChannel.cs verarbeitet ausschließlich neue deutsche HUD-Meldungen aus der lokalen Game.log. OperationsGreetings.cs vereinigt die Auslöser. Aus der Kanalbezeichnung wird nur ein Katalogmodell übernommen. Der Besitzer ist weder ein Rufname noch ein Nachweis einer Besatzung. Die Ansage verwendet die konfigurierte Stimme. Personenbezogene TTS-Ausgabe bleibt temporär. Das lokale Feld „Letzte Ansage“ kann den Rufnamen anzeigen. Beim Aktivieren des Privatmodus wird er ausgeblendet. Im Audio-Protokoll bleibt die Standardfassung anonym.

Der Browser erhält ausschließlich freigegebene Einzelwerte. Die eigene Rolle und die eigenen Vitalwerte sind keine Party-Schnittstelle. Nächste Schritte und offene Prüfungen stehen in ROADMAP.md und TEST_RESULTS.md.

---

# Flight Assist 0.5.39 · 30.12.2026

## Nach einer Pause ohne QR-Code zurück ins Cockpit

Unter **Displays → Tablet und Handy** die bisherige private PC-Adresse wählen. Das Heimnetz starten und bei einem Update die geöffnete Seite am Tablet einmal neu laden. Die reguläre Installation nutzt weiterhin das vorhandene Profil. Bei gültiger Kopplung genügt die normale HTTPS-Adresse als Lesezeichen. Einen QR-Code brauchst du nur zum Koppeln.

| Einstellung | Wirkung |
| --- | --- |
| Heimnetz bei Programmstart automatisch starten | Gilt für den PC. Flight Assist wartet auf die ausgewählte private IP, auch wenn WLAN erst später bereit ist. |
| Vertrauenswürdiges Gerät merken | Auf eigenen Geräten aktivieren. Der Browser erneuert die bestehende Kopplung bei Nutzung. |
| Automatisch wiederverbinden | Ein offener Tab verbindet sich nach einem Ausfall wieder. Mit gemerktem Gerät auch nach einem bewussten Heimnetz-Stopp. |
| Control Deck merken | Erlaubt nach dem Start wieder manuelle SDK-Eingaben auf diesem Gerät. |
| Pips dauerhaft erlauben | Erlaubt getrennt davon manuelle Pip-Tasten unter Energie → Spiel. |
| Letzte Ansicht wiederherstellen | Öffnet die eigene Seite und bei gemerkten Geräten auch die zuletzt gewählte Spielansicht. Automatik und PC-Zuweisungen haben Vorrang. |

Beide Steuerrechte sind anfangs aus. Für temporäre Freigaben genügen „Steuerung“ und „Pips im Spiel“. Ein abgewähltes Recht erlischt sofort. „Alle sperren“ entfernt auch gespeicherte Steuerrechte. „Zugriff entziehen“ entfernt die Kopplung dieses Geräts. Neue Kopplungen übernehmen keine Steuerrechte. Wer das Tablet in die Hand bekommt, kann die dort freigegebenen Funktionen nutzen.

**Schnelltest** · Auf dem Tablet manuell eine Seite wählen. Flight Assist beenden, neu starten und den Tab auf dem Tablet wieder in den Vordergrund holen. Die Verbindung soll ohne erneutes Scannen zurückkehren. Bei geschlossenem Browser das Lesezeichen öffnen. Für eine eigene Schrittfolge unter Hilfe die Displays-Tour öffnen und „Heimnetz merken“ wählen.

**Begrüßung und Crew** · Copilot → Begrüßung öffnet direkt die Einstellungen im Voice Studio. „Entrophie“ als Rufnamen eintragen und die Ansage vorhören. Auf dem Zusatzdisplay unten seitlich zur Seite Crew wischen. Dort stehen deine eigenen Vitalwerte und bei bekannter Sitzrolle oben Pilot, Schütze oder Crew.

## Stand und Übergabe

Alle sechs Funktionen sind implementiert und lokal geprüft. Die Abnahme mit Windows, Spiel und T80 steht aus. Die Schalter pro Gerät liegen bei der bestehenden Kopplung in Displays/devices.json. Der Autostart bleibt in Displays/settings.json. Keine Steuerrechte aus dem Browser oder aus Displayprofilen einlesen. Nur die beiden explizit gespeicherten Freigaben eines vertrauenswürdigen Geräts beim Start wieder anwenden. Keine Bestätigung, Taste oder Befehlsfolge wiederholen.

DisplayStartup wartet im Abstand von fünf Sekunden auf dieselbe private IP. MainWindow.DisplayMemory verbindet den Start mit den Geräteschaltern. DisplayAccess speichert Änderungen vor dem Aktivieren. DisplayServer sendet Einstellungen über den vorhandenen Ereignisstrom. Panel.html trennt Wiederverbindung, Pause und Widerruf. Die portable Ausgabe nutzt FlightAssist-Desktop0539T1. Reguläres Windows-Profil, Installationsort, HTTPS-Identität und Deploymentprüfung bleiben erhalten.

Die Tests stehen in TEST_RESULTS.md. Als Nächstes auf Windows das Update mit bestehender Kopplung und einem zunächst getrennten Netz prüfen. Es wurde kein GitHub-Release erstellt.

---

# Flight Assist 0.5.38 · 30.12.2026

Im Windows-Lauf für v0.5.37 brach die Prüfung beim erneuten Export des RSA-Schlüssels in DisplayIdentity.cs ab. Der direkte PKCS#8-Export in ServerIdentity wurde entfernt. Die Prüfung des vorhandenen PFX-Pakets ermittelt die öffentliche Stamm- und Serveridentität. Nach dem Schließen des Prüfvorgangs lädt der Displayserver das ursprüngliche Paket unter Windows mit UserKeySet. Der Server darf nur mit dem zuvor geprüften Zertifikat und vorhandenem privatem Schlüssel starten. Keine Änderung des Speicherformats oder der Tablet-Dateien. Die Überprüfung von IP, Vertrauenskette und Kopplung bleibt aktiv.

Die konkrete Exportoperation aus 0.5.37 ist entfernt. Der frühere TLS-Abbruch aus 0.5.36 bleibt bis zum echten Windows-Lauf offen. Die lokale Prüfung verwendet Linux und PowerShell 7. Der Windows-Schlüsselspeicher, cmd.exe, das interaktive Setup und eine echte Veröffentlichung konnten hier nicht ausgeführt werden.

## Veröffentlichen

1. Im bestehenden Projektordner auf main die Änderungen prüfen und committen. Eine vorhandene v0.5.36 oder v0.5.37 stehen lassen. Die LF/CRLF-Hinweise betreffen die Zeilenenden.
2. DEPLOY.cmd starten und die Veröffentlichung bestätigen. Das Skript pusht zunächst main. Das Fenster offen lassen. Die vorhandene GitHub CLI muss am Repository angemeldet sein und die Actions-Läufe lesen können.
3. Das Skript wartet auf den Windows-Workflow build.yml für den gepushten Commit. Nur bei erfolgreichem Abschluss und weiterhin übereinstimmendem main wird der geprüfte Commit mit v0.5.38 markiert. Der anschließende Lauf für den Tag erstellt das Release. Erst nach dessen Erfolg ist das Update verfügbar.
4. Bei einem fehlgeschlagenen main-Lauf entsteht kein neuer Tag. Unter Actions den roten Schritt prüfen, korrigieren, committen und DEPLOY.cmd erneut starten. Bei abgebrochener Abfrage nach Prüfung der gh-Anmeldung oder bei Zeitüberschreitung kann das Skript für denselben erfolgreichen main-Commit erneut gestartet werden, solange kein Tag existiert. Nach 18 Abfragen ohne passenden Lauf oder spätestens etwa 20 Minuten endet der Wartevorgang.
5. Die Auswahl des Zielordners bleibt im manuell gestarteten Installer verfügbar. Automatische Updates verwenden den registrierten Installationsort.

Der Quellstand basiert auf 0.5.37. Das reguläre Profil und die Installer-ID bleiben erhalten. Getrenntes Testprofil Desktop0538T1. Keine Änderungen am Spielzugriff, den Warntönen oder der Hangarführung.

---

# Flight Assist 0.5.37 · 30.12.2026

Der GitHub-Lauf #34 für v0.5.36 endete in DisplayIdentityTests beim ersten lokalen HTTPS-Abruf mit einem unerwarteten Verbindungsende. Der Auslöser auf dem Server ist aus dem Clientprotokoll allein nicht feststellbar. Die neue Fassung trennt das temporäre Prüfen des Zertifikatspakets vom Serverschlüssel. Kestrel erhält eine eigene Kopie des Serverzertifikats mit Schlüssel. Windows lädt diese im Benutzerkontext. Die Zertifikatskette, Adressprüfung und Kopplung bleiben aktiv.

Beim manuellen Setup den Zielordner über Durchsuchen auswählen, zum Beispiel D:\Spiele\Flight Assist. Bei erneuter Installation wird der bisherige Ordner vorgeschlagen. Automatische Updates verwenden den registrierten Installationsort. Das Benutzerprofil bleibt unter %LOCALAPPDATA%\CLIN\FlightAssist. Ein anderer Zielordner verschiebt keine alten Programmdateien.

1.344 .NET-Prüfungen unter Linux bestanden, einschließlich erneutem Import, Freigabe einer weiteren Kopie, Signaturprüfung beider Schlüssel und echtem HTTPS-Aufruf mit eigener Vertrauenskette. Reguläres Windows-x64-Paket mit .NET 8 erstellt. Version, Ordneroptionen und Updateparameter statisch geprüft. Der Windows-Runner, die Installer-Oberfläche und die Veröffentlichung sind noch offen. Bestehenden Tag v0.5.36 unverändert lassen. Für den korrigierten Stand v0.5.37 verwenden.

---

# Flight Assist 0.5.36 · 30.12.2026

## Aktuelle Übergabe

Basis ist das geprüfte Quellarchiv 0.5.35. Der Flight Assist bleibt eigenständig. Das reguläre Profil und die bestehende GitHub-, Build-, Installer- und Deployment-Struktur bleiben erhalten. Beim Testprofil Desktop0536T1 werden ausgewählte Einstellungen und Monitorlayouts aus den Vorgängern übernommen. Kopplung, Berechtigungen und Serveridentität bleiben getrennt. Es erfolgte keine Veröffentlichung.

Implementiert sind eine zweite Kontrastprüfung, die optionale passive Landeansicht, die Aufsetztendenz und ein eigener Android-Export mit Dateivergleich. Die PC-Hilfe, Kurzhilfe auf dem Gerät und beide Touren wurden aktualisiert. Der tatsächliche Live-Anflug mit der Galaxy, die Windows-Darstellung und die Zertifikatsannahme am T80 stehen zur Abnahme aus. Vor weiteren Änderungen TEST_RESULTS.md und KNOWN_ISSUES.md beachten.

## Vergleich mit StarCut System

Das bereitgestellte Video benennt im Abspann ab etwa 00:57 die Landehilfe als Vorschau auf Version 1.0. Das bereitgestellte Windows-Archiv ist 0.9.8-alpha. Die statische Prüfung der gebündelten Weboberfläche und der Programmstruktur zeigt, dass die Landeansicht auf Fahrwerk, Radarhöhe, Geschwindigkeit und Vertikaltempo reagiert. In follow.js liegt die Schwelle für den langsamen Sinkflug bei 600 m, 120 m/s und −2 m/s. Die Landebewertung und Instrumente nutzen weitere Telemetrie. Der Textleser verarbeitet unter anderem Bergbauanzeigen. Eine automatische Erkennung der Hangarschrift wie im Video ließ sich in dieser Version nicht belegen.

Flight Assist setzt das Umschalten eigenständig und optional um. Eine kurze Bestätigung des Sinkflugs vermeidet einzelne Ausreißer. Die Vorschau folgt der vorhandenen Flugbuchbewertung. Die optische Führung nutzt die eigene Fensteraufnahme und den erweiterten Schriftvergleich. Die Referenz wurde nicht ausgeführt. Fremdcode, Videodaten, Cockpitbilder und StarCut-Programmdateien sind in den Paketen nicht enthalten.

## Hangar im Cockpit

1. Im Bereich **Hangar Assist** die Schalter **Hangar Assist aktiv**, **Cockpit-Overlay** und **Hangar automatisch verfolgen** aktivieren. Einstellungen speichern. Widgets einschalten, das Vorschaufenster schließen und Star Citizen in den Vordergrund holen. Bei verbundener Telemetrie im Pilotensitz abheben.
2. Hangar anfordern und die Beschriftung HANGAR im Blick halten. Beim ersten Erfassen prüft die App drei verschiedene Bilder. Sie sucht auch nach schwachen grünen, blauen und hellen Markern. Bei „Mehrere mögliche Ziele“ die Sicht auf den eigenen Marker eingrenzen. Ohne lesbares Ziel erscheint keine optische Peilung. Die Zuordnung zum Spieler, das Tor und die freie Bahn selbst prüfen.
3. **Landeansicht nach Flugdaten** bei Bedarf zusätzlich einschalten und speichern. Die Ansicht öffnet beim Ausfahren des Fahrwerks im Flug, auch ohne Radarhöhe. Alternativ mindestens 0,7 s mit mehr als 2 m/s unter 600 m Radarhöhe sinken, bei weniger als 120 m/s Gesamtgeschwindigkeit. Ohne ausgefahrenes Fahrwerk bleibt die Anzeige nach Ende des Sinkflugs noch bis zu sieben Sekunden. Einfahren, Steigflug über 5 m/s, Landung und „Anflug beenden“ beenden die passive Ansicht. Eine laufende Zielführung hat Vorrang.
4. Zum Anzeigen auf dem Tablet am PC **Auf Displays umschalten** und am Gerät **Hangar Assist automatisch** aktivieren. Bei sinkendem Schiff unter 150 m Radarhöhe zeigt die Aufsetztendenz, wie das Flugbuch eine Landung mit dem aktuellen Tempo einstufen würde. Sanft bedeutet maximal 2 m/s abwärts und 5 m/s horizontal. Ab 6 m/s abwärts gilt der Wert als hart. Der Hinweis entfällt bei unplausiblen Werten. Die Radarhöhe liefert keine Entfernung zum Tor.
5. „Anflug beenden“ pausiert auch die optische Automatik. Über „Automatik fortsetzen“ erneut aktivieren. Das Testprofil hat eigene Berechtigungen. Die optische Erkennung arbeitet nur lokal im aktiven Spielfenster.

## Android-Tablet, etwa T80 · Browser meldet „Nicht sicher“

Die genaue Ursache am Gerät ist offen. Der Standardserver verwendet ein selbst signiertes Zertifikat. Bei einer Warnung keine Zugangsdaten eingeben, keine Ausnahmen bestätigen und die Kopplung abbrechen. Die Einrichtung ist optional. Sie erfordert keine zusätzliche App. Ein selbst installiertes Stammzertifikat kann geräteweit Vertrauen erhalten.

1. Im privaten Heimnetz unter **Displays → Tablet und Handy** das Heimnetz stoppen und die private IPv4-Adresse des PCs auswählen. Unter **Android und iPad · Browser meldet „Nicht sicher“** die Schaltfläche **Android-Zertifikat speichern …** wählen. Über die Displays-Tour ist „Android-Zertifikat“ direkt erreichbar.
2. Ausschließlich die eigene öffentliche .crt-Datei per USB auf das Tablet kopieren. Vor der Installation den vollständigen SHA-256-Fingerabdruck des Stammzertifikats mit dem PC vergleichen. Zeigt das Tablet ihn nicht an, die übertragene Datei in einen anderen Ordner des PCs zurückkopieren und bei gestopptem Heimnetz **Datei prüfen …** wählen. Die zurückkopierte Datei auswählen. Bei einer Abweichung oder fehlender Prüfung abbrechen.
3. In den Android-Einstellungen nach „Zertifikat installieren“ suchen. Je nach Gerät führt „Verschlüsselung und Anmeldedaten“ zum Punkt „CA-Zertifikat“. Nur die geprüfte Datei installieren, wenn du dem eigenen PC vertraust. Eine Geräteverwaltung kann die Installation verhindern.
4. Am PC **Heimnetz starten**. Alten Browser-Tab schließen. Die dort angezeigte HTTPS-Adresse mit derselben IP und demselben Port öffnen. Erst ohne Warnung mit einem frischen QR-Code koppeln. Die Spielpassphrase bleibt am PC. Bei anhaltender Warnung Browsername, Fehlercode, Systemzeit, Adresse und das aktive Windows-Profil prüfen. Keinen QR-Code weitergeben.
5. Bei IP- oder Profilwechsel die Zuordnung erneut prüfen. Zum Entfernen bei gestopptem Heimnetz „Standardzertifikat verwenden“ wählen und auf dem Tablet unter den vertrauenswürdigen Anmeldedaten des Nutzers nur den passenden Flight-Assist-Eintrag entfernen. Die iPad-Option bleibt separat verfügbar.

Android-Menüs können abweichen. Hinweise des Herstellers beachten. [Google-Hilfe zu Zertifikaten](https://support.google.com/pixelphone/answer/2844832?hl=de).

---

# Flight Assist 0.5.35 · 30.12.2026

## Aktuelle Übergabe

Basis ist das geprüfte Quellarchiv 0.5.34. Zwei Cockpitbilder zeigen den blauen XL-Hangarmarker. Die bisherige Automatik ließ einen der beiden Treffer aus. Gewünscht ist die Wortsuche unabhängig vom Namen. Zusätzlich zeigt Safari „Nicht sicher“ in der Adressleiste. 0.5.35 enthält eine ergänzende Worterkennung und die optionale lokale Zertifikatseinrichtung.

OperationsAutoHangar.cs sucht HANGAR in kompakten HUD-Zeilen und wertet die Position der Markierung darunter aus. Die alten Erkennungswege bleiben erhalten. Die manuelle WebView2-Vorschau behält ihren eigenen Detektor. DisplayIdentity.cs erstellt eine lokale Einmal-Ausstelleridentität. MainWindow.DisplayTrust.cs verwaltet den öffentlichen Export und die Rückkehr zum Standard für die gewählte IP. Die Tests stehen in TEST_RESULTS.md. Die Abnahme mit Windows, Spiel und Safari steht aus.

Pip-Anzeige, Steuerfreigaben, Geräteverwaltung und Telemetrie bleiben erhalten. Testprofil Desktop0535T1 ist getrennt von älteren Profilen. Es importiert keine Zertifikate oder Kopplungen. Release-Infrastruktur und Tray-Symbol bleiben erhalten. Kein Push, Tag oder Release.

## Hangar im Cockpit finden

1. Unter Hangar Assist die Optionen „Hangar Assist aktiv“, „Cockpit-Overlay“ und „Hangar automatisch verfolgen“ einschalten und speichern. Die Widgets einschalten. Das Vorschaufenster geschlossen lassen.
2. Ins Spiel wechseln, abheben und den Hangar anfordern. Den zugeteilten Marker in Sicht bringen. Die Automatik sucht im aktiven Spielfenster nach dem Wort HANGAR. Auch blaue XL-Marker werden unterstützt. Die Erkennung braucht keinen Spielernamen. Ein weiteres Zeichen oder eine zweite Zeile unter heller Schrift hilft ihr, den Marker von anderen Texten zu unterscheiden.
3. Nach drei bestätigenden Bildern erscheint die Führung. Bei Verlust oder ähnlich starken getrennten Treffern pausiert die Richtung. Der Text der Freigabemeldung ist kein Ziel. Prüfe Zuweisung und Tor weiterhin selbst. Die App hat keinen Nachweis über den Besitzer eines Markers.

## Safari zeigt „Nicht sicher“

Die Standardverbindung verwendet ein selbst signiertes Zertifikat. Bei einer Warnung keine Zugangsdaten eingeben und die Kopplung abbrechen. Die Spielpassphrase bleibt immer auf dem PC. Prüfe, ob die HTTPS-Adresse einschließlich IP und Port 2943 exakt der PC-Anzeige entspricht.

1. Im eigenen privaten Heimnetz am PC unter Displays → Tablet und Handy das Heimnetz stoppen. Die passende private IPv4-Adresse auswählen. „iPad · Safari meldet ‚Nicht sicher‘“ aufklappen. „iPad-Zertifikat speichern …“ wählen. Es entsteht eine öffentliche .cer-Datei für diese IP und dieses Profil. Falls der PC per DHCP wechselnde Adressen bekommt, hilft eine feste Zuordnung im Router.
2. „Heimnetz starten“ anklicken. Beim Stammzertifikat stehen der eindeutige Name und der SHA-256-Fingerabdruck in zwei Zeilen. Der daneben stehende Serverfingerabdruck gehört zu einem anderen Zertifikat.
3. Nur die selbst erzeugte .cer-Datei über einen vertrauenswürdigen Weg auf dein iPad übertragen und öffnen. Das Profil in den Einstellungen unter „Profil geladen“ prüfen. Namen und alle 64 Stellen des SHA-256-Fingerabdrucks in den Zertifikatdetails mit dem Stammzertifikat am PC vergleichen. Trennzeichen beim Abgleich ignorieren. Bei Abweichung oder wenn der Abgleich nicht möglich ist, auf keinen Fall vertrauen. Fremde Profile und unbekannte Dateien ablehnen.
4. Nur das geprüfte Zertifikat installieren. Für das aktive SSL-Vertrauen auf dem iPad „Einstellungen → Allgemein → Info → Zertifikatsvertrauenseinstellungen“ öffnen. Nur den überprüften Flight-Assist-Eintrag aktivieren. Diese Vertrauensentscheidung wirkt auf das gesamte Gerät. Sie ist optional und betrifft alle Apps, die den Systemspeicher verwenden.
5. Alte Safari-Seite schließen und die am PC angezeigte HTTPS-Adresse neu öffnen. Besteht die Warnung weiter, nicht fortfahren. IP, Windows-Profil, Zertifikatsnamen, Gültigkeit sowie Datum und Uhrzeit prüfen. Wenn eine neue Kopplung erforderlich ist, „Gerät koppeln“ am PC wählen und den frischen QR-Code scannen. Der QR-Code gilt zwei Minuten. Den Zugriff auf Steuerung und Pips weiterhin getrennt vergeben.

Zum Entfernen auf dem PC das Heimnetz stoppen und „Standardzertifikat verwenden“ wählen. Auf dem iPad unter „Allgemein → VPN und Geräteverwaltung“ das zugehörige alte Profil entfernen. Das Zurückstellen am PC allein entzieht dem Zertifikat auf dem Tablet kein Vertrauen. Bei Ablauf, neuer IP oder einem anderen Testprofil die Einrichtung mit einem neuen Zertifikat wiederholen. Erneutes Speichern bei gleicher IP im selben Profil exportiert das bestehende Stammzertifikat nochmals.

---

# Flight Assist 0.5.34 · 30.12.2026

## Aktuelle Übergabe

Basis ist das geprüfte Quellarchiv 0.5.33. Benni möchte die Verteilung der Energie-Pips direkt aus dem Spielbild auf dem Tablet sehen. Die Funktion ist in 0.5.34 experimentell implementiert. Die optische Zahl wird unabhängig von den Tasten und vom lokalen Plan ermittelt. Frühere Hinweise zur fehlenden Lesemöglichkeit gelten weiter für die SDK-Telemetrie.

- OperationsPipVision.cs misst die Höhe der blauen Stapel über drei hellen Symbolen. Es gelten die kalibrierte Position, die feste Reihenfolge und der Abstand der Grundeinheiten. Einzelne Werte benötigen drei übereinstimmende Bilder. Fehlende Messungen löschen den betroffenen Wert.
- WindowHangarSource.cs verarbeitet bei automatischer Hangarsuche dasselbe BGRA-Bild. Andernfalls läuft eine eigene Fensteraufnahme ohne Hangarsuche. MainWindow.PipVision.cs verwaltet die Sitzungsoption, den Vordergrund, die Kontrollen und die lokale Kalibrierung je Schiffsklasse. Keine Speicherung der Livebilder.
- DisplayFeed überträgt den Status und maximal drei Zahlen an die verbundenen Anzeigen. Panel.html trennt die Anzeige von den Schaltrechten. Windows-Kürzel, SDK-Einzelaktionen, bestehende Daten, Tray-Symbol, Build- und Deploymentwege bleiben erhalten.
- Status, Testgrenzen und nächste Schritte stehen in PROJECT_STATUS.md, TEST_RESULTS.md und ROADMAP.md. Keine Windows-Liveabnahme, kein Push, Tag oder Release. Testprofil Desktop0534T1 mit getrennter Gerätekopplung.

## Pips aus der Energieverwaltung ablesen

1. Testpaket komplett in einen neuen Ordner entpacken, alte Instanz im Tray schließen und FlightAssist.exe starten. Telemetrie verbinden und das Tablet unter Displays über das private Heimnetz erneut koppeln. Für die optische Anzeige reicht die normale Telemetrie mit aktiver Fensteraufnahme.
2. Unter Displays → Control Deck · SDK und Pip-Pad den Haken „Pips vom MFD lesen“ setzen. Das gilt für die laufende Sitzung und alle verbundenen Anzeigen. Die gesonderte Eingabefreigabe „Pips im Spiel“ kann ausgeschaltet bleiben.
3. Im Pilotensitz die Energieverwaltung auf dem Cockpitdisplay (MFD) zeigen. Waffen, Triebwerke und Schilde müssen in dieser Reihenfolge nebeneinander stehen. Menü schließen und das Spielfenster im Vordergrund lassen. Die Erkennung arbeitet auch bei abgestelltem Schiff mit aktiver Pilotentelemetrie und ausgeschaltetem Hangar Assist.
4. Auf Tablet oder Handy Energie → Spiel wählen. In der Mitte stehen die optisch geschätzten Werte mit der Kennzeichnung MFD. Die Zeilenfolge auf dem Tablet ist Waffen, Schilde, Triebwerke. Ein Strich steht für einen unbekannten Wert. Dunkle Balken, ein anderes MFD oder eine unterbrochene Aufnahme können diese Anzeige auslösen.
5. Die Standardansicht passt zum bereitgestellten Cockpitbild im Format 1568 × 650 mit dem MFD links unten. Bei abweichendem Format, Blickwinkel oder Layout das MFD für das Schiff kalibrieren. Die Messung kann irren. Insbesondere breite Mindestblöcke bei den Schilden im Spiel prüfen.

## MFD für ein anderes Schiff kalibrieren

- Ein vollständiges, unbeschnittenes Spielbild als PNG, JPG oder BMP verwenden. Alle drei Säulen müssen blau gefüllt sein, möglichst über mehrere Stufen. Zusätzliche Monitore und Fensterrahmen ausschließen.
- Zuerst im Pilotensitz verbinden. Unter Displays das angezeigte Schiffsmodell prüfen und „MFD kalibrieren …“ auswählen. Die Datei wird nur lokal geöffnet. Mit 3× vergrößern und zum MFD scrollen.
- Auf die Mitte der drei weißen Symbole unter den Balken klicken. Zuerst Waffen, dann Triebwerke, zuletzt Schilde. Die drei Referenzwerte prüfen und bei Bedarf berichtigen. Ein Block mit doppelter Höhe wird als zwei normale Einheiten ausgewertet. Das Modell setzt gleich hohe Grundeinheiten voraus.
- „Für Schiff speichern“ prüft die Messung erneut. Nur wenn das Bild mit der Kalibrierung reproduzierbar ist, werden die Symbole und Maße als relative Koordinaten für diese Schiffsklasse gespeichert. „Standardansicht“ setzt die Zuordnung zurück.
- Die Messung schickt keine Eingaben. Die bisherigen Plus- und Minustasten erfordern weiterhin eine eigene PC-Freigabe. Der Plan bleibt unabhängig. Die HTML-Vorschau enthält ausschließlich simulierte Zahlen.

---

# Flight Assist 0.5.33 · 30.12.2026

Basis ist das geprüfte Archiv 0.5.32. Benni wünscht die manuelle Einstellung im laufenden Spiel am Tablet oder Handy ohne Zusatzsoftware. 0.5.33 trennt dafür auf der gekoppelten Energie-Seite Spiel und Plan. Die Freigabe „Pips im Spiel“ ist geräte- und sitzungsbezogen und unabhängig von den 17 SDK-Schaltern. Kein vJoy, Treiber oder externer Dienst.

Gegenüber dem zuvor ausschließlich SDK-basierten Eingabekonzept gibt es für die sechs manuellen Pip-Tasten eine eng begrenzte Windows-Ausgabe über SendInput. Es sind softwareerzeugte Tastendrücke und keine Hardware-HID-Ereignisse. Windows und Spiel können sie ignorieren. Es liegt keine spezifische CIG-Bestätigung für diese Ausgabe vor. Keine Makros, automatischen Aktionsketten, Hintergrundsteuerung, Spielprozesszugriffe, Hooks oder Eingabeumgehung. Im Zweifel die Freigabe deaktiviert lassen.

PipPad.cs verarbeitet sechs feste Schaltflächen, kurzlebige Einmalberechtigungen und die Zuordnung zu den Tastenkürzeln. Die App prüft Rechte, aktuelle Pilotendaten und das Vordergrundfenster. DisplayServer und Panel.html nutzen die vorhandene lokale HTTPS-Verbindung. Der bisherige Plan, der SDK-Weg, der Designer und die Hangarverfolgung bleiben erhalten. Die Kopplung des separaten Testprofils wird nicht aus dem Vorgänger importiert.

Implementiert und unter Linux bis zur simulierten Windows-Ausgabe geprüft. Live-Abnahme an Windows und Star Citizen steht aus. Details siehe START_0.5.33.txt. Kein Push, Tag oder Release.

---

# Flight Assist 0.5.32 · 30.12.2026

Auf Basis des geprüften Quellarchivs 0.5.31 wurde der Fehler aus dem deutschen Cockpitbild unter 0.5.32 korrigiert. Das Overlay war sichtbar, der Anflug hatte jedoch kein Ziel. Der Zustand der automatischen Aufnahme war im Bild nicht erkennbar. Der bisherige Farb- und Wortfilter konnte diese Beschriftung im Replay nicht erfassen.

OperationsAutoHangar.cs ergänzt die native Erkennung um die helle zweizeilige Variante mit HANGAR VON. Keine Auswertung des Namens. MainWindow.Hangar.cs unterscheidet im laufenden Anflug die automatische Suche von der manuellen Zielwahl. Die manuelle WebView-Vorschau behält ihren bisherigen Filter. Der neue Test tools/DisplayCheck/german_tracking.py nimmt das Referenzbild optional entgegen. Es ist nicht im Paket.

Status implementiert und offline geprüft. Windows-Liveabnahme offen. 0.5.32 ist ein gezieltes Hangar-Update. Die vorgeschlagenen zusätzlichen Control-Deck-Seiten sind nicht Teil dieses Stands. Die vom Nutzer kopierten 191 SDK-Aktionen enthalten keine bestätigten Energie-Einzelschritte. Build, Installer, Deployment und Hauptzweig bleiben erhalten. Keine Veröffentlichung.

---

# Flight Assist 0.5.31 · 29.12.2026

Basis ist der geprüfte Stand 0.5.30. Benni hat das optionale Control Deck, die Gerätefreigaben und die segmentierte Energieansicht angenommen. Dieses Update ergänzt nach ausdrücklicher Freigabe am PC einzelne manuelle SDK-Befehle. Die bisherige Beschränkung auf reine Anzeige bleibt der Standard. Makros, automatische Aktionsketten, Tastatursimulation und Spielzugriffe außerhalb des SDK für diese Befehle bleiben ausgeschlossen. Die Hangarautomatik löst keine Spielaktion aus.

Deck.cs prüft lokale Schalter und Einmaltickets, Telemetry.Deck.cs verwendet den vorhandenen lokalen gRPC-Kanal. MainWindow.Deck.cs verwaltet Rechte, Diagnose und optionale Joystickzuordnungen. Panel.html, DisplayFleet und DisplayServer ergänzen den bestehenden Designer. Das Testprofil Desktop0531T1 übernimmt ausgewählte Einstellungen und Monitorlayouts aus 0530T1. Gerätefreigaben sind flüchtig. Kein Hub und kein GitHub-Push, Tag oder Release.

Implementiert und im Testaufbau geprüft. Die Live-Abnahme steht aus. Die reale Verteilung von Pips ist mangels bestätigter SDK-Aktionen weiter blockiert. Nächster Schritt ist der Abgleich der SDK-Liste vom Spiel-PC. START_0.5.31.txt beschreibt die Bedienung. Ältere Kapitel dokumentieren den jeweiligen historischen Stand.

---

# Flight Assist 0.5.30 · 29.12.2026

Basis ist das überprüfte Quellarchiv 0.5.29. Nutzer bestätigt die Sichtbarkeit des Overlay-Tests aus 0.5.29. Neue Anforderung ist die dauerhafte automatische Verfolgung ohne erneute Auswahl des Spielfensters. Windows-Testprofil %LOCALAPPDATA%\CLIN\FlightAssist-Desktop0530T1. Ausgewählte Einstellungen und Monitorlayouts berücksichtigen das Vorgängerprofil. Der neue Schalter AutoTrack ist in alten Profilen aus. Der ATC-Schalter bleibt unabhängig.

- MainWindow.AutoHangar.cs steuert automatisch das aktive Star-Citizen-Fenster. WindowHangarSource.cs verarbeitet eine einzelne Windows-Fensterquelle lokal auf einem Arbeitsthread. OperationsAutoHangar.cs enthält Farbsuche, Schriftvergleich, zeitliche Zuordnung und Aktivierungslogik. Der separate WebView2-Dialog bleibt der manuelle Weg. Die Automatik verwendet kein getDisplayMedia und speichert keinen Freigabetoken.
- Das Programmsymbol im Tray meldet die laufende Suche im Tooltip. Kein automatischer Programmstart mit Windows wurde hinzugefügt. Die Option gilt, solange Flight Assist läuft. Fensterwechsel, Privatmodus, Übung, deaktivierte Widgets, Vorschaufenster und ungültiger Pilot unterbrechen die automatische Quelle. Beim Aufsetzen wartet die Automatik auf den nächsten Flug. Ein manueller Abbruch pausiert bis zur Fortsetzung oder zum nächsten Start.
- Die bisherige externe Anzeige, Ansagen, optionalen Geräte und das Flugbuch nutzen weiter den vorhandenen Anflugzustand. Ohne Telemetrie wird nur die optische Richtung angezeigt. Bei abgerissener Telemetrie wartet die Automatik auf Rückkehr oder ausdrückliche Fortsetzung. Keine Steuerung, keine SDK-Aktionen, keine Änderung an Spiel oder Anti-Cheat.
- Die App kompiliert gegen net8.0-windows10.0.19041.0 für die Windows-APIs. Ausgabe bleibt eigenständig für Windows x64. GitHub Actions, Installer-, Build- und Deploymentabläufe erhalten. Kein Hub, Push, Tag oder Release.
- Der automatische Codepfad ist implementiert und mit synthetischen Daten sowie Videobildern geprüft. Die native Erfassung unter Windows und ein tatsächlicher automatischer Anflug sind nicht abgenommen. Folgeschritte in ROADMAP.md.

---

# Flight Assist 0.5.29 · 29.12.2026

Aufbauend auf dem geprüften Quellstand 0.5.28. Eigenständige Windows-Testversion ohne Hub. Das Testprofil %LOCALAPPDATA%\CLIN\FlightAssist-Desktop0529T1 berücksichtigt die selektive Übernahme aus 0.5.28. Die Fensterfreigabe bleibt sitzungsgebunden. Keine Änderung der SDK-Aktionssperre. Kein Push, Tag oder Release.

- Auf Wunsch des Nutzers zeigt der Hangar Assist den Zielkreis, Klammern um die erkannte Schrift, den Korridor, die relative Abweichung und die Schriftähnlichkeit direkt über dem aktiven Spielfenster. MainWindow.Hangar.cs nutzt das vorhandene transparente, durchklickbare WPF-Fenster. HangarCanvas.cs zeichnet die Ergänzungen. Kein zweites Videobild über dem Spiel.
- OperationsOverlay.cs trennt die zeitlich begrenzte Sichtprobe, die rein optische Anzeige ohne verfügbare Telemetrie und den bestehenden Live-Anflug. Der gesonderte Overlay-Test läuft nur auf dem PC. Die bisherige Testflug- und Dateivorschau bleibt von der Fluglogik getrennt. Nur die aktive Fluglogik kann die Geräteansicht, Ansagen und das Flugbuch auslösen.
- In der eingebetteten Zielverfolgung heißt die Fensterauswahl jetzt „Im Spiel anzeigen“. Tracker.html übergibt zusätzlich die normierte Schriftposition, ihre Abmessungen und den Vergleichswert an OperationsTracking.cs. Kein Bildversand. Die bestehende Freigabe endet beim Verlust eines aktiven Telemetrieanflugs. Eine Prüfung der CIG-Zulässigkeit ist dadurch nicht ersetzt.
- Bedienung über Hangar Assist und Tray. Hilfe und Tutorial erweitert. Die optionale Geräteansicht bleibt unverändert. Prüfstand in TEST_RESULTS.md. Native Windows- und Spielabnahme ausstehend.

---

# Flight Assist 0.5.28 · 29.12.2026

Basis ist das geprüfte Quellpaket 0.5.27. Eigenständige Windows-Testversion ohne Hub. Profil %LOCALAPPDATA%\CLIN\FlightAssist-Desktop0528T1. Ausgewählte Einstellungen einschließlich hangar-v1.json und Monitorlayouts berücksichtigen das Profil 0.5.27. Für Einstellungen bleibt der Vorrang des regulären Profils erhalten. Fensterfreigabe, Passphrase, Netzwerkfreigabe und Gerätekopplungen werden nicht übernommen.

- Auf Wunsch des Nutzers gibt es eine optische Verfolgung über eine bewusst gestartete Einzelfensterfreigabe. Keine Anfrage an CIG versandt. Die Einordnung durch CIG ist unbestätigt. Keine Eingriffe ins Spiel, keine SDK-Aktionen, keine Änderung der bisherigen Sperre für Aktionsketten.
- src/Displays/Tracker.html enthält den lokal ausgeführten Schriftvergleich, die zeitliche Zuordnung, den Testflug und die Videovorschau. Die Datei wird in die Anwendung eingebettet. src/MainWindow.Tracking.cs stellt sie unter einer lokalen, abgefangenen WebView2-Adresse bereit. Keine Verbindung zu einem Webserver erforderlich. Die separate Browserdatei bleibt Vorschau.
- src/OperationsTracking.cs verwirft veraltete, unplausible und ungeordnete Daten. MainWindow.Hangar.cs koppelt sie an Pilotensitz und Spielfokus. OperationsHangar.cs behandelt die optische Peilung getrennt von Kurs und Streckenschätzung. Verlust blendet die Richtung aus, ohne den letzten Anflugwinkel weiterzurechnen.
- Betroffen sind das externe Overlay, die vorhandenen Richtungshinweise und optional bereits gekoppelte Zusatzanzeigen. Auf Geräten erscheinen abgeleitete Winkel und Anflugdaten. Lokale Videodateien und Testflüge senden keine Ziele an den Copiloten.
- Implementiert und automatisiert geprüft. Keine Abnahme unter Windows. Die Schrift kann trotz eines stabilen Treffers zu einem anderen Hangar gehören. Exakte Torzuordnung, Kamerapose und Entfernungsbestimmung bleiben offen. Frühere Statusangaben zur laufenden Auswertung gelten für die jeweils aufgeführte Version.
- Keine Änderung am Veröffentlichungsvorgang. Kein Push, Tag oder GitHub-Release. Nächste Schritte und Messgrenzen stehen in ROADMAP.md, SDK_CAPABILITIES.md und TEST_RESULTS.md.

---

# Flight Assist 0.5.27 · 29.12.2026

Grundlage ist das geprüfte Quellarchiv 0.5.26. Version 0.5.27 ist ein eigenständiger Teststand. Ohne Hub. Das Modul Hangar Assist ist standardmäßig ausgeschaltet. Kein Push, Tag oder Release. Testprofil %LOCALAPPDATA%\CLIN\FlightAssist-Desktop0527T1. Die selektive Übernahme berücksichtigt 0.5.26. Die bisherige Reihenfolge mit Vorrang des regulären Profils für Einstellungen bleibt erhalten.

- OperationsHangar.cs enthält Zustandswechsel, Winkelrechnung, optionale Koppelnavigation, vier lokal definierte Bremsprofile, acht Ansageereignisse, Anflugbewertung und Übung. OperationsHangarImage.cs prüft Einzelbilder auf farbige Beschriftungen. MainWindow.Hangar.cs verwaltet Bedienung, hangar-v1.json, Tasten und Fenster. HangarCanvas.cs zeichnet die Hinweise.
- Der Start kann auf eine neue Game.log-Meldung reagieren. Die exakte Zuordnung des Tores ist blockiert. Die Freigabe enthält im bestätigten Muster keinen Zielvektor. Der Pilot bestätigt die Sichtlinie per Eingabe oder Taste. Das optionale Einzelbild liefert Winkel nach Klick. Kein automatischer Bildabruf, keine Hintergrundbeobachtung der Zwischenablage, keine Eingabe ins Spiel.
- DisplayFeed übermittelt einen optionalen HangarView an bereits aktivierte Geräte, wenn der Nutzer die Weitergabe einschaltet. Die Aufnahme bleibt lokal. Panel.html blendet die Ansicht vorübergehend ein. Im Flugbuch erscheint die Auswertung bei der zugehörigen Landung und im optionalen letzten Bericht. Übung und Geräte bleiben voneinander getrennt.
- Die Windows-Abnahme ist offen. Siehe ROADMAP, TEST_RESULTS und SDK_CAPABILITIES. Meldungen und Anflugwechsel nur als getestet und abgenommen einstufen, wenn die Praxisprüfung erfolgreich dokumentiert wurde.

---

# Flight Assist 0.5.26 · 29.12.2026

Basis ist das ausgelieferte Quellpaket 0.5.25. Version 0.5.26 ist eine eigenständige Korrekturversion. Das separate Windows-Testprofil liegt unter %LOCALAPPDATA%\CLIN\FlightAssist-Desktop0526T1. Ausgewählte Einstellungen und Monitorlayouts berücksichtigen jetzt den Teststand 0.5.25. Finanzbuch, Gerätekopplungen, Freigaben, Passphrase, Berichte und Trainingsarchiv bleiben im Ausgangsprofil.

- Systemcheck erkennt Menü, fehlende Spielerdaten, veraltete Pakete und Simulation. Eine automatische Ansage setzt einen nutzbaren Audioausgang voraus.
- Hörtraining verbirgt die Lösung in der Statuszeile. Der Konfliktsimulator respektiert deaktivierte Gefahren. Echte Meldungen beenden laufende Übungstöne und Testansagen. Bei einem Wechsel des Reiters bleibt die vorläufige Geräteauswahl erhalten. Fehlende Ausgänge sind markiert.
- Bei Gefahrenstufen gilt die Schwelle für den aktuellen Messwert. Die Toleranz von zwei Prozentpunkten greift nur für das erneute Auslösen. Ein fehlender Wert beendet die Wiederholung. Bei kurzem Aussetzer löst derselbe Wert keine doppelte Ansage aus.
- Endanflug blendet die Sinkempfehlung am Boden und bei ungültigen Werten aus. Der Display-Manager zeigt die Werte der aktiven Großansicht. Unbekannte Schildaufteilungen bleiben leer. Nach dem Ausschalten werden alte Browsermeldungen im Manager verworfen.
- Ereignismarker speichern nur den Zeitpunkt und das Modell. Die Zeitreihe behält ihren Abtastrhythmus. Beim Gehen nach dem manuellen Sitzungsende bleibt der Verlauf erhalten. Die erste Buchung nach einem Sitzungswechsel zählt zur neuen Sitzung.
- Vorgemerkte Berichte werden bei Löschung verworfen. Bei einem Schreibfehler kehren die Schalter für das Trainingsarchiv, die Trendansage und den gesprochenen Systemcheck zum gespeicherten Zustand zurück.

Der Status ist implementiert. Die automatisierten Prüfungen sind in TEST_RESULTS dokumentiert. Die praktische Windows-Abnahme ist offen. Keine neuen Spielaktionen, kein Push, Tag oder Release.

---

# Flight Assist 0.5.25 · 29.12.2026

Basis ist das geprüfte Quellarchiv 0.5.24. Die zehn bestätigten Ergänzungen sind im eigenständigen Windows-Teststand implementiert. Die Versionsdateien und Installerbezeichnungen sind auf 0.5.25 gesetzt. Keine Veröffentlichung.

Das Testprofil liegt unter %LOCALAPPDATA%\CLIN\FlightAssist-Desktop0525T1. Ausgewählte Einstellungen und Monitorlayouts werden beim ersten Start übernommen, zuvor reguläre Einstellungen, danach ältere Teststände ab 0.5.24. Die Testkopie übernimmt weder Geräteschlüssel noch Finanzbuch oder Berichte. Zusatzanzeigen und die Ersatzanzeige sind im neuen Testprofil zunächst aus. Die Schiffsansichten erweitern das bisherige Geräteprofil um optionale Felder für pins, visual und target.

OperationsCockpit enthält die Regeln. MainWindow.Cockpit, MainWindow.AudioTools und MainWindow.Preflight integrieren sie in die bestehenden Seiten. cockpit-v25.json speichert Einstellungen, trainer-v1.json speichert nur freiwillig erfasste Landungen. Die Blackbox bleibt flüchtig. Automatische SDK-Aktionen bleiben gesperrt. Kein Push, Tag oder Release. Nächster Schritt ist der Windows-Praxistest gemäß ROADMAP.

| Nr. | Funktion | Status | Verhalten |
|---:|---|---|---|
| 1 | Geräteübergabe | Implementiert | Ein bis sechs gewählte Werte am PC nach etwa sechs Sekunden ohne Status eines zuvor aktiven Browsers. |
| 2 | Instrumentenzeile | Implementiert | Bis zu vier Werte pro Display. Auswahl bleibt über Seitenwechsel erhalten. |
| 3 | Schiffsübersicht | Implementiert | Animiertes Schema mit Hülle, Systemzuständen und einer, zwei oder vier Schildflächen. |
| 4 | Endanflug | Implementiert | Radar, Fahrwerk, Geschwindigkeit und bewegte Vertikalanzeige mit wählbarem Sinkziel. |
| 5 | Konfliktsimulator | Implementiert | Zwei bis acht Gefahren, Prioritätsfolge, Beispielton bei fehlender Tonzuweisung, optionale Testansage. |
| 6 | Hörtraining | Implementiert | Zufällige Auswahl aus zwei bis acht Werkstönen oder eigenen Tönen, Auflösung und Verwechslungsstatistik. |
| 7 | Audioausgänge | Implementiert | Getrennte Pegel und Geräte für Sprach- und Tonanteil. Kritische Töne optional auf beiden. |
| 8 | Ereignismarker | Implementiert | Freie Taste oder Schaltfläche im Flugbuch, bis zu fünf Sekunden Vorlauf im aktuellen Abschnitt. |
| 9 | Systemcheck | Implementiert | Nach dem Start und auf Knopfdruck, optional mit kurzer Ansage bei freiem Kanal. |
| 10 | Flugtrainer | Implementiert | Optionales lokales Archiv, Ziele und Bestwerte pro Modell, Trend und freiwillige Ansage. |

---

# Flight Assist 0.5.24 · 29.12.2026

Basis ist das ausgelieferte Quellpaket 0.5.23. Flight Assist bleibt eigenständig. Das Windows-Testprofil liegt unter %LOCALAPPDATA%\CLIN\FlightAssist-Desktop0524T1. Ausgewählte Einstellungen kommen beim ersten Start aus der regulären Version oder früheren Testständen einschließlich 0.5.23. Die LAN-Berechtigungen, Passphrase, Kopplungen, Finanzbuch und der letzte Bericht werden weiterhin nicht übernommen.

- Zusatzanzeigen bleiben optional. Beim bewussten Stopp signalisiert der PC verbundenen Browsern die Pause. Nach Neustart des Heimnetzes genügt bei unveränderter Kopplung „Erneut verbinden“. Die automatische Wiederverbindung bleibt bei einer Unterbrechung aktiv.
- Temporäre Seiten aus dem Display-Manager überschreiben die manuelle Seitenwahl nicht mehr. Gespeicherte und exportierte Profile behalten die lokale Wahl. Ein zu großes Profil ersetzt den letzten gültigen Browserstand nicht.
- Radarhöhe funktioniert in Zusatzanzeigen und Flugbuch unabhängig von der optionalen Höhe über dem Meeresspiegel.
- Bei fälligen Warntonwiederholungen entscheidet die Priorität, bei Gleichstand die Wartezeit. Nur die aktuelle Schildstufe wiederholt sich. Fehlende Treibstoffwerte stoppen die jeweilige Wiederholung.
- Die Wiedergabe folgt den Zeitstempeln. Bei letzter Probe im Steigflug oder gleichem Zeitstempel gibt es keine Landungsnote und keinen Kommentar. Ein Fahrwerkswechsel am Boden zählt nicht zum folgenden Anflug.
- Hilfe, Tutorial, mobile Kurzhilfe und Testanleitung sind aktualisiert.

Die automatisierten Ergebnisse sind in TEST_RESULTS dokumentiert. Die Freigabe am Windows-PC mit echter Audioausgabe, Cockpit und verbundenen Geräten ist offen. Keine neuen SDK-Aktionen, keine Änderung der Freigabepolitik, kein Push oder Tag. Neue Ideen stehen in ROADMAP als Vorschläge.

---

# Flight Assist 0.5.23 · 29.12.2026

Basis ist das ausgelieferte Quellarchiv 0.5.22. Alle zehn bestätigten Punkte und die Warntonerweiterung sind im eigenständigen Teststand implementiert. Die Versionsdatei, Projekte und Installernamen stehen auf 0.5.23. Profil der Testkopie unter %LOCALAPPDATA%\CLIN\FlightAssist-Desktop0523T1. Ausgewählte Konfigurationen werden vom regulären Profil oder aus einem älteren Testprofil übernommen. Passphrase, Finanzbuch, Nachflugbericht, Geräteschlüssel und Freigaben bleiben getrennt.

Die Hauptschalter für Zusatzanzeigen, Sprachansagen, Aufzeichnung, Finanzsummen und Landekommentar sind unabhängig. Neue Anlagen starten ohne Zusatzanzeigen. Die neuen Module sind über MainWindow.Signals, MainWindow.Review, MainWindow.FleetControl, OperationsSignals, OperationsReview und Displays/DisplayFleet angebunden. Status und Grenzen stehen in PROJECT_STATUS, KNOWN_ISSUES und TEST_RESULTS. Tutorial und Hilfe einschließlich mobiler Kurzhilfe wurden ergänzt. Automatische SDK-Aktionen bleiben gesperrt. Kein Push, Tag oder Release. Nächster Schritt ist der Windows-Praxistest.

---

# Flight Assist 0.5.22 · 29.12.2026

Basis ist der geprüfte Quellstand 0.5.21. Die Anwendung bleibt eigenständig. Testprofil unter %LOCALAPPDATA%\CLIN\FlightAssist-Desktop0522T1. Reguläre Installation und alte Testprofile bleiben erhalten. Die Testkopie übernimmt ausgewählte Einstellungen, passende Warntöne, importierte Cockpitdateien und vorhandene Monitorlayouts. Geräte, LAN-Autostart, Zertifikate, Berechtigungen, Finanzbuch und Passphrase werden nicht übernommen.

Implementiert sind Korrekturen zur Ansagenwarteschlange, manuellen Begrüßung, Telemetrieanzeige, Kopplung, Designerbedienung und Profilübernahme. Hilfe, Tour, mobile Kurzhilfe und Startdatei sind aktualisiert. Der nächste Schritt ist die praktische Prüfung unter Windows mit einem echten Mobilgerät und einem Flug. Automatische SDK-Aktionen bleiben gesperrt. Kein Push, Tag oder Release. Historische Übergaben folgen unterhalb der Trennlinie.

---

# Flight Assist 0.5.21 · 29.12.2026

Die acht angenommenen Display-Erweiterungen aus 0.5.20 sind im Teststand umgesetzt. Die bisherige Anwendung, beide Symbole, vier Designs, Widgets und Sprachfunktionen bleiben erhalten. Grundlage war das mit dem ausgelieferten 0.5.20-Quellarchiv abgeglichene Projekt. Die Anwendung bleibt eigenständig. Keine neuen Spielaktionen oder automatischen Eingaben. Kein Push, Tag oder Release.

Der Designer wird am PC unter Displays beim gewählten Online-Gerät gestartet. Browserprofil und Entwurf werden nur für diese Sitzung ausgetauscht. Übernehmen verlangt eine Rückmeldung des Geräts. PC-Fenster und Mobilgerät nutzen denselben Displaycode mit jeweils eigener Rasterbreite. Am Gerät kann die Vorschau abgebrochen werden. Ein gesperrter Editor verhindert neue Sitzungen. Zugriffsdaten werden nicht in Vorlagen oder Layoutdateien gespeichert.

Testprofil Desktop0521T1, eigene Gerätefreigaben. Der Ablauf steht in START_0.5.21.txt. Technische Abnahmegrenzen in TEST_RESULTS.md und KNOWN_ISSUES.md beachten. Nächster Schritt ist der gemeinsame Windows-, Mobilgeräte- und Flugtest.

---

# Flight Assist 0.5.20 · 29.12.2026

Produktname ab diesem Stand „Flight Assist“. Die Zuordnung „Von und für CLIN entwickelt“ steht in Hilfe → Programminfos. Die beiden nachgereichten Symbole ersetzen die frühere Schiffssilhouette. FlightAssist.ico ist das Programm- und Installersymbol. FlightAssist-Tray.ico ist das Symbol für Tray, Benachrichtigungen und Displaykopf. Die Originaldaten bleiben unverändert. Ältere Symbolvorgaben weiter unten sind historisch. Interne Dateikennungen der regulären Installation, Upgrade-ID, Ablagepfade, GitHub-Quelle und Schnittstellen für ältere Versionen bleiben kompatibel. Die getrennte Testausgabe startet über FlightAssist.exe und nutzt das Testprofil Desktop0520T1.

Grundlage war der lokal gesicherte Quellstand 0.5.19. Korrekturen am Display, an der Begrüßung und der Heimnetzverwaltung sowie Einführung, Tour und Hilfe sind implementiert. Die Ergebnisgrenzen stehen in TEST_RESULTS.md und KNOWN_ISSUES.md. Standalone bleibt erhalten. Kein Push, Tag oder Release. Nächster Schritt ist der Abgleich auf Windows mit WebView2, Telefon, Tablet und echten Telemetriedaten.

---

# CLIN Flight Assist 0.5.19 · 29.12.2026

Der vollständige Quellstand 0.5.18 wurde vor den Änderungen mit dem ausgelieferten Archiv abgeglichen. Der Auftrag umfasst alle zehn Multi-Display-Funktionen und vier Designs. Implementiert, automatisiert geprüft, ohne Abnahme auf dem Nutzer-PC. Siehe PROJECT_STATUS.md, TEST_RESULTS.md und START_0.5.19.txt. Keine GitHub-Aktion, kein Release, keine Anbindung an THE HUB.

Die neue Navigation Displays ergänzt die bisherigen Instrumente, das herauslösbare Telemetriefenster, HUDs, Hover Assist, Tray und Audio. Hauptdateien sind MainWindow.Displays.cs und src/Displays. MainWindow.xaml.cs liefert nur die bereits gelesenen Telemetrieframes und ausgewählte Zusatzwerte. SDK-Zugriff bleibt am PC. Es gibt keine neuen Spielaktionen. Keine externen Browserressourcen. Neue Abhängigkeiten über NuGet und das ASP.NET-Core-Framework. Vorhandene CMD-Dateien, Installer und Actions beibehalten.

Das Desktop-Testprofil heißt FlightAssist-Desktop0519T1. Geräteberechtigungen und lokale Zertifikate werden nicht aus alten Profilen importiert. Nächster Schritt ist der Windows-Test mit unterschiedlichen Monitor-Skalierungen, WebView2, privatem Netzwerk, Mobilbrowser und Liveflug. Blockaden älterer Versionen gelten weiter, insbesondere die fehlende sichere Rampenerkennung und die Originalaufnahme für die männliche Hangarstimme.

---

# CLIN Flight Assist 0.5.18 · 29.12.2026

Basis ist der lokal mit dem vollständigen Quellarchiv 0.5.17 abgeglichene Stand. Die Erstbegrüßung enthält auf Wunsch das erkannte Schiffsmodell ohne Hersteller. Variante mit Rufnamen und leichtem Hall implementiert. Minimale Erweiterung des bestehenden Voice Studio. Kein Wechsel am Rückkehrverhalten, der Sitzlogik oder der lokalen Steuerung. Kein Push oder Release. Testprofil Desktop0518T1.

Die automatische Auslösung am Pilotensitz bleibt die verfügbare Ausweichlösung. Das Überschreiten einer Rampe bleibt blockiert. Manuelle Meldungen zu Fuß enthalten kein vermeintlich aktuelles Schiff. Für den nächsten Schritt die Aussprache realer Modellvarianten, Namenswechsel und die Ausgabe unter Windows prüfen. Das Vorgehen steht in START_0.5.18.txt.

---

# CLIN Flight Assist 0.5.17 · 29.12.2026

Basis ist das vollständige Quellarchiv 0.5.16. CLIN bleibt eigenständig. Bestandsschutz, Schiffsicon, Sprachprofile, Warnungen und Deployment beibehalten. Kein Push, Tag oder Release. Testprofil Desktop0517T1. Die reguläre Installation behält ihren Profilpfad.

Implementiert sind eine optionale Begrüßung beim ersten bestätigten Pilotensitz je Schiffsklasse und Sitzung, eine unabhängig schaltbare Rückkehransage und abschaltbarer kurzer Raumhall. Der Rampenübertritt bleibt blockiert. Alternativ ist eine freiwillige manuelle Meldung zu Fuß möglich. Die Sitzlösung ist eine Ausweichlösung ohne Live-Abnahme. Stand und Tests siehe PROJECT_STATUS.md, TEST_RESULTS.md und START_0.5.17.txt.

Als Nächstes Windows-Audio und Ingame-Wechsel abnehmen. Nur bei einem verifizierten eigenen Bordereignis die automatische Auslösung auf das Betreten zu Fuß vorziehen. Die Originalaufnahme des männlichen Hangarsprechers bleibt offen.

---

# CLIN Flight Assist 0.5.16 · 29.12.2026

Basis ist das gelieferte Quellpaket 0.5.15. Der Dateivergleich mit main 3adc685264e46270407e9b9ec95be9224a64bfbd war identisch. Letztes bei der Prüfung gefundenes Release v0.5.15. Aktuelle Entscheidung von Benni am 29.12.2026 hat Vorrang. Die Hub-Anbindung ruht. Benni bestätigt die Verwendung der Cockpit- und Hangarstimmen. Keine Stimmklone, keine neue Spielsteuerung, kein Push oder Release.

Implementiert sind sieben neue Piper-Auswahlmöglichkeiten, getrennte Cockpit- und Hangarschalter, Ordnerimport, Hörproben, eine zusätzliche Zuordnung ops.ATC und Audiofehlerkorrekturen. Das private Windows-Testpaket enthält neun zugeschnittene Aegis-Aufnahmen. Der reguläre Build kann sie aus dem Testpaket importieren. Die echte männliche Hangaraufnahme ist blockiert, da sich kein eindeutiger Mitschnitt finden ließ. Synthetische Alternative als solche ausgewiesen. Die Schalter liegen getrennt in flight-voices-v1.json und starten ausgeschaltet.

630 automatische Prüfungen und zwei win-x64-Publishes erfolgreich. Windows-Interaktion, Ingame-Verhalten und akustische Abnahme offen. Siehe TEST_RESULTS.md und START_0.5.16.txt. Bei weiteren Änderungen den Stand erneut mit main abgleichen und bestehende Profile, HFC, Schiffsicon, Live-Warnungen, Update- und Buildwege erhalten.

---

# CLIN Flight Assist 0.5.15 · 21.12.2026

0.5.14 ist die Basis. Implementiert sind die Boost-Prozentaussprache DE/EN, Tonauswahl je Stufe und ein transparentes Hover-HUD. Windows-Hörprobe und Abnahme im Flug stehen aus. START_0.5.15.txt enthält die Testschritte. Deployment bleibt beim Nutzer.

---

# CLIN Flight Assist 0.5.14 · 21.12.2026

Ausgangsstand 0.5.13. Nutzer bestätigt selbsttätige Einblendung, vermisst den Eintrag im Instrumentenraster und wünscht 2 m Zielhöhe sowie Bewegung ab 20 m. 0.5.14 implementiert diese Änderungen inklusive Einstellungsbereich und Profilanbindung. Windows-Praxistest und Deployment offen. Keine neuen SDK-Aktionen oder Änderung des Updaters.

---

# CLIN Flight Assist 0.5.13 · 21.12.2026

0.5.12 und Auto Deploy 1.1 laut Nutzer erfolgreich, automatischer Wechsel aus 0.5.11 gelungen. Neuer Stand 0.5.13 lokal vorbereitet. Höhenhilfe implementiert, Windows-Abnahme offen. Neigung und separate Bodenabstände blockiert. Keine Änderung der Flugsteuerung, der bestehenden Warnschwellen oder des Updaters. Weiter mit den praktischen Tests aus START_0.5.13.txt.

---

# CLIN Flight Assist 0.5.12 · 21.12.2026

Ausgangsstand 0.5.11. Der Windows-Helfertest bestand laut Rückmeldung. 0.5.12 ergänzt die Tray-Karte inklusive Anzeige im Spiel. Die bestehende Freigabe und Updateprüfung bleiben erhalten. Auto Deploy 1.1 gehört in einen separaten Ordner. Veröffentlichung durch Benni. Praktische Abnahme gemäß START_0.5.12.txt offen.

---

# CLIN Flight Assist 0.5.11 · 20.12.2026

Ausgangsstand 0.5.10 manuell installiert, Erhalt aller Daten von Benni bestätigt. Beim automatischen Versuch aus 0.5.9 fehlte das Bereitschaftssignal nach dem Download. Der WPF-Setter wirft bei null vor dem Helferaufruf. Korrektur implementiert. Windows-Abnahme offen. Kein Push oder Release. Nächster Schritt siehe START_0.5.11.txt. Vorige Entscheidungen und Bestandsschutz gelten weiter.

---

# CLIN Flight Assist 0.5.10 · Desktop T1 · 20.12.2026

Basis ist main 75fbdd651b2005d55ca37f6afa16eb47ea1947c0 (0.5.9). Der src-Ordner entspricht dem bereitgestellten 0.5.9-Archiv. Aktuell lokaler Entwicklungsstand, ohne Push, Tag oder Release. Frühere Abschnitte bleiben als Historie erhalten. Die Projektregeln und angenommenen Aufgaben gelten weiter. Desktop T1 schreibt in FlightAssist-Desktop0510T1. Testhinweise in START_0.5.10.txt.

Implementiert sind der freie Regeleditor und der direkte Zugang zu den Buchungsansagen. Die Live-Finanzansage in 0.5.9 wurde vom Benutzer grundsätzlich gehört. Windows-Abnahme von 0.5.10, alle Hörtests und das echte Ein-Klick-Update bleiben offen. SDK-Aktionsketten und automatische Raffinerieerkennung bleiben blockiert. Bestehende AppId, Workflows und DEPLOY.cmd erhalten.

---

# CLIN Flight Assist 0.5.9 · Desktop T1 · 20.12.2026

Lokaler Entwicklungsstand auf Grundlage des vorliegenden Quellpakets 0.5.8 Desktop T1. Frühere Abschnitte dokumentieren die Historie. Kein Tag und keine Veröffentlichung von 0.5.9. Der Git-Arbeitsbaum von main einschließlich DEPLOY.cmd und GitHub Actions lag hier nicht vor.

## Implementiert

Unter Einstellungen → Zu den Updates → Version prüfen erscheinen die laufende und die veröffentlichte Version, der Zeitpunkt der Prüfung in dieser Sitzung und die gemeldete Installergröße. Die Anzeige unterscheidet lokal neuer, aktuell, Update bereit, fehlende Dateien und Fehler. Ältere Änderungsprotokolle entfallen bei lokal neuerer Version. Die Hinweise zeigen Versionsüberschrift, bereinigte Listen, Links als Text und hervorgehobene Linkbezeichnungen. Die optionale Startprüfung installiert nichts selbst.

„Jetzt aktualisieren“ ist die Zustimmung. Vorher Eingaben speichern und eine laufende SDK-Aufnahme beenden. Nur bei einem neueren stabilen Release im offiziellen Repository mit hochgeladenem Setup und passender .sha256-Datei wird der Knopf aktiv. Download mit Prozentanzeige und Abbruch, Größenprüfung und SHA-256-Abgleich. Das Setup bleibt unsigniert. Die Prüfsumme kommt aus demselben Release. Fremde Quellen dienen ausschließlich der Anzeige.

CLIN kopiert die bisherige Anwendung, startet den Helfer aus der Kopie und wartet auf dessen Bereitschaft. Nach Freigabe und Schließen von CLIN sichert der Helfer das Benutzerprofil einschließlich Unterordnern und startet Inno Setup ohne manuelle Dialogfolge. Der Helfer prüft den Rückgabecode und die installierte DLL-Version. Danach startet CLIN aus dem Installationsordner und bestätigt die Version. Die Downloadseite bleibt optional.

## Grenzen und Wiederherstellung

Die Installation nutzt den registrierten Benutzerordner oder %LOCALAPPDATA%\Programs\CLIN Flight Assist. Bei Start aus einem entpackten App-Ordner bleibt dieser Ordner auf der bisherigen Version. Nach dem Update die installierte Anwendung benutzen. Bei Fehlern gibt es keine automatische Rücksicherung über neuere Daten.

Unter %LOCALAPPDATA%\CLIN\UpdateBackups liegen pro Versuch ein eigener Ordner mit App, ggf. Installation, Profil und Setup.log. Bei Abbruch können unvollständige Kopien verbleiben. Genügend Speicher für Anwendung, Profil, Sprachmodelle und Installer einplanen. Sicherungen können persönliche Daten enthalten und bleiben lokal. Bei Verknüpfungen im Sicherungsbaum bricht die Sicherung ab. Setup startet erst nach vollständiger Profilsicherung.

Zur Wiederherstellung CLIN im Tray beenden. Vorhandenes Profil zuerst separat sichern. Die vorherige Anwendung lässt sich aus App\CLIN.FlightAssist.exe starten. Nur falls das Profil beschädigt wurde, den Ordner %LOCALAPPDATA%\CLIN\FlightAssist umbenennen und die vollständige Sicherung Profil an dessen Stelle kopieren. Für die Wiederherstellung der Installationsregistrierung ggf. das vorherige Setup verwenden.

## Prüfungen

478 bestandene automatische Prüfungen mit zwei JSONL-Replays und Game(1).log. 474 davon ohne externe Daten. 34 neue Prüfungen zu Versionen, Uploadstatus, Quellen, Prüfsummen, Fortschritt, Abbruch, falschen Größen und Sicherungen. Tests mit lokalen Testdaten, kein Live-Download. C# mit Roslyn und .NET 8 unter Linux mit und ohne CLIN_DESKTOP_TRIAL kompiliert. Vorhandene generierte WPF- und Protobuf-Dateien sowie Ressourcen aus 0.5.7 wiederverwendet. CS1701-Verweiswarnungen. Kein neuer Windows-Publish und keine praktische Windows-Abnahme. Protokolle im Quellpaket unter Nachweise.

## Schnittstellen

Keine neue Spielschnittstelle, kein SDK-Schreibzugriff. Bestehende Aufnahme sperrt die Installation. Das offizielle Repository Shallie-ctrl/CLIN-Flight-Assist bleibt fest vorgegeben. Erwartet werden ein stabiles Release vX.Y.Z und die Dateien CLIN-Flight-Assist-X.Y.Z-Setup.exe sowie CLIN-Flight-Assist-X.Y.Z-Setup.exe.sha256 mit reinem Hexwert. Eine unvollständige Veröffentlichung lässt den Knopf gesperrt.

## Offene Abnahme unter Windows

1. Lokalen Versionsstand und Git-Diff kontrollieren. BUILD_WINDOWS.cmd und BUILD_INSTALLER.cmd ausführen. Bestehende Deployment-Dateien erhalten.
2. Version prüfen, wenn lokal neuer, gleich und bei noch fehlender Prüfsumme. Die Testprofil-Variante blockiert Installationen. Für die Installationsprüfung eine reguläre Installation in einer separaten Windows-Testumgebung verwenden.
3. Bei einem tatsächlich neueren stabilen Release den Download abbrechen und neu starten. Ziel, Backup, Beenden, Setup.log, Neustart und Bestätigung prüfen. Vorher und nachher HUDs, Finanzbuch, Timer, Stimmen, Hotkeys und Schiffsprofile vergleichen.
4. Eine alte 0.5.8 erhält den neuen Ablauf erst durch einmaliges Einspielen von 0.5.9. Keine ungefragte Veröffentlichung. Die bestehende Sperre für SDK-Aktionsketten bleibt bestehen. Automatische Raffinerieerkennung weiterhin blockiert.

---

# CLIN Flight Assist 0.5.8 · Desktop T1 · 20.12.2026

Lokaler Teststand auf Grundlage von 0.5.7 Desktop T2.3. Dieser Eintrag hat Vorrang vor den historischen Abschnitten. Keine Veröffentlichung oder Windows-Abnahme. Alle übrigen angenommenen Aufgaben bleiben gültig.

## Implementiert

- Unter Widgets schaltet der grüne oder graue Hauptknopf alle Desktop-Widgets. Der Haken im Tray, der globale Hotkey und die lokalen CLIN-Befehle steuern denselben Zustand. Einzelne Widgets per Häkchen, im Tray oder per belegter Taste umschalten. Aus behält den letzten Stil. Die Sperre gilt auch bei Vorschau und automatischen Ereignissen. Audioschalter und abgetrennte Telemetriefenster bleiben unabhängig.
- HUD-Profile mit Auswahl, Neuanlage, Umbenennen, Duplizieren, Löschen, visueller Gesamtvorschau und JSON-Austausch. Die bisherige Auswahl erhält beim ersten Start einen freien Namen. Sechs Standardprofile sind separat anpassbar. Zurücksetzen sichert eine Kopie. Bestehende Namen werden beim Import nicht überschrieben. Exportiert werden 35 Darstellungen ohne Konten, Timer, Tasten oder Schiffszuordnung. Umbenennen erhält Schiffszuordnungen. Das frühere Custom HUD ist als Auswahlvorlage erreichbar.
- Profil wählen, Instrument anhaken und auf den Namen klicken. Stil, Größe, Farbe, Transparenzen und Position gelten im aktiven HUD. Entsperrte Widgets bleiben verschiebbar. Änderungen speichern automatisch. Die schematische Gesamtvorschau enthält keine Live-Werte. Ereignisanzeigen benötigen weiterhin ein passendes Ereignis.
- Zehn gezeichnete Navigationssymbole, goldene Markierung, Beschriftungen im offenen Menü, Tooltips und gespeicherter Klappzustand. Helle eingerückte Überschriften, insbesondere bei „Meine HUD-Layouts und Schiffszuordnung“.
- Unter Bordcomputer → Flugüberwachung und Quantum → Buchungen die Ansagen aktivieren und speichern. Die Einstellung SaldoAnsagen bleibt erhalten. Vorgabe ist Betrag. Optional stehen Kontostand und Beides bereit. Einnahmen, Ausgaben und Mindestbetrag sind separat einstellbar. Erfassung unter Verwaltung → Finanzen aktivieren. Deutsche und englische Ausgabe mit IPA. Bei aktivem Privatmodus keine neue Finanzansage. Betrag wird nicht als Sprachdatei zwischengespeichert. Aufeinanderfolgende Betragsmeldungen teilen sich keinen Ersetzungsplatz. Warnungen haben Vorrang. Nach 20 Sekunden verfallen alte Betragsmeldungen.
## Schnittstellen und Blockaden

Die bestehende SDK-Beobachtung vergleicht bestätigte Kontostände. Der erste Wert dient als Basis. Differenzen sind Nettobewegungen, bei mehreren Buchungen zwischen zwei Messungen fehlen die Einzelbeträge. Ursache und Material werden nicht geraten. Keine Änderung der Buchführung oder der Protobuf-Definitionen. Automatische SDK-Aktionsketten bleiben gesperrt.

**Blockiert** bleibt die automatische Raffinerieerkennung. In Game(2).log mit 26.416 Zeilen liefern die untersuchten Treffer unter anderem Objekte, NPCs und zwei Shopantworten in Levski. Kein belastbarer Datensatz mit Auftragsstart, Material, Menge, Kosten und Dauer. Kein verifiziertes Auftragsfeld im vorliegenden SDK. Ein Ladenkauf startet nie einen Timer. Unter Widgets → Raffinerie einen Titel und die verbleibenden Minuten eingeben. 42 Stunden entsprechen 2520 Minuten. Mehrere manuelle Timer bleiben möglich.
## Prüfungen

444 bestandene Prüfungen einschließlich zweier lokaler JSONL-Replays und Game(1).log. 440 davon laufen auch ohne externe Dateien. 35 neue Prüfungen zu Betragsansagen, Filtern, Importvalidierung, Migration, Sichtbarkeit und Profilen. Game(2).log wurde separat untersucht. Private Logs und Replays sind nicht im Paket enthalten. Nachweise liegen als 058-T1-*.txt vor.

Roslyn mit .NET 8 unter Linux hat den C#-Code mit und ohne CLIN_DESKTOP_TRIAL kompiliert. Vorhandene generierte WPF- und Protobuf-Dateien sowie WPF-Ressourcen aus 0.5.7 wurden weiterverwendet. CS1701-Verweiswarnungen bei Google.Protobuf. XML-Struktur der XAML- und Projektdateien geprüft. Kein neuer Windows-Publish, kein Installerlauf, kein Hörtest und keine praktische UI-Abnahme.
## Nächster Schritt unter Windows

1. CLIN im Tray beenden und die Testkopie in einem neuen Ordner entpacken. TESTKOPIE.cmd starten. Das Testprofil liegt unter %LOCALAPPDATA%\CLIN\FlightAssist-Desktop058T1. Die Testkopie übernimmt beim ersten Start eine Auswahl von Konfigurationsdateien, bevorzugt aus dem regulären Profil. Sie nutzt vorhandene Sprachmodelle. Finanzbuch, Logs und Passphrase werden nicht kopiert.
2. Widgets aus- und einschalten, Hotkey, Tray und Neustart vergleichen. Verschieben auf mehreren Monitoren, Sperre und automatische Quantum-Anzeige testen. Kompakte Navigation neu starten.
3. Flight HUD duplizieren, Geschwindigkeit ändern, Landing HUD prüfen, exportieren, importieren und Standard zurücksetzen. Schiff wechseln und Profilzuordnung prüfen.
4. Eine Einnahme und eine Ausgabe mit bestätigten Vorher- und Nachherwerten vergleichen. Privatmodus, Mindestbetrag und stummgeschaltete Ansagen prüfen.
5. Vor einer Übernahme den Arbeitsbaum gegen main abgleichen. BUILD_WINDOWS.cmd, BUILD_INSTALLER.cmd und Setup.iss sind vorhanden. DEPLOY.cmd und .github/workflows lagen im lokalen Quellstand nicht vor. Bestehende Dateien im Git-Ordner erhalten. Keine automatische Löschsynchronisation. Kein Push, Tag oder Release durchgeführt.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.3 · 20.12.2026

Unveröffentlichter Teststand auf Desktop T2.2. Diese Angaben haben Vorrang vor früheren Statusmeldungen. Alle übrigen angenommenen Aufgaben bleiben gültig.

## Implementiert, praktische Abnahme offen

- HUD-Bibliothek mit benannten Layouts, Positionen, Bildschirmkoordinaten, Darstellungsoptionen, Gruppen und optionaler Zuordnung zur erkannten Schiffsklasse. Hotkeys und Timer bleiben unabhängig. Die Gruppenbewegung greift beim Loslassen für sichtbare entsperrte Fenster. Zusatzanzeigen haben eine integrierte Werte-Vorschau.
- Mehrere parallele Countdowns, Erinnerungen und manuelle Raffinerieaufträge mit UTC-Endzeiten und optionalem Tray-Hinweis. Maximal 500 gespeicherte Einträge insgesamt. Erinnerungen sind ab Fälligkeit 30 Sekunden sichtbar. Bei Programmende erfolgt keine Hintergrundbenachrichtigung. Änderungen des beobachteten Auftrags lassen sich für 12 Sekunden einblenden.
- Voice Studio mit Bass, Höhen, Wärme, Roboter und Funk, einklappbaren Bereichen und Entwurfsanzeige. Stimmprofil enthält Stimmauswahl, Sprache, Tempo, Lautstärke und VoiceStudio-Daten. Stimmaktivierung und Speichern des Klangs sind getrennte Schritte. Dateien, globale Alt-Einstellungen und lokale Aufnahmezuordnungen bleiben separat.
- Neue Katalogoptionen, Kosten- und Lizenzgrenzen sowie Machbarkeitsprüfung in STIMMEN.md. Hilfe aktualisiert. Der Katalog lädt nichts automatisch. Vorhandene Lessac-Modelle bleiben erhalten, neue Downloads sind bis zur Klärung deaktiviert.
## Schnittstellen

Die bestehende FlightRules-Berechnung für Sinkrate und Hochziehen wird auch von W13 verwendet. Radarhöhe mit Schiffsoffset, gemessene Vertikalgeschwindigkeit und bestehende Schiffsgrenzen. PROX bleibt eine separate, ungerichtete Anzeige. Keine abgeleiteten Lagewinkel aus Steuerachsen. Schiffsklasse aus ShipClass, Mission aus TrackedContract.Details und aktueller Aufgabe. Keine zusätzlichen Schreibzugriffe oder automatischen SDK-Aktionen.
## Prüfungen

409 automatische Prüfungen mit zwei JSONL-Replays und Game(1).log, davon 39 neu. Ohne externe Replays 405. Die Mengen überlappen. Zusätzlich zwei WAV-Konvertierungen mit der aktuellen ReadClip-Methode bei 44,1 kHz Mono und Stereo. Beide ergaben 44100 Bytes Mono-PCM. Nachweise in T23-*.txt. Tests umfassen Timergrenzen, ungültige Daten, Layoutspeicherung, Gruppenmetadaten, Stimmprofile, DSP und Anflugrisiken. Roslyn unter Linux mit und ohne CLIN_DESKTOP_TRIAL und vorhandenen generierten WPF- und Protobuf-Dateien. CS1701-Verweiswarnungen. Kein regulärer Windows-Publish oder Installerlauf.
## Offene Nachweise und Grenzen

- Kein Windows-Desktop, kein Spiel, keine ONNX-Stimmen und kein Audiogerät in dieser Umgebung. Fensterrahmen, Ziehen auf gemischten DPI-Stufen, Registrieren globaler Tasten, Aktivierung und Klang, Stopp der Testreihe, Sauerstoff im Hangar, Finanzansagen, Game.log-Wechsel und Schiffsautomatik praktisch prüfen. Kein neuer Schwellenwert für Sauerstoff. In T2.2 abgenommene Bedienpfade aus T2.1 weiter schützen.
- W02 bleibt blockiert. W34 zeigt den gestarteten Sprachtext ohne Bestätigung durch das Gerät. Die Tonhöhenregelung beeinflusst weiterhin die Dauer. Noch keine neuen Synthese-Engines, kein Modelltraining und keine lokale Mikrofonsteuerung. Vollständiger Lizenznachweis und akustische Abnahme je Modell offen.
- Testprofil DesktopT23, getrennte App. DEPLOY.cmd und .github/workflows fehlen in der Ausgangskopie. Im Hauptrepository beibehalten. Keine Änderung von Installer, Buildskripten oder Release. Kein Git-Abgleich mit main.
## Nächster Schritt

Windows-Praxistest gemäß TESTSTART.txt. Echte Stimmen vergleichen, Herkunft und Nutzungsbedingungen je Variante vollständig belegen. Offene Fehler anhand realer Aufzeichnungen verifizieren. W02 erst bei verifizierten Lagewinkeln freischalten. Alle älteren offenen Punkte ohne nachgewiesenen Abschluss weiterführen.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.2 · 20.12.2026

Unveröffentlichte Testkopie auf T2.1. Dieser Abschnitt und die Ergänzung T2.1 haben Vorrang vor früheren Angaben.

## Implementiert, Windows-Abnahme offen

- Komplette Telemetrie mit eigenem CLIN-Rahmen und gespeicherten Normalmaßen, Fensteraktionen auch für entsperrte Module. Das frühere native Fenster entstand in MainWindow.Live.Detach. Layoutwechsel und Widget-Dragpfad beibehalten.
- Einstellungen → Tastenkürzel für Stimme, Quantum, Uhr und alle Widgets. Individuelle Zusatzbelegungen im Widget-Editor. Registrierung über RegisterHotKey. Keine Eingabe ins Spiel.
- Copilot → Voice Studio. Zwei neue Klangprofile, acht zweisprachige Hörproben, einzeln oder als Reihe, auswählbares Piper-Modell, eigene lokale Aufnahmen, benannte Klangentwürfe mit Bearbeitung und JSON-Transfer. Standard „Flight System On.“ inklusive IPA. Bezahlpaket entfernt. Optionale lokale Befehle bleiben. Keine fremden Modelle mitgeliefert.
- Widgets W01 und W03–W35 als erste Implementierung einschließlich Uhr und Quantum, zusätzlich Schildanzeige. W02 blockiert. Sechs HUD-Vorlagen und eigene Auswahl. Standardmäßig keine neuen Einblendungen. Siehe T22-Widgetstatus.md und TESTSTART.txt.
## Grenzen und Bestandsschutz

- Windows-Interaktion, Bildschirmskalierung, Globaltasten bei laufendem Spiel, Tray, Audiogeräte, MP3 und echte Stimmen ausstehend. Die Fensterkorrektur ist noch nicht praktisch abgenommen. Sauerstoffwarnung im Hangar, Finanzansagen und Game.log-Rotation mit echten Situationen erneut prüfen. Bestehende Sauerstofflogik unverändert.
- Klangbibliothek speichert VoiceStudio-Parameter. Modellwahl, Sprache und separate Programmeinstellungen sind noch nicht Teil eines Gesamtprofils. Tonhöhe über Wiedergaberate beeinflusst die Dauer. Noch kein unabhängiger Equalizer, Modelltraining oder lokale Spracherkennung. Neue Stimmen und weitere Sprachsysteme einschließlich deutscher Alternativen erst nach Lizenz- und Modellprüfung. Keine Freigabe fremder Originalstimmen.
- Ergänzung T2.1 und offene T2-Punkte bleiben gültig. HUD-Automatik je Schiff, frei benannte vollständige Layoutgruppen, mehrere gleichzeitige Aufträge je Timerart und zusätzliche Ereignisregeln bleiben in Entwicklung. Kein künstlicher Horizont aus Steuereingaben. SDK-Aktionsketten bleiben gesperrt.
- DEPLOY.cmd und .github/workflows fehlen in der gelieferten Quellkopie. Im Hauptrepository erhalten. Keine Git-Synchronisierung, kein Push oder Release. Testprofil DesktopT22 getrennt. Test-DLL mit CLIN_DESKTOP_TRIAL kompiliert. Regulärer Build ohne Symbol nutzt das normale Profil.
## Nachweise

370 automatische Prüfungen mit zwei JSONL-Replays und Game(1).log, davon 33 neu gegenüber der nachgeprüften T2.1-Basis mit 337. Ohne externe Dateien 366. Beide Zahlen überlappen. Separat zwei WAV-Konvertierungen mit der entnommenen ReadClip-Methode, 44,1 kHz Mono und Stereo. Je 44100 Bytes Mono-PCM. Siehe T22-*.txt. Profilvergleich auf synthetischem Signal, kein Hörtest. Roslyn unter Linux mit vorhandenen WPF-Ressourcen und generiertem Proto-Code. CS1701-Verweiswarnungen. Kein Windows-Publish, Installerlauf oder WPF-Laufzeittest.
## Datenquellen

Vorhandene SDK-Verbindung und FlightSample, Game.Debug für FPS und Ping, Actor.Vitals für Vitalwerte, Actor.State.TrackedContract.Details mit ObjectivesCompleted, ObjectivesTotal und optionalem EndsAtUnixMs. Fahrzeugwarnungen über Vehicle.State.Annunciators, MISL und PROX ab Stufe 3. PROX ist keine eindeutige Bodenrichtung. Geld über BalanceTracker, keine zweite Buchung. Zeitmessung lokal. Keine neuen Schreibzugriffe auf das Spiel.
## Nächste Schritte

Windows-Praxistest nach TESTSTART.txt, anschließend offene Datenfälle anhand von Replays prüfen. Stimmrechte und deutsche Modelle prüfen, Klangbibliothek zu vollständigen Stimmprofilen ausbauen. HUD-Gruppen, Schiffsautomatik und Timerlisten ergänzen. Alle übrigen angenommenen Aufgaben bleiben offen, soweit kein Einzelnachweis vorliegt.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.1 · 20.12.2026

Unveröffentlichter Teststand auf Grundlage von Desktop T2. Das Testprofil DesktopT21 ist getrennt. Keine Änderungen an der Produktivinstallation oder an GitHub. Kein Live-Abgleich von main. DEPLOY.cmd und .github/workflows fehlen in dieser Quellkopie. Die Angaben dieses Abschnitts haben Vorrang vor früheren Statusmeldungen.

| Aufgabe | Status | Umfang |
|---|---|---|
| T2-09 Erststart | Implementiert | Vier Schritte, Überspringen, Abschluss pro Profil und erneuter Start über Hilfe |
| T2-10 Hilfe | Implementiert | Eigener Menüpunkt, acht Themen, lokale Suche über mehrere Wörter |
| T2-11 AURORA Deutsch | In Entwicklung | Zuordnung eigener lokaler WAV- und MP3-Aufnahmen zu 45 festen Ansagen, Hörprobe, optionale Wiedergabe. Originaldateien und Nachweis der Nutzbarkeit fehlen. Kein frei sprechendes Modell. |
| T2-12 VoiceAttack | Implementiert | Acht optionale lokale CLIN-Befehle per Programmaufruf. Anleitung und Argumente in TESTSTART.txt. Windows-Praxis offen. |

337 PASS mit zwei JSONL-Aufzeichnungen und Game(1).log, 333 ohne externe Aufzeichnungen. 19 neue Prüfungen gegenüber T2. Zusätzlich wurden mit der aus MainWindow.Companion.cs entnommenen ReadClip-Methode zwei synthetische WAV-Dateien mit 44,1 kHz in Mono und Stereo konvertiert. Beide lieferten je 44100 Bytes nichtstummes Mono-PCM bei 22050 Hz. Protokolle T21-*.txt. Die Tests messen keine Sprachqualität.

Roslyn-Kompilierung unter Linux mit CLIN_DESKTOP_TRIAL und vorhandenen generierten WPF- und Protobuf-Dateien. CS1701-Warnungen zu Google.Protobuf und im separaten WAV-Test zu NAudio. Kein regulärer Windows-Publish, kein Installerlauf, kein echter VoiceAttack-, WPF-, MP3- oder AURORA-Hörtest.

Keine Originalaufnahmen im Arbeitsstand. Benutzungsrechte für die lokale Zuordnung separat prüfen. Die getestete WAV-Konvertierung belegt keine Kompatibilität mit jedem Format. Keine automatische Profilauswertung, keine Modell- oder Stimmenextraktion. Nur statische, explizit verknüpfte Ereignisse verwenden Clips. Bei fehlender Datei gilt die bestehende Sprachlogik. Das Befehlsmodul ist standardmäßig aus und unterscheidet bei Aktivierung keine Prozesse desselben Windows-Benutzers. Im Spiel weiter keine Freigabe. Frühere offene Punkte bleiben bestehen.

Tutorial und Hilfesuche im frischen Profil testen. AURORA mit zulässiger Originalaufnahme vorhören und normale Ansage ohne Aufnahme gegenprüfen. VoiceAttack mit eigenem leerem Profil laut TESTSTART.txt testen. Danach offene T2-Arbeiten einschließlich Stimmprofilverwaltung und Warnsystemprüfung fortsetzen.

---

# CLIN Flight Assist 0.5.7 · Desktop T2 · Fehlerkorrekturen 1 · 20.12.2026

Unveröffentlichte Testversion auf Basis des archivierten Desktop-T1-Quellstands. Der Arbeitsordner stimmt vor den Änderungen mit dem T1-Archiv überein. Kein aktueller main-Abgleich. DEPLOY.cmd und .github/workflows fehlen in dieser Kopie. Im Hauptrepository separat erhalten. Keine Commits, Pushes oder Tags. CLIN_MASTER_ERGAENZUNG_T2.md gilt weiter. Diese Statusmeldung hat Vorrang vor früheren Statusmeldungen.

| Aufgabe | Stand im Quellcode |
|---|---|
| T2-01 | Implementiert. Getrennte Widget-Sperren, native Fenster-Treffertests, temporäre Griff-Fläche, Positionsmodus, integrierte Beispielansicht und getrennte Deckkraft. Windows-Test ausstehend. |
| T2-02 | Implementiert. Leere Auswahlroutine durch Wechsel der ersten Gruppe ersetzt. Merkt Modullisten je Vorlage. Zusatzgruppen behalten ihre eigene Auswahl. |
| T2-03 | In Entwicklung. Modell-, Stimmen- und Warnungstest verwenden den Entwurf. Direkter Vergleich mit ausgeschalteten Effekten, Testtext und deutlichere Filter, Sättigung und Verzögerung. T1 verarbeitete im Ansageeditor bereits PCM nach dem Cache. Exakte Ursache des subjektiven Höreindrucks offen. |
| T2-04 | Implementiert. Dateidialog speichert Pfad und LogLesen direkt, ohne weitere Entwürfe zu speichern. Automatische Suche bei leerem Pfad. |
| T2-05 | In Entwicklung. Abgedockte Fenster ohne Standardtitelleiste, Rand zum Skalieren, Andocken und Sperren im Fenster. Vollständige optische Angleichung offen. |
| T2-06/07 | In Entwicklung. Hörprobe direkt bei den Reglern, Anzeige von Profil und Stärke sowie Hinweis zur Tempoübernahme. Tempoübernahme selbst war korrekt. |
| T2-08 | Implementiert. Manuelle Auswahl eingeklappt, Automatik und Kennzeichnung ergänzt. Vorhandene Flugphasen- und Warnregeln unverändert. |

T1 vor Änderungen 298 PASS. T2 mit zwei CLIN-JSONL-Dateien und Game(1).log 318 PASS, ohne externe Daten 314 PASS. 20 neue Prüfungen zu Sperrzuständen, Fensterflags, Modullisten, Protokollpfaden, Konfigurationsspeicherung und synthetischen PCM-Signalen. Protokolle in T2-Tests.txt und T2-Tests-ohne-Replays.txt.

Windows-Test-DLL mit CLIN_DESKTOP_TRIAL über Roslyn unter Linux kompiliert. Generierte WPF- und Protobuf-Dateien und Ressourcen aus dem vorhandenen Build verwendet. App.xaml und MainWindow.xaml gegen diesen Stand identisch. CS1701-Warnungen zu Google.Protobuf siehe T2-Compiler.txt. Kein frischer Restore, MSBuild-Publish, Installerlauf oder Windows-Praxistest. Für eine eigene getrennte Testversion beim Publish -p:DefineConstants=CLIN_DESKTOP_TRIAL verwenden. Ohne Symbol wird der reguläre Datenpfad angesprochen.

Die Windows-Fensterinteraktion, Monitorwechsel, Klickdurchleitung über dem Spiel, Audio mit realen Modellen, Skriptstart und Langzeitbetrieb sind offen. Im automatischen Suchmodus wird bei mehreren Zweigen die jüngste gefundene Datei gewählt und weiter überwacht. Ein fest gewählter fehlender Pfad wartet auf Wiederkehr. Beim Wechsel des Installationsorts neu wählen oder das Feld leeren. Für das Fenster „Nur im Spiel“ beim Platzieren den Bearbeitungsmodus nutzen.

Die historischen offenen Punkte gelten weiter, insbesondere Sauerstoff im Hangar ohne passendes Replay, Synthesizerfehler ohne Modell-ID, Finanzansagen, Touchdown, lange Verläufe und parallele Starts. Automatische Tests sind keine Benutzerabnahme.

Als Nächstes TESTSTART.txt auf Windows ausführen. Widgetbewegung, aktive Layouts, Game.log nach Neustart und Hörvergleich mit HFC zuerst prüfen. Offene Arbeiten umfassen die vollständige Stimmprofilverwaltung mit Speichern unter und Migration, Copilot-Untermenüs, freie Rasteranordnung, Designabgleich und die aus T1 übernommenen Warn- und Sprachprüfungen. Keine Veröffentlichung ohne Benni.

---

# CLIN Flight Assist – Übergabe Desktop T1

**Dieser Stand hat Vorrang vor den historischen Freigabe- und Statusangaben im Anhang.**

Benni hat die Programmierung freigegeben. Keine Veröffentlichung freigegeben. Arbeitsbasis ist der lokal vorliegende Quellstand 0.5.7 Voice, abgeglichen mit verifyVoice. Der Live-Branch wurde nicht abgefragt. DEPLOY.cmd und .github/workflows fehlen in dieser Quellkopie. Im Hauptrepository erhalten. Keine Commits, Pushes oder Tags.

| Bereich | Ergebnis |
|---|---|
| Sauerstoff | Filter und Aktualitätsprüfung implementiert. Die konkrete Ursache des Hangaralarms ist offen. |
| Finanzansage | Englische und deutsche Standardansage einschließlich direkter Piper-Lautschrift und Millionengruppen implementiert. Ausgelöst wird wie bisher der Kontostand nach einer Buchung. |
| Sprachstudio | Vorschau für Betrag, Höhe und Zeit, HFC-VTOL-Standards, konfigurierbare Ersatzstimme und ONNX-Probe vor Aktivierung implementiert. |
| Mehrfachstart | Lokaler benannter Mutex und Aktivierungsereignis pro Benutzer und Sitzung implementiert. Ältere Versionen ohne Sperre bleiben unabhängig. |
| Oberfläche | Neun Navigationsgruppen, zusätzliches Instrumentenbrett, Zeitverläufe, sieben Layoutvorlagen, gruppierte und einzelne Fenster, Sperre und Speicherung implementiert. Visuelle Abnahme offen. |
| Widgets | Uhr und Quantum mit Aus/A/B/C, Vorschau, Monitorwahl, Hotkeys, Sperren, Darstellung und Klickdurchleitung im Code. Windows und Spielbetrieb ungeprüft. |
| Bestand | Vorhandene Ansichten, SDK-Verbindung, Buchung, Installer und Buildskripte erhalten. TESTSTART.txt beschreibt das separate Testprofil. |

## Prüfstand

298 PASS mit beiden CLIN-JSONL-Aufzeichnungen und Game(1).log, 294 PASS ohne externe Daten. Vor den Änderungen 252 PASS mit externen Daten. 46 neue Prüfungen in PanelTests.cs. Sie prüfen Logik und Zeichenfolgen. Keine WPF-Interaktion oder Sprachqualität getestet. Einzelprotokoll siehe T1-Tests.txt.

Neun Prüfbereiche gesichtet. Sauerstoff erhielt neue Tests für Einzelwerte, Ausfälle, Bestätigung und Erholung. Bestehende Prüfungen für H₂ und Quantum-Treibstoff (Schwellen und leere Tanks), Schilde (Abfall und Erholung), Triebwerke und Energie (Zustandswechsel), PROX (Priorität), Radarhöhe (ungültige Messwerte) und Sinkrate (Vorrang und Flugphase) liefen durch. Keine neuen Schwellen für diese acht Bereiche. Keine praktische Vollabnahme.

.NET SDK 8.0.408 unter Linux, direkter Roslyn-Aufruf gegen vorhandene .NET-8- und Windows-Assemblies, generierte Protobuf-/WPF-Quellen und eingebettete Ressourcen des identischen XAML-Stands. Compilerwarnungen CS1701 bei Google.Protobuf für System.Runtime, System.Collections und System.Memory. Windows-DLL mit CLIN_DESKTOP_TRIAL kompiliert. Für regulären Build nach Paketrestore die vorhandenen Skripte in einer separaten Kopie verwenden. Für das getrennte Testprofil beim Publish zusätzlich -p:DefineConstants=CLIN_DESKTOP_TRIAL setzen. Ohne dieses Symbol gilt der reguläre Datenpfad.

## Offene Punkte

Die zwei Replays enthalten durchgehend Sauerstoff 1 von 1. Der gemeldete Hangarfall ist nicht reproduziert. Ein abrupter Sprung aus über 50 % auf höchstens 25 % in atembarer Umgebung oder auf null braucht einen zweiten gültigen Messpunkt binnen zwei Sekunden. Das kann die Meldung um ein Messintervall verzögern. Persistente falsche Werte können weiterhin auslösen. Keine ortsabhängige Stummschaltung.

Der konkret gemeldete Synthesizerfehler ist ohne das betroffene Modell und dessen Fehlermeldung offen. Keine ONNX-Modelle im Arbeitsstand. Download, Audio, persönliche Vorlagen und Touchdown-Hörtest offen. Bei deaktiviertem Ersatz kann Piper-Freitext ohne eSpeak NG stumm bleiben. Dynamische Zahlenausgabe außerhalb von Kontostand, Zeit und vorhandenen Höhen-/Boost-Vorlagen ist noch unvollständig.

Die neue Oberfläche ist ein Zwischenstand. Freies Raster per Drag-and-drop, vollständige visuelle Angleichung, Übersetzungen, Verlaufslücken bei Langzeitdarstellung, Verbrauchsableitung und Instrumentenvollbild bleiben zu prüfen bzw. auszubauen. Reihenfolge über Pfeile, Fenster über Titelleiste. Sitzungsverlauf im RAM auf 172800 Punkte beschränkt. Keine bestätigte Fluglage. SDK- und Overlay-Kompatibilität, DPI, Windows-Klickdurchleitung und konkurrierende Starts offen. Kein frischer Paketrestore, MSBuild-Publish oder Installerlauf.

## Fortsetzung

Zuerst Windows-Start und zweite Instanz sowie Stimmtest nach TESTSTART.txt. Bei Problemen genaue Modell-ID und Fehler aus der Aktivierungsprobe erfassen. Den Hangarfall mit einer zeitlich passenden SDK-Aufzeichnung erneut prüfen. Weitere Arbeit an dynamischen Ansagen, Telemetrie, Anzeigen und Bedienung gemäß Master G/H. Desktop-Vorschau unabhängig testen. Vor einem Ingame-Test aktuelle RSI-Regeln und Kompatibilität prüfen. Anschließend normaler Windows-Build und Regression mit gesicherten Bestandsdaten. Keine Veröffentlichung ohne Benni.

---

# Anhang · Vorherige Übergabe und verbindliche Anforderungen

# CLIN Flight Assist – Master-Übergabe

# Verbindlicher Aktualisierungsstand – 20.12.2026

Diese vollständige Übergabe ersetzt die Projektdatei vom 19.12.2026. Die nachfolgenden aktuellen Entscheidungen haben Vorrang vor widersprechenden älteren Kapiteln. Die ursprüngliche Spezifikation bleibt darunter als Bestandsschutz und fachliche Referenz erhalten. Historische Anforderungen sind nicht automatisch aktuelle Implementierungsaufträge.

**Aktualisierung: vollständiger angenommener Entwicklungsumfang einschließlich gruppierbarer Module, Sauerstoff-Fehlwarnung, Finanz-Sprachausgabe und zusätzlicher Warnsystemprüfung (Abschnitt H). Programmierfreigabe ausstehend.**

## A. Übernahme und tatsächlicher Versionsstand

- Produkt: CLIN Flight Assist, Windows 11, WPF/.NET 8, Star Citizen Alpha 5.0, lokale SDK-Telemetrie (127.0.0.1:2942).
- Repository: https://github.com/Shallie-ctrl/CLIN-Flight-Assist ; lokaler Ordner `C:\CLIN-Flight-Assist`, Branch `main`.
- Letzte bestätigte Veröffentlichung: **v0.5.6**, Commit `951b788`, Tag `v0.5.6`, GitHub Actions Tag-Run `50539470065` erfolgreich. Installer und SHA256 veröffentlicht. Release: https://github.com/Shallie-ctrl/CLIN-Flight-Assist/releases/tag/v0.5.6
- **v0.5.7 Voice ist eine unveröffentlichte Testversion**, keine freigegebene Veröffentlichung. Der Benutzer testet das kleine Binärupdate im App-Ordner. Der Quellcode im lokalen Hauptrepository kann noch v0.5.6 sein. Nicht blind neu bauen und dadurch die Testversion überschreiben.
- Relevante frühere Pakete: `CLIN-Flight-Assist-0.5.7-Voice.zip` (Quellcode/Patch), `CLIN-0.5.7-Voice-Update.zip` (vier App-Binärdateien). Vollständige Windows-ZIP war wegen Speicher-/Downloadproblemen nicht zuverlässig lieferbar. Kleine Pakete oder eindeutig anwendbare Patches bevorzugen.
- Vor jeder Codeänderung aktuellen Quellcode und Dokumentation beschaffen und prüfen. Nicht aus dieser Übergabe allein behaupten, dass Code existiert oder Tests bestanden wurden. In dieser Dokumentaktualisierung wurde der aktuelle v0.5.7-Quellcode nicht erneut geprüft und kein Build ausgeführt.
- Früher berichtete Tests: v0.5.4 206 automatische Tests plus Replays, v0.5.5/v0.5.6 223, v0.5.7 Voice 252. Diese Zahlen sind historische Berichte, keine neuen Testergebnisse. Windows-Praxistests bleiben gesondert nachzuweisen.
- Bei Übernahme versehentlich in den Repository-Stamm kopierte Test-Binärdateien prüfen; nicht ungeprüft committen oder löschen. App-Backup und Benutzerdaten schützen.

## B. Entscheidungen seit der alten Übergabe

| Bereich | Aktueller Status / verbindliche Entscheidung |
|---|---|
| v0.5.6 | Veröffentlicht; vollständige Funktionsabnahme nicht automatisch gegeben |
| Start-/Landewarnungen | Filter und Flugphasenerkennung laut bisheriger Entwicklung implementiert; echte Gefahrenwarnungen erhalten; weitere Praxistests |
| Flight Procedures | Sichtbarer Reiter auf ausdrücklichen Benutzerwunsch entfernt; Makros und Eingabeüberwachung deaktiviert; vorhandenen ruhenden Code nicht unnötig löschen oder reaktivieren |
| Checklisten und Schiffsprofile | Erhalten; Standardprofile, automatische Auswahl, manuelle Übersteuerung und individuelle Profile schützen |
| Finanzen | Automatische lokale Buchung von Kontostandsänderungen laut bisheriger Entwicklung integriert; Live-Kontostand und automatische Buchung separat schaltbar; tatsächliche Gründe/Absender/Empfänger nicht erfinden |
| Icon | `CLIN_FlightAssist_Ship.ico` ist verbindlich, Raumschiff-Silhouette statt künstlichem Horizont; Tray, Taskleiste, Fenster, EXE, Installer und Verknüpfungen |
| Quantum | Visuelle ETA, Restzeit, Gesamtdauer, Distanz und Fortschritt erhalten; standardmäßig nur eine geschätzte Reisezeitansage zu Beginn |
| v0.5.7 Voice | In Testphase; Fehler offen, keine Veröffentlichung |
| Single Instance | Angenommen, noch nicht implementiert |
| Widget-System | Angenommen, noch nicht implementiert |
| Originale RSI-Bordcomputerstimme | Anfrage durch Benutzer versendet; Antwort ausstehend; Nutzung/Verteilung/Cloning ohne geklärte Erlaubnis blockiert |

Finanzdaten laut bisherigem Stand unter `%LOCALAPPDATA%\CLIN\FlightAssist\finance-v2.json` mit Backup; tatsächlichen Pfad im Code prüfen. Migration, Deduplizierung, manuelle Korrekturen, Kategorien, Notizen, Suche, Filter, Import/Export und bestehende Schalter erhalten. Keine automatische Identifikation von Transferpartnern ohne verlässliche Daten. ATC-Freigabe nur bei belegtem Game.log-Ereignis; Wiederöffnung eines bereits zugewiesenen Hangars ist keine neue Freigabe. Einzelne Türen/Rampen, Hangarnummer, Questdistanz, vollständige Ruf-/Blaupausendaten weiterhin nur bei bestätigter Schnittstelle.

## C. Voice – aktuelle Abnahme und offene Fehler

Bisherige v0.5.7-Entwicklung: HFC bleibt erhalten; zusätzliche Piper-Stimmen Amy, Lessac, Jenny (jenny_dioco), Cori und Alba, Download bei Bedarf, Lizenzprüfung je Modell; Klangprofile Original, Flight Computer, Starship, Radio, Custom; Lautstärke, Tempo, Tonhöhe, Effektstärke, Pause, Vorschau, Import/Export, individuelle Texte und IPA, Platzhalter und Rücksetzen. Tatsächlichen Umfang im Code prüfen. Neue Stimmen und Effekte nicht als akustisch abgenommen behandeln.

**Gemeldete Fehler (20.12.2026):** zuletzt hinzugefügter Sprachsynthesizer nicht nutzbar; bei Geldtransfer spricht Windows statt ausgewählter Stimme; Zahlenaussprache unzureichend. Ursachen noch nicht verifiziert. Modell-Download, Dateien, Bibliotheken, Engine-Auswahl, Vorschau, Fehlerdiagnose und Fallback prüfen. HFC-Funktion erhalten.

Ziel: alle statischen und dynamischen Ansagen durch dieselbe zentrale Sprachsteuerung, ausgewählte Stimme und Klangprofile. Kein stiller Wechsel zur Windows-Stimme; Windows-Fallback als ausdrücklich aktivierbare Notfalloption vorsehen. Kritische Warnungen behalten Priorität. Dynamische Beträge, Höhen, Entfernungen, Geschwindigkeiten, Prozentwerte und Zeiten sprachabhängig in ausgeschriebene Zahlen umwandeln, ohne Genauigkeitsverlust oder Änderung der gespeicherten Werte. Beispiele: 500 → five hundred credits; 1.250 → one thousand two hundred and fifty credits; 1.500.000 → one million five hundred thousand credits. Vorschau dynamischer Ansagen mit frei eingegebenen Testwerten ohne echte Buchung vorsehen. Diese Nachbesserungen sind verbindlich angenommen; noch nicht umgesetzt oder praktisch abgenommen.

Quantum: einmalige geschätzte Dauer am Anfang, auch bei verspätet eintreffender ETA; keine standardmäßigen Restzeit- oder Abschlussdaueransagen, einzeln schaltbar. Startansage und Daueransage nicht überlappen; bisher vorgeschlagene Standardpause 300 ms, zentrale Queue. Kalibrierung, Start, Ende und Abbruch bleiben getrennt. Visuelle Werte nicht entfernen. Bei fehlender ETA keine erfundene Dauer; bei Abbruch keine falsche Ankunft.

### Verbindliches HFC-Aussprachewörterbuch

| Begriff | IPA für HFC | Status |
|---|---|---|
| VTOL | `ˈviːtɑːl` | Akustisch abgenommen |
| Enabled | `ɛnˈeɪɪbəld` | Akustisch abgenommen |
| Disabled | `dɪsˈeɪɪbəld` | Akustisch abgenommen |
| VTOL enabled | `ˈviːtɑːl ɛnˈeɪɪbəld.` | Akustisch abgenommen |
| VTOL disabled | `ˈviːtɑːl dɪsˈeɪɪbəld.` | Akustisch abgenommen |
| Touchdown | Original `tˈʌtʃdˌaʊn.` | Offen |

Touchdown: Down klingt zu kurz bzw. wie „dawn“ statt „dauwn“, Touch darf nicht verschluckt werden. `tˈʌtʃ dˈɑʊn.` kam näher, aber noch nicht richtig. Zuletzt vorgeschlagene, nicht abgenommene Varianten: `tˈʌtʃ dˈɑun.`, `tˈʌtʃ dˈɑʊwn.`, `tˈʌtʃ dˈɑuwn.`. Keine davon als Standard festlegen, bis Benutzer Hörtest bestätigt.

Abgenommene HFC-Varianten sind engine-spezifische Anpassungen, nicht zwingend linguistisch standardisierte IPA. In allen passenden Ansagen konsistent einsetzen, als neue Werkseinstellungen hinterlegen, persönliche Änderungen nicht überschreiben. Andere Stimmen separat testen. Original-Lautschrift und Reset-Funktion erhalten.

## D. Single Instance (angenommen)

Pro Windows-Benutzer/Sitzung nur eine laufende CLIN-Instanz, auch bei verschiedenen Installationspfaden/Testversionen. Zweiter Start aktiviert vorhandenes Fenster, auch minimiert oder im Tray. Vorgeschlagene Technik: benannter Mutex und Named Pipe mit sauberer Fehlerbehandlung. Keine doppelten SDK-Verbindungen, Sprachqueues oder Finanzbuchungen. Kein erzwungenes Beenden beim normalen Start; kontrollierter Updater-Neustart, Autostart und Wiederanlauf nach Absturz testen. Noch nicht implementiert.

## E. Modulares Ingame-Widget-System (vollständig angenommen)

Eigenen Reiter **Widgets** ergänzen. Externe transparente Windows-Fenster innerhalb derselben CLIN-Instanz, keine Änderung des Spiels. Quantum und lokale Uhr unabhängig aktivierbar, jeweils Auswahl **Aus / A / B / C**. Bestehende Bordcomputeranzeige und Ansagen bleiben unverändert nutzbar.

### Quantum Flight Widget

- A – minimalistisch (vorgeschlagenes Standardlayout bei Aktivierung): Titel QUANTUM TRAVEL, großer Countdown, Fortschrittsbalken und Prozent.
- B – Bordcomputer: CLIN-Titel, Restzeit, Fortschritt, vergangene Flugzeit, geschätzte Gesamtdauer, voraussichtliche Ankunftszeit, Restdistanz.
- C – ultra-kompakt: `QT ◈ 02:17 | 48 %` (Beispielwerte).
- Automatisch bei Quantum-Start einblenden, nach Ende/Abbruch ausblenden; einzeln konfigurierbar. Einzelanzeigen schaltbar. Vorhandenes ETA-Modell wiederverwenden, keine zweite unabhängige Berechnung. Fehlende/alte Daten sichtbar als nicht verfügbar behandeln.

### Local Clock Widget

- A – minimalistisch: LOCAL TIME und HH:mm.
- B – mit Datum: CLIN · LOCAL TIME, HH:mm:ss, Wochentag und Datum.
- C – ultra-kompakt: `◷ 19:42` (Beispielwert).
- Lokale Windows-Systemzeit, **24-Stunden-Format**, automatische Zeitzonen-/Sommerzeitbehandlung; Sekunden, Datum und Wochentag einzeln schaltbar. Unabhängig von SDK und Quantum-Flug.

### Gemeinsame Einstellungen und Bedienung

- Jedes Widget frei verschiebbar, skalierbar, sperrbar; Position und Einstellungen dauerhaft speichern.
- Gesperrt: kein Verschieben, keine Fokusübernahme, Mausklicks an Spiel durchreichen. Entsperrt: Position/Größe bearbeiten. Globale Sperre und globales Ausblenden ergänzen.
- Transparenz, Hintergrund und Rahmen ein/aus, Schriftfarbe (Standard bestehende CLIN-Farbe), Größe, Monitor, Layout, einzelne Inhalte und Tastenkürzel zum Ein-/Ausblenden.
- Vorschau ohne Spiel, Option nur bei aktivem Spiel anzeigen; Monitorwechsel, unterschiedliche DPI, Auflösungen und Wiederherstellung sichtbarer Positionen berücksichtigen.
- Standardmäßig keine ungefragte Überlagerung bei Bestandsinstallationen; Aktivierung durch Benutzer (konservative Empfehlung für Bestandsschutz, noch nicht ausdrücklich als Default abgenommen).
- Spätere mögliche Widgets (noch nicht als Umsetzung beauftragt): Landehöhe/Sinkrate, Fahrwerk/VTOL, Warnungen, ATC, Boost, Finanzen, Missionen.

### Sicherheits- und Testgrenze

Nur externes Windows-Overlay, keine DLL-Injection, kein Hooking des Spiels, keine Spielspeicher- oder Spieldateimanipulation, keine Anti-Cheat-Umgehung. Zulässigkeit anhand aktueller offizieller RSI/CIG-Regelungen prüfen, bevor das Overlay im Spiel erprobt oder freigegeben wird. Randloser Fenstermodus ist ein technischer Ansatz, keine bestätigte Kompatibilität; exklusives Vollbild und Anti-Cheat noch offen. Bei Blockade unabhängige Widget-Vorschau und Uhrfunktion außerhalb des Spiels weiterentwickeln. Keine automatischen SDK-Aktionsketten.

## F. Nächster Entwicklungsblock und Abnahme

1. Aktuellen v0.5.7-Quellcode, Dokumente, Tests und vorhandene Binärversion abgleichen; fehlende Dateien benennen.
2. Sprachsynthesizer-Fehler reproduzieren und diagnostizieren; alle dynamischen Ansagen einschließlich Finanztransfer über ausgewählte Engine prüfen; Zahlenaufbereitung und Vorschau umsetzen; abgenommene HFC-Standards migrationssicher übernehmen.
3. Single-Instance-Schutz ergänzen; bestehende Finanz-, SDK-, Tray- und Updater-Funktionen regressionsprüfen.
4. Angenommenes Widget-System modular ergänzen, Sicherheitsprüfung und praktische Kompatibilitätstests getrennt dokumentieren. Unabhängige Arbeiten bei Blockaden fortsetzen.
5. Automatische Tests, Windows-Build, praktische Hörtests und Overlay-Tests durchführen; fehlende Testumgebung ausdrücklich benennen. Tests für große/negative/Nullbeträge, Sprache, Fallback, doppelte Instanzen, ETA-Abbruch, fehlende Telemetrie, Uhrformat, Widget-Sperre, Klickdurchleitung, DPI, Neustart und gespeicherte Einstellungen vorsehen.
6. Nach jedem Block `CLIN_MASTER_UEBERGABE.md`, `PROJECT_STATUS.md`, `ROADMAP.md`, `CHANGELOG.md`, `KNOWN_ISSUES.md`, `SDK_CAPABILITIES.md`, `TEST_RESULTS.md` aktualisieren. Vollständige verwendbare Dateien oder anwendbare Patches liefern. Keine ungefragten Pushes, Tags oder Releases. v0.5.7 erst nach Fehlerbehebung und Benutzerfreigabe veröffentlichen.

Die Reihenfolge ist eine Arbeitsplanung, keine Behauptung über bereits erfolgte Umsetzung. Bei „Weiter“, „Code weiter“ oder „Dann los“ tatsächlich am Quellcode arbeiten, nicht erneut konzipieren. Bestandsschutz hat oberste Priorität.

## G. Verbindliche UI-Weiterentwicklung – nachträgliche Entscheidungen vom 20.12.2026

**Programmierfreigabe steht ausdrücklich noch aus.** Der Benutzer möchte zuerst diese Übergabe ins Projekt laden und danach sein Go geben. Bis dahin keine Quellcodeänderungen, Builds oder Veröffentlichungen. Die folgenden Entscheidungen ergänzen A–F und haben bei Widersprüchen Vorrang. Bestandsschutz gilt insbesondere für funktionierende Systeme: UI und Darstellung modular ändern, nicht die funktionierende Fachlogik ersetzen.

### G.1 Design und Navigation (angenommen)

Verbindliche visuelle Grundlage ist das vom Benutzer ausgewählte Bild `Futuristisches Telemetrie-Dashboard im Weltraum.webp`. Dunkles Cockpit-Design, dezente bronzefarbene Akzente in originaler CLIN-Farbe #897257, originale Schriftgestaltung und vorhandene CLIN-Logos/abgenommenes Schiffssymbol beibehalten; generierte Ersatzlogos nicht übernehmen. Klare Abstände, gut lesbare Werte, einheitliche Bedienelemente, wenig unnötige Rahmen. Kompakte Verbindungs-/Statusleiste, einklappbare linke Navigation, kontextbezogene Untermenüs statt überladener Reiter. Alle vorhandenen Funktionen und Einstellungen erreichbar halten.

| Hauptmenü | Inhalt |
|---|---|
| Cockpit | Hauptübersicht, Warnungen, Schiffsstatus |
| Telemetrie | Flugdaten, Systeme, Navigation, Live-Diagramme |
| Bordcomputer | Quantum Travel, ATC, Checklisten |
| Copilot | Ansagen, Warnungen, Höhenansagen, Sprachsynthese, Aussprache |
| Schiffsprofile | Standardprofile, eigene Profile, Schiffszuordnung |
| Widgets | Quantum, lokale Uhr, Overlay-Einstellungen |
| Verwaltung | Finanzen, Missionen, Ruf, Blaupausen |
| Diagnose | SDK-Inspector, Game.log, Ereignisse, Aufzeichnungen |
| Einstellungen | Allgemein, Darstellung, Verbindungen, Datensicherung, Updates |

Die weiteren generierten Mockups für Cockpit, Copilot, Schiffsprofile, Widgets, Verwaltung und Bordcomputer sind gestalterische Inspiration; Benutzer erlaubt gestalterische Ausarbeitung, aber keine neuen unbestätigten Funktionen allein aufgrund der Bilder. Diagnose und Einstellungen im selben Stil ausarbeiten. Insbesondere zeigt das Bordcomputer-Mockup irrtümlich PC-Monitoring statt der vereinbarten Inhalte; maßgeblich ist die Tabelle. Keine Live-Spielkamera, erfundenen Komponenten, automatisch erkannten Fracht-/Transferdetails, Sprachkommandos oder Spiel-Schnellaktionen aus den Bildern ableiten. Alle Beispielwerte sind fiktiv. Keine Wiederaktivierung entfernter Flight Procedures/Makros. Originale Assets nur mit geklärten Nutzungsrechten.

### G.2 Grafische Telemetrie (angenommen, Datenverfügbarkeit teilweise offen)

Modulare Instrumente für Geschwindigkeit, Radarhöhe, absolute Höhe, Vertikalgeschwindigkeit, Boost, Flugphase, SCM/NAV, Fahrwerk, VTOL, Triebwerke, Türen, Treibstoff, Schilde und Fluglage (künstlicher Horizont nur bei bestätigten Lagewerten). Künstlicher Horizont als Instrument ist unabhängig vom verbindlichen Raumschiff-Icon. Skalen, digitale Werte, Balken und Statusindikatoren passend zur jeweiligen Messgröße. Keine fehlenden Werte als Null oder Normalzustand darstellen. SDK-Inspector als separates technisches Rohdatenwerkzeug erhalten.

Live-Diagramme für Geschwindigkeit, Höhe, Radarhöhe, Vertikalrate, Boost, Treibstoffverbrauch, Quantum-Geschwindigkeit und Restzeit, jeweils nur bei verifizierter Datenbasis. Zeitfenster 30 s, 1 min, 5 min, 15 min, gesamte Aufzeichnung. Individuelle Diagrammauswahl, Einheitenumrechnung, Vollbild und Zweitmonitor. Datenlücken kenntlich machen; keine erfundenen Messwerte. Bestehende Aufzeichnungen und Warnlogik unverändert erhalten.

### G.3 Abdockbare Module und Layouts

Angenommen: Instrumente frei verschieben, skalieren, ausblenden, sperren, Layout speichern und zurücksetzen, schiffsspezifische Layouts, Modulbibliothek, einzelne Telemetriemodule abdocken und wieder andocken. Separate Fenster auf beliebigen Monitoren, optional immer im Vordergrund, gespeicherte Position/Größe und Sperre. Weiterbetrieb bei minimiertem Hauptfenster im Tray. Eine gemeinsame Telemetriequelle, keine zweite CLIN-Instanz, keine doppelte Sprachqueue oder Finanzbuchung. Abdocken meint ausschließlich UI-Fenster, nicht Schiffsaktionen.

Gruppierung mehrerer Module in einem Fenster und Layout-Vorlagen Standard, Cockpit, Landing, Quantum, Systeme, Minimal, Benutzerdefiniert sind verbindlich angenommen. Gruppen gemeinsam abdocken, verschieben, skalieren, sperren, speichern, wieder auflösen und andocken können. Fenster bei Monitorverlust/DPI-Wechsel wieder sichtbar machen. Schließen eines Moduls darf keine Fachfunktion abschalten. Layout-Reset darf keine anderen Einstellungen oder Daten löschen. Ingame-Overlays bleiben getrennt von normalen abdockbaren Desktopfenstern; Abschnitt E gilt unverändert. Weitere Ingame-Widgets nur nach gesonderter Freigabe und Sicherheitsprüfung.

### G.4 Umsetzung nach ausdrücklichem Go

Zuerst tatsächlichen aktuellen Quellcode und Dokumentation prüfen (A/F). Voice-Fehler, Single Instance und Widget-Aufgaben bleiben bestehen. UI in zusammenhängenden, regressionsgeprüften Schritten ergänzen: gemeinsame Navigation und Styles, vorhandene Ansichten einbinden, grafische Telemetriemodule und Layoutpersistenz, Fenster-Docking, Widget-Verwaltung, übrige Ansichten. Bestehende Datenmodelle, Dienste, Einstellungen, Profile, Sprachsteuerung, Finanzbuchung, SDK, Tray, Updater, Installer und Deployment erhalten. Keine unnötigen Refactorings. Bei technischen Blockaden unabhängige Aufgaben weiterführen. Tests für Erreichbarkeit aller bisherigen Funktionen, Einstellungen/Migration, Layoutspeicherung, Sperren, Abdocken/Wiederandocken, mehrere Monitore/DPI, Tray, fehlende/veraltete SDK-Daten, Ressourcenverbrauch und Regressionen. Praktische Windows- und Overlay-Tests separat nachweisen. Alle sieben Projektdokumente nach Entwicklungsblöcken aktualisieren.

Status: Menüstruktur, grafische modulare Telemetrie und Abdocken angenommen; ausgewähltes Telemetrie-Mockup als Designgrundlage angenommen; weitere Mockups als Inspiration erstellt; Umsetzung und Tests ausstehend. Aktueller v0.5.7-Quellcode wurde für diese reine Dokumentaktualisierung nicht erneut geprüft. Keine neue Version oder Veröffentlichung. Die Programmierfreigabe muss nach dieser Übergabe ausdrücklich erfolgen; frühere allgemeine Weiter-Befehle ersetzen sie nicht.

## H. Abschließende Umfangsfreigabe und Fehlerberichte – 20.12.2026

Der Benutzer hat sämtliche in A–G beschriebenen aktuellen Entwicklungsaufgaben einschließlich der zusätzlichen Warnsystemprüfung angenommen. Dies ist die verbindliche Umfangsfreigabe, nicht die ausdrücklich noch ausstehende Freigabe zum Programmieren. Keine erneute Konzeptdiskussion oder Einzelzustimmung für diese Aufgaben verlangen. Historische, verworfene oder sicherheitsbedingt gesperrte Funktionen bleiben davon unberührt.

### H.1 Oxygen critical – Fehlwarnung im Hangar

Benutzerbericht: Beim Betreten des eigenen Hangars ertönt eine kritische Sauerstoffwarnung, obwohl kein Sauerstoffmangel vorliegt. Beleg: `image(20261220-084238).webp`, Ereignisprotokoll 09:41:54 `Oxygen critical · en_US-hfc_female-medium`. Um 09:20:46 waren Flugansagen wegen fehlender Fahrzeugdaten pausiert. Das Protokoll belegt die Ansage, nicht den auslösenden SDK-Wert. Ursache unbekannt; fehlende, ungültige, veraltete oder kurzzeitig fehlerhafte Telemetrie beim Kontextwechsel ist lediglich eine Hypothese.

- Tatsächliche Sauerstoffquelle, Einheit, Gültigkeit, Aktualität, Kontext und Warnregel im aktuellen Quellcode und SDK prüfen. Bei Bedarf gezielte Aufzeichnung beim Betreten/Verlassen des Hangars anfordern.
- Keine pauschale Deaktivierung im Hangar oder auf Stationen. Bei tatsächlich kritischem Sauerstoffmangel auch dort unverzüglich warnen, soweit zuverlässige Daten vorliegen.
- Fehlende/ungültige Werte nicht als Null interpretieren; Kontextwechsel und kurzzeitige Messfehler gezielt behandeln, ohne echte kritische Zustände zu verzögern. Warnstatus bei bestätigter Erholung korrekt zurücksetzen.
- Regressionstests: normaler Hangar, Station, Schiffsein-/ausstieg, Datenverlust, ungültige/veraltete Werte, kurzer Messfehler, echter kritischer Zustand einschließlich Hangar, Erholung und erneute Warnung.
- Status: Fehler gemeldet, Korrektur angenommen; Ursache, Implementierung und Tests offen.

### H.2 Finanzansagen und Sprachsynthese

Derselbe Screenshot zeigt um 09:15:25 `Kontostand 1309854 · Microsoft Zira Desktop`, während andere Ansagen HFC verwenden. Dies bestätigt die abweichende Engine im Protokoll, nicht ihre technische Ursache. Geldtransfer und Kontostand ausdrücklich gemeinsam prüfen, ebenso alle weiteren dynamischen Ansagen. Abschnitt C vollständig umsetzen: zuletzt ergänzten Synthesizer diagnostizieren, einheitliche ausgewählte Stimme/Klangprofil, kein stiller Windows-Fallback, sprachgerechte Zahlenaussprache, dynamische Vorschau, HFC-Wörterbuch migrationssicher übernehmen, Touchdown akustisch optimieren. Gespeicherte Finanzwerte, Buchungslogik und individuelle Aussprache unverändert schützen. Fehlerbehebung angenommen, noch nicht implementiert oder getestet.

### H.3 Zusätzliche verbindliche Warnsystemprüfung

| Warnsystem | Prüfauftrag | Status |
|---|---|---|
| Sauerstoff | Fehlwarnungen, Kontext, Gültigkeit | Angenommen |
| Wasserstoff | Füllstand, Warnschwellen | Angenommen |
| Quantum-Treibstoff | Füllstand, Warnschwellen | Angenommen |
| Schilde | Status, kritische Zustände | Angenommen |
| Triebwerke | Status, Fehlermeldungen | Angenommen |
| Energieversorgung | Plausibilität der Warnungen | Angenommen |
| Kollisionswarnungen | Unberechtigte Warnungen, echte Gefahr erhalten | Angenommen |
| Flughöhe | Ungültige Messwerte | Angenommen |
| Sinkgeschwindigkeit | Flugphasenabhängige Warnungen | Angenommen |

Prüfauftrag bedeutet keine pauschale Neuentwicklung aller Regeln. Nur nachgewiesene Fehler korrigieren, funktionierende Systeme und Einstellungen erhalten. Fehlende SDK-Unterstützung dokumentieren, keine Werte oder Warnungen erfinden. Bestehende PROX-, Start-/Lande- und kritische Warnregressionen erneut prüfen.

### H.4 Verbindliche Reihenfolge nach Programmier-Go

1. Aktuellen Quellcode, Dokumentation, Testpaket und Repository-Stand prüfen.
2. Sprachfehler und Sauerstoff-Fehlwarnung diagnostizieren und beheben.
3. Alle Warnsysteme aus H.3 prüfen und nachgewiesene Fehler korrigieren.
4. Single-Instance-Schutz umsetzen.
5. Modulares Fenster- und Widget-System einschließlich Gruppen und aller angenommenen Layouts entwickeln.
6. Navigation und Benutzeroberfläche gemäß G überarbeiten.
7. Grafische Telemetrie und Live-Diagramme umsetzen; verifizierte SDK-Daten verwenden.
8. Sämtliche bestehenden Funktionen und Einstellungen in die neue Oberfläche integrieren.
9. Regressionstests, Windows-Build und praktische Abnahmen durchführen, soweit tatsächlich möglich.
10. Alle sieben Projektdokumente aktualisieren und verwendbare Testversion bereitstellen.

Unabhängige Aufgaben bei Blockaden weiterführen. Keine Veröffentlichung ohne Freigabe. Die aktuelle Dokumentaktualisierung ist kein Entwicklungsblock: kein Quellcode geändert, kein neuer Test ausgeführt, keine Fehlerursache verifiziert. Aktuelle Quellen und tatsächliche Testumgebung müssen vor Umsetzung geprüft werden. Overlay-Zulässigkeit und SDK-Datenverfügbarkeit bleiben offene technische Prüfungen.

**BESTANDSSCHUTZ HAT OBERSTE PRIORITÄT.**

---

# Erhaltene Grundspezifikation vom 19.12.2026

Die folgenden Kapitel bleiben als fachliche Grundlage erhalten. Bei Widersprüchen gelten die Abschnitte A–H oben. Insbesondere sind ältere Planungen zu Flight Procedures/Makros, Versionsstand, Icon und Quantum-Zeitansagen durch die aktuellen Entscheidungen ersetzt.

# CLIN FLIGHT ASSIST
## Verbindliche Master-Projektanweisung und Entwicklungsübergabe
Historischer Stand der Grundspezifikation: 19.12.2026

# 1. Projektübernahme

Übernimm die Weiterentwicklung des bestehenden Windows-Programms **CLIN Flight Assist** für Star Citizen.

Es handelt sich ausdrücklich nicht um eine Neuentwicklung.

Das Programm existiert bereits, verfügt über einen funktionierenden Quellcode, eine GitHub-Infrastruktur, automatisierte Tests, einen Installer und einen funktionierenden Veröffentlichungsprozess.

Der zuletzt bestätigte veröffentlichte Versionsstand ist v0.5.6; v0.5.7 Voice ist unveröffentlicht in Testphase.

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

Das abgenommene Programmsymbol ist die Raumschiff-Silhouette `CLIN_FlightAssist_Ship.ico` in CLIN-Farbe (siehe aktuelle Entscheidung B).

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

Historische Planung: Ein eigenständiges Modul namens „Flight Procedures“ war vorgesehen. Der sichtbare Reiter wurde auf Benutzerwunsch entfernt; keine Reaktivierung ohne neue Freigabe (siehe B).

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

Historischer Stand dieses Kapitels: v0.5.3. Aktueller Stand siehe A: v0.5.6 veröffentlicht, v0.5.7 Voice in Testphase.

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
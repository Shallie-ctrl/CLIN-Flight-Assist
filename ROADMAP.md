# Flight Assist 0.5.47 · 31.12.2026

**In Entwicklung bis zur Abnahme** · Monitorstart im erweiterten Windows-Desktop prüfen. Erst den bisherigen Start mit zwei Monitoren, danach einen verspätet eingeschalteten zweiten Monitor, unterschiedliche Skalierungen, Monitor links und oberhalb sowie eine veränderte Hauptmonitorrolle prüfen. Fenster und Vollbild jeweils nach einem Neustart kontrollieren. GitHub-Veröffentlichung bleibt eine eigene Entscheidung.

# Flight Assist 0.5.46 · 31.12.2026

## Hangar Assist

| Bereich | Status | Verhalten |
| --- | --- | --- |
| Kleine deutsche Beschriftung | Implementiert | Zusatzprüfung nach der bisherigen Suche |
| Helle Tore und dunkle Umgebung | Implementiert | Lokaler Helligkeitsvergleich, normierte Schriftprobe |
| Auflösung | Implementiert | Anpassung an die Größe des aufgenommenen Spielbereichs |
| Zusatzmarker | Implementiert | Zweite Zeile oder Rautenform stützen die Schrift |
| Verdeckung | Implementiert | Sofort ausblenden, enger Vergleich bis 0,55 s, danach Neuaufnahme |
| Status | Implementiert | Fehlendes, verdecktes, unsicheres oder mehrdeutiges Ziel unterscheiden |
| Rahmen | Implementiert für optionale Paketfassung, Windows-Test offen | Anfrage je Sitzung nach Bestätigung. Normaler Installer unterstützt nur die manuelle Alternative ohne Aufnahme |
| Tutorial und Hilfe | Implementiert | Einstieg, Displays-Tour, Suchhilfe und Tablet-Hilfe |

Nächste Abnahme mit beiden Piloten. Vor allem bei wechselnder Entfernung, Drehung, hellen Lichtflächen, konkurrierenden Markern und verdeckter Schrift prüfen. T80 und lokales Overlay vergleichen. Für die optionale Paketfassung die Windows-Zustimmung, Ablehnung, Rückkehr zum Rahmen und separate MFD-Aufnahme prüfen.

---

# Flight Assist 0.5.45 · 31.12.2026

- **Angenommen** · Auf dem T80 und am zweiten Monitor die 0.5.45 am stehenden Schiff prüfen. Schiffswechsel, Bildverlust, ausgeblendete Messwerte und Berechtigungsentzug testen.
- **Angenommen** · Den Begrenzer aus- und wieder einschalten. Portverriegelung am Schiff und Türschloss per Telemetrie kontrollieren. Scanmodus, Zielscan und Rückkehr in den Flugmodus einzeln prüfen. Bei Ablehnung Status und Meldung auf dem PC notieren.
- **Blockiert** · Vollständige optische Pip-Bilanz und weitere echte Eingaben benötigen verifizierbare Daten oder eindeutige Spielaktionen. Keine künstliche Hochrechnung und keine automatischen Schaltfolgen.

- **Angenommen** · Im Cockpit 20 %, 35 % und 100 % Linienstärke bei Tageslicht und nachts vergleichen. Lesbarkeit der Zielmarkierung und der getrennten Warnhinweise prüfen.

---

# Flight Assist 0.5.44 · 30.12.2026

## Nächste Prüfungen

- **Implementiert** · Ship Commander, Crew-Einsatzplan, Stationsprofile, Markierungen, Alarm und persönliche Wegführung. Übung und gemeinsame Testverbindung lokal geprüft.
- **Angenommen** · Realtest auf dem T80 mit Galaxy, Asgard, MOTH und Reclaimer. Modellwahl über Kanal und Sitz getrennt ausprobieren. Alle Empfehlungen am Schiff überprüfen.
- **Angenommen** · Auf zwei Windows-Rechnern Gastrechte, Ausfallhost, Rückkehr zum Mietserver, Sprachausgabe und Widerruf prüfen. Auf dem Mietserver ist noch keine Änderung erfolgt.
- **Blockiert** · Nicht vorliegende Innenräume, getrennte Modulgrundrisse und fehlende Verbindungen nur mit verifizierten Daten ergänzen. Keine künstlichen Übergänge.
- **Nicht unterstützt** · Kontinuierliche Spielerposition im Schiff und raumgenaue automatische Schadensereignisse im verwendeten SDK.

---

# Flight Assist 0.5.43 · 30.12.2026

1. Das Flight Deck mit dem T80 im Querformat prüfen. Im Finder Hermes suchen, das Modell drehen und zur aktuellen Schiffsansicht zurückkehren. Die automatische Auswahl mit dem eigenen Schiff vergleichen.
2. Im Pilotensitz die Freigabe von Missionsdetails und die Rücknahme auf einem zweiten Gerät prüfen. Standort, Kontostand und Steuerung müssen unabhängig bleiben. Erst danach verfügbare manuelle Aktionen im sicheren Spielzustand einzeln testen.
3. Bei neuen Quelldaten unbekannte Fahrzeugvarianten nach Kennung prüfen. Texturen und Innenansichten sind im aktuellen Bestand nicht verfügbar. Vor einer öffentlichen Weitergabe die Berechtigungen für den konkreten Modell- und Datenbestand klären.
4. Den Crew-Link-Mietserver und den lokalen Ausfallschutz wie bisher für einen eigenen Einrichtungsblock vorgesehen lassen.

---

# Flight Assist 0.5.42 · 30.12.2026

1. Flight Deck ist implementiert. Die Testkopie zuerst am PC starten und auf dem T80 im Querformat prüfen. Dabei lesbare Werte, Fingerbedienung und Bildrate mit laufender Drehung beurteilen.
2. Im Pilotensitz die Schildrichtungen, die G-Anzeige und die Rückmeldung eines einzelnen Lichtbefehls mit dem Cockpit vergleichen. Beim Verlassen des Sitzes Sperren prüfen. Keine Ausführung beim Wiederverbinden.
3. Die freiwilligen Freigaben auf zwei Displays ändern und nach einem Neustart kontrollieren. Altes Cockpitprofil und bisherige Hangarführung ebenfalls aufrufen.
4. Erst danach die Einrichtung des Crew-Link-Hauptservers und den Ausfalltest mit dem vorbereiteten PC fortsetzen. Der bisherige Serverstand bleibt gültig.

Möglicher späterer Ausbau nach gesonderter Entscheidung sind passende, nutzbare Schiffsmodelle für weitere Varianten.

---

# Flight Assist 0.5.41 · 30.12.2026

Als Erstes den Mietserver mit MIETSERVER.cmd prüfen. Anschließend den normalen Beitritt und einen geplanten Ausfall außerhalb einer Spielrunde gemeinsam testen.

Die acht geforderten Crew- und Flottenfunktionen sind im Teststand enthalten. Vor einer öffentlichen Freigabe folgen die praktische Windows-Abnahme, zwei reale Internetanschlüsse, ein Test mit zwei Schiffen und deutschem Log, eine Geräteabnahme am Android-T80, Überprüfung der Firewall und kontrollierter systemd-Betrieb auf dem vorgesehenen Server. Bei einem Wechsel auf einen anderen Host bleibt dieser eine eigene Sitzung. Keine automatische Cloud- oder VPN-Ausweichlösung.

---

# Flight Assist 0.5.40 · 30.12.2026

1. Auf dem PC die aktuelle Game.log wählen und die Hörprobe in der tatsächlich verwendeten Piper-Stimme prüfen. Kanalbeitritt und Hinsetzen müssen zusammen genau eine Begrüßung ergeben.
2. Einen kurzen Ausstieg und eine Rückkehr nach fünf Minuten prüfen. Den Versuch bei ausgeschaltetem Schiffskanal mit dem Pilotensitz wiederholen.
3. Crew im Hoch- und Querformat auf dem T80 mit echten Vitalwerten prüfen. Menü, Verbindungsabbruch und Wechsel der Sitzrolle einbeziehen.
4. Andere Logsprachen nach Eingang belegter Beispiele ergänzen. Für fremde Vitalwerte wäre eine eigene freiwillige Datenfreigabe der anderen Teilnehmer oder eine verifizierte Schnittstelle nötig. Eine solche Übertragung ist nicht aktiviert.

---

# Flight Assist 0.5.39 · 30.12.2026

1. Auf Windows das reguläre Update von 0.5.38 testen. Bestehende Displays, Einstellungen, Zertifikat, Startmenü und Installationspfad prüfen.
2. Am Android-T80 die Anzeige einmal aktualisieren. PC mit ausgeschaltetem WLAN starten, gespeicherte IP wieder bereitstellen, Tablet sperren und nach fünf Minuten entsperren. Lesezeichen nach Browserneustart prüfen.
3. Mit zwei Geräten getrennte Freigaben für SDK und Pip-Tasten prüfen. „Alle sperren“ und „Zugriff entziehen“ jeweils mit anschließendem Neustart testen. Kontrollieren, dass kein Befehl ohne Tipp erfolgt.
4. Im Spiel die erste Begrüßung mit Rufnamen und Rückkehr nach fünf Minuten anhören. Auf dem Zusatzdisplay Crew bei Pilotensitz, Geschütz und Verlassen des Sitzes prüfen.
5. Die Besatzungsliste erneut bewerten, sobald eine verifizierte Schnittstelle dafür vorliegt.

---

# Flight Assist 0.5.38 · 30.12.2026

Beim nächsten main-Lauf in Run tests den Serverstart und den zweiten HTTPS-Verbindungsaufbau kontrollieren. Danach Installerbau, Release, Ordnerwahl sowie Update aus 0.5.32 auf dem PC prüfen. Bei einem erneuten TLS-Fehler den Kestrel-Abschnitt direkt vor der Ausnahme auswerten.

---

# Flight Assist 0.5.37 · 30.12.2026

Im Windows-Workflow den HTTPS-Test und die Erstellung des Installers prüfen. Erstinstallation und erneute Installation auf D: testen. Nach einem Update den registrierten Pfad sowie das Benutzerprofil kontrollieren.

---

# Flight Assist 0.5.36 · 30.12.2026

- Praktische Abnahme mit der Galaxy im randlosen Fenster. Helle und dunkle Stationen, kleine blaue Schrift, konkurrierende Marker, Verlust, Wiederaufnahme und Alt-Tab prüfen.
- Frühansicht bei ausgefahrenem Fahrwerk ohne Radar sowie bei Sinkflug mit Radar prüfen. Geräteschaltung, Unterbrechung und Übergang in die optische Führung auf einem zweiten Bildschirm beobachten.
- Am Android-T80 die genaue Browsermeldung und den Fehlercode feststellen. Eigene geprüfte .crt-Datei, erneute HTTPS-Kopplung, Neustart und Entfernen der Vertrauensstellung testen.
- Falls die angekündigte StarCut-Fassung 1.0 vorliegt, ihre Zielquelle getrennt von der Telemetrieansicht untersuchen. Ohne belegte Torposition keine räumlichen Zielwerte ergänzen.

---

# Flight Assist 0.5.35 · 30.12.2026

- iPad im privaten Heimnetz mit fest zugeordneter PC-Adresse prüfen. Zertifikatsdetails, erneutes Öffnen in Safari, Neustart, Profilentfernung und abweichende IP kontrollieren.
- Beim Live-Anflug die beiden blauen XL-Marker mit verschiedenen Kamerapositionen, Sichtweiten und HUD-Farben vergleichen. Auf Verwechslungen mit Chat und Freigabe achten. Bei Unklarheit manuell prüfen.
- Zusätzliche echte Markerbilder für andere Schiffs- und Hangargrößen sammeln. Keine automatische Schiffssteuerung und keine Vermutung über den Empfänger der Landeerlaubnis.

---

# Flight Assist 0.5.34 · 30.12.2026

## Nächster Abnahmeschritt

- Im sicheren Stand zuerst ohne Tastenfreigabe messen. Mit der normalen Ingame-Bedienung Waffen, Triebwerke und Schilde einzeln ändern und die drei Zeilen auf dem Tablet vergleichen. Besonders auf den ersten und letzten Schildblock achten.
- Zweites Schiff und abweichendes Bildformat kalibrieren. Rückwechsel, Blickbewegung, Privatmodus, Alt-Tab, Menü, Verbindungsabbruch und gemeinsame Aufnahme mit dem Hangar Assist prüfen. Bildrate und Last auf dem Ziel-PC messen.
- Erst nach weiteren unabhängigen Vergleichsbildern andere Farben, gedrehte oder gescrollte MFD-Seiten sowie eine belastbare Nullanzeige untersuchen. Keine automatische Korrektur von Energie oder Eingaben.

---

# Flight Assist 0.5.33 · 30.12.2026

Nächster Schritt ist der Windows-Livetest. Erst die Standardtasten am Schiff prüfen, dann am gekoppelten Gerät dieselbe Änderung versuchen. Unterschiede zwischen einer Windows-Bestätigung und der tatsächlichen Spielreaktion dokumentieren. Weitere Belegungen nur nach Verifikation. Kein Versuch, blockierte Eingaben zu umgehen. Die Liveprüfung des deutschen Hangarmarkers bleibt separat offen.

---

# Flight Assist 0.5.32 · 30.12.2026

Nächster Schritt ist der echte Anflug auf den deutschen Hangarmarker mit aktiviertem Overlay. Prüfen, ob Suche, Zielrahmen, Korridor und Verlust korrekt wechseln. Weitere unabhängige Aufnahmen mit unterschiedlichen HUD-Farben und Helligkeiten sind für die Abnahme sinnvoll. Die automatische Bildquelle hat Vorrang. Die alternative manuelle Vorschau verwendet weiter den bisherigen Schriftvergleich.

---

# Flight Assist 0.5.31 · 29.12.2026

1. Auf dem Spiel-PC Game Telemetry Actions aktivieren und die kopierbare SDK-Liste mit der Diagnose vergleichen. Neue Aktionsnamen nur nach Prüfung zuordnen.
2. Licht, Rückmeldung, Rechteentzug, Gerätewechsel und freie Joysticktaste mit echten Geräten prüfen. Keine automatische Wiederholung.
3. Nur bei vorhandenen SDK-Messwerten tatsächliche Energiezahlen ergänzen. Plan getrennt halten.
4. Die Windows-Liveprüfung der automatischen Hangarverfolgung bleibt eigenständig offen.

---

# Flight Assist 0.5.30 · 29.12.2026

1. Unter Windows 11 den gespeicherten Schalter mit vor und nach Flight Assist gestartetem Spiel prüfen. Im Tray starten, ins Cockpit wechseln, den ersten erkannten Schriftzug und die Windows-Markierung beobachten. Native Aufnahme, Berechtigungsfehler und Grafiktreiber protokollieren.
2. Zwei Flüge mit Landung, erneutem Abheben, Wechsel auf den Desktop, Rückkehr, Menü, Sitzwechsel und Verlust der Telemetrie prüfen. Die Zielrichtung muss bei ungültigen Daten verschwinden. Beim Abbrechen muss die Pause bestehen bleiben.
3. Latenz, Bildrate und Last in 1080p, 1440p, Ultrawide und 4K messen. Weitere nicht zum Abgleich verwendete Aufnahmen mit hellem Untergrund, dichter Beschriftung und mehreren Hangars prüfen.
4. Eine eindeutige Verbindung zur tatsächlichen ATC-Zuweisung und verlässliche Entfernungsdaten bleiben offen. Die Schiffssteuerung verbleibt beim Piloten.

---

# Flight Assist 0.5.29 · 29.12.2026

1. Den eingebauten Overlay-Test unter Windows 11 mit randlosem Star Citizen, mehreren Monitoren und verschiedener DPI-Skalierung prüfen. Beim Wechsel auf den Desktop muss das Overlay verschwinden. Durchklickbarkeit, Position und Zeitablauf praktisch prüfen.
2. Ohne Telemetrie und anschließend im verbundenen Pilotensitz mit derselben Auflösung die Schriftklammern und den Zielversatz vergleichen. Verdeckungen, Fensterwechsel, helle Hangars, Sitzwechsel, Verlust der Telemetrie und Landung prüfen.
3. Unabhängige Aufnahmen für die optische Erkennung ergänzen. Torzuweisung und räumliche Distanz bleiben offene Entwicklungsziele.

---

# Flight Assist 0.5.28 · 29.12.2026

1. Windows 11 mit aktueller WebView2 Runtime prüfen. Erst Testflug und Video, dann die Auswahl genau eines Fensters, Ablehnung eines Monitors, Abbruch im Dialog, Stopp im Tray und Beenden der App beobachten. Bei Wiederstart darf keine Freigabe aktiv sein.
2. Im Pilotensitz mit eingeblendeter Hangarschrift Start, zwischenzeitliches Verdecken, Wiedererkennung, Kamerawechsel, Verlust der Telemetrie und Landung prüfen. ATC-Automatik getrennt testen. Deckung von Kreis und HUD-Marker bei mehreren Sichtfeldern, DPI-Werten und Ultrawide untersuchen. Leistung im Vordergrund und bei verdeckter Vorschau messen.
3. An unabhängigen, unbeschnittenen Cockpitaufnahmen dunkle und helle Hintergründe, Tageslicht über der Landefläche, Schiffshersteller, Sprachen und mehrere gleichzeitig sichtbare Beschriftungen prüfen. Fehlzuordnungen und Bildausfälle getrennt erfassen. Vor einer Lockerung des Schriftvergleichs die Gegenprobe mit Fahrwerksanzeigen wiederholen.
4. Eine überprüfbare Verknüpfung zwischen Landegenehmigung und sichtbarem Ziel bleibt offen. Nur bei dokumentierter Grundlage zusätzliche SDK-Daten für Entfernung oder Torlage integrieren. Keine automatische Schiffssteuerung.

---

# Flight Assist 0.5.27 · 29.12.2026

1. Unter Windows 11 Start und Beenden der Testkopie, Profilübernahme, alle Tasten, passives Overlay, DPI, Mehrmonitorbetrieb und Spiel im Vordergrund prüfen. Den Versuch mit und ohne aktivierte Geräte wiederholen.
2. Im Pilotensitz einen neuen deutschen ATC-Vorgang prüfen. Reihenfolge von Freigabe, manuell gesetzter Peilung, Sprachausgabe, Annäherung, Aufsetzen und Rückkehr zur vorherigen Ansicht beobachten. Fehlende Daten, Menü, Sitzwechsel und Verbindungsabbruch testen.
3. Bremsannahmen je Modell mit echten Anflügen abgleichen. Abweichungen zwischen Sichtlinie und HUD bei Seitenschub, Pitch, Roll, Kamerabewegung, anderen Sichtfeldern sowie horizontalen und vertikalen Toren protokollieren.
4. Vollautomatische Zielverfolgung bleibt blockiert, bis eine zulässige, nachprüfbare Datenquelle für das zugewiesene Tor und die nötige Kamerageometrie vorliegt. Neue SDK-Versionen mit dem lokalen Vertrag vergleichen. Kein automatisches Auslesen des Spielbilds oder Steuern des Spiels einbauen, solange die Zulässigkeit ungeklärt bleibt.

---

# Flight Assist 0.5.26 · 29.12.2026

Nächste praktische Abnahme unter Windows 11

1. Im Spielmenü und anschließend in einer aktiven Sitzung die Startprüfung vergleichen.
2. Übungston während einer Warnung prüfen, eine Gefahr deaktivieren und Kopfhörer oder Lautsprecher bei geringem Pegel wechseln.
3. Tablet und Monitor verbinden. Am PC Endanflug und Schiff beobachten. Aufsetzen, Trennung, Rückkehr und bewusstes Abschalten prüfen.
4. Eine Marke am Joystick setzen. Eine Sitzung zu Fuß abschließen und den anschließenden Eintrag im Flugbuch prüfen. Nach einem Neustart kontrollieren, dass gelöschte Berichte gelöscht bleiben.
5. Schreibfehler bei den Systemeinstellungen in einem getrennten Testprofil prüfen. Installer und regulären Updatepfad separat abnehmen.

---

# Flight Assist 0.5.25 · 29.12.2026

Alle zehn Punkte sind implementiert. Vor einer Abnahme unter Windows 11 sind folgende Prüfungen offen.

1. Ohne Zusatzanzeigen starten und die Ersteinrichtung sowie stummen und gesprochenen Systemcheck prüfen.
2. Mit geringen Pegeln Sprache und Töne einzeln, nacheinander und auf zwei Geräten testen. Während der Simulation eine echte Warnung auslösen und anschließend ein Gerät trennen.
3. Auf Tablet und Handy gekoppelte Profile prüfen. Endanflug und Schiff über den PC-Designer vorführen, speichern und verwerfen. Ein Mobilgerät vom WLAN trennen, die Ersatzanzeige im Tray prüfen, dann wieder verbinden. Beim Abschalten der Anzeigen darf keine Ersatzanzeige bleiben.
4. Eine freie Taste am T16000M zuweisen, Marke setzen, vor- und zurückspulen. Aufnahme deaktivieren und prüfen, dass keine weiteren Marken entstehen.
5. Flugtrainer über einen Neustart testen. Zwei Schiffsmodelle, Ziele, Trend, Ansage, Privatmodus und Löschung kontrollieren.
6. Installer, regulären Updatepfad und Profilübernahme in einer separaten Windows-Umgebung prüfen. Keine Veröffentlichung ohne Auftrag.

---

# Flight Assist 0.5.24 · 29.12.2026

Nächste praktische Prüfung unter Windows 11

1. Im Tray einen Monitor und ein echtes Mobilgerät beobachten, während der Hauptschalter bei laufender Vorschau ausgeschaltet wird. Wiederaufnahme und Unterbrechung durch WLAN-Wechsel getrennt testen.
2. Mit geringer Lautstärke eine Schildwarnung und eine höher priorisierte Warnung vergleichen. Auf Headset und Lautsprechern Sprachabsenkung und Warnende kontrollieren.
3. Anflug, Landung und erneuten Start mit dem Flugbuch vergleichen. Testprofilwechsel und regulären Installer separat prüfen.

Vorgeschlagen, noch ohne Umsetzungsauftrag

- Geräteübergabe bei Verbindungsverlust. Wichtige Kacheln eines ausgefallenen Tablets vorübergehend am PC anzeigen.
- Feste Instrumentenzeile für Lieblingswerte, die bei Seitenwechseln sichtbar bleibt.
- Konflikttest für Warntöne mit simulierten gleichzeitigen Gefahren und hörbarer Priorisierung.
- Hörtraining mit zufälligem Signal, Auflösung und Hinweis auf leicht verwechselbare Töne.
- Flugbuchmarke per eigener Taste, um später direkt vor einen kritischen Moment zu springen.
- Lokaler Systemcheck vor dem Start mit Rückmeldung zu Audioausgabe, Datenalter und optionalen Anzeigen.

---

# Flight Assist 0.5.23 · 29.12.2026

Der angenommene Umfang aus 0.5.22 ist implementiert. Als Nächstes praktische Abnahme auf Windows 11.

1. Ohne Zusatzanzeigen verbinden und Ansagen, Widgets und Aufzeichnung prüfen.
2. Kopfhörer und Lautsprecher mit niedrigem Pegel testen. Kritische Warnung während laufender Sprache, Kontostand im Privatmodus, Dauerton und Ende der Gefahr prüfen.
3. Zwei Anzeigen einschalten, Seiten kopieren, Hochformat drehen und im Tray eine Phase wechseln. Bei laufender Vorschau den Hauptschalter abschalten.
4. Eine Landung und einen Quantum-Sprung mit dem Flugbuch vergleichen. Das Spielmenü öffnen und die Berichtsspeicherung samt Deaktivierung prüfen.
5. Installer und Updatepfad in separater Windows-Testumgebung prüfen. Veröffentlichung erst nach ausdrücklichem Auftrag.

---

# Flight Assist 0.5.22 · 29.12.2026

Nächster Schritt ist die praktische Prüfung unter Windows 11 mit WebView2, zweitem Monitor und Smartphone. Relevant sind der Wechsel ins Tray, erneutes Koppeln, Anwenden und Schließen des Designers, eine unterbrochene Verbindung, Audioübernahme, der Privatmodus während einer Ansage und ein erneuter Einstieg nach Ablauf der Wartezeit.

Weitere Ideen mit Status „Vorgeschlagen“, ohne Implementierungsauftrag

- Geräteübergreifende Profile je Tätigkeit, etwa Tablet für Systeme, Handy für Warnungen und Monitor für Anflug.
- Getrennte Anordnung für Hoch- und Querformat mit Umschaltung beim Drehen.
- Erklärung fehlender Messwerte direkt an der Kachel mit konkretem Prüfschritt.
- Lokaler Rückblick auf die letzte Landung mit Radarhöhe, Sinkrate und Zeitpunkt der Fahrwerksmeldung.
- Ansageprotokoll mit dem Grund für unterdrückte Meldungen, ohne persönliche Texte im Privatmodus.
- Vergleich der letzten Anflüge je Schiffsklasse mit frei wählbaren eigenen Zielwerten.

---

# Flight Assist 0.5.21 · 29.12.2026

Die acht Erweiterungen sind implementiert. Als Nächstes steht die praktische Abnahme an.

1. WPF-Navigation, WebView2, Bildschirmwechsel und Vorschau auf einem echten Telefon und Tablet in Hoch- und Querformat testen.
2. Auf dem Zielgerät Übernehmen, Verwerfen, Geräteabbruch, Sperre und Rückkehr nach Hintergrundbetrieb kontrollieren. Batterieverbrauch des Wachhaltens beobachten.
3. Im Flug den Landeassistenten, Wechsel der Phase, tatsächliche Datenlücken und große Warnungen prüfen. Die vier Designs bei Nacht und auf verschiedenen Monitoren abgleichen.
4. Installer, bestehende Updatewege und Profilerhalt auf Windows separat abnehmen. Bis dahin kein veröffentlichter Release.

---

# Flight Assist 0.5.20 · 29.12.2026

**Zur Abnahme** bleiben WPF-Navigation und Hilfesuche, Monitorwechsel, unterschiedliche DPI, WebView2, Kopplung am echten Mobilgerät, LAN-Wechsel und Wiederaufnahme nach Sperre, Privatmodus und ein Liveflug mit minimiertem Hauptfenster. Installation und Update einer Vorgängerversion separat prüfen.

**Vorgeschlagen** sind eine freiwillige Option zum Wachhalten des mobilen Bildschirms, Verlaufskurven für die letzten 30 Sekunden, eine am PC bearbeitbare Vorschau der mobilen Anordnung und eine große, kurz eingeblendete Warnansicht. Die Vorschläge sind noch nicht umgesetzt.

---

# CLIN Flight Assist 0.5.19 · 29.12.2026

Die zehn Display-Punkte und die vier Designs sind im Teststand umgesetzt. Als Nächstes folgt die Abnahme auf realer Hardware.

1. Vollbild auf einem zweiten Monitor mit anderer DPI-Skalierung und Wiederherstellung beim Start testen. Bildschirm abziehen und erneut verbinden.
2. Auf dem iPhone und dem Tablet HTTPS-Zertifikat, QR-Kopplung, Drehung, Touchbedienung und Wiederaufnahme nach Gerätesperre prüfen.
3. Ingame-Flug durch mehrere Phasen mit CLIN im Tray und parallelen Ansagen testen. Aktualisierungsrate und Ressourcenverbrauch messen.
4. Unterschiedliche Schiffsprofile, persönliche Einstellungen, Finanzfreigaben, Rücknahme der Berechtigungen und Windows-Firewall prüfen. Installer und reguläre Updatewege separat abnehmen.

Weiterhin gesperrt bleiben automatische Spielaktionsketten. Die zusätzliche Anzeige erteilt keine Spielbefehle.

---

# CLIN Flight Assist 0.5.18 · 29.12.2026

- Implementiert sind Modellname, konfigurierbare Nennung und lokale Lautschrift. Die Rückkehr bleibt kurz.
- Nächste Prüfung unter Windows mit der eigenen Stimme, zwei Schiffsmodellen und einer längeren Pause außerhalb des Sitzes. Auf mögliche Aussprachefehler bei Abkürzungen und fremdsprachigen Namen achten.
- Weiterhin blockiert bleibt das automatische Erkennen des Rampenübertritts. Die letzte aktive Schiffsklasse darf dafür nicht als Beleg dienen.

---

# CLIN Flight Assist 0.5.17 · 29.12.2026

- Implementiert und zur Abnahme bereit sind die beiden Sitzansagen, die manuelle Meldung und der Hall. Testfolge in START_0.5.17.txt.
- Offen bleiben der Vergleich unter Windows mit und ohne Hall, die Prüfung der Tastenkombination, ein realer Schiffswechsel und eine Rückkehr nach fünf Minuten.
- Automatisches Betreten zu Fuß bleibt blockiert. Bei neuer SDK-Version zuerst einen vollständigen Abgleich mit zeitmarkiertem Betreten, Verlassen, Vorbeigehen, Mitflug und Schiffswechsel durchführen. Keine Heuristik über den Türzustand aktivieren.

---

# CLIN Flight Assist 0.5.16 · 29.12.2026

Als Nächstes unter Windows den Vergleich aus START_0.5.16.txt prüfen, inklusive Rückkehr zur vorherigen Stimme. Für das männliche Hangaroriginal werden eindeutig passende Aufnahmen benötigt. Warnungen und Boost mit realen Replays sowie die Log-Erkennung für weitere Sprachen anhand belegter Zeilen prüfen.

Vorgeschlagen sind eine optionale Sprecherwahl pro Schiffshersteller und ein lokaler Testlauf für alle selbst eingestellten Boost-Stufen. Keine automatische Aktivierung und keine Änderung der bisherigen Freigaben. Hub zurückgestellt.

---

# CLIN Flight Assist 0.5.15 · 21.12.2026

Implementiert sind Boost-Warntöne und die transparente Hover-Anzeige. Als Nächstes auf Windows ▶ und Flug mit 30, 20 und 15 Prozent prüfen. Auf hellem Hintergrund die Lesbarkeit und nach Neustart die Tonwahl prüfen.

---

# CLIN Flight Assist 0.5.14 · 21.12.2026

Praktisch prüfen, ob der Eintrag neben Landeassistent sichtbar ist und der Klick direkt zu den Einstellungen führt. Verlauf 30 → 20 → 10 → 2 m, VTOL, Hotkey, mehrere Monitore, Speichern, Export, Profilwechsel und Neustart kontrollieren. Auf bestätigte Lage- und Geländedaten für Pitch, Roll und Rampenfreiheit warten.

---

# CLIN Flight Assist 0.5.13 · 21.12.2026

Im Spiel mit der Asgard Referenz, Position, Automatik, Ansage, manuelles Umschalten, Fokus und Datenverlust prüfen. Tray-Angebot für 0.5.13 und Erhalt der Einstellungen kontrollieren. Für Bug/Heck und Rollwinkel erst echte Fluglage und für Abstände geeignete Geländedaten verifizieren. Bestehende Wartungspunkte bleiben offen.

---

# CLIN Flight Assist 0.5.12 · 21.12.2026

Zuerst Auto Deploy und echten Wechsel 0.5.11 auf 0.5.12 mit Datenerhalt und Neustart überprüfen. Danach Vorschau mit mehreren Monitoren und unterschiedlicher Skalierung, Fokus und Spielmodus testen. Echte Angebotskarte, Erinnerung und Downloadanzeige beim folgenden Release abnehmen. Regeleditor und frühere offene Punkte bleiben bestehen.

---

# CLIN Flight Assist 0.5.11 · 20.12.2026

Zuerst tests/UpdateHelper.Windows.ps1 mit regulärer App ausführen. Normalstart, Zweitstart und Companion prüfen. Danach manueller Wechsel auf 0.5.11 und später kompletter automatischer Wechsel mit Profilkontrolle. Abnahme eigener Regeln und bestehende Aufgaben bleiben offen.

---

# CLIN Flight Assist 0.5.10 · Desktop T1 · 20.12.2026

Als Nächstes unter Windows getrennt testen. Zwei Regeln anlegen, duplizieren, speichern, neu starten, exportieren und importieren. Privatmodus, Warnpriorität und schnelles Buchen testen. Englisch und Deutsch einschließlich 1.115.557 Credits abhören. Beim Schiffswechsel das reale HUD und die Profilzuordnung prüfen. Ein-Klick-Update nur mit regulärer Installation und tatsächlich neuerem freigegebenem Release testen. Langzeitmessung von Speicher und Audio unter Windows offen. Keine automatische Veröffentlichung.

---

# CLIN Flight Assist 0.5.9 · Desktop T1 · 20.12.2026

Lokaler Entwicklungsstand auf Grundlage des vorliegenden Quellpakets 0.5.8 Desktop T1. Frühere Abschnitte dokumentieren die Historie. Kein Tag und keine Veröffentlichung von 0.5.9. Der Git-Arbeitsbaum von main einschließlich DEPLOY.cmd und GitHub Actions lag hier nicht vor.


## Offene Abnahme unter Windows

1. Lokalen Versionsstand und Git-Diff kontrollieren. BUILD_WINDOWS.cmd und BUILD_INSTALLER.cmd ausführen. Bestehende Deployment-Dateien erhalten.
2. Version prüfen, wenn lokal neuer, gleich und bei noch fehlender Prüfsumme. Die Testprofil-Variante blockiert Installationen. Für die Installationsprüfung eine reguläre Installation in einer separaten Windows-Testumgebung verwenden.
3. Bei einem tatsächlich neueren stabilen Release den Download abbrechen und neu starten. Ziel, Backup, Beenden, Setup.log, Neustart und Bestätigung prüfen. Vorher und nachher HUDs, Finanzbuch, Timer, Stimmen, Hotkeys und Schiffsprofile vergleichen.
4. Eine alte 0.5.8 erhält den neuen Ablauf erst durch einmaliges Einspielen von 0.5.9. Keine ungefragte Veröffentlichung. Die bestehende Sperre für SDK-Aktionsketten bleibt bestehen. Automatische Raffinerieerkennung weiterhin blockiert.

---

# CLIN Flight Assist 0.5.8 · Desktop T1 · 20.12.2026

Lokaler Teststand auf Grundlage von 0.5.7 Desktop T2.3. Dieser Eintrag hat Vorrang vor den historischen Abschnitten. Keine Veröffentlichung oder Windows-Abnahme. Alle übrigen angenommenen Aufgaben bleiben gültig.

## Nächster Schritt unter Windows

1. CLIN im Tray beenden und die Testkopie in einem neuen Ordner entpacken. TESTKOPIE.cmd starten. Das Testprofil liegt unter %LOCALAPPDATA%\CLIN\FlightAssist-Desktop058T1. Die Testkopie übernimmt beim ersten Start eine Auswahl von Konfigurationsdateien, bevorzugt aus dem regulären Profil. Sie nutzt vorhandene Sprachmodelle. Finanzbuch, Logs und Passphrase werden nicht kopiert.
2. Widgets aus- und einschalten, Hotkey, Tray und Neustart vergleichen. Verschieben auf mehreren Monitoren, Sperre und automatische Quantum-Anzeige testen. Kompakte Navigation neu starten.
3. Flight HUD duplizieren, Geschwindigkeit ändern, Landing HUD prüfen, exportieren, importieren und Standard zurücksetzen. Schiff wechseln und Profilzuordnung prüfen.
4. Eine Einnahme und eine Ausgabe mit bestätigten Vorher- und Nachherwerten vergleichen. Privatmodus, Mindestbetrag und stummgeschaltete Ansagen prüfen.
5. Vor einer Übernahme den Arbeitsbaum gegen main abgleichen. BUILD_WINDOWS.cmd, BUILD_INSTALLER.cmd und Setup.iss sind vorhanden. DEPLOY.cmd und .github/workflows lagen im lokalen Quellstand nicht vor. Bestehende Dateien im Git-Ordner erhalten. Keine automatische Löschsynchronisation. Kein Push, Tag oder Release durchgeführt.
## Schnittstellen und Blockaden

Die bestehende SDK-Beobachtung vergleicht bestätigte Kontostände. Der erste Wert dient als Basis. Differenzen sind Nettobewegungen, bei mehreren Buchungen zwischen zwei Messungen fehlen die Einzelbeträge. Ursache und Material werden nicht geraten. Keine Änderung der Buchführung oder der Protobuf-Definitionen. Automatische SDK-Aktionsketten bleiben gesperrt.

**Blockiert** bleibt die automatische Raffinerieerkennung. In Game(2).log mit 26.416 Zeilen liefern die untersuchten Treffer unter anderem Objekte, NPCs und zwei Shopantworten in Levski. Kein belastbarer Datensatz mit Auftragsstart, Material, Menge, Kosten und Dauer. Kein verifiziertes Auftragsfeld im vorliegenden SDK. Ein Ladenkauf startet nie einen Timer. Unter Widgets → Raffinerie einen Titel und die verbleibenden Minuten eingeben. 42 Stunden entsprechen 2520 Minuten. Mehrere manuelle Timer bleiben möglich.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.3 · 20.12.2026

Unveröffentlichter Teststand auf Desktop T2.2. Diese Angaben haben Vorrang vor früheren Statusmeldungen. Alle übrigen angenommenen Aufgaben bleiben gültig.

## Nächster Schritt

Windows-Praxistest gemäß TESTSTART.txt. Echte Stimmen vergleichen, Herkunft und Nutzungsbedingungen je Variante vollständig belegen. Offene Fehler anhand realer Aufzeichnungen verifizieren. W02 erst bei verifizierten Lagewinkeln freischalten. Alle älteren offenen Punkte ohne nachgewiesenen Abschluss weiterführen.
## Offene Nachweise und Grenzen

- Kein Windows-Desktop, kein Spiel, keine ONNX-Stimmen und kein Audiogerät in dieser Umgebung. Fensterrahmen, Ziehen auf gemischten DPI-Stufen, Registrieren globaler Tasten, Aktivierung und Klang, Stopp der Testreihe, Sauerstoff im Hangar, Finanzansagen, Game.log-Wechsel und Schiffsautomatik praktisch prüfen. Kein neuer Schwellenwert für Sauerstoff. In T2.2 abgenommene Bedienpfade aus T2.1 weiter schützen.
- W02 bleibt blockiert. W34 zeigt den gestarteten Sprachtext ohne Bestätigung durch das Gerät. Die Tonhöhenregelung beeinflusst weiterhin die Dauer. Noch keine neuen Synthese-Engines, kein Modelltraining und keine lokale Mikrofonsteuerung. Vollständiger Lizenznachweis und akustische Abnahme je Modell offen.
- Testprofil DesktopT23, getrennte App. DEPLOY.cmd und .github/workflows fehlen in der Ausgangskopie. Im Hauptrepository beibehalten. Keine Änderung von Installer, Buildskripten oder Release. Kein Git-Abgleich mit main.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.2 · 20.12.2026

Unveröffentlichte Testkopie auf T2.1. Dieser Abschnitt und die Ergänzung T2.1 haben Vorrang vor früheren Angaben.

## Nächste Schritte

Windows-Praxistest nach TESTSTART.txt, anschließend offene Datenfälle anhand von Replays prüfen. Stimmrechte und deutsche Modelle prüfen, Klangbibliothek zu vollständigen Stimmprofilen ausbauen. HUD-Gruppen, Schiffsautomatik und Timerlisten ergänzen. Alle übrigen angenommenen Aufgaben bleiben offen, soweit kein Einzelnachweis vorliegt.
## Grenzen und Bestandsschutz

- Windows-Interaktion, Bildschirmskalierung, Globaltasten bei laufendem Spiel, Tray, Audiogeräte, MP3 und echte Stimmen ausstehend. Die Fensterkorrektur ist noch nicht praktisch abgenommen. Sauerstoffwarnung im Hangar, Finanzansagen und Game.log-Rotation mit echten Situationen erneut prüfen. Bestehende Sauerstofflogik unverändert.
- Klangbibliothek speichert VoiceStudio-Parameter. Modellwahl, Sprache und separate Programmeinstellungen sind noch nicht Teil eines Gesamtprofils. Tonhöhe über Wiedergaberate beeinflusst die Dauer. Noch kein unabhängiger Equalizer, Modelltraining oder lokale Spracherkennung. Neue Stimmen und weitere Sprachsysteme einschließlich deutscher Alternativen erst nach Lizenz- und Modellprüfung. Keine Freigabe fremder Originalstimmen.
- Ergänzung T2.1 und offene T2-Punkte bleiben gültig. HUD-Automatik je Schiff, frei benannte vollständige Layoutgruppen, mehrere gleichzeitige Aufträge je Timerart und zusätzliche Ereignisregeln bleiben in Entwicklung. Kein künstlicher Horizont aus Steuereingaben. SDK-Aktionsketten bleiben gesperrt.
- DEPLOY.cmd und .github/workflows fehlen in der gelieferten Quellkopie. Im Hauptrepository erhalten. Keine Git-Synchronisierung, kein Push oder Release. Testprofil DesktopT22 getrennt. Test-DLL mit CLIN_DESKTOP_TRIAL kompiliert. Regulärer Build ohne Symbol nutzt das normale Profil.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.1 · 20.12.2026

| Aufgabe | Status | Umfang |
|---|---|---|
| T2-09 Erststart | Implementiert | Vier Schritte, Überspringen, Abschluss pro Profil und erneuter Start über Hilfe |
| T2-10 Hilfe | Implementiert | Eigener Menüpunkt, acht Themen, lokale Suche über mehrere Wörter |
| T2-11 AURORA Deutsch | In Entwicklung | Zuordnung eigener lokaler WAV- und MP3-Aufnahmen zu 45 festen Ansagen, Hörprobe, optionale Wiedergabe. Originaldateien und Nachweis der Nutzbarkeit fehlen. Kein frei sprechendes Modell. |
| T2-12 VoiceAttack | Implementiert | Acht optionale lokale CLIN-Befehle per Programmaufruf. Anleitung und Argumente in TESTSTART.txt. Windows-Praxis offen. |

Tutorial und Hilfesuche im frischen Profil testen. AURORA mit zulässiger Originalaufnahme vorhören und normale Ansage ohne Aufnahme gegenprüfen. VoiceAttack mit eigenem leerem Profil laut TESTSTART.txt testen. Danach offene T2-Arbeiten einschließlich Stimmprofilverwaltung und Warnsystemprüfung fortsetzen.

---

# CLIN Flight Assist 0.5.7 · Desktop T2 · Fehlerkorrekturen 1 · 20.12.2026

Als Nächstes TESTSTART.txt auf Windows ausführen. Widgetbewegung, aktive Layouts, Game.log nach Neustart und Hörvergleich mit HFC zuerst prüfen. Offene Arbeiten umfassen die vollständige Stimmprofilverwaltung mit Speichern unter und Migration, Copilot-Untermenüs, freie Rasteranordnung, Designabgleich und die aus T1 übernommenen Warn- und Sprachprüfungen. Keine Veröffentlichung ohne Benni.

---

# 0.5.7 Voice · Desktop T1 · 20.12.2026

Zuerst Windows-Start und zweite Instanz sowie Stimmtest nach TESTSTART.txt. Bei Problemen genaue Modell-ID und Fehler aus der Aktivierungsprobe erfassen. Den Hangarfall mit einer zeitlich passenden SDK-Aufzeichnung erneut prüfen. Weitere Arbeit an dynamischen Ansagen, Telemetrie, Anzeigen und Bedienung gemäß Master G/H. Desktop-Vorschau unabhängig testen. Vor einem Ingame-Test aktuelle RSI-Regeln und Kompatibilität prüfen. Anschließend normaler Windows-Build und Regression mit gesicherten Bestandsdaten. Keine Veröffentlichung ohne Benni.

---

# 0.5.7 · 19.12.2026

Als Nächstes unter Windows den Start mit HFC und einer zweiten Stimme getrennt prüfen. Kurzen Sprung, abgebrochenen Sprung, Alarm während der Ansage, Import und Neustart prüfen. Rückmeldung von RSI abwarten.

---

# 0.5.6 · 19.12.2026

Im Windows-Test Kopfzeile, Fenster, Taskleiste, Tray und EXE prüfen. Setup mit Inno Setup bauen und das Symbol am Installer kontrollieren.

---

# 0.5.5 · nächste Schritte

Zuerst am Windows-PC mit aktiver SDK-Verbindung eine bekannte Zahlung, den Traybetrieb, Neustart und eine überlappende SDK-Aufnahme prüfen. Anschließend die Flugüberwachung und bisherigen Checklisten testen. Für eine automatische Erkennung von Transferpartnern und Gründen sind eindeutige Datenbeispiele nötig. Flight Procedures und zugehörige Gerätebelegungen sind auf Wunsch deaktiviert. Ältere Pläne dazu ruhen. Vor einem Release ist der Abgleich mit dem tatsächlichen Git-Stand erforderlich.

---

# Nächste Schritte

1. 0.5.4 mit dem tatsächlichen main abgleichen. Nur kompatible Änderungen übernehmen. Windows-Test aus START_0.5.4.txt durchführen. Zwei baugleiche Joysticks, Taste während Chat, Gerätewechsel, Hintergrundbetrieb, Sprachpriorität, Neustart und Rückkehr zur Vorversion prüfen.
2. Mehr Flüge anderer Schiffe und echte Hindernisse gegen den PROX-Filter testen. Kontrollierten Tiefflug und Absetzen automatisch nur bei hinreichender Evidenz erkennen. Zusätzliche Phasen für Notfälle und Andocken validieren.
3. Neue Texte vollständig lokalisieren. Optionale Vorlagen pro Sprache und Profil, Geräteerkennung, grafisches Anlernen, individuelle Zustandsansagen, zusätzliche Bedingungen und schiffsspezifische Boost- und Türregeln erweitern. Profilwechsel und Standardwiederherstellung testen.
4. Missionen über mehrere Aufträge, begründete Zuordnungen, Statistiken nach Organisation, Blaupausenkategorien, sortierbare Ansichten und gemeinsame Ereignisdaten mit der bestehenden Finanzansicht weiterführen. Muster erst nach echtem Nachweis aktivieren.
5. Automatisierte Windows-UI- und Installer-Tests einschließlich fehlender Prüfsumme, Abbruch und Versionsvergleich. Optionale vollständige Sicherung und Wiederherstellung über Modulgrenzen. Freigabe vor Veröffentlichung einholen.

Alle noch offenen Punkte des Masterdokuments bleiben angenommen. Aktive Spielaktionen gesperrt lassen.

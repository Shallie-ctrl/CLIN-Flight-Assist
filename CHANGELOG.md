# Flight Assist 0.5.47 · 31.12.2026

- Automatischer Displaystart wartet auf ein stabiles Ziel. Der bisherige Rückgriff auf den Hauptmonitor beim Platzieren entfällt.
- „Im Fenster starten“ ergänzt die bisherige Vollbildvorgabe pro lokalem Monitor. Bei zweifelhafter Zuordnung zeigt die Monitorzeile „Start pausiert“.
- Die Platzierung wird beim Öffnen geprüft. „Alle Displays schließen“ beendet auch ausstehende Starts der Sitzung.
- Tour und Hilfe erläutern Monitorwahl und erneute Bestätigung.

# Flight Assist 0.5.46 · 31.12.2026

Die bisherige automatische Suche hat Vorrang. Bleibt ein Treffer aus, prüft die PC-App kompakte deutsche HUD-Marker im aktiven Spielfenster. Dabei helfen lokaler Kontrast, die Form von HANGAR VON und entweder eine zweite Zeile oder ein zentriertes Rautensymbol. Die automatische Suche liest keine Spielernamen. Die Zuordnung zum eigenen Tor bleibt eine Sichtprüfung.

- Größe und Kontrast der zusätzlichen Suche passen sich dem Spielfenster an.
- Kurze Aussetzer mit enger Wiedererkennung, sofortiges Verbergen bei Zielverlust und verständlichere Hinweise.
- „Ohne Aufnahme peilen“ für die Sitzung, getrennte Windows-Paketoption für die Randfreigabe.
- Anonymisierter Regressionstest, lokaler Vollbildtest und erweiterte Anleitungen.

---

# Flight Assist 0.5.45 · 31.12.2026

- Energieverwaltung mit horizontalen oder vertikalen Balken, Gesamtleiste, Filter je Schiff und sofortigem Rückweg. Der frühere Plan ist über die lokalen Sollwerte sowie die Kachelansicht zugänglich.
- Die Tablet-Tasten zeigen keine Tastaturbelegung. Sichere MFD-Werte und lokale Ziele werden getrennt dargestellt. Vier zusätzliche Stromzustände stammen aus VehiclePowerState.
- Der deaktivierte Geschwindigkeitsbegrenzer lässt sich bei gemeldeter Einschaltaktion wieder anfordern. Getrennte Auswahl für Port- und Türschlösser. Der Scanner bietet Scanmodus, einzelnen Scan und Flugmodus.
- Lokale SDK-Diagnose, in der Anzeige kurze Rückmeldung, erweiterte PC-Hilfe und Tour. Bestehende Gerätefreigaben und der CrewServer bleiben erhalten.

- Hangar Assist mit einem Regler für die Linienstärke von 20 bis 100 %. Rahmen und Trichter sind in der Grundeinstellung feiner und dezenter. Der Zielpunkt bleibt gut erkennbar.

---

# Flight Assist 0.5.44 · 30.12.2026

## Ship Commander

- Neue Lagepläne, Wegsuche mit Deckwechsel, Startpunktwahl, Zoom, Drehung und optionale automatische Anzeige beim Einstieg.
- Gemeinsamer Plan im Crew Link mit Sitzungsrechten pro Gerät, Statusmeldungen, Stationsaufträgen, Profilen, Gefecht, Schadensmarkierungen, Medic und Evakuierung. Persönliche Ansagen bleiben über die vorhandenen Einstellungen steuerbar.
- Neuer Host 0.5.44 für den integrierten PC-Host und den separaten Server. Das bestehende Einladungsformat bleibt erhalten.
- Suchbare Hilfe, Einstiegstour, Displays-Tour und eigenständige Übung erweitert. Testkopie berücksichtigt 0.5.43 bei der Übernahme von Layouts und ausgewählten Einstellungen.

---

# Flight Assist 0.5.43 · 30.12.2026

- Neue Flight-Deck-Navigation mit Missionen, Karte, Finder, Industrie, Kamera und Crew Planner. Bisherige Seiten über Mehr.
- Alle 254 verfügbaren FleetYards-Einträge aus dem Projektbestand übernommen, mit Lichtdaten und automatischer Zuordnung. WebGL und Softwaredarstellung, maximal vier Katalogmodelle im Anzeigecache.
- 707 Atlasorte und 1.721 Baupläne lokal eingebettet. Bedarfsrechnung und Ladevolumenvergleich mit Katalogwerten.
- Auftragsanzeige mit eigener, standardmäßig deaktivierter Freigabe und Zwischenspeicherung je SDK-Revision. Standortfreigabe umfasst auch das gemeldete Quantum-Ziel.
- Zwölf zusätzliche bestätigungspflichtige SDK-Einzelaktionen. Während einer laufenden Anfrage sind die betroffenen Bedienelemente vorübergehend gesperrt. Es erfolgt kein verspäteter oder automatischer Wiederholungsversuch.
- Einführung, Displays-Tour, Hilfe und Offline-Vorschau erweitert. Modellverzeichnis und Werkzeug zur Prüfung des Bibliotheksbestands hinzugefügt.

---

# Flight Assist 0.5.42 · 30.12.2026

- Neue Seite **Flight Deck** neben Cockpit, mit Tempo, G-Last, 30-Sekunden-Kurven, Boost, SCM und NAV, Standort, Leistungswerten und lokaler Ereignisliste.
- Drehbare 3D-Schemata, freiwilliger OBJ-Import, Schildring sowie Werte für Zustand, Schilde, Wasserstoff und Quantum-Treibstoff.
- 24 Bedienfelder, Direktzugriff auf Energie, Crew, Medic und Flotte sowie 19 zusätzliche Zuordnungen für manuelle SDK-Einzelbefehle. Bestätigung für kritische Aktionen erweitert.
- Neue getrennte Freigabe für Standort und CrimeStat. Erweiterung des Display-Managers, der Displays-Tour, der Hilfe und der Offline-Demos.
- Platz am Rand für Schildbeschriftungen auf schmalen Geräten korrigiert. Profile mit zwölf umbenannten Grundseiten und zwölf Kopien geprüft.

---

# Flight Assist 0.5.41 · 30.12.2026

- Mietserver als Hauptserver und getrennt gekoppelter PC als Reserve. Nach zwei Netzwerkfehlern startet der zuvor ausgewählte lokale Host mit gespeicherter Identität, Platzanzahl und Port. Gemeinsame manuelle Rückkehr. Windows-Assistent MIETSERVER.cmd im Ubuntu-Paket.
- Crew Link als eigenständige PC-Seite ergänzt. Direkte TLS-Verbindungen, befristete Einladungen, Bestätigung, Gerätevertrauen, Sperren und gespeicherte Server.
- PC-Host mit optionaler NAT-PMP-Freigabe, Ubuntu-Dienst mit architekturabhängigem Start und eigener Anleitung. Es wird keine Firewallregel automatisch angelegt.
- Getrennte Freigaben für Spielwerte, Pilot, Schiffskanal und Zusatzanzeigen. Flotte, Schiffsstatus, Medic, Notruf, Rollen, Startabfrage, Checkliste und Kanalzuordnung.
- Verbindungsstatus, Ersatzhost, freiwillige Anmeldung bei Programmstart und verschiebbares PC-Overlay.
- Sieben Ansageereignisse im Voice Studio und unter Warntöne. Namen nur bei eindeutiger Zuordnung und unterstützter Lautschrift.
- Crew-Ansichten für gekoppelte Displays, interaktive Offline-Demo, erweitertes Tutorial, Displays-Tour und Hilfe.

---

# Flight Assist 0.5.40 · 30.12.2026

- Rufnamen bei fehlendem eSpeak NG beibehalten. Für unbekannte lateinische Rufnamen verwendet Piper eine lokale Buchstabierhilfe. Der Zusatz Commander wird bei doppelter Eingabe bereinigt.
- Die Hörprobe übernimmt die aktuelle Namenseingabe. Auch die siebte Probe der Stimmenauswahl verwendet die persönliche Begrüßung. Begrüßung und Rückkehr lassen sich im Voice Studio einzeln anpassen. Die lokale letzte Ansage zeigt die personalisierte Fassung. Der Privatmodus blendet Namen aus.
- Schiffskanal als früheren optionalen Auslöser ergänzt. Frischeprüfung, Wiederholschutz, Sitzbestätigung bei Übergangsframes und Rückkehrzeit berücksichtigt. Eine wartende Begrüßung bleibt bis zu zehn Sekunden hinter höher priorisierten Ansagen eingereiht.
- Crew bleibt auch bei fest gewählter Großansicht erreichbar. Puls, Körpertemperatur und Verbindungszustand ergänzt. Vitalität im Standardlayout hervorgehoben.
- Tutorial, Displays-Tour, Hilfe im Browser und Testwerkzeuge erweitert.

---

# Flight Assist 0.5.39 · 30.12.2026

- Automatischer Heimnetzstart wartet bei fehlender Verbindung auf die gespeicherte private PC-IP.
- Fünf Geräteschalter für Vertrauen, Wiederverbindung, Control Deck, Pip-Tasten und letzte Ansicht ergänzt. Bestehende Kopplungen behalten ihre bisherigen Einstellungen.
- „Alle sperren“ löscht auch gespeicherte Steuerrechte. Widerruf und manuelle Pause unterbrechen automatische Verbindungsversuche.
- Direkte Schaltflächen für die Begrüßung in Copilot und Hilfe. Crew zeigt bei bekanntem Sitz die eigene Funktion im Kopf der Anzeige.
- Tutorial auf 27 Schritte, Displays-Tour auf 46 Schritte erweitert. Suchhilfe, Browserhilfe und Startanleitung aktualisiert.

---

# Flight Assist 0.5.38 · 30.12.2026

- Den von Windows zurückgewiesenen erneuten Schlüsselexport entfernt.
- Lokalen HTTPS-Test um Serverneustart und Identitätsvergleich ergänzt.
- Vor dem Release-Tag den Windows-Build auf main automatisch prüfen. Bestehende Ordnerwahl beibehalten.

---

# Flight Assist 0.5.37 · 30.12.2026

- HTTPS-Schlüssel für den lokalen Displayserver getrennt geladen. Zusätzliche Tests und TLS-Diagnose für GitHub Actions.
- Manuelles Setup zeigt die Zielordnerauswahl auch bei einer vorhandenen Installation.

---

# Flight Assist 0.5.36 · 30.12.2026

- Schwache Hangarbeschriftungen werden mit einem zweiten Kontrastwert geprüft. Beide Durchgänge zählen zusammen als ein Bild. Eine schwächere, gleich gute Gegenmarke kann die Richtungsanzeige stoppen.
- „Landeansicht nach Flugdaten“ ergänzt Cockpit und Displays um einen optionalen Einstieg ohne ATC und um eine Aufsetztendenz. Die Trigger erzeugen weder Ansagen noch Spieleingaben.
- Desktop und Displays verwenden dieselbe freigegebene Anflugansicht. Die Automatik unterscheidet laufende Erfassung, Mehrdeutigkeit und veraltete Bilder.
- Android erhält einen eigenen .crt-Export und einen Dateivergleich für die USB-Übertragung. Der iPad-Export bleibt verfügbar. Die bestehende HTTPS-Prüfung bleibt erhalten.
- Tutorial, Displays-Tour und Hilfe erweitert. Zwei bisher fest verdrahtete Sprünge im Tutorial führen wieder zum Editor und zum PC-Designer.

---

# Flight Assist 0.5.35 · 30.12.2026

- Die automatische Fenstererkennung sucht zusätzlich das Wort HANGAR. Blaue, sehr kleine und zweizeilige XL-Marker werden unterstützt. Zusammengehörige Zeilen liefern einen gemeinsamen Mittelpunkt.
- Unter Displays gibt es eine optionale Einrichtung für Safari. Ein eigenes Zertifikat pro privater IP lässt sich auf dem PC speichern, überprüfen und wieder auf das bisherige Standardzertifikat zurückstellen.
- Anzeige getrennter SHA-256-Fingerabdrücke für Server und Stammzertifikat. Anleitungen und Regressionstests ergänzt.

---

# Flight Assist 0.5.34 · 30.12.2026

- Neue Sitzungsoption „Pips vom MFD lesen“ und lokale Kalibrierung je Schiffsklasse.
- Energie → Spiel zeigt optisch geschätzte Zahlen und farbige Balken auf gekoppelten Mobilgeräten. PC-Monitore können die Messung ebenfalls anzeigen.
- Bei unsicheren Werten erscheint ein Strich. Ablesen erteilt keine Steuerrechte. Plan und manuelle Eingaben bleiben getrennt.
- Automatische Hangarsuche und Pip-Auswertung können ein gemeinsames Fensterbild verwenden. Einrichtungsdialog, Hilfe, Displays-Tour, Startanleitung, Vorschau und Regressionstests ergänzt.

---

# Flight Assist 0.5.33 · 30.12.2026

- Neue Ansicht Energie → Spiel für Tablet und Handy mit sechs Plus- und Minustasten. Direkter Einstieg aus Control Deck. Planwerte bleiben separat.
- Windows-Standardtasten nach ausdrücklicher Freigabe je gekoppeltem Gerät. Wartet auf Vordergrund, Sitzplatz und aktive Telemetrie. Keine zusätzlichen Treiber oder Tastaturprogramme.
- Das Schlosssymbol der Deck-Schalter entfällt. Hinweise nennen fehlende Voraussetzungen. Der Layoutschutz, die Freigabe für SDK-Befehle und die Bestätigung kritischer Aktionen bleiben erhalten.
- Tutorial, Displays-Tour, Hilfe, Win64-Startanleitung und automatisierte Prüfungen ergänzt.

---

# Flight Assist 0.5.32 · 30.12.2026

Die automatische Fensteraufnahme berücksichtigt helle deutsche Beschriftungen mit zweiter Zeile. Die bestehende Erkennung für grüne Schrift bleibt erhalten. Neuer Hinweis im aktiven Overlay bei fehlender Peilung, aktualisierte Hilfe, Einführung und Offline-Regressionstest. Keine Änderung der Spielsteuerung.

---

# Flight Assist 0.5.31 · 29.12.2026

- Neue Seiten Control Deck und Energie mit 14 zusätzlichen Kacheltypen. PC-Designer, Gruppenprofile und Seiten je Schiff bleiben verwendbar.
- Lokale SDK-Abfrage, kopierbare Liste, getrennte Freigabe je Gerät und Sitzung, Einmalanforderungen und Bestätigung kritischer Befehle. Joystick-Einzelbelegung optional.
- Lokale Pip-Planung mit Farbbalken. Eigene Live-Schritte nur bei gemeldeter und zugeordneter Aktion.
- Eigene Seiten werden über numerische Kopiekennungen erkannt. Die Energieseite zählt nicht mehr gegen das Limit von zwölf Kopien. Einführung, Tour, Kurzhilfe und Hinweise zur Steuerung aktualisiert.

---

# Flight Assist 0.5.30 · 29.12.2026

- „Hangar automatisch verfolgen“ speichert die Entscheidung für weitere Anflüge und Neustarts. Kein manuelles Öffnen der Verfolgung oder Auswählen eines Fensters im Automatikbetrieb erforderlich.
- Lokale Bildauswertung des aktiven Star-Citizen-Fensters ergänzt. Der bisherige manuelle Weg bleibt verfügbar. Die Automatik merkt sich einen eigenen Zielversatz in Prozent der Schrifthöhe.
- Fokuswechsel und Aufsetzen geben die Bildquelle frei. Stoppen und Fortsetzen sind über Hangar Assist und Tray möglich. Bei verlorener Telemetrie kein stiller Wechsel zum reinen Bildbetrieb.
- Abtastung für hohe Auflösungen angepasst, nachdem eine große Hangarbeschriftung bei 2560 × 1440 übersehen wurde.
- Regressionstests, lokale Bildwiedergabe für Entwickler, Tutorial, Suchhilfe, Profilübernahme und Installationshinweise erweitert.

---

# Flight Assist 0.5.29 · 29.12.2026

- Im Verfolgungsfenster führt „Im Spiel anzeigen“ zur Auswahl eines einzelnen Fensters. Bei deaktivierten Widgets oder abgeschaltetem Cockpit-Overlay erscheint ein Hinweis.
- Die Zielmarkierung umfasst einen gelben Kreis, Schriftklammern und den Korridor. Im Spiel werden außerdem Bildversatz und Schriftähnlichkeit angezeigt. Ohne Telemetrie sind keine Geschwindigkeits- oder Bremswerte sichtbar.
- Eigener Overlay-Test ab Spielfokus, 15 Sekunden Dauer und Abbruch nach 45 Sekunden ohne Wechsel ins Spiel. Aufruf auch aus dem Tray. Der Test sendet keine Beispielwerte in die Live-Führung.
- Testprofil, Suchhilfe, Tutorial und Windows-Paket aktualisiert.

---

# Flight Assist 0.5.28 · 29.12.2026

- Optionale Zielverfolgung über ein freigegebenes Fenster ergänzt. Die Führung startet nach drei passenden Bildern mit gültigen Flugdaten. Der vertikale Zielversatz ist einstellbar.
- Der Hangar Assist zeigt jetzt horizontale und vertikale Bildrichtung im Cockpit und auf Wunsch auf verbundenen Displays. Bei unklarer Schrift oder Bildausfall erscheint kein Korridor.
- Veraltete Bildmeldungen, Mehrdeutigkeiten und Sprünge werden verworfen. Ein erkannter Wechsel zu „LANDING GEAR“ darf die alte Peilung nicht verlängern. Bei Richtungsverlust werden offene Peilungsansagen entfernt.
- Neuer lokaler Testflug, Videovorschau mit Pause und Zeitleiste, Stopp im Tray und separate HTML-Vorschau.
- Tutorial, Displays-Tour, Suchhilfe, Testprofil, Installerverweise, Browserprüfungen und Regeltests erweitert.

---

# Flight Assist 0.5.27 · 29.12.2026

- Neue Seite Hangar Assist mit automatischem Start bei erkannter Hangarfreigabe, manuellem Start, optionaler Tastatur- und Joystickbelegung, Abschaltung beim Landen und eigenem Übungsmodus.
- Sichtlinie manuell setzen oder einen Marker auf einem ausgewählten Standbild anklicken. Rahmen und Trichter mit Sichtfeld, Akzent, Deckkraft und Nachtmodus. Schematische Draufsicht bei vorhandener Schätzung.
- Geschwindigkeitsstufen, vier zuweisbare Profile und acht Ereignisse für Warntöne und Voice Studio. Flugbuch mit Tempobewertung und roten Phasen.
- Automatischer Wechsel auf Wunsch für verbundene Geräte, Rückkehr und Einzelabschaltung. Anzeige in allen vier bisherigen Designs. Offline-Demo ergänzt.
- Zeitstempel beim Start vereinheitlicht, Schwellenübertritt bei 50 Metern stabilisiert, veraltete Hinweise verworfen und Layout für kleine Geräte korrigiert.
- Tutorial auf 17 und Displays-Tour auf 28 Schritte erweitert. Suchhilfe, Installationshinweis und Windows-Testprofil aktualisiert.

---

# Flight Assist 0.5.26 · 29.12.2026

- Systemcheck erkennt Menü, fehlende Spielerdaten, veraltete Pakete und Simulation. Eine automatische Ansage setzt einen nutzbaren Audioausgang voraus.
- Hörtraining verbirgt die Lösung in der Statuszeile. Der Konfliktsimulator respektiert deaktivierte Gefahren. Echte Meldungen beenden laufende Übungstöne und Testansagen. Bei einem Wechsel des Reiters bleibt die vorläufige Geräteauswahl erhalten. Fehlende Ausgänge sind markiert.
- Bei Gefahrenstufen gilt die Schwelle für den aktuellen Messwert. Die Toleranz von zwei Prozentpunkten greift nur für das erneute Auslösen. Ein fehlender Wert beendet die Wiederholung. Bei kurzem Aussetzer löst derselbe Wert keine doppelte Ansage aus.
- Endanflug blendet die Sinkempfehlung am Boden und bei ungültigen Werten aus. Der Display-Manager zeigt die Werte der aktiven Großansicht. Unbekannte Schildaufteilungen bleiben leer. Nach dem Ausschalten werden alte Browsermeldungen im Manager verworfen.
- Ereignismarker speichern nur den Zeitpunkt und das Modell. Die Zeitreihe behält ihren Abtastrhythmus. Beim Gehen nach dem manuellen Sitzungsende bleibt der Verlauf erhalten. Die erste Buchung nach einem Sitzungswechsel zählt zur neuen Sitzung.
- Vorgemerkte Berichte werden bei Löschung verworfen. Bei einem Schreibfehler kehren die Schalter für das Trainingsarchiv, die Trendansage und den gesprochenen Systemcheck zum gespeicherten Zustand zurück.

---

# Flight Assist 0.5.25 · 29.12.2026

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

Tutorial, Displays-Tour, Hilfesuche und mobile Kurzhilfe erweitert. Die Wiedergabe verwirft nach dem Löschen auch einen pausierten Ausschnitt. Die Sprachverarbeitung begrenzt übersteuerte PCM-Werte. Die Testkopie berücksichtigt das Profil von 0.5.24.

---

# Flight Assist 0.5.24 · 29.12.2026

- Zusatzanzeigen bleiben optional. Beim bewussten Stopp signalisiert der PC verbundenen Browsern die Pause. Nach Neustart des Heimnetzes genügt bei unveränderter Kopplung „Erneut verbinden“. Die automatische Wiederverbindung bleibt bei einer Unterbrechung aktiv.
- Temporäre Seiten aus dem Display-Manager überschreiben die manuelle Seitenwahl nicht mehr. Gespeicherte und exportierte Profile behalten die lokale Wahl. Ein zu großes Profil ersetzt den letzten gültigen Browserstand nicht.
- Radarhöhe funktioniert in Zusatzanzeigen und Flugbuch unabhängig von der optionalen Höhe über dem Meeresspiegel.
- Bei fälligen Warntonwiederholungen entscheidet die Priorität, bei Gleichstand die Wartezeit. Nur die aktuelle Schildstufe wiederholt sich. Fehlende Treibstoffwerte stoppen die jeweilige Wiederholung.
- Die Wiedergabe folgt den Zeitstempeln. Bei letzter Probe im Steigflug oder gleichem Zeitstempel gibt es keine Landungsnote und keinen Kommentar. Ein Fahrwerkswechsel am Boden zählt nicht zum folgenden Anflug.
- Hilfe, Tutorial, mobile Kurzhilfe und Testanleitung sind aktualisiert.

---

# Flight Assist 0.5.23 · 29.12.2026

- Displays werden zur abschaltbaren Zusatzoption. Ohne aktive Zusatzanzeigen bleiben Bildschirmfenster und Heimnetzdienst aus.
- Display-Manager mit vereinfachter Live-Vorschau, Seitenkopie und zentralen Profilen. Hochformatlayouts, dynamische Größen und Hilfen für fehlende Werte.
- Flugbuch mit lokalem Flugrekorder, Landungsbewertung, nach Modell gefiltertem Vergleich, Ausgabeprotokoll und Nachflugbericht.
- Warntöne mit vier Ausgabemodi, 40 Werkssignalen, Favoriten, Mehrfachzuweisung, Import und Profilen. Signaldesigner und dynamische Stufen für sechs Messgrößen. Adaptiver Copilot für Flugphasen.
- Einführung, Hilfesuche, Display-Tour und mobile Kurzhilfe aktualisiert. Offline-Hörprobe hinzugefügt.

---

# Flight Assist 0.5.22 · 29.12.2026

- Persönliche Live-Ansagen zu Missionen, Fristen, Kontostand, Buchungen und eigenen Regeln berücksichtigen den Privatmodus auch nach dem Einreihen. Anonyme Begrüßungen sind möglich.
- Ein verfrühter oder deaktivierter manueller Gruß blockiert die spätere Rückkehr oder den Einstieg in ein anderes Modell nicht mehr.
- Gemeinsame Sauerstoffprüfung für Sprache und Anzeige. Ein unplausibler Einzelwert reicht nicht zur Bestätigung. Die Schwelle berücksichtigt den SDK-Gleitkommawert für zehn Prozent.
- Displaydaten werden zusammenhängend gelesen. Bei einem Kontextwechsel entfallen alte Reisezeiten und unpassende Kontostände. Dieselbe quittierte Warnung bleibt beim Öffnen und Schließen des Menüs quittiert.
- Die Diagnose reagiert sofort auf erkannte Verbindungsabbrüche. Beim erneuten Koppeln mit gültigem Cookie wird das Gerät ersetzt.
- Eine außerhalb der Instrumente beendete Mausbewegung sperrt den Designer nicht mehr. Beim Schließen während einer Übernahme wartet der Designer auf die Antwort oder das Zeitlimit.
- Bei beschädigten Displayeinstellungen startet die Monitorseite mit sicheren Standardwerten. Vor dem Speichern wird eine Sicherung angelegt oder das Überschreiben gesperrt. Fehlgeschlagene Änderungen an Monitor-Start und lokaler Kontostandsfreigabe werden im Kontrollkästchen zurückgenommen.
- Das Testprofil berücksichtigt 0.5.21, zugehörige Boost-Töne und freigegebene lokale Cockpitdateien. Vollbild ermittelt die Monitorgrenzen erneut. Startanleitung, Tutorial und Hilfe ergänzt.

---

# Flight Assist 0.5.21 · 29.12.2026

- PC-Designer mit Live-Vorschau für gekoppelte Browsergeräte. Speichern erst nach Auswahl am PC. Rückmeldung und Abbruch vom Zielgerät. Eine getrennte Offline-Demo stellt die zwei Ansichten nebeneinander dar.
- Acht Vorlagen, Zeitkurven, Landeanzeige, zeitlich begrenzte Warnansicht und Verbindungsdiagnose. Tageszeitabhängige Dimmung und optionales Wachhalten im Browser.
- Frühere Profile werden ohne Zwangsumstellung gelesen. Zusätzliche Schalter sind anfangs aus. Ungültige Radarwerte und Radarhöhe im Quantum werden ausgeblendet. In der Vorschau kann durch längere Seiten gescrollt werden.
- Displays-Tour um acht Schritte und Direkteinstieg ergänzt. Hilfesuche und mobile Kurzhilfe erweitert. Eigenständiges Windows-Testprofil mit Übernahme der bisherigen Monitorlayouts.

---

# Flight Assist 0.5.20 · 29.12.2026

- Neue getrennte Symbole für Anwendung und Tray. Die Displayansicht übernimmt das Motiv von Tray V2.
- Produktname Flight Assist. „Classic“ übernimmt bisherige Designprofile. Hinweis unter Hilfe → Programminfos. Neuer Befehlsschalter --flight-assist, frühere Befehle bleiben gültig.
- Tutorial erweitert, Displays-Tour und Kurzhilfe ergänzt. Themenfilter und Textsuche für die Hilfethemen einschließlich der Änderungen aus 0.5.15 bis 0.5.19.
- Ausbleibende Lebenszeichen starten die Browserverbindung neu. Verspätete Ereignisse einer alten Verbindung stören die neue Sitzung nicht mehr. Bei geöffnetem Spielmenü stehen keine Live- oder Kontodaten auf dem Display. Negative Quantum-Restwerte entfallen.
- QR-Einladungen werden beim Verlassen der Seite, bei Privatmodus und beim Ausblenden des Fensters sofort zurückgenommen. Andere Netzwerkadapter ersetzen die gespeicherte IP beim Aktualisieren nicht. Eine beschädigte Geräteliste blockiert nur das Heimnetz.
- Unvollständige Importe werden verworfen. Ein beschädigtes Original bleibt bis zum Import eines gültigen Profils geschützt. Umbenannte Vorlagen zählen nicht als Kopie. Ungenutzte Schiffszuordnungen belegen keinen Platz. Alle 33 Instrumente passen auf eine Seite mit Scrollen. Demo blendet unpassende Pilotendaten und Reisezeiten aus.
- Falsche Rufnamen bleiben im Eingabefeld korrigierbar. Der Fehler wird beim Klick auf Speichern nicht mehr durch eine irreführende Bestätigung ersetzt.

---

# CLIN Flight Assist 0.5.19 · 29.12.2026

- Neuer Bereich Displays und zwei zusätzliche Einträge im Tray. Unabhängige Windows-Fenster und Vollbild mit optionalem Start je Monitor.
- Gemeinsam verwendete Anzeige für PC und Browser mit vier Designs, neun Grundseiten, eigenem Rastereditor, Seitenkopien, Profilimport und -export. Die Bedienleisten können bei Live-Daten ausblenden.
- Optionale verschlüsselte Anzeige im Heimnetz mit privater IPv4-Auswahl, Einmal-QR, Geräteübersicht, Einzelwiderruf und separater Freigabe des Kontostands.
- Automatische Phasen- und Modellzuordnung, Nachtmodus, Standby und Wiederverbindung. Fehlende Messwerte werden als Strich angezeigt. Die Warnleiste ergänzt die bestehenden lokalen Ansagen.
- Zusätzliche .NET- und Browserprüfungen. Beschriftungen bei vergrößerter Schrift korrigiert. Testprofil und Versionsangaben aktualisiert.

---

# CLIN Flight Assist 0.5.18 · 29.12.2026

- Die Erstbegrüßung nennt das Schiffsmodell ohne Hersteller. Die Option lässt sich unabhängig von Hall und Rückkehr deaktivieren.
- Die Vorschau verwendet bei fehlendem Modell die Asgard als Beispiel. Die Live-Ansage bleibt bei fehlender Modellinformation neutral.
- Ergänzt wurden lokale Lautschriften für Katalogbezeichnungen, M80 und Entrophie. Personalisierte Sätze werden mit Piper im Arbeitsspeicher erzeugt. Beim Einschalten der Privatsphäre wird eine laufende Erstbegrüßung gestoppt.
- Das getrennte Windows-Testprofil kann auf Einstellungen und Modelle der Version 0.5.17 zurückgreifen.

---

# CLIN Flight Assist 0.5.17 · 29.12.2026

- Begrüßung und Rückkehr haben eigene Schalter, Hörproben und einen gemeinsamen zuschaltbaren Raumhall. Beide Live-Ansagen sind zunächst aus. Unterstützt werden Deutsch und Englisch sowie ein optionaler Rufname.
- Der Einstieg wird über die bestätigte Pilotenrolle in einem Raumschiff erkannt. Optional ersetzt Strg + Umschalt + F9 die nächste Sitzansage durch eine manuelle Meldung zu Fuß.
- Keine erneute Erstbegrüßung bei kurzem Aufstehen, Wechsel des Geschützturms oder Wiederverbindung im Sitz. Dringende Warnungen dürfen beide Ansagen unterbrechen.
- Die Windows-Testkopie nutzt ein eigenes Profil und kann auf vorhandene Stimmen des Testprofils 0.5.16 zurückgreifen.

---

# CLIN Flight Assist 0.5.16 · 29.12.2026

- Neu unter Copilot → Stimme sind Karlsson Low, Pavoque Low, Thorsten High, Kristin, John, Bryce und LJ Speech High.
- Voice Studio unterstützt Aegis-Aufnahmen für Fahrwerk, Triebwerke, Waffen, Schilde und Aufsetzen. Getrennte männliche Piper-Ansage bei bestätigter Hangaranfrage, mit optionaler eigener Aufnahme.
- Warntexte verwenden beim Vorbereiten und beim Sprechen dieselbe Lautschrift. Individuelle Ansagetempi werden gruppiert vorbereitet. Modelltests hinterlassen keine temporären Sprachdateien im dauerhaften Cache.
- Die deutsche Meteransage unterscheidet „ein Meter“ und „eins“. Neue Hörproben unterbrechen laufende Live-Ansagen nicht über die Modell- und persönliche Vorschau.
- Veraltete Ansagen bei Wechsel von Fahrwerk, Schilden, Waffen und Boost werden erneut geprüft. Bei SDK-Ausfall wird die Flugwarteschlange vor der nächsten Game.log-Ansage bereinigt.
- Überlauf beim Voranstellen eines zwei Sekunden langen Tons bei hoher Wiedergaberate beseitigt. Vollständig stumme Aufnahmen werden abgelehnt.

---

# CLIN Flight Assist 0.5.15 · 21.12.2026

Piper erhält für übliche Boost-Prozentangaben von 0 bis 100 eine lokale Aussprache in Deutsch und Englisch. Die Zeilenvorschau meldet Audiofehler. Einzelton, Doppelton und importierte WAV/MP3 sind pro Boost-Stufe mit oder ohne Stimme verfügbar. Hover Assist erhält einen Schatten und startet transparent ohne Rahmen. Alte Rahmen mit 80 oder 80,75 % Hintergrund gelten einmalig als Standard. Andere Kombinationen bleiben erhalten.

---

# CLIN Flight Assist 0.5.14 · 21.12.2026

2 m Standardziel, ab 20 m adaptive oder lineare Bewegung, Einblendung weiterhin bis 30 m. Einstellbare Stabilitätszeit, automatische Ausblendung, Schrift, Strich, Rahmen, Deckkraft und Positionssperre. Eigene Tastenkombination, Kalibrierung zurücksetzen und Standardwerte. HUD-Wechsel, Duplikat, Umbenennen, Import und Export berücksichtigen das Widget.

---

# CLIN Flight Assist 0.5.13 · 21.12.2026

Eigenständiger Hover Assist mit VTOL-Automatik, zuschaltbarem Strg+Alt+H, verschiebbarer Vorschau, Größen- und Deckkraftregler, schiffsspezifischer Bodenreferenz und optionaler Ansage nach einer Sekunde innerhalb der Höhen- und Vertikalratengrenzen.

---

# CLIN Flight Assist 0.5.12 · 21.12.2026

Update-Karte ohne automatische Fokusübernahme, mit Schiffssymbol, Versionen, Größe, Änderungsnotizen und direktem Update nach Klick. Später verschiebt um 24 Stunden. Anzeige 15 Sekunden, im Spiel an, Ton aus. Einstellbare Zeiten, Vorschau, Fortschritt und Erfolgsmeldung. Auto Deploy 1.1 separat mit frischem Buildordner und Prüfung der vorgemerkten Dateien.

---

# CLIN Flight Assist 0.5.11 · 20.12.2026

Das Hauptfenster erhält seine Startadresse erst nach der Instanzprüfung. Helfer, Zweitstart und Companion setzen keine ungültige Startadresse mehr. Vorzeitiges Ende zeigt den Exitcode. Wartezeit bis 60 Sekunden. Versionsvergleich über drei Komponenten. Vorhandene Installer werden nur nach erneutem Größen- und SHA-256-Abgleich mit dem aktuellen Release verwendet.

---

# CLIN Flight Assist 0.5.10 · Desktop T1 · 20.12.2026

Eigene Regeln mit konfigurierbaren Ausgaben und Profilen ergänzt. Unter Finanzen auf dieselben Einstellungen wie im Bordcomputer zugreifen. Kontostandansagen bleiben bei schnellen Buchungen einzeln in der Sprachwarteschlange. Die Wartefrist für Geldansagen beträgt jetzt 45 Sekunden. Vorhandene Sicherheitswarnungen haben Vorrang. Neuer optionaler Langzeittest über CLIN_LONG_REPLAY.

---

# CLIN Flight Assist 0.5.9 · Desktop T1 · 20.12.2026

Lokaler Entwicklungsstand auf Grundlage des vorliegenden Quellpakets 0.5.8 Desktop T1. Frühere Abschnitte dokumentieren die Historie. Kein Tag und keine Veröffentlichung von 0.5.9. Der Git-Arbeitsbaum von main einschließlich DEPLOY.cmd und GitHub Actions lag hier nicht vor.

## Implementiert

Unter Einstellungen → Zu den Updates → Version prüfen erscheinen die laufende und die veröffentlichte Version, der Zeitpunkt der Prüfung in dieser Sitzung und die gemeldete Installergröße. Die Anzeige unterscheidet lokal neuer, aktuell, Update bereit, fehlende Dateien und Fehler. Ältere Änderungsprotokolle entfallen bei lokal neuerer Version. Die Hinweise zeigen Versionsüberschrift, bereinigte Listen, Links als Text und hervorgehobene Linkbezeichnungen. Die optionale Startprüfung installiert nichts selbst.

„Jetzt aktualisieren“ ist die Zustimmung. Vorher Eingaben speichern und eine laufende SDK-Aufnahme beenden. Nur bei einem neueren stabilen Release im offiziellen Repository mit hochgeladenem Setup und passender .sha256-Datei wird der Knopf aktiv. Download mit Prozentanzeige und Abbruch, Größenprüfung und SHA-256-Abgleich. Das Setup bleibt unsigniert. Die Prüfsumme kommt aus demselben Release. Fremde Quellen dienen ausschließlich der Anzeige.

CLIN kopiert die bisherige Anwendung, startet den Helfer aus der Kopie und wartet auf dessen Bereitschaft. Nach Freigabe und Schließen von CLIN sichert der Helfer das Benutzerprofil einschließlich Unterordnern und startet Inno Setup ohne manuelle Dialogfolge. Der Helfer prüft den Rückgabecode und die installierte DLL-Version. Danach startet CLIN aus dem Installationsordner und bestätigt die Version. Die Downloadseite bleibt optional.

---

# CLIN Flight Assist 0.5.8 · Desktop T1 · 20.12.2026

Lokaler Teststand auf Grundlage von 0.5.7 Desktop T2.3. Dieser Eintrag hat Vorrang vor den historischen Abschnitten. Keine Veröffentlichung oder Windows-Abnahme. Alle übrigen angenommenen Aufgaben bleiben gültig.

## Implementiert

- Unter Widgets schaltet der grüne oder graue Hauptknopf alle Desktop-Widgets. Der Haken im Tray, der globale Hotkey und die lokalen CLIN-Befehle steuern denselben Zustand. Einzelne Widgets per Häkchen, im Tray oder per belegter Taste umschalten. Aus behält den letzten Stil. Die Sperre gilt auch bei Vorschau und automatischen Ereignissen. Audioschalter und abgetrennte Telemetriefenster bleiben unabhängig.
- HUD-Profile mit Auswahl, Neuanlage, Umbenennen, Duplizieren, Löschen, visueller Gesamtvorschau und JSON-Austausch. Die bisherige Auswahl erhält beim ersten Start einen freien Namen. Sechs Standardprofile sind separat anpassbar. Zurücksetzen sichert eine Kopie. Bestehende Namen werden beim Import nicht überschrieben. Exportiert werden 35 Darstellungen ohne Konten, Timer, Tasten oder Schiffszuordnung. Umbenennen erhält Schiffszuordnungen. Das frühere Custom HUD ist als Auswahlvorlage erreichbar.
- Profil wählen, Instrument anhaken und auf den Namen klicken. Stil, Größe, Farbe, Transparenzen und Position gelten im aktiven HUD. Entsperrte Widgets bleiben verschiebbar. Änderungen speichern automatisch. Die schematische Gesamtvorschau enthält keine Live-Werte. Ereignisanzeigen benötigen weiterhin ein passendes Ereignis.
- Zehn gezeichnete Navigationssymbole, goldene Markierung, Beschriftungen im offenen Menü, Tooltips und gespeicherter Klappzustand. Helle eingerückte Überschriften, insbesondere bei „Meine HUD-Layouts und Schiffszuordnung“.
- Unter Bordcomputer → Flugüberwachung und Quantum → Buchungen die Ansagen aktivieren und speichern. Die Einstellung SaldoAnsagen bleibt erhalten. Vorgabe ist Betrag. Optional stehen Kontostand und Beides bereit. Einnahmen, Ausgaben und Mindestbetrag sind separat einstellbar. Erfassung unter Verwaltung → Finanzen aktivieren. Deutsche und englische Ausgabe mit IPA. Bei aktivem Privatmodus keine neue Finanzansage. Betrag wird nicht als Sprachdatei zwischengespeichert. Aufeinanderfolgende Betragsmeldungen teilen sich keinen Ersetzungsplatz. Warnungen haben Vorrang. Nach 20 Sekunden verfallen alte Betragsmeldungen.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.3 · 20.12.2026

Unveröffentlichter Teststand auf Desktop T2.2. Diese Angaben haben Vorrang vor früheren Statusmeldungen. Alle übrigen angenommenen Aufgaben bleiben gültig.

## Implementiert, praktische Abnahme offen

- HUD-Bibliothek mit benannten Layouts, Positionen, Bildschirmkoordinaten, Darstellungsoptionen, Gruppen und optionaler Zuordnung zur erkannten Schiffsklasse. Hotkeys und Timer bleiben unabhängig. Die Gruppenbewegung greift beim Loslassen für sichtbare entsperrte Fenster. Zusatzanzeigen haben eine integrierte Werte-Vorschau.
- Mehrere parallele Countdowns, Erinnerungen und manuelle Raffinerieaufträge mit UTC-Endzeiten und optionalem Tray-Hinweis. Maximal 500 gespeicherte Einträge insgesamt. Erinnerungen sind ab Fälligkeit 30 Sekunden sichtbar. Bei Programmende erfolgt keine Hintergrundbenachrichtigung. Änderungen des beobachteten Auftrags lassen sich für 12 Sekunden einblenden.
- Voice Studio mit Bass, Höhen, Wärme, Roboter und Funk, einklappbaren Bereichen und Entwurfsanzeige. Stimmprofil enthält Stimmauswahl, Sprache, Tempo, Lautstärke und VoiceStudio-Daten. Stimmaktivierung und Speichern des Klangs sind getrennte Schritte. Dateien, globale Alt-Einstellungen und lokale Aufnahmezuordnungen bleiben separat.
- Neue Katalogoptionen, Kosten- und Lizenzgrenzen sowie Machbarkeitsprüfung in STIMMEN.md. Hilfe aktualisiert. Der Katalog lädt nichts automatisch. Vorhandene Lessac-Modelle bleiben erhalten, neue Downloads sind bis zur Klärung deaktiviert.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.2 · 20.12.2026

Unveröffentlichte Testkopie auf T2.1. Dieser Abschnitt und die Ergänzung T2.1 haben Vorrang vor früheren Angaben.

## Implementiert, Windows-Abnahme offen

- Komplette Telemetrie mit eigenem CLIN-Rahmen und gespeicherten Normalmaßen, Fensteraktionen auch für entsperrte Module. Das frühere native Fenster entstand in MainWindow.Live.Detach. Layoutwechsel und Widget-Dragpfad beibehalten.
- Einstellungen → Tastenkürzel für Stimme, Quantum, Uhr und alle Widgets. Individuelle Zusatzbelegungen im Widget-Editor. Registrierung über RegisterHotKey. Keine Eingabe ins Spiel.
- Copilot → Voice Studio. Zwei neue Klangprofile, acht zweisprachige Hörproben, einzeln oder als Reihe, auswählbares Piper-Modell, eigene lokale Aufnahmen, benannte Klangentwürfe mit Bearbeitung und JSON-Transfer. Standard „Flight System On.“ inklusive IPA. Bezahlpaket entfernt. Optionale lokale Befehle bleiben. Keine fremden Modelle mitgeliefert.
- Widgets W01 und W03–W35 als erste Implementierung einschließlich Uhr und Quantum, zusätzlich Schildanzeige. W02 blockiert. Sechs HUD-Vorlagen und eigene Auswahl. Standardmäßig keine neuen Einblendungen. Siehe T22-Widgetstatus.md und TESTSTART.txt.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.1 · 20.12.2026

| Aufgabe | Status | Umfang |
|---|---|---|
| T2-09 Erststart | Implementiert | Vier Schritte, Überspringen, Abschluss pro Profil und erneuter Start über Hilfe |
| T2-10 Hilfe | Implementiert | Eigener Menüpunkt, acht Themen, lokale Suche über mehrere Wörter |
| T2-11 AURORA Deutsch | In Entwicklung | Zuordnung eigener lokaler WAV- und MP3-Aufnahmen zu 45 festen Ansagen, Hörprobe, optionale Wiedergabe. Originaldateien und Nachweis der Nutzbarkeit fehlen. Kein frei sprechendes Modell. |
| T2-12 VoiceAttack | Implementiert | Acht optionale lokale CLIN-Befehle per Programmaufruf. Anleitung und Argumente in TESTSTART.txt. Windows-Praxis offen. |

src/App.xaml.cs, src/MainWindow.Audio.cs, src/MainWindow.Companion.cs, src/MainWindow.Desktop.cs, src/MainWindow.Models.cs, src/MainWindow.xaml.cs, src/OperationsCompanion.cs, tests/CompanionTests.cs, tests/PanelTests.cs

---

# CLIN Flight Assist 0.5.7 · Desktop T2 · Fehlerkorrekturen 1 · 20.12.2026

| Aufgabe | Stand im Quellcode |
|---|---|
| T2-01 | Implementiert. Getrennte Widget-Sperren, native Fenster-Treffertests, temporäre Griff-Fläche, Positionsmodus, integrierte Beispielansicht und getrennte Deckkraft. Windows-Test ausstehend. |
| T2-02 | Implementiert. Leere Auswahlroutine durch Wechsel der ersten Gruppe ersetzt. Merkt Modullisten je Vorlage. Zusatzgruppen behalten ihre eigene Auswahl. |
| T2-03 | In Entwicklung. Modell-, Stimmen- und Warnungstest verwenden den Entwurf. Direkter Vergleich mit ausgeschalteten Effekten, Testtext und deutlichere Filter, Sättigung und Verzögerung. T1 verarbeitete im Ansageeditor bereits PCM nach dem Cache. Exakte Ursache des subjektiven Höreindrucks offen. |
| T2-04 | Implementiert. Dateidialog speichert Pfad und LogLesen direkt, ohne weitere Entwürfe zu speichern. Automatische Suche bei leerem Pfad. |
| T2-05 | In Entwicklung. Abgedockte Fenster ohne Standardtitelleiste, Rand zum Skalieren, Andocken und Sperren im Fenster. Vollständige optische Angleichung offen. |
| T2-06/07 | In Entwicklung. Hörprobe direkt bei den Reglern, Anzeige von Profil und Stärke sowie Hinweis zur Tempoübernahme. Tempoübernahme selbst war korrekt. |
| T2-08 | Implementiert. Manuelle Auswahl eingeklappt, Automatik und Kennzeichnung ergänzt. Vorhandene Flugphasen- und Warnregeln unverändert. |

src/MainWindow.Audio.cs, src/MainWindow.Desktop.cs, src/MainWindow.Models.cs, src/MainWindow.Operations.cs, src/MainWindow.VoiceStudio.cs, src/MainWindow.xaml.cs, src/OperationsDesktop.cs, src/OperationsMonitor.cs, src/OperationsVoice.cs, tests/PanelTests.cs, tests/T2Tests.cs

---

# 0.5.7 Voice · Desktop T1 · 20.12.2026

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

---

# 0.5.7 · 19.12.2026

Beim beobachteten Quantum-Start folgt einmal die geschätzte Dauer auf die Startmeldung. Die Pause beträgt standardmäßig 300 ms ab Wiedergabeende. Kritische Warnungen haben Vorrang. Restzeit und Flugzeit am Ende sind standardmäßig stumm. Anzeigen bleiben unabhängig. Die neue Ansicht unter Stimme unterstützt fünf Klangprofile, sprachabhängige Vorlagen, IPA, Wörterbuch, Tempo, Tonhöhe, Pausen, Pegel, Vorschau, Import und Export. Fünf weitere optionale Modelle. Keine Sprachdateien mitgeliefert.

---

# 0.5.6 · 19.12.2026

Das Schiffssymbol ersetzt den Horizont in EXE, Fenster, Kopfzeile und Installer-Konfiguration. Der Tray verwendet weiterhin dasselbe Original. Keine Änderung der Fluglogik oder Benutzerdaten.

---

# 0.5.5 · 19.12.2026

- Automatische Finanzbuchführung mit getrennter Live-Anzeige und Speicherung, Übernahme von 0.5.4, Import, Sicherung, Korrekturen, Suche und Nettoauswertung.
- Flight Procedures und die dazugehörige Eingabeabfrage deaktiviert. Bisherige Überwachung in die vorhandenen Reiter integriert. Eigener Journalreiter.
- Version von Anwendung und Installer angeglichen. Zusätzliche Finanztests und separater Teststarter. Änderungen gegenüber dem 0.5.4-Quellpaket siehe DATEIEN.txt.

---

# 0.5.4 · lokaler Teststand auf 0.5.3

- Kontextabhängige PROX-Filter, unveränderte Grenzwerte für Sinkrate und Pull-up. Priorität für gefährliches Sinken vor PROX.
- Flight Procedures mit Profilen, Editor, lokalen Tasten, Testbetrieb und Protokoll. Weiterhin ausschließlich lesender Zugriff auf das Spiel.
- Türüberwachung, Quantum-Reiseinformationen, Missions- und Saldoüberwachung, Hangarbenachrichtigung, lokales Journal und Konfigurationssicherung.
- Neues Tray-Symbol. Updateansicht und Sicherung vor dem Start des Installers erweitert.

## Dateiliste

Zusätzlich zu diesem Änderungsprotokoll gelten folgende Änderungen gegenüber der vorliegenden 0.5.3-Basis. A kennzeichnet neue Dateien und M Änderungen.

- M	BUILD_INSTALLER.cmd
- A	CLIN_MASTER_UEBERGABE.md
- M	GITHUB.md
- M	INSTALL.txt
- A	KNOWN_ISSUES.md
- A	PROJECT_STATUS.md
- M	README.md
- A	REGELTESTS.txt
- A	ROADMAP.md
- A	SDK_CAPABILITIES.md
- A	START_0.5.4.txt
- M	Setup.iss
- A	TEST_RESULTS.md
- M	src/CLIN.FlightAssist.csproj
- A	src/CLIN_FlightAssist_Ship.ico
- M	src/MainWindow.Audio.cs
- M	src/MainWindow.Fleet.cs
- A	src/MainWindow.InputButtons.cs
- M	src/MainWindow.Language.cs
- M	src/MainWindow.Live.cs
- A	src/MainWindow.Operations.cs
- M	src/MainWindow.Personal.cs
- M	src/MainWindow.Systems.cs
- M	src/MainWindow.Update.cs
- M	src/MainWindow.xaml
- M	src/MainWindow.xaml.cs
- A	src/Operations.cs
- A	src/OperationsMonitor.cs
- A	src/OperationsPlans.cs
- M	src/Rules.cs
- A	tests/OperationsTests.cs
- M	tests/Program.cs
- M	tests/Rules.Tests.csproj
- M	version.json

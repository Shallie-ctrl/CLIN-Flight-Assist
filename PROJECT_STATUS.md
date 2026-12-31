# Flight Assist 0.5.47 · 31.12.2026

**Implementiert** sind die Startprüfung für lokale Monitore, die getrennte Moduswahl und die Aktualisierung von Tour und Hilfe. Der reguläre Windows-x64-Build wurde erstellt. Der ursprüngliche Fehler ist durch die Nutzermeldung belegt. Welche Änderung der Windows-Zuordnung ihn ausgelöst hat, ist offen. Die Abnahme mit zwei physischen Monitoren steht aus.

# Flight Assist 0.5.46 · 31.12.2026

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

Die Abnahme im laufenden Spiel und auf dem Tablet steht aus. Der Mietserver bleibt unverändert.

---

# Flight Assist 0.5.45 · 31.12.2026

## Energie und Schalter

| Funktion | Status | Nachweis oder Grenze |
| --- | --- | --- |
| Kompakte Energieverwaltung | Implementiert | Zehn auswählbare Gruppen, zwei Ansichten, Rückweg und Sollwerte pro Modell |
| Optische Pip-Zahl | Implementiert | Bisherige Erkennung von Waffen, Schilden und Triebwerken |
| Restenergie im Spiel | Blockiert | Keine verifizierte vollständige Zuteilung oder Reaktorkapazität |
| Speed-Limit | Implementiert | Explizites Einschalten bei inaktivem Status mit vorhandener SDK-Aktion |
| Ports und Türschloss | Implementiert | Getrennte Befehle, manuelle Bestätigung für kritische Aktionen |
| Scanner | Implementiert | Moduswahl und Auslösen getrennt. Keine automatische Aktionsfolge |
| Tutorial und Hilfe | Implementiert | Einstieg, Displays-Tour, Suchhilfe, Panel und Startanleitung |
| Windows- und Spieltest | Angenommen | Noch keine Abnahme am realen Client |

**Implementiert** · Linienstärke im Hangar Assist. PC-Overlay, Übungsfenster, Zusatzanzeige und Zielverfolgung. Im Browser geprüft, Windows-Sichtprüfung offen.

---

# Flight Assist 0.5.44 · 30.12.2026

## Ship Commander

| Funktion | Status | Stand |
| --- | --- | --- |
| Atlas und Suche | Implementiert | 88 Modelle, 190 Decks, 3.878 anwählbare Einträge. 2D und drehbare gestaffelte Ansicht |
| Wege, Leitern, Ausgänge und Stationen | Implementiert | Nutzer legt Start fest. 513 Verbindungen über Deckgrenzen. Fehlende Wege werden gemeldet |
| Optionale Einstiegsanzeige | Implementiert | SDK-Modell oder frischer deutscher Kanalhinweis. Auswahl bleibt möglich |
| Crew-Zuweisung und persönliche Navigation | Implementiert | Rollen je Einsatz, Station, Auftrag, Rückmeldung und persönliche Sprachausgabe |
| Captain, Gefecht und Evakuierung | Implementiert | Aufträge, Bereitschaft, Sammelpunkt, Alarm und Entwarnung |
| Schadenskontrolle und Medic | Implementiert | Manuelle Meldungen, freigegebene Vitalwerte und eigene Hilferufe |
| Besatzungsprofile | Implementiert | Vier benannte Profile pro Schiff und Modulzugang auf dem Host |
| Galaxy | Implementiert | Gemeinsame, manuell gesetzte Zugangsmarkierung für Fracht, Raffinerie und Medizin |
| Abweichende Modulwände und fehlende Innenpläne | Blockiert | Keine bestätigten Grundrisse |
| Automatische Innenraumortung und Raumschäden | Nicht unterstützt | Keine belastbaren SDK-Daten |
| Tutorial und Hilfe | Implementiert | 37 Einführungsschritte, 66 Displayschritte, Suchhilfe, Offline-Übung und Kurzhilfe auf der Karte |

Die lokale Testabdeckung ist in TEST_RESULTS.md dokumentiert. Am Spiel noch nicht abgenommen.

---

# Flight Assist 0.5.43 · 30.12.2026

| Bereich | Status | Umfang |
| --- | --- | --- |
| 3D-Bibliothek | Implementiert | 254 Katalogeinträge, 253 Außenformen, 19 Hersteller, lokaler Abruf und OBJ-Alternative |
| Missionen | Implementiert | Freigabe je Gerät, aktueller Auftrag, Ziel, Fortschritt, Restzeit und persönliche Aufgaben |
| Karte | Implementiert | 707 Orte, drei Systeme, Auswahl, Schwenken, Zoom und direkte Distanz |
| Finder | Implementiert | Suche in Orten, Schiffen, Fahrzeugen, Rezepten und Materialien mit Seitenwechsel |
| Industrie | Implementiert | 1.721 Baupläne, Mengen und Fertigungszeit, manuelle Handelsspanne und einzelne SDK-Befehle |
| Kamera | Implementiert | Modellansichten, Zoom, Drehung und bestätigte FOIP-, Kopftracking- und Turmaktionen |
| Crew Planner | Implementiert | Bereitschaft, Aufgaben, Stationsvorschläge für die Ansicht und Sprünge zu Crew, Medic und Flotte |
| Hilfe und Tutorial | Implementiert | Browserhilfe, 35 Einführungsschritte und 60 Schritte der Displays-Tour |
| Originaltexturen, Innenräume und weitere Varianten | Blockiert | Im verfügbaren 3D-Bestand fehlen diese Daten |
| Spielkamera als Videostream | Nicht unterstützt | Kein Videostrom in der verwendeten Telemetrie |
| Praxisabnahme | Vorgeschlagen | Echter Windows-PC mit WebView2, Star Citizen und Android-T80 stehen noch aus |

Die lokale Crew-Verbindung bleibt als Ausfallschutz vorgesehen. Die Einrichtung des Mietservers ist separat offen.

---

# Flight Assist 0.5.42 · 30.12.2026

| Bereich | Status | Nachweis oder Grenze |
| --- | --- | --- |
| Flight Deck, vier Designs, Quer- und Hochformat | Implementiert | Eigene Seite, PC-Zuweisung und Browserprüfung |
| Flugwerte, G-Messer, Leistungsdaten, Ereignisse | Implementiert | Abhängig vom jeweiligen Telemetriesignal |
| Schiffsansicht und Schildsektoren | Implementiert | Vier 3D-Schemata, lokaler OBJ-Import, eine, zwei oder vier Schildflächen |
| Bedienung und Energie | Implementiert | 24 Felder einschließlich 3D und Energie. 36 mögliche SDK-Einzelaktionen inklusive SCM und NAV. Der PC begrenzt sie auf den gemeldeten Katalog |
| Standort und CrimeStat | Implementiert | Standardmäßig aus. Je Browsergerät und für lokale Monitore getrennt wählbar |
| Crew, Medic und Flotte | Implementiert | Zugriff über bestehende, freiwillig freigegebene Crew-Link-Daten |
| Hilfe und Tutorial | Implementiert | Displays-Tour, geführte Hilfe und Anleitung im Browser erweitert |
| Praxistest am T80 und im Pilotensitz | Vorgeschlagen | Ausstehend. Die automatisierten Prüfungen ersetzen keine Abnahme |
| Originalschiff je Variante und grafischer Bauteilschaden | Nicht unterstützt | Keine vollständige Modellbibliothek oder verifizierte Schadenskarte in diesem Stand |

Der Mietserver bleibt als Hauptserver vorgesehen, der lokale Host als Reserve. Die Bereitstellung ist weiterhin offen.

---

# Flight Assist 0.5.41 · 30.12.2026

Der Mietserver ist das Hauptziel. Der lokale PC dient als vorbereitete Reserve. Der automatische Start der Reserve wurde mit echten lokalen Netzwerkverbindungen geprüft. Der SSH-Dialog für Windows und der Betrieb beim Anbieter stehen zur praktischen Abnahme aus.

| Bereich | Status | Nachweis |
| --- | --- | --- |
| PC-Host, Einladungen und Teilnehmer | Implementiert | Lokale TLS-Sitzungen mit getrennten Teilnehmern |
| Dauervertrauen, Sperren, Widerruf und automatisches Wiederverbinden | Implementiert | Neustart mit gespeichertem Gerät und Ausfalltest |
| Optionaler Ubuntu-Dienst | Implementiert | Linux x64 gestartet, ARM64 gebaut, Dienstdatei geprüft |
| Flotte, Pilotendaten und Kanalabgleich | Implementiert | Zwei Piloten, gleiche Modelle, Kanal und Mehrdeutigkeit simuliert |
| Notruf und Medic | Implementiert | Alarme, Lebenszeichen und Entwarnung geprüft |
| Rollen, Bereitschaft und gemeinsame Checkliste | Implementiert | Zugriffsrechte, veraltete Antworten und Aufgabenzuordnung geprüft |
| Dashboard, Overlay, Ansagen und Warntöne | Implementiert | Browser und Sprachsynthese geprüft, WPF-Bedienung offen |
| Anleitung und Hilfe | Implementiert | 33 Tutorialschritte, 49 Schritte in der Displays-Tour und Suchhilfe |
| NAT-PMP und Internetbetrieb | Implementiert | Paketformat und lokale Verbindungen geprüft, realer Router und WAN ausstehend |
| Nicht teilnehmende Party-Mitglieder | Nicht unterstützt | Keine vollständige Party-Quelle verfügbar |

Keine Abnahme unter Windows oder im Live-Spiel. Der Stand wird als Testversion verteilt.

---

# Flight Assist 0.5.40 · 30.12.2026

| Bereich | Status | Nachweis |
| --- | --- | --- |
| Persönliche Hörprobe und letzte Ansage | Implementiert | Deutsche und englische Piper-Synthese, Namensvarianten und Privatsphäre lokal geprüft |
| Kanalbeitritt und Austritt | Implementiert | Zwei echte deutsche Logdateien ausgewertet |
| Sitzwechsel und Rückkehr | Implementiert | Übergangsframes, Doppelauslösung und Zeitgrenzen geprüft |
| Crew auf dem Zusatzdisplay | Implementiert | Eigene Werte, sechs Fenstergrößen und vier Ansichtsmodi getestet |
| Anleitung und Hilfe | Implementiert | 28 Tutorialschritte, 46 Schritte in der Displays-Tour und aktualisierte Suchhilfe |
| Party-Liste und Vitalwerte anderer Spieler | Nicht unterstützt | Kein vollständiger Datensatz im eingebundenen SDK oder in den vorliegenden Logs |
| Windows-Spieltest und Android-T80 | In Entwicklung | Praktische Abnahme steht aus |

---

# Flight Assist 0.5.39 · 30.12.2026

| Bereich | Status | Prüfung |
| --- | --- | --- |
| Heimnetzstart mit verspäteter IP | Implementiert | Startlogik, Abschalten und abweichende Adressen geprüft |
| Vertrauenswürdige Geräte | Implementiert | Bestehende Daten, Cookie, gespeicherte Geräte und Widerruf geprüft |
| Wiederverbindung | Implementiert | Automatisch, manuell und nach Serverneustart im Browser geprüft |
| Control Deck merken | Implementiert | Separate Freigabe und Sperren geprüft |
| Pips dauerhaft erlauben | Implementiert | Speicherung und Bedienung ohne wiederholte Eingabe geprüft |
| Letzte Displayansicht | Implementiert | Hoch- und Querformat, neue Browsersitzung und Abschalten geprüft |
| Begrüßung, Crew und Hilfe | Implementiert | Ansagetext, Sitzwechsel, Rollen, Suche und Sprungziele geprüft |
| Abnahme auf Windows und T80 | In Entwicklung | Echtes WLAN, Schlafmodus, Star Citizen und Installer noch offen |
| Vollständige Besatzungsliste | Nicht unterstützt | Der eingebundene Telemetriestand liefert die eigene Sitzrolle |

---

# Flight Assist 0.5.38 · 30.12.2026

- Implementiert · Direkter Import des geprüften PFX für den HTTPS-Server. Prüfungen beim Erststart und Neustart.
- Implementiert · DEPLOY.cmd wartet auf den erfolgreichen main-Build vor der Tag-Erstellung.
- In Entwicklung · Endabnahme unter Windows und auf dem Android-T80.

Die konkrete Exportoperation aus 0.5.37 ist entfernt. Der frühere TLS-Abbruch aus 0.5.36 bleibt bis zum echten Windows-Lauf offen. Die lokale Prüfung verwendet Linux und PowerShell 7. Der Windows-Schlüsselspeicher, cmd.exe, das interaktive Setup und eine echte Veröffentlichung konnten hier nicht ausgeführt werden.

---

# Flight Assist 0.5.37 · 30.12.2026

HTTPS-Korrektur und Ordnerwahl · Implementiert. Windows-Abnahme offen.

1.344 .NET-Prüfungen unter Linux bestanden, einschließlich erneutem Import, Freigabe einer weiteren Kopie, Signaturprüfung beider Schlüssel und echtem HTTPS-Aufruf mit eigener Vertrauenskette. Reguläres Windows-x64-Paket mit .NET 8 erstellt. Version, Ordneroptionen und Updateparameter statisch geprüft. Der Windows-Runner, die Installer-Oberfläche und die Veröffentlichung sind noch offen.

---

# Flight Assist 0.5.36 · 30.12.2026

| Bereich | Status | Stand |
|---|---|---|
| Optische Erkennung | Implementiert | Zwei Kontraststufen, gemeinsame Prüfung konkurrierender Treffer, Status bei der Erfassung |
| Landeansicht nach Flugdaten | Implementiert | Optional, standardmäßig aus. Auslöser unabhängig von ATC und Fensterfreigabe |
| Aufsetztendenz | Implementiert | Cockpit und freigegebene Displays bei gültigem Sinkflug |
| Android T80 | Implementiert | Öffentliches Zertifikat, Prüffunktion und Anleitung. Praktischer Gerätetest offen |
| Abnahme | In Entwicklung | Windows und Star Citizen im Live-Flug sowie T80 im eigenen WLAN prüfen |
| Zugewiesener Torpunkt, Eigentümer oder exakte Entfernung aus der Schrift | Nicht unterstützt | Aus dem optischen Hinweis allein nicht bestimmbar |
| Automatische SDK-Aktionsketten | Blockiert | Keine Änderung der Freigaben |

---

# Flight Assist 0.5.35 · 30.12.2026

| Bereich | Status | Nachweis oder Grenze |
|---|---|---|
| Wortsuche HANGAR | Implementiert | Bildtests mit beiden blauen XL-Markern, künstlichen Anzeigen und Verlust des Ziels |
| Ausschließliche Zuweisung an den Spieler | Nicht unterstützt | Die Bildauswertung liest keine Identität und überprüft keine Zuweisung |
| Zertifikat für das iPad | Implementiert | Lokaler HTTPS-Test mit eigener Vertrauenskette und IP-Prüfung |
| Safari auf dem iPad | In Entwicklung | Die konkrete Warnursache und die Anzeige nach Installation am Gerät prüfen |
| Kontrollen und Pip-Messung | Implementiert | Getrennt von der Zertifikatswahl und der Hangarzuweisung |

Anleitungen, Hilfe und Displays-Tour sind erweitert. Kein Deployment ausgeführt.

---

# Flight Assist 0.5.34 · 30.12.2026

| Bereich | Status | Nachweis oder Grenze |
|---|---|---|
| Optisches Ablesen der Energie | Implementiert | Lokaler Test mit dem Cockpitbild und synthetischen Balken |
| Kalibrierung nach Schiffsklasse | Implementiert | Rechenweg geprüft. Windows-Dialog noch am PC testen |
| Energie → Spiel | Implementiert | Zwei gekoppelte Testbrowser, geänderte Werte und Ausfälle |
| Bestätigung der tatsächlichen Spielwerte | In Entwicklung | Gegenprobe im Spiel für normale und doppelte Blöcke offen |
| SDK-Messung, Kühler, Radar und verdecktes MFD | Nicht unterstützt | Nur sichtbare blaue Stapel der ersten drei Systeme |
| Manuelle Tasten am Tablet | Implementiert | Von der Messung unabhängig. Keine Abnahme im laufenden Spiel |

Hilfe, Einstieg und Displays-Tour sind erweitert. 0.5.34 ist ein lokaler Teststand.

---

# Flight Assist 0.5.33 · 30.12.2026

| Bereich | Status | Nachweis oder Grenze |
|---|---|---|
| Pip-Pad für gekoppelte Browser | Implementiert | Sechs manuelle Schalter über HTTPS. Gerätefreigabe getrennt vom SDK |
| Windows-Ausgabe | Implementiert | Win64-Build und Prüfung der Eingabestruktur. Kein Live-Test unter Windows |
| Tatsächliche Pip-Änderung im Spiel | In Entwicklung | Übernahme des Tastenkürzels in Star Citizen ist noch zu bestätigen |
| Aktuelle Anzahl der Pips lesen | Nicht unterstützt | Keine gemessenen Werte im verwendeten SDK |
| Kühler und Radar | Blockiert | Nur lokale Planung, keine verifizierten Tastenkürzel |
| Freie Belegung, Übernahme ganzer Profile | Nicht unterstützt | Keine freien Tasten aus dem Netzwerk und keine automatischen Folgen |

Der vorherige Befund für die 191 SDK-Aktionen bleibt gültig. Das neue Pip-Pad verwendet einen getrennten Windows-Eingabeweg.

---

# Flight Assist 0.5.32 · 30.12.2026

| Bereich | Status | Prüfung |
|---|---|---|
| Zweizeiliger deutscher HUD-Marker | Implementiert | Originalaufnahme als Standbild und abgeleitete Testfolgen |
| Statuszeile bei aktivem Anflug ohne Ziel | Implementiert | Windows-Build, Liveprüfung offen |
| Bestehende englische Erkennung | Implementiert | Videovergleich und sechs synthetische Bildgrößen |
| Tatsächliche Pip-Verteilung | Blockiert | Keine passenden Einzelschritte unter 191 gemeldeten Aktionen |
| Zusätzliche Deck-Seiten | Vorgeschlagen | Separat von diesem Fehlerbericht |

---

# Flight Assist 0.5.31 · 29.12.2026

| Bereich | Status | Nachweis oder Grenze |
|---|---|---|
| SDK-Diagnose und Schalter | Implementiert | 17 mögliche Einzelaktionen, Verfügbarkeit wird pro Verbindung erfragt |
| Geräterecht und Bestätigung | Implementiert | Zwei Browser am lokalen HTTPS-Testserver mit simulierten Aktionen |
| Energieplanung | Implementiert | Lokale Notizen pro Modell, vier Designs, fünf Bereiche |
| Tatsächliche Pip-Steuerung | Blockiert | Anschluss für gemeldete Schritte implementiert, nur mit synthetischer Aktion geprüft |
| Pip-Messwerte | Nicht unterstützt | Im eingebundenen Schema fehlen Zahlenwerte |
| Joystick, Buttonbox, Windows und Live-SDK | Implementiert | Windows-Build erstellt, Geräte- und Spieltest offen |
| Hangarautomatik 0.5.30 | Implementiert | Live-Abnahme durch Benni ausstehend |

---

# Flight Assist 0.5.30 · 29.12.2026

| Bereich | Status | Nachweis oder Grenze |
|---|---|---|
| Cockpit-Overlay des Vorgängers | Implementiert | Nutzer konnte den Sichttest sehen |
| Persistente Automatik und Pausensteuerung | Implementiert | Profil, zwei aufeinanderfolgende Anflüge und Verbindungszustände automatisiert geprüft |
| Einzelfensteraufnahme mit Windows Graphics Capture | Implementiert | Windows-Build erfolgreich. Native Ausführung und Leistung offen |
| Lokaler Schriftvergleich ohne Vorschaufenster | Implementiert | Sechs synthetische Bildgrößen und 640 Abtastungen des Referenzvideos |
| Manuelle Auswahl, Testflug und Datei | Implementiert | Bisherigen Weg einschließlich Browserprüfungen erhalten |
| Hilfe und Tutorial | Implementiert | 21 Einstiegsschritte und 29 Schritte in der Displays-Tour |
| Sichere ATC-Torzuordnung und exakte optische Entfernung | Blockiert | Keine zuverlässige Zuordnung zwischen Schrift und Tor |

Für die neue automatische Verfolgung steht die praktische Abnahme noch aus.

---

# Flight Assist 0.5.29 · 29.12.2026

| Funktion | Stand | Grenze |
|---|---|---|
| Anflugkorridor, Zielklammern, Schriftvergleich und Bildversatz im Cockpit | Implementiert | Projektion automatisiert geprüft. Darstellung im Spiel offen |
| Overlay-Test über Hangar Assist, Verfolgung und Tray | Implementiert | Eigener Zeitablauf ohne Telemetrie oder Freigabe. Fokuswechsel und Abbruch in der Logik geprüft |
| NUR BILD ohne Telemetrie | Implementiert | Lokale Winkel ohne Ansagen, Protokollierung, Distanz, Geschwindigkeit oder Zusatzgeräte |
| Bestehender Anflug mit Telemetrie und manueller Peilung | Implementiert | Bisherige Datenwege beibehalten |
| Tutorial und Hilfe | Implementiert | 20 Einstiegsschritte und 29 Schritte in der Displays-Tour |
| Exakte Torzuordnung und automatische Entfernung | Blockiert | Keine verifizierte räumliche Zuordnung |

Die praktische Windows-Abnahme ist offen.

---

# Flight Assist 0.5.28 · 29.12.2026

| Funktion | Status | Nachweis oder Grenze |
|---|---|---|
| Optische Erkennung und automatische Verfolgung sichtbarer Hangarschrift | Implementiert | Lokaler Testflug, Videodurchlauf und künstlicher Fensterstream. Liveflug offen |
| WebView2-Fensterfreigabe und Cockpit-Overlay | Implementiert | Windows-Build. Systemdialog und Darstellung über dem echten Spiel noch nicht abgenommen |
| Bildwinkel, Abbruch, Neuaufnahme, Ansagen und Displays | Implementiert | Zustandsprüfungen, synthetische Telemetrie und gekoppelte Browser. Keine akustische Abnahme |
| Testflug und lokale Videodatei | Implementiert | Gemeinsame Erkennung, separater Vorschauweg |
| Manuelle Peilung, Übung, ATC-Start und Einzelbild | Implementiert | Bestehende Pfade bleiben erhalten |
| Anleitung und Hilfe | Implementiert | 19 Tutorialschritte und 29 Schritte in der Displays-Tour |
| Verbindliche Zuordnung zum von ATC vergebenen Tor | Blockiert | Keine verifizierte Zielkennung für die erkannte Schrift |
| Geometrie, Padmitte, Hindernisfreiheit und optische Entfernung | Nicht unterstützt | Aus dem Schriftzug nicht ableitbar |

Automatische SDK-Aktionsketten bleiben gesperrt. Keine Freigabe durch CIG dokumentiert. Kein Merkmal der neuen Version ist als praktisch abgenommen eingestuft.

---

# Flight Assist 0.5.27 · 29.12.2026

| Bereich | Status | Nachweis oder Grenze |
|---|---|---|
| Hangar Assist, Aktivierung und Ende | Implementiert | Deutschsprachige Logmeldung und Modellzustände automatisiert geprüft. Windows und Liveflug offen |
| Peilung, Rahmen, Trichter, Nacht, Draufsicht | Implementiert | Manuelle Referenz und Winkel aus bestätigtem Einzelbild. Streckenrechnung optional |
| Einzelbildsuche | Implementiert, experimentell | Farbige Textflächen in neun Videostandbildern geprüft. Fehlkandidaten möglich |
| Automatische Erkennung und laufende Verfolgung des zugewiesenen Tors | Blockiert | Verifizierte Ziel- und Kameradaten fehlen |
| Genaue Padmitte und Hindernisfreiheit | Nicht unterstützt | Es gibt keine nachgewiesene Padgeometrie |
| Vier Bremsprofile, Warnstufen, Ansagen und Warntöne | Implementiert | Mathematische Regeln geprüft. Hörprobe auf Windows offen |
| Zusatzanzeigen, Rückkehr und Einzelabschaltung | Implementiert | Zwei getrennte Browserprofile über lokalen HTTPS-Dienst |
| Flugbuch, Nachflugbericht, Übung, Hilfe und Tutorial | Implementiert | Regeltests und Demo. Bedienung in Windows offen |

Keine praktische Abnahme. Bestehende Automatik für SDK-Aktionsketten bleibt gesperrt.

---

# Flight Assist 0.5.26 · 29.12.2026

| Bereich | Status | Prüfung |
|---|---|---|
| Systemcheck | Implementiert | Regeltests für Datenalter, Menü und Simulation |
| Warntöne und Hörtraining | Implementiert | Stufen, Messlücken und PCM automatisch geprüft. Bedienung und Tonwiedergabe mit echter Hardware offen |
| Displays und Geräteübergabe | Implementiert | Zwei Browser am lokalen Dienst, Live-Vorschau, Rücknahme, Großansicht und erneute Kopplung |
| Flugbuch, Marker und Sitzungen | Implementiert | Automatische Messreihen und Sitzungswechsel. Nachflugbericht unter Windows noch praktisch prüfen |
| Sicherung von Schalterzuständen | Implementiert | Windows-Build. Verhalten bei verweigertem Schreibzugriff praktisch offen |

Die zehn Funktionen von 0.5.25 bleiben erhalten. Die Freigabe am Windows-PC ist offen.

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

Die bisherige Kachelansicht und alle vier Designs bleiben verfügbar. Das Tutorial umfasst 14 Schritte und die Displays-Tour 26 Schritte. Automatisierte Teilprüfungen stehen in TEST_RESULTS. Eine Abnahme am Windows-PC ist noch offen.

---

# Flight Assist 0.5.24 · 29.12.2026

Die bestehenden Funktionen aus 0.5.23 bleiben erhalten.

| Bereich | Status | Prüfung |
|---|---|---|
| Pause und Wiederverbindung | Implementiert | Lokaler HTTPS-Test im Browser, einschließlich ausbleibender Anfragen und Wiederaufnahme |
| Lokale Seitenwahl und Speichergrenzen | Implementiert | Profilwechsel und Schreibschutz in Chromium |
| Warnwiederholungen | Implementiert | Reihenfolge und Schildgrenzen im Regeltest, Lautsprecher und Audioausgabe unter Windows offen |
| Radar, Landung und Wiedergabe | Implementiert | Messreihen, zeitliche Grenzfälle und lokale Aufzeichnung |
| Hilfe und Übernahme | Implementiert | Suchtests, Windows-Profilwechsel praktisch offen |

Abnahme am Windows-PC steht aus. Die Aufstellung zu 0.5.23 beschreibt den bestehenden Funktionsumfang.

---

# Flight Assist 0.5.23 · 29.12.2026

| Nr. | Funktion | Status | Umsetzung und Grenze |
|---:|---|---|---|
| 1 | Gemeinsame Cockpitprofile | Implementiert | Pro Tätigkeit und Gerät eine Grundseite, zentral oder nach Flugphase. |
| 2 | Hoch- und Querformat | Implementiert | Getrennte Anordnung je Seite, Auswahl am PC und automatische Drehung im Browser. |
| 3 | Fehlende Werte | Implementiert | Antippen liefert situationsabhängige Prüfschritte. |
| 4 | Dynamische Instrumente | Implementiert | Zeitweilige Vergrößerung bei Beschuss, niedrigen Schilden, Sauerstoff, Boost und Anflug. |
| 5 | Display-Manager | Implementiert | Vereinfachte Live-Kacheln, Browsergröße, Verbindung und bestätigte Seitenkopie. |
| 6 | Blackbox | Implementiert | Zehn Minuten lokaler Verlauf mit Zeitachse, Ereignissprüngen und Wiedergabe. |
| 7 | Landungsbewertung | Implementiert | Sinkrate, geschätztes Horizontaltempo, Fahrwerk, Streuung, Vergleich und optionaler Kommentar. |
| 8 | Ansagendiagnose | Implementiert | 120 Ausgabeentscheidungen. Nur Ereignisse, die die Ausgabe erreichen. |
| 9 | Adaptiver Copilot | Implementiert | Filter je Situation, standardmäßig unverändert. |
| 10 | Nachflugbericht | Implementiert | Zusammenfassung mit optionalen Finanzsummen und abschaltbarer Speicherung. |
| 11 | Warntöne | Implementiert | Vier Ausgaben, 40 Werkstöne, Vorhören, Importe, Mehrfachauswahl, Favoriten, Profile, Pegel, Tonhöhe, Tempo, Wiederholung, Abstand und Sprachabsenkung. |
| 12 | Warnton-Designer und Gefahrenstufen | Implementiert | Acht Klangformen, Impulsfolgen, Frequenzverlauf, sechs Messwerte mit je fünf Stufen. |
| 13 | Displays als Zusatzoption | Implementiert | Zentrales Abschalten mit Erhalt der Konfiguration. |
| 14 | Tutorial und Hilfe | Implementiert | Suchbare Hilfetexte, neun Einführungsschritte, 22 Display-Schritte und Kurzhilfe. |

Die praktische Abnahme der Windows-Anwendung und der angeschlossenen Hardware steht aus. Die Tests sind im Prüfprotokoll getrennt ausgewiesen.

---

# Flight Assist 0.5.22 · 29.12.2026

| Bereich | Status | Prüfung |
|---|---|---|
| Privatmodus und persönliche Ansagen | Implementiert | Gemeinsame Filterregel getestet. Laufende Audioausgabe unter Windows offen. |
| Bordbegrüßung und Rückkehr | Implementiert | Grenzfälle und vier Aufzeichnungen geprüft. |
| Sauerstoff, ETA, Finanzfreigaben | Implementiert | Sensordaten, Übergänge und verspätete Aktualisierung geprüft. |
| Warnansicht, Diagnose und PC-Designer | Implementiert | Chromium mit echtem lokalen HTTPS-Dienst und simulierten PC-Nachrichten. |
| Browser erneut koppeln | Implementiert | Alter Zugang erlischt. Individuelle Freigabe zurückgesetzt. |
| Einstellungen und Audioübernahme | Implementiert | Dateikopie getestet. Fehlerdialoge, Schreibschutz, Monitorwechsel und WPF-Fenster noch praktisch prüfen. |
| Hilfe und Tour | Implementiert | Suchtests sowie mobile Kurzhilfe geprüft. |

Automatisch geprüfte Teile bleiben bis zur Nutzerabnahme im Status „Implementiert“.

---

# Flight Assist 0.5.21 · 29.12.2026

| Nr. | Funktion | Status | Umsetzung und Prüfgrenze |
|---:|---|---|---|
| 1 | Bildschirm wachhalten | Implementiert | Freiwillige Browseroption mit Status, Freigabe und erneutem Versuch. API simuliert, echte Geräte offen. |
| 2 | Verlaufskurven | Implementiert | Bis zu 30 Sekunden für sechs Werte, Bereinigung bei Datenverlust oder Modellwechsel. |
| 3 | Display-Designer am PC | Implementiert | Einzelgerät, Live-Vorschau, Verwerfen, Abbruch am Gerät, Speicherung mit Bestätigung. Browser und HTTPS getestet, Windows-WebView offen. |
| 4 | Dynamische Warnansicht | Implementiert | Neue Warnung bis drei Sekunden, antippbar, getrennte Warnleiste. |
| 5 | Landeassistent | Implementiert | Radarhöhe und Vertikalgeschwindigkeit, fehlende oder ungeeignete Daten unterdrückt. |
| 6 | Vorlagenbibliothek | Implementiert | Acht Vorlagen als eigene Kopien, neun bisherige Grundseiten bleiben. |
| 7 | Verbindungsdiagnose | Implementiert | Paketrate, Alter und im LAN Antwortzeit zum PC. Keine Aussage über die Bildrate des Spiels. |
| 8 | Automatische Helligkeit | Implementiert | Uhrzeitabhängige Dimmung der Anzeige zwischen 50 und 100 Prozent, Nachtmodus höchstens 65 Prozent. |

Hilfe und Tutorial sind implementiert. Sechs Einführungsschritte, 17 Schritte in der Displays-Tour, 70 durchsuchbare Texte und aktualisierte Kurzhilfe. Die praktische Nutzerabnahme ist offen.

---

# Flight Assist 0.5.20 · 29.12.2026

| Bereich | Status | Stand |
|---|---|---|
| Name und Programminfos | Implementiert | Flight Assist in Oberfläche, Tray, Widgets, Designs und Test-EXE. Interne Kompatibilität bleibt erhalten. |
| Symbole | Implementiert | Neues Programmsymbol für Fenster, EXE und Setup. Tray V2 im Infobereich, in Hinweisen und im Displaykopf. |
| Tutorial | Implementiert | Sechs Einführungsschritte und neun Schritte für Displays. Einstieg über Hilfe und Displays. |
| Hilfe | Implementiert | 53 durchsuchbare Texte einschließlich aller zehn Displaypunkte, 33 Instrumente, vier Designs, Kopplung, Fehlerhilfe, Boost, Stimmen, Begrüßung und Rückkehr. Kurzhilfe auf dem Gerät. |
| Geräteverbindung und Daten | Implementiert | Verbindungsüberwachung, Schutz beim Adapterwechsel, sofortige Rücknahme der Einladung, Standby im Spielmenü. |
| Editor und Profile | Implementiert | Importprüfung, Schutz beschädigter lokaler Profile, zwölf Kopien zusätzlich zu neun umbenennbaren Vorlagen. |
| Sprachoptionen | Implementiert | Fehlerhafter Rufname bleibt zur Korrektur stehen. |
| Bedienung auf realen Geräten | In Entwicklung | Praktische Abnahme unter Windows und im Flug offen. |

Keine Nutzerabnahme vorweggenommen. Die folgenden Abschnitte dokumentieren historische Stände.

---

# CLIN Flight Assist 0.5.19 · 29.12.2026

| Nr. | Funktion | Status | Umsetzung und Abnahmegrenze |
|---:|---|---|---|
| 1 | Menü Displays | Implementiert | Navigation und Tray-Menü, Windows-Abnahme offen |
| 2 | Dashboard-Editor | Implementiert | Raster, Ziehen, Größe, Anzeigeart, eigene Seiten, Sperre, Rückgängig, Import und Export |
| 3 | Zusätzliche Monitore | Implementiert | Fenster, rahmenlose Vollbildansicht, F11, Esc, Start pro Monitor. Reale Monitore offen |
| 4 | Handy und Tablet | Implementiert | Responsive Browseransicht in Hoch- und Querformat. Reale Geräte offen |
| 5 | Lokaler Dienst und QR | Implementiert | Optionales HTTPS mit einmaliger QR-Einladung, Loopback-Test bestanden |
| 6 | Geräteprofile | Implementiert | Monitorprofil auf PC, Browserprofil im lokalen Browserspeicher, einzeln widerrufbare Berechtigungen |
| 7 | Automatische Seiten | Implementiert | Acht Situationen und frei auswählbare Systemseite, stabiler Wechsel, manuelle Wahl pausiert |
| 8 | Schiffsspezifische Cockpits | Implementiert | Eigene Zielseiten je erkanntem Modell, Situation und Display |
| 9 | Nacht und Standby | Implementiert | Nacht manuell oder 20 bis 6 Uhr, Standby nach 15 Sekunden, Uhr, Logo, Schwarz oder aus |
| 10 | Wiederverbindung | Implementiert | Automatischer Neuaufbau nach Verbindungsfehler, fehlende Daten werden ausgeblendet |
| + | CLIN Classic, Glass, Tactical, Minimal | Implementiert | In Chromium geprüft. Eigene Designwahl je Gerät und Nur-Instrumente-Ansicht |

Status der Gesamtabnahme bleibt offen. Der Windows-Testbuild ist getrennt von der regulären Installation. Keine Freigabe über GitHub.

---

# CLIN Flight Assist 0.5.18 · 29.12.2026

| Funktion | Status | Nachweis oder Grenze |
|---|---|---|
| Schiffsmodell in der ersten Begrüßung | Implementiert | Deutsche und englische Ausgabe, Hersteller entfällt, Schalter im Voice Studio |
| Rufname und Modell mit lokalem Piper | Implementiert | Vorbereitete Lautschrift für Entrophie sowie die 232 Katalogbezeichnungen und M80 |
| Erkennung beim Modellwechsel | Implementiert | Replays mit Asgard und M80, weitere Modelle als künstliche Testfälle |
| Persönlicher Taufname eines Schiffs | Nicht unterstützt | Hier wird das Modell aus den Fahrzeugdaten verwendet |
| Automatische Erkennung an der Rampe | Blockiert | Weiterhin kein verifiziertes Ereignis |
| Windows- und Ingame-Abnahme | Vorgeschlagen | Testschritte in START_0.5.18.txt |

Die neue Einstellung IncludeModel ist bei vorhandenen und neuen Profilen standardmäßig aktiv. Die bisherigen Schalter für Live-Ansagen behalten ihre Werte. Keine Vorgabe des persönlichen Rufnamens.

---

# CLIN Flight Assist 0.5.17 · 29.12.2026

| Funktion | Status | Nachweis oder Grenze |
|---|---|---|
| Erste Begrüßung auf dem Pilotensitz | Implementiert | SDK-Zustandswechsel, je Klasse und Sitzung, vier Replays |
| Rückkehr | Implementiert | Eigener Schalter und 1, 3, 5 oder 10 Minuten Mindestabstand seit dem Aufstehen |
| Begrüßung direkt auf der Rampe | Blockiert | Kein verifizierter automatischer Auslöser in SDK oder zwei Game.logs |
| Manuelle Einstiegsmeldung | Implementiert | Freiwillige globale Taste mit Sperre für den folgenden Pilotensitz, Windows-Test offen |
| Hall, Rufname und Vorschau | Implementiert | 14 erzeugte Standardproben mit Hall, Windows-Hörtest und individueller Rufname offen |
| THE HUB | Zurückgestellt | Standalone bleibt erhalten |

Die eigene Datei greetings-v1.json speichert nur Optionen und optional den Rufnamen. Besuchsverlauf im Arbeitsspeicher. Keine Änderung an Spielsteuerung oder SDK-Aktionen.

---

# CLIN Flight Assist 0.5.16 · 29.12.2026

| Bereich | Status | Nachweis oder Grenze |
|---|---|---|
| Piper-Katalog | Implementiert | Sieben zusätzliche Modelle, jeweils elf generierte WAV-Proben |
| Aegis-Cockpit | Implementiert | Neun feste Ereignisse, Ordnerimport und Hörprobe, standardmäßig aus |
| Hangargenehmigung | Implementiert | Thorsten DE und John EN als lokale Piper-Aufnahmen, eigene Aufnahme über ops.ATC |
| Originale männliche Hangarstimme | Blockiert | Kein bestätigter isolierter Mitschnitt für die Meldung gefunden |
| Warnungen und Aussprache | Implementiert | Gemeinsame Aussprache im Flug und bei der Vorbereitung, aktuelle Zustände, „ein Meter“ |
| Windows- und Flugabnahme | In Entwicklung | Kompilierung und automatisierte Prüfungen bestanden, Praxistest offen |

Die Hub-Anbindung ist auf Wunsch zurückgestellt. Bisherige Freigaben gelten weiter.

---

# CLIN Flight Assist 0.5.15 · 21.12.2026

Boost und Hover Assist sind implementiert und automatisch geprüft. Noch offen sind die Hörprobe und die visuelle Abnahme unter Windows. Keine Veröffentlichung.

---

# CLIN Flight Assist 0.5.14 · 21.12.2026

Hover Assist ist in der Instrumentenliste, über einen direkten Einstellungsknopf und im Tray-Menü erreichbar. Die Vorschau unterscheidet LIVE und DEMO. HUD-Profile speichern Darstellung und Betriebswerte in HoverProfiles. Kalibrierung pro Schiff und Tastenkürzel bleiben profilübergreifend in hover-assist.json. Der bisherige Satz von 35 Standardinstrumenten bleibt im Dateiformat erhalten.

---

# CLIN Flight Assist 0.5.13 · 21.12.2026

Die feste gestrichelte Ziellinie und der dynamische Höhenbalken nutzen das bestehende Widgetfenster. Standard 1 m, ±0,25 m, maximal 0,3 m/s, VTOL bis 30 m. Die Bestätigung bezieht sich nur auf die korrigierte Radarhöhe. Keine Freigabe zum Absetzen. Eigene Referenz je Schiffsklasse, globale Anzeigeoptionen und Position in hover-assist.json.

---

# CLIN Flight Assist 0.5.12 · 21.12.2026

Implementiert sind eine eigene WPF-Karte am Tray, Vorschau, Intervall, Ton, Fortschritt, Ergebnis und Erinnerung. Einstellungen und zuletzt gemeldete Version liegen im Profil in tray-updates.json. Die bisherige Startprüfung bleibt für vorhandene Profile erhalten. Bei neuen Profilen ist sie aktiv. Intervallprüfung standardmäßig alle 60 Minuten, unabhängig von der Startprüfung. Das externe Auto Deploy 1.1 meldet fehlenden Patch als normalen Abschluss.

---

# CLIN Flight Assist 0.5.11 · 20.12.2026

Implementiert und offline geprüft. Startpfade getrennt, Helferüberwachung, lokales Update.log, erneute Prüfung früherer Downloads. Status der Windows-Installation und des Neustarts offen. Die manuelle Installation von 0.5.10 erhielt laut Benutzer alle Daten.

---

# CLIN Flight Assist 0.5.10 · Desktop T1 · 20.12.2026

Implementiert · Bordcomputer → Eigene Regeln, Vorlagen für Essen und Trinken, Feldsuche, Vergleiche, UND oder ODER pro Regel, Hysterese, Haltezeit, Wiederholung, Schiff und Flugphase, eigene Ansagen mit Platzhaltern, IPA, Stimme, Tempo, Lautstärke, Priorität und Windows-Hinweis. Getrennte Regelprofile, JSON-Import und Export. Neue Regeln sind aus. Verwaltung → Finanzen enthält Buchungsansagen. Prüfstand in TEST_RESULTS.md. Praktische Windows-Abnahme offen.

---

# CLIN Flight Assist 0.5.9 · Desktop T1 · 20.12.2026

Lokaler Entwicklungsstand auf Grundlage des vorliegenden Quellpakets 0.5.8 Desktop T1. Frühere Abschnitte dokumentieren die Historie. Kein Tag und keine Veröffentlichung von 0.5.9. Der Git-Arbeitsbaum von main einschließlich DEPLOY.cmd und GitHub Actions lag hier nicht vor.

## Implementiert

Unter Einstellungen → Zu den Updates → Version prüfen erscheinen die laufende und die veröffentlichte Version, der Zeitpunkt der Prüfung in dieser Sitzung und die gemeldete Installergröße. Die Anzeige unterscheidet lokal neuer, aktuell, Update bereit, fehlende Dateien und Fehler. Ältere Änderungsprotokolle entfallen bei lokal neuerer Version. Die Hinweise zeigen Versionsüberschrift, bereinigte Listen, Links als Text und hervorgehobene Linkbezeichnungen. Die optionale Startprüfung installiert nichts selbst.

„Jetzt aktualisieren“ ist die Zustimmung. Vorher Eingaben speichern und eine laufende SDK-Aufnahme beenden. Nur bei einem neueren stabilen Release im offiziellen Repository mit hochgeladenem Setup und passender .sha256-Datei wird der Knopf aktiv. Download mit Prozentanzeige und Abbruch, Größenprüfung und SHA-256-Abgleich. Das Setup bleibt unsigniert. Die Prüfsumme kommt aus demselben Release. Fremde Quellen dienen ausschließlich der Anzeige.

CLIN kopiert die bisherige Anwendung, startet den Helfer aus der Kopie und wartet auf dessen Bereitschaft. Nach Freigabe und Schließen von CLIN sichert der Helfer das Benutzerprofil einschließlich Unterordnern und startet Inno Setup ohne manuelle Dialogfolge. Der Helfer prüft den Rückgabecode und die installierte DLL-Version. Danach startet CLIN aus dem Installationsordner und bestätigt die Version. Die Downloadseite bleibt optional.

## Prüfungen

478 bestandene automatische Prüfungen mit zwei JSONL-Replays und Game(1).log. 474 davon ohne externe Daten. 34 neue Prüfungen zu Versionen, Uploadstatus, Quellen, Prüfsummen, Fortschritt, Abbruch, falschen Größen und Sicherungen. Tests mit lokalen Testdaten, kein Live-Download. C# mit Roslyn und .NET 8 unter Linux mit und ohne CLIN_DESKTOP_TRIAL kompiliert. Vorhandene generierte WPF- und Protobuf-Dateien sowie Ressourcen aus 0.5.7 wiederverwendet. CS1701-Verweiswarnungen. Kein neuer Windows-Publish und keine praktische Windows-Abnahme. Protokolle im Quellpaket unter Nachweise.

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

---

# CLIN Flight Assist 0.5.7 · Desktop T2.3 · 20.12.2026

Unveröffentlichter Teststand auf Desktop T2.2. Diese Angaben haben Vorrang vor früheren Statusmeldungen. Alle übrigen angenommenen Aufgaben bleiben gültig.

## Implementiert, praktische Abnahme offen

- HUD-Bibliothek mit benannten Layouts, Positionen, Bildschirmkoordinaten, Darstellungsoptionen, Gruppen und optionaler Zuordnung zur erkannten Schiffsklasse. Hotkeys und Timer bleiben unabhängig. Die Gruppenbewegung greift beim Loslassen für sichtbare entsperrte Fenster. Zusatzanzeigen haben eine integrierte Werte-Vorschau.
- Mehrere parallele Countdowns, Erinnerungen und manuelle Raffinerieaufträge mit UTC-Endzeiten und optionalem Tray-Hinweis. Maximal 500 gespeicherte Einträge insgesamt. Erinnerungen sind ab Fälligkeit 30 Sekunden sichtbar. Bei Programmende erfolgt keine Hintergrundbenachrichtigung. Änderungen des beobachteten Auftrags lassen sich für 12 Sekunden einblenden.
- Voice Studio mit Bass, Höhen, Wärme, Roboter und Funk, einklappbaren Bereichen und Entwurfsanzeige. Stimmprofil enthält Stimmauswahl, Sprache, Tempo, Lautstärke und VoiceStudio-Daten. Stimmaktivierung und Speichern des Klangs sind getrennte Schritte. Dateien, globale Alt-Einstellungen und lokale Aufnahmezuordnungen bleiben separat.
- Neue Katalogoptionen, Kosten- und Lizenzgrenzen sowie Machbarkeitsprüfung in STIMMEN.md. Hilfe aktualisiert. Der Katalog lädt nichts automatisch. Vorhandene Lessac-Modelle bleiben erhalten, neue Downloads sind bis zur Klärung deaktiviert.
## Prüfungen

409 automatische Prüfungen mit zwei JSONL-Replays und Game(1).log, davon 39 neu. Ohne externe Replays 405. Die Mengen überlappen. Zusätzlich zwei WAV-Konvertierungen mit der aktuellen ReadClip-Methode bei 44,1 kHz Mono und Stereo. Beide ergaben 44100 Bytes Mono-PCM. Nachweise in T23-*.txt. Tests umfassen Timergrenzen, ungültige Daten, Layoutspeicherung, Gruppenmetadaten, Stimmprofile, DSP und Anflugrisiken. Roslyn unter Linux mit und ohne CLIN_DESKTOP_TRIAL und vorhandenen generierten WPF- und Protobuf-Dateien. CS1701-Verweiswarnungen. Kein regulärer Windows-Publish oder Installerlauf.
## Offene Nachweise und Grenzen

- Kein Windows-Desktop, kein Spiel, keine ONNX-Stimmen und kein Audiogerät in dieser Umgebung. Fensterrahmen, Ziehen auf gemischten DPI-Stufen, Registrieren globaler Tasten, Aktivierung und Klang, Stopp der Testreihe, Sauerstoff im Hangar, Finanzansagen, Game.log-Wechsel und Schiffsautomatik praktisch prüfen. Kein neuer Schwellenwert für Sauerstoff. In T2.2 abgenommene Bedienpfade aus T2.1 weiter schützen.
- W02 bleibt blockiert. W34 zeigt den gestarteten Sprachtext ohne Bestätigung durch das Gerät. Die Tonhöhenregelung beeinflusst weiterhin die Dauer. Noch keine neuen Synthese-Engines, kein Modelltraining und keine lokale Mikrofonsteuerung. Vollständiger Lizenznachweis und akustische Abnahme je Modell offen.
- Testprofil DesktopT23, getrennte App. DEPLOY.cmd und .github/workflows fehlen in der Ausgangskopie. Im Hauptrepository beibehalten. Keine Änderung von Installer, Buildskripten oder Release. Kein Git-Abgleich mit main.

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

---

# CLIN Flight Assist 0.5.7 · Desktop T2.1 · 20.12.2026

Unveröffentlichter Teststand auf Grundlage von Desktop T2. Das Testprofil DesktopT21 ist getrennt. Keine Änderungen an der Produktivinstallation oder an GitHub. Kein Live-Abgleich von main. DEPLOY.cmd und .github/workflows fehlen in dieser Quellkopie. Die Angaben dieses Abschnitts haben Vorrang vor früheren Statusmeldungen.

| Aufgabe | Status | Umfang |
|---|---|---|
| T2-09 Erststart | Implementiert | Vier Schritte, Überspringen, Abschluss pro Profil und erneuter Start über Hilfe |
| T2-10 Hilfe | Implementiert | Eigener Menüpunkt, acht Themen, lokale Suche über mehrere Wörter |
| T2-11 AURORA Deutsch | In Entwicklung | Zuordnung eigener lokaler WAV- und MP3-Aufnahmen zu 45 festen Ansagen, Hörprobe, optionale Wiedergabe. Originaldateien und Nachweis der Nutzbarkeit fehlen. Kein frei sprechendes Modell. |
| T2-12 VoiceAttack | Implementiert | Acht optionale lokale CLIN-Befehle per Programmaufruf. Anleitung und Argumente in TESTSTART.txt. Windows-Praxis offen. |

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

Implementiert im lokalen Teststand auf Basis des Quellpakets 0.5.6. Beim beobachteten Quantum-Start folgt einmal die geschätzte Dauer auf die Startmeldung. Die Pause beträgt standardmäßig 300 ms ab Wiedergabeende. Kritische Warnungen haben Vorrang. Restzeit und Flugzeit am Ende sind standardmäßig stumm. Anzeigen bleiben unabhängig. Klangprofile, Ansageneditor und Wörterbuch sind integriert. Windows-Hörtest und Abnahme offen. Kein Release.

---

# 0.5.6 · 19.12.2026

Die einheitliche Schiffssilhouette ist implementiert. Die EXE enthält alle sieben Größen. Die Windows-Sichtprüfung und der Installer-Test sind offen.

---

# 0.5.5 · lokaler Teststand auf der gelieferten Version 0.5.4

Implementiert sind der gemeinsame Finanzreiter mit automatischer Erfassung, persistentem Buch, manuellen Korrekturen, Zeiträumen bis zur Jahresansicht, Filtern, Sortierung, JSON-Sicherung und CSV-Auswahl sowie die Übernahme alter numerischer Journaleinträge. Kontoänderungen werden unabhängig vom Inspector im SDK-Empfang verarbeitet. Der aktuelle Wert wird nach Stabilisierung angezeigt. Der Betrieb im Tray ist im Code vorgesehen.

Flight Procedures ist auf Benutzerwunsch deaktiviert. Reiter, Editor und Eingabeabfrage sind aus dem laufenden Programm entfernt. Die Daten und Kernklassen bleiben erhalten. Schiffsprofil, Bordcomputer, Ansagen und Journal übernehmen die übrigen Funktionen. Die alten Checklisten bleiben bestehen. Die nachfolgenden Einträge für 0.5.4 sind historisch. Der neue Stand ist noch nicht praktisch abgenommen.

---

# CLIN Flight Assist 0.5.4 · 19.12.2026

Lokaler Teststand auf der gelieferten 0.5.3-Sprachversion. Die Windows-Veröffentlichung als lokales Build-Artefakt gelang. Kein Commit in main, kein Push, Tag, Release oder Deploy. Aktueller Remote-Stand und lokal vorhandene Änderungen unbekannt. Die Quelle enthält weder DEPLOY.cmd noch .github/workflows. Der Patch berührt diese Dateien nicht.

| Bereich | Status | Umfang |
|---|---|---|
| Bestehende Überwachung, Stimmen, Boost, Profile, Checklisten, Inspector, Finanzen | Implementiert | Bestehende Datenpfade erhalten, Regeltests bestanden |
| Flugphasen und PROX | Implementiert | Kontextfilter, Priorität für gefährliches Sinken, keine pauschale Startpause |
| Türen, Verriegelung, Quantum | Implementiert | Sammelstatus, Übergänge, Schwellen, Dauer, ETA, Fortschritt ab erster Messung |
| Flight Procedures | Implementiert | 27 geführte Listen, separater Notabbruch, Editor, Bedingungen, Tests, Ansagen, lokale WAV-Dateien |
| Profile und Belegung | Implementiert | Neun Vorlagen, individuelle Zuordnung, Tastatur und WinMM-Joysticks, Lang- und Doppeldruck |
| Journal | Implementiert | Beobachtete Mission, Frist, Saldoänderungen, manuelle Einträge für Ruf und Blaupausen, Suche, Export und Import |
| Game.log | Implementiert | Lokaler Leser für bestätigte deutschsprachige Hangarmeldung |
| Tray | Implementiert | Schiffssilhouette als Ressource, Fenster- und Installer-Symbol unverändert |
| Update | Implementiert | Versionsvergleich, Hinweise, Download, Abbruch, SHA-256, JSON-Kopie, Setup nach Zustimmung, Versionsvergleich beim nächsten Start |
| Weitere Profiloptionen, internationale Texte, erweitertes Journal und Diagnose | Angenommen | Siehe ROADMAP.md |
| Automatische Aktionsketten und unbestätigte Datenquellen | Blockiert | Siehe SDK_CAPABILITIES.md |

Keine neue Funktion hat den Status „Getestet und abgenommen“. Die Testabdeckung ist in TEST_RESULTS.md beschrieben.

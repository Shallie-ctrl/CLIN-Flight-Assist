# Flight Assist 0.5.47 · 31.12.2026

Unter **Displays → Monitore** lässt sich der Startmodus für jeden lokalen Bildschirm auswählen. Für Vollbild nur „Beim Start öffnen“ setzen. Für ein normales Fenster zusätzlich „Im Fenster starten“ aktivieren. Bei einer alten Zuordnung zum Hauptmonitor oder einer geänderten Gerätekennung zuerst die Zeile prüfen. „Ziel bestätigen“ erlaubt den Start dort ab dem nächsten Programmstart. Anleitung in START_0.5.47.txt.

# Flight Assist 0.5.46 · 31.12.2026

Die bisherige automatische Suche hat Vorrang. Bleibt ein Treffer aus, prüft die PC-App kompakte deutsche HUD-Marker im aktiven Spielfenster. Dabei helfen lokaler Kontrast, die Form von HANGAR VON und entweder eine zweite Zeile oder ein zentriertes Rautensymbol. Die automatische Suche liest keine Spielernamen. Die Zuordnung zum eigenen Tor bleibt eine Sichtprüfung.

## Hangar Assist im Cockpit und auf dem Tablet

1. Unter Hangar Assist die Optionen „Hangar Assist aktiv“, „Hangar automatisch verfolgen“ und „Cockpit-Overlay“ einschalten. Änderungen speichern. Bei Bedarf „Auf Displays umschalten“ aktivieren. Vorhandene Einstellungen können bleiben.

2. Im Pilotensitz abheben, den Blick gerade halten und das Spielfenster im Vordergrund lassen. Die manuelle Vorschau schließen. Die Automatik verwendet die Größe des Spielfensters auf dem PC. Die Auflösung des Tablets spielt dabei keine Rolle.

3. Bei „Kein Ziel“ die Hangarschrift vollständig ins Bild bringen. Bei „Schrift unsicher“ die Sicht auf den Marker verbessern. Bei mehreren Zielen den eigenen Marker einzeln anvisieren. Drei bestätigte Bilder ergeben die erste Peilung. Auf der Landeseite bleiben Tempo und Bremsweg auch ohne optischen Treffer sichtbar, sofern die Flugdaten vorliegen.

4. Bei „Ziel verdeckt“ verschwindet die Richtung sofort. Die Automatik prüft kurz die bisherige Position. Bei längeren Lücken beginnt sie erneut. Der Korridor zeigt die geschätzte Sichtlinie. Zuweisung, Toröffnung und Hindernisse selbst prüfen.

5. Der gelbe Windows-Rahmen zeigt die Aufnahme an. Für die manuelle Alternative unter „04 Tastatur und Joystick“ eine freie Taste für „Markieren“ vergeben und speichern. „Ohne Aufnahme peilen“ anklicken. Das pausiert die automatische Aufnahme, schließt die Vorschau und beendet auch das MFD-Lesen. Im Flug mit gültigem Kompasskurs Tor mittig anvisieren und die belegte Taste drücken. Bei Versatz neu peilen. Über „Automatik fortsetzen“ zurückkehren. MFD-Lesen bei Bedarf separat aktivieren.

6. Nur die optionale Windows-Paketfassung bietet „Rahmen ausblenden anfragen“. Dafür ist eine Windows-Zustimmung erforderlich. Andere Aufnahmen können den Rand weiter erzwingen. Die normale ZIP und das reguläre Setup behalten bei aktiver Aufnahme den Windows-Rahmen.

---

# Flight Assist 0.5.45 · 31.12.2026

Energieverwaltung und Flight Deck

1. Im Flight Deck rechts unten Energie wählen. Oben links bringt dich Flight Deck direkt zurück. Spalten und Zeilen wechseln die Anordnung.
2. Systeme auswählen öffnen. Haken für die gewünschten Systeme setzen und Übernehmen antippen. Die Auswahl gilt auf diesem Gerät je erkanntem Schiffsmodell. Bei unbekanntem Modell gilt das Standardprofil. Die Vorgabe für Mining und Salvage nutzt Modellnamen und lässt sich korrigieren.
3. Am PC unter Displays → Control Deck „Pips vom MFD lesen“ für diese Sitzung aktivieren. Im Pilotensitz die Energieverwaltung zeigen und bei Bedarf kalibrieren. Für Waffen, Schilde und Triebwerke ist die Zahl eine optische Schätzung. „Erkannt“ addiert nur diese verfügbaren Werte einschließlich ausgeblendeter Systeme. Ein Strich steht für einen unbekannten Wert. Der Status An oder Aus beschreibt die Stromversorgung.
4. Über Systeme auswählen → Lokale Sollwerte anzeigen kannst du je System einen Wunschwert und optional das Gesamtbudget eintragen. Die weißen Dreiecke markieren deine Ziele. Oben stehen dann Soll gesamt und Soll frei. Im Live-Betrieb nimmt Rückgängig die letzte Änderung am lokalen Profil in der offenen Ansicht zurück. Über Kachelansicht öffnen erreichst du die bisherigen Kacheln. Es werden keine Einstellungen an das Spiel übertragen.
5. Für echte Eingaben das Tablet am PC unter Displays mit „Pips im Spiel“ freigeben. Chat und Spielmenü schließen und Star Citizen im Vordergrund lassen. Plus und Minus bei Waffen, Schilden und Triebwerken zuerst im Stand überprüfen. Für weitere Gruppen braucht es einen vom Spiel gemeldeten, am PC einzeln zugeordneten SDK-Schritt und die Freigabe Steuerung. Eine ausgegraute Taste hat keinen verfügbaren Eingabeweg.
6. Für Flight-Deck-Schalter im Spiel Game Telemetry Actions aktivieren. Auf dem PC Steuerung für die jeweilige Anzeige erlauben. Speed-Limit begrenzt das Tempo auf deinen eingestellten Wert. Zum Ausschalten bestätigen, zum Einschalten einmal tippen und am Schiff überprüfen.
7. Unter Ports oder Türschloss Verriegeln oder Entriegeln wählen. Bei Bestätigen nach kurzer Pause dieselbe Taste erneut antippen. Beim Umschalten muss der vorherige Zustand bekannt sein. Den Portstatus am Schiff kontrollieren. Zum Öffnen und Schließen der Türen gibt es die separate Kachel Türen.
8. Scanner öffnen und Scanmodus einschalten. Die Rückmeldung abwarten, Ziel anvisieren und Scan auslösen antippen. Flugmodus führt wieder zurück. MapInactive bedeutet, dass der Spielmodus den Befehl gerade nicht annimmt. Im Zweifel die letzte SDK-Antwort unter Displays am PC prüfen.

PC-Test und Betrieb

Die Windows-Testfassung vollständig in einen eigenen Ordner entpacken und FlightAssist.exe starten. Zuvor die laufende Anwendung im Tray beenden. Im getrennten Testprofil Desktop0545T1 die Verbindung und das Gerät neu einrichten. Die reguläre Installation verwendet ihr vorhandenes Profil. Auf dem Tablet nach dem Update die Seite neu laden. Der CrewServer 0.5.44 bleibt kompatibel. Ein Serverupdate ist für diese Änderungen nicht erforderlich.

Die mitgelieferte FlightAssist-0.5.45-Energie.html im Testpaket simuliert eine Galaxy mit 28 Pips. Diese Beispieldaten gelten nur für die Vorschau. Die Windows-Anwendung stellt den Live-Betrieb über die gekoppelte Anzeige bereit.

Hangar Assist → 03 Anzeige und Bremsprofil → Linienstärke % einstellen und Änderungen speichern. Die Vorgabe ist 35 %. Bei 100 % erhältst du wieder die frühere Linienbreite. Mit „Overlay testen · 15 s“ im Spiel prüfen. Für die separate Zielverfolgung das Vorschaufenster neu öffnen. In der Hangar-Demo schaltet „Linien“ zwischen 35, 100 und 20 % um.

---

# Flight Assist 0.5.44 · 30.12.2026

## Ship Commander · Erste Schritte für die Testpakete

1. FlightAssist-0.5.44-Ship-Commander.html in einem Browser öffnen. Auf der Galaxy den Pilotenplatz als Start setzen, „Hangar“ suchen und den Raum auswählen. Die Übung mit vier Personen benötigt weder Spiel noch Server.
2. Für den PC-Test die gesamte Windows-ZIP separat entpacken und FlightAssist.exe starten. Das Profil TEST / 0.5.44 DESKTOP T1 ist getrennt. Bestehende Gerätefreigaben, Kennwörter, Crew-Schlüssel und LAN-Vertrauen werden nicht importiert. Für einen Test das Gerät im Testprofil neu verbinden. Die reguläre Installation behält ihr Profil.
3. Am Tablet Flight Deck → Crew Planner → Ship Commander oder Mehr → Ship Commander öffnen. Die Option „Beim Einstieg“ ist pro Gerät anfangs ausgeschaltet. Wähle für den Kanalhinweis die aktive deutsche Game.log aus. Das SDK hilft bei erkennbarer Fahrzeugklasse. Bei Unsicherheit das Modell von Hand wählen.
4. Zum gemeinsamen Plan braucht ihr Crew Link 0.5.44 auf Host und PCs. Auf dem PC „Crew auf eigenen Zusatzanzeigen“ wählen. Für Eingaben unter Displays am gewünschten Gerät „Ship Commander · für diese Verbindung“ erlauben. Die Leitung bestätigt „Schiff teilen“. Ziel auswählen und eine Person unter Crew zuweisen. Die Stationsplanung außerhalb des Ship Commander bleibt lokal.
5. Als Mitglied „Mein Ziel“ wählen und den Status melden. Beim Captain stehen unter Lage Evakuierung, Gefechtsstationen und Entwarnung bereit. Unter Profile Besatzung sichern oder laden. Anzeigen beruhen auf Zuweisungen und manuellen Meldungen. Im Spiel selbst prüfen, ob der Weg frei ist.

Details und Quellen stehen in COMMANDER.md. DECKPLAENE.csv nennt alle 88 erfassten Varianten. Innenräume anderer Modelle, exakte Positionen, automatisch erkannte Raumschäden und separate Architektur der Galaxy-Module liegen nicht vor. Die ausführliche Hilfe ist am PC über „Ship Commander“ und auf der Karte über das Fragezeichen erreichbar.

---

# Flight Assist 0.5.43 · 30.12.2026

## Flight Deck auf Tablet, Handy und Monitor

1. Für einen ersten Blick FlightAssist-0.5.43-Flight-Deck.html öffnen. Diese Demo simuliert Flugdaten und Crew. Der Finder kennt den ganzen Katalog. Zehn 3D-Modelle sind direkt eingebettet. Suche nach Hermes und öffne das Modell in Kamera.
2. Für den vollständigen Bestand die Windows-ZIP in einen eigenen Ordner entpacken. Eine laufende Version im Tray beenden und FlightAssist.exe öffnen. TEST / 0.5.43 DESKTOP T1 hat ein getrenntes Profil. Unter Displays die Zusatzanzeigen aktivieren und einen Monitor öffnen oder das T80 für dieses Profil koppeln. Bei einer Zertifikatswarnung anhalten und zuerst die Geräteidentität wie weiter unten beschrieben prüfen.
3. Auf der gekoppelten Anzeige neben Cockpit auf Flight Deck tippen. Flight zeigt Instrumente und Schalter. Die Menüleiste lässt sich auf dem Handy seitlich verschieben. Mehr führt zur bisherigen Seitenauswahl. Der PC kann im Tray bleiben.
4. Missionen zeigt den verfolgten Auftrag, sobald am PC unter Displays für dieses Gerät Missionsdetails erlaubt ist. Auftraggeber und Ziele können Spielernamen enthalten. Eigene Aufgaben gelten nur für diesen Tab.
5. Karte zeigt Stanton, Pyro und Nyx. Wähle einen Ort und tippe auf Als Start setzen. Wähle einen zweiten Ort im selben System für die direkte Entfernung. Karte ziehen oder mit Plus und Minus zoomen. Für den erkannten Aufenthaltsort und das Quantum-Ziel ist die gesonderte Freigabe Standort und CrimeStat erforderlich.
6. Finder durchsucht Fahrzeuge, Orte, Baupläne und die darin enthaltenen Materialien. Einen Treffer antippen und die Detailansicht öffnen.
7. Industrie berechnet Materialmengen und Fertigungszeiten. Die Frachtkalkulation verwendet deine Eingaben. Sie kennt weder aktuelle Marktpreise noch den freien Platz im tatsächlichen Frachtraum.
8. Kamera zeigt die Modellbibliothek. Drehen und Zoomen verändert die 3D-Ansicht im Display. Mit Aktuelles Schiff kommst du zum erkannten Modell zurück. Unter 3D oder Schema im Flugbild kannst du weiterhin ein eigenes OBJ öffnen. Automatische Auswahl stellt das Katalogmodell wieder her.
9. Crew Planner zeigt bei aktiver Crew-Verbindung und Freigabe Crew auf eigenen Zusatzanzeigen die Bereitschaft und die gemeinsame Checkliste. Die Stationsauswahl ist eine lokale Planung dieser Ansicht. Verbindliche Rollen vergibt die Leitung am PC. Crew, Medic und Flotte erreichst du hier und über Mehr.
10. Für manuelle Spielbefehle Game Telemetry Actions im Spiel und Steuerung am PC für das richtige Gerät erlauben. Verfügbar sind nur gemeldete Einzelaktionen. Kritische Befehle nach kurzer Pause bestätigen. Die Schalter unter Kamera betreffen das Spiel unabhängig vom betrachteten Katalogmodell. Das Spiel liefert keinen Videostream über diese Anbindung. Die Pip-Freigabe bleibt eigenständig.

Der Bestand umfasst alle 254 Einträge aus dem verfügbaren FleetYards-Paket, darunter 216 Schiffe und 38 als Bodenfahrzeug markierte Einträge. Kraken und Kraken Privateer teilen sich eine Geometrie. Die 253 Außenformen sind für die Anzeige vereinfacht und enthalten Licht- und Glasdaten. Originaltexturen, Innenräume und eine vollständige Abdeckung aller im Spiel existierenden Varianten sind nicht enthalten. Bei einer unbekannten Zuordnung bleibt das bisherige Schema sichtbar. Das Modellverzeichnis liegt als MODELLKATALOG.csv bei.

## Entwicklung

Basis ist das geprüfte Archiv 0.5.42. Das vollständige Quellarchiv enthält alle Modellpakete. Alternativ im unveränderten Projekt den Binärpatch außerhalb des Projektordners aufbewahren und zuerst mit `git apply --check` prüfen. Danach mit `git apply` anwenden. Alle acht Dateien unter src/Displays/Fleet mit der Endung .pack gehören zum Projekt. Die Bibliothek wird eingebettet. Für den normalen Build und zum Spielen ist weder ein Modellkonverter noch ein zusätzlicher Dienst nötig. Die Werkzeuge unter tools/Fleet dienen nur der Datenpflege und Qualitätssicherung.

Das Crew-Link-Serverpaket bleibt bei 0.5.41. Die folgenden Abschnitte dokumentieren ältere Stände.

---

# Flight Assist 0.5.42 · 30.12.2026

## Flight Deck öffnen

1. Für einen ersten Blick FlightAssist-0.5.42-Flight-Deck.html im Browser öffnen. Die Beispieldaten und Schalter laufen lokal. Die Simulation kann das Spiel nicht steuern.
2. Für den PC die Win64-ZIP vollständig in einen eigenen Ordner entpacken. Eine laufende Version über das Tray beenden. FlightAssist.exe starten. Das Profil TEST / 0.5.42 DESKTOP T1 übernimmt keine Gerätezugänge. Für das T80 in diesem Testprofil einmal neu koppeln.
3. Am PC unter Displays die Zusatzanzeigen aktivieren und einen Monitor öffnen oder unter Tablet und Handy das eigene Gerät koppeln. Im Browser bei einer Zertifikatswarnung anhalten und den Abschnitt zur Einrichtung weiter unten beachten.
4. Unten neben Cockpit auf Flight Deck tippen. Alternativ im Display-Manager am PC Ziel und Flight Deck wählen und die Seite zuweisen. Im Querformat stehen alle drei Bereiche nebeneinander. Hochkant nach unten zu den Schaltern scrollen. Mehr öffnet weitere Seiten und die Automatik.
5. Die Bedienfelder zeigen die gemeldeten Zustände. Für manuelle Spielbefehle in Star Citizen Game Telemetry Actions aktivieren und auf dem PC beim richtigen Gerät Steuerung erlauben. Im Pilotensitz testen. Kritische Befehle erfordern eine zweite bewusste Bestätigung. Energie öffnet das Pip-Pad mit seiner eigenen Freigabe.
6. Standort und CrimeStat sowie die Finanzanzeige sind getrennte Freigaben. Crew, Medic und Flotte nutzen bei vorhandener Verbindung die Option „Crew auf eigenen Zusatzanzeigen“ unter Crew Link. Für das Flight Deck allein ist kein Crew-Server nötig.
7. Am Schiff ziehen, „3D drehen“ antippen oder mit dem Fadenkreuz zurücksetzen. Unter Schema ein eigenes OBJ öffnen. Der Ring behält seine Ausrichtung zum Schiff bei. Tippe auf die Ereigniszeile, um die letzten Änderungen zu lesen.

Die vier mitgelieferten Schiffsformen sind schematisch. Ein eigenes OBJ ohne Texturen bleibt bis zum Neuladen im Speicher dieser Anzeige. Fehlende Messwerte erscheinen als Strich. Gestrichelte Tasten benötigen eine verfügbare Aktion und die passende Freigabe. Die Abnahme mit Windows, Star Citizen und dem echten T80 steht aus.

## Quellstand

Ausgangspunkt ist 0.5.41. Entweder das vollständige Quellarchiv nutzen oder im unveränderten Projekt den Patch zunächst mit `git apply --check` prüfen und dann mit `git apply` anwenden. Der Git-Ordner gehört nicht zum Paket. Die Testkopie hat einen eigenen Datenordner. Die reguläre Installation behält ihren Profilpfad. Die Hilfe, die Displays-Tour und START_0.5.42.txt beschreiben den Betrieb.

Der Crew-Server bleibt bei 0.5.41. Diese Erweiterung erfordert keine Änderung am Mietserver. Die folgenden Abschnitte dokumentieren frühere Versionsstände.

---

# Flight Assist 0.5.41 · 30.12.2026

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

---

# Flight Assist 0.5.40 · 30.12.2026

## Begrüßung und Rückkehr einrichten

1. Oben „Ansagen aktiv“ einschalten. **Copilot → Begrüßung** öffnen, „Erste Begrüßung“ aktivieren, nur den Rufnamen eintragen und speichern. Für „Willkommen an Bord der Asgard, Commander Entrophie.“ die deutsche Sprache einstellen, Schiffsmodell aktivieren und Entrophie eintragen. Im Privatmodus entfallen beide Namen.
2. „Begrüßung vorhören“ nutzt ohne erkannten Sitz die Asgard. Die Hörprobe ändert den Besuchsverlauf nicht. Bei einer Abweichung die eigene Lautschrift und die Textvorlage im Voice Studio prüfen. Auch die Begrüßung in den acht Hörproben nutzt deinen Rufnamen. Im Voice Studio unter „Aussprache und individuelle Ansagen“ findest du welcome.first und welcome.return. Ohne eSpeak NG buchstabiert Piper unbekannte lateinische Rufnamen.
3. Für eine frühe Ansage „Schon beim Beitritt zum Schiffskanal begrüßen“ aktivieren. Direkt daneben „Game.log wählen“ anklicken und die laufende Datei der aktiven Star-Citizen-Installation wählen. Der Bordcomputer muss aktiviert bleiben. Der Leser beginnt am Dateiende. Ein bereits vor dem Start erfolgter Beitritt löst keine nachträgliche Ansage aus.
4. Eine neue deutsche HUD-Meldung zum Beitritt in einen erkannten Schiffskanal kann die Begrüßung bereits vor dem Pilotensitz auslösen. Ohne passenden Kanal genügt weiterhin der Wechsel von zu Fuß oder EVA zum bestätigten Pilotensitz. Die Automatik wiederholt den Gruß beim anschließenden Hinsetzen nicht.
5. „Kurze Rückkehransage“ optional aktivieren und z. B. fünf Minuten wählen. Für den Kanal gilt die Zeit zwischen Verlassen und erneutem Beitritt. Bei der Sitzautomatik zählt die Zeit außerhalb des Sitzes. Bei kürzerer Pause bleibt es still. Ein späterer Besuch desselben Modells erhält höchstens „Willkommen zurück.“
6. Bleibt es still, Status unter der Begrüßung prüfen. Zusätzlich unter Warntöne die Ausgabe für Begrüßung und Rückkehr, den adaptiven Copiloten und das aktive Profil kontrollieren. Wichtige Warnungen haben Vorrang.

## Crew am Tablet

Unten zu **Crew** wischen. Die Anzeige zeigt deine eigenen Werte. Die Sitzrolle, der Puls und die Körpertemperatur stehen bei verfügbarem Signal oben. Gesundheit, Sauerstoff, Wasser und Nahrung erscheinen im Standardlayout. Selbst erstellte Layouts bleiben erhalten. Striche bedeuten fehlende oder unplausible Werte. Wenn noch der alte Tab geöffnet ist, lade ihn einmal neu. Das mitgelieferte SDK liefert keine Liste der Party-Mitglieder und keine Vitalwerte anderer Spieler.

## Update

Für die reguläre Installation den Quellstand in das bestehende Projekt übernehmen und das bisherige Deployment verwenden. Der Patch ist eine Alternative für ein unverändertes 0.5.39. Die portable Ausgabe hat ein eigenes Testprofil. Eine bereits gekoppelte Anzeige im regulären Profil behält ihre Rechte. Ein Testprofil erfordert eine separate Kopplung.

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

## Installation und Deployment

Das Testpaket mit FlightAssist.exe hat ein separates Profil und braucht eine einmalige eigene Kopplung. Für ein Update mit den vorhandenen Kopplungen das reguläre Setup verwenden. Die Ordnerwahl im manuellen Setup bleibt erhalten.

Im bestehenden Projekt auf main entweder das Quellarchiv über die Dateien legen oder den Patch ausgehend von 0.5.38 anwenden. Änderungen prüfen, committen und bei gewünschter Veröffentlichung DEPLOY.cmd starten. Der Windows-Build auf main muss vor dem Tag erfolgreich sein. Erst ein erfolgreicher Release mit Installer wird vom Updater erkannt. Keine vorhandenen Tags ersetzen.

---

# Flight Assist 0.5.38 · 30.12.2026

Im Windows-Lauf für v0.5.37 brach die Prüfung beim erneuten Export des RSA-Schlüssels in DisplayIdentity.cs ab. Der direkte PKCS#8-Export in ServerIdentity wurde entfernt. Die Prüfung des vorhandenen PFX-Pakets ermittelt die öffentliche Stamm- und Serveridentität. Nach dem Schließen des Prüfvorgangs lädt der Displayserver das ursprüngliche Paket unter Windows mit UserKeySet. Der Server darf nur mit dem zuvor geprüften Zertifikat und vorhandenem privatem Schlüssel starten. Keine Änderung des Speicherformats oder der Tablet-Dateien. Die Überprüfung von IP, Vertrauenskette und Kopplung bleibt aktiv.

## Veröffentlichen

1. Im bestehenden Projektordner auf main die Änderungen prüfen und committen. Eine vorhandene v0.5.36 oder v0.5.37 stehen lassen. Die LF/CRLF-Hinweise betreffen die Zeilenenden.
2. DEPLOY.cmd starten und die Veröffentlichung bestätigen. Das Skript pusht zunächst main. Das Fenster offen lassen. Die vorhandene GitHub CLI muss am Repository angemeldet sein und die Actions-Läufe lesen können.
3. Das Skript wartet auf den Windows-Workflow build.yml für den gepushten Commit. Nur bei erfolgreichem Abschluss und weiterhin übereinstimmendem main wird der geprüfte Commit mit v0.5.38 markiert. Der anschließende Lauf für den Tag erstellt das Release. Erst nach dessen Erfolg ist das Update verfügbar.
4. Bei einem fehlgeschlagenen main-Lauf entsteht kein neuer Tag. Unter Actions den roten Schritt prüfen, korrigieren, committen und DEPLOY.cmd erneut starten. Bei abgebrochener Abfrage nach Prüfung der gh-Anmeldung oder bei Zeitüberschreitung kann das Skript für denselben erfolgreichen main-Commit erneut gestartet werden, solange kein Tag existiert. Nach 18 Abfragen ohne passenden Lauf oder spätestens etwa 20 Minuten endet der Wartevorgang.
5. Die Auswahl des Zielordners bleibt im manuell gestarteten Installer verfügbar. Automatische Updates verwenden den registrierten Installationsort.

---

# Flight Assist 0.5.37 · 30.12.2026

Beim manuellen Setup den Zielordner über Durchsuchen auswählen, zum Beispiel D:\Spiele\Flight Assist. Bei erneuter Installation wird der bisherige Ordner vorgeschlagen. Automatische Updates verwenden den registrierten Installationsort. Das Benutzerprofil bleibt unter %LOCALAPPDATA%\CLIN\FlightAssist. Ein anderer Zielordner verschiebt keine alten Programmdateien.

Der GitHub-Lauf #34 für v0.5.36 endete in DisplayIdentityTests beim ersten lokalen HTTPS-Abruf mit einem unerwarteten Verbindungsende. Der Auslöser auf dem Server ist aus dem Clientprotokoll allein nicht feststellbar. Die neue Fassung trennt das temporäre Prüfen des Zertifikatspakets vom Serverschlüssel. Kestrel erhält eine eigene Kopie des Serverzertifikats mit Schlüssel. Windows lädt diese im Benutzerkontext. Die Zertifikatskette, Adressprüfung und Kopplung bleiben aktiv.

---

# Flight Assist 0.5.36 · 30.12.2026

Windows x64 · Eigenständiger Teststand. Laufende Version im Tray beenden, ZIP vollständig in einen neuen Ordner entpacken und FlightAssist.exe öffnen. Im separaten Profil Desktop0536T1 Telemetrie erneut verbinden und Geräte neu koppeln. Der Live-Anflug und das T80 bleiben offen.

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

## Vergleich mit StarCut System

Das bereitgestellte Video benennt im Abspann ab etwa 00:57 die Landehilfe als Vorschau auf Version 1.0. Das bereitgestellte Windows-Archiv ist 0.9.8-alpha. Die statische Prüfung der gebündelten Weboberfläche und der Programmstruktur zeigt, dass die Landeansicht auf Fahrwerk, Radarhöhe, Geschwindigkeit und Vertikaltempo reagiert. In follow.js liegt die Schwelle für den langsamen Sinkflug bei 600 m, 120 m/s und −2 m/s. Die Landebewertung und Instrumente nutzen weitere Telemetrie. Der Textleser verarbeitet unter anderem Bergbauanzeigen. Eine automatische Erkennung der Hangarschrift wie im Video ließ sich in dieser Version nicht belegen.

Flight Assist setzt das Umschalten eigenständig und optional um. Eine kurze Bestätigung des Sinkflugs vermeidet einzelne Ausreißer. Die Vorschau folgt der vorhandenen Flugbuchbewertung. Die optische Führung nutzt die eigene Fensteraufnahme und den erweiterten Schriftvergleich. Die Referenz wurde nicht ausgeführt. Fremdcode, Videodaten, Cockpitbilder und StarCut-Programmdateien sind in den Paketen nicht enthalten.

---

# Flight Assist 0.5.35 · 30.12.2026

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

Status · Lokaler Teststand. Die letzten Schritte der iPad-Einrichtung und der Live-Anflug sind auf echter Hardware zu prüfen. Das vollständige Vorgehen steht in START_0.5.35.txt. Frühere Abschnitte dokumentieren den jeweiligen Versionsstand.

---

# Flight Assist 0.5.34 · 30.12.2026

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

Status · Implementiert und lokal geprüft. Der Liveabgleich unter Windows mit laufendem Spiel und echtem Tablet steht aus. Details in START_0.5.34.txt und TEST_RESULTS.md. Die nachfolgenden Versionsabschnitte dokumentieren den früheren Stand.

---

# Flight Assist 0.5.33 · 30.12.2026

## Pips am Tablet oder Handy direkt bedienen

1. Die vorherige Version im Tray beenden. Das gesamte ZIP in einen neuen Ordner entpacken und FlightAssist.exe starten. Der Teststand Desktop0533T1 übernimmt ausgewählte Einstellungen und Monitorlayouts aus dem Vorgängerprofil. Passphrase und Gerätekopplung neu einrichten.
2. In Star Citizen die lokale Game Telemetry einschalten und am PC verbinden. Prüfe zunächst bei sicher abgestelltem Schiff, ob ein kurzer Druck auf F5 die Zuteilung für Waffen ändert, F6 für Triebwerke und F7 für Schilde. Für weniger Leistung linke Alt-Taste mit der jeweiligen Funktionstaste verwenden. Bei abweichenden Belegungen die Zuordnung im Spiel überprüfen. Bei unerwünschter Wirkung ausgeschaltet lassen.
3. Am PC unter Displays die Zusatzanzeigen und das private Heimnetz einschalten. Das eigene Gerät über den QR-Code koppeln. Weiter unten in der Geräteliste bei diesem Gerät „Pips im Spiel“ für diese Sitzung aktivieren. „Steuerung“ ist die getrennte Freigabe für SDK-Aktionen. Das Pip-Pad braucht keine zusätzliche App, keinen Treiber und keine Freigabe für Game Telemetry Actions.
4. Im Pilotensitz das Spielmenü und den Chat schließen und Star Citizen im Vordergrund lassen. Flight Assist kann im Tray bleiben. Am Gerät unten „Energie“ öffnen und oben „Spiel“ wählen. Alternativ unter Control Deck „Pips im Spiel“ antippen. Das gilt für die gekoppelte Browserseite. Die lokale HTML-Demo und der PC-Designer sind Vorschauen.
5. Mit einem einzigen Tipp auf Schilde + testen. Windows erhält das Kürzel F7. Die tatsächliche Änderung am Energie-MFD des Schiffs prüfen. Wenn keine Änderung sichtbar ist, die Taste zuerst direkt an der Tastatur gegenprüfen und den Status auf dem Gerät beachten. Ein belegter Maximalwert oder fehlende freie Energie können die Zuteilung begrenzen.
6. Zum Beenden „Plan“ wählen oder am PC die Freigabe abwählen. „Alle sperren“, Trennen des Heimnetzes, Gerätewiderruf und Neustart nehmen die Freigabe zurück.

Die sechs Tasten sind fest belegt. Pro Tipp wird genau ein Standardkürzel angefordert. Keine Wiederholung bei Halten und keine Abfolge mehrerer Spielaktionen. Der PC versendet Windows-Softwareeingaben. Eine Sendebestätigung belegt keine Änderung im Spiel. Bei Blockade keine Rechte erhöhen und keine Schutzfunktion deaktivieren. Die Anzeige „Plan“ bleibt eine lokale Notiz je Schiffsmodell. Es gibt keine gemessenen Pip-Anzahlen. Für Kühler und Radar bleibt nur die Planung.

---

# Flight Assist 0.5.32 · 30.12.2026

## Hangar Assist · Deutsche Hangarmarker

Die vorige Version im Tray beenden. Das komplette Win64-Archiv in einen neuen Ordner entpacken und FlightAssist.exe starten. Für den eigenständigen Teststand gilt Desktop0532T1. Ausgewählte Einstellungen und Monitorlayouts werden beim ersten Start aus dem Vorgängerprofil übernommen. Die alte Installation bleibt erhalten. Spielverbindung und Geräte bei Bedarf neu einrichten.

Unter Hangar Assist „Hangar Assist aktiv“, „Cockpit-Overlay“ und „Hangar automatisch verfolgen“ einschalten und speichern. Widgets aktivieren. „Zielverfolgung öffnen“ geschlossen lassen und ins Spiel wechseln. Im Pilotensitz fliegen. Bei aktiver Anflughilfe zeigt die obere Zeile ohne Ziel den Suchzustand. Bei „Automatik pausiert“ im Tray „Hangar-Automatik fortsetzen“ wählen.

Die Automatik prüft grüne Beschriftungen sowie die helle zweizeilige Variante „L-HANGAR VON …“. Nach drei passenden Bildern sollte ein Rahmen mit Anflugkorridor erscheinen. Wenn die Schrift fehlt oder zwei ähnlich gute Kandidaten weit auseinanderliegen, entfällt die Peilung. Der Bereich unter der Schrift ist eine Schätzung. „Auto · Versatz in % der Schrifthöhe“ verändert den Zielpunkt. Besitzer, Tor, Freigabe und Hindernisse selbst prüfen. Die Kameraansicht liefert keine Entfernung.

---

# Flight Assist 0.5.31 · 29.12.2026

## Control Deck einrichten

1. Die alte Version über das Tray beenden und das ZIP komplett in einen neuen Ordner entpacken. FlightAssist.exe starten. Das Testprofil FlightAssist-Desktop0531T1 übernimmt ausgewählte Einstellungen der Vorgängerversion. Telemetrie erneut verbinden und das Tablet neu koppeln.
2. In Star Citizen Game Telemetry und Game Telemetry Actions einschalten. Die Passphrase nur am PC eingeben. Im Pilotensitz das Spielmenü schließen.
3. In Flight Assist unter Displays die Zusatzanzeigen aktivieren. Für Tablet oder Handy das private Heimnetz starten und per QR koppeln. Bei einem zweiten Monitor das Fenster öffnen. Nur bei vertrauenswürdigen Geräten „Steuerung“ anhaken. Diese Freigabe endet beim Neustart.
4. Am Gerät die untere Seitenleiste zur Seite „Control Deck“ schieben. „Bearbeiten“ erlaubt Platzierung, Größe und Reihenfolge. Die Kacheln lassen sich auch auf eigene Seiten setzen. Unter Einstellungen eine Seite je Schiffsmodell und Flugphase auswählen. Die PC-Vorschau bleibt für Spielbefehle gesperrt.
5. Zuerst im sicheren Stand z. B. das Licht testen. Erst die Spielreaktion prüfen. „Vom Spiel angenommen“ ist eine Befehlsbestätigung. Der tatsächliche Zustand erscheint nur bei vorhandener Rückmeldung. Für Licht und ATC fehlt diese Anzeige. Kritische Schalter nach kurzer Pause innerhalb von vier Sekunden bestätigen. „Alle sperren“ am PC entzieht die Steuerfreigaben.

## Energie und Eingabegeräte

Auf der Seite „Energie“ verändern − und + ausschließlich den PLAN für Waffen, Schilde, Triebwerke, Kühler und Radar. Die Balken sind lokale Notizen je Browser und Schiffsmodell. Ohne Modell gilt ein allgemeiner Plan. Bis zu 20 Punkte sind je Zeile darstellbar. Es gibt keine Budgetprüfung und keine Telemetrie für die echte Pip-Anzahl. Die Planwerte bleiben außerhalb des exportierten Layouts.

Unter Displays → Control Deck → SDK neu prüfen die Aktionsliste aktualisieren. „SDK-Liste kopieren“ kopiert nur die Aktionsnamen. Unter Diagnose werden passende Energieschritte zur manuellen Zuordnung angeboten. Erst nach geprüfter Zuordnung, Speichern und Freigabe erscheinen getrennte Live-Tasten. Ein Tastendruck fordert einen Schritt an. Die untersuchte Liste enthält keine solchen Einzelschritte. Waffen-PIPs bezeichnen Zielhilfen.

Ein freier Windows-Joystickknopf oder eine Buttonbox kann im Diagnosefeld einzeln belegt werden. Eine Zeile wie J1:B8=lights+ verbindet Knopf 8 des ersten Geräts mit Licht an. Zuordnungen speichern und die Joystickfreigabe für diese Sitzung aktivieren. Das Spiel muss im Vordergrund sein. Doppelte Spielbelegung vermeiden. Kritische Befehle sind ausgeschlossen. Keine Tastatursimulation und keine Makros.

---

# Flight Assist 0.5.30 · 29.12.2026

## Automatische Hangarverfolgung einschalten

1. Bisherige Version über das Tray beenden. Das gesamte ZIP in einen neuen Ordner entpacken und FlightAssist.exe starten.
2. Unter Hangar Assist die Optionen „Hangar Assist aktiv“, „Cockpit-Overlay“ und „Hangar automatisch verfolgen“ einschalten. Einstellungen speichern. Falls „Widgets einschalten“ erscheint, den Schalter betätigen.
3. Das Vorschaufenster geschlossen lassen und ins Spiel wechseln. Flight Assist kann im Tray bleiben. Bei verbundenem Spiel im Pilotensitz abheben. Nach drei passenden Bildern erscheint die Peilung. Die Automatik bleibt für weitere Anflüge und Programmstarts gespeichert.

Über „Zielverfolgung beenden“ pausierst du die Suche für die Sitzung. „Automatik fortsetzen“ im Hangar Assist oder „Hangar-Automatik fortsetzen“ im Tray schaltet sie wieder ein. Zum dauerhaften Abschalten den Haken entfernen und speichern. Der Test und die manuelle Fensterauswahl bleiben unter „Zielverfolgung öffnen“ verfügbar.

Die App sucht die grüne Hangarschrift lokal im aktiven Spielfenster. Sie kann weder das zugewiesene Tor noch einen freien Flugweg garantieren. Den Funkkontakt mit ATC und die Steuerung übernimmst du selbst. Windows-Liveprüfung offen. Ausführliche Bedienung in START_0.5.30.txt. Frühere Anleitungen gelten für ihre jeweiligen Versionen.

---

# Flight Assist 0.5.29 · 29.12.2026

## Den Anflug direkt im Spiel sehen

1. FlightAssist.exe starten. Unter Hangar Assist „Hangar Assist aktiv“ und „Cockpit-Overlay“ einschalten und die Einstellungen speichern. Falls „Widgets einschalten“ erscheint, den Schalter drücken. Er betrifft alle Widgets.
2. Für eine Sichtprobe „Overlay testen · 15 s“ wählen und innerhalb von 45 Sekunden mit Alt + Tab zu Star Citizen wechseln. Ein orangefarbenes Beispielziel bewegt sich 15 Sekunden über dem Spielfenster. Der Test benötigt keine Fensterfreigabe. „Testflug“ bleibt die unabhängige Vorschau.
3. Für die optische Verfolgung „Zielverfolgung öffnen“ und „Im Spiel anzeigen“ wählen. Ausschließlich das Star-Citizen-Fenster freigeben. Die Freigabe offen lassen und ins Spiel wechseln. Im verbundenen Spiel startet die Führung im Pilotensitz nach dem Abheben. Ohne Telemetrie erscheint die lokale Bildrichtung mit dem Hinweis „NUR BILD“.
4. Zum Beenden im Tray „Zielverfolgung beenden“ oder in der Verfolgung „Stopp“ drücken. Bei verdecktem Overlay den randlosen Fenstermodus ausprobieren.

Der Korridor folgt der sichtbaren Hangarschrift. Er bestätigt weder Torzuweisung noch Hindernisfreiheit. Die Kamera zentrieren und die Landefläche selbst prüfen. Die native Anzeige über dem laufenden Spiel ist noch nicht praktisch abgenommen.

Die Testkopie in einen neuen Ordner entpacken. Die ältere Version vorher im Tray beenden. Weitere Hinweise in START_0.5.29.txt. Die folgenden Abschnitte dokumentieren frühere Versionen.

---

# Flight Assist 0.5.28 · 29.12.2026

## Automatische Hangarverfolgung ausprobieren

Entpacke die Windows-Testkopie in einen eigenen Ordner und starte FlightAssist.exe. Aktiviere den Hangar Assist, speichere das horizontale Sichtfeld und öffne „Zielverfolgung öffnen“. Im Testflug bewegt sich ein Beispielziel. Die lokale Videovorschau funktioniert ohne Spiel. Die Browserdatei FlightAssist-0.5.28-Tracking.html kann die Führung in der Windows-App nicht auslösen.

Für den Livebetrieb in der App „Spielfenster wählen“, nur Star Citizen auswählen und zurück ins Cockpit wechseln. Mit gültigen Flugdaten startet der Anflug, wenn die grüne Hangarschrift dreimal hintereinander erkannt wurde. Bei Verlust entfällt die Richtung. Der Kreis folgt einer Bildposition. Überprüfe deine Landeerlaubnis, das tatsächliche Tor und den freien Weg selbst. Stopp beendet die Fensterfreigabe. Weitere Hinweise stehen in START_0.5.28.txt.

Experimenteller Windows-Teststand mit separatem Profil. Die Windows-Fensterauswahl und ein echter Star-Citizen-Anflug sind noch offen. Die [RSI-EULA](https://robertsspaceindustries.com/en/eula) regelt Drittsoftware. Eine ausdrückliche Bestätigung für die optische Auswertung liegt nicht vor. Die automatische Bildauswertung ist beim Start aus.

---

# Flight Assist 0.5.27 · 29.12.2026

## Hangar Assist

Der Anflugassistent ist zunächst aus. Auf der neuen Seite aktivieren, speichern und die Übung starten. Für den Livebetrieb gibt es Automatik nach erkannter ATC-Freigabe oder manuellen Start. Der Pilot setzt die Referenz. Eine markierte Sichtlinie ist keine Freigabe des Flugwegs. Die Anleitung steht in START_0.5.27.txt.

Die Windows-Testkopie nutzt FlightAssist.exe und ein eigenes Profil. Der reguläre Windows-Build bleibt im bestehenden Installationspfad. Die Testkopie und der reguläre Build sind getrennte Ausgaben. Keine Veröffentlichung.

---

# Flight Assist 0.5.26 · 29.12.2026

Korrekturen in dieser Testversion

• Den bisherigen Stand über das Tray beenden und das vollständige ZIP in
  einen neuen Ordner entpacken. FlightAssist.exe starten.
• Für den Systemcheck eine aktive Spielsitzung öffnen. Im Menü,
  bei Simulation und ab 1,5 s Datenalter gibt es keine Bereitschaft.
• Der Konfliktsimulator überspringt deaktivierte Gefahren. Für den
  Vergleich mindestens zwei aktive Gefahren wählen. Beim Hörtraining
  erscheint die Lösung erst nach deiner Antwort.
• Im Endanflug erscheint nach dem Aufsetzen „Gelandet“. Der Manager
  zeigt die Werte der Großansicht. Die Kopie betrifft die Kachelseite.
• Flugbuchmarken enthalten keine Messwerte. Beim Anklicken springst du
  bis zu fünf Sekunden vor die Marke. Nach „Sitzung abschließen“ bleibt
  der Verlauf beim Gehen erhalten, bis die neue Aufzeichnung beginnt.
• Die Testkopie hat ein eigenes Profil. Browser vorher exportieren und
  Geräte neu koppeln. Das Trainingsarchiv bleibt im jeweiligen Profil.

Alle bisherigen Funktionen bleiben enthalten. Die vollständige Anleitung ist START_0.5.26.txt. Die Testgrenzen stehen in KNOWN_ISSUES.md und TEST_RESULTS.md.

---

# Flight Assist 0.5.25 · 29.12.2026

Erster Test der zehn Ergänzungen

• Bisherige Version über das Tray beenden. Das gesamte ZIP in einen
  neuen Ordner entpacken und FlightAssist.exe starten.
• Unter Hilfe das Tutorial mit 14 Schritten oder die Displays-Tour mit
  26 Schritten öffnen. Für reine Sprachansagen und Warntöne kannst
  du die Zusatzanzeigen ausgeschaltet lassen.
• Unter Flugbuch nach dem Start den Systemcheck ansehen. Nach dem
  Verbinden „Erneut prüfen“ wählen. Die Ansage ist freiwillig.
• Unter Warntöne → Audioausgänge ein Gerät für die Töne wählen und
  übernehmen. Mit niedrigem Pegel beide Ausgänge einzeln prüfen.
  Bei Bedarf kritische Töne ab Priorität 4 auf beiden ausgeben.
• Unter Warntöne den Konfliktsimulator mit mehreren Gefahren starten.
  Im Hörtraining mit Strg zwei bis acht Töne wählen und raten.
• Unter Flugbuch → Blackbox eine freie Taste wie J2:B4 oder Ctrl+F8
  speichern. Während Star Citizen im Vordergrund läuft kurz drücken.
  Im Flugbuch Live wählen und die Marke in der Liste anklicken.
  Die Wiedergabe beginnt bis zu fünf Sekunden vor der Marke.
• Für den Flugtrainer die lokale Aufzeichnung und das Speichern über
  Sitzungen aktivieren. Ziele für Sinken und Horizontaltempo einstellen.
  Der erste Trend braucht zehn gültige Landungen desselben Modells.
  Der Privatmodus sperrt neue Trainingswerte und die Anzeige des Archivs.
• In der Display-Demo oder auf dem Gerät ☰ öffnen. Unter Großansicht
  zuerst Schiffsübersicht ausprobieren. Für Endanflug in der Demo
  zusätzlich die Situation Landung wählen. Durch Antippen des Sinkziels
  veränderst du das Band. Bis zu vier Lieblingswerte festlegen.
  Die Automatik verwendet die Großansichten auf Systeme und Landung.
• Im PC-Designer kannst du diese Änderungen vor dem Speichern am
  verbundenen Gerät prüfen. „Verwerfen“ stellt dessen Profil wieder her.
• Unter Displays die Geräteübergabe mit ein bis sechs Instrumenten
  aktivieren und speichern. Einen verbundenen Browser schließen und bei
  laufender Telemetrie etwa sechs Sekunden warten. Am Hauptmonitor
  erscheint die Ersatzanzeige. Bei Rückkehr verschwindet sie wieder.
  Ein bewusster Stopp des Heimnetzes beendet auch die Ersatzanzeige.
• Vor dem Wechsel das Profil im Browser exportieren. Geräte müssen
  in dieser getrennten Windows-Testkopie neu gekoppelt werden.

Alle Änderungen und Testgrenzen stehen in PROJECT_STATUS, TEST_RESULTS und KNOWN_ISSUES. Die vollständige Anleitung ist START_0.5.25.txt.

---

# Flight Assist 0.5.24 · 29.12.2026

Eigenständige Windows-Testversion. Bisherige Version über das Tray beenden, Paket vollständig in einen neuen Ordner entpacken und FlightAssist.exe öffnen. Anleitung in START_0.5.24.txt. Die Zusatzanzeigen sind im neuen Testprofil optional und zunächst aus. Testgrenzen stehen in TEST_RESULTS.md und KNOWN_ISSUES.md.

- Zusatzanzeigen bleiben optional. Beim bewussten Stopp signalisiert der PC verbundenen Browsern die Pause. Nach Neustart des Heimnetzes genügt bei unveränderter Kopplung „Erneut verbinden“. Die automatische Wiederverbindung bleibt bei einer Unterbrechung aktiv.
- Temporäre Seiten aus dem Display-Manager überschreiben die manuelle Seitenwahl nicht mehr. Gespeicherte und exportierte Profile behalten die lokale Wahl. Ein zu großes Profil ersetzt den letzten gültigen Browserstand nicht.
- Radarhöhe funktioniert in Zusatzanzeigen und Flugbuch unabhängig von der optionalen Höhe über dem Meeresspiegel.
- Bei fälligen Warntonwiederholungen entscheidet die Priorität, bei Gleichstand die Wartezeit. Nur die aktuelle Schildstufe wiederholt sich. Fehlende Treibstoffwerte stoppen die jeweilige Wiederholung.
- Die Wiedergabe folgt den Zeitstempeln. Bei letzter Probe im Steigflug oder gleichem Zeitstempel gibt es keine Landungsnote und keinen Kommentar. Ein Fahrwerkswechsel am Boden zählt nicht zum folgenden Anflug.
- Hilfe, Tutorial, mobile Kurzhilfe und Testanleitung sind aktualisiert.

---

# Flight Assist 0.5.23 · 29.12.2026

[Einstieg und Bedienung](START_0.5.23.txt) · [Funktionsstatus](PROJECT_STATUS.md) · [Prüfprotokoll](TEST_RESULTS.md)

Die Windows-Testkopie hat ein separates Profil. Zusatzanzeigen sind bei neuen Profilen ausgeschaltet. Aufzeichnung, Ansagen und Widgets arbeiten unabhängig. Die Navigation enthält jetzt Warntöne und Flugbuch. Die erste Tour umfasst neun, die Display-Tour 22 Schritte. Der Display-Manager verwendet das bestehende lokale HTTPS-Heimnetz.

Das bestehende Windows-Buildverfahren bleibt erhalten. Separates Testpaket mit „dotnet publish src -c Release -r win-x64 --self-contained true -p:FlightAssistTrial=true -o Testausgabe“ erzeugen. Das Werkzeug „python tools/DisplayCheck/demo.py Testausgabe“ erzeugt beide HTML-Demos. Für die Warnton-Hörprobe „dotnet run --project tests -c Release -- --signal-samples samples.json“ und anschließend „python tools/DisplayCheck/sounds.py samples.json Testausgabe“ ausführen. Die privaten Aegis-Aufnahmen bleiben außerhalb des Quellarchivs.

---

# Flight Assist 0.5.22 · 29.12.2026

Korrekturversion mit getrenntem Windows-Testprofil. [Kurzanleitung](START_0.5.22.txt) und [Prüfprotokoll](TEST_RESULTS.md). Beim Wechsel das Browserprofil vorher exportieren und Mobilgeräte neu koppeln. Die bisherige Installation bleibt erhalten. Der Display-Designer ist unter Displays beim gekoppelten Gerät erreichbar. Unter Hilfe → Displays-Tour führt „Zum PC-Designer“ direkt zum Abschnitt. Build und Demos entstehen wie in 0.5.21 beschrieben mit der neuen Versionsnummer. Zusätzliche englische Aegis-Dateien gehören ausschließlich zur privaten Testkopie.

---

# Flight Assist 0.5.21 · 29.12.2026

Der Einstieg steht in [START_0.5.21.txt](START_0.5.21.txt). Unter Displays beim gekoppelten Gerät „PC-Designer“ wählen. Menü und Editor am Gerät vorher schließen. Änderungen erscheinen dort sofort als Vorschau. „Übernehmen“ speichert, „Verwerfen“ beendet die Vorschau. Einführungen unter Hilfe → Displays-Tour und direkt am Gerät unter ☰.

Den Testbuild mit .NET 8 über `dotnet publish src -c Release -r win-x64 --self-contained true -p:FlightAssistTrial=true -o Testausgabe` in einen frischen Ordner schreiben. Die regulären Windows- und Installer-Skripte bleiben erhalten. Die beiden eigenständigen Browserdemos werden mit `python tools/DisplayCheck/demo.py Testausgabe` aus dem eingebetteten Display erstellt. Beide verwenden Beispieldaten. Die englischen Aegis-Aufnahmen bleiben ausschließlich in der privaten Testkopie.

---

# Flight Assist 0.5.20 · 29.12.2026

Flight Assist ist ein eigenständiger Flugassistent für Star Citizen. Den Schnellstart findest du in [START_0.5.20.txt](START_0.5.20.txt). Unter Hilfe stehen Tutorial, Displays-Tour, Suchfilter und Programminfos. Im Display selbst öffnet ☰ → Kurzhilfe zum Display die Anleitung. Die vier Designs heißen Classic, Glass, Tactical und Minimal.

Für den getrennten Windows-Testbuild mit .NET 8 aus dem Projektordner `dotnet publish src -c Release -r win-x64 --self-contained true -p:FlightAssistTrial=true -o Testausgabe` ausführen. In einem frischen Ausgabeverzeichnis FlightAssist.exe starten. Das reguläre Projekt verwendet die bisherigen Build- und Installer-Skripte. Die englischen Aegis-Spieldateien sind nur in der privaten Testkopie enthalten. Die lokale Vorschau src/Displays/Panel.html verwendet im normalen Dateibrowser ausschließlich Simulationsdaten.

Die älteren Abschnitte sind der bisherige Verlauf. Die dortigen Versions- und Produktnamen beschreiben den damaligen Stand.

---

# CLIN Flight Assist 0.5.19 · 29.12.2026

**Displays** ergänzt CLIN um eigenständige Monitorfenster, einen grafischen Editor und die optionale Anzeige auf Mobilgeräten im Heimnetz. Die vier Designs heißen CLIN Classic, Glass, Tactical und Minimal. Schnellstart und Kopplung in [START_0.5.19.txt](START_0.5.19.txt). Externe Freigaben sind beim Erststart aus. Für lokale Displayfenster wird die Microsoft Edge WebView2 Runtime benötigt.

Die Browseroberfläche liegt in src/Displays/Panel.html. Direkt als lokale Datei geöffnet zeigt sie eine gekennzeichnete Simulation. Die normale CLIN-Anwendung lädt die eingebettete Oberfläche für ihre lokalen Fenster oder stellt sie nach Aktivierung über HTTPS bereit. Keine Verbindung zu einem externen Hosting-Dienst. Standalone bleibt erhalten.

---

# CLIN Flight Assist 0.5.18 · 29.12.2026

**„Willkommen an Bord der Asgard, Commander Entrophie.“** Unter Copilot → Voice Studio → Begrüßung und Rückkehr · Pilotensitz die Erstbegrüßung einschalten, „Schiffsmodell in der Begrüßung nennen“ aktiviert lassen und den Rufnamen eintragen. Das Modell kommt vom aktuell bestätigten Pilotensitz. Details und Testanleitung in [START_0.5.18.txt](START_0.5.18.txt).

---

# CLIN Flight Assist 0.5.17 · 29.12.2026

Unter **Copilot → Voice Studio → Begrüßung und Rückkehr · Pilotensitz** die Ansagen vorhören und einzeln aktivieren. Der erste bestätigte Wechsel auf den Pilotensitz löst die Begrüßung aus. Nach einer längeren Pause gibt es auf Wunsch eine kürzere Ansage. Leichter Hall lässt sich abschalten. Siehe [START_0.5.17.txt](START_0.5.17.txt) für den Testablauf, die optionale Taste und die Grenzen der Erkennung.

---

# CLIN Flight Assist 0.5.16 · 29.12.2026

Die Windows-Testkopie startet mit eigenem Profil. Anleitung in [START_0.5.16.txt](START_0.5.16.txt). Cockpit und Hangar lassen sich im Voice Studio einzeln vorhören und aktivieren. Unter Copilot → Stimme stehen sieben weitere Piper-Modelle zur Auswahl. Die Aufnahmen, Herkunft und Grenzen sind in [STIMMEN.md](STIMMEN.md) beschrieben. Standalone bleibt erhalten. Keine Veröffentlichung.

---

# CLIN Flight Assist 0.5.15 · 21.12.2026

Copilot → Ansagen → Boost · Warnstufen → Ton… und ▶. Anleitung und Testablauf in START_0.5.15.txt. Hover Assist ist standardmäßig transparent.

---

# CLIN Flight Assist 0.5.14 · 21.12.2026

Unter Widgets → Instrumente neben Landeassistent auf Hover Assist klicken. Das Häkchen schaltet die Anzeige. Ausführliche Bedienung in START_0.5.14.txt.

---

# CLIN Flight Assist 0.5.13 · 21.12.2026

Widgets → Hover Assist / VTOL. Bedienung und Grenzen in START_0.5.13.txt. Die aktuelle Radarhöhe relativ zur Bodenreferenz und die Vertikalrate dienen als Orientierung.

---

# CLIN Flight Assist 0.5.12 · 21.12.2026

Anleitung und Testfolge in START_0.5.12.txt. Unter Sicherung und Updates → Update-Benachrichtigungen lässt sich die Karte gefahrlos anzeigen.

---

# CLIN Flight Assist 0.5.11 · 20.12.2026

Anleitung in START_0.5.11.txt. Regulären Windows-Build und Helfertest vor dem manuellen Update prüfen.

---

# CLIN Flight Assist 0.5.10 · Desktop T1 · 20.12.2026

Kurzanleitung in START_0.5.10.txt. Unter Bordcomputer → Eigene Regeln die Vorlagen ausprobieren. Unter Verwaltung → Finanzen die Buchungsansagen einstellen. Arbeitsstand ohne Veröffentlichung. Testpaket und regulären Build getrennt halten.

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
## Prüfungen

409 automatische Prüfungen mit zwei JSONL-Replays und Game(1).log, davon 39 neu. Ohne externe Replays 405. Die Mengen überlappen. Zusätzlich zwei WAV-Konvertierungen mit der aktuellen ReadClip-Methode bei 44,1 kHz Mono und Stereo. Beide ergaben 44100 Bytes Mono-PCM. Nachweise in T23-*.txt. Tests umfassen Timergrenzen, ungültige Daten, Layoutspeicherung, Gruppenmetadaten, Stimmprofile, DSP und Anflugrisiken. Roslyn unter Linux mit und ohne CLIN_DESKTOP_TRIAL und vorhandenen generierten WPF- und Protobuf-Dateien. CS1701-Verweiswarnungen. Kein regulärer Windows-Publish oder Installerlauf.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.2 · 20.12.2026

Unveröffentlichte Testkopie auf T2.1. Dieser Abschnitt und die Ergänzung T2.1 haben Vorrang vor früheren Angaben.

## Implementiert, Windows-Abnahme offen

- Komplette Telemetrie mit eigenem CLIN-Rahmen und gespeicherten Normalmaßen, Fensteraktionen auch für entsperrte Module. Das frühere native Fenster entstand in MainWindow.Live.Detach. Layoutwechsel und Widget-Dragpfad beibehalten.
- Einstellungen → Tastenkürzel für Stimme, Quantum, Uhr und alle Widgets. Individuelle Zusatzbelegungen im Widget-Editor. Registrierung über RegisterHotKey. Keine Eingabe ins Spiel.
- Copilot → Voice Studio. Zwei neue Klangprofile, acht zweisprachige Hörproben, einzeln oder als Reihe, auswählbares Piper-Modell, eigene lokale Aufnahmen, benannte Klangentwürfe mit Bearbeitung und JSON-Transfer. Standard „Flight System On.“ inklusive IPA. Bezahlpaket entfernt. Optionale lokale Befehle bleiben. Keine fremden Modelle mitgeliefert.
- Widgets W01 und W03–W35 als erste Implementierung einschließlich Uhr und Quantum, zusätzlich Schildanzeige. W02 blockiert. Sechs HUD-Vorlagen und eigene Auswahl. Standardmäßig keine neuen Einblendungen. Siehe T22-Widgetstatus.md und TESTSTART.txt.
## Nachweise

370 automatische Prüfungen mit zwei JSONL-Replays und Game(1).log, davon 33 neu gegenüber der nachgeprüften T2.1-Basis mit 337. Ohne externe Dateien 366. Beide Zahlen überlappen. Separat zwei WAV-Konvertierungen mit der entnommenen ReadClip-Methode, 44,1 kHz Mono und Stereo. Je 44100 Bytes Mono-PCM. Siehe T22-*.txt. Profilvergleich auf synthetischem Signal, kein Hörtest. Roslyn unter Linux mit vorhandenen WPF-Ressourcen und generiertem Proto-Code. CS1701-Verweiswarnungen. Kein Windows-Publish, Installerlauf oder WPF-Laufzeittest.

---

# Teststand 0.5.7

Beim beobachteten Quantum-Start folgt einmal die geschätzte Dauer auf die Startmeldung. Die Pause beträgt standardmäßig 300 ms ab Wiedergabeende. Kritische Warnungen haben Vorrang. Restzeit und Flugzeit am Ende sind standardmäßig stumm. Anzeigen bleiben unabhängig.

Unter Bordcomputer → Flugüberwachung und Quantum die Zeitansagen und Reisedauer aktivieren, falls ein früherer Teststand stumm gespeichert wurde. Bei 0.5.6 mit allen drei Zeitoptionen aktiv wird die neue Voreinstellung geladen. Gemischte Auswahlen bleiben erhalten.

Unter Stimme ein Modell aktivieren. Bei Bedarf über die Modellkarte die Bedingungen prüfen und eine Stimme lokal laden. Modelle sind nicht enthalten. HFC bleibt verfügbar. Die fünf zusätzlichen Angebote sind Alba, Cori, Jenny, Amy und Lessac. Es gibt keine RSI-Originalstimme und keinen Stimmklon.

Stimme → Klang und Aussprache
• Sprache und Ansage auswählen, etwa jump oder ops.Reisedauer. Vorhören nutzt für die Dauer 2 Minuten 17 Sekunden. Änderungen mit „Klang und Aussprache speichern“ übernehmen.
• Beispiel für einen eigenen Text auf Deutsch „Reisezeit etwa {duration}.“ Das Wörterbuch akzeptiert eine Ersetzung je Zeile, etwa CLIN=Klinn. {text} übernimmt den bisherigen Text, {m} die Höhe. Für dynamische Zeitangaben funktioniert auch {0}.
• Standardzeiten funktionieren in Piper ohne eSpeak NG. Für frei formulierten Text und Wörterbuch in Piper eSpeak NG installieren oder IPA eintragen. IPA hat in Piper Vorrang. Windows spricht den Text. Bei fehlender Piper-Ausgabe zeigt CLIN die Ersatzstimme an. Nach einem Piper-Start entfällt eine nicht erzeugbare Dauer, um den Sprecher beizubehalten.
• Original lässt den Klangfilter aus. Custom bietet Filter und Echo. Globale und individuelle Tonhöhe verändern auch die Dauer. Für die Pause vor der Reisedauer den Eintrag jump bearbeiten.
• Import lädt einen Entwurf. Export sichert Klang und Aussprache separat. Ablage unter %LOCALAPPDATA%\CLIN\FlightAssist\voice-studio-v1.json. Vor einem Test den Datenordner sichern, da vorhandene Einstellungen gemeinsam genutzt werden.


Flight Procedures und zugehörige Eingaben sind abgeschaltet. Unter Finanzen Live-Kontostand und automatische Speicherung prüfen. Weitere Hinweise in START_0.5.7.txt. Ältere Hinweise gelten nur für die damaligen Versionen.

# CLIN Flight Assist 0.5.7 · Windows 11 x64
 
Aktueller Teststand siehe START_0.5.7.txt, PROJECT_STATUS.md und TEST_RESULTS.md. Die folgenden älteren Versionsabschnitte dokumentieren die Vorgänger.

## Sprachsteuerung · Teststand 0.5.3

Unter **Ansagen → Boost · Warnstufen** die Schalter und Prozentwerte anpassen. Links steht der englische Text, rechts der deutsche. Mit ▶ vorhören und mit **Einstellungen speichern** übernehmen. Neue Stufen erhalten zunächst „Boost low“. Beim Ändern der Schwelle auch den Text prüfen. Bei 50, 25, 10 und 0 Prozent sind ab Werk Warnungen aktiv. Die optionale Ansage bei vollständiger Regeneration ist aus. Für eigene Texte benötigt die ausgewählte Piper-Stimme den lokalen Freitext-Konverter. Ohne diesen kann eine passende Windows-Stimme einspringen.

Die Warnungen verwenden den gemeldeten Restvorrat. Ein Sprung über mehrere Schwellen erzeugt nur die tiefste erreichte aktive Warnung. Nach fünf Prozentpunkten Erholung über der Schwelle (höchstens 100 %) ist sie erneut bereit. Beim ersten Messwert und nach Datenlücken werden keine Schwellen nachgeholt.

Unter **Bordcomputer → Quantum** sind Beginn, Abschluss und Verlust der Kalibrierung pro Profil einstellbar. Der Fortschritt muss messbar sein. Ein Rückgang unter 95 % nach Abschluss, Zurücksetzen auf null, Zielwechsel oder Abbruch kann den Verlust auslösen. Der Übergang in den Sprung bleibt davon ausgenommen. „Quantum drive ready“ setzt zusätzlich hochgefahrenen Antrieb voraus.

Bei dichter Folge spricht CLIN Höhen fertig und lässt überholte Stufen aus. Normale Ansagen haben mindestens 200 ms Pause, kritische Warnungen Vorrang. Die Standardwörter bei Annäherung sind „Warning!“ und „Danger!“ bzw. „Warnung!“ und „Gefahr!“. Eigene Text- oder IPA-Einstellungen behalten Vorrang.

## Update von 0.5.2

Zuerst START_0.5.3.txt lesen. Für die Orga BUILD_INSTALLER.cmd verwenden.
Die Stimmenbibliothek lädt optional von Hugging Face, der Schiffskatalog von Star Citizen Wiki. Die Telemetrie bleibt lokal. Modell- und Katalogdateien sind nicht im Profil-Export enthalten.

## Erster Start

1. Die bisherige Version im Tray über Beenden schließen. ZIP in einen NEUEN Ordner entpacken. Die bisherige Anwendung und die Sprachdateien behalten.
2. BUILD_WINDOWS.cmd ausführen. Dafür werden das .NET 8 SDK und Internet für den ersten NuGet-Abruf einschließlich NAudio benötigt. Der Starter führt die Regeltests aus und erstellt App\CLIN.FlightAssist.exe.
3. EXE öffnen. Die gespeicherten CLIN-Einstellungen und der DPAPI-Schlüssel liegen weiter im bisherigen Benutzerprofil. Beim ersten Start mit vorhandenen Einstellungen versucht CLIN eine Sicherung unter %LOCALAPPDATA%\CLIN\FlightAssist\settings.json.before-053. „Mit Windows starten“ nach einem Pfadwechsel aus- und wieder einschalten.
4. Bei Bedarf die beiden eigenen Modell-Dateien in App\Voices\HFC-Female legen. Die bisherige Suche unter C:\CLIN-Flight-Assist\Voices\HFC-Female bleibt erhalten. Die Startansage bleibt „Flight System Online.“. Keine zusätzliche Begrüßung.
5. Als erster Test in Optionen das Headset wählen, Speichern und unter Stimme die Vorschau starten. Für den ersten Testflug ohne Live-Verbindung das Standardprofil beibehalten.

## Funktionen ab 0.5.0

- Telemetrie zeigt neun einklappbare Gruppen. Auftragsdetails werden pro Revision im Speicher gehalten. Die Anzeige aktualisiert sich etwa viermal pro Sekunde, solange der Tab sichtbar ist. Ohne aktuelle Daten erscheint ein Strich. Radarhöhe ist der rohe Messwert. Debug-Daten hängen vom Spiel ab. Spielerdaten ausblenden gilt für diesen Tab pro Sitzung.
- Ansagen suchen öffnet den Bordcomputer. Suche nach Gruppe, Schlüssel, deutschem oder englischem Text. Für eine HFC-Korrektur Englisch und HFC wählen, unter Bearbeiten die Original-Lautschrift einsetzen, IPA ändern, Übernehmen und Anhören. Das Zeichen ˈ betont die folgende Silbe. Leere Lautschrift aktiviert wieder die normale Textausgabe. Höhen nutzen den Platzhalter {m} und keine eigene IPA. Für Freitext steht optional eSpeak NG bereit, als Ersatz dient Windows.
- Checklisten → Eigene Checklisten. Name wählen, einen Punkt pro Zeile schreiben, speichern. Start liest den ersten Punkt, Weiter schaltet manuell weiter. Bei laufenden Warnungen den Punkt anschließend über Wiederholen abrufen. Eine Kopie entsteht durch Speichern unter einem neuen Namen.
- Schiffsprofil → Eigene Schiffe. Die exakte Klasse eintippen oder das aktuelle Schiff übernehmen. Profil und Offset speichern. Löschen entfernt nur diese Zuordnung und den Offset. Automatische Grenzwerte unter Checklisten bleiben erhalten.
- Neuinstallation öffnet das Fenster. Beim Update bleibt eine vorhandene Startauswahl bestehen. Im Tray starten und Mit Windows starten sind unabhängige Optionen.

## Funktionen aus 0.4.0

Unter Checklisten ist die akustische Assistenz beim ersten Start aktiviert. Sie steuert keine Spielaktion. Spiel-Telemetrie-Aktionen im Spiel ausgeschaltet lassen. Unter Ansagen bleiben Fahrwerk und die bisherige Näherungswarnung separat schaltbar. Alle neuen Texte lassen sich unter Bordcomputer probehören, anpassen und je Profil ausschalten.

- Zum Ausprobieren zuerst Trennen, dann Checklisten → Checklisten testen. 45 Sekunden Simulation mit Standardwerten und simuliertem PROX-Signal. Der Test ignoriert die Profilauswahl und die einzelnen Aktivierungsschalter, berücksichtigt aber die globale Stummschaltung. Erneut klicken stoppt ihn. Danach bei gespeicherter Passphrase auf Verbinden klicken. Der normale Testflug bleibt ebenfalls verfügbar.
- Startprüfung bei gelandetem Schiff per Knopf oder zwei Sekunden nach erkanntem Einschalten der Triebwerke. Prüfung von Triebwerken, Fahrwerk, Schildversorgung, Treibstoff und Fahrzeugzustand. Die erste Auffälligkeit hat Vorrang. Unvollständige Messwerte ergeben keine pauschale Startfreigabe. Bei unbekannten oder null gemeldeten Treibstoffständen kann die Prüfung unvollständig bleiben.
- Nach beobachtetem Abheben und Steigflug ab 60 m innerhalb von 90 Sekunden einmalig ans Einfahren erinnern. Die Empfehlung entfällt nach Einfahren oder erneutem Sinkflug.
- Nach 0,35 s Sinkflug im Anflugbereich bei eingefahrenem Fahrwerk bis 150 m und maximal 30 m/s die erste Empfehlung. Bis 75 und 30 m folgen höhere Warnstufen auch bei höherem Tempo. Es wird nur die jeweils höchste erreichte Stufe gemeldet. Bei deaktivierten Checklisten gilt wieder die bisherige Einzelwarnung. Die alte Einzelwarnung und die Stufen laufen nicht gleichzeitig.
- Hinweise zu überhöhter Gesamtgeschwindigkeit und zur Prüfung des VTOL-Modus bei gemeldetem eingefahrenem VTOL und ausgefahrenem Fahrwerk. Nach fünf Sekunden am Boden mit laufenden Triebwerken einmalige Erinnerung zur Triebwerksprüfung.
- Unter Checklisten die Auswahl Alle Schiffe oder die aktive Schiffsklasse verwenden. Einstellungen speichern. Zurücksetzen löscht die jeweilige Sonderregel. Schiffswerte ersetzen den gesamten Satz von Grenzwerten. Bei aktivem Radar-Offset gelten für die Empfehlungen korrigierte Höhen. Die Übersicht zeigt weiter die rohe Radarhöhe.
- Annäherungswarnung unter Ansagen aktivieren. PROX-Stufen 3/4 lösen die normale, 5/6 die dringende Warnung aus. Ein allgemeines Signal gibt keine Richtung an. Es gibt im verwendeten Schema keine seitlichen, vorderen oder rückwärtigen Entfernungsmessungen. Die Radarhöhe beschreibt Gelände direkt darunter. Auch nach unten ist sie keine garantierte Abstandsmessung zu jedem Objekt. Keine Warnung ist eine Garantie für freie Fahrt.

## Persönliche Einstellungen

- Im Bordcomputer wählt die Liste das Grundprofil und gleichzeitig das Profil zur Bearbeitung. Die Zeile Aktiv zeigt die tatsächliche Auswahl. Das fest zugewiesene Schiffsprofil hat Vorrang, danach folgt die optionale Moduserkennung, zuletzt das Grundprofil. Bei automatischer Umschaltung führen Kampf, Turm und Raketen zu Combat, Bergbau zu Mining, Bergung zu Salvage, Quantum-Navigation und Betankung zu Transport. Andere Modi verwenden das Grundprofil. Minimal lässt zunächst nur dringende Meldungen durch. Benutzerdefiniert beginnt mit der bisherigen Grundauswahl. Jede Auswahl kann einzeln überschrieben werden.
- Unter Ansagen bleiben die globalen Schalter des Landeassistenten maßgeblich. Eine dort deaktivierte Kategorie bleibt für alle Profile aus. Im Bordcomputer lassen sich ihre einzelnen Meldungen zusätzlich einschränken.
- Häkchen werden direkt gespeichert. Unter Bearbeiten die Texte für Englisch und Deutsch sowie den Pegel ändern und Übernehmen wählen. Bei der Höhe immer {m} für die Meterzahl einsetzen. Zurücksetzen stellt die ursprünglichen Formulierungen und den Lautstärkefaktor für alle Profile sowie die aktuelle Profilauswahl dieser Meldung wieder her. Die Begrüßung bleibt fest.
- Ohne lokale Lautschrift wird eine passende Windows-SAPI-Stimme benötigt. Englische Standardtexte mit HFC Female werden in der eingestellten Geschwindigkeit lokal vorbereitet. Während der Berechnung kann die Ersatzstimme einspringen. Eigene Texte können beim ersten Abspielen verzögert sein.
- Der Hauptregler unter Stimme, der Gruppenregler in Optionen und die Einzelansage werden multipliziert. 80 % × 50 % × 100 % ergeben 40 %. Warnungen ab Priorität 3 nutzen den Warnregler und auf Wunsch einen kurzen Signalton. Die Ausgabe erfolgt über Windows WaveOut. Gleichnamige Geräte können zusammenfallen, bei fehlendem Gerät wird die Standardausgabe versucht. Geräte neu laden aktualisiert die Liste. Nach der Auswahl Speichern drücken.
- Strg + Alt + M schaltet Ansagen global ein und aus, sofern in Optionen eingeschaltet und gespeichert. Bei Tastenkonflikten wird eine Meldung angezeigt. Englisch als Fenstersprache wird nach Speichern und Neustart aktiv. Die gesprochene Sprache bleibt unabhängig davon. Windows-Fehler und einzelne Diagnosen können in der Systemsprache erscheinen.
- Unter Schiffsprofil eine feste Zuordnung speichern oder Automatisch wählen. Die automatische Kalibrierung ist zunächst aus. Sie übernimmt bei erkanntem Landestatus, ausgefahrenem Fahrwerk, Geschwindigkeit unter 0,4 m/s und absoluter Vertikalgeschwindigkeit unter 0,25 m/s nach mindestens 3 Sekunden und 15 Messungen den Median. Maximal erlaubte Schwankung 0,4 m. Der Wert wird pro Schiffsklasse gespeichert und kann eine manuelle Angabe überschreiben. Bei unebenen Flächen, Hangars und ungeeigneten Radarwerten deaktivieren. Die Anzeige bleibt die rohe Radarhöhe. Zum Rücksetzen die Automatik abschalten und 0 speichern.
- Die Statistik zählt pro Sitzung aktive Flugzeit einschließlich Schweben, geschätzte Strecke aus der Geschwindigkeit über die Zeit und Höchstgeschwindigkeit. Keine Simulation, Quantumreise, Landung oder Lücke über 1,5 s. Zurücksetzen in Optionen. Keine dauerhafte Flugaufzeichnung. Im Tray sinkt die Aktualisierungsfrequenz der Oberfläche, die Telemetrie wird weiterhin direkt bei Empfang ausgewertet.
- Exportieren sichert gespeicherte Einstellungen als JSON einschließlich Texten, Gerätenamen, Schiffsklassen und Profilen. Passphrase, Startregistrierung, Cache und Statistik bleiben außen vor. Nur eigene oder vertrauenswürdige Sicherungen importieren. Der Import ersetzt nach Rückfrage die Einstellungen.

## Installation und Aktualisierung

Für Orga-Updates siehe GITHUB.md. BUILD_INSTALLER.cmd verwendet einen eigenen temporären Ausgabeordner. Die Versionsprüfung ist freiwillig. Sie ruft auf Knopfdruck oder bei aktivierter Startprüfung für das CLIN-Repository das letzte stabile öffentliche Release bei GitHub oder die angegebene HTTPS-Versionsdatei auf. Die Quelle erhält übliche Verbindungsdaten, keine Spielinformationen. Nur das offizielle CLIN-Repository bietet den Setup-Download im Programm. Vor dem Start werden SHA-256 und deine Zustimmung geprüft. Setup und Prüfsumme stammen aus derselben Quelle. Das Setup ist unsigniert.

## Bisherige Grundlagen
## Verbindung

Die Datei %LOCALAPPDATA%\CLIN\FlightAssist\telemetry.dpapi wird mit Windows-DPAPI für das aktuelle Benutzerkonto geschützt. Andere Programme im selben Windows-Benutzerkontext können grundsätzlich darauf zugreifen. Bei deaktiviertem Häkchen wird der gespeicherte Schlüssel gelöscht. Für die laufende Verbindung bleibt er im Arbeitsspeicher. Trennen beendet diese Sitzung, der gespeicherte Schlüssel bleibt für den nächsten Start erhalten. Mit leerem Eingabefeld und Verbinden kann er erneut verwendet werden. Nach Änderung im Spiel den neuen Schlüssel einfügen und erneut verbinden. Bei abgewiesener Passphrase stoppt die Wiederholung. Bei einem normalen Spielabsturz wird weiter lokal nach dem Dienst gesucht.

„Im Tray starten“ und „Mit Windows starten“ sind optional und zunächst aus. Die zweite Option setzt für das aktuelle Benutzerkonto den Eintrag CLIN.FlightAssist unter HKCU\Software\Microsoft\Windows\CurrentVersion\Run. Vor dem Verschieben oder Löschen der Anwendung deaktivieren. Nach einem Versionswechsel bei Bedarf aus- und wieder einschalten, um den Pfad zu aktualisieren. Das X beendet die Anwendung. Minimieren behält den Taskleisteneintrag. „In Tray“ verbirgt das Fenster und lässt die Ansagen weiterlaufen.

## Sprachausgabe

Die einzige Begrüßung bei aktivierter Sprachausgabe ist „Flight System Online.“. HFC Female benötigt en_US-hfc_female-medium.onnx und en_US-hfc_female-medium.onnx.json unter Voices\HFC-Female im Projekt, im App-Ordner oder unter C:\CLIN-Flight-Assist\Voices\HFC-Female. Kein separater Piper-Prozess. Die englischen Standardtexte und Höhen werden lokal mit ONNX vorbereitet. Für Deutsch stehen außerdem Kerstin und Thorsten zur Auswahl. Während der Vorbereitung kann die Windows-Stimme einspringen.

Die Kategorien decken Quantum, Betriebsarten, Schilde, Schiffssysteme, Schäden und Treibstoff sowie Vitalwerte ab. Bei Verbindung, Sitzwechsel oder neuem Schiff wird zunächst ein Ausgangszustand erfasst. Kurze Ereignisse können bei hoher Auslastung entfallen. Kritische Warnungen haben Vorrang. Waffenstatus, Waffenmodus, Boost und Atmosphäre sind anfangs ausgeschaltet. Einstellungen der neuen Kontrollkästchen werden sofort gespeichert. Die Vorschau nutzt die zuletzt übernommene Sprache. Die bisherige Landungssimulation trennt die Live-Verbindung nach Bestätigung. War CLIN vorher verbunden und die Passphrase gespeichert, verbindet es sich nach dem Test wieder.

## Einordnung der Messwerte

Quantum bereit ergibt sich aus mindestens 99,9 Prozent Spulen- und Kalibrierfortschritt beim Ausrichten. Der Austritt aus dem Reisezustand sagt nichts über das Erreichen des Ziels aus. Schilde online bezeichnet gemeinsam versorgte Generatoren und Emitter. Der Schildpegel wird separat ausgewertet. Wiederherstellung wird nach einem Absinken auf höchstens 90 Prozent und anschließendem Aufladen auf mindestens 99,9 Prozent gemeldet. Die Schadensmeldung verwendet den gesamten Fahrzeugzustand. Die Sauerstoffanzeige betrifft die Blutsättigung. Treibstoff und Vitalwerte werden nur bei einem gemessenen Abfall durch eine Schwelle angesagt. Nullwerte des Spiels können fehlerhaft sein. Salvage-Untermodi, Frachtraumfüllstand, Docking, Temperatur-, Strahlungs- und Mining-Überladungswarnungen sind nicht enthalten. Die Radarhöhe ist kein garantierter Fahrwerksabstand.

## Daten und Betrieb

Nur lesende lokale gRPC-Telemetrie an 127.0.0.1:2942. Keine Spielaktionen. Optionale lokale SDK-Aufzeichnung auf Anforderung. Lokale Einstellungen, Startoption, Sprachcache und geschützte Passphrase unter %LOCALAPPDATA%\CLIN\FlightAssist. SDK-Aufnahmen enthalten persönliche Spieldaten. Zum vollständigen Entfernen zuerst Windows-Autostart abschalten, im Tray beenden und danach Anwendungs- und Datenordner löschen. Das löscht auch frühere lokale Einstellungen. Kostenloses, unabhängiges Projekt für Star Citizen, ohne Unterstützung oder Freigabe durch RSI oder CIG. SDK-Schemas unverändert, siehe LICENSE, NOTICE und SDK_VERSION.md. Sprachmodell separat vom Nutzer bereitgestellt. Test-Support und Datenschutz über diesen Projektchat.

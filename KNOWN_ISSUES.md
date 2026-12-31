# Flight Assist 0.5.47 · 31.12.2026

- Version 0.5.46 speicherte nur die Windows-Anzeigenummer. Bei alten Profilen lässt sich die frühere Hardware nicht rückwirkend bestimmen. Bei mehreren vertauschten Nebenmonitoren die Zuordnung vor dem ersten Start manuell prüfen. Auch ohne verfügbare Gerätekennung kann nur die Nummer mit der Hauptmonitorrolle geprüft werden.
- Ein Wechsel der Nummer, des Anschlusses oder der Hauptmonitorrolle kann eine neue Auswahl erfordern. Bewusst eingerichteten Autostart am Hauptmonitor aus 0.5.46 einmal bestätigen. Bei fehlendem Bildschirm wartet die App bis zum Erkennen oder Abbruch. „Alle Displays schließen“ bricht das Warten ab.
- Die reale Windows-Platzierung mit abweichender Skalierung und WebView2 ist noch nicht abgenommen.

# Flight Assist 0.5.46 · 31.12.2026

- Nur die automatische Windows-Suche hat die ergänzende Erkennung. Ein Symbol ohne lesbare Schrift liefert absichtlich keine Peilung. Das Ergebnis kann bei ungewöhnlichen HUD-Skalierungen, Sprachen und Perspektiven abweichen. Ein Standbild ersetzt keine reale Anflugsequenz.
- Das Spiel liefert hier keine geprüfte Torposition oder Hindernisfreigabe. Die optische Führung kann ein fremdes Tor erfassen.
- Normales Setup und ZIP haben keine MSIX-Paketberechtigung. Der Windows-Rahmen bleibt dort bei aktiver automatischer Aufnahme sichtbar. In der separaten Paketvariante hängen Freigabe und Sichtbarkeit von Windows und anderen laufenden Aufnahmen ab. Paketierung, Signatur und Start unter Windows sind offen.
- Ein Testprofil kann eine erneute Kopplung des Tablets erfordern. Bestehende reguläre Profile und der Mietserver bleiben unberührt.

---

# Flight Assist 0.5.45 · 31.12.2026

- Die Gesamtleiste im Messbetrieb enthält nur abgelesene Werte. Das SDK liefert keine vollständige Pip-Bilanz. „Soll frei“ beruht ausschließlich auf deinen Eingaben. Die gemeldete Aktionsliste der bisherigen Galaxy-Sitzung enthält keine zusätzlichen Pip-Schritte.
- Die Vorgabe für Mining und Salvage ist eine Auswahl nach Modellnamen. Schiffsvarianten und modulare Ausrüstung können abweichen. Bei blockiertem Browserspeicher gilt die Auswahl nur für die Sitzung.
- Die Portverriegelung hat keine eigene Telemetrie. Eine SDK-Annahme belegt keinen Zustandswechsel. Scanmodus, Ziel und Spielkontext können Aktionen sperren. Der Speed-Limit-Fall ist lokal simuliert. Die Wirkung im Spiel ist noch offen.
- T80, WebView2, echte Windows-Eingaben, Installer und bestehende Installation sind hier nicht direkt geprüft. CrewServer und Spielprotokoll bleiben unverändert.

- Bei sehr kleinen Ansichten gilt eine Mindestbreite für sichtbare Linien. Die separat geöffnete Zielverfolgung liest die Stärke beim Öffnen. Die Sichtprüfung über dem echten Spielbild steht noch aus.

---

# Flight Assist 0.5.44 · 30.12.2026

## Ship Commander

- Der Atlas deckt alle 88 Kennungen des geprüften Betrachters ab. Weitere Schiffe im Spiel und im Außenmodellkatalog haben keinen bestätigten Innenplan. Die Außenmodellbibliothek bleibt bestehen.
- Bei Asgard, MOTH, Hull C, Constellation Mk IV Andromeda und Constellation Phoenix Emerald sind mehrere Decks ohne bestätigten Übergang erfasst. Auch andere Bereiche können voneinander getrennt sein. 62 einzelne Markierungen haben keinen Anschluss an das Wegenetz. Die Karte kann je nach Spielversion abweichen. Einige Bezeichnungen bleiben englisch.
- Galaxy-Module sind manuell gesetzte Zugangspunkte auf dem Basisplan. Die 3D-Ansicht ist eine gestaffelte Kartenprojektion. Keine echten Innenmodelle. Es fehlen Live-Ortung, Laufzeiten, Türzustände je Raum und automatische Schadensmeldungen.
- Ein aktiver Plan pro Crew-Raum. Bei Ausfallhost, Neustart oder Wechsel des Schiffs bleibt die alte aktive Lage nicht erhalten. Profile gehören zum jeweiligen Host und zur gewählten Konfiguration. Für dauerhaftes Wiederverwenden müssen Mitglieder dauerhaft identifizierbar sein. Bei älterem Host nur lokale Karte.
- Game.log-Hinweis nur bei unterstützter deutscher Meldung. Einstiegsautomatik und Ansagen im Spiel noch nicht abgenommen. Keine Ausführung des Windows-Installers, kein Test am echten T80 und kein Zugriff auf den Mietserver.
- Eine ausdrückliche Weiterverteilungsfreigabe für abgeleitete Kartendaten ist nicht belegt. Vor öffentlicher Veröffentlichung klären.

---

# Flight Assist 0.5.43 · 30.12.2026

- Der Bestand umfasst alle 254 Einträge aus dem verfügbaren FleetYards-Paket, darunter 216 Schiffe und 38 als Bodenfahrzeug markierte Einträge. Kraken und Kraken Privateer teilen sich eine Geometrie. Die 253 Außenformen sind für die Anzeige vereinfacht und enthalten Licht- und Glasdaten. Originaltexturen, Innenräume und eine vollständige Abdeckung aller im Spiel existierenden Varianten sind nicht enthalten. Bei einer unbekannten Zuordnung bleibt das bisherige Schema sichtbar. Das Modellverzeichnis liegt als MODELLKATALOG.csv bei.

- Die separate HTML-Demo hält die Dateigröße durch zehn eingebettete Modellgeometrien klein. Alle Katalogeinträge sind durchsuchbar. Die Windows-Ausgabe enthält sämtliche Geometrien. Die eigene OBJ-Auswahl bleibt an den Browser-Tab gebunden.
- Geometrie, technische Daten, Orte und Rezepte sind ein lokaler Datenstand. Neue Spielversionen können abweichen. Die Kartendarstellung ist eine Projektion. Abstände sind direkte räumliche Entfernungen ohne Kollisions- oder Sprungwegprüfung.
- Die Missionsanzeige kennt den aktuell verfolgten Auftrag. Wenn eine neue SDK-Revision erst später Details liefert, bleibt die Anzeige zwischenzeitlich leer. Eigene Aufgaben werden bei Neuladen verworfen. Lokale Stationsvorschläge sind nur in der geöffneten Ansicht sichtbar.
- Die Kamera-Seite zeigt 3D-Modelle. Die Spielaktionen werden nur bei verfügbarer Freigabe und passendem SDK-Katalog angeboten. Das Spiel entscheidet über ihre Ausführung. Ein Blick aus einem Spielturm wird nicht gestreamt.
- Offene Praxistests betreffen unter anderem die Grafikleistung auf dem T80, WebView2, echte SDK-Aktionen, die Installation unter Windows, GitHub Actions und den Betrieb des Crew-Servers über verschiedene Internetanschlüsse.

---

# Flight Assist 0.5.42 · 30.12.2026

- Die Darstellung orientiert sich am Referenzbild. Die Navigation führt zu vorhandenen Flight-Assist-Seiten. Keine zusätzlichen Module für eine Sternenkarte, einen Finder oder externe Kameraansichten. Die Unterleiste lässt sich auf schmalen Geräten seitlich bewegen.
- Die vier 3D-Formen stehen für Schiffsklassen. Eigene OBJ-Dateien bis 3 MiB, 18.000 Eckpunkten und 10.000 Flächen bleiben lokal und ohne Texturen. Beim Neuladen gehen die Importe verloren. Bis zu vier Modelle gleichzeitig im Arbeitsspeicher.
- Ohne aktuelle SDK-Rückmeldung bleibt der Wert unbekannt. Die Hülle zeigt einen Gesamtwert. Die Anordnung der Schildsektoren ist im Spiel zu prüfen. Ports und Docking bieten Einzelanforderungen ohne behaupteten Dauerzustand.
- Die eigenständige Testversion benötigt eine eigene Kopplung. Der Browser muss im Vordergrund bleiben. Die Offline-HTML-Datei enthält nur Beispieldaten.
- Windows-Oberfläche, WebView2, Touch und Bildrate auf dem echten Android T80, echte Spielaktionen, Installer und Serverbetrieb beim Anbieter sind offen.

---

# Flight Assist 0.5.41 · 30.12.2026

- Ein Netzproblem bei der Leitung kann auch bei laufendem Mietserver die lokale Reserve starten. Der PC muss laufen und für Gäste erreichbar sein. Keine automatische Rückkehr. Bei Bedarf gemeinsam neu verbinden und die lokale Reserve stoppen. Der SSH-Assistent setzt den OpenSSH-Client von Windows, SSH-Zugang per IPv4 oder DNS, Ubuntu mit systemd sowie sudo oder entsprechende Rechte voraus. Die manuelle Anleitung gilt auch für IPv6.
- Crew Link benötigt einen erreichbaren PC-Host oder Server. Kein Vermittler und keine garantierte Verbindung bei CGNAT, fehlender IPv6-Gegenstelle oder gefiltertem Port. Netz prüfen ist eine lokale Diagnose. Automatische IPv4-Freigabe erfordert einen kompatiblen NAT-PMP-Router. Eine Freigabe kann bis zum Ende ihrer Laufzeit bestehen bleiben. Bei veränderter Adresse Einladung erneuern.
- Eigentümer des Hosts und zugelassene Teilnehmer sehen die freigegebenen Werte. Verschlüsselung besteht bis zum Host. Kein anonymes oder Ende-zu-Ende-verschlüsseltes System zwischen einzelnen Mitgliedern. Die Identität gilt für das gekoppelte Profil. Rufnamen sind keine verifizierten Spielkonten. Nur bekannte Personen zulassen und Zugänge bei Verlust entfernen.
- Die eigene Anmeldung und ein Ersatzhost erfordern vorherige Freigabe und Speicherung an beiden Enden. Sitzungsdaten werden nicht repliziert. Bei Neustart oder Wechsel neue Abfrage beginnen. Die eigenständige Windows-Testausgabe hat einen separaten Gerätebestand. Die private Leitungseinladung darf nie an Gäste gehen.
- Der deutsche Schiffskanal liefert ein Indiz. Ein Beitritt vor Start des Loglesers fehlt. Fehlende Austrittsmeldungen können eine Zuordnung verlängern. Bei mehreren passenden Piloten bleibt die Zuordnung offen. Spielwerte und Namen anderer Teilnehmer sind freiwillige Meldungen. Bei SDK-Feldern ohne Präsenzkennzeichen kann ein Nullwert ein Standardwert sein.
- Bei fehlender Verbindung sind die Zusatzanzeigen auf das lokale Profil beschränkt. Keine Fernbedienung der Crew-Funktionen am Tablet. Freigabe erfasst alle eigenen gekoppelten Displays. Einige Rufnamen werden buchstabiert. Kritische Flugwarnungen und aktive Profile können Ansagen zurückstellen.
- Dies ist ein lokal getesteter Entwicklungsstand. Vor öffentlichem Betrieb auf dem Mietserver Laufzeit und Sicherheitsupdates prüfen, den Dienst auf bekannte Teilnehmer beschränken und die Betriebsumgebung prüfen. Keine unabhängige Sicherheitsabnahme, kein Live-WAN-Test und kein Installerlauf.

---

# Flight Assist 0.5.40 · 30.12.2026

- Der Beitritt zu einem Schiffskanal ist ein indirekter Hinweis. Er belegt keinen exakten Schritt über die Rampe. Der Parser erkennt die geprüften deutschen HUD-Formate bei passendem Katalogmodell und Hersteller. Andere Sprachen oder Formate verwenden die Sitzautomatik. Die vollständige Identität eines Schiffs ist nicht immer erkennbar. Mehrere Exemplare desselben Modells können als ein Besuch zählen.
- Die Game.log-Überwachung muss laufen, bevor die Meldung geschrieben wird. Für reine Kanalnutzung ohne Telemetrie fehlt das Hauptmenüsignal für eine neue Spielsitzung. Der Verlauf wird nur im Speicher gehalten.
- Das Feld für den Rufnamen aktiviert die Begrüßung nicht selbst. Eigene Aufnahme, Lautschrift, Textänderung, Stummschaltung, Privatmodus und Profile prüfen. Unbekannte Namen können ohne eSpeak NG buchstabiert werden. Für andere Schriftsysteme können weitere Sprachwerkzeuge erforderlich sein.
- Die Anzeige zeigt nur eigene Vitalwerte. Ohne Telemetrie, im Menü oder nach Ablauf der Daten stehen keine aktuellen Werte bereit. Der eingestellte Standby kann später den Bildschirm abdunkeln. Eine Party-Markierung im Log belegt weder Namen noch Anwesenheit im Schiff.
- Endabnahme auf Windows mit echter Spieltelemetrie, dem gewählten Ausgabegerät und T80 steht aus.

---

# Flight Assist 0.5.39 · 30.12.2026

- Ein geschlossener Browser öffnet sich nicht selbst. Bei schlafendem Tablet kann Android den Tab anhalten. Nach dem Aufwecken wieder anzeigen oder das Lesezeichen im selben Browserprofil öffnen. Ein bereits geöffneter Tab der Vorgängerversion benötigt einmaliges Neuladen.
- Das Browsercookie gilt regulär 180 Tage. Bei aktivem Vertrauen wird es bei der Verbindung auf 365 Tage erneuert. Browser können Daten früher entfernen. Bei gelöschten Cookies, anderer PC-IP oder Profilwechsel die Adresse und das Zertifikat prüfen und gegebenenfalls neu koppeln. Die portable Version besitzt ein separates Profil.
- Bei geändertem Netz wählt der Start keine Ersatz-IP. Der automatische Start gilt für den Start von Flight Assist. Ein belegter Port oder ein Zertifikatsfehler erfordert eine Korrektur am PC. Bei einem gemeldeten Speicherfehler das Heimnetz ausgeschaltet lassen und die Sperre bzw. den Widerruf vor einem Neustart erneut speichern.
- Die eigene Sitzrolle ersetzt keine Besatzungsliste. Das Betreten einer Rampe ist kein verlässliches SDK-Ereignis. Die automatische Begrüßung setzt den Wechsel zum Pilotensitz voraus.
- Lokale Prüfungen unter Linux und in Chromium sind abgeschlossen. Windows-Oberfläche, Installer, T80-Energiesparen und reale Spieleingaben erfordern die Geräteabnahme.

---

# Flight Assist 0.5.38 · 30.12.2026

Die konkrete Exportoperation aus 0.5.37 ist entfernt. Der frühere TLS-Abbruch aus 0.5.36 bleibt bis zum echten Windows-Lauf offen. Die lokale Prüfung verwendet Linux und PowerShell 7. Der Windows-Schlüsselspeicher, cmd.exe, das interaktive Setup und eine echte Veröffentlichung konnten hier nicht ausgeführt werden. Die Warteprüfung benötigt Zugriff über gh auf GitHub Actions. Bei fehlendem Zugriff bleibt der bereits übertragene main-Commit erhalten.

---

# Flight Assist 0.5.37 · 30.12.2026

Der genaue Grund für das unerwartete TLS-Verbindungsende unter Windows ist noch unbestätigt. Bei Wiederholung die Kestrel-Https-Diagnose in Run tests auswerten.

Beim manuellen Setup den Zielordner über Durchsuchen auswählen, zum Beispiel D:\Spiele\Flight Assist. Bei erneuter Installation wird der bisherige Ordner vorgeschlagen. Automatische Updates verwenden den registrierten Installationsort. Das Benutzerprofil bleibt unter %LOCALAPPDATA%\CLIN\FlightAssist. Ein anderer Zielordner verschiebt keine alten Programmdateien.

---

# Flight Assist 0.5.36 · 30.12.2026

- Bildauswertung ist experimentell. Sicht, Farbdarstellung, Auflösung, konkurrierende Texte und bewegte Blickrichtung beeinflussen sie. Die Führung kann aussetzen oder sich irren. Bei einer falschen Peilung den Anflug beenden. Die zusätzlichen Kontrastdurchgänge betreffen die native Windows-Automatik. Die separate Browser-Videovorschau verwendet ihren bisherigen Detektor.
- Ohne bestätigtes Ziel zeigt die passive Landeansicht Flugdaten. Auch normales tiefes Sinken kann sie auslösen. Sie ist ab Werk aus. Radarhöhe misst keine Höhe über der zugewiesenen Landefläche. Eine Aufsetztendenz kann sich bis zum Bodenkontakt ändern.
- Reale Last von Capture, Kontrastsuche und MFD-Erkennung auf Windows, insbesondere in 4K, noch offen. Das SDK liefert in den geprüften Daten keinen bestätigten Hangarzielpunkt.
- Ein Android-Browser kann eine eigene Zertifikatsverwaltung verwenden. Die Ursache der konkreten Warnung am T80 ist offen. Bei anhaltender Warnung nicht koppeln. Der eigene Aussteller ist an IP und Profil gebunden. Der Export enthält nur das öffentliche Stammzertifikat. Ein Wechsel der Testversion kann einen erneuten Export erfordern.
- Der Teststand ist lokal erstellt. WPF, DPAPI, Windows-Installer, reales Spiel und das physische Android-Tablet wurden hier nicht ausgeführt.

---

# Flight Assist 0.5.35 · 30.12.2026

- HANGAR im sichtbaren HUD ist ein optischer Hinweis. Ob der angezeigte Hangar dem Spieler gehört, ist technisch nicht bestätigt. Das Wort allein in einem Chat oder einer Benachrichtigung soll keine Peilung auslösen. Überlagerung, Bewegung, starker Kontrastverlust oder mehrere Marker können die Erkennung beeinträchtigen.
- Die neue Erkennung gilt für die automatische Windows-Fensteraufnahme. Browser-Testflug und manuelle Vorschau haben weiterhin ein eigenes Verfahren.
- Safari kann auch bei falscher Adresse oder anderen TLS-Problemen „Nicht sicher“ anzeigen. Das iPad wurde hier nicht untersucht. Warnungen niemals ungeprüft übergehen. Keine Serverpassphrase auf dem Gerät eingeben. Ein korrekt eingerichteter Aussteller hilft nur für die zugehörige Serveridentität.
- Ein selbst eingerichtetes Stammzertifikat ist eine geräteweite Vertrauensentscheidung. Nur die persönlich erzeugte und vollständig abgeglichene Datei verwenden. Das Serverzertifikat gilt knapp 360 Tage. Die lokale Einmal-Ausstellung erzeugt keinen dauerhaft verfügbaren Ausstellerschlüssel. Bei Ablauf die alte Vertrauensstellung entfernen und neu einrichten.
- Die lokale Identität gilt für die gewählte IP und das Windows-Profil der App. Ein neues Testprofil, eine Neuinstallation ohne Profil oder eine andere IP kann eine neue Vertrauensstellung und Kopplung erfordern. Es gibt keinen automatischen Eingriff in den Zertifikatsspeicher von Windows oder des iPads.

---

# Flight Assist 0.5.34 · 30.12.2026

## Grenzen der optischen Anzeige

- Grundlage ist ein einziges echtes Standbild. Die Skalierungs- und Verschiebungstests nutzen Varianten desselben Bildes. Die Schätzung 2 Waffen, 3 Triebwerke und 8 Schilde folgt der sichtbaren Höhe. Die Interpretation der beiden höheren Schildblöcke wurde im Spiel noch nicht bestätigt.
- Die Standardansicht setzt ein vergleichbares Bildformat und eine vergleichbare Perspektive voraus. Nach Wechsel von Sichtfeld, Sitzposition, Bildschirmformat oder MFD ist eine neue Kalibrierung möglich. Pro Schiffsklasse ist eine eigene Zuordnung aktiv.
- Positionen und Helligkeit der Symbole dienen der Ausrichtung. Es gibt keine semantische Erkennung der Symbolart. Nur die vorgesehene Seite mit der Reihenfolge Waffen, Triebwerke, Schilde verwenden. Andere Seiten, Teilverdeckungen, Reflexionen, HDR, Unschärfe oder Kopfbewegungen können auch bei stabiler Anzeige zu Fehlmessungen führen.
- Es müssen mindestens zwei Balkenhöhen und alle drei Symbolpositionen erkennbar sein. Ein vollständig dunkles System lässt sich nicht zuverlässig von einer ausgeblendeten Säule unterscheiden. Unbekannte Werte erscheinen als Strich. Der Messbereich geht von 1 bis 20 Grundeinheiten pro System. Die Höhe größerer Blöcke wird proportional berechnet.
- Bei fehlender Windows-Fensteraufnahme bleibt die Messung aus. Im Vordergrund muss Star Citizen laufen. Eine manuelle Hangarvorschau, Übung, Privatmodus und ungeeignete Spielzustände pausieren das Ablesen. Weitere Geräte sehen ausschließlich Zahlen und Status. Die optionale Kalibrierdatei erstellst und verwaltest du selbst.
- Eine Messung auf dem Tablet bestätigt keine einzelne Eingabe. Eingabe und Anzeige laufen unabhängig. Der reale Windows-Test ist offen.

---

# Flight Assist 0.5.33 · 30.12.2026

Der lokale HTTPS-Test prüft die Eingabe bis zum simulierten Windows-Aufruf. Die wirkliche Verarbeitung durch das Spiel ist noch offen. Windows oder Star Citizen können Softwareeingaben verwerfen. Ein sehr kurzer Tastendruck kann je nach Spielverarbeitung unbemerkt bleiben. Keine Wiederholung oder automatische Ausweichmethode. Andere Belegungen, bereits gedrückte Zusatztasten, Fokuswechsel und Energiemangel beachten. Der Spielchat ist nicht sicher über die vorhandenen Telemetriedaten erkennbar. Vor dem Test schließen.

Die Ausgabe erfordert die gekoppelte Browserseite, eine lokale aktive Pilotensitzung, frische Telemetrie und das Star-Citizen-Vordergrundfenster. Der lokale WebView-Monitor, der PC-Designer und die separate HTML-Vorschau senden keine Pip-Tastendrücke. Die unabhängige Freigabe muss nach Neustart erneut erteilt werden. Die App kennt keine bestätigten Pip-Anzahlen. Der lokale Plan ändert sich bei der Bedienung des Spiels nicht. Keine Aussage zu einer produktspezifischen CIG-Zulassung.

---

# Flight Assist 0.5.32 · 30.12.2026

Die neue deutsche Erkennung ist auf optische Muster abgestimmt. Sie bestätigt keinen Besitzer und keine ATC-Zuweisung. Bei wechselnden Farben, sehr kleinen Buchstaben, nahen Fremdtexten, Überbelichtung oder verdeckten Zeilen sind Aussetzer oder Fehlzuordnungen möglich. Die getestete Referenz diente auch der Abstimmung. Automatische Fensteraufnahme, Bildrate, Live-HUD und Versatz müssen unter Windows geprüft werden. Der manuelle Browser-Tracker hat weiterhin den älteren Filter.

---

# Flight Assist 0.5.31 · 29.12.2026

Keine bestätigten Pip-Einzelschritte oder Live-Pip-Zahlen. Der Filter erkennt nur bestimmte Aktionsnamen. Die vollständige Liste lässt sich am PC kopieren. Der PLAN ist keine Schiffssimulation. Nicht zugeordnete Aktionen, fehlende Freigaben, ungeeignete Pilotendaten, aktive Vorschau oder Spielmenü können Bedienelemente sperren. Pro Browserprofil und Gerät möglichst nur einen Tab verwenden. Die Freigabe gilt für das gekoppelte Profil. Ein Netzwerk-Timeout lässt offen, ob eine Aktion ausgeführt wurde. Im Spiel prüfen.

Joystickzuordnungen verwenden die Windows-Reihenfolge J1–J16 und B1–B32. Bei geänderter Reihenfolge prüfen. Tastatur-Buttonboxen sind kein WinMM-Joystick. Echter SDK-Betrieb, Windows, iOS, Hardware und Installer bleiben offen. Die hellen Hintergründe der Hangarerkennung bleiben eine bekannte Einschränkung.

---

# Flight Assist 0.5.30 · 29.12.2026

- Der sichtbare Overlay-Test aus 0.5.29 bestätigt die Fenstereinblendung. Die automatische Aufnahme über Windows Graphics Capture ist ein neuer Weg. Reale Funktion, Bildrate, GPU-Last, DPI und Ausrichtung sind unter Windows noch zu prüfen.
- Der Prozess muss StarCitizen heißen und das Spiel im Vordergrund laufen. Windows kann eine farbige Umrandung anzeigen oder den Zugriff ablehnen. Bei Ablehnung wird keine Monitoraufnahme als Ersatz versucht. Bei schwarzem Bild oder unpassenden Fenstermaßen den randlosen Fenstermodus prüfen. Als Alternative bleibt die manuelle Auswahl über „Zielverfolgung öffnen“.
- Ohne Spieltelemetrie kennt Flight Assist weder Sitz noch Landung sicher. In diesem Betrieb sucht es bei aktivem Spiel nach sichtbarer Hangarschrift. Mit Telemetrie wartet es auf den Flug. Nach Signalverlust wartet die Automatik auf Wiederverbindung. Für reinen Bildbetrieb ausdrücklich fortsetzen.
- Bei geöffnetem Verfolgungsfenster, einer laufenden Übung, abgeschalteten Widgets, Privatmodus oder gewechseltem Vordergrund pausiert die automatische Aufnahme. Beim Schließen der manuellen Vorschau darf die zuvor gespeicherte Automatik wieder anlaufen. Dauerhaft ausschalten über die gespeicherte Option.
- Die Schrift kann durch helle Flächen, Zoom, andere HUD-Farben, Kompression oder Überlagerungen unlesbar werden. Es gibt keine Garantie für das zugewiesene Tor. Keine optische Distanz, Torprüfung oder Hinderniserkennung. Vor dem Anflug Zuweisung und Sicht prüfen. Eine ausdrückliche CIG-Bestätigung für die Bildauswertung liegt nicht vor.

---

# Flight Assist 0.5.29 · 29.12.2026

- Das Overlay ist ein externes, transparentes Fenster. Exklusives Vollbild oder andere Vordergrundfenster können es verdecken. Randlosen Fenstermodus, „Cockpit-Overlay“ und die globale Widget-Freigabe prüfen. Bei einem Wechsel auf den Desktop verschwindet es. Eine aktive Fensterfreigabe läuft bis zum Stopp weiter.
- Der Test beginnt erst bei aktivem Star Citizen. „Testflug“ und „Video öffnen“ sind weiterhin lokale Vorschauen. Der separate Overlay-Test ist während eines laufenden Anflugs oder einer Fensterfreigabe gesperrt.
- Ohne Flugverbindung betrifft „NUR BILD“ ausschließlich die Bildrichtung. Im verbundenen Spiel ist für die reguläre Führung ein gültiger Flug erforderlich. Nach Verlust einer bestehenden Flugverbindung wird die aktive Freigabe beendet. Für eine neue rein optische Sitzung erneut freigeben.
- Der Schriftvergleich ist kein Wahrscheinlichkeitswert. Helle Flächen, ähnlich aussehende Schrift, Kamerawechsel, Bildränder und Fensterränder können Treffer verhindern oder die Markierung verschieben. Das Fenster wird vom Nutzer gewählt. Die App kann seine Identität nicht garantieren. Ein CIG-Nachweis für die laufende Auswertung liegt nicht vor.
- Native Windows-Abnahme, tatsächliche Spielaufnahme und sichtbare Überlagerung im Spiel stehen aus.

---

# Flight Assist 0.5.28 · 29.12.2026

- Die Verfolgung nutzt die sichtbare, grünliche Beschriftung mit der Endung HANGAR. Farbänderungen, Größen, Zusätze hinter dem Wort, Kompression, Überstrahlung und verdeckte Zeichen können die Erkennung unterbrechen. Im Beispielvideo ist die helle Landefläche um Sekunde 22 problematisch. Das Verfahren kann andere Schrift treffen. Bei mehreren Hangars lässt sich die Zuweisung nicht sicher bestimmen.
- Die Richtung hängt von Blick, passendem horizontalem Sichtfeld und Bildformat ab. Das Ergebnis bezieht sich auf den gewählten Bildpunkt unter der Schrift. Die App kennt weder Toröffnung, Padmitte, Hindernisse noch die Distanz. Die Draufsicht und die 50-Meter-Ansagen erfordern eine manuell gesetzte Entfernung.
- Ein Einzelfenster wird anhand der vom Browser gemeldeten Freigabeart geprüft. Den Fenstertitel prüft die App nicht. Wähle ausschließlich das Spiel. Ein fremdes Fenster gleichen Formats könnte ebenfalls Text liefern. Das Spiel muss für die Führung im Vordergrund sein. Beim Wechsel in ein anderes Programm wird die Führung unterdrückt. Die freigegebene Quelle bleibt bis zum Stopp lokal aktiv.
- WebView2, Grafikeinstellungen und Fensterdarstellung können die Freigabe verhindern. Bei schwarzem Bild oder stockender Quelle randloses Fenster und sichtbare Vorschau prüfen. Falls nötig die Freigabe stoppen und manuell peilen. Videocodecs hängen vom System ab. Ein Monitor oder Browser-Tab wird nicht akzeptiert.
- Die fortlaufende Auswertung ist experimentell. Eine ausdrückliche Bestätigung durch CIG ist nicht belegt. Windows-Start, Systemdialog, Echtbetrieb, Audiogeräte, physische Zusatzanzeigen, Eingabegeräte und Installer sind noch nicht praktisch geprüft. Die Testkopie hat eigene Kopplungen und ein separates Profil.

---

# Flight Assist 0.5.27 · 29.12.2026

- Der vollautomatische, exakt im Raum verankerte Korridor aus dem Referenzvideo bleibt offen. Wie StarCut die Position bestimmt, ist unbestätigt. Eine Freigabe ist keine gemessene Richtung. Das vorhandene Logmuster ist deutsch. Bei abweichendem Wortlaut manuell starten.
- Die Bildsuche erkennt Farb- und Formmuster in einem gewählten Bild. Sie kann eine Beschriftung übersehen oder andere Anzeigen markieren. Es gibt keine automatische Bestätigung. Bilder mit Beschnitt, Zoom oder frei bewegter Kamera liefern falsche Winkel.
- Der SDK-Kompass liefert keine Blickneigung und keinen Driftvektor. In Bereichen mit unzuverlässiger Kompassanzeige keine Peilung verwenden. Mit aktiviertem Schätzmodus wird gekoppelter Vorwärtsflug ohne Seitwärtsbewegung angenommen. Die Entfernung ist kein Messwert. Die Orientierung zum Ziel und der berechnete Bremsweg können abweichen. Schräglage, Freilook, Seitenschub, Rückwärtsflug und bewegte Ziele erfordern eine neue Referenz. Bei fehlender Kopplungsinformation wird die Streckenrechnung verworfen.
- Die Draufsicht ist eine Skizze, keine Kamera. Die Anzeige erkennt weder Türen noch Hindernisse oder die Padmitte. Grün bezieht sich nur auf das eingestellte Tempo. Ziel nicht blind anfliegen.
- Die Übung steuert ausschließlich die lokale Anzeige. Das Übungsergebnis steht nicht im echten Flugbuch. Das Testprofil verwendet getrennte Schlüssel und Gerätekopplungen. Für frei formulierte Piper-Ansagen muss die lokale Sprachumgebung passen. Windows, Liveflug, Eingabegeräte und Audiowiedergabe sind noch nicht abgenommen.

---

# Flight Assist 0.5.26 · 29.12.2026

- Die automatisierten Tests decken die Auswertung von Messwerten, Testdaten im Browser und lokale Verbindungen ab. Für echte Windows-Audioausgänge, Joystick, WebView2, Überlagerungen, mobile Geräte, Liveflug, Installer und Updates ist ein Praxistest erforderlich.
- Beim Versionswechsel die Browserseite neu laden. Das getrennte Testprofil übernimmt keine Kopplungen und kein Trainingsarchiv. Der alte Teststand bleibt erhalten.
- Der Manager bildet Großansichten als vereinfachte Messwertvorschau ab. Beim Kopieren wird die zugrunde liegende Kachelseite übertragen.
- Eine Messlücke stoppt die betroffene Stufenwiederholung. Nach kurzer Lücke wird dieselbe Stufe nicht sofort erneut angesagt. Der Systemcheck beurteilt die Konfiguration. Die tatsächliche Hörbarkeit am Zielgerät muss separat geprüft werden.

---

# Flight Assist 0.5.25 · 29.12.2026

- Die Geräteübergabe beobachtet Statusmeldungen der Browser. Ein pausierter Hintergrundtab kann wie ein Ausfall wirken. Die Ersatzanzeige benötigt Livewerte und einen Windows-Desktop, der Überlagerungen zulässt. Lokale Monitorfenster sind keine Auslöser.
- Die Schiffsgrafik ist ein Schema. Die Zielzone bezieht sich nur auf die Vertikalgeschwindigkeit. Es gibt keine Geländevorhersage, keine Hindernisprüfung und keine Steuerbefehle. Sinkziel am Display und Ziele des Flugtrainers sind getrennt.
- Der Systemcheck prüft Verfügbarkeit und Konfiguration. Hörbarkeit und tatsächliche Lautstärke lassen sich nur am Gerät prüfen. Ähnlich benannte Audioausgänge können in Windows schwer unterscheidbar sein. Unterschiedliche Audiogeräte können leicht versetzt spielen. Der Simulator demonstriert die Prioritätsfolge und bildet keinen vollständigen Liveflug nach.
- Die Taste wird im Spielvordergrund abgefragt. Für die Marke eine freie Taste verwenden. Die Spielbelegung bleibt erhalten. Bei pausiertem Verlauf zuerst Live wählen. Ein Marker bleibt höchstens im aktuellen Zehn-Minuten-Verlauf.
- Das optionale Trainingsarchiv enthält maximal 2.000 vollständige Landungen insgesamt. Auswertungen beziehen sich auf das Modell, nicht auf ein bestimmtes Schiffsexemplar. Zur Trendberechnung werden zehn Landungen und ein Ausgangsmittel von mindestens 0,01 m/s benötigt. Deaktivieren lässt das Archiv bestehen. Die getrennte Löschfunktion entfernt Archiv und Sicherung.
- Echte Windows-Ausgabe, Eingabegeräte, Monitorübergabe, WebView2, Liveflug, mobile Browser, Installer und Updates sind noch praktisch zu prüfen.

---

# Flight Assist 0.5.24 · 29.12.2026

- Nur erreichbare Browser mit der neuen Oberfläche können die Pausenmeldung empfangen. Bereits getrennte oder vom Betriebssystem angehaltene Geräte können weiter Wiederverbindungsversuche durchführen. Nach einem Versionswechsel die Seite neu laden. Bei geänderter Adresse oder neuem Testprofil erneut koppeln.
- Für die Wiedergabe fehlen in Datenlücken Zwischenwerte. Die letzte vorhandene Probe bleibt bis zum nächsten Zeitpunkt sichtbar. „Unvollständig“ ist keine Qualitätsnote.
- Profilgrößen sind begrenzt. Bei einer Warnung über die Größe die Zahl der Seiten oder Schiffszuordnungen reduzieren. Der letzte gültige Speicherstand bleibt erhalten.
- Native Fensterschalter, WebView2, NAudio, reale Geräte, Liveflug und Installer benötigen weiterhin einen Windows-Praxistest. Die früher dokumentierten Grenzen bleiben gültig.

---

# Flight Assist 0.5.23 · 29.12.2026

Die Windows-Oberfläche, WebView2, NAudio, physische Geräte, der Installer, Firewall und Liveflug sind noch nicht praktisch abgenommen. Die letzten Windows-Builds wurden unter Linux kompiliert. Die Hörprobe prüft das erzeugte Signal im Browser. Sie ersetzt die Prüfung des Windows-Mischers und der tatsächlich gewählten Stimme nicht.

- Neue Testprofile starten ohne Zusatzanzeigen. Alte reguläre Displaykonfigurationen bleiben beim Update aktiv, bis der Schalter gelöst wird. Während der Abschaltung melden geöffnete Browser offline und versuchen weiterhin, den PC wieder zu erreichen. Diese Browserseiten bei Bedarf schließen.
- Die Manageransicht ist eine vereinfachte Vorschau mit lokalen Werten. Browsermaße sind CSS-Pixel. Der Kontostand wird dort ausgeblendet. Die Seitenkopie überträgt Instrumente der sichtbaren Seite, keine Finanzrechte und keine komplette Gerätekonfiguration. Pro Browserprofil einen aktiven Tab verwenden.
- Bei einer Unterbrechung im Moment der Übernahme den gespeicherten Stand am Gerät prüfen. Beim Wechsel der Testkopie vorher Browserprofil exportieren und Geräte neu koppeln.
- Gefahrenstufen sind zusätzliche Auslöser. Bereits aktivierte ähnliche Meldungen können parallel ausgelöst werden. Wiederholung bei anhaltender Gefahr ist auf überprüfbare Zustände begrenzt. Eigene Aufnahmen für Warnsignale dauern maximal drei Sekunden. Das JSON-Profil enthält die importierten Signale und kann Namen eigener Regeln enthalten.
- Aufzeichnung und Speicherung der letzten Zusammenfassung sind standardmäßig aktiv. Rohdaten verbleiben im Arbeitsspeicher. Eine pausierte Ansicht hält den gewählten Ausschnitt bis zum Seitenwechsel oder zur Rückkehr zu Live fest. Das Abschalten der Speicherung entfernt keinen früheren Bericht. Die Löschfunktion entfernt Bericht und Sicherung. Finanzsummen und gesprochene Landebewertung sind standardmäßig aus.
- Die Bewertung ist eine Orientierung anhand der letzten Messwerte. Fehlende oder alte Werte ergeben keine vollständige Bewertung. Ein Modellvergleich unterscheidet keine einzelnen Exemplare. Der Bericht zählt bestätigte Starts und keine bereits laufenden Sprünge bei Verbindungsbeginn.

---

# Flight Assist 0.5.22 · 29.12.2026

Die native Windows-Anwendung, WebView2, das Audiosystem, die tatsächliche Firewall und ein Flug mit iOS oder Android sind noch nicht praktisch abgenommen. Ein Verbindungsverlust unmittelbar nach dem Schreiben kann die Bestätigung verhindern. In diesem Fall den gespeicherten Stand am Gerät prüfen. Beim Beenden der gesamten Anwendung kann diese Wartezeit entfallen.

Eine Ersetzung beim Koppeln setzt ein gültiges Cookie derselben Adresse im selben Browserprofil voraus. Nach Löschung, Browserwechsel oder IP-Wechsel alte Einträge am PC separat widerrufen. Maximal 16 Geräte. Bei voller Liste zuerst einen Eintrag entfernen. Für die Live-Vorschau nur einen aktiven Tab pro Browserprofil verwenden.

Die Testkopie importiert beim ersten Start ausgewählte Einstellungen mit Vorrang der regulären Installation. Externe persönliche Sprachdateien mit absoluten Pfaden bleiben Verweise. Unlesbare oder fehlende Aufnahmen müssen am PC geprüft werden. Keine automatische Übernahme von Passphrasen, Finanzbuch oder Netzfreigaben.

---

# Flight Assist 0.5.21 · 29.12.2026

Die reale Bedienung mit Windows, WebView2, Touch, Safari und Android-Browsern sowie ein Liveflug sind noch nicht abgenommen. Der PC-Designer setzt die WebView2 Runtime und eine gekoppelte, aktive Browserseite der neuen Version voraus. Bei Problemen die Seite neu laden. Nur einen aktiven Tab pro Browserprofil für den Entwurf verwenden. Der PC-Editor passt sich seinem Fenster an. Das tatsächliche Raster ist am Zielgerät zu sehen. Bei Gerätewechsel oder Drehung den Entwurf für aktualisierte Größenangaben neu öffnen.

Beim Abbruch vor dem Speichern bleibt das vorhandene Profil erhalten. Geht die Antwort beim Speichern verloren, kann die Speicherung bereits erfolgt sein. In diesem Fall Profil am Mobilgerät prüfen. Die Anzeige bleibt ohne gesonderte Freigabe für Finanzwerte gesperrt, soweit diese Werte betroffen sind.

Browser können das Wachhalten ablehnen oder beenden. Im Hintergrund ist keine dauerhafte Aktualisierung garantiert. Die Helligkeit ändert nur die Darstellung. Radarhöhe misst keine Bodenfreiheit der Fahrwerksbeine. Die Landeskalen enden bei 100 m beziehungsweise ±10 m/s. Die Diagnose beschreibt die Verbindung vom Display zum PC und ersetzt keine Prüfung des Spielsignals.

---

# Flight Assist 0.5.20 · 29.12.2026

Der Teststand wurde unter Linux gebaut. Echte WPF-Bedienung, WebView2, unterschiedliche Monitore, iPhone, Tablet, Liveflug, Audiowiedergabe, Installer und Aktualisierung sind nicht abgenommen. Die integrierte Anleitung ist deutsch. Die technische Identität der Desktopinstallation und alte Dateipfade bleiben für Updates und vorhandene Daten erhalten. Alte Zertifikate behalten ihren ursprünglichen Namen bis zur Erneuerung. Wer beim Versionswechsel ein anderes lokales Zertifikat erhält, muss dessen Identität erneut prüfen.

Die Testkopie hat eigene Freigaben. Vor dem Wechsel Displayprofile exportieren. Bei einer defekten lokalen Profilkopie arbeitet die Anzeige mit temporären Vorgaben, bis ein gültiges JSON importiert wurde. Bei einem beschädigten Geräteverzeichnis bleiben lokale Fenster verwendbar. Die Netzwerkfreigabe bleibt gesperrt. Keine automatische Rücksicherung widerrufener Zugänge. Browser können im Hintergrund pausieren. Dies ist kein Schutz gegen die automatische Gerätesperre.

---

# CLIN Flight Assist 0.5.19 · 29.12.2026

- Der Windows-Desktop, reale WebView2-Laufzeit, unterschiedliche DPI-Einstellungen, tatsächliche Firewall und echte iOS- oder Android-Geräte sind hier nicht abgenommen. Die neue Anzeige ist deutschsprachig.
- Die Heimnetzfunktion setzt eine erreichbare private IPv4-Adresse und freien TCP-Port 2943 voraus. Sie ist zunächst deaktiviert. Gastnetz-Isolation und Firewall-Regeln können Verbindungen verhindern. Der lokal erzeugte HTTPS-Ausweis kann eine Browserwarnung auslösen. Adresse und SHA-256-Fingerabdruck vor dem Koppeln prüfen. Bei unklarer Identität nicht fortfahren. Ohne vertrauenswürdige Verbindung ist nur die lokale Monitoranzeige sinnvoll.
- Automatische Wiederverbindung gilt für denselben erreichbaren Dienst mit gültigem Gerätezugang. Eine geänderte IP, neue Browserumgebung, ein entfernter Zugang, gelöschte Cookies oder ein abgelaufener Zugang können eine neue Kopplung verlangen. Mobile Browser können Hintergrundseiten pausieren. Die Anzeige verhindert keine Gerätesperre. Browser-Vollbild hängt vom Gerät ab.
- Die Geräteoberfläche speichert die Anordnung pro Browserprofil und Adresse. Tabs mit demselben Browserprofil sind keine unabhängigen Geräte. Der Server verwaltet bis zu 16 Zugänge. Die Monitorzuordnung richtet sich nach Windows-Anzeigenamen. Beim Umstecken die Auswahl prüfen. Gleiche Schiffsmodelle teilen die Modellzuordnung eines Displays.
- Die angezeigten Werte folgen der SDK-Verfügbarkeit. Keine erfundenen Salvage-Erträge oder Mining-Prozentwerte. Die Seiten nutzen verfügbare Flug- und Systemdaten. ETA und Entfernung setzen die bisherige Quantum-Auswertung voraus. Die Skalen der Rundinstrumente sind Anzeigebereiche, keine schiffsspezifischen Grenzwerte. Feste Zahlen bleiben auch bei voller Skala ablesbar.
- Die frühen Teststände zu Stimmen und automatischer Begrüßung behalten ihre dokumentierten Grenzen. Keine neue Windows- oder Ingame-Abnahme durch die Browsertests.

---

# CLIN Flight Assist 0.5.18 · 29.12.2026

Das erkannte Modell kann von einem selbst vergebenen Schiffsnamen abweichen. Bei fehlender eindeutiger Modellangabe oder manueller Meldung zu Fuß entfällt der Modellname. Ohne aktiven Sitz ist die Asgard nur ein Beispiel für die Vorschau. Die Sitzhistorie bleibt je Schiffsklasse getrennt.

Piper hat vorbereitete Lautschrift für den Rufnamen Entrophie und die im lokalen Katalog gelisteten Modelle sowie M80. Für zusätzliche Eigennamen ist eSpeak NG erforderlich. Ohne dieses Programm werden unbekannte Namen bei Piper ausgelassen. Lokale Windows-Stimmen können freie Texte direkt sprechen. Einzelne Abkürzungen oder Namen können je nach Stimme anders klingen. Ein blockierter oder ausgelasteter Audiokanal und Warnungen können eine Begrüßung verdrängen. Keine Live-Abnahme unter Windows.

---

# CLIN Flight Assist 0.5.17 · 29.12.2026

Das Verlassen des Sitzes reicht für die Zeitmessung. Auch fünf Minuten im Frachtraum können daher eine Rückkehransage auslösen. Eine abgeschlossene Quest wird daraus nicht abgeleitet. Unterschiedliche Exemplare derselben Klasse teilen sich den Sitzverlauf. Ein erfasstes Hauptmenü oder ein CLIN-Neustart beendet diesen Verlauf. Bei verpasstem Hauptmenü kann der Verlauf über die Sitzung hinaus erhalten bleiben.

Die manuelle Meldung kennt zu Fuß keine Schiffsklasse. Nach dem ersten bestätigten Pilotensitz kann sie deshalb nur noch eine Rückkehr melden. Die nächste automatische Ansage entfällt. Bei einer belegten Tastenkombination bleibt die Sitzautomatik verfügbar. Während Simulation, bei Datenlücken oder im Minimalprofil ist keine Live-Ansage zu erwarten. Der erste Besuch zählt auch bei deaktivierter Sprache oder unterdrückter Wiedergabe. Die Vorschau verändert den Verlauf nicht.

Der Rufname liegt lokal in greetings-v1.json. Für freie Namen benötigt Piper eSpeak NG. Ohne eSpeak NG bleibt es bei Commander. Bei aktivem Privatsphärenmodus wird die personalisierte Live-Erstansage unterdrückt. Die Testkopie enthält keine Piper-Modelle. Windows- und Ingame-Abnahme offen.

---

# CLIN Flight Assist 0.5.16 · 29.12.2026

Die Aegis-Aufnahmen liegen auf Englisch vor. Sie gelten bei aktivierter Option für alle Hersteller. Aus dem Namen eines Schiffs wird keine Stimme abgeleitet. Vier weitere Clips blieben ohne Zuordnung, weil ein gleichwertiger Auslöser nicht belegt war. Importierte Dateien werden lokal gespeichert. Das normale Quellarchiv enthält keine Aegis-Aufnahmen. Die männlichen Hangarclips wurden mit Piper erzeugt. Eine eindeutig passende Originalaufnahme fehlt.

Die bisherige deutsche Game.log-Signatur bleibt Voraussetzung. Englische Logzeilen und andere Freigaben sind nicht neu validiert. Beim ersten Start brauchen neue Modelle Zeit für die Vorbereitung. Bei fehlendem eSpeak NG ist beliebiger Freitext eingeschränkt. Die Ursache des früher gemeldeten Ausfalls bei 15 Prozent auf dem Nutzer-PC ist nicht endgültig nachgewiesen. Keine Abnahme von Windows-Audio, GUI, Installer oder Liveflug. Die Testkopie ist kein vollständiger Klon aller lokalen Dateien und enthält keine installierten Piper-Modelle.

---

# CLIN Flight Assist 0.5.15 · 21.12.2026

Freitext außerhalb des Aussprachekatalogs benötigt je nach Konfiguration eSpeak NG oder eine zugelassene Windows-Stimme. Die exakte Ursache der stummen 15-%-Ansage am Nutzer-PC ist offen. Der Höhen-Testflug simuliert keinen Boost. ▶ prüft die jeweilige Zeile. Eigene Töne liegen lokal in BoostTones und reisen bei einem reinen Einstellungsexport nicht mit. Fehlende Töne werden durch einen Einzelton ersetzt. Alte bewusst gewählte Werte identisch zum Hover-Standard sind beim ersten Laden nicht unterscheidbar.

---

# CLIN Flight Assist 0.5.14 · 21.12.2026

Die alte Datei unterscheidet bei 1 m nicht zwischen Standard und bewusster Wahl. Beim ersten Laden wird 1 m auf 2 m gesetzt, falls der Bereich es erlaubt. Danach kann 1 m wieder gewählt werden. Kein Windows- oder Ingame-Test der Oberfläche. Die Anzeige allein sagt nichts über Bodenabstände an Bug, Heck oder Rampe aus.

---

# CLIN Flight Assist 0.5.13 · 21.12.2026

Ein Radarwert erlaubt keine getrennten Aussagen zu Bug, Heck, Rampe, Querneigung oder Hang. Geänderte Fahrwerksstellung kann die Referenz verfälschen. Nichtpositive Radarwerte blenden die Live-Anzeige aus. Kein Test der Oberfläche, Sprachausgabe oder Installation unter Windows. Keine Aussage über die Messgenauigkeit bei 1 m.

---

# CLIN Flight Assist 0.5.12 · 21.12.2026

Windows-Anzeige, Fokusverhalten, mehrere DPI-Stufen und echter Updatewechsel noch offen. Exklusives Vollbild kann die Anzeige verdecken. Spieloption bezieht sich auf Star Citizen im Vordergrund. Erinnerungen benötigen laufendes CLIN und Verbindung zum offiziellen Release. Fehler nach Übergabe bleiben beim separaten Helfer. Auto Deploy setzt sauberen main voraus. Nach Abbruch Git-Status kontrollieren, keine automatische Wiederaufnahme.

---

# CLIN Flight Assist 0.5.11 · 20.12.2026

Der Startfehler im bisherigen Code ist belegt. Ein Fehlerprotokoll des konkreten Absturzes liegt nicht vor. Bis einschließlich 0.5.10 manuell aktualisieren. Windows-Helfer, Installation und Neustart noch praktisch prüfen. Alte Versuchsordner können Speicher belegen. Für erneute Versuche sind Release und Prüfsumme weiterhin online erforderlich. Update.log kann lokale Pfade enthalten.

---

# CLIN Flight Assist 0.5.10 · Desktop T1 · 20.12.2026

Die Auswertung erfolgt bei aktiver Spieltelemetrie ungefähr fünfmal pro Sekunde, zusätzlich bei bestätigten Geldbewegungen. Kurze Zwischenzustände können fehlen. Datenlücken und Schiffswechsel setzen die Regelzustände zurück. Ein Profil kann je Regel eine flache UND- oder ODER-Gruppe enthalten. Rohfelder sind technische SDK-Namen, deren Verfügbarkeit vom Zustand abhängt. Livewerte zeigen eine Momentaufnahme. Privatmodus pausiert eigene Regeln. Globale Stummschaltung, Minimalprofil, Audioauslastung, Beenden oder Wechsel der Sitzung können Ausgaben verhindern. Windows kann Benachrichtigungen bündeln. Piper-Freitext benötigt ggf. eSpeak NG. Für einen gewählten Modellnamen muss die Stimme lokal installiert sein.

Kein praktischer WPF-, Audio-, Inno-Setup- oder Updatertest. Keine Freigabe für eine Veröffentlichung. Raffinerieerkennung und künstlicher Horizont bleiben blockiert.

---

# CLIN Flight Assist 0.5.9 · Desktop T1 · 20.12.2026

Lokaler Entwicklungsstand auf Grundlage des vorliegenden Quellpakets 0.5.8 Desktop T1. Frühere Abschnitte dokumentieren die Historie. Kein Tag und keine Veröffentlichung von 0.5.9. Der Git-Arbeitsbaum von main einschließlich DEPLOY.cmd und GitHub Actions lag hier nicht vor.


## Grenzen und Wiederherstellung

Die Installation nutzt den registrierten Benutzerordner oder %LOCALAPPDATA%\Programs\CLIN Flight Assist. Bei Start aus einem entpackten App-Ordner bleibt dieser Ordner auf der bisherigen Version. Nach dem Update die installierte Anwendung benutzen. Bei Fehlern gibt es keine automatische Rücksicherung über neuere Daten.

Unter %LOCALAPPDATA%\CLIN\UpdateBackups liegen pro Versuch ein eigener Ordner mit App, ggf. Installation, Profil und Setup.log. Bei Abbruch können unvollständige Kopien verbleiben. Genügend Speicher für Anwendung, Profil, Sprachmodelle und Installer einplanen. Sicherungen können persönliche Daten enthalten und bleiben lokal. Bei Verknüpfungen im Sicherungsbaum bricht die Sicherung ab. Setup startet erst nach vollständiger Profilsicherung.

Zur Wiederherstellung CLIN im Tray beenden. Vorhandenes Profil zuerst separat sichern. Die vorherige Anwendung lässt sich aus App\CLIN.FlightAssist.exe starten. Nur falls das Profil beschädigt wurde, den Ordner %LOCALAPPDATA%\CLIN\FlightAssist umbenennen und die vollständige Sicherung Profil an dessen Stelle kopieren. Für die Wiederherstellung der Installationsregistrierung ggf. das vorherige Setup verwenden.

## Offene Abnahme unter Windows

1. Lokalen Versionsstand und Git-Diff kontrollieren. BUILD_WINDOWS.cmd und BUILD_INSTALLER.cmd ausführen. Bestehende Deployment-Dateien erhalten.
2. Version prüfen, wenn lokal neuer, gleich und bei noch fehlender Prüfsumme. Die Testprofil-Variante blockiert Installationen. Für die Installationsprüfung eine reguläre Installation in einer separaten Windows-Testumgebung verwenden.
3. Bei einem tatsächlich neueren stabilen Release den Download abbrechen und neu starten. Ziel, Backup, Beenden, Setup.log, Neustart und Bestätigung prüfen. Vorher und nachher HUDs, Finanzbuch, Timer, Stimmen, Hotkeys und Schiffsprofile vergleichen.
4. Eine alte 0.5.8 erhält den neuen Ablauf erst durch einmaliges Einspielen von 0.5.9. Keine ungefragte Veröffentlichung. Die bestehende Sperre für SDK-Aktionsketten bleibt bestehen. Automatische Raffinerieerkennung weiterhin blockiert.

---

# CLIN Flight Assist 0.5.8 · Desktop T1 · 20.12.2026

Lokaler Teststand auf Grundlage von 0.5.7 Desktop T2.3. Dieser Eintrag hat Vorrang vor den historischen Abschnitten. Keine Veröffentlichung oder Windows-Abnahme. Alle übrigen angenommenen Aufgaben bleiben gültig.

## Schnittstellen und Blockaden

Die bestehende SDK-Beobachtung vergleicht bestätigte Kontostände. Der erste Wert dient als Basis. Differenzen sind Nettobewegungen, bei mehreren Buchungen zwischen zwei Messungen fehlen die Einzelbeträge. Ursache und Material werden nicht geraten. Keine Änderung der Buchführung oder der Protobuf-Definitionen. Automatische SDK-Aktionsketten bleiben gesperrt.

**Blockiert** bleibt die automatische Raffinerieerkennung. In Game(2).log mit 26.416 Zeilen liefern die untersuchten Treffer unter anderem Objekte, NPCs und zwei Shopantworten in Levski. Kein belastbarer Datensatz mit Auftragsstart, Material, Menge, Kosten und Dauer. Kein verifiziertes Auftragsfeld im vorliegenden SDK. Ein Ladenkauf startet nie einen Timer. Unter Widgets → Raffinerie einen Titel und die verbleibenden Minuten eingeben. 42 Stunden entsprechen 2520 Minuten. Mehrere manuelle Timer bleiben möglich.
## Prüfungen

444 bestandene Prüfungen einschließlich zweier lokaler JSONL-Replays und Game(1).log. 440 davon laufen auch ohne externe Dateien. 35 neue Prüfungen zu Betragsansagen, Filtern, Importvalidierung, Migration, Sichtbarkeit und Profilen. Game(2).log wurde separat untersucht. Private Logs und Replays sind nicht im Paket enthalten. Nachweise liegen als 058-T1-*.txt vor.

Roslyn mit .NET 8 unter Linux hat den C#-Code mit und ohne CLIN_DESKTOP_TRIAL kompiliert. Vorhandene generierte WPF- und Protobuf-Dateien sowie WPF-Ressourcen aus 0.5.7 wurden weiterverwendet. CS1701-Verweiswarnungen bei Google.Protobuf. XML-Struktur der XAML- und Projektdateien geprüft. Kein neuer Windows-Publish, kein Installerlauf, kein Hörtest und keine praktische UI-Abnahme.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.3 · 20.12.2026

Unveröffentlichter Teststand auf Desktop T2.2. Diese Angaben haben Vorrang vor früheren Statusmeldungen. Alle übrigen angenommenen Aufgaben bleiben gültig.

## Offene Nachweise und Grenzen

- Kein Windows-Desktop, kein Spiel, keine ONNX-Stimmen und kein Audiogerät in dieser Umgebung. Fensterrahmen, Ziehen auf gemischten DPI-Stufen, Registrieren globaler Tasten, Aktivierung und Klang, Stopp der Testreihe, Sauerstoff im Hangar, Finanzansagen, Game.log-Wechsel und Schiffsautomatik praktisch prüfen. Kein neuer Schwellenwert für Sauerstoff. In T2.2 abgenommene Bedienpfade aus T2.1 weiter schützen.
- W02 bleibt blockiert. W34 zeigt den gestarteten Sprachtext ohne Bestätigung durch das Gerät. Die Tonhöhenregelung beeinflusst weiterhin die Dauer. Noch keine neuen Synthese-Engines, kein Modelltraining und keine lokale Mikrofonsteuerung. Vollständiger Lizenznachweis und akustische Abnahme je Modell offen.
- Testprofil DesktopT23, getrennte App. DEPLOY.cmd und .github/workflows fehlen in der Ausgangskopie. Im Hauptrepository beibehalten. Keine Änderung von Installer, Buildskripten oder Release. Kein Git-Abgleich mit main.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.2 · 20.12.2026

Unveröffentlichte Testkopie auf T2.1. Dieser Abschnitt und die Ergänzung T2.1 haben Vorrang vor früheren Angaben.

## Grenzen und Bestandsschutz

- Windows-Interaktion, Bildschirmskalierung, Globaltasten bei laufendem Spiel, Tray, Audiogeräte, MP3 und echte Stimmen ausstehend. Die Fensterkorrektur ist noch nicht praktisch abgenommen. Sauerstoffwarnung im Hangar, Finanzansagen und Game.log-Rotation mit echten Situationen erneut prüfen. Bestehende Sauerstofflogik unverändert.
- Klangbibliothek speichert VoiceStudio-Parameter. Modellwahl, Sprache und separate Programmeinstellungen sind noch nicht Teil eines Gesamtprofils. Tonhöhe über Wiedergaberate beeinflusst die Dauer. Noch kein unabhängiger Equalizer, Modelltraining oder lokale Spracherkennung. Neue Stimmen und weitere Sprachsysteme einschließlich deutscher Alternativen erst nach Lizenz- und Modellprüfung. Keine Freigabe fremder Originalstimmen.
- Ergänzung T2.1 und offene T2-Punkte bleiben gültig. HUD-Automatik je Schiff, frei benannte vollständige Layoutgruppen, mehrere gleichzeitige Aufträge je Timerart und zusätzliche Ereignisregeln bleiben in Entwicklung. Kein künstlicher Horizont aus Steuereingaben. SDK-Aktionsketten bleiben gesperrt.
- DEPLOY.cmd und .github/workflows fehlen in der gelieferten Quellkopie. Im Hauptrepository erhalten. Keine Git-Synchronisierung, kein Push oder Release. Testprofil DesktopT22 getrennt. Test-DLL mit CLIN_DESKTOP_TRIAL kompiliert. Regulärer Build ohne Symbol nutzt das normale Profil.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.1 · 20.12.2026

Keine Originalaufnahmen im Arbeitsstand. Benutzungsrechte für die lokale Zuordnung separat prüfen. Die getestete WAV-Konvertierung belegt keine Kompatibilität mit jedem Format. Keine automatische Profilauswertung, keine Modell- oder Stimmenextraktion. Nur statische, explizit verknüpfte Ereignisse verwenden Clips. Bei fehlender Datei gilt die bestehende Sprachlogik. Das Befehlsmodul ist standardmäßig aus und unterscheidet bei Aktivierung keine Prozesse desselben Windows-Benutzers. Im Spiel weiter keine Freigabe. Frühere offene Punkte bleiben bestehen.

---

# CLIN Flight Assist 0.5.7 · Desktop T2 · Fehlerkorrekturen 1 · 20.12.2026

Die Windows-Fensterinteraktion, Monitorwechsel, Klickdurchleitung über dem Spiel, Audio mit realen Modellen, Skriptstart und Langzeitbetrieb sind offen. Im automatischen Suchmodus wird bei mehreren Zweigen die jüngste gefundene Datei gewählt und weiter überwacht. Ein fest gewählter fehlender Pfad wartet auf Wiederkehr. Beim Wechsel des Installationsorts neu wählen oder das Feld leeren. Für das Fenster „Nur im Spiel“ beim Platzieren den Bearbeitungsmodus nutzen.

Die historischen offenen Punkte gelten weiter, insbesondere Sauerstoff im Hangar ohne passendes Replay, Synthesizerfehler ohne Modell-ID, Finanzansagen, Touchdown, lange Verläufe und parallele Starts. Automatische Tests sind keine Benutzerabnahme.

---

# 0.5.7 Voice · Desktop T1 · 20.12.2026

Die zwei Replays enthalten durchgehend Sauerstoff 1 von 1. Der gemeldete Hangarfall ist nicht reproduziert. Ein abrupter Sprung aus über 50 % auf höchstens 25 % in atembarer Umgebung oder auf null braucht einen zweiten gültigen Messpunkt binnen zwei Sekunden. Das kann die Meldung um ein Messintervall verzögern. Persistente falsche Werte können weiterhin auslösen. Keine ortsabhängige Stummschaltung.

Der konkret gemeldete Synthesizerfehler ist ohne das betroffene Modell und dessen Fehlermeldung offen. Keine ONNX-Modelle im Arbeitsstand. Download, Audio, persönliche Vorlagen und Touchdown-Hörtest offen. Bei deaktiviertem Ersatz kann Piper-Freitext ohne eSpeak NG stumm bleiben. Dynamische Zahlenausgabe außerhalb von Kontostand, Zeit und vorhandenen Höhen-/Boost-Vorlagen ist noch unvollständig.

Die neue Oberfläche ist ein Zwischenstand. Freies Raster per Drag-and-drop, vollständige visuelle Angleichung, Übersetzungen, Verlaufslücken bei Langzeitdarstellung, Verbrauchsableitung und Instrumentenvollbild bleiben zu prüfen bzw. auszubauen. Reihenfolge über Pfeile, Fenster über Titelleiste. Sitzungsverlauf im RAM auf 172800 Punkte beschränkt. Keine bestätigte Fluglage. SDK- und Overlay-Kompatibilität, DPI, Windows-Klickdurchleitung und konkurrierende Starts offen. Kein frischer Paketrestore, MSBuild-Publish oder Installerlauf.

---

# 0.5.7 · 19.12.2026

Windows-Oberfläche, Gerät, Audio und Modell-Downloads sind nicht praktisch geprüft. Kein Zugang zu einer freigegebenen RSI-Stimme. Eigener Piper-Freitext benötigt eSpeak NG oder Lautschrift. Bei kritischen Warnungen kann die Windows-Ersatzstimme einspringen. Tonhöhenänderung beeinflusst das Tempo. Ein explizit gespeicherter stummer Hauptschalter bleibt aus. Bei fehlendem oder verspätetem Messwert, abgebrochenem Sprung oder Stimmenkonflikt kann die Dauer entfallen.

---

# 0.5.6 · 19.12.2026

Bereits angeheftete Verknüpfungen können eine frühere EXE öffnen oder ihr Symbol behalten. Zuerst die Version prüfen und bei Bedarf die richtige laufende Anwendung neu anheften.

---

# 0.5.5 · Grenzen

Kein Windows- oder Ingame-Lauf in dieser Umgebung. Der Saldo enthält keine Einzelbelege. Kurz aufeinanderfolgende Zahlungen können als Nettoänderung erscheinen. Datenlücken und Spielerwechsel setzen die Basis zurück. Frühere Zahlungen können nur über gespeicherte Aufnahmen oder manuelle Einträge ergänzt werden. Ein lokales Buch pro Windows-Benutzer, daher bei mehreren Spielkonten getrennte Exporte vorsehen. Keine parallelen CLIN-Instanzen verwenden.

Überlappende Importsätze werden anhand des Schlüssels und bei verschiedenen Quellen zusätzlich anhand der Kontostände innerhalb von 1,5 Sekunden verglichen. Bei alten Journaleinträgen liegt nur die Differenz vor. Dadurch sind Zuordnungen in Grenzfällen unsicher. JSON-Import ergänzt vorhandene IDs und überschreibt keine lokalen Korrekturen. Große Bücher können beim Speichern kurz die Oberfläche beanspruchen. Der Privatmodus blendet den Saldo aus, der Finanzreiter zeigt weiterhin die Historie. Ausgeschaltete Erweiterungen pausieren die automatische Buchführung. Frühere Hinweise zu Gerätebelegung und getrenntem Finanzjournal gelten für 0.5.4.

---

# Grenzen des Teststands

- Eine echte Kollision im langsamen Hangarflug kann durch den PROX-Filter akustisch ungemeldet bleiben. Die Quelle liefert keine Richtung. Rohwert im Telemetrie-Reiter beachten. Filter und einzelne Phasen sind abschaltbar. Ohne gültige Höhe gibt es keine verlässliche Zeit bis zum Bodenkontakt.
- Die Windows-Oberfläche, die beiden Joysticks, WAV, Sprachausgabe und Inno Setup wurden hier nicht ausgeführt. Neue Dialoge und Standardansagen sind deutsch. Das bestehende Sprachprofil bestimmt die Stimme. Manche dynamischen Texte benötigen eine Windows-Stimme.
- Tasten sind standardmäßig aus. WinMM-Gerätenummern sind keine stabilen Seriennummern. CLIN kann den Spielchat nicht sicher erkennen. Auch dort können aktivierte Kürzel die interne Liste bedienen. Es gehen keine Eingaben ins Spiel.
- Ohne bestätigte Landung oder gültige Höhe bleibt die Standard-Rampenaufforderung gesperrt. Einzelne Türen, Lichter und Rampen manuell prüfen. Bei deutschem ATC-Text erkennt der Leser nur die belegte Schreibweise. Er startet am Dateiende. Bei langen Unterbrechungen ist eine lückenlose Erfassung nicht garantiert.
- JSON-Journal und bisherige Finanzverwaltung bleiben getrennt. Bei sehr großen Journalen kann Speichern die Oberfläche kurz verzögern. Der Privatmodus blendet die Missions- und Saldoanzeige der Übersicht aus. Journal und Inspector sind eigene Datenansichten. Bei privater Nutzung diese nicht streamen.
- Der Test greift wie die bestehende Anwendung auf das Benutzerprofil zu. Die neue Konfiguration und das Journal haben eigene Dateien. Bei beschädigter Datei vorher eine Kopie sichern. Die Update-Sicherung umfasst JSON-Dateien, keine Sprachmodelle oder Anmeldedaten. Das Setup ist unsigniert.

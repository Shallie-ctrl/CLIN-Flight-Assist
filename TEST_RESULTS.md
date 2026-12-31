# Flight Assist 0.5.47 · 31.12.2026

Regulärer Windows-x64-Build unter Linux mit .NET 8 erfolgreich kompiliert. 1.998 erfolgreiche Prüfpunkte mit dotnet run --project tests -c Release --no-restore, darunter 15 neue Prüfungen in MonitorStartupTests. Geprüft wurden verspätete und fehlende Anzeigen, Altprofile, geänderte Identität und Hauptmonitorrolle, negative Koordinaten, Größenwechsel, Fenstergröße, explizite Hauptmonitorwahl und Abbruch. Programm- und Tray-Symbol im veröffentlichten Buildordner mit tools/DisplayCheck/icons.py überprüft.

Die Monitorprüfungen verwenden simulierte Daten. Ausstehend sind der reale Windows-Desktop mit WebView2, verschiedene DPI-Werte, Installer, Update und GitHub Actions. Die Ergebnisse älterer Versionen unten gehören zu deren jeweiligen Builds.

# Flight Assist 0.5.46 · 31.12.2026

## Lokale Regression

- .NET 8 Release unter Linux mit 1.983 erfolgreichen Prüfungen und zwei lokalen Log-Wiedergaben. Enthalten sind der anonymisierte Bildstreifen, helle und dunkle Hintergründe, eine versetzte Raute, zwei mögliche Ziele und fehlende Schrift. Der automatische Test verwendet nur die 80 × 12 Pixel um die obere Zeile. Die zweite Zeile ist künstlich.
- Vollbildvergleich über den echten .NET-Detektor mit dem privat bereitgestellten 1483 × 854 Bild. Bei sechs zeitversetzten Wiederholungen mit zehn Bildern pro Sekunde lieferte 0.5.45 keinen Treffer. 0.5.46 lieferte ab Bild drei vier Treffer, Mitte bei etwa (745, 488). Es handelt sich um ein wiederholtes Standbild. Kein Nachweis der Bewegung im Spiel.
- 17 erfolgreiche Vollbildprüfungen einschließlich Original, Verlust, zweitem Marker, seitlichem Versatz, zehn Skalierungen von 1024 bis 3840 Pixel Breite und drei Helligkeits- bzw. Kontrastvarianten. Reproduzierbar mit Python und Pillow nach Release-Build der Tests durch `python tools/DisplayCheck/compact_hangar.py <privates-Original.webp>`. Das Original bleibt außerhalb des Repositorys.
- Vergleich der grünen Testbeschriftungen mit 0.5.45 in sechs Bildschirmgrößen von 960 × 540 bis 3840 × 2160. Der erste Versuch übernahm nach drei leeren Bildern einen neuen Marker zu früh. Nach der Korrektur sind die vollständigen Ausgaben der beiden Versionen identisch. Drei fehlende Bilder erzwingen eine neue Bestätigung. Zusätzlich drei Größen blauer und sechs Größen deutscher Testbeschriftungen samt Ablenkungen.
- 338 erfolgreiche Browserprüfpunkte in 14 Gruppen mit Chromium und simulierten Daten. Keine echte Spielsteuerung. Die manuelle WebView2-Vorschau behält die bisherige Suche.
- Reguläre und separate Win64-Testfassung sowie die ausführbare Variante für den optionalen MSIX-Build kompiliert. Für den regulären und den Test-Build beide Symbolressourcen geprüft. Der Packaging-Schritt mit MakeAppx, die Signatur, Windows-Zustimmung, das tatsächliche Verhalten des Rahmens, der Installer und der Anflug beider Piloten auf PC und Tablet sind offen.

## Browsergruppen

- atlas · 8
- cockpit · 19
- commander · 7
- crew · 13
- crewlink · 32
- editor · 30
- energy · 11
- flightdeck · 31
- hangar · 22
- memory · 10
- network · 74
- pages · 24
- pips · 21
- tracking · 36

---

# Flight Assist 0.5.45 · 31.12.2026

## Lokale Prüfung unter Linux

- .NET 8 Release mit 1964 erfolgreichen Einzelprüfungen und zwei Log-Wiedergaben. Enthalten sind die Zuordnung aller 53 SDK-Befehle, Bestätigung, Gerätesitzung, alte Hangarprofile ohne Linienstärke, Grenzwerte und unveränderte Projektion.
- 14 Browser-Prüfgruppen mit 338 bestandenen Prüfpunkten. Zwei Browser über lokales HTTPS mit simulierten Telemetriewerten und abgefangener Eingabe. Im Testfall mit deaktiviertem Speed-Limit und Enabled=false wird der Einschaltbefehl nur beim freigegebenen Gerät angeboten. G-Safe bleibt gesperrt. Ports und Türen erhielten getrennte Befehle. Im Flugmodus wurde kein Scan ausgelöst. Die simulierte Modusrückmeldung erlaubte anschließend den manuellen Scan.
- Energie in acht Bildschirmgrößen von 320 × 568 bis 1475 × 915, zwei Anordnungen, versteckte Energie, Rückweg und Demo-Budget. MFD-Ausfall, unklare Einzelwerte, Modellauswahl, lokale Ziele, Geräteentzug und keine wiederholten Tastendrücke. Keine Spielverbindung.
- Die Linienstärke aller sieben Anflugrahmen wurde am Browser-Canvas mit 20 %, 35 % und 100 % überprüft. Die Distanz blieb gleich. Bestehende Trackerprüfungen und Hangar-Demo in vier Designs erfolgreich.
- Reguläres Windows-x64-Programm und getrennte Testfassung lokal erstellt. Prüfung der eingebetteten Anzeige, der Tracking-Seite und beider Icon-Ressourcen. Die Sitzungen in GitHub Actions, der Installer, Windows-Laufzeit, T80 und Star Citizen sind noch nicht abgenommen.

## Prüfpunkte pro Browsergruppe

- atlas · 8
- cockpit · 19
- commander · 7
- crew · 13
- crewlink · 32
- editor · 30
- energy · 11
- flightdeck · 31
- hangar · 22
- memory · 10
- network · 74
- pages · 24
- pips · 21
- tracking · 36

---

# Flight Assist 0.5.44 · 30.12.2026

## Lokale Prüfung · Ship Commander

- .NET 8 Release unter Linux. 1.924 Prüfungen erfolgreich. Darunter zwei echte TLS-Teilnehmer mit synthetischen Spielwerten, Netzwerknachrichten, Berechtigungen, veraltete Revisionen, ungültige Stationen, Doppelbelegung, Status, Profil, Evakuierung, Ansagetext, Kanalhinweis und Privatmodus. Zwei bestehende Log-Wiedergaben liefen durch.
- 13 Chromium-Prüfgruppen mit 316 PASS-Zeilen. Dazu gehören die bisherigen Ansichten, Designer, Crew, Kopplung und Wiederanmeldung, Netz, Pips, Hangar und Tracking sowie Atlas und Ship Commander. Echte lokale HTTPS-Verbindung mit zwei isolierten Testbrowsern. Ein zweites gekoppeltes Gerät sah die Zuweisung und konnte sie ohne Freigabe nicht ändern. Station auf der Galaxy, Rückmeldung, Modulwahl, Gefechtsprofil, Brand, Entwarnung, Sammelpunkt, Freigabeentzug, Schiffwechsel und einmaliges Öffnen geprüft.
- Alle 88 Varianten und 190 Decks in der Offline-Übung durchgeschaltet. Alle 3.878 Einträge und 513 Deckverbindungen auf gültige Indizes geprüft. 444 exemplarisch gefundene Wege auf einzelne Schritte und blockierte Ziele kontrolliert. Galaxy vom Piloten zum Hangar über Aufzug. Breiten 320, 390, 844, 1.024 und 1.280 ohne horizontales Überlaufen der Gesamtseite. Eingeklappte oder scrollbare Bereiche bleiben bedienbar.
- Unabhängige Prüfung der Zusammenhangskomponenten mit tools/DisplayCheck/connectivity.py. 114.589 von 149.869 ungeordneten Paaren mit verschiedenen Zielzellen sind im statischen Raster verbunden. Alle 88 Pläne besitzen erreichbare Paare. Das bestätigt keine Geometrie im laufenden Spiel.
- Selbständige Serverprogramme für Linux x64, Linux ARM64 und Windows x64 gebaut. Linux x64 über IPv4 und IPv6 auf Loopback ausgeführt. TLS-Identität, Leitung, neue Einladung, gespeichertes Profil nach Neustart und leerer aktiver Einsatz geprüft.
- Windows x64 regulär und Testfassung veröffentlicht im lokalen Build-Verzeichnis. Beide Icon-Dateien samt Größenstufen geprüft. Kein öffentlicher Release. Windows, Installer, ARM64-Laufzeit, T80, echte Spielwerte und Crew über zwei Internetanschlüsse sind offen. Keine Benutzerabnahme.

---

# Flight Assist 0.5.43 · 30.12.2026

**Implementiert und lokal geprüft. Die Abnahme mit Windows, T80 und Star Citizen steht aus.**

- 1.882 erfolgreiche .NET-Prüfungen im Release-Modus unter Linux. Darunter alle 253 eingebetteten Modellpakete, bekannte und unbekannte Kennungen, neue SDK-Einzelaktionen, Erhalt der Missionsdetails innerhalb einer Revision, Rücknahme, Privatmodus und Auftragswechsel.
- 301 erfolgreiche Prüfungen mit Chromium. Flight Deck 31, neue Rubriken 24, Netzwerk 68, gespeicherte Freigaben 10, Pips 20, Crew 13, Crew Link 32, Cockpit 19, Editor 30, Hangar 18 und Tracking 36. Das verwendete Fenster für den Tracking-Test hat synthetische Bilddaten. Eine Testabfrage prüft nun exakt die zuerst erkannte Zielmeldung, damit ein späteres Suchsignal die Prüfung bei hoher Auslastung nicht verfälscht.
- Zwei gekoppelte Browser am lokalen HTTPS-Testserver mit nachgebildetem Spiel. Modellabruf, Ablehnung nicht gekoppelter Nutzer und ungültiger Indizes, isolierte Missions- und Standortfreigabe, Rücknahme und getrennte Bedienrechte geprüft. Nach einem zeitweise ausbleibenden Tastendruck wurde die Sperre während einer offenen Abfrage ergänzt. Der Wiederholungstest verlief vollständig erfolgreich.
- Alle 254 Katalogeinträge aufgelöst. Mit dem Browserdecoder unter Node wurden 253 Geometrien mit zusammen 11.498.052 Dreiecken auf gültige Indizes und Dateiprüfsummen geprüft und im Softwarepfad tatsächlich gerendert. Keine leere Ansicht. Die zehn Geometrien der HTML-Demo wurden auch in Chromium dekodiert.
- Browsernavigation, Modellwechsel, Abstände in Nyx, Wechsel des Systems, Bedarf in Stück und SCU, Frachtdifferenz, manuelle Aufgaben und lokale Stationsplanung geprüft. Werkzeuge bei 1280 × 720, 920 × 526, 390 × 844 und 320 × 568 auf Überbreite geprüft. Weitere Sichtprüfung bei 1024 × 600.
- Lokale Game.log-Wiedergabe wie in 0.5.42. Asgard mit einer ersten Begrüßung und drei Rückkehrereignissen. Galaxy mit einer ersten Begrüßung.
- Win64-Ausgaben mit normalem Profil und eigenem Testprofil gebaut. Programm- und Schiffs-Tray-Symbole jeweils in acht Größen geprüft. Die Paketprüfung vergleicht den vollständig angewandten Binärpatch mit dem Quellordner und kontrolliert die eingebetteten Modellpakete und HTML-Dateien beider Ausgaben.
- Der Test umfasst keine Ausführung der Windows-Oberfläche, keine Messung der T80-Bildrate, keine echte Spielaktion und keine Prüfung des externen Mietservers. Kein Installerlauf und keine Veröffentlichung.

---

# Flight Assist 0.5.42 · 30.12.2026

**Implementiert und lokal geprüft. Die Abnahme auf den Zielgeräten ist noch offen.**

- 1.586 Prüfungen der .NET-Suite im Release-Modus unter Linux bestanden. 73 tragen die neue Kennzeichnung fd42. Sie umfassen alle 36 Einzelzuordnungen, erforderliche Bestätigungen, einen reduzierten Aktionskatalog, Feldgrenzen, fehlende Werte, Pilotensitz und getrennte Freigaben.
- 273 Browserprüfungen in Chromium bestanden. Davon 30 für Flight Deck, 65 für Netzwerk, 30 für Editor, 19 für Cockpit, 32 für Crew Link, 13 für Crew, 10 für gespeicherte Freigaben, 20 für Pips, 18 für Hangar und 36 für Tracking.
- Lokaler HTTPS-Test mit zwei getrennt gekoppelten Browsersitzungen und simulierter Spielseite. Nur ein Gerät durfte die Testaktion bestätigen. Standortfreigabe und Widerruf wirkten nur dort. Der Manager erkannte die neue Ansicht. Zur Prüfung der Wiederverbindung wurde der Testserver absichtlich gestoppt.
- Vier Designs bei 1920 × 1080, 1280 × 720, 1024 × 600, 920 × 526, 844 × 390, 768 × 1024, 390 × 844 und 320 × 568. Auf sehr schmalen Anzeigen reichte zunächst ein Schildwert über den Rand. Nach der Korrektur bestand der Test. Der Editor-Test berücksichtigt die zwölfte Grundseite und prüft weiterhin zwölf Kopien und 47 Instrumente.
- In der Offline-Demo wurden 3D-Drehung, Modellwechsel, eigener OBJ-Import, ungültige Indizes, Schildflächen, Ausfall der Telemetrie, Zustandswechsel und Navigation zu Energie und Crew geprüft. Keine externen Browseranfragen der Flight-Deck-Demo.
- Zwei deutsche Game.log-Dateien lokal nachgespielt. Vier Beitritte und drei Austritte für die Asgard ergaben eine Erstbegrüßung und drei Rückkehrereignisse. Ein Beitritt zur Galaxy ergab eine Erstbegrüßung.
- Win64-Ausgaben für das reguläre Profil und das separate Testprofil gebaut. Programm- und Schiffs-Tray-Symbole in je acht Größen geprüft. Beim Paketbau wird der Patch auf das unveränderte Quellarchiv 0.5.41 angewendet. Der Dateivergleich und die Prüfung der eingebetteten HTML-Dateien sind Voraussetzung für die Paketausgabe.
- Keine Laufzeitabnahme in Windows oder Star Citizen, auf dem T80 oder am Mietserver. Installer, GitHub Actions und Veröffentlichung wurden nicht ausgeführt.

---

# Flight Assist 0.5.41 · 30.12.2026

**Implementiert und lokal geprüft. Die Abnahme auf den Zielgeräten steht aus.**

- 1.507 erfolgreiche .NET-Prüfungen im Release-Modus unter Linux, darunter 55 mit Kennzeichnung crew. TLS-Beitritt mit geprüftem Host, Ablehnung unpassender Zertifikate, Ablauf von Einladungen und Anfragen, Berechtigungen, Sperren, Datenschutz, Rollen, Bereitschaft, Notrufe, Aufgaben und Kanalzuordnung.
- Im Ausfalltest lief zuerst nur der Hauptserver. Nach dessen Abschaltung startete der vorbereitete PC-Ersatz mit gespeicherter Identität, sieben Plätzen und Leitung. Ein abweichender Fingerabdruck wurde vor dem Lauschen abgewiesen. Lokaler Test mit echtem TCP und TLS. Keine Aussage über die Erreichbarkeit aus anderen Haushalten.
- Zwei deutsche Game.log-Dateien lokal nachgespielt. Vier Beitritte und drei Austritte für die Asgard ergaben eine Erstbegrüßung und drei Rückkehrereignisse. Ein Beitritt zur Galaxy ergab eine Erstbegrüßung. Die Protokolle liegen den Paketen nicht bei.
- 238 bestandene Browserprüfungen in Chromium. Crew Link 32, bisherige Crew 13, Geräte und Speicherung 10, Netzwerk 60, Energie 20, Cockpit 19, Editor 30, Hangar 18 und Verfolgung 36. Im Editor trat zunächst eine Zeitüberschreitung bei einer kurz sichtbaren Meldung auf. Der unveränderte Test bestand beim erneuten Lauf.
- Sieben neue Crew-Ereignisse jeweils mit den lokalen Piper-Stimmen Deutsch und Englisch erzeugt. 14 erfolgreiche Synthesen. Keine Hörabnahme in Windows.
- Reguläre und separate Win64-Testausgabe eigenständig erstellt. Programm- und Schiffs-Tray-Symbole geprüft. Server für Linux x64, Linux ARM64 und Windows x64 gebaut. Ubuntu-ZIP entpackt und auf Linux x64 mit installieren.sh --check geprüft. Native Serververbindung über IPv4, neue Leitungseinladung per SIGHUP, Neustart mit gespeichertem Zugang über IPv6 erfolgreich. Server-Skripte syntaktisch und Abbruch im Linux-Dialog geprüft. systemd-analyze verify in einer vorbereiteten Verzeichnisstruktur erfolgreich.
- Offen bleiben Windows-Oberfläche, der Windows-SSH-Assistent im echten Einsatz, Linux ARM64 zur Laufzeit, systemd-Installation beim Anbieter, WAN, Router und NAT-PMP, Android T80 und Livebetrieb in Star Citizen. Keine Änderung an Mietserver, Firewall, GitHub oder bestehenden Installationen.

---

# Flight Assist 0.5.40 · 30.12.2026

- 1.451 .NET-Prüfungen im Release-Modus unter Linux bestanden. Neue Fälle umfassen personalisierte Hörproben, Privatmodus, unbekannte Rufnamen, Sitzwechsel über Zwischenzustände, verspätete Modellkennung, Vermeidung doppelter Ansagen, Rückkehrgrenze, verworfene Logmeldungen und fehlende Vitalwerte.
- Zwei echte deutsche Game.log-Dateien mit fünf Minuten Rückkehrzeit lokal nachgespielt. Vier Beitritte und drei Austritte für die Asgard ergaben eine Erstbegrüßung und drei Rückkehrereignisse. Ein Beitritt zur Galaxy ergab eine Erstbegrüßung. Die Nachprüfung wertet Ereignisse mit ihren ursprünglichen Zeitstempeln aus. Sie prüft keine Lautsprecherwiedergabe. Die Protokolle liegen den Paketen nicht bei.
- Piper mit de_DE-thorsten-medium und en_US-hfc_female-medium. Je elf reguläre WAV-Dateien und vier Asgard-Begrüßungen (anonym, Entrophie, Benni und Ax-42) erzeugt und die Unterschiede der Audiodaten kontrolliert. Für die separate deutsche Hörprobe wurde die Hallfunktion aus der Anwendung verwendet. Sprachmodelle sind separat erhältlich.
- 206 Browserprüfungen in Chromium bestanden. Davon 13 für Crew, 10 für gespeicherte Freigaben, 60 für Netzwerk, 20 für Pips, 19 für Cockpit, 30 für den Designer, 18 für Hangar und 36 für Tracking. Crew mit simulierten Werten in sechs Fenstergrößen und vier Ansichtsmodi sowie bei fehlenden Werten und Verbindungsabbruch geprüft.
- Reguläre und portable Windows-x64-Ausgabe unter Linux erstellt. Programm- und Tray-Icon in je acht Größen, eingebettete HTML-Dateien und getrennte Datenpfade geprüft. Patch auf den unveränderten Quellstand 0.5.39 angewendet und die Dateien mit dem neuen Quellstand byteweise verglichen.
- Offen bleiben der praktische Test unter Windows mit WPF, der gewählten Stimme, dem echten Spiel und dem Android-T80, der Installer sowie die GitHub-Ausführung. Kein Upload zu GitHub und keine Freigabe als Release.

---

# Flight Assist 0.5.39 · 30.12.2026

- 1.396 .NET-Prüfungen im Release-Modus unter Linux bestanden. Einschließlich Datenübernahme aus 0.5.38, Start bei später IP, getrennte Steuerrechte, Schreibfehler, globaler Sperre, erneuter Kopplung und Widerruf. Beide lokalen TLS-Verbindungen mit Zertifikatsprüfung erfolgreich.
- Begrüßung mit Asgard und Entrophie im genauen deutschen Wortlaut, Rückkehrlogik, Hallverarbeitung, Hilfe und Sitzrollen geprüft. Die Audioausgabe wurde nicht mit einem realen Windows-Ausgabegerät abgehört.
- 193 bestandene Browserprüfungen in Chromium. Davon 10 in memory.py, 60 in network.py, 20 in pips.py, 19 in cockpit.py, 30 in editor.py, 18 in hangar.py und 36 in tracking.py. Der Testserver verwendet Loopback, ein temporäres Zertifikat und simulierte Telemetrie. Die mobile Emulation prüft Tablet und Handy mit zwei getrennten Browserprofilen.
- memory.py prüft die gespeicherte Kopplung nach Neuerstellung des Servers aus den JSON-Daten, eine neue Browsersitzung in Hochformat, Energie → Spiel, eine bewusste Pause, manuelle Verbindung, Widerruf und das Ausbleiben wiederholter Befehle. Die echten Windows-Tasten und SDK-Aktionen werden dabei nicht ausgelöst.
- Reguläre und separate portable Windows-x64-Ausgabe unter Linux gebaut und Programm- und Tray-Symbol in jeweils acht Größen geprüft. Eingebettete Anzeigen, neue Bedienhinweise und Profiltrennung geprüft. 12 lokale PowerShell-Szenarien der Deploymentprüfung sowie Versionsabgleich des Workflows und Installer-Quellprüfung bestanden.
- Ausstehend sind der echte Windows-Lauf einschließlich WPF und Inno Setup, ein Neustart des PCs, der Android-T80 mit echtem WLAN und die Freigabe im laufenden Spiel. Keine GitHub-Ausführung oder Veröffentlichung durch diesen Entwicklungsblock.

---

# Flight Assist 0.5.38 · 30.12.2026

- 1.349 .NET-Prüfungen im Release-Modus unter Linux bestanden. Darunter der erneute PFX-Import, Ablehnung einer reinen öffentlichen Zertifikatsdatei, unabhängige Schlüsselverwendung, zwei lokale HTTPS-Starts und der Zugriff ohne Kopplung. Beide Verbindungen verwendeten in diesem Test TLS 1.3.
- Das reguläre selbständige Windows-x64-Paket wurde unter Linux gebaut. Die eingebetteten HTML-Dateien, Versionszuordnung und beiden Icons wurden geprüft. Der Versionsschritt aus build.yml wurde mit einem simulierten Tag v0.5.38 unter PowerShell ausgeführt. Die Installerquelle enthält die Ordnerwahl und die passende Startdatei.
- tests/DeploymentGate.Tests.ps1 prüft die PowerShell-Abfrage aus DEPLOY.cmd mit simulierten Git- und GitHub-Antworten. Zwölf Fälle bestanden. Geprüft sind direkter Erfolg, Wartestatus, verzögerter Start, Fehler, Abbruch, falsche Commit-ID, falscher Branch, falsches Ereignis, geänderter Stand, CLI-Fehler, fehlende Läufe und eine simulierte Unterbrechung der Wartezeit. Keine echten Pushes oder Tags.
- Patch auf eine frische Kopie von 0.5.37 anwenden und die Dateien bytegenau mit dem Quellpaket vergleichen. Die Paketprüfung erfolgt vor Auslieferung.

Die konkrete Exportoperation aus 0.5.37 ist entfernt. Der frühere TLS-Abbruch aus 0.5.36 bleibt bis zum echten Windows-Lauf offen. Die lokale Prüfung verwendet Linux und PowerShell 7. Der Windows-Schlüsselspeicher, cmd.exe, das interaktive Setup und eine echte Veröffentlichung konnten hier nicht ausgeführt werden.

---

# Flight Assist 0.5.37 · 30.12.2026

1.344 .NET-Prüfungen unter Linux bestanden, einschließlich erneutem Import, Freigabe einer weiteren Kopie, Signaturprüfung beider Schlüssel und echtem HTTPS-Aufruf mit eigener Vertrauenskette. Reguläres Windows-x64-Paket mit .NET 8 erstellt. Version, Ordneroptionen und Updateparameter statisch geprüft. Der Windows-Runner, die Installer-Oberfläche und die Veröffentlichung sind noch offen.

Der GitHub-Lauf #34 für v0.5.36 endete in DisplayIdentityTests beim ersten lokalen HTTPS-Abruf mit einem unerwarteten Verbindungsende. Der Auslöser auf dem Server ist aus dem Clientprotokoll allein nicht feststellbar. Die neue Fassung trennt das temporäre Prüfen des Zertifikatspakets vom Serverschlüssel. Kestrel erhält eine eigene Kopie des Serverzertifikats mit Schlüssel. Windows lädt diese im Benutzerkontext. Die Zertifikatskette, Adressprüfung und Kopplung bleiben aktiv.

---

# Flight Assist 0.5.36 · 30.12.2026

## Lokale Prüfung von 0.5.36

- 1.341 erfolgreiche Prüfungen mit der .NET-Testanwendung im Release-Modus. Enthalten sind Profilkompatibilität, Fahrwerkswechsel, anhaltender Sinkflug, wiederholte Pakete, Abbruch, Signalverlust, Pilot und Schiff, Vorrang echter Peilungen und Aufsetztendenz. Die Zertifikatsprüfung umfasst HTTPS auf Loopback mit eigener Vertrauenskette und IP-Prüfung sowie einen binären Vergleich des öffentlichen Exports.
- Das Referenzvideo wurde mit 10 Bildern pro Sekunde in BGRA umgewandelt und durch den nativen Detektor beider Versionen geschickt. 0.5.35 lieferte in 155 von 640 Bildern eine Peilung, 0.5.36 in 174. Alle 155 bisherigen Zeitpunkte blieben erhalten. Die 19 zusätzlichen Ausschnitte wurden einzeln auf sichtbare SMALL- oder MEDIUM-HANGAR-Schrift geprüft. Die 640 Bilder enthalten auch Szenen ohne sichtbaren Hangar. Die Zahl ist keine Erkennungsquote für Live-Flüge.
- Bei halber Helligkeit wurden in der Vergleichsreihe alle drei bereitgestellten Cockpitbilder in 0.5.36 und keines davon in 0.5.35 erkannt. Für jede Bildgröße wurden vier Helligkeiten mit Verdeckung, erneuter Erfassung und konkurrierenden Treffern bei gleicher sowie unterschiedlicher Helligkeit geprüft. Alle zwölf Sequenzen bestanden. Zuvor beeinträchtigte der Rand eines anderen HUD-Elements den Vergleich bei zwei unterschiedlich hellen Markern. Ein kürzerer zulässiger Abstand zwischen Zeichen im zweiten Durchgang behebt den beobachteten Fehler.
- 17 deutsche und 19 blaue Markertests, sechs synthetische Monitorgrößen bis 3840 × 2160 und neun MFD-Prüfungen bestanden. Originalaufnahmen bleiben außerhalb des Quellarchivs.
- 183 Browserprüfungen in Chromium mit lokalem Testserver und Simulationen bestanden. Davon 19 Cockpit, 30 Editor, 18 Hangar, 60 Heimnetz, 20 Pip-Pad und 36 manuelle Verfolgung. Im ersten parallelen Durchlauf überschritt das Abwarten der Bestätigung für den Stromschalter das Zeitlimit. Der vollständige Wiederholungslauf bestand ohne gelockerte Bestätigung. Zwei getrennt gekoppelte Browser zeigen den passiven Anflug ohne Zielwinkel, anschließend die optische Peilung und den Zielverlust. Die Testumgebung sendet keine Spielbefehle.
- Reguläre und separate selbständige Windows-x64-Ausgabe unter Linux gebaut und auf eingebettete Anzeige, Tracker, Profiltrennung, Programm- und Tray-Icon geprüft. Keine Veröffentlichung auf GitHub. Automatisierter Patchtest gegen das Originalarchiv mit anschließendem bytegenauem Vergleich aller Quelldateien.

## Nachvollziehen

Nach dem Release-Build der Tests kann tools/DisplayCheck/contrast.py mit den drei lokalen WEBP-Dateien als Argumenten ausgeführt werden. Die Vergleichssequenz nutzt 50, 60, 75 und 100 Prozent der Ausgangshelligkeit. Für das Video liest die Testanwendung mit dem Aufrufparameter --native-replay 512 910 10 fortlaufend BGRA-Daten über die Standardeingabe. Die Browser-Videodemo verwendet eine eigene Auswertung.

## Offen

Live-Abnahme im aktiven Star-Citizen-Fenster unter Windows einschließlich Bildrate, HDR, Sichtfeld, MFD und Overlay. WPF-Bedienung sowie Speichern der Serveridentität unter dem eigenen Windows-Konto prüfen. Browser und Android-Version des T80 sind unbekannt. Weder die konkrete Warnung auf diesem Gerät noch eine erfolgreich installierte Vertrauenskette wurden vor Ort verifiziert.

---

# Flight Assist 0.5.35 · 30.12.2026

## Prüfung von 0.5.35

- 1.293 erfolgreiche .NET-Prüfungen im Release-Build. Die Zertifikatstests erzeugen eine neue lokale Identität nur für den Testlauf. Das öffentliche Zertifikat enthält keinen privaten Schlüssel. Erneutes Öffnen ergibt denselben Fingerabdruck. Falsche IP und unpassende Stammzertifikate werden abgewiesen. Ein lokaler HTTPS-Client erreichte den Server mit dem passenden Vertrauensanker und aktiver IP-Prüfung. Ohne Kopplung gab der Datenstrom lediglich den Widerruf zurück.
- Die zwei gelieferten Cockpitbilder wurden je dreimal als aufeinanderfolgende Frames eingespielt. Mit 0.5.34 traf nur das zweite Bild. 0.5.35 trifft beide. Die neuen 19 Prüfungen betreffen kurze Namen, blaue Schrift, verschiedene Größen, Störtexte, beide Originalbilder, verdeckte und doppelte Ziele sowie je fünf Skalierungen pro Ausschnitt. Die zwei Bilder dienten auch der Entwicklung. Das Wiederholen eines Standbilds bildet keine echte Bewegung nach.
- 17 ergänzende Hangarprüfungen für den älteren deutschen Marker, synthetische Wörter, Bewegung, Verdeckung und Konkurrenz bestanden. Beim alten Video sind 155 Treffer auf 640 Frames bytegleich mit den protokollierten Treffern aus 0.5.34. Alle neun optischen MFD-Prüfungen bestanden.
- 182 Browserprüfungen in Chromium bestanden. Davon 19 Cockpit, 30 Editor, 18 Hangar, 59 Heimnetz, 20 Pip-Pad und 36 Verfolgung. Die Browserprüfungen simulieren Geräte und verwenden die vorhandene lokale Testkonfiguration. Der explizite HTTPS-Vertrauenstest lief separat im .NET-Client.
- Die reguläre Windows-x64-Version und das getrennte Testpaket wurden auf Linux erstellt. Beide enthalten die neue Wortsuche, die lokale Identität und die vorgesehene Anzeige. Programm- und Tray-Symbol wurden in je acht Größen geprüft.

Für den lokalen Bildtest nach einem Build der Tests tools/DisplayCheck/blue_hangar.py mit beiden ursprünglichen WEBP-Dateien aufrufen. Ohne Bildpfade laufen nur die synthetischen Fälle. Die Nutzerbilder, Testschlüssel und privaten Profile sind nicht enthalten.

Offen bleiben der WPF-Dialog und die DPAPI-Speicherung auf dem echten Windows-PC, Installation und Vertrauen in Safari auf dem iPad sowie ein Live-Anflug in Star Citizen. Keine Prüfung des Installers auf Windows, keine externe Veröffentlichung.

---

# Flight Assist 0.5.34 · 30.12.2026

## Automatisierte Prüfung

- .NET 8 Release · 1.280 erfolgreiche Prüfungen, darunter BGRA mit Fensterrahmen und Zeilenversatz, Kalibrierung, zusammenhängende Mindestblöcke, fehlendes Symbol, Verdeckung, einfarbige Fläche, Signalverlust, Sitzwechsel, Aktualität und Schutz des Anzeigekanals.
- MFD-Replay · 9 Prüfungen mit dem gelieferten Bild. Original 1568 × 650 sowie vier Skalierungen liefern jeweils Waffen 2, Triebwerke 3, Schilde 8. Das gilt auch nach erneuter Kalibrierung anhand derselben drei Positionen. Zwei Verschiebungen erkannt. Ausgeblendetes MFD und falsches Bildformat liefern keine Verteilung. Das Ausgangsbild diente auch der Entwicklung. Keine unabhängige Bestätigung der Spielwerte.
- Chromium · 182 Prüfungen in den Gruppen Cockpit 19, Editor 30, Hangar 18, Netzwerk 59, Pip-Pad 20 und Tracking 36. Zwei gekoppelte HTTPS-Testbrowser sahen Messwerte ohne Eingabefreigabe. Die Testquelle änderte Messwerte unabhängig von den Tasten. Der simulierte Ausgabekanal registrierte keine Aktionen durch die Auswertung. Nach der letzten Ergänzung des Hilfetextes wurden das Pip-Pad und die Offline-Vorschau erneut geprüft.
- Hangar · 17 Prüfungen mit dem deutschen Cockpitbild. Das bisherige Video mit 640 Frames lieferte 155 Treffer mit identischer Trefferdatei zum Vergleichsstand 0.5.32.
- Regulärer Build und separate Testversion für Windows x64 erzeugt. Programm- und Tray-Icon jeweils in acht Größen geprüft. Die eingebettete Anzeige stimmt mit Panel.html überein.

## Reproduktion und offene Abnahme

Nach dem Release-Build der Tests kann tools/DisplayCheck/mfd.py mit dem ursprünglichen Cockpitbild als Argument aufgerufen werden. Das Bild gehört nicht zum Paket. Die Testfälle in tests/PipVisionTests.cs erzeugen eigene synthetische Messflächen.

Die Prüfungen liefen auf Linux mit Windows-Zielplattform und Chromium. Die echte Windows-Fensteraufnahme, das Zusammenspiel beider Leser im Liveflug, der WPF-Kalibrierdialog, ein physisches iPad, die tatsächlichen Spielwerte, die Übernahme der manuellen Tasten im Spiel und das Installationsprogramm wurden hier nicht praktisch abgenommen.

---

# Flight Assist 0.5.33 · 30.12.2026

Status implementiert, echte Windows- und Spielabnahme ausstehend. Linux, .NET SDK 8.0.408 und Chromium.

- 1.254 bestandene Prüfungen in Rules.Tests, davon 53 neu. Die sechs Schalter wurden bis zu Strukturgröße, Scancodes, Modifikator und Freigabe geprüft. Zusätzlich Einmalberechtigungen, gleichzeitige Statusaktualisierung und Tipp, Gerätewechsel, Entzug, Fokuswechsel, Teilausgabe und Schutz gegen mehrfaches Auslösen.
- 178 bestandene Browserprüfungen. Davon 16 neue Pip-Pad-Prüfungen, 59 für das lokale HTTPS-Netz, 30 Editor, 19 Cockpit, 18 Hangar-Demo und 36 für den manuellen Tracker.
- tools/DisplayCheck/pips.py koppelt zwei Browser per QR-Code mit einem echten lokalen Testserver. Nur ein Gerät erhält die simulierte Freigabe. Alle sechs Berührungen erzeugten die erwartete Folge einzeln aufgezeichneter Tastenkürzel. Plan, Wiederholschutz, Rechteentzug und Verbindungsabbruch geprüft. Der letzte Windows-Aufruf ist im Test durch einen Recorder ersetzt. Es wurden keine Tasten an das Spiel gesendet.
- Geometrieprüfung mit 320×568, 390×844, 844×390 und 1180×800. Die eigenständige Energie-Demo öffnet die Spielansicht als Vorschau ohne Netzaufrufe. Der Plan speichert lokale Testwerte weiterhin.
- Regulärer Build und Testprofil für Windows x64 samt Icons erstellt. Kein Lauf unter echtem Windows oder iOS, kein Live-Spieltest, kein Installerlauf und keine Veröffentlichung. Die Annahme der Windows-Eingabe und die tatsächliche Zuteilung sind im Schiff zu prüfen.

---

# Flight Assist 0.5.32 · 30.12.2026

Status implementiert, Windows-Abnahme offen. Linux, .NET SDK 8.0.408 und Chromium.

- Das Referenzbild 1568 × 650 wurde viermal in Folge mit 10 Hz eingelesen. 0.5.31 lieferte keinen Treffer, 0.5.32 lieferte ab dem dritten Bild zwei Treffer am Marker. Das ist ein abgestimmter Standbildtest, kein echter Flug.
- tools/DisplayCheck/german_tracking.py prüft mit Pillow und Liberation Sans drei deutsche Größenpräfixe und drei Fremdtexte in sechs Schriftgrößen. Alle 36 Kombinationen bestanden. Mit dem optionalen Referenzbild zusätzlich acht Skalen, Zielverlust, Bewegung und konkurrierende Ziele geprüft. Im kleinen Zusatzversuch mit vierfach vergrößertem Ausschnitt auf nur 510 Pixel Höhe blieb die Erkennung aus. Bei 1200 Pixel Höhe bestanden alle acht Skalen.
- Native Erkennung in sechs bisherigen Bildschirmgrößen bis 4K bestanden. Die Peilungen des vorherigen Videos waren bei 640 Bildern und 155 aktiven Peilungen bytegleich zu 0.5.31.
- 1.201 Regelprüfungen erfolgreich. Bei paralleler Ausführung brachen zwei Browserläufe ab. Einzeln wiederholt bestanden alle 18 Prüfungen der Hangar-Demo und 36 Prüfungen des manuellen Trackers.
- Beide Windows-x64-Builds samt Icons erstellt und geprüft. Echte Fensteraufnahme, Windows-Overlay, tatsächliche Leistung im Spiel, Gerätesteuerung und Installation wurden hier nicht ausgeführt.

---

# Flight Assist 0.5.31 · 29.12.2026

**Implementiert, Live-Abnahme offen.** Linux mit .NET SDK 8.0.408 und Chromium.

- 1.201 bestandene Regelprüfungen, davon 16 neue Deck-Prüfungen. Einschließlich gesperrter Fremdaktionen, abgelaufener und wiederholter Tickets, kritischer Bestätigung, Gerätewechsel und synthetischer Pip-Aktion.
- 162 Browserprüfungen mit 19 Cockpit, 30 Editor, 59 HTTPS und 18 Hangar-Demo und 36 Tracking. Im HTTPS-Test waren zwei getrennte Browser gekoppelt. Eine simulierte SDK-Gegenstelle erlaubte nur dem ersten Gerät das Schalten. Keine Aktion ging an ein Spiel.
- Vier Designs, elf Grundseiten, 47 Kacheltypen und zwölf Kopien. Überlaufprüfung für acht Bildschirmgrößen von 320×568 bis 1920×1080. Eine Kollision der Energieseite mit dem Kopienzähler wurde korrigiert und erneut getestet.
- Standalone-Vorschau im Browser geprüft. Planänderung übersteht Neuladen. Spielschalter gesperrt, keine externen Anfragen.
- Hangarregression mit sechs synthetischen Auflösungen und dem bisherigen Video. 155 von 640 Bildern mit aktiver Peilung, keine Trefferquote.
- Beide Windows-x64-Pakete und Icons geprüft. Keine Ausführung unter Windows. Keine Aussage zu echter Pip-Verfügbarkeit, iPad, Controller, Spielbetrieb, Installer oder Anti-Cheat-Kompatibilität.

---

# Flight Assist 0.5.30 · 29.12.2026

**Implementiert, Windows-Abnahme offen.** Benni hat den Overlay-Test von 0.5.29 gesehen. Damit ist die neue automatische Fensteraufnahme noch nicht bestätigt.

- Linux mit .NET SDK 8.0.408. Beide eigenständigen Windows-x64-Builds erstellt, Programm- und Tray-Icons sowie WinRT-Abhängigkeiten geprüft. 1.185 bestandene Regelprüfungen, davon 40 neu. Enthalten sind zwei Anflüge, manueller Stopp, Fokuswechsel und Telemetrieverlust in der simulierten Ablaufsteuerung.
- 158 bestandene Browserprüfungen. Davon 19 Cockpit, 30 Editor, 55 HTTPS mit zwei Browsergeräten, 18 Hangar-Demo und 36 für die bisherige Zielverfolgung mit simulierter Aufnahme.
- tools/DisplayCheck/native_tracking.py mit synthetischen BGRA-Bildern und dem .NET-Detektor im Replay. SMALL, MEDIUM und LARGE HANGAR nach drei Bildern erkannt, LANDING GEAR verworfen. 960×540, 1280×720, 1920×1080, 2560×1440, 3440×1440 und 3840×2160 bestanden. Der anfängliche Ausfall bei LARGE in 2560×1440 wurde durch angepasste Abtastung behoben.
- Eingereichtes Video mit 512×910 und zehn Bildern pro Sekunde ausgewertet. 155 von 640 Bildern mit aktiver Peilung. Das ist keine Trefferquote, da die Schrift zeitweise fehlt und Videobilder zur Abstimmung dienten. Beispiele bei 12,5 und 21,1 Sekunden. Auf der hellen Fläche um Sekunde 22 setzt die Peilung aus. Video nicht mitgeliefert.
- Offen bleiben Start auf Windows, echte Fensteraufnahme inklusive Grafiktreiber und Skalierung, Leistung, Flug mit Telemetrie und ATC, Joysticks und Installer. Nächster Schritt ist der Live-Test nach START_0.5.30.txt. Kein GitHub-Release.

---

# Flight Assist 0.5.29 · 29.12.2026

Basis ist das ausgelieferte Quellpaket 0.5.28. Reguläre und separate Windows-x64-Testausgabe mit .NET SDK 8.0.408 unter Linux gebaut. Beide Protokolle enthalten keine Compilerfehler oder Warnungen. Anwendungs- und Tray-Symbol, Kennung des Testprofils und Einbettung beider HTML-Oberflächen geprüft.

| Prüfung | Bestanden | Umfang |
|---|---:|---|
| .NET-Regeln | 1.145 | Darunter 32 neue Prüfungen zu Fokus, Zeitfenster, Abschaltung, Sichtbarkeit, Schriftbereich, Projektion und Hilfe |
| Browser mit simulierter Fensterquelle | 36 | Gesonderter Teststart und Abbruch, Übermittlung des Schriftbereichs, keine Erfassung beim Overlay-Test, synthetischer Bildstrom und Nachrichtenübergabe an .NET |
| Lokaler HTTPS-Dienst | 55 | Zwei gekoppelte Browser, aktive Führung, Verlust, Wiedererkennung und Rückkehr |
| Editor | 30 | Bestehende Layouts und Bearbeitung |
| Cockpitanzeigen | 19 | Bestehende Ansichten |
| Hangar-Demo | 18 | Formate, Designs, Steuerung und Ausblenden |

Die 158 Browserprüfungen liefen in Chromium mit Playwright. Die Anzeigeprüfung berechnet die Position für 4:3, 16:9, 21:9 und 32:9 aus den Bildwinkeln zurück. Der zeitgesteuerte Test wartet höchstens 45 Sekunden auf den ersten Spielfokus, endet nach 15 Sekunden und wird durch eine laufende Führung verdrängt. Ohne Telemetrie wird nur eine lokale Sicht erzeugt. Die Zustandslogik wurde mit simuliertem Vordergrund geprüft.

Für die Wiederholung zuerst dotnet run --project tests -c Release und anschließend mit Playwright und Chromium python tools/DisplayCheck/tracking.py ausführen. Für die praktische Prüfung in der Windows-App „Overlay testen · 15 s“ wählen, zum Spiel wechseln, Position und Mausbedienung prüfen und den automatischen Ablauf abwarten. Danach mit einer echten Fensterfreigabe getrennt testen.

Noch offen sind der native Windows-Start, die echte Fensterfreigabe, Darstellung, DPI-Skalierung und Durchklickbarkeit über Star Citizen, Liveflug, Eingabegeräte, Ton, physische Zusatzanzeigen und Installer. Das frühere Hochkantvideo wurde für diese Ausgabe nicht erneut durchlaufen. Keine praktische Abnahme.

---

# Flight Assist 0.5.28 · 29.12.2026

Ausgangsstand ist das Quellarchiv 0.5.27. Beide Windows-x64-Ausgaben mit .NET SDK 8.0.408 unter Linux gebaut. Die erfolgreichen Protokolle enthalten keine Compilerfehler oder Warnungen. Geprüft wurden Programm- und Tray-Icon in acht Größen, Testprofilkennung, ausführbare Datei und die Einbettung beider HTML-Oberflächen.

| Prüfung | Bestanden | Umfang |
|---|---:|---|
| .NET-Regeln | 1.113 | Einschließlich 39 neuer Tests zu Bildpositionen, Nachrichtenalter, Fokus, Projektion, Verlust, Ansagen, Displays und Hilfe |
| Browser mit simulierter Fensterquelle | 33 | Auswahl, Abbruch, Monitor und Tab abweisen, drei Bilder, konkurrierende Ziele, andere Schrift, Ausfall, Wiederaufnahme, Quellenwechsel, Layout und Übergabe an .NET |
| Lokaler HTTPS-Dienst | 55 | Zwei gekoppelte Browser, Richtung mit Höhenwinkel, Verlust und Wiederkehr, Einzelabschaltung, Verbindung und Designer |
| Display-Editor | 30 | Bestehende Layouts, zusätzlich Breiten- und Überlaufprüfung |
| Cockpitanzeigen | 19 | Bestehende Ansichten |
| Hangar-Demo | 18 | Formate, Designs, Steuerung und Ausblenden |

Die fünf Browsergruppen umfassen 155 Prüfungen mit Chromium 131 und Playwright. Die Fensterwahl wurde dafür im Test ersetzt. Ein künstlicher Videostream durchlief die Verarbeitung mit VideoFrame und den Ersatzweg über ein Videoelement. Die Originalmeldungen der Seite wurden an die .NET-Testanwendung übergeben. Die optische Peilung wanderte von links nach rechts und verschwand bei Verlust. Die Zustandsauswertung lief dabei mit simuliertem Pilotensitz und 16:9-Fenster. Das ist keine Prüfung des WebView2-Systemdialogs.

## Videoprobe

Das bereitgestellte Hochkantvideo mit 512 × 910 Pixeln lief lokal über rund 64 Sekunden bis zum Ende. Die Auswertung verarbeitete im abschließenden Lauf 810 Bilder. In 220 davon meldete sie eine verfolgte Beschriftung. Die übrigen Bilder enthalten auch Szenen ohne sichtbare Schrift. Die Zahlen sind keine Trefferquote. Das Video diente zur Abstimmung, darunter zwei Schriftbeispiele. Es fehlt ein unabhängiger Referenzdatensatz.

- Nahe 12,5 s lag die erkannte Schriftmitte bei Pixel 271 / 440, nahe 21,1 s bei 430 / 468. Das sind Koordinaten der Beschriftung vor dem einstellbaren Zielversatz.
- Im Bereich der hellen Landefläche ab etwa 22 s ging die Peilung verloren. Ein heller Boden und überlagerte Texte bleiben problematisch. Später wurde die Beschriftung in weiteren Anflugsequenzen wieder erfasst.
- Ein separater Durchlauf mit simulierter App-Verbindung bestätigte Erkennung, Pause, Spulen, erneute Erfassung und die Trennung von Videodatei und Live-Kanal. Keine Bilddaten oder Videoausschnitte im Paket.
- Bei einer früheren Gegenprobe wurde eine Peilung durch die Anzeige LANDING GEAR fälschlich gehalten. Die strengere Folgeprüfung und die Rücksetzung bei Mehrdeutigkeit bestehen den Wiederholungstest. Ein Videolauf während eines gleichzeitigen Builds brach im Chromium-Testprozess ab. Der abschließende eigenständige Lauf erreichte das Videoende. Die Ursache des Abbruchs ist ungeklärt.

## Noch offen

Natives Windows 11, Auswahl des echten Spielfensters, Verhalten bei verdeckter oder minimierter Vorschau, CPU- und GPU-Last im Spiel, Abgleich mit realer Kamera, Audio, Joysticks, echte externe Geräte, Installation und praktische Abnahme. Keine Live-Spielergebnisse. Den Quelltest mit dotnet run --project tests -c Release starten. Die Browserprüfung tools/DisplayCheck/tracking.py benötigt das erzeugte Release-Testprogramm, Playwright und Chromium. Private Langzeit- und Boarding-Replays sind nicht Bestandteil dieses Durchlaufs.

---

# Flight Assist 0.5.27 · 29.12.2026

Basis war das unveränderte Quellpaket 0.5.26. Linux mit .NET SDK 8.0.408, Windows x64 als regulärer Build und Testprofil mit FlightAssistTrial=true veröffentlicht in lokale Buildordner. Beide Buildprotokolle ohne Compilerfehler und ohne Warnmeldungen. Programm- und Tray-Icon mit acht Größen, eingebettetes Panel, Anwendungsname und Testprofilkennung in beiden Ausgaben geprüft.

| Prüfung | Ergebnis |
|---|---|
| Regeltests vorher | 1.008 bestanden |
| Regeltests jetzt | 1.074 bestanden, davon 66 für den Hangar Assist |
| HTTPS und Browser | 52 bestanden. Zwei gekoppelte Browser am lokalen Dienst, Hangarwechsel, Managerstatus, getrenntes Ausblenden, Rückkehr, Designer, Reconnect und Widerruf |
| Editor | 30 bestanden. Zusätzlich acht Breiten für die vorhandenen Grundseiten und Designs ohne gemeldeten Textüberlauf |
| Bisherige Flugansichten | 19 bestanden |
| Hangar-Demo | 18 bestanden. Pause, Rahmenwechsel, Nachtmodus, Fortsetzung, acht Formate mit je vier Designs, Unterdrückung im Editor und Offlinebetrieb, keine externen Anfragen |

Die Browserläufe mit Chromium 131 und Playwright verwenden Beispieldaten. Die vier Gruppen umfassen 119 bestandene Prüfungen. Die erwartete kurze Verbindungsablehnung beim Neustart im HTTPS-Test endet mit erfolgreicher Wiederverbindung. Der Anflugtest schreibt eine künstliche deutsche Freigabe in eine lokale temporäre Logdatei und überprüft einmaligen Start und ersten Zeitschritt. Geprüft sind auch Schiffswechsel, Kompassüberlauf, Koppelnavigation, ungültige Daten, Ausfall, Ende, Warnstufen, Protokoll und Übung.

Die Farbsuche wurde auf neun Standbilder aus dem bereitgestellten Hochkantvideo angewendet. Bei 12,5, 19,5, 21,1 und 21,76 Sekunden lag der erste Vorschlag auf der sichtbaren Hangarbeschriftung. Bei 22,43 Sekunden wurde die helle Beschriftung vor dem Boden verfehlt. Bei 25 Sekunden wurden andere HUD-Bereiche markiert. Die Beispiele dienten auch der Abstimmung der Suche und sind keine unabhängige Trefferstatistik. Aus beschnittenem Video wurden keine Flugwinkel übernommen. Die Bilddateien sind nicht im Paket enthalten.

Offen sind der native Windows-Start, Darstellung im Spiel, Tasten und Joysticks, echte Audioausgabe, echte Geräte, Liveflug, Installer und eine praktische Abnahme. Private Langzeit- und Boarding-Replays wurden für 0.5.27 nicht ausgeführt. Keine Veröffentlichung.

---

# Flight Assist 0.5.26 · 29.12.2026

Basis ist das ausgelieferte Quellarchiv 0.5.25. Die Dateien wurden vor Beginn mit dem Arbeitsstand verglichen. Windows x64 regulär und Testprofil mit FlightAssistTrial=true unter Linux mit .NET SDK 8.0.408 erstellt. Die abschließenden Buildprotokolle enthalten keine Compilerwarnungen oder Fehler. Programm- und Tray-Symbol, Anwendungsname und eingebettete Anzeige wurden in beiden Ausgaben geprüft.

| Prüfung | Ergebnis | Umfang |
|---|---|---|
| .NET ohne private Aufzeichnungen | 1008 bestanden | Einschließlich Bereitschaft, Marker ohne Messwerte, erster Buchung, Stufenwechsel, unbekannter Schildaufteilung, PCM-Kanaltrennung, Marker, Vorlauf, Trainerarchiv, Trend, Übergaberegeln und konkurrierender Töne, Schildgrenzen, Radar ohne Höhe NN, Zeitlücken, Steigflug vor Bodenkontakt, Werkstönen, PCM, Profilprüfung, Wiederholungen, Schwellwerten, Filtern, Flugbuch und Gerätedaten |
| .NET mit Aufzeichnungen | 1029 bestanden | Alternativer Lauf mit CLIN_LONG_REPLAY und CLIN_BOARDING_REPLAYS. Die Läufe überschneiden sich. |
| Flugbuch im Langzeitmitschnitt | 19.252 Datensätze | Acht kontinuierliche Übergänge zum Bodenkontakt, fünf durchgehend beobachtete Quantum-Starts und Zehn-Minuten-Limit überprüft. Die bestehende Zeitprüfung umfasst sechs Sprungabschnitte. Ein schon laufender oder unterbrochener Sprung gilt nicht automatisch als beobachteter Start. |
| Browser und HTTPS | 48 bestanden | Echter Dienst auf Loopback. Zwei getrennte Browserprofile, Managerdaten, unterschiedliche Zielseiten, bestätigte Kopie, Freigabe, PC-Designer, Abbruch, Speicherfehler, Reconnect, Kopplung, Widerruf, Finanzrechte, tatsächliche Ansicht im Manager, Großansichten und Live-Änderung des Sinkziels, manuelle Seitenwahl, Pause ohne Anfragen für 5,3 Sekunden und Wiederaufnahme |
| Editor | 30 bestanden | Drehung, unabhängige Anordnung, Größenanpassung und Wiederherstellung, fehlender Pilotensitz und Schutz des letzten Speicherstands bei Übergröße |
| Grundseiten | 288 Layoutkombinationen | 8 Fenstergrößen × 9 Grundseiten × 4 Designs. Bei 120 Prozent Zifferngröße kein gemessener horizontaler Überlauf der geprüften Texte. |
| Neue Flugansichten | 19 bestanden | Vier Schildlayouts einschließlich fehlender Daten, Bodenkontakt, ungültige Werte, gesperrtes Sinkziel, Statusverlust, Zielbereich, gespeicherte Favoritenzeile, ungültige Einstellungen und fünf Bildschirmbreiten |
| Display-Demos | 4 Abläufe bestanden | Lokale Anzeige, Verwerfen, Übernehmen, Kurve und Wechsel auf Tablet mit Abbruch |
| Hörprobe | 2 Prüfungen bestanden | Alle 40 generierten WAV-Dateien in Chromium dekodiert. Mobile Breite und Start der Wiedergabe geprüft. |

Der Browsertest verwendet simulierte Spielwerte und ein lokales Testzertifikat. Die WebView2-Nachrichten des PC-Designers wurden simuliert. Die absichtlich beendete Serververbindung erzeugt erwartungsgemäß eine abgelehnte Verbindung. Der Test bestätigt die Wiederverbindung. Die vier Demoabläufe bestanden bei 1120 × 740 Pixeln. Keine private Flugaufzeichnung ist im Paket enthalten. Der Test auf echten Geräten, das native Abschalten per Kontrollkästchen, Windows-Sprachausgabe, NAudio-Mischung, die praktische Bewertung der Töne, Liveflug, Firewall und Installer stehen noch aus.

Für die Wiederholung im Quellordner „dotnet run --project tests -c Release“ ausführen. Für optionale Browsertests werden Python, Playwright, Pillow, zxing-cpp und Chromium gebraucht. Mit CLIN_TEST_CHROMIUM lässt sich der lokale Browser angeben. Anschließend „python tools/DisplayCheck/editor.py“, „python tools/DisplayCheck/cockpit.py“ und „python tools/DisplayCheck/network.py“ aufrufen. Die Symbolprüfung verwendet „python tools/DisplayCheck/icons.py Testausgabe“. Die Steuerung per Standardeingabe und der Export der Tonmuster sind nur im Testprogramm enthalten.

---

# Flight Assist 0.5.25 · 29.12.2026

Basis ist das ausgelieferte Quellarchiv 0.5.24. Die Dateien wurden vor Beginn mit dem Arbeitsstand verglichen. Windows x64 regulär und Testprofil mit FlightAssistTrial=true unter Linux mit .NET SDK 8.0.408 erstellt. Die abschließenden Buildprotokolle enthalten keine Compilerwarnungen oder Fehler. Programm- und Tray-Symbol, Anwendungsname und eingebettete Anzeige wurden in beiden Ausgaben geprüft.

| Prüfung | Ergebnis | Umfang |
|---|---|---|
| .NET ohne private Aufzeichnungen | 985 bestanden | Einschließlich PCM-Kanaltrennung, Marker, Vorlauf, Trainerarchiv, Trend, Übergaberegeln und konkurrierender Töne, Schildgrenzen, Radar ohne Höhe NN, Zeitlücken, Steigflug vor Bodenkontakt, Werkstönen, PCM, Profilprüfung, Wiederholungen, Schwellwerten, Filtern, Flugbuch und Gerätedaten |
| .NET mit Aufzeichnungen | 1006 bestanden | Alternativer Lauf mit CLIN_LONG_REPLAY und CLIN_BOARDING_REPLAYS. Die Läufe überschneiden sich. |
| Flugbuch im Langzeitmitschnitt | 19.252 Datensätze | Acht kontinuierliche Übergänge zum Bodenkontakt, fünf durchgehend beobachtete Quantum-Starts und Zehn-Minuten-Limit überprüft. Die bestehende Zeitprüfung umfasst sechs Sprungabschnitte. Ein schon laufender oder unterbrochener Sprung gilt nicht automatisch als beobachteter Start. |
| Browser und HTTPS | 47 bestanden | Echter Dienst auf Loopback. Zwei getrennte Browserprofile, Managerdaten, unterschiedliche Zielseiten, bestätigte Kopie, Freigabe, PC-Designer, Abbruch, Speicherfehler, Reconnect, Kopplung, Widerruf, Finanzrechte, Großansichten und Live-Änderung des Sinkziels, manuelle Seitenwahl, Pause ohne Anfragen für 5,3 Sekunden und Wiederaufnahme |
| Editor | 30 bestanden | Drehung, unabhängige Anordnung, Größenanpassung und Wiederherstellung, fehlender Pilotensitz und Schutz des letzten Speicherstands bei Übergröße |
| Grundseiten | 288 Layoutkombinationen | 8 Fenstergrößen × 9 Grundseiten × 4 Designs. Bei 120 Prozent Zifferngröße kein gemessener horizontaler Überlauf der geprüften Texte. |
| Neue Flugansichten | 16 bestanden | Vier Schildlayouts einschließlich fehlender Daten, Statusverlust, Zielbereich, gespeicherte Favoritenzeile, ungültige Einstellungen und fünf Bildschirmbreiten |
| Display-Demos | 4 Abläufe bestanden | Lokale Anzeige, Verwerfen, Übernehmen, Kurve und Wechsel auf Tablet mit Abbruch |
| Hörprobe | 2 Prüfungen bestanden | Alle 40 generierten WAV-Dateien in Chromium dekodiert. Mobile Breite und Start der Wiedergabe geprüft. |

Der Browsertest verwendet simulierte Spielwerte und ein lokales Testzertifikat. Die WebView2-Nachrichten des PC-Designers wurden simuliert. Die absichtlich beendete Serververbindung erzeugt erwartungsgemäß eine abgelehnte Verbindung. Der Test bestätigt die Wiederverbindung. Beim ersten Demo-Durchlauf brach Chromium ab. Die vier Demoabläufe bestanden im erneuten Lauf bei 1120 × 740 Pixeln. Keine private Flugaufzeichnung ist im Paket enthalten. Der Test auf echten Geräten, das native Abschalten per Kontrollkästchen, Windows-Sprachausgabe, NAudio-Mischung, die praktische Bewertung der Töne, Liveflug, Firewall und Installer stehen noch aus.

Für die Wiederholung im Quellordner „dotnet run --project tests -c Release“ ausführen. Für optionale Browsertests werden Python, Playwright, Pillow, zxing-cpp und Chromium gebraucht. Mit CLIN_TEST_CHROMIUM lässt sich der lokale Browser angeben. Anschließend „python tools/DisplayCheck/editor.py“ und „python tools/DisplayCheck/network.py“ aufrufen. Die Symbolprüfung verwendet „python tools/DisplayCheck/icons.py Testausgabe“. Die Steuerung per Standardeingabe und der Export der Tonmuster sind nur im Testprogramm enthalten.

---

# Flight Assist 0.5.24 · 29.12.2026

Basis ist das ausgelieferte Quellarchiv 0.5.23. Die Dateien wurden vor Beginn mit dem Arbeitsstand verglichen. Windows x64 regulär und Testprofil mit FlightAssistTrial=true unter Linux mit .NET SDK 8.0.408 erstellt. Die abschließenden Buildprotokolle enthalten keine Compilerwarnungen oder Fehler. Programm- und Tray-Symbol, Anwendungsname und eingebettete Anzeige wurden in beiden Ausgaben geprüft.

| Prüfung | Ergebnis | Umfang |
|---|---|---|
| .NET ohne private Aufzeichnungen | 945 bestanden | Einschließlich konkurrierender Töne, Schildgrenzen, Radar ohne Höhe NN, Zeitlücken, Steigflug vor Bodenkontakt, Werkstönen, PCM, Profilprüfung, Wiederholungen, Schwellwerten, Filtern, Flugbuch und Gerätedaten |
| .NET mit Aufzeichnungen | 966 bestanden | Alternativer Lauf mit CLIN_LONG_REPLAY und CLIN_BOARDING_REPLAYS. Die Läufe überschneiden sich. |
| Flugbuch im Langzeitmitschnitt | 19.252 Datensätze | Acht kontinuierliche Übergänge zum Bodenkontakt, fünf durchgehend beobachtete Quantum-Starts und Zehn-Minuten-Limit überprüft. Die bestehende Zeitprüfung umfasst sechs Sprungabschnitte. Ein schon laufender oder unterbrochener Sprung gilt nicht automatisch als beobachteter Start. |
| Browser und HTTPS | 45 bestanden | Echter Dienst auf Loopback. Zwei getrennte Browserprofile, Managerdaten, unterschiedliche Zielseiten, bestätigte Kopie, Freigabe, PC-Designer, Abbruch, Speicherfehler, Reconnect, Kopplung, Widerruf, Finanzrechte, manuelle Seitenwahl, Pause ohne Anfragen für 5,3 Sekunden und Wiederaufnahme |
| Editor | 30 bestanden | Drehung, unabhängige Anordnung, Größenanpassung und Wiederherstellung, fehlender Pilotensitz und Schutz des letzten Speicherstands bei Übergröße |
| Grundseiten | 288 Layoutkombinationen | 8 Fenstergrößen × 9 Grundseiten × 4 Designs. Bei 120 Prozent Zifferngröße kein gemessener horizontaler Überlauf der geprüften Texte. |
| Display-Demos | 4 Abläufe bestanden | Lokale Anzeige, Verwerfen, Übernehmen, Kurve und Wechsel auf Tablet mit Abbruch |
| Hörprobe | 2 Prüfungen bestanden | Alle 40 generierten WAV-Dateien in Chromium dekodiert. Mobile Breite und Start der Wiedergabe geprüft. |

Der Browsertest verwendet simulierte Spielwerte und ein lokales Testzertifikat. Die WebView2-Nachrichten des PC-Designers wurden simuliert. Die absichtlich beendete Serververbindung erzeugt erwartungsgemäß eine abgelehnte Verbindung. Der Test bestätigt die Wiederverbindung. Keine private Flugaufzeichnung ist im Paket enthalten. Der Test auf echten Geräten, das native Abschalten per Kontrollkästchen, Windows-Sprachausgabe, NAudio-Mischung, die praktische Bewertung der Töne, Liveflug, Firewall und Installer stehen noch aus.

Für die Wiederholung im Quellordner „dotnet run --project tests -c Release“ ausführen. Für optionale Browsertests werden Python, Playwright, Pillow, zxing-cpp und Chromium gebraucht. Mit CLIN_TEST_CHROMIUM lässt sich der lokale Browser angeben. Anschließend „python tools/DisplayCheck/editor.py“ und „python tools/DisplayCheck/network.py“ aufrufen. Die Symbolprüfung verwendet „python tools/DisplayCheck/icons.py Testausgabe“. Die Steuerung per Standardeingabe und der Export der Tonmuster sind nur im Testprogramm enthalten.

---

# Flight Assist 0.5.23 · 29.12.2026

Basis ist das ausgelieferte Quellarchiv 0.5.22. Die Dateien wurden vor Beginn mit dem Arbeitsstand verglichen. Windows x64 regulär und Testprofil mit FlightAssistTrial=true unter Linux mit .NET SDK 8.0.408 erstellt. Die abschließenden Buildprotokolle enthalten keine Compilerwarnungen oder Fehler. Programm- und Tray-Symbol, Anwendungsname und eingebettete Anzeige wurden in beiden Ausgaben geprüft.

| Prüfung | Ergebnis | Umfang |
|---|---|---|
| .NET ohne private Aufzeichnungen | 934 bestanden | Einschließlich Werkstönen, PCM, Profilprüfung, Wiederholungen, Schwellwerten, Filtern, Flugbuch und Gerätedaten |
| .NET mit Aufzeichnungen | 955 bestanden | Alternativer Lauf mit CLIN_LONG_REPLAY und CLIN_BOARDING_REPLAYS. Die Läufe überschneiden sich. |
| Flugbuch im Langzeitmitschnitt | 19.252 Datensätze | Acht kontinuierliche Übergänge zum Bodenkontakt, fünf durchgehend beobachtete Quantum-Starts und Zehn-Minuten-Limit überprüft. Die bestehende Zeitprüfung umfasst sechs Sprungabschnitte. Ein schon laufender oder unterbrochener Sprung gilt nicht automatisch als beobachteter Start. |
| Browser und HTTPS | 42 bestanden | Echter Dienst auf Loopback. Zwei getrennte Browserprofile, Managerdaten, unterschiedliche Zielseiten, bestätigte Kopie, Freigabe, PC-Designer, Abbruch, Speicherfehler, Reconnect, Kopplung, Widerruf, Finanzrechte |
| Editor | 29 bestanden | Drehung, unabhängige Anordnung, Größenanpassung und Wiederherstellung, fehlender Pilotensitz und bisherige Funktionen |
| Grundseiten | 288 Layoutkombinationen | 8 Fenstergrößen × 9 Grundseiten × 4 Designs. Bei 120 Prozent Zifferngröße kein gemessener horizontaler Überlauf der geprüften Texte. |
| Display-Demos | 4 Abläufe bestanden | Lokale Anzeige, Verwerfen, Übernehmen, Kurve und Wechsel auf Tablet mit Abbruch |
| Hörprobe | 2 Prüfungen bestanden | Alle 40 generierten WAV-Dateien in Chromium dekodiert. Mobile Breite und Start der Wiedergabe geprüft. |

Der Browsertest verwendet simulierte Spielwerte und ein lokales Testzertifikat. Die WebView2-Nachrichten des PC-Designers wurden simuliert. Die absichtlich beendete Serververbindung erzeugt erwartungsgemäß eine abgelehnte Verbindung. Der Test bestätigt die Wiederverbindung. Keine private Flugaufzeichnung ist im Paket enthalten. Der Test auf echten Geräten, das native Abschalten per Kontrollkästchen, Windows-Sprachausgabe, NAudio-Mischung, die praktische Bewertung der Töne, Liveflug, Firewall und Installer stehen noch aus.

Für die Wiederholung im Quellordner „dotnet run --project tests -c Release“ ausführen. Für optionale Browsertests werden Python, Playwright, Pillow, zxing-cpp und Chromium gebraucht. Mit CLIN_TEST_CHROMIUM lässt sich der lokale Browser angeben. Anschließend „python tools/DisplayCheck/editor.py“ und „python tools/DisplayCheck/network.py“ aufrufen. Die Symbolprüfung verwendet „python tools/DisplayCheck/icons.py Testausgabe“. Die Steuerung per Standardeingabe und der Export der Tonmuster sind nur im Testprogramm enthalten.

---

# Flight Assist 0.5.22 · 29.12.2026

Ausgangsstand 0.5.21 mit ausgeliefertem Quellarchiv abgeglichen. Die reguläre Windows-x64-Ausgabe und der getrennte Testbuild mit FlightAssistTrial=true wurden unter Linux mit .NET SDK 8.0.408 erstellt. Beide Ausgaben enthalten die geprüften Programmsymbole und die aktuelle Displayoberfläche. Keine Veröffentlichung.

| Prüfung | Ergebnis | Umfang |
|---|---|---|
| .NET ohne private Replays | 842 bestanden | 23 zusätzliche Prüfungen gegenüber 0.5.21, darunter Sperrregeln für Ansagen, Rückkehr, Audiokopie, Sauerstoff, alte Zusatzwerte und erneute Kopplung |
| .NET mit Aufzeichnungen | 860 bestanden | Alternativer Lauf mit CLIN_LONG_REPLAY und CLIN_BOARDING_REPLAYS. Der lange Mitschnitt umfasst 19.252 Datensätze. Vier Aufzeichnungen zur Begrüßung stimmen mit den erwarteten Folgen überein. Die zwei Läufe überschneiden sich. |
| HTTPS und Browser | 38 bestanden | Echter Dienst auf Loopback. Zwei getrennte Browserprofile, gezielter Entwurf, Loslassen der Maus außerhalb der Kacheln, Gerätesperre, Verwerfen, Abbruch, Übernahme mit Rückmeldung, simulierter voller Gerätespeicher mit Rückkehr zum alten Profil, Wiederverbindung, QR-Erneuerung, Rechte und Ping |
| Editor | 26 bestanden | Einschließlich fortbestehender Quittierung nach Menüwechsel, Verbindungsabbruch und Erholung, Vorlagen, Zeitkurven, Landeskalen, ältere Profile und simulierte Wake-Lock-API |
| Grundseiten | 288 Layoutkombinationen | 8 Fenstergrößen × 9 Grundseiten × 4 Designs. Bei 120 Prozent Zifferngröße kein gemessener horizontaler Überlauf der geprüften Texte. |
| Offline-Demos | 4 Abläufe bestanden | Einzelansicht, Verwerfen und Übernehmen im Designer sowie Kurve mit Wechsel auf Tablet und Abbruch. Keine HTTP-Anfragen der Demos. |

Die PC-Oberfläche des Designers wurde über simulierte WebView2-Nachrichten an den Testdienst angebunden. Im Netzwerktest kamen Beispieldaten zum Einsatz. Die abgelehnte Verbindung während des absichtlichen Serverabbruchs war erwartet. Windows-WPF, reale WebView2- und Browserberechtigungen, Audioausgabe, physische Mobilgeräte, Liveflug, Firewall und Installer sind nicht abgenommen.

Zur Wiederholung unter .NET 8 „dotnet run --project tests -c Release“ ausführen. Für die optionalen Browsertests werden Python, Playwright, Pillow, zxing-cpp und Chromium benötigt. Mit CLIN_TEST_CHROMIUM kann eine lokale Chromium-Installation angegeben werden. Danach „python tools/DisplayCheck/editor.py“ und „python tools/DisplayCheck/network.py“ ausführen. Die PC-Teststeuerung über die Standardeingabe existiert nur im Testprogramm. Die Symbolprüfung verwendet „python tools/DisplayCheck/icons.py Testausgabe“.

---

# Flight Assist 0.5.21 · 29.12.2026

Ausgangsstand 0.5.20 mit lokalem Quellarchiv abgeglichen. Die reguläre Windows-x64-Ausgabe und der getrennte Testbuild mit FlightAssistTrial=true wurden unter Linux mit .NET SDK 8.0.408 erstellt. Beide Ausgaben enthalten die geprüften Programmsymbole und die aktuelle Displayoberfläche. Keine Veröffentlichung.

| Prüfung | Ergebnis | Umfang |
|---|---|---|
| .NET ohne private Replays | 819 bestanden | 27 zusätzliche Prüfungen gegenüber 0.5.20, darunter Hilfe, Designer-Zustände und ungültige Radarwerte |
| .NET mit Aufzeichnungen | 837 bestanden | Alternativer Lauf mit CLIN_LONG_REPLAY und CLIN_BOARDING_REPLAYS. Keine Addition der beiden Läufe. |
| HTTPS und Browser | 35 bestanden | Echter Dienst auf Loopback. Zwei getrennte Browserprofile, gezielter Entwurf, Gerätesperre, Kachelgröße, Live-Vorschau, Verwerfen, Abbruch am Gerät, Übernahme mit Rückmeldung, erneutes Laden, Serverneustart, Rechte und Ping |
| Editor | 24 bestanden | Unter anderem alle acht Vorlagen, Zeitkurven, Abbruch bei Signalverlust, Helligkeitsverlauf, Warnansicht, Landeskalen, Diagnose, alte Profile und simulierte Wake-Lock-API einschließlich Ablehnung |
| Grundseiten | 288 Layoutkombinationen | 8 Fenstergrößen × 9 Grundseiten × 4 Designs. Bei 120 Prozent Zifferngröße kein gemessener horizontaler Überlauf der geprüften Texte. |
| Offline-Demos | 4 Abläufe bestanden | Einzelansicht, Verwerfen und Übernehmen im Designer sowie Kurve mit Wechsel auf Tablet und Abbruch. Keine HTTP-Anfragen der Demos. |

Die PC-Oberfläche des Designers wurde über simulierte WebView2-Nachrichten an den Testdienst angebunden. Der Browser hat das echte Displayprofil über den Sitzungsweg geladen und gespeichert. Künstliche Flugdaten und ein kurzlebiges Testzertifikat wurden für die Netzwerktests genutzt. Der Test des absichtlichen Serverabbruchs kann eine abgelehnte Verbindung protokollieren. Die Vorschau wurde wie erwartet verworfen. Windows-WPF, reale WebView2- und Browserberechtigungen, physische Mobilgeräte, Liveflug, Firewall und Installer sind nicht abgenommen.

Zur Wiederholung unter .NET 8 `dotnet run --project tests -c Release` ausführen. Für die optionalen Browsertests werden Python, Playwright, Pillow, zxing-cpp und Chromium benötigt. Mit CLIN_TEST_CHROMIUM kann eine lokale Chromium-Installation angegeben werden. Danach `python tools/DisplayCheck/editor.py` und `python tools/DisplayCheck/network.py` ausführen. Die PC-Teststeuerung über die Standardeingabe existiert nur im Testprogramm. Die Symbolprüfung verwendet `python tools/DisplayCheck/icons.py Testausgabe`.

---

# Flight Assist 0.5.20 · 29.12.2026

Geprüft mit .NET SDK 8.0.408 unter Linux. Nach Speicherabbrüchen wurden die Builds einzeln mit begrenzter Parallelität ausgeführt. Die Testausgabe mit FlightAssistTrial=true und die reguläre Windows-x64-Ausgabe ließen sich erfolgreich als eigenständige Pakete bauen. Kein Upload zu GitHub. Kein ausgeführter Windows-Installer.

| Prüfung | Ergebnis | Umfang |
|---|---|---|
| .NET ohne private Aufzeichnungen | 792 bestanden | Bestehende Tests und 35 zusätzliche Prüfungen gegenüber 0.5.19 |
| .NET mit den bisherigen Aufzeichnungen | 810 bestanden | Alternativer Lauf mit CLIN_LONG_REPLAY und CLIN_BOARDING_REPLAYS. Die Zahlen werden nicht addiert. |
| Editor in Chromium | 16 bestanden | Darunter Kurzhilfe bei 320 Pixel Breite, alle 33 Kacheln, 9 umbenannte Vorlagen und 12 Kopien, beschädigte Profile, Import, Simulation und simulierte WebView-Nachrichten |
| Browser und HTTPS-Dienst | 26 bestanden | Test auf Loopback mit generierten Daten, QR, Zugriffsschutz, Entzug, Neustart und simulierter stillstehender Verbindung. Verspätete Fehler der alten Verbindung schließen die neue nicht. |
| Layout | 288 Kombinationen | Vier Designs, neun Grundseiten und acht Bildschirmgrößen bei 120 Prozent. Kein gemessener horizontaler Überlauf der geprüften Anzeigen und Titel. |
| Symbole | Beide Windows-Ausgaben geprüft | Je acht Größen von 16 bis 256 Pixeln. Programm-ICO und Tray V2 im Ressourcenpaket, Programm-Bilddaten in der EXE, Tray-Motiv im eingebetteten HTML. |

Die Hilfetests prüfen die Suchergebnisse zu Displayfunktionen, Sprachoptionen und bestehenden Themen. Sie prüfen keine visuellen WPF-Klickwege. Die zusätzlichen Datenprüfungen decken das geöffnete Spielmenü und negative Quantum-Restwerte ab. Ein echter Windows-Start, reale Monitore, Audioausgabe, Installation, Liveflug und physische Mobilgeräte stehen aus.

Zum Wiederholen die bisherigen .NET- und Browserbefehle aus dem folgenden Abschnitt verwenden. Zusätzlich prüft `python tools/DisplayCheck/icons.py Testausgabe` einen frisch veröffentlichten Testordner und akzeptiert auch den regulären Windows-Ausgabeordner.

---

# CLIN Flight Assist 0.5.19 · 29.12.2026

Linux, .NET SDK 8.0.408. Ausgangsstand 0.5.18 mit den vorhandenen Replays 726 bestandene Prüfungen. Stand 0.5.19 ohne private Replays 757 bestandene Prüfungen und mit CLIN_LONG_REPLAY und CLIN_BOARDING_REPLAYS 775. Das sind alternative Läufe. Der neue .NET-Testblock umfasst 49 zusätzliche Prüfungen, darunter Rollen- und Phasenwechsel, fehlende Messwerte, Datenauswahl, Finanzberechtigung, QR-Ablauf, gleichzeitige Einlösung, Widerruf und zulässige Adressen. Die historischen Replays prüfen die vorhandene Projektlogik. Der Displayserver wurde mit gezielt erzeugten Beispieldaten getestet.

- 25 Prüfungen im Netzwerk-Browsertest. Echte HTTPS-Verbindung zu Kestrel auf Loopback. QR als PNG erzeugt und maschinell dekodiert. Zwei getrennte Chromium-Profile, Einmalnutzung, Cookies, vier Designs, getrennte Einstellungen, Phasen, Modellwechsel, Finanzfreigabe, Datenpause, Serverneustart und Widerruf eines Geräts. Das kurzlebige Testzertifikat wurde im isolierten Browserkontext akzeptiert. Kein Nachweis der Vertrauenskette im Heimnetz.
- 11 Prüfungen im Editor-Browsertest. Ziehen, Tausch, Größen und Stile, Entfernen, Rückgängig, Seitentitel, Sperre, Nachtmodus, Export, valider und ungültiger Import, Aufwecken, Nur-Instrumente-Modus und simulierte WebView-Nachrichten einschließlich F11 und Esc. Keine echte WPF-Ausführung.
- Layoutmessung in 1920 × 1080, 1280 × 720, 1024 × 768, 768 × 1024, 390 × 844, 375 × 667, 844 × 390 und 320 × 568. Vier Designs und neun Grundseiten bei 120 Prozent Zifferngröße. Nach der Korrektur keine gemessenen horizontalen Überläufe der geprüften Zahlen und Überschriften.
- Reguläres Windows-x64-Publish und getrenntes Publish mit CLIN_DESKTOP_TRIAL erfolgreich. Keine Veröffentlichung. Ein echter Windows-Start, Liveflug, physische Mobilgeräte, QR-Kamerascan, Netzwerk-/Firewall- und Installer-Abnahme stehen aus.

Zur Wiederholung dotnet run --project tests -c Release ausführen. Für die optionalen Browsertests zusätzlich Python mit playwright, Pillow, zxing-cpp und Chromium verwenden. Nach dem Release-Build der Tests python tools/DisplayCheck/editor.py und python tools/DisplayCheck/network.py aufrufen. CLIN_TEST_CHROMIUM kann auf eine lokale Chromium-Installation zeigen. Das Argument --display-check startet nur im separaten Testprojekt den flüchtigen Loopback-Testdienst. Keine privaten Daten im Archiv.

---

# CLIN Flight Assist 0.5.18 · 29.12.2026

Linux und .NET SDK 8.0.408. 708 bestandene automatische Prüfungen ohne private Aufzeichnungen, 726 mit CLIN_LONG_REPLAY und CLIN_BOARDING_REPLAYS. Zum Vergleich waren es in 0.5.17 mit den gleichen vier Aufzeichnungen 686. Die drei Erstbegrüßungen im langen Replay nennen in dieser Reihenfolge Asgard, M80, Asgard. Die fünf Rückkehransagen bleiben unverändert. Die kürzere Aufzeichnung 183240 liefert Asgard. Die beiden schon im Pilotensitz beginnenden Aufzeichnungen ergeben keine neue Erstbegrüßung.

Automatisch geprüft wurden der deutsche und englische Wortlaut, Herstellerpräfixe, unbekannte technische IDs, Profilübernahme, Abschalten des Modellnamens, Rückkehr, Wechsel zu Fuß und fehlende Daten. Das gesamte lokale Verzeichnis mit 232 Einträgen wurde auf Erhalt der Varianten und Verfügbarkeit der Lautschrift geprüft. Dieser Test umfasst kein akustisches Abhören aller Modelle.

Die Beispielbegrüßung wurde über SpeechRoute, PiperCache und Greeting.LightRoom mit sieben lokalen Piper-Modellen gerendert. Die Hörprobe nutzt Thorsten High. Automatische Transkriptionen von Aussprachevarianten waren bei Eigennamen uneinheitlich. Eine menschliche Hörabnahme steht aus.

Erfolgreiche eigenständige Windows-x64-Publishes für die normale Version und CLIN_DESKTOP_TRIAL. Der neue Testprofilpfad ist nur in der Test-DLL enthalten. Start, Installer und Liveflug auf Windows stehen aus. Keine privaten Rohaufzeichnungen in den Archiven.

---

# CLIN Flight Assist 0.5.17 · 29.12.2026

Linux, .NET SDK 8.0.408. Ausgangsstand 0.5.16 mit Langzeitaufzeichnung 640 bestandene Prüfungen. Stand 0.5.17 mit dotnet run --project tests -c Release ohne externe Replays 672, mit CLIN_LONG_REPLAY 682 und zusätzlich mit CLIN_BOARDING_REPLAYS 686 bestandene Prüfungen. Die Zahlen sind alternative Läufe. Der neue Testblock in tests/GreetingTests.cs prüft unter anderem Rollenwechsel, Sitzverzögerung, Datenlücken, Wiederverbindung, Rückkehrgrenzen, manuelle Doppelansagen, Einstellungen, Audio-Priorität und Hall.

| Aufzeichnung | Erste Begrüßungen | Rückkehransagen |
|---|---:|---:|
| 19.12. · 18:32:40 | 1 | 0 |
| 19.12. · 18:43:36 | 0 | 0 |
| 19.12. · 19:25:11 | 0 | 0 |
| 20.12. · 15:38:37 | 3 | 5 |

Die vier Aufzeichnungen prüfen die Ereignislogik mit einer Minute Mindestdauer und beiden Ansagetypen. Die Reihenfolge im langen Replay war Erstbesuch, Rückkehr, Erstbesuch, Rückkehr, Erstbesuch und dreimal Rückkehr. Die Rohdateien und beide geprüften Game.logs sind privat und nicht im Paket enthalten. CLIN_BOARDING_REPLAYS verweist optional auf das Verzeichnis der vier JSONL-Dateien.

Beide Standardtexte mit PiperCache, SpeechRoute und Greeting.LightRoom in sieben Stimmen gerendert. 14 WAV-Dateien mit 16 oder 22,05 kHz, Länge 1,07 bis 2,51 Sekunden, kein gesättigter PCM-Wert. Die MP3-Hörprobe enthält Thorsten High und Kristin Medium. Keine menschliche Hörabnahme.

Beide eigenständigen Windows-x64-Publishes wurden erfolgreich erstellt. Die Test-DLL enthält Desktop0517T1, die reguläre DLL nicht. Nicht auf Windows ausgeführt. Live-Audio, Hotkey, Rufname, Installer und reales Spielverhalten sind noch nicht abgenommen.

---

# CLIN Flight Assist 0.5.16 · 29.12.2026

Prüfumgebung Linux, .NET SDK 8.0.408. Das Ausgangsarchiv wurde vor der Änderung mit main 3adc685 verglichen. 596 Prüfungen im unveränderten Stand. In 0.5.16 bestanden 630 Prüfungen mit dotnet run --project tests -c Release. 34 neue Prüfungen in FlightVoicesTests.cs. Keine neuen Langzeit-Replays vorhanden. Historische Replay-Ergebnisse sind keine Ergebnisse dieser Version.

- Neue Fälle umfassen Opt-in, alte JSON-Einstellungen, alle neun Aegis-Ziele, alternative Schildschreibweise, doppelte Dateien, gesperrte dynamische und kritische Ansagen, eigene IPA, alternative Geschwindigkeit, ATC, HFC, veraltete Schaltzustände, Meter und Countdown sowie 96 kHz nach Tonhöhenänderung.
- Das separate Werkzeug tools/VoiceCheck hat mit der produktiven PiperCache-Klasse und ONNX Runtime 1.20.1 aus sieben heruntergeladenen Modellpaaren je elf Audiodateien erzeugt. 77 WAVs mit plausibler Länge, Abtastrate und Audiodaten. Die Stichproben sind acht Vergleichssätze, 100 Meter, Boost 15 Prozent und Hochziehen. Separater Aufruf mit dotnet run --project tools/VoiceCheck -c Release -- MODELLORDNER NEUER_AUSGABEORDNER. Nur vertrauenswürdige lokale Modelle verwenden.
- 13 Aegis-Quelldateien dekodiert und maschinell transkribiert. Neun passende Clips wurden an den Rändern gekürzt und im Pegel angepasst. Die deutsche und englische ATC-Datei wurde synthetisch erzeugt. Varianten der deutschen Aussprache wurden automatisch verglichen. Das ist keine menschliche Hörabnahme.
- Reguläres Windows-x64-Publish und zusätzliches Publish mit CLIN_DESKTOP_TRIAL, beide eigenständig und mit EnableWindowsTargeting=true, erfolgreich. Test-DLL enthält den separaten Profilpfad Desktop0516T1. Kein Windows-Start, kein Hörtest am PC, keine Inno-Installation, keine neue Prüfung der Spielverbindung, keine GitHub-Aktion ausgelöst.

---

# CLIN Flight Assist 0.5.15 · 21.12.2026

Linux mit .NET 8.0.408. 596 Prüfungen ohne Replay, 606 mit Replay bestanden. Der Boost-Monitor erzeugte aus 4359 Reservewerten der Asgard-Aufzeichnung 4, 3 und 2 Ereignisse bei 30, 20 und 15 Prozent. Separate simulierte SystemRules-Tests, Aussprachezuordnung, PCM, Speicherung und Hover-Migration bestanden. Release-Build ohne Fehler oder Warnungen und eigenständiger win-x64-Publish erfolgreich. Keine Hörprobe, Windows-GUI, Inno-Installation, Liveflug oder Veröffentlichung getestet.

---

# CLIN Flight Assist 0.5.14 · 21.12.2026

Linux, .NET SDK 8.0.408. 577 bestandene Prüfungen ohne Replay, 584 mit CLIN_LONG_REPLAY. 24 neue Prüfungen zu Skala, Stabilität, VTOL, Migration, Profilen und Export. Verlauf von 0,01 bis 20 m in Zentimeterschritten rechnerisch geprüft. Windows-Release-Build ohne Fehler oder Warnungen. Eigenständiger win-x64-Publish erfolgreich. Keine Ausführung der Windows-Oberfläche, keine Inno-Installation und kein GitHub-Deployment.

---

# CLIN Flight Assist 0.5.13 · 21.12.2026

Linux, .NET SDK 8.0.408. 553 Prüfungen ohne Replay, 560 einschließlich CLIN_LONG_REPLAY. 33 neue Prüfungen inklusive Replay. Gefilterte Asgard-Daten mit ausgefahrenem VTOL und Standardreferenz 0 m ergaben 147 passende Anzeigewerte und 376 ausgeblendete gelandete Messungen. Logiktest ohne Live-Fenster. Windows-Release-Build ohne Fehler oder Warnungen und eigenständiger win-x64-Publish erfolgreich. Kein Windows-Lauf, Inno Setup oder Deployment.

---

# CLIN Flight Assist 0.5.12 · 21.12.2026

Linux mit .NET 8.0.408. 527 Prüfungen inklusive CLIN_LONG_REPLAY, davon 15 neue Tests zu Standardwerten, Spielmodus, Freigabestatus, Dubletten, Zeitgrenzen und gespeicherter Erinnerung. Release-Kompilierung für Windows und eigenständiger win-x64-Publish. Auto Deploy separat mit PowerShell 7 unter Linux und simulierten Diensten geprüft. Keine Ausführung der Windows-Oberfläche, keine Inno-Installation, keine Veröffentlichung oder automatische Installation in dieser Umgebung.

---

# CLIN Flight Assist 0.5.11 · 20.12.2026

Linux, .NET 8.0.408. Offline-Prüfprojekte mit vorhandenen DLLs und generiertem Protobuf-Code. Vorher 500, jetzt 512 bestandene Prüfungen einschließlich CLIN_LONG_REPLAY. 12 neue Fälle für Versionsvergleich, Bereitschaft, Exitcode, Zeitlimit, Abbruch, Cache und Protokoll. WPF-Prüfbuild mit aktuellem XAML und lokalen Referenzen ohne Fehler oder Warnungen. IL der vorhandenen PresentationFramework.dll bestätigt ArgumentNullException im StartupUri-Setter. Kein regulärer NuGet-Build, Windows-Lauf, Inno-Setup, GitHub-Deployment oder echter Updatewechsel. Windows-Testskript beigefügt und noch nicht ausgeführt.

---

# CLIN Flight Assist 0.5.10 · Desktop T1 · 20.12.2026

Linux, .NET SDK 8.0.408. Vorher 474 Prüfungen ohne Replay. Jetzt 494 ohne Replay und 500 einschließlich Langzeitaufnahme. Die Zahlen überlappen. Release-Build für net8.0-windows ohne Warnungen und Fehler. Separater selbstständiger win-x64-Publish mit CLIN_DESKTOP_TRIAL. Keine Ausführung unter Windows.

20.12.2026 · CLIN-20261220-153837.jsonl · 19.252 Frames, 6 Lücken, 18.867 gültige Wertepaare. 25 % löste keine Warnung aus, 60 % Trinken und 80 % Essen je eine. Zehn aufgezeichnete Buchungsereignisse durch FinanceStore und BalanceSpeech, erneutes Einfügen abgewiesen. Nettodifferenz +1.167.504 aUEC. Getrennte synthetische Prüfung der Neuinitialisierung nach einer Lücke. Text und IPA-Pfad für Millionenbetrag geprüft. Sechs Reisezeitansagen in der Logik, beobachtete Reisephasen 276,50 / 142,14 / 211,42 / 179,19 / 35,22 / 38,81 Sekunden. Schiffsklassenfolge Asgard → M80 → Asgard bestätigt. Die Aufnahme enthält keine Audioausgabe. Das Replay prüft Daten und Logik, keine mehrstündige Windows-Laufzeit. Private Aufnahme separat halten. Reproduktion über die Umgebungsvariable CLIN_LONG_REPLAY mit absolutem JSONL-Pfad und dotnet run --project tests/Rules.Tests.csproj -c Release.

---

# CLIN Flight Assist 0.5.9 · Desktop T1 · 20.12.2026

Lokaler Entwicklungsstand auf Grundlage des vorliegenden Quellpakets 0.5.8 Desktop T1. Frühere Abschnitte dokumentieren die Historie. Kein Tag und keine Veröffentlichung von 0.5.9. Der Git-Arbeitsbaum von main einschließlich DEPLOY.cmd und GitHub Actions lag hier nicht vor.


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

## Prüfungen

409 automatische Prüfungen mit zwei JSONL-Replays und Game(1).log, davon 39 neu. Ohne externe Replays 405. Die Mengen überlappen. Zusätzlich zwei WAV-Konvertierungen mit der aktuellen ReadClip-Methode bei 44,1 kHz Mono und Stereo. Beide ergaben 44100 Bytes Mono-PCM. Nachweise in T23-*.txt. Tests umfassen Timergrenzen, ungültige Daten, Layoutspeicherung, Gruppenmetadaten, Stimmprofile, DSP und Anflugrisiken. Roslyn unter Linux mit und ohne CLIN_DESKTOP_TRIAL und vorhandenen generierten WPF- und Protobuf-Dateien. CS1701-Verweiswarnungen. Kein regulärer Windows-Publish oder Installerlauf.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.2 · 20.12.2026

Unveröffentlichte Testkopie auf T2.1. Dieser Abschnitt und die Ergänzung T2.1 haben Vorrang vor früheren Angaben.

## Nachweise

370 automatische Prüfungen mit zwei JSONL-Replays und Game(1).log, davon 33 neu gegenüber der nachgeprüften T2.1-Basis mit 337. Ohne externe Dateien 366. Beide Zahlen überlappen. Separat zwei WAV-Konvertierungen mit der entnommenen ReadClip-Methode, 44,1 kHz Mono und Stereo. Je 44100 Bytes Mono-PCM. Siehe T22-*.txt. Profilvergleich auf synthetischem Signal, kein Hörtest. Roslyn unter Linux mit vorhandenen WPF-Ressourcen und generiertem Proto-Code. CS1701-Verweiswarnungen. Kein Windows-Publish, Installerlauf oder WPF-Laufzeittest.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.1 · 20.12.2026

337 PASS mit zwei JSONL-Aufzeichnungen und Game(1).log, 333 ohne externe Aufzeichnungen. 19 neue Prüfungen gegenüber T2. Zusätzlich wurden mit der aus MainWindow.Companion.cs entnommenen ReadClip-Methode zwei synthetische WAV-Dateien mit 44,1 kHz in Mono und Stereo konvertiert. Beide lieferten je 44100 Bytes nichtstummes Mono-PCM bei 22050 Hz. Protokolle T21-*.txt. Die Tests messen keine Sprachqualität.

Roslyn-Kompilierung unter Linux mit CLIN_DESKTOP_TRIAL und vorhandenen generierten WPF- und Protobuf-Dateien. CS1701-Warnungen zu Google.Protobuf und im separaten WAV-Test zu NAudio. Kein regulärer Windows-Publish, kein Installerlauf, kein echter VoiceAttack-, WPF-, MP3- oder AURORA-Hörtest.

---

# CLIN Flight Assist 0.5.7 · Desktop T2 · Fehlerkorrekturen 1 · 20.12.2026

T1 vor Änderungen 298 PASS. T2 mit zwei CLIN-JSONL-Dateien und Game(1).log 318 PASS, ohne externe Daten 314 PASS. 20 neue Prüfungen zu Sperrzuständen, Fensterflags, Modullisten, Protokollpfaden, Konfigurationsspeicherung und synthetischen PCM-Signalen. Protokolle in T2-Tests.txt und T2-Tests-ohne-Replays.txt.

Windows-Test-DLL mit CLIN_DESKTOP_TRIAL über Roslyn unter Linux kompiliert. Generierte WPF- und Protobuf-Dateien und Ressourcen aus dem vorhandenen Build verwendet. App.xaml und MainWindow.xaml gegen diesen Stand identisch. CS1701-Warnungen zu Google.Protobuf siehe T2-Compiler.txt. Kein frischer Restore, MSBuild-Publish, Installerlauf oder Windows-Praxistest. Für eine eigene getrennte Testversion beim Publish -p:DefineConstants=CLIN_DESKTOP_TRIAL verwenden. Ohne Symbol wird der reguläre Datenpfad angesprochen.

---

# 0.5.7 Voice · Desktop T1 · 20.12.2026

298 PASS mit beiden CLIN-JSONL-Aufzeichnungen und Game(1).log, 294 PASS ohne externe Daten. Vor den Änderungen 252 PASS mit externen Daten. 46 neue Prüfungen in PanelTests.cs. Sie prüfen Logik und Zeichenfolgen. Keine WPF-Interaktion oder Sprachqualität getestet. Einzelprotokoll siehe T1-Tests.txt.

Neun Prüfbereiche gesichtet. Sauerstoff erhielt neue Tests für Einzelwerte, Ausfälle, Bestätigung und Erholung. Bestehende Prüfungen für H₂ und Quantum-Treibstoff (Schwellen und leere Tanks), Schilde (Abfall und Erholung), Triebwerke und Energie (Zustandswechsel), PROX (Priorität), Radarhöhe (ungültige Messwerte) und Sinkrate (Vorrang und Flugphase) liefen durch. Keine neuen Schwellen für diese acht Bereiche. Keine praktische Vollabnahme.

.NET SDK 8.0.408 unter Linux, direkter Roslyn-Aufruf gegen vorhandene .NET-8- und Windows-Assemblies, generierte Protobuf-/WPF-Quellen und eingebettete Ressourcen des identischen XAML-Stands. Compilerwarnungen CS1701 bei Google.Protobuf für System.Runtime, System.Collections und System.Memory. Windows-DLL mit CLIN_DESKTOP_TRIAL kompiliert. Für regulären Build nach Paketrestore die vorhandenen Skripte in einer separaten Kopie verwenden. Für das getrennte Testprofil beim Publish zusätzlich -p:DefineConstants=CLIN_DESKTOP_TRIAL setzen. Ohne dieses Symbol gilt der reguläre Datenpfad.

---

# 0.5.7 · 19.12.2026

252 Prüfungen mit zwei SDK-Aufnahmen und Game(1).log bestanden, 248 ohne externe Daten. 854 und 740 Frames, davon 132 mit sichtbarer ETA und genau ein Standardaufruf im Quantum-Replay. Geprüft sind auch Reihenfolge nach Priorität, Pausenregel, Einstieg während eines Sprungs, Datenlücken am Start, IPA-Erzeugung, Einstellungen und Klangfilter. Windows-x64-Publish erfolgreich. Keine Windows-Ausführung, kein akustischer Test, kein Installerlauf.

---

# 0.5.6 · 19.12.2026

Release-Publish für win-x64 erfolgreich. Alle 223 Prüfungen mit beiden Telemetrieaufnahmen und Game.log bestanden. Die EXE enthält die Originalbilddaten für 16, 20, 24, 32, 48, 64 und 256 Pixel. Kein Bild des alten Symbols in der EXE. Die WPF-DLL enthält die unveränderte Schiff-ICO und keine Horizont-ICO. Setup.iss verweist auf die Schiff-ICO. Inno Setup und Windows-Oberfläche hier nicht ausgeführt.

---

# Teststand 0.5.5 · 19.12.2026

.NET 8.0.408 unter Linux. WPF Release für win-x64 ohne Fehler und Warnungen kompiliert. Eigenständiges Publish erfolgreich. Keine Ausführung im Windows-Desktop.

220 Prüfungen ohne Aufzeichnungen, 223 mit zwei privaten JSONL-Dateien und einer Game.log bestanden. Die erste Aufnahme enthält eine stabilisierte Änderung um +23.625 aUEC, die zweite keine. Die Flugregeltests liefern bei beiden Aufnahmen weiterhin null gefilterte PROX-Ansagen. Eine eindeutige Hangargenehmigung erkannt.

14 neue Finanzprüfungen decken Konfigurationsübernahme, Speicherung, Neustart, Sicherung, Deduplizierung, manuelle Buchung, Korrektur und defekte Daten ab. Sie testen die Datenlogik. Oberfläche, Speicherrechte am Ziel-PC, Startdatei, Live-Überweisung, Tray und Inno Setup bleiben praktisch zu prüfen. Alte Tests der deaktivierten Kernklassen bleiben im Testprojekt. REGELTESTS.txt enthält die automatische Ausgabe ohne Spielaufzeichnungen.

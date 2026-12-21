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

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

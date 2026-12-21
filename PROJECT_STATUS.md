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

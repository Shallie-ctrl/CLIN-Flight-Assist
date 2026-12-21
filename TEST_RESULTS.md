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

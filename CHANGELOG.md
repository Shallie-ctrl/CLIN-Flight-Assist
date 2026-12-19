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

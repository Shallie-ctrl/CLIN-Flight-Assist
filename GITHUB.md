# Flight Assist 0.5.46 · 31.12.2026

## Reguläre Veröffentlichung

Im bestehenden Projekt auf main prüfen, nur die beabsichtigten Änderungen committen und DEPLOY.cmd aufrufen. Nach Bestätigung wird zuerst main gebaut. Der erfolgreiche main-Build erlaubt erst den Tag v0.5.46. Erst der anschließende erfolgreiche Tag-Lauf veröffentlicht das Update. Die optionale MSIX-Variante bleibt außerhalb des Workflows. Der private Screenshot gehört nicht ins Repository.

---

# Flight Assist 0.5.38 · 30.12.2026

## Veröffentlichen

1. Im bestehenden Projektordner auf main die Änderungen prüfen und committen. Eine vorhandene v0.5.36 oder v0.5.37 stehen lassen. Die LF/CRLF-Hinweise betreffen die Zeilenenden.
2. DEPLOY.cmd starten und die Veröffentlichung bestätigen. Das Skript pusht zunächst main. Das Fenster offen lassen. Die vorhandene GitHub CLI muss am Repository angemeldet sein und die Actions-Läufe lesen können.
3. Das Skript wartet auf den Windows-Workflow build.yml für den gepushten Commit. Nur bei erfolgreichem Abschluss und weiterhin übereinstimmendem main wird der geprüfte Commit mit v0.5.38 markiert. Der anschließende Lauf für den Tag erstellt das Release. Erst nach dessen Erfolg ist das Update verfügbar.
4. Bei einem fehlgeschlagenen main-Lauf entsteht kein neuer Tag. Unter Actions den roten Schritt prüfen, korrigieren, committen und DEPLOY.cmd erneut starten. Bei abgebrochener Abfrage nach Prüfung der gh-Anmeldung oder bei Zeitüberschreitung kann das Skript für denselben erfolgreichen main-Commit erneut gestartet werden, solange kein Tag existiert. Nach 18 Abfragen ohne passenden Lauf oder spätestens etwa 20 Minuten endet der Wartevorgang.
5. Die Auswahl des Zielordners bleibt im manuell gestarteten Installer verfügbar. Automatische Updates verwenden den registrierten Installationsort.

---

# CLIN Flight Assist 0.5.8 · Desktop T1 · 20.12.2026

Lokaler Teststand auf Grundlage von 0.5.7 Desktop T2.3. Dieser Eintrag hat Vorrang vor den historischen Abschnitten. Keine Veröffentlichung oder Windows-Abnahme. Alle übrigen angenommenen Aufgaben bleiben gültig.

## Nächster Schritt unter Windows

1. CLIN im Tray beenden und die Testkopie in einem neuen Ordner entpacken. TESTKOPIE.cmd starten. Das Testprofil liegt unter %LOCALAPPDATA%\CLIN\FlightAssist-Desktop058T1. Die Testkopie übernimmt beim ersten Start eine Auswahl von Konfigurationsdateien, bevorzugt aus dem regulären Profil. Sie nutzt vorhandene Sprachmodelle. Finanzbuch, Logs und Passphrase werden nicht kopiert.
2. Widgets aus- und einschalten, Hotkey, Tray und Neustart vergleichen. Verschieben auf mehreren Monitoren, Sperre und automatische Quantum-Anzeige testen. Kompakte Navigation neu starten.
3. Flight HUD duplizieren, Geschwindigkeit ändern, Landing HUD prüfen, exportieren, importieren und Standard zurücksetzen. Schiff wechseln und Profilzuordnung prüfen.
4. Eine Einnahme und eine Ausgabe mit bestätigten Vorher- und Nachherwerten vergleichen. Privatmodus, Mindestbetrag und stummgeschaltete Ansagen prüfen.
5. Vor einer Übernahme den Arbeitsbaum gegen main abgleichen. BUILD_WINDOWS.cmd, BUILD_INSTALLER.cmd und Setup.iss sind vorhanden. DEPLOY.cmd und .github/workflows lagen im lokalen Quellstand nicht vor. Bestehende Dateien im Git-Ordner erhalten. Keine automatische Löschsynchronisation. Kein Push, Tag oder Release durchgeführt.

---

# CLIN Flight Assist 0.5.7

[Letztes Release](https://github.com/Shallie-ctrl/CLIN-Flight-Assist/releases/latest)

## Für die Orga

In 0.5.2 unter Optionen die Version prüfen und die Downloadseite öffnen. Die Setup-EXE und die .sha256-Datei des veröffentlichten Tags herunterladen. Mit Get-FileHash in PowerShell den SHA-256-Wert vergleichen. CLIN beenden und das Setup im selben Benutzerkonto installieren. Stimmen und Einstellungen bleiben im Profil. Bei Problemen die alte Version erneut installieren und die gesicherte settings.json.before-053 nach Sicherung der aktuellen settings.json zurückkopieren, wenn die Sicherung vorhanden ist.

Ab 0.5.3 lässt sich der Startcheck unter Optionen einschalten. Nur Shallie-ctrl/CLIN-Flight-Assist unterstützt die integrierte Installation. Erwartet werden ein stabiles Release vX.Y.Z und die Dateien CLIN-Flight-Assist-X.Y.Z-Setup.exe und CLIN-Flight-Assist-X.Y.Z-Setup.exe.sha256 mit dem reinen SHA-256-Hexwert. Beide kommen aus demselben Release. Das Setup ist unsigniert.

## Für den Maintainer

Vor dem Tag lokal BUILD_WINDOWS.cmd ausführen und App testen. Danach Änderungen prüfen und committen. Im eingerichteten Repository DEPLOY.cmd für die Veröffentlichung verwenden. Unter Actions den Build und unter Releases die beiden Dateien kontrollieren. Nur Quellcode, Tests und Dokumentation versionieren. Keine persönlichen Aufnahmen, Notizen, Passphrasen, Stimmdateien oder lokalen Einstellungen einchecken.

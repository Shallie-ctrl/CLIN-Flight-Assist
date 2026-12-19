# CLIN Flight Assist 0.5.6

[Letztes Release](https://github.com/Shallie-ctrl/CLIN-Flight-Assist/releases/latest)

## Für die Orga

In 0.5.2 unter Optionen die Version prüfen und die Downloadseite öffnen. Die Setup-EXE und die .sha256-Datei des veröffentlichten Tags herunterladen. Mit Get-FileHash in PowerShell den SHA-256-Wert vergleichen. CLIN beenden und das Setup im selben Benutzerkonto installieren. Stimmen und Einstellungen bleiben im Profil. Bei Problemen die alte Version erneut installieren und die gesicherte settings.json.before-053 nach Sicherung der aktuellen settings.json zurückkopieren, wenn die Sicherung vorhanden ist.

Ab 0.5.3 lässt sich der Startcheck unter Optionen einschalten. Nur Shallie-ctrl/CLIN-Flight-Assist unterstützt die integrierte Installation. Erwartet werden ein stabiles Release vX.Y.Z und die Dateien CLIN-Flight-Assist-X.Y.Z-Setup.exe und CLIN-Flight-Assist-X.Y.Z-Setup.exe.sha256 mit dem reinen SHA-256-Hexwert. Beide kommen aus demselben Release. Das Setup ist unsigniert.

## Für den Maintainer

Vor dem Tag lokal BUILD_WINDOWS.cmd ausführen und App testen. Danach Änderungen prüfen und committen. Im eingerichteten Repository DEPLOY.cmd für die Veröffentlichung verwenden. Unter Actions den Build und unter Releases die beiden Dateien kontrollieren. Nur Quellcode, Tests und Dokumentation versionieren. Keine persönlichen Aufnahmen, Notizen, Passphrasen, Stimmdateien oder lokalen Einstellungen einchecken.

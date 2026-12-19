# CLIN Flight Assist 0.5.2 für die Orga

## Zuerst lokal testen

1. Bei Version 0.5.1 oder 0.5.0 im Tray auf Beenden klicken. Unter Optionen kann man vorher die Einstellungen zusätzlich exportieren. Die alte Installation behalten.
2. ZIP vollständig in einen neuen Ordner entpacken. Im Ordner mit Setup.iss liegt BUILD_INSTALLER.cmd. Voraussetzungen sind .NET 8 SDK, NuGet-Zugang und Inno Setup 6.3+ oder 7 mit deutscher Sprache.
3. Für einen ersten Test ohne GitHub direkt BUILD_INSTALLER.cmd starten. Nach erfolgreichen Tests und Build liegt im Ordner Installer die Datei CLIN-Flight-Assist-0.5.2-Setup.exe. Die Datei ist nicht signiert. Nur selbst gebaute oder aus vertrauenswürdiger Quelle erhaltene Setups verwenden.
4. Über 0.5.1 oder 0.5.0 installieren, im gleichen Windows-Konto und im bisherigen Zielordner. Die Anwendung nutzt dieselbe AppId und denselben Datenordner. Vorhandene HFC-Dateien dort belassen. Bei der ersten Ausführung mit vorhandenen Einstellungen wird eine Kopie settings.json.before-052 versucht. Prüfliste in QA.md abarbeiten.
5. Die beiden Sprachdateien sind nicht im neuen Setup enthalten. Nach einer Neuinstallation unter Stimme die gewünschte Stimme herunterladen oder importieren. Keine privaten Daten und keine Sprachmodelle auf GitHub laden.

## GitHub für Updates einrichten

1. Auf https://github.com/new ein Repository namens CLIN-Flight-Assist anlegen. Für den anonymen Versionscheck muss es öffentlich sein. README initialisieren. Wer die EXE nur der Orga zugänglich machen möchte, wählt stattdessen privat, lädt Mitglieder ein und verteilt den Link manuell. Der integrierte Versionscheck unterstützt private Repositories nicht.
2. Vor dem endgültigen Build eine Textdatei github.txt neben Setup.iss anlegen. Nur eine Zeile mit dem tatsächlichen GitHub-Kontonamen, Schrägstrich und Repository-Namen eintragen. Beispiel bei Konto Musterpilot wäre das Musterpilot/CLIN-Flight-Assist. Keine Zugangsdaten eintragen. BUILD_INSTALLER.cmd erneut starten. Die Quelle wird jetzt mitgeliefert.
3. Setup lokal prüfen. Auf GitHub im Repository unter Releases ein neues Release erstellen. Als neuen Tag v0.5.2 am Hauptbranch wählen. Titel CLIN Flight Assist 0.5.2. Nur die geprüfte Setup-EXE und die gleichnamige .sha256-Datei aus Installer anhängen. Vor Veröffentlichung prüfen, wer Zugriff haben soll. Ein öffentliches Release ist weltweit sichtbar. Keine Vorabversion markieren, wenn es als reguläres Update erscheinen soll.
4. Den Link https://github.com/KONTO/CLIN-Flight-Assist/releases/latest mit richtigem Kontonamen verteilen. Mitglieder mit 0.4.0 müssen dieses Update einmal manuell herunterladen, CLIN beenden und das Setup über die vorhandene Version installieren. Niemand muss dazu den Quellcode bauen.
5. Ab 0.5.0 unter Optionen auf Version prüfen klicken. Falls das Feld leer ist, den Repository-Link einfügen. Eine erfolgreiche Abfrage merkt sich das Repository lokal. Die Release-Seite öffnet sich erst nach Bestätigung. Neue Setups werden manuell gestartet. Der Versionscheck ruft keine Daten beim Programmstart ab.

## Wiederherstellung

CLIN schließen. Bei Bedarf die bisherige Setup-Version installieren. Im Explorer %LOCALAPPDATA%\CLIN\FlightAssist öffnen. Die aktuelle settings.json sichern und die vorhandene settings.json.before-052 als settings.json kopieren. Die Passphrase verbleibt geschützt im bisherigen Benutzerkonto.

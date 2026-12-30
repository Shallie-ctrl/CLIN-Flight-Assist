# Optionales Windows-Testpaket

Die übliche Win64-ZIP und das Inno-Setup bleiben unverändert im bisherigen Format. Dieser separate Weg ist nur für die Windows-Anfrage zum Ausblenden des Aufnahmerahmens erforderlich. Er läuft mit getrenntem Testprofil und gehört nicht zu DEPLOY.cmd.

Auf Windows mit .NET 8 und Windows SDK ab 10.0.22621 aus einer Entwickler-PowerShell im Projektordner ausführen. Für Publisher den exakten Betreff des eigenen Codesignaturzertifikats angeben. MakeAppx muss im Suchpfad stehen oder über den Parameter -MakeAppx als vollständiger Pfad angegeben werden.

```powershell
.\tools\Borderless\Build.ps1 -Publisher 'CN=Flight Assist'
```

Der Befehl erzeugt ein unsigniertes MSIX in einem neuen temporären Ordner. Für eine Installation muss es vom Herausgeber mit einem unter Windows vertrauenswürdigen, zum Publisher passenden Zertifikat signiert werden. Das Skript installiert weder Zertifikate noch das Paket. Es veröffentlicht nichts. Der normale Releaseweg und die Crew-Server-Installation bleiben getrennt.

In der installierten Paketfassung unter Hangar Assist „Rahmen ausblenden anfragen“ wählen. Erst nach Windows-Zustimmung fordert die App für die eigene automatische Fensteraufnahme dieser Sitzung den randlosen Betrieb an. Eine separate MFD-Aufnahme oder ein anderes Programm kann weiterhin einen Rand anfordern. Bei Ablehnung bleibt der normale Aufnahmemodus aktiv. Über „Rahmen wieder anzeigen“ oder einen Neustart zurücksetzen.

Dokumentation von Microsoft
- [IsBorderRequired](https://learn.microsoft.com/en-us/uwp/api/windows.graphics.capture.graphicscapturesession.isborderrequired)
- [uap11 Capability](https://learn.microsoft.com/en-us/uwp/schemas/appxpackage/uapmanifestschema/element-uap11-capability)

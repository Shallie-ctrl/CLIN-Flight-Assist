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

# Testplan 0.5.3

1. Im Testflug mit aktivem Countdown die Folge 5 bis 1 und Touchdown hören. Ohne Countdown nur die eigene Liste erwarten. Unter 5 m langsam sinken und wieder steigen. Die Nullanzeige ohne Radar darf keine Zählung auslösen.
2. Live nach Landung abschalten und erneut starten. NAV und SCM mehrfach umschalten. Keine Phantomwarnung für Wasserstoff, Quantum oder Schild. Modus und Triebwerksansagen abhängig vom Profil prüfen. Beim Gegencheck mit echten stabil niedrigen Werten die Schwellen beachten.
3. SDK-Aufnahme mit gesichertem Kauf stoppen, zweimal importieren. Ein Eintrag, negatives Vorzeichen, Kategorie speichern, neu laden, Zeitraum und CSV prüfen.
4. Offline starten. Standardmäßig keine Updateanfrage. Prüfung aktivieren, Quelle und Neustart kontrollieren. Bei einem neueren offiziellen Release Setup-Download testen. Bei falschem Hash darf kein Installer starten.


Der Windows-Build führt die C#-Regeltests inklusive Altprofil, JSON-Rundlauf, Checklisten und IPA aus. Dieses Paket wurde unter Linux statisch geprüft. Windows-Build, Installer, Audio und Live-Telemetrie sind noch zu testen.

- Neues Konto oder Neuinstallation nach Deinstallation mit alter tray.flag prüfen. Fenster sichtbar, Tray-Start aus. Aktivieren, schließen und neu starten. Doppelklick aufs Tray-Symbol öffnet das Fenster.
- Bestehendes 0.5.0-Setup mit gewählter Tray-Einstellung aktualisieren. Nur ein installierter Eintrag. HFC, Passphrase, Profile und Schiffsgrenzen prüfen. Sicherung kontrollieren.
- Fenster an der dunklen Kopfzeile ziehen, maximieren, wiederherstellen und skalieren. Minimieren und In Tray separat testen. Ansagen müssen weiterlaufen. X beendet.
- Stimme testen und Testflug ohne Live-Verbindung. Eine Begrüßung pro Start. Suche nach gear und Fahrwerk. IPA ändern, übernehmen, anhören und zurücksetzen.
- Liste speichern, neu starten, fortschalten und löschen. Schiff übernehmen, Profil setzen, in der Übersicht prüfen. Export und Import testen.
- Live zu Fuß, im Schiff, während Quantum sowie nach Trennung prüfen. Ein Auftrag bleibt bei gleicher Revision sichtbar. Beim Wechsel dürfen keine alten Details hängen bleiben. Datenschutzschalter testen. Keine Telemetrieaktionen aktivieren.
- Versionsprüfung mit falscher Quelle, aktuellem und neuerem stabilen Release testen. Keine automatische Ausführung.

## Zusätzliche Abnahme 0.5.1

- Ohne Verbindung Moth, Fortune, Reclaimer und Ursa Medivac suchen. Favorit, Flotte, Profilkopie, Löschen, Neustart und Abgleich mit Live-Klasse prüfen. Netzfehler beim Katalogtest darf keine bisherigen Einstellungen löschen.
- 100 Meter auf Englisch und Deutsch probehören. Mit externem HFC-Modell, mit frischem Download und mit fehlender Windows-Stimme testen. Eigene Ansage mit und ohne eSpeak NG testen.
- Karten verschieben, Fenster abkoppeln, Hauptfenster ins Tray, Live-Daten und Audio prüfen, Fenster andocken, Layout neu laden. Testflug bei getrennter Verbindung. Keine veralteten Werte nach Trennen.
- Suche mit Enter, Schritt anlegen, ändern, verschieben, löschen und Liste erneut laden. Sprachvorrang für dringende Warnungen prüfen.

## 0.5.2
- Update über 0.5.1 Hotfix. Automatische Verbindung, Profile und Stimme prüfen.
- SDK nach Anleitung testen. Nach Neuverbindung keine Buchung über die Lücke. JSONL auf MARK und aUEC sowie fehlende Identifikatoren prüfen. Kein Dateischreiben vor Start oder nach Stopp.
- Checklisten offline auswählen, Grenzwerte ändern, neu starten und vergleichen.
- In NAV, Quantum und SCM Dashboard und Warnungen vergleichen. Keine Platzhalterhöhe. Im Ereignislog je Ansage eine Zeile mit Stimme.

## Sprachtest 0.5.3
- Aus dem Stand Triebwerke einschalten und schnell steigen. Keine abgeschnittenen Zahlen durch andere Höhen und keine nachträgliche Zahlenkette. Anschließend langsam sinken. Auf Ansage und Lautstärke der Warnungen achten.
- Annäherung normal und kritisch im Checklisten-Test bzw. mit vorhandenen Messdaten prüfen. Kritische Warnung hat Vorrang. Keine gefährlichen Manöver zum Test provozieren.
- Boost auf 67 % konfigurieren, beide Sprachtexte vorhören, speichern und erneut starten. Beim Verbrauch die Schwelle passieren, knapp darüber regenerieren, dann deutlich darüber. Wiederherstellung ein- und ausschalten.
- Quantum-Ziel anvisieren, Kalibrierung abschließen, Ziel verlieren und erneut kalibrieren. Beim Sprung keine Verlustansage. Individualschalter und Werte unter Telemetrie prüfen.

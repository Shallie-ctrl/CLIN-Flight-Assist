# CLIN Flight Assist 0.5.15 · 21.12.2026

Implementiert sind Boost-Warntöne und die transparente Hover-Anzeige. Als Nächstes auf Windows ▶ und Flug mit 30, 20 und 15 Prozent prüfen. Auf hellem Hintergrund die Lesbarkeit und nach Neustart die Tonwahl prüfen.

---

# CLIN Flight Assist 0.5.14 · 21.12.2026

Praktisch prüfen, ob der Eintrag neben Landeassistent sichtbar ist und der Klick direkt zu den Einstellungen führt. Verlauf 30 → 20 → 10 → 2 m, VTOL, Hotkey, mehrere Monitore, Speichern, Export, Profilwechsel und Neustart kontrollieren. Auf bestätigte Lage- und Geländedaten für Pitch, Roll und Rampenfreiheit warten.

---

# CLIN Flight Assist 0.5.13 · 21.12.2026

Im Spiel mit der Asgard Referenz, Position, Automatik, Ansage, manuelles Umschalten, Fokus und Datenverlust prüfen. Tray-Angebot für 0.5.13 und Erhalt der Einstellungen kontrollieren. Für Bug/Heck und Rollwinkel erst echte Fluglage und für Abstände geeignete Geländedaten verifizieren. Bestehende Wartungspunkte bleiben offen.

---

# CLIN Flight Assist 0.5.12 · 21.12.2026

Zuerst Auto Deploy und echten Wechsel 0.5.11 auf 0.5.12 mit Datenerhalt und Neustart überprüfen. Danach Vorschau mit mehreren Monitoren und unterschiedlicher Skalierung, Fokus und Spielmodus testen. Echte Angebotskarte, Erinnerung und Downloadanzeige beim folgenden Release abnehmen. Regeleditor und frühere offene Punkte bleiben bestehen.

---

# CLIN Flight Assist 0.5.11 · 20.12.2026

Zuerst tests/UpdateHelper.Windows.ps1 mit regulärer App ausführen. Normalstart, Zweitstart und Companion prüfen. Danach manueller Wechsel auf 0.5.11 und später kompletter automatischer Wechsel mit Profilkontrolle. Abnahme eigener Regeln und bestehende Aufgaben bleiben offen.

---

# CLIN Flight Assist 0.5.10 · Desktop T1 · 20.12.2026

Als Nächstes unter Windows getrennt testen. Zwei Regeln anlegen, duplizieren, speichern, neu starten, exportieren und importieren. Privatmodus, Warnpriorität und schnelles Buchen testen. Englisch und Deutsch einschließlich 1.115.557 Credits abhören. Beim Schiffswechsel das reale HUD und die Profilzuordnung prüfen. Ein-Klick-Update nur mit regulärer Installation und tatsächlich neuerem freigegebenem Release testen. Langzeitmessung von Speicher und Audio unter Windows offen. Keine automatische Veröffentlichung.

---

# CLIN Flight Assist 0.5.9 · Desktop T1 · 20.12.2026

Lokaler Entwicklungsstand auf Grundlage des vorliegenden Quellpakets 0.5.8 Desktop T1. Frühere Abschnitte dokumentieren die Historie. Kein Tag und keine Veröffentlichung von 0.5.9. Der Git-Arbeitsbaum von main einschließlich DEPLOY.cmd und GitHub Actions lag hier nicht vor.


## Offene Abnahme unter Windows

1. Lokalen Versionsstand und Git-Diff kontrollieren. BUILD_WINDOWS.cmd und BUILD_INSTALLER.cmd ausführen. Bestehende Deployment-Dateien erhalten.
2. Version prüfen, wenn lokal neuer, gleich und bei noch fehlender Prüfsumme. Die Testprofil-Variante blockiert Installationen. Für die Installationsprüfung eine reguläre Installation in einer separaten Windows-Testumgebung verwenden.
3. Bei einem tatsächlich neueren stabilen Release den Download abbrechen und neu starten. Ziel, Backup, Beenden, Setup.log, Neustart und Bestätigung prüfen. Vorher und nachher HUDs, Finanzbuch, Timer, Stimmen, Hotkeys und Schiffsprofile vergleichen.
4. Eine alte 0.5.8 erhält den neuen Ablauf erst durch einmaliges Einspielen von 0.5.9. Keine ungefragte Veröffentlichung. Die bestehende Sperre für SDK-Aktionsketten bleibt bestehen. Automatische Raffinerieerkennung weiterhin blockiert.

---

# CLIN Flight Assist 0.5.8 · Desktop T1 · 20.12.2026

Lokaler Teststand auf Grundlage von 0.5.7 Desktop T2.3. Dieser Eintrag hat Vorrang vor den historischen Abschnitten. Keine Veröffentlichung oder Windows-Abnahme. Alle übrigen angenommenen Aufgaben bleiben gültig.

## Nächster Schritt unter Windows

1. CLIN im Tray beenden und die Testkopie in einem neuen Ordner entpacken. TESTKOPIE.cmd starten. Das Testprofil liegt unter %LOCALAPPDATA%\CLIN\FlightAssist-Desktop058T1. Die Testkopie übernimmt beim ersten Start eine Auswahl von Konfigurationsdateien, bevorzugt aus dem regulären Profil. Sie nutzt vorhandene Sprachmodelle. Finanzbuch, Logs und Passphrase werden nicht kopiert.
2. Widgets aus- und einschalten, Hotkey, Tray und Neustart vergleichen. Verschieben auf mehreren Monitoren, Sperre und automatische Quantum-Anzeige testen. Kompakte Navigation neu starten.
3. Flight HUD duplizieren, Geschwindigkeit ändern, Landing HUD prüfen, exportieren, importieren und Standard zurücksetzen. Schiff wechseln und Profilzuordnung prüfen.
4. Eine Einnahme und eine Ausgabe mit bestätigten Vorher- und Nachherwerten vergleichen. Privatmodus, Mindestbetrag und stummgeschaltete Ansagen prüfen.
5. Vor einer Übernahme den Arbeitsbaum gegen main abgleichen. BUILD_WINDOWS.cmd, BUILD_INSTALLER.cmd und Setup.iss sind vorhanden. DEPLOY.cmd und .github/workflows lagen im lokalen Quellstand nicht vor. Bestehende Dateien im Git-Ordner erhalten. Keine automatische Löschsynchronisation. Kein Push, Tag oder Release durchgeführt.
## Schnittstellen und Blockaden

Die bestehende SDK-Beobachtung vergleicht bestätigte Kontostände. Der erste Wert dient als Basis. Differenzen sind Nettobewegungen, bei mehreren Buchungen zwischen zwei Messungen fehlen die Einzelbeträge. Ursache und Material werden nicht geraten. Keine Änderung der Buchführung oder der Protobuf-Definitionen. Automatische SDK-Aktionsketten bleiben gesperrt.

**Blockiert** bleibt die automatische Raffinerieerkennung. In Game(2).log mit 26.416 Zeilen liefern die untersuchten Treffer unter anderem Objekte, NPCs und zwei Shopantworten in Levski. Kein belastbarer Datensatz mit Auftragsstart, Material, Menge, Kosten und Dauer. Kein verifiziertes Auftragsfeld im vorliegenden SDK. Ein Ladenkauf startet nie einen Timer. Unter Widgets → Raffinerie einen Titel und die verbleibenden Minuten eingeben. 42 Stunden entsprechen 2520 Minuten. Mehrere manuelle Timer bleiben möglich.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.3 · 20.12.2026

Unveröffentlichter Teststand auf Desktop T2.2. Diese Angaben haben Vorrang vor früheren Statusmeldungen. Alle übrigen angenommenen Aufgaben bleiben gültig.

## Nächster Schritt

Windows-Praxistest gemäß TESTSTART.txt. Echte Stimmen vergleichen, Herkunft und Nutzungsbedingungen je Variante vollständig belegen. Offene Fehler anhand realer Aufzeichnungen verifizieren. W02 erst bei verifizierten Lagewinkeln freischalten. Alle älteren offenen Punkte ohne nachgewiesenen Abschluss weiterführen.
## Offene Nachweise und Grenzen

- Kein Windows-Desktop, kein Spiel, keine ONNX-Stimmen und kein Audiogerät in dieser Umgebung. Fensterrahmen, Ziehen auf gemischten DPI-Stufen, Registrieren globaler Tasten, Aktivierung und Klang, Stopp der Testreihe, Sauerstoff im Hangar, Finanzansagen, Game.log-Wechsel und Schiffsautomatik praktisch prüfen. Kein neuer Schwellenwert für Sauerstoff. In T2.2 abgenommene Bedienpfade aus T2.1 weiter schützen.
- W02 bleibt blockiert. W34 zeigt den gestarteten Sprachtext ohne Bestätigung durch das Gerät. Die Tonhöhenregelung beeinflusst weiterhin die Dauer. Noch keine neuen Synthese-Engines, kein Modelltraining und keine lokale Mikrofonsteuerung. Vollständiger Lizenznachweis und akustische Abnahme je Modell offen.
- Testprofil DesktopT23, getrennte App. DEPLOY.cmd und .github/workflows fehlen in der Ausgangskopie. Im Hauptrepository beibehalten. Keine Änderung von Installer, Buildskripten oder Release. Kein Git-Abgleich mit main.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.2 · 20.12.2026

Unveröffentlichte Testkopie auf T2.1. Dieser Abschnitt und die Ergänzung T2.1 haben Vorrang vor früheren Angaben.

## Nächste Schritte

Windows-Praxistest nach TESTSTART.txt, anschließend offene Datenfälle anhand von Replays prüfen. Stimmrechte und deutsche Modelle prüfen, Klangbibliothek zu vollständigen Stimmprofilen ausbauen. HUD-Gruppen, Schiffsautomatik und Timerlisten ergänzen. Alle übrigen angenommenen Aufgaben bleiben offen, soweit kein Einzelnachweis vorliegt.
## Grenzen und Bestandsschutz

- Windows-Interaktion, Bildschirmskalierung, Globaltasten bei laufendem Spiel, Tray, Audiogeräte, MP3 und echte Stimmen ausstehend. Die Fensterkorrektur ist noch nicht praktisch abgenommen. Sauerstoffwarnung im Hangar, Finanzansagen und Game.log-Rotation mit echten Situationen erneut prüfen. Bestehende Sauerstofflogik unverändert.
- Klangbibliothek speichert VoiceStudio-Parameter. Modellwahl, Sprache und separate Programmeinstellungen sind noch nicht Teil eines Gesamtprofils. Tonhöhe über Wiedergaberate beeinflusst die Dauer. Noch kein unabhängiger Equalizer, Modelltraining oder lokale Spracherkennung. Neue Stimmen und weitere Sprachsysteme einschließlich deutscher Alternativen erst nach Lizenz- und Modellprüfung. Keine Freigabe fremder Originalstimmen.
- Ergänzung T2.1 und offene T2-Punkte bleiben gültig. HUD-Automatik je Schiff, frei benannte vollständige Layoutgruppen, mehrere gleichzeitige Aufträge je Timerart und zusätzliche Ereignisregeln bleiben in Entwicklung. Kein künstlicher Horizont aus Steuereingaben. SDK-Aktionsketten bleiben gesperrt.
- DEPLOY.cmd und .github/workflows fehlen in der gelieferten Quellkopie. Im Hauptrepository erhalten. Keine Git-Synchronisierung, kein Push oder Release. Testprofil DesktopT22 getrennt. Test-DLL mit CLIN_DESKTOP_TRIAL kompiliert. Regulärer Build ohne Symbol nutzt das normale Profil.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.1 · 20.12.2026

| Aufgabe | Status | Umfang |
|---|---|---|
| T2-09 Erststart | Implementiert | Vier Schritte, Überspringen, Abschluss pro Profil und erneuter Start über Hilfe |
| T2-10 Hilfe | Implementiert | Eigener Menüpunkt, acht Themen, lokale Suche über mehrere Wörter |
| T2-11 AURORA Deutsch | In Entwicklung | Zuordnung eigener lokaler WAV- und MP3-Aufnahmen zu 45 festen Ansagen, Hörprobe, optionale Wiedergabe. Originaldateien und Nachweis der Nutzbarkeit fehlen. Kein frei sprechendes Modell. |
| T2-12 VoiceAttack | Implementiert | Acht optionale lokale CLIN-Befehle per Programmaufruf. Anleitung und Argumente in TESTSTART.txt. Windows-Praxis offen. |

Tutorial und Hilfesuche im frischen Profil testen. AURORA mit zulässiger Originalaufnahme vorhören und normale Ansage ohne Aufnahme gegenprüfen. VoiceAttack mit eigenem leerem Profil laut TESTSTART.txt testen. Danach offene T2-Arbeiten einschließlich Stimmprofilverwaltung und Warnsystemprüfung fortsetzen.

---

# CLIN Flight Assist 0.5.7 · Desktop T2 · Fehlerkorrekturen 1 · 20.12.2026

Als Nächstes TESTSTART.txt auf Windows ausführen. Widgetbewegung, aktive Layouts, Game.log nach Neustart und Hörvergleich mit HFC zuerst prüfen. Offene Arbeiten umfassen die vollständige Stimmprofilverwaltung mit Speichern unter und Migration, Copilot-Untermenüs, freie Rasteranordnung, Designabgleich und die aus T1 übernommenen Warn- und Sprachprüfungen. Keine Veröffentlichung ohne Benni.

---

# 0.5.7 Voice · Desktop T1 · 20.12.2026

Zuerst Windows-Start und zweite Instanz sowie Stimmtest nach TESTSTART.txt. Bei Problemen genaue Modell-ID und Fehler aus der Aktivierungsprobe erfassen. Den Hangarfall mit einer zeitlich passenden SDK-Aufzeichnung erneut prüfen. Weitere Arbeit an dynamischen Ansagen, Telemetrie, Anzeigen und Bedienung gemäß Master G/H. Desktop-Vorschau unabhängig testen. Vor einem Ingame-Test aktuelle RSI-Regeln und Kompatibilität prüfen. Anschließend normaler Windows-Build und Regression mit gesicherten Bestandsdaten. Keine Veröffentlichung ohne Benni.

---

# 0.5.7 · 19.12.2026

Als Nächstes unter Windows den Start mit HFC und einer zweiten Stimme getrennt prüfen. Kurzen Sprung, abgebrochenen Sprung, Alarm während der Ansage, Import und Neustart prüfen. Rückmeldung von RSI abwarten.

---

# 0.5.6 · 19.12.2026

Im Windows-Test Kopfzeile, Fenster, Taskleiste, Tray und EXE prüfen. Setup mit Inno Setup bauen und das Symbol am Installer kontrollieren.

---

# 0.5.5 · nächste Schritte

Zuerst am Windows-PC mit aktiver SDK-Verbindung eine bekannte Zahlung, den Traybetrieb, Neustart und eine überlappende SDK-Aufnahme prüfen. Anschließend die Flugüberwachung und bisherigen Checklisten testen. Für eine automatische Erkennung von Transferpartnern und Gründen sind eindeutige Datenbeispiele nötig. Flight Procedures und zugehörige Gerätebelegungen sind auf Wunsch deaktiviert. Ältere Pläne dazu ruhen. Vor einem Release ist der Abgleich mit dem tatsächlichen Git-Stand erforderlich.

---

# Nächste Schritte

1. 0.5.4 mit dem tatsächlichen main abgleichen. Nur kompatible Änderungen übernehmen. Windows-Test aus START_0.5.4.txt durchführen. Zwei baugleiche Joysticks, Taste während Chat, Gerätewechsel, Hintergrundbetrieb, Sprachpriorität, Neustart und Rückkehr zur Vorversion prüfen.
2. Mehr Flüge anderer Schiffe und echte Hindernisse gegen den PROX-Filter testen. Kontrollierten Tiefflug und Absetzen automatisch nur bei hinreichender Evidenz erkennen. Zusätzliche Phasen für Notfälle und Andocken validieren.
3. Neue Texte vollständig lokalisieren. Optionale Vorlagen pro Sprache und Profil, Geräteerkennung, grafisches Anlernen, individuelle Zustandsansagen, zusätzliche Bedingungen und schiffsspezifische Boost- und Türregeln erweitern. Profilwechsel und Standardwiederherstellung testen.
4. Missionen über mehrere Aufträge, begründete Zuordnungen, Statistiken nach Organisation, Blaupausenkategorien, sortierbare Ansichten und gemeinsame Ereignisdaten mit der bestehenden Finanzansicht weiterführen. Muster erst nach echtem Nachweis aktivieren.
5. Automatisierte Windows-UI- und Installer-Tests einschließlich fehlender Prüfsumme, Abbruch und Versionsvergleich. Optionale vollständige Sicherung und Wiederherstellung über Modulgrenzen. Freigabe vor Veröffentlichung einholen.

Alle noch offenen Punkte des Masterdokuments bleiben angenommen. Aktive Spielaktionen gesperrt lassen.

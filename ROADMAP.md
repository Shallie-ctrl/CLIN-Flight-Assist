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

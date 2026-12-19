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

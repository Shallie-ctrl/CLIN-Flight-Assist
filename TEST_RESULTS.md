# 0.5.6 · 19.12.2026

Release-Publish für win-x64 erfolgreich. Alle 223 Prüfungen mit beiden Telemetrieaufnahmen und Game.log bestanden. Die EXE enthält die Originalbilddaten für 16, 20, 24, 32, 48, 64 und 256 Pixel. Kein Bild des alten Symbols in der EXE. Die WPF-DLL enthält die unveränderte Schiff-ICO und keine Horizont-ICO. Setup.iss verweist auf die Schiff-ICO. Inno Setup und Windows-Oberfläche hier nicht ausgeführt.

---

# Teststand 0.5.5 · 19.12.2026

.NET 8.0.408 unter Linux. WPF Release für win-x64 ohne Fehler und Warnungen kompiliert. Eigenständiges Publish erfolgreich. Keine Ausführung im Windows-Desktop.

220 Prüfungen ohne Aufzeichnungen, 223 mit zwei privaten JSONL-Dateien und einer Game.log bestanden. Die erste Aufnahme enthält eine stabilisierte Änderung um +23.625 aUEC, die zweite keine. Die Flugregeltests liefern bei beiden Aufnahmen weiterhin null gefilterte PROX-Ansagen. Eine eindeutige Hangargenehmigung erkannt.

14 neue Finanzprüfungen decken Konfigurationsübernahme, Speicherung, Neustart, Sicherung, Deduplizierung, manuelle Buchung, Korrektur und defekte Daten ab. Sie testen die Datenlogik. Oberfläche, Speicherrechte am Ziel-PC, Startdatei, Live-Überweisung, Tray und Inno Setup bleiben praktisch zu prüfen. Alte Tests der deaktivierten Kernklassen bleiben im Testprojekt. REGELTESTS.txt enthält die automatische Ausgabe ohne Spielaufzeichnungen.

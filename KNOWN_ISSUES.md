# 0.5.6 · 19.12.2026

Bereits angeheftete Verknüpfungen können eine frühere EXE öffnen oder ihr Symbol behalten. Zuerst die Version prüfen und bei Bedarf die richtige laufende Anwendung neu anheften.

---

# 0.5.5 · Grenzen

Kein Windows- oder Ingame-Lauf in dieser Umgebung. Der Saldo enthält keine Einzelbelege. Kurz aufeinanderfolgende Zahlungen können als Nettoänderung erscheinen. Datenlücken und Spielerwechsel setzen die Basis zurück. Frühere Zahlungen können nur über gespeicherte Aufnahmen oder manuelle Einträge ergänzt werden. Ein lokales Buch pro Windows-Benutzer, daher bei mehreren Spielkonten getrennte Exporte vorsehen. Keine parallelen CLIN-Instanzen verwenden.

Überlappende Importsätze werden anhand des Schlüssels und bei verschiedenen Quellen zusätzlich anhand der Kontostände innerhalb von 1,5 Sekunden verglichen. Bei alten Journaleinträgen liegt nur die Differenz vor. Dadurch sind Zuordnungen in Grenzfällen unsicher. JSON-Import ergänzt vorhandene IDs und überschreibt keine lokalen Korrekturen. Große Bücher können beim Speichern kurz die Oberfläche beanspruchen. Der Privatmodus blendet den Saldo aus, der Finanzreiter zeigt weiterhin die Historie. Ausgeschaltete Erweiterungen pausieren die automatische Buchführung. Frühere Hinweise zu Gerätebelegung und getrenntem Finanzjournal gelten für 0.5.4.

---

# Grenzen des Teststands

- Eine echte Kollision im langsamen Hangarflug kann durch den PROX-Filter akustisch ungemeldet bleiben. Die Quelle liefert keine Richtung. Rohwert im Telemetrie-Reiter beachten. Filter und einzelne Phasen sind abschaltbar. Ohne gültige Höhe gibt es keine verlässliche Zeit bis zum Bodenkontakt.
- Die Windows-Oberfläche, die beiden Joysticks, WAV, Sprachausgabe und Inno Setup wurden hier nicht ausgeführt. Neue Dialoge und Standardansagen sind deutsch. Das bestehende Sprachprofil bestimmt die Stimme. Manche dynamischen Texte benötigen eine Windows-Stimme.
- Tasten sind standardmäßig aus. WinMM-Gerätenummern sind keine stabilen Seriennummern. CLIN kann den Spielchat nicht sicher erkennen. Auch dort können aktivierte Kürzel die interne Liste bedienen. Es gehen keine Eingaben ins Spiel.
- Ohne bestätigte Landung oder gültige Höhe bleibt die Standard-Rampenaufforderung gesperrt. Einzelne Türen, Lichter und Rampen manuell prüfen. Bei deutschem ATC-Text erkennt der Leser nur die belegte Schreibweise. Er startet am Dateiende. Bei langen Unterbrechungen ist eine lückenlose Erfassung nicht garantiert.
- JSON-Journal und bisherige Finanzverwaltung bleiben getrennt. Bei sehr großen Journalen kann Speichern die Oberfläche kurz verzögern. Der Privatmodus blendet die Missions- und Saldoanzeige der Übersicht aus. Journal und Inspector sind eigene Datenansichten. Bei privater Nutzung diese nicht streamen.
- Der Test greift wie die bestehende Anwendung auf das Benutzerprofil zu. Die neue Konfiguration und das Journal haben eigene Dateien. Bei beschädigter Datei vorher eine Kopie sichern. Die Update-Sicherung umfasst JSON-Dateien, keine Sprachmodelle oder Anmeldedaten. Das Setup ist unsigniert.

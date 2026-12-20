# CLIN Flight Assist – Verbindliche Master-Ergänzung Desktop T2

Stand: 20.12.2026 · Ergänzung 02 · Ziel: v0.5.7 Desktop T2

## 1. Geltung und Arbeitsauftrag

Diese Datei ergänzt `CLIN_MASTER_UEBERGABE.md` und `CLIN_MASTER_UEBERGABE_T1.md`, ersetzt sie nicht. Alle bisherigen angenommenen Anforderungen bleiben gültig. Bei Widersprüchen gelten die neuesten ausdrücklich angenommenen Entscheidungen; Bestandsschutz und Sicherheitsregeln bleiben uneingeschränkt verbindlich. Historische Statusangaben sind keine aktuellen Testergebnisse.

Bei jedem neuen Chat Master, sämtliche neueren Ergänzungen, Projektdokumentation und tatsächlichen Quellcode prüfen. Künftige Ergänzungen fortlaufend nummerieren und datieren. Keine erneute Diskussion angenommener Entscheidungen. Bei „Weiter“, „Code weiter“, „Dann los“ oder Programmierauftrag tatsächlich am aktuellen Code arbeiten, testen und verwendbare Dateien oder Patches liefern. Die bisherige Programmierfreigabe gilt für den angenommenen Entwicklungsumfang; diese Dokumenterstellung selbst ist kein Codeänderungsauftrag. Keine Veröffentlichung ohne ausdrückliche Freigabe.

**BESTANDSSCHUTZ HAT OBERSTE PRIORITÄT.** Keine Neuerfindung der Anwendung, keine unnötigen Refactorings, keine Entfernung funktionierender Systeme, Regler, Daten oder Einstellungen. Oberfläche und Bedienung verbessern, vorhandene Fachlogik erhalten und nachgewiesene Fehler gezielt korrigieren.

## 2. Ausgangsstand und Nachweise

- Letzte bestätigte Veröffentlichung: v0.5.6, Commit `951b788`, Branch main, Tag v0.5.6. Repository `https://github.com/Shallie-ctrl/CLIN-Flight-Assist`, lokaler Ordner `C:\CLIN-Flight-Assist`.
- Aktuelle unveröffentlichte Testversion: v0.5.7 Desktop T1. Arbeitsbasis `CLIN-0.5.7-Desktop-T1-Quellcode.zip`, `CLIN-T1-Update.zip`, `CLIN_MASTER_UEBERGABE_T1.md`. Nicht auf v0.5.6 oder Voice zurückfallen. Tatsächlichen Git-Stand vor Übernahme abgleichen.
- T1 startet laut Benutzer-Screenshot unter Windows. Startansage zeigt Piper HFC. Widget-Vorschauen und abgedocktes Gruppenfenster sind sichtbar. Das ist keine vollständige Funktionsabnahme.
- T1-Dokumentation berichtet 298 bestandene Prüfungen mit externen Aufzeichnungen (294 ohne), davon 46 neu, gegenüber 252 im Ausgangsstand. Direkte Roslyn-Kompilierung unter Linux mit vorhandenen Windows-Assemblies und WPF-Ressourcen; kein frischer regulärer MSBuild-Publish oder Installerlauf. Keine WPF-Interaktion oder akustische Qualität durch diese Tests nachgewiesen. Diese Ergänzung führt keine neuen Tests aus.
- T1-Quellkopie enthält laut Übergabe nicht DEPLOY.cmd und .github/workflows. Infrastruktur im Hauptrepository unbedingt erhalten. BUILD_WINDOWS.cmd, BUILD_INSTALLER.cmd, DEPLOY.cmd, Installer-AppId, Updatepfade und GitHub Actions nicht ersetzen.
- Separate Testkopie und getrenntes Benutzerprofil erhalten; keine Produktivdaten überschreiben. Kleine Updatepakete bevorzugen, da vollständige Windows-Archive zuvor Speicher-/Downloadprobleme verursachten.

## 3. T1-Praxistests und verbindliche T2-Fehlerliste

| ID | Beobachtung | Status vor T2 |
|---|---|---|
| T2-01 | Widgets trotz deaktivierter globaler und individueller Sperre nicht verschiebbar; Klick landet im Spiel | In Entwicklung – Fehler durch Benutzer bestätigt, Ursache offen |
| T2-02 | Auswahl eines anderen Instrumentenlayouts verändert Ansicht nicht | In Entwicklung – Fehler gemeldet, Ursache offen |
| T2-03 | Klangprofilwechsel ohne hörbare Veränderung | In Entwicklung – Fehler gemeldet, Ursache offen |
| T2-04 | Game.log muss erneut manuell gewählt werden | Angenommen – Pfadspeicherung und Erkennung verbessern, Ursache offen |
| T2-05 | Abgedockte Fenster haben weiße Windows-Titelleiste, weiße Buttons und große Leerflächen | Angenommen – Darstellung korrigieren |
| T2-06 | Stimmeinstellungen unübersichtlich, globale und individuelle Regler vermischt | Angenommen – neu strukturieren |
| T2-07 | Individuelles Tempo zunächst nicht veränderbar | Funktionsprüfung durch Benutzer bestanden nach Entfernen von „Globales Tempo übernehmen“; kein bestätigter Defekt, Bedienhinweis verbessern |
| T2-08 | Manuelle Flugphasen-Schaltflächen stören normale Bordcomputeransicht | Angenommen – Automatik in den Vordergrund |

Alle genannten Korrekturen und Erweiterungen sind angenommen, nicht bereits implementiert. Die Fehlerursachen dürfen erst nach Codeprüfung als bestätigt gelten.

## 4. Telemetrie, Navigation und abgedockte Fenster

Verbindliche Designreferenz ist das vom Benutzer ausgewählte erste Telemetrie-Mockup (Projektbild `Futuristisches Telemetrie-Dashboard im Weltraum.webp`, Zuordnung visuell prüfen). Dunkles hochwertiges CLIN-Cockpit, Originalbranding, CLIN-Farbe #897257, abgenommenes Raumschiff-Icon `CLIN_FlightAssist_Ship.ico`. Keine weiße Windows-Standardoptik. Andere Mockups dienen als gestalterische Orientierung, nicht als Nachweis verfügbarer Funktionen.

- Einklappbare Seitennavigation mit Symbolen: Cockpit, Telemetrie, Bordcomputer, Copilot, Schiffsprofile, Widgets, Verwaltung, Diagnose, Einstellungen. Kompakte Verbindungs-/Statusleiste, keine unnötigen Leerflächen. SDK-Inspector bleibt getrennt von verständlicher grafischer Telemetrie.
- Layoutwechsel muss sofort sichtbar sein, auch offline. Standard, Cockpit, Landing, Quantum, Systeme, Minimal und Benutzerdefiniert mit unterschiedlichen sinnvollen Instrumentenzusammenstellungen. Fehlende Werte als „—“, niemals simulierte Live-Daten.
- Instrumente frei verschieben, skalieren, sperren, hinzufügen, entfernen, gruppieren, einzeln oder gemeinsam abdocken, wieder andocken, Gruppen auflösen. Modulbibliothek, Layoutspeicherung, schiffsspezifische Layouts, Standard wiederherstellen, eigene Layouts beim Wechsel erhalten. Vollbild und zweiter Monitor. Bestehende Live-Diagramme erhalten und ausbauen; Zeiträume 30 s, 1/5/15 min und gesamte verfügbare Aufzeichnung, auswählbare Datenreihen, sinnvolle Einheiten. Speichergrenzen transparent machen.
- Abgedockte Fenster ohne Windows-Titelleiste; dezenter CLIN-Rahmen, dunkler Hintergrund, Größe passend zum Inhalt. Verschieben direkt über Moduloberfläche, Größenänderung an Rändern/Ecken, optional immer im Vordergrund. Einheitliche Symbole für Sperren und Andocken. Bedienleiste nur im entsperrten Bearbeitungsmodus. Gesperrt ausschließlich Instrumente, keine störenden Buttons oder Leerflächen. Einzelmodule und Gruppen gleich behandeln.
- Alle Fenster teilen dieselbe Telemetrieverbindung und denselben Datenzustand; auch bei minimiertem Hauptfenster/Traybetrieb. Keine zusätzliche Instanz oder Buchung.
- Fluglage, Schildsegmente, Verbrauch, Zielinformationen und weitere Daten nur bei bestätigter SDK-Verfügbarkeit; keine erfundenen Messwerte. Freies Raster, DPI, Monitorwechsel, Langzeitverläufe und Vollbild sind laut T1 noch nicht vollständig geprüft/umgesetzt.

## 5. Widgets – Funktion und Bedienung

Quantum Travel und lokale Windows-Uhr (24h, automatische Sommer-/Winterzeit) behalten unabhängig die Layouts A/B/C/Aus. Quantum: Restzeit, Fortschritt, optional Flugzeit, Gesamtdauer, Ankunft und Restdistanz gemäß Layout und Datenverfügbarkeit. Uhr: optional Sekunden, Datum und Wochentag. Automatische Anzeige beim Quantum-Start und Ausblenden am Ende, nur im Spiel optional, Monitorwahl, Hierher holen, Hotkeys und globale Sichtbarkeit erhalten.

### Verschieben und Sperren (T2-01, höchste Bedienpriorität)

- „Alle sperren“ fixiert alle Widgets und leitet Klicks durch. „Alle entsperren“ hebt alle Sperren auf; danach einzelne Widgets optional wieder sperren. Globale und individuelle Zustände klar sichtbar und widerspruchsfrei.
- Zentraler Button „Widget-Positionen bearbeiten“: aktivierte Widgets anzeigen, temporären Bearbeitungsrahmen und greifbare Fläche bereitstellen, Klickdurchleitung vorübergehend deaktivieren. Direkte Bewegung mit gedrückter linker Maustaste, auch bei transparentem Hintergrund und ohne Rahmen. Freier Monitorwechsel. Position automatisch speichern; Bearbeitung beenden und wieder sperren möglich. Temporäre Rahmen verschwinden.
- Fensterstile, Hit-Testing, Mausereignisse, Capture und Fokusverhalten im tatsächlichen Code prüfen. Ursache nicht vorab behaupten. Keine Eingaben ins Spiel injizieren. Nach erneutem Entsperren muss das Widget sofort wieder greifbar sein.

### Darstellung und integrierte Vorschau

- Rahmen, Hintergrund, Symbol und Überschrift separat ein-/ausschaltbar, insbesondere symbolfreie Minimal-/Kompaktvarianten. Reine Uhrzeit ohne Rahmen, Symbol oder Hintergrund möglich.
- Schieberegler statt Plus-/Minus-Tasten: Größe/Schriftgröße mit Prozentanzeige, getrennte Schrift- und Hintergrunddeckkraft, Schriftfarbe inklusive Original-CLIN-Farbe. Schrift bei 100 % sichtbar, während Hintergrund 0 % sein kann. Einstellungen je Widget dauerhaft speichern.
- Eigener Live-Vorschaubereich im Programm neben den Einstellungen. Jede Änderung sofort sichtbar. Keine externen Vorschaufenster als einzige Vorschau; separates Desktopfenster für tatsächliche Positionierung. Beispieldaten deutlich als Vorschau kennzeichnen. Zurücksetzen ermöglichen.
- Ingame-Overlay nur als zulässiges externes Windows-Fenster, keine DLL-Injection, Spielspeicherzugriffe oder Anti-Cheat-Umgehung. Kompatibilität und aktuelle RSI-Regeln vor Ingame-Freigabe prüfen; Desktop-Vorschau unabhängig nutzbar. Keine Garantie für exklusiven Vollbildmodus.

## 6. Game.log (T2-04)

Einmal ausgewählten Pfad automatisch dauerhaft speichern. Beim Start gespeicherten Pfad überwachen; bei fehlender Datei warten oder erneut suchen. Übliche Star-Citizen-Installationsverzeichnisse erkennen, LIVE/PTU/EPTU unterscheiden, manuelle Auswahl weiterhin möglich. Keine unkontrollierte Auswahl einer anderen Spielversion. Spielneustart, Dateineuanlage, Rotation und Updates robust behandeln. Status Aktiv/Wartet auf Spielstart/Nicht gefunden samt Pfad und Spielversion anzeigen.

Bestehende Log-Auswertung erhalten. Alte Einträge, bereits verarbeitete Ereignisse und Hangarfreigaben nicht erneut melden. Wiederöffnung eines bereits zugewiesenen Hangars ist keine neue Freigabe. Teilzeilen, Dateirotation und Neustart testen. Keine erfundenen ATC-Ereignisse. Pfad im Testprofil und regulären Profil getrennt korrekt persistieren.

## 7. Copilot – vollständige Neustrukturierung (T2-03/06/07)

Alle vorhandenen Regler und Möglichkeiten bleiben erhalten. Untermenüs:

| Bereich | Inhalt |
|---|---|
| Ansagen | Aktivieren/deaktivieren, Kategorien, einzelne Ansagen bearbeiten |
| Stimmenauswahl | Synthesizer, Modell, Sprache, Ersatzstimme, direkte Hörprobe |
| Klangprofil | Globale Grundwerte und Klangeffekte, direkte Hörprobe |
| Aussprache | Individuelle Texte, IPA, Testwerte, Ansageregler |
| Wörterbuch | Globale Aussprachekorrekturen |
| Stimmprofile | Benannte eigene Profile verwalten |

### Klangprofil und Fehlerbehebung

Original, Flight Computer, Starship, Radio, Custom erhalten. Grundwerte Tempo, Tonhöhe, Lautstärke; Effekte Effektstärke, Echo, Filter und alle vorhandenen weiteren Regler sinnvoll gruppieren. Nicht relevante Regler ausgrauen oder einklappen, nicht entfernen. Zahlenwerte sichtbar. Direkte Hörprobe mit wählbarer Ansage und frei eingegebenem Testtext, Stoppen, Original/bearbeitet vergleichen, aktives Modell und Profil anzeigen, ungespeicherte Änderungen kennzeichnen. Speichern, Speichern unter, Zurücksetzen direkt erreichbar.

Profilwechsel muss hörbar wirken, ohne vorher zu speichern. Prüfen, ob UI-Werte an Audioverarbeitung gelangen, Effektkette angewendet wird, Cache alte Effekte festhält, Vorschau ungespeicherte Werte übernimmt und Live-Ansagen dieselbe Verarbeitung nutzen. Cache bei relevanten Änderungen korrekt invalidieren oder Roh-Audio erneut verarbeiten. Gespeicherte Werte nach Neustart wiederherstellen. Keine Behauptung akustischer Abnahme ohne Hörtest. Falls freier Piper-Text eSpeak NG benötigt, Abhängigkeit prüfen und verständlich anzeigen; kein stiller Windows-Fallback.

### Individuelle Ansagebearbeitung

Kategorie, Ansage, Sprache, dynamischer Testwert mit Einheit, eigener Text, IPA, Platzhalter ({duration}, {m}, {text} und vorhandene weitere), individuelle Pause, Tempo, zusätzliche Tonhöhe, relative Lautstärke. Globale und individuelle Werte eindeutig unterscheiden; Übernahme globaler Werte für Tempo/Tonhöhe/Lautstärke verständlich anbieten. Bei globaler Übernahme Regler ausgrauen und tatsächlich wirksamen Wert anzeigen. Beim Abwählen sofort freigeben. Vorhören/Stoppen, Speichern, Zurücksetzen, Verwerfen. Bestehende Semantik relativer Werte und persönliche Einstellungen bei Migration erhalten.

### Eigene Stimmprofile

Mitgelieferte Originalprofile schreibgeschützt. Eigene Profile unter frei gewähltem Namen speichern, neu erstellen, duplizieren, umbenennen, löschen, importieren/exportieren. „Speichern“ aktualisiert nur das gewählte eigene Profil; „Speichern unter“ erstellt unabhängige Kopie. Originalmodelle nicht verändern. Profile enthalten Modell, Sprache, Tempo, Tonhöhe, Lautstärke, Effekte, Pausen, individuelle Ansagetexte, IPA, Wörterbuch und Ansageparameter. Bestehende Konfiguration verlustfrei übernehmen; keine stillen Überschreibungen. Aktives Profil eindeutig anzeigen. Profilwechsel, Export/Import, Neustart und Schutz vor Namenskollisionen testen.

### Allgemeine Gestaltungsregeln (gesamte Anwendung)

Kompakte Regler mit sichtbaren Zahlen, sinnvolle Gruppen, wenig Scrollen, einklappbare erweiterte Einstellungen, deaktivierte Optionen sichtbar ausgrauen, Hörproben bei den zugehörigen Einstellungen, einheitliche Symbole und Schaltflächen, keine unnötigen Dopplungen. Funktionsumfang nicht reduzieren.

## 8. Bordcomputer und Flugphasen (T2-08)

Automatische Flugphasenerkennung als Standard. Erkannte Phase im Cockpit und in der Telemetrie anzeigen. Manuelle Auswahl aus der normalen Bordcomputeransicht in „Erweiterte Einstellungen“ verschieben; Normal, Start, Landung, Durchstarten, Absetzen, Aufnahme, Schweben, Tiefflug, Andocken, Abdocken erhalten. Manuelle Übersteuerung eindeutig anzeigen, jederzeit zur Automatik zurückkehren. Bestehende Flugphasenerkennung und Warnfilter prüfen, keine unbelegten Phasen erkennen. Echte Gefahrenwarnungen bleiben aktiv. Keine Spielsteuerung durch diese Modi. Flight-Procedures-Reiter und Makro-/Eingabeüberwachung bleiben wie vereinbart deaktiviert.

## 9. Offene T1-Aufgaben bleiben verbindlich

- Sauerstoff-Fehlwarnung im Hangar: T1-Schutzfilter implementiert, konkreter Hangarfall nicht reproduziert. Vorhandene Replays zeigen 100 % Sauerstoff. Zeitlich passende Aufzeichnung prüfen; ungültige/fehlende Werte und kurze Einbrüche filtern, echte kritische Zustände auch im Hangar warnen. T1-Bestätigungsfilter kann um ein Messintervall verzögern; persistent falsche Werte weiterhin möglich. Keine pauschale Stummschaltung.
- Alle neun Warnbereiche prüfen: Sauerstoff, Wasserstoff, Quantum-Treibstoff, Schilde, Triebwerke, Energie, PROX/Kollision, Höhe, Sinkrate. T1 hat erste Prüfung und Regression, keine vollständige Praxisabnahme. Keine unnötigen Schwellenänderungen.
- Kontostand/Geldtransfer: T1 direkte Piper-Lautschrift und Millionengruppen für Standardansage implementiert; akustische Abnahme offen. Beispiel 1.309.854 Credits. Gewählte Stimme und Klangprofil für alle statischen/dynamischen Ansagen, keine stille Microsoft-Zira-Ausgabe. Windows-Ersatz nur ausdrücklich erlaubt. Zahlen für Beträge, Höhe, Distanz, Geschwindigkeit, Prozent, Zeit korrekt sprachabhängig ausgeben. Buchungswerte unverändert lassen. Keine erfundenen Transferpartner/Gründe.
- Nicht nutzbarer zusätzlicher Synthesizer: genaue Modell-ID und Fehler erfassen, Download, Dateien, Abhängigkeiten, Aktivierungsprobe, Engine-Auswahl und Fallback prüfen. HFC erhalten. T1 enthält keine ONNX-Modelle im Quellpaket. Touchdown-Aussprache noch nicht abgenommen.
- Abgenommene HFC-Standards: VTOL `ˈviːtɑːl`, Enabled `ɛnˈeɪɪbəld`, Disabled `dɪsˈeɪɪbəld`; vollständige Phrasen `ˈviːtɑːl ɛnˈeɪɪbəld.` und `ˈviːtɑːl dɪsˈeɪɪbəld.`. Persönliche Overrides schützen. Keine neue Touchdown-Variante als abgenommen ausgeben.
- Quantum: standardmäßig genau eine geschätzte Reisezeitansage zu Beginn, keine wiederholte Restzeit-/Enddaueransage standardmäßig. Bestehende visuelle Werte, Schalter und Prioritätswarteschlange erhalten. Abbruch nicht als Ankunft melden.
- Single Instance: T1 Mutex und Aktivierungsereignis implementiert, Windows-Praxistest offen; ältere Versionen ohne Sperre bleiben unabhängig. Zweitstart, Tray-Wiederherstellung, Neustart nach Absturz, keine doppelte SDK-Verbindung/Buchung prüfen.
- RSI-Anfrage zur originalen Bordcomputerstimme wurde versendet. Antwort offen; Originalaufnahmen, Cloning und Verteilung ohne geklärte Erlaubnis gesperrt. Automatische SDK-Aktionsketten ebenfalls gesperrt.

## 10. Empfohlene Umsetzungsreihenfolge und Abnahme

1. T1-Quellcode und Dokumentation gegen aktuellen Stand prüfen, Baseline-Tests ausführen, Backup und getrennte Testdaten sicherstellen.
2. Widget-Hit-Testing/Sperren, Layoutwechsel und Klangprofilwirkung reproduzieren und korrigieren. Game.log-Persistenz prüfen und ergänzen.
3. Offene Warn-/Sprachfehler bearbeiten, unabhängige Aufgaben bei Blockaden fortsetzen.
4. Abgedockte Fenster, Widget-Verwaltung, Copilot/Stimmprofile, Flugphasen und gesamte Navigation/Optik modular überarbeiten.
5. Regression und regulären Windows-Build durchführen, separate T2-Testkopie mit Rückweg bereitstellen. Keine automatische Veröffentlichung.

Abnahmetests: Widget A/B/C/Aus jeweils für Uhr und Quantum, Sperren/Entsperren mehrfach, transparente Fläche, mehrere Monitore/DPI, Neustart; Layoutwechsel offline/online, Gruppen, Wiederandocken, Speichern; Game.log Neustart/Rotation/Teilzeile/keine doppelten Ereignisse; Klangprofile und Regler mit identischem Testtext, Originalvergleich, ungespeicherte Vorschau, Live-Ansagen, Profile und Datenmigration; Warnungen mit gültigen/ungültigen Werten und realen Gefahren; Single Instance, Tray, Finanzdaten, Checklisten, Missionen, Updates und Installer. Automatische Tests, Windows-Praxis und Benutzerabnahme separat ausweisen. Keine erfundenen Testergebnisse.

Nach jedem Entwicklungsblock `CLIN_MASTER_UEBERGABE.md` (bzw. aktuelle nummerierte Ergänzung mit eindeutiger Referenz), `PROJECT_STATUS.md`, `ROADMAP.md`, `CHANGELOG.md`, `KNOWN_ISSUES.md`, `SDK_CAPABILITIES.md`, `TEST_RESULTS.md` konsistent aktualisieren. Status ausschließlich nachvollziehbar: Vorgeschlagen, Angenommen, In Entwicklung, Implementiert, Getestet und abgenommen, Blockiert, Nicht unterstützt, Verworfen. Fehlerberichte zusätzlich kennzeichnen. Fehlende Dateien, Einschränkungen, geänderte Dateien, Testergebnisse und nächste Schritte offenlegen.

Diese Ergänzung dokumentiert die angenommenen T2-Anforderungen und die bisherigen Benutzerbeobachtungen. Keine T2-Quellcodeänderung, kein neuer Build, keine neue Testausführung. Die Reihenfolge in Abschnitt 10 ist eine empfohlene Arbeitsorganisation, keine zusätzliche Produktentscheidung.

**CLIN Flight Assist wird weiterentwickelt und nicht neu erfunden. BESTANDSSCHUTZ HAT OBERSTE PRIORITÄT.**

# CLIN Flight Assist – Verbindliche Master-Ergänzung nach Desktop T2.1

Stand: 20.12.2026 · Ergänzung 03 · Arbeitsbasis v0.5.7 Desktop T2.1 (unveröffentlicht)

## 1. Geltung und Bestandsschutz

Diese Datei zusätzlich zu `CLIN_MASTER_UEBERGABE.md`, `CLIN_MASTER_UEBERGABE_T1.md` (sofern vorhanden) und `CLIN_MASTER_ERGAENZUNG_T2.md` verwenden. Keine dieser Dateien ersetzen. Neuere ausdrücklich angenommene Entscheidungen haben bei Widersprüchen Vorrang. Alle übrigen Anforderungen, insbesondere offene T2-Aufgaben, bleiben gültig.

**BESTANDSSCHUTZ HAT OBERSTE PRIORITÄT.** Funktionierende Systeme, Benutzerdaten, Aussprachekorrekturen, Layouts, Einstellungen und Infrastruktur erhalten. Keine unnötigen Refactorings. Bei neuem Chat zuerst alle Übergaben, aktuelle Dokumentation und tatsächlichen Quellcode prüfen. Bei „Weiter“, „Code weiter“, „Dann los“ tatsächlich programmieren, testen und verwendbare Dateien/Patches liefern. Diese Ergänzung allein ist kein neuer Build und kein Deployment.

## 2. Ausgangsstand und aktuelle Abnahmen

- Letzte bestätigte Veröffentlichung v0.5.6, main, Commit 951b788. Repository https://github.com/Shallie-ctrl/CLIN-Flight-Assist, lokal C:\CLIN-Flight-Assist. Keine ungefragten Pushes, Tags oder Releases.
- Aktuelle Benutzer-Testversion: TEST / DESKTOP T2.1. Nicht auf T1, Voice oder v0.5.6 zurückfallen. Neueste Pakete: `CLIN-0.5.7-Desktop-T2.1-Quellcode.zip`, `CLIN-0.5.7-Desktop-T2.1-Testkopie.zip`. Falls nicht verfügbar, aus Library/Projekt beschaffen oder Benutzer um aktuelle Quelle bitten; keine ältere Version als aktuelle ausgeben.
- Historisch berichtet: T2 318 automatische Prüfungen, T2.1 337, jeweils kompiliert. Keine neuen Tests durch diese Übergabe. Regulären Windows-Build und praktische Abnahme separat nachweisen. T2.1-Quelle ist bei Erstellung dieser Ergänzung nicht im lokalen Arbeitscontainer vorhanden; Implementierungsangaben sind daher historische Berichte, keine erneute Codeverifikation.
- **Getestet und abgenommen:** Instrumentenlayout-Wechsel funktioniert laut Benutzer. Widget-Verschieben per Maus funktioniert laut korrigiertem Benutzerbericht. Bestehende Widget-Steuerung einschließlich Sperrlogik nicht unnötig ändern. Vorgeschlagene X/Y-Positionsregler und Koordinateneingabe sind ausdrücklich nicht mehr erforderlich (verworfen). Keine erneute Reparatur des abgenommenen Verschiebens ohne neuen Fehlernachweis.
- **Fehler weiterhin vorhanden:** Weißer nativer Windows-Titelbalken im vollständig abgedockten Telemetriefenster (Screenshot T2.1). Frühere Korrektur nicht vollständig abgenommen. Alle Fensterarten prüfen: gesamte Telemetrie, einzelne Module, Modulgruppen. Einheitlicher dunkler CLIN-Fensterrahmen, keine weiße Standardleiste; Verschieben, Skalieren, Minimieren, Maximieren, Schließen, Andocken, Positions-/Größenspeicherung erhalten. Gesperrte Instrumentenansicht ohne störende Bedienelemente gemäß T2.
- Erststart-Tutorial, erneuter Aufruf und durchsuchbarer Menüpunkt Hilfe laut T2.1 implementiert; praktische Abnahme offen. Beibehalten und mit allen neuen Funktionen aktualisieren. Tutorial überspringbar, keine Wiederholung bei jedem Start, keine Änderung bestehender Einstellungen ohne Zustimmung.
- Klangprofilwirkung: T2 berichtete unterschiedliche Audiosignale für fünf Profile; tatsächliche HFC-Hörprüfung und Live-Ansagen weiterhin offen. Game.log-Pfadspeicherung/Suche laut T2 implementiert, Praxisprüfung offen. Automatische Flugphasen und weitere T2-Verbesserungen laut T2 teilweise umgesetzt; genaue Abdeckung im Code prüfen.
- Alle offenen T2-Aufgaben bleiben verbindlich: insbesondere Sauerstoff-Fehlwarnung im Hangar, zusätzliche Warnsystemprüfung, falsche Windows-Stimme bei Kontostand/Geldtransfer, Zahlen-/Zeitaussprache, nicht nutzbarer zusätzlicher Synthesizer, vollständige Copilot-Neustrukturierung, benannte Stimmprofile, Designangleichung, gruppierbare/abdockbare Telemetrie. Keine pauschale Abnahme.

## 3. Kostenlose Stimmen und externe Systeme

Ausschließlich dauerhaft kostenlose, lizenzrechtlich zulässige Stimmen und Sprachmodelle. Keine Kaufpflicht, Abonnements, kostenpflichtigen APIs, zeitlich begrenzten Demos oder versteckten Kosten. Möglichst offline, ohne externe Konten. Modelllizenzen, Attribution, Weitergaberechte und technische Kompatibilität einzeln prüfen und dokumentieren. Modelle bei Bedarf herunterladen, Installer nicht unnötig vergrößern. HFC bleibt Standard; vorhandene Benutzerwahl bleibt erhalten.

AURORA (kostenpflichtiges Paket) einschließlich Demo ist verworfen. Spezielle AURORA-Integration und Menüpunkt „AURORA + VoiceAttack“ gezielt entfernen. Keine Originalaufnahmen mitliefern oder unzulässig verwenden. Eventuelle lokale Benutzerdateien nicht löschen. VoiceAttack-Oberfläche entfernen, bestehende optionale lokale CLIN-Befehlsschnittstelle ohne Kaufpflicht erhalten; kein VoiceAttack-Zwang. Schnittstelle nur für CLIN, keine Spielaktionen. Eigene kostenlose lokale Spracherkennung als Machbarkeitsprüfung aufnehmen, nicht als implementiert darstellen.

### Akustisch vom Benutzer akzeptierte Piper-Stimmen

| Modell | Qualität | Sprache |
|---|---|---|
| HFC Female | Medium (bereits vorhanden) | en_US |
| Cori | Medium, High | en_GB |
| Jenny (jenny_dioco) | Medium | en_GB |
| Alba | Medium | en_GB |
| Amy | Medium | en_US |
| Lessac | Low, Medium, High | en_US |
| Kerstin | Medium | de_DE |
| Eva K | Modellvariante anhand Katalog prüfen | de_DE |

Alle Varianten angenommen, vorbehaltlich Lizenz und technischer Eignung. Lessac Medium als vorgeschlagene bevorzugte Variante, alle drei behalten. Akustische Akzeptanz der Hörproben ist keine Abnahme der Integration. Modellnamen/Qualitätsstufen anhand tatsächlicher Modellkarten verifizieren.

Zusätzlich weitere kostenlose deutsche und englische Stimmen recherchieren und mit einheitlichen Ansagen vergleichen. Deutsche Auswahl bisher unbefriedigend. Piper, Silero TTS, MMS-TTS, Coqui TTS und lokal verfügbare Windows-Stimmen prüfen; keine automatische Integration ungeprüfter Modelle. Kostenlose Alternativen zusätzlich zu akzeptierten Stimmen, nicht als Ersatz. Originalstimmen Star Citizen und Cortana/Halo nur bei nachgewiesener Erlaubnis; keine unautorisierte Kopie oder Stimmklon. RSI-Anfrage bereits gesendet, Freigabe offen.

## 4. CLIN Voice Studio und Copilot

Angenommen: Unter Copilot separate Bereiche Ansagen, Stimmenauswahl, Klangprofile, Aussprache, Wörterbuch, Stimmprofile und Voice Studio. Kompakte gruppierte Regler, einklappbare erweiterte Einstellungen, sichtbare Werte, nicht relevante Regler ausgrauen, Hörprobe direkt am jeweiligen Bereich. Alle bisherigen Regler und Funktionen erhalten. Globale und individuelle Einstellungen klar trennen. Keine langen unstrukturierten Reglerlisten.

Voice Studio: Basisstimme, Synthesizer, Sprache, Stimmencharakter, Tempo, Tonhöhe, Stimmfarbe, Resonanz, Bass, Höhen, Wärme, digitale/Roboter-Effekte, Echo, Funk, Betonung und Pausen. Stimmfarbe, Resonanz, Betonung und andere modellabhängige Parameter nur anbieten, wenn tatsächlich unterstützt; sonst transparent kennzeichnen. Reale Klangbearbeitung von Modelltraining unterscheiden. Original und bearbeitete Stimme direkt vergleichen, Vorhören/Stoppen, frei eingabefähiger Testtext, alle Testansagen abspielen, ungespeicherte Änderungen hörbar machen. Dynamische Ansagen und Live-Ausgabe nutzen dieselbe zentrale Verarbeitung; Cache darf Klangänderungen nicht verdecken.

Eigene benannte Stimmprofile: Speichern, Speichern unter, Neu, Duplizieren, Umbenennen, Löschen, Import/Export, Zurücksetzen, aktive Auswahl und ungespeicherte Änderungen anzeigen. Originalprofile schreibgeschützt. Modell, Sprache, globale und individuelle Parameter, Texte, IPA, Wörterbuch, Effekte und Pausen vollständig speichern. Bestehende individuelle Einstellungen migrieren und schützen. Eigene Sprachaufnahmen importieren (nur mit Nutzungsrechten). Training eigener Modelle und Generierung neuer synthetischer Stimmen als Machbarkeitsprüfung mit lokaler Hardware, Datenbedarf, Lizenz und Kosten dokumentieren; keine garantierte Umsetzung behaupten.

### Zwei zusätzliche CLIN-Klangprofile

- CLIN Ship Computer: Star-Citizen-inspirierter technischer, präziser Bordcomputer; Ausgangstempo 95 %, leicht erhöhte Tonhöhe, minimales Echo, digitaler Klang.
- CLIN AI Assistant: Cortana-inspirierte natürliche, klare, futuristische KI; Ausgangstempo 100 %, natürliche Tonhöhe, sehr dezentes Echo.

Beide zusätzlich zu bestehenden Profilen, individuell anpassbar und unter eigenem Namen speicherbar. Endgültige Werte durch Hörtests abstimmen; keine Behauptung identischer Originalstimmen.

### Startansage und einheitliche Hörproben

Neue englische Werkseinstellung beim Start: **Flight System On.** statt Flight System Online. Persönliche Texte schützen. Abgenommene HFC-IPA-Korrekturen VTOL `ˈviːtɑːl`, enabled `ɛnˈeɪɪbəld`, disabled `dɪsˈeɪɪbəld` erhalten; Touchdown-Aussprache noch offen.

| Kategorie | Englisch | Deutsch |
|---|---|---|
| Start | Flight System On. | Flugsystem aktiv. |
| Fahrwerk | Landing gear deployed. | Fahrwerk ausgefahren. |
| VTOL | VTOL enabled. | Vertikalflug aktiviert. |
| Warnung | Warning. Oxygen critical. | Warnung. Sauerstoff kritisch. |
| Quantum | Estimated travel time: two minutes and seventeen seconds. | Geschätzte Reisezeit: zwei Minuten und siebzehn Sekunden. |
| Landung | Touchdown. | Aufgesetzt. |
| Begrüßung | Welcome aboard, Commander. | Willkommen an Bord, Commander. |
| Finanzen | Account balance: one million credits. | Kontostand: eine Million Credits. |

Hörproben in Stimmenauswahl, Klangprofilverwaltung und Voice Studio verfügbar machen. Keine Testansage als reales Ereignis buchen oder auslösen. Dynamische Zahlen, Zeiten, Einheiten und frei wählbare Testwerte prüfen. Windows-Ersatzstimme nur bei ausdrücklicher Aktivierung; keine heimliche Ausweichstimme.

## 5. Hotkeys

Verbindlich angenommen: globalen Hotkey für Ansagen an/aus frei zuweisen, bisher Strg+Alt+M als Standard erhalten. Taste/Kombination erfassen, löschen/deaktivieren, Standard wiederherstellen, Konflikte erkennen, dauerhafte Speicherung, Funktion im Spiel und Tray. Keine Spielaktionen oder Eingabeinjektion.

Frei zuweisbare Widget-Hotkeys sind mit der späteren Zustimmung zu allen Widget-Funktionen ebenfalls angenommen. Bisherige Standards Strg+Alt+F9 Quantum, F10 Uhr, F11 alle Widgets erhalten. Zentrale Verwaltung unter Einstellungen → Tastenkürzel ist vorgeschlagene sinnvolle UI-Umsetzung; Joystick-Zuweisung weiterhin vorgeschlagen, nicht ausdrücklich angenommen. Nur CLIN steuern, keine globalen Eingaben unnötig abfangen. Registrierungsfehler sichtbar melden.

## 6. Vollständiger Widget-Katalog (35 Typen einschließlich Bestand)

Alle nachfolgenden Typen sind angenommen. Quantum und lokale Uhr bereits vorhanden; nicht neu erfinden. Neue Widgets modular auf bestehendem System aufbauen. Datenquellen vor Umsetzung verifizieren. Fehlende Werte als „—“ oder nicht verfügbar, niemals erfundene Live-Daten. Status je Typ einzeln führen.

| ID | Widget | Inhalt / Datenanforderung |
|---|---|---|
| W01 | Landeassistent | Radarhöhe, Sinkrate, Fahrwerk, VTOL |
| W02 | Fluglage | Künstlicher Horizont, verifizierte Lagewerte erforderlich |
| W03 | Geschwindigkeit | m/s |
| W04 | Höhenmesser | Absolute Höhe und Radarhöhe getrennt |
| W05 | Vertikalgeschwindigkeit | Steigen/Sinken |
| W06 | Boost | Verbleibende Kapazität |
| W07 | Treibstoff | H2 und Quantum Fuel |
| W08 | Flugmodus | SCM/NAV |
| W09 | Flugphase | Automatisch erkannte Phase, manuelle Übersteuerung kennzeichnen |
| W10 | Schiffsstatus | Fahrwerk, VTOL, Türen, Motoren |
| W11 | Gefahrenanzeige | Aktive kritische Warnungen |
| W12 | Raketenwarnung | Nur verifizierter Raketenalarm |
| W13 | Bodenannäherung | Bestehende geprüfte Warnlogik |
| W14 | Treibstoffwarnung | Niedriger Treibstoffstand |
| W15 | Sauerstoffwarnung | Nur gültige kritische Werte; Hangar-Fehlwarnung beheben |
| W16 | Schiffsstatuswarnung | Verifizierte Systemprobleme |
| W17 | Quantum Travel | Bestehende Reiseanzeige, Restzeit, Fortschritt, Ankunft usw. |
| W18 | Lokale Uhr | Bestehende 24h-Uhr, optionale Sekunden/Datum/Wochentag |
| W19 | Sitzungsdauer | Dauer der Spielsitzung |
| W20 | Flugzeit | Dauer des aktuellen Fluges |
| W21 | Stoppuhr | Manuell starten/stoppen |
| W22 | Countdown | Frei einstellbarer Timer |
| W23 | Erinnerungen | Individuelle zeitgesteuerte Hinweise |
| W24 | Kontostand | Aktuelle aUEC |
| W25 | Geldtransfer | Kurzzeitige Anzeige von Einnahmen/Ausgaben, keine erfundenen Gründe/Partner |
| W26 | Sitzungsertrag | Einnahmen minus Ausgaben |
| W27 | Stundenertrag | Durchschnitt pro Spielstunde, Berechnungsbasis klar anzeigen |
| W28 | Raffinerie-Timer | Manuell hinterlegte Aufträge und Restzeiten |
| W29 | Missionsübersicht | Aktiver Auftrag und verfügbarer Fortschritt |
| W30 | Missionszeit | Verbleibende Zeit nur bei verifizierten Daten |
| W31 | Performance | FPS, Ping und tatsächlich verfügbare Leistungsdaten |
| W32 | Verbindungsstatus | SDK und Game.log |
| W33 | Copilot-Status | Ansagen aktiv/stumm |
| W34 | Letzte Ansage | Letzte tatsächliche Sprachausgabe als Text |
| W35 | Vitalwerte | Gesundheit, Sauerstoff, Puls soweit verfügbar |

**Zählkorrektur:** Die frühere Chat-Zusammenfassung nannte 33 Typen. Die vollständige einzeln aufgezählte Liste enthält tatsächlich 35 Typen (33 zusätzliche plus 2 vorhandene). Alle 35 sind vom Auftrag „alle“ umfasst; keine zwei Typen streichen, um die frühere Zahl einzuhalten.

### Gemeinsame Funktionen

Minimal, Kompakt, Detail, Aus; frei verschiebbar und sperrbar; individuelle Größe, Farbe, Schrift-/Hintergrundtransparenz; Rahmen, Symbole, Überschriften abschaltbar; integrierte Live-Vorschau; frei zuweisbare Hotkeys; gruppierbar; speicherbare eigene HUD-Layouts; optionale automatische Layoutauswahl nach Schiffsprofil. Bestehende abgenommene Mausbedienung und Sperrlogik erhalten. Keine X/Y-Regler hinzufügen. Vorschau eindeutig als Vorschau kennzeichnen. Neue Widgets nicht ungefragt einblenden. Alle Automatiken einzeln abschaltbar, manuelle Auswahl möglich. Mehrmonitorbetrieb und Positionsspeicherung erhalten. Keine Spielinjektion, nur zulässige externe Fenster.

### Sieben HUD-Profile

| Profil | Inhalt |
|---|---|
| Landing HUD | Radarhöhe, Sinkrate, Fahrwerk, VTOL |
| Flight HUD | Geschwindigkeit, Höhe, Boost, Flugmodus |
| Quantum HUD | Reisezeit, Fortschritt, Ankunft, lokale Uhr |
| Industrial HUD | Kontostand, Sitzungsertrag, Stundenertrag, Timer |
| Combat HUD | Schilde, Boost, Warnungen (nur verifizierte Schilddaten) |
| Minimal HUD | Uhrzeit und wichtige Warnungen |
| Custom HUD | Individuell zusammengestellte Instrumente |

### Situationsabhängige Anzeige

Optional bei Landeanflug Landing HUD, bei Quantum Quantum HUD, bei Gefahr passendes Warnwidget, bei Geldänderung kurz Einnahmen/Ausgaben, bei Missionsänderung Missionsinformationen, bei abgelaufenem Raffinerie-Timer Benachrichtigung. Nach Ende der Situation wieder ausblenden, Warnwidgets im Normalbetrieb unsichtbar, keine mehrfachen Benachrichtigungen. Bestehende Warnprioritäten und akustische Warnungen erhalten. Keine neue SDK-Aktionskette.

## 7. Umsetzung und Abnahme

Empfohlene Reihenfolge (technische Planung, keine Streichung angenommener Aufgaben): aktuelle T2.1-Quelle sichern und Basistests; offene Funktionsfehler und vollständige Fensterkorrektur; Copilot/Voice Studio, kostenlose Stimmen und Hotkeys; modulare Widget-Erweiterungen mit Datenprüfung; HUD-Profile und situationsabhängige Anzeige; Hilfe/Tutorial aktualisieren. Unabhängige Aufgaben bei Blockaden weiterführen.

Regressionen prüfen: abgenommener Layoutwechsel und Widget-Mausbedienung, Sperren/Entsperren, Mehrmonitorbetrieb, Tray, Single Instance, gespeicherte Einstellungen, Finanzbuchungen ohne Duplikate, Game.log-Neustart/Rotation, Warnungen inklusive Sauerstoff, zentrale Stimme und dynamische Zahlen, Profilwechsel/Import/Export, Hotkey-Konflikte, offline/fehlende Telemetrie, Fensterandocken und Neustart. Für alle neuen Widgets Datenquelle, Einheiten, Gültigkeit, Sichtbarkeit, Layoutpersistenz und fehlende Werte prüfen. Hörtests und Windows-Praxistests nicht durch reine Signal- oder Unit-Tests ersetzen.

Nach jedem Entwicklungsblock `CLIN_MASTER_UEBERGABE.md`, `PROJECT_STATUS.md`, `ROADMAP.md`, `CHANGELOG.md`, `KNOWN_ISSUES.md`, `SDK_CAPABILITIES.md`, `TEST_RESULTS.md` aktualisieren. Status: Vorgeschlagen, Angenommen, In Entwicklung, Implementiert, Getestet und abgenommen, Blockiert, Nicht unterstützt, Verworfen. Angenommen ist nicht implementiert; implementiert ist nicht abgenommen. Fehlende Quellen, Lizenzen, SDK-Felder, Tests und technische Grenzen ausdrücklich dokumentieren. BUILD_WINDOWS.cmd, BUILD_INSTALLER.cmd, DEPLOY.cmd, GitHub Actions, Installer-AppId und Updatepfade erhalten. Separate Testkopien, keine Produktivdaten überschreiben. Keine ungefragte Veröffentlichung.

**BESTANDSSCHUTZ HAT OBERSTE PRIORITÄT.**

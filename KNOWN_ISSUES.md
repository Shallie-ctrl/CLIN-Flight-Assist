# CLIN Flight Assist 0.5.15 · 21.12.2026

Freitext außerhalb des Aussprachekatalogs benötigt je nach Konfiguration eSpeak NG oder eine zugelassene Windows-Stimme. Die exakte Ursache der stummen 15-%-Ansage am Nutzer-PC ist offen. Der Höhen-Testflug simuliert keinen Boost. ▶ prüft die jeweilige Zeile. Eigene Töne liegen lokal in BoostTones und reisen bei einem reinen Einstellungsexport nicht mit. Fehlende Töne werden durch einen Einzelton ersetzt. Alte bewusst gewählte Werte identisch zum Hover-Standard sind beim ersten Laden nicht unterscheidbar.

---

# CLIN Flight Assist 0.5.14 · 21.12.2026

Die alte Datei unterscheidet bei 1 m nicht zwischen Standard und bewusster Wahl. Beim ersten Laden wird 1 m auf 2 m gesetzt, falls der Bereich es erlaubt. Danach kann 1 m wieder gewählt werden. Kein Windows- oder Ingame-Test der Oberfläche. Die Anzeige allein sagt nichts über Bodenabstände an Bug, Heck oder Rampe aus.

---

# CLIN Flight Assist 0.5.13 · 21.12.2026

Ein Radarwert erlaubt keine getrennten Aussagen zu Bug, Heck, Rampe, Querneigung oder Hang. Geänderte Fahrwerksstellung kann die Referenz verfälschen. Nichtpositive Radarwerte blenden die Live-Anzeige aus. Kein Test der Oberfläche, Sprachausgabe oder Installation unter Windows. Keine Aussage über die Messgenauigkeit bei 1 m.

---

# CLIN Flight Assist 0.5.12 · 21.12.2026

Windows-Anzeige, Fokusverhalten, mehrere DPI-Stufen und echter Updatewechsel noch offen. Exklusives Vollbild kann die Anzeige verdecken. Spieloption bezieht sich auf Star Citizen im Vordergrund. Erinnerungen benötigen laufendes CLIN und Verbindung zum offiziellen Release. Fehler nach Übergabe bleiben beim separaten Helfer. Auto Deploy setzt sauberen main voraus. Nach Abbruch Git-Status kontrollieren, keine automatische Wiederaufnahme.

---

# CLIN Flight Assist 0.5.11 · 20.12.2026

Der Startfehler im bisherigen Code ist belegt. Ein Fehlerprotokoll des konkreten Absturzes liegt nicht vor. Bis einschließlich 0.5.10 manuell aktualisieren. Windows-Helfer, Installation und Neustart noch praktisch prüfen. Alte Versuchsordner können Speicher belegen. Für erneute Versuche sind Release und Prüfsumme weiterhin online erforderlich. Update.log kann lokale Pfade enthalten.

---

# CLIN Flight Assist 0.5.10 · Desktop T1 · 20.12.2026

Die Auswertung erfolgt bei aktiver Spieltelemetrie ungefähr fünfmal pro Sekunde, zusätzlich bei bestätigten Geldbewegungen. Kurze Zwischenzustände können fehlen. Datenlücken und Schiffswechsel setzen die Regelzustände zurück. Ein Profil kann je Regel eine flache UND- oder ODER-Gruppe enthalten. Rohfelder sind technische SDK-Namen, deren Verfügbarkeit vom Zustand abhängt. Livewerte zeigen eine Momentaufnahme. Privatmodus pausiert eigene Regeln. Globale Stummschaltung, Minimalprofil, Audioauslastung, Beenden oder Wechsel der Sitzung können Ausgaben verhindern. Windows kann Benachrichtigungen bündeln. Piper-Freitext benötigt ggf. eSpeak NG. Für einen gewählten Modellnamen muss die Stimme lokal installiert sein.

Kein praktischer WPF-, Audio-, Inno-Setup- oder Updatertest. Keine Freigabe für eine Veröffentlichung. Raffinerieerkennung und künstlicher Horizont bleiben blockiert.

---

# CLIN Flight Assist 0.5.9 · Desktop T1 · 20.12.2026

Lokaler Entwicklungsstand auf Grundlage des vorliegenden Quellpakets 0.5.8 Desktop T1. Frühere Abschnitte dokumentieren die Historie. Kein Tag und keine Veröffentlichung von 0.5.9. Der Git-Arbeitsbaum von main einschließlich DEPLOY.cmd und GitHub Actions lag hier nicht vor.


## Grenzen und Wiederherstellung

Die Installation nutzt den registrierten Benutzerordner oder %LOCALAPPDATA%\Programs\CLIN Flight Assist. Bei Start aus einem entpackten App-Ordner bleibt dieser Ordner auf der bisherigen Version. Nach dem Update die installierte Anwendung benutzen. Bei Fehlern gibt es keine automatische Rücksicherung über neuere Daten.

Unter %LOCALAPPDATA%\CLIN\UpdateBackups liegen pro Versuch ein eigener Ordner mit App, ggf. Installation, Profil und Setup.log. Bei Abbruch können unvollständige Kopien verbleiben. Genügend Speicher für Anwendung, Profil, Sprachmodelle und Installer einplanen. Sicherungen können persönliche Daten enthalten und bleiben lokal. Bei Verknüpfungen im Sicherungsbaum bricht die Sicherung ab. Setup startet erst nach vollständiger Profilsicherung.

Zur Wiederherstellung CLIN im Tray beenden. Vorhandenes Profil zuerst separat sichern. Die vorherige Anwendung lässt sich aus App\CLIN.FlightAssist.exe starten. Nur falls das Profil beschädigt wurde, den Ordner %LOCALAPPDATA%\CLIN\FlightAssist umbenennen und die vollständige Sicherung Profil an dessen Stelle kopieren. Für die Wiederherstellung der Installationsregistrierung ggf. das vorherige Setup verwenden.

## Offene Abnahme unter Windows

1. Lokalen Versionsstand und Git-Diff kontrollieren. BUILD_WINDOWS.cmd und BUILD_INSTALLER.cmd ausführen. Bestehende Deployment-Dateien erhalten.
2. Version prüfen, wenn lokal neuer, gleich und bei noch fehlender Prüfsumme. Die Testprofil-Variante blockiert Installationen. Für die Installationsprüfung eine reguläre Installation in einer separaten Windows-Testumgebung verwenden.
3. Bei einem tatsächlich neueren stabilen Release den Download abbrechen und neu starten. Ziel, Backup, Beenden, Setup.log, Neustart und Bestätigung prüfen. Vorher und nachher HUDs, Finanzbuch, Timer, Stimmen, Hotkeys und Schiffsprofile vergleichen.
4. Eine alte 0.5.8 erhält den neuen Ablauf erst durch einmaliges Einspielen von 0.5.9. Keine ungefragte Veröffentlichung. Die bestehende Sperre für SDK-Aktionsketten bleibt bestehen. Automatische Raffinerieerkennung weiterhin blockiert.

---

# CLIN Flight Assist 0.5.8 · Desktop T1 · 20.12.2026

Lokaler Teststand auf Grundlage von 0.5.7 Desktop T2.3. Dieser Eintrag hat Vorrang vor den historischen Abschnitten. Keine Veröffentlichung oder Windows-Abnahme. Alle übrigen angenommenen Aufgaben bleiben gültig.

## Schnittstellen und Blockaden

Die bestehende SDK-Beobachtung vergleicht bestätigte Kontostände. Der erste Wert dient als Basis. Differenzen sind Nettobewegungen, bei mehreren Buchungen zwischen zwei Messungen fehlen die Einzelbeträge. Ursache und Material werden nicht geraten. Keine Änderung der Buchführung oder der Protobuf-Definitionen. Automatische SDK-Aktionsketten bleiben gesperrt.

**Blockiert** bleibt die automatische Raffinerieerkennung. In Game(2).log mit 26.416 Zeilen liefern die untersuchten Treffer unter anderem Objekte, NPCs und zwei Shopantworten in Levski. Kein belastbarer Datensatz mit Auftragsstart, Material, Menge, Kosten und Dauer. Kein verifiziertes Auftragsfeld im vorliegenden SDK. Ein Ladenkauf startet nie einen Timer. Unter Widgets → Raffinerie einen Titel und die verbleibenden Minuten eingeben. 42 Stunden entsprechen 2520 Minuten. Mehrere manuelle Timer bleiben möglich.
## Prüfungen

444 bestandene Prüfungen einschließlich zweier lokaler JSONL-Replays und Game(1).log. 440 davon laufen auch ohne externe Dateien. 35 neue Prüfungen zu Betragsansagen, Filtern, Importvalidierung, Migration, Sichtbarkeit und Profilen. Game(2).log wurde separat untersucht. Private Logs und Replays sind nicht im Paket enthalten. Nachweise liegen als 058-T1-*.txt vor.

Roslyn mit .NET 8 unter Linux hat den C#-Code mit und ohne CLIN_DESKTOP_TRIAL kompiliert. Vorhandene generierte WPF- und Protobuf-Dateien sowie WPF-Ressourcen aus 0.5.7 wurden weiterverwendet. CS1701-Verweiswarnungen bei Google.Protobuf. XML-Struktur der XAML- und Projektdateien geprüft. Kein neuer Windows-Publish, kein Installerlauf, kein Hörtest und keine praktische UI-Abnahme.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.3 · 20.12.2026

Unveröffentlichter Teststand auf Desktop T2.2. Diese Angaben haben Vorrang vor früheren Statusmeldungen. Alle übrigen angenommenen Aufgaben bleiben gültig.

## Offene Nachweise und Grenzen

- Kein Windows-Desktop, kein Spiel, keine ONNX-Stimmen und kein Audiogerät in dieser Umgebung. Fensterrahmen, Ziehen auf gemischten DPI-Stufen, Registrieren globaler Tasten, Aktivierung und Klang, Stopp der Testreihe, Sauerstoff im Hangar, Finanzansagen, Game.log-Wechsel und Schiffsautomatik praktisch prüfen. Kein neuer Schwellenwert für Sauerstoff. In T2.2 abgenommene Bedienpfade aus T2.1 weiter schützen.
- W02 bleibt blockiert. W34 zeigt den gestarteten Sprachtext ohne Bestätigung durch das Gerät. Die Tonhöhenregelung beeinflusst weiterhin die Dauer. Noch keine neuen Synthese-Engines, kein Modelltraining und keine lokale Mikrofonsteuerung. Vollständiger Lizenznachweis und akustische Abnahme je Modell offen.
- Testprofil DesktopT23, getrennte App. DEPLOY.cmd und .github/workflows fehlen in der Ausgangskopie. Im Hauptrepository beibehalten. Keine Änderung von Installer, Buildskripten oder Release. Kein Git-Abgleich mit main.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.2 · 20.12.2026

Unveröffentlichte Testkopie auf T2.1. Dieser Abschnitt und die Ergänzung T2.1 haben Vorrang vor früheren Angaben.

## Grenzen und Bestandsschutz

- Windows-Interaktion, Bildschirmskalierung, Globaltasten bei laufendem Spiel, Tray, Audiogeräte, MP3 und echte Stimmen ausstehend. Die Fensterkorrektur ist noch nicht praktisch abgenommen. Sauerstoffwarnung im Hangar, Finanzansagen und Game.log-Rotation mit echten Situationen erneut prüfen. Bestehende Sauerstofflogik unverändert.
- Klangbibliothek speichert VoiceStudio-Parameter. Modellwahl, Sprache und separate Programmeinstellungen sind noch nicht Teil eines Gesamtprofils. Tonhöhe über Wiedergaberate beeinflusst die Dauer. Noch kein unabhängiger Equalizer, Modelltraining oder lokale Spracherkennung. Neue Stimmen und weitere Sprachsysteme einschließlich deutscher Alternativen erst nach Lizenz- und Modellprüfung. Keine Freigabe fremder Originalstimmen.
- Ergänzung T2.1 und offene T2-Punkte bleiben gültig. HUD-Automatik je Schiff, frei benannte vollständige Layoutgruppen, mehrere gleichzeitige Aufträge je Timerart und zusätzliche Ereignisregeln bleiben in Entwicklung. Kein künstlicher Horizont aus Steuereingaben. SDK-Aktionsketten bleiben gesperrt.
- DEPLOY.cmd und .github/workflows fehlen in der gelieferten Quellkopie. Im Hauptrepository erhalten. Keine Git-Synchronisierung, kein Push oder Release. Testprofil DesktopT22 getrennt. Test-DLL mit CLIN_DESKTOP_TRIAL kompiliert. Regulärer Build ohne Symbol nutzt das normale Profil.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.1 · 20.12.2026

Keine Originalaufnahmen im Arbeitsstand. Benutzungsrechte für die lokale Zuordnung separat prüfen. Die getestete WAV-Konvertierung belegt keine Kompatibilität mit jedem Format. Keine automatische Profilauswertung, keine Modell- oder Stimmenextraktion. Nur statische, explizit verknüpfte Ereignisse verwenden Clips. Bei fehlender Datei gilt die bestehende Sprachlogik. Das Befehlsmodul ist standardmäßig aus und unterscheidet bei Aktivierung keine Prozesse desselben Windows-Benutzers. Im Spiel weiter keine Freigabe. Frühere offene Punkte bleiben bestehen.

---

# CLIN Flight Assist 0.5.7 · Desktop T2 · Fehlerkorrekturen 1 · 20.12.2026

Die Windows-Fensterinteraktion, Monitorwechsel, Klickdurchleitung über dem Spiel, Audio mit realen Modellen, Skriptstart und Langzeitbetrieb sind offen. Im automatischen Suchmodus wird bei mehreren Zweigen die jüngste gefundene Datei gewählt und weiter überwacht. Ein fest gewählter fehlender Pfad wartet auf Wiederkehr. Beim Wechsel des Installationsorts neu wählen oder das Feld leeren. Für das Fenster „Nur im Spiel“ beim Platzieren den Bearbeitungsmodus nutzen.

Die historischen offenen Punkte gelten weiter, insbesondere Sauerstoff im Hangar ohne passendes Replay, Synthesizerfehler ohne Modell-ID, Finanzansagen, Touchdown, lange Verläufe und parallele Starts. Automatische Tests sind keine Benutzerabnahme.

---

# 0.5.7 Voice · Desktop T1 · 20.12.2026

Die zwei Replays enthalten durchgehend Sauerstoff 1 von 1. Der gemeldete Hangarfall ist nicht reproduziert. Ein abrupter Sprung aus über 50 % auf höchstens 25 % in atembarer Umgebung oder auf null braucht einen zweiten gültigen Messpunkt binnen zwei Sekunden. Das kann die Meldung um ein Messintervall verzögern. Persistente falsche Werte können weiterhin auslösen. Keine ortsabhängige Stummschaltung.

Der konkret gemeldete Synthesizerfehler ist ohne das betroffene Modell und dessen Fehlermeldung offen. Keine ONNX-Modelle im Arbeitsstand. Download, Audio, persönliche Vorlagen und Touchdown-Hörtest offen. Bei deaktiviertem Ersatz kann Piper-Freitext ohne eSpeak NG stumm bleiben. Dynamische Zahlenausgabe außerhalb von Kontostand, Zeit und vorhandenen Höhen-/Boost-Vorlagen ist noch unvollständig.

Die neue Oberfläche ist ein Zwischenstand. Freies Raster per Drag-and-drop, vollständige visuelle Angleichung, Übersetzungen, Verlaufslücken bei Langzeitdarstellung, Verbrauchsableitung und Instrumentenvollbild bleiben zu prüfen bzw. auszubauen. Reihenfolge über Pfeile, Fenster über Titelleiste. Sitzungsverlauf im RAM auf 172800 Punkte beschränkt. Keine bestätigte Fluglage. SDK- und Overlay-Kompatibilität, DPI, Windows-Klickdurchleitung und konkurrierende Starts offen. Kein frischer Paketrestore, MSBuild-Publish oder Installerlauf.

---

# 0.5.7 · 19.12.2026

Windows-Oberfläche, Gerät, Audio und Modell-Downloads sind nicht praktisch geprüft. Kein Zugang zu einer freigegebenen RSI-Stimme. Eigener Piper-Freitext benötigt eSpeak NG oder Lautschrift. Bei kritischen Warnungen kann die Windows-Ersatzstimme einspringen. Tonhöhenänderung beeinflusst das Tempo. Ein explizit gespeicherter stummer Hauptschalter bleibt aus. Bei fehlendem oder verspätetem Messwert, abgebrochenem Sprung oder Stimmenkonflikt kann die Dauer entfallen.

---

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

# Flight Assist 0.5.47 · 31.12.2026

Die Änderung betrifft ausschließlich lokale Windows-Fenster. Die Bildschirmerkennung verwendet Windows Forms Screen und [EnumDisplayDevicesW](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-enumdisplaydevicesw) mit EDD_GET_DEVICE_INTERFACE_NAME. Die Position wird über SetWindowPos und GetWindowRect geprüft. Keine zusätzlichen Spieldaten, SDK-Aktionen, Netzwerkdienste oder Gerätekopplungen.

# Flight Assist 0.5.46 · 31.12.2026

## Lokale Fensteraufnahme

Die Zusatzprüfung nutzt ausschließlich BGRA-Bilder des bereits freigegebenen aktiven Star-Citizen-Fensters. Keine zusätzliche Spiel-API, keine Eingabe und keine Speicherung der Bilder. Der Desktop- und Tablet-Feed erhält die Peilung über den vorhandenen Datenweg. Ein Zielverlust liefert keine extrapolierte Richtung.

Das optische Verfahren benötigt keine Berechtigung für Game Telemetry Actions. Die gelbe Fenstermarkierung steuert Windows. Das optionale Build-Profil FlightAssistMsix verwendet die Berechtigung graphicsCaptureWithoutBorder und GraphicsCaptureAccess.RequestAccessAsync mit Borderless. Nur nach Zustimmung setzt die Hangar-Sitzung IsBorderRequired auf false. Keine Änderung der separaten MFD-Sitzung. Siehe tools/Borderless/README.md und die dort verlinkte Microsoft-Dokumentation.

---

# Flight Assist 0.5.45 · 31.12.2026

## Daten und einzelne Aktionen

- VehiclePowerState liefert Coolers, Sensors, LifeSupport und GravityGenerators als Schaltzustände. Diese Felder beschreiben keine Pip-Zahlen. Das optische MFD liefert weiterhin maximal drei Gruppen. PipPad und SDK haben getrennte Berechtigungen.
- Bei ausgeschaltetem Limit erlaubt das Flight Deck ausschließlich das explizit verfügbare v_ifcs_speed_limiter_on auch bei Enabled=false. Die Anzeige folgt Active. Ausschalten benötigt die bestehende Bestätigung. Kein automatischer Versuch per Toggle.
- v_lock_all_ports, v_unlock_all_ports und v_toggle_all_portlocks betreffen Verriegelungen. v_lock_all_doors, v_unlock_all_doors und v_toggle_all_doorlocks bedienen die Türschlösser. Der Türstatus kommt aus VehicleDoorState.
- ActorOperatorMode.Scanning meldet den Scanmodus. v_set_scan_mode, v_scanning_trigger_scan und v_set_flight_mode werden nur einzeln und nach Nutzeraktion angefordert. Der PC filtert die Liste der vom Spiel gemeldeten Aktionen. Keine Wiederholung bei MapInactive.
- SDK-Detailmeldungen bleiben lokal am PC. Die Anzeige erhält den Kurzstatus. Steuerrechte, Sitzung und Befehl werden am PC geprüft.

- Die Linienstärke GuideWidth ist ein lokaler Anzeigewert. Sie ändert keine Zieldaten und sendet nichts an Star Citizen.

---

# Flight Assist 0.5.44 · 30.12.2026

## Ship Commander

Der bestehende SDK-Pfad liefert Modell und bei sitzenden Spielern die allgemeine Sitzart. Eine aktuelle deutsche Beitrittsmeldung aus Game.log kann zusätzlich das Modell liefern. Nur der Modellhinweis erreicht das Panel, keine Kanal-ID und kein Besitzername. Der Privatmodus sperrt Crew- und Kanalinformationen. Zu Fuß fehlen kontinuierliche Koordinaten auf dem Schiffsdeck. Ein Auftrag, eine Meldung und eine SDK-Sitzart sind verschiedene Angaben.

Das Raster, die Deckverbindungen und die markierten Anlagen sind statisch. Die Karte wird lokal berechnet. Gesundheits- und Sauerstoffwerte aus Crew Link benötigen die persönliche Freigabe. Schäden und der Standort eines Rettungseinsatzes werden manuell angegeben. Ship Commander sendet nur validierte Planänderungen an den eigenen Crew-Host. Keine neue SDK-Aktion, keine Tasteneingabe, kein Speicherzugriff und keine Eingabeautomatik. Ohne zusätzliche Berechtigung am PC bleibt die Anzeige lesend.

---

# Flight Assist 0.5.43 · 30.12.2026

## Daten der neuen Rubriken

- Actor.State.TrackedContract enthält eine Revision. Details können nur einmal gesendet werden. DisplayFeed übernimmt Titel, Auftraggeber, sichtbares Ziel, Zähler und eine plausible Endzeit. Keine Vertragskennung. Bei Revisionswechsel, Abmeldung, Verlust der Sitzung, Ablauf des Datenfensters oder fehlendem Auftrag werden alte Werte nicht weitergereicht. Die neue Missionsfreigabe ist getrennt von Standort, Kontostand und Steuerung. Im Privatmodus wird kein Auftrag weitergegeben.
- Das gemeldete Quantum-Ziel aus Vehicle.State.QuantumTravel.Destination unterliegt der Standortfreigabe. Die drei Atlas-Systeme beruhen auf statischen Daten. Der Standort ist ein benannter Ort. Es wird keine kontinuierliche Position des Piloten behauptet.
- FleetLibrary ordnet eine bekannte Fahrzeugklasse einem lokalen Modellindex zu. Der Browser kann zusätzlich über eindeutige Namen zuordnen. Spieleinträge, Bilder und Rohframes werden für den Modellabruf nicht an fremde Dienste gesendet.
- Bis zu 48 manuelle SDK-Einzelaktionen. Neue Zuordnungen sind v_starmap, foip_viewownplayer, headtrack_recenter_device, headtrack_enabled, v_enter_remote_turret_1 bis _3, v_set_mining_mode, v_set_salvage_mode, v_toggle_mining_laser_type, v_salvage_focus_fracture und v_salvage_focus_disintegrate. Die neuen Zuordnungen erfordern Bestätigung. Ein gemeldeter Name garantiert keine erfolgreiche Aktion in jedem Schiff.
- Die Stationsplanung ist eine lokale Anzeige. Änderungen am geteilten Crew-Zustand bleiben dem vorhandenen Crew-Link-Bereich vorbehalten. Katalogkapazitäten, Rezepte und manuell eingegebene Preise sind keine Live-Inventardaten.

---

# Flight Assist 0.5.42 · 30.12.2026

## Anzeigen und Aktionen

- Der G-Messer nutzt Instruments.GMeter.Current und Max. Die lokale Schwerkraft einer Person ist kein Ersatz. Game.Debug liefert, soweit verfügbar, FPS, Server-FPS, Netzwerk-Ping, VRAM sowie Main-, Render- und GPU-Zeit.
- Der Standort besteht aus bis zu sechs Anzeigenamen aus Actor.State.Location.Hierarchy. Der PC lässt diese Namen und CrimeStat erst nach Freigabe passieren. Keine IDs, Missionsdaten oder Logtexte. Der Kontostand benötigt seine eigene Freigabe. Der Privatmodus sperrt diese Daten und die Crew-Anzeige.
- Schildwerte stammen aus Vehicle.State.Shields.Faces. Der Ring unterstützt eine, zwei oder vier Flächen in der vorhandenen Zuordnung vorn, hinten, links, rechts. Der Gesamtzustand liefert keine Schäden pro Bauteil. Die Geometrie kommt aus der lokalen Anzeige.
- Deck.Known umfasst 36 konkrete Aktionsnamen. Hinzu kommen Startbereitschaft, Kopplung, Begrenzer, G-Safe, Lichtverstärkung, Flugstellung, Türverriegelung, Ports, Docking, Ladebereich, Sensor-Ping, Scanner und SCM/NAV. Nur der Schnitt mit dem gemeldeten SDK-Katalog ist verfügbar. Je Bedienung höchstens eine Aktion. Gesperrte oder fehlende Aktionen lösen keinen Ersatzbefehl aus.
- Alles aus fordert einmal v_power_set_off an. Es gibt keine Schaltfolge. Energie öffnet die eigene Pip-Seite. Die Berechtigungen für Pip-Eingaben und die MFD-Auswertung bleiben getrennt. Das Flight Deck benötigt weder einen weiteren Dienst noch einen neuen Netzwerkport.

---

# Flight Assist 0.5.41 · 30.12.2026

Die Werte stammen pro teilnehmendem PC aus dessen eigenem SDK. Das SDK liefert keine komplette Gruppe. Die Sitzung verwendet freiwillige Rufnamen, Rollen, Notrufe, Bereitschaft und Aufgaben. Vertraute Geräte werden am Host anhand des gekoppelten Zugangs erkannt.

- Actor.Vitals liefert Health, Oxygen, Hunger, Thirst, HeartRate, BodyTemperature.Current, Gravity, Pressure und IntoxicationLevel. Niedrige O₂-Werte passieren den vorhandenen Filter. Es werden keine Vitaldaten aus der Game.log geschätzt.
- Die Pilotendaten verwenden die bestätigte Sitzrolle, Raumschiff, Modell, Schilde, Hülle, Wasserstoff, Quantum-Treibstoff, Geschwindigkeit und Flugphase. Eine manuelle Rollenvergabe ändert die vom Spiel bestätigte Sitzrolle nicht.
- Der deutsche Schiffskanal wird aus der frischen HUD-Meldung über Beitritt und Austritt erfasst. Der Besitzername wird weder als Klartext weitergegeben noch gespeichert. Der erzeugte Vergleichswert ist an die Host-Identität gebunden und nicht als anonyme Identität zu verstehen. Er wird vom Host aus den verteilten Ansichten entfernt. Eine Flottenzuordnung verlangt genau einen Piloten mit passendem Modell und übereinstimmender Kennung.
- Die Netzwerktypen enthalten keine SDK-Passphrase, Protokollzeilen, Bilder, Tastaturbefehle, Geldwerte oder Spielaktionen. Das Tablet erhält bei zusätzlicher Freigabe nur Raum, Mitglieder, Abfrage und Aufgaben. Die Crew-Übertragung hat keine Verbindung zu den lokalen Steuerrechten.

---

# Flight Assist 0.5.40 · 30.12.2026

Der lokale Spieler liefert über Actor.Vitals die Felder Health, Oxygen, Thirst, Hunger, HeartRate und BodyTemperature.Current. Temperatur wird als gemeldeter Celsiuswert verarbeitet. Eine Sitzrolle kommt aus Actor.State.CrewRole. Bei unvollständigem ActorState werden nur vorhandene eigene Vitalwerte freigegeben. Bei fehlendem Spielkontext, offenem Menü oder Signalverlust verschwinden diese Werte. Es werden keine Spielernamen, Besitzer, Party-IDs oder Rohmeldungen über die Anzeige verteilt.

Für den Schiffskanal wurde der deutsche Eintrag SHUDEvent_OnNotification mit „Du bist Kanal […] beigetreten“ und „Du hast Kanal […] verlassen“ anhand der beiden vorhandenen Logs bestätigt. Der Parser akzeptiert nur den ursprünglichen HUD-Eintrag, bekannte Modellbezeichnungen und frische Zeitstempel. Andere Benachrichtigungen, Kontakte, ATC und wiederholte Animationsmeldungen dienen nicht als Auslöser. Die Zuordnung zum Sitz bleibt ein separater SDK-Weg. Keine neuen Spielaktionen.

Das eingebundene Protobuf-Schema enthält keinen Party-Kader. Die beiden ausgewerteten Dateien enthalten unter anderem Marker-IDs ohne verlässliche vollständige Mitgliedschaft und ohne Vitaldaten anderer Personen.

---

# Flight Assist 0.5.39 · 30.12.2026

Der Heimnetzstart und die Wiederverbindung sind lokale Funktionen. Die Browser erhalten nur die eigenen Anzeigeoptionen und keine Spielpassphrase. Ein erneuertes Browsercookie erfordert eine gültige Kopplung. Die Freigaben für das Control Deck und die Windows-Pip-Tasten vergibt der PC unabhängig voneinander. Live-Telemetrie, Pilotensitz, Privatmodus, Spielmenü und die jeweiligen Bestätigungs- und Fokusprüfungen bleiben wirksam. Die optische MFD-Auswertung und der Joystick bleiben sitzungsbezogen. Es entstehen keine neuen SDK-Aktionsketten.

Die Seite Crew liest bei sitzender Spielfigur Actor.State.CrewRole aus dem gebündelten Proto-Stand. Pilot, Gunner und Crew werden als Pilot, Schütze und Crew dargestellt. Beim Aufstehen oder ohne Rolle entfällt die Kennzeichnung. Es werden keine Sitznamen, fremden Namen oder Besatzungszahlen hergeleitet. Die Begrüßung verwendet weiterhin den Wechsel von zu Fuß oder EVA zum Pilotensitz und eine erkannte Schiffsklasse.

---

# Flight Assist 0.5.38 · 30.12.2026

Keine neuen SDK-Befehle oder Berechtigungen. Die Änderungen betreffen den HTTPS-Schlüsselladevorgang auf dem PC und die Reihenfolge der Release-Schritte. Der Export für Android und iPad enthält weiterhin ausschließlich das öffentliche Stammzertifikat.

---

# Flight Assist 0.5.37 · 30.12.2026

Keine neuen SDK-Aufrufe oder Spielrechte. Änderungen betreffen den lokalen HTTPS-Server und den Windows-Installer.

---

# Flight Assist 0.5.36 · 30.12.2026

Die Landeansicht verarbeitet bestehende FlightSample-Werte mit Pilotensitz, aktivem Flug, Gear, Speed, Vertical und gültigem Radar. Der Zustandswechsel beim Ausfahren wird an frischen Telemetriepaketen erkannt. Eine manuelle oder optische Führung hat Vorrang. Die Landeansicht simuliert keine ATC-Meldung und löst keine SDK-Aktion aus. Die Aufsetztendenz schätzt die horizontale Geschwindigkeit aus Gesamt- und Vertikalgeschwindigkeit.

Die optische Suche verarbeitet das aktive Spielfenster lokal über Windows Graphics Capture. Sie vergleicht HANGAR und das vorhandene deutsche Zeilenmuster. Pro Bild wird die gemeinsame Kandidatenliste einmal übergeben. Weder die Zustimmung durch ATC noch die Bildposition liefern einen bestätigten dreidimensionalen Torpunkt. Keine Spielspeicherzugriffe, Eingabeautomatik oder zusätzlichen Berechtigungen. Das Gerät erhält die freigegebenen Anzeigewerte ohne Bild.

Das Android-Zertifikat gilt für das lokale HTTPS-Angebot. Kopplung und gerätespezifische Steuerrechte bleiben gesonderte Schritte.

---

# Flight Assist 0.5.35 · 30.12.2026

Die Automatik verwendet die lokale Windows-Fensteraufnahme. Sie prüft die Schrift HANGAR und die Anordnung der Helligkeitspunkte. Die weitere Zeile dient als geometrischer Anhaltspunkt. Es werden keine Spielernamen ausgelesen. Keine neue SDK-Aktion, kein Speicherzugriff im Spiel und keine Änderung der Eingaben.

Für den lokalen HTTPS-Dienst bleibt das bestehende selbst signierte Zertifikat der Standard. Die optionale Einrichtung erzeugt ein lokales Stammzertifikat mit Pfadlänge 0 und genau ein TLS-Serverzertifikat mit der ausgewählten IP als SAN. Der Ausstellerschlüssel wird nach der Ausstellung freigegeben und nicht exportiert. Der private Server-Schlüssel und das öffentliche Stammzertifikat liegen gemeinsam im Windows-DPAPI-geschützten Paket des Benutzers. Das iPad erhält ausschließlich den öffentlichen DER-Inhalt des Stammzertifikats. Der lokale Kettentest nutzt ausschließlich den gewählten Aussteller. Die Einrichtung stellt keine HTTP-Ausnahme bereit und ändert weder die Prüfung der Herkunft noch die Kopplung oder Berechtigungen.

- [Apple zur Safari-Warnung](https://support.apple.com/de-de/102279)
- [Apple zur Profilinstallation](https://support.apple.com/de-de/102400)
- [Apple zum manuellen Vertrauen](https://support.apple.com/de-de/102390)
- [Apple zu den Zertifikatformaten](https://support.apple.com/de-de/guide/deployment/depb5eff8914/web)

---

# Flight Assist 0.5.34 · 30.12.2026

## Energie-Pips im Spielbild

In der geprüften Telemetrie liegen keine numerischen Pip-Zuteilungen für die drei Systeme vor. Die 191 vom Nutzer übermittelten Aktionsnamen sind keine Messdaten. Schildladung, Schalterzustand und Zielhilfe sind eigenständige Größen.

Die neue Funktion nutzt die schon vorhandene Windows Graphics Capture für das aktive StarCitizen-Fenster. Sie liest lokal BGRA-Pixel an kalibrierten Positionen. Keine Prozessspeicherzugriffe, keine Injection, keine automatische SDK-Aktionskette, keine automatische Tastenausgabe. Die allgemeine Beschreibung des Energie-MFD findet sich im [Engineering Gameplay Guide von RSI](https://robertsspaceindustries.com/en/comm-link/transmission/20935-Engineering-Gameplay-Guide). Die Umrechnung einer Balkenhöhe ist ein eigenes experimentelles Verfahren.

Die Geräteübertragung ergänzt mfd, mfdStatus und pips mit weapons, engines und shields. Die Zahlen können einzeln fehlen. Eine nicht mehr aktuelle Messung wird nach 650 ms im Feed verworfen. Die Anzeige blendet verspätete Daten auch bei ausbleibendem Nachrichtenstrom aus. Positionen, Referenzbild, Pixel und Fensterhandles verlassen den PC nicht. Die Lesefreigabe gilt pro Sitzung für alle verbundenen Anzeigen. Für Eingaben gilt unverändert die Freigabe je Gerät.

---

# Flight Assist 0.5.33 · 30.12.2026

Der SDK-Befund bleibt bei 191 gemeldeten Aktionen ohne bestätigte Energie-Einzelschritte. VehiclePowerState liefert Schaltzustände. Die manuelle Windows-Ausgabe ist unabhängig von TriggerGameAction. Der Spielzustand und die Telemetrie werden nur zur Begrenzung der Eingabe verwendet.

| Schalter | Mehr | Weniger |
|---|---|---|
| Waffen | F5 | Alt links + F5 |
| Triebwerke | F6 | Alt links + F6 |
| Schilde | F7 | Alt links + F7 |

POST /pips nutzt HTTPS, gleiche Origin, Kopplungscookie, separate PC-Freigabe und eine kurzlebige geräte- und sitzungsgebundene Einmalberechtigung. Die Weboberfläche sendet einen festen Schalternamen. Es gibt keine Schnittstelle für frei wählbare Tastencodes. Doppelte Anforderungen, veraltete Zustände und zu schnelle Folgeeingaben werden verworfen. Ein Tipp übermittelt in einem SendInput-Aufruf das Drücken und Loslassen eines Kürzels. Bei teilweiser Übertragung werden nur bereits gedrückte Tasten wieder gelöst. Keine zeitgesteuerten Abfolgen oder Wiederholungen. Die Bestätigung gilt allein für die Windows-Eingabe.

Quellen für den technischen Abgleich

- https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-sendinput
- https://learn.microsoft.com/en-us/windows/win32/api/winuser/ns-winuser-keybdinput
- https://learn.microsoft.com/en-us/windows/win32/inputdev/about-keyboard-input
- https://keybinds.io/games/star-citizen?platform=pc
- https://muchimi.github.io/JoystickGremlinEx/use_cases_and_solutions/
- https://developers.robertsspaceindustries.com/sc/sdk/5.0.0/telemetry/
- https://robertsspaceindustries.com/en/tos/57

---

# Flight Assist 0.5.32 · 30.12.2026

Der native Detektor arbeitet lokal mit der vorhandenen Windows-Fensteraufnahme. Die zweite Zeile wird nur auf helle Bildpunkte geprüft. Es findet keine Namenserkennung statt. Bestehende Bestätigung über drei Bilder, Bewegungsprüfung und Abbruch bei Mehrdeutigkeit bleiben aktiv. Es wird kein SDK-Ziel und keine Torentfernung abgeleitet. Keine zusätzlichen Aktionen. Die vom Nutzer bereitgestellte Liste mit 191 Aktionen deckt alle 17 Control-Deck-Schalter ab, aber keine bestätigten Pip-Schritte.

---

# Flight Assist 0.5.31 · 29.12.2026

Das eingebundene Schema sc.game.telemetry.v1 bleibt unverändert. ListTriggerableActions liefert bei Verbindungsaufbau und auf Anforderung die Aktionsnamen. TriggerGameAction wird nur mit einem einzeln ausgelösten, am PC autorisierten und vom SDK gemeldeten Namen ohne Haltezeit angefragt. Die Passphrase bleibt am PC. Kein Wiederholungsversuch. Die optionale HTTPS-Route /deck prüft Kopplung, Origin, Format und Größe. Namen aus dem Netz können keinen freien SDK-Aufruf auslösen.

17 feste Slots für Fahrwerk, VTOL, Türen, Licht, Waffen, Schilde, Antrieb, Hauptenergie und ATC. Kritisch sind Türen öffnen, Fahrwerk einfahren und Abschalten der vier Energiesysteme. Einmal-Ticket, Zeitfenster, Mindestabstand, Pilot, Menü, Verbindungsalter und Sitzungswechsel begrenzen Eingaben. Die lokalen Joysticks verwenden nur unkritische Zuordnungen. Keine Änderung der Flight Procedures.

VehiclePowerState beschreibt Schaltzustände. Die untersuchte externe Liste enthält v_power_set_* und v_power_toggle_*, keine verifizierten Schritte für Energiepunkte. Der Filter für künftige Energieschritte ist eine Auswahlhilfe. Eine Zuordnung muss vor Verwendung geprüft werden. Keine Zuordnung aus einer vermuteten Reihenfolge.

- https://developers.robertsspaceindustries.com/sc/sdk/5.0.0/telemetry/
- https://developers.robertsspaceindustries.com/sc/sdk/5.0.0/api/sc-game-telemetry-v1/messages/vehiclepowerstate/
- https://github.com/Sokren/sc-telemetry-deck/blob/main/schema/actions.json

---

# Flight Assist 0.5.30 · 29.12.2026

Die Star-Citizen-Telemetrie und Game.log bleiben unverändert. Die automatische Bildrichtung stammt aus einer lokalen Windows-Fensteraufnahme. „Automatisch nach ATC“ und „Hangar automatisch verfolgen“ sind getrennte Einstellungen. Weder die Spieltelemetrie noch der bestätigte Logeintrag liefern eine überprüfte Torposition.

- Nur nach aktivierter und gespeicherter Option wird das aktive Fenster des Prozesses StarCitizen über [CreateForWindow](https://learn.microsoft.com/en-us/windows/win32/api/windows.graphics.capture.interop/nf-windows-graphics-capture-interop-igraphicscaptureiteminterop-createforwindow) ausgewählt. Fensterhandle, Prozess-ID, Prozessname, Vordergrund und Clientmaße werden geprüft. Bei Bedarf wird der äußere Fensterrahmen anhand der DWM-Abmessungen ausgegrenzt. Es gibt keine Monitorquelle und keine Unterdrückung des Windows-Aufnahmerahmens.
- Direct3D 11 und [CreateFreeThreaded](https://learn.microsoft.com/en-us/uwp/api/windows.graphics.capture.direct3d11captureframepool.createfreethreaded) liefern BGRA-Bilder. Die Bilddaten werden lokal im Arbeitsspeicher verarbeitet. Nur der letzte geometrische Treffer mit Zeitstempel wird an den UI-Thread übergeben. Weder Audio noch Bilddateien werden angelegt. Über die bestehenden Displays werden nur freigegebene Anflugwerte übertragen.
- Die native Suche prüft Farbregionen und zwei normalisierte Kontrastmuster. Drei passende neue Frames bestätigen das Ziel. Bei Verlust entfällt die Richtung. Der Vergleich mit dem bisherigen Ort läuft bis zu 280 ms. Ab 400 ms Bildalter wird ein Treffer verworfen. In der Automatik beträgt der gespeicherte Versatz standardmäßig 150 Prozent der Schrifthöhe. Der manuelle Dialog besitzt weiterhin einen eigenen Sitzungswert.
- Die Windows-Aufnahme lässt sich unabhängig von WebView2 verwenden. Für die manuelle Auswahl und Vorschau bleibt WebView2 erforderlich. Die App zielt auf Windows 10 Build 19041 oder neuer, das vorgesehene Testsystem ist Windows 11 x64. Keine Spielaktionen, keine Eingabeautomatisierung und keine Änderung am SDK. Eine Betriebssystemfunktion allein bestätigt keine Freigabe durch den Spielanbieter.

---

# Flight Assist 0.5.29 · 29.12.2026

Die SDK-Schnittstelle und Game.log sind unverändert. Ohne verfügbare Flugtelemetrie lässt sich die zuvor gewählte Fensterspur für eine rein lokale Bildrichtung nutzen. Der Bildmodus liefert keine Pilotenbestätigung, Entfernungs- oder Bewegungsdaten. Bei laufendem Telemetrieanflug gelten die bisherigen Prüfungen für Pilot, Status, Frische und Landung.

Die WebView2-Nachricht bei einem Treffer enthält zusätzlich ein Feld box mit vier Zahlen für normierte vertikale Schriftmitte, Breite, Höhe und Schriftvergleich. Die horizontale Schriftmitte bleibt x. Der Zielpunkt y enthält den gewählten Versatz. Die Anwendung prüft die Werte. Die Zusatzdaten bleiben im PC-Overlay. Alte und unplausible Meldungen löschen den Treffer. Die Geräte erhalten weiter ausschließlich die bisher freigegebene Anflugansicht.

Zwei getrennte lokale Steuernachrichten starten oder stoppen den Overlay-Test. Sie erzeugen keine Spielaktion. Die Anzeige verwendet das vorhandene durchklickbare WPF-Fenster über dem Clientbereich von Star Citizen. Keine DLL-Injection, keine Spielspeicherzugriffe und keine automatische SDK-Aktionskette.

---

# Flight Assist 0.5.28 · 29.12.2026

Die lokale Telemetrie und die Game.log-Auswertung bleiben unverändert. Der optische Kanal verwendet die [Fensterfreigabe von WebView2](https://learn.microsoft.com/en-us/dotnet/api/microsoft.web.webview2.core.corewebview2.screencapturestarting). Eine Freigabe beginnt nur per Bedienaktion. Die [RSI-EULA](https://robertsspaceindustries.com/en/eula) enthält Beschränkungen für Drittsoftware. Daraus wird keine ausdrückliche Bestätigung für die laufende Bildauswertung abgeleitet.

- getDisplayMedia fordert nur Video eines Fensters an. Nur eine einzelne Videospur mit gemeldeter Oberfläche window wird akzeptiert. Die Herkunft der Schrift und die Identität des gewählten Fensters sind nicht verifiziert. Die WPF-Anwendung überprüft zusätzlich das Star-Citizen-Vordergrundfenster und das Seitenverhältnis. Bei einer Abweichung über vier Prozent gibt es keine optische Peilung.
- Die Seite verarbeitet neue Frames mit maximal 1600 × 1080 Pixeln und unverändertem Bildformat. Wenn verfügbar, liefert MediaStreamTrackProcessor frische Frames. Sonst dient requestVideoFrameCallback als Ersatz. Der Sucher fasst Farbbereiche zusammen und vergleicht den hinteren Wortteil mit zwei normierten Kontrastmustern. Ein Muster beruht auf zwei Beispielen aus der bereitgestellten Aufnahme, eines auf gesetzter Schrift. Keine freie OCR, kein Erkennen von Spielern oder Textinhalten außerhalb dieser Formprüfung.
- Für den ersten Treffer müssen drei neue Bilder zusammenpassen. Die Weiterverfolgung prüft die Größe und die Bewegung zwischen Bildern. Ein fehlender Treffer blendet die Richtung aus. Bis zu 280 ms bleibt die vorherige Lage nur zum Vergleich erhalten. Mehrdeutige Treffer lösen die Bindung. Die Position unter der Schrift lässt sich um 0 bis 4 Schrifthöhen verschieben. Standardwert 1,5.
- Zur Anwendung gelangen nur Typ, laufende Nummer, Zeitstempel, normalisierte Koordinaten und Seitenverhältnis. Die Anwendung verwirft alte Positionen ab 400 ms beim nächsten Prüftakt. Die Koordinaten werden mit dem horizontalen Sichtfeld in zwei Bildwinkel umgerechnet. Kein Kompass, keine Radarhöhe und keine vorherige Distanz werden als Ersatz für die optische Peilung eingesetzt.
- Die Auswertung erzeugt keine Spielbefehle. Es werden keine Bilder durch Flight Assist gespeichert, aufgezeichnet oder über das Heimnetz verteilt. Für die optische Anzeige auf Zusatzgeräten genügt der bisherige HangarView. Es gibt keine Übertragung aus dem Testflug oder einer lokalen Videodatei in die Fluglogik.

---

# Flight Assist 0.5.27 · 29.12.2026

Der lokale Schnittstellenvertrag in src/Proto/sc/game/telemetry/v1 bleibt unverändert. Abgleich am 29.12.2026 mit der [RSI-Telemetriereferenz](https://developers.robertsspaceindustries.com/sc/sdk/5.0.0/api/) und den [Fluginstrumenten](https://developers.robertsspaceindustries.com/sc/sdk/5.0.0/api/sc-game-telemetry-v1/messages/vehicleflightinstruments/).

- Verwendet werden speed, vertical_speed_indicator, heading, radar_altitude, gear, is_landed, IFCS-Kopplung sowie die vorhandene Prüfung von Pilotensitz, Spielstatus und Quantum. Radarhöhe ist der Abstand zum Untergrund. ForceFeedbackFrame meldet Achsenfeedback. Daraus geht keine Kamerapose hervor.
- Die erkannte deutsche Benachrichtigung in Game.log gilt nur für den Start. Das bestätigte Muster enthält keine zugewiesene Hangarkoordinate. Die Zahl in der Warteschlangenmeldung ist keine nachgewiesene Hangarnummer. ActorLocation liefert Ortsnamen. Im [RSI-Landeleitfaden](https://support.robertsspaceindustries.com/hc/en-us/articles/360020925254-How-to-Land-Your-Ship) ist der sichtbare Marker beschrieben. Der eingebundene Vertrag stellt ihn nicht als Zielvektor bereit.
- Die manuelle Peilung speichert die aktuelle Kompassrichtung plus relativen Winkel für maximal 45 s. Ohne Distanz erfolgt nur der Kursvergleich. Eine Eingabe in Metern mit gekoppeltem Vorwärtsflug kann für eine kurze Koppelnavigation verwendet werden. Die Horizontalkomponente ist die Wurzel aus dem Quadrat der Gesamtgeschwindigkeit abzüglich des Quadrats des Vertikaltempos. Die Richtung wird aus dem Kompass angenähert. Es fehlt eine unabhängige Messung des Bewegungsvektors. Nach mehr als 0,55 s zwischen verarbeiteten Proben verfällt die Marke. Bei 1,5 s Datenalter endet der aktive Anflug.
- Die Profile rechnen mit einer Sekunde Reaktionszeit und angenommenen Verzögerungen. Die Bremsstrecke ist v + v²/(2a) in Metern bei v in m/s und a in m/s². Für den entfernungsabhängigen Richtwert bleiben 8 m Reserve und eine untere Grenze von 2 m/s. Die Ergebnisse sind Hinweise.
- Das gewählte Bild wird in der Anwendung ausgewertet. Für eine laufende automatische Bildschirmabfrage wurde keine ausdrückliche Freigabe belegt. Berücksichtigt wurden [RSI EULA](https://robertsspaceindustries.com/en/eula) und [Nutzungsbedingungen](https://robertsspaceindustries.com/en/tos). Automatische SDK-Aktionen, Spieleingaben, Speicherzugriff und Hooks bleiben außen vor.
- Das lokale Displayprotokoll ergänzt hangar, visual=hangar und den optionalen Profilwert guide. Das Gerät erhält keine Bilder, Logzeilen, Rufnamen oder Standortkoordinaten. Übertragen werden nur Darstellungsparameter und die relativen Hinweise.

---

# Flight Assist 0.5.26 · 29.12.2026

Die vorhandenen Spielschnittstellen bleiben unverändert. Für die Bereitschaft zählt ein aktuelles Paket mit Spielerdaten außerhalb des Menüs. Die Darstellung akzeptiert nur die vom eingebundenen SDK beschriebenen Schildaufteilungen mit einer, zwei oder vier Flächen. Das Signal für Bodenkontakt beendet den Zielhinweis der Endanflugansicht.

Der Browser meldet dem lokalen Display-Manager die Darstellungsart tiles, ship oder final. Ohne Angabe gilt die Kachelansicht. Die Werte der Vorschau stammen weiter vom PC. Ereignismarker sind lokale Zeitmarken ohne eigene Messwerte. Automatische SDK-Aktionsketten bleiben gesperrt.

---

# Flight Assist 0.5.25 · 29.12.2026

Der SDK-Vertrag bleibt unverändert. VehicleShields.faces in src/Proto/sc/game/telemetry/v1/types.proto beschreibt eine Schildblase, zwei Flächen in der Reihenfolge vorn und hinten oder vier Flächen vorn, hinten, links, rechts. Fehlende Sektoren bleiben neutral. Hülle, Schilde gesamt, Reaktoren, Triebwerke und Waffen verwenden die bereits aufbereiteten Werte des DisplayFeed. Die Silhouette ist modellunabhängig.

Endanflug verwendet Radarhöhe und Vertikalgeschwindigkeit getrennt. Während Quantum sind diese Flugwerte ausgeblendet. Die horizontale Geschwindigkeit im Flugtrainer ist weiterhin eine lokale Schätzung. Statusmeldungen der Browser und die Eingabe per lokalem InputButtons-Polling dienen ausschließlich der Anzeige und dem Flugbuch. Es gibt keine Spielsteuerung, keinen Speicherzugriff und keine neuen SDK-Aktionsketten.

---

# Flight Assist 0.5.24 · 29.12.2026

Die Datenbasis bleibt unverändert. In src/Proto/sc/game/telemetry/v1/types.proto sind altitude (Feld 6, optional) und radar_altitude (Feld 7) getrennt. Für die Anzeige von Radarhöhe ist HasAltitude keine Voraussetzung. Die bisherige Plausibilitätsprüfung und Ausblendung im Quantum-Flug bleiben erhalten.

Die Landungsnote wird lokal aus dem früheren Messpunkt und dem Übergang zum Landestatus abgeleitet. Benötigt werden ein positiver Zeitabstand von höchstens 0,55 Sekunden und plausible Geschwindigkeiten. Der horizontale Wert ist eine Schätzung. Die Warntonpriorisierung und die Browserpause verwenden keine neuen Spielschnittstellen. Automatische SDK-Aktionsketten bleiben gesperrt.

---

# Flight Assist 0.5.23 · 29.12.2026

Die Erweiterungen verwenden vorhandene, lesende Daten. Anzeigen liefern dem PC nur für die Übersicht normierte Kachelkennungen, Positionen, Größen, Seitenschlüssel, Design und Verbindungszustand. Beim aktiv angeforderten PC-Designer wird weiterhin das Layout ausgetauscht. Keine Spielaktionen und keine neue Schnittstelle zum Spiel.

Das Flugbuch verwendet bestätigte Pilotendaten, Bodenkontakt, Vertikal- und Gesamtgeschwindigkeit, Radarhöhe, Fahrwerk, Schilde und Quantum-Status. Horizontaltempo wird als Quadratwurzel aus der Differenz der quadrierten Geschwindigkeiten geschätzt, sofern plausibel. Das Fahrwerksintervall beginnt mit beobachtetem Wechsel auf ausgefahren. Die Streuung basiert auf bis zu 50 Vertikalproben der letzten fünf Sekunden. Sanft bedeutet höchstens 2 m/s Sinken und 5 m/s horizontal, hart mindestens 6 m/s Sinken. Diese Einstufungen sind Anwendungsvorgaben. Der Bericht zählt beobachtete Übergänge und erkannte Warnereignisse. Bei Datenlücken ab 1,5 s werden keine Übergänge konstruiert.

Finanzsummen basieren auf bestätigten Saldoänderungen und benötigen beide Freigaben. Die Kachel für fehlende Werte kennt keine geheimen Freigaben. In mehrdeutigen Fällen nennt sie Prüfschritte. Höhen über Grund oder Triebwerksdaten werden nicht ergänzt, wenn das SDK sie nicht liefert.

---

# Flight Assist 0.5.22 · 29.12.2026

Keine neuen Datenfelder, Spielbefehle oder externen Dienste. Für Anzeigen wird derselbe lokale Telemetriedatensatz wie für die Flugauswertung verwendet. Eine Revision trennt wechselnde Akteure, Schiffsklassen, Pilotenstatus, Sprungzustände und Ziele. Späte Zusatzwerte aus dem vorigen Kontext werden verworfen. Der Spielername dient im Anzeigedienst ausschließlich dem lokalen Abgleich.

Bei einem isolierten Sauerstoffwert null oder einem auffälligen Abfall in atembarer Luft nach hohem bzw. unbekanntem Stand ist eine zweite Probe innerhalb von zwei Sekunden erforderlich. Bildschirmabfragen zählen nicht als Sensorproben. Laufender Abfall bleibt erkennbar. Für das Betreten der Rampe gibt es weiterhin keinen belegten Trigger. Der automatische Gruß nutzt den bestätigten Übergang auf den Pilotensitz und unterscheidet Schiffsklassen.

---

# Flight Assist 0.5.21 · 29.12.2026

Die neuen Anzeigen verwenden weiterhin die lokale, lesende Telemetrie. Die Landeleiste verlangt aktuelle Pilotendaten, positive gültige Radarhöhe und eine endliche Vertikalgeschwindigkeit. Bei ausgewählter Landeseite oder erkannter Landephase wird sie nur außerhalb von Quantum und vor dem Bodenkontakt angezeigt. Die Höhenmessung ist nicht um eine Schiffshöhe korrigiert. Keine Vorhersage des Aufsetzens. Warnungstypen entsprechen den bestehenden Signalen zu Rakete, Annäherung, Boost und Sauerstoff.

Der PC startet eine gerätegebundene, flüchtige Designer-Sitzung. Über GET /events werden neben Messwerten eigene Designer-Ereignisse an dieses Gerät gesendet. POST /design akzeptiert nur im Rahmen der Sitzung das aktuelle Profil mit Anzeigegröße oder Bestätigungen und Abbruch. Nur der lokale PC erstellt und bestätigt Entwürfe. Der Browser bestätigt den Speichervorgang. HEAD /ping misst mit Gerätezugang die Antwortzeit. Alle drei Routen gehören zum optionalen lokalen TLS-Dienst. Keine Befehle an das Spiel, keine Netzwerkroute zum Ändern der PC-Einstellungen. Die vorhandene QR-Kopplung bleibt separat.

---

# Flight Assist 0.5.20 · 29.12.2026

Die Anzeige wertet zusätzlich das bereits gelieferte Game.MenuOpen als Standby aus. Negative Restzeit und Reststrecke werden ausgeblendet. Eine unterbrochene Übertragung und ein Spielmenü haben unterschiedliche Zustände. Die Browserüberwachung prüft den Datenkanal zwischen PC und Browser. Die optionale Kopplung ändert keine Spielberechtigungen.

Die 33 auswählbaren Kacheln enthalten auch berechnete und lokale Werte wie Ankunft, Restzeit und Uhrzeit. Die Schildseiten folgen der gemeldeten Zahl der Flächen. Das Schiffsmodell bei Begrüßungen erfordert weiterhin ein bestätigtes Pilotensitzsignal. Keine neue SDK-Aktion, keine Erkennung der Rampe oder eines Questabschlusses.

---

# CLIN Flight Assist 0.5.19 · 29.12.2026

Es bleibt bei einem bestehenden lokalen gRPC-Telemetriestrom. Die Anzeige liest ausschließlich freigegebene Werte aus FlightSample, Systems und dem zugehörigen TelemetryStreamResponse. Fahrwerk, Flugmodus, Rollen, Crew und Fortbewegung erzeugen die Anzeigesituation. Der Wechsel nach mindestens 550 ms ändert nur die Darstellung. Quantum, Salvage und Mining werden aus den Statuswerten abgeleitet. Danach haben ausgefahrenes bzw. ausfahrendes Fahrwerk, Waffenmodus und Cockpit Vorrang in dieser Reihenfolge. Ein unbesetzter Pilotensitz liefert keine alten Schiffswerte.

Der Gerätekanal ist von der Spielverbindung getrennt. Das optionale Kestrel-Modul stellt die Anzeige per HTTPS und Server-Sent Events bereit. Der einzige schreibende Netzwerkaufruf verbraucht eine befristete Kopplungseinladung. Keine Passphrase, Rohframes, Sitzkennung, Game.log-Zeilen, Missionsdetails oder SDK-Befehle im Browser. Kontostand nur zusätzlich bei freigegebenem Gerät, aktiven Finanzfunktionen und ausgeschalteter Privatsphäre. Die Zugriffsdaten pro Gerät werden als Fingerabdruck gespeichert. Das Zertifikat liegt benutzergebunden geschützt im Datenordner.

Lokale Anzeige mit Zielintervall 50 ms, Netzwerk mit 100 ms und Unterdrückung identischer Frames bis zum nächsten Lebenszeichen. Nach 1,5 Sekunden ohne frisches SDK-Frame liefert der Dienst offline. Browser haben zusätzlich eine Frist von 2,6 Sekunden für ausbleibende Übertragung. Die Werte sind Zielintervalle und keine garantierten Leistungswerte.

---

# CLIN Flight Assist 0.5.18 · 29.12.2026

Für die Erstbegrüßung verwendet CLIN VehicleState.name, manufacturer und class_name aus demselben bestätigten Raumschiff-Pilotenframe. Die tatsächlich aufgezeichneten Paare waren ANVL_Asgard mit Anvil Asgard und ORIG_m80 mit Origin M80. Der Hersteller kann in anderer Schreibweise vorliegen. Bekannte Herstellerpräfixe und Kürzel werden entfernt, Varianten bleiben erhalten.

Falls das Anzeigefeld fehlt oder nur die interne Kennung enthält, wird allein eine bekannte normalisierte Modellbezeichnung nach dem Herstellerkürzel übernommen. Keine Wiedergabe roher technischer Kennungen. Zu Fuß wird kein Modell aus früheren Sitzungen übernommen. Das Sitzereignis, die Mindestdauer und die Erkennung der Rückkehr bleiben unverändert. Keine zusätzlichen SDK-Aufrufe oder Spielaktionen.

---

# CLIN Flight Assist 0.5.17 · 29.12.2026

Im Projekt liegt das Schema sc.game.telemetry.v1 aus SDK 5.0.0. Abgeglichen mit der veröffentlichten RSI-Referenz für [ActorState](https://developers.robertsspaceindustries.com/sc/sdk/5.0.0/api/sc-game-telemetry-v1/messages/actorstate/), [GameEventType](https://developers.robertsspaceindustries.com/sc/sdk/5.0.0/api/sc-game-telemetry-v1/enums/gameevent-gameeventtype/) und [TelemetryStreamResponse](https://developers.robertsspaceindustries.com/sc/sdk/5.0.0/api/sc-game-telemetry-v1/messages/telemetrystreamresponse/).

- Verwendet werden fortlaufende Frames und InGame. Nach OnFoot oder EVA muss Seated mit Pilot, Spaceship und class_name mindestens 0,75 Sekunden bestätigt sein. Eine Verzögerung der Rollenzuweisung wird bis 15 Sekunden ab dem Hinsetzen toleriert. Der Beginn des Hinsetzens beendet die Zeitmessung für die Rückkehr.
- Ein längerer Empfangsausfall ab 1,5 Sekunden, Menüs und unbekannte Zustände brechen die laufende Erkennung ab. FrontEnd leert die Besuchsliste. Ein beim Verbinden bereits besetzter Pilotensitz wird nach Bestätigung still vorgemerkt.
- Das SDK dokumentiert Sitzwechsel. Ein eigener Übertritt über eine Rampe ist nicht belegt. In 15.125 aufgezeichneten OnFoot-Frames war vehicle.state.class_name durchgehend leer. Die überprüften Game.logs liefern keine belastbare Eintrittszeile. ClearDriver, ein Spawn, der Türzustand und die Kartenposition sind keine hinreichenden Auslöser.
- Die optionale Tastenkombination verarbeitet nur eine lokale Benutzermeldung. Keine SDK-Befehle, keine Eingabe an das Spiel und keine Änderung der Protobuf-Dateien.

---

# CLIN Flight Assist 0.5.16 · 29.12.2026

Es wurden keine neuen SDK-Felder, Freigaben oder Spielaktionen hinzugefügt. Neun Aegis-Ansagen verwenden die bestehenden Übergänge geardown, gearup, touchdown, engineOn, engineOff, shieldOn, shieldOff, weaponOn und weaponOff. Unbekannte Schild- oder Waffenwerte belegen kein Abschalten. ops.ATC kommt weiterhin ausschließlich aus der vorhandenen Erkennung einer genehmigten Hangaranfrage im deutschen Game.log. Ein Sprachclip selbst erzeugt kein Ereignis. Ein Hangarplatz, eine Toröffnung, eine Start- oder Landeerlaubnis werden daraus nicht abgeleitet.

---

# CLIN Flight Assist 0.5.15 · 21.12.2026

Unveränderte Telemetrie. Der Boost-Monitor nutzt vehicle.state.flight.instruments.boost.reserves im Bereich 0 bis 1. Audio und HUD werden lokal erzeugt. Keine zusätzlichen SDK-Aktionen oder Lagewerte.

---

# CLIN Flight Assist 0.5.14 · 21.12.2026

Unveränderte SDK-Basis 5.0.4. Die Skala verwendet die bereits korrigierte Radarhöhe. Vertikalrate, VTOL, Pilot, Flug- und Landestatus bleiben Grundlage. Die bewegte DEMO in der Vorschau liefert keine Telemetrie an das Programm. Keine verifizierten Lagewinkel.

---

# CLIN Flight Assist 0.5.13 · 21.12.2026

SDK 5.0.4, types.proto. VehicleFlightInstruments.radar_altitude in m und vertical_speed_indicator in m/s. VehicleFlightState.vtol = Deployed (3). ForceFeedbackFrame.angular enthält Achsenrückmeldungen, keine Lagewinkel. heading ist der Kompasskurs. Kein verifizierter Pitch/Roll oder separater Bodenabstand an Bug und Heck. Keine SDK-Aktionen.

---

# CLIN Flight Assist 0.5.12 · 21.12.2026

Keine neuen SDK-Zugriffe oder Aktionen. Die Anzeigeoption nutzt die vorhandene Erkennung des Vordergrundprozesses. Keine Änderungen an Star Citizen oder den SDK-Sperren.

---

# CLIN Flight Assist 0.5.11 · 20.12.2026

Keine Änderung an SDK, Telemetrie oder Spielsteuerung. Automatische SDK-Aktionsketten bleiben gesperrt.

---

# CLIN Flight Assist 0.5.10 · Desktop T1 · 20.12.2026

SDK 5.0.4 enthält actor.vitals.hunger und actor.vitals.thirst. Höhere Werte bedeuten größere Reserven. Prozent = 100 × current / max. Nur endliche Werte mit max > 0 und 0 ≤ current ≤ max sind zulässig. Gesundheit und Blutsauerstoff folgen derselben Berechnung. Die Feldauswahl nutzt das Protobuf-Schema und ergänzt beobachtete indizierte Felder. Der Inspector lässt Spielername und bestimmte IDs aus. Der Kontostand stammt aus der stabilisierten Buchhaltung. Zeit, Flugphase und Buchungsdifferenzen sind lokal ermittelte Werte. Keine neuen Spielaktionen.

---

# CLIN Flight Assist 0.5.9 · Desktop T1 · 20.12.2026

Lokaler Entwicklungsstand auf Grundlage des vorliegenden Quellpakets 0.5.8 Desktop T1. Frühere Abschnitte dokumentieren die Historie. Kein Tag und keine Veröffentlichung von 0.5.9. Der Git-Arbeitsbaum von main einschließlich DEPLOY.cmd und GitHub Actions lag hier nicht vor.


## Schnittstellen

Keine neue Spielschnittstelle, kein SDK-Schreibzugriff. Bestehende Aufnahme sperrt die Installation. Das offizielle Repository Shallie-ctrl/CLIN-Flight-Assist bleibt fest vorgegeben. Erwartet werden ein stabiles Release vX.Y.Z und die Dateien CLIN-Flight-Assist-X.Y.Z-Setup.exe sowie CLIN-Flight-Assist-X.Y.Z-Setup.exe.sha256 mit reinem Hexwert. Eine unvollständige Veröffentlichung lässt den Knopf gesperrt.

---

# CLIN Flight Assist 0.5.8 · Desktop T1 · 20.12.2026

Lokaler Teststand auf Grundlage von 0.5.7 Desktop T2.3. Dieser Eintrag hat Vorrang vor den historischen Abschnitten. Keine Veröffentlichung oder Windows-Abnahme. Alle übrigen angenommenen Aufgaben bleiben gültig.

## Schnittstellen und Blockaden

Die bestehende SDK-Beobachtung vergleicht bestätigte Kontostände. Der erste Wert dient als Basis. Differenzen sind Nettobewegungen, bei mehreren Buchungen zwischen zwei Messungen fehlen die Einzelbeträge. Ursache und Material werden nicht geraten. Keine Änderung der Buchführung oder der Protobuf-Definitionen. Automatische SDK-Aktionsketten bleiben gesperrt.

**Blockiert** bleibt die automatische Raffinerieerkennung. In Game(2).log mit 26.416 Zeilen liefern die untersuchten Treffer unter anderem Objekte, NPCs und zwei Shopantworten in Levski. Kein belastbarer Datensatz mit Auftragsstart, Material, Menge, Kosten und Dauer. Kein verifiziertes Auftragsfeld im vorliegenden SDK. Ein Ladenkauf startet nie einen Timer. Unter Widgets → Raffinerie einen Titel und die verbleibenden Minuten eingeben. 42 Stunden entsprechen 2520 Minuten. Mehrere manuelle Timer bleiben möglich.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.3 · 20.12.2026

Unveröffentlichter Teststand auf Desktop T2.2. Diese Angaben haben Vorrang vor früheren Statusmeldungen. Alle übrigen angenommenen Aufgaben bleiben gültig.

## Schnittstellen

Die bestehende FlightRules-Berechnung für Sinkrate und Hochziehen wird auch von W13 verwendet. Radarhöhe mit Schiffsoffset, gemessene Vertikalgeschwindigkeit und bestehende Schiffsgrenzen. PROX bleibt eine separate, ungerichtete Anzeige. Keine abgeleiteten Lagewinkel aus Steuerachsen. Schiffsklasse aus ShipClass, Mission aus TrackedContract.Details und aktueller Aufgabe. Keine zusätzlichen Schreibzugriffe oder automatischen SDK-Aktionen.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.2 · 20.12.2026

Unveröffentlichte Testkopie auf T2.1. Dieser Abschnitt und die Ergänzung T2.1 haben Vorrang vor früheren Angaben.

## Datenquellen

Vorhandene SDK-Verbindung und FlightSample, Game.Debug für FPS und Ping, Actor.Vitals für Vitalwerte, Actor.State.TrackedContract.Details mit ObjectivesCompleted, ObjectivesTotal und optionalem EndsAtUnixMs. Fahrzeugwarnungen über Vehicle.State.Annunciators, MISL und PROX ab Stufe 3. PROX ist keine eindeutige Bodenrichtung. Geld über BalanceTracker, keine zweite Buchung. Zeitmessung lokal. Keine neuen Schreibzugriffe auf das Spiel.

---

# CLIN Flight Assist 0.5.7 · Desktop T2.1 · 20.12.2026

Keine neue SDK-Funktion. Die laufende CLIN-Instanz empfängt nur die acht festgelegten lokalen Anzeigebefehle. Kein Tastaturversand, keine Spielaktionen, kein Laden von VoiceAttack-Profilen. AURORA ist eine lokale Audioquelle für vorhandene Ereignisse.

---

# CLIN Flight Assist 0.5.7 · Desktop T2 · Fehlerkorrekturen 1 · 20.12.2026

Keine zusätzliche SDK-Schnittstelle. Vorhandene Flugphase und manuelle Übersteuerung werden getrennt angezeigt. Game.log bleibt eine lokale Lesequelle. Keine neue Fluglagenmessung, Spielsteuerung oder automatisierte SDK-Aktionskette.

---

# 0.5.7 Voice · Desktop T1 · 20.12.2026

Das mitgelieferte types.proto definiert ActorVitals.oxygen als Blutsauerstoff mit current/max. BreathableAtmosphere bezieht sich auf die Umgebung. Keine direkte Aussage über einen Hangar oder Helm. Daten aus VehicleFlightInstruments liefern Geschwindigkeit, Radarhöhe, optionale absolute Höhe und Vertikalrate. Master Mode und Sammelstatus der Türen sind enthalten. Rotationsachsen der Eingabe liefern keine bestätigte Fluglage. Quantum nutzt ausschließlich den vorhandenen Travel-Zustand, optionale ETA und Streckenwerte. Bei Einstieg während einer Reise bleiben Gesamtdauer und Gesamtfortschritt unbekannt. Quantum-Tempo zeigt die allgemeine Instrumentengeschwindigkeit während der Reise, eine eigene Quantum-Messgröße ist unbestätigt. Keine neuen SDK-Aktionen.

---

# 0.5.7 · 19.12.2026

Unveränderte SDK-Anbindung. Beim Übergang in Traveling gilt der erste gültige Wert von eta_seconds über 0 und unter 86400 innerhalb von sechs Sekunden als Schätzung. Kein Hochrechnen aus Entfernung. Eine laufende Reise ohne beobachteten Start löst keine Standardzeitansage aus. Zeit und Entfernung bleiben getrennt.

---

# 0.5.6 · 19.12.2026

Die Symboländerung lässt SDK-Schema, Datenquellen und Lesezugriffe unverändert.

---

# 0.5.5 · Finanzdaten

actor.state.uec_balance und die vorhandene lokale Spielerkennung dienen der Stabilitätsprüfung. Die Erfassung verarbeitet echte SDK-Pakete, auch ohne aktivierte Inspector-Aufnahme. Neue Kontostände müssen mindestens 0,4 Sekunden stabil sein, null mindestens zwei Sekunden. Ab 1,5 Sekunden Datenlücke wird neu initialisiert. Ort und verfolgte Mission sind optionaler Kontext. Der Zahlungsgrund ist unbekannt, bis er ausdrücklich ergänzt wird. Keine Erkennung von Transferpartnern und keine Spielbefehle.

---

# SDK und Datenquellen

Der Proto-Ordner ist mit dem gelieferten SDK-Paket sc-5.0.4 bytegleich. Die enthaltene ursprüngliche SDK_VERSION.md bleibt erhalten. Der Client verwendet den lokalen TelemetryStream. Keine Spielaktionen, keine TriggerAction-Ketten, keine Tastatursimulation. Die Regelklärung mit CIG für aktive Automatisierung bleibt offen.

| Quelle | Auswertung |
|---|---|
| flight.state, flight.instruments, power, master_mode | Fahrwerk, gelandet, VTOL soweit vorhanden, Tempo, Vertikalgeschwindigkeit, gültige Radarhöhe, Motor und Modus |
| annunciators.prox | Stärke der Meldung. Keine bestätigte Kollision. IFCS-Assistenten sind keine Freigaben |
| doors.open_state und lock_state | Gesamtsignal. In der Aufnahme durchgehend geöffnet und entriegelt. Keine sichere Einzelrampe |
| quantum_travel | Ziel sofern benannt, eta_seconds und remaining_distance_m nur während der Reise. Bei vorzeitigem Ende keine bestätigte Ankunft |
| actor.state.tracked_contract | Aktuell verfolgter Auftrag, Auftraggeber, sichtbares Ziel, Zähler und optional Frist. Verschwinden belegt keinen Abschluss |
| actor.state.uec_balance | Stabilitätsprüfung für Saldoänderungen. Grund und Missionsbezug bleiben unbestätigt |
| Game.log | Eine neue HUD-Benachrichtigung zur Hangargenehmigung. Weitere Funkkommunikation, Anzeige und Entfernen der Meldung sind keine neue Freigabe |

Blockiert bleiben automatische Erfassung von Ruf und Blaupausen, Quest- oder normalen Markerdistanzen, eindeutigen Transaktionsgründen, Rampen, Hangarnummern, Torstellungen, Start- und Dockingfreigaben. Dafür fehlen eindeutige Datenbeispiele. Ein Dienstname im Log reicht nicht.

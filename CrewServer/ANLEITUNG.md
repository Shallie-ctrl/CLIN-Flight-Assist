# Flight Assist 0.5.44 · Crew Link auf Ubuntu

Die Lagepläne am PC funktionieren ohne diesen Dienst. Für die gemeinsame Einsatzleitung müssen der aktive Host und die beteiligten Clients Version 0.5.44 verwenden. Vorhandene ältere Clients behalten die bisherigen Crew-Funktionen. Ein älterer Server bietet keinen gemeinsamen Lageplan.

Pro Crew-Raum gibt es einen aktiven Einsatz. Die Leitung teilt in der Anzeige unter Flight Deck → Crew Planner → Ship Commander ein Schiff. Der Host prüft Auftrag, Rolle, Nutzer, Ziel, Sitzung und Versionsstand des Plans. Er führt keine Spielaktion aus. Bei einem Neustart wird der aktive Einsatz verworfen. Nur ausdrücklich gespeicherte Besatzungsprofile werden neben den bisherigen Hostdaten in ship-profiles-44.bin abgelegt. Darin stehen interne Mitgliedskennungen, Stationen, Rollen und Aufträge. Auf Linux gelten private Dateirechte. Zum Löschen im selben Schiff und Modulzugang das Profil über „Löschen“ entfernen. Der Ersatzhost bleibt eigenständig.

Bei einem bestehenden Dienst beendet der Einrichtungsassistent die Installation. Das Verzeichnis /var/lib/flightassist-crew samt Identität und Vertrauensdaten unbedingt bewahren. Das Paket führt keine automatische Migration durch. Nur die zum System passende ausführbare Datei bei gestopptem Dienst durch die geprüfte Fassung ersetzen, vorher die alte Datei und die privaten Dienstdateien geschützt sichern. Nach dem Start Host-ID und bestehende Mitgliedschaft prüfen. Auf einem neuen Server zuerst die folgende Anleitung lesen.

Der Ubuntu-Mietserver mit systemd ist der Hauptserver. Der PC-Host bleibt als Ausfallschutz verfügbar. Sie enthält eine eigenständige Linux-Anwendung für x64 und ARM64. Der Dienst arbeitet ohne laufendes Spiel. Ein Mitglied mit Windows und Flight Assist verwaltet die Crew. Wer am PC selbst hostet, braucht dieses Paket nicht.

**Vor dem Internetbetrieb** mit zwei PCs testen. Das Paket enthält einen neuen Netzwerkdienst und wurde noch nicht unabhängig sicherheitsgeprüft. Verbindungen sind zum Host verschlüsselt. Der Betreiber des Hosts kann die aktuell freigegebenen Spielwerte sehen. Nur bekannte Personen einladen und den Port nach Möglichkeit auf deren Quelladressen einschränken.

## Geführter Start von Windows

1. Das komplette Ubuntu-Paket in einen eigenen Ordner entpacken. Unter Windows **MIETSERVER.cmd** öffnen. Der Assistent verwendet den OpenSSH-Client von Windows. Bei abweichenden SSH-Profilen, einem Server mit ausschließlich IPv6 oder fehlendem Windows-Client die manuelle Einrichtung unten verwenden.
2. SSH-Benutzer, öffentliche IPv4 oder DNS-Namen und SSH-Port eingeben. Bei unverändertem Standardport 22 einfach Enter drücken. Bei einem neuen SSH-Schlüssel den Fingerabdruck über die Serverkonsole des Anbieters prüfen. Bei einer Abweichung abbrechen. Zugangsdaten nur in die lokale SSH- oder sudo-Abfrage eingeben. Keine Passwörter oder Einladungen verschicken.
3. Die erste Prüfung liest Betriebssystem, CPU, systemd, Port und vorhandenen Dienst. Bei **TCP 38441 frei** kannst du mit N anhalten oder den Upload mit J bestätigen. Bei einer bereits eingerichteten Instanz wird nichts ersetzt. Der Upload geht in einen neuen privaten Unterordner im Home-Verzeichnis des SSH-Benutzers. Je nach Anmeldung können mehrere SSH-Abfragen erscheinen.
4. Nach dem Upload folgen die Prüfung der Dateien und die Frage nach der Installation. Die erreichbare Serveradresse ohne Port angeben. Erst die letzte Bestätigung legt den Dienst an. Die hochgeladene Kopie im angezeigten Unterordner wird danach nicht mehr benötigt. Falls du nicht alleine am Bildschirm bist, den Code zunächst verborgen lassen. Die Installation verändert keine Firewall. Ist TCP 38441 noch gesperrt, mit dem Anbieter und auf dem Server gezielt für die Gruppe freigeben. SSH und andere bestehende Regeln unverändert lassen.
5. Die folgenden PowerShell-Zeilen auf dem eigenen PC prüfen die TCP-Erreichbarkeit, noch keine Crew-Berechtigung.

```powershell
$server = Read-Host "IPv4 oder DNS-Name des Mietservers"
Test-NetConnection -ComputerName $server -Port 38441 -InformationLevel Quiet
```

Bei **True** die Leitung wie unter Abschnitt 2 koppeln. Bei **False** Dienststatus, Adresse und beide Firewalls kontrollieren. Für den Einsatz in zwei Haushalten anschließend einen echten Gast aus dem zweiten Netz koppeln.

## 1 · Manuelle Installation prüfen

Das ZIP in einem eigenen Ordner entpacken. Das Skript wählt die Architektur mit `uname -m`. Im entpackten Verzeichnis ausführen.

```bash
bash installieren.sh --check
```

Dieser Aufruf prüft die enthaltenen Dateien und startet nur die Hilfe. Er installiert nichts. Ein aktuelles Ubuntu mit glibc, OpenSSL, ICU und den üblichen Systembibliotheken wird vorausgesetzt. Keine separate .NET-Installation erforderlich. Bei fehlenden Ausführungsrechten nach dem Transfer die Rechte mit `chmod 755 linux-*/FlightAssist-CrewServer` setzen.

## 2 · Dauerbetrieb als eigener Dienst

```bash
sudo bash installieren.sh
```

Als Host die von den Mitspielern erreichbare Adresse des Mietservers eingeben. Keine URL und keinen Port anhängen. Das Skript fragt vor der Einrichtung nach und bricht bei einer bestehenden Einrichtung ab. Es legt nur den Dienst `flightassist-crew`, einen unprivilegierten Benutzer gleichen Namens, die zugehörige Gruppe und eigene Pfade an. Es ändert weder CLARA noch die Firewall. TCP 38441 muss bei Bedarf im Server- und Anbieterfilter gezielt erlaubt werden. Ausschließlich dieser Port ist für Crew Link vorgesehen. Die Star-Citizen-Telemetrie und der lokale Tablet-Server bleiben privat.

```bash
sudo systemctl status flightassist-crew --no-pager
sudo cat /var/lib/flightassist-crew/Leitung.txt
```

Die Datei enthält eine einmalig nutzbare Leitungseinladung. Sie ist zehn Minuten gültig. **Nur selbst verwenden.** Nicht an Gäste schicken und nicht in Screenshots, öffentliche Tickets oder Git übernehmen. Im Windows-Programm unter **Crew Link** deinen Rufnamen eintragen, **Zugang auf diesem PC merken** einschalten, den Inhalt der Datei einfügen und **Beitreten** wählen. Die Host-ID mit dem im Dienststart ausgegebenen Präfix vergleichen. Bestätige erst dann die Verbindung.

Für weitere Spieler im verbundenen Flight Assist den Bereich **Crew erstellen und Gäste einladen** öffnen. Das Adressfeld kann beim öffentlichen Server leer bleiben. **Einladung erstellen** und **Kopieren** nutzen. Für jeden Gast einen neuen Code erzeugen. Unter Mitglieder einmalig zulassen oder dauerhaft vertrauen. Bereits gekoppelte Gäste finden das Ziel nach **Neu laden** links in der Hostliste. Bei einer Testversion und der regulären Ausgabe sind die Zugangsdaten getrennt. Zur ersten Nutzung der regulären Version eine neue Einladung erzeugen und alte Geräteeinträge entfernen.

## 3 · Verwaltung und Wiederherstellung

```bash
sudo journalctl -u flightassist-crew -n 30 --no-pager
sudo systemctl reload flightassist-crew
sudo cat /var/lib/flightassist-crew/Leitung.txt
```

**Reload** verwirft alle offenen Einladungen und erzeugt eine neue für die Leitung. Bestehende Geräte bleiben gekoppelt. Eine verbrauchte Datei kann noch auf dem Server liegen. Das Neuladen ist nur bei Bedarf nötig. Bei verlorenem Zugang einen neuen, freien Rufnamen verwenden. Alte Leitungsrechte bei Bedarf über die lokale Konsole widerrufen.

Die Konfiguration liegt in `/etc/flightassist-crew.env`. CREW_NAME bezeichnet den Raum, CREW_LIMIT die Teilnehmerzahl einschließlich Leitung (2 bis 32), CREW_PORT den lokalen Port und CREW_ADDRESS die erreichbare Adresse. Bei einer Änderung `sudo systemctl restart flightassist-crew` ausführen. Die Raumidentität gehört zum Datenverzeichnis. Eine Umbenennung löscht keine Geräte. Bei einer Adressänderung neue Einladung übermitteln.

Für die lokale Verwaltung zuerst den Dienst stoppen. Eine zweite Instanz kann dasselbe Datenverzeichnis nicht gleichzeitig verwenden.

```bash
sudo systemctl stop flightassist-crew
sudo -u flightassist-crew env DOTNET_BUNDLE_EXTRACT_BASE_DIR=/var/lib/flightassist-crew/.net /opt/flightassist-crew/FlightAssist-CrewServer --dir /var/lib/flightassist-crew --bind 127.0.0.1
```

In der Konsole zeigt `list` die Einträge. `revoke ID` widerruft den ausgewählten Zugang einschließlich Leitung. `cancel` verwirft Einladungen. `stop` beendet die Konsole. Danach `sudo systemctl start flightassist-crew` verwenden. Der normale Dienst ist unabhängig vom Fenster eines PCs.

Für ein späteres Update den Dienst stoppen, das private Datenverzeichnis geschützt sichern, den zur CPU passenden geprüften Programmstand in `/opt/flightassist-crew` austauschen und den Dienst erneut starten. Die Schlüssel und die Mitgliederdatei müssen erhalten bleiben. Zum Stilllegen `sudo systemctl disable --now flightassist-crew` ausführen und die externe Portfreigabe entfernen. Die Daten bleiben erhalten.

## 4 · Optionaler Start ohne Installation

```bash
bash start.sh --address SERVERADRESSE --port 38441 --name Crew --max 12
```

SERVERADRESSE ersetzen. Über `admin SERVERADRESSE` eine Leitungseinladung in der angezeigten Datei erstellen. Der manuelle Betrieb hat standardmäßig ein eigenes Profil im Datenordner des Benutzers. Für einen reinen lokalen Test `--bind 127.0.0.1 --address 127.0.0.1` verwenden. Ohne Bind-Option lauscht der Host auf allen unterstützten Schnittstellen. Unter Windows ist „Host starten“ bereits im PC-Programm integriert.

## 5 · PC nur bei Ausfall nutzen

1. **Normalbetrieb**. Am PC den Mietserver über die private Leitungseinladung verbinden und „Zugang auf diesem PC merken“ aktivieren. Für Gäste je einen eigenen Code ausstellen. Auf dem Mietserver dauerhaft vertrauen. Namen, Schiffe und Notrufe werden nur zwischen Nutzern derselben Sitzung ausgetauscht.
2. **Einmalig vorbereiten**. Außerhalb einer aktiven Runde in Flight Assist den lokalen Host mit einem eindeutigen Namen wie „Crew Reserve“ starten. Am PC der Leitung wird „Dieser PC“ gespeichert. Die Gäste brauchen für diesen Host je eine zusätzliche Einladung mit der von außen erreichbaren Adresse des PCs. Alle dort ebenfalls dauerhaft zulassen und die Zugänge merken. Bei allen „Neu laden“ wählen. Zum Abschluss den lokalen Host stoppen. Keine privaten Datenordner zwischen PC und Server kopieren.
3. **Ausfallschutz wählen**. Auf jedem PC unter Hauptserver den Mietserver wählen. Rechts unter Ausfallschutz wählt nur die lokale Leitung „Dieser PC“. Gäste wählen den vorher gekoppelten PC der Leitung. „Automatisch wiederverbinden“ einschalten. Mit „Verbinden“ die gewählte Kombination übernehmen und optional mit „Beim Start anmelden“ für weitere Starts speichern.
4. **Beim Ausfall**. Nach zwei Netzwerkfehlern startet Flight Assist auf dem ausgewählten PC den vorbereiteten Host. Flight Assist muss laufen. Privatmodus und Testflug müssen aus sein. Der Ersatz startet ohne neue NAT-PMP-Anfrage. Damit andere Haushalte beitreten können, muss der Crew-Port dieses PCs unter der gespeicherten Adresse von außen erreichbar sein. Eine ausschließlich temporäre Freigabe reicht dafür auf Dauer nicht aus. Ist der PC nicht erreichbar, können Gäste weiter versuchen, einen der beiden Hosts zu erreichen. Sperren und abgelehnte Zertifikate lösen keinen Wechsel aus.
5. **Rückkehr**. Sobald der Mietserver wieder läuft, gemeinsam auf den Hauptserver zurückwechseln. Dazu den Mietserver auswählen und „Verbinden“ drücken. Danach auf dem PC der Leitung „Host stoppen“ wählen. Der Rückwechsel erfolgt bewusst gemeinsam, damit die laufende Ersatzrunde nicht unerwartet unterbrochen wird. Rollen, Antworten, Notrufe und Aufgaben beider Räume sind unabhängig.

## 6 · Grenzen

Die Crew ist ein freiwilliger Flight-Assist-Raum und kein automatischer Import der Ingame-Party. Der Host sieht die Verbindungsadressen und verteilt die freigegebenen Werte an verbundene Mitglieder. Keine Steuerrechte, keine Tasteneingaben, keine Rohprotokolle. Das Serverprogramm führt keine Historie der Vitalwerte. Es speichert TLS-Identität, vertrauenswürdige bzw. gesperrte Geräte und zugehörige Rollen. Serverzugang und Datenordner wie Zugangsdaten schützen. Ein verlorener Rechner muss am Host widerrufen werden. Eine Gerätesperre ist keine personenübergreifende Sperre.

Eine Bereitschaftsabfrage, der Notruf und die Checkliste sind sitzungsbezogen. Nur ein bereits separat gekoppelter Ersatzhost kann bei Ausfall übernehmen. Die Clients wechseln unabhängig. Für eine gemeinsame Ersatzsitzung muss die gesamte Gruppe dieselben beiden Hosts wählen. Es erfolgt keine automatische Übertragung der Datenbank oder der Zugriffsrechte.

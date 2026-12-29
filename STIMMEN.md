# Flight Assist 0.5.18 · 29.12.2026

Die Erstbegrüßung verwendet die gewählte Stimme und den bisherigen Raumhall. Die Datei OperationsModelPhones.cs enthält mit eSpeak NG über Piper erzeugte, teilweise manuell angepasste englische Modellbezeichnungen. Die deutsche Version verwendet eine eigene Aussprache für Asgard und M80. Der Rufname Entrophie hat vorbereitete Lautschrift für beide Sprachen. Die bereitgestellte deutsche Hörprobe stammt aus dem lokalen Piper-Modell Thorsten High. Für diese Ansage wurden keine Spielaufnahmen verwendet.

---

# Flight Assist 0.5.17 · 29.12.2026

Die Begrüßung verwendet die ausgewählte normale Stimme. Der optionale leichte Hall besteht aus kurzen Reflexionen bis 237 Millisekunden. Er wirkt nur auf diese zwei Ansagen und ihre Hörproben. Bestehende Klangprofile wirken zusätzlich. Die deutschen und englischen Standardtexte enthalten vorbereitete Lautschrift. Individuelle Rufnamen werden mit Piper bei verfügbarem eSpeak NG nur im Arbeitsspeicher vertont. Die separate Hörprobe enthält Thorsten High und Kristin Medium. Für die neuen Ansagen wurden keine Originalstimmen nachgebildet.

---

# Flight Assist 0.5.16 · 29.12.2026

## Cockpit und Hangar

Die Quelle [Aegis Ship Computer Voice Lines vom 29.06.2025](https://www.reddit.com/r/starcitizen/comments/1lnqeli/) beschreibt eine Aufnahme im Spiel mit isolierter Bordcomputerlautstärke. Die private Testkopie enthält neun für Flight Assist gekürzte und im Pegel angepasste WAV-Dateien. Die Berechtigung zur Verwendung der Spielstimmen wurde von Benni mitgeteilt. Keine Veröffentlichung oder Freigabe zur Weiterverteilung durch dieses Paket.

| Dateistamm | Meldung |
|---|---|
| GearDown / GearUp | Fahrwerk ausgefahren / eingefahren |
| EnginesOnline / EnginesOffline | Triebwerke an / aus |
| SheildOnline / SheildOffline | Schilde an / aus, auch Shield wird erkannt |
| WeaponsOnline / WeaponsOffline | Waffen an / aus |
| LandingComplete | Aufgesetzt |

Der Ordnerimport akzeptiert diese Dateistämme mit WAV oder MP3. Maximal 12 MB und 15 Sekunden je Aufnahme. Eigene Zuordnungen gehen vor. Standardmeldungen mit verändertem Text oder eigener Lautschrift behalten die eingestellte Stimme. Als Ersatz für fehlende oder unlesbare Clips gilt die normale Stimmroute mit den bisherigen Windows-Ersatzeinstellungen. Für Warnungen hoher Priorität und dynamische Zahlen ist das Paket gesperrt. Die Quellen FlightReady, SystemsGreen, SystemsOffline und LaunchComplete sind nicht mit einem Ereignis verknüpft.

Die deutsche männliche ATC-Aufnahme stammt aus Thorsten High und die englische aus John Medium. Beide sind synthetisch, kein Original und kein Nachbau des Hangarsprechers. Das deutsche Sample hat eine für die Verständlichkeit angepasste Sprechgeschwindigkeit. Beide werden bei einem Build in Voices/FlightAssist abgelegt. Über ops.ATC lässt sich ein eigener passender Mitschnitt zuordnen.

## Zusätzliche Piper-Modelle

Die Modellkarten beschreiben die verwendeten Datensätze. Vor Verwendung in Streams oder Weitergabe die jeweilige Karte beachten. Die Modelle werden nur auf Wunsch über den bestehenden Downloadweg installiert. Die Testkopie enthält keine Modellgewichte.

| Modell | Datensatz laut Modellkarte |
|---|---|
| [Thorsten High](https://huggingface.co/rhasspy/piper-voices/blob/main/de/de_DE/thorsten/high/MODEL_CARD) | Thorsten, CC0 |
| [Pavoque Low](https://huggingface.co/rhasspy/piper-voices/blob/main/de/de_DE/pavoque/low/MODEL_CARD) | Pavoque, CC BY-NC-SA 4.0 |
| [Karlsson Low](https://huggingface.co/rhasspy/piper-voices/blob/main/de/de_DE/karlsson/low/MODEL_CARD) | [M-AILABS](https://www.caito.de/2019/01/03/the-m-ailabs-speech-dataset/), Hinweise wie bei Eva K und Ramona unten |
| [Kristin](https://huggingface.co/rhasspy/piper-voices/blob/main/en/en_US/kristin/medium/MODEL_CARD) und [John](https://huggingface.co/rhasspy/piper-voices/blob/main/en/en_US/john/medium/MODEL_CARD) | LibriVox, gemeinfreie Aufnahmen |
| [Bryce](https://huggingface.co/rhasspy/piper-voices/blob/main/en/en_US/bryce/medium/MODEL_CARD) | Bryce Beattie, gemeinfreie Aufnahmen |
| [LJ Speech High](https://huggingface.co/rhasspy/piper-voices/blob/main/en/en_US/ljspeech/high/MODEL_CARD) | LJ Speech, gemeinfreie Aufnahmen |

Der Stimmenvergleich beginnt mit Aegis. Danach folgen ab 6,2 Sekunden Thorsten und John als Hangaransagen. Ab 12,4 Sekunden folgen Thorsten High, Pavoque, Karlsson, Kristin, John, Bryce und LJ Speech High in dieser Reihenfolge. Die MP3 enthält Kapitelmarken.

---

# Flight Assist Desktop T2.3 · Stimmen und Nutzungsbedingungen

Stand 20.12.2026. Die ZIP-Dateien enthalten keine Sprachmodelle und keine Aufnahmen. Unter Copilot → Stimme lässt sich die jeweilige Modellkarte aufrufen. Der Download eines Modells und seiner Konfiguration erfordert Internet. Alle neuen Katalogeinträge bleiben bis zur persönlichen Auswahl inaktiv. Die Endpunkte wurden hier nicht mit echten Modelldateien getestet.

## Neue Katalogeinträge

| Stimme | Quelle und Stand |
|---|---|
| Cori High | [Modellkarte](https://huggingface.co/rhasspy/piper-voices/blob/main/en/en_GB/cori/high/MODEL_CARD) nennt LibriVox und gemeinfreie Trainingsaufnahmen. Cori Medium verwendet andere Daten. |
| Kerstin Medium | Der [Piper-Katalog](https://github.com/rhasspy/piper-samples/blob/master/voices.json) führt Modell und JSON. Der [Kerstin-Datensatz](https://github.com/rhasspy/dataset-voice-kerstin) steht unter CC0. Die individuelle [Modellkarte](https://huggingface.co/rhasspy/piper-voices/blob/main/de/de_DE/kerstin/medium/MODEL_CARD) ließ sich hier nicht vollständig abrufen. Vor Einsatz prüfen. |
| Eva K X-Low und Ramona Low | [Eva K](https://huggingface.co/rhasspy/piper-voices/blob/main/de/de_DE/eva_k/x_low/MODEL_CARD) und [Ramona](https://huggingface.co/rhasspy/piper-voices/blob/main/de/de_DE/ramona/low/MODEL_CARD) nennen M-AILABS, © 2017–2019 M-AILABS. [Lizenztext](https://github.com/rhasspy/larynx/blob/master/licenses/m-ailabs.txt). Bei Weitergabe der Quelldaten die Hinweise und Bedingungen erhalten. Keine Werbung mit dem Namen der Rechteinhaber ohne Erlaubnis. |
| Lessac Low, Medium und High | [Low](https://huggingface.co/rhasspy/piper-voices/blob/main/en/en_US/lessac/low/MODEL_CARD) und [High](https://huggingface.co/rhasspy/piper-voices/blob/main/en/en_US/lessac/high/MODEL_CARD) verweisen auf eine [Forschungslizenz für Blizzard-Daten](https://www.cstr.ed.ac.uk/projects/blizzard/2013/lessac_blizzard2013/license.html). Rechte am daraus abgeleiteten Modell für Flight Assist ungeklärt. Neue Downloads aller drei Varianten gesperrt. Vorhandene Dateien bleiben erhalten. |

Der [Piper-Katalog](https://huggingface.co/rhasspy/piper-voices) ist mit MIT gekennzeichnet. Die Datensatzbedingungen sind separat zu prüfen. Für bestehende Stimmen gelten weiterhin deren Modellkarten. Insbesondere vor monetarisierten Streams die Nutzungsbedingungen beachten. Die Auswahl im Programm ist keine Freigabe zur kommerziellen Nutzung oder Weiterverteilung.

## Machbarkeitsprüfung

- **Eigene Stimme trainieren:** [Piper-Training](https://github.com/OHF-Voice/piper1-gpl/blob/main/docs/TRAINING.md) erlaubt einen getrennten Trainingsprozess mit eigenen, eindeutig lizenzierten Aufnahmen, passenden Transkripten und Testdaten. Für Flight Assist sind ein deutsch- oder englischsprachiges Einzelsprechermodell im ONNX-Format und die zugehörige .onnx.json erforderlich. Ein solches Paar kann der vorhandene Import prüfen. Trainingsdaten, konkrete GPU-Ausstattung, Laufzeit und Kompatibilität der exportierten Lautzeichen sind offen. Keine integrierte Trainingsumgebung.
- **Synthetische Stimmen:** Die Klangregler verändern das Audiosignal. Für eine eigenständige neue Sprecheridentität wäre ein separates, dafür lizenziertes Modell nötig. Keine Stimmkopien, kein Cloning und keine kostenpflichtige Schnittstelle.
- **Lokale Erkennung:** Ein möglicher Kandidat ist [Vosk](https://alphacephei.com/vosk/models) mit vosk-model-small-de-0.15 (Apache 2.0). Vor einer Integration Mikrofonfreigabe, Erkennungsqualität, Störgeräusche und Fehlaktivierungen testen. Nur die vorhandenen Anzeigebefehle zulassen. Keine neue Mikrofonfunktion im Testpaket.

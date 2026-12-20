# CLIN Desktop T2.3 · Stimmen und Nutzungsbedingungen

Stand 20.12.2026. Die ZIP-Dateien enthalten keine Sprachmodelle und keine Aufnahmen. Unter Copilot → Stimme lässt sich die jeweilige Modellkarte aufrufen. Der Download eines Modells und seiner Konfiguration erfordert Internet. Alle neuen Katalogeinträge bleiben bis zur persönlichen Auswahl inaktiv. Die Endpunkte wurden hier nicht mit echten Modelldateien getestet.

## Neue Katalogeinträge

| Stimme | Quelle und Stand |
|---|---|
| Cori High | [Modellkarte](https://huggingface.co/rhasspy/piper-voices/blob/main/en/en_GB/cori/high/MODEL_CARD) nennt LibriVox und gemeinfreie Trainingsaufnahmen. Cori Medium verwendet andere Daten. |
| Kerstin Medium | Der [Piper-Katalog](https://github.com/rhasspy/piper-samples/blob/master/voices.json) führt Modell und JSON. Der [Kerstin-Datensatz](https://github.com/rhasspy/dataset-voice-kerstin) steht unter CC0. Die individuelle [Modellkarte](https://huggingface.co/rhasspy/piper-voices/blob/main/de/de_DE/kerstin/medium/MODEL_CARD) ließ sich hier nicht vollständig abrufen. Vor Einsatz prüfen. |
| Eva K X-Low und Ramona Low | [Eva K](https://huggingface.co/rhasspy/piper-voices/blob/main/de/de_DE/eva_k/x_low/MODEL_CARD) und [Ramona](https://huggingface.co/rhasspy/piper-voices/blob/main/de/de_DE/ramona/low/MODEL_CARD) nennen M-AILABS, © 2017–2019 M-AILABS. [Lizenztext](https://github.com/rhasspy/larynx/blob/master/licenses/m-ailabs.txt). Bei Weitergabe der Quelldaten die Hinweise und Bedingungen erhalten. Keine Werbung mit dem Namen der Rechteinhaber ohne Erlaubnis. |
| Lessac Low, Medium und High | [Low](https://huggingface.co/rhasspy/piper-voices/blob/main/en/en_US/lessac/low/MODEL_CARD) und [High](https://huggingface.co/rhasspy/piper-voices/blob/main/en/en_US/lessac/high/MODEL_CARD) verweisen auf eine [Forschungslizenz für Blizzard-Daten](https://www.cstr.ed.ac.uk/projects/blizzard/2013/lessac_blizzard2013/license.html). Rechte am daraus abgeleiteten Modell für CLIN ungeklärt. Neue Downloads aller drei Varianten gesperrt. Vorhandene Dateien bleiben erhalten. |

Der [Piper-Katalog](https://huggingface.co/rhasspy/piper-voices) ist mit MIT gekennzeichnet. Die Datensatzbedingungen sind separat zu prüfen. Für bestehende Stimmen gelten weiterhin deren Modellkarten. Insbesondere vor monetarisierten Streams die Nutzungsbedingungen beachten. Die Auswahl im Programm ist keine Freigabe zur kommerziellen Nutzung oder Weiterverteilung.

## Machbarkeitsprüfung

- **Eigene Stimme trainieren:** [Piper-Training](https://github.com/OHF-Voice/piper1-gpl/blob/main/docs/TRAINING.md) erlaubt einen getrennten Trainingsprozess mit eigenen, eindeutig lizenzierten Aufnahmen, passenden Transkripten und Testdaten. Für CLIN sind ein deutsch- oder englischsprachiges Einzelsprechermodell im ONNX-Format und die zugehörige .onnx.json erforderlich. Ein solches Paar kann der vorhandene Import prüfen. Trainingsdaten, konkrete GPU-Ausstattung, Laufzeit und Kompatibilität der exportierten Lautzeichen sind offen. Keine integrierte Trainingsumgebung.
- **Synthetische Stimmen:** Die Klangregler verändern das Audiosignal. Für eine eigenständige neue Sprecheridentität wäre ein separates, dafür lizenziertes Modell nötig. Keine Stimmkopien, kein Cloning und keine kostenpflichtige Schnittstelle.
- **Lokale Erkennung:** Ein möglicher Kandidat ist [Vosk](https://alphacephei.com/vosk/models) mit vosk-model-small-de-0.15 (Apache 2.0). Vor einer Integration Mikrofonfreigabe, Erkennungsqualität, Störgeräusche und Fehlaktivierungen testen. Nur die vorhandenen CLIN-Anzeigebefehle zulassen. Keine neue Mikrofonfunktion im Testpaket.

# Bericht Musterkarte Patagonien (Fitz Roy und Cerro Torre)

Stand 24.12.2026, Version 2. Fertig, beide Prüfungen sagen ja. Die Karte liegt in `edguy169/mountain-master-maps`, Ordner `massiv_10_fitz_roy_cerro_torre`.

| | |
|---|---|
| Fläche | 425 km² (geschätzt waren 295) |
| Felder | 114.579, davon 17.214 in Wänden |
| Routen | alle 343 Einträge der Recherche, 310 mit eigener Linie und 33 Verweise. Keine fiel weg |
| Gipfel | 17 Ziele und 38 Nebengipfel, 33 davon mit Namen |
| Größe | 28,5 MB |
| Bauzeit | rund 13 bis 16 Minuten, 2,6 GB Speicher. Nur Routen neu rund 30 Sekunden |

## Was neu ist
- **Türme aus der Recherche.** 21 Nadeln haben ihre echte Höhe und je Himmelsrichtung eine eigene Form. Die freien Höhen zeigen dort nur Hügel.
- **Eis an Türmen.** Raueis und Eispilze auf den Gipfeln und an der Westseite des Cerro Torre.
- **Grenze am Inlandeis** aus gesetzten Punkten, weil es dort kein Tal gibt.
- **Gipfel nicht zu leicht.** Das Programm prüft jetzt den ganzen Weg bis zum Gipfel, nicht nur jede Wand einzeln.
- **Viele Routen an einer Wand** stehen nebeneinander, zum Beispiel 20 an der Ostwand der Guillaumet.
- Jede Änderung mit Grund in `AENDERUNGEN.md`. Was geschätzt ist, steht in `offen.md` bei der Karte.

## Geprüft
- `pruefen.py 10` FERTIG: ja. `widerspruch.py 10` WIDERSPRUCHSFREI: ja, Selbsttest 37 von 37. Die gemeinsamen Prüfungen sind unverändert.
- Alle 310 Routen auf Bildern angesehen. Dabei fielen drei Linien neben ihren Feldern auf und Punkte der Südwand am Cerro Torre vor der Wand, beides ist behoben. Bilder in `beispielbilder/muster_patagonien/`.
- **Spiel.** Die Karte lädt ohne Fehler, die Welt lässt sich darauf anlegen, der Linienplaner macht Vorschläge. Der Spielkern startet mit dieser Karte auch im Prüfprogramm `spiel/kern.tests` ohne Fehler. Welt und Linienplaner liefen in einer eigenen Ladeprobe außerhalb des Projekts. Von den vorhandenen Prüfungen sind `DatenTests`, `KarteTests` und `GefahrenTests` grün, sie rechnen aber selbst mit Yosemite und Eiger, nicht mit dieser Karte.

## Annahmen
- Form der Türme zwischen den bekannten Höhen und fast alle Routenlinien sind geschätzt.
- Leichter als in echt bleiben Aguja Mermoz (5 statt 7) und Cerro Piergiorgio (6 statt 7). Die Guillaumet hat jetzt wie in echt 5.

## Entschieden am 24.12.2026
1. Torre Egger bleibt bei 2.685 m, bis eine zweite Quelle etwas anderes sagt.
2. Die Höhen mit 2 m werden nicht benutzt.
3. Die Größe des Stücks bleibt.
4. Mermoz, Piergiorgio und Guillaumet bleiben wie gebaut.
5. Die waagrechten Absätze sind berichtigt (Version 2, siehe `verfahren/berichte/g7.md`).

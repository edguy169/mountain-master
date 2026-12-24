# Bericht Musterkarte Wadi Rum

Stand 24.12.2026. Fertig, beide Prüfungen sagen ja. Die Karte liegt in `edguy169/mountain-master-maps`, Ordner `massiv_128_wadi_rum`.

| | |
|---|---|
| Fläche | 93 km² (geschätzt waren 113) |
| Felder | 34.603, davon 18.444 in Wänden |
| Wände | 381, die Ostwand des Jebel Rum ist 444 m hoch |
| Routen | 24 mit eigener Linie, dazu 1 Verweis. Keine fiel weg |
| Gipfel | Jebel Rum und 17 Nebengipfel, 7 davon mit Namen |
| Größe | 12,4 MB |
| Bauzeit | 3 Minuten 40 Sekunden, 1,8 GB Speicher. Nur Routen neu 45 Sekunden |
| Probe | Ausschnitt mit der Ostwand, 3 km² in 3 Sekunden |

## Was neu ist
- **Wände aus groben Höhen.** Für Jordanien gibt es kostenlos nur Höhen alle 30 m. Das Programm macht daraus senkrechte Wände, ohne Fuß, Kante und Gipfelhöhe zu verschieben.
- **Wüste.** Sandboden, Schutt am Wandfuß, kein Wald, keine Lawinen, kein Eis.
- **Grenze in der Ebene.** Sie läuft durch den Sand und schneidet keinen Berg.
- Jede Änderung mit Grund in `AENDERUNGEN.md`. Was geschätzt ist, steht in `offen.md` bei der Karte.

## Geprüft
- `pruefen.py 128` FERTIG: ja. `widerspruch.py 128` WIDERSPRUCHSFREI: ja, Selbsttest 36 von 36. Die gemeinsamen Prüfungen sind unverändert.
- Alle Routen auf Bildern angesehen, 40 Felder gelesen. Bilder in `beispielbilder/muster_wadi_rum/`.
- **Spiel.** Die Karte lädt ohne Fehler (0,7 Sekunden für Karte und Daten zusammen), die Welt mit dem Wetter von Wadi Rum lässt sich darauf anlegen. Geprüft mit einer vorübergehenden Prüfung in `spiel/kern.tests`. `KarteTests` sind grün. In `DatenTests` sind 2 von 13 rot, auch ohne diese Karte: sie erwarten im Yosemite-Tal 70.569 Felder, dort sind es seit Schritt 4d 70.619.

## Annahmen
- Steilheit und kleine Formen der Wände, Lage und Abstand aller Routen (die Recherche nennt sie selbst geschätzt).
- `verfahren/konfig/massiv_128.json` ist eine Kopie der Konfig, weil die gemeinsame Prüfung sie dort sucht.
- In der Recherche des Jebel Rum sind Wegpunkte und Höhen auf das Gelände gesetzt, die alten Werte stehen daneben.

## Fragen mit Vorschlag
1. **Sand als eigener Boden.** Heute steht Sand als Geröll in der Karte. Vorschlag: „Sand“ als zehnten Eintrag hinten an die Liste der Böden hängen. Alte Karten bleiben lesbar. Das Spiel müsste dafür sagen, wie schnell man im Sand geht. Bis dahin bleibt es Geröll.
2. **Jebel Um Ishrin.** Höhenmodell 1.689 m, Landkarte 1.733 m. Vorschlag: beim Recherchieren dieses Bergs klären, bis dahin gilt das Höhenmodell.
3. **Granit im Sockel.** Vorschlag: so lassen (überall Sandstein), alle Routen laufen im Sandstein.
4. **Querwege in der Ostwand.** Wer zwischen den Routen wechselt, kommt mit Schwierigkeit 5 durch, jede ganze Route hat mindestens 7. Vorschlag: so lassen. Alternative wäre, dass die Sperre auch leichte Felder echter Routen vom Nachbarn trennt, das beträfe dann alle Karten.

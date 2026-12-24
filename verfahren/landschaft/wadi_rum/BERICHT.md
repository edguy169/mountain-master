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

## Entschieden am 24.12.2026
1. **Sand wird ein eigener Boden.** Umgesetzt, siehe unten.
2. **Jebel Um Ishrin** bleibt bei 1.689 m, bis der Berg recherchiert ist.
3. **Granit im Sockel** bleibt weg, überall Sandstein.
4. **Querwege in der Ostwand** bleiben, wie sie sind.

## Nachtrag Sand (Version 2 der Karte, 24.12.2026)
- 2.030 Felder mit 23,5 km² haben jetzt den Boden Sand. 1.805 davon standen vorher als Geröll, 225 flache Dünenflanken als Fels. 2.533 Felder mit 21,0 km² bleiben Geröll, das sind Schutt am Wandfuß und fester Wüstenboden aus Kies.
- Kein Neubau. Geändert ist nur der Boden, alle anderen Werte, Feldnummern, Nachbarn und Routen sind genau wie vorher (nachgerechnet).
- Keine Route läuft über Sand, der Anmarsch in der Ebene schon.
- Beide Prüfungen sagen wieder ja, Selbsttest 36 von 36. Die 3D-Ansicht zeigt die Karte und nennt „Sand“ beim Anklicken. Das Spiel lädt sie ohne Fehler. Tempo und Energie im Sand kommen mit FIX-4, bis dahin kennt das Spiel für Sand noch keine eigenen Werte.
- Geschätzt ist die Grenze zwischen Sand und festem Boden.

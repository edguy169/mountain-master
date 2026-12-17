# Nacharbeit zu Schritt 2 (Yosemite), zweiter Teil

Ersetzt die beiden Nachmeldungen vom 17.12.2026, alles Offene steht hier. Grundlage ist der Stand 8f4c1c4.

## Ziel
`python3 verfahren/pruefen.py 9` meldet `FERTIG: ja` und `python3 verfahren/widerspruch.py 9` meldet `WIDERSPRUCHSFREI: ja`. Im Stand 8f4c1c4 haben 6.364 von 75.854 Feldern mindestens einen Widerspruch, die Liste steht in `massive/massiv_09_yosemite/widerspruch.txt`.

## Ursachen beheben, nicht einzelne Felder
1. **Wandnetze für alle hohen Wände.** Das Gelände ist außerhalb des El Capitan nur von oben gebaut. Eine senkrechte Wand besteht dort aus einzelnen Zellen von 4 mal 4 m, und zwischen den Nachbarn fehlen bis zu mehrere hundert Meter Höhe (Beispiel Feld 44722). Jede Wand ab rund 70 Grad und 80 m Höhe bekommt ein Wandnetz von vorn. Das Verfahren findet Wand und Fußlinie selbst aus dem Gelände, Handarbeit ist die Ausnahme. Das Netz reicht bis an den Rand der Wand. Kleinere Stufen mit den Nachbarzellen zusammenlegen.
2. **Höhen.** zmin und zmax gehen von der tiefsten bis zur höchsten Kante des Felds, nicht von Zellmitte zu Zellmitte.
3. **Grat.** Ein Grat fällt nach beiden Seiten ab, und man geht oder klettert oben entlang. Eine senkrechte Pfeilerkante ist kein Grat. Im Wandnetz keine Gratfelder, höchstens an der Oberkante. Auch Gratfelder sind höchstens rund 100 m hoch, ausgenommen sind sie nur von Breite und Länge.
4. **Spiegelglatt.** Abseits echter Routen ist spiegelglatter Fels ab 70 Grad frei 9 oder 10 und hat `haken` 4 oder 3, nie Risse. Auf echten Routen zählt der Klettergrad.
5. **Bausteine.** Baustein, Steilheit, Griffe, Haken und Wert müssen zusammenpassen, siehe die Regeln im Programm.
6. **Wasser.** Wasserfelder unter rund 400 m², die in einem anderen Feld liegen, diesem zuschlagen, außer sie gehören zu einem Bach oder Fluss.
7. **Schlitz** in der Wand von vorn links oben am El Capitan (rund -620 m entlang des Wandfußes) schließen.
8. **Recherche El Capitan.** `rang_bis_1962` und `frei_bis_1962` je Route nachtragen, nur aus dem, was schon recherchiert ist. Unklares bleibt null.

## Einbauen
- `widerspruch.py` (erst `--selbst`, dann die Prüfung) in `verfahren/bau.sh` nach `pruefen.py` aufrufen.
- Regeln gelten für alle Massive, siehe `REGELN.md` Abschnitt 8, Punkte 7 bis 9. `BAUPLAN.md` ergänzen.

## Reihenfolge
Erst an Half Dome und am Rand des El Capitan ausprobieren, dann das ganze Tal. Bauzeit und Datenmenge in `STAND.md` festhalten, das Verfahren muss später für große Gebiete reichen.

## Ende
Ansicht im selben Artifact aktualisieren, `STAND.md` pflegen, hochladen, kurz berichten, anhalten. Schritt 3 ist nicht freigegeben. Bleiben nach zwei ernsthaften Versuchen einzelne Felder übrig, mit Lage und Grund in `offen.md` eintragen und melden.

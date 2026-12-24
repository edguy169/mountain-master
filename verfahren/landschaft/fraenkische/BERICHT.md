# Bericht Musterkarte Fränkische Schweiz (Stück 39.1, Nr. 48)

Stand 24.12.2026. `pruefen.py 48` meldet `FERTIG: ja`, `widerspruch.py 48` meldet `WIDERSPRUCHSFREI: ja`, der Selbsttest findet 34 von 34 Fehlern. Beide Prüfungen sind unverändert.

| | |
|---|---|
| Felsen | Rodenstein, Röthelfels, Weißenstein, Waldkopf, Krottenseer Turm |
| Routen | 46 Einträge, alle aus der Recherche. 43 mit eigenem Verlauf, 3 Verweise |
| Felder | 1.045, davon 235 in den Felswänden, der Rest Umgebung und Wege |
| Größe | 6,4 MB |
| Bauzeit | rund 7 Minuten, dazu einmal rund 6 Minuten Laden |
| Speicher | unter 200 MB je Fels. Das Zusammensetzen braucht mehr und wurde nicht gemessen |
| Im Spiel | lädt ohne Fehler in 0,3 Sekunden, jede Route bekommt ein passendes Team. Dafür liefen zwei vorhandene Prüfungen kurz mit dieser Karte, sie sind nicht hochgeladen |
| Bilder | `beispielbilder/muster_fraenkische/` (Übersicht, Felsen in 3D, Wände von vorn, jede Route einzeln) |

## Was neu ist

- **Feine Höhen gefunden.** Bayern gibt einen Laserscan mit 1 m frei heraus. Darin sieht man die Felsen wirklich, auch den nur 10 m breiten Krottenseer Turm. Die Regel „Höhendaten helfen bei 20 bis 60 m hohen Felsen nicht“ stimmt damit für Bayern nicht mehr. Die Felsen sind also gemessen und nicht frei nachgebaut.
- **Sehr feines Wandnetz** (0,5 m statt 4 m). Bei 4 m wäre von einer 15 m hohen Wand nichts übrig geblieben, die Karte bleibt trotzdem klein.
- **Kleine Umgebung.** Um jeden Fels rund 100 m, zusammen 0,8 km² mit den Wegen.
- **Freistehender Turm** mit einem Netz rundherum.

Alle Änderungen stehen in `AENDERUNGEN.md`, alles Geschätzte in `offen.md` bei der Karte.

## Annahmen

- Die fünf Felsen liegen bis 33 km auseinander, die Prüfung verlangt aber ein zusammenhängendes Stück. Deshalb verbinden echte Wege die Felsen.
- Ein Feld in der Wand ist mindestens rund 6 m breit und hoch. Die Regel nennt 10 m, die Prüfung rechnet je Richtung 4 m dazu, und für kleine Wände erlaubt REGELN kleinere Felder.
- Lawinen, Eis und Spalten gibt es nicht. Steinschlag ist gerechnet und überall gering, weil der Fels fest ist.

## Fragen mit Vorschlag

1. **Wege zwischen den Felsen.** Sollen sie in der Karte bleiben? Vorschlag: ja, sie kosten fast nichts. Im Spiel fährt man trotzdem einfach zum gewählten Fels.
2. **Regel für Klettergärten.** Vorschlag: In `REGELN.md` Abschnitt 7 ergänzen, dass zuerst nach einem Laserscan mit 1 m gesucht wird und nur ohne ihn nach Höhe, Breite und Form nachgebaut wird.
3. **Grobe Umgebung im Spiel.** Das Spiel liest die Höhen immer aus der dritten Stufe, das sind hier 16 m je Punkt. Vorschlag: Das Spiel nimmt künftig die Stufe, die am nächsten an 20 m oder feiner liegt, bei Klettergärten die feinste. Das Format bleibt gleich.
4. **Gelände schaut am Netz vorbei.** Am Fuß des Krottenseer Turms sieht man in der 3D-Ansicht ein paar grobe Dreiecke des Geländes neben der feinen Wand. Vorschlag: so lassen und mit der 3D-Ansicht im Spiel lösen.
5. **Mehr Routen am Röthelfels.** Erfasst sind 10 von über 100. Vorschlag: so lassen, die Regel nennt höchstens zehn je Fels.

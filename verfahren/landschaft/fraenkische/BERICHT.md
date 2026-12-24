# Bericht Musterkarte Fränkische Schweiz (Stück 39.1, Nr. 48)

Stand 24.12.2026, nach dem Nacharbeiten der Ränder (G8). `pruefen.py 48` meldet `FERTIG: ja`, `widerspruch.py 48` meldet `WIDERSPRUCHSFREI: ja`, der Selbsttest findet 34 von 34 Fehlern. Beide Prüfungen sind unverändert.

| | |
|---|---|
| Felsen | Rodenstein, Röthelfels, Weißenstein, Waldkopf, Krottenseer Turm |
| Routen | 46 Einträge, alle aus der Recherche. 43 mit eigenem Verlauf, 3 Verweise |
| Felder | 1.329, davon 227 in den Felswänden, der Rest Umgebung und Wege |
| Größe | 7,6 MB |
| Bauzeit | rund 7 Minuten, dazu einmal rund 6 Minuten Laden |
| Speicher | unter 200 MB je Fels. Das Zusammensetzen braucht rund 6 GB |
| Im Spiel | lädt ohne Fehler in 0,3 Sekunden, jede Route bekommt ein passendes Team. Dafür liefen zwei vorhandene Prüfungen kurz mit dieser Karte, sie sind nicht hochgeladen |
| Bilder | `beispielbilder/muster_fraenkische/` (Übersicht, Felsen in 3D, Wände von vorn, jede Route einzeln) |

## Was neu ist

- **Feine Höhen gefunden.** Bayern gibt einen Laserscan mit 1 m frei heraus. Darin sieht man die Felsen wirklich, auch den nur 10 m breiten Krottenseer Turm. Die Regel „Höhendaten helfen bei 20 bis 60 m hohen Felsen nicht“ stimmt damit für Bayern nicht mehr. Die Felsen sind also gemessen und nicht frei nachgebaut.
- **Sehr feines Wandnetz** (0,5 m statt 4 m). Bei 4 m wäre von einer 15 m hohen Wand nichts übrig geblieben, die Karte bleibt trotzdem klein.
- **Kleine Umgebung.** Um jeden Fels rund 100 m, zusammen 0,8 km² mit den Wegen.
- **Freistehender Turm** mit einem Netz rundherum.
- **Ränder der Felsen (G8).** Das Gelände hat jetzt 1 m statt 2 m. Unter und vor den Felsen liegt es tiefer als die Wand, das Netz reicht unten 1,5 m in den Boden, oben übernimmt genau an der Kante das Gelände. So schaut nichts Grobes mehr heraus und es bleibt keine Lücke. Die gemeinsame Ansicht zeichnet bei Klettergärten jetzt jeden Punkt statt jeden zweiten.

Alle Änderungen stehen in `AENDERUNGEN.md`, alles Geschätzte in `offen.md` bei der Karte.

## Annahmen

- Die fünf Felsen liegen bis 33 km auseinander, die Prüfung verlangt aber ein zusammenhängendes Stück. Deshalb verbinden echte Wege die Felsen.
- Ein Feld in der Wand ist mindestens rund 6 m breit und hoch. Die Regel nennt 10 m, die Prüfung rechnet je Richtung 4 m dazu, und für kleine Wände erlaubt REGELN kleinere Felder.
- Lawinen, Eis und Spalten gibt es nicht. Steinschlag ist gerechnet und überall gering, weil der Fels fest ist.

## Fragen

Alle fünf sind entschieden (`verfahren/AUFTRAG_GRUNDSPIEL_KARTEN.md`, Abschnitt G8). Wege bleiben, zuerst Laserscan suchen, feine Höhenstufe im Spiel macht S4b, die Ränder sind berichtigt, zehn Routen je Fels genügen.

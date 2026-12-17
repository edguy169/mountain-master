# Nacharbeit zu Schritt 2 (Yosemite), dritter und letzter Teil

Grundlage ist der Stand 6eb51ea. Die neun Punkte aus dem zweiten Teil sind nachgeprüft und erledigt. Offen sind nur noch diese vier.

## 1. Wände sind zu leicht
Im Konzept steht unter „Damit die Berge nicht zu leicht werden“, dass kein Weg durch eine Wand leichter sein darf als die leichteste echte Route dort. Diese Regel fehlte bisher in `REGELN.md` und in der Prüfung. Beides ist nachgetragen (Abschnitt 8, Punkt 10). `widerspruch.py` meldet jetzt 119 von 263 Wänden ab 150 m, 101 davon sind nur einen Punkt zu leicht. Beispiele sind Half Dome Nordwestwand (leichtester Weg 7 statt 8) und Lost Arrow Spire Südwand (4 statt mindestens 7, geschätzt).
- So beheben: je Wand den leichtesten Weg suchen und ihn mit glatten Stellen versperren, dann wieder suchen, bis es stimmt. 9 und 10 sind dafür da, sie sind als Sperre gedacht. Ab 70 Grad also am liebsten spiegelglatte Felder nehmen (frei 9 oder 10, `haken` 4), als zusammenhängende glatte Zonen zwischen den Rissen. Nur wo die Wand flacher ist, die Griffe eine Stufe schlechter machen.
- Ein freier Weg muss übrig bleiben, und zwar genau mit dem Vergleichswert. Am Half Dome bleibt also ein Weg mit 8, alles Leichtere endet an einer glatten Stelle. Eine Wand ganz ohne freien Weg gibt es nur, wenn sie in echt auch keinen hat.
- Nur so viele Felder ändern wie nötig. Im Konzept reichten am El Capitan 18 von 191 Feldern.
- Felder auf echten Routen bleiben, wie sie sind.
- Das gehört fest in `bau.py`, damit es für jedes Massiv von selbst läuft.
- `leichteste_frei` in `verfahren/konfig/massiv_NN.json` nimmt den genauen Namen der Wand. Half Dome ist eingetragen.

## 2. Spiegelglatt schon ab 70 Grad
Der gemeldete Widerspruch lag an der Prüfung und ist behoben. Spiegelglatter Fels ab 70 Grad ist frei 9 oder 10 und hat `haken` 4. Die Sonderregel für 70 bis 75 Grad im Verfahren wieder entfernen (im Gelände von oben und in den Wandnetzen, dort gilt sie bis 76 Grad).

## 3. Zwei zu lange Felder am Leaning Tower
Arme eines selbst gefundenen Wandnetzes, die unter 5 Säulen breit sind, gehören nicht ins Netz. Abschneiden und dem Gelände oder dem Nachbarnetz geben.

## 4. Wand von vorn zeigt nur Stücke
Bei selbst gefundenen Wänden fehlen in der Ansicht von vorn ganze Teile, weil sie zu einem Nachbarnetz gehören. Bei Half Dome ist die große Wand rechts senkrecht abgeschnitten, und daneben klafft ein schwarzes Loch. Die Ansicht soll die Nachbarnetze und das Gelände dahinter mitzeigen, aus derselben Richtung gesehen. Felder und Netze bleiben dabei, wie sie sind.

## Ende
`pruefen.py 9` meldet `FERTIG: ja` und `widerspruch.py 9` meldet `WIDERSPRUCHSFREI: ja`. Ansicht im selben Artifact aktualisieren, `STAND.md` pflegen, hochladen, kurz berichten, anhalten. Schritt 3 ist nicht freigegeben.

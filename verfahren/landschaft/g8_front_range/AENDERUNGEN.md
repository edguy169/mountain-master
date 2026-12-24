# Änderungen am Bauprogramm für 77.1 Front Range

Ausgangspunkt ist `verfahren/landschaft/g6/` (Sierra Nevada, Granit, Gitter 4 m). Alles aus dessen `AENDERUNGEN.md` gilt auch hier. Aufruf `sh verfahren/landschaft/g8_front_range/bau.sh`, Schlüssel `76`. Geprüft wird mit den gemeinsamen Prüfungen in `verfahren/`, eigene Kopien davon gibt es nicht. An Prüfregeln und Dateiformat ist nichts geändert.

| Datei | Was | Warum | Allgemein gut |
|---|---|---|---|
| `laden.py`, `laser1m` | Höhen aus dem freien Laserscan des USGS mit 1 m (Kacheln in der Konfig unter `laserscan`), je Zelle gemittelt. Was fehlt, kommt aus dem Bilddienst des USGS und wird an der Naht angeglichen (hier höchstens 1,2 m) | Wände und Nadeln stimmen damit genau | **ja**, für alle Karten in den USA mit Laserscan |
| `laden.py`, `nadeln` | An genannten Nadeln zählt der höhere Teil jeder Zelle statt der Mitte | Das Mitteln schneidet schmale Spitzen ab | ja |
| `laden.py`, `berichtigt` | Lagen je Route und Ort aus `konfig/massiv_76_wege.json`, dazu der Punkt, an dem jeder Abschnitt endet. Werte aus `route_korrektur` mit Grund | 10 von 19 Routen lagen mehr als 100 m daneben, dazu stimmte am Diamond die Reihenfolge nicht | **ja** |
| `laden.py`, `berichtigt` | Steinschlag der Recherche nur bei brüchigem Fels, in Rinnen oder wo er beschrieben ist. Eisschlag, Wechten und Spalten aus der Recherche fallen weg, wenn die Konfig es nicht anders sagt | Nachtrag vom 24.12.2026. In dieser Recherche steht „Eisschlag“ an trockenen Felsrissen | ja |
| `laden.py`, `eis_dazu` | Eisrinnen, die im Gletscherarchiv fehlen, als Linie mit Breite | Lamb's Slide | ja |
| `grenze.py` | Geht auch mit nur zwei Zielen im Stück | Fehler bei weniger als vier Zielen | ja |
| `bau.py` | Grundlage ist die Fassung aus `patagonien/` mit den Änderungen aus G6 zusammengeführt (`gipfel_sperren`, eigene Linie bei vielen Routen nebeneinander, Werte nach Steilheit, Umwege, kein Wald über der Baumgrenze) | Sieben Routen nebeneinander am Diamond, fünf an einer Nadel | ja |
| `bau.py`, `nadel` und `fein` | **Neu.** Eine schmale Nadel wird ein einziges Netz rundherum mit 1 m Abstand, direkt aus dem Laserscan. Oben laufen beide Seiten auf der Schneide in denselben Punkten zusammen (keine offene Spitze), unten reicht das Netz 3 m als Schürze in den Boden, der Fuß springt nicht. In der Konfig steht nur die Linie der Gipfelschneide (`waende`, `art: nadel`) | Einzelne Netze von vorn ließen am Petit Grepon Löcher und abstehende Splitter | **ja**, für alle Nadeln mit guten Höhendaten |
| `bau.py`, `wand_teile` | **Neu.** Ein Teil einer großen Wand bekommt einen eigenen Vergleichswert für „keine Wand zu leicht“ | Die Ostwand zählt als eine Wand, ihr leichtester Weg ist 4. Rechts der bekannten Routen ging der Diamond deshalb mit 6, jetzt überall mindestens 7 | ja, für große Wände mit einem leichten Weg am Rand |
| `bau.py` | Zwischenpunkte der Wegdatei stehen nicht als Wegpunkte in der Karte | Sie haben keinen Namen | ja |
| `bau.py`, `osm_ohne` | Genannte Wege der Landkarte sind kein Wanderweg | Die Keyhole Route ist ab der Keyhole Kletterei der Klasse 3, in der Landkarte steht sie als Weg | ja |
| `bau.py` | Keine Wanderwege auf Gletschern, heller Granit gilt nicht als Firn (aus G5) | | ja |
| `bau.py`, `spalten_hoechstens` | Obergrenze für geschätzte Spalten, in Eisrinnen aus der Konfig keine | Die Schätzung gab dem kleinen Resteis überall Stufe 2 | nur, wo eine Messung fehlt |
| `bau.py`, `wand_osm_gipfel`, `wandnamen` | Wände heißen nach dem nächsten Berg der Landkarte, einzelne Namen aus der Konfig | Sonst heißt die Ostwand des Taylor Peak nach dem Petit Grepon | ja |
| `bau.py`, `ohne_waende` | **Neu.** Gebiete in der Konfig, in denen keine Wände selbst gesucht werden | Zwischen den schmalen Türmen über dem Sky Pond standen Netze von vorn als Platten und Splitter ab. Das Gelände allein sieht dort besser aus | **ja**, für dicht stehende Türme ohne Routen |
| `stueck.py`, `unterbau` | Unter einer Nadel liegt das grobe Gelände auf der Höhe des Wandfußes, vor dem Fuß nie höher. An der Schneide bleibt ein schmaler Rücken innen, am hinteren Ende der Fels. In `maske_ansicht.png` ist die Umgebung der Nadel frei | Sonst schauten Splitter neben dem Netz heraus, und daneben blieben helle und dunkle Schlitze offen | **ja** |
| `stueck.py`, `unterbau` | An dünnen Schneiden bekommt die Maske 160 statt 255 | Die Ansicht schiebt Gelände unter Netzen 16 m in den Berg, dort kam es auf der anderen Seite wieder heraus | **ja** |
| `stueck.py` | Felsfarbe aus der Konfig hat Vorrang (aus G8) | Im Satellitenbild liegt die Ostwand im Schatten, der Fels war fast schwarz | ja |
| `stueck.py` | Einheiten nacheinander (`MM_PAR` für mehr). Fehler behoben, wenn die erste Einheit mit Routen in einer anderen aufgeht | Mehrere Karten auf einem Rechner | ja |
| `nebengipfel.py` | Aus G3, Name bis 250 m neben dem Gipfel, wenn die Höhe passt | Mount Lady Washington | ja |

# Änderungen am Bauprogramm, Karte Fränkische Schweiz

Ausgangspunkt ist das gemeinsame Programm nach Schritt 4c. `form.py`, `pruefen.py`, `widerspruch.py`, `packung.py` und `kern.c` sind nur kopiert. Geprüft wird mit den gemeinsamen Prüfungen in `verfahren/`.

| Wo | Was | Warum | Allgemein gut? |
|---|---|---|---|
| alle Programme | Pfade gehen drei Ordner hoch | Der Ordner liegt tiefer | nein |
| `klettergarten.py` (neu), `laden_kg` | Lädt den Laserscan der Bayern (1 m), legt um jeden Fels rund 100 m Umgebung an und verbindet die Felsen über echte Wege | Die Felsen liegen bis 33 km auseinander, die Prüfung verlangt aber ein zusammenhängendes Stück | für alle Klettergärten mit mehreren Felsen |
| `klettergarten.py`, `wand` | Wandnetz mit 0,5 m Punktabstand direkt aus dem Laserscan, auch rund um einen freien Turm (`rund`) | Bei 4 m Abstand hätte eine 15 m hohe Wand nur vier Zeilen | für kleine Wände überall, wo es 1 m Höhendaten gibt |
| `klettergarten.py`, `felder_teilen` | Streifen nebeneinander, Felder übereinander. Grenzen an Kanten, Rinnen und Absätzen. Eine Suche mit festem Startwert verschiebt sie, bis jedes Feld die Formregel hält | Das bisherige Wachsen rechnet mit 45 bis 100 m je Feld | für kleine Wände |
| `klettergarten.py`, `routen` | Welche Streifen eine Route nimmt, steht in der Konfig (`linien`). Höhen kommen aus dem Laserscan | Die Recherche hat je Fels nur einen Punkt | für Klettergärten |
| `klettergarten.py`, `routen` | Wo die Recherche über 90 Grad nennt, wölbt sich das Netz bis 2,5 m nach außen (geschätzt) | Der Laserscan schaut von oben und sieht keine Überhänge | ja, auch für Dolomiten und Yosemite |
| `klettergarten.py`, `wege` | Verbindungswege als eigene kleine Einheiten, Felder bis 250 m lang | Spart Zeit, dort gibt es nichts zu klettern | für Klettergärten |
| `klettergarten.py`, `uebertritt` | Nachbarschaft zwischen dem Massiv und dem Turm an einer belegten Stelle | Der Alte Weg beginnt mit einem Übertritt vom Band auf den Turm | ja, für freistehende Türme |
| `klettergarten.py`, `laden_kg` | Fehlt dem Satellitenbild ein Teil, wird für diesen Teil eigens gesucht | Die Karte liegt auf zwei Bahnen des Satelliten, ein Drittel war leer | **ja**, gilt für jede breite Karte |
| `bau.py`, `gelaende` | Wald, Wiese und Fels aus Umrissen von OpenStreetMap, wenn `boden.json` da ist | Das Satellitenbild (10 m) ist für 200 m Umgebung zu grob | für kleine Stücke |
| `bau.py`, `gelaende` | Belegter Pfad aus der Konfig (`pfad`) wird als Weg eingezeichnet | Pfad über das Felsentor am Röthelfels fehlt in OpenStreetMap | ja |
| `bau.py`, `bauen_form` | `feldgroesse_m` begrenzt die Feldgröße im Gelände (hier 45 m) | Kleine Umgebung | ja, als Zahl in der Konfig |
| `bau.py`, `formen` und `bauen_routen` | Fertig geteilte Netze (`fest_form`) werden nicht noch einmal umgeformt | Sonst legt das Programm die kleinen Felder zusammen | für Klettergärten |
| `stueck.py`, `zusammen` | Quellenangaben, Felsfarbe, Breite des Streifens und Feinheit der Maske für die Ansicht kommen aus der Konfig | Dort standen feste Angaben für die Schweiz. Die Maske wäre 17.000 Punkte breit, das lädt nicht jede Grafikkarte | **ja** |
| `klettergarten.py`, `wand` | Netz reicht 1,5 m unter den Wandfuß. Oberkante nie höher als der Fels und nirgends steiler als die Konfig erlaubt (`flanke`), neben höheren Säulen läuft sie schräg statt in Stufen | Gezackte Lücken unten, Stufen und Platten in der Luft oben (G8) | für Klettergärten |
| `klettergarten.py`, `unterbau` und `ruhig` (neu) | Nur in der Ausgabe: Gelände unter und vor dem Netz liegt tiefer als die Wand, hinter der Oberkante bleibt es stehen, steile Blöcke ohne Netz sind leicht geglättet. Felder und Werte bleiben gleich | Grobe Dreiecke neben und vor der Wand (G8) | **ja**, überall, wo ein Netz feiner ist als das Gelände |
| `klettergarten.py`, `gelaende_stueckweise` (neu) | Schreibt das Gelände Kachel für Kachel, gleiches Format | Mit 1 m statt 2 m passt die 34 km breite Karte sonst nicht in den Speicher (G8) | für sehr breite Karten |
| `stueck.py`, `zusammen` | Große Raster liegen auf der Platte statt im Speicher. Die Maske für die Ansicht bleibt unter der Schwelle, ab der sie das Gelände verschiebt | wie oben | für Klettergärten |
| `ansicht/berg.js` (gemeinsam) | Bei der Art Klettergarten zeigt die feinste Stufe jeden Punkt. Die Neigung wird ab der Kamera gerechnet, das entfernt ein Punktmuster auf breiten Karten | Blöcke ohne Netz sahen spitz aus (G8) | **ja** |
| `stueck.py`, `bau` | Ein Netz rund um einen Turm wiederholt am Ende seine erste Säule | Am Krottenseer Turm blieb an der Naht ein feiner Spalt (G8) | **ja** |
| `routenbild.py` (neu) | Bilder der Wände von vorn und jede Route einzeln | Zum Prüfen | ja |
| `bau.sh` | Eigener Ablauf für diese Karte | | nein |

Ein Hinweis zu `werkzeug/daten.py` (nicht geändert, weil gemeinsam): `bild()` merkt sich geladene Aufnahmen unter einem Namen, in dem der Ausschnitt fehlt. Wer dieselbe Karte mit zwei verschiedenen Ausschnitten lädt, bekommt beim zweiten Mal leere Flächen.

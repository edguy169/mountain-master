# Was gegenüber dem gemeinsamen Bauprogramm geändert ist

Für G4, die Karten 18.2 (Großglockner und Zillertaler Alpen, Nr. 24) und 18.1 (Wildspitze und Stubaier Alpen, Nr. 43). Ausgangspunkt ist die Kopie von `verfahren/landschaft/patagonien/` vom 24.12.2026 (deren Änderungen stehen in ihrer eigenen Liste), ohne die Türme. „Allgemein“ heißt, die Änderung wäre in der gemeinsamen Fassung sinnvoll. Die beiden Prüfungen (`pruefen.py`, `widerspruch.py`) sind nicht kopiert, benutzt werden die in `verfahren/`.

| Datei | Änderung | Grund | Allgemein? |
|---|---|---|---|
| alle | Pfade für `verfahren/landschaft/g4/` | eigene Kopie | nein |
| `alpen_ost.py` (neu) | Höhen für ganz Österreich (BEV, Laserscan 1 m) und Südtirol (2,5 m), im gemeinsamen Streifen weich ineinander übergehend | `werkzeug/laender.py` kennt Österreich nur mit 30 m. Beide Quellen sind frei und ohne Anmeldung | ja, gehört nach `werkzeug/laender.py`, auch für die Kalkalpen |
| `laden.py`, `recherche_dateien` | Eine Karte darf mehrere alte Nummern haben (Konfig `recherche`), und es zählen nur die eigenen Ziele | 18.2 hat die Nummern 22, 23, 24 und 44, die Nummer 23 teilt sie sich mit 19.1 | ja |
| `laden.py`, `bild_streifen` | Satellitenbild in Streifen, fehlende Aufnahmen werden übersprungen | Speicher, und im Archiv fehlten Bilder vom 1.9.2024 | ja |
| `laden.py` | Grobe Höhen mit mehr Rand, OpenStreetMap in 8 mal 8 Teilen | Die Grenze stieß an den Rand | ja |
| `grenze.py` | Grenze aus kleineren Bergen (Konfig `grenze`), einzelne Berge dazu oder weg, Nachbarstück bleibt frei | Mit 600 m Schartenhöhe wäre 18.2 drei mal so groß wie erlaubt | ja, für Gebiete mit vielen Seitentälern |
| `gestein.py` (neu), `bau.py`, `stueck.py` | Gestein aus der freien geologischen Weltkarte (Macrostrat), bekannte Berge von Hand in der Konfig | Bisher höchstens zwei Gesteine je Karte. Hier liegen Gneis, Schiefer, Granit, Kalk und Dolomit nebeneinander | ja |
| `wegpunkte_24.py` (neu) | Wegpunkte auf ihrer wahren Stelle, Sollwerte der Vergleichsrouten | Die Lage war in der Recherche nur geschätzt, oft 100 bis 700 m daneben. Hütten, Scharten und Wege stehen in OpenStreetMap, der Rest folgt aus Höhe und Laserscan | das Verfahren ja |
| `bau.py`, `gelaendelinie` | Schwere Abschnitte laufen auf dem echten Gelände, der Grat auf dem Grat, die Rinne in der Rinne. Neben einer Wand gilt das Gelände, wenn der Punkt genau darauf liegt | Die gerade Linie im Raum sprang in der Pallavicinirinne zwischen den Wänden links und rechts hin und her | ja, braucht genaue Höhen |
| `bau.py`, `routen_korrektur` | Werte einer Route aus der Konfig, mit Grund | Stüdlgrat und Pallavicinirinne sollen die Werte der Vergleichstabelle im Konzept haben | ja |
| `gefahren.py` | Wechten brechen zur richtigen Seite ab (Nord und Süd waren vertauscht) | Nachtrag vom 24.12.2026, 14:10 Uhr | ist im gemeinsamen Programm schon drin |
| `gefahren.py`, `streifen` | Spalten und Wechten in Streifen mit 3 km Rand | 18.2 ist 106 km breit, das passte nicht in den Speicher | ja |
| `packung.py`, `ausschnitt.py` | Sehr kleine Ausschnitte, Gestein im Ausschnitt | Probe an der Pallavicinirinne | ja |
| `erweitern.py` (neu), `grenze.py` (`dazu_fein`) | Ein schon geteiltes Stück bekommt Gelände dazu, die fertigen Teile bleiben gleich | Einige Hütten lagen knapp hinter der Grenze, ein Neubau hätte Stunden gekostet | ja |
| `laden.py`, `nachbar` und `anschluss`; `stueck.py`, `am_nachbarn` und `nachbar_eintragen` | Das zweite Stück übernimmt Grenze und Höhen vom schon gebauten Nachbarn, danach tragen beide ihre Felder am Rand gegenseitig ein | P312, 18.1 und 18.2 berühren sich am Wipptal | ja, für alle Gebiete mit mehreren Karten |
| `stueck.py`, `nebeneinander` | Kleine Teile werden gleichzeitig gebaut, soweit der Speicher reicht | Bauzeit | ja |
| `stueck.py`, `einheit_je_berg`, `inseln`, `klippen`, `zipfel` | Teilung nach Bergen, sparsamer im Speicher | 18.2 ist das größte Stück bisher | ja |
| `bau.py`, `rest_aufloesen` | Rechnet nur im Fenster jedes Rests | war bei großen Teilen der langsamste Schritt, Ergebnis gleich | ja |
| `laden.py`, OpenStreetMap | Wartet geduldig, wenn der Dienst zu viele Anfragen meldet | sonst fehlten Teile | ja |
| `bau.py`, `stein_gilt` | Steinschlag aus der Recherche gilt nur bei brüchigem Fels, in Rinnen oder wo die Stelle lose heißt | Nachtrag vom 24.12.2026, Punkt 2 | ja, steht im Nachtrag |
| `lagepruefung.py` (neu) | Vergleicht jede Hütte mit der Landkarte und jede Route mit der Himmelsrichtung in ihrem Namen, vorher und nachher | Nachtrag vom 24.12.2026, Punkt 1 | ja, als Anfang für die gemeinsame Prüfregel |
| `bau.py`, `stuecke` | Eine Rinne oder Eiswand ab 45 Grad bleibt auf ihrer Linie, auch wenn sie nur den Wert 2 hat | Berglerrinne und Mayerlrampe wichen unten in die Nachbarrinne aus | ja |
| `bau.py`, `gelaendelinie` | Macht die Linie einen Umweg durch eine Nachbarrinne, gilt die gerade Linie | Der Normalweg am Pflerscher Tribulaun lief eine Schleife unter der Mittelwand | ja |
| `bau.py`, Wert 1 | Eine Route mit höchstens 1 bleibt in der Karte, wenn ihr leichter Fels oder flacher Firn im Modell Gehgelände ist | Der Südostgrat am Wilden Freiger fiel sonst heraus | ja |
| `bau.py`, `form_retten`; `form.py`, `retten` | Winzige Zipfel am Rand eines Wandnetzes, die zu keinem Nachbarn passen, fallen weg | Ein einziges Feld hielt die ganze Karte auf | ja |
| `stueck.py`, `zusammen`; `packung.py`, `stufen_masken` | Bild und Masken in Streifen, Hauptgipfel auf dem höchsten Punkt | 8 GB Speicher reichten nicht. Am Hochgall lag der Gipfel 180 m neben dem höchsten Punkt | ja |
| `fertig.py`, `fotos.py` | Übernommen aus G6, Pfade und Texte angepasst | Abschluss einer Karte in einem Schritt | nein |

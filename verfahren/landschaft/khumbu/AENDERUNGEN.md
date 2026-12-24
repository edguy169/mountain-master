# Änderungen am Bauprogramm für die Everest-Gegend

Kopie des gemeinsamen Programms aus `verfahren/` (Stand 24.12.2026). Die beiden Prüfungen wurden nicht kopiert, es laufen die gemeinsamen. „Allgemein“ heißt, die Änderung wäre für alle Karten gut.

| Datei | Änderung | Grund | Gilt |
|---|---|---|---|
| alle | Pfade zeigen drei Ordner höher, Konfig bleibt in `verfahren/konfig/` | eigener Ordner je Landschaft | nur hier |
| laden.py | Höhen über `hoehen: hma`, Rand der groben Höhen (`grob_rand`) aus der Konfig, Satellitenbild in Streifen (`bild_teile`, `bild_anzahl`) | NASA statt Schweiz. Mit dem alten Rand stieß das Stück an die Kante des groben Rasters und seine Randlinie blieb offen. Das ganze Bild auf einmal brauchte über 5 GB | allgemein |
| hoehen_putzen.py (neu) | Die NASA-Höhen gelten überall, wo sie messen. Nur Ausreißer gegen die eigene Umgebung fallen weg, Lücken füllt Copernicus ohne Stufe am Rand. Danach Gipfel und einzelne Kämme auf ihre echte Höhe | `daten.dem()` verwirft NASA-Höhen, die mehr als 250 m von Copernicus abweichen. An den Achttausendern ist aber Copernicus falsch, der Makalu fehlte dadurch um 400 m | allgemein für Himalaya und Karakorum |
| grenze.py | `grenze_aussen` in der Konfig: Berge ohne Ziel, die nicht zum Stück gehören | der Kamm südlich des Mera Peak hätte das Stück um 20 km bis auf 800 m Höhe verlängert | allgemein |
| gefahren.py | Lawinenzellen von 20 m (bei 10 m Gitter) wie die geeichten von 25 m umgerechnet. Spalten und Wechten in Streifen gerechnet | Gitter 10 m, Speicher | allgemein |
| gefahren.py | Was unter einer Wechte liegt, wird auf der Seite gesucht, zu der sie überhängt | im gemeinsamen Programm war Nord und Süd dabei vertauscht. Betrifft auch die Karte Eiger | allgemein, Fehler |
| gefahren.py | `schnee_ab` in der Konfig | Der Khumbu ist trocken, Lawinenhänge gibt es dort erst weit über der Baumgrenze | allgemein |
| stueck.py | `einheiten_gruppen`, `einheit_klein_km2`, `einheit_gross_km2` in der Konfig | an fast jedem Berg gibt es Routen, alles zusammen wäre eine zu große Einheit geworden | allgemein |
| bau.py | Maße in Metern statt in Punkten (Grat, Wege, Flüsse, Inseln, Mittelungen, kleinstes Feld) | das Programm war auf 5 m eingestellt, hier sind es 10 m | allgemein |
| bau.py | Wegpunkte und Orte aus der Konfig berichtigen (`wegpunkte_berichtigt`), zusätzliche Orte (`orte_zusatz`) | in der Recherche waren die Lagen aus einem groben Gitter geschätzt, Hillary-Stufe und Südgipfel lagen nördlich des Gipfels | allgemein |
| bau.py | Passt nur die Höhe eines Lagers auf dem Gletscher nicht (bis 200 m) und gibt es sie ringsum nicht, bleibt der Ort | Gletscher sind seit den Expeditionen eingesunken | allgemein |
| bau.py | Bekanntes Lager ohne Angabe ist ein enger Platz (2), ein Biwak ein Notbiwak (1), Schalter `lager_ohne_wert` | sonst gäbe es an den Normalwegen keine Lagerplätze | allgemein |
| bau.py | `gestein.gebiete` in der Konfig: Gestein und Festigkeit nach Kreis und Höhe | am Everest liegen Gneis, Schiefer, Marmor und Kalk übereinander | allgemein |
| bau.py | `gefahr: serac` und `gefahr: spalten` aus der Recherche kommen im Feld an, wie bisher Lawinen und Steinschlag | der Khumbu-Eisbruch muss überall gefährlich sein | allgemein |
| bau.py | `zwischenpunkte` in der Konfig: Punkte und auf Wunsch ein leichter Anmarschabschnitt zwischen zwei Wegpunkten | die gerade Linie vom Basislager zum Lager 1 lief über die Schulter des Nuptse statt durch den Eisbruch | allgemein |
| bau.py | Abschnitte mit Firngrat oder Felsgrat laufen oben auf dem Grat, wenn er höchstens 60 m neben der Linie liegt | sonst fehlen der Route die Wechten | allgemein |
| bau.py | Kurze markante Stellen bekommen immer ein Feld | der Hillary Step ist 12 m hoch, ein Feld ist höher, er fiel heraus | allgemein |
| bau.py | Flaches Eis (unter 18 Grad) in einem schweren Eisabschnitt bleibt Gehgelände, außer im Eisbruch | der Gletscher vor einer Wand wurde sonst zu Eis 4 | allgemein |
| bau.py | `lawine_faktor` in der Konfig für die Stufe der Anzeige | trockene Klettersaison im Khumbu, Annahme 0,5 | allgemein |
| hoehen_putzen.py | `luecke_glatt` in der Konfig | in der Nordostseite des Lhotse Shar messen beide Quellen nicht oder falsch | Himalaya |
| weggelassen | nachtrag, gelaende_neu, stufenbild, wandvergleich, kontrollbild, linien_suchen, blindprobe_vergleich | werden für den Bau eines Stücks nicht gebraucht | nur hier |

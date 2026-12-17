# Yosemite-Tal (Nr. 9), was geschätzt ist und was fehlt

Stand 17.12.2026. Prüfung nach Abschnitt 8 der Regeln steht in `pruefung.txt` (FERTIG: ja). 104.905 Felder, davon rund 1.700 im Wandnetz des El Capitan, 25 echte Routen.

## Gemessen oder belegt
- Gelände aus USGS 3DEP (Lidar) auf einem 4-m-Gitter, Bild aus Sentinel-2, Wege und Wasser aus OpenStreetMap.
- El Capitan hat ein Wandnetz von vorn (4 m mal 4 m in der Wand). Jeder Punkt der Wand hat die gewollte Höhe, nicht die der Gitterzelle.
- Auf den Feldern der 25 Routen stehen Schwierigkeit, Gelände, Griffe, Haken und Festigkeit aus der Recherche (Herkunft belegt). Die Lage der Linien ist geschätzt, siehe Recherche.

## Berechnet oder geschätzt
- Schwierigkeit abseits der Routen aus Steilheit und Griffen (berechnet). Griffe und Haken abseits der Routen aus einem festen Muster senkrechter Risssysteme für Granit (geschätzt).
- Untergrund (Fels, Geröll, Wiese, Wald) aus der Farbe des Satellitenbilds und der Steilheit (geschätzt).
- Lagerplätze abseits der belegten Bänder aus Steilheit und Fläche (berechnet).
- Steinschlag nach der Formel aus der Probe. Die Grenzen der drei Stufen sind noch nicht an Unfallzahlen geeicht.
- Gipfel, deren Koordinaten in der Liste ungenau waren, sind auf den passenden Hochpunkt in der Nähe gesetzt (in `orte.json` als geschätzt markiert).

## Stand nach der Nacharbeit (Form der Felder)
- 75.854 Felder. 0 Felder in Feldern, 0 fehlende Säulen, 0 abgerissene Stücke, 0 zu hohe Felder im Wandnetz.
- Noch 29 zu schmale oder zu lange Felder (11 im Wandnetz) und 21 Felder im Gelände von oben über 110 m. Die Zahlen weiter unten zu hohen Feldern sind damit überholt.
- Wanderwege sind wie Gratfelder von der Breitenregel ausgenommen, weil ein Weg von Natur aus schmal ist. Schmale Reste neben einem Weg oder Grat gehören jetzt zu dessen Feld.

## Was fehlt
- **Wandnetze für die übrigen Wände.** Half Dome, Sentinel Rock, Washington Column, Lost Arrow, Middle Cathedral Rock, Leaning Tower und Mount Watkins sind bisher nur Gelände von oben. Dort sind 385 Felder höher als 110 m, weil eine Gitterzelle in der senkrechten Wand so hoch ist. Abhilfe ist je Wand eine Fußlinie in `verfahren/konfig/massiv_09.json`, den Rest macht das Verfahren.
- Im Wandnetz des El Capitan sind 23 schmale Felder höher als 110 m. Die Westwand links des West Buttress ist nur stückweise im Wandnetz.
- Echte Dächer und Überhänge stehen als Angabe im Feld (Gelände „Dach und Überhang“), ihre Form zeigt das Netz nicht.
- Lawinen sind nicht gerechnet (überall 0). Gletscher, Spalten, Seracs und Wechten gibt es hier nicht.
- 5 kleine Feldgruppen hatten keine gemessene Verbindung und hängen am nächsten Feld.
- Routen und Hütten gibt es nur für El Capitan (so beauftragt). Bauten im Tal, die es 1963 gab, sind nicht recherchiert.
- Ansicht. Die Muster für Spalten und Wechten fehlen noch (hier ohne Daten, sie kommen mit dem Everest). Was ein Grat verdeckt, zeigt die Umschaltung „Wissen“ noch nicht.

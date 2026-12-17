# Yosemite-Tal (Nr. 9), was geschätzt ist und was fehlt

Stand 17.12.2026 nach allen Nacharbeiten. Die Prüfungen stehen in `pruefung.txt` und `widerspruch.txt`. 82.421 Felder, davon rund 21.669 in 460 Wandnetzen, 25 echte Routen am El Capitan.

## Stand der Prüfungen
- `pruefen.py 9` meldet `FERTIG: ja`, `widerspruch.py 9` meldet `WIDERSPRUCHSFREI: ja` (36 Regeln, Selbsttest 33 von 33).
- **Hinweise aus `widerspruch.py`** (keine Fehler). 50 Felder, deren Nachbarn alle mindestens 4 Punkte leichter oder schwerer sind (meist glatte Sperren und Felder auf einer Route), und 65 seltene Kombinationen.
- **Kerben an selbst gefundenen Netzen.** `pruefen.py` zählt an den Rändern der Netze selbst noch 45 Kerben. In der Ansicht von vorn fallen sie nicht mehr auf, weil dort das Nachbarnetz oder das Gelände anschließt.

## Keine Wand zu leicht
- Der Vergleichswert steht nur für El Capitan (leichteste echte Route, 7) und Half Dome Nordwestwand (Konfig, 8) fest. Für alle anderen Wände ist er aus der mittleren Steilheit geschätzt. Wer es für eine Wand besser weiß, trägt den Wert unter `leichteste_frei` in die Konfig ein.
- 115 Wände wurden gesperrt, 191 Felder sind dafür glatter geworden. Ab 70 Grad sind das spiegelglatte Felder (frei 9 oder 10, nur mit Bohrhaken), darunter Felder mit schlechteren Griffen.
- In 27 Wänden ist der leichteste freie Weg von Natur aus schwerer als der geschätzte Vergleichswert (6 oder 7 statt 5 oder 6). Die sind unverändert, das Verfahren macht keine Wand leichter.

## Gemessen oder belegt
- Gelände aus USGS 3DEP (Lidar) auf einem 4-m-Gitter, Bild aus Sentinel-2, Wege und Wasser aus OpenStreetMap.
- Jede Wand ab rund 70 Grad und 80 m Höhe hat ein Wandnetz von vorn (4 m mal 4 m in der Wand). Jeder Punkt liegt auf der Geländefläche und hat die gewollte Höhe.
- Auf den Feldern der 25 Routen stehen Schwierigkeit, Gelände, Griffe, Haken und Festigkeit aus der Recherche (Herkunft belegt). Die Lage der Linien ist geschätzt, siehe Recherche.

## Berechnet oder geschätzt
- Schwierigkeit abseits der Routen aus Steilheit und Griffen (berechnet). Griffe und Haken abseits der Routen aus einem festen Muster senkrechter Risssysteme für Granit (geschätzt). Spiegelglatter Fels ab 70 Grad ist frei 9 oder 10 und geht nur mit Bohrhaken, das sind 199 Felder abseits der Routen.
- Verschneidung heißt abseits der Routen ein Feld, das mindestens 2,5 m tiefer liegt als die Wand daneben und zum tiefsten Siebtel seines Netzes gehört.
- Ein Dach aus der Recherche steht mit 95 Grad im Feld, ein belegtes Band mit höchstens 35 Grad. Das Höhenmodell zeigt beides nicht.
- Untergrund (Fels, Geröll, Wiese, Wald) aus der Farbe des Satellitenbilds und der Steilheit (geschätzt).
- Lagerplätze abseits der belegten Bänder aus Steilheit und Fläche (berechnet).
- Steinschlag nach der Formel aus der Probe. Die Grenzen der drei Stufen sind noch nicht an Unfallzahlen geeicht.
- Gipfel, deren Koordinaten in der Liste ungenau waren, sind auf den passenden Hochpunkt in der Nähe gesetzt (in `orte.json` als geschätzt markiert).
- Wanderwege sind wie Gratfelder von Breite und Länge ausgenommen, weil ein Weg von Natur aus schmal ist.

## Was fehlt
- Die Namen der selbst gefundenen Wände sind nur der nächste Gipfel der Massivliste und die Himmelsrichtung. Wände fern der acht Gipfel heißen nur nach der Richtung.
- Zellen unter einem Wandnetz, die das Netz selbst nicht mit Punkten trifft (schmale Rinnen, fast senkrechte Randzellen), gehören dem nächsten Feld des Netzes, ohne eigene Punkte im Netz.
- Echte Dächer und Überhänge stehen als Angabe im Feld, ihre Form zeigt das Netz nicht.
- Lawinen sind nicht gerechnet (überall 0). Gletscher, Spalten, Seracs und Wechten gibt es hier nicht.
- Routen und Hütten gibt es nur für El Capitan (so beauftragt). Bauten im Tal, die es 1963 gab, sind nicht recherchiert.
- Ansicht. Die Muster für Spalten und Wechten fehlen noch (hier ohne Daten, sie kommen mit dem Everest). Was ein Grat verdeckt, zeigt die Umschaltung „Wissen“ noch nicht. Bei weit entfernten selbst gefundenen Wänden kann grobes Gelände vor dem Netz stehen, aus der Nähe nicht.

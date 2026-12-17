# Yosemite-Tal (Nr. 9), was geschätzt ist und was fehlt

Stand 17.12.2026 nach beiden Nacharbeiten. Die Prüfungen stehen in `pruefung.txt` und `widerspruch.txt`. 82.591 Felder, davon rund 21.900 in 481 Wandnetzen, 25 echte Routen am El Capitan.

## Offen aus den Prüfungen
- **Zwei zu lange Felder**, deshalb meldet `pruefen.py` noch `FERTIG: nein`. Beide liegen in kleinen selbst gefundenen Wandnetzen am Leaning Tower.
  - Feld im Netz „Leaning Tower, Nordostwand 9“ bei x 2036, y 7766, 1578 bis 1638 m, rund 17 m breit und 58 m lang.
  - Feld im Netz „Leaning Tower, Südwand 2“ bei x 2220, y 7617, 1638 bis 1678 m, rund 14 m breit und 43 m lang.
  - Grund: Beide Netze haben dort einen Arm von nur 3 Säulen Breite. Als ein Feld ist der Arm zu lang. Teilt man ihn, hängt das untere Stück nur noch an einem einzigen Feld und gilt als Feld im Feld, denn unter dem Arm fehlen mehr als 15 m Wand bis zum nächsten Geländefeld. Die Regeln „nicht zu lang“ und „keine Felder in Feldern“ lassen sich dort nicht zugleich halten. Versucht wurden Nachbarn über das Gitter von oben (erst bis 8 m, dann bis 15 m fehlende Höhe) und das Teilen des Felds drumherum.
- **Ansicht von vorn bei selbst gefundenen Wänden.** Ein Netz zeigt nur, was kein größeres Netz daneben schon zeigt. Von vorn sieht eine solche Wand deshalb an den Rändern gezackt aus und kann gerade Schnittkanten zum Nachbarnetz haben. `pruefen.py` zählt dort 63 Kerben und 3 Löcher. Am Berg selbst gibt es keine Lücken, dort schließt das Nachbarnetz an. Die Wand von Hand (El Capitan) hat 0 Schlitze und 0 Löcher.
- **Hinweise aus `widerspruch.py`** (keine Fehler). Rund 55 Felder, deren Nachbarn alle mindestens 4 Punkte leichter oder schwerer sind (meist Felder auf einer Route mitten in leichtem Gelände oder umgekehrt), und rund 62 seltene Kombinationen.

## Gemessen oder belegt
- Gelände aus USGS 3DEP (Lidar) auf einem 4-m-Gitter, Bild aus Sentinel-2, Wege und Wasser aus OpenStreetMap.
- Jede Wand ab rund 70 Grad und 80 m Höhe hat ein Wandnetz von vorn (4 m mal 4 m in der Wand). Jeder Punkt liegt auf der Geländefläche und hat die gewollte Höhe.
- Auf den Feldern der 25 Routen stehen Schwierigkeit, Gelände, Griffe, Haken und Festigkeit aus der Recherche (Herkunft belegt). Die Lage der Linien ist geschätzt, siehe Recherche.

## Berechnet oder geschätzt
- Schwierigkeit abseits der Routen aus Steilheit und Griffen (berechnet). Griffe und Haken abseits der Routen aus einem festen Muster senkrechter Risssysteme für Granit (geschätzt). Spiegelglatter Fels ab 76 Grad ist frei 9 oder 10 und geht nur mit Bohrhaken, das sind 46 Felder.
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

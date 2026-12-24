# Yosemite-Tal (Nr. 9), was geschätzt ist und was fehlt

Stand 24.12.2026, neu gebaut in Schritt 4c (siehe unten). Davor Stand 17.12.2026 nach allen Nacharbeiten. Die Prüfungen stehen in `pruefung.txt` und `widerspruch.txt`. 82.421 Felder, davon rund 21.669 in 460 Wandnetzen, 25 echte Routen am El Capitan.

## Stand der Prüfungen
- `pruefen.py 9` meldet `FERTIG: ja`, `widerspruch.py 9` meldet `WIDERSPRUCHSFREI: ja` (37 Regeln, dazu die Prüfung der Wände und der Abseilstellen, Selbsttest 35 von 35).
- **Hinweise aus `widerspruch.py`** (keine Fehler). 38 Felder, deren Nachbarn alle mindestens 4 Punkte leichter oder schwerer sind (meist glatte Sperren und Felder auf einer Route), und 116 seltene Kombinationen.
- **Kerben an selbst gefundenen Netzen.** `pruefen.py` zählt an den Rändern der Netze selbst noch 45 Kerben. In der Ansicht von vorn fallen sie nicht mehr auf, weil dort das Nachbarnetz oder das Gelände anschließt.

## Keine Wand zu leicht
- Der Vergleichswert kommt jetzt in zehn Wänden aus der leichtesten echten Route: El Capitan 7, Half Dome Nordwestwand 8 und Südwand 8, Middle Cathedral Rock Nordwand 7, Washington Column Südwand 6, Lost Arrow 7, Mount Watkins 8, Sentinel Rock Nordwand 7 und Westwand 8, Leaning Tower 8. Es zählen nur Routen, die oben in der Wand ankommen, keine Versuche. Für alle anderen Wände ist er aus der mittleren Steilheit geschätzt. Der Handwert für Half Dome in der Konfig ist entfernt.
- 114 Wände wurden gesperrt, 205 Felder sind dafür glatter geworden, 12 Felder sind als Durchschlupf gesetzt. Ab 70 Grad sind die Sperren spiegelglatte Felder (frei 9 oder 10, nur mit Bohrhaken), darunter Felder mit schlechteren Griffen. Am Mount Watkins (Wand um 65 Grad, Vergleichswert 8) sind es spiegelglatte Felder mit 8.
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
- Steinschlag nach P103 in vier Stufen der Festigkeit. Die Grenzen der drei Stufen der Anzeige sind gesetzt, nicht an Unfallzahlen geeicht.
- Gipfel, deren Koordinaten in der Liste ungenau waren, sind auf den passenden Hochpunkt in der Nähe gesetzt (in `orte.json` als geschätzt markiert).
- Wanderwege sind wie Gratfelder von Breite und Länge ausgenommen, weil ein Weg von Natur aus schmal ist.

## Routen und Orte aus Schritt 3
- **Lage der Linien geschätzt.** Für die 37 neuen Routen stand kein Topo zur Verfügung. Belegt sind Jahr, Erstbegeher und Grad (Quellen je Route), die Reihenfolge der Routen in der Nordwestwand des Half Dome von links nach rechts und grob der Wandteil. Die Linie selbst ist eine Säule des Wandnetzes an dieser Stelle. Die Abschnitte sind nach Dritteln geschätzt.
- **Technische Routen.** Ist kein freier Grad bekannt, zählt wie am El Capitan A1 gleich 6, A2 gleich 7, A3 und mehr gleich 8.
- **Fast alles geschätzt (Stufe C).** Blond Ike am Half Dome (Erstbegeher und Grad fehlen), Roulette und Jesus Built My Hot Rod am Leaning Tower (Grad fehlt), Bob Locke Memorial Buttress (Grad und Gefährten fehlen) und Northwest Face am Mount Watkins. Für die letzte gibt es nur die alte Liste. Die Nordwestseite des Bergs liegt außerhalb des Modells, die Linie steht deshalb am linken Rand der großen Wand über dem Tenaya Canyon.
- **Jahre anders als in der alten Liste.** Lost Arrow Chimney 1947 statt 1954 (1954 war die zweite Begehung), Lost Arrow Direct 1968 statt 1947, Lost Arrow Spire Tip 1946 statt 1947, Direct North Buttress am Middle Cathedral Rock 1962 statt 1961. `daten/routen.json` ist nicht geändert.
- **Kurze Routen.** East Buttress, Central Pillar of Frenzy, Stoner's Highway und Paradise Lost am Middle Cathedral Rock enden wie in echt unterhalb des Gipfels. Astroman ist im Modell nur rund 150 m hoch statt 330 m, weil das Wandnetz an der Ostseite der Washington Column nicht höher reicht.
- **Leichteste Wege und Abstiege.** Je Ziel einer, am El Capitan zwei (East Ledges und der Wanderweg von Norden), am Half Dome der Weg mit den Stahlseilen (Lage der Seile aus OpenStreetMap). Bei den anderen ist der Verlauf der bequemste Weg über das Gelände zwischen Anfang und Ende, an den Wandnetzen vorbei. Drei davon sind im Modell reines Gehgelände und haben deshalb den Wert 0 (Wanderweg am El Capitan, Rücken am Mount Watkins, Seilquergang am Lost Arrow).
- **Abseilstellen.** Drei Abstiege haben eine Abseilstelle, East Ledges (120 m), North Dome Gully (44 m) und die Rinne am Sentinel Rock (32 m). Sie stehen dort, wo der Weg im Modell über ein Feld mit mehr als 60 Grad führt. Die Felder behalten ihre eigene Schwierigkeit (4 bis 7), im Aufstieg muss man sie klettern. In echt wird an den East Ledges abgeseilt, an der North Dome Gully und am Sentinel Rock meist nicht, dort ist die Stufe eine Folge der geschätzten Linie. Am Leaning Tower ist es umgekehrt, in echt seilt man ab, das Modell findet einen Weg ohne Abseilstelle.
- **Gipfelpunkt auf einem Wandfeld.** Am Middle Cathedral Rock, an der Washington Column und am Leaning Tower liegt der Gipfelpunkt selbst auf dem obersten Feld eines Wandnetzes. Der leichte Weg endet deshalb auf dem Feld direkt daneben am Rand der Wand.
- **Plattenrouten am Half Dome.** Snake Dike, Southwest Face, Autobahn und Blond Ike folgen im oberen Teil dem Pfad aus OpenStreetMap. Der Kletterteil liegt in der Falllinie darunter auf 50 bis 75 Grad steilen Platten, seine genaue Lage ist geschätzt. Die Southwest Face steht rund 60 m links vom Snake Dike, Blond Ike und Autobahn rechts davon.
- **Gipfel.** Der Mount Watkins stand in der Konfig rund 2 km zu weit südöstlich und liegt jetzt auf dem Hochpunkt mit 2.590 m am Nordrand des Modells. Wände, die vorher nach ihm hießen, gehören zum Clouds Rest und heißen jetzt nur noch nach der Richtung.
- **Orte von 1963.** 26 Orte mit Baujahr in `orte.json` (Schlüssel `dienst`). Die Lage ist auf rund 200 m geschätzt, nur Camp 4 ist belegt. Die Zeltplätze stehen auf der Karte des Parks von 1941, ihr Baujahr ist das späteste mögliche. Mehrere Baujahre stammen aus allgemein bekanntem Wissen und sind noch nicht einzeln nachgelesen, für die Talstraßen, die Straße zum Mirror Lake und den Snow Creek Trail fehlt das Baujahr. Die Liste steht in `recherche/massiv_09/MM_TAL_YOSEMITE_1963.json`.

## Was fehlt
- Die Namen der selbst gefundenen Wände sind nur der nächste Gipfel der Massivliste und die Himmelsrichtung. Wände fern der acht Gipfel heißen nur nach der Richtung.
- Zellen unter einem Wandnetz, die das Netz selbst nicht mit Punkten trifft (schmale Rinnen, fast senkrechte Randzellen), gehören dem nächsten Feld des Netzes, ohne eigene Punkte im Netz.
- Echte Dächer und Überhänge stehen als Angabe im Feld, ihre Form zeigt das Netz nicht.
- Lawinen sind nicht gerechnet (überall 0). Gletscher, Spalten, Seracs und Wechten gibt es hier nicht.
- Kletterausrüstung gab es 1963 im Tal nicht zu kaufen, und eine eigene Rettungsgruppe gab es nicht. Beides steht deshalb nicht als Ort im Modell.
- Ansicht. Die Muster für Spalten und Wechten fehlen noch (hier ohne Daten, sie kommen mit dem Everest). Was ein Grat verdeckt, zeigt die Umschaltung „Wissen“ noch nicht. Bei weit entfernten selbst gefundenen Wänden kann grobes Gelände vor dem Netz stehen, aus der Nähe nicht.

## Nachtrag Nebengipfel und Randlinie (21.12.2026, mit Schritt 4)

Geändert sind nur `orte.json` (15 neue Gipfel), `massiv.json` (Eintrag `stueck`) und die neuen Dateien `rand.json` und `rand.bin`. Felder, Routen und Gelände sind unverändert.

- **Nebengipfel (P215).** 15 Stück, 12 mit Namen aus OpenStreetMap (Clouds Rest, Mount Starr King, Boundary Hill, Eagle Peak, Sentinel Dome, North Dome, Higher und Lower Cathedral Spire, Lower Cathedral Rock, Ahwiyah Point, K-P Pinnacle, The Pinnacles), 3 nach der Höhe benannt (Punkt 2.735, Punkt 2.157, Punkt 2.049). Sie stehen auch in `daten/massivliste.json` bei Nr. 9. Jeder gehört zum nächstgelegenen Ziel.
- **Schartenhöhe am Rand.** Führt der Weg zum nächsthöheren Gipfel aus dem gebauten Gelände hinaus, zählt nur die Höhe über der Stelle, an der er den Rand erreicht. Das ist nie zu viel, kann aber zu wenig sein. Gipfel näher als 300 m am Rand sind nicht aufgenommen. Half Dome und El Capitan sind schon Ziele und stehen nicht doppelt drin.
- **Routen an Nebengipfeln.** Keine. Sie kommen mit der Recherche oder aus der Liniensuche (P136).
- **Randlinie (P312).** Das Tal wurde vor der Regel für Stücke als Rechteck gebaut (161 km²). Die Randlinie ist der Rand dieses Rechtecks, 267 Punkte mit Höhe. Die Regel „Grenze im Tal“ passt hier nicht, weil das Tal selbst das Ziel ist: nach ihr gerechnet bliebe nur das Gelände um den Half Dome (20 km²). In der Kartenliste ist das Stück auf 87 km² geschätzt. **Zu entscheiden:** ob das Rechteck so bleibt oder das Stück 5.1 beim Bau von 5.2 neu geschnitten wird.
- **Randfelder.** 621 Felder am Rand des Rechtecks, alle mit Nachbarstück 5.2 (noch nicht gebaut, deshalb ohne Nachbarfeld).

## Neubau in Schritt 4c (24.12.2026)

- **Neu gebaut mit dem heutigen Verfahren.** 70.569 Felder statt 69.056, 205.509 Nachbarpaare, 71 Routen, 80 Orte. Die Zahl der Felder kommt vom Verfahren aus Schritt 4 (Stück 3.2), nicht vom Packen: derselbe Bau mit dem Stand vor 4c ergibt Feld für Feld dieselben Felder, Nachbarn, Routen und Orte, nur die Lawinenwerte sind anders.
- **Drei Fehler des Verfahrens aus Schritt 4 behoben, die erst beim Neubau des Yosemite-Tals auffielen.** Erstens fiel die Route auf die Spitze des Lost Arrow Spire ganz weg, weil sie auf einem einzigen Feld liegt. Zweitens galten drei Wanderwege (Grad I, im Modell durchgehend Gehgelände) als „nicht zu trennen“ und blieben ohne Felder, sie haben jetzt den Wert des Geländes (0). Drittens querten Southwest Face, Blond Ike und Autobahn am Half Dome in ihrem schweren Abschnitt einen Wanderweg, der dadurch zu einem schmalen Kletterfeld ohne Form wurde. Die Kette geht dort jetzt über die Felder daneben um den Weg herum (3 Umwege). Liegt ein Wanderweg am Rand eines schweren Abschnitts, gehört er zum leichten Abschnitt daneben.
- **Nebengipfel** kommen jetzt aus den echten Höhen statt aus den Kacheln der Ansicht. Es sind 17 statt 15, zwei davon haben jetzt ihren Namen aus OpenStreetMap (Liberty Cap, Mount Broderick statt Punkt 2.157 und Punkt 2.049), neu sind Basket Dome und Grizzly Peak. `bau.sh` trägt Nebengipfel und Randlinie nach jedem Neubau nach.
- **Lawinen** werden jetzt auch hier gerechnet (vorher gar nicht). 55 Hänge über 2.600 m, 99,2 % der Felder ohne Stufe, 0,7 % Stufe 1, 0,1 % Stufe 2, keins Stufe 3.
- **Steinschlag** nach der Festigkeit des Felses (P103). Der Granit im Tal ist fest, im Mittel sind es 0,0018 statt 0,035 % je Stunde, an der Nose 0,0012 statt 0,024 %. 97,1 % der Felder haben keine Stufe (vorher 63,3 %), 2,4 % Stufe 1, 0,4 % Stufe 2, fast keins Stufe 3. Mehr fällt nur unter dem brüchigen Diorit der North America Wall. Alle anderen Werte sind Feld für Feld gleich geblieben.
- **Gleiche Routen (P336).** Im Tal gab es keine zwei mit denselben Feldern.
- **El Capitan.** Gebaut mit dem Recherchestand vor der Nachrecherche, damit der Test aus Schritt 4b blind blieb. Der Test ist gemacht, die neuen Routen sind in Schritt 4d nachgetragen (unten).
- **Speicher.** 21,5 MB statt 36,8 MB. Gelände in Stufen: 50 % der Fläche fein (4 m), 28 % mittel (8 m), 22 % grob (16 m). Im Tal bleibt viel fein, weil Straßen und Wege dicht liegen.

## Routen nachgetragen in Schritt 4d (24.12.2026)

- **53 neue Routen am El Capitan**, eingesetzt mit `verfahren/routen_nachtragen.py 9` in 11 Sekunden, ohne Neubau. Jetzt 124 Routen, 70.619 Felder und 205.656 Nachbarpaare. 50 Felder sind neu (ab Nummer 70.569), alle alten Nummern gelten weiter. An 500 alten Feldern haben sich Werte geändert, alle liegen auf den neuen Routen oder sind geteilte Felder.
- **Eine Route versetzt.** PreMuir hatte keinen eigenen Platz und verläuft 12 m daneben. Alle Linien sind geschätzt.
- **45 weitere Routen sind nur dem Namen nach bekannt.** Sie stehen in der Recherche (`bemerkung_fehlend`), nicht in der Karte.
- **Geteilte Felder.** Führen mehrere Routen über ein Feld, zählt die leichteste, bei den Haken die mit den besten Rissen. The Nose hat keine Stelle mit kaum Rissen mehr. An der Dawn Wall gelten dadurch 8 Felder als 7 statt 8 oder 9, weil dort New Dawn läuft. Die schwerste Stelle bleibt 9.
- **Zweiter Test (P319).** Die 73 vorher gespeicherten Linien haben nach der strengen Regel keine der 53 neuen Routen gefunden. 8 liegen direkt daneben. Dieselben Linien, zur Probe 60 bis 120 m seitlich verschoben, treffen im Schnitt 6. Das ist also kaum besser als Zufall. Einzelheiten in `recherche/massiv_09/blindprobe_el_capitan_vergleich.json`.

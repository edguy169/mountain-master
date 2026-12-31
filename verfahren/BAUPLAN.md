# Bauplan des Verfahrens

Dieses Dokument legt fest, wie aus Rohdaten ein Massiv wird. Es ergänzt `REGELN.md` (was verlangt ist) und `FORMAT.md` (wie gespeichert wird). Bei Widerspruch gilt REGELN.md, dann das Konzept.

## Grundentscheidungen

1. **Ein Gitter, ein Netz, keine Naht.** Jedes Massiv wird auf einem einzigen gleichmäßigen Gitter gerechnet (`raster.res`). Die sichtbare Oberfläche ist genau dieses Gitter als Dreiecksnetz. Jeder Gitterpunkt bekommt eine Feldnummer, damit hat jedes Dreieck eine (P109) und es gibt keine Risse zwischen Wand und Gelände, weil es nur ein Netz gibt.
2. **Auflösung.** Himalaya und Karakorum mit NASA 8 m auf 10 m, ohne auf 20 m. Alpen mit Landesdaten 5 m. Bigwall-Gebiete (Yosemite, Trango, Chaltén, Dolomitenwände) so fein, dass an der steilsten großen Wand ein Gitterschritt höchstens rund 12 m Wandhöhe überspannt, also 2 m bei 80 Grad. Fehlen dafür feine Höhendaten, wird trotzdem auf das feine Gitter gerechnet und die Wand nach Abschnitt 6 der Regeln nachgeformt.
3. **Senkrechte Wände.** Das Gitter ist von oben gespeichert. Damit eine Wand trotzdem genug Punkte hat, wird fein gerechnet (Punkt 2). Die Wand von vorn ist dieselbe Oberfläche, von der Ansicht waagerecht und ohne Perspektive betrachtet (`waende` in massiv.json). Echte Überhänge und Dächer kann das Gitter nicht als Form zeigen. Sie stehen als Baustein „Dach und Überhang“ mit ihrem Wert im Feld und in `offen.md`.
4. **Ausgabe als Pyramide.** Gerechnet wird gleichmäßig, gespeichert in Kacheln mit mehreren Stufen (FORMAT.md). Feinste Kacheln nur dort, wo es steil ist oder Routen laufen (mittlere Steilheit der Kachel über 25 Grad oder Route oder Hütte darin), sonst reicht die Stufe darüber.
5. **Schwere Rechnung in C** (`kern.c`), Steuerung, Laden und Ausgabe in Python. Austausch über rohe Binärdateien im Arbeitsordner `~/mm_arbeit/NN/`, der nicht hochgeladen wird.
6. **Alles wiederholbar.** Kein Zufall ohne festen Startwert. `bau.sh NN` baut ein Massiv von vorn bis zur Prüfung. Je Massiv gibt es nur eine Einstellungsdatei `verfahren/konfig/massiv_NN.json` und die Recherche in `recherche/massiv_NN/`.

## Schritte

| Schritt | Programm | Ergebnis |
|---|---|---|
| 1 | `laden.py NN` | Höhen, Gletscher, Bild, Wege, Wasser, Orte als Raster im Arbeitsordner. Gipfel gegen echte Höhe prüfen und nachformen, wenn mehr als 30 m fehlen |
| 2 | `kern` (C) | Steilheit, Himmelsrichtung, Formen (Grat, Rinne, Absatz), Bodenklassen, Felder, Nachbarn, Lawinen, Seracs, Steinschlag, Wechten, Lagerplätze |
| 3 | `spalten_feld.py NN` | Spalten aus `werkzeug/spalten.py` auf die Felder, Abgleich mit dem Satellitenbild |
| 4 | `routen.py NN` | Wegpunkte einrasten, Linie suchen, Felder an Abschnittsgrenzen teilen, Werte und Griffe setzen, markante Stellen |
| 5 | `ausgabe.py NN` | Ordner `massive/massiv_NN_name/` nach FORMAT.md, dazu `massive/index.json` |
| 6 | `pruefen.py NN` | Bericht nach Abschnitt 8 der Regeln, `FERTIG: ja` oder die Liste der Mängel |
| 7 | `widerspruch.py NN` | Jedes Feld gegen alle Regeln, erst `--selbst`, dann die Prüfung, am Ende `--stichprobe` lesen. `WIDERSPRUCHSFREI: ja` oder die Liste. `bau.sh` ruft 6 und 7 immer beide auf |

## Einstellungsdatei konfig/massiv_NN.json

```
{"nr":1,"name":"Everest-Gegend, Khumbu","ordner":"massiv_01_everest",
 "grenzen":[lat_sued, lon_west, lat_nord, lon_ost],"epsg":32645,"res":10,
 "rgi":15,"hma":true,"bild_monate":[10,11],"halbkugel":"N",
 "hauptwind_grad":270,"baumgrenze":4000,"schneegrenze":5600,
 "gestein":{"standard":"Gneis","flaechen":[{"name":"Gelbes Band","gestein":"Kalk","von_z":8200,"bis_z":8600,"umkreis":[lat,lon,meter]}]},
 "gipfel_nachformen":[],
 "waende":[{"name":"Lhotse Südwand","gipfel":[lat,lon],"blick_grad":0,"breite":4000,"hoehe":3300}],
 "markant":[{"name":"Khumbu-Eisbruch","art":"serac|rinne|spalten|wechte","lat":0,"lon":0,"z":0,"alle_tage":30,"quelle":"..."}],
 "spalten_von_hand":[{"name":"Oberer Rongbuk","umriss":[[lat,lon],...],"stufe":2,"richtung":90}]}
```

## Felder (Schritt 2)

- Zuerst Klassen je Gitterpunkt, über die ein Feld nie hinausgeht. Wasser, Wanderweg (Wege aus OpenStreetMap, ein Streifen von mindestens einem Gitterschritt, höchstens 300 m lang), Gletscher oder nicht, Boden (Fels, Geröll, Wiese, Wald, Firn, Eis, Moräne aus Bild und Steilheit), Gestein.
- Dann wachsen Felder in 3D zusammen (Abstand auf der Oberfläche plus Unterschied der Flächenrichtung), wie SLIC. Zielgröße 100 m in allem, was steiler als 30 Grad ist oder über Fels führt, 300 m in Tal und flachem Gletscher, dazwischen fließend. Die Größe zählt schräg gemessen, eine 900 m hohe Wand hat also mindestens neun Felder übereinander.
- Natürliche Formen sind Grenzen. Gratlinien, Rinnenlinien und Knicke der Steilheit (Absatz, Wandfuß, Wandkante) ziehen Feldgrenzen an. Kein Schachbrett.
- Feiner als 100 m nur, wo man die Änderung kennt (Schritt 4 teilt Felder an Routen, genaue Höhendaten zeigen Absätze). Kleinstes Feld rund 10 m.
- Am Ende hängt jedes Feld in einem Stück zusammen, hat mindestens einen Nachbarn, und alle Felder bilden ein Stück.

## Werte abseits der Routen

Nach dem Konzept, Kapitel „Wie schwer ein Feld ist“. Fels bis 45 Grad 1 bis 2, bis 60 Grad 3, bis 75 Grad 4 bis 5, bis senkrecht 6 bis 7, darüber 8, Griffe verschieben um bis zu 2 leichter und 3 schwerer. Eis nach der Tabelle der Steilheit. Gehgelände ist, was ohne Hände geht (Fels und Geröll unter 35 Grad, Schnee und Eis unter 30 Grad). Maßgeblich ist `steil_schwer` für Wände und `steil_leicht` für das Durchkommen, also der Wert an der leichtesten durchgehenden Linie durch das Feld, geschätzt als Steilheit bei 30 Prozent.

Griffe liegen nicht zufällig. Sie entstehen aus einem festen Rauschmuster je Massiv, das in Granit lange senkrechte Risssysteme, in Kalk und Dolomit waagerechte Bänder und in Gneis Stufen bildet, moduliert durch Rinnen (mehr Griffe) und glatte gewölbte Platten (weniger). Herkunft „geschätzt“.

## Gefahren

Formeln und Eichwerte aus `referenz/rechnung/` und dem Konzept (P101 bis P103, P111). Fallwege laufen im Kern einmal beim Bauen. `gefahr_law`, `gefahr_stein`, `gefahr_serac` sind die drei Stufen für die Muster, mit festen Grenzen, die in `kern.c` oben als Konstanten stehen und für alle Massive gleich sind.

### Lawinen geeicht (Schritt 4c, A18)

Gerechnet wird für jedes Massiv in `gefahren.py`, auch für eines ohne Stücke (`bau.sh` ruft es immer auf). Gehalten gegen die echten Routen am Eiger.

1. **Hänge.** Wie bisher 30 bis 55 Grad, Schnee ab 300 m unter der Baumgrenze oder Gletscher, rund 280 mal 280 m mit gleicher Himmelsrichtung. Neu: Wald löst nicht aus (Wald aus dem Satellitenbild wie in `bau.py`, grün und dunkel).
2. **Auslauf.** Wie bisher Schwung und Bremsen je Stufe (Reibung und Widerstand aus `referenz/rechnung/gelaende.py`). Neu: Eine Lawine bleibt liegen, wenn die Linie von ihrem Anfang flacher fällt als der Winkel ALPHA der Stufe (31, 29, 26 und 23 Grad, ebenfalls aus `referenz/rechnung/gelaende.py`). Eine Zelle zählt als getroffen erst, wenn mindestens 8 der 160 Teilchen eines Hangs durchlaufen. Die äußersten Zufallswege sind keine Lawine.
3. **Stufe der Anzeige** (`bau.py`, `lawine_stufe`). Wie oft es ein Feld in einem Winter trifft: von selbst je Tag und Hang nach P101 mal der Zahl der Hänge je Stufe, dazu beim eigenen Hang das Auslösen beim Queren, beides mit dem Faktor der Steilheit aus P101 (unter 30 Grad 0, bis 35 ein Viertel, bis 40 einfach, bis 50 doppelt, darüber die Hälfte). Gewichtet mit dem Anteil der Stufen im Alpenwinter (43, 41, 13 und 3 Prozent aus `referenz/rechnung/lawine.py`), 150 Tage. Anzeige 1 ab einmal in rund 7 Wintern, 2 ab einmal in 2,5 Wintern, 3 ab einmal je Winter.
4. **Bekannte Stellen.** Nennt ein Abschnitt einer echten Route `gefahr: lawine`, bekommen seine Felder mindestens einen Hang von oben, markant schon bei ruhiger Lage (Anzeige 3), sonst ab mäßiger Lage (Anzeige 2). Das gilt wie beim Steinschlag, weil das Höhenmodell solche Stellen oft zu steil zeigt (die Weiße Spinne liegt im Modell bei 62 bis 83 Grad).

## Karten kleiner (Schritt 4c)

Siehe `FORMAT.md` am Ende. Felder und Nachbarn werden gepackt gespeichert, Wandnetze verlustfrei dichter gepackt, und das Gelände der Ansicht steht in Stufen (`packung.py`, aufgerufen von `ausgabe.py` und `stueck.py zusammen`). Feldnummern je Punkt, Felder, Werte und Routen ändern sich dadurch nicht.

## Routen (Schritt 4)

Die Recherche liefert je Ziel eine Datei `recherche/massiv_NN/ZIEL.json` nach `recherche/FORMAT_RECHERCHE.md`. Schritt 4

1. rastet Wegpunkte ein (im Umkreis den Punkt suchen, dessen Höhe am besten passt, bei Graten den höchsten Formwert, Umkreis 150 m bei belegten und 500 m bei geschätzten Punkten),
2. sucht zwischen den Wegpunkten den Weg auf dem Gitter (Kosten nach Steilheit und Art des Abschnitts, ein Grat bleibt auf dem Grat, eine Rinne in der Rinne, eine Wand direkt),
3. teilt Felder dort, wo ein Abschnitt mit anderem Wert beginnt, und dort, wo zwei Routen an derselben Stelle mindestens einen Punkt auseinanderliegen (die zweite Route weicht dann ins Nachbarfeld aus oder das Feld wird längs geteilt),
4. setzt auf den Feldern der Kette Fels, Eis, Baustein, Griffe und Festigkeit aus der Recherche (Herkunft „belegt“), so dass das schwerste Feld genau den Grad trägt und Steilheit, Griffe und Wert zusammenpassen,
5. schreibt Kette, Linie und Stufe A bis C.

Einträge mit `ATTEMPT` werden als Versuch gespeichert und formen Felder genauso.

## Routen über selbst gefundene Wände und über das Gelände (`bau.py`, `routen_felder`, vorletzter Schritt)

Das Pixelverfahren oben gilt nur für Wände von Hand (El Capitan). Alle anderen recherchierten Routen laufen über die fertigen Felder.

1. Zwischen zwei Wegpunkten wird alle 6 m der nächste Wandpunkt gesucht (die Höhe zählt dreifach), sonst das Gelände darunter. Routen mit `"verlauf":"gelaende"` nehmen immer das Gelände.
2. Die Felder darunter sind die Kette. Sind zwei Felder keine Nachbarn, schließt der kürzeste Weg über Nachbarn die Lücke. So bleibt eine Route auch am Rand eines Netzes und über zwei Netze durchgehend.
3. Auf den Kletterfeldern der Kette zählt der Grad des Abschnitts in dieser Höhe, mit Baustein und Haken. Die Griffe werden so gesetzt, dass sie zu Wert und Steilheit passen. Gehgelände bleibt Gehgelände, solange der Abschnitt unter Fels 3 liegt. In einem Abschnitt ab Fels 3 wird ein Gehfeld zum Kletterfeld mit dem Wert des Abschnitts, außer dort ist ein Band oder Lager eingetragen (`widerspruch.py` prüft das). Jedes Feld der Kette gehört zu genau einem Abschnitt (`felder_von` bis `felder_bis`), Schleifen in der Kette fallen weg.
4. Teilen sich mehrere Routen ein Feld, zählt die leichteste. Jede Route bekommt ihre schwerste Stelle auf einem Feld, das sie mit keiner leichteren Route teilt, am liebsten im passenden Abschnitt, sonst abseits der Wandnetze dort, wo das Gelände dem Wert am nächsten kommt.
5. Orte aus Recherchedateien ohne Handwand (auch das Tal von 1963) kommen hier in `orte.json`.
6. **Abseilen hat nichts mit der Kletterschwierigkeit zu tun.** Ein Abschnitt mit `"abseilen": true` setzt keine Werte, sein Feld behält die eigene Schwierigkeit (belegt oder aus der Steilheit geschätzt), zählt nicht als Feld einer echten Route und nicht im Wert der Route. Auf Wegen über das Gelände wird jedes Feld über 60 Grad ohne belegten Klettergrad von selbst zur Abseilstelle, Abseilstellen direkt hintereinander sind eine. In `routen.json` steht sie als eigener Abschnitt mit Höhe und den Punkten unten und oben. Die Regel gegen zu leichte Wände gilt für diese Felder wie für alle anderen.
7. Ein Weg über das Gelände endet am Rand einer Wand. Liegt sein erstes oder letztes Feld auf einem Wandnetz und ist steiler als 60 Grad (der Gipfelpunkt liegt oft unter dem Netz), fällt es aus der Kette.

Für den Vergleichswert einer Wand zählt eine Route nur, wenn mehr als die Hälfte ihrer Felder in der Wand liegt, sie im obersten Achtel der Wand ankommt und kein Versuch ist. Ist der Vergleichswert 8 und die Wand zwischen 60 und 70 Grad steil, darf die Sperre dort spiegelglatte Felder mit 8 setzen (drei über dem Grundwert).

## Wandnetze für alle hohen Wände (`bau.py`, `waende_auto` und `wandstueck`)

Gilt für jedes Massiv, abschalten nur mit `"waende_auto": false` in der Einstellungsdatei. Wände mit recherchierten Routen behalten ihre Fußlinie von Hand (`waende` in der Einstellungsdatei) und kommen zuerst.

1. **Finden.** Alle Zellen ab 65 Grad, die noch kein Wandnetz zeigt, zu Stücken verbinden. Ein Stück zählt als Wand, wenn es mindestens 80 m Höhenunterschied hat.
2. **Aufteilen nach Blickrichtung.** In jedem Stück die häufigste Richtung der geglätteten Flächennormale suchen, alles bis 50 Grad daneben gehört dazu, dann die nächste Richtung. Jeder zusammenhängende Teil ab 40 Zellen ist ein Wandstück.
3. **Netz von vorn.** Das Wandstück wird gerade von vorn angeschaut. Die Säulen stehen alle 4 m nebeneinander und laufen gleich gerichtet in den Berg, sie können sich also nie kreuzen. Je Säule wird wie bei der Wand von Hand der steile Teil gesucht (im Mittel über 55 Grad, mindestens 24 m hoch). Kerben bis 3 Säulen Breite werden bis zur Höhe der Nachbarn aufgefüllt. Arme unter 5 Säulen Breite (20 m) und Zipfel unter 3 Punkten Höhe fallen weg, sie bleiben Gelände oder kommen zum Nachbarnetz.
4. **Nichts doppelt.** Große Stücke zuerst. Was schon ein anderes Netz zeigt, lässt das nächste weg. Von jedem Netz bleibt nur das größte zusammenhängende Stück, es braucht mindestens 150 Punkte, 6 Säulen und eine Säule von 80 m.
5. **Drei Durchgänge.** Danach wird noch zweimal nach steilen Zellen gesucht, die übrig geblieben sind (zweite Wandstufe hinter einer Kante, Nischen, Seitenwände). Die Blickrichtung kommt dabei aus einer weniger geglätteten Normale (6, dann 2, dann 1 Gitterschritt), sonst bekommt eine schmale Seitenwand die Richtung der großen Wand daneben und wird nur von der Kante gesehen. Ein Wandstück zählt auch mit wenigen Zellen, wenn seine Fläche von vorn mindestens 2.400 m² hat, denn eine senkrechte Wand hat von oben fast keine Fläche. Jeder Punkt wird am Ende genau auf die Geländefläche nachgezogen.
6. **Maske.** Was ein Netz abdeckt, gehört dessen Feldern. Fast senkrechte Zellen direkt am Rand eines Netzes (über 40 m Höhe in einer Zelle) und Inseln unter 40 Zellen zwischen den Netzen gehören auch dazu. Rinnen bis rund 15 m Breite zwischen zwei Netzen ebenso. `maske.png` hat zwei Stufen, 255 heißt die Ansicht blendet das Gelände darunter aus, 160 heißt es gehört nur zum Netz.
7. **Namen.** Nächster Gipfel der Massivliste und Himmelsrichtung, zum Beispiel „Half Dome, Nordwestwand“. Kein Name kommt doppelt vor, auch nicht mit einer Wand von Hand. In der Liste „Wand von vorn“ stehen nur Netze ab 2.500 Punkten. Jede davon bekommt ein Bild von vorn (`ansicht_bild`), das auch die Nachbarnetze und das Gelände aus derselben Richtung zeigt, siehe `FORMAT.md`.

8. **Streifen am Netz.** Ein steiler Geländestreifen direkt an einem Netz, der auch nach dem Formen zu schmal, zu lang oder zu hoch ist (ab 40 Grad oder ohne jeden Nachbarn im Gelände), gehört zum Netz. Ein Geländefeld, das ganz in einem Feld eines Netzes steckt, ebenso.
9. **Nachbarn.** Felder eines Netzes grenzen an das Gelände und an andere Netze über die Nähe im Raum (bis 12 m) und zusätzlich über das Gitter von oben. Wem die Zellen unter einem Netz gehören, der grenzt an das Feld der Nachbarzelle, wenn zwischen beiden Feldern höchstens 15 m Höhe fehlen.

Im Yosemite-Tal sind das rund 480 Netze mit 1,2 Millionen Punkten, die Suche dauert unter 30 Sekunden.

## Weitab große Felder (`bau.py`, vor dem Bilden der Felder und in `weitab_zusammen`)

Regel aus REGELN Abschnitt 2. Läuft für jedes Massiv von selbst.

1. Weitab ist Gehgelände (über 36 m geglättet unter 30 Grad, kein Gletscher, Firn, Wasser oder Weg), das mehr als 300 m von jedem Wandnetz, jedem Weg, jedem Gipfel und jedem Ort oder Wegpunkt der Recherche entfernt ist.
2. Dort wird der Untergrund über rund 140 m gemittelt, damit nur echte Wechsel eine Feldgrenze geben, und es gibt keine Gratfelder. Die Felder wachsen mit 300 m Abstand.
3. Danach werden benachbarte Felder weitab mit gleichem Untergrund paarweise zusammengelegt, solange das neue Feld höchstens 90.000 m² groß, höchstens rund 100 m hoch und nicht zu lang ist.
4. Jedes Feld trägt `weitab` (0 oder 1). Die Ansicht zeigt dort Feldlinien nur aus der Nähe. `pruefen.py` zählt die Felder weitab und ihre mittlere Größe (Punkt 8).

Im Yosemite-Tal sind es rund 2.000 Felder weitab mit im Mittel 29.000 m².

## Keine Wand zu leicht (`bau.py`, `waende_sperren`, letzter Schritt)

Regel aus REGELN Abschnitt 8, Punkt 10. Läuft für jedes Massiv von selbst, nachdem Felder, Werte und Nachbarn fertig sind.

1. Je Wandnetz ab 150 m Höhe den Vergleichswert holen, genau wie `widerspruch.py` (Konfig `leichteste_frei`, sonst leichteste echte Route in der Wand, sonst geschätzt aus der mittleren Steilheit).
2. Den leichtesten freien Weg von unten nach oben suchen. Ist seine schwerste Stelle mindestens so schwer wie der Vergleichswert, bleibt die Wand, wie sie ist.
3. Sonst das kleinste Band von Feldern suchen, das alle zu leichten Wege trennt (kleinster Schnitt im Netz der zu leichten Felder). Felder auf echten Routen und belegte Bänder sind nie Teil des Bands. Zwischen Rissen ist die Sperre billiger als auf einem Riss, so liegen die glatten Zonen zwischen den Rissen.
4. Felder des Bands ab 70 Grad werden spiegelglatt (frei 9 oder 10, `haken` 4). Wo die Wand flacher ist, werden die Griffe nur so viel schlechter wie nötig. Ein Feld, das dadurch kein Riss mehr sein kann, heißt danach Platte oder Steile Wand.
5. Gibt es danach keinen freien Weg mit dem Vergleichswert mehr, bekommt ein Feld des Bands genau diesen Wert und bleibt als Durchschlupf, am liebsten an einem Riss.
6. Der Bau schreibt, wie viele Wände und Felder geändert wurden und welche Wände sich nicht sperren ließen (ein zu leichter Weg nur über echte Routen, Bänder oder zu flache Felder).

## Form der Felder (`form.py`, nach Schritt 4)

Dieselben Regeln benutzen `bau.py` und `pruefen.py` (REGELN Abschnitt 2, Konzept P105).

1. **Formen.** Je Raster (Gelände von oben, jedes Wandnetz) im Wechsel teilen und zusammenlegen, bis nichts mehr zu tun ist. Zu hohe Felder werden nach der Höhe geteilt, zu lange entlang ihrer Längsachse. Zu schmale kommen zu dem Nachbarn, mit dem das neue Feld die Regeln hält und dessen Steilheit am besten passt, dann zählt die längste gemeinsame Grenze. Länge und Breite kommen aus der Verteilung der Punkte im Raum (Länge ist die Hauptachse, Breite ist Fläche durch Länge).
2. **Umschlossene Felder.** Auf der fertigen Nachbarliste alle Felder und Gruppen suchen, die nur über ein einziges Feld am Rest hängen und den Rand des Massivs nicht berühren, und sie diesem Feld geben. Danach neu nummerieren, Angaben und Nachbarn neu rechnen, wiederholen bis 0.
3. **Wandnetz ohne Lücken.** In `wand()` werden die Säulenrichtungen stark geglättet, damit sie sich an Ecken nicht kreuzen. Was trotzdem fehlt, wird zeilenweise aus den Nachbarsäulen gefüllt und auf die Geländefläche in der gewollten Höhe gesetzt. `s_bereich` in der Konfig begrenzt das Wandnetz auf den Teil mit Routen, nur das größte zusammenhängende Stück bleibt.
4. **Routen.** Die Werte der Routen liegen je Punkt des Wandnetzes vor, nicht je Feldnummer. So bleiben sie beim Teilen und Zusammenlegen erhalten. Sie gelten nur für Felder, durch die die Linie wirklich läuft.
5. **Grat.** Gratpunkte gibt es nur, wo das Gelände unter 50 Grad steil ist (man geht oben entlang). Im Wandnetz gibt es keine. Gratfelder und Wege sind von Breite und Länge ausgenommen, von der Höhe nicht, sie werden wie alle anderen quer geteilt.
6. **Wasser.** Wasserflecken unter 400 m² werden schon im Raster gestrichen, übrig bleiben Seen und durchgehende Flüsse.
7. **Höhe.** Ein Gitterpunkt steht für seine Zelle, sie reicht bis zur Mitte zum Nachbarn. Daraus kommen `zmin` und `zmax` und die Höhe für die Formregeln.
8. **Breite.** Die Breite eines Felds ist Fläche durch Länge, aber nie mehr als seine Ausdehnung quer zur Länge. Sonst gilt ein einzelner Punkt oder eine einzelne Reihe im steilen Fels als breit, nur weil die Fläche dort groß ist.
9. **Kuppe.** Würde ein umschlossenes Feld zusammen mit dem Feld drumherum zu hoch, wird nicht zusammengelegt. Das Feld drumherum wird durch die Mitte des umschlossenen in zwei Hälften geteilt, dann grenzt das innere an zwei Felder.
10. **Nicht hin und her.** Stücke, die beim Teilen aus demselben Feld kamen, werden im selben Durchgang nicht wieder zusammengelegt. Passt beim Zusammenlegen auch der beste Nachbar nicht, wartet ein zu langes Feld auf das nächste Teilen. Zu hohe Felder werden in so viele Bänder geteilt, dass keins zu schmal wird.

## Werte, die zusammenpassen müssen (`widerspruch.py`)

- Spiegelglatter Fels ab 70 Grad ist abseits echter Routen frei 9 (bis 82 Grad) oder 10 und hat `haken` 4.
- Riss und Verschneidung haben höchstens `haken` 2. Leichter Fels hat höchstens Wert 5 und 75 Grad, sonst heißt das Feld Platte oder Steile Wand.
- Ein Dach aus der Recherche hat mindestens 95 Grad, das Höhenmodell zeigt keine Dächer. Ein belegter Lagerplatz oder ein Band hat höchstens 35 Grad, das Höhenmodell zeigt keine schmalen Bänder.
- Wald, Wiese, Geröll und Moräne gibt es nur bis 65 Grad, Wege und Gehgelände nur bis 50 Grad.

## Prüfung (Schritt 6)

Nach Abschnitt 8 der Regeln, über das gespeicherte Format gelesen, nicht über den Arbeitsordner.

1. 0 Punkte ohne Feld in allen Kacheln, 0 Dreiecke ohne Feld, 0 Felder ohne Nachbarn, ein zusammenhängendes Stück, Kachelränder gleich (0 Risse).
2. Gipfelhöhen auf 30 m.
3. Jede Route durchgehend (Nachbarn), schwerstes Feld gleich Grad.
4. Bekannte Lager auf Normalwegen haben Lagerplatz mindestens 2, markante Gefahrenstellen haben Stufe mindestens 2.
7. Formregeln: 0 Felder in Feldern (außer Wasser ab 400 m² und Orten), 0 zu schmale oder zu lange Felder, 0 zu hohe Felder im Wandnetz, 0 Gratfelder im Wandnetz, 0 Gratfelder über 110 m, 0 fehlende Säulen und 0 abgerissene Stücke in Wandnetzen, 0 Schlitze und Löcher in Wänden von Hand.
8. `widerspruch.py`: 0 Fehler, jeden Hinweis ansehen, Stichprobe lesen.
5. und 6. macht die Ansicht (Bildschirmfotos, Fehler, Ladezeit). Datenmenge je Massiv steht im Bericht.

## Große Stücke mit Nachbarn (`grenze.py`, `gefahren.py`, `stueck.py`, seit Stück 3.2)

Ein Stück aus `daten/karten.json` ist kein Rechteck mehr. `sh verfahren/bau.sh NN` erkennt es an `kachel_km` in der Konfig und baut so:

1. **Grenze (`grenze.py`, P312).** Aus groben Höhen (Copernicus, 30 m). Jeder selbständige Berg (ab 600 m über der Scharte zum nächsthöheren) bekommt das Gelände, von dem aus man bergauf zu ihm kommt. Die Grenzen dieser Gebiete liegen von selbst im Tal. Zum Stück gehören die Gebiete der eigenen Ziele und aller selbständigen Berge dazwischen. Gerechnet wird mit 2 km Streifen der Nachbarn, gespeichert werden dort nur Höhen.
2. **Gefahren (`gefahren.py`).** Lawinen (P101), Eisschlag (P102), Spalten und Randkluft (P111) und Wechten (P114) werden einmal für das ganze Stück samt Streifen gerechnet, damit an keiner inneren Grenze etwas fehlt. Die Felder lesen ihre Werte daraus.
3. **Einheiten (`stueck.py einheiten`).** Der Speicher reicht nicht für das ganze Stück auf einmal. Es wird entlang der Täler in Einheiten geteilt (hier 18, die größte 239 km²). Alle Berge mit recherchierten Routen liegen zusammen in einer Einheit. Jede Einheit rechnet mit 2,5 km Rand, Felder bekommt nur ihr eigenes Gelände.
4. **Keine Klippe an einer Grenze (`stueck.py klippen`).** Auf flachem Talboden liegt die Grenze oft genau am Fuß einer Klippe. Aus so einer Wand wird kein Wandnetz, übrig bleiben senkrechte Punkte ohne Form. Deshalb kommt jede steile Stelle (ab 60 Grad, mit 30 m Rand), die näher als 45 m an einer Grenze liegt, ganz auf die Seite ihres größeren Teils. Das gilt auch für die Grenze des Stücks. Große Wände, die eine Grenze kreuzen, bleiben geteilt: die Höhe der Wand zählt über die Grenze hinweg, und der Rest auf jeder Seite darf als Wandnetz klein sein.
4a. **Kein schmaler Streifen am Wasser (`stueck.py zipfel`).** Läuft eine Grenze ein paar Meter neben einem Fluss oder See, bleibt dazwischen Land, das für ein Feld zu schmal ist. Land unter 25 m Breite zwischen Wasser und einer Grenze kommt zur anderen Seite. Jede Einheit ist danach ein einziges Stück, Inseln kommen zur Einheit daneben.
5. **Bauen (`stueck.py alle`).** Jede Einheit in einem eigenen Lauf mit `bau.py`, das Ergebnis liegt in `~/mm_arbeit/NN/einheit_EE.pkl`.
6. **Zusammensetzen (`stueck.py zusammen`).** Felder im Gelände aller Einheiten zuerst, dann die Wandfelder. Nachbarn über die Grenzen der Einheiten kommen aus dem Raster (zwei Felder mit gemeinsamer Kante, zwischen denen keine 15 m Höhe fehlen). Dann Nebengipfel, Randlinie, Randfelder und die Ausgabe nach `FORMAT.md`.

## Eis, Firn und Gletscher (`bau.py`, `eis_und_gefahr`)

- **Untergrund.** Gletscher aus dem Gletscherarchiv (RGI). Darauf Eis unter der Schneegrenze der Konfig, Firn darüber. Helle Flächen im Bild ab 200 m unter der Schneegrenze sind Firn, auch ohne Gletscher. Bis 150 m neben einem Gletscher liegt Moräne.
- **Schwierigkeit im Eis** nach der Steilheit wie im Konzept: bis 30 Grad 1, bis 40 Grad 2, bis 50 Grad 3, bis 60 Grad 4, bis 75 Grad 5, bis 82 Grad 6, darüber 7. Unter 30 Grad geht man.
- **Bausteine.** Flacher Gletscher, Firnhang, Firngrat (auf Gratfeldern), Eiswand ab 50 Grad. Gletscherbruch, wo die Spalten Stufe 3 haben, Randkluft, wo eine liegt.
- **Vereister Fels.** Fels unter 70 Grad wird „Fels mit Schnee und Eis“ (Eis mindestens 2, Anteil 40 %), wenn er auf der Nordseite mehr als 100 m oder sonst mehr als 600 m über der Schneegrenze liegt. Felsgrate bleiben Fels.
- **Gestein.** Die Konfig kann eine Linie nennen, nördlich davon steht ein anderes Gestein mit anderer Festigkeit (hier Kalk nördlich, Gneis südlich, geschätzt). Der Steinschlag zählt nördlich mit der Festigkeit mehr (P103).

## Routen seit Stück 3.2 (`bau.py`, `routen_felder`)

- **Seit Schritt 4c.** Eine Route darf auf einem einzigen Feld liegen (Spitze des Lost Arrow Spire). Ein Weg, der im Modell durchgehend Gehgelände ist und in der Recherche I heißt, hat den Wert des Geländes (0) und gilt nicht als verdeckt. Quert ein schwerer Abschnitt (ab Fels 3) mitten drin einen Wanderweg, geht die Kette über die Felder daneben um den Weg herum (höchstens 12 Felder), sonst würde aus dem schmalen Weg ein Kletterfeld ohne Form. Liegt ein Wanderweg am Rand eines schweren Abschnitts, gehört er zum leichten Abschnitt daneben.

- **Wegpunkte.** Liegt ein Wegpunkt mehr als 40 m neben seiner Höhe, gilt das Gelände: er rückt an die nächste Stelle mit dieser Höhe (bis 600 m weit). Gibt es die Höhe dort nicht, fällt er weg. Beides steht in `offen` der Route.
- **Wege über das Gelände** (`verlauf: gelaende`) suchen sich von Wegpunkt zu Wegpunkt den leichtesten Weg über die Felder (steil ist teuer, Wandnetze und Wasser sehr). Eine gerade Linie liefe quer über jede Stufe.
- **Welcher Abschnitt zählt.** Je Feld der leichteste Abschnitt aller Routen darüber. Auf Gletscher und Firn zählt zuerst ein Abschnitt, der Eis nennt.
- **Kein Wert in der Recherche.** Nennt eine Route für Fels oder Eis keinen Wert, bleibt dort das Gelände, wie es ist, und die Route bekommt den Wert des Modells mit Vermerk.
- **Nicht zu trennen.** Hat die schwerste Stelle einer Route keinen Platz, weil alle ihre Felder auch auf einer leichteren Route liegen, ist ihre Linie im Modell nicht von dieser zu trennen. Sie bleibt ohne Felder im Datensatz (`ohne_linie`) und setzt keine Werte, genau wie Routen, von denen nur der Name belegt ist.
- **`gleich_wie`.** Derselbe Weg wie eine andere Route wird nur einmal gebaut, der Eintrag teilt deren Felder.

## Letzte Reste der Form (`bau.py`, `rest_aufloesen`)

Bleiben nach allen Runden einzelne Felder im Gelände zu schmal, zu lang oder zu hoch, läuft ein letzter Schritt mit bis zu 14 Runden. Er misst etwas strenger als die Prüfung, weil die dieselben Maße aus den gespeicherten Kacheln leicht anders misst.

- Breit genug, aber zu lang: der Länge nach in kurze Stücke teilen.
- Sonst Punkt für Punkt an die Felder daneben geben (nur über eine Kante). Ein Punkt kommt zu dem Nachbarfeld, das mit ihm zusammen unter 110 m Höhe bleibt. Wasser kommt nur zu Wasser. Ab der vierten Runde darf Land auch zu einem Weg oder Grat daneben, die sind von der Breite ausgenommen.
- In den letzten Runden kommt ein Rest als Ganzes zu einem Nachbarn, wenn das neue Feld alle Regeln einhält, sonst gehen seine Punkte an das größte Feld daneben.
- Hängt ein Rest nur an einem Wandnetz, gehört er dazu.

- Seit Schritt 4c gibt es einen Schlussschritt der Form (`form_retten` in `bau.py`, `retten` in `form.py`). Er misst genau wie die Prüfung. Ein Feld, das dann noch zu schmal, zu lang oder zu hoch ist, kommt mit einem oder zwei Nachbarn zusammen, und das Ganze wird neu geteilt (längs, quer, nach der Höhe oder nach Nähe). Angenommen wird nur eine Teilung, in der jedes Stück nachgemessen die Regeln hält und zusammenhängt. Das gilt auch in selbst gefundenen Wandnetzen. Wasser, Wege, Grate und Orte bleiben, wie sie sind. Danach wird noch einmal auf umschlossene Felder geprüft.
- Bei großen Stücken bleibt manchmal ein dünner Zipfel übrig, mit dem eine Einheit in die nächste ragt und für den es in der eigenen Einheit keine Lösung gibt. `stueck.py NN alle` legt ihn zur Einheit daneben und baut nur die betroffenen Einheiten noch einmal, höchstens fünfmal. Die Grenze des Stücks im Tal bleibt.

Was so nicht unterkommt, bleibt stehen und fällt in der Prüfung auf.

## Wandnetze in Schluchten und kleine Stufen (`bau.py`, `wandstueck`)

- Der Blick auf eine Wand beginnt am tiefsten Punkt vor ihr. In einer engen Schlucht steht man 16 m vor der Wand schon auf der Kante gegenüber, früher galt die Wand dann als zu Ende und blieb ohne Netz.
- Ausgewählt wird eine Wand ab 80 m Höhe samt rundem Fuß und runder Kante. Im Netz selbst reichen 65 m, sonst bliebe eine senkrechte Stufe von 70 bis 80 m ohne Netz und ohne brauchbare Felder.

## Nebengipfel (`nebengipfel.py`, P215)

Gerechnet auf 10 m (der höchste Punkt je Zelle). Für jeden Gipfel die Höhe über der Scharte zum nächsthöheren. Mit Namen in OpenStreetMap (höchstens 150 m entfernt) reichen 30 m, ohne Namen 100 m, er heißt dann nach seiner Höhe. Der Rand des Rasters gilt als höher als alles, damit kein Hang am Rand als Gipfel zählt. Jeder Nebengipfel gehört zum nächstgelegenen Ziel. Für ein schon gebautes Massiv trägt `nachtrag.py` Nebengipfel und Randlinie nach, ohne neu zu bauen.

## Neue Linien (`linien_suchen.py`, P136)

Sucht für einen Berg Linien aus den Feldern, je nach Können in Fels und Eis, Wissen und Charakter des Kletterers verschiedene. Die Beschreibung steht oben im Programm. Ergebnis der Probe in `recherche/massiv_NN/neue_linien.json`, der Blindprobe in `recherche/massiv_NN/blindprobe.json`.

## Steinschlag nach der Festigkeit (Schritt 4c, P103)

`steinlast` in `bau.py` lässt Steine aus Fels über 45 Grad bergab laufen (Formel aus `referenz/rechnung/stein.py`, dort am Goûter geeicht) und zählt, wie viel steiler Fels durch jede Stelle entwässert. Seit Schritt 4c zählt dabei, aus welchem Fels der Stein kommt. Getroffen je Stunde bei einem halben Hektar steilem Fels darüber: sehr brüchig 0,5 %, brüchig 0,12 %, normal 0,025 %, fest 0,005 %. Die Festigkeit kommt aus dem Gestein in der Konfig (`fest`, `nord_fest`, Flächen in Wandnetzen). Gerechnet wird für eine Bahn von 25 m Breite, so breit wie das Gitter der Eichung. `stein` steht in Prozent je Stunde. Anzeige Stufe 1 ab 0,01 %, 2 ab 0,04 %, 3 ab 0,12 % (so viel wie unter einem halben Hektar brüchigem Fels). Eine Stelle, die eine echte Route `gefahr: stein` nennt, hat mindestens Stufe 2, markant Stufe 3.

Nur den Steinschlag neu rechnen: `python3 verfahren/stueck.py NN steine`, danach `routen` und `zusammen`. Die Felder bleiben.

## Routen (Schritt 4c, Punkte 8 und 9)

- **Über Einheiten hinweg.** Jede Einheit baut das Stück einer Route, das in ihr liegt, `stueck.py` verbindet die Stücke (`routen_verbinden`).
- **Leichte Abschnitte** (höchstens 2 in Fels und Eis) suchen sich in großen Stücken den leichtesten Weg über die Felder, schwere folgen der Linie zwischen den Wegpunkten. Wo ein Abschnitt endet, sagt seine Höhe zusammen mit der Reihenfolge der Wegpunkte, weil viele Routen unterwegs auch bergab führen.
- **Eigene Linie.** Hat eine Route genau dieselben Felder wie eine andere am selben Berg, oder findet ihre schwerste Stelle keinen Platz, bekommt die schlechter belegte in ihren schweren Abschnitten eine Linie daneben (höchstens 60, 120, dann 250 m, ähnliche Länge und Steilheit). Geht das nicht, fällt sie aus der Karte. Was verschoben oder entfernt wurde, steht in `routen_bericht.json` bei den Arbeitsdaten und in `offen.md` des Massivs.
- **Wandwerte.** `stueck.py NN wandwerte` trägt für Wände, durch die eine echte Route führt, deren Wert mit Grund in die Konfig ein (`leichteste_frei`), wenn die Prüfung sie sonst nicht als Route in der Wand zählt.
- **Nur Routen neu.** `python3 verfahren/stueck.py NN routen`, danach `alle` und `zusammen`. Die Felder bleiben, das dauert wenige Minuten.

## Nachtragen ohne Neubau (Schritt 4d)

- **Routen.** `python3 verfahren/routen_nachtragen.py NN` vergleicht die Recherche mit `recherche_stand.json` und setzt nur ein, was neu, geändert oder weggefallen ist. Mit `--probe` schreibt es nichts. Es prüft vor dem Schreiben, bei einem Fehler bleibt die Karte, wie sie ist. Hat eine Karte noch keine `recherche_stand.json`, einmal `--stand GITSTAND` aufrufen, mit dem Stand, aus dem sie gebaut ist. Ein voller Bau legt die Datei selbst an.
- **Eigene Stelle.** Liegt die schwerste Stelle einer Route nur auf Feldern leichterer Routen, wird ein Feld zwischen den Linien geteilt. Geht das nicht, bekommt die Route eine Linie 12 bis 120 m daneben, mit Vermerk.
- **Haken.** Mit `--haken` gilt auf allen Feldern mit mehreren Routen der beste genannte Riss.
- **Wechten.** `python3 verfahren/wechten_nachtragen.py NN` rechnet nur neu, was unter Wechten liegt. Nötig für Karten, deren Gefahren vor dem 24.12.2026 14:10 Uhr gerechnet sind. Braucht die Arbeitsdaten des Baus.
- **Danach** einmal `pruefen.py` und `widerspruch.py`.

## Verlauf einer Wandroute berichtigen (KARTEN-S 3, 31.12.2026)

Ohne Neubau. In `verfahren/verlauf/` steht je Route eine Zeile mit Grundlage und Punkten (Höhe und seitlicher Abstand in Metern, von vorn gesehen rechts positiv, oder die Linie einer Nachbarroute). `python3 verfahren/linien_verlauf.py ORDNER` legt Linie, Felder, Abschnitte, Wegpunkte, berühmte Stellen, Lager und Pendel um, Gefahren und Feldnummern bleiben. Routen, die gerade bleiben, haben dort ihren Grund. Wird eine Karte neu gebaut, muss das Programm danach noch einmal laufen. `gerade_linien.py` zählt, was gerade ist, `direttissima_liste.py` misst, was als Direttissima gilt.

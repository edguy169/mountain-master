# Format der Massivdaten (gilt für alle Massive)

Festgelegt am Everest, Stand v1. Ansicht (`ansicht/`) und Verfahren (`verfahren/`) halten sich beide genau daran. Wer das Format ändert, ändert diese Datei, die Ansicht und das Prüfprogramm im selben Zug.

Alle Längen in Metern. Koordinaten im UTM-Netz der Gegend. Lokale Koordinaten zählen ab der linken oberen Ecke des Massivs, x nach Osten, y nach Süden, z ist die Höhe über dem Meer. Alle Binärdateien sind Little Endian.

## Ordner

```
massive/index.json                       Liste aller fertigen Massive für die Auswahl in der Ansicht
massive/massiv_NN_name/massiv.json       Kopf
massive/massiv_NN_name/felder.json       Beschreibung der Spalten, Verzeichnis der Abkürzungen, Hütten
massive/massiv_NN_name/felder.bin        Die Spalten selbst, eine nach der anderen
massive/massiv_NN_name/nachbarn.json     Kopf der Nachbarliste
massive/massiv_NN_name/nachbarn.bin      Paare von Feldern
massive/massiv_NN_name/routen.json       Alle Routen
massive/massiv_NN_name/orte.json         Gipfel, Scharten, Hütten, Lagerplätze, markante Stellen
massive/massiv_NN_name/offen.md          Was geschätzt ist und was fehlt
massive/massiv_NN_name/gelaende/         Kacheln mit Höhen, Feldkarte und Bild
```

`name` ist klein geschrieben, ohne Umlaute und Leerzeichen, zum Beispiel `massiv_01_everest`.

## massive/index.json

```
[{"nr":1,"ordner":"massiv_01_everest","name":"Everest-Gegend, Khumbu","art":"Massiv","welle":1,
  "felder":123456,"routen":79,"mb":41.2,"version":1}]
```

## massiv.json

```
{"format":1,"nr":1,"name":"Everest-Gegend, Khumbu","ordner":"massiv_01_everest","art":"Massiv","version":1,
 "epsg":32645,"ursprung":[x_utm_links, y_utm_oben],"groesse":[breite_m, hoehe_m],
 "zmin":2500.0,"zmax":8849.0,
 "halbkugel":"N","hauptwind_grad":270,"baumgrenze":4000,"schneegrenze":5600,
 "raster":{"res":10.0,"nx":4400,"ny":4400},
 "pyramide":{"kachel":512,"stufen":[{"stufe":0,"res":80.0,"nx":550,"ny":550}, ... ,{"stufe":3,"res":10.0,"nx":4400,"ny":4400}],
             "vorhanden":{"0":[[0,0],[1,0],...],"1":[...]}},
 "bild":{"res":10.0,"bis_stufe":3,"quelle":"Sentinel-2 L2A","datum":"2019 bis 2025, Oktober und November"},
 "waende":[{"name":"Lhotse Südwand","mitte":[x,y,z],"blick_grad":0,"breite":4000,"hoehe":3300}],
 "felder":123456,"routen":79,
 "quellen":[{"was":"Höhen","name":"NASA HMA 8 m","anteil":0.93,"datum":"2002 bis 2016"},{"was":"Höhen","name":"Copernicus GLO-30"}, ...],
 "hinweise":["Copernicus (ESA, DLR, Airbus)", ...]}
```

- `raster` ist das feinste Gitter. Darauf sind die Felder gerechnet. Punkt (i, j) liegt bei x = i mal res, y = j mal res.
- `blick_grad` einer Wand ist die Richtung, in die man schaut, wenn man vor der Wand steht (0 heißt, man schaut nach Norden, also auf eine Südwand).

## Kacheln in gelaende/

Das Gelände liegt als Pyramide vor. Stufe 0 ist die grobe Übersicht des ganzen Massivs, jede weitere Stufe ist doppelt so fein, die letzte ist das feinste Gitter. Eine Kachel hat 512 mal 512 Zellen und speichert 513 mal 513 Punkte (die letzte Zeile und Spalte gehört auch der Nachbarkachel, so gibt es keine Naht). Kachel (X, Y) der Stufe S beginnt bei Punkt (X mal 512, Y mal 512) des Gitters dieser Stufe. Am Rand des Massivs ist die Kachel mit dem Randwert aufgefüllt (Höhe und Feldnummer des letzten echten Punkts). Feine Stufen dürfen Löcher haben, wo es nichts Feines zu zeigen gibt (`vorhanden` listet je Stufe die Kacheln als [spalte, zeile]). Stufe 0 ist immer vollständig und so grob gewählt, dass das ganze Massiv in höchstens 2 mal 2 Kacheln passt. Hat eine Stufe eine Kachel, dann gibt es auch alle ihre Vorfahren in den gröberen Stufen.

Je Kachel bis zu zwei Dateien

- `gelaende/S_X_Y.mmk` (S Stufe, X Spalte, Y Zeile), gzip, Inhalt
  - 16 Byte Kopf, `MMK1`, u2 n (513), u2 frei, f4 z0, f4 zschritt
  - n mal n u2 Höhen, z = z0 + wert mal zschritt, zeilenweise von Nord nach Süd. Vor dem Packen je Zeile als Differenz zum linken Nachbarn gespeichert (erster Wert der Zeile als Differenz zum ersten Wert der Zeile darüber, der allererste Wert unverändert), modulo 65536
  - n mal n u4 Feldnummern, zeilenweise, ohne Differenz. Jeder Punkt hat eine Feldnummer, 4294967295 kommt nie vor (das wäre eine Lücke)
- `gelaende/S_X_Y.jpg`, Satellitenbild der Kachel, 512 mal 512 Bildpunkte (1024 mal 1024, wenn das Bild feiner ist als das Gitter der Stufe), deckt genau die 512 mal 512 Zellen. Es gibt sie nur bis zu der Stufe, deren Gitter so fein ist wie das Bild (`bild.bis_stufe` in massiv.json). Feinere Kacheln benutzen den passenden Ausschnitt aus dem Bild ihres Vorfahren.

In gröberen Stufen ist die Feldnummer die des Punkts an derselben Stelle im feinsten Gitter.

## felder.json und felder.bin

```
{"n":123456,
 "spalten":[{"name":"x","typ":"f4","von":0,"einheit":"m","herkunft":"gemessen"},
            {"name":"steil","typ":"u1","von":493824,"einheit":"Grad","herkunft":"gemessen"}, ...],
 "verzeichnis":{"art":["Wanderweg","Gehgelände","Klettern","Wasser"],"baustein":[...20...],"boden":[...],
                "gestein":[...],"fest":["fest","normal","brüchig","sehr brüchig"],"herkunft":["gemessen","belegt","berechnet","geschätzt"]},
 "huetten":{"4711":{"name":"...","baujahr":1930}}}
```

`von` ist die Stelle in felder.bin in Byte, jede Spalte hat n Werte. Typen u1, u2, u4, i2, f4. Spalten (Reihenfolge frei, Namen fest)

| Name | Typ | Inhalt |
|---|---|---|
| x, y, z | f4 | Mittelpunkt lokal |
| steil | u1 | mittlere Steilheit in Grad (0 bis 90) |
| steil_leicht, steil_schwer | u1 | leichteste und steilste Stelle im Feld (30 und 90 Prozent) |
| richtung | u1 | Himmelsrichtung in Schritten von 2 Grad (0 Nord, 45 Ost), 255 flach |
| flaeche | f4 | echte Fläche in m² (schräg gemessen) |
| zmin, zmax | f4 | tiefster und höchster Punkt |
| art | u1 | 0 Wanderweg, 1 Gehgelände, 2 Klettern, 3 Wasser |
| baustein | u1 | Nummer im Verzeichnis (20 Bausteine aus dem Konzept) |
| boden | u1 | Nummer im Verzeichnis (Fels, Geröll, Wiese, Wald, Firn, Eis, Moräne, Wasser, Weg, Sand). Neue Böden kommen immer hinten dran. Sand gibt es seit dem 24.12.2026, ältere Karten haben nur die ersten neun und bleiben gültig. Fester Wüstenboden zählt als Geröll oder Weg |
| gletscher | u1 | 0 oder 1 |
| gestein | u1 | Nummer im Verzeichnis |
| griffe | u1 | 1 Henkel bis 5 spiegelglatt, 0 wenn nicht gebraucht |
| fest | u1 | 0 fest, 1 normal, 2 brüchig, 3 sehr brüchig |
| fels, eis | u1 | Wert 0 bis 10, 0 heißt wird nicht gebraucht |
| haken | u1 | Wie gut man hier mit Haken klettern kann. 0 braucht keine oder nicht bekannt, 1 gute Risse, 2 dünne Risse, 3 kaum Risse, 4 glatt, nur mit Bohrhaken. Das Spiel macht daraus Wert und Zeit (Konzept, „Klettern mit Haken“) |
| anteil_eis | u1 | Anteil Eis in Prozent bei Mixed, sonst 0 oder 100 |
| lager | u1 | 0 Sitzbiwak, 1 Notbiwak, 2 enger Platz, 3 guter Platz |
| law_hang | u4 | Nummer des Lawinenhangs, zu dem das Feld gehört, 0 keiner |
| law_1 bis law_4 | u2 | wie viele Hänge das Feld bei Stufe 1 bis 4 treffen |
| law_richtung | u1 | Woher die Lawinen kommen, je zwei Bit für Nord, Ost, Süd und West (Bit 0/1, 2/3, 4/5, 6/7): 0 nichts, 1 wenig, 2 mehr, 3 am meisten, im Verhältnis 1 zu 3 zu 9. Auf älteren Karten steht nur 0 oder 1, dann verteilt es sich gleich. `gefahr_neu.py anteile` trägt es ein |
| law_wand | u1 | 1, wenn es darunter über eine Felswand geht |
| serac | f4 | Treffer je Tag durch Eisschlag |
| stein | f4 | Steinschlag, getroffen je Stunde in Prozent (0,12 heißt 0,12 %), Tagesmittel, ungefroren. Nach der Festigkeit des Felses, aus dem die Steine kommen (P103) |
| spalten | u1 | 0 keine, 1 wenige, 2 viele, 3 sehr viele (überwiegender Wert im Feld, aus `werkzeug/spalten.py`) |
| spalten_richtung | u1 | Richtung, in der die Risse laufen, in Schritten von 1 Grad als Kompassrichtung 0 bis 179 (0 Nord-Süd, 90 Ost-West), 255 keine |
| randkluft | u1 | 0 oder 1 |
| h_spalten | u1 | 0 gemessen, 3 geschätzt, 1 von Hand nach Satellitenbild ergänzt |
| grat | u1 | 1, wenn das Feld oben auf einem Grat oder einer Kante liegt, sonst 0. Nur nach der Form des Geländes, nie nach der Wechte |
| wechte | u1 | 0 keine, 1 klein, 2 mittel, 3 groß. Nur an Feldern mit grat=1, sonst 0 |
| wechte_richtung | u1 | Richtung, in die sie überhängt, in Schritten von 2 Grad als Kompassrichtung 0 bis 179 (0 Nord, 45 Ost, 90 Süd, 135 West), 255 keine |
| wechte_mittel, wechte_gross | u1 | wie viele Gratfelder mit mittlerer und großer Wechte von oben auf dieses Feld fallen können |
| gefahr_law, gefahr_stein, gefahr_serac | u1 | Stufe 0 bis 3 für die Anzeige (Dichte der Muster) |
| routen | u2 | Zahl der echten Routen über das Feld |
| h_griffe, h_fels, h_eis, h_fest, h_gestein, h_lager, h_wechte | u1 | Herkunft je Angabe (0 gemessen, 1 belegt, 2 berechnet, 3 geschätzt) |

Die Schwierigkeit eines Felds für Farbe und Zahl ist der höhere Wert aus fels und eis. Bei art 0, 1 und 3 sind beide 0.

## nachbarn.json und nachbarn.bin

`nachbarn.json` ist `{"n":paare,"satz":12}`. In nachbarn.bin je Paar u4 a, u4 b (a kleiner b), u2 Weglänge von Mitte zu Mitte in m (höchstens 65535), i2 Höhenunterschied z(b) minus z(a) in m. Sortiert nach a, dann b. Jedes Paar steht einmal.

## routen.json

```
[{"id":"alte Kennung oder MM_NEU_...","ziel":"OBJ_...","name":"Südostgrat (Normalweg Nepal)","jahr":1953,
  "erstbegeher":"Hillary, Tenzing","art":"ROUTE oder ATTEMPT","wichtig":"A",
  "grad_original":"PD+ / AD, 45 Grad","grad_uiaa":"II","wert_fels":2,"wert_eis":3,
  "stufe":"A","laenge_m":10400,"hoehenmeter":3500,
  "felder":[12,13,57, ...],
  "wegpunkte":[{"name":"Basislager","x":1,"y":2,"z":5360,"lat":28.0,"lon":86.85,"genau":"belegt"}],
  "abschnitte":[{"name":"Khumbu-Eisbruch","von":5400,"bis":6000,"baustein":"Gletscherbruch","fels":0,"eis":4,"markant":true,"felder_von":0,"felder_bis":14}],
  "linie":[[x,y,z], ...],
  "quellen":["https://..."],"offen":"..."}]
```

`felder` ist die Kette vom Einstieg bis zum Gipfel, aufeinanderfolgende Felder sind Nachbarn. `linie` ist der genaue Weg für die Anzeige (höchstens rund 400 Punkte). `stufe` A belegt, B teilweise belegt, C geschätzt.

## orte.json

```
[{"art":"gipfel|scharte|huette|lager|markant|ort","name":"Mount Everest","x":1,"y":2,"z":8849,"feld":123,
  "hoehe_echt":8849,"hoehe_modell":8841,"baujahr":null,"abriss":null,"lager":3,"quelle":"...","herkunft":"belegt"}]
```

`baujahr` und `abriss` sind Jahre. Im Jahr des Abrisses steht eine Hütte noch, danach nicht mehr. Fehlt `abriss`, steht sie bis heute.

## Prüfung

`python3 verfahren/pruefen.py NN` liest alles über genau dieses Format ein und meldet nach Abschnitt 8 der Regeln. Fertig ist ein Massiv nur bei `FERTIG: ja`.

## Ergänzungen seit dem Bau des Yosemite-Tals (17.12.2026)

- **Wandnetz von vorn.** `massiv.json` nennt unter `wandnetze` die Kürzel. Je Wand gibt es `waende/KURZ.mmw` (gzip): `MMW1`, u4 Länge des Kopfs, Kopf als JSON (`name`, `kurz`, `nu`, `nv`, `ds`, `dh`, `h0`, `s0`, `felder_von`, `felder`), dann je Punkt des Wandrasters (nv Zeilen von unten nach oben, nu Säulen entlang des Wandfußes) f4 x, f4 y, u1 gültig, u4 Feldnummer, u1 Steilheit. Die Höhe eines Punkts ist `h0 + zeile mal dh`, seine Säule liegt bei `s0 + spalte mal ds` Metern ab dem Nullpunkt der Fußlinie. Felder ab `felder_von` gehören zum Wandnetz.
- **Wandmaske.** `gelaende/maske.png` (ein Bildpunkt je Gitterpunkt) zeigt, wo ein Wandnetz das Gelände von oben ersetzt. In den Kacheln tragen diese Punkte die Feldnummer des nächsten Wandpunkts.
- **Ansichten.** `waende` in `massiv.json` hat je Eintrag zusätzlich `wand` (Kürzel) und `s` (von, bis in Metern entlang der Fußlinie).
- **Routen.** Zusätzlich `wand` (Kürzel) und `linie_wand` (Paare aus Säule in Metern und Höhe) für die Wand von vorn.
- **Felder.** Zusätzliche Spalten `wand` (0 Gelände, sonst Nummer des Wandnetzes plus 1) und `h_haken`.
- **Pyramide.** `pyramide.z0` und `pyramide.zschritt` stehen auch im Kopf.
- **Im Artifact** liegen `.bin`, `.mmk` und `.mmw` verlustfrei als PNG vor (`ansicht/packen.py`, drei Byte je Bildpunkt, die ersten vier Byte sind die Länge, gzip ist dort schon ausgepackt). Die Ansicht liest beide Fassungen.

## Ergänzungen seit den Wandnetzen für alle hohen Wände (17.12.2026)

- **Alle Wandnetze in einer Datei.** Ein Massiv kann Hunderte Wandnetze haben. Sie stehen deshalb zusammen in `waende/netze.mmw` (gzip), der Name steht in `massiv.json` unter `wandnetze_datei`. Aufbau: `MMW2`, u4 Länge des Kopfs, Kopf als JSON mit einer Liste der Netze (`name`, `kurz`, `nu`, `nv`, `ds`, `dh`, `h0`, `s0`, `felder_von`, `felder`, `von`, `selbst`), danach die Blöcke der Netze hintereinander. `von` ist der Anfang des Blocks in Byte hinter dem Kopf, `selbst` sagt, ob das Verfahren die Wand selbst gefunden hat. Ein Block ist wie bisher aufgebaut (X, Y als f4, vorhanden als u1, Feldnummer als u4, Steilheit als u1, je Punkt). Einzelne `waende/KURZ.mmw` gibt es nicht mehr.
- **Wandmaske mit zwei Stufen.** In `gelaende/maske.png` heißt 255, dass die Ansicht das Gelände darunter ausblendet, und 160, dass der Punkt nur zu einem Wandnetz gehört (schmale Wände und Ränder). Alles ab 128 trägt in den Kacheln die Feldnummer des nächsten Wandpunkts.
- **Felder.** Die Spalte `wand` ist jetzt u2, weil es mehr als 254 Wandnetze geben kann. `zmin` und `zmax` gehen von der tiefsten bis zur höchsten Kante des Felds.
- **Ansichten.** In `waende` in `massiv.json` stehen nur Wände von Hand und selbst gefundene Wände ab 2.500 Punkten.
- **Bilder von vorn für selbst gefundene Wände.** Ein selbst gefundenes Netz zeigt nur sein eigenes Stück der Wand. Für die Ansicht von vorn gibt es deshalb je gelisteter Wand ein Bild in `waende/ansichten.mmw` (gzip), der Name steht in `massiv.json` unter `ansichten_datei`, und der Eintrag der Wand in `waende` nennt unter `bild` die Nummer. Aufbau: `MMA1`, u4 Länge des Kopfs, Kopf als JSON mit einer Liste (`name`, `wand`, `nu`, `nv`, `ds`, `dh`, `h0`, `s0`, `von`), danach je Bild die Feldnummer je Punkt als u4 (4294967295 heißt Himmel oder unter dem Boden) und die Steilheit als u1. Das Bild ist ein Raster wie das Wandnetz, aber rundherum größer. Es zeigt das eigene Netz und dazu aus derselben Richtung die Nachbarnetze und das Gelände. Felder und Netze ändert es nicht.
- **Weitab und Felsfarbe.** Felder haben zusätzlich die Spalte `weitab` (u1, 1 heißt großes Feld weitab von allem, was jemand begeht). `massiv.json` hat `felsfarbe` (drei Zahlen von 0 bis 1), die Grundfarbe für steilen Fels aus dem hellen Fels im Satellitenbild rund um die Wände. Die Ansicht malt Wandnetze und steiles Gelände damit und mit einer eigenen Felsstruktur, am Rand eines Wandnetzes geht das Bild über rund 25 m darin über.
- **Routen und Orte seit Schritt 3.** `wand` in `routen.json` kann `null` sein (Route über das Gelände), `linie_wand` ist dann leer. Orte in `orte.json` können `dienst` haben (`strasse`, `weg`, `zeltplatz`, `unterkunft`, `rettung`, `einkauf`).
- **Abschnitte und Felder.** `felder_von` bis `felder_bis` eines Abschnitts sind genau die Glieder der Kette `felder`, die zu ihm gehören, ohne Überlappung. Hat ein Abschnitt kein eigenes Feld, ist `felder_bis` gleich -1.
- **Abseilstellen.** Ein Abschnitt in `routen.json` kann `"abseilen": true` haben, dazu `hoehe_m` (Höhe in Metern), `unten` und `oben` (je x, y, z). `fels` ist dort 0. Die Felder `felder_von` bis `felder_bis` behalten ihre eigene Schwierigkeit, sie zählen in `wert_fels` der Route nicht mit und nicht als Felder einer echten Route (Spalte `routen`). Abseilen kann man von jeder Stelle, hinauf muss man das Feld klettern.

## Ergänzungen seit dem ersten Stück mit Nachbarn (Stück 3.2, 21.12.2026)

- **Stück statt Rechteck (P312).** `massiv.json` hat `stueck` mit `nr`, `gebiet` (Bild in der Größe des Rasters, weiß ist das Stück, `null` heißt das ganze Raster), `rand` (`rand.json`), `rand_felder` (`rand.bin`), `flaeche_km2`, `einheiten`, `nebengipfel`. Kacheln gibt es nur dort, wo das Stück oder sein 2 km breiter Streifen der Nachbarn liegt (`pyramide.vorhanden`). Im Streifen stehen Höhen, aber keine Felder, die Feldnummer ist dort 4294967295.
- **`rand.json`.** `stueck`, `regel`, `flaeche_km2`, `flaeche_liste_km2`, `streifen_km`, `linie` (geschlossene Liste aus Breite, Länge, Höhe), `nachbarn` (je Nachbarstück `stueck`, `name`, `gebaut`, `felder`), `felder_ohne_nachbarstueck`, `felder`, `satz` 12.
- **`rand.bin`.** Je Randfeld 12 Byte: u4 Feld, u2 Nachbarstück (Platz in `nachbarn` ab 1, 0 heißt dort liegt kein Stück), u2 frei, u4 Nachbarfeld im Nachbarstück. Solange das Nachbarstück nicht gebaut ist, steht 4294967295. Randfeld ist jedes Feld, das an die Grenze des Stücks oder an den Rand des Rasters stößt.
- **Nebengipfel (P215).** In `orte.json` als `gipfel` mit `nebengipfel_von` (Ziel, zu dem er gehört), `schartenhoehe` und `hoehe_karte` (Höhe aus OpenStreetMap, wenn es eine gibt). In `daten/massivliste.json` stehen sie als Ziele mit `nebengipfel_von`, `schartenhoehe`, `benannt` und `stueck`.
- **Wandnetze in mehreren Dateien.** Ein großes Stück hat statt `wandnetze_datei` die Liste `wandnetze_dateien` (je Einheit eine Datei im Format MMW2) und `wandnetze_liste` (je Netz `kurz`, `datei`, `ort`, `felder_von`, `felder`). Der Kopf jedes Netzes hat zusätzlich `datei`, `einheit` und `ort`. Die Bilder von vorn stehen in `ansichten_dateien`, `ansichten_von` nennt die erste Bildnummer je Datei. `maske_ansicht` ist die Maske auf 10 m für die Ansicht, `maske` bleibt in voller Auflösung für die Prüfung.
- **Routen.** `ohne_linie: true` heißt, nur der Name ist belegt oder die Linie ist geraten: `felder`, `linie`, `wegpunkte` und `abschnitte` sind leer, die Route setzt keine Werte. `gleich_wie` nennt die Route, deren Felder der Eintrag teilt. Aus der Recherche übernommen sind `vor_1963`, `jahr_genau`, `endet_unter_gipfel`, `mixed`, `rang_bis_1962`, `frei_bis_1962`, `linie_art`.
- **Orte.** `lager` ist nur noch die Zahl 0 bis 3. Nennt die Recherche dort den Schlüssel einer Unterkunft, steht er in `unterkunft`.
- **`bau`** in `massiv.json`: `sekunden`, `speicher_mb` und je Einheit Felder, Zeit und Speicher.
- **Im Artifact** zerlegt `ansicht/packen.py` Dateien über 20 MB in Teile (`name.0.png`, `name.1.png`), die Zahl der Teile steht in `teile.json`.

## Ergänzungen seit Schritt 4c, Karten kleiner (21.12.2026)

Packen und Entpacken stehen an drei Stellen, die gleich rechnen: `verfahren/packung.py` (Verfahren, Prüfung, Proben in Python), `spiel/kern/Daten/Packung.cs` (Spiel) und `ansicht/app.js` (Ansicht). Werte, Felder und Nachbarn sind nach dem Entpacken Byte für Byte dieselben wie vorher. Nur das Gelände der Ansicht ist im flachen Land gröber.

- **Byteebenen.** Eine Reihe von Zahlen mit k Byte je Wert steht als k Ebenen hintereinander: erst das niedrigste Byte aller Werte, dann das nächste. Das packt gzip viel besser.
- **Zickzack.** Zahlen mit Vorzeichen stehen als Zahl ohne Vorzeichen: 0, -1, 1, -2, 2 ... als 0, 1, 2, 3, 4 ...
- **`felder.mmf`** (gzip) statt felder.bin. `MMF1`, u4 n, dann je Spalte in der Reihenfolge von `felder.json` ihre Byteebenen (f4 als die 4 Byte seines Bitmusters, i2 als die 2 Byte). `felder.json` nennt sie unter `datei`. `von` zählt weiter wie im alten felder.bin, Entpacken ergibt genau dessen Bytes. Ohne `datei` liegt noch ein felder.bin daneben.
- **`nachbarn.mmn`** (gzip) statt nachbarn.bin. `MMN1`, u4 m (Paare), dann je eine Reihe in Byteebenen: a als Abstand zum a des Paars davor (u4), b minus a (u4), Weglänge (u2), Höhenunterschied im Zickzack (u2). `nachbarn.json` nennt sie unter `datei`. Entpackt genau das alte nachbarn.bin.
- **Wandnetze MMW3** (gleiche Dateinamen). Kopf wie MMW2, `von` zählt in den entpackten Blöcken. Dahinter für alle Netze der Datei hintereinander je eine Reihe in Byteebenen: X, Y, gültig, Feld, Steilheit. X und Y sind das Bitmuster der Kommazahl als Differenz zum Punkt darunter (die unterste Zeile zum linken Nachbarn), im Zickzack und mit Überlauf wie in 32 Bit, also verlustfrei. Feld als Differenz zum linken Nachbarn derselben Zeile. Entpackt ergibt das genau die Blöcke von MMW2. Die Bilder von vorn (MMA1) bleiben, wie sie sind, sie lassen sich so nicht kleiner machen.
- **Kacheln MMK2, Gelände in Stufen.** Kopf wie MMK1, aber `MMK2`, und das freie u2 heißt `art`. Art 0 (immer in Stufe 0): Höhen als Differenz zum linken Nachbarn wie in MMK1, aber in Byteebenen. Art 1 (ab Stufe 1): die Elternkachel (Stufe darüber, Kachel X/2, Y/2) wird im Ausschnitt ab Punkt ((X mod 2) mal 256, (Y mod 2) mal 256) mit 257 mal 257 Punkten ganzzahlig verdoppelt. Gerade Punkte übernehmen den Wert, dazwischen gilt (a+b+1)/2 und (a+b+c+d+2)/4, jeweils abgerundet. Gespeichert ist je Punkt nur, was zu dieser Vorhersage dazukommt, im Zickzack als u2 in Byteebenen. Wo ein Punkt die Stufe nicht braucht, ist das 0, dort zeigt die Ansicht die Höhe der groben Stufe, ohne Naht und ohne Sprung. Dahinter stehen wie bisher n mal n u4 Feldnummern, im feinsten Gitter genau wie vorher. Wer eine Kachel liest, braucht deshalb ihre Elternkacheln (`packung.Kacheln` und `holQ` in der Ansicht merken sie sich). `pyramide.format` ist `MMK2`, `pyramide.gelaende_stufen` nennt den Anteil fein, mittel und grob im Stück und je Stufe den Anteil der Punkte ohne eigene Höhe.
- **Welche Stufe ein Punkt braucht** (`packung.stufen_masken` und `stufen_bedarf`). Fein (volle Auflösung) ist alles steiler als 30 Grad, jedes Wandnetz mit 40 m Rand (Wandfuß), Wege, Kletterfelder und Felder mit echten Routen, 50 m um jede Routenlinie, 150 m um Hütten, Lager, Gipfel, Scharten und Orte, dazu überall 10 m Rand. Mittel (doppelt so grob) sind 100 m Übergang um alles Feine und die Gletscher. Grob (viermal so grob, 20 m bei 5 m) ist alles andere, also Talboden, Wald, Almen und das flache Land bis zum Fuß der Berge. Im Streifen der Nachbarn ist Steiles mittel, alles andere grob. Weicht die grobe Höhe mehr als 2 m von der echten ab, wird der Punkt mittel, weicht die mittlere mehr als 1 m ab, fein.
- **Im Artifact** liegen auch `.mmf` und `.mmn` entpackt als PNG.
- **Raster beim Neubau.** Gibt es das Massiv schon, übernimmt `laden.py` dessen Gitter (Ursprung und Größe), damit die Felder an derselben Stelle bleiben.
- **Routen über mehrere Einheiten (24.12.2026).** Eine Route, die an einer Hütte in einer anderen Einheit beginnt als ihr Berg, steht ganz in der Karte. Jede Einheit baut ihr Stück, `stueck.py` verbindet sie.
- **`folgt` in `routen.json` (P336).** Leichtester Weg und üblicher Abstieg, die einer Route folgen, sind keine eigenen Routen. Ihr Eintrag nennt unter `folgt` die Kennung dieser Route, `felder`, `linie`, `linie_wand`, `wegpunkte` und `abschnitte` sind leer. Spiel und Ansicht nehmen beides von der Route. `gleich_wie` und `ohne_linie` schreibt das Verfahren nicht mehr. Zwei Routen am selben Berg haben nie genau dieselben Felder, `widerspruch.py` meldet das als Fehler.
- **`verlauf` in `routen.json` (seit 31.12.2026).** `"verlauf":"unbekannt"` heißt, die Linie ist nur ein Platzhalter, niemand hat nachgesehen, wie die Route in echt geht. Klettern kann man sie, als schon gemachte Direttissima zählt sie nicht. Fehlt die Angabe, gilt die Linie. Quelle ist `verfahren/verlauf/`, geschrieben von `verfahren/karten_angaben.py`.
- **`pendel` in `routen.json` (P346, seit 24.12.2026).** Wo eine Route hinüberpendelt, hat sie eine Liste `pendel`, je Eintrag `{"glied":24,"name":"King Swing","seitlich_m":30,"tiefer_m":15}`. `glied` ist die Stelle des Stands in `felder` (ab 0 gezählt), das nächste Feld der Kette ist das Ziel. Nur an dieser Stelle dürfen zwei Felder der Kette sich nicht berühren. `name` ist `null`, wenn das Pendel keinen eigenen Namen hat. Die Wand am Stand hat mindestens 60 Grad, `seitlich_m` ist höchstens 30, das Ziel liegt tiefer, `pruefen.py` prüft das. Routen ohne Pendel haben das Feld nicht, ältere Karten laden unverändert. In der Recherche steht dieselbe Liste mit den Namen der beiden Wegpunkte statt des Glieds, `{"von":"Boot Flake","nach":"Eagle Ledge nach dem King Swing","name":"King Swing","seitlich_m":30,"tiefer_m":15,"genau":"..."}`. In die Karte kommt sie mit `routen_nachtragen.py`, auch nach einem Neubau.
- **`leichteste_frei_netz` in der Konfig** schreibt `stueck.py NN wandwerte` selbst (Wert einer echten Route durch eine Wand, je Einheit und Netz). Derselbe Wert steht mit Grund unter `leichteste_frei`.

## Abenteuer (24.12.2026, P331, Vorschlag aus dem Bau der Südpolkarte)

Für die 21 langen Durchquerungen ohne Klettern. Keine Felder, keine Wände, nur grobes Gelände, eine Linie und was an ihr liegt. An den Bergkarten ändert sich nichts. Gebaut mit `verfahren/landschaft/suedpol/abenteuer.py`, geprüft mit `pruefen_karte.py` im selben Ordner (nicht mit `pruefen.py` und `widerspruch.py`).

```
abenteuer_KURZ/karte.json      Kopf
abenteuer_KURZ/route.json      Linie, Abschnitte, Gefahren, Stationen, Rekorde
abenteuer_KURZ/gelaende.mma    Höhe, Untergrund und Spalten
abenteuer_KURZ/offen.md        Was geschätzt ist
abenteuer_KURZ/pruefung.txt    Ergebnis der Prüfung
```

Der Ordner liegt neben den Massiven. In `index.json` steht `"art":"Abenteuer"`, `felder` ist 0, dazu `laenge_km`. Wer nur Berge lesen kann, überspringt diese Einträge.

**karte.json.** `nr` (aus `daten/massivliste.json`), `kurz`, `ziel`, `name`, `version`, `netz.proj4` (Kartennetz, Norden oben, über 75 Grad Breite vom Pol aus, sonst flächentreu um die Mitte der Route), `ursprung` (Ecke links oben), `raster` (`res`, `nx`, `ny`), `streifen_m` (so weit reicht die Karte links und rechts der Route), `zmin`, `zmax`, `gelaende`, `verzeichnis` (`boden`, `gefahren` als Kürzel und Name, `spalten`, `spalten_quelle`), `quellen`, `bau`. Lokale Koordinaten wie bei den Massiven, x nach Osten, y nach Süden ab der Ecke links oben, in Metern. In langen Karten sind Strecken bis zu wenigen Prozent verzerrt, deshalb gelten für Wege immer die Kilometer der Linie.

**gelaende.mma.** `MMA2`, u4 Länge des Kopfs, Kopf als JSON (`kachel` 64, `z0`, `zschritt`, `kacheln` als Liste aus Spalte, Zeile, Anfang und Länge in Byte hinter dem Kopf), dann je Kachel ein eigener gzip-Block. So lädt das Spiel nur, was um die eigene Position liegt. Eine Kachel hat 65 mal 65 Punkte, die letzte Zeile und Spalte gehört auch der Nachbarkachel. Kacheln gibt es nur im Streifen um die Route und um die Stationen, bei sehr langen Wegen ist der Streifen schmaler. Inhalt je Kachel

- Höhen als u2, z = z0 + wert mal zschritt, als Differenz zum linken Nachbarn (erster Wert der Zeile zur Zeile darüber, der allererste unverändert), modulo 65536, in Byteebenen
- Untergrund als u1, Nummer in `verzeichnis.boden`
- Spalten als u1, unten die Stufe 0 bis 3, darüber (mal 16) die Herkunft 0 kein Eis, 1 gemessen, 2 nach der Steilheit geschätzt, 3 nach der Recherche gesetzt

**route.json**

- `punkte`, spaltenweise, höchstens ein Rasterschritt Abstand: `x`, `y`, `z`, `km`, `lat`, `lon`, `spalten`, `spalten_quelle`. `km` sind die Kilometer aus der Recherche, also mit allen kleinen Umwegen. Die eigene Position und das Tagesziel findet das Spiel damit über die Kilometer.
- `wegpunkte` mit `art` (`start`, `punkt`, `depot`, `ziel`), `km`, `punkt` (Platz in der Linie), `ab_jahr` bei Depots, `berichtigt` mit Grund, wenn die Recherche nicht zum Gelände passte.
- `abschnitte` ohne Lücke, `punkt_von` bis `punkt_bis` (der Endpunkt ist der Anfang des nächsten), `boden` (Wortlaut der Recherche, danach geht das Tempo), Höhen, `aufstieg_m`, `abstieg_m`, `spalten_anteil`, `gefahren` als `art` (Kürzel), `stufe` 1 leicht bis 3 schwer und `text`.
- In Abschnitten auf dem Wasser zählt kein Aufstieg. Steht in `karte.json` unter `bau` `km_nach_linie: true`, sind die Kilometer von Wegpunkten und Abschnitten nach der gefundenen Linie neu verteilt, weil Wegpunkte verschoben wurden. Die Gesamtlänge bleibt.
- `stellen`, einzelne belegte Stellen mit eigener Gefahr innerhalb der Abschnitte, mit Quelle.
- `stationen` mit `baujahr`, `abriss` (wie bei Hütten), `km` und `abstand_m` zur Linie, `an_der_route`. `orte` sind Namen für die Karte (`ort`, `berg`, `gebirge`, `bucht`, `eis`, `landschaft`).
- `erste` (wer das Abenteuer zuerst geschafft hat, egal auf welcher Linie, `null`, wenn niemand belegt ist, dann steht der Grund in `erste_vermerk`), `rekorde`, `jahreszeit`, `stand_1963`, `anreise`, `varianten`, `quellen` aus der Recherche.

## Nachgetragene Routen (Schritt 4d)

- **Neue Felder stehen immer am Ende.** Alte Nummern bleiben. Zu welchem Wandnetz ein Feld gehört, sagt nur die Spalte `wand`. `felder_von` und `felder` im Kopf eines Netzes nennen nur die Felder vom Bau. `massiv.json` nennt sie unter `felder_beim_bau`.
- **`recherche_stand.json`** merkt sich je Route, welcher Stand der Recherche eingebaut ist (Kennzahlen für Linie, Werte und übrige Angaben). Das Spiel braucht die Datei nicht.
- **`wechten_nachtrag.json`** zählt, was sich beim Nachtragen der Wechten geändert hat. Das Spiel braucht auch sie nicht.

## Bänder und berühmte Stellen (KARTEN-S, 31.12.2026)

Beides schreibt `verfahren/stellen.py` am Ende des Baus oder auf eine fertige Karte, ohne Neubau. Karten ohne diese Angaben bleiben gültig.

- **Spalte `band`** (u1, letzte Spalte). Kann man auf dem Feld in der Wand stehen und entlanglaufen? 0 nein, 1 über das Feld läuft ein Band, das schmaler ist als das Feld (sonst bleibt es Kletterei mit seinen eigenen Werten), 2 das ganze Feld ist ein Band. Etwas anderes als `griffe` und `lager`. Fehlt die Spalte, gilt überall 0.
- **Berühmte Stellen** stehen in `orte.json` mit `art` `markant` (oder behalten die Art eines Orts, den es schon gab) und haben zusätzlich `stelle` (Band, Riss, Kamin, Platte, Dach, Verschneidung, Quergang, Pendel, Rinne, Randkluft, Eisfeld, Eiswand, Eisabbruch, Hang, Grat, Scharte, Fels, Steinschlag, Lagerplatz), `was` und `folge` (je ein Satz), `route` (Kennung), wenn nötig `felder` (alle Felder der Stelle), `breite_m`, `laenge_m`, `engpass` und `eigen` (schmales Band als eigenes Feld). Hieß der Ort in der Recherche schon anders, behält er seinen Namen und trägt den aus der Liste in `stelle_name`. Was dort gilt, steht wie immer am Feld.
- **Namen der Lagerplätze (KARTEN-S 6).** Ein Ort mit `art` `lager` heißt nach dem, was dort ist, nie nach Nummer, Nation oder Jahr. Dazu `name_en`, `lage` und `lage_en` (die Wendung hinter „Lager 2“: „unter dem House-Kamin“, „below House's Chimney“) und `geschichte` (alte Namen, also wer wann dort war, getrennt mit ` | `, wird nirgends gezeigt). Das Programm liest aus `geschichte` nur, ob jeder Name darin ein Jahr hat (`Bergort.Expedition`), solche Plätze stehen am Berg nicht als Schild.
- **Verweise (KARTEN-S 6).** `art` `verweis` ist ein früher doppelter Eintrag. Er trägt Namen und Höhe des richtigen, `verweis` ist dessen Nummer. Er bleibt auf seiner alten Stelle stehen, damit sich weder die Nummern der Orte noch die Felder der Etappenblätter verschieben, und zählt sonst nicht (`OrteAmFeld` und `OrteInDerNaehe` lassen ihn aus). Der richtige Ort hat die anderen Namen in `auch`. Die Wegpunkte in `routen.json` behalten Namen wie „Lager 3“, sie erzählen den Weg einer Expedition und werden nicht gezeigt.
- **Stellen, die nach Menschen heißen (KARTEN-S 7).** Geschrieben von `verfahren/menschenstellen.py` aus `verfahren/stellen/menschen.txt`. `name` bleibt immer der heutige echte Name, alles hier kommt dazu. Karten ohne diese Angaben bleiben gültig.
  - `name_ab` (Jahr, seit dem die Stelle so heißt), `name_ab_unsicher` (true, wenn das Jahr nicht belegt ist). Ab 1963 dazu `name_lage` und `name_lage_en` (Name nach der Lage für die Zeit davor) und `name_art` mit `de` und `en`, das Muster für einen neuen Namen, `{Name}` ist der Platz: „{Name}-Couloir“, „{Name} Couloir“. Orte, die den Namen einer Route oder ein Ereignis tragen („Umkehrpunkt Maestri“), haben kein Muster.
  - `name_art` allein (ohne `name_ab`) haben Orte und Abschnitte, die nur beschrieben sind und einen Namen bekommen können. Höchstens einen je neuer Route vergeben (Merkliste 54).
  - `an_stelle` haben Orte, Abschnitte und Wegpunkte, in deren Namen so eine Stelle steckt. `ort` ist die Nummer der Stelle in `orte.json` oder `null`, wenn sie keinen eigenen Ort hat. Dann stehen `name_ab`, `name_lage`, `name_lage_en` und `name_art` gleich in `an_stelle`, und alles mit derselben `stelle` auf derselben Karte ist dieselbe Stelle. `text` ist der Name mit `{Stelle}` als Platz („Am Fuß des {Stelle}s“), bei Lagerplätzen auch `text_en`, `lage` und `lage_en`.
  - Für die Zeit davor steht der fertige Name bei Orten in `name_lage` und `name_lage_en`, die Wendung hinter dem Lager in `vorher_lage` und `vorher_lage_en`, bei Abschnitten und Wegpunkten in `an_stelle.vorher`. Steckt noch eine Stelle darin, steht sie unter `zweite`, ihr Platz ist `{Stelle2}`.
- **Eigenes Feld für ein schmales Band.** Die Ausnahme aus den Formregeln (echte Bänder dürfen in einem anderen Feld liegen) nutzt nur, wer in `verfahren/stellen/beruehmt_*.txt` `"eigen":true` hat. Das Feld hat `art` 1, `band` 2 und steht am Ende der Nummern.
- **`eisbrueche` in der Konfig.** Bekannte Eisabbrüche, die das Programm nicht selbst findet: `[{"name":"...","linie":[[Breite,Länge],...],"breite_m":50,"ha":10,"grund":"...","geschaetzt":true}]`. `linie` ist die Kante, `ha` die Gletscherfläche dahinter (daraus die Häufigkeit nach P102), statt `ha` geht `je_tag`. Die Kante wird Eiswand, das Eis fällt von dort wie bei jedem anderen Serac.
- **`lawine_breit_m` in `massiv.json`.** So weit neben dem Weg der größten Lawine zählen `law_1` bis `law_4` noch Treffer (EICHEN-J). Fehlt die Angabe, sind die Bahnen schmal wie früher. Das Spiel sucht die Hänge dann genauso weit zur Seite.
- **`gefahr_stand` in `massiv.json`.** Stand der Rechnung für Lawinen und Eisschlag. 8 heißt: Breite der Bahnen nach KARTEN-S 8, Eisschlag nach der Gletscherfläche dahinter, `law_richtung` auch dort, wohin nur die sehr große Lawine reicht. 9 heißt: dieselben Lawinen, `serac` aus vielen kleinen und wenigen großen Abbrüchen (KARTEN-S 9). `serac` zählt Treffer je Tag durch Abbrüche jeder Größe zusammen. Fehlt die Angabe, ist die Karte älter oder hat weder Hänge noch Gletscher. Neu rechnen ohne Neubau: `python3 verfahren/gefahr_neu.py rechne KARTE`. 11 heißt (KARTEN-S 11): Nennt die Recherche Eisschlag oder Steinschlag, gilt der Mindestwert für einen Abbruch oder eine Steinbahn an der ganzen Stelle. Jedes Feld bekommt davon 75 m (Eis) oder 25 m (Steine) geteilt durch die Länge der Stelle. Die Stellen stehen in `verfahren/eis_belegt.json` und `verfahren/stein_belegt.json`, je Stelle Stufe, Länge in Metern und Felder. `wechte_mittel` und `wechte_gross` zählen nur noch Stücke, deren Abbruch so weit reicht (mittel bis rund 43 Grad, groß bis rund 39 Grad, gemessen als gerade Linie nach oben). Karten ohne Lawinen und Eis haben die Angabe nicht.

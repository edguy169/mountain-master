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
| boden | u1 | Nummer im Verzeichnis (Fels, Geröll, Wiese, Wald, Firn, Eis, Moräne, Wasser, Weg) |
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
| law_richtung | u1 | Bitmaske, aus welchen der 8 Himmelsrichtungen die Hänge kommen (Bit 0 Nord, Bit 1 Nordost, ...) |
| law_wand | u1 | 1, wenn es darunter über eine Felswand geht |
| serac | f4 | Treffer je Tag durch Eisschlag |
| stein | f4 | Treffer je Stunde durch Steinschlag (Tagesmittel, ungefroren) |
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
  "hoehe_echt":8849,"hoehe_modell":8841,"baujahr":null,"lager":3,"quelle":"...","herkunft":"belegt"}]
```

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

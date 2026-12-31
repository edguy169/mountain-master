# Mountain Master, Regeln für den Bau der 3D-Massive

Grundsatz vom Auftraggeber: Alles, was sich mit Quellen finden lässt, realistisch machen. Für alles andere gilt die beste begründete Schätzung, und gut ist. Geschätztes wird im Datensatz markiert.

Maßgeblich ist `konzept/Konzept_v455.txt`. Wichtige Stellen per Suche: "Berge aus Feldern", "Geländebausteine", "Gestein", "Wie schwer ein Feld ist", "Lagerplätze", "Ganze Regionen", "Schnee auf den Feldern", P97, P99, P101 bis P118. Bei Widerspruch gilt das Konzept.

## 1. Gebiete und Stücke (P312)
- Was gebaut wird, steht in `daten/karten.json`. Ein **Gebiet** ist alles, was zusammenhängt (Ziele bis 30 km Luftlinie auseinander). Gebaut wird **Stück für Stück**, jedes mit höchstens so viel Gelände wie 40 mal 40 km. Die alte Nummer aus der Massivliste steht dabei (`massivliste`).
- Die Grenzen in der Liste sind geschätzt. Beim Bauen liegen sie im tiefen Tal, nie auf einem Grat. Auch der Außenrand eines Gebiets geht bis ins nächste tiefe Tal.
- Stücke passen ohne Naht aneinander. Jedes Feld am Rand speichert sein Nachbarfeld im nächsten Stück. Ist das Nachbarstück noch nicht gebaut, wird die Randlinie gespeichert und das Nachbarstück schließt genau daran an.
- Beim Bauen einen Streifen von 2 km der Nachbarn mitrechnen, damit Lawinen, Wind und Wandnetze über die Grenze stimmen. Gespeichert wird nur das eigene Stück.
- Alles Gelände zwischen den Zielen eines Gebiets wird mitgebaut, auch wo kein Ziel liegt.
- Der Anmarsch außerhalb des Gebiets wird nicht gebaut.
- Liegt ein Ziel in `massivliste.json` nur `ungefähr`, zuerst die Lage klären. Zeigt sich dabei, dass es in ein anderes Stück gehört, melden.
- Einträge mit `doppelt_von` sind derselbe Berg wie ein anderer, ihre Routen gehören zu diesem.

## 2. Felder
- Ein Feld ist nur der Untergrund mit seinen Informationen. Das Spiel rechnet den Weg des Kletterers, einen Wurf je rund 100 m Weg an der schwersten Stelle darin. Wie fein eine Wand geteilt ist, macht sie also weder schwerer noch leichter (P105).
- Ein neues Feld beginnt nach oben und zur Seite, wenn sich etwas ändert (Steilheit, Griffe, Fels oder Eis, Gestein, Absatz, Gefahr), spätestens nach rund 100 m. Das gilt am El Capitan wie am Everest.
- Tal und flacher Gletscher bis rund 300 m je Feld.
- Kleinstes Feld rund 10 m. An kleinen Wänden darf es kleiner sein, wenn der Fels dort auf kurzem Stück wechselt.
- **Der Fels formt die Felder, nicht die Route.** Eine Route ist nur ein Weg über die Felder, und Routen teilen sich Felder ganz normal. Die echten Routen verraten aber, wo der Fels sich ändert. Sind zwei Routen an derselben Stelle ähnlich schwer, ist es ein gemeinsames Feld. Ist eine dort mindestens einen Punkt schwerer, ist der Fels dort anders, und ein neues Feld beginnt.
- Zwei echte Routen haben nie genau dieselben Felder, sonst wäre es dieselbe Route. Wo sie wirklich auseinandergehen, gibt es mindestens ein eigenes Feld.
- Zwischen den Routen wird nach Gestein und Steilheit aufgefüllt, und Queren zum Nachbarfeld ist möglich.
- Fein wird es nur, wo man die Änderung kennt, also auf beschriebenen Routen und in genauen Höhendaten. Sonst bleibt es bei rund 100 m.
- Felder folgen natürlichen Formen (Grat, Rinne, Pfeiler, Band), kein Schachbrett.
- **Gratfelder (P114).** Jeder Grat bekommt oben eigene schmale Felder, rund 10 bis 20 m breit und höchstens 100 m lang, ob Fels oder Schnee, mit oder ohne Wechte. Das gilt auch für Kanten, an denen flaches Gelände in eine steile Flanke abbricht. Wo ein Gratfeld liegt und wie breit es ist, entscheidet nur die Form des Geländes, nie Wind, Schnee oder Wechte, sonst verrät schon das Feld die Gefahr. Die Flanken links und rechts sind eigene Felder. Routen, die über den Grat führen, laufen durch die Gratfelder.
- **Keine Lücken (P109).** Alles Feste im 3D-Modell gehört zu genau einem Feld, nur Luft hat keins. Jedes Dreieck der sichtbaren Oberfläche trägt eine Feldnummer, auch Dächer, Überhänge, Höhlen, Blöcke, Wandränder, flache Absätze in der Wand und die Rückseite von Türmen. Praktisch unmögliche Stellen bekommen eine 9 oder 10 und kein Loch. In der alten El-Capitan-Probe fehlen Felder, das darf nicht mehr vorkommen.
- **Vier Arten von Feldern**, jede mit eigener Darstellung
  - Wanderweg (Wege, Pfade, Straßen, aus OpenStreetMap). Schwierigkeit 0, eigene Farbe.
  - Gehgelände (Wiese, Wald, Geröll, flacher Schnee, flacher Gletscher). Alles ohne Hände, Schwierigkeit 0, eigene Farbe. Gefahren wie Spalten gelten trotzdem.
  - Klettern (alles mit Händen, Pickel oder Seil). Schwierigkeit 1 bis 10.
  - Wasser (Seen und Flüsse). Kein Klettern, im Winter vielleicht zugefroren.
- Wand und Gelände hängen ohne Naht zusammen. Von jedem Feld kommt man über Nachbarfelder zu jedem anderen.
- Senkrechte Wände (El Capitan, Cerro Torre, Trango, Drei Zinnen) haben von oben gesehen kaum Fläche. Sie bekommen ein eigenes Wandnetz von vorn, mit den Geländefeldern oben und unten verbunden.
- Je Feld speichern
  - Mittelpunkt, Höhe, Steilheit, Himmelsrichtung, Fläche, Nachbarn
  - Baustein (einer von 20 aus dem Konzept), Boden, Gletscher ja oder nein
  - Gestein, Griffe 1 (Henkel) bis 5 (spiegelglatt), Festigkeit (fest, normal, brüchig, sehr brüchig)
  - Art (Wanderweg, Gehgelände, Klettern, Wasser)
  - Wert Fels und Wert Eis von 0 bis 10 (0 heißt, es wird nicht gebraucht), dazu der Anteil Fels zu Eis bei Mixed (P97)
  - Lagerplatz 0 bis 3 (Sitzbiwak, Notbiwak, enger Platz, guter Platz), bei Hütten Name und Baujahr
  - Gefahren nach Abschnitt 4
  - Herkunft je Angabe (gemessen, belegt, berechnet, geschätzt)

### Form der Felder (P105, gilt für jedes Massiv, geprüft von `verfahren/pruefen.py`)
- **Keine Felder in Feldern.** Ein Feld oder eine Gruppe von Feldern, die ganz von einem einzigen anderen Feld umschlossen ist, gehört zu diesem Feld, auch wenn der Untergrund anders ist. Das wird wiederholt, bis keins mehr übrig ist. Ausnahmen sind nur echte Lagerplätze und Bänder aus `orte.json` und Wasser. Ein Wasserfleck unter rund 400 m², der ganz in einem anderen Feld liegt und nicht zu einem durchgehenden Bach oder Fluss gehört, ist keine Ausnahme und gehört zum Feld drumherum.
- **Weitab große Felder.** Gehgelände, das mehr als rund 300 m von jeder Wand ab 80 m, jeder Route, jedem Weg, Lagerplatz und Gipfel entfernt ist, bekommt große Felder bis rund 300 mal 300 m. Ein neues Feld beginnt dort nur, wenn sich Untergrund oder Gefahr wirklich ändern (Wald, Geröll, Gletscher, Lawinenhang, Spalten). Höher als rund 100 m wird auch so ein Feld nicht. Gletscher und Schneehänge, über die man auf einen Berg steigt, zählen nie als weitab. Lücken gibt es weiterhin keine.
- **Keine schmalen Streifen.** Jedes Feld ist im Schnitt mindestens 10 m breit, höchstens dreimal so lang wie breit (egal in welcher Richtung) und höchstens rund 100 m hoch. Ausgenommen sind Gratfelder, Wanderwege und die Ausnahmen von oben. Gratfelder und Wege sind aber nur von Breite und Länge ausgenommen, auch sie haben höchstens rund 100 m Höhenunterschied. Zu schmale Felder kommen zu dem Nachbarn, der in der Schwierigkeit am besten passt, bei Gleichstand zu dem mit der längsten gemeinsamen Grenze. Zu hohe und zu lange werden quer geteilt. Ein Riss ist nur eine Eigenschaft des Felds (Gelände, Griffe, Haken) und bekommt kein eigenes Feld. An steilen Wänden ohne Wandnetz gilt das, so weit es das Gitter zulässt.
- **Keine fehlenden Säulen in der Wand von vorn.** Ein Wandnetz ist innerhalb seiner Wand lückenlos, auch um Ecken der Fußlinie herum. Fehlende Säulen werden aus ihren Nachbarn und dem Höhenmodell aufgefüllt. Einzelne Stücke abseits der Wand, in denen keine Route läuft, bleiben Gelände von oben.
- **Grat.** Ein Grat ist nur, was nach beiden Seiten abfällt und wo man oben entlanggeht oder klettert. Eine senkrechte Pfeilerkante in einer Wand ist kein Grat. Im Wandnetz gibt es keine Gratfelder, höchstens im Gelände an der Oberkante der Wand. `pruefen.py` zählt Gratfelder im Wandnetz und Gratfelder über 110 m, beides muss 0 sein.
- **Wandnetze für alle hohen Wände.** Jede Wand ab rund 70 Grad und 80 m Höhe bekommt ein Wandnetz von vorn, das bis an den Rand der Wand reicht. Das Verfahren findet Wand und Blickrichtung selbst aus dem Gelände, eine Fußlinie von Hand gibt es nur für Wände mit recherchierten Routen. Von oben bestünde eine senkrechte Wand aus einzelnen Zellen, zwischen denen ganze Stücke der Wand fehlen. Kleinere steile Stufen bleiben Gelände und werden mit ihren Nachbarzellen zu Feldern zusammengelegt.
- **Höhe eines Felds.** `zmin` und `zmax` gehen von der tiefsten bis zur höchsten Kante des Felds, nicht von Zellmitte zu Zellmitte.
- **Keine Schlitze.** Eine Wand von Hand hat in der Ansicht von vorn weder Löcher noch schmale Schlitze. `pruefen.py` zählt beides.
- Wird ein Routenfeld mit einem anderen zusammengelegt, gilt der Wert der Route. Felder zweier Routen mit verschiedenem Wert werden nie zusammengelegt. Kreuzen sich zwei solche Routen, bekommt die Kreuzung eine kleine eigene Stelle.

## 3. Routen und Griffe
- Auf Fotos und Höhendaten sieht man keine Griffe. Die Griffe kommen deshalb aus dem Klettergrad der echten Route, abseits davon aus Gestein und Steilheit. Grade werden recherchiert.
- Umrechnung UIAA in Feldwert I=1, II=2, III=3, IV=4, V=5, VI=6, VII=7, VIII bis X=8, XI=9, XII=10. 9 nur mit Beleg für genau diese Stelle, 10 nie auf einer Route.
- Griffe so setzen, dass Steilheit, Griffe und Feldwert zusammenpassen. Griffe liegen nie zufällig verteilt, sondern ziehen sich als Risse, Bänder, Kamine und Rinnen durch die Wand. Abseits echter Routen ist spiegelglatter Fels ab 70 Grad frei 9 oder 10 und geht nur mit Bohrhaken (P128).
- **Haken.** Die meisten Kletterer von 1963 kommen an großen Wänden nur mit Haken hoch. Jedes Felsfeld ab Wert 6 bekommt deshalb zusätzlich `haken` (1 gute Risse, 2 dünne Risse, 3 kaum Risse, 4 nur mit Bohrhaken). Auf echten Routen kommt es aus dem technischen Grad und der Beschreibung, sonst aus Gestein, Griffen und Rissen. Ohne diese Angabe sähe ein El Capitan überall gleich schwer aus, denn zwei Drittel der Höhenmeter haben frei geklettert den Wert 8.
- Jede echte Route ist eine Kette benachbarter Felder vom Einstieg bis zum Gipfel. Die schwerste Stelle der Route hat den Wert ihres Grades, die übrigen Felder passen zur Beschreibung und sind meist leichter.
- **Alle Nebengipfel sind Ziele (P215).** Beim Bauen sucht das Programm jeden Gipfel auf der Karte selbst aus den Höhen. Aufgenommen wird, was mindestens 30 m über die Scharte zum nächsten höheren Gipfel aufragt und auf der Landkarte einen Namen hat, ohne Namen erst ab 100 m (dann heißt er nach der Höhe, zum Beispiel „Punkt 5.812“). Jeder kommt als `gipfel` in `orte.json` und mit Höhe, Koordinaten und `nebengipfel_von` in `daten/massivliste.json`. Echte Routen gibt es eine oder zwei, wenn sie bekannt sind, sonst keine, den Weg sucht dann das Spiel aus den Feldern. Für Nebengipfel wird nicht lange recherchiert. Die 19 neuen Viertausender (Feld `viertausender`) müssen alle einen Normalweg haben. In Nepal werden neue Gipfel mit den Trekkingbergen in `daten/genehmigungen.json` abgeglichen, auch bei anderer Schreibweise, denn dort gilt eine eigene Erlaubnis.
- **Routennamen (P211).** `name` ist der echte Name, `name_spiel` der Name im Spiel (fehlt er, gilt `name`). Dasselbe gilt für Abschnitte. Angezeigt wird immer der Spielname, der echte nur mit dem Schalter im Menü. Ansichten holen den Namen über die Kennung der Route aus `daten/routen.json`. Wer die Erste war, steht in `erste`.
- `daten/routen.json` hat je Berg die Routen des alten Stands, teils mit physischer Linie, Abschnitten (Höhe von bis, Gelände) und Quellen. Das sind Hinweise. Die alten Schwierigkeitswerte (fels, eis) sind uneinheitlich und werden nicht übernommen. Einträge mit entry_type ATTEMPT sind Versuche und keine fertigen Routen.
- Die Linie entsteht aus Wegpunkten mit Koordinaten (Scharten, Pfeiler, Lager, Couloirs) und der Wegsuche dazwischen. Je Route eine Stufe angeben. A belegt, B teilweise belegt, C geschätzt.
- Texte und Topos aus Quellen nie abschreiben, nur Fakten übernehmen und die Adresse notieren.

## 4. Gefahren (Zahlen im Konzept, hier nur, was je Feld gespeichert wird)
- **Schneelawinen (P101).** Hänge rund 280 mal 280 m, 30 bis 55 Grad, gleiche Himmelsrichtung. Jeder Hang läuft einmal je Stufe (4 Stufen) ins Tal. Das Feld merkt sich, zu welchem Hang es gehört und wie viele Hänge es je Stufe und Himmelsrichtung treffen. Dazu ja oder nein, ob es darunter über eine Felswand geht.
- **Seracs (P102).** Gletscherkante ab 48 Grad mit mindestens 3 ha Nachschub von oben. Das Feld merkt sich die Treffer je Tag.
- **Steinschlag (P103).** Steiler Fels ab 45 Grad, der durch das Feld entwässert, mal Festigkeit. Das Feld merkt sich die Treffer je Stunde.
- **Spalten (P111).** `werkzeug/spalten.py` benutzen. Es rechnet aus der gemessenen Fließgeschwindigkeit (NASA ITS_LIVE, frei, ohne Schlüssel), wo das Eis auseinandergezogen wird. Getestet am Everest, am Mont Blanc und am Fitz Roy, je Massiv wenige Sekunden. Ergebnis ist die Stufe 0 bis 3, die Richtung der Risse, die Randkluft und ob gemessen oder geschätzt. Das Feld merkt sich die Stufe (überwiegender Wert), die Richtung und Randkluft ja oder nein. Danach am Satellitenbild prüfen. Sichtbare Spaltenfelder, die fehlen, von Hand ergänzen, am Everest etwa das obere Ende des Zentralen Rongbuk-Gletschers.
- **Wechten.** `werkzeug/wind.py` benutzen. Es rechnet aus gemessenem Wind (NOAA, Mittel 1991 bis 2020, je Höhe und Ort), an welchem Grat Schnee überhängt, in welche Richtung und wie stark (Stufe 0 bis 3). Geprüft am Everest, am Lyskamm und an der Chogolisa. Auch `hauptwind_grad` je Massiv kommt daher (`hauptwind(la,lo,hoehe)`) und wird nicht mehr geschätzt. Eigene Markierung auf den Feldern, eine Linie am Grat mit kleinen Bögen zur überhängenden Seite. Im fertigen Spiel sieht man sie nur, wenn der Kletterer sie erkannt hat. Die Wechte steht am Gratfeld, mit Größe und Richtung (P114). Ergibt `wind.py` eine Wechte, muss sie an einem Gratfeld liegen, sonst fehlt dort eines. Flankenfelder bekommen keine Wechte. Die Felder unter dem Überhang merken sich, welche Gratfelder sie treffen können, mit demselben Fallweg wie bei den Seracs. Wichtig ab Schritt 3 am Everest, am El Capitan gibt es keine.
- **Markante Stellen von Hand**, etwa der Flaschenhals am K2, die Weiße Spinne am Eiger oder das Couloir du Goûter. In `daten/routen.json` sind sie bei den Abschnitten mit markant=true markiert. Eintragen, wo Serac oder Rinne liegt, wie steil und wie oft etwas kommt. Den Fallweg rechnet das Programm.

## 5. Aussehen
- Das Gelände soll richtig gut aussehen. Echtes Satellitenbild als Grundlage, beim Näherkommen feine Struktur für Fels, Schnee und Eis, Sonne mit Schatten, Dunst in der Ferne, Himmel, weiche Kamera. Schatten aus dem Satellitenbild möglichst aufhellen, damit sie nicht doppelt liegen.
- **Drei Zustände (P106)**
  - Anschauen. Nur der drehbare Berg. Um die Maus herum erscheinen die Ränder der Felder und werden nach außen blasser, das Feld unter der Maus leuchtet, ein Klick zeigt alle Werte. Bild A in `beispielbilder/Feldansicht_Everest_v1.jpg`. Kein Netz über dem ganzen Berg.
  - Route malen. Alle Felder in Farbe und mit Muster.
  - Route gewählt. Eine Linie am Berg, nur ihre Felder haben Farbe und Muster.
- **Farbe und Muster (P107)**, Bild `beispielbilder/Everest_Farbe_und_Muster_v1.jpg`
  - Farbe gleich Schwierigkeit, grün über gelb und rot bis dunkelrot (1 bis 8, 9 und 10 fast schwarz), dazu die Zahl. Wanderweg, Gehgelände und Wasser haben eigene Farben außerhalb dieser Reihe. Bei Fels und Eis im selben Feld zählt für die Farbe der höhere Wert.
  - Muster gleich Gefahr. Striche sind Lawinen, Punkte Steinschlag, Zacken Eisschlag. Spalten sind kurze gezackte Risse, gezeichnet in der Richtung, in der sie laufen, die Randkluft ist eine durchgehende Linie (Bild `beispielbilder/Spalten_Everest_v1.jpg`). Je dichter, desto gefährlicher, in drei Stufen. Mehrere Muster liegen übereinander.
  - Das Muster läuft über benachbarte Felder durch, damit man von weitem Gefahrenzonen sieht. Es wird in Bildschirmgröße gezeichnet, also weder im Steilen verzerrt noch von weitem zu Brei. Keine Symbole je Feld, die verdecken an großen Bergen alles.
  - Umschalten. Die Farbe zeigt dann die Gefahr von grün bis rot, für alle zusammen oder für eine allein. Dasselbe für Wechten und Lagerplätze. Das Gelände darunter bleibt sichtbar.
  - Auch für Menschen mit Rot-Grün-Schwäche eine zweite Farbreihe anbieten.
- **Route malen (P108)**
  - Jede steile Wand gibt es zusätzlich flach von vorn, mit Farbe, Muster, Schwierigkeit und Steilheit in jedem Feld. Sind die Felder zu klein, erscheinen die Zahlen erst beim Heranzoomen. Vorbild ist `referenz/alte_wand_von_vorn` (unten auf der Seite, El Capitan), die mag der Auftraggeber besonders. Dort steht als zweite Zahl noch der Griffwert, künftig die Schwierigkeit. Die Felder folgen jetzt dem Fels und sind keine gleichen Kästchen mehr.
  - Man tippt Nachbarfelder an, nach oben, zur Seite oder nach unten. Letzten Schritt zurücknehmen, alles löschen. Gemalt wird in der Wand von vorn oder am drehbaren Berg, es ist dieselbe Linie.
  - Beim Malen Zusammenfassung zeigen, also Länge, Höhenmeter, schwerste Stelle und schlimmste Gefahr.
  - Wissen mit Foto, Fernglas oder alles wissen umschaltbar, wie in den alten Proben. Geschätzte Werte sind erkennbar.
  - Knopf „Kletterer planen lassen“ schlägt eine Linie vor.
- Die Bilder zeigen nur die Art der Anzeige. Gelände und Farben darin sind grob und sollen deutlich schöner werden, die Schwierigkeit kommt dort nur aus der Steilheit, und Steinschlag fehlt am Everest noch.
- Am Handy ersetzt Antippen die Maus.
- Gipfel, Hütten und Lagerplätze haben Schilder, die sich nicht überdecken.
- Tages- und Jahreszeit verstellbar, Neuschnee zuschaltbar, wenn es die Geschwindigkeit nicht verdirbt.
- Läuft im normalen Browser auf einem durchschnittlichen Rechner flüssig, auch am Handy bedienbar. Das gilt nur für die Probeansicht, das Spiel selbst läuft unter Windows (P313, P324, P325).
- Eine Ansicht für alle Massive. Ansicht und Daten sind getrennt, damit eine Verbesserung überall wirkt. Anzeigetexte stehen gesammelt an einer Stelle, jetzt auf Deutsch, weil das Spiel später auf Englisch kommt.

## 6. Daten und ihre Fallen
**Höhen der Länder:** `werkzeug/laender.py`, Aufruf `beste_hoehen(...)`. Holt von selbst die genaueste Quelle und füllt den Rest. Am 17.12.2026 getestet für Schweiz, Frankreich, Italien (10 m), Bayern, Spanien (25 m), USA mit Alaska, Japan, Norwegen, Neuseeland, Grönland und Antarktis. Kanada hat am Mount Robson keine feinen Daten. Österreich (Tirol und das 10-m-Modell) war nicht erreichbar, dort bleibt es bei 30 m. Norwegen kam im Test aus ArcticDEM statt aus der Landesquelle und dauerte 4,5 Minuten. Trotzdem immer noch Gipfel nachformen, wo mehr als 30 m fehlen (Große Zinne 42 m, Denali 44 m, Mount Robson 38 m).

`werkzeug/daten.py` lädt Höhen, Gletscher, Satellitenbilder und OpenStreetMap. Am Everest, am Wetterstein und am Fitz Roy getestet.
- Im Himalaya und Karakorum liefert die NASA 8 m (braucht den Schlüssel). Diese Höhen liegen rund 25 m zu tief, weil sie eine andere Nullhöhe haben. `dem()` gleicht das an Copernicus an und füllt Lücken damit. Kacheln 677 Everest, 371 K2, 370 Trango, 369 Nanga Parbat, 641 Annapurna und Dhaulagiri.
- Scharfe Gipfel fehlen in groben Daten. Am Fitz Roy kommen nur 2.875 m statt 3.405 m heraus. Jeder Gipfel wird mit der echten Höhe verglichen. Weicht er mehr als 30 m ab, wird er von Hand nachgeformt, mit Grundriss, Wandhöhen und Graten aus Beschreibungen und Bildern.
- Schweiz 2 m (swissALTI3D) über https://data.geo.admin.ch/api/stac/v1/collections/ch.swisstopo.swissalti3d/items?bbox=...
- Frankreich 1 bis 5 m über https://data.geopf.fr/wms-r/wms, Ebene ELEVATION.ELEVATIONGRIDCOVERAGE.HIGHRES, Format image/geotiff, EPSG:2154
- USA rund 10 m über https://prd-tnm.s3.amazonaws.com/StagedProducts/Elevation/13/TIFF/current/n38w120/USGS_13_n38w120.tif, feinere Daten (1 m) über die Suche https://tnmaccess.nationalmap.gov/api/v1/products
- Alaska, Grönland und Antarktis 2 m über https://pgc-opendata-dems.s3.us-west-2.amazonaws.com (arcticdem und rema)
- Neuseeland über https://nz-elevation.s3.ap-southeast-2.amazonaws.com/catalog.json, Kanada über https://canelevation-dem.s3.ca-central-1.amazonaws.com
- Südtirol über https://geoservices.buergernetz.bz.it
- Alles Übrige 30 m (Copernicus). Overpass ist aus der Arbeitsumgebung nicht erreichbar, die normale OSM-Schnittstelle geht in kleinen Ausschnitten.
- Koordinaten in der Liste mit "gut" passen zu Name und Höhe. "prüfen", "geschätzt" und "fehlt" nachsehen. Mount Baker in den North Cascades und Mount Russell in der High Sierra sind im alten Stand falsch zugeordnet.
- Quellenangaben gehören in die Ansicht. Copernicus (ESA, DLR, Airbus), Sentinel-2 (Copernicus), Randolph Glacier Inventory (CC BY 4.0), NASA NSIDC HMA, OpenStreetMap (ODbL), dazu die Landesämter.

## 7. Klettergärten
Nur Felsen unter rund 150 m Wandhöhe. Größere Wände ohne Berg drumherum, zum Beispiel Stawamus Chief, Shiprock oder Devils Tower, sind kleine Massive und werden ganz normal aus Höhendaten gebaut. Stellt sich beim Bauen heraus, dass ein Fels höher ist, wird er ebenfalls ein kleines Massiv.

Eigene kleine Art, einzelne Felsen mit Griffen, ohne Gletscher und Lawinen. Höhendaten helfen bei 20 bis 60 m hohen Felsen nicht. Der Fels wird nach Höhe, Breite, Form und Gestein nachgebaut und steht in einem kleinen Stück echter Umgebung. Meist sind es 2 bis 5 Felder übereinander, und daneben beginnt ein neues, sobald der Fels wechselt. Das schwerste Feld einer Route hat den Wert ihres Grades. Routen teilen sich auch hier Felder. Grade aus der sächsischen oder einer anderen Skala erst in UIAA umrechnen und beide speichern.

## 8. Geprüft wird jedes Massiv
1. Keine Lücken. Das Prüfprogramm zählt die Dreiecke der Oberfläche ohne Feldnummer, es müssen genau 0 sein. Ebenso 0 Felder ohne Nachbarn, 0 Risse zwischen Wandnetz und Gelände, und alle Felder hängen in einem Stück zusammen. Zusätzlich die Wand in Feldfarben ansehen, es darf kein ungefärbter Fleck bleiben.
2. Alle Gipfelhöhen passen auf 30 m.
3. Jede Route ist durchgehend, und ihr schwerstes Feld passt zum Grad.
4. Auf den Normalwegen finden sich die bekannten Lager, und bekannte Gefahrenstellen sind auch im Modell gefährlich.
5. Echte Bildschirmfotos aus drei Blickrichtungen angesehen, nicht nur der Code.
6. Keine Fehler im Browser, Ladezeit und Datenmenge notiert.
7. **Keine Widersprüche.** `python3 verfahren/widerspruch.py NN` prüft jedes einzelne Feld gegen alle Regeln. Es müssen 0 FEHLER sein, sonst ist das Massiv nicht fertig. Jeden HINWEIS ansehen. Vorher `--selbst` laufen lassen, dabei müssen alle eingebauten Fehler gefunden werden.
8. **Stichprobe lesen.** `python3 verfahren/widerspruch.py NN --stichprobe` schreibt 40 Felder so aus, wie der Spieler sie sieht. Jedes lesen und fragen, ob es das in echt geben kann.
9. **Jeder Fehler nur einmal.** Wird ein Fehler gefunden, den das Programm nicht kannte, kommt zuerst eine neue Regel in `widerspruch.py`, dann wird die Ursache im Verfahren behoben und nicht das einzelne Feld. Danach alle schon gebauten Massive noch einmal prüfen. Regeln nie lockern oder löschen, nur damit die Prüfung durchgeht. Passt eine Regel wirklich nicht, mit Grund in `offen.md` schreiben und melden.
10. **Keine Wand zu leicht.** Durch jede Wand ab 150 m darf frei kein Weg führen, der leichter ist als die leichteste echte Route dort (Konzept, „Damit die Berge nicht zu leicht werden“). `widerspruch.py` sucht den leichtesten Weg je Wand. Ist er zu leicht, wird er mit glatten Stellen versperrt, ab 70 Grad mit spiegelglatten Feldern (9 oder 10, die sind als Sperre gedacht). Nur so viele Felder wie nötig, und ein freier Weg mit genau dem Vergleichswert bleibt übrig. Der Vergleichswert kommt aus den recherchierten Routen (nur Routen, die oben in der Wand ankommen, keine Versuche), aus `leichteste_frei` in der Konfig oder, wenn beides fehlt, aus der mittleren Steilheit der Wand (ab 80 Grad 8, ab 75 Grad 7, ab 70 Grad 6, sonst 5, geschätzt).

## 9. So werden die Daten gespeichert
Je Massiv ein Ordner `massive/massiv_NN_name/`. Alle Längen in Metern, Koordinaten im UTM-Netz der Gegend, Ursprung und EPSG stehen in `massiv.json`. Nummern von Feldern und Routen bleiben in neuen Versionen gleich, soweit es geht.

| Datei | Inhalt |
|---|---|
| `massiv.json` | Name, Nummer aus der Liste, Version, Grenzen, EPSG, Ursprung, Wetterrichtung, Quellen der Höhen und Bilder mit Datum, Zahl der Felder und Routen |
| `felder.json` | Eine Liste je Angabe (spaltenweise, damit es klein bleibt), Reihenfolge gleich Feldnummer. Alle Angaben aus Abschnitt 2 und 4, dazu ein Verzeichnis der Abkürzungen |
| `nachbarn.json` | Paare von Feldern mit Länge des Wegs und Höhenunterschied |
| `routen.json` | Kennung aus dem alten Stand (neue Routen bekommen eine eigene), Name, Jahr, Grad im Original und in UIAA, Feldkette, Wegpunkte mit Koordinaten, Stufe A bis C, Quellen |
| `orte.json` | Gipfel, Scharten, Hütten mit Baujahr, bekannte Lagerplätze, markante Stellen |
| `gelaende/` | Höhen, Wandnetze, Bild und Feldkarte (welcher Punkt gehört zu welchem Feld) für die Ansicht |
| `offen.md` | Was geschätzt ist und was noch fehlt |

Die Dateien dürfen gepackt sein. Gespeichert wird auf GitHub, einzelne Dateien bis 50 MB. Große Bilder und Höhen erst hochladen, wenn das Massiv fertig ist, damit das Projekt nicht durch viele Zwischenstände aufbläht. Das Format einmal am Everest festlegen, in `FORMAT.md` beschreiben und danach für alle Massive gleich lassen. Ein kleines Prüfprogramm liest jeden Datensatz ein und meldet Lücken, etwa Routen mit nicht benachbarten Feldern.

## 10. Referenz
`referenz/` enthält die bisherigen Versuche, `muster_am_everest.py` zeigt, wie die Muster im Beispielbild gezeichnet sind. Die alte 3D-Ansicht zeigt, was schon gefallen hat, sieht aber noch grob aus und darf ganz ersetzt werden. `rechnung/` enthält die Skripte, mit denen die Zahlen zu Lawinen, Seracs, Steinschlag und Sicht geeicht wurden. Pfade darin zeigen auf eine alte Umgebung, die Formeln stimmen.

- **Im Spiel steht nie „geschätzt“ (Auftraggeber, 25.12.2026).** Was geschätzt oder nicht belegt ist, steht nur in unseren Unterlagen (Recherche, `offen`, `jahr_genau`, Berichte). In Namen von Routen, Orten und Bergen, in Texten und auf den Seiten des Spiels kommt es nicht vor. Eine Route mit geschätztem Jahr erscheint wie jede andere.

## Der Spieler ist dabei (Auftraggeber, 31.12.2026)

Ist die eigene Figur an etwas beteiligt, darf es nicht über sie hinweg passieren. Gilt überall, am Berg, in der Expedition, bei Rettungen, im Abenteuer und in der Karriere.

- Er erfährt, was passiert ist, wer es entschieden hat und warum.
- An den wichtigen Stellen entscheidet er selbst. Führt ein anderer, darf er wenigstens etwas dazu sagen oder nicht mitmachen.
- Er sieht das nächste Ziel und wie es gerade steht.
- Rechnet das Spiel im Hintergrund, zeigt es die Schritte, die seine Figur mitbekäme. Ein einziger Wurf mit einem Ergebnis reicht nicht.

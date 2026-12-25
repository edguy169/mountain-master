# Funde im gemeinsamen Programm

- **Copernicus um bis zu 15 m verschoben (Chat K, 24.12.2026).** `quellen/copernicus.py`, `roh()`: `merge` mit Grenzen, die nicht auf den Zellen liegen, rückt das Bild um bis zu eine halbe Zelle, je Ausschnitt anders. Behoben ist es nur für Klettergärten (`genau`). Für die übrigen Karten nicht geändert, weil heute Nacht viele Karten zugleich gebaut werden. Vorschlag: später für alle auf `genau=True` stellen.

- **Gletschergegend im Pamir und am Kongur war falsch (Liste O, 24.12.2026, behoben).** `neu.py` nahm für den Pamir, den Muztagh Ata und den Kongur die Gegend 14, dort sind es aber 13. Die Karten bekamen still 0 km² Gletscher. Betrifft 245.1, 259.1, 266.1, 268.1, 199.1 und aus Liste M **250.1 und 251.1**. Wer diese Karten schon angelegt hat: in der Konfig `"rgi": 13` setzen, `eis.npy` im Arbeitsordner löschen, `ab laden`. Jetzt warnt das Programm bei 0 km², und `rgi_dazu` lädt eine zweite Gegend (nötig am Wakhan, 219.1).

- **Fels auf Firn wird aufgezehrt (Liste O, 24.12.2026, nicht geändert).** `bau.py` um Zeile 754, Regel „Fuß und Oberkante einer Wand im Gletscher“. Ein Felsabschnitt auf Firn unter 50 Grad verliert Feld für Feld an den leichteren Nachbarabschnitt. Vorschlag: höchstens drei Felder je Seite. Umgehung: `abschnitt_korrektur`.

- **Leichter Abschnitt in steiler Wand geht verloren (Liste G, 24.12.2026, nicht geändert).** `bau.py` um Zeile 754, dieselbe Regel wie beim Fund darüber, andere Richtung: ein Abschnitt mit Fels unter 3 mitten in einer Wand ab 60 Grad gibt alle Felder an den Nachbarabschnitt ab. Vorschlag: mindestens ein Feld je Abschnitt behalten. Umgehung: `abschnitt_korrektur`.

- **Landschaft nach der Quelle gewählt, auch wenn sie dort nichts deckt (Liste G, 24.12.2026, nicht geändert).** `neu.py` nimmt für ganz Kanada feine Höhen an, am Mount Robson decken sie 0 %. Vorschlag: nach dem Laden warnen, wenn die erste Quelle unter 20 % deckt. Umgehung: `"landschaft":"grob"`.

- **Seen aus mehreren Uferstücken (Liste G, 24.12.2026, behoben).** `werkzeug/daten.py`: ein Teil solcher Seen wurde Wiese. Wer eine Karte schon geladen hat und einen halben See sieht: `~/mm_daten/osm_<Karte>.json` löschen und `ab laden_eis_osm` neu rechnen.

- **Wind fiel auf 270 Grad zurück (Liste O, 24.12.2026, behoben).** Lud eine Karte die Winddatei, las eine zweite die halbe Datei und nahm 270 Grad an. Steht in einer Konfig von heute Nacht genau 270, einmal nachrechnen.
- **Kyrillische Gipfelnamen (Liste O, 24.12.2026, nicht geändert).** `stueck.py`, `lateinisch` kennt keine Umschrift, solche Gipfel bleiben namenlos. Umgehung: `namen_umschrift` in der Konfig.

- **Setzen bricht bei Verweisrouten ab (Liste H, 24.12.2026, nicht geändert).** `lagen.py`, `setzen`: Steht in der Datei eine Route, die nur auf eine andere verweist, bricht der Lauf ab und speichert auch die übrigen Punkte nicht. Vorschlag: vorher prüfen und nur diese eine auslassen. Umgehung: solche Routen aus der Datei nehmen.

- **Kleinere Feldgröße an steilen Stellen überschrieben (Liste H, 24.12.2026, nicht geändert).** `bau.py`, um Zeile 250, `S[dq>=5]=27` macht Felder auch dann 27 m groß, wenn `feld_m` in der Konfig kleiner ist. Vorschlag: den kleineren Wert nehmen.

- **Leichter Weg neben einer Route unter 50 Grad bleibt offen (Liste H, 24.12.2026, nicht geändert).** `bau.py`, Gipfelsperre. Am Great White Throne (Zion) führt neben der Route 5.7 ein Weg mit Fels 4 hinauf.

- **Löcher in dünnen Türmen auf den Bildern (Liste H, 24.12.2026, behoben).** `strahl.c` machte zu große Schritte, `bilder.py` zeigte Löcher und Haken, die nicht in der Karte sind. Wer sie noch sieht: `/tmp/strahl.so` löschen.
- **J, 24.12.2026.** `bau.py`, Abseilstellen: Liegt ein Wanderpfad der Landkarte auf einem Feld über 60 Grad, wird daraus auf dem leichtesten Weg ohne Meldung eine Abseilstelle (Pedraforca, drei Stellen). Umgangen durch leicht verlegte Linie. Vorschlag: Warnzeile mit `!`, wenn eine Route mit Wert 1 oder 2 so eine Stelle bekommt.

- **Wandnetze fehlen im Wandbild (Liste H, 24.12.2026, nicht geändert).** `bilder.py`, `blick()` zeichnet nur das Gelände. Türme mit eigenem feinem Netz (The Titan) sehen dort zerschlitzt aus. Vorschlag: Netze mitzeichnen.

- **Turmprogramm bricht ab, wenn die Schneide neben dem Grat liegt (Liste H, 24.12.2026, nicht geändert).** `nadel.py`, Vorgabe `rinne_m` 4 ist zu klein. Vorschlag: leere Säulen abfangen. Umgehung: `rinne_m` 25, `fuss_sprung` 2.5, `fuss_grad` 50.

- **Namen wie „Punkt 2.466“ (Liste H, 24.12.2026, nicht geändert).** Ein so gesetzter Name über `namen` gilt in `pruefen.py` als namenlos und braucht dann 100 m Schartenhöhe. Umgehung: anderer Name.
- **Alte Landkarte nach geänderter Grenze (Liste O, 24.12.2026, behoben).** `laden.py` hob die Landkarte nur unter der Kartennummer auf. Wurde die Grenze verschoben, fehlten im neuen Teil Wege, Namen und Gewässer. Jetzt steht der Kasten im Dateinamen. Wer heute Nacht die Grenze geändert hat: `osm.json` im Arbeitsordner löschen, `ab laden`.
- **Ring bei zwei fernen Zielen (Liste O, 24.12.2026, behoben).** `neu.py` legte auch um zwei Berge in 20 km Abstand enge Ringe. Jetzt nur noch unter 6 km.
- **Verweis bei leichtestem Weg und Abstieg lässt sich nicht aufheben (Liste N, 24.12.2026).** `folgt_route` mit null wirkt nicht, weil `bau.py` (rund um Zeile 656) beide immer zu Verweisen macht. Fällt nur an unbestiegenen Bergen auf (Gangkhar Puensum), dort zeigen sie auf einen gescheiterten Versuch. Nicht geändert. Vorschlag: an unbestiegenen Bergen beide weglassen.
- **Ziel verschoben, Karte schon gebaut (Liste N).** `laden.py` übernimmt den alten Kasten aus `massive/ORDNER/massiv.json`. Dann auch diesen Ordner im eigenen Klon löschen, nicht nur `~/mm_arbeit`.

- **Steiler Kamm wird zur Säge (Liste H, 25.12.2026, nicht geändert).** `hoehen_putzen.py`, `grat_nachformen` bei 5 m Raster. Vorschlag: Schalter `breite_m`. Umgehung: mehrere Linien nebeneinander.

- **`grenze_dazu` wirkt mit `grenze_ring` nicht (Liste H, 25.12.2026, nicht geändert).** `grenze.py`, `ring`.

- **Nachformen braucht bei sehr großen Karten zu viel Speicher (Liste G, 25.12.2026, nicht geändert).** `wandform.py` und `tuerme.py` mit `profil` rechnen über die ganze Karte und brechen bei rund 600 km² auf 5 m ab. Vorschlag: nur im Ausschnitt rechnen. Umgehung: `formen`, `grat_nachformen`, `tuerme` ohne `profil`.

- **Löcher in den groben Höhen, Kanada (Liste G, 25.12.2026).** An sehr steilen Bergen fehlen bis 530 m. Das frei nutzbare CDEM von NRCan hat dort Werte, Beispiel `verfahren/nacht/flicken_83_1.py`. Vorschlag: eigene Quelle `quellen/cdem.py`.

- **Routen laufen über Seen (Nacht D, 25.12.2026, Karte 211.1 Monte Sarmiento).** Die Routensuche behandelt Wasserfelder als begehbar. Die Route von 1993 läuft rund 150 m über das Westende eines Sees. Vorschlag: Wasserfelder in der Wegsuche sperren oder sehr teuer machen. Karte so hochgeladen.
- **J, 25.12.2026. Satellitenbild nur halb gefüllt, ohne Warnung** (`laden.py` mit `daten.bild`, Picos de Europa, 48 % leer). Es zählt nur, wie wenig Wolken eine Aufnahme hat, nicht wie viel vom Stück sie deckt. Umgangen mit `bild_aufnahmen`. Vorschlag: Aufnahmen nach Abdeckung wählen und ab 5 % leer eine Zeile mit `!`.

- **Kegel an gehobenen Gipfeln (Liste O, 25.12.2026, nicht geändert).** `hoehen_putzen.py`, `spitzen_kappe` ab Zeile 107 legt im ganzen Umkreis einen Kegel mit 58 Grad über die Wand und schüttet sie bei großem Umkreis zu. Vorschlag: höchstens 50 m. Umgehung: Umkreis 45 m setzen.
- **`grenze.py` Zeile 148 (Liste N, 25.12.2026).** Liegt ein Punkt aus `grenze_punkte` außerhalb der groben Höhen, bricht es mit IndexError ab statt auf `grob_rand` hinzuweisen. Umgehung: `grob_rand` größer setzen.
- **Vier freie Höhenquellen mit demselben Loch (Liste N).** Am Namcha Barwa zeigen NASA, Copernicus, ASTER und ALOS auf 3 mal 3 km ein Tal statt des Gipfels. `gipfel_heben` zieht dann auch den Nachbargipfel mit hoch. Geholfen haben `luecke_glatt` und `grat_nachformen`.

- **Einzelner Vulkan mit mehr als zwei Zielen wird viel zu groß (Liste H, 25.12.2026, nicht geändert).** `neu.py` setzt `grenze_ring` nur bis zwei Ziele, am Mount Kenya kamen 844 km² heraus. Vorschlag: nach dem Abstand der Ziele entscheiden. Umgehung: `grenze_ring` von Hand.

- **Gipfelsperre schaltet sich still ab (Liste E, 25.12.2026, nicht geändert).** Liegt der Gipfel im Raster mehr als 15 m unter der amtlichen Höhe, zählt keine Route als Gipfelroute und `gipfel_sperren` (`bau.py`) tut nichts, ohne Warnung. Betroffen waren Hicks, Dampier, Tasman. Vorschlag: letzten Wegpunkt am Gipfel nach dem Abstand zum Ziel erkennen, nicht nach der Höhe. Umgehung: Punkt mit eigener Höhe in `massiv_X_wege.json`.
- **Routen ohne Wegpunkte verschwinden (Liste E, 25.12.2026, nicht geändert).** Routen der Recherche mit `ohne_linie` stehen weder in `routen.json` noch unter `raus`. Am Mount Cook sind es Gledhill Buttress, Terminator, Tom and Bill, insgesamt haben rund 60 Dateien der Recherche solche. Vorschlag: am Ende von `bau.py` als Eintrag mit leeren Feldern anhängen.
- **Dunkler Schotter wird Wald (Liste E, 25.12.2026, nicht geändert).** Breite Kiesbetten in Neuseeland (Rakaia) erscheinen teils als Wald (`bau.py`, um Zeile 108). Vorschlag: sehr flacher Boden neben Flüssen ist Schotter.
- **`grenze_punkte` rückt bis 360 m (Liste E, nicht geändert)**, und ohne Schalter lief `grenze.py` am Mount Cook über 1.568 km² bis zur Küste. Umgehung: Punkte dichter setzen.
- **Zwischenpunkt ohne Namen (Liste E, behoben).** `recherche.py` brach bei neuen Punkten mit leerem Namen ab. Sie heißen jetzt Zwischenpunkt.

## Zacken am oberen Rand eines Wandnetzes (Betreuer, 25.12.2026)

Spitzkoppe (164.1), Südwestwand: Bei 1.472 m springt die Linie rund 50 m zur Seite bis (6678, 7420, 1500) und gleich wieder zurück. Beide Wegpunkte liegen richtig, dazwischen ist keine Querung beschrieben. INXS läuft über denselben Punkt.

Ursache in `bau.py`, `punkt()` in `routen_felder`: Dort endet das Wandnetz auf 1.500 m. Die gerade Linie läuft darüber hinaus, und weil die Höhe dreifach zählt, ist der nächste Wandpunkt eine Säule weiter drüben, die höher reicht. So kommen auch zwei bis drei falsche Felder in die Route.

Vorschlag nach der Nacht: Liegt der gefundene Wandpunkt am oberen Rand des Netzes und seitlich über 15 m daneben, gilt das Gelände. Danach in allen Karten solche Zacken suchen und nur die Routen neu rechnen (`karte.py KARTE routen`), die Felder bleiben. Echte Querungen und Pendel nicht glätten, die stehen als Wegpunkt oder Abschnitt in der Recherche.
- **J, 25.12.2026. Zu hohes Feld in einer sehr hohen Wand** (`bau.py`, `form_retten` teilt es, `umschlossen_weg` legt es gleich wieder zusammen, Trollwand). Karte blieb bei `FERTIG: nein`. Umgangen mit `waende_auto` `steil` 67. Vorschlag: die Ausnahme für zu hohe Felder in `umschlossen_weg` auch in Wandnetzen anwenden.

- **`tuerme` ohne `profil` bricht beim Laden des Eises ab (Liste H, 25.12.2026, nicht geändert).** `tuerme.py`, `eis_setzen`, `turm.npz` fehlt dann. Vorschlag: `eis_setzen` nur aufrufen, wenn ein Turm ein `profil` hat. Umgehung: `grat_nachformen`.

- **packung.py, Zeile 230 (Nacht A, Ojos del Salado).** Ist das Gitter etwas breiter als 8.192 Spalten (hier 8.202), fehlt beim Zusammensetzen eine Elternkachel und der Lauf bricht mit KeyError (1, 0) ab. Umgangen, indem die Grenze um 2,4 km gekürzt wurde.
- **wegpunkte.py, Zeile 157 (Nacht A, Ruiz).** `lagen.py rechnen` brach mit IndexError ab, vermutlich wegen zweier Routen ohne Wegpunkte.

- **Route ganz ohne Wegpunkte (Liste G, 25.12.2026, nicht geändert).** `wegpunkte.py` um Zeile 178 bricht ab (Inferno Route, 75.1). Vorschlag: solche Routen überspringen. Umgehung: `wegpunkte_genau`.

- **Rücken nach der Himmelsrichtung trifft auch Zustiege (Liste G, 25.12.2026, nicht geändert).** Am Forbidden Peak kamen Zustiegspunkte auf die falsche Bergseite. Vorschlag: nur Punkte ab Wandfuß oder Gratbeginn rücken. Umgehung: `"richtung_selbst": false`.

- **Handgesetzte Lager werden verschoben (Liste O, 25.12.2026, nicht geändert).** `wegpunkte.py` ab Zeile 84, `richtung_selbst` verschiebt auch Lager und übergeht `wegpunkte_korrektur`. Vorschlag: Lager und Punkte von Hand auslassen. Umgehung: `richtung_selbst` auf false.

- **Klettergarten, runder Turm: Naht wölbt sich mit (Liste H, 25.12.2026, nicht geändert).** `klettergarten.py`, `routen()`. Bei `rund` liegen dann Randpunkte neben dem Gelände. Vorschlag: Wölbung an der ersten und letzten Säule auf null. Umgehung: offener Ring mit gleichem Anfang und Ende, `gelaende_heben` false.

- **Bilder aus `kletter.py` bleiben schwarz (Liste H, 25.12.2026, nicht geändert).** `foto()`, vor der Aufnahme `MM.bild()` abwarten.

- **Abseilen und leichtester Weg vertauscht (Liste H, 25.12.2026, nicht geändert).** `kletter.py neu` macht aus dem Abseilen einen Verweis auf den leichtesten Weg und lässt den leichtesten Weg als eigene Linie stehen. Umgehung: in der Konfig berichtigen.
- **J, 25.12.2026. `lagen.py gipfel setzen` rückt weiter als `suche_m`** (Svolværgeita, 1,5 km auf einen fremden Gipfel). Vorschlag: nie weiter rücken als `suche_m`. Außerdem liest `lagepruefung.py` Himmelsrichtungen aus Eigennamen (West Indian Face).

- **`lagen.py rechnen` brach ab, wenn ein Wegpunkt außerhalb der Karte liegt (Liste H, 25.12.2026, behoben).** `wegpunkte.py`. Solche Routen (Anmarsch von weit her) bleiben jetzt, wie sie in der Recherche stehen, der Rest wird gerechnet.

- **Trockentäler als Flüsse (Liste H, 25.12.2026, behoben).** Schalter `wasser_linien`: false.

- **Lawinen in den Tropen (Liste H, 25.12.2026, nicht geändert).** `gefahren.py` nimmt Schnee schon ab 300 m unter der Baumgrenze an, am Ras Dashen gab das 1.346 Lawinenhänge. Umgehung: `schnee_ab` 9999. Fertige Karten zwischen den Wendekreisen darauf ansehen.
- **J, 25.12.2026. `lagen.py rechnen`** übernimmt Punkte nicht, die mit `setzen` berichtigt sind, und schreibt die falschen wieder (Stetind). Bei Zielen ohne Gipfel zieht es alle Ausstiege auf den Zielpunkt (Verdon). Vorschlag: berichtigte Punkte als fest nehmen, bei Zielen ohne Gipfel die Ausstiege der Recherche lassen.

- **`wandform` braucht viel mehr Speicher als geplant (Liste H, 25.12.2026, nicht geändert).** Am Giant's Castle (53 Millionen Punkte) wurde `laden_hoehen` zweimal bei über 6 GB beendet, geplant waren 1,7 GB. Vorschlag: mit `wandform` rund 120 MB je Million Punkte einplanen. Umgehung: gröberes Raster (`res` 7).

- **Trockene Flussbetten als Fläche bleiben blau (Liste H, 25.12.2026, nicht geändert).** `wasser_linien`: false wirkt nur auf Linien, nicht auf `wasser_flaechen` (`bau.py`, `wasser.py`). Vorschlag: gleicher Schalter für Flächen.

- **Abbruch bei Routen ohne Wegpunkte (Liste O, 25.12.2026, nicht geändert).** `wegpunkte.py`, Zeile 178. Umgehung: `wegpunkte_genau`.
- **Mindestwert der Wände nach geänderten Linien (Liste O, 25.12.2026).** `ab routen` reicht nicht immer, sicher ist `ab bau`.

- **J, 25.12.2026. `neu.py` und altes Vulkangestein.** Andesit und Rhyolith ohne Krater und Asche (Toubkal, Korsika) sind keine Vulkane, dort `vulkan` von Hand herausnehmen. Vorschlag: nur wenn die Recherche auch Krater, Asche oder Lava nennt. Basaltgänge zählen seit heute nicht mehr.

Nacht C, 25.12.2026
- `lagen.py rechnen` übergeht einen mit `setzen` berichtigten Punkt, wenn er in der Recherche „geschätzt“ ist, und schreibt für Verweise (leichtester Weg, Abstieg) eigene Linien in `wegpunkte_…json`. Umgangen durch Löschen der Einträge (Kasbek, 72.1).
- Bildwahl prüft nicht, ob die klarsten Aufnahmen das ganze Stück decken. An 197.1 waren 56 %, an 93.1 69 % des Bilds leer. Umgangen mit `bild_aufnahmen` oder `bild_anzahl` 24.
- `vulkan.eis_heute` hat die Helligkeit .42 fest, im Schatten verschwindet Eis (Aconcagua Südwand).
- Rückt ein Randpunkt die Grenze des Rings über das Gitter hinaus, meldet `pruefen.py` nur „Randfelder fehlen“.
## Leere Rechtecke im Satellitenbild (Liste L, 25.12.2026, behoben)

Trafen die ersten vier Aufnahmen einer Bildkachel nur einen Zipfel des Ausschnitts, gab das Programm die ganze Kachel auf. Der Teil blieb leer und wurde zu nacktem Fels. An der Marmolada war so ein Rechteck von rund 12 mal 12 km braun, beide Prüfungen sagten trotzdem ja. Behoben in `werkzeug/daten.py` und `programm/laden.py`. Zu erkennen in schon gebauten Karten an der Warnung „Satellitenbild ist zu … % leer“ in `laden_bild.log` oder an einem braunen Rechteck mit geraden Kanten in der Übersicht. Reparieren geht ohne neue Höhen: Bild neu laden, nur die betroffenen Einheiten (`einheit_NN.pkl`, `roh_NN.pkl`) löschen und `karte.py` weiterlaufen lassen.
- **Ladeschritt kommt nie dran (138.1 und 251.1, 25.12.2026).** Behoben in `sperre.py` (f7dde2f): Ein Ladeschritt, der allein laufen muss, meldet sich jetzt als wartend an.

- **Lagen von Hand werden überdeckt (Liste P, 25.12.2026, nicht geändert).** Orte und Punkte aus `lagen.py rechnen` (`wegpunkte_X.json`) gehen vor `setzen` (`orte_korrektur`), berichtigte Hütten bleiben so am alten Platz. Vorschlag: `setzen` löscht den Eintrag dort selbst. Umgehung: Einträge der Route von Hand löschen.
- **`rechnen` läuft im Kreis (Liste P, nicht geändert).** Punkte auf gleicher Höhe ergeben Schleifen und falsche Abseilstellen (Komado Grat am Tsurugi). Umgehung: Zwischenpunkte neu legen.
- **Routen still vergessen (Liste P, behoben).** Dateien der Recherche mit `NEU_Gebiet_Name` statt `NEU|Gebiet|Name` wurden nicht gefunden, am Hotaka fehlten so 26 Routen. Fertige Karten sind nicht betroffen (nachgesehen).
- **Alte Raster nach abgebrochenem Laden (Liste P, behoben).** Lag ein Höhenraster in anderer Größe im Arbeitsordner, lag alles bis 1 km daneben. `laden.py` löscht es jetzt.
- **Japan mit 1 m Höhen (Liste P, behoben).** `japan_1m` lud viel zu viel und sprengte den Speicher. Bei 5 m Raster reicht `japan`, die Höhen sind gleich.
- **Japanische und chinesische Schrift** erscheint in den Bildern von `bilder.py` als Kästchen, in der Karte ist sie richtig (Liste P, nicht geändert).
- **Klettergebiet als Gipfel zu weit gerückt (Liste G, 25.12.2026, nicht geändert).** `lagen.py KARTE gipfel setzen` nimmt im Umkreis von 1,5 km jede Stelle mit passender Höhe, die Index Town Wall kam 1,1 km weg. Nach `gipfel setzen` ansehen, ob ein Ziel mehr als 300 m gewandert ist.

- **Zustiege durch Seen (Liste G, 25.12.2026).** `rechnen` achtet nicht auf Wasser. Bei fertigen Karten zeigt es `python3 verfahren/programm/seen_pruefen.py ORDNER`.

- Copernicus mit 30 m fehlt für Aserbaidschan (N41 E047 und E048, Fehler 404). `werkzeug/daten.py` hält fehlende Kacheln für Meer und stürzt ab, wenn alle fehlen. An 74.1 mit den 90-m-Kacheln umgangen. Vorschlag: bei 404 die 90-m-Kachel als Ersatz laden und das melden. Karten in Armenien und Aserbaidschan trifft es genauso.
- Behoben: Gletscher als runde Scheiben (kleine Gletscher im Kaukasus). Neuer Schalter `eis_bild`, siehe Anleitung.

- **Überhang mit Eiswert über nacktem Fels (Liste O, 25.12.2026, nicht geändert).** Abschnitte „Dach und Überhang“ mit Eiswert machen `widerspruch.py` rot. Umgehung: Eis mit `abschnitt_korrektur` auf 0.

- **Satellitenbild mit leeren Streifen (Liste G, 25.12.2026, nicht geändert).** `werkzeug/daten.py`, Funktion `bild`, nimmt je Kachel die Aufnahmen mit den wenigsten Wolken, auch wenn sie nur einen Randstreifen zeigen. Am Mount Olympus war dadurch ein Drittel der Karte braun statt Wald. Vorschlag: Aufnahmen mit viel leerer Fläche auslassen (`s2:nodata_pixel_percentage`). Umgehung: `bild_klar` mit einer Liste voller Aufnahmen. Zu erkennen in `laden_bild.log` („leer“ über 5 %) und an geraden Kanten in der Übersicht.
- **Punkt wird still übergangen (Liste N, 25.12.2026).** `lagen.py setzen` nimmt „KENNUNG|Name“ an, `rechnen` beachtet danach nur „Name“ oder „Berg|Name“ (`wegpunkte.py`, Zeile 110). Umgehung: direkt in `konfig/wegpunkte_…json` berichtigen.
- **`gipfel setzen` kann auf einen Messfehler springen (Liste N).** Am Lapche Kang saß der Gipfel dadurch 280 m daneben auf einem falschen Zacken der NASA-Höhen, danach gab es den Berg zweimal. Liegt der neue Punkt über 150 m neben der Landkarte, mit Copernicus vergleichen.
- **`karte.py KARTE ab routen` ohne fertigen Bau (Liste N)** bricht mit „roh_01.pkl fehlt“ ab. Dann `ab bau`.

- **Dünne Zungen am Rand des Stücks (Betreuer, 25.12.2026, nicht geändert).** `laden.py`, `dom.npy`: Läuft die Grenze zweimal dicht nebeneinander, bleiben Landstreifen von 20 bis 40 m, in die kein Feld passt, und `pruefen.py` sagt nein (134.2). Dort in `dom.npy` und `einheit.npy` von Hand entfernt. Vorschlag: das eigene Gebiet nach dem Zeichnen der Grenze einmal glätten (öffnen mit 50 m).

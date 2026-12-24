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
| packung.py | Höhenschritt 0,125 m statt 0,1 m, wenn ein Stück mehr als 6.500 m Höhenunterschied hat | 16 Bit reichen bei 0,1 m nur für 6.553 m, der Khumbu hat über 7.000 m. Das Format sieht den Schritt im Kopf vor, alte Karten bleiben gleich | allgemein |
| bau.py | Läge auf der geraden Linie zwischen zwei Wegpunkten ein Kamm oder ein Tal (über 100 m), sucht sich dieses Stück den leichtesten Weg | der Normalweg am Makalu lief sonst quer über einen Felsgrat | allgemein |
| bau.py | Flacher Zustieg vor einer Wand ist ein eigener leichter Abschnitt „Zustieg zum Wandfuß“ | sonst wurde Moräne zu Fels 5 | allgemein |
| bau.py | Wege aus OpenStreetMap nur bis `wege_bis_z` und nicht über Spaltenfelder | im Eisbruch und an der Lhotse-Flanke stehen dort die Kletterrouten als Weg | allgemein für Himalaya |
| bau.py | Hat die schwerste Stelle nur in einer von mehreren Einheiten keinen Platz, bleibt die Route | die Česen-Route am Lhotse fiel wegen drei Feldern im Talboden ganz heraus | allgemein |
| bau.py | Seen und Flüsse werden in schweren Abschnitten umgangen wie Wanderwege, ein Dach hat Fels als Boden, zwei Lager auf einem Feld behalten den besseren Platz | die Prüfungen fanden sechs solche Felder | allgemein |
| stueck.py | Gipfelnamen in lateinischer Schrift (`lateinisch`), Umschrift in der Konfig (`namen_umschrift`), Befehl `massivliste` für die Nebengipfel | in OpenStreetMap stehen dort chinesische und nepalesische Namen, und die Trekkingberge in `daten/genehmigungen.json` schreiben sich anders | allgemein für Asien |
| bau.py | `eisbruch_ab_grad` und `eisbruch_wert` in der Konfig: Gletscher mit sehr vielen Spalten ist ab 11 Grad überall Eis 3 | nur die Route selbst war schwer, daneben ging man zu Fuß durch den Khumbu-Eisbruch | allgemein |

## Für die Karten nach dem Everest (24.12.2026)

Aufruf jetzt `sh verfahren/landschaft/khumbu/bau.sh NN`, der Everest ist die 1. Eine Karte ohne neue Einträge in der Konfig wird gerechnet wie bisher, außer wo unten etwas anderes steht.

| Datei | Änderung | Grund | Gilt |
|---|---|---|---|
| anlegen.py, k.py (neu) | Konfig einer Karte aus Kartenliste und Massivliste, Wegpunkte nach dem Bild setzen und auf ihre Höhe einrasten, Turmrouten nach der Himmelsrichtung der Wand | neun Karten nacheinander | Himalaya und Karakorum |
| bau.py, `recherche` | Nur die Ziele der Konfig, mehrere Ordner möglich (`recherche`). Ein Gipfel, der gerückt ist, nimmt seine Wegpunkte mit. `Kennung\|Name` setzt einen Wegpunkt nur für eine Route | mehrere Stücke teilen sich eine alte Nummer | allgemein |
| grenze.py | Stück aus der Konfig, `grenze_prom`, `grenze_dazu`, `ziel_nah_m` (Berge direkt neben einem Ziel gehören dazu) | das Ziel Chobutse fiel sonst aus dem Stück | allgemein |
| nachbar.py, nachbar_eintragen.py (aus G3), grenze.py, laden.py, stueck.py, hoehen_putzen.py | Fertige Nachbarn stehen fest: Rand Punkt für Punkt, ihre Höhen genau übernommen, der Unterschied läuft über 200 m aus, jedes Randfeld kennt sein Nachbarfeld | P312 | allgemein |
| hoehen_putzen.py | Ein angehobener Gipfel läuft auch über das Suchfenster hinaus sanft aus | sonst stand am Melungtse ein eckiger Block | allgemein, Fehler. Am Everest höchstens 36 m, dort ohne Folgen |
| hoehen_putzen.py | `gipfel_dazu` (Nebengipfel anheben), `tuerme` (Felstürme nachformen) | Nameless Tower fehlte um 840 m | allgemein |
| stueck.py | Einheiten je Berg, wenn keine Gruppen in der Konfig stehen, zwei nebeneinander, Wiederholung bei Speichermangel, Warten auf freien Speicher | Zeit und Speicher | allgemein |
| stueck.py, zusammen | `massive/index.json` nach dem Ordner statt nach der Nummer | zwei Karten mit der 3 | allgemein |
| bau.py, `waende_sperren` | Auch bei Vergleichswert 7 zählt spiegelglatter Fels zwischen 60 und 70 Grad als 7 (bisher nur bei 8) | eine Wand ließ sich sonst nicht sperren | allgemein |
| bau.py | Steinschlag hoch aus der Recherche nur bei brüchigem Fels, in Rinnen oder wenn die Beschreibung ihn nennt | Nachtrag vom 24.12.2026 | allgemein |
| seiten.py (neu) | Himmelsrichtung im Namen gegen die gebaute Linie | Nachtrag vom 24.12.2026 | allgemein |
| gipfellage.py, gipfelliste.py, grenzbild.py, lage.py, routenbericht.py, fotos.py, bilder.py, offen.py, stand.py, veroeffentlichen.py (neu) | Prüfen, Bilder, Bericht, Veröffentlichen | | allgemein |
| index_eintrag.py (neu) | Eintrag in `index.json` des Kartenprojekts auf den Stand der anderen gesetzt, auch nach einem Konflikt beim Hochladen | mehrere Chats laden gleichzeitig hoch | allgemein |
| bau.py, `pruefflaeche` | Die Form der Felder wird im Bau genau wie in der Prüfung gemessen, auch auf den Grenzen der Kacheln | am K2 blieb ein Feld aus vier Punkten übrig, das nur die Prüfung zu schmal fand | allgemein, Fehler |
| form.py | Felder bis acht Punkte werden etwas strenger geformt | sie liegen sonst knapp an der Grenze | allgemein |
| stueck.py, zusammen | Satellitenbild in Streifen statt auf einmal | brach bei großen Karten am Speicher ab | allgemein |
| stueck.py, alle | Einheiten, die das System wegen Speicher beendet, werden bis zu sechsmal wiederholt | mehrere Arbeiten auf einem Rechner | allgemein |
| grenze.py | Randlinie immer geschlossen, auch wenn das Stück den Rand des groben Ausschnitts berührt | Nanga Parbat | allgemein, Fehler |
| hochladen.sh (neu) | beide Projekte hochladen, Prüfungen aus dem Protokoll von bau.sh | | allgemein |
| formtest.py (neu) | findet in einer Minute je Einheit die Felder, die `pruefen.py` zu schmal findet | sonst weiß man erst nach dem Zusammensetzen, was fehlt | allgemein |
| zipfel_abgeben.py, nur_geaendert.py (neu) | Zipfel von einem Punkt Breite zwischen den Feldern eines fertigen Nachbarn gehen an den Nachbarn, veröffentlicht werden dort nur die Dateien mit neuem Inhalt | zwischen K2 und Broad Peak blieben 17 Punkte, die kein gültiges Feld ergeben | allgemein |
| bau.py, wert_nachtragen.py (neu) | `abschnitte_berichtigt` in der Konfig, für fertige Einheiten auch ohne Neubau | Sollwert des Konzepts am Abruzzi-Sporn | allgemein |
| naht.py (neu) | misst die gespeicherten Höhen zweier Karten an ihrer Grenze | P312 | allgemein |

Ablauf für eine neue Karte: `anlegen.py`, `laden.py NN z eis`, `grenzbild.py` (Grenze ansehen, `grenze_dazu` und `grenze_aussen` aus `gipfelliste.py`), dann `laden.py`, `hoehen_putzen.py`, `gipfellage.py` (Gipfel gegen OpenStreetMap), `lage.py NN bild` (Wegpunkte ansehen, mit `k.py` setzen), `hoehen_putzen.py NN nurform`, `bau.sh NN gefahren`, `seiten.py`, `routenbericht.py`, `lage.py NN bild still fertig`, `bilder.py`, `offen.py`, `veroeffentlichen.py`, `stand.py`. Nach geänderten Wegpunkten genügt `stueck.py NN routen` und `bau.sh NN zusammen`, das Rechnen der Routen dauert nur Sekunden.

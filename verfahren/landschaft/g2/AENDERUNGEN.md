# Was gegenüber dem gemeinsamen Bauprogramm geändert ist (G2, Matterhorn und Weissmies)

Ausgangspunkt ist `verfahren/` vom 24.12.2026 (Stand nach Schritt 4c). „Allgemein“ heißt, die Änderung wäre in der gemeinsamen Fassung sinnvoll. Die beiden Prüfungen sind nicht kopiert, benutzt werden die in `verfahren/`. Die Konfigs liegen in `verfahren/konfig/massiv_07.json` und `massiv_305.json`.

| Datei | Änderung | Grund | Allgemein? |
|---|---|---|---|
| alle | Pfade eine Ebene tiefer | eigene Kopie | nein |
| `gefahren.py` | Abbruch der Wechten, Nord und Süd waren vertauscht (`30*(-np.cos(na))`) | Nachtrag vom 24.12.2026, im gemeinsamen Programm auch behoben | ist schon drin |
| `hoehen.py`, `asc.c` (neu) | Höhen aus drei Ländern: Schweiz 2 m, Aostatal 2 m, Piemont 5 m. Die italienischen Daten werden waagerecht und in der Höhe an die Schweiz angepasst, der Rest läuft über 250 m aus | bisher nur Schweiz, für Italien waren 30 m oder 10 m vorgesehen. Beide Stücke nehmen dasselbe Höhenbild, damit sie an der gemeinsamen Grenze gleich sind | ja, auch für Mont Blanc, Gran Paradiso und Bernina |
| `grenze.py`, `stueck_punkte` | Grenze aus Punkten in Tälern und auf Pässen (`grenze_punkte` in der Konfig), dazwischen der tiefste Weg | Das Verfahren mit selbständigen Bergen gibt hier 1.100 oder 3.800 km² | ja |
| `laden.py`, `stueck.py`, `rand_verbinden.py` (neu) | Fertige Nachbarstücke: ihre Grenze gilt, keine Lücke, jedes Randfeld kennt sein Nachbarfeld, der Nachbar wird nachgetragen | P312, gab es bisher noch nicht | ja |
| `laden.py`, `recherche` | Nur die Ziele des Stücks, mehrere Stücke teilen sich den Ordner `massiv_07` | Matterhorn, Weissmies und Teile vom Mont Blanc haben dieselbe alte Nummer | ja |
| `laden.py` | Satellitenbild in vier Streifen, Wegedaten mit Warten statt Auslassen, wenn der Server bremst | Speicher, sonst fehlen Wege | ja |
| `stueck.py`, `einheiten` | Berge mit Recherche kommen nicht mehr alle in eine Einheit | 44 Berge mit Routen wären fast das ganze Stück | ja |
| `wegpunkte.py` (neu), `bau.py` | Wegpunkte der Recherche werden auf den wirklichen Grat, in die Rinne oder in die Wand gelegt, Hütten und Scharten nach OpenStreetMap, dazwischen Zwischenpunkte | Viele Wegpunkte sind auf der geraden Linie zwischen Hütte und Gipfel geschätzt und lägen neben dem Grat | ja |
| `bau.py` | Festigkeit und Gestein je Berg als Kreis (`gestein.flaechen` mit `umkreis`) | bisher nur eine Linie Nord gegen Süd | ja |
| `bau.py` | Kein Wald über der Baumgrenze | dunkle Felsschatten galten als Wald (aus `patagonien`) | ja |
| `bau.py`, `neben` und `ausweichen` | Mehr Versuche für eine eigene Linie | viele Routen nebeneinander, etwa an der Zmuttnase (aus `patagonien`) | ja |
| `bau.py`, Werte auf der Route | Der Wert eines Abschnitts gilt nur, so weit die Steilheit des Felds passt, die schwerste Stelle liegt auf einem steilen Feld | sonst steht auf einem flachen Absatz eine 5 (aus `patagonien`) | ja |
| `bau.py`, `folgt` | Leichtester Weg und Abstieg sind auch dann Verweise, wenn sie nur die Hälfte ihrer Punkte mit einer Route teilen | bisher nur bei genau gleichen Punkten | ja |
| `ausschnitt.py`, `MM_PROBE` | Kleiner Ausschnitt zum Ausprobieren | Auftrag (aus `patagonien`) | ja |
| `form.py`, `retten` | Letzter Versuch auch mit drei Nachbarn, in der ersten Zeile und Spalte einer Kachel wird wie in der Prüfung gemessen | einzelne Felder blieben zu schmal | ja |
| `bau.py`, `wandstueck` | Springt eine Zeile eines Wandnetzes um mehr als 100 m zu einem anderen Hang, bleibt nur die längere Seite | ein Feld hing ohne Form am Rand | ja |
| `bau.py`, `steile_wege` | Ein schmales Stück Wanderweg durch einen Hang von 50 bis 60 Grad bleibt Weg | es zählte als Kletterfeld und war dafür zu schmal | ja |
| `bau.py`, `eisbruch` | Eisbrüche sind auf der ganzen Breite schwer, Eis 3 (aus `khumbu`) | sonst geht man neben der Route zu Fuß hindurch | ja |
| `bau.py`, `weg_abschnitte` | Ein Wanderweg in einem schweren Abschnitt gehört zum leichten Abschnitt direkt daneben, sonst bekommt er einen eigenen („Letzte Meter am Gipfel“, „Stück auf dem Weg“) | das letzte Feld am Gipfel hieß manchmal wie der Zustieg von der Hütte | ja |
| `bau.py`, `abseil_pruefen` | Abseilen nur, wo Anfang und Ende übereinander liegen, sonst bleibt davon das steilste Feld | am Breithorn liefen Abseilstellen 300 m zur Seite | ja |
| `bau.py` | Steht die schwerste Stelle einer Route in einer anderen Einheit, darf sie hier fehlen | zwei Routen am Castor fielen sonst aus der Karte | ja |
| `bau.py` | Orte mit gleichem Namen gelten nur bis 400 m Abstand als derselbe Ort. Dichte Zwischenpunkte werden gerade verbunden | falsche Ausnahmen, Umwege um Wandnetze | ja |
| `stueck.py`, `routen_verbinden` | Felder in der Lücke zwischen zwei Einheiten bekommen in schweren Abschnitten den Wert, den ihre Steilheit hergibt | sie blieben Gehgelände | ja |
| `stueck.py` | Höhe der Nebengipfel im Modell am Gipfelpunkt gemessen | die Prüfung verglich mit einem Nachbarfeld | ja |
| `packung.py` | Keine negativen Werte beim Packen | Überlauf an Rändern | ja |
| Konfig | `wegpunkte_korrektur` und `abschnitt_korrektur` mit Grund, die Recherche bleibt unverändert | einzelne Punkte lagen im falschen Tal | ja |
| `parallel.sh` | Baut kleine Einheiten zu zweit, große allein | 8 GB Speicher | nein |
| `seiten.py` (neu) | Vergleicht die Himmelsrichtung im Namen jeder Route mit der Seite, auf der sie liegt, und jede Hütte mit OpenStreetMap | Nachtrag vom 24.12.2026, die beiden Prüfungen merken das nicht | ja |
| `wegpunkte.py`, Konfig `wegpunkte_richtung` | Ein Wegpunkt kommt auf die Seite, die der Name der Route nennt, auf seine Höhe, bei Graten auf den Grat | die Recherche legt viele Punkte auf die gerade Linie zwischen Hütte und Gipfel | ja |
| `laden.py`, `steinschlag` | Steinschlag aus der Recherche gilt nur bei brüchigem Fels, in Rinnen oder wo er eigens beschrieben ist | Nachtrag vom 24.12.2026 | ja |
| `nachbar_anpassen.py` (neu) | Wird ein Nachbarstück erst später fertig, gilt seine Grenze, Lücken werden geschlossen, die Höhen gehen über 150 m weich in seine über | Mont Blanc (3.1) wurde fertig, als 3.4 schon gebaut war | ja |
| `bau.py`, `gipfel_orte` | Gipfelpunkte werden auch beim Neurechnen der Routen allein neu gesetzt | berichtigte Gipfel blieben sonst am alten Platz | ja |

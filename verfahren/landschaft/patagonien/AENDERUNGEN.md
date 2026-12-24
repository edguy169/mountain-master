# Was gegenüber dem gemeinsamen Bauprogramm geändert ist

Ausgangspunkt ist `verfahren/` vom 24.12.2026 (Stand nach Schritt 4c). „Allgemein“ heißt, die Änderung wäre in der gemeinsamen Fassung sinnvoll. Die beiden Prüfungen (`pruefen.py`, `widerspruch.py`) sind nicht kopiert, benutzt werden die in `verfahren/`. Die Konfig liegt wie bei allen Karten in `verfahren/konfig/massiv_10.json`, weil `widerspruch.py` sie dort liest.

| Datei | Änderung | Grund | Allgemein? |
|---|---|---|---|
| alle | Pfade eine Ebene tiefer (`verfahren/landschaft/patagonien/`) | eigene Kopie | nein |
| `tuerme.py` (neu) | formt Nadeln aus der Konfig (`tuerme`): je Turm Gipfel und ein Querschnitt je Himmelsrichtung, dazu Pfeiler, Rinnen und Absätze als festes Muster. Am Fuß läuft der Unterschied zum Höhenmodell weich aus. `gipfel_anheben` setzt benannte Nebengipfel auf ihre Kartenhöhe | Die freien Höhen (30 m) zeigen die Nadeln als runde Hügel, am Fitz Roy fehlen 550 m, am Cerro Torre rund 580 m | ja, für alle Gebiete mit Nadeln und groben Höhen (Trango, Torres del Paine, Wadi Rum) |
| `tuerme.py`, `eis_setzen` | An den Türmen ist Eis nur auf flachen Absätzen, auf den Gipfelpilzen und an der Westseite des Cerro Torre | Das Gletscherarchiv zählt die Türme samt Felswänden zum Eis | ja, zusammen mit `tuerme.py` |
| `laden.py` | Copernicus 30 m als Höhenquelle für ein Stück (`hoehen: copernicus`), kubisch auf 5 m und leicht geglättet | Bisher nur Schweiz | ja |
| `laden.py`, `ausschnitt.py` (neu), `grenze.py` | Kleiner Ausschnitt zum Ausprobieren (`MM_PROBE`), eigener Arbeits- und Ausgabeordner | Der Auftrag verlangt erst einen kleinen Ausschnitt | ja |
| `grenze.py`, `stueck_punkte` | Grenze aus Punkten der Konfig (`grenze_punkte`), dazwischen der tiefste Weg | Am Inlandeis gibt es im Westen kein Tal, und mit den zu niedrigen Türmen lief die Grenze mitten durch den Cerro Torre | ja, wo ein Rand auf flachem Eis liegt |
| `bau.py`, `gelaende` | Kein Wald über der Baumgrenze (100 m Spielraum), keine Wiese mehr als 400 m darüber. Dasselbe in `gefahren.py` | Dunkle Felsschatten galten auf 2.700 m als Wald | ja |
| `bau.py`, `eis_und_gefahr` | Raueis und Eispilz auf den Gipfeln und oben an der Westseite des Cerro Torre | neu in dieser Landschaft | ja, nur mit Konfig |
| `bau.py`, `routen_felder` | Ein Wegpunkt an einem Turm rückt auf dem Strahl vom Gipfel an die Stelle mit seiner Höhe | So bleibt jede Route auf ihrer Seite des Turms, die nächste Stelle mit der Höhe läge oft um die Ecke | ja, für Türme |
| `bau.py`, `recherche_alle` | `wegpunkte_korrektur` und `abschnitt_korrektur` aus der Konfig, je mit Grund | Einzelne geschätzte Lagen passen nicht zum Gelände, die Recherche bleibt unverändert | ja |
| `bau.py`, `folgt` | Leichtester Weg und Abstieg werden immer dann ein Verweis, wenn sie eine Route beim Namen nennen und mindestens die Hälfte ihrer Punkte mit ihr teilen | Bisher nur bei genau gleichen Punkten. Abseilabstiege nennen oft nur einen Teil | ja |
| `bau.py`, `neben` und `ausweichen` | Mehr Versuche für eine eigene Linie, zuletzt reicht eine eigene Mischung der Felder. Bis zu 60 statt 16 Runden | An kleinen Wänden liegen bis zu 20 Routen nebeneinander (El Mocho, Guillaumet), sonst fielen welche aus der Karte | ja |
| `bau.py`, Werte auf der Route | Der Wert eines Abschnitts gilt nur, so weit die Steilheit des Felds dazu passt. Die schwerste Stelle liegt auf einem steilen Feld | Sonst stand auf einem flachen Absatz mitten in der Wand eine 8 | ja |
| `packung.py` | Stufen nie kleiner als 0 | Sehr kleine Ausschnitte haben nur zwei Stufen | ja |
| `nebengipfel.py`, `stueck.py` | Gipfel außerhalb des Rasters überspringen, Quellenangaben aus der Konfig (`hoehen_hinweis`, `gletscher_name`) | Ausschnitt, andere Quellen als in der Schweiz | ja |
| `gefahren.py` | Abbruch der Wechten: Nord und Süd waren vertauscht (`30*(-np.cos(na))*-1` heißt jetzt `30*(-np.cos(na))`) | Fehler im gemeinsamen Programm, dort seit 24.12.2026, 14:10 Uhr behoben | ja, schon übernommen |
| `bau.py`, `waende_auto` | Einheit ganz ohne hohe Wand bricht nicht mehr ab | Flaches Land bei El Chaltén | ja |
| `stueck.py`, `einheiten` | `einheit_nah_km` und `einheit_gruppe_km`: nur Berge nah beieinander kommen zusammen in eine Einheit | Mit allen Zustiegen war die Einheit 372 km² groß, der Speicher reichte nicht | ja |
| `bau.py`, `dichte` | Kleinere Felder, wo fünf oder mehr echte Routen auf 60 m nebeneinander laufen, noch kleiner (20 m) ab neun | An der Ostwand der Guillaumet liegen 20 Routen auf 200 m Breite, sonst hat nicht jede ein eigenes Feld | ja |
| `bau.py`, `faecher` | Routen, deren geschätzte Zwischenpunkte auf demselben Strahl liegen, stehen nebeneinander (höchstens 18 m Abstand, zusammen höchstens 230 m breit) | In der Recherche ist oft nur die Höhe bekannt, die Lage steht dann auf einer Linie | ja, für Türme |
| `bau.py`, `gipfel_sperren` | Kein Weg vom Fuß zu einem Zielgipfel ist leichter als seine leichteste echte Route, auch nicht über Scharten und Stücke mehrerer Routen. Gesperrt wird das kleinste Band von Feldern | `waende_sperren` prüft jede Wand für sich. Der Cerro Torre ging über Umwege mit einer 5, jetzt mit 7 | ja, wichtig für alle Berge ohne leichten Weg |
| `bau.py`, `recherche_alle` | `lager_wert` und `orte_dazu` aus der Konfig | Die Recherche gibt den Lagern keinen Wert, und Dorf und Zeltplätze gehören zu keinem Berg | ja |
| `bau.py`, `setze` | Nennt die Recherche Eisschlag oder Spalten, bekommen die Felder mindestens Stufe 2, markant 3 (Spalten 1 und 2) | Bisher nur für Lawinen und Steinschlag | ja |
| `bau.py`, `wegpunkte_route` | Punkte einer einzelnen Route aus der Konfig, mit Grund | Zwei Routen lagen ganz auf anderen | ja |
| `bau.py`, `gipfel_sperren` | Lässt sich ein Gipfel nicht sperren, ohne echte Routen zu ändern, wird der nächstkleinere Wert versucht | Mermoz (5 statt 7), Piergiorgio (6 statt 7) | ja |
| `bau.py`, Werte auf der Route | Steile Felder in einem leichten Abschnitt bekommen einen Mindestwert | Sonst stand auf 76 Grad eine 2 | ja |
| `bau.py`, Schleifen | Wird ein Umweg aus einer Route genommen, macht auch die gezeichnete Linie ihn nicht mehr | An drei Routen lief die Linie bis 800 m neben den Feldern | ja, wichtig |
| `tuerme.py`, `turm` | Absätze und Schultern laufen schräg aus, je Himmelsrichtung verschieden stark und verschieden hoch, dazu Neigung und Buckel in der Fläche. Steile Wände behalten ihre Kanten | Vom Auftraggeber beanstandet, am Fuß und an den Scharten standen waagrechte Bretter | ja, wichtig |
| `tuerme.py`, `formen` | Der Auslauf am Fuß ist mal kurz, mal lang (50 bis 140 m). Der Rand vereister Seiten ist unregelmäßig | wie oben | ja |
| `tuerme.py`, `eis_setzen` | Schnee am Turm nur, wo er liegen bleibt, in Mulden bis rund 45 Grad, auf Rücken bis rund 30 Grad. Kleine Flecken fallen weg | Schnee lag auf jeder flachen Stelle mit gezacktem Rand | ja |
| Konfig 6.1 | Vier flache Stufen unter Cerro Torre, Egger und Standhardt sind steiler | Sie waren in der Vorlage 100 bis 200 m weit fast eben | nein |
| `laden.py`, `loch` | Lücken in den Copernicus-Höhen (`loecher`) werden mit ALOS gefüllt, am Rand ohne Stufe | Am Paine Grande fehlte ein ganzer Berghang | ja |
| `grenze.py`, `laden.py` | Text der Grenzregel aus der Konfig, Punkte im Tal werden beim Laden von selbst benutzt | zweite Karte mit demselben Programm | ja |
| `bau.py`, `wegpunkte_route` | Die Abschnitte wandern mit, wenn ein Punkt eine neue Höhe bekommt | Sonst passten Abschnitt und Punkt nicht zusammen | ja |
| `bau.py`, `route_wert`, `folgt_route` | Wert eines Versuchs ohne überlieferten Grad und Abstieg über eine Aufstiegsroute aus der Konfig, mit Grund | Torres del Paine | ja |
| `bau.py`, `gipfel_sperren` | Das flache Gipfelfeld ist nie schwerer als die leichteste Route | Der Torre Norte hatte oben eine 8, sein leichtester Weg ist eine 7 | ja |
| `stueck.py`, `nachtrag.py` | `namen_dazu` für Gipfel, deren Name auf der Karte woanders steht, `version` aus der Konfig | Nordgipfel des Paine Grande | ja |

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

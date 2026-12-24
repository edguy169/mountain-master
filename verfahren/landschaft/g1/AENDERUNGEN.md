# G1 Mont Blanc: was gegenüber dem gemeinsamen Bauprogramm geändert ist

Ausgangspunkt ist die Kopie von `verfahren/landschaft/patagonien/` vom 24.12.2026 (dort stehen schon die Verbesserungen für viele Routen nebeneinander), ohne das Nachformen der Türme. „Allgemein“ heißt, die Änderung wäre in der gemeinsamen Fassung sinnvoll. Die Prüfungen sind nicht kopiert, benutzt werden die in `verfahren/`.

| Datei | Änderung | Grund | Allgemein? |
|---|---|---|---|
| `hoehen.py`, `aosta.c` (neu) | Höhen aus drei Ländern: LiDAR HD der IGN (Frankreich und bis 1 km über die Grenze), swissALTI3D, DTM der Region Aostatal (2 m). An den Grenzen angeglichen und über 100 m weich verbunden | Die bisherige französische Quelle (RGE ALTI) ist im Hochgebirge geglättet, an der Aiguille du Midi fehlen 58 m, mit LiDAR HD 2 m. In Italien gab es bisher nur 10 m. Beides ist frei und ohne Schlüssel | ja, für alle Karten in den französischen Alpen und im Aostatal (3.4, 3.5, 27.1, 30.1) |
| `grenze.py`, `stueck_punkte` | Grenze aus Punkten der Konfig (`grenze_punkte`), dazwischen der tiefste Weg. `grenze_regel` ist der Text dazu | Mont-Blanc-Gruppe und Combin-Gruppe hängen nur über niedrige Berge zusammen. Nach der alten Regel zerfiel das Stück und lief im Westen aus dem Kasten | ja |
| `laden.py`, `recherche` | Recherche aus zwei alten Nummern (`recherche_auch`), genommen werden nur die Ziele des Stücks | Grand Combin und Mont Vélan liegen unter Nummer 7 | ja |
| `laden.py`, `karte_osm.py` | OpenStreetMap mit Geduld: nennt der Server eine Wartezeit, wird gewartet. `osm_teile` in der Konfig | Sonst fehlen stillschweigend ganze Kacheln mit Wegen und Hütten | ja |
| `laden.py` | `bild_anzahl` (Aufnahmen je Kachel) und `grob_rand` in der Konfig | Speicher (7 GB) bei großen Stücken | ja |
| `bau.py`, `nordgestein` | Gestein und Festigkeit nach Umrissen (`gestein.gebiete`) statt nach einer Linie | Granit, Gneis, Kalk und Schiefer liegen hier nebeneinander | ja, die Linie ist ein Sonderfall davon |
| `stueck.py`, `einheiten` | `einheit_haupt: false`, Berge mit Routen müssen nicht in eine einzige Einheit | 62 Ziele wären eine Einheit mit über 400 km² | ja |
| `gefahren.py` | Abbruch der Wechten: Nord und Süd waren vertauscht (Nachtrag vom 24.12.2026, 14:10 Uhr) | Fehler im gemeinsamen Programm | dort schon behoben |
| `hoehen.py` | Im sehr Steilen (ab 50 Grad, über 2.500 m) zusätzlich das Oberflächenmodell der IGN | Das Geländemodell schneidet schmale Nadeln ab, zum Beispiel am Dent du Géant | ja, für die Alpen mit französischen Daten |
| `bau.py`, `recherche_alle` | Lage der Wegpunkte je Route und der Orte aus `konfig/massiv_NN_wege.json` | Die Recherche hat viele Lagen geschätzt, etliche davon auf der falschen Bergseite. Am Geländebild von Hand gesetzt, die Recherche bleibt unverändert | ja |
| `bau.py` | `folgt_auch` in der Konfig, doppelte Einträge derselben Linie werden Verweise | Zwei Routen dürfen nicht genau dieselben Felder haben | ja |
| `bau.py` | Abseilabschnitt ohne eigenes Feld wird ein gewöhnlicher Abschnitt | Sonst meldet die Prüfung eine Abseilstelle ohne Feld | ja |
| `ausschnitt.py` (neu) | Kleiner Ausschnitt mit eigenem Arbeitsordner | Schneller ausprobieren | ja |

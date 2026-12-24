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

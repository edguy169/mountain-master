# Änderungen am Bauprogramm für Vulkane (Cotopaxi)

Ausgangspunkt ist der gemeinsame Stand nach Schritt 4c (24.12.2026). Alles, was nur eine Zahl ist, steht in `verfahren/konfig/massiv_96.json`. Format und beide Prüfungen sind unverändert, `bau.sh` ruft die gemeinsamen in `verfahren/` auf. Nicht mitkopiert sind deshalb `pruefen.py` und `widerspruch.py`, dazu fünf Hilfsprogramme, die nur für die alten Karten da sind (`blindprobe_vergleich.py`, `wandvergleich.py`, `linien_suchen.py`, `gelaende_neu.py`, `stufenbild.py`).

| Datei | Änderung | Grund | Für wen |
|---|---|---|---|
| alle | Pfade zwei Ordner höher, Konfig weiter in `verfahren/konfig/` | eigener Ordner | nur Kopie |
| `vulkan.py` neu | `schaerfen` und `formen`: verwaschene Felswand waagerecht auf ihre echte Steilheit zusammenziehen (Konfig `formen`). Alle Höhen bleiben aus den Daten | Bei 30 m Höhendaten ist eine 100 m hohe Wand zu flach und bekommt kein Wandnetz | allgemein gut, für jede Karte mit groben Höhen |
| `vulkan.py` | `kraterlinie`: findet die Kraterwand rundherum selbst | Kraterränder | Vulkane |
| `vulkan.py` | `eis_heute`: Gletscherarchiv auf das beschneiden, was die Bilder als Eis zeigen (Konfig `vulkan.eis_heute`) | Archiv von 1998, Bild und Recherche von heute, sonst liegt Eis auf rotem Schutt | allgemein möglich, Frage 1 im Bericht |
| `vulkan.py` | `asche`: kahler Boden unter 38 Grad ist Asche und Schutt statt Fels, über 4.700 m kein Gras | Ein junger Kegel ist lose, Schatten sah wie Gras aus | Asche für Vulkane, Grasgrenze allgemein gut |
| `vulkan.py`, `gefahren.py` | `spalten`: Schätzung nach Form und Satellitenbild (Konfig `spalten_geschaetzt`) | Für die Tropen gibt es keine Messung, und die bisherige Schätzung machte jeden Hang über 24 Grad gleich | allgemein gut für Gebiete ohne Messung |
| `gefahren.py` | `schnee_ab`: Höhe, ab der Lawinen losgehen | Bisher 300 m unter der Baumgrenze. In den Tropen liegt dort Asche ohne Schnee | allgemein gut (Tropen, Wüste) |
| `gefahren.py` | `serac_kante`: Eis direkt über einer Felswand bricht ab, die ganze Kante zählt zusammen | Das hängende Eis über der Yanasacha fehlte | allgemein gut, vorher an anderen Karten eichen |
| `gefahren.py` | Wechten fallen auf die richtige Seite (Nord und Süd waren vertauscht) | Nachtrag vom 24.12.2026, 14:12 Uhr | im gemeinsamen Programm schon behoben |
| `gefahren.py` | Der Abbruch beginnt erst dort, wo es auf der Leeseite wirklich 12 m unter der Wechte liegt (bis 120 m weit, sonst zählt die Stelle nicht), nicht fest 30 m daneben | Am breiten Kraterrand lagen 30 m daneben noch auf der falschen Flanke, der Abbruch lief nach außen statt in den Krater | allgemein gut, auch für andere Karten prüfen |
| `laden.py` | `bild_aufnahmen`: genau genannte Aufnahmen statt der wolkenärmsten | In den Tropen ist nie ein ganzes Bild frei, am Berg selbst schon | allgemein gut (Tropen, Patagonien) |
| `laden.py` | Gletscher auch für Karten aus einem Rechteck laden | Fehlte, nur große Stücke hatten Gletscher | allgemein gut |
| `bau.py` | `berichtigt`: Wegpunkte, Orte und zusätzliche Punkte in der Konfig, Höhe kommt aus dem Gelände, Abschnitte wandern mit. `berichtigt.gelaende` nennt Routen, die nie durch ein Wandnetz gehen | Recherche bleibt unberührt, die Karte stimmt trotzdem | allgemein gut |
| `bau.py` | Nur Recherche der Ziele des eigenen Stücks | Nr. 96 hat zehn Vulkane in einem Ordner, deren Verweise standen sonst in der Karte | allgemein nötig |
| `bau.py` | `gleich_wie` und `folgt` der Recherche gelten immer, auch wenn der Name nicht mit „Leichtester Weg“ beginnt | Der Abstieg fiel sonst aus der Karte | allgemein nötig |
| `bau.py` | Leichte Abschnitte suchen sich auch ohne Einheiten den leichtesten Weg | Gerade Linien liefen quer über Stufen | allgemein gut |
| `bau.py` | Keine Wanderwege auf dem Gletscher | OpenStreetMap führt die Aufstiegsspur als Weg | allgemein gut |
| `bau.py` | Am Fuß und an der Oberkante einer Wand gehört das Wandfeld zum Felsabschnitt und das Eis zum Eisabschnitt | Sonst stand am Wandfuß Eis 2 bei 75 Grad | allgemein gut |
| `bau.py` | Beschriebene Spalten und Eisschlag (`gefahr: spalten`, `gefahr: serac`) heben die Stufe auf den Feldern der Route, wie bisher bei Lawine und Stein | A18, bekannte Stellen müssen gefährlich sein | allgemein gut |
| `bau.py` | Kein Wald über der Baumgrenze, `schattenseite`: keine | Páramo ist Gras, am Äquator hat keine Seite dauernd Schatten | Wald allgemein gut, Schattenseite für die Tropen (auf der Südhalbkugel liegt sie im Süden) |
| `bau.py` | Gestein nach dem Untergrund (`flaechen` mit `boden`), `griffe_grenzen` | Asche ist sehr brüchig, junge Lava nie spiegelglatt | Vulkane, als Möglichkeit allgemein |
| `bau.py` | `wandnamen` in der Konfig | „Yanasacha“ statt „Cotopaxi, Nordwand“ | allgemein gut |
| `ausgabe.py` | Quellen und Hinweise aus der Konfig | Dort stand fest das US-Amt | allgemein nötig |
| `nachtrag.py`, `kontrollbild.py` | laden die gemeinsame Prüfung | keine zweite Fassung | nur Kopie |
| `grenze.py` | Stück 110.1 eingetragen | Randlinie | Karte |

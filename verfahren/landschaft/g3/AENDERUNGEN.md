# Was gegenüber dem gemeinsamen Bauprogramm geändert ist (Auftrag G3)

Ausgangspunkt ist `verfahren/` vom 24.12.2026 (Stand nach Schritt 4c). Nicht kopiert sind `pruefen.py` und `widerspruch.py`, benutzt werden die in `verfahren/`. Die Konfigs liegen wie bei allen Karten in `verfahren/konfig/`. „Allgemein“ heißt, die Änderung wäre in der gemeinsamen Fassung sinnvoll.

| Datei | Änderung | Grund | Allgemein? |
|---|---|---|---|
| alle | Pfade eine Ebene tiefer | eigene Kopie | nein |
| `gefahren.py` | Abbruch der Wechten: Norden und Süden waren vertauscht (`30*(-np.cos(na))`) | Fehler im gemeinsamen Programm, dort seit 24.12.2026, 14.10 Uhr behoben. Alle drei Karten sind mit der richtigen Fassung gerechnet | ja, schon drin |
| `laden.py`, `bau.py`, `stueck.py` | `recherche` in der Konfig nennt den Rechercheordner, gelesen werden nur die Dateien der eigenen Ziele | 3.2 und 3.3 haben denselben Ordner `massiv_06` | ja |
| `grenze.py` | Das Stück kommt aus der Konfig (`stueck`), nicht aus einer Liste im Programm | jede neue Karte müsste sonst ins Programm | ja |
| `grenze.py` | `grenze_prom` (Schartenhöhe, ab der ein Berg selbständig ist), `grenze_dazu` (Berge, die dazugehören), `kasten_rand` | mit 600 m wären Écrins 1.512 und Gran Paradiso über 504 km² groß geworden, in der Kartenliste stehen 436 und 113 | ja |
| `nachbar.py` (neu), `grenze.py`, `laden.py`, `stueck.py` | Ein fertiger Nachbar steht fest. Das neue Stück schließt Punkt für Punkt an ihn an, übernimmt in seinem Gebiet genau seine gespeicherten Höhen, und jedes Randfeld nennt sein Nachbarfeld auf der anderen Seite | P312, erstes Stück mit einem schon gebauten Nachbarn | ja |
| `quellen.py` (neu) | Höhen aus mehreren Quellen nacheinander, an der Naht weich angeglichen. Neu: IGN LiDAR HD (Frankreich), DTM der Region Aostatal (2 m), DTM 5 der Region Piemont | Die bisherige französische Ebene zeigt die Barre des Écrins 28 m zu niedrig und die Meije über 50 m, LiDAR HD beide auf 2 m genau. Für das Aostatal gab es bisher nur 10 m | ja |
| `bau.py`, `folgt` | Der Verweis aus der Recherche gilt immer, auch wenn der Eintrag nur „Abstieg“ heißt | so heißen sie in `massiv_33` und `massiv_35` | ja |
| `laden.py`, `berichtigt` | `wegpunkte_korrektur`, `abschnitt_korrektur`, `routen_korrektur`, `orte_korrektur` aus der Konfig, je mit Grund | einzelne geschätzte Lagen passen nicht zum Gelände, die Recherche bleibt unverändert | ja |

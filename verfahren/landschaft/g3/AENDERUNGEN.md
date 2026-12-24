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
| `stueck.py`, `einheiten` | Schartenhöhe und Mindestgröße einer Einheit stehen in der Konfig (`einheit_prom`, `einheit_km2`), Fensterbild für die Prüfung auf Inseln | mit 8 GB Speicher brachen große Einheiten ab | ja |
| `stueck.py`, `feste_grenze`, `winzlinge` | Zipfel und Klippen dürfen die Grenze zu einem fertigen Nachbarn nicht verschieben, einzelne Punkte, die nur über Eck hängen, kommen zum Feld daneben | sonst Lücken oder Überschneidung am Rand | ja |
| `stueck.py`, `alle` | Zwei Einheiten nebeneinander (`MM_PAR`), nur wenn genug Speicher frei ist (`MM_FREI`). Bricht eine ab, läuft sie einzeln noch einmal | halbe Wartezeit | ja |
| `stueck.py`, `routen` | Die Wegpunkte werden jedes Mal frisch gelesen | geänderte Wegpunkte kamen beim Neurechnen nur der Routen nicht an | ja |
| `laden.py`, `osm_nach.py` (neu) | Meldet der Wegedienst zu viele Anfragen, wird gewartet und wiederholt. `osm_nach.py` holt fehlende Kacheln nach | mehrere Chats fragen gleichzeitig | ja |
| `bau.py`, Routen | Läuft eine Linie ein Stück im Kreis, fällt der Umweg auch aus der gezeichneten Linie | die Felder waren schon richtig, das Bild nicht | ja |
| `bau.py`, Boden | Wald höchstens 100 m, Wiese höchstens 500 m über der Baumgrenze | grün schimmernder Fels galt als Wiese | ja |
| `form.py` | weniger Ausgabe | lange Protokolle | nein |
| `lage.py`, `karte.py`, `setzen.py`, `wegpunkte/` (neu) | Wegpunkte im Gelände setzen, Punkt für Punkt mit Höhe geprüft, Ergebnis als `wegpunkte_neu` in der Konfig | die geschätzten Lagen in `massiv_33` und `massiv_35` lagen bis zu mehreren hundert Metern daneben | ja |
| `routenbericht.py` (neu) | Je Route Felder, Länge, Höhe und Gefahren auf einen Blick | Gefahren gegen die Wirklichkeit prüfen | ja |
| `nachbar_eintragen.py` (neu) | Trägt im fertigen Nachbarn die Felder des neuen Stücks in `rand.bin` und `rand.json` ein, sonst ändert sich dort nichts | der Eiger kennt jetzt die Blüemlisalp | ja |
| `veroeffentlichen.py` (neu) | Legt eine fertige Karte ins Kartenprojekt, nur wenn beide Prüfungen ja sagen | | ja |
| `laden.py`, `bau.py` | `stein_nur_beschrieben` in der Konfig (Écrins und Gran Paradiso). Steinschlag aus der Recherche zählt nur, wo der Fels brüchig heißt oder die Stelle eine Rinne ist (Stufe 2, bei sehr brüchigem Fels 3), sonst gilt die Rechnung aus dem Gelände. Beschriebene Lawinenstellen und Eisbrüche Stufe 2, Lawinenkegel 3 | dort steht bei fast jedem Felsabschnitt „Steinschlag, markant“ als Vorgabe. Der Normalweg der Meije und die Dibona lagen damit von unten bis oben in der höchsten Stufe | ja, für alle Recherchen mit dieser Vorgabe |
| `quellen.py`, `loecher` | Einzelne Fehlstellen der Laserdaten in ebener Umgebung werden gefüllt | im Stausee Chambon stand ein 245 m tiefes Loch | ja |
| `nebengipfel.py` | Der Name gilt bis 250 m Entfernung, wenn die Höhe auf 10 m passt. Reine Zahlen sind kein Name | der Ciarforon hieß „Punkt 3.643“ | ja |
| `bilder.py`, `strahl.c` (neu) | Übersicht, Ansicht in 3D und Wand von vorn mit Routen aus den gespeicherten Daten | Bilder für den Bericht | ja |

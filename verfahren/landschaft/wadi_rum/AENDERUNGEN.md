# Wadi Rum, Änderungen am Bauprogramm

Ausgangspunkt ist der Stand nach Schritt 4c. `form.py`, `packung.py`, `kern.c` und die Regeln in `pruefen.py` und `widerspruch.py` sind unverändert. Geprüft wird mit den gemeinsamen Prüfungen in `verfahren/`.

| Datei | Änderung | Grund | Für alle gut? |
|---|---|---|---|
| alle `.py` | Weg zum Hauptordner drei Ebenen höher | Der Ordner liegt tiefer | Nur für die Kopie |
| `wandform.py` (neu) | Formt aus 30-m-Höhen steile Wände: jede Höhenlinie im steilen Teil wandert zur Wandmitte, Fuß, Kante und Gipfel bleiben. Dazu flache Pfeiler | Die Ostwand war ein Hang von 60 Grad, ohne Wandnetz | Ja, für alle Karten mit 30 m und steilen Felswänden. Pfeiler und runde Kuppen passen zu Sandstein und Granit, für andere Gesteine die Zahlen in der Konfig prüfen |
| `laden.py` | Quelle `copernicus_wand`, Quelle allgemein aus der Konfig statt fest Schweiz. `wandform.schonen` lässt den Hang entlang leichter Wege, wie er ist | Stücke außerhalb der Schweiz. Sonst stünde ein Weg mit II in einer senkrechten Wand | Ja |
| `grenze.py` | Stück mit ein oder zwei Zielen: innen ist, was im Kasten aus `karten.json` liegt. Kleine Berge außerhalb zählen mit (`selbstaendig_aussen`), ebener Sand weit außerhalb gehört nicht dazu, keine schmalen Zipfel | Mit einem Ziel brach das Programm ab, in der flachen Wüste lief die Grenze kilometerweit | Ja |
| `gefahren.py` | Bei `wueste` keine Lawinen, kein Eis, keine Wechten | Brach ohne Schneehänge ab | Ja, auch für andere Gebiete ohne Schnee |
| `bau.py`, `wuestenboden` | Sand und Schutt aus Farbe, Neigung und Lage unter Wänden, kein Wald, keine Wiese | Die Regeln für grüne Berge passen nicht | Nur Wüste (`wueste`) |
| `bau.py`, `punkt` | Leichte Abschnitte (bis 3 und bis 60 Grad) springen nicht mehr auf eine Wand, die bis 60 m daneben steht | Der Thamudic Way lief in der Schlucht an der Seitenwand | Ja |
| `bau.py`, `folgt` | Verweis gilt auch, wenn der Eintrag nicht „Leichtester Weg“ heißt | Sheikh Hamdan stand sonst doppelt | Ja |
| `bau.py`, Schluss der Form | So lange nachmessen, bis nichts mehr zu ändern ist, und die Fläche an Kachelrändern genau wie `pruefen.py` rechnen | Ein Feld am Kachelrand galt im Bau als breit genug, in der Prüfung als zu schmal | Ja, unbedingt |
| `stueck.py` | Quellen und Hinweise aus der Konfig, deutsche oder englische Namen der Gipfel (`namen`), Umkreis für Namen (`namen_umkreis_m`, hier 350 m) | Arabische Namen, Punkte in der Landkarte liegen bis 320 m neben dem Gipfel | Ja, der Umkreis je Karte |
| `bau.py`, `stueck.py` (`sandboden`) | Zehnter Boden „Sand“, eingetragen erst beim Zusammensetzen. Sand ist, was im Satellitenbild deutlich rot ist (Rot durch Blau ab 2,45) und wo man geht, bis 34 Grad. Schutt am Wandfuß ab 8 Grad und fester, heller Wüstenboden bleiben Geröll. Zahlen in der Konfig unter `sand` | Vom Auftraggeber entschieden. Felder, Werte und Routen bleiben dadurch gleich, ein Neubau ist nicht nötig | Der Eintrag „Sand“ für alle (macht FIX-4), das Erkennen nur für Wüsten, die Farbgrenze je Karte prüfen |
| `stueck.py` | Versionsnummer der Karte aus der Konfig | Stand sonst immer auf 1 | Ja |
| `routen_lage.py`, `lage.json` (neu) | Setzt geschätzte Wegpunkte auf das Gelände, streckt die Abschnitte im selben Verhältnis, setzt Zwischenpunkte an Fuß und Kante. Alte Werte bleiben in der Recherche | Höhen und Lagen waren grob geschätzt | Das Programm ja, `lage.json` ist je Karte eigen |
| `alles.sh`, `nur_routen.sh`, `test_ausschnitt.py`, `routenliste.py`, `wandblick.py` (neu) | Ganzer Lauf, nur Routen (45 Sekunden), Probe an einem Ausschnitt, Routen zum Durchlesen, Wand von vorn als Bild | Schneller prüfen | Ja |
| `bau.sh` | Entfernt, dafür `alles.sh` | Rief das gemeinsame Programm auf | Nur für die Kopie |

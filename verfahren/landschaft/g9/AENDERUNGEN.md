# Änderungen am Bauprogramm für G9 (Alaska)

Kopie des Programms aus `verfahren/landschaft/khumbu/` vom 24.12.2026. Aufruf `sh verfahren/landschaft/g9/bau.sh SCHLUESSEL`, der Schlüssel ist der Name der Konfig ohne `massiv_` (`14_denali`, `14_deborah`, `14_russell`).

| Datei | Was | Warum | Allgemein gut |
|---|---|---|---|
| alle | Der Name der Konfig ist der Schlüssel, nicht die Zahl. `index.json` wird nach dem Ordner geführt | Alle drei Karten haben die alte Nummer 14 | ja |
| `laden.py` | Nur die Recherchedateien der eigenen Ziele | In `recherche/massiv_14` liegen Ziele von drei Stücken | ja |
| `laden.py`, `amt` | Drei Höhenquellen: USGS (IfSAR 5 m), dazu ArcticDEM und Copernicus zum Vergleich | Die Radarhöhen vom USGS haben an steilen Wänden einzelne Fehler | ja, in Alaska |
| `hoehen_putzen.py`, `putzen` | Es gilt der USGS. Liegt er mehr als 25 m neben der Mitte aller drei Quellen, geht die Höhe bis 50 m gleitend auf die Mitte über. `usgs_vorrang` in der Konfig nimmt Stellen davon aus | An Moose's Tooth lagen die beiden anderen Quellen 75 m zu tief | ja, wo es drei Quellen gibt |
| `laden.py`, `tage` | Satellitenbild als Mitte mehrerer von Hand gewählter klarer Tage (`bild_tage` in der Konfig) | Die Suche nahm für Alaska Aufnahmen, die sich nicht laden ließen | ja |
| `grenze.py` | `grenze_ring` in der Konfig: Umkreis um die Ziele, die Ziele durch das kürzeste Netz verbunden, Rand durch Täler geglättet | Die Regel mit den selbständigen Bergen ergab 3.504 km² und ließ den Mount Deborah als Insel liegen | ja, wo Ziele weit auseinander liegen |
| `gefahren.py` | Abbruch der Wechten wird bis 120 m weit auf der Leeseite gesucht | An breiten Graten fiel er sonst auf die falsche Seite (vom Cotopaxi übernommen) | ja |
| `gefahren.py`, `spalten_bild` | Auf flachem Gletscher (unter 8 Grad) mit glattem Satellitenbild eine Spaltenstufe weniger | Der Kahiltna war sonst auf ganzer Fläche ein Spaltenfeld der höchsten Stufe, dort landen aber Flugzeuge | ja, mit gutem Bild |
| `bau.py` | `abschnitt_korrektur` in der Konfig | Schwerste Stelle nach der Vergleichstabelle im Konzept (Cassin, West Buttress) | ja |
| `laden.py`, `konfig` | Lagen von Hand stehen in der Wegdatei `massiv_SCHLUESSEL_wege.json` | Nachtrag vom 24.12.2026 | ja |
| `bau.py`, `recherche` | Steinschlag aus der Recherche gilt nur bei brüchigem Fels, in Rinnen oder wo er eigens beschrieben ist | Nachtrag vom 24.12.2026 | ja |
| `hoehen_putzen.py`, `spitzen_kappe` | Zwei Nadeln an Moose's Tooth auf ihre bekannte Höhe gekappt und wenigstens so breit wie ein Kegel mit 58 Grad | Das Radar schoss bis 220 m darüber hinaus, das dünne Ende ging im Wandnetz verloren | ja |
| `bau.py` | Abseilstelle ohne eigenes Feld wird ein gewöhnlicher Abschnitt | aus G1 übernommen | ja |
| `stueck.py` | Wegpunkte einer Route aus mehreren Einheiten kommen einmal und in der richtigen Reihenfolge | Sie standen mehrfach und durcheinander da. Khumbu (9 Routen) und Mont Blanc (4 Routen) haben den Fehler noch | ja, wichtig |
| `nebengipfel.py` | Name bis 300 m neben dem Gipfel, wenn die Höhe passt | Die Landkarte setzt Gipfel in Alaska bis 250 m daneben | ja |
| `fertig.py` (neu) | Prüft beide Karten noch einmal, schreibt `offen.md` und kopiert ins Kartenprojekt | | ja |
| `pruefen.py` (neu) | Ruft die gemeinsamen Prüfungen aus `verfahren/` auf und sucht die Karte nach dem Ordner | Gleiche Nummer 14 | ja |

An `verfahren/pruefen.py` und `verfahren/widerspruch.py` ist nichts geändert, keine Regel ist gelockert.

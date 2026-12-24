# Änderungen für G8, Tahquitz (gegenüber `g6`)

Kopie von `verfahren/landschaft/g6/` vom 24.12.2026, ohne `nachbar.py`. Aufruf `sh verfahren/landschaft/g8_tahquitz/bau.sh 132_tahquitz`. Konfig `verfahren/konfig/massiv_132_tahquitz.json`, Lagen von Hand in `massiv_132_tahquitz_wege.json`. `pruefen.py` und `widerspruch.py` sind unverändert.

| Datei | Was | Warum | Allgemein gut |
|---|---|---|---|
| `laden.py`, `scan` | Höhen aus dem Laserscan des USGS mit 1 m, auf das Gitter gemittelt (`hoehen: "scan"`, Kacheln in `laserscan`). Lücken aus der nächsten Kachel, zuletzt aus dem Bilddienst, an der Naht angeglichen | Bessere Höhen ohne Stufe | ja |
| `laden.py` | Rund um den Fels bleibt der Scan mit 1 m erhalten (`fein.npy`) | Für die Wandnetze | ja |
| `laden.py`, `bau.py` | Wegdatei mit `wege`, `orte_berichtigt`, `orte_zusatz`. Die Recherche bleibt unverändert. Steinschlag aus der Recherche gilt nur bei brüchigem Fels, in Rinnen oder mit eigener Beschreibung | Nachtrag vom 24.12.2026 | ja |
| `bau.py`, `feine_wand` | An einem Fels der Konfig haben die Wandnetze 2 m statt 4 m, schon Fels ab 55 Grad und 40 m Höhe zählt als Wand, die Felder sind kleiner, die Wandteile haben Umriss und Namen | 4 m sind für 100 bis 200 m Wand zu grob | ja |
| `bau.py`, `rissfelder` | Felder folgen von Hand gesetzten Rissen und Verschneidungen (`feldlinien`) | 19 Routen auf engem Raum brauchen eigene Felder | ja |
| `kern.c` | Kerne der Felder stehen am feinen Fels doppelt so weit übereinander wie nebeneinander | Hohe, schmale Felder | ja |
| `bau.py`, `deckung` und Rand der Netze | Das Gelände wird nur ausgeblendet, wo die Netze es wirklich zudecken, und der Rand eines feinen Netzes läuft in das Gelände | Sonst sah man an der Kante durch den Fels | ja |
| `bau.py` | Eine Einheit ohne hohe Wand bricht nicht mehr ab | Fehler | ja |
| `bau.py`, `wege_ohne` | Namen von Wegen, die keine Wanderwege sind | Der Kletterabstieg Friction Route steht in der Landkarte als Weg | ja |
| `bau.py` | Wände heißen nach dem nächsten Berg der Landkarte | Alle Wände hießen sonst nach dem einzigen Ziel | ja |
| `grenze.py` | Geht auch mit einem einzigen Ziel | Fehler | ja |
| `nebengipfel.py` | Der benannte Punkt gilt auch, wenn er bis 400 m entfernt auf gleicher Höhe liegt | Tahquitz Peak hat einen breiten Gipfel | ja |
| `stueck.py` | Eine Einheit nach der anderen, kein Gletscherarchiv in den Quellen ohne Gletscher | Speicher, Genauigkeit | Zahl der Einheiten je nach Rechner |
| `stueck.py` | `felsfarbe` und `bild_korrektur` in der Konfig. Überstrahlter weißer Fels wird gedämpft, blaue Schatten werden grau | Der Fels war fast schwarz und die Platten sahen wie Schnee aus | ja |
| `stueck.py` | Maske der Ansicht in voller Größe, wenn es eine feine Wand gibt | Kanten | ja |

`fertig.py` ist noch die Fassung von G6 und wurde hier nicht benutzt.

# Änderungen am Bauprogramm für G8 (Klettergärten in den USA)

Ausgangspunkt ist `verfahren/landschaft/fraenkische/` mit den berichtigten Rändern, alles aus dessen `AENDERUNGEN.md` gilt auch hier. Geprüft wird mit den gemeinsamen Prüfungen in `verfahren/`.

| Wo | Was | Warum | Allgemein gut? |
|---|---|---|---|
| `klettergarten.py`, `fein` | Liest die Kacheln des USGS (1 m, 10 km). Welche gelten, steht in der Konfig unter `laserscan`, geladen wird nach `~/mm_arbeit/usgs/` | Quelle in den USA | für alle Karten in den USA |
| `klettergarten.py`, `scan_flicken` | Umrisse, in denen Löcher des Laserscans bis 9 m Breite aufgefüllt werden | The Maiden ist nur 10 m dick, oben fehlen Messpunkte | für schmale Nadeln |
| `klettergarten.py`, `netz_fuer` | Punktabstand und kleinstes Feld je Fels (`netz_m`, `feld_min_m`), dazu `breite_m` und `hoehe_m` für die Felder | Wände bis 200 m brauchen kein Netz mit 0,5 m | ja |
| `klettergarten.py`, `wand` | `absatz_m` nimmt breite Absätze mit in die Wand, `oben` gibt zu jedem Punkt der Fußlinie einen Punkt an der Oberkante | Rampe in der Redgarden Wall. An runden Pfeilern liefen die Säulen sonst übereinander | ja |
| `klettergarten.py`, `wand` | Kerben sind oben und unten mindestens fünf Säulen breit und nirgends steiler als `flanke` | Sonst entstehen Schlitze | ja |
| `klettergarten.py`, `ohne_netz` | Ein Fels ohne eigenes Netz, die Routen laufen über das Gelände | Platten unter rund 55 Grad zeigt das Gelände mit 1 m genau genug | ja |
| `klettergarten.py`, `laden_kg` | Liegen Felsen nah beieinander, gehört jede Stelle zum nächsten (`abstand_plus` verschiebt die Grenze) | Die Grenze lief mitten durch einen Felsen | ja |
| `klettergarten.py`, `unterbau` | Am Rand eines Netzes reicht das Gelände in der Ausgabe immer bis zur Wand | Keine Lücken an der Seite | ja |
| `spur.py` (neu) | Setzt eine Route aus ihren Wegpunkten in Felder um, am Netz, über das Gelände oder erst das eine und dann das andere. Jede Route behält ihre schwerste Stelle | Bisher musste jede Route ihren eigenen Streifen haben | **ja** |
| `stueck.py` | Felsfarbe aus der Konfig hat bei Klettergärten Vorrang | Das Satellitenbild (10 m) mischt Wald unter den Fels, er wurde fast schwarz | für kleine Felsen |
| `routenbild.py` | Nummer der Karte als Angabe | | ja |
| `punktwolke.py` (neu), `klettergarten.py` `fein` | Holt die Punktwolke des Laserscans für einen kleinen Umriss und macht daraus eine Kachel mit 1 m (Konfig `punktwolke`, Eintrag `punktwolke:NAME` unter `laserscan`). Braucht laspy und lazrs | Das fertige Höhenmodell zeigt nur den Boden, der Hidden Tower (18 m hoch, 10 m dick) war dort gelöscht | **ja**, für schmale Türme in den USA |
| `bau.py`, `gelaende` (`wueste`) | Kein Wald und keine Wiese. Fels ist, was aufragt oder steil ist, der Rest Geröll | Joshua Tree liegt in der Wüste | für Wüsten |
| `spur.py` | `hang_ab` und `weiter`: Route läuft oben über das Gelände weiter. `umweg`: Zwischenpunkte im Gelände. `fuss_dazu`: Feld am Fuß der Abseilstelle gehört zu ihr | Die Wände enden an einer Schulter, der Kopf liegt dahinter | ja |
| `klettergarten.py`, `wand` | `oben_plus`: Säule endet kurz hinter ihrem Punkt an der Oberkante. `oben` geht auch rund um einen Turm | An der Platte der Saddle Rocks liefen die Säulen über den Kopf hinaus | ja |
| `klettergarten.py`, `unterbau` | `_unterbau_m` und `_kante_m`: Gelände liegt unter flachen Absätzen tiefer und taucht an der Oberkante allmählich unter das Netz | Helle Flecken auf Absätzen, Zacken an der Oberkante | ja |
| `klettergarten.py`, `routen` | `griffe_passend`: leichter Weg über steiles Blockwerk bekommt große Griffe. `orte_lage`: berichtigte Lage eines Orts | Prüfregel Steilheit gegen Griffe, falsche Lage in der Recherche | ja |
| `stueck.py`, `zusammen` | `bild_hell` und `fels_im_bild`: Helligkeit des Satellitenbilds, flache Felsköpfe in der Farbe des Felsens | Die Köpfe waren reinweiß | für helle Landschaften |
| `stueck.py`, `bau` | Ein Netz rund um einen Turm wiederholt am Ende seine erste Säule | Sonst bleibt an der Naht ein Spalt (Hidden Tower, Krottenseer Turm) | **ja** |

Alle neuen Schalter sind ohne Eintrag in der Konfig aus. Drei Wandnetze der Karte 148 wurden mit altem und neuem Programm verglichen, sie sind gleich.

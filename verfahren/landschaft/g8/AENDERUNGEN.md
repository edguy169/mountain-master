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

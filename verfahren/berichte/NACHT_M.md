# Bericht Nacht, Liste M, Karakorum, Kaschmir, Kongur

Eine Zeile je Karte, laufend ergänzt.

| Karte | Fläche | Felder | Routen, Verweise | MB | `pruefen.py`, `widerspruch.py` | Falsche Lagen, berichtigt | Annahmen |
|---|---|---|---|---|---|---|---|
| 207.1 Panmah Muztagh | 178 km² (Liste 219) | 89.300 | 26, 10 | 21,7 | ja, ja | 19 von 163 über 300 m, 10 über 1 km, größte 3,1 km (Basislager am Choktoi-Gletscher) | NASA misst 58 %, die Nordwände von Ogre und Latok kaum. Gestein Granit. Lager am Choktoi auf dem Eis am Südrand. Südostpfeiler am Latok III geschätzt |
| 138.1 Batura Muztagh | 778 km² (Liste 361) | 353.979 | 12, 9 | 51,0 | ja, ja | alle 12 Linien neu gelegt, größte 2,3 km (Ultar Sar stand auf dem Bojohagur Duanasir), Passu Sar 0,5 km | NASA misst nur 11 %, westlich des Batura Sar. Grenze von Hand bis in die Täler. Copernicus am Passu Sar 100 m zu hoch, gesenkt. Granit. Linien von 1959 und 2022 geschätzt |
| 251.1 Kongur Shan, Muztagh Ata | 257 km² (Liste 113) | 66.363 | 6, 2 | 14,5 | ja, ja | 7 Punkte vom Programm gesetzt, im Mittel 227 m, Gipfel 290 m gerückt | Linien vom Programm gelegt, geschätzt. Südgrat 2005 von Hand angesehen, kommt über das Becken südlich des Gipfels. Karte größer als die Liste (Westhänge bis ins Tal). Gneis |
| 144.1 Kashmir Himalaya, Nun | 169 km² (Liste 170) | 53.768 | 11, 4 | 10,4 | ja, ja | 25 Punkte vom Programm gesetzt, im Mittel 343 m, Kun 192 m gerückt | NASA misst 48 %, Rest Copernicus. Linien vom Programm gelegt, geschätzt. Westgrat und Nordostgrat am Kun einzeln angesehen, gemeinsamer Zustieg über das Schneeplateau. Gneis |
| 139.1 Himachal Himalaya, Indrasan | 128 km² (Liste 141) | 37.041 | 8, 4 | 6,1 | ja, ja | 18 Punkte vom Programm gesetzt, im Mittel 778 m | NASA misst 1 %, Rest Copernicus. Linien vom Programm gelegt, geschätzt. Das Malana-Basislager steht am Kartenrand auf 4.422 m statt 3.800 m. Indrasan um 114 m angehoben. Granit |
| 140.1 Himachal Himalaya, Hanuman Tibba | 86 km² (Liste 113) | 32.664 | 5, 2 | 5,7 | ja, ja | 11 Punkte vom Programm gesetzt, im Mittel 1 km, zwei Linien von Hand (Südgrat 1912 lief an der falschen Bergseite, zwei Lager im Manalsu-Tal lagen aufeinander) | NASA misst 52 %, Rest Copernicus. Übrige Linien vom Programm gelegt, geschätzt. Das Manalsu-Basislager steht am Kartenrand auf 4.502 m statt 3.505 m. Gneis |
| 250.1 Kongur Tagh | 618 km² (Liste 221) | 191.542 | 11, 4 | 28,7 | ja, ja | 20 Punkte vom Programm gesetzt, im Mittel 292 m. Eine Meldung (Südgrat des Junction Peak) angesehen und richtig, er liegt südlich des Junction Peak und westlich des Gipfels | NASA misst 82 %, Rest Copernicus. Linien vom Programm gelegt, geschätzt. Karte größer als die Liste (bis in die Täler), flaches Vorland im Westen weggelassen, am Westrand gerade abgeschnitten. Gneis |
| 2.3 Masherbrum Mountains, K7 | 165 km² (Liste 209) | 93.396 | 16, 4 | 22,2 | ja, ja | 25 Punkte vom Programm gesetzt, im Mittel 284 m | NASA misst 23 %, Rest Copernicus. Linien vom Programm gelegt, geschätzt. K7 West ist im Gelände 6.631 m statt 6.858 m. K6 um 131 m angehoben. Eine niedrige Felsstufe am Ostrand ohne eigenes Wandnetz. Granit |
| 2.4 Siachen Muztagh, Saltoro Kangri | 1635 km² (Liste 1466) | 559.575 | 16, 14 | 88,6 | ja, ja | 68 Punkte vom Programm gesetzt, im Mittel 837 m, größte 3,0 km. Sherpi Kangri I lag in der Liste 1,2 km westlich des Gipfels | NASA misst 85 %, Rest Copernicus. Linien vom Programm gelegt, geschätzt. Ostgrat des Sherpi Kangri (Versuch 1974) angesehen, er kommt von Osten und endet auf 6.394 m nordöstlich des Gipfels. Zwei schmale Zipfel am Südrand abgeschnitten (rund 0,03 km²). Granit |

## Funde im Programm

- `bau.py`, `routen_felder`: Ein Doppeleintrag (`gleich_wie`) ganz ohne Wegpunkte bricht den Bau ab, sobald die Karte in Einheiten geteilt ist. Umgangen, indem der Doppeleintrag in der Konfig unter `wegpunkte_neu` die Punkte der echten Route bekommt. Vorschlag: im Programm den Gipfel des Bergs nehmen, wenn Wegpunkte fehlen.
- `offen.md` nennt bei NASA-Höhen immer 100 %, auch wo Lücken mit Copernicus gefüllt sind. Der echte Anteil steht in `laden_hoehen.log`.

## Stand und offen

Alle zwölf Karten der Liste sind im Kartenprojekt. Die Zeilen zu 134.2 Hispar, 145.1 Kishtwar und 2.5 Rimo I stehen in `NACHT_W17.md`.

**Später nachsehen**

- **Nachbarn eintragen.** In den fertigen Karten 2.1, 2.3 und 2.5 steht noch nicht, welche Felder der neuen Nachbarn (2.3 und 2.4) angrenzen. In den neuen Karten steht es. Vorschlag: zum Schluss für alle Nachbarn einmal `nachbar.py eintragen` laufen lassen.
- **Ultar Sar (138.1).** Die Recherche setzte ihn auf den Bojohagur Duanasir. Gebaut ist der Südostgipfel nach OpenStreetMap, dort enden auch Südgrat und Südostpfeiler.
- **Passu Sar (138.1).** Copernicus zeigt dort 7.577 m. Gebaut sind 7.476 m wie in der Liste.
- **K7 West (2.3).** Er ist im Gelände 230 m niedriger als in der Recherche und wurde nicht angehoben.
- **Basislager** am Indrasan (Malana) und am Hanuman Tibba (Manalsu) stehen am Kartenrand, die echten liegen 600 bis 1.000 m tiefer außerhalb.

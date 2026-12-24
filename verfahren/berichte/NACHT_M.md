# Bericht Nacht, Liste M, Karakorum, Kaschmir, Kongur

Eine Zeile je Karte, laufend ergänzt.

| Karte | Fläche | Felder | Routen, Verweise | MB | `pruefen.py`, `widerspruch.py` | Falsche Lagen, berichtigt | Annahmen |
|---|---|---|---|---|---|---|---|
| 207.1 Panmah Muztagh | 178 km² (Liste 219) | 89.300 | 26, 10 | 21,7 | ja, ja | 19 von 163 über 300 m, 10 über 1 km, größte 3,1 km (Basislager am Choktoi-Gletscher) | NASA misst 58 %, die Nordwände von Ogre und Latok kaum. Gestein Granit. Lager am Choktoi auf dem Eis am Südrand. Südostpfeiler am Latok III geschätzt |

## Funde im Programm

- `bau.py`, `routen_felder`: Ein Doppeleintrag (`gleich_wie`) ganz ohne Wegpunkte bricht den Bau ab, sobald die Karte in Einheiten geteilt ist. Umgangen, indem der Doppeleintrag in der Konfig unter `wegpunkte_neu` die Punkte der echten Route bekommt. Vorschlag: im Programm den Gipfel des Bergs nehmen, wenn Wegpunkte fehlen.
- `offen.md` nennt bei NASA-Höhen immer 100 %, auch wo Lücken mit Copernicus gefüllt sind. Der echte Anteil steht in `laden_hoehen.log`.

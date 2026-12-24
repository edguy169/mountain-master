# NACHT, Liste F, Yukon, Baffin, Grönland, Ellesmere

Angefangen am 24.12.2026 um 22:20 Uhr. Eine Zeile je fertiger Karte.

| Stück | Karte | km² | Felder | Routen, dazu Verweise | MB | Beide Prüfungen | Falsche Lagen in der Recherche | Annahmen |
|---|---|---|---|---|---|---|---|---|
| 202.1 | Mount Saint Elias | 318 | 110.196 | 8, 2 | 17 | ja, ja | keine auf der falschen Seite, alle 8 Linien und 4 Orte bis 500 m gerückt | Höhen ArcticDEM, Gipfel 5.491 statt 5.489 m. Schiefer, brüchig. Unterer Nordwestgrat und Südwand geschätzt |
| 201.1 | Mount Fairweather | 198 | 78.385 | 11, 5 | 22 | ja, ja | 13 Punkte auf 4 Routen, bis 900 m daneben. In der Kartenliste lag der Quincy Adams 4,4 km falsch, berichtigt | Höhen ArcticDEM, Gipfel 4.668 statt 4.671 m. Schiefer, sehr brüchig. Alle Linien geschätzt, es gibt dort keine Wege in der Landkarte |

## Hängt

Bisher keine.

## Fehler im Programm

| Fund | Folge | Jetzt |
|---|---|---|
| ArcticDEM und REMA zählen die Höhe nicht über dem Meer | Karten in Grönland lagen 44 m zu hoch, Ellesmere 24 m, Antarktis ebenso betroffen | wird an jeder Karte mit den 30-m-Höhen auf Meereshöhe berichtigt, gemessen an vier Bergen |
| Das Alaska-Radar meldet auch in Kanada volle Deckung, ist dort aber nur grob aufgefüllt, und hat am Saint Elias ein kaputtes Stück | verwaschene Nordwände, Stufen | diese Karten nehmen nur ArcticDEM (Schalter `hoehen`), im Programm nicht geändert |
| `lagen.py rechnen` überdeckt von Hand gesetzte Punkte ohne Meldung | gesetzte Lagen gehen verloren | wird umgangen, steht als Hinweis im Auftrag der Agenten |
| Für Baffin und Ellesmere fehlten die Gletscherdaten | Karten ohne Eis | die richtigen Gletscherdaten sind eingetragen |

## Fragen mit Vorschlag

Bisher keine.

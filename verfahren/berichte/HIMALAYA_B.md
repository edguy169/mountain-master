# Bericht Himalaya B, Annapurna (7.1) und Dhaulagiri (8.1)

Stand 24.12.2026. Beide Karten sind fertig und liegen in `edguy169/mountain-master-maps`. Programm `verfahren/landschaft/hima_b/`, alle Änderungen mit Grund in `AENDERUNGEN.md` dort.

| | 7.1 Annapurna | 8.1 Dhaulagiri |
|---|---|---|
| Ordner | `massiv_11_annapurna` | `massiv_12_dhaulagiri` |
| Fläche | 1.150 km² (Liste 832) | 1.128 km² (Liste 496) |
| Felder | 581.612 | 480.277 |
| Routen | 60 Einträge, 44 mit eigener Linie, 16 Verweise | 70 Einträge, 56 mit eigener Linie, 14 Verweise |
| Gipfel | 8 Ziele, 45 Nebengipfel | 7 Ziele, 38 Nebengipfel |
| Größe | 87,7 MB | 55,7 MB |
| Bauzeit | rund 35 Minuten in 8 Einheiten | rund 30 Minuten in 11 Einheiten |
| `pruefen.py` | FERTIG: ja | FERTIG: ja |
| `widerspruch.py` | WIDERSPRUCHSFREI: ja | WIDERSPRUCHSFREI: ja |

## Lagen aus der Recherche
Jede Route wurde auf Karten des Geländes angesehen, vor dem Bau als Wegpunkte und danach als fertige Linie.

| | Annapurna | Dhaulagiri |
|---|---|---|
| Wegpunkte | 240 | 329 |
| mehr als 300 m daneben | 182 | 214 |
| mehr als 1 km daneben | 104 | 86 |
| größter Fehler | 7,4 km | 9,1 km |

Die Berichtigungen stehen in den Konfigs, die Recherche ist unverändert.

## Vergleich
In der Tabelle im Konzept steht keine Route aus diesen beiden Karten. Das Konzept nennt für die Annapurna-Südwand die schwerste Stelle 7. In der Karte hat die Linie von Steck 2013 Fels 4 und Eis 7, die Britische Route von 1970 Fels 5 und Eis 5.

| Route | In der Karte |
|---|---|
| Annapurna, Französische Route 1950 (Normalweg) | Fels 2, Eis 4. Gut die Hälfte der Felder lawinengefährdet, ein Viertel unter Eisbrüchen |
| Dhaulagiri, Nordostgrat 1960 (Normalweg) | Fels 4, Eis 3 |
| Dhaulagiri, Südwestpfeiler 1988 | Fels 7, Eis 5 |

## Gefundene Fehler im Programm
Alle vier stecken vermutlich auch in den anderen Karten oder Kopien.
1. **Wald und Wiese bis auf 6.700 m.** Dunkler Fels im Schatten sah im Satellitenbild grün aus. Jetzt nach Höhe begrenzt.
2. **Gleiche Lagernamen an zwei Bergen.** Eine Route an der Gangapurna lief über 60 km bis zur Annapurna II. Jetzt gilt der Name je Berg.
3. **Gerade Stufe im Gelände**, wo über 3,6 km keine NASA-Messung liegt.
4. **Flache Gletscherbecken wurden zu Fels 5**, wenn der Abschnitt so hieß. Am Dhaulagiri behoben, die Annapurna wurde vorher gebaut.

## Annahmen
- Grenze im Süden durch die Täler gelegt, weil die Kämme dort ohne Tal auslaufen.
- Die NASA misst an der Annapurna 65 Prozent, am Dhaulagiri nur 5. Der Rest ist Copernicus mit 30 m, an sieben Stellen (Schluchten und eine Flanke der Annapurna II) ASTER mit 30 m. Die großen Wände am Dhaulagiri sind dadurch zu weich.
- 20 Nebengipfel und mehrere Ziele auf ihre echte Höhe gezogen.
- Gestein geschätzt, unten Gneis, oben Kalk. Lawinen in der Anzeige halb wie am Everest.
- Alte Basislager liegen am richtigen Platz, aber bis 600 m tiefer als in den Berichten, weil die Gletscher eingesunken sind oder die Höhenangabe nicht passt.

## Fragen mit Vorschlag
1. **Fertige Karten im Himalaya auf Wald in großer Höhe prüfen?** Vorschlag: ja, und nur beim Zusammensetzen berichtigen, das geht ohne Neubau.
2. **Zählt der Fang-Versuch von 1979 weiter zur Annapurna II?** Er liegt 30 km entfernt. Vorschlag: in der Recherche der Annapurna I zuordnen.
3. **Bessere Höhen am Dhaulagiri?** Vorschlag: so lassen, bis es eine freie Messung gibt.

## Bilder
In `beispielbilder/hima_b/`, je Karte Übersicht mit Route, Hauptwand in 3D und Wand von vorn.

## Abnahme durch den Betreuer (24.12.2026)

Beide Karten angesehen und angenommen. Frage 1: ja, der Wald in großer Höhe wird in den fertigen Himalaya-Karten geprüft. Frage 2: ja, der Versuch an der Fang 1979 kommt zur Annapurna I. Frage 3: bleibt so.

# Nacht, Liste G, Kanada und USA

Begonnen 24.12.2026, 22:20 Uhr. Je Karte ein eigener Agent, gebaut mit `verfahren/programm/`. Vor dem Hochladen hat der leitende Chat Übersicht und Hauptwand angesehen. Bilder in `beispielbilder/nacht_g/`, Geschätztes je Karte in `offen.md`.

| Karte | Felder | Routen, Verweise | MB | Prüfungen |
|---|---|---|---|---|
| 80.1 Mount Assiniboine | 17.994 | 5, 2 | 6,7 | ja, ja |
| 79.1 Mount Robson | 28.724 | 15, 2 | 7,2 | ja, ja |
| 81.1 Banff und Bow Valley | 165.156 | 21, 6 | 39,3 | ja, ja |
| 82.1 Mount Temple | 85.746 | 33, 10 | 20,1 | ja, ja |
| 83.1 North Twin Peak und Columbia | 115.205 | 52, 12 | 29,4 | ja, ja |

## Lagen, die falsch waren, und Annahmen

**80.1 Mount Assiniboine** (52 km², Grenze von Hand durch die Täler). Südwestwand lag zu weit nordwestlich, jetzt über das Band am Mount Sturdee und unter dem Lunette Peak. Nordgrat nach der Landkarte, Nordwand und Ostwand leicht verlegt, Aye Mountain 400 m nach Norden. Der Hauptberg steht auf den groben Höhen mit 30 m (feine gibt es nur im Südwesten), der Gipfel ist auf 3618 m angehoben. Lunette Peak fehlt als eigener Gipfel. Baumgrenze 2250 m und Schneegrenze 2800 m geschätzt.

**79.1 Mount Robson** (82 km²). Feine Höhen gibt es dort gar nicht, alles steht auf 30 m. Alle 15 Routen von Hand gelegt. Falsch waren die Zustiege (quer über den Berg Lake), die Ausstiege von Kruk-Walsh, Running in the Shadows und Infinite Patience (auf der Südseite statt in der Emperor Face), Little Robson und die Querung an der Wishbone Arete. Hütte (2518 m), Baumgrenze 1950 m und Schneegrenze 2600 m geschätzt.

**81.1 Banff und Bow Valley** (597 km²). Feine Höhen nur auf 28 %, die drei Berge selbst sind grob. Mount Louis nachgeformt (Form geschätzt), Yamnuska und Rundle geschärft. Gargoyle und The Alt-Left lagen auf der falschen Seite ihrer Nachbarn. Der Abstieg vom Louis ist nur ein Verweis auf die Kain Route.

**82.1 Mount Temple** (322 km²). Keine feinen Höhen. Berichtigt: Victoria Nordwand, Lefroy Ostgrat, Nordgrat und Nordwand, Stephen Ostwand, Squashed Bones und Greenwood-Jones am Temple. Schneegrenze 2750 m, Gesteinsgrenze und genauer Verlauf in den Nordwänden geschätzt.

**83.1 North Twin Peak und Columbia** (511 km²). Keine feinen Höhen, die groben hatten Löcher bis 530 m an South Twin, Twins Tower, Alberta und Cromwell. Dort stecken jetzt amtliche kanadische Höhen (CDEM, NRCan). Wer die Höhen neu lädt, muss `verfahren/nacht/flicken_83_1.py` noch einmal laufen lassen. Berichtigt: fünf Westpfeiler am Athabasca, Skyladder, Shooting Gallery, AA-Sattel, Zustiege am Alberta, Alberta-Hütte (1,6 km daneben). Eine Meldung bleibt: North West Shoulder Direct liegt auf der Nordseite, das stimmt aber so. Baumgrenze 2100 m und Schneegrenze 2700 m geschätzt.

## Hängt

Bisher keine.

## Fragen mit Vorschlag

1. **Mount Rundle:** Das Ziel steht am Westende bei Banff (2.949 m), weiter südlich ist der Kamm mit 2.998 m höher. Vorschlag: so lassen, der höhere Punkt steht als Nebengipfel in der Karte.

## Am Programm geändert

- `bau.py`: Linien der Landkarte, deren Name auf „Route“ endet (in Nordamerika Kletterlinien), zählen über der Baumgrenze nicht mehr als Wanderweg. Vorher wurde etwa der Nordgrat am Assiniboine dadurch zum Gehweg.
- `daten.py`: Seen, deren Ufer in der Landkarte aus mehreren Stücken besteht, werden wieder zusammengesetzt. Vorher wurde ein Teil davon Wiese (Berg Lake, Kinney Lake).

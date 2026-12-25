# Nacht, Liste G, Kanada und USA

Begonnen 24.12.2026, 22:20 Uhr, fertig 25.12.2026, 03:05 Uhr. Alle 22 Karten sind im Kartenprojekt, keine hängt. Gebaut von drei Agenten mit Opus 5.6. Je Karte ein eigener Agent, gebaut mit `verfahren/programm/`. Vor dem Hochladen hat der leitende Chat Übersicht und Hauptwand angesehen. Bilder in `beispielbilder/nacht_g/`, Geschätztes je Karte in `offen.md`.

| Karte | Felder | Routen, Verweise | MB | Prüfungen |
|---|---|---|---|---|
| 80.1 Mount Assiniboine | 17.994 | 5, 2 | 6,7 | ja, ja |
| 79.1 Mount Robson | 28.724 | 15, 2 | 7,2 | ja, ja |
| 81.1 Banff und Bow Valley | 165.156 | 21, 6 | 39,3 | ja, ja |
| 82.1 Mount Temple | 85.746 | 33, 10 | 20,1 | ja, ja |
| 83.1 North Twin Peak und Columbia | 115.205 | 52, 12 | 29,4 | ja, ja |
| 84.1 Mount Edith Cavell | 24.215 | 10, 2 | 7,5 | ja, ja |
| 198.1 Bugaboos | 33.278 | 50, 5 | 11,0 | ja, ja |
| 215.1 Selkirk, Mount Sir Donald | 35.876 | 14, 1 | 10,0 | ja, ja |
| 165.1 Squamish, Stawamus Chief | 8.893 | 12, 1 | 4,6 | ja, ja |
| 226.1 Waddington Range | 71.832 | 54, 8 | 18,0 | ja, ja |
| 218.1 Mackenzie, Lotus Flower Tower | 51.607 | 4, 2 | 15,4 | ja, ja |
| 75.1 North Cascades | 114.425 | 27, 10 | 37,1 | ja, ja |
| 132.1 Mount Stuart | 38.676 | 8, 2 | 18,4 | ja, ja |
| 78.1 Teton Range | 69.131 | 28, 6 | 21,1 | ja, ja |
| 133.1 Mount Index | 39.951 | 15, 2 | 13,6 | ja, ja |
| 235.1 Wind River, Wolf's Head | 82.962 | 51, 6 | 34,3 | ja, ja |
| 236.1 Gannett Peak | 25.540 | 8, 2 | 9,1 | ja, ja |
| 85.1 Mount Washington | 13.753 | 18, 0 | 6,2 | ja, ja |
| 86.1 Katahdin | 14.369 | 16, 0 | 6,6 | ja, ja |
| 185.1 Franconia Notch, Cannon Cliff | 24.046 | 26, 0 | 11,3 | ja, ja |
| 276.1 Mount of the Holy Cross | 20.584 | 5, 2 | 11,9 | ja, ja |
| 273.1 Mount Olympus | 85.562 | 7, 2 | 21,4 | ja, ja |

## Lagen, die falsch waren, und Annahmen

**80.1 Mount Assiniboine** (52 km², Grenze von Hand durch die Täler). Südwestwand lag zu weit nordwestlich, jetzt über das Band am Mount Sturdee und unter dem Lunette Peak. Nordgrat nach der Landkarte, Nordwand und Ostwand leicht verlegt, Aye Mountain 400 m nach Norden. Der Hauptberg steht auf den groben Höhen mit 30 m (feine gibt es nur im Südwesten), der Gipfel ist auf 3618 m angehoben. Lunette Peak fehlt als eigener Gipfel. Baumgrenze 2250 m und Schneegrenze 2800 m geschätzt.

**79.1 Mount Robson** (82 km²). Feine Höhen gibt es dort gar nicht, alles steht auf 30 m. Alle 15 Routen von Hand gelegt. Falsch waren die Zustiege (quer über den Berg Lake), die Ausstiege von Kruk-Walsh, Running in the Shadows und Infinite Patience (auf der Südseite statt in der Emperor Face), Little Robson und die Querung an der Wishbone Arete. Hütte (2518 m), Baumgrenze 1950 m und Schneegrenze 2600 m geschätzt.

**81.1 Banff und Bow Valley** (597 km²). Feine Höhen nur auf 28 %, die drei Berge selbst sind grob. Mount Louis nachgeformt (Form geschätzt), Yamnuska und Rundle geschärft. Gargoyle und The Alt-Left lagen auf der falschen Seite ihrer Nachbarn. Der Abstieg vom Louis ist nur ein Verweis auf die Kain Route.

**82.1 Mount Temple** (322 km²). Keine feinen Höhen. Berichtigt: Victoria Nordwand, Lefroy Ostgrat, Nordgrat und Nordwand, Stephen Ostwand, Squashed Bones und Greenwood-Jones am Temple. Schneegrenze 2750 m, Gesteinsgrenze und genauer Verlauf in den Nordwänden geschätzt.

**83.1 North Twin Peak und Columbia** (511 km²). Keine feinen Höhen, die groben hatten Löcher bis 530 m an South Twin, Twins Tower, Alberta und Cromwell. Dort stecken jetzt amtliche kanadische Höhen (CDEM, NRCan). Wer die Höhen neu lädt, muss `verfahren/nacht/flicken_83_1.py` noch einmal laufen lassen. Berichtigt: fünf Westpfeiler am Athabasca, Skyladder, Shooting Gallery, AA-Sattel, Zustiege am Alberta, Alberta-Hütte (1,6 km daneben). Eine Meldung bleibt: North West Shoulder Direct liegt auf der Nordseite, das stimmt aber so. Baumgrenze 2100 m und Schneegrenze 2700 m geschätzt.

Ab hier sparsam gebaut: das Programm legt die Linien, von Hand nur Falsches.

**84.1 Mount Edith Cavell** (99 km²). Berg auf 30 m. Nichts von Hand. Lage der sieben Nordwandrouten, Baumgrenze 2100 m und Schneegrenze 2700 m geschätzt.

**198.1 Bugaboos** (110 km²). Feine Höhen auf 47 %, die Howser Towers stehen auf 30 m und sind zu flach. Fünf Routen am South Howser Tower lagen falsch, sein Gipfel 170 m daneben. Der Abstieg über die Howser-Ostflanke ist schwerer als in der Recherche, Grund offen.

**215.1 Mount Sir Donald** (143 km²). Berg auf 30 m. Lage der Wheeler-Hütte geschätzt. Der Südrand schneidet gerade durch Gletscher und Tal, weit weg von allen Routen.

**165.1 Squamish** (19 km², der Ring um den Chief reicht). Feine Höhen an allen Wänden. Gipfel 100 m auf den höchsten Punkt gerückt, Wanderweg nach der Landkarte. Eine Meldung bleibt: Squamish Buttress heißt auch South Arete, der Pfeiler schaut aber nach Nordwesten. Cobra Crack steht nicht in der Recherche und fehlt.

**226.1 Waddington Range** (261 km²). Die groben Höhen lagen an den Graten bis 300 m zu tief, im steilen Gelände stecken deshalb amtliche kanadische Höhen (nach neuem Laden `verfahren/nacht/flicken_226_1.py` laufen lassen). Alle vier Zielgipfel lagen falsch, bis 950 m, jetzt nach der Landkarte. Eine Meldung bleibt: Der Versuch von 1934 beginnt wie in der Recherche im Südwesten. Die Serra-Überschreitungen sind je einen Punkt zu schwer.

**218.1 Lotus Flower Tower** (111 km²). In den arktischen Höhen fehlte der Turm fast ganz, geflickt mit amtlichen kanadischen Höhen (`verfahren/nacht/flicken_218_1.py`), Südostwand auf 78 Grad nachgeformt (geschätzt). Alle Linien von Hand. Beide Südostwandrouten zeigen im Gesamtwert Eis 3, obwohl kein Abschnitt Eis hat. Im Westen ist der Rand an zwei Stellen ausgefranst.

**75.1 North Cascades** (247 km², Täler enger um die Ziele). Höhen mit 10 m. Die Inferno Route fehlt, die Recherche hat dafür keine Linie. Cascade Pass liegt genau auf dem Rand. Gestein zwischen Ost und West geschätzt geteilt.

**132.1 Mount Stuart** (100 km²). Fast alles aus Laserdaten mit 1 m. Die Punkte der Recherche passten auf 20 m zum Gelände und blieben. Die Zustiege von Norden schneiden am Stuart Lake eine Ecke über das Wasser.

**78.1 Teton Range** (119 km², das flache Tal im Osten ist weggelassen). Höhen mit 10 m. Underhill Ridge und Petzoldt Ridge hatte das Programm in die Rinne der Owen-Spalding gelegt, dort gilt wieder die Recherche. Festigkeit nach der Recherche (Mount Owen fest, sonst normal). Der schwarze Basaltgang am Moran fehlt.

**133.1 Mount Index** (75 km², Ring um beide Ziele). Laserdaten auf 86 %, der Rest grob. Sieben Routen der Town Wall lagen neben der Wand, die Middle Peak East Face am falschen Berg, vier Zustiege liefen durch den Lake Serene, alles berichtigt. Abstände der Town-Wall-Routen untereinander geschätzt.

**235.1 Wind River, Wolf's Head** (289 km²). Fast alles Laserdaten mit 1 m. Monolith Peak lag 5 km falsch, jetzt über dem Papoose Lake nördlich vom Big Sandy Mountain (3.710 m, die Landkarte kennt den Namen nicht). Mount Hooker misst 3.811 m statt 3.860 m. Von Hand gelegt: alle Routen an Hooker und Monolith (lagen auf der Hochfläche) und zwölf am Wolf's Head (lagen aufeinander). Plätze in den Wänden geschätzt. Der Abstieg am Wolf's Head ist zu schwer (4 statt 1).

**236.1 Gannett Peak** (50 km², Ring um den Gipfel). Alle Linien vom Programm, weil die Punkte der Recherche bis 280 m zu tief lagen.

**85.1 Mount Washington** (77 km²). Die Rinnen der Huntington Ravine sind in der Recherche nur gerade, parallele Linien, die genaue Lage ist geschätzt. Zwei Meldungen bleiben, North Gully und South Gully meinen den Platz in der Schlucht, nicht die Bergseite.

## Alte Karten berichtigt

- **Mount Whitney:** Whitney Russell Col an der Lage der Landkarte (4.000 m), vorher 429 m daneben.
- **Temple Crag:** Winchell Col an der Lage der Landkarte (3.950 m), vorher 476 m daneben. Der Nordwestgrat am Thunderbolt Peak beginnt weiter am Gratfuß, sein erster Punkt heißt jetzt „Einstieg am Nordwestgrat“. Die rund 480 m vom Col dorthin sind nicht Teil der Route.
- **Tuolumne:** keine Funde in der Liste.
- Bei beiden berichtigten Karten sagen beide Prüfungen weiter ja. Fehlende Höhenkacheln kann es bei diesen drei nicht still geben, sie nutzen nur eine Quelle ohne Ersatz, und die Karten haben keine Lücken.

**86.1 Katahdin** (137 km²). Fels brüchig wie in der Recherche. Fünf Routen im South Basin begannen im flachen Schutt vor der Wand, jetzt am Wandfuß, genaue Linie geschätzt. Start des Hunt Trail auf 349 m statt 572 m.

**185.1 Cannon Cliff** (156 km²). Die ganze Wand aus Laserdaten mit 1 m. Zwischen Duet und Vertigo zehn Routen um 2 bis 26 m entlang der Wand verschoben, sonst passen sie nicht nebeneinander. The Ghost und Benedictus Masterpiece stehen deshalb nicht in der Reihenfolge der Recherche. Duet Direct hat Fels 6 und Eis 6 statt Fels 7. Der Selbsttest findet einen eingebauten Fehler nicht, bei Karten fast ohne Wände ist das laut Anleitung normal.

## Schwierigkeit gegen die Recherche verglichen

Über alle Karten der Liste stimmt der schwerste Felswert fast immer. Anders ist er bei acht Routen, North East Face Practice Gullies am Athabasca (1 statt 0), Wanderweg am Chief (2 statt 0), Cilley Barber (2 statt 0) und Waterfall Gully (3 statt 0) am Katahdin, Odell's Gully (3 statt 0) und Damnation Gully (2 statt 0) am Mount Washington und beim Abstieg über den Lion Head Trail (0 statt 1), Duet Direct am Cannon Cliff (6 statt 7). Beim Eis zeigen neun Routen an den Bugaboos, sechs am Teton und einzelne auf anderen Karten zwei oder mehr Stufen Unterschied, meist weil ein Feld am Wandfuß oder Gipfel Schnee trägt.

**276.1 Mount of the Holy Cross** (99 km², Ring um den Gipfel, im Süden quert der Rand einen Grat). Das Programm hatte Teardrop und Cross Couloir aufeinandergelegt, alle fünf Linien von Hand, ihre genaue Lage ist geschätzt.

**273.1 Mount Olympus** (218 km², der Anmarsch über die Bailey Range gehört dazu). Beim ersten Bau war der Norden ohne Satellitenbild und deshalb braun, behoben. Alle sieben Linien von Hand. Namen von Glacier Pass und Blizzard Pass unsicher.

## Hängt

Bisher keine.

## Fragen mit Vorschlag

1. **Mount Rundle:** Das Ziel steht am Westende bei Banff (2.949 m), weiter südlich ist der Kamm mit 2.998 m höher. Vorschlag: so lassen, der höhere Punkt steht als Nebengipfel in der Karte.

## Am Programm geändert

- `bau.py`: Linien der Landkarte, deren Name auf „Route“ endet (in Nordamerika Kletterlinien), zählen über der Baumgrenze nicht mehr als Wanderweg. Vorher wurde etwa der Nordgrat am Assiniboine dadurch zum Gehweg.
- `daten.py`: Seen, deren Ufer in der Landkarte aus mehreren Stücken besteht, werden wieder zusammengesetzt. Vorher wurde ein Teil davon Wiese (Berg Lake, Kinney Lake).
- `bilder.py`: Meer und Land auf Meereshöhe fehlten in der Übersicht, sie werden jetzt gezeichnet.
- `wasser.py`: Schalter `meer_unter` für unruhiges Meer in Laserdaten (Squamish).
- `lage.py`: bricht nicht mehr ab, wenn Zwischenpunkte keinen Namen haben.
- `neu.py`: Gletscher in Kanada bis 66 Grad Nord, vorher fehlte dort alles Eis.
- `seen_pruefen.py` (neu): zeigt bei fertigen Karten, welche Routen durch Wasser laufen. In Liste G sind es nur kurze Stellen (ein bis zwei Felder, am Mount Robson bis vier, meist Bachquerungen am Berg Lake).

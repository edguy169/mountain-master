# Offen und geschätzt: Stück 3.2, Eiger, Mönch und Jungfrau (Massiv 6)

Stand 24.12.2026, neu gebaut in Schritt 4c mit allen Routen. `pruefen.py 6` meldet `FERTIG: ja`, `widerspruch.py 6` meldet `WIDERSPRUCHSFREI: ja` (37 Regeln und die neue Prüfung auf gleiche Routen, Selbsttest 37 von 37).

## Zahlen

| Was | Wert |
|---|---|
| Fläche des Stücks | 1.481 km² (Kartenliste 1.193 km²), mit 2 km Streifen rund 1.900 km² |
| Felder | 753.494, davon 619.786 im Gelände und 133.708 in 5.838 Wandnetzen |
| Nachbarpaare | 2.178.567 |
| Routen | 166 echte Routen an 23 Bergen, dazu 46 Verweise (leichtester Weg und Abstieg), keine ohne Felder |
| Datenmenge | 187,4 MB statt 318,0 MB, 0,127 MB je km² |
| Gelände in Stufen | 79,5 % fein (5 m), 18,6 % mittel (10 m), 1,9 % grob (20 m) |
| Bauzeit | rund 78 Minuten in 19 Einheiten, dazu gut 1 Minute Zusammensetzen. Größter Speicherbedarf 5,7 GB |
| Laden im Spiel | 0,6 bis 2,2 Sekunden |
| Nebengipfel | 246, davon 235 mit Namen |
| Randfelder | 3.896 |

## Routen je Berg

| Berg | Routen |
|---|---|
| Eiger | 41 |
| Jungfrau | 10 |
| Mönch | 10 |
| Bietschhorn | 10 |
| Aletschhorn | 9 |
| Wetterhorn | 9 |
| Finsteraarhorn | 9 |
| Grünhorn | 8 |
| Schreckhorn | 8 |
| Nesthorn | 7 |
| Lauteraarhorn | 5 |
| Trugberg | 4 |
| Mittelhorn | 4 |
| Rosenhorn | 4 |
| Oberaarhorn | 4 |
| Gspaltenhorn | 4 |
| Äbeni Flue / Ebnefluh | 3 |
| Gletscherhorn | 3 |
| Gross Fiescherhorn | 3 |
| Lauterbrunner Breithorn | 3 |
| Agassizhorn | 3 |
| Gross Wannenhorn | 3 |
| Hinteres Fiescherhorn | 2 |
| zusammen | 166, dazu 46 Verweise (leichtester Weg und Abstieg) |

Die Recherche in `recherche/massiv_06/` hat 250 Einträge. 38 davon gehören zu sieben Bergen außerhalb der Grenze (Blüemlisalphorn, Doldenhorn, Balmhorn, Altels, Rinderhorn, Wildhorn, Wildstrubel). Die liegen im Stück 3.3 und kommen dort hinein.

Keine Route fiel aus der Karte. Sieben bekamen in ihren schweren Abschnitten eine eigene Linie daneben, weil ihr Verlauf nur geschätzt ist (P336).

| Berg | Verschobene Route | Warum |
|---|---|---|
| Eiger | Deep Blue Sea | war gleich mit Spit Verdonesque Édenté |
| Eiger | Le Chant du Cygne | war gleich mit Eigersanction |
| Jungfrau | Nordwand, Lauper-Schumacher (1926) | war gleich mit der Nordwestrippe (Fischer-Rippe) |
| Jungfrau | Rotbrätt Westwand, Silberrücken | lag zu 86 % auf Fätze und Bitze, die schwerste Stelle hatte keinen Platz |
| Nesthorn | Nordnordwestgrat (Kirkpatrick und Hope) | war gleich mit Kuckucksnest |
| Bietschhorn | Südgrat | war gleich mit dem Südostgrat |
| Finsteraarhorn | Südliches Couloir in der Südostwand | war gleich mit dem Couloir von Colonna und Gabarrou |

## Lawinen und Steinschlag (Schritt 4c)

| Anteil der Felder | Stufe 0 | 1 | 2 | 3 |
|---|---|---|---|---|
| Lawinen vorher | 26,7 % | | | 64,7 % |
| Lawinen nachher | 81,0 % | 15,1 % | 3,2 % | 0,6 % |
| Steinschlag vorher | 67,6 % | 20,6 % | 8,1 % | 3,7 % |
| Steinschlag nachher | 73,4 % | 16,4 % | 6,6 % | 3,5 % |

- Auf Almen mit Wiese haben noch 31 % der Felder eine Lawinenstufe, 1,4 % die höchste. Das sind Almen unter großen Hängen. Im Wald sind es 9,6 und 0,3 %. Auf den Normalwegen haben 69 % keine Stufe und 2,6 % die höchste.
- Der Winkel, bei dem eine Lawine liegen bleibt, die Mindestzahl der Bahnen und die drei Grenzen der Anzeige sind meine Eichung, siehe `verfahren/BAUPLAN.md`.
- Steinschlag im Mittel 0,022 statt 0,037 % je Stunde. Auf der Heckmair-Route 0,19 statt 0,22 %, auf der Westflanke 0,021 statt 0,025 %. Die Gesteinsgrenze (Kalk im Norden, Gneis im Süden) ist weiter geschätzt.

## Westflanke am Eiger

Oben standen 15 Felder hintereinander mit III auf 60 bis 80 Grad steilem Gelände. Die deutsche Wikipedia nennt normal bis II bei 40 bis 45 Grad und III nur je nach Schnee und Vereisung, SummitPost nennt einzelne Felsstufen vor dem Grat bei 3.668 m. Die Linie folgt jetzt dem flachsten Gelände. Ab Wert 3 sind es 5 statt 18 Felder auf der ganzen Route.

## Zu entscheiden

1. **Reine Felsrouten über Eis.** 13 Routen der Eiger-Nordwand nennen keinen Wert für Eis, ihre Linie führt im Modell aber über Firn oder Eis. Sie haben den Wert des Modells, mit Vermerk in `offen` der Route. Bleibt vorerst so.
2. **Wandwerte aus echten Routen.** An 16 Wänden führt eine echte Route durch, die leichter ist als der Schätzwert nach der Steilheit. Dort gilt der Wert der Route, eingetragen mit Grund in `verfahren/konfig/massiv_06.json`. An zwei davon führen nur Stücke von Routen durch die Wand.

## Geschätzt oder vereinfacht

- **Wegpunkte.** Alle Wegpunkte der Recherche sind geschätzt. Bei 37 Routen lagen Wegpunkte mehr als 40 m neben ihrer Höhe und sind an die nächste Stelle mit dieser Höhe gerückt, bei 4 Routen fielen einzelne weg. Zwischen den Wegpunkten läuft die Linie gerade. Das Gelände ist dabei nie geändert worden.
- **Wand am Mönch.** Durch die „Mönch, Nordwand“ führt frei ein Weg mit 4. Die Prüfung schätzt aus der Steilheit mindestens 5. In der Konfig steht deshalb `leichteste_frei` 4 mit Grund: die Lauper-Route (4 und 4) führt durch diese Wand, verlässt das Netz aber knapp unter dem oberen Rand, und der obere Teil ist Eis um 55 Grad, also Eis 4 nach der Tabelle im Konzept. Die Regel selbst ist nicht geändert.
- **Gestein.** Kalk nördlich, Gneis südlich einer geschätzten Linie vom Kiental über Stechelberg, Jungfraujoch und Grindelwald zum Haslital. Granit im Süden ist noch nicht unterschieden.
- **Gletscher.** Umrisse aus dem Gletscherarchiv (RGI). Eis unter 2.900 m, Firn darüber. Helle Flächen im Bild darüber gelten als Firn.
- **Spalten, Randkluft, Seracs, Wechten.** Aus `werkzeug/spalten.py`, P102 und `werkzeug/wind.py`, Hauptwind aus 283 Grad. Wechten stehen nur auf Gratfeldern.
- **Orte neben ihrer Höhe.** Station Eismeer (liegt im Berg, Modell 3.534 statt 3.159 m), Mittellegihütte (3.248 statt 3.355 m), Nollen (2.882 statt 3.550 m). Die Koordinaten der Recherche sind dort ungenau.
- **Namen der Wände.** Selbst gefundene Wände heißen nach dem nächsten Ziel und der Himmelsrichtung, sonst nur nach der Richtung mit Nummer (zum Beispiel „Nordwand 213“).
- **Randlinie.** Sie stammt aus den groben Höhen (30 m). Die Felder folgen ihr auf 5 m, an Klippen und Flussufern ist die Grenze um bis zu 45 m verlegt, damit keine Wand und kein Uferstreifen zerschnitten wird. Kleine Inseln mit zusammen 1,2 ha, die danach abseits lagen, gehören nicht mehr zum Stück.
- **Höhen.** swissALTI3D, gerechnet auf 5 m. Außerhalb des Stücks sind 166 km² der Ecken des Rasters aus den groben Höhen gefüllt.
- **Ansicht.** Die Wand von vorn zeigt noch keine Muster. Namen der 246 Nebengipfel stehen alle gleichzeitig am Berg, das ist aus der Ferne zu voll.

## Blindprobe

Die 151 Linien der Suche sind mit den 105 echten Routen der 20 Berge verglichen. Nach der strengen Regel (unter 30 % andere Felder) ist keine wiedergefunden. Zählt eine Linie bis 60 m daneben noch als dieselbe, sind es 14, darunter der Normalweg an 3 von 20 Bergen (Gross Fiescherhorn, Grünhorn, Gross Wannenhorn). Die Suche geht also meist andere Wege als die echten Routen. Je Berg in `recherche/massiv_06/blindprobe_vergleich.json`.

## Nachgetragen in Schritt 4d (24.12.2026)

- **Heckmair-Route, Eis 6 statt 5.** Die Stelle liegt im Wasserfallkamin der Rampe. Quellen sind bergsteigen.com (M6, WI5) und Mountain Project (Eiskamin in der Rampe M6). Dafür ist ein Feld geteilt (neu Nummer 753.494), denn auf den alten laufen dort auch leichtere Routen.
- **Mittellegigrat, Eis 2 statt 3.** Zusammen mit der Heckmair-Route 25 alte Felder mit neuen Werten.
- **Harlin-Direttissima bleibt.** Auf der Karte aus 4c weicht sie 166 m ab, erlaubt sind 170 m. Sie zählt also als Direttissima. Keine Quelle zeigt eine geradere Linie.
- **Wechten, Abbruch auf der richtigen Seite.** Neu gerechnet mit `verfahren/wechten_nachtragen.py 6`. 129.187 von 753.495 Feldern haben andere Werte, 13.580 liegen neu unter einer Wechte, 16.922 nicht mehr. Alle 166 Routen haben geänderte Felder. Neu unter Wechten liegen zwei Routen am Rotbrätt (Fätze und Bitze, Silberrücken). Zur Kontrolle sind die alten Werte nachgerechnet, sie stimmten auf jedem Feld mit der Karte überein.
- **Zwei falsche Zähler** vom Zusammensetzen der Karte berichtigt (Felder 291.822 und 291.823, 5 statt 6 Routen).

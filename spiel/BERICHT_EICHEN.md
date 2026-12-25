# Berge eichen (EICHEN-B)

Stand 25.12.2026, Zwischenbericht. Teil 1 (zerlegen) ist fertig, Teil 2 (einstellen) läuft.

## Womit gemessen wird

Der neue Befehl `berge` in `kern.tests` rechnet beliebig viele Touren auf den Etappenblättern, mit denselben Regeln wie die fernen Touren im Spiel, und nennt für jede Tour genau eine Ursache. Für Tote sagt er dazu, ob es hinauf oder hinunter ging und auf welchem Stück. `bergspur` zeigt eine einzelne Tour Schritt für Schritt, `bergzeit` die Zeiten Stelle für Stelle. Mit `--setze` lässt sich eine Zahl ausprobieren, ohne die Dateien zu ändern. Berge, Jahre und Teams stehen in `kern.tests/Eichen/Messberge.cs`, jeder mit einem Satz, warum die Teams so gemischt sind.

## Vorher: Einstellberge und Gegenprobe

10.000 Touren je Berg, 60 Expeditionen, am Kilimandscharo 2.000 Touren. Die letzten sieben Zeilen sind die Gegenprobe, dort wird nie gedreht. Die echte Zahl für „oben“ zählt am Everest Teams, im übrigen Himalaya Leute.

| Berg | geht los | oben | echt | Tote von 100 | echt | woran | warum umgekehrt |
|---|---|---|---|---|---|---|---|
| denali | 100 % | 42 % | 52 | 47,39 | 0,3 | Kälte 68 %, Höhe 27 %, Absturz 5 % | Höhe 54 %, Kälte 17 %, Unfall 10 % |
| matterhorn | 100 % | 75 % | 50 | 0,25 | 0,2 | Absturz 56 %, Eis 22 %, Steinschlag 14 % | Zeit 92 %, Können 4 %, Vorsicht 2 % |
| westflanke | 86 % | 81 % | 50 | 0,68 | 0,2 | Absturz 32 %, Steinschlag 31 %, Eis 22 % | Zeit 78 %, Vorsicht 15 %, Wetter 3 % |
| mittellegi | 94 % | 92 % | 50 | 0,57 | 0,2 | Absturz 45 %, Eis 23 %, Steinschlag 13 % | Zeit 61 %, Vorsicht 17 %, Können 11 % |
| nordwand6 | 8 % | 9 % | 15 | 5,61 | 3 | Steinschlag 56 %, Absturz 23 %, Eis 10 % | Vorsicht 70 %, Kraft 13 %, Unfall 11 % |
| nordwand7 | 9 % | 26 % | 40 | 5,26 | 3 | Steinschlag 65 %, Absturz 22 %, Eis 9 % | Vorsicht 78 %, Kraft 11 %, Unfall 6 % |
| nordwand8 | 13 % | 37 % | 70 | 3,96 | 3 | Steinschlag 50 %, Absturz 42 %, Eis 9 % | Vorsicht 92 %, Absturz 2 %, Unfall 2 % |
| nose | 100 % | 88 % | 55 | 1,42 | 0,1 | Absturz 94 %, Steinschlag 3 %, Hunger 1 % | Können 43 %, Vorsicht 26 %, Unfall 15 % |
| montblanc | 100 % | 89 % | 50 | 1,18 | 0,04 | Eis 54 %, Höhe 13 %, Absturz 10 % | Zeit 64 %, Wetter 31 %, Unfall 2 % |
| everest | 100 % | 52 % | 50 | 0,92 | 2,2 | Eis 88 %, Verletzung 8 %, Steinschlag 4 % | Zeit 86 %, KriseOhneAusweg 10 %, Kraft 3 % |
| annapurna | 0 % | 0 % | 24 | 0,00 | 4 |  |  |
| manaslu | 87 % | 0 % | 24 | 1,19 | 2,9 | Eis 100 % | Zeit 77 %, Vorsicht 21 %, KriseOhneAusweg 2 % |
| dhaulagiri | 100 % | 0 % | 24 | 4,90 | 2,7 | Eis 100 % | Zeit 70 %, Vorsicht 15 %, KriseOhneAusweg 8 % |
| chooyu | 100 % | 0 % | 40 | 1,68 | 0,5 | Eis 92 %, Lawine 8 % | Zeit 72 %, Unglück 10 %, KriseOhneAusweg 10 % |
| rainier | 100 % | 76 % | 50 | 3,00 | 0,03 | Durst 40 %, Steinschlag 32 %, Absturz 16 % | Zeit 53 %, Vorsicht 41 %, Wetter 3 % |
| mountcook | 6 % | 74 % | ? | 8,21 | 0,4 | Eis 62 %, Absturz 24 %, Steinschlag 5 % | Vorsicht 76 %, Wetter 11 %, Unfall 6 % |
| kilimandscharo | 100 % | 36 % | 61 | 32,60 | 0,014 | Durst 53 %, Höhe 43 %, Absturz 4 % | Höhe 57 %, Unfall 31 %, Durst 6 % |

## Vorher: quer durch

1.000 Touren je Berg, 10 Expeditionen. Teams geschätzt nach der Schwere der Route, ohne echte Vergleichszahl, nur um Muster zu finden.

| Berg | geht los | oben | Tote von 100 | woran | warum umgekehrt |
|---|---|---|---|---|---|
| walker | 100 % | 54 % | 2,3 | Absturz 30 %, Eis 30 %, Steinschlag 20 % | Vorsicht 41 %, Zeit 30 %, Unfall 13 % |
| tacul | 100 % | 99 % | 0,1 | Eis 100 % | Vorsicht 43 %, Wetter 43 %, Zeit 14 % |
| verte | 100 % | 35 % | 1,35 | Eis 37 %, Steinschlag 30 %, Absturz 22 % | Vorsicht 71 %, Zeit 23 %, Unfall 2 % |
| jorasses | 100 % | 66 % | 1,75 | Eis 49 %, Absturz 26 %, Kälte 14 % | Vorsicht 86 %, Wetter 4 %, Zeit 4 % |
| ortler | 100 % | 73 % | 0,5 | Eis 70 %, Durst 20 %, Absturz 10 % | Vorsicht 52 %, Zeit 43 %, Wetter 3 % |
| bernina | 100 % | 95 % | 0,3 | Absturz 67 %, Eis 33 % | Zeit 54 %, Können 22 %, Vorsicht 9 % |
| badile | 100 % | 83 % | 0,6 | Steinschlag 33 %, Absturz 33 %, Eis 17 % | Vorsicht 63 %, Zeit 31 %, Wetter 4 % |
| civetta | 100 % | 83 % | 1,3 | Absturz 65 %, Steinschlag 35 % | Vorsicht 57 %, Können 17 %, Unfall 7 % |
| zinnen | 100 % | 70 % | 0,45 | Absturz 56 %, Steinschlag 44 % | Zeit 82 %, Können 11 %, Vorsicht 5 % |
| glockner | 100 % | 98 % | 0,05 | Absturz 100 % | Zeit 47 %, Wetter 35 %, Vorsicht 12 % |
| pallavicini | 100 % | 30 % | 0,0 |  | Vorsicht 97 %, Wetter 2 %, Können 1 % |
| ecrins | 100 % | 72 % | 0,2 | Eis 50 %, Absturz 50 % | Zeit 59 %, Vorsicht 20 %, Können 10 % |
| meije | 90 % | 63 % | 0,89 | Absturz 56 %, Steinschlag 31 %, Eis 13 % | Zeit 55 %, Vorsicht 40 %, Wetter 1 % |
| monterosa | 100 % | 65 % | 0,4 | Absturz 38 %, Durst 25 %, Eis 13 % | Zeit 74 %, Können 13 %, Vorsicht 8 % |
| weisshorn | 100 % | 80 % | 1,55 | Eis 35 %, Absturz 32 %, Durst 19 % | Vorsicht 59 %, Zeit 25 %, Können 6 % |
| matterhornnord | 77 % | 78 % | 0,52 | Steinschlag 75 %, Absturz 13 %, Eis 13 % | Zeit 86 %, Vorsicht 6 %, Wetter 5 % |
| granparadiso | 100 % | 75 % | 0,05 | Eis 100 % | Zeit 90 %, Vorsicht 6 %, Wetter 3 % |
| watzmannost | 23 % | 6 % | 6,11 | Steinschlag 54 %, Absturz 39 %, Hunger 7 % | Vorsicht 37 %, Unfall 31 %, Kraft 16 % |
| towerridge | 62 % | 67 % | 0,0 |  | Zeit 59 %, Können 17 %, Wetter 15 % |
| pointfive | 92 % | 87 % | 0,06 | Absturz 100 % | Wetter 97 %, Zeit 2 %, Vorsicht 1 % |
| gerlach | 98 % | 98 % | 0,2 | Lawine 50 %, Steinschlag 25 %, Absturz 25 % | Können 52 %, Vorsicht 43 %, Unfall 5 % |
| triglav | 100 % | 84 % | 0,2 | Steinschlag 75 %, Absturz 25 % | Zeit 90 %, Wetter 7 %, Kraft 1 % |
| aneto | 100 % | 79 % | 0,05 | Eis 100 % | Zeit 93 %, Vorsicht 7 %, Unfall 0 % |
| elbrus | 100 % | 79 % | 1,95 | Höhe 41 %, Absturz 31 %, Durst 21 % | Vorsicht 58 %, Zeit 22 %, Können 9 % |
| toubkal | 100 % | 85 % | 0,8 | Steinschlag 31 %, Absturz 25 %, Durst 25 % | Vorsicht 42 %, Können 20 %, Wetter 16 % |
| mountkenya | 100 % | 73 % | 0,7 | Durst 86 %, Absturz 14 % | Zeit 77 %, Können 11 %, Wetter 9 % |
| grandteton | 95 % | 90 % | 0,16 | Absturz 67 %, Steinschlag 33 % | Können 61 %, Vorsicht 12 %, Wetter 12 % |
| robson | 100 % | 32 % | 1,65 | Absturz 33 %, Eis 33 %, Steinschlag 12 % | Vorsicht 78 %, Wetter 11 %, Unfall 4 % |
| assiniboine | 63 % | 41 % | 1,92 | Absturz 42 %, Steinschlag 25 %, Durst 25 % | Vorsicht 83 %, Unfall 6 %, Zeit 4 % |
| bugaboo | 96 % | 86 % | 0,52 | Absturz 60 %, Eis 30 %, Lawine 10 % | Zeit 62 %, Können 15 %, Vorsicht 12 % |
| hood | 100 % | 13 % | 0,2 | Absturz 100 % | Vorsicht 96 %, Zeit 2 %, Wetter 1 % |
| snakedike | 99 % | 99 % | 0,0 |  | Können 45 %, Vorsicht 36 %, Wetter 18 % |
| halfdome | 100 % | 80 % | 0,05 | Absturz 100 % | Zeit 94 %, Können 5 %, Unfall 1 % |
| orizaba | 100 % | 95 % | 0,15 | Höhe 100 % | Zeit 84 %, Höhe 12 %, Unfall 2 % |
| cotopaxi | 100 % | 63 % | 0,85 | Durst 47 %, Absturz 24 %, Spalte 12 % | Vorsicht 58 %, Zeit 15 %, Wetter 9 % |
| chimborazo | 100 % | 48 % | 4,15 | Durst 53 %, Höhe 22 %, Kälte 13 % | Vorsicht 58 %, Kraft 9 %, Wetter 9 % |
| huayna | 100 % | 95 % | 0,2 | Durst 50 %, Absturz 50 % | Zeit 65 %, Vorsicht 11 %, Können 9 % |
| fitzroy | 87 % | 52 % | 0,63 | Durst 55 %, Eis 36 %, Absturz 9 % | Wetter 67 %, Zeit 17 %, Vorsicht 12 % |
| fuji | 100 % | 88 % | 0,5 | Durst 100 % | Zeit 90 %, Wetter 10 % |
| wadirum | 98 % | 54 % | 0,36 | Absturz 71 %, Verletzung 29 % | Können 45 %, Zeit 31 %, Vorsicht 20 % |
| vinson | 100 % | 12 % | 56,0 | Kälte 97 %, Absturz 2 %, Höhe 0 % | Vorsicht 52 %, Kälte 29 %, Können 11 % |
| logan | 90 % | 2 % | 36,5 | Kälte 75 %, Höhe 21 %, Absturz 2 % | Vorsicht 44 %, Kälte 19 %, Höhe 12 % |
| aconcagua | 100 % | 10 % | 0,0 |  | Zeit 89 %, KriseOhneAusweg 11 % |
| huascaran | 100 % | 0 % | 0,0 |  | Zeit 100 % |
| muztagh | 100 % | 0 % | 1,25 | Eis 100 % | Zeit 100 % |
| amadablam | 100 % | 20 % | 0,0 |  | Zeit 75 %, Vorsicht 25 % |
| lhotse | 100 % | 0 % | 1,18 | Eis 100 % | Zeit 90 %, KriseOhneAusweg 10 % |
| kangch | 90 % | 0 % | 0,0 |  | Vorsicht 89 %, Zeit 11 % |
| k2 | 0 % | 0 % | 0,0 |  |  |
| broadpeak | 0 % | 0 % | 0,0 |  |  |
| nanga | 0 % | 0 % | 0,0 |  |  |

## Wo das Problem liegt

| Nr. | Was falsch läuft | Woher es kommt | Betroffen | Was es lösen könnte |
|---|---|---|---|---|
| D1 | Der Abstieg über Schneehänge dauert so lang wie Klettern im Fels. Für 50 Höhenmeter an einem Hang von 40 Grad brauchen sie hinunter eine Dreiviertelstunde. Dann reichen Kraft, Essen und Tageslicht nicht | Schnee ab Wert 3 hat dieselben Minuten je 100 m wie Fels | alle hohen Berge mit Schnee, dazu die kleinen Expeditionen: Für Annapurna, K2, Broad Peak und Nanga Parbat findet der Planer gar keine Lager, weil von einem zum nächsten alles zu lange dauert | eigenes Tempo auf Firn, hinauf und hinunter |
| D2 | Denali, Vinson und Logan werden in einem Zug bestiegen, ohne Lager und ohne Eingewöhnen. Rund die Hälfte erfriert oder stirbt an der Höhe | Lager gibt es erst ab 6.500 m und ab vier Leuten | Denali, Vinson, Logan | die Grenze für Expeditionen senken |
| D3 | Am Gipfel wählen sie einen Abstieg, der elf Tage dauert, weil er ihnen sicherer vorkommt, und verdursten | Im Konzept steht, ein Umweg darf höchstens dreimal so lang sein. Beim anderen Weg hinunter fehlte das | Rainier, Mont Blanc und alle Berge mit mehreren bekannten Wegen | Fehler, behoben |
| D4 | Sie warten zwei bis fünf Tage ohne Zelt auf dem Gipfel auf besseres Wetter und werden dabei todkrank | Beim Warten dachten sie nicht daran, was die Höhe bis dahin mit ihnen macht | Mont Blanc, Elbrus, Chimborazo | Fehler, behoben |
| D5 | Auf dem Heimweg unten herum trifft sie beim Schlafen Eis, oder sie verdursten im Tal | Dort soll nach P323 nichts mehr drohen, beim Schlafen galt es aber doch, und zu essen gab es nichts | Mont Blanc, Rainier | Fehler, behoben |
| D6 | The Nose: 95 von 100 Toten stürzen beim Abstieg, weil das Seil kaputt ist und sie die Wand hinunterklettern müssen | Nach jedem gehaltenen Sturz ist das Seil mit 10 % beschädigt, beim zweiten Mal unbrauchbar. Wer viel übt, stürzt oft | The Nose, Civetta, andere große Wände | Seil seltener beschädigt |
| D7 | Kilimandscharo: Sie nehmen Essen für zwei Tage mit und brauchen fünf bis zehn | Die Packliste rechnet mit dem Tempo eines Bergsteigers mit 5, nicht mit dem der Leute | alle langen Wege mit schwachen Leuten: Kilimandscharo, Fuji, Toubkal, Chimborazo | Nächte mit ihrem eigenen Tempo planen |
| D8 | Bei Nacht oder Nebel verirren sie sich auf markierten Wegen, am Fuji achtmal in einer Tour | 5 % je Stelle gilt auch auf einem Weg, und ein Weg hat viele Stellen | alle langen Wege | Verirren auf Wegen seltener |
| D9 | In den Alpen trifft Eis viel zu oft, auf Mont Blanc, Weisshorn, Ortler und Jorasses ist es die häufigste Ursache | wird nach D1 neu gemessen, weil sie dann kürzer darunter sind | Westalpen, Khumbu | danach Eisschlag |
| D10 | An Rainier, Mount Cook und Hood drehen sie wegen Wechten um | Der Kletterer sieht 0,3 bis über 5 % auf einem Stück | Berge mit Firngrat | Wechten (A24) |
| D11 | An der Eiger-Nordwand gehen neun von zehn Teams gar nicht los oder drehen wegen Steinen um | zu lange in der Wand, danach die Stufen der Angst (1 % sind gleich 20 Punkte mehr als 0,9 %) | Eiger-Nordwand, Matterhorn-Nordwand | Stufen glätten, danach Steine |
| D12 | Am Everest sterben zu wenige, und fast alle im Eisbruch | kaum Abstürze, kaum Lawinen am Fixseil | Everest, Manaslu, Dhaulagiri, Cho Oyu | nach D1 neu messen |

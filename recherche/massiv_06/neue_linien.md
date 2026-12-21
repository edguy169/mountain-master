# Probe für neue Linien an Eiger, Mönch und Jungfrau (P136)

Stand 21.12.2026. Gesucht von `verfahren/linien_suchen.py 6`, alle Linien mit Feldern und Wegpunkten in `neue_linien.json`.

Sechs Kletterer mit verschiedenem Können, Wissen und Charakter suchen in zwölf Richtungen rund um den Gipfel. Neu ist eine Linie ab 30 % neuen Feldern gegenüber jeder echten Route und jeder schon gefundenen Linie.

| Berg | Linien | davon echte Route wiedergefunden | neu | neu und realistisch |
|---|---|---|---|---|
| Eiger | 24 | 1 (Westflanke) | 23 | 10 |
| Mönch | 19 | 1 (Südwestgrat) | 18 | 18 |
| Jungfrau | 16 | 0 | 16 | 14 |
| zusammen | 59 | 2 | 57 | 42 |

## Was die vier Punkte aus dem Konzept ergeben

- **Logische Form.** Fast alle Linien folgen einem Grat. Wände ohne Form waren 2 (Jungfrau).
- **Biwakplätze.** Der häufigste Grund für „nicht realistisch“ (14 von 15, davon 13 am Eiger). In der Nordwand und der Westflanke dauern die Linien zwei bis fünf Tage, auf ihnen liegt aber kein Feld mit Lagerplatz. Die bekannten Biwakplätze der Nordwand (Schwalbennest, Todesbiwak) stehen als Orte im Modell, haben aber keine Platzgröße, weil die Recherche dort nur den Schlüssel der Unterkunft nennt.
- **Nicht leichter als die leichteste echte Route.** Kein Verstoß.
- **Nicht ohne Grund in Gefahr.** 2 Linien in der Eiger-Nordwand.
- Dazu 2 Linien, die sich mit den echten Werten als zu schwer für den Kletterer herausstellen (er kannte nur die Steilheit).

## Verschiedene Kletterer, verschiedene Linien

Die Vorsichtige findet am Eiger die Westflanke und Grate, der Felskletterer Linien bis Fels 6 an den Graten, der Spitzenkletterer als Einziger eine machbare Linie durch die Nordwand (Fels 8, Eis 5, 1.666 Höhenmeter, zwei Tage). Am Mönch gehen die Eisgeher über die Nordostseite (nur Eis bis 4), die Felskletterer über den Ostgrat.

## Gibt es eine gefundene Linie in echt?

| Gefundene Linie | In echt | Quelle |
|---|---|---|
| Jungfrau von Osten, vom Jungfraufirn auf rund 3.690 m gerade hinauf (Fels 2, Eis 3) | Ja. Das ist der frühere direkte Normalweg über den Gletscher und die Randkluft zum Rottalsattel. Bei uns steht nur der heutige Weg über das Kranzbergegg | https://summitpost.org/souteast-ridge-via-kranzbergegg-normal/159160 |
| Eiger von Westen über Firn zum Westgrat und über ihn zum Gipfel (Fels 4 bis 5) | Ja, als Linie über Schnee zum Westgrat und weiter zum Gipfel, vor allem im Frühjahr | https://fatmap.com/routeid/913481 |
| Eiger von Südsüdwest ab 2.750 m (Fels 4, Eis 3) | Nicht gefunden | |
| Mönch von Süden (Fels 3, Eis 3) | Nicht gefunden. Die Suche nach einer Südwand-Route brachte nichts Brauchbares | |

## Was auffällt

- Viele „neue“ Linien sind Nachbarn derselben Linie, die ein anderer Kletterer ein Stück daneben geht. Nach der 30-Prozent-Regel zählen sie einzeln.
- Die Zeiten sind hoch (Westflanke für die Vorsichtige 15 Stunden), weil jedes Feld nahe am Können stark bremst. Die Werte für das Tempo stehen oben im Programm und sind noch nicht geeicht.
- Als größte Gefahr steht überall „Lawinen“. Das kommt von den zu weiten Ausläufen (siehe `offen.md` des Massivs).
- Am Mönch und an der Jungfrau beginnen die Linien erst am Gletscher auf 3.500 bis 3.700 m, weil der flache Firn als Fuß des Bergs gilt.

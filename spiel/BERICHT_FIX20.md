# Bericht FIX-20, zwei Reste am Berg (Chat 5D, 02.01.2027)

Beide Punkte sind behoben. Kein Wert wurde gedreht.

## 1. Lasten blieben in Lager 2 liegen

Ursache: Wer von einem Lager aus tragen oder weiterziehen sollte, musste „ausgeruht“ sein. Über rund 6.800 m erholt sich aber niemand mehr. Wer dort müde ankam, wurde also nie ausgeruht, stieg am nächsten Tag ab, und der Nächste kam genauso müde an.

Jetzt gilt oben: Wem nach dem ganzen Gang mit voller Last noch die Reserve bleibt, der trägt, und er zieht auch ins nächste Lager weiter. Der Rhythmus oben bleibt (jeden zweiten Tag, nach drei Lasten hinunter). Wer zu schwach ist, geht wie bisher hinunter und ein anderer rückt nach.

## 2. Everest über den Nordsattel

Zwei Ursachen im Programm:

1. Der Leiter plante Zelte so hoch am Grat (8.500 bis 8.800 m), dass dort niemand angepasst genug zum Bauen sein kann. Solche Pläne hießen „wird nie fertig“, die Fahrt wurde abgesagt. Solche Plätze nimmt er nicht mehr.
2. Dieselbe Sache wie in Punkt 1: Über dem Nordsattel liegen alle Lager so hoch, dass kaum einer weiter kam.

Jetzt gibt es einen Plan, die Lager entstehen, und starke Teams starten Gipfelversuche.

**Oben an kommt am Nordsattel weiterhin keiner. Das liegt an Werten, ich habe sie nicht gedreht:**

* Die Zweite Stufe (Kletterwert 6 auf 8.600 m) kostet ohne Seile rund 17 Stunden. 1960 half eine Leiter aus Menschen, die Leiter aus Metall kam 1975.
* Die Chinesen hatten 1960 ein Lager auf 8.500 m. Im Spiel geht höchstens 8.450 m (angepasst bis 7.000 m, dazu 1.450 m). Das oberste Lager liegt darum bei rund 8.200 m.
* Seile zum Gipfel beginnt das Team dort nicht, weil es die drei Tage oben nicht durchhalten würde.
* Vorschlag: beim Eichen zuerst die Zweite Stufe ansehen (ab 1975 mit Leiter), danach die Grenze für das oberste Lager.

## Nebenbei behoben

* Schickte der Spieler genau die Schwächsten zum Gipfel, fand es keiner unfair.
* Wer nachts im Lager verunglückte, konnte mit dem Ort eines früheren Unfalls unterwegs vermerkt werden.

## Messung (vorher, nachher; Teams mit Gipfel, Leute oben, Tote von 100)

| Berg | Teams | Leute | Tote | echt (Leute, Tote) |
|---|---|---|---|---|
| Cho Oyu | 75 → 77 % | 21 → 22 % | 1,6 → 1,9 | 40 %, 0,5 |
| Dhaulagiri | 72 → 73 % | 21 → 21 % | 2,6 → 2,7 | 24 %, 2,7 |
| Manaslu | 40 → 40 % | 10 → 10 % | 3,1 → 3,1 | 24 %, 2,9 |
| Annapurna | 88 → 90 % | 25 → 26 % | 2,0 → 2,1 | 24 %, 4,0 |
| Everest (Süd) | 62 → 62 % | 16 → 19 % | 0,4 → 0,4 | 22 %, 2,2 |

Die Unterschiede sind klein.

## Prüfungen

Neu: `Leiten/Fix20Tests` (vorher rot, jetzt grün). Für die Messung neu: die Strecken `r_everest_nord_u/a/o`.

Rot, aber auch ohne meine Änderung rot: `EichenTests.Der_andere_will_nicht_mit`, `AbbruchTests.Lawinen_holen_auch_fern_Seile_und_die_Karte_zeigt_dasselbe`, `FundeLeitenTests.B2_und_B14_...`. Kein Gesamtlauf.

## Fragen an den Betreuer (blockieren nichts)

1. Lawinen, die nachts ein Lager treffen, stehen nicht im Lawinenbericht an den Spieler (schon vorher so). Vorschlag: eigener kleiner Auftrag, weil dafür ein eigener Satz nötig ist („wer ging vorn“ passt nachts nicht).
2. Der Leiter plant am Nordsattel einen Gipfel, den sein Team nie schafft, statt zu sagen „zu weit“. Vorschlag: erst nach dem Eichen der Werte ansehen.

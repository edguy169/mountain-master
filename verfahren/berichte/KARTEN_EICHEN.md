# Karten nach dem Eichen berichtigt (KARTEN-E)

Stand 26.12.2026, Chat G1. Auftrag `verfahren/AUFTRAG_KARTEN_EICHEN.md`. Zahl je Karte in `KARTEN_EICHEN_LISTE.md`.

## Ergebnis

- Beide Fehler im Bauprogramm sind behoben, neue Karten bekommen sie nicht mehr. **Noch nicht an einem ganzen Neubau erprobt**, die Rohdaten liegen hier nicht. Die beiden neuen Rechnungen sind einzeln an der Karte vom Nanga Parbat geprüft.
- 199 von 320 Karten sind berichtigt. Beide Prüfungen sagen bei jeder ja. Die Etappenblätter sind neu, nur das vom Eiger nicht (Frage 1).
- Kein Neubau. Feldnummern, Gelände, Lage und Neigung aller Felder sind gleich geblieben. Drei Routen laufen auf einem Stück über andere Felder (Cho Oyu zwei, Annapurna eine, siehe unten).
- Nachgezählt an allen 5.686 Routen dieser Karten: Die schwerste Stelle ist überall gleich schwer wie vorher. Nur fünf Routen am Elbrus sind leichter, weil dort die Recherche selbst berichtigt ist.

## Die zwei Fehler

| Fehler | Betroffen | Jetzt |
|---|---|---|
| Eine kurze schwere Stelle macht den ganzen Abschnitt schwer | 192 Routen auf 66 Karten, 1.676 Felder | Schwer sind nur so viele Felder, wie die Stelle lang ist, dort, wo es am steilsten ist. Der Rest hat den Wert, den die Recherche nennt. Nennt sie keinen, zählt die Neigung, höchstens zwei Stufen leichter |
| Steine auf flachem Gletscher | 2.011 Routen auf 187 Karten, 202.028 Felder, davon 5.230 auf Routen | Unter 30 Grad auf Eis oder Firn bleiben Steine liegen. Ausnahmen: direkt am Fuß einer Felswand und wo die Recherche Steinschlag auf dem Gletscher nennt |

Was als kurze Stelle gilt: „eine Stelle V“, „zwei Seillängen Grad V“, „kurzer Überhang“, „Eis bis 60 Grad“. „50 bis 60 Grad“ gilt weiter für den ganzen Abschnitt.

## Die acht Karten

Werte je Feld auf der Route. Steinschlag in Prozent je Stunde.

| Karte, Stelle | Ist | Soll | Jetzt |
|---|---|---|---|
| Nanga Parbat, 7.807 bis 8.074 m | 33 Felder Fels 5 | Fels 2 bis 3, zwei Seillängen 5 | 31 Felder Fels 3, 2 Felder Fels 5 |
| Kangchendzönga, 8.444 bis 8.549 m | 5 Felder Fels 5 | Fels 3, nur 6 m sind 5 | 4 Felder Fels 3, 1 Feld Fels 5 |
| Kangchendzönga, 8.196 bis 8.263 m | 5 von 6 Feldern Eis 4 | Eis 3 | alle Eis 3 |
| Lhotse, 7.930 bis 8.440 m | 15 Felder Eis 4 | Eis 3 | 12 davon Eis 3, die 3 Felder über 50 Grad bleiben 4 |
| Lhotse, 8.328 bis 8.361 m | 2 Felder Fels 5 | Fels 3 | 1 Feld Fels 3, 1 Feld Fels 5 (der Kamin, schwerste Stelle der Route) |
| Cho Oyu Normalroute, 6.589 bis 7.594 m | 67 Felder, bis 83 Grad, 37 mit Eis 3 bis 4 | 40 bis 45 Grad, Eis 2 bis 3 | 39 Felder, höchstens 49 Grad, 28 mit Eis 2, 3 mit Eis 3, 2 mit Eis 4 (gehören noch zum Eisbruch darunter) |
| Cho Oyu leichtester Weg, 7.400 bis 7.700 m | bis 82 Grad | wie oben | höchstens 46 Grad |
| Annapurna, 6.000 bis 7.160 m | 34 Felder Eis 2 | bei 40 Grad eher 3 | 19 Felder über 40 Grad haben Eis 3, 14 flachere Eis 2 |
| Annapurna, Sichel | 64 bis 76 Grad | 55 Grad | 43 bis 58 Grad, die steilste Stelle bleibt Eis 4 |
| K2, 5.136 bis 5.400 m | bis 0,85 | keiner | 0 |
| K2, 5.400 bis 6.550 m | bis 2,65 | rund 0,1 | höchstens 0,10 |
| Mont Blanc, 3.115 bis 3.230 m | bis 0,13 | keiner | 0. Der Steinschlag beginnt jetzt im Couloir auf 3.273 m, wie in der Recherche |
| Rainier, 3.127 bis 3.350 m | bis 0,21 | keiner | 0, erst ab 3.449 m |

**Warum das Gelände zu steil war.** An beiden Bergen stimmt das Gelände, die Linie lag falsch.

- **Cho Oyu:** Die Lage des Felsbands war geschätzt und zog die Linie in eine Wand mit 67 bis 83 Grad. Gleich daneben liegt ein Hang mit 18 bis 46 Grad. Dort läuft sie jetzt.
- **Annapurna:** Dasselbe mit Lager 4B und Lager 5. Ein einzelnes Feld mit 72 Grad bleibt oberhalb der Sichel auf der Felsrippe, ohne es kommt man dort nicht auf den Hang.

**Steinschlag am K2.** Die Recherche kennt bis 5.400 m keinen und darüber nur „Steinschlag an den Lagern“ auf einer Rippe. Die Karte rechnete ihn aus der Rinne daneben, durch die die Felder zum Teil gehen.

## Recherche berichtigt

- **Elbrus:** 35 Grad ist jetzt überall Eis 2, nicht nur am Gipfelhang des Südwegs. Sonst wäre derselbe Hang je nach Route verschieden schwer.
- **Mittellegigrat:** Die festen Seile am Großen Turm stehen als eigene Angabe `fixseile` am Abschnitt, in der Recherche und in der Karte.

## Offene Fragen mit Vorschlag

1. **Eiger liegt doppelt.** Das Spiel nimmt zuerst die Karte aus `massive/` im Spielprojekt, und die ist noch die alte. Dort habe ich nichts hochgeladen, weil neue Karten nur ins Kartenprojekt sollen. **Vorschlag:** Vor EICHEN-D die Eigerkarte aus dem Kartenprojekt herüberkopieren und danach ihr Etappenblatt neu schreiben. Ohne das ist am Mittellegigrat nichts zu messen.
2. **Feste Seile.** Das Spiel liest die neue Angabe `fixseile` noch nicht. **Vorschlag:** EICHEN-D baut es ein.
3. **Gelände viel steiler als in der Recherche.** Auf 82 Karten gibt es 361 Abschnitte mit höchstens 50 Grad in der Recherche, die in der Karte mindestens 25 Grad steiler sind, meist wie am Cho Oyu, weil die Linie in eine Wand geraten ist. 24 davon liegen auf Normalwegen, zum Beispiel Mount Aspiring, Barre des Écrins und Breithorn. **Vorschlag:** Zuerst diese 24 mit demselben Verfahren umlegen, der Rest nur, wenn er beim Eichen auffällt.
4. **Lhotse.** Die Recherche sagt für das Couloir 50 bis 60 Grad, also Eis 4. Ich habe nur Felder über 50 Grad bei 4 gelassen. **Vorschlag:** So lassen und beim Eichen sehen, ob es reicht.

## Später nachsehen

Geschätzt sind die Zahl von 0,1 am K2, die neue Lage der Punkte an Cho Oyu und Annapurna und die Länge kurzer Stellen, wo die Recherche keine nennt (12 bis 15 m je Stelle, 45 m je Seillänge).

## Werkzeuge

- `verfahren/karten_eichen.py`: `liste` zählt, `richte KARTE` berichtigt eine fertige Karte.
- `verfahren/programm/stelle.py`: beide Regeln, auch für den Neubau.
- `verfahren/pruefen.py` rechnet die Form der Felder schneller, am Mont Blanc in einer halben Minute statt mehreren. Das Ergebnis ist Wort für Wort gleich, keine Regel ist anders.


## Abnahme durch den Betreuer (26.12.2026)

Beide Prüfungen stehen bei allen 338 Karten mit Prüfdatei auf ja. Stichprobe nachgemessen mit je 60 Expeditionen: Cho Oyu 27 statt 16 % oben und 3,3 Tote von 100 Mitgliedern, Nanga Parbat weiter 0 %. Angenommen.

1. Eiger: Karte nach `massive/` geholt, Etappenblatt neu geschrieben.
2. Feste Seile liest das Spiel mit EICHEN-D.
3. Alle 361 Abschnitte, siehe `verfahren/AUFTRAG_KARTEN_EICHEN.md`, Folgeauftrag.
4. Lhotse so lassen.

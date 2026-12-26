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

# Folgeauftrag: Linien aus zu steilen Wänden geholt

Stand 26.12.2026. Alle 361 Stellen sind durchgesehen, alle übrigen stehen mit Grund in `KARTEN_STEIL_LISTE.md`.

| | Stellen | Verlegt | Bleibt |
|---|---|---|---|
| Normalwege | 24 | 11 | 13 |
| Alle übrigen | 337 | 129 | 208 |

Verlegt heißt, die Stelle ist jetzt höchstens 15 Grad steiler als in der Recherche. Bewegt haben sich nur geschätzte Punkte, höchstens 300 m weit. Beide Prüfungen sagen bei jeder geänderten Karte ja, die schwersten Stellen sind gleich geblieben. Keine verlegte Linie kreuzt eine andere neu oder liegt neu auf ihr. Nachgezählt an allen 142 verlegten Routen.

## Die 24 auf Normalwegen

Neigung in Grad, jeweils die Mitte des Abschnitts.

| Berg | Route | Stelle | Recherche | Vorher | Jetzt | |
|---|---|---|---|---|---|---|
| Aiguille Noire de Peuterey | Ostgrat, gewöhnlicher Weg (vom Rifugio Borelli) | Südwand und Ostgrat bis zu der Stelle, wo der Grat bei rund | 45 Grad | 73 Grad | 58 Grad | Verlegt |
| Aiguille du Dru | Grand Dru, Normalweg (Südostseite) | Untere Südostflanke, Schutt und Platten | 40 Grad | 65 Grad | 54 Grad | Verlegt |
| Grandes Jorasses, Pointe Whymper | Normalroute Südwand über die Whymper-Rippe | Rocher du Reposoir, die Schneide mit guten Griffen bis zu | 40 Grad | 72 Grad | 33 Grad | Verlegt |
| Dent Blanche | Südgrat (Wandfluhgrat), Normalroute | Schneegrat mit Wächten auf der Ostseite, dann leichte | 30 Grad | 55 Grad | 42 Grad | Verlegt |
| Mount Index | Leichtester Weg (East Route) | Rücken zum höchsten Punkt | 40 Grad | 70 Grad | 48 Grad | Verlegt |
| Alpspitze | Nordwandsteig und Ostgrat | Flache gesicherte Stelle zum ersten Stollen | 25 Grad | 73 Grad | 35 Grad | Verlegt |
| Höfats | Ostgipfel über den Älpelesattel | Letzter Grat zum Gipfelkreuz | 40 Grad | 68 Grad | 50 Grad | Verlegt |
| Crozzon di Brenta | Normalweg über die Cima Tosa (Erstbegehung) | Schrofen, Bänder und flache Firnkuppe zur Cima Tosa | 30 Grad | 56 Grad | 30 Grad | Verlegt |
| Thunderbolt Peak | Southwest Chute Number 1 | Lose Rinne mit zwei kurzen Kletterstellen (Klemmblock | 40 Grad | 66 Grad | 48 Grad | Verlegt |
| Kirchlispitzen | Leichtester Weg über die Nordseite | Felsstufen zum höchsten Punkt | 45 Grad | 74 Grad | 42 Grad | Verlegt |
| Kangchenjunga | Südwestwand vom Yalung-Gletscher, Normalweg (1955) | Plateau und Tal unter dem oberen Eisbruch | 20 Grad | 46 Grad | 33 Grad | Verlegt |
| Aiguille Noire de Peuterey | Ostgrat, gewöhnlicher Weg (vom Rifugio Borelli) | Oberer Ostgrat zum Gipfel | 50 Grad | 76 Grad | 75 Grad | Bleibt. Auf dem sanfteren Gelände läuft schon eine andere Route |
| Aiguille du Dru | Grand Dru, Normalweg (Südostseite) | Gipfelaufbau | 50 Grad | 75 Grad | 75 Grad | Bleibt. Kein anderer Weg, der alle Bedingungen erfüllt |
| Aiguille du Dru | Petit Dru, Normalweg (Südseite) | Untere Südwand | 45 Grad | 70 Grad | 70 Grad | Bleibt. Auf dem sanfteren Gelände läuft schon eine andere Route |
| Östliches Breithorn | Leichtester Weg: Grat von der Roccia Nera über den Gendarm | Zurück zum Sattel und weiter zum Gendarm | 35 Grad | 73 Grad | 73 Grad | Bleibt. Ein Nachbarabschnitt hätte keinen Platz mehr |
| Sass Maor | Normalweg über die Scharte zwischen Sass Maor und Cima | Spuren und kurze Kletterstellen, I und II, kleiner Überhang | 40 Grad | 69 Grad | 69 Grad | Bleibt. Daneben nichts Flacheres, am sanftesten 57 Grad |
| Torre Trieste | Leichtester Weg, Normalweg über die Forcella Cozzi und den | Schutt und leichte Felsstufen hinauf zum Busazzagrat und | 45 Grad | 74 Grad | 74 Grad | Bleibt. Kein anderer Weg, der alle Bedingungen erfüllt |
| Shakawr | Erstbesteigung 1964 durch die Südwestflanke | Weg zum Gletscher | 20 Grad | 45 Grad | 45 Grad | Bleibt. Auf dem sanfteren Gelände läuft schon eine andere Route |
| Paldor | Südostgrat (Cleare und Howell 1974) | Paldor-Ostgletscher | 20 Grad | 45 Grad | 45 Grad | Bleibt. Daneben nichts Flacheres, am sanftesten 42 Grad |
| Barre des Écrins | Normalweg über Nordhang und Westgrat | Luftiger Grat auf der Schneide oder knapp nördlich über den | 40 Grad | 70 Grad | 70 Grad | Bleibt. Auf dem sanfteren Gelände läuft schon eine andere Route |
| Thunderbolt Peak | Southwest Chute Number 1 | Geröll zum Rinnenfuß | 30 Grad | 55 Grad | 52 Grad | Bleibt. Daneben nichts Flacheres, am sanftesten 52 Grad |
| Kirchlispitzen | Leichtester Weg über die Nordseite | Schutt und Schrofen | 33 Grad | 78 Grad | 78 Grad | Bleibt. Nur mit großem Umweg |
| Mount Aspiring | North West Ridge | Flacher Grat zur Eiskappe | 35 Grad | 68 Grad | 66 Grad | Bleibt. Auf dem sanfteren Gelände läuft schon eine andere Route |
| Ushba | Nordgipfel, Nordgrat vom Uschba Plateau | Gipfelkamm mit Wechten | 35 Grad | 64 Grad | 64 Grad | Bleibt. Daneben nichts Flacheres, am sanftesten 59 Grad |

## Warum so viele bleiben

| Grund | Stellen |
|---|---|
| Daneben nichts Flacheres | 83 |
| Auf dem sanfteren Gelände läuft schon eine andere Route | 74 |
| Kein anderer Weg, der alle Bedingungen erfüllt | 37 |
| Ein Nachbarabschnitt hätte keinen Platz mehr | 10 |
| Sanfter ist es nur neben dem Grat, nicht auf ihm | 8 |
| Der Abschnitt daneben würde dadurch falsch steil | 7 |
| Nur mit großem Umweg | 1 |
| Sanfter ist es nur neben der Rinne | 1 |

## Neue Karten

Am Ende jedes Baus meldet das Programm jetzt jede Linie, die mindestens 25 Grad steiler läuft als in der Recherche, und nennt den Befehl zum Umlegen. Die neuen Lagen stehen in `verfahren/karten_eichen_wege.json` und gelten auch bei einem Neubau. An einem ganzen Neubau ist das noch nicht erprobt, nur an fertigen Karten.

# Nachtrag: The Nose, frei

- **The Nose, frei (Lynn Hill 1993)** ist eine eigene Route auf der Karte Yosemite, ohne Pendel. 38 ihrer 39 Felder teilt sie mit The Nose. Zu den Stovelegs geht es über ein eigenes Feld neben dem Pendel (Fels 7), statt über Boot Flake und King Swing über die Jardine Traverse zur Eagle Ledge (Fels 8). Great Roof und Changing Corners bleiben Fels 8. Mehr trennt die Skala dort nicht, die kleineren Griffe machen sie schwerer.
- **Eternal Flame, frei (Thomas und Alexander Huber 2009)** am Nameless Tower ist die einzige andere Route, bei der die Recherche eine freie Begehung nennt. Auch sie ist jetzt eine eigene Route, 49 von 50 Feldern gemeinsam.
- An allen vorhandenen Routen hat sich dadurch nichts geändert.

## Andere Routen mit Pendel, ohne freie Begehung in der Recherche

| Karte | Routen |
|---|---|
| Yosemite | North America Wall, Mirage, Never Never Land, Cosmos, South Seas, Neptune, Grape Race, Quo Vadis |
| Mont Blanc | Charmoz Nordwestgrat, Walker-Sporn, Jorasses Ostwand (Gervasutti), Pèlerins Rébuffat und Terray |
| Fitz Roy | Rise of the Machines, Southern Cross, Piola-Anker, Línea Hermanos Gallego, El Arca de los Vientos |
| K2 | Nameless Tower Ostwand |
| Panmah Muztagh | Ogre Westgrat 1977, Ogre Südpfeiler 2001 (nur der Pfeiler ist frei geklettert, das Pendel liegt darüber) |
| Riglos | Directa a la Visera (freier Grad 7b genannt, aber nicht wer und wann) |
| Übrige | Mount Hunter Moonflower, Bugaboo Midnight Route, Prodigal Sun, Mount Moran Südpfeiler, Kunyang Chhish Südgrat, Jumar Iscariota, South Early Winters Spire, North Twin, Freie Korea Bessubkin, Siniestro Total, Thalay Sagar Moveable Feast |

## Offene Fragen mit Vorschlag

1. **Zwei Routen auf demselben Grat.** Auf einem schmalen Grat gibt es nur eine Schneide, und die gehört in der Karte oft schon einer anderen Route. Deshalb bleiben auch Mount Aspiring und Barre des Écrins steil, denn eine Linie darf nicht neu auf einer anderen liegen. **Vorschlag:** Auf Graten erlauben, wenn beide Routen dort ohnehin gemeinsam gehen. Bei höchstens drei neuen gemeinsamen Feldern löst das Mount Aspiring und vier weitere Routen, erprobt ist es schon.
2. **Directa a la Visera.** Der freie Grad steht in der Recherche, die freie Begehung nicht. **Vorschlag:** So lassen, bis Jahr und Name bekannt sind.

## Später nachsehen

- Lage und Grad der Umgehung zu den Stovelegs und der Umgehung an der Eternal Flame. Die Jardine Traverse liegt dort, wo sie auch bei der Route Ephemeron eingetragen ist. Alle drei sind in der Konfig als geschätzt gekennzeichnet.
- Unter den Normalwegen ist der am Kangchendzönga am weitesten verlegt, 280 m auf dem Plateau.

Werkzeuge: `verfahren/linien_steil.py` sucht sanfteres Gelände, `verfahren/pendel_frei.py` trägt eine freie Route neben ihrem Vorbild ein.

Prüfungen im Spiel: Die Zahl der Routen in Yosemite steht in zwei Prüfungen jetzt auf 125. Die Prüfungen zu Karten und Pendeln sind grün. „Jede Route in Yosemite bekommt ein passendes Team“ ist inhaltlich richtig, braucht auf diesem Rechner aber 5 bis 6 Sekunden statt der erlaubten 5, mit der alten Karte genauso.

## Abnahme Folgeauftrag und Nachtrag (Betreuer, 26.12.2026)

Angenommen. Alle 338 Karten haben eine bestandene Prüfung, The Nose frei (1993) steht ohne Pendel in der Karte, Yosemite und Eiger sind im Spielprojekt gleich. Beide Fragen wie vorgeschlagen.

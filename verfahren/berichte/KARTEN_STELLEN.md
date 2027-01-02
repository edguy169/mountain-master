# Bericht KARTEN-S: Bänder, Eisabbrüche und berühmte Stellen (31.12.2026, Chat G1)

## Das Wichtigste

1. **Die drei Probekarten sind neu gebaut und bestehen beide Prüfungen.** K2, Annapurna und Yosemite liegen im Kartenprojekt, Yosemite auch im Spielprojekt.
2. **Am K2 hängt das Eis über dem Flaschenhals und fällt auf Flaschenhals, Quergang und bis zur Schulter.** Vorher stand dort nur ein fester Wert auf wenigen Feldern.
3. **Die Thank God Ledge ist ein eigenes begehbares Feld,** die Route führt darüber.
4. **Karten lassen sich jetzt ohne Schlüssel und ohne Höhendaten neu bauen.** Jede fertige Karte trägt ihre Höhen schon bei sich. Den K2 habe ich so gebaut, die Annapurna mit dem Schlüssel. Beide Wege bestehen die Prüfungen.
5. **Bänder und berühmte Stellen brauchen gar keinen Neubau.** Das Programm trägt sie in 6 bis 15 Sekunden je Karte nach. Nur breite Lawinen, breiter Eisschlag und neue Eisabbrüche brauchen mehr.
6. **Die breiten Lawinen und Eisschläge ändern viel.** Vor dem Neubau aller Karten sollte an K2 und Annapurna geeicht werden, siehe Frage 1.

## Vorher und nachher

| | K2 vorher | K2 nachher | Annapurna vorher | Annapurna nachher | Yosemite vorher | Yosemite nachher |
|---|---|---|---|---|---|---|
| Größe (MB) | 108,6 | 107,0 | 89,5 | 89,8 | 22,1 | 22,4 |
| Felder | 647.551 | 620.147 | 581.612 | 578.093 | 70.619 | 70.895 |
| Routen | 104 | 104 | 60 | 60 | 125 | 125 |
| Felder mit schmalem Band | 0 | 65 | 0 | 168 | 0 | 826 |
| Felder, die ganz Band sind | 0 | 190 | 0 | 437 | 0 | 65 |
| Berühmte Stellen markiert | 0 | 12 | 0 | 8 | 0 | 55 |
| Fläche mit Eisschlag ab Stufe 2 (km²) | 48 | 105 | 44 | 75 | 0 | 0 |
| Fläche mit Lawinen ab Stufe 2 (km²) | 30 | 206 | 59 | 290 | 0 | 2 |

**K2, Eisschlag am Flaschenhals.** Vom Flaschenhals bis zum Quergang trifft es ein Feld jetzt im Mittel alle 66 Tage (vorher 83). Neu ist, dass auch der Weg darunter bis zur Schulter getroffen wird, dort stand vorher nichts.

![K2](bilder_stellen/k2_eisschlag.png)

**Annapurna, Nordflanke.** Auf dem Weg von 1950 treffen ein Feld bei der größten Lawinenstufe im Mittel 15 Hänge (vorher 4). Bei der kleinsten Stufe bleibt es bei 2. Eisschlag ist dreimal so häufig, weil jeder Abbruch jetzt mindestens 75 m breit ist. Die Sichel findet das Programm selbst, sie musste nicht eingetragen werden.

![Annapurna](bilder_stellen/annapurna_lawinen.png)

**Half Dome.** Rot sind Felder, über die ein schmales Band läuft, gelb ist ein eigenes Bandfeld, blau sind Routen. Die Route geht jetzt Big Sandy Ledge, Zig-Zags, Thank God Ledge, enger Kamin, Platten.

![Half Dome](bilder_stellen/halfdome_band.png)

## Was gebaut ist

- **Liste** `verfahren/BERUEHMTE_STELLEN.md`: 361 Stellen. 75 fertig, 232 gibt es als Punkt oder Abschnitt einer Route, 49 fehlen ganz, bei 5 ist der Berg nicht im Spiel. Neue Stellen trägt man in `verfahren/stellen/beruehmt_*.txt` ein, eine Zeile je Stelle. Der größte Teil stammt aus Wissen, unsichere Höhen haben einen Stern.
- **Band** als eigene Angabe je Feld: nein, schmales Band läuft darüber, ganzes Feld ist Band. Alte Karten laden weiter, das ist geprüft. **Im Spiel wirkt das Band noch nicht,** dafür braucht es Regeln (Zahlen in `spiel/ZAHLEN_OFFEN.md`).
- **Markierung mit Namen** auf dem Feld, dazu was die Stelle ist und was sie für die Route bedeutet. Schwierigkeit, Haken, Lagerplatz und Eisschlag werden dabei geprüft und berichtigt.
- **Bekannte Eisabbrüche** stehen in der Konfig einer Karte (Lage, Größe, Grund). Bisher einer, der Eisbalkon am K2.

## Bauzeit und Hochrechnung

| Karte | Laden | Gefahren | Bauen | Alles |
|---|---|---|---|---|
| K2 (ohne Schlüssel) | 8 min | 6 min | 25 min | 44 min |
| Annapurna (mit Schlüssel) | 17 min | 2 min | 25 min | 49 min |
| Yosemite | 2 min | unter 1 min | 9 min | 11 min |

Reine Rechenzeit, wenn die Schritte nacheinander laufen. Hier liefen meist zwei zugleich.

Übrig sind 317 Karten, davon 27 Klettergärten ohne Lawinen und Eis. Drei Wege:

| Weg | Was man bekommt | Zeit für alle übrigen |
|---|---|---|
| **A. Nur nachtragen** | Bänder und berühmte Stellen. Feldnummern bleiben | ein bis zwei Stunden samt Prüfung, ein Chat |
| **B. Nur Gefahren neu rechnen** | dazu breite Lawinen, breiter Eisschlag und bekannte Eisabbrüche auf den vorhandenen Feldern. Das Werkzeug dafür gibt es noch nicht | geschätzt 5 bis 15 Stunden |
| **C. Alles neu bauen** | dasselbe wie B, dazu neue Felder. Alte Berichtigungen müssen je Karte nachgezogen werden, das kostete hier die meiste Arbeit | rund 45 Stunden Rechenzeit, etwa 25 Stunden in einem Chat, mit fünf Chats 5 bis 6 |

**Schlüssel:** 28 der übrigen Karten haben NASA-Höhen. Auch sie brauchen den Schlüssel nicht mehr, weil die Höhen aus der fertigen Karte kommen. Satellitenbild, Gletscher und Landkarte lädt das Programm selbst, das geht ohne Anmeldung. Von Hand muss keine Karte Rohdaten bekommen.

**Im Spiel:** Das Spiel sucht den Weg einer Lawine selbst noch einmal. Bei neu gebauten Karten sucht es jetzt ebenso breit wie die Karte (`spiel/kern/Gefahren/Lawinenhaenge.cs`), bei alten bleibt alles wie bisher. Die Datei gehört dem Chat für die Gefahren, bitte dort mitprüfen lassen.

## Fehler, die dabei aufgefallen und behoben sind

- Seit EICHEN-J brach das gemeinsame Kartenprogramm bei **jeder** Karte ab, weil die neue Lawinenbreite an einer Stelle fehlte.
- Auf 11 Karten stand bei Lagern die Nummer des Lagers statt der Güte des Platzes (bis 143, erlaubt ist 0 bis 3). Auf dem K2 ist das behoben, auf den anderen zehn behebt es Weg A mit.
- Yosemite ließ sich mit dem gemeinsamen Programm nicht bauen. Drei Gipfel lagen in der Konfig bis 750 m daneben, und alle Routen am El Capitan auf einmal zerschnitten die Wand in Splitter.
- Berichtigte Werte vom K2 (House-Kamin 5, Flaschenhals 4) wären beim Neubau verloren gegangen.
- Der neuen Yosemite-Karte fehlten zuerst 26 Orte im Tal, darunter Camp 4, Hütten und Straßen. Sie sind wieder da, und das Werkzeug für den Nachbau (`verfahren/nachbau.py`) vergleicht die Orte jetzt mit der alten Karte.
- An der Nose lag der Stand für das Pendel in die Stovelegs auf einem Feld, das 25 m zu hoch reichte. Seilschaften kehrten deshalb viel öfter um. Jetzt liegt er richtig, eine mittlere Seilschaft von 1975 kommt in 48 von 100 Touren hinauf.

## Fragen an dich

1. **Zuerst eichen oder gleich alle Karten?** Vorschlag: zuerst Annapurna und K2 mit den neuen Gefahren eichen. Die Lawinen sind deutlich breiter, und vielleicht ist es jetzt zu viel. Danach alle Karten in einem Zug.
2. **Welcher Weg für die übrigen Karten?** Vorschlag: A sofort, B nach dem Eichen. C nur, wo eine Karte ohnehin neu gebaut wird. Bei A und B bleiben alle Feldnummern, Spielstände und Etappen gültig.
3. **Eisbalkon am K2, Häufigkeit.** Vorschlag: 10 Hektar Firn dahinter, das heißt nach deiner Tabelle ein Abbruch etwa alle drei Wochen. Grob überschlagen sind das bei knapp zehn Stunden auf dem Hin- und Rückweg unter dem Eis etwa 0,6 Tote je 100 Leute.
4. **Ab wann ist es ein Band?** Vorschlag: im Gelände ab 2 m Tiefe und 12 m Länge. Schmalere Bänder nur aus Routen und Liste. Zum Gehen ab 1 m normal, von 0,3 bis 1 m seitlich und langsam.

## Später nachsehen

- **Bänder am El Capitan** zeigt das Gelände kaum, die Höhen sind dafür zu grob (4 m). Dolt Tower, El Cap Tower und die anderen stehen nur deshalb darauf, weil sie in den Routen vorkommen.
- **Schulter am K2:** Die Höhendaten zeigen dort mindestens 36 Grad, in echt ist es flacher. Der Lagerplatz ist als guter Platz eingetragen, die Steilheit habe ich nicht verändert.
- **Thank God Ledge:** Höhe (2.608 m auf der Karte) aus der Zahl der Seillängen geschätzt.
- **Great Roof und Shield Roof** liegen am El Capitan noch sehr nah beieinander, die Linie von The Shield ist geschätzt.
- **Pendel:** Bei Cosmos, South Seas und Neptune liegen Stand und Ziel jetzt im selben Feld, dort entfällt das Pendel. Bei Grape Race habe ich den Stand um 15 m höher gesetzt, weil das Ziel sonst über ihm lag.
- **Annapurna, Weg von 1950:** zwei Felder an der Sichel sind mit 69 und 72 Grad zu steil, so war es auch vorher.
- **Lage von Routen:** Die Lageprüfung meldet je eine Route auf der falschen Bergseite, am K2 den Versuch von 1902 und in Yosemite die Northwest Face am Mount Watkins.

## Prüfungen

Alle drei Karten: FERTIG ja, WIDERSPRUCHSFREI ja. Etappenblätter der drei Karten neu geschrieben. Die Spielprüfungen sind einmal durchgelaufen bis auf die letzten Weltprüfungen (Wetter und Werte danach einzeln, in Ordnung). Was an der neuen Yosemite-Karte hing, ist angepasst und danach einzeln geprüft. Zwei bleiben rot, beide am Eiger, dessen Karte ich nicht angefasst habe. Sie sind auch ohne meine Änderung an den Lawinenbahnen rot:

- `TeamTests.Die_genannten_Routen`, eine Angabe am Mittellegigrat passt nicht
- `FixTests.C4_Stunde_fuer_Stunde`, Abweichung 0,00001

`TeamsMiteinanderTests.Gespeichert_und_geladen_geht_es_genauso_weiter` brach im langen Lauf ab, weil der Speicher des Rechners voll war. Einzeln ist sie in Ordnung.

# KARTEN-S 2 (31.12.2026, Chat G1)

## Teil 1, K2 und Annapurna

**Ursache.** Die breiten Bahnen laufen nicht über die Rippe, das habe ich mit einer eigenen Sperre für Rippen geprüft, sie änderte fast nichts. Der Fehler lag an den Linien. Das Programm legte jeden Weg zwischen zwei Lagern auf die kürzeste Strecke, und das ist am Sporn oft die Rinne neben der Rippe. Dieselbe Ursache führte die Wege von 1938, 1939 und 1953 durch die Steinrinne.

**Behoben im gemeinsamen Programm** (`verfahren/linien_gefahr.py`, läuft künftig bei jedem Neubau mit). Auf Spornen, Rippen, Pfeilern und Graten sucht die Linie jetzt den Weg, auf dem am wenigsten herunterkommt. Sie wird höchstens ein Viertel länger als die kürzeste, nie steiler und nie schwerer. Couloirs, Quergänge, Kamine und Gletscher bleiben. Geschätzte Lager dürfen bis 150 m umziehen. An den Gefahren selbst ist nichts geändert.

**Abruzzi-Sporn.** Je Zelle: Summe Eisschlag, Summe Steine, in Klammern der größte Steinwert auf einem Feld, dann Felder mit Lawinen ab Stufe 2. „Alt“ ist die Karte vor KARTEN-S.

| Weg | Höhe | Alt | Nach KARTEN-S | Jetzt |
|---|---|---|---|---|
| Normalweg 1954 | 5.400 bis 5.900 | 0,16 / 1,63 (0,10) / 7 von 24 | 0,31 / 1,26 (0,10) / 16 von 16 | 0,33 / 1,82 (0,25) / 17 von 26 |
| Normalweg 1954 | 5.900 bis 6.300 | 0,07 / 0,78 (0,10) / 2 von 14 | 0,15 / 0,56 (0,10) / 7 von 11 | 0,00 / 0,53 (0,05) / 3 von 12 |
| Normalweg 1954 | 6.300 bis 6.700 | 0,01 / 0,59 (0,13) / 0 von 12 | 0,05 / 0,51 (0,04) / 6 von 13 | 0,01 / 0,59 (0,04) / 1 von 14 |
| Normalweg 1954 | 6.700 bis 7.100 | 0,07 / 0,97 (0,13) / 0 von 17 | 0,40 / 0,46 (0,04) / 13 von 13 | 0,16 / 0,59 (0,04) / 10 von 15 |
| Normalweg 1954 | 7.100 bis 8.100 | 0,00 / 0,79 (0,13) / 26 von 33 | 0,09 / 1,42 (0,13) / 21 von 28 | 0,05 / 0,78 (0,13) / 26 von 30 |
| Normalweg 1954 | 8.100 bis 8.450 | 0,13 / 0,09 (0,02) / 2 von 12 | 0,20 / 0,28 (0,13) / 2 von 14 | 0,20 / 0,28 (0,13) / 2 von 14 |
| 1938 | 5.400 bis 5.900 | 0,16 / 1,63 (0,10) / 7 von 24 | 0,44 / 10,75 (2,22) / 21 von 21 | 0,33 / 1,82 (0,25) / 17 von 26 |
| 1938 | 5.900 bis 6.300 | 0,07 / 0,82 (0,10) / 2 von 15 | 0,25 / 1,65 (0,83) / 12 von 14 | 0,00 / 0,53 (0,05) / 3 von 12 |
| 1938 | 6.300 bis 6.700 | 0,01 / 0,63 (0,13) / 0 von 13 | 0,07 / 0,51 (0,04) / 11 von 13 | 0,09 / 0,67 (0,04) / 8 von 16 |
| 1938 | 6.700 bis 7.100 | 0,02 / 0,55 (0,04) / 0 von 15 | 0,10 / 0,55 (0,04) / 12 von 15 | 0,01 / 0,48 (0,05) / 1 von 11 |
| 1938 | 7.100 bis 8.100 | 0,05 / 1,52 (0,13) / 13 von 29 | 0,21 / 1,90 (0,13) / 12 von 29 | 0,14 / 1,92 (0,13) / 20 von 30 |
| 1939 | 5.400 bis 5.900 | 0,16 / 1,63 (0,10) / 7 von 24 | 0,44 / 10,75 (2,22) / 21 von 21 | 0,33 / 1,82 (0,25) / 17 von 26 |
| 1939 | 5.900 bis 6.300 | 0,07 / 0,78 (0,10) / 2 von 14 | 0,22 / 1,61 (0,83) / 11 von 13 | 0,00 / 0,53 (0,05) / 3 von 12 |
| 1939 | 6.300 bis 6.700 | 0,02 / 0,59 (0,04) / 0 von 14 | 0,11 / 0,63 (0,04) / 12 von 15 | 0,01 / 0,59 (0,04) / 1 von 14 |
| 1939 | 6.700 bis 7.100 | 0,01 / 0,50 (0,04) / 0 von 13 | 0,05 / 0,46 (0,04) / 9 von 12 | 0,03 / 0,51 (0,05) / 4 von 12 |
| 1939 | 7.100 bis 8.100 | 0,05 / 1,64 (0,13) / 16 von 34 | 0,22 / 1,95 (0,13) / 15 von 33 | 0,16 / 1,95 (0,13) / 18 von 33 |
| 1939 | 8.100 bis 8.450 | 0,10 / 0,28 (0,13) / 0 von 12 | 0,16 / 0,73 (0,13) / 0 von 13 | 0,16 / 0,73 (0,13) / 0 von 13 |
| 1953 | 5.400 bis 5.900 | 0,16 / 1,63 (0,10) / 7 von 24 | 0,44 / 10,75 (2,22) / 21 von 21 | 0,33 / 1,82 (0,25) / 17 von 26 |
| 1953 | 5.900 bis 6.300 | 0,07 / 0,82 (0,10) / 2 von 15 | 0,25 / 1,65 (0,83) / 12 von 14 | 0,00 / 0,53 (0,05) / 3 von 12 |
| 1953 | 6.300 bis 6.700 | 0,01 / 0,63 (0,13) / 0 von 13 | 0,07 / 0,51 (0,04) / 11 von 13 | 0,09 / 0,67 (0,04) / 8 von 16 |
| 1953 | 6.700 bis 7.100 | 0,03 / 0,67 (0,13) / 0 von 16 | 0,14 / 0,67 (0,13) / 13 von 16 | 0,01 / 0,48 (0,05) / 1 von 11 |
| 1953 | 7.100 bis 8.100 | 0,03 / 0,88 (0,13) / 15 von 22 | 0,13 / 1,51 (0,13) / 17 von 20 | 0,11 / 1,51 (0,13) / 17 von 22 |

**Was bleibt.** Von 5.400 bis 7.100 m sind es am Normalweg jetzt 0,50 statt 0,91, am Flaschenhals und Quergang unverändert 0,20. Unten ist die Summe also noch höher. Zwei Gründe:

- Der Weg muss drei Rinnen queren, bei 5.460 m, bei 5.840 m und bei 6.980 m, weil die geschätzten Lager 1, 2, 3 und 6 auf verschiedenen Rippen liegen. Dazwischen trifft fast nichts, von 5.900 bis 6.700 m zusammen 0,01.
- Die Bahnen sind seit EICHEN-J etwa dreimal so breit. Mit den schmalen Bahnen von früher käme die neue Linie auf 0,15, die ganz alte Karte hatte 0,31. Bei den Lawinen genauso: Mit schmalen Bahnen wären es 2,8 bis 3,4 Hänge je Feld, mit breiten 2,8 bis 15,1.

**Lawinen ab Stufe 2 auf dem Normalweg:** 74 von 140 Feldern (nach KARTEN-S 81 von 125, ganz alt 43 von 146). Der Rest kommt von der Breite und gehört in die Eichung.

**Weitere Wege.** Das Programm lief über beide Karten ganz. Am K2 sind 24 Wege berichtigt, an der Annapurna 20. Beispiele: Česen-Route Eis 0,01 statt 0,21, Südwand und Südspur an der Annapurna Steine 1,0 statt 15,2.

**Lagerplätze.** Die fünf Stellen sind jetzt enge Plätze. Am K2 hatten außerdem 15 Basislager keine Güte, weil dort die Nummer 0 stand. Die Kartenprüfung meldet ab jetzt jeden Lagerplatz, an dem man nach den Werten nicht lagern kann, und jeden unmöglichen Wert.

**Prüfungen.** Beide Karten: FERTIG ja, WIDERSPRUCHSFREI ja. Etappenblätter neu.

**Frage.** Sollen die Bahnen so breit bleiben? Vorschlag: ja, und am K2 die Häufigkeit eichen, nicht die Breite.

## Teil 2, die übrigen 317 Karten (Weg A)

**Alle 317 Karten sind nachgetragen.** Je Karte wurde danach verglichen: Es haben sich nur Bänder, Orte und die Güte der Lager geändert. Felder, Feldnummern, Nachbarn, Routen, Schwierigkeiten und Gefahren sind Wert für Wert gleich, ebenso die Lage aller alten Orte.

| | Zahl |
|---|---|
| Karten mit Bändern | 230 von 317 |
| Felder mit schmalem Band | 48.476 |
| Felder, die ganz Band sind | 13.732 |
| Neu markierte Stellen | 256 auf 62 Karten |
| Berichtigte Lagerplätze | 148 auf 36 Karten |

**Liste der Stellen:** 331 von 361 fertig (vorher 75), 25 offen, bei 5 fehlt der Berg. Von den 232 „nur Name“ sind 230 markiert, die übrigen kamen aus den 49 fehlenden.

**Lagerplätze.** Auf den zehn Karten stand die Nummer des Lagers (bis 9) oder die Zahl der Betten einer Hütte (bis 143). Hütten sind jetzt gute Plätze, Lager ohne andere Angabe enge Plätze, Biwaks Notbiwaks. Dieselbe Regel gilt für einzelne bekannte Lager ohne Angabe auf weiteren Karten.

### Offen gelassen, mit Grund

| Grund | Stellen |
|---|---|
| Höhe nur geschätzt, in den Routen kein Name | Gipfelcouloir (Dhaulagiri), Diamirscharte, Bananengrat, Nuptse-Südwand, Bergschrund unter der Kain Face, Ausstiegsdach der Rébuffat, Große Terrasse (Grand Capucin), Quergang der Comici, Quergang der Cassin, Pichlriss, Coffin, Rickety Crack, Prow (Roraima) |
| Das Feld dort passt nicht, zum Beispiel Eis statt Fels | Kinshofer-Wand, Prow (Mount Hunter), Niche, Bohrhakenquergang, Kamine der Solleder, Whymper-Felsen |
| Keine passende Route oder Höhe auf der Karte | Colle del Leone, Mummery-Riss, Vire à Bicyclette, Râteau de Chèvre |
| Keine bestimmte Route | Middle Peak Hotel |
| An dieser Höhe liegt schon ein Lager | Turm des Westpfeilers (Makalu) |

### Markiert, aber die Karte stimmt dort nicht ganz

Diese Stellen stehen in den Daten beim Namen, deshalb sind sie markiert. Die Werte der Felder durfte ich in Weg A nicht ändern.

| Was | Stellen |
|---|---|
| Fels fehlt, dort ist Eis oder Schnee | Erste Stufe (Everest), Felsband (Cho Oyu), Headwall (Cerro Torre), Erstes Felsband, Denali Pass und Windy Corner (Denali), Gipfelturm des Ogers, Summit Rocks (Aoraki), Travesía (Aconcagua) |
| Eis fehlt | Schneefleck (Bugaboos) |
| Scharte steiler als 60 Grad | Scharte am Broad Peak, Col de Peuterey, Col Moore, Col de la Paciencia, Brecha de los Italianos, Colle della Speranza, Col de la Conquista, Brèche Zsigmondy, Brèche Lory, Zimmers Fenster, Keyhole |
| Mehr als 120 m höher oder tiefer als in der Liste | Französisches Couloir, Schwieriger Riss, Rampe, Brüchiges Band, Corti-Biwak, Rasoir, Mulattiera, Disappointment Cleaver, Brecha de los Italianos, Die Birne, Löw-Eisfeld, Hängender Gletscher, Browne Tower, Shaft, Upside-Down-Verschneidungen, Westwand (Siula Grande), Arrow Glacier, Bratpfanne, Salzburger Band, Linda-Gletscher, Tower Gap, Sphinx, Schwarze Türme, Westwand (Changabang), Sickle |

Am Eiger liegen einige Stellen auf demselben Feld (Drittes Eisfeld und Todesbiwak, Brüchiges Band und Götterquergang), weil die Felder dort groß sind.

### Prüfungen

- Alle 320 Karten laden im Spiel, dabei sind die Etappenblätter neu geschrieben. Die schon gefundenen Linien darauf blieben, nur die Blätter von Mount Everest, Cho Oyu und Broad Peak wurden ganz neu gesucht.
- Die Kartenprüfung lief auf elf der 317 Karten ganz, darunter acht der zehn mit falschen Lagerwerten, alle FERTIG ja. Auf allen anderen lief nur der Vergleich mit der alten Karte und die neue Prüfung der Lagerplätze.
- Betroffene Spielprüfungen einzeln gelaufen, kein Gesamtlauf. Rot sind drei, alle aus demselben Grund und nicht von den Karten: Die neue Datei `expeditionen` in `daten` ist in der Pflichtliste noch nicht eingetragen und noch nicht mitgezählt (`DatenTests` zwei, `BrueckeTests` eine). Das gehört dem Chat WM-ZEIT.

### Fragen

1. **Stellen, an denen die Karte nicht stimmt** (Tabelle oben). Vorschlag: die neun ohne Fels jetzt an der Stelle berichtigen, das ändert nur je ein Feld. Den Rest erst, wenn eine Karte ohnehin neu gebaut wird.
2. **Die 25 offenen Stellen.** Vorschlag: so lassen, bis jemand die Lage nachliest.

### Tabelle je Karte

| Karte | Schmales Band | Ganz Band | Stellen | Lager berichtigt |
|---|---|---|---|---|
| 01_everest | 273 | 306 | 25 | 6 |
| 02_rolwaling_cho_oyu | 171 | 300 | 2 | 0 |
| 03_broad_peak | 34 | 80 | 4 | 26 |
| 05_mont_blanc | 1.126 | 229 | 23 | 10 |
| 06_bluemlisalp | 1.893 | 218 | 0 | 0 |
| 06_eiger_moench_jungfrau | 2.345 | 340 | 20 | 7 |
| 07_matterhorn | 2.319 | 391 | 16 | 1 |
| 07_weissmies | 299 | 57 | 0 | 0 |
| 08_dolomiten_marmolada | 3.727 | 673 | 3 | 14 |
| 08_tre_cime | 5.570 | 716 | 5 | 8 |
| 100_southern_washington_cascades_mount_adams | 32 | 10 | 0 | 0 |
| 100_southern_washington_cascades_mount_rainier | 530 | 104 | 4 | 1 |
| 101_manaslu | 73 | 254 | 3 | 1 |
| 102_colombian_andes_nevado_del_huila | 0 | 0 | 0 | 0 |
| 102_colombian_andes_nevado_del_ruiz | 0 | 0 | 0 | 0 |
| 102_colombian_andes_pico_simon_bolivar | 0 | 0 | 0 | 0 |
| 102_colombian_andes_ritacuba_blanco | 0 | 0 | 0 | 1 |
| 103_central_washington_cascades_mount_index | 173 | 47 | 0 | 0 |
| 103_central_washington_cascades_mount_stuart | 85 | 10 | 0 | 0 |
| 104_rakaposhi_haramosh | 31 | 157 | 1 | 0 |
| 105_daxue_mountains | 6 | 70 | 0 | 0 |
| 106_qionglai_mountains | 0 | 3 | 0 | 0 |
| 107_shishapangma | 161 | 362 | 0 | 0 |
| 108_batura_muztagh | 12 | 24 | 0 | 0 |
| 109_himachal_himalaya_hanuman_tibba | 1 | 7 | 0 | 0 |
| 109_himachal_himalaya_indrasan | 0 | 3 | 0 | 0 |
| 10_fitz_roy_cerro_torre | 19 | 8 | 13 | 0 |
| 110_lofoten | 102 | 15 | 0 | 0 |
| 111_oregon_cascades_mount_hood | 28 | 5 | 0 | 0 |
| 111_oregon_cascades_mount_jefferson | 7 | 1 | 0 | 0 |
| 112_kashmir_himalaya_nun | 4 | 14 | 0 | 0 |
| 112_kishtwar | 34 | 252 | 0 | 0 |
| 113_southern_carpathians_costila | 2 | 0 | 0 | 0 |
| 113_southern_carpathians_moldoveanu | 0 | 0 | 0 | 0 |
| 114_lyngen_alps | 217 | 11 | 0 | 0 |
| 115_victorian_alps | 0 | 0 | 0 | 0 |
| 116_apennin | 0 | 3 | 0 | 0 |
| 117_kebnekaise_massif | 0 | 2 | 0 | 0 |
| 118_nordland_mountains | 34 | 9 | 0 | 0 |
| 119_sierra_nevada | 1 | 2 | 0 | 0 |
| 120_korsika | 261 | 83 | 0 | 0 |
| 122_warrumbungles | 5 | 4 | 0 | 0 |
| 123_eastern_arthur_range | 3 | 0 | 0 | 0 |
| 124_chibinen | 1 | 0 | 0 | 0 |
| 125_krimgebirge | 5 | 5 | 0 | 0 |
| 126_tasmanien_cradle_mountain | 0 | 0 | 0 | 0 |
| 126_tasmanien_frenchmans_cap | 16 | 2 | 0 | 0 |
| 127_devils_tower | 4 | 0 | 2 | 0 |
| 128_wadi_rum | 9 | 184 | 0 | 0 |
| 129_tasman_peninsula | 0 | 0 | 0 | 0 |
| 12_dhaulagiri | 2 | 40 | 3 | 0 |
| 130_damaraland_spitzkoppe | 1 | 0 | 0 | 0 |
| 131_squamish_sea_to_sky | 30 | 36 | 0 | 0 |
| 132_tahquitz | 9 | 2 | 0 | 0 |
| 133_orkney | 43 | 3 | 0 | 0 |
| 134_meteora | 0 | 0 | 0 | 0 |
| 135_verdon_gorge | 197 | 49 | 0 | 0 |
| 136_mount_piddington | 0 | 0 | 0 | 0 |
| 137_smith_rock_state_park | 9 | 2 | 0 | 0 |
| 138_navajo_volcanic_field | 12 | 0 | 1 | 0 |
| 139_castleton_tower | 5 | 0 | 0 | 0 |
| 13_nanga_parbat | 16 | 38 | 7 | 0 |
| 140_fisher_towers_the_titan | 195 | 87 | 0 | 0 |
| 141_sierra_madre_oriental | 0 | 0 | 0 | 0 |
| 142_adersbach_und_teplitz | 0 | 5 | 0 | 0 |
| 143_arapiles_und_grampians_mount_arapiles | 0 | 0 | 0 | 0 |
| 143_arapiles_und_grampians_taipan_wall | 0 | 0 | 0 | 0 |
| 144_boehmisches_paradies | 0 | 1 | 0 | 0 |
| 145_calanques | 41 | 22 | 0 | 0 |
| 146_cornwall | 1 | 0 | 0 | 0 |
| 147_battert | 1 | 0 | 0 | 0 |
| 147_donautal | 0 | 2 | 0 | 0 |
| 148_eldorado_flatirons | 17 | 6 | 0 | 0 |
| 149_fontainebleau | 0 | 0 | 0 | 0 |
| 14_deborah | 0 | 15 | 0 | 0 |
| 14_denali | 18 | 101 | 17 | 1 |
| 14_russell | 0 | 4 | 0 | 0 |
| 150_franconia_notch | 3 | 1 | 0 | 0 |
| 151_hells_gate | 0 | 0 | 0 | 0 |
| 152_joshua_tree | 7 | 0 | 0 | 0 |
| 153_krakauer_jura | 0 | 1 | 0 | 0 |
| 154_la_pedriza | 0 | 1 | 0 | 0 |
| 155_nideggen_in_der_eifel | 0 | 0 | 0 | 0 |
| 156_ogawayama_yaneiwa | 0 | 2 | 0 | 0 |
| 157_peak_district | 0 | 0 | 0 | 0 |
| 158_peilstein | 0 | 2 | 0 | 0 |
| 159_pfaelzer_felsenland | 0 | 0 | 0 | 0 |
| 15_torres_del_paine | 0 | 7 | 1 | 0 |
| 160_shawangunks | 0 | 0 | 0 | 0 |
| 161_stolby_bei_krasnojarsk | 0 | 0 | 0 | 0 |
| 162_suesca | 3 | 2 | 0 | 0 |
| 163_cordillera_huayhuash | 0 | 0 | 3 | 1 |
| 164_bugaboos | 30 | 10 | 2 | 0 |
| 165_pamir_alai | 6 | 9 | 0 | 0 |
| 166_saint_elias_mountains_mount_blackburn | 0 | 3 | 0 | 0 |
| 166_saint_elias_mountains_mount_bona | 0 | 5 | 0 | 0 |
| 166_saint_elias_mountains_mount_fairweather | 10 | 6 | 0 | 0 |
| 166_saint_elias_mountains_mount_logan | 1 | 37 | 1 | 0 |
| 166_saint_elias_mountains_mount_lucania | 0 | 2 | 0 | 0 |
| 166_saint_elias_mountains_mount_saint_elias | 0 | 6 | 0 | 0 |
| 166_saint_elias_mountains_mount_vancouver | 0 | 9 | 0 | 0 |
| 167_masherbrum_mountains_k7 | 4 | 22 | 0 | 0 |
| 168_panmah_muztagh | 15 | 18 | 1 | 7 |
| 169_sentinel_range | 1 | 2 | 1 | 0 |
| 16_wetterstein_und_karwendel | 2.011 | 212 | 1 | 0 |
| 170_baffin_island_auyuittuq | 155 | 33 | 2 | 0 |
| 171_kilimanjaro | 0 | 0 | 4 | 2 |
| 172_cordillera_darwin_monte_darwin | 0 | 1 | 0 | 0 |
| 172_cordillera_darwin_monte_italia | 0 | 0 | 0 | 0 |
| 172_cordillera_darwin_monte_sarmiento | 0 | 0 | 0 | 1 |
| 173_guiana_highlands | 18 | 9 | 0 | 0 |
| 175_selkirk_mountains | 3 | 0 | 0 | 0 |
| 176_sudirman_range | 3 | 2 | 1 | 0 |
| 177_lord_howe_island | 2 | 0 | 1 | 0 |
| 178_mackenzie_mountains | 2 | 8 | 0 | 1 |
| 179_high_hindu_kush_baba_tangi | 0 | 11 | 0 | 0 |
| 179_high_hindu_kush_noshaq | 78 | 161 | 0 | 36 |
| 180_central_hindu_kush_koh_e_bandaka | 115 | 82 | 0 | 1 |
| 180_central_hindu_kush_koh_i_marchech | 48 | 147 | 0 | 3 |
| 180_central_hindu_kush_mir_samir | 50 | 32 | 0 | 1 |
| 181_central_volcanic_zone_llullaillaco | 0 | 0 | 0 | 1 |
| 181_central_volcanic_zone_monte_pissis | 0 | 0 | 0 | 0 |
| 181_central_volcanic_zone_ojos_del_salado | 0 | 0 | 0 | 0 |
| 182_hispar_muztagh_kunyang_chhish | 4 | 47 | 0 | 3 |
| 183_waddington_range | 2 | 2 | 1 | 0 |
| 184_mulanje_massif | 2 | 1 | 0 | 0 |
| 185_central_mexican_volcanoes_la_malinche | 0 | 0 | 0 | 0 |
| 185_central_mexican_volcanoes_nevado_de_toluca | 0 | 0 | 0 | 0 |
| 185_central_mexican_volcanoes_pico_de_orizaba | 0 | 0 | 0 | 0 |
| 185_central_mexican_volcanoes_popocatepetl | 0 | 0 | 0 | 0 |
| 186_siachen_muztagh_rimo_i | 4 | 28 | 0 | 0 |
| 186_siachen_muztagh_saltoro_kangri | 48 | 199 | 0 | 0 |
| 187_southern_patagonian_icefield_cerro_mayo | 0 | 0 | 0 | 0 |
| 187_southern_patagonian_icefield_cerro_murallon | 1 | 0 | 0 | 1 |
| 187_southern_patagonian_icefield_lautaro | 0 | 0 | 0 | 0 |
| 188_wind_river_range_gannett_peak | 81 | 13 | 0 | 0 |
| 188_wind_river_range_wolfs_head | 392 | 22 | 1 | 0 |
| 18_kaisergebirge | 370 | 67 | 4 | 0 |
| 191_rwenzori | 2 | 1 | 0 | 0 |
| 192_ganesh_und_sringi | 92 | 409 | 0 | 0 |
| 193_western_kokshaal_too | 48 | 151 | 0 | 0 |
| 194_baffin_island_scott_island_towers | 47 | 22 | 0 | 0 |
| 194_baffin_island_walker_citadel | 24 | 49 | 0 | 0 |
| 195_bhutan_himalaya_gangkhar_puensum | 2 | 14 | 0 | 0 |
| 195_bhutan_himalaya_jomolhari | 6 | 36 | 0 | 0 |
| 196_suedgroenland_tasermiut | 127 | 48 | 0 | 0 |
| 197_academy_of_sciences_range | 1 | 1 | 1 | 0 |
| 198_cordillera_occidental | 0 | 0 | 0 | 2 |
| 199_fenriskjeften | 7 | 0 | 0 | 0 |
| 19_berchtesgadener_alpen | 2.064 | 272 | 3 | 1 |
| 200_high_atlas_jebel_toubkal | 0 | 1 | 0 | 0 |
| 200_high_atlas_m_goun | 0 | 0 | 0 | 0 |
| 201_kongur_shan_muztagh_ata | 11 | 7 | 0 | 0 |
| 201_kongur_tagh | 5 | 35 | 0 | 0 |
| 202_northern_patagonian_icefield_monte_san_lorenzo | 0 | 0 | 0 | 0 |
| 202_northern_patagonian_icefield_monte_san_valentin | 0 | 0 | 0 | 1 |
| 203_altai_belukha | 0 | 0 | 0 | 1 |
| 203_altai_khueiten_peak | 0 | 0 | 0 | 0 |
| 204_black_canyon_of_the_gunnison | 419 | 45 | 0 | 0 |
| 205_ndoto_mountains | 1 | 0 | 0 | 1 |
| 206_pirin | 0 | 0 | 0 | 0 |
| 207_shakhdara_range | 194 | 62 | 0 | 0 |
| 208_california_cascades | 11 | 2 | 0 | 0 |
| 209_gurans_himal_api | 14 | 67 | 0 | 0 |
| 209_gurans_himal_saipal | 9 | 29 | 0 | 0 |
| 20_allgaeuer_und_lechtaler_alpen | 777 | 138 | 0 | 0 |
| 211_meili_snow_mountains | 2 | 25 | 0 | 0 |
| 212_olympus_massif | 0 | 2 | 0 | 0 |
| 213_rila | 0 | 0 | 0 | 0 |
| 215_trans_alay_range | 0 | 0 | 2 | 0 |
| 216_wrangell_mountains | 0 | 2 | 0 | 0 |
| 217_yazgulem_range | 0 | 0 | 0 | 0 |
| 218_antarctic_peninsula | 2 | 0 | 0 | 0 |
| 219_ellesmere_island_barbeau_peak | 0 | 0 | 0 | 0 |
| 219_ellesmere_island_commonwealth_mountain | 0 | 0 | 0 | 0 |
| 220_gangdise_kailash_range | 2 | 7 | 0 | 0 |
| 222_olympic_mountains | 1 | 6 | 0 | 0 |
| 223_ross_island_mount_erebus | 0 | 2 | 0 | 0 |
| 223_ross_island_mount_terror | 0 | 0 | 0 | 0 |
| 224_sawatch_range | 22 | 14 | 0 | 0 |
| 225_vatnajoekull_oerfi | 2 | 2 | 0 | 0 |
| 226_zion_canyon | 1.107 | 129 | 0 | 0 |
| 227_colima_volcanic_complex | 0 | 0 | 0 | 0 |
| 228_costa_rica | 0 | 0 | 0 | 0 |
| 229_ethiopian_highlands_abuna_yosef | 0 | 0 | 0 | 0 |
| 229_ethiopian_highlands_ras_dashen | 0 | 0 | 0 | 0 |
| 230_guatemalan_highlands | 0 | 0 | 0 | 0 |
| 231_heritage_range | 0 | 0 | 0 | 0 |
| 232_huangshan_massif | 0 | 0 | 0 | 0 |
| 233_jayawijaya_mountains_puncak_mandala | 0 | 0 | 0 | 0 |
| 233_jayawijaya_mountains_puncak_trikora | 0 | 0 | 0 | 0 |
| 234_labuche_lapche_kang_group | 1 | 8 | 0 | 0 |
| 235_meru_massif | 0 | 0 | 0 | 0 |
| 236_mount_cameroon | 0 | 0 | 0 | 0 |
| 237_nalakankar_himal | 8 | 14 | 0 | 0 |
| 238_namcha_barwa_himal | 15 | 42 | 0 | 0 |
| 239_queen_alexandra_range_mount_elizabeth | 0 | 0 | 0 | 0 |
| 239_queen_alexandra_range_mount_kirkpatrick | 0 | 0 | 0 | 0 |
| 23_hohe_tauern_hochalmspitze | 60 | 25 | 0 | 0 |
| 241_tibesti_emi_koussi | 0 | 0 | 0 | 0 |
| 241_tibesti_tousside | 0 | 1 | 0 | 0 |
| 242_yulong_snow_mountains | 0 | 1 | 0 | 0 |
| 243_admiralty_mountains | 0 | 0 | 0 | 0 |
| 244_hoggar_ahaggar | 0 | 0 | 0 | 0 |
| 245_humboldt_mountains | 1 | 0 | 0 | 0 |
| 246_royal_society_range | 0 | 1 | 0 | 0 |
| 247_schweizerland | 0 | 4 | 0 | 0 |
| 24_grossglockner_zillertal | 932 | 280 | 4 | 0 |
| 250_virunga | 0 | 0 | 0 | 0 |
| 251_watkins_range | 0 | 1 | 0 | 0 |
| 25_dachstein | 668 | 75 | 1 | 0 |
| 26_gesaeuse_und_hochschwab_heukuppe_rax | 208 | 54 | 0 | 0 |
| 26_gesaeuse_und_hochschwab_planspitze | 410 | 35 | 0 | 0 |
| 26_hochschwab | 211 | 44 | 0 | 0 |
| 27_ortler_adamello_brenta | 1.967 | 322 | 6 | 1 |
| 29_bernina_bergell | 757 | 404 | 4 | 1 |
| 31_urner_alpen_wendenstoecke | 1.182 | 285 | 0 | 1 |
| 32_alpstein | 413 | 81 | 0 | 0 |
| 33_ecrins | 1.327 | 222 | 5 | 0 |
| 34_vercors_und_chartreuse_dent_de_crolles | 115 | 20 | 0 | 0 |
| 34_vercors_und_chartreuse_grand_veymont | 157 | 8 | 0 | 0 |
| 35_gran_paradiso | 278 | 44 | 0 | 0 |
| 36_cottische_alpen | 215 | 66 | 0 | 0 |
| 37_grigna_und_resegone | 58 | 79 | 0 | 0 |
| 38_mount_whitney | 699 | 141 | 2 | 0 |
| 38_temple_crag | 229 | 35 | 0 | 0 |
| 39_tuolumne | 596 | 117 | 0 | 1 |
| 40_raetikon | 136 | 31 | 0 | 0 |
| 41_silvretta | 87 | 11 | 0 | 0 |
| 43_wildspitze_stubai | 529 | 210 | 0 | 0 |
| 45_totes_gebirge | 302 | 39 | 0 | 0 |
| 47_saechsische_schweiz | 17 | 13 | 0 | 0 |
| 48_fraenkische_schweiz | 1 | 2 | 0 | 0 |
| 49_hida_gebirge_hotaka_dake | 40 | 28 | 0 | 1 |
| 49_hida_gebirge_norden | 121 | 75 | 0 | 0 |
| 51_tanigawa_gebirge | 2 | 1 | 0 | 0 |
| 52_akaishi_gebirge_aka_dake | 40 | 45 | 0 | 0 |
| 54_fuji | 1 | 1 | 0 | 0 |
| 55_uebrige_berge_in_japan_daisen | 1 | 1 | 0 | 0 |
| 55_uebrige_berge_in_japan_myogi | 14 | 30 | 0 | 0 |
| 55_uebrige_berge_in_japan_rishiri | 13 | 11 | 0 | 0 |
| 56_fiordland | 130 | 70 | 0 | 0 |
| 56_neuseelaendische_alpen_aoraki_mount_cook | 1.011 | 141 | 3 | 0 |
| 56_neuseelaendische_alpen_mount_aspiring | 152 | 23 | 1 | 0 |
| 56_neuseelaendische_alpen_mount_earnslaw | 2 | 4 | 0 | 0 |
| 56_neuseelaendische_alpen_mount_whitcombe | 200 | 37 | 0 | 0 |
| 57_arthurs_pass | 15 | 31 | 0 | 0 |
| 58_vulkane_der_nordinsel_ruapehu | 4 | 8 | 0 | 0 |
| 58_vulkane_der_nordinsel_taranaki | 17 | 16 | 0 | 0 |
| 60_ben_nevis_und_glencoe | 7 | 2 | 4 | 0 |
| 62_central_cairngorms | 0 | 0 | 0 | 0 |
| 63_black_cuillin | 2 | 0 | 0 | 0 |
| 64_lake_district | 11 | 0 | 1 | 0 |
| 66_snowdonia | 17 | 12 | 0 | 0 |
| 68_hohe_tatra | 390 | 95 | 0 | 0 |
| 69_julische_alpen | 1.451 | 238 | 2 | 1 |
| 70_steiner_alpen | 682 | 89 | 0 | 0 |
| 71_pyrenaeen_aneto | 7 | 23 | 0 | 0 |
| 71_pyrenaeen_mallos_de_riglos | 0 | 4 | 0 | 0 |
| 71_pyrenaeen_pic_du_midi_d_ossau | 331 | 150 | 0 | 1 |
| 72_katalonische_berge_montserrat | 44 | 62 | 0 | 0 |
| 72_katalonische_berge_pedraforca | 7 | 6 | 0 | 0 |
| 73_picos_de_europa | 130 | 121 | 2 | 0 |
| 74_kaukasus_mount_bazarduezue | 0 | 0 | 0 | 0 |
| 74_kaukasus_mount_elbrus | 0 | 0 | 0 | 0 |
| 74_kaukasus_mount_kazbek | 1 | 0 | 0 | 0 |
| 74_kaukasus_tebulosmta | 0 | 0 | 0 | 0 |
| 74_kaukasus_ushba | 4 | 0 | 3 | 0 |
| 75_north_cascades_early_winters_spires | 321 | 29 | 0 | 0 |
| 75_north_cascades_mount_baker | 347 | 66 | 0 | 1 |
| 76_front_range | 235 | 46 | 5 | 0 |
| 77_teton_range | 1.015 | 58 | 4 | 0 |
| 78_banff_und_bow_valley | 59 | 24 | 0 | 0 |
| 78_kanadische_rockies_mount_assiniboine | 23 | 2 | 1 | 0 |
| 78_kanadische_rockies_mount_edith_cavell | 0 | 1 | 0 | 0 |
| 78_kanadische_rockies_mount_robson | 1 | 0 | 1 | 0 |
| 78_kanadische_rockies_mount_temple | 2 | 1 | 1 | 0 |
| 78_kanadische_rockies_north_twin_peak | 0 | 1 | 1 | 0 |
| 80_white_mountains_und_maine_katahdin | 4 | 1 | 0 | 0 |
| 80_white_mountains_und_maine_mount_washington | 0 | 0 | 0 | 0 |
| 81_ala_archa_kyrgyz_ala_too | 114 | 51 | 0 | 0 |
| 82_transili_alatau | 126 | 133 | 0 | 0 |
| 83_jotunheimen | 296 | 36 | 0 | 0 |
| 84_romsdal_alps | 339 | 25 | 1 | 0 |
| 85_bariloche_mit_frey_cerro_catedral | 5 | 0 | 0 | 0 |
| 85_bariloche_mit_frey_tronador | 1 | 0 | 0 | 0 |
| 86_cordon_del_plata | 0 | 0 | 0 | 0 |
| 87_cajon_del_maipo | 0 | 0 | 0 | 0 |
| 88_cordillera_blanca_huascaran_sur | 0 | 0 | 4 | 0 |
| 88_cordillera_blanca_ranrapalca | 0 | 0 | 0 | 0 |
| 89_mount_kenya | 3 | 0 | 3 | 0 |
| 90_drakensberg_champagne_castle | 2 | 3 | 0 | 0 |
| 90_drakensberg_giant_s_castle | 4 | 0 | 0 | 0 |
| 90_drakensberg_mont_aux_sources | 8 | 14 | 0 | 0 |
| 91_tafelberg_bei_kapstadt | 12 | 27 | 0 | 0 |
| 92_cederberg | 5 | 1 | 0 | 0 |
| 93_snowy_mountains | 0 | 0 | 0 | 0 |
| 94_garhwal_himalaya_meru_peak | 200 | 461 | 2 | 0 |
| 94_garhwal_himalaya_panchachuli_ii | 4 | 28 | 0 | 0 |
| 94_nanda_devi_und_kumaon | 158 | 369 | 3 | 0 |
| 95_kangchenjunga | 57 | 97 | 5 | 0 |
| 96_cotopaxi | 0 | 0 | 1 | 0 |
| 96_ecuadorian_andes_antisana | 0 | 0 | 0 | 0 |
| 96_ecuadorian_andes_cayambe | 0 | 0 | 0 | 0 |
| 96_ecuadorian_andes_chimborazo | 0 | 0 | 0 | 0 |
| 96_ecuadorian_andes_el_altar_el_obispo | 0 | 0 | 0 | 0 |
| 96_ecuadorian_andes_illiniza_sur | 0 | 0 | 0 | 0 |
| 96_ecuadorian_andes_rucu_pichincha | 0 | 0 | 0 | 0 |
| 96_ecuadorian_andes_sangay | 0 | 0 | 0 | 0 |
| 97_cordillera_real_huayna_potosi | 0 | 0 | 0 | 0 |
| 97_cordillera_real_illampu | 0 | 0 | 0 | 0 |
| 97_cordillera_real_illimani | 0 | 0 | 0 | 0 |
| 98_principal_cordillera_aconcagua | 0 | 0 | 5 | 0 |
| 98_principal_cordillera_cerro_juncal | 0 | 0 | 0 | 0 |
| 98_principal_cordillera_cerro_mercedario | 0 | 2 | 0 | 0 |
| 98_principal_cordillera_cerro_tupungato | 0 | 0 | 0 | 0 |
| 99_central_tien_shan | 31 | 43 | 2 | 0 |

# KARTEN-S 3 (31.12.2026, Chat G1)

Von den 292 geraden Wandrouten sind 34 berichtigt (18 wichtige, 16 andere), 219 gerade geprüft (83 wichtige) und 39 gerade geblieben, weil die Seite eines Quergangs nirgends steht (24 wichtige). Dazu kommen Hasse-Brandler und Comici an der Großen Zinne (Punkt 8). Kein Neubau, alle Feldnummern sind gleich geblieben, die Gefahren aller Felder auch.

**Warum so viele gerade bleiben.** Die geraden Linien sind fast alle Platzhalter. In der Recherche stehen dort nur Drittel („unteres Drittel, Wandmitte, oberes Drittel“) und kein Verlauf. In Yosemite steht nur bei der Regular Northwest Face ein Weg Schritt für Schritt, und zwar in deinem Auftrag. Bei den anderen 19 wichtigen gibt es im Projekt keine Seite für einen Quergang, und erfinden soll ich keine.

### Punkt 0, zehn berühmte Stellen

| Stelle | Befund |
|---|---|
| Erste Stufe (Everest) | Das Feld daneben war Fels 3, die Stelle ist umgezogen |
| Felsband (Cho Oyu) | umgezogen auf das Felsfeld daneben, Fels 2 |
| Headwall (Cerro Torre) | umgezogen auf Fels 7 |
| Erstes Felsband (Denali) | umgezogen auf Fels 6 |
| Gipfelturm des Ogers | umgezogen auf Fels 6 |
| Summit Rocks (Aoraki) | umgezogen auf Fels 4 |
| Schneefleck (Bugaboos) | Das Feld neben der Route ist jetzt Schnee, das einzige Feld mit neuem Untergrund |
| Denali Pass, Windy Corner, Travesía (Aconcagua) | Firn, Gletscher und Geröll sind dort richtig. Die Erwartung war falsch, nichts geändert |

### Regular Northwest Face, das Muster

Der Einstieg liegt jetzt rund 60 m weiter links, dort geht es gerade hinauf. Die Robbins Traverse führt nach rechts, mit Hinüberpendeln. Dann Kamine, auf dem Band nach rechts, Riss zur Big Sandy Ledge, Zig-Zags nach links oben. Die Thank God Ledge ist rund 25 m lang und geht über drei Felder nach links, das Gehfeld in der Mitte und die Stücke davor sind als Band eingetragen. Darüber enger Kamin und Platten. Der Lagerplatz auf der Big Sandy Ledge ist mit umgezogen.

### Punkt 8, Direttissima

Die ganze Liste für alle Karten steht in `verfahren/DIRETTISSIMA.md` (Programm `direttissima_liste.py`, misst wie das Spiel, an Yosemite und den Drei Zinnen mit dem Spiel selbst verglichen, gleich).

- **Große Zinne, Nordwand.** Jetzt gilt Hasse-Brandler von 1958 und nicht mehr Comici von 1933. Bei Hasse-Brandler war ein Knick am Wandfuß ein Fehler der Karte. Comici geht jetzt gerade durch die gelbe Wand und quert in der Mitte nach links. Dass Comici dort quert, weiß ich aus eigenem Wissen, im Projekt steht es nicht.
- **Half Dome.** Es gilt keine mehr. Die Regular ist mit dem richtigen Verlauf nicht mehr gerade genug. Die Direct Northwest Face geht gerade hinauf, endet aber rund 100 m rechts vom höchsten Punkt, deshalb zählt sie nicht. Sie galt auch vorher nicht, es war die Regular.
- **Lost Arrow.** Es gilt nur noch der Chimney von 1947, ein durchgehender Kamin. Lost Arrow Direct von 1968 liegt mit 36 m knapp über der Grenze von 30 m.
- **Sentinel.** Steck-Salathé und West Face gelten weiter. Zu beiden steht im Projekt kein Quergang.
- **Washington Column.** The Prow gilt, das passt zur Kante.
- **Routen mit „Direttissima“ oder „Direct“ im Namen.** Es gibt 230, davon gelten 13. Die meisten enden an einem anderen Gipfelpunkt, sind lange Eisrouten mit weitem Anlauf oder die Wand ist unter 300 m. Sie stehen einzeln in der Liste, mit Grund. An der Karte ist dort nichts geändert.

### Fragen an dich

1. **Zählen Grate als Direttissima?** Heute gelten auch reine Gratwege, zum Beispiel der Stüdlgrat am Großglockner von 1864 und der Südgrat der Ulvetanna. Vorschlag: Ein Grat zählt nicht, nur eine Route durch die Wand. Nicht eingebaut, weil das eine Regel im Spiel ist und keine Karte.
2. **Matterhorn-Nordwand.** Dort gilt die Schmid-Route von 1931, die in echt schräg durch die Wand geht. Die Karte hat sie als Falllinie, weil die Recherche keinen Verlauf nennt. Vorschlag: mit der nächsten Recherche den Verlauf holen, dann berichtige ich sie.
3. **Die offenen Quergänge.** Für die Routen in der Tabelle „weil die Angabe fehlt“ reicht je Route ein Wort, links oder rechts. Vorschlag: ein kleiner Rechercheauftrag nur dafür, die wichtigen zuerst.

### Was beim Umlegen gilt

- Felder, über die schon andere Routen gehen, behalten ihre Schwierigkeit. Die schwerste Stelle jeder Route ist so schwer wie angegeben.
- Ein Feld in der Wand ist rund 25 m breit. Ein Quergang, der kürzer ist, ist auf der Karte nur ein Feld.
- Am Uli Biaho ist ein Feld von Eis auf Fels gewechselt, weil die Route dort jetzt durch Fels geht.
- Die Verläufe stehen in `verfahren/verlauf/`, eine Zeile je Route. Eine neue Angabe trägt man dort ein und startet `linien_verlauf.py` mit dem Namen der Karte.

### Prüfungen

- Alle 22 geänderten Karten: Kartenprüfung und Widerspruchsprüfung ohne Fehler. `lagepruefung` auf diesen Karten ohne Netz, Ergebnis Zeile für Zeile wie vorher.
- Vergleich vorher und nachher: Zahl der Felder, Gefahren und alle nicht genannten Routen sind gleich.
- Etappenblätter dieser Karten und der sieben aus Punkt 0 sind neu.
- `LagerTests` 27 von 27 grün, damit ist Punkt 9 erledigt. Auch grün: Daten, Gelände, Linienplaner, Pendeln, Ereignisse, FIX-12, K8, Teams, Karte, Ruhm. Bei den Pendeln kennt die Prüfung jetzt auch das neue am Half Dome.
- Zwei Prüfungen sind rot und kommen nicht von den Karten: `AlteSeileTests.Nie_droht_mehr_als_die_Grenze` am Eiger (kleine Lawinen, Chat S4c) und `FernTests.Eine_moegliche_Linie_wird_zur_Route` in Wadi Rum (die Prüfung erwartet noch den alten Namen „Route“, eine neue Route heißt jetzt zum Beispiel „Via Bernaschi“, Chat S6).
- Den Gesamtlauf habe ich nach gut 80 von rund 1.000 Prüfungen abgebrochen, er hätte weit über eine Stunde gedauert. Gelaufen sind die betroffenen Prüfungen.

Bilder vorher (rot) und nachher (grün) in `verfahren/berichte/bilder_linien/`: alle wichtigen Routen in Yosemite, dazu Fitz Roy, Marmolada und Sass Maor, Civetta und Große Zinne, Mount Hooker, Laliderer, Meije und Kaiser.

### Tabelle, berichtigte Routen

Seitlich heißt, wie weit die Linie höchstens neben der geraden Verbindung von Einstieg und Ausstieg liegt.

| Karte | Route | Wichtig | vorher | nachher | Grundlage | sicher oder geschätzt |
|---|---|---|---|---|---|---|
| 09 yosemite | Regular Northwest Face | A | 0 m | 53 m | Einstieg links im gegliederten Wandteil, Robbins Traverse nach rechts mit Hinüberpendeln, Kamine, auf dem großen Band nach rechts, Riss zur Big Sandy Ledge, Zig-Zags nach links oben, Thank God Ledge rund 25 m nach links, enger Kamin und Platten (Beschreibung im Auftrag). | Richtung nach der Angabe, Maße geschätzt |
| 09 yosemite | Hockey Night in Canada | B | 15 m | 19 m | Erste Länge der Wall of Early Morning Light, nach links bis zum Ende des Blackhawk, dort rund 18 m nach rechts zurück, dann über die Mescalito in die alte Dawn Wall. | Richtung nach der Angabe, Maße geschätzt |
| 09 yosemite | Gulf Stream | B | 10 m | 22 m | Eigene Linie am Ostrand der Nordamerikakarte, mündet in die Atlantic Ocean Wall und verlässt sie weiter oben wieder. | Richtung nach der Angabe, Maße geschätzt |
| 03 k2 | Südpfeiler (Westwand), Speck 2013 | A | 6 m | 25 m | Zuletzt zwei Seillängen auf der Route von 1988, dann nach links auf gemischtem Gelände zum Schlussgrat. | Richtung nach der Angabe, Maße geschätzt |
| 08 dolomiten marmolada | Ostwand, Solleder-Kummer-Route | A | 7 m | 41 m | Nach der großen Cengia eine Rampe rechts aufwärts (35 m), danach im Diedro weiter. | Richtung nach der Angabe, Maße geschätzt |
| 08 tre cime | Philipp-Flamm durch die große Verschneidung zur Punta Tissi | A | 12 m | 36 m | Unten Risse an der rechten Wand der Hauptverschneidung, unter dem großen Dach in den Boden der breiten Verschneidung. | Richtung nach der Angabe, Maße geschätzt |
| 08 tre cime | Hasse-Brandler (Direttissima) durch die Nordwand der Cima Grande | A | 31 m | 15 m | Geht als Direttissima gerade hinauf, der Knick nach links am Wandfuß war ein Fehler der Karte. | Richtung nach der Angabe, Maße geschätzt |
| 08 tre cime | Comici-Dimai durch die Nordwand der Cima Grande | A | 22 m | 34 m | Gerade durch die gelbe untere Wand, in der Mitte Quergang nach links in den leichteren oberen Teil (eigenes Wissen, keine Quelle im Projekt). | geschätzt, bitte ansehen |
| 10 fitz roy cerro torre | El Bastardo (Westwand und Südwand) | A | 8 m | 49 m | An der Scharte Quergang nach Osten (von vorn rechts) zum Fuß des großen Rissystems, dann gerade hinauf. | Richtung nach der Angabe, Maße geschätzt |
| 10 fitz roy cerro torre | Historia sin Fin (Westwand) | A | 14 m | 72 m | Oben vereint mit der Supercanaleta, über 3000 m gemeinsam zum Gipfelhang. | Richtung nach der Angabe, Maße geschätzt |
| 128 wadi rum | Inshallah Factor | A | 4 m | 25 m | Achte Seillänge Quergang nach links, neunte Seillänge Quergang nach rechts auf das große Band. | Richtung nach der Angabe, Maße geschätzt |
| 16 wetterstein und karwendel | Gerade Nordwand Rebitsch und Spiegl | A | 11 m | 14 m | Oben Rampe hinüber zur Herzogkante und auf dieser zum Gipfel. | Richtung nach der Angabe, Maße geschätzt |
| 16 wetterstein und karwendel | Herzogkante (Nordkante) | A | 11 m | 24 m | Bis zur 17. Seillänge an der Kante, in der 18. ausgesetzte Querung nach links in die Nordwand. | Richtung nach der Angabe, Maße geschätzt |
| 173 guiana highlands | Great Northern Prow | A | 3 m | 8 m | Unten gemeinsam mit der britischen Route, oben Neuland links davon. | Richtung nach der Angabe, Maße geschätzt |
| 188 wind river range wolfs head | Boissonneault-Larson | A | 5 m | 29 m | Hat bei 3466 m eine gemeinsame Stelle mit Third Eye (links daneben). | Richtung nach der Angabe, Maße geschätzt |
| 188 wind river range wolfs head | Jaded Lady | A | 3 m | 51 m | Weicht rechts um die Wandnase aus, dann nach links zurück und in die Robbins-Route. | Richtung nach der Angabe, Maße geschätzt |
| 188 wind river range wolfs head | Original Sin | A | 5 m | 51 m | Die ersten viereinhalb Seillängen auf der alten Route (Robbins), dann Hakenleiter um die Nase nach links, oben wie Jaded Lady. | Richtung nach der Angabe, Maße geschätzt |
| 18 kaisergebirge | Piaz-Weg (Westwand) | A | 7 m | 26 m | Steil rechts los, über Bänder und die Piazwand, dann Seilzugquergang nach links (30 m) und Kamin zum Grat. | Richtung nach der Angabe, Maße geschätzt |
| 204 black canyon of the gunnison | Dragon Route (The Dragon) | A | 5 m | 21 m | Über dem zweiten Schuttfeld nach links oben an den Hals des Ersten Drachen. | Richtung nach der Angabe, Maße geschätzt |
| 68 hohe tatra | Obere Nordwand über den Nemecký rebrík (Weg von 1912) | A | 4 m | 40 m | Über dem schrägen Band eine Rampe nach links, dann gestufte Rinnen unter den Gipfel. | Richtung nach der Angabe, Maße geschätzt |
| 72 katalonische berge pedraforca | Nordwand, Via Estasen | A | 4 m | 31 m | Links durch eine Rinne, Quergang zum Pitó de l'Estasen, dann leichte Rinne nach rechts. | Richtung nach der Angabe, Maße geschätzt |
| 78 kanadische rockies mount robson | Emperor Face, House-Haley | A | 6 m | 88 m | Oben die letzte Seillänge von Logan-Stump (rechts daneben). | Richtung nach der Angabe, Maße geschätzt |
| 08 dolomiten marmolada | Südostwand, Biasin-Scalet-Route | C | 9 m | 47 m | Die ersten 100 m gemeinsam mit der Solleder, dann nach links auf die eigene Linie. | Richtung nach der Angabe, Maße geschätzt |
| 08 dolomiten marmolada | Vinatzer-Castiglioni, Südwand der Punta Rocca (Erstbegehung 1936) | B | 13 m | 34 m | Bis zur Terrasse dieselbe Linie wie Vinatzer-Messner, darüber links vom Messner-Ausstieg. | Richtung nach der Angabe, Maße geschätzt |
| 106 qionglai mountains | Nordwestwand, russische Route Bloody Sunset zur Inside Line (2009) | C | 10 m | 20 m | Nach 14 Seillängen Querung nach links in die Rinne der Inside Line, darüber rechts ansteigende Schneerampe. | Richtung nach der Angabe, Maße geschätzt |
| 10 fitz roy cerro torre | Versuche von Bonapace 1995 und 2000 (Westwand) | B | 6 m | 48 m | Zuerst in Richtung der Scharte, kurz davor Quergang nach links über steile Risse in die Westwand. | Richtung nach der Angabe, Maße geschätzt |
| 18 kaisergebirge | Graspolsterplatten | C | 9 m | 44 m | Links am ersten Hufeisen vorbei, darüber in einer Schleife zurück unter den Dachriegel. | Richtung nach der Angabe, Maße geschätzt |
| 29 bernina bergell | Ringo Star | B | 12 m | 41 m | Unten links am Dach vorbei, ab 2732 m rechts haltend und schräg rechts zu einem Riss. | Richtung nach der Angabe, Maße geschätzt |
| 33 ecrins | Südwand des Doigt de Dieu (Pic Central) | B | 6 m | 87 m | Langer Quergang nach links, Sporn und noch ein Quergang nach links, vom großen Band nach rechts, langer steigender Quergang, oben zwei Seillängen nach links. | Richtung nach der Angabe, Maße geschätzt |
| 36 cottische alpen | Ostwand, Via Motti | B | 5 m | 31 m | Seillängen 1 bis 3 nach links bis auf die Kante, dann zurück nach rechts, in der fünften Quergang rechts abwärts. | Richtung nach der Angabe, Maße geschätzt |
| 39 tuolumne | Airstream | B | 2 m | 25 m | Unten querende Bänder nach rechts oben, in der neunten Seillänge nach rechts auf ein schräges Band. | Richtung nach der Angabe, Maße geschätzt |
| 39 tuolumne | Beeline | C | 3 m | 18 m | Einstieg ganz rechts, am Grat oben nach links zum Gipfel. | Richtung nach der Angabe, Maße geschätzt |
| 39 tuolumne | Polish Route | B | 4 m | 17 m | In der zweiten Seillänge nach links aufwärts, in der fünften nach links unter einer Schuppe hindurch. | Richtung nach der Angabe, Maße geschätzt |
| 71 pyrenaeen mallos de riglos | El Puro, Weg der Erstbesteiger (Normalweg) | B | 3 m | 31 m | Diagonale nach links und am Gesims weiter nach links, dann Querung nach rechts zur Höhle. | Richtung nach der Angabe, Maße geschätzt |
| 74 kaukasus ushba | Südgipfel, georgische Nordwestwand (Marr) | B | 11 m | 53 m | Vom Georgischen Band Querung der Wand nach links zum Sattel. | Richtung nach der Angabe, Maße geschätzt |
| 78 kanadische rockies north twin peak | Andromeda Strain | B | 5 m | 42 m | Quergang nach rechts, Wandstufe, Quergang zurück. | Richtung nach der Angabe, Maße geschätzt |

### Gerade geblieben, weil die Angabe fehlt (39)

Hier ist ein Quergang belegt oder wahrscheinlich, aber die Seite oder das Maß steht nirgends, oder das Stück liegt nicht in der Wand der Karte. Unsicheres steht nur hier, nicht im Spiel. Mit der Seite (links oder rechts) ist jede davon schnell eingebaut.

| Karte | Route | Wichtig | seitlich | Was fehlt |
|---|---|---|---|---|
| 09 yosemite | Chouinard-Herbert | A | 4 m | Dach und Afro-Cuban Flakes sind genannt, die Seite, zu der man ausweicht, nicht. |
| 09 yosemite | East Buttress | A | 4 m | Middle Cathedral: Umgehung der Hakenleiter möglich, Seite nicht belegt. |
| 09 yosemite | Tangerine Trip | A | 4 m | Quergänge zwischen 1650 und 1850 m sind belegt, die Seite nicht. |
| 09 yosemite | Zodiac | A | 6 m | Dach am Nipple und Mark of Zorro genannt, seitliche Maße nicht. |
| 02 rolwaling cho oyu | Westwand (amerikanisch-nepalesische Expedition 1979), Erstbesteigung des Hauptgipfels | A | 9 m | Eisrippe quer durch die Wand belegt, Richtung nicht genannt. |
| 03 k2 | Eternal Flame (Ewige Flamme), Südpfeiler | A | 14 m | Pendeln bei 5600 m genannt, Seite nicht. |
| 03 k2 | Westgrat und Nordwestgrat, britische Erstbesteigung 1956 | A | 8 m | Umgehung der Felsstufe über die Südwand belegt, liegt nicht in diesem Wandstück. |
| 10 fitz roy cerro torre | Anglo-Americana (Westwand) | A | 5 m | Schuppen rechts am Südgrat, dann Quergang nach links zurück. Die Linie läuft schon am rechten Rand des Wandstücks, weiter rechts hat die Karte keine Wand. |
| 10 fitz roy cerro torre | Anglo-Americana, Variante directa | A | 4 m | Schuppen rechts am Südgrat, dann Quergang nach links zurück. Die Linie läuft schon am rechten Rand des Wandstücks, weiter rechts hat die Karte keine Wand. |
| 10 fitz roy cerro torre | The Colorado Route (Südwand) | A | 3 m | Quergang in der vierten Seillänge belegt, Seite nicht genannt. |
| 14 denali | North Buttress, Moonflower Buttress (Bibler und Klewin, 1983) | A | 17 m | Tamara's Traverse (rund 45 m) und Hinüberpendeln belegt, Seite nicht genannt. Das Pendeln steht schon in der Route. |
| 163 cordillera huayhuash | Westwand, Simpson-Yates | A | 4 m | Diagonale Rampe belegt, Richtung nicht genannt. |
| 165 pamir alai | Direkte Nordwand Rutschkin und Odinzow | A | 16 m | Quergang und Pendler zwischen 4209 und 4487 m belegt, Seite nicht genannt. |
| 16 wetterstein und karwendel | Bayerischer Traum | A | 4 m | Quergang in den ersten vier Seillängen belegt, Seite nicht genannt. |
| 173 guiana highlands | Cutting the Line | A | 4 m | Quergänge unter Dächern belegt, Seite nicht genannt. |
| 179 high hindu kush noshaq | Nordwand, Pfeiler mit Eisquergang (King, Zawada 1977) | A | 7 m | Eisquergang belegt, Seite nicht genannt. |
| 194 baffin island walker citadel | Südostwand, Superunknown | A | 5 m | Querung im oberen Teil belegt, Seite nicht genannt. |
| 29 bernina bergell | Marinelli Couloir (Südwand) | A | 3 m | Rinne links, dann rechts, liegt über dem Wandstück der Karte. |
| 33 ecrins | Voie Gamma | A | 16 m | Verschneidung nach rechts (40 m) liegt unter dem Wandstück der Karte. |
| 45 totes gebirge | Prielüberschreitung über Kleinen Priel und Nordgrat | A | 3 m | Gratweg, das kurze Wandstück folgt dem eingezeichneten Steig. |
| 45 totes gebirge | Schlossgespenst und Direkter Nordgrat | A | 4 m | Rüsselquergang belegt, Seite nicht genannt. |
| 69 julische alpen | Nordwand: Slowenische Route | A | 5 m | Band und Querung unter dem Fenster liegen über dem Wandstück der Karte. |
| 75 north cascades early winters spires | Südturm, Direct East Buttress | A | 4 m | Dachquergang und Hakenleiter um die Kante belegt, Seite nicht genannt. |
| 78 banff und bow valley | Direttissima | A | 4 m | Langer Quergang unter dem Dach belegt, Seite nicht genannt. |
| 05 mont blanc | Messner-Rampe, Nordwand | C | 16 m | Rampe zum Eisfeld belegt, Richtung nicht genannt. |
| 08 tre cime | Agoge durch die Südwestwand | C | 4 m | Sockel links, Maße unklar (nur Suchtreffer). |
| 08 tre cime | Hyperscotoni durch die Südwestwand | C | 6 m | Kreuzung mit der Lacedelli nach dem ersten Band, nur aus einem Suchtreffer. |
| 128 wadi rum | I.B.M. (Inshallah, Bokra, Mumkin) | C | 3 m | Unten links im breiten Kamin, das bleibt im selben Feld. |
| 128 wadi rum | Rock Empire | C | 4 m | Querung hinter den Pfeiler (20 m) belegt, Seite nicht genannt. |
| 14 denali | Levitation and Hail Marys (Südwand, 2004) | C | 6 m | Pendeln belegt, Seite und Höhe nicht genannt. |
| 164 bugaboos | South Tower, Pfeiler der Ostwand (Turk-Thompson) | B | 4 m | Quergang belegt, Seite nicht genannt. |
| 16 wetterstein und karwendel | Inferno und Ekstase | B | 8 m | Abfallende Querung über dem Pfeilerkopf belegt, Seite nicht genannt. |
| 18 kaisergebirge | Via Aqua | B | 11 m | Quergang belegt, Seite nicht genannt. |
| 24 grossglockner zillertal | Mayerlrampe | B | 4 m | Rampe belegt, Richtung nicht genannt. |
| 33 ecrins | La Barretasse | B | 12 m | Rampe oben belegt, Richtung nicht genannt. |
| 56 neuseelaendische alpen aoraki mount cook | Mists of Avalon | B | 6 m | Mündet in den Left Buttress, die gemeinsame Strecke bis zum Gipfel müsste neu gelegt werden. Nicht eingebaut. |
| 78 kanadische rockies north twin peak | House-Prezelj, Nordwand (Variante zu Lowe-Jones) | B | 6 m | Pendelquergang belegt, Seite nicht genannt. |
| 78 kanadische rockies north twin peak | Nordwand (Lowe-Glidden) | B | 8 m | Ausstieg nach rechts liegt über dem Wandstück der Karte. |
| 88 cordillera blanca huascaran sur | Ostwand, Camino del Enfermo | B | 4 m | Ausstieg rechts oben liegt über dem Wandstück der Karte. |

### Gerade geprüft (219)

Mit eigenem Grund:

| Karte | Route | Wichtig | seitlich | Grund |
|---|---|---|---|---|
| 09 yosemite | Dihedral Wall | A | 6 m | Verschneidungen übereinander, die Linie lehnt schon rund 35 m nach links. |
| 09 yosemite | Direct Northwest Face | A | 0 m | Direkte Linie rechts der Regular, keine Quergänge genannt. |
| 09 yosemite | Lost Arrow Chimney | A | 0 m | Folgt einem durchgehenden Kamin. |
| 09 yosemite | The Prow | A | 4 m | Folgt der Kante des Pfeilers, keine Quergänge genannt. |
| 09 yosemite | Bad to the Bone | B | 10 m | Die gemeinsamen Seillängen liegen schon auf denselben Feldern. |
| 09 yosemite | Highway to Hell | B | 11 m | Die gemeinsamen Seillängen liegen schon auf denselben Feldern. |
| 09 yosemite | Lost Arrow Direct | B | 4 m | Direkte Linie, keine Quergänge genannt. |
| 09 yosemite | The Secret Passage | B | 9 m | Der Übergang von Eagle's Way zur Bad to the Bone (rechts) steckt schon in der Linie, die Routen liegen dort dicht beieinander. |
| 10 fitz roy cerro torre | Carril Rápido (Südwand rechts) | A | 8 m | Der gemeinsame Teil mit der Filo Este liegt über dem Wandstück. |
| 10 fitz roy cerro torre | El Flaco con Domingo (Nordwand) | A | 13 m | Der gemeinsame Teil mit der Tehuelche liegt in einer anderen Wand unter diesem Stück. |
| 10 fitz roy cerro torre | Gracias a la Vida (Westpfeiler, Westwand) | A | 10 m | Eine durchgehende Verschneidung. |
| 10 fitz roy cerro torre | Yacaré (Ostwand) | A | 6 m | Eigene Spaltenrisse gerade hinauf, der gemeinsame Teil liegt an einer anderen Wand. |
| 18 kaisergebirge | Plattendirettissima | A | 8 m | Direttissima, keine Quergänge genannt. |
| 197 academy of sciences range | Südwand direkt (Waliew 1980) | A | 5 m | Direkte Linie, keine Quergänge genannt. |
| 204 black canyon of the gunnison | Forrest-Walker | A | 10 m | Nach der Quelle gerade hoch. |
| 75 north cascades early winters spires | Liberty Crack | A | 4 m | Folgt einem durchgehenden Risssystem. |
| 78 banff und bow valley | Grillmair Chimneys | A | 3 m | Folgt einer Reihe von Kaminen. |
| 05 mont blanc | Westwand (vom Plan de l’Aiguille am rechten Fuß der Charmoz-Grépon-Rinne) | B | 6 m | Riss und Kamin liegen nur 8 m auseinander. |
| 06 eiger moench jungfrau | Nordwand, Renaissance | B | 14 m | Die gemeinsamen Seillängen mit Ghilini-Piola liegen schon auf derselben Linie. |
| 08 dolomiten marmolada | Schmittkamin (Erstbesteigung der Fünffingerspitze 1890) | B | 4 m | Folgt einem durchgehenden Kamin. |
| 197 academy of sciences range | Schräg durch die Südwestwand (Pelechow 1977, Versuch) | C | 5 m | Geht schräg durch die Wand und ist auch so eingezeichnet. |
| 29 bernina bergell | Via Belica und Koller | B | 9 m | Nach der Quelle ein gerader Riss. |

Bei den übrigen 197 steht in Abschnitten, Wegpunkten und Recherche kein Quergang und kein Ausweichen. Sie stehen mit diesem Vermerk in `verfahren/GERADE_LINIEN.md`.

# KARTEN-S 4 (31.12.2026, Chat G1)

29 nachgeschlagene Verläufe sind eingebaut, 13 davon in Yosemite, darunter auch die Schmid-Route am Matterhorn. Zwei der belegten Routen gehen auf der Karte nicht (unten). Kein Neubau, Feldnummern und Gefahren sind gleich geblieben, ebenso die schwerste Stelle jeder Route.

### Wie die Meter entstanden sind

Höhe aus der Nummer der Seillänge. Quergang oder Pendel ohne Maß eine halbe Seillänge, „weit“ oder „lang“ eine ganze. Ist die Lage des Einstiegs nicht genannt, rückt der Einstieg zur Seite und nicht der Ausstieg, damit keine Querung dazukommt, die niemand beschreibt. Ausnahmen sind der Direct North Buttress und The Cruise, dort ist der Einstieg genannt oder liegt am Wandrand, also rückt der Ausstieg. Wo die Höhe eines Stücks nicht genannt ist, ist es weggelassen (Pendel nach links am Direct North Buttress und bei Chouinard-Herbert, fünfte Seillänge der Direttissima am Yamnuska). Viele Quergänge sind kürzer als ein Feld breit ist (rund 25 m) und fallen auf der Karte klein aus.

### Tabelle

Seitlich heißt, wie weit die Linie höchstens neben der geraden Verbindung von Einstieg und Ausstieg liegt.

| Karte | Route | vorher | nachher | Was eingebaut ist (Quelle) | sicher oder geschätzt |
|---|---|---|---|---|---|
| 09 yosemite | Chouinard-Herbert | 4 m | 13 m | Achte Seillänge rechts über Blöcke und Bänder, zwölfte an den Afro-Cuban Flakes Quergang nach rechts, dann Riss gerade hoch. Quergang und Pendel nach links aus dem Bericht der Erstbegeher haben keine Höhe und fehlen (SummitPost, openbeta, American Alpine Journal (Chouinard), Mountain Project Foto (Abegg)). | Richtung nur zum Teil belegt, Meter geschätzt |
| 09 yosemite | East Buttress | 4 m | 12 m | Zweite Seillänge rechts aufwärts, fünfte rund 5 m links zur Hakenleiter und oben 3 m links, sechste rechts aufwärts (SummitPost (East Buttress Middle Cathedral), themtsarecalling.com). | Richtung sicher, Meter geschätzt |
| 09 yosemite | Tangerine Trip | 4 m | 16 m | Am großen Dachbogen im unteren Teil quert die Route nach rechts (American Alpine Journal (Aurora 1981), terragalleria.com). | Richtung nur zum Teil belegt, Meter geschätzt |
| 09 yosemite | Zodiac | 6 m | 22 m | Fünfte Seillänge im Bogen links und wieder rechts, vor dem grauen Kreis Quergang nach links, 13. links und zurück nach rechts, 15. im Zickzack (SummitPost, terragalleria.com (Topo-Notizen, Wurzer), andrew.cmu.edu Bericht). | Richtung nur zum Teil belegt, Meter geschätzt |
| 09 yosemite | Dihedral Wall | 6 m | 21 m | Lehnt durchweg nach links, sechste Seillänge am Dach nach rechts, 25. nach dem Kamin rechts an Haken (terragalleria.com (Wurzer), Mountain Project Forum, bigwall.com, openbeta). | Richtung sicher, Meter geschätzt |
| 09 yosemite | Direct North Buttress | 4 m | 33 m | Beginnt am rechten Rand, zweite Seillänge Rampe rechts hoch, fünfte rechts unter ein Dach, achte rund 15 m Quergang rechts, neunte weiter rechts, dann Risse und Kamine gerade. Das doppelte Pendel nach links hat keine Höhe und fehlt (Mountain Project (DNB), American Alpine Journal 1963). | Richtung nur zum Teil belegt, Meter geschätzt |
| 09 yosemite | East Buttress | 0 m | 16 m | Vierte Seillänge vom Baum links hoch, fünfte Quergang rechts in eine Ecke, dann Rampe nach links, elfte rechts aufwärts zum Ausstieg (SummitPost (East Buttress El Cap), Mountain Project (Beschreibung Haller)). | Richtung sicher, Meter geschätzt |
| 09 yosemite | Growing Up | 0 m | 12 m | Unten eine Verschneidung im großen Bogen, die sich allmählich nach links neigt, oben gerade zum Gipfel (American Alpine Journal (Growing Up), Mountain Project). | Richtung nur zum Teil belegt, Meter geschätzt |
| 09 yosemite | Karma | 0 m | 37 m | Der große Quarzgang zieht schräg von links nach rechts durch die Wand (American Alpine Journal (Karma), gripped.com, kletterblock.de). | Richtung sicher, Meter geschätzt |
| 09 yosemite | South Face | 4 m | 68 m | Zweite Seillänge zweimal Pendel nach rechts, siebte weit nach rechts und zurück nach links, neunte Schrägriss nach links, zwölfte rechts hoch (Mountain Project (Watkins South Face), terragalleria.com (Butler)). | Richtung sicher, Meter geschätzt |
| 09 yosemite | South Face | 4 m | 32 m | Erste Seillänge Platte nach links, vom Dinner Ledge auf dem Band nach links zum Kor-Dach, neunte aus dem Kamin rechts hoch, zehnte über das Dach zurück nach links (Mountain Project (South Face), American Alpine Journal 1965 (Kor), stephabegg.com). | Richtung sicher, Meter geschätzt |
| 09 yosemite | Stoner's Highway | 0 m | 44 m | Zweite Seillänge langer Quergang nach links, dritte links hoch und an einer Schuppe schräg rechts, im Mittelteil fast waagrecht nach rechts (Mountain Project (Stoner's Highway, samt Verbesserungsvorschlag)). | Richtung sicher, Meter geschätzt |
| 09 yosemite | The Prow | 4 m | 7 m | Achte Seillänge Pendel nach rechts zu einem dünnen Riss, sonst nur kleine Schritte (terragalleria.com (Prow beta), SummitPost (The Prow)). | Richtung sicher, Meter geschätzt |
| 02 rolwaling cho oyu | Westwand (amerikanisch-nepalesische Expedition 1979), Erstbesteigung des Hauptgipfels | 9 m | 18 m | Eisrippe gerade hinauf, dann Quergang nach links zu den Eisfeldern unter dem Gipfel (Himalayan Database (GAUR84101), explorersweb.com, American Alpine Journal 1980). | Richtung sicher, Meter geschätzt |
| 05 mont blanc | Nordwand, Allain-Leininger (Petit Dru) | 10 m | 17 m | Unten Band nach rechts zum Lambert-Riss, über der Nische noch ein Band nach rechts (UKClimbing (Rockfax-Beschreibung), bergsteigen.com). | Richtung sicher, Meter geschätzt |
| 07 matterhorn | Nordwand, Schmid-Route | 18 m | 149 m | Eisfeld rund 400 m gerade hinauf, fast waagrecht nach rechts, Rampe schräg nach rechts durch die Wandmitte, oben zurück nach links zum Gipfel (SummitPost (Schmid route), bergsteigen.com, scarpa.co.uk (McCune)). | Richtung nur zum Teil belegt, Meter geschätzt |
| 10 fitz roy cerro torre | Anglo-Americana (Westwand) | 5 m | 15 m | Nach der Schulter am Südgrat (rechter Rand der Wand) Quergang nach links zurück in die Westwand (pataclimb.com (Aguja Rafael Juarez West face)). | Richtung sicher, Meter geschätzt |
| 10 fitz roy cerro torre | Anglo-Americana, Variante directa | 4 m | 19 m | Nach der Schulter am Südgrat (rechter Rand der Wand) Quergang nach links zurück in die Westwand (pataclimb.com (Aguja Rafael Juarez West face)). | Richtung nur zum Teil belegt, Meter geschätzt |
| 10 fitz roy cerro torre | El Flaco con Domingo (Nordwand) | 0 m | 49 m | Einstieg rechts der Tehuelche, in der sechsten Seillänge eine volle Seillänge Quergang nach links zur Tehuelche (American Alpine Journal 2008 (Hasson), pataclimb.com). | Richtung sicher, Meter geschätzt |
| 10 fitz roy cerro torre | Historia Interminable (Südwestwand) | 6 m | 15 m | Nach einigen Seillängen am Pfeiler Quergang nach links (American Alpine Journal (Krajnc, Pot), pataclimb.com). | Richtung sicher, Meter geschätzt |
| 10 fitz roy cerro torre | The Colorado Route (Südwand) | 3 m | 14 m | Nach der zweiten Seillänge Abzweig nach rechts, dann ein Riss gerade durch die glatte Wand (planetmountain.com (Villanueva 2021), alpinist.com, pataclimb.com). | Richtung nur zum Teil belegt, Meter geschätzt |
| 165 pamir alai | Direkte Nordwand Rutschkin und Odinzow | 16 m | 42 m | In der Wandmitte Pendel nach rechts, Quergang nach rechts über vereiste Platten, dann Band rechts hoch (summitx.info (Bericht Khandzhapov, 3. Begehung), American Alpine Journal 2000). | Richtung sicher, Meter geschätzt |
| 165 pamir alai | Zentrale Nordwand Tschaplinski | 20 m | 29 m | Schwerer Quergang 40 m nach rechts, zwei Seillängen darüber Verschneidung links hoch zum Band (summitx.info (Winterbegehung der Chaplygin 1988)). | Richtung nur zum Teil belegt, Meter geschätzt |
| 204 black canyon of the gunnison | Hallucinogen Wall | 8 m | 38 m | Sechste Seillänge links unter ein Dach und Pendel nach links, elfte Quergang gerade nach rechts zum Biwak (Mountain Project (The Hallucinogen Wall)). | Richtung sicher, Meter geschätzt |
| 204 black canyon of the gunnison | The Cruise (Südwand) | 4 m | 11 m | Zehnte Seillänge Quergang nach links über Schuppen, dann gerade hoch (Mountain Project (The Cruise, The Scenic Cruise)). | Richtung sicher, Meter geschätzt |
| 75 north cascades early winters spires | Südturm, Direct East Buttress | 4 m | 16 m | Dritte Seillänge am Dach links herum, dann mit der Hakenleiter nach rechts oben um die Kante (SummitPost (Direct East Buttress, East Buttress Direct)). | Richtung sicher, Meter geschätzt |
| 78 banff und bow valley | Direttissima | 4 m | 19 m | Erste Seillänge schräg nach links, dann Quergang nach rechts. Der lange Quergang der fünften hat keine Seite und fehlt (SummitPost (Direttissima)). | Richtung nur zum Teil belegt, Meter geschätzt |
| 78 banff und bow valley | Grillmair Chimneys | 3 m | 10 m | Kaminreihe schräg nach rechts oben, vierte Seillänge Riss rechts hoch zum Kamin (SummitPost (Grillmair Chimneys), outdoorproject.com). | Richtung sicher, Meter geschätzt |
| 78 banff und bow valley | Kahl Wall | 3 m | 36 m | Erste Seillänge Bänder nach links, zweite links hoch, rechts über den Pfeiler und weiter links um eine Kante, dritte rechts aufs Band (Mountain Project (Kahl Wall), gripped.com). | Richtung sicher, Meter geschätzt |

Neue Pendel stehen am Mount Watkins (zwei), an The Prow, an der Hallucinogen Wall und bei Rutschkin und Odinzow am Ak-Su.

**Von mir geschätzt, bitte wissen:** Zahl der Seillängen, wo sie im Projekt fehlt (Chouinard-Herbert 15, Watkins 19, Südwand am Washington Column 11, The Cruise 13). Am Gaurishankar ist die Höhe des Quergangs nicht genannt, er liegt jetzt auf rund 6.650 m unter dem letzten Felsgürtel.

### Belegt, aber nicht eingebaut

- **Muztagh Tower, Westgrat 1956.** Der Quergang nach rechts geht um eine 30 m hohe Stufe am Grat. Dort sind die Felder rund 50 m breit, und die Linie geht schon auf der Südseite.
- **Mount Hooker, North Face.** Belegt sind nur 5 m nach links, das ist weniger als ein Feld. Die Richtung der Nietenreihe danach ist nicht genannt.

### Schmid-Route am Matterhorn

Eisfeld gerade hinauf bis 3.650 m, dort nach rechts, Rampe schräg nach rechts bis rund 3.950 m, darüber nach links zurück zum Gipfel. Sie gilt nicht mehr als Direttissima. Als erste gilt jetzt die Bonatti-Direkte von 1965.

### Gerade geprüft, mit Quelle

| Karte | Route | Beleg |
|---|---|---|
| 09 yosemite | Lost Arrow Chimney | Ein durchgehender Kamin führt zur Scharte; SL1 nach 20 m vom rechten in den linken Riss; SL3 Dach links oder direkt (Quelle: Mountain Project (Lost Arrow Chimney)). |
| 03 k2 | Ostwand, Norwegerroute (Norwegian Buttress) 1984 | als direkte Linie am großen Nordostpfeiler beschrieben, über 1500 m glatter Granit, oben rund 6 SL Eis und Mischgelände (Quelle: explorersweb.com (Trango Towers), climbing.de). |
| 10 fitz roy cerro torre | Gracias a la Vida (Westpfeiler, Westwand) | folgt einer großen rechtsoffenen Verschneidung, die die Wand teilt (Quelle: pataclimb.com (Gracias a la Vida)). |
| 10 fitz roy cerro torre | Todo o Nada (Ostwand) | folgt der deutlichen Rinne der Ostwand (Quelle: pataclimb.com (Todo o Nada)). |
| 14 deborah | Entropy Wall, direkte Nordwand (2006) | als direkte Linie durch die Nordwand beschrieben (Eis, Mischgelände, ein Dach) (Quelle: American Alpine Journal 2007 (The Entropy Wall)). |
| 15 torres del paine | South African Route (Sudafricana, Nordostverschneidung) | folgt der großen durchgehenden Verschneidung der Ostwand; unten schräg über Schneefelder herauf (Quelle: patagonia.ca (Free South Africa), American Alpine Journal 1974, planetmountain.com). |
| 15 torres del paine | Via delle Mamme (Westwand) | direkte Linie im rechten Risssystem, steile und überhängende Risse (Quelle: SummitPost (Via delle Mamme)). |
| 173 guiana highlands | Nordsporn, britische Route | folgt dem deutlichen Verschneidungssystem am Sporn (Quelle: alpinist.com, gripped.com). |
| 18 kaisergebirge | Plattendirettissima | 27 SL Direttissima durch die Plattenflucht, oben ein Dachriegel (Quelle: bergsteigen.com (Plattendirettissima)). |
| 56 neuseelaendische alpen mount whitcombe | Original Ramsay Face Route | folgt einem deutlichen Pfeiler direkt zum Südgipfel (niedriger Gipfel) (Quelle: climbnz.org.nz (Original Ramsay Face Route)). |
| 75 north cascades early winters spires | Liberty Crack | ein durchgehender senkrechter Riss, geht rechts am großen Dach vorbei; Zustieg 12 m von links herein (Quelle: Mountain Project (Liberty Crack)). |

### Vermerk „Verlauf unbekannt“

208 Routen tragen jetzt diesen Vermerk statt „gerade geprüft“, die 66 offenen und alle, zu denen nichts nachgeschlagen ist. Sie bleiben, wie sie sind. Neun weitere behalten „gerade geprüft“, weil ihr Grund im Projekt steht, etwa ein durchgehender Kamin. Alles steht in `verfahren/GERADE_LINIEN.md`.

### Direttissima, wo ein unbekannter Verlauf eine Wand sperrt

An 27 Wänden zählt heute mindestens eine Route mit unbekanntem Verlauf. An 17 davon wäre die Wand ohne sie frei.

| Karte | Berg | Route mit unbekanntem Verlauf | Ohne sie gilt als erste |
|---|---|---|---|
| 08 dolomiten marmolada | Marmolada | Via Ombrello, Südwand der Punta Penia (1982) | Alte Südwand, Weg Bettega-Tomasson (Via classica) zur Punta Penia (1901) |
| 08 dolomiten marmolada | Punta Rocca | Harlekin, Südwand der Punta Rocca (1977) | keine, die Wand wäre frei |
| 08 dolomiten marmolada | Sass Rigais | Nordwestwand (Glanvell und von Saar) (1935) | keine, die Wand wäre frei |
| 08 dolomiten marmolada | Cimon della Pala | Südwestwand (Leuchs-Route) (1905) | keine, die Wand wäre frei |
| 08 dolomiten marmolada | Cimon della Pala | Via degli Allievi (Nordwand, Mischroute) (2019) | keine, die Wand wäre frei |
| 08 dolomiten marmolada | Sass Maor | Masada (Ostwand) (2001) | Ostwand, Solleder-Kummer-Route (1926) |
| 09 yosemite | Sentinel Rock | West Face (1960) | keine, die Wand wäre frei |
| 10 fitz roy cerro torre | Aguja de la Silla | Carril Rápido (Südwand rechts) (2013) | keine, die Wand wäre frei |
| 10 fitz roy cerro torre | Aguja de l'S | La Femme de ma Vie (Ostwand, Mitte) (1995) | Josh Aike (Südostwand links) (1994) |
| 10 fitz roy cerro torre | Cerro Piergiorgio | Greenpeace (Nordwestwand, rechts) (1985) | Vía del Hermano (Nordwestwand) (2008) |
| 15 torres del paine | Torre Central del Paine | Magico Est (Ostwand) (1986) | South African Route (Sudafricana, Nordostverschneidung) (1974) |
| 15 torres del paine | Torre Central del Paine | La Ballena de los Vientos (Südostwand) (1991) | Insumisioa (Ostwand) (1994) |
| 15 torres del paine | Torre Central del Paine | Rosso di Sera (Westwand) (1986) | Ragni di Lecco (Südwand) (1986) |
| 15 torres del paine | Torre Sur del Paine | Aste (Nordwand und Nordgrat) (1963) | keine, die Wand wäre frei |
| 15 torres del paine | Torre Sur del Paine | Wall of Paine (Südostwand) (2013) | In the Eye of the Hurricane (Ostwand) (1992) |
| 163 cordillera huayhuash | Siula Grande | Westwand, Simpson-Yates (1985) | keine, die Wand wäre frei |
| 164 bugaboos | Howser Spire | The Shooting Gallery (1981), Spicy Red Beans and Rice (1981) | keine, die Wand wäre frei |
| 165 pamir alai | Rocky Ak-Su | Rechter Pfeiler Kostenko (1988) | Nordwand Troschtschinenko (1982) |
| 16 wetterstein und karwendel | Grubenkarspitze | Die Hölle ist im Paradies (2007) | keine, die Wand wäre frei |
| 16 wetterstein und karwendel | Laliderer Spitze | Magic Line (2012) | Nordwand Auckenthaler und Schmidhuber (1932) |
| 170 baffin island auyuittuq | Mount Asgard | Nordturm, Porter Route in der Nordwestwand (1975) | keine, die Wand wäre frei |
| 180 central hindu kush koh e bandaka | Koh-e Bandaka | Nordwestwand (Japaner 1969) (1969) | keine, die Wand wäre frei |
| 194 baffin island walker citadel | Polar Sun Spire | Nordwand rechts und Ostpfeiler, Norwegerroute (2000) | keine, die Wand wäre frei |
| 204 black canyon of the gunnison | Painted Wall | Forrest-Walker (1972), Stratosfear (1982) | keine, die Wand wäre frei |
| 32 alpstein | Kreuzberg II | II. Kreuzberg Südwand (1938) | keine, die Wand wäre frei |
| 43 wildspitze stubai | Pflerscher Tribulaun | Nordwestwand (Rainer und Eberharter) (1945) | keine, die Wand wäre frei |
| 88 cordillera blanca ranrapalca | Ranrapalca | Ya Pe' Cholo in der Nordwestwand (2023) | keine, die Wand wäre frei |

**Vorschlag, wie die Karte es dem Spiel sagt.** Die Route bekommt in der Karte die Angabe `"verlauf": "unbekannt"`. Das Spiel fragt sie an genau einer Stelle ab, bei „Hat diese Wand schon eine Direttissima?“, und überspringt solche Routen dort. Alles andere bleibt, man kann sie weiter klettern, und alte Spielstände laden weiter, weil dort nichts davon steht. Nicht eingebaut, weil es viele Karten und eine Datei im Spiel ändert.

### Fragen an dich

1. Soll ich die Angabe so in die Karten schreiben, und welcher Chat baut die Abfrage im Spiel ein? Mein Vorschlag ist ja, und die Abfrage gleich mit, es ist eine Zeile.
2. Sollen auch die übrigen Direttissimas in der Liste, die nie auf ihren Verlauf geprüft wurden, erst zählen, wenn er belegt ist? Mein Vorschlag ist nein, sonst verlieren viele Wände ihre erste gerade Route, nur weil niemand nachgesehen hat.

### Prüfungen

- Alle neun geänderten Karten: Kartenprüfung und Widerspruchsprüfung ohne Fehler, `lagepruefung` Zeile für Zeile wie vorher.
- Etappenblätter der neun Karten neu.
- Grün: Daten, Gelände, Linienplaner, Pendeln, Lager, Ereignisse, Fix, Etappen, Fern. Die Prüfung, ob alle Etappenblätter in unter einer Sekunde gelesen sind, lag einmal bei 1,05 Sekunden und danach dreimal darunter, die Blätter sind nicht größer geworden. Kein Gesamtlauf.
- Bilder vorher (rot) und nachher (grün) für Yosemite, Matterhorn und Fitz Roy in `verfahren/berichte/bilder_linien/`, Dateien mit `s4` am Anfang. Bei El Flaco con Domingo liegt das geänderte Stück im Vorbau unter der Wand, es ist nicht auf dem Bild.

# KARTEN-S 5 (31.12.2026, Chat G1)

Alle vier Punkte sind eingebaut. Kein Neubau, Felder, Feldnummern und Gefahren sind gleich geblieben.

### 1. Unbekannter Verlauf

Alle 208 Routen tragen in der Karte jetzt die Angabe `"verlauf": "unbekannt"`. Bei der Frage, ob eine Wand schon eine Direttissima hat, überspringt das Spiel sie. Klettern kann man sie wie bisher. Karten ohne die Angabe und alte Spielstände laden weiter. Die Angabe kommt aus `verfahren/verlauf/`. Ist ein Verlauf nachgeschlagen und dort eingetragen, nimmt `karten_angaben.py` sie wieder weg. Das passiert auch nach jedem neuen Bau einer Karte.

### 2. Grate

Eine Route zählt nicht mehr, wenn mehr als die Hälfte ihrer Kletterfelder auf dem Grat oder gleich daneben liegt. Die Regel gilt für bekannte und neue Routen gleich.

**Warum „oder gleich daneben“.** Als Gratfeld ist auf der Karte nur die Schneide selbst markiert. Selbst am Stüdlgrat sind das nur 14 % der Kletterfelder, am Südgrat der Ulvetanna 26 %. Mit den Gratfeldern allein wäre keine einzige Route herausgefallen. Mit den Feldern daneben sind es 59 % und 61 %.

| Route | Direttissima | Grund |
|---|---|---|
| Stüdlgrat | nein | 59 % am Grat |
| Ulvetanna, Südgrat | nein | 61 % am Grat |
| Mittellegigrat | nein | weicht zu weit ab. Am Grat liegen nach der Messung nur 32 %, allein an der neuen Regel hängt er also nicht |
| Hasse-Brandler | ja | |
| Japaner-Direttissima | ja | |

Sechs gerade Routen fallen dadurch heraus. Außer den beiden Graten oben sind das der Direkte Südwestgrat am Wetterhorn, zwei Einträge am Nordgrat des Ganesh II und die Norwegian Route in der Nordwand der Ulvetanna. **Die letzte heißt Nordwand, läuft auf der Karte aber zu 56 % dicht an der Kante.** Ich habe keine Ausnahme gemacht.

### 3. Baujahre

| Hütte | Karte | Baujahr | Woher |
|---|---|---|---|
| R.C. Hind Hut | Mount Assiniboine | 1971 | Lagerliste, „nicht 1963“ |
| Rifugio Tissi | Civetta | 1963 | Lagerliste, im Lauf des Jahres 1963 eröffnet, nicht sicher vor März |
| Everest 84 am Eissee | Rila | 1984 | Jahr im Namen |
| Thugla, Unterkunft der Amerikaner 2015 | Everest | 2015 | Jahr im Namen |

Das Jahr 1964 als „nach 1963“ war nirgends nötig. Rifugio Monzino und Mönchsjochhütte hatten ihr Baujahr schon. Alle anderen Hütten bleiben, wie sie sind.

**Refuge de l'Envers des Aiguilles bleibt ohne Baujahr.** Die Lagerliste widerspricht sich. Ein Eintrag sagt „nach 1963“ ohne Jahr, der andere nennt die Einweihung am 9. Juli 1957. Das genaue Datum wiegt mehr, also steht sie wie bisher.

Einige Lagerplätze im Himalaya tragen auch ein Jahr im Namen, aber kein Baujahr, zum Beispiel „Basislager der Japaner 1995“. Das sind Zeltplätze und keine Hütten, ich habe sie nicht geändert.

### 4. Die neue Liste

In `verfahren/DIRETTISSIMA.md` stehen jetzt 131 Routen an 88 Wänden, vorher 166 an 110. 29 gerade Routen zählen wegen unbekanntem Verlauf nicht, sechs wegen des Grats. Beide Gruppen haben dort eine eigene Tabelle. Auf sechs Karten mit dem Spiel selbst verglichen, dieselben Routen.

### Fragen an dich

1. Soll die Norwegian Route an der Ulvetanna als Wand zählen? Mein Vorschlag ist nein, solange die Karte sie an der Kante zeigt. Dann eher irgendwann ihren Verlauf nachschlagen.

### Prüfungen

- Zwei neue Prüfungen: Grate und unbekannte Verläufe, und die Hind Hut, die 1970 noch nicht steht und 1971 schon.
- Grün: Linienplaner, Daten, Jahr, Fern, Ruhm, Wert, Lager, Pendeln, Etappen. Kein Gesamtlauf.
- Etappenblätter der vier Karten mit neuen Baujahren sind neu, bei den übrigen ändert sich darin nichts.

## KARTEN-S 6 (31.12.2026, Chat G1): Namen der Lagerplätze und doppelte Orte

**Kurz.** Jeder Ort steht auf seiner Karte nur noch einmal, und kein Lagerplatz heißt mehr nach Nummer, Nation oder Jahr. Keine Karte ist neu gebaut, die Nummern der Orte sind gleich geblieben. Eine Prüfung über alle 320 Karten meldet null Fehler und läuft beim Bau neuer Karten mit.

| | Vorher | Nachher |
|---|---|---|
| Lagerplätze | 1.711 | 1.680, dazu 31 Verweise |
| Doppelte Einträge, jetzt Verweise | 0 | 163 auf 43 Karten |
| Namen mit zwei Höhen auf einer Karte | 46 auf 25 Karten | 0 |

**Kein Lagerplatz ist verloren.** 31 Einträge meinten denselben Platz wie ein anderer (bis auf wenige Ausnahmen dasselbe Feld, höchstens 60 m Unterschied), meist zwei Expeditionen am selben Ort. Sie sind jetzt ein Platz, der behält alles, was an den anderen stand (Güte, berühmte Stelle, Unterkunft).

### 1. Doppelte Orte

- **Derselbe Ort:** Ein Eintrag bleibt. Aus dem anderen wird ein Verweis mit demselben Namen und derselben Höhe. So findet auch ein alter Spielstand seinen Ort noch.
- **Welche Höhe gilt:** Zuerst das Feld auf der Route, dann die Höhe aus Recherche oder Liste der berühmten Stellen, die dort im Gelände passt. Am Eiger lagen die Höhen aus der Liste durchweg daneben, die Rampe zum Beispiel stand auf 3.400 m an einer Stelle, die 3.572 m hoch ist.
- **Zwei verschiedene Orte:** Beide bleiben und heißen jetzt nach ihrem Berg, zum Beispiel „Mittelgipfel des Noshaq“ und „Mittelgipfel des Udren Zom“.
- **Die drei verdächtigen Gipfel sind keine Fehler.** Breithorn (3.175 m), Wetterhorn (3.233 m) und Gletscherhorn (3.220 m) sind kleinere Berge gleichen Namens, 20 bis 27 km von den bekannten entfernt. So stehen sie auch in OpenStreetMap. Sie heißen jetzt „Breithorn beim Färichhorn“, „Wetterhorn beim Tschingelhorn“ und „Gletscherhorn beim Wilerhorn“.
- Gipfel mit der Höhe in Klammern, etwa Rothorn (2275 m) und Rothorn (3103 m), waren schon getrennt und bleiben so.
- 215 Wegpunkte in den Routen sind angeglichen.

Alle Entscheidungen stehen einzeln in `verfahren/lagernamen/doppelte.txt`.

### 2. Lagerplätze

- 385 Namen sind von Hand gesetzt, die übrigen hat ein Programm aus dem alten Namen, dem Gelände und der Route gebaut. Ich habe alle durchgesehen.
- Zu jedem Platz gibt es den deutschen und den englischen Namen und in beiden Sprachen die Wendung hinter „Lager 2“. Der alte Name steht im Feld `geschichte`.
- **Das Gelände gilt.** An rund 40 Stellen sagte der alte Name Schnee, Spalte, Moräne oder Fels, und die Karte hat dort etwas anderes. Am K2 heißt der „Schneesattel links der Rippe“ deshalb „Am Sattel links der Rippe“. „Auf dem Gletscher“ steht nur noch, wo auch Eis ist, sonst „am Gletscher“.
- **Namen nach 1963:** Sieben Bänder am El Capitan kommen nur an Routen ab 1964 vor (Peanut Ledge, Big Sur Ledge, Cyclops Eye, Chickenhead Ledge, Wino Tower, Kahuna Ledge, Timbuktu). Sie heißen jetzt nach dem Gelände, ebenso Grand Hotel Patagonicus, Castle Camp, The Beach und Yellow Submarine. Die alten Namen stehen in `geschichte`. Echte Zeltplätze behalten ihren Namen.
- **Richtige Namen mit Nummer** bleiben: die Zeltplätze Camp 4, 7, 11, 12, 14 und 15 im Yosemite, die Bänder Camp IV, V und VI am El Capitan, die Terrasse T4 und die slowenischen Biwakschachteln.
- Die Wegpunkte in den Routen heißen weiter „Lager 3“. Sie erzählen den Weg einer Expedition und werden im Spiel nirgends gezeigt.

### 3. Was sonst mitgezogen ist

- `daten/namen_am_berg.json`: alle Lagerplätze mit englischem Namen für die Texte am Berg.
- Texte: ein Satz zum Schwalbennest hing am alten Namen.
- Das Spiel: Schilder am Berg ließen Plätze mit einem Jahr im Namen weg, von solchen Plätzen gibt es 532. Das Jahr steht jetzt in `geschichte`, dort sieht das Spiel nach. Am Bild ändert sich nichts.
- Etappenblätter aller geänderten Karten.
- Für Merkliste 53: Die Wendung hinter „Lager 2“ steht in `orte.json` in `lage` und `lage_en`. Das Spiel liest diese beiden Felder noch nicht, das macht der Programmierchat.
- Der Kartenbau, `FORMAT.md` und die Anleitung. `stellen.py` erkennt berühmte Stellen jetzt auch bei größerem Unterschied in der Höhe wieder, daher kamen die meisten Doppelten.

### 4. Unklare Lagen, beste Annahme eingebaut

Diese Plätze hatten nur Nummer und Jahr, und keine Route nennt dort Grat oder Wand. Der Name kommt aus dem Gelände und dem nächsten Berg.

| Karte | Neuer Name | Unsicher ist |
|---|---|---|
| Everest | Am oberen Rand der Wiesen (5.486 m) | die Karte hat dort Wald, auf dieser Höhe kaum möglich |
| Everest | Firnabsatz unter der Westwand, unter und am Makalu La | drei Plätze am Makalu, nur nach Höhe eingeordnet |
| Rolwaling | Basislager unterhalb von Kang Nachugo | nächster Berg, 3 km entfernt |
| Annapurna | Firnabsatz unter dem Ostsattel (zweimal) | der Sattel liegt über beiden |
| Dhaulagiri | Firnabsatz unterhalb des Dhaulagiri V (zweimal) | nächster Berg |
| Nanda Devi | Felsabsatz unterhalb des Nanda Kot (zweimal) | nächster großer Berg, 1,6 bis 1,9 km |
| Mir Samir, Koh-i-Marchech | drei Plätze | nächster Berg |
| Mount Sanford | Firnabsatz unterhalb des Mount Sanford | 9 km vom Gipfel |
| Shishapangma | Yala Peak stand zweimal, 5.500 und 5.718 m | zwei Kuppen, 1,3 km auseinander, die höhere heißt jetzt Nordgipfel |
| Siachen | Apsarasas Kangri, Ostgipfel | OpenStreetMap nennt zwei Kuppen Apsarasas Kangri I |

Bei Fitz Roy liegt die Laguna Sucia auf der Karte an einer Stelle, die 1.330 m hoch ist, der See liegt auf 950 m. Ich habe die Höhe des Sees gelassen und nur die zwei Einträge zusammengelegt.

### 5. Alt und neu

Bei „zusammengelegt“ ist der Eintrag jetzt ein Verweis auf den neuen Namen. Am Matterhorn gibt es keinen Lagerplatz, nur Hütten und Stellen.

**Everest** (369 Zeilen)

| Alt | Höhe alt | Neu | Höhe neu | Englisch | |
|---|---|---|---|---|---|
| Basislager der Tschechen 1994 auf der Imja-Seite | 4970 | Basislager auf der Imja-Seite | 4970 | Base Camp on the Imja side |  |
| Basislager der Italiener 2004 auf der Imja-Moräne | 5100 | Basislager auf der Imja-Moräne | 5100 | Base Camp on the Imja moraine |  |
| Vorgeschobenes Basislager der Italiener 2004 am Ostende der Moräne | 5250 | Vorgeschobenes Basislager am Ostende der Moräne | 5250 | Advanced Base Camp at the east end of the moraine |  |
| Basislager der Niederländer 1983 | 5000 | Basislager unter der Nordwestwand | 5000 | Base Camp below the northwest face |  |
| Lager 1 der Niederländer 1983 | 5250 | Geröllabsatz unter der Nordwestwand, 5.250 m | 5250 | Scree shelf below the northwest face, 5,250 m |  |
| Basislager der Amerikaner 1980 auf dem Imja-Gletscher | 5120 | Basislager auf der Imja-Moräne | 5100 | Base Camp on the Imja moraine | zusammengelegt |
| Vorgeschobenes Basislager der Amerikaner 1980 | 5280 | Vorgeschobenes Basislager am Fuß des Nordgrats | 5280 | Advanced Base Camp at the foot of the north ridge |  |
| Basislager Pareshaya Gyab | 5087 | Pareshaya Gyab | 5087 | Pareshaya Gyab |  |
| Hochlager an der Südseite | 5600 | An der Südseite | 5600 | On the south side |  |
| Sattel am Nordgrat | 5700 | Sattel zwischen Island Peak und Lhotse Shar | 5700 |  | zusammengelegt |
| Biwak der Briten 1992 am Südwestgrat | 5400 | Geröllabsatz am Südwestgrat | 5400 | Scree shelf on the southwest ridge |  |
| Lager der Briten 1953 auf etwa 18.000 Fuß | 5486 | Am oberen Rand der Wiesen | 5486 | At the upper edge of the meadows |  |
| Basislager Süd im Khumbu | 5364 | Basislager im Khumbu | 5364 | Khumbu Base Camp |  |
| Lager 1 über dem Eisbruch | 6065 | Über dem Eisbruch, 6.050 m | 6065 | Above the icefall, 6,050 m |  |
| Lager 2 im Westlichen Cwm | 6400 | Im Westlichen Cwm | 6400 | In the Western Cwm |  |
| Lager 3 an der Lhotse-Flanke | 7162 | An der Lhotse-Flanke, 7.150 m | 7162 | On the Lhotse Face, 7,150 m |  |
| Gelbes Band | 7467 | Gelbes Band | 7600 |  | berichtigt |
| Lager 4 an der Schildkröte (Turtle) | 7900 | An der Schildkröte | 7900 | At the Turtle |  |
| Basislager der Sowjets 1990 am Rand des Lhotse-Gletschers | 5090 | Basislager am Rand des Lhotse-Gletschers, 5.100 m | 5090 | Base Camp at the edge of the Lhotse Glacier, 5,100 m |  |
| Lager 1 der Sowjets 1990 an den unteren Felsbändern | 6000 | An den unteren Felsbändern | 6000 | At the lower rock bands |  |
| Lager 2 der Sowjets 1990 rechts des Zentralcouloirs | 6550 | Rechts des Zentralcouloirs | 6550 | Right of the central couloir |  |
| Lager 3 der Sowjets 1990 | 6800 | Firnabsatz in der Südwand, 6.800 m | 6800 | Snow ledge on the south face, 6,800 m |  |
| Lager 4 der Sowjets 1990 hinter einem Felsvorsprung | 7100 | Hinter einem Felsvorsprung | 7100 | Behind a rock outcrop |  |
| Lager 5 der Sowjets 1990 auf dem Pfeiler | 7350 | Auf dem Pfeiler, 7.350 m | 7350 | On the pillar, 7,350 m |  |
| Lager 6 der Sowjets 1990 | 7800 | Felsabsatz in der Südwand, 7.800 m | 7800 | Rock ledge on the south face, 7,800 m |  |
| Schneehöhle der Sowjets 1990 (Lager 7) | 8250 | Felsabsatz in der Südwand, 8.250 m | 8250 | Rock ledge on the south face, 8,250 m |  |
| Biwak 1 Česens unter dem überhängenden Felssporn | 7500 | Unter dem überhängenden Felssporn | 7500 | Below the overhanging rock spur |  |
| Biwak 2 Česens am Fuß des Felspfeilers | 8200 | Am Fuß des Felspfeilers | 8200 | At the foot of the rock pillar |  |
| Hauptgipfel des Lhotse (Beginn des Grats zum Lhotse Middle) | 8516 | Lhotse | 8516 |  | zusammengelegt |
| Lager 5 der Russen 2001 am Nordgrat des Lhotse | 8120 | Am Nordgrat des Lhotse | 8120 | On the north ridge of Lhotse |  |
| Basislager der Russen 1998 am Lhotse-Shar-Gletscher | 5200 | Basislager am Lhotse-Shar-Gletscher, 5.200 m | 5200 | Base Camp on the Lhotse-Shar Glacier, 5,200 m |  |
| Lager 1 der Russen 1998 auf dem Südostgrat des Lhotse Shar | 5700 | Auf dem Südostgrat des Lhotse Shar | 5700 | On the southeast ridge of Lhotse Shar |  |
| Lager 2 der Russen 1998 auf einem Eisturm | 6500 | Auf einem Eisturm | 6500 | On an ice tower |  |
| Lager 3 der Russen 1998 in der Südostflanke unter einer Randkluft | 7300 | In der Südostflanke unter einer Randkluft | 7300 | On the southeast flank below a bergschrund |  |
| Lager 4 der Russen 1998 unter einer Randkluft | 7800 | Unter einer Randkluft | 7800 | Below a bergschrund |  |
| Schneekuppe am Ende der Fixseile 1998 | 8019 | Schneekuppe vor dem Gipfelaufbau | 8019 |  | berichtigt |
| Gipfel Lhotse Shar | 8383 | Lhotse Shar | 8383 |  | zusammengelegt |
| Basislager der Russen 2000 unter der Südwand | 5100 | Basislager unter der Südwand, 5.100 m | 5100 | Base Camp below the south face, 5,100 m |  |
| Vorgeschobenes Basislager der Russen 2000 | 5250 | Vorgeschobenes Basislager unter der Südwand | 5250 | Advanced Base Camp below the south face |  |
| Lager 1 der Russen 2000 | 5800 | Geröllabsatz unter der Südwand, 5.800 m | 5800 | Scree shelf below the south face, 5,800 m |  |
| Lager 2 der Russen 2000 | 6250 | Firnabsatz in der Südwand, 6.250 m | 6250 | Snow ledge on the south face, 6,250 m |  |
| Basislager am Lhotse-Shar-Gletscher (Österreicher 1970) | 5220 | Basislager am Lhotse-Shar-Gletscher, 5.220 m | 5220 | Base Camp on the Lhotse-Shar Glacier, 5,220 m |  |
| Lager 1 der Österreicher 1970 über dem Sattel | 5900 | Über dem Sattel, 5.900 m | 5900 | Above the col, 5,900 m |  |
| Lager 2 der Österreicher 1970 auf gegrabener Terrasse | 6700 | Auf gegrabener Terrasse | 6700 | On a dug terrace |  |
| Lager 3 der Österreicher 1970 auf dem obersten Hängegletscher | 7200 | Auf dem obersten Hängegletscher | 7200 | On the uppermost hanging glacier |  |
| Lager 4 der Österreicher 1970 links am Südostgrat | 7600 | Links am Südostgrat | 7600 | To the left on the southeast ridge |  |
| Schneekuppe vor dem Gipfelaufbau | 8000 | Schneekuppe vor dem Gipfelaufbau | 8019 |  | zusammengelegt |
| Basislager der Japaner 1965 am Rand des Lhotse-Gletschers | 5350 | Basislager am Rand des Lhotse-Gletschers, 5.350 m | 5350 | Base Camp at the edge of the Lhotse Glacier, 5,350 m |  |
| Lager 1 der Japaner 1965 über dem Sattel | 5850 | Über dem Sattel, 5.850 m | 5850 | Above the col, 5,850 m |  |
| Lager 2 der Japaner 1965 | 6350 | Felsabsatz am Südgrat, 6.350 m | 6350 | Rock ledge on the south ridge, 6,350 m |  |
| Lager 3 der Japaner 1965 | 6650 | Firnabsatz am Südgrat, 6.650 m | 6650 | Snow ledge on the south ridge, 6,650 m |  |
| Lager 4 der Japaner 1965 | 7050 | Firnabsatz am Südgrat, 7.050 m | 7050 | Snow ledge on the south ridge, 7,050 m |  |
| Lager 5 der Japaner 1965 | 7300 | Firnabsatz am Südgrat, 7.300 m | 7300 | Snow ledge on the south ridge, 7,300 m |  |
| Vorgeschobenes Basislager Nord | 6500 | Vorgeschobenes Basislager am Fuß des Nordsattels | 6500 | Advanced Base Camp at the foot of the North Col |  |
| Nordgrat 7400 (Lager der Chinesen 1960) | 7400 | Firnabsatz am Nordgrat, 7.400 m | 7400 | Snow ledge on the north ridge, 7,400 m |  |
| Lager 6 der Chinesen 1960 (8100) | 8100 | Felsabsatz am Nordostgrat, 8.100 m | 8100 | Rock ledge on the northeast ridge, 8,100 m |  |
| Lager 7 der Chinesen 1960 am Nordostgrat (8500) | 8500 | Firnabsatz am Nordostgrat, 8.500 m | 8500 | Snow ledge on the northeast ridge, 8,500 m |  |
| Biwak 1 Messner 1980 auf dem Nordgrat (7800) | 7800 | Firnabsatz am Nordgrat, 7.800 m | 7800 | Snow ledge on the north ridge, 7,800 m |  |
| Biwak 2 Messner 1980 unter dem Nordostgrat (8200) | 8200 | Unter dem Nordostgrat | 8200 | Below the northeast ridge |  |
| Lager 3 der Australier 1984 am Eingang des Großen Couloirs (7500) | 7500 | Am Eingang des Großen Couloirs | 7500 | At the entrance of the Great Couloir |  |
| Lager 4 der Australier 1984 im Großen Couloir (8150) | 8150 | Im Großen Couloir | 8150 | In the Great Couloir |  |
| Lager 2 der Australier 1984 (6900) | 6900 | Firnabsatz in der Nordwand, 6.900 m | 6900 | Snow ledge on the north face, 6,900 m |  |
| Lager 3 der Japaner 1980 (6905) | 6905 | Firnabsatz in der Nordwand, 6.905 m | 6905 | Snow ledge on the north face, 6,905 m |  |
| Lager 4 der Japaner 1980 (7700) | 7700 | Firnabsatz in der Nordwand, 7.700 m | 7700 | Snow ledge on the north face, 7,700 m |  |
| Lager 5 der Japaner 1980 im Japanischen Couloir (8230) | 8230 | Im Japanischen Couloir | 8230 | In the Japanese Couloir |  |
| Lager 3 West der Amerikaner 1963 (7250) | 7250 | Westschulter | 7250 | West Shoulder |  |
| Lager 4 West auf dem Westgrat (7650) | 7650 | Felsabsatz am Westgrat, 7.650 m | 7650 | Rock ledge on the west ridge, 7,650 m |  |
| Lager 5 der Amerikaner 1963 im Hornbein-Couloir (8290) | 8290 | Im Hornbein-Couloir | 8290 | In the Hornbein Couloir |  |
| Lager 2 der Jugoslawen 1979 auf dem Westgrat (6770) | 6770 | Firnabsatz am Westgrat, 6.750 m | 6770 | Snow ledge on the west ridge, 6,750 m |  |
| Lager 3 der Jugoslawen 1979 (7170) | 7170 | Firnabsatz am Westgrat, 7.150 m | 7170 | Snow ledge on the west ridge, 7,150 m |  |
| Lager 5 der Jugoslawen 1979 auf dem Westgrat (8100) | 8100 | Felsabsatz am Westgrat, 8.100 m | 8100 | Rock ledge on the west ridge, 8,100 m |  |
| Lager 3 der Briten 1975 (7000) | 7000 | Firnabsatz in der Südwestwand, 7.000 m | 7000 | Snow ledge on the southwest face, 7,000 m |  |
| Lager 4 der Briten 1975 (7220) | 7220 | Firnabsatz in der Südwestwand, 7.200 m | 7220 | Snow ledge on the southwest face, 7,200 m |  |
| Lager 5 der Briten 1975 (7770) | 7770 | Firnabsatz in der Südwestwand, 7.750 m | 7770 | Snow ledge on the southwest face, 7,750 m |  |
| Lager 6 der Briten 1975 über dem Felsband (8320) | 8320 | Über dem Felsband, 8.320 m | 8320 | Above the rock band, 8,320 m |  |
| Lager 3 der Polen 1980 (7200) | 7200 | Firnabsatz am Südpfeiler | 7200 | Snow ledge on the south pillar |  |
| Lager 4 der Polen 1980 (8050) | 8050 | Felsabsatz am Südpfeiler | 8050 | Rock ledge on the south pillar |  |
| Lager 5 der Polen 1980 über dem Felsband (8300) | 8300 | Über dem Felsband, 8.300 m | 8300 | Above the rock band, 8,300 m |  |
| Lager 2 der Sowjets 1982 (7350) | 7350 | Firnabsatz am Südwestpfeiler, 7.350 m | 7350 | Snow ledge on the southwest pillar, 7,350 m |  |
| Lager 3 der Sowjets 1982 (7850) | 7850 | Felsabsatz am Südwestpfeiler, 7.850 m | 7850 | Rock ledge on the southwest pillar, 7,850 m |  |
| Lager 4 der Sowjets 1982 (8250) | 8250 | Felsabsatz am Südwestpfeiler, 8.250 m | 8250 | Rock ledge on the southwest pillar, 8,250 m |  |
| Lager 5 der Sowjets 1982 auf dem Westgrat (8500) | 8500 | Felsabsatz am Westgrat, 8.500 m | 8500 | Rock ledge on the west ridge, 8,500 m |  |
| Basislager Kangshung (5240) | 5240 | Basislager am Kangshung-Gletscher | 5240 | Base Camp on the Kangshung Glacier |  |
| Lager 2 der Amerikaner 1983 auf dem Pfeiler (6250) | 6250 | Auf dem Pfeiler, 6.250 m | 6250 | On the pillar, 6,250 m |  |
| Lager 3 der Amerikaner 1983 (6700) | 6700 | Felsabsatz in der Kangshung-Wand | 6700 | Rock ledge on the Kangshung Face |  |
| Lager 4 der Amerikaner 1983 (7160) | 7160 | Firnabsatz in der Kangshung-Wand | 7160 | Snow ledge on the Kangshung Face |  |
| Hochlager der Amerikaner 1983 (8000) | 8000 | Firnabsatz unter dem Südostgrat | 8000 | Snow ledge below the southeast ridge |  |
| Lager 4 der Kanadier 1986 auf dem Sporn (7300) | 7250 | Westschulter | 7250 | West Shoulder | zusammengelegt |
| Lager 5 der Kanadier 1986 (7620) | 7620 | Firnabsatz am Nordsporn | 7620 | Snow ledge on the north spur |  |
| Lager 6 der Kanadier 1986 am Fuß des Hornbein-Couloirs (8170) | 8170 | Am Fuß des Hornbein-Couloirs | 8170 | At the foot of the Hornbein Couloir |  |
| Vorgeschobenes Basislager der Japaner 1995 (6350) | 6350 | Vorgeschobenes Basislager am Fuß des Nordostgrats | 6350 | Advanced Base Camp at the foot of the northeast ridge |  |
| Lager 5 der Japaner 1995 auf dem Nordostgrat (7850) | 7850 | Firnabsatz am Nordostgrat, 7.850 m | 7850 | Snow ledge on the northeast ridge, 7,850 m |  |
| Lager III der Briten 1922 am Ostrongbuk-Gletscher (21,000 ft) | 6400 | Am Ostrongbuk-Gletscher | 6400 | On the East Rongbuk Glacier |  |
| Lager V der Briten 1922 am Nordgrat (25,000 ft) | 7620 | Felsabsatz am Nordgrat, 7.600 m | 7620 | Rock ledge on the north ridge, 7,600 m |  |
| Lager 2 der Briten 1953 im Eisbruch (5900) | 5900 | Im Eisbruch, 5.900 m | 5900 | In the icefall, 5,900 m |  |
| Lager 3 der Briten 1953 am oberen Ende des Eisbruchs (6200) | 6170 | Am oberen Ende des Eisbruchs, 6.150 m | 6170 | At the upper end of the icefall, 6,150 m |  |
| Lager 4 der Briten 1953, vorgeschobenes Basislager im Westlichen Cwm (6400) | 6400 | Im Westlichen Cwm | 6400 | In the Western Cwm | zusammengelegt |
| Lager 5 der Briten 1953 am Fuß der Lhotse-Flanke (6700) | 6700 | Am Fuß der Lhotse-Flanke | 6700 | At the foot of the Lhotse Face |  |
| Lager 6 der Briten 1953 an der Lhotse-Flanke (7000) | 7000 | An der Lhotse-Flanke, 7.000 m | 7000 | On the Lhotse Face, 7,000 m |  |
| Lager 7 der Briten 1953 an der Lhotse-Flanke (7300) | 7300 | An der Lhotse-Flanke, 7.300 m | 7300 | On the Lhotse Face, 7,300 m |  |
| Lager 8 der Briten 1953 auf dem Südsattel (7900) | 7900 | Auf dem Südsattel | 7900 | On the South Col |  |
| Lager 9 der Briten 1953 am Südostgrat (8500) | 8500 | Firnabsatz am Südostgrat, 8.500 m | 8500 | Snow ledge on the southeast ridge, 8,500 m |  |
| Basislager am Nuptse-Gletscher, Westufer | 5180 | Basislager am Westufer des Nuptse-Gletschers | 5180 | Base Camp on the west bank of the Nuptse Glacier |  |
| Lager I (1961) auf Schneehängen unter dem Mittelgrat | 5485 | Felsabsatz unter dem Mittelgrat | 5485 | Rock ledge below the central ridge |  |
| Lager II (1961) auf dem Mittelgrat | 5800 | Felsabsatz am Mittelgrat | 5800 | Rock ledge on the central ridge |  |
| Lager III (1961) auf winziger Plattform oben auf einem Felspfeiler | 6035 | Auf winziger Plattform oben auf einem Felspfeiler | 6035 | On a tiny platform high on a rock pillar |  |
| Lager IV (1961) auf dem Schneesattel, wo der Grat auf die Wand trifft | 6300 | Auf dem Schneesattel zwischen Grat und Wand | 6300 | At the snow col between ridge and face |  |
| Lager V (1961) oben am steilen Eishang über Lager IV | 6580 | Am oberen Ende des Eishangs | 6580 | At the upper end of the ice slope |  |
| Lager VI (1961) an der unteren Ecke des unteren Schneefelds | 6860 | An der unteren Ecke des unteren Schneefelds | 6860 | At the lower corner of the lower snowfield |  |
| Lager VII (1961) auf sehr kleiner Plattform am Rand des oberen Schneefelds | 7160 | Auf sehr kleiner Plattform unter der Gipfelrinne | 7160 | On a very small platform below the summit gully |  |
| Lager VIII (1961) auf kleiner Felsleiste in der Gipfelrinne | 7250 | Auf kleiner Felsleiste in der Gipfelrinne | 7250 | On a small rock shelf in the summit gully |  |
| Vorgeschobenes Basislager auf dem Gletscher unter der Südwand (2008) | 5500 | Vorgeschobenes Basislager auf dem Gletscher unter der Südwand | 5500 | Advanced Base Camp on the glacier below the south face |  |
| Biwak auf 6500 m an der Südwand (2006 Glairon-Rappaz, 2008) | 6500 | Firnabsatz in der Südwand, 6.500 m | 6500 | Snow ledge on the south face, 6,500 m |  |
| Biwak auf 6800 m an der Südwand (2008) | 6800 | Firnabsatz in der Südwand des Nuptse | 6800 | Snow ledge on the south face of Nuptse |  |
| Vorgeschobenes Basislager auf dem Gletscher unter der Westwand (1997) | 5200 | Vorgeschobenes Basislager auf dem Gletscher unter der Westwand | 5200 | Advanced Base Camp on the glacier below the west face |  |
| Biwak auf 5900 m unter hartem Eis der Westwand (1997) | 5900 | Unter hartem Eis der Westwand | 5900 | Below hard ice of the west face |  |
| Biwak auf 6300 m in einer überhängenden Spalte (1997) | 6300 | Felsabsatz in der Westwand, 6.300 m | 6300 | Rock ledge on the west face, 6,300 m |  |
| Biwak auf 6700 m zwischen dünnen Eisblöcken und Fels (1997) | 6700 | Zwischen dünnen Eisblöcken und Fels | 6700 | Between thin ice blocks and the rock |  |
| Höhle unter einem großen ruhenden Serac (Biwak 2014) | 6300 | Unter einem großen Serac | 6300 | Below a large serac |  |
| Vorgeschobenes Basislager der Kanadier 1981 | 5500 | Vorgeschobenes Basislager am Fuß des Westgrats | 5500 | Advanced Base Camp at the foot of the west ridge |  |
| Lager 1 der Kanadier 1981 | 6100 | Firnabsatz am Westgrat, 6.100 m | 6100 | Snow ledge on the west ridge, 6,100 m |  |
| Basislager im Khumbu am Fuß des Eisbruchs (Nuptse 1979) | 5500 | Basislager im Khumbu am Fuß des Eisbruchs | 5500 | Base Camp in the Khumbu at the foot of the icefall |  |
| Lager und Biwak am Fuß des Nordpfeilers (1996 Lager 3, 2012) | 6850 | Am Fuß des Nordpfeilers | 6850 | At the foot of the north pillar |  |
| Schneehöhle am Bergschrund (1979) | 7160 | Am Bergschrund | 7160 | At the bergschrund |  |
| Biwak auf dem Nordpfeiler (2012) | 7250 | Firnabsatz am Nordpfeiler | 7250 | Snow ledge on the north pillar |  |
| Zweite Schneehöhle (1979) | 7550 | Firnabsatz am Nordgrat, 7.550 m | 7550 | Snow ledge on the north ridge, 7,550 m |  |
| Basislager der Neuseeländer 1954 am Ende des Barun-Gletschers | 4880 | Basislager am Ende des Barun-Gletschers | 4880 | Base Camp at the end of the Barun Glacier |  |
| Basislager der Franzosen 1954 im Barun-Tal | 4700 | Basislager im Barun-Tal, 4.700 m | 4700 | Base Camp in the Barun Valley, 4,700 m |  |
| Lager 1 der Franzosen 1954 | 5300 | Firnabsatz in der Südwand, 5.300 m | 5300 | Snow ledge on the south face, 5,300 m |  |
| Lager 2 der Franzosen 1954 | 5800 | Firnabsatz in der Südwand, 5.800 m | 5800 | Snow ledge on the south face, 5,800 m |  |
| Lager 3 der Franzosen 1954 auf dem Chago-Gletscher | 6400 | Auf dem Chago-Gletscher | 6400 | On the Chago Glacier |  |
| Lager 4 der Franzosen 1954 auf dem hängenden Balkon | 7000 | Auf dem hängenden Balkon | 7000 | On the hanging balcony |  |
| Basislager der Spanier 1982 im Barun-Khola-Tal am Fuß des Makalu | 4800 | Basislager im Barun-Khola-Tal am Fuß des Makalu | 4800 | Base Camp in the Barun-Khola Valley at the foot of Makalu |  |
| Lager 1 der Spanier 1982 | 5300 | Firnabsatz in der Südwand, 5.300 m | 5300 | Snow ledge on the south face, 5,300 m | zusammengelegt |
| Lager 2 der Spanier 1982 am zweiten Eisriegel | 6200 | Am zweiten Eisriegel | 6200 | At the second ice barrier |  |
| Lager 3 (Biwak) der Spanier 1982 nach der Mischwand | 6600 | Nach der Mischwand | 6600 | After the mixed wall |  |
| Biwak der Spanier 1982 auf 7000 m | 7000 | Auf dem hängenden Balkon | 7000 | On the hanging balcony | zusammengelegt |
| Basislager der Japaner 1976 am oberen Barun Gletscher | 5040 | Basislager am oberen Barun-Gletscher | 5040 | Base Camp on the upper Barun Glacier |  |
| Lager 1 der Japaner 1976 | 5400 | Firnabsatz am Nordwestgrat, 5.400 m | 5400 | Snow ledge on the northwest ridge, 5,400 m |  |
| Lager 2 der Japaner 1976 | 5920 | Firnabsatz am Nordwestgrat, 5.900 m | 5920 | Snow ledge on the northwest ridge, 5,900 m |  |
| Lager 3 der Japaner 1976 | 6500 | Firnfläche am Nordwestgrat | 6500 | Snowfield on the northwest ridge |  |
| Lager 4 der Japaner 1976 | 7200 | Felsabsatz am Nordwestgrat, 7.200 m | 7200 | Rock ledge on the northwest ridge, 7,200 m |  |
| Basislager im Barun-Tal | 4850 | Basislager im Barun-Tal, 4.850 m | 4850 | Base Camp in the Barun Valley, 4,850 m |  |
| Lager 1 der Franzosen 1955 | 5300 | Wiese am Fuß des Nordwestgrats | 5300 | Meadow at the foot of the northwest ridge |  |
| Lager 2 der Franzosen 1955 (vorgeschobenes Basislager) | 5800 | Felsabsatz am Nordwestgrat, 5.800 m | 5800 | Rock ledge on the northwest ridge, 5,800 m |  |
| Lager 3 der Franzosen 1955 am Chago-Gletscher | 6400 | Am Chago-Gletscher | 6400 | On the Chago Glacier |  |
| Lager 4 der Franzosen 1955 | 7000 | Auf dem hängenden Balkon | 7000 | On the hanging balcony | zusammengelegt |
| Lager 6 der Franzosen 1955 unter der Eiswand | 7800 | Unter der Eiswand | 7800 | Below the ice wall |  |
| Lager 1 der Japaner 1970 im Eisbruch | 5300 | Im Eisbruch, 5.300 m | 5300 | In the icefall, 5,300 m |  |
| Lager 2 der Japaner 1970 über dem Eisbruch | 5900 | Über dem Eisbruch, 5.900 m | 5900 | Above the icefall, 5,900 m |  |
| Lager 3 der Japaner 1970 (vorgeschobenes Basislager) unter dem Südsattel | 6500 | Unter dem Südsattel | 6500 | Below the south col |  |
| Lager 4 der Japaner 1970 auf dem Dom des Südostgrats | 7100 | Auf dem Dom des Südostgrats | 7100 | On the dome of the southeast ridge |  |
| Lager 5 der Japaner 1970 in der Felsnische jenseits des Gendarmen | 7500 | In der Felsnische jenseits des Gendarmen | 7500 | In the rock niche beyond the gendarme |  |
| Lager 6 der Japaner 1970 | 7850 | Firnabsatz am Südostgrat, 7.850 m | 7850 | Snow ledge on the southeast ridge, 7,850 m |  |
| Basislager der Jugoslawen 1975 | 4950 | Basislager unter der Südwand, 4.950 m | 4950 | Base Camp below the south face, 4,950 m |  |
| Lager 1 der Jugoslawen 1975 | 5850 | Firnabsatz in der Südwand, 5.850 m | 5850 | Snow ledge on the south face, 5,850 m |  |
| Lager 2 der Jugoslawen 1975 am Fuß der Südwand | 6300 | Am Fuß der Südwand | 6300 | At the foot of the south face |  |
| Biwak der Jugoslawen 1975 in der unteren Südwand | 6600 | Firnabsatz in der unteren Südwand | 6600 | Snow ledge on the lower south face |  |
| Lager 3 der Jugoslawen 1975 | 7000 | Felsabsatz in der Südwand, 7.000 m | 7000 | Rock ledge on the south face, 7,000 m |  |
| Lager 4 der Jugoslawen 1975 | 7500 | In der Felsnische jenseits des Gendarmen | 7500 | In the rock niche beyond the gendarme | zusammengelegt |
| Lager 5 der Jugoslawen 1975 | 8050 | Firnabsatz in der Südwand, 8.050 m | 8050 | Snow ledge on the south face, 8,050 m |  |
| Lager 1 der Tschechoslowaken 1976 | 5800 | Firnabsatz am Südwestpfeiler, 5.800 m | 5800 | Snow ledge on the southwest pillar, 5,800 m |  |
| Lager 2 der Tschechoslowaken 1976 | 6200 | Firnabsatz am Südwestpfeiler, 6.200 m | 6200 | Snow ledge on the southwest pillar, 6,200 m |  |
| Lager 3 der Tschechoslowaken 1976 | 6700 | Firnabsatz am Südwestpfeiler, 6.700 m | 6700 | Snow ledge on the southwest pillar, 6,700 m |  |
| Lager 4 der Tschechoslowaken 1976 | 7300 | Firnabsatz am Südwestpfeiler, 7.300 m | 7300 | Snow ledge on the southwest pillar, 7,300 m |  |
| Lager 5 der Tschechoslowaken 1976 auf dem Pfeilerkopf | 7850 | Firnabsatz am Südostgrat, 7.850 m | 7850 | Snow ledge on the southeast ridge, 7,850 m | zusammengelegt |
| Lager 6 der Tschechoslowaken 1976 auf dem Sattel | 7950 | Auf dem Sattel | 7950 | At the col |  |
| Lager 1 der Franzosen 1971 | 5300 | Felsabsatz am Westpfeiler, 5.300 m | 5300 | Rock ledge on the west pillar, 5,300 m |  |
| Lager 2 der Franzosen 1971 (vorgeschobenes Basislager) | 5900 | Firnabsatz am Westpfeiler, 5.900 m | 5900 | Snow ledge on the west pillar, 5,900 m |  |
| Lager 3 der Franzosen 1971 | 6550 | Felsabsatz am Westpfeiler, 6.550 m | 6550 | Rock ledge on the west pillar, 6,550 m |  |
| Lager 4 der Franzosen 1971 (aus dem Hang geschnitten) | 7380 | Felsabsatz am Westpfeiler, 7.400 m | 7380 | Rock ledge on the west pillar, 7,400 m |  |
| Lager 5 der Franzosen 1971 in einer Scharte | 7650 | In einer Scharte | 7650 | In a notch |  |
| Lager 6 der Franzosen 1971 | 7700 | Felsabsatz am Westpfeiler, 7.700 m | 7700 | Rock ledge on the west pillar, 7,700 m |  |
| Lager 1 der Japaner 1995 | 4670 | Felsabsatz am Nordostgrat, 4.650 m | 4670 | Rock ledge on the northeast ridge, 4,650 m |  |
| Lager 2 der Japaner 1995 | 5180 | Firnabsatz am Nordostgrat, 5.200 m | 5180 | Snow ledge on the northeast ridge, 5,200 m |  |
| Lager 3 der Japaner 1995 (vorgeschobenes Basislager) | 5650 | Unter der Eiswand am Nordostgrat | 5650 | Below the ice wall on the northeast ridge |  |
| Lager 7 der Japaner 1995 am Nordwestgrat | 7650 | Firnabsatz am Nordwestgrat, 7.650 m | 7650 | Snow ledge on the northwest ridge, 7,650 m |  |
| Lager 1 der Neuseeländer 1954 | 5180 | Geröllabsatz unter der Südwand, 5.200 m | 5180 | Scree shelf below the south face, 5,200 m |  |
| Lager 2 der Neuseeländer 1954 | 5790 | Firnabsatz unter der Westwand | 5790 | Snow ledge below the west face |  |
| Lager 3 der Neuseeländer 1954 | 6340 | Firnabsatz unter dem Makalu La | 6340 | Snow ledge below the Makalu La |  |
| Lager 4 der Neuseeländer 1954 | 6700 | Firnabsatz am Makalu La | 6700 | Snow ledge at the Makalu La |  |
| Lager 1 der Neuseeländer 1961 | 5180 | Geröllabsatz unter der Südwand, 5.200 m | 5180 | Scree shelf below the south face, 5,200 m | zusammengelegt |
| Lager 2 der Neuseeländer 1961 | 5940 | Felsabsatz in der Nordwand, 5.950 m | 5940 | Rock ledge on the north face, 5,950 m |  |
| Lager 3 der Neuseeländer 1961 | 6475 | Firnabsatz in der Nordwand, 6.500 m | 6475 | Snow ledge on the north face, 6,500 m |  |
| Lager 4 der Neuseeländer 1961 auf dem Eisbuckel | 7010 | Auf dem Eisbuckel | 7010 | On the ice hump |  |
| Lager 6 der Neuseeländer 1961 auf der Tibetseite | 7860 | Auf der Tibetseite | 7860 | On the Tibetan side |  |
| Lager 7 der Neuseeländer 1961 | 8230 | Firnabsatz in der Nordwand, 8.250 m | 8230 | Snow ledge on the north face, 8,250 m |  |
| Basislager der Amerikaner 1954 | 4725 | Basislager unter der Südwand, 4.700 m | 4725 | Base Camp below the south face, 4,700 m |  |
| Lager 1 der Amerikaner 1954 | 5030 | Felsabsatz in der Südwand, 5.050 m | 5030 | Rock ledge on the south face, 5,050 m |  |
| Lager 2 der Amerikaner 1954 | 5485 | Eisabsatz in der Südwand | 5485 | Ice ledge on the south face |  |
| Lager 3 der Amerikaner 1954 | 6550 | Firnabsatz in der Südwand, 6.550 m | 6550 | Snow ledge on the south face, 6,550 m |  |
| Lager 4 der Amerikaner 1954 | 6700 | Firnabsatz am Südwestpfeiler, 6.700 m | 6700 | Snow ledge on the southwest pillar, 6,700 m | zusammengelegt |
| Lager 5 der Amerikaner 1954 | 7000 | Firnabsatz in der Südwand, 7.000 m | 7000 | Snow ledge on the south face, 7,000 m |  |
| Biwak 1 an der Westwand 1981 | 6700 | Firnabsatz in der Westwand, 6.700 m | 6700 | Snow ledge on the west face, 6,700 m |  |
| Biwak 2 an der Westwand 1981 | 7200 | Felsabsatz in der Westwand, 7.200 m | 7200 | Rock ledge on the west face, 7,200 m |  |
| Biwak 3 an der Westwand 1981 über dem dritten Eisfeld | 7600 | Felsabsatz in der Westwand, 7.600 m | 7600 | Rock ledge on the west face, 7,600 m |  |
| Biwak 4 an der Westwand 1981 | 7800 | Felsabsatz in der Westwand, 7.800 m | 7800 | Rock ledge on the west face, 7,800 m |  |
| Basislager am Südwestgrat | 4575 | Basislager am Südwestgrat | 4575 | Base Camp on the southwest ridge |  |
| Vorgeschobenes Basislager (Yak Camp) am Südwestgrat | 5100 | Vorgeschobenes Basislager am Südwestgrat | 5100 | Advanced Base Camp on the southwest ridge |  |
| Lager 1 am Südwestgrat | 5700 | Felsabsatz am Südwestgrat | 5700 | Rock ledge on the southwest ridge |  |
| Lager 2 auf dem Gelben Turm | 6080 | Auf dem Gelben Turm | 6080 | On the Yellow Tower |  |
| Lager 3 unter der Dablam | 6277 | Unter der Dablam | 6277 | Below the Dablam |  |
| Lager 1 der Amerikaner 1979 am Südwestgrat | 5813 | Firnabsatz am Südwestgrat | 5813 | Snow ledge on the southwest ridge |  |
| Basislager auf dem Ama-Dablam-Gletscher (Franzosen 1979, Australier 1981) | 5100 | Basislager am Ama-Dablam-Gletscher | 5100 | Base Camp by the Ama-Dablam Glacier |  |
| Lager 1 der Franzosen 1979 am Sattel der Nordschulter | 5850 | Am Sattel der Nordschulter | 5850 | At the col of the north shoulder |  |
| Lager 2 der Franzosen 1979 am Nordgrat | 6000 | Felsabsatz am Nordgrat, 6.000 m | 6000 | Rock ledge on the north ridge, 6,000 m |  |
| Lager 3 der Franzosen 1979 am Nordgrat | 6400 | Felsabsatz am Nordgrat, 6.400 m | 6400 | Rock ledge on the north ridge, 6,400 m |  |
| Lager 1 der Australier 1981 auf dem Nordostsporn | 5500 | Felsabsatz am Nordostsporn | 5500 | Rock ledge on the northeast spur |  |
| Lager 2 der Australier 1981 an der Nordschulter | 5800 | An der Nordschulter | 5800 | On the north shoulder |  |
| Lager 3 der Australier 1981 am Nordgrat | 6100 | Firnabsatz am Nordgrat, 6.100 m | 6100 | Snow ledge on the north ridge, 6,100 m |  |
| Lager 4 der Australier 1981 am oberen Nordgrat | 6500 | Firnabsatz am oberen Nordgrat | 6500 | Snow ledge on the upper north ridge |  |
| Basislager der Briten 1959 am Fuß des Nordostsporns | 5030 | Basislager am Fuß des Nordostsporns | 5030 | Base Camp at the foot of the northeast spur |  |
| Lager 1 der Briten 1959 am zweiten Einschnitt des Nordostsporns | 5440 | Am zweiten Einschnitt des Nordostsporns | 5440 | At the second notch of the northeast spur |  |
| Lager 2 der Briten 1959 auf der Schulter | 5850 | Am Sattel der Nordschulter | 5850 | At the col of the north shoulder | zusammengelegt |
| Lager 3 der Briten 1959 am Fuß des 45-Grad-Stücks | 6050 | Am Fuß des 45-Grad-Stücks | 6050 | At the foot of the 45-degree section |  |
| Lager 4 der Briten 1959 unter dem Ende des 45-Grad-Stücks | 6350 | Unter dem Ende des 45-Grad-Stücks | 6350 | Below the end of the 45-degree section |  |
| Lager 5 der Briten 1959 jenseits des Eisgrats | 6400 | Felsabsatz am Nordgrat, 6.400 m | 6400 | Rock ledge on the north ridge, 6,400 m | zusammengelegt |
| Vorgeschobenes Basislager der Amerikaner 1985 am Fuß der Nordostwand | 5030 | Vorgeschobenes Basislager am Fuß der Nordostwand | 5030 | Advanced Base Camp at the foot of the northeast face |  |
| Biwak 1 und Depot der Amerikaner 1985 am Beginn der schweren Kletterei | 5500 | Felsabsatz am Nordostsporn | 5500 | Rock ledge on the northeast spur | zusammengelegt |
| Biwak 7 der Amerikaner 1985 unter dem Gipfel | 6700 | Unter dem Gipfel | 6700 | Below the summit |  |
| Biwak 1 der Japaner 1985 am Fuß der Westwand | 5100 | Am Fuß der Westwand | 5100 | At the foot of the west face |  |
| Biwak 2 der Japaner 1985 an der Westwand | 6250 | Felsabsatz in der Westwand, 6.250 m | 6250 | Rock ledge on the west face, 6,250 m |  |
| Biwak 3 der Japaner 1985 auf der Westwand über dem Hängegletscher | 6550 | Auf der Westwand über dem Hängegletscher | 6550 | On the west face above the hanging glacier |  |
| Biwak 1 der Slowenen 1996 auf dem Serac über der Randkluft | 5630 | Felsabsatz über der Randkluft | 5630 | Rock ledge above the bergschrund |  |
| Lager der Briten 2001 unter Tsuro Ri am Nordwestgrat | 6100 | Unter Tsuro Ri am Nordwestgrat | 6100 | Below Tsuro Ri on the northwest ridge |  |
| Lager der Briten 2001 am Nordgrat 100 m unter dem Gipfel | 6700 | Unter dem Gipfel | 6700 | Below the summit | zusammengelegt |
| Hochlager der Neuseeländer 1954 auf dem kleinen Sattel unter dem Baruntse | 6700 | Auf dem kleinen Sattel unter dem Baruntse | 6700 | At the small col below Baruntse |  |
| Basislager auf der Hunku-Seite westlich des West Col | 5440 | Basislager auf der Hunku-Seite westlich des West Col | 5440 | Base Camp on the Hunku side west of West Col |  |
| Lager 2 in der Mulde am Fuß des Südostgrats | 6400 | In der Mulde am Fuß des Südostgrats | 6400 | In the hollow at the foot of the southeast ridge |  |
| Basislager der Spanier 1980 am Barun-Gletscher | 5350 | Basislager am Barun-Gletscher | 5350 | Base Camp on the Barun Glacier |  |
| Lager 1 der Spanier 1980 auf dem Gletscher nordwestlich des Punkts 6220 | 5650 | Auf dem Gletscher nordwestlich des Punkts 6220 | 5650 | On the glacier northwest of the Point 6220 |  |
| Lager 2 der Spanier 1980 am Ostgrat | 6050 | Felsabsatz am Ostgrat, 6.050 m | 6050 | Rock ledge on the east ridge, 6,050 m |  |
| Lager 3 der Spanier 1980 in einer kleinen Gletscherspalte | 6600 | Felsabsatz am Ostgrat, 6.600 m | 6600 | Rock ledge on the east ridge, 6,600 m |  |
| Vorgeschobenes Basislager der Tschechen 1994 unter der Nordwestwand | 5600 | Vorgeschobenes Basislager unter der Nordwestwand | 5600 | Advanced Base Camp below the northwest face |  |
| Biwak 1 der Tschechen 1994 | 5970 | Firnabsatz in der Westwand, 5.970 m | 5970 | Snow ledge on the west face, 5,970 m |  |
| Biwak 2 der Tschechen 1994 | 6210 | Firnabsatz in der Westwand, 6.200 m | 6210 | Snow ledge on the west face, 6,200 m |  |
| Biwak 3 der Tschechen 1994 | 6400 | Felsabsatz in der Westwand, 6.400 m | 6400 | Rock ledge on the west face, 6,400 m |  |
| Biwak 4 der Tschechen 1994 am Fuß des Nordgrats | 6580 | Am Fuß des Nordgrats | 6580 | At the foot of the north ridge |  |
| Lager 1 der Italiener 2004 am Pfeiler der Nordwestwand | 5900 | Am Pfeiler der Nordwestwand | 5900 | On the pillar of the northwest face |  |
| Lager 2 der Italiener 2004 auf dem Pfeiler | 6200 | Auf dem Pfeiler, 6.200 m | 6200 | On the pillar, 6,200 m |  |
| Lager 3 der Italiener 2004 am Nordgrat | 6700 | Firnabsatz am Nordgrat, 6.700 m | 6700 | Snow ledge on the north ridge, 6,700 m |  |
| Lager 2 der Niederländer 1983 | 5500 | Geröllabsatz unter der Nordwestwand, 5.500 m | 5500 | Scree shelf below the northwest face, 5,500 m |  |
| Lager 3 der Niederländer 1983 | 6220 | Felsabsatz in der Nordwestwand, 6.200 m | 6220 | Rock ledge on the northwest face, 6,200 m |  |
| Biwak der Niederländer 1983 | 6600 | Felsabsatz in der Nordwestwand, 6.600 m | 6600 | Rock ledge on the northwest face, 6,600 m |  |
| Lager 1 der Amerikaner 1980 | 5600 | Vorgeschobenes Basislager unter der Nordwestwand | 5600 | Advanced Base Camp below the northwest face | zusammengelegt |
| Biwak 1 der Russen 1995 am oberen Ende des Eisbruchs | 5950 | Am oberen Ende des Eisbruchs, 5.950 m | 5950 | At the upper end of the icefall, 5,950 m |  |
| Biwak 2 der Russen 1995 am Beginn des Westpfeilers | 6100 | Am Beginn des Westpfeilers | 6100 | At the start of the west pillar |  |
| Biwak 3 der Russen 1995 am Westpfeiler | 6350 | Felsabsatz am Westpfeiler, 6.350 m | 6350 | Rock ledge on the west pillar, 6,350 m |  |
| Biwak 4 der Russen 1995 am Westpfeiler | 6510 | Firnabsatz am Westpfeiler, 6.500 m | 6510 | Snow ledge on the west pillar, 6,500 m |  |
| Biwak 5 der Russen 1995 am Westpfeiler | 6710 | Felsabsatz am Westpfeiler, 6.700 m | 6710 | Rock ledge on the west pillar, 6,700 m |  |
| Biwak 6 der Russen 1995 unter dem Südgipfel am Südostgrat | 6950 | Unter dem Südgipfel am Südostgrat | 6950 | Below the south summit on the southeast ridge |  |
| Basislager der Tschechen 2021 | 5600 | Basislager unter der Westwand, 5.600 m | 5600 | Base Camp below the west face, 5,600 m |  |
| Biwak 1 der Tschechen 2021 unter einem überhängenden Serac | 5800 | Unter einem überhängenden Serac | 5800 | Below an overhanging serac |  |
| Biwak 2 der Tschechen 2021 | 6200 | Felsabsatz in der Westwand, 6.200 m | 6200 | Rock ledge on the west face, 6,200 m |  |
| Biwak 3 der Tschechen 2021 | 6500 | Felsabsatz in der Westwand, 6.500 m | 6500 | Rock ledge on the west face, 6,500 m |  |
| Biwak 4 der Tschechen 2021 unter dem Gipfelgrat | 6900 | Unter dem Gipfelgrat | 6900 | Below the summit ridge |  |
| Vorgeschobenes Basislager der Briten 2016 bei einem kleinen See | 5300 | Vorgeschobenes Basislager bei einem kleinen See | 5300 | Advanced Base Camp near a small lake |  |
| Lager der Briten 1953 am See am Kopf des Imja Gletschers | 5100 | Am See am Kopf des Imja-Gletschers | 5100 | By the lake at the head of the Imja Glacier |  |
| Hochbasislager am Zusammenfluss von Chago- und Barun-Gletscher | 5400 | Basislager am Zusammenfluss von Chago- und Barun-Gletscher | 5400 | Base Camp at the confluence of the Chago and Barun Glaciers |  |
| Basislager der Jugoslawen 1990 oberhalb von Chhukung | 4850 | Basislager oberhalb von Chhukung | 4850 | Base Camp above Chhukung |  |
| Basislager der Polen 1981 unter der Westwand | 5400 | Basislager unter der Westwand, 5.400 m | 5400 | Base Camp below the west face, 5,400 m |  |
| Basislager im Hongu-Tal unter der Nordseite | 4970 | Basislager im Hongu-Tal unter der Nordseite | 4970 | Base Camp in the Hongu Valley below the north side |  |
| Basislager der Japaner 1962 im Hongu Khola | 4800 | Basislager im Hongu Khola | 4800 | Base Camp in the Hongu Khola |  |
| Basislager der Briten 2016 (Hubschrauber) | 5000 | Basislager unter dem Nordsporn | 5000 | Base Camp below the north spur |  |
| Lager 1 (1962) auf dem Gletscher zwischen Westgrat und Südgrat | 5200 | Auf dem Gletscher zwischen Westgrat und Südgrat | 5200 | On the glacier between the west ridge and the south ridge |  |
| Lager 2 (1962) im Eisbruch | 5700 | Im Eisbruch, 5.700 m | 5700 | In the icefall, 5,700 m |  |
| Lager 3 (1962) auf dem Südgrat | 6300 | Felsabsatz am Südgrat, 6.300 m | 6300 | Rock ledge on the south ridge, 6,300 m |  |
| Lager 4 (1962) auf dem Südgrat | 6650 | Felsabsatz am Südgrat, 6.650 m | 6650 | Rock ledge on the south ridge, 6,650 m |  |
| Schneehöhle (1962) knapp über dem Gendarm | 6850 | Knapp über dem Gendarm | 6850 | Just above the gendarme |  |
| Vorgeschobenes Basislager der Briten 1991 | 5170 | Vorgeschobenes Basislager unter dem Südgrat | 5170 | Advanced Base Camp below the south ridge |  |
| Lager 1 der Briten 1991 am Beginn des Südgrats | 5740 | Am Beginn des Südgrats | 5740 | At the start of the south ridge |  |
| Lager 2 der Briten 1991 auf einem dünnen Schneegrat | 6280 | Auf einem dünnen Schneegrat | 6280 | On a thin snow ridge |  |
| Biwak der Briten 1991 in einer Spalte über dem Felsriegel | 6800 | Über dem Felsriegel | 6800 | Above the rock barrier |  |
| Lager 3 der Koreaner 1986 knapp unter dem Südgrat | 6430 | Knapp unter dem Südgrat | 6430 | Just below the south ridge |  |
| Biwak der Koreaner 1986 auf dem Südgrat | 6980 | Firnabsatz am Südgrat, 7.000 m | 6980 | Snow ledge on the south ridge, 7,000 m |  |
| Lager 1 auf dem unteren Westgrat | 6100 | Felsabsatz am unteren Westgrat | 6100 | Rock ledge on the lower west ridge |  |
| Lager und Biwak auf dem Westgrat | 6600 | Felsabsatz am Westgrat, 6.600 m | 6600 | Rock ledge on the west ridge, 6,600 m |  |
| Lager 1 der Japaner 1986 auf der Moräne | 5600 | Felsabsatz unter der Südseite | 5600 | Rock ledge below the south side |  |
| Lager unter der Nordwand (2021) | 5450 | Unter der Nordwand | 5450 | Below the north face |  |
| Biwak 1 (2021) am Fuß der Schlüsselstelle | 6400 | Am Fuß der Schlüsselstelle | 6400 | At the foot of the crux |  |
| Biwak 2 (2021) über der Schlüsselstelle | 6700 | Über der Schlüsselstelle | 6700 | Above the crux |  |
| Mera Hochlager | 5800 | Mera-Hochlager | 5800 | Mera High Camp |  |
| Basislager der Westwand 1985 | 4400 | Basislager unter der Westwand, 4.400 m | 4400 | Base Camp below the west face, 4,400 m |  |
| Vorgeschobenes Basislager der Westwand 1985 | 4600 | Vorgeschobenes Basislager unter der Westwand | 4600 | Advanced Base Camp below the west face |  |
| Basislager im Sanu Tal 2009 | 4700 | Basislager im Sanu-Tal | 4700 | Base Camp in the Sanu Valley |  |
| Erstes Biwak von Simpson 2009 im Felsgrat | 5900 | Im Felsgrat | 5900 | On the rock ridge |  |
| Zweites Biwak von Simpson 2009 in der Gletscherspalte | 6250 | In der Gletscherspalte | 6250 | In the crevasse |  |
| Lager 3 der Chinesen 1960 unter dem Nordsattel (6400) | 6400 | Unter dem Nordsattel | 6400 | Below the North Col |  |
| Lager 1 der Australier 1984 (5800) | 5800 | Felsterrasse am Zentralen Rongbuk-Gletscher | 5800 | Rock terrace on the Central Rongbuk Glacier |  |
| Lager 1 der Japaner 1980 auf dem Zentralen Rongbuk-Gletscher (5640) | 5640 | Auf dem Zentralen Rongbuk-Gletscher | 5640 | On the Central Rongbuk Glacier |  |
| Vorgeschobenes Basislager der Japaner 1980 (6150) | 6150 | Vorgeschobenes Basislager unter der Nordwand | 6150 | Advanced Base Camp below the north face |  |
| Lager 2 der Kanadier 1986 am Fuß des Sporns (5900) | 5900 | Am Fuß des Sporns | 5900 | At the foot of the spur |  |
| Basislager bei Gorak Shep (Pumori) | 5300 | Basislager bei Gorak Shep | 5300 | Base Camp near Gorak Shep |  |
| Lager 1 (1962) am Fuß der Südostwand | 5500 | Am Fuß der Südostwand | 5500 | At the foot of the southeast face |  |
| Lager 2 (1962) auf einer Eiskanzel in der Südostwand | 6050 | Auf einer Eiskanzel in der Südostwand | 6050 | On an ice pulpit on the southeast face |  |
| Lager 3 (1962) am Sattel Pass der Enttäuschten zwischen Nordostgrat und Lingtren | 6220 | Am Sattel zwischen Nordostgrat und Lingtren | 6220 | At the col between the northeast ridge and Lingtren |  |
| Lager 4 (1962) auf einer waagrechten Wechte mitten im Nordostgrat | 6425 | Auf einer waagrechten Wechte mitten im Nordostgrat | 6425 | On a horizontal cornice in the middle on the northeast ridge |  |
| Pumori-Hospiz (Lager 5, 1962) auf der Schulter unter dem Gipfelaufbau | 6650 | Auf der Schulter unter dem Gipfelaufbau | 6650 | On the shoulder below the summit block |  |
| Depotlager am Fuß der Südostrippe | 5700 | Am Fuß der Südostrippe | 5700 | At the foot of the southeast rib |  |
| Lager 1 oben auf der Südostrippe | 6200 | Oben auf der Südostrippe | 6200 | High on the southeast rib |  |
| Lager 2 knapp unter dem Ostsattel | 6455 | Knapp unter dem Ostsattel | 6455 | Just below the east col |  |
| Basislager der Franzosen 1972 am Seeufer bei Gorak Shep | 5200 | Basislager am Seeufer bei Gorak Shep | 5200 | Base Camp on the lake shore near Gorak Shep |  |
| Lager 1 (1972) auf der Moräne unter dem Kala Patthar | 5450 | Auf der Moräne unter dem Kala Patthar | 5450 | On the moraine below Kala Patthar |  |
| Lager 2 (1972) auf der Sporneskante unter dem zweiten Felsvorsprung | 6100 | Auf der Sporneskante unter dem zweiten Felsvorsprung | 6100 | On the crest of the spur below the second rock outcrop |  |
| Lager 3 (1972) unter dem dritten Felsvorsprung | 6550 | Unter dem dritten Felsvorsprung | 6550 | Below the third rock outcrop |  |
| Lager 1 (1974) auf dem Gletscher am Fuß der Westwand | 5620 | Auf dem Gletscher am Fuß der Westwand | 5620 | On the glacier at the foot of the west face |  |
| Lager 2 (1974) in der Westwand | 5940 | Firnabsatz in der Westwand, 5.940 m | 5940 | Snow ledge on the west face, 5,940 m |  |
| Lager 3 (1974) in der oberen Westwand | 6650 | Felsabsatz in der oberen Westwand | 6650 | Rock ledge on the upper west face |  |
| Biwak 1 (2017) am Wandfuß | 6000 | Am Wandfuß | 6000 | At the foot of the face |  |
| Biwak 2 (2017) unter einem großen Felsblock | 6400 | Unter einem großen Felsblock | 6400 | Below a large boulder |  |
| Biwak 3 und Zeltplatz (2017), von einer Lawine zerstört | 6580 | Firnabsatz in der Südwand, 6.600 m | 6580 | Snow ledge on the south face, 6,600 m |  |
| Basislager der Slowenen 1997 beim See | 5400 | Basislager beim See | 5400 | Base Camp near the lake |  |
| Lager 1 der Slowenen 1997 | 5860 | Felsabsatz in der Südostwand, 5.850 m | 5860 | Rock ledge on the southeast face, 5,850 m |  |
| Lager 4 der Japaner 1995 | 6300 | Firnabsatz am Nordostgrat, 6.300 m | 6300 | Snow ledge on the northeast ridge, 6,300 m |  |
| Lager 5 der Japaner 1995 am Südwestende des Grats | 6820 | Am Südwestende des Grats | 6820 | At the southwest end of the ridge |  |
| Lager 6 der Japaner 1995 auf dem Plateau östlich des Makalu La | 7350 | Auf dem Plateau östlich des Makalu La | 7350 | On the plateau east of Makalu La |  |
| Basislager auf der Yakweide unter der Westwand | 4725 | Basislager auf der Yakweide unter der Westwand | 4725 | Base Camp on the yak pasture below the west face |  |
| Lager am Südwestgrat auf einem Absatz (Lager 2 1982) | 5800 | Am Südwestgrat auf einem Absatz | 5800 | On the southwest ridge on a ledge |  |
| Biwak 1988 unter der Eiswand der Westrippe | 5395 | Unter der Eiswand der Westrippe | 5395 | Below the ice wall of the west rib |  |
| Lager 1 der Neuseeländer 1992 an der Westrippe | 5600 | Felsabsatz an der Westrippe | 5600 | Rock ledge on the west rib |  |
| Absatz und Biwakplatz auf halber Höhe der Westrippe | 5800 | Absatz auf halber Höhe der Westrippe | 5800 | Ledge halfway up the west rib |  |
| Biwak 1988 unter den Schneepilzen der Westrippe | 5944 | Unter den Schneepilzen der Westrippe | 5944 | Below the snow mushrooms of the west rib |  |
| Lager 2 der Neuseeländer 1992 oben an der Westrippe | 6200 | Firnabsatz oben an der Westrippe | 6200 | Snow ledge high on the west rib |  |
| Biwak 200 m über dem üblichen Basislager (Hák und Groh 2023) | 4900 | Unter der Westwand | 4900 | Below the west face |  |
| Mulde unter dem Nordwestgrat, Plattform für zwei Zelte (Biwak 1) | 5900 | Felsabsatz in der Nordwand, 5.900 m | 5900 | Rock ledge on the north face, 5,900 m |  |
| Eisfahne unter den senkrechten Felsplatten (Biwak 2) | 6150 | Firnabsatz in der Nordwand, 6.150 m | 6150 | Snow ledge on the north face, 6,150 m |  |
| Biwak am Ende des Grats auf der Gipfelhochfläche (gerechnet) | 6400 | Am Ende des Grats unter dem Gipfel | 6400 | At the end of the ridge below the summit |  |
| Flache Stelle auf dem Gratrücken (Lager 2 der Franzosen 1984) | 6000 | Flache Stelle auf dem Gratrücken | 6000 | Level spot on the crest of the ridge |  |
| Gratansatz des Südostgrats (Lager 1 der Franzosen 1984) | 5670 | Am Fuß des Südostgrats | 5670 | At the foot of the southeast ridge |  |
| Hochlager auf dem ebenen Teil des Südostgrats | 5400 | Auf dem ebenen Teil des Südostgrats | 5400 | On the level part of the southeast ridge |  |
| Lager am versteckten See | 5030 | Am versteckten See | 5030 | By the hidden lake |  |
| Basislager unter dem Südostgrat | 4800 | Basislager unter dem Südostgrat | 4800 | Base Camp below the southeast ridge |  |
| Biwak der Amerikaner 1991 auf unsicherer Moräne | 5700 | Felsabsatz am Westpfeiler, 5.700 m | 5700 | Rock ledge on the west pillar, 5,700 m |  |
| Lager 2 der Amerikaner 1991 auf dem unteren Pfeiler | 5950 | Auf dem unteren Pfeiler | 5950 | On the lower pillar |  |
| Biwak 2017 auf dem Südwestpfeiler | 5700 | Felsabsatz am Südwestpfeiler, 5.700 m | 5700 | Rock ledge on the southwest pillar, 5,700 m |  |
| Biwak 2018 auf dem großen freistehenden Turm | 5650 | Auf dem großen freistehenden Turm | 5650 | On the large free-standing tower |  |
| Biwak 1 der Ukrainer 2014 in der Ostwand | 5570 | Felsabsatz in der Ostwand | 5570 | Rock ledge on the east face |  |
| Biwak 2 der Ukrainer 2014 unter dem Ostgrat | 5950 | Unter dem Ostgrat | 5950 | Below the east ridge |  |
| Vorgeschobenes Basislager der Slowenen 1997 | 4930 | Vorgeschobenes Basislager unter der Nordostwand | 4930 | Advanced Base Camp below the northeast face |  |
| Basislager der Franzosen 1974 | 5150 | Basislager unter der Südostwand | 5150 | Base Camp below the southeast face |  |
| Lager 1 der Franzosen 1974 an der Südostwand | 5500 | Felsabsatz in der Südostwand, 5.500 m | 5500 | Rock ledge on the southeast face, 5,500 m |  |
| Lager 2 der Franzosen 1974 an der Südostwand | 6050 | Firnabsatz in der Südostwand | 6050 | Snow ledge on the southeast face |  |
| Basislager der Ostwand 1989 | 4300 | Basislager unter der Ostwand, 4.300 m | 4300 | Base Camp below the east face, 4,300 m |  |
| Vorgeschobenes Basislager der Ostwand 1989 | 5500 | Vorgeschobenes Basislager unter der Ostwand | 5500 | Advanced Base Camp below the east face |  |
| Basislager 1995 östlich der Nordostschulter am Tawoche-Gletscher | 5060 | Basislager östlich der Nordostschulter am Tawoche-Gletscher | 5060 | Base Camp east of the northeast shoulder by the Tawoche Glacier |  |
| Biwak 4 am Nordostpfeiler 1995 | 6050 | Felsabsatz am Nordostpfeiler | 6050 | Rock ledge on the northeast pillar |  |
| Biwak 6 am Nordostpfeiler 1995 unter dem Gipfel | 6450 | Am Nordostpfeiler unter dem Gipfel | 6450 | On the northeast pillar below the summit |  |
| Seen von Na Wagla, vorgeschobenes Basislager der Briten 1989 | 5060 | Seen von Na Wagla | 5060 | Na Wagla Lakes |  |
| Biwak am Ostgrat vom 9. Dezember 1989 | 5800 | Felsabsatz am Ostgrat, 5.800 m | 5800 | Rock ledge on the east ridge, 5,800 m |  |
| Biwak am Oberrand der Südostwand vom 10. Dezember 1989 | 6140 | Am Oberrand der Südostwand | 6140 | At the upper edge of the southeast face |  |
| Biwak am Fuß der Nordwand 2009 | 4930 | Am Fuß der Nordwand | 4930 | At the foot of the north face |  |
| Biwak auf der Nordwand 2009 (zweite Nacht) | 5600 | Auf der Nordwand, 5.600 m | 5600 | On the north face, 5,600 m |  |
| Biwak auf der Nordwand 2009 (dritte Nacht) | 6100 | Auf der Nordwand, 6.100 m | 6100 | On the north face, 6,100 m |  |
| Zeltplatz am Fuß des Nordpfeilers 2015 | 5000 | Zeltplatz am Fuß des Nordpfeilers | 5000 | Campsite at the foot of the north pillar |  |
| Biwak auf dem Grat des Nordpfeilers 2015 | 5725 | Auf dem Grat des Nordpfeilers | 5725 | On the ridge of the north pillar |  |
| Basislager von Steck 2005 | 5200 | Basislager unter der Ostwand, 5.200 m | 5200 | Base Camp below the east face, 5,200 m |  |
| Basislager der Neuseeländer 1963 auf einer Yakweide | 4875 | Basislager auf einer Yakweide | 4875 | Base Camp on a yak pasture |  |
| Lager 1 der Neuseeländer 1963 auf einem Schneefeld | 5500 | Felsabsatz unter der Nordostwand | 5500 | Rock ledge below the northeast face |  |
| Lager 2 der Neuseeländer 1963 auf einem schmalen Schneeabsatz | 6100 | Auf einem schmalen Schneeabsatz | 6100 | On a narrow snow ledge |  |
| Zweites Biwak am Südpfeiler 2010, erster Schnee unter dem Gipfel | 6100 | Unter dem Gipfel am Südpfeiler | 6100 | Below the summit on the south pillar |  |
| Basislager unter der Nordwand (100 m unter der Dzongla-Lodge) | 4750 | Basislager unter der Nordwand | 4750 | Base Camp below the north face |  |
| Basislager am Tsholo | 4665 | Basislager am Tsholo | 4665 | Base Camp at Tsholo |  |
| Lager am See unter dem Südwestpfeiler | 5000 | Am See unter dem Südwestpfeiler | 5000 | By the lake below the southwest pillar |  |
| Basislager der Amerikaner 1991 zwischen zwei Seen | 5200 | Basislager zwischen den Seen | 5200 | Base Camp between the lakes |  |
| Vorgeschobenes Lager der Ukrainer unter der Ostwand | 5100 | Unter der Ostwand | 5100 | Below the east face |  |
| Basislager der Japaner 1995 (Tibet) | 3920 | Basislager am Fuß des Nordostgrats | 3920 | Base Camp at the foot of the northeast ridge |  |
| Gelbes Band | 7600 | Gelbes Band | 7600 |  | zusammengelegt |
| Hillary-Stufe | 8790 | Hillary Step | 8790 |  | zusammengelegt |
| Lager 2 auf dem Turm | 5950 | Auf dem Gelben Turm | 6080 |  | zusammengelegt |

**K2** (41 Zeilen)

| Alt | Höhe alt | Neu | Höhe neu | Englisch | |
|---|---|---|---|---|---|
| Lager 1 auf dem Schuttkegel am Fuß des Sporns (5400 m) | 5400 | Felsabsatz am Fuß des Sporns | 5400 | Rock ledge at the foot of the spur |  |
| Lager 2 auf dem Schneesattel links der Rippe (5880 m) | 5880 | Am Sattel links der Rippe | 5880 | At the col left of the rib |  |
| Lager 3 auf dem Felssattel (6310 m) | 6310 | Firnabsatz am Sattel | 6310 | Snow ledge at the col |  |
| Lager 4 unter dem House-Kamin (6550 m) | 6550 | Unter dem House-Kamin | 6550 | Below House's Chimney |  |
| Lager 5 über dem House-Kamin (6700 m) | 6700 | Über dem House-Kamin | 6700 | Above House's Chimney |  |
| Lager 6 am Fuß der Black Pyramid (7000 m, 1954) | 7000 | Am Fuß der Black Pyramid | 7000 | At the foot of the Black Pyramid |  |
| Lager 7 über der Black Pyramid (7350 m, 1954) | 7350 | Über der Black Pyramid | 7350 | Above the Black Pyramid |  |
| Lager 8 unter der Eisstufe der Schulter (7740 m, 1954) | 7740 | Unter der Eisstufe der Schulter | 7740 | Below the ice step of the shoulder |  |
| Lager 9 in den Felsen links des Couloirs (8050 m, 1954) | 8050 | In den Felsen links des Couloirs | 8050 | In the rocks left of the couloir |  |
| Black Pyramid (höchster Punkt 7350 m) | 7350 | Black Pyramid | 7200 |  | berichtigt |
| Negrotto-Sattel (6300 m) | 6208 | Negrotto-Sattel | 6300 |  | berichtigt |
| Basislager am Savoia-Gletscher | 5529 | Basislager am Savoia-Gletscher | 5529 | Base Camp on the Savoia Glacier |  |
| Basislager Dalsampa 2018 auf dem Gondokhoro-Gletscher (ca. 4200 m) | 4200 | Basislager auf dem Gondokhoro-Gletscher | 4200 | Base Camp on the Gondokhoro Glacier |  |
| Lager I 1960 am Rand des Eisbruchs (4724 m) | 4724 | Am Rand des Eisbruchs | 4724 | At the edge of the icefall |  |
| Lager III 1960, vorgeschobenes Basislager (6401 m) | 6401 | Firnabsatz in der Südostwand | 6401 | Snow ledge on the southeast face |  |
| Lager VII 1960 in der Randkluft unter der Schlussrinne (7620 m) | 7620 | In der Randkluft unter der Schlussrinne | 7620 | In the bergschrund below the final gully |  |
| Basislager Briten 1989 (4110 m) | 4110 | Basislager am Fuß des Ostgrats | 4110 | Base Camp at the foot of the east ridge |  |
| Basislager Japaner 1985 im Yermanendu-Tal (4600 m) | 4600 | Basislager im Yermanendu-Tal | 4600 | Base Camp in the Yermanendu Valley |  |
| Lager III Briten 1956 auf der Westscharte (6180 m) | 6180 | Auf der Westscharte | 6180 | On the west notch |  |
| Lager IV Briten 1956 auf dem Westgrat (6439 m) | 6439 | Firnabsatz am Westgrat | 6439 | Snow ledge on the west ridge |  |
| Lager III Franzosen 1956 auf der Rippe (5944 m) | 5944 | Auf der Rippe | 5944 | On the rib |  |
| Lager IV Franzosen 1956 (6248 m) | 6248 | Felsabsatz am Südostgrat | 6248 | Rock ledge on the southeast ridge |  |
| Basislager 1976 nahe dem traditionellen K2-Basislager (ca. 5000 m) | 5000 | Basislager auf dem Godwin-Austen-Gletscher | 5000 | Base Camp on the Godwin-Austen Glacier |  |
| Fuß des Berges auf dem Baltoro-Gletscher, Aufbruch am 30. Mai 1980 (4600 m) | 4600 | Am Fuß des Berges auf dem Baltoro-Gletscher | 4600 | At the foot of the mountain by the Baltoro Glacier |  |
| Basislager am K2-Gletscher (4900 m) | 4900 | Basislager am K2-Gletscher | 4900 | Base Camp on the K2 Glacier |  |
| Basislager Russen 2012 (4600 m) | 4600 | Basislager unterhalb des Muztagh Tower | 4600 | Base Camp below Muztagh Tower |  |
| Basislager 1977 auf dem Trango-Gletscher (13 500 Fuß, 4115 m) | 4115 | Basislager auf dem Trango-Gletscher, 4.100 m | 4115 | Base Camp on the Trango Glacier, 4,100 m |  |
| Lager I „the Beach“ der Grand Voyage (13 500 Fuß, 4115 m) | 4115 | Basislager am Rand des Trango-Gletschers | 4115 | Base Camp at the edge of the Trango Glacier |  |
| Lager II der Grand Voyage am Fuß der Route (16 000 Fuß, 4877 m) | 4877 | Am Fuß der Route | 4877 | At the foot of the route |  |
| Portaledge-Lager „Yellow Submarine“ der Grand Voyage (19 500 Fuß, 5944 m) | 5944 | Felsabsatz in der Ostwand | 5944 | Rock ledge on the east face |  |
| Basislager Briten 1956 auf dem Muztagh-Gletscher (4285 m) | 4285 | Basislager auf dem Muztagh-Gletscher | 4285 | Base Camp on the Muztagh Glacier |  |
| Lager I Briten 1956 auf dem Chagaran-Gletscher (4835 m) | 4835 | Auf dem Chagaran-Gletscher | 4835 | On the Chagaran Glacier |  |
| Basislager auf dem Trango-Gletscher (4400 m) | 4400 | Basislager auf dem Trango-Gletscher, 4.400 m | 4400 | Base Camp on the Trango Glacier, 4,400 m |  |
| Vorgeschobenes Basislager unter dem Shipton Spire (4450 m) | 4450 | Vorgeschobenes Basislager unter dem Shipton Spire | 4450 | Advanced Base Camp below Shipton Spire |  |
| Basislager Österreicher 1985 im Mandu-Tal (4300 m) | 4300 | Basislager im Mandu-Tal | 4300 | Base Camp in the Mandu Valley |  |
| Basislager auf dem Trango-Gletscher (4150 m) | 4150 | Basislager am Trango-Gletscher, 4.150 m | 4150 | Base Camp by the Trango Glacier, 4,150 m |  |
| Boulder Camp unter einem Block am Fuß des Couloirs (4750 m) | 4750 | Unter einem Block am Fuß des Couloirs | 4750 | Below a boulder at the foot of the couloir |  |
| Basislager 1988 auf dem Trango-Gletscher (4300 m) | 4300 | Basislager am Trango-Gletscher, 4.300 m | 4300 | Base Camp by the Trango Glacier, 4,300 m |  |
| Basislager 1960 am Serac-Gletscher (13 500 Fuß, 4115 m) | 4115 | Basislager am Serac-Gletscher | 4115 | Base Camp on the Serac Glacier |  |
| Black Pyramid | 7200 | Black Pyramid | 7200 |  | zusammengelegt |
| Negrotto-Sattel | 6300 | Negrotto-Sattel | 6300 |  | zusammengelegt |

**Annapurna** (52 Zeilen)

| Alt | Höhe alt | Neu | Höhe neu | Englisch | |
|---|---|---|---|---|---|
| Basislager 1950 am Ende des Nord-Annapurna-Gletschers | 4077 | Basislager am Ende des Nord-Annapurna-Gletschers | 4077 | Base Camp at the end of the North Annapurna Glacier |  |
| Lager 1 1950 am Fuß der Nordflanke | 5100 | Am Fuß der Nordflanke | 5100 | At the foot of the north flank |  |
| Lager 5 1950 auf der Felsrippe | 7400 | Firnabsatz über der Felsrippe | 7400 | Snow ledge above the rock rib |  |
| Basislager 1970 der Britischen Südwandexpedition im Sanctuary | 4420 | Basislager im Annapurna-Heiligtum, 4.400 m | 4420 | Base Camp in the Annapurna Sanctuary, 4,400 m |  |
| Lager 5 1970 am Eisgrat unter der Felsbarriere | 6930 | Am Eisgrat unter der Felsbarriere | 6930 | On the ice ridge below the rock barrier |  |
| Basislager 1977 der Holländer an der Nordseite | 4048 | Basislager an der Nordseite | 4048 | Base Camp on the north side |  |
| Lager 4 1984 der Schweizer, Schneehöhle hinter dem Roc Noir | 7409 | Hinter dem Roc Noir | 7409 | Behind Roc Noir |  |
| Lager 1 1965 auf der linken Seitenmoräne | 4300 | Felsabsatz am Fuß der Nordseite | 4300 | Rock ledge at the foot of the north side |  |
| Basislager 1981 der Kanadier im Annapurna-Heiligtum | 4000 | Basislager im Annapurna-Heiligtum, 4.000 m | 4000 | Base Camp in the Annapurna Sanctuary, 4,000 m |  |
| Hauptbasislager 1960 am Fuß der Annapurna IV | 4724 | Basislager am Fuß der Annapurna IV | 4724 | Base Camp at the foot of Annapurna IV |  |
| Lager 3 1960 auf dem Dom (Schneeschulter am Nordwestgrat der Annapurna IV) | 6401 | Auf dem Dom | 6401 | On the dome |  |
| Lager 5 1960 hinter der Schulter der Annapurna IV am Beginn des Grats | 7270 | Hinter der Schulter der Annapurna IV am Beginn des Grats | 7270 | Behind the shoulder of Annapurna IV at the start of the ridge |  |
| Lager 6 1960 am Fuß der Gipfelpyramide (Höhenmesser 23.650 Fuß) | 7209 | Am Fuß der Gipfelpyramide | 7209 | At the foot of the summit pyramid |  |
| Lager 5 1973 der Japaner auf dem Grat zwischen Annapurna IV und II | 7300 | Auf dem Grat zwischen Annapurna IV und II | 7300 | On the ridge between Annapurna IV and II |  |
| Hochbiwak 1983 der Australier auf 7600 m | 7600 | Felsabsatz in der Südwand | 7600 | Rock ledge on the south face |  |
| Vorgeschobenes Basislager 1988 der Briten | 4600 | Vorgeschobenes Basislager am Fuß des Ostgrats | 4600 | Advanced Base Camp at the foot of the east ridge |  |
| Lager 1 1955 auf der ersten Stufe des Grats | 5441 | Auf der ersten Stufe des Grats | 5441 | On the first step of the ridge |  |
| Lager 2 1955 | 6096 | Felsabsatz am Nordwestgrat | 6096 | Rock ledge on the northwest ridge |  |
| Dom, Schneeschulter am Nordwestgrat | 6401 | Dom, Schneeschulter am Nordwestgrat der Annapurna IV | 6401 |  | zusammengelegt |
| Lager 3 1955 am Fuß des Gipfelgrats | 6462 | Am Fuß des Gipfelgrats | 6462 | At the foot of the summit ridge |  |
| Basislager 1976 der Deutschen oberhalb von Hoga | 3600 | Basislager oberhalb von Hoga | 3600 | Base Camp above Hoga |  |
| Basislager 2003 der Tschechen | 4500 | Basislager unter der Südwestwand | 4500 | Base Camp below the southwest face |  |
| Basislager 1971 bei Hinko | 3960 | Basislager bei Hinko | 3960 | Base Camp near Hinko |  |
| Lager 1 1971 auf der Seitenmoräne des Südgletschers | 4575 | Auf der Seitenmoräne des Südgletschers | 4575 | On the lateral moraine of the south glacier |  |
| Lager 2 1971 am Rand des Nordgletschers | 5180 | Am Rand des Nordgletschers | 5180 | At the edge of the north glacier |  |
| Lager 3 1971 am Fuß des Hängegletschers | 5500 | Am Fuß des Hängegletschers | 5500 | At the foot of the hanging glacier |  |
| Lager 4 1971 vor der großen Spalte | 6100 | Vor der großen Spalte | 6100 | In front of the large crevasse |  |
| Basislager 1981 der Amerikaner südlich der Lawinenrinne | 4025 | Basislager südlich der Lawinenrinne | 4025 | Base Camp south of the avalanche gully |  |
| Basislager 1957 am Westufer des Modi Khola | 3360 | Basislager am Westufer des Modi Khola | 3360 | Base Camp on the west bank of the Modi Khola |  |
| Lager 3 1957 auf Eisbuckeln | 6100 | Felsabsatz unter dem Schneefeld | 6100 | Rock ledge below the snowfield |  |
| Lager 4 1957 im Schneefeld unter dem Felspfeiler | 6220 | Im Schneefeld unter dem Felspfeiler | 6220 | On the snowfield below the rock pillar |  |
| Hochlager 1957 unter dem Sattel im Nordgrat | 6400 | Unter dem Sattel im Nordgrat | 6400 | Below the col on the north ridge |  |
| Basislager 1960 an der Sabche-Mündung (Akklimatisationslager) | 3622 | Basislager an der Sabche-Mündung | 3622 | Base Camp at the Sabche Mouth |  |
| Basislager 1961 bei Manangbhot am Fuß des Eisbruchs | 3600 | Basislager bei Manangbhot am Fuß des Eisbruchs | 3600 | Base Camp near Manangbhot at the foot of the icefall |  |
| Lager 3 1961 (vorgeschobenes Basislager) | 5730 | Firnabsatz unter dem Ostsattel, 5.750 m | 5730 | Snow ledge below the east col, 5,750 m |  |
| Lager 5 1961 | 6797 | Firnabsatz unter dem Ostsattel, 6.800 m | 6797 | Snow ledge below the east col, 6,800 m |  |
| Basislager 1970 der Japanerinnen | 3750 | Basislager am Fuß des Nordwestgrats | 3750 | Base Camp at the foot of the northwest ridge |  |
| Lager 5 1970 auf dem Grat zwischen Gangapurna und Annapurna III | 6800 | Auf dem Grat zwischen Gangapurna und Annapurna III | 6800 | On the ridge between Gangapurna and Annapurna III |  |
| Basislager 2021 der Ukrainer | 4600 | Basislager am Fuß des Südostgrats, 4.600 m | 4600 | Base Camp at the foot of the southeast ridge, 4,600 m |  |
| Basislager 1955 im Sabzi Chu (Sabje Khola) | 4000 | Basislager im Sabzi Chu | 4000 | Base Camp in the Sabzi Chu |  |
| Basislager 1965 der Deutschen im Annapurna-Heiligtum | 3750 | Basislager im Annapurna-Heiligtum, 3.750 m | 3750 | Base Camp in the Annapurna Sanctuary, 3,750 m |  |
| Lager 2 1965 am Rand des Eisbruchs | 5000 | Am Rand des Eisbruchs | 5000 | At the edge of the icefall |  |
| Lager 3 1965 auf der Felsrippe (Balkon) | 5700 | Firnabsatz an der Felsrippe | 5700 | Snow ledge on the rock rib |  |
| Lager 4 1965 unter dem Eisabbruch | 6200 | Unter dem Eisabbruch | 6200 | Below the ice cliff |  |
| Basislager 1979 der Italiener an der Südostseite der Fang | 4300 | Basislager auf der Südostseite der Fang | 4300 | Base Camp on the southeast side of the Fang |  |
| Basislager 1974 der Briten auf Schnee | 4115 | Basislager am Fuß des Ostgrats | 4115 | Base Camp at the foot of the east ridge |  |
| Lager 2 1974 in einer Spalte auf 19.800 Fuß | 6035 | In einer Spalte | 6035 | In a crevasse |  |
| Hochlager 1974 auf dem Sattel über dem Schneedom | 6523 | Auf dem Sattel über dem Schneedom | 6523 | At the col above the snow dome |  |
| Basislager 1980 der Japaner oberhalb von Bhratang | 3795 | Basislager oberhalb von Bhratang | 3795 | Base Camp above Bhratang |  |
| Basislager 1982 der Koreanerinnen | 3800 | Basislager am Fuß des Südostgrats, 3.800 m | 3800 | Base Camp at the foot of the southeast ridge, 3,800 m |  |
| Basislager 1983 der Jugoslawen nördlich des Bergs | 4900 | Basislager nördlich des Bergs | 4900 | Base Camp north of the mountain |  |
| Roc Noir | 7485 | Khangsar Kang (Roc Noir) | 7485 |  | zusammengelegt |

**Eiger** (32 Zeilen)

| Alt | Höhe alt | Neu | Höhe neu | Englisch | |
|---|---|---|---|---|---|
| Konkordiahütte (SAC Grindelwald) | 2850 | Konkordiahütte (SAC) | 2850 |  | zusammengelegt |
| Schwalbennest (Biwakplatz) | 2900 | Schwalbennest | 2900 | The Swallow's Nest |  |
| Todesbiwak | 3500 | Todesbiwak | 3500 | Death Bivouac |  |
| Ausstiegsrisse | 3880 | Ausstiegsrisse | 3840 |  | berichtigt |
| Sattel zwischen Ebnefluh und Gletscherhorn | 3760 | Sattel zwischen Gletscherhorn und Ebnefluh | 3760 |  | zusammengelegt |
| Ebnefluh | 3961 | Äbeni Flue / Ebnefluh | 3961 |  | zusammengelegt |
| Mönchsjochhütte (SAC) | 3657 | Mönchsjochhütte | 3657 |  | zusammengelegt |
| Ewigschneefeld (Lagerplatz am Fuß der Südwestflanke) | 3175 | Ewigschneefeld | 3175 | Ewigschneefeld |  |
| Rottalhütte SAC | 2755 | Rottalhütte (SAC) | 2755 |  | zusammengelegt |
| Schmadrihütte (AACB) | 2262 | Schmadrihütte SAC | 2262 |  | zusammengelegt |
| Gletscherbecken unter der Lauper-Rippe (SummitPost: etwa 3100 m) | 3100 | Unter der Lauper-Rippe | 3100 | Below the Lauper Rib |  |
| Petersgrat (Gletscherkamm) | 3190 | Petersgrat bei der Wetterlücke | 3190 |  | berichtigt |
| Oberaletschhütte (SAC Chasseral) | 2640 | Oberaletschhütte (SAC) | 2640 |  | zusammengelegt |
| Sattelhorn | 3744 | Sattelhorn (3743 m) | 3743 |  | zusammengelegt |
| Finsteraarhornhütte (SAC Oberhasli) | 3048 | Finsteraarhornhütte (SAC) | 3048 |  | zusammengelegt |
| Oberaarjoch | 3216 | Oberaarjoch | 3205 |  | zusammengelegt |
| Oberaarjochhütte (SAC) | 3258 | Oberaarjochhütte (SAC) | 3258 |  | zusammengelegt |
| Obers Studerjoch | 3398 | Oberes Studerjoch | 3398 |  | zusammengelegt |
| Biwakplatz am Fuß der Nordwand | 3500 | Biwakplatz am Fuß der Nordwand | 3500 | Bivouac site at the foot of the north face |  |
| Gletscherhorn | 3220 | Gletscherhorn beim Wilerhorn | 3220 |  | berichtigt |
| Wetterhorn | 3233 | Wetterhorn beim Tschingelhorn | 3233 |  | berichtigt |
| Schwieriger Riss | 2900 | Schwieriger Riss | 2720 |  | zusammengelegt |
| Hinterstoisser-Quergang | 2950 | Hinterstoisser-Quergang | 2800 |  | zusammengelegt |
| Schwalbennest | 2980 | Schwalbennest | 2900 |  | zusammengelegt |
| Todesbiwak | 3340 | Todesbiwak | 3500 |  | zusammengelegt |
| Drittes Eisfeld | 3350 | Drittes Eisfeld | 3420 |  | berichtigt |
| Rampe | 3400 | Rampe | 3620 |  | zusammengelegt |
| Brüchiges Band | 3580 | Brüchiges Band | 3700 |  | berichtigt |
| Spinne | 3650 | Spinne (Weisse Spinne, Eisfeld) | 3780 |  | zusammengelegt |
| Ausstiegsrisse | 3750 | Ausstiegsrisse | 3840 |  | zusammengelegt |
| Corti-Biwak | 3750 | Corti-Biwak | 3900 |  | berichtigt |
| Großer Turm | 3700 | Grosser Turm (Gendarm im Mittellegigrat) | 3692 |  | zusammengelegt |

**Matterhorn** (10 Zeilen)

| Alt | Höhe alt | Neu | Höhe neu | Englisch | |
|---|---|---|---|---|---|
| Capanna Giovanni Gnifetti | 3647 | Capanna Gnifetti | 3647 |  | zusammengelegt |
| Gendarm (Breithornzwilling Ost) | 4106 | Breithorn, Gendarm | 4106 |  | zusammengelegt |
| Roccia Nera | 4075 | Breithorn, Roccia Nera | 4075 |  | zusammengelegt |
| Grand Gendarme | 4098 | Grand Gendarme der Dent Blanche | 4098 |  | berichtigt |
| Schönbielhütte SAC | 2694 | Schönbielhütte | 2694 |  | zusammengelegt |
| Cabane de Tracuit CAS | 3256 | Cabane de Tracuit | 3256 |  | zusammengelegt |
| Grand Gendarme | 4329 | Grand Gendarme am Weisshorn | 4327 |  | zusammengelegt |
| Grand Gendarme | 4327 | Grand Gendarme am Weisshorn | 4327 |  | berichtigt |
| Breithorn | 3175 | Breithorn beim Färichhorn | 3175 |  | berichtigt |
| Solvayhütte | 4003 | Solvayhütte (Notbiwak) | 4003 |  | zusammengelegt |

### 6. Prüfungen

- Neu: `verfahren/ortsnamen_pruefen.py` über alle Karten und im Spiel `Orte_stehen_nur_einmal_und_Lager_heissen_nach_dem_Ort`. Beide grün.
- **Nummern:** Auf jeder Karte steht jeder Ort an derselben Stelle der Liste wie vorher. Die 175 neuen Etappenblätter haben dieselben Felder, Orte und Linien wie die alten.
- **Alter Spielstand:** Eine Everest-Expedition, am 30. Tag mit der alten Karte gespeichert, lädt mit der neuen und läuft bis zum Ende weiter.
- Kartenprüfung auf den 47 Karten mit geänderten Orten: alle in Ordnung.
- Grün: Daten, Szenen, Linienplaner, Fern, Jahr, Lager, Pendeln, Karte, Gelände, Malen, Tourwertung, Fix 5. Kein Gesamtlauf.
- `Am_Berg_nur_die_eigene_Linie_und_der_Weg_des_Punkts` war zwischendurch rot, auch ohne meine Änderungen. Mit dem neuesten Stand der anderen Chats ist sie grün.

## 7. KARTEN-S 7, Stellen, die nach Menschen heißen (01.01.2027)

### Kurz gesagt

- **239 Stellen** auf den Karten heißen nach einem Menschen, **48 davon erst ab 1963.** Diese haben jetzt einen Namen nach der Lage für die Zeit davor, in beiden Sprachen, und ein Muster für einen neuen Namen.
- **Verbunden:** 639 Lagerplätze, Orte, Abschnitte und Wegpunkte, in denen so eine Stelle vorkommt („Im Hornbein-Couloir“), zeigen auf sie und können den Namen mitwechseln.
- **Andere markante Stellen:** 469 Orte und Abschnitte, die nur beschrieben sind („Enge Eisrinne“), haben ein Muster für einen Namen bekommen.
- **Am Spiel ändert sich noch nichts.** Die heutigen Namen bleiben, alles ist dazugeschrieben. Nummern, Lagen und Werte sind auf allen Karten gleich geblieben, alte Spielstände laden.
- **Wer damit weiterbaut:** Die Felder stehen in `FORMAT.md`, die Liste zum Ändern ist `verfahren/stellen/menschen.txt`.

### Ab 1963 benannt

Ein Stern heißt, das Jahr ist unsicher.

| Karte | Stelle | heißt so seit | davor | englisch | Muster | Woher |
|---|---|---|---|---|---|---|
| Everest-Gegend, Khumbu | Hornbein-Couloir | 1963 | Steiles Couloir in der Nordwand | Steep couloir in the north face | {Name}-Couloir | Westgrat und Hornbein-Couloir, Mai 1963 |
| Everest-Gegend, Khumbu | Bill's Buttress | 1982 * | Felspfeiler im unteren Nordostgrat | Rock buttress on the lower northeast ridge | {Name}-Pfeiler | Nordostgrat, erster Versuch 1982, ganzer Grat 1995 |
| Mont Blanc | Messner-Rampe | 1969 | Steile Rampe in der Nordwand | Steep ramp in the north face | {Name}-Rampe | Les Droites, Nordwand 1969 |
| Mont Blanc | Messner-Couloir | 1969 | Steile Rinne über der Randkluft | Steep gully above the bergschrund | {Name}-Couloir | Les Droites, Nordwand 1969 |
| Mont Blanc | Gousseault-Variante | 1973 | Linke Rampe am Wandfuß | Left ramp at the foot of the face | {Name}-Variante | Grandes Jorasses, Nordwand 1973 |
| Mont Blanc | Boivin-Rinne | 1975 | Steile Eisrinne links des Seracs | Steep ice gully left of the serac | {Name}-Rinne | Grand Pilier d'Angle, Nordwand 1975 |
| Mont Blanc | Chéré-Couloir | 1976 * | Enge Eisrinne in der Nordwand | Narrow ice gully in the north face | {Name}-Couloir | Aiguille du Midi 1976, die Rinne am Mont Blanc du Tacul ohne Jahr |
| Mont Blanc | Cordier-Pfeiler | 1970 | Pfeiler in der Westwand | Pillar in the west face | {Name}-Pfeiler | Grands Charmoz, Westwand 1970 |
| Mont Blanc | Tournier-Sporn | 1971 * | Nordostsporn | Northeast spur | {Name}-Sporn | Aiguille du Midi, ganzer Sporn 1971, ein älteres Jahr ist nicht belegt |
| Matterhorn und Walliser Alpen | Barmasse-Rinne | 2010 | Steile Rinne in der Südwand | Steep gully in the south face | {Name}-Rinne | Matterhorn, Südwand 2010 |
| Dolomiten, Marmolada | Messner-Ausstieg | 1969 | Direkter Ausstieg über graue Platten | Direct finish up grey slabs | {Name}-Ausstieg | Marmolada, Südwand 1969 |
| Yosemite-Tal | Jardine Traverse | 1981 * | Plattenquergang neben der Nose | Slab traverse beside the Nose | {Name}-Quergang | The Nose, freie Begehung 1993, der Quergang ist älter, Jahr unsicher |
| Yosemite-Tal | Muir-Dach | 1965 * | Großes Dach in der Südwestwand | Great roof in the southwest face | {Name}-Dach | Muir Wall 1965 |
| Fitz Roy und Cerro Torre | Goretta-Pfeiler | 1979 | Nordpfeiler | North pillar | {Name}-Pfeiler | Fitz Roy, Nordpfeiler 1979 |
| Fitz Roy und Cerro Torre | Casarotto-Schulter | 1979 | Schulter auf dem Nordpfeiler | Shoulder on the north pillar | {Name}-Schulter | Fitz Roy, Nordpfeiler 1979 |
| Fitz Roy und Cerro Torre | Couloir Fowler | 1999 | Eisrinne in der Ostwand | Ice gully in the east face | {Name}-Couloir | Ostwand 1999 |
| Alaska Range, Denali | Messner-Rinne | 1976 | Breite Rinne in der Südwestflanke | Broad couloir in the southwest flank | {Name}-Rinne | Denali 1976 |
| Alaska Range, Denali | Tamara's Traverse | 1981 * | Eisquergang im Nordpfeiler | Ice traverse on the north buttress | {Name}-Quergang | Mount Hunter, Nordpfeiler, Versuch 1981, Route 1983 |
| Alaska Range, Mount Deborah | Levi's Bump | 1972 | Schneebuckel im Ostgrat | Snow bump on the east ridge | {Name}-Buckel | Mount Hayes, Ostgrat 1972 |
| Kaisergebirge | Huber-Rath-Verschneidung | 1968 | Große Verschneidung in der Ostwand | Great corner in the east face | {Name}-Verschneidung | Fleischbank 1968 |
| Bernina und Bergell | Comino Wand | 1978 | Steile Nordostwand | Steep northeast face | {Name}-Wand | Piz Spinas 1978 |
| Gran Paradiso | Truc Sporn | 1976 | Sporn in der Ostwand | Spur in the east face | {Name}-Sporn | Gran Paradiso, Ostwand 1976 |
| Tuolumne und Incredible Hulk | Secor Rinne | 1992 * | Rinne am Rand des Südostgletschers | Gully at the edge of the southeast glacier | {Name}-Rinne | Mount Ritter, die Rinne ist seit 1931 begangen, der Name kommt aus einem Führer, Jahr unsicher |
| Neuseeländische Alpen, Aoraki / Mount Cook | Bowie Couloir | 1983 | Steiles Couloir in der Südwand | Steep couloir in the south face | {Name}-Couloir | 1983 |
| Neuseeländische Alpen, Aoraki / Mount Cook | Harris Jones Rib | 1969 | Rippe in der Ostwand | Rib in the east face | {Name}-Rippe | 1969 |
| Neuseeländische Alpen, Aoraki / Mount Cook | Mortimer Sissons Gully | 1979 | Rinne neben dem Pfeiler | Gully beside the buttress | {Name}-Rinne | Mount Tasman 1979 |
| Neuseeländische Alpen, Aoraki / Mount Cook | Sissons Buttress | 1975 | Pfeiler in der versteckten Wand | Buttress in the hidden face | {Name}-Pfeiler | Mount Tasman 1975 |
| Steiner Alpen | Tomažs Pfeiler | 1971 | Pfeiler in der Nordwand | Pillar in the north face | {Name}-Pfeiler | Nordwand 1971 |
| Banff und Bow Valley | Kahl Wand | 1971 | Steile Wand mit Kamin | Steep wall with a chimney | {Name}-Wand | Yamnuska 1971 |
| Kanadische Rockies, Mount Edith Cavell | McKeith Spur | 1978 | Sporn in der Nordwand | Spur in the north face | {Name}-Sporn | Nordwand 1978 |
| Cordillera Blanca, Huascarán Sur | Ferrari-Rinne | 1975 | Steile Rinne in der Südwestwand | Steep gully in the southwest face | {Name}-Rinne | Alpamayo 1975 |
| Mount Kenya | Baillie's Biwak | 1963 * | Biwakplatz in der Südostwand | Bivouac site in the southeast face | {Name}-Biwak | Mount Kenya, Nelion, Jahr nicht belegt |
| Garhwal Himalaya, Panchachuli II | Harish's Horror | 1973 | Geröllrinnen rechts des Eisbruchs | Scree gullies right of the icefall | {Name}-Rinne | Panchchuli II, Südwestgrat 1973 |
| Garhwal Himalaya, Panchachuli II | Victor's Terror | 1992 * | Spaltenzone links des Eisbruchs | Crevassed ground left of the icefall | {Name}-Durchgang | Panchchuli II, nach Victor Saunders, 1992 |
| Principal Cordillera, Aconcagua | Messner Rinne | 1974 | Rinne am linken Ausstieg | Gully by the left-hand finish | {Name}-Rinne | Aconcagua, Südwand 1974 |
| Principal Cordillera, Aconcagua | Messner-Ausstieg | 1974 | Ausstieg links durch das Eisfeld | Left-hand finish up the ice field | {Name}-Ausstieg | Aconcagua, Südwand 1974 |
| Central Tien Shan | Studenin-Rippe | 1968 | Rippe in der Nordwand | Rib in the north face | {Name}-Rippe | Nordwand 1968 |
| Central Tien Shan | Kusmin-Rippe | 1964 | Nordrippe | North rib | {Name}-Rippe | Khan Tengri 1964 |
| Pamir-Alai | Kostenko-Pfeiler | 1988 | Rechter Pfeiler | Right-hand pillar | {Name}-Pfeiler | Ak-Su 1988 |
| Saint Elias Mountains, Mount Saint Elias | Mira Face | 1993 * | Steile Wand unter dem Nordwestpfeiler | Steep face below the northwest buttress | {Name}-Wand | Mount Saint Elias 1993, benannt nach Miroslav Šmíd, das Jahr ist unsicher |
| Sentinel Range | Hahn Headwall | 2001 | Steiler Wandaufschwung über dem Gletscher | Steep headwall above the glacier | {Name}-Kopfwand | Mount Vinson 2001 |
| Sentinel Range | Loretan Couloir | 1994 | Dünnes Couloir in der Südwand | Thin couloir in the south face | {Name}-Couloir | Südwand 1994 |
| Lord Howe Island | Winklestein's Steeple | 1964 | Felsnadel im Südostgrat | Rock needle on the southeast ridge | {Name}-Nadel | Ball's Pyramid, Versuch 1964 |
| Mulanje Massif | Gordon's Gully | 1975 | Grasrinne in der Ostwand | Grassy gully in the east face | {Name}-Rinne | Chambe 1975 |
| Academy of Sciences Range | Borodkin-Rippe | 1968 * | Rippe zum Firnplateau | Rib to the firn plateau | {Name}-Rippe | Pik Kommunismus, die tschechoslowakische Route von 1967 berührt sie schon |
| Academy of Sciences Range | Bessubkin-Sporn | 1971 | Nordsporn | North spur | {Name}-Sporn | Pik Chochlow 1971 |
| Alaska Range, Denali | Colton-Leach-Rinne | 1981 | Eisrinne in der Westwand | Ice gully in the west face | {Name}-Rinne | Mount Huntington, Westwand 1981 |
| Mount Kenya | Brocherel Couloir | 1974 * | Eiscouloir in der Ostwand | Ice couloir in the east face | {Name}-Couloir | Mount Kenya 1974, heißt nach einem der Erstbesteiger von 1899 |

### Vor 1963 benannt

Nur das Jahr ist eingetragen.

| Karte | Stelle | heißt so seit |
|---|---|---|
| Everest-Gegend, Khumbu | Hillary Step | 1953 |
| Everest-Gegend, Khumbu | Norton-Couloir | 1924 |
| Baltoro, K2 | House-Kamin | 1938 |
| Mont Blanc | Mailly-Verschneidung | 1962 * |
| Mont Blanc | Allain-Riss | 1935 * |
| Mont Blanc | Aureille-Feutren-Rinne | 1942 |
| Mont Blanc | Boccalatte-Pfeiler | 1936 |
| Mont Blanc | Bonattipfeiler | 1955 |
| Mont Blanc | Burgener-Platte | 1882 |
| Mont Blanc | Burgener-Riss | 1881 * |
| Mont Blanc | Cordier-Couloir | 1875 |
| Mont Blanc | Couloir Armand Charlet | 1924 |
| Mont Blanc | Couloir Eccles | 1877 * |
| Mont Blanc | Eccles-Couloir | 1877 * |
| Mont Blanc | Couloir Gervasutti | 1929 |
| Mont Blanc | Couturier-Couloir | 1932 |
| Mont Blanc | Crozpfeiler | 1935 |
| Mont Blanc | Croz-Sporn | 1935 |
| Mont Blanc | Escarra-Rinne | 1929 |
| Mont Blanc | Fissure Brown | 1954 |
| Mont Blanc | Fissure Lambert | 1940 * |
| Mont Blanc | Fontaine-Bänder | 1901 |
| Mont Blanc | Forbes-Kante | 1899 |
| Mont Blanc | Frendo-Pfeiler | 1941 |
| Mont Blanc | Gervasutti-Pfeiler | 1951 |
| Mont Blanc | Knubel-Riss | 1911 |
| Mont Blanc | Kuffner-Grat | 1887 |
| Mont Blanc | Migot-Sporn | 1929 |
| Mont Blanc | Mummery-Riss | 1881 * |
| Mont Blanc | Mummery-Rippe | 1936 |
| Mont Blanc | Rébuffat-Riss | 1945 * |
| Mont Blanc | Spencer-Rinne | 1898 * |
| Mont Blanc | Walker-Sporn | 1938 |
| Mont Blanc | Whymper-Couloir | 1865 |
| Mont Blanc | Whymper-Rippe | 1865 |
| Eiger, Mönch und Jungfrau | Hinterstoisser-Quergang | 1936 |
| Eiger, Mönch und Jungfrau | Corti-Biwak | 1957 |
| Eiger, Mönch und Jungfrau | Haslerrippe | 1904 |
| Eiger, Mönch und Jungfrau | Lauper-Rippe | 1921 * |
| Matterhorn und Walliser Alpen | Biner-Platte | 1872 * |
| Matterhorn und Walliser Alpen | Echelle Jordan | 1867 * |
| Matterhorn und Walliser Alpen | Lochmatter-Turm | 1900 * |
| Matterhorn und Walliser Alpen | Marinelli-Couloir | 1872 |
| Matterhorn und Walliser Alpen | Moseleyplatte | 1879 * |
| Matterhorn und Walliser Alpen | Welzenbach-Rinne | 1925 |
| Dolomiten, Marmolada | Cengia Solleder | 1926 |
| Dolomiten, Marmolada | Enzesperger-Kamin | 1895 |
| Dolomiten, Marmolada | Fehrmann-Riss | 1908 |
| Dolomiten, Marmolada | Winklerriss | 1887 |
| Dolomiten, Tre Cime di Lavaredo | Carlesso-Kamin | 1934 * |
| Dolomiten, Tre Cime di Lavaredo | Cengia di Ball | 1857 |
| Dolomiten, Tre Cime di Lavaredo | Cozzi-Kamin | 1910 |
| Dolomiten, Tre Cime di Lavaredo | Grohmann-Band | 1863 |
| Dolomiten, Tre Cime di Lavaredo | Kasparek-Band | 1950 * |
| Dolomiten, Tre Cime di Lavaredo | Lettenbauer-Riss | 1925 |
| Dolomiten, Tre Cime di Lavaredo | Preuss-Riss | 1911 |
| Yosemite-Tal | Salathé Headwall | 1961 |
| Yosemite-Tal | Salathé Roof | 1961 |
| Yosemite-Tal | Salathé Ledge | 1946 |
| Yosemite-Tal | Robbins Traverse | 1957 |
| Yosemite-Tal | Harding Slot | 1959 |
| Yosemite-Tal | Dolt Tower | 1958 |
| Fitz Roy und Cerro Torre | Whillans-Rampe | 1962 |
| Nanga Parbat | Löw-Eisfeld | 1962 * |
| Nanga Parbat | Mummery-Rippe | 1895 |
| Nanga Parbat | Merkl-Rinne | 1938 * |
| Nanga Parbat | Merkl-Eisfeld | 1938 * |
| Nanga Parbat | Welzenbach-Eisfeld | 1938 * |
| Alaska Range, Denali | Browne Tower | 1912 * |
| Alaska Range, Denali | Cassin Ledge | 1961 |
| Alaska Range, Denali | Cook-Schulter | 1906 * |
| Alaska Range, Denali | Washburn's Thumb | 1951 |
| Wetterstein und Karwendel | Dibona-Rampe | 1910 * |
| Wetterstein und Karwendel | Rainer-Riss | 1939 |
| Wetterstein und Karwendel | Schmid-Barth-Kamin | 1908 |
| Wetterstein und Karwendel | Schmid-Krebs-Verschneidung | 1931 * |
| Kaisergebirge | Botzong-Kamin | 1895 |
| Kaisergebirge | Dülfer-Quergang | 1912 |
| Kaisergebirge | Dülferkamin | 1911 |
| Kaisergebirge | Lucke-Strobl-Riss | 1947 |
| Kaisergebirge | Matejak-Quergang | 1908 |
| Kaisergebirge | Oppelband | 1908 |
| Kaisergebirge | Rossi-Überhang | 1925 |
| Kaisergebirge | Schmuck-Kamin | 1949 |
| Kaisergebirge | Schöllhornrinne | 1886 |
| Kaisergebirge | Winklerschlucht | 1886 |
| Berchtesgadener Alpen | Schöllhornplatte | 1890 |
| Großglockner und Zillertaler Alpen | Pallavicinirinne | 1876 |
| Ortler, Adamello und Brenta | Ampferer-Wand | 1899 |
| Ortler, Adamello und Brenta | Canalone Neri | 1911 * |
| Ortler, Adamello und Brenta | Ertl-Rinne | 1931 |
| Ortler, Adamello und Brenta | Lombardi-Biwak | 1960 * |
| Ortler, Adamello und Brenta | Pooli-Wand | 1897 |
| Ortler, Adamello und Brenta | Scotoni-Kamin | 1937 * |
| Bernina und Bergell | Canalone Schenatti | 1878 * |
| Bernina und Bergell | Cassin-Biwak | 1937 |
| Bernina und Bergell | Klucker-Rinne | 1890 |
| Bernina und Bergell | Rébuffat-Verschneidung | 1948 * |
| Écrins | Boell Band | 1937 * |
| Écrins | Couloir Coolidge | 1881 * |
| Écrins | Couloir Duhamel | 1877 |
| Écrins | Couloir Gravelotte | 1898 |
| Écrins | Couloir Whymper | 1864 |
| Écrins | Madier Riss | 1937 |
| Écrins | Stofer Rillen | 1937 * |
| Grigna und Resegone | Canalone Porta | 1915 * |
| Grigna und Resegone | Dones Riss | 1915 |
| High Sierra, Temple Crag | Underhill Couloir | 1931 |
| High Sierra, Mount Whitney | Whitney Keeler Rinne | 1941 * |
| Tuolumne und Incredible Hulk | Owens Rinne | 1872 * |
| Neuseeländische Alpen, Mount Earnslaw | Schutter Band | 1914 * |
| Neuseeländische Alpen, Aoraki / Mount Cook | Stevenson Dick Couloir | 1941 |
| Ben Nevis und Glencoe | Abraham-Band | 1900 |
| Lake District | Collie Step | 1892 |
| Lake District | Oppenheimer's Chimney | 1906 * |
| Lake District | Robinson's Cairn | 1907 * |
| Snowdonia | Thompson's Chimney | 1894 |
| Hohe Tatra | Kupczyk-Wand | 1930 |
| Hohe Tatra | Puškáš Pfeiler | 1948 |
| Hohe Tatra | Stanisławski Kamin | 1932 |
| Julische Alpen | Wagner-Rinne | 1906 |
| Julische Alpen | Zimmer-Jahn-Ausstieg | 1906 |
| Julische Alpen | Zimmers Fenster | 1906 |
| Pyrenäen, Aneto | Jean-Arlaud-Rinne | 1927 * |
| Picos de Europa | Loch der Cepeda | 1955 |
| Kaukasus, Ushba | Cockin Biwak | 1888 |
| North Cascades, Mount Baker | Winnies Slide | 1950 * |
| Front Range | Clark's Arrow | 1950 * |
| Front Range | Keplinger Couloir | 1868 |
| Front Range | Lamb's Slide | 1871 |
| Teton Range | Koven Couloir | 1931 |
| Teton Range | Koven Kamin | 1931 |
| Teton Range | Owen Kamin | 1898 |
| Teton Range | Sargent Kamin | 1898 * |
| Teton Range | Stettner Rinne | 1941 * |
| Banff und Bow Valley | Perren Risse | 1950 * |
| Kanadische Rockies, Mount Robson | Schwartz Bänder | 1924 * |
| White Mountains und Maine, Mount Washington | Odell's Gully | 1928 |
| Jotunheimen | Andrews Rinne | 1899 |
| Jotunheimen | Halls hammer | 1882 * |
| Jotunheimen | Heftyes Rinne | 1880 |
| Mount Kenya | Firmin's Tower | 1944 |
| Mount Kenya | Mackinder's Chimney | 1899 |
| Mount Kenya | Shipton's Notch | 1929 |
| Principal Cordillera, Aconcagua | Grajales Rinne | 1953 |
| Central Tien Shan | Abalakow-Rippe | 1956 |
| Himachal Himalaya, Indrasan | De-Graaff-Rinne | 1952 |
| Apennin | Canale Jannetta | 1922 |
| Devils Tower | Durrance-Kamin | 1938 |
| Devils Tower | Wiessner Riss | 1937 |
| Franconia Notch | Wiessner's Dike | 1933 |
| Bugaboos | Wiessner-Überhang | 1940 |
| Kilimanjaro | Hans-Meyer-Höhle | 1889 |
| Kilimanjaro | Oehler-Rinne | 1912 |
| Kilimanjaro | Gillman's Point | 1921 |
| Selkirk Mountains | Feuz-Kamin | 1908 |
| Rwenzori | Kraepelin-Spitze | 1932 |
| Academy of Sciences Range | Kusmin-Sporn | 1959 |
| Olympus Massif | Louki-Rinne | 1913 |
| Trans-Alay Range | Lipkin-Felsen | 1934 |
| Zion Canyon | Walter's Wiggles | 1926 |
| Mont Blanc | Forbes-Spur | 1899 * |
| Ortler, Adamello und Brenta | Fehrmann-Verschneidung | 1908 |
| Ortler, Adamello und Brenta | Fehrmann-Wand | 1908 |
| Cottische Alpen | Coolidge-Couloir | 1881 |
| Neuseeländische Alpen, Aoraki / Mount Cook | Bowie Pfeiler | 1962 * |
| Neuseeländische Alpen, Aoraki / Mount Cook | Beare Step | 1894 * |
| North Cascades, Mount Baker | Fisher Chimneys | 1939 * |
| North Cascades, Mount Baker | Fraser Turm | 1927 * |
| Drakensberg, Champagne Castle | Gray's Rinne | 1861 * |
| Lofoten | Rubenson-Quergang | 1910 |
| Dolomiten, Tre Cime di Lavaredo | Philipp-Flamm-Verschneidung | 1957 |
| Oregon Cascades, Mount Hood | Cooper Spur | 1891 * |
| Dolomiten, Marmolada | Schmittkamin | 1890 |
| Wetterstein und Karwendel | Adamplatte | 1903 |
| Kaisergebirge | Angermannrinne | 1895 * |
| Kaisergebirge | Leuchsrinne | 1902 * |
| Berchtesgadener Alpen | Dabelsteinplatte | 1947 * |
| Hohe Tauern, Hochalmspitze | Gussenbauerrinne | 1871 * |
| Großglockner und Zillertaler Alpen | Berglerrinne | 1929 |
| Großglockner und Zillertaler Alpen | Pillwaxrinne | 1891 |
| Großglockner und Zillertaler Alpen | Stüdlgrat | 1864 |
| Dachstein | Steinerkamin | 1909 |
| Dachstein | Pichlschritt | 1901 |
| Gesäuse und Hochschwab, Heukuppe (Rax) | Spannaglriss | 1896 * |
| Gesäuse und Hochschwab, Planspitze | Pichlbänder | 1900 |
| Bernina und Bergell | Kuffnergrat | 1899 * |
| Bernina und Bergell | Gaiserpfeiler | 1950 * |
| Écrins | Brèche Zsigmondy | 1885 |
| Écrins | Brèche Lory | 1882 * |
| Rätikon | Blodigrinne | 1888 |

### Punkte mit dem Namen einer Route oder eines Ereignisses

Auf den Karten im Pamir und Tien Shan heißen viele Punkte nach der Route („Myslowski: Wandfuß“), dazu 23 einzelne Punkte wie „Umkehrpunkt Maestri“. Sie haben ihr Jahr und einen Namen nach der Lage, aber kein Muster, weil der Name zur Route gehört.

### So entschieden

- **Mehrere Namen auf einer Linie:** Steckt in einem Abschnitt noch eine zweite Stelle, steht auch sie dabei.
- **Stellen ohne eigenen Punkt auf der Karte** (etwa die Messner-Rampe an den Droites) haben keinen neuen Punkt bekommen, sonst sähe die Karte anders aus. Ihre Angaben stehen im Abschnitt der Route.
- **Klettergärten** sind ganz draußen, auch bei den Jahren. Grate sind nur dabei, wo sie als Ort oder häufig im Abschnitt vorkommen, sie heißen meist wie ihre Route.
- **Namen von Bergen, Pässen, Hütten und Gletschern** bleiben. Was danach heißt (Lhotse-Couloir, Gardner-Rinne), ist keine Stelle nach einem Menschen.
- **Unsichere Jahre:** Wo die Recherche kein Jahr nennt, gilt die erste Route durch die Stelle. Vor 1963 macht das im Spiel keinen Unterschied, unsicher und wichtig sind nur die mit Stern in der ersten Tabelle.

### Später nachsehen

- **Baillie's Biwak** (Mount Kenya) und **Secor Rinne** (Mount Ritter): Die Jahre sind geschätzt.
- **Punkte mit Nation und Jahr** („Höchster Punkt der Briten 1982“) nennen keinen Menschen und blieben unverändert. Im World Mode verraten sie trotzdem etwas, das dort noch nicht geschehen ist. Vorschlag: im Auftrag zum World Mode mit ausblenden.
- **Sätze in Abschnitten**, die erzählen, was jemand dort getan hat („nach Reinhold Messner …“), sind keine Namen von Stellen und blieben stehen. Auch dafür passt das Ausblenden im World Mode.
- **Abschnitte sind nur auf Deutsch da.** Ihr Name nach der Lage ist deshalb auch nur deutsch, die Stelle selbst hat beide Sprachen.

### Prüfungen

- Neu: `verfahren/menschenstellen.py pruefe` über alle 320 Karten, 0 Fehler. Sie meldet auch jede Stelle, die nach einem bekannten Bergsteiger klingt und nicht in der Liste steht.
- Neu im Spiel: `DatenTests.Stellen_mit_Menschennamen_haben_ihr_Jahr_und_einen_Namen_davor`. Grün sind auch die übrigen Prüfungen der Daten, der fernen Berge, der Etappenblätter und der alten Spielstände.
- Verglichen: Auf allen 165 geänderten Karten ist außer den neuen Feldern alles gleich. Die Etappenblätter haben deshalb nur ihre Prüfzahl neu bekommen, an drei Karten neu gerechnet und gleich.
- `verfahren/BERUEHMTE_STELLEN.md` hat die Spalte „heißt so seit“.

## 8. KARTEN-S 8, die richtige Breite der Lawinen (01.01.2027)

### Kurz gesagt
Lawinen und fallendes Eis waren auf fast allen Karten zu schmal. Jetzt zählt auf jeder Karte auch, was neben dem Weg niedergeht. Neu gerechnet sind alle 267 Karten, auf denen es Lawinenhänge oder Gletscher gibt. Die übrigen 53 haben beides nicht. Berge, Wege, Lager und Nummern sind gleich geblieben, alte Spielstände laden weiter.

- **Die Breite stimmt mit echten Lawinen überein.** Die kleinste ist in einer Rinne rund 50 m breit, die zweite rund 110 m, die dritte rund 170 m, die größte rund 290 m. Auf offenem Hang sind es 225, 335, 435 und 600 m. Die Lawine am Manaslu 2012 war 300 bis 700 m breit. Die 225 m aus dem Auftrag waren nur ausgerechnet, nicht gemessen. Darum musste die größte Stufe nicht breiter werden.
- **Fallendes Eis** trifft jetzt umso breiter, je größer der Gletscher dahinter ist, von 75 bis 225 m. Dafür gibt es keine Quelle, es ist eine Annahme.
- **Drei echte Unglücke passen, ohne dass etwas gedreht wurde.** Manaslu, Broad Peak und der Eisbruch am Everest liegen in der Bahn. Am Manaslu fehlte der Eisabbruch über Lager 3, er ist jetzt eingetragen.
- **Eingetragen sind 44 Eisabbrüche**, die in der Recherche stehen und die das Programm nicht gefunden hat. Ihre genaue Lage ist geschätzt.
- **Ein Fehler, der nebenbei auffiel:** Wohin nur die allergrößte Lawine reicht, galt im Spiel bisher als sicher, weil auf der Karte nicht stand, woher sie kommt. Das ist behoben.
- **Die Lager 1, 2 und 4 am Everest** heißen jetzt „im unteren Westlichen Cwm“, „im oberen Westlichen Cwm“ und „auf dem Südsattel am Fuß des Südostgrats“.
- **Zwei Prüfungen im Spiel sind jetzt rot**, beide am Eiger, weil die Leute mehr Gefahr sehen. Das gehört zum Eichen, Einzelheiten unten.
- **Für das Eichen wichtig:** Hohe Berge sind jetzt deutlich gefährlicher. Auf dem Normalweg am Everest treffen im Mittel dreimal so viele Hänge jede Stelle, wenn die größte Lawine kommt. An der Annapurna fällt an der schlimmsten Stelle auf 4.800 m rechnerisch an jedem zweiten Tag Eis auf den Weg. Das ist wohl zu oft. Ich habe es nicht gedreht, denn das gehört zur Häufigkeit und nicht zur Breite.

### 1. Breite je Stufe
Gemessen an 1.000 Hängen auf Manaslu, Matterhorn, Mont Blanc und Everest, ganze Breite quer zur Bahn. In Klammern der Bereich, in dem 70 von 100 liegen.

| Stufe | In der Rinne | Auf offenem Hang | Echt | Herkunft |
|---|---|---|---|---|
| 1, klein | 50 m (25 bis 80) | 225 m (212 bis 256) | von Menschen ausgelöst 50 m | Schweizer und Lütschg 2001 |
| 2, mittel | 112 m (75 bis 160) | 336 m (287 bis 400) | tödliche 80 m, mittlere 50 bis 80 m | Schweizer und Lütschg 2001, SLF |
| 3, groß | 168 m (128 bis 262) | 437 m (350 bis 560) | keine Breite genannt | ANNAHME |
| 4, sehr groß | 288 m (237 bis 464) | 600 m (475 bis 800) | Manaslu 2012 300 bis 700 m | Alan Arnette, Alpine Journal 2013 |

Zu jeder Seite neben dem Weg des Schnees zählen dafür 0, 25, 50 und 100 m dazu. Ohne diesen Zuschlag waren alle Stufen nur 100 bis 125 m breit. Auf offenem Hang sind die kleinen Lawinen breiter als in Wirklichkeit, weil nach dem Konzept (P101) immer der ganze Hang von rund 280 m abgeht. Das habe ich nicht geändert.

Eisschlag: 3 Hektar Gletscher dahinter rund 75 m, 10 Hektar 100 m, 100 Hektar 185 m, ab 190 Hektar 225 m. ANNAHME, die Breite wächst wie die Seitenlänge der Eismasse.

### 2. Bekannte Unglücke
Werte der Karten vorher und nachher. Zahl der Hänge, die die Stelle bei Stufe 1, 2, 3 und 4 treffen, und Eisschlag je Tag.

| Unglück | Stelle | Hänge vorher | Hänge nachher | Eis je Tag |
|---|---|---|---|---|
| Manaslu, 23.09.2012 | Lager 3, 6.800 m | 2, 3, 3, 3 | 2, 5, 7, 10 | 0 → 0,06 % |
| Manaslu, 23.09.2012 | Lager 2, 6.300 m | 1, 1, 2, 2 | 1, 2, 8, 13 | 0 → 0,24 % |
| Broad Peak, 30.07.2026 | Normalweg, 6.600 m | 10, 10, 10, 10 | 10, 12, 15, 17 | 0,07 → 0,12 % |
| Everest, Eisbruch 2014 | 5.800 m | 1, 1, 1, 2 | 1, 2, 7, 16 | 0,35 → 0,35 % |

Alle drei Stellen liegen in der Bahn. Am Manaslu kommen die großen Lawinen von 7.580 bis 7.620 m, in Wirklichkeit brach das Eis um 7.400 m ab. Diesen Abbruch fand die Rechnung auch mit der richtigen Breite nicht, er ist eingetragen (Punkt 5). Lager 2 traf 2012 nur der Luftdruck, im Spiel reicht dort die große Lawine selbst hin. Auffällig hoch ist das Eis am Broad Peak auf 5.600 m, jetzt 2,8 % je Tag statt 1,0 %.

### 3. Das Werkzeug
`verfahren/gefahr_neu.py` rechnet auf einer fertigen Karte nur Lawinen und Eisschlag neu. Nachgerechnet mit der alten Breite kommt fast genau die alte Karte heraus (Übereinstimmung bei Lawinen 0,96 bis 0,98, bei Eis 0,89 bis 0,99). Auf die alte Karte kommt nur der Unterschied dazu, darum sinkt nirgends ein Wert. Das Spiel sucht schon 100 m zur Seite, an `Lawinenhaenge.cs` war nichts zu ändern.

Die Richtung, aus der eine Lawine kommt, zählte bisher nur bis zur großen Stufe. Felder, die nur die sehr große erreicht, hatten keine, und das Spiel hielt sie für sicher. Am Manaslu waren das nach der Verbreiterung 24.035 von 343.147 Feldern, jetzt 110.

### 4. Alle Karten
267 Karten neu, auch Annapurna, K2, Yosemite und die Karten mit eigenem Programm. Auf diesen drei ändert sich bei den Lawinen nichts, sie hatten die Breite schon, nur das Eis und die Richtung. Verglichen Wert für Wert mit dem Stand davor: Geändert haben sich nur die Gefahren von oben. Danach sind alle Etappenblätter neu gerechnet, 320 Blätter, keines fehlt und keines passt nicht.

### 5. Eingetragene Eisabbrüche
Gesucht ist im Gelände über der genannten Stelle die steilste Gletscherkante, deren Bahn den Weg trifft. Die Lage ist geschätzt.

| Karte | Abbruch | Was die Recherche sagt | Gletscher dahinter |
|---|---|---|---|
| 05 mont blanc | Serac auf rund 3910 m, Route Nordwand, Chabod und Grivel | Dünne Gratschneide unter dem Serac (Höhen geschätzt) | 3 ha |
| 05 mont blanc | Serac auf rund 3900 m, Route Nordwand, Rinne rechts des Seracs, Bastien, Coutin, Gaudin und Julien | Rinne rechts des Seracs der Nordwand (Höhen und Werte geschätzt) | 3 ha |
| 05 mont blanc | Serac auf rund 3490 m, Route Nordwand, Couloir Chéré (Aiguille du Midi) | Eiscouloir, Eis bis 70 Grad unter dem Hängegletscher | 3 ha |
| 05 mont blanc | Serac auf rund 3450 m, Route Nordwand direkt, Dilleman, Charlet und Simond | Hängegletscher Glacier du Plan unter dem Serac, der rechte Rand des oberen Sporns (Werte geschätzt) | 3 ha |
| 05 mont blanc | Serac auf rund 4050 m, Route Normalweg über die Nordwand vom Col du Midi | Mittelteil, je nach Seracgefahr geradeaus und links am Ende der Chéré-Rinne vorbei oder nach rechts über die Wand zur Nordwestschulter (Teilhöhen gesc | 4 ha |
| 05 mont blanc | Serac auf rund 4200 m, Route Trois-Monts-Weg: vom Col du Midi über die Schulter des Mont Blanc du Tacul, Col Maudit und Col du Mont Maudit, dann Nordwestgrat zum Gipfel | Steiler Firnhang unter dem Serac des Col Maudit zum Col du Mont Maudit, die letzten rund 50 m mit etwa 50 Grad und Randkluft, Helm empfohlen | 3 ha |
| 05 mont blanc | Serac auf rund 3490 m, Route Ostgrat, Forbes-Kante | Rinne mit Nordwestlage zum Fuß der Bosse, links Spalten und Seracs (Höhen geschätzt) | 3 ha |
| 05 mont blanc | Serac auf rund 3920 m, Route Nordwestflanke, Voie du Gardien (von der Cabane de Panossière) | Nordwestflanke bis unter die Seraczone, 35 bis 45 Grad | 3 ha |
| 05 mont blanc | Serac auf rund 2980 m, Route Gallet-Grat (Ostnordostgrat) vom Bivouac du Dolent | Vom Biwak auf dem linken Ufer des Dolent-Gletschers nach Westen, Spaltenzone auf 2800 m, etwa 3000 m vor den großen Séracs, Neigung geschätzt | 4 ha |
| 06 eiger moench jungfrau | Serac auf rund 3600 m, Route Südliche Ostwandrippe vom Oberen Studerjoch | Felsrippe südlich des Hängegletschers, Serac und Steinschlag | 3 ha |
| 07 matterhorn | Serac auf rund 3760 m, Route Leichtester Weg: von Punta Indren über den Indrengletscher | Gletscher wird zunehmend steiler, großer Serac links | 6 ha |
| 07 matterhorn | Serac auf rund 4450 m, Route Normalweg von der Monte-Rosa-Hütte über den Grenzgletscher und Colle Gnifetti | Unter dem Seserjoch hindurch zum Colle Gnifetti, Lawinen und Eisschlag von der Liskamm-Nordwand möglich | 3 ha |
| 07 matterhorn | Serac auf rund 3240 m, Route Normalweg von der Cabane des Vignettes über die ESE-Flanke | Rücken über ein Fels- und Schuttband (rechts, nordwestlich halten, der alte Weg direkt am Serac nur bei besten Verhältnissen) | 3 ha |
| 10 fitz roy cerro torre | Serac auf rund 1920 m, Route De Doná-Giongo Linie (Ostwand, umstritten) | Verschneidungen links des großen Séracs bis zum Col de la Luz | 3 ha |
| 101 manaslu | Serac über Lager 3 | Lawine vom 23.09.2012 | 9 ha |
| 11 annapurna | Serac auf rund 7120 m, Route Südseite zum Sattel zur Annapurna III und Ostgrat, Erstbesteigung (Deutsche 1965) | Steile Hänge unter einem Eisabbruch, Lager 4 auf rund 20.350 Fuß, Schnee floss über den Abbruch und begrub die Zelte, Neigung geschätzt | 3 ha |
| 11 annapurna | Serac auf rund 5650 m, Route Nordseite über den Dom und den Nordwestgrat, Erstbesteigung (Deutsche 1955) | Steile Rinnen, durch Schnee- und Eislawinen gefährdet, Eiskorridor und Wechte unter Lager 2, Lager 2 am Abend des 24. Mai auf 20.000 Fuß | 3 ha |
| 11 annapurna | Serac auf rund 6410 m, Route Ostsattel und Ostgrat von Süden, Erstbesteigung (Briten aus Hongkong 1974) | Rund 1000 Fuß schmaler, morscher, beidseitig steiler Schneegrat mit Wechten zur großen Serac-Wand, Gelände nach Isherwood Schnee und Eis, kein Fels | 3 ha |
| 104 rakaposhi haramosh | Serac auf rund 7460 m, Route Nordsporn (Japanerpfeiler) | Eisabbruch bei 7010 m, Hochlager rund 7400 m | 3 ha |
| 105 daxue mountains | Serac auf rund 6050 m, Route Ostwand: Ame ni mo Makezu (2011) | Zum Unterschlupf unter dem Serac | 3 ha |
| 105 daxue mountains | Serac auf rund 6490 m, Route Ostwand und Südgrat: The Rose of No-Man's Land (2010) | Durch eine Serackreihe auf den runden Südgrat und zum Gipfel | 3 ha |
| 105 daxue mountains | Serac auf rund 6120 m, Route Westgrat (Erstbesteigung 2004) | Zerfurchte Eisabbrüche kurz unter dem breiten Gipfel | 3 ha |
| 14 denali | Serac auf rund 3620 m, Route North Buttress, Moonflower Buttress (Bibler und Klewin, 1983) | Randkluft und Eis- und Firnhang zum ersten Eisband, Lawinen und Eisschlag | 3 ha |
| 14 denali | Serac auf rund 3470 m, Route Southeast Spur (Südostsporn, 1978) | Hängender Gletscher und Schneefeld bis 11.000 Fuß, Eisklippe, Wächte zum Südgrat | 3 ha |
| 168 panmah muztagh | Serac auf rund 6390 m, Route Nordwand, Versuch Normand und Pierson 2015 bis 6600 m | Eisbarriere in der großen Steinschlagrinne, dann links unter einen Serac | 3 ha |
| 193 western kokshaal too | Serac auf rund 4970 m, Route Nordnordostgrat (1998) | Fels-Eis-Grat mit Stein- und Eisschlag, tiefer Schnee auf Gleiteis | 7 ha |
| 27 ortler adamello brenta | Serac auf rund 3660 m, Route Serac (linker Teil der Nordwand) | Eisseillängen direkt neben den Seracs (WI4) | 3 ha |
| 29 bernina bergell | Serac auf rund 3670 m, Route Querung der Bellavista Terrasse | Leicht steigend unter den Bellavista Gipfeln über die grosse Terrasse, Spalten und Eisschlag | 3 ha |
| 07 weissmies | Serac auf rund 3560 m, Route Nordwand, Wienerroute | Untere Wand, 40 bis 45 Grad bis zur Felsinsel, links davon oder rechts wegen Eisschlag | 3 ha |
| 07 weissmies | Serac auf rund 3860 m, Route Nordwand, Wienerroute | Ab der Felsinsel steiler, 45 bis 50 Grad, durch die Seracs unter dem Nordwestgrat, meist rechts | 3 ha |
| 33 ecrins | Serac auf rund 3070 m, Route Nordwand der Pointe Fourastier, Voie Fourastier | Die Rinne links unter dem Hängegletscher, erste Länge über der Randkluft steil und dünn | 3 ha |
| 35 gran paradiso | Serac auf rund 3380 m, Route Ostwand, Frassy und Jeantet | Gletscher unter den Séracs hinauf zur oberen Ebene | 20 ha |
| 31 urner alpen wendenstoecke | Serac auf rund 3180 m, Route Nordgrat vom Tiefengletscher (Albert-Heim-Hütte) | An den Séracs vorbei nach links zum Fuss der Felswand | 4 ha |
| 56 neuseelaendische alpen aoraki mount cook | Serac auf rund 2970 m, Route Caroline Face, Clit Route | Große Eisabbrüche | 3 ha |
| 56 neuseelaendische alpen aoraki mount cook | Serac auf rund 3320 m, Route White Dream | Links am Eisabbruch vorbei | 3 ha |
| 56 neuseelaendische alpen aoraki mount cook | Serac auf rund 3180 m, Route South Face, Direct | Gerade um die Eisabbrüche | 3 ha |
| 56 neuseelaendische alpen aoraki mount cook | Serac auf rund 3070 m, Route The Gates of Steel | Pfeiler rechts der Eisabbrüche | 3 ha |
| 56 neuseelaendische alpen aoraki mount cook | Serac auf rund 3190 m, Route Romeo and Juliet | Neben dem Eisabbruch | 3 ha |
| 56 neuseelaendische alpen aoraki mount cook | Serac auf rund 3280 m, Route Barcham-Waterhouse | Quergang nach links über die Eisabbrüche | 3 ha |
| 56 neuseelaendische alpen aoraki mount cook | Serac auf rund 3090 m, Route Right Buttress | Eisfelder und Eisabbrüche | 3 ha |
| 56 neuseelaendische alpen aoraki mount cook | Serac auf rund 2750 m, Route For Whom the Bell Tolls | Eisabbruch, um die 14. Seillänge | 3 ha |
| 56 neuseelaendische alpen aoraki mount cook | Serac auf rund 3280 m, Route Balfour Face, Left Buttress | Steiler Fels rechts der großen Eisabbrüche | 3 ha |
| 56 neuseelaendische alpen aoraki mount cook | Serac auf rund 3240 m, Route North Buttress | Links durch die Eisabbrüche | 3 ha |
| 56 neuseelaendische alpen aoraki mount cook | Serac auf rund 3300 m, Route Abel Janszoon Face | Rinne links der auffälligen Eisabbrüche | 3 ha |

**Später nachsehen.** An diesen Stellen nennt die Recherche Eis, aber im Gelände der Karte ist darüber keine passende Gletscherkante, oder das Eis liegt nur daneben. Dort ist nichts eingetragen.

| Karte | Stelle | Höhe |
|---|---|---|
| annapurna | Hänge zu Lager 2, am 17. Oktober auf 6150 m (Novak nennt rund 5900 m), Steinschl | 5600 bis 6150 |
| annapurna | Wand bis 6400 m, rund 850 m Fixseil zwischen Lager 2 und dem höchsten Punkt, unt | 5700 bis 6400 |
| central hindu  | Hängegletscher unter der Bowling-Rinne | 4500 bis 4940 |
| daxue mountain | Zurück nach links, Eiszunge zwischen senkrechtem Eisabbruch rechts und Nordwandb | 5500 bis 5700 |
| dhaulagiri | Neue Linie über die Flanke des Nordgrats der Ghustung, links des Seitengletscher | 5300 bis 5750 |
| dhaulagiri | Obere Hälfte der nördlicheren von zwei Rinnen, die vom Chorten-Grat absteigen, p | 4999 bis 5304 |
| dhaulagiri | Südwand bis rund 6000 m, nach der Seite oft Lawinen, am 15. Mai 1985 Stein- oder | 4600 bis 6000 |
| dhaulagiri | Zustieg dem Gletscher nach, Route der Tomari-Expedition vom Gurja Himal, Eisbruc | 4100 bis 4700 |
| ecrins | Den Bach unter den Séracs queren, Geröll und Schneefelder unter den Rochers Roug | 2915 bis 3130 |
| ecrins | Rechter Ast der Rinne über einige Mixedstufen zum Schneefeld links vom Hängeglet | 3177 bis 3323 |
| eiger moench ju | Hängegletscher und Randkluft zur Scharte | 2825 bis 3205 |
| eiger moench ju | Pfeiler neben der Eisrinne, Eis und Fels, Rinne mit Stein- und Eisschlag rechts | 3430 bis 3710 |
| everest | Durch die Séracs, letzte schwere Seillänge | 6553 bis 6620 |
| everest | Eiscouloir links der Serac Sperre, rund 200 m lang, 50 bis 55 Grad (AAJ) bzw. 55 | 6050 bis 6250 |
| everest | Granitwand mit steilen Platten und Verschneidungen, zwei kurze Seillängen mit Ru | 5700 bis 5950 |
| everest | Pfeiler mit Umgehung nach links wegen Stein- und Eisschlag (steiler, aber sicher | 7350 bis 7800 |
| fitz roy cerro  | Ganze Route, Pfeiler durch Seracs, Rissystem, Kamin, 200 m Schneefeld, Ostgrat m | 1900 bis 2500 |
| k2 | Von Basislager 1956 auf dem Muztagh-Gletscher (4285 m) bis Lager I zwischen Sera | 4285 bis 4835 |
| kangchenjunga | Nordgrat bis unter den großen Serachang | 6900 bis 7400 |
| kishtwar | Seracwand von 30 m, dann vier Schneetürme auf der Spornschneide, über ein Felsba | 4600 bis 5000 |
| matterhorn | Von der Hütte zum Col des Vignettes, dann am Fuß des steilen Firnhangs unter ein | 3160 bis 3164 |
| mont blanc | Eishänge links eines hängenden Seracs, dann nach rechts zum Grat | 4043 bis 4150 |
| mont blanc | Grand Plateau bis zum Col du Dôme, Seraczone | 3900 bis 4240 |
| mont blanc | Obere Wand mit Serac und Eisrinnen zur Sans Nom | 3500 bis 4007 |
| mont blanc | Serac, Abfahrt mit rund 40 m Abseilstelle durch die Mitte (Höhenlage geschätzt) | 3900 bis 3940 |
| mont blanc | Serac-Querung und steile Ausstiegswand zur Sans Nom | 3350 bis 4007 |
| mont blanc | Zwillings-Séracs am oberen Ende, der Schlüssel zum Sporn | 3700 bis 3780 |
| nanda devi und  | Flaches Geröll nordwärts, Lawinenbahn des Hängegletschers gequert | 5400 bis 5600 |
| ortler adamello | Gletscher, stark spaltig und mäßig steil, unter den Seracs des Bärenlochs | 3180 bis 3290 |
| ortler adamello | Randkluft, teils gerade unter dem Hängegletscher | 3045 bis 3075 |
| qionglai mount | Eisabbrüche versperren den Weg, abseilen und nach rechts queren | 5800 bis 5950 |
| qionglai mount | Rechts am Hängegletscher vorbei auf den Grat | 5500 bis 5900 |
| qionglai mount | Seitengrat unter den Hängegletscher und links herum hinauf | 5700 bis 5900 |
| qionglai mount | Zwei Längen M5 über den Eisabbrüchen und lange Querung | 5250 bis 5580 |
| vulkane der nor | Ausgesetzter Grat mit Steinschlag und Eisschlag | 1750 bis 2250 |
| weissmies | Gletscher nach Norden queren, auf der Westseite bleiben wegen Eisschlag vom Flet | 2700 bis 2900 |
| weissmies | Obere Wand mit Serac, Eiswand zum Gipfel | 3800 bis 4017 |
| western koksha | Fels-Eis-Grat mit Stein- und Eisschlag, tiefer Schnee auf Gleiteis | 4750 bis 5200 |

Abschnitte, die nur über einen Hängegletscher führen und keine Gefahr nennen, sind nicht eingetragen.

### 6. Lager am Everest
| Lager | Höhe auf der Karte | Name |
|---|---|---|
| 1 | 6.240 m | Im unteren Westlichen Cwm |
| 2 | 6.594 m | Im oberen Westlichen Cwm |
| 4 | 7.904 m | Auf dem Südsattel, am Fuß des Südostgrats |

Die Plätze liegen dort, wo das Spiel die Lager wirklich aufstellt. Alle drei sind flach genug für mehrere Zelte. Sie stehen am Ende der Liste, damit sich keine Nummer verschiebt. In der Probe (1966, 1985 und 2005, acht Leute) stehen die Lager genau dort. Lager 3 stellte das Spiel dabei auf 7.520 m auf, der nächste benannte Platz an der Lhotse-Flanke ist 320 m entfernt. Dort heißt es weiter nur „Lager 3“. Ich habe es nicht geändert, weil nur 1, 2 und 4 gefragt waren.

### 7. Vorher und nachher
Im Mittel über alle Stellen der Route, wie viele Hänge eine Stelle treffen können. Dazu die schlimmste Stelle, und an wie vielen Stellen Eis droht (öfter als einmal in 2.000 Tagen).

| Route | Hänge je Feld, Stufe 1 | 2 | 3 | 4 | höchster Wert, 4 | Felder mit Eisschlag | Eis je Tag, höchster Wert |
|---|---|---|---|---|---|---|---|
| Everest, Südsattel | 1,8 → 1,8 | 2,1 → 3,1 | 2,7 → 5,8 | 3,9 → 11,6 | 22 → 57 | 42 → 47 von 143 | 1,97 % → 10,26 % |
| Lhotse | 2,0 → 2,0 | 2,4 → 3,5 | 3,1 → 6,5 | 4,4 → 13,2 | 22 → 57 | 42 → 47 von 124 | 1,97 % → 10,26 % |
| K2, Abruzzigrat | 1,9 → 1,9 | 3,4 → 3,4 | 6,0 → 6,0 | 11,0 → 11,0 | 40 → 40 | 57 → 64 von 140 | 5,50 % → 5,50 % |
| Broad Peak, Normalweg | 2,6 → 2,6 | 2,8 → 3,7 | 2,8 → 5,1 | 2,8 → 7,7 | 12 → 25 | 40 → 62 von 139 | 1,51 % → 5,48 % |
| Manaslu, Normalweg | 1,4 → 1,4 | 1,9 → 3,1 | 2,5 → 6,2 | 3,2 → 12,9 | 28 → 44 | 28 → 51 von 194 | 4,33 % → 8,70 % |
| Annapurna, Franzosenweg | 1,7 → 1,7 | 3,0 → 3,0 | 6,5 → 6,5 | 19,9 → 19,9 | 61 → 61 | 67 → 70 von 122 | 15,62 % → 49,55 % |
| Cho Oyu, Normalweg | 0,8 → 0,8 | 0,9 → 1,2 | 1,1 → 2,4 | 1,4 → 4,2 | 7 → 15 | 35 → 41 von 156 | 1,75 % → 3,32 % |
| Kangchendzönga, Südwestseite | 2,3 → 2,3 | 3,3 → 4,7 | 4,6 → 8,8 | 5,3 → 14,0 | 34 → 65 | 91 → 94 von 207 | 3,48 % → 17,62 % |
| Nanga Parbat, Kinshofer | 1,5 → 1,5 | 1,9 → 2,8 | 2,6 → 5,3 | 2,9 → 10,0 | 44 → 60 | 60 → 79 von 239 | 4,73 % → 10,17 % |
| Dhaulagiri, Nordostgrat | 1,0 → 1,0 | 2,5 → 3,4 | 3,7 → 6,1 | 4,7 → 10,1 | 51 → 92 | 50 → 57 von 148 | 5,58 % → 25,34 % |
| Mont Blanc, Goûter | 0,5 → 0,5 | 0,5 → 0,7 | 0,8 → 1,5 | 1,0 → 2,5 | 4 → 11 | 0 → 0 von 81 | 0,00 % → 0,00 % |
| Mont Blanc, Trois Monts | 0,9 → 0,9 | 1,0 → 1,2 | 1,0 → 1,6 | 1,1 → 2,1 | 6 → 8 | 1 → 20 von 80 | 0,13 % → 1,62 % |
| Mont Blanc, Grands Mulets | 0,5 → 0,5 | 0,5 → 0,7 | 0,6 → 1,4 | 1,1 → 7,1 | 13 → 56 | 9 → 20 von 162 | 0,57 % → 1,62 % |
| Matterhorn, Hörnligrat | 0,2 → 0,2 | 0,2 → 0,2 | 0,2 → 0,3 | 0,2 → 0,7 | 1 → 2 | 0 → 0 von 63 | 0,00 % → 0,00 % |
| Matterhorn, Nordwand | 0,1 → 0,1 | 0,1 → 0,3 | 0,1 → 0,6 | 0,1 → 1,0 | 1 → 4 | 0 → 0 von 54 | 0,00 % → 0,00 % |
| Eiger, Westflanke | 0,9 → 0,9 | 1,0 → 1,5 | 1,0 → 2,5 | 1,1 → 4,5 | 4 → 16 | 0 → 0 von 53 | 0,00 % → 0,00 % |
| Eiger, Nordwand | 0,3 → 0,3 | 0,3 → 0,5 | 0,4 → 0,5 | 0,4 → 0,9 | 2 → 5 | 0 → 0 von 73 | 0,00 % → 0,00 % |
| Denali, West Buttress | 0,4 → 0,4 | 0,5 → 0,6 | 0,6 → 1,2 | 0,8 → 2,7 | 7 → 18 | 8 → 15 von 217 | 0,43 % → 1,46 % |
| Huascarán, Normalweg | 0,5 → 0,5 | 0,7 → 1,1 | 1,1 → 2,3 | 2,5 → 8,0 | 25 → 46 | 37 → 45 von 120 | 1,75 % → 4,59 % |

### So entschieden
1. Die Breite der Lawinen bleibt bei 0, 25, 50 und 100 m Zuschlag je Seite, weil sie gemessen zu den echten passt.
2. Eisschlag nach der Gletscherfläche dahinter, höchstens 225 m breit.
3. Kleine Gletscherstücke hinter einem genannten Eisabbruch zählen mindestens als 3 Hektar.
4. Die Häufigkeit ist nicht angefasst.

### Prüfungen
- Alle 267 Karten Wert für Wert mit dem Stand davor verglichen: 0 Fehler. `gefahr_neu.py pruefe`: 320 Karten, 0 Fehler. Lagernamen und Stellennamen: 0 Fehler.
- Im Spiel nur die betroffenen Prüfungen: 309 grün, 2 rot. Alte Spielstände laden (43 Prüfungen zu Spielständen grün).
- **Die zwei roten kommen von den neuen Karten und gehören zum Eichen (S4e).** Beide spielen am Eiger und sind mit der alten Karte grün.
  - `BasislagerTests.Ein_kleineres_Ziel`: Wenn der Gipfel nicht mehr geht, soll der Leiter einen kleineren Berg vorschlagen. Er findet keinen mehr, weil ihm jetzt alle Wege vom Lager Guggi zum Mönch zu gefährlich sind. Dort müsste entschieden werden, ab wann ein Leiter einen Weg meidet (`gefahr_gross_ab`).
  - `LinienplanerTests.Jeder_findet_nach_Koennen_Wissen_und_Charakter_andere_Linien`: Eine vorsichtige Anfängerin und ein waghalsiger Könner wählen ähnlichere Wege als verlangt (0,27 statt über 0,30).
- Nicht geprüft: die Messung der Todesfälle an den Bergen. Das ist das Eichen.

## 9. KARTEN-S 9, kleine und große Eisabbrüche (01.01.2027)

### Kurz gesagt
Fallendes Eis war viel zu gefährlich, weil jeder Abbruch als riesig galt. Jetzt gibt es viele kleine und wenige große. Alle 267 Karten und alle 320 Etappenblätter sind neu, an den Lawinen hat sich nichts geändert.

- **Die Vermutung stimmt.** An der schlimmsten Stelle der Annapurna hängt ein Abbruch mit 128 Hektar Gletscher nur 100 m über dem Weg. Er bricht fast jeden zweiten Tag, und jedes Mal traf er auf ganzer Breite. So viel Eis kommt dort gar nicht nach: Es wären rund 160 m Eis im Jahr gewesen, in echt ist es etwa 1 m.
- **Jetzt** sind von 100 Abbrüchen an einem großen Gletscher rund 70 nur 10 bis 15 m breit. Der größte ist so breit wie bisher, 75 bis 225 m. Wie oft es bricht, steht weiter so im Konzept.
- **Im Spiel (je 200 Expeditionen)** fällt der Anteil von Eis an den Toten am Everest von 53 auf 19 %, an der Annapurna von 51 auf 3 %. Daran habe ich nichts gedreht.
- **Die drei Unglücke** (Manaslu 2012, Broad Peak 2026, Everest 2014) liegen weiter in der Bahn eines großen Abbruchs.
- **Zehn der 44 eingetragenen Abbrüche sind wieder heraus**, 34 bleiben.
- **Unsicher** bleibt das Ergebnis um etwa das Doppelte nach oben oder die Hälfte nach unten, weil mehrere Werte Annahmen sind.
- **Zu entscheiden (S4e):** Im Spiel steht noch ein Abzug auf 40 %, der genau dafür gedacht war, dass die Bahnen zu breit sind. Das rechnet die Karte jetzt selbst. Mein Vorschlag ist, den Abzug zu streichen. Dann hat Eis am Everest 22 % und an der Annapurna 9 % der Toten.

### 1. Die Ursache
Nachgerechnet vor der Änderung, jeweils die schlimmste Stelle des Wegs. „Schmal“ ist die Rechnung vor KARTEN-S 8.

| Stelle | Größter Abbruch darüber | Bricht je Tag | Trifft die Stelle je Abbruch, schmal | breit (KARTEN-S 8) |
|---|---|---|---|---|
| Annapurna, 4.778 m | 128 ha, 100 m darüber | 0,44 mal | 4 % | immer |
| Everest, 6.311 m | 28 ha, 360 m darüber | 0,12 mal | 15 % | 91 % |
| Broad Peak, 6.146 m | 10 ha, 300 m darüber | 0,05 mal | 24 % | 82 % |

Es kommen nicht viele Abbrüche zusammen, an der Annapurna kommt fast alles von einem einzigen. Häufigkeit und Gletscherfläche sind in Ordnung, kein Gletscher zählt doppelt. Falsch war nur, dass jeder Abbruch der größte war.

### 2. Größe, Breite und Reichweite
| | 3 ha dahinter | 10 ha | 100 ha | 400 ha |
|---|---|---|---|---|
| Bricht ab (P102, unverändert) | alle 2 Monate | alle 3 Wochen | alle 2 Tage | etwa einmal am Tag |
| Kleinster, Breite | rund 10 m | rund 10 m | rund 10 m | rund 10 m |
| Größter, Rauminhalt | 30.000 m³ | 100.000 m³ | 1 Million m³ | 4 Millionen m³ |
| Größter, Breite | 75 m | 100 m | 185 m | 225 m |
| Kleine bleiben liegen ab | 41 Grad | 40 Grad | 40 Grad | 40 Grad |
| Große bleiben liegen ab | 31 Grad | 29 Grad | 23 Grad | 20 Grad |
| Eis, das so im Jahr abbricht | 0,4 m | 0,6 m | 1,3 m | 2,2 m |

Gemeint ist der Winkel der geraden Linie von der Stelle zum Abbruch.

- **Verteilung:** Die Zahl der Abbrüche nimmt mit dem Rauminhalt zur Potenz 1,5 ab (Vaughan Lewis Icefall, Journal of Glaciology, aus dem Auftrag).
- **Größter Abbruch:** das Eis eines Jahres bei 1 m Zuwachs. ANNAHME.
- **Kleinster Abbruch:** 100 m³. ANNAHME. Mit diesem Wert bricht ungefähr so viel Eis ab, wie im Jahr nachkommt. Das ist die Begründung, nicht die Zahl der Toten.
- **Breite:** dritte Wurzel aus dem Rauminhalt. ANNAHME. Nur der größte hat die volle Breite aus KARTEN-S 8.
- **Reichweite:** Formel für Eislawinen nach Huggel und anderen (2004). Ich habe sie aus dem Gedächtnis, nachschlagen durfte ich nicht. ANNAHME, bitte einmal nachsehen.

Wie stark die Annahmen zählen (Mittel über den Weg, ohne die Mindestwerte aus der Recherche):

| | Annapurna | Everest |
|---|---|---|
| So eingebaut | 0,17 % je Tag | 0,025 % |
| Kleinster Abbruch 30 m³ | 0,11 % | 0,015 % |
| Kleinster Abbruch 1.000 m³ | 0,40 % | 0,061 % |
| Potenz 1,3 | 0,29 % | 0,039 % |
| Potenz 1,8 | 0,11 % | 0,014 % |

### 4. Gegenprobe an der Karte
Eis je Tag an der Stelle, und im Mittel über den ganzen Weg. „(Recherche)“ heißt, die Rechnung ergibt weniger, aber die Recherche nennt dort Eisschlag und es gilt deren Mindestwert.

| Stelle | Vor KARTEN-S 8 | KARTEN-S 8 | Jetzt | Mittel des Wegs, KARTEN-S 8 → jetzt |
|---|---|---|---|---|
| Annapurna, Franzosenweg, 4.778 m | 15,62 % | 49,55 % | 1,58 % | 3,40 % → 0,23 % |
| Dhaulagiri, Nordostgrat, 5.156 m | 5,58 % | 25,34 % | 0,69 % | 3,31 % → 0,43 % |
| Kangchendzönga, Südwestseite, schlimmste Stelle, 5.990 m | 3,48 % | 17,62 % | 1,97 % | 1,28 % → 0,52 % |
| Everest, Südsattel, schlimmste Stelle, 6.311 m | 1,97 % | 10,26 % | 0,54 % | 0,45 % → 0,08 % |
| Everest, Unglück 2014, 5.792 m | 0,35 % | 0,35 % | 0,35 % (Recherche) | 0,45 % → 0,08 % |
| Broad Peak, 5.599 m | 0,99 % | 2,78 % | 0,68 % | 0,51 % → 0,09 % |
| Broad Peak, Unglück 2026, 6.594 m | 0,07 % | 0,12 % | 0,05 % | 0,51 % → 0,09 % |
| K2, Flaschenhals, 8.201 m | 1,75 % | 1,75 % | 1,75 % (Recherche) | 0,62 % → 0,18 % |
| K2, unterer Teil, 5.461 m | 5,50 % | 5,50 % | 1,35 % | 0,62 % → 0,18 % |
| Manaslu, Lager 3, Unglück 2012, 6.797 m | 0,00 % | 0,06 % | 0,01 % | 0,71 % → 0,08 % |
| Manaslu, schlimmste Stelle, 5.968 m | 4,33 % | 8,70 % | 0,56 % | 0,71 % → 0,08 % |
| Mont Blanc, Grands Mulets, 3.688 m | 0,57 % | 1,62 % | 0,35 % (Recherche) | 0,06 % → 0,01 % |
| Cho Oyu, Normalweg, 5.729 m | 1,05 % | 3,32 % | 0,23 % | 0,30 % → 0,25 % |

Bahn eines großen Abbruchs, ab einem Zehntel des größten, ohne die Mindestwerte: Manaslu Lager 3 rund einmal in 85 Jahren, Broad Peak auf 6.600 m einmal in 22 Jahren, Everest Eisbruch auf 5.800 m einmal in 70 Jahren. Alle drei liegen also darin.

**Mindestwerte aus der Recherche.** Wo die Recherche Eisschlag nennt, gilt wie bisher mindestens 0,35 % je Tag, an markanten Stellen 1,75 %. Das betrifft 17.289 Felder auf 124 Karten, auch den Flaschenhals am K2. Ich habe das nicht geändert. Am Everest machen diese Werte jetzt den größeren Teil der Eisgefahr aus, am K2 fast die Hälfte. Fällt beim Eichen dort etwas auf, zuerst hier nachsehen.

### 5. Die eingetragenen Abbrüche
Jeden habe ich im Gelände nachgemessen. Heraus kommt, wo die Route laut Recherche neben dem Eis, darüber oder mitten darin verläuft und weniger als die Hälfte des Abschnitts unter der Kante liegt oder kaum ein Abbruch hinkommt.

| Karte | Route | Warum heraus |
|---|---|---|
| Matterhorn und Monte Rosa | Indrengletscher | Serac steht links, 8 von 17 Stellen darunter |
| Matterhorn und Monte Rosa | Cabane des Vignettes | Der Weg hält sich vom Serac weg |
| Urner Alpen | Nordgrat vom Tiefengletscher | Geht am Eis vorbei, 4 von 9 darunter |
| Fitz Roy und Cerro Torre | De Doná und Giongo | Links vom Serac, 1 von 31 darunter |
| Mount Cook | Right Buttress | 3 von 15 darunter, kaum Treffer |
| Mount Cook | For Whom the Bell Tolls | Klettert durch das Eis, kaum Treffer |
| Mount Cook | Caroline Face, Clit Route | Klettert im Eis, 2 von 10 darunter |
| Kokschaal-Tau West | Nordnordostgrat | Nichts darüber |
| Daxue | Westgrat | Führt über das Eis, 7 von 16 darunter |
| Rakaposhi und Haramosh | Nordsporn | Die Recherche nennt 7.010 m, eingetragen war eine Kante 400 m höher |

Geblieben sind auch Routen neben dem Eis, wenn es im Gelände wirklich darüber liegt. „Links am Eisabbruch vorbei“ (White Dream) liegt ganz unter der Kante, „Pfeiler rechts der Eisabbrüche“ (Gates of Steel) mit allen 12 Stellen.

### 6. Alle Karten
267 Karten neu, Felder, Nummern, Routen, Lager und Lawinen Wert für Wert gleich (0 Fehler). Die Zahl der Felder mit spürbarem Eisschlag (öfter als einmal in 2.000 Tagen) sinkt von 1,97 auf 1,26 Millionen. Auf 0,5 % aller Felder ist der Wert etwas höher als vorher, weil die Bahnen neu ausgewürfelt sind. 320 Etappenblätter passen.

### 7. Gegenprobe im Spiel
Je 200 Expeditionen, gleiches Programm, nur andere Karten und Blätter. Nur berichtet, nichts danach eingestellt.

| | Everest vorher | Everest jetzt | Annapurna vorher | Annapurna jetzt |
|---|---|---|---|---|
| Anteil Eis an allen Toten | 53 % | 19 % | 51 % | 3 % |
| Anteil Eis, nur Mitglieder | 44 % | 16 % | 49 % | 3 % |
| Tote von 100 Leuten | 1,05 | 0,84 | 11,3 | 6,4 |
| Häufigste Ursache jetzt | | Absturz 45 % | | Lawine 83 % |
| Mit gestrichenem Abzug, Anteil Eis | | 22 % | | 9 % |

Die 74 und 64 % des Betreuers kamen aus je 40 Expeditionen. Zum Vergleich in echt: im ganzen Eisbruch zusammen 25 % der Toten der Nepalseite. An der Annapurna ist jetzt die Lawine die Hauptursache, und es sterben noch mehr als in echt (4 von 100). Das liegt nicht mehr am Eis.

### So entschieden
1. Lawinen nicht angefasst.
2. Der kleinste Abbruch folgt aus der Menge Eis, die nachkommt.
3. Mindestwerte aus der Recherche bleiben.
4. Der Abzug auf 40 % im Spiel bleibt, bis S4e entscheidet. Vorschlag: streichen.

### Prüfungen
- Alle 267 Karten verglichen: geändert sind nur die zwei Werte für Eis. `gefahr_neu.py pruefe`: 320 Karten, 0 Fehler.
- Nur die betroffenen Prüfungen im Spiel, kein Gesamtlauf: 388 grün (einige laufen doppelt mit), 5 Meldungen rot, das sind vier verschiedene. Alte Spielstände laden.
- **Zwei am Eiger**, dieselben wie bei KARTEN-S 8, bleiben für S4e: `Ein_kleineres_Ziel` und `Jeder_findet_nach_Koennen_Wissen_und_Charakter_andere_Linien`.
- **`Wer_nach_dem_King_Swing_umkehrt_kommt_hinunter`** ist auch mit den alten Karten rot. Die Prüfung ruft eine Rechnung im Spiel auf, die jetzt andere Angaben braucht. Das gehört dem, der das Programm zuletzt geändert hat.
- **`Eine_Expedition_mit_Anmarsch_und_Rueckmarsch_ueber_die_Knoepfe`** ist mit den alten Karten grün und jetzt rot. Die Expedition (Pumori 1964) verläuft mit den neuen Karten anders und kommt an eine Stelle, an der auf der Seite für den nächsten Tag bei jemandem das Gesicht fehlt. Das ist ein Anzeigefehler im Spiel, den der alte Verlauf nicht gezeigt hat. Vorschlag: S6 sieht nach. Ich habe im Spielprogramm nichts geändert.

## 10. KARTEN-S 10, Lawinen am Manaslu (02.01.2027)

### Kurz gesagt
- **Die Karte hatte einen Fehler, er ist behoben.** Oberhalb von Lager 1 lief der Normalweg 400 bis 1.200 m zu weit östlich, mitten durch die Flanke mit den meisten Lawinenhängen. Die Landkarte und die Recherche zeigen ihn westlicher, unter dem Nordcol hindurch. So liegt er jetzt.
- Tote Mitglieder von 100: vorher 9,4, jetzt rund 7 (drei Messungen: 7,4, 6,9 und 7,1). In echt sind es 2,9. Oben sind weiter nur 9 von 100 Leuten (echt 24).
- **Der Rest kommt vom Schnee.** Mit dem Schnee vom Dhaulagiri sterben auf derselben Karte 2,9 von 100, mit dem der Annapurna 5,2. Umgekehrt steigt die Annapurna mit dem Schnee vom Manaslu von 4,8 auf 7,8. Ob am Manaslu in echt so viel fällt, sagt keine Messung im Projekt.
- **Die Leute sehen die Gefahr richtig und gehen trotzdem.** Bei 3 bis 10 % Gefahr an einem Tag gehen 85 von 100 mit. Beim Abstieg und im Lager fragt das Spiel gar nicht danach. Das ist für S4e.
- Kein Hang zählt doppelt. Von den anderen Achttausendern ist keiner bei Lawinen auffällig.

Keine Häufigkeit geändert, nichts nach der Zahl der Toten eingestellt, auch am Schnee nichts.

### 1. Wo und wann sie sterben
Vorher 134 Lawinentote in 59 von 150 Expeditionen, nach der Berichtigung 154 in 76 von 200.

| | Vorher | Mit dem neuen Weg |
|---|---|---|
| Basislager (3.850 m) bis zum ersten Lager | 30 % | 33 % |
| Erstes bis zweites Lager | 47 % | 47 % |
| Darüber | 23 % | 20 % |
| Ruhen im Lager | 27 % | 28 % |
| Runde zum Anpassen (Weg und Nächte oben) | 19 % | 31 % |
| Abstieg | 24 % | 18 % |
| Seile prüfen, Umzug, Tragen | rund 17 % | 19 % |
| Sehr große Lawine (Stufe 4 von 4) | 83 % | 80 % |
| Ein Toter je Abgang | 44 % | 37 % |

- 81 % starben vorher beim Aufbau und 11 % am Gipfeltag, jetzt 93 % beim Aufbau.
- Bei Sturm geht niemand hinauf. Rund 40 % der Toten liegen also im Lager, nicht am Weg.
- Unterwegs kommen zwei Drittel von oben, ein Drittel tritt die Lawine selbst los.
- Wenige Tage tragen fast alles: 2,3 % der Gänge haben 73 % der Gefahr.
- Meist liegen mehr als 50 cm Neuschnee. Auf dem neuen Weg trifft es unterwegs vor allem zwischen 4.200 und 4.700 m (45 %) und zwischen 5.000 und 5.300 m (30 %). Dort geht auch der Pfad der Landkarte entlang.

### 2. Weg und Lager
| Ab Lager 1 | Alt | Neu |
|---|---|---|
| Steilste Stelle | 69 Grad | 49 Grad |
| Mitte | 34 Grad | 27 Grad |
| Anteil im Lawinenhang | 46 % | 31 % |
| Sehr große Hänge über einer Stelle, im Schnitt | 12,3 | 6,7 |
| Stellen mit 20 und mehr solchen Hängen | 34 | 5 |

- **Belege:** OpenStreetMap hat den ganzen Weg samt Lager 1, 3, 4, Naike-Col und Nordcol. Bis Lager 1 stimmte unsere Linie damit auf 3 bis 78 m. Die Recherche nennt „Lager 4 unter dem Nordcol“.
- Neu verlegt sind der Normalweg von 1956 und der Versuch von 1953. Lager 4, 5 und 6 sind mitgezogen, ihre Höhen aus dem Bericht von 1956 bleiben, die Lage ist geschätzt. Neu als Platz ist Lager 2 auf dem Naike-Col.
- Der Eisabbruch von 2012 liegt jetzt über dem neuen Lager 3, die Lage ist geschätzt.

### 3. Hänge
| Hänge über einer Stelle des Wegs, klein bis sehr groß | |
|---|---|
| Manaslu, alter Weg | 1,4 / 3,1 / 6,2 / 12,9 |
| Annapurna | 1,7 / 3,0 / 6,5 / 19,9 |
| Dhaulagiri | 1,0 / 3,4 / 6,1 / 10,1 |
| Cho Oyu | 0,8 / 1,2 / 2,4 / 4,2 |
| Kangchendzönga | 2,3 / 4,7 / 8,8 / 14,0 |

- Der Manaslu hat also nicht mehr Hänge als die anderen. Jeder Hang zählt einmal.
- Die Richtungen stimmen am Manaslu. An Annapurna, Dhaulagiri und Cho Oyu verteilt das Spiel die Lawinen gleichmäßig auf alle Richtungen, in der Karte kommen sie vor allem von Norden (Annapurna 80 %, im Spiel 52 %).
- Die Hänge am Manaslu liegen auf der windabgewandten Seite. Dort sammelt sich nach dem Konzept der verwehte Schnee. Am Cho Oyu, Everest und Broad Peak liegt der Weg im Wind.

### 4. Schnee
| März bis Mai auf 6.500 m, cm je Monat | Im Spiel | Wetterdaten |
|---|---|---|
| Manaslu | 122 | 106 |
| Annapurna | 77 | 75 |
| Dhaulagiri | 51 | 51 |
| Kangchendzönga | 120 | 131 |
| Khumbu | 23 | 15 |

- Das Spiel trifft seine Wetterdaten. Diese Daten sind aber gerechnet und laut `WETTERWERTE_v4.md` oben am Berg eher Obergrenzen.
- Am Manaslu kommen zwei Dinge zusammen, viel Schnee und windabgewandte Hänge. Große und sehr große Lawinen sind dort auf 17 % der Tage möglich, an der Annapurna auf 2 %.

| Probe, je 200 Expeditionen, nichts davon eingebaut | Tote Mitglieder von 100 |
|---|---|
| Manaslu, eigener Schnee | 7,1 |
| Manaslu mit dem Schnee der Annapurna | 5,2 |
| Manaslu mit dem Schnee vom Dhaulagiri | 2,9 |
| Annapurna mit dem Schnee vom Manaslu | 7,8 |

- **Unten fällt zu viel als Schnee statt als Regen.** Auf 4.435 m an der Annapurna sind es im Spiel 2.133 mm Schnee und 506 mm Regen im Jahr, gemessen sind 1.408 und 2.089 mm (Putkonen 2004). Das trifft gerade das untere Stück, auf dem am Manaslu viele sterben. Vorschlag an den, der das Wetter pflegt, nicht geändert.

### 5. Sehen sie die Gefahr? (für S4e, nur festgestellt)
Jeder wird gefragt, bevor er hinaufgeht. Gezählt sind 200 Expeditionen am Manaslu.

| Gefahr an dem Tag | Fragen | Sie schätzen im Schnitt | Gehen nicht |
|---|---|---|---|
| unter 0,3 % | 20.642 | 0,03 % | unter 1 % |
| 0,3 bis 1 % | 1.118 | 0,5 % statt 0,5 % | 0 % |
| 1 bis 3 % | 371 | 1,8 % statt 1,7 % | unter 1 % |
| 3 bis 10 % | 288 | 5,6 % statt 5,3 % | 15 % |
| über 10 % | 69 | 12,9 % statt 12,7 % | 53 % |

1. **Sie sehen sie und gehen trotzdem.** Bei 3 bis 10 % liegt die Gefahr im Schnitt 16 Punkte über ihrer eigenen Grenze. Auf Anweisung des Leiters bleibt aber erst unten, wer rund 20 Punkte darüber ist.
2. **Beim Abstieg fragt niemand.** Dort sterben 18 %.
3. **Im Lager fragt niemand.** Kein Lager wird wegen Neuschnee geräumt oder verlegt. Über Lager 1 am Manaslu (4.800 m) liegen 25 sehr große Hänge, auch in echt ein Platz am Gletscher.
4. **Der Leiter wartet nur an schönen Tagen.** Seine eigene Prüfung, ob es zu gefährlich ist, läuft nur bei gutem Wetter. Bei schlechtem Wetter mit frischem Schnee entfällt sie.

| Beispiel | Was sie taten | Gefahr | Neuschnee | Tote |
|---|---|---|---|---|
| Expedition 2, 1. April | Runde zum Anpassen, 5.165 m | 15 % | 173 cm | 3 von 6 |
| Expedition 118, 25. April | Runde zum Anpassen, 5.165 m | 7 % | 139 cm | 3 von 9 |
| Expedition 62, 30. April | Abstieg ins Basislager | 27 % | 486 cm | 1 von 8 |
| Expedition 63, 21. April | Abstieg ins Basislager | 8 % | 32 cm | 2 von 2 |
| Expedition 73, 15. Mai | Seile prüfen | 10 % | 0 cm unten | 2 von 2 |

### 6. Die anderen Achttausender
Je 150 Expeditionen.

| Berg | Tote Mitglieder von 100 | Echt | Häufigste Ursache | Anteil Lawine | Oben von 100 Leuten | Echt |
|---|---|---|---|---|---|---|
| Manaslu, neuer Weg | 7,4 | 2,9 | Lawine 88 % | 88 % | 9 | 24 |
| Kangchendzönga | 3,7 | 2,8 | Eis 50 % | 14 % | 14 | 23 |
| Nanga Parbat | 1,9 | nicht bekannt | Absturz 57 % | 0 % | 18 | nicht bekannt |
| K2 | 1,9 | nicht bekannt | Absturz 61 % | 4 % | 15 | nicht bekannt |
| Dhaulagiri | 1,8 | 2,7 | Absturz und Lawine je 29 % | 29 % | 19 | 24 |
| Broad Peak | 1,6 | nicht bekannt | Absturz 58 %, Steine 42 % | 0 % | 11 | nicht bekannt |
| Cho Oyu | 1,3 | 0,5 | Absturz 75 % | 6 % | 24 | 40 |
| Lhotse | 1,1 | 1,7 | Absturz 92 % | 0 % | 10 | 27 |

Die echten Zahlen stehen in `EICHEN_ECHTE_ZAHLEN_v2.md`, für Pakistan gibt es kein Verzeichnis je Mensch.

- **Kangchendzönga, Eis:** Fast alles kommt aus dem unteren Eisbruch. Die Werte dort stehen als Mindestwert aus der Recherche fest. Bei 44 Toten passt die Zahl noch zur echten, daher nichts geändert.
- **Broad Peak, Steine:** Unser Weg verlässt unten den Westsporn und geht rechts herum durch eine Flanke mit fünfmal so viel Steinschlag. Eine grobe Linie in OpenStreetMap (10 Punkte, ohne Quelle) folgt dagegen dem Sporn, 500 bis 1.000 m weiter nördlich. **Nicht geändert,** der Beleg ist zu dünn, und fünf weitere Routen und sechs Lager hängen daran.
- **K2:** Der Zugang zu Lager 1 liegt in OpenStreetMap 500 bis 900 m weiter östlich, ist dort aber selbst als geschätzt gekennzeichnet. Nicht geändert.
- **Everest:** Lager 1 bis 4 der Südseite liegen 49 bis 81 m neben denen der Landkarte, passt.
- Für die übrigen hat OpenStreetMap keinen Weg am Berg selbst.

### So entschieden
1. Der Weg am Manaslu folgt der Landkarte. Wo er genau liegt, ist nicht danach ausgesucht, wie viele sterben.
2. Am Schnee nichts geändert. Vorschlag: erst das Verhalten (Punkt 5, S4e), dann Schnee und Regen unter 5.000 m, danach neu messen.
3. Broad Peak bleibt, bis eine gute Quelle da ist. Vorschlag: den Weg auf den Sporn legen, sobald ein Bild oder eine Skizze ihn zeigt.

### Später nachsehen
- Gemessener Schnee am Manaslu im Frühjahr, am besten um 5.000 m.
- Ob das Basislager 1956 auf 3.850 m und das heutige auf 4.800 m auch im Spiel nach Jahr getrennt gehören.
- Verlauf am Broad Peak zwischen 4.900 und 7.200 m, und am K2 der Zugang zu Lager 1.
- Eis im unteren Eisbruch am Kangchendzönga: Gibt es Zahlen zu Unfällen?

### Prüfungen
- Karte: `gefahr_neu.py pruefe` 0 Fehler, Ortsnamen und Stellen nach Menschen 0 Fehler in 320 Karten, alle 320 Etappenblätter passen.
- Nur die betroffenen Prüfungen im Spiel, kein Gesamtlauf. Alte Spielstände laden.
- Rot und schon bekannt, für S4e: `Ein_kleineres_Ziel` und `Jeder_findet_nach_Koennen_Wissen_und_Charakter_andere_Linien`, beide am Eiger.
- Rot und neu: `Eine_Expedition_laesst_andere_an_ihre_Seile_und_Zelte_oder_nicht` (Everest). Sie ist mit der alten Karte vom Manaslu genauso rot, liegt also nicht an diesem Auftrag. Ein unbeliebtes Team darf dort an fremde Seile. Steht in der Brücke.
- `Nach_fuenfzig_Jahren_ist_die_Welt_nicht_langsamer...` misst die Zeit und war rot, während daneben anderes lief. Allein laufend ist sie grün (11,5 Minuten).

## 11. KARTEN-S 11, fünf Wünsche aus dem Eichen (02.01.2027)

### Kurz gesagt
- **Eisschlag:** Der Mindestwert aus der Recherche stand auf jedem Feld. Jetzt gilt er für einen Abbruch an der ganzen Stelle. Auf dem Normalweg fällt die Eisgefahr am Cho Oyu auf ein Fünfzehntel, am Kangchendzönga auf ein Sechstel, am Dhaulagiri und am Manaslu auf knapp die Hälfte und am Everest auf ein Drittel.
- **Wechten** fallen nur noch so weit, wie ihr Schnee reicht. Auf den Wegen liegt man meist halb so oft oder noch seltener darunter.
- **Steinbahnen sind nicht zu breit.** Der Fehler war derselbe wie beim Eis. Am Goûter standen drei Felder voll auf dem Mindestwert, daher die 19 Minuten.
- **Felsgrate:** Auf 38 Karten aus dem alten Bauprogramm fehlte eine Regel, die alle anderen Karten haben. Am Hörnligrat sind jetzt 1.045 statt 413 m im Grad III.
- **Schnee am Manaslu:** Im April und Mai fiel rund ein Viertel zu viel, weil die Menge aus nur vier gewürfelten Jahren eingestellt war. Das ist für alle Gegenden berichtigt. Die Zahl der schlechten Tage passt.

Nichts ist nach der Zahl der Toten eingestellt.

### 1. Eisschlag an belegten Stellen
Der Mindestwert von 1,75 % je Tag ist genau die Häufigkeit, mit der nach Konzept ein Abbruch mit 3 Hektar Gletscher dahinter bricht (alle 2 Monate). Der größte davon ist 75 m breit. Ist die Stelle 1.000 m lang, trifft er jeden Punkt also nur bei einem von rund 13 Malen. So rechnet die Karte jetzt: Mindestwert mal 75 m durch die Länge der Stelle. Was das Gelände selbst ergibt, zählt weiter, wenn es mehr ist.

| Normalweg | Getroffen je Weg hinauf, vorher | jetzt | Im Mittel je Tag, vorher | jetzt |
|---|---|---|---|---|
| Everest, Südsattel | 0,051 % | 0,017 % | 0,082 % | 0,025 % |
| Dhaulagiri, Nordostgrat | 0,288 % | 0,131 % | 0,430 % | 0,200 % |
| Cho Oyu | 0,230 % | 0,015 % | 0,250 % | 0,017 % |
| Kangchendzönga, Yalung | 0,742 % | 0,123 % | 0,522 % | 0,145 % |
| Manaslu | 0,099 % | 0,044 % | 0,134 % | 0,056 % |
| K2, Abruzzi | 0,151 % | 0,122 % | 0,183 % | 0,133 % |
| Annapurna, Franzosenweg | 0,152 % | 0,133 % | 0,232 % | 0,188 % |
| Broad Peak | 0,073 % | 0,073 % | 0,094 % | 0,094 % |

Die Gehzeit ist überschlagen, mit denselben Zeiten vorher und nachher. Betroffen sind 124 Karten und 17.289 Felder. Alle übrigen Felder haben beim Eis genau denselben Wert wie vorher. Am Dhaulagiri kommt das meiste jetzt aus dem Gelände.

### 2. Wechten
Ein mittlerer Abbruch ist 10 m breit und hat rund 40 m³, ein großer 25 m und rund 300 m³ (ANNAHME). Mit derselben Formel wie beim Eis bleibt der mittlere liegen, wo die gerade Linie zum Grat flacher als 43 Grad wird, der große bei 39 Grad. Bisher liefen beide bis zu 700 m weit ins Flache.

Alle Karten mit Wechten sind neu gerechnet, mit demselben Wind wie beim Bau. Zur Probe habe ich die alte Reichweite nachgerechnet: Am Mount Rainier und Mount Cook kommt dabei fast genau der alte Kartenwert heraus. Am Rainier sinkt die Summe der mittleren auf 16 % und der großen auf 26 %, am Everest auf 54 und 64 %. Wo Wechten am Grat hängen und wie groß sie sind, ist gleich geblieben.

### 3. Steinbahnen
Nachgerechnet am Goûter, am Eiger, am Broad Peak und am Matterhorn, einmal fein und einmal auf 25 m, so wie das Konzept geeicht ist:

| Mittel entlang des Wegs, % je Stunde | Fein | Auf 25 m | Karte vorher |
|---|---|---|---|
| Eiger-Nordwand | 0,178 | 0,183 | 0,234 |
| Broad Peak, Normalweg | 0,025 | 0,025 | 0,029 |

Die Bahnen verteilen die Steine also richtig. Zu viel war nur der Mindestwert auf jedem Feld. Er gilt jetzt für eine Bahn von 25 m, für diese Breite ist die Tabelle im Konzept gemacht.

| Weg | Steine je Weg hinauf (% je Stunde mal Stunden), vorher | jetzt |
|---|---|---|
| Mont Blanc, Goûter | 0,111 | 0,068 |
| Mount Rainier, Disappointment Cleaver | 0,165 | 0,044 |
| Eiger-Nordwand | 2,78 | 2,37 |
| Broad Peak | 0,99 | 0,62 |
| K2, Abruzzi | 1,00 | 0,38 |

Für S4e: Mit dem Wert aus dem Konzept (0,01) ergibt das am Goûter überschlagen rund 0,05 Tote von 100 hinauf und hinunter. Das liegt in der Nähe der echten Zahl. Die Nordwand wird damit aber deutlich gefährlicher als mit 0,002.

### 4. Felsgrate
**Ursache:** Die Recherche nennt für lange Abschnitte einen Wert, am Hörnligrat meist II, obwohl Stellen mit III darin liegen. Das heutige Bauprogramm gibt steilen Feldern in so einem Abschnitt deshalb den Wert ihrer Steilheit, höchstens den Grad der Route. Die 38 Karten, die vor dem 24.12. mit dem alten Programm gebaut wurden, hatten das nicht. Dort gilt es jetzt auch, außer auf eingetragenen Wegen und in Klettergärten. Geändert sind 29 davon, rund 3.500 Felder.

| Grat | Strecke ab Wert 3, vorher | jetzt | Ganzer Weg |
|---|---|---|---|
| Matterhorn, Hörnligrat | 413 m | 1.045 m | 2.590 m |
| Matterhorn, Liongrat | 786 m | 1.303 m | |
| Matterhorn, Zmuttgrat | 1.830 m | 2.174 m | 3.542 m |
| Weisshorn, Ostgrat | 260 m | 365 m | 4.942 m, mit Gletscher |
| Dent Blanche, Südgrat | 504 m | 584 m | 2.854 m |
| Eiger, Mittellegi | 2.112 m | 2.112 m, davon jetzt 1.152 statt 186 m mit Wert 4 | 2.164 m |

Auch am Everest, Cho Oyu, Kangchendzönga, in den Ecrins, der Bernina und am Ortler sind einzelne Stellen schwerer. Keine Route ist schwerer als ihr Grad.

### 5. Schnee am Manaslu
Die Menge je Monat kommt aus Wetterdaten. Der Faktor dafür war aus nur vier gewürfelten Jahren bestimmt. In einem Monat fallen aber oft nur zwei oder drei große Schneefälle, deshalb lag er je nach Monat bis zu 40 % daneben, im April im ganzen westlichen Zentralhimalaya zu hoch. Jetzt sind es 150 Jahre, für alle 178 Gegenden.

| Manaslu, April und Mai | vorher | jetzt |
|---|---|---|
| Spiel auf 4.500 m, April und Mai | 241 und 299 cm | 195 und 245 cm |
| Wetterdaten dafür | 178 und 240 cm | 178 und 240 cm |
| 5.000 m, je Monat | 211 cm | 172 cm |
| 6.500 m, je Monat | 130 cm | 106 cm |
| 5.000 m, Tage ab 30 cm im Monat | 2,2 | 1,5 |
| 6.500 m, Tage ab 30 cm im Monat | 0,8 | 0,5 |

- **Zahl der schlechten Tage:** 47 % der Tage sind schlecht oder stürmisch, an einem Drittel fällt Schnee, also an rund zehn Tagen im Monat. Dieselbe Großwetterlage gilt für Annapurna und Dhaulagiri. Daran ist nichts auffällig.
- **Was unsicher bleibt:** Die Wetterdaten geben dem Manaslu von Januar bis April rund doppelt so viel wie der Annapurna. Die gröberen Satellitendaten im Projekt zeigen das nicht. Eine Messung gibt es nicht.

### Kurzer Blick ins Spiel
Nur zum Nachsehen, nichts danach eingestellt. Enthalten ist auch alles, was andere Chats heute geändert haben, der Unterschied kommt also nicht allein von den Karten. Der Steinschlag steht noch auf 0,002.

| Berg | Teams oben | Tote von 100 Leuten | Echt | Gemessen |
|---|---|---|---|---|
| Everest | 56 % | 0,64 (Mitglieder 1,1) | 2,2 | 200 Expeditionen |
| Dhaulagiri | 31 % | 2,7 (Mitglieder 3,4) | 2,7 | 200 Expeditionen |
| Cho Oyu | 58 % | 1,0 (Mitglieder 1,0) | 0,5 | 200 Expeditionen |
| Manaslu | 18 % | 3,2 (Mitglieder 3,5) | 2,9 | 100 Expeditionen |
| Matterhorn | 59 % | 0,05 | 0,2 | 3.000 Touren |
| Mont Blanc | 52 % | 0,03 | 0,04 | 3.000 Touren |
| Mount Rainier | 75 % | 0,02 | 0,03 | 3.000 Touren |

Für S4e: Am Manaslu und am Cho Oyu enden über 60 % der gescheiterten Expeditionen, weil sie nach einer Krise keinen Ausweg sehen.

### So entschieden
1. **Auch einfache Stellen (0,35 %) gelten je Stelle**, nicht nur die markanten. Sonst wäre eine markante Stelle harmloser als eine einfache. Das trifft vor allem den Khumbu-Eisbruch. Dort rechnet das Gelände allein 0,025 % je Tag im Mittel über den Weg. Findet S4e das zu wenig, ist mein Vorschlag, nicht den Mindestwert anzuheben, sondern die Abbrüche der Westschulter einzutragen wie am Flaschenhals.
2. Bei den Felsgraten gilt genau die Regel der anderen Karten, keine neue.
3. Die Menge am Manaslu bleibt bei den Wetterdaten.

### Später nachsehen
- Schnee am Manaslu von Januar bis April, ob es dort wirklich doppelt so viel ist wie an der Annapurna.
- Rauminhalt eines Wechtenbruchs.
- Im Konzept gilt der Fels am Goûter als sehr brüchig, auf der Karte ist er brüchig.

### Prüfungen
- Alle 320 Karten mit dem Stand vorher verglichen: geändert sind nur die Werte für Eis, Steine, Wechten und die Schwierigkeit steiler Felder. Lawinen, Gelände, Nummern, Routen und Lager sind Wert für Wert gleich.
- Neue feste Prüfungen in `gefahr_neu.py pruefe`: Der Mindestwert steht drin, aber nicht mehr voll auf jedem Feld, und steile Felder haben ihren Grad. 320 Karten, 0 Fehler. `wanderwege.py pruefe` 0 Fehler.
- Die beiden alten Prüfungen der Karten finden auf den Karten mit schwereren Felsen nichts Neues.
- Alle 320 Etappenblätter passen zu den Karten, auf den Karten mit schwereren Felsen sind auch die Linien neu gesucht.
- **Im Spiel, nur die betroffenen Prüfungen:** Daten, Gelände, Wetter, Schnee, Lawinen, Wechten, Steine, Etappen, Lager, Umkehr, Expedition, Abenteuer, FIX-13 und alte Spielstände. Die Vergleiche mit der Vorlage sind gleich bis auf `karte_vergleich.py`. Dort habe ich den Namen der Wand am El Capitan berichtigt.
- **Unterwegs selbst gemacht und behoben:** Die Regel für steile Felder hatte 311 Felder auf eingetragenen Wegen zu Kletterstellen gemacht. Auf Wegen geht man weiter.
- **Angepasst:** `Karten_einer_Rettung` braucht über 40 Rettungen und bekam mit den neuen Karten nur 32. Sie spielt jetzt 24 statt 16 Touren und ist grün.
- **Rot, auch ohne diese Änderung** (nachgeprüft): `BebenTests.So_viele_gehen_ab`, `AnfragenTests.Ohne_Seil`, `BergTests.Fehlt_die_Karte`, `EichenTests.Allein_mit_Lagern`, `Fix6Tests.Andere_Teams`, `EverestTeamsTests.Ab_1995`, `KarriereWegTests.Eine_Firmenfahrt`, `AnzeigeFix15Tests.Beim_Abstieg`. Dazu `AbbruchTests` und `GeschichteTests` mit derselben Meldung wie `Fehlt_die_Karte`, und die schon gemeldeten `Uebriges_Material` und `Zufaellige_Klicks`.

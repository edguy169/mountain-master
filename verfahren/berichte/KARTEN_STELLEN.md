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

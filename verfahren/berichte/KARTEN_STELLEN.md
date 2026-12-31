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


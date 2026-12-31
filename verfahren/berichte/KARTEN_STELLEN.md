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

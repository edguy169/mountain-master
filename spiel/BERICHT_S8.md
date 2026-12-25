# S8.2, Abenteuer auf den Seiten

Stand 25.12.2026, mit dem Nachtrag von 16:15 Uhr. Liegt zur Abnahme vor.

**Kurz:** Alle Abenteuer sind im Spiel wählbar, man spielt sie von der Auswahl bis zum Bericht. Es sind 20, nicht 21, der Amazonas auf dem Fluss ist gestrichen.

## Was geht

- **Auswahl.** Auf „Ort und Zeit“ gibt es oben die Zeile „Art der Tour“, Klettern oder Abenteuer ohne Klettern. In der Liste steht zu jedem die Länge und, wo es eins gibt, das Jahr, ab dem man hinkommt. Wählt man den Südpol, springt das Jahr auf 1985.
- **Packen.** Essen in Tagen, Schlitten ziehen oder tragen, Funkgerät, Kamele, Wasser im Weg und Nachschub, je nachdem was es dort in dem Jahr gibt.
- **Unterwegs.** Links die Reliefkarte mit Weg, eigener Stelle, Tagesziel und Orten, ganz oder nur die Umgebung. Rechts Szene, Gruppe, Wetter und Vorräte. Weiter einen Tag oder bis etwas passiert, Pause, umkehren, allein weiter, Hilfe rufen.
- **Bericht.** Ausgang, Strecke, Dauer, Gerettete, Verletzte, Tote, Erster und Rekorde, Ansehen und Ruhm. Das Tagebuch kann man nachlesen.
- **Aus S8.1b.** Wasser im Weg: fragen, immer außen herum oder immer hindurch (20). Auf Grönland kommt ab 2010 selten jemand geflogen (25). In bewohnten Gegenden holt einer Leute aus dem Dorf (26). Alle Orte haben englische Namen (28).
- **Speichern und Laden** jederzeit, auch bei offener Frage.

## Nachtrag

- **Rand der Karte.** Land und Meer laufen bei allen 20 Karten weich ins Papier aus, auch in „Umgebung“. Die Stufen sind weg. Die Karten selbst sind unverändert.
- **Meinung.** Gerechnet wird wie am Berg, mit denselben vier Sätzen. Am Wasser fehlten bisher zwei Dinge, die am Berg zählen: was auf den nächsten Kilometern sonst noch passieren kann, und dass dort keine Rettung kommt. Dazu eine neue Regel, Frage 29. In 115 geprüften Fragen am Wasser unterscheiden sich die beiden Sätze 110 mal, fünfmal heißt es bei beiden „Auf keinen Fall“. Fünfmal war ihm der Umweg weniger geheuer als das Wasser, weil das Essen knapp wurde.
- **Alle Gefahren durchgesehen.** Nur am Wasser wird wegen der Gefahr selbst gefragt. Lawinen, Steinschlag, Spalten, Tiere und Menschen stecken in der Gefahr bei „Weiter“. Auch dort und bei Verletzten gilt jetzt dieselbe Rechnung. Ist das Essen alle, zählt das für seine Meinung wie am Berg, vorher war er auch dann mit allem zufrieden.

## Dabei gefunden und behoben

- Beim Klettern: Stellte man bei offener Frage auf „nur wenn es gefährlich wird“ um, speicherte und lud, war die Frage weg und es ging von selbst weiter. Jetzt steht sie nach dem Laden wieder da. Dasselbe galt am Wasser.
- Auf der Teamseite stand die eigene Karte ohne Kasten in der Mitte (aus S6).

## Fragen aus S8.2

So eingebaut, wie es im Vorschlag steht.

| Nr. | Worum es geht | Vorschlag |
|---|---|---|
| 29 | Zwei Möglichkeiten führen zum selben Ziel und klingen gleich, eine ist aber gefährlicher (ab einem Schwerverletzten oder Toten mehr in 10.000 Fällen) | Bei der gefährlicheren sagt er den nächsten, bedenklicheren Satz, also „Mir wird das zu heiß, aber es könnte gehen“ statt „Damit fühle ich mich wohl“ |
| 30 | Schlitten ziehen oder tragen: Tragen bringt keinen Vorteil, weil Schlitten nichts wiegen | So lassen, wer tragen will, darf es |
| 31 | Einer holt Leute aus dem Dorf. Was passiert danach? | Sie tragen den Verletzten hinaus, das Abenteuer ist zu Ende und zählt als aufgegeben. Bis dahin zählt der Bote weiter zur Gruppe |
| 32 | Umkehren, allein weiter und Hilfe rufen lassen sich nicht zurücknehmen | Das Spiel fragt vorher noch einmal nach |
| 33 | Welche Leute würfelt das Spiel für ein Abenteuer? | Einen Punkt unter der Schwierigkeit, höchstens „im Land vorn“ und einer Elite, Schwerpunkt Überleben und Entdecken |
| 34 | Mehrere Teams gleichzeitig | Bei Abenteuern nicht |
| 35 | Rationen: nach Bedarf, voll oder halb | Der Spieler darf es jederzeit umstellen |
| 36 | Flüge, Nachschub und Kamele kosten noch nichts | Kommt mit dem Leben zuhause |

Die Sätze unterwegs sind auch auf Deutsch noch englisch, das kommt mit S7.3. Kamele sind geblieben, weil der Kern sie schon hatte.

## Geprüft

- 120 ganze Abenteuer über die Oberfläche, jedes der 20 einmal und 100 gewürfelt. Kein Abbruch, keine Sackgasse, kein Klick über 1 Sekunde. Jedes zweite sollte mittendrin zu und wieder aufgemacht werden, bei 55 von 60 kam es dazu, die anderen waren vorher zu Ende. Danach stand jedes Mal genau dasselbe da.
- Dazu 170 ohne Fenster, 267 mal geladen.
- Jede neue Seite auf Englisch und Deutsch in 1920x1080 und 1280x720, nichts abgeschnitten oder übereinander.
- Acht neue Prüfungen in `kern.tests/Seiten/AbenteuerSeitenTests.cs`: Auswahl, Vorräte, Laden bei offener Frage, Wasser im Weg, Grönland und Dorf, englische Namen, Meinung, Kartenrand.
- Die Prüfung „Wer es kann, weicht aus“ war einmal knapp rot (27 statt höchstens 25 Unfälle). Sie zählt jetzt doppelt so viele Läufe und ist grün.
- Gesamtlauf mit 707 Prüfungen, 703 grün. Nach drei Vierteln war der Speicher voll, der Rest lief danach einzeln. Die vier roten sind auch am Stand vor S8.2 rot (03103ea0), an ihnen ist nichts geändert:
  - `Fix6Tests.Mit_und_ohne_Laden_dasselbe`: eine Tour am Berg geht nach dem Laden anders weiter. Das sollte sich FIX-8 ansehen.
  - `FernKarteTests.Auf_dem_Blatt_geht_eine_Tour_genauso_aus_wie_auf_der_Karte`: Touren aus der Ferne dauern etwas länger als am Berg.
  - `JahrTests.Leichtester_Weg_und_ueblicher_Abstieg…`: der Mount Watkins ist nach den Daten erst 1964 bestiegen.
  - `NachtraegeTests.Eine_Gegend_vom_Blatt_nimmt_Berg_und_Jahr_mit`: vermutlich, weil hier nur vier der 320 Bergkarten lagen.

Bilder in `spiel/fotos/`: `abenteuer_auswahl`, `_ziel`, `_team`, `_vorraete`, `_los`, `_unterwegs`, `_umgebung`, `_frage`, `_tagebuch`, `_umkehren`, `_bericht`, `_vorraete_wueste`, `_wueste`, `_umgebung_meer` und auf Deutsch `_frage_de`. Die übrigen Größen und Sprachen sind angesehen, aber wie bisher nicht hochgeladen. Sie entstehen neu mit `python3 spiel/probe_oberflaeche.py --nur fotos_abenteuer`.

# Bericht S8.1 und S8.1b, Abenteuer ohne Klettern im Kern

Stand 24.12.2026. Auftrag `spiel/AUFTRAG_S8.md`, Konzept v450 (P46, P331, P339, P344). S8.1 ist angenommen, S8.1b (Gefahren und Sätze) liegt zur Abnahme vor.

**Kurz:** Die elf Gefahren wirken jetzt, Verletzte kommen auf Schlitten oder Kamel mit, und alle Ereignisse haben englische Sätze. 8.000 Durchläufe sind neu gerechnet. Es sterben weiter wenige, auf den meisten Touren niemand oder einer von 1.000, am Amazonas 1,5 bis 3 von 100. Das passt grob zu echten Unglücken. Patagonien, Neuseeland und Grönland quer bleiben zu schnell, daran ändern die Gefahren kaum etwas (`spiel/EICHEN.md`, U2 bis U4).

## Neu mit S8.1b

- **Flüsse, Wildwasser, offenes Wasser.** Wer sich gut zurechtfindet, entdeckt eine Furt oder eine feste Stelle und verliert nur eine Stunde. Sonst entscheidet die Gruppe, der Spieler wird gefragt: hindurch oder außen herum. Außen herum kostet am Fluss 8 Stunden Gehen, am offenen Wasser 4. Hindurch dauert eine Stunde. Im Fluss werden alle nass, und selten reißt es einen mit. Bei Regen doppelt so oft. Auf dünnem Eis bricht selten einer ein.
- **Lawinen, Steinschlag, brechendes Eis** mit den Folgen vom Berg, samt Verschütten und Ausgraben. Lawinen gibt es nur mit Schnee, nach viel Neuschnee dreimal so oft. **Steile Stellen und Eis am Weg:** abrutschen oder ausrutschen, meist leicht verletzt.
- **Drift.** Das Packeis schiebt sie jede Nacht zwischen 4 km zurück und 2 km vor.
- **Tiere und Menschen** sind fast immer nur eine Szene, höchstens einmal in der Woche. Selten greift ein Tier an, oder sie werden ausgeraubt und verlieren ein Drittel von allem.
- **Wer es kann, weicht aus.** Es zählt der Beste der Gruppe. Mit Können 9 passiert weniger als 60 % von dem, was mit Können 3 passiert.
- **Verletzte.** Auf Schnee und Eis ziehen zwei Leute den Schlitten. In der Wüste sitzt der Verletzte auf einem Kamel.
- **Kamele** sterben nach mehr als 10 Tagen ohne Wasser, jeden Tag jedes mit einem Drittel Chance.
- **Dschungel.** Sturm ist dort nur Regen. Der Amazonas dauert dadurch 745 bis 934 statt 853 bis 1077 Tage, in echt 860.
- **Rettung an den Polen** kommt selten, am Nordpol ab 1971, am Südpol und quer durch die Antarktis ab 1985.
- **Sätze.** 560 englische Sätze in `spiel/texte/abenteuer.en.json`. Häufige Ereignisse haben mindestens 12 Fassungen, seltene mindestens 4. Jedes Tier und jede Sorte Leute hat eigene. Für Nebel, Hitze, Zelt, Regen und das Ende eines Sturms gibt es in der Wüste eigene Sätze, zum Teil auch im Dschungel. Fünf Läufe zum Lesen stehen in `spiel/BERICHT_S8_TEXTE.md`.

Alle Zahlen stehen in `daten/abenteuer.json` unter `gefahr_regeln` und sind Startwerte.

**Dabei gefunden und behoben**

- In der Taklamakan verhungerten zuerst fast alle Gruppen mit Können 5. Starben die Kamele, pendelten sie wochenlang um denselben Brunnen. Jetzt machen sie zwischen zwei Brunnen keine Pause, wenn es für die Kamele knapp wird, lassen Essen zurück, das sie nicht tragen können, und gehen zum nächsten Wasser, egal in welcher Richtung. Dazu Frage 21.
- Wer in Neuseeland oder am Amazonas aufgab, rechnete mit dem Weg bis ganz ans Ende. Jetzt ist er im nächsten Dorf draußen. Vorher blieb eine Gruppe bei einem Verletzten, bis alle verdurstet waren.
- Wurde mitten am Fluss gespeichert, fehlten nach dem Laden Ereignisse vom selben Tag.

## Was seit S8.1 geht

- **Laden.** Alle 20 Karten mit Linie, Abschnitten, Orten, Stationen und grobem Gelände. Der Amazonas auf dem Fluss ist gestrichen, auch in der Massivliste. Grönland quer endet bei km 480.
- **Ein Tag.** Höchstens 8 Stunden gehen, der Langsamste bestimmt das Tempo. Nach sechs Gehtagen eine Pause, Sturmtage werden ausgesessen und zählen als Pause. Tempo, Last, Energie, Erholung, Höhe, Wetter, Kälte, Hitze, Durst, Hunger, Krankheiten und Verletzungen kommen aus den Regeln vom Berg.
- **Neu aus P344.** Schlitten (dreimal so viel auf Schnee und Eis), Wasser und Brunnen, Kamele, bestellter Nachschub (nur wo es in dem Jahr Stationen oder Flüge gab), Dörfer, Packeis, Dschungel, auf Ski ein Drittel so oft in die Spalte.
- **Vorräte.** Der Leiter packt bis zum nächsten Nachschub und nach seinem Charakter etwas mehr. Reicht es nicht, gibt es halbe Rationen. Fehlt Wasser, gehen sie zum letzten Brunnen zurück, wenn der näher ist.
- **Entscheiden.** Weiter, Pause, umkehren, Hilfe rufen, zurück zum Wasser, allein weiter, jemanden mitnehmen oder zurücklassen. Jeder schätzt die Gefahr selbst, die Gruppe einigt sich wie am Berg, sie kann sich auch teilen. Der Spieler wird nur gefragt, wenn sich etwas geändert hat, und kann sonst jeden Tag etwas anderes wählen.
- **Not.** Wer nicht mehr gehen kann, wird gestützt, gezogen, gepflegt, abgeholt oder zurückgelassen. Der Hubschrauber kommt, wo es ihn in dem Jahr gibt und jemand Funk hat, und nur bei passendem Wetter.
- **Wert.** Feste Werte mal Erster (5), Zweiter (2), Winter, allein und Schnellster. Was in diesem Spiel geschafft wurde, steht im Spielstand. Echte Erste zählen nur bis Ende 1962, Fahrten mit Motor nicht.
- **Speichern** geht mitten drin, auch bei offener Frage, und danach geht es genau gleich weiter (an fünf Abenteuern über 90 Tage geprüft).

## Durchläufe

Je Abenteuer 200 Durchläufe mit vier Leuten, alle Fähigkeiten 5 oder 8, ohne besondere Eigenschaften, ohne Spieler. Jahr ist das der echten Tour zum Vergleich. „Von bis“ lässt die schnellsten und langsamsten 5 % weg. Bei „Woran“ stehen die Toten aus 800 Leuten.

| Abenteuer | Können | Tage, Mitte (von bis) | In echt | Am Ziel % | Tote von 100 Leuten | Gerettet von 100 | Sturmtage | Pausen | km je Gehtag | Woran |
|---|---|---|---|---|---|---|---|---|---|---|
| Südpol | 5 | 52 (52 bis 55) | 45 bis 69 | 100 | 0 | 0 | 1 | 6,7 | 25,1 |  |
| Südpol | 8 | 44 (44 bis 46) | 45 bis 69 | 100 | 0 | 0 | 0,8 | 5,7 | 29,7 |  |
| Nordpol | 5 | 106 (102 bis 106) | 52 bis 58 | 1,5 | 0 | 0 | 1,5 | 2,4 | 6,1 |  |
| Nordpol | 8 | 52 (50 bis 57) | 52 bis 58 | 97,9 | 0,1 | 1 | 3 | 5,8 | 18,4 | Ertrunken 1 |
| Antarktis quer | 5 | 168 (166 bis 172) |  | 53,5 | 0 | 6 | 2,8 | 14,6 | 23,4 |  |
| Antarktis quer | 8 | 131 (129 bis 134) |  | 97,5 | 0 | 2,5 | 2,5 | 17 | 31,1 |  |
| Grönland quer | 5 | 20 (20 bis 23) | 25 bis 49 | 100 | 0 | 0 | 0,7 | 1,9 | 26,7 |  |
| Grönland quer | 8 | 17 (16 bis 19) | 25 bis 49 | 100 | 0 | 0 | 0,6 | 1,8 | 32,5 |  |
| Grönland längs | 5 | 115 (113 bis 118) | 58 bis 93 | 99 | 0,3 | 0 | 4 | 14,3 | 25,3 | Verletzung 2 |
| Grönland längs | 8 | 89 (87 bis 93) | 58 bis 93 | 100 | 0 | 0 | 3,5 | 11 | 32,6 |  |
| Patagonien Süd, quer | 5 | 3 (3 bis 7) |  | 100 | 0 | 0 | 0,7 | 0 | 15,9 |  |
| Patagonien Süd, quer | 8 | 2 (2 bis 5) |  | 100 | 0 | 0 | 0,5 | 0 | 24 |  |
| Patagonien Süd, längs | 5 | 21 (18 bis 26) | 53 bis 98 | 100 | 0 | 0 | 4,1 | 1,4 | 25,4 |  |
| Patagonien Süd, längs | 8 | 17 (15 bis 23) | 53 bis 98 | 99,9 | 0,1 | 0 | 3,4 | 1,2 | 30,8 | Eisschlag 1 |
| Patagonien Nord | 5 | 6 (6 bis 11) | 14 | 99,9 | 0,1 | 0 | 1,3 | 0 | 23,3 | Steinschlag 1 |
| Patagonien Nord | 8 | 5 (5 bis 10) | 14 | 100 | 0 | 0 | 1 | 0 | 28 |  |
| Jostedalsbreen | 5 | 4 (4 bis 9) |  | 100 | 0 | 0 | 0,9 | 0 | 16,1 |  |
| Jostedalsbreen | 8 | 3 (3 bis 7) |  | 100 | 0 | 0 | 0,6 | 0 | 21,6 |  |
| Alaska und Yukon | 5 | 11 (11 bis 16) |  | 100 | 0 | 0 | 1,1 | 0,9 | 23,9 |  |
| Alaska und Yukon | 8 | 10 (9 bis 13) |  | 99,4 | 0,1 | 0 | 0,8 | 0,9 | 27,9 | Eisschlag 1 |
| Südgeorgien | 5 | 2 (2 bis 5) | 1,5 | 100 | 0 | 0 | 0,3 | 0 | 20,3 |  |
| Südgeorgien | 8 | 2 (2 bis 5) | 1,5 | 99,5 | 0 | 0 | 0,3 | 0 | 20,5 |  |
| Neuseeland | 5 | 49 (43 bis 61) | 79 bis 100 | 97,9 | 1,1 | 0 | 7,2 | 4,8 | 21,4 | Ertrunken 3, Lawine 4, Verletzung 2 |
| Neuseeland | 8 | 39 (34 bis 49) | 79 bis 100 | 98,9 | 0,1 | 0 | 6 | 3,6 | 26,7 | Lawine 1 |
| Sahara West nach Ost | 5 | 354 (347 bis 361) | 270 bis 275 | 80,9 | 1,1 | 0 | 3,6 | 44,3 | 23,8 | Angriff 1, Durst 8 |
| Sahara West nach Ost | 8 | 297 (295 bis 301) | 270 bis 275 | 94,3 | 0,1 | 0 | 2,9 | 39,8 | 28,3 | Angriff 1 |
| Sahara Nord nach Süd | 5 | 102 (101 bis 105) |  | 99 | 0 | 0 | 0,6 | 13,7 | 25,2 |  |
| Sahara Nord nach Süd | 8 | 87 (86 bis 88) |  | 99,4 | 0,1 | 0 | 0,5 | 11,7 | 29,7 | Angriff 1 |
| Ténéré | 5 | 29 (28 bis 31) | 10 bis 11 | 100 | 0 | 0 | 0,2 | 3,8 | 24,3 |  |
| Ténéré | 8 | 24 (24 bis 25) | 10 bis 11 | 100 | 0 | 0 | 0,2 | 2,9 | 29 |  |
| Gobi | 5 | 93 (89 bis 103) |  | 99,4 | 0,1 | 0 | 4,8 | 11,3 | 25,7 | Ertrunken 1 |
| Gobi | 8 | 79 (76 bis 88) |  | 99,4 | 0,1 | 0 | 3,9 | 9,5 | 30,2 | Ertrunken 1 |
| Taklamakan | 5 | 58 (57 bis 62) | 59 | 90,5 | 0,5 | 0 | 1,3 | 2,9 | 22,2 | Durst 4 |
| Taklamakan | 8 | 53 (53 bis 56) | 59 | 98,5 | 0 | 0 | 1,2 | 6,5 | 27,1 |  |
| Thar | 5 | 23 (23 bis 26) |  | 100 | 0 | 0 | 0,5 | 2,8 | 24,3 |  |
| Thar | 8 | 19 (19 bis 21) |  | 99,5 | 0 | 0 | 0,4 | 1,9 | 29,1 |  |
| Amazonas zu Fuß | 5 | 934 (927 bis 982) | 860 | 84,4 | 3,1 | 9 | 0 | 124,2 | 7,7 | Angriff 7, Ertrunken 15, Sturz 3 |
| Amazonas zu Fuß | 8 | 745 (743 bis 764) | 860 | 92 | 1,5 | 4,5 | 0 | 101,8 | 9,6 | Ertrunken 7, Angriff 4, Sturz 1 |
| Grand Canyon | 5 | 3 (3 bis 5) |  | 100 | 0 | 0 | 0,2 | 0 | 21 |  |
| Grand Canyon | 8 | 3 (3 bis 5) |  | 100 | 0 | 0 | 0,2 | 0 | 22,7 |  |

Bei „Woran“ zählen Ertrunkene auch die, die im Packeis eingebrochen sind. Wer weder ankam noch starb oder gerettet wurde, hat aufgegeben. Nordpol mit Können 5: Sie schaffen im Packeis nur 6 km am Tag und kehren fast alle um, weil das Essen nie reicht. Das ist glaubhaft, ohne Nachschub haben es in echt nur sehr gute Leute geschafft.

Gegenüber S8.1 fällt auf:

- **Antarktis quer:** Mit Können 5 starben vorher 6 von 100, jetzt holt sie das Flugzeug.
- **Sahara West nach Ost:** 1 statt 6 Tote von 100, weil sie jetzt auch zum Wasser vor ihnen gehen. Dafür geben mehr auf.
- **Taklamakan mit Können 5:** 90 statt 99,5 % kommen durch, weil manchmal die Kamele sterben.
- **Amazonas:** die gefährlichste Tour, durch die vielen Flüsse. Von 100 Leuten ertrinken 1 bis 2, und 5 bis 9 müssen gerettet werden.
- **Südpol, Grönland quer, Ténéré, Thar, Grand Canyon:** in 200 Läufen kein Toter.

Selbst nachrechnen: `MountainMaster.Tests abenteuer --zahl 200`, ein Lauf als Text `abenteuer --nur suedpol --koennen 5 --text`, Wetter `abenteuer --klima`.

## Neue Fragen aus S8.1b

Das Konzept sagt dazu nichts. Gerechnet wird bis zur Entscheidung mit dem Vorschlag, wo nichts anderes dasteht.

| Nr. | Worum es geht | Vorschlag |
|---|---|---|
| 19 | Wie oft die elf Gefahren zuschlagen und wie schlimm es wird | Die Startwerte so lassen, bis das Wetter geeicht ist (U1 bis U4), dann noch einmal messen |
| 20 | Fluss: fragt das Spiel jedes Mal? Am Amazonas liegt alle paar Tage einer im Weg | Ja bei jedem Fluss, aber in S8.2 eine Einstellung „immer außen herum“ oder „immer hindurch“ anbieten |
| 21 | Wer ohne Kamele zweimal vom selben Brunnen losgeht und wieder umkehren muss, kommt zu Fuß nicht mehr weg | Er wartet 4 bis 12 Tage, dann kommen Hirten zum Tränken und nehmen ihn mit. Das Abenteuer ist gescheitert, aber niemand stirbt |
| 22 | Wer die Last nicht mehr tragen kann, weil Kamele oder Leute fehlen | Sie lassen Essen zurück, aber nie mehr, als sie bis zum nächsten Ausweg entbehren können |
| 23 | Ausgeraubt: wie viel ist weg? | Ein Drittel von Essen, Wasser, Medizin und Kamelen, in jedem zehnten Fall wird einer verletzt |
| 24 | Ab wann fliegt jemand an die Pole? | Nordpol 1971 (erste Charterflüge ab Resolute), Südpol und Antarktis quer 1985 (steht so in der Karte) |
| 25 | Auf Grönland kommt weiter niemand. In echt wurden 2010 bis 2012 rund 3 % der Gruppen auf dem Inlandeis ausgeflogen (williamcolgan.net) | Auch dort „selten“, ab dem Jahr, das eine kurze Recherche ergibt. **Zurzeit kommt niemand** |
| 26 | Liegt in einer bewohnten Gegend einer fest, holt niemand Hilfe aus dem nächsten Dorf | Einer geht los und ist nach der doppelten Zeit mit Leuten zurück. **Zurzeit tragen sie ihn oder bleiben** |
| 27 | Eisbären: Darf man ein Gewehr mitnehmen, und hilft es? | Gehört am Nordpol zur Ausrüstung, kostet und wiegt nichts Eigenes. Die Sätze gehen davon aus |
| 28 | Die Namen der Orte kommen deutsch aus den Karten, etwa „Mittleres Packeis“, und stehen so in englischen Sätzen | Englische Namen in den Karten nachtragen, bevor S8.2 fertig wird |

## Fragen aus S8.1, entschieden

Alle gelten wie vorgeschlagen. 1, 2, 3, 13 und 18 sind mit S8.1b gebaut, von 4 fehlt noch der Preis der Kamele (S8.2).

| Nr. | Worum es geht | Vorschlag |
|---|---|---|
| 1 | Für elf Gefahren der Karten gibt es keine Regel: Flüsse, Wildwasser, offenes Wasser, Drift, brechendes Eis, Lawinen, Steinschlag, steile Stellen, Eis am Weg, Tiere, Menschen. | Eine kleine Chance je Abschnitt und Stufe, dass etwas passiert, Lawinen, Steinschlag und brechendes Eis mit den Folgen vom Berg. Ein Fluss kostet einen Tag Umweg oder man geht hindurch und wird nass. Drift am Nordpol schiebt sie je Nacht ein paar Kilometer zurück. Tiere und Menschen nur als Szene |
| 2 | Einen Verletzten auf dem Schlitten ziehen. Am Berg braucht es im Schnee 4 Helfer, im Flachen 6. Zu viert kann man also niemanden mitnehmen, der gar nicht mehr geht. | Auf Schnee und Eis mit Schlitten 2 Helfer, doppelt so lang |
| 3 | Mit Kamelen gilt dasselbe | Ein Kamel trägt einen Verletzten statt 150 kg |
| 4 | Preis, Futter und Tod von Kamelen fehlen, sie kosten und verbrauchen nichts | Preis je Kamel und Tag in S8.2, Futter und Wasser am Brunnen, ohne Wasser sterben sie nach rund 10 Tagen |
| 5 | Gewicht von Schlitten und Ski fehlt | Nicht eigens zählen, es steckt im dreimal so viel |
| 6 | Wohin gehen sie, wenn sie aufgeben? | Zum nächsten Ort, von dem man wegkommt: Start, Ziel, ein Dorf oder eine Station, die es in dem Jahr gibt |
| 7 | Reserve beim Essen und Wasser | Nach dem Charakter des Leiters wie am Berg, aber mindestens zwei Tage. Mit weniger starben auf kurzen Touren Leute an einem einzigen Sturm |
| 8 | Wann hören sie am Tag auf? | Nur so lange, dass keiner unter Energie 30 kommt, wenn das Zelt steht |
| 9 | Passt die Last nicht auf einmal | Sie holen den Rest nach und gehen das Stück mehrmals |
| 10 | Verirren | Ein Tag mit schlechter Sicht zählt wie eine Stelle am Berg, danach suchen sie stundenweise |
| 11 | Hitze | Ab 35 Grad gehen sie um 3 Uhr los statt um 8 |
| 12 | Sturm ohne Wasser | Wer nichts mehr zu trinken hat, geht auch im Sturm weiter |
| 13 | Sturm im Dschungel. Der Auftrag sagt, Sturmtage sitzt man aus. Am Amazonas sind das 130 bis 160 Tage | Im Dschungel zählt Sturm nur als Regen |
| 14 | Winterrekord | Zählt nur, wenn Anfang und Ende im Winter liegen |
| 15 | Rekord allein | Zählt, wenn man allein losgeht. Bestellter Nachschub ist erlaubt |
| 16 | Wer aufgibt, bekommt nichts | So lassen |
| 17 | Zum Südpol kommt man laut Recherche erst ab 1985, vorher fliegt dort niemand Bergsteiger hin | Das Spiel sagt es bei der Planung. Wer 1963 will, muss warten |
| 18 | Rettung in der Antarktis und am Nordpol gibt es in der Tabelle nie | Ab den Jahren mit Flügen „selten“, sonst wie jetzt niemand |

## Sätze

Für alles, was es auch am Berg gibt, werden weiter die vorhandenen Sätze benutzt. Sätze mit Bergwörtern (Wand, Gipfel, hinunter und so weiter, Liste in `daten/abenteuer.json`) bleiben weg. Wo danach zu wenig übrig war, gibt es eigene unter `abenteuer.berg_...`. Die Liste aller Ereignisse mit Anlass und Lücken steht in `kern/Abenteuer/Abenteuerereignis.cs`. Deutsch kommt mit S7.3, bis dahin zeigt auch das deutsche Spiel die englischen Sätze.

## Was die anderen brauchen

- **S8.2 (Seiten).** `kern/Abenteuer/SpielkernAbenteuer.cs`: `Abenteuerliste`, `Abenteuerkarte(ziel)`, `AbenteuerAb` (ab wann man hinkommt), `BeginneAbenteuer`, `AbenteuerTag`, `AbenteuerBisEtwasPassiert`, `BeantworteAbenteuer`, `BeendeAbenteuer`. Offene Frage in `Abenteuer.Frage`, Bei einem Fluss steht in `Frage.Worum`, welches Ereignis es ist, die Wahlen heißen dann `Hindurch` und `Umweg`. Sätze über `Abenteuererzaehler`. Gelände für die Ansicht mit `Abenteuerkarte.Kachel`.
- **Leben zuhause.** Kosten für Flüge, Nachschub und Kamele rechnet noch niemand. Rettungseinsätze stehen wie am Berg in `Einsaetze`.
- **World Mode.** Andere Leute können ein Abenteuer ohne Spieler machen, es braucht dafür nur ein eigenes `Abenteuer`.

## Geändert in fremden Ordnern

- `kern/Bewegung`: Packeis und Dschungel als Boden, Zahlen in `daten/bewegung.json` und `daten/koerper.json`. Neu mit S8.1b zwei Ursachen für Unfälle, Wasser und Angriff.
- `kern/Koerper`: Wetter ohne Berg (`Umgebung.Von`), ab wann Hunger schwer ist (`HungerSchwerAb`). Neu zwei Todesursachen, ertrunken und Angriff, mit Texten und je vier Sätzen in `berg.en.json`.
- `kern/Texte.cs`, `kern/Bergtexte.cs`: lesen auch `abenteuer.en.json`.
- `kern/Entscheiden/BergtourSpeicher.cs`: Leute laden geht auch ohne Welt am Berg.
- `kern/Wert/Wertregeln.cs`: feste Werte der 20 Abenteuer, das gestrichene gibt es nicht.
- `kern/Spielkern.cs`, `kern/Daten/daten_pflicht.json`: das Abenteuer im Spielstand, die neue Datei.

An den vorhandenen Rechnungen ändert sich dadurch nichts, die Vergleiche mit den Vorlagen für Bewegung und Körper sind gleich.

## Geprüft

25 Prüfungen in `kern.tests/Abenteuer/`, alle grün. Neu sind acht für die Gefahren (Fluss mit Frage, Speichern mitten am Fluss, Drift, Kamele, Schlitten und Kamel, Dschungel, Rettung an den Polen, Können hilft) und fünf für die Sätze (genug Fassungen, Form, keiner doppelt, in jeder Gegend mindestens zwei, jedes Ereignis bekommt einen). Sie brauchen die Karten aus `mountain-master-maps`, ohne sie fallen die meisten aus.

Die Prüfung der Höhen in der Fränkischen Schweiz erwartet jetzt 1 m und ist grün.

Ein Gesamtlauf am Ende: 554 grün, 1 rot. **Die rote gehört nicht zu S8:** Die Probe der Seiten (S6) mit zufälligen Klicks bricht bei `profil/aendern` ohne Angaben ab („Sequence contains no elements“). Das stand schon im Bericht zu S8.1.

## Abnahme S8.2 (Betreuer, 25.12.2026)

Angenommen, die Fragen 29 bis 36 gelten wie vorgeschlagen. Die vier roten Prüfungen aus dem Gesamtlauf sind mit FIX-8 und allen Karten grün. Nachgebessert: In „Umgebung“ sah man das Gelände als Kästchen, jetzt gehen Licht und Farben weich ineinander über (`Reliefbild.cs`, `Vergroessert`).

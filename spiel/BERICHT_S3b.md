# Bericht S3b, Körper und Lager

Stand 24.12.2026. Auftrag in `spiel/AUFTRAG_S3.md`, Konzept v448.

## Kurz gesagt

Alle drei Pakete sind fertig, unter Linux geprüft und hochgeladen. Der eine Gesamtlauf am Ende (mit allem von S0, S1, S2, S3a und S6) dauerte 104 Sekunden, 181 Prüfungen und alle Proben ohne Fehler. Danach kam noch dazu, dass Kraft und Ausdauer ab 46 Jahren nachlassen. Dafür liefen nur noch die eigenen Prüfungen und Proben, ohne Fehler. Unter Windows ist nichts gelaufen.

| Paket | Stand | Geprüft mit |
|---|---|---|
| S3.3 Körper | fertig | Anpassung, Höhenkrankheit und Auszehrung gleich wie `akklimatisieren_probe.py`. Jede Tabelle aus dem Konzept Zeile für Zeile, dazu feste Lagen wie zwei Tage Sturm auf 8.300 m |
| S3.4 Verletzt und versorgt | fertig | Jede Tabelle aus P121, P322 und P326, dazu Sturm auf 8.300 m mit einem Verletzten |
| S3.6 Lager und Vorräte | fertig | Packliste (1.500 erfundene Touren und vier am El Capitan) und Planen ohne Chef gleich wie die Vorlagen. Lager am Eiger im echten Wetter, auf einmal nachgeholt gleich wie Tag für Tag |

## Everest vom Südsattel, nachgerechnet

Los geht es auf 6.400 m, ausgeruht und angepasst, mit Nächten auf 7.300 und 7.900 m, gutem Wetter und fertiger Spur. Niemand dreht um. In Prozent, in Klammern steht das Konzept. Fett heißt mehr als 10 Punkte daneben.

| Ausdauer und Höhe | Ohne Flasche am Gipfel | Ohne Flasche heil zurück | Mit Flasche heil zurück | Stunden hinauf ohne und mit |
|---|---|---|---|---|
| 5 | 1 (1) | 0 (0) | 100 (fast 100) | 11,7 und 8,0 |
| 6 | **37** (15) | 3 (2) | 100 (fast 100) | 10,4 und 7,1 |
| 7 | **96** (59) | **38** (22) | 100 (fast 100) | 9,4 und 6,4 |
| 8 | 100 (93) | **94** (74) | 100 (fast 100) | 8,6 und 5,9 |
| 9 | 100 (fast 100) | 100 (93) | 100 (fast 100) | 7,9 und 5,4 |
| 10 | 100 (fast 100) | 100 (fast 100) | 100 (fast 100) | 7,3 und 5,0 |

- **Das Muster stimmt.** Mit 5 und 6 kommt ohne Flasche fast keiner zurück, mit 7 stirbt der größte Teil, ab 8 hat man eine Chance. Die Stunden treffen das Konzept (mit 9 ohne Flasche 8, mit 5 knapp 12, mit Flasche 5,5 und 8).
- **In der Mitte ist es etwas zu leicht.** Vier Werte liegen 16 bis 37 Punkte zu hoch.
- **Woran es liegen kann.** Das Konzept nennt nicht, wie stark ein guter oder schlechter Tag zählt. Angenommen sind bis zu 40 % kürzer oder länger je Tag. Mit 20 bis 50 % bleiben die Werte für 6 und 7 am Gipfel und für 8 beim Rückweg zu hoch. Auch die Wege zwischen den Lagern (2,5 und 1,7 km) sind geschätzt.
- **Was helfen würde.** 8 % mehr Verbrauch über 6.400 m und bis zu 50 % Schwankung treffen die Tabelle bis auf einen Wert (7 am Gipfel 76 statt 59). An den Zahlen ist nichts gedreht, es steht in `spiel/EICHEN.md`.

So ändert der Boden am Gipfeltag das Ergebnis (heil zurück, in Klammern das Konzept).

| Boden | 8 ohne Flasche | 9 ohne Flasche | 5 mit Flasche |
|---|---|---|---|
| Fester Firn oder fertige Spur | 94 (74) | 100 (93) | 100 (100) |
| Knöcheltief, zu viert abwechselnd | 67 (38) | 99 (78) | 97 (99) |
| Knöcheltief, zu zweit abwechselnd | 55 (27) | 97 (65) | 93 (97) |
| Knöcheltief, allein gespurt | 48 (20) | 93 (56) | 89 (95) |
| Bruchharsch | 4 (0) | 27 (2) | 24 (60) |
| Knietief, allein | 0 (0) | 0 (0) | 0 (2) |

## Andere Tabellen im Konzept, nachgerechnet

| Was | Gerechnet | Konzept |
|---|---|---|
| Zwei Tage Sturm auf 8.300 m im Zelt | 32 % leicht erfroren, Rest taub | 31 % |
| Im Sturm auf 8.300 m ohne Schutz | tot nach rund 13 Stunden | nach 12 |
| Everest 1963, Biwak auf 8.500 m | 85 % schwer, 15 % tief erfroren, alle leben | 46, 51 und 3 % leicht. Die Stunden unterwegs sind geschätzt |
| Gipfeltag ohne Flasche | mit 7 erfrieren 8 % leicht, mit 8 und 9 keiner | 42 % leicht, für wen steht nicht da |
| Vier Wochen Warten auf 6.400 m | 70, 80, 92, 98 | gleich |
| Angepasst nach dem Marsch ins Everest-Basislager | 48 bis 66 m höher | je nach Höhe 4.250 bis 4.840 m |
| Drei Monate Himalaya, Durchfall | 34 % | 3 bis 4 von 10 |
| Dasselbe, Höhenhusten mit Höhe 5 und 8 | 51 und 24 % | fast jeder Zweite, gut jeder Fünfte |
| Schwer erfroren, bestens versorgt, es bleibt etwas | 14 % | etwa 12 % |
| Verlassene Zelte, 1 und 4 Wochen, normal und ausgesetzt | höchstens 5 Punkte daneben | zum Beispiel 32, 38 und 31 % nach 4 Wochen |
| Dasselbe an einem geschützten Platz, 4 und 8 Wochen, noch gut | 70 und 48 % | 46 und 5 %. Das Konzept zählt dort Schnee auf dem Zelt mit, die Prüfung nicht. Im Spiel drückt der Schnee mit |

Die Höhenkrankheit ist mit S3.8 neu gerechnet, die Tabelle steht ganz unten.

**Zwei Everest-Tabellen im Konzept widersprechen sich.** Bei der Probe mit Lagern kommen mit 8 und 9 ohne Flasche 74 und 93 % heil zurück. Bei „Der Sprint braucht keine eigene Regel“ reicht die Kraft mit Lagern nur bei 25 und 65 %. Verglichen ist mit der ersten, wie im Auftrag.

## Zeiten (Linux, hier gemessen)

| Was | 2 Leute | 20 Leute | 100 Leute |
|---|---|---|---|
| Ein Tag am Eiger, Bewegung, Körper und Lager zusammen | 1 ms | 7 ms | 43 ms |
| Davon nur der Körper | 0,05 ms | 0,15 ms | 0,6 ms |
| Davon nur die Lager (ein Zeltlager je zwei Leute) | 0,04 ms | 0,4 ms | 1,5 ms |

Die Zeit wächst nur mit der Zahl der Leute. Während der Rechnung wird keine Datei gelesen oder geschrieben, das prüft ein Zähler. Im Spielstand stehen 100 Körper mit 30 KB, nach 600 Tagen genauso viel wie nach 200. Gesunde stehen gar nicht darin. Ältere Spielstände lassen sich weiter laden.

## Was es gibt

- **Körper.** `Spielkern.Koerper(nummer)`. Für die Bewegung die Abfragen `Koennen`, `Abzug`, `Stellenabzug`, `Gehen`, `Klettern`, `KannAbseilen`. `Spielkern.TrageEin(ergebnis, leute)` macht aus dem Ergebnis einer Bewegung Energie, Kälte und Verletzung.
- **Was passiert, wenn.** `Spielkern.Koerperregeln` mit `Bewege`, `Raste`, `Schlafe`, `SitzeFest`, `Arbeite` und `Tagesende`. Ohne zu würfeln fragen `Kosten`, `NachtBringt`, `OedemChance`, `OedemTod`, `KrankAenderung`, `HustenJeWoche`, `RueckfallChance`, `DauerschadenChance` und `HaeltNochTage`.
- **Versorgen.** `Pruefe` sagt vorher, ob es geht, wie lange es dauert und was es kostet, `Versorge` tut es.
- **Lager.** `Spielkern.Lagerbuch` mit Zelten, Vorräten, Schnee darauf und wer den Platz kennt. `Spielkern.Lagerregeln` sagt, was an einem Platz geht und wie lange es dauert.
- **Planer.** `Spielkern.Lagerplaner` sucht Lager aus, rechnet den Bedarf je Lager, Flaschen und Reserve, macht die Packliste und verteilt sie auf die Rucksäcke.
- **Zahlen** in `daten/koerper.json` und `daten/lager.json`, beide neu. Texte beginnen mit `koerper.` und `lager.`, auf Englisch und Deutsch.

## Abweichungen von den Vorlagen

| Wo | Was | Im Spiel |
|---|---|---|
| `akklimatisieren_probe.py`, Flasche | Halbiert die ganze Lücke zur Schlafhöhe | Nur der Teil über 6.000 m zählt halb, so steht es in P64 |
| `lagerplan/planer.py`, Lager aussuchen | Kennt die Regel mit den 60 % und neun Stunden nicht | Eingebaut. Am Everest fällt dadurch mit Tempo 3 und 7 je ein Lager weg |

Aus `planen_probe.py` fehlt nur, wie sich eine Gruppe ohne Chef auf einen Plan einigt. Das braucht die Entscheidungen aus S4.1. Auch die Tage einer Expedition und damit die Wahl der Lagerzahl kommen aus dem Leiten (S4.2), die Regel dafür ist schon da.

## Fragen mit Vorschlag

Alle acht sind am 24.12.2026 entschieden (`spiel/AUFTRAG_S3.md`, Abnahme). 1, 7 und 8 sind mit S3.8 eingebaut, 3 kommt mit S4.1, der Rest bleibt wie gebaut.

Gebaut ist jeweils die Annahme, das Spiel läuft damit.

| Nr. | Worum es im Spiel geht | Jetzt gebaut | Vorschlag |
|---|---|---|---|
| 1 | **Höhenkrankheit.** Welche Zahlen sollen gelten, die Formel oder die Tabelle? | Die Formel | Die Tabelle. Das Glück der Tour soll auch ändern, wie schnell sich jemand anpasst. Dann werden bis ins Basislager 85, 26 und 0 % krank, das ist deutlich näher. Den Rest beim Eichen |
| 2 | **Gute und schlechte Tage.** Soll es sie im Spiel geben oder nur in der Everest-Probe? | Nur in der Probe | Nur in der Probe. Wetter, Boden und Glück der Tour machen genug Unterschied |
| 3 | **Angst, Trauer und Schreck.** Was sie auslöst, steht in P54 und P129, gehört aber zu keinem Paket | Die Verfassung ist da und wirkt, sinkt aber noch nicht | Zusammen mit den Entscheidungen am Berg bauen (S4.1) |
| 4 | **Schwer Verletzte.** Die Tabelle, wie lange jemand durchhält, gilt laut Konzept für jeden, der festsitzt. Gesunde Starke überleben aber laut einer anderen Stelle fünf Tage auf 8.000 m | Nach der Tabelle sterben nur sehr schwer Verletzte und schwer Verletzte, die nicht gehen können. Gesunde sterben an Kälte, Hunger oder Durst | So lassen |
| 5 | **Beinbruch mit Schiene.** Geschient zählt er eine Stufe leichter, einen leichten Beinbruch gibt es aber nicht | Mittel und geschient geht er weiter nur gestützt | So lassen |
| 6 | **Keine Kraft mehr.** Ab wann wird jemand bewusstlos? | Bei null Energie bleibt er sitzen. Kühlt er dabei mindestens mittel aus, ist er nicht mehr ansprechbar | So lassen |
| 7 | **Schneehöhle.** Mit wenig Können „wird sie öfter nichts“, ohne Zahl | Sie klappt immer, dauert nur länger | Mit Überleben 2 klappt sie zu 60 %, mit 5 zu 85 %, ab 8 immer |
| 8 | **Durchnässt.** Wann ist jemand unterwegs völlig durchnässt? | Nur in Hängematte und Portaledge ohne Sturmzelt | Dazu nach zwei Stunden Regen im Freien, bis er im Zelt oder in der Hütte war |

## Annahmen ohne eigene Frage

Alle stehen in den beiden Datendateien unter `annahme` oder im Code.

- Unter 6.000 m steigt der Mehrverbrauch durch die Höhe gleichmäßig ab 3.000 m. Der Abzug für fehlende Anpassung beim Klettern zählt erst über 6.000 m.
- Abseilen kostet so viel wie gesichertes Klettern, Arbeit im Lager so viel wie Gehen auf gutem Weg.
- Wer den Tag nichts gegessen hat, erholt sich halb so gut. Ein satter Tag macht eine fehlende Ration gut, ein Tag mit Wasser einen ohne.
- Ohne Schlafsack bringt eine Nacht halb so viel, mit angeschlagenem durch 1,3.
- Hitzschlag nach drei Tagen ab 40 Grad, davor zwei Tage mittel. Schneeblind nach zehn Stunden.
- Mit Lungenentzündung ist „oben“ ab 4.500 m, wie beim Höhenhusten.
- Rippen, Beinbruch und Handgelenk zählen als Brüche mit 115 Tagen.
- Von mehreren Verletzungen ist jede eine Stufe leichter als die davor.
- Ob jemand seine Erfrierungen selbst bemerkt, geht mit 10 % je Punkt Überleben und Tag, wie beim Arzt.
- Kunststoffschuhe schützen nur die Füße.
- Eine Schneehöhle braucht Firn oder 150 cm Schnee, eine Windmauer dauert eine Stunde. Ein Zelt allein aufzustellen dauert doppelt so lang.
- Ein Platz ist ausgesetzt, wenn das Gelände gegen den Wind um mehr als 15 m abfällt.
- Beim schnellen Klettern im Eis rechnet die Energie das Tempo wie am Fels, weil das Stück nicht sagt, was es war.
- Das Alter senkt Erholung, Kraft und Ausdauer. Was es an langen steilen Wänden und kleinen Tritten nimmt, gehört zum Klettern und ist noch nicht drin. Im Prototyp ist niemand über 40.

## Wo was liegt

- `spiel/kern/Koerper/` und `spiel/kern/Lager/`, Prüfungen in `spiel/kern.tests/Koerper/` und `spiel/kern.tests/Lager/`.
- Nur diese Prüfungen: `kern.tests tests --filter Koerper` (oder `Kaelte`, `Verletzung`, `Everest`, `LagerTests`, `TagAmEiger`). Proben: `kern.tests proben --filter koerper` und `lager`.

## Nachtrag S3.8, Nässe, Schneehöhle und Anpassung (24.12.2026)

Punkte 1 bis 3 sind fertig. Der Gesamtlauf am Ende dauerte 2 Minuten, 195 Prüfungen und alle Proben ohne Fehler, wieder nur unter Linux. Punkt 4 (Angst, Trauer und Schreck) kommt mit S4.1.

| Punkt | Was jetzt gilt | Geprüft mit |
|---|---|---|
| Durchnässt | Nach zwei Stunden Regen im Freien, in Hängematte und Portaledge ohne Sturmzelt bei Regen und Sturm sofort. Dann zählt die Kälte doppelt, bis er ganz trocken ist | Jeder Wert der Tabelle, dazu Überleben 1, 3 und 10. Mittendrin nass oder trocken, große und kleine Zeitschritte gleich |
| Schneehöhle | Klappt mit Überleben 2 zu 60 %, mit 5 zu 85 %, ab 8 immer. Misslingt sie, ist die Zeit weg | Je 20.000 Würfe |
| Anpassung | Wer die Höhe auf dieser Tour 20 % schlechter verträgt, passt sich auch 20 % langsamer an, und umgekehrt | Probe gegen die Vorlage mit derselben Änderung, alles gleich. Die Vorlage selbst ist unverändert |

**So oft wird man krank**, in Prozent mit Höhe 1, 3, 5, 8, 9 und 10.

| Tour | Vorher | Jetzt | Konzept |
|---|---|---|---|
| Everest-Basislager in 14 Tagen | 96, 6, 0, 0, 0, 0 | 86, 26, 2, 0, 0, 0 | 83, 40, 9, 0, 0, 0 |
| Dasselbe in 7 Tagen | 100, 92, 20, 0, 0, 0 | 100, 85, 33, 0, 0, 0 | 97, 80, 49, fast 0, 0, 0 |
| Direkt auf 5.300 m geflogen | 100, 100, 99, 10, 0, 0 | 100, 100, 96, 19, 0, 0 | 100, 96, 86, 68, 36, 0 |
| Normale Everest-Expedition | nicht gerechnet | 100, 76, 19, 0, 0, 0 | 90, 63, 33, fast 0, 0, 0 |
| Vom Basislager in 4 Tagen auf 8.000 m | nicht gerechnet | 100, 93, 45, 0, 0, 0 | 98, 88, 67, 8, fast 0, 0 |

- **Näher dran, aber noch nicht gleich.** Mit Höhe 3 wird man noch etwas zu selten oder zu oft krank, mit Höhe 5 meist zu selten, und wer mit 8 oder 9 hinauffliegt, viel zu selten.
- **Was helfen würde.** Ist das Glück der Tour anderthalbmal so weit gestreut (0,63 bis 1,53 statt 0,75 bis 1,35), liegen die meisten Werte höchstens 10 Punkte daneben. Daneben bleiben das Fliegen mit 8 und 9 und die vier Tage auf 8.000 m mit Höhe 5. Steht als B2 in `spiel/EICHEN.md`, gedreht ist nichts.
- Bei den letzten beiden Touren stehen die Nächte nicht im Konzept, genommen sind die aus `akklimatisieren_probe.py`, ohne Flasche. Für den Kilimandscharo gibt es dort keinen Weg, er fehlt deshalb.
- Die Everest-Tabelle oben ändert sich nicht.

**Nässe im echten Wetter am Eiger.** Zehn Mal der Juli 1966 mit jeweils anderem Wetter, zehn Stunden am Tag draußen, die Nacht im Zelt. Durchnässt wird man auf 2.000 m an 56 % der Tage, auf 3.000 m an 39 % und auf 3.900 m an 2 %. Im Januar passiert es auf 2.000 m an 1 % der Tage, darüber nie, da schneit es. Mit Überleben 5 ist man am Morgen immer wieder trocken.

**Tempo.** Vorher und nachher gleich schnell, auf demselben Rechner direkt nacheinander gemessen. Ein ganzer Tag am Eiger dauert für 100 Leute hier 125 bis 180 ms, ohne die Änderung 130 bis 160 ms. Der Rechner war heute rund dreimal so langsam wie bei der Messung oben, der damalige Stand braucht auf ihm auch 110 bis 130 ms.

**Annahmen**

- Wer nur eine Stunde im Regen war, ist halb nass. Das zählt noch nicht für die Kälte und ist in der halben Zeit wieder trocken.
- Ein Biwaksack hält den Regen ab, in der Hängematte und im Portaledge nicht. Schneefall macht nicht nass, es trocknet dabei aber auch nichts.
- Im Schlafsack aus Kunstfaser zählt die Nässe nicht. Am Morgen ist man trotzdem noch nass.
- Das warme Basislager zählt beim Trocknen wie Hütte oder Tal. Eine neue Tour beginnt trocken.

**Frage mit Vorschlag**

| Nr. | Worum es im Spiel geht | Jetzt gebaut | Vorschlag |
|---|---|---|---|
| 9 | **Trocknen ohne Sonne.** Es ist bewölkt oder Nacht, aber ohne Regen und ohne Frost, und man ist draußen. Die Tabelle hat dafür keine Zeile | Es dauert so lange wie im Zelt (15, 12 und 9 Stunden) | So lassen |

**Für die anderen Chats**

- `Koerper.Durchnaesst` und `Koerper.Naesse` sagen, wie es steht, `Koerperregeln.TrockenNach`, wie lange das Trocknen hier dauert.
- Ob es regnet oder die Sonne scheint, steht in `Umgebung.Himmel` und kommt mit `Umgebung.Aus` von selbst.
- `Lagerregeln.SchneehoehleKlappt` sagt die Chance vorher, `Lagerregeln.Baue` würfelt.

# Bericht S1, Welt am Berg

Stand 24.12.2026. Auftrag in `spiel/AUFTRAG_S1.md`, Coding-Plan `konzept/Codingplan_Prototyp_v10.md`, Konzept v446.

## Kurz gesagt

Alle fünf Pakete sind fertig und unter Linux geprüft. Jede Probe ergibt in C# dasselbe wie in Python. Keine Rechnung liest oder schreibt dabei eine Datei, das zählt der Kern selbst und zusätzlich das Betriebssystem. Unter Windows ist noch nichts gelaufen.

| Paket | Stand | Geprüft mit |
|---|---|---|
| S1.1 Gelände | fertig | Yosemite und Eiger. Alle Felder, alle 4,7 Millionen Schritte zwischen Nachbarn, alle Wandnetze und Höhen gleich wie Python |
| S1.2 Jahr und Stand der Welt | fertig | Jedes Jahr von 1963 bis 2020, gegen eine zweite, unabhängige Rechnung in Python |
| S1.3 Wetter | fertig | Zwölf Jahre an sechs Bergen, alle 186 Zonen, Mai 2020, Tageslicht auf die Minute, alles gleich wie Python |
| S1.4 Eigene Karte | fertig | Alle sieben Lagen aus `karte_probe.py` und die ganze Rechnung aus `wissen_lernen.py`, alles gleich wie Python |
| S1.5 Schnee und was jeder kennt | fertig | Acht Fälle in vier Zonen, auch auf der Südhalbkugel, gegen eine zweite, unabhängige Rechnung in Python. Dazu eigene Prüfungen für jede Tabelle |

Der eine Gesamtlauf am Ende von S1.5 (mit den Prüfungen von S0, S2 und S6) dauerte 98 Sekunden, 126 Prüfungen und 10 Proben. Eine Prüfung war rot, weil eine Zeile zum Erkennen der leichtesten Wege in der falschen Datei stand. Das ist behoben und danach einzeln geprüft.

## Zeiten (Linux, hier gemessen)

| Was | Zeit | Grenze |
|---|---|---|
| Yosemite betreten | 0,1 bis 0,3 s | 5 s |
| Eiger betreten (748.514 Felder, 155 MB) | 0,5 bis 0,9 s | 5 s |
| Welt für eine Tour bauen (Jahr, Wetter, Wissen der Szene) | 0,02 s | 5 s |
| Eine Woche Wetter in 21 Höhen mit Vorhersage, 1963 und 2019 | je 6 ms | gleich schnell |
| Drei Linien auf den Eiger vorschlagen | 0,14 s | 1 s |
| Sechs Leute überlegen weiter, Umweg oder zurück | 0,18 s | 1 s |
| Sechs Leute lernen nebenbei nach einem Abschnitt | 0,08 s | 1 s |
| Einer schaut mit dem Fernglas | 0,02 s | 0,2 s |
| Schnee in allen elf Höhenstufen am Eiger, ungünstigster Tag, 1963 und 2019 | je 0,05 bis 0,1 s | 0,2 s, gleich viele Rechenschritte |
| Schnee, Lawinenstufe und weich oder hart für alle 748.514 Felder | 0,2 s | |

Im Arbeitsspeicher braucht der Eiger rund 280 MB, Yosemite rund 70 MB. Im Spielstand kostet ein Kletterer, der sehr viel gesehen hat, in Yosemite rund 25 KB. Wer nur weiß, was alle wissen, kostet fast nichts. Eine Spur über 95 Felder kostet rund 260 Zeichen.

## Was es gibt

- **Gelände.** `Spielkern.Starte()` liest `daten/` und die Liste der Gegenden. Geladen wird eine Gegend erst mit `Spielkern.Betrete(ordner)`, also nach Auswahl. Danach steht alles in `Spielkern.Gelaende`: Nachbarn, Routen nach Kennung, Berg und Feld, Abschnitte, Orte und Felder in der Nähe, Wandnetze.
- **Welt einer Tour.** `Spielkern.BaueWelt(jahr)` macht daraus `Spielkern.Welt` mit Jahr, Wetter, Vorhersage, Wegsuche und der eigenen Karte je Kletterer (`Welt.Karte(nummer)`). Sie wird mit dem Spielstand gespeichert und geladen.
- **Jahr.** Ausrüstung mit englischen und deutschen Namen, Hochträger, bekannte Routen, Höhenmedizin, Funk, Hubschrauber, Hütten nach Baujahr.
- **Wetter.** Wetter je Tag, Zone und Höhe, Umschwung, Vorhersage aus Himmel, Radio oder eigenem Dienst, Tageslicht.
- **Eigene Karte.** Wissen je Feld mit Spanne und Irrtum, Klettern, Vorbeigehen, Fernglas, Zuschauen, Bilder, Erzählen, letzter Stand von Lagern und Gruppen, Warnung nach einem Abgang, Linien suchen, Auswege, Vermisste suchen. `Karte.Anzeige` gibt der Oberfläche die Spanne wie „4 bis 7“ (P110).
- **Was jeder kennt (P335).** Wege der Landkarte sind nie grau. Leichtester Weg und üblicher Abstieg sind bekannt, sobald der Berg bestiegen ist.
- **Schnee.** `Welt.Schnee.Lage(tag, stunde)` sagt je Feld, wie viel lockerer Schnee liegt, welche Stufe das ist, ob er weich ist, wie viel Neuschnee für Lawinen zählt und welche Lawinenstufe der Hang hat. `Welt.Schnee.Abgegangen` merkt sich einen leeren Hang, `Welt.Schnee.FelsBruechiger` sagt, ob der Fels durch Frost und Tauen eine Stufe brüchiger ist.
- **Spuren.** `Welt.Spuren` legt Spuren an und sagt, ob man sie gut sieht, noch ahnt oder nicht mehr findet. Spuren und leere Hänge stehen im Spielstand, der Schnee nie. Ältere Spielstände lassen sich weiter laden.

**Neue Datei** `daten/schnee.json` mit allen Zahlen zum Schnee.

**Neue Datei** `daten/werte_nach_jahr.json` mit den Zahlen aus P80, die eine Tour braucht (Vorhersage, Bilder, Funk, Hubschrauber, Sauerstoffflasche). Sie standen bisher nur im Konzept.

## Kartenformat

Schritt 4c war bis zum Ende dieses Strangs nicht hochgeladen. Eingelesen wird nur in `spiel/kern/Daten/Massiv.cs`, nur diese Datei muss danach angepasst werden. Die Proben zeigen dann sofort, ob alles noch gleich ist.

## Wege, die jeder kennt (P335)

An den Daten ist nichts geändert. Erkannt werden sie am Eintrag selbst: `art` ist ROUTE, und im Namen steht Normalweg, leichtester Weg oder üblicher Abstieg. In Yosemite haben sie eigene Namen wie „East Ledges“. Dort zählt der Satz „Üblicher Abstieg“ oder „Leichteste Route“ in der Bemerkung des Eintrags. Steht ein Jahr da, gilt das Jahr.

| Kennung | Name | Jahr in den Daten | Bekannt ab |
|---|---|---|---|
| MM_NEU_EL_CAPITAN_EAST_LEDGES | East Ledges | fehlt | 1963 |
| MM_NEU_EL_CAPITAN_WANDERWEG | Wanderweg von Norden | fehlt | 1963 |
| MM_NEU_LEANING_TOWER_ABSTIEG | Abseilen durch die Rinne auf der Südseite | fehlt | 1963 |
| MM_NEU_MIDDLE_CATHEDRAL_KAT_WALK | Kat Walk und Rinne zum Higher Cathedral Rock | fehlt | 1963 |
| MM_NEU_SENTINEL_ROCK_ABSTIEGSRINNE | Rinne auf der Südostseite | fehlt | 1963 |
| MM_NEU_WASHINGTON_COLUMN_NORTH_DOME_GULLY | North Dome Gully | fehlt | 1963 |
| MM_NEU_MOUNT_WATKINS_NORDRUECKEN | Rücken von Norden | fehlt | 1965, siehe Frage 1 |
| MM_NEU_HALF_DOME_CABLE_ROUTE | Weg mit den Stahlseilen | 1875 | 1963 |
| ROUTE_LOST_ARROW_SPIRE_LOST_ARROW_SPIRE_TIP_DIRECT_TYROLEAN_ROUTE | Lost Arrow Spire Tip | 1946 | 1963 |
| MM_NEU_LOST_ARROW_SEILQUERGANG | Seilquergang von der Spitze zum Rand | 1946 | 1963 |
| ROUTE_EIGER_WEST_FLANK, MM_NEU_EIGER_LEICHTESTER_WEG, MM_NEU_EIGER_ABSTIEG | Westflanke | 1858, der Abstieg „vor 1963“ | 1963 |
| ROUTE_JUNGFRAU_ROTTALSATTEL_AND_SOUTHEAST_RIDGE_NORMAL_ROUTE, MM_NEU_JUNGFRAU_LEICHTESTER_WEG, MM_NEU_JUNGFRAU_ABSTIEG | Rottalsattel und Südostgrat | 1811 | 1963 |
| ROUTE_MOENCH_EAST_RIDGE_SOUTH_ARM_NORMAL_ROUTE, MM_NEU_MOENCH_LEICHTESTER_WEG, MM_NEU_MOENCH_ABSTIEG | Südarm des Ostgrates | „vor 1963“ | 1963 |

## Routen, bei denen Jahr und „vor 1963“ offen sind

Sie gelten in jedem Jahr als unbekannt. In Yosemite ist keine mehr offen.

| Gegend | Kennung | Name |
|---|---|---|
| Eiger | ROUTE_JUNGFRAU_NORTHWEST_ROTBRAETTGRAT | Nordwestgrat (Rotbrättgrat) |
| Eiger | ROUTE_JUNGFRAU_EAST_FACE_RUBI_ROUTE | Ostwand, Route Rubi (nur Name) |
| Eiger | ROUTE_JUNGFRAU_NORTHWEST_FISCHER_RIB | Nordwestrippe, Fischer-Rippe (nur Name) |
| Eiger | ROUTE_MOENCH_NORTHEAST_RIDGE | Nordostgrat |
| Eiger | ROUTE_MOENCH_EAST_RIDGE_NORTHEAST_ARM | Nordostarm des Ostgrates (nur Name) |
| Eiger | ROUTE_MOENCH_MOENCHEXPRESS | Mönchexpress (sicher nach 1962, Jahr fehlt, nur Name) |

Dazu haben vier Hütten kein Baujahr und stehen deshalb in jedem Jahr: Ostegghütte, Rottalhütte, Silberhornhütte, Schmadrihütte.

## Schnee am Eiger

Gemeint ist der lockere Schnee, in den man einsinkt, in cm auf flachen und mittelsteilen Feldern. Fester Schnee darunter ist nicht dabei (Frage 3). Gerechnet über 57 Jahre in drei Welten, jeweils die ersten 28 Tage des Monats, 52 bis 65 Stürme je Monat. Der Wind kommt am Eiger aus West, der Schnee sammelt sich also im Osten.

| Höhe | Monat | Wann | Nord | Süd | Ost | West |
|---|---|---|---|---|---|---|
| 2.250 m | Januar | nach dem Sturm | 12 | 16 | 27 | 7 |
| | | eine Woche danach | 2 | 2 | 3 | 2 |
| | Mai | nach dem Sturm | 8 | 10 | 15 | 7 |
| | | eine Woche danach | 1 | 2 | 3 | 1 |
| | August | immer | 0 | 0 | 0 | 0 |
| 3.150 m | Januar | nach dem Sturm | 12 | 17 | 28 | 7 |
| | | eine Woche danach | 3 | 4 | 6 | 2 |
| | Mai | nach dem Sturm | 18 | 26 | 48 | 12 |
| | | eine Woche danach | 6 | 8 | 14 | 5 |
| | August | nach dem Sturm | 11 | 15 | 26 | 9 |
| | | eine Woche danach | 6 | 7 | 12 | 5 |
| 3.750 m | Januar | nach dem Sturm | 12 | 17 | 28 | 7 |
| | | eine Woche danach | 2 | 3 | 7 | 2 |
| | Mai | nach dem Sturm | 19 | 27 | 51 | 11 |
| | | eine Woche danach | 8 | 10 | 18 | 6 |
| | August | nach dem Sturm | 20 | 30 | 60 | 12 |
| | | eine Woche danach | 9 | 12 | 20 | 7 |

Der höchste Wert war 120 cm, an einem Osthang auf 3.750 m im August.

Lawinenstufe auf 3.150 m, Anteil der Stürme in Prozent (ruhig, mäßig, groß, sehr groß).

| Monat | Wann | Nord | Süd | Ost |
|---|---|---|---|---|
| Januar | nach dem Sturm | 23, 77, 0, 0 | 13, 87, 0, 0 | 6, 58, 37, 0 |
| | eine Woche danach | 100, 0, 0, 0 | 100, 0, 0, 0 | 83, 17, 0, 0 |
| Mai | nach dem Sturm | 6, 94, 0, 0 | 2, 67, 31, 0 | 0, 17, 56, 27 |
| | eine Woche danach | 73, 27, 0, 0 | 69, 27, 4, 0 | 62, 19, 15, 4 |
| August | nach dem Sturm | 54, 38, 8, 0 | 48, 35, 17, 0 | 43, 15, 28, 14 |
| | eine Woche danach | 78, 22, 0, 0 | 78, 15, 6, 0 | 75, 11, 8, 6 |

**Was daran stimmt.** Nach einem Sturm ist es am gefährlichsten, nach einer Woche ist es an den meisten Hängen vorbei, die windabgewandte Seite ist die gefährliche, unten liegt im August nichts.

**Was nicht stimmt.** Im Januar fällt zu wenig Schnee und im August oben zu viel. Das kommt aus dem Wetter, nicht aus der Schneerechnung (Frage 2).

## Fehler und Widersprüche in den Vorlagen und Daten

An `verfahren/spiel/` ist nichts geändert. Für den Vergleich rechnet C# dort wie Python, im Spiel gilt die rechte Spalte.

| Wo | Was | Im Spiel |
|---|---|---|
| `karte.py`, Stunden einer Linie | Rechnet jeden Schritt mit 60 m, das passt nur zum Testgelände. Am echten Berg sind Felder bis 300 m groß | Echte Länge |
| `karte.py`, Vermisste suchen | Sucht die nächste Stelle der Linie nach der Feldnummer statt nach der Entfernung | Kürzester Weg |
| `karte.py`, unterwegs | Meidet Stellen mit Lawine oder Steinschlag auch noch, wenn die Warnung abgelaufen ist | Nur solange sie gilt |
| `karte.py`, Können | Ein Wert für die ganze Linie, Fels oder Eis | Je Feld das passende |
| `karte.py`, Spanne | Feste 1,5 und 2, ohne das Können aus P221 | Nach Orientierung und Risikoeinschätzung |
| `wissen_lernen.py`, Spanne mit Fernglas | Hängt an der Orientierung, im Konzept sind es für alle 0,5 (P221, P224) | 0,5 für alle |
| `wissen_lernen.py` am Eiger | Bricht ab, weil 13 Routen dort nur einen Namen und keinen Verlauf haben. Laut P222 soll der Vergleich an jedem neuen Massiv mitlaufen | Solche Routen werden übergangen |
| Middle Cathedral Rock, East Buttress | Karte sagt 1954, `erfolge_bis_1962.json` sagt 1955 (dort als Korrektur vermerkt) | Ohne Folgen, beides vor 1963 |
| `daten/wetter.json` gegen die Lawinenrechnung (`referenz/rechnung/lawine.py`) | Die Lawinen sind im Alpenwinter mit rund 190 cm Neuschnee im Monat geeicht, das Wetter gibt am Eiger im Januar rund 43 cm. Im Sommer auf 4.000 m sind es 56 cm bei den Lawinen und 157 cm beim Wetter | Es gilt das Wetter, siehe Frage 2 |
| Prüfungen aus S0 | 10 waren rot, seit der Eiger als Erster in `massive/index.json` steht | Behoben, es zählt die Auswahl |

## Annahmen (im Code markiert)

1. Eine Route ist ab dem 1. Januar nach ihrem Jahr bekannt. Das Konzept sagt „nach einem halben Jahr“, die Karte kennt nur das Jahr.
2. Von einem Versuch kennt man die Felder bis zum Umkehrpunkt unsicher (Konzept, „nur grob“).
3. Die Trefferquote der Vorhersage und die Zahl der guten Hochträger ändern sich zwischen den Jahren gleichmäßig.
4. Als Wetter eines Tages gilt in der Vorhersage die Phase um 8 Uhr morgens. Liegt sie bei „schlecht“ falsch, kommt gleich oft „gut“ oder „Sturm“.
5. Den Umschwung merkt man zwischen Risikoeinschätzung 3, 5 und 8 gleitend früher.
6. Nach 14 Tagen Zuschauen hat man auch die Gefahren gesehen, die man vorher übersehen hatte.
7. Lawinen erkennt man als ganzen Hang oder gar nicht, Steinschlag und Seracs je Feld.

Neu mit S1.5. Die Zahlen dazu stehen in `daten/schnee.json` und lassen sich dort ändern.

8. Flach ist unter 30 Grad, mittel 30 bis 50, steil darüber. Das sind die Grenzen aus der Lawinentabelle, über 50 Grad rutscht der Schnee dort ständig ab.
9. Ein Windtag ist ein Tag mit kräftigem Wind oder mehr, ebenso Schneefall bei Wind. Quer zum Wind ändert sich nichts, dazwischen gleitet es. So steht es auch in der alten Lawinenrechnung.
10. Ein Tag ist über null Grad, wenn es zwischen 8 und 16 Uhr über null ist. Es zählt die Temperatur in der Mitte der Höhenstufe.
11. Große Kälte heißt unter minus 20 Grad. Dann dauert es für die Lawinen 3 statt 1,5 Tage, bis der Neuschnee nur noch halb zählt.
12. Weich wird ein Hang nur, wenn es dann über null Grad hat. Südost ab 10:30 Uhr, Südwest ab 13:30 Uhr, flaches Gelände wie Süd, Nord, Nordost und Nordwest erst ab 16 Uhr.
13. **Schnee zum Beginn der Tour.** Es wird höchstens zweieinhalb Monate zurück gerechnet, in jedem Jahr gleich viel. Der Unterschied zu jedem Tag seit 1963 war in der Probe höchstens 0,002 cm. Für die ersten Wochen der Welt gibt es kein Wetter davor. Dort gilt das Wetter vom selben Datum ein Jahr später, der 1. Januar 1963 beginnt also mit normalem Winterschnee.
14. In einer Spur zählt bei Schneefall mit Wind das Größere von beidem, Neuschnee oder Wind. In steilen Feldern fällt nur ein Viertel hinein.
15. Statt eines Zählers je Schneeklasse steht im Feld, wann jemand durchging. Der neue Schnee seitdem wird daraus gerechnet, es kommt dasselbe heraus.
16. Brüchiger wird der Fels nach dem ersten Tag ab März, an dem es nachts friert und tagsüber taut, und bleibt es bis Ende August. Auf der Südhalbkugel ein halbes Jahr versetzt.

## Antworten auf die Fragen aus S1.1 bis S1.4

Abstiege ohne Jahr, Wanderwege und Schnee sind mit S1.5 gebaut. Das Erzählen (P238) kommt mit S4.2, die Nachbarkarten, sobald zwei Stücke aneinanderstoßen, die Bergseiten für Bilder nach dem Prototyp. Zu Annahme 4 steht bei P303 nichts weiter, sie bleibt.

## Fragen mit Vorschlag

1. **Mount Watkins.** Seine früheste Route in unseren Daten ist von 1964, deshalb gilt er 1963 als unbestiegen und sein Rücken von Norden als unbekannt. Der Rücken ist aber fast ein Spaziergang. Vorschlag: In der Recherche nachsehen, wann zuerst jemand oben war, und beim Rücken „vor 1963“ eintragen. Am Code ändert sich nichts.
2. **Im Winter schneit es zu wenig.** Am Eiger fallen im Januar nur rund 43 cm im Monat, ein Sturm bringt auf der Nordseite rund 12 cm. Hüfttiefer Schnee kommt deshalb im Winter nicht vor, und Lawinen sind seltener als bei der Eichung angenommen. Im August ist es oben umgekehrt. Vorschlag: Beim Eichen der Gefahren (A18, Schritt 4c) die Schneemenge im Wetter mit eichen, im Alpenwinter vier- bis fünfmal so viel, im Sommer auf 4.000 m rund ein Drittel. Das ändert nur `daten/wetter.json`, falls ein Faktor je Monat dazukommt, auch eine Zeile im Wetter.
3. **Fester Schnee im Winter.** Das Konzept rechnet nur den lockeren Schnee. Ob eine Wiese auf 1.500 m im Januar unter einer festen Schneedecke liegt, steht nirgends. Vorschlag: Je Höhenstufe und Monat eine Schneegrenze, darüber gilt der Boden als harter Firn. Gebraucht wird es für die Gehzeit in S3.
4. **Sonne.** Süd- und Nordhänge tauen gleich schnell, nur die Uhrzeit für weich und hart ist verschieden. Vorschlag: So lassen für den Prototyp. Wenn es stört, an sonnigen Tagen auf der Nordseite nichts abtauen lassen, solange es unter 5 Grad hat.

## Wo was liegt

- `spiel/kern/Daten/` Einlesen, `spiel/kern/Welt/` alles aus diesem Strang.
- `spiel/kern.tests/Welt/` Prüfungen, Proben und ihre Python-Gegenstücke, `spiel/kern.tests/referenz/` die Python-Ergebnisse, falls auf dem Rechner kein Python mit numpy und scipy ist.
- Eigene Proben laufen lassen: `kern.tests proben --filter karte` (oder `gelaende`, `jahr`, `wetter`, `wissen`, `schnee`).

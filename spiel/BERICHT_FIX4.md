# Bericht FIX-4, Prüfungen für unbemerkte Fehler und Sand als Boden

Stand 24.12.2026. Auftrag in `spiel/AUFTRAG_FIX.md`, Liste der Stellen in `spiel/BERICHT_RED_C.md`, Punkt 9.

## Kurz gesagt

- Alle 27 Stellen haben jetzt eine Prüfung. Jede Stelle habe ich einmal verdreht, die Prüfung wurde rot, nach dem Zurücksetzen grün.
- Eine Abweichung vom Konzept gefunden und berichtigt (Herzinfarkt über 8.000 m, siehe unten).
- Fehlt in einem neuen Spielstand ein ganzer Teil, sagt das Spiel, welcher. Alte Stände laden wie bisher.
- Sand ist der zehnte Boden.
- Gesamtlauf 4 Minuten 9 Sekunden, 362 Prüfungen grün, 3 rot, alle Proben gegen Python gleich. Die drei roten kommen alle von der neuen Datei `expedition`, die noch nicht in der Pflichtliste steht. Das gehört zu S4a. Geprüft ist nur unter Linux.

## Die 27 Stellen

Alle Prüfungen mit N stehen in `kern.tests/Fix4Tests.cs`. Die Zahlen darin sind aus dem Konzept abgeschrieben und kommen nicht aus `daten/`.

| Nr. | Was niemand gemerkt hätte | Was die Prüfung verlangt | Prüfung |
|---|---|---|---|
| 8 | Schlechte Sicht beim Klettern egal | Man erkennt halb so viel | `Luecke_Lernen_…` aus FIX-1, nur nachgewiesen |
| 16 | Stand hängt nur an einem Teil | Er versagt nur, wenn beide ausreißen, 91 % bei guten Rissen 1963 | `N16` |
| 18 | Nachts verirrt man sich nicht öfter | 5 % am Tag, nachts 1,42-mal, schnell 1,22-mal | `Luecke_Unterwegs_…` aus FIX-1, dazu `N18` mit den Zahlen |
| 20 | Einzeln queren hilft nicht | Es erwischt höchstens einen, der andere gräbt | `Luecke_Unterwegs_…` aus FIX-1, dazu `N20` für Lawinen von oben |
| 21 | Das Seil leidet nie | Nach jedem zehnten gehaltenen Sturz eine Stufe schlechter | `Luecke_UnterwegsWurf_…` aus FIX-1, nur nachgewiesen |
| 22 | Große Wechte reißt öfter beide mit | In einem Drittel der Fälle, sonst hält der Partner zu 60 % | `N22` |
| 23 | Blitz, mittel zählt schwer | 20 % tot, sonst jede der vier Stufen gleich oft | `N23` |
| 24 | Abseilen zu fünft so schnell wie zu zweit | Zu zweit 20 Minuten je Seillänge, jeder Weitere 10 | `N24` |
| 25 | Fixseil altert im Eisbruch normal | Dreimal so schnell, in der geschützten Felswand halb so schnell | `N25` |
| 26 | Steinschlag auch am Abend doppelt | Doppelt nur am Nachmittag, gefroren ein Fünftel | `N26` |
| 28 | Das beste Suchgerät zählt | Das schlechtere zählt, 70 statt 91 % überleben | `N28` |
| 29 | Wechte nach dem Sturm sofort fest | Auch am Tag danach noch frisch | `N29` |
| 32 | Ohne Essen gleiche Erholung | Rast und Nacht bringen weniger, gerechnet wird mit der Hälfte | `N32` |
| 35 | Tagsüber oben zählt wie schlafen | Knapp die Hälfte | `N35` |
| 37 | Infarkt über 8.000 m nicht häufiger | 3-mal so oft, beim Klettern 2,25-mal | `N37_N58` |
| 42 | Abdecken hilft nicht | Ein Fünftel weht davon | `N42_N43` |
| 43 | Seile im Lager altern nicht | Halb so schnell wie ein Fixseil | `N42_N43` |
| 44 | Windschutz falsch herum | Geschützt ist, wer den Berg gegen den Wind hat | `Geschuetzt_ist_der_Platz_…` aus FIX-2, nur nachgewiesen |
| 46 | Auslaufpreis gilt nicht | 30 % billiger, fünf Jahre lang | `N46` |
| 48 | Staatskader ein Jahr verschoben | In der Sowjetunion bis 1989, in China immer | `N48` |
| 51 | Mittag heißt 0 pm | 12 pm, Mitternacht 12 am | `N51` |
| 54 | Helm kommt beim Körper nicht an | Gehirnerschütterung halb so oft | `N54` |
| 55 | Wetter in doppelter Höhe | Es gilt die Mitte zwischen Anfang und Ende | `N55` |
| 57 | Wer sichert, steht nie still | Zu zweit steht jeder die halbe Zeit, zu dritt zwei Drittel | `N57` |
| 58 | Stunden über 8.000 m zählen nicht | Sie zählen, anteilig am Tag | `N37_N58` |
| 59 | Brüchiger Fels nicht schwerer | Einen halben Punkt | `N59` |
| 60 | Frauenanteil 1980 falsch | Die ganze Tabelle, 1980 sind es 10 % | `N60` |

Für vier Zahlen nennt das Konzept keinen Wert, dort prüfe ich die Annahme, die schon in `daten/` steht: 10 Minuten je Weiterem beim Abseilen (24), Nachmittag von 12 bis 18 Uhr (26), die Hälfte ohne Essen (32) und die Zeit am Stand (57). In `kern/Seiten/` (51) ist nichts geändert, nur geprüft.

## Berichtigt, weil es vom Konzept abwich

**Herzinfarkt über 8.000 m.** Das Konzept sagt, über 8.000 m kommt er 3-mal so oft. Gezählt hat das Spiel aber nur die Stunden, in denen jemand geht oder klettert. Wer oben im Zelt lag, eine Nacht dort schlief oder im Sturm festsaß, zählte nicht. Jetzt zählt jede Stunde oben. Betroffen sind fast nur ältere Leute, denn unter 40 ist die Chance null.

## Fehlt ein ganzer Teil im Spielstand

- Neue Spielstände schreiben eine Liste dazu, welche Teile sie haben. Fehlt beim Laden einer davon, kommt zum Beispiel „Der Spielstand ist beschädigt, darin fehlen die Lager. Das laufende Spiel bleibt, wie es ist.“ Eigene Sätze gibt es für Welt, Fixseile und Haken, Lager, Linien, Kletterer, ihren Zustand und die Tour, in beiden Sprachen.
- Kommen später Teile dazu, stehen sie von selbst in der Liste und bekommen den allgemeinen Satz.
- Alte Stände haben keine Liste. Dort heißt ein fehlender Teil weiter, dass es nichts davon gibt.
- Grenze: Geht aus einer neuen Datei auch die Liste selbst verloren, wirkt sie wie ein alter Stand.
- Prüfung: `Fehlt_ein_ganzer_Teil_gibt_es_eine_klare_Meldung`. Zwei ältere Prüfungen, die einen alten Stand nachstellen, nehmen jetzt auch die Liste heraus.

## Sand

- „Sand“ steht als zehnter Eintrag in `FORMAT.md` und `verfahren/bau.py`. Im Spiel kostet er 6 Energie je Stunde und dauert 1,5-mal so lang wie ein guter Weg. Liegt fester oder tiefer Schnee darauf, zählt der Schnee.
- Yosemite und Eiger laden unverändert, kein Feld wird zu Sand. Eine Kopie von Yosemite mit Sand in der Liste lädt auch, und alle alten Felder behalten ihren Boden.
- `bau.py` kennt den Boden, vergibt ihn aber noch nirgends von selbst. Wo in Wadi Rum Sand liegt, muss das Bauprogramm dieser Karte sagen (`verfahren/landschaft/wadi_rum/`, Folgeauftrag). Die Bauprogramme der anderen Karten haben eine eigene Kopie der Liste. Wer dort Sand braucht, muss den Eintrag übernehmen.
- `verfahren/widerspruch.py` meldet jetzt auch Sand, der steiler als 65 Grad ist.
- Prüfungen: `Sand_ist_der_zehnte_Boden` und `Karten_ohne_Sand_bleiben_wie_sie_sind`. Auch diese zwei Zahlen habe ich einmal verdreht und rot gesehen.
- Für das Konzept v449: Sand gehört in die Tabelle bei „Was Ausdauer ausmacht“.

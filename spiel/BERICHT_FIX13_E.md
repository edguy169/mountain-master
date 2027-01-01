# Bericht FIX-13 Teil E, Karten und Daten

Stand 01.01.2027. Auftrag `spiel/AUFTRAG_FIX13.md`, Funde aus `spiel/RED5_FUNDE.md`. Chat G1.

## Kurz gesagt

- **Alle sechs Funde sind behoben.** Nachgestellt wurden sie auf dem neuesten Stand, keiner war schon weg.
- **Auf einem Wanderweg geht man.** Vorher standen auf 124 Karten 2.674 Kletterfelder auf Wegen, jetzt auf allen 320 Karten keines.
- **Alte Spielstände laden weiter,** auch wenn die Route jetzt ein Stück anders läuft.
- **Eine Zahl ist ein Vorschlag** (wie lange eine Sturzflut nach Regen Wasser führt), sie ist eingebaut.

## Die Funde

| Nr. | Stand | Was der Spieler jetzt sieht | Wo noch gefunden | Prüfung |
|---|---|---|---|---|
| 22 | Behoben | Auf der Zugspitze durchs Reintal geht er einen Weg, niemand verlangt Klettern | 575 Routen auf 124 Karten (ab Wert 4 waren es 240 auf 73) | `WanderwegTests`, dazu `verfahren/wanderwege.py pruefe` über alle Karten |
| 76 | Behoben | Reintal, Llanberis und Tryfan gelten nicht mehr als zu schwer. In Llanberis lag es am Bach auf der Route, der wie schwerstes Klettern zählte | Jede Route über einen Bach oder eine Brücke. Anfänger schätzten auch einfache Wege als Klettern ein | `WanderwegTests`, `LinienplanerTests`, `GelaendeTests` |
| 53 | Behoben | Die trockenen Täler führen nur am Regentag und am Tag danach Wasser | Vier Abschnitte: Sahara (Schluchten von Arak), zweimal Grand Canyon, Gobi „Am Altai entlang“. Alle 21 Abenteuer durchgesehen, sonst sind es echte Flüsse | `AbenteuergefahrenTests.Eine_Sturzflut_gibt_es_nur_nach_Regen` |
| 106 | Behoben | Jeder Nebengipfel ist ein eigener Berg, zwei gleiche Namen stehen nicht mehr auf einer Karte | 21 Kennungen in der Liste, dazu 57 gleichnamige Gipfel auf 24 Karten. 518 Nebengipfel bekamen den Wert eines gleichnamigen Bergs in einem anderen Gebirge | `DatenTests.Erstbesteigung_ist_nie_juenger_als_eine_Route_und_jede_Kennung_gibt_es_einmal`, `TourwertungTests` |
| 111 | Behoben | Cotopaxi 1872 durch Reiss und Escobar | 33 weitere Einträge, siehe unten | Dieselbe Prüfung in `DatenTests` |
| 110 | Behoben | Zwei Hütten stehen erst ab ihrem Baujahr | Austrian Hut am Mount Kenya (1973, davor steht dort die Firmin Hut von 1959) und Refugio Nuevos Horizontes am Illiniza (1965). Weitere belegt junge Hütten stehen nicht in der Recherche | `DatenTests`, `ortsnamen_pruefen.py` |

## Wanderwege

- **Erst verlegen, dann den Wert setzen.** Rund 480 Stücke laufen jetzt auf dem eingetragenen Weg oder daneben auf Gehgelände. Nur an rund 255 Feldern war die Karte zu grob, sie bekamen den Wert des Abschnitts.
- **Nicht angefasst:** Abschnitte, die selbst Drahtseil, Ketten, Leitern, Fixseile oder Klettersteig nennen.
- **Leichter wurden rund 120 Routen,** weil ihr Wert von so einem falschen Feld kam. Reintal Fels 7 auf 1, Mountain Track 4 auf 2.
- **Beim Nachsehen gefunden:** Einige Routen (Via Armani, Valeria, Vestveggen) hatten für ihre schwerste Stelle kein eigenes Feld. Das ist ergänzt, sonst wären sie zu leicht geworden.
- Kartenprüfung und Prüfung auf Widersprüche sagen auf allen 124 Karten ja. Alle Etappenblätter dazu sind neu.
- **Neue Karten** bekommen das von selbst, es steht im Bauprogramm.

## Alte Spielstände

- Läuft die Route jetzt anders als beim Speichern, steht die Gruppe nach dem Laden dort, wo sie war, und plant von da neu. Lager einer Expedition bleiben auf ihrem Platz.
- Probe: Am Eiger mit dem alten Programm gespeichert, mit dem neuen geladen und zu Ende gespielt, als Tour (Prüfung `Ein_alter_Spielstand_laedt_auch_wenn_die_Route_jetzt_anders_laeuft`) und als Expedition mit zwei Lagern (von Hand).
- Bei doppelten Gipfeln behält der erste Namen und Kennung. So findet ein alter Spielstand seinen Berg.

## Vorher und nachher gemessen

Nicht geeicht, nur gemessen. Die Unterschiede liegen in der Streuung.

| Berg | Teams oben vorher | nachher | Tote je 100 Leute vorher | nachher |
|---|---|---|---|---|
| Eiger Westflanke (300 Touren) | 59 % | 58 % | 0,70 | 0,34 |
| Mont Blanc (300 Touren) | 56 % | 56 % | 0,13 | 0,13 |
| Kilimandscharo (300 Touren) | 21 % | 21 % | 0 | 0 |
| Annapurna (300 Expeditionen) | 88 % | 88 % | 7,3 | 6,8 |
| Dhaulagiri (300 Expeditionen) | 86 % | 85 % | 3,2 | 3,5 |

Aufgefallen, nicht von hier: Am Kilimandscharo kommt nur jedes fünfte Team hinauf (echt etwa 61 von 100), fast alle kehren wegen der Höhe um. Das war vorher schon so.

## Erstbesteigungen, nach der eigenen Recherche berichtigt

- **Jahr geändert:** Torre Trieste 1910, Store Trolltind 1882, Grande Rocheuse 1865, Mont Blanc de Courmayeur 1822, Piz Roseg 1865, Lamsenspitze 1843, Grubenkarspitze 1870, Kleine Halt 1880, Mont Collon 1867, Vincent Pyramid 1819, Allalinhorn 1856, Hotaka-dake 1906, Incredible Hulk 1936, Mount Conness 1864, Planjava 1793, Aiguilles du Diable 1923 bis 1926.
- **Nur wahrscheinlich:** Wildstrubel 1855.
- **Jahr ergänzt:** Grintovec, Punta Giordani, Corno Nero, Punta Baretti, Pointe Whymper, Liskamm West, Thabana Ntlenyana, Ben Macdui, Tryfan, Asselstein.
- **Jahr gestrichen, weil nicht belegt:** Vihren, Schrammsteine.
- **Bewusst gelassen:** Pico de Orizaba 1848, Llullaillaco 1952 und Parrotspitze 1863. Bei den ersten beiden nennt die Recherche auch frühere Jahre, aber ohne Beleg für den Gipfel (Grund steht in der Datei). Die Parrotspitze ist für 1863 mit Namen und Tag belegt.

## Später nachsehen

- Hütten ohne Baujahr, zu denen die Recherche nichts sagt, stehen weiter von Anfang an da, etwa die Bergstation am Klein Matterhorn.

## Zwei rote Prüfungen, die nicht von hier kommen

Beide sind auch ohne diese Änderungen rot und stehen als Bitte in `spiel/BRUECKE.md`: `GruppeUndKarteTests.Der_Spieler_geht_Feld_fuer_Feld` (S4e) und `AnsehenTests.Speichern_und_Laden_aendert_nichts` (WM-LEUTE).

## Entscheidung

| Frage | Vorschlag, schon eingebaut |
|---|---|
| Wie lange führt ein trockenes Tal nach Regen Wasser? | Am Regentag und am Tag danach |

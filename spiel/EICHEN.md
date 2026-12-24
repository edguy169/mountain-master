# Eichliste

Was nach dem Programmieren an Zahlen eingestellt werden muss. Jeder Chat ergänzt hier, was ihm auffällt. Am Code ändert sich dadurch nichts, nur an den Dateien in `daten/`.

| Nr. | Was auffällt | Vorschlag | Woher |
|---|---|---|---|
| B1 | Everest ohne Flasche ist mit 6 bis 8 etwas zu leicht. Mit 8 kommen 94 statt 74 % heil zurück, mit 7 sind es 38 statt 22 % | Über 6.400 m rund 8 % mehr Verbrauch (`daten/koerper.json`, `gehen_oben` von 0,72 auf 0,78). Vorsicht, im Bruchharsch mit Flasche ist es schon jetzt zu schwer (24 statt 60 %) | S3.3 |
| B2 | Höhenkrankheit passt auch nach S3.8 noch nicht ganz zur Tabelle im Konzept (Basislager in 14 Tagen mit Höhe 3 sind es 26 statt 40 %, mit Höhe 5 sind es 2 statt 9 %) | Das Glück der Tour anderthalbmal so weit streuen (`daten/koerper.json`, `glueck` von 0,75 bis 1,35 auf 0,63 bis 1,53). Dann sind es 33 und 11 %. Offen bleibt, wer mit Höhe 8 oder 9 direkt auf 5.300 m fliegt (29 und 0 statt 68 und 36 %) | S3.8 |
| B3 | Erfrierungen am normalen Gipfeltag ohne Flasche sind zu selten (mit 7 sind es 8 % statt 42 %), beim Biwak von 1963 zu schwer (85 statt 46 % schwer) | Zuerst die Stunden an der echten Tour von 1963 prüfen, dann die Punkte je Stunde in Bewegung | S3.3 |
| B4 | Am Eiger gibt es auf 3.450 m von Mai bis August fast nie einen Sturmtag (0 bis 0,1 im Monat), im Januar gut zwei | Beim Wetter prüfen, ob Stürme im Alpensommer wirklich so selten 60 km/h erreichen | S3.6 |
| B5 | Im Juli wird man am Eiger auf 2.000 m an 56 % der Tage durchnässt, auf 3.000 m an 39 %, wenn man zehn Stunden draußen ist und sich nie unterstellt. Regen dauert im Wetter immer volle acht Stunden | Beim Wetter prüfen, ob kurze Schauer fehlen, und nach S4 noch einmal messen, wenn die Leute dem Regen ausweichen | S3.8 |
| A1 | Steinschlag hängt in der Karte kaum an der Festigkeit des Felses. Fest gegen brüchig macht dort höchstens das 1,5-fache aus, im Konzept (P103) rund das 24-fache. Am El Capitan (fester Granit) kommt dadurch vermutlich zu viel herunter, an The Nose sterben 0,9 bis 2 % daran | Beim nächsten Bau der Karten die vier Stufen aus P103 nehmen (Schritt 4c) | S3.5 |
| A2 | In `FORMAT.md` steht beim Steinschlag „Treffer je Stunde“, gemeint sind offenbar Prozent je Stunde. So ist es gerechnet | Beim Bau der Karten bestätigen und den Satz ändern | S3.5 |
| A3 | Eiger-Nordwand ohne Umkehren, 5,6 % sterben mit Können 6 durch Steine, 3,0 % mit 7. Das Konzept erwartet 2,4 bis 4,2 %. Mit 7 passt es, mit 6 ist man samt Biwaks 74 Stunden in der Wand | So lassen und nach S4 noch einmal messen, wenn sie umkehren und Biwaks an sicheren Plätzen suchen | S3.5 |
| A4 | An der Nordwand sterben 1,5 % durch Schnee, der oben von den Graten bricht. Im Sommer droht das fast überall in der oberen Hälfte (0,1 % je Stunde) | Beim Eichen der Wechten (A24) die Chance bei Wärme prüfen | S3.5 |
| A5 | Westflanke mit zwei Amateuren (Können 4), 2,6 % der Touren enden tödlich durch einen Sturz, auch ohne Gefahren von außen. Für den leichtesten Weg ist das zu viel. Schuld sind 14 Stellen mit Wert 3, an denen bei brüchigem Fels ein Griff bricht oder einer der beiden am gemeinsamen Seil ausrutscht | Beim nächsten Bau der Karten prüfen, ob oben wirklich 7 Stellen Wert 3 haben, sonst die Stürze unter A44 eichen | S3.1 |
| A6 | Lawinenhänge stehen am Eiger fast überall auf der höchsten Stufe | Wird in Schritt 4c neu geeicht, der Code liest nur die Karte | S3.5 |
| A7 | The Nose 1975 dauert mit steckenden Haken 2,7 Tage (Können 7) bis 3,6 Tage (Können 6), das Konzept nennt 4,5. Nach geschätzten 50 Seilschaften steckt an fast jedem Platz einer | Bis Ende 1962 waren es 2 Begehungen, bis Ende 1963 drei (nachgetragen, climbing-history.org). Die dritte Seilschaft brauchte im Juni 1963 nur 3,5 Tage, 2,7 bis 3,6 Tage sind 1975 also glaubhaft. Eher die 4,5 Tage im Konzept prüfen | S3.7 |
| A8 | Im Yosemite-Tal haben 55 von 71 Routen die Bekanntheit A, auch selten gekletterte. Sie gelten dadurch alle als etwa gleich gut besucht, und überall stecken ähnlich viele Haken | Bekanntheit in der Recherche feiner vergeben | S3.7 |
| E1 | Wie lange Haken und Bohrhaken im Fels wirklich halten, ist nicht nachgeschlagen. Gerechnet wird mit 28 und 56 Jahren wie bei der Felssicherung, alt halten sie 0,6-mal so oft | Echte Zahlen suchen und vergleichen | Betreuer, S3.7 |
| E2 | Am K2 gibt es im Oktober mehr gute Tage als im Juli (57 gegen 44 %), das wirkt zu gut | Beim Wetter prüfen | Betreuer, S1.5 |
| L1 | Die Eiger-Nordwand ist für gute Leute zu ungefährlich (1,7 % je Begehung). Sie kommt damit auf Stufe 6 und Wert 70, das Konzept nennt Stufe 8 und Wert 210 | Nach dem neuen Bau der Eiger-Karte noch einmal messen (Schritt 4c, zusammen mit A1 und A3). Stufe 8 wären es ab 6 % | S4.5 |
| L2 | The Nose mit Haken kommt auf Stufe 8 statt 6, weil an einer Stelle kaum Risse sind. Das gilt für viele Routen am El Capitan | Beim nächsten Bau prüfen, ob dort wirklich kaum Risse sind. Eine Route mit A2 dürfte nur dünne Risse haben (Hakenwert 6) | S4.5 |
| L3 | Am Eiger sagt der Kletterer fast bei jeder Linie, dass oft etwas herunterkommt, auch an der Westflanke. Das kommt von den Lawinenhängen in der Karte (A6) | Nach Schritt 4c noch einmal ansehen, erst dann die Grenze in `daten/linien.json` ändern (`gefahr_gross_ab`) | S4.3 |
| L4 | Die Suche nach Linien trifft keine echte Route genau, 13 von 43 liegen höchstens ein Feld daneben | Risse, Rinnen und Grate beim Suchen etwas bevorzugen, siehe Frage 5 in `spiel/BERICHT_S4b.md` | S4.3 |

Erledigt:

- Zu wenig Schnee im Alpenwinter (S1.5). Am 24.12.2026 behoben, alle Monatswerte des Wetters kommen jetzt aus Messdaten (`werkzeug/wetterwerte.py`). Am Eiger fallen im Januar rund 180 cm statt 46 cm, die Lawinen sind mit rund 190 cm geeicht.

# Eichliste

Was nach dem Programmieren an Zahlen eingestellt werden muss. Jeder Chat ergänzt hier, was ihm auffällt. Am Code ändert sich dadurch nichts, nur an den Dateien in `daten/`.

| Nr. | Was auffällt | Vorschlag | Woher |
|---|---|---|---|
| B1 | Everest ohne Flasche ist mit 6 bis 8 etwas zu leicht. Mit 8 kommen 94 statt 74 % heil zurück, mit 7 sind es 38 statt 22 % | Über 6.400 m rund 8 % mehr Verbrauch (`daten/koerper.json`, `gehen_oben` von 0,72 auf 0,78). Vorsicht, im Bruchharsch mit Flasche ist es schon jetzt zu schwer (24 statt 60 %) | S3.3 |
| B2 | Höhenkrankheit nach der Formel passt nicht zur Tabelle im Konzept (Basislager in 14 Tagen mit Höhe 3 sind es 6 statt 40 %) | Siehe Frage 1 in `spiel/BERICHT_S3b.md` | S3.3 |
| B3 | Erfrierungen am normalen Gipfeltag ohne Flasche sind zu selten (mit 7 sind es 8 % statt 42 %), beim Biwak von 1963 zu schwer (85 statt 46 % schwer) | Zuerst die Stunden an der echten Tour von 1963 prüfen, dann die Punkte je Stunde in Bewegung | S3.3 |
| B4 | Am Eiger gibt es auf 3.450 m von Mai bis August fast nie einen Sturmtag (0 bis 0,1 im Monat), im Januar gut zwei | Beim Wetter prüfen, ob Stürme im Alpensommer wirklich so selten 60 km/h erreichen | S3.6 |
| A1 | Steinschlag hängt in der Karte kaum an der Festigkeit des Felses. Fest gegen brüchig macht dort höchstens das 1,5-fache aus, im Konzept (P103) rund das 24-fache. Am El Capitan (fester Granit) kommt dadurch vermutlich zu viel herunter, an The Nose sterben 0,9 bis 2 % daran | Beim nächsten Bau der Karten die vier Stufen aus P103 nehmen (Schritt 4c) | S3.5 |
| A2 | In `FORMAT.md` steht beim Steinschlag „Treffer je Stunde“, gemeint sind offenbar Prozent je Stunde. So ist es gerechnet | Beim Bau der Karten bestätigen und den Satz ändern | S3.5 |
| A3 | Eiger-Nordwand ohne Umkehren, 5,6 % sterben mit Können 6 durch Steine, 3,0 % mit 7. Das Konzept erwartet 2,4 bis 4,2 %. Mit 7 passt es, mit 6 ist man samt Biwaks 74 Stunden in der Wand | So lassen und nach S4 noch einmal messen, wenn sie umkehren und Biwaks an sicheren Plätzen suchen | S3.5 |
| A4 | An der Nordwand sterben 1,5 % durch Schnee, der oben von den Graten bricht. Im Sommer droht das fast überall in der oberen Hälfte (0,1 % je Stunde) | Beim Eichen der Wechten (A24) die Chance bei Wärme prüfen | S3.5 |
| A5 | Westflanke mit zwei Amateuren (Können 4), 2,6 % der Touren enden tödlich durch einen Sturz, auch ohne Gefahren von außen. Für den leichtesten Weg ist das zu viel. Schuld sind 14 Stellen mit Wert 3, an denen bei brüchigem Fels ein Griff bricht oder einer der beiden am gemeinsamen Seil ausrutscht | Beim nächsten Bau der Karten prüfen, ob oben wirklich 7 Stellen Wert 3 haben, sonst die Stürze unter A44 eichen | S3.1 |
| A6 | Lawinenhänge stehen am Eiger fast überall auf der höchsten Stufe | Wird in Schritt 4c neu geeicht, der Code liest nur die Karte | S3.5 |
| E1 | Wie lange Haken und Bohrhaken im Fels wirklich halten, ist nicht nachgeschlagen. Gerechnet wird mit 28 und 56 Jahren wie bei der Felssicherung, alt halten sie 0,6-mal so oft | Echte Zahlen suchen und vergleichen | Betreuer, S3.7 |
| E2 | Am K2 gibt es im Oktober mehr gute Tage als im Juli (57 gegen 44 %), das wirkt zu gut | Beim Wetter prüfen | Betreuer, S1.5 |

Erledigt:

- Zu wenig Schnee im Alpenwinter (S1.5). Am 24.12.2026 behoben, alle Monatswerte des Wetters kommen jetzt aus Messdaten (`werkzeug/wetterwerte.py`). Am Eiger fallen im Januar rund 180 cm statt 46 cm, die Lawinen sind mit rund 190 cm geeicht.

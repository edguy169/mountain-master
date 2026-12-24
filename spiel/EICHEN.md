# Eichliste

Was nach dem Programmieren an Zahlen eingestellt werden muss. Jeder Chat ergänzt hier, was ihm auffällt. Am Code ändert sich dadurch nichts, nur an den Dateien in `daten/`.

| Nr. | Was auffällt | Vorschlag | Woher |
|---|---|---|---|
| B1 | Everest ohne Flasche ist mit 6 bis 8 etwas zu leicht. Mit 8 kommen 94 statt 74 % heil zurück, mit 7 sind es 38 statt 22 % | Über 6.400 m rund 8 % mehr Verbrauch (`daten/koerper.json`, `gehen_oben` von 0,72 auf 0,78). Vorsicht, im Bruchharsch mit Flasche ist es schon jetzt zu schwer (24 statt 60 %) | S3.3 |
| B2 | Höhenkrankheit nach der Formel passt nicht zur Tabelle im Konzept (Basislager in 14 Tagen mit Höhe 3 sind es 6 statt 40 %) | Siehe Frage 1 in `spiel/BERICHT_S3b.md` | S3.3 |
| B3 | Erfrierungen am normalen Gipfeltag ohne Flasche sind zu selten (mit 7 sind es 8 % statt 42 %), beim Biwak von 1963 zu schwer (85 statt 46 % schwer) | Zuerst die Stunden an der echten Tour von 1963 prüfen, dann die Punkte je Stunde in Bewegung | S3.3 |
| B4 | Am Eiger gibt es auf 3.450 m von Mai bis August fast nie einen Sturmtag (0 bis 0,1 im Monat), im Januar gut zwei | Beim Wetter prüfen, ob Stürme im Alpensommer wirklich so selten 60 km/h erreichen | S3.6 |

Erledigt:

- Zu wenig Schnee im Alpenwinter (S1.5). Am 24.12.2026 behoben, alle Monatswerte des Wetters kommen jetzt aus Messdaten (`werkzeug/wetterwerte.py`). Am Eiger fallen im Januar rund 180 cm statt 46 cm, die Lawinen sind mit rund 190 cm geeicht.

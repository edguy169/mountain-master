# Bericht S3a, Bewegen und Gefahren

Stand 24.12.2026. Auftrag in `spiel/AUFTRAG_S3.md`, Konzept v448.

## Kurz gesagt

Alle drei Pakete sind fertig, unter Linux geprüft und hochgeladen. Der eine Gesamtlauf am Ende hatte 190 Prüfungen ohne Fehler und dauerte 43 Sekunden. Unter Windows ist nichts gelaufen.

| Paket | Stand | Geprüft mit |
|---|---|---|
| S3.1 Gehen und Klettern | fertig | Einteilung aller Routen im Yosemite-Tal gleich wie die Vorlage `etappen_probe.py`, The Nose hat 12 Etappen wie im Konzept. Zeiten, Chancen, Haken, Schnee und Ausrüstung gegen die Tabellen (9 Prüfungen) |
| S3.2 Seil und Sicherung | fertig | So oft stirbt der Vorsteiger (P124), Fixseile (P99), Abseilen (P125), Aufteilen und allein losgehen wie `nicht_allein.py`. Je 30.000 Mal gewürfelt passt zur Chance ohne Würfeln (6 Prüfungen) |
| S3.5 Gefahren | fertig | Lawinen, Eisschlag, Steinschlag, Spalten, Wechten und Blitz gegen P72, P101 bis P104 und P111 bis P114 (7 Prüfungen) |

## Realistisch oder nicht

Je 1.000 Touren zu zweit, niemand dreht um, jede Tour hat ihr eigenes Wetter. Los geht es an einem Tag mit gutem Wetter. Weil das Entscheiden erst in S4 kommt, gilt eine einfache Regel. Sie nehmen die schnellste Art, bei der ein Sturz selten schlimm endet, rasten bei wenig Kraft und biwakieren bei Nacht und Sturm. An den Zahlen ist nichts gedreht.

Können 6 heißt sehr gut, 7 im Land vorn, 4 Amateur. Die mittlere Tour zählt bei den Stunden.

| Tour | Können | Reine Kletterzeit hinauf | Samt Biwaks | Fehlversuche je Tour | Stürze je Tour | Oben | Touren mit Toten ohne Gefahren von außen | Touren mit Toten mit allen Gefahren |
|---|---|---|---|---|---|---|---|---|
| The Nose 1975 | 6 | 91 Stunden | 8,4 Tage | 16,7 | 0,9 | 67 % | 15,9 % | 17,3 % |
| The Nose 1975 | 7 | 58 Stunden | 5,3 Tage | 4,7 | 0,15 | 94 % | 1,5 % | 3,3 % |
| Eiger-Nordwand 1966 | 6 | 33 Stunden | 3,1 Tage | 1,8 | 0,07 | 81 % | 1,5 % | 14,8 % |
| Eiger-Nordwand 1966 | 7 | 22 Stunden | 1,5 Tage | 0,3 | 0,06 | 89 % | 0,9 % | 8,9 % |
| Eiger-Westflanke 1966 | 4 | 13 Stunden | 1,1 Tage | 3,9 | 0,13 | 98 % | 2,6 % | 5,0 % |
| Eiger-Westflanke 1966 | 7 | 7 Stunden | 7 Stunden | 0 | 0,04 | 99 % | 0,3 % | 1,8 % |

Fehlversuche, Stürze und Oben gelten mit allen Gefahren.

- **The Nose passt mit 7.** 58 Stunden sind bei 10 Stunden am Tag 5,8 Tage, das Konzept nennt 5,5. Mit 6 ist sie zu schwer. Zwei Stellen haben kaum Risse, dort scheitern sie mit Haken in 85 % der Versuche, versuchen es aber immer weiter. In S4 würden sie umkehren.
- **Die Nordwand passt bei der Zeit.** Die Formel sagt 21,5 Stunden für heute und 1,3-mal so viel für 1963, also 28. Das liegt zwischen 22 und 33. Drei Tage samt Biwaks sind für 1966 normal.
- **Gestorben wird dort vor allem durch Steine.** Je Person 5,6 % mit 6 und 3,0 % mit 7, das Konzept erwartet 2,4 bis 4,2 %. Dazu kommen 1,5 und 1 % durch Schnee, der oben von den Graten bricht.
- **Die Westflanke passt bei der Zeit.** 7 Stunden für gute Leute, echt sind es 6 bis 7. Für Amateure ist sie zu gefährlich, 2,6 % der Touren enden durch einen Sturz tödlich.

Was davon einzustellen ist, steht als A1 bis A6 in `spiel/EICHEN.md`.

## Tempo

| Ein Tag am Eiger mit Wetter, Gefahren und Körper | Zeit | Je Kopf |
|---|---|---|
| 2 Leute | 3 ms | 1,4 ms |
| 20 Leute | 29 ms | 1,5 ms |
| 100 Leute | 155 ms | 1,6 ms |

Die Zeit wächst nur mit der Zahl der Leute. Während der Rechnung wird keine Datei gelesen oder geschrieben. Im Spielstand stehen nur Fixseile und losgetretene Wechten, nach 50 weiteren Seilschaften war er genauso groß wie vorher.

## Fragen mit Vorschlag

Der Vorschlag ist schon so eingebaut und in den Daten als Annahme markiert, außer es steht anders da.

| Nr. | Worum es geht | Vorschlag |
|---|---|---|
| 1 | Manche Stellen dauern mit Haken 15 Stunden und mehr. Darf man mittendrin im Seil übernachten | Ja, der Fortschritt bleibt. Noch nicht eingebaut, nur in der Probe so gerechnet, gehört zu S4 |
| 2 | Zeit mit Haken, wenn in einer Stelle gute und schlechte Risse vorkommen | Jeder Meter zählt nach seinen eigenen Rissen, die Chance nach dem schwersten Feld. Mit dem schwersten Feld für alles wären es an The Nose viel mehr Stunden |
| 3 | Wer wechselt, wie er sichert, verliert Zeit. Das Konzept nennt keine Zahl | 5 Minuten. Eingebaut sind 0, bis du es bestätigst |
| 4 | Stecken an The Nose 1975 schon Haken. Die Karte weiß es nicht | Je bekannter Route und Jahrzehnt in die Karte schreiben. Bis dahin steckt nichts |
| 5 | Wann aus weichem Schnee Bruchharsch wird. Er kommt deshalb im Moment nirgends vor | In der ersten Frostnacht nach einem Tag, an dem der Schnee weich war. Noch nicht eingebaut |
| 6 | Kann man auf steilem Firn ausrutschen, wo man nur geht (Wert 1 und 2). Das Konzept hat dafür keine Regel | Nein, erst ab Wert 3 |
| 7 | Die Kluft zwischen Gletscher und Wand steht in der Karte, aber ohne Chance hineinzufallen | Wie eine Stelle mit wenigen Spalten. Noch nicht eingebaut |
| 8 | Können Leute weiter oben Steine lostreten, die einen unten treffen | Ja, in brüchigem Fels doppelt so viel Steinschlag, solange jemand darüber klettert. Noch nicht eingebaut |

## Kleinere Annahmen

- Wert 1 dauert 1,15-mal so lang wie ein guter Weg. Wert 10 dauert so lang wie Wert 9.
- Gesichert ist nie schneller als gleichzeitig am Seil. Am Stand steht zu zweit jeder die halbe Zeit.
- Eis bei großer Kälte kostet ab 20 Grad unter null einen halben Punkt, ab 30 Grad einen ganzen.
- „Dünnes Eis“ zählt nur an Raueis und Eispilz. Der Baustein „Steiles und dünnes Eis“ steht an der Nordwand auf jedem Eisfeld.
- Auf einem Firngrat hält der Partner einen Sturz zu 60 %. Kräftige Partner halten ab Kraft 5 öfter.
- Beim Abseilen kosten jede weitere Person 10 Minuten. Wenig Energie heißt unter 30.
- Ein Fixseil hält in Felswänden ab 70 Grad ohne Eis doppelt so lang. Reißt es unter 30 Grad, passiert nichts.
- Eine Lawine braucht Schnee ab 1 cm oder ein Feld über der Schneegrenze. Nachmittag heißt 12 bis 18 Uhr.
- Mehrere warme Tage heißt zwei. Wechten werden 75 Tage zurück verfolgt.
- Über der Schneegrenze ist der Boden harter Firn. Die Grenze wandert mit dem Monat, am Eiger zwischen 470 m im Januar und 2.900 m im Juli.
- Steine treffen einzelne Leute, Lawinen und Eisschlag alle zusammen. Helfer graben nacheinander.
- Schnee hält im steilen Fels nicht auf.

## Abweichungen von den Vorlagen

- Ein Sattel zählt beim Einteilen auch als Platz, so steht es im Konzept (P167).
- Bei dünnen Rissen sterben 1980 nach der Rechnung 2,6 % der gestürzten Vorsteiger, im Konzept stehen 2,4. Alle anderen Werte der Tabelle treffen.

## Für S4

- `Unterwegs.Frage` gibt Chance, Stunden und Gefahr ohne Würfeln. Mit der eigenen Karte zählt nur, was derjenige weiß.
- `Unterwegs.Versuche`, `SeileAb` und `Warte` würfeln und geben Stücke für den Körper.
- Die Probe von oben läuft mit `touren` (dazu `--ruhig` ohne Gefahren, `--stufe 7`, `--zahl 100`), eine einzelne Tour mit `tour Nose`.

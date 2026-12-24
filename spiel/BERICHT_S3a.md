# Bericht S3a, Bewegen und Gefahren

Stand 24.12.2026. Auftrag in `spiel/AUFTRAG_S3.md`, Konzept v448.

## Kurz gesagt

Alle drei Pakete und der Nachtrag S3.7 sind fertig, unter Linux geprüft und hochgeladen. Der Gesamtlauf am Ende von S3.7 hatte 204 Prüfungen ohne Fehler und dauerte 43 Sekunden. Unter Windows ist nichts gelaufen.

| Paket | Stand | Geprüft mit |
|---|---|---|
| S3.1 Gehen und Klettern | fertig | Einteilung aller Routen im Yosemite-Tal gleich wie die Vorlage `etappen_probe.py`, The Nose hat 12 Etappen wie im Konzept. Zeiten, Chancen, Haken, Schnee und Ausrüstung gegen die Tabellen (9 Prüfungen) |
| S3.2 Seil und Sicherung | fertig | So oft stirbt der Vorsteiger (P124), Fixseile (P99), Abseilen (P125), Aufteilen und allein losgehen wie `nicht_allein.py`. Je 30.000 Mal gewürfelt passt zur Chance ohne Würfeln (6 Prüfungen) |
| S3.5 Gefahren | fertig | Lawinen, Eisschlag, Steinschlag, Spalten, Wechten und Blitz gegen P72, P101 bis P104 und P111 bis P114 (7 Prüfungen) |
| S3.7 Haken, Steine, Bruchharsch | fertig | Feste Lagen für jeden Punkt (9 Prüfungen), siehe den nächsten Abschnitt |

## Nachtrag S3.7

### Steckende Haken

Das Spiel rechnet für jede Route selbst aus, was steckt und wie alt es ist. Alle zwei Meter ist Platz für einen Haken, dazu alle 50 m ein Stand. Gezählt werden nur Strecken, die man mit Haken klettert (ab Fels 7).

| The Nose | Seilschaften vorher | Plätze | Gut | Angeschlagen | Leer |
|---|---|---|---|---|---|
| 1963 | 5 | 380 | 155 | 0 | 225 |
| 1975 | 50 | 380 | 374 | 0 | 6 |
| 2026 | 606 | 380 | 308 | 72 | 0 |

2026 stammt der älteste gute oder angeschlagene Haken von 1995. Im Spiel selbst ist 2020 das letzte Jahr, die Haken lassen sich trotzdem für 2026 ausrechnen.

| Feste Lage | Ergebnis |
|---|---|
| Beliebte Route 2010, zehn Seilschaften im Jahr | Alle 380 Plätze gut |
| Dieselbe Route, seit 1970 niemand mehr da | Alle 380 angeschlagen, 2030 zählt keiner mehr |
| Haken von 1965 | Bis 1993 gut, bis 2021 angeschlagen, 2026 zählt er nicht mehr |
| Überall steckt ein guter Haken | Niemand schlägt einen neuen, nichts bleibt zurück, 2 Stunden je 100 m |
| Alle angeschlagen, eigene Haken dabei | Man schlägt neue, Zeit und Verlust wie an einer leeren Stelle |
| Alle angeschlagen, keine eigenen dabei | Man nutzt die alten, sie halten 0,6-mal so oft |
| Glatte Stelle | Nur die erste Seilschaft bohrt. Auf beliebten Routen wird nach 28 Jahren ersetzt, sonst bleibt der alte |
| Neue Linie im Spiel | Vorher leer, danach stecken die eigenen Haken, auch nach dem Laden |

**Zahl der Seilschaften.** Sie steht als Annahme in `daten/haken.json`. Den Andrang der Regionen gab es doch schon als Datei (`daten/wie_viel_los.json`), er zählt mit, dazu Bekanntheit, Schwere und Jahr.

| Route | Geschätzt | Echt |
|---|---|---|
| Eiger-Nordwand bis Ende 1959 | 17 | 16 (de.wikipedia.org, Eiger-Nordwand) |
| Eiger-Nordwand bis Ende 1964 | 47 | 51 (de.wikipedia.org, Eiger-Nordwand) |
| The Nose bis Ende 1960 | 3 | 2 (en.wikipedia.org, El Capitan) |

Wo echte Zahlen da sind, gelten sie. Für The Nose nach 1960 habe ich keine gefunden, die Websuche war gesperrt. Die 50 bis 1975 sind also nur geschätzt.

### The Nose 1975 neu gerechnet

Je 1.000 Touren zu zweit mit allen Gefahren, 10 Kletterstunden am Tag.

| Können | Nichts steckt | Mit steckenden Haken | Konzept |
|---|---|---|---|
| 6 | 92 Stunden, 9,2 Tage | 36 Stunden, 3,6 Tage | 5,5 Tage ohne, 4,5 mit vielen |
| 7 | 59 Stunden, 5,9 Tage | 27 Stunden, 2,7 Tage | 5,5 Tage ohne, 4,5 mit vielen |

- **Ohne Haken passt es, mit Haken ist es 1 bis 2 Tage zu schnell.** Nach der Regel steckt 1975 an fast jedem Platz einer. Das Konzept rechnet wohl mit deutlich weniger. Auf 4,5 Tage käme man mit Können 7, wenn etwa 4 von 10 Plätzen besetzt wären, also ungefähr so viel wie 1963.
- **1963 passt.** Mit Können 6 sind es 6,6 Tage, mit 7 sind es 5,1. Das Konzept nennt 6,5.
- **Es sterben viel weniger.** Mit Können 6 enden 2,1 % der Touren tödlich, vorher waren es 17,3. Sie bleiben nicht mehr an den beiden Stellen mit kaum Rissen hängen.

### Die übrigen Punkte

| Punkt | Eingebaut |
|---|---|
| Steine von oben | Doppelt so viele, solange eine andere Seilschaft darüber in brüchigem Fels klettert. Darüber heißt in der Falllinie und bis 300 m höher (Annahme) |
| Bruchharsch | In der Stunde, bevor der Firn weich wird (die Dauer ist eine Annahme). Gehen dauert dann 1,5-mal so lang und kostet mehr Kraft |
| Randkluft | Zählt je Überquerung wie eine ganze Stelle mit wenigen Spalten |
| Wechsel der Sicherung | 5 Minuten, wenn sie anders sichern als an der letzten Kletterstelle |
| Im Seil übernachten | Kommt mit S4 |

**Tempo.** Das Ausrechnen der Haken kostet nichts Spürbares, ein Tag am Eiger mit 100 Leuten liegt weiter unter 0,2 Sekunden. Im Spielstand steht je Route nur eine Zahl für Haken und eine für Bohrhaken je Jahrzehnt. Dazu steht dort je Seilschaft, wo sie gerade klettert, und bei neuen Linien der Verlauf.

### Neue Fragen mit Vorschlag

| Nr. | Worum es geht | Vorschlag |
|---|---|---|
| 9 | In der Eiger-Nordwand steckt nach der Regel nichts. Ihre schwerste Stelle ist Fels 5, dort klettert man frei, und gezählt wird nur, wo mit Haken geklettert wird | Auch wo man frei klettert und zum Sichern Haken schlägt, bleibt etwas stecken, nach denselben Zahlen. Noch nicht eingebaut |
| 10 | The Nose 1975 ist mit steckenden Haken schneller als im Konzept | So lassen und beim Eichen entscheiden (`spiel/EICHEN.md`, A7) |
| 11 | Zählt auch der eigene Vorsteiger als jemand, der von oben Steine lostritt | Nein, nur andere Seilschaften. So ist es eingebaut |

## Realistisch oder nicht

Je 1.000 Touren zu zweit, niemand dreht um, jede Tour hat ihr eigenes Wetter. Los geht es an einem Tag mit gutem Wetter. Weil das Entscheiden erst in S4 kommt, gilt eine einfache Regel. Sie nehmen die schnellste Art, bei der ein Sturz selten schlimm endet, rasten bei wenig Kraft und biwakieren bei Nacht und Sturm. An den Zahlen ist nichts gedreht.

Können 6 heißt sehr gut, 7 im Land vorn, 4 Amateur. Die mittlere Tour zählt bei den Stunden.

| Tour | Können | Reine Kletterzeit hinauf | Samt Biwaks | Fehlversuche je Tour | Stürze je Tour | Oben | Touren mit Toten ohne Gefahren von außen | Touren mit Toten mit allen Gefahren |
|---|---|---|---|---|---|---|---|---|
| The Nose 1975 | 6 | 36 Stunden | 3,2 Tage | 0,6 | 0,01 | 97 % | 0 % | 2,1 % |
| The Nose 1975 | 7 | 27 Stunden | 2,2 Tage | 1,2 | 0,02 | 98 % | 0,3 % | 1,9 % |
| Eiger-Nordwand 1966 | 6 | 34 Stunden | 3,1 Tage | 1,8 | 0,07 | 80 % | 1,7 % | 15,4 % |
| Eiger-Nordwand 1966 | 7 | 23 Stunden | 1,6 Tage | 0,4 | 0,06 | 88 % | 0,8 % | 9,2 % |
| Eiger-Westflanke 1966 | 4 | 13 Stunden | 1,1 Tage | 3,9 | 0,13 | 98 % | 2,8 % | 4,9 % |
| Eiger-Westflanke 1966 | 7 | 7 Stunden | 7 Stunden | 0 | 0,04 | 99 % | 0,3 % | 1,8 % |

Fehlversuche, Stürze und Oben gelten mit allen Gefahren.

- **The Nose** steht oben im Abschnitt S3.7.
- **Die Nordwand passt bei der Zeit.** Die Formel sagt 21,5 Stunden für heute und 1,3-mal so viel für 1963, also 28. Das liegt zwischen 23 und 34. Drei Tage samt Biwaks sind für 1966 normal.
- **Gestorben wird dort vor allem durch Steine.** Je Person 5,8 % mit 6 und 3,3 % mit 7, das Konzept erwartet 2,4 bis 4,2 %. Dazu kommen 1,6 und 1 % durch Schnee, der oben von den Graten bricht.
- **Die Westflanke passt bei der Zeit.** 7 Stunden für gute Leute, echt sind es 6 bis 7. Für Amateure ist sie zu gefährlich, 2,8 % der Touren enden durch einen Sturz tödlich.

Was davon einzustellen ist, steht als A1 bis A8 in `spiel/EICHEN.md`.

## Tempo

| Ein Tag am Eiger mit Wetter, Gefahren und Körper | Zeit | Je Kopf |
|---|---|---|
| 2 Leute | 3 ms | 1,4 ms |
| 20 Leute | 29 ms | 1,5 ms |
| 100 Leute | 155 ms | 1,6 ms |

Die Zeit wächst nur mit der Zahl der Leute. Während der Rechnung wird keine Datei gelesen oder geschrieben. Im Spielstand stehen nur Fixseile und losgetretene Wechten, nach 50 weiteren Seilschaften war er genauso groß wie vorher.

## Fragen 1 bis 8

Alle entschieden am 24.12.2026, siehe „Abnahme“ in `spiel/AUFTRAG_S3.md`. Eingebaut sind 2 bis 8 (3, 4, 5, 7 und 8 mit S3.7). Frage 1, das Übernachten im Seil mitten in einer Stelle, kommt mit S4.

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
- Eine übliche Seilschaft hat Können 6. Wo sie frei nur zu 50 % durchkommt, klettert sie mit Haken.
- Eine Stelle ist mit Haken erst dann leicht (Wert 3), wenn an jedem Platz einer steckt.
- Führen mehrere Routen durch ein Feld, zählt die, in der am meisten steckt.
- Ab fünf geschätzten Seilschaften im Jahr gilt eine Route als beliebt.

## Abweichungen von den Vorlagen

- Ein Sattel zählt beim Einteilen auch als Platz, so steht es im Konzept (P167).
- Bei dünnen Rissen sterben 1980 nach der Rechnung 2,6 % der gestürzten Vorsteiger, im Konzept stehen 2,4. Alle anderen Werte der Tabelle treffen.

## Für S4

- `Unterwegs.Frage` gibt Chance, Stunden und Gefahr ohne Würfeln. Mit der eigenen Karte zählt nur, was derjenige weiß.
- `Unterwegs.Versuche`, `SeileAb` und `Warte` würfeln und geben Stücke für den Körper.
- Die Probe von oben läuft mit `touren` (dazu `--ruhig` ohne Gefahren, `--stufe 7`, `--zahl 100`), eine einzelne Tour mit `tour Nose`.

# Bericht FIX-1, Bewegen, Gefahren, Schnee

Stand 24.12.2026. Auftrag in `spiel/AUFTRAG_FIX.md`, Funde aus `spiel/BERICHT_RED_C.md` und `spiel/BERICHT_RED_K.md`.

## Kurz gesagt

Alle 28 Funde waren am neuen Stand noch da und sind behoben, keiner war falsch. Dazu bemerken jetzt eigene Prüfungen die vier Stellen, die vorher niemandem aufgefallen sind. Der Gesamtlauf am Ende dauerte 1 Minute 35, alle 322 Prüfungen sind grün. Geprüft ist nur unter Linux, nicht unter Windows.

Die Prüfungen stehen in `kern.tests/Bewegung/FixTests.cs` und heißen nach dem Fund, C12 steht in `WetterTests`.

## Fehler im Code (RED-C)

| Fund | Was falsch war | Was jetzt gilt | Prüfung |
|---|---|---|---|
| A1 | Derselbe Stein traf im selben Augenblick noch einmal | Die Minute jedes Treffers steht fest, und der Augenblick des Treffers ist danach vorbei. Von 877 schweren Treffern kam keiner doppelt, vorher 685 von 869 | `A1_Ein_Stein_trifft_nur_einmal`, `A1_Derselbe_Wurf_auch_wenn_die_Gefahr_sich_aendert` |
| B1 | Eigene Haken verschwanden auf Routen, die es offiziell erst später gibt | Sobald im Spiel jemand dort war, zählen seine Haken | `B1_…` über alle Routen in Yosemite und am Eiger, 1963 und 1975 |
| B3 | Nach dem Laden steckte manchmal ein Haken mehr | Der Spielstand rundet nicht mehr, auch nicht die Länge neuer Linien | `B3_…` |
| B6, C9 | Die Abfrage beim Gehen kannte keine Hindernisse, eine leere Gruppe führte zum Absturz | Abfrage und Versuch fragen an derselben Stelle nach | `B6_C9_C10_…` |
| B7 | Die Spaltengefahr galt immer dem Ersten in der Liste | Sie gilt dem, der vorn geht. Zu zweit hat auch der Partner seine Gefahr. Für Wechten dasselbe | `B7_…`, gefragt gegen 60.000 Würfe |
| B9 | Ein Hang galt nach der Lawine bis zu einer Stunde noch als voll | Er ist sofort leer, auch beim zweiten Mal. Eine Frage dazwischen ändert nichts | `B9_…` |
| B11 | Eine kurze Warnung löschte die lange | Es gilt immer die stärkste, die noch läuft, auch beim Erzählen und nach dem Laden | `B11_…` |
| B12 | Wer zuerst gerechnet wurde, lebte sicherer | Steine treten nur Seilschaften los, die schon vorher oben waren | `B12_…` |
| C1 | Lawine über eine Wand, Abfrage und Wurf verschieden | gleich | `C1_…`, 400.000 Würfe |
| C2 | Frisch ausgebesserte Seile waren gleich wieder schlecht | Ausgebessert heißt gut, danach altern sie weiter | `C2_…` |
| C3 | Die mittlere Dauer war zu lang, wenn es selten klappt | Mittel über alle Ausgänge, höchstens 5 % neben 20.000 Würfen | `C3_…` |
| C4 | Die Gefahr der ersten Stunde galt für die ganze Stelle | Stunde für Stunde wie beim Würfeln | `C4_…` |
| C10 | Warten mit minus einer Stunde | wird abgelehnt | `B6_C9_C10_…` |
| C11 | Höhe am Ende einer Stelle bis zu 76 m daneben | Höhe des Felds | `C11_…` |
| C12 | Die Tempoprüfung fürs Wetter war rot, wenn nebenher etwas rechnete | Misst abwechselnd und mehrmals. Die Prüfung, ob Dateien angefasst werden, hatte dieselbe Schwäche | `Alte_Woche_so_schnell_wie_junge…` |

## Fehlende Regeln (RED-K)

| Fund | Was jetzt gilt | Prüfung |
|---|---|---|
| K2 | Wer allein geht, sichert sich selbst, braucht Seil und Felssicherung und darf mit Haken klettern. Es dauert wie zu zweit. Am Ende hält ihn kein Partner. Allein ohne Seil bleibt ohne Sicherung | `K2_Allein_mit_Seil`, gefragt gegen 30.000 Würfe |
| K7 mit B8 | Lawine, Eisschlag und Wechte nehmen Lager und Fixseile mit, mit und ohne Leute, nach denselben festen Würfen. Gerechnet wird nur, wo ein Lager oder Seil ist | `K7_…`, `B8_…` |
| K8 | Ein abgegangener Hang ist auch von selbst ruhig, bis neuer Schnee kommt. Kommt eine Lawine von oben, ist danach der Hang leer, aus dem sie kam | `K8_…` |
| K9 | Wer nur gestützt gehen kann, braucht einen eigenen Helfer. Beide brauchen doppelt so lang, der Helfer zahlt wie mit voller Last, ab Wert 1 geht es nicht | `K9_Stuetzen` |
| K10 | Nach einem Fehlversuch fällt in 2 % etwas herunter, mit tauben Fingern in 5 %. Im Fels Hammer oder Handschuh, im Eis Pickel oder Handschuh | `K10_…` |
| K12 | Ein Steintreffer reißt ein Stück Fixseil ab. Ab 30 cm Neuschnee liegen Seile darunter, der Erste gräbt sie aus | `K12_…` |
| K13 | Schrauben halten in weichem Eis 0,6-mal so oft. Blankeis statt Firn kostet einen Punkt | `K13_…` |
| K17 | Die Tabelle fürs Einüben gilt, nur auf dieser Route, bis Grad 6 höchstens ein halber Punkt | `K17_…` |
| K18 | Der Anteil Eis verschiebt sich, aus 30 % werden im Winter 60, im warmen, trockenen Sommer reiner Fels | `K18_…` |
| K19 | Ein Notbehelf kostet 1 Punkt statt 2,25. Ein fehlender Handschuh zählt bei Frost als fehlendes Teil | `K19_K21_…` |
| K21 | Harter Firn mit gutem Tritt bringt einen halben Punkt | `K19_K21_…` |
| K25 | Risikoeinschätzung 1 erkennt 20 %, 2 erkennt 35 % | `K25_…` |

## Vier Lücken in den Prüfungen (RED-C, Punkt 9)

Schlechte Sicht beim Klettern, Verirren in der Nacht, einzeln queren und das Seil, das im Sturz leidet, haben jetzt je eine Prüfung (`Luecke_…`). Alle vier Stellen habe ich zur Probe wieder verdreht, jedes Mal wurde die Prüfung rot. Drei weitere Stellen fallen weiter nur beim Vergleich mit Python auf (steiler Hang mit Neuschnee, Grat im Blick, weniger Lager), dort habe ich nichts ergänzt.

## Waren die Prüfungen vorher rot

- Auf dem alten Stand wirklich rot gesehen: A1, B1, B3, B6, B9, B11, C1, C2, C3, C4, C11, K2, K25.
- B7, B12, C10, K7, K8, K13 und K21 brauchen Neues, das es im alten Stand nicht gab. Dort habe ich die Reparatur wieder ausgebaut, und die Prüfung wurde rot.
- C9 steht in derselben Prüfung wie B6. Die war rot, blieb aber schon bei B6 stehen, C9 selbst habe ich nicht einzeln rot gesehen.
- Bei B8, K9, K10, K12, K17, K18 und K19 fehlte die Regel ganz oder zum Teil. Dort steht die Lage aus dem Konzept als feste Prüfung, rot gesehen habe ich sie nicht. C12 hing vom Rechner ab.

## 1.000 Touren, vorher und nachher

Seit dem Bericht S3a wurden beide Karten neu gebaut, mit viel weniger Steinschlag am El Capitan. Die Zahlen von damals passen deshalb nicht mehr zum Vergleich. „Vorher“ ist hier der Stand kurz vor FIX-1 mit den neuen Karten, frisch gerechnet. Danach kamen auch Änderungen aus FIX-2 dazu, die stecken im „Nachher“ mit drin.

| Tour | Können | Stunden unterwegs | Oben | Touren mit Toten |
|---|---|---|---|---|
| The Nose 1975 | 6 | 32,8, dann 32,8 | 99,2 %, dann 99,3 % | 0,3 %, dann 0,3 % |
| The Nose 1975 | 7 | 26,9, dann 27,2 | 99,7 %, dann 99,6 % | 0,2 %, dann 0,4 % |
| The Nose 1963 | 6 | 82,8, dann 82,9 | 98,0 %, dann 97,0 % | 0,5 %, dann 0,7 % |
| The Nose 1963 | 7 | 59,2, dann 59,2 | 99,1 %, dann 99,2 % | 0,3 %, dann 0,4 % |
| Eiger-Nordwand 1966 | 6 | 39,5, dann 41,1 | 78,0 %, dann 81,3 % | 13,7 %, dann 12,1 % |
| Eiger-Nordwand 1966 | 7 | 26,3, dann 28,3 | 87,9 %, dann 87,4 % | 9,2 %, dann 9,4 % |
| Eiger-Westflanke 1966 | 4 | 11,9, dann 12,0 | 98,5 %, dann 97,6 % | 2,1 %, dann 4,1 % |
| Eiger-Westflanke 1966 | 7 | 6,6, dann 6,6 | 99,2 %, dann 99,1 % | 0,9 %, dann 1,5 % |

- **Nordwand mit 6:** Steinschlag tötet seltener (98, dann 84), Stürze öfter (11, dann 19). Beides liegt noch im Bereich des Zufalls.
- **Westflanke mit 4:** Der Sprung war vor allem Zufall. Mit je 3.000 Touren sind es 2,9 und 3,6 %, auch dieser Unterschied kann noch Zufall sein.
- **Ohne Gefahren von außen, Können 6 und an der Westflanke 4:** Nordwand 1,2 und 2,1 %, Westflanke 1,4 und 1,8 %, The Nose 1975 0,1 und 0,2 %, The Nose 1963 0,6 und 0,9 %. Es wird überall etwas gefährlicher. Einzeln ist das kaum mehr als Zufall, die Richtung passt aber zu blankem Eis, weichen Schrauben und verlorenem Werkzeug.

## Für S4a

- **`Unterwegs.AmBerg(tag, uhr, stunden)`** in der Tagesschleife aufrufen, nach den Leuten und für dieselbe Zeit. Es gibt zurück, welche Lager und Seile weg sind. Ohne diesen Aufruf bleiben leere Lager heil. Sind Leute dabei, geht es von selbst.
- **Allein:** Die Voreinstellung heißt gesichert. Wer allein ohne Seil unterwegs ist, muss jetzt ausdrücklich ohne Seil gehen, sonst kommt „kein Seil“.
- **Seilschaften nach der Uhrzeit rechnen**, die frühere zuerst. Nur dann zählt, wer schon oben ist.
- **`Frage`** hat am Ende einen neuen Wert dafür, wer vorn geht. Ohne Angabe ist es wie bisher der Erste.
- **`Geher.Geuebt`** je Route füllen, sobald es die Chronik gibt. Das steht noch nicht im Spielstand, ebenso wenig, was unterwegs verloren ging.
- **`Stueck`** sagt jetzt auch, was heruntergefallen ist und wer wen stützt.
- **`Fixseile.BessereAus`** braucht jetzt den Tag. Bisher rief es niemand auf.

## Fragen, mit Annahme schon eingebaut

Alle Zahlen stehen in `daten/` und sind dort als Annahme markiert, bis auf die beiden mit Stern, die stehen nur im Code.

| Nr. | Frage | Eingebaut ist |
|---|---|---|
| 1 | Ab wann liegt ein Fixseil unter Schnee, und wie lange gräbt man | Ab 30 cm. Ausgraben dauert wie Ausbessern halb so lang wie neu legen |
| 2 | Reißt jeder Stein ein Fixseil ab | Ja, das getroffene Stück* |
| 3 | Wer kann einen Notbehelf | Ab Überleben 3 wie beim Schienen. Verlorene Steigeisen ersetzt nichts |
| 4 | Wann ist Firn blank | Unter der Schneegrenze des Monats, wenn kein lockerer Schnee liegt |
| 5 | Wann halten die Tritte im Firn gut | Bei Frost, ohne lockeren Schnee und ohne Bruchharsch |
| 6 | Wann gilt Winter und wann trockener Sommer für den Anteil Eis | Mittel der letzten 14 Tage. Winter ab minus 10 Grad, reiner Fels ab plus 5 Grad und drei trockenen Tagen |
| 7 | Wer verliert den Hammer | Nur bei Material von vor 1980. Ohne Hammer fehlt ihm die ganze Felssicherung |
| 8 | Aus welchem Hang kam eine Lawine von oben | Die Karte nennt nur die Zahl der Hänge. Die Bahn wird nachgerechnet und findet bei 89 % von je 300 geprüften Feldern einen Hang. Wo keiner passt, trifft es nur das eine Feld, und kein Hang wird leer* |

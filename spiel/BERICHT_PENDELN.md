# Bericht Hinüberpendeln (P346, Auftrag PENDEL, 24./25.12.2026)

Fertig. Am King Swing lässt man sich jetzt ab und schwingt zur Eagle Ledge hinüber, statt durch glatten Fels zu klettern. Das gilt für den Spieler, für alle anderen Kletterer und für die Suche nach neuen Linien. Auf der Karte Yosemite liegt die Eagle Ledge links vom Boot Flake, und neun Routen haben ihre Pendel.

**Nachtrag vom 25.12.2026:** Frage 1 ist mit ja entschieden und eingebaut, die vier Felder an der Nose haben jetzt gute Risse. Einzelheiten ganz unten. Alles dazwischen beschreibt den Stand davor.

## Beispiel vom King Swing

So steht es im Spiel (gewürfelte Tour, Juni 1975, zwei Kletterer mit Können 7):

> **13. 6. Gegen 9 Uhr, eine Stelle auf 1.800 m**
> Kletternd kommt man da nicht hinüber. Ablassen und quer über die Wand laufen, das könnte gehen. Viermal rennt Felipe über die Wand, unter sich das ganze Tal. Beim vierten Mal bleibt die Hand an der Kante. Das war der King Swing.

Und wenn einer danebengreift:

> Ablassen, laufen, den Riss packen. Das klingt einfach, solange keiner hinunterschaut. Eine Armlänge zu kurz. Du schwingst zurück und hängst da wie die Wäsche.

Dahinter steckt: Der Bessere wird 20 Minuten abgelassen und versucht es, 10 Minuten je Versuch. Es zählt wie eine Stelle mit 5, weil es rund 30 m sind. Mit Können 6 klappt es zu 97 % beim ersten Mal. Der Zweite lässt sich danach in 20 Minuten hinüber. Zusammen sind das 50 Minuten.

## Was gebaut ist

| Was | Wie |
|---|---|
| Bewegung | Eigene Art, auf Klettern und Sichern aufgebaut. Alle Zahlen stehen in `daten/bewegung.json` unter `pendeln` |
| Wann es nicht geht | Ohne Seil, allein ohne eigene Sicherung, nach oben, weiter als 30 m, unter 60 Grad |
| Anschlagen | Wie ein Sturz ins Seil, der Stand hält immer |
| Nicht frei | Nach dem ersten Pendel ist die Begehung nicht mehr frei, auch in der Wertung |
| Rückzug | Hängt drüben kein Seil mehr, seilen sie gerade hinunter ab, bis sie wieder auf ihrer Linie sind. Hängt noch eins, geht es daran zurück, je 20 Minuten |
| Notfall und Abstieg | Benutzen denselben Rückweg |
| Neue Linien | Die Suche pendelt, wenn es günstiger ist als klettern. Im Versuch tat es eine von zwölf Linien durch den El Capitan |
| Spielstand | Auch mitten im Pendel und auf dem Rückweg danach. Ältere Spielstände auf der Nose, die gerade am Berg sind, können an einer anderen Stelle weitergehen, weil die Route anders verläuft |
| Texte | Vorschlag, gelungen, daneben, angeschlagen, Hinüberlassen und ein eigener Satz für den King Swing, Deutsch und Englisch, zusammen 36 Sätze je Sprache |

Die deutschen Sätze stehen in der neuen Datei `spiel/texte/berg.de.json`. Alles andere am Berg gibt es noch nur auf Englisch (kommt mit S7.3), deshalb stehen im deutschen Spiel beide Sprachen nebeneinander.

## Karte Yosemite

Die Eagle Ledge lag falsch, weil sich beim Bau der Wand oberhalb der Kante links und rechts vertauscht hatten. Berichtigt sind Eagle Ledge, Camp IV und Great Roof, und zwar bei The Nose, Grape Race, Triple Direct, Ephemeron und The Direct Line. Höhen, Felder, Schwierigkeit und Risse sind unverändert, beide Kartenprüfungen sagen ja.

| Route | Pendel | seitlich | tiefer | Beleg |
|---|---|---|---|---|
| The Nose | zu den Stovelegs | 14 m | 13 m | Pendel belegt, Maße geschätzt |
| The Nose | King Swing | 30 m | 15 m | belegt, Tiefe geschätzt |
| North America Wall | über der Mazatlan Ledge | 8 m | 16 m | Pendel belegt, Maße geschätzt |
| Mirage | zur linken Verschneidung | 19 m | 7 m | belegt sind drei, in der Karte ist Platz für eins |
| Never Never Land | über Timbuktu | 20 m | 30 m | Pendel belegt, Maße geschätzt |
| Cosmos | unter dem Window | 11 m | 23 m | Pendel belegt, Maße geschätzt |
| South Seas | über dem Great White Shark | 14 m | 4 m | Pendel belegt, Maße geschätzt |
| Neptune | auf der Platte | 12 m | 11 m | Pendel belegt, Maße geschätzt |
| Grape Race | Länge 12, zur Eagle Ledge | 18 m | 5 m | belegt sind zwei, eins ist eingetragen |
| Quo Vadis | Schlüssellänge | 28 m | 3 m | Pendel belegt, Maße geschätzt |

Nicht berichtigt: Die Grape Race liegt zwischen Länge 4 und 11 weiter rechts der Nose, in echt links. Andere Routen der Gegend (zum Beispiel Mediterraneo) können dieselbe Verwechslung haben, das war nicht Teil des Auftrags. Die Schreibweise steht in `FORMAT.md`, das Werkzeug `routen_nachtragen.py` kann Pendel jetzt auch bei anderen Karten eintragen.

## Vergleich, je 1.000 Touren zu zweit

| Tour | Können | oben vorher | oben jetzt | mit guten Rissen (Frage 1) | Stunden hinauf vorher | jetzt | mit guten Rissen | Tote vorher / jetzt / mit guten Rissen |
|---|---|---|---|---|---|---|---|---|
| Nose 1963 | 4 | 62 | **0** | 23 | 249 | keiner oben | 275 | 8 / 11 / 13 |
| Nose 1963 | 6 | 959 | **490** | 952 | 133 | 195 | 150 | 5 / 11 / 5 |
| Nose 1975 | 4 | 340 | 354 | 358 | 99 | 120 | 120 | 4 / 8 / 7 |
| Nose 1975 | 6 | 977 | 971 | 968 | 50 | 51 | 51 | 5 / 3 / 4 |

Vorher und jetzt sind auf demselben Stand gerechnet, nur mit und ohne diesen Auftrag. Das Pendel selbst macht die Tour nicht schwerer. Der Unterschied 1963 kommt fast ganz von den vier Feldern aus Frage 1, der Rest davon, dass die Linie links etwas länger ist.

**Für WM-E:** Die Etappenblätter vom Yosemite müssen einmal neu geschrieben werden, damit auch ferne Touren die neue Linie und die Pendel kennen. Ältere Blätter bleiben lesbar.

## Fragen

1. **Dürfen vier Felder der Nose gute Risse bekommen?** Die neue Linie von der Eagle Ledge zum Great Roof führt über Felder, die in der Karte dünne oder kaum Risse haben. In echt ist dort ein gutes Risssystem, und so steht es auch in der Recherche zur Nose. Mit schlechten Rissen dauert das Hochziehen 1963 viel länger. *Vorschlag: ja, bei den vier Feldern 49124, 49168, 49238 und 49411 die Risse auf gut setzen, Höhen und Schwierigkeit bleiben. Dann kommen wieder 952 von 1.000 hinauf, und das Spiel schätzt die Nose auch wieder als Route für Könner mit 5 ein statt mit 6. Eingebaut ist es nicht.*
2. **Wie breit zählt das Ziel?** Die Karte kennt nur Felder, keine Meter dazwischen. *Eingebaut: Bei neuen Linien zählt seitlich bis zum Rand des Zielfelds, höchstens eine Seillänge (45 m) tiefer. In einer Route gilt, was dort steht.*
3. **Was ist drüben ein Riss oder Absatz?** *Eingebaut: gute oder dünne Risse, ein Biwakplatz, oder die Formen Riss, Verschneidung und Kamin.*
4. **Wer frei klettern will und vor einem Pendel steht:** *Eingebaut: Er kehrt nicht um, sondern pendelt. Ab da ist frei vorbei, und er darf sich auch an Haken hochziehen.*
5. **Seil hängen lassen:** *Eingebaut: Das geht nur mit einem Fixseil, das jemand dort legt. Zwei Leute mit einem Seil nehmen es immer mit und können dann nicht zurück.*

## Andere Karten mit Pendeln (nichts geändert)

31 Dateien der Recherche nennen eins, dazu die alte Liste `daten/routen.json` (Nameless Tower, Fitz Roy) und die Wegpunkte `verfahren/landschaft/g5/wegpunkte_29.json` (Piz Badile).

| Karte | Berg | Routen |
|---|---|---|
| 03 | Nameless Tower | Schweizerisch-Polnische Route, Eternal Flame |
| 05 | Grands Charmoz | Nordwestgrat (Allain und Schatz) |
| 05 | Aiguille des Pèlerins | Rébuffat-Terray, damit auch leichtester Weg und Abstieg |
| 05 | Grandes Jorasses | Walker-Sporn, Gervasutti-Route, linke Verschneidung |
| 05 | Grand Pilier d'Angle | Cecchinel und Nominé (Pendel beim Abseilen) |
| 10 | Aguja Guillaumet | Las Vent'uras |
| 10 | Aguja Mermoz | Filo Noroeste |
| 10 | Aguja Poincenot | Southern Cross, Rise of the Machines |
| 10 | Aguja Rafael Juárez | Piola-Anker |
| 10 | Cerro Pollone | Maracaibo, Re Puesto! |
| 10 | Cerro Torre | El Arca de los Vientos, Torre Traverse |
| 10 | Fitz Roy | Hermanos Gallego |
| 14 | Moose's Tooth | Levitation and Hail Marys |
| 14 | Mount Hunter | Moonflower Buttress |
| 150 | Cannon Cliff | Vertigo |
| 16 | Schüsselkarspitze | Südwand Fiechtl und Herzog |
| 164 | Bugaboo Spire | Midnight Route |
| 168 | Baintha Brakk | Südwestsporn 1977, Südpfeiler 2001, leichtester Weg |
| 182 | Kunyang Chhish | Polen 1971 |
| 226 | Angels Landing | Prodigal Sun |
| 30 | Piz Badile | Jumar Iscariota |
| 71 | Mallos de Riglos | Directa a la Visera |
| 75 | Early Winters Spires | Lower East Buttress |
| 77 | Grand Teton | North Face (Pendulum Pitch) |
| 77 | Mount Moran | Direct South Buttress (zwei Pendel hintereinander) |
| 78 | North Twin | House-Prezelj |
| 81 | Free Korea Peak | Mitte der Nordwand (Bessubkin) |
| 85 | Cerro Catedral | Siniestro Total |
| 94 | Bhagirathi III | Schottenroute, Stairway to Heaven |
| 94 | Thalay Sagar | Moveable Feast |
| 95 | Jannu | Solo 1989 (Česen, umstritten) |

## Prüfungen

Zehn neue Prüfungen für das Pendeln, alle grün. Kartenprüfungen für Yosemite beide ja. Ein Gesamtlauf am Ende: 629 grün, 11 rot. Davon

- **zwei Prüfungen angepasst**, weil sie die alte Linie der Nose erwartet haben (Felder einer Route dürfen an einem Pendel getrennt liegen, und die Packliste braucht zwei Fixseile weniger). Einzeln nachgeprüft, jetzt grün.
- **eine rot wegen Frage 1:** Das Spiel hält die Nose jetzt für gefährlicher und schickt Leute mit Können 6 statt 5. Mit guten Rissen stimmt sie bei der Nose wieder. Zwei andere Routen darin waren schon vorher rot.
- **acht rot, nicht von diesem Auftrag:** zwei bei den Abenteuern (Südpol, Packeis, bekannt seit FIX-W), ein fehlender Satz (`berg.zelt_freunde`), Fernglas, brüchiger Fels (das passende Wetter kommt in der Prüfung nicht vor), einzeln über die Lücke queren, Fixseile altern, und eine Textprüfung, die zwei Dateinamen aus den Etappenblättern (WM-E) für Texte hält.

## Entscheidungen des Betreuers (25.12.2026)

1. **Ja, gute Risse** auf den Feldern 49124, 49168, 49238 und 49411. In echt ist das Stück 5.9 mit Haken C1 bis C2, die eigene Recherche nennt „Riss, gute Haken“, und die Karte widerspricht ihr. Der Riss im Gelände fehlt uns nur, weil die Höhendaten ihn nicht zeigen.
2. bis 5. gelten wie eingebaut.

Die Pendel auf anderen Karten, die Grape Race und Mediterraneo stehen in `verfahren/SCHLUSSPRUEFUNG_KARTEN.md`.

## Nachtrag: gute Risse an der Nose (25.12.2026)

- **Karte:** Die Felder 49124 (vorher kaum Risse), 49168, 49238 und 49411 (vorher dünne) haben jetzt gute Risse. Sonst ist an keinem Feld etwas anders, auch Höhen und Schwierigkeit nicht.
- **Neubau:** Lage, Wert und Grund stehen in `verfahren/konfig/massiv_09.json` unter `risse`. `verfahren/bau.py` setzt sie am Ende jedes Neubaus wieder, das kleine Werkzeug dazu ist `verfahren/risse.py`. Ein ganzer Neubau ist nicht gelaufen. Das Programm in `verfahren/programm` ist nicht geändert und liest `risse` nicht.
- **Prüfungen:** Beide Kartenprüfungen ja, alle zehn Pendelprüfungen grün. Die Prüfung der genannten Routen stimmt bei der Nose wieder (Können 5, Gefahr 18 statt 38). Rot bleibt sie wegen der Japaner Direttissima und des Mittellegigrats am Eiger, die schon vor dem Auftrag PENDEL nicht stimmten.
- **Vergleich:** Nicht neu gerechnet. Die Spalten „mit guten Rissen“ oben sind mit genau diesen vier Werten gemessen.

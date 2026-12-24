# Bericht S6, Oberfläche

Stand 24.12.2026. Alle fünf Pakete sind fertig und hochgeladen. S6.4 (die Seiten hängen am Spiel) steht gleich hier, die älteren Abschnitte darunter. Alles lief unter Linux mit Chrome und dem echten Kern. Das Fenster selbst ist nur übersetzt und lief noch nie unter Windows.

## Die Pakete

| Paket | Stand | Geprüft |
|---|---|---|
| S6.0 Protokoll | fertig | Sammelt im Speicher, schreibt einmal beim Schließen. Ein echter Absturz in einem eigenen Prozess wird noch geschrieben. Wird das Spiel im Taskmanager abgeschossen, geht das Protokoll verloren |
| S6.1 Vor der Tour | fertig | Start, Ziel, Team, vier Schritte für einen neuen Kletterer, Packliste, Profil, Menü, Einstellungen |
| S6.2 Auf Tour | fertig | Expedition, Wer macht morgen was, Planung, Frage, Am Berg, Notfall, Rucksäcke, ganze Tour und Vorräte zum Nachlesen, Bericht |
| S6.3 3D-Ansicht | fertig | Alle sieben Punkte, siehe Abschnitt S6.3 |
| S6.4 Seiten am Spiel | fertig | Eine ganze Tour vom Start bis zum Bericht, siehe Abschnitt S6.4 |

Der Abschnitt zu S6.4 kommt mit dem Abschluss.

# Ältere Abschnitte (S6.0 bis S6.3)

Die Beispielwerte, von denen hier die Rede ist, gibt es seit S6.4 nicht mehr.

## Geprüft

| Prüfung | Ergebnis |
|---|---|
| Jede Seite in 1920 mal 1080 und 1280 mal 720, Englisch und Deutsch | nichts abgeschnitten, nichts übereinander |
| Vergleich mit den Vorlagen am Bildschirmfoto | gemacht, Abweichungen stehen unten |
| 20.000 zufällige Klicks über alle Seiten | kein Abbruch, jede Seite erreichbar, keine Datei gelesen oder geschrieben |
| Speichern und Laden, beim neuen Kletterer und mitten auf beiden Touren | gleiche Seite, gleiche Werte |
| Nichts aus dem Internet | bestätigt |
| Gesamtlauf aller Prüfungen und Proben nach S6.3, mit dem neuesten Stand der anderen Chats | 406 Prüfungen und alle Proben grün |

## Zeiten

| Was | Gemessen | Grenze |
|---|---|---|
| Seitenwechsel auf Tour, 99 gemessen | Mitte 0,06 s, längster 0,197 s (Am Berg) | 0,2 s |
| Seitenwechsel vor der Tour | Mitte 0,04 s, längster 0,16 s | 0,2 s |
| Kopf zeichnen | hier 6 bis 14 s, **über der Grenze** | 0,5 s |
| Gesamtlauf | 5 min 16 s | 20 min |

- **Köpfe.** Dieser Rechner hat keine Grafikkarte, deshalb sagt die Zeit nichts über einen normalen PC. Ob 0,5 s eingehalten werden, zeigt erst der Lauf unter Windows. Das Protokoll schreibt jede Zeit mit. Allein der Teil ohne Grafikkarte brauchte hier meist 0,3 bis 0,9 s, die Grenze kann also auch auf einem normalen PC knapp werden. Ein gezeichneter Kopf wird behalten.
- **Am Berg.** Der längste Wechsel liegt nur knapp unter der Grenze.

## Abweichungen von den Vorlagen

| Seite | Abweichung | Grund |
|---|---|---|
| Alle | Zeichen fürs Menü auf jeder Seite, auch wo die Vorlage keins hat | so in der Vorlage vom Menü |
| Expedition, Planung, Am Berg | World, Climbers und Geld fehlen | gibt es im Prototyp nicht (P323) |
| Planung | Genehmigung, Anreise, Träger, Geld, Urlaub und Kosten fehlen, rechts stehen die Termine | ebenso |
| Expedition | Everest statt Noshaq | der Noshaq ist nicht im Prototyp |
| Expedition an einer Wand | Seite ohne Vorlage, El Capitan von der Seite mit Camp 4 und den Schlafplätzen | im Konzept steht die Seite für jede Tour über einen Tag |
| Everest | gezeichneter Berg als Standbild | Karte fehlt noch |
| Team | Seite für weitere Teams (P328) selbst gestaltet | keine Vorlage |
| Packliste | zu schwerer Rucksack mit Zeichen und Wort | nie nur Farbe |
| Bericht | Haken beim Ausgang | nie nur Farbe |

## Annahmen (im Spiel so eingebaut)

- Laden ist grau, solange es keinen Spielstand gibt.
- Beenden speichert nur, wenn eine Tour läuft.
- Im Profil öffnet „Edit“ dieselben vier Schritte wie beim neuen Kletterer, aber nur vor der Tour.
- Ein Rucksack gilt im Beispiel ab 18 kg als zu schwer. Die echte Grenze hängt an der Kraft und steht im Konzept.
- Solange die eigene Seilschaft am Berg ist, lässt sich auf der Seite Expedition keine Zeit vorspulen. Es geht mit der Szene weiter.
- Wer eine Frage mit dem Kreuz schließt, hat nichts geantwortet.

## Fragen mit Vorschlag

1. **Wie viele Spielstände?** Heute gibt es einen, Speichern überschreibt ihn. Vorschlag: im Prototyp bei einem bleiben.
2. **Gesichter zur Auswahl.** Die Liste `daten/gesichter_auswahl.json` wurde ausgesucht, bevor sich der Würfel für die Gesichter geändert hat. Zu denselben Nummern gehören jetzt andere Gesichter. Vorschlag: die Auswahl einmal neu machen.
3. **Deutschland.** Die Kletterer aus S2 kommen aus „Germany“, die Vorlage nennt „West Germany“. Vorschlag: bis 1990 „West Germany“ und „East Germany“ zeigen.

## S6.3, 3D-Ansicht im Spiel

| Punkt | Was jetzt geht |
|---|---|
| 1 Einhängen | Berg in 3D beim Aussuchen der Route, beim Ziehen einer Linie, auf Am Berg und im Bericht. Ein Programm (`ansicht/berg.js`) für das Spiel und die eigenständige Seite, im Spiel spricht es über die Brücke |
| 2 Werte vom Kern | Farben, Klick und Schilder kommen vom Kern, mit dem, was der eigene Kletterer weiß. Unsicheres ist blass, nie Gesehenes grau. Häufigkeit nur in Worten |
| 3 Bauliste | Eigener Punkt mit Weg, Kamera geht mit, Nebel, Nacht mit Lampe, andere Leute, verirrt mit Fragezeichen und Irrweg, Neuschnee, Sonne rund um die Uhr, Lager, Seile, Spuren |
| 4 Linie ziehen | Linke Taste zieht, rechte dreht, auch in der Wand von vorn. Zurücknehmen, löschen, fertig machen lassen, merken, bis zu drei Vorschläge, Umwege per Klick auf ein Warndreieck, „3 fields never seen“ |
| 5 Wert der Tour | Beim Planen als Schätzung, im Bericht mit dem, was wirklich geklettert wurde |
| 6 Tempo | siehe unten |
| 7 Fotos | Beide Größen, Englisch und Deutsch, El Capitan und Eiger, in `spiel/fotos/` |

Muster für Spalten und Wechten zeichnet der Kartenbau am Everest. Die Ansicht liest an den Karten nichts anders als vorher, an `FORMAT.md` war nichts zu ändern.

### Tempo

Gemessen auf einem Rechner mit zwei Kernen und ohne Grafikkarte. Das Malen des Bergs macht hier der Prozessor, auf einem normalen PC macht es die Grafikkarte. Deshalb stehen beide Zeiten da. Mit echter Grafikkarte und unter Windows ist nichts gemessen, das Protokoll schreibt die Zeit bei jeder Gegend mit.

| Was | ohne das Malen | mit Malen durch den Prozessor | Grenze |
|---|---|---|---|
| Yosemite betreten | 2,6 s | 5,7 s | 5 s |
| Eiger betreten | 4,7 s | 11,4 s, **über der Grenze** | 5 s |
| Eiger als allererste Gegend nach dem Start | 8,3 s, **über der Grenze** | nicht gemessen | 5 s |
| Klick auf ein Feld am Eiger (nur Kern) | Mitte 0,06 s, längster 0,15 s | | 0,2 s |
| Seitenwechsel auf Tour, 99 gemessen | Mitte 0,03 s, längster in sieben Läufen 0,10 bis 0,14 s, in einem achten 0,206 s (Am Berg, **knapp über der Grenze**) | längster 0,4 bis 1,3 s, **über der Grenze** | 0,2 s |

Ob das Drehen flüssig ist, lässt sich ohne Grafikkarte nicht sagen. Gespart wird mit gröberen Stufen in der Ferne, und gezeichnet wird nur, wenn sich etwas bewegt. Der nackte Berg steht schon da, während der Kern noch rechnet.

### Annahmen in S6.3 (so eingebaut)

- Eine Linie ist oben, wenn sie am Gipfel oder am Ende einer bekannten Route ankommt oder in flachem Gelände dicht daneben. Erst dann lässt sie sich planen.
- Vorschläge gehen durch die Wand der gewählten Route, vom Fuß bis oben. Sonst schlägt der Kletterer am El Capitan den Wanderweg von hinten vor.
- Die Worte für Häufigkeit sind none seen, rarely, now and then und often. Ist er unsicher, steht possible davor.
- Seile und Spuren anderer sieht man auf der eigenen Karte nur dort, wo man selbst war oder direkt daneben.
- Am Berg zeigt ein Klick nur Felder, die zur eigenen Linie gehören (P303).
- Neuschnee ab 25 cm ist ganz weiß, darunter schimmert der Boden durch.
- Eigene Linien heißen nach ihrer Höhe, zum Beispiel Your line, 701 m.

### Fragen zu S6.3 mit Vorschlag

1. **Was weiß die Figur über einen Berg, bevor sie dort war?** Im Prototyp kennt sie die Bilder, die es in dem Jahr zu kaufen gab, und das Wissen daraus gilt als unsicher. Vorschlag: so lassen.
2. **Routennamen am Eiger auf Englisch.** Einige stehen in der Karte nur auf Deutsch, zum Beispiel Südgrat. Vorschlag: die Kartenchats tragen den englischen Namen dazu ein.
3. **Erstbegeher.** Neben einer Route steht nur das Jahr, keine Namen von echten Menschen. Vorschlag: so lassen.
4. **Everest.** Solange die Karte fehlt, bleibt dort das Standbild, und die Knöpfe für 3D und eigene Linien fehlen. Vorschlag: so lassen, mit der Karte geht es von selbst.

## Offen

- `spiel/start.bat` einmal unter Windows laufen lassen und `spiel/windows_lauf.txt` zurückgeben.
- S5.1 gibt der 3D-Ansicht den echten Ort, die Zeit und die Leute am Berg (heute `Beispiel/BeispielBerg.cs`).

Fotos liegen in `spiel/fotos/`, je Seite eins, die anderen Größen und Sprachen in `spiel/fotos/pruefung/`. Was die Beispieltour nicht zeigt (Nebel, andere Leute, verirrt, Neuschnee, Abend), heißt `bauliste_*.jpg`. Dafür bekam die Ansicht von Hand gemachte Angaben.

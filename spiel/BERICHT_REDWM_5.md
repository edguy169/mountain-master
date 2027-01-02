# Bericht REDWM, Prüfer 5 (Verstand), Zwischenstand 02.01.2027

Stand: Zweig redwm, Spielstand 307b44a2. Am Spiel nichts geändert. Werkzeug: `spiel/redwm/p5/pruef/` (Befehle `leben`, `abstieg`, `wetter`, `jahre`).

## In einfachen Worten (vorläufig)

- An 68 Bergen bietet das Spiel reine Abstiegswege zum Hochklettern an, zum Teil als ersten Vorschlag.
- An der Eiger Nordwand sterben Waghalsige seltener als gewöhnliche Kletterer. Am Everest kommen sie sogar seltener oben an.
- Der K2 ist im Winter viel ruhiger als der Everest (Verdacht, Wetterdaten).
- Bekannte Kletterer werden ohne eine einzige Tour sehr reich.
- Auf einer Tour kann dieselbe Figur fünfmal gerettet werden und zahlt jedes Mal 10.000, auch wenn sie sich vorher selbst erholt.
- Wer nur noch Teilzeit arbeitet und ins Minus gerät, sucht sich nie wieder eine volle Stelle.

Die Funde mit allen Angaben folgen. Noch offen: Lebensläufe lesen, Zeiträume, weitere Daten.

## Vorläufig: zwei weitere Funde (Einzelheiten folgen)

**Rettungsrechnungen** (Art 12). Saat 14: `pruef leben --ab 14 --zahl 1 --bis 1964 --spur 1017` zeigt am 21.08.1963 Konto 370 -> -43.349 (Lohn 375 im Monat). Matterhorn, fünf Einsätze 16. bis 21.08., je 10.000. Drei davon endeten nach 2,0 Stunden damit, dass die Figur "besser" war (Erholt in BergtourNotfall.cs), ohne dass jemand kam. In 26 Rechnungen bis 1968 waren 5 von dieser Art. Konzept Zeile 9872: "Auch ein vergeblicher Einsatz kostet", deshalb auch eine Frage an den Autor.

**Teilzeit und Schulden** (Art 12). Saat 14, Person 38 (John Gale): Lehrer (1.080) wechselt am 16.02.1963 in Teilzeit mit 5 Tagen (180), zwei Kinder, Konto -32.653 im Jahr 1976, nie ein Wechsel zurück. Ursache im Code: GeldJahresfrage.cs Rat wechselt bei Lebensinhalt nur zu Berufen mit mehr freien Tagen, gelernte Berufe zählen nicht. Konzept verlangt "solange das Leben bezahlt ist".

**Dieselbe Tour immer wieder** (Art 12). Saat 3, `pruef leben --ab 3 --zahl 1 --bis 1967`: 181 mal 5 oder mehr Fahrten derselben Person an dieselbe Route binnen 90 Tagen (bis 1976: 546). Beispiele: 23 mal Great White Throne in drei Monaten, nie oben, Umkehr immer bei 1.805 m. 22 mal Mount Whitney Mountaineer's Route (leichter Normalweg), nie oben, Umkehr bei 3.920 m. 24 mal der Boulder La Marie Rose in zwei Monaten, 21 mal geschafft und trotzdem weiter (73 Jahre alt). Ursache offen, eine Regel für Wiederholungen ganzer Fahrten habe ich im Konzept nicht gefunden. Vorschlag: nach Fehlschlägen an derselben Stelle und nach Erfolg eine Pause für dieses Ziel.

**"0 m"** (Art 27, 10). 65 Ziele in daten/massivliste.json haben keine Höhe (Teufelsturm, Meteora Towers, Flatirons und andere). Nachgestellt über die Brücke (`!karriere heim`, Planung, Suche "Teufelsturm"): die Zeile heißt "0 m, Sächsische Schweiz". Dieselbe Formatierung in WeltSeite.cs 54 und 71. Gerechnet wird an diesen Stellen mit 0 m (Bergverzeichnis.cs, `?? 0`).

**Landweg nach Südamerika und Alaska** (Art 27, C). `pruef reise --von Denver --ziele "Fitz Roy,Denali"`: die billigste bezahlte Art ist 1963 die Bahn (1.110 M und 16 Tage bis Patagonien, 413 M und 6 Tage zum Denali). `pruef reise --alle ja` (85 Wohnorte, 71.485 Paare): 786 Verbindungen mit der Bahn zwischen Nord- und Südamerika, 230 nach Alaska. Beides gibt es nicht (Lücke von Darién, keine Bahn nach Alaska). Dem Spieler wird die Art nicht genannt, aber Preis und Reisetage stammen daraus, und der Flug kostet fast doppelt so viel. Vorschlag: zwischen diesen Landmassen nur Schiff und Flug, Alaska wie eine eigene Landmasse mit Fähre.

**Waghalsig am Everest** (Art 30, B). `pruef jahre --art --nur everest --arten waghalsig,gewoehnlich,vorsichtig --zahl 400 --ab 100000`: waghalsige Teams bringen 17,3 % der Leute oben hin und verlieren 0,56 % (99 von 17.580), gewöhnliche 21,8 % und 0,71 % (125), vorsichtige 22,6 % und 0,70 % (123). `tafel --nur everest --zahl 500` zeigt dasselbe (Teams oben 36 gegen 47 %, Tote 0,71 gegen 0,87). Erwartet: Wagemut mehr Gipfel und mehr Tote. Ursache offen. In `tafel` kehren Waghalsige öfter wegen Wetter um (55 gegen 41 %). Siehe auch den Eiger (dort mehr Gipfel, weniger Tote). Wo noch: Matterhorn und Nose zeigten bei 12.000 Touren nichts Deutliches. Vorschlag: messen, an welcher Stelle der Wagemut die Entscheidung zu warten oder umzukehren ändert.

**Matterhorn, die schweren Grate als Massenziel** (Art 12, B). `pruef leben --ab 3 --zahl 1 --bis 1966 --berg Matterhorn` (Liste in berg_3.txt): 182 Fahrten anderer Kletterer, 9 Gipfel. Furggengrat 59 Fahrten (4 oben), Zmuttgrat 56 (1), Nordwand 40 (4), Hörnligrat 24 (0). Bei 43 der 59 Fahrten zum Furggengrat und 48 der 56 zum Zmuttgrat hatte der Beste Fels 5 oder weniger. 86 der 182 Fahrten kamen nie vom Boden weg. Andere Saaten zeigen dieselbe Reihenfolge (Hörnli oben 2 von 61, 2 von 33, 6 von 141 Personentouren). Wahrscheinliche Ursache (Werte gemessen, Wirkung aus dem Code gelesen): beim Aussuchen gilt Hörnli als Fels 3 Eis 2, Zmutt 4/2, Furggen 5/2 (`pruef fern --werte ja`), und passt_nach_luft gibt "einen Punkt über dem Können" das höchste Gewicht. Für jemanden mit Fels 4 gewinnt damit der Furggengrat gegen den Normalweg. Wo noch: nur Matterhorn gezählt. Vorschlag: Bewertungen am Berg prüfen und bei ähnlicher Passung den bekannten Normalweg vorziehen.

**Geprüft ohne Fund** (Art 30). Dieselben Leute mit voller Ausrüstung, auf der Karte und auf dem Blatt (`pruef nahfern`): mehr Können bringt mehr Gipfel (Mont Blanc Goûter 5/6/7: Karte 38/59/60, Blatt 42/59/71 von 100; Hörnli 5/6: Karte 22/30, Blatt 26/58). Everest `tafel` Können 4/6/8/10: mehr Gipfel bei mehr Können.

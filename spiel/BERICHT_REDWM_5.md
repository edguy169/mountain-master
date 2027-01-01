# Bericht REDWM, Prüfer 5 (Verstand), Zwischenstand 02.01.2027

Stand: Zweig redwm, Spielstand 307b44a2. Am Spiel nichts geändert. Werkzeug: `spiel/redwm/p5/pruef/` (Befehle `leben`, `abstieg`, `wetter`, `jahre`).

## In einfachen Worten (vorläufig)

- An 68 Bergen bietet das Spiel reine Abstiegswege zum Hochklettern an, zum Teil als ersten Vorschlag.
- An der Eiger Nordwand sterben Waghalsige seltener als gewöhnliche Kletterer und kommen öfter hinauf.
- Der K2 ist im Winter viel ruhiger als der Everest (Verdacht, Wetterdaten).
- Bekannte Kletterer werden ohne eine einzige Tour sehr reich.
- Auf einer Tour kann dieselbe Figur fünfmal gerettet werden und zahlt jedes Mal 10.000, auch wenn sie sich vorher selbst erholt.
- Wer nur noch Teilzeit arbeitet und ins Minus gerät, sucht sich nie wieder eine volle Stelle.

Die Funde mit allen Angaben folgen. Noch offen: Lebensläufe lesen, Zeiträume, weitere Daten.

## Vorläufig: zwei weitere Funde (Einzelheiten folgen)

**Rettungsrechnungen** (Art 12). Saat 14: `pruef leben --ab 14 --zahl 1 --bis 1964 --spur 1017` zeigt am 21.08.1963 Konto 370 -> -43.349 (Lohn 375 im Monat). Matterhorn, fünf Einsätze 16. bis 21.08., je 10.000. Drei davon endeten nach 2,0 Stunden damit, dass die Figur "besser" war (Erholt in BergtourNotfall.cs), ohne dass jemand kam. In 26 Rechnungen bis 1968 waren 5 von dieser Art. Konzept Zeile 9872: "Auch ein vergeblicher Einsatz kostet", deshalb auch eine Frage an den Autor.

**Teilzeit und Schulden** (Art 12). Saat 14, Person 38 (John Gale): Lehrer (1.080) wechselt am 16.02.1963 in Teilzeit mit 5 Tagen (180), zwei Kinder, Konto -32.653 im Jahr 1976, nie ein Wechsel zurück. Ursache im Code: GeldJahresfrage.cs Rat wechselt bei Lebensinhalt nur zu Berufen mit mehr freien Tagen, gelernte Berufe zählen nicht. Konzept verlangt "solange das Leben bezahlt ist".

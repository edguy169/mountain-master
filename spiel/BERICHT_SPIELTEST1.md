# Bericht SPIELTEST-1, 26.12.2026

Alle sieben Punkte sind gebaut. Die Bilder liegen in `spiel/fotos/`.

| Punkt | Wo der Spieler es sieht | Bild |
|---|---|---|
| 2 Was heute zu tun ist, und warum | Seite Expedition, unter „What now?“ steht unter jeder Aufgabe der Grund mit Zahlen (Kilo Material, Tage Essen, Traglasten). Ist nichts zu tun, steht dort warum und bis wann ungefähr. Unten rechts bei „Plan“ steht der ganze Ablauf und wo man ist | `spieltest_wand.jpg`, `spieltest_tag1.jpg` |
| 3 Packliste | Oben steht, wer für welche Route gepackt hat. Zeigt man auf ein Teil, steht dort, wofür es hier gut ist. Fehlt etwas Nötiges, kommt ein Kasten mit dem Grund. Rechts unten steht, was für jedes Lager bereitliegt | `spieltest_packliste.jpg`, `spieltest_packliste_fehlt.jpg` |
| 1 Bild für große Wände | Seite Expedition: die Wand von vorn, mit der Linie, den Bändern beim Namen, Fixseilen, Lagern und allen Leuten. Lager heißen in der Wand wie ihr Band, zum Beispiel Dolt Tower | `spieltest_wand.jpg` |
| 5 Route am Ausgangspunkt wechseln | Knopf „Change the route“ unter „What now?“ und auf der Seite Planning. Danach wird für die neue Route gepackt | `spieltest_start.jpg`, `spieltest_planung.jpg` |
| 4 Ohne Route anfangen | Seite Wo und wann, bei Route die Wahl „Look at it first“. Nach dem Team steht man am Ausgangspunkt und sieht den Berg ohne Linie | `spieltest_erst_ansehen.jpg`, `spieltest_ohne_route.jpg`, `spieltest_route_waehlen.jpg` |
| 6 The Nose frei | Seite Wo und wann: Bei „Free climbing“ steht, dass man an den Pendeln außen herum klettert und wie schwer das wird. Geht es nicht, steht dort, dass die Route nicht frei geht | `spieltest_route.jpg` |
| 7 3D-Karte beim Laden | In der 3D-Ansicht stehen der Anteil und die Linie der Route. Nach 20 Sekunden steht dort, woran es liegt, und wenn eine Datei fehlt, welche | `spieltest_karte_laedt.jpg`, `spieltest_karte_fehlt.jpg` |

## Der Spielstand des Auftraggebers, nachgespielt

Gespielt wurde immer mit dem ersten Knopf unter „What now?“, so wie jemand, der nichts weiter weiß.

| Tour | Ergebnis |
|---|---|
| The Nose, November 1968, allein, On our own, frei, Fels 4 | Schon am ersten Tag steht da, dass hier jemand mit Fels 8 vorsteigen muss und er nur 4 hat. Knöpfe: Route wechseln oder abbrechen. Vorher stand 90 Tage lang nichts da |
| Dieselbe Tour, Fels 6 und 7 | Das Spiel sagt, dass es frei nicht reicht, und bietet an, Haken zu nehmen. Damit war er in allen zwölf Touren nach 17 bis 27 Tagen oben |
| Dieselbe Tour, Fels 8 | Die Seile zum ersten Lager gehen frei, weiter oben braucht es auch hier Haken. In fünf von sechs Touren oben, einmal abgestürzt |
| Dieselbe Tour zu zweit, Fels 7 und 8 | In elf von zwölf Touren nach 12 bis 27 Tagen oben, einmal abgestürzt |
| Everest, Südsattel, April 1975, 6 Leute und Hochträger | Läuft bis zum Bericht, jeden Tag steht da, was dran ist. Der Gipfel klappte nicht, die Zeit war um |

## Was dabei noch kaputt war und jetzt geht

- Wer mit Lagern selbst ging, nahm nie Essen aus dem Lager mit. Nach drei Tagen riet die Figur deshalb von allem ab, weil das Essen nicht reicht.
- In der Wand ging es mitten in der Nacht los, und die Figur riet davon ab. Jetzt wartet sie, bis es hell ist.
- Allein oder zu zweit konnte es stehen bleiben, weil noch ein kleiner Rest fehlte, für den niemand mehr losging.
- War der Weg zum nächsten Halt zu weit, blieb das Gipfelteam für immer im Basislager. Jetzt schläft es im Lager dazwischen.
- Mit einem starken Kletterer plante der Leiter an der Nose nur ein Lager und danach 28 Stunden am Stück. Jetzt kommt ein Lager mehr dazu.

## Fragen, mein Vorschlag ist jeweils eingebaut

1. **Wer darf in der Wand die Seile legen?** Bisher zählte nur freies Klettern. Vorschlag: Ist „Free climbing“ aus, zählt das Können mit Haken (55 % Fels, 30 % Risikoeinschätzung, 15 % Ausdauer). Wo es kaum Risse gibt, setzen sie Bohrhaken. Das gilt nur für das Team des Spielers.
2. **Haken nehmen, obwohl man frei gepackt hat?** Vorschlag: Ja, im Basislager liegen genug. Die Tour ist dann nicht mehr frei.
3. **Losgehen ohne gutes Wetter?** Vorschlag: Der Knopf „Start anyway“ steht da, solange man nur noch auf das Wetter wartet.
4. **Wann ist es eine große Wand?** Vorschlag: mehr als 250 Höhenmeter, davon mindestens 60 % steiler als 60 Grad.
5. **Wie weit darf die Umgehung eines Pendels weg sein?** Vorschlag: bis 130 m und höchstens Wert 9. Zuerst zählt eine Route der Karte, die auf dieselbe Linie trifft, sonst ein kletterbares Stück daneben. Die freie Nose von G1 steht seit heute in der Karte, ab 1993 nimmt das Spiel sie. Vorher geht es über Nachbarstücke der Karte, schwerste Stelle 8.
6. **Route im Basislager wechseln, solange nichts am Berg steht.** Vorschlag: Der Plan fängt neu an, auch die Zählung der Tage. Steht schon ein Lager, wird umgebaut, und Lager auf der neuen Linie bleiben.

## Geprüft

- `durchklicken`, `spielstand` und `halten` sind grün, ebenso die neuen Proben zu diesem Auftrag (`probe_spieltest.py`), auch auf Deutsch im kleinen Fenster.
- Neu sind sieben Prüfungen in `kern.tests/Seiten/Spieltest.cs`: Sie spielen die Tour des Auftraggebers, dieselbe zu zweit und den Everest bis zum Bericht und verlangen, dass unter „What now?“ immer ein Grund steht.
- Einmal alles, der letzte Teil danach einzeln, weil der Rechner hier zu wenig Speicher hatte. Rot sind zwei Prüfungen, und beide sind es auch ohne diese Änderungen: „Eine gesperrte Liste der Gegenden wird gemeldet“ und „Tausende zufällige Klicks“. Die zweite klickt zufällig herum und kommt dabei nicht immer auf jede Seite.
- Nachgeholt am späten Abend: Die Prüfungen der Leutewelt und der Szenen, die beim Gesamtlauf fehlten, sind auf dem neuesten Stand grün.
- In der Probe `berg3d_klicken` sind drei Punkte rot, auch das war vorher schon so (Linie mit der Maus ziehen, Umwege, Wand von vorn).
- Die Prüfung, die in Yosemite die Routen zählt, kennt jetzt die neue freie Nose (125 statt 124).

## Abnahme (Betreuer, 26.12.2026)

Angenommen, alle sechs Fragen wie vorgeschlagen. Die sieben neuen Prüfungen sind auch hier grün. Das ganze Paket (Vorabversion 4) wurde in einen leeren Ordner entpackt und von dort unter Linux geprüft: Startbildschirm ohne Meldung, alle Karten vollständig, `durchklicken`, `ohne_route`, `karte_laedt` und `spieltest` grün.

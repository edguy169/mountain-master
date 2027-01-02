# Bericht EICHEN-P (Chat S4c, 02.01.2027)

Jeder entscheidet jetzt für sich, ob er mit oder ohne Flasche geht, und vor jeder Tour wird geprüft, ob das Schlafzeug für die Nächte reicht. Alles gilt für alle Kletterer gleich, auch für ferne Touren. Alte Spielstände laden weiter.

## Die fünf Punkte

| Punkt | Ergebnis |
|---|---|
| 1 Jeder für sich | Fertig. Jeder nimmt eine Flasche oder nicht, auch du. Der Leiter plant Flaschen und Lasten nur für die, die welche nehmen. Er kann es ausreden oder verbieten. Dich überredet keiner, verbieten kann er es dir |
| 2 Seilschaften und Notfall | Fertig. Ab zwei mit und zwei ohne gehen sie am Gipfeltag in getrennten Seilschaften. In der Prüfung waren 30 von 32 Seilschaften oben unvermischt. Im Notfall gibt es eine Flasche, wenn oben eine da ist |
| 3 Ab wann ohne | Fertig. Dieselbe Stelle entscheidet beim Planen und in der Expedition. Mit 8 gehen am Everest nur Waghalsige, die meisten erst mit 9, Vorsichtige noch später. Die Untergrenze kam schon von S4e. Den Ruhm und den Rekord ohne Flasche bekommt nur, wer selbst ohne ging |
| 4 Schlafzeug | Fertig. Reicht es nicht, kommt ein Zelt mit. Reicht auch das nicht, warnt dich deine Figur beim Packen und vor dem Losgehen, und die anderen überlegen sich, ob sie gehen |
| 5 Nummern 64, 66, 85 | Das meiste hatte S4e behoben. Zwei Reste kamen dazu, siehe unten |

**Was du im Spiel siehst:** Auf der Packliste hat jeder eine Zeile „mit Flasche“ oder „ohne“. Deine eigene kannst du ändern. Leitest du, kannst du jemandem, der ohne will, eine Flasche geben. Jemanden ohne losschicken, der eine will, geht nicht.

## Cassin zu zweit, 1978

Gemessen mit 300 Touren.

| | Vorher | Nachher |
|---|---|---|
| Tote von 100 | 36 | 8 |
| Oben von 100 | 28 | 43 |
| Gehen los | 100 % | 77 % |

Wer nicht losgeht, tut es wegen der Kälte. Nose, Walkerpfeiler, Eiger-Nordwand, Mittellegigrat und Badile sind mit je 60 Touren genau gleich geblieben, dort sind die Nächte warm genug.

## Dabei gefunden und behoben

1. **Gipfeltag selbst gegangen:** Wer ihn Schritt für Schritt spielte, bekam nie eine Flasche aus dem Lager, auch wenn welche für ihn dalagen.
2. **Packseite (Rest von 66 und 85):** Nach dem Umstellen der Flaschen zeigte sie noch den alten Plan.
3. **World Mode (Rest von 66):** Beim Packen standen andere Lager da als danach am Berg, in der Prüfung sieben statt acht. Gepackt wurde mit anderen Hochträgern, und alle galten als frisch und ausgeruht.
4. **Wetterbericht im Text:** Sätze mit Radio kommen im Englischen nur noch, wenn sie einen Bericht gehört haben (Hinweis von 5G).

## Fragen

| Nr. | Frage | Vorschlag, schon so eingebaut |
|---|---|---|
| 1 | Wer verbietet jemandem, ohne Flasche zu gehen? | Nur Leiter, die kontrollierend, verantwortungsbewusst oder vorsichtig sind. Die anderen reden es höchstens aus |
| 2 | Auf langen Touren ohne Lager gab es bisher nie ein Zelt. Soll es eines geben? | Ja, aber nur, wenn die Nächte sonst zu kalt sind. Ein Zelt für zwei, 4 kg je Person wie überall |
| 3 | Mit welchem Wetter rechnen sie beim Packen? | Mit gutem. Dauert die Tour länger, als man das Wetter voraus kennt, mit einer Sturmnacht dazu |
| 4 | Was kostet das Zelt im World Mode? | Noch nichts, **nicht eingebaut**. Vorschlag: der Preis, den ein Schlafplatz im Lager schon hat (125 M im Jahr 1963) |

Alle Annahmen stehen in `ZAHLEN_OFFEN.md`.

## Prüfungen

Neu sind `Flaschen15Tests`, `FlaschenWelt15Tests`, `Packen15Tests` und `Schlafzeug15Tests`, dazu ein Vergleich in `KarriereWegTests`. Dass sie vorher rot waren, ist gezeigt für die Packseite, die eigene Wahl auf der Packliste, den selbst gegangenen Gipfeltag, den World Mode und das Zelt. Die übrigen Prüfungen zu gemischten Teams lassen sich mit dem alten Programm nicht ausführen, weil es dort gar keine gemischten Teams gab.

**Abschluss:** rund 300 betroffene Prüfungen grün, in zwei Läufen von je höchstens 19 Minuten. Ein eigener Gesamtlauf über alles war nicht nötig.

Diese sind rot und gehören nicht zu diesem Auftrag:

| Prüfung | Was ist |
|---|---|
| `PlanungTests.Fahrten_haben_eine_Route…` | Seit dem Zusammenführen rot, auch ohne meinen letzten Stand. Liegt bei S6, steht in der Brücke |
| `TextwerteTests.Jeder_Text_benutzt_nur…`, `AbenteuertexteTests.In_jeder_Gegend…`, `Fix14TexteTests.F34_F35_F45…` | Kommen von den neuen Sätzen, liegen bei TEXTE, stehen in der Brücke |
| `BasislagerTests.Ein_kleineres_Ziel`, `SpielstandSeitenTests.Zufaellige_Klicks…` | Waren schon vorher rot |

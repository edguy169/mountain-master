# Auftrag Eichen, die Berge (EICHEN-B)

Stand 25.12.2026, vom Auftraggeber gewünscht. Der Code am Berg ist fertig (FIX-8). Jetzt werden die Zahlen so eingestellt, dass an den Bergen etwa so viel gelingt und passiert wie in Wirklichkeit. **Weg des Auftraggebers:** zuerst zerlegen, wo das Problem liegt, dann ausprobieren, was es löst. Alle 320 Berge sind zum Testen da.

## Lesen, mehr nicht

`spiel/EICHEN_ECHTE_ZAHLEN_v1.md` (alle echten Zahlen und der Weg), `spiel/EICHEN.md` (was bisher auffiel), der zweite Teil von `spiel/BERICHT_EICHEN_EVEREST.md`. Im Konzept nur die P-Nummern, an deren Zahlen du drehst. Keine eigene Suche im Netz.

## Grenzen

- Nur dieser Chat ändert Regeln und Zahlen am Berg. Daneben laufen die Themen des World Mode, ihre Ordner (`kern/Karriere/` außer `Fern/`) und `kern/Seiten` sind tabu.
- Gedreht wird an Zahlen in `daten/`. Eine Regel wird nur geändert, wenn eine Zahl nachweislich nicht reicht, mit Begründung im Bericht. Danach prüfen, ob nahe und ferne Touren noch gleich ausgehen (Befehl `fern`, höchstens 5 % Unterschied).
- Eine Zahl gilt für alle Berge. Kein Berg und keine Route bekommt eine eigene Ausnahme. Karten und Etappenblätter bleiben, wie sie sind. Ist eine Karte schuld (falsches Feld, falscher Wert), kommt sie auf eine Liste im Bericht.

## Teil 1, zerlegen

1. **Messwerkzeug.** Ein Befehl in `kern.tests`, der über die Etappenblätter viele Touren auf vielen Bergen rechnet und je Tour genau eine Ursache nennt: gar nicht losgegangen, Wetter, umgekehrt aus Vorsicht, Kraft, Können, Zeit, Höhe, Kälte, Absturz, Steinschlag, Eis, Lawine, Spalte. Für Tote dasselbe, dazu ob hinauf oder hinunter und auf welchem Stück. Vorhandenes benutzen (`fern`, `umkehr`, `everest`).
2. **Gemischte Teams.** Zu jedem Berg eine Mischung, wie sie dort wirklich unterwegs ist, vom schwachen bis zum starken, je Jahr der echten Zahlen. Geschätzt, mit einem Satz Begründung.
3. **Messung vorher.** Die Berge zum Einstellen und zur Gegenprobe, dazu rund 40 weitere quer durch alle Höhen, Schwierigkeiten und Erdteile. Genug Touren, dass auch seltene Tode kein Zufall sind (bei 0,2 % mindestens 20.000 Leute).
4. **Diagnose.** Je Abweichung die Ursache und an welcher Zahl sie hängt. Ergebnis ist eine Tabelle: Problem, Ursache, betroffene Berge, was es lösen könnte.

## Teil 2, einstellen

Reihenfolge: Tempo und Kraft, dann Stürze, dann Steinschlag, Eis, Lawinen und Kälte, dann Losgehen und Umkehren, dann Rettung. **Immer nur eine Sache ändern**, danach alle Einstellberge neu messen. Hilft etwas an einem Berg und schadet an einem anderen, war es die falsche Zahl.

| Zum Einstellen | Ziel |
|---|---|
| Everest, große Expeditionen der 1960er und 1970er | 1,5 bis 3,0 % der Mitglieder sterben, vor allem Absturz und Lawine. Gipfel wie in EICHEN-E, mit 12 und 20 Leuten rund die Hälfte |
| Denali, Westbuttress | rund 52 % oben, rund 0,3 % Tote, die meisten beim Abstieg |
| Matterhorn, Hörnligrat | rund die Hälfte oben, rund 0,2 % Tote je Besteigung, meist Absturz |
| Eiger-Westflanke und Mittellegigrat | wie das Matterhorn. Können 4 darf an der Westflanke nicht bei 1,6 % der Touren jemanden verlieren |
| Eiger-Nordwand 1963 bis 1966 | Können 6 kommt manchmal hinauf, 7 öfter, 8 meistens (geschätzt, es gibt keine Zahl der Versuche). Tote durch Steine wie im Konzept, 2,4 bis 4,2 % |
| The Nose, heutige Seilschaften | 50 bis 60 % oben, 4 bis 5 Tage, sehr wenige Tote |
| Mont Blanc über den Goûter | rund 0,02 % Tote je Weg durch das Couloir, durch Steine und Absturz |

Gut genug ist es, wenn Gipfel höchstens 10 Punkte daneben liegen, Tote höchstens das Anderthalbfache oder zwei Drittel der echten Zahl sind und die häufigste Ursache stimmt.

**Gegenprobe, daran wird nie gedreht:** Annapurna, Manaslu, Dhaulagiri, Cho Oyu, Rainier, Mount Cook, Kilimandscharo. Liegen sie weit daneben, stimmt eine Regel noch nicht, dann zurück zur Diagnose.

**Danach** die übrigen Punkte aus `spiel/EICHEN.md`, die noch offen sind, soweit sie den Berg betreffen (B1 bis B3, A7, T3, T4, T7, T10, N1, L3, W4), dazu der Sprung der Gefahr an der Japaner-Direttissima (35 auf 55 bei 1 % Sturzrisiko). Abenteuer (U3, U4, U7, U8) nur messen, ob sich etwas verschlechtert hat.

## Fertig heißt

- Bericht `spiel/BERICHT_EICHEN.md`: vorher und nachher je Berg, jede geänderte Zahl mit altem und neuem Wert und dem Grund, Fragen mit Vorschlag. In einfachen Worten.
- Welche Zahlen im Konzept nachzuziehen sind, als Liste. Das Konzept selbst ändert der Betreuer.
- `spiel/EICHEN.md` aufgeräumt, Erledigtes nach unten.
- Prüfungen, die alte Zahlen erwarten, angepasst. Höchstens ein Gesamtlauf ganz am Ende.
- Nach Teil 1 und nach jedem Schritt in Teil 2 hochladen und weitermachen.

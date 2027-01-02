# Auftrag Eichen, die Berge (EICHEN-B)

Stand 25.12.2026, vom Auftraggeber gewünscht. Der Code am Berg ist fertig (FIX-8). Jetzt werden die Zahlen so eingestellt, dass an den Bergen etwa so viel gelingt und passiert wie in Wirklichkeit. **Weg des Auftraggebers:** zuerst zerlegen, wo das Problem liegt, dann ausprobieren, was es löst. Alle 320 Berge sind zum Testen da.

## Lesen, mehr nicht

`spiel/EICHEN_ECHTE_ZAHLEN_v2.md` (alle echten Zahlen und der Weg), `spiel/EICHEN.md` (was bisher auffiel), der zweite Teil von `spiel/BERICHT_EICHEN_EVEREST.md`. Im Konzept nur die P-Nummern, an deren Zahlen du drehst. Keine eigene Suche im Netz.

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

# Zweite Runde, EICHEN-C (25.12.2026, freigegeben)

Dieselben Grenzen und Regeln wie oben, dieselben Messwerkzeuge. Es geht nur noch um das, was nicht passt. **Fertig ist ein Punkt erst, wenn das Ziel erreicht ist.** Reicht eine Zahl nicht, ist das Verhalten falsch, dann bis zur Ursache verfolgen (`bergspur`) und dort ändern. „Offen“ als Ergebnis gilt nur mit dem Nachweis, was versucht wurde und warum es nicht ging.

**System oder Karte (gilt für alle Punkte, vom Auftraggeber am 25.12.2026).** Bei jeder Abweichung zuerst klären, woran sie liegt, und es im Bericht dazuschreiben. Das System geht vor, denn es muss am Ende auf allen Karten passen, auch auf denen, die nie einzeln gemessen werden.

- **System:** Dasselbe Problem zeigt sich an mehreren Bergen. Dann die Regel ändern, für alle gleich.
- **Karte:** Nur ein Berg fällt heraus, während ähnliche passen. Dann die Stelle ansehen (Eis, Lawinenhang, Steilheit, Schwere, Lagerplatz, Verlauf der Route) und mit der Recherche zu diesem Berg vergleichen. Ist sie falsch gebaut, kommt sie mit Karte, Route, Feld, Ist und Soll in die Liste „Kartenfehler“ im Bericht. Die Karte selbst ändert S4e nicht.
- **Kartenbau:** Haben viele Karten denselben Fehler, liegt es am Bauprogramm. Auch das in die Liste, mit allen gefundenen Karten.
- Zum Trennen denselben Berg mit derselben Regel einmal ohne die verdächtige Gefahr rechnen und mit zwei ähnlichen Bergen vergleichen.
- Nie eine Regel verbiegen, damit eine falsch gebaute Karte passt. Der Berg gilt dann als „wartet auf Karte“ und zählt beim Eichen nicht mit, bis sie stimmt.
- Nach jeder geänderten Regel alle gemessenen Berge neu rechnen, nicht nur den, um den es ging.

1. **Kleine Expeditionen auf Achttausender (das Wichtigste).** Ohne viele Hochträger kommen heute 0 bis 3 % hinauf, an der Annapurna 49 %. In der Zeit, in der das Spiel spielt, war genau das der große Umbruch. Ziel in den 1980ern: Annapurna 10 bis 25 %, Manaslu und Dhaulagiri 15 bis 35 % der Leute, Cho Oyu 1998 30 bis 50 %, K2, Broad Peak, Nanga Parbat, Lhotse und Kangchendzönga 10 bis 35 % (geschätzt, für Pakistan gibt es keine Zahl). Tote 1,5 bis 4 von 100, Cho Oyu höchstens 1. Einen einzelnen Lauf ganz verfolgen: Warum reicht die Kraft über 7.000 m nicht? Gehen sie zwischen den Runden ins Basislager zurück und erholen sich dort, warten sie unten statt oben auf das gute Wetter, tragen sie zu viel, bauen sie ein Lager zu viel? Dieselben Leute mit Können 8 ohne Flasche müssen am Everest weiter zu den Tabellen im Konzept passen (B1).
   **Nachtrag 25.12.2026, 23:50 Uhr: Ursache gegen Ursache.** Die echten Gründe stehen in `spiel/EICHEN_ECHTE_ZAHLEN_v2.md`, letzter Abschnitt. Der Betreuer hat mit `berge --expeditionen 60 --genau` nachgemessen. Danach liegt es nicht zuerst an der Kraft, sondern **sie versuchen den Gipfel gar nicht**:

   - Manaslu: In der Hälfte der Expeditionen standen alle Lager, trotzdem gab es keinen einzigen Versuch. Am Dhaulagiri, am Lhotse und am Kangchendzönga gab es fast nie einen.
   - `bergspur --nur manaslu` (Nr 0): Lager 5 steht am 25. April, der Wind ist bis 29. April leicht. Trotzdem gehen alle hinunter. Am 17. Mai wird das Gipfelteam bestimmt, am 18. ist einer in Lager 5, am 19. steigen bei leichtem Wind alle ab. Danach sitzen sechs Leute mit Kraft um 100 bis 3. Juni unten, trainieren und prüfen Seile. Ende „Zeit“, Versuche 0. Zuerst klären, warum dieser Angriff abbricht und warum danach keiner mehr beginnt.
   - Eine Etappe von Lager 4 nach 5 kostet rund 50 von 100 Kraft. Prüfen, ob das zu viel ist.
   - Die Leute pendeln ständig ganz hinauf und hinunter. Jeder Gang führt wieder unter dem Eis durch.
   - Tote durch Eis und Lawine zusammen: Manaslu 62 %, Annapurna 82 %, Dhaulagiri 92 %, Cho Oyu 94 %, Kangchendzönga 96 %, in echt rund ein Drittel. Absturz 3 bis 13 %, in echt 39 %. Kälte kommt nicht vor, Höhe fast nie. Am Gipfeltag stirbt fast niemand, in echt fast die Hälfte der Mitglieder, meist beim Abstieg.

   So vorgehen:

   1. Zuerst dafür sorgen, dass sie es versuchen. Dann neu messen, denn mit dem Gipfeltag kommen auch die Toten, die heute fehlen.
   2. „Zeit“ und „Krise ohne Ausweg“ sind keine Gründe. Das Messwerkzeug nennt künftig, was die Zeit gefressen hat (Wetter, Schnee und Lawinengefahr, Kraft, Krankheit, Unfall, Vorräte, sonst Leerlauf).
   3. Für jeden Achttausender zwei Tabellen, Spiel neben echt: woran es scheitert und woran, wann und wo sie sterben. Für jede große Abweichung ein Satz mit der Ursache.
   4. Danach die Gefahren stellen: Eis und Lawine weniger, vor allem durch weniger Gänge und kürzere Zeit darunter. Gipfeltag gefährlicher durch Müdigkeit, Kälte, späte Ankunft und Abstieg. Nie einfach eine Zahl hochsetzen, damit genug sterben.

   Ziele für die Ursachen (Mitglieder, alle gemessenen Achttausender zusammen): Eis und Lawine 25 bis 45 %, Absturz 30 bis 50 %, Kälte, Erschöpfung und Höhe zusammen 10 bis 25 %. Tote am Gipfeltag 35 bis 55 %, davon mindestens zwei Drittel beim Abstieg. Gescheitert wegen Wetter und Verhältnissen zusammen 45 bis 70 %, Zeit ohne anderen Grund höchstens 10 %. Mitglieder oben jetzt auch nach der neuen Tabelle: Annapurna 10 bis 25 %, die anderen Ziele bleiben.
2. **Kilimandscharo und andere hohe Berge mit Hütten oder Wegen.** Ziel 50 bis 70 % oben, höchstens 0,05 Tote von 100. Wer über rund 4.000 m will, schläft auf mehreren Hütten oder Zeltplätzen immer etwas höher, wie es jeder Führer macht, und geht bei Kopfweh hinunter. Das gilt im Spiel für alle, nicht nur im Messwerkzeug. Auch Mont Blanc, Elbrus, Rainier, Mount Kenya und Toubkal danach ansehen.
3. **The Nose.** Ziel 50 bis 65 % oben, drei bis fünf Tage für gewöhnliche Seilschaften, höchstens 0,15 Tote. An einer großen Wand klettert man nicht die Nacht durch, wenn es einen Schlafplatz oder ein Portaledge gibt. Wer nach dem ersten Tag weniger als die Hälfte des Geplanten geschafft hat, denkt ans Umkehren (Frage 4). Sehr schnelle Seilschaften mit Können 8 dürfen es weiter an einem Tag schaffen.
4. **Everest.** Mitglieder 1,5 bis 3 Tote von 100, davon höchstens die Hälfte im Eis, der Rest Lawinen, Absturz, Kälte und Höhe. Die Gipfel bleiben, wie sie sind.
5. **Denali.** 45 bis 60 % der Leute oben, höchstens 0,45 Tote. Es fehlt Zeit, zuerst nachsehen, wo die 28 Tage bleiben.
6. **Mont Blanc** höchstens 0,08 Tote, vor allem Steine im Couloir. Liegt es an der Karte, das genaue Feld nennen.
7. **Mittellegigrat** höchstens 0,3 Tote. Die Gipfel dürfen bleiben.
8. **Verirren (X5).** Auf markierten Wegen und auf einer Spur nur ein Fünftel so oft wie im Gelände.
9. **Gelockerte Prüfungen zurück.** Die drei gelockerten Prüfungen gelten wieder wie vorher. Aufopfernde helfen öfter als Egoisten, das wird an einer Stelle geprüft, die gefährlich genug ist. Die Schätzung nach einem Umweg liegt wieder höchstens bei jedem Vierten weit daneben. Zu viert am Everest merken es wieder 7 von 10 rechtzeitig.
10. **Umwege suchen** dauert 0,34 statt höchstens 0,2 Sekunden (`Umwege_fuehren_ueber_Bekanntes`), das wird schneller.

**Gegenprobe, die bisher nicht gemessen wurde und an der nie gedreht wird:** Gasherbrum II, Pik Lenin, Mount Kenya, Grand Teton, Großglockner, Piz Bernina, Huascarán. Liegen dort Tote über 1 von 100 (über 6.500 m über 4), stimmt noch etwas nicht.

Am Ende eine Tabelle mit allen Bergen, vorher, nach Runde 1 und jetzt. Danach die Probe der Welt ohne Spieler von 1963 bis 1973 noch einmal. Nah und fern müssen weiter gleich ausgehen.


# Dritte Runde, EICHEN-D (freigegeben am 26.12.2026, abends)

EICHEN-C ist geprüft. Alle fünf Fragen gelten wie vorgeschlagen. Regeln und Grenzen wie in der zweiten Runde.

**Punkt 8 und 9 sind fertig und angenommen.** Die Karten sind berichtigt (KARTEN-E angenommen), deshalb startet jetzt der Rest. Reihenfolge: 11, 1 bis 7, 10, 12.

Die Fragen aus dem Nachtrag zu FIX-9 gelten wie vorgeschlagen, bei der Umkehrzeit mit der Einschränkung aus Punkt 11.

1. **Berichtigte Karten neu messen,** ohne etwas zu drehen: Nanga Parbat, Kangchendzönga, Lhotse, Cho Oyu, Annapurna, K2, Mont Blanc, Rainier.
   Stand mit den neuen Karten (Betreuer, je 60 Expeditionen): Nanga Parbat 0 % oben, Lhotse 5 %, K2 14 % und 3,2 Tote, Cho Oyu 27 % und 3,3 Tote von 100 Mitgliedern, Annapurna 37 % und 1,0, alle im Eis. Die Haken in alten Routen (Anfrage 53) kommen hier mit dazu.
2. **Mehr Schnee auf der Südseite des Himalaya** um die Annapurna, rund doppelt so viel, für die ganze Gegend. Ziel Annapurna 10 bis 25 % oben, 1,5 bis 4 Tote.
3. **Everest.** Nach dem ersten Gipfel darf jedes gesunde Mitglied noch einmal gehen, solange Wetter und Vorräte reichen. Ziel 18 bis 30 % der Mitglieder oben, 1,5 bis 3 Tote, höchstens die Hälfte im Eis.
4. **Mittellegigrat.** Feste Seile am Großen Turm aus der Recherche. Sie stehen als `fixseile` in der Karte, das Spiel liest die Angabe noch nicht. Ziel höchstens 0,3 Tote.
5. **Elbrus.** Gipfelhang Eis 2 statt 3. Dann neu messen.
6. **Eiger-Nordwand, Können 7 und 8.** 59 und 86 % statt 40 und 70, Westflanke 0,43 statt höchstens 0,3 Tote.
7. **Ganze Teams,** die in der Welt ohne Spieler umkommen (Vinson, Kyzyl Asker, Mount Hunter, Nuptse): je eines verfolgen und die Ursache nennen.
8. **Nächte bis oben stimmen nicht (vom Auftraggeber gefunden, 26.12.2026, The Nose, Pendel).** Am Pendel auf 1.460 m stand „33 Stunden, 10 Nächte bis oben“, bei Essen für 6 Tage.
   - `BergtourEntscheiden.Naechte` teilt nur die fehlende Kraft durch das, was eine Nacht dem Schwächsten bringt. Beispiel `bergspur --nur nose` Nr 0: Auf 1.547 m schätzt er 87,7 Stunden, davon rund 7 Nächte. Zwei Nächte später sind sie schon auf 2.067 m.
   - Ziel: Die geschätzten Nächte liegen im Mittel höchstens eine Nacht neben dem, was das Team dann wirklich braucht, gemessen an The Nose, Eiger-Nordwand und Mittellegigrat.
   - Die Schätzung geht auch in die Entscheidungen ein. Danach The Nose, Eiger und die Alpen neu messen.
   - Reicht das Essen nicht für die geschätzte Zeit, warnt die eigene Figur an der Möglichkeit.
9. **Zeit an den Möglichkeiten.** Laut Konzept steht an jeder Möglichkeit, wie lange sie selbst dauert. Heute steht dort die Zeit bis ganz oben. An den Knopf kommt die Dauer dieses Schritts (Hinüberpendeln rund 20 Minuten). Die Zeit bis oben mit Nächten steht einmal über den Möglichkeiten, nicht an jeder. Englisch und Deutsch, danach die Bildschirmfotos neu.
10. Danach alle Berge neu, dann die Welt 1963 bis 1973 und die Gegenprobe.
11. **Umkehrzeit in Wänden, in denen man schläft.** Zwei Stunden unter dem Rand kehren an The Nose manche um zehn Uhr morgens um. Sie gilt dort nicht mehr, wenn die Gruppe Schlafzeug und Essen für die Nacht dabeihat und das Wetter hält. Fehlt eines davon, gilt sie wie bisher. Ziel The Nose weiter 50 bis 65 % oben, höchstens 0,15 Tote.
12. **Die vier Vergleiche mit den alten Rechenvorlagen** (Entscheiden, Körper, Lagerplan, Leiten) an die geeichten Regeln anpassen, ganz zum Schluss.

**Zwischenmessung des Betreuers (26.12.2026, 22:40 Uhr, je 60 Expeditionen, nur grob).** Vor dem Abgeben klären:

13. **Nanga Parbat 0 % oben,** auch mit der berichtigten Karte. Mitglieder sterben zu 56 % im Eis, umgekehrt wird fast immer wegen der Zeit. Eine Expedition Tag für Tag verfolgen und die Stelle nennen, an der es hängt. Dasselbe am Kangchendzönga (4 %, 68 % im Eis) und Lhotse (7 %).
14. **Annapurna 48 % oben,** Ziel 10 bis 25 %. Die Toten (3,2) und ihre Ursache (84 % Lawine) passen jetzt. Es kommen aber zu viele hinauf. Nicht über noch mehr Tote lösen, sondern darüber, dass Teams nach Lawinen und bei viel Schnee abbrechen.
15. **Verdursten** kommt am Manaslu (14 %), Kangchendzönga (11 %) und Dhaulagiri (10 % der Toten) vor. In echt ist das an diesen Bergen keine eigene Todesursache, dort schmilzt man Schnee. Ursache suchen wie am Mount Moran.
16. **Everest:** 17 % der Mitglieder oben (Ziel 18 bis 30) und 1,1 Tote (Ziel 1,5 bis 3). Die Ursachen passen (Absturz vor Kälte und Eis). Nicht auf Kosten der Ursachen nachdrehen.

17. **Broad Peak und Gasherbrum II zu tödlich** (6,7 und 4,6 Tote von 100 Mitgliedern, 31 und 16 % oben). Am Broad Peak sterben zwei Drittel durch Absturz, meist beim Abstieg, am Gasherbrum II zwei Drittel im Eis. Beide gelten als die leichteren Achttausender, sie dürfen nicht tödlicher sein als K2 (2,3). Cho Oyu (1,7) ebenso noch zu tödlich, Ziel höchstens 1.

Reihenfolge: 13 und 17 zuerst, dabei jedes Mal sagen, ob es am System oder an der Karte liegt. Dieselbe Ursache an mehreren Bergen einmal im System beheben, nicht je Berg.

18. **Nach Können und Charakter getrennt messen (vom Auftraggeber, 26.12.2026).** Bisher wird je Berg nur mit den Teams gemessen, die dort üblich waren (Achttausender: Können 6 bis 8), und der Charakter ist ausgelost, aber nirgends getrennt ausgewiesen. Eine einzige Quote je Berg reicht nicht. Ein Weg, der für Können 6 ein Lager mehr braucht, ist für Können 9 oder 10 an einem Tag vom letzten Lager hinauf und zurück zu schaffen.
    - **Tafel Können:** Nanga Parbat, Annapurna, Manaslu, Lhotse, K2, Everest, Eiger-Nordwand, Westflanke, The Nose, je mit Können 4, 6, 8 und 10 (Alpen und The Nose auch 5). Dazu an zwei Achttausendern ein starkes Zweierteam (Können 9 und 10) ohne Träger im Alpine style.
    - **Tafel Charakter:** dieselben Berge mit Können 7, einmal nur Waghalsige, einmal gewöhnliche, einmal nur Vorsichtige, und einmal mit guter und einmal mit schlechter Einschätzung der Gefahr (Fähigkeit Risiko 4 und 9) bei sonst gleichem Können.
    - **Muss stimmen:** Mehr Können heißt mehr oben und nie mehr Tote, ohne Sprung von fast null auf fast alle zwischen zwei Stufen. Waghalsige kommen öfter hinauf und sterben öfter, Vorsichtige umgekehrt. Wer Gefahr schlecht einschätzt, stirbt öfter, kommt aber nicht öfter hinauf.
    - **Fällt heute schon auf** (Betreuer, 100 Expeditionen): Annapurna Können 6 zu 92 % oben, Können 8 nur zu 57 %, also verkehrt herum. Manaslu Können 6 zu 3 %, Können 7 zu 79 %, also ein Sprung. Beides klären.
    - Die Quote mit gemischten Teams bleibt der Vergleich mit den echten Zahlen. Die beiden Tafeln kommen in den Bericht und werden nach jeder Änderung am System neu gerechnet, zum Suchen reichen 100 Expeditionen je Feld.
    - Bei 13 (lange Etappe über dem letzten Lager) deshalb nichts auf Können 7 zuschneiden: Fixseile und Halt unterwegs ja, aber Starke müssen weiter in einem Zug gehen dürfen.

19. **Obere Stellen an Lhotse und Kangchendzönga, Urteil des Betreuers (26.12.2026, 23:45 Uhr).** Karte gegen Recherche verglichen, dazu je 100 Expeditionen mit `KARTE=` gerechnet. **Die Karte ist im Großen richtig, nicht pauschal leichter machen.** Rinne und Rampe haben 35 bis 55 Grad und Eis 3, das ist dieselbe Stufe wie Denali West Buttress. Sehr schwer ist je Berg nur eine kurze Stelle (Fels 5).
    - **Lhotse, Kamin auf rund 8.300 m:** 10 m Fels, in den Quellen nur in trockenen Jahren frei. In einem gewöhnlichen Frühjahr liegt dort Schnee, dann Eis 3 statt Fels 5. Nach dem Schnee der Saison richten, wenn das System das kann, sonst Fels 3.
    - **Kangchendzönga, Schlussriss auf rund 8.450 m:** 6 m Fels 5. Er lässt sich umgehen (das zweite Gipfelteam 1955 ging über Schnee außen herum, aus dem Gedächtnis des Betreuers, in der Recherche steht nur der Riss). Umgehung Eis 3, Fels 2 eintragen, G1 oder als Kartenfehler melden.
    - **Flache Stücke:** Felder unter 40 Grad (Lhotse 7.930 bis 7.990 m, Kangchendzönga 8.200 bis 8.260 m und Teile der Rampe) haben Eis 3, sonst bekommen sie im ganzen Bestand meist Eis 2.
    - **Zwei Ausreißer:** Kangchendzönga Felder 23089 und 23090 (8.097 und 8.115 m) mit 71 und 65 Grad mitten in einer Rampe von 45 Grad. An der Quote ändert das nichts, als Kartenfehler melden.
    - **Wirkung:** Fels oben auf 2 bringt Lhotse von 13 auf 22 % der Mitglieder, Kangchendzönga von 17 auf 22 %. Eis dazu auf 2 bringt 67 und 38 %. Der größte Hebel ist also, wie schwer dem Team Eis 3 in dieser Höhe fällt und ob dort feste Seile hängen. Das ist System. In echt hängen in beiden Rinnen Fixseile bis unter den Gipfel.

## Punkt 20 (27.12.2026): Stimmt die Zeitschätzung des Leiters?

Verdacht des Auftraggebers, nicht gemessen: Die Schätzung, wie schnell man wohin kommt, kann ein Grund für die Eichprobleme sein.

So rechnet das Spiel heute: `SpielkernLeiten.Karte` nimmt zwei gewöhnliche Leute (Ausdauer 5, Fels und Eis mindestens so hoch wie die schwerste Stelle), `Expeditionskarte.Etappe` rechnet Stelle für Stelle mit `Technik.Ueblich` um 9 Uhr, `ExpeditionTag` streckt das nur noch nach der Ausdauer des Teams (`Tempo`). Danach richten sich Lagerplan, Aufbruch und Umkehrzeit.

Messen: an Everest, Lhotse, Kangchendzönga, K2 und Nanga Parbat je Etappe und vor allem am Gipfeltag die geschätzte neben die wirklich gebrauchte Zeit stellen, für schwache, mittlere und starke Teams. Weicht es deutlich ab, die Schätzung berichtigen und neu messen. Weicht es nicht ab, so in den Bericht schreiben.

Nicht Teil davon: die Tour auf Zeit (Coding-Plan v11, S7.4). Sie ist nicht freigegeben.

## Punkt 21 (27.12.2026, freigegeben): Speed im Kern, für die Figuren und die Eichung

Nach Punkt 20 bauen. Nur der Kern, nichts Sichtbares für den Spieler.

a) **Zeitschätzung für schnelles Gehen.** Mit den echten Leuten des Teams: leichtes Gepäck, schnelle Gangart (`Gangart.Schnell`), wenig Rast, gleichzeitig oder ohne Seil, wo sie es sich zutrauen (`Seilart`). Auch als langer Zug von einem hohen Lager zum Gipfel und zurück, etwa von Lager 3. Grundlage sind im Konzept P96 und P97 und „Wie lange eine Strecke dauert“. Keine neuen Zahlen ohne Grund, und jede neue steht im Bericht.
b) **Für die Figuren benutzbar.** Ein Leiter oder Einzelgänger kann sich nach Können und Charakter dafür entscheiden, plant damit und geht so. Er trägt auch die Folgen (Kraft, Nacht draußen, Sturz ohne Seil). Die Funktion so bauen, dass der World Mode sie später ohne Umbau nutzt.
c) **In der Eichung anwendbar.** Messberge mit schnellen Teams, mindestens Everest ab Südsattel ohne Flaschen und eine große Wand. Die Zeiten neben die Richtzeiten aus dem Konzept stellen. Schwache Teams sollen dabei scheitern, nicht schnell sein.

Später, nicht jetzt: Wahl „Speed“ im Spiel, sichtbare Uhr, Anzeige der Bestzeit.

# Vierte Runde (EICHEN-E, vorbereitet 27.12.2026)

Grundlage ist `spiel/BERICHT_EICHEN_D.md` samt der Prüfung des Betreuers ganz unten. Vor jedem „liegt an der Karte“ steht eine Gegenprobe mit `KARTE`, die zeigt, dass der Kartenfehler allein den Berg ins Ziel bringt. Reihenfolge:

1. **Gewöhnliches steiles Eis in großer Höhe** (Lhotse, Kangchendzönga, Broad Peak, Gasherbrum II). Warum geht an festen Seilen so vielen die Kraft aus? Am System beheben.
2. **Nanga Parbat.** Die sperrenden Stellen zwischen 7.400 und 7.855 m finden, mit Feldnummern. Sagen, ob Karte oder System.
3. **Broad Peak und Gasherbrum II zu tödlich.** Dazu der Gipfeltag, an dem sie trotz knapper Kraft weitergehen (Konzept: wer nicht stur ist, dreht um).
4. **Everest zu wenige Tote**, Annapurna zu viele oben (Frage 1 des Berichts: echte Wetterdaten fehlen und werden nicht erfunden, also prüfen, was sonst wirkt, vor allem das Abbrechen nach Lawinentoten).
5. **Die Einschätzung der Gefahr wirkt**, auch beim Erkennen von Eisschlag und Absturzstellen. Neue Zahlen als Annahme im Bericht.
6. **Schnell gehen** an die Richtzeiten bringen.
7. Kartenfehler als eine Liste mit Feldnummern, nur die, die nach Gegenprobe wirklich etwas ändern, dazu Gasherbrum II Buckel.

Nicht Teil davon: die Welt ohne Spieler (329 Tote), sie kommt mit dem World Mode.


## Vierte Runde, Punkt 8 (27.12.2026, vom Auftraggeber bestätigt): Ziele passend zur Skala

**Regel.** Die Skala ist nicht linear. Wer über der Route steht, scheitert und stirbt nicht am Können, sondern an allem anderen (Steinschlag, Lawine, Eisschlag, Wettersturz, Zeit). Auch ein 10er dreht um, wenn ihm die Steine um die Ohren fliegen. Wer auf seinem Level klettert, schafft nicht alles. Wer darunter liegt, ist froh, heil herauszukommen. Es zählt, ob nur die schwerste Stelle zu schwer ist oder die halbe Route.

a) **Eiger-Nordwand 1965, neue Ziele oben** (ersetzen 15, 40, 70): Können 4 fast 0 %, 5: 5 bis 15 %, 6: 30 bis 40 %, 7: 55 bis 65 %, 8: 80 bis 90 %, 9 und 10: rund 95 %.
b) **Woran Starke scheitern und sterben.** Messung am 27.12.: Können 8 stirbt zu 53 %, Können 10 zu 100 % durch Absturz. Nachsehen, warum so Starke noch stürzen. Stürze ohne äußeren Anlass sollen bei ihnen die seltene Ausnahme sein. Umdrehen wegen Steinschlag und Wettersturz muss es auch für sie geben.
c) **Crux gegen ganze Route.** An einer großen Wand mit Haken zwei Fälle mit demselben Team messen: nur eine Länge über dem Können, und die halbe Wand über dem Können. Beim ersten kommt man mit Haken oft durch, beim zweiten fast nie.

**Ergänzung zu Punkt 8 b (Auftraggeber, 27.12.2026).**
- **Stürze.** Ein Starker auf einer Route unter seinem Können stürzt sehr selten, nur mit großem Pech, ohne Seil oder wenn das Seil reißt.
- **Steinschlag.** Ganz verhindern kann man ihn nie. Ein 10er merkt ihn aber im Normalfall und dreht um. Getroffen wird er fast nur, wenn er es aus Ehrgeiz oder Sturheit darauf ankommen lässt. Zuständig ist im Konzept die Risikoeinschätzung (heute je Punkt rund ein Achtel seltener getroffen). Oben darf sie stärker wirken. Die neue Zahl als Annahme in den Bericht, sie kommt danach ins Konzept.

## Fünfte Runde (EICHEN-F), Entscheidungen des Auftraggebers vom 27.12.2026

1. **Nanga Parbat.** Der Grat (Felder 1532 bis 2052) wird als durchgehendes Klettern gerechnet, 6,5 h für 154 Höhenmeter. Prüfen, ob die eingezeichnete Linie dem echten Weg entspricht (vermutlich geht man eher über Schnee). Ist das Gelände echt, bleibt die Karte. Nur eine falsche Linie wird berichtigt. Auch nach dem System sehen, denn selbst mit leichtem Grat kamen nur 10 von 100 hinauf.
2. **Große Unglücke.** Eislawinen und Lawinen treffen auch in der Expedition manchmal mehrere auf einmal (Konzept, Everest 2014). Jetzt bauen, nicht erst im World Mode.
3. **Eiger 1974.** Spiel 6,9 h, Formel im Konzept 8:10, echt 10. Nichts künstlich bremsen. Ursache suchen. Ist es die Rechnung, an anderen Bergen nachsehen und richtigstellen. Ist es die Karte, berichten.
4. **Können 5 und 6 an der Eiger Nordwand.** Ziel 5 bis 15 % und 30 bis 40 %, heute 2 % und 15 %. Die Wand soll für 6 gut machbar sein, wenn auch nicht leicht. Herausfinden, warum die Mittleren so langsam sind, und beheben. 7 und höher bleiben im Ziel.
5. **Eine einzelne Länge über dem Können.** Meistens soll man durchkommen, heute 21 %. Beheben. Die halbe Wand über dem Können bleibt fast aussichtslos.
6. **Seilschaften.** Teamspieler und Treue bleiben beim Schwächeren, andere dürfen davonziehen. Prüfen, ob das greift, sonst bauen.
7. **Manaslu.** 15 % oben und 0,8 Tote je 100, Ziel 24 % und 2,9. Ursache seit EICHEN-E beheben. Dhaulagiri mit ansehen.
8. **Everest.** Zu wenige Tote (rund 0,5 statt 1,5 bis 3 je 100 Mitglieder).

Erledigt, nichts ändern: Das Kraftpolster gilt nur für den Abstieg, erschöpft ankommen ist in Ordnung. An Wänden mit guten Rissen ist Klettern mit Haken nicht zu schwer, das ist richtig so.

## Sechste Runde (EICHEN-G), vorgemerkt am 27.12.2026

### Zuerst: Reste aus der fünften Runde
a. **Lange Wände.** Die Teams schätzen viel zu wenige Nächte (Denali Cassin: unter 1 statt fast 3, 41 Tote je 100). Schätzung richtigstellen.
b. **Annapurna.** 43 % oben (Ziel 24) und nur 1,2 Tote je 100 (echt 4, vor der Runde 2,8). Ursache suchen.
c. **Everest.** Tote unter dem Ziel. Nachsehen, wie dort wirklich gestorben wurde, und die fehlende Regel ergänzen. Keine Zahl aus dem Konzept ändern, ohne sie als Frage zu nennen.
d. **Manaslu und Dhaulagiri.** Manaslu 1,9 statt 2,9 Tote, Dhaulagiri zu viele oben. Nur ändern, wenn eine Regel fehlt oder falsch ist.
e. Gletscherspalte und halbe Wand mit Haken bleiben vorerst wie gebaut. Beides ist noch eine offene Frage an den Auftraggeber.

Zu b, zwei bekannte Verdächtige, beide prüfen:
1. Zu wenig Schnee im Wetter (Berichte EICHEN_C und EICHEN_D). Keine Zahlen erfinden.
2. Erkennt ein Team den gefährlichen Hang, und wartet es dann oder dreht um? Die Abbruchtabelle im Konzept bleibt unverändert.

f. **Wetter.** Liste anlegen, welche Gegenden beim Schnee nicht zur Wirklichkeit passen und welche echten Werte dafür gebraucht werden. Nur die Liste, nichts eintragen. Die echten Werte holt der Auftraggeber oder gibt das Nachschlagen frei.

Nachtrag zu f. Für die Gegend Annapurna liegen echte Werte vor (spiel/WETTERWERTE_v2.md). Den Schnee dieser Gegend danach eintragen, die Verteilung auf die Monate als Annahme kennzeichnen. Prüfen, ob dieselben Rasterfelder auch Manaslu und Dhaulagiri treffen, und deren Werte vorher und nachher nennen. Nur diese Gegend ändern.

### Danach: mehrere Routen je Berg

Gewollt vom Auftraggeber: Nicht nur auf Standardrouten eichen. Das System muss für alles stimmen, an Achttausendern wie an leichten Alpenbergen.

1. Jeder geeichte Berg wird auf mehreren Routen gemessen, wo die Karte sie hat: die übliche, eine mittlere und eine schwere (zum Beispiel K2 Abruzzi und Polenlinie).
2. Je Route Teams unter, auf und über ihrem Niveau. Ziele nach der Könnensskala, nicht nach Gefühl. Wo es echte Zahlen gibt, gelten sie.
3. Ein Teil der Routen dient zum Einstellen, der Rest nur zur Gegenprobe. Es wird nie an einer einzelnen Route gedreht, nur am System.
4. Ergebnis als Liste: welche Route aus der Reihe fällt und ob es am System oder an der Karte liegt. Karten werden nur geändert, wenn sie nachweislich falsch sind.


## Vorgemerkt für die Runde nach EICHEN-G, noch nicht freigegeben

Wetter aus feinem Raster (spiel/WETTERWERTE_v4.md): je Berggebiet zwölf Monatswerte, ins Spiel kommt nur diese Tabelle. Dazu eine Höhenkorrektur (CHELSA ist hoch oben zu nass, siehe Khumbu). Vorher und nachher an allen Messbergen messen.

## Vorgemerkt am 27.12.2026: alle Routen am Ende

Am Ende des Eichens laufen alle Routen (9.079 in 320 Massiven) oder mindestens viele Stichproben automatisch durch. Gemeldet wird: stärkere Teams seltener oben als schwächere (immer ein Fehler), niemand oben, auffällig viele Tote. Ursache im System suchen, nicht an der einzelnen Route drehen.

## Siebte Runde (EICHEN-H), ohne die offenen Fragen aus BERICHT_EICHEN_G

1. K2 üblicher Weg und El Capitan Salathé: stärkere Teams seltener oben. Ursache im System suchen und beheben.
2. Matterhorn Nordwand gegen Eiger Nordwand (Können 6: 90 gegen 33 oben). Klären, ob Karte oder System. Karte nur ändern, wenn sie nachweislich falsch ist.
3. Lange Wände (Cassin): Nächte weiter richtigstellen (1,5 gegen 2,6).
4. Die schon länger roten Prüfungen und die nur im Gesamtlauf roten aufräumen.

Noch nicht anfassen: Wetter. Alles andere siehe "Entschieden am 28.12.2026".

### Entschieden am 28.12.2026 (gehört zur siebten Runde)

- Annapurna Gipfel: nicht auf das Wetter warten, nachsehen, warum echte Teams eher umdrehen.
- Umkehrzeit: jeder bekommt eine, auch am Gipfeltag nach einem Biwak. Lange Tage vorsichtiger schätzen.
- Höhenkrankheit: in dieser Runde mit aufnehmen.
- Schnee Manaslu und Dhaulagiri: erst mit dem neuen Wetter.
- Festseil am Everest: deine Aufgabe. Ursache der fehlenden Toten selbst klären (Festseil, Erschöpfung am Gipfeltag, anderes), ausprobieren, an allen Bergen nachmessen, den passenden Wert setzen und im Bericht nennen.

## Achte Runde (EICHEN-I), entschieden am 28.12.2026

Antworten des Auftraggebers auf die offenen Punkte aus BERICHT_EICHEN_H.

1. **Neues Wetter zuerst.** Rohwerte in `spiel/wetter/` (LIESMICH dort), Prüfwerte in `spiel/WETTERWERTE_v4.md`. Höhenkorrektur selbst festlegen und an Khumbu, Annapurna und Pamir prüfen (über rund 2500 m nimmt der Niederschlag wieder ab). Ins Spiel kommt nur eine kleine Tabelle. Danach alle Messberge nachmessen, auch Manaslu, Dhaulagiri, Cho Oyu, Annapurna.
2. **Erschöpfungssturz und Höhenkrankheit bleiben**, solange sie gut geeicht sind. Im Bericht zeigen, woran die Werte geprüft wurden.
3. **Planung rechnet den echten Weg**, so oft, wie man ihn geht (Lawinenhang beim Lastentragen jedes Mal). Zu riskante Planung darf nicht bloß mehr Erfolg bringen, sie muss sich in weniger Erfolg und mehr Toten zeigen, vor allem an der Annapurna. Herausfinden, warum sich das nicht von selbst regelt. Werden Manaslu oder Everest mit richtiger Rechnung zu vorsichtig, steckt ein anderer Fehler dahinter: den suchen, nicht die Zählung verbiegen.
4. **Keine Sonderregel für Wanderberge.** Die Umkehrzeit ergibt sich aus dem, was wirklich droht (Dunkelheit, Kälte, Gelände, Kräfte). Auf einem harmlosen Gehweg kommt dann von selbst eine späte heraus.
5. **Matterhorn: Vorsicht darf kein Gewinn sein.** Eine eingeplante Nacht kostet in echt etwas (Gewicht, Tempo, Kälte, Nacht am Berg). Prüfen, warum das Spiel diese Kosten nicht gegenrechnet. Wäre Biwakplanung in echt so vorteilhaft, würden es alle so machen.
6. **Stile getrennt eichen.** Mit und ohne Flaschensauerstoff sind zwei verschiedene Vorhaben, ebenso frei und mit Leitern an großen Wänden. Eigene Zielwerte, getrennte Messung, nie in eine Quote mischen. Gilt an allen Bergen, wo beides vorkommt. Welche echten Werte je Stil fehlen oder geschätzt sind, im Bericht nennen.
7. **Lange Wände (Cassin):** zu wenige Nächte eingeplant, beheben.
8. **Hochträger am Everest:** Ursache der zu wenigen Toten finden und beheben.

9. **Nachtrag: Können heißt nicht mehr Risiko.** Wie viel Gefahr einer in Kauf nimmt, hängt nur am Charakter (waghalsig, vorsichtig usw.). Was für ihn gefährlich ist, hängt am Können. Bei gleichem Charakter darf besseres Können nie zu mehr angenommener Gefahr führen (auch nicht bei Planung, Umkehrzeit, Nächten, Wetter, Sauerstoff, Lawinenhang). Alle Entscheidungen darauf prüfen und je Messberg mit steigendem Können bei gleichem Charakter nachmessen.
   Ergänzung (28.12.): Zusätzlich gemischte Leute an allen Messbergen messen, vor allem Kletterkönnen 9 mit Risikoeinschätzung 4 und Kletterkönnen 5 mit Risikoeinschätzung 9, bei gleichem Charakter. Erwartet: Wer Gefahr schlecht einschätzt, schafft die schweren Stellen trotzdem, stirbt aber öfter an Lawine, Wetter und Spalten. Zeigt das Spiel das nicht, Ursache finden und beheben. Ergebnis in den Bericht.

10. **Erkennen ist kein Wegspringen (entschieden 28.12.).** Risikoeinschätzung macht die Einschätzung genauer und hilft jedem, egal welcher Charakter. Ob er dann geht, wartet, umkehrt oder einen Umweg macht, entscheidet der Charakter, und daraus entsteht der Schutz. Der pauschale Vorteil (erkannte Gefahr trifft nur ein Viertel so oft) darf nicht bleiben. Geht einer trotz erkannter Gefahr hinein, bleibt nur ein kleiner Vorteil, je nach Gefahr verschieden. Steinschlag: man kennt die Rinne und quert zügig. Eisschlag: nur zum Teil, es gibt Warnzeichen, die man sieht oder nicht, der Rest trifft jeden. Lawine: wer trotzdem in den Hang geht, hat kaum einen Vorteil. Prüfen, dass alle Entscheidungen am Berg und in der Planung das Erkannte wirklich nutzen. Danach neu eichen.
    Ergänzung (28.12.): Erkennen heißt nicht nur ob etwas kommt, sondern auch wo es entlangkommt. Steht das Zelt in der Schussbahn? Geht man besser ein Feld weiter links? Wer gut einschätzt, wählt dadurch den sichereren Zeltplatz und die sicherere Linie, wer schlecht einschätzt, merkt die Bahn nicht.
    Befund (28.12., nur gelesen, nicht gemessen): Neue Linien nutzen die eigene Karte samt Schätzfehler und Übersehenem, das passt. Der Zeltplatz steht immer auf dem ersten Feld eines Abschnitts der Linie, ein Feld daneben wird nie geprüft (Expeditionskarte Zeltfeld und Profil). Ohne eigene Karte des Leiters gilt jeder Platz als sicher (SpielkernLeiten). Zu tun: Zeltplatz in den Nachbarfeldern suchen und den sichersten nach dem Blick des Leiters nehmen. Ebenso prüfen, ob eine Gruppe auf bekannter Route eine erkannte Gefahr um ein paar Felder umgehen kann. Beim Erkunden neuer Routen muss das Erkannte überall ankommen.

## Neunte Runde (EICHEN-J), entschieden am 28.12.2026

1. **Ohne Sauerstoff ist ein eigenes Vorhaben mit eigener Hürde.** Tests müssen vergleichbar sein: je Messung gehen alle mit oder alle ohne Flaschen, getrennt ausgewiesen. Der normale Messberg am Achttausender ist mit Flaschen. Vor etwa 1980 ist ohne Flaschen nicht realistisch (die Hürde "gilt als unmöglich" gibt es im Code schon, prüfen, ob sie in Spiel und Messung greift). Der Vorschlag "nur nicht vorsichtige Leiter" ist abgelehnt.
2. **Hochträger:** es kommt auf die Art an. Nur ins Basislager tragen ist harmlos, wer die oberen Lager beliefert, ist gefährlicher unterwegs. Zusätzliches Material nur, soweit es zur Packliste passt, und es muss durch die Hochträger hinauf in die Lager.
3. **Lawinenbahnen sind zu schmal (Beobachtung des Auftraggebers beim Everest).** Nachgemessen an der Everest-Karte (Felder rund 45 m, Breite auf 25-m-Raster): rote Zonen meist 25 bis 46 m, auch Stufe 1 und 2 meist unter 75 m. Echte Bahnen sind oft viel breiter. Prüfen, wie die Breite entsteht (verfahren/programm/gefahren.py, KMIN) und ob deshalb zu selten jemand getroffen wird. Erst an Everest und Annapurna mit breiteren Bahnen ausprobieren und nachmessen, bevor Karten neu gerechnet werden. Aufwand für alle Karten im Bericht nennen.
4. **Planung rechnet alle Gänge** (wie Punkt 3 der achten Runde), zusammen mit dem, was nach einem Unglück passiert (Verdacht: es geht fast immer weiter).
5. **Cassin** eigens ansehen (7 % oben, 28 Tote je 100).
6. **Noch daneben:** Annapurna und Dhaulagiri zu leicht, Rainier zu leicht, Everest zu wenig Tote. Schlechte Einschätzung macht am Everest, K2 und Lhotse kaum einen Unterschied, am Manaslu verkehrt herum. In der Mitte sterben teils mehr als bei Können 4: Ursache prüfen. Vergleichswert Gipfel am Everest ist 22, nicht 50.
7. **Zu Punkt 3 (Lawinenbreite):** Das betrifft nicht nur Everest und Annapurna, sondern alle Karten. Die beiden sind nur die erste Probe. Vor jeder Entscheidung alle Messberge mit den breiteren Bahnen nachmessen (auch die, die heute passen, etwa Matterhorn und Mont Blanc). Auch prüfen, ob Eisschlag und Steinschlag genauso zu schmal sind.
8. **Nachtrag zum Zwischenstand (28.12., 17:40).** Eisschlag ist vermutlich dasselbe Problem. Nachgemessen: Eiszonen ab Stufe 1 an Annapurna und Everest in der Mitte nur 25 bis 46 m breit. Die echte Breite also für Lawine und Eisschlag behandeln. Dass Lawinen an der Annapurna kaum töten, ist nicht glaubhaft: auf der Route von 1950 liegen 115 von 121 Feldern in Lawinengelände, 63 auf Stufe 2. Ursache suchen (Auslösung, Schnee und Wetter, Meiden durch den Leiter, Zeit im Hang, Zählung als Eis statt Lawine) und im Bericht nennen, wie viele Tote je Ursache, auch gegen echt.
9. **Gefahrenengstellen eichen (28.12.).** In echt geht man durch manche Stelle selten und sie ist trotzdem die riskanteste, ein ordentlicher Teil der Toten passiert dort (K2 Flaschenhals). Je Messberg die Toten nach Ort und Ursache auswerten (alle Ursachen, auch Absturz im Abstieg, nicht nur Eisschlag) und prüfen, ob die bekannten Engstellen ihren Anteil haben. Trifft das Spiel sie nicht, Ursache finden (Gefahr je Feld, Zeit in der Stelle, Erschöpfung, Breite). Echte Anteile, die nur geschätzt sind, im Bericht als geschätzt nennen.
10. **Gipfel erreicht, nicht zurück (28.12.), zum Eichen der Charakterzüge.** Je Messberg auswerten, wie viele den Gipfel erreichen und nicht zurückkommen, und wie viele Tote im Abstieg passieren. Bei gleichem Können je Charakter vergleichen (waghalsig, stur, ehrgeizig, vorsichtig, gewöhnlich). Wer zu viel will, soll öfter oben stehen und öfter nicht zurückkommen. Erschöpfung und Wetter treffen auch Vorsichtige, nur seltener durch eigene Schuld. Geschätzte echte Anteile als geschätzt nennen.

## Vorgemerkt am 28.12.2026 für die Runde nach EICHEN-J: Eisabbruch auf allen Karten

Am K2 Flaschenhals ist auf der Karte kaum Eisabbruch eingetragen. Vermutlich kein Einzelfall. Je Messberg die bekannten Eisschlagstellen mit der Karte vergleichen (kleine Seracs sieht die Rechnung nicht, Grenze 3 Hektar, bekannte Stellen lassen sich je Karte eintragen). Fehlt überall Eisabbruch, die Ursache in der Kartenrechnung suchen. Noch keine Karten neu rechnen, erst Aufwand nennen. Tageszeit zählt mit (Auftraggeber, 28.12.): durch den K2 Flaschenhals morgens um 4 ist es sicherer als nachmittags nach Stunden in der Sonne. Die Sonne trifft vor allem kleine Brocken, weichen Schnee und Steine, große Abbrüche kommen zu jeder Zeit. Die vorhandene Tageszeitregel von Steinschlag und Lawine mitnutzen, kein neues System. Stärke ist geschätzt und so zu nennen.
Regel dazu (28.12.): Schwerkraft wirkt immer, es gibt also jederzeit eine Grundgefahr. Je mehr schmilzt, desto wahrscheinlicher bricht oder rutscht etwas. Schmelze aus Sonnenseite (Richtung je Feld), Uhrzeit, Temperatur und Bewölkung, gilt für Eis, Stein und Schnee auf allen Karten. In großer Kälte schmilzt wenig, dann bleibt der Aufschlag klein. Große Serac-Abbrüche hängen kaum daran.

## Zehnte Runde (EICHEN-K), 28.12.2026

1. **Wetter.** Die Werte in `spiel/wetter/` sind am richtigen Ort neu gelesen. `werkzeug/wetter_chelsa.py --schreiben` laufen lassen. Die Höhenfaktoren und besonders den Khumbu-Wert vorher neu prüfen, sie wurden gegen die falschen Orte bestimmt (Probe ohne Speichern ergibt am Khumbu etwa 925 mm, gemessen sind 446 bis 587). Danach alle Messberge neu.
2. **Mit und ohne Flaschen.** Mit Flaschen sind Annapurna, Manaslu und Cho Oyu weit zu leicht, ohne passen sie viel besser. Je Berg klären, ob der echte Vergleichswert mit oder ohne Flaschen entstanden ist, und nur Gleiches vergleichen. Was unbekannt ist, so nennen.
3. **Nach einem Todesfall.** Keine feste Abbruchquote. Prüfen, was ein Toter heute über vorhandene Regeln ändert (Träger, Vorräte, Stimmung, Charakter) und wo das zu schwach ist. Vorschlag in den Bericht, mit dem, was im Spiel passiert.
4. **Charakter.** Vorgabe aus Punkt 10 der neunten Runde erfüllen: wer zu viel will, steht öfter oben und kommt öfter nicht zurück.
5. **Cassin.** Zwei starke Leute sterben, weil die Planung nicht zur echten Dauer passt. Ursache finden und beheben, ohne Sonderregel für den Berg.
6. **Eisabbruch auf allen Karten** samt Regel zu Tageszeit, Sonnenseite und Schmelze (Abschnitt "Vorgemerkt am 28.12.2026"). Zuerst an K2, Annapurna und Everest prüfen. Alle Karten erst neu rechnen, wenn diese drei stimmen, dann Breite und Abbrüche in einem Durchgang. Aufwand und nötige Schlüssel im Bericht nennen.
7. Danach die offenen Restabweichungen (Urteilsvermögen wirkt kaum, mittleres Können stirbt teils öfter).

Nachtrag zu EICHEN-K (28.12.2026, Auftraggeber): K2 bis auf Weiteres nicht eichen. Auf der Karte fehlt der Eisabbruch über dem Flaschenhals. Die Karte wird vorerst nicht neu gerechnet, das bleibt für später vorgemerkt.

## Elfte Runde (EICHEN-L), entschieden am 28.12.2026

1. **Umkehren.** Vorschlag aus EICHEN-K angenommen, aber nicht als einmalige Prüfung: Die Leute bewerten ihre Lage laufend (eigenes Tempo gegen Plan, Vorrat, Uhrzeit, Zustand). Waghalsige und Sture drehen später um, das Einschätzungsvermögen bestimmt, wie gut die Schätzung ist. Kein pauschal strengerer Sicherheitsabstand. An allen Messbergen prüfen.
2. **Nach einem Todesfall** zählt die Stelle nur dann gefährlicher, wenn die Ursache am Ort liegt und bekannt ist (Sérac, Lawine, Steinschlag, Spalte). Nicht bei Höhenkrankheit oder gerissenem Seil. Gefährlicher zählt die Bahn, in der es herunterkam. Keine feste Abbruchquote.
3. **Cassin zu zweit** stirbt 1978 häufiger als 1965 (62 gegen 34 je 100). Ursache finden.
4. **Charakter.** Ehrgeizige und Sture kommen noch nicht öfter um als Gewöhnliche. Nach Punkt 1 neu messen.
5. **Restabweichungen:** Mittellegi, Rainier, Mount Cook, Cho Oyu, Einschätzungsvermögen wirkt wenig, mittleres Können stirbt teils öfter.
6. **K2** weiter auslassen, Karten nicht neu rechnen.

Nachtrag zu EICHEN-L (28.12.2026, Auftraggeber): Teams müssen richtig ausgerüstet sein, sonst ist das Eichen schief. Befund beim Betreuer: Keine Expedition hat im Spiel Funk (`Expedition.Funk` wird nirgends gesetzt) und die Expeditionskarte sieht nur den Himmel (`SpielkernLeiten.cs`, keine Wetterquelle übergeben). Das gilt auch für den Spieler. Nach Konzept P176 und P80 einbauen: Große Expeditionen nehmen Funk (Station Basislager, dann großes Lager, Handgeräte, soweit Geld und Träger reichen) und Wetterbericht, Vorsichtige mehr, leichte Zweierteams oft keinen Funk. Die Messteams bekommen dasselbe. Außerdem im Bericht auflisten, welche Ausrüstung die Messteams haben und welche fehlt. Die Auswahl für den Spieler in der Oberfläche nur vormerken.

# Reihenfolge ab der nächsten Runde (Auftraggeber, 31.12.2026)

Gilt für den Expedition Mode und danach noch einmal für den World Mode. Eine Stufe beginnt, wenn die davor steht.

| Stufe | Was | Wie gemessen |
|---|---|---|
| 1 Umwelt | Wetter, Schnee, Lawinen, Eis, Steine, Wände, dazu alles Offene aus `ZAHLEN_OFFEN.md` | Ohne Leute, wo es geht (wie oft kommt an dieser Stelle etwas herunter), sonst mit immer demselben Vergleichskletterer (feste Werte, kein Charakterzug) |
| 2 Fähigkeiten | Alle zehn (Fels, Eis, Ausdauer, Kraft, Höhe, Überleben, Orientierung, Risikoeinschätzung, Nerven, Führung), jede von 1 bis 10 | Nur dieser eine Wert ändert sich. Je Fähigkeit eigene Prüfstrecken, auf denen sie zählen muss (Nerven bei Sturm, nach einem Sturz und ohne Seil, Überleben beim Festsitzen, Orientierung bei Nebel). Verglichen wird mit dem, was die Stufe im Konzept können soll. Die Skala ist nicht gleichmäßig, Elite macht Elite-Zahlen |
| 3 Eigenschaften | Alle Charakterzüge | Gleiches Können, einmal mit und einmal ohne den Zug, dazu das Gegenteil. Jeder Zug braucht mindestens eine Lage, in der man ihn merkt, ohne 1.000 Läufe zu zählen. Zwei Züge, die immer gleich ausgehen, sind ein Fund |
| 4 Gegenprobe | Alle Messberge und Ursachen noch einmal | Stufe 2 und 3 verschieben die Berge. Stimmt etwas nicht mehr, wird die Ursache gesucht und nicht an der Umwelt gedreht, bis es passt |

Für den World Mode heißen die Stufen (Auftraggeber, 31.12.2026): 1 Umwelt sind die Wirtschaft (Preise, Löhne, Geldgeber), Vereine, Staaten, Genehmigungen, wie viele Leute und Touren es gibt. 2 Fähigkeiten entscheiden, was man sich zutraut, wer einen mitnimmt und wer einen bezahlt, dazu wie schnell man lernt und verlernt. 3 Eigenschaften entscheiden, was man daraus macht (Ziele, Beziehungen, Geld, Wagnis, aufhören). 4 die ganze Welt über 50 Jahre.

**Bekannt:** Waghalsige, Sture und Ehrgeizige unterscheiden sich kaum (EICHEN-L: oben 55, 54, 54 von 100, Tote 1,35, 1,15, 1,38 von 100). Einschätzungsvermögen wirkt zu wenig (EICHEN-K, Punkt 7). Nerven und Überleben hat das Konzept an den Vergleichsrouten noch nicht geprüft.

**Vergleichsfall für Stufe 1, Broad Peak, 30. Juli 2026** (Quelle Wikipedia „2026 Broad Peak avalanche“, dazu Aljazeera und Climbing). Lawine gegen 9:30 Uhr auf rund 6.600 m zwischen Lager 2 und 3 auf dem Normalweg, Sturm am 18. Juli und vermutlich Neuschnee bis zum 29. Juli, zehn Leute am Hang, alle tot. Einer fiel rund 800 m, andere fast bis zum Fuß. Hubschrauber am nächsten Morgen, Suche auch zu Fuß. Breite und Auslöser sind nicht genannt. Im Spiel muss so etwas an diesem Hang nach so einem Wetter möglich sein, selten, aber mit der ganzen Gruppe, wenn sie zusammen quert. Heute kommt eine große Lawine dort gar nicht vor (`ZAHLEN_OFFEN.md`). Keine Namen ins Spiel.

**Vergleichsfall Teil der Gruppe, Shishapangma, 24. September 2014** (Quellen pistehors.com, wildsnow.com, NDR Film 2026). Gegen 6:55 Uhr auf 7.900 m, fünf Leute im tiefen Neuschnee im offenen Hang statt näher am Grat. Drei wurden rund 600 m mitgerissen, zwei davon starben, die beiden oben wurden nicht erfasst. Der Überlebende lag obenauf, schwer am Kopf verletzt, und brauchte sechs Stunden für 400 m bis zum Lager. Hilfe erreichte ihn erst im Lager 3, in dem er eine Nacht allein lag. Passt zu Merkliste 44.

## Vorgemerkt am 01.01.2027 für die Runde nach EICHEN-M: Warum Expeditionen scheitern (Auftraggeber)

**Beobachtung des Betreuers,** Annapurna, 40 Expeditionen: 93 % der Teams oben, 71 % der Leute (echt 24), 7,96 Tote von 100 (echt 4). Nur drei scheiterten, im Schnitt 4,2 Gipfelversuche je Expedition. 18 Tage wurde auf Wetter gewartet, **0 Tage wegen der Verhältnisse.** 48 % der Expeditionen haben Tote, und 89 % von denen kommen trotzdem oben an. Kleine Probe, aber deutlich: **Es gibt kaum jemand auf.**

**Zum Vergleich,** Himalayan Database, alle Berge in Nepal, vor 2000 (climbing-history.org, Termination Reasons): 1.774 von 3.630 Expeditionen kamen auf den Hauptgipfel. Gründe der übrigen: Wetter 507, Verhältnisse (Tiefschnee, Lawinen) 460, Route zu schwer oder zu wenig Erfahrung 207, Unfall 161, Krankheit, Erschöpfung oder Erfrierung 119, Nachschub 75, Zeit 41. Für die Achttausender allein kann die Verteilung anders sein.

**Was zu tun ist:** Woran gescheitert wird, ist ab jetzt ein eigenes Ziel neben Gipfeln und Toten. Zuerst klären, warum der Leiter nie wegen der Verhältnisse wartet oder heimgeht und warum nach Toten weitergemacht wird, obwohl die Regeln dazu gebaut sind. Keine feste Abbruchquote, die Abbrüche müssen aus Wetter, Schnee, Kraft, Vorräten, Zeit und Charakter kommen und für alle Berge gleich gelten. Danach erst an der Gefahr selbst drehen, sonst wird zweimal geeicht.

**Ergänzung (Auftraggeber, 01.01.2027):** Das gute Fenster hält oft nicht so lange wie angesagt. Man geht für vier gute Tage los, hat zwei gute und einen schlechten, der vierte wäre lebensgefährlich, also dreht man um.

Nachgesehen: Die Ungenauigkeit der Vorhersage ist gebaut (P80). Mit Radio stimmen am Himalaya 1990 vier angesagte gute Tage nur in rund 34 % der Fälle alle, 1970 in rund 19 %. Umgekehrt wird auch, es gibt ja 4,2 Versuche je Expedition. **Offen ist, was ein abgebrochener Versuch kostet.** Die Zahlen sehen danach aus, dass er fast nichts kostet: 19 Tage Angriff und 18 Tage Warten für 4,2 Versuche. Zu messen, je Versuch: wie viel Kraft und Form fehlt danach und wie lange, wie viele Vorräte in den oberen Lagern sind weg, ob Spur, Zelte und Seile nach dem Schneefall neu gemacht werden müssen, wie hoch die Lawinengefahr in den Tagen danach ist und ob der Leiter darauf wartet, ob jemand nach einem Versuch heimgeht, und ob die Saison dafür reicht. Erst wenn das stimmt, die Zahl der Versuche beurteilen.

**EICHEN-M, Teil 2 (Nachmeldung an S4e, 01.01.2027).** Zuerst die Bedingungen, dann die Reaktion, dann erst Gipfel und Tote. Nicht jeder dreht um: Waghalsige, Sture und Ehrgeizige gehen weiter und zahlen dafür öfter, Vorsichtige drehen früher um. Die Streuung soll aus dem Charakter kommen, nicht aus einer Quote.

**Gefunden im Programm (Betreuer, 01.01.2027, auf Frage des Auftraggebers, ob Spuren zu wenig anstrengt):** Auf Expeditionen rechnet die Kraft immer mit „knöcheltief, fertige Spur“, egal wie viel Schnee liegt. Stellen: `ExpeditionTag.cs` `Geht` (Zeile 177) und `Kraft` (Zeile 455), dazu die Planung in `SpielkernLeiten.cs` (Zeile 58). Nach dem Konzept kostet das Spuren je Stunde 9 (knietief) bis 11 (brusttief) für den Ersten, in der fertigen Spur 4 bis 5,5. Hier sind es immer 4. Auf der einzelnen Tour ist es richtig (`UnterwegsWurf.cs`, mit Platz in der Reihe). Vorschlag: die Expedition nimmt dieselbe Rechnung: Tiefe vom Tag, Spur vorhanden oder verschneit, vorn wechseln. Der Leiter plant mit derselben Zahl, sonst schickt er sie in etwas, das sie nicht schaffen. Zuerst messen, was es an Versuchen, Gipfeln und Toten ändert.

**Alte Flicken suchen (Auftraggeber, 01.01.2027):** Mehrmals wurde eine Mechanik verbogen, bis die Zahl am Ende passte, weil die wirkliche Ursache noch nicht bekannt war. Bestes Beispiel: `_gipfeltag` in den Daten (EICHEN-C, ANNAHME) macht den Gipfeltag pauschal länger und anstrengender, unter anderem „fürs Spuren“. Das war ein Ersatz für das fehlende Spuren. Wird das Spuren richtig gerechnet, zählt es sonst doppelt.

Regel für die nächste Runde, **vor** jedem Drehen: Alle 148 Stellen mit „EICHEN“ im Programm und die in den Daten in eine Tabelle: was geändert, warum, steht es im Konzept oder gibt es eine echte Quelle, oder war es nur, damit die Zahl passt. Was nur die Zahl passend macht, wird zurückgenommen, sobald die Ursache behoben ist. Erst danach neu messen und drehen.

**Noch ein Verdacht (Prüfer 8, 01.01.2027):** Über 6.800 m verlangt das Konzept zwei Ruhetage nach jeder Last, das Spiel gibt einen nach drei Lasten (offene Frage in `BERICHT_EICHEN_EVEREST.md`). Auch das macht die Höhe weniger anstrengend. Gehört in die Tabelle der alten Flicken.

## Nach EICHEN-M (Betreuer, 01.01.2027)

- **Flaschen, nachgesehen** (ExplorersWeb nach Himalayan Database, Leute auf dem Gipfel bis 1999, davon ohne Flaschen): Annapurna 96 von 107, Dhaulagiri 231 von 299, Makalu 96 von 156. Unsere Messung nahm immer Flaschen, an den kleineren Achttausendern war das die Ausnahme. Künftig in dieser Mischung messen, und die Expeditionen im Spiel sollen auch so wählen.
- **Spuren:** Der Fehler ist echt, ändert aber fast nichts. Trotzdem beheben.
- **Breite der Lawinen, entschieden (Auftraggeber, 01.01.2027, 15:16 Uhr):** Zuerst die richtige Breite herausfinden, dann **alle** Karten umbauen, dann eichen. Die Breite kommt aus echten Lawinen, nicht aus der Zahl der Toten. Heute sind 25, 75, 125 und 225 m eine ANNAHME. Erster Anhalt: SLF, Lawinengrößen, eine typische tödliche Lawine mittlerer Größe hat ein Schneebrett von rund 50 mal 80 m. Umbau als Weg B (nur Gefahren, Felder bleiben), geschätzt 5 bis 15 Stunden, Chat G1.
- **Nach dem ersten Gipfel, Vorschlag nach dem Hinweis des Auftraggebers („Mission erfolgreich, ab nach Hause“), angenommen (16:07 Uhr):** Es hängt daran, wem die Expedition gehört. Verein, Staat oder ein Geldgeber: Mit dem ersten Gipfel ist das Ziel erreicht, der Leiter bricht ab. Nur wer schon in den oberen Lagern steht und im selben guten Wetter noch kann, darf noch hinauf, ebenso wem ein Platz im Gipfelteam versprochen ist. Zahlende Gäste einer Firma: alle bekommen ihren Versuch. Freunde auf eigene Rechnung: jeder entscheidet selbst.

# EICHEN-N, zuerst Regeln (freigegeben, Auftraggeber, 01.01.2027, Chat S4e)

Reihenfolge: erst Bedingungen und Entscheidungen bauen, dann warten, bis G1 die Karten umgebaut hat und die Funde behoben sind, dann messen und drehen. In dieser Runde wird **keine Gefahr und kein Wert gedreht.** Grundlage ist `BERICHT_EICHEN_M.md`, Teil 2, Abschnitt 5.

1. **Nach dem ersten Gipfel** hängt es daran, wem die Expedition gehört. Verein, Staat, Geldgeber: Ziel erreicht, der Leiter bricht ab. Hinauf darf nur noch, wer schon in einem oberen Lager steht und im selben guten Wetter kann, und wem ein Gipfelplatz versprochen ist. Firma mit Gästen: jeder zahlende Gast bekommt seinen Versuch. Freunde auf eigene Rechnung: jeder entscheidet selbst, nach Ziel, Gefahr, Kraft, Vorräten und Charakter. Ist der Spieler Leiter, wird er gefragt, ist er Mitglied, erfährt er es und darf fragen. In der einzelnen Expedition des Prototyps gilt Freunde auf eigene Rechnung, ab 1985 am Everest auch Firmen, wie schon gebaut. Gibt es dort eine Wahl der Art, gilt die.
2. **Der Leiter prüft jeden Tag** den ganzen Weg, auch wenn alle Lager stehen, mit seinen vorhandenen Grenzen.
3. **Nach einem gescheiterten Versuch** wird jeder gefragt, ob er noch will. Vier Ruhetage nach einem Versuch gelten für jeden, der oben war.
4. **Charakter beim Einzelnen:** Vorsichtige, Ehrgeizige, Sture, Waghalsige müssen sich in ihren Entscheidungen unterscheiden, auch wenn sie nur Mitglied sind.
5. **Spuren** kostet Kraft wie auf der einzelnen Tour, auch die eigene Spur zählt. Der Ersatz dafür am Gipfeltag fliegt raus.
6. **Gipfelwind** gehört in die Vorhersage und den Blick des Leiters, mit derselben Ungenauigkeit.
7. **Kälte vorausrechnen,** überall, auch auf der einzelnen Tour.
8. **Lager:** nach dem Planen einmal zurückschauen, ob das untere noch nötig ist. Der Mindestabstand gilt auch für enge Plätze (Fund 8 von Prüfer 8).
9. **Flaschen:** Wer welche nimmt, hängt an Berg, Jahr und Ansicht der Leute. Anhalt bis 1999: Annapurna 96 von 107 Gipfel ohne, Dhaulagiri 231 von 299, Makalu 96 von 156. Everest war bis 1978 ohne undenkbar (P195).
10. **Rettung** holt nur, wer nicht selbst gehen kann. Nächte zum Anpassen gehören in die verabredete Rückkehr (Kilimandscharo).
11. **Verdursten und Verhungern im Lager** (Prüfer 1, F54, Anfrage 116): Wer noch gehen kann, steigt von selbst ab, das Vorspulen hält vorher an und fragt.
12. **Alte Flicken:** Tabelle aller Stellen mit „EICHEN“ im Programm und in den Daten: was, warum, Konzept oder echte Quelle, oder nur damit die Zahl passte. Noch nichts zurücknehmen außer Punkt 5, erst Vorschlag.
13. Danach eine Vergleichsmessung wie in EICHEN-M, mit und ohne Flaschen in der Mischung aus Punkt 9.

# EICHEN-O, aufräumen vor dem Eichen (Betreuer, 01.01.2027, 22:00, Chat S4e)

EICHEN-N ist angenommen. Gedreht wird weiter nichts, und gemessen wird erst, wenn G1 mit KARTEN-S 9 (Eisabbrüche) fertig ist.

1. **Fehlerliste Prototyp, Expedition.** In `BERICHT_REDPROTO.md` alle offenen Punkte mit „(S4e)“, dazu 64 und 85: 15 bis 20, 26, 41 bis 43, 64 bis 68, 85, 88, 89, 92. Punkt 74 macht WM-ZEIT. Was EICHEN-N schon erledigt hat (15, 17, 89), nur nachprüfen und eintragen. 65: Gründe nennen und vor dem Aufbruch warnen.
2. **Ohne Flasche, ab wann,** überall dieselbe Regel, in der Expedition und beim Planen: ab 8.400 m Höhe 8 und Ausdauer 8 (Konzept, Probe am Everest: 8 und 8 ist das Minimum, mit 9 eine sehr gute Chance), darunter Höhe 6 (ANNAHME). Die 9 war nach der Zahl gewählt.
3. **Flaschen nur für alle oder keinen** bleibt vorerst. **Vorsichtige ganz oder gar nicht** bleibt.
4. **Schlafzeug prüfen.** Beim Packen und vor dem Losgehen fragt sich jeder, ob das Schlafzeug für die Nächte auf der Route reicht (Cassin zu zweit). Gilt für alle Touren.
5. **Messen wie in echt.** Die Messung in EICHEN-N lief ganz als „Freunde“. Gegenprobe des Betreuers mit den Karten von 21:00 Uhr, je 150 Expeditionen, Flaschen gemischt, Leute oben und Tote (alle) von 100, Freunde gegen Auftraggeber: Annapurna 30 und 17 oben, 13,1 und 9,2 tot. Cho Oyu 59 und 24 oben, 2,2 und 0,6 tot. Manaslu 14 und 9 oben, 9,5 und 9,1 tot. Wem die Expedition gehört, ist also ein großer Hebel. Baue eine Mischung für die Messung, die aus der Zusammenstellung des World Mode kommt (wie viele Fahrten an Achttausendern gehören dort in welchem Jahrzehnt wem), nicht von Hand gewählt, und lege daneben, zu welchen Jahren die echten Zahlen gehören.
6. **Flicken 1 bis 5, 9 bis 12 und 14** so vorbereiten, dass jeder einzeln an und aus geht, nur zum Messen (`--setze` reicht, wenn es das schon kann). Noch nichts herausnehmen.
7. **Rote Prüfungen:** `Zufällige Klicks mit Spielstand` (alter Ort der Datei) und die Zeitgrenze beim Lesen der Blätter in Ordnung bringen. Die zwei am Eiger erst nach KARTEN-S 9 ansehen.

Danach der nächste Schritt, eigener Auftrag: neue Karten messen, Flicken herausnehmen, messen, drehen.
Bericht `spiel/BERICHT_EICHEN_O.md`.

# EICHEN-P, Flaschen für jeden einzeln (Auftraggeber, 01.01.2027, 22:20, Chat S4e, nach EICHEN-O, vor der großen Messung)

Ersetzt in EICHEN-O die Punkte 2 und 3 zu den Flaschen.

1. **Gemischte Teams gehen.** Jeder entscheidet für sich, auch der Spieler. Der Leiter plant Flaschen und Lasten für die, die welche nehmen. Er kann es jemandem ausreden oder verbieten, nach seinem Charakter und dem Vertrauen.
2. **Wer ohne geht,** geht möglichst mit anderen ohne in einer Seilschaft, weil das Tempo sonst nicht passt. Ob er im Notfall eine Flasche bekommt, hängt daran, ob oben eine übrig ist.
3. **Ab wann jemand ohne geht.** Untergrenze ab 8.400 m ist Höhe 8 und Ausdauer 8 (Konzept), darunter Höhe 6 (ANNAHME). Die Untergrenze ist nicht die sichere Seite: Mit 8 kommen laut Probe im Konzept 74 von 100 heil zurück, mit 9 sind es 93. Jeder vergleicht dieses Risiko mit der eigenen Grenze aus seinem Charakter. Waghalsige gehen schon mit 8, die meisten erst mit 9, Vorsichtige nehmen auch dann eher die Flasche. Kein eigener neuer Wert dafür, es gelten die vorhandenen Grenzen. In der Expedition und beim Planen dieselbe Regel.

# Neu aufgeteilt (Auftraggeber, 01.01.2027, 23:15): S4e macht nur noch das Eichen

EICHEN-O und EICHEN-P lagen ganz bei S4e, deshalb wartete alles auf ihn. Jetzt drei Chats nebeneinander:

| Chat | Was | Stellen |
|---|---|---|
| **S4e** | EICHEN-O Punkt 5, 6 und 7, dann EICHEN-Q | Messung, Zahlen in `daten/`, Gefahren |
| **S4c** | EICHEN-P (Flaschen für jeden einzeln), dazu Punkt 4 (Schlafzeug) und aus der Fehlerliste 64, 66 und 85 (Packen, Flaschen, Zahl der Lager) | `Flaschenwahl`, `Lager/`, Plan, Packen |
| **5G** | EICHEN-O Punkt 1 ohne 64, 66 und 85: 15 bis 20, 26, 41 bis 43, 65, 67, 68, 88, 89, 92 | `Leiten/ExpeditionLager`, `ExpeditionNot`, `ExpeditionTag`, `ExpeditionMorgen`, Seiten der Expedition |

Hat S4e von Punkt 1, 2 oder 4 schon etwas gebaut, lädt er es zuerst hoch und schreibt in `BRUECKE.md`, was erledigt ist. Das machen die anderen dann nicht noch einmal.

# EICHEN-Q, eichen (Chat S4e)

Die Karten sind fertig bis auf den Manaslu (G1, KARTEN-S 10). Gleich anfangen mit allem, was nicht an Flaschen hängt.

1. **Einzelne Touren zuerst:** Nose, Eiger (Nordwand, Westflanke, Mittellegi), Mont Blanc, Rainier, Mount Cook, Matterhorn, Kilimandscharo, Cassin, Denali. Neue Karten messen, dann die Flicken 1 bis 5, 9 bis 12 und 14 **einzeln** herausnehmen und nach jedem messen. Was ohne Flicken stimmt, bleibt draußen. Was danebenliegt: erst die Ursache suchen, dann erst eine Zahl drehen, und nur eine, die als Annahme geführt ist, mit echtem Vergleichswert und Quelle.
2. **Flicken 1 (Eis nur 0,4 mal)** fällt weg, seit KARTEN-S 9 rechnet das die Karte selbst.
3. **Dann die Achttausender** mit der echten Mischung aus Punkt 5, zuerst ohne den Teil mit gemischten Teams. Sobald S4c fertig ist, noch einmal messen.
4. **Jahrzehnte:** dieselben Expeditionen 1970, 1985 und 2015. Die Toten müssen spürbar sinken, ohne dass es dafür einen eigenen Wert gibt.
5. **Ziele** je Berg mit Jahren, aus denen die echte Zahl stammt. Am Everest sterben zurzeit eher zu wenige (0,8 statt 2,2 Mitglieder von 100), am Manaslu zu viele (9,4 statt 2,9).
6. **Nie** den Zielwert durch eine Regel nur für einen Berg treffen.
7. Nach jeder Runde Tabelle hochladen: was geändert, warum, vorher, nachher.

Bericht `spiel/BERICHT_EICHEN_Q.md`.

**Übergabe (23:18 Uhr):** S4e hatte EICHEN-O schon angefangen und lädt seinen Stand hoch. S4c und 5G beginnen sofort mit Lesen und Nachstellen und ändern Programmstellen erst, wenn in `BRUECKE.md` steht, was S4e erledigt hat. Steht dort nach einer Stunde noch nichts, fangen sie mit dem an, was auf main sichtbar offen ist.

S4c: Bericht `spiel/BERICHT_EICHEN_P.md`. 5G: Bericht `spiel/BERICHT_FIX14_C.md`.

# EICHEN-R, Verhalten bei Lawinengefahr (Betreuer, 02.01.2027, 0:50, Chat S4c nach EICHEN-P, S4e baut es nicht)

Aus KARTEN-S 10 (Abschnitt 5 und 6 in `KARTEN_STELLEN.md`): Die Leute schätzen die Gefahr richtig und gehen trotzdem. Vor den Achttausendern fertig.

1. **Auf Anweisung des Leiters** lehnt erst ab, wer rund 20 Punkte über der eigenen Grenze liegt. Im Konzept nachsehen, was gilt (P170, P178), und danach bauen. Ein Vorsichtiger darf nicht wegen eines Auftrags in 5 % Gefahr gehen.
2. **Der Leiter prüft den Weg auch bei schlechtem Wetter und frischem Schnee** (`ZuGefaehrlich`, `WegZuGefaehrlich` heute nur bei gutem Wetter).
3. **Beim Abstieg** wird gefragt: warten oder gehen. Wer oben nichts mehr zu essen hat, geht trotzdem.
4. **Im Lager:** Bei viel Neuschnee prüft der Leiter, ob das Lager in der Bahn liegt, und räumt es, bevor es zu gefährlich wird. Der Spieler als Leiter wird gefragt, als Mitglied darf er selbst gehen.
5. **Anpassen** nicht, wenn die Runde durch einen gefährlichen Hang führt.
6. Dieselben Grenzen wie überall, kein neuer Wert, keine Regel nur für einen Berg. Bericht `spiel/BERICHT_EICHEN_R.md`, Messung Manaslu, Annapurna, Dhaulagiri vorher und nachher.

# EICHEN-S, geteilt (Betreuer, 02.01.2027, 10:50, Chat S4e)

Entscheidung des Auftraggebers: **Der Prototyp wird erst geeicht, wenn alles andere am Prototyp erledigt ist. Der World Mode erst, wenn alles am World Mode und das Eichen des Prototyps fertig sind.** EICHEN-Q ist angenommen.

## S1 Ursachen, jetzt. Nur bauen, keine Werte drehen
1. **Plan mit dem üblichen Wind der Jahreszeit** statt einem einzigen guten Tag (Vorschlag G1, `BERICHT_WETTER.md`).
2. **Geführte Gruppen:** Ist ein Führer dabei, geht der Kranke mit ihm oder einem Helfer hinunter und der Rest weiter. Gilt überall, nicht nur am Kilimandscharo.
3. **Jahrzehnte, Ursache:** Je Mitglied 45 Wege durch die Gefahr, 1970 wie 2015. Zählen, wer diese Wege geht. Nachsehen, was das Konzept zu Zahl und Aufgaben der Hochträger, zu Gästen von Firmen und zu Stilen je Jahr sagt. Was dort steht und im Spiel fehlt, bauen. Was im Konzept fehlt, als Vorschlag in den Bericht.
4. **Aus RED (`BERICHT_REDWM_5.md` F4, F5, F6):** An der Nordwand ist es besser, Haken daheim zu lassen. Waghalsige sterben am Eiger seltener und kommen am Everest seltener hinauf. Ursache suchen und beheben.
5. **Zu jeder echten Zahl die Jahre** in `EICHEN_ECHTE_ZAHLEN_v2.md` nachtragen, soweit die Quelle dort es hergibt.
6. **Schlussmessung vorbereiten:** Liste der Berge und Jahre, Befehle in Stücken unter 20 Minuten, damit S2 sofort starten kann.

Kurze Läufe sind nur erlaubt, um zu sehen, ob eine Änderung wirkt. Bericht `spiel/BERICHT_EICHEN_S1.md`.

## S2 Eichen, erst nach Freigabe durch den Betreuer
Bedingung: S1, FIX-15 D (5G), KARTEN-S 11 (G1), STABIL (5H) und die Texte des Prototyps (TEXTE 2, Punkte 1 bis 3) sind abgenommen, die kurze Nachkontrolle ist durch.
Dann alle Berge messen, Steine, Spalten (Flicken 5), Dhaulagiri, Cho Oyu, Manaslu, Matterhorn, Mount Cook, Kilimandscharo, danach 1970, 1985 und 2015.

Zu den Fragen aus EICHEN-Q: 1 wie Punkt 3, 2 ja, 3 macht WM-LEUTE, 4 wie vorgeschlagen.

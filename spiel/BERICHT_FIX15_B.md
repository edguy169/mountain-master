# FIX-15 Teil B, was auf Touren beim Spieler nicht ankommt (Chat 5H, 02.01.2027)

Alle elf Punkte sind gebaut. Wer nichts ändert, spielt wie vorher, außer bei F8, F10, F28 und F31, weil dort das Spiel selbst falsch rechnete oder anzeigte.

## Je Nummer ein Satz

- **F26:** Vor einer neuen Kletterstelle und nach einem Fehlversuch kann der Spieler wählen, wer vorsteigt, vorgeschlagen ist der, den das Spiel auch heute nimmt.
- **F27:** An Engstellen wird der Spieler gefragt, ob er vorbeilässt oder überholt.
- **F2:** Haben die Begleiter beim Planen einen eigenen Weg, steht ihr Gegenvorschlag als Antwort zur Wahl.
- **F5:** Nach einer gescheiterten Tour bietet der Bericht die Änderungen in der Reihenfolge des Konzepts an, ein Klick plant die Tour neu.
- **F10:** Beim Umkehren steht jetzt die Dauer dabei, und eine Szene hat höchstens vier Sätze.
- **F29:** Bei der Wahl des Abstiegs steht zu jedem Weg, wie gefährlich der Kletterer ihn findet, und der sicherste ihm bekannte ist markiert.
- **F28:** Schwache andere Teams, die die ganze Route durch die Wand nicht schaffen, nehmen eine kurze Route und seilen ab.
- **F12:** Auch weit entfernte Teams, die oben ankommen, finden Verschollene auf ihrer Route.
- **F8:** Nach bewölkter Nacht, Nebel, Neuschnee oder Regen friert der Schnee nicht hart.
- **F31:** Ehrgeizige (großes Ziel), Abenteuerlustige (Neuland) und Sture (mehr als die Hälfte geschafft) sichern knapper, mit denselben Werten wie bei der Gefahrengrenze.
- **F7:** Auf der Seite Team stellt man um, ob beim Würfeln die Stufe zur Route passt (wie bisher) oder fest die eingestellte gilt.

## Beim Nachsuchen gefunden, nicht gebaut

Vorschlag jeweils rechts.

| Stelle | Vorschlag |
|---|---|
| Ruhetage, Rückschlag, Fährt hin und Erst erkunden beim Umplanen werden weiter von niemandem gerufen (gehörte im Fund F5 mit dazu, im Auftrag stand nur die Reihenfolge) | eigener kleiner Auftrag |
| Die Rivalen in der Karriere nehmen in der Wand keine kurze Route (F28) | so lassen, sie wollen genau die Route des Spielers |
| Weit entfernte Rivalen in der Karriere finden keine Verschollenen (F12) | beim nächsten Ausbau der Karriere mitnehmen |
| In der groben Fernrechnung der Karriere wirken Ehrgeiz, Abenteuerlust und Sturheit nicht (F31) | so lassen, die Werte sind dort nicht spürbar |
| Am Start einer Tour fällt die Beschreibung der ersten Stelle weg, weil Aufbruch und Einstieg im Rang davor stehen und nur vier Sätze passen (F10) | den Satz zum Aufbruch weichen lassen |
| Sehr kalte, aber bewölkte Nächte gelten auch als schlecht gefroren (F8) | so lassen, bis jemand eine Gradzahl nennt |

## Beim Gesamtlauf aufgefallen und behoben

- Nach einem Abenteuer ließ sich der Bericht nicht anzeigen (mein Fehler bei F5).
- War der Spieler selbst der Schwächste am Seil, sollte er etwas sagen, wofür es keinen Satz gibt. Jetzt schweigt er, wie bisher auch zu sehen.
- Der Satz "The sky opens in the west" kommt nur noch bei klarem Himmel (Hinweis an TEXTE in der Brücke).

## Geändert an alten Prüfungen

- `Weich_nach_Uhrzeit_und_hart_nach_zwei_Stunden_Frost` zählte auch bewölkte Nächte als Frostnächte. Sie zählt jetzt nur klare.
- `F31_F80_F82_F98_F121_Szenen_ganzer_Touren` und `Neue_Texte_laufen_auf_ganzen_Touren` laufen über mehr Touren (60 statt 24, 10 statt 3), weil bei kürzeren Szenen seltene Sätze seltener vorkommen.

## Prüfungen

Je Gruppe eine feste Prüfung in `kern.tests/Fix15/`, die vorher rot war (`TourenFix15Tests`, `EngstelleFix15Tests`, `PlanenFix15Tests`, `AnzeigeFix15Tests`, `WeltFix15Tests`).

Ein Gesamtlauf über alle 263 Gruppen, in Teilen. Acht Gruppen ging beim gleichzeitigen Laufen der Speicher aus, sie liefen danach einzeln. Die roten Prüfungen habe ich auf einer Kopie ohne meine Änderungen wiederholt. Was dort grün war, ist hier behoben und einzeln nachgeprüft, kein zweiter Gesamtlauf.

**41 Prüfungen sind auch ohne meine Änderungen rot.** Die wichtigsten davon:

- **Absturz:** `ZwillingTests.Nach_dem_Laden_geht_die_Tour_gleich_weiter` und die für die Expedition. Bei der Tour bricht eine Wahl am Berg mit einem Programmfehler ab (`Entscheidung.Stimme`). Mit dem zuletzt zusammengeführten Stand trifft die Prüfung die Stelle nicht mehr, behoben ist sie nicht.
- Nach dem Zusammenführen neu rot: `F30_F31_F62_Knoepfe_sagen_etwas` (an der Westflanke zweimal "warten"), vorher bei mir grün. In der Brücke vermerkt.
- `SeitenTests.Tausende_zufaellige_Klicks...` ist nur noch wegen zu langsamer Klicks rot (Team weiter und Team würfeln über 0,2 Sekunden).

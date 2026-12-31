# Bericht RED5, Gegenprüfung (Prüfer 6)

## Für den Auftraggeber

Sieben Prüfer haben **159 Funde** gemeldet. Ich habe sie nachgeprüft, Doppeltes zusammengelegt und 6 gestrichen. Am Spiel wurde nichts geändert.

| Schwere | Bedeutet | Einträge | davon nachgespielt | davon nur gelesen |
|---|---|---|---|---|
| A | Absturz, kaputter Stand oder klar falsches Ergebnis | 20 | 20 | 0 |
| B | Regel fehlt, wirkt nicht oder du wirst übergangen | 54 | 47 | 7 |
| C | klein | 58 | 33 | 25 |

21 Nummern waren doppelt und stecken jetzt in einem gemeinsamen Eintrag. Übrig sind 132 Einträge. Kein Fund hat sich als sachlich falsch erwiesen. Zwei ließen sich nicht nachstellen, vier hattest du schon entschieden.

**Das Schlimmste in einfachen Worten**

1. **Deine Wahl zählt nicht.** Du sagst „umkehren“ und steigst weiter. Allein mit Seil kletterst du plötzlich ohne.
2. **Deine Figur ist anders als die anderen.** Sie wird nie schneeblind, dreht am Gipfeltag nie um, übernachtet nicht von selbst in der Wand und hat im Abenteuer mehr Auswahl.
3. **Gipfel und Höhen stimmen nicht.** Du hast den Berg, obwohl du weit darunter warst. Du warst oben und bekommst nichts. Die größte erreichte Höhe ist oft erfunden.
4. **Dinge verschwinden.** Lager und Vorräte beim Routenwechsel, offene Fragen nach dem Laden, Retter, die dich finden und nie kommen.
5. **Ein paar harte Fehler.** Eine kaputte Abenteuerdatei verhindert den Start. Fixseile altern viel zu langsam. Die Einheiten sind auf Englisch vertauscht beschriftet. An engen Stellen stehen Teams für immer.

**Womit ich anfangen würde.** Zuerst die Einträge zu deiner Figur (ein gemeinsames Muster, das Programm fragt „ist der Spieler dabei“ statt „wird er gefragt“). Danach Gipfel und Höhen, dann alles rund um Laden und Routenwechsel.

**Was offen bleibt.** Die 40 absichtlich eingebauten Fehler zur Kontrolle der Prüfungen habe ich laut Auftrag nicht gemacht. Deutsche Bergtexte gibt es noch nicht. Mehr dazu am Ende, dort stehen auch deine offenen Entscheidungen.


## Liste zum Beheben

Eine Zahl hinter einem Dateinamen ist die Zeile. Die meisten Pfade beginnen in `spiel/kern`, Texte in `spiel/texte`, Seiten in `spiel/oberflaeche`, Daten in `spiel/daten`. Beleg „nachgespielt“ heißt selbst laufen lassen oder gezählt, „nur gelesen“ heißt im Programm geprüft, aber nicht am laufenden Spiel gezeigt. Die alten Nummern heißen P1 bis P8 nach dem Prüfer, die Befehle stehen in seinem Bericht und in `spiel/red5/d/ergebnisse.md`.


### Schwere A

#### 1. Umkehren wird übergangen
- **Spieler** Er wählt „Turn back“ und steigt trotzdem weiter hinauf. Sagt der Partner nein, fragt niemand nach, die Tour endet oder die Seilschaft teilt sich.
- **Ursache** `Entscheiden/Entscheidung.cs` 233 bis 258, `Aufloesen`.
- **Wo noch** Jede Bergtour zu zweit oder mehr, im Aufstieg und Abstieg (`BergtourEntscheiden.cs` 329). Im Abenteuer nicht (53 mal Umkehren, 0 übergangen).
- **Vorschlag** Die Wahl gilt für den Wählenden immer. Weigern sich andere, wird vor dem Teilen oder Weitergehen gefragt.
- **Alt** P1-41, P1-5 · nachgespielt, zu mehreren 24 von 59 danach höher, allein 0 von 67

#### 2. Retter beim ersten Schritt
- **Spieler** Er wartet Tage auf Wetter, geht los und liest sofort, dass die Retter ihn suchen und gefunden haben.
- **Ursache** `BergtourSpaehen.cs` 49 (`WarteUnten`) zählt die Wartetage, verschiebt aber den Beginn nicht. `BergtourSuche.cs` 14 bis 16 rechnet vom alten Beginn.
- **Wo noch** Vom selben Beginn rechnen auch `BergtourZeit.cs` 27 (wach seit), `Bergtour.cs` 142 (Höchstdauer), `BergtourSchlafen.cs` 20 und 90 (nur gelesen).
- **Vorschlag** Beginn auf den Tag des Losgehens setzen.
- **Alt** P1-42 · nachgespielt, Eiger nach 5 Wartetagen 2 von 6, nach 0 bis 4 Tagen 0

#### 3. Gekürzte oder eigene Route führt beim Abstieg nach oben
- **Spieler** Die Route endet mitten am Berg, und „Abstieg“ führt erst hinauf.
- **Ursache** `SpielkernTour.cs` 26 bis 36 (`Hinueber`) nimmt nur die höchste Stelle des leichten Wegs.
- **Wo noch** Routenwechsel unterwegs und Start mit selbst gemalter Linie nutzen dieselbe Stelle.
- **Vorschlag** Kürzesten Weg nach unten unter allen erreichbaren Stellen nehmen, auch den eigenen Weg zurück.
- **Alt** P1-1 · nachgespielt, 2 von rund 9 Umplanungen

#### 4. Allein mit Seil wird ohne Frage frei geklettert
- **Spieler** Mit Seil, Gepäck und „Free climbing No“ heißt es mitten in der Wand, er klettere ohne alles.
- **Ursache** `Vorausschau.cs` 214 bis 216.
- **Wo noch** Jede Tour allein mit Seil.
- **Vorschlag** In steilem, schwerem Gelände ohne Seil nur bei gewähltem Stil oder nach Rückfrage.
- **Alt** P1-2 · nachgespielt, 10 von 10, Nose 40 von 40 Stücke ohne Seil

#### 5. Höchster Punkt ist erfunden
- **Spieler** Niemand war über Lager 5, im Bericht steht eine viel größere Höhe. Gezeigt wird das höchste geplante oder aufgebaute Lager.
- **Ursache** `SpielwerteExpedition.cs` 323, `Leiten/Expedition.cs` 133.
- **Wo noch** Dieselbe Rechnung in `SpielwerteExpedition.cs` 164 und `SpielwerteWand.cs` 64.
- **Vorschlag** Die höchste wirklich betretene Stelle mitschreiben und zeigen.
- **Alt** P1-44, P8-F2 · nachgespielt, von 100 Läufen 64 zu hoch, 53 zu niedrig

#### 6. Einheiten falsch beschriftet
- **Spieler** Die Einstellung sagt Fuß, gezeigt werden Meter, und umgekehrt.
- **Ursache** `texte/en.json` 451 und 452 sind vertauscht (Wirkung in `Drueber.cs` 112).
- **Wo noch** Nur Englisch, `de.json` ist richtig.
- **Vorschlag** Die zwei Texte tauschen.
- **Alt** P1-45 · nachgespielt, Text gegen Wirkung

#### 7. Abgespaltene Gruppe verliert ihren Zustand
- **Spieler** Wer sich beim Abstieg trennt, steht am Abend wieder oben. Im Abenteuer kennt, wer allein weitergeht, den Weg plötzlich wieder.
- **Ursache** `BergtourEntscheiden.cs` 387 bis 397 (`Spalte`) und `AbenteuerEntscheiden.cs` (`Trenne`) nehmen nicht alle Angaben mit.
- **Wo noch** Verloren gehen auch Umkehrzeit, halbe Rationen, nur hin, nur hinunter, Gipfeltag, schaut oben, im Abenteuer verirrt und Kamele. Aufrufer `BergtourAndere.cs` 70, `BergtourEntscheiden.cs` 336, `BergtourNotfall.cs` 129 und 444.
- **Vorschlag** Die neue Gruppe übernimmt alle Angaben der alten.
- **Alt** P3-F1, P3-F8 · nachgespielt, erzwungen 10 von 10 falsch, im Spiel 4 Trennungen in 379 Etappen

#### 8. Routenwechsel in der Expedition löscht Lager und Vorräte
- **Spieler** Nach „andere Route“ sind Lager am Berg samt Inhalt weg, Leute stehen woanders.
- **Ursache** `Leiten/Expedition.cs` 103 bis 110 (`Umstellen`).
- **Wo noch** Dieselbe Funktion in der Krise (`ExpeditionMorgen.cs` 159) und in `SpielkernLeiten.cs` 173.
- **Vorschlag** Alte Lager bleiben mit Inhalt stehen und sind beim Zurückwechseln wieder da.
- **Alt** P3-F9 · nachgespielt, 41 Wechsel, 26 mit Verlust

#### 9. Ab zwei Wartenden kommt an der engen Stelle keiner mehr weg
- **Spieler** Weitere Teams auf seiner Route stehen über einen Tag an derselben Stelle und kehren um.
- **Ursache** `Teams/Gemeinschaft.cs` 200 bis 219.
- **Wo noch** Jede Gruppe in der Nähe des Spielers, auch die vom Spiel hingeschickten.
- **Vorschlag** Nur die zählen, die früher da waren, bei Gleichstand die Teamnummer.
- **Alt** P4-F8 · nachgespielt, 3 Teams 10 von 30 oben statt 30

#### 10. Mit Spielerfigur fällt Übernachten und Umkehren weg
- **Spieler** Beim Überspringen schläft eine Seilschaft mit ihm nicht von allein in der Wand und kehrt nicht um.
- **Ursache** `BergtourSchlafen.cs` 17 und 82 fragen, ob ein Spieler dabei ist, statt ob er gefragt wird.
- **Wo noch** Gleiche Bauart in `ExpeditionTag.cs` 318 und `SpielkernSpaehen.cs` 37 (nur gelesen).
- **Vorschlag** Überall fragen, ob der Spieler hier wirklich gefragt wird.
- **Alt** P4-F1 · nachgespielt, Nose 1975 zu dritt, mit Spieler 173 mal oben, ohne 72

#### 11. Spielerfigur wird ohne Brille nie schneeblind
- **Spieler** Er verliert die Brille, liest die Warnung und merkt nie etwas.
- **Ursache** `BergtourHelfen.cs` 86.
- **Wo noch** In Expedition und Abenteuer verliert gar niemand die Brille (siehe Eintrag zu Brille und Handschuhen).
- **Vorschlag** Wirkung für alle rechnen, der Satz bleibt beim Spieler.
- **Alt** P4-F2 · nachgespielt, Spieler 0 von 120, andere 25

#### 12. Spielerfigur dreht beim Gipfelgang nie um
- **Spieler** Andere kehren um, wenn die Kraft nicht reicht. Er steigt ohne Frage und ohne Warnung weiter.
- **Ursache** `ExpeditionTag.cs` 282.
- **Wo noch** `ExpeditionTag.cs` 322 und `SpielkernLeiten.cs` 81 (nur gelesen). Weitere Sonderwege nur gelesen in `ExpeditionNot.cs` 30, 31, 49, `Expeditionsnot.cs` 91, `ExpeditionMorgen.cs` 56 und 59, `ExpeditionUmstand.cs` 25, `SpielkernLeiten.cs` 44.
- **Vorschlag** Die Einschätzung als Frage zeigen. Wird er nicht gefragt, entscheidet die Figur wie alle.
- **Alt** P4-F3 · nachgespielt, als Mitglied 29 Tote gegen 17 in 80 Expeditionen

#### 13. Gruppe mit Spielerfigur hat im Abenteuer mehr Auswahl
- **Spieler** Seine Gruppe darf früh Hilfe rufen, umkehren, pausieren. Gruppen ohne ihn nicht, sie sterben öfter.
- **Ursache** `AbenteuerEntscheiden.cs` 84 bis 97.
- **Wo noch** Zeile 26 derselben Datei (mit Spieler geht niemand von selbst zum Wasser).
- **Vorschlag** Für alle gleich regeln.
- **Alt** P4-F5 · nachgespielt, 400 Paare, Tote 30 ohne und 6 mit Spieler

#### 14. Weit unter dem Gipfel aufgehört zählt als bestiegen
- **Spieler** Kurze Route weit unter dem Gipfel, oben „Du warst oben“, Ansehen und Ruhm für den ganzen Berg.
- **Ursache** `Wert/Tourwertung.cs` und `Bergtour.cs` (`Angekommen`) setzen immer den Zielgipfel ein. Das Merkmal „endet unter dem Gipfel“ liest niemand.
- **Wo noch** 386 Routen enden mehr als 250 m unter dem Gipfel.
- **Vorschlag** Gleiche Regel wie bei Wandrouten, Route ja, Gipfel nein.
- **Alt** P5-E1 · nachgespielt, Eiger Wertung bei Ende 2683 m

#### 15. Oben gewesen, aber kein Gipfel und oft kein Ansehen
- **Spieler** Er klettert die Route ganz, im Bericht steht „eine Stelle auf 380 m“, bei vielen Felsen 0 Ansehen.
- **Ursache** `Entscheiden/Bergtour.cs` trägt den Gipfel nur ein, wenn das letzte Feld genau das Gipfelfeld ist. `Wert/Tourwertung.cs` sucht den Berg über die Höhe in der Gipfelliste.
- **Wo noch** 1344 Routen enden knapp neben dem Gipfel (289 Gipfel).
- **Vorschlag** Gipfel auch eintragen, wenn die Route ihn als Ziel hat und daneben endet. Wert über die Kennung des Ziels suchen.
- **Alt** P5-E5 · nachgespielt, Teufelsturm Ansehen 0

#### 16. Retter finden ihn, und niemand kommt
- **Spieler** „Die Retter haben dich lebend gefunden“, danach geschieht nichts mehr.
- **Ursache** `Notfall/BergtourSuche.cs` (`Vermissen`) handelt nach dem Finden nur, wenn schon ein Notfall läuft.
- **Wo noch** Alle Berge und alle Seilschaften.
- **Vorschlag** Wer gefunden wird und nicht selbst hinunterkommt, gilt sofort als Notfall.
- **Alt** P5-E14 · nachgespielt, 4 von 40 gefunden, alle 4 gestorben

#### 17. Nach dem Laden bricht der Routenwechsel
- **Spieler** Speichern und öffnen am Startpunkt, Route ändern, losgehen. Es kommt ein Fehler über ein unmögliches Datum.
- **Ursache** Der Tag der Tour wird nicht gespeichert (`Koerper/SpielkernKoerper.cs` 46 und 49, gesetzt `SpielkernTour.cs` 50, benutzt `Teams/SpielkernTeams.cs` 133).
- **Wo noch** `SpielwerteExpedition.cs` 96 liest ihn auch (Verdacht).
- **Vorschlag** Den Tag beim Aufbruch mitgeben, statt ihn nebenher zu merken.
- **Alt** P7-F1 · nachgespielt, mit Laden 4 von 4, ohne 0

#### 18. Offene Frage im Abenteuer beantwortet sich beim Öffnen
- **Spieler** Nach Speichern und Öffnen ist die Frage weg und ein Tag vergangen.
- **Ursache** `SpielwerteAbenteuer.cs` um 336 (`StelleFrageWieder`) rechnet neu.
- **Wo noch** `Entscheiden/Bergtour.cs` 132 rechnet auch neu, dort kein Unterschied gesehen. Expedition speichert ihre Fragen.
- **Vorschlag** Die offene Frage selbst speichern.
- **Alt** P7-F4 · nachgespielt, 2 Fälle

#### 19. Fixseile altern je Monat statt je Woche
- **Spieler** Seile halten am Berg viel länger als vorgesehen.
- **Ursache** `Bewegung/Fixseile.cs` 94 teilt durch 30 statt 7. Die Prüfung `Fixseile_altern_und_reissen` ist rot.
- **Wo noch** Jede Expedition und Tour mit stehenden Seilen. Gekaufte Ausrüstung rechnet richtig.
- **Vorschlag** Durch 7 teilen.
- **Alt** P8-F21 · nachgespielt, erwartet 0,34, gemessen 0,08

#### 20. Eine kaputte Abenteuerdatei verhindert den Start
- **Spieler** Das Spiel startet gar nicht, die Meldung nennt keine Datei.
- **Ursache** `Abenteuer/Abenteuerkarte.cs` 105 bis 116 (`Liste`) liest ohne Auffangen. `SpielwerteAbenteuer.cs` 76 fängt zu spät.
- **Wo noch** Dieselbe Funktion liest die `index.json` der Karten. Bergkarten fangen Fehler selbst.
- **Vorschlag** Je Abenteuer auffangen und melden.
- **Alt** P8-F30 · nachgespielt, Gobi halb abgeschnitten, Start unmöglich


### Schwere B

#### 21. Abstieg über die Wand trotz leichtem Weg
- **Spieler** Nach der Nose seilt die Figur die Nose hinunter, ohne Frage.
- **Ursache** `Teams/SpielkernTeams.cs` 78 bis 85, der leichte Weg zählt nur bis 300 m Abstand.
- **Wo noch** 2085 Kletterrouten mit leichtem Weg auf 208 Karten, auch Snowdon Great Slab.
- **Vorschlag** Grenze anheben oder Ausstieg und leichten Weg verbinden.
- **Alt** P1-3 · nachgespielt, alle Bergkarten gezählt

#### 22. Wanderweg verlangt Klettern
- **Spieler** Auf der Zugspitze durchs Reintal heißt es „zu schwer“, mit Haken und Leitern im Rucksack.
- **Ursache** Gerechnet wird mit den Geländefeldern (`Welt/Gelaende.cs`), nicht mit dem Wert des Wegabschnitts.
- **Wo noch** 217 Routen mit Feldern ab 4 auf Wegabschnitten, davon 7 reine Wege.
- **Vorschlag** Auf Wegabschnitten die Feldwerte deckeln.
- **Alt** P1-4 · nachgespielt, 320 Karten gezählt

#### 23. Ein Klick kostet Tage
- **Spieler** „Go on, about 10 hours“, das nächste Bild kommt 47 Stunden später.
- **Ursache** `Entscheiden/Bergtour.cs` 149, Zusammenbruch ruht bis zu 6 mal 8 Stunden ohne Halt.
- **Wo noch** Jede Tour mit Zusammenbruch.
- **Vorschlag** Vor einer Nacht oder langen Pause anhalten und fragen.
- **Alt** P1-15 · nachgespielt, 11 von 91 Klicks

#### 24. Ansehen und Zurück ändert die Planung
- **Spieler** Er schaut eine andere Route an, tippt „Back“ und hat bei seiner Route keine Nächte mehr.
- **Ursache** `Seiten/Spiel/SpielwertePacken.cs` 36 schreibt Nächte und Packliste schon beim Ansehen.
- **Wo noch** Gleiche Art beim Stil (Gruppe weg) und beim Profil ansehen (macht älter), beide eigene Einträge.
- **Vorschlag** Erst beim Bestätigen übernehmen.
- **Alt** P1-16 · nachgespielt, 3 von 3

#### 25. Alleingang ohne Seil startet um Mitternacht
- **Spieler** Start um 0 oder 1 Uhr ohne Frage.
- **Ursache** Siehe offene Entscheidung zur Startzeit.
- **Wo noch** Alle Alleingänge ohne Seil.
- **Vorschlag** Start bei Dämmerung.
- **Alt** P1-17 · nachgespielt, 6 von 6

#### 26. Vorspulen verschluckt den Gipfelerfolg
- **Spieler** „Until something happens“ springt darüber, der Funkspruch zum Gipfel erscheint nie.
- **Ursache** `Leiten/ExpeditionLager.cs` 266 bis 285, ein Gipfel ist kein Haltegrund, gezeigt wird nur der letzte Tag.
- **Wo noch** Alle Meldungen übersprungener Tage, auch bei „1 week“ (gleiche Schleife).
- **Vorschlag** Beim Gipfel anhalten oder alle Meldungen der Tage zeigen.
- **Alt** P1-27 · nachgespielt, gleiches Spiel, Tag für Tag 1 Funkspruch, vorgespult 0

#### 27. Meldungen ohne Namen und Lager
- **Spieler** „Someone has died“, „A camp is gone“, ohne wer und wo.
- **Ursache** `SpielwerteExpedition.cs` 114 und die Sätze `expedition.halt_…` in `en.json` (um 1299).
- **Wo noch** Alle Haltemeldungen der Expedition (Tod, krank, Gruppe zurück, Lager weg).
- **Vorschlag** Namen und Lager einsetzen.
- **Alt** P1-28, P1-32, P1-39 · nachgespielt, 2 mal

#### 28. Hochlager auf dem Gipfel
- **Spieler** Camp 8 steht auf 8117 m, so hoch wie der Nanga Parbat.
- **Ursache** `Leiten/Expeditionskarte.cs` 273, das Zelt neben der Linie darf auf das Gipfelfeld.
- **Wo noch** Jede Route, bei der der Gipfel Nachbar der letzten Felder ist. Bei Everest, K2, Manaslu, Dhaulagiri nicht gesehen.
- **Vorschlag** Gipfelfeld für Lager sperren.
- **Alt** P1-29 · nachgespielt, Lagerfeld gleich Gipfelfeld

#### 29. Gipfelgruppe besteht nur aus ihm und steht still
- **Spieler** „Nobody else is coming“, obwohl alle ausgeruht sind, dann wochenlang „die Gipfelgruppe ist unterwegs“.
- **Ursache** `Leiten/ExpeditionMorgen.cs` 182, ist gerade nur der Leiter bereit, gilt das als niemand. Genaue Stelle des Stillstands offen (`GipfelAuftraege`).
- **Wo noch** Jede Expedition, in der der Leiter früher bereit ist als die anderen.
- **Vorschlag** Warten, bis andere bereit sind, und nur dann fragen, wenn niemand bereit werden kann.
- **Alt** P1-30 · nachgespielt, 62 Tage, dann Zeit um

#### 30. Essensanzeige führt in die Irre
- **Spieler** „Food 911 days“ in einer Expedition von 88 Tagen, gleichzeitig halbe Rationen.
- **Ursache** `Leiten/ExpeditionLager.cs` 14 teilt den Vorrat durch die Leute, die gerade dort sind.
- **Wo noch** Jede Expedition und jedes Lager in der Liste.
- **Vorschlag** Tage für die ganze Mannschaft rechnen.
- **Alt** P1-31 · nachgespielt, 114, 106, 489, 243, 478 Tage

#### 31. Notfall ohne Not
- **Spieler** Rote Meldung mit Hilferuf, darunter Sätze über eine nette Begegnung. Wem man helfen soll, steht nirgends.
- **Ursache** `Szenen/Szenenfolge.cs` 217 stellt nur den Ruf voran.
- **Wo noch** Jede Hilfefrage, wenn im selben Bild eine Begegnung gemeldet wird.
- **Vorschlag** Sagen, wer in Not ist, und die Begegnungssätze weglassen.
- **Alt** P1-46 · nur gelesen, zweimal nachgespielt, der Fall kam dabei nicht

#### 32. „Alles gepackt“ ohne Essen und Seil
- **Spieler** Nach der Warnung beim Packen steht am Start trotzdem „Everything is packed“, 16 Nächte, 0 Tage Essen.
- **Ursache** `SpielwerteExpedition.cs` 108 prüft nichts.
- **Wo noch** Jeder Start, auch allein.
- **Vorschlag** Am Start die Warnung wiederholen.
- **Alt** P1-47 · nachgespielt, Eiger, Essen 0 Tage

#### 33. Nach einer Woche am Berg steht „Dauer keine Stunde“
- **Spieler** Er biwakiert sechs Tage am Start und erfriert, im Bericht „less than an hour“ und „waited 6 days“.
- **Ursache** `Szenen/Tourende.cs` 44 bis 47, `Tour/Tourverlauf.cs` 133, die Dauer zählt erst ab Verlassen des Startfelds.
- **Wo noch** Jede Tour, die lange am Startfeld bleibt.
- **Vorschlag** Ab „Set out“ zählen.
- **Alt** P1-51 · nachgespielt, K2 im Dezember, genau so

#### 34. Abschlusskarte zeigt die ganze Strecke als gegangen
- **Spieler** Nach 12 von 767 km aufgegeben, die Linie ist bis zum Ziel durchgezogen.
- **Ursache** `oberflaeche/seiten_abenteuer.js` 35, `SpielwerteAbenteuer.cs` 298 und 331 geben keinen Standort mit.
- **Wo noch** Auch die Ortswahl vor der Reise.
- **Vorschlag** Nur bis zur weitesten Stelle durchziehen, Rest gestrichelt.
- **Alt** P1-54 · nur gelesen, Bedingung eindeutig

#### 35. Neben der Route und im Vorbeigehen lernt man nichts
- **Spieler** Auch nach vielen Touren kennt er die Stellen neben der Route und am Weg nicht.
- **Ursache** `Welt/Lernen.cs` (`Geklettert` 47, `Vorbeigehen` 60) wird nur aus der Karriere und aus Prüfungen gerufen.
- **Wo noch** `BergtourGehen.cs` 63 und `BergtourNotfall.cs` 368 nehmen die kurze Art, die Expedition merkt sich auch Geklettertes nicht.
- **Vorschlag** Die zwei Lernregeln dort aufrufen.
- **Alt** P2-F1, P8-F23 · nachgespielt, Felder daneben 0 Prozent in 4 Touren

#### 36. Als Mitglied keine eigenen Rechte
- **Spieler** Er kann nicht heimgehen, sich nicht zum Gipfel melden und wird nie gefragt.
- **Ursache** `ExpeditionLager.cs` 223 (`GehHeim`), `ExpeditionMorgen.cs` 275 (`MeldetSich`), 282 (`LehntAb`) ohne Aufrufer. 59 nimmt den Spieler vom Heimgehen aus.
- **Wo noch** `ExpeditionMorgen.cs` 121, Aussteigen nach Todesfall, gleiche Ausnahme.
- **Vorschlag** Drei Knöpfe auf der Expeditionsseite, beide Momente als Frage.
- **Alt** P2-F2, P4-F4 · nachgespielt, Seite hat keinen solchen Knopf

#### 37. „Selbst einteilen“ lässt sich nicht einschalten
- **Spieler** Er kann nie ganz selbst planen, die Figur schickt von selbst Leute zum Gipfel.
- **Ursache** `Leiten/Expedition.cs` 61, nur das Laden setzt den Schalter.
- **Wo noch** Alle Regeln dahinter (`ExpeditionMorgen.cs` 60, 170, 200, `Expedition.cs` 371) laufen nie.
- **Vorschlag** Umschalter auf die Expeditionsseite.
- **Alt** P2-F3 · nachgespielt, keine Seite hat den Schalter

#### 38. Seine Gruppe kehrt ohne Frage um
- **Spieler** Trotz „selbst entscheiden“ dreht die Seilschaft bei knappem Essen um.
- **Ursache** `Entscheiden/Bergtour.cs` 164 und `BergtourSchlafen.cs` 70 sehen nicht auf den Spieler.
- **Wo noch** Dieselbe Regel bei Toten und Lungenentzündung in der Gruppe.
- **Vorschlag** Als Frage mit Rat stellen.
- **Alt** P2-F5 · nachgespielt, Eiger 8 von 8

#### 39. Was nicht geht, verschwindet ohne Grund
- **Spieler** Trainieren, reden, erkunden sind mal da und mal nicht.
- **Ursache** `SpielwerteExpedition.cs` 228 zeigt nur Mögliches. Die 14 Sätze `expedition.grund_…` ruft keine Seite ab.
- **Wo noch** Ausschauen am Berg (Zeile 72), zehn Gründe beim Klettern (`Bewegungstexte.cs`). Richtig nur bei den Trittleitern.
- **Vorschlag** Alle Wahlen zeigen, die unmöglichen grau mit Grund.
- **Alt** P2-F6 · nur gelesen, 14 Sätze gezählt, 0 Abrufe

#### 40. Plan für die Sauerstoffflasche nicht wählbar
- **Spieler** Nie, Notfall, Gipfeltag oder ab Höhe lässt sich nicht einstellen.
- **Ursache** `BergtourSpeicher.cs` 40 ist die einzige Stelle, die den Plan setzt. `Entscheiden/Bergtour.cs` 87 und 163 lesen ihn.
- **Wo noch** Die Regeln Gipfeltag und ab Höhe kommen nie vor.
- **Vorschlag** Die Wahl beim Packen anbieten.
- **Alt** P2-F8 · nur gelesen, nur das Laden schreibt

#### 41. Liegengebliebenes Essen wird zu Zeltmaterial
- **Spieler** Was die Träger nicht schaffen, liegt als Depot und ist beim Holen nur noch Material, Essen und Flaschen sind weg.
- **Ursache** `Leiten/ExpeditionTag.cs` 86 bis 91 merkt sich nur ein Gewicht.
- **Wo noch** Nur dieses Depot. Das Umtragen ganzer Lager (`ExpeditionZelt.cs` 43) behält die Sorten.
- **Vorschlag** Essen, Flaschen, Material getrennt merken.
- **Alt** P3-F2, P7-F11 · nachgespielt, 105 kg, Material 45 auf 150

#### 42. Nach dem Laden fehlen offene Meldungen
- **Spieler** Aufbruch oder „jemand schaut mit dem Fernglas“ sind weg.
- **Ursache** `Entscheiden/BergtourSpeicher.cs` speichert `Ereignisse` nicht.
- **Wo noch** `Expedition.Ereignisse` ebenso nicht (beim Speichern bisher immer leer).
- **Vorschlag** Offene Meldungen mitspeichern.
- **Alt** P3-F3 · nachgespielt, anderer Text ab Klick 12

#### 43. Durch die Stile blättern löscht die Gruppe
- **Spieler** Ein Pfeil beim Stil und zurück, die Gruppe ist weg.
- **Ursache** `Seiten/Spiel/SpielwerteZiel.cs` (`SetzeStil`) ändert schon beim Anzeigen.
- **Wo noch** Gleicher Weg schaltet Flaschen und „frei“ um und verstellt die Hochträger.
- **Vorschlag** Erst beim Weitergehen anpassen.
- **Alt** P3-F5 · nachgespielt, 20 von 20

#### 44. Neue Tour erbt Bekanntschaften und Leiche der alten
- **Spieler** Frisch gewürfelte Leute gelten schon als Seilpartner.
- **Ursache** `Seiten/Spiel/Spielwerte.cs` (`NeueTour`) zählt wieder ab 1 und leert nicht alles.
- **Wo noch** Körper, Beziehungen, Linienbuch, Lagerbuch, Vermisste, Einsätze (`SpielkernFern.cs` leert sie richtig).
- **Vorschlag** Alles leeren, was an Nummern hängt.
- **Alt** P3-F7 · nachgespielt, 13 von 13

#### 45. Routenwechsel setzt Frist zurück und füllt Vorräte auf
- **Spieler** Im Basislager andere Route, die Zeit beginnt neu und es ist mehr Essen da.
- **Ursache** `Seiten/Spiel/SpielwerteRoute.cs` (`FertigGepackt`) startet eine neue Expedition, wenn am Berg nichts steht.
- **Wo noch** Gegenstück zum Eintrag über gelöschte Lager.
- **Vorschlag** Läuft schon eine Expedition, immer umbauen.
- **Alt** P3-F10 · nachgespielt, Tag 10 auf 0, Essen 107 auf 127

#### 46. Beim Tod fehlen Ort und Zeit
- **Spieler** Im Bericht steht nur Name und Ursache.
- **Ursache** `Szenen/Tourende.cs` und die zwei anderen Berichte.
- **Wo noch** Alle drei Berichtsarten.
- **Vorschlag** Ort, Tag, Uhrzeit dazu.
- **Alt** P3-F12 · nachgespielt, 60 Läufe

#### 47. Brille, Handschuhe, Schneeblindheit nur auf der Bergtour
- **Spieler** In Expedition und am Pol geht nie etwas verloren.
- **Ursache** Die Verluste werden nur in der Bergtour gerechnet.
- **Wo noch** Füße wärmen (`BergtourEreignisse.cs`) auch nur dort (Verdacht).
- **Vorschlag** An einer gemeinsamen Stelle für alle drei rechnen.
- **Alt** P4-F6 · nachgespielt, 400 Abenteuer und 60 Expeditionen, 0

#### 48. Zur Umkehrzeit rät das Spiel der eigenen Figur weiter
- **Spieler** Alle anderen halten sich an die Absprache, sein Rat heißt weitergehen.
- **Ursache** `BergtourEntscheiden.cs` 280 bis 289.
- **Wo noch** „Bei Gefahr fragen“ und der Knopf zum Überspringen nehmen denselben Rat.
- **Vorschlag** Absprache auch für die eigene Figur rechnen, Antwort ihm lassen.
- **Alt** P4-F10 · nachgespielt, Westflanke 7 Tote gegen 2

#### 49. Waghalsig ist sicherer als vorsichtig
- **Spieler** An der Nordwand sterben Waghalsige seltener, an der Nose kommen sie seltener hinauf.
- **Ursache** Tote vor allem beim Zurückgehen und durch Steine, der Rückzug ist gefährlicher als Weitergehen. Genaue Zeile offen.
- **Wo noch** Nordwand und Nose, Denali ohne Unterschied.
- **Vorschlag** Rückzug aus der Wand prüfen.
- **Alt** P5-E6 · nachgespielt, 3,19 gegen 3,85 Tote je 100

#### 50. Am Denali sterben die Besseren häufiger
- **Spieler** Starke Teams gehen von tiefer los und stürzen öfter.
- **Ursache** Der längere Gipfeltag rechnet das Sturzrisiko offenbar nicht gegen (`kern/Leiten`, genaue Zeile offen).
- **Wo noch** Am Everest nicht gesehen.
- **Vorschlag** Bei der Lagerwahl den längeren Tag mitrechnen.
- **Alt** P5-E7 · nachgespielt, 54 gegen 68 Tote

#### 51. Kurz über dem Start tagelang festgesessen
- **Spieler** Sie kommen nicht weiter, legen sich mittags hin und warten, statt heimzugehen.
- **Ursache** `BergtourEntscheiden.cs`, Biwak wird auch angeboten, wenn kein Weg weiterführt.
- **Wo noch** Andere Seilschaften, übersprungene Touren, „nur bei Gefahr fragen“.
- **Vorschlag** Liegt es am Können, umkehren statt biwakieren.
- **Alt** P5-E8 · nachgespielt, 9 von 600, bis 121 Stunden

#### 52. Andere Seilschaften legen sich schon vormittags hin
- **Spieler** Am Matterhorn um 8 bis 11 Uhr an der Hütte und dort bis morgen.
- **Ursache** `Entscheiden/BergtourSchlafen.cs` hält das geplante Nachtlager immer ein.
- **Wo noch** Alle anderen Seilschaften an langen Routen.
- **Vorschlag** Kommen sie früh genug an, das Lager auslassen.
- **Alt** P5-E11 · nachgespielt, 213 von 600 Nachtlagern am Vormittag

#### 53. Flüsse mitten in der Sahara
- **Spieler** Im Oktober ohne Regen ein reißender Fluss.
- **Ursache** Die Karte nennt es Sturzflut, führt es aber als Fluss (`abenteuer_sahara_nord_sued`).
- **Wo noch** Gobi „Am Altai entlang“.
- **Vorschlag** Eigene Art Sturzflut nur an und nach Regentagen.
- **Alt** P5-E12 · nachgespielt, 22 von 30

#### 54. Nach der Überschreitung zurück zur Starthütte
- **Spieler** Unten an der Bahn, die Tour geht weiter, 1000 m wieder hinauf.
- **Ursache** `BergtourEreignisse.cs` (`GehenZurueck`), so steht es im Konzept (P323).
- **Wo noch** 909 Routen mit mindestens 6 Stunden Rückweg.
- **Vorschlag** Siehe offene Entscheidung.
- **Alt** P5-E13 · nachgespielt, 20 Stunden zurück

#### 55. Rasten nimmt nicht ab
- **Spieler** Jede Stunde Rast bringt gleich viel.
- **Ursache** `Koerper/Koerperregeln.cs` 280.
- **Wo noch** Jede Rast und die Vorschau `BergtourZeit.cs` 47. Der Zähler der Raststunden wird nicht gespeichert.
- **Vorschlag** Nach Stunden abstufen und mitspeichern.
- **Alt** P7-F3 · nachgespielt, jede Stunde 7,94

#### 56. Gruppe vergisst nach dem Laden den Anführer
- **Spieler** Manche halten die Umkehrzeit danach anders ein.
- **Ursache** `Entscheiden/BergtourSpeicher.cs` speichert `Berggruppe.Leiter` nicht.
- **Wo noch** Teilgruppen erben das Feld (`BergtourAndere.cs` 66, `BergtourEntscheiden.cs` 392).
- **Vorschlag** Nummer des Anführers speichern.
- **Alt** P7-F7 · nachgespielt, 91 von 91

#### 57. Gestrichenes Lager nimmt alles mit
- **Spieler** „Ein Lager weniger“, Essen, Flaschen, Material und Depot sind weg.
- **Ursache** `Leiten/ExpeditionMorgen.cs` 151.
- **Wo noch** Bei „andere Route“ siehe den schweren Eintrag zum Routenwechsel.
- **Vorschlag** Inhalt dem Lager darunter geben.
- **Alt** P7-F10 · nachgespielt, 50 Essen, 5 Flaschen, 100 kg

#### 58. Fixseil kann nicht gelegt werden
- **Spieler** Die Packliste verlangt es, am Berg gibt es keine Wahl dazu.
- **Ursache** `FixseilLegen` wird nirgends gesetzt (`Vorgehen.cs` 21).
- **Wo noch** Die ganze Regel dahinter (`Unterwegs.cs` 114, 116, 164, `UnterwegsWurf.cs` 282, 421).
- **Vorschlag** An Kletterstellen als Wahl anbieten.
- **Alt** P7-F12 · nur gelesen, kein Setzer

#### 59. Seile werden nie wegen Sturm oder Neuschnee geprüft
- **Spieler** Nach dem Sturm kümmert sich niemand um die Seile.
- **Ursache** Aufruf gibt die Angaben nicht mit (`Leiten/Expedition.cs` 293, `Leiterregeln.cs` 192).
- **Wo noch** Sturm, Lawine, Neuschnee und Vorjahr.
- **Vorschlag** Alle vier Angaben mitgeben.
- **Alt** P7-F14 · nachgespielt, 37 Sturmtage, 0 Aufträge

#### 60. Der Schreck wartet nicht, bis geholfen ist
- **Spieler** Ein Kamerad stürzt, die anderen sind sofort gebremst.
- **Ursache** `Koerper/Gemuet.cs` 190 (`Nachholen`) ruft niemand auf, „dringend“ wird nicht gesetzt.
- **Wo noch** Tour, Abenteuer, Expedition.
- **Vorschlag** „Dringend“ setzen und `Nachholen` aufrufen.
- **Alt** P7-F15 · nachgespielt, 38 von 41 sofort

#### 61. Vermisstensuche übersieht Verletzung und Ödem
- **Spieler** Auf Schwerverletzte wird so lange gehofft wie auf Gesunde.
- **Ursache** `ExpeditionNot.cs` 47 und `BergtourSuche.cs` 69 geben den Zustand nicht mit.
- **Wo noch** Beide Aufrufe.
- **Vorschlag** Den schlimmsten bekannten Zustand mitgeben.
- **Alt** P7-F16 · nachgespielt, 19 von 72 mit falscher Hoffnung

#### 62. Krank, aber „ausgeruht“
- **Spieler** Mit Lungenentzündung, Lungen- oder Hirnödem steht „rested“ da.
- **Ursache** `Seiten/Spiel/SpielwerteTour.cs` 99 bis 103 mit `Koerper/Verletzungen.cs` 229 bis 232, nur Verletzungen zählen.
- **Wo noch** Eigene Zeile, Leute am Berg und in der Expedition. 15 von 32 Beschwerden, darunter Erfrierungen, Unterkühlung, Höhenkrankheit, Schneeblindheit.
- **Vorschlag** Das schwerste Leiden jeder Art beim Namen zeigen.
- **Alt** P8-F1 · nachgespielt, 15 von 32 in einen Teststand eingetragen

#### 63. Umkehrzeit nennt die jetzige Uhrzeit
- **Spieler** Um Mitternacht „12 am was only a number“ statt der abgemachten Zeit.
- **Ursache** `BergtourEntscheiden.cs` 289 und `Entscheiden/Bergtour.cs` 177.
- **Wo noch** Nur diese zwei. Die Expedition macht es richtig.
- **Vorschlag** Die abgemachte Zeit einsetzen.
- **Alt** P8-F3 · nachgespielt, Satz nachgespielt

#### 64. Kilometer trotz Einstellung Fuß
- **Spieler** „767 km“ steht in Sätzen.
- **Ursache** `Abenteuer/Abenteuererzaehler.cs` (`Lies`) setzt Kilometer ein, „km“ steht fest im Satz.
- **Wo noch** Alle Sätze mit `{km}` in `abenteuer.en.json`, Seite und Tagebuch.
- **Vorschlag** Über dieselbe Umrechnung einsetzen.
- **Alt** P8-F4 · nur gelesen, Text und Einsetzen

#### 65. Eigene Körpermeldungen in der Expedition fehlen
- **Spieler** Er wird krank, der Tag erzählt nur von Lager und Aufträgen.
- **Ursache** `Leiten/Expedition.cs` 59 sammelt, niemand liest.
- **Wo noch** Auch die Meldungen der anderen.
- **Vorschlag** Wie auf der Tour in Sätze übersetzen.
- **Alt** P8-F7 · nachgespielt, Flasche leer 0 von 12, krank 0 von 25

#### 66. Selbst abgebrochen heißt „Es geht nicht weiter“
- **Spieler** Wegen Zeit oder eigener Wahl abgebrochen, der Bericht sagt, es gab keinen Weg.
- **Ursache** `Leiten/ExpeditionMorgen.cs` 233 kennt nur „fertig“ und „kein Ausweg“, der Knopf (`SpielwerteExpedition.cs` 114, 292) gibt keinen Grund mit.
- **Wo noch** Der zweite Abbruchknopf (`SpielwerteGrund.cs` 36) passt.
- **Vorschlag** Eigener Ausgang mit Grund.
- **Alt** P8-F12, P1-34, P3-F11 · nachgespielt, 17 von 17

#### 67. Alpinstil ohne Hochträger
- **Spieler** Die Zeile für Träger fehlt, Konzept erlaubt bis zu 2.
- **Ursache** `SpielwerteZiel.cs` 41 (`Traeger`) gibt 0 bis 0.
- **Wo noch** Belagerung und unterstützt haben die Zeile.
- **Vorschlag** Beim Alpinstil 0 bis 2.
- **Alt** P8-F18 · nachgespielt, Zeile fehlt

#### 68. Am Haken hochziehen geht immer
- **Spieler** Auch ohne Not, bei voller Kraft, in der ersten Szene.
- **Ursache** `Stellenrechnung.cs` 207 (`HakenErlaubt`) prüft die Regel, niemand ruft es auf. `BergtourEntscheiden.cs` 140 fragt nur „frei“.
- **Wo noch** 43 von 167 ersten Szenen.
- **Vorschlag** `HakenErlaubt` anschließen.
- **Alt** P8-F19 · nachgespielt, erste Szenen an der Nose

#### 69. Schäden an Fixseilen werden sofort und falsch herum bemerkt
- **Spieler** Jeder Schaden ist sofort bekannt.
- **Ursache** `Bewegung/Fixseile.cs` 127 bis 138, `BessereAus` und `Bemerkt` ohne Aufrufer, Chance umgekehrt zum Konzept (89 bis 20 statt 50 bis 100 Prozent).
- **Wo noch** Ausbessern läuft über `Expeditionskarte.cs` 150, Schäden durch Alter `Fixseile.cs` 99.
- **Vorschlag** Anschließen und Richtung umdrehen.
- **Alt** P8-F20 · nachgespielt, gezählt

#### 70. Lawine, Spalte, Wechte seltener als im Konzept
- **Spieler** Drei Gefahren treffen 3 bis 5 mal seltener.
- **Ursache** `daten/gefahren.json`.
- **Wo noch** Spalte auch im Abenteuer (`AbenteuerTag.cs`). Große Lawinen stimmen.
- **Vorschlag** Siehe offene Entscheidung zu den Zahlen.
- **Alt** P8-F25 · nachgespielt, Lawine 1 zu 100000 statt 20000

#### 71. Sauerstoffflaschen werden nie leichter
- **Spieler** Auch 1996 wiegen sie 6 kg.
- **Ursache** `Weltjahr.SauerstoffflascheKg` liest nur eine Prüfung, `Expeditionsplaner.Plane` nimmt fest 6.
- **Wo noch** Notflaschen (`ExpeditionWeg.cs`) auch fest 6.
- **Vorschlag** Gewicht nach Jahr nehmen.
- **Alt** P8-F26 · nachgespielt, 1963 bis 1996 immer 6,00

#### 72. Nicht beschlossene Regel ist an
- **Spieler** Nach der ersten völligen Erschöpfung kostet alles ein Zehntel mehr.
- **Ursache** `Koerper/Koerperregeln.cs` 211.
- **Wo noch** Wirkt auch auf die Lungenentzündung.
- **Vorschlag** Siehe offene Entscheidung.
- **Alt** P8-F28 · nachgespielt, Kosten 10 werden 11

#### 73. Innere Fehler sieht der Spieler nie
- **Spieler** Ein Klick tut nichts oder die alte Seite bleibt.
- **Ursache** `oberflaeche/bruecke.js` 36 schreibt nur in die Entwicklerkonsole, so festgelegt.
- **Wo noch** Fehlende Dateneinträge (117 Fälle erst beim Spielen), kaputte Daten und Spielstände.
- **Vorschlag** Siehe offene Entscheidung.
- **Alt** P8-F31 · nur gelesen, Zeile eindeutig

#### 74. Berg oder Abenteuer verschwindet still
- **Spieler** Der Berg fehlt in der Auswahl ohne ein Wort.
- **Ursache** `Seiten/Spiel/Reiseziele.cs` 57 (`Lies`) wirft den Ladebericht weg.
- **Wo noch** Abenteuer ohne `laenge_km` ebenso. Bei den Karten im Spielordner kommt eine Meldung, bei denen aus dem Kartenprojekt keine.
- **Vorschlag** Bericht in die Startmeldungen.
- **Alt** P8-F32 · nachgespielt, Wetterstein fehlt, 0 Meldungen


### Schwere C

| Nr. | Spieler erlebt | Ursache | Wo noch | Vorschlag | Alt | Beleg |
|---|---|---|---|---|---|---|
| 75 | Nächte und Dauer widersprechen sich auf verschiedenen Seiten | offen, zwei Rechnungen | Routenseite, Expeditionsseite, Berg | eine Rechnung | P1-6 | nachgespielt |
| 76 | „Zu schwer“ bei leichten Routen (Reintal, Llanberis) | offen, hängt am Wanderweg-Eintrag | Tryfan | mit dem Wanderweg-Eintrag beheben | P1-7 | nachgespielt |
| 77 | „Where and when“ zeigt keine Schwierigkeit | Seite hat kein Feld dafür | nur diese Seite | Schwierigkeit zeigen | P1-8 | nachgespielt |
| 78 | Zweimal „Stay here“ mit verschiedener Dauer | `BergtourEntscheiden.cs` 212 | 7 von 2784 Szenen | Namen unterscheiden | P1-9 | nachgespielt |
| 79 | „Biwak bis morgen“ schon am Morgen | `BergtourEntscheiden.cs` 164 | 521 von 2784 Szenen | nur gegen Abend | P1-10 | nachgespielt |
| 80 | Sonne und Abendrot zur falschen Zeit | `Erzaehler.cs` 154, „Nacht“ gilt auch nach Mitternacht | alle Sätze mit Tageszeit | Zeiten enger fassen | P1-11, P1-20 | nur gelesen |
| 81 | Liste „Why“ ohne die Frage dazu | `Szenen/Tourende.cs` | Berichte | Frage mitzeigen | P1-12 | nachgespielt |
| 82 | Szene besteht nur aus einem Zitat | offen | 16 von 1846 Szenen | Ortssatz dazu | P1-13 | nachgespielt |
| 83 | „Sturm“ bei Schneefall, Gewitter, Nebel, Wolken | `SpielwerteTour.cs` 82 und 83, Regen und Nebel gehen vor | 265 Tage | ein Wetterwort für Kopf und Satz | P1-14, P1-48 | nachgespielt |
| 84 | „Save for later“ ohne Rückmeldung, Linie später weg | `BergSeiten.cs` 90, `Spielwerte.cs` 122 | nicht gesucht | melden und behalten | P1-18 | nur gelesen |
| 85 | „Halbe Rationen“, wenn nichts mehr da ist | `BergtourGehen.cs` 260 | nicht gesucht | erst prüfen, ob Essen da ist | P1-19 | nachgespielt |
| 86 | Abseilhaken fehlen im Rucksack unterwegs | `SpielwertePacken.cs` 111 zeigt nur Stücke und Essen | jede Tour | alles zeigen | P1-21 | nur gelesen |
| 87 | „Take this way“ ändert nichts | `BergansichtLinien.cs` 355 macht eine eigene Linie daraus | nicht gesucht | Weg übernehmen | P1-22 | nur gelesen |
| 88 | „Load“ im Menü verwirft sofort | `seiten_vorher.js` 260, `Drueber.cs` 25 | nicht gesucht | nachfragen | P1-24 | nur gelesen |
| 89 | Kleine Textfehler („a 0“, „about 0“) | Sätze `seite.frei_aussen` und ähnliche | nicht gesucht | Texte richten | P1-25 | nur gelesen |
| 90 | Profil ansehen macht älter | `NeuerKletterer.cs` 362 würfelt den Geburtstag neu | siehe Ansehen und Zurück | einmal würfeln | P1-26 | nur gelesen |
| 91 | „1 week“ sind zehn Tage | `SpielwerteExpedition.cs` 129 | nur dieser Knopf | 7 Tage oder umbenennen | P1-33 | nur gelesen |
| 92 | „Kein Platz für Lager“ stimmt nicht | offen | 3 von 3 Routen ohne Mitglieder | richtigen Grund nennen | P1-35 | nachgespielt |
| 93 | Zahl der Lager widerspricht sich | offen | Everest, Packseite, Karte, Fortschritt | eine Zählung | P1-36 | nachgespielt |
| 94 | Sturmfrage ohne Rückmeldung, kommt täglich wieder | offen | Expedition | Ergebnis sofort melden | P1-37 | nachgespielt |
| 95 | „Another team“ legt ein zweites Team an | `seiten_vorher.js` 112 | nicht gesucht | Beschriftung klären | P1-40 | nur gelesen |
| 96 | „Gutes Wetter“ trotz Sturm | `SpielwerteGrund.cs` 30 prüft nur heute und morgen | nicht gesucht | alle Tage des Aufstiegs prüfen | P1-43 | nur gelesen |
| 97 | Zwei Höhen für denselben Gipfel | `SpielwertePacken.cs` 58, Berghöhe und Kartenhöhe gemischt | Everest 8849 und 8831 | eine Höhe | P1-49 | nachgespielt |
| 98 | Höchster Punkt im Bericht liegt unter der gezeigten Höhe | Bericht nimmt nur gegangene Stücke | 53 von 140 Berichten | Liegeplatz mitzählen | P1-50, P5-E10 | nachgespielt |
| 99 | Zu wenig Essen fällt erst nach dem Losgehen auf | Packseite rechnet anders als unterwegs | alle Abenteuer | dieselbe Rechnung beim Packen | P1-52 | nachgespielt |
| 100 | Sätze mit Seil, obwohl keines dabei ist | Sätze ohne Seilbedingung | 8 Spiele | Seilsätze nur mit Seil | P1-57 | nachgespielt |
| 101 | „Der Rückweg führt über den Gipfel“ stimmt nicht, man kann zurück | Satz sagt etwas anderes als gemeint | 32 mal in Massenläufen | nur sagen, wenn es stimmt | P1-58 | nachgespielt |
| 102 | Erzählsätze ohne passende Bedingung (allein, zu zweit, Schlitten, Vorabend, Aufwachen, Uhrzeit, Regenwald, Wüste, Pol, nach Tod) | fehlende Bedingungen in `berg.en.json` und `abenteuer.en.json` | siehe alte Berichte, je Satz genannt | Bedingungen nachtragen | P1-38, P1-55, P1-56, P5-E16, P8-F13, P8-F14, P8-F15, P8-F16, P8-F17 | nur gelesen |
| 103 | Grenzberg, die Rettung kennt die Seite nicht | `SpielkernNotfall.cs` 76, nur beim Laden gesetzt | Träger bekommen die Seite | bei der Routenwahl mitgeben | P2-F7 | nur gelesen |
| 104 | Vorläufige Annahmen ohne Entscheidung | 210 Zeilen „ANNAHME“ außerhalb der Karriere | alle | Liste anlegen, nur Spürbares vorlegen | P2-F9 | nachgespielt |
| 105 | Zusammenwachsen verschiebt sich nach dem Laden um einen Tag | `Leiten/Zusammenhalt.cs` 45 | Abenteuer und Expedition | Woche immer speichern | P3-F4 | nur gelesen |
| 106 | 21 Nebengipfel mit gleicher Kennung | Kennung aus Gebiet, Name, Höhe | `daten/massivliste.json` | Lage in die Kennung | P3-F6 | nachgespielt |
| 107 | „Noch N Tage“ meint Arbeitstage, liest sich als Kalendertage | zählt nur Arbeitstage | nur diese Ansage | Satz ändern | P4-F7 | nachgespielt |
| 108 | Uhrzeiten in der Meldungsliste laufen zurück | `Entscheiden/Bergtour.cs` 261, nach Teilung nicht sortiert | Expedition 1031 von 4830, Abenteuer 30 von 3551 | beim Anzeigen nach Zeit sortieren | P4-F9 | nachgespielt |
| 109 | Berge auf gemeinsamen Karten bekommen das Nachbarwetter | `Welt/Wetter.cs` `ZoneVon`, so gebaut | 20 Karten | Gebiet des Zielbergs | P5-E2 | nachgespielt |
| 110 | Junge Hütten stehen schon 1963 | `Daten/MassivTeile.cs` `StehtIm`, ohne Baujahr immer da | 389 von 520 Hütten ohne Baujahr | siehe offene Entscheidung | P5-E3 | nachgespielt |
| 111 | Cotopaxi 1880 statt 1872, weitere Werte nur Verdacht | `daten/erstbesteigungen.json` | 1 von 52 | richtigen Wert eintragen | P5-E4 | nur gelesen |
| 112 | Vorgeschlagenes Essen passt nicht zur Rechnung der Teams | `SpielwertePacken.cs` gegen `Teams/SpielkernTeams.cs` | jede Route über mehrere Tage | eine Rechnung | P5-E9 | nur gelesen |
| 113 | „Du bist an der Hütte“, von der er gerade los ist | Meldung auch für den Startplatz | Hütte und Basislager | Startplatz auslassen | P5-E15 | nachgespielt |
| 114 | Hinweis und Fenster nach dem Laden zu | `SpielwerteTour.cs` 41 | Fenster Route und Morgen | auch ohne laufende Tour herstellen | P7-F2 | nachgespielt |
| 115 | Andere Erzählsätze nach dem Laden | Merker des Erzählers nicht gespeichert | Abenteuer (Verdacht) | mitspeichern | P7-F5 | nachgespielt |
| 116 | Namensliste der neuen Figur geht verloren | `NeuerKletterer` speichert `_liste` nicht | Talent und Züge ebenso gelesen | mitspeichern | P7-F6 | nur gelesen |
| 117 | „frei“ fehlt nach dem Laden im Bericht | Bericht liest es aus der Zielwahl | `SpielwerteExpedition.cs` 265 | im Bericht festhalten | P7-F8 | nachgespielt |
| 118 | Derselbe Ort heißt nach dem Laden anders | offen | offen | Namen mitspeichern | P7-F9 | nachgespielt |
| 119 | Namen halb deutsch, Höhen im Namen ohne Umrechnung | `Erzaehler.cs` 44 übersetzt nur Wörter | Schilder, Lagernamen | englische Namen mitführen | P8-F5 | nur gelesen |
| 120 | Keine Einzahl („1 Tage“) | Sätze ohne Einzahlform | grund_gipfeltag, teil_fixseil, rationen | gemeinsame Stelle für Einzahl und Mehrzahl | P8-F6 | nur gelesen |
| 121 | Der Satz zum Rückweg erscheint nie | `Szenen/Szenenfolge.cs` 215 streicht ihn am Tourende | nur dieser | ausnehmen | P8-F8 | nur gelesen |
| 122 | „Depot“ wird nie gemeldet | `berg.depot` ohne Melder | 1 von 377 | melden oder streichen | P8-F9 | nur gelesen |
| 123 | 122 Texte, die nie abgerufen werden | nicht angeschlossen | siehe Liste von Prüfer 8 | je Gruppe zeigen oder streichen | P8-F10 | nur gelesen |
| 124 | Wahl der Tragtiere ohne Wirkung | nur die Packseite liest sie | Anmarsch | mit dem Anmarsch anschließen | P8-F11 | nur gelesen |
| 125 | „Fixseile ausgebessert“, obwohl nichts kaputt war | `ExpeditionTag.cs` 56 | nur diese Meldung | nur bei Schaden melden | P8-F22 | nachgespielt |
| 126 | Abenteuer zeigt mehr als vier Sätze am Tag | `SpielwerteAbenteuer.cs` 244 zeigt alles | Tour und Expedition halten sich daran | auf vier begrenzen | P8-F24 | nachgespielt |
| 127 | Planen zeigt nicht, ob der Gipfeltag als Winter zählt | nicht gebaut | Tour und Expedition | Zeile beim Datum | P8-F27 | nur gelesen |
| 128 | Drei veraltete Notizen | nicht nachgezogen | nur Notizen | streichen | P8-F29 | nur gelesen |
| 129 | Halber Spielstand gilt als heil | `Koerper/SpielkernKoerper.cs` legt Fehlendes neu an | 31 von 535 Fällen anders geladen | als kaputt melden | P8-F33 | nachgespielt |
| 130 | Fehlende oder leere Textdateien bleiben still | `Texte.cs` nimmt die andere Sprache | 116 Fälle ohne Meldung | beim Start melden | P8-F34 | nachgespielt |
| 131 | Fehlt ein Dateneintrag, nennt das Spiel weder Datei noch Namen | gemeinsames Auffangen fehlt | 585 Einträge, 310 mal Startabbruch, 117 Fehler beim Spielen | Datei und Eintrag nennen | P8-F35 | nachgespielt |
| 132 | Einstellungen nicht gespeichert, niemand erfährt es | `Seiten/Drueber.cs` 95 | `SpielkernSeiten.cs` 188 ebenso (gelesen) | Satz wie beim Spielstand | P8-F36 | nur gelesen |

## Gestrichene Funde

| Alt | Grund |
|---|---|
| P1-23 | nicht nachstellbar, der eine Versuch über die Knöpfe passte |
| P1-53 | nicht nachstellbar in 40 Läufen, die Regel im Programm greift nur bis zum nächsten Ausweg |
| P2-F4 | vom Auftraggeber entschieden (dasselbe wie P7-F17) |
| P7-F13 | vom Auftraggeber entschieden |
| P7-F17 | vom Auftraggeber entschieden |
| P7-F18 | vom Auftraggeber entschieden |

## Je Fehlerart

Die Zahlen sind die neuen Nummern.

| Art | Gefunden | Versucht und wie oft |
|---|---|---|
| 1 Sonderweg für den Spieler | 10, 11, 12, 13, 36, 47, 48 | alle Stellen eingeteilt, Bergtour, Expedition, Abenteuer gemessen, 1200 Paare im Abenteuer |
| 2 Nur an einer Stelle repariert | 47 | 10 Korrekturen, Schwesterstellen gelesen |
| 3 Übergang nur halb | 7, 8, 18, 35, 41, 43, 45, 46, 56, 57, 66, 68, 102, 128 | 379 Etappen, 2900 Trennungen, 120 Expeditionen, 41 Routenwechsel |
| 4 Seltene Kombination | keine | 154 ganze Touren, jedes Paar von Wahlen, kein Absturz |
| 5 Stilles Ausweichen | 74, 129, 130 | 1316 Spiele gezählt, 1555 Beschädigungen an Stand und Dateien, 1031 Ersatzzeilen nicht einzeln |
| 6 Entscheidung ohne den Spieler | 1, 3, 4, 21, 23, 25, 90 | 126 mal Umkehren im Massenlauf |
| 7 Keine Rückmeldung | 24, 26, 27, 29, 62, 65, 73, 84, 94, 132 | rund 2400 Klicks, 377 Geschehnisse, 69 Auffangstellen |
| 8 Folgen vorher unsichtbar | 23, 27, 30, 32, 76, 77, 86, 88, 96, 99 | 559 Klicks mit Dauerangabe verglichen |
| 9 Anzeige passt nicht zur Rechnung | 48, 63, 64, 70, 107, 117, 118, 119, 120 | 2565 Zeiten am Berg, 66 im Abenteuer, 250 Anzeigestellen |
| 10 Falscher Ersatzwert | 5, 15, 41, 53, 59, 62, 66, 109, 112 | 9 Größen |
| 11 Falscher Zeitraum | 17, 19 | 6 Fälle und 18 Dauern gegen den Kalender |
| 12 Läuft, ist aber Unsinn | 5, 14, 16, 21, 22, 28, 53, 54, 79, 98, 102, 113 | 24 Spiele, 63 Touren gelesen, 320 Karten, 3022 Sätze |
| 13 Stimmt im Mittel, einzeln falsch | 16, 51, 52, 98 | je 600 Touren an 6 Bergen, je 100 an Denali und Everest |
| 14 Abgeschaltetes kommt zurück | 44 | 719 Weggeschickte, 401 erzwungene Tode, 13 neue Touren nach eigenem Tod |
| 15 Der letzte Eintrag gewinnt | 17, 41, 106 | 160 Expeditionen, alle Kennungen gezählt |
| 16 Prüfung nach der Zusage | 2, 99 | 24 Spiele mit fehlenden Sachen, eine vollständige Liste aller Zusagen fehlt |
| 17 Falsche Reihenfolge | 9, 108 | 1800 Bergtouren, 800 Abenteuer, 144 Expeditionen, 1 bis 4 Teams |
| 18 Harte Sperre | 9, 39 | Ablehnungsgründe durchgesehen, Grenzen nicht vermessen |
| 19 Versteckt eingeschaltet | 38, 72, 104 | 7 Schalter, 250 Annahmen, 297 Notizen |
| 20 Beschriftung falsch herum | 3, 6, 69, 78, 91, 95 | 64 Pfeile und einzelne Schalter, nicht jeder |
| 21 Meldung ohne Zusammenhang | 27, 31, 78, 81, 82, 87, 102, 125, 131 | alle Meldungen aus 24 Spielen, 3022 Sätze, 585 fehlende Einträge |
| 26 Gebaut, nie angeschlossen | 20, 35, 36, 37, 40, 55, 58, 59, 60, 61, 65, 67, 68, 69, 71, 103, 121, 122, 123, 124, 127 | Zeilen über 1316 Spiele gemessen, 377 Geschehnisse, 1928 Texte, von mir 1333 Angebote des Kerns auf Aufrufer geprüft |
| 27 Eingangsdaten falsch | 14, 15, 109, 110, 111, 112 | 320 Karten und alle Datendateien, Stichproben |
| 28 Nach dem Laden anders | 17, 18, 42, 56, 105, 114, 115, 116, 117, 118 | 30 Klettertouren und 120 Abenteuer mit und ohne Laden, dazu Expeditionen |
| 29 Text passt nicht zur Lage | 1, 2, 4, 5, 22, 24, 29, 30, 31, 32, 33, 34, 63, 66, 75, 76, 80, 83, 85, 86, 87, 89, 92, 93, 96, 97, 98, 100, 101, 102 | 10749 Sätze aus 356 Touren, rund 4300 Probespiele |
| 30 Falsche Richtung | 49, 50, 55 | 12 Änderungen an bis zu 5 Bergen, je 800 bis 6000 Teams. „Brüchiger Fels“ nicht geprüft |
| 31 Prüfung prüft nichts | keine | 672 Prüfungen gelesen, siehe unten, keine Fehler eingebaut |
| 32 Zwei Regeln widersprechen sich | 60, 67, 70, 126 | 5 Themen und 1150 Zeilen im Konzept |

## Art 31, Prüfungen des Spiels, die wenig prüfen (nur gelesen)

672 Prüfungen ohne Karriere und Kindheit.

1. Ausgedachter Berg statt echter Karte in `Leiten/ExpeditionTests.cs` und `Leiten/SpaehenTests.cs`.
2. Gefahren abgeschaltet in `Bewegung/SicherungTests.cs` und `Bewegung/FixTests.cs` 131, 357, 454.
3. Helfer am Berg durch Platzhalter ersetzt in `Notfall/EreignisTests.cs` und `Notfall/NotfalltourTests.cs`.
4. Ohne Karte still übersprungen (`PruefungFaelltAus`, 13 Stellen), weder grün noch rot.
5. Sehr weite Grenzen. `EreignisTests.cs` 43 (1000 bis 9000 m) und 47 (0,4 bis 30 Stunden), `GefahrenTests.cs` 113 (1 bis 399 Tage), `LinienplanerTests.cs` 173 (30 bis 90 Stunden), `SpaehenTests.cs` 62 (3 bis 14 Tage).
6. Elf Prüfungen verlangen nur „mehr als nichts“ (Liste mit `spiel/red5/d/art31.py`).
7. Eine vorhandene Prüfung ist rot, `Fixseile_altern_und_reissen` (Eintrag 19).

## Lücken

**Selbst geprüft**
- „Bewölkung hält keinen auf“ stimmt nicht immer. Am K2 wartete die Expedition in zwei Läufen an 3 von 6 bewölkten Tagen mit „weather is too bad“ (`Leiten/Expedition.cs` 208, `spiel/red5/d/wolken.py`). Ob dort oben starker Wind war, habe ich nicht gemessen. Siehe Entscheidungen.
- Die Uhr in der Meldungsliste läuft zurück, viel häufiger als gemeldet (Eintrag 108).
- Gebaut und nie angeschlossen. Ohne Aufrufer im Spiel sind außerdem folgende Stellen. Bewiesen ist nur der fehlende Aufruf, die Folge für dich ist **Verdacht**. `BergtourHelfen.cs` 77 (`NimmLastAb`, Last abnehmen), `Krisenregeln.cs` 97, `Leiterregeln.cs` 314 (zweites Ziel), `Umplanen.cs` 87, `Erzaehlen.cs` 52, `Koerperregeln.cs` 348, `Sauerstoff.cs` 40, `Lager.cs` 167 und 199 (Lager ablegen und abbauen), `Lagerregeln.cs` 197, `EigeneKarte.cs` 94, `Welt/Lernen.cs` 58.

**Von niemandem geprüft**
- Die 40 eingebauten Fehler zu Art 31 (nicht Teil meines Auftrags).
- Deutsche Bergtexte, es gibt sie noch nicht.
- Die Krisenfrage mit Routenwechsel, sie kam in keinem Lauf.
- Geld, Rekorde, Funk und Routenkenntnis beim Routenwechsel, Absage vor dem Start.
- Ganze Spiele in Expedition und Abenteuer nur teilweise gelesen.
- Richtungstest zu brüchigem Fels und zu Planungsfehlern außer Essen. Ortskenntnis zeigte keine klare Wirkung.
- Stau mit mehreren Teams in Expeditionen. Lawinen am Everest kamen nie vor.
- 701 Zahlen und Tabellen aus dem Konzept (Prüfer 8).

## Offene Entscheidungen

| Nr. | Frage | Mein Vorschlag | Eintrag |
|---|---|---|---|
| 1 | Wann beginnt ein Alleingang ohne Seil? | bei Dämmerung | 25 |
| 2 | Bleiben Tote einer alten Tour am Berg? | nein, jede Tour ist eine neue Welt | 44 |
| 3 | Wo endet eine Tour nach der Überschreitung? | unten am Tal, an Bahn oder Straße | 54 |
| 4 | Ab wann stehen Hütten ohne Baujahr? | Baujahre in die Karten, zuerst dort, wo die Hütte nicht für 1963 belegt ist | 110 |
| 5 | Sind die selteneren Gefahren Absicht? | wenn ja ins Konzept, sonst zurück auf die Konzeptzahlen | 70 |
| 6 | Die nicht beschlossene Regel zur Erschöpfung | ausschalten, bis du sie beschließt | 72 |
| 7 | Innere Fehler anzeigen? | kurzer Satz „Das ging nicht, der Grund steht im Protokoll“ und alte Wahl behalten | 73 |
| 8 | Gewichte in Kilogramm auch bei Einstellung Fuß? | so lassen und ins Konzept schreiben | keiner |
| 9 | Zählen unbekannte Verletzungen bei Vermissten? | nur was gemeldet oder gesehen wurde | 61 |
| 10 | Für wen rechnet die Essensanzeige? | für alle, die noch da und am Leben sind | 30 |
| 11 | Warten bei Bewölkung | nach dem Wind auf Zielhöhe entscheiden, sonst „oben zu windig“ sagen | keiner |
| 12 | Geht man im Regenwald nachts? | neu entscheiden, ich würde nein sagen | 102 |
| 13 | 1031 Ersatzwerte einzeln prüfen? | ja, als eigener kleiner Auftrag | keiner |


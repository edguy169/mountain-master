# RED World Mode gegen das Konzept, Prüfer K1 (Regeln K1 bis K331)

**Zwischenstand.** Wirklich geprüft: 8 von 331 Zeilen, 323 sind noch offen. Funde bisher: 0 A, 3 B, 3 C.
Stand: `redwm`, Spielstand 307b44a2. Am Spiel wurde nichts geändert.

A heißt falsch oder blockiert das Spielen, B heißt eine zugesagte Wahl oder Auskunft fehlt, C heißt kleiner Mangel.

## Funde

### F1 (B) K163, P226. Beim Planen kann man nicht sagen, ob man danach heimfährt
- Fehlt: die Wahl "ohne Rückreise" auf der Planungsseite. Im Kern gibt es sie (`IPlanung.Plane(..., ohneHeimreise)`), `PlanenSeite.Plane()` ruft ohne sie auf, kein Knopf setzt sie.
- Der Spieler merkt: Er zahlt immer Hin und Zurück. "Nach Nepal und dort bleiben" kann er erst nach der Tour entscheiden.
- Nachweis: Start, Planning, "I plan it myself" oder Vorschlag öffnen: Route, Monat, Tag, Dauer, Stil, Begleiter, sonst nichts. Bild `w1/07_planung_mb.jpg` (2. Januar 1963, Mont Blanc).
- Vorschlag: Zeile "Heimreise: ja / nein, ich bleibe dort" neben "Travel", mit dem Preis je Monat vor Ort.

### F2 (C) K164, P226. Am Tourende wird nicht immer gefragt, und vor dem Meer warnt niemand
- Fehlt: Im eigenen Land ohne nächste Tour keine Frage (`PlanungSpieler.FrageWeiter`: `if (was is null && !fremd) return;`). Die Warnung "über das Meer kannst du nicht trampen" gibt es in keinem Text. Ist das Geld weg, nimmt `Heimweg` still die billigste Fahrt und der Spieler macht Schulden.
- Der Spieler merkt: Er ist plötzlich wieder zuhause, oder er hat Schulden ohne Vorwarnung.
- Nachweis: `spiel/kern/Karriere/Planung/PlanungSpieler.cs` FrageWeiter und WocheDort, `Zeit/ZeitthemaReisen.cs` Heimweg; Suche nach "Meer" in `spiel/texte/karriere_*.de.json` ohne Treffer zum Trampen.
- Vorschlag: Beim Bleiben und bei knappem Geld einen Satz der Figur zeigen; im eigenen Land die Frage stellen, wenn der Ort weit weg ist.

### F3 (B) K160, §61.5.6. Keine Reiseszene
- Fehlt: Jede Reise soll eine kleine Szene haben. Auf der Reiseseite stehen nur "Auf dem Hinweg", Ankunftstag, ein Foto und der Knopf "Hinfahren". Es gibt keine Reisetexte.
- Der Spieler merkt: Flug nach Japan und fünf Wochen Bus nach Nepal sehen gleich aus.
- Nachweis: `Seiten/Karriere/ReiseSeite.cs` Block "unterwegs"; `spiel/texte/karriere_reise.de.json` (alle Zeilen gelesen).
- Vorschlag: je Reiseart und Gegend ein paar Sätze, dazu Womit und wie lange.

### F4 (C) K161, P158. Verspätung und Flugwetter ohne Wirkung
- Fehlt: `ZeitthemaReisen` würfelt 10 % und meldet `Verspaetung`, niemand hört zu, kein Text, der Ankunftstag bleibt gleich. Schlechtes Wetter hält weder Kleinflugzeug noch Hubschrauber auf (keine Stelle im Kern).
- Der Spieler merkt: nichts.
- Nachweis: Suche nach `Verspaetung` in `spiel/kern`: nur die Meldung selbst, kein `Auf<Verspaetung>`, keine Seite liest sie.
- Vorschlag: den Satz in die Reiseszene (F3) setzen und den halben Tag anrechnen; Flüge bei Sturm einen Tag warten lassen.

### F5 (B) K168, P171. Unterwegs zum Basislager kann der Leiter nichts am Tempo ändern
- Fehlt: Ruhetag einschieben oder streichen, zwei Etappen gehen. Die Seite hat nur "1 Tag" und "bis etwas passiert", beide nehmen den Vorschlag des Spiels. `KarriereMarschTag(Marschtag?)` könnte die Wahl, die Seite gibt sie nie mit. Ruhetage sind nur vor dem ersten Gehtag stellbar (`m.Fort <= 0`), beim Planen zuhause sieht man sie nicht.
- Der Spieler merkt: Er leitet und darf nicht entscheiden, ob heute gerastet wird.
- Nachweis: `ReiseSeite.Marschbloecke`, `Spiel/SpielwerteKarriere.cs` KarriereMarschiere.
- Vorschlag: drei Knöpfe "gehen", "rasten", "zwei Etappen" mit dem Vorschlag hervorgehoben; Marschtage und Ruhetage schon auf der Planungsseite.

### F6 (C) K172, P139/§61.5.5b. Vorräte vor Ort kaufen gibt es nicht
- Fehlt: Gutes Material, Medizin und Sauerstoff sollen nicht überall zu haben sein, der Rest wird vor Ort gekauft. Das Spiel fragt nur "Schiff oder Flugzeug", Regionen kennt es dabei nicht.
- Der Spieler merkt: Er muss immer alles schicken, auch dorthin, wo er es kaufen könnte.
- Nachweis: `Karriere/Expeditionen/Fristen.cs` FrageMaterial.
- Vorschlag: dritte Antwort "vor Ort kaufen" mit Hinweis, was es dort nicht gibt.


## Alle geprüften Zeilen

"—" heißt: hier gibt es nichts zu wählen oder zu zeigen.

| Regel | Rechnet | Auf der Seite wählbar und gesagt | Befund |
|---|---|---|---|
| K160 | teils | nein | F3: Höhengewöhnung beim Fliegen ja (Koerperregeln.NachAnmarsch). Reiseszene je Reise gibt es nicht (ReiseSeite Block "unterwegs": nur Ankunft und Foto). |
| K161 | nein | nein | F4: Verspätung wird gewürfelt, verschiebt nichts und erscheint nirgends. Flugwetter fehlt ganz. |
| K162 | ja | ja | Genehmigung läuft getrennt vom Reisen, die Zeile "Genehmigung" steht auf der Planungsseite (Bild 07_planung_mb). |
| K163 | teils | nein | F1: Beim Planen keine Wahl "danach heimfahren". Dort wohnen, Miete, Fehlen im Job, Planung und Antrag von dort sind gerechnet. |
| K164 | teils | teils | F2: Frage am Ende nur im Ausland oder mit nächster Tour; keine Warnung vor dem Meer. Andere entscheiden selbst (BleibtGern). |
| K168 | teils | teils | F5: Ruhetage je 500 m gerechnet, vor dem Losgehen auf der Reiseseite stellbar. Unterwegs kann der leitende Spieler nichts ändern, beim Planen sieht er den Marschplan nicht. |
| K169 | ja | ja | Ereignisse mit Wahl, wenn der Spieler leitet (ReiseSeite Block "marschfrage"; Leiten/Marsch.cs). Werte aus anmarsch.json. |
| K172 | teils | nein | F6: Preise je Jahr gerechnet; "nicht in jeder Region" und der Kauf vor Ort fehlen, beim Material gibt es nur Schiff oder Flugzeug. |

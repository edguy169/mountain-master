# RED World Mode gegen das Konzept, Prüfer K1 (Regeln K1 bis K331)

**Zwischenstand.** Wirklich geprüft: 36 von 331 Zeilen, 295 sind noch offen. Funde bisher: 0 A, 6 B, 7 C.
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

### F7 (B) K252, P202. Bei der Trennung wird das Haus von selbst verkauft
- Fehlt: "Ein Haus oder eine gekaufte Wohnung wird verkauft und der Erlös geteilt, oder einer behält es und zahlt dem anderen die Hälfte aus." Die zweite Möglichkeit gibt es nicht.
- Der Spieler merkt: Nach der Trennung ist sein Eigentum weg und er wohnt in der kleinen Wohnung, ohne dass er gefragt wurde.
- Nachweis: `spiel/kern/Karriere/Geld/GeldHaushalt.cs` Trennen: `VerkaufeEigenes` und `Wohnung.Klein` ohne Frage.
- Vorschlag: Frage "behalten und die Hälfte auszahlen (Betrag) oder verkaufen", behalten nur, wenn Geld oder Kredit reicht.

### F8 (C) K249, P200. Nur ein Kind auf einmal zum Klettern
- Fehlt: "Mehrere Kinder auf einmal gehen auch." Der Kern kann es (`Privatleben.MitDemKind` liest eine Liste), Familien- und Wochenseite bieten nur einen Knopf je Kind. Auf der Familienseite wählt das Spiel auch den Tag (den nächsten freien).
- Der Spieler merkt: Mit drei Kindern braucht er drei freie Tage.
- Nachweis: `Seiten/Karriere/FamilieSeite.cs` Kind (Knopf "kindtag"), `WocheSeite.cs` ein Knopf je Kind.
- Vorschlag: Auswahl "alle, die so weit sind" und auf der Familienseite den Tag blättern lassen.

### F9 (B) K284, P149/P53. Wer die Geschichte erzählen darf, legt als Leiter nicht der Spieler fest
- Fehlt: "Auch die Rechte an der Geschichte stehen in der Einladung, der Leiter legt sie fest." Es gibt `SetzeRechte`, aber niemand ruft es auf. Leitet der Spieler, setzt das Spiel die Rechte nach dem Charakter seiner Figur.
- Der Spieler merkt: Er verliert Begleiter an "Wir werden uns nicht einig, wer davon erzählen darf", ohne dass er das je eingestellt hat.
- Nachweis: Suche nach `SetzeRechte(` in `spiel/kern` findet nur die Definition (`Karriere/Geld/GeldRechte.cs`); `LeitenSeite` hat keine Zeile dazu.
- Vorschlag: auf der Seite "Leiten" eine Zeile "Wer darf davon erzählen" mit den drei Stufen.

### F10 (B) K260, P166. Firmen gibt es nur am Everest und am Cho Oyu
- Fehlt: Ab 2010 Lhotse, Manaslu, Ama Dablam, ab 2015 K2, Broad Peak und die übrigen 8.000er in Nepal. Dort kommen keine Firmenteams, es hängen keine Seile, und niemand kann dort für eine Firma führen.
- Der Spieler merkt: Am K2 oder Manaslu ist er 2018 so allein wie 1963.
- Nachweis: `daten/firmen_am_berg.json` nennt die Berge, erkannt werden aber nur die drei Wege aus `daten/andere_teams.json` (Everest Süd, Everest Nord, Cho Oyu). `Firmen.cs` und `SpielkernTeams.RichteHer` überspringen jeden Weg ohne Ziel und Seite.
- Vorschlag: für die anderen Berge Ziel und Normalroute eintragen (Karten für K2, Broad Peak und Manaslu liegen vor) und die Teamzahlen aus `teams_2020_andere` nehmen.

### F11 (C) K262, P133. Fehlt Geld, kann der Leiter nicht verschieben
- Fehlt: Der Ablauf im Konzept endet mit "bis zur Frist sonst kleiner, verschieben oder absagen". Die Frage zum fehlenden Geld bietet nur Bank, anders auftreiben oder absagen. Verschieben gibt es nur in der Frage zu fehlenden Leuten, die Seite "Leiten" hat dafür keinen Knopf.
- Der Spieler merkt: Reicht das Geld nicht, bleibt nur absagen und alles neu planen. Wer nicht zahlt, fliegt am Tag vor der Abreise heraus.
- Nachweis: `Geld/GeldEreignisse.cs` (Wahl "geld_fehlt": bank_fragen, noch_warten, fahrt_absagen), `Geld/GeldFahrt.cs` MussStehen, `Expeditionen/Fristen.cs` (nur "expeditionen/fehlt" kennt "jahr").
- Vorschlag: in der Geldfrage des Leiters auch "Kleiner gehen" und "Um ein Jahr verschieben" anbieten.

### F12 (C) K271, P254. Bei "Halten" sucht das Spiel die Lesetage aus, auch mit Urlaub
- Fehlt: "Jede Lesung kostet einen Tag. Wann, sucht man sich selbst aus." Die Antwort "Halten" legt die Tage selbst in den Kalender und nimmt dafür bei Bedarf Urlaubstage.
- Der Spieler merkt: Urlaub ist weg, ohne dass er gefragt wurde, an welchen Tagen er liest.
- Nachweis: `Ruhm/RuhmEreignisse.cs` PlantLesungen (erst freie Tage, dann Arbeitstage mit `NimmFrei`). Selbst setzen geht nur, wer die Frage nicht mit "Halten" beantwortet (Seite Woche, Tat Lesung).
- Vorschlag: "Halten" merkt nur vor, der Spieler setzt die Tage auf der Wochenseite. Alternativ ein Satz mit den Tagen und dem Urlaub, bevor er zusagt.

### F13 (C) K299, P211. Der Schalter "echte Routennamen" fehlt in der Karriere
- Fehlt: Die erfundenen Namen sind da ("Caselli Ridge", "Heckmoser Route"). Man kann aber nicht auf die echten umstellen. Laut AUFTRAG_RED.md (24.12.2026) sollte die Einstellung "mit der Karriere" kommen.
- Der Spieler merkt: Wer die echten Namen kennt und will, findet keine Einstellung dafür.
- Nachweis: `kern/Daten/Massiv.cs` und `Ruhmregeln.cs` nehmen immer `name_spiel`, wenn es einen gibt; kein Schalter in den Einstellungen.
- Vorschlag: Schalter in den Einstellungen. Nebenbei: "North Face – Bonatti Direct" und "Bonatti-Vaucher" haben noch keinen erfundenen Namen.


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
| K173 | ja | ja | Sperrjahre je Land, Gebirge und Berg (genehmigungen.json, expeditionen.json gebiete_zu, Bhutan über 6.000 m); Planungsseite und Genehmigungsseite zeigen gesperrt. |
| K227 | ja | — | Im Testspiel dauert eine Woche etwa 0,3 s (1963, Seite Zuhause, 8 Mal). Nur die Dauer gemessen, nicht mit 2.000 Leuten verglichen. |
| K232 | ja | — | Anlässe zählen je Paar und Tour einmal (Leiten/Beziehungen.cs, beziehungen.json). Nichts zu wählen. |
| K239 | ja | ja | Einschätzung mit Spannen (3, 1, genau), Taten, Gegend, Startwerte 1963 (Kennen.cs, zum_start_1963); Personenseite zeigt "geschätzt" mit Spanne. |
| K248 | ja | ja | Schalter für wen offen (Familie), Begegnung mit Frage "wiedersehen", Treffen mit Auswahl der Unternehmung (Seite Woche), Fragen aus der Szene. |
| K249 | ja | teils | Partner, Heirat, Kinder, Trennung, Kletterpaare, Weiterspielen mit dem Kind sind da (Fragen, Personenseite, Familie). Siehe F7 und F8. |
| K250 | ja | ja | Anteil ins Leben je Partnertyp gerechnet (GeldHaushalt.FehltAmLeben), Beschwerde kommt als Frage mit Antworten. |
| K251 | ja | — | Partnerlohn je nach Kinderalter (Beziehungen/Familie.cs). Nichts zu wählen. |
| K252 | ja | nein | F7: Konto und Schulden halbiert, Unterhalt gezahlt. Haus oder Wohnung wird immer von selbst verkauft. |
| K258 | ja | ja | Jahresrechnung der anderen (PlanungSaison.WillUmziehen, GeldHaushalt Wohnen/Zelt, Kind/Partner raus aus dem Zelt); der Spieler wählt auf der Seite Wohnung selbst. |
| K260 | teils | teils | F10: Everest und Cho Oyu ab 1995 mit Teams, Führerstelle und Seilen; alle späteren Firmenberge (2010, 2015) fehlen. |
| K261 | ja | ja | Testspiel 1963, Everest: Belagerung 12 Kletterer je 9.458 M (rund 113.000, Konzept 127.000), drei weitere Formen mit Preis zur Wahl. Spätere Jahre nicht nachgemessen. |
| K262 | ja | teils | Organisator, Ziel, Kosten, Geldgeber, Teilen, Gäste, Einladen sind da (Planen, Seite Leiten, Fragen). F11: bei fehlendem Geld kein Verschieben. |
| K275 | ja | ja | Januarziel in Vereinsziele.cs (Wert mal Rekord, unter den besten gewürfelt); leitet der Spieler, wählt er das Ziel selbst (Frage "auftrag"). |
| K276 | ja | ja | Vertrag, Stiftung, Teilen, Buch vorab, höchstens zwei Gäste (Frage), Rest teilen, Kredit (Frage Bank). Zum Verschieben siehe F11. |
| K284 | ja | teils | Einladung zur Expedition nennt Leiter, Ziel, Zeit, Art, Rolle, Geld, Rechte, Begleiter, Nein geht immer. F9: als Leiter legt der Spieler die Rechte nicht fest. |
| K285 | ja | ja | Organisatoren je Verein, Januar Ziel und Geld, Nachfolge nach Passung, Führung, Bilanz, Ansehen; Spieler bekommt die Stelle als Frage, Stellvertreter wählt er am Berg (Rollen). |
| K286 | ja | ja | Nachwuchsexpedition eines Talente-Förderers (Vereinsziele.cs Nachwuchs, 3 bis 5 unter 25, 6.000 bis 8.000 m). |
| K287 | ja | — | Punkte wie in der Tabelle (Vereine.cs BilanzNachTour und Platz). Nichts zu wählen. |
| K288 | ja | ja | Tausch, große Leiter, Staat (Vereine.cs, Staat.cs, PlanungZiele). Spieler als Organisator bekommt Fragen "stelle" und "auftrag". |
| K294 | ja | ja | Chronik auf der Bergseite (Geschichte, Touren, Zeitung, offene Rekorde), Verschwundene samt Finden, Hall of Fame mit Seite. |
| K295 | ja | — | 33 Tote und 22 Lebende in den Daten (hall_of_fame_*.json), Seite Hall of Fame. Nichts zu wählen. |
| K296 | ja | — | Ehrung ab 2.000, Preis ab 1.000, Alter 45, Januar (RuhmEhrung.cs, ruhm.json ehrungen). Nichts zu wählen. |
| K297 | ja | ja | Verfassung, Ruhm und Gehör nach der Tabelle (ruhm.json, RuhmEhrung.cs); Meldung in der Zeitung. |
| K298 | ja | — | startansehen_1963.json mit 194 Leuten. Nichts zu wählen. |
| K299 | teils | nein | F13: erfundene Namen da, der Schalter auf echte Namen fehlt. |
| K312 | ja | — | Stufenwerte liegen in reisen.json, geld.json, expeditionen.json, werte_nach_jahr.json und werden gelesen. |
| K314 | ja | ja | Block im Kopf in Leiten/Glaube.cs; Mitkletterer sagen ab, die Absage steht auf der Planungsseite. |

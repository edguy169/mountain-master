# RED World Mode gegen das Konzept, Prüfer K1 (Regeln K1 bis K331)

**Zwischenstand.** Wirklich geprüft: 308 von 331 Zeilen, 23 sind noch offen. Funde bisher: 2 A, 14 B, 16 C.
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

### F14 (C) K324, P312. Die Größe der Welt wird beim Start nicht festgehalten
- Fehlt: "Die Größe der Welt steht beim Spielstart fest." Welche Berge es gibt, richtet sich danach, welche Karten gerade da sind.
- Der Spieler merkt: Vorerst nichts, erst wenn es ein Kartenpaket zum Nachladen gibt, tauchen mitten im Spiel neue Berge auf.
- Nachweis: `Karriere/Fern/Fernthema.cs` HatBlatt fragt nur die vorhandenen Karten; im Spielstand keine Stelle dafür gefunden.
- Vorschlag: zusammen mit dem Kartenpaket bauen, bis dahin offen führen.

### F15 (A) K77, P138. Beim Kauf einer Wohnung nimmt das Spiel ohne ein Wort einen Kredit über 25 Jahre auf
- Fehlt: Wahl, ob und wie viel man leiht; Rate und "was im Monat bleibt" vor der Unterschrift; Hinweis auf die Rücklage bei langer Tour.
- Der Spieler merkt: Er drückt "Buy" und "Really?", liest nur den Kaufpreis und hat danach Schulden, auch wenn das Geld gereicht hätte.
- Nachweis: Spiel h2 (Startzahl 31, 1975): vorher 28,736 M, Small flat 14,400 M gekauft, nachher 14,150 M, unter "Loan" stehen "14 M left, 1 M a month". `Seiten/Karriere/WohnungSeite.cs:34` gibt immer `min(w.Kredit, Preis)` mit, `w.Kredit` ist `Kaufkredit`, also alles, was die Bank gibt (bis 80 %).
- Vorschlag: vor dem Kauf eine Frage "ohne Kredit oder mit Kredit (Betrag wählbar)", mit Rate, Rest im Monat und Rücklage.

### F16 (C) K327, P92, P217. Keine Fristenliste für große Projekte
- Fehlt: die Liste rückwärts vom Start über mehrere Jahre, mit Vorbereitungstouren und Geld.
- Der Spieler merkt: Er sieht im Plan nur Genehmigung, Reise und Geld. Die letzte Schiffsfahrt oder eine Bewerbungsfrist kommt erst als Frage.
- Nachweis: Spiel p1 (Startzahl 5), Seite "Where to?" und Plan Großglockner; "Planned" auf der Planning-Seite hat keinen Fristenblock. `Seiten/Karriere/VorhabenSeite.cs` hat keine Texte für Fristen.
- Vorschlag: im Plan und unter "Planned" je Vorhaben die Fristen mit Datum auflisten.

### F17 (B) K300, P316, P193. Beim Planen sieht man nicht, was die Tour wert ist
- Fehlt: "Beim Planen steht dabei, was die Tour ungefähr wert ist" (auch wenn man einen Gipfel dazunimmt), und der Hinweis, dass durch eine Wand noch keine Direttissima führt.
- Der Spieler merkt: Er wählt Berg und Route ohne zu wissen, womit er sich einen Namen macht.
- Nachweis: Spiel p1, Plan Großglockner, Stüdlgrat: nur Monat, Dauer, Stil, Genehmigung, Reise, Ausrüstung, Kosten, Urlaub. Kein Text dazu in `texte/karriere_tour.de.json` oder `karriere_planung.de.json`.
- Vorschlag: eine Zeile "Wert etwa ... (Ansehen, Ruhm)" mit dem, was man über den Berg weiß, plus die Direttissima als Satz.

### F18 (B) K100, P90. Geführte Gipfel bringen kein Ansehen
- Fehlt: "Jeder Gipfel zählt ganz normal, aber jede Route nur beim ersten Mal" (Bergführer kommt so auf rund 190).
- Der Spieler merkt: Als Bergführer wird man durch die Arbeit nie bekannter.
- Nachweis: `Karriere/Geld/GeldFuehren.cs:76` meldet `Gefuehrt`; kein Teil des Spiels nimmt diese Meldung an (keine Stelle mit `Auf<Gefuehrt>`), in `Karriere/Ruhm` kommt Führen nicht vor.
- Vorschlag: am Ende jeder Führung den Gipfel als Leistung eintragen, je Route einmal.

### F19 (C) K65, K67, P137. Wohnen und Essen: der Spieler erfährt nicht, was sie bewirken
- Fehlt: ein Wort auf der Seite, was Zelt, Wohnung, Haus und sparsam, normal, gut mit Erholung und Verfassung machen.
- Der Spieler merkt: Er sieht nur Preise und kann nicht wissen, wofür er mehr zahlt.
- Nachweis: Spiel h2, Seite "Flat and moving"; gerechnet wird in `Karriere/Leute/LeuteAlltag.cs:78`.
- Vorschlag: je Zeile kurz dazuschreiben, zum Beispiel "erholt sich 10 % langsamer".

### F20 (B) K84, K93, P82, P205. Zu Hause kennt man die Wege nicht
- Fehlt: "Zuhause kennt man 90 % der Felder bekannter Routen", am neuen Ort nach 12 Monaten.
- Der Spieler merkt: Auf dem eigenen Hausberg tappt sein Kletterer wie in der Fremde.
- Nachweis: `daten/umziehen.json` "hausberge_bekannt_nach_monaten" liest keine Stelle; `IstHausberg` (`Karriere/Zeit/ZeitthemaReisen.cs:120`) wird nur für Reisen, Ziele und Nachrichten genutzt.
- Vorschlag: beim Anlegen des Blattwissens die Routen der Hausberge zu 90 % eintragen, nach Umzug nach 12 Monaten.

### F21 (B) K198, P28. Dem Alpenverein kann man nicht beitreten
- Fehlt: die Wahl "Alpenverein, 50 M im Jahr" (eine Rettung im Jahr in den Alpen, Hütten halb).
- Der Spieler merkt: Es gibt dafür nirgends einen Knopf und keine Frage. Die anderen Kletterer treten von selbst bei.
- Nachweis: `SetzeAlpenverein` (`Karriere/Geld/GeldKredit.cs:117`) wird von keiner Stelle aufgerufen; automatisch tritt nur `GeldHaushalt.cs:365` für die anderen bei.
- Vorschlag: Zeile auf der Geld- oder Ausrüstungsseite, dazu eine Frage vor der ersten Alpentour.

### F22 (A) K115, K116, P83, P187. Der Spieler aus der Sowjetunion plant selbst eine Expedition nach Pakistan
- Fehlt: Für Staatskletterer plant der Staat, eigene große Touren gibt es nicht; ins Ausland nur mit Pass.
- Der Spieler merkt: Er wählt 1963 als Russe den Nanga Parbat, sagt Art und Leute und schickt das Material aufs Schiff. Seine Landsleute sagen "I am not allowed to go there", er selbst darf.
- Nachweis: Spiel s1 (Startzahl 51, Land Russia): Planning, Suche "Nanga", "Plan this trip", Antwort "Carry it ourselves"; danach "Nanga Parbat 2 July to 23 August 1963" unter "Planned", im April die Frage nach dem letzten Schiff. `PassKlappt` rufen nur `Karriere/Planung/PlanungSaison.cs` (für die anderen) und `PlanungMitkommen.cs`, nicht die Planungsseite.
- Vorschlag: auf der Planungsseite für Staatskletterer nur Ziele im Land und Einladungen zulassen, sonst grau mit Grund.

### F23 (C) K60, P85. Der feste Partner sagt nie Ja und fehlt ohne Wort
- Fehlt: "Dazu muss er einmal Ja gesagt haben" und die Nachricht, wenn er absagt.
- Der Spieler merkt: Er trägt jeden Freund in der Nähe ein. Kommt der nicht (schlechte Stimmung, verletzt, unterwegs), passiert an dem Tag einfach nichts.
- Nachweis: `Seiten/Karriere/WocheSeite.cs:56` bietet die Freunde an; `Karriere/Planung/PlanungSpieler.cs:24` kehrt still zurück.
- Vorschlag: beim Eintragen fragen (Ja oder Nein mit Grund), und einen Satz im Tagebuch, wenn er nicht kommt.


### F24 (B) K27, K28, P77. Vorspulen: Monat und Datum fehlen, Anhalten lässt sich nicht einstellen
- Fehlt: Vorspulen um einen Monat oder bis zu einem Datum. Ein Ort, an dem man das Anhalten bei Einladung, Unfall bei Freunden, Geld aus oder verheilter Verletzung abschaltet.
- Der Spieler merkt: Oben stehen nur "1 day", "1 week", "Until something happens". Was stört, hält immer wieder.
- Nachweis: Seite Home (Spiel s1), Knöpfe tag, woche, bis und sonst keiner. Karriereseiten.cs:77 liefert nur drei Texte. ZuhauseSeite.cs:21 hat die Aktion halt_setzen und Zeile 100 die Liste "halte", in spiel/oberflaeche benutzt sie niemand.
- Vorschlag: Zwei Knöpfe "1 month" und "To a date" und ein Kasten auf Home "Stop for" mit Häkchen.

### F25 (C) K175, P76. Schutzgeld in Nepal wird still abgebucht
- Fehlt: Ansage beim Planen, dass je Person rund 30 M Schutzgeld fällig werden, und eine Meldung, wenn gezahlt wird.
- Der Spieler merkt: Nichts, außer dass Geld fehlt.
- Nachweis: PlanenSeite.cs:95 warnt nur bei Unsicherheit ab "Unsicher", Schutzgeld liegt darunter (IZeit.cs:32). ZeitthemaGefahr.cs:24 zahlt ohne Text.
- Vorschlag: Zeile "Protection money, 30 M a head" in den Kosten und ein Satz bei Ankunft.

### F26 (C) K177, P131. Nach einer Entführung erfährt man die Freilassung nie
- Fehlt: Meldung, wann man freikommt und wie lange man weg war.
- Der Spieler merkt: "Armed men take you away ... Nobody knows for how long." Danach kommt dazu nichts mehr.
- Nachweis: ZeitthemaGefahr.cs:23 meldet Freigekommen, keine Stelle im Programm hört darauf.
- Vorschlag: Beim Freikommen ein Brief oder Blatt mit der Zahl der Wochen.

### F27 (B) K313, P80. Eigener Wetterdienst fehlt, Wetterbericht kostet nichts
- Fehlt: Die Wahl, für die Expedition einen eigenen Wetterdienst zu bezahlen. Die Kosten je Tag für Bericht und Dienst.
- Der Spieler merkt: Nur Ja oder Nein beim Bericht (kleine Touren), bei großen Fahrten gar nichts. Es wird nie Geld dafür abgezogen.
- Nachweis: Wetterquelle.EigenerDienst wird außerhalb Welt/Vorhersage.cs nirgends benutzt. Vorhersage.Kosten (Zeile 120) ruft niemand auf. SpielwerteZiel.cs:138 zeigt "radio" nur ohne Lager.
- Vorschlag: Zeile "Forecast: none, radio, own service" mit Preis je Tag beim Planen, Kosten in die Rechnung.

### F28 (B) K57, P79. Einzelne Urlaubstage kann man nicht nehmen
- Fehlt: Im Kalender einzelne Tage anklicken und freinehmen, auch kurzfristig.
- Der Spieler merkt: An Arbeitstagen bleibt immer nur der Abend. Urlaub gibt es nur zusammen mit einer Tour.
- Nachweis: Seite Your week (Spiel s1): Wahl sind Training, Klettern, Leute, Ruhe, Schreiben, Vortrag, kein Freinehmen. WocheSeite.cs: am Arbeitstag wird nur das Abendfeld gesetzt. KalenderSeite.cs hat als einzige Aktion den Jahreswechsel.
- Vorschlag: Im Kalender und bei "Change a single day" eine Wahl "Take the day off", mit Rest an Urlaubstagen.

### F29 (C) K64, P218. Lehrer erfährt beim Planen nicht, dass er bis nach den Sommerferien fort ist
- Fehlt: Der Satz, dass ein Lehrer, der im Schuljahr freinimmt, erst nach den nächsten Sommerferien zurückkommt.
- Der Spieler merkt: Nur "You lose ... of pay".
- Nachweis: karriere_tour.en.json kennt für "Time off" nur vier Sätze (You can go, You lose, no time off, cost your job). GeldUrlaub.cs:107-109 setzt die lange Abwesenheit.
- Vorschlag: Eigener Satz "You are back at school after the summer holiday".

### F30 (C) K36, P121, P192. Krankenhaus oder nicht entscheidet das Spiel
- Fehlt: Die Wahl, das nötige Krankenhaus auszulassen (mit dem höheren Risiko für einen Dauerschaden).
- Der Spieler merkt: Nichts, er liegt immer so lange drin, wie nötig.
- Nachweis: LeuteGesundheit.cs:105, dort steht als eigene Annahme, dass zu Hause jeder so lange ins Krankenhaus geht, wie es nötig ist. Keine Frage dazu in den Texten.
- Vorschlag: Bei schwer und sehr schwer ein Blatt "Go to hospital" oder "Heal at home", mit Risiko und Preis.

### F31 (C) K186, P141. Beim Kauf mit einem Knopf gibt es keine Wahl "billiger"
- Fehlt: Umstellen, ob "Buy what is missing" das neueste oder das billigste Modell nimmt.
- Der Spieler merkt: Es wird immer das neueste gekauft, solange das Geld reicht.
- Nachweis: AusruestungSeite.cs:36 hat nur den einen Knopf. GeldAusruestung.cs:115-126 kennt "billig", auf der Seite gibt es dafür nichts.
- Vorschlag: Häkchen "cheapest that is safe" neben dem Knopf.

### F32 (B) K330, P223. Bilder einer Bergseite kann der Spieler nicht selbst bestellen
- Fehlt: Knopf "Order a picture" mit einer Woche Post, beim Planen einer Route oder Linie.
- Der Spieler merkt: Wenn das Bild grau ist, kann er nur Leute um ein Foto bitten.
- Nachweis: BestelleBild (GeldAusruestung.cs:282) wird nur von PlanungRoute.cs:130 für die anderen gerufen, keine Seite ruft es. PersonReden.cs:51 bietet nur "Ask for a photo".
- Vorschlag: Knopf bei der Route mit Preis und Ankunftstag.

## Alle geprüften Zeilen

"—" heißt: hier gibt es nichts zu wählen oder zu zeigen.

| Regel | Rechnet | Auf der Seite wählbar und gesagt | Befund |
|---|---|---|---|
| K1 | ja | ja | Beim Erstellen und im Profil gezeigt |
| K2 | ja | — | Nur Rechnung |
| K3 | ja | — | Nur Rechnung |
| K4 | ja | — | Nur Rechnung |
| K5 | ja | ja | Talent und Schwerpunkt auf Seite 3 beim neuen Kletterer, mit 18 und ab Kindheit. |
| K6 | ja | ja | Meldung, wenn ein Wert steigt |
| K7 | ja | — | Bei genau 6 und 10 Stunden gilt jetzt die leichtere Stufe; Notlage und Biwak zählen auch bei Fremden. |
| K8 | ja | — | Nur Rechnung |
| K9 | ja | — | Nur Rechnung |
| K10 | ja | — | Mit Flasche ab 7.000 m halbe Punkte und leichtere Stufe (Karriere/Fern/Fernregeln.cs:46). |
| K11 | ja | — | Nur Rechnung |
| K12 | ja | — | Nur Rechnung |
| K13 | ja | — | Nur Rechnung |
| K14 | ja | — | Nur Rechnung |
| K15 | ja | — | Nur Rechnung |
| K16 | ja | — | Gescheiterte Stellen zählen anteilig (Fernregeln.cs, "zaehlt"). |
| K17 | ja | — | Nur Rechnung |
| K18 | ja | — | Nur Rechnung |
| K19 | ja | — | Lernen je Arbeitswoche aus dem Beruf (daten/leute.json beruf_lernen, LeuteAlltag.cs). |
| K20 | ja | ja | Klettergarten im Wochenplan lehrt über die Heimgrenze hinaus. |
| K21 | ja | ja | Training auf Your week |
| K22 | ja | ja | Your week: Your shape, in shape |
| K23 | ja | — | Arbeit bringt jetzt Punkte und hält die Form (Karriere/Leute/LeuteAlltag.cs). |
| K24 | ja | — | Nur Rechnung |
| K25 | ja | ja | Freier Tag hat zwei Felder |
| K26 | ja | ja | Wochenplan und "Change a single day" auf der Seite Your week |
| K27 | ja | teils | Nur 1 Tag, 1 Woche, bis etwas passiert; Monat und Datum fehlen (F24) |
| K28 | ja | nein | Halten lässt sich nirgends abschalten, Aktion halt_setzen hat keinen Knopf (F24) |
| K29 | ja | — | Nichts zu wählen |
| K30 | ja | — | Nur Rechnung |
| K31 | ja | ja | Your week sagt, wie viel der Abend zählt |
| K32 | ja | — | Nichts zu wählen |
| K33 | ja | ja | Der Rückblick hat jetzt Geld, Arbeit, Training, Gesundheit und Reisen. |
| K34 | ja | ja | Meldung nennt Datum |
| K35 | ja | ja | Losgehen bleibt erlaubt, Zustand auf Home |
| K36 | ja | teils | Krankenhaus auslassen kann man nicht wählen (F30) |
| K37 | ja | — | Nur Rechnung |
| K38 | ja | ja | Verletzung als Meldung |
| K39 | ja | — | Nur Rechnung |
| K40 | ja | — | Nur Rechnung |
| K41 | ja | ja | Krankheit als Meldung |
| K42 | ja | — | Nur Rechnung |
| K43 | ja | — | Nur Rechnung |
| K44 | ja | — | Nur Rechnung |
| K45 | ja | — | Nur Rechnung |
| K46 | ja | ja | Alle Berufe mit Lohn, Zeitraum und Wechseln auf der Arbeitsseite; gesperrte mit Grund. |
| K47 | ja | ja | Work and money: Switch und Quit |
| K48 | ja | ja | Work and money zeigt Stellen mit Grund |
| K49 | ja | — | Daten |
| K50 | ja | — | Erzeugung |
| K51 | ja | ja | Staat als Stelle gezeigt |
| K52 | ja | — | Erzeugung |
| K53 | ja | — | Erzeugung |
| K54 | ja | ja | Holiday left this year auf Home und Work |
| K55 | ja | — | Nur Rechnung |
| K56 | ja | ja | Planungsseite Time off zeigt Folge |
| K57 | ja | nein | Einzelne Urlaubstage kann man nirgends nehmen (F28) |
| K58 | ja | ja | Time off: You lose ... of pay |
| K59 | ja | ja | Trampen, Motorrad und Auto mit den Kilometern je Tag wie in der Tabelle (daten/reisen.json); Fahrzeug kauft man auf der Wohnungsseite. |
| K60 | ja | teils | F23: Partner im Wochenplan wählbar. Er wird nicht gefragt, und wenn er nicht kommt, steht nichts da. |
| K61 | ja | ja | Time off und Meldung vom Chef |
| K62 | ja | ja | Spruch, Verwarnung, Kündigung als Meldung |
| K63 | ja | ja | Lehre, Abitur, Studium mit Studienjahren und Sommerferien; gesperrte Berufe stehen mit Grund auf der Arbeitsseite. |
| K64 | ja | teils | Beim Planen nur Lohnverlust, nicht dass man erst nach den Sommerferien zurück ist (F29) |
| K65 | ja | teils | F19: Wohnung wirkt jetzt auf die Erholung, die Seite sagt aber nur den Preis. |
| K66 | ja | ja | Zelt, Einziehen des Partners und Miete unterwegs sind drin. |
| K67 | ja | teils | F19: Essen wirkt jetzt auf Erholung und Verfassung, die Seite sagt aber nur den Preis. |
| K68 | ja | — | Neue Lebensart gilt ab dem nächsten Monat (Geld/GeldHaushalt.cs:204). |
| K69 | ja | — | Regel für die anderen |
| K70 | ja | ja | Kaufen und verkaufen unter Flat and moving (Kredit dazu siehe F15) |
| K71 | ja | ja | Schulden, sparsames Leben und der Abstieg nach 12 Monaten mit Satz an den Spieler. |
| K72 | ja | ja | Laufzeit auf der Bankseite wählbar |
| K73 | ja | ja | Bank nennt Höchstbetrag und Rate |
| K74 | ja | — | Nur Rechnung |
| K75 | ja | — | Nur Rechnung |
| K76 | ja | — | Nur Rechnung |
| K77 | teils | nein | F15: beim Kauf wird still der höchste Kredit genommen. Bei der Bank stehen Rate und Zinsen, aber nicht, was im Monat bleibt, und keine Rücklage für lange Touren. |
| K78 | ja | ja | Auto weg, dann Wohnung, mit Satz an den Spieler. |
| K79 | ja | ja | Kindheit: Region und Ort wählbar |
| K80 | ja | ja | Direktstart: Land, Ort, Alter, Punkte |
| K81 | ja | ja | Staatsstart sagt, dass der Staat Stelle und Klettern zahlt |
| K82 | ja | ja | Erst Land, dann Ort |
| K83 | ja | — | Daten |
| K84 | teils | — | F20: Hausberge bis 250 km sind da. Dass man zu Hause die Wege zu 90 % kennt, fehlt. |
| K85 | ja | — | Daten |
| K86 | ja | — | Daten |
| K87 | ja | — | Nichts zu wählen |
| K88 | ja | — | Nichts zu wählen |
| K89 | ja | ja | Umzugsseite zeigt Kosten und Packtage |
| K90 | ja | teils | Überfahrt fürs Auto steckt still in der Summe, verkaufen geht auf derselben Seite |
| K91 | ja | — | Beispiele |
| K92 | ja | ja | Umzugsseite nennt Datum, Stelle und Hilfsarbeit |
| K93 | teils | teils | F20: Nach einem Umzug wechseln die Hausberge, Wegekenntnis nach 12 Monaten fehlt. |
| K94 | ja | ja | Gesperrte Orte mit Grund (border is closed, state decides) |
| K95 | ja | ja | Work and money zeigt Lohn |
| K96 | ja | ja | Stellenliste nennt Hindernis |
| K97 | ja | ja | Home: Führtouren mit Play oder Skip, Anzahl wählbar |
| K98 | ja | ja | Play this trip oder Skip this one |
| K99 | ja | — | Nur Rechnung |
| K100 | teils | — | F18: Lernen kommt aus dem Beruf, Ansehen bringen geführte Gipfel nicht. |
| K101 | ja | — | Nur Rechnung |
| K102 | ja | — | Nur Rechnung |
| K103 | ja | ja | Beim Erstellen wählbar (Schritt Character) |
| K104 | ja | ja | Vorlieben, Gegenden, Never does beim Erstellen wählbar |
| K105 | ja | — | Würfelreihenfolge |
| K106 | ja | — | Daten |
| K107 | ja | — | Daten |
| K108 | ja | — | Nur Rechnung |
| K109 | ja | — | Nur Rechnung |
| K110 | ja | — | Nur Rechnung |
| K111 | ja | — | Nur Rechnung |
| K112 | ja | — | Nur Rechnung |
| K113 | ja | ja | Unpassendes ist beim Erstellen grau, mit Hinweis |
| K114 | ja | — | Nur Rechnung |
| K115 | teils | nein | F22: Für die anderen gilt der Staat, der Spieler aus der Sowjetunion plant selbst eine Expedition nach Pakistan. |
| K116 | teils | nein | F22: Die Passprüfung gilt für die anderen und für Mitkommende, nicht für die eigene Planung des Spielers. |
| K117 | ja | — | Gäste und Gegenbesuch in der Sowjetunion (Karriere/Expeditionen/Staat.cs). Nur im Programm nachgewiesen. |
| K118 | ja | — | Sommerlager mit Touren und Höchstschwierigkeit (Staat.cs). Nur im Programm nachgewiesen. |
| K119 | ja | — | China: höchster unbestiegener Berg, dann Everest Nord (Staat.cs). Nur im Programm nachgewiesen. |
| K120 | ja | — | Nichts zu wählen |
| K121 | ja | — | Expeditionen je Land und Jahrzehnt (Staat.cs). Nur im Programm nachgewiesen. |
| K122 | ja | teils | Hierbleiben wird gefragt (Staat.cs). Nur im Programm nachgewiesen. |
| K123 | ja | ja | Kindheit gespielt bis zur ersten Tour |
| K124 | ja | — | Nichts zu wählen |
| K125 | ja | — | Nichts zu wählen |
| K126 | ja | — | Kindheit nur als Junge, so gewollt |
| K127 | ja | ja | Ablauf mit Antworten, Trainingsplan ab 13 (Make a plan) |
| K128 | ja | ja | Change training plan |
| K129 | ja | — | Ergebnis der Kindheit |
| K130 | ja | — | Nur Rechnung |
| K131 | ja | — | Nur Rechnung |
| K132 | ja | — | Nichts zu wählen |
| K133 | ja | — | Nichts zu wählen |
| K134 | ja | — | Nichts zu wählen |
| K135 | ja | — | Nichts zu wählen |
| K136 | ja | — | Nichts zu wählen |
| K137 | ja | ja | Prüfung als gespielte Tour mit Antworten |
| K138 | ja | — | Folge der Prüfung |
| K139 | ja | ja | Knopf für eigene Touren (d.eigene) |
| K140 | ja | ja | Mentor verbietet oder rät ab, Text auf der Seite |
| K141 | ja | — | Feste Touren |
| K142 | ja | — | Daten |
| K143 | ja | ja | Frei oder Haken als Antwort mit 12 |
| K144 | ja | — | Lerninhalt |
| K145 | ja | ja | Route neu zeichnen mit 14, mit 18 ansehen oder No, thank you |
| K146 | ja | — | Nichts zu wählen |
| K147 | ja | ja | Talent, Aussehen, Charakter, Körper wählbar |
| K148 | ja | — | Schule führt jetzt zum Studenten mit Abitur (Leute/LeuteKindheit.cs:25). |
| K149 | ja | — | Nichts zu wählen |
| K150 | ja | — | Nichts zu wählen |
| K151 | ja | ja | Über die Heimat: Kalifornien bringt die Big-Wall-Touren, alle anderen Regionen die alpinen (daten/kindheit.json, leute.json). |
| K152 | ja | — | Nur Rechnung |
| K153 | ja | nein | Reiseart wählt das Programm, bekannt (AUFTRAG_WM_BEHEBEN Teil D) |
| K154 | ja | nein | Flug als Wahl fehlt, bekannt (Teil D); Tage und Preis stehen auf der Planungsseite |
| K155 | ja | — | Nur Rechnung |
| K156 | ja | — | Nur Rechnung |
| K157 | ja | — | Beispiele, nichts zu wählen |
| K158 | ja | ja | Fahrzeug kaufen und verkaufen unter Flat and moving |
| K159 | ja | teils | Fahrzeug verkaufen geht; Flug ans Basislager als Wahl fehlt, bekannt (Teil D) |
| K160 | teils | nein | F3: Höhengewöhnung beim Fliegen ja (Koerperregeln.NachAnmarsch). Reiseszene je Reise gibt es nicht (ReiseSeite Block "unterwegs": nur Ankunft und Foto). |
| K161 | nein | nein | F4: Verspätung wird gewürfelt, verschiebt nichts und erscheint nirgends. Flugwetter fehlt ganz. |
| K162 | ja | ja | Genehmigung läuft getrennt vom Reisen, die Zeile "Genehmigung" steht auf der Planungsseite (Bild 07_planung_mb). |
| K163 | teils | nein | F1: Beim Planen keine Wahl "danach heimfahren". Dort wohnen, Miete, Fehlen im Job, Planung und Antrag von dort sind gerechnet. |
| K164 | teils | teils | F2: Frage am Ende nur im Ausland oder mit nächster Tour; keine Warnung vor dem Meer. Andere entscheiden selbst (BleibtGern). |
| K165 | ja | ja | Planungsseite nennt Gehtage |
| K166 | ja | — | Nichts zu wählen |
| K167 | ja | — | Daten |
| K168 | teils | teils | F5: Ruhetage je 500 m gerechnet, vor dem Losgehen auf der Reiseseite stellbar. Unterwegs kann der leitende Spieler nichts ändern, beim Planen sieht er den Marschplan nicht. |
| K169 | ja | ja | Ereignisse mit Wahl, wenn der Spieler leitet (ReiseSeite Block "marschfrage"; Leiten/Marsch.cs). Werte aus anmarsch.json. |
| K170 | ja | ja | Frage Schiff oder Flugzeug für das Material |
| K171 | ja | teils | Freigepäck hängt an der Reiseart, die man nicht wählt, bekannt (Teil D) |
| K172 | teils | nein | F6: Preise je Jahr gerechnet; "nicht in jeder Region" und der Kauf vor Ort fehlen, beim Material gibt es nur Schiff oder Flugzeug. |
| K173 | ja | ja | Sperrjahre je Land, Gebirge und Berg (genehmigungen.json, expeditionen.json gebiete_zu, Bhutan über 6.000 m); Planungsseite und Genehmigungsseite zeigen gesperrt. |
| K174 | ja | ja | Planungsseite warnt: There is a war there / The area is not safe |
| K175 | ja | teils | Warnung für unsicher und Krieg ja, Schutzgeld wird still abgebucht (F25) |
| K176 | ja | ja | Vorfall wird als Frage-Blatt erzählt (karriere_frage.vorfall_*) |
| K177 | ja | teils | Entführung wird erzählt, Freilassung nie (F26) |
| K178 | ja | — | Nichts zu wählen |
| K179 | ja | ja | Gear: Buy what is missing |
| K180 | ja | ja | Modelle im Shop wählbar |
| K181 | ja | ja | Gear-Seite listet die Teile |
| K182 | ja | ja | Gear-Seite |
| K183 | ja | — | Nur Rechnung |
| K184 | ja | ja | Zustand steht am Teil |
| K185 | ja | — | Regel für Modelle |
| K186 | ja | teils | Kein Umstellen auf billiger beim Ein-Knopf-Kauf (F31) |
| K187 | ja | — | Nur Rechnung |
| K188 | ja | ja | Verkaufen und Flicken als Knöpfe |
| K189 | ja | — | Nichts zu wählen |
| K190 | ja | ja | Packliste |
| K191 | ja | ja | Used wird angeboten, mit Hinweis |
| K192 | ja | — | Beispielpreise |
| K193 | ja | — | Daten |
| K194 | ja | ja | Bestellen aus dem Ausland im Shop |
| K195 | ja | — | 9 kg plus 4,5 je Punkt Kraft und die Höhenfaktoren wie im Konzept (daten/expedition.json traegt_kg). |
| K196 | ja | — | Daten |
| K197 | ja | — | Nur Rechnung |
| K198 | ja | nein | F21: Versicherung wird vor der Reise gefragt. Dem Alpenverein kann der Spieler nirgends beitreten. |
| K199 | ja | ja | Frage mit Preis: versichern, nicht, schwindeln |
| K200 | ja | — | Beispiele |
| K201 | ja | ja | Absage mit Grund, Schwindeln als Antwort |
| K202 | ja | — | Erzeugung |
| K203 | ja | — | Erzeugung |
| K204 | ja | — | Erzeugung |
| K205 | ja | — | Daten |
| K206 | ja | — | Daten |
| K207 | ja | — | Erzeugung |
| K208 | ja | — | Erzeugung |
| K209 | ja | — | Erzeugung |
| K210 | ja | ja | Talent beim Erstellen wählbar |
| K211 | ja | ja | Punkte beim Erstellen verteilbar |
| K212 | ja | — | Erzeugung |
| K213 | ja | ja | Seite Talent: Punkte selbst verteilen |
| K214 | ja | — | Nur Rechnung |
| K215 | ja | ja | Name beim Erstellen wählbar oder gewürfelt |
| K216 | ja | — | Hobbygruppen nur für die eine Tour, nur bekannte Routen (Teams/Hobbyleute.cs, SpielkernTeams.Fort). Nichts zu wählen. |
| K217 | ja | — | Werte wie im Konzept (andere_teams.json hobbyleute, Hobbyleute.Koennen). |
| K218 | ja | — | Genau nur beim Spieler, sonst je Etappe (Teams/Gemeinschaft.cs, Karriere/Fern). Code gelesen, nicht gemessen. |
| K219 | ja | — | Nur Rechnung |
| K220 | ja | — | Nur Rechnung |
| K221 | ja | — | Nur Rechnung |
| K222 | ja | ja | Gemeinsame Uhr und Hilfe für andere Teams (Gemeinschaft.cs, Helfen.cs); der Spieler wird gefragt. |
| K223 | ja | ja | Spur und Seile nutzbar, Steine von oben, Warten an Engstellen, Helfen, Zusammengehen mit Frage (Teams/). Nur Code gelesen. |
| K224 | ja | — | Ferne bekommen Punkte für Biwak, Notlage und bei Einzeltouren fürs Helfen (Fernregeln.cs Zeile 78-81, Expeditionslernen.cs). Auf fernen Expeditionen gibt es keine Hilfe für fremde Teams. |
| K225 | ja | — | Fremde Touren laufen auf der Karte mit denselben Regeln (Karriere/Fern/Fernlauf.cs, KoerperregelnFern.cs). |
| K226 | ja | — | Prüfung im Programm |
| K227 | ja | — | Im Testspiel dauert eine Woche etwa 0,3 s (1963, Seite Zuhause, 8 Mal). Nur die Dauer gemessen, nicht mit 2.000 Leuten verglichen. |
| K228 | ja | — | Etappen an Lager, Biwak und Wechsel der Schwere (Karriere/Fern). Code gelesen, nicht nachgemessen. |
| K229 | ja | — | Nur Rechnung |
| K230 | ja | — | Startgeld jetzt mit Alter und Land (Karriere/Geld/Geldthema.cs:53). |
| K231 | ja | — | Alter und Land wirken auf das Startgeld (Geldthema.cs:53). |
| K232 | ja | — | Anlässe zählen je Paar und Tour einmal (Leiten/Beziehungen.cs, beziehungen.json). Nichts zu wählen. |
| K233 | ja | — | Nur Rechnung |
| K234 | ja | ja | Unfälle bei Hobbygruppen, Helfen als Frage (Helfen.cs). |
| K235 | ja | — | wie_viel_los.json, andere_teams.json andrang (Wetter, Zustieg, bis 6.000 m), Teams/Andrang.cs. |
| K236 | ja | — | Nur Rechnung |
| K237 | ja | — | Regel für die anderen, man kann als Frau spielen |
| K238 | ja | — | Regel für die anderen |
| K239 | ja | ja | Einschätzung mit Spannen (3, 1, genau), Taten, Gegend, Startwerte 1963 (Kennen.cs, zum_start_1963); Personenseite zeigt "geschätzt" mit Spanne. |
| K240 | ja | — | Erzeugung |
| K241 | ja | — | Erzeugung |
| K242 | ja | — | Daten |
| K243 | ja | — | Daten |
| K244 | ja | — | Der Partner wird nur noch abgezogen, wenn es einen gibt (Karriere/Leute/LeuteBekannte.cs). |
| K245 | ja | — | Erzeugung |
| K246 | ja | — | Erzeugung |
| K247 | ja | — | Erzeugung |
| K248 | ja | ja | Schalter für wen offen (Familie), Begegnung mit Frage "wiedersehen", Treffen mit Auswahl der Unternehmung (Seite Woche), Fragen aus der Szene. |
| K249 | ja | teils | Partner, Heirat, Kinder, Trennung, Kletterpaare, Weiterspielen mit dem Kind sind da (Fragen, Personenseite, Familie). Siehe F7 und F8. |
| K250 | ja | ja | Anteil ins Leben je Partnertyp gerechnet (GeldHaushalt.FehltAmLeben), Beschwerde kommt als Frage mit Antworten. |
| K251 | ja | — | Partnerlohn je nach Kinderalter (Beziehungen/Familie.cs). Nichts zu wählen. |
| K252 | ja | nein | F7: Konto und Schulden halbiert, Unterhalt gezahlt. Haus oder Wohnung wird immer von selbst verkauft. |
| K253 | ja | — | Regel für die anderen |
| K254 | ja | ja | Work and money nennt Ausbildungsdauer, Switch |
| K255 | ja | ja | Frage University, Learn a trade, Work right away |
| K256 | ja | — | Nur Rechnung |
| K257 | ja | — | Regel für die anderen, Profi ist wählbar |
| K258 | ja | ja | Jahresrechnung der anderen (PlanungSaison.WillUmziehen, GeldHaushalt Wohnen/Zelt, Kind/Partner raus aus dem Zelt); der Spieler wählt auf der Seite Wohnung selbst. |
| K259 | ja | — | Regel für die anderen |
| K260 | teils | teils | F10: Everest und Cho Oyu ab 1995 mit Teams, Führerstelle und Seilen; alle späteren Firmenberge (2010, 2015) fehlen. |
| K261 | ja | ja | Testspiel 1963, Everest: Belagerung 12 Kletterer je 9.458 M (rund 113.000, Konzept 127.000), drei weitere Formen mit Preis zur Wahl. Spätere Jahre nicht nachgemessen. |
| K262 | ja | teils | Organisator, Ziel, Kosten, Geldgeber, Teilen, Gäste, Einladen sind da (Planen, Seite Leiten, Fragen). F11: bei fehlendem Geld kein Verschieben. |
| K263 | ja | — | Alle 20 Startexpeditionen gelten als bezahlt, auch Baltoro Kangri (Karriere/Geld/GeldFahrt.cs:154). |
| K275 | ja | ja | Januarziel in Vereinsziele.cs (Wert mal Rekord, unter den besten gewürfelt); leitet der Spieler, wählt er das Ziel selbst (Frage "auftrag"). |
| K276 | ja | ja | Vertrag, Stiftung, Teilen, Buch vorab, höchstens zwei Gäste (Frage), Rest teilen, Kredit (Frage Bank). Zum Verschieben siehe F11. |
| K279 | ja | ja | Antrag ohne Route wird jetzt abgelehnt; Stiftungen stehen auf der Seite Clubs and foundations. |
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
| K300 | ja | teils | F17: Wert, Rekorde, Preise, Anteile, Ansehen, Ruhm und Zeitung werden gerechnet. Beim Planen steht nicht, was die Tour wert ist, und kein Hinweis auf eine fehlende Direttissima. |
| K301 | ja | ja | Neuer Kletterer, weiter mit dem Kind, Hauptmenü; aufhören auf der eigenen Seite. |
| K302 | ja | ja | Aktiv, Halbrente, Rente (PlanungZiele, Einstellung), Grenze in Halbrente 25; der Spieler hat "Für immer mit dem Klettern aufhören" auf seiner Seite. |
| K303 | ja | — | Anlässe, Grundwert, Alterspunkte und Eigenschaften wie im Konzept (ruhiger_werden.json). Nur für die anderen. |
| K304 | ja | — | Ziele in Halbrente mit Gewichten (ruhiger_werden.json halbrente_ziele). Nur für die anderen. |
| K305 | ja | — | Rente nach Punkten und Körper, Angefangenes zu Ende, kein Weg zurück ausser neuer Traum (PlanungZiele). Nichts zu wählen. |
| K306 | ja | — | Gewürfelt am Geburtstag statt am 1. Januar (begründet mit P343). Für den Spieler kein Unterschied. |
| K307 | ja | — | Nur Rechnung |
| K308 | ja | — | Comeback für die anderen mit Feuer, Anlass und Körper (Ruhm/RuhmKarriere.cs). Der Spieler entscheidet selbst, ob er klettert. |
| K309 | ja | — | Nur Fels, Felskletterer, Vertrauen, treu, Streit, verschlossen, unsicher, abgebrüht, stolz, bescheiden, Versuchung sind im Programm (Beziehungen.cs, Entscheidung.cs, ExpeditionMorgen.cs, GeldregelnGeber.cs). |
| K310 | ja | — | Nach schlimmem Erlebnis fragen sich nur Ängstliche, Vorsichtige, leicht Entmutigte (ruhiger_werden.json, P248). Nichts zu wählen. |
| K311 | ja | — | Stützwerte |
| K312 | ja | — | Stufenwerte liegen in reisen.json, geld.json, expeditionen.json, werte_nach_jahr.json und werden gelesen. |
| K313 | teils | teils | Eigener Wetterdienst nicht wählbar, Kosten des Berichts werden nie bezahlt (F27) |
| K314 | ja | ja | Block im Kopf in Leiten/Glaube.cs; Mitkletterer sagen ab, die Absage steht auf der Planungsseite. |
| K315 | ja | — | Gebiete bis 30 km und Stücke bis 40x40 km aus daten/karten.json, Rettung über das Gebiet. Nur Daten und Code gesehen. |
| K316 | ja | — | 303 Gebiete in daten/karten.json. |
| K317 | ja | — | Schnee je Gegend, Höhe, Richtung, Steilheit, erst auf Nachfrage (Welt/Schnee.cs). |
| K318 | ja | — | Halbwertszeit, Tauen 3 cm, Regen 6 cm, steile Hänge, Aufweichen, Südhalbkugel (Welt/Schnee.cs). |
| K319 | ja | — | Wetter aus Welt und Datum, drei Schritte am Tag (Welt/Wetter.cs, Tageslicht.cs). Nichts zu wählen. |
| K320 | ja | teils | Zustand, Sturm, Vorräte, Gletscher (Lager/Lager.cs, Abnutzung.cs); Meldung "verlassenes Lager", Zelt mitbenutzen geht. Dass man sich dort Vorräte nehmen kann, habe ich nicht nachgewiesen. |
| K321 | ja | — | Nur Rechnung |
| K322 | ja | ja | Alte Spur, Seile, Lager und Neuschnee wirken (Karriere/Fern/Bergzustand.cs, Welt/Spuren.cs). |
| K323 | — | — | Nicht im Spiel prüfbar: Größe der Auslieferung und Kartenpaket sind eine Frage der Verpackung. |
| K324 | nein | — | F14: keine Stelle, an der sich der Spielstand die Größe der Welt beim Start merkt. |
| K325 | ja | ja | Yosemite jetzt richtig; die guten Monate stehen im Plan. |
| K326 | ja | — | Nichts zu wählen |
| K327 | ja | teils | F16: Monate, Jahre und Vorschläge mit Begründung gehen. Eine Liste aller Fristen über die Jahre (Sparen, Vorbereitungstour, Stiftung, Genehmigung, Schiff) sehe ich nirgends, nur einzelne Fragen. |
| K328 | ja | teils | Lohnverlust gezeigt, Rückkehr nach den Ferien nicht (F29) |
| K329 | ja | — | Siehe K253 |
| K330 | ja | nein | Bild selbst bestellen geht nicht, nur andere um ein Foto bitten (F32) |

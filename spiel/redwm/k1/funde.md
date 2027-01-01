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

### F9 (B) K284, K331, P149/P53. Wer die Geschichte erzählen darf, legt als Leiter nicht der Spieler fest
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

### F16 (B) K300, P316, P193. Beim Planen sieht man nicht, was die Tour wert ist
- Fehlt: "Beim Planen steht dabei, was die Tour ungefähr wert ist" (auch wenn man einen Gipfel dazunimmt), und der Hinweis, dass durch eine Wand noch keine Direttissima führt.
- Der Spieler merkt: Er wählt Berg und Route ohne zu wissen, womit er sich einen Namen macht.
- Nachweis: Spiel p1, Plan Großglockner, Stüdlgrat: nur Monat, Dauer, Stil, Genehmigung, Reise, Ausrüstung, Kosten, Urlaub. Kein Text dazu in `texte/karriere_tour.de.json` oder `karriere_planung.de.json`.
- Vorschlag: eine Zeile "Wert etwa ... (Ansehen, Ruhm)" mit dem, was man über den Berg weiß, plus die Direttissima als Satz.

### F17 (B) K100, P90. Geführte Gipfel bringen kein Ansehen
- Fehlt: "Jeder Gipfel zählt ganz normal, aber jede Route nur beim ersten Mal" (Bergführer kommt so auf rund 190).
- Der Spieler merkt: Als Bergführer wird man durch die Arbeit nie bekannter.
- Nachweis: `Karriere/Geld/GeldFuehren.cs:76` meldet `Gefuehrt`; kein Teil des Spiels nimmt diese Meldung an (keine Stelle mit `Auf<Gefuehrt>`), in `Karriere/Ruhm` kommt Führen nicht vor.
- Vorschlag: am Ende jeder Führung den Gipfel als Leistung eintragen, je Route einmal.

### F18 (C) K65, K67, P137. Wohnen und Essen: der Spieler erfährt nicht, was sie bewirken
- Fehlt: ein Wort auf der Seite, was Zelt, Wohnung, Haus und sparsam, normal, gut mit Erholung und Verfassung machen.
- Der Spieler merkt: Er sieht nur Preise und kann nicht wissen, wofür er mehr zahlt.
- Nachweis: Spiel h2, Seite "Flat and moving"; gerechnet wird in `Karriere/Leute/LeuteAlltag.cs:78`.
- Vorschlag: je Zeile kurz dazuschreiben, zum Beispiel "erholt sich 10 % langsamer".

### F19 (B) K84, K93, P82, P205. Zu Hause kennt man die Wege nicht
- Fehlt: "Zuhause kennt man 90 % der Felder bekannter Routen", am neuen Ort nach 12 Monaten.
- Der Spieler merkt: Auf dem eigenen Hausberg tappt sein Kletterer wie in der Fremde.
- Nachweis: `daten/umziehen.json` "hausberge_bekannt_nach_monaten" liest keine Stelle; `IstHausberg` (`Karriere/Zeit/ZeitthemaReisen.cs:120`) wird nur für Reisen, Ziele und Nachrichten genutzt.
- Vorschlag: beim Anlegen des Blattwissens die Routen der Hausberge zu 90 % eintragen, nach Umzug nach 12 Monaten.

### F20 (B) K198, P28. Dem Alpenverein kann man nicht beitreten
- Fehlt: die Wahl "Alpenverein, 50 M im Jahr" (eine Rettung im Jahr in den Alpen, Hütten halb).
- Der Spieler merkt: Es gibt dafür nirgends einen Knopf und keine Frage. Die anderen Kletterer treten von selbst bei.
- Nachweis: `SetzeAlpenverein` (`Karriere/Geld/GeldKredit.cs:117`) wird von keiner Stelle aufgerufen; automatisch tritt nur `GeldHaushalt.cs:365` für die anderen bei.
- Vorschlag: Zeile auf der Geld- oder Ausrüstungsseite, dazu eine Frage vor der ersten Alpentour.

### F21 (A) K115, K116, P83, P187. Der Spieler aus der Sowjetunion plant selbst eine Expedition nach Pakistan
- Fehlt: Für Staatskletterer plant der Staat, eigene große Touren gibt es nicht; ins Ausland nur mit Pass.
- Der Spieler merkt: Er wählt 1963 als Russe den Nanga Parbat, sagt Art und Leute und schickt das Material aufs Schiff. Seine Landsleute sagen "I am not allowed to go there", er selbst darf.
- Nachweis: Spiel s1 (Startzahl 51, Land Russia): Planning, Suche "Nanga", "Plan this trip", Antwort "Carry it ourselves"; danach "Nanga Parbat 2 July to 23 August 1963" unter "Planned", im April die Frage nach dem letzten Schiff. `PassKlappt` rufen nur `Karriere/Planung/PlanungSaison.cs` (für die anderen) und `PlanungMitkommen.cs`, nicht die Planungsseite.
- Vorschlag: auf der Planungsseite für Staatskletterer nur Ziele im Land und Einladungen zulassen, sonst grau mit Grund.

### F22 (C) K60, P85. Der feste Partner sagt nie Ja und fehlt ohne Wort
- Fehlt: "Dazu muss er einmal Ja gesagt haben" und die Nachricht, wenn er absagt.
- Der Spieler merkt: Er trägt jeden Freund in der Nähe ein. Kommt der nicht (schlechte Stimmung, verletzt, unterwegs), passiert an dem Tag einfach nichts.
- Nachweis: `Seiten/Karriere/WocheSeite.cs:56` bietet die Freunde an; `Karriere/Planung/PlanungSpieler.cs:24` kehrt still zurück.
- Vorschlag: beim Eintragen fragen (Ja oder Nein mit Grund), und einen Satz im Tagebuch, wenn er nicht kommt.


### F23 (B) K27, K28, P77. Vorspulen: Monat und Datum fehlen, Anhalten lässt sich nicht einstellen
- Fehlt: Vorspulen um einen Monat oder bis zu einem Datum. Ein Ort, an dem man das Anhalten bei Einladung, Unfall bei Freunden, Geld aus oder verheilter Verletzung abschaltet.
- Der Spieler merkt: Oben stehen nur "1 day", "1 week", "Until something happens". Was stört, hält immer wieder.
- Nachweis: Seite Home (Spiel s1), Knöpfe tag, woche, bis und sonst keiner. Karriereseiten.cs:77 liefert nur drei Texte. ZuhauseSeite.cs:21 hat die Aktion halt_setzen und Zeile 100 die Liste "halte", in spiel/oberflaeche benutzt sie niemand.
- Vorschlag: Zwei Knöpfe "1 month" und "To a date" und ein Kasten auf Home "Stop for" mit Häkchen.

### F24 (C) K175, P76. Schutzgeld in Nepal wird still abgebucht
- Fehlt: Ansage beim Planen, dass je Person rund 30 M Schutzgeld fällig werden, und eine Meldung, wenn gezahlt wird.
- Der Spieler merkt: Nichts, außer dass Geld fehlt.
- Nachweis: PlanenSeite.cs:95 warnt nur bei Unsicherheit ab "Unsicher", Schutzgeld liegt darunter (IZeit.cs:32). ZeitthemaGefahr.cs:24 zahlt ohne Text.
- Vorschlag: Zeile "Protection money, 30 M a head" in den Kosten und ein Satz bei Ankunft.

### F25 (B) K313, P80. Eigener Wetterdienst fehlt, Wetterbericht kostet nichts
- Fehlt: Die Wahl, für die Expedition einen eigenen Wetterdienst zu bezahlen. Die Kosten je Tag für Bericht und Dienst.
- Der Spieler merkt: Nur Ja oder Nein beim Bericht (kleine Touren), bei großen Fahrten gar nichts. Es wird nie Geld dafür abgezogen.
- Nachweis: Wetterquelle.EigenerDienst wird außerhalb Welt/Vorhersage.cs nirgends benutzt. Vorhersage.Kosten (Zeile 120) ruft niemand auf. SpielwerteZiel.cs:138 zeigt "radio" nur ohne Lager.
- Vorschlag: Zeile "Forecast: none, radio, own service" mit Preis je Tag beim Planen, Kosten in die Rechnung.

### F26 (B) K57, P79. Einzelne Urlaubstage kann man nicht nehmen
- Fehlt: Im Kalender einzelne Tage anklicken und freinehmen, auch kurzfristig.
- Der Spieler merkt: An Arbeitstagen bleibt immer nur der Abend. Urlaub gibt es nur zusammen mit einer Tour.
- Nachweis: Seite Your week (Spiel s1): Wahl sind Training, Klettern, Leute, Ruhe, Schreiben, Vortrag, kein Freinehmen. WocheSeite.cs: am Arbeitstag wird nur das Abendfeld gesetzt. KalenderSeite.cs hat als einzige Aktion den Jahreswechsel.
- Vorschlag: Im Kalender und bei "Change a single day" eine Wahl "Take the day off", mit Rest an Urlaubstagen.

### F27 (C) K64, P218. Lehrer erfährt beim Planen nicht, dass er bis nach den Sommerferien fort ist
- Fehlt: Der Satz, dass ein Lehrer, der im Schuljahr freinimmt, erst nach den nächsten Sommerferien zurückkommt.
- Der Spieler merkt: Nur "You lose ... of pay".
- Nachweis: karriere_tour.en.json kennt für "Time off" nur vier Sätze (You can go, You lose, no time off, cost your job). GeldUrlaub.cs:107-109 setzt die lange Abwesenheit.
- Vorschlag: Eigener Satz "You are back at school after the summer holiday".

### F28 (C) K36, P121, P192. Krankenhaus oder nicht entscheidet das Spiel
- Fehlt: Die Wahl, das nötige Krankenhaus auszulassen (mit dem höheren Risiko für einen Dauerschaden).
- Der Spieler merkt: Nichts, er liegt immer so lange drin, wie nötig.
- Nachweis: LeuteGesundheit.cs:105, dort steht als eigene Annahme, dass zu Hause jeder so lange ins Krankenhaus geht, wie es nötig ist. Keine Frage dazu in den Texten.
- Vorschlag: Bei schwer und sehr schwer ein Blatt "Go to hospital" oder "Heal at home", mit Risiko und Preis.

### F29 (C) K186, P141. Beim Kauf mit einem Knopf gibt es keine Wahl "billiger"
- Fehlt: Umstellen, ob "Buy what is missing" das neueste oder das billigste Modell nimmt.
- Der Spieler merkt: Es wird immer das neueste gekauft, solange das Geld reicht.
- Nachweis: AusruestungSeite.cs:36 hat nur den einen Knopf. GeldAusruestung.cs:115-126 kennt "billig", auf der Seite gibt es dafür nichts.
- Vorschlag: Häkchen "cheapest that is safe" neben dem Knopf.

### F30 (B) K330, P223. Bilder einer Bergseite kann der Spieler nicht selbst bestellen
- Fehlt: Knopf "Order a picture" mit einer Woche Post, beim Planen einer Route oder Linie.
- Der Spieler merkt: Wenn das Bild grau ist, kann er nur Leute um ein Foto bitten.
- Nachweis: BestelleBild (GeldAusruestung.cs:282) wird nur von PlanungRoute.cs:130 für die anderen gerufen, keine Seite ruft es. PersonReden.cs:51 bietet nur "Ask for a photo".
- Vorschlag: Knopf bei der Route mit Preis und Ankunftstag.

### F31 (B) P46, keine Zeile in der Liste. Abenteuer gibt es im World Mode nicht
- Fehlt: Alle Abenteuer (Südpol, Nordpol, Grönland, Wüsten, Dschungel, Eisfelder) als Ziel, das man planen kann.
- Der Spieler merkt: Er findet sie nirgends. Lebensziele, die ein Abenteuer verlangen, kann niemand erreichen.
- Nachweis: Spiel Polo (Startzahl 77, 1975), Planning, "Find a mountain": "Greenland" und "Sahara" ergeben "Nothing found.", "Pole" findet nur den Fels "Totem Pole". Alle 25 Abenteuer in `daten/massivliste.json` haben keine Lage (lat, lon), und `Karriere/Geruest/Bergverzeichnis.cs` nimmt nur Ziele mit Lage. Deshalb planen auch die anderen Kletterer keine (nur im Programm nachgewiesen). In `daten/planung.json` verlangen sieben Ziele ein Abenteuer. Die Abenteuerregeln im Teil von 5E (etwa K655, K663) können so nicht wirken.
- Zu entscheiden: jetzt anschließen oder später. Vorschlag: Abenteuern eine Lage geben, als Ziel zulassen und beim Start ins Abenteuerspiel der einzelnen Tour führen. Wird es verschoben, die sieben Ziele bis dahin ausblenden.

### F32 (B) P349, keine Zeile in der Liste. Tragtiere kann man im World Mode nicht wählen
- Fehlt: die Zahl der Tragtiere auf dem Weg ins Basislager. In der einzelnen Tour gibt es sie auf der Packseite.
- Der Spieler merkt: Er sieht nicht, ob Yaks, Maultiere oder Kamele mitgehen und was das spart. Den Preisvorteil verrechnet das Spiel still bei den Trägern.
- Nachweis: `Seiten/Spiel/SpielwertePacken.cs:92-96`, `AufDemAnmarsch` liefert in der Karriere nichts. `Karriere/Geld/GeldFahrt.cs:79-81` rechnet "jeder Leiter mietet welche". Nur im Programm nachgewiesen. Ob die Tiere auf dem Marsch mitlaufen und Verletzte tragen, habe ich nicht geprüft.
- Vorschlag: dieselbe Zeile "Tragtiere mehr oder weniger" auf der Packseite der Karriere.

## Regeln, die in der Liste ganz fehlen (Stichprobe)

Gesucht habe ich nach Regelnummern im Konzept, zu denen es keine Zeile gibt.

| Regel | Worum es geht | Stand |
|---|---|---|
| P46, P331, P344 | Abenteuer | Nicht wählbar, F31 |
| P349 | Tragtiere | Nicht wählbar, F32 |
| P92 | Liste zum Vorbereiten vom Start rückwärts | Gebaut, steht auf der Reiseseite unter "Still to do" (`FahrtSeite.cs:34`, nur im Programm nachgelesen) |
| P245 | Ausrüstung vor Ort einlagern | Gebaut, der Spieler wird gefragt (`Einlagern.cs`, nur im Programm nachgelesen) |
| P21, P26, P172, P214, P346 bis P348 | Route planen, Schnee, grober Plan, Gipfelziele, Regeln am Berg | Nicht als eigene Zeilen geprüft. Vorschlag, sie in die Liste aufzunehmen |

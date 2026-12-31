# Laufende Notizen Prüfer 1 (Rohfassung, der Bericht ist spiel/BERICHT_RED5_1.md)

## Spiel 1, Neuling, Saat 101 (Zugspitze, Reintal)
Will: leichter Berg, keine Fachwörter.
- Reintal (Wanderweg) "too hard for now", schwerste Stelle 7 bis 8, 27 Nächte. Felder bis Fels 7, Route sagt fels 0 (routenfelder.py). wege.py: 2208 Routen betroffen (Feld>=4), 210 mit >=6.
- Nächte: Routenseite 27, Lager 1, Berg 10. Essen 2 Tage.
- Seite "Where and when" zeigt Schwierigkeit/Dauer nicht.
- Zufallsleute gleicher Stufe haben identische Werte.
- Höhe Zugspitze 2.941 (Lager) / 2.962 (3D) / Route 2959.
- Route mitten in der Tour gekürzt (Clear + Take this way): "You are up" bei 793 m, "77 hours, 12 nights to get down", "Climb down" führt bergauf auf 2266 m. Bericht: 18 Tage, "came back down", keine Verletzung, Essen 2 Tage, Rettung im Tagebuch, nicht im Bericht.
- "Why" im Bericht ohne Bezug, "The others wanted it that way".

## Spiel 2, Neuling, Saat 102 (Ben Nevis Mountain Track; Zusatz s02b Ledge Route)
- Mountain Track (Ponyweg) 4 bis 5, Haken und Strickleitern gepackt.
- "Go on" gewählt, Ergebnis: Partner sagt nein, "You turned back before you had really started", keine Wahl nachgeben/bestehen/teilen (Konzept Z. 15393).
- s02b: "Go on", Seilschaft trennt sich ohne Rückfrage, weiter allein.
- Wetter: Lager "A storm is raging today" bei Kopfzeile "3 °C, rain".

## Spiel 3, Neuling, Saat 103 (Snowdon: Llanberis, Crib Goch, Great Slab, Crib Goch)
- Llanberis Path (Touristenweg) "too hard for now", Level 10, 2 Nächte; Bericht Level 1, 9 Stunden. Crib Goch "you can do it".
- "Stay here" zweimal (15 min / eine Stunde) mit gleichem Namen.
- Route mitten in der Tour gekürzt (Clear, Take this way): zweiter Nachweis, "Climb down" führt von 890 auf 1063 m. Bericht: Oben 890 m.
- Great Slab: Abstieg über dieselbe schwere Route.

## Spiel 4, Kletterer 1, Saat 104 (El Capitan, The Nose, allein, Tod endgültig)
- Route ändern in der Wand geöffnet und verworfen, Neustart gleich, Umkehren am Dolt Tower ok.
- Ohne-Seil-Satz trotz Seil. Gezählt mit Saat 201 bis 210: 10 von 10.
- Abstieg über The Nose (Saat 201, 202, 206).

## Korrektur
routenfelder.py und wege.py hatten felder.mmf falsch gelesen (ohne Byte-Ebenen). Jetzt mmf.py. Alte Zahlen (2208, 93) sind falsch.

## Spiel 6 Ende (Saat 106)
- Gipfelszene 7 Uhr früh beginnt mit Abendrot-Satz "You have dawdled" (berg.wird_dunkel 6). Art 29, C.
- "Go on about 2 hours" um 20 Uhr -> nächstes Bild Gipfel 7 Uhr. Automatik prüft Dauern (zeitvergleich in vielspiel.py, art=dauer).
- Abstieg wieder über The Nose selbst (Fund 3).

## Spiel 7 (Saat 107), Entdecker 1. Ziel: eigene Linie an den El Capitan malen und später wiederholen
- Linie gemalt (769 m), Save for later: keine Meldung, Sprung zur Expedition (Art 7). Route ändern: "Your line, 769 m" + Continue, kein Name möglich.
- Planung: 12 Tage Essen, 11 Nächte, Gipfelweg "3 nights to the top", nur 1 Abseilhaken für 769 m mit Rückweg.
- "Go on (No way.)" geklickt -> Spiel kehrt um: "You look up once more, and then you go down. It hurts, and it is right." Keine Rückfrage (Entscheidung.cs Aufloesen: AlleKehrenUm). = Fund 5, jetzt mit Ursache.
- Kill/Neu laden gleich. Nach "New climb" ist die gemerkte Linie weg.

## Spiel 8 (Saat 108), Entdecker 2. Ziel: kurze eigene Linie am Tryfan bis oben
- Routenliste: North Ridge (leichter Grat, hardest 2 to 3) "too hard for now", Level 10, 1 Nacht, 1,679 m. Klettertouren 3 to 4 "you can do it". = Fund 7 (Art 12).
- Vorschlag-Linie 3 genommen, "Standing among climbers about 0". Dreiecke auf der Linie ohne Erklärung.
- "A storm is raging today" bei Kopf "8 °C, rain" (= Fund 14, 2. Fall).
- Partner geht ohne Rückfrage heim ("You go on up, Arnold goes down") = Fund 5, 2. Art: Trennung.
- Verirrt bei 405 m, Essen "Nothing left", Satz "Half portions. The soup is the same..." (Art 29).
- "Bivouac until morning about 18/19 hours" um 8/9 Uhr früh (= Fund 10).
- Kill/Neu laden gleich.

## Spiel 9 (Saat 109), Entdecker 3. Ziel: nur die ersten 41 m einer eigenen Linie und heim
- Fund 1 bestätigt für eigene Linien: von 449 m führt der Abstieg über den Gipfel (917 m), 4 Stunden. Bild lauf/s09b.
- Oben alle drei Wahlen "No way.", auch "Stay here". Text "You are on top... A summit is not always a place to stand" bei 450 m (Art 29).
- Kill/Neu laden gleich.

## Spiel 10 (Saat 110), Leiter 1. Ziel: zehn Leute mit Trägern auf den Everest bringen (Siege, Mai)
- Packseite: 8 Lager. Karte: 5 Lager. Planung: "Camps 5". Fortschritt: "0 of 3 camps". (Art 29)
- Träger mit gleichem Namen (Binod, Mingma Tenzing, Mingma je zweimal). (Art 21)
- "Someone is sick." ohne Namen und ohne Knopf, über Tage. (Art 21)
- "Food" springt: 99, 617, 484, 228, 323, 139, 129, 77, 72, 65 Tage. "Camp 1 Food for 265 days" bei Vorrat 65. (Art 29)
- 16.5.: "Nobody else is coming along any more. Do you go on alone?" Alle ausgeruht, keiner BleibtUnten/Heim im Spielstand. Nach "I go on alone" arbeiten alle weiter. Ursache ExpeditionMorgen.cs Zeile 182 (kl.Count==1, nur der Leiter gilt gerade als gipfelbereit). (Art 29, 16)
- 17.5. bis 29.5.: "The summit team is on its way" + "Nothing to do for you today". Gipfelgruppe laut Spielstand nur [1] = ich, ich raste im Basislager. 12 Tage nichts. (Art 29, 7)
- "Call them back", "Cancel this trip", "Yes, we go home" -> Bericht "How it ended: No way to go on". (Art 29, 20)
- Kill/Neu laden gleich.

## Spiel 11 (Saat 111), Leiter 2. Ziel: will mit Trägern die Annapurna geordnet besteigen (April, With porters, Random team)
Erster Anlauf mit "Not final" nach Neustart ohne Spielstand (so gewollt), neu gespielt (s11b bis s11f), Ablauf gleich.
- Essen "911 Tage" (Vorräte Basislager), während "Ab jetzt halbe Rationen" kommt und Hochlager 0 bis 1 Tag haben. Basislager-Tage = Vorrat / Leute, die gerade dort sind (ExpeditionLager.cs:14), darum 72 bis 937 Tage Sprünge.
- "You are at Camp 1. It is 6 am, and your day is over." (berg.lager_erreicht Nr. 6 ohne Tageszeit-Bedingung)
- Sturmfrage "Go out and secure the tents" + "nobody can go out". Nach der Antwort keine Rückmeldung, dieselbe Frage kommt am selben Datum wieder, Ergebnistext erst einen Tag später (s11c, s11d).
- "Shigeru refuses. Politely, but it is a no." ohne zu sagen was.
- "A camp is gone." Frage (s11e) nennt kein Lager. Zwei Lager zerstört (4714 und 5965 m), gemeldet nur "Camp 1 is gone", Lager 3 fehlt still. Spielstand s11_lagerfrage.
- "Lower down you'll recover faster" während ich im Basislager bin.
- WICHTIG (s11f): Harold und Susumu auf dem Gipfel, Meldung 12.5. Mit "Until something happens" wird der Tag übersprungen, keine Meldung (kern.jsonl s11e: 0 Gipfelsätze). Tag für Tag kommt "Harold and Susumu were on the top at 1 pm". Haltegrund für Gipfel fehlt (ExpeditionLager.cs:268-282, ExpeditionMorgen).
- s11f Ende: "A camp is gone" Frage kommt mehrmals. "Call it off" -> Bericht "How it ended: No way to go on" (wie Spiel 10). Ein Klick "Keep going down" springt bis zum Bericht; Jae-hyun, Toru, Tenzing Gyaltsen (icefall) stehen nur dort, nie vorher gemeldet (kern.jsonl). Spiel 11 fertig.

## Spiel 12 (Saat 112), Leiter 3. Ziel: will mit großem Team auf den Nanga Parbat und alle heil zurückbringen
- Teamseite: "Another team" neben "Random team" legt ein ZWEITES Team an (nicht "anderes Team würfeln"). "Team 2 has nobody yet", Next grau. (Art 20)
- Oberstes Lager = Gipfel: "Camp 8 8,117 m" und "Nanga Parbat 8,117 m". nanga.py: beide Nanga-Routen mit Lagern so, Everest/K2/Manaslu/Dhaulagiri nicht. gipfellager.py (29 Expeditionen, 23 Berge): kein weiterer. (Art 12)
- Nur ich am Nanga Parbat: "There is no place for camps on this route. Go as one rope team instead?", mit zwei Leuten dieselbe Route 8 Lager. (Art 29)
- "0 of 4 camps" bei 8 Lagern.
- "1 week" spult auf der Expedition 10 Tage (3.6. -> 13.6., 18.6. -> 28.6.), Code SpielwerteExpedition.cs:131 (woche ? 10). (Art 20)
- "Someone has died." am 20.7. ohne Namen; Hermann Egli steht erst im Bericht. Text "The mountain is out, in the finest weather" bei Gewitter (berg.pause_nach_tod Nr. 3). (Art 21, 7, 29)
- "Call it off" -> "No way to go on" (drittes Mal). Spiel 12 fertig.

## Spiel 13 (Saat 113), Mitglied 1. Ziel: will nur mitfahren, einmal Nein sagen und heim (Manaslu, drei starke Leute dazu)
- In "Single climb" bin ich immer Leiter, keine Mitglied-Rolle wählbar. Nein = "Stay here today", ohne Rückmeldung. Heim = "Cancel this trip" -> alle heim, Bericht "No way to go on". Speichern/Laden gleich. Spiel fertig.

## Spiel 14 (Saat 114), Mitglied 2. Ziel: will am Matterhorn nur mitgehen, einmal Nein sagen und heim (zwei starke Partner)
- WICHTIG: "Turn back" (weniger als eine Stunde bis unten) -> nächstes Bild 7 Stunden später, 3.907 m hoch. Wieder "Turn back" -> 4.313 m, 7 pm. Dann nur noch "Go on", Gipfel 4 Uhr früh. Nachgestellt mit s14b (gleich). Ursache Entscheidung.cs Aufloesen: will der Spieler umkehren und die anderen weigern sich, nimmt das Spiel "ZusammenDasUngefaehrlichste" aus Sicht des Weigernden. Keine Rückfrage.
- Auf dem Gipfel wieder zweimal "Stay here". "You leave Matterhorn." während man noch oben ist.
- Abstieg unten angekommen, Bericht "You were on top and came back down". Spiel fertig.

## Spiel 15 (Saat 115), Mitglied 3. Ziel: will am Tryfan nur mitgehen, einmal Nein sagen und heim
- "Turn back" um 7 Uhr -> nächstes Bild auf dem Gipfel (482 m). "Domenico shakes a head at every word you say. You are glad to be going down." Wieder übergangen.
- umkehr.py 7000 90: zu mehreren 24 von 59 "Turn back" endeten höher (bis +1.000 m); allein 0 von 67.
- Nach "Turn back"/Gipfel Abstieg, unten Bericht. Spiel 15 fertig (Speichern/Laden gleich).

## Spiel 16 (Saat 116), Vorsichtiger 1. Ziel: wartet am Eiger auf gutes Wetter und kehrt bei Zweifel um
- Ansehen, Beobachten, 5 Tage warten, Set out: "The rescuers have found you alive." im ersten Bild. retter.py: 7 von 13 bei 5 Tagen (mit Ansehen), 0 bei 0 und 2 Tagen. Ursache: Gruppe.beginn bleibt 1.6. (Spielstand), SpielwerteTour.cs:52 / BergtourSuche.cs Verabredet rechnet ab Beginn.
- "The weather is good for the climb." obwohl Sturm am 3. Tag angesagt und 4 Nächte.

- Spiel 17 (Vorsichtiger 2, Saat 117, Mont Blanc, Wechsel Grands Mulets -> Goûter): 3x gewartet, Set out, Notfallmeldung (Ruf + nette Begegnung + 'Go and help' ohne wer), Stay, Retter 7.6. 4 am (Fund 42 bestätigt, Bericht erwähnt Rettung nicht). Neustart gleich. Umkehren nicht möglich, da Set out bis nach dem Gipfel durchlief.
- Spiel 18 (Vorsichtiger 3, Saat 118, Kangchenjunga mit Trägern): Sturmfrage sehr oft (über 10x in 4 Wochen), Essen 116->169->332->656->168 Tage, "storm raging" bei cloudy/fog (17./18.6.), Gipfelteam = Leute im Basislager, "Call them back" -> "Go down, Base camp" im Basislager, Lager 1 Essen 93 Tage bei 56 gesamt, Abbruch von Lager 1 -> Bericht "Highest point 8,516 m" obwohl niemand über Lager 5 (6,792) war (NaechstesLager=Lager.Count wenn alle festen Lager stehen, SpielwerteExpedition.cs:323), "No way to go on" trotz eigenem Abbruch.
- Spiel 19 (Rücksichtslos 1, Saat 119, Eiger): Route Heckmair -> Japanese Direttissima, Essen/Seil/Daunen/Sack/Helm zu Hause gelassen (Warnung "Missing from the backpacks"), danach Startbildschirm "Everything is packed", Rat "Our food won't last that long" bei "Nothing left" allein, "36 hours, 7 nights" neben "Nights on the way 16", Absturz nach 1 Stunde: Bericht Highest point 2,241 (Tod auf 2,296), Fame 20, Titel "A spot at 2,240 m" am Start.
- Spiel 20 (Rücksichtslos 2, Saat 120, Mont Blanc, 3er-Seil): Einstellungen englisch: Feet/Metres vertauscht beschriftet (en.json einstellungen.meter/fuss). "Look for the way" -> Spiel kehrt um (Partner). Tod "Not final": ohne Save weg (gewollt), Save/Load ok. Routenwechsel am Berg ok; Bericht nennt trotzdem Grands Mulets. Gipfelhöhe 3D 4,806 vs Tafel 4,778.
- Spiel 21 (Rücksichtslos 3, Saat 121, K2 Dezember allein, deutsch): Anzeige + Sprache umgestellt ok; Bergtexte englisch (berg.de.json erst 6 Einträge, S7.3 geplant); Losgehen sofort, nur biwakiert am Start, Tod durch Kälte; Bericht "Dauer keine Stunde", "6 Tage gewartet".
- Spiel 22 (Abenteurer 1, Saat 122, Nordpol zu zweit): Essen absichtlich 66 statt ~80 Tage, beim Packen keine Warnung (nur Gewicht), erst am Tag 1 "supplies are getting short"; Tag 2: Essen 66->44 weggeworfen ohne Frage (AbenteuerGefahren.cs:133, nur Rückweg-Bedarf zählt); Kenneth "I'm coming" und gleich "Kenneth cannot go on"; "Go on" geklickt -> "You are getting out" (Partner "I'm not going there").
- Spiel 23 (Abenteurer 2, Saat 122, Ténéré): Umkehren mit Rückfrage ok, Laden gleich, Abschlusskarte zeigt ganze Strecke (Fund 54), "patters on the roof" bei "clear".
- Spiel 24 (Abenteurer 3, Saat 122, Amazonas allein, Essen 1 Tag): Handschuhe im Dschungel, "your minds" allein, Nachtmarsch im Regenwald (Fund 55).
- Sätze geprüft: saetze.py, seilpack.py, seilsatz.py, ueber.py, schalter.py, laden_alt.py.

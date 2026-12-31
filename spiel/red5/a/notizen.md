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

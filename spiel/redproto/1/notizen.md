# Notizen RED Prototyp, Prüfer 1 (Arbeitsstand)

Bedienung: treiber.py (echte Knöpfe in Chrome, echter Kern). Notlagen werden, wo nötig, mit der Probe
der Programmierer (kern.tests/Rettung/Notprobe.cs, Zeile "!not ...") hergestellt, danach nur Knöpfe.

## Spiele
1. g01 Saat 201, Eiger Westflanke 1966, zu fünft. Ziel: Verletzten holen und hinunterbringen. Notlage "voraus".
   gespeichert/geladen gleich; umgekehrt nach der Rettung; Warnung übergangen (Aufbruch im Sturm). Ende: Bericht.
2. g02 Saat 202, Eiger Westflanke 1985, zu viert. Ziel: Rettung anfangen und abbrechen. Notlage "partner".
   gespeichert/geladen mitten im Einsatz gleich; abgebrochen; Warnung übergangen. Ende: Bericht.
3. g03 Saat 203, Everest Südsattel 1975, Belagerung, 8+20, ohne Sauerstoff, selbst eingeteilt. Ziel: Vermisste suchen.
   Notlage "fehlt". gespeichert/geladen bei offener Frage gleich; abgeblasen. Ende: Bericht.

## Vorläufige Funde (Saat, Stelle)
F01 B Bericht verschweigt die Rettung, "You turned back" obwohl gerettet (g01, g02).
F02 A abgebrochene Rettung: Zurückgelassener steht mit Beinbruch am Startplatz im Team (g02, Saat 202, 3.7.1985).
F03 B Abbruch: "Nobody to explain it to. That is the good thing about being alone." beim Zurücklassen; "snow is hard and quick" bei Gewitter (g02).
F04 B "Sauerstoff: Nein", Packseite plant trotzdem Flaschen, 36 in Lager 8 (g03).
F05 = alt 93 nicht behoben: Packseite 8 Lager (5.930 bis 8.360), Expedition 10 Lager (6.123 bis 8.565).
F06 B "Hans and Hans", gleiche Vornamen, Frage "Treat the injuries first" dreimal ohne Namen (g03).
F07 B Tag 12: "Nobody else is coming along any more", 5 gesund, niemand auf bleibt unten; Grund nicht genannt.
    Verdacht Ursache: ohne Flasche 1975 "unmöglich" (HaeltFuerMoeglich), ExpeditionMorgen.cs 203.
F08 B Nach der Rettung: Mann mit Beinbruch bricht wieder mit auf, niemand sagt etwas; "Wait for better weather about 96 hours" am Bahnhof "too dangerous" (g01).
F09 C Rettung: Regen-Satz bei clear (berg.fels_nass), Nachtsatz um 7 Uhr (berg.nacht), "still dark" um 8 Uhr (g03), "That was the whole thing" (g01), "No summit today"/"up again" mit Beinbruch (g03).
F10 C "Go along with the others" ohne zu sagen, was die anderen wollen (g01 Saat 201 15 Uhr, g02).
F11 B/C "goes down to get help" nennt einen, zwei verschwinden aus der Seilschaft (g01, g02), nachprüfen.
F12 C Packen: Charles Ryan trägt zweimal "Piton set with hammer"; drei Aid ladders für Westflanke (g01).

## Alte Funde bisher
18 behoben (Frage nach Laden bleibt offen). 37 behoben (selbst einteilen geht). 93 nicht behoben.

## Spiele 4 bis 11 (1.1.2027)
4. g04 Saat 204, El Capitan Nose 1985 allein, niemandem Bescheid, ohne Seil. Warnungen übergangen, Absturz, "What happened after". Kein Umkehren, kein Speichern am Berg.
5. g05 Saat 205, ebenso, Notlage "fest". gespeichert/geladen zweimal gleich; umgekehrt (Warnung), tot, Bericht, "What happened after".
6. g06 Saat 206, Eiger West 1995 allein, Bescheid gesagt, Notlage "ich" (Beinbruch). geladen gleich; Warnung übergangen; gerettet.
7. g07 Saat 207, ebenso ohne Bescheid. geladen gleich; Warnung übergangen; gerettet (am Bahnhof). Kein Umkehren.
8. g08 Saat 208, Eiger West März 1985 zu viert, Lawine über Probe "verschuettet". geladen gleich; "Watch the slope first"; umgekehrt. Keine Warnung übergangen.
9. g09 Saat 209 / g10 (genau nachgespielt), Eiger West Aug 1985 zu dritt. Hoch in der Wand getrennt, umgekehrt, gerufen, beide tot. Ohne Probe. geladen gleich (g09).
10. g11 Saat 211, Mönch 1966 zu dritt, dann Jungfrau (zwei Ziele). geladen gleich; Warnungen übergangen; beide Male umgekehrt; Bericht.

## Weitere Funde
F01 auch bei mir selbst als Opfer (g06: "You turned back and got down safely" mit Beinbruch und Rettung; g07: "turned back before you had really started"; g08: Lawine und Ausgraben fehlen).
F13 B "Go along with the others" sagt nicht was: g11 = 20 Stunden warten (7 Uhr auf 3 Uhr), danach = Umkehr ohne Gipfel; g10 (Saat 209, 20 Uhr) = in den Tod. Ergänzt F10.
    Code: Entscheiden/BergtourEntscheiden.cs 459 (Als(ihrer, Was.MitDenAnderen), das Eigentlich wird nicht gezeigt).
F14 B g10: gerufen, "Victor and others have reached you. Victor goes down to get help", "Strangers, with sunburned noses" (es sind die eigenen), Frage mitgehen, danach nur noch "Go on" bis beide tot.
    Bericht "There was no rope", Satz beim Sturz "the rope does what ropes do". Emil verschwindet bei der Trennung aus der Liste und ist später wieder da (vgl. F11).
F15 B g09/g10 3.680 m, 6 bis 14 Uhr: immer wieder "Go on", Sätze "It goes easily", "You gain height", Höhe bleibt 3,677 m; erst nach der Trennung "still too far away".
F16 B "eine alte Verletzung" bei ganz frischem Bruch: "You have met before. It is the old thing" (g06, berg.alte_verletzung, BergtourGehen.cs 322).
F17 C Allein: "You look at each other and at the mountain" (g06, g07); am Bahnhof "let down on the rope like a piano" (g07).
F18 C g07 direkt nach dem Beinbruch steht noch "You go around it"; g08 roter Balken "Emergency" bleibt nach dem Ausgraben; Verschütteter sofort "rested" (vgl. alt 62).
F19 C g11: "a good one ... For a moment that is all you want" und im selben Absatz "still too far away".
F20 C Tod: "A fall of 100 m" am Fuß der Route (g04), Höhe und Ort passen nicht zum Bildschirm (g04, g05).
F21 C Allein: "we won't get back down", "Rope or rappel pitons are missing" obwohl Haken gepackt; Knopf "Add a climber" bei Solo (g04).
Alt 43 nicht behoben (Stil vor und zurück macht aus Solo wieder "With partners", g04). Alt 46 behoben (Tod mit Datum, Uhr, Ort).

## Spiele 12 bis 19 (1.1.2027)
12. g12 nur Erkundung (Figur anlegen), zählt nicht.
13.-15. g13/g14/g15 Saat 212, Eiger West Juli 1985, Figur "Sehr gut" mit 25, 60, 80 Jahren. geladen gleich; Warnungen übergangen; g13 umgekehrt, g14/g15 fast oben, Ende im Tal. Alter wirkt kaum (unter den Deckeln des Konzepts), kein Fund.
16. g16 Saat 216, K2 Abruzzi Juni 1975 als Mitglied, Sauerstoff ja, ohne Funk. Bis zum Bericht "Too dangerous". Gespeichert nur nach dem Bericht, kein Abbrechen, keine Warnung.
17. g17 Saat 217, Everest Februar 1980 allein (Dreierteam weigert sich), Umkehr am Basislager.
18. g18 Saat 217 noch einmal: Basislager, nur warten/biwakieren/umkehren, Erfrierungen, Tod im Basislager, Bericht. geladen gleich (Bericht); Warnungen übergangen.
19. g19/g19b Saat 1067, Matterhorn März 1965 zu viert ohne Seil, echter Absturz eines Partners (ohne Probe). geladen gleich; Warnungen übergangen; umgekehrt; alle tot; zweimal gleich nachgespielt.
Spaltensturz: nicht erzeugbar (keine Probe, in den Suchläufen nicht aufgetreten).

## Funde aus Spiel 14 bis 19
F22 B Partner stürzt: derselbe Absatz sagt "You stand around Mark with your hats in your hands. Nobody is any good at speeches." und "It will be close.", Knopf "Climb down to them", Mark steht als "fallen". Abschied verrät den Tod, bevor jemand bei ihm war. Dazu "hangs there for a while / boots come down" (Fehlversuch-Satz) bei ungehaltenem Sturz. Code: Szenen/Beobachter.cs 184; Entscheiden/BergtourGehen.cs 65. (g19, g19b)
F23 B "What is the plan? There is still time." und "Shout and signal for help: I feel fine about this." Nach dem zweiten Rufen fallen alle vier ("No strength left to hold on"), Anzeige nur "panic", nie erschöpft, alles um 1 pm. Code: Notfall/BergtourFestsitzen.cs 31-45. (g19, g19b)
F24 B Um Hilfe rufen gewählt, die Figur klettert stattdessen selbst ab (g14: 3.300 auf 2.900 m, später 2.720 m bis zur Station), ohne Satz dass niemand kommt. Code: Notfall/BergtourFestsitzen.cs 36 (Wage).
F25 B Expedition endet ohne Ansage mit "Too dangerous" (Tag davor "Good weather is coming"). Code: Leiten/ExpeditionMorgen.cs 178-181. (g16)
F26 C "We can see you, says the radio." obwohl Funk "No". Code: Leiten/ExpeditionLager.cs 255. (g16)
F27 B Everest Februar, erster Bildschirm am Basislager: kein "Go on", "You stand in a blind alley", Essen 13 Tage bei 32 Nächten Plan, danach Tod durch Kälte im eigenen Basislager (nur Biwaksack, kein Zelt). (g17, g18)
F28 C Bericht "Injuries and frostbite: none" trotz erfrorener Zehen, weil Tote nicht mitzählen. Code: Szenen/Tourende.cs 57, Expedition SpielwerteExpedition.cs 510. (g18)

## Spiele 21 bis 24
21. g21 Saat 233, K2 Januar 1988 allein: Sturm, Knieverletzung, Biwak im Sturm (Warnung übergangen), geladen gleich, umgekehrt, Bericht.
22. g22 Saat 241, Mönch 1966 zu zweit: eigene Linie gemalt, "Nordrippe Eins", unterwegs auf Lauper-Route umgeplant, Warnung übergangen, geladen gleich, umgekehrt, Bericht.
23. g23 Saat 1067, Matterhorn Juli 1965: Linie gemalt, "Linker Grat", "Save for later", nach Neustart weg. Keine ganze Tour.
24. g24 Saat 1067, Matterhorn Juli 1965 zu dritt: Linie "Kurzer Grat", los, Warnungen übergangen, unterwegs verlängert (31/60 auf 69 Felder), geladen gleich, umgekehrt, Bericht.

## Funde aus Spiel 21 bis 24
F29 C Feld für den Routennamen zeigt den Vornamen ("Harry", "Madeleine") statt des getippten Namens; der Name bleibt aber. BergansichtLinien.cs 494 gegen BergSeiten.cs 17. (g22, g23)
F30 C Karte halb deutsch: "Einmündung der Lauper-Route in the Northeast Ridge" (orte.json massiv_06; daten/namen_am_berg.json 449 nicht angewendet). (g22)
F31 C Zweimal der Knopf "Wait for better weather" (24 h und 1 h) auf demselben Bildschirm. BergtourEntscheiden.cs 179/181. Auch "Rush through" 13 h länger als "Go on" 9 h (g22, g24 12 h gegen 9 h).
F32 B Dieselbe eigene Linie: vorher "Level 6, 654 m, 29 Felder", am Berg ohne Änderung "72 Felder, 1.487 m, Level 7, still too hard". Ursache offen. (g22)
F33 B "Save for later" vor dem Aufbruch wird nicht gespeichert, Menü sagt "Saves by itself"; nach Neustart weg. SpielkernSeiten.cs NachEntscheidung speichert nur bei laufender Tour. (g23)
F34 C "Nights on the way 13" bei 7 Tagen Essen und "Everything is packed"; kurz davor "About 35 hours, 9 nights". Zu alt 75 und alt 32. (g24)
F35 C "a storm is coming ... It turns bad from 3 July on": 3 July ist nur wechselhaft, Wetterfeld "from the sky" zeigt So, Mo gut. SpielwerteGrund.cs 37. (g24)
Zu F09: "The sky opens ..." bei laufendem Sturm (g21); "You are finished. You only go on because stopping would need a decision" nach der Ankunft an der Hütte (g24).

## Spiele 25 und 26: Kindheit (Start nur mit MM_KARRIERE=1, Saat 301, Bayern)
25. h3_kind: Kindheit von 4 bis 18 mit allen festen Touren und der eigenen Tour mit 14. Gespeichert/geladen gleich (Watzmann, Hochkalter 1959), umgekehrt, Warnungen übergangen.
F36 B "Quit" zwischen zwei Touren schließt ohne Nachfrage, nichts ist gespeichert (auf Tour wird gefragt). SpielkernSeiten.cs Beende 194-199. (h2_kind nach Schneibstein)
F37 C Name des Spielstands und Datum darin zeigen 1963 statt des Tourjahrs (1952, 1957). (h3_kind)
F38 weg (war F36).
F39 C Watzmann: "leave in the heat" bei 4 °C. (h3_kind, 11.8.1956)
F40 C Bericht "Highest point 2,434 m", am Bildschirm stand 2,491 m (auch 3,071 statt 3,101, 2,246 statt 2,267). (h3_kind)
F41 C Fleischbank: 7 °C um 7 Uhr, 18 °C um 8 Uhr. (h3_kind)
F42 B Geführte Übungstour Blaueis: Bericht "your own line", "You were first on this route", der 13 Jährige tauft eine Route. Bild F42.
F43 C Speichern derselben Kindheit: "Another climb is saved and not finished. It will be gone." (h3_kind, zweimal)
F44 C Packübung mit 14: "Start climb" sieht bedienbar aus und tut nichts, bis ein Teil gezogen ist. Bild F44.
F45 B Glockner mit 15: "Go down together" gewählt, trotzdem Notfall "Toni cannot go on" mit "At the bottom Toni is telling jokes again. Toni is staggering" und Knopf "It is not far now". Lehrplan.cs 99: "schlimmer" prüft nur "!gewartet", nicht "!umgekehrt".
F46 C Glockner-Bericht: "Time 2 hours", "waited 1 day before setting out", obwohl eine Nacht am Berg. (h3_kind)
F47 C Mit 16 und 17 wörtlich dieselbe Szene (Kirchmair nimmt einen anderen). (h3_kind)
26. h4_kind Saat 302, Schweiz (Grindelwald): ganze Kindheit mit den jeweils anderen Antworten, gespeichert/geladen gleich (Säntis 1959), umgekehrt, Warnungen übergangen. F45 ein zweites Mal (Mönch). F40 (2,757 statt 2,799), F42 (your own line am Schilthorn).
F48 C Mit 16 an der Jungfrau: Gipfel "around 11 pm", von 2 pm bis 11 pm kein Satz, die Nacht wird nicht erwähnt. (h4_kind, 9.7.1961)

## Spiele 27 bis 31: Abenteuer
27. h5 Saat 401, Grönland 1975, halbe Rationen (Warnung "Only on half rations" übergangen), geladen gleich, bis zum Ende (18 Tage). Kein Umkehren.
28. h6 Saat 402, Taklamakan ohne Kamele mit 4 Tagen Essen: "Go on" gewählt, Spiel kehrt um. h6b genauso, vorher geladen gleich.
29. h7 Saat 403, Grand Canyon mit 1 Tag Essen, geladen gleich, angekommen.
30. h7b Saat 403, ebenso, "Turn back" mit Rückfrage, Bericht "gave up", geladen gleich.
F49 B "Go on" (No way) gewählt: sofort Bericht "You gave up and got out safely", Begleiter "I'm not", keine Frage, obwohl der Knopf "Go on alone" da war. AbenteuerEntscheiden.cs Einigen (Leiter hat das letzte Wort). Bild F49. (h6, h6b Saat 402)
F50 C Ankunftstag: "you will be there today" und "Day 3, and you have done it" im selben Absatz. (h5, h7)
F51 C Grönland: 10 °C klar und "It snows. Your shoulders turn white". (h5, Tag 17)
F52 C Grönland: "Half portions" an Tag 2, an Tag 8 "From now on there are half rations". (h5)

## Spiele 32 bis 36 (Rettung auf Expedition, Durst, Zugspitze)
32. g32: Rettung auf Expedition, Probe "!not voraus" (nur für Touren gedacht, KERN FEHLER ist Folge der Probe, kein Spielfehler). Neu begonnen.
33. g33: Expedition, Probe "!not fehlt" (Spieler nach Lager 1 gesetzt, bis zu zwei Bergsteiger vermisst), selbst gesucht.
34. g34 Saat 263: Expedition mit Arthur (Lungenentzündung), Suche nach Fabio und Dennis (Probe "!not fehlt"), Bericht.
35. g35 Saat 264: K2 Juni 1986 Belagerung, ohne Probe, Wochenknopf.
36. g36 Saat 301: Zugspitze Reintal 1975, Spieler und Trevor Wilson.

## Funde aus Spiel 33 bis 36
F53 B Suche abgebrochen: nächste Seite "Nothing new up there today", Fabio und Dennis fehlen in der Teamliste, keine Todesmeldung; Bericht führt beide als tot am 12. Juni. ExpeditionSuche.cs NachDerSuche ~117, ExpeditionNot.cs Bekannt 52. (g34, Probe)
F54 A Verdursten in Lager 1 beim "1 week"-Knopf: kein Halt, keine Frage, niemand geht hinunter, Basislager 100 m tiefer mit 80 Tagen Essen. g35 ohne Probe: drei Tote am 17. Juli auf 5,076 m. g34 (mit Probe) ebenso am 21. Juni. Ursache offen.
F55 B "Nobody here is sick" im Lagerdialog trotz Lungenentzündung (Teamliste und "Arthur needs help" sagen krank). ExpeditionLager.cs 154 und 169 IstKrank. "Arthur needs help" hat keinen Knopf. (g34)
F56 C Karte "Camp 1 Food for 0 days", Vorratsseite "25 daily rations". ExpeditionLager.cs ~263. (g34)
F57 C Kranker ins Basislager geschickt reist für immer ab, nur Stimmungssatz, darüber "Nothing new up there today". ExpeditionMorgen.cs 63/72 (gewollt P65/P192, Satz unklar). (g34)
F58 C "X sits down and cannot go on" ohne Folge und Erklärung (g33, g34 viermal). en.json koerper.zusammengebrochen.
F59 B Lungenentzündeter wird höher geschickt, keine Warnung (nur "solo" wird gezeigt). (g34)
F60 C "There is Fabio ... You run" und zugleich "1,390 m to go. About 15 hours, 3 nights to go". (g34)
F61 A Bericht: nach "What happened after" und zurück auf "The climb" springen Zeit und höchster Punkt (21 Tage/5,829 m zu 63 Tage/7,294 m; g35 47 Tage/5,076 zu 57 Tage/5,901). 2 von 2.
F62 C K2 mit 10 Lagern: Namen abgeschnitten ("Y...", "H.. gil"), "Camp 1" und "Base camp" übereinander. (g35)
F63 C Wanderweg Zugspitze, Rettungsabstieg: "You and Stephen Kennedy do not agree", Stephen Kennedy kam vorher nicht vor, kein Anlass, keine Folge. berg.uneinig 3. (g36, 1,340 m, 3. Juni 9 pm)

## Letzte Läufe (Alte Funde, Lawine 2, Spaltensuche)
F64 C Mont Blanc Grands Mulets: auf 3,424 m nach Stunden Startsätze ("You stand at the start on your own ... You start climbing", "The foot of the climb"). s602, p612, p613, p616, p617, p618, j302. q618 = p618 nachgespielt.
g43 Saat 308: zweite Lawine (Probe "!not verschuettet"), gespeichert/geladen gleich, Warnung übergangen (Aufbruch im Sturm), ausgegraben, Partner tot, umgekehrt. Danach "Alone you find your own speed, and it is a good one today" (gehört zu F03).
s601 bis s608, p611 bis p619: Spaltensturz am Mont Blanc gesucht, 17 Touren, keiner.
u500 bis u509: Umkehren 10 von 10 befolgt. w520 bis w525: 5 Tage warten, keine Retter. g37 bis g42: alte Funde (Profil, Route ansehen, Laden, Rucksäcke, Alleingang, Nanga Parbat).

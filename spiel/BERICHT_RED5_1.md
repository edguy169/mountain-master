# Bericht RED5, Prüfer 1 (der Spieler)

Stand: Schlussbericht, 24 von 24 Spielen. Geprüfter Stand: Zweig red5, 6e7076e.

## Eine Seite in einfachen Worten

Die wichtigsten Punkte:

1. "Umkehren" wird übergangen. Wer nicht allein ist und umkehren will, wird oft trotzdem weiter nach oben geführt, in Tests in 24 von 59 Fällen, teils 1.000 Höhenmeter.
2. Wer vor dem Losgehen ein paar Tage auf gutes Wetter wartet, wird beim ersten Schritt von Rettern "gesucht" und "lebend gefunden".
3. Wer unterwegs die Route kürzt oder eine eigene Linie malt, steigt beim "Abstieg" erst wieder nach oben, oft bis auf den Gipfel.
4. Am El Capitan klettert die Figur schwere Stellen ohne Seil, obwohl niemand Free Solo gewählt hat.
5. Ich klicke "Go on" und das Spiel kehrt um oder trennt die Seilschaft, ohne mich zu fragen.
6. Wer auf der Expedition vorspult, erfährt nicht, dass seine Leute auf dem Gipfel standen. Tote werden teils nie beim Namen genannt.
7. Am Nanga Parbat steht das oberste Lager genau auf dem Gipfel.
8. Essensanzeige und Dauerangaben an den Knöpfen stimmen oft nicht. "1 week" sind zehn Tage.
9. In der englischen Fassung sind die Einheiten vertauscht beschriftet: "Feet and Fahrenheit" steht da, gezeigt werden Meter.
10. Nach einem Abbruch nennt der Bericht als höchsten Punkt ein Lager, in dem nie jemand war (8.516 statt 6.792 m).
11. Am Nordpol wirft die Gruppe Essen weg, obwohl es schon nicht reicht. Zu wenig Essen wird erst nach dem Losgehen gemeldet.
12. Nach einem Abbruch zeigt die Karte im Abenteuer die ganze Strecke als gegangen. Nach einer Woche am K2 steht "Dauer keine Stunde".

Was gut lief: Speichern und Laden hat in 23 von 24 Spielen den richtigen Stand gezeigt. Das Spiel ist nie abgestürzt. Allein klappt "Umkehren" immer, im Abenteuer 2 von 2 Mal. Alle 64 Pfeile auf den Aufbauseiten tun etwas.

Die Zahlen: 6 schwere Funde (A), 17 mittlere (B), 35 kleine (C).

## Funde Schwere A (Absturz, kaputter Spielstand oder klar falsches Ergebnis), 6 Stück

### 1 (A, Art 20 und 6) Gekürzte Route: "Abstieg" führt nach oben
- Erlebt: Route mitten in der Tour geändert, so dass sie dort endet, wo ich stehe. Das Spiel sagt "You are up" auf 793 m, nennt 12 Nächte für den Abstieg, und "Climb down" führt bis 2.266 m hinauf.
- Nachstellen: Saat 101, Zugspitze, Reintal. Losgehen, ein paar Mal "Go on", "Change the route", "Clear", "Take this way", "Climb down". Zweiter Nachweis Saat 103, Snowdon, Crib Goch: von 890 m auf 1.063 m.
- Erwartet: Ich gehe von hier nach unten.
- Bekommen: Erst hinauf, dann hinunter. Bericht "Top of the route a spot at 790 m", 18 Tage bei 2 Tagen Essen.
- Ursache: spiel/kern/Seiten/Spiel/SpielkernTour.cs, Hinueber (Zeile 27 bis 36). Für eine Linie ohne festen Namen wird nur die höchste erreichbare Stelle des leichten Wegs genommen (Abbruch nach dem ersten Treffer von oben), nicht die nächste.
- Wo noch: LenkeUm und der Start mit selbst gemalter Linie nutzen dieselbe Stelle. Bestätigt mit eigener Linie: Saat 109, Tryfan, 41 m gemalt, Abstieg von 449 m über den Gipfel auf 917 m.
- Vorschlag: Unter allen erreichbaren Stellen den kürzesten Weg nach unten nehmen, auch den eigenen Weg zurück.

### 2 (A, Art 6 und 29) Free Solo ohne Wahl
- Erlebt: Allein am El Capitan mit Seil und 24 kg Gepäck, "Free climbing: No". Mitten in der Wand: "You climb with nothing on you but your clothes. There is no second try on this one."
- Nachstellen: Saat 104 und 201 bis 210, The Nose, allein, Figur mit Fels 8 und Nerven 8, Tod beliebig, immer "Go on".
- Erwartet: Allein heißt selbst gesichert (Konzept, Liste "Der Stil ändert die Liste": "Man sichert sich selbst"). Ohne Seil nur, wenn ich es wähle.
- Bekommen: In 10 von 10 Durchgängen ein Satz über Klettern ohne Seil. Die Stellen der Route haben Fels 6 bis 8.
- Ursache: spiel/kern/Karriere/Fern/Fernblick.cs, etwa Zeile 270. Bei einer Person wird "ohne Seil" immer mitgeprüft und genommen, wenn es unter der gespürten Gefahr liegt und schneller ist.
- Wo noch: jede Tour allein mit Seil.
- Vorschlag: "Ohne Seil" in steilem, schwerem Gelände nur bei gewähltem Stil oder nach Rückfrage.

### 41 (A, Art 6) "Turn back" wird übergangen
- Erlebt: Am Matterhorn "Turn back, less than an hour to get down" gewählt. Nächstes Bild 7 Stunden später auf 3.907 m. Noch einmal "Turn back": 4.313 m. Danach nur noch "Go on" bis zum Gipfel.
- Nachstellen: Saat 114, Matterhorn Hörnligrat, zwei starke Partner ("Among the best at home" durch zweimal den Pfeil und hinzufügen), "Set out", "Go on", "Turn back", "Turn back". Zweimal gleich. Ebenso Saat 115 (Tryfan, "Turn back" endet auf dem Gipfel) und Saat 116 (Eiger).
- Gemessen: `python3 spiel/red5/a/umkehr.py 7000 90 0`: zu mehreren 24 von 59 "Turn back" endeten höher. Allein (`... 7000 90 1`): 0 von 67.
- Erwartet: Ich kehre um, oder ich werde gefragt: nachgeben, darauf bestehen oder allein gehen.
- Ursache: spiel/kern/Entscheiden/Entscheidung.cs, Aufloesen (etwa Zeile 236 bis 258). Will der Spieler umkehren und weigern sich die anderen, nehmen alle zusammen das "Ungefährlichste" aus Sicht dessen, der sich weigert, meist also weiter.
- Wo noch: jede Tour zu zweit oder mehr, hinauf. Im Abstieg derselbe Zweig.
- Vorschlag: Die Wahl des Spielers gilt für ihn selbst immer. Weigern sich andere, fragen.

### 42 (A, Art 29 und 16) Retter beim ersten Schritt
- Erlebt: 5 Tage auf Wetter gewartet, "Set out". Erstes Bild: "The rescuers are searching for you. The rescuers have found you alive."
- Nachstellen: Saat 116, Eiger West Flank: zweimal ansehen bzw. beobachten, dreimal "Wait a day", "Set out". `python3 spiel/red5/a/retter.py`: Eiger mit Ansehen und 5 Tagen 7 von 13, ohne Ansehen 2 von 6, bei 0 bis 4 Tagen 0. Snowdonia 0 von 6.
- Ursache: Die Gruppe behält als Beginn den geplanten Tag (Spielstand: beginn 1.6., jetzt 6.6.), SpielkernTour.cs Zeile 52. BergtourSuche.cs, Verabredet rechnet die Rückkehr ab diesem Beginn.
- Wo noch: jede Tour, die man nach Wartetagen beginnt, wo es eine Rettung ohne Funk gibt. Bestätigt am Mont Blanc (Saat 117, 3 Tage gewartet): Retter am 7. Juni, die Tour lag im Plan. Der Abschlussbericht sagt nichts von einer Rettung, nur "You were on top and came back down".
- Vorschlag: Beginn auf den Tag des Losgehens setzen.

### 44 (A, Art 29 und 12) Höchster Punkt ist erfunden
- Erlebt: Expedition am Kangchendzönga abgebrochen. Niemand war je über Lager 5 (6.792 m). Bericht: "Highest point 8,516 m".
- Nachstellen: Saat 118, Kangchenjunga, "With porters", einen Monat früher, bis alle Lager bis 5 stehen, "Planning", "Cancel this trip", "Yes, we go home", "Keep going down".
- Ursache: SpielwerteExpedition.cs Zeile 323 nimmt das Lager vor "NaechstesLager". Stehen alle geplanten Lager, liefert Expedition.cs Zeile 133 die Zahl aller Plätze, also das oberste Lager im Plan.
- Wo noch: jede Expedition ohne Gipfel, bei der alle geplanten Lager stehen und darüber noch Plätze liegen.
- Vorschlag: Die höchste Stelle nehmen, an der wirklich jemand war.

### 45 (A, Art 20) Einheiten vertauscht beschriftet
- Erlebt: Einstellungen zeigen "Units: Feet and Fahrenheit", das Spiel zeigt Meter und Celsius. Ein Klick, Anzeige "Metres and Celsius", jetzt kommen Fuß und Fahrenheit.
- Nachstellen: Neuer Spielerordner, "Settings", Pfeil bei "Units", dann eine Tour öffnen. Saat 120.
- Ursache: spiel/texte/en.json Zeile 451 und 452, die beiden Texte sind vertauscht. de.json ist richtig.
- Vorschlag: Die zwei Texte tauschen.

## Funde Schwere B (Regel fehlt oder wirkt nicht, Spieler wird übergangen), 17 Stück

### 3 (B, Art 12 und 6) Abstieg über die Wand trotz leichtem Weg
- Erlebt: Nach "The top of the Nose" seilt die Figur The Nose hinunter. Bericht "Up The Nose, down The Nose". Gefragt werde ich nicht, "Change the route" gibt es oben nicht.
- Nachstellen: wie Fund 2, Saat 201, 202, 206.
- Erwartet: Der übliche Abstieg zu Fuß (East Ledges oder Wanderweg), Protokoll Abschnitt 5.
- Ursache: spiel/kern/Teams/SpielkernTeams.cs, Abstieg (Zeile 78 bis 85). Der leichte Weg zählt nur, wenn er im selben Feld endet oder höchstens 300 m entfernt ist (im Code als ANNAHME markiert). Vom Ausstieg der Nose sind es 441 m und 849 m.
- Wo noch: Great Slab am Snowdon (Saat 103, "Up Great Slab, down Great Slab"). Jede Route, deren Ausstieg weiter als 300 m vom leichten Weg liegt.
- Vorschlag: Grenze anheben oder den Ausstieg mit dem leichten Weg verbinden.

### 4 (B, Art 12 und 29) Wanderweg verlangt Klettern
- Erlebt: Zugspitze durchs Reintal: "too hard for now", "Hardest spot 7 to 8", Strickleitern und Haken im Rucksack, stundenlang Klettertexte auf 793 m.
- Nachstellen: Saat 101, Juni 1975.
- Bekommen: Die Route nennt für alle Abschnitte Fels 0 bis 1. Die Felder der Karte haben im Abschnitt "Partnachklamm, Forstweg und Karrenweg" bei 29 von 104 Feldern Fels 4 bis 7.
- Ursache: Das Spiel rechnet mit den Feldern (spiel/kern/Welt/Gelaende.cs), der Wert des Abschnitts zählt nicht.
- Wo noch: Skript spiel/red5/a/wege.py über 320 Karten: 217 Routen haben Wegabschnitte mit Feldern ab Fels 4, 17 davon ab Fels 6, 7 reine Wege-Routen (darunter Ben Nevis Mountain Track mit Fels 4).
- Vorschlag: Auf Wegabschnitten die Feldwerte deckeln.

### 5 (B, Art 6 und 29) Partner sagt nein, ich werde nicht gefragt
- Erlebt: Partner sagt "We should go back", ich wähle "Go on". Danach ist die Tour zu Ende ("You turned back before you had really started") oder die Seilschaft trennt sich. In einem Fall steht danach "You look up once more, and then you go down. It hurts, and it is right.", obwohl ich weiter wollte.
- Nachstellen: Saat 102 (Ben Nevis Mountain Track, Ledge Route), Saat 107 (El Capitan, eigene Linie, Team wie vorgeschlagen, erstes "Go on"), Saat 108 (Tryfan, eigene Linie: "You go on up, Arnold goes down").
- Erwartet: Konzept (Er führt): nachgeben, darauf bestehen oder teilen.
- Ursache: spiel/kern/Entscheiden/Entscheidung.cs, Aufloesen (etwa Zeile 233 bis 255). Weigert sich jemand, wird sofort geteilt, und geht das nicht, kehren alle um. Eine Rückfrage kommt dort nicht vor.
- Wo noch: jede Tour zu zweit oder mehr, sobald sich jemand weigert.
- Vorschlag: Vor dem Umkehren oder Teilen die drei Antworten zur Wahl stellen.
- Auch beim Suchen des Weges: "Look for the way" gewählt, es kommt "You turn round", weil der Partner heim will. Saat 120, Mont Blanc, zweimal gleich.
- Auch im Abenteuer: Saat 122, Nordpol, "Go on" gewählt, Antwort "No. I'm not going there.", danach "You say it ... You are getting out." Die Reise ist vorbei.

### 15 (B, Art 8 und 6) Ein Klick kostet Tage statt Stunden
- Erlebt: "Go on, about 10 hours" geklickt, nächstes Bild 47 Stunden später. Dazwischen wurde nichts gefragt.
- Nachstellen: `python3 spiel/red5/a/vielspiel.py aus.jsonl 3016 1` (Hanuman Tibba, Dezember). Ebenso Saat 2061 ("about 9 hours", 26 Stunden) und 4005 ("Look for the way, about an hour", 25 Stunden). Von Hand Saat 106: um 20 Uhr "Go on, about 2 hours", nächstes Bild der Gipfel um 7 Uhr.
- Erwartet: Die Angabe am Knopf stimmt ungefähr, oder das Spiel hält an.
- Bekommen: In 108 Automatikspielen waren 32 von 559 Klicks mit Dauerangabe mehr als doppelt so lang und über 5 Stunden länger, verteilt auf 13 Spiele.
- Ursache: offen.
- Vorschlag: Vor einer Nacht oder einer langen Pause anhalten und fragen.

### 16 (B, Art 29 und 7) Route ansehen und zurück ändert die Planung
- Erlebt: Ich sehe mir beim Ändern East Ledges an, tippe auf der Packseite "Back" und bleibe bei The Nose. Jetzt steht "Nights on the way: none" statt 3, und der Wettersatz klingt, als sei es ein Tagesausflug.
- Nachstellen: Saat 106, allein, The Nose. "Change the route", East Ledges, "Plan East Ledges", "Back". Zweimal nachgestellt. Nur die Routenliste ansehen ändert nichts. Der Rucksack bleibt richtig.
- Ursache: offen.

### 17 (B, Art 6) Alleingang ohne Seil startet um Mitternacht
"You could leave around 12 am", in 6 von 6 Saaten (105, 301 bis 305). Ich kann keine andere Zeit wählen und klettere im Dunkeln. Das Konzept erlaubt Nachtstarts. Frage an den Auftraggeber: Soll an Sommerwänden im Morgengrauen gestartet werden (mein Vorschlag)? Nebenbei: Startzeiten am Vorabend werden auf 0 Uhr geschoben (SpielkernTeams.cs Zeile 134).

### 27 (B, Art 7) Vorspulen verschluckt den Gipfelerfolg
- Erlebt: "Until something happens" springt von 9. auf 13. Mai. Dass Harold und Susumu am 11. oben waren, erfahre ich nie. Die Meldung kommt am 12. Mai.
- Nachstellen: Saat 111, Annapurna, Mai 1975, With porters, Random team. Zweimal derselbe Spielstand: mit "Until something happens" kein Gipfelsatz im ganzen Protokoll, mit "1 day" am 12. Mai "Harold and Susumu were on the top at 1 pm".
- Ursache: spiel/kern/Leiten/ExpeditionLager.cs, Weiter (etwa Zeile 270 bis 282). Ein Gipfel ist kein Grund anzuhalten, und gezeigt wird nur der letzte Tag.
- Wo noch: alle Meldungen eines übersprungenen Tages, soweit sie kein Haltegrund sind. "1 week" läuft durch dieselbe Schleife (nicht einzeln nachgestellt).
- Vorschlag: Beim Gipfel anhalten oder die Meldungen aller übersprungenen Tage zeigen.

### 28 (B, Art 21 und 7) Tote ohne Namen
- Erlebt: "Someone has died." ohne Namen. Wer es war, steht erst im Schlussbericht.
- Nachstellen: Saat 112, Nanga Parbat, am 20. Juli (Hermann Egli). Saat 111: beim letzten Klick "Keep going down" sterben Berichten nach drei Leute (Jae-hyun, Toru, Tenzing), vorher nie gemeldet.
- Erwartet: Name und Ursache, sobald das Basislager davon weiß.
- Ursache: offen.

### 29 (B, Art 12) Hochlager auf dem Gipfel
- Erlebt: Lagerliste "Camp 8 8,117 m", darüber "Nanga Parbat 8,117 m".
- Nachstellen: `python3 spiel/red5/a/nanga.py`. Beide Nanga-Routen mit Lagern (Rakhiot, Diamir). Auch Saat 112.
- Wo noch: nicht bei Everest, K2, Manaslu, Dhaulagiri (je ein bis zwei Routen) und nicht in 29 gewürfelten Expeditionen an 23 Bergen (gipfellager.py).
- Ursache: offen.

### 30 (B, Art 29 und 7) Gipfelgruppe besteht nur aus mir und steht still
- Erlebt: "Nobody else is coming along any more. Do you go on alone?", obwohl alle neun ausgeruht sind und weiterarbeiten. Danach 12 Tage lang "The summit team is on its way", während ich im Basislager raste und "Nothing to do for you today" lese.
- Nachstellen: Saat 110, Everest South Col, Siege, Mai 1975, Random team, am 16. Mai.
- Ursache: spiel/kern/Leiten/ExpeditionMorgen.cs Zeile 182: ist gerade nur der Leiter gipfelbereit, gilt das als "niemand sonst kommt mit". Warum er dann nicht losgeht, ist offen.
- Ebenso am Kangchendzönga (Saat 118): "The summit team is on its way", die Gipfelleute sitzen im Basislager. Nach "Call them back" steht bei ihnen "Go down, Base camp".

### 31 (B, Art 29 und 8) Essensanzeige führt in die Irre
- Erlebt: "Supplies, Food 911 days" in einer Expedition von 88 Tagen, gleichzeitig "From now on there are half rations" und Hochlager mit 0 oder 1 Tag. Der Wert springt: 106, 475, 937, 467, 911, 415 Tage (Saat 111), 99, 617, 228, 72 (Saat 110), 117, 262, 431, 115 (Saat 112).
- Ursache: ExpeditionLager.cs Zeile 14: Tage = Vorrat geteilt durch die Leute, die gerade dort sind (bei niemandem: für einen).
- Wo noch: jede Expedition, auch jedes einzelne Lager in der Liste.
- Vorschlag: Tage für die ganze Mannschaft rechnen.
- Kangchendzönga (Saat 118): 116, 169, 332, 656, 168, 640 Tage in wenigen Wochen. Lager 1 zeigt "Food for 93 days", die Summe darunter 56 Tage.

### 46 (B, Art 29 und 21) Notfall ohne Not
- Erlebt: Rote Meldung "Emergency": "That was a shout ... from here it looks easy. Strangers ... You get along at once." Knöpfe "Go and help" und "Stay with your own plan". Wem und wobei geholfen werden soll, steht nirgends.
- Nachstellen: Saat 117, Mont Blanc, "Change the route" auf Goûter, dreimal "Wait a day", "Set out". 4.250 m, 6. Juni.
- Ursache: Die Hilfefrage bekommt nur den Ruf vorangestellt (Szenenfolge.cs Zeile 217), darunter stehen die Sätze für eine freundliche Begegnung (berg.andere_gruppe, berg.andere_gesehen).
- Wo noch: jede Hilfefrage, wenn im selben Bild eine Begegnung gemeldet wird.
- Vorschlag: Sagen, wer in Not ist und was er hat, und die Begegnungssätze dann weglassen.

### 47 (B, Art 29 und 8) "Everything is packed" ohne Essen und Seil
- Erlebt: Essen, Seil, Daunen, Biwaksack und Helm zu Hause gelassen. Beim Packen warnt das Spiel. Danach steht am Start "Everything is packed", 16 Nächte, 0 Tage Essen.
- Nachstellen: Saat 119, Eiger, Route "Japanese Direttissima", im Packen die Teile nach "Stays at Starting point" legen, "Start climb".
- Dort auch: allein, Essen "Nothing left", der Rat sagt "Our food won't last that long". "About 36 hours, 7 nights to the top" neben "Nights on the way 16".
- Vorschlag: Am Start die Warnung wiederholen.

### 51 (B, Art 29) Nach einer Woche am Berg steht "Dauer keine Stunde"
- Erlebt: K2 im Dezember allein, sofort los, sechs Tage am Startpunkt biwakiert, am 7. Dezember erfroren. Abschlussbericht: "Dauer keine Stunde", "Vorher unten 6 Tage gewartet". Gewartet hatte ich nie.
- Nachstellen: Saat 121, Deutsch, K2 Abruzzi, Dezember, allein, losgehen und jedes Mal bleiben oder biwakieren.
- Erwartet: etwa 6 Tage Dauer, keine Wartezeit.
- Ursache: spiel/kern/Szenen/Tourende.cs Zeile 44 bis 47 und spiel/kern/Tour/Tourverlauf.cs Zeile 133. Die Dauer zählt erst ab dem Verlassen des Startfelds. Bis dahin gilt alles als Warten.
- Wo noch: jede Tour, bei der die Gruppe länger am Startfeld bleibt.
- Vorschlag: Ab "Set out" zählen.

### 52 (B, Art 16 und 8) Zu wenig Essen fällt erst nach dem Losgehen auf
- Erlebt: Beim Packen keine Warnung zum Essen. Gleich nach "Set off" heißt es "The supplies are getting short".
- Nachstellen: Saat 122. Nordpol mit 66 Tagen Essen bei 80 Tagen Strecke. Ténéré mit 8 Tagen Essen, nächstes Essen in 10 Tagen. Amazonas mit 1 Tag Essen bei Dörfern jede Woche.
- Erwartet: Die Warnung steht beim Packen, wo ich noch etwas ändern kann.
- Bekommen: 3 von 3 Mal erst unterwegs. Beim Nordpol warnt das Packen nur vor zu viel Gewicht.
- Ursache: offen.
- Wo noch: alle Abenteuer. Ähnlich Fund 35 (Lagerfrage erst nach "Start climb").
- Vorschlag: Dieselbe Rechnung schon auf der Packseite zeigen.

### 53 (B, Art 6 und 12) Essen wird weggeworfen, obwohl es schon zu knapp ist
- Erlebt: Am Nordpol fehlt Essen (66 von 80 Tagen). Am zweiten Tag: "You eat as much as you can, and the rest stays here." Die Anzeige fällt von 66 auf 44 Tage. Gefragt werde ich nicht.
- Nachstellen: Saat 122, "On skis to the North Pole", zu zweit, Essen auf 66 Tage, "Set off", "1 day".
- Erwartet: Protokoll, klarer Menschenverstand: Niemand lässt zurück, was er zum Überleben braucht.
- Ursache: spiel/kern/Abenteuer/AbenteuerGefahren.cs Zeile 131 bis 135. Behalten wird nur, was für den nächsten Ausweg reicht, nicht für die Strecke.
- Wo noch: jedes Abenteuer, bei dem die Gruppe mehr als einmal gehen muss, um alles zu ziehen.
- Vorschlag: Fragen, und nie unter den Bedarf bis zum Ziel gehen.

### 54 (B, Art 29) Abschlusskarte zeigt die ganze Strecke als gegangen
- Erlebt: Aufgegeben nach 12 von 767 km. Die Karte im Abschlussbericht ist trotzdem bis zum Nordpol durchgezogen rot.
- Nachstellen: Saat 122, ein Abenteuer abbrechen und "To the report".
- Bekommen: 3 von 3 Mal (12 von 767 km, 345 von 610 km, 821 von 6.200 km).
- Ursache: spiel/oberflaeche/seiten_abenteuer.js Zeile 35: ohne gegangenen Teil und ohne Standort wird die ganze Linie als gegangen gemalt. Der Bericht übergibt keinen Standort (spiel/kern/Seiten/Spiel/SpielwerteAbenteuer.cs Zeile 298 und 331).
- Wo noch: Auch vor der Reise (Ortswahl) ist die ganze Linie durchgezogen.
- Vorschlag: Nur bis zur weitesten Stelle durchziehen, den Rest gestrichelt.

## Funde Schwere C (klein), 35 Stück

### 6 (C, Art 29) Nächte und Dauer widersprechen sich
Routenseite 27 Nächte, Expedition 1 Nacht, am Berg "About 60 hours, 10 nights". Saat 101.

### 7 (C, Art 8 und 29) Einschätzung passt nicht zum Verlauf
Llanberis Path "too hard for now", Level 10, 2 Nächte. Die Tour dauert 9 Stunden, Level 1. Saat 103. Ursache offen.
Wo noch: Tryfan North Ridge (Saat 108), schwerste Stelle 2 bis 3, Level 10, 1 Nacht, "too hard for now". Daneben Milestone Buttress mit 3 bis 4 und "you can do it".

### 8 (C, Art 8) "Where and when" zeigt keine Schwierigkeit
Weder Schwere noch Dauer noch Warnung vor dem Weiter. Erst in "See it in 3D" sichtbar.

### 9 (C, Art 20 und 21) Zweimal "Stay here"
Gleicher Name, einmal 15 Minuten, einmal eine Stunde. Saat 101, 103, 104, auf jedem Gipfel.

### 10 (C, Art 12) "Bivouac until morning" am Morgen
Um 7 Uhr auf dem Gipfel wird "Bivouac until morning, about 21 hours" angeboten. Saat 104 und 202. Saat 108 um 8 und 9 Uhr früh: 19 und 18 Stunden.

### 11 (C, Art 29) Sonne um 2 Uhr nachts
"The sun has gone behind the mountains" um 2 Uhr nachts auf der Nose. Saat 201.

### 12 (C, Art 21) Liste "Why" ohne Zusammenhang
Im Bericht steht "Why" ohne Frage davor, darunter "Around 8 am (Rush through). The others wanted it that way." Saat 101.

### 13 (C, Art 21) Szene nur mit Zitat
Eine Szene ohne Text, nur "Come on. It won't get any easier". Saat 101, einmal gesehen.

### 14 (C, Art 29) "A storm is raging" bei Regen
Expedition sagt Sturm, die Kopfzeile "3 °C, rain". Saat 102. Ebenso Saat 108 mit "8 °C, rain".

### 18 (C, Art 7) "Save for later" ohne Rückmeldung, Linie beim nächsten Ausflug weg
Kein Hinweis, kein Name, Sprung zur Expedition. Nach "New climb" steht die Linie nicht mehr da. Saat 107.

### 19 (C, Art 29) "Half portions" ohne Essen
Kopf "Food: Nothing left", Text "Half portions. The soup is the same, only there is more water in it." Saat 108.

### 20 (C, Art 29) Abendrot am Morgen
Gipfel um 7 Uhr früh, erster Satz "The light turns yellow, then red, then thin. You have dawdled somewhere today." Saat 106. Text berg.wird_dunkel 6.

### 21 (C, Art 29 und 8) Abseilhaken fehlen im Rucksack unterwegs
Packseite 24 kg mit 21 Abseilhaken (3,1 kg), am Berg "Backpacks" 20,9 kg ohne sie. Saat 106. Ursache: SpielwertePacken.cs, Rucksaecke zeigt nur Ausrüstungsstücke und Essen. Ob die Haken zum Abseilen noch zählen, ist offen.

### 22 (C, Art 21 und 29) "Take this way" ohne Änderung
Danach "You go around it. It costs time", und die Route heißt "Your line" statt "The Nose". Saat 105. Ebenso nach "Go around it" am Eiger: Bericht "Up your own line" (Saat 116).

### 23 (C, Art 29) Einschätzung beim Routenwechsel passt nicht
"I can climb this. It looks quiet to me." (schwerste Stelle 8 bis 9), während jede Wahl am Berg "That is too dangerous for me." sagt. Saat 105, zweiter Versuch.

### 24 (C, Art 8) "Load" im Menü verwirft sofort
Der laufende Stand ist ohne Rückfrage weg. Saat 106.

### 25 (C, Art 29) Kleine Textfehler
- "The hardest spot is then a 8." (Free Solo The Nose).
- "Standing among climbers: about 0" (Saat 108).
- "Wait for better weather, about 23 hours" bei 14 °C und klarem Himmel (Saat 105).
- Bericht heißt vor dem Laden "The Nose, free", danach "The Nose" (Saat 105).
- Routenseite "Nights on the way 2", Expedition 3 für The Nose (Saat 106).

### 26 (C, Art 6) Profil ansehen macht älter
"Profile", "Edit", ohne Änderung bis "Done": Alter 30 wird 31 (Saat 312), 29 wird 30 (Saat 105). Bei Saat 311 nicht.

### 32 (C, Art 8 und 21) "A camp is gone" ohne Angabe
Die Frage (Rebuild, one camp less, ...) nennt weder Lager noch Höhe noch Grund. Saat 111: zwei Lager sind zerstört (4.714 und 5.965 m), gemeldet wird nur "Camp 1 is gone", das zweite fehlt stillschweigend. Saat 112 dieselbe Frage zweimal.

### 33 (C, Art 20) "1 week" sind zehn Tage
Saat 112: 3. Juni auf 13. Juni, 18. auf 28. Juni. Ursache: SpielwerteExpedition.cs Zeile 131 (woche = 10). Ohne Expedition sind es 7.

### 34 (C, Art 29) Selbst abgesagt heißt "No way to go on"
"Call it off" oder "Cancel this trip", im Bericht steht "How it ended: No way to go on". Saat 110, 111, 112, 113.
- Auch Saat 118.

### 35 (C, Art 29) "Kein Platz für Lager" stimmt nicht
Allein mit Trägern am Nanga Parbat: "There is no place for camps on this route." Mit zwei Leuten bekommt dieselbe Route 8 Lager. nanga.py, 3 von 3 Routen.

### 36 (C, Art 29) Zahl der Lager widerspricht sich
Packseite 8 Lager, Karte 5, "0 of 3 camps" (Saat 110). 8 Lager und "0 of 6" (Saat 111), "0 of 4" (Saat 112).
- Kangchendzönga (Saat 118): Bild und Planung zeigen 11 Lager, der Plan "0 of 5 camps".

### 37 (C, Art 7) Sturmfrage ohne Rückmeldung
"Go out and secure the tents" gewählt: nichts passiert sichtbar, am selben Datum kommt dieselbe Frage wieder, das Ergebnis liest man erst einen Tag später. Saat 111. Darüber steht "nobody can go out".
- Saat 118: dieselbe Sturmfrage über zehnmal in vier Wochen.

### 38 (C, Art 29) Sätze passen nicht zu Uhrzeit, Wetter, Ort
- "It is 6 am, and your day is over." (berg.lager_erreicht Nr. 6, ohne Bedingung zur Tageszeit), Saat 111.
- "The mountain is out, in the finest weather" bei Gewitter (berg.pause_nach_tod Nr. 3), Saat 112.
- "Lower down you'll recover faster", während ich im Basislager bin. Saat 111.
- "You leave Matterhorn." während man noch oben steht und "Climb down" wählt. Saat 114.
- "Stay here" auf einem Gipfel: alle Wahlen "No way.", dazu "A summit is not always a place to stand" auf 450 m. Saat 109.
- "The sun has gone behind the mountains" um 2 Uhr nachts, "The sun has a ring around it" um 23 Uhr im Sturm, "The sun has reached the wall up there" um 1 Uhr nachts.
- "The stars do not twinkle" um 10 Uhr vormittags, "You find the High Camp in the dark" um 10 Uhr.
- "The first light, and not a cloud in it" bei Sturm. Alle aus den Massenläufen (spiel/red5/a/saetze.py, Saat 2106, 4004, 4139, 2061, 2140, 4024).

### 39 (C, Art 21) Meldungen ohne Bezug
"Shigeru refuses." ohne was. "Someone is sick." ohne Namen. "A group is back in base camp." ohne welche. "They have picked you." ohne wozu. Träger mit gleichen Namen nicht zu unterscheiden. Saat 110, 111.

### 40 (C, Art 20) "Another team" legt ein zweites Team an
Steht neben "Random team" und liest sich wie "neu würfeln". Danach ist "Next" grau, bis man "Remove this team" findet. Saat 112.

### 43 (C, Art 8 und 29) "The weather is good for the climb" trotz Sturm
4 Nächte geplant, für den dritten Tag ist Sturm angesagt, der Text sagt trotzdem "good for the climb". Saat 116.

### 48 (C, Art 29) Sturm bei Wolken und Nebel
"A storm is raging and nobody can go out" an Tagen, die oben "cloudy" oder "fog" zeigen. Saat 118, 16. bis 18. Juni.

### 49 (C, Art 29) Zwei Höhen für denselben Gipfel
3D Ansicht "Mont Blanc 4,806 m", Tafel daneben "Mont Blanc 4,778 m". Eiger 3,967 und 3,951 m. Saat 117, 119, 120.

### 50 (C, Art 29) Höchster Punkt nach Absturz liegt unter der Absturzstelle
Tod bei 2.296 m, Bericht "Highest point 2,241 m" (Saat 119). Ebenso Saat 105 (1.920 und 1.869 m).

### 55 (C, Art 29) Texte passen nicht zu Dschungel und Wüste
- "You wring out your gloves." zu Fuß am Amazonas, zweimal (Tag 31 und 97). Liste berg.durchnaesst Nr. 3 ohne Bedingung zum Klima.
- "They think you are out of your minds" (Mehrzahl), obwohl ich allein bin, zweimal (Tag 16 und 100). Liste abenteuer.dorf Nr. 12 ohne Bedingung "Gruppe".
- "It patters on the roof all day" mitten im Marsch, während oben "clear" steht (Ténéré, 8. Februar) und am Tag des Abbruchs am Amazonas.
- "It is too hot. From now on you sleep by day and walk by night" mitten im Regenwald, oben 23 Grad und Regen. Die Regel fragt nur nach der Höchsttemperatur (AbenteuerTag.cs Zeile 84), nicht nach dem Gelände.
- "It is cold, it is dark, and it cannot wait" bei angezeigten 39 Grad.
- Nachstellen: Saat 122, die Abenteuer nacheinander: Nordpol, Ténéré, Amazonas.
- Vorschlag: Diese Sätze an Klima, Leutezahl und Ruhetag binden. Ob man im Regenwald nachts geht, neu entscheiden.

### 56 (C, Art 29 und 21) Meldungen am Nordpol widersprechen sich
- Die Essenswarnung beginnt mit "You shake the gas. There is not much in there that answers.", obwohl es um Essen geht.
- Im selben Bild sagt Kenneth "Oh, what's the use. I'm coming." und darunter steht "Kenneth cannot go on. You stop here, after 12 km."
- Nachstellen: wie Fund 53.
- Vorschlag: Bei Essensmangel vom Essen reden. Das Zitat nur zeigen, wenn er weitergeht.

### 57 (C, Art 29) Sätze mit Seil, obwohl keines dabei ist
- "You rope up on your own." (6 Mal), "The rope will only help you if you help it." (6), "The ropes are coiled" (5), "You build your nest out of rope" (1).
- Nachstellen (in spiel/red5/a): `python3 vielspiel.py viel_a.jsonl 2000 161` und `... viel_c.jsonl 4000 168`, dann `python3 seilpack.py viel_a.jsonl seil_viel_a.json` (ebenso viel_c), dann `python3 seilsatz.py viel_a seil_viel_a.json viel_c seil_viel_c.json`. 16 Spiele ohne gepacktes Seil. Beispiele Saat 2034, 2036, 2067, 2038.
- Wo noch: die vier genannten Sätze. "No rope" und "without a rope" sind richtig.
- Vorschlag: Seilsätze nur mit Seil im Gepäck.

### 58 (C, Art 29) "Der Rückweg führt über den Gipfel" stimmt nicht
- "From here the way down leads over the top." Danach gehe ich mit "Turn back" denselben Weg hinunter.
- Nachstellen: `python3 spiel/red5/a/ueber.py 2004 2009 2017`, 3 von 3 Mal (zum Beispiel 4.995 auf 4.957 m).
- Wo noch: derselbe Satz, 32 Mal in den Massenläufen.
- Vorschlag: Den Satz nur sagen, wenn man wirklich nicht zurück kann, oder sagen, was gemeint ist.

### Verdacht
- Alle gewürfelten Leute einer Klasse haben dieselben Werte (6 Würfe).
- "New: First free ascent of the route", obwohl "Free climbing: No".
- Zugspitze mit 2.941 m und 2.962 m.
- Die Dreiecke auf einer gemalten Linie werden nirgends erklärt (Saat 107, 108).

## Zu meinen Arten

| Art | Gefunden (Fund) | Versucht und wie oft |
|---|---|---|
| 6 Entscheidung ohne den Spieler | 1, 2, 3, 5, 15, 17, 26, 41, 53 | 126 Mal "Turn back" im Massenlauf, 67 davon allein ohne Fehler, 59 zu mehreren mit 24 Fehlern |
| 7 Keine Rückmeldung | 16, 18, 27, 28, 30, 37 | rund 2.400 Klicks in den Spielen, davon 64 Pfeile einzeln nachgemessen (schalter.py, 0 ohne Wirkung) |
| 8 Folgen vorher unsichtbar | 7, 8, 15, 21, 24, 31, 32, 43, 47, 52 | 559 Klicks mit Dauerangabe mit der wirklichen Dauer verglichen |
| 12 Läuft, ist aber Unsinn | 3, 4, 7, 10, 29, 44, 53 | 29 Expeditionen auf Lagerhöhen geprüft, 320 Karten auf Wege mit Kletterstellen |
| 16 Prüfung nach der Zusage | 35, 42, 52 | "Start climb" oder "Set off" in 24 Spielen, dabei mit fehlenden Sachen oder zu wenig Essen |
| 20 Beschriftung falsch herum | 1, 9, 33, 40, 45 | 64 Pfeile beim Aufbau, dazu Einheiten, Sprache, Anzeige, Karte, Rationen und Wasser je mindestens einmal |
| 21 Meldung ohne Zusammenhang | 12, 13, 22, 28, 32, 39, 46, 56 | alle Meldungen der 24 Spiele gelesen |
| 29 Text passt nicht zur Lage | 2, 6, 11, 14, 16, 19, 20, 23, 25, 30, 31, 34, 35, 36, 38, 42 bis 44, 46 bis 51, 54 bis 58 | 10.749 gezeigte Sätze mit Lage aus 356 Touren (1.358 verschiedene), dazu die 24 Spiele |

Suche nach Widersprüchen in den Sätzen (saetze.py, jeder Treffer gelesen): allein mit "wir" 0 Treffer in Touren (im Abenteuer Fund 55), Seil (Fund 57), Wand auf Wanderwegen 0, Schnee und Hitze 0, Wetter und Tageszeit (Fund 38), Gipfel (58 Sätze, Fund 58), Tote (214 Touren mit Toten, kein Toter handelt danach weiter).

## Was nicht oder nur teilweise geprüft ist

Nicht in jedem Spiel war alles dabei:
- Speichern und Laden: in 23 Spielen, nur Spiel 22 nicht. Nachgeholt für beendete Spiele mit `python3 spiel/red5/a/laden_alt.py` (Saat 103, 106, 112, 114, 119). Wo von Hand gespeichert wurde, kommt genau der gespeicherte Punkt.
- Umkehren oder Abbrechen: fehlt in Spiel 17, 19 und 21 (in 19 und 21 starb die Figur). In Spiel 7 und 22 kam das Umkehren vom Partner, nicht von mir.
- Route wechseln: in Spiel 1, 3 bis 9, 17 und 19 bis 21. Nicht in Spiel 2 und 13 bis 16. In Expeditionen geht das nur in einer Krise, im Abenteuer gibt es keine zweite Route.

- Rolle Mitglied: Im Spielteil "Single climb" ist man immer Leiter. Die drei Mitglied-Spiele waren Mitgehen mit starken Partnern.
- Die Bergtexte auf Deutsch fehlen noch fast ganz (laut Texte/Bergtexte.cs mit S7.3 geplant). Darum ist die Erzählung in der deutschen Fassung englisch. Kein Fund, nur zur Kenntnis.
- 3D Ansicht nur angesehen, nicht Punkt für Punkt geprüft.

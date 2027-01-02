## F-A Packseite Kindheit: "Start climb" tut nichts (Art 7/16), C
Karriere als Kind, erste selbst geführte Tour (1959, Hochkalter). Knopf hell und aktiv, Klick ändert nichts, keine Meldung. Erst nach Umpacken geht es.
Ursache KinderLos(): if (l.Jetzt is { Id: "packen" }) return Packliste; (SpielwerteKindheit.cs:198). Feld "grund" der Packliste wird nicht gefüllt.
Dazu: Georg sagt "Look who has too much", aber niemand hat zu viel (zu_viel=false, 8.7/11.4/8.4 kg). Foto k1b/016. Zweimal gesehen.
## F-B "the the Schneibstein", "the the Blaueis glacier" (Art 29), C
## Beobachtung: nach Steinschlag Route geändert (Georg zu Ende gezeichnet): Szene "you drew it", Bericht "Route · the normal route" (Art 29/12), C, Text prüfen
## Beobachtung: "Standing among climbers · about 8" / "Level · 3" ohne Erklärung (Art 21)
## F-C Art 6: Übergang Kindheit -> Welt: Wochenplan wird still auf Standard gesetzt (5x Ausdauer abends + Klettergarten), mein Trainingsplan (8 Fels, 3 Ausdauer) weg. B. daten/karriere.json wochenplan_am_anfang; SpielkernKindheit.cs:23. Beruf "Tradesperson": welches Handwerk wurde nie gefragt.
## F-B2 "the the Oberreintal" (zweimal, 16 und 17 Jahre) -> F-B
## F-D "You have no money." bei 1,805 M auf dem Konto (Autokauf; Art 29/21), C. WohnungSeite.cs:41, wo noch AusruestungSeite.cs:65 (Zuwenig). Foto k1b/k1_kzu_wohnung
## prüfen: Wohnung "Buy" rechnet heimlich mit Kredit (WohnungSeite.cs:34 KaufeWohnung(.., kredit)); "1,275 M short" bei 14,400 M und 1,805 M unverständlich
## F-E A: Tourseite Knopf "Buy it, 0 M" bucht in Wahrheit 520 M ab (1,805 -> 1,285), ohne Meldung
K1b, 2.1.1963, Fahrt Totenkirchl Dülfer Route (Vorschlag angenommen). Kauft biwaksack, nachzug, Hängematte, Daunenschlafsack, Steigklemmen, Trittleitern (6 Buchungen 180/60/60/30/150/40).
Ursache Blattseite.cs:148/149: Liste aus Braucht(ich,ziel,route,art), Preis aus FehlendeAusruestung(ich,ziel,art) = Braucht(..,"",..) (GeldAusruestung.cs:152-157). Foto k1b/031_fahrt.
Dazu Art 12: Bigwall-Ausrüstung (Trittleitern, Steigklemmen, Nachzugsystem, Schlafplatz in der Wand) für klassische Kletterroute.
## F-F B (Art 16/12): Vom Spiel selbst vorgeschlagene Tour ("Peter would do this"), erst am Berg: "There is a pitch on this route that none of you can lead"
K1b: Vorschlag 2.1.63 Totenkirchl Dülfer Route mit Alois, angenommen; 7 Urlaubstage, 520 M Ausrüstung (F-E); am 2.5.63 erst nach Packseite und "Alois: too dangerous" die Meldung. Fotos k1b/030, 043.
Dazu "Alois says: That's too dangerous for me." ohne Angabe, was (Art 21).
## F-G C: Bericht "Route · the route" (Totenkirchl Führerweg), auch "Route · the normal route" nach geänderter Linie, "the way up the Hochkalter"
## F-H C: "We said we'd turn back if it got like this" / "We said {uhr}" (berg.en.json:1647/1806) ohne dass je etwas ausgemacht wurde (Verdacht, prüfen ob es eine Umkehrzeit gibt)
## F-G Ursache: Erzaehler.cs:74/286: deutsch klingender Routenname -> RouteImSatz liefert null -> "the route" (auch "Up the route, down the route" Fleischbank). Englisch ist Grundsprache.
## F-I B: Route am Berg gewechselt (Dülfer -> Führerweg), Tour zählt weiter als Dülfer Route (Trip-Seite, letzte_tour Route=DUELFER). Foto k1b/048. Prüfen: auch bei Gipfel?
## F-J B/C Art 6: Mentor still gewechselt Georg Brandner -> Dietrich Hauser nach erster Tour
## F-K C: Banner "You are at the mountain." während "On the way home" (Foto k1b/048)
## F-I Nachtrag: nur der frühe Umkehrfall (KarriereZurueck -> Bergergebnis.Umgekehrt ohne Route, Fahrten.cs:258). C. Lebenslauf: "Totenkirchl, West Face – Dülmer Route, turned back", nie betreten.
## Notiz (Prüfer 5): dieselbe Route heißt "Dülfer Route" (Routenliste, Tourseite) und "West Face – Dülmer Route" (Lebenslauf), routen.json name_spiel
## Beobachtung: Einladung Dufourspitze kommt am 13.6. mit "Answer by 13 June" (Abfahrt 14.6.), ohne Kosten, Route, Schwierigkeit (Art 8/16)

- Beobachtung Speicher (kein eigener Fund, an Technik): "Go to the mountain" an der Dufourspitze hebt den Kern von ca. 1,5 GB auf 3,0 GB (VmRSS, /home/claude/b1/rss.txt, 2.1. 23:51). Erster Absturz "Out of memory" lag an meiner Grenze 1,5 GB. Mit 4 GB läuft es.

- F-F wo noch (2. Fall): Dufourspitze auf Einladung (Georg Leiter, Alois fragt): nach Anreise "none of you can lead" (k1b/058). "Stay here anyway" -> Set out -> nach wenigen Minuten Sackgasse, umgekehrt. Vorher "That's too dangerous for me" ohne Grund.
- F-L (Art 12, C): Bericht "Highest point 4,541 m", Start war die Hütte auf 4,554 m (k1b/061). Ursache vermutlich Tourende.cs:76-80: v.HoechsterPunkt(wer) zählt den Ausgangspunkt nur, wenn es keinen begangenen Wert gibt.
- F-M (Art 29, C): um 4 Uhr, Minuten nach dem Aufbruch, alle "rested": Begleiter "I need to lie down, and I need to do it soon. This spot will do." texte/berg.en.json:1681 ohne "zeit"; wo noch dort 9, 11, 14 ohne zeit.
- Beobachtung: Kopfzeile "Dufourspitze, 4,554 m" bzw. "4,523 m" ist die eigene Höhe, liest sich als Berghöhe (Berg ist 4,634 m). SpielwerteTour.cs:109 seite.spiel_ort_hoehe. Für Prüfer 9.
- Beobachtung: "Top of the route 4,606 m", Gipfel 4,634 m (Daten, Prüfer 5). "You gain height" obwohl der erste Abschnitt abwärts geht.

- F-N (Art 21/7, C): am Fuß der Aiguille du Dru sagt die Startseite "What now? Nothing to do right now.", alle Zeitknöpfe grau, ohne Grund; was zu tun ist ("Pack") steht nur auf der Seite Trip. k1b/069. 
- F-O (Art 6/12, B): "Plan a tour together" (Kurt Graf) legt sofort Watzmann Berchtesgadener Weg an, 22.9. bis 8.10. (17 Tage, Wohnort Berchtesgaden, 5 Tage Urlaub übrig), ohne Ziel/Termin zu fragen und ohne Meldung (k1b/070; verlauf.txt von=beziehungen). Noch prüfen: wo noch.
- Beobachtung: Bericht "What was decided on the way" nennt zur selben Stunde "Turn back" und "Bivouac until morning", beide "The others wanted it that way", obwohl ich geklickt habe. Nachstellen!

- SPEICHER (prüfen, evtl. A): Kern starb zweimal mit "Out of memory." (k1b/kern_fehler.txt): 1) Dufourspitze bei Grenze 1,5 GB (meine), 2) Watzmann 24.9.63 bei Grenze 4 GB nach ca. 6 Touren, RSS 3,1 bis 3,6 GB (rss.txt). Anstieg 0,5 -> 3,6 GB, fällt nach Verlassen des Bergs nicht. Zu messen: wächst es je neuem Berg ohne Ende?

- F-P (Art 21, C): K2 "Ask the bank" -> nur "The bank won't lend you anything right now." ohne Grund/Bedingung (k2/111).
- F-Q (Art 8, C): Wechsel zum Berufsbergsteiger fragt nur "Really?", ohne Folgen (kein Lohn, -408 M/Monat, 183 M) (k2/110). "My money will not last half a year. I need a job." steht schon vorher und nachher gleich.
- Art 6 (K2): Wohnung "Small flat" 72 M, Lebensart "Normal" 336 M, Wochenplan 5x Endurance + Crag ungefragt gesetzt. No job startet mit -408 M/Monat und 183 M.
- Beobachtung: "18, from Bernese Alps" (Gebirge als Heimatort, ohne "the") = F-B wo noch.
- F-E wo noch (K2, 2. Figur): Eiger Ostegg-Mittellegi, "Buy it, 0 M" bei 183 M -> 180 M weg (Trittleitern), Konto 3 M; Knopf sagt danach weiter "Buy it, 0 M", Rest fehlt. -> Schwere A. Nachstellen: Neue Figur Saat 12, Planning, Find a mountain "Eiger", Buy it.
- "You have for it −1,333 M" bei 183 M: nicht erklärt (Art 21, C), ist wohl Vorausrechnung bis Mai.
- F-E Zusatz (Art 7): zweiter Klick auf "Buy it, 0 M" tut nichts, keine Meldung.

- F-R (Art 6, B): Frage "Your money lasts for 0 more months." -> "Look for work" (als "Erika would do this") -> Beruf sofort Labourer (GENERAL_WORKER), ohne Liste/Nachfrage. k2 verlauf 1.2.63: PROFESSIONAL_CLIMBER -> GENERAL_WORKER. Auch Text "lasts for 0 more months" (Art 29).
- F-S (Art 8/12, B): Vorschlag "Mount Shuksan, Southeast Rib, June, 5 days, 2746 M" (gefragt 3.3.63). Angenommen -> Fahrt 5.6.bis 16.7.1964 (Jahr nicht genannt, 6 Wochen statt 5 Tage). Reiseseite: "Cost: Food and lifestyle 20 M, All together 20 M", Reisekosten fehlen ganz (k2/116). Reise wird getrennt bei Abfahrt gebucht (Dufourspitze "Reise -90"). FahrtSeite.cs:74-77, GeldFahrt.cs:70 "Eine Tour kostet nur das Essen". Wo noch: jede Tour mit Anreise.
- Art 6 (K2): Traum-Frage und "Want to meet someone" gefragt. Eiger: "There is a pitch on this route that you cannot get up" erst am Berg.
- Beobachtung: Wochenendziele aus den Berner Alpen nur Mont-Blanc-Gebiet (PlanenSeite.cs:57, Gehtage>0,5 fliegt raus): Daten, Prüfer 5.

- F-T (Art 12/16, A!): Expedition (eingeladen, Chimborazo Nordseite, Jeanne Lucas Leiterin, Saat 13) im Basislager "Go home" -> "Go home" -> Bericht "No way to go on · 1 day" -> "Next" tut nichts, unten "That did not work. Everything stays as it was.", Kern: InvalidOperationException "Es sind noch nicht alle unten" (SpielkernExpedition.cs:80 BeginneRueckmarsch, Marschieren.cs:64, SpielwerteKarriere.cs:255, SpielwerteKindheit.cs:208). Man kommt nie aus dem Bericht. Nur Laden hilft, dann steht man wieder vor dem Basislager; zweimal nachgestellt (Tag 1 und Tag 2). Spielstand /home/claude/b1/stand_chimborazo_basislager.json. Auch: "No way to go on" stimmt nicht, ich bin freiwillig heim (Art 29).
  Ursache: "Go home" setzt nur mich heim (ExpeditionLager.cs:232 x.Heim), die Expedition läuft weiter; NachKarrieretour (SpielwerteKarriere.cs:255) ruft trotzdem KarriereRueckmarsch -> BeginneRueckmarsch wirft bei Stand==Laeuft. Wo noch: jedes freiwillige Heimgehen aus dem Basislager bei nicht Firma. Verdacht (nicht nachgestellt): auch wenn man krank heimgeschickt wird (ExpeditionMitmachen.cs:32). Vorschlag: wenn die Expedition noch läuft, allein hinausgehen (KarriereFertig), nicht den Rückmarsch der ganzen Gruppe starten. Lebenslauf nach Laden ohne doppelte Einträge.
- F-U (Art 12/29, A/B): Todestag falsch. Bericht "You (fall, 20 September, 12 pm)", danach "Peter Brunner died on Monday, 5 October 1964", Lebenslauf "5 October 1964 Died on Chimborazo" und Zeile "28 September 1964 Chimborazo died there". Ursache vermutlich Bestand.cs:93 Todestag = Heute (gebucht erst am Ende der Fahrt, ZeitthemaBerg.cs:255). Wo noch: jeder, der auf einer mehrtägigen Fahrt stirbt (auch andere).
- F-V (Art 12, C): Rückblick "Greatest climbs" führt Chimborazo (dort gestorben, Gipfel nie erreicht) und Mawenzi (nur geholfen) auf. Foto k3b/129. Wo noch: Profil "Best climbs".
- OK: Tod, Rückblick, "New climber, same world" vorhanden.
- F-W (Art 21/6, B): Frage "You could do something else for a living now." mit "Quit and do it / Keep my job" nennt weder welchen Beruf noch Lohn noch Grund (Monique 21.9.1965, Office worker -> SKI_WORK nach Quit). Vorauswahl "Quit and do it". Code GeldEreignisse.cs:53 übergibt beruf/grund, Text karriere_geld.en.json:122 benutzt sie nicht. Wo noch: prüfen alle frage_* ohne Platzhalter.
- F-X (Art 29/12, B): Eine Route hat zwei Namen. Trugberg: Reise, Kalender, Packliste, Bericht "East Flank", Lebenslauf und Berichtsüberschrift "South Ridge / Normal Route" (gleiche Kennung ROUTE_TRUGBERG_SOUTH_RIDGE_NORMAL_ROUTE, im Kalendereintrag sichtbar: titel "Trugberg, East Flank"). Wo noch: Mont Blanc Bericht "Innominata Face", Lebenslauf "Innominata Ridge". Foto k3b/133. Ursache: zwei Namensquellen (Karte und Routenbuch), genaue Stelle offen.
- Beob: "Want to meet again?" mit "Love to" neunmal (1964-1970), nie Partner, keine Rückmeldung -> prüfen (Art 7).
- F-Y (Art 7/8/16, B): "You met X. Want to meet again?" -> "Love to": danach nichts, kein Hinweis auf Home. Das Treffen muss man selbst unter "Your week" > People > "Date with X" eintragen, sonst nach Wochen "You never called X back." Monique 1964-1975 11x "Love to", 0 Treffen. Beim Mitspieler ist der automatische Weg ausgeschaltet (Privatleben.cs:140 !FragtSpieler). Fotos k3b/136-138. Wo noch: prüfen "Want to meet you"/frag-Treffen aus Reden. Vorschlag: nach dem Ja sofort nach Tag/Was fragen oder Hinweis "Trag es in deine Woche ein".
- F-Z (Art 7, B/C): Rettung kostet 10.000 M, Bericht sagt nur "Rescue · You", keine Meldung, keine Frage; Home nur "Earned 0 M, spent 15186 M". Dazu "Wages −4,846 M" (Vorabzug für Krankheitstage bis Februar, GeldUrlaub.cs:310) ohne Erklärung. Foto k3b/141.
- Beob C: "Your illness has hardly improved yet." bei Erfrierung (Art 29).
- F-AA (Art 7, B): Familienseite "Move in together" (11.11.1976, 2 Monate zusammen): Klick, nichts passiert, kein Satz. Code Privatleben.cs:425 gibt GehtNicht ohne Meldung; Text "geht_nicht_zu_frueh_zusammen" (beziehungen.en.json:394) gibt es, FamilieSeite.cs:36 zeigt ihn nicht (PersonReden schon, Grund). Wo noch: alle Knöpfe über FamilieSeite.Fragt (heiraten, kind_wollen, Bleiben). Foto k3b/142. "Propose" meldet sich (143).
- F-AB (Art 29/8, B): Tagebuch "at home ... can't climb until 21 February 1977", trotzdem 16.11. "Plan a tour together" -> Äbeni Flue 23.11. gegangen, Gipfel, neue Erfrierungen. Am Start "nothing stands in the way", keine Warnung wegen der Finger. Code: Spieler darf trotzdem (LeuteGesundheit.cs:41, P121) — dann sind der Satz und die fehlende Warnung falsch. Wo noch: jede Verletzung nach dem Krankenhaus. Zugleich Lohnabzug für die Krankheitstage.
  F-E Nachtrag: Monique 4.4.1981, Reiseseite Jungfrau "Buy it, 345 M" -> 725 M abgebucht (18.329 -> 17.604), danach "You have all you need". Also auch auf der Reiseseite, drittes Mal.
  F-AA Nachtrag: "Talk about a child" (Monique/Caroline, 2.9.1983): Knopf da, Klick, nichts. KannKinder=false bei gleichem Geschlecht (Privatleben.cs:386/434), Text "geht_nicht_kein_kind" (You can't have a child together) wird nie gezeigt. Foto k3b/150.
  F-Q Nachtrag (Art 8): "Break up" fragt nur "Really?"; danach 31.256 statt 21.932 M ("You and Caroline Morin split the account and the debts"), vorher weder Betrag noch Hinweis auf Teilung/Wohnung. Foto k3b/151.
- F-AC (B, Art 12): Tod auf Tour -> Bericht nennt Tode der Gefaehrten in der Zukunft. Spieltag 16.2.1985, Bericht "Peter (cold, 19 February, 6 am)", "Karl (... 19 February)", Reisezeit "2 days and 7 hours" (ab 14.2.). Climbers > Peter Nairz zeigt am 16.2. schon "died on the Jungfrau in 1985, cold". Zweimal gleich nachgestellt (Laden Stand 7.2.1985, Seed 13). Foto k3b/153. Ursache: Tour wird beim Tod des Spielers in einem Zug zu Ende gerechnet (Verdacht, nicht im Code belegt).
- F-AD (C, Art 12/20): Endseite "Look back" sagt "Monique Morel · 1964 to 1985" (Karrierebeginn), Profil daneben "1943 to 1985" (Geburt); auf Endseite und Startseite der Toten steht weiter "You are at the mountain." (zu F-K); Profil der Toten zeigt "in the best years".
  F-O Nachtrag: "Plan a tour together" am 7.2.1985 legt selbst eine Februar-Tour an die Jungfrau fest (Figur laut Profil "Never: in winter"), Start eine Woche spaeter; Figur starb dort (Ausruestung fehlte, Warnung stand auf der Seite, im Autospiel uebergangen). Naechster Schritt pruefen: wurde der Winter irgendwo gefragt?
- F-AE (C, Art 8/20): Figurenerstellung Talent-Seite: "Talent" (Normal/Good) und "Focus" aendern sichtbar nichts und haben keinen Erklaertext; "Skill points" 40/50 frei waehlbar ohne Hinweis, was das bedeutet. Fotos k3b/157,158.
  F-Q Nachtrag 2: die Warnung "My money will not last half a year. I need a job." erscheint erst NACH dem Wechsel zu Professional climber (vorher nur "Really?"). Beim Profi steht "Holiday left this year · 0 days" (C). Fotos k3b/161,162.
  F-E Nachtrag (eindeutig): Renato 16.2.1985, Tre Cime: Knopf "Buy it, 0 M", Konto 986 -> 746 M (240 M abgebucht). Fotos k3b/164,165.
  F-S Nachtrag: Planseite Tre Cime "Cost 30 M" (inkl. Travel 16 M), danach Reiseseite "All together 14 M". Fotos k3b/165,166.
  F-F Nachtrag: Tre Cime, 1.6.1985: Warnung "There is a pitch on this route that you cannot get up", Routenliste nennt dieselbe Hensley-Route nur "hard for you" (nicht "too hard"). Fotos k3b/168,169.
- F-AF (C, Art 29): Routenname "Normal Route through the West Chimney and via the North Ridge, from of the Santnerpasshütte" (Bericht Dez. 1986, Ziel 1, Rosengartenspitze). Ursache: Titel.cs uebersetzt Wort fuer Wort mit titel.json, "ab der" -> "from" + "of the". Wo noch: alle deutschen Routennamen mit ab/von/aus/bei/mit/an/in/unter + "der" (Anzahl Namenszeilen in recherche/ siehe Bericht).
- F-AC Ursache belegt: Szenen/Szenenfolge.cs:140-145 Schluss(): "Für den Spieler ist die Tour vorbei. Sind andere noch unterwegs, rechnet sie im Hintergrund zu Ende."
- V-1 (Verdacht B, Art 6/29): Bericht "Around 5 am (Turn back). The others wanted it that way." (Ama Dablam 4.4.1989) ohne dass im Log eine Wahl zum Umkehren gestellt wurde. Code: Szenenfolge.cs:157 sammelt nur Entscheidungen, bei denen der Spieler NICHT gefragt wurde; :426 nimmt "andere", wenn der vom Spiel errechnete Wunsch der Figur abweicht. Voreinstellung bei leichten Routen "Only danger" (:446-449). Interaktiv nicht nachgestellt.
- F-AH (B, Art 8/16/7): Zweite Zusage im selben Zeitraum streicht die erste still. Renato: "I'm in" 4.8.1989 (Griffiths, Ama Dablam Maerz 1990) und 23.8.1989 (Toni Wagner, Ama Dablam Maerz 1990), ebenso 22.8. + 10.9.1990 (Mayr, Reyes, Maerz 1991). Die zweite Frage nennt den bestehenden Plan nicht, keine Warnung, keine Meldung, kein Tagebuch. Code: PlanungMitkommen.cs:8 / Einladen.cs:124 rufen MachtFrei -> :56/61 SpringtAb -> WortGebrochen (zaehlt als Wortbruch). Vorschlag: in der Frage "Dafuer sagst du X bei Y ab" und Meldung danach.
  F-N Nachtrag (31.3.1992, Anmarsch Ama Dablam): Home zeigt "At Ama Dablam", 1 day / 1 week / Until something happens alle grau, "What now?" nennt nur Meru Peak und Training; der noetige Knopf "Into base camp" liegt allein auf der Trip-Seite. Fotos k3b/181,182.
  F-AH Nachtrag: bei Tour-Einladungen ("asks if you want to come along") steht es richtig da: "Say yes and cancel: Meru Peak". Nur die Expeditions-Zusage "I'm in" sagt nichts.
- V-2 (Verdacht B, Art 12): Rosengartenspitze Steger, 15.10.1992: Bericht "rescued", Time 20 days 8 hours, Highest point 1,975 m (= Start), keine Verletzung, keine Erfrierung, Rettung 4.11. Mein Autospiel hat unterwegs vermutlich immer die erste Wahl gedrueckt (Warten); nicht nachgestellt.
  F-U Nachtrag (zweimal): Renato, Meru: Bericht "Deaths You (rockfall, 13 May, 9 pm)", "Time 9 days"; Endseite und Kopfzeile "died on Sunday, 23 May 1999".

## F-AI (Schwere A, Art 12/Spielstand): Nach dem Tod am Berg lebt die Figur wieder, wenn das Spiel hart endet
- Erlebt: Endbildschirm "You died on Meru Peak". Spiel hart beendet (Absturz, Task beendet, Strom weg) und neu geöffnet: Home, "At Meru Peak, rested", Reise "Pack", "Start climb" geht, ein Tag später zweite Todesmeldung.
- Nachstellen: redwm/b1/stand_tot_wieder_lebend.json.gz entpacken, als "Erika Weber, 1966-09-17 (1).json" laden. Zweimal vorher so gesehen.
- Gemessen (Änderungszeit der Datei): Start climb speichert, "1 day" (Todestag) speichert, "Next" auf dem Bericht speichert nicht, erst "Quit" im Menü schreibt 18 Sept mit Tod.
- Im gespeicherten Stand: stand.koerper[1].tot=8, expedition.heute 717961, karriere.heute 717960. Die Karriere weiß noch nichts vom Tod.
- Ursache (Lesen + Messung): "vorspulen" ist als Entscheidung gemeldet (AufTour.cs:44) und speichert direkt nach dem Tag; die Karriere übernimmt den Tod erst beim Klick "Next" danach, und der ist eine Auswahl ohne Speichern (SeitenHilfe.cs:112/132).
- Wo noch: gleiche Stelle für alles, was erst beim "Next" nach dem Bericht in die Karriere geht (Verletzung, Gipfel, Tod der Begleiter): nicht geprüft. Über "Quit" oder Fenster schließen wird gespeichert (Beende, SpielkernSeiten.cs:184ff); Fenster schließen in der Windows-App nicht geprüft.
- Vorschlag: Nach jedem Klick speichern, mit dem eine Tour endet (auch "Next" vom Bericht); beim Laden eines Stands mit toter Figur direkt zum Endbildschirm.
- F-T Nachtrag (k5, Luciano Pace, Aug 1966): drittes Mal, diesmal als Mitfahrer in einer 6er Expedition (Elio Berti leitet, Mount Saint Elias). Bericht "No way to go on", "Next" wirft dieselbe InvalidOperationException (SpielkernExpedition.cs:80), Figur hängt fest. Stand unten: lädt man neu, was dann?
- F-T Nachtrag 2: nach Beenden und neu Laden steht die Figur wieder "At the foot of the mountain, Pack", man kommt also nur über einen Neustart heraus, die Expedition läuft dann noch einmal. Vorher ist das Spiel tot.

## V-3 (Verdacht, wäre A; Art 6/7): Figur verhungert im Basislager ohne Frage
- k5 Luciano Pace, Denali West Rib, 1967: ab Juli "Food is running low", Vorräte "Food 0 days" im Basislager, Lager 1 mit "Food for 24 days". Zeilen "hunger, mild" (3.8.), "moderate" (8.8.), "severe" (18.8.), Tod 27.8. "starvation". In keinem Bildschirm eine Frage dazu, kein Rat, wie man ans Essen kommt.
- Selbstspieler drückte nur "Until something happens"; nicht gezielt nachgestellt (kein Stand davor), darum Verdacht. Bildschirme: /home/claude/b1/k5/texte.txt.
- Vorschlag: bei 0 Tagen Essen oder Hunger beim Spieler anhalten und fragen (absteigen, Essen holen, heim).
- F-AI zweites Mal von selbst (k5, Luciano Pace, Hungertod Denali): Endbildschirm 30.8.1967 gesehen, Server beendet, neu geladen: Home "Sunday, 27 August 1967, At Denali, rested", Knopf "Go home". Stand /home/claude/b1/k5_tot.json.

## F-AJ (B, Art 6/21): Staatskletterer aus der Sowjetunion haben am zweiten Tag eine gebuchte Fahrt, nach der sie nie gefragt wurden
- 2 von 2 Figuren (k6 Marat Kadyrov, Kirgisien, Saat 7: Tetnuldi Juli 1963; k7 Merab Tsereteli, Georgien, Saat 21: Janga 1. bis 21. Juli 1963): 2.1.1963 "Your next trip", Zahlungsfristen 2.5. und 6.6., Kosten 7.359 M bei 1.920 M auf der Bank. Keine Post, kein Satz, wer das angesetzt hat; bei Marat nur "How do you want to go to Tetnuldi". Absagen nur selbst über die Reiseseite "Cancel the trip".
- Erwartet: ein Satz, dass der Verband ihn aufstellt, und Ja/Nein (oder klar: muss mit, dann auch klar, wer zahlt).
- Ursache (gelesen, nicht gemessen): Staat.cs SommerInDerUnion setzt Gruppen an und nimmt die Spielerfigur mit.
- Wo noch: Sommerlager, Meisterschaft, Gegenbesuch in derselben Datei; DDR, Polen, Tschechoslowakei nicht geprüft.
- Vorschlag: für die Spielerfigur wie eine Einladung behandeln.

## F-AK (C, Art 16): "Random talent" kann den schon gewählten Charakter ungültig machen
- Schritt 3 "Random talent" ändert den Schwerpunkt; auf Schritt 4 ist dann "Done" grau, unten steht "Rock purist needs the talent focus rock and big wall" (k8, Max Brunner, Saat 5). Der Hinweis steht ganz unten unter der langen Liste.
- Vorschlag: beim Würfeln des Talents unpassende Eigenschaften ersetzen, oder den Grund neben "Done" zeigen.

## F-AL (C, Art 29): verheirateter Mann hat sonntags "Meeting someone" im Wochenplan
- k8 Max Brunner, verheiratet mit Anna Meyer seit 1969, Woche und Home "Sun · Meeting someone". Das Feld war vorher die Verabredung mit Anna ("Dinner"). Auf der Wochenseite gibt es keinen Knopf mehr dafür.
- Vorschlag: nach dem Zusammenziehen als "Time with Anna" zeigen.
- Notiz Art 7: "Talk about a child" antwortet nur damit, dass der Knopf jetzt "No child for now" heißt.
- F-AI wo noch (gemessen an der Änderungszeit, k8): auch "Talk about a child" auf der Familienseite wird erst beim "Quit" gespeichert. Nach hartem Beenden war der Kinderwunsch weg.
- Alter 45: k8 Max Brunner, 23 im Jahr 1963, 46 im September 1985, Fabrik, verheiratet seit 1969, nie selbst am Berg. Speicher des Kerns: 0,8 GB nach Laden, 3 bis 4,4 GB nach 4 bis 6 Spieljahren ohne eigene Tour.
- Lebenslauf verheiratet mit Kind: k9 Hermann Gisler, Hochzeit 1.9.1965, Tochter Hanna (Juni 1968), Stand Januar 1971, Fabrik, ohne eigene Tour.

## F-AM (C, Art 21): Tagebuch "Back from the Matterhorn. We were on top. I'll tell you about it when we meet." ohne Namen
- k8 Max Brunner und k9 Hermann Gisler, beide nie am Berg. Steht unter "Your diary" auf der Familienseite, mehrfach (Matterhorn, Jungfrau, Großglockner, Asselstein). Wer schreibt, steht nicht dabei. Bild k9/familie.png.
- Vorschlag: Name davor ("Giulio: Back from ...").

## F-AN (C, Art 29/20): Tag mit der Tochter gesperrt, Begründung "still too young to climb"
- k9, Hanna 2 Jahre: Knopf "Spend 23 January together" grau, daneben "still too young to climb". Der Knopf sagt nichts von Klettern. Darüber "Old enough for easy walks at 7."
- Vorschlag: Knopf "Take Hanna climbing on 23 January", oder Zeit zusammen auch ohne Klettern erlauben.

## Nachtrag Schalter und Bilder (2.1.2027 früh)
- F-AO (B, Art 6/8): Wohnungsseite "Buy" nimmt still den größten Kredit. Max, 118.125 M auf dem Konto, Haus 72.000 M: "Really?" -> Loan +30.790 M (180 M im Monat). WohnungSeite.cs kauf_*.
- F-AP (C, Art 29): "Anna Meyer would like to buy a place of your own" steht auch nach dem Kauf (1968 gekauft, 1985 noch da, auch nach Hauskauf). Privatleben.cs:411 prueft Eigen nicht.
- F-AQ (C, Art 8): "You would get 32,832 M" Sell -> Konto +20.945, Kredit 11.887 still getilgt.
- F-AR (C, Art 29): Profil "Normal talent, strongest in all-rounder." PersonSeite unter_talent.
- F-AS (B, Art 29): "You have climbed the mountain" obwohl Max (Leiter) nicht oben war (Yala Peak 3.4.1986, oben = nur die fuenf anderen). en.json:1554, SpielwerteExpedition.cs:229.
- F-AT (B, Art 20/12): Plan "Weather report: Yes" und "Radios: Yes", Lagerseite zeigt weiter "Weather from the sky". SpielwerteExpedition.cs:297 nimmt fest NurHimmel.
- F-AU (C, Art 12): Anmarsch Ende "Height 4,400 m", Lager dann "Base camp 3,853 m"; Lager "about 5 hours to the top", Kletterseite "about 8 hours", "7,530 m to go" (Berg 5.500 m, gemeint ist Wegstrecke).
- Schalter ok: Funk, Reserve (3 Stufen), Wetterbericht schalten um; Your climber assigns/You assign; Split the day/One thing all day; Nobody/Women/Men/Both; You can load an older save (gespeichert, Wochen gespielt, geladen: Stand zurueck).

## Nachtrag Gipfeltag und Hunger (im Bericht F36 bis F46)
- F36 A: Gipfeltag, 1 day / 1 week / Until something happens -> Tod. Go (3 Arten) -> lebt. Stand max_gipfeltag.json.
- F40 B: Hunger zweiter Lauf aus k5_haengt.json: Food 0 days Basis, mild -> severe, überlebt, Expedition endet 29.8.
- F41 C: Random talent, Saat 5, erster Versuch nachgestellt.
- F42 C: Todestagebuch Datum/Reihenfolge, Todesort 3,853 m.

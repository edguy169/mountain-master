# Bericht Prüfer 1 (Spieler), World Mode

## In einfachen Worten

Ich habe viele Leben gespielt, zusammen von 1963 bis 2001: ab der Kindheit, ab 18, arm, als Mitfahrer, als Profi, als Leiter, verheiratet mit Kind und bis Alter 46. Vier Dinge sind schlimm.

1. Am Gipfeltag nur auf "1 Tag", "1 Woche" oder "Bis etwas passiert" gedrückt, und die Figur geht ohne mich los, stürzt und ist tot. Aus demselben Stand mit "Go" kam sie jedes Mal lebend zurück.
2. Stirbt die Figur am Berg und das Spiel endet danach hart (Absturz, Strom weg), lebt sie beim nächsten Start wieder.
3. Geht man auf einer großen Bergfahrt freiwillig heim, hängt das Spiel im Schlussbericht fest. Erst ein Neustart hilft.
4. Der Kaufknopf für Ausrüstung nennt weniger Geld, als er nimmt, auch "0 M".

Dazu entscheidet das Spiel an einigen Stellen für die Figur oder sagt ihr nichts: Bergsteiger aus der Sowjetunion haben am zweiten Tag eine gebuchte Fahrt, ein "gemeinsam eine Tour planen" legt Berg und Termin selbst fest, ein Ja zum Wiedersehen tut nichts, beim Wohnungskauf wird still ein Kredit aufgenommen, und manche Knöpfe im Familienleben bleiben stumm. Im Basislager wird gehungert, während weiter oben Essen liegt, ohne dass gefragt wird. Funk und Wetterbericht lassen sich bestellen, angezeigt wird trotzdem nur das Wetter vom Himmel.

Am Spiel habe ich nichts geändert. Gespielt ohne 3D Bild (keine Grafikkarte hier) und nicht im Windows Fenster.

## Gespielte Leben

| Figur | Absicht | Jahre | Ende |
|---|---|---|---|
| Peter Neuner | Kindheit | bis 1963 | weitergespielt in die Welt |
| Erika Weber | 18, Profi, arm | 1963 bis 1966 | tot, Meru |
| Peter Brunner | Mitfahrer | 1963 bis 1964 | tot, Chimborazo |
| Monique Morel | Beziehung, Ehe, Trennung | 1964 bis 1985 | tot, Jungfrau, 41 |
| Renato Pellegrini | Profi, Leiter der eigenen Tour | 1985 bis 1999 | tot, Meru, 38 |
| Dinesh Yadav | arm, Arbeiter, Indien | 1999 bis 2001 | lebt |
| Luciano Pace | Mitfahrer | 1963 bis 1967 | tot, Denali |
| Marat Kadyrov, Merab Tsereteli | aus der Sowjetunion | 1963 bis 1969 | leben |
| Max Brunner | Alltag, Ehe, bis 46, Leiter einer großen Expedition (Yala Peak) | 1963 bis 1986 | lebt (am Gipfeltag in Probeläufen gestorben, F36) |
| Hermann Gisler | Ehe mit Kind, Leiter am Eiger | 1963 bis 1971 | lebt, eine Tochter |

## Funde Schwere A

### F36 Am Gipfeltag töten die Zeitknöpfe die Figur, ohne zu fragen (Art 6, 12)
- **Erlebt:** Expedition, "Your job today: Go for the summit". Ein Druck auf "1 day": Schlussbericht "You did not come back", Time 1 day, "fall, 31 March, 9 am". Kein Klettern, keine Frage.
- **Nachstellen:** `redwm/b1/stand_gipfeltag_ein_tag.json.gz` entpacken, als "Max Brunner, 1986-03-31 (1).json" in den Spielstandordner legen, laden, "1 day".
- **Erwartet:** Ein Tag mit eigenem Aufstieg wird nicht übersprungen, oder das Spiel fragt.
- **Bekommen:** "1 day" (zweimal), "1 week" und "Until something happens" (je einmal) enden gleich tödlich. Aus demselben Stand mit "Go": "Play it all" (5 Fragen), "Only danger" (4 Fragen) und "Skip to the end" (keine Frage), alle lebend zurück.
- **Ursache:** Vorspulen ist nur gesperrt, solange die eigene Seilschaft schon am Berg ist (SpielwerteExpedition.cs:290, AufTour.cs:27, gelesen). Vor dem "Go" ist sie es noch nicht. Warum der Ausgang anders ist als mit "Go": offen.
- **Wo noch:** alle drei Zeitknöpfe (gemessen). Tage mit anderem eigenen Auftrag (Eingewöhnen, Lager füllen): nicht geprüft.
- **Vorschlag:** Hat die eigene Figur heute etwas am Berg zu tun, die Zeitknöpfe sperren oder vorher fragen "Selbst gehen?".

### F1 Nach dem Tod am Berg lebt die Figur wieder (Art 12, Spielstand)
- **Erlebt:** Endbild "You died on Meru Peak". Spiel hart beendet, neu geöffnet: Startseite, "At Meru Peak, rested". "Pack" und "Start climb" gehen, ein Tag später kommt die zweite Todesmeldung.
- **Nachstellen:** `redwm/b1/stand_tot_wieder_lebend.json.gz` entpacken, als "Erika Weber, 1966-09-17 (1).json" in den Spielstandordner legen, laden. Von selbst auch bei Luciano Pace (Hungertod am Denali) aufgetreten.
- **Erwartet:** Endgültig tot, sofort gespeichert.
- **Bekommen:** Die Datei wird beim Todestag geschrieben, beim "Next" auf dem Bericht nicht mehr, erst wieder bei "Quit" (an der Änderungszeit der Datei gemessen). Im Stand ist der Körper tot, die Karriere weiß noch nichts davon.
- **Ursache:** "vorspulen" speichert direkt nach dem Tag (AufTour.cs:44). Die Karriere übernimmt den Tod erst beim "Next", und dieser Klick speichert nicht (SeitenHilfe.cs:112/132). Gelesen und gemessen.
- **Wo noch:** "Talk about a child" auf der Familienseite wird auch erst bei "Quit" gespeichert (gemessen, nach hartem Beenden war der Wunsch weg). Gipfel, Verletzung, Tod der Begleiter beim "Next": nicht geprüft. Fenster schließen in Windows: nicht geprüft.
- **Vorschlag:** Nach jedem Klick speichern, der etwas ändert, mindestens beim "Next" vom Bericht. Ein geladener Stand mit toter Figur geht direkt zum Endbild.

### F2 "Go home" aus dem Basislager, danach hängt der Bericht (Art 12, 16)
- **Erlebt:** Bericht "No way to go on". "Next" tut nichts, unten "That did not work".
- **Nachstellen:** `redwm/b1/stand_haengt_heimgehen.json` laden (Chimborazo), "Go home", "Go home", "Next". Dreimal gesehen, beim dritten Mal als Mitfahrer in einer Expedition zu sechst (Mount Saint Elias 1966).
- **Erwartet:** Ich gehe heim, die anderen machen weiter.
- **Bekommen:** InvalidOperationException "Es sind noch nicht alle unten". Nur Neustart hilft, dann steht die Figur wieder am Fuß des Bergs. "No way to go on" stimmt außerdem nicht, ich ging freiwillig.
- **Ursache:** "Go home" setzt nur die eigene Figur heim (ExpeditionLager.cs:232), danach wird trotzdem der Rückmarsch aller begonnen (SpielwerteKarriere.cs:255, SpielkernExpedition.cs:80).
- **Wo noch:** jedes freiwillige Heimgehen aus dem Basislager, wenn die Figur nicht mit einer Firma unterwegs ist. Krank heimgeschickt: nicht nachgestellt.
- **Vorschlag:** Läuft die Expedition weiter, geht nur die eigene Figur hinaus.

### F3 Der Kaufknopf nimmt mehr Geld, als er nennt (Art 12, 20)
- **Erlebt:** "Buy it, 520 M" oder "0 M", abgebucht wird mehr, ohne Meldung.
- **Nachstellen:** Planning, "Find a mountain", Eiger (Ostegg Mittellegi), "Buy it". Gesehen bei vier Figuren: 180 M angezeigt und 520 M gebucht, 345 M und 725 M, "0 M" und 240 M, "0 M" und 180 M. Ein zweiter Klick auf "0 M" tut nichts, der Rest fehlt weiter.
- **Erwartet:** Der Knopf nennt den ganzen Betrag und alle Teile.
- **Ursache:** Die Liste kommt aus dem Bedarf der Route, der Preis aus dem Bedarf ohne Route (Blattseite.cs:148/149, GeldAusruestung.cs:152 bis 157).
- **Wo noch:** Tourseite und Reiseseite.
- **Vorschlag:** Preis und Kauf aus derselben Liste. Dazu Daten prüfen: Trittleitern und Wandschlafplatz werden auch für klassische Routen gekauft.

## Funde Schwere B

| Nr | Erlebt und Nachstellen | Erwartet | Ursache | Wo noch | Vorschlag |
|---|---|---|---|---|---|
| F4 | Staatsbergsteiger haben am 2.1.1963 "Your next trip", Zahlfristen, Kosten 7.359 M bei 1.920 M Konto. Keine Post, kein Satz, nie gefragt. 2 von 2 Figuren (Kirgisien Tetnuldi, Georgien Janga). Art 6, 21 | "Der Verband stellt dich auf", Ja oder Nein, wer zahlt | gelesen: Staat.cs, Sommerlager nimmt die eigene Figur mit | Meisterschaft, Gegenbesuch, DDR, Polen: nicht geprüft | Wie eine Einladung behandeln |
| F5 | "Plan a tour together" (Begegnung) legt sofort Berg, Route und Termin an, 17 Tage bei 5 Urlaubstagen. Auch eine Wintertour für eine Figur mit "Never: in winter". Art 6 | Frage nach Ziel und Termin | offen | Jede Begegnung mit diesem Knopf | Vorschlag zeigen, dann bestätigen lassen |
| F6 | "Want to meet again?" "Love to": nichts geschieht. Man muss selbst unter "Your week" ein Treffen eintragen, sonst "You never called X back". 11 mal Ja, 0 Treffen. Art 7, 16 | Termin wird gefragt oder gesagt, wo | Der selbsttätige Weg ist für die eigene Figur aus (Privatleben.cs:140) | "Want to meet you" nicht geprüft | Nach dem Ja Tag und Art fragen |
| F7 | "Move in together" und "Talk about a child" (Paar gleichen Geschlechts): Klick, nichts. Art 7 | Satz, warum nicht, oder Knopf fehlt | Ablehnung ohne Text (Privatleben.cs:425), die Sätze gibt es (beziehungen.en.json) | alle Knöpfe der Familienseite | Grund zeigen |
| F8 | Übergang Kindheit in die Welt: mein Wochenplan wird still auf Standard gesetzt, der Beruf "Tradesperson" ohne Frage nach dem Handwerk. Neue Erwachsene starten mit gesetzter Wohnung, Lebensart, Woche. Art 6 | Plan bleibt, Beruf wird gewählt | daten/karriere.json wochenplan_am_anfang, SpielkernKindheit.cs:23 | alle Kindheiten | Plan übernehmen, sonst sagen |
| F9 | Mentor wechselt nach der ersten Tour still von Georg zu Dietrich. Art 6 | Meldung | offen | nicht gesucht | Satz ergänzen |
| F10 | "Your money lasts for 0 more months." "Look for work" macht sofort Hilfsarbeiter, ohne Liste. Art 6 | Auswahl | offen | nicht gesucht | Arbeitsseite öffnen |
| F11 | "You could do something else for a living now." nennt keinen Beruf und keinen Lohn, "Quit and do it" ist vorgewählt. Art 8, 21 | Beruf und Lohn im Satz | GeldEreignisse.cs:53 gibt beides mit, der Text nutzt es nicht | andere Fragen: nicht geprüft | Platzhalter in den Text |
| F12 | Vorschlag "5 days, 2746 M" wird zu 6 Wochen ein Jahr später, Reiseseite nennt 20 M ohne Reisekosten. Tre Cime: Plan 30 M, Reise 14 M. Art 8 | gleiche Zahlen | Reise wird getrennt gebucht (FahrtSeite.cs:74, GeldFahrt.cs:70) | jede Tour mit Anreise | Gesamtkosten mit Reise |
| F13 | "Break up" fragt nur "Really?", danach andere Summe (21.932 wird 31.256 M). Wechsel zum Profi fragt nur "Really?", die Geldwarnung kommt erst danach. Art 8 | Folgen vor dem Ja | offen | nicht gesucht | Folgen in die Nachfrage |
| F14 | Vom Spiel vorgeschlagene Tour, erst nach Anreise und Kauf "a pitch none of you can lead". In der Routenliste heißt dieselbe Route nur "hard for you". Art 16 | Warnung beim Vorschlag | PlanungZiele.cs:359, SpielwerteZurueck.cs:111 | Vorschläge, Einladungen, eigene Planung | Vor der Zusage prüfen |
| F15 | Tagebuch "can't climb until 21 February", trotzdem Tour geplant und gegangen, neue Erfrierung, keine Warnung. Einmal gesehen, Regel gelesen. Art 8, 16 | Warnung oder Sperre | LeuteGesundheit.cs:41 erlaubt der eigenen Figur den Start | jede Verletzung | Erlauben, aber beim Planen und am Start warnen |
| F16 | Figur stirbt am 16.2., der Bericht nennt Tode der Begleiter am 19.2., ihr Profil ist schon "died". Zweimal nachgestellt. Art 12 | nur Bekanntes | Szenenfolge.cs:140 bis 145 rechnet die Tour sofort zu Ende | jeder Tod der eigenen Figur mit Team | Folgen erst melden, wenn der Tag da ist |
| F17 | Todestag falsch: Bericht "13 May", Endbild "23 May 1999". Auch 20.9. gegen 5.10.1964. Art 12 | ein Datum | vermutlich Bestand.cs:93 setzt den Tag am Ende der Fahrt | jeder Tod auf mehrtägiger Fahrt | Tag des Ereignisses nehmen |
| F18 | Rettung kostet 10.000 M ohne Meldung, dazu "Wages −4,846 M" ohne Erklärung. Einmal gesehen. Art 7, 21 | Satz mit Betrag und Grund | offen, Lohnabzug GeldUrlaub.cs:310 | nicht gesucht | Meldung |
| F19 | Eine Route hat zwei Namen: Trugberg "East Flank" und "South Ridge / Normal Route", Mont Blanc "Innominata Face" und "Ridge". Art 12, 29 | ein Name | zwei Namensquellen, Stelle offen | Routen mit beiden Quellen | nur eine Quelle |

| F37 | Wohnung "Buy": bei 118.125 M auf dem Konto ein Haus für 72.000 M gekauft, nur "Really?", danach Kredit von 30.790 M mit 180 M im Monat. Auch die Partnerfrage "Buy it" nennt keinen Kredit. Art 6, 8 | Kredit vor dem Ja nennen, bei genug Geld keinen nehmen oder fragen | WohnungSeite.cs, kauf: nimmt den größten möglichen Kredit (gelesen) | Haus, Klein, Groß | Kredit wählbar, Betrag im Knopf |
| F38 | Plan "Weather report: Yes" und "Radios: Yes", auf der Expeditionsseite steht "Weather · from the sky". Art 12, 20 | Wetterbericht und Quelle angezeigt | SpielwerteExpedition.cs:291 und 297 setzen fest "nur Himmel" (gelesen). Die Mannschaft nutzt den Funk (BergtourTempo.cs:69) | jede Expedition | Anzeige aus dem Plan nehmen |
| F39 | Yala Peak 1986: "You have climbed the mountain. If you carry on, everyone who has not been up..." obwohl die Figur (Leiter) nicht oben war. Davor "Do you go on alone?", "I go on alone" führte gleich zu "Back in base camp". Art 29 | eigener Satz, wenn nur andere oben waren | SpielwerteExpedition.cs:229 prüft, ob irgendwer oben war (gelesen, im Stand: Figur fehlt in der Gipfelliste) | jeder Leiter, der selbst nicht oben war | "Your team has climbed the mountain" |
| F40 | Denali 1967, Gipfel am 8. Juli, im August immer noch dort: Basislager "Food 0 days", Lager 1 "Food for 16 days", Lager 2 10 Tage. "hunger" mild, dann severe. Keine Frage, kein Rat, nur die Zeile "Luciano is ill: hunger". In einem von zwei Läufen starb er daran am 27.8. Nachstellen: `redwm/b1/stand_hunger_davor.json.gz` laden und jeden Tag "Go" oder "Until something happens". Art 6, 12 | bei leerem Essen anhalten und fragen: absteigen, Essen holen, heim | offen (gemessen nur die Vorräte) | jede lange Expedition. Ob "Change" am Plan Essen holt: nicht geprüft | Frage bei 0 Tagen Essen |

## Funde Schwere C

| Nr | Erlebt (Nachstellen) | Ursache, Wo noch | Vorschlag (erwartet) |
|---|---|---|---|
| F20 | Kindheit, erste eigene Tour: "Start climb" ist hell und tut nichts, erst nach Umpacken | SpielwerteKindheit.cs:198, Grund bleibt leer | Grund zeigen |
| F21 | "the the Schneibstein", "the the Blaueis glacier", "from Bernese Alps" | offen, wohl Namen mit eigenem "the" | Artikel nur einmal |
| F22 | "You have no money." bei 1.805 M (Autokauf). "You have for it −1,333 M" ohne Erklärung | WohnungSeite.cs:41, auch AusruestungSeite.cs:65 | "Nicht genug", Rechnung zeigen |
| F23 | Bericht "Route · the route", "the way up the Hochkalter" | Erzaehler.cs:74 und 286, deutsche Routennamen | echten Namen nehmen |
| F24 | Früh umgekehrt nach Routenwechsel, Lebenslauf nennt die nie betretene alte Route | Fahrten.cs:258 | gegangene Route merken |
| F25 | "You are at the mountain." auf dem Heimweg und bei Toten | offen | Zeile je Lage |
| F26 | "Highest point 4,541 m" bei Start auf 4.554 m | vermutlich Tourende.cs:76 bis 80 | Start mitzählen |
| F27 | Um 4 Uhr, kurz nach Aufbruch, alle ausgeruht: "I need to lie down" | berg.en.json:1681 ohne Zeitbedingung, dort auch 9, 11, 14 | Bedingung Zeit |
| F28 | Am Fuß des Bergs alle Zeitknöpfe grau, Startseite "Nothing to do", nötiger Knopf nur unter "Trip" | Dru und Ama Dablam | Knopf auch auf der Startseite |
| F29 | "The bank won't lend you anything right now." ohne Grund | offen | Grund nennen |
| F30 | "Greatest climbs" führt den Berg, an dem man starb oder nur half | Rückblick und Profil "Best climbs" | nur eigene Gipfel |
| F31 | Endbild "1964 to 1985" (Karrierebeginn), Profil "1943 to 1985", Tote "in the best years" | offen | eine Zählung, Vergangenheit |
| F32 | Figur erstellen: "Talent", "Focus", "Skill points 40 oder 50" ohne ein Wort Erklärung | Erstellung Schritt 3 | je eine Zeile |
| F33 | Verheiratet, im Wochenplan steht sonntags "Meeting someone" (2 Figuren) | das Feld der früheren Verabredung | "Time with Anna" |
| F34 | Kasten "Your diary" auf der Familienseite: "Back from the Matterhorn. We were on top." ohne Namen, bei Figuren, die nie am Berg waren (2 Figuren). Auf der Tagebuchseite steht der Name dabei | Familienseite | Name davor |
| F35 | Tochter 2 Jahre: "Spend 23 January together" grau, "still too young to climb" (Hermann Gisler, 1971) | Knopf sagt nichts von Klettern | Knopf beim Namen nennen oder Zeit ohne Klettern erlauben |

| F41 | "Random talent" macht den Charakter ungültig: "Done" grau, Grund "Rock purist needs the talent focus rock and big wall" steht ganz unten. Neu, erwachsen, Saat 5, "Random talent", "Next": sofort nachgestellt | Würfel ändert den Schwerpunkt, nicht den Charakter (NeuerKletterer.cs:239 bis 245) | unpassende Eigenschaft mitwürfeln oder Grund neben "Done" |
| F42 | Zu F36: Tagebuch zum Tod datiert "1 April, 9 am" (Bericht "31 March"), nach "It ends here." folgen noch "You are in..." und "You fix the hour for turning back. 1 pm." Todesort "at 3,853 m" ist das Basislager, höchster Punkt 5.463 m | offen | Reihenfolge und ein Datum |
| F43 | Anmarsch endet "4,400 m · Base camp", Expedition nennt "Base camp 3,853 m". Lagerseite "about 5 hours to the top", Kletterseite "About 8 hours". "7,530 m to go" an einem 5.500 m Berg (gemeint ist Strecke) | offen, Yala Peak | eine Höhe, eine Dauer, "Weg" dazuschreiben |
| F44 | "Anna would like to buy a place of your own" steht noch nach dem Hauskauf, 17 Jahre lang | Privatleben.cs:411 prüft nicht, ob schon eine eigene da ist | Wunsch beim Kauf löschen |
| F45 | Wohnung "You would get 32,832 M", aufs Konto kommen 20.945 M, der Kredit wird still abgezogen | Wohnungsseite | "davon Kredit ..." dazu |
| F46 | Profil: "Normal talent, strongest in all-rounder." | PersonSeite, ein Satz für alle Schwerpunkte | eigener Satz für Allrounder |

## Verdacht, nicht nachgestellt

| Nr | Was | Warum nicht nachgestellt, Vorschlag |
|---|---|---|
| V2 | "Turn back. The others wanted it that way.", ohne dass gefragt wurde (Ama Dablam 1989). Bei "Only danger" rechnet das Spiel den eigenen Wunsch selbst (Szenenfolge.cs:157, 426, 446) | kein Spielstand davor, vom Selbstspieler erlebt. Vorschlag: Umkehren immer fragen |
| V3 | Rosengartenspitze 1992: "rescued" nach 20 Tagen, höchster Punkt ist der Start, keine Verletzung | kein Spielstand davor, der Selbstspieler hatte vermutlich immer "Warten" gedrückt |
| V4 | "We said we'd turn back if it got like this", ohne dass etwas ausgemacht war | vermutlich kein Textfehler: das Spiel legt selbst eine Uhrzeit fest ("You fix the hour for turning back. 1 pm."). Dann wäre nur offen, dass man nicht gefragt wird |

## Art 6: Wer entschied

Die Wunschliste entstand vor dem Spielen (`redwm/b1/selbst_bestimmen.md`).

| Bereich | Ergebnis |
|---|---|
| Anfang (S1, S2) | gefragt. Still: Beruf nach der Kindheit (F8), Mentorwechsel (F9), Beruf "Paid by the state" |
| Alltag (S3, S4) | Krankheit am Berg wird gefragt. Still: Wochenplan (F8) |
| Geld und Besitz (S5 bis S8) | still: Hilfsarbeiter (F10), Wohnung und Lebensart voreingestellt, Kauf größer als gezeigt (F3), Kredit beim Wohnungskauf (F37) |
| Menschen (S9 bis S11) | Paar, Heirat, Kind gefragt. Still: Tour mit Bekannten (F5) |
| Ziele und Planung (S12 bis S16) | Traum und eigene Planung gefragt. Reiseart automatisch (bekannt) |
| Einladungen (S17) | gefragt. Nicht: Staatsfahrten (F4). Zweite Zusage streicht still die erste (bekannt Nr 21, selbst gesehen) |
| Am Berg (S18, S19) | meist gefragt. Nicht: Gipfeltag mit Zeitknopf (F36), Hunger (F40), Umkehrzeit legt das Spiel fest, Verdacht V2 |
| Nachher und Ende (S20, S21) | gefragt |

Nicht geprüft: was geschieht, wenn man eine Frage mit "Answer by" verfallen lässt. Ämter im Verein, Schüler, Genehmigungen.

## Wie gesucht, was offen ist

| Art | So gesucht | Nicht geprüft |
|---|---|---|
| 6 Entscheidung ohne mich | Wunschliste, dann Fragen, Tagebuch, Woche, Konto je Leben verglichen | siehe oben |
| 7 Keine Rückmeldung | nach jedem Klick den Bildschirm verglichen | Seiten Verein, Genehmigung, Bücher kaum benutzt |
| 8 Folgen vorher unsichtbar | vor Kauf, Zusage, Wechsel gelesen und danach Konto und Plan verglichen | nicht jede Nachfrage |
| 12 Läuft, ist Unsinn | Berichte, Profil, Rückblick, Tagebuch gelesen | lange Läufe nur in Stichproben gelesen |
| 16 Prüfung nach der Zusage | Warnungen erst nach Zusage gesucht, einmal eine Warnung übergangen | Firmenfahrten |
| 20 Beschriftung | Schalter benutzt: Mann und Frau, Tod endgültig, "You can load an older save" (gespeichert, Monate gespielt, geladen: richtig), Partnersuche Nobody, Women, Men, Both, Arbeit, "Play it all", "Only danger", "Skip to the end", "Your climber assigns" und "You assign", Reserve, Funk, Wetterbericht (F38), "Split the day" | nicht jeder Schalter bis in die Wirkung verfolgt (Reserve nur Anzeige) |
| 21 Ohne Zusammenhang | Meldungen und Fragen einzeln gelesen | Post nur selten |
| 29 Text passt nicht | mitgeschriebene Bildschirme gelesen | nicht alle Sätze erreicht |

Laden: Vorher und nachher verglichen (Alltag, Frage, Reise, Expedition, Berg, Endbild), dabei gleich, außer F1. Umkehren, Abbrechen und Routenwechsel kamen vor, aber nicht in jedem Leben. Als Leiter eigene kleine Touren und eine große Expedition (Yala Peak). Hauptseiten und Unterseiten als Bild angesehen, nicht jeden einzelnen Bildschirm der langen Läufe.

## Nicht prüfbar, Nebenbeobachtungen

- Ohne 3D: eigene Linien zeichnen, Bild der Route. "Let X suggest" an einem unberührten Gipfel zeigt hier nur "I see no line".
- Fenster schließen in der Windows App nicht prüfbar.
- Speicher: Das Spiel braucht nach dem Laden etwa 0,8 bis 2 GB und wächst nach einigen Spieljahren auf 3 bis 5 GB, auch ohne eigene Tour. Hier brach es mehrfach wegen vollem Speicher ab. Ursache offen, sollte gemessen werden. Alle langen Leben wurden deshalb in Abschnitten gespielt.
- "from of the Santnerpasshütte": Wort für Wort übersetzte Routennamen, zählt zum bekannten halben Deutsch, sieht aber kaputt aus (Titel.cs).

## Zu entscheiden

1. Sollen Staatsbergsteiger zu Fahrten gefragt werden? Vorschlag: ja, mit einem Satz vom Verband. Ablehnen darf etwas kosten.
2. Darf eine verletzte Figur trotzdem los? Vorschlag: ja, mit Warnung beim Planen und am Start.
3. Darf man einen Tag mit eigenem Aufstieg überspringen? Vorschlag: nein, das Spiel hält an und fragt.

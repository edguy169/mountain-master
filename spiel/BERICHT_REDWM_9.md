# RED World Mode mit Seiten, Prüfer 9 (Oberfläche)

Bericht vom 2. Januar 2027 zum Spielstand `redwm` 307b44a2.

## In einfachen Worten

43 Fehler sind gefunden und nachgestellt: 3 schwere, 14 mittlere, 26 kleine.

**Die drei schweren Fehler**

1. "Reise absagen" am Berg wirft einen aus der Karriere ins Hauptmenü. Was am Berg passiert ist, auch ein Tod, ist danach ungeschehen, auch bei "Tod ist endgültig" (F18).
2. Der Knopf zum Kaufen der Ausrüstung sagt 0 M und bucht 795 M ab (F8).
3. Vor dem Losgehen zur Pumori steht "7 Tage zu Fuß", danach dauert der Marsch 27 Tage (F1).

**Die wichtigsten mittleren Fehler**

- Der Partner kann beim Warten am Berg sterben, ohne dass das Spiel ein Wort sagt (F17).
- Beenden oder Laden fragt nach Verkaufen oder Kündigen nicht nach (F20).
- Ein scharfer "Really?" Knopf bleibt scharf. Ein späterer Druck kündigt sofort (F36).
- Wer krank ist, kann trotzdem eine Tour planen. Am Abreisetag verschwindet sie ohne Meldung (F37).
- Wer für immer aufgehört hat, kann noch Fahrten buchen (F25).
- Dieselbe Sache hat an zwei Stellen verschiedene Zahlen, Namen oder Fristen (F28, F29, F30, F21).

**Zu entscheiden** ist eine Sache. Nach "Load" steht man immer auf "Trip" oder "Home", nicht auf der Seite von vorher. Mein Vorschlag ist, das so zu lassen.

## Wie viel wirklich geprüft ist

| Liste | Geprüft | Offen und warum |
|---|---|---|
| 1 Seiten | 48 von 48 Seiten und Fenstern gesehen. Die 31 Hauptseiten in 434 von 434 Größen und Sprachen | Fuß und Fahrenheit nur in der kleinsten Größe. Nicht jeder Spielzustand in jeder Größe |
| 2 Knöpfe | 871 von 871 auf den Seiten (550 gedrückt, 38 grau, 280 dieselben im Rahmen, 3 eigens) | Knöpfe am Berg und einzelne Antworten in Fragen |
| 3 Ansehen ändert nichts | 31 von 31 Seiten, 30 von 30 Fenstern | nichts |
| 4 Gleiche Zahl | 7 von 7 Zahlenarten | nicht jede Zahl auf jeder Seite, Zahlen auf der Weltkarte |
| 5 Was nicht geht | 38 von 38 grauen Knöpfen der Seiten | weitere Fälle "geht nicht" habe ich nicht vollständig aufgezählt |
| 6 Wege | 27 von 27 Seiten mit Zurück, Laden 25 von 25, offene Frage 40 von 40 | nichts |
| 7 Meldungen | 39 von rund 58 Fragearten am Bildschirm | 19 Fragearten kamen nie vor. Die übrigen Meldungssätze sind nicht gezählt |
| 8 Einheitlich | 25 von 25 Entwürfen mit Gegenstück | ein Entwurf hat keine Seite im Spiel |

Die Listen sind damit nicht lückenlos. Die Gründe stehen unten bei jeder Liste.

## Funde

### F1, Art 9 (falsche Zahl), Schwere A: Anmarsch 7 Tage angekündigt, 27 Tage gelaufen
- **Was der Spieler erlebt:** Auf der Reiseseite steht "On foot from here: 7 days". Nach "Start walking" steht "You arrive on Friday, 1 May 1964". Heute ist der 4. April, das sind 27 Tage. Start ist Banepa, nicht Lukla.
- **Nachstellen:** `!karriere expedition` (Pumori 1964), Saat 1, Seite Trip. Bild `redwm9/bilder/F02_anmarsch_7_tage.jpg`.
- **Erwartet:** Dieselbe Zahl und derselbe Weg. Wer den Flug zum Berg bezahlt, fliegt auch.
- **Bekommen:** 7 Tage angezeigt, 27 Tage Marsch. Auch "At the mountain 4 April to 2 June" stimmt dann nicht.
- **Ursache:** `Zeit/ZeitthemaReisen.cs` (`Plan`) wählt ab 1964 den Flug nach Lukla (7 Tage, Preis inbegriffen). `Expeditionen/Marschieren.cs` fragt `Anmarsch(ziel, jahr)` ohne Flug und geht ab Banepa.
- **Wo noch:** jedes Ziel mit `flug` in `daten/anmarsch.json`, ab dem Jahr des Flugs. `FahrtSeite.cs` ("Walk in") und `LeitenSeite.cs` rechnen ebenfalls ohne Flug.
- **Hinweis:** Teil D (Reiseart selbst wählen) berührt das, beschreibt diesen Widerspruch aber nicht.
- **Vorschlag:** Die Wahl aus `Plan` an der Fahrt speichern. Marsch und alle Seiten nehmen genau diese.

### F2, Art 7 (Anzeige), Schwere B: Auswahl "Route" ist zusammengequetscht
- **Was der Spieler erlebt:** Beim Planen steht der Routenname in vier Zeilen in einem winzigen Kasten, die letzte Zeile ist abgeschnitten.
- **Nachstellen:** `!karriere tour`, Planning, New plan, Matterhorn. Bild `redwm9/bilder/F01_route_gequetscht.jpg`.
- **Erwartet:** Der Name ist ganz lesbar.
- **Bekommen:** "North Face, Schmid Route" abgeschnitten.
- **Ursache:** Knopf "Routes in 3D" und der Grund "You are already on your way." stehen in derselben Zeile und nehmen den Platz.
- **Wo noch:** auch in den Lagen `tod`, `leben 1973` und `leben 2005` (alle Matterhorn): lange Routennamen werden abgeschnitten oder laufen über den Pfeil. Andere Größen und Deutsch sind noch nicht geprüft.
- **Vorschlag:** Den Grund unter die Zeile setzen.

### F3, Art 18 (Grund), Schwere C: "Du kannst nicht so lange weg", obwohl Urlaub geht
- **Was der Spieler erlebt:** Unter "What Anton thinks" steht "You cannot be away that long.", in derselben Ansicht "Time off: You can go". Der wahre Grund ist die laufende Tour.
- **Nachstellen:** `!karriere tour`, Planning, New plan, Matterhorn (oder Eiger). Bild `redwm9/bilder/F05_cannot_be_away.jpg`. Ab Juni verschwindet der Satz.
- **Erwartet:** "Du bist dann schon unterwegs", wie beim Knopf.
- **Ursache:** `Planung/PlanungSpieler.cs:92` wirft "Fahrt nicht frei" und "darf nicht fehlen" in denselben Grund.
- **Wo noch:** jede neue Planung während einer Fahrt. Bei Familie oder Hobbykletterern derselbe Satz ist Verdacht, noch nicht nachgestellt.
- **Vorschlag:** Zwei Gründe, zwei Sätze. Als ersten Termin einen nach der Rückkehr vorschlagen.

### F4, Art 9, Schwere C: "Du hast nichts geplant" mitten in der Tour
- **Was der Spieler erlebt:** Zuhause steht "You have nothing planned." mit Knopf "Plan a trip", darunter die Woche voll mit "Matterhorn".
- **Nachstellen:** `!karriere tour`, Home. Bild `redwm9/bilder/F04_nichts_geplant.jpg`.
- **Ursache:** `Geruest/Fahrten.cs:94` (`Naechste`) zählt nur geplante Fahrten, nicht die laufende.
- **Wo noch:** auch die Seite Genehmigungen ("Your trips: You have nothing planned.").
- **Vorschlag:** Während einer Fahrt die laufende Fahrt zeigen.

### F5, Art 9, Schwere C: Lebensgeschichte "Alles" ist leer, "Tagebuch" hat 9 Einträge
- **Was der Spieler erlebt:** Climbers, eigenes Profil, History: "Everything" sagt "Nothing here yet.". Der Reiter "Diary" daneben zeigt 9 Einträge.
- **Nachstellen:** `!karriere expedition`, eigenes Profil, History, nacheinander Everything und Diary.
- **Ursache:** `Seiten/Karriere/PersonGeschichte.cs:55-70`: "Everything" enthält das Tagebuch nicht.
- **Wo noch:** nur das eigene Profil (nur dort gibt es "Diary"), auch in der Lage `tour`.
- **Vorschlag:** "Everything" zeigt auch das Tagebuch.

### F6, Art 7 (Anzeige), Schwere C: Die Wochenseite zeigt Änderungen, die nicht gelten
- **Was der Spieler erlebt:** Er stellt Freitag bis Sonntag auf "Rest", geht zurück und spielt drei Wochen. "Your week" zeigt weiter "Rest", die Startseite zeigt "Work", er wird bezahlt.
- **Nachstellen:** `!karriere fuehrer`, Home, Your week, Fr, Sa, So auf Rest, nicht "Keep this week" drücken, Home, dreimal "1 week", Your week. Bilder `redwm9/bilder/F06_woche_entwurf.jpg`, `F06_zuhause_arbeit.jpg`.
- **Erwartet:** Beim Weggehen wird gefragt, oder der Entwurf verfällt, oder er ist klar als "gilt noch nicht" zu sehen.
- **Bekommen:** Nur die beiden Knöpfe oben verraten es.
- **Ursache:** `Seiten/Karriere/WocheSeite.cs`: `_entwurf` bleibt über das Verlassen der Seite hinaus bestehen.
- **Vorschlag:** Über der Woche "Noch nicht übernommen" schreiben, oder jede Änderung sofort gelten lassen.

### F7, Art 9, Schwere C: Bergführer ohne Führungstage: "750 M Lohn, 410 M übrig", es kommt nichts
- **Was der Spieler erlebt:** Kein Tag der Woche ist "Guiding". Im Februar steht "Earned 0 M, spent 340 M". Die Seite Arbeit sagt weiter "Wage 750 M a month" und "Left over each month 410 M".
- **Nachstellen:** `!karriere fuehrer`, Woche Fr bis So auf Rest, "Keep this week", zehnmal "1 week", Work and money. In der Lage `leben 1973` steht 1.200 M Lohn, seit 12 Monaten kam nichts, und die Bank leiht höchstens 18 M.
- **Erwartet:** Lohn und Rest nach den geplanten Führungstagen, oder der Satz, dass nur geführte Tage bezahlt werden.
- **Ursache:** Die Anzeige nimmt den vollen Monatssatz, bezahlt wird nur der geführte Tag (`Geld/GeldFuehren.cs`).
- **Vorschlag:** "bis zu 750 M, je nach geführten Tagen" und den Rest aus dem Wochenplan rechnen.

### F8, Art 9 und 8 (falscher Preis), Schwere A: "Kaufen, 0 M" bucht Hunderte M ab
- **Was der Spieler erlebt:** Beim Planen fehlt Ausrüstung. Der Knopf sagt "Buy it, 0 M" (oder 40, 65, 230, 255 M). Nach dem Druck sind 245 bis 795 M weg. Keine Rückfrage, kein Satz.
- **Nachstellen:** `!karriere leben 1985`, Planning, New plan, Eiger, Knopf bei "Gear". 13.933 M vorher, 13.138 M nachher. Bild `redwm9/bilder/F08_kaufen_0M.jpg`. Ebenso auf der Seite der geplanten Fahrt (`redwm9/bilder/F08_fahrt_0M.jpg`, Lage 2005: 0 M angezeigt, 1.305 M gebucht).
- **Erwartet:** Der Knopf nennt genau den Betrag, der abgebucht wird.
- **Bekommen:** In 18 von 18 Fällen (je sechs Berge in drei Lagen) stimmt der Preis nicht.
- **Zu wenig Geld:** Mit 300 M bleiben 5 M und ein Teil der Liste fehlt weiter, ohne Satz. Der Knopf bleibt drückbar, zeigt "0 M" und tut dann nichts (Art 18 und 21).
- **Ursache:** `Seiten/Karriere/Blattseite.cs` (`Ausruestungszeile`): Die Fehlliste rechnet mit der Route, der Preis (`Geld/GeldAusruestung.cs`, `FehlendeAusruestung`) ohne Route, also nach einer anderen Liste.
- **Wo noch:** jede Seite mit dieser Zeile, bei allen Touren mit gewählter Route. Expeditionen sind nicht betroffen (dort gilt ohnehin die Liste ohne Route).
- **Vorschlag:** Preis aus genau der angezeigten Fehlliste rechnen. Reicht das Geld nicht, vorher sagen, was gekauft wird und was nicht.

### F9, Art 9, Schwere C: "Wer ist wo" nennt Daten, die schon vorbei sind
- **Was der Spieler erlebt:** Am 1. Juni steht auf der Welt-Seite "Jacek Wojciechowski, Mont Blanc, until 24 May".
- **Nachstellen:** `!karriere leben 2005`, World. Auch im normalen Spielverlauf: `!karriere heim`, wochenweise weiter, am 25. September 1963 steht "Albert Fischer, Eiger, until 23 September" (1 Fall in 150 Wochen).
- **Erwartet:** Ein Datum ab heute, oder "überfällig".
- **Ursache:** `Seiten/Karriere/WeltSeite.cs` zeigt das geplante Rückkehrdatum. Die Tour der anderen läuft länger, das Datum wird nicht nachgezogen. Warum sie länger läuft: offen.
- **Vorschlag:** Bei Überschreitung "noch unterwegs" oder das neue Datum zeigen.

### F10, Art 7 (Anzeige), Schwere B: Lebensstil wählen, und sichtbar passiert nichts
- **Was der Spieler erlebt:** Auf der Wohnungsseite drückt er "Good, 560 M" oder "Frugal, 100 M". Markiert bleibt "Normal". Kein Satz, nichts. Der Knopf wirkt kaputt.
- **Nachstellen:** `!karriere heim`, Home, Wohnung, "Good, 560 M". Erst im Februar ist "Good" markiert.
- **Erwartet:** Sofort sichtbar, dass die Wahl gilt ab dem 1. des nächsten Monats.
- **Ursache:** `Geld/GeldHaushalt.cs` (`SetzeLebensart`) merkt die Wahl für den nächsten Monat vor (so gewollt, P137). `Seiten/Karriere/WohnungSeite.cs` zeigt das Vorgemerkte nicht.
- **Vorschlag:** "Ab 1. Februar: Good" unter die drei Knöpfe.

### F11, Einheitlich, Schwere C: Beträge mal mit, mal ohne Tausenderzeichen
- **Was der Spieler erlebt:** Oben steht "9,784 M", in Rückfragen "about 2424 M for you" und "Your share is 12459 M", in "What happened" "9490 M", auf Home das Angebot "5000 M".
- **Nachstellen:** `!karriere heim`, weiter bis eine Einladung mit vierstelligem Preis kommt. `!karriere tour`, Home, "What happened".
- **Ursache:** Die Seiten nutzen `M()` in `Seiten/Karriere/Blattseite.cs`, die Sätze der Rückfragen und Meldungen bekommen die rohe Zahl.
- **Wo noch:** Auf Deutsch steht Geld mit Komma ("29,403 M", liest sich wie 29 M), andere Zahlen mit Punkt ("33.762" in der Hall of Fame).
- **Vorschlag:** Auch in Sätzen dieselbe Zahlenschreibweise, auf Deutsch mit Punkt.

### F12, Art 21 (Meldung), Schwere B: "Kündigen und machen", aber was?
- **Was der Spieler erlebt:** Rückfrage "You could do something else for a living now." mit "Quit and do it" und "Keep my job". Kein Wort, welche Arbeit und warum. Wer zustimmt, ist danach Bergführer statt Büroangestellter.
- **Nachstellen:** `!karriere heim`, weiter bis 13. Januar 1963 (erste Rückfrage).
- **Erwartet:** Name der neuen Arbeit, Lohn, Folgen.
- **Ursache:** `Geld/GeldEreignisse.cs:53` gibt Beruf und Grund mit, der Satz `karriere_geld.frage_stelle` hat dafür keine Lücken.
- **Wo noch:** jede dieser Rückfragen, für jeden Beruf.
- **Vorschlag:** "Du könntest jetzt als Bergführer arbeiten, 750 M im Monat."

### F13, Art 7 (Anzeige), Schwere C: "Von zuhause bestellen" ist zusammengequetscht
- **Was der Spieler erlebt:** Der Name steht Wort für Wort untereinander, Zeilen laufen ineinander, nur ein Angebot ist zu sehen.
- **Nachstellen:** `!karriere leben 1973`, Deutsch, 1280x720 oder 1707x960, Home, Ausrüstung. Bild `redwm9/bilder/F13_bestellen_gequetscht.jpg`.
- **Ursache:** Preis, Knopf und "kommt zu spät" stehen in der schmalen rechten Spalte in einer Zeile (wie bei F2).
- **Vorschlag:** Den Grund unter die Zeile setzen.

### F14, Art 9 (Einheit), Schwere C: Zeitung nennt Meter, obwohl Fuß eingestellt ist
- **Was der Spieler erlebt:** Sonst stehen Höhen in Fuß, in der Zeitung "Umgekehrt auf 2307 m".
- **Nachstellen:** `!karriere tour`, Einheiten Fuß, World, Zeitung. Bild `redwm9/bilder/F14_meter.jpg`.
- **Ursache:** `texte/karriere_ruhm.*.json`, `karriere_ruhm.news_hoechsterpunkt` hat "m" fest im Satz.
- **Wo noch:** kein zweiter Satz mit fest eingebautem Meter gefunden (alle englischen Textdateien nach `{…} m` durchsucht).
- **Vorschlag:** Höhe wie auf den anderen Seiten umrechnen.

### F15, Art 9, Schwere C: Kleiner Kredit kostet das Vierfache
- **Was der Spieler erlebt:** "9 M" leihen heißt "1 M, 3 Jahre lang", also 36 M zurück, bei angezeigten 8 % Zins. Bei einem Jahr steht "dafür gibt es nichts".
- **Nachstellen:** `!karriere leben 1973`, Work and money, Ask the bank. Bild `redwm9/bilder/F15_kredit.jpg`.
- **Ursache:** `Geld/GeldregelnHaushalt.cs:63` rundet die Monatsrate auf ganze M auf. Bei großen Krediten fällt das nicht auf.
- **Wo noch:** alle sehr kleinen Beträge. Dass die Bank so wenig leiht, kommt von F7.
- **Vorschlag:** Die letzte Rate kürzen, oder unter 100 M nichts verleihen.

### F16, Art 18 (Grund), Schwere C: Zeitknöpfe grau ohne Grund
- **Was der Spieler erlebt:** Am Berg sind "1 day", "1 week" und "Until something happens" auf jeder Seite grau. Kein Satz, auch nicht beim Darüberfahren.
- **Nachstellen:** `!karriere tour`, Home.
- **Ursache:** `oberflaeche/seiten_karriere.js:25` sperrt die Knöpfe ohne Grund.
- **Wo noch:** jede Seite, solange man am Berg ist.
- **Vorschlag:** "Du bist am Berg" als Hinweis an die Knöpfe.

### F17, Art 21 (Meldung fehlt), Schwere B: Partner stirbt beim Warten, ohne ein Wort
- **Was der Spieler erlebt:** Er wartet am Fuß des Matterhorns auf gutes Wetter. Nach einem Klick auf "Until something happens" steht beim Partner "dead" und bei ihm selbst "knee injury, panic". Keine Meldung, kein Fenster, kein Satz. Die große Überschrift redet weiter über die Ausrüstung. Wer nicht auf die Teamliste schaut, merkt nichts.
- **Nachstellen:** `!karriere tour`, Saat 1, "Go to the mountain", "Start climb", dann wiederholt "Until something happens". Beim Sprung vom 7. auf den 8. Juni 1963. Skript `redwm9/proben/p28.py`. Bild `redwm9/bilder/F17_tot_ohne_meldung.jpg`.
- **Erwartet:** Ein Fenster, das sagt, wer verunglückt ist, wodurch und was jetzt geht.
- **Bekommen:** Nichts. Im Spielstand steht der Unfall (7. Juni, 20:30 Uhr am Ausgangspunkt, Eisschlag).
- **Ursache:** Die Meldungen aus dem Warten unten (`Entscheiden/BergtourGehen.cs`, `Ruhe`) kommen auf der Seite der Tour nicht an (`Seiten/Spiel/SpielwerteExpedition.cs`, `TuUnten`).
- **Wo noch:** vermutlich auch "1 day", "1 week" und "Wait a day", sie laufen über dieselbe Stelle (nicht eigens nachgestellt). Nur einmal beobachtet.
- **Vorschlag:** Nach jedem Warten anhalten, wenn jemand zu Schaden kam, mit demselben Fenster wie unterwegs.

### F18, Art 1 und 16 (kaputter Ablauf), Schwere A: "Reise absagen" wirft die Tour weg und wirft einen aus der Karriere
- **Was der Spieler erlebt:** Am Fuß des Bergs drückt er Planning, "Cancel this trip", "Yes, we go home". Er landet nicht zu Hause, sondern im Planer für eine Einzeltour, der nicht zur Karriere gehört. "Back" führt ins Hauptmenü. Dort gibt es kein "Weiter", nur "New career", "Single climb", "Load". Ohne endgültigen Tod wird nichts von selbst gespeichert: Wer nicht vorher gespeichert hat, verliert die Karriere.
- **Noch schlimmer:** Alles, was am Berg passiert ist, ist weg. Nach dem Absagen und Speichern lebt der tote Partner aus F17 wieder, das Knie ist heil, und man steht weiter "At the foot of the mountain" mit dem Knopf "Pack".
- **Nachstellen:** `!karriere leben 2005` (gewachsene Karriere, Eiger) oder `!karriere tour`, Schritte wie oben. Bilder `redwm9/bilder/F18_absagen.jpg` und `F18_tot_lebt.jpg`, Skript `redwm9/proben/p34.py`.
- **Mit endgültigem Tod:** Nach dem Absagen speichert das Spiel sogar selbst. Neu geladen lebt der Partner wieder (`redwm9/proben/p47_endgueltig.py`). Der endgültige Tod ist damit ausgehebelt.
- **Erwartet:** Die Fahrt ist abgesagt, Tote bleiben tot, man kommt in der Karriere nach Hause.
- **Bekommen:** 2 von 2 Karrieren landen in "Single climb" und dann im Hauptmenü.
- **Ursache:** `Seiten/Spiel/SpielwerteExpedition.cs:474` (`case Absagen`) räumt die Tour ab, ohne sie abzuschließen, und geht fest auf die Zielseite der Einzeltour, ohne zu fragen, ob eine Karriere läuft.
- **Wo noch:** jede Karrieretour ohne Expedition. Expeditionen gehen einen anderen Weg (`Abbrechen`), den habe ich nicht am Bildschirm geprüft.
- **Vorschlag:** In der Karriere die Tour genauso abschließen wie eine Heimkehr (Tote, Verletzte, Tage, Geld) und die Fahrt beenden. Keine eigene Regel.

### F19, Art 9, Schwere C: Dem Toten fehlt noch eine Hängematte
- **Was der Spieler erlebt:** Nach dem Tod steht oben "something is missing: Hammock, for one (Roman)". Darunter wird weiter "Set out" angeboten.
- **Nachstellen:** wie F17. Bild `redwm9/bilder/F17_tot_ohne_meldung.jpg`.
- **Ursache:** Die Liste der fehlenden Sachen wird nach dem Tod nicht neu gerechnet (Stelle offen).
- **Vorschlag:** Tote aus Ausrüstung und Essen herausrechnen.

### F20, Art 3 und 7 (Speichern), Schwere B: Nach Knöpfen fragt "Quit" und "Load" nicht, die Änderung ist weg
- **Was der Spieler erlebt:** Er verkauft Ausrüstung, kündigt seine Arbeit oder ändert den Lebensstil und drückt dann "Quit" oder "Load". Das Spiel fragt nicht nach, die Änderung ist weg. Vergeht dagegen ein Tag, fragt es "Save before you quit?".
- **Nachstellen:** `!karriere heim`, einmal speichern, Home, Gear, "Sell", Menü, "Quit". Skript `redwm9/proben/p41_ohne_rueckfrage.py`.
- **Erwartet:** Rückfrage wie nach einem Tag.
- **Bekommen:** 3 von 3 Knöpfen ohne Rückfrage, Gegenproben mit Rückfrage: ein Tag, eine beantwortete Frage.
- **Ursache:** `Seiten/Karriere/Blattseite.cs:72` meldet die Knöpfe nur als Auswahl an, nicht als Entscheidung. Nur Entscheidungen zählen als ungespeichert (`Seiten/SpielkernSeiten.cs`, `NachEntscheidung`).
- **Wo noch:** vermutlich alle Knöpfe in den Kästen (Kaufen, Mieten, Anträge) und "Fahrt absagen" (`VorhabenSeite.cs:14`). Nachgestellt nur die drei. Mit endgültigem Tod wird nach dem Verkaufen nicht gleich gespeichert, "Quit" holt es nach.
- **Vorschlag:** Jeder Knopf, der am Spielstand etwas ändert, zählt als Entscheidung.

### F21, Art 9 und Einheitlich, Schwere B: Dieselbe Route heißt zuhause anders als am Berg
- **Was der Spieler erlebt:** Gebucht ist "Eiger, Harlin Direttissima". Auf der Packliste und am Berg steht "Vaudrin-Route", ohne ein Wort dazu. Man glaubt, auf der falschen Route zu sein. Dazu ist "Vaudrin-Route" die deutsche Schreibweise im englischen Spiel.
- **Nachstellen:** Karriere bis 2005 (`!karriere leben 2005`), Seite Reise, dann "Go to the mountain". Bilder `redwm9/bilder/F21_zuhause_harlin.jpg` und `F21_berg_vaudrin.jpg`.
- **Erwartet:** überall derselbe Name, oder ein Satz, dass die Route hier nach dem Erstbegeher heißt.
- **Bekommen:** 2 von 2 Karrieren: "Harlin Direttissima" wird am Berg "Vaudrin-Route", "American Direttissima" (1973, Aiguille du Dru) wird "Creswell Route". Im Spielstand steht am Berg weiter die gebuchte Route.
- **Ursache:** so gelesen, nicht im Einzelnen nachgewiesen: Am Berg gilt der Name, den die Route in dieser Welt trägt (`Welt/Weltgeschichte.cs:42-52`), zuhause der Name aus den Büchern (`Seiten/Karriere/Blattseite.cs:125`, `Seiten/Spiel/SpielwerteZiel.cs:20`).
- **Wo noch:** Reise, Startseite, Frage zum Mitkommen und Post von zuhause gegen Packliste, Bergseite und Bericht.
- **Vorschlag:** Alle Seiten fragen denselben Namen ab, den dieser Welt.

### F22, Art 7 (Anzeige), Schwere C: "Change the route" ist nur als Strich zu sehen
- **Was der Spieler erlebt:** Nach dem Umkehren steht im Kasten "What now?" zweierlei nebeneinander. Vom letzten Knopf sieht man nur die Oberkante. Mit dem Mausrad kommt man hin, aber wer nur schaut, weiß nicht, dass es ihn gibt.
- **Nachstellen:** am Berg losgehen, umkehren bis "Back where you started". Bild `redwm9/bilder/F22_knopf_halb.jpg` (1600x900, Englisch).
- **Erwartet:** alle Knöpfe lesbar, Platz nach unten ist genug.
- **Bekommen:** Kasten 266 hoch, Inhalt 296. Einmal gesehen.
- **Wo noch:** jeder Kasten "What now?" mit langer fehlender Ausrüstung und zwei Spalten.
- **Vorschlag:** den Kasten in diesem Fall höher machen.

### F23, Art 21 (Meldung), Schwere B: "Something has happened to Fritz Haas." und sonst nichts
- **Was der Spieler erlebt:** Oben steht eine Leiste mit dem Namen eines Freundes. Was passiert ist, ob er lebt und was man tun kann, steht nicht da. Die Leiste lässt sich nicht anklicken und bleibt auf jeder Seite stehen.
- **Nachstellen:** Karriere `leben 2005`, nach der Eiger-Fahrt zuhause, 8. Juni 2005. Bild `redwm9/bilder/F23_etwas_passiert.jpg`.
- **Erwartet:** was passiert ist und wohin man klicken kann.
- **Bekommen:** nur "Something has happened to {name}." (zweimal, für zwei Leute). Auf Home, World, Climbers, Planning und in "Mail" steht nichts Weiteres dazu. Die Seite der Person selbst konnte ich nicht öffnen (Browser im Prüfaufbau aus Speichermangel abgestürzt).
- **Ursache:** Text `karriere_zuhause.halt_unfallbeifreunden` nennt nur den Namen; ausgelöst u. a. in `Karriere/Leute/LeuteGesundheit.cs:31` und `:54`.
- **Wo noch:** alle Anlässe, die "Unfall bei Freunden" melden.
- **Vorschlag:** ein halber Satz mit dem, was war (gestürzt, verletzt, gestorben), und die Leiste führt zur Person.

### F24, Art 7 (Anzeige), Schwere C: Mit zwölf Leuten sind die unteren Kästen der Startseite abgeschnitten
- **Was der Spieler erlebt:** Die Namensliste in "Your next trip" wächst und drückt "Guiding", "Work and money", "Shape and health" und "Life at home" auf eine Zeile zusammen.
- **Nachstellen:** Karriere `leben 2005`, Fahrt zur Pumori auf zwölf Leute setzen (Skript `redwm9/proben/mk_extrem.py` für die Art des Eingriffs), Startseite bei 1600x900. Bild `redwm9/bilder/F24_zwoelf.jpg`.
- **Erwartet:** die Liste endet mit "und 6 weitere", die Kästen bleiben lesbar.
- **Bekommen:** von den vier Kästen nur die erste Zeile. Mit sehr langen Namen schon bei sechs Leuten, dann nur noch die Überschriften.
- **Wo noch:** jede Seite, die alle Mitgehenden untereinander nennt. Kalender, Genehmigung und Planung waren in Ordnung.
- **Vorschlag:** nach vier Namen kürzen.

### F25, Art 1 und 16 (kaputter Ablauf), Schwere B: Nach dem Aufhören kann man weiter Fahrten buchen
- **Was der Spieler erlebt:** Er hört für immer auf und sieht den Rückblick. Über "Planning", "Home" und die anderen Knöpfe links kommt er in ein Spiel, das so tut, als ginge es weiter: "Plan this trip", "Buy it", "Switch", "Quit", Angebot eines Geldgebers. Die Fahrt wird gebucht, die Partnerin fragt, ob der Eiger gefährlich ist. Los geht sie nie, Zeitknöpfe gibt es nicht mehr.
- **Nachstellen:** `!karriere leben 1985`, Climbers, Private life, "Stop climbing for good", "Yes", dann Planning, "Plan it", "Buy it", "Plan this trip". Bilder `redwm9/bilder/F25_ende.jpg` und `F25_planen_nach_ende.jpg`.
- **Erwartet:** nach dem Ende nur noch ansehen, keine Knöpfe, die etwas ändern.
- **Bekommen:** Ausrüstung gekauft (13.933 M auf 13.138 M), Fahrt angelegt, Frage der Partnerin kommt.
- **Ursache:** offen.
- **Wo noch:** Startseite, Arbeit und Geld, Planung. Nach einem Tod nicht nachgestellt.
- **Vorschlag:** nach dem Ende auf diesen Seiten alle Knöpfe weglassen, die etwas ändern.

### F26, Art 1 (Ablauf), Schwere C: Während gerechnet wird, läuft ein zweiter Zeitknopf hinterher
- **Was der Spieler erlebt:** Er drückt "Until something happens" und gleich noch "1 day". Das Spiel hält bei der Frage an und geht dahinter trotzdem einen Tag weiter.
- **Nachstellen:** `!karriere heim`, beide Knöpfe im Abstand von 60 ms. Skript `redwm9/proben/b26.py`, Bild `redwm9/bilder/F26_zwei_tasten.jpg`.
- **Erwartet:** solange gerechnet wird und eine Frage offen ist, läuft keine Zeit.
- **Bekommen:** nur "Until something happens": 13. Januar 1963. Mit dem zweiten Druck: 14. Januar. Im Kern nachgestellt: "weiter" wird auch bei offener Frage ausgeführt.
- **Ursache:** offen (der Kern nimmt "weiter" an, obwohl eine Frage offen ist).
- **Wo noch:** zweimal derselbe Knopf war harmlos (8 von 8 Doppelklicks nur einmal gesendet).
- **Vorschlag:** bei offener Frage keine Zeit laufen lassen.

### F27, Art 7 (Anzeige), Schwere C: "1 week" tut beim ersten Druck gar nichts
- **Was der Spieler erlebt:** Er drückt "1 week", Datum und Seite bleiben genau gleich, ohne ein Wort. Erst beim zweiten Druck kommt eine Frage.
- **Nachstellen:** `!karriere leben 1985`, einmal "1 week". Bild `redwm9/bilder/F27_nichts_passiert.jpg`.
- **Erwartet:** die Zeit läuft, oder es steht da, was sie aufhält.
- **Bekommen:** 2 von 120 Wochen ohne jede Änderung in diesem Stand, 0 von 120 in zwei anderen Ständen. Selten, aber gesehen.
- **Ursache:** offen.
- **Wo noch:** "1 day" und "Until something happens" im selben Stand auch.
- **Vorschlag:** wenn die Zeit nicht läuft, immer sagen warum.

### F28, Art 9 und 7, Schwere B: Genehmigung zugleich "Done" und "Still missing"
- **Was der Spieler erlebt:** Er hat die Genehmigung beantragt. Auf der Seite der Fahrt steht rechts "Permit: Done", links "Still missing" mit dem Knopf "Apply for it". Drückt er ihn, kommt "You will hear from the office." und alles bleibt, wie es war. Er weiß nicht, ob er sie hat, ob der Antrag läuft oder ob er noch etwas tun muss.
- **Nachstellen:** Führen für eine Firma annehmen, Ziel Baintha Brakk, bei der Genehmigung "Apply for it", dann Planning, Open. Bild `redwm9/bilder/F28_genehmigung.jpg`, Skript `redwm9/proben/b27.py`.
- **Erwartet:** überall "beantragt, Antwort Ende des Monats", kein zweiter Antrag angeboten.
- **Bekommen:** "Done" (rechts und als grüner Haken auf "Lead an expedition"), "Still missing" (links), "apply by 13 November 1986" mit "Apply" (Seite Permits). Im Spielstand liegt genau ein offener Antrag, auch nach drei weiteren Drücken, Geld wird nicht doppelt gebucht.
- **Ursache:** "Done" heißt bei den Fristen "Antrag gestellt", links zählt erst die erteilte Genehmigung (`Seiten/Karriere/FahrtSeite.cs:50-51`). Den Zustand dazwischen kennt keine der Seiten.
- **Wo noch:** Fahrt, Lead an expedition, Permits.
- **Vorschlag:** ein dritter Zustand "beantragt" auf allen drei Seiten, ohne Knopf.

### F29, Art 9 (falsche Zahl), Schwere B: Dieselbe Fahrt kostet auf drei Seiten dreimal etwas anderes
- **Was der Spieler erlebt:** Beim Planen steht "Travel 18 M, Cost 32 M". Nach dem Buchen steht auf der Seite der Fahrt "All together 28 M", die Reise kommt gar nicht vor. Abgebucht werden "Travel 12 M" und "Food and lifestyle 14 M".
- **Nachstellen:** `!karriere heim`, Planning, New plan, ersten Vorschlag öffnen (Zugspitze), "Plan this trip", Kosten lesen, bis nach der Fahrt spielen, Work and money. Skripte `redwm9/proben/p60.py` und `p62.py`.
- **Erwartet:** eine Zahl, oder ein Satz, warum sie sich ändert.
- **Bekommen:** 32, 28 und 26 M. Am Eiger mit einem Begleiter ebenso: 98 M beim Planen, 64 M auf der Seite der Fahrt.
- **Ursache:** offen. Die Seite der Fahrt rechnet selbst (`Seiten/Karriere/FahrtSeite.cs:76`) und lässt die Reise weg.
- **Wo noch:** Planen, Fahrt, Konto. Bei teuren Expeditionen nicht nachgestellt. Die Zugspitze endete früher als geplant, die Abbuchung kann deshalb kleiner sein.
- **Vorschlag:** alle Seiten aus derselben Rechnung, Reise immer mit auf der Liste.

### F30, Art 9 (falsches Datum), Schwere B: Die Seite Genehmigungen nennt eine Frist, die nicht mehr gilt
![](redwm9/bilder/F30_frist.jpg)
- **Was der Spieler erlebt:** Am 14. November 1986 steht dort "Summer 1987, free, apply by 1 December 1986" mit dem Knopf "Apply". Wer drückt, liest "It's too late for Baintha Brakk. Pakistan wants the application 6 months ahead." Links auf derselben Seite steht für dieselbe Fahrt "apply by 13 November 1986".
- **Nachstellen:** Firmenleiter mit der Fahrt zum Baintha Brakk im Mai 1987, noch ohne Antrag, bis 14. November 1986 spielen (oder die fremden und eigenen Anträge zu diesem Berg aus dem Stand nehmen), Planning, Permits, Apply. Skripte `redwm9/proben/p63.py` und `b30.py`.
- **Erwartet:** ein Datum, und nach dessen Ablauf "too late".
- **Bekommen:** zwei Daten (13. November und 1. Dezember), der Antrag wird abgelehnt.
- **Ursache:** links zählt die Abreise minus 6 Monate (`Seiten/Karriere/GenehmigungSeite.cs`, `Stand`), so prüft auch das Spiel (`Karriere/Expeditionen/Genehmigungen.cs`, `KeineChance`). Rechts zählt der Monatsanfang der Jahreszeit minus 6 Monate (`Karriere/Expeditionen/Auskunft.cs`, `Genehmigungszeiten`).
- **Wo noch:** jede Fahrt, die nicht am Monatsersten der Jahreszeit losgeht.
- **Vorschlag:** rechts für die eigene Fahrt dasselbe Datum wie links; ist es vorbei, "too late".
- **Auch gesehen:** `!karriere leben 1985`, 1 June 1985, dieselbe Seite: links "apply by 1 April 1986", rechts für denselben Herbst "Autumn 1986, apply by 1 March 1986". Auch die Expeditionsseite und die Startseite nennen den 1. März.

### F31, Art 1 (leerer Zustand), Schwere C: Auf der Weltseite ist das Zeitungsfeld am Anfang leer
![](redwm9/bilder/F31_zeitung_leer.jpg)
- **Was der Spieler erlebt:** Im ersten Monat steht unten rechts ein leeres Blatt mit nur dem Knopf "Read the whole page".
- **Nachstellen:** `!karriere heim`, World. **Erwartet:** derselbe Satz wie auf der Zeitungsseite ("The first issue comes at the end of the month."). **Bekommen:** nichts.
- **Wo noch:** nur dort gesehen. **Vorschlag:** den Satz auch ins Feld schreiben.

### F32, Art 9 (Zahl ergibt keinen Sinn), Schwere C: "Bergfahrtenwerk Hellerkamm pays −180,000 M"
![](redwm9/bilder/F32_firma_zahlt.jpg)
- **Was der Spieler erlebt:** Auf "Lead an expedition" zahlt die Firma laut Zeile einen Minusbetrag, und der ist 21 mal so groß wie alle Kosten zusammen (8,549 M).
- **Nachstellen:** Firmenleiter mit der Fahrt zum Baintha Brakk, Planning, Fahrt öffnen, "Lead an expedition".
- **Erwartet:** was die Firma von den Kosten trägt, ohne Minus (so im Entwurf `lead_expedition.png`). **Bekommen:** das ganze Firmengeld mit Minus.
- **Ursache:** `Seiten/Karriere/LeitenSeite.cs:49` setzt vor jeden Geldgeber ein Minus und zeigt den ganzen zugesagten Betrag.
- **Wo noch:** jeder Geldgeber auf dieser Seite. **Vorschlag:** "Firma zahlt" höchstens mit den Kosten, ohne Minus, der Rest als eigene Zeile "Rest der Zusage".

### F33, Art 1 (leerer Zustand), Schwere C: Nach dem Tod ist "Planning" eine völlig leere Seite
![](redwm9/bilder/F33_planung_leer.jpg)
- **Was der Spieler erlebt:** Er klickt nach dem Tod links auf Planning und sieht nichts, kein Wort.
- **Nachstellen:** Spielstand, in dem die eigene Figur tot ist (hier von Hand eingetragen), laden, Planning. Skript `redwm9/proben/b32.py`.
- **Erwartet:** wie auf Home "The end" und der Satz dazu, oder den Knopf links nicht mehr anbieten. **Bekommen:** leere Seite.
- **Ursache:** `Seiten/Karriere/VorhabenSeite.cs:28` bricht ohne Ersatztext ab.
- **Wo noch:** nur Planning gesehen; 12 andere Seiten haben den Endetext. **Vorschlag:** denselben Endetext zeigen.

### F34, Art 9 (Einheitlich), Schwere C: Oben steht "Schneibstein, 1,770 m", auf der Karte "Schneibstein 2,276 m"
![](redwm9/bilder/F34_zwei_hoehen.jpg)
- **Was der Spieler erlebt:** Oben neben dem Bergnamen steht die Höhe, auf der er gerade ist. Es liest sich wie die Höhe des Bergs, und die ist auf demselben Bild eine andere.
- **Nachstellen:** New career, Start as a child, bis zur ersten Tour, Berg drehen. Skript `redwm9/proben/b34.py`.
- **Erwartet:** wie im Entwurf der Ort mit seiner Höhe ("Base camp, 4,550 m") oder ein Wort wie "now at". **Bekommen:** Bergname mit Standorthöhe.
- **Wo noch:** jede Tour (auch "Matterhorn, 3,257 m", der Berg hat 4,478 m). **Vorschlag:** "You are at 1,770 m".

### F35, Art 9, Schwere C: "the the Schneibstein"
![](redwm9/bilder/F35_the_the.jpg)
- **Was der Spieler erlebt:** In der ersten Kindheitstour steht "for the first time, the the Schneibstein".
- **Nachstellen:** New career, Start as a child, Go on, Go on. **Bekommen:** doppeltes "the" (1 von 1 Lauf, Heimat Berchtesgaden).
- **Ursache:** offen. Der Text (`texte/karriere_kindheit.en.json`, `t7_vor`) hat selbst kein "the", es kommt zweimal beim Einsetzen dazu.
- **Wo noch:** andere Kindheitstouren und andere Heimatorte nicht durchprobiert. **Vorschlag:** den Artikel nur an einer Stelle anhängen.

### F36, Art 16 (Rückfrage), Schwere B: "Really?" bleibt scharf, auch Tage später
- **Was der Spieler erlebt:** Man drückt auf "Quit" beim Beruf, der Knopf fragt "Really?". Man überlegt es sich anders, geht weg und lässt Zeit vergehen. Kommt man zurück, steht dort immer noch "Really?", und ein einziger Druck kündigt.
- **Nachstellen:** `redwm9/proben/p72.py` (`!karriere heim`): Quit einmal drücken, Welt, Zuhause, ein Tag weiter, Arbeit, noch einmal drücken. Danach "No job". Bild `redwm9/bilder/F36_wirklich_bleibt.jpg` (Trennen, nach dem Zurückkommen).
- **Erwartet:** Wer die Seite verlässt, hat Nein gesagt.
- **Bekommen:** Die Frage gilt weiter. Einen Knopf "Nein" gibt es bei diesen Fragen nicht.
- **Ursache:** `Seiten/Karriere/Lebensseite.cs:26 bis 29`: `_sicher` wird beim Verlassen der Seite nicht geleert.
- **Wo noch:** gesehen bei Kündigen, Trennen ("Break up") und "Part ways" beim Mentor. Aus dem Code dieselbe Art (nicht gedrückt): Berufswechsel, Wohnung und Auto kaufen oder verkaufen, Umziehen, ohne Genehmigung gehen, Expedition verkleinern. Das Absagen einer Fahrt merkt sich die Frage ebenso, hat aber einen Nein Knopf.
- **Vorschlag:** Die Frage beim Seitenwechsel und beim Zeitweiterlaufen vergessen.

### F37, Art 16 und 21, Schwere B: Krank geplante Fahrt verschwindet ohne ein Wort
- **Was der Spieler erlebt:** Die Figur hat Lungenentzündung bis 30. August. Sie plant trotzdem eine Fahrt aufs Matterhorn für morgen, "Plan this trip" ist nicht gesperrt. Am Abreisetag steht dort nur "This trip is over." Kein Grund, keine Post, kein Eintrag im Tagebuch.
- **Nachstellen:** `redwm9/proben/mk_krank.py` (aus `!karriere leben 1985`, Spieler krank gesetzt, also ein nachgebauter Stand), dann `p76.py`. Gegenprobe `p78.py`: gesund steht man am 2. Juni "At the Matterhorn". Bild `redwm9/bilder/F37_krank_fahrt_weg.jpg`.
- **Erwartet:** Der Knopf ist grau mit dem Grund, oder mindestens eine Meldung, dass die Fahrt ausfällt und warum.
- **Bekommen:** Vorher nur der Satz der Figur "You will not be fit by then." unter "What Toni thinks". Dann ist die Fahrt aus dem Stand gelöscht.
- **Ursache:** nicht gesucht (Prüfung beim Abreisen, `KannKlettern`).
- **Wo noch:** die laufende Woche zeigt währenddessen weiter "Training" und "Crag", "Climbing form" steht auf "As good as ever".
- **Vorschlag:** Vor dem Zusagen prüfen und den Knopf mit "Krank bis 30. August" sperren. Fällt später etwas aus, den Spieler mit Grund anhalten.

### F38, Art 16 und 18, Schwere B: Aus China darf man 1963 allein zum Matterhorn, die Freunde nicht
- **Was der Spieler erlebt:** Neue Figur aus China, 1963. Beim Matterhorn sagt jeder Freund "I am not allowed to go there." Man selbst plant trotzdem, reist 53 Tage, steht am 23. Juni am Berg und hat nichts bezahlt.
- **Nachstellen:** `redwm9/proben/p81.py` (neue Karriere als Erwachsener, Vorschlag Land China), dann `p83.py` (Matterhorn, "Plan this trip", weiterspielen). Bild `redwm9/bilder/F38_china_matterhorn.jpg`.
- **Erwartet:** Was für die anderen gilt, gilt auch für den Spieler: Knopf grau mit dem Grund.
- **Bekommen:** "Plan this trip" ist frei. Dazu widersprechen sich die Zeilen: "Permit, Not needed" mit Warndreieck, rechts "You will not get a permit, or not in time.", "Cost 0 M", "You have for it 0 M" bei 1,558 M auf dem Konto.
- **Ursache:** `Karriere/Planung/PlanungZiele.cs:164` (`Darf`) wird für Freunde und Rechnerkletterer gefragt, `Seiten/Karriere/PlanenSeite.cs:82` sperrt den Knopf nur, wenn man schon weg ist.
- **Wo noch:** aus dem Code auch für andere Länder mit Staatskader (nicht nachgespielt).
- **Vorschlag:** Beim Spieler dieselbe Prüfung, der Grund steht am Knopf.

### F39, Art 18, Schwere C: "Other work" ist eine leere Überschrift
- **Was der Spieler erlebt:** In derselben neuen Karriere steht unter "Work and money" die Überschrift "Other work" und darunter nichts.
- **Nachstellen:** `p81.py`, Zuhause, "Work and money". Bild `redwm9/bilder/F39_andere_arbeit_leer.jpg`.
- **Erwartet:** Der Grund ("Wer vom Staat bezahlt wird, sucht sich keine Arbeit aus") oder keine Überschrift.
- **Vorschlag:** einen Satz dazu.

### F40, Art 9, Schwere C: "Nächte unterwegs 3", daneben "7 Nächte bis oben"
- **Was der Spieler erlebt:** Am Fuß des Eiger steht im Kasten "Plan" "Nächte unterwegs 3", Essen 5 Tage. Nach "Losgehen" heißt es "Etwa 86 Stunden, 7 Nächte bis oben", kurz darauf "91 Stunden, 9 Nächte". Warum, steht nirgends.
- **Nachstellen:** `redwm9/proben/b35.py leben_2005 de` (1280, Fuß). Bild `redwm9/bilder/F40_naechte.jpg`.
- **Erwartet:** Eine Zahl, oder der Unterschied wird benannt ("geplant 3, bei diesem Wetter 7").
- **Ursache:** Der Plan zeigt die beim Packen gemerkten Nächte (`SpielwerteExpedition.cs:360`), die Auswahl rechnet neu.
- **Wo noch:** Höhe des Ausgangspunkts: Kopfzeile 7,382 Fuß, Kartenschild und Bericht 7,381 Fuß (gerundet auf zwei Arten).
- **Vorschlag:** Am Plan "Gepackt für 3 Nächte" schreiben und warnen, wenn die Schätzung mehr sagt.

### F41, Art 7 (Anzeige), Schwere C: Auf Deutsch ist der Kasten für die nächste Tour rechts abgeschnitten
- **Was der Spieler erlebt:** Auf "Ausrüstung" steht oben, was für die nächste Tour fehlt. Die dritte Spalte ist halb weg: "Eispickel, ange..." und bei "Steigklemmen" sieht man nicht, ob sie fehlen.
- **Nachstellen:** `!karriere leben 1985`, Deutsch, Ausrüstung. Bild `redwm9/bilder/F41_ausruestung_abgeschnitten.jpg`.
- **Erwartet:** Alle Teile sind zu sehen.
- **Bekommen:** Der Kasten lässt sich nur quer verschieben. Das Mausrad tut nichts. Ob unter Windows ein Rollbalken erscheint, konnte ich nicht prüfen. Die lange Liste darunter zeigt die Teile vollständig.
- **Ursache:** Die Spalten im Kasten (`.reihen`) werden mit den langen deutschen Wörtern 53 Punkte zu breit.
- **Wo noch:** Bei 30 Seiten in diesem Spielstand nur hier. Auf Englisch nicht.
- **Vorschlag:** Umbrechen statt quer verschieben.

### F42, Art 18 und 7, Schwere C: Der Pfeil "einen Monat zurück" ist hell, tut aber nichts
- **Was der Spieler erlebt:** Beim Planen kann man "Month" und "You leave on" zurückstellen. Am frühesten Punkt bleibt der Pfeil hell, und beim Drücken geschieht nichts.
- **Nachstellen:** `!karriere heim`, Planung, Matterhorn, bei "Month" mehrmals zurück. Bild `redwm9/bilder/F42_pfeil_ohne_wirkung.jpg` (`proben/b42.py`).
- **Erwartet:** Der Pfeil wird grau.
- **Bekommen:** Nichts passiert, ohne Grund.
- **Ursache:** `Seiten/Karriere/PlanenSeite.cs:72` und `:73` verwerfen ein Datum, das nicht nach heute liegt.
- **Wo noch:** beide Pfeile auf dieser Seite.
- **Vorschlag:** Pfeil grau, wenn es nicht früher geht.

### F43, Art 7 (Anzeige), Schwere C: Im Kreditfenster sind zwei Wörter fast unsichtbar
- **Was der Spieler erlebt:** "Pay back in" und "Amount" stehen blassgrau auf hellem Papier. Man kann sie kaum lesen.
- **Nachstellen:** Arbeit und Geld, "Ask the bank". Bild `redwm9/bilder/F43_kredit_blass.jpg`.
- **Erwartet:** Dunkle Schrift wie bei "Each month" darunter.
- **Bekommen:** Kontrast etwa 1,5 und 1,1 zu 1, bei den anderen Zeilen 5,6 zu 1.
- **Ursache:** Die beiden Zeilen (`.wahlreihe`, `.zeile`) behalten die Farben für dunklen Hintergrund.
- **Wo noch:** in den anderen fotografierten Fenstern nicht gesehen.
- **Vorschlag:** Auf Papier dieselbe dunkle Farbe.

## Kleines ohne Nummer

- Beim Nachlesen eines Berichts stehen Klammern in Klammern: "(Go along with the others (Sleep up here))".
- Bei einer Wochenendtour zu zweit stehen links "Die Tour" und "Expedition" nebeneinander für dasselbe.

## Abweichungen von den Entwürfen (25 Seiten nebeneinander verglichen)
Das sind fehlende Teile, keine eigenen Fehler. Nur zur Kenntnis:
- Oben fehlt das Wetter. Zurück heißt überall "Back" statt des Namens der Seite davor.
- Home: kein Feld Post und keine Termine unter der Woche.
- Work and money: kein "Left each month" unter dem Konto, kein "The last two years", Kredit nur als Knopf statt mit Betrag und Laufzeit.
- Mail: rechts bleibt leer, bis man einen Brief anklickt. Es gibt keinen Reiter "Rumours".
- World: unter der Karte fehlt der Satz, dass die Zahl die Berge zählt.
- Berg: kein Bild in 3D direkt auf der Seite (nur über "Routes in 3D"), keine Tafel "Nobody has done this yet".
- Hall of Fame: Die Jahre unter "What will be remembered" stehen durcheinander (1953, 1952, 1950, 1951, 1939). Vorschlag: nach Jahr ordnen.

## Fünf Aufgaben für jemanden, der das Spiel nicht kennt

Ausgang war "Home" in einer neuen Karriere. Ehrlich dazu, ich hatte das Spiel da schon gesehen, ein echter Neuling war ich nicht.

| Aufgabe | Klicks | Wo man hängt |
|---|---|---|
| Wann ist meine nächste Tour? | 0 | nirgends, steht auf "Home" unter "Your next trip", sobald eine geplant ist |
| Eine Tour zum Eiger planen | 4 und Tippen | nirgends, die Suche findet den Berg |
| Wie viel Geld habe ich, wohin ging es? | 1 | nirgends ("Work and money") |
| Was habe ich an Ausrüstung? | 1 | nirgends ("Gear") |
| Einen Freund mitnehmen | 1 weiterer | nirgends ("Take along") |

## Die acht Listen im Einzelnen

Werkzeuge in `redwm9/`, erzeugt aus dem laufenden Programm. Ein Lauf im Browser ohne Grafikkarte, Windows selbst war nicht dabei.

**1 Seiten und Zustände.** 31 Seiten aus dem Skript (`seiten.py`) und 17 weitere Fenster (Startmenü, Karrierewahl, vier Erstellseiten, Kindheit, Fragefenster, Packliste, Expedition, Morgenplan, Klettern, Frage am Berg, Bericht, Nachlesen, Karriereende, 3D). Die 31 Hauptseiten liegen in Deutsch und Englisch in allen sieben Größen vor (434 von 434), angesehen als Übersichtsbögen, Überlauf zusätzlich automatisch geprüft. Zustände: leer, normal, zwölf Leute, lange Namen, hohe Zahlen, Schulden, tot, krank, allein, Beginn und Ende von Tour und Karriere. 336 Paare aus Seite und Zustand haben ein Bild, die übrigen sind in dem Zustand nicht erreichbar oder nicht gelaufen. Offen: die 17 weiteren Fenster nur in höchstens drei Größen. Grund: Jedes muss erst erspielt werden.

**2 Knöpfe.** Seiten aus drei Spielständen: 871 Knöpfe, 550 gedrückt, 38 grau, 280 sind die immer gleichen Knöpfe der Seitenleiste und Kopfzeile, 3 (Beenden, Spielstandordner) eigens. Keine Fehlermeldung im Hintergrund. Verkaufspreise stimmen mit dem Konto überein. Erstellseiten: rund 170 Drücke, ohne Fund. Doppeldruck 8 Fälle (in Ordnung), Drücken während das Spiel rechnet 6 Fälle (F26). Offen: Die Knöpfe am Berg, im Morgenplan und jede einzelne Antwort der Fragefenster sind nur beim Durchspielen gedrückt und nicht gezählt. Grund: Jede Lage entsteht nur durch Spielen, und die 3D Ansicht bricht bei mir nach etwa 60 Schritten wegen Speicher ab.

**3 Ansehen ändert nichts.** 38 Seitenaufrufe aus drei Spielständen über alle 31 Seiten: Spielstand gleich. 30 Fenster mit Kreuz geschlossen: 27 gleich, 3 waren echte Handlungen. "No", "Keep it", "Back" und die 3D Ansicht: gleich.

**4 Dieselbe Zahl überall.** Höhe, Dauer, Nächte, Essen, Geld, Lager, Alter über Home, Planung, Fahrt, Leiten, Genehmigung, Reise und Expedition verglichen. Teilbeträge einer Expedition ergeben die Summe (Rundung bis 3 M). Lager 2 in Zeichnung und Plan. Funde F1, F29, F30, F32, F34, F40. Offen: die Zahlen in den Kreisen auf der Weltkarte habe ich nicht gegen die Daten gezählt.

**5 Was nicht geht.** 38 graue Knöpfe: 24 Zeitknöpfe ohne Grund (F16), 13 mit Grund, 1 selbsterklärend ("Previous 100"). Prüfung vor der Zusage: F37, F38.

**6 Wege.** 27 von 27 Seiten haben einen Weg zurück, die vier anderen haben Kreuz oder Seitenleiste. Laden aus 25 von 25 Seiten führt auf "Trip" oder "Home". Offene Frage steht nach dem Laden wieder da (40 von 40).

**7 Meldungen und Fragen.** Fragefenster: 39 Arten am Bildschirm, groß Englisch und klein Deutsch, nichts läuft über. Nicht ausgelöst: zwölf rund um große Expeditionen (anschreiben, Auftrag, Beben, erzählen, Firma, Gast, Gegenangebot, Hochträger, niemand mehr da, Material, Strafe, Westen), Buchverlag, neue Route, drei zur Planung, zwei zum Ruhm. Grund: Sie kamen in keinem der automatisch gespielten Leben vor, und von Hand eingesetzt wären die Sätze nicht echt. Die Meldungen unter "What happened", in Post und Tagebuch habe ich nur angesehen, wo sie auftraten, und nicht gezählt.

**8 Einheitlich.** 25 Seiten neben ihrem Entwurf, Abweichungen oben. "expedition_tomorrow" hat keine Seite im Spiel.

## Antwort je Fehlerart

| Art | Worum es geht | Ergebnis |
|---|---|---|
| 7 | Man sieht etwas nicht | F2, F6, F10, F13, F20, F22, F24, F27, F28, F41, F43 |
| 8 | Kosten werden vorher nicht richtig genannt | F8. Sonst nennen Verkaufen und Kaufen den Betrag vorher |
| 9 | Falsche oder widersprüchliche Zahl | F1, F4, F5, F7, F8, F9, F14, F15, F19, F21, F28, F29, F30, F32, F34, F35, F40 |
| 16 | Keine Prüfung vor der Zusage | F18, F25, F36, F37, F38 |
| 17 | Falsche Reihenfolge | kein Fund: Karten auf "Home" nach Frist, Rückblick nach Datum |
| 18 | Grund fehlt | F3, F16, F38, F39, F42 |
| 20 | Falsche Richtung | kein Fund: Pfeile bei Betrag, Monat, Abreise, Tagen, Stil, Gebiet, Route, Sprache, Einheiten, Ruhetagen und "When" |
| 21 | Meldung sagt nicht genug oder fehlt | F12, F17, F23, F37 |

## Nur unter Windows zu sehen

Fenster und Vollbild, Vergrößerung 125 und 150 % (hier nur als gleiche Bildgröße nachgestellt), Knopf "Open the folder with saved games", Rollbalken (F41), Tempo und Bild der 3D Ansicht mit Grafikkarte.

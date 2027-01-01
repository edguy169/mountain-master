# Auftrag WM-SEITEN, die Oberfläche des World Mode (01.01.2027)

Punkte WM7.1, WM7.2 und WM7.6 im Codingplan World Mode. Der Kern ist gebaut, es fehlt alles, was der Spieler sieht und anklickt.

## Für alle Teile

1. **Erst lesen:** `REGELN.md`, `konzept/Codingplan_World_Mode_v16.md` (Schritt 8), P304 und P303 im Konzept, `oberflaeche/LIESMICH.md`, in `spiel/WM_ANFRAGEN.md` alle offenen Zeilen an „8 Seiten“, in `spiel/MERKLISTE_NAECHSTE_VERSION.md` die Punkte 54 bis 57.
2. **Aussehen:** wie die Entwürfe in `oberflaeche/` und die fertigen Seiten des Prototyps. Dieselben Bausteine nehmen (`kern/Seiten`, `SeitenHilfe`, `stil.css`), nichts doppelt bauen.
3. **3D Bild statt Zeichnung** (Punkt 55): Zuhause, Planung und Berg zeigen ein aufgeklebtes Foto aus der 3D Ansicht mit der Route.
4. **Hintergrund der Porträts zeigt den Zustand** (Punkt 56): Grün, Gelb, Rot, Grau nach der Tabelle, überall, auch in der einzelnen Tour. Die Farbe kommt aus einer einzigen Stelle im Kern. Das baut Teil D, die anderen benutzen es.
5. **Keine Unterzeile, die nichts sagt.** Nichts wiederholen, was schon dasteht.
6. **Nie Zahlen für Vertrauen, Sympathie und das Können anderer,** nur was die Figur weiß (P176).
7. **Die Seite rechnet nichts selbst.** Jede Zahl kommt aus dem Kern. Fehlt dort etwas, in `WM_ANFRAGEN.md` eintragen und mit einem schlichten Platzhalter weiterbauen.
8. **Ansehen ändert nichts.** Jede Seite öffnen und wieder verlassen lässt den Spielstand gleich. Dafür eine feste Prüfung.
9. **Was nicht geht, sagt warum,** und zwar vor dem Drücken.
10. **Arbeitstexte** sind schlicht und englisch, die fertigen Texte kommen später.
11. Erledigte Anfragen im selben Schritt als erledigt eintragen.
12. Der World Mode bleibt im Menü gesperrt, bis der Betreuer ihn freigibt. Zum Probieren gibt es einen Startweg nur für die Prüfungen.
13. Jeder baut in eigenen Dateien unter `spiel/kern/Seiten/Karriere/`. Gemeinsame Dateien (`Seitenliste.cs`, `stil.css`, Übersetzungen) nur klein und oft hochladen.

## Teil A, Entwürfe der fehlenden Seiten (S6, zuerst)

Gezeichnete Bilder in `oberflaeche/`, 1600 mal 900, im selben Aussehen wie die vorhandenen, mit echten Beispielen aus einer Karriere. Noch nichts davon bauen, der Auftraggeber sieht sie zuerst an.

| Nr. | Seite | Was drauf ist |
|---|---|---|
| 1 | Ausrüstung | Drei Reiter Zuhause, Eingelagert, Dabei, genau nach Punkt 57 der Merkliste |
| 2 | Wochenplan | Training, Arbeit, Familie, Freunde, Klettergarten |
| 3 | Arbeit und Geld | Konto, Beruf, Urlaub, Kredit mit dem Knopf „Bank fragen“, Sponsor, Anfragen 42 und 78 |
| 4 | Wohnung und Umzug | Wohnung, Ort, Kosten, was näher oder ferner rückt |
| 5 | Partner und Familie | In Worten, nie in Zahlen, Anfrage 56 |
| 6 | Post | Briefe und Anfragen, Anfrage 45 |
| 7 | Kalender | Alle Fristen und Fahrten eines Jahres |
| 8 | Zeitung | Aufmacher, Schlagzeilen, alte Ausgaben, Anfrage 45 |
| 9 | Genehmigungen | Was nötig ist, Kosten, Fristen, freie Plätze, ohne gehen mit der echten Gefahr |
| 10 | Große Expedition leiten | Leute, Geld, Genehmigung, Material, Anreise, was noch fehlt und bis wann |
| 11 | Verein und eigene Stiftung | Anfrage 86 |
| 12 | Hall of Fame | Anfrage 44 |
| 13 | Mentor und Schützling | Wer wen lehrt und was |

Je Bild höchstens eine Zeile dazu, was offen ist. Übersichtsbild mit allen 13 in `oberflaeche/wm_uebersicht.png`.

## Teil B, der Tag und die Reise (WM-ZEIT)

Nach den vorhandenen Entwürfen `home`, `question`, `planning`, `trip`, `expedition_*`.

1. **Zuhause** mit Weiter in der Zeit (ein Tag, eine Woche, bis etwas geschieht) und der Seite für Fragen.
2. **Planung:** Lebenstraum, Ziele, Jahresplan, Merkliste, Tour planen mit Auskunft (Anfrage 64), neue Route malen.
3. **Reise planen** und unterwegs, auch zum nächsten Berg weiterziehen.
4. **Zum Berg und zurück** (Anfragen 1, 19, 36, 76, 77, 79): betreten, Tage am Berg, Ende, mit eigener Ausrüstung und eigenem Team. Über dieselben Seiten wie die einzelne Tour, kein zweiter Weg.
5. **Führungen** selbst spielen oder überspringen (WM7.6, Anfragen 42 und 85).

## Teil C, die Leute (WM-LEUTE)

Nach den Entwürfen `climbers_you`, `climbers_other`, `climber_*`, `your_history`, `all_climbers`, `new_climber`.

1. **Kletterer:** du selbst, andere, Tote, Profil und Geschichte.
2. **Alle Kletterer** mit Suchen und Sortieren.
3. **Beziehungen** im Profil, in Worten (Anfrage 56).
4. **Eigene Geschichte und Tagebuch.**
5. **Karriereende, Rückblick und Weiterspielen** mit neuer Figur oder Kind (Anfrage 46), dazu „What happened after“ erst nach dem Beenden (Anfrage 98).
6. **Neue Karriere** mit dem Übergang aus der Kindheit (Anfrage 28).

## Teil D, die Welt (S6, nach Teil A)

1. **Welt** und **Berg mit Geschichte** (Anfrage 44), mit dem 3D Foto.
2. **Porträtfarben** überall (Punkt 56), auch in der einzelnen Tour.
3. **Spielstände** der Karrieren im Menü (Anfrage 7).
4. Danach die Seiten aus Teil A, sobald der Auftraggeber die Entwürfe gesehen hat.

## Fertig heißt

Jede Seite über die echten Knöpfe bedient, in 1280 mal 720 und 1920 mal 1080, in beiden Sprachen nichts abgeschnitten, Bilder in `spiel/fotos/wm/`, Bericht `spiel/BERICHT_WM_SEITEN_<Teil>.md` mit je einem Bild pro Seite.

## Entschieden zu den Entwürfen von Teil A (Auftraggeber, 01.01.2027)

1. **Keine eigene Stiftung.** Vereine und Stiftungen, die man um Geld bittet, bleiben.
2. **Post** zeigt nur Einladungen, Antworten und Angebote. Todesnachrichten, Glückwünsche und Ähnliches kommen ins Tagebuch, eine Todesnachricht hält das Spiel zusätzlich an.
3. **Schrift der Zeitung** wie im alten Entwurf.
4. **Briefe** in der Ichform des Absenders, die Sätze schreibt später TEXTE.
5. **Bücher und Filme** sind keine eigene Seite. Auf „Arbeit und Geld“ steht ein Kasten mit dem laufenden Vertrag oder Angebot, ein Klick öffnet ein Blatt über der Seite (Anfrage 47). Geschrieben wird im Wochenplan.

Noch zu ändern (Betreuer): beim Einlagern auch einzelne eigene Teile zeigen (Merkliste 58), Sperre ohne Genehmigung aus dem Kern nehmen statt fest 5 Jahre, frühere Tote in der Hall of Fame mit Gesicht.
6. **Kredit** schrumpft auf eine Zeile mit Knopf, der ein Blatt über der Seite öffnet. Dadurch ist Platz für den Kasten Bücher und Filme.

**Freigegeben zum Bauen (Auftraggeber, 01.01.2027, 11:36 Uhr): Teil D samt allen Seiten aus Teil A, Chat S6.** Reihenfolge: Porträtfarben, dann die Seiten aus Teil A, dann Welt und Berg, dann Spielstände.

## Teil C geprüft und angenommen (Betreuer, 01.01.2027, 13:30 Uhr), Nacharbeit für WM-LEUTE

Entschieden: (1) Der Bericht eigener Touren wird aufgehoben und lässt sich nachlesen. (2) Farbe hinter dem Gesicht nur bei Leuten, die man kennt, nach dem letzten bekannten Stand, sonst normale Farbe (Merkliste 56). (4) **Startgeld ist nicht wählbar** (Auftraggeber, 13:54 Uhr, ändert P160 und P186): Es wird gewürfelt wie bei allen anderen, nach Beruf und Alter (P158, `Geldregeln.Erspartes`, `SparfaktorAlter`), auch beim Anfang aus der Kindheit und als eigenes Kind. Die Zeile „Money to start with“ fällt weg oder zeigt nur das Ergebnis.

1. **Keine Erklärung neben einem Knopf** (Konzept: höchstens eine Zahl, eine Frist oder eine Warnung). „You get the answer right away“, „It can take a while“, „Her pay comes in again“, „You hear what they know about it“ und Ähnliches weg. Der Grund, warum etwas nicht geht, bleibt.
2. **Einladen aus dem Profil** öffnet die Planung, der Gefragte ist schon im Team. Kein Vormerken.
3. **Nur zeigen, was gerade geht:** „The mother works again“ und „The father stays home“ nicht beide zugleich, Namen statt Mutter und Vater.
4. „wrote to you“ nur, solange der Brief ungelesen ist, sonst steht es bei fast jedem.
5. „You died on Eiger“: Artikel, wo der Berg einen hat.
6. Freunde im Wochenplan und die Warnung der Familie beim Planen (Anfrage 56, Punkte 4 und 7), zusammen mit S6 und WM-ZEIT.
7. Ein echter Tod am Berg im Fenster durchgespielt, bis zu What happened after.
8. `KindheitSeitenTests.Dasselbe_Gesicht` an die Porträtfarben anpassen (falls S6 es noch nicht getan hat).
9. **„Start at 18“ raus** (Auftraggeber, 13:55 Uhr). Nach P186 gibt es nur zwei Anfänge: als Kind oder als Erwachsener von 18 bis 23. Die schnell durchgerechnete Kindheit kam mit WM-KIND dazu und stand nie im Konzept. Der Weg darf für die Prüfungen im Programm bleiben, der Spieler sieht ihn nicht. Die Seite zeigt zwei Karten statt drei.
10. **Erbe** (Auftraggeber, 13:56 Uhr, neu, steht noch nicht im Konzept). Stirbt ein Kletterer, gilt für alle gleich:
    - Vom Geld werden zuerst die Schulden bezahlt. Reicht es nicht, erbt niemand etwas, auch keine Schulden.
    - Den Rest bekommt zur Hälfte der Partner, zur Hälfte zu gleichen Teilen die Kinder. Gibt es nur das eine oder das andere, bekommt der alles. Gibt es niemanden, verfällt es wie heute.
    - Ein eigenes Haus oder eine eigene Wohnung geht an den Partner, sonst an die Kinder.
    - Die Ausrüstung von zuhause bekommt das Kind, das klettert, mit ihrem Verschleiß. Was am Berg war, ist weg.
    - Kinder unter 18 bekommen ihr Geld am 18. Geburtstag.
    - Wer als eigenes Kind weiterspielt, hat sein Erspartes nach Beruf und Alter und dazu das Erbe. Lebt der Elternteil noch, kommt es erst, wenn er stirbt.
    - Erbt der Spieler, sagt es ihm das Spiel (Tagebuch und Meldung).

## Teil D geprüft und angenommen (Betreuer, 01.01.2027, 16:20 Uhr)

Fragen 1, 2, 3, 4, 6 wie vorgeschlagen, 5 (Amt im Verein abgeben) kommt in den Auftrag zum Beheben. Nacharbeit, klein:

1. Zuhause und „Lead an expedition“: unten abgeschnittene Zeilen („Left over each month“, „Permit“).
2. Zeitung: Überschrift „A first on Mont Blanc“, darunter eine Rekordzeit. Und zu viele Meldungen von kleinen Klettergärten (Stuhlfels neunmal in einem Monat), das drängt die großen Berge weg.
3. Köpfe von Partnerinnen: Frauen bekommen keinen Männerhut.
4. Berg: Die Heckmair Route am Eiger steht bei der Beispielfigur auf „easy for you“. Nachsehen, ob die Auskunft stimmt.
5. Der Monat in einer Einladung wechselt mit der Sprache.
Keine Einladung in 90 Tagen trotz fünf Freunden: gehört zu Nr 15 in `BERICHT_REDWM.md`.

## Nacharbeit WM-LEUTE geprüft und angenommen (Betreuer, 01.01.2027, 16:45 Uhr)

Entschieden zum Erbe: (1) Der Kredit auf dem Haus geht mit dem Haus an den Erben, nur die anderen Schulden werden vorher bezahlt. (2) Ein Haus und mehrere Kinder: verkaufen und teilen, wie gebaut. (3) Partner ist nur, wer verheiratet ist oder zusammen wohnt. (4) Auto, Bücher und Bilder wie gebaut. Punkt 1 und 3 baut WM-LEUTE mit dem nächsten Auftrag um.

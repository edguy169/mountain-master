# Bericht RED4-K, Konzept gegen Code bei Beziehungen, Ruhm und Planung

Stand geprüft `e99533fd`, Konzept v452. Am Spiel wurde nichts geändert. Die 338 Regeln stehen in `spiel/RED_K_LISTE_WM.md` ab K332.

## Anzahl

23 Funde. Schwere A 1, Schwere B 13, Schwere C 9.

Von 338 Regeln stimmen 223 (davon 74 nachgerechnet, die übrigen im Code gelesen), 11 sind falsch, 24 halb, 2 fehlen, 5 sind vergessen, 8 kommen noch, 65 sind nicht geprüft. Die nicht geprüften sind vor allem Regeln am Berg, Regeln von Geld, Karten und Teile der Wertrechnung. Widersprüche im Konzept habe ich keine gefunden.

## Vergessen (steht in keinem Paket)

| Fund | Regel |
|---|---|
| F12 | P234, Verhandeln und zusagen |
| F13 | P297, Verschlossene brauchen doppelt so viele Abende |

## Wie gerechnet wurde

Eigene Programme außerhalb des Projekts gegen den Kern, .NET 10. Drei Welten mit je 1.000 Leuten und eigener Figur von 1963 bis 1985, Saat 1, 2 und 3. Gezählt wurde in einer Wegwerfkopie mit zusätzlichen Zählern. Wenn die eigene Figur noch nichts gefragt wird (Seiten fehlen), antwortet das Spiel mit dem Vorschlag.

## Funde

### A

**F1. Weiterspielen stürzt ab.**

- Regel P22, P199. Nach Tod oder Aufhören geht es in derselben Welt weiter.
- Stelle `kern/Karriere/Geld/Geldstand.cs` Zeile 89 schreibt einen Wert als große Zahl, Zeile 115 liest ihn als kleine. `Ruhm/RuhmRueckblick.cs` Zeile 89 bis 91 übergibt den Stand direkt, ohne Umweg über die Datei.
- Nachstellen `Weltprobe.Neu(300, 1, mitSpieler: true)`, bis 1966, Figur sterben lassen, `Weiterspielen.MitNeuem`. Ergebnis `SpielstandException`, „Int64 cannot be converted to Int32“. Ebenso mit Saat 4 nach `HoereAuf()`. Der Auslöser ist der Nebenjob irgendeines Kletterers, in einer vollen Welt gibt es den fast immer. Normales Speichern und Laden ist nicht betroffen.
- Vorschlag Den Nebenjob als kleine Zahl schreiben und eine Prüfung mit einer großen Welt ergänzen.

### B

**F2. Nach dem Tod lernt die neue Figur von selbst niemanden mehr kennen.**

- Regel P87, P198.
- Stelle `Beziehungen/NachDerTour.cs` Zeile 193. Der tägliche Anstoß merkt sich nur den nächsten Tag, wenn die Figur lebt. Stirbt sie, reißt die Kette ab und wird beim Weiterspielen nicht neu gestartet.
- Nachstellen Wie F1, aber den Stand vor dem Laden einmal als Text umwandeln. Danach ist der Termin `beziehungen/tag` weg. Keine Frage nach dem Partner, keine Zufallsbegegnung, kein Klettergarten.
- Vorschlag Den Anstoß beim Übernehmen neu setzen.

**F3. Die neue Figur erbt ein fremdes Leben.**

- Regel P198 (bei der eigenen Figur steht nichts fest), P22.
- Stelle `Beziehungen/Familie.cs` Zeile 69. Beim Anlegen ist noch die alte Figur der Spieler, also bekommt die neue einen ausgewürfelten Lebenslauf. Tagebuch und Partnerstand des Vorgängers bleiben stehen.
- Nachstellen Wie F2. Saat 2, ein Jahr nach dem Weiterspielen ist die neue Figur ungefragt „Zusammen“ mit einem Unbekannten. Bei Saat 1 hat sie direkt nach dem Start 9 Tagebuchzeilen des Vorgängers. Mit dem eigenen Kind gilt derselbe Weg (nur gelesen).
- Vorschlag Beim Übernehmen den Lebenslauf, das Tagebuch und den Partnerstand zurücksetzen.

**F4. Lügen und verheimlichte Pläne gibt es bei den anderen praktisch nicht.**

- Regel P240 (andere haben dieselben Lagen und dieselbe Auswahl), 66 % verheimlichen bei großen Projekten.
- Stelle `Beziehungen/Tricks.cs` Zeile 135, `FragtNachPlan` wird nirgends aufgerufen. Auch `ErzaehltUeber` ruft niemand auf.
- Nachstellen Welt 1 und 3, in 23 Jahren 0 aufgeflogene Lügen und 0 gemerkte Geheimnisse. Welt 2 hat 59. Kein anderer verheimlicht je einen Plan.
- Vorschlag Andere fragen sich beim Planen gegenseitig nach dem Plan, mit denselben Regeln.

**F5. Kleine Ziele, die nie klappen, bleiben für immer.**

- Regel P216 (173 Ziele, jedes hat ein „geschafft“).
- Stelle `Planung/PlanungZiele.cs` Zeile 105, für „retten“ (157) und „zu Ende bringen“ (152) gibt es keinen Auslöser. Zeile 167, die Ziele 112, 113 (Rivale) und 128 (Schüler) sind fest ausgeschlossen. Zeile 238, ein neues kleines Ziel kommt erst, wenn eines der zwei Plätze frei wird.
- Nachstellen In drei Welten nie erfüllt, unter anderem 157 (203 Mal gesetzt), 152 (90), 070 und 071 Winter (313 und 309, niemand plant eine Wintertour für ein kleines Ziel), 055 (899). Welt mit 500 Leuten 1976, bei 229 von 585 sind beide Plätze seit über 8 Jahren belegt.
- Vorschlag Fehlende Auslöser bauen, Winterziele im Winter planen, ein kleines Ziel nach einigen Jahren ersetzen.

**F6. Touren sind fast nie schwerer als das eigene Können.**

- Regel P217. Gesucht wird, was so schwer ist wie das Können oder etwas schwerer. Zwei Punkte leichter bringt fast nichts.
- Stelle `Planung/PlanungSaison.cs` Zeile 202 und `daten/planung.json` `passt_nach_luft`. Normale Touren und Projekte verwerfen alles über dem Können, ein bis zwei Punkte leichter zählt am meisten.
- Nachstellen 600 Leute, 1963 bis 1967, 5.897 geplante Fahrten mit Route, gemessen am Leiter. Schwerer 0,4 %, gleich schwer 22 %, ein Punkt leichter 43 %, zwei 31 %, drei und mehr 4 %.
- Vorschlag Etwas Schwereres zulassen und am höchsten gewichten, die Gefahr begrenzt es ohnehin.

**F7. Die Planung reicht keine drei Jahre voraus.**

- Regel P217, großes Projekt 3 Jahre, Lebenstraum offen.
- Stelle `Planung/PlanungSaison.cs` Zeile 93. Nach 8 geprüften Terminen ist Schluss, auch wenn nur das Geld noch fehlt.
- Nachstellen Letzter geprüfter Termin am Everest nach 1,2 Jahren, Nanga Parbat 1,3, Eiger 0,6, K2 2,3. Wer länger sparen muss, plant das Ziel nie. In den Welten liegen nur 0,5 % der großen Pläne mehr als zwei Jahre voraus.
- Vorschlag Termine, die nur am Geld scheitern, nicht mitzählen.

**F8. „Besseres Angebot“ und Abspringen kommen nie vor.**

- Regel P227, P84.
- Stelle `Planung/PlanungMitkommen.cs` Zeile 32 und 38. Der Weg wird nur über `Frage` erreicht, und Leiter fragen Leute mit anderen Plänen gar nicht erst. Die eigene Figur bekommt bei Überschneidung nie die Frage, sie sagt still Nein (nur gelesen).
- Nachstellen Drei Welten, 23 Jahre, 0 Mal gefragt, 0 Mal gewechselt, 0 Mal Wort durch Abspringen gebrochen.
- Vorschlag Bei großen Zielen auch Belegte fragen, die eigene Figur immer.

**F9. Überschreitungen und Direttissima kommen nie vor.**

- Regel P316, P193. Der Themenbericht sagt „fern nur einzelne Berge“.
- Stelle `Ruhm/RuhmWertung.cs` Zeile 135, ferne Touren haben immer nur einen Gipfel und nie den Rekord Direttissima.
- Nachstellen Drei Welten, 23 Jahre, je 0.
- Vorschlag Ferne Touren beides werten lassen.

**F10. Die Chronik merkt sich nicht alles, was die Seite zeigen soll.**

- Regel P32. Rolle, Bohrhaken, Überschreitung und Rettung gehören in jeden Eintrag.
- Stelle `Ruhm/RuhmChronik.cs` Zeile 80 und `Anschluss/IRuhm.cs` Zeile 30. Gespeichert wird nur der Leiter, nicht Gipfelteam oder Hochträger.
- Nachstellen Die Felder von `Toureintrag` ansehen.
- Vorschlag Felder ergänzen, bevor die Seite gebaut wird, nachträglich sind alte Einträge leer.

**F11. Auch Weltstars erreichen niemanden im Ausland.**

- Regel P84, ab Ansehen 1.000 im Ausland alle unter 3.000, ab 3.000 alle.
- Stelle `Planung/PlanungMitkommen.cs` Zeile 51. Fremde werden nur aus dem eigenen Land gezogen.
- Nachstellen Stärkste Figur 1964 mit Gehör 22.207, in 300 Versuchen kein Unbekannter aus dem Ausland.
- Vorschlag Die Tabelle aus dem Konzept verwenden, wie es beim Mentor schon gemacht ist.

**F12. Vergessen, Verhandeln und zusagen (P234).**

- Angebot und Gegenangebot, Pokern ums Geld, versprochene Aufgabe und Höhe fehlen in der Karriere. P234 steht in keinem Paket. Am Berg gibt es nur den Bruch eines Gipfelversprechens, das in der Karriere niemand geben kann.
- Stelle `Planung/PlanungMitkommen.cs`, es gibt nur Ja oder Nein. `daten/mitkommen.json` `gegenangebote_je_seite` wird nicht gelesen.
- Vorschlag In WM4.1 aufnehmen.

**F13. Vergessen, Verschlossene (P297).**

- Sie sollen doppelt so viele Abende brauchen, bis die Sympathie steigt.
- Stelle `daten/eigenschaften_wirkung.json` `abende_bis_sympathie_mal` wird nirgends gelesen. `Beziehungen/NachDerTour.cs`, `Abends`.
- Vorschlag Dort den Faktor einrechnen und P297 einem Paket geben.

**F14. Jede noch so kleine Tour zählt beim Tricksen als großes Projekt.**

- Regel P240, 12 Punkte Versuchung nur für ein großes Projekt.
- Stelle `Beziehungen/Tricks.cs` Zeile 60, „groß“ steht fest auf ja.
- Nachstellen Plan verheimlichen ohne Lebenstraum, im Spiel 51 %, ohne die 12 Punkte 11,5 %.
- Vorschlag Die echte Größe des Ziels übergeben.

### C

**F15. Nach einer Geburt darf der Traum gefährlich bleiben.** P269 verlangt einen ungefährlicheren oder Halbrente. `Planung/PlanungZiele.cs`, der neue Traum wird nicht nach Gefahr gefiltert. Welt 1976, 4 von 120 Eltern haben einen Traum über ihrer eigenen Grenze. Vorschlag nach der Gefahr filtern.

**F16. Der Partner fragt nie, ob man zusammenzieht.** `Beziehungen/Privatleben.cs` Zeile 258 schreibt nur eine Tagebuchzeile. Der Themenbericht sagt „bei Lust fragt er selbst“. Vorschlag eine Frage stellen wie beim Heiraten.

**F17. Immer bis zu drei Kinder.** `Beziehungen/Privatleben.cs` Zeile 417. Ab 12 Jahren sind laut P200 nur zwei je Erwachsenem erlaubt. Vorschlag nach dem Alter begrenzen.

**F18. Zwei Feinheiten beim Fragen fehlen.** P84, über einen Bekannten dauert die Antwort doppelt so lange. Die Stelle mit den Fragbaren sortiert außerdem nicht nach passenden Charakteren (P204). Beides nur gelesen. Vorschlag ergänzen.

**F19. Nach der Tour wird nur der Leiter gefragt, wie es weitergeht.** P226, `Planung/PlanungRoute.cs` Zeile 167. Wer nur mitgeht, bekommt die Frage nie. Nur gelesen.

**F20. Wahrheit erkennen etwas zu schwach.** P130, mit Einschätzung 5 sollen es 67 % sein und mit 8 89 %, es sind 65 und 87 %. `Beziehungen/Tricks.cs` Zeile 226. Vorschlag die Tabelle aus `daten/wissen_lernen.json` nehmen.

**F21. Altersrekorde fehlen.** P32, `Chronikart` kennt keine. Vorschlag ergänzen oder aus dem Konzept streichen.

**F22. Halbrente, auch wenn sonst niemand die Familie ernährt.** P270 sagt, bis dahin ist er nur ruhiger. `Ruhm/RuhmKarriere.cs` Zeile 44 schaltet sofort um. Nur gelesen. Vorschlag erst den Beruf prüfen.

**F23. Eine Rettung allein kommt nicht in die Zeitung.** P194, `Ruhm/RuhmNews.cs`, gemeldet wird nur, wenn jemand stirbt oder schwer verletzt ist. Nur gelesen.

## Drei Welten, kommt alles vor?

| Was | Welt 1 | Welt 2 | Welt 3 | Urteil |
|---|---|---|---|---|
| Neue Rivalen | 3 | 3 | 8 | sehr selten, bekannt (Frage 13, Anfrage 57) |
| Versöhnungen | 164 | 205 | 212 | kommt vor |
| Neue Mentorpaare | 293 | 276 | 350 | mehr als gedacht, bekannt (Frage 8) |
| Aufgeflogene Lügen | 0 | 59 | 0 | F4 |
| Trennungen | 118 | 127 | 119 | kommt vor |
| Träume erfüllt | 380 | 369 | 442 | kommt vor |
| Träume aufgegeben | 260 | 263 | 264 | kommt vor |
| Weitergezogen (Fahrten) | 5.976 | 5.956 | 6.263 | rund jede achte Fahrt, keine Vorgabe |
| Besseres Angebot | 0 | 0 | 0 | F8 |
| Erkundungen geplant | 75 | 60 | 84 | kommt vor |
| Halbrente | 474 | 513 | 508 | früh, bekannt (EICHEN) |
| Comeback | 8 | 9 | 20 | selten, passt |
| Hall of Fame | 176 | 170 | 205 | viele, bekannt (Frage 17) |
| Preise | 238 | 258 | 259 | kommt vor |
| Bücher | 1.434 | 1.429 | 1.590 | rund 65 im Jahr, wie im Themenbericht |
| Filme | 43 | 3 | 30 | kommt vor, stark schwankend |
| Überschreitungen | 0 | 0 | 0 | F9 |
| Erste Frau | 8 | 7 | 6 | kommt vor |

## Sagen die Berichte der Themen wahr, wo der Spieler es merkt?

Meist ja, mit dem offenen Vorbehalt, dass die Seiten fehlen. Nicht wahr ist es bei Weiterspielen (F1), Partner fragt selbst (F16), Partner sagt wegen etwas Größerem ab (F8) und Überschreitungen fern (F9). Die Anteile zum Verheimlichen (61 und 89 %) stimmen als Rechnung, in der Welt passiert es aber nicht (F4).

## Bekannt und deshalb kein Fund

Kaum Rivalen (Anfrage 57), rund drei Viertel haben den Ruf „guter Leiter“ (FIX-11), Achttausender und was daran hängt (EICHEN, Anfrage 66), frühe Halbrente (EICHEN), Abenteuer ohne ferne Rechnung (Anfrage 67), dort bleiben ohne neues Ziel (Anfrage 65), fehlende Seiten.

## Vermutungen, nicht als Fund gezählt

- Von den Toten am Berg gilt in kleinen Läufen jeder dritte als verschwunden, in einem Lauf über 10 Jahre waren es 175 von 424. Das Konzept nennt zum Vergleich rund 5 %. Die Ursache liegt in den Regeln der fernen Touren und Expeditionen, die nicht mein Teil sind. Bitte ansehen lassen.
- Scheitert die Buchung nach „ja, diese Tour“, kommt kein neuer Vorschlag (`Planung/PlanungSpieler.cs` Zeile 14).
- Nach dem Weiterspielen könnte die neue Figur auch mit Seiten keine Fragen zur Planung bekommen, weil sie beim Anlegen wie eine fremde behandelt wird.
- Von den Mentoren sind in Welt 1 nach 10 Jahren 27 von 80 in Halbrente oder Rente, die Schätzung im Konzept sagt über 80 %.

## Nicht geprüft

Regeln am Berg, Expeditionen und Seiten (laut Auftrag). Dazu Beruf, Miete und Rechte, soweit sie zum Thema Geld gehören, was auf der Karte passiert, und Teile der Wertrechnung (K579 bis K581, K586, K588, K594, K595). Die Vorlagen der Themen laufen alle durch. Die meisten Vorlagen habe ich nur mit dem Konzept verglichen, nicht Zeile für Zeile mit dem Spiel.

## Abnahme (Betreuer, 26.12.2026)

Angenommen. Die Funde stehen gesammelt in FIX-11 (`spiel/AUFTRAG_FIX.md`), F12 beim Thema Expeditionen. F1 deckt sich mit dem ersten Fund von RED4-C, beide haben ihn unabhängig nachgestellt.

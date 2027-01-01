# RED-Protokoll, Entwurf der nächsten Fassung (31.12.2026)

Beschluss des Auftraggebers: Das System aus dem Probelauf wird verbessert und dann für den Prototyp und den World Mode benutzt. Endgültig wird dieser Entwurf nach dem Probelauf.

## Was sich ändert

Bisher spielen und messen die Prüfer. So findet man große Fehler, kleine Änderungen an einer einzelnen Zeile aber nicht. Dazu kommen zwei Prüfer, die **nicht spielen, sondern Listen abgleichen**. Prüfer 1 bis 6 bleiben. Der Punkt „40 Stellen verdrehen“ bei Prüfer 6 (Art 31) entfällt in den echten Läufen, er liest stattdessen die Prüfungen mit Attrappen und abgeschalteten Teilen.

**Regeln für die Listen**

1. Die Liste erzeugt ein Skript aus dem Programm, nicht das Gedächtnis. Im Bericht steht „geprüft x von y“. Stichproben zählen nicht als geprüft.
2. Jede Zeile bekommt ein Ergebnis: stimmt, Fund, oder Verdacht mit Grund. Von Hand nur, was das Skript nicht entscheiden kann.
3. **Es wird das Programm geprüft, nicht der Prüfer (Auftraggeber, 31.12.2026).** Niemand baut Fehler ein, auch nicht in eine Kopie. Gesucht wird gezielt nach den Fehlerarten, die Coding-Agenten erfahrungsgemäß machen (Knesset Tycoon und Abschnitt 3 des Protokolls).
4. Immer beide Richtungen: zu viel und zu wenig, zu früh und zu spät, erlaubt und verboten.
5. „0 Treffer“ gilt nur zusammen mit der Angabe, wonach gesucht wurde. Dann liest der Prüfer 30 Einträge selbst durch.

**Prüfer 7, Zustand**

| Liste | Jede Zeile |
|---|---|
| Speichern (Art 3, 28) | jedes veränderliche Feld jeder gespeicherten Klasse: auf einen ungewöhnlichen Wert setzen, speichern, laden, vergleichen |
| Bilanz (Art 3, 15) | jede Stelle, die Dinge oder Leute bewegt: je Sorte vorher gleich nachher plus verbraucht plus zurückgelassen, einzeln je Sorte, nicht als Summe |
| Grenzwerte (Art 10, 18) | jeder Vergleich, der etwas erlaubt, verbietet oder auslöst: knapp darunter, genau darauf, knapp darüber, dazu null, eins und das Letzte |
| Wer noch da ist (Art 14) | jede Liste von Leuten, Teams, Lagern und Sachen, die gezeigt oder benutzt wird: mit Toten, Leeren, Entfernten und Fremden füttern |

**Nachtrag für Prüfer 7 (31.12.2026), aus dem Probelauf gelernt**

1. **Bilanz je Stelle, mit allem im Gepäck.** Bevor eine Stelle geprüft wird, liegt von jeder Sorte etwas da, von jeder eine andere Menge. Danach je Sorte: vorher gleich nachher plus verbraucht plus zurückgelassen. „Die Änderung passt zum Vorgang“ reicht nicht, die Zahlen müssen aufgehen.
2. **Das Letzte.** Bei jedem Vorrat und jeder Zahl, die etwas erlaubt: genau eins übrig, genau null übrig.
3. **Von Hand herstellen, was Läufe nicht erreichen.** Kommt eine Zeile in den Läufen nicht vor, wird die Lage im laufenden Spiel hergestellt (genau auf der Grenze, einer tot, einer weggezogen, Liste leer) und die Stelle direkt gerufen. „Nie erreicht“ ist erst nach diesem Versuch ein Ergebnis.
4. **Wichtiges zuerst.** Reihenfolge der Zeilen: was Leben, Geld, Leute und Beziehungen ändert oder dem Spieler gezeigt wird, dann der Rest. Im Bericht steht getrennt, wie viele der wichtigen Zeilen geprüft sind.
5. **Gezeigtes gehört zur Liste „Wer noch da ist“.** Auch jede Liste, die nur etwas anzeigt oder in einer Meldung nennt.

**Prüfer 8, Worte und Zahlen**

| Liste | Jede Zeile |
|---|---|
| Meldungen (Art 7, 21) | jede Änderung am Zustand, die den Spieler angeht: welche Meldung sagt es ihm. Umgekehrt jeder Text: wo wird er ausgelöst |
| Sätze (Art 29) | jeder Satz einzeln: was setzt er voraus (Zahl der Leute, Seil, Ort, Uhrzeit, Wetter, Jahreszeit), und verlangt seine Bedingung das auch |
| Anzeigen (Art 9, 20) | jede gezeigte Zahl und Einheit, in beiden Sprachen und beiden Einheiten, gegen von Hand gerechnete Werte |
| Konzept und Kommentar (Art 11, 19) | jede Zahl und jede Tabelle im Konzept gegen den Wert im Programm und in den Daten. Jeder Kommentar, der sagt, was gilt oder ausgeschaltet ist, gegen das Verhalten |
| Fehlerwege (Art 5) | jede Stelle, die einen Fehler auffängt oder ersetzt: absichtlich auslösen, der Spieler oder das Protokoll muss es erfahren |

**Prüfer 9, Oberfläche (neu, 01.01.2027, Auftraggeber)**

Die Proben der Programmierer finden nur, was abgeschnitten ist oder übereinander liegt, in zwei Größen und beiden Sprachen. Prüfer 1 spielt, sieht aber nicht jede Seite in jedem Zustand. Prüfer 9 geht Seiten ab, mit Listen aus dem Programm, und sieht jedes Bild selbst an. Er prüft die Fehlerarten 7, 8, 9, 16, 17, 18, 20 und 21 aus Knesset Tycoon an den Seiten, dazu die hier gefundenen:

| Liste | Jede Zeile |
|---|---|
| Seiten und Zustände | jede Seite und jedes Fenster leer, normal, übervoll, mit Toten, Kranken, langen Namen, hohen Zahlen, einem und zwölf Leuten, am Anfang und am Ende einer Tour oder Karriere. 1280 mal 720, 1600 mal 900, 1920 mal 1080 und 2560 mal 1440, Windows Vergrößerung 125 und 150 %, Deutsch und Englisch, Meter und Fuß |
| Knöpfe | jeder Knopf, Pfeil und jede Auswahl: Was erwartet man, was geschieht, sieht man das Ergebnis sofort (7), sagt der Knopf vorher, was er kostet (8), stimmt die Richtung (20). Zweimal schnell drücken, drücken während gerechnet wird |
| Ansehen ändert nichts | jede Seite öffnen, blättern, Zurück: Der Stand muss Wort für Wort derselbe sein. Abbrechen ebenso |
| Dieselbe Zahl überall | jede Angabe, die auf mehreren Seiten steht (Höhe, Dauer, Nächte, Essen, Geld, Zahl der Lager, Alter): überall gleich und gleich der Rechnung (9) |
| Was nicht geht | jede Wahl, die fehlt oder grau ist: steht der Grund da (18), und wird vor der Zusage geprüft statt danach (16) |
| Wege | jede Seite ist erreichbar und hat einen Weg zurück, keine Sackgasse. Laden auf jeder Seite, mit offener Frage und offenem Fenster, zeigt dieselbe Seite |
| Meldungen und Fragen | jede nennt wer, was, warum und was man tun kann (21), in der richtigen Reihenfolge (17), und mehrere gleichzeitig verdrängen sich nicht |
| Einheitlich | dieselbe Sache heißt überall gleich, steht am selben Platz und sieht gleich aus, gegen die Entwürfe in `oberflaeche/` |

Dazu fünf Aufgaben für jemanden, der das Spiel nicht kennt („Finde heraus, warum dein Partner nicht mitkommt“), ohne in den Code zu sehen: Wie viele Klicks, wo blieb er hängen. Wo es wie ein Fehler aussieht, aber Absicht ist, ist das auch ein Fund. Geschmack ist keiner, das entscheidet der Auftraggeber.

**Wann:** Im echten Lauf des Prototyps gleich nach 7 und 8. Im World Mode, sobald die Seiten stehen, zusammen mit Prüfer 1. Unter Windows kann keiner der Chats prüfen, das Fenster, die Vergrößerung und den Ordnerknopf sieht der Auftraggeber beim Probespielen.

**Reihenfolge künftig:** 7 und 8 zuerst, weil ihre Skripte bei jeder späteren Prüfung wieder laufen können. Dann 1 bis 5, zuletzt 6. Was sich als feste Prüfung eignet, kommt danach zu den Prüfungen des Spiels.

**Kein weiterer Probelauf (Auftraggeber, 31.12.2026).** Als Nächstes kommen die echten Läufe. Schwerpunkt sind dort die Arten, die in diesem Spiel am häufigsten vorkamen: 1 Sonderweg für den Spieler, 3 Übergang nur halb ausgeführt, 6 Entscheidung ohne den Spieler, 26 gebaut und nie angeschlossen, 29 Text passt nicht zur Lage. Nach jeder Behebung wird zuerst nach Art 2 gesucht: Wo passiert dasselbe noch?

**Die echten Läufe:** Prototyp, wenn S4c, S4e, S6 und RETTUNG fertig und die Funde aus dem Probelauf behoben sind, vor dem Eichen. World Mode in zwei Teilen: der Kern, sobald Expeditionen und Ereignisse abgenommen sind (Prüfer 2, 3, 4, 7, 8, dann 6), die Seiten, sobald sie stehen (Prüfer 9, 1, 5, dann 6).

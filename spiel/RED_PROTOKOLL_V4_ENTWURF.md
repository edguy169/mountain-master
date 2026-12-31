# RED-Protokoll, Entwurf der nächsten Fassung (31.12.2026)

Beschluss des Auftraggebers: Das System aus dem Probelauf wird verbessert und dann für den Prototyp und den World Mode benutzt. Endgültig wird dieser Entwurf nach dem Probelauf.

## Was sich ändert

Bisher spielen und messen die Prüfer. So findet man große Fehler, kleine Änderungen an einer einzelnen Zeile aber nicht. Dazu kommen zwei Prüfer, die **nicht spielen, sondern Listen abgleichen**. Prüfer 1 bis 6 bleiben.

**Regeln für die Listen**

1. Die Liste erzeugt ein Skript aus dem Programm, nicht das Gedächtnis. Im Bericht steht „geprüft x von y“. Stichproben zählen nicht als geprüft.
2. Jede Zeile bekommt ein Ergebnis: stimmt, Fund, oder Verdacht mit Grund. Von Hand nur, was das Skript nicht entscheiden kann.
3. **Probe der eigenen Methode.** Nach jeder Liste in einer Kopie fünf zufällige Zeilen selbst falsch machen. Findet die Methode sie nicht alle, wird sie verbessert und die Liste noch einmal geprüft.
4. Immer beide Richtungen: zu viel und zu wenig, zu früh und zu spät, erlaubt und verboten.
5. „0 Treffer“ gilt nur zusammen mit der Angabe, wonach gesucht wurde und dass die Suche einen absichtlich falschen Fall findet.

**Prüfer 7, Zustand**

| Liste | Jede Zeile |
|---|---|
| Speichern | jedes veränderliche Feld jeder gespeicherten Klasse: auf einen ungewöhnlichen Wert setzen, speichern, laden, vergleichen |
| Bilanz | jede Stelle, die Dinge oder Leute bewegt: je Sorte vorher gleich nachher plus verbraucht plus zurückgelassen, einzeln je Sorte, nicht als Summe |
| Grenzwerte | jeder Vergleich, der etwas erlaubt, verbietet oder auslöst: knapp darunter, genau darauf, knapp darüber, dazu null, eins und das Letzte |
| Wer noch da ist | jede Liste von Leuten, Teams, Lagern und Sachen, die gezeigt oder benutzt wird: mit Toten, Leeren, Entfernten und Fremden füttern |

**Prüfer 8, Worte und Zahlen**

| Liste | Jede Zeile |
|---|---|
| Meldungen | jede Änderung am Zustand, die den Spieler angeht: welche Meldung sagt es ihm. Umgekehrt jeder Text: wo wird er ausgelöst |
| Sätze | jeder Satz einzeln: was setzt er voraus (Zahl der Leute, Seil, Ort, Uhrzeit, Wetter, Jahreszeit), und verlangt seine Bedingung das auch |
| Anzeigen | jede gezeigte Zahl und Einheit, in beiden Sprachen und beiden Einheiten, gegen von Hand gerechnete Werte |
| Konzept und Kommentar | jede Zahl und jede Tabelle im Konzept gegen den Wert im Programm und in den Daten. Jeder Kommentar, der sagt, was gilt oder ausgeschaltet ist, gegen das Verhalten |
| Fehlerwege | jede Stelle, die einen Fehler auffängt oder ersetzt: absichtlich auslösen, der Spieler oder das Protokoll muss es erfahren |

**Reihenfolge künftig:** 7 und 8 zuerst, weil ihre Skripte bei jeder späteren Prüfung wieder laufen können. Dann 1 bis 5, zuletzt 6. Was sich als feste Prüfung eignet, kommt danach zu den Prüfungen des Spiels.

**Kein weiterer Probelauf (Auftraggeber, 31.12.2026).** Als Nächstes kommen die echten Läufe. Ob ein Prüfer gut sucht, zeigt dort die Probe der eigenen Methode (Regel 3), und Prüfer 6 verdreht je Prüfer fünf Stellen in einer Kopie und sieht nach, ob dessen Skripte sie finden.

**Die echten Läufe:** Prototyp, wenn S4c, S4e, S6 und RETTUNG fertig und die Funde aus dem Probelauf behoben sind, vor dem Eichen. World Mode, wenn die Seiten stehen (Schritt 8).

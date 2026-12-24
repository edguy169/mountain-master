# Auftrag RED: Zwei unabhängige Prüfungen

Stand 24.12.2026. Freigegeben vom Auftraggeber. Runde 1 prüft S0, S1, S2, S3 und S6.0 bis S6.2. Runde 2 kommt nach S4 und S5.

Zwei Chats prüfen gleichzeitig und getrennt. Keiner liest den Bericht des anderen.

| Teil | Frage | Weg |
|---|---|---|
| RED-C Code | Ist das, was da ist, richtig programmiert? | Vom Code aus, Fehler suchen und auslösen |
| RED-K Konzept | Ist alles umgesetzt, was im Konzept steht, und richtig? | Vom Konzept aus, jede Regel nehmen und im Code suchen. Nie umgekehrt |

## Regeln für beide

- Geprüft wird genau der Stand `b8935ad`, in einer eigenen Kopie (`git worktree add /tmp/red b8935ad`). S4 baut währenddessen am Hauptstand weiter.
- **Nur prüfen, nichts ändern.** Kein Code, keine Daten, kein Konzept. Hochgeladen wird nur der eigene Bericht und die eigene Zeile in `STAND.md`. Behoben wird danach in eigenen Aufträgen.
- Die Berichte `BERICHT_S*.md` und grüne Prüfungen sind kein Beweis. Beides stammt von denen, die gebaut haben. Selbst nachsehen und selbst rechnen.
- Jeder Fund braucht einen Beleg, den man nachmachen kann: die Stelle im Konzept (P-Nummer und Satz) oder die Datei mit Zeile, die Eingabe, was herauskam und was herauskommen müsste. Vermutungen stehen getrennt und heißen so.
- Vor dem Eintragen jeden Fund noch einmal gegen sich selbst prüfen: Steht es an anderer Stelle doch? Ist es schon entschieden (`spiel/AUFTRAG_S1.md` bis `S4.md`, dort Nachträge und Abnahme) oder als Zahl zum Einstellen bekannt (`spiel/EICHEN.md`)? Dann ist es kein Fund.
- Schwere: **A** Spiel stürzt ab, Spielstand kaputt oder Ergebnis klar falsch. **B** Regel fehlt oder rechnet anders. **C** Kleinigkeit. Kein Fund wird erfunden, damit der Bericht voller aussieht.
- Nicht von sich aus anhalten, auch nicht wegen vollem Gesprächsspeicher: Zwischenstand in den Bericht hochladen und weiterarbeiten. Fertig heißt, die ganze Liste ist durch.
- Keine Unteragenten, keine GitHub Actions, keine Schlüssel im Repo. Eigene Prüfprogramme liegen außerhalb des Projekts, das Wichtige daraus steht im Bericht. Kein Lauf über 20 Minuten.
- Antworten an den Auftraggeber auf Deutsch, kurz, ohne Fachwörter und ohne Gedankenstriche. Er programmiert nicht.

## RED-C Code

Jede Datei in `spiel/kern/`, `spiel/fenster/` und `spiel/oberflaeche/` einmal ganz lesen und abhaken. Dazu gezielt auslösen:

1. **Grenzen.** Null, eins, negativ, sehr groß, leere Listen, alle tot, einer allein, 100 Leute, Fähigkeit 1 und 10, Jahr 1963 und das letzte Jahr, 29. Februar, Jahreswechsel mitten in der Tour, Südhalbkugel, Polartag.
2. **Speichern und Laden.** Mitten in jeder Lage speichern, laden, weiterrechnen, gegen den ungespeicherten Lauf vergleichen. Muss gleich sein. Dazu alte Spielstände, halb geschriebene und kaputte Dateien.
3. **Gleicher Würfel, gleiches Ergebnis.** Zweimal rechnen, in anderer Reihenfolge der Leute, mit und ohne Nachfragen der Chance. Eine Abfrage darf nichts verändern.
4. **Andere Rechner.** Deutsches und englisches Windows (Komma und Punkt), Umlaute und Leerzeichen im Pfad, fehlende Schreibrechte, langsame Platte. Was sich hier nicht laufen lässt, am Code prüfen und so kennzeichnen.
5. **Zusammenspiel.** Ergebnis einer Bewegung wird zu Energie, Kälte und Verletzung. Geht dabei etwas verloren oder zählt doppelt? Einheiten (Minuten und Stunden, Prozent und Anteil, Grad und Neigung) an jeder Übergabe prüfen.
6. **Zufall gegen Chance.** Für jede Chance, die man abfragen kann, oft würfeln und vergleichen.
7. **Jede Route.** Alle Routen in allen drei Karten von unten bis oben einmal rechnen. Nichts darf abbrechen, hängen oder unendlich dauern.
8. **Tempo und Speicher.** Dateizugriffe während der Rechnung, Zeit und Arbeitsspeicher nach 1, 10 und 30 Jahren, Größe des Spielstands.
9. **Prüfungen, die nichts prüfen.** An mindestens 30 wichtigen Stellen in der Kopie eine Zahl oder ein Vorzeichen verdrehen und nachsehen, ob eine Prüfung rot wird. Bleibt alles grün, ist das ein Fund.

Bericht: `spiel/BERICHT_RED_C.md`.

## RED-K Konzept

**Reihenfolge, die einzuhalten ist:**

1. **Erst nur das Konzept lesen, noch kein Code.** `konzept/Konzept_v448.txt` von vorn bis hinten durchgehen, dazu die Entscheidungen vom 24.12.2026 in `spiel/AUFTRAG_S3.md`. Jede einzelne Regel, jede Tabelle und jede Ausnahme, die im Prototyp gilt, kommt in eine nummerierte Liste mit P-Nummer, Zeile im Konzept und dem Wert, der herauskommen muss. Auch halbe Sätze wie „außer bei“ oder „nur wenn“ zählen als eigene Regel. Was zum Prototyp gehört, steht unter P323 und im Coding-Plan.
2. **Liste hochladen,** bevor die erste Datei im Code geöffnet wird. Übersprungene Kapitel stehen mit Grund dabei.
3. **Dann Regel für Regel im Code suchen.** Nicht nur, ob es das gibt, sondern ob es stimmt: Lage aus dem Konzept nachstellen, rechnen lassen, mit dem Wert aus der Liste vergleichen. Bei Tabellen jede Zeile, dazu die Werte zwischen den Zeilen und an den Rändern.
4. **Wirkt es auch?** Eine Regel, die nur in `daten/` steht oder nie aufgerufen wird, zählt als fehlend.

| Ergebnis je Regel | Bedeutung |
|---|---|
| Stimmt | Nachgerechnet, mit Beleg |
| Falsch | Da, aber anders als im Konzept |
| Halb | Ausnahme, Zeile oder Sonderfall fehlt |
| Fehlt | Gehört zu S0 bis S3 und ist nicht da |
| Kommt noch | Gehört zu einem späteren Paket. Mit Paketnummer |
| **Vergessen** | Gilt im Prototyp, steht aber in keinem Paket des Coding-Plans |
| Widerspruch | Das Konzept sagt an zwei Stellen Verschiedenes. Beide Stellen nennen |

Bericht: `spiel/BERICHT_RED_K.md` mit der Zusammenfassung und allen Funden, die ganze Liste in `spiel/RED_K_LISTE.md`.

## Am Ende

Bericht hochladen, oben die Zahl der Funde je Schwere und die wichtigsten zuerst. Dazu, was nicht geprüft werden konnte. Dann kurz berichten und warten.

## Entscheidungen zu den Funden

- **RED-K 16 und 30, Routennamen (Auftraggeber, 24.12.2026).** Im Prototyp heißen die Routen wie in echt, das ist so gewollt und kein Fehler. Es bleibt dort bei drei Einstellungen. Im ganzen Spiel stellt man für die Karriere ein, ob man echte oder erfundene Namen will (P211). Die erfundenen Namen und die Einstellung kommen erst mit der Karriere.

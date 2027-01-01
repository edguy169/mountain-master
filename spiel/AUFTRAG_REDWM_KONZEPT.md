# Auftrag RED, World Mode gegen das Konzept, aus Sicht des Spielers (Betreuer, 01.01.2027, 22:55)

**Warum.** Der erste Vergleich mit dem Konzept (`RED_K_LISTE_WM.md`, 25. und 26.12.2026) lief, bevor es Seiten gab. 49 Regeln stehen dort noch auf „Kommt noch“, 90 auf „Nicht geprüft“, und niemand hat sie danach noch einmal angesehen. Geprüft wurde außerdem nur, ob Zahlen und Rechnungen stimmen, nicht, ob der Spieler die Wahl auch bekommt. Die Prüfung vom 01.01. (`BERICHT_REDWM.md`) suchte Fehler im Gebauten, nicht Fehlendes. So blieben zwei Dinge liegen: Reiseart wählen (P73, stand auf „Stimmt“) und eigenes Team auf fremder Genehmigung (P235, nur halb gebaut, stand als erledigt im Bericht).

**Nur prüfen, nichts ändern.** Bekannt und nicht noch einmal melden: `BERICHT_REDWM.md` und Teil C und D in `AUFTRAG_WM_BEHEBEN.md`.

1. **Jede Regel der Liste** (K1 bis K669) bekommt zwei Antworten. Rechnet das Spiel sie? Und merkt der Spieler sie: Kann er auf einer Seite wählen, was das Konzept ihm zu wählen gibt, und erfährt er, was geschieht? Bei „Stimmt“ reicht für die erste Frage das alte Ergebnis.
2. **Zuerst** die 49 „Kommt noch“ und 90 „Nicht geprüft“, dann „Halb“, „Fehlt“, „Vergessen“ und „Falsch“, dann die übrigen.
3. **Nach dem Konzept, nicht nach dem Bericht.** „Gebaut“ in einem Bericht ist kein Nachweis. Nachweis ist die Stelle im Programm und der Weg über die Knöpfe der Seite, mit Bild oder Befehl. Bei Regeln mit mehreren Teilen jeden Teil einzeln.
4. **Wo das Spiel still für den Spieler entscheidet,** obwohl es eine echte Wahl wäre, ist es ein Fund, auch wenn das Konzept es nicht ausdrücklich sagt. Dann als Vorschlag.
5. **Lücken der Liste:** Stichprobe, ob Regeln der World Mode Kapitel im Konzept in der Liste fehlen, und nachtragen.

**Aufteilung:** Prüfer 1 nimmt K1 bis K331 (RED3-K), Prüfer 2 K332 bis K669 (RED4-K). Zweig `redwm`, fester Stand, Commit 307b44a2 (main vom 01.01.2027, 22:52). main nicht hineinholen.
**Bericht:** `spiel/BERICHT_REDWM_K1.md` und `_K2.md`, Schwere A, B, C, Regel, was fehlt, was der Spieler merkt, Nachweis, Vorschlag.

**Zweite Runde für K2 (Betreuer, 02.01.2027, 0:05):** 15 Funde B und 8 C angenommen, aber rund 200 der 338 Zeilen sind nur gruppenweise beurteilt. Gerade dort lagen bisher die Lücken. Jede dieser Zeilen einzeln: den Absatz im Konzept lesen, jede Wahl und jede Folge darin einzeln nennen, im Programm den Weg von der Seite bis zur Rechnung suchen und umgekehrt. Ruft eine Rechnung keine Seite auf, ist das ein Fund. Dazu einmal alle öffentlichen Aufrufe des Kerns auflisten, die nur von Prüfungen benutzt werden (so kamen B1, B10, B11 heraus), und jeden bewerten. Alle B Funde, die nur gelesen sind, über die Knöpfe nachstellen.

# Auftrag, Karten nach dem Eichen berichtigen (26.12.2026, freigegeben)

Beim Eichen der Berge kamen Fehler in den Karten heraus. Die Tabelle steht in `spiel/BERICHT_EICHEN_C.md`, Abschnitt „Kartenfehler“. Lesen: diese Tabelle, `verfahren/programm/ANLEITUNG.md` und, soweit nötig, `verfahren/AUFTRAG_NACHTRAGEN.md`.

**Grundsatz:** Kein ganzer Neubau, wenn es anders geht. Es ändern sich nur Werte an Feldern. Alle Feldnummern bleiben, denn Routen, Etappenblätter und Spielstände hängen daran.

1. **Zwei Fehler im Bauprogramm.**
   - Der schwerste Wert eines Abschnitts liegt auf allen seinen Feldern, auch wenn die Recherche nur von einer kurzen Stelle spricht. Richtig ist: Nur so viele Felder schwer, wie die Stelle lang ist, der Rest so schwer, wie die Recherche es für den übrigen Abschnitt sagt. Die schwerste Stelle der Route bleibt dabei gleich schwer.
   - Steine liegen auf flachem Gletscher weit vor einer Wand. Dort, wo sie auslaufen, muss die Gefahr aufhören.
2. **Zählen.** Ein kleines Programm sucht beide Fehler auf allen Karten und schreibt je Karte, wie viele Routen und Felder betroffen sind. Liste `verfahren/berichte/KARTEN_EICHEN_LISTE.md`.
3. **Die Berge aus der Tabelle zuerst:** Nanga Parbat, Kangchendzönga, Everest-Gegend (Lhotse), Cho Oyu, Annapurna, K2, Mont Blanc, Rainier. Bei Cho Oyu (46 bis 83 statt 40 bis 45 Grad) und an der Sichel der Annapurna auch nachsehen, warum das Gelände zu steil ist, und den Grund nennen. Am K2 unten den Steinschlag mit der Recherche vergleichen.
4. **Recherche berichtigen.** Elbrus, Gipfelhang mit 35 Grad ist Eis 2. Mittellegigrat, feste Seile am Großen Turm eintragen.
5. **Dann alle übrigen Karten aus der Liste** mit demselben Programm, in einem Lauf.
6. **Je geänderter Karte:** beide Prüfungen ja, das Etappenblatt neu (`etappen alle --neue`, Anfrage 15 in `spiel/WM_ANFRAGEN.md`), ins Kartenprojekt nur die Dateien hochladen, die sich wirklich geändert haben.

**Grenzen.** An Regeln und Zahlen des Spiels wird nichts geändert. Keine Webseiten, die Recherche liegt im Projekt. Bis zu drei Helfer sind für den Kartenbau erlaubt. Rohdaten nicht hochladen.

**Fertig heißt:** Für die acht Karten steht im Bericht `verfahren/berichte/KARTEN_EICHEN.md` je Stelle Ist, Soll und Jetzt. Für alle anderen die Liste mit der Zahl der geänderten Felder. Keine Route ist dadurch leichter geworden, als ihre schwerste Stelle in der Recherche sagt.

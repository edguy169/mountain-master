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


# Folgeauftrag, Linien aus zu steilen Wänden holen (26.12.2026, freigegeben)

Auf 82 Karten sind 361 Abschnitte mindestens 25 Grad steiler als in der Recherche, meist weil ein geschätzter Punkt die Linie in eine Wand gezogen hat (Frage 3 in `verfahren/berichte/KARTEN_EICHEN.md`).

1. **Zuerst die 24 auf Normalwegen,** zum Beispiel Mount Aspiring, Barre des Écrins und Breithorn. Dasselbe Verfahren wie am Cho Oyu: Liegt daneben Gelände mit der Neigung aus der Recherche, läuft die Linie dort.
2. **Danach alle übrigen,** in derselben Reihenfolge.
3. Gibt es daneben kein passendes Gelände, bleibt die Linie, und die Stelle kommt mit Grund in die Liste. Belegte Punkte werden nicht verschoben, nur geschätzte.
4. Keine Route kreuzt danach eine andere oder liegt auf ihr, wo sie es vorher nicht tat. Die schwerste Stelle bleibt, was die Recherche sagt.
5. Damit neue Karten den Fehler nicht wieder bekommen, prüft das Bauprogramm künftig selbst, ob eine Linie viel steiler ist als in der Recherche, und meldet es.
6. Je geänderter Karte beide Prüfungen und das Etappenblatt neu. Eiger und Yosemite liegen auch in `massive/` im Spielprojekt, dort dieselben Dateien hinkopieren.

**Fertig heißt:** Tabelle im Bericht mit Karte, Route, Stelle, Recherche, vorher und jetzt, für die 24 einzeln, für den Rest je Karte die Zahl.


# Nachtrag, freie Umgehung an der Nose (26.12.2026, freigegeben)

Nach dem Folgeauftrag. The Nose hat zwei Pendel, frei ging sie erst 1993 über Umgehungen (Risse neben dem Pendel zu den Stovelegs, Jardine Traverse statt King Swing).

1. Beide Umgehungen in die Recherche und die Karte Yosemite eintragen, als eigene Route „The Nose, frei“ mit Jahr 1993, nach `verfahren/AUFTRAG_NACHTRAGEN.md` ohne Neubau. Sie teilt sich mit der Nose alles außer den beiden Umgehungen, hat kein Pendel und ihre schwersten Stellen am Great Roof und an der Changing Corners. Genaue Lagen sind geschätzt und in der Konfig so gekennzeichnet.
2. Alle anderen Routen mit Pendel in allen Karten durchgehen. Sagt die Recherche, dass die Route frei geklettert wurde, dort dasselbe. Sonst nur in die Liste.
3. Beide Prüfungen, Etappenblatt neu, Dateien auch nach `massive/` ins Spielprojekt.

# Bericht WM-G, Gerüst für den World Mode

Stand 24.12.2026. Auftrag `spiel/AUFTRAG_WM.md`, Konzept v450 (P77, P78, P117, P145, P246, P343), Plan v5.

## Kurz gesagt

Das Gerüst steht. Die Welt läuft Tag für Tag, ohne Spieler von 1963 bis 1965 und auch 50 Jahre weit. Sie lässt sich mitten im Sommer speichern und läuft nach dem Laden genau gleich weiter. Alle acht Themen sind angeschlossen und antworten mit einfachen Platzhaltern, deshalb können acht Chats sofort nebeneinander anfangen.

Der eine Gesamtlauf hatte 531 Prüfungen, 528 in Ordnung und 3 rot. Zwei davon kamen von doppelten Zeilen in der Liste der Datendateien, das ist behoben und noch einmal geprüft. Die dritte gehört S6, siehe unten. Neu sind 32 Prüfungen, alle grün.

## Was es jetzt gibt

| Punkt im Auftrag | Ergebnis |
|---|---|
| 1. Überblick | `spiel/WM_GERUEST.md`: wem was gehört, wer wen fragt, was gemeldet wird und wie man ein Thema baut |
| 2. Kalender | Wochenplan, einzelne Tage, geteilte Tage, Abende je Beruf, Termine, Vorspulen mit Anhalten, Jahreszeiten, Sammelstelle für den Rückblick am Monatsende |
| Zuhause, Reise, Berg | Jede Fahrt geht durch Hinreise, Berg und Rückreise. Ist der Spieler dabei, übernimmt am Berg der Prototyp, und die Welt zieht jeden Tag nach. Geprüft mit dem echten Anmarsch zum Everest |
| 3. Vormerkliste | Jeder legt etwas auf einen Tag, ein Tag kostet nur, was fällig ist |
| 4. Leute | Ein gemeinsamer Bestand auf dem vorhandenen Kletterer, mit eigenen Angaben je Thema. Mit 2.000 Leuten ausprobiert |
| 5. Anschlüsse | Acht Themen, dazu einer für die fernen Touren (WM-E), der während der Arbeit dazukam |
| 6. Meldungen | Ein Weg für alle, 44 Arten sind schon festgelegt |
| 7. Spielstand | Ein Teil je Thema mit eigener Version. Alte Teile werden gehoben, fehlende neu angelegt, ein kaputter Stand ändert nichts am laufenden Spiel |
| 8. Welt ohne Spieler | Sieben gemeinsame Prüfungen, die später alle benutzen |
| 9. Seiten | Home, Planning, World und Climbers haben ihre Schnittstellen, gefüllt mit allem, was die Platzhalter schon wissen. Post und News sind noch leer. Gezeichnet wird noch nichts, das macht Thema 8 |

## Gemessen

| Was | Ergebnis | Grenze |
|---|---|---|
| Ruhige Woche und Hochsommer, 1.000 Leute, 1963 | zusammen 4 ms | 2 s |
| Dasselbe nach 50 Jahren | 2 ms | nicht langsamer |
| Spielstand am Anfang und nach 50 Jahren | 0,7 und 1,8 MB, wächst nur mit Leuten und Chronik | wie Leute und Chronik |
| Speichern und Laden, 1.000 Leute | 20 ms und 70 ms | |

Die Zeiten sagen noch wenig über das fertige Spiel, denn die Platzhalter rechnen fast nichts. Sie zeigen, dass das Gerüst selbst nichts kostet. Im Hochsommer sind bisher nur rund 140 von 1.000 unterwegs, das hängt am einfachen Planer. Die Prüfung nennt bei Rot, welches Thema wie lange gebraucht hat.

## Fragen, so ist es jetzt eingebaut

| Nr. | Frage | Vorschlag, schon eingebaut |
|---|---|---|
| 1 | Jemand fragt dich etwas und du antwortest nicht. Was gilt nach der Frist? | Am letzten Tag hält das Spiel noch einmal an. Spielst du dann weiter, gilt, was das Thema dafür festlegt, beim Mitkommen ein Nein |
| 2 | Einer aus dem Team ist am Abreisetag noch woanders unterwegs oder verletzt | Die anderen fahren ohne ihn. Ab wann zu wenige übrig sind, entscheidet das Thema Planung, vorläufig bei Expeditionen unter drei |
| 3 | Zu Beginn der Karriere hat dein Wochenplan schon einen Inhalt | An Arbeitstagen abends Ausdauer, samstags Klettergarten, sonntags Erholung, wie im Beispiel im Konzept |
| 4 | Profis und Leute ohne Arbeit, wie viele freie Tage? In der Tabelle fehlen sie | Jeden Tag frei |
| 5 | Welche Gründe zum Anhalten lassen sich nicht abschalten? Das Konzept nennt nur Termine | Dazu Fragen am letzten Tag, die Ankunft am Berg und der eigene Tod |
| 6 | Es gibt bisher nur einen Spielstand. Was passiert mit der Karriere, wenn man im Menü eine einzelne Tour startet? | Die Karriere bleibt unberührt im Hintergrund, beides steht im selben Spielstand. Besser wären später getrennte Spielstände, das wäre ein kleines Paket für Thema 8 |

## Kleine Änderungen am Prototyp

- `Spielkern.cs`: Die Karriere wird mit gespeichert und geladen. Ohne Karriere steht nichts Neues im Spielstand.
- `Kartei.cs`: Eine neue einzelne Tour hat bisher alle Kletterer gelöscht. Wer zur Welt einer Karriere gehört, bleibt jetzt.
- `Texte.cs`: Jedes Thema darf eigene Textdateien haben, damit nicht acht Chats an derselben schreiben.
- `daten/karriere.json` ist neu (Berufe mit freien Tagen und Abenden, Ländernamen). Die vier neuen Dateien von D1 und D2 stehen jetzt in der Pflichtliste, deshalb waren drei Prüfungen rot.

## Gefunden, gehört S6

Wer in den Jahren 1966 bis 1972 einen chinesischen Kletterer im Profil ändern will, bekommt einen Fehler. China nimmt in dieser Zeit niemanden auf, deshalb ist die Auswahl beim Alter leer, und `kern/Seiten/Spiel/SpielwerteNeu.cs` (`NeuBearbeiten`) kommt damit nicht zurecht. Die Prüfung mit den tausend zufälligen Klicks trifft das manchmal. Ich habe es nicht geändert, weil S6 dort arbeitet.

## Für die acht Chats

- In `spiel/WM_ANFRAGEN.md` stehen schon sechs Anfragen. Es sind die Stellen, an denen die Welt und der Berg Angaben austauschen müssen, zum Beispiel Verletzungen, Vertrauen und Rekorde.
- Die wichtigste ist Nr. 3: Am Berg gelten für die Zeit nach 1962 noch die echten Jahre der Geschichte. In der Karriere muss zählen, was in dieser Welt passiert ist.

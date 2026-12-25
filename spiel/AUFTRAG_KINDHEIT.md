# Auftrag Kindheit als echtes Tutorial (WM-KIND)

Stand 25.12.2026, vom Auftraggeber gewünscht. Der Kern der Kindheit (WM1.5) rechnet schon alles im Hintergrund: Lernen, Freund, Mentoren, Prüfung mit 16, Speichern, Übergang in die Welt. Der Spieler merkt davon aber nur Text zum Weiterklicken. **Das ist kein Tutorial.** Jetzt wird daraus eines: Er klettert die festen Touren wirklich, auf unseren Karten, mit denselben Seiten und Knöpfen wie später.

Konzept v452, Zeilen 2383 bis 2880 (P35, P186, P188), einmal ganz lesen. Dazu `daten/kindheit.json`, `spiel/kern/Karriere/Leute/Kindheit/`, Zeile 28 in `spiel/WM_ANFRAGEN.md` und wie die Seiten aufgebaut sind (`spiel/BERICHT_S6.md`, Abschnitt „Wie man eine neue Art Tour in die Auswahl hängt“).

## Grundsatz

- **Selbst machen, nicht lesen.** Alles aus der Spalte „Was man danach einmal gemacht hat“ macht der Spieler mit dem echten Knopf auf der echten Seite. Erst danach gilt es als gelernt.
- **Eine Sache nach der anderen.** Was noch nicht dran war, ist auf den Seiten noch nicht da oder ausgegraut. Mit 7 gibt es nur Karte, Weitergehen, Pause, Essen und Trinken. Mit jeder Tour kommt dazu, was gerade gelernt wird. Mit 14 ist alles offen.
- **Erklärt wird im Moment, in dem man es braucht,** in ein, zwei Sätzen von Opa oder Mentor, dazu zeigt das Spiel auf die Stelle. Keine Textwände, keine Fenster mit Anleitungen.
- **Es passiert, was gelernt werden soll.** Auf festen Touren führt das Spiel Regie: Mit 11 zieht wirklich ein Gewitter auf, mit 13 bricht der Mentor wirklich in eine Spalte, mit 14 ist das Band wirklich weg. Sonst gelten die normalen Regeln. Bis 14 kann man sich höchstens verletzen, auf festen Touren stirbt niemand.
- **Falsch machen ist erlaubt.** Wer nicht rechtzeitig umkehrt, wird nass und bekommt es gesagt, statt dass das Spiel ihn hindert.
- **Kurz halten.** Je feste Tour rund 5 bis 10 Minuten (geschätzt), lange Strecken laufen schnell. Jede Tour lässt sich überspringen, dann gilt sie als gemacht wie bisher. Wer alles kennt, startet wie gehabt gleich mit 18.

## Die festen Touren

| Alter | Was der Spieler wirklich tut |
|---|---|
| 7, mit Opa | Karte drehen, losgehen, Tempo wählen, Pause machen, essen und trinken, sehen wie die Kraft sinkt und wiederkommt, oben sein, heimgehen |
| 9, Klettergarten | Anseilen, sichern, eine leichte Route klettern, ins Seil fallen, abseilen. Der Klettergarten hat einen Namen, es ist der nächste zum Wohnort auf unseren Karten |
| 11 | Wetterbericht lesen, Aufbruchszeit wählen, unterwegs zieht ein Gewitter auf, umkehren oder weiter |
| 12, erste Wand | Standplatz bauen, Steinschlag hören und ausweichen, zurück durch Abseilen. Am Einstieg dieselbe schwere Stelle erst frei und dann mit Haken, danach beides nebeneinander |
| 13, Eis | Steigeisen anziehen, am Seil über den Gletscher, den Mentor aus der Spalte holen, einen Lawinenhang erkennen und umgehen. Danach der erste Wochenplan |
| 14, zwei Tage | Berg und Route selbst aussuchen (leichte Ziele der Gegend, zur Auswahl auf der Karte), Packliste, vorsteigen, draußen schlafen, Nebel, **den Weg auf der Karte neu zeichnen**, einen Verletzten versorgen. In Kalifornien eine Nacht in der Wand mit Säcken |
| 15, hoch hinauf | Schlafhöhe wählen, Kopfweh erkennen, warten, weiter oder mit dem Freund absteigen |
| 16, die Prüfung | Mit einem der Besten an seiner Route, an der schwersten Stelle selbst vorsteigen oder ehrlich nein sagen, bis zu fünf Versuche |
| 17, große Tour | Mehrere Tage, erst der leichte hohe Berg zum Gewöhnen, dann das eigentliche Ziel |

Die Zeit dazwischen (Baum, Schule, Freund, Wald, Beruf) bleibt als kurze Szene mit Bild und höchstens einer Frage.

**Eigene Touren von 15 bis 17.** Dieselbe Planung wie als Erwachsener, im Umkreis von 250 km, in den Ferien länger, kostenlos, mit Freund oder allein. Der Mentor rät ab oder verbietet nur bei Sturm und so weiter (`MentorVerbietet`). Was herauskommt, geht über `Kindheit.EigeneTour`. Wer nicht selbst gehen will, sagt wie bisher nur, wie oft und wie schwer.

**Mit 18** die erste neue Route mit dem Mentor: zusammen die Wand ansehen, die Linie planen und im Sommer gehen. Die Suche nach der Linie gibt es schon.

## Berge und Karten

Sechs der festen Ziele liegen auf keiner Karte: Jenner (Bayern, 7), Schwarzhorn bei Grindelwald (Schweiz, 11), Brévent (7), Mont Buet (11) und Aiguille de l'Index (12) in Frankreich, Green Mountain (Rockies, 7). Royal Arches (Kalifornien, 14) liegt auf der Karte, hat aber keine Route. **Dafür ein ähnliches Ziel auf der vorhandenen Karte derselben Gegend nehmen,** gleiche Schwierigkeit, ähnlich lang, 1952 bis 1962 schon begangen, zum Beispiel Aiguille de l'M statt Aiguille de l'Index. Keine Karten bauen. Ist ein Ziel da, aber ohne Route (Stripsenkopf, Männlichen, Seceda, Sass Rigais und andere), sucht das Spiel den leichtesten Weg. Texte und `daten/kindheit.json` anpassen, im Bericht steht, was wodurch ersetzt ist.

## Wo gebaut wird

- `spiel/kern/Karriere/Leute/Kindheit/`, `spiel/kern/Seiten/`, `spiel/oberflaeche/`, eigene Texte `karriere_kindheit.*` auf Englisch und Deutsch, Prüfungen in `kern.tests/Karriere/Leute/Kindheit/`.
- **Die Regeln und Zahlen am Berg bleiben, wie sie sind,** daneben wird geeicht. Braucht die Regie einen Griff in den Ablauf (Wetter dieses Tages, jemand fällt in die Spalte, niemand stirbt), dann als kleine Stelle zum Einhängen, die ohne Kindheit nichts tut.
- Im Startmenü führt „New career“ zu Kindheit oder gleich 18. Bis der World Mode fertig ist, endet die Kindheit nach der Tour mit 18 mit einem Rückblick.
- Speichern und Laden geht jederzeit, auch mitten auf einer Tour (Zeile 28 der Anfragen).
- Bekannter Fehler, gleich mit beheben: Wer mit 15 weiter zur Schule geht, muss mit 18 Student oder ohne Beruf sein und das Abitur haben (R1 in `spiel/BERICHT_RED3_K.md`).

## Fertig heißt

1. Alle sieben Regionen lassen sich von 4 bis 18 ganz über die Oberfläche spielen, jede einmal mit allen festen Touren auf der Karte, dazu 50 mit zufälligen Klicks, jede zweite mit Laden mittendrin. Kein Abbruch, keine Sackgasse.
2. Eine Prüfung geht die Liste „Was man danach einmal gemacht hat“ durch: Jeder Punkt wurde mit dem echten Knopf gemacht, nicht nur erzählt.
3. Ein Spieler, der nichts kennt, weiß immer, was er als Nächstes drücken kann. Dafür jede Tour an Bildschirmfotos durchgehen, Englisch und Deutsch, 1920x1080 und 1280x720.
4. Der Prototyp ohne Kindheit ist unverändert.

Bericht `spiel/BERICHT_WM_KIND.md`, Bilder in `spiel/fotos/`. In dieser Reihenfolge bauen und nach jedem Punkt hochladen: Tour mit 7 ganz fertig für alle Regionen, dann 9, 11, 12, 13, 14, dann 15 bis 18, dann die eigenen Touren.

## Nachtrag vom Betreuer (25.12.2026, 23:15 Uhr)

Die ersten Touren sehen gut aus. Eins fehlt noch: Mit 7 zeigt das Bild der eigenen Figur einen jungen Mann. Im Konzept steht, dass das Spiel dasselbe Gesicht als Kind zeigt und es mit jedem Jahr älter wird (P313). Das gilt auch für den Freund.

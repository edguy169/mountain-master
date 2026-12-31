# Auftrag ALTER, wie das Alter wirkt (Chat WM-LEUTE, 31.12.2026, vom Auftraggeber freigegeben)

**Warum:** Die Tabelle in § 10.6 (`daten/koerper.json`, `alter_hoechstens`) ist heute nur eine Obergrenze. Sie trifft nur die Besten. Wer Fels 6 hat, klettert mit 80 so gut wie mit 30. Altersbeschwerden gibt es keine.

1. **Anteilig statt Obergrenze.** Dieselbe Tabelle, geteilt durch 10, wird mit dem Wert malgenommen. Kraft 10 wird mit 80 zu 7,6 wie bisher, Kraft 6 zu 4,6. Bei Fels und Eis wie bisher erst ab Feldwert 5 (steile Wände, kleine Tritte). Höhe, Überleben, Nerven, Orientierung, Einschätzung und Führung altern nicht. Was jemand gelernt hat, bleibt gespeichert, abgezogen wird erst beim Benutzen (`Koerper/Abzuege.cs`, `Koerperregeln.Altersgrenze`). Der Zuschlag für Dauerschäden (0,3 Jahre je Stück) bleibt.
2. **Verschleiß als Dauerschaden.** Ab 50 einmal im Jahr gewürfelt, für alle, Spieler wie andere:

   | Alter | Chance im Jahr | bis dahin hat einer etwas |
   |---|---|---|
   | 50 bis 59 | 1,5 % | mit 60 rund 14 von 100 |
   | 60 bis 69 | 3,5 % | mit 70 rund 40 von 100 |
   | ab 70 | 7 % | mit 80 rund 71 von 100 |

   Es trifft Knie, Rücken oder Finger, gleich oft. War dort schon einmal eine Verletzung ab schwer, ist die Chance für dieses Körperteil doppelt so hoch. Es bleibt die Spalte „Leicht“ aus der Tabelle der Zustände, trifft es dasselbe Teil noch einmal, die Spalte „Mittel“, mehr nicht. Keine Heilung, kein Krankenhaus. Der Betroffene erfährt es, in der Karriere als Zeile im Tagebuch. Die Zahlen sind Startwerte, `ZAHLEN_OFFEN.md`.
3. **Einzelne Tour.** Wer über 50 angelegt wird, bekommt beim Anlegen gewürfelt, was bis dahin zusammengekommen ist. Man sieht es beim Anlegen am Kletterer und an den Werten und kann neu würfeln oder es für diesen Kletterer auf „ohne“ stellen. Gilt auch für selbst erstellte Leute und Vorlagen. Die Seiten gehören S6, mit ihm abstimmen.
4. **Karriere.** Die 149 vorgefertigten Kletterer und alle, die zum Start schon über 50 sind, bekommen ihren Verschleiß beim Anlegen nach derselben Regel. Entscheidungen, die mit Können rechnen (Planen, Einladungen, Mentor, Halbrente), sehen den Wert mit Alter.
5. **Planen und Einschätzen** rechnen mit dem Wert mit Alter, überall, auch der Zeitplan der Expedition (den macht S4e, FIX-13 Teil B).

**Messen, vorher und nachher:** Eiger-Nordwand, Matterhorn und Mont Blanc mit 30, 55, 70 und 80, je mit Fähigkeiten von 5, 7 und 9. Eine Karriere-Welt über 50 Jahre: Wer klettert mit 60, 70 und 80 noch was, wie viele haben welchen Verschleiß. Vergleich: Einem der Besten, der mit 74 noch einmal durch die Eiger-Nordwand steigt, muss das möglich sein, einem Hobbykletterer mit 80 nicht. Nicht eichen.

**Bericht** `spiel/BERICHT_ALTER.md`.

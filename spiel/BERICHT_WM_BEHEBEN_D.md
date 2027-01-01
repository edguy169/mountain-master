# Bericht WM-BEHEBEN Teil D, Reiseart selbst wählen (Chat S6, 02.01.2027)

Auftrag `AUFTRAG_WM_BEHEBEN.md` Teil D. Feste Prüfungen `ReisewahlTests` (11), durchgeklickt mit `probe_oberflaeche.py --nur wm_reise`. Bilder in `fotos/wm/` (`wm_travel_*`).

## Zuerst die zwei kleinen Fehler im Prototyp

| Punkt | Ergebnis |
|---|---|
| Fehlendes Gesicht am nächsten Tag | Behoben. Wer die Packliste ansah, warf alle Hochträger aus der Kartei, auch die der laufenden Expedition. Dabei fand sich noch ein Absturz durch die neue Wahl zu den Flaschen, auch behoben |
| Rote Prüfung nach dem King Swing | Behoben. Falsch war die Prüfung, nicht das Spiel |

## Die Reiseart

| Punkt | Ergebnis |
|---|---|
| 1 Wählen beim Planen | Neue Seite mit allen Arten, je mit Preis, Dauer und Gepäck. Trampen geht immer, der Vorschlag ist gekennzeichnet, was nicht geht, ist grau mit Grund |
| 2 Hin und zurück getrennt | Ja, auch beim Weiterziehen zum nächsten Berg und wenn man erst am Berg geblieben ist. Den Flug zum Berg statt zu Fuß wählt man ebenso, wo es ihn gibt |
| 3 Alles rechnet damit | Kosten, Urlaub, Ankunft, Heimkehr, Gepäck und Fracht folgen der Wahl. Umentscheiden geht bis zur Abreise, für die Heimfahrt bis es losgeht. Wer zu spät für sein Team käme, sieht es vorher mit Tag und Abstand. Reicht das Geld kurz vorher nicht mehr, hält das Spiel an und sagt es |
| 4 Auto | Mitfahren bei einem Partner und selbst jemanden mitnehmen sind eigene Zeilen |
| 5 Alle anderen | Entscheiden wie bisher |
| Speichern | Die Wahl steht im Spielstand, alte Spielstände laden weiter |

## Fragen, schon so eingebaut

1. Wer nur mitgeht und mit einer Art zu spät käme, kann sie nicht wählen. **Vorschlag:** So lassen. Wer selbst leitet, dessen Team wartet, wenn alle Zeit haben.
2. Der Flug zum Berg gilt für hin und zurück zusammen und für das ganze Team, entscheiden darf ihn nur der Leiter. **Vorschlag:** So lassen.
3. Bezahlt jemand anders die Reise, zahlt er nur das Vorgeschlagene. Den Aufpreis für etwas Teureres zahlt der Spieler selbst. **Vorschlag:** So lassen.
4. Gepäck auf Expeditionen: wie bisher 20 kg mehr, als im Flugzeug frei sind, auf dem Schiff kostet es nichts. **Vorschlag:** So lassen, steht in `ZAHLEN_OFFEN.md`.
5. Beim Weiterziehen von Berg zu Berg ist der Vorschlag wie bisher das Billigste, oft also Trampen. **Vorschlag:** Dort denselben Vorschlag nehmen wie von zuhause, der Zeit und Geld abwägt. Noch nicht geändert.

## Nebenbei aufgefallen, nicht geändert

- Auf der Seite zum Planen gibt es keine Wahl, ob man danach heimfährt oder am Berg bleibt (P226). Das fragt das Spiel erst am Ende.
- Häfen und Flugziele stehen nur auf Deutsch in den Daten, deshalb nennt die Seite sie nicht.
- Auf Deutsch stehen große Zahlen im World Mode mit Komma (8,410 M) statt mit Punkt.
- Zwei Prüfungen zu den Sätzen sind rot, beide hängen nicht an der Reiseart und gehören zu TEXTE: `AbenteuertexteTests.In_jeder_Gegend_passen_mindestens_zwei` (drei Sätze beim Eis haben nur eine Fassung) und `Fix14TexteTests.F34_F35_F45` (findet seit dem neuesten Stand zu wenige Beispiele, vorher grün).

## Geprüft

Mit dem neuesten Stand aller Chats vom 02.01.2027: alle betroffenen Prüfungen grün, dazu ReisewahlTests, die Expedition am Pumori und der King Swing. Kein Gesamtlauf. Die neue Seite ist über die echten Knöpfe in beiden Sprachen und zwei Größen durchgeklickt, nichts ist abgeschnitten.

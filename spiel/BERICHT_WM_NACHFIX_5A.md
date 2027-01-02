# Bericht WM-NACHFIX, Chat 5A (Geld, Beruf, Familie, Zuhause)

Stand 02.01.2027. Alle Funde der Zeile 5A sind bearbeitet. Keine neuen Zahlen.

| Fund | Was jetzt anders ist | Geprüft |
|---|---|---|
| 5E N2 | Die Trennung wird nur noch einmal gefragt und einmal bezahlt. In alten Spielständen verschwindet die doppelte Frage beim Antworten | feste Prüfung |
| 5B N3 | Wer in der Fremde bleibt, hat immer nur eine Wochenmiete offen | feste Prüfung |
| 5B F37 | Wohnung und Haus lassen sich wieder kaufen, der Kasten war unsichtbar | Bild |
| 5E N3 | Bei der Trennung steht dein Anteil, nicht der ganze Verkaufserlös | Prüfungen zu Geld und Beziehung |
| C26 | Der größere Abzug nach dem großen Projekt kommt auch nach einem Erfolg | feste Prüfung |
| 5B F33 | Auch in alten Spielständen steht bei Vergebenen kein Kennenlernen mehr im Wochenplan | Prüfungen zur Beziehung |
| 5B F45, 5I N1 | Das doppelte M war nach TEXTE 3 schon weg. Auf der Arbeitsseite nachgesehen, sonst nur die Sätze durchsucht | Bild |
| 5I N9 | „Tag teilen“ bleibt im Kasten | Bild |
| 5I N11 | Die drei unteren Kästen der Startseite sind ganz zu sehen | Bild |
| 5I N15 | Wer bar kauft, liest nichts mehr von einer Bank | Text gelesen, Prüfungen zum Wohnen |
| 5I N20 | Die gewählte Laufzeit beim Kredit ist hervorgehoben | Bild |
| 5I N21 | Nach dem Aufhören gibt es die wirkungslosen Knöpfe nicht mehr | Prüfungen zu den Seiten |
| 5I N41 | Ausfalltage gehen jetzt mit dem Monatslohn ab, nicht alles auf einen Schlag. Tage in schon bezahlten Monaten werden beim nächsten Lohn nachgeholt | feste Prüfung |

## Nebenbei gefunden und behoben

Weitere Kästen waren gebaut, aber auf keiner Seite zu sehen: Alpenverein (Arbeit), Sammlungen (Tagebuch), laufende Tour (Startseite) und das Angebot beim Einladen auf die eigene Expedition (Expedition leiten, ohne Bild). Fehlt künftig wieder ein Kasten auf diesen Seiten, wird die Bildprüfung rot.

## Gesehen, nicht angefasst

- Seite Welt: Der Text im Zeitungskasten läuft unten in den Knopf „Ganze Seite lesen“.
- In der Testwelt `leben 2005` gilt noch eine Tour von 1984 als laufend. Vermutlich liegt das am Vorspulen, nicht geprüft.

## 5B N6 und N7 (Staatskader)

Die hat der Betreuer an WM-NACHFIX 3 (Chat WM-LEUTE) vergeben. Ich hatte sie vorher schon gelöst. Die Lösung liegt fertig und geprüft auf dem Zweig `wm-nachfix-kader-5a` (ein Commit), nicht auf main. WM-LEUTE kann sie übernehmen oder verwerfen.

## Annahmen

1. Das Konzept kennt Lohn je Monat. Unbezahlte Ausfalltage gehen deshalb beim Spieler mit dem Monatslohn ab, bei allen anderen wie bisher sofort. Vorschlag: so lassen.

## Prüfungen

Nach dem Zusammenführen mit den aktuellen Karten: FundeLeitenTests 9, NachfixTests 8 (beide Dateien dieses Namens), Beziehung 24, ZuhauseTests 14, Karriereseiten 3, BekannteTests 10, Beruf 17, GeldBeheben 15, alle grün. Vorher dazu Urlaub, Funde2, LueckenA, Wohn, Leuteseiten und GeldRuhm grün. Startseite und Woche auf Deutsch als Bild geprüft. Kein Gesamtlauf.

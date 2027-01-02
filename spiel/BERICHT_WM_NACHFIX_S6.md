# Bericht WM-NACHFIX, Zeile S6: Planen, Reise, Genehmigung (02.01.2027)

Alle Punkte der Zeile sind behoben. Jeder hat eine feste Prüfung (`kern.tests/Karriere/Beheben/Nachfix6Tests.cs`), N2 eine im Browser (`probe_welt.py`, Teil `wm_nachfix6`).

## Was behoben ist

| Nr | Ergebnis |
|---|---|
| 5I N25 (A) | Behoben. Das Spiel fragte beim Planen nach einer eigenen Genehmigung, bevor es die Zusage einlöste, und sagte die Fahrt nach 14 Tagen ab. Jetzt gilt die Zusage zuerst, und die Frage kommt nicht mehr. Steht sie in einem alten Spielstand noch offen, passiert durch die Antwort nichts mehr. Passt der Plan nicht zur Genehmigung (zu lang, andere Route, zu viele Leute), sagt das Spiel, warum, und die Zusage bleibt bestehen |
| 5I N26 | Behoben. Schon vor dem Planen steht „Auf der Genehmigung von Roman“ mit dem eigenen Anteil, und die Kosten sind vorher und nachher gleich (5.694 M) |
| 5I N27 | Behoben. Nach dem Abschicken steht bei Roman, bis wann er antwortet, und man kann ihn kein zweites Mal fragen |
| 5I N43 | Behoben. Bei der Hinreise, der Ankunft und auf dem Anmarsch steht, wer auf derselben Genehmigung mitkommt und was ausgemacht ist |
| 5I F29 | Behoben. Sitzt man bei jemandem im Auto, steht überall sein Teil vom Benzin, und genau das wird abgebucht. Springt der Fahrer ab, stehen wieder die Kosten für die Bahn da |
| 5I N4 | Behoben. Die Kosten beim Planen enthalten genau das, was der Kaufknopf nennt, für die gewählte Route |
| 5I N19 | Behoben. In der Geldliste der Expedition heißt der Posten jetzt „Fracht und Gepäck“. Die eigene Reise zahlt jeder selbst, sie steht extra |
| 5I N6 | Behoben. Wer krank für den nächsten Tag plant, wird gleich gefragt. Kann er noch gar nicht los, steht das da und der Knopf ist grau mit Grund |
| 5I N7 | Behoben. Wer allein gehen wollte, liest, dass seine Fahrt ausfällt, und nichts mehr von den anderen. Die Sätze passen auch zu einer Krankheit |
| 5I N8 | Behoben. Ist der Zahltag schon vorbei, steht „Jetzt fällig“ |
| 5I N2 | Behoben. Auf der Seite Genehmigungen steht der Stand unter dem Namen |
| 5I N10 | Behoben. Im Staatskader steht „Wohin du fährst, entscheidet der Staat“ und „Zahlt der Staat“ statt der Widersprüche |
| 5B F14 | Behoben. Dass keiner vorsteigen kann, steht jetzt auch in der Einladung und auf der Reiseseite bis zum Berg |
| 5E N8 | Behoben. Ein Ziel fürs Wochenende öffnet den Plan mit den ein oder zwei Klettertagen, der Abreise am Freitag oder Samstag und einer Route, die in die Zeit passt. Zum Fragen reichen damit zwei Tage vorher |
| 5E N13 | Behoben. Ein Schiff gibt es nicht mehr, wenn schon der Weg zu den Häfen weiter ist als der ganze Weg auf der Straße. Von Europa nach Asien und Amerika fährt es weiter |

## Dabei gefunden und behoben

- Eine Einladung, gleich weiterzuziehen, zeigte in der Post die Daten der alten Fahrt statt der neuen.
- Zwei Prüfungen waren schon vorher rot und sind angepasst: eine hing an einem alten Wortlaut, eine an einer Fahrt, die im selben Augenblick geplant und wieder abgesagt wurde.

## Fragen, schon so eingebaut

Keine. Neue Zahlen waren nicht nötig.

## Offen für andere

- `KarriereWegTests.Eine_Firmenfahrt_mit_Kunden_auf_der_Karte` ist rot, auch ohne diese Änderungen. Das Wort „Queue“ am Basislager fehlt nach dem Laden. Liegt schon bei 5H (Brücke).

Bilder: `fotos/wm/n6_*.jpg`, Englisch und Deutsch.

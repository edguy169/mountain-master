# Bericht WM-NACHFIX 3, Staatskader (Chat WM-LEUTE, 02.01.2027)

## Kurz

N6 und N7 sind behoben, dazu ein kleiner Nebenfund aus derselben Nachkontrolle. Keine neuen Zahlen, keine Fragen offen.

| Fund | Schwere | Ergebnis | Was jetzt gilt |
|---|---|---|---|
| 5B N6 | A | behoben | Warten zwei Fragen des Staats und du sagst bei der ersten Nein, steht bei der zweiten sofort, dass du aus dem Kader fliegst und deine Karriere vorbei ist. Der Knopf sagt immer, was heute gilt, auch wenn du dich nach der Frage verletzt, der Lohn sich ändert oder ein neues Jahr beginnt. Alte Spielstände mit dem falschen Knopf werden beim Laden berichtigt |
| 5B N7 | B | behoben | Nach dem Rauswurf kommt gleich der Rückblick auf deine Karriere, und der erste Satz sagt warum. Danach fragt niemand mehr etwas. Auf der Startseite steht dasselbe mit einem Knopf zum Rückblick, nicht mehr „Du hast nichts geplant“ |
| 5B F4, Nebenfund | C | behoben | Vor deiner Antwort steht im Tagebuch nur noch, dass der Staat dich für das Sommerlager eingeteilt hat, nicht mehr, dass du hinfährst |

## Dazu gefunden und behoben

- **Nein sagen, während man unterwegs ist.** Der Rauswurf gilt erst nach der Heimkehr, das stand nirgends. Jetzt sagt das Spiel es gleich und hält an, sobald du zuhause bist. Bis dahin fragt der Staat nichts mehr.
- **Im Westen geblieben.** Wer nach dem zweiten Nein auf dieser Reise im Westen bleibt, gehört zu keinem Kader mehr. Seine Karriere geht weiter.
- **Fahrt fällt aus.** Die Frage des Staats dazu verschwindet jetzt auch.
- Das mit den Fragen gilt für jedes Karriereende, nicht nur für den Rauswurf.

## Die zwei Fragen aus WM-NACHFIX

Beide Vorschläge gelten, in `spiel/ZAHLEN_OFFEN.md` als entschieden eingetragen.

## Vorarbeit von 5A

Der Zweig `wm-nachfix-kader-5a` ist angesehen, aber nicht übernommen. Was er löst, ist hier auch gelöst, dazu Verletzung, Jahreswechsel, alte Spielstände und der Fall unterwegs. Der Zweig wird nicht mehr gebraucht.

## Geprüft

- Vier neue Prüfungen in `NachfixStaatTests`, alle grün, eine davon über die echten Seiten vom Nein bis zum Rückblick.
- Betroffene Prüfungen zu Staat, Karriereende, Weiterspielen, Leben, Texten und den Seiten zuhause, alle grün. Kein Gesamtlauf. Im Browser nicht eigens angesehen, es sind vorhandene Kästen mit neuem Text.

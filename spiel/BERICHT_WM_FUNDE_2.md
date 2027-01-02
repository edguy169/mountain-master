# WM-FUNDE Teil 2 (Geld, Beruf, Familie, Erstellung), Chat 5A, 02.01.2027

Alle Punkte der Zeile 2 sind geprüft. Nachgestellt wurde auf dem Stand vom 02.01.2027, dort wo ein Punkt schon behoben war, steht es dabei.
S ist BERICHT_REDWM_1, V ist BERICHT_REDWM_5, O ist BERICHT_REDWM_9, K ist BERICHT_REDWM_K2.

## Zuerst

| Nummer | Was war | Ergebnis |
|---|---|---|
| S F3, O F8 | Der Kaufknopf nennt weniger, als abgebucht wird, oder 0 | behoben, genannt wird jetzt immer der bezahlte Preis |
| V F2 | Beim Wechsel des Berufs geht Lohn verloren | behoben |
| V F3 | Mehrere vergebliche Rettungen werden bezahlt | behoben, je Person und Tour eine |

## Geld, Wohnen, Beruf

| Nummer | Was war | Ergebnis |
|---|---|---|
| S F10 | „Andere Arbeit suchen“ führt zu nichts | behoben, die Liste der Berufe geht auf |
| S F11, O F12 | Die Frage zur neuen Stelle nennt Stelle und Lohn nicht | behoben |
| S F13 | Die Folge steht erst nach „Wirklich?“ | behoben, sie steht davor |
| S F18 | Rettungsrechnung und Lohnabzug fehlen im Tagebuch | behoben |
| S F22 | „Du hast kein Geld“ ohne Rechnung | behoben, da steht, was es kostet und was fehlt |
| S F29 | Die Bank sagt ohne Grund Nein | behoben |
| S F37 | Hauskauf mit Kredit, ohne ihn zu nennen | war schon behoben (WM-LÜCKEN F15) |
| S F45 | Beim Hausverkauf fehlt der Anteil der Bank | behoben |
| O F7 | Führerlohn als fester Betrag angezeigt | behoben, „bis zu“ |
| O F10 | Gewählte Lebensart sieht aus, als gälte sie schon | behoben, „gilt ab“ |
| O F15 | Winzige Kredite laufen jahrelang | behoben |
| O F32 | Firma zahlt beim Leiten mehr als die Kosten | behoben |
| O F39 | „Andere Arbeit“ ist eine leere Überschrift | behoben, darunter steht der Grund |
| O F43 | Graue Schrift auf Papier schlecht lesbar | behoben |
| V F9 | Teilzeit trotz Schulden | behoben, der Rat führt zurück in die volle Stelle |
| V F12 | Bekannte Kletterer werden ohne Tour reich | nicht geändert, Frage unten |
| K B16 | Studenten können den Nebenjob nicht wählen | behoben |
| K B17 | Alpenverein nicht wählbar | war schon behoben |
| K C29, C30 | Hauswunsch und Bergsteigen wirken nicht zusammen wie im Konzept | behoben |

## Familie und Menschen

| Nummer | Was war | Ergebnis |
|---|---|---|
| S F6 | Ja zum Wiedersehen, und nichts geschieht | behoben, man wird gefragt, was man macht |
| S F7 | Grauer Knopf auf der Familienseite ohne Grund | behoben |
| S F9 | Mentor wechselt still | Der Tod eines Mentors steht jetzt im Tagebuch. Der gemeldete Wechsel ließ sich nicht nachstellen |
| S F33 | Wochenplan zeigt weiter „jemanden treffen“ | behoben |
| S F34 | Briefe im Tagebuch ohne Absender | behoben |
| S F35 | Knopf zum Tag mit dem Kind unklar | behoben |
| S F44 | Wunsch nach eigenem Haus trotz Haus | behoben |
| K B23 | Volles Training in der Babypause | behoben, nur leichtes Training |
| K B24 | Wie WM-LÜCKEN F7 | war schon behoben |
| K C26 | Trauer nach einem großen Projekt fehlt | behoben |

## Anzeige und Speichern

| Nummer | Was war | Ergebnis |
|---|---|---|
| O F5 | Lebensgeschichte „Alles“ ohne Tagebuch | behoben |
| O F6 | Nicht übernommene Woche sieht gültig aus | behoben, Hinweis dazu, und beim Weggehen verfällt sie |
| O F13 | „Von zuhause bestellen“ gequetscht | behoben, im Bild nicht nachgesehen |
| O F20 | Beenden fragt nach Knöpfen nicht | war schon behoben, jetzt mit fester Prüfung |
| O F36 | „Wirklich?“ bleibt tagelang scharf | behoben |
| O F42 | Pfeil hell, tut aber nichts | behoben, er ist grau |

## Erstellung, Kindheit, Profil

| Nummer | Was war | Ergebnis |
|---|---|---|
| S F8 | Mit 18 sind Wochenplan und Beruf still gesetzt | Das Tagebuch sagt jetzt, dass die Woche neu ist. Der Beruf ist gestrichen, man wählt ihn in der Kindheit selbst, und ein Handwerk gibt es im Spiel nur eines |
| S F20 | Erste eigene Kletterei, Startknopf tut nichts | behoben, am Knopf steht der Grund |
| S F32 | Talent, Schwerpunkt, Punkte ohne Erklärung | behoben |
| S F41 | Der Talentwürfel macht die Figur ungültig | behoben, die unpassende Eigenschaft wird getauscht |
| S F46 | „Am stärksten in Allrounder“ | behoben |
| K B18 | Keine Knöpfe für Tabletten | war schon behoben (FIX-15 F01) |
| K C11 | Hinweis zum Staatskader erscheint nie | behoben |

## Frage an den Auftraggeber

**Reich ohne Touren (V F12).** Wer einmal berühmt war, verdient über Firmenverträge weiter viel, auch ohne je wieder zu gehen. Vorschlag: Nach zwei Jahren ohne Tour zahlen Firmen deutlich weniger. Dafür braucht es eine neue Zahl, darum ist nichts geändert.

## Annahmen

Sie stehen in `spiel/ZAHLEN_OFFEN.md`.

## Prüfungen

Neue feste Prüfungen in `Funde2Tests` und `Funde2SeitenTests`, alle grün. Die betroffenen Gruppen sind gelaufen. Rot sind dort noch einige Prüfungen, die schon ohne diese Änderungen rot waren (Kindheit, ein Fall beim Mentor, ein Fall beim Beben, ein Fall bei den Hochträgern). Sie stehen für 5H in der Brücke. Ein Lauf über alle Prüfungen wurde nicht gemacht.

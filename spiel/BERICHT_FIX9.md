# FIX-9, Welt und Berg verbinden (S4e, 26.12.2026)

Alle zehn Punkte sind gebaut. Am Berg gilt jetzt, was in der Welt passiert ist. Eine einzelne Tour rechnet bis auf Punkt 5, 9 und 10 wie vorher.

## Wo der Spieler es merkt

| Nr | Was jetzt gilt | Wo er es merkt | Prüfung |
|---|---|---|---|
| 1 | Routen, Namen und Rekorde dieser Welt, auch nach dem Laden | Auf der Karte fehlen Routen, die hier noch niemand gemacht hat. Neue stehen da, mit dem Namen, den ihr Erfinder ihnen gab. Rekorde nennen die Leute dieser Welt | `GeschichteTests` |
| 2 | Auf einer Expedition mit dem Spieler lernt jeder dasselbe wie auf einer fernen | Zuhause sind er und seine Leute besser geworden | `ExpeditionslernenTests` |
| 3 | Eine ferne Fahrt lässt sich abbrechen. Lawinen holen auch fern Lager und Seile. Das Rechnen geht schneller | Freunde kommen früher heim, wenn etwas passiert. Alte Fixseile am Berg können weg sein. Die Woche läuft schneller | `AbbruchTests` |
| 4 | Andere Teams kommen in der Karriere in den richtigen Monaten | Im Hochsommer ist in Wadi Rum niemand | `BergWeltTests` |
| 5 | Wer lange nichts getan hat, ist auch am Berg schwächer | Kraft 8 ist nach acht Monaten ohne Tour noch 6,5 | `BergWeltTests` |
| 6 | Ferne Touren beginnen mit dem Körper aus der Welt | Von Erschöpften kommen 12 statt 16 von 60 hinauf | `BergWeltTests` |
| 7 | Bergseite und nötige Ausrüstung kommen aus der Karte | Die Packung passt zur Route. Wer eine Seite gesehen hat, weiß wirklich etwas über sie | `BergWeltTests` |
| 8 | Yaks, Maultiere, Pferde und Kamele | Auf der Packseite steht das Tier mit Bild, Zahl und Trägern, mit Pfeilen für mehr und weniger. Expeditionen mit Yaks zahlen ein Drittel weniger für Träger | `TragtiereTests` |
| 9 | Vorgemerkte Ziele und Lebensträume sind große Projekte | An die Eiger-Nordwand gehen mehr Leute, 7 statt 1 von 80 Teams kommen über 3.000 m, 4 statt keinem hinauf | `BergWeltTests` |
| 10 | Ab 1998 hat jede Gruppe ein Telefon, wo es Bergrettung gibt. Vorher ruft man von der Hütte | Im Notfall steht da, dass jemand anruft, und die Retter kommen früher | `BergWeltTests`, `NotfalltourTests` |

## Tragtiere genauer

- Von 125 Basislagern haben 44 Yaks, 9 Maultiere, 3 Pferde und 3 Kamele, 66 keine. Bei jedem steht dabei, ob es aus P349 folgt oder geschätzt ist. Führt der Weg über einen Gletscher, gibt es keine.
- Der Leiter nimmt, was am wenigsten kostet. Bei gleichem Preis nimmt er weniger Leute. 90 kg kosten mit einem Yak 14 M am Tag statt 21 M.
- Unter 3.000 m gehen Maultiere statt der Yaks.
- Ist der Weg kaputt, nehmen sie ohne Frage den Umweg.
- Wer zum Arzt muss, reitet. Auf dem Rückmarsch ersetzt ein Tier die sechs Träger für einen Verletzten.
- Kamele kosten auf Abenteuern in der Karriere 1.000 M. Für jedes, das am Ende lebt, gibt es die Hälfte zurück. Bei einer einzelnen Tour kostet nichts.

**Was hier noch fehlt:** Den Anmarsch Tag für Tag zeigt bisher keine Seite, auch nicht in der Karriere. Umweg, Reiten und Rückmarsch sind gebaut und geprüft, der Spieler sieht sie aber erst, wenn es diese Seite gibt. Ändert er auf der Packseite die Zahl der Tiere, ändert sich dort die Zahl der Träger und in der Karriere der angezeigte Preis. Abgebucht wird weiter, was der Leiter vorschlägt.

## Annahmen

1. Je Kletterer kommen 90 kg ins Basislager. Das passt zu den 500 M für Träger je Kopf, die schon galten.
2. Alle auf dem Abenteuer teilen sich den Preis der Kamele und das Geld zurück. Wer geholt wird, lässt seine Kamele zurück.
3. Hat einer in der Gruppe die Route vorgemerkt, gilt sie für alle als großes Projekt. Ein Traum ist sie nur für den, der ihn hat.
4. Der Anruf kommt immer durch. Eine Hütte zählt bis 300 m neben dem Weg, nicht im Winter und nicht als Biwakschachtel.

## Fragen mit Vorschlag

1. **Haken in alten Routen.** Wie viele in einer Route stecken, soll davon abhängen, wie viele in dieser Welt dort waren (Anfrage 53). Das ändert die Zahlen am Berg. Vorschlag: mit EICHEN-D machen und gleich nachmessen.
2. **Saison der anderen Teams.** Sie gilt neu nur in der Karriere, damit einzelne Touren gleich bleiben. Vorschlag: so lassen.
3. **Yaks durch enge Schluchten,** etwa zur Nanda Devi und zur Annapurna Nord. Das Konzept sagt dazu nichts, eingetragen sind Yaks als geschätzt. Vorschlag: so lassen, bis eine Karte dort gebaut wird.

## Gut zu wissen

- Das Spiel braucht in der Karriere mehr Arbeitsspeicher, 1,1 bis 1,6 GB statt 0,7 bis 0,9, weil die Berge offen bleiben. Dafür rechnen 300 Fahrten in einer Woche in 0,5 bis 1,1 statt 2 bis 3 Sekunden. Das Ziel von 0,5 wird also nicht immer erreicht.
- Die genaue Wertung ferner Touren (Anfrage 12) ist noch leer.
- Einige Seiten der Karriere gibt es noch nicht. Dort merkt der Spieler es bisher nur an Werten, Nachrichten und der Karte.


## Abnahme durch den Betreuer (26.12.2026)

Die 28 Prüfungen zu FIX-9 (Geschichte, Lernen, Abbruch, Berg und Welt, Tragtiere, Notfall) und die zehn zum Pendeln sind grün. Angenommen, alle drei Fragen wie vorgeschlagen, die Haken in alten Routen kommen mit EICHEN-D. Die Seite für den Anmarsch gehört zu Expeditionen und Seiten. Der Nachtrag wird für sich geprüft.

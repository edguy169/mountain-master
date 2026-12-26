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

# Nachtrag vom 26.12.2026, alte Fixseile und Zeit am Berg

| Punkt | Stand | Wo der Spieler es merkt | Prüfung |
|---|---|---|---|
| Alte Fixseile (Anfrage 68) | Fertig | Die Woche läuft nach zehn Jahren so schnell wie am Anfang | `AlteSeileTests` |
| Nächte bis oben | Fertig | Die Zahl der Nächte stimmt auf eine genau. Reicht das Essen nicht, sagt die eigene Figur es an der Möglichkeit | `ZeitBisObenTests` |
| Zeit an den Möglichkeiten | Fertig | Am Knopf steht nur der Schritt, darüber einmal die Zeit bis oben | `ZeitBisObenTests`, Bildschirmfotos |

## 1. Alte Fixseile

- **Ursache.** Dieselben Tage wurden bei jeder Expedition neu gerechnet und danach vergessen. Außerdem sah das Programm für jede Stunde Schnee und Wetter nach, auch wenn der Wurf so hoch war, dass gar nichts kommen konnte.
- **Jetzt** wird jeder Tag einmal gerechnet und gemerkt. Schnee und Wetter braucht es nur noch, wenn der Wurf überhaupt treffen könnte. Seile werden nicht früher weggenommen als bisher, das war nicht nötig.
- **Zeit.** Mit 500 Leuten dauerte ein Jahr hier am Anfang 37 und nach zehn Jahren 48 Sekunden. Jetzt sind es am Anfang rund 30 und am Ende rund 16.
- **Dieselbe Welt.** Ein ganzes Jahr alt und neu verglichen, alles gleich. Nur das Merken der Seile steht anders im Spielstand. Laden mitten in einer Expedition ändert nichts.
- Die Prüfung über 50 Jahre hätte mit der neuen Planung über 20 Minuten gedauert. Sie läuft jetzt mit 400 statt 1.000 Leuten in neun Minuten. Wie schnell 1.000 Leute laufen, misst weiter eine eigene Prüfung.

## 2. Nächte bis oben

- **Ursache.** Gerechnet wurde mit der Nacht an der Stelle, an der sie gerade im Seil hingen. Dort erholt man sich kaum, also kamen viele Nächte heraus. Rasten am Tag zählten gar nicht, und dass man nachts schläft, auch wenn die Kraft noch reicht, fehlte ebenfalls.
- **Jetzt** geht die Gruppe den Rest des Wegs in Gedanken durch, Stelle für Stelle, mit Rasten, Dunkelheit und dem Schlafplatz, den sie dann erreicht hat.

| Route | Daneben vorher | Daneben jetzt | Höchstens eine Nacht daneben |
|---|---|---|---|
| The Nose | 1,9 Nächte | 0,4 | 95 % |
| Eiger-Nordwand, Können 6 | 0,8 | 0,6 | 90 % |
| Eiger-Nordwand, Können 7 | 0,4 | 0,3 | 97 % |
| Eiger-Nordwand, Können 8 | 0,3 | 0,2 | 99 % |
| Mittellegigrat | 0,4 | 0,3 | 92 % |

Der Spieler selbst an The Nose, sechs Touren mit starken Leuten, liegt im Mittel 0,1 Nächte daneben.

**Viele Nächte können trotzdem richtig sein.** Eine geprüfte Tour stand mit einem Anfänger (Fels 4, Kraft 19 von 100) am selben Pendel, angezeigt wurden 8 Nächte. Ich habe das weitergespielt. Nach dreieinhalb Tagen hatten sie rund die Hälfte und noch 3 bis 4 Nächte vor sich.

## 3. Zeit an den Möglichkeiten

- Über den Möglichkeiten steht etwa „About 18 hours, a night to the top“, am Knopf „about an hour“, auch auf Deutsch. Die Stunden sind reine Kletterzeit, Rasten und Nächte stecken in den Nächten.
- Beim Umkehren steht, wie lange es bis unten dauert, denn das ist der ganze Schritt.
- **Pendeln dauert zu zweit 50 statt 20 Minuten.** So steht es im Konzept (P346). 20 Minuten ablassen, 10 Minuten je Versuch und 20 Minuten für jeden, der nachkommt.
- Die Probe der Oberfläche fand den Knopf für die einzelne Tour nicht mehr, seit oben „Neue Karriere“ steht. Das ist behoben.

## Neu gemessen

10.000 Touren je Berg, auf den Karten vom Abend des 26.12. mit den neuen Linien aus KARTEN-E. „Davor“ ist der Stand direkt vor diesem Umbau.

| Berg | Oben nach EICHEN-C | Davor | Jetzt | Tote nach EICHEN-C | Davor | Jetzt | Ziel |
|---|---|---|---|---|---|---|---|
| The Nose | 64 % | 63 % | 57 % | 0,13 | 0,10 | 0,15 (Schwankung 0,03) | 50 bis 65 %, höchstens 0,15, bleibt erreicht |
| Matterhorn | 69 % | 69 % | 69 % | 0,16 | 0,14 | 0,13 | 0,2 Tote, bleibt erreicht |
| Eiger, Westflanke | 58 % | 57 % | 57 % | 0,43 | 0,43 | 0,47 (Schwankung 0,05) | war offen |
| Mittellegigrat | 91 % | 91 % | 91 % | 0,34 | 0,37 | 0,37 (Schwankung 0,04) | war knapp offen |
| Nordwand, Können 6 | 17 % | 16 % | 17 % | 5,77 | 5,83 | 5,98 (Schwankung 0,19) | war offen |
| Nordwand, Können 7 | 59 % | 57 % | 60 % | 3,85 | 3,73 | 4,03 (Schwankung 0,15) | war offen |
| Nordwand, Können 8 | 86 % | 86 % | 86 % | 3,33 | 3,35 | 3,31 | war offen |

**Was sich verschoben hat und warum.** An keiner Zahl wurde gedreht.
- An The Nose kommen 6 von 100 Teams weniger hinauf, das liegt näher an echt (55 %). In 600 verglichenen Touren kehrten 39 statt 19 Teams zur ausgemachten Umkehrzeit um, fast alle auf rund 2.070 m, zwei Stunden unter dem Rand. Die alte Regel macht morgens eine Umkehrzeit aus, sobald sie es an diesem Tag hinauf und hinunter schaffen könnten. Weil sie jetzt anders rasten und schlafen, stehen mehr Teams morgens schon so weit oben, dass das zutrifft. Die Regel selbst habe ich nicht angefasst, siehe Frage 3.
- In der Nordwand mit Können 7 kommen 3 von 100 Teams mehr hinauf als direkt davor und 1 mehr als nach EICHEN-C. Vorher sah eine Rast so aus, als brächte sie nichts. Jetzt rasten sie rechtzeitig, und seltener geht jemandem die Kraft aus.

## Fragen mit Vorschlag

1. **Pendeln.** Soll am Knopf die Zeit für die ganze Seilschaft stehen (50 Minuten) oder nur für den Ersten (30 Minuten)? Vorschlag: für alle, so lange ist man wirklich beschäftigt.
2. **Nordwand mit Können 7** bleibt bei 60 statt 40 % und damit offen. Vorschlag: mit dem Rest von EICHEN-D, wenn die Karten berichtigt sind.
3. **Umkehrzeit in großen Wänden.** Zwei Stunden unter dem Rand kehren manche um zehn Uhr morgens um, obwohl sie Essen haben und in der Wand schlafen können. Vorschlag: In Wänden, in denen man schlafen kann, gilt keine Umkehrzeit. Das kommt mit dem Rest von EICHEN-D, weil sich dabei die Zahl an The Nose ändert.

## Prüfungen

Der eine Gesamtlauf dauerte 42 Minuten. Was dabei rot war und von mir kam, ist behoben und einzeln nachgeprüft. Nach den Korrekturen liefen nur noch die betroffenen Prüfungen, kein zweiter Gesamtlauf.

**Dabei gefunden und behoben**
- Rief ein Bote aus der Hütte an und verunglückte danach selbst, brach das Spiel ab. Der Anruf gilt jetzt trotzdem.
- Lud man eine einzelne Tour, während eine Karriere offen war, bekamen die Leute Übung aus der Karriere mit.
- Im Spielstand stand bei Fixseilen, wie oft jemand nachgesehen hatte. Jetzt steht dort nur, was mit dem Seil passiert ist.
- Wer wartet und dadurch nicht früher oben ist, wartet nicht mehr. Sonst wären langsame Teams morgens eine Stunde am Fuß geblieben.

**Drei Prüfungen angepasst**
- An der Engstelle und bei den Fragen an The Nose werden 12 statt 4 Touren gezählt, sonst entscheidet der Zufall. Verlangt wird dasselbe.
- Das Gewicht einer Rolle bei der Abstimmung wird an ausgeruhten Leuten gemessen, nicht an erschöpften nach der Tour.

**Noch rot, nicht von hier**
- `KindheitSeitenTests.Alle_sieben_Regionen` und `NachtraegeTests.Eine_Gegend_vom_Blatt`, beide schon vorher.
- Vier Vergleiche mit den alten Rechenvorlagen (Entscheiden, Körper, Lagerplan, Leiten). Sie waren schon nach EICHEN-C rot, weil die Vorlagen die geeichten Regeln nicht kennen. Vorschlag: Vorlagen anpassen, sobald EICHEN-D fertig ist.

## Abnahme des Nachtrags (Betreuer, 26.12.2026)

Angenommen. Nachgeprüft wurden neun Gruppen von Prüfungen (52 Prüfungen), alle grün, dazu das Bild vom Pendel. Fragen 1 und 2 wie vorgeschlagen. Frage 3 gilt nur, wenn die Gruppe Schlafzeug und Essen für die Nacht dabeihat und das Wetter hält.

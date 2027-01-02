# Nachkontrolle World Mode, Prüfer 5B (eigene Funde aus BERICHT_REDWM_1)

**ZWISCHENBERICHT, Stand 02.01.2027 abends. Es wird weiter geprüft.**

Geprüfter Stand: Spiel main `0c7563da`, Karten `8b56c7a2`. Für F4 und die Gegenprobe zu N1 bis N4 zusätzlich Spiel `4f747c7f`, Karten `4bcf4848`. Nur geprüft, nichts geändert.
Nachgestellt über die echte Oberfläche ohne 3D, mit frischen Figuren und den alten Spielständen.

## Neue Funde

| Nr | Schwere | Was passiert | Nachstellen |
|---|---|---|---|
| N1 | A | Spielstände mit laufender Expedition am Chimborazo laden nach dem Kartenwechsel nicht mehr („The saved game is damaged“). Mit den alten Karten laden sie. Meldung im Kern: „Gleich viele Felder“ (Linie.Versetzt). | `stand_haengt_heimgehen.json` oder `stand_chimborazo_basislager.json` mit den neuen Karten laden |
| N2 | A | Beim eigenen Tod am Meru tut „Next“ im Bericht nichts mehr, das Spiel bleibt dort hängen, auch nach Neustart. Im Kern: Fehler in FernthemaKarte.cs (NeueRoute). Der alte Stand des Spiels kam zum Endbild. | `s7_vor.json` laden, 1 Tag, Next |
| N3 | A | Wer in der Fremde bleibt, zahlt die Wochenmiete mit jedem weiteren Bleiben ein Mal mehr. Gemessen in den Buchungen: Juli 1973 33 Mal „Wohnen 44 M“ statt 4 bis 5 Mal, im Herbst 1966 6 Mal 37 M in einer Woche. Das Konto läuft leer, „You have no money left and have to go home“ steht dann mehrfach hintereinander. | Nach einer Tour „Stay here“, von dort die nächste Tour, wieder „Stay here“, Geld ansehen. Ursache gelesen: PlanungSpieler.cs Zeile 18 beginnt bei jedem Bleiben eine neue Wochenabrechnung |
| N4 | C | Auf dem Knopf steht „Yes, take {wer} along“ statt des Namens. Ursache gelesen: Expeditionen/Leiter.cs Zeile 73 gibt den Namen nicht mit. | Eigene Expedition planen, für die Geld fehlt, bis ein Gast angeboten wird |
| N5 | C | Auf der Routenseite steht in Englisch ein deutsches Datum („31. August 1874“). | Dufourspitze, Route von der Margheritahütte ansehen |
| N6 | A | Bei der zweiten Weigerung gegen eine Staatsfahrt steht auf dem Knopf nur „Das kostet dich einen Monatslohn“, man fliegt aber aus dem Kader und die Karriere ist vorbei. Nur später erzeugte Fragen warnen davor, schon wartende nicht. | Kirgisische Figur, Deutsch, Januar 1963: Shkhara ablehnen, dann Janga ablehnen |
| N7 | B | Nach dem Rauswurf kommt keine Meldung. Danach kommt noch die Frage „Möchtest du jemanden kennenlernen?“, die Startseite sagt „Du hast nichts geplant“ ohne Zeitknöpfe, das Endbild sagt „hast du mit dem Klettern aufgehört“. | Wie N6 |

N1 bis N4 stehen auch im Stand `4f747c7f` noch so da (N3 und N4 dort an der Programmstelle gelesen).

## Ergebnis je Nummer (bisher)

| Nr | Ergebnis | Wie nachgestellt |
|---|---|---|
| F1 | behoben | Alte Todesstände laden, Bericht, Next, Endbild. Nach neuem Tod Programm abgeschossen, beim Laden nicht wieder lebend. Antwort auf der Familienseite bleibt nach Abschießen erhalten |
| F2 | behoben | Hängende Expedition mit alten Karten: Bericht, Next, Heimreise (neue Karten siehe N1) |
| F3 | behoben | Gerlachspitze „Buy it, 370 M“, Konto sinkt genau um 370 |
| F4 | behoben | Georgier und Kirgise werden vor jeder Staatsfahrt gefragt, der Slowake bekam in 1,5 Jahren keine ungefragte Fahrt. Nebenbei: „Du fährst ins Sommerlager“ steht schon vor der Antwort im Tagebuch (C), dazu N6 und N7 |
| F5 | behoben | In der Karriere: „Arrange a tour together“ fragt erst mit Berg, Tag, Dauer und Lohnverlust |
| F6 | behoben | Erstes Treffen fragt, was man unternimmt. Bei späteren Treffen fragt das Spiel nicht, man plant sie in der Woche |
| F7 | behoben | Abgelehntes Zusammenziehen und Kind nennen den Grund |
| F8 | behoben | Kindheit bis Erwachsen: Tagebuch nennt den neu gesetzten Beruf und Wochenplan |
| F10 | behoben | Profi mit fast leerem Konto: „Look for work“ öffnet die Liste der Berufe |
| F12 | behoben | Eiger: Planung und Reiseseite nennen dieselben Kosten |
| F13 | behoben | Trennung und Wechsel zum Profi zeigen die Geldfolgen vor dem Ja |
| F14 | teilweise | Warnung beim Planen da. In der Einladung und auf der Reiseseite am Berg fehlt sie, erst am Berg steht sie (B) |
| F16 | behoben | Todesbericht nennt nur den eigenen Tod richtig |
| F17 | behoben, ein Rest | Frischer Tod an der Jungfrau: Bericht, Lebenslauf und Endbild nennen denselben Tag. Nur bei Ständen, deren Todesbericht noch offen war, steht „You died on“ im Tagebuch einen Tag später (C) |
| F20 | behoben | Erste eigene Tour: nach dem Umpacken geht „Start climb“ |
| F21 | behoben | In Kindheit und Karriere kein „the the“ |
| F22 | behoben | Auto auf der Wohnungsseite: Knopf grau mit „Not enough money.“ |
| F23 | teilweise | Im Bericht steht weiter „Route · the normal route“, obwohl der Titel die Route nennt (Ľadový štít, Watzmann, Hochkalter). Eiger Route mit deutschem Namen in Englisch (C) |
| F26 | **nicht behoben** | Dufourspitze von der Margheritahütte, Start 4.554 m, Bericht „Highest point 4,541 m“. Außerdem in zwei Kindheitstouren höchster Punkt unter einer angezeigten Höhe (2.368 statt 2.394, 2.300 statt 2.342) (C) |
| F28 | behoben | Am Fuß der Dru hat die Startseite den Knopf „To the trip“ |
| F29 | behoben | Kredit ablehnen nennt den Grund (beim Profi ohne Lohn spricht der Satz trotzdem vom Lohn) |
| F30 | behoben | Endbild: größte Touren ohne den Todesberg ohne Gipfel |
| F31 | behoben | Endbild mit Geburtsjahr |
| F32 | behoben | Talentschritt erklärt Talent, Schwerpunkt und Punkte |
| F33 | **nicht behoben** bei vorhandenen Ständen | Verheiratete haben sonntags weiter „Meeting someone“, auch nach einer Woche (B) |
| F34 | behoben | Tagebuch nennt, von wem |
| F35 | behoben | Kleines Kind: Knopf grau mit Grund |
| F36 | behoben | Gipfeltag: 1 Tag, 1 Woche und „Until something happens“ fragen jedes Mal |
| F37 | **neu kaputt** | „Look“ bei Wohnung oder Haus zeigt gar nichts, man kann kein Zuhause mehr kaufen (A). Ursache gelesen: seiten_welt.js Zeile 52 zeigt den Teil „kauf“ nicht an |
| F38 | behoben | „Weather · from the radio“ |
| F40 | behoben | Denali: im Spielstand das Essen im Basislager auf null gesetzt, die Expedition endet am selben Tag. Gegenprobe mit Essen läuft weiter. Der Bericht nennt nur „No way to go on“, nicht das Essen (C) |
| F41 | behoben | Nach „Random talent“ geht „Done“, sonst steht der Grund daneben |
| F42 | behoben | Frischer Tod: der Tod ist der letzte Satz im Tourtagebuch, richtiger Tag (Lebenstagebuch siehe F17) |
| F43 | teilweise | Basislager hat eine Höhe. „About 7 hours to the top“ gegen „About 8 hours“, „You still have 7,530 m to go“ an einem 5.500er (C) |
| F44 | behoben | Kein Angebot mehr, etwas zu kaufen, das man hat |
| F45 | Inhalt behoben, **neu kaputt** | Beim Verkauf steht, was vom Kredit bleibt, aber mit „M M“. Auch auf der Arbeitsseite und in weiteren Sätzen „M M“, Englisch und Deutsch (C) |
| F46 | behoben | Allrounder heißt gut in allem |
| V2, V4 | V4 behoben | Umkehrzeit am Gipfeltag wird gefragt. V2 noch offen |

## Noch offen

F9, F11, F15, F18, F19, F24, F25, F27, F39 zweiter Teil, V2, V3, Gegenproben auf Deutsch.

## Nebenbei gesehen

- Eine lange Karriere von 1963 bis 1974 (35 Touren) lief ohne Absturz, wenn das Spiel zwischendurch neu gestartet wurde. In einem Stück wuchs der Speicher auf über 4 GB, dann wurde das Programm vom Rechner beendet.

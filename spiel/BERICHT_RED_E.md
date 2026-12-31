# RED-E Einschaltprüfung (programmiert, aber nie eingeschaltet)

Stand 31.12.2026. Gemessen auf Stand 57d4d59. Nichts wurde repariert.

## Das Wichtigste

Mehrere Regeln sind fertig programmiert und in der RED-K Liste als „Stimmt“ geführt, werden im laufenden Spiel aber von niemandem aufgerufen. Es ist dasselbe Muster wie beim Funk.

## Wie gemessen wurde

* Rund 1.900 ganze Spiele über die Oberfläche (Touren und Expeditionen, davon 100 am Everest, jede der 316 Karten, 160 Abenteuer, rund 50 Kindheiten), dazu Läufe der Karrierewelt ohne Spieler. Ein Messprogramm hat mitgezählt, welche Zeile je lief.
* Was nie lief, wurde danach einzeln nachgesehen, ob es selten ist oder gar nicht angeschlossen. Gemeldet wird unten nur, was nirgends im Spiel aufgerufen wird, oder wofür es keinen Knopf gibt.
* Der automatische Spieler klickt zufällig. „Selten gelaufen“ ist deshalb kein Fund.
* Gemessen wurde ohne die Oberfläche im Fenster selbst (Klicks gingen direkt an den Spielkern). Was die Knöpfe bewirken, ist nicht für jeden einzeln verglichen.

Schwere: A Absturz oder klar falsches Ergebnis, B Regel fehlt im Spiel, C klein. Aufwand: klein (anschließen), mittel (anschließen mit Knopf und Text), groß.

## Funde, in vorgeschlagener Reihenfolge

| Nr | Was der Spieler nicht bekommt | Schwere | Aufwand | Nachweis |
|---|---|---|---|---|
| E1 | Wer im Sturm ganz oben im Zelt festsitzt, verliert nicht die besondere Kraft dafür (ab 7.000 m, Liste K335 „Stimmt“). Es wirkt nur die gewöhnliche Auszehrung, das Rasten bringt sogar etwas. | B | klein | `Koerperregeln.SitzeFest` und `FestsitzenKostet` (kern/Koerper, Zeile 336 und 346), kein Aufrufer. Konzept P61 |
| E2 | Ein Schreck oder Schock, der in einem dringenden Moment kommt, wird zurückgestellt und kommt dann nie (K873 „Stimmt“). | B | klein | `Gemuet.Nachholen` (kern/Entscheiden/Gemuet.cs 190), kein Aufrufer. Gestellt wird in Zeile 175 |
| E3 | Einen Auftrag des Leiters abzulehnen hat keine Folgen. Der Knopf „Stay here today“ setzt nur auf Ruhen (K680, P68 „ohne Grund wie egoistisch“). | B | klein | `Expedition.LehntAb` (kern/Leiten/ExpeditionMorgen.cs 282) ohne Aufrufer, Knopf in SpielwerteExpedition.cs 112 |
| E4 | Im Vorbeigehen lernt niemand etwas über Gefahren und Schwierigkeiten (K164, P221 „Stimmt“). | B | klein bis mittel | `Lernen.Vorbeigehen` (kern/Welt/Lernen.cs 58), kein Aufrufer |
| E5 | Kein Knopf, um einem anderen Last abzunehmen. | C | klein | `Bergtour.NimmLastAb` (kern/Entscheiden/BergtourHelfen.cs 77), kein Aufrufer. Die Frage, wann, steht schon offen bei S4e |
| E6 | Als Mitglied kann man nicht heimgehen (K708 „Stimmt“). | B | mittel | `Expedition.GehHeim` (kern/Leiten/ExpeditionLager.cs 223), kein Aufrufer, kein Knopf |
| E7 | Ob die eigene Figur eine Krankheit verschweigt, entscheidet das Spiel. Laut P175 entscheidet der Spieler selbst. | B | mittel | ExpeditionMorgen.cs 77, die eigene Figur läuft durch dieselbe Rechnung wie alle |
| E8 | Beim Planen kann man nicht wählen, worum es einem geht (Gipfel, Route, beides, egal). In der einzelnen Tour ist es immer „groß“. | B | mittel | Konzept P183 (Zeile 3447), SpielkernTour.cs 44, keine Zeile auf der Zielseite |
| E9 | Lager selbst setzen und die Reserve selbst bestimmen geht nicht. | B | groß | Konzept Zeile 3465 und 3735, keine Wahl in irgendeiner Seite |
| E10 | Expeditionen haben keinen Anmarsch und keinen Rückmarsch. Alles dafür ist gebaut und in S4e als „fertig“ gemeldet, das Spiel ruft es nie auf. | B | groß | `BeginneAnmarsch`, `BeginneRueckmarsch`, `MarschTag` (kern/Leiten/SpielkernExpedition.cs ab 72) und die ganze Datei Marsch.cs, 0 Zeilen gelaufen |
| E11 | Eine Gruppe ohne Chef plant nicht gemeinsam (P179, P182). | B | mittel | Klasse `Gruppenplan` (kern/Leiten/Gruppenplan.cs) wird nirgends erzeugt |

### Zu E10 braucht es eine Entscheidung

Der Bauplan (S4.7) und der Auftrag S4_2 verlangen Anmarsch und Rückmarsch. In der RED-K Liste steht dagegen oben, die Tour beginne im Prototyp am Ausgangspunkt. Vorschlag: für diese Version so lassen, den Anmarsch als eigenen Auftrag vormerken und in der Liste als „gebaut, nicht angeschlossen“ führen.

## Karriere

Die Oberfläche endet nach der Kindheit. Alles danach (Beruf, Geld, Beziehungen, Ruhm, Planung, weitere Spielstände) sieht der Spieler nie, obwohl ein großer Teil davon in der Welt ohne Spieler läuft. Der World Mode ist pausiert, deshalb kein Einzelfund. Dort gelten auch die offenen Funde aus RED4-K. Aufwand groß. Kern: `KarriereNachKindheit` und `KarriereVomBerg` haben keinen Aufrufer.

## Funk und Wetterbericht

Baut S4e, inzwischen hochgeladen (Stand f2bee0c). Nicht nachgeprüft.

## Kleinere oder unsichere Stellen (nur Verdacht, nicht zu Ende geprüft)

* `Fixseile.Beschaedige` und `BessereAus` haben keinen Aufrufer. Ob Steinschlag an Fixseilen anders abgedeckt ist (K103), ist offen.
* `Leiterregeln.ZweitesZiel` (geht sich noch ein zweites Ziel aus) wird nie gefragt. Es gibt daneben die Suche nach einem kleineren Ziel, die läuft.
* `Linienplaner.DurchDieWand` (P225, Vorschläge durch eine gewünschte Wand) wird nie aufgerufen.
* `Umplanen.Aenderungen` (in welcher Reihenfolge ein Plan geändert wird) wird nie aufgerufen.
* `Lagerbuch.LegeAb` und `BaueAb`, `Sauerstoff.LeereWeg` ohne Aufrufer.
* Schalter, die gelesen und im Spiel nie gesetzt werden: `Expedition.Notruf` (Vorspulen hält nicht wegen eines Notrufs an), `DarfAuch` (kleineres Ziel nur bei kleinen Bergen, wartet auf das Leben zuhause), `BohrhakenAmStand` (Wertung kennt Haken am Stand nie), `MitHochtraegern` (in Tourwertung.cs gelesen, nie gesetzt).

## Beim Messen nebenbei aufgefallen (kein RED-E, nicht nachgeprüft)

* Nach dem Laden stand einmal im Bericht „The Nose, free“ statt „The Nose“ (oder umgekehrt), und einmal standen auf der Expeditionsseite die Leute anders da. Zufallsspiele 10138 und 20077 mit meinem veränderten Spieler.
* Der Testspieler im Projekt (`ganze`) kennt die Seiten Route und Linie nicht und bricht dort ab. Ein großer Teil langer Expeditionen wird damit heute nie zu Ende getestet. Vorschlag: nachziehen, Aufwand klein.

## Folge für die RED-K Liste

K164, K335, K680, K708 und K873 stehen dort als „Stimmt“, wirken aber nicht. Künftig sollte „Stimmt“ nur gelten, wenn die Stelle in einem ganzen Spiel auch läuft.

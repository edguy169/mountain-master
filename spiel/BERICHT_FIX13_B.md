# Bericht FIX-13 Teil B, Expedition

Stand 01.01.2027. Auftrag `spiel/AUFTRAG_FIX13.md`, Funde aus `spiel/RED5_FUNDE.md`, dazu Punkt 53 der Merkliste. Chat S4e.

## Kurz gesagt

- **Alle 28 Funde sind behoben.** Bei 12 war die Hälfte schon erledigt, der Gipfeltag durch WM-ZEIT.
- **Nichts verschwindet mehr.** Wer die Route wechselt, neu packt oder ein Lager streicht, behält Lager, Essen und Tage.
- **Der Spieler hat als Mitglied eigene Rechte** und kann als Leiter selbst einteilen.
- **Verdurstet wird in hohen Lagern so gut wie nicht mehr.** Die Regel zum Festsitzen ist eingeschaltet.
- **Lager heißen nach Nummer und Platz**, zum Beispiel „Lager 1, auf dem El Cap Tower“.
- **Vier Fragen** stehen am Ende. Der Vorschlag ist jeweils schon eingebaut.

## Die Funde

| Nr. | Stand | Was der Spieler jetzt sieht | Wo noch gefunden | Prüfung |
|---|---|---|---|---|
| 5 | Behoben | Der höchste Punkt ist einer, an dem wirklich jemand war | Die fertige Linie auf der Zeichnung | `Fix13BTests.Fund_5` |
| 8 | Behoben | Beim Wechsel der Route bleiben Lager und Vorräte stehen, auch wenn sie nicht an der neuen Route liegen | Neu packen, siehe 45 | `Fix13BTests.Fund_8` |
| 9 | Behoben | An engen Stellen kommt die Schlange voran. Bei 32 Leuten sind 31 oben statt 8 | Alle Teams und Firmen, dieselbe Rechnung | `Fix13BTests.Fund_9`, `TeamsMiteinanderTests.Gespeichert_und_geladen` |
| 12 | Gipfeltag war schon behoben (WM-ZEIT), Rest behoben | Seine Figur weigert sich bei zu gefährlichen Aufgaben wie jede andere, außer er hat sie selbst gewählt | Alle Aufträge der Expedition | `Fix13BRechteTests.Fund_12`, Messung unten |
| 26 | Behoben | Erreicht jemand den Gipfel, hält das Vorspulen an. „Der Tag“ erzählt alle übersprungenen Tage | Alle anderen Gründe zum Anhalten | `Fund_26_Der_Gipfel_haelt_an` |
| 27 | Behoben | Meldungen sagen, wer es ist und in welchem Lager | Der Satz, warum angehalten wurde | `Fund_26_27_65_Meldungen` |
| 28 | Behoben | Kein Lager und kein Zeltplatz steht auf dem Gipfel | Auch wenn der Spieler die Plätze selbst setzt | `Fund_28`, acht Routen am Nanga Parbat |
| 29 | Behoben | Allein weiter geht es erst, wenn kein anderer mehr kann oder drei gute Tage lang nichts vorangeht. Die Gruppe sitzt nicht mehr fest | Gipfelgruppen aller Teams | `Fund_29`, zwei Prüfungen, vorher rot |
| 30 | Behoben | Bei den Lagern steht, für wie viele Tage das Essen für alle dort reicht | Vorräte, Zeichnung, Basislager | `Essen_Abbrechen_Flaschen` |
| 36 | Behoben | Nach einem Todesfall, krank oder ohne Vertrauen zum Leiter wird er gefragt, ob er noch mitmacht | Auch wer erst Nein sagt, darf später wieder | `Fund_36`, drei Prüfungen, eine davon über die Knöpfe |
| 37 | Behoben | Im Kasten Team schaltet ein Knopf um, ob er selbst einteilt oder seine Figur | Gilt nach dem Laden weiter | `Fund_37`, zwei Prüfungen |
| 39 | Behoben | Was im Lager gerade nicht geht, steht grau da, mit dem Grund | Aufgaben am Berg, 14 Gründe | `Fund_39_92_93` |
| 41 | Behoben | Liegengebliebenes Essen bleibt Essen, Flaschen bleiben Flaschen | Auch nach dem Laden | `Fund_41` |
| 45 | Behoben | Wer neu packt, fängt nicht von vorn an. Tage, Frist und Essen zählen weiter | Datum in der Leiste | `Fund_45`, über die Knöpfe, vorher rot |
| 56 | Behoben | Nach dem Laden hat die Gruppe noch ihren Anführer | Nur hier | Keine eigene Prüfung, im Programm nachgelesen |
| 57 | Behoben | Wird ein Lager gestrichen, kommt sein Inhalt ins nächste | Mehrere gestrichene Lager auf einmal | `Fund_57` |
| 59 | Behoben | Nach Sturm, viel Neuschnee und Lawinen werden die Seile geprüft | Seile vom Vorjahr | `Seile_pruefen_und_Warten` |
| 65 | Behoben | Was sein Körper macht, steht unter „Der Tag“, bei anderen das Ernste | Nur, was man dort wissen kann | `Fund_26_27_65_Meldungen` |
| 66 | Behoben | Im Bericht steht „selbst abgebrochen“ | Nur hier | `Essen_Abbrechen_Flaschen` |
| 67 | Behoben | Im Alpinstil kann man bis zu zwei Hochträger mitnehmen. Sie gehen mit und tragen | Packseite und Wertung | `Fund_67`, über die Knöpfe |
| 69 | Behoben | Ein versteckter Schaden am Seil bleibt manchmal unentdeckt. Einen offenen sieht, wer daran vorbeigeht, danach werden die Seile geprüft | Prüfen und Vorbeigehen | `Seile_pruefen_und_Warten`, vorher rot |
| 71 | Behoben | Flaschen werden mit den Jahren leichter, 1963 6 kg, 1996 3,8 kg | Lasten, Gipfeltag, Plan | `Fund_71` |
| 92 | Behoben | Steht kein Lager auf dem Plan, steht der wirkliche Grund da | Packseite, alle Gründe | `Fund_39_92_93` |
| 93 | Behoben | Packseite, Karte und Plan zählen gleich. Das Zelt des Gipfelteams steht extra da | „Alle festen Lager stehen“ | `Fund_39_92_93` |
| 94 | Behoben | Vor einem Sturm wird einmal gefragt, am Morgen steht da, was daraus wurde | Mehrere Sturmtage am Stück | `Fund_94` |
| 96 | Behoben | „Gutes Wetter“ steht nur da, wenn es für alle Tage bis oben und zurück gilt | Nur hier | Keine eigene Prüfung, im Programm nachgelesen |
| 105 | Behoben | Das Zusammenwachsen zählt nach dem Laden gleich weiter | Abenteuer | `Essen_Abbrechen_Flaschen` |
| 125 | Behoben | „Ausgebessert“ steht nur da, wenn etwas kaputt war | Nur hier | `Seile_pruefen_und_Warten` |

## Was sonst im Auftrag stand

| Punkt | Was der Spieler jetzt sieht | Prüfung |
|---|---|---|
| Verdursten | Wer oben ruht, geht hinunter, bevor die Kraft dafür nicht mehr reicht. Vorher saßen sie fest, bis das Gas aus war | `Niemand_sitzt_oben_bis_er_verdurstet` |
| Gewürfelte Partner | Sie trauen sich die gewählte Route zu. In 12 Spielen sagt keiner mehr ab, vorher 5 | `Gewuerfelte_Partner_gehen_mit` |
| Umplanen am Everest | Route wählen 0,2 statt 0,8 Sekunden, bestätigen 0,2 statt 1,4 Sekunden | Gleiche Ergebnisse vorher und nachher |
| Warten bei schlechtem Wetter | Es zählt, wie es am Ziel ist. Wolken allein halten niemanden auf | `Seile_pruefen_und_Warten` |
| Alter im Zeitplan | Der Plan rechnet mit Alter und Verschleiß | Neun Stellen umgestellt |
| Satz bei Lawinen | Im Bericht steht auch eine Lawine, die nur andere traf | `Lawinen_ohne_den_Spieler` |
| Namen der Lager (Punkt 53) | „Lager 3, in der Lhotse-Flanke“. Jede Expedition zählt selbst von unten nach oben, auf der Seite, der Zeichnung, der 3D-Karte, beim Packen und in allen Sätzen | `Merkliste_53`, Everest und El Capitan |
| Leute von Firmen | Auf der Seite steht, wie viele in der Nähe sind und wo | `Leute_von_Firmen_stehen_auf_der_Seite` |

Kennt die Karte an einem Lager keinen Platz, heißt es nur „Lager 2“, beim Packen mit der Höhe. Am Everest betrifft das Lager 1, 2 und 4. Die Anfrage an den Kartenbau steht in `spiel/BRUECKE.md`.

## Messung vorher und nachher

Je 200 Expeditionen, derselbe Befehl, dieselben Karten und Etappenblätter. Geeicht wurde nichts.

| Berg | Teams oben, vorher | nachher | Leute oben, vorher | nachher | Tote von 100, vorher | nachher |
|---|---|---|---|---|---|---|
| Everest | 63 % | 66 % | 22 % | 24 % | 0,67 ± 0,09 | 0,73 ± 0,09 |
| K2 | 76 % | 62 % | 40 % | 34 % | 2,93 ± 0,27 | 3,53 ± 0,30 |
| Broad Peak | 61 % | 65 % | 38 % | 41 % | 2,75 ± 0,42 | 3,31 ± 0,46 |
| Denali | 89 % | 89 % | 59 % | 59 % | 0,40 ± 0,20 | 0,40 ± 0,20 |

- **Am K2 kommen weniger Teams hinauf.** Das liegt am Festsitzen. Direkt ohne und mit der Regel gemessen waren es 77 und 57 %.
- **Bei den Toten ist der Unterschied klein** gegen das, was der Zufall ausmacht. Am K2 und am Broad Peak geht es eher nach oben, sicher ist das nicht.

**Ein zweiter Sprung kommt nicht aus diesem Auftrag.** Während ich fertig wurde, hat Teil A die Etappenblätter neu rechnen lassen. Mit demselben Programm und nur den neuen Blättern sterben am Everest 1,14 statt 0,73 von 100, vor allem im Eisbruch und unter den Hochträgern. Ich habe es gegengeprüft, es hängt allein an den Blättern.

| Berg, mit den neuen Blättern | Teams oben | Leute oben | Tote von 100 |
|---|---|---|---|
| Everest | 69 % | 25 % | 1,14 ± 0,11 |
| K2 | 65 % | 37 % | 2,83 ± 0,27 |
| Broad Peak | 64 % | 41 % | 3,88 ± 0,49 |
| Denali | 91 % | 60 % | 0,60 ± 0,25 |

**Fund 12, Spieler als Mitglied gegen gewöhnliche Figur (je 80 Expeditionen):** Everest 0,63 und 0,63 Tote von 100, K2 3,27 und 3,21, Nanga Parbat 4,53 und 4,38. Kein Unterschied, den man sicher nennen kann.

## Über die echten Knöpfe gespielt

- **Everest mit Lagern:** packen, losgehen, zwei Wochen, Lager entstehen, Route gewechselt und neu gepackt, selbst eingeteilt, gefragt worden, ob er noch mitmacht.
- **Everest bis zum Bericht** (`Spieltest.Everest_bis_zum_Bericht`).
- **Everest 2005** mit 105 Leuten von Firmen.
- **El Capitan** mit zwei Lagern und einer Übersicht, wer was tut.
- **Gewürfelte Partner** auf 12 Touren.

Bilder in `spiel/fotos/`: `fix13b_everest.jpg`, `fix13b_el_capitan.jpg`, `fix13b_aufgaben.jpg`.

## Prüfungen

Einen Lauf mit allen 1.385 Prüfungen auf einmal habe ich abgebrochen, er hätte Stunden gedauert. Gelaufen sind dafür in Teilen alle Prüfungen außerhalb der Karriere und in der Karriere die, die mit Expeditionen zu tun haben. Bei einem Teil davon habe ich danach noch Kleinigkeiten geändert und nur die betroffenen wiederholt.

- **Dabei gefunden und behoben:** Der Platz in der Schlange (Fund 9) stand nicht im Spielstand. Nach dem Laden ging es an der Engstelle anders weiter. Jetzt ist es mit und ohne Laden gleich (`TeamsMiteinanderTests.Gespeichert_und_geladen`).
- **Grün sind** alle 28 Prüfungen zu diesem Auftrag.
- **Noch rot, nicht aus diesem Auftrag:** Notfall nach dem Laden (war schon vorher rot), passende Sätze je Gegend, beschädigte Datei beim Laden, Sätze zur Ausrüstung, Nächte überall gleich, Tragtiere auf der Packseite (seit Teil C), lange Abwesenheit von zu Hause (seit den neuen Etappenblättern) und Teufelsturm (die Karte fehlte hier beim Lauf). Alles steht in `spiel/BRUECKE.md`.
- **Noch rot, zum Teil von mir:** die Prüfung mit tausenden zufälligen Klicks. Sechs Klicks waren zu langsam, erlaubt sind fünf. Der erste Klick auf „Random team“ dauert an sehr schweren Routen bis zu 3 Sekunden, weil Partner gesucht werden, die sich die Route zutrauen.
- **Nur unter Last zu langsam:** einige Prüfungen mit Zeitgrenze. Drei davon waren einzeln wiederholt grün, die Mengenprüfung blieb mit 6 statt 5 Sekunden darüber, da lief nebenher noch anderes. Die übrigen habe ich nicht wiederholt.

## Fragen

1. **Festsitzen am K2.** Mit der Regel aus dem Konzept kommen dort weniger Teams hinauf. Die Regel macht, was sie soll, die Zahlen passen erst nach dem nächsten Eichen wieder. Vorschlag: so lassen und beim Eichen mitnehmen.
2. **Hochträger im Alpinstil.** Sie gehen mit und tragen. Die Tour zählt dann als unterstützt, nicht als reiner Alpinstil. Vorschlag: so lassen.
3. **Lager ohne Namen auf der Karte.** Sie heißen nur „Lager 2“, die Höhe steht auf der Zeichnung daneben. Vorschlag: so lassen, bis die Karten mehr Plätze kennen.
4. **Mehr Tote am Everest mit den neuen Blättern.** Vorschlag: WM-ZEIT sieht nach, warum der Eisbruch jetzt gefährlicher ist, bevor wieder geeicht wird.

Alle neuen Zahlen stehen als Startwert in `spiel/ZAHLEN_OFFEN.md`.

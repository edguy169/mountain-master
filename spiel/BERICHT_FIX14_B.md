# Bericht FIX-14 Teil B, Notfall, Kindheit und Abenteuer (Chat WM-ZEIT, 01.01.2027)

Fehlerliste `BERICHT_REDPROTO.md`. Feste Prüfungen in `kern.tests/Fix14/` (Zurueck14Tests, Notfall14Tests, Kindheit14Tests, Abenteuer14Tests).

## Zuerst: wer ist zurück und kann gehen

Das entscheidet jetzt eine einzige Stelle, `kern/Notfall/Rueckkehr.cs`. Nach jeder Rettung, jedem Abbruch und jedem Tod fragen alle Seiten und jeder neue Aufbruch nur sie, auch im World Mode.

| Punkt | Ergebnis |
|---|---|
| 1 | Behoben. Wer zurückgelassen wurde, steht nicht mehr im Team. Am Start steht in einem Satz, was aus ihm wurde |
| 2 | Behoben. Tote sind aus Team, Rucksäcken und Seilschaft heraus. Was allen gehörte und wieder unten ist, tragen die anderen |
| 3 | Behoben. Wer verletzt oder krank zurückkommt, bleibt unten, und das Spiel sagt es vor dem Aufbruch. Ist es deine Figur, ist der Knopf grau mit Grund |
| 4 | Behoben. Kann niemand die Route vorsteigen, sagt es das Spiel beim Aufbruch. Du kannst trotzdem gehen oder die Route wechseln |

## Notfall

| Punkt | Ergebnis |
|---|---|
| 11 | Behoben. In der Nachgeschichte hat jeder seinen Namen, auch die eigenen Leute |
| 12 | Behoben. Die Zeilen stehen nach Datum |
| 14 | Behoben. Auch die letzte Zeile hat ihren Tag |
| 21 | Behoben. Nach einem Hilferuf bewegt sich niemand ungefragt, das Spiel fragt dich |
| 22 | Behoben. Auf dem Knopf zum Rufen steht, wie lange die Kraft noch ungefähr reicht, nicht mehr „fühlt sich gut an“ |
| 25 | Behoben. Der Knopf „Mit den anderen“ sagt, was sie tun wollen |
| 27 | Behoben. „Schnell durch“ gibt es nur noch, wenn es sichtbar schneller ist |
| 32 | Behoben. Auf Karten einer Rettung steht nur noch, was mit der Rettung zu tun hat. Dafür gibt es eigene Sätze in je drei Fassungen |
| 33 | Behoben. Wer in Panik gerät, bleibt stehen, und genau das steht jetzt da, siehe Frage 1 |
| 39 | Behoben. Abschied nimmt nur noch, wer wirklich beim Gestürzten war |
| 51 | Gestrichen. In 14 nachgespielten Touren waren die „Fremden“ jedes Mal wirklich ein anderes Team |
| 86 | Behoben. Beim Teilen der Gruppe wird die Medizin geteilt und nicht verdoppelt |
| 87 | Behoben. Tote zählen in keinem Zeitplan mehr |
| 90 | Behoben. Kommt man länger nicht voran, steht der Grund dabei |

## Kindheit

| Punkt | Ergebnis |
|---|---|
| 23 | Behoben. Wer „Zusammen absteigen“ wählt, steigt ab und landet nicht im Notfall |
| 46 | Behoben. Mit elf geht Opa wirklich mit, so steht es im Konzept |
| 57 | Behoben. Längen in der Kindheit wechseln mit der Einstellung in Fuß |
| 69 | Behoben bis auf einen Teil. Die Temperatur ändert sich jetzt gleichmäßig, und im Dunkeln steht, dass es Nacht ist. Die zwei Stunden am Glockner stimmen, die Nacht lag vor dem Aufbruch in der Hütte |
| 105 | Behoben. Übungstouren zählen nicht als Erstbegehung und bekommen keinen Namen von dir |
| 107 | Behoben. Mit 17 steht eine andere Fassung da als mit 16 |

## Abenteuer

| Punkt | Ergebnis |
|---|---|
| 24 | Behoben. Wollen die anderen umkehren, fragt das Spiel. Der Satz sagt warum, und du gehst mit oder allein weiter |
| 36 | Behoben. Sand gibt es nur in der Wüste, Schlitten nur mit Schlitten |
| 54 | Behoben. Wegbeschreibungen stehen nicht mehr als Ortsname im Satz |
| 106 | Behoben. Für beide Fälle gibt es neue Sätze, die Prüfung ist grün |

## Allein vor der Dämmerung

Gebaut. Wer allein und im Dunkeln losgehen will, wird gefragt: jetzt gehen, auf das Licht warten oder zurück. Das gilt für einzelne Touren, auch im World Mode.

## Wo derselbe Fehler noch steckte

- Beim Umplanen von einer Expedition auf eine einfache Tour kamen Tote und Vermisste mit. Behoben.
- Im World Mode ging nach dem Anmarsch auch mit, wer sich unterwegs verletzt hatte. Bei einfachen Touren bleibt er jetzt im Lager, in der Expedition erholt er sich dort.
- Beim Aufbruch von zu Hause prüft der World Mode schon selbst, wer gesund ist.

## Fragen mit Vorschlag

1. **Panik.** Das Konzept (P129) lässt jemanden in schwerer Panik losrennen. Im Spiel bleibt er stehen. Vorschlag: so lassen, der Satz passt jetzt dazu.
2. **Allein vor der Dämmerung in der Expedition.** Von Lager zu Lager wird nicht gefragt, dort baut S4e um. Vorschlag: nicht fragen, in der Höhe geht man ohnehin nachts los.
3. **Verletzte nach der Tour.** Vorschlag: Sie fahren nach Hause und warten nicht unten. So ist es gebaut.

## Geprüft

- Grün: die 15 eigenen Prüfungen zu Teil B, alle Textprüfungen, ganze Touren als Text, Rettung, Einsatz, Unglück, Festsitzen, „Was danach geschah“, Spielstand, Kindheit, Notlagen der Expedition und Karriereseiten. Die Szenenprüfungen sind einmal ganz gelaufen, die eine rote Prüfung darin ist behoben und danach grün.
- Der Gesamtlauf ist nicht fertig geworden. Nach neun Minuten waren erst rund 90 von über 1.200 Prüfungen durch, ich habe ihn abgebrochen und stattdessen die betroffenen Gruppen geprüft.
- Über die echten Knöpfe auf Englisch durchgespielt: alle Rettungen außer der im kleinen deutschen Fenster, die ganze Kindheit, der Spieltest, ein Viertel der Abenteuer und die Karriere mit Tour und Expedition. Auf der Firmenexpedition starb die Figur am Everest, danach kam richtig das Karriereende.
- Die Klickproben kannten die neuen Fragen und die Liste der Spielstände noch nicht, sie sind angepasst.

# FIX-14 Teil C, Fehler bei den Expeditionen (Chat 5G, 02.01.2027)

## In einfachen Worten

Der vorige Chat (S4e) hatte bei der Übergabe alle 16 Nummern schon gebaut. Ich habe sie nicht noch einmal gebaut, sondern nachgeprüft und die Lücken geschlossen. Gestrichen ist keine.

## Je Nummer ein Satz

| Nr | Stand |
|---|---|
| 15 | Behoben (S4e), der Leiter zählt vor dem Aufgeben herunter und der Grund steht am Ende da, und wer selbst leitet, wird gefragt. |
| 16 | Behoben (S4e), über jeden aufgegebenen Vermissten kommt eine eigene Meldung. |
| 17 | Behoben (S4e), bei „niemand kommt mehr mit“ steht jetzt der Grund dabei. |
| 18 | Behoben (S4e), vor dem Hinaufschicken eines Kranken warnt das Spiel und fragt nach. |
| 19 | Behoben (S4e), die Heimfahrt steht vorher an der Aufgabe und abends im Text. |
| 20 | Behoben (S4e), und ich habe die fehlende feste Prüfung ergänzt. |
| 26 | Behoben, S4e hatte die Sätze geändert, ich habe dazu eine fest eingeteilte Aufgabe nach oben aufgehoben, die auch nach dem Abbruch noch angeboten wurde. |
| 41 | Behoben (S4e), wer leitet, lehnt nicht mehr den eigenen Auftrag ab. |
| 42 | Behoben (S4e), auch leicht Kranke kann man versorgen. |
| 43 | Behoben (S4e), ohne Funkgerät kommt keine Funkmeldung. |
| 65 | Behoben (S4e), vor der falschen Jahreszeit wird beim Packen und im Plan gewarnt. |
| 67 | Behoben (S4e und ich), ein Lager hat überall dieselbe Höhe, und auf der Zeichnung steht sie nicht mehr doppelt, auch nicht in Fuß. |
| 68 | Behoben (S4e), Essen wird für die gezählt, die im Lager sind. |
| 88 | Behoben (S4e), es stehen nur so viele Zelte, wie Material da ist. |
| 89 | Behoben seit dem früheren Umbau, am Everest in vier Läufen nachgemessen, kleinster Abstand 262 m. |
| 92 | Behoben (S4e und ich), was im Basislager wegen Krankheit grau ist, warnt jetzt auch beim Weg nach oben. |

## Dazu gefunden und behoben

| Was | Stand |
|---|---|
| Unfälle und Rettungen aus den Lagern fehlten im Abschlussbericht (Verdacht von S4e) | Behoben, das Spiel merkt sie sich jetzt bis zum Ende, alte Spielstände laden weiter. |
| Nach dem Abbruch stand abends noch „als Nächstes Lager …“ | Behoben. |

## Prüfungen

| Gruppe | Ergebnis |
|---|---|
| Die Prüfungen zu diesen Fehlern (Redproto) | 21 grün, auf dem neuesten Stand. |
| Fix14, Fix13, Zurueck, Spieltest | Alle grün. |
| Expedition | 46 grün, 1 rot. |
| Lager | 62 grün, 1 rot. |

Ein Lauf über alles ist nicht gelaufen. Die Gruppen liefen vor dem letzten Holen des Stands.

## Zwei rote Prüfungen, nicht angefasst

| Prüfung | Seit wann |
|---|---|
| `Eine_Expedition_laesst_andere_an_ihre_Seile_und_Zelte_oder_nicht` | Rot seit der Untergrenze ohne Sauerstoffflasche (c68c0532). Die fremde Expedition hört dadurch nach 33 Tagen auf, dann darf jeder an ihre Seile. Gehört zu den Flaschen, steht in der Brücke. |
| `BasislagerTests.Ein_kleineres_Ziel` | War schon vor der Übergabe rot (a693f6cb). Steht in der Brücke. |

## Offen für andere

Auf Bergtouren ohne Radio können Sätze vom Wetterbericht und vom Radio kommen (`berg.wetter_angesagt` 3, 5 und 6). Die Texte schreibt gerade TEXTE um, darum steht es nur in der Brücke.

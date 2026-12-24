# Bericht S4b, Linien und Wert der Tour

Stand 24.12.2026. Auftrag in `spiel/AUFTRAG_S4.md`, Konzept v448.

## Kurz gesagt

Beide Pakete sind fertig, unter Linux geprüft und hochgeladen. Der eine Gesamtlauf am Ende hatte 254 Prüfungen ohne Fehler, alle Proben sind gleich, zusammen 109 Sekunden. Unter Windows ist nichts gelaufen.

| Paket | Stand | Geprüft mit |
|---|---|---|
| Linie (für S4a) | fertig, als Erstes hochgeladen | 3 Prüfungen, auch Speichern und Laden |
| S4.3 Neue Linien | fertig | 10 Prüfungen an El Capitan und Eiger. Ohne Haken findet der Planer Feld für Feld dieselben Linien wie die Wegsuche aus S1 |
| S4.5 Wert der Tour | fertig, der Teil für Achttausender nur an einem Ersatzberg geprüft | 16 Prüfungen. 27 Beispiele aus dem Konzept kommen auf einen halben Punkt genau heraus, dazu feste Touren an Eiger und El Capitan |

**Achttausender.** Die Karte vom Everest gibt es noch nicht. Flasche, Hochträger, Fixseile, Winter, andere Seite und die großen Preise sind deshalb am Eiger geprüft, der dafür als Everest zählt. Sobald die Karte da ist, noch einmal echt prüfen.

## S4.3, was geht

| Was | Wie |
|---|---|
| Strich ziehen | Wird zur Kette von Feldern. Zittern der Hand fällt weg. Lücken füllt der Kletterer in der Nähe, und das Stück ist markiert. Feld für Feld, zurück und weiterziehen gehen auch |
| Stellen zeigen | Bis zu drei der schwersten und drei der gefährlichsten, wie er sie sieht. Was er nie sah, gilt als unbekannt und nicht als schwer |
| Umwege | Bis zu zwei je Stelle, nur über Felder, die er kennt, mit seiner Meinung dazu |
| Vorschläge | Zwei oder drei Linien zum Gipfel oder durch eine bestimmte Wand, je mit Meinung. Wer nur weiß, was alle wissen, schlägt vor allem Bekanntes vor. Wer hingeschaut hat, findet Neues |
| Mit Haken | Sind Haken in der Packliste, zählt der Hakenwert. Ohne Haken weiß 1966 keiner mit Fels 3 einen Weg durch den El Capitan, mit Haken schon |
| Direttissima | Er sagt, wenn es durch die Wand noch keine gibt, und wenn es ohne viel Bohren nicht geht |
| Erkunden | Nennt die besten Aussichtsplätze für das Unbekannte, höchstens drei Tage hin und zurück |

### Zeiten (Linux, Eiger mit 748.514 Feldern)

| Was | Zeit | Grenze |
|---|---|---|
| Drei Linien vorschlagen, erstes Mal nach dem Start | 0,7 s | 1 s |
| Drei Linien vorschlagen, danach | 0,2 s | 1 s |
| Umwege um eine Stelle | höchstens 0,04 s | 0,2 s |
| Aus einem Strich eine Linie machen | 0,02 s | 0,2 s |
| Aussichtsplätze suchen | 0,4 s | 1 s |
| Wert der Tour für 40 Leute | unter 0,2 s | 0,2 s |

Beim Rechnen wird keine Datei gelesen oder geschrieben, das prüft ein Zähler. Im Spielstand stehen nur die Linien, die jemand gewählt hat. Vom Wert der Tour steht dort nichts.

### Wie gut ist die Suche

Sechs verschiedene Kletterer haben sich die Wand mit dem Fernglas angesehen und dann Linien gesucht, ohne dass jemand eine Route kannte. Gefunden heißt nach dem Konzept, weniger als 30 % der Felder sind anders.

| Wand | Echte Routen | Gefundene Linien | Echte gefunden | Auf der Route oder direkt daneben (ab 70 %) |
|---|---|---|---|---|
| El Capitan | 25 | 85 | 0 | 8 |
| Eiger-Nordwand | 18 | 129 | 0 | 5 |

- **Nach der strengen Regel findet sie keine.** Am nächsten kommen East Buttress (67 % gleich), West Buttress (65 %) und die Heckmair-Route von 1938 (63 %, mit Nachbarfeldern 86 %).
- **An den Augen liegt es nicht.** Einer, der jedes Feld genau kennt, findet auch keine. Seine Linien sind in der Zahl mitgezählt.
- **Woran es liegen kann.** In der Wand sind Nachbarfelder oft gleich schwer, dann ist es Zufall, welches sie nimmt. Echte Kletterer folgen Rissen, Rinnen und Graten.
- **Zu leicht ist nichts.** Keine Linie ist leichter als die leichteste echte Route. Am Eiger führen 11 über Stellen mit 9 oder 10, weil die Leute sie von unten für leichter hielten. Am El Capitan ist es eine.

Nichts daran ist gedreht. Noch einmal laufen lassen geht mit `blindprobe`.

## S4.5, was geht

- **Aus dem Tourverlauf** kommen Stufe, Art der Expedition, frei oder mit Haken, Rekorde, Überschreitung, große Preise, Ansehen und Ruhm, je Mensch nach seiner Rolle. Es zählt, was wirklich passiert ist, nie der Plan.
- **Wer scheitert**, bekommt einen Teil, wenn er höher kam als alle davor.
- **Beim Planen** gibt es eine Schätzung mit dem, was der Kletterer weiß, auch ob es als Winter zählt.
- **Für den Bericht** kommen fertige Zeilen auf Englisch und Deutsch.

| Tour zu zweit | Stufe | Wert | Im Konzept |
|---|---|---|---|
| Eiger-Nordwand 1966, frei | 6 | 70 | Stufe 8, Wert 210 |
| Eiger-Westflanke 1966 | 3 | 14 | nicht genannt |
| The Nose 1975, mit Haken | 8 | 210 | Stufe 6, Wert 70 |
| The Nose 1975, erste freie Begehung | 8 | 389 | Stufe 8, Wert 420 |

Die Rechnung ist dieselbe, die Stufen im Konzept waren geschätzt. Beides steht als L1 und L2 in `spiel/EICHEN.md`.

## Fragen mit Vorschlag

Gebaut ist jeweils die zweite Spalte, das Spiel läuft damit.

| Nr. | Worum es im Spiel geht | Jetzt gebaut | Vorschlag |
|---|---|---|---|
| 1 | **Rekorde nach 1962.** In den Karten steht nur, wann eine Route zum ersten Mal gemacht wurde. Wer als Erster allein, im Winter oder frei oben war, fehlt | Ab 50 geschätzten Seilschaften gilt eine Route als schon allein und im Winter gemacht. Frei gilt sie als offen, wenn die Ersten Haken nahmen. Wer 2010 die Nose frei klettert, bekommt also noch den Rekord von 1993 | Die Recherche trägt je bekannter Route drei Jahre nach: erste allein, erste im Winter, erste frei. Bis dahin so lassen |
| 2 | **Direttissima am Eiger.** Die echte Harlin-Route von 1966 weicht in der Karte 189 m ab, erlaubt sind 171 m. Sie zählt damit nicht als Direttissima, und die Japaner von 1969 bekommen den Zuschlag | Die Regel aus dem Konzept, ein Zehntel der Wandhöhe | Erledigt in Schritt 4d. Auf der neuen Karte sind es 166 m bei erlaubten 170 m, sie zählt als Direttissima |
| 3 | **Was sind neue Felder?** Eine Linie kann Stücke von mehreren bekannten Routen verbinden | Neu ist nur ein Feld, über das noch keine bekannte Route geht. Wer zwei alte Routen verbindet, hat keine neue gemacht | So lassen |
| 4 | **Routen, die unter dem Gipfel enden.** Am El Capitan hören alle am oberen Rand der Wand auf | Zu Ende geklettert zählt wie geschafft, auch ohne Gipfel | So lassen |
| 5 | **Die Suche trifft die echten Routen nicht genau** | Nichts gedreht | Nach dem neuen Bau der Karten noch einmal messen. Dann Risse, Rinnen und Grate etwas bevorzugen. Das Suchprogramm vom Kartenbau macht das bisher nur bei Graten (15 % günstiger) |

## Annahmen

Alle Zahlen dazu stehen in `daten/linien.json` und `daten/tourwert.json` und sind dort markiert.

**Linien**

- Ein Umweg verlässt die Linie höchstens 250 m vor der Stelle, zur Not 700 m, und ist mindestens einen halben Punkt leichter oder sicherer.
- Sieht jemand keine Risse, rechnet er mit kaum Rissen, und wo ihm die Wand wie eine 9 vorkommt, mit Bohrhaken.
- Wer durch eine Wand will, steigt im unteren Drittel ein und im oberen aus.
- Die Stunden bei einer Linie sind geschätzt, ohne Last und Pausen. Genau rechnet die Bewegung aus S3.
- Beim Vergleichen mit anderen Routen zählen nur Felder, auf denen man klettert. Ein Weg ohne Klettern ist nie eine neue Route.

**Wert der Tour**

- Berge, die im Startansehen fehlen, zählen nach ihrer Wichtigkeit in der Massivliste: 25 für bekannte, 10 für regionale, 5 für Nebengipfel. Die Jungfrau hat damit 25. Das gilt, bis die Bergwerte eingeordnet sind (A28).
- Wie gefährlich eine Linie ist, wird mit zwei Leuten mit Können 8 an einem guten Tag im Juli gerechnet.
- Eine Route unter Wert 7 gilt nach der zweiten Begehung als frei gemacht, auch wenn die Ersten Haken nahmen.
- In den Alpen und im Yosemite-Tal war auf jedem Gipfel schon jemand allein und im Winter.
- Fehlt bei einer Route das Jahr, bekommt niemand die erste Begehung geschenkt.
- Weltweit kommt jedes Jahr eine erste freie Begehung dazu. Der Zuschlag ist damit 1978 bei mal 2.
- Ab welchem Jahr die großen Preise weg sind, kommt aus bekannter Geschichte und ist nicht einzeln nachgelesen.
- Hochträger und Träger bekommen kein Ansehen, außer sie sind als Kletterer im Team.

## Was noch fehlt

- **Erster aus dem eigenen Land** (nur Everest) ist gerechnet, aber nicht angeschlossen. Welches Land schon oben war, steht in keiner Datei.
- **Für tot gehalten und zurück** (feste 300 Ruhm) kommt mit dem Notfall (S4.4).
- **Schnellste Zeit** zählt nur gegen Zeiten aus demselben Spiel, echte Bestzeiten gibt es in den Daten nicht.
- **Vermarktung** gibt es im Prototyp nicht, es zählt nur die Schlagzeile.

## Abweichungen von den Vorlagen

- `karte.py` und die Wegsuche aus S1 kennen keine Haken. Der neue Planer kennt sie.
- `ueberschreitung.py`, `ansehen_probe.py` und `ruhm_probe.py` stimmen mit dem Konzept überein. Ihre Werte stehen als feste Beispiele in den Prüfungen.
- `route_waehlen_probe.py` ist nicht übertragen. Darin geht es um Vorlieben und Kredit, das gehört zur Karriere.

## Für die anderen Chats

**S4a**

- `Spielkern.Linienbuch` hält die Linien der Tour, `Linie.Weg` gibt den Weg zum Klettern, `Linie.Stuecke(karte)` sagt, was für wen unbekannt ist.
- `Welt` hat auch eine `Linie`. Wer beide braucht, schreibt oben `using Linie = MountainMaster.Kern.Linien.Linie;`.
- **Wichtig:** `Wegsuche.Unterwegs` rechnet ohne Haken. Ein Umweg, der nur mit Haken geht, fehlt dort. `Spielkern.Linienplaner` kann es, `Bergbild.Suche` sucht auch von mitten in der Wand.
- `Spielkern.Tourwertung.Rechne(verlauf)` gibt den Wert der Tour. Dafür braucht der Verlauf die Stücke mit Feldern, Art, Fixseil, Flasche und Bohrhaken, die Gipfel mit Chef und die Rasten am Ausgangspunkt.

**S6**

- `Linienplaner.AusStrich`, `Tippe`, `Zuruecknehmen`, `Markiere`, `Umwege`, `Vorschlaege`, `DurchDieWand`, `WoErkunden` und `Beurteile` sind für die Seite zum Malen. Die Texte beginnen mit `linie.`.
- `Tourwertung.Schaetze` sagt beim Planen, was die Tour ungefähr wert ist. `Tourbericht.Zeilen` gibt die Zeilen für den Bericht, die Texte beginnen mit `wert.`.

## Wo was liegt

- `spiel/kern/Linien/` und `spiel/kern/Wert/`, Prüfungen in den gleichnamigen Ordnern unter `spiel/kern.tests/`.
- Nur diese Prüfungen: `kern.tests tests --filter Lini` und `--filter Wert`.
- Zum Ansehen: `kern.tests blindprobe`, `linien ORDNER` und `wert ORDNER JAHR`.

# Nachtrag S4.5b, Länge und Routen, die in der Wand enden (P340)

Stand 24.12.2026, Konzept v449. Fertig, unter Linux geprüft und hochgeladen. Der eine Gesamtlauf hatte 390 Prüfungen ohne Fehler, alle Proben sind gleich, zusammen knapp 4 Minuten. Unter Windows ist nichts gelaufen.

## Was jetzt gilt

| Regel | So gebaut | Prüfung in |
|---|---|---|
| Länge zählt mit | Höhenmeter vom Einstieg bis zum Ende, geteilt durch 500, höchstens 1. Gilt für Ansehen und Ruhm, große Preise bleiben ganz. Die 500 steht in `daten/tourwert.json` | `LaengeTests` |
| Erster auf einem Gipfel | Immer voller Wert, der Nächste anteilig | `LaengeTests` |
| Mehrere Gipfel in einem Zug | Die Länge zählt nur bis zum ersten, danach voll | `LaengeTests` |
| Ende in der Wand | Zählt als neue Route ohne Gipfel, wenn sie so geplant war, dort zu Ende geklettert ist und man dort abseilen kann | `LaengeTests` |
| Umkehren | Bleibt ein Versuch, auch wenn man zufällig am Ende einer kurzen Route umkehrt, die noch niemand gemacht hat | `LaengeTests` |
| Verlängern | Endet es wieder in der Wand, zählen nur die neuen Meter. Bis oben ist es eine eigene neue Route, auch wenn nur ein kurzes Stück fehlte | `LaengeTests` |
| Kurze Route in einer langen | Es zählt nur die lange. Das stimmte vorher nicht, wenn die kurze ganz in der langen steckt, und ist behoben | `LaengeTests` |
| Gemalte Linie | Darf in der Wand enden. Der Kletterer sagt, dass es keinen Gipfel gibt und dass man abseilt, oder dass dort nichts hält | `KurzeRoutenTests` |
| Vorschläge | Kurze Routen kommen dazu, wenn die ganze Wand zu schwer ist, er keinen Weg nach oben findet oder nur einen Tag hat | `KurzeRoutenTests` |

Kurze Routen vorschlagen dauert in der Eiger-Nordwand 0,08 bis 0,22 Sekunden, erlaubt ist 1 Sekunde.

## Probe an echten Routen

Zu zweit, frei, als neue Route.

| Route | Höhe | Stufe | Wert im Spiel | Im Konzept |
|---|---|---|---|---|
| Goldfinger | 108 m | 6 | 26 | 16 |
| Inferno | 140 m | 7 | 67 | 42 |
| Towering Inferno | 388 m | 7 | 186 | 116 |
| Eiger-Nordwand mit Stufe 8 wie im Konzept | 1.600 m | 8 | 630 | 630 |

- **Wadi Rum weicht ab.** Höhe und Stufe stimmen genau. Der Unterschied kommt nur vom Berg. Das Konzept rechnet in der Tabelle mit Bergwert 25, fürs Ansehen zählt ein Berg mit Bergwert 25 aber 40 (P317). Siehe Frage 1.
- **Eiger-Nordwand.** Die Rechnung bleibt bei 630, die Länge ändert dort nichts. Auf der neuen Karte kommt die Heckmair-Route aber nur auf Stufe 7, weil sie mit 2,0 % zu ungefährlich ist. Als neue Route wären das 420. Das lag schon vorher an der Gefahr und steht als L1 in `spiel/EICHEN.md`.
- **Die Karte erkennt echte kurze Routen.** Neben Goldfinger und Inferno enden auch Central Pillar of Frenzy, Stoner's Highway und Paradise Lost im Yosemite-Tal in der Wand, dazu am Eiger zum Beispiel Löcherspiel und Magic Mushroom.

## Geänderte Beispielwerte in alten Prüfungen

- Der Wanderweg auf den El Capitan bringt jetzt 0 statt 14. Er fängt 34 m höher an, als er aufhört.
- Sonst musste kein alter Wert geändert werden. Kurze Wege sind aber überall weniger wert als vorher, der Normalweg am Mönch zum Beispiel 2 statt 4 und Astroman frei 66 statt 222.

## Fragen mit Vorschlag

Alle drei sind am 24.12.2026 wie vorgeschlagen entschieden. Nr. 1 steht im Konzept, Nr. 2 und 3 sind mit S4.5c eingebaut.

| Nr. | Worum es im Spiel geht | Damals gebaut | Vorschlag |
|---|---|---|---|
| 1 | **Beispiele aus Wadi Rum.** Die Tabelle im Konzept nennt 16, 42 und 116, das Spiel rechnet 26, 67 und 186 | Mit 40 fürs Ansehen, wie bei jedem Berg mit Bergwert 25 | Die drei Zahlen im Konzept ändern, das Spiel bleibt so |
| 2 | **Verlängern kann weniger bringen als aufhören.** Wer eine 300 m hohe Route wiederholt und 20 m neu dranhängt, bekommt nur die 20 m. Hätte er am alten Ende aufgehört, wäre es mehr gewesen | Nur die neuen Meter, wie im Konzept. Auch die schwerste Stelle und die Gefahr zählen nur dort, sonst wären 20 leichte Meter über einer schweren Route viel wert | Er bekommt mindestens so viel wie für die Wiederholung der kurzen Route |
| 3 | **Großer Preis für kurze Routen.** Wer so schwer klettert wie noch niemand, bekommt 1.500 extra. Das geht jetzt auch auf einer Route von 224 m am El Capitan, die sonst 283 wert ist | Der Preis gilt auch dort, denn große Preise bleiben unverändert | Diesen Preis nur für Routen geben, die bis oben gehen |

## Annahmen

- **In der Wand** heißt, dieselbe Wand geht im Umkreis von 150 m noch mindestens 100 m höher und man kommt nicht gleich daneben heraus. Viele Routen der Karte enden ein paar Meter unter dem Rand, die zählen als oben.
- **Abseilen** geht bei guten und dünnen Rissen, im Eis, wo ein Stand steckt oder wo man Bohrhaken setzt. Das ist dieselbe Grenze wie beim Schlafplatz in der Wand (P123).
- **Einstieg** ist ohne Gipfel der Fuß der Wand, auf einen Gipfel die erste Kletterstelle. Der Weg dorthin zählt nie mit. Bei Routen der Karte gilt die Höhe aus der Karte.
- **Ein Stück einer bekannten Route** ist keine eigene Route und bringt nichts.
- **Rekorde für den ganzen Berg** (Winter, frei, allein) gibt es in der Wand nicht, nur die für die Route. Der Preis für eine Wand ohne Seil gilt auch nur bis oben.
- **Vorschläge** haben mindestens 50 m und passen bei einem Tag samt Abseilen in 10 Stunden.
- **Eigene neue Linien** merkt sich das Rekordbuch jetzt mit Verlauf. Wer sie wiederholt oder verlängert, hat keine ganz neue Route, auch wenn sie bei ihm anders heißt.

## Was die anderen Chats noch anschließen müssen

Der Teil „Touren am Berg und andere Kletterer“ ist mit S4.5c erledigt, siehe unten. Der Teil S6 ist noch offen.

**Touren am Berg und andere Kletterer** (S4a ist abgenommen, die Vorschläge für andere Kletterer passen zu S4d, der Rest braucht einen kleinen Nachtrag)

- `Tourverlauf.Ziellinie` muss beim Losgehen gesetzt sein, bisher macht das nur die Beispieltour. Ohne sie zählt keine eigene Route, die in der Wand endet. Die Linie muss dazu im `Linienbuch` stehen. Umplanen am Berg darf `Ziellinie` nicht ändern.
- Andere Kletterer bekommen kurze Routen mit `Vorschlaege(..., kurz: Kurz.WennZuSchwer)` oder `Kurz.NurEinTag`. Liegt der Start nicht am Fuß der Wand, gehört `wand:` dazu. Bei der Suche nach einem anderen Weg zum Gipfel bleibt es ohne.
- Am Ende einer solchen Linie müssen sie abseilen. Ob die Tour das schon kann, habe ich nicht geprüft.

**S6**

- `Bergansicht.Plane` nimmt eine Linie bisher nur an, wenn sie oben ankommt. `Linienplaner.Ende(linie, karte, wer)` sagt, wo sie aufhört und ob das geht.
- `SchlageVor` braucht dafür `kurz: Kurz.WennZuSchwer`, bei nur einem Tag Zeit `Kurz.NurEinTag`.
- Neue Texte sind `linie.kein_gipfel` und `linie.kein_stand`.

## Für die Prüfungen

- Wadi Rum liegt nur im Kartenprojekt. Die Prüfung findet die Karte, wenn `mountain-master-maps` neben diesem Projekt liegt oder `MM_KARTEN` dorthin zeigt. Fehlt sie, steht dort „fällt aus“, und sie zählt weder als grün noch als rot. Die Regeln selbst sind auch an El Capitan und Eiger geprüft.
- Nur diese Prüfungen: `--filter LaengeTests` und `--filter KurzeRouten`. Zum Ansehen: `kern.tests enden ORDNER` und `kern.tests kurze ORDNER ROUTE JAHR`.

# Zweiter Nachtrag S4.5c, Anschluss an die Touren

Stand 24.12.2026. Fertig, unter Linux geprüft und hochgeladen. Der eine Gesamtlauf hatte 404 Prüfungen ohne Fehler, alle Proben sind gleich, zusammen gut 4 Minuten. Danach kamen neue Stände von S4c, S4d und S6 dazu, damit sind nur die betroffenen Prüfungen noch einmal gelaufen, alle grün. Unter Windows ist nichts gelaufen.

## Was jetzt gilt

| Punkt | So gebaut | Prüfung in |
|---|---|---|
| Verlängern | Bringt mindestens so viel wie die Wiederholung der kurzen Route, bei Ansehen und Ruhm | `LaengeTests` |
| Großer Preis für den schwersten Grad | Nur für Routen bis oben | `LaengeTests` |
| Geplantes Ende | Steht fest, sobald die erste Gruppe losgeht. Eine eigene Linie kommt dabei ins `Linienbuch`. Umplanen am Berg ändert beides nicht | `WandendeTourTests` |
| Ende in der Wand | Alle seilen denselben Weg ab, bis sie unten sind. Das klappt auch nach Speichern und Laden mitten beim Abseilen | `WandendeTourTests` |
| Umweg auf dem Weg zum Ende | Abgeseilt wird dann über den wirklich gekletterten Weg. Das geplante Ende zählt trotzdem | Nicht eigens geprüft |
| Andere Kletterer | `Spielkern.KurzeRoutenFuer(...)`, siehe unten | `KurzeRoutenTests` |
| Geländehöhen | Gröbste Stufe mit 20 m oder feiner, bei Klettergärten die feinste | `HoehenTests` |

## Ganze Touren

- **Goldfinger zu zweit, 1985, Können 6.** 1,4 Stunden, davon 0,6 hinauf. Frei, Stufe 6, Wert 26 wie im Konzept. Beide sind wieder unten, hinunter ging es nur am Seil.
- **Central Pillar of Frenzy.** Läuft ebenfalls ganz durch, mit Speichern und Laden beim Abseilen.

## Höhenstufen je Karte

| Karte | Vorher | Jetzt |
|---|---|---|
| Eiger, Everest | 20 m | 20 m |
| Cotopaxi | nicht verglichen | 20 m |
| Whitney | nicht verglichen | 16 m |
| Yosemite | 8 m | 16 m |
| Wadi Rum | 5 m | 20 m |
| Fränkische Schweiz | 16 m | 2 m |

- In der Fränkischen Schweiz dauert das Laden der Höhen 0,1 Sekunden und braucht 106 MB. Feine Höhen gibt es dort nur um die Felsen, dazwischen nimmt das Spiel die nächste gröbere Stufe.
- Yosemite und Wadi Rum sind nach der Regel gröber als vorher. Das betrifft nur, was man von wo sieht.

## Was S4d aufruft

- `KurzeRoutenFuer(wer, wand, nurEinTag)` gibt kurze Routen für einen Kletterer, die höchste bekannte zuerst. Die Wand liefert `Linienplaner.WandVon(ziel)`. Bekannte kurze Routen kommen immer, neue nur, wenn ihm die ganze Wand zu schwer ist oder er nur einen Tag hat. Gemessen 0,01 bis 0,1 Sekunden.
- Los geht es mit `vorschlag.Linie.Weg(...)`.
- **Noch offen in `kern/Teams`.** Die Touren der anderen Teams entstehen in `SpielkernTeams.cs` an zwei Stellen, beim Losgehen und beim Laden. Dort fehlen `InDerWand = InDerWand, Eintragen = TrageLinieEin`. Ohne das seilen andere Teams am Ende einer kurzen Route nicht ab. Der Ordner gehört S4d, deshalb habe ich ihn nicht angefasst.

## Was S6 wissen muss

- `Bergansicht.Plane` nimmt eine Linie, die in der Wand endet, weiterhin nicht an, und `SchlageVor` fragt noch nicht nach kurzen Routen. Das steht oben im ersten Nachtrag und bleibt offen.
- Neu ist das Ereignis `berg.route_zu_ende` (Nr. 456) mit fünf englischen Sätzen. Es kommt am Ende einer Route in der Wand statt der Gipfelmeldung.

## Annahmen

- **Kleine Änderung im Ordner von S4e.** `Tourverlauf.Ziellinie` lässt sich jetzt auch nach dem Anlegen setzen, eine Zeile in `kern/Leiten`.
- **Das Ziel der ersten Gruppe gilt für die ganze Tour.** Gehen mehrere Gruppen verschiedene Linien, zählt nur bei der ersten ein Ende in der Wand als geplant.
- **El Capitan an einem Tag.** Am niedrigen Rand der Wand kommt ein Könner auch an einem Tag ganz durch. Er bekommt dort deshalb keine kurzen Routen, erst wer schwächer klettert.

Fragen gibt es keine.

## Für die Prüfungen

Nur diese: `--filter WandendeTour`, `--filter KurzeRouten`, `--filter LaengeTests` und `--filter HoehenTests`. Goldfinger braucht wie bisher das Kartenprojekt daneben.

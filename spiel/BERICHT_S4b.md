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

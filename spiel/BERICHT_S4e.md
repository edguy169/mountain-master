# Bericht S4e, Expedition

Stand 24.12.2026. Auftrag in `spiel/AUFTRAG_S4_2.md` (Teil S4e) samt Ergänzung „Beobachten und Erkunden“, Konzept v449.

## Kurz gesagt

Alles aus dem Auftrag ist gebaut, unter Linux geprüft und hochgeladen. Der eine Gesamtlauf am Ende hatte 446 Prüfungen in Ordnung und zwei Fehler, alle Proben sind gleich. Er dauerte knapp neun Minuten. Der eine kam von mir und ist behoben, ein neues Ereignis fehlte in der Liste der Szenen. Der andere kommt aus S5a und bleibt offen: Die Prüfung der Texte findet einen Text, den noch niemand benutzt (`szene.weiter`, „Weiter“). Wahrscheinlich ist er für einen Knopf gedacht, deshalb habe ich ihn nicht gelöscht. Dieselbe Prüfung versteht jetzt auch Schlüssel, von denen im Code nur der Anfang steht. Geprüft wurde auf dem Stand vor den letzten Uploads der anderen Chats. Unter Windows ist nichts gelaufen. Alles rechnet im Kern, in der Oberfläche ist davon noch nichts angeschlossen.

| Was | Stand | Geprüft mit |
|---|---|---|
| Anmarsch und Rückmarsch | fertig | Probe gleich mit der Vorlage, 80 Märsche Tag für Tag, Speichern mitten in einer Frage |
| Basislager, Arzt, Dauerliste, „Weiter, bis etwas passiert“ | fertig | Jede Tätigkeit einzeln, 757 übersprungene Tage |
| Beziehungen auf der Tour | fertig | Vertrauen vor und nach acht Expeditionen |
| Hochträger als Leute mit vier Stufen | fertig | Everest 1963 mit 20 angeheuerten |
| Zwei Speichermodi, Speichern nach jedem Tag und jeder Entscheidung | fertig | Dateien gezählt, danach mit einem neuen Spiel geladen |
| Abnutzung der Ausrüstung | fertig | Sechs ganze Expeditionen |
| Beobachten und Erkunden | fertig | Drei Prüfungen am Ersatzberg, zwei an der echten Eiger-Karte |
| Alle zwei Wochen nachrechnen (P342) | fertig | Vier allein am Everest, Spieler als Leiter, kleineres Ziel am Mönch |
| Everest mit der echten Karte | gerechnet | Je 30 Expeditionen mit sieben Teams |

## Was jetzt geht

### Anmarsch und Rückmarsch

- Die Wege kommen aus `daten/anmarsch.json`, mit Startort und Flugplatz je Jahr. Jeder Tag hat Wetter, Höhe, Kraft, Anpassen und Krankheit.
- Unterwegs streiken Träger, ein Weg ist weg, es stürmt am Pass, eine Last geht verloren, jemand wird krank, bleibt im Dorf oder muss zum Arzt.
- Leitet der Spieler, wird er gefragt. Sonst entscheidet der Leiter nach seinem Charakter.
- Wer zurückbleibt, kommt ein paar Tage später ins Basislager nach. Verlorene Lasten fehlen dort.
- Heim geht es schneller, mit Verletzten langsamer.

| Weg 1963 | Konzept | Im Spiel | Zwischenfälle je Marsch |
|---|---|---|---|
| Everest | 27 bis 29 Tage | meist 27 bis 28 | 2,6 |
| K2 | 18 bis 19 Tage | in der Mitte 18, meist 16 bis 20 | 2,4 |

### Im Basislager

- **Lage ansehen.** Lager, Vorräte, Wetter und Leute. Von oben weiß man nur, was gefunkt oder erzählt wurde. Mit Funk ist das im Schnitt 1,6 Tage alt, ohne 2,7.
- **13 Tätigkeiten.** Ausruhen, trainieren, kleine Tour, Fernglas, zuschauen, erkunden, reden, Mut machen, Streit klären, Kranke versorgen, flicken, schreiben, anderes Team besuchen. Geht etwas nicht, sagt das Spiel, warum.
- **Dauerliste.** Was der Spieler an ruhigen Tagen tut, ohne gefragt zu werden.
- **Weiter, bis etwas passiert.** Hält bei gutem Wetter, zurückgekehrten Gruppen, Aufträgen, Kranken, Notruf, knappem Essen, Fragen, Todesfall, verlorenem Lager, am Ende und wenn die Zeit nicht mehr reicht.
- **Arzt.** Er verbindet, schient, gibt Medizin und sagt, wer hinunter muss. Übergeht der Leiter das und es geht schief, nehmen es ihm der Kranke und die anderen übel.

### Beziehungen, Hochträger, Abnutzung, Speichern

- **Beziehungen.** Vertrauen und Sympathie gelten jetzt über alle Touren. Wer zusammen am Gipfel war, vertraut sich danach mit 70, alle anderen mit 63.
- **Hochträger.** Sie werden mit Namen, Stufe, Können, Charakter und Ausrüstung angeheuert, legen Seile und führen Trupps, wenn sie es können, und gehen am Ende heim. Stirbt einer, bekommt die Familie ihr Geld.
- **Abnutzung.** Je Expedition wird rund fünfmal etwas geflickt. Wem die Steigeisen kaputtgehen, der bekommt welche von einem, der sie nicht mehr braucht, sonst bleibt er unten.
- **Speichern.** Mit endgültigem Tod steht nach jedem Tag und jeder Entscheidung genau ein neuer Spielstand da, im freien Modus nie einer von selbst.

### Beobachten und Erkunden

| Was | Wie lange | Was es bringt |
|---|---|---|
| Fernglas | 1 Tag | Alles, was man von dort sieht, ist danach ziemlich sicher bekannt |
| Zuschauen | höchstens 14 Tage je Platz | Wie oft im Hang etwas abgeht. Die 14 Tage gelten am Stück oder verteilt |
| Erkundungstour | zu zweit, höchstens 3 Tage | Ein Tag Fernglas vom besten Aussichtsplatz. Wer sich noch anpassen muss, geht zuerst mit |

- **Im Basislager und in jedem Lager darüber.** Weiß der Leiter zu wenig über die Strecke zum nächsten Lager, baut noch keiner am Weg. Erst schaut einer, dann gehen zwei erkunden. Ist es zu gefährlich, schaut einer mehrere Tage zu.
- **Auf jeder Tour.** Am Ausgangspunkt geht es immer, unterwegs nur an einem sicheren Schlafplatz und mit genug Essen. Die Erkundungstour läuft Feld für Feld wie jede andere Tour.
- **Andere Kletterer** machen es von selbst, wenn ihnen mehr als ihre Grenze (5, 15 oder 30 %) unbekannt ist.
- **Weitererzählen.** Alles steht auf der eigenen Karte. Dem Leiter erzählt man es gleich, anderen beim Reden, immer eine Stufe unsicherer. Wer einen nicht mag, verrät nur, wo es lebensgefährlich ist.
- **Beispiel** an der Jungfrau, eine Ostrippe, die 1966 noch keiner kennt. Vorher waren 92 von 128 Feldern unbekannt, nach der Erkundungstour noch 21.

### Reicht die Zeit noch? (P342)

- Alle zwei Wochen schätzt der Leiter, wie viele Tage es noch braucht. Ein schwacher Leiter verschätzt sich dabei mehr.
- Reicht es nicht, sucht er einen kleineren Gipfel in der Nähe, sonst bricht er ab. Leitet der Spieler, hält das Spiel an, und er entscheidet.
- Als kleineres Ziel zählen Berge bis 6.000 m, höchstens 9 Stunden vom Basislager, denn die sind bei jeder Genehmigung dabei. Mindestens zwei müssen noch Kraft haben.
- An der Jungfrau geht es dann auf den Mönch. Am Everest findet er selten einen, der nah genug ist, dort wird meist abgebrochen (T7 in der Eichliste).

## Realistisch oder nicht

### Everest 1963, echte Karte, Südseite, je 30 Expeditionen, höchstens 75 Tage

| Team | Können | Mit Gipfel | Oben im Schnitt | Tote je 100 Leute | Mit Toten | Erster Gipfel | Wie es sonst endet |
|---|---|---|---|---|---|---|---|
| 19 Kletterer und 37 Hochträger | 8 | 90 % | 2,8 | 1,0 | 50 % | Tag 59 | Zeit um |
| 12 Kletterer und 20 Hochträger | 8 | 20 % | 0,4 | 0,8 | 17 % | Tag 72 | 22 von 30 brechen ab, weil die Zeit nicht reicht |
| Dasselbe | 6 | 0 % | 0 | 1,6 | 30 % | | Abbruch um Tag 56 |
| Dasselbe | 4 | 0 % | 0 | 1,5 | 33 % | | Abbruch um Tag 56 |
| 8 Kletterer und 4 Hochträger | 8 | 0 % | 0 | 1,1 | 13 % | | Abbruch um Tag 42 |
| Dasselbe | 6 | 0 % | 0 | 2,2 | 27 % | | Abbruch um Tag 42 |
| 4 Kletterer allein | 8 | 0 % | 0 | 2,5 | 10 % | | Abbruch um Tag 42 |

- **So groß wie das amerikanische Team von 1963** (19 Kletterer, 37 Hochträger) kommt fast jede Expedition hinauf, und bei jeder zweiten stirbt jemand. In echt standen sie nach 41 und 62 Tagen oben, und einer starb im Eisbruch.
- **Kleinere Teams** schaffen in 75 Tagen selten genug Lasten hinauf. Der Leiter merkt es jetzt nach 42 bis 56 Tagen.
- **Der erste Gipfel** kommt rund drei Wochen später, als der Leiter plant. Das steht als T3 in der Eichliste.

### Am ausgedachten Everest, je 60 Läufe, zum Vergleich mit S4a

| Team | Können | Mit Gipfel | In S4a | Tote je 100 Leute | Erster Gipfel |
|---|---|---|---|---|---|
| 12 Kletterer und 20 Hochträger | 8 | 83 % | 85 % | 0,5 | Tag 50 |
| Dasselbe | 6 | 48 % | 45 % | 1,4 | Tag 57 |
| Dasselbe | 4 | 0 % | 0 % | 0,8 | |
| 8 Kletterer und 4 Hochträger | 8 | 10 % | 60 % | 1,4 | Tag 75 |
| 4 Kletterer allein | 8 | 0 % | 2 % | 0,4 | |
| 7.200er zu viert | 6 | 97 % | 100 % | 1,3 | Tag 15 |
| 7.200er zu viert | 4 | 75 % | 70 % | 0,4 | Tag 19 |
| 6.500er zu zweit | 6 | 97 % | 92 % | 1,7 | Tag 18 |

8 Kletterer mit 4 Hochträgern kommen seltener hinauf, weil Hochträger jetzt echte Leute sind. Vier davon tragen weniger, als S4a angenommen hatte, und nur wer es kann, legt Seile.

## Tempo

| Was | Zeit |
|---|---|
| Ein Tag am Everest mit 56 Leuten auf der echten Karte | rund 0,02 s |
| Ein Tag samt Speichern (6 Leute am Eiger) | höchstens 0,22 s |
| Everest planen | 0,1 bis 0,2 s |
| Spielstand mit 56 Leuten am Everest | 202 KB |

Beim Rechnen wird keine Datei gelesen oder geschrieben. Geschrieben wird nur beim Speichern.

## Fragen mit Vorschlag

Das Spiel läuft mit der dritten Spalte.

| Nr. | Worum es im Spiel geht | Jetzt gebaut | Vorschlag |
|---|---|---|---|
| 1 | **Mehrere Tage zuschauen auf normalen Touren.** Der Spieler kann es überall. Andere Kletterer tun es bisher nur auf Expeditionen, vor einer Tour schauen sie einen Tag und gehen erkunden | Andere warten vor einer normalen Tour nicht tagelang | So lassen. Sie hätten sonst oft zwei Wochen Pause vor einer Wand, und im Konzept steht das nur bei Expeditionen |
| 2 | **Gut zusammengearbeitet** bringt +4 und +5, im Konzept steht aber nicht, wie oft das vorkommt | Es zählt noch nicht | Einmal je Woche für alle, die an mindestens drei Tagen im selben Trupp waren |
| 3 | **Wie viel Medizin liegt im Basislager?** | Eine Einheit je Person | So lassen, bis der Einkauf dazukommt. Dann zählt, was gekauft wurde |
| 4 | **Höhere Nachbarberge als kleineres Ziel.** Dafür braucht man eine eigene Genehmigung | Nur Berge bis 6.000 m | So lassen. Das Leben zuhause meldet später, ob es eine zweite Genehmigung gibt, der Anschluss ist da |

## Annahmen

**Marsch**

- Der Weg steigt gleichmäßig. Das Wetter ist das vom Berg, für die Täler gibt es kein eigenes.
- Gut angepasst heißt, dass alle so hoch angepasst sind, wie sie gerade schlafen. Nur dann fällt ein Ruhetag weg.
- Regenzeit ist, wenn es anderthalbmal so oft regnet wie im Jahresmittel. Im Himalaya sind das Juni bis September.
- Mit einem Kranken geht ein Träger zum Arzt mit, ohne Träger einer aus der Gruppe. Wer nachkommt, geht unter 4.000 m anderthalb Etappen am Tag.

**Basislager und Leute**

- Funk gibt es ab 8 Leuten, wenn niemand etwas anderes wählt.
- Wer im Lager arbeitet, ruht noch halb so lang wie einer, der frei hat. Eine kleine Tour dauert wenige Stunden und kostet wenig Kraft.
- Wer sich vor der Arbeit drückt, wird eine Woche lang nicht mehr gefragt.
- Von 20 Hochträgern sind 2 Spitzenleute und 6 sehr gut. Der Rest ist halb solide, halb einfach.
- Geplant wird für den Langsamsten. Gibt es für ihn keinen Weg mit Schlafplätzen, zählt der Nächstschnellere, und er selbst trägt nur, so weit er kommt.
- Zelte und Seile in den Lagern zählen nur als Gewicht. Einen eigenen Zustand haben nur Sachen, die jemand bei sich trägt.

**Beobachten und Nachrechnen**

- Bringen Fernglas und Erkundung nichts mehr, gehen sie trotzdem hinauf, denn den Rest sieht man erst unterwegs.
- Am Ausgangspunkt einer Tour isst man, was unten liegt, und nicht aus dem Rucksack.
- Erkunden andere Kletterer vor einer Tour, kostet das Tage, wird aber nicht Feld für Feld gerechnet.
- Dauert der Aufbau länger, als der Plan im schlechten Fall vorsah, geht eine kleinere Gruppe zum Gipfel, für die das reicht, was oben liegt.

Alle neuen Zahlen stehen in `daten/expedition.json` und `daten/beziehungen.json` und sind dort als Annahme markiert.

## Was noch fehlt

- **Oberfläche.** Marsch, Basislager, Beobachten und die Frage nach zwei Wochen brauchen Seiten (S6).
- **Andere Teams besuchen und Notrufe von außen.** Der Anschluss ist da, die Teams liefert S4d.
- **Schwere Tage** (zusammenwachsen oder Streit) zählen bisher nur auf Expeditionen, nicht auf normalen Touren.
- **Trainieren und Schreiben** werden gezählt. Was sie bringen, rechnet das Leben zuhause.

## Zum Nachsehen

In `spiel/`, nach dem Bauen: `everest --zahl 30` für die Tabelle oben, mit `--leute 19 --lang` Tag für Tag, mit `--unten --nr 1`, warum jemand im Basislager bleibt. Die Karte `massiv_01_everest` muss dafür in `mountain-master-maps` daneben liegen.

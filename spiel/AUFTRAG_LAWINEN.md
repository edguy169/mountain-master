# LAWINEN, Schnee, Lawinen und Erdbeben (31.12.2026, freigegeben)

Vom Auftraggeber angenommen am 31.12.2026 (Merkliste 44, 45, dazu Schneefenster und kleine Lawinen aus `ZAHLEN_OFFEN.md`). Teil 1 macht **S4c** (Expedition Mode), Teil 2 **WM-ZEIT**, Teil 3 **WM-LEUTE**. Alle Zahlen hier sind Startwerte zum Einbauen, geeicht wird danach in der Runde „Umwelt“. Sie stehen in `daten/`, nie im Code.

## Teil 1, Expedition Mode (Chat S4c, nach FIX-12)

Reihenfolge einhalten, nach jedem Schritt hochladen. Dateien: `kern/Welt`, `kern/Gefahren`, `kern/Bewegung`, `kern/Teams/Gemeinschaft.cs`, `daten/wetter.json`, `schnee.json`, `gefahren.json`, neu `erdbeben.json`. S4e arbeitet noch an `kern/Leiten` und `kern/Seiten`: dort nur anfassen, was unten genannt ist, vorher holen, klein halten, sofort hochladen.

### L1 Erdbeben, nur der Kalender (zuerst, World Mode wartet darauf)

Neu `kern/Welt/Erdbeben.cs` und `daten/erdbeben.json`. Eine reine Rechnung aus der Saat der Welt, wie beim Wetter: gleiche Saat, gleiche Beben, nichts wird gespeichert.

```
public enum Bebenstaerke { Mittel, Stark }
public readonly record struct Beben(string Grosswetterlage, DateOnly Tag, double Uhr, Bebenstaerke Staerke, bool Nachbeben);
public sealed class Erdbeben { IReadOnlyList<Beben> Zwischen(string grosswetterlage, DateOnly von, DateOnly bis); }
```

- Gewürfelt wird je Großwetterlage und Jahr mit eigenem Würfel (`beben|saat|lage|jahr`), Tag und Uhrzeit zufällig, auch nachts.
- Nach einem starken Beben kommen 3 Nachbeben der Stärke mittel, zufällig in den 17 Tagen danach (2015 am Everest: am nächsten Tag und nach 17 Tagen wieder).
- Keine echten Daten und keine echten Orte nachspielen.

| Gruppe | Stark, im Mittel alle | Mittel, im Mittel alle | Großwetterlagen |
| --- | --- | --- | --- |
| hoch | 60 Jahre | 12 Jahre | HIMALAYA_*, TIBET_HIMALAYA, KARAKORAM_*, HINDU_KUSH, PAMIR_*, TIEN_SHAN_*, HENGDUAN, TROPICAL_ANDES_*, CENTRAL_ANDES_WEST, CENTRAL_CHILE_ANDES, ALASKA_INTERIOR, NORTH_PACIFIC_MARITIME, JAPAN, RISHIRI, DAISEN, NZ_SOUTHERN_ALPS, NORTH_ISLAND_VOLCANOES, NEW_GUINEA, MEXICO_HIGHLANDS, CENTRAL_AMERICA |
| mittel | 200 Jahre | 40 Jahre | CAUCASUS, ALTAI, PACIFIC_NW, CALIFORNIA_SIERRA, JOSHUA_TREE, CANADA_COLUMBIA, MEDITERRANEAN_EUROPE, ALPS_SOUTHEAST, NORTH_AFRICA_ATLAS, ICELAND_NATL, EAST_AFRICA_*, KENYA_RIFT_VALLEY, ETHIOPIA, PATAGONIA, BARILOCHE_LAKE_DISTRICT |
| keine | nie | nie | alle übrigen, auch die übrigen Alpen |

Prüfungen: gleiche Saat gleich, Häufigkeit über 5.000 Jahre stimmt auf 10 %, in „keine“ nie eins, jede Großwetterlage steht in genau einer Gruppe.

### L2 Wenige große Schneefälle statt jeden zweiten Tag ein bisschen

Eine Schlechtwetterphase hat schon eine Stärke von 0 bis 1 (heute nur für den Wind). Dieselbe Stärke bestimmt jetzt auch den Schnee. Nur für Schnee, nicht für Regen, nicht für Gewitter und nicht für den leichten Monsunschnee in guten Phasen.

| Stärke der Phase | Anteil der Phasen | schlecht: Menge mal | schlecht: Chance mal | Sturm: Menge mal | Sturm: Chance mal |
| --- | --- | --- | --- | --- | --- |
| unter 0,5 | die Hälfte | 0,25 | 0,35 | 0,6 | 0,8 |
| 0,5 bis 0,85 | ein Drittel | 0,9 | 0,7 | 1 | 1 |
| ab 0,85 | etwa jede siebte | 3,75 | 1 | 2,3 | 1 |

- „Chance mal“: Ein Schritt, in dem es bisher schneit, bleibt nur mit dieser Chance ein Schneeschritt. Die Menge der übrigen wird durch die Chance geteilt, damit die Summe gleich bleibt. Eigener Würfel (`schneefall|saat|zone|tag|schritt`), damit Wind, Temperatur und alles andere bleiben, wie sie sind.
- Fällt der Schnee aus, ist es kein Niederschlag, aber bewölkt. Der Nebelwurf bleibt unverändert.
- Zuerst `verfahren/spiel/wetter.py`, dann `Wetter.cs`, wieder mit gleichen Würfeln und gleichem Ergebnis.
- Die Monatssumme je Zone bleibt gleich (höchstens 10 % Abweichung in 40 Jahren). Weicht eine Zone mehr ab, bekommt sie einen Ausgleich in den Daten.

Vorab durchgerechnet vom Betreuer (40 Jahre je Ort, `heute` und `neu`):

| Ort | Schnee im Monat | Tage mit Schnee | Pause ohne Schnee im Mittel | Tage in Pausen ab 5 Tagen | größter Fall in 3 Tagen, übliche Saison | alle 10 Jahre |
| --- | --- | --- | --- | --- | --- | --- |
| Baltoro 7.000 m, Juni bis August | 27, 26 cm | 49, 37 % | 2,8, 3,5 Tage | 16, 33 % | 8, 19 cm | 9, 26 cm |
| Khumbu 7.000 m, April und Mai | 25, 23 cm | 42, 31 % | 3,2, 4,1 Tage | 25, 42 % | 9, 15 cm | 13, 26 cm |
| Manaslu 6.500 m, September | 258, 252 cm | 84, 73 % | 1,4, 1,6 Tage | 0, 3 % | 71, 91 cm | 93, 165 cm |
| Berner Alpen 3.500 m, Winter | 131, 135 cm | 67, 56 % | 3,1, 3,1 Tage | 13, 21 % | 47, 68 cm | 58, 108 cm |
| Alaska 5.000 m, Mai und Juni | 81, 80 cm | 44, 32 % | 3,8, 4,4 Tage | 31, 45 % | 40, 54 cm | 60, 94 cm |

Offen für die Eichrunde, hier nichts daran drehen: Die Summe am Baltoro (27 cm im Monat) wirkt niedrig. Mit ihr gibt es auf 7.000 m auch nach dem Umbau nie die Stufe „groß“.

### L3 Schnee setzt sich nach Sonne

- Hang in der Sonne (Himmelsrichtung wie bei `weich.ab_uhr`), Luft über −10 Grad: Halbwertszeit 1 statt 1,5 Tage. Schatten und Kälte wie bisher (1,5 und 3 Tage).
- Am ersten sonnigen Tag nach mindestens 10 cm Schnee: ab der Uhrzeit, zu der der Hang weich wird, bis zum Abend sind Auslösen und Abgehen von selbst dreimal so wahrscheinlich. In der Nacht davor und danach nicht.
- Abwarten: Wer die Stufe eines Hangs auf seinem Weg richtig einschätzt (Risikoeinschätzung wie bisher), wartet, bis sie ihm niedrig genug ist. Reicht das Wetterfenster dafür nicht, entscheidet wie bisher seine Vorsicht gegen den Wunsch nach dem Gipfel. Dafür die vorhandene Entscheidung in `kern/Entscheiden` nutzen und nur den Grund „Schnee setzt sich“ dazugeben, keine neue Regel. Gilt für Spieler und alle anderen.

### L4 Kleine Lawinen

Neue Stufe unter „mäßig“, nur für von selbst kommende: `klein`. Sie macht den Hang nicht leer und ändert die Stufe nicht.

| Zahl | Startwert | Warum |
| --- | --- | --- |
| je Hang und Tag, normal | 1 zu 5.000 | etwa jeden zweiten Tag eine auf einer großen Flanke mit 2.400 Hängen |
| je Hang und Tag, bei 5 cm Neuschnee in 24 Stunden oder wenn die Sonne den Hang weich macht | 1 zu 500 | etwa fünf am Tag auf derselben Flanke, wie im Video vom Broad Peak |
| ab Steilheit | 35 Grad, mit Schnee ab 1 cm | flacher rutscht so wenig nicht |
| Auslauf | 35 Grad | bleibt bald liegen |
| trifft jemanden, der gesichert ist oder unter 45 Grad steht | nichts, nur Schreck und Schnee im Nacken | |
| trifft jemanden ungesichert ab 45 Grad | 10 % reißt es ihn mit, dann Sturz wie sonst | |
| Verletzung sonst | 2 % leicht, nie begraben | |

- Sie läuft vom Hang die steilste Linie hinunter, wie Steine. Dadurch sammeln sie sich von allein in Rinnen.
- Wer sie vom eigenen Standort aus sieht oder in 1.500 m Umkreis hört, bekommt höchstens zweimal am Tag eine Meldung. Je mehr er an einem Tag bemerkt, desto eher erkennt er die Gefahr (Anzeichen „frische Lawinen nebenan“, gibt es schon).
- Nicht alle Hänge jeden Tag würfeln. Je Flanke und Tag die Zahl ziehen, dann die Hänge dazu. Rechenzeit einer Expedition höchstens 3 % mehr.

### L5 Eine Lawine erfasst nur, wer darin steht

Heute trifft sie nah am Berg immer alle, einzeln gehend genau einen.

1. **Aufstellung.** Jeder hat einen Platz auf der Linie: zusammen 5 m Abstand, am Seil 10 m, neu „mit Abstand“ 50 m, einzeln wie bisher (nur einer im Hang).
2. **Wer sie auslöst.** Eine Chance je Querung wie bisher. Dann wird gezogen, wer es war: der Erste mit 60 %, sonst alle anderen gleich.
3. **Wo der Hang bricht.** Von dieser Stelle aus geht der Schnee nach oben und zur Seite mit. Oben: mäßig 10 m, groß 30 m, sehr groß 80 m. Zur Seite je: 20, 60 m, sehr groß der ganze Hang. Ruhig wie mäßig, aber die Hälfte.
4. **Wen sie erfasst.** Alle, die in dieser Fläche oder darunter stehen. Wer darüber ist, den Hang noch nicht betreten oder schon verlassen hat, bleibt stehen und kann suchen und graben (Regeln gibt es).
5. **Am Seil** zieht der Erfasste die Nächsten mit, außer sie sind an einem Stand, am Fixseil oder einem Haken fest. Dafür die vorhandene Regel für Mitreißen benutzen.
6. **Von oben** (von selbst oder von anderen losgetreten): dieselbe Fläche, Mitte der Bahn zufällig über die Aufstellung gelegt.
7. **Dritte Wahl „mit Abstand gehen“** zwischen zusammen und einzeln (`Vorgehen.Abstand`). Kostet je Hang die Zeit, bis der Letzte 50 m je Person nachgekommen ist. In der Entscheidung der Figuren: Stufe ruhig zusammen, mäßig mit Abstand, ab groß einzeln oder umkehren. Vorschau und Gefahr in `Unterwegs.cs` rechnen mit denselben Regeln.
8. **Merken.** Das Ereignis trägt: Stufe, Hang, wer vorn ging, wer sie auslöste, wer erfasst wurde, wer darüber stand, wer vorher gewarnt hat, wie sie gingen. Für Bericht, Texte, Schuld und Geschichten (P239).
9. **Expedition im Hintergrund** (`Leiten/ExpeditionTag.cs`, `Erwischt`) und ferne Touren: Statt „jeden Begleiter in der Hälfte der Fälle“ gilt mäßig 30 %, groß 50 %, sehr groß 80 %. Danach mit 2.000 nah gerechneten Lawinen vergleichen, weicht es um mehr als 10 Punkte ab, die gemessenen Werte eintragen. Wie oft es den Einzelnen trifft, ändert sich dadurch nicht.

### L6 Was ein Beben am Berg macht

In der Minute des Bebens bekommt jeder Hang, Eisabbruch und jede brüchige Wand auf der Karte einmal eine eigene Chance.

| | Mittel | Stark |
| --- | --- | --- |
| Hang geht ab: ruhig, mäßig, groß, sehr groß | 0,02, 0,2, 1,5, 4 % | 0,2, 2, 15, 40 % |
| Eisabbruch bricht | 1,5 % | 10 % |
| Steinschlag | so viel wie sonst an einem Tag | so viel wie sonst in 10 Tagen |
| Lawinen laufen aus wie | ihre Stufe | eine Stufe größer, also auch in sonst sichere Lager |
| ohne Seil im Fels ab 50 Grad: Sturz | 0,5 % | 3 % |

- Nur Hänge und Eisabbrüche ausrechnen, die jemanden, ein Lager oder Fixseile treffen können. Die übrigen nur zählen, für Meldung und Bild.
- Alle Teams am Berg spüren es zur selben Minute, auch das Basislager. Getroffene Lager und Seile verschwinden wie sonst, danach fehlen sie wirklich.
- Der Spieler wird gefragt, ob er weitergeht, wartet oder absteigt. Bei den anderen entscheidet der Leiter nach Vorsicht. Nach einem starken Beben bleibt höchstens jedes dritte Team am Berg.
- In der einzelnen Expedition gilt derselbe Kalender. Keine Vorwarnung, kein Hinweis vorher.

### L7 Anzeige

Zuletzt, wenn S4e mit Teil B fertig ist: die dritte Wahl „mit Abstand“, die Meldungen (kleine Lawine gesehen, gehört, abbekommen, Beben, Wahl nach dem Beben) und der Bericht mit den Angaben aus L5 Punkt 8. Nur Arbeitstexte, ein Satz je Fall, Deutsch und Englisch. Ist S4e noch nicht fertig, in STAND.md als „Bitte S4e“ eintragen und den Bericht abgeben.

### Vergleichsfälle

Als Prüfung nachgestellt mit fester Lage und je 2.000 Würfen. Im Spiel und in Dateinamen keine Namen und keine Jahreszahlen.

| Lage | Muss herauskommen |
| --- | --- |
| Fünf gehen am Morgen steigend durch einen Hang der Stufe groß auf 7.900 m, der dritte löst aus | Meist bleiben ein bis zwei stehen, alle fünf nur bei zusammen gehen und breitem Bruch |
| Zehn Leute und mehr unter einem Hang der Stufe sehr groß auf 6.600 m | Meist trifft es fast alle |
| Lager mit 45 Leuten unter einem Eisabbruch, mittleres Beben | Kommt selten, trifft dann fast das ganze Lager |
| Starkes Beben, Basislager 1 km neben den Bahnen | Stufe größer reicht manchmal bis dorthin, ohne Beben nie |
| Große Westflanke im Juni bis August | 1 bis 6 kleine am Tag, eine große höchstens alle paar Wochen |

### Abnahme

- Vorher und nachher gemessen, Everest Süd, K2 Abruzzi, Broad Peak, Annapurna Nord, Eiger-Nordwand und Mont Blanc: Gipfel, Tote, Tote durch Lawinen, Wartetage, Lawinen je Stufe. Zahlen in den Bericht, **nichts eichen**.
- Erwartet werden mehr gute Tage und mehr Tage der Stufen mäßig bis sehr groß. Steigen oder fallen die Toten an einem Berg um mehr als die Hälfte, steht es oben im Bericht.
- Alles bleibt nach Speichern und Laden gleich, auch mitten in einem Beben.
- Zwei Prüfungen sind schon vorher rot und gehören mit in Ordnung gebracht: `TeamTests.Die_genannten_Routen` (Mittellegigrat) und `FixTests.C4_Stunde_fuer_Stunde` (0,00001 Abweichung). Ursache suchen, nicht lockern.
- G1 berichtigt gerade Eis und Steinschlag am K2. Für „vorher“ und „nachher“ dieselbe Fassung der Karten nehmen.
- 30 eigene Stellen verdrehen, mindestens 26 müssen auffallen.
- Nur betroffene Prüfungen, ein Gesamtlauf am Ende. Alte Prüfungen, die nur wegen des neuen Schnees andere Zahlen haben, mit Begründung anpassen, nicht lockern.
- Bericht `spiel/BERICHT_LAWINEN.md`.

## Teil 2, World Mode Expeditionen (Chat WM-ZEIT, letzter Punkt von Thema 5)

Braucht `Erdbeben.Zwischen` aus L1. Nur lesen, `kern/Welt` bleibt tabu. Fehlt sie noch, alles andere zuerst.

1. **Ferne Teams.** Trifft ein Beben eine Gegend, in der gerade Touren laufen, werden sie an diesem Tag gerechnet. Zusätzliche Chance zu sterben, einmal je Person oberhalb des Basislagers: mittel 0,2 %, stark 2 %, im Basislager unter Eis oder Lawinenhängen ein Viertel davon. Ganze Teams trifft es oft gemeinsam, wie bei L5 Punkt 9.
2. **Saison.** Stark: zwei von drei Teams brechen ab, nach Vorsicht des Leiters. Vier Wochen lang fährt niemand Neues in die Gegend, wer schon unterwegs ist, entscheidet. Der Anmarsch dauert acht Wochen lang doppelt so lang.
3. **Rettung.** Zehn Tage lang ist ein Hubschrauber dort viermal seltener frei, weil in den Tälern gerettet wird.
4. **Der Spieler** am Berg erlebt es über L6. Zuhause mit einer geplanten Fahrt dorthin bekommt er eine Frage: fahren, verschieben oder woandershin (Umplanen gibt es schon).
5. **Genehmigung und Geld.** Abgebrochene Expeditionen bekommen die Genehmigung im Folgejahr zur halben Gebühr (Regel für Umbuchen gibt es).
6. **Zeitung** über den vorhandenen Weg: eine Meldung mit Gegend, Zahl der Bergsteiger und bekannten Namen unter den Toten. Vermisste bleiben zuerst vermisst.

Prüfung: 50 Jahre ohne Spieler, Zahl der Beben, betroffene Touren, Tote dadurch. Mehr als jeder zehnte Tote der Welt durch Beben wäre zu viel, dann in den Bericht, nicht drehen.

## Teil 3, World Mode zuhause und Beziehungen (Chat WM-LEUTE, letzter Punkt von „Ereignisse zuhause“)

1. **Schuld nach einer Lawine.** Grundlage sind die Angaben aus L5 Punkt 8. Wer vorn ging, obwohl jemand gewarnt hat, verliert Vertrauen bei den Überlebenden und bei Angehörigen der Toten. Wer nur das Pech hatte, sie auszulösen, und niemand hatte gewarnt, verliert nichts, macht sich aber selbst Vorwürfe (Regeln nach einem Erlebnis gibt es). Vorhandene Anlässe benutzen, keine neuen Werte.
2. **Erzählen.** Geschichten (P239) dürfen davon abweichen, wer vorn ging. Wer dabei war, kennt die Wahrheit.
3. **Beben, zuhause.** Ist jemand aus der Familie oder dem Freundeskreis in der Gegend, erfährt man zuerst nur von dem Beben und später, wie es ihm geht. Die Dauer kommt aus den vorhandenen Regeln für Nachrichten je Jahr. Umgekehrt haben die Leute zuhause Angst, bis der Spieler sich meldet.
4. **Bekannte im Tal.** Kennt man Hochträger aus der Gegend, kann ihr Haus zerstört sein. Der Spieler kann Geld schicken, hinfahren und helfen oder nichts tun. Wirkt auf ihr Vertrauen.
5. Beides kommt in die Ereignisliste, mit Kennung und Werten.

Liefert S4c die Angaben noch nicht, gegen den vorhandenen Anschluss mit Platzhalter bauen und eine Zeile in `spiel/WM_ANFRAGEN.md` schreiben.

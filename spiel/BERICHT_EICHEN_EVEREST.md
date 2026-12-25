# Bericht EICHEN Everest, Kraft und Erholung für alle

Stand 25.12.2026. Auftrag `spiel/AUFTRAG_EICHEN_EVEREST.md` samt Nachtrag. Gebaut und gemessen unter Linux, auf der echten Karte vom Everest.

## Kurz gesagt

- **Die Ursache war nicht die Kraft, sondern die fehlende Ruhe.** Auf jeder Tour und in den Abenteuern ruht man sich nach dem Gehen bis zum Schlafen aus. Nur in der Expedition gab es das nicht, da zählte nach einem Arbeitstag allein die Nacht. Jetzt gilt überall dasselbe.
- **An den Zahlen für Kraft, Erholung und Höhe ist deshalb nichts geändert.** The Nose, Eiger, Westflanke und die langen Abenteuer kommen vorher und nachher bis auf die letzte Zahl gleich heraus.
- **Ziele am Everest, je 30 Expeditionen:** Mit 19 und 37 Leuten kommen 80 % hinauf (Ziel rund 80), mit 12 und 20 sind es 43 bis 58 % (Ziel rund die Hälfte, vorher 3 %). Kleine Teams schaffen es nur mit Können 9 oder 10, und auch dann nur 3 bis 10 von 100.
- **Noch nicht am Ziel:** Mit 12 und 20 kommt der erste Gipfel erst um Tag 61 bis 67 statt bis Tag 55, an guten Tagen ruht noch rund die Hälfte statt ein Drittel, und es sterben eher etwas mehr als vorher (siehe unten).
- **Eine Schätzung für Etappen (Punkt 6)** ist gebaut. Einteilen und unterwegs sagen jetzt dasselbe.
- Punkt 7 und die drei roten Prüfungen sind erledigt.
- **Gesamtlauf** (23 Minuten): 638 Prüfungen grün, 2 rot, alle 17 Proben gegen Python gleich. Eine rote, `Fix6Tests.Sauerstoff_abgeben_als_Knopf`, fand nur ihre Textdatei nicht, weil ich aus einer Kopie gestartet habe, am richtigen Ort ist sie grün. Die andere, `FernTests.Ferne_Touren_laufen_im_World_Mode_und_nach_dem_Laden_genau_gleich_weiter`, ist auch ohne meine Änderungen rot. Auf dem Stand `855607f1` war sie noch grün, sie kam also mit den Änderungen der anderen Chats dazwischen (eine von 168 Fahrten wird nicht gerechnet). Die Prüfungen der Abenteuer brauchen die Karten aus dem Kartenprojekt, sie liefen eigens und sind grün (25).

## Punkt 6, eine Schätzung für Etappen

**Was los war.** Beim Einteilen hieß es 9 Stunden. Gerechnet war der ganze Weg bis Lager 1 mit Fixseilen, die dort noch gar nicht hingen. Unterwegs kletterte die Gruppe alles frei, mit allen Fehlversuchen, und am nächsten Tag das fertige Stück wieder ohne Seil. Mit Können 5 dauerte allein das Stück für den ersten Tag 25 Stunden. Auch der Rückweg galt als lang, darum hieß es manchmal nach anderthalb Stunden schon wieder umkehren.

**Was jetzt gilt.**

- Am fertigen Teil hängen die Seile, am neuen Teil werden sie gelegt. Wer umkehrt, behält das geschaffte Stück.
- Angezeigt wird die Zeit für das Stück von heute, mit dem Tempo und der Last der gewählten Leute.
- Dieselbe Rechnung gilt beim Einteilen, für die Gruppen ohne Spieler und unterwegs.

| Wer und was | Einteilen | unterwegs geplant | wirklich |
|---|---|---|---|
| Können 8 zu zweit, Weg vorbereiten | 6,0 h | 6,0 h | 5,8 h |
| Können 6 zu zweit, Weg vorbereiten | 6,0 h | 6,0 h | 5,9 bis 8,0 h |
| Können 5 zu viert, Weg vorbereiten, zweiter Tag | 8,7 h | 8,7 h | 8,7 h |
| Können 8 zu zweit, Lasten zu Lager 1 | 6,6 h | 6,8 h | 6,1 bis 6,6 h |

**Expeditionen ohne Spieler** hat das nie betroffen. Sie rechnen Etappen im Ganzen und drehen zwischen den Lagern nicht um.

**Es gibt noch einen zweiten Grund zum Umkehren, das Wetter.** Im März weht in den ersten zehn Tagen an vier von zehn guten Tagen schon im Basislager Sturm. Der Spieler wird dann gefragt, und seine Figur rät zum Umkehren. Gruppen ohne Spieler gehen trotzdem. Ich habe probiert, dass bei Sturm keiner losgeht. Dann sitzen in den ersten zwei Wochen 85 % im Basislager, und das passt nicht zu 1963. Siehe Frage 1.

## Wo die Kraft hingeht

Kosten für einmal hinauf mit Last und wieder herunter, in Energie (100 ist voll). Eine Nacht im Zelt bringt 40.

| Wer | Lager 1 | Lager 2 | Lager 3 | Lager 4 | Lager 5 |
|---|---|---|---|---|---|
| Kletterer, Ausdauer 7 | 47 | 16 | 25 | 62 | 48 |
| Sehr guter Hochträger, Ausdauer 6 | 58 | 20 | 32 | 78 | 60 |
| Solider Hochträger, Ausdauer 5 | 74 | 26 | 41 | 101 | 79 |
| Einfacher Hochträger, Ausdauer 3 | 129 | 46 | 73 | 182 | 142 |

Für den soliden Hochträger bis Lager 1 teilt sich das so auf: Weg 22, Seile 8, Höhe und Schnee 8, Last 20, Rückweg 15. Nachts wird nicht gegangen. Das passt zu echten Abläufen. Nicht gepasst haben fünf andere Dinge.

| Was falsch lief | Was jetzt gilt |
|---|---|
| Nach einem Arbeitstag zählte nur die Nacht, ein solider Hochträger kam mit minus 34 heraus | Die übrigen Stunden bis zum Schlafen sind Ruhe, höchstens so viel wie an einem Ruhetag. Gilt auch auf dem Anmarsch |
| Wer müde in Lager 3 oder höher ankam, ging am nächsten Tag wieder hinunter und später noch einmal hinauf | Er ruht einen Tag oben und trägt dann. Nach drei Lasten hintereinander geht es zum Ausruhen hinunter, wie 1972 |
| Trupps stiegen zu Lagern auf, für die unten gar nichts bereitlag, und unten trug keiner | Es zählt nur, was unten liegt |
| Es zogen mehr Leute ein, als dort zu essen war. Am nächsten Tag mussten alle hinunter | Ab dem großen Lager zieht nur ein, für wen zwei Tage Essen liegen |
| Acht von zwölf Kletterern saßen von Anfang an unten, um sich für den Gipfel zu schonen | Solange noch Lager fehlen, tragen sie bis über das große Lager mit. Ihre Runden zum Anpassen gehen vor. Danach werden sie geschont |

An den Tagen im Planer ist nichts geändert.

## Everest, vorher und nachher auf demselben Stand

Je 30 Expeditionen, 75 Tage, Beginn am 25. März 1963.

| Kletterer und Hochträger, Können | am Gipfel | im Schnitt oben | erster Gipfel, Tag | Tote je 100 Leute |
|---|---|---|---|---|
| 19 und 37, 8 | 90 % → 80 % | 2,7 → 2,7 | 58 → 54 | 0,8 → 1,2 |
| 12 und 20, 8 | 3 % → 43 % | 0,1 → 1,1 | 72 → 67 | 0,8 → 0,9 |
| 12 und 20, 6 | 0 % → 0 % | 0 | keiner | 1,3 → 1,7 |
| 12 und 20, 4 | 0 % → 0 % | 0 | keiner | 0,6 → 2,1 |
| 8 und 4, 8 | 0 % → 0 % | 0 | keiner | 1,1 → 1,1 |
| 8 und 4, 6 | 0 % → 0 % | 0 | keiner | 0,8 → 2,2 |
| 4 allein, 8 | 0 % → 0 % | 0 | keiner | 0,8 → 0,8 |
| 8 und 4, 9 (nur nachher) | 3 % | | 71 | 0,8 |
| 8 und 4, 10 (nur nachher) | 3 % | | 73 | 1,4 |
| 4 allein, 10 (nur nachher) | 10 % | | 48 | 0 |

Dreißig sind wenig. Mit 12 und 20 kamen in anderen Läufen auf fast demselben Stand 57 und 58 % heraus, im Mittel also rund die Hälfte.

**Tote.** Weil einzelne Zeilen stark schwanken, habe ich mehr gerechnet, je rund 6.900 Leute. Vorher starben 0,9 von 100, jetzt 1,2. Das kann noch Zufall sein, aber besser ist es sicher nicht. Fast alle sterben durch Eis im Khumbu-Eisbruch. Mit 12 und 20 dauert eine Expedition jetzt zehn Tage länger, weil sie nicht mehr so oft aufgibt, und es sind 223 statt 183 Wege durch den Eisbruch. Der einzelne Weg ist so gefährlich wie vorher (T6 in `spiel/EICHEN.md`).

**Wer ruht.** An guten Tagen im Aufbau (12 und 20) sind 35 % unterwegs, 12 % werden geschont, 53 % ruhen. Ein Drittel wären es ohne diese zwei Gruppen:

- einfache Hochträger, die den Weg durch den Eisbruch mit Last nicht schaffen (13 bis 15 %), siehe nächster Abschnitt
- die gemeinsame Ruhe nach zehn Tagen und vor dem Steilen, die für 1963 im Planer steht (rund 15 %)

## Punkt 3, die einfachen Hochträger (nichts geändert)

Einfache haben mindestens Kraft 3 und Höhe 3, aber keine Mindestausdauer. Im Schnitt sind es 3,1. Hin und zurück bis Lager 1 kostet mit Ausdauer 3 mehr, als man hat, also tragen sie in 70 Tagen nur eine Last.

| Mindestausdauer einfach, solide, sehr gut, Spitze | am Gipfel | erster Gipfel | Tote je 100 | Lasten je einfachem Hochträger |
|---|---|---|---|---|
| wie jetzt, keine | 58 % (40 Läufe) | 67 | 1,1 | 1,2 |
| 3, 4, 5, 6 | 53 % | 66 | 0,8 | 1,0 |
| 4, 4, 5, 6 | 53 % | 61 | 0,8 | 3,6 |
| 4, 4, 5, 6, und der Leiter plant damit | 13 % (40 Läufe) | 70 | 1,3 | 2,0 |

**Vorschlag:** 4, 4, 5 und 6, denn damit tragen die Einfachen endlich mit. Aber nicht allein. Mit schnelleren Trägern setzt der Leiter Lager 1 um 184 m höher (6.460 statt 6.276 m), und dann schafft fast niemand mehr hin und zurück an einem Tag. Zuerst muss der Plan darauf achten, dass die Etappe zu Lager 1 mit Last an einem Tag hin und zurück geht. Das gehört zu den Tagen im Planer, die jetzt nicht dran waren.

## Punkt 5, alles andere

Je 1.000 Touren zu zweit, vorher und nachher bis auf die letzte Zahl gleich:

| Route | Können | oben | Tote | Stunden hinauf |
|---|---|---|---|---|
| The Nose 1963 | 6 | 952 | 5 | 149,7 |
| The Nose 1963 | 4 | 23 | 13 | 275,1 |
| The Nose 1975 | 6 | 968 | 4 | 51,3 |
| The Nose 1975 | 4 | 358 | 7 | 119,8 |
| Eiger-Nordwand 1966 | 6 | 8 | 105 | 98,6 |
| Eiger-Westflanke 1966 | 4 | 413 | 17 | 13,4 |

Dazu je 50 Läufe mit Können 5 und 8 bei Südpol, Nordpol, Antarktis quer, Grönland längs, Sahara von West nach Ost und Amazonas zu Fuß, ebenfalls gleich. Messner und Habeler am Eiger und ab dem Südsattel habe ich nicht eigens gerechnet. An den Regeln für den Körper und das Gehen ohne Fixseile hat sich keine Zahl geändert.

## Punkt 7, zu zweit, der andere will nicht mit

Leitet der Spieler, fragt das Spiel jetzt „Außer dir geht keiner mehr mit. Gehst du allein weiter?“. Sagt er ja, bereitet er auch den Weg allein vor und versucht den Gipfel allein. Sagt er nein, ist Schluss. Gefragt wird nur einmal. Leitet ein anderer, bleibt es wie bisher.

## Die drei roten Prüfungen

| Prüfung | Was los war | Jetzt |
|---|---|---|
| `Ein_treuer_Freund_haelt_sein_Wort` | Seit im Zelt niemand mehr auskühlt, sind starke Leute am Gipfeltag nie mehr zu spät dran, es gab also nichts zu prüfen | Geprüft wird mit Ausdauer 6. Ohne Freundschaft 10 gebrochene Absprachen in 40 Expeditionen, als Freunde keine |
| Probe Bewegung | Die alte Vorlage kennt das Pendeln nicht | Routen mit Pendel sind ausgenommen |
| Probe Entscheiden | Die Vorlage kennt Wind mit Nebel nicht | Beim Suchen zählt davon nur der Nebel, so steht es jetzt auch in der Vorlage |

Neue Prüfungen in `kern.tests/Leiten/EichenTests.cs`.

## Annahmen, so eingebaut

- Seile legen dauert so lange, dass der Tag so lang wird, wie es beim Einteilen heißt. Dabei stürzt niemand, wie bei den Gruppen ohne Spieler.
- Ein Tag hat 15 wache Stunden, davon zählen höchstens 8 als Ruhe, so viele wie an einem Ruhetag.
- Wer allein weitergeht, bereitet den Weg so schnell vor wie zu zweit.

## Fragen mit Vorschlag

1. **Sollen Gruppen bei Sturm an einem sonst guten Tag gehen?** Im Khumbu weht im März oft Sturm bei klarem Himmel. Soweit ich weiß, liegen der Eisbruch und das Tal darüber aber im Windschatten, und 1963 wurde dort Ende März gearbeitet. Vorschlag: so lassen und später im Eisbruch und im Tal weniger Wind rechnen.
2. **Sind etwas mehr Tote in Ordnung?** Vorschlag: am Eisbruch drehen und nicht an der Kraft. Zuerst die Stufe für brechendes Eis in der Karte prüfen (T6).
3. **Mindestausdauer der Hochträger.** Vorschlag: 4, 4, 5 und 6, aber erst zusammen mit dem Planer (Punkt 3).
4. **Erster Gipfel mit 12 und 20 erst um Tag 61 bis 67.** Vorschlag: noch nichts ändern. Alle Lager stehen meist um Tag 30, danach fehlt vor allem, was ganz oben liegen muss. Mit besseren Hochträgern waren es sechs Tage weniger.
5. **Drei Lasten oben hintereinander, dazwischen je ein Ruhetag.** Vorschlag: so lassen, das sind die Zahlen von 1972 (`daten/expedition.json`, `oben_hintereinander` und `oben_dazwischen_tage`).

## Abnahme durch den Betreuer (25.12.2026)

Angenommen, alle fünf Fragen gelten wie vorgeschlagen. Die vier neuen Prüfungen sind auch beim Betreuer grün. Die rote Prüfung `Ferne_Touren_laufen…` ist behoben: Auf vier Etappenblättern (145, 146, 154, 157) stand noch die alte Schreibweise der Berge, sie sind neu geschrieben, die Prüfung ist grün.

Nach der Coding-Pause in dieser Reihenfolge: Der Planer achtet darauf, dass Lager 1 mit Last an einem Tag hin und zurück geht, danach Mindestausdauer der Hochträger 4, 4, 5 und 6. Dann Eisbruch (T6) und weniger Wind im Eisbruch und im Tal darüber.

# Zweiter Teil, Planer, Hochträger und Eisbruch (25.12.2026)

## Kurz gesagt

- **Alle sechs Punkte sind gebaut und gemessen**, in der verlangten Reihenfolge.
- **Mit 19 und 37 Leuten kommen 87 % hinauf** (Ziel rund 80), der erste Gipfel um Tag 55, Tote 0,8 von 100 (vor dem ersten Teil 0,9). Damit sind dort alle Ziele erreicht oder nah dran.
- **Mit 12 und 20 sind es nur 35 bis 40 %** (Ziel rund die Hälfte), der erste Gipfel um Tag 65. Eine kleine Regel mehr im Planer bringt 65 %, siehe Frage 1.
- **K2 1986 passt noch nicht:** 69 % schwer erfroren, 31 % tief, das Ziel sind alle. An der Zahl habe ich nicht gedreht, siehe Frage 2.
- **An guten Tagen ruht weiter gut die Hälfte**, nicht ein Drittel, siehe Frage 3.
- The Nose, Eiger und Westflanke sind gleich geblieben, bis auf Kleinigkeiten an der Nose durch den Wind.

## Was jetzt gilt

| Punkt | Regel | Wo |
|---|---|---|
| 1 Lager 1 | Der Leiter setzt es nur so weit weg, dass jeder Träger mit voller Last an einem Tag hin und zurück kommt. Ohne Hochträger zählen alle. Schafft es keiner bis zu einem brauchbaren Platz, gilt die alte Regel | `Lagerplaner.cs`, `Expedition.cs` |
| 2 Hochträger | Ausdauer mindestens 4, 4, 5 und 6, bezahlt aus ihren Punkten. Sie sind also nicht insgesamt besser | `daten/hochtraeger.json` |
| 3 Wind | Steigt das Gelände in mindestens 5 von 8 Richtungen innerhalb von 3 km um 400 m oder mehr, kommt nur halb so viel Wind an. Das gilt in jedem Tal der Welt, am Berg, im Lager, für die Kälte und in der Anzeige | `Talwind.cs`, `daten/lager.json` |
| 4 Eisbruch | Drei Felder am Anfang (5.486, 5.525 und 5.546 m) standen auf der höchsten Stufe, der ganze Rest auf der mittleren. Jetzt hat der Eisbruch überall die mittlere | Karte vom Everest, Recherche |
| 5 Durst | Ab einem Tag ohne Trinken 1,5 mal so viele Frostpunkte, an Füßen und Händen | `daten/koerper.json`, `Kaelte.cs` |

**Zu Punkt 1.** Am Everest steht Lager 1 damit auf 6.276 m. Ich hatte auch verlangt, dass die Kraft für hin und zurück reicht. Dann rückt es auf 6.172 m, und nur 23 % kommen hinauf (40 Läufe). Deshalb zählt nur die Zeit.

**Zu Punkt 3.** Am Everest liegen Basislager, Eisbruch, das Tal darüber und die Lhotse-Flanke geschützt. Ab dem Südsattel bleibt der Wind, wie er war. Im Basislager gab es in 60 Tagen ab dem 10. März in der Prüfung vorher 12 Sturmtage, jetzt keinen. Westflanke und Nordwand am Eiger liegen ganz im Wind. Das Wetter selbst und der Schnee sind nicht angefasst.

Damit ferne Touren dasselbe rechnen, steht der Schutz jetzt auch auf allen 319 Etappenblättern. Neue Blätter bekommen ihn von allein.

**Zu Punkt 4, die Chance.** Einmal hin und zurück trifft einen jetzt mit 0,83 % Eis, vorher waren es 1,1 %. Mit 19 und 37 Leuten sind es 435 Wege durch den Eisbruch je Expedition, und Eis tötet in rund jeder dritten Expedition einen. Die Amerikaner verloren 1963 mit einem Team dieser Größe einen Mann. Das Spiel liegt also nicht darüber, deshalb habe ich die Chance nicht gesenkt.

## Gemessen

Beginn am 25. März 1963. Das Wetter hat sich nebenher durch FIX-7 geändert (Monsun, kurze Schauer), das steckt in den neuen Zahlen mit drin.

| Kletterer und Hochträger, Können | Läufe | am Gipfel, erster Teil → jetzt | erster Gipfel, Tag | Tote je 100 |
|---|---|---|---|---|
| 19 und 37, 8 | 60 | 80 % → 87 % | 54 → 55 | 1,2 → 0,8 |
| 12 und 20, 8 | 60 | 43 % → 35 % | 67 → 65 | 0,9 → 1,5 |
| 12 und 20, 6 | 30 | 0 % → 0 % | keiner | 1,7 → 1,7 |
| 12 und 20, 4 | 30 | 0 % → 0 % | keiner | 2,1 → 1,0 |
| 8 und 4, 8 | 30 | 0 % → 0 % | keiner | 1,1 → 1,4 |
| 8 und 4, 6 | 30 | 0 % → 0 % | keiner | 2,2 → 1,1 |
| 4 allein, 8 | 200 | 0 % → 0 % | keiner | 0,8 → 2,0 |

Bei 4 allein waren 30 Läufe im ersten Teil zu wenig. Auch ohne Wind, Eisbruch und Durst kommen dort über 200 Läufe 2,0 heraus.

12 und 20 schwankt stark. Zwei andere Reihen mit je 60 Läufen kamen auf 38 und 40 % und auf 0,8 Tote, noch ohne das neue Wetter. Über alle Läufe mit den zwei großen Teams sind es rund 1,0 Tote von 100, bei gut 12.000 Leuten. Im ersten Teil waren es 1,2, davor 0,9. **Ob es noch mehr sind als ganz am Anfang, lässt sich daraus nicht sagen.**

**Wer ruht (12 und 20, 12 Läufe, gute Tage im Aufbau).** 54 % ruhen, 9 % werden geschont, 36 % sind unterwegs. Die größten Gruppen: Kraft reicht noch nicht für den Weg zu Lager 1 (10 %), gemeinsame Ruhe unten und oben (16 %), geschont (6 %), nichts zu tun (6 %).

**Hochträger.** Einfache tragen jetzt 3,2 Lasten statt 1,2.

**K2 1986** mit Gipfeltag, fünf Tagen Sturm und Abstieg:

| | schwer | tief | leicht |
|---|---|---|---|
| vorher | 1 % | 61 % | 38 % |
| jetzt | 69 % | 31 % | 0 % |

**Andere Touren**, je 1.000 zu zweit, vorher und nachher auf demselben Stand mit dem neuen Wetter:

| Route | Können | oben | Tote | Stunden hinauf |
|---|---|---|---|---|
| The Nose 1963 | 6 | 939 → 940 | 6 → 6 | 142,2 → 142,7 |
| The Nose 1963 | 4 | 41 → 42 | 7 → 7 | 267,2 → 267,5 |
| The Nose 1975 | 6 | 969 → 969 | 6 → 6 | 48,0 → 47,9 |
| The Nose 1975 | 4 | 336 → 339 | 12 → 12 | 111,8 → 111,8 |
| Eiger-Nordwand 1966 | 6 | 5 → 5 | 108 → 108 | 65,5 → 65,5 |
| Eiger-Westflanke 1966 | 4 | 557 → 557 | 16 → 16 | 13,4 → 13,4 |

Die sechs langen Abenteuer vom ersten Teil, je 50 Läufe mit Können 5 und 8, sind genau gleich.

## Annahmen, so eingebaut

- Die Zahlen zum Tal (3 km, 400 m, 5 von 8 Richtungen, halber Wind).
- Für die Kälte in den Lagern zählt das Feld am Weg, das auf derselben Höhe liegt.
- Der Khumbu-Eisbruch ist überall gleich gefährlich.
- Verlassene Zelte im Tal gehen langsamer kaputt, weil auch dort weniger Wind zählt.

## Fragen mit Vorschlag

1. **Soll die Regel für Lager 1 auch für die Lager darüber gelten?** Heute steht Lager 4 so hoch (7.669 m), dass die langsamen Träger mit Last nicht an einem Tag hin und zurück kommen. Mit der Regel für alle Lager steht es auf 7.615 m, und mit 12 und 20 kommen 65 statt 40 % hinauf. Es starben dabei aber 1,5 statt 0,8 von 100, weil mehr Leute länger oben sind (je 60 Läufe). Verlangt war nur Lager 1, deshalb ist es nicht drin. Vorschlag: ja, aber erst beim großen Eichen über viele Berge.
2. **K2 1986, soll man im Zelt ohne Essen und Gas über 7.000 m frieren?** Heute erfriert im Zelt niemand, auch nicht ohne Gas. Die schlimmen Fälle entstehen erst beim Abstieg. Vorschlag: Über 7.000 m im Zelt ohne Essen und Gas gilt die Zeile, die zwei Stufen kälter ist. Das hatte FIX-W schon gerechnet, dort passte es genau. Mit dem Durst zusammen muss man es neu rechnen.
3. **An guten Tagen ruht gut die Hälfte statt ein Drittel.** Vorschlag: so lassen und beim großen Eichen ansehen. Mehr Arbeit hieße mehr Wege durch den Eisbruch und mehr Tote.
4. **Konzept nachziehen.** In der Tabelle der Hochträger steht für die Einfachen Ausdauer 3 im Schnitt, jetzt sind es 4. Vorschlag: im Konzept auf 4 ändern und den Windschutz im Tal bei P118 dazuschreiben.

## Gesamtlauf nach dem zweiten Teil

29 Minuten, 674 Prüfungen grün, 14 rot, alle Proben gegen Python gleich. Danach habe ich den neuesten Stand geholt und die roten einzeln noch einmal laufen lassen.

| Rote Prüfungen | Woran es lag | Jetzt |
|---|---|---|
| `N55_Das_Wetter_kommt_aus_der_Hoehe…`, `Lasten_werden_abgelegt` | Von mir. Das Feld lag im Windschatten, und die Hochträger sind ausdauernder | Prüfungen angepasst, grün |
| `Sauerstoff_abgeben_als_Knopf` | Findet aus der Kopie ihre Textdatei nicht, wie beim letzten Mal | Kein Fehler |
| Sechs weitere (`BrueckeTests`, drei `TeamsMiteinanderTests`, `Welt_geht_nicht…`, `Tausende_zufaellige_Klicks…`) | Stand von S4c und S6 während des Laufs | Auf dem neuesten Stand grün |
| `Packliste_fuer_echte_Wege…`, `RouteUndGezeichnet…` | Die Karte vom Yosemite wurde nebenher geändert | **Offen**, Prüfungen an die neue Karte anpassen |
| `Tour_und_Karriere…` | Die Rollen im Team stehen nach dem Laden im Spielstand, vorher nicht. War schon vor meinen Änderungen rot | **Offen**, S6 |
| `Eine_Gegend_vom_Blatt…`, `Die_genannten_Routen` | Nicht untersucht. Vermutlich neue Jahre und Namen in den Karten | **Offen** |

## Abnahme des zweiten Teils durch den Betreuer (25.12.2026)

Angenommen. Frage 1 ja, aber erst beim großen Eichen. Frage 2 nein, der Auftraggeber hat heute entschieden, dass es über 7.000 m im Zelt keine kältere Zeile gibt. 69 % schwer und der Rest tief erfroren bleibt so und kommt auf die Eichliste. Frage 3 so lassen bis zum großen Eichen. Frage 4 ja, kommt mit Konzept v451.

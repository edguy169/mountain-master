# Bericht S4c, Notfall

Stand 24.12.2026. Auftrag in `spiel/AUFTRAG_S4_2.md`, Konzept v449 (P72, P130, P151, P170, P178, P179, P192, P308).

## Kurz gesagt

Der Notfall ist fertig und hochgeladen. Keine Tour endet mehr mit „braucht Hilfe“. Alle 17 eigenen Prüfungen sind in Ordnung.

**Der Gesamtlauf vor dem Nachtrag war nicht ganz grün** (inzwischen behoben). Von 435 Prüfungen waren 433 in Ordnung und 2 rot (7 Minuten, unter Linux). Beide roten gehören nicht zum Notfall. Ich habe sie nicht angefasst, weil in den Ordnern gerade andere arbeiten.

| Rote Prüfung | Was fehlt | Wer |
|---|---|---|
| `Jedes_Ereignis_hat_seinen_Platz_und_einen_Satz` | Das neue Ereignis `berg.erkundung_zurueck` aus S4e steht noch nicht in `daten/szenen.json` | S5a |
| `Jeder_Schluessel_im_Code_hat_einen_englischen_Text…` | Die Prüfung hält sieben Wortanfänge aus dem Code für fehlende Texte (etwa `szene.du_`, `berg.will_`). Alle sieben stehen in `kern/Szenen` | S5a |

Nach dem Gesamtlauf habe ich den neuesten Stand geholt und nur diese beiden noch einmal laufen lassen, sie waren weiter rot. Unter Windows ist nichts gelaufen.

## Nachtrag S4.4c, letzte Kleinigkeiten vor RED (24.12.2026)

Alle fünf Punkte aus dem Nachtrag in `spiel/AUFTRAG_S4_2.md` sind gebaut. Der eine Gesamtlauf am Ende hatte 485 Prüfungen in Ordnung und 2 rote (gut 10 Minuten, unter Linux, Windows ungeprüft). Beide roten gehören zu S6 und waren schon vorher da: `In_der_Oberflaeche_steht_kein_Text` hält „berglinie offen“ in `seiten_tour.js` für einen festen Text, und bei `Tausende_zufaellige_Klicks…` bricht „Edit“ im Profil ab. Das zweite habe ich auf dem Stand vor meiner Arbeit nachgeprüft, die Ursache habe ich nicht untersucht. 1.000 Touren je Route geben dieselben Zahlen wie in der Tabelle im Nachtrag S4.4b.

| Nr. | Punkt | So ist es jetzt |
|---|---|---|
| 1 | Tabletten | Schmerztabletten nimmt, wer ab mittel verletzt ist und noch selbst gehen muss, eine am Tag. Das gilt auch an den grob gerechneten Tagen einer Expedition. Aufputschmittel nimmt nur ein Waghalsiger mit wenig Kraft kurz vor dem Ziel. Der Spieler nimmt sie, wann er will, und kann sich mit zu vielen vergiften. Jede kostet eine Einheit Medizin |
| 2 | Schneebrille | Fällt nach einem Fehlversuch auf Schnee oder Eis etwas hinunter, ist es zu je einem Drittel Pickel, Handschuh oder Brille. Ohne Brille wird der Spieler an jedem sonnigen Tag auf Schnee einmal gewarnt, nach fünf Stunden brennen die Augen. Zur nächsten Tour hat jeder wieder eine, auch einen neuen Handschuh |
| 3 | Einer rennt davon | Aus der Liste der Ereignisse und aus den Texten entfernt |
| 4 | Last abnehmen | Der Stärkste nimmt dem Erschöpften die halbe Last ab, wenn er ihn mag oder die Gruppe führt. Das zählt in der Beziehung wie geholfen. Ist der andere erholt, trägt er wieder selbst, spätestens am Ende der Tour. Ist der Spieler der Stärkste, entscheidet er selbst |
| 5 | Zelt in der Nacht | Gibt im Lager ein Zelt nach, wacht einer in 50 % der Fälle rechtzeitig auf, mit leichtem Schlaf in 60 %, mit tiefem in 39 %. Wer weiterschläft, liegt den Rest der Nacht in den Resten, das kostet Kraft und Wärme (P118) |

**Annahmen im Nachtrag S4.4c**, die Zahlen stehen in `daten/entscheiden_am_berg.json`:

| Was | Angenommen |
|---|---|
| Wenig Kraft und erschöpft | unter 25 Energie, wie beim Ereignis „erschöpft“ |
| Das Ziel ist nah | höchstens 150 m tiefer |
| Er hält die Gruppe auf | Er ist als Einziger erschöpft, dann rasten sie seinetwegen. Wer müde ist, geht im Spiel nicht langsamer, er braucht nur öfter Pause |
| Er mag ihn | Sympathie über 50, das ist der Wert, bei dem jeder anfängt |
| Last zurück | ab Energie 45 |
| Last abnehmen in der Expedition | nur auf Etappen, die Stelle für Stelle gerechnet werden, nicht an grob gerechneten Tagen. Bei Aufputschmitteln ist es genauso |
| Der Spieler überspringt die Tour | Dann entscheidet auch bei ihm der Charakter |
| Zelt | Es gibt mitten in der Nacht nach, jeder wacht für sich auf. Wer wach wird, kommt bei den anderen unter |

**Eine neue Frage**

| Nr. | Worum es im Spiel geht | Jetzt | Vorschlag |
|---|---|---|---|
| 9 | **Medizin auf Touren ohne Expedition.** Eine Expedition gibt jeder Gruppe eine Einheit je Kopf mit. Auf einer Tour am Eiger oder in Yosemite hat niemand Medizin dabei, also gibt es dort keine Tabletten, und offene Wunden verbindet keiner | Keine | Jede Gruppe hat wie in der Expedition eine Einheit je Kopf dabei. Sie wiegt fast nichts (Tabelle der Vorräte) |

**Für S6.** Die Seiten brauchen zwei Knöpfe: eine Tablette nehmen (`Spielkern.NimmTablette`, möglich wenn `Bergtour.KannTablette`) und Last abnehmen (`Bergtour.NimmLastAb`, möglich wenn `Bergtour.BrauchtHilfeMitLast` jemanden nennt).

**Aufgefallen, nicht geändert.** Nach P130 zählen auch Ziehen und Sauerstoff teilen wie geholfen. Beim Ziehen geschieht das noch nicht. `Bergtour.HatGeholfen` ist dafür fertig zum Benutzen.

## Nachtrag S4.4b, Ereignisse am Berg (24.12.2026)

Alle sechs Punkte aus dem Nachtrag in `spiel/AUFTRAG_S4_2.md` sind bearbeitet. Der eine Gesamtlauf am Ende war ganz grün, alle 481 Prüfungen in Ordnung (knapp 10 Minuten, unter Linux). Unter Windows ist nichts gelaufen. Danach kam S6.4 dazu. Mit dem neuesten Stand habe ich nur die betroffenen Prüfungen wiederholt, dabei ist eine rot, die zu S6 gehört: `In_der_Oberflaeche_steht_kein_Text` hält „berglinie offen“ in `seiten_tour.js` für einen Text.

| Nr. | Punkt | Stand |
|---|---|---|
| 1 | Fehlende Ereignisse | Alle Zeilen Notfall, Bewegung am Berg sowie Körper und Lager aus beiden Tabellen in `BERICHT_S5a.md` sind angeschlossen, bis auf vier. Die kamen mit S4.4c dazu oder fielen weg |
| 2 | Schlaf bei Gefahr in der Nacht | Bei einer Lawine wacht einer in 50 % der Fälle rechtzeitig auf, mit leichtem Schlaf in 60 %, mit tiefem in 39 %. Beim Zelt im Lager gilt es seit S4.4c |
| 3 | Für tot gehalten und zurück | Feste 300 statt Berg mal 2, nur für den, der zurückkommt |
| 4 | Zurück zum Ausgangspunkt | Die Tour endet erst dort. Der Weg kostet Zeit und Kraft und wird mit einem Ereignis erzählt. An The Nose sind es rund 1,7 km um den Berg herum |
| 5 | Fernglas | Hilft in jeder Suchrunde. Wer vom Ausgangspunkt aus zu sehen ist, wird bei guter Sicht gleich gefunden. In 24 gestellten Fällen waren 16 zu sehen, 14 davon fand man in der ersten Runde |
| 6 | 1.000 Touren je Route | Neu gerechnet, Tabelle unten |

**Neue Regeln nach dem Konzept**, die es im Spiel vorher nicht gab:

- Klemmt das Seil, klettern sie noch einmal hinauf oder schneiden es ab. Mit dem halben Seil dauert Abseilen doppelt so lang.
- Das Sauerstoffgerät kann kaputtgehen und lässt sich vielleicht flicken.
- Im Biwak wärmt einer dem anderen die tauben Füße.
- Ohne Zelt graben sie bei genug Schnee eine Höhle, wenn sie sich sonst nicht erholen würden.
- Der Zweite wird gezogen, wenn es schneller geht.
- Kennen sie vom Gipfel einen leichteren Weg hinunter als den geplanten, können sie ihn nehmen.
- Wer mit einem Ödem übernachten muss, bekommt Medizin, solange welche da ist.
- Wer nach Wochen zurückkommt, trifft die anderen noch oder steht vor einem leeren Lager.

**Je 1.000 Touren zu zweit, vor und nach dem Nachtrag**

| Route | Können | Oben vorher | Oben jetzt | Tote vorher | Tote jetzt | Ganze Tour vorher | Ganze Tour jetzt |
|---|---|---|---|---|---|---|---|
| The Nose 1963 | 6 | 951 | 951 | 7 | 7 | 146 h | 148 h |
| The Nose 1963 | 4 | 83 | 83 | 9 | 9 | 267 h | 273 h |
| The Nose 1975 | 6 | 973 | 973 | 6 | 6 | 55 h | 60 h |
| The Nose 1975 | 4 | 362 | 362 | 6 | 6 | 112 h | 117 h |
| Eiger-Nordwand 1966 | 6 | 1 | 2 | 79 | 82 | zu wenige | zu wenige |
| Eiger-Nordwand 1966 | 4 | 0 | 0 | 12 | 12 | keine | keine |
| Eiger-Westflanke 1966 | 4 | 389 | 389 | 17 | 18 | 40 h | 40 h |

Es ändert sich fast nichts, und das soll so sein. An The Nose dauert die Tour wegen des Wegs zurück 2 bis 6 Stunden länger. Drei Tote mehr an der Nordwand und einer an der Westflanke liegen im Zufall. Mit Können 2 geht an der Westflanke weiter keiner los. Neues zum Eichen ist nicht dazugekommen, N1 bleibt offen. 1.000 Touren dauern 16 bis 45 Sekunden.

**Annahmen im Nachtrag**, im Code markiert:

| Was | Angenommen |
|---|---|
| Rechtzeitig wach | Dann gilt alles wie am Tag. Wer weiterschläft, befreit sich nicht selbst und gräbt keinen aus |
| Weg zurück | Er führt um Gletscher, Gefahr und Kletterstellen herum, und dort passiert nichts mehr. Wer nicht gehen kann, wird abgeholt, wer keine Kraft hat, schläft erst |
| Klemmendes Seil | Hinauf klettern sie nur, wenn es für alle unter ihrer eigenen Grenze liegt, sonst schneiden sie ab |
| Schwerer oder leichter als gedacht | ab einem ganzen Punkt neben seiner Schätzung beim Losgehen |
| Lawine oder Blitz „nah“ | auf einem Nachbarfeld |
| Winterraum | Hütten sind von Dezember bis Februar zu, auf der Südhalbkugel von Juni bis August |
| Schneehöhle | nur, wenn danach noch mindestens drei Stunden Nacht bleiben |
| Füße wärmen | macht der mit dem besten Überleben, der selbst nichts Taubes hat |
| Toter „von früher“ | liegt dort seit mindestens einem Jahr |
| Fernglas | bis 5 km, nicht bei Nebel, Schneefall oder Sturm |
| 300 Ruhm | zählen wie jede andere Schlagzeile zu einem Zehntel, ohne Zuschlag für Drama |

## Was jetzt geht

- **Erst helfen sie sich selbst.** Kommt einer nicht mehr weiter, versorgen ihn die anderen. Dann tragen, ziehen oder lassen sie ihn hinunter, bleiben bei ihm, holen Hilfe oder gehen weg. Das entscheidet jeder nach seinem Charakter und der Beziehung zu ihm.
- **Der Spieler wird gefragt**, wenn sein Kletterer dabei ist, und kann alles davon selbst wählen.
- **Hilfe von außen** kommt nach Jahr und Gegend: niemand, Freiwillige bis zum Fuß der Route, Hubschrauber oder Bergrettung. Der Hubschrauber fliegt nur bei Tag und gutem Wetter und nur so hoch wie in dem Jahr möglich. Retter können warten, umkehren und selbst verunglücken.
- **Rufen.** Mit Funk geht es sofort. Ohne Funk muss jemand hinunter, oder es fällt erst auf, wenn sie nicht zurückkommen.
- **Vermisst und gesucht.** Wer sich verirrt oder nicht zurückkommt, wird gesucht, gefunden oder nach einer Weile für tot gehalten. Er kann trotzdem noch lebend zurückkommen.
- **Tote** werden heruntergebracht oder bleiben liegen. Wer verschwindet, bleibt am Berg und kann Jahre später gefunden werden.
- **Expedition.** Aus den Lagern kommen Leute zu Hilfe, überfällige Gruppen werden gesucht, Verletzte Lager für Lager hinuntergebracht.
- **Allein heim.** Der Heimweg aus dem leeren Lager ist gerechnet (Dorf, Tempo, Essen finden, Hunger).
- **Andere Teams** können helfen. S4d hat die Schnittstelle schon gefüllt.
- Mitten im Notfall gespeichert und geladen geht es genau gleich weiter.

## Je 1.000 Touren zu zweit, vorher und jetzt

Vorher heißt ohne Rettung. „Blieben hängen“ sind die Touren, die mit „braucht Hilfe“ aufhörten.

| Route | Können | Vorher blieben hängen | Tote vorher | Tote jetzt |
|---|---|---|---|---|
| The Nose 1963 | 6 | 18 | 7 | 7 |
| The Nose 1963 | 4 | 14 | 9 | 9 |
| The Nose 1975 | 6 | 5 | 6 | 6 |
| The Nose 1975 | 4 | 23 | 6 | 6 |
| Eiger-Nordwand 1966 | 6 | 36 | 76 | 79 |
| Eiger-Nordwand 1966 | 4 | 6 | 10 | 12 |
| Eiger-Westflanke 1966 | 4 | 4 | 17 | 17 |

Wie viele hinaufkommen, hat sich nirgends geändert. Mit Können 2 geht an der Westflanke weiter keiner los.

**Das wirkt zu gut.** In diesen Zahlen wird fast jeder gerettet, der hängen bleibt, auch 1963 und 1966 in einer großen Wand. Es steht als N1 in `spiel/EICHEN.md`, siehe Frage 1.

Eigens gestellte Lagen:

| Lage | Ergebnis |
|---|---|
| 38 Notfälle an verschiedenen Bergen und in verschiedenen Jahren | 29 ohne Tote, 9 mit Toten. 20-mal selbst hinuntergebracht, 5-mal mit dem Hubschrauber |
| 14 steckten nach einem Spaltensturz fest | 11 kamen heraus, 3 nicht |
| 8 Schwerverletzte in Lagern an der Jungfrau | 1 starb |

Das sind kleine Zahlen. Sie zeigen, dass alles läuft, aber nicht, wie oft es im Spiel gut ausgeht.

## Zeiten

1.000 Touren dauern wie bisher 17 bis 45 Sekunden, nur die Nordwand mit Können 6 braucht 66 statt 47 Sekunden. Die längste eigene Prüfung dauert rund eine Minute. Während der Rechnung wird keine Datei gelesen oder geschrieben.

## Fragen mit Vorschlag

| Nr. | Worum es im Spiel geht | Jetzt gebaut | Vorschlag |
|---|---|---|---|
| 1 | **Rettung aus großen Wänden.** Darf der Trupp auf dem leichten Weg hinauf und sich von oben zum Verletzten ablassen? Das Konzept sagt nur, dass er hochsteigt | Ja, und zwar in jedem Jahr. Ohne das starben an der Nose 1963 mit Können 6 von 1.000 Teams 18 statt 7 Leute, weil der Weg von unten zu gefährlich ist | So lassen, aber beim Eichen prüfen, ob es in den frühen Jahren länger dauern oder öfter scheitern soll |
| 2 | **Tote am Berg.** Wann nehmen die anderen einen Toten mit? | Nur wenn genug Leute da sind, alle mitmachen, es nicht gefährlicher ist als eine normale Tour, und nicht über 7.000 m. Wo es eine Bergrettung gibt, holt sie erreichbare Tote | So lassen |
| 3 | **Leichter Schlaf.** Wer leicht schläft, soll Gefahren 20 % eher merken. Wie oft man nachts überhaupt etwas merkt, steht nirgends | Mit S4.4b und S4.4c so gebaut wie vorgeschlagen | Geht nachts eine Lawine ab oder gibt das Zelt nach, wacht einer normal in der Hälfte der Fälle rechtzeitig auf, der leichte Schläfer in 60 %, der tiefe in 39 % |
| 4 | **Länder, die das Konzept nicht nennt.** Welche Rettung gibt es in Schweden, Mexiko oder Südafrika? | Wie in der ähnlichsten Gegend, die genannt ist (Liste unten) | So lassen |
| 5 | **Wer glaubt wem?** Nach P130 halten die anderen einen nach einem Todesfall für schuldig oder unschuldig | Nur die Beziehung zwischen Retter und Gerettetem oder Zurückgelassenem ändert sich | Zusammen mit dem Leben zwischen den Touren bauen |
| 6 | **Tabletten.** Schmerz- und Aufputschmittel wirken im Spiel schon, und zu viele vergiften. Wann jemand welche nimmt, steht nirgends, nur dass es sein Charakter entscheidet | Mit S4.4c gebaut | Schmerztabletten nimmt, wer ab mittel verletzt ist und noch selbst gehen muss, eine am Tag. Aufputschmittel nimmt nur ein Waghalsiger mit wenig Energie, wenn das Ziel nah ist. Der Spieler darf beides selbst wählen |
| 7 | **Einer rennt davon.** Es gibt Sätze dafür, dass einer allein davonläuft, aber keine Regel, wann | Mit S4.4c weggelassen | Weglassen, das Teilen der Gruppe deckt es ab |
| 8 | **Sonne auf Schnee.** Schneeblind wird man nur ohne Brille, und eine Brille ging im Spiel nie verloren | Mit S4.4c gebaut | Reißt am Berg ein Teil ab (2 % nach einem Fehlversuch), kann es auf Schnee und Eis auch die Brille sein. Dann warnt das Ereignis davor |

## Annahmen

Im Code als ANNAHME markiert, die Zahlen stehen in `daten/notfall.json`.

| Was | Angenommen |
|---|---|
| Hubschrauber „am selben Tag“ | nach 2 bis 6 Stunden |
| Freiwillige aus dem Tal | 6 Leute, nach 1 bis 3 Stunden am Fuß der Route |
| Landen | bis 15 Grad Neigung, sonst nur am Seil |
| Flug | zwei Leute je Flug, eine halbe Stunde. Regen und Gewitter zählen wie Schneefall |
| Tragen, ziehen, ablassen | unter 25 Grad tragen, darüber im Schnee ziehen, im Fels ablassen |
| Rufweite | 300 m |
| Wer tragen hilft | ab Energie 25, aus den Lagern nur, wer nicht müde, krank oder mittel verletzt ist |
| Suchen | zwei Runden am Tag, je 4 Stunden |
| Ab wann vermisst | nach dem Abend, an dem sie laut Plan mit Reserve zurück sein wollten. Wo es eine Rettung gibt, weiß immer jemand Bescheid |
| Festsitzen | jeden Morgen ein neuer Versuch |
| Fähigkeiten der Retter | alle gleich, das Konzept nennt nur die Summe |
| Trupp von oben | geht oben mit 2 km je Stunde hinüber und lässt sich mit 150 m je Stunde ab |
| Nacht auf dem Heimweg | ab Überleben 5 so geschützt wie hinter einer Windmauer |
| Transport durch die Lager | zählt bis zum letzten Tag zum oberen Lager |

**Rettung in nicht genannten Ländern**

| Wie in | Länder |
|---|---|
| Norwegen | Schweden, Island |
| Tatra | Tschechien, Rumänien |
| Pyrenäen | Bulgarien, Griechenland |
| Kaukasus | Russland |
| Neuseeland | Australien |
| Anden | Mexiko, Guatemala, Costa Rica, Guyana |
| Tibet | Bhutan, Mongolei |
| Kilimandscharo | Südafrika, Namibia, Malawi, Uganda, Ruanda, Äthiopien, Kamerun, Marokko |
| Sahara | Jordanien |

## Was noch fehlt

| Was | Wer |
|---|---|
| Die Frage im Notfall und die Meldungen zeigen (`Notfrage`, `AntworteNotfall`, `Notmeldungen`) | S6 |
| Medizin auf Touren ohne Expedition, Frage 9 | offen |
| Knöpfe für Tabletten und Last abnehmen, siehe Nachtrag S4.4c | S6 |
| Krankenhauspreise in den USA in Stufen | Leben zuhause |

## Abweichungen von den Vorlagen

Die drei Python-Vorlagen sind unverändert. Suche, Heimweg und Helfen treffen die Tabellen im Konzept. Neu gegenüber den Vorlagen ist, dass alles auf der echten Karte Stelle für Stelle läuft.

## Geänderte Dateien außerhalb des eigenen Ordners

| Datei | Warum |
|---|---|
| `kern/Entscheiden/` (`Berggruppe`, `Bergtour`, `BergtourGehen`, `BergtourEntscheiden`, `BergtourSpeicher`, `Entscheidungstexte`, `SpielkernEntscheiden`) | Kleine Anschlüsse, statt „braucht Hilfe“ beginnt der Notfall |
| `kern/Spielkern.cs` | Verschwundene und Einsätze speichern und laden |
| `daten/notfall.json` (neu), `daten_pflicht.json` | Zahlen aus P72 und P151, dazu die Annahmen |
| `texte/en.json`, `texte/de.json` | Texte unter `notfall.` |
| `kern.tests/Entscheiden/Umkehrtouren.cs`, `Program.cs` | Touren mit und ohne Rettung rechnen |
| `RED_K_LISTE.md` | Zeilen zu S4.4 nachgezogen. |

Mit dem Nachtrag S4.4b dazu:

| Datei | Warum |
|---|---|
| `kern/Entscheiden/BergtourEreignisse.cs`, `kern/Bewegung/Fussweg.cs` (neu) | Was gemeldet wird, die neuen Regeln und der Weg zurück |
| `kern/Bewegung/`, `kern/Gefahren/Treffer.cs` | Wie es zum Unfall kam, Schlafende in der Lawine, halbes Seil |
| `kern/Koerper/`, `kern/Wert/` | Rechtzeitig wach, 300 Ruhm |
| `daten/` (`koerper`, `tourwert`, `szenen`, `ereignisliste`), `texte/` | Zwei Zahlen, das neue Ereignis `berg.rueckweg` mit vier englischen Sätzen, drei doppelte Meldungen entfernt |

Mit dem Nachtrag S4.4c dazu:

| Datei | Warum |
|---|---|
| `kern/Entscheiden/BergtourHelfen.cs` (neu) | Tabletten, Last abnehmen, ohne Brille |
| `kern/Leiten/ExpeditionNot.cs`, `ExpeditionLager.cs`, `ExpeditionTag.cs`, `SpielkernLeiten.cs` | Zelt in der Nacht, Tabletten in der Expedition |
| `kern/Bewegung/UnterwegsWurf.cs`, `kern/Koerper/` | Brille geht verloren, Nacht in den Resten |
| `daten/entscheiden_am_berg.json`, `ereignisliste.json`, `szenen.json`, `texte/berg.en.json` | Zahlen, ein Ereignis weniger, drei eingeordnet |

## Zum Nachrechnen

In `spiel/kern.tests`, nach dem Bauen: `umkehr --zahl 1000` für die Tabelle oben, mit `--ohne-rettung` für die Spalte „vorher“. Die eigenen Prüfungen laufen mit `tests --filter Notfall`, `tests --filter Expeditionsnot`, `tests --filter SpalteTests` `tests --filter EreignisTests` und `tests --filter HelfenTests`.

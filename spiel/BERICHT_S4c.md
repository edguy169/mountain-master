# Bericht S4c, Notfall

Stand 24.12.2026. Auftrag in `spiel/AUFTRAG_S4_2.md`, Konzept v449 (P72, P130, P151, P170, P178, P179, P192, P308).

## Kurz gesagt

Der Notfall ist fertig und hochgeladen. Keine Tour endet mehr mit „braucht Hilfe“. Alle 17 eigenen Prüfungen sind in Ordnung.

**Der Gesamtlauf am Ende war nicht ganz grün.** Von 435 Prüfungen waren 433 in Ordnung und 2 rot (7 Minuten, unter Linux). Beide roten gehören nicht zum Notfall. Ich habe sie nicht angefasst, weil in den Ordnern gerade andere arbeiten.

| Rote Prüfung | Was fehlt | Wer |
|---|---|---|
| `Jedes_Ereignis_hat_seinen_Platz_und_einen_Satz` | Das neue Ereignis `berg.erkundung_zurueck` aus S4e steht noch nicht in `daten/szenen.json` | S5a |
| `Jeder_Schluessel_im_Code_hat_einen_englischen_Text…` | Die Prüfung hält sieben Wortanfänge aus dem Code für fehlende Texte (etwa `szene.du_`, `berg.will_`). Mindestens drei davon stehen in `kern/Szenen` | S5a |

Nach dem Gesamtlauf habe ich den neuesten Stand geholt und nur diese beiden noch einmal laufen lassen, sie waren weiter rot. Unter Windows ist nichts gelaufen.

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
| 3 | **Leichter Schlaf.** Wer leicht schläft, soll Gefahren 20 % eher merken. Wie oft man nachts überhaupt etwas merkt, steht nirgends | Noch ohne Wirkung | Geht nachts eine Lawine ab oder gibt das Zelt nach, wacht einer normal in der Hälfte der Fälle rechtzeitig auf, der leichte Schläfer in 60 %, der tiefe in 39 % |
| 4 | **Länder, die das Konzept nicht nennt.** Welche Rettung gibt es in Schweden, Mexiko oder Südafrika? | Wie in der ähnlichsten Gegend, die genannt ist (Liste unten) | So lassen |
| 5 | **Wer glaubt wem?** Nach P130 halten die anderen einen nach einem Todesfall für schuldig oder unschuldig | Nur die Beziehung zwischen Retter und Gerettetem oder Zurückgelassenem ändert sich | Zusammen mit dem Leben zwischen den Touren bauen |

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
| `RechneTagMitNotfall` statt `RechneTag` aufrufen, sonst läuft der Notfall in den Lagern im Spiel nicht mit. `kern/Leiten` habe ich nicht angefasst | S4e |
| Den Weg ins leere Lager und heim starten (`GehtAlleinHeim`). Gerechnet und geprüft ist er, aufgerufen wird er noch nicht | S4e |
| Den Gruppen Funk und Medizin aus dem Lager mitgeben | S4e |
| Ruhm, wenn einer für tot gehalten wurde und zurückkommt (`TotGeglaubt`) | S4b |
| Die Frage im Notfall und die Meldungen zeigen (`Notfrage`, `AntworteNotfall`, `Notmeldungen`) | S6 |
| Grob gerechnete Gruppen einer Expedition, in denen der Spieler nicht ist, werden nie überfällig | offen |
| Das Fernglas hilft nur in der ersten Suchrunde | offen |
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
| `RED_K_LISTE.md` | Zeilen zu S4.4 nachgezogen. K141 steht auf „Halb“, bis der Heimweg im Spiel startet |

## Zum Nachrechnen

In `spiel/kern.tests`, nach dem Bauen: `umkehr --zahl 1000` für die Tabelle oben, mit `--ohne-rettung` für die Spalte „vorher“. Die eigenen Prüfungen laufen mit `tests --filter Notfall`, `tests --filter Expeditionsnot` und `tests --filter SpalteTests`.

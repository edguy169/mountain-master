# Bericht FIX-13 Teil C: Laden, Seiten, Meldungen und Sätze (Chat S6, 01.01.2027)

## Kurz

- Alle 53 Funde sind behoben oder mit Beleg abgehakt. Einer war schon behoben (17), zwei waren mit anderen erledigt (117, 118).
- Laden ist jetzt nicht mehr zu merken. Dasselbe Spiel, einmal mit und einmal ohne Laden, geht gleich weiter: 20 Abenteuer, 12 Touren, 4 Expeditionen, kein Unterschied. Vorher waren es zwei Touren und zwei Expeditionen.
- Alte Spielstände laden weiter.
- Ansehen, Blättern und Zurück ändern auf keiner Seite etwas.
- Fünf Fragen stehen unten, mein Vorschlag ist jeweils eingebaut.

## Die Funde

| Nr. | Stand | Was der Spieler jetzt sieht | Wo noch gefunden | Prüfung |
|---|---|---|---|---|
| 17 | War schon behoben, mit Prüfung belegt | Nach dem Laden lässt sich die Route am Ausgangspunkt wechseln, der Tag bleibt | Expedition und Tour | `LadenTests.F17` |
| 18 | Behoben | Nach dem Laden steht dieselbe Frage da, auch im Abenteuer und im Notfall | Fragen im Notfall (die hat RETTUNG zur selben Zeit genauso behoben) | `LadenTests.F18, SzenenTests.Im_Notfall` |
| 42 | Behoben | Meldungen von gerade eben gehen beim Laden nicht verloren | Ereignisse und Meldungen vom Körper, am Berg und auf Expedition | `LadenTests.F42` |
| 43 | Behoben | Wer bei Stil, Gebiet oder Jahr blättert und zurückgeht, hat wieder dieselben Leute, dieselbe Route und dieselben Träger | Stil, Gebiet, Berg, Jahr, allein oder mit Partnern | `LadenTests.F43` |
| 44 | Behoben | Jede einzelne Tour ist eine neue Welt, die Toten der alten bleiben nicht | Gefahren, Bekanntschaften, Vermisste | `LadenTests.F44` |
| 114 | Behoben | Hinweise und Fenster sind nach dem Laden wieder offen | Alle Fenster außer Menü und Rückfrage | `LadenTests.F114` |
| 115 | Behoben | Nach dem Laden kommen dieselben Sätze wie ohne Laden | Tour, Expedition, Abenteuer | `ZwillingTests` |
| 116 | Behoben | Die neue Figur behält beim Laden ihre Auswahl an Namen | Geburtstag und Gesicht | `LadenTests.F90` |
| 117 | War durch 43 und 115 miterledigt | „free“ steht auch nach dem Laden im Bericht | nichts weiter | `ZwillingTests` |
| 118 | War durch 115 miterledigt | Ein Ort heißt nach dem Laden wie vorher | nichts weiter | `ZwillingTests` |
| 129 | Behoben | Ein halber Spielstand wird als kaputt gemeldet statt still anders geladen | Jede fehlende oder geänderte Angabe fällt auf. Alte Spielstände laden weiter | `LadenTests.F129` |
| 20 | Behoben | Eine kaputte Abenteuerkarte hält den Start nicht mehr auf, auf der Startseite steht, was fehlt | Alle Karten, Texte und Daten | `DateienTests.F20` |
| 73 | Behoben | Geht innen etwas schief, steht kurz „That did not work. Everything stays as it was.“ da, die alte Wahl bleibt, der Grund steht im Protokoll | Alle Seiten | `DateienTests.F73, Probe` |
| 74 | Behoben | Eine kaputte Karte wird auf der Startseite genannt | Kletterkarten und Abenteuer | `DateienTests.F74` |
| 130 | Behoben | Fehlt eine Textdatei oder ist sie leer, steht es auf der Startseite | Alle Textdateien | `DateienTests.F130` |
| 131 | Behoben | Fehlt ein Eintrag in den Daten, stehen Datei und Eintrag da, und das Spiel startet trotzdem | Alle Datendateien | `DateienTests.F131` |
| 132 | Behoben | Lassen sich die Einstellungen nicht speichern, steht es auf der Seite | Auch beim Beenden | `DateienTests.F132` |
| 24 | Behoben | Eine Route ansehen, packen und mit Back zurück ändert nichts, auch nicht den Wettersatz | Vor der Tour und am Ausgangspunkt | `PlanenTests.F24, Probe` |
| 40 | Behoben | Auf der Packseite wählt man, wann die Flasche aufgesetzt wird: am Gipfeltag, ab einer Höhe oder nur im Notfall | Nur ohne Lager, bei Lagern steht es im Plan | `PlanenTests.F40, Probe` |
| 86 | Behoben | Im Rucksack stehen unterwegs auch Abseilhaken, Flaschen und Funkgerät, die Summe stimmt | Tour und Expedition | `PlanenTests.F86` |
| 90 | Behoben | Wer sein Profil nur ansieht, wird nicht älter | Name, Gesicht, Werte | `LadenTests.F90, Probe` |
| 95 | Behoben | Der Knopf heißt „Add another team“ | nichts weiter | `TexteTests` |
| 97 | Behoben | Ein Gipfel hat überall eine Höhe | Karte, Bericht, Kopfzeile | `PlanenTests.F97` |
| 99 | Behoben | Reicht das Essen für ein Abenteuer nicht, steht es schon beim Packen da | Alle Abenteuer | `PlanenTests.F99, Probe` |
| 112 | Behoben | Der Spieler packt dasselbe Essen wie die anderen Teams | Auch die Nächte, in denen man sich an die Höhe gewöhnt | `PlanenTests.F112` |
| 31 | Behoben | In einem Notfall steht, wer in Not ist, und keine nette Begegnung daneben | Jede Frage um Hilfe | `SaetzeTests.F31` |
| 32 | Behoben | Fehlt etwas im Gepäck, steht „You are packed, but something is missing“ mit dem Namen der Sache | Einzelne Tour, eigene Touren der Kindheit | `SaetzeTests.F32` |
| 33 | Behoben | Die Tour zählt ab dem Moment, in dem man losgehen will | Dauer im Bericht, Tage unten | `SaetzeTests.F33` |
| 34 | Behoben | Im Bericht eines Abenteuers sieht man auf der Karte, wie weit man kam | Auch beim Abbruch | `SaetzeTests.F34, Probe` |
| 46 | Behoben | Bei jedem Toten stehen Tag, Uhrzeit, Ort und Höhe | Lager und Abenteuer (dort die Strecke) | `SaetzeTests.F46` |
| 62 | Behoben | Krankheit und Verletzung stehen beim Namen, niemand mit Ödem heißt ausgeruht | Tour, Expedition, Abenteuer | `SaetzeTests.F62` |
| 64 | Behoben | Wer Fuß und Meilen einstellt, liest auch in Sätzen Meilen | Alle Sätze der Abenteuer | `SaetzeTests.F64` |
| 75 | Behoben | Routenseite, Plan und Berg rechnen die Nächte gleich. The Nose 3 und 3, bei sehr langen Touren ein bis zwei Nächte Unterschied (Everest 30 und 32). Gibt es Lager, steht die Zeile nicht mehr da | Routenseite, Plan, Packen | `SaetzeTests.F75` |
| 77 | Behoben | Auf „Wo und wann“ steht die schwerste Stelle | nichts weiter | `SaetzeTests.F77, Probe` |
| 80 | Behoben | Dunkel und hell werden zur richtigen Uhrzeit erzählt, was nicht mehr stimmt, fällt weg | Sätze zu Sonne und Abend haben Tageszeiten bekommen | `SaetzeTests.F80` |
| 81 | Behoben | Über den eigenen Entscheidungen steht jetzt „What you decided on your own, and why“ | Bericht der Tour | `TexteTests` |
| 82 | Behoben | Nie mehr nur ein Zitat, dabei steht immer, worum es geht | nichts weiter | `SaetzeTests.F82` |
| 83 | Behoben | Kopf und Satz sagen dasselbe Wetter. In der Vorschau steht bei Wolken „changeable“ statt „bad“ | Startseite der Tour und Expedition | `SaetzeTests.F83` |
| 84 | Behoben | Nach „Save for later“ steht „Saved“ mit dem Namen da, und die Linie ist auch bei der nächsten Tour noch da | nichts weiter | `SaetzeTests.F84, Probe` |
| 87 | Behoben | Wer beim Umplanen nichts ändert, behält Route, Namen und Zeit. Auch ein kleiner Umweg macht aus The Nose keine eigene Linie | Freie Route, Bericht | `SaetzeTests.F87, Probe` |
| 88 | Behoben | „Load“ fragt erst, wenn etwas Ungespeichertes verloren ginge | nichts weiter | `SaetzeTests.F88, Probe` |
| 89 | Behoben | „a 8“ und „about 0“ sind weg | „The Nose, frei“ heißt jetzt „free“ | `SaetzeTests.F64` |
| 98 | Behoben | Der höchste Punkt liegt nie unter einer Stelle, an der man war | Lager, Rast, Todesort | `SaetzeTests.F98` |
| 100 | Behoben | Ohne Seil liest man nichts von einem Seil | Neue Bedingung „mit“ für Seil, Zelt, Kocher, Handschuhe, Schlitten | `SaetzeTests.F100` |
| 102 | Behoben | 86 Sätze kommen nur noch, wenn sie stimmen (allein, zu zweit, Schlitten, Aufwachen, Uhrzeit, Wetter) | `berg.en.json` 68, `abenteuer.en.json` 18. Übrig sind rund 55 Sätze, die die Prüfer nur verdächtig fanden, siehe unten | `SaetzeTests.F102, BergtexteTests` |
| 119 | Behoben | Höhen in Namen kommen in der eingestellten Einheit, halb deutsche Lagernamen heißen Camp, Base Camp oder Bivouac | Die echten englischen Namen kommen mit den Karten von G1 | `SaetzeTests.F119` |
| 120 | Behoben | Bei genau eins steht die Einzahl | Zwölf Texte, eine gemeinsame Stelle für alle | `SaetzeTests.F120` |
| 121 | Behoben | Der Satz zum Rückweg erscheint | nichts weiter | `SaetzeTests.F121` |
| 123 | Behoben | Nichts, was vorher zu sehen war, fehlt. Liste unten | nichts weiter | `TexteTests` |
| 124 | Behoben | Die Zeile für Tragtiere gibt es bei der einzelnen Tour nicht mehr | nichts weiter | `SaetzeTests.F124` |
| 126 | Behoben | Ein Abenteuer zeigt höchstens vier Sätze am Tag und nichts doppelt, alles andere steht im Tagebuch | nichts weiter | `SaetzeTests.F126` |
| 127 | Behoben | Auf „Wo und wann“ steht, bis wann oder ab wann der Gipfeltag als Winter zählt | Auch bei Expeditionen | `SaetzeTests.F127, Probe` |
| 128 | Behoben | Nur Notizen im Programm, berichtigt, eine leere Liste ist weg | nichts weiter | keine, man sieht nichts davon |

## Nebenbei gefunden und behoben

- Wer am Ausgangspunkt einen Tag wartete und dann losging, aß unterwegs umsonst, und die Höhe machte ihm nichts. Das hörte erst auf, wenn er am Berg rastete.
- Der Kletterer konnte nach dem Laden mitten im Notfall eine andere Frage bekommen. RETTUNG hat das zur selben Zeit gleich gelöst, ihre Fassung gilt.
- Wer am Ausgangspunkt „andere Leute“ wählte und dann lud, stand nicht mehr auf der Seite Team, sondern wieder im Lager.

## Vorher und nachher gemessen

Nur das Essen nach dem Warten kann Tote und Gipfel ändern. Je Tour zwei Tage gewartet, dieselben Würfel:

| Tour | Tote vorher | Tote nachher | oben vorher | oben nachher | Essen übrig vorher, nachher |
|---|---|---|---|---|---|
| Eiger Nordwand, 300 Leute | 16 | 9 | 4 von 150 | 5 von 150 | 2,7 und 2,5 Tage |
| Eiger Westflanke, 120 Leute | 0 | 0 | 26 von 60 | 26 von 60 | 0,6 und 0,5 Tage |
| The Nose, 120 Leute | 0 | 0 | 57 von 60 | 57 von 60 | 1,6 und 1,3 Tage |

Der Unterschied am Eiger liegt an der Grenze der Streuung.

## Fragen, der Vorschlag ist eingebaut

1. **Kennen sich Überlebende in der nächsten Tour noch?** Jede einzelne Tour ist eine neue Welt. Vorschlag: Nur wer wieder mitkommt, kennt die anderen noch, alles Übrige ist vergessen.
2. **Wann setzt man die Flasche auf?** Die Wahl steht auf der Packseite, aber nur ohne Lager. Vorschlag: Mit Lagern bleibt es beim Plan der Expedition.
3. **Losgehzeit selbst einstellen?** Die Zeile steht auf „Wo und wann“, voreingestellt ist die beste Zeit. Vorschlag: Nur ohne Lager, in den Lagern entscheidet der Tag.
4. **Schwierigkeit auf „Wo und wann“ und auf der Routenseite.** Auf „Wo und wann“ steht die Zahl aus dem Führer (zum Beispiel 3), auf der Routenseite, was der Kletterer von unten schätzt (3 bis 4). Vorschlag: So lassen.
5. **Wie viele Sätze am Tag im Abenteuer?** Vier wie am Berg, das Wichtigste zuerst, der Rest steht im Tagebuch. Vorschlag: So lassen.

## Texte, die nie jemand sah (Fund 123)

Von 122 sind 14 jetzt angeschlossen (Gründe, warum im Lager etwas nicht geht, hat S4e angeschlossen) und 4 waren schon zu sehen (Einwände der Partner). Der Rest ist gestrichen, denn man sieht es schon auf andere Weise oder braucht es nicht:

| Gruppe | Zahl | Warum gestrichen |
|---|---|---|
| Warum eine Kletterart nicht geht, allein gehen, Seilart, Ausgang eines Versuchs | 24 | Was nicht geht, steht gar nicht erst zur Wahl, den Ausgang erzählt die Szene |
| Unfall und Weg aus der Spalte | 14 | Erzählt die Szene, Tote stehen im Bericht |
| Wie jemand zur Entscheidung steht, Stand der Gruppe, Spielweise | 18 | Sagen die Zitate der Leute, die Seite und die Einstellungen |
| Aufgaben, Absagen, Heimgehen, Gipfelstart, Versuche, Ziele, Erzählen | 44 | Gedanken des Leiters, die der Spieler als Leiter selbst trifft |
| Art der Rettung | 5 | Wie lange Hilfe braucht, steht im Notfall da |

## Was offen bleibt, aber nicht hierher gehört

- **Textchat:** In wenigen Lagen gibt es zu wenig passende Sätze, die Liste steht in `BRUECKE.md`. Eine Prüfung ist deshalb rot (`AbenteuertexteTests.In_jeder_Gegend_passen_mindestens_zwei`).
- **Textchat:** Rund 55 Sätze hielten die Prüfer nur für verdächtig, zum Beispiel „Careful, half the gully came down“ ohne Rinne. Eine passende Bedingung gibt es dafür nicht, sie müssten umgeschrieben werden.

## Bilder

In `spiel/fotos`: `fix13c_wo_und_wann.jpg`, `fix13c_losgehzeit.jpg`, `fix13c_flaschenplan.jpg`, `fix13c_innerer_fehler.jpg`, `fix13c_linie_gemerkt.jpg`, `fix13c_laden_fragt.jpg`, `fix13c_umplanen.jpg`, `fix13c_bericht_tour.jpg`, `fix13c_vorraete.jpg`, `fix13c_abenteuer.jpg`, `fix13c_bericht_abenteuer.jpg`.

## Geprüft

- Über die echten Knöpfe: `python3 spiel/probe_oberflaeche.py --nur fix13` (Planen, Flaschen, Meldungen, eine Tour, ein Abenteuer), alles in Ordnung.
- Neue Prüfungen: `kern.tests/Fix13/LadenTests`, `DateienTests`, `PlanenTests`, `SaetzeTests`, `ZwillingTests`.
- 120 zufällige Touren über die Knöpfe mit 123 mal Laden mittendrin und 15 Abenteuer mit 26 mal Laden: keine Sackgasse, nach dem Laden steht dasselbe da.
- **Kein Gesamtlauf.** Er wurde zweimal angefangen: einmal ging der Speicher aus, einmal hätte er über zwei Stunden gedauert. Gelaufen sind stattdessen alle 35 betroffenen Gruppen (Laden, Dateien, Packen, Seiten, Sätze, Szenen, Abenteuer, Notfall, Leiten, Daten, Karten zeichnen, Kindheit). Grün bis auf die Textlücke oben und `SpielstandSeitenTests.Eine_gesperrte_Liste_der_Gegenden_wird_gemeldet`, die auf diesem Rechner schon immer rot ist.

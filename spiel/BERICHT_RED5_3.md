# Bericht RED5, Prüfer 3 (Übergänge)

## Auf einer Seite, in einfachen Worten

Geprüft habe ich, ob beim Übergang von einer Lage in die nächste alles richtig mitkommt. Am Spiel wurde nichts geändert.
Zwölf Fehler sind nachgestellt.

**Die zwei schwersten**
1. Wer sich beim Abstieg von der Gruppe trennt, steht am Abend wieder oben im Lager (F1).
2. Route wechseln während einer Expedition: Lager und Vorräte verschwinden für immer, Leute hoch oben sind sofort unten.
   Am Everest kann man so auf die Nordseite wechseln, das Basislager bleibt aber im Süden, elf Kilometer weg (F9).

**Weitere, die man beim Spielen merkt**
- Zweimal die Route wechseln gibt der Expedition die volle Frist zurück und füllt das Essen neu auf (F10).
- Liegengebliebenes Essen und Sauerstoff kommen als Zeltmaterial zurück (F2).
- Einmal durch die Stile blättern löscht die zusammengestellte Gruppe (F5).
- Im Abenteuer: Wer sich verlaufen hat und allein weitergeht, kennt plötzlich wieder den Weg (F8).
- Stirbt die eigene Figur, erben die neuen Leute die Bekanntschaften der alten, und manche gelten am Berg schon als tot (F7).
- Nach dem Speichern und Laden fehlen noch nicht erzählte Meldungen (F3).
- Stirbt jemand, stehen im Schlussbericht nur Name und Ursache, nicht wo und wann (F12).

**Kleinigkeiten:** Nach dem Laden kann im Abenteuer das Zusammenwachsen um einen Tag anders fallen (F4). Einige Nebengipfel
haben dieselbe interne Nummer (F6). Wer selbst abbricht, liest im Bericht „es gab keinen Weg mehr“ (F11).

**In Ordnung war:** Abbrechen einer Expedition (173 mal), Anführer stirbt, Routenwechsel bei einer einzelnen Tour,
Umplanen mitten in der Wand, die Uhr läuft nie rückwärts, seltene Zusammenstellungen stürzen nicht ab.

**Zwei Fragen an dich**
1. Sollen Verletzungen in die nächste einzelne Tour mitgehen? Heute ist jeder wieder gesund. Mein Vorschlag: so lassen,
   jede einzelne Tour steht für sich.
2. Sollen Tote einer alten Tour am Berg liegen bleiben, wenn die eigene Figur gestorben ist? Mein Vorschlag: nein,
   dann beginnt alles neu.

Stand des Spiels: 6e7076e. Geprüft: Touren, Expeditionen, Abenteuer. Karriere und Kindheit nicht.

Alle Läufe mit eigenen Skripten in `spiel/red5/c/`. Bauen und starten:

```
export MM_KARTEN=<Kartenordner>
dotnet build -c Release spiel/red5/c/pruef
dotnet spiel/red5/c/pruef/bin/Release/net10.0/pruef.dll <Befehl> --repo .
```

## Funde nach Schwere

### F1  Art 3, Schwere A: Wer sich beim Abstieg von der Gruppe trennt, steht am Abend wieder oben

**Was der Spieler erlebt.** Auf einer Etappe abwärts teilt sich die Gruppe (einige gehen für sich). Alle kommen unten an.
Am Abend stehen die abgetrennten Leute trotzdem noch im oberen Lager, von dem sie morgens losgegangen sind. In einem Fall waren das 6 von 8 Leuten.

**Nachstellen.** `teilen --alles --ab 100 --zahl 3000` (bricht nach 8 Fällen ab). Natürlich aufgetreten:
Saat 175 (Jungfrau Guggi 1977, Tag 27, Figuren 1,2,3,4,6,8 von Lager 1 nach 0, stehen in Lager 1),
Saat 207 (Everest, Tag 54, Figur 9 von Lager 2 nach 0, steht in Lager 2), Saat 323 (Guggi 1974, Tag 31, Figur 5).
Erzwungen: `teilen --ab 1 --zahl 40`, 10 von Hand getrennte Gruppen, 10 am falschen Ort.

**Erwartet.** Wer unten angekommen ist, ist im unteren Lager. **Bekommen.** Er ist im oberen Lager.
In 379 Etappen abwärts gab es 4 mit Trennung im Spiel, alle 4 falsch.

**Ursache.** `kern/Entscheiden/BergtourEntscheiden.cs`, `Spalte`: die neue Gruppe bekommt `NurHinunter` nicht mit.
Sie endet deshalb als „Unten" statt „Am Ziel", und `NimmEtappe` in `kern/Leiten/SpielkernLeiten.cs` zählt nur „Am Ziel".

**Wo noch.** `Spalte` lässt auch `NurHin`, `Gipfeltag`, `SchautOben`, `HalbeRationen` und `Umkehrzeit` weg (Verdacht für die Wirkung, nicht nachgestellt).
`Spalte` wird gerufen beim Umkehren eines Teils, bei Begleitung Verletzter, beim Hubschrauber, beim Boten, beim Helfen, bei Begegnungen und beim Spähen.

**Vorschlag.** `Spalte` übernimmt alle Angaben zur Art der Etappe von der alten Gruppe.

### F9  Art 3, Schwere A: Routenwechsel in der Expedition lässt Lager und Vorräte verschwinden

**Was der Spieler erlebt.** Er ist im Basislager, am Berg stehen Lager, und er wählt eine andere Route zum selben Gipfel.
Alle Lager, die nicht auf der neuen Linie liegen, sind weg, samt Essen, Flaschen und Zeltmaterial. Wechselt er sofort zurück,
sind sie nicht wieder da. Wer hoch oben war, ist im selben Augenblick unten, ohne Zeit, Kraft oder Gefahr.
Beginnt die neue Route ganz woanders, bleibt das Basislager trotzdem, wo es war.

**Nachstellen.** `umbau --ab 54 --zahl 1` (Everest, Tag 30, Südostgrat auf Nordostgrat): 13 von 13 Leuten am Berg sind sofort
woanders, einer aus 7734 m im Basislager auf 5308 m; Essen 829 auf 656, Flaschen 33,6 auf 0, Material 288 auf 91 kg.
Die neue Route beginnt 10,8 km neben dem Basislager. Geklickt wie ein Spieler: `klickwechsel --ab 1 --zahl 1` (Everest und Eiger).
`umbau --ab 5 --zahl 1` (Jungfrau, Tag 35): stehende Lager 2 auf 0 auch nach dem Zurückwechseln.
Häufigkeit (`umbau --ab 1 --zahl 180`): 41 Wechsel, 26 mit verschwundenem Vorrat (zusammen 1893 Tagesrationen, 199 Flaschen,
2903 kg), 95 von 395 Leuten am Berg ohne Weg versetzt, 11 mal Beginn der neuen Route mehr als 500 m neben dem Basislager.

**Erwartet.** Vorher gleich nachher plus verbraucht plus zurückgelassen; Zurückgelassenes liegt noch da; jeder geht seinen Weg.
**Bekommen.** Vorräte weg, Leute versetzt.

**Ursache.** `kern/Leiten/Expedition.cs`, `Umstellen`: die neue Lagerliste übernimmt nur Lager auf demselben Feld, die übrigen
fallen mit Inhalt heraus; das Basislager (`alt[0]`) bleibt immer; die Leute werden nur umgesetzt.

**Wo noch.** Dieselbe Funktion nimmt der Leiter in der Krise („andere Route“, `ExpeditionMorgen.cs`): Verdacht,
die Krisenfrage kam in 248 gespielten Expeditionen nie.

**Vorschlag.** Alte Lager bleiben mit Inhalt am Berg und sind beim Zurückwechseln wieder da. Wer oben ist, steigt erst ab.
Liegt der Ausgangspunkt der neuen Route woanders, kostet das Umziehen einen Marsch.

### F2  Art 15 und 3, Schwere B: Liegengebliebenes Essen und Flaschen kommen als Zeltmaterial zurück

**Was der Spieler erlebt.** Kommt eine Last nicht ganz an, liegt der Rest als Depot am Weg. Wird es gefunden, ist alles davon Zeltmaterial.
Essen und Sauerstoff sind weg, dafür gibt es neue Schlafplätze.

**Nachstellen.** `summen --ab 8 --zahl 1 --alles` (Jungfrau Guggi 1989, 9 Leute). Tag 4: Lager 1 bekommt ein Depot von 105 kg aus Essen und Material.
Tag 5: Depot gefunden, Material in Lager 1 steigt von 45 auf 150 kg.
Häufigkeit: `summen --ab 1000 --zahl 100`, 2767 Tage, 91 Tage mit mehr Zeltmaterial als vorher, höchstens 165 kg auf einmal; kein anderer Grund gefunden
(71 mal lag das Depot schon morgens da, 20 mal entstand und endete es am selben Tag).

**Erwartet.** Essen bleibt Essen, Flaschen bleiben Flaschen. **Bekommen.** Alles wird Material.

**Ursache.** `kern/Leiten/ExpeditionTag.cs`, `Bringe`: in `DepotKg` wandert nur ein Gewicht, beim Bergen wird es zu `MaterialKg`.

**Vorschlag.** Das Depot merkt sich Essen, Flaschen und Material getrennt.

**Dazu Verdacht (Art 14, noch nicht nachgestellt).** Meldet das Spiel das Depot als nicht mehr gefunden (`berg.depot_weg`), wird `DepotKg` nicht gelöscht
und kann später doch wieder auftauchen. Nur aus dem Lesen derselben Zeile; in 160 Expeditionen kam die Meldung nie.

### F3  Art 28, Schwere B: Nach dem Laden fehlen offene Meldungen der Tour

**Was der Spieler erlebt.** Er geht los, speichert, lädt. Die noch nicht erzählte Meldung (Aufbruch, jemand schaut mit dem Fernglas) ist weg.
Tagebuch und Erzähltext am Berg sind andere als ohne Speichern, auch die Reihenfolge der Sätze danach.

**Nachstellen.** `zwilling --ab 18 --zahl 1` (Half Dome, Southwest Face, 1975): speichern und laden direkt nach „los", Klick 12 zeigt anderen Text,
„berg.aufbruch" fehlt im Tagebuch. Ebenso `--ab 10` (Doldenhorn 1964) und `--ab 28` (Great White Throne 1973).
Gegenprobe `zwilling --ab 10 --zahl 30 --ohne` (zweimal ohne Laden): 0 Unterschiede in 1028 Klicks. Mit Laden: 6 von 30 Touren mit anderem Text.

**Erwartet.** Gleich wie ohne Speichern. **Bekommen.** Meldung weg, anderer Text.

**Ursache.** `kern/Entscheiden/BergtourSpeicher.cs` speichert `Bergtour.Ereignisse` nicht. Solange noch kein Erzähler läuft, liegen die Meldungen nur dort.

**Wo noch.** Gleiche Liste `Expedition.Ereignisse` wird auch nicht gespeichert; in den Läufen war sie beim Speichern immer leer (Verdacht nur für Meldungen außerhalb eines Tages).

**Vorschlag.** Offene Meldungen mitspeichern.

### F5  Art 3, Schwere B: Einmal durch die Stile blättern löscht die zusammengestellte Gruppe

**Was der Spieler erlebt.** Er stellt eine Gruppe zusammen, geht zurück zum Ziel und drückt beim Stil den Pfeil nach rechts.
Sobald er nur vorbeikommt an „Allein", sind alle Begleiter gelöscht, auch selbst erstellte. Kommt er an „ohne Seil" vorbei,
bleibt außerdem „frei" eingeschaltet. Beim Ankommen auf einem anderen Stil ist nichts davon zurück.

**Nachstellen.** `stil --ab 1 --zahl 10` (Everest und Matterhorn): 5 Leute, Alpinstil, frei aus, dann den Stil einmal durchblättern.
20 von 20 Proben: Gruppe danach 1 statt 5, „frei" an statt aus.

**Erwartet.** Erst wer mit „Allein" losgeht, ist allein; wer nur durchblättert, behält Gruppe und Einstellungen.
**Bekommen.** Gruppe weg, „frei" an.

**Ursache.** `kern/Seiten/Spiel/SpielwerteZiel.cs`, `SetzeStil`: entfernt die Leute schon beim Anzeigen des Stils und setzt `Frei`, ohne es zurückzunehmen.

**Wo noch.** Gleicher Weg schaltet Flaschen aus (bei Stilen ohne Träger) und verstellt die Zahl der Hochträger.
In der Karriere nimmt `SpielwerteEigene.cs` das „frei" wieder zurück, hier nicht.

**Vorschlag.** Gruppe, „frei", Flaschen und Träger erst beim Weitergehen an den Stil anpassen; die Wahl des Spielers bleibt gespeichert.

### F7  Art 14, Schwere B: Nach dem eigenen Tod erben die neuen Figuren Bekanntschaften und Leiche der alten

**Was der Spieler erlebt.** Seine Figur stirbt, er beginnt eine neue Tour. Die frisch gewürfelten Leute gelten schon als Seilpartner
und haben Vertrauen und Sympathie zueinander. Am Berg ist außerdem ein Toter vermerkt, dessen Nummer jetzt jemand Lebendes trägt, auch die eigene Figur.

**Nachstellen.** `erbe --ab 1 --zahl 20` (Matterhorn, eigene Figur stirbt, „neue Tour", Gruppe würfeln). 13 neue Gruppen:
13 mit geerbten Seilpartnern, 9 mit geerbten Beziehungen, 13 mit einer Nummer, die als Toter am Berg liegt. Noch vor dem ersten Schritt.

**Erwartet.** Neue Leute kennen sich nicht und sind nicht tot. **Bekommen.** Sie übernehmen die Vorgeschichte.

**Ursache.** `kern/Seiten/Spiel/Spielwerte.cs`, `NeueTour`: `Kartei.Leeren()` fängt wieder bei Nummer 1 an, aber Tote am Berg,
Seilpartner, Beziehungen und offene Rettungen bleiben stehen.

**Wo noch.** `SpielkernFern.cs` leert beim Wechsel genau diese Listen mit (Körper, Beziehungen, Linienbuch, Lagerbuch, Vermisste, Einsätze), `NeueTour` nicht.

**Dazu Verdacht.** Findet eine spätere Gruppe einen Toten aus einer früheren Tour, stünde in der Meldung „?" oder der Name eines Neuen.
Ein Finden am Berg ließ sich nicht herbeiführen (Versuche mit `wieder`).

**Vorschlag.** Nummern nie neu vergeben und beim Neubeginn alles leeren, was an Nummern hängt. Ob Tote einer alten Tour am Berg bleiben sollen, braucht eine Entscheidung
(Vorschlag: nein, jede Tour ist eine neue Welt).

### F8  Art 3, Schwere B: Verlaufen? Wer allein weitergeht, kennt den Weg wieder

**Was der Spieler erlebt.** Im Abenteuer hat sich die Gruppe verlaufen. Das Spiel fragt, was er tut, und bietet „Allein" an.
Er trennt sich und ist sofort nicht mehr verlaufen. Die anderen bleiben es.

**Nachstellen.** `abent --ab 1 --zahl 1600` (Spieler wählt „Allein", sobald er verlaufen ist). 48 solche Trennungen, z. B. Ténéré Saat 54 Tag 6,
Sahara West Ost Saat 72 Tag 160. In 12 davon waren die anderen am Abend noch verlaufen, der Spieler nicht.
Erzwungen geteilt (1300 mal): die neue Gruppe ist nie verlaufen, auch wenn die alte es war.

**Erwartet.** Wer sich verlaufen hat, ist auch allein verlaufen. **Bekommen.** Die Trennung heilt das Verlaufen.

**Ursache.** `kern/Abenteuer/AbenteuerEntscheiden.cs`, `Trenne`: `Verirrt` und `Verirrtage` gehen nicht mit.

**Wo noch.** `Trenne` lässt auch `HalbeRationen` (wird am nächsten Abend neu gesetzt) und `KameleOhne` weg: die Kamele der neuen Gruppe
fangen mit dem Durst von vorn an (erzwungen nachgestellt, Wirkung im Spiel nicht). `Trenne` läuft bei „Allein", beim Teilen der Gruppe
und wenn Verletzte zurückgelassen werden. Gleiches Muster wie F1.

**Vorschlag.** Die neue Gruppe übernimmt alle Angaben zum Zustand der alten.

### F10  Art 3, Schwere B: Route wechseln setzt die Frist zurück und füllt die Vorräte auf

**Was der Spieler erlebt.** Er ist mit der Expedition im Basislager, am Berg steht noch nichts, und er wechselt die Route.
Die Expedition beginnt heimlich neu: Tag 0, volle Frist, frisches Essen. Der Kalender läuft weiter. So lässt sich die Frist
beliebig verlängern. Zusammen mit F9 geht das auch später: der erste Wechsel räumt den Berg leer, der zweite beginnt neu.

**Nachstellen.** `klickwechsel --leer --ab 8 --zahl 1` (Eiger West Flank und zurück): vorher Tag 10, 39 von 49 Tagen übrig,
Essen 107; nachher Tag 0, 49 von 49, Essen 127, gleiches Datum. In 12 solchen Proben gab es 8 mal mehr Tage als vorher.
Dazwischen zieht auch das Basislager ohne Marsch an den neuen Ausgangspunkt. Ein vorher gestorbener Begleiter blieb
in allen 12 Proben erhalten.

**Erwartet.** Beginn und Frist bleiben. **Bekommen.** Neue Expedition.

**Ursache.** `kern/Seiten/Spiel/SpielwerteRoute.cs`, `FertigGepackt`: steht nichts am Berg, ruft es `StarteExpedition`
statt umzubauen.

**Vorschlag.** Läuft schon eine Expedition, immer umbauen, nie neu beginnen.

### F12  Art 3, Schwere B: Beim Tod fehlen im Bericht Ort und Zeit

**Was der Spieler erlebt.** Im Schlussbericht steht nur „Deaths: You (fall)“ oder „Deaths: Shinji Watanabe (fall)“.
Wo und wann, steht nicht da. Fester Prüfstein aus Abschnitt 5: jeder Tod hat Ort, Zeit und Ursache, und alle drei stehen im Bericht.

**Nachstellen.** `tod --ab 41 --zahl 1` (Einzeltour, die eigene Figur stürzt im Spiel). `tod --ab 1 --zahl 60`: 47 Berichte mit
10 Todeszeilen, alle ohne Ort und Zeit. (Die 37 Berichte „ohne den Namen“ in dieser Ausgabe zählen nicht: der erzwungene
Tod geht in der Einzeltour am Tourprotokoll vorbei.) Abenteuer nur gelesen, nicht nachgestellt.

**Ursache.** Die Zeile wird nur aus Name und Ursache gebaut: `kern/Szenen/Tourende.cs` (Tour),
`kern/Seiten/Spiel/SpielwerteExpedition.cs` (Expedition), `SpielwerteAbenteuer.cs` (Abenteuer).

**Wo noch.** Alle drei Berichtsarten. **Vorschlag.** Ort, Tag und Uhrzeit wie bei den Gipfeln mit in die Zeile.

### F4  Art 28, Schwere C: In Abenteuern verschiebt sich nach dem Laden die Woche für das Zusammenwachsen

**Was der Spieler erlebt.** Kaum etwas; wann zwei Leute durch gemeinsames Gehen vertrauter werden, kann um einen Tag anders fallen.

**Nachstellen.** `zwilling --abenteuer --ab 47 --zahl 1` und `--ab 55`: `zusammenhalt.woche` ist nach dem Laden um einen Tag anders.
`zwilling --abenteuer --ab 1 --zahl 120`: 4765 Klicks, 396 mal geladen, genau diese 2 Läufe anders.

**Ursache.** `kern/Leiten/Zusammenhalt.cs`, `Speichern` gibt nichts zurück, wenn Streit, Tage, Erlebtes und Tote leer sind; dann geht `_woche` verloren.

**Wo noch.** Dieselbe Klasse läuft in Expeditionen. **Vorschlag.** Die Woche mitspeichern, sobald sie gesetzt ist.

### F6  Art 15, Schwere C: 21 Nebengipfel haben dieselbe Kennung wie ein anderer

**Was der Spieler erlebt.** In den Läufen nichts. Von zwei verschiedenen Gipfeln gleicher Höhe zählt für die Liste der Namen nur der erste.

**Nachstellen.** In `daten/massivliste.json` alle `ziele`-Kennungen zählen: 21 kommen zweimal vor, z. B. `NEBEN_1_1_PUNKT_5_625_5625_M_5625`
(zwei Punkte mit verschiedener Lage). Alle haben 0 Routen.

**Erwartet.** Jede Kennung einmal. **Bekommen.** 21 doppelt.

**Ursache.** Die Kennung wird aus Gebiet, Name und Höhe gebildet; zwei unbenannte Punkte gleicher Höhe fallen zusammen.

**Wo noch.** In den Karten: 9073 Routenkennungen, innerhalb einer Karte keine doppelt, 6 gibt es in je zwei Karten
(Mitre Peak, Mount Russell, Mount Baker, je zwei Berge gleichen Namens).

**Vorschlag.** Die Lage in die Kennung aufnehmen oder durchnummerieren.

### F11  Art 3, Schwere C: Selbst abgebrochen, im Bericht steht „no way to go on“

**Was der Spieler erlebt.** Er bricht die Expedition ab. Der Bericht sagt, es habe keinen Weg mehr gegeben.

**Nachstellen.** `abbrechen --ab 1 --zahl 10` (geklickt: Planung, absagen, ja): in 10 von 10 Berichten „How it ended: No way to go on“.
Laut Code steht stattdessen „finished“, wenn schon jemand oben war (nicht nachgestellt).

**Ursache.** `kern/Leiten/ExpeditionMorgen.cs`, `BrichAb`: es gibt keinen eigenen Ausgang „abgebrochen“.

**Vorschlag.** Einen eigenen Ausgang dafür.

## Liste der Übergänge (Punkt 1)

| Übergang | Muss mitwandern | Stand |
|---|---|---|
| Gruppe geteilt | Leute, Ort, Führer, Seil, Zelt, Medizin, Funk, Etappenziel | **F1** |
| Last nicht angekommen, Depot | Essen, Flaschen, Material | **F2** |
| Speichern und Laden | alles, auch offene Meldungen | **F3, F4** |
| Nächste Tour nach eigenem Tod | Nummern, Seilpartner, Beziehungen, Tote am Berg | **F7** |
| Teilnehmer weggeschickt, Gruppe aufgelöst | Kartei, Gruppe | 719 Weggeschickte: nach Start, Ende, neuer Tour und 5 Jahren nirgends mehr in Gruppen oder Namen |
| Stil gewechselt vor dem Start | Gruppe, „frei", Flaschen, Träger | **F5** |
| Leiter oder Führer stirbt (Expedition) | Rolle, Rat, Gipfeleintrag | 120 Expeditionen, 360 Tote, 70 mal der Leiter: kein toter Leiter im Amt, kein Toter in zwei Gruppen, am fremden Seil oder als Führer am Gipfel |
| Lager nicht mehr da | Leute, Essen, Flaschen, Material | 40 Expeditionen: niemand wohnt in einem Lager, das nicht steht |
| Route gewechselt, Expedition (Lager verlegt) | Leute, Lager, Essen, Flaschen, Material, Seile, Frist | 41 Wechsel (`umbau --ab 1 --zahl 180`): **F9**; 12 Klickproben ohne Lager (`klickwechsel --leer --ab 1 --zahl 120`): **F10** |
| Route gewechselt, Einzeltour am Ausgangspunkt | Leute, Essen, gewartete und erkundete Tage | `einzel --ab 1 --zahl 120`: 59 mal hin und zurück geklickt, alles gleich. Nur die geplante Aufbruchszeit wird neu gerechnet (2 mal 30 Minuten anders), es war noch niemand unterwegs |
| Umplanen mitten in der Wand | Ort, Leute, Essen, Flaschen, Uhr | `wand --ab 1 --zahl 150`: 27 mal geklickt, in Ordnung (in einem Fall war die Gruppe umgedreht und ein Stück abgestiegen) |
| Abbruch | Leute, Lagerbestand | `abbruch --ab 1 --zahl 300`: 173 Expeditionen, alle nach höchstens 4 Tagen zu Ende, kein Lebender oben, kein Vorrat mehr geworden, Liegengebliebenes bleibt liegen; Meldung falsch: **F11** |
| Heimreise, nächste Tour | Körper, Ausrüstung, Leute | Überlebende Begleiter kommen mit, mit neuem, gesundem Körper (Frage 1 oben) |
| Jemand wird für tot gehalten | Person, Bericht, nächste Tour | `vermisst --ab 1 --zahl 8`: 8 mal erzwungen, kommt laut Bericht allein ins Dorf und ist wieder dabei, das passt. Von selbst kam es in 187 beendeten Expeditionen nie vor |
| Tod | Ort, Zeit, Ursache im Bericht | **F12** |
| Abenteuer: Gruppe geteilt | Essen, Wasser, Tiere, Funk, Medizin, Zelte, Zustand | 277 Trennungen im Spiel, 1300 erzwungene: Summen stimmen, niemand doppelt; **F8** |
| Abenteuer: Anführer stirbt | Führung | 1600 Abenteuer, 204 Tote: nie ein toter oder fehlender Anführer, kein Vorrat unter null |

## Je Art

| Art | Gefunden | Versucht |
|---|---|---|
| 3 halb ausgeführt | F1, F2, F5, F8, F9, F10, F11, F12 | 379 Etappen abwärts, 10 erzwungene Trennungen, 1600 Abenteuer und 1300 erzwungene Trennungen dort, 120 Expeditionen mit 360 Toten, 20 Stilproben, 10 geklickte Abbrüche, 41 Routenwechsel, 59 und 27 Wechsel bei Einzeltouren, 173 Abbrüche |
| 4 seltene Kombination | nichts abgestürzt (F5 fiel beim Aufbau auf) | 154 ganze Touren über die Klicks (`kombi --ab 0 --zahl 150` plus 4 gezielte), jedes mögliche Paar kam vor |
| 14 Abgeschaltetes kommt zurück | F7, Verdachte unten | 719 Weggeschickte (`entfernt`), 41 erzwungene Tode in Touren (`entfernt --tod`), 360 Tote in Expeditionen (`wechsel`), 13 mal neue Tour nach eigenem Tod (`erbe`), 8 mal für tot gehalten (`vermisst`), 12 mal Routenwechsel nach einem Tod |
| 15 der letzte Eintrag gewinnt | F2, F6 | 160 Expeditionen: Essen, Flaschen, Medizin nie mehr geworden; alle Kennungen in massivliste und allen Karten gezählt |
| 28 nach dem Laden anders | F3, F4 | 30 Klettertouren und 120 Abenteuer je mit und ohne Laden, mit Anzeige |

### Feste Prüfsteine

`steine --ab 1 --zahl 300`: 300 geklickte Spiele, 14878 Blicke auf Gruppen. Uhr und Kalender liefen nie zurück. In 711 Wegen
folgt jedes Feld auf einen Nachbarn, außer 3 mal an Pendelquerungen in einem Yosemite-Spiel (so gewollt).
Zweimal sprang eine Gruppe beim Vorspulen weit: beides Überschreitungen mit Abstieg auf der anderen Seite. Jede Gruppe mit Lebenden endete
unten, am Etappenziel, gerettet (1) oder festsitzend am Wegbeginn (1); Überschreitungen enden unten auf der anderen Seite.
Nicht erfüllt: Vorräte bei F2 und F9, Ort bei F1, Todeszeile bei F12, Kennungen bei F6.

## Verdachte (nicht nachgestellt)

- F1: weitere Angaben, die beim Trennen verloren gehen.
- F2: ein als verschwunden gemeldetes Depot taucht wieder auf.
- F3: offene Meldungen der Expedition werden nicht gespeichert.
- F7: eine spätere Gruppe findet einen Toten aus einer alten Tour und liest „?“.
- F9: derselbe Verlust, wenn der Leiter in der Krise die Route wechselt.

## Was nicht geprüft werden konnte

- Krisenfrage der Expedition mit Routenwechsel (kam nie).
- Geld, Rekorde, Funk, Seile und Kenntnis der Route beim Routenwechsel: nicht eigens gezählt.
- Absagen vor dem Losgehen: nur nebenbei in den Klickläufen, nicht eigens gezählt.

## Kombinationen (Punkt 4)

Gewählt über die Klicks des Spielers: Gegend (8), Stil (6), frei, Flaschen, Hochträger, Monat (4), Jahr (3), Route, Leute (1, 2, 5, 10), zweites Team, endgültiger Tod.
154 Spiele bis zum Bericht, 0 Abstürze, keines hing. Nicht möglich und deshalb nicht gespielt:
Träger und Flaschen mit Träger außerhalb von Everest, K2 und Cordillera Blanca (dort gibt es keine), Träger und Flaschen bei Selbstständig, Alpinstil und Allein,
mehr als eine Person bei Allein, „ohne Seil" ohne „frei". Die Saat der vier Zusatzspiele steht nicht im Plan; Befehl:
`KOMBI_EXTRA="gegend=massiv_07_matterhorn,stil=3,leute=5" ... kombi`.

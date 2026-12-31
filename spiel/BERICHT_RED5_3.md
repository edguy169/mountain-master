# Bericht RED5, Prüfer 3 (Übergänge), Zwischenstand 3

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
| Route gewechselt | Seile, Lager, Last, Wissen | noch offen |
| Abbruch | Leute, Lagerbestand | noch offen |
| Heimreise, nächste Tour | Körper, Ausrüstung, Geld, Beziehungen | noch offen |
| Abenteuer: Gruppe geteilt, Anführer stirbt | Essen, Wasser, Tiere, Funk, Medizin | noch offen |

## Je Art

| Art | Gefunden | Versucht |
|---|---|---|
| 3 | F1, F2, F5 | 379 Etappen abwärts, 10 erzwungene Trennungen, 120 Expeditionen mit 360 Toten, 20 Stilproben |
| 4 | nichts abgestürzt (Fund F5 beim Aufbau der Spiele) | 154 ganze Touren über die Klicks, `kombi --ab 0 --zahl 150` plus 4 gezielte; jedes mögliche Paar kam vor |
| 14 | F7, 2 Verdachte (Depot, Fund einer alten Leiche) | 719 Weggeschickte (`entfernt`), 41 erzwungene Tode in Touren (`entfernt --tod`), 360 Tote in Expeditionen (`wechsel`), neue Tour nach eigenem Tod 13 mal (`erbe`) |
| 15 | F2, F6 | 160 Expeditionen, Essen, Flaschen, Medizin: nie mehr geworden; Kennungen in massivliste und allen Karten gezählt |
| 28 | F3, F4 | 30 Kletter-Touren und 120 Abenteuer je mit und ohne Laden |

## Kombinationen (Punkt 4)

Gewählt über die Klicks des Spielers: Gegend (8), Stil (6), frei, Flaschen, Hochträger, Monat (4), Jahr (3), Route, Leute (1, 2, 5, 10), zweites Team, endgültiger Tod.
154 Spiele bis zum Bericht, 0 Abstürze, keines hing. Nicht möglich und deshalb nicht gespielt:
Träger und Flaschen mit Träger außerhalb von Everest, K2 und Cordillera Blanca (dort gibt es keine), Träger und Flaschen bei Selbstständig, Alpinstil und Allein,
mehr als eine Person bei Allein, „ohne Seil" ohne „frei". Die Saat der vier Zusatzspiele steht nicht im Plan; Befehl:
`KOMBI_EXTRA="gegend=massiv_07_matterhorn,stil=3,leute=5" ... kombi`.

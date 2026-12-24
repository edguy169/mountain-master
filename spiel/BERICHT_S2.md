# Bericht S2, Kletterer

Stand 24.12.2026. Alle vier Pakete und der Nachtrag S2.5 sind fertig und hochgeladen. Der letzte Gesamtlauf hatte 114 Prüfungen ohne Fehler, alle Proben sind gleich wie die Vorlagen. Gelaufen ist alles unter Linux, nicht unter Windows.

## Die vier Pakete

| Paket | Stand | Geprüft |
|---|---|---|
| Fähigkeiten, Talent, Schwerpunkt, 66 Eigenschaften, Speichern | fertig | Würfelt gleich wie die Vorlage, nie Gegensätze zusammen (20.000 Würfe), 1.000 Kletterer kommen nach dem Laden genau gleich zurück |
| Neuer Kletterer | fertig | Namen gleich wie die Vorlage, 4.000 gewürfelte Entwürfe alle gültig, falsche Angaben werden mit Grund abgewiesen |
| Vorlagen und Zufallsteam | fertig | 10.000 aus Vorlagen gewürfelt, jede Grenze hält, kein Name doppelt |
| Aussehen | fertig | Gleich wie die Vorlage, eigene Wahl geht vor dem Würfel, Bart und Haare wachsen unterwegs, neues Bild je Jahrzehnt |

## Viele Kletterer

| Kletterer | Erzeugen | Speicher | Spielstand | Spielstand laden |
|---|---|---|---|---|
| 100 | 0,02 s | 0,04 MB | 0,04 MB | 0,01 s |
| 1.000 | 0,3 s | 0,4 MB | 0,4 MB | 0,03 s |
| 3.000 | 1,0 s | 1,0 MB | 1,1 MB | 0,08 s |

Alles wächst nur mit der Zahl der Kletterer. Die Angaben für 3.000 Bilder dauern zusammen unter 1 s (ohne das Zeichnen).

Beim Rechnen wird keine Datei gelesen oder geschrieben. Geprüft, indem die Daten nach dem Laden gelöscht werden und dann weitergerechnet wird.

Die beiden Tests „alte gegen junge Woche“ und „30 Jahre“ kommen erst mit den Spielwochen. Ihr Platz ist `spiel/kern.tests/Kletterer/LangzeitTests.cs`.

## Nachtrag S2.5: Das Team passt zur Route

| Punkt | Stand |
|---|---|
| Gewürfeltes Team zur Route, Obergrenze nach P334 | fertig |
| Alter 20 bis 40 bei Vorlagen und Teams, Elite ab 25, eigener Kletterer 18 bis 23 | fertig |
| Darjeeling nach den Anteilen der Namensdaten, der Spieler darf wählen | fertig |
| Südkorea in den Länderanteilen | fertig |
| Allrounder, volle Namenlisten, Vorlieben (Antworten 3, 4, 7) | waren schon so |

Mit dem Nachtrag umgesetzt, weil es im Konzept steht: Aus Osteuropa hat ab 24 niemand niedriges Talent. Aus der Sowjetunion ist bis 1989 ab 24 auch normales Talent möglich.

Die Stelle für das genaue Einschätzen nach P170 (S4.1) ist `Teamwahl.Gewachsen` in `spiel/kern/Kletterer/Teamwahl.cs`.

### Geprüft: jede Route einmal gewürfelt

Nie mehr als ein Elite, Schwerpunkt passt, zu leicht gibt Amateur, zu schwer gibt einen Elite und sonst Land vorn.

| Stufe des Teams | Yosemite (71 Routen) | Eiger, Mönch, Jungfrau (67 Routen) |
|---|---|---|
| Amateur | 17 | 34 |
| guter Amateur | 2 | 15 |
| sehr gut | 30 | 11 |
| im Land vorn | 2 | 1 |
| Land vorn und ein Elite | 20 | 6 |
| Leute für Eis und Mixed | 0 | 46 |

Routen ohne schwerste Stelle (dort kommt ein Amateur Team):

- El Capitan, Wanderweg (`MM_NEU_EL_CAPITAN_WANDERWEG`)
- Lost Arrow, Seilquergang (`MM_NEU_LOST_ARROW_SEILQUERGANG`)
- Mount Watkins, Nordrücken (`MM_NEU_MOUNT_WATKINS_NORDRUECKEN`)

### Südkorea, die Rechnung

| Spalte | Rechnung | Anteil |
|---|---|---|
| 1963 | 10 von 620 erzeugten Kletterern zum Start | 1,61 % |
| 1970 bis 2020 | 1 von 42 Neuen je Jahr (Nachwuchs 37 bis 47, Mitte 42) | 2,38 % |

Die anderen 34 Länder sind in jeder Spalte im gleichen Verhältnis verkleinert, jede Spalte ergibt 100 %.

Nebenwirkung: Der Probelauf am Ende von `verfahren/spiel/namen.py` (nur beim direkten Starten) bricht jetzt ab, weil er für Südkorea keine Bergregion findet. Die Proben und das Spiel sind nicht betroffen. Die Vorlage bleibt laut Auftrag unverändert.

## Offene Fragen, jeweils mit Vorschlag

| Nr. | Frage | Jetzt gebaut | Vorschlag |
|---|---|---|---|
| 1 | Zählen Haken beim Würfeln? Sie ändern die Stufe bei 39 Routen in Yosemite und 25 am Eiger. Stellen nur mit Bohrhaken zählen dabei als leicht (Wert 4), die Japaner-Direttissima am Eiger bekommt so nur gute Amateure | Ja, alle Haken zählen, wie bei „schaffst du“ | Haken in Rissen zählen, reine Bohrhakenstellen beim Würfeln nicht |
| 2 | Ab welcher Höhe zählt statt Fels oder Eis die Höhe? | ab 7.000 m Gipfel, wie bei Vereinen und Stiftungen | so lassen |
| 3 | Gemischte Routen: Welche Leute kommen? Felsleute wären im Eis oft zu schwach | Eis und Mixed, sobald das Eis höchstens 1 unter dem Fels liegt | so lassen |
| 4 | Stellt der Spieler selbst auf Elite, sind dann alle Elite? | ja, seine Wahl gilt für alle | so lassen |

## Annahmen, weil das Konzept nichts sagt

- Der Würfel beim eigenen Kletterer nimmt jedes Land gleich oft. Mitkletterer kommen nach den Länderanteilen aus dem Konzept.
- Namen haben höchstens 30 Zeichen. Namen echter Bergsteiger und der vorgefertigten Figuren sind gesperrt.
- Beim eigenen Kletterer müssen die Punkte genau aufgehen.
- Sherpa kann man überall sein, wo die Namensdaten Sherpas führen.
- Der Geburtstag ist gewürfelt, am 1. Januar ist man so alt wie gewählt.
- Die gewürfelte Kapuze ist eine Fellkapuze.

## Abweichungen von den Vorlagen

- Die Vorlage für Gesichter kennt keine Frisuren für gewürfelte Leute. Dazugebaut nach Konzept, je Jahrzehnt eine neue.
- Die Miene wechselt in der Vorlage je Jahrzehnt. Nach Konzept wird sie einmal beim Entstehen festgelegt.
- Der Namensvergleich läuft mit 1.200 statt 3.000 Sherpa Namen, weil die Vorlage bei 3.000 abbricht.
- `daten/herkunft.json` hat noch eine ältere Liste, welches Talent in welcher Gegend häufig ist. Benutzt wird die neuere in `daten/eigenschaften_verteilung.json`.

## Für den Oberflächen Chat (S6)

- Die Angaben zum Zeichnen liefert `Spielkern.Bild(kletterer, datum, befinden)`. Form, Frisur, Bart, Miene, Alter und Helm sind fertig gerechnet. Die Farben und Maße für den Zeichner (bisher in `oberflaeche/gesichter/wuerfel.py`) muss die Oberfläche noch daraus machen.
- Neuer Kletterer über `Spielkern.NeuerKletterer()`, Prüfen mit `Pruefe()`, Anlegen mit `Fertig()`. Vorlagen über `Vorlage.Alle`, Zufallsteam über `Spielkern.Zufallsteam(route, anzahl, jahr, stufe, frei)`, die Gegend muss betreten sein. `stufe` nur, wenn der Spieler sie selbst umstellt. `Spielkern.Anspruch(route)` sagt, was die Route verlangt.
- Die Namen aller Auswahlen (Frisur, Haarfarbe, Bart, Kopf, Herkunft, Stufen, Länder) stehen in `Bezeichnungen.cs` und in beiden Sprachdateien.

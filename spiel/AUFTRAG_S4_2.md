# Auftrag S4 zweiter Teil und S5.1

Stand 24.12.2026. Grundlage sind Coding-Plan v8 und Konzept v449 (nach der P-Nummer suchen). Es gelten die „Regeln für alle drei Chats“ aus `spiel/AUFTRAG_S4.md`. Vorher `spiel/BERICHT_S4a.md` lesen, darauf baut alles auf.

| Teil | Pakete | Ordner | Vorlage |
|---|---|---|---|
| S4c Notfall | S4.4 | `spiel/kern/Notfall/` | `verschollen.py`, `heimweg_probe.py`, `krise.py` |
| S4d Andere Teams | S4.6 | `spiel/kern/Teams/` | `am_selben_berg_probe.py`, `begegnung_probe.py` |
| S4e Expedition | S4.7, S4.8 | `spiel/kern/Leiten/`, `spiel/kern/Lager/`, `spiel/kern/Spielstand/` | `anmarsch_probe.py`, `akklimatisieren_probe.py` |
| S5a Szenen | S5.1 | `spiel/kern/Szenen/` | keine |

Prüfungen in gleichnamigen Ordnern unter `spiel/kern.tests/`. Dazu gehören jeweils die Zeilen „Kommt noch“ in `spiel/RED_K_LISTE.md`, die das eigene Paket nennen. Am Ende steht dort, was davon jetzt stimmt.

**Wer darf was ändern.** `kern/Entscheiden/` gehört jetzt keinem allein. Dort nur kleine Anschlüsse, sofort hochladen. `kern/Leiten/` gehört S4e, die anderen rufen es nur auf. `kern/Wert/` und `kern/Linien/` gehören S4b, `kern/Seiten/` und die Oberfläche gehören S6. Neue Texte unter `notfall.`, `teams.`, `expedition.` und `szene.`

## S4c Notfall (S4.4)

Konzept P178, P192, P308, dazu alles, worauf dort verwiesen wird. Heute endet eine Tour mit „braucht Hilfe“, ab jetzt geht sie weiter.

- Vermisst nach den Zeiten aus P178, suchen, wer sucht, wie lange, finden oder nicht. Verirren und wieder herausfinden.
- Rettung aus der eigenen Gruppe, aus anderen Lagern, aus dem Tal, Funk und Hubschrauber nach Jahr und Gegend (`daten/rettung_regionen.json`).
- Heimweg der Verletzten, Tote bergen oder zurücklassen, wer verschwunden bleibt und was die anderen darüber wissen.
- Überfällige Gruppen einer Expedition, siehe „Was noch fehlt“ in `BERICHT_S4a.md`.
- Andere Teams als Helfer kommen über eine kleine Schnittstelle, die S4d füllt. Bis dahin gibt es keine.

## S4d Andere Teams (S4.6)

Konzept P80, P93, P116, P328, P163, P165, P140.

- Hobbygruppen nach dem Andrang von Region, Jahr und Monat, selbst angelegte Teams, ab 1995 Firmen am Everest (`daten/firmen_am_berg.json`). Keine großen Expeditionen aus der echten Geschichte.
- Alle klettern mit denselben Regeln am Berg. Wer weit weg vom Spieler ist, wird gröber gerechnet, mit demselben Ergebnis im Schnitt.
- Begegnen, vorlassen, Stau, Steine auf andere, Seile und Lager mitbenutzen, zusammenschließen, helfen.
- Tempo: Ein Tag mit 100 Leuten am Eiger bleibt unter 5 Sekunden, die Zeit wächst nur mit der Zahl der Leute.

## S4e Expedition (S4.7, S4.8)

S4a hat die Expedition Tag für Tag und einen Teil des Basislagers schon gebaut. Zuerst nachsehen, was fehlt, nichts doppelt bauen.

- **Anmarsch und Rückmarsch** (P78): Tage, Wetter, Anpassen, Krankheit, Träger, Ankunft. Geld und Genehmigung nicht, die gehören ins Leben zuhause.
- **Basislager** (P78, P119, P120): Lage ansehen, alles aus der Liste, was man an einem Tag tun kann, Aufträge des Leiters, Dauerliste, Arzt, „Weiter, bis etwas passiert“ mit allen Gründen zum Anhalten.
- **Beziehungen auf der Tour** eintragen, S4a meldet sie nur.
- **Schon gebaut in FIX-2 und FIX-3, nur anschließen:** Hochträger als Leute mit vier Stufen und Ausrüstung (`BERICHT_FIX2.md`, K4), zwei Speichermodi samt Speichern von selbst (`BERICHT_FIX3.md`, K5), Abnutzung (`BERICHT_FIX2.md`, K11). Nichts davon neu bauen, nur dafür sorgen, dass die Expedition es benutzt.
- **Beobachten** (P168, P221, P104): Tagelang zuschauen, wie oft im Hang etwas abgeht, ist in `Lernen.Zuschauen` gerechnet, wird aber nirgends aufgerufen. Im Basislager und auf jeder Tour kann man einen Tag mit dem Fernglas schauen, mehrere Tage beobachten oder eine Erkundungstour machen. Das Wissen landet auf der eigenen Karte.
- **Zu schwache Expedition** (P342, entschieden am 24.12.2026): Alle zwei Wochen rechnet der Leiter nach, ob die Zeit nach seiner Schätzung noch für den Gipfel reicht. Reicht sie nicht, sucht er ein kleineres Ziel oder bricht ab. Das ist Frage 4 aus `BERICHT_S4a.md`.
- Danach die Expeditionen aus `BERICHT_S4a.md` noch einmal rechnen, am Everest mit der echten Karte `massiv_01_everest` aus dem Kartenprojekt, sobald sie da ist.

## S5a Szenen (S5.1)

Konzept P39, P303, P325 und Kapitel 4. Texte liegen in `spiel/texte/berg.en.json`, die Liste in `daten/ereignisliste.json`.

- Aus `Tourverlauf` und `Bergereignis` wird eine Folge von Szenen. Wann eine Szene kommt, wann ein Satz reicht, was übersprungen wird und wann das Überspringen anhält („frag mich, wenn es gefährlich wird“).
- Passenden Text wählen, Namen und Werte einsetzen, Wiederholungen vermeiden, Tagebuch führen, Bericht am Ende.
- Die 151 Ereignisse, die S5T zusätzlich beschrieben hat, in `Bergereignis.cs` aufnehmen, soweit der Kern sie schon auslösen kann. Den Rest als Liste in den Bericht, mit dem Paket, das sie auslösen wird.
- Fertig heißt: Eine ganze Tour an The Nose, am Eiger und im Wadi Rum läuft als Text durch, ohne Lücken und ohne Platzhalter. Beispiele in den Bericht.

## Bericht

`spiel/BERICHT_<Teil>.md`, Fragen mit Vorschlag, Annahmen markiert, Unrealistisches in `spiel/EICHEN.md`.

## Nachtrag S4d vom 24.12.2026, kurze Routen für andere Teams

In `SpielkernTeams.cs` fehlen beim Anlegen der Touren an zwei Stellen (Losgehen und Laden) `InDerWand = InDerWand, Eintragen = TrageLinieEin`. Ohne das seilen andere Teams am Ende einer kurzen Route nicht ab. Kurze Routen kommen aus `KurzeRoutenFuer(wer, wand, nurEinTag)`, siehe `spiel/BERICHT_S4b.md`, Abschnitt „Was S4d aufruft“. Dazu eine Prüfung, in der ein anderes Team eine kurze Route klettert, speichert, lädt und wieder unten ankommt.

## Abnahme S4c vom 24.12.2026

Der Notfall ist angenommen, alle Prüfungen dazu sind grün. Die fünf Fragen gelten wie vorgeschlagen. Beim Eichen wird N1 geprüft (Rettung aus großen Wänden gelingt in den frühen Jahren wohl zu oft).

## Nachtrag S4.4b, Ereignisse am Berg (Chat von S4c)

1. **Fehlende Ereignisse auslösen.** Die Tabellen „Ereignisse aus S5T“ in `spiel/BERICHT_S5a.md` nennen, was noch niemand auslöst. Übernimm die Zeilen S4c Notfall, Bewegung am Berg und Körper und Lager, dazu aus der zweiten Tabelle dieselben drei. Wo es die Regel im Konzept gibt und nur die Meldung fehlt, melden. Wo die Regel im Code fehlt, nach dem Konzept bauen. Wo das Konzept keine hat, nichts erfinden und im Bericht nennen.
2. **Leichter Schlaf.** Lawine oder Zeltschaden in der Nacht: normal wacht man in 50 % der Fälle rechtzeitig auf, bei leichtem Schlaf in 60 %, bei tiefem in 39 %.
3. **Für tot gehalten und zurück.** Feste 300 statt Berg mal 2, wie im Konzept. S4b ist fertig, die Stelle in `kern/Wert` darfst du selbst ändern.
4. **Zurück zum Ausgangspunkt (P323).** Eine Tour endet erst, wenn alle wieder dort sind, wo sie losgingen. Der Weg vom Fuß des Abstiegs dorthin kostet Zeit und Kraft und wird als ein Ereignis gemeldet. Wer im Ort oder im Basislager startet, geht dorthin.
5. **Fernglas** hilft in jeder Suchrunde, nicht nur in der ersten.
6. Danach 1.000 Touren je Route neu rechnen und mit der Tabelle in `BERICHT_S4c.md` vergleichen.

## Nachtrag S4e vom 24.12.2026, Notfall anschließen

Aus `BERICHT_S4c.md`, „Was noch fehlt“:

1. In den Lagern `RechneTagMitNotfall` statt `RechneTag` aufrufen.
2. Den Weg ins leere Lager und allein heim starten (`GehtAlleinHeim`).
3. Den Gruppen Funk und Medizin aus dem Lager mitgeben.
4. Auch grob gerechnete Gruppen ohne den Spieler werden überfällig und gesucht.
5. Die Ereignisse der Zeile S4e Expedition aus beiden Tabellen in `BERICHT_S5a.md` auslösen, soweit das Konzept die Regel hat.
6. `berg.erkundung_zurueck` in `daten/szenen.json` eintragen, falls S5a es noch nicht getan hat.
7. **Gut zusammengearbeitet** zählt einmal je Woche für alle, die an mindestens drei Tagen im selben Trupp waren.
8. **Schwere Tage** (zusammenwachsen oder Streit) zählen auf jeder Tour, nicht nur auf Expeditionen, soweit das Konzept es so sagt.

## Abnahme S4e vom 24.12.2026

Die Expedition ist angenommen, alle eigenen Prüfungen sind grün. Die vier Fragen gelten wie vorgeschlagen. Offen für das Eichen: Der erste Gipfel am Everest kommt rund drei Wochen später als geplant, deshalb scheitern mittelgroße, starke Teams 1963 zu oft (T3).

## Abnahme S4d vom 24.12.2026

Andere Teams sind angenommen. Alle acht Fragen gelten wie vorgeschlagen, Nr. 7 und T8 bis T10 kommen beim Eichen dran, Nr. 8 gehört in den World Mode.

## Nachtrag S4.6b, Ausreden und Tempo (Chat von S4d)

1. **Steine losgetreten.** Verantwortungslose und Stolze reden sich heraus, alle anderen geben es zu. Folgen für die Beziehung wie im Konzept, Ereignisse `steine_losgetreten` und `ausrede` auslösen.
2. **Umwege schneller suchen.** `Linienplaner.Umwege` soll die Karte des Kletterers nicht für jede Stelle neu lesen, wenn `Markiere` sie eben gelesen hat. S4b ist fertig, die Stelle in `kern/Linien` darfst du ändern. Ergebnis muss gleich bleiben, geprüft an denselben Touren vorher und nachher. Ziel ist ein Tag mit 100 Leuten deutlich unter 3 Sekunden.

## Abnahme der Nachträge S4c und S4e (24.12.2026)

Beide sind angenommen, alle Fragen gelten wie vorgeschlagen.

## Nachtrag S4.4c, letzte Kleinigkeiten vor RED (Chat von S4c)

S4e ist fertig, `kern/Leiten` und `kern/Lager` darfst du dafür ändern.

1. **Tabletten.** Schmerztabletten nimmt, wer ab mittel verletzt ist und noch selbst gehen muss, eine am Tag. Aufputschmittel nimmt nur ein Waghalsiger mit wenig Energie, wenn das Ziel nah ist. Der Spieler wählt beides selbst.
2. **Schneebrille.** Reißt am Berg ein Teil ab (2 % nach einem Fehlversuch), kann es auf Schnee und Eis auch die Brille sein. Das Ereignis warnt davor.
3. **Einer rennt davon** fällt weg, auch aus der Liste der Ereignisse.
4. **Last abnehmen.** Wer erschöpft ist und die Gruppe aufhält, dem nimmt der Stärkste die halbe Last ab, wenn er ihn mag oder die Gruppe führt. Zählt wie geholfen, Ereignis `last_abgenommen`.
5. **Zelt in der Nacht.** Gibt ein Zelt im Lager nach, gelten dieselben Aufwachwerte wie bei der Lawine (50, 60 und 39 %).

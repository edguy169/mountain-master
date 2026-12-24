# Auftrag Routenrecherche Welle 1

Nur Recherche, kein Bau. **Stand 21.12.2026:** Stück 1.1 Khumbu ist neu gemacht und geprüft, so ist es richtig. Der Auftraggeber hat die nächste Runde freigegeben. Bis zu drei Chats arbeiten gleichzeitig, jeder nur an seinem Block. Die Dateien aus dem ersten Durchgang vom 20.12.2026 (Stücke 1.2, 2.1, 2.2) sind nicht brauchbar. Sie werden neu gemacht und überschrieben, nichts davon übernehmen.

| Block | Stücke | Stand |
|---|---|---|
| A Himalaya | 1.2, 7.1, 8.1, 9.1 | fertig und geprüft 21.12.2026 (23 Ziele, 194 Einträge, 72 neu gefundene Routen) |
| B Karakorum | 2.1, 2.2 | fertig und geprüft 21.12.2026 (23 Ziele, 187 Einträge, 40 neu gefundene Routen) |
| C Dolomiten | 4.1, 4.2 | fertig und geprüft 21.12.2026 (24 Ziele, 244 Einträge, 50 neu gefundene Routen) |
| Nacharbeit 3.2 | nur Recherche: die 20 Nachbarberge um Eiger, Mönch und Jungfrau und Nachbesserungen dort, Liste `recherche/LISTE_NACHARBEIT_32.md`. Die Karte wird erst später nachgebaut | fertig und geprüft 24.12.2026, Nachtrag in `recherche/NACHTRAG_VOR_1963.md` offen |
| D1 Mont Blanc 1 | 3.1 bis einschließlich Aiguille d'Argentière | fertig und geprüft 24.12.2026 |
| D2 Mont Blanc 2 | 3.1 ab Mont Maudit | fertig und geprüft 24.12.2026, Nachtrag in `recherche/NACHTRAG_VOR_1963.md` offen |
| E Wallis und Berner Oberland | 3.3, 3.4, 3.5 | fertig und geprüft 24.12.2026, Nachtrag in `recherche/NACHTRAG_VOR_1963.md` offen |
| F Patagonien | 6.1, 13.1 | freigegeben 21.12.2026 |
| G Alaska | 10.1, 11.1, 12.1 | fertig und geprüft 24.12.2026, Nachtrag in `recherche/NACHTRAG_VOR_1963.md` offen |
| H Achttausender | 108.1, 127.1, 137.1 aus `recherche/LISTE_GRUNDSPIEL.md` | fertig und geprüft 24.12.2026 |
| I Ostalpen | 14.1, 15.1, 16.1, 18.1, 18.2, 20.1, 21.1, 23.1 aus `recherche/LISTE_GRUNDSPIEL.md` | freigegeben 24.12.2026 |
| J West- und Südalpen | 24.1, 25.1, 26.1, 27.1, 28.1, 29.1, 30.1, 32.1 aus `recherche/LISTE_GRUNDSPIEL.md` | freigegeben 24.12.2026 |
| K USA | 5.2, 33.1, 34.1, 77.1, 166.1, 183.1, 187.1 aus `recherche/LISTE_GRUNDSPIEL.md` | freigegeben 24.12.2026 |
| Muster | 39.1 Fränkische Schweiz, 110.1 Cotopaxi, 162.1 Wadi Rum und das Abenteuer Südpol | freigegeben 24.12.2026 |
| L | die 21 Abenteuer (P331), Liste `recherche/LISTE_ABENTEUER.md` | Stand in `recherche/VERGABE.md` |
| M1 bis M27 | Rest der Welt aus `recherche/LISTE_WELT.md` | Stand je Block in `recherche/VERGABE.md` |

Weil mehrere Chats gleichzeitig arbeiten, ändern sie dieselben Dateien, die eigene Liste und `STAND.md`. In `STAND.md` schreibt jeder Chat nur einen Satz je fertigem Stück unter die Zeile R, mit seinem Block vorne. Vor jedem Hochladen den neuen Stand holen (`git pull --rebase`). Gibt es einen Konflikt, den neuen Stand nehmen und nur die eigenen Häkchen und die eigene Zeile wieder eintragen.

## Was zu tun ist

1. **Nur die Ziele des eigenen Blocks** aus seiner Liste abarbeiten (`recherche/LISTE_WELLE1.md`, `LISTE_GRUNDSPIEL.md`, `LISTE_WELT.md`, `LISTE_NACHARBEIT_32.md` oder `LISTE_ABENTEUER.md`), in der Reihenfolge der Liste. Je Ziel eine Datei an dem Ort, der in der Liste steht, nach `recherche/FORMAT_RECHERCHE.md` mit allen Ergänzungen am Ende.

## Je Ziel

- Alle Einträge aus `daten/routen.json` für dieses Ziel, dazu der leichteste Weg und der übliche Abstieg. Echte Routen, die dort fehlen, kommen dazu, wenn eine Quelle Jahr, Erstbegeher oder Verlauf nennt.
- Höhen der Wegpunkte gleich am Höhenraster prüfen (`werkzeug/karten/hoehe.py`).
- Orte, Lager und Hütten mit Baujahr, Gestein.
- Prüfprogramm laufen lassen, erst bei `ok` weiter.
- In der Liste abhaken, speichern und hochladen. Vor dem Hochladen immer erst den neuen Stand holen.

## Was nicht gemacht wird

- **Stück 3.2 außer Eiger, Mönch und Jungfrau.** Die 17 Nachbarberge bleiben wegen der Blindprobe (P136) unangetastet, ebenso Bietschhorn, Oberaarhorn und Nesthorn. Nichts dazu nachlesen.
- Nichts bauen, keine Karten, keine Unteragenten, keine GitHub Actions.

## Fertig

Alle Ziele der Liste sind abgehakt und das Prüfprogramm meldet für jede Datei `ok`. Nach jedem Stück ein Satz in der Tabelle „Stücke der Welle 1“ in `STAND.md`.

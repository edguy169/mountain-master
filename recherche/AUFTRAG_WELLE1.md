# Auftrag Routenrecherche Welle 1

Nur Recherche, kein Bau. **Stand 20.12.2026 abends:** Der erste Durchgang war zu ungenau. Freigegeben ist nur Stück 1.1 Khumbu, neu und nach den Regeln vom Ende von `FORMAT_RECHERCHE.md`. Danach wird geprüft, dann kommt der Rest.

## Was zu tun ist

1. **Nacharbeit an Eiger, Mönch und Jungfrau** (`recherche/massiv_06/`). `python3 recherche/pruefen_recherche.py recherche/massiv_06/*.json` meldet Fehler. Alle beheben, `vor_1963` überall eintragen und an Mönch und Jungfrau die fehlenden Jahre und Erstbegeher nach den neuen Regeln noch einmal suchen.
2. **`recherche/LISTE_WELLE1.md` von oben nach unten abarbeiten.** 18 Stücke, 241 Ziele, 1.089 Einträge. Je Ziel eine Datei an dem Ort, der in der Liste steht, nach `recherche/FORMAT_RECHERCHE.md` mit allen Ergänzungen am Ende.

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

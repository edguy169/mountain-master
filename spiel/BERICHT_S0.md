# Bericht S0, Grundgerüst für den Prototyp

Stand 21.12.2026. Auftrag in `spiel/AUFTRAG_S0.md`, Folgeauftrag mit den Sprachdateien (P330) ist eingearbeitet. Coding-Plan `konzept/Codingplan_Prototyp_v3.md`.

## Kurz gesagt

Alle sechs Pakete sind geschrieben und unter Linux geprüft. Das Fenster selbst (WebView2) lässt sich nur unter Windows starten. Es ist übersetzt und seine Seite läuft mit dem echten Kern durch, aber noch nicht in einem echten Fenster gesehen worden. Das ist der eine Schritt, der noch aussteht (siehe unten, "Was unter Windows zu tun ist").

| Paket | Stand | Geprüft mit |
|---|---|---|
| S0.1 Gerüst | fertig, Fenster unter Windows noch nicht gesehen | Lösung baut mit allen vier Projekten (Linux, das Fenster nur übersetzt). Die Seite wurde mit dem echten Kern in einem Ersatzfenster (jsdom) durchgespielt |
| S0.2 Brücke und Sprachdateien | fertig | 46 Prüfungen im Kern grün, dazu `spiel/probe_oberflaeche.js` |
| S0.3 Würfel | fertig | 20 Aufrufe je 100.000 Würfe in Python und C# gleich, 26 Proben umgestellt |
| S0.4 Daten laden | fertig | Yosemite mit allen 84 Dateien aus `daten/` in 0,13 s |
| S0.5 Spielstand | fertig | Laden ergibt denselben Stand, Sicherung und Schritte geprüft |
| S0.6 Probenvergleich und Tempo | fertig | `kern.tests alles` läuft in 6,5 s, nur die Würfelprobe gibt es in S0 |

## S0.1 Gerüst

- `spiel/MountainMaster.slnx` mit vier Projekten (`kern`, `kern.tests`, `fenster`, `oberflaeche`) und `spiel/start.bat`.
- Die Oberfläche (`spiel/oberflaeche/`) hat Schiefer als Hintergrund, Barlow und Barlow Condensed als Schrift (lokal, Lizenz OFL liegt dabei) und das Logo. Sie braucht kein Internet.
- `start.bat` baut alles, lässt die Prüfungen und den Probenvergleich laufen, öffnet das Fenster und schreibt alles nach `spiel/windows_lauf.txt`.
- Die leere Seite hat ein Zeichen oben rechts (Einstellungen), den Knopf Würfeln und die Meldung, was der Kern beim Start geladen hat.

## S0.2 Brücke und Sprachdateien

- Eine Nachricht hat genau `seite`, `art` und `daten`. Klicks gehen nur als Auswahl an den Kern. Der Kern prüft jede Nachricht gegen die Liste der Seite und weist alles andere ab, ohne es auszuführen. Die Listen stehen in `spiel/BRUECKE.md` und werden von einer Prüfung gegen den Code verglichen.
- Zwei Seiten gibt es, `leer` und `einstellungen`.
- **Kein Text im Code.** Alle Texte stehen in `spiel/texte/en.json` und `spiel/texte/de.json`. Englisch ist die Grundsprache und muss vollständig sein. Fehlt ein deutscher Text oder ist er leer, gilt der englische. Eine ganz leere oder fehlende `de.json` ist erlaubt. In den Einstellungen schalten zwei Pfeile zwischen English und Deutsch um, der Kern merkt sich die Wahl (`einstellungen.json` im Ordner `%LOCALAPPDATA%\MountainMaster`) und schickt die Texte der Seite neu.
- Die Oberfläche hat nur Schlüssel (`data-t` im HTML), der Kern liefert die Texte. Meldungen des Kerns (Laden, Spielstand) sind Schlüssel mit Werten und werden erst bei der Anzeige zu Text, in der gewählten Sprache.
- Elf Prüfungen (`TexteTests`) sichern das ab. Jeder Schlüssel im Code hat einen englischen Text, jeder Text wird gebraucht, in HTML, JavaScript und den Kerndateien für den Spieler steht kein Satz, Deutsch darf leer oder fehlerhaft sein, das Umschalten wirkt und bleibt über einen Neustart. Ich habe die Prüfungen mit eingebauten Verstößen angestoßen, sie schlagen an.

## S0.3 Würfel

- `verfahren/spiel/zufall.py` und `spiel/kern/Zufall.cs` sind dieselbe Klasse. Aufrufe wie bei `random.Random` sind `random`, `uniform`, `randint`, `randrange`, `gauss`, `choice`, `choices` mit Gewichten, `sample` und `shuffle`. Dazu `triangular` (eine Probe braucht es) und drei Hilfen für Reihen (`zahlen`, `gaussreihe`, `ganze`), die den Zufall von numpy ersetzen.
- Gebaut ist er auf dem Mersenne Twister mit derselben Startzahl-Behandlung wie in Python. Dadurch ergeben Aufrufe mit ganzen Zahlen oder Texten als Startzahl dieselben Zahlen wie das bisherige `random.Random`. Einzig `gauss` ist absichtlich anders. Es rechnet mit Marsaglia und einem eigenen Logarithmus, der nur Grundrechenarten und Wurzel braucht, damit er auf jedem Betriebssystem bit für bit gleich bleibt. Die Dreiecksverteilung wurde gegen Python geprüft und ist gleich.
- Probe `verfahren/spiel/zufall_probe.py`. 20 Aufrufe je 100.000 Würfe, 11 Startzahlen, Speichern und Laden des Würfelstands, alle Werte bit für bit gleich in Python und C#. Der Stand lässt sich aus Python in C# laden und umgekehrt.

### Die 26 Proben

Ausgangslage war ein Lauf aller Proben mit dem alten Zufall (`PYTHONHASHSEED=0`). Danach ein Lauf mit dem eigenen Würfel. Alle Läufe dauern unter 40 Sekunden, die längsten sind `akklimatisieren_probe` (37 s) und `eigenschaften_probe` (37 s).

| Probe | Zufall vorher | Ergebnis nach der Umstellung |
|---|---|---|
| wetter, eigenschaften_probe, namen, planen_probe, verschollen, am_selben_berg_probe | `random.Random` | **gleich**, Zeile für Zeile |
| akklimatisieren_probe | `random.Random` mit `triangular` | **gleich** |
| gesichter | `random.Random` mit `gauss` | **geändert**, die zehn `assert` der Probe bestehen. Beispiel "Abstand der ähnlichsten zwei" 10,0 statt 9,2 |
| entscheiden_probe | `random.Random` mit `gauss` | **geändert**, Zahlen der Verteilungen verschieben sich um einzelne Prozentpunkte |
| leiten_probe | `random.Random` mit `gauss` | **geändert**, ebenso |
| karte_probe | numpy | **geändert**, die Gelände- und Lagerzahlen bleiben gleich, die Entscheidungen der Gruppen fallen zum Teil anders aus |
| wissen_lernen | numpy | **geändert**, die drei `assert` bestehen, "genau" und "schnell" bleiben auf 0,4 Prozentpunkte beieinander |
| gruppe_probe | über karte_probe | **geändert**, einzelne Entscheidungen der vier Kletterer fallen anders aus |
| karte | numpy, nur im Modul | **gleich** |
| karten_probe, erfolge_bis_1962, entscheiden, etappen_probe, nicht_allein, packliste, leiten, umplanen_probe, route_waehlen_probe, heimweg_probe, ueberschreitung, ansehen_probe | kein eigener Zufall | unverändert, nichts zu tun. `leiten` bekommt den Würfel von den Proben, die es aufrufen |

Der Beleg für die Ursache. Mit einem `gauss` wie bei Python ergeben gesichter, entscheiden_probe, leiten_probe und akklimatisieren_probe genau die alte Ausgabe. Es ändert sich also nur dort etwas, wo `gauss` oder numpy im Spiel war.

Bei entscheiden_probe, leiten_probe, karte_probe und gruppe_probe gibt es keine eigene Prüfung in der Probe, sie läuft nur ohne Abbruch durch und gibt Zahlen aus. Ob die verschobenen Zahlen noch zum Konzept passen, kann ich deshalb nicht sagen, das müsste jemand ansehen (Frage 3). Regeln habe ich nirgends angepasst.

Geändert wurden nur die Dateien der Proben in `verfahren/spiel/` (Zufall auf `Zufall` umgestellt, Import ergänzt) und neu angelegt sind `zufall.py` und `zufall_probe.py`.

## S0.4 Daten laden

Der Kern liest beim Start alle 84 Pflichtdateien aus `daten/` (die Liste steht in `spiel/kern/Daten/daten_pflicht.json`, eine Prüfung vergleicht sie mit dem Ordner) und das erste Massiv aus `massive/index.json`, Yosemite-Tal mit 69.056 Feldern, 71 Routen und 78 Orten. Fehlende, leere, kaputte oder falsch geformte Dateien kommen mit Dateiname, Zeile und Stelle in den Bericht und auf die Seite. Eine Datei in `daten/`, die nicht auf der Liste steht, wird gelesen und als Hinweis gemeldet. Geprüft sind fehlende Ordner, fehlende Datei, kaputtes JSON, leere Datei, falsche Form und ein kaputtes Massiv (zu kurze Binärdatei, falsche Routenzahl, Ort mit falschem Feld).

## S0.5 Spielstand

Gespeichert werden die Version, der Stand des Würfels und ein leeres, erweiterbares Feld `stand`, denn nichts anderes wird in S0 später gelesen. Geschrieben wird über eine Zwischendatei, die erst am Ende den alten Stand ersetzt. Beim Laden eines älteren Stands entsteht zuerst eine Sicherung `.sicherung-vN-Zeit`, dann geht es Schritt für Schritt auf die neue Version. Fehlt ein Schritt oder schlägt einer fehl, bleibt der alte Stand unverändert, die Meldung sagt es. Ein Stand aus einer neueren Version wird nicht angefasst. Geprüft sind Speichern und Laden mit gleichem Würfelstand, Sicherung, mehrere Schritte, kaputte Stände und ein 25 MB großer Stand (Laden 1,2 s).

## S0.6 Probenvergleich und Tempo

`dotnet ...MountainMaster.Tests.dll proben` lässt jede Probe in C# laufen, startet das Python-Gegenstück (oder liest die gespeicherte Referenz, wenn Python fehlt), vergleicht die Ergebnisse und schreibt beide Zeiten. Rot ist alles über den Grenzen aus P324. `alles` macht Prüfungen und Probenvergleich zusammen. Das Fenster misst dazu selbst die Zeit je Klick und für das Laden der Gegend und schreibt sie ins Protokoll.

## Zeiten gegen P324 (Linux, hier gemessen)

| Was | Zeit | Grenze |
|---|---|---|
| Klick, Nachricht hin und zurück | 0,02 s | 0,2 s |
| Gegend laden (daten und Yosemite) | 0,13 s | 5 s |
| Spielstand laden (25 MB) | 1,2 s | 10 s |
| Würfelprobe in Python / C# | 1,2 s / 0,6 s | 20 Minuten |
| `kern.tests alles` ganz | 6,5 s | 20 Minuten |

## Was unter Windows zu tun ist

1. Einmal .NET 10 (SDK) installieren, falls noch nicht da, kostenlos. In einer Eingabeaufforderung `winget install Microsoft.DotNet.SDK.10` oder von `https://dotnet.microsoft.com/download/dotnet/10.0`.
2. Das Repo holen und `spiel/start.bat` doppelklicken. Beim allerersten Mal braucht das Bauen Internet (ein kleines Paket von Microsoft für das Fenster), danach nicht mehr.
3. Es öffnet sich ein Fenster mit Schiefer-Hintergrund und Logo. Würfeln drücken, das Zeichen oben rechts drücken, mit den Pfeilen zwischen English und Deutsch wechseln, Zurück drücken. Dann das Fenster schließen.
4. Die Datei `spiel/windows_lauf.txt` zurückgeben.

In `windows_lauf.txt` soll stehen, in drei Abschnitten.

- **1. Bauen**, am Ende die Meldung, dass es 0 Fehler gab.
- **2. Pruefungen und Probenvergleich**, "46 in Ordnung, 0 ROT", dann eine Zeile "ok Probe zufall Ergebnis gleich" und "Alle Proben gleich und schnell genug". Das zeigt, dass der Würfel unter Windows dieselben Zahlen liefert.
- **3. Fenster**, Zeilen zu Kern, WebView2 (mit Versionsnummer), "Oberfläche geladen", jede Nachricht der Seite mit ihrer Zeit in ms und ganz am Ende "FENSTER ALLES IN ORDNUNG". Steht irgendwo "ROT", dann steht daneben, was und wie lange es gebraucht hat.

## Fragen und Annahmen

1. **Würfel.** Ich habe den Mersenne Twister mit der Startzahl-Behandlung von Python genommen und keinen neuen Würfel erfunden. Vorteil sind unveränderte Ergebnisse der Proben, `gauss` ist die eine bewusste Abweichung. Annahme, in Ordnung so?
2. **erfolge_bis_1962 läuft schon in der Ausgangslage nicht.** Die Probe liest `/home/claude/mm/P/game/data/authored_npcs_90.json` aus einer alten Umgebung, die Datei liegt nicht im Repo. Der Würfel spielt dort keine Rolle. Ich habe nichts daran geändert, weil der Auftrag außer dem Würfel nichts an `verfahren/` erlaubt. Wo liegt die Datei, oder soll die Probe auf eine Datei im Repo zeigen?
3. **Verschobene Zahlen.** entscheiden_probe, leiten_probe, karte_probe und gruppe_probe haben keine eigene Prüfung. Sieht sich jemand die neuen Zahlen an, ob sie noch zum Konzept passen?
4. **Menü.** Das Zeichen oben rechts öffnet in S0 gleich die Einstellungen. Das Menü mit Speichern, Laden, Einstellungen und Beenden (P325) kommt mit den ersten Seiten, die es brauchen. Einstellungen gibt es in S0 nur für die Sprache, Einheiten und Anzeige (P330) kommen später. Annahme.
5. **Einstellungen und Spielstand.** Die Einstellungen liegen getrennt vom Spielstand in `%LOCALAPPDATA%\MountainMaster`, denn sie gelten für das Spiel und nicht für eine Tour. Annahme.
6. **Texte für Entwickler.** Fehlermeldungen für Programmierer, die Beschreibungen in `BRUECKE.md`, die Protokolle von Prüfungen und `windows_lauf.txt` stehen auf Deutsch im Code und gelten nicht als Spieltext. Alles, was der Spieler sieht, kommt aus den Sprachdateien. Annahme, so gemeint?
7. **Deutsche Texte.** Deutsch durfte leer sein, ich habe es für die 64 Texte von S0 trotzdem gefüllt, damit sich das Umschalten sehen lässt. Die englischen Texte stammen von mir und sind für S0 gedacht (Meldungen, leere Seite, Einstellungen).
8. **Nachricht ohne Nummer.** Eine Nachricht hat nur `seite`, `art` und `daten`, so steht es im Auftrag. Eine Nummer zum Zuordnen von Antworten gibt es nicht, die Antwort gehört zur Seite der Auswahl.
9. **P313 "Geht es einmal nicht, sagt das Spiel das vor dem Update".** Das gehört zum Installationspaket S7.2, nicht in S0.
10. **Beim ersten Bauen unter Windows** braucht NuGet kurz Internet (Paket Microsoft.Web.WebView2). Auf Windows 10 muss die WebView2 Runtime vorhanden sein, auf Windows 11 ist sie es. Fehlt sie, sagt das Fenster es in der gewählten Sprache.

## Wo was liegt

- `spiel/kern/` Rechenkern, `spiel/kern.tests/` Prüfungen und Probenvergleich, `spiel/fenster/` Fenster, `spiel/oberflaeche/` HTML, Skripte, Schriften, Bilder, `spiel/texte/` Sprachdateien.
- `spiel/BRUECKE.md` Regeln und Listen je Seite, `spiel/probe_oberflaeche.js` Probe der Seite ohne Windows (braucht einmal `npm i jsdom`).
- `verfahren/spiel/zufall.py` und `zufall_probe.py`, `spiel/kern.tests/referenz/zufall_referenz.json` (Python-Ergebnis für den Fall, dass Python fehlt).

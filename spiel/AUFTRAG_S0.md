# Auftrag S0: Grundgerüst für den Prototyp

Stand 21.12.2026. Grundlage sind der Coding-Plan (`konzept/Codingplan_Prototyp_v2.md`) und das Konzept, vor allem P313, P324 und P325. Bei Widerspruch gilt `konzept/`.

## Regeln für diesen Chat

- Zuerst `CLAUDE.md`, `REGELN.md` und `STAND.md` lesen. Danach diesen Auftrag, den Coding-Plan und im Konzept P313, P324, P325.
- Antworten an den Auftraggeber auf Deutsch, kurz, ohne Fachwörter. Er programmiert nicht. Keine Gedankenstriche in Texten, die er sieht.
- Gemacht wird nur S0. Innerhalb von S0 nicht von sich aus anhalten, auch nicht wegen vollem Gesprächsspeicher: dann Zwischenbericht in `spiel/BERICHT_S0.md` ablegen und weiterarbeiten. Ist S0 fertig, alles hochladen, kurz berichten und auf die nächste Freigabe warten.
- Keine Unteragenten. Keine GitHub Actions. Keine Schlüssel oder Passwörter ins Repo.
- Kein Test darf länger als 20 Minuten laufen. Nur die eigenen Proben laufen lassen, höchstens ein Gesamtlauf am Ende.
- Regeln nicht selbst erfinden. Ist etwas im Konzept nicht geregelt, als Frage in den Bericht und mit einer klar markierten Annahme weitermachen.
- Kein Code unter `verfahren/` ändern außer den in S0.3 genannten Proben.

## Aufbau

```
spiel/
  kern/          C#-Bibliothek, net10.0, alle Regeln, läuft auch unter Linux
  kern.tests/    Tests und Probenvergleich, net10.0, läuft auch unter Linux
  fenster/       Windows-Programm, net10.0-windows, WebView2, zeigt spiel/oberflaeche/
  oberflaeche/   HTML und JavaScript
  start.bat      baut und startet unter Windows, schreibt windows_lauf.txt
```

.NET 10 muss im Arbeitsbereich erst installiert werden. Das Fenster lässt sich nur unter Windows bauen, alles andere unter Linux.

## Die sechs Pakete

| Nr. | Paket | Fertig heißt |
|---|---|---|
| S0.1 | Gerüst | Lösung mit den vier Projekten. `start.bat` baut alles und öffnet ein Fenster mit einer leeren Seite im Stil der Entwürfe (Schiefer, Schrift Barlow). Läuft ohne Internet, Schriften liegen im Repo |
| S0.2 | Brücke | Kern und Oberfläche reden nur über Nachrichten in JSON. Eine Nachricht hat Seite, Art und Daten. Klicks gehen nur als Auswahl an den Kern, der Kern schickt fertige Werte zurück. Beispiel: ein Knopf auf der leeren Seite fragt den Kern nach einem Wurf, der Kern antwortet. Die Liste je Seite steht in `spiel/BRUECKE.md` und wird mit jeder Seite länger. Kein Text steht im Code: alle Texte kommen aus Sprachdateien (`spiel/texte/en.json`, `spiel/texte/de.json`), umschaltbar in den Einstellungen (P330). Deutsch darf vorerst leer sein, dann gilt Englisch |
| S0.3 | Würfel | Ein eigener Würfel, der in Python und C# bei gleicher Startzahl genau dieselben Zahlen liefert. In Python als `verfahren/spiel/zufall.py` mit denselben Aufrufen wie Pythons `random.Random` (random, uniform, randint, gauss, choice, choices mit Gewichten, sample, shuffle). In C# dieselbe Klasse im Kern. Probe: 100.000 Würfe je Aufruf, alle gleich. Danach diese 26 Proben auf den eigenen Würfel umstellen: karten_probe, erfolge_bis_1962, wetter, karte, karte_probe, wissen_lernen, eigenschaften_probe, namen, gesichter, entscheiden, entscheiden_probe, etappen_probe, nicht_allein, akklimatisieren_probe, packliste, planen_probe, leiten, leiten_probe, gruppe_probe, umplanen_probe, route_waehlen_probe, verschollen, heimweg_probe, ueberschreitung, ansehen_probe, am_selben_berg_probe. Ändern sich dadurch Ergebnisse einer Probe, ist das in Ordnung, solange ihre Prüfungen weiter bestehen. Jede Änderung kommt in den Bericht, Regeln werden dabei nicht angepasst |
| S0.4 | Daten laden | Der Kern liest beim Start alle JSON aus `daten/` und ein Massiv aus `massive/` (zuerst Yosemite). Fehlende oder kaputte Dateien werden beim Start klar gemeldet. Eine Gegend lädt in höchstens 5 Sekunden (P324) |
| S0.5 | Spielstand | Speichern und Laden mit Versionsnummer und dem Stand des Würfels. Laden ergibt genau denselben Stand. Vor dem Laden eines älteren Stands eine Sicherung, dann Schritt für Schritt auf die neue Version bringen (P313). Gespeichert wird nur, was später jemand ausliest. Ein Spielstand lädt in höchstens 10 Sekunden |
| S0.6 | Probenvergleich und Tempo | Ein Programm lässt eine Probe in Python und in C# laufen und vergleicht Ergebnis und Zeit. In S0 gibt es nur die Würfelprobe, ab S1 kommt jede übertragene Probe dazu. Jede Probe schreibt ihre Zeit mit, rot ist alles über den Grenzen aus P324 |

## Bericht

`spiel/BERICHT_S0.md`: je Paket fertig oder nicht, was getestet wurde, Zeiten, offene Fragen, welche Proben sich durch den neuen Würfel geändert haben. `STAND.md` um eine Zeile für S0 ergänzen. Dazu für den Auftraggeber: was er unter Windows machen muss (`start.bat` doppelklicken) und was er danach in `windows_lauf.txt` sehen sollte.

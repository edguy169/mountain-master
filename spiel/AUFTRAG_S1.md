# Auftrag S1: Welt am Berg

Stand 24.12.2026. Freigegeben vom Auftraggeber. Grundlage sind der Coding-Plan (`konzept/Codingplan_Prototyp_v5.md`) und das Konzept (`konzept/Konzept_v444.txt`, per Suche nach der P-Nummer). Bei Widerspruch gilt `konzept/`.

## Regeln für diesen Chat

- Zuerst `CLAUDE.md`, `REGELN.md`, `STAND.md` lesen, dann diesen Auftrag, den Coding-Plan mit dem Abschnitt „Tempo und Speicher von Anfang an“, `spiel/BERICHT_S0.md` und den vorhandenen Code in `spiel/`.
- Antworten an den Auftraggeber auf Deutsch, kurz, ohne Fachwörter und ohne Gedankenstriche. Er programmiert nicht.
- Gemacht wird nur dieser Strang. Darin nicht von sich aus anhalten, auch nicht wegen vollem Gesprächsspeicher: dann Zwischenstand in den Bericht und weiterarbeiten.
- Paket für Paket: bauen, prüfen, hochladen, nächstes Paket.
- Keine Regeln erfinden. Ist etwas im Konzept nicht geregelt, kommt es als Frage mit Vorschlag in den Bericht, und es geht mit einer markierten Annahme weiter.
- Keine Unteragenten, keine GitHub Actions, keine Schlüssel im Repo. Kein Test über 20 Minuten. Nur die eigenen Proben laufen lassen, höchstens ein Gesamtlauf am Ende.
- Die Python-Vorlagen in `verfahren/spiel/` bleiben unverändert. Findest du dort einen Fehler oder einen Widerspruch zum Konzept, kommt er in den Bericht.
- Kein Text für den Spieler im Code, alles über `spiel/texte/en.json` und `de.json`.

## Drei Stränge gleichzeitig

S1, S2 und S6 laufen nebeneinander in eigenen Chats. Jeder arbeitet nur in seinen Ordnern:

| Strang | Ordner |
|---|---|
| S1 Welt am Berg | `spiel/kern/Welt/`, `spiel/kern/Daten/`, Tests `spiel/kern.tests/Welt/` |
| S2 Kletterer | `spiel/kern/Kletterer/`, Tests `spiel/kern.tests/Kletterer/` |
| S6 Oberfläche | `spiel/oberflaeche/`, `spiel/fenster/`, `spiel/kern/Seiten/`, `spiel/BRUECKE.md` |

Gemeinsame Dateien (`Spielkern.cs`, `Program.cs` der Tests, `texte/*.json`, `daten_pflicht.json`) nur mit kleinen Einfügungen ändern. Texte beginnen mit dem Namen des Strangs (`welt.`, `kletterer.`, `seite.`). Vor jedem Hochladen `git pull --rebase`, danach bauen und die eigenen Tests laufen lassen. Bei einem Konflikt beide Seiten erhalten.

## Antworten auf die Fragen aus S0

Würfel, Einstellungen, Texte für Entwickler und die Nachricht ohne Nummer bleiben, wie sie sind. Die verschobenen Zahlen der vier Proben sind geprüft und in Ordnung. Statt der fehlenden Datei von `erfolge_bis_1962` gilt das fertige Ergebnis `daten/erfolge_bis_1962.json`, die Probe selbst wird nicht übertragen.

## Die vier Pakete

| Nr. | Paket | Konzept | Vorlage | Fertig heißt |
|---|---|---|---|---|
| S1.1 | Gelände | P109, P312 | `karte.py`, `karte_probe.py` | Felder, Nachbarn, Routen, Orte und Wandnetze eines Massivs stehen fertig nachgeschlagen im Speicher. Anfragen wie Nachbarn eines Felds, Felder einer Route, Orte in der Nähe gehen ohne Suchen. Läuft mit Yosemite und Eiger. Welche Gegend geladen wird, sagt die Auswahl, nicht die Reihenfolge in `massive/index.json` |
| S1.2 | Jahr und Stand der Welt | P323, P140, P163 | `daten/erfolge_bis_1962.json`, `ausruestung.json`, `hochtraeger.json`, `versorgen_am_berg.json` | Für jedes Jahr 1963 bis 2020: welche Ausrüstung es gibt, ob und wo Hochträger, welche Routen man kennt (`jahr`, `vor_1963`). Ist beides offen, gilt die Route als unbekannt und steht in einer Liste im Bericht |
| S1.3 | Wetter | P302, P303 | `wetter.py` | Wetter je Tag und Höhenzone, Vorhersage, Tageslicht. Probe gleich wie in Python |
| S1.4 | Eigene Karte | P168, P179, P221 | `karte.py`, `wissen_lernen.py` | Was jeder Kletterer je Feld weiß, mit Spanne und Irrtum, Fernglas, Wissen lernen. Gespeichert wird nur, was vom Startwissen abweicht, nicht jedes Feld für jeden. Proben gleich wie in Python |

**Kartenformat.** Schritt 4c packt gerade Felder und Nachbarn neu und stuft das Gelände für die Ansicht ab. Halte das Einlesen deshalb an einer einzigen Stelle (`spiel/kern/Daten/Massiv.cs`), damit nur sie sich ändert. Ist 4c vor deinem Ende hochgeladen, passt du sie an, sonst vermerkst du es im Bericht.

## Tempo, bei jedem Paket

Dateien nur beim Start und beim Betreten einer Gegend lesen, geschrieben wird nur beim Speichern. Nachschlagen statt in Schleifen suchen. Jede Probe schreibt ihre Zeit mit, und ein Zähler prüft, dass während der Rechnung keine Datei gelesen oder geschrieben wird. Rot wird sofort umgebaut.

## Bericht

`spiel/BERICHT_S1.md`: je Paket fertig oder nicht, was geprüft wurde, Zeiten, Abweichungen von der Vorlage, Annahmen, Fragen mit Vorschlag. Dazu in `STAND.md` die eigene Zeile pflegen. Danach auf die nächste Freigabe warten.

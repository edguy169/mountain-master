# Auftrag S2: Kletterer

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
| S2.1 | Kletterer | P206, Kapitel 2 | `eigenschaften_probe.py`, `daten/eigenschaften_*.json` | Zehn Fähigkeiten, Talent, Schwerpunkt und die 66 Eigenschaften mit ihren Gegensätzen. Ein Kletterer lässt sich speichern und laden, beim Laden kommt genau derselbe heraus. Probe gleich wie in Python |
| S2.2 | Neuer Kletterer | P186, P311 | `namen.py`, `daten/namen.json`, `herkunft.json` | Heimat, Aussehen, Talent mit Punkten, Charakter, und je Schritt ein Zufall. Ungültige Angaben weist der Kern ab. Namen gleich wie in Python |
| S2.3 | Vorlagen und Zufallsteam | P323 | keine | Amateur 4, guter Amateur 5, sehr gut 6, im Land vorn 7, Elite 8. Der Schwerpunkt steht auf dieser Stufe, alles andere 2 darunter, mindestens 1. Talent und Charakter gewürfelt wie bei jedem neuen Kletterer. Ein Test würfelt 10.000 und prüft jede Grenze |
| S2.4 | Aussehen | P310, P314, P325 | `gesichter.py`, `daten/gesichter.json`, `gesichter_auswahl.json` | Alle Angaben für den Zeichner in `oberflaeche/gesichter/live/`, Frisuren je Jahrzehnt, Alter, Bart und Haare wachsen unterwegs. Gezeichnet wird in S6, hier entstehen nur die Angaben. Probe gleich wie in Python |

**Viele Kletterer.** Im fertigen Spiel gibt es Tausende. Miss, wie viel Speicher und wie viel Platz im Spielstand 100, 1.000 und 3.000 Kletterer brauchen und wie lange das Erzeugen dauert. Beides darf nur mit ihrer Zahl wachsen. Die Tests „alte gegen junge Woche“ und „30 Jahre“ aus dem Coding-Plan gehen erst, wenn es Spielwochen gibt. Leg dafür nur die Stelle an, an der sie später laufen.

## Tempo, bei jedem Paket

Dateien nur beim Start und beim Betreten einer Gegend lesen, geschrieben wird nur beim Speichern. Nachschlagen statt in Schleifen suchen. Jede Probe schreibt ihre Zeit mit, und ein Zähler prüft, dass während der Rechnung keine Datei gelesen oder geschrieben wird. Rot wird sofort umgebaut.

## Bericht

`spiel/BERICHT_S2.md`: je Paket fertig oder nicht, was geprüft wurde, Zeiten, Abweichungen von der Vorlage, Annahmen, Fragen mit Vorschlag. Dazu in `STAND.md` die eigene Zeile pflegen. Danach auf die nächste Freigabe warten.

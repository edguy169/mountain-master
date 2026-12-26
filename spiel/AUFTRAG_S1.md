# Auftrag S1: Welt am Berg

Stand 24.12.2026. Freigegeben vom Auftraggeber. Grundlage sind der Coding-Plan (`konzept/Codingplan_Prototyp_v12.md`) und das Konzept (`konzept/Konzept_v455.txt`, per Suche nach der P-Nummer). Bei Widerspruch gilt `konzept/`.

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

## Nachtrag S1.5, 24.12.2026: Schnee und was jeder kennt

S1.1 bis S1.4 sind geprüft und abgenommen. Antworten auf die sechs Fragen im Bericht:

| Frage | Antwort |
|---|---|
| 1 Abstiege ohne Jahr | Regel im Konzept (P335). Der leichteste Weg und der übliche Abstieg sind bekannt, sobald der Berg bestiegen ist, auch ohne Jahr in den Daten. An den Recherchedaten nichts ändern. Erkennen am Eintrag selbst (`art` und Name), und die Liste der so behandelten Wege in den Bericht |
| 2 Wanderwege | Wege, Pfade und Straßen von der Landkarte kennt jeder (P335) |
| 3 Schnee | Ja, ist Paket S1.5, siehe unten |
| 4 Erzählen macht enger (P238) | Mit S4.2 |
| 5 Nachbarkarten | Wenn es zwei Stücke gibt, die aneinanderstoßen |
| 6 Bergseiten für Bilder | Nur Gipfel mit eigenen Routen, nicht für den Prototyp |

Die sieben Annahmen im Bericht bleiben so. Bei Annahme 4 gilt, was im Konzept bei P303 steht, falls dort mehr geregelt ist.

**Paket S1.5, Schnee** (Konzept „Schnee auf den Feldern“ und „So wird der Schnee gerechnet“, dazu die Tabellen zu tiefem Schnee, Spuren und Schneelawinen, P58 und P101).

- Schnee je Wetterzone, Höhenstufe, Richtung und Steilheit, nie je Feld. Neuschnee, Wind, Setzen, Tauen, Regen, weich und hart nach Tageszeit, auf der Südhalbkugel gespiegelt.
- Je Feld und Stunde abfragbar: Stufe (keiner bis brusttief), weich oder hart, Neuschnee der letzten Tage für die Lawinenstufe des Hangs. Lawinen selbst und die Gehzeit kommen in S3, hier entstehen nur die Werte dafür.
- Spuren: anlegen, verwehen, zuschneien, löschen nach den Tabellen.
- Wo niemand ist, wird nichts gerechnet. Beim Hinkommen kommt dasselbe heraus, als hätte man jeden Tag gerechnet. Das ist eine eigene Probe.
- Eine Tour im Jahr 2019 darf nicht länger rechnen als eine im Jahr 1963. Es wird nie seit 1963 nachgerechnet, sondern nur so weit zurück, wie der Schnee noch zählt. Im Spielstand steht nur, was jemand hinterlassen hat.
- Fehlt im Konzept etwas, etwa der Schnee zum Beginn der Tour, als markierte Annahme mit Vorschlag in den Bericht.

Prüfen am Eiger im Januar, Mai und August: Schneehöhe und Lawinenstufe nach einem Sturm, eine Woche danach, Nord gegen Süd. Die Zahlen kurz im Bericht, damit man sieht, ob es realistisch ist.

## S1.5 geprüft und abgenommen (24.12.2026)

Antworten auf die vier Fragen: 1 Mount Watkins kommt in die nächste Recherche am Yosemite. 2 Zu wenig Schnee im Winter ist behoben, die Monatswerte in `daten/wetter.json` kommen jetzt aus Messdaten. 3 Fester Schnee: wie vorgeschlagen, je Höhenstufe und Monat eine Schneegrenze, darüber gilt der Boden als harter Firn. Baut S3a mit S3.1, als markierte Annahme. 4 Sonne: so lassen.

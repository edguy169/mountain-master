# Bericht S2, Kletterer

Stand 24.12.2026. Alle vier Pakete sind fertig und hochgeladen. Der letzte Gesamtlauf hatte 93 Prüfungen ohne Fehler, alle Proben sind gleich wie die Vorlagen. Gelaufen ist alles unter Linux, nicht unter Windows.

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

## Fragen, jeweils mit Vorschlag

| Nr. | Frage | Jetzt gebaut | Vorschlag |
|---|---|---|---|
| 1 | Ein gewürfeltes Team besteht aus Anfängern wie ein neuer Kletterer. Willst du beim Würfeln auch die Stufe (Amateur bis Elite) wählen können? | nein | Ja, Stufe wählbar, Typ gewürfelt |
| 2 | Wie alt sind Leute aus Vorlagen und Zufallsteam? Im Konzept steht dafür nichts. | 18 bis 23 | 20 bis 40 |
| 3 | Welche Werte hat ein Allrounder aus der Vorlage? Er hat keinen Schwerpunkt. | alle zehn Fähigkeiten 1 unter der Stufe | so lassen |
| 4 | Manche Namenlisten sind sehr klein. Sherpas reichen für rund 1.700 Leute, die tibetische Liste nur für 20. | Ist eine Liste voll, wird eine andere Heimat gewürfelt | Ein Recherche Chat ergänzt Namen, bevor es Tausende Kletterer gibt |
| 5 | Darjeeling. An einer Stelle im Konzept ist dort jeder Sherpa, an einer anderen gut die Hälfte. | jeder | Gut die Hälfte, der Spieler darf wählen |
| 6 | Südkorea fehlt in der Tabelle der Länderanteile und kommt deshalb in keinem Zufallsteam vor. | 0 % | Der Recherche Chat ergänzt die Zeile |
| 7 | Darf der Spieler beim Erstellen auch Vorlieben wählen (mag, macht nie, Gegend)? Der Entwurf der Seite zeigt nur Körper und Charakter. | Sie werden gewürfelt, wählen wäre möglich | Im Prototyp nur würfeln |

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
- Neuer Kletterer über `Spielkern.NeuerKletterer()`, Prüfen mit `Pruefe()`, Anlegen mit `Fertig()`. Vorlagen über `Vorlage.Alle`, Zufallsteam über `Spielkern.Zufallsteam(anzahl)`.
- Die Namen aller Auswahlen (Frisur, Haarfarbe, Bart, Kopf, Herkunft, Stufen, Länder) stehen in `Bezeichnungen.cs` und in beiden Sprachdateien.

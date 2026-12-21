# Brücke zwischen Kern und Oberfläche

Stand S0. Gilt nach P325. Die Liste je Seite wird mit jeder Seite länger. Wer eine Seite oder Nachricht ändert, ändert den Abschnitt "Die Listen" im selben Zug (`dotnet run --project spiel/kern.tests -- bruecke-liste` schreibt ihn, ein Test vergleicht ihn mit dem Code).

## Regeln

- Kern (C#) und Oberfläche (HTML, JavaScript) reden nur über Nachrichten in JSON. Es gibt keinen anderen Weg.
- Eine Nachricht hat genau drei Teile, nichts sonst.

```json
{"seite": "leer", "art": "wuerfeln", "daten": {}}
```

  - `seite` ist die Seite der Oberfläche, zu der die Nachricht gehört.
  - `art` sagt, was die Nachricht bedeutet.
  - `daten` ist ein JSON-Objekt mit den Angaben der Art. Es dürfen genau die Angaben darin stehen, die in der Liste stehen, keine fehlt, keine ist übrig, jede hat die angegebene Art (text, zahl, wahrheit, liste, objekt).
- Es gibt zwei Richtungen.
  - **Kern an Oberfläche**: fertige Werte zum Anzeigen. Die Oberfläche rechnet nichts selbst.
  - **Oberfläche an Kern**: nur die Auswahl, also was angeklickt oder eingegeben wurde. Nie ein Ergebnis, nie eine Regel.
- Der Kern prüft jede Nachricht der Oberfläche gegen die Liste der Seite. Was nicht stimmt (kein JSON, fremdes Feld, unbekannte Seite oder Art, falsche oder fehlende Angabe, mehr als 1 MB), wird **nicht ausgeführt**. Die Antwort ist eine Nachricht der Seite `bruecke` mit der Art `fehler` und einem Satz als Grund.
- Der Kern darf selbst nur senden, was in seiner Liste steht. Sonst ist es ein Fehler im Kern und die Prüfung wird rot.
- Antworten gehören zur Seite der Auswahl. Eine Auswahl kann keine, eine oder mehrere Nachrichten des Kerns auslösen. Mit der Auswahl `start_fragen` fragt eine Seite, was der Kern gerade weiß.
- Zahlen, Texte und Listen sind gewöhnliches JSON. Kommazahlen werden mit Punkt geschrieben.
- **Kein Text im Code (P330).** Jeder Text, den der Spieler sieht, steht in `spiel/texte/en.json` (Grundsprache, muss vollständig sein) und `spiel/texte/de.json` (darf leer sein oder Lücken haben, dann gilt der englische Text). Ein Schlüssel hat die Form `seite.name`, `allgemein.` gilt für alle Seiten. Die Oberfläche hat nur Schlüssel (`data-t`, `data-t-alt`, `data-t-label` im HTML), der Kern schickt die Texte der Seite in der gewählten Sprache mit der Nachricht `texte`. Lücken wie `{nr}` füllt die Oberfläche aus den Daten der Nachricht. Meldungen, die der Kern selbst zusammensetzt (Laden, Spielstand), sind Schlüssel mit Werten und werden erst bei der Anzeige zu Text. Ein Test (`TexteTests`) prüft, dass jeder Schlüssel im Code einen englischen Text hat, jeder Text gebraucht wird und in HTML, JavaScript und Kern kein Satz steht. Entwicklertexte (Fehler für Programmierer, die Beschreibungen in diesem Dokument, Prüfprotokolle) sind kein Spieltext und dürfen im Code stehen.
- Welche Sprache gilt, entscheidet der Kern (Einstellungen, `einstellungen.json` im Ordner des Spielers). Die Oberfläche schickt nur die Auswahl `sprache_vorher` oder `sprache_naechste`.

## So läuft es im Fenster

- Windows (WebView2). Die Oberfläche schickt mit `window.chrome.webview.postMessage(objekt)`, der Kern antwortet mit `PostWebMessageAsJson`. In `spiel/oberflaeche/bruecke.js` steht das an einer Stelle, die Seiten benutzen nur `Bruecke.senden(seite, art, daten)` und `Bruecke.auf(seite, art, funktion)`.
- Ohne Fenster (Entwicklung unter Linux, Probe der Oberfläche) läuft derselbe Kern mit `dotnet run --project spiel/kern.tests -- bruecke-stdio`. Jede Zeile auf stdin ist eine Nachricht an den Kern, jede Zeile auf stdout eine Nachricht an die Oberfläche.

## Eine neue Seite anlegen

1. In `spiel/kern/Seiten/` eine Klasse von `Seite` schreiben mit `Name`, `Liefert`, `Auswahlen` und `BeiAuswahl`, und im `Spielkern` bei der Brücke anmelden.
2. Die Seite in `spiel/oberflaeche/` bauen, sie benutzt nur `Bruecke`.
3. Den Abschnitt "Die Listen" neu erzeugen und hier einfügen.

### Seite `einstellungen`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite) |
| `einstellungen` | Was gerade eingestellt ist | `sprache` (text, Kürzel der gewählten Sprache), `sprache_name` (text, Name der gewählten Sprache in ihr selbst, English oder Deutsch), `sprachen` (liste, Kürzel aller Sprachen in der Reihenfolge, in der die Pfeile sie durchlaufen) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite steht und fragt nach Texten und Einstellungen (Antwort texte und einstellungen) | keine |
| `sprache_vorher` | Pfeil links bei der Sprache (Antwort texte und einstellungen) | keine |
| `sprache_naechste` | Pfeil rechts bei der Sprache (Antwort texte und einstellungen) | keine |
| `zurueck` | Der Knopf Zurück (Antwort zeige) | keine |

### Seite `leer`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite) |
| `kern_bereit` | Der Kern läuft und sagt, was er beim Start geladen hat | `kern` (text, Name und Stand des Kerns), `daten_ok` (wahrheit, ja, wenn nichts fehlt oder kaputt ist), `dateien` (zahl, Zahl der gelesenen Dateien (daten und Massiv)), `felder` (zahl, Zahl der Felder des geladenen Massivs, 0 wenn keins geladen ist), `massiv` (text, Name des geladenen Massivs, leer wenn keins geladen ist), `sekunden` (zahl, wie lange das Laden gedauert hat), `meldungen` (liste, fertige Texte zu fehlenden oder kaputten Dateien in der gewählten Sprache, Liste von Text) |
| `wurf` | Antwort auf wuerfeln: ein Wurf des eigenen Würfels | `nr` (zahl, laufende Nummer des Wurfs seit dem Start), `wert` (zahl, Kommazahl von 0 bis unter 1), `augen` (zahl, ganze Zahl von 1 bis 6) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite steht und fragt nach Texten und ob der Kern bereit ist (Antwort texte und kern_bereit) | keine |
| `wuerfeln` | Der Knopf Würfeln wurde gedrückt (Antwort wurf) | keine |
| `einstellungen_oeffnen` | Das Zeichen oben rechts wurde gedrückt (Antwort zeige) | keine |

### Seite `bruecke`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `fehler` | Eine Nachricht der Oberfläche war falsch und wurde nicht ausgeführt | `grund` (text, was nicht stimmt), `seite` (text, Seite der Nachricht, kann leer sein), `art` (text, Art der Nachricht, kann leer sein) |


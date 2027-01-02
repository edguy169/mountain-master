# Brücke zwischen Kern und Oberfläche

Stand S6. Gilt nach P325. Die Liste je Seite wird mit jeder Seite länger. Wer eine Seite oder Nachricht ändert, ändert den Abschnitt "Die Listen" im selben Zug (`dotnet run --project spiel/kern.tests -- bruecke-liste` schreibt ihn, ein Test vergleicht ihn mit dem Code).

## Regeln

- Kern (C#) und Oberfläche (HTML, JavaScript) reden nur über Nachrichten in JSON. Es gibt keinen anderen Weg.
- Eine Nachricht hat genau drei Teile, nichts sonst.

```json
{"seite": "ziel", "art": "zeile_aendern", "daten": {"zeile": "jahr", "richtung": 1}}
```

  - `seite` ist die Seite der Oberfläche, zu der die Nachricht gehört.
  - `art` sagt, was die Nachricht bedeutet.
  - `daten` ist ein JSON-Objekt mit den Angaben der Art. Es dürfen genau die Angaben darin stehen, die in der Liste stehen, keine fehlt, keine ist übrig, jede hat die angegebene Art (text, zahl, wahrheit, liste, objekt).
- Es gibt zwei Richtungen.
  - **Kern an Oberfläche**: fertige Werte zum Anzeigen. Die Oberfläche rechnet nichts selbst.
  - **Oberfläche an Kern**: nur die Auswahl, also was angeklickt oder eingegeben wurde. Nie ein Ergebnis, nie eine Regel.
- Der Kern prüft jede Nachricht der Oberfläche gegen die Liste der Seite. Was nicht stimmt (kein JSON, fremdes Feld, unbekannte Seite oder Art, falsche oder fehlende Angabe, mehr als 1 MB), wird **nicht ausgeführt**. Die Antwort ist eine Nachricht der Seite `bruecke` mit der Art `fehler` und einem Satz als Grund.
- Der Kern darf selbst nur senden, was in seiner Liste steht. Sonst ist es ein Fehler im Kern und die Prüfung wird rot.
- Antworten gehören zur Seite der Auswahl. Eine Auswahl kann keine, eine oder mehrere Nachrichten des Kerns auslösen. Mit der Auswahl `start_fragen` fragt eine Seite, was der Kern gerade weiß. Fast alle Seiten (S6) antworten gleich: `texte` und `werte`, nach jeder weiteren Auswahl kommen die `werte` neu oder mit `zeige` die nächste Seite. Seiten mit `ueber` liegen über der Seite darunter (Menü, Profil).
- Zahlen, Texte und Listen sind gewöhnliches JSON. Kommazahlen werden mit Punkt geschrieben.
- **Kein Text im Code (P330).** Jeder Text, den der Spieler sieht, steht in `spiel/texte/en.json` (Grundsprache, muss vollständig sein) und `spiel/texte/de.json` (darf leer sein oder Lücken haben, dann gilt der englische Text). Ein Schlüssel hat zwei Teile mit einem Punkt. Für die Seiten aus S6 heißt er `seite.NAME_text` (NAME ist die Seite), `seite.alle_text` gilt für alle diese Seiten, `allgemein.` für alles, `seite.bsp_` und `seite.fmt_` braucht nur der Kern für fertige Werte. Die Oberfläche hat nur Schlüssel (`data-t`, `data-t-alt`, `data-t-label` im HTML), der Kern schickt die Texte der Seite in der gewählten Sprache mit der Nachricht `texte`. Lücken wie `{nr}` füllt die Oberfläche aus den Daten der Nachricht. Meldungen, die der Kern selbst zusammensetzt (Laden, Spielstand), sind Schlüssel mit Werten und werden erst bei der Anzeige zu Text. Ein Test (`TexteTests`) prüft, dass jeder Schlüssel im Code einen englischen Text hat, jeder Text gebraucht wird und in HTML, JavaScript und Kern kein Satz steht. Entwicklertexte (Fehler für Programmierer, die Beschreibungen in diesem Dokument, Prüfprotokolle) sind kein Spieltext und dürfen im Code stehen.
- Welche Sprache gilt, entscheidet der Kern (Einstellungen, `einstellungen.json` im Ordner des Spielers). Die Oberfläche schickt nur `zeile_aendern` mit der Zeile und der Richtung. Dasselbe gilt für Einheiten und Anzeige, Zahlen mit Einheit kommen immer als fertiger Text vom Kern.

## So läuft es im Fenster

- Windows (WebView2). Die Oberfläche schickt mit `window.chrome.webview.postMessage(objekt)`, der Kern antwortet mit `PostWebMessageAsJson`. In `spiel/oberflaeche/bruecke.js` steht das an einer Stelle, die Seiten benutzen nur `Bruecke.senden(seite, art, daten)` und `Bruecke.auf(seite, art, funktion)`.
- Ohne Fenster (Entwicklung unter Linux, Probe der Oberfläche) läuft derselbe Kern mit `dotnet run --project spiel/kern.tests -- bruecke-stdio`. Jede Zeile auf stdin ist eine Nachricht an den Kern, jede Zeile auf stdout eine Nachricht an die Oberfläche.

## Die 3D-Ansicht (S6.3)

Die Ansicht ist ein einziges Programm, `ansicht/berg.js`. Die eigenständige Seite für den Kartenbau (`ansicht/app.js`) und das Spiel (`spiel/oberflaeche/berg3d.js`) benutzen beide genau dieses. Im Spiel spricht sie über die Seite `berg3d`, egal auf welcher Seite sie gerade steht.

- **Dateien.** Das Fenster gibt der Oberfläche den Hauptordner frei. Die Ansicht holt sich Gelände, Felder und Wandnetze selbst aus `massive/`, der Kern liest seine Zahlen für sich. Beide lesen nur beim Betreten einer Gegend und dann gleichzeitig, deshalb kommt `gegend` sofort.
- **Wissen.** Was in den Feldern steckt, zeigt die Ansicht im Spiel nie aus der Karte, sondern nur aus `wissen`. Je Feld sind das 4 Byte.

| Byte | Bits | Inhalt |
|---|---|---|
| 0 | alle | Mitte der Schätzung, 1 bis 10, 0 nie gesehen |
| 1 | 0 und 1 | Wissen über die Schwierigkeit, 0 nie gesehen, 1 unsicher, 2 ziemlich sicher, 3 bekannt (P110) |
| 1 | 2 und 3 | Wissen über die Gefahr, ebenso |
| 1 | 4 und 5 | Lawinen, 0 nichts gesehen, 1 selten, 2 ab und zu, 3 oft |
| 1 | 6 und 7 | Steinschlag, ebenso |
| 2 | 0 und 1 | Eisschlag, ebenso |
| 2 | 2 und 3 | Spalten |
| 2 | 4 und 5 | Wechten |
| 2 | 6 und 7 | Schlafplatz, 0 nur sitzen bis 3 gut |
| 3 | 0 bis 3 | untere Zahl der Spanne |
| 3 | 4 bis 7 | Breite der Spanne |

- **Für S5.1.** Woher Ort, Zeit, Figur, andere Leute und Verirren kommen, steht in `ISeitenwerte` (`Berg3D`, `Tourort`, `Linien`, `RouteNehmen`, `Leiste`). Heute liefert das `Beispiel/BeispielBerg.cs`. Lager, Fixseile, Spuren, Schnee und Wissen liest `Bergansicht` schon aus der echten Welt.

## Eine neue Seite anlegen

1. In `spiel/kern/Seiten/` eine Klasse von `WerteSeite` schreiben (Angaben, Auswahlen, `Werte()`) und in `Seitenliste` eintragen. Woher die Werte kommen, steht in `ISeitenwerte`. In S6 sind das feste Beispielwerte in `spiel/kern/Seiten/Beispiel/`, nur diese Stelle wird später durch echte Werte ersetzt.
2. In `spiel/oberflaeche/seiten_vorher.js` oder `seiten_tour.js` eine Funktion mit dem Namen der Seite schreiben. Sie bekommt die Werte und gibt Elemente zurück, Bausteine stehen in `bausteine.js`.
3. In `spiel/probe_ablauf.py` durchklicken und fotografieren.
4. Den Abschnitt "Die Listen" neu erzeugen und hier einfügen.

### Seite `abenteuer`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Unterwegs auf einem Abenteuer, links die Karte, rechts was passiert | `leiste` (objekt, datum, uhr (leer im Lager), ort, wetter, zeichen (klar, wolken, schnee), zustand (text und art), seiten (Menü links, je id, name und an), name und gesicht der eigenen Figur), `relief` (objekt, Reliefkarte eines Abenteuers, leer beim Klettern: bild (Kennung für die Seite relief), breite und hoehe der Fläche, linie, gegangen (Punkte), orte (je x, y, name, seite (rechts, links, oben, unten, leer ohne Namen) und art), hier und tagesziel (x und y oder leer), massstab (breite und text), nah und kann_nah), `titel` (text, wo sie sind), `notfall` (wahrheit, roter Streifen über der Szene, wenn einer nicht mehr gehen kann), `text` (liste, Sätze zu dem, was passiert ist), `zitate` (liste, was jemand sagt, je text und gesicht), `frage` (text, worum es geht, leer wenn nichts zu entscheiden ist), `wahl` (liste, Antworten auf die Frage, je nr, name, zeit, meinung und art (achtung, wenn die Figur abrät)), `sonst` (liste, was man ohne Frage tun kann, je id und name), `kann_weiter` (wahrheit, nein, solange eine Frage offen oder alles vorbei ist), `ende` (wahrheit, ja, wenn nur noch der Bericht kommt), `leute` (liste, die Gruppe, je name, text, art und gesicht), `vorraete` (liste, je name, wert und art), `wetter` (liste, die nächsten Tage, je tag, zeichen, wort und achtung), `zeilen` (liste, Zeilen mit zwei Pfeilen, je Zeile id, name (fertiger Text), wert (fertiger Text) und frei (nein, wenn es nur einen Wert gibt). Bei vielen Werten dazu liste (alle, fertige Texte) und stelle (welcher gilt, minus 1 wenn keiner)) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `menue` | Das Zeichen oben rechts (Antwort zeige mit dem Menü) | keine |
| `seite` | Ein Punkt im Menü links (Antwort zeige) | `id` (text, id der Seite) |
| `ich` | Das eigene Bild unten links (Antwort zeige mit dem Profil) | keine |
| `weiter` | Ein Tag, bis etwas passiert, oder am Ende zum Bericht (Antwort zeige) | `wie` (text, tag oder ereignis) |
| `wahl` | Eine Antwort (Antwort zeige) | `nr` (zahl, Nummer) |
| `sonst` | Pause, umkehren, allein weiter oder Hilfe rufen (Antwort zeige, vorher oft mit einer Frage) | `id` (text, id) |
| `zeile_aendern` | Ein Pfeil an einer Zeile (Antwort werte) | `zeile` (text, id der Zeile), `richtung` (zahl, minus 1 für den Pfeil links, 1 für den Pfeil rechts) |
| `karte` | Ganze Strecke oder nur die Umgebung (Antwort werte) | `nah` (wahrheit, ja für die Umgebung) |
| `ganze_tour` | Whole trip (Antwort zeige) | keine |

### Seite `aussehen`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | New climber, Schritt 2, Aussehen (P311) | `name` (text, Vor- und Nachname), `wer` (text, Alter und Ort), `gesicht` (objekt, Kopf für den Zeichner, mit schluessel, angaben, ton und farbe), `kann_weiter` (wahrheit, nein, solange auf dieser Seite etwas nicht passt), `grund` (text, warum es nicht weitergeht, sonst leer), `zeilen` (liste, Zeilen mit zwei Pfeilen, je Zeile id, name (fertiger Text), wert (fertiger Text) und frei (nein, wenn es nur einen Wert gibt). Bei vielen Werten dazu liste (alle, fertige Texte) und stelle (welcher gilt, minus 1 wenn keiner)) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `menue` | Das Zeichen oben rechts (Antwort zeige mit dem Menü) | keine |
| `wuerfeln` | Der Knopf mit dem Würfel (Antwort werte) | keine |
| `zurueck` | Back (Antwort zeige) | keine |
| `weiter` | Next (Antwort zeige) | keine |
| `zeile_aendern` | Ein Pfeil an einer Zeile (Antwort werte) | `zeile` (text, id der Zeile), `richtung` (zahl, minus 1 für den Pfeil links, 1 für den Pfeil rechts) |
| `zeile_waehlen` | Ein Eintrag aus der aufgeklappten Liste (Antwort werte) | `zeile` (text, id der Zeile), `nr` (zahl, Stelle in der Liste, ab 0) |

### Seite `berg`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Am Berg, links der Berg in 3D, rechts die Szene (P303) | `leiste` (objekt, datum, uhr (leer im Lager), ort, wetter, zeichen (klar, wolken, schnee), zustand (text und art), seiten (Menü links, je id, name und an), name und gesicht der eigenen Figur), `karte` (wahrheit, ja, wenn es den Berg in 3D gibt), `umplanen` (wahrheit, ja, solange man den Weg noch ändern kann), `hinunter` (wahrheit, ja, wenn man oben steht und auch anders hinunter kann), `spielweise` (zahl, 0 alles spielen, 1 nur bei Gefahr fragen), `notfall` (wahrheit, roter Streifen über der Szene), `titel` (text, Überschrift der Szene), `ziel` (text, worum es gerade geht, wenn er jemandem hilft oder selbst Hilfe braucht, sonst leer), `abbrechen` (wahrheit, ja, wenn er den Einsatz jetzt abbrechen kann), `auftrag` (text, was heute dran ist, für welches Lager und wie weit sie sind, leer ohne Auftrag), `text` (text, höchstens vier Sätze), `zitate` (liste, was die anderen sagen, je text und gesicht), `abstand` (liste, wie weit sie im Lawinenhang vor ihnen auseinander gehen, je name und an (ja beim gewählten), leer ohne Hang), `hinweise` (liste, kurze Sätze zum Lesen: wer führt und was übernimmt, ob auf dem Grat eine Wechte zu sehen ist), `vorn` (liste, wer an der nächsten Stelle vorsteigen kann, je name, an (ja beim gewählten), geht und nicht (warum nicht), leer ohne Wahl), `sicherung` (liste, wie an der nächsten Stelle gesichert wird, je name, an und geht, leer ohne Wahl), `wahl` (liste, Möglichkeiten, je nr, name, zeit (wie lange dieser Schritt dauert, oder der Grund, warum es nicht geht), meinung (was der eigene Kletterer davon hält), art (achtung, wenn er abrät) und geht), `leute` (liste, die Seilschaft, je name, text, art und gesicht), `bis_ziel` (text, wie lange es bis oben oder unten noch dauert, steht einmal über den Möglichkeiten, leer ohne Auswahl), `essen` (text, wie lange das Essen reicht), `heute` (liste, die letzten drei Dinge, je uhr und text), `tabletten` (liste, Knöpfe zum Tablette nehmen, je id, name und warnung (leer, wenn nichts dagegen spricht), leer ohne Medizin), `tempo` (liste, vorsichtig, normal oder schnell, je nr, name und an, leer wo man es nicht wählen kann) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `menue` | Das Zeichen oben rechts (Antwort zeige mit dem Menü) | keine |
| `seite` | Ein Punkt im Menü links (Antwort zeige) | `id` (text, id der Seite) |
| `ich` | Das eigene Bild unten links (Antwort zeige mit dem Profil) | keine |
| `tablette` | Eine Tablette nehmen (Antwort zeige) | `id` (text, schmerz oder aufputsch) |
| `tempo` | Das Tempo der eigenen Seilschaft (Antwort zeige) | `nr` (zahl, 0 normal, 1 vorsichtig, 2 schnell) |
| `wahl` | Eine Möglichkeit (Antwort zeige) | `nr` (zahl, Nummer) |
| `vorn` | Wer an der nächsten Stelle vorsteigt (Antwort zeige) | `nr` (zahl, Nummer) |
| `sicherung` | Ohne Seil, gleichzeitig am Seil oder gesichert (Antwort zeige) | `nr` (zahl, Nummer) |
| `abstand` | Zusammen, mit Abstand oder einzeln durch den Lawinenhang (Antwort zeige) | `nr` (zahl, Nummer) |
| `einsatz_abbrechen` | Break off the rescue (Antwort zeige) | keine |
| `spielweise` | Play it all, Only danger oder Skip to the end (Antwort zeige) | `nr` (zahl, Nummer) |
| `rucksaecke` | Backpacks (Antwort zeige mit der Packliste) | keine |
| `umplanen` | Change the route (Antwort zeige) | keine |
| `ganze_tour` | Whole trip (Antwort zeige) | keine |

### Seite `berg3d`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `gegend` | Diese Karte zeigen. Kommt sofort, damit die Oberfläche schon lädt, während der Kern die Gegend betritt | `ordner` (text, Ordner der Karte), `nebenan` (wahrheit, ja, wenn sie im Kartenprojekt liegt und nicht in massive/), `ziel` (text, Kennung des Bergs, damit man ihn schon sieht, bevor der Kern fertig ist), `route` (text, Kennung der geplanten Route, kann leer sein) |
| `wissen` | Was die Figur über jedes Feld weiß oder glaubt (P110), nie die Wahrheit | `stand` (text, Kennung, die Oberfläche schickt sie bei offen wieder mit), `daten` (text, je Feld 4 Byte, gzip und Base64, Aufbau in spiel/BRUECKE.md) |
| `schnee` | Wo Neuschnee liegt | `daten` (text, je Feld 1 Byte (0 keiner, 255 ganz weiß), gzip und Base64, leer ohne Schnee) |
| `bild` | Alles, was über dem Berg liegt | `seite` (text, Name der Seite, auf der die Ansicht steht), `modus` (text, route (ansehen), linie (zeichnen, alle Felder farbig) oder tour (nur die eigene Linie)), `zeigt` (liste, Felder mit Farbe und Muster), `linien` (liste, je art (weg, route, luecke, umweg, fussweg, abstieg, seil, spur), felder und route (Kennung in der Karte, sonst leer)), `ringe` (liste, Felder, die man als Nächstes antippen kann), `marken` (liste, schwerste und gefährlichste Stellen, je nr, feld, art (schwer oder gefahr) und an), `leute` (liste, andere, je name, feld und blass (nur gehört, nicht gesehen), eine Menge ohne Namen dazu menge (Felder) und zahl (Köpfe), die eigenen Leute im Lager dazu links (ja, das Schild steht links vom Punkt)), `frage` (zahl, Feld mit Fragezeichen, wenn man merkt, dass man verirrt ist, sonst minus 1), `uhr` (objekt, bei einer Tour auf Zeit die laufende Uhr mit zeit, best (beste bekannte Zeit), stand (vor oder hinter ihr), art und steht (ja, sobald sie oben waren), sonst leer), `ich` (objekt, die eigene Linie und wo man ist, mit schluessel, route, felder, glied, irr (Irrwege) und sekunden (so lange wandert der Punkt), leer vor der Tour), `schilder` (liste, je name, art (gipfel, huette, lager, depot, eigen (Lager der eigenen Expedition), geplant), feld, x, y, z und wichtig, dazu ziel (ja) beim Berg, auf den man will), `genau` (wahrheit, ja, wenn man hier Feld für Feld plant, nein am Berg mit Wegpunkten und Zonen), `zonen` (liste, Gefahrenzonen am Berg, je nr, art (0 Lawinen, 1 Steinschlag, 2 Eisschlag), name, feld (Mitte), felder und an), `punkte` (liste, Felder, die der Spieler selbst angeklickt hat), `lager` (objekt, Basislager oder Ausgangspunkt mit feld und name, leer wenn es keinen gibt. Es ist immer zu sehen), `ende` (zahl, Feld, an dem die gemalte Linie gerade aufhört, sonst minus 1. Dort sind beim Malen Farben zu sehen, und der Blick wandert mit), `licht` (objekt, hoch und richtung der Sonne in Grad, dunkel (so viele Grad unter dem Horizont ist Nacht), halb und weg (schlechte Sicht in Metern, 0 heißt klar) und lampe in Metern), `blick` (objekt, wohin die Kamera schaut, mit nr (neu heißt hinfliegen), felder, wand (Kennung der Wand von vorn, sonst leer) und wandfelder (was darin in der Mitte steht)) |
| `feld` | Antwort auf feld, die Werte eines Felds, wie die Figur sie kennt | `feld` (zahl, Nummer, minus 1 wenn es hier nichts zu zeigen gibt), `quelle` (text, wie sicher sie sich ist), `zeilen` (liste, je name, wert und art) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `offen` | Die Ansicht ist zu sehen (Antwort gegend, wissen, schnee und bild) | `seite` (text, Name der Seite, auf der die Ansicht steht), `ordner` (text, Karte, die sie schon hat, sonst leer), `stand` (text, Wissen, das sie schon hat, sonst leer) |
| `feld` | Ein Klick auf ein Feld (Antwort feld, beim Zeichnen kommt es zur Linie dazu) | `seite` (text, Name der Seite, auf der die Ansicht steht), `feld` (zahl, Nummer des Felds) |
| `strich` | Eine Linie mit gedrückter Maustaste (Antwort bild) | `seite` (text, Name der Seite, auf der die Ansicht steht), `felder` (liste, Felder in der Reihenfolge, in der die Maus darüber ging) |
| `marke` | Eine markierte Stelle angeklickt (Antwort bild) | `seite` (text, Name der Seite, auf der die Ansicht steht), `nr` (zahl, Nummer der Stelle) |
| `zone` | Ein Klick auf eine Gefahrenzone (Antwort bild) | `seite` (text, Name der Seite, auf der die Ansicht steht), `nr` (zahl, Nummer der Zone), `feld` (zahl, Feld unter der Maus) |
| `da` | Die Gegend ist fertig gezeichnet (keine Antwort) | `ms` (zahl, wie lange es vom Öffnen an gedauert hat, fürs Protokoll) |

### Seite `bericht`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Der Bericht am Ende der Tour (P325) | `titel` (text, Berg und Route), `zeit` (text, Monat und Jahr), `karte` (wahrheit, ja, wenn die fertige Linie in 3D zu sehen ist), `abenteuer` (wahrheit, ja nach einem Abenteuer ohne Klettern), `relief` (objekt, Reliefkarte eines Abenteuers, leer beim Klettern: bild (Kennung für die Seite relief), breite und hoehe der Fläche, linie, gegangen (Punkte), orte (je x, y, name, seite (rechts, links, oben, unten, leer ohne Namen) und art), hier und tagesziel (x und y oder leer), massstab (breite und text), nah und kann_nah), `geschichte` (wahrheit, ja in der Kindheit und im World Mode, dann geht es danach mit Weiter zurück in die Geschichte), `zeilen` (liste, Ausgang, Dauer, Gipfel, Verletzungen, Erfrierungen und was neu ist, je name, wert und art), `taufe` (objekt, wer als Erster auf einer neuen Route war, gibt ihr einen Namen: frage, name, hinweis und vorschlaege (Texte), sonst leer), `danach` (objekt, was nach dem Tod des Spielers geschah: geht, offen und zeilen, je name (der Tag) und wert), `nochmal` (liste, nach einer gescheiterten Tour: was man beim nächsten Versuch ändern kann, je nr und name, sonst leer) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `menue` | Das Zeichen oben rechts (Antwort zeige mit dem Menü) | keine |
| `nachlesen` | Read again (Antwort zeige) | keine |
| `name_schreiben` | Der neuen Route einen Namen geben (Antwort werte) | `name` (text, der Name) |
| `name_wuerfeln` | Drei andere Vorschläge (Antwort werte) | keine |
| `danach` | What happened after, auf und zu (Antwort werte) | keine |
| `neue_tour` | New climb (Antwort zeige) | keine |
| `nochmal` | Dieselbe Tour noch einmal, mit einer Änderung (Antwort zeige) | `nr` (zahl, Nummer) |

### Seite `blatt`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Ein Blatt zum Nachlesen, die ganze Tour oder alle Vorräte | `titel` (text, Überschrift), `art` (text, tagebuch oder vorraete), `teile` (liste, je titel und zeilen mit links und rechts) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `schliessen` | Das Kreuz (Antwort zeige mit der Seite darunter) | keine |

### Seite `charakter`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | New climber, Schritt 4, Charakter und Körper | `name` (text, Vor- und Nachname), `wer` (text, Alter und Ort), `gesicht` (objekt, Kopf für den Zeichner, mit schluessel, angaben, ton und farbe), `kann_weiter` (wahrheit, nein, solange auf dieser Seite etwas nicht passt), `grund` (text, warum es nicht weitergeht, sonst leer), `gruppen` (liste, Charakter, Körper und Vorlieben, je name, stand (fertiger Text, wie viele gewählt sind) und eigenschaften mit id, name, an und frei (nein, wenn ein Gegensatz gewählt oder die Grenze erreicht ist)) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `menue` | Das Zeichen oben rechts (Antwort zeige mit dem Menü) | keine |
| `wuerfeln` | Der Knopf mit dem Würfel (Antwort werte) | keine |
| `zurueck` | Back (Antwort zeige) | keine |
| `weiter` | Done (Antwort zeige) | keine |
| `eigenschaft` | Eine Eigenschaft an- oder abwählen (Antwort werte) | `id` (text, id der Eigenschaft) |

### Seite `einstellungen`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Was gerade eingestellt ist | `zeilen` (liste, Zeilen mit zwei Pfeilen, je Zeile id, name (fertiger Text), wert (fertiger Text) und frei (nein, wenn es nur einen Wert gibt). Bei vielen Werten dazu liste (alle, fertige Texte) und stelle (welcher gilt, minus 1 wenn keiner)), `meldung` (text, Satz, wenn sich die Einstellungen nicht speichern ließen, sonst leer) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `menue` | Das Zeichen oben rechts (Antwort zeige mit dem Menü) | keine |
| `zeile_aendern` | Ein Pfeil an einer Zeile, sprache, einheiten, anzeige oder routennamen (Antwort texte und werte) | `zeile` (text, id der Zeile), `richtung` (zahl, minus 1 für den Pfeil links, 1 für den Pfeil rechts) |
| `zurueck` | Back (Antwort zeige mit der Seite davor) | keine |

### Seite `expedition`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Das Lager und die ganze Expedition auf einen Blick | `leiste` (objekt, datum, uhr (leer im Lager), ort, wetter, zeichen (klar, wolken, schnee), zustand (text und art), seiten (Menü links, je id, name und an), name und gesicht der eigenen Figur), `kann_vorspulen` (wahrheit, nein, solange die eigene Seilschaft am Berg ist), `abstieg` (wahrheit, ja, wenn die Expedition abgebrochen ist und nur noch heruntersteigt, dann gibt es statt der drei Knöpfe oben nur Weiter), `heute` (text, was die eigene Figur zuletzt im Lager mitbekommen hat, sonst leer), `abend` (liste, was der letzte Tag am Berg gebracht hat, je ein Satz, leer ohne), `jetzt` (liste, höchstens drei Dinge, je nr, titel, grund (warum das dran ist oder warum nichts, sonst leer) und knoepfe (Texte)), `berg` (objekt, Umriss der Linie auf einer Fläche von 716 mal 372: titel, begangen und offen (Punkte des Wegs), lager (je name, hoehe, x, y, schild (Höhe des Schilds), steht, vorrat, leute), hier (die eigene Seilschaft am Berg, sonst leer), gipfel, karte. In einer großen Wand statt dessen titel, karte und wand: umriss, toene (Relief, je Kästchen eine Ziffer) und spalten, fertig, offen, seile (Punkte), plaetze (je art unten, lager, geplant, band oder ziel, name, hoehe, x, y, schild, stand, leute) und hier), `gruppen` (liste, Seilschaften, je nr, ort, leute (name, text, art, gesicht), traeger (fertiger Text, wie viele Hochträger dabei sind) und morgen (was sie heute tun, leer, solange sie am Berg ist)), `einteilen` (liste, die zwei Möglichkeiten, wer die Leute einteilt, die Figur oder der Spieler, je name und an. Leer, wenn man es nicht umstellen kann), `andere` (liste, die selbst angelegten weiteren Teams, je name und wert), `wetterquelle` (text, woher die Vorhersage kommt), `wetter` (liste, fünf Tage, je tag, zeichen, wort und achtung), `vorraete` (liste, je name, wert und art), `ablauf` (liste, der ganze Ablauf mit Lagern, je name, wert und stand (fertig, jetzt oder leer), sonst leer), `plan` (liste, die nächsten Termine, je name und wert), `tabletten` (liste, Knöpfe zum Tablette nehmen, je id, name und warnung (leer, wenn nichts dagegen spricht), leer ohne Medizin) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `menue` | Das Zeichen oben rechts (Antwort zeige mit dem Menü) | keine |
| `seite` | Ein Punkt im Menü links (Antwort zeige) | `id` (text, id der Seite) |
| `ich` | Das eigene Bild unten links (Antwort zeige mit dem Profil) | keine |
| `tablette` | Eine Tablette nehmen (Antwort zeige) | `id` (text, schmerz oder aufputsch) |
| `jetzt` | Ein Knopf unter Was jetzt (Antwort zeige) | `nr` (zahl, nr des Dings), `knopf` (zahl, Nummer des Knopfs) |
| `lagerplatz` | Ein Lager in der Bergzeichnung setzen oder wegnehmen (Antwort werte) | `feld` (zahl, feld des Platzes) |
| `vorspulen` | Zeit vergehen lassen (Antwort zeige) | `wie` (text, tag, woche oder ereignis) |
| `aendern` | Change bei einer Seilschaft (Antwort zeige) | `gruppe` (zahl, nr der Seilschaft) |
| `einteilen` | Umstellen, wer einteilt, der Spieler oder seine Figur (Antwort werte) | keine |
| `vorraete` | Alle Vorräte (Antwort zeige) | keine |
| `in_3d` | See it in 3D (Antwort zeige) | keine |
| `plan` | Change beim Plan (Antwort zeige) | keine |

### Seite `frage`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Jemand fragt, oder man wählt etwas im Plan. Ein Blatt mit höchstens drei Antworten | `name` (text, wer fragt, leer wenn niemand), `gesicht` (objekt, sein Kopf, sonst leer), `titel` (text, die Frage), `gedanke` (text, was die eigene Figur dazu weiß, sonst leer), `gruende` (liste, fertige Sätze unter der Frage, je Grund einer, meist leer), `antworten` (liste, Texte der Antworten) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `antwort` | Eine Antwort (Antwort zeige) | `nr` (zahl, Nummer der Antwort) |
| `schliessen` | Nicht geantwortet, zählt wie nichts sagen (Antwort zeige) | keine |

### Seite `gegend`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Alle Gegenden zur Auswahl, ein Blatt über Ort und Zeit. Das Suchfeld filtert nur die Anzeige | `titel` (text, Überschrift), `suche` (text, Hinweis im Suchfeld), `gewaehlt` (text, id der Gegend, die gerade gewählt ist), `region` (text, Teil der Welt, der zuerst offen ist), `regionen` (liste, Teile der Welt, je id und name), `gegenden` (liste, je Gegend id, name, region, ab (leer, sonst fertiger Text, ab wann man dort eine Route kennt, bei Abenteuern dazu die Länge) und berge (id und name)) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `nehmen` | Eine Gegend oder ein Berg darin (Antwort zeige) | `gegend` (text, id der Gegend), `berg` (text, id des Bergs, leer für den ersten der Gegend) |
| `schliessen` | Das Kreuz (Antwort zeige) | keine |

### Seite `gesicht`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `bild` | Antwort auf holen | `schluessel` (text, Kennung des Kopfs), `bild` (text, das fertige Bild (data:image/jpeg), leer wenn es noch nicht gezeichnet ist) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `holen` | Gibt es diesen Kopf schon? (Antwort bild) | `schluessel` (text, Kennung des Kopfs) |
| `gezeichnet` | Der Zeichner hat einen Kopf fertig, der Kern merkt ihn sich (keine Antwort) | `schluessel` (text, Kennung des Kopfs), `bild` (text, das fertige Bild (data:image/jpeg)), `ms` (zahl, wie lange das Zeichnen gedauert hat, fürs Protokoll) |

### Seite `heimat`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | New climber, Schritt 1, Name, Geschlecht, Heimat und Alter (P311) | `name` (text, Vor- und Nachname), `wer` (text, Alter und Ort), `gesicht` (objekt, Kopf für den Zeichner, mit schluessel, angaben, ton und farbe), `kann_weiter` (wahrheit, nein, solange auf dieser Seite etwas nicht passt), `grund` (text, warum es nicht weitergeht, sonst leer), `zeilen` (liste, Zeilen mit zwei Pfeilen, je Zeile id, name (fertiger Text), wert (fertiger Text) und frei (nein, wenn es nur einen Wert gibt). Bei vielen Werten dazu liste (alle, fertige Texte) und stelle (welcher gilt, minus 1 wenn keiner)), `frau` (wahrheit, ja für eine Frau), `fest` (wahrheit, ja, wenn man hier nicht zwischen Mann und Frau wählt, in der Kindheit ist es immer ein Junge (P199)), `vorname` (text, Vorname), `nachname` (text, Nachname) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `menue` | Das Zeichen oben rechts (Antwort zeige mit dem Menü) | keine |
| `wuerfeln` | Der Knopf mit dem Würfel (Antwort werte) | keine |
| `zurueck` | Back (Antwort zeige) | keine |
| `weiter` | Next (Antwort zeige) | keine |
| `zeile_aendern` | Ein Pfeil an einer Zeile (Antwort werte) | `zeile` (text, id der Zeile), `richtung` (zahl, minus 1 für den Pfeil links, 1 für den Pfeil rechts) |
| `zeile_waehlen` | Ein Eintrag aus der aufgeklappten Liste (Antwort werte) | `zeile` (text, id der Zeile), `nr` (zahl, Stelle in der Liste, ab 0) |
| `geschlecht` | Mann oder Frau (Antwort werte) | `frau` (wahrheit, ja für eine Frau) |
| `name_schreiben` | Ein Name wurde geschrieben (Antwort werte) | `vorname` (text, Vorname), `nachname` (text, Nachname) |
| `name_wuerfeln` | Der Würfel neben dem Namen (Antwort werte) | keine |

### Seite `karriere`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | New career, wie man anfängt | `endgueltig` (wahrheit, ja, wenn der Tod endgültig ist und das Spiel von selbst speichert (P22)), `bereit` (wahrheit, nein, wenn beim Start Dateien fehlten) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `menue` | Das Zeichen oben rechts (Antwort zeige mit dem Menü) | keine |
| `kindheit` | Mit vier Jahren anfangen (Antwort zeige) | keine |
| `achtzehn` | Gleich mit 18 anfangen (Antwort zeige) | keine |
| `erwachsen` | Ohne Kindheit mit 18 bis 23 anfangen, aus jedem Land (Antwort zeige) | keine |
| `tod` | Ist der Tod endgültig? (Antwort werte) | `endgueltig` (wahrheit, ja oder nein) |
| `zurueck` | Back (Antwort zeige) | keine |

### Seite `kindheit`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Eine Szene der Kindheit | `art` (text, szene, rueckblick, tot oder leer), `titel` (text, wie alt man ist), `zeit` (text, Monat und Jahr), `bild` (text, Name des gezeichneten Bilds), `text` (liste, Absätze), `antworten` (liste, Texte der Knöpfe), `tour` (wahrheit, ja, wenn hier eine feste Tour losgeht. Die zweite Antwort überspringt sie), `zeilen` (liste, beim Rückblick je name, wert und art), `plan` (liste, der Wochenplan, Zeilen mit zwei Pfeilen, je Zeile id, name (fertiger Text), wert (fertiger Text) und frei (nein, wenn es nur einen Wert gibt). Bei vielen Werten dazu liste (alle, fertige Texte) und stelle (welcher gilt, minus 1 wenn keiner), sonst leer), `zum_plan` (text, Knopf, der den Wochenplan aufschlägt, leer wenn es noch keinen gibt), `eigene` (text, Knopf für eine selbst geplante Tour, leer wenn es gerade keine gibt), `geht` (wahrheit, nein, solange im Wochenplan noch nichts steht), `grund` (text, warum es noch nicht geht, sonst leer) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `menue` | Das Zeichen oben rechts (Antwort zeige mit dem Menü) | keine |
| `zeile_aendern` | Ein Pfeil im Wochenplan (Antwort werte) | `zeile` (text, id der Zeile), `richtung` (zahl, minus 1 für den Pfeil links, 1 für den Pfeil rechts) |
| `plan` | Den Wochenplan aufschlagen (Antwort werte) | keine |
| `eigene` | Eine Tour selbst planen (Antwort zeige) | keine |
| `antwort` | Ein Knopf (Antwort zeige) | `nr` (zahl, Nummer des Knopfs) |

### Seite `lehre`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `zeigt` | Was man hier zum ersten Mal macht. Ohne Kindheit kommt diese Nachricht nie | `aktiv` (wahrheit, nein, wenn die feste Tour vorbei ist), `zeigt` (text, was aufleuchtet, der Name eines Knopfs oder Kastens, sonst leer), `wartet` (wahrheit, ja, solange man die Karte erst drehen muss), `text` (text, was jemand dazu sagt, leer am Berg, dort steht es in der Szene), `name` (text, wer es sagt), `gesicht` (objekt, sein Kopf), `fehlt` (liste, was auf dieser Tour noch nicht dran ist und deshalb nicht zu sehen ist), `ueberspringen` (text, Knopf, mit dem man die Tour überspringt), `tabelle` (liste, ein Vergleich nebeneinander, Zeilen aus drei Texten, die erste ist die Überschrift, sonst leer) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `gedreht` | Die Karte wurde gedreht (Antwort zeige) | keine |
| `ueberspringen` | Diese Tour überspringen (Antwort zeige) | keine |

### Seite `linie`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Eine eigene Linie ziehen oder den Weg am Berg ändern (P333) | `leiste` (objekt, wie auf den Seiten der Tour, leer vor der Tour), `laedt` (wahrheit, ja, solange der Kern die Gegend noch nicht betreten hat. Dann sind alle Listen leer), `kaputt` (wahrheit, ja, wenn sich die Karte nicht laden ließ), `karriere` (wahrheit, ja im World Mode, dann gehört die Seite zur Planung und nicht zur einzelnen Tour), `titel` (text, Name des Bergs), `name` (text, Vorname der eigenen Figur), `gesicht` (objekt, ihr Kopf), `felder` (text, wie viele Felder die Linie hat, leer ohne Linie), `linienname` (text, der Arbeitsname, den man ihr gegeben hat, sonst leer. Nicht name, so heißt auf diesen Seiten die Figur (FIX-14, Punkt 60)), `zeilen` (liste, zur Linie, je name, wert (kann leer sein) und art), `wert` (liste, was die Tour ungefähr wert ist, ebenso), `meinung` (text, was die Figur dazu sagt), `feld` (objekt, das zuletzt berührte Feld mit quelle und zeilen, sonst leer), `stelle` (objekt, die angeklickte Stelle mit titel und umwege (je nr und text), sonst leer), `vorschlaege` (liste, je nr, text (schwerste Stelle), art und an), `kann_zurueck` (wahrheit, ja, wenn es etwas zurückzunehmen gibt), `kann_loeschen` (wahrheit, ja, wenn es etwas Gezeichnetes zum Löschen gibt), `kann_fertig` (wahrheit, ja, wenn die Figur die Linie zu Ende suchen kann), `oben` (wahrheit, ja, wenn die Linie oben ankommt), `grund` (text, warum man noch nicht planen kann, sonst leer), `fertig` (text, Beschriftung des Knopfs zum Fertigmachen), `umplanen` (wahrheit, ja, wenn man am Berg ist und den Weg ändert), `genau` (wahrheit, ja in einer steilen Wand, dort plant man Feld für Feld, sonst mit wenigen Wegpunkten), `zone` (objekt, die angeklickte Gefahrenzone mit titel, satz, wege (je nr und text, nr minus 1 heißt nur der Satz) und durch (Beschriftung des Knopfs, der doch hineingeht), sonst leer), `bekannte` (liste, beim Umplanen die bekannten Routen, die hier vorbeikommen, je id und name) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `menue` | Das Zeichen oben rechts (Antwort zeige mit dem Menü) | keine |
| `seite` | Ein Punkt im Menü links (Antwort zeige) | `id` (text, id der Seite) |
| `ich` | Das eigene Bild unten links (Antwort zeige mit dem Profil) | keine |
| `schritt_zurueck` | Undo (Antwort werte) | keine |
| `name_schreiben` | Einen Arbeitsnamen für die Linie eintragen (Antwort werte) | `name` (text, der Name) |
| `loeschen` | Clear (Antwort werte) | keine |
| `bekannte` | Am Berg auf eine bekannte Route wechseln, die hier vorbeikommt (Antwort werte) | `id` (text, id der Route) |
| `zu_ende` | Die Figur macht die Linie fertig (Antwort werte) | keine |
| `vorschlag` | Eine vorgeschlagene Linie nehmen (Antwort werte) | `nr` (zahl, Nummer) |
| `umweg` | Einen Umweg nehmen (Antwort werte) | `nr` (zahl, Nummer) |
| `seitenweg` | Links oder rechts um die Zone herum (Antwort werte) | `nr` (zahl, Nummer) |
| `mitten_durch` | Doch durch die Zone (Antwort werte) | keine |
| `zone_zu` | Die Zone wieder schließen (Antwort werte) | keine |
| `merken` | Save for later (Antwort zeige) | keine |
| `planen` | Diese Linie planen (Antwort zeige) | keine |
| `zurueck` | Der Pfeil neben dem Titel (Antwort zeige) | keine |

### Seite `menue`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Das Menü | `von_selbst` (wahrheit, ja, wenn das Spiel auf dieser Tour von selbst speichert, dann geht beides nicht von Hand (P22)), `kann_speichern` (wahrheit, nein, wenn das Spiel nicht speichern kann), `kann_laden` (wahrheit, ja, wenn es einen Spielstand gibt), `gespeichert` (wahrheit, ja, direkt nach dem Speichern), `meldung` (text, fertiger Text, wenn Speichern oder Laden nicht ging, sonst leer) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `speichern` | Save (Antwort werte) | keine |
| `laden` | Load (Antwort zeige mit der Seite des Spielstands, der Liste oder einer Frage, oder werte mit einer Meldung) | keine |
| `ordner` | Den Ordner mit den Spielständen aufmachen (keine Antwort) | keine |
| `einstellungen` | Settings (Antwort zeige) | keine |
| `beenden` | Quit (keine Antwort, oder zeige mit einer Frage) | keine |
| `schliessen` | Das Kreuz (Antwort zeige mit der Seite darunter) | keine |

### Seite `morgen`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Wer macht heute was (P309) | `leute` (liste, alle am selben Ort, je id, name, zustand (leer wenn alles gut ist), an (geht mit) und gesicht), `am_berg` (liste, Aufgaben am Berg, je id, name, an, warnung und zeit), `im_lager` (liste, Aufgaben im Lager, ebenso, dazu grund (warum das heute nicht geht, leer, wenn es geht)), `lager` (text, Überschrift der zweiten Spalte), `ruhig` (wahrheit, gilt gleich für alle ruhigen Tage) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `person` | Geht mit oder nicht (Antwort werte) | `id` (text, id) |
| `aufgabe` | Eine Aufgabe (Antwort werte) | `id` (text, id) |
| `ruhig` | Der Haken für alle ruhigen Tage (Antwort werte) | keine |
| `fertig` | OK (Antwort zeige) | keine |
| `schliessen` | Cancel (Antwort zeige) | keine |

### Seite `packliste`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Eine Spalte je Person und eine für das, was am Ausgangspunkt bleibt. Unterwegs öffnen die Rucksäcke dieselbe Seite (P325) | `auf_tour` (wahrheit, ja, wenn man sie unterwegs öffnet), `berg` (text, im World Mode der Berg als Überschrift, sonst leer), `spalten` (liste, je name, gewicht (fertiger Text), zu_viel (ja oder nein), gesicht (fehlt bei der letzten Spalte) und teile mit name, gewicht und wofuer (ein Satz, wofür es auf dieser Route gut ist)), `grund` (text, warum man noch nicht losgehen kann, dann ist der Knopf grau, sonst leer), `gepackt` (text, wer für welche Route gepackt hat, unterwegs leer), `fehlt` (liste, was nötig ist und in keinem Rucksack steckt, je name und grund), `lager` (liste, was für jedes Lager bereitliegt, je name und was (fertiger Text), sonst leer), `zeilen` (liste, wann die Sauerstoffflaschen aufgesetzt werden, leer, wenn keiner selbst welche trägt), `tragtiere` (liste, leer, wenn es auf dem Weg ins Basislager keine Tragtiere gibt, sonst ein Eintrag: art (Bild), name und traeger (fertige Texte), mehr und weniger (ja, wenn der Knopf geht) und in der Karriere kosten) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `menue` | Das Zeichen oben rechts (Antwort zeige mit dem Menü) | keine |
| `tragtiere_aendern` | Ein Tragtier mehr oder weniger (Antwort werte) | `richtung` (zahl, minus 1 für den Pfeil links, 1 für den Pfeil rechts) |
| `zeile_aendern` | Ein Pfeil an einer Zeile (Antwort werte) | `zeile` (text, id der Zeile), `richtung` (zahl, minus 1 für den Pfeil links, 1 für den Pfeil rechts) |
| `zeile_waehlen` | Ein Eintrag aus der aufgeklappten Liste (Antwort werte) | `zeile` (text, id der Zeile), `nr` (zahl, Stelle in der Liste, ab 0) |
| `verschieben` | Ein Teil in eine andere Spalte gezogen (Antwort werte) | `von` (zahl, Nummer der Spalte), `teil` (zahl, Nummer des Teils darin), `nach` (zahl, Nummer der neuen Spalte) |
| `neu_packen` | Pack again, die Figur packt noch einmal selbst (Antwort werte) | keine |
| `zurueck` | Back (Antwort zeige) | keine |
| `los` | Start climb (Antwort zeige) | keine |

### Seite `planung`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Der Plan der laufenden Tour, zum Umplanen | `leiste` (objekt, datum, uhr (leer im Lager), ort, wetter, zeichen (klar, wolken, schnee), zustand (text und art), seiten (Menü links, je id, name und an), name und gesicht der eigenen Figur), `titel` (text, Name des Bergs), `zurueck` (text, Name der Seite, zu der der Pfeil führt), `zeilen` (liste, je id, name, wert, gesichter und aendern (ja, wenn es etwas zu wählen gibt)), `termine` (liste, je name und wert), `kann_absagen` (wahrheit, nein, solange die eigene Seilschaft am Berg ist) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `menue` | Das Zeichen oben rechts (Antwort zeige mit dem Menü) | keine |
| `seite` | Ein Punkt im Menü links (Antwort zeige) | `id` (text, id der Seite) |
| `ich` | Das eigene Bild unten links (Antwort zeige mit dem Profil) | keine |
| `aendern` | Change an einer Zeile (Antwort zeige) | `id` (text, id der Zeile) |
| `absagen` | Cancel this trip (Antwort zeige mit einer Frage) | keine |
| `zurueck` | Der Pfeil neben dem Titel (Antwort zeige) | keine |

### Seite `profil`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Eine Person ansehen | `name` (text, Vor- und Nachname), `wer` (text, Alter und Ort), `angaben` (liste, Talent, Schwerpunkt und Verschleiß, wenn er welchen hat, je name und wert), `gesicht` (objekt, Kopf für den Zeichner), `werte` (liste, die zehn Fähigkeiten, je name und wert), `gruppen` (liste, Charakter und Körper, je name und eigenschaften (fertige Texte)), `kann_aendern` (wahrheit, ja, solange die Tour nicht begonnen hat) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `aendern` | Edit, dieselben vier Schritte wie bei New climber (Antwort zeige) | keine |
| `schliessen` | Das Kreuz (Antwort zeige mit der Seite darunter) | keine |

### Seite `proviant`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Was auf ein Abenteuer mitkommt und wohin man Nachschub bestellt | `titel` (text, Name des Abenteuers), `zeit` (text, Länge und erster Tag), `zeilen` (liste, Zeilen mit zwei Pfeilen, je Zeile id, name (fertiger Text), wert (fertiger Text) und frei (nein, wenn es nur einen Wert gibt). Bei vielen Werten dazu liste (alle, fertige Texte) und stelle (welcher gilt, minus 1 wenn keiner)), `nachschub` (liste, Orte, wohin man in diesem Jahr etwas bestellen kann, je nr, name und an), `angaben` (liste, was daraus folgt, je name, wert und art), `relief` (objekt, Reliefkarte eines Abenteuers, leer beim Klettern: bild (Kennung für die Seite relief), breite und hoehe der Fläche, linie, gegangen (Punkte), orte (je x, y, name, seite (rechts, links, oben, unten, leer ohne Namen) und art), hier und tagesziel (x und y oder leer), massstab (breite und text), nah und kann_nah) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `menue` | Das Zeichen oben rechts (Antwort zeige mit dem Menü) | keine |
| `zeile_aendern` | Ein Pfeil an einer Zeile (Antwort werte) | `zeile` (text, id der Zeile), `richtung` (zahl, minus 1 für den Pfeil links, 1 für den Pfeil rechts) |
| `nachschub` | Hierhin bestellen oder nicht (Antwort werte) | `nr` (zahl, nr des Orts) |
| `neu_packen` | Pack again, die Figur packt selbst (Antwort werte) | keine |
| `zurueck` | Back (Antwort zeige) | keine |
| `los` | Losgehen (Antwort zeige) | keine |

### Seite `relief`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `bild` | Antwort auf holen | `schluessel` (text, Kennung der Karte), `bild` (text, das Bild (data:image/png), leer wenn es die Kennung nicht gibt), `rand` (text, wie deckend es ist, als Maske darüber (data:image/png), leer wenn überall ganz) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `holen` | Das Bild zu einer Karte (Antwort bild) | `schluessel` (text, Kennung der Karte) |

### Seite `rollen`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Wer im Team wofür da ist (P171), ab vier Leuten | `zeilen` (liste, Zeilen mit zwei Pfeilen, je Zeile id, name (fertiger Text), wert (fertiger Text) und frei (nein, wenn es nur einen Wert gibt). Bei vielen Werten dazu liste (alle, fertige Texte) und stelle (welcher gilt, minus 1 wenn keiner), dazu gesicht), `kann_aendern` (wahrheit, ja, wenn die eigene Figur leitet und gerade nicht am Berg ist) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `zeile_aendern` | Ein Pfeil an einer Rolle (Antwort werte) | `zeile` (text, id der Zeile), `richtung` (zahl, minus 1 für den Pfeil links, 1 für den Pfeil rechts) |
| `vorschlagen` | Jede Rolle dem Besten geben (Antwort werte) | keine |
| `schliessen` | Fertig oder das Kreuz (Antwort zeige) | keine |

### Seite `route`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Der Berg in 3D mit den bekannten Routen und dem Knopf für eine neue | `leiste` (objekt, wie auf den Seiten der Tour, leer vor der Tour), `laedt` (wahrheit, ja, solange der Kern die Gegend noch nicht betreten hat. Dann sind alle Listen leer), `kaputt` (wahrheit, ja, wenn sich die Karte nicht laden ließ), `karriere` (wahrheit, ja im World Mode, dann gehört die Seite zur Planung und nicht zur einzelnen Tour), `titel` (text, Name des Bergs), `name` (text, Vorname der eigenen Figur), `gesicht` (objekt, ihr Kopf), `routen` (liste, je id, name, jahr, kann (schaffst du, schwer für dich, noch zu schwer), art und an), `angaben` (liste, zur gewählten Route, je name, wert und art), `planen` (text, Beschriftung des Knopfs, leer wenn man hier nichts wählen kann), `gemerkt` (liste, eigene Linien für später, je nr und name), `meldung` (text, fertiger Text, direkt nachdem man eine Linie gemerkt hat, sonst leer (FIX-13, Fund 84)) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `menue` | Das Zeichen oben rechts (Antwort zeige mit dem Menü) | keine |
| `seite` | Ein Punkt im Menü links (Antwort zeige) | `id` (text, id der Seite) |
| `ich` | Das eigene Bild unten links (Antwort zeige mit dem Profil) | keine |
| `waehlen` | Eine Route in der Liste, noch einmal hebt es auf (Antwort werte) | `id` (text, id der Route) |
| `planen` | Die gewählte Route planen (Antwort zeige) | keine |
| `zeichnen` | Draw a line (Antwort zeige) | keine |
| `vorschlagen` | Die Figur schlägt Linien vor (Antwort zeige) | keine |
| `weiter` | An einer gemerkten Linie weitermachen (Antwort zeige) | `nr` (zahl, Nummer der Linie) |
| `zurueck` | Der Pfeil neben dem Titel (Antwort zeige) | keine |

### Seite `rueckfrage`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Das Spiel fragt selbst, beim Beenden, wenn das Speichern nicht geht oder wenn beim Laden etwas verloren ginge | `titel` (text, die Frage), `text` (text, was man dazu wissen muss, sonst leer), `antworten` (liste, Texte der Antworten) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `antwort` | Eine Antwort (Antwort zeige, beim Beenden keine) | `nr` (zahl, Nummer der Antwort) |
| `schliessen` | Das Kreuz, zählt wie Zurück (Antwort zeige) | keine |

### Seite `staende`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Alle Spielstände | `staende` (liste, je id, art (fertiger Text, Tour oder Karriere), name, wo (Berg und Tag im Spiel), wann (wann gespeichert), jetzt (ja, wenn er gerade läuft), geht (ja, wenn man ihn laden kann), grund (warum nicht, sonst leer) und kopie (ja, wenn man ihn kopieren kann)), `meldung` (text, fertiger Text, wenn das Laden nicht ging, sonst leer) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `laden` | Einen Spielstand laden (Antwort zeige, auch mit einer Frage, oder werte mit einer Meldung) | `id` (text, Kennung) |
| `kopieren` | Einen Spielstand kopieren, nicht bei endgültigem Tod (Antwort werte) | `id` (text, Kennung) |
| `schliessen` | Das Kreuz (Antwort zeige mit der Seite darunter) | keine |

### Seite `start`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Was auf der Startseite steht | `kann_laden` (wahrheit, ja, wenn es einen Spielstand gibt), `karriere` (wahrheit, ja, wenn New career im Menü steht. Bis der World Mode fertig ist, nur mit MM_KARRIERE=1 (vom Auftraggeber am 26.12.2026)), `daten_ok` (wahrheit, nein, wenn beim Start eine Datei fehlte oder kaputt war, ohne die man nicht spielen kann), `meldungen` (liste, fertige Texte zu Problemen beim Start oder beim Laden, sonst leer) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `neue_tour` | Single climb (Antwort zeige) | keine |
| `karriere` | New career (Antwort zeige) | keine |
| `kindheit` | Childhood, mit vier Jahren anfangen, auch ohne World Mode (Antwort zeige) | keine |
| `laden` | Load (Antwort zeige mit der Seite des Spielstands oder der Liste, oder werte mit einer Meldung) | keine |
| `einstellungen` | Settings (Antwort zeige) | keine |
| `beenden` | Quit, das Fenster schließt sich (keine Antwort) | keine |

### Seite `talent`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | New climber, Schritt 3, Talent und Können (P186) | `name` (text, Vor- und Nachname), `wer` (text, Alter und Ort), `gesicht` (objekt, Kopf für den Zeichner, mit schluessel, angaben, ton und farbe), `kann_weiter` (wahrheit, nein, solange auf dieser Seite etwas nicht passt), `grund` (text, warum es nicht weitergeht, sonst leer), `zeilen` (liste, Zeilen mit zwei Pfeilen, je Zeile id, name (fertiger Text), wert (fertiger Text) und frei (nein, wenn es nur einen Wert gibt). Bei vielen Werten dazu liste (alle, fertige Texte) und stelle (welcher gilt, minus 1 wenn keiner)), `faehigkeiten` (liste, die zehn Fähigkeiten, je id, name, wert (text, so wie ihn das Alter zulässt), mehr und weniger (ja, wenn der Knopf geht)), `uebrig` (text, fertiger Text, wie viele Punkte noch frei sind), `hinweis` (text, warum Talentstufen fehlen und ob man im Staatskader startet, sonst leer), `erklaerung` (text, was Talent, Schwerpunkt und Punkte bedeuten) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `menue` | Das Zeichen oben rechts (Antwort zeige mit dem Menü) | keine |
| `wuerfeln` | Der Knopf mit dem Würfel (Antwort werte) | keine |
| `zurueck` | Back (Antwort zeige) | keine |
| `weiter` | Next (Antwort zeige) | keine |
| `zeile_aendern` | Ein Pfeil an einer Zeile (Antwort werte) | `zeile` (text, id der Zeile), `richtung` (zahl, minus 1 für den Pfeil links, 1 für den Pfeil rechts) |
| `zeile_waehlen` | Ein Eintrag aus der aufgeklappten Liste (Antwort werte) | `zeile` (text, id der Zeile), `nr` (zahl, Stelle in der Liste, ab 0) |
| `faehigkeit_aendern` | Plus oder Minus an einer Fähigkeit (Antwort werte) | `id` (text, id der Fähigkeit), `richtung` (zahl, minus 1 für den Pfeil links, 1 für den Pfeil rechts) |

### Seite `team`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Wer mitgeht, dazu weitere Teams (P328) | `teams` (liste, Namen aller Teams, das eigene zuerst, leer solange es nur das eigene gibt), `gezeigt` (zahl, Nummer des gezeigten Teams, 0 ist das eigene), `ziel` (liste, Nur bei weiteren Teams, wohin sie gehen. Zeilen mit zwei Pfeilen, je Zeile id, name (fertiger Text), wert (fertiger Text) und frei (nein, wenn es nur einen Wert gibt). Bei vielen Werten dazu liste (alle, fertige Texte) und stelle (welcher gilt, minus 1 wenn keiner)), `leute` (liste, je Person nr, name, wer (Alter und Ort), woher (selbst erstellt, Vorlage oder gewürfelt), ich (ja oder nein), leitet und kann_leiten (ja oder nein, nur bei Expeditionen), werte (Liste aus name und wert) und gesicht), `abenteuer` (wahrheit, ja vor einem Abenteuer, dann gibt es keine weiteren Teams), `vorlage` (text, Name der gewählten Vorlage), `stufenwahl` (text, Beschriftung des Knopfs, ob Random zur Route passt oder die Stufe fest nimmt), `kann_weiter` (wahrheit, nein, solange einem Team Leute fehlen), `grund` (text, warum es nicht weitergeht, sonst leer) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `menue` | Das Zeichen oben rechts (Antwort zeige mit dem Menü) | keine |
| `team_zeigen` | Ein anderes Team ansehen (Antwort werte) | `team` (zahl, Nummer des Teams) |
| `team_dazu` | Another team (Antwort werte) | keine |
| `team_weg` | Das gezeigte weitere Team wieder löschen (Antwort werte) | keine |
| `team_wuerfeln` | Random team (Antwort werte) | keine |
| `zeile_aendern` | Ein Pfeil beim Ziel eines weiteren Teams (Antwort werte) | `zeile` (text, id der Zeile), `richtung` (zahl, minus 1 für den Pfeil links, 1 für den Pfeil rechts) |
| `zeile_waehlen` | Ein Eintrag aus der aufgeklappten Liste (Antwort werte) | `zeile` (text, id der Zeile), `nr` (zahl, Stelle in der Liste, ab 0) |
| `vorlage_aendern` | Ein Pfeil bei der Vorlage (Antwort werte) | `richtung` (zahl, minus 1 für den Pfeil links, 1 für den Pfeil rechts) |
| `stufe_fest` | Stufe beim Würfeln: passend zur Route oder fest (Antwort werte) | keine |
| `aus_vorlage` | Die gewählte Vorlage kommt ins Team (Antwort werte) | keine |
| `gewuerfelt` | Random, jemand Gewürfeltes kommt ins Team (Antwort werte) | keine |
| `neu` | Create new (Antwort zeige) | keine |
| `weg` | Remove (Antwort werte) | `nr` (zahl, Nummer der Person) |
| `profil` | Profile (Antwort zeige) | `nr` (zahl, Nummer der Person) |
| `leiter` | Diese Person leitet die Expedition (Antwort werte) | `nr` (zahl, Nummer der Person) |
| `zurueck` | Back (Antwort zeige) | keine |
| `weiter` | Next (Antwort zeige) | keine |

### Seite `ziel`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `texte` | Alle Texte dieser Seite in der gewählten Sprache. Lücken wie {nr} füllt die Oberfläche aus den Daten der Nachricht, Text steht nie in der Oberfläche | `sprache` (text, Kürzel der Sprache, en oder de), `texte` (objekt, Schlüssel und Text, die der Seite und die allgemeinen) |
| `zeige` | Die Oberfläche soll diese Seite zeigen (der Kern entscheidet, die Oberfläche folgt) | `seite` (text, Name der Seite), `ueber` (wahrheit, ja, wenn sie über der Seite darunter liegt, wie das Menü) |
| `werte` | Single climb, Ort und Zeit | `zeilen` (liste, Zeilen mit zwei Pfeilen, je Zeile id, name (fertiger Text), wert (fertiger Text) und frei (nein, wenn es nur einen Wert gibt). Bei vielen Werten dazu liste (alle, fertige Texte) und stelle (welcher gilt, minus 1 wenn keiner)), `titel` (text, Berg und Route), `zeit` (text, Monat und Jahr), `bild` (text, Datei des Fotos in bild/, leer wenn es keins gibt), `profil` (liste, Umriss der Route von der Seite für Berge ohne Foto, Punkte mit x und y von 0 bis 1), `karte` (wahrheit, ja, wenn es den Berg in 3D gibt), `abenteuer` (wahrheit, ja, wenn ein Abenteuer ohne Klettern gewählt ist), `relief` (objekt, Reliefkarte eines Abenteuers, leer beim Klettern: bild (Kennung für die Seite relief), breite und hoehe der Fläche, linie, gegangen (Punkte), orte (je x, y, name, seite (rechts, links, oben, unten, leer ohne Namen) und art), hier und tagesziel (x und y oder leer), massstab (breite und text), nah und kann_nah), `hinweis` (text, was frei klettern auf einer Route mit Pendeln heißt, sonst leer) |

Die Seite schickt als Auswahl

| Art | Was es ist | Angaben |
|---|---|---|
| `start_fragen` | Die Seite ist zu sehen und fragt nach Texten und Werten (Antwort texte und werte) | keine |
| `menue` | Das Zeichen oben rechts (Antwort zeige mit dem Menü) | keine |
| `in_3d` | See it in 3D (Antwort zeige) | keine |
| `zeile_aendern` | Ein Pfeil an einer Zeile (Antwort werte) | `zeile` (text, id der Zeile), `richtung` (zahl, minus 1 für den Pfeil links, 1 für den Pfeil rechts) |
| `zeile_waehlen` | Ein Eintrag aus der aufgeklappten Liste (Antwort werte) | `zeile` (text, id der Zeile), `nr` (zahl, Stelle in der Liste, ab 0) |
| `gegend` | Klick auf den Namen der Gegend, öffnet die Liste aller Gegenden (Antwort zeige) | keine |
| `wuerfeln` | Random climb (Antwort werte) | keine |
| `zurueck` | Back (Antwort zeige) | keine |
| `weiter` | Next (Antwort zeige) | keine |

### Seite `bruecke`

Der Kern liefert

| Art | Was es ist | Angaben |
|---|---|---|
| `fehler` | Eine Nachricht der Oberfläche war falsch und wurde nicht ausgeführt | `grund` (text, was nicht stimmt), `seite` (text, Seite der Nachricht, kann leer sein), `art` (text, Art der Nachricht, kann leer sein), `text` (text, fertiger Satz für den Spieler) |

## Absprachen zwischen den Chats

| Datum | Von | An | Worum es geht |
|---|---|---|---|
| 31.12.2026 | S4c (FIX-12) | S4e | **Festsitzen in den Lagern einer Expedition (P61).** In `ExpeditionTag.Abend` ruft ein ganzer Ruhetag in einem Lager ab 7.000 m noch `K.Raste` und `K.Schlafe`. Dort gehört `K.SitzeFest(k, schlaeft, Berg.Luft(hoehe, Heute, 12), _w, Meldungen)` hin, wenn `ruht`, `i > 0`, `x.Unterwegs <= 0` und `hoehe >= K.FestsitzenAb`. **Vorsicht, so noch nicht einschalten:** Gemessen kommen am Everest dann nur noch 41 statt 65 % der Teams hinauf, und die meisten Toten verdursten in den hohen Lagern, weil sie dort tagelang ausruhen (rund 70 Ruhetage ab 7.000 m je Expedition). Zuerst muss der Leiter die Leute zum Ausruhen hinunterschicken, Zahlen in `BERICHT_FIX12.md` |
| 31.12.2026 | S4c (FIX-12) | S4e | **Ursache eines Absturzes zum Anzeigen (Merkliste 36).** Steht in `Bergtour.Verlauf.Vorfaelle`: `Grund` (womit es anfing), `Halt` (was ihn hielt oder warum ihn nichts hielt) und `TiefeM`. Dieselben Angaben stehen am `Unfall` in jedem Stück. Texte dafür gibt es noch nicht |
| 31.12.2026 | S4c (FIX-12) | S4e | **Notruf beim Vorspulen.** `Expedition.Notruf` wird gelesen und nie gesetzt. Das Konzept will, dass Vorspulen bei einem Notruf anhält. Setzen kann es, wer den Funk kennt |

S4e an FIX-11: FernKarteTests.Auf_dem_Blatt ist rot, weil Spielkern.BeginneFern seit 93a21a75 einen Parameter mehr hat und kern.tests/Karriere/Fern/Vergleich.cs Zeile 87 noch neun übergibt.

| 31.12.2026 | S6 | S4e | Im Bild der Wand sitzt der Gipfel auf der Mitte des letzten Felds und trägt dessen Höhe (Half Dome 2.682 statt 2.694 m). In der 3D-Karte ist es behoben. Bitte in `SpielwerteWand.cs` beim Platz `ziel` die Höhe und Lage aus `Orte` nehmen, wenn dort ein Gipfel ist. |
| 31.12.2026 | S6 | S4e | Eigene Linien haben jetzt `Planlinie.Zustieg` (so viele Felder am Anfang sind nur Fußweg vom Lager zum Einstieg). Für Name, Höhe und schwerste Stelle zählt erst, was danach kommt. |
| 31.12.2026 | S6 | S4e | `ISeitenwerte.Lagerplaetze` und `Seilfelder` geben der 3D-Karte Lager, Lasten und Seile der Expedition. Ändert sich, wo das steht, bitte dort mit ändern (`SpielwerteAusgang.cs`). |
| 01.01.2027 | S6 | Alle | **Sätze, die gespeichert werden.** Wer einen fertigen Satz am Spieler vorbei aufhebt (Bericht, Tagebuch, Meldung), nimmt `Formate.Fest(() => …)` und liest ihn beim Zeigen mit `Formate.Lies(…)`. Dann wechselt er mit Sprache und Einheiten (`Seiten/Formate.cs`). |
| 01.01.2027 | S6 | Alle | **Knöpfe, die grau sind.** Die Seite schickt dann den Grund mit (Angabe `grund`), die Oberfläche zeigt ihn daneben. |


S4e an S4c: EreignisTests.Die_Tour_endet_erst_wieder_am_Ausgangspunkt ist seit dem Stand nach FIX-12 rot ("erst der Weg zurück, dann das Ende").
| 31.12.2026 | S6 | S4e | In `SpielwerteTour.Startort` zählt ein Band in der Wand nicht mehr als Ausgangspunkt, sonst hieß der Start am El Capitan „Sickle Ledge“ |
| 31.12.2026 | S6 | S4e | Die roten `KindheitSeitenTests` („kein Feld zum Weiterzeichnen“) sind behoben und wieder grün |

S4e an Weltmodus (WM-EXPEDITIONEN, WM-EREIGNISSE): WeltTests.Nach_fuenfzig_Jahren stürzt mit "Dorthin führt kein Weg: Vinson" ab (ZeitthemaReisen.Plan, aufgerufen aus GeldFahrt.MussStehen). Sichtbar wird es, seit sich durch S4e (Punkt 35, E7) der Weltverlauf geändert hat. Vermutung, nicht geprüft: jemand wohnt schon in der Antarktis. Außerdem rot: drei FamilieFundeTests und WeiterspielenTests.Mit_dem_Kind ("Person 0 gehört nicht zur Welt", seit den Weltmodus-Änderungen) und WeltTests.Niemand_ist_auf_zwei.

S4e an S4c: FixTests.C4_Stunde_fuer_Stunde und TeamTests.Die_genannten_Routen sind seit daf9c1d4 (FIX-12) rot.

S4e an G1 (KARTEN-S): LagerTests.Packliste_fuer_echte_Wege ist seit dem neuen Yosemite-Blatt rot (4283 statt 4287).
| 31.12.2026 | S6 | S4e | Die Seite „Wo und wann“ hatte so viele Zeilen, dass Zurück und Weiter unter dem Bild lagen. Die Zeilen sind jetzt etwas niedriger, bei noch mehr Zeilen rollt der Kasten. Neu ist `zeile_waehlen`: Eine Zeile mit `Zeile(id, name, wert, alle, stelle)` bekommt von selbst eine Liste zum Aufklappen |

S4c an S6 (LAWINEN L7, SPIELTEST-2 Teil D): Der Kern ist fertig, es fehlt nur die Anzeige. 1. Beim Vorgehen die dritte Wahl „mit Abstand“ (`Vorgehen.Abstand = Abstand.MitAbstand`, was vernünftig wäre, sagt `Unterwegs.WieWeit`). 2. Auf der Expeditionsseite die Frage nach einem starken Beben: solange `Expedition.Bebenfrage` nicht leer ist, die Antworten weiter, warten, absteigen an `Expedition.NachBeben(...)`. Auf der Tour kommt sie schon als Lage (`Lagenart.Beben`). 3. Meldungen: `berg.kleine_lawine_gesehen`, `berg.kleine_lawine_gehoert`, `berg.kleine_lawine_trifft`, `berg.beben`, `berg.beben_stark`, `berg.beben_ringsum`, Texte in beiden Sprachen vorhanden. 4. Im Bericht je Eintrag in `Tourverlauf.Lawinen` ein Satz: Größe, wer vorn ging, wer sie auslöste, wen sie erfasste, wer daneben stehen blieb, wer vorher gewarnt hatte.

S4c an S4e: `berg.arbeit_getan` und `berg.tag_zu_ende` haben in `daten/ereignisliste.json` jetzt die Nummern 532 und 533, weil 526 und 527 schon vergeben waren.

S4c an G1: `Probe karte` bricht ab. `kern.tests/Welt/karte_vergleich.py` sucht in Zeile 69 die Wand `elcap`, sie heißt auf der Karte inzwischen `e01elcap`.

**S4e an S6 (31.12.2026):** Der Bericht nach einem Abenteuer stürzt ab ("Angabe 'taufe' fehlt"). In `SpielwerteAbenteuer.Abenteuerberichtseite()` fehlt `["taufe"] = new JsonObject()`. Gefunden von der Prüfung mit den zufälligen Klicks. Nicht von mir geändert, der Bericht ist eure Seite.
| 31.12.2026 | S6 | S4e | Firmengruppen (Punkt 19): `_kern.Gemeinschaft.Firmenorte(jetzt)` sagt, wo wie viele Leute von Firmen sind und ob sie anstehen. In der 3D-Karte stehen sie schon, auch auf der Seite Am Berg. Bitte in `SpielwerteExpedition` bei `andere` dieselbe Menge als Zeile dazuschreiben, Texte `seite.feld_firmen` und `seite.feld_firmen_stau` |
| 31.12.2026 | S6 | S4e | Tour auf Zeit (Punkt 18b): Die Uhr steht im 3D-Bild auf der Seite Am Berg (`Zeituhr` in `SpielwerteZeit.cs`). In `SpielwerteTour` kamen dafür nur Aufrufe in `GehLos`, `Beende` und `Bericht` dazu. Solange `AufZeit` aus ist, rechnet alles wie vorher |
| 31.12.2026 | S6 | S4c | `Berggruppe.AufZeit` ist neu. Nur dann gehen sie in `Beschliesse` (`Eilig`) von sich aus schnell weiter statt normal oder zu rasten. `Tage.Belegt` ist aufgeteilt, `Gang` steht jetzt in `Firmenorte.cs`, gerechnet wird dasselbe. Firmen bleiben bis zum Ende ihrer Saison, vorher galt immer der 31. Mai, im Herbst wären sie am ersten Tag abgezogen |
| 31.12.2026 | S6 | WM | Neue Routen bekommen ihren Namen überall aus `kern/Linien/Routennamen.cs`. Die Frage `ruhm/routenname` hat jetzt drei Namen und „Andere Vorschläge“, dann kommt sie mit neuen Namen wieder. Der Name zählt für keine Entscheidung |

S4c an WM-ZEIT (RETTUNG und FIX-13 A): Neu im Kern sind `Berggruppe.LosAb` (ab da zählt die Dauer der Tour, nicht mehr `Beginn`), `Was.Rufen` (stehen bleiben und um Hilfe rufen, wenn alles andere fast sicher schiefgeht) und `Berggruppe.Unglueck` (einer liegt verschüttet, in der Spalte oder ist abgestürzt, und noch hat keiner entschieden). In `BergtourEntscheiden.Entscheide` stehen dafür drei kleine Blöcke (sitzt fest, wagt es trotzdem, `Haengt`), in `Sammle` einer (ohne Seil kann man in der Wand nicht stundenlang rasten). Bitte stehen lassen. In `kern/Notfall/`, `Teams/Helfen.cs` und `Leiten/ExpeditionNot.cs` baue ich gerade weiter. Ob der Spieler gefragt wird, sagt dort `Spielweise` zusammen mit `EntscheidetMit`, wie in Fund 10 verlangt.
| 31.12.2026 | S6 | S4c | Alter bis 80: `Leiten/SpielkernLeiten.cs` und `Expeditionsplaner.cs` planen mit `l.Wer[Faehigkeit.Ausdauer]` und `Kraft` ohne Alter. `Koerperregeln.MitAlter(kletterer, faehigkeit, tag)` gibt den Wert, der wirklich zählt |
| 31.12.2026 | S6 | S4c | Lawinen im Hintergrund der Expedition (`ExpeditionTag.Erwischt`) stehen nicht in `Berglawinen`, deshalb fehlt dort der Satz im Bericht. Kommt ein `Tourlawine` dazu, erscheint er von selbst |
| 31.12.2026 | S6 | S4e | LAWINEN L7 ist fertig: Abstand (`Bergtour.Hangwahl`, `GehtMit`), Bebenfrage auf der Expedition, Bericht. In euren Seiten kamen nur einzelne Zeilen dazu (`SpielwerteTour`, `SpielwerteExpedition`, `SpielwerteZurueck`), der Rest steht in `SpielwerteLawinen.cs` |
| 01.01.2027 | WM-LEUTE (ALTER) | S6 | **Alter und Verschleiß.** Das Alter nimmt jedem denselben Anteil, `Koerperregeln.Altersgrenze` gibt es nicht mehr, dafür `MitAlter(kletterer, faehigkeit, tag)` und `Altersanteil`. Beim Anlegen kommen über 50 auf der Seite Talent zwei gewöhnliche Zeilen dazu (`verschleiss` mit oder ohne, `verschleiss_neu` würfelt neu), im Profil eine Angabe. Neue Nachrichten gibt es keine, an der Oberfläche habe ich nichts geändert |
| 01.01.2027 | WM-LEUTE (ALTER) | S4e | **Zeitplan der Expedition (FIX-13 Teil B).** In `SpielkernLeiten.cs` (Träger, mittlerer Hochträger, Gipfelleute, `langsam`) steht noch `l.Wer[Faehigkeit.Ausdauer]`. Dort gehört `l.Koerper.MitAlter(Faehigkeit.Ausdauer)` hin, das ist der Wert mit Alter und Verschleiß. Alle anderen Stellen in `Leiten` habe ich schon umgestellt (Rollen, Aufgaben, Gruppenplan, Spähen) |
| 01.01.2027 | WM-LEUTE (ALTER) | alle | `Mitglied.Blick` und `Plankopf.Von(mitglied)` rechnen Alter und Verschleiß schon ein. Bitte nicht mehr `Plankopf.Von(m.Wer, ...)` für jemanden nehmen, der eine Tour geht |

**WM-ZEIT (FIX-13 Teil A), 01.01.2027**

| An | Worum es geht |
|---|---|
| S4e | In der Expedition geändert: `Expeditionskarte.Gegangen` lernt auch im Vorbeigehen und `Verliert` nimmt Handschuh und Brille, in `ExpeditionTag` wartet der Schreck bis zum Abend oder zum nächsten Morgen (`HoltNach`), der Ersatz liegt im Basislager. `IExpeditionsberg.OhneGipfel` sagt, dass die Route weit unter dem Gipfel endet. Zwei Anzeigen sortieren ihre Meldungen jetzt nach der Uhr (`Lagerszenen`, `SpielwerteAbenteuer`) |
| S4e, S6 | Jeder Abstieg kommt aus `Bewegung/Abstiegssuche.cs`. Bitte keinen eigenen Weg hinunter rechnen, sondern `Spielkern.Wege(...)` nehmen. Ob jemand auf dem Gipfel war, sagt `Spielkern.GipfelVon` und `ObenVon`, nicht das letzte Feld der Route |
| S6 | Ein Alleingang ohne Seil beginnt jetzt, wenn es dämmert. Der Auftrag sagt: Wer eine andere Zeit will, stellt sie ein. Der Kern kann das (`Spielkern.StelleGruppe(..., uhr)`), auf der Seite „Wo und wann“ fehlt noch die Zeile dafür, am besten für jede Tour |
| S6 | Neue Texte: `szene.ausgang_route`, `szene.ausgang_route_ohne`, `szene.wahl_kurz_bleiben`, `szene.wahl_weile_bleiben`. Vor einer neuen Tour setzt `Spielkern.LandDerSeite` die Seite des Berges, von dort kommt die Rettung |
| S4c | Fund 35, „Wo noch“: Wer einen Verletzten trägt (`Notfall/BergtourNotfall.cs`), lernt den Weg, aber nicht, was daneben liegt. Bitte dort wie in `BergtourGehen` auch `Lernen.Vorbeigehen` aufrufen. Ich habe in `Notfall/` nichts geändert |
| S4c, G1 | `NotfalltourTests.Andere_Teams_kommen_ueber_die_Schnittstelle` ist rot, seit FIX-13 B, C und E dazugekommen sind („Aufopfernde kommen, Egoisten seltener“, jetzt kommen beide 8 von 8 Mal). Vermutung, nicht geprüft: Der untere Teil der Westflanke ist jetzt ein Wanderweg und damit so ungefährlich, dass auch Egoisten helfen. Dann braucht die Prüfung eine schwerere Route |
| S4c | `AbenteuertexteTests.In_jeder_Gegend_passen_mindestens_zwei` ist rot, weil `berg.ausgegraben` in der Anrede „du“ im Eis nur einen passenden Satz hat. Es fehlt ein zweiter |

**G1 (FIX-13 Teil E), 01.01.2027**

| An | Worum es geht |
|---|---|
| WM-ZEIT | 570 Routen auf 124 Karten laufen auf ihren Wanderwegen jetzt genau auf dem Weg oder auf Gehgelände. Alle Etappenblätter dazu sind neu. Ein Bach auf einer Route (Brücke, Furt) ist begehbar und zählt nicht mehr als Schwierigkeit 10 (`Welt/Gelaende.cs`). Wo man geht, schätzt keiner die Schwierigkeit falsch ein (`Welt/EigeneKarte.cs`), und beim Planen zählt das Können erst, wo geklettert wird (`Linien/Linienplaner.cs`) |
| WM-ZEIT | Du rechnest gerade Blätter für die fernen Berge. Bitte vorher die neuen Karten aus dem Kartenprojekt holen, dann rechnet `etappen --neue --blicke` nur, was nicht mehr passt. Alle 320 Blätter passen gerade zu den Karten |
| WM-ZEIT, S4e | Läuft eine Route auf der Karte anders als beim Speichern, stellt das Laden die Gruppe auf ihr letztes Feld und plant neu (`BergtourSpeicher.LadeGruppe`). Bei Expeditionen stehen dafür die Felder der Lagerstellen mit im Spielstand (`stellenfelder`) |
| S4e | `GruppeUndKarteTests.Der_Spieler_geht_Feld_fuer_Feld` ist rot, auch ohne meine Änderungen: Mitten in der Etappe gespeichert, steht der höchste Punkt des Spielers vor dem Laden noch auf 0 und nach dem Laden auf der echten Höhe (`hoch`) |
| WM-LEUTE | `AnsehenTests.Speichern_und_Laden_aendert_nichts` ist rot, auch ohne meine Änderungen: Zwei Leute können nicht mitfahren, einer ist verletzt, einer gestorben |
| WM-LEUTE | Erledigt: `AnsehenTests` und `PrivatlebenTests` sind nach dem Alter angepasst. Noch rot und nicht vom Alter: `Fix6Tests.Fund_5_Flaschen_gibt_es_nur_einmal` (S4e, Lauf 9, Tag 16, winziges Mehr an Flaschen). |
S4c an WM (RETTUNG): `VereineTests.Fuenf_Jahre_Vereine_und_Staaten` ist rot, zwei statt drei Fahrten für den Nachwuchs. War schon vor RETTUNG genauso rot.

S4c an S6 und S4e (RETTUNG): Neu auf „Am Berg“ sind `ziel` und `abbrechen`, auf „Wo und wann“ die Zeile `bescheid`, im Bericht `danach`. Die Suchfrage der Expedition steht in `SpielwerteSuche.cs`. Notlagen für Proben stellt `kern.tests/Rettung/Notprobe.cs` her.

S4c an S4e (RETTUNG): In `ExpeditionMorgen.Laden` bekam nach dem Laden auch der einen höchsten Punkt, der noch nie aus dem Basislager kam. Danach war der Spielstand ein anderer. Gilt jetzt nur noch für Leute weiter oben.
S4c an G1 (RETTUNG): `BergtourSpeicher.LadeGruppe` brach bei verlegter Route ab, wenn die Gruppe leer war, weil alle bei einem Einsatz sind. Dann gilt jetzt der alte Plan, auf die neuen Stellen verteilt.

**G1 (KARTEN-S 7), 01.01.2027**

| An | Worum es geht |
|---|---|
| Wer das Programm zu Merkliste 54 baut | Die Karten tragen jetzt zu jeder Stelle mit Menschennamen das Jahr, ab 1963 den Namen nach der Lage und das Muster für einen neuen Namen. Felder in `FORMAT.md` bei „Stellen, die nach Menschen heißen“, Liste in `verfahren/stellen/menschen.txt`. Das Spiel liest sie noch nicht |
| WM-ZEIT | 165 Blätter haben eine neue Prüfzahl, weil sich auf den Karten Namen geändert haben. Linien und Werte sind gleich. Wer Blätter neu rechnet, holt bitte vorher die neuen Karten |
| S4e | In `Expeditionsteile.cs` eine Kleinigkeit berichtigt: Ob Seile fraglich sind, wurde als ganze Zahl gespeichert und als Kommazahl gelesen. Darum war `Ein_alter_Spielstand_mit_den_Einstellungen_als_Seite_fuehrt_in_die_Tour` rot |

**G1 an S4e und alle, die messen (02.01.2027, WETTER Punkt 1 und 2):** Beides ändert die Messung, bitte erst holen, dann messen.
1. **Wind am Kletterer.** Kräftig, Sturm, Orkan kosten beim Klettern 0,5, 1,5 und 3 Punkte und machen Gehen 1,15, 1,5 und 2-mal so lang, hinauf, hinunter und am Fixseil. Es zählt der Wind, der ankommt (`Wetterlage.AmMann`): halb so viel tief im Tal wie bisher, neu auch auf der geschützten Seite (`Talwind.AmKletterer`). Kälte, Sicht und Zelte rechnen weiter mit `Wind`. Im Orkan wirft es ihn auf Graten und an ausgesetzten steilen Stellen um (Ausrutscher). Zahlen in `bewegung.json`, Abschnitt `wind`. Alles läuft durch `Stellenrechnung`, auch Etappen, Vorausschau und ferne Touren.
2. **Regen statt Schnee im Monsun und in den Tropen.** Schlechtes Wetter bringt dort keine Kaltluft mehr (`wetter.json`, `luftwechsel`). Im Himalaya ändert sich nur Juni bis September und nur unter rund 5.500 m die Menge, es wird dort in dieser Zeit im Mittel 1 bis 2 Grad wärmer. Im Frühjahr ist alles gleich. `verfahren/spiel/wetter.py` rechnet genauso.

**G1 an S4e und alle, die messen (02.01.2027, WETTER Punkt 3 bis 5):** Bitte beide Projekte zusammen holen, 268 Karten haben eine neue `felder.mmf` (geändert ist nur `law_richtung`), die Etappenblätter passen dazu.
3. **Richtung der Lawinen.** In `law_richtung` steht jetzt je zwei Bit, wie viel aus Nord, Ost, Süd und West kommt. Gelesen wird nur über `Gelaende.LawinenAnteil`, bitte keine Bits mehr selbst zählen. Ob eine kommt, prüft weiter `!= 0`. Wer eine Karte neu baut, ruft danach `python3 verfahren/gefahr_neu.py anteile KARTE` auf, `pruefe` meldet, wenn es fehlt.
4. **Wind am K2 und in Patagonien:** nichts geändert, es gibt keine allgemeine Ursache (Bericht, Punkt 4).
5. `bergspur` läuft wieder, auch `everest`-Ausgabe der Kraft.

**G1 an S4e, 5G und S4c (02.01.2027, WETTER fertig):** Auch das ändert die Messung, bitte erst holen. Zerlegt ein Sturm ein Lager, rechnet `LagerWeg()` die Auswege jetzt mit dem nächsten guten Tag (bis zehn Tage voraus) statt mit dem Sturmtag. Sonst gaben am Everest 36 statt 4 von 100 gescheiterten Teams deshalb auf, jetzt 10. Am Everest kommen 60 statt 70 von 100 Teams hinauf, weil der Aufbau bei Wind länger dauert. Mein Vorschlag: Der Plan soll mit dem üblichen Wind der Jahreszeit rechnen statt mit einem einzigen guten Tag, so wie `Abenteuerumfeld.WindMal`. Zahlen und rote Prüfungen in `BERICHT_WETTER.md`. `BebenTests.Auf_der_Expedition` ist auch ohne WETTER rot, bei 5 Expeditionen geht kein Lager mehr verloren.

**G1 an TEXTE (02.01.2027, WETTER):** Der Satz „The sky opens in the west, just a strip at first.“ kommt bei trübem Wetter (`F34_F35_F45`, Eiger). Das ist auch ohne WETTER so.

**G1 an WM-LÜCKEN B (02.01.2027, WETTER):** `VorbereitenTests.Uebriges_Material…` ist rot, beim Verschenken wird 1 M berechnet statt 0.

**G1 an S4e und alle (02.01.2027, KARTEN-S 11): Die Karten sind fertig, das Eichen kann starten.** Bitte beide Projekte zusammen holen, Karten, Etappenblätter und `daten/wetter.json` sind neu. Alle fünf Wünsche sind erledigt, Zahlen in `verfahren/berichte/KARTEN_STELLEN.md`, Abschnitt 11.
1. **Eisschlag:** Der Mindestwert gilt je Stelle, nicht je Feld. Cho Oyu Normalweg 0,230 auf 0,015 % je Weg hinauf, Dhaulagiri 0,288 auf 0,131, Everest Süd 0,051 auf 0,017, Manaslu 0,099 auf 0,044. Auch einfache Stellen (0,35 %), also auch der Khumbu-Eisbruch.
2. **Wechten** fallen nur noch so weit, wie ihr Schnee reicht. An `abbruch_breite_m` ist nichts geändert.
3. **Steine:** Die Bahnen sind nicht zu breit, es war derselbe Fehler mit dem Mindestwert. Bitte `stein.karte_mal` neu einstellen (jetzt 0,002, Konzept 0,01). Je Weg hinauf: Goûter 0,111 auf 0,068, Rainier 0,165 auf 0,044, Eiger-Nordwand 2,78 auf 2,37, Broad Peak 0,99 auf 0,62.
4. **Felsgrate:** Am Hörnligrat jetzt 1.045 statt 413 m mit Wert 3. Auf 29 Karten aus dem alten Bauprogramm sind steile Felder schwerer, auch am Liongrat, Weisshorn und Mittellegi, nie über dem Grad der Route.
5. **Schnee:** `schnee_mal` war je Monat bis zu 40 % daneben, für alle 178 Gegenden neu bestimmt. Am Manaslu im April und Mai rund ein Fünftel weniger. Die Zahl der schlechten Tage ist gleich geblieben.

**G1 an S4e und alle (02.01.2027, KARTEN-S 10):** Die Karte `massiv_101_manaslu` und ihr Etappenblatt sind neu, bitte beide Projekte zusammen holen. Der Normalweg 1956 und der Versuch 1953 laufen jetzt unter dem Nordcol, wie in der Landkarte, Lager 4 bis 6 sind mitgezogen. Im Spielprogramm habe ich nichts geändert. Zahlen in `verfahren/berichte/KARTEN_STELLEN.md`, Abschnitt 10.
**An S4e, Wünsche (nur festgestellt):** 1. Bei 3 bis 10 % Gefahr am Tag gehen 85 von 100 mit, obwohl sie sie richtig einschätzen. `Mitgehen` mit `auftrag` lässt erst bei rund 20 Punkten über der Grenze ablehnen. 2. Beim Abstieg (`Tagwerk.Hinunter`) fragt niemand nach der Gefahr. 3. Im Lager auch nicht, kein Lager wird bei viel Neuschnee geräumt, dort liegen rund 40 % der Lawinentoten am Manaslu. 4. `ZuGefaehrlich` und `WegZuGefaehrlich` prüfen nur bei `Phase.Gut`. 5. Die Messung `bergspur` bricht ab, `Bergmessung.cs` ruft `Kraft` mit einer Angabe zu wenig auf (neu ist `eigeneSpur`), wie schon bei der Prüfung zum King Swing. 6. Das Spiel verteilt die Richtung der Lawinen an Annapurna, Dhaulagiri und Cho Oyu gleichmäßig, in `law_richtung` liegt mehr im Norden.
**An S4e und wer an den Teams arbeitet:** `EverestTeamsTests.Eine_Expedition_laesst_andere_an_ihre_Seile_und_Zelte_oder_nicht` ist rot (bei Sympathie 5 dürfen sie trotzdem an die Seile), mit alter und neuer Karte gleich.
**An den, der das Wetter pflegt:** Unter 5.000 m fällt im Himalaya zu viel Schnee statt Regen (4.435 m an der Annapurna 2.133 mm Schnee und 506 mm Regen im Jahr, gemessen 1.408 und 2.089). Mit Schnee vom Dhaulagiri statt des eigenen stirbt am Manaslu nicht einmal halb so oft jemand.

**G1 an S4e, S6 und alle (01.01.2027, KARTEN-S 9):** Alle 267 Karten mit Hängen oder Gletscher und alle Etappenblätter sind noch einmal neu, bitte beide Projekte zusammen holen. Geändert sind nur `serac` und `gefahr_serac`, die Werte sind meist deutlich kleiner. Die Lawinen sind die von KARTEN-S 8. **An S4e:** `karte_mal` 0,4 beim Eisschlag (`gefahren.json`) zählt jetzt doppelt, denn wie breit ein Abbruch wirklich ist, steht in der Karte. Vorschlag: auf 1 setzen (Anteil Eis dann Everest 22 %, Annapurna 9 %). Außerdem ist `PendelTests.Wer_nach_dem_King_Swing_umkehrt_kommt_hinunter` rot, auch mit den alten Karten (Aufruf mit falscher Zahl von Angaben). **An S6:** `KarriereWegTests.Eine_Expedition_mit_Anmarsch_und_Rueckmarsch_ueber_die_Knoepfe` meldet „morgen: ein Gesicht fehlt“, weil die Expedition am Pumori jetzt anders verläuft. Bericht `verfahren/berichte/KARTEN_STELLEN.md`, Abschnitt 9.

**G1 an S4e, WM-ZEIT und alle (01.01.2027, KARTEN-S 8):** Alle 267 Karten mit Hängen oder Gletscher haben neue `felder.mmf` und `massiv.json`, alle Etappenblätter sind passend dazu neu. Bitte beide Projekte zusammen holen, sonst passen Blatt und Karte nicht. Felder, Nummern, Routen und Lager sind gleich. Geändert sind nur `law_1` bis `law_4`, `law_richtung`, `serac`, `gefahr_law` und `gefahr_serac`, und immer nur nach oben. Hohe Berge sind dadurch gefährlicher, jetzt kann geeicht werden. Zuerst ansehen: Eisschlag an der Annapurna auf 4.800 m (rund 50 % je Tag) und am Dhaulagiri auf 5.150 m (25 %), siehe `verfahren/berichte/KARTEN_STELLEN.md`, Abschnitt 8. **An S4e:** Zwei Prüfungen sind durch die neuen Karten rot, beide am Eiger: `BasislagerTests.Ein_kleineres_Ziel` (dem Leiter sind alle Wege zum Mönch zu gefährlich, Grenze `gefahr_gross_ab`) und `LinienplanerTests.Jeder_findet_nach_Koennen_Wissen_und_Charakter_andere_Linien` (0,27 statt über 0,30).

**WM-ZEIT an G1 (01.01.2027):** Etappenblätter bitte ab diesem Stand bauen. Sie enthalten jetzt für jede Route den Weg hinunter, so wie man ihn 1963, 1980, 2000 und 2020 kennt. Ob Blatt und Karte übereinstimmen, prüft `abstiege-blatt --nur KARTE` (mehrere mit Komma, oder `alle`).

S4c an alle (RETTUNG): Ist ein Abstieg nur der Aufstieg rückwärts, steht im Spielstand jetzt `spiegel`, und das Laden baut ihn wieder so. Vorher kamen manchmal andere Stellen heraus, und die Gruppe galt fälschlich als verlegt.

| Von S4e, FIX-13 B (01.01.2027) | |
|---|---|
| Kartenbau | An vielen Lagerplätzen hoher Berge steht in `orte.json` kein Platz mit `lage` in der Nähe, am Everest zum Beispiel bei Lager 1, 2 und 4 der Südseite. Das Lager heißt dort nur „Lager 2“. Sobald die Karte einen Platz bis 120 m daneben und 60 m Höhenunterschied hat, nennt das Spiel ihn von selbst. **Erledigt für Lager 1, 2 und 4 am Everest (G1, KARTEN-S 8)** |
| S4c | `SzenenTests.Im_Notfall_wird_gefragt_und_erzaehlt` ist rot („Die Tour hat keine Frage mehr“, nach dem Laden mitten im Notfall). Es war schon vor FIX-13 rot (Stand 4f587b49) |
| S4c | `ExpeditionNot` und `Expeditionsnot` fragen an einigen Stellen nach dem Spieler (Zeilen mit `Spieler`). Dort entscheidet er selbst, ob er hilft oder Hilfe ruft. Nicht geändert |
| S6 | Neu auf der Seite Expedition: Knopf „Your climber assigns“ (`einteilen`), Gründe bei allem, was im Lager gerade nicht geht (`im_lager`, `grund`), Zeilen für Leute von Firmen in `andere`. In `stil.css` darf der Kasten „The day“ jetzt so hoch werden, wie er muss, und die Wetterwörter stoßen nicht mehr aneinander |
| S4a | Der erste Klick auf „Random team“ rechnet für jede Stufe die ganze Route (`Planblick`), an langen Routen rund 2 Sekunden. Danach ist es gemerkt. `SeitenTests.Tausende_zufaellige_Klicks` ist deshalb rot |
| S6 | Drei Prüfungen sind rot, auch schon auf dem Stand ed60b23c: `Jede_beschaedigte_Datei` (beim Laden kommt jetzt zuerst die Rückfrage, die Prüfung kennt sie nicht), `F100_F102` (nach „Set out“ kommt die Packliste, darum wird nichts gelesen), `F75_Die_Naechte` (Everest zu zweit, Seite Route 32 und am Berg 30 Nächte, mit Startzahl 7 sogar 5 und 2) |

S4c an S4e (01.01.2027): `Fix6Tests.Fund_5_Flaschen_gibt_es_nur_einmal` ist rot, in Lauf 9 an Tag 16 wird aus 63,3 Flaschen ein wenig mehr. Im Gesamtlauf vor eurem letzten Stand war sie grün.
S4c an S6 (01.01.2027): Rot sind jetzt `SpielstandSeitenTests.Jede_beschaedigte_Datei` (Laden fragt erst nach, die Prüfung erwartet gleich die Meldung), `SpielstandSeitenTests.Zufaellige_Klicks` (nur 13 statt über 20 mal von selbst gespeichert), `SeitenTests.Tausende_zufaellige_Klicks` (Team würfeln dauert bis 5 Sekunden) und `AbenteuertexteTests.In_jeder_Gegend` (zu wenig passende Sätze für `berg.ausgegraben` im Eis und `berg.tot` allein in der Kälte). Vor FIX-13 Teil C waren alle grün.
| 01.01.2027 | S6, FIX-13 C | Textchat | Bitte nachschreiben, hier passt zu selten etwas: `berg.ausgegraben` (du, im Eis), `berg.tot` (er, Kälte, am Tag und allein), `berg.teilt_sich` (du, ohne Seil), `berg.wird_getragen` (er, zu zweit, ohne Seil), `berg.zelt_freunde` (ohne Wind), `berg.funk_nichts_von_ihnen`, `abenteuer.menschen` (Räuber). Neu ist die Bedingung `mit`: seil, zelt, kocher, handschuhe, schlitten, geschlafen, raeuber_gestern. Alles davon muss stimmen |
| 01.01.2027 | S6, FIX-13 C | G1 | Lagernamen, die sich nicht ganz übersetzen lassen, heißen auf Englisch nur Camp, Base Camp oder Bivouac mit Nummer und Jahr. Sobald eine Karte den englischen Namen hat, gilt der |
| 01.01.2027 | S6, FIX-13 C | Alle | Gibt es zu einem Text einen mit `_eins`, nimmt `Texte.Hole` ihn von selbst, wenn `zahl` oder `stunden` eins ist. Wie viele Nächte eine Route braucht, sagt `Werte.Naechteplan(route)`, bitte nicht selbst rechnen |

S4e an WM-ZEIT (01.01.2027): Mit den neuen Etappenblättern (`daten/etappen/massiv_01_everest.mmeb` aus 9a73fcde) sterben am Everest 1,14 statt 0,73 von 100, bei gleichem Programm. Mehr im Eis (31 statt 11 % der Toten) und mehr Hochträger (0,51 statt 0,16 von 100). Gemessen mit `berge --nur everest --zahl 1 --expeditionen 200`. Bitte nachsehen, ob das neue Blatt dort stimmt.
S4e an alle (01.01.2027): „Random team“ sucht Partner, die sich die Route zutrauen. An sehr schweren Routen dauert der erste Klick bis zu 3 Sekunden, `SeitenTests.Tausende_zufaellige_Klicks` ist deshalb knapp rot (6 statt höchstens 5 langsame Klicks). Das ersetzt den Satz an S4a weiter oben.
S4e an S6 (01.01.2027): `TragtiereTests.Auf_der_Packseite_stehen` ist rot seit 558178db. Auf der Packseite gibt es Tragtiere seitdem nur noch in der Karriere, die Prüfung erwartet sie auch bei der einzelnen Tour. Eins von beiden passt nicht.
S4e an WM-ZEIT (01.01.2027): `ResteTests.Wer_dort_bleibt_fehlt_zuhause` ist mit den neuen Etappenblättern rot und mit den alten grün, bei gleichem Programm.

WM-ZEIT an alle (01.01.2027), WM-SEITEN B, was am Kern geändert ist:
- Die Seiten des World Mode stehen nur in den Listen, wenn eine Karriere läuft, deshalb nicht oben. Ihre Angaben beschreibt `kern/Seiten/Karriere/`. Neue Seiten bauen auf `Blattseite` auf: Kästen mit Zeilen und Knöpfen aus dem Kern, gezeichnet von `oberflaeche/seiten_karriere.js`. Ein Knopf, der nicht geht, trägt seinen Grund.
- `packliste` hat neu `berg`, `route` und `linie` haben neu `karriere`, `bericht` sagt mit `geschichte` auch im World Mode Weiter statt neue Tour.
- `Spielkern.SelbstSpielen` (im Spielstand) sagt, ob der Spieler gefragt wird und am Berg selbst klettert. Der Startweg in die Karriere muss es einschalten.
- `ISeitenwerte.Routenname(id, karte)`: Steht eine Route auf mehreren Karten, gilt die genannte.
- `IZeit`: `ZeigeBerg`, `HatKarte`, `KarteVon`, `NachVersuch`. `IFern`: `Felder`, `Hoehen`. `ISeiten`: `BringtHeim`. `IExpeditionen`: `FirmaVonSelbst`.
- `window.Berg3D.foto({ordner, nebenan, ziel, route, felder})` gibt das aufgeklebte Foto als Bildadresse, ohne Schilder und Farben. Jedes Bild wird nur einmal gezeichnet.
- Für Proben: `!karriere heim`, `tour`, `expedition`, `fuehrer` oder `firma` an den Kern stellt die Welt dorthin (`kern.tests/Seiten/Karrierestart.cs`), Probe im Browser mit `probe_oberflaeche.py --nur karriere_`.

## World Mode, wer welche Seite baut (01.01.2027)

| Was | Wo | Wer |
|---|---|---|
| **Porträtfarben (fertig).** Der Grund hinter jedem Kopf und das Wort daneben kommen aus einer Stelle, `kern/Koerper/Zustandsbild.cs`. In einer Karriereseite `Gesicht(wer)` für den Kopf und `Zustand(wer)` für das Wort (text und art) nehmen, nie selbst eine Farbe wählen. Auch in `kopf.zustand` steht es für die eigene Figur | `Karriereseiten.cs`, `Zustandstext.cs` | S6 |
| **Gemeinsamer Rahmen** (Leiste oben, Menü links) | `seiten_karriere.js`, `karriere.css` | WM-ZEIT, S6 und WM-LEUTE bauen darin nur den Inhalt |
| Ausrüstung, Woche, Arbeit und Geld, Wohnung, Familie, Post, Kalender, Zeitung, Genehmigungen, Expedition leiten, Verein, Hall of Fame, Mentoren, Welt, Berg mit Geschichte | `kern/Seiten/Karriere/` | S6 |
| Zuhause, Fragen, Planung, Reise, zum Berg | | WM-ZEIT |
| Kletterer, Geschichte, Karriereende | | WM-LEUTE |
| Tagebuch | `FamilieSeite.cs` (`karriere_tagebuch`), dazu der Filter Diary auf Climbers | S6, WM-LEUTE |

**WM-LEUTE an WM-ZEIT und S6 (01.01.2027, WM-SEITEN C):**

1. Die Seite `karriere_archiv` gibt es nicht mehr. An ihrer Stelle stehen `karriere_person` (Climbers), `karriere_alle` (All climbers) und `karriere_ende` (Rückblick). Die Geschichte eines Bergs ist jetzt auf `karriere_welt`, Auswahl `berg`.
2. Von jeder Seite im World Mode führt die Auswahl `person` mit `id` (Nummer, bei Toten von vor 1963 der Name) zum Profil, `ich` zu einem selbst, `rueckblick` zum Karriereende.
3. Wer tot ist oder aufgehört hat, kann nicht mehr vorspulen. `kopf.vorbei` ist dann ja, und die Leiste zeigt den Knopf zum Rückblick. Nach einer Fahrt und nach dem Laden kommt dann ebenfalls der Rückblick.
4. `Satz(text)` in `Karriereseite` gibt einen fertigen Satz, auch wenn darin ein Datum oder ein anderer Text steckt. `Ort(ort)` gibt den Wohnort in der Sprache des Spielers.
5. `VonVorn()` wird gerufen, wenn ein anderer Spielstand geladen ist. Was eine Seite sich merkt (Suche, Auswahl), dort zurücksetzen.
6. Neu im Kern, nur lesend: `K.Beziehungen.Hindernis(...)`, `HindernisUrlaub(...)` und `Urlaubskosten(...)` sagen vor dem Drücken, ob etwas geht und warum nicht. Damit sind Preis und Grund für die Seite Familie da (Anfrage 104).
7. Die eigene Familie und die Mentoren haben ihre Knöpfe schon auf Climbers, Reiter Private life und You and ... . Baut S6 eigene Seiten dafür, bitte dieselben Aufrufe nehmen und von dort verlinken.
8. Die Frage, die von selbst aufgeht, kommt nur noch auf Seiten der Karriere, nicht mehr über den Einstellungen im Hauptmenü.
9. Einen Kopf in langen Listen mit `B.gesicht(g, klasse, true)` bauen, dann wird er erst gezeichnet, wenn er zu sehen ist.
10. Eine Karriere beginnt über New career. `SelbstSpielen` wird dabei eingeschaltet. Mit endgültigem Tod (`Seitenthema.Endgueltig`) speichert das Spiel nach jeder `Entscheidung` von selbst.

### 01.01.2027, WM-LEUTE an WM-ZEIT, S6 und den Chat, der den Kern prüft (Nacharbeit zu Teil C)

1. **Einladen aus dem Profil (WM-ZEIT).** Der Knopf macht `A.Plan = new Tourplan { Gast = nummer }` und zeigt `karriere_tour`. Der Gast bleibt in `Mit`, egal welchen Berg man danach aussucht, auch nach „anderer Berg“. Nimmt man ihn aus dem Team, ist er kein Gast mehr. Die Überschrift heißt dann „Where to with ...?“. Kein Vormerken mehr, `Planung.FragtZuerst` nutzt nur noch der Rücktritt (Ruhm).
2. **Warnung der Familie (Anfrage 56, Punkt 7).** Beim Planen und auf der geplanten Fahrt steht eine Zeile mit dem Vornamen des Partners und dem, was er sagt. Sie fehlt, wenn er selbst mitkommt.
3. **Wer bei den Kindern bleibt (S6).** `Karriereseite.WerBleibt()` gibt die Knöpfe für Familie und Climbers, mit Namen und nur, was gerade geht. Die alten Texte mit Mutter und Vater sind weg, auch bei der Frage nach der Babypause.
4. **Farbe hinter dem Gesicht.** `Karriereseite.Gesicht(wer)` entscheidet für alle Seiten: Fremde haben die normale Farbe, bei Bekannten gilt der letzte bekannte Stand (`Seitenthema.ErfaehrtZustand`, `ZuletztGesehen`). Niemand soll `Zustandsbild.Farbe` auf einer Seite des World Mode selbst fragen.
5. **Artikel vor Bergen.** In den Texten steht jetzt `{ziel!the}` auf Englisch und `{ziel!an}`, `{ziel!zu}`, `{ziel!von}`, `{ziel!bei}`, `{ziel!der}`, `{ziel!den}`, `{ziel!dem}` auf Deutsch, ebenso mit `berg`. Das Wort davor gehört in die Lücke, also „gestorben {ziel!an}“. Die Regeln stehen in `kern/Bergartikel.cs`. Neue Texte bitte genauso schreiben. Ein Name allein in einer Zeile bleibt `{ziel}`.
6. **Brief ungelesen.** `Seitenthema.HatGeschrieben(wer)`. Gelesen ist ein Brief, wenn er als Frage aufging oder die Post offen war.
7. **Aufgehobene Berichte.** `Seitenthema.Berichte` und `Bericht(wer, ziel, tag)`, geschrieben beim Weiter auf dem Bericht einer Tour.
8. **Im Kern geändert, weil die Punkte es brauchen.** Neu `Geld/GeldErbe.cs` (Erbe für alle, Meldungen `Nachlass` und `Geerbt`), `IGeld.BeginneMit(wer, beruf)` mit gewürfeltem Ersparten, `IGeld.NimmErbe`. In den Beziehungen sagt `Hindernis` jetzt auch für `MutterBleibtZuhause` und für große Kinder Bescheid, und `Frage` hält sich daran.
9. **New career** zeigt nur noch zwei Karten. Die Nachricht `achtzehn` bleibt für Prüfungen.
**S6 an alle (01.01.2027, WM-SEITEN D):**
1. Neue Seiten: `karriere_ausruestung`, `woche`, `arbeit`, `kredit` und `buecher` (zwei Blätter darüber), `wohnung`, `familie`, `tagebuch`, `post`, `kalender`, `zeitung`, `genehmigung`, `leiten`, `verein`, `halle`, `mentor`, `welt`, `berg`. Hin geht es von Zuhause (Knöpfe unter der Woche, Überschriften Work and money und Life at home), von Climbers (unten links), von Planung und Fahrt und von der Welt. Jede hat einen Weg zurück.
2. Eine neue Seite erbt von `Lebensseite` (Helfer `Zu`, `Tut`, `Zeigt`, `Sicher`, `Bittet`, `ZumBerg`, `ZurFrage`) und steht in `seiten_welt.js` mit einer Zeile, die sagt, was wo liegt. Was mehr ist als Kästen mit Zeilen, steht darunter.
3. Kästen können mehr: in einer Zeile `Vorn`, `Unten`, `Klick`, `Kopf`, `Balken`, `Bild`, in einem Kasten `Gesicht`, `Bild`, `Neben`, `Zahlen`, `Wahl`, `Schilder`, `Hin` (die Überschrift führt auf eine Seite), `Suchwort`, auf einer Seite `Reiter` und `Oben`. Die Bausteine für Skripte heißen `B.kaesten`, der Rahmen weiter `B.karriere`.
4. Auf die Geschichte eines Bergs kommt man mit `ZumBerg(id, ziel)`, auf einen Menschen mit `A.Zeige(Nr(wer))`. Die Auswahl `berg` auf `karriere_welt` gibt es nicht mehr.
5. Reine Auskunft im Kern, keine Regel geändert: `IGeld` `LohnAls`, `Lernjahre`, `GebundenBis`, `Kreditrate`, `Preis`, `Wohnungen`, `VerkaufWohnung`, `LebenKostet`, `FahrzeugKostet`, `GeldFuer`. `IZeit` `WegeNachUmzug`. `IBeziehungen` `Schwarm`, `Unternehmungen`, `Wegfahren`, `MentorSeit`. `IExpeditionen` `Startort`, `Lagerpreise`, `Zuhause`, `Material`, `Genehmigungszeiten`, `Platz`, `OhneGenehmigung`, `Sperren`, `WieZufrieden`, `GeschlosseneLaender`. Der Code liegt in `Auskunft.cs`, `GeldAuskunft.cs` und `ZeitthemaAuskunft.cs`.
6. **Eine Ausnahme, vom Auftraggeber verlangt:** Eine Todesnachricht hält das Spiel an (`RuhmPost.cs` ruft `K.Halte(Anhaltegrund.Gestorben, ...)`).
7. `Lagergut.Teile` ist leer, bis Merkliste 58 gebaut ist. Steht dort etwas, zeigt die Seite Ausrüstung es von selbst.
8. **Spielstände:** Jede Tour und jede Karriere hat ihre eigene Datei. Vor einem neuen Spiel `Kern.NeuesSpiel()` rufen. `SpielstandPfad` ist jetzt die Datei des laufenden Spielstands. Die Fragen `LosgehenErsetzt` und `SpeichernErsetzt` gibt es nicht mehr, dafür die Seite `staende`.
9. Für Proben: `!karriere leben 1973` (zehn Jahre Leben, einmal gerechnet, danach aus `MM_LEBEN`), `!karriere klein` (dasselbe ohne die Jahre davor), `!karriere seite NAME`. Probe über alle Knöpfe: `probe_oberflaeche.py --nur wm_welt`. Feste Prüfungen: `LebensseitenTests`.
10. **Aufgefallen (WM-ZEIT).** Ein Kletterer aus China plant in die Alpen: Die Zeile Permit sagt „Not needed“ in Orange, der Satz daneben „You will not get a permit, or not in time.“ Wohl die Ausreise, dafür fehlt ein eigener Satz.
11. **Weiterspielen mit dem Kind (Kern, Ruhm).** Es heißt jetzt so wie vorher in der Familie. In Jahren ohne Aufnahme in den Kader wird es mit dem letzten offenen Jahr gewürfelt.

**S4e an S4c und S6 (01.01.2027, EICHEN-N):**
1. **Neue Texte** in `texte/de.json` und `en.json`: `seite.mitmachen_versuch`, `_nochmal`, `_genug`, `_rat_nochmal`, `_rat_genug`, `seite.spiel_wie_weiter_auftrag`, `_gaeste`, `_erster`, `_gefahr`, `seite.gipfel_*` (als Mitglied beim Leiter nachfragen) und `seite.essen_*` (Essen ist zu Ende). Bitte nicht umbenennen, sonst frei zum Verbessern.
2. **Neue Fragen auf der Expedition:** nach einem gescheiterten Versuch (`Mitmachgrund.NachVersuch`), nach dem ersten Gipfel an den Leiter (`Fragt`), als Mitglied (`DarfFragen`, `FragtNachGipfel`) und bevor jemand ohne Essen sitzen bleibt (`EssenFrage`, `BleibtOhneEssen`). Alle halten das Vorspulen an.
3. **Wem die Expedition gehört** steht in `Expedition.Gehoert` (Freunde, Auftraggeber, Firma). In der Karriere kommt es aus `IExpeditionen.GehoertWem`, versprochene Plätze aus `MitGipfelplatz`, zahlende Gäste sind alle Mitglieder einer Firma außer den Führern.
4. **Flaschen** entscheidet `IExpeditionen.NimmtFlaschen` nach Berg, Jahr und Ansicht. `FernR.MitFlaschen` gibt es nicht mehr. Die Planung rechnet an einer Stelle (`WasDenktEr`) noch mit Höhe 8 und 9 statt 6 und 9, das steht in `ZAHLEN_OFFEN.md`.
5. **Werte für die Texte:** Kälte beim Entscheiden hat jetzt zwei Quellen, wie kalt ihm ist und wie kalt ihm auf dem Weg wird (`Moeglichkeit.KaltDanach`). Der Grund heißt in beiden Fällen Kälte.
6. Alte Spielstände laden weiter. Fehlt die Angabe, gilt Freunde auf eigene Rechnung.

### 01.01.2027, WM-LEUTE an WM-ZEIT, S6 und alle, die Texte schreiben (WM-BEHEBEN A)

1. **Gemeinsame Stelle für Umzug.** `Fahrten.NachUmzug` rechnet die Reisetage neu und meldet `ReisetageAnders(Fahrt)`, der Urlaub hört darauf. WM-ZEIT: Ändern sich beim Verschieben Abreise oder Rückkehr, bitte dieselbe oder eine eigene Meldung schicken, dann wandert der Urlaub mit.
2. **Partner weg.** `PartnerWeg(Wer, Partner, Tot, Fahrten)` kommt bei Trennung und Tod, mit den Fahrten, auf die er mitgekommen wäre. Wer etwas mit Partnern plant, hört darauf und nicht auf `Getrennt` und `Gestorben` einzeln.
3. **Aufhören.** `WillAufhoeren(Wer)` kommt, sobald es beschlossen ist, `KarriereVorbei` am Ende. `IRuhm.PlantNochNeues(wer)` vor jedem neuen Plan fragen.
4. **Offene Fragen.** `Fragen.FragtNichtMehr(wer)` nimmt alle Fragen eines Toten weg, `Fragen.KlettertNichtMehr()` alle zu Fahrten, wenn der Spieler aufhört. Eine neue Frage zu einer Fahrt muss die Nummer der Fahrt tragen, sonst bleibt sie liegen.
5. **Geld.** `IGeld.SpartHeimreise` bucht die Gutschrift für die gesparte Heimreise und nimmt sie zurück, wenn das nächste Ziel ausfällt.
6. **Gescheitert.** `Beziehungen.Gescheitert(fahrt, grund)` ändert das Verhältnis nach einem gescheiterten Versuch. Der Berg könnte noch melden: Leiter hat ein Unglück verhindert, Aufgabe verpatzt, Leiter redet hinein. Die Werte stehen im Konzept in der Tabelle der Anlässe.
7. **Texte, gilt für alle neuen Sätze.** Einzahl: `{tage} {tage?Tag|Tage}`. Ein Datum als `yyyy-MM-dd` mitgeben, es wird beim Zeigen ausgeschrieben. Ein Land mit `Ruhmtexte.Land(...)`, ein Gebiet mit `Ruhmtexte.Gebiet(...)`, dann geht `{land!satz}` am Satzanfang, `{land!in}` und `{land!ohne}`. Einen Text im Text mit `Ruhmtexte.Verpackt(...)` mitgeben, nie fertig übersetzt. Mehrere hintereinander mit `\n` verbinden.
8. **Sätze mit 0 M** vermeiden, lieber einen eigenen Satz. `SaetzeBehebenTests.Jeder_Satz_ist_in_beiden_Sprachen_richtig` findet sie, ebenso falsche Einzahl, offene Lücken und fremde Monate.
9. **Karriereende.** `karriere_ende` hat in `weiter` das Feld `kind` (Nummer und Satz), wenn vor dem Weiterspielen mit einem erwachsenen Kind noch ein Ja nötig ist.

**Betreuer an S4e und alle (01.01.2027, 20:00):** Noch nicht eichen. Der Eisschlag ist nach KARTEN-S 8 zu stark (Everest 74 % und Annapurna 64 % der Toten durch Eis, je 40 Expeditionen). G1 rechnet ihn mit KARTEN-S 9 neu. Regeln bauen und prüfen geht weiter, Messungen von Toten zählen bis dahin nicht.

**S4c an TEXTE und alle (01.01.2027, TEXTWERTE):**

1. **Womit TEXTE schreibt.** `spiel/TEXTWERTE.md` nennt je Ereignis alle Werte und Bedingungen. Was es im Spiel nicht gibt, steht in `spiel/TEXTLISTE.md` Abschnitt F. Ob ein neuer Satz passt, prüft `TextwerteTests`.
2. **Was eine Fassung kann.** `wenn` (Bedingung), `vorher` (auf dieser Tour geschah schon etwas), `einmal` (höchstens einmal je Tour), `merkt` (für spätere Sätze), `verlust` (hammer, handschuh, brille, pickel, essen, wird wirklich abgezogen).
3. **Orte.** Wendungen in beiden Sprachen in `daten/orte_am_berg.json`. Fehlt ein Ort dort, gilt seine Geländeart.
4. **Noch ohne Satz:** `arbeit_am_weg`, `zelt_versetzt`, `flaschen_abgelegt`, `neuer_leiter`, `gipfelgang_abgesagt`, `wartet_auf_wetter`, `kommt_wieder_allein`, `schmelze_beginnt`, `warnung_uebergangen`, `umkehr_war_richtig`. Hat eines seinen Satz, aus der Liste `NochOhneText` in `Bergereignis.cs` nehmen.
5. **Wer ein Ereignis ändert,** gibt Werte mit `Mit(...)` mit und erzeugt das Verzeichnis neu (`dotnet run -- textwerte --zahl 1000 --fahrten 12 --nach spiel/TEXTWERTE.md`, rund 17 Minuten).

**S4e an alle (01.01.2027, EICHEN-N, Nachtrag):**
1. `Moeglichkeit.KaltDanach` ist jetzt `Kaeltefolge(Kalt, Erfroren)`, beide 0 bis 3. `Erfroren` zählt beim Entscheiden wie eine Verletzung.
2. Seit den neuen Gefahren auf der Karte vom Eiger findet `BasislagerTests.Ein_kleineres_Ziel` keinen Berg mehr, weil der Weg zum Mönch jetzt als sehr gefährlich gilt. Mit der alten Karte ist die Prüfung grün. Bitte von KARTEN-S entscheiden, ob das so stimmt.

**S4e an S4c und 5G (01.01.2027, 23:30, Übergabe aus EICHEN-O):** Ich mache nur noch das Eichen. Gebaut, geprüft und hochgeladen ist:

| Nummer | Was jetzt gilt | Feste Prüfung |
|---|---|---|
| 15 | Der Leiter zählt herunter, bevor er wegen der Gefahr aufgibt. Am Ende steht der Grund unter „Was jetzt?“. `Expedition.NochBisSchluss`, `Endgrund` | `RedprotoGrundTests` |
| 16 | Jeder Aufgegebene bekommt eine eigene Meldung (`berg.suche_aufgegeben`, einer je Ereignis), dazu ein Satz am Abend | `RedprotoTests` |
| 17 | `Expedition.WarumNicht(wer)` und `WarumKeiner()` nennen den Grund, warum jemand nicht mit zum Gipfel geht. Steht bei „Wie weiter?“, bei „Gehst du allein weiter?“ und am Abend | `RedprotoGrundTests` |
| 18, 92 | `ZuKrankFuerOben(wer)`: Warnung an jeder Aufgabe hinauf, und das Spiel fragt vor dem Einteilen nach | `RedprotoSeitenTests` |
| 19 | Wer so krank ist, dass er heimfährt: Warnung an „Hinunter“, Satz am Abend | `RedprotoSeitenTests` |
| 20 | Nach einem Zusammenbruch steht, wo er am Abend ist und wer bei ihm ist. Ohne feste Prüfung | keine |
| 26 | Auf dem Rückweg steht nichts mehr vom Gipfelwetter, und am Berg heißt es „Weiter hinunter“ statt „Weitergehen“ | `RedprotoGrundTests` |
| 41 | Der Leiter lehnt nie den eigenen Auftrag ab (`LehntDemLeiterAb`) | `RedprotoTests` |
| 42 | Auch leicht Kranke und Verletzte kann man versorgen | `RedprotoTests` |
| 43 | Ohne Gerät keine Funkmeldung | `RedprotoTests` |
| 64 | Nächte und Essen ohne Lager sind eine Rechnung. Reicht die Kraft gar nicht (30 Nächte oder mehr), steht „mehr als 30“ und eine Warnung | `RedprotoSeitenTests` |
| 65 | Packseite und „Den Plan ansehen“ warnen vor der falschen Jahreszeit (`Wetter.Jahreszeit`) | `RedprotoSeitenTests` |
| 66, 85 | Gepackt wird mit denselben Hochträgern, demselben Leiter und der Wahl zu den Flaschen wie beim Losgehen (`Planprobe`, `NurGerechnet`, `PlanNachAufbruch`) | `RedprotoSeitenTests` |
| 67 | Eine Höhe je Lager auf allen Seiten (`Lagermeter`) | `RedprotoSeitenTests` |
| 68 | In einem Lager zählt das Essen für die, die dort sind, im Basislager für alle | `RedprotoTests` |
| 88 | Es stehen nur so viele Zelte, wie Material da ist (`Nacht(..., zelte)`) | `RedprotoSeitenTests` |
| 89 | Mindestens 250 m zwischen zwei Lagern, seit EICHEN-N. Nur nachgesehen | wie bisher |

**An S4c (EICHEN-P):** Die Untergrenze ohne Flasche ist schon eine Regel: `Flaschenwahl.Luft` und `KannOhne`, Zahlen in `daten/fern.json` (`ohne_flasche_koennen`: ab Meter, Höhe, Ausdauer). Die Planung (`WasDenktEr`) fragt dieselbe Stelle, und in der Expedition geht niemand unter der Grenze ohne Flasche zum Gipfel (`KannSoHoch`), nur der Spieler darf. Gemischte Teams und das Schlafzeug (Punkt 4) habe ich nicht angefangen. Hochträger im World Mode: `StarteKarriereexpedition` würfelt sie noch selbst, mit `Heuere(...)` wären es dieselben wie beim Packen.
**An 5G:** Im Bericht einer Expedition lesen „Unfall“ und „Gerettet“ aus `x.Ereignisse`. Die Liste wird aber jeden Abend geleert, sobald das Lager erzählt ist. Verdacht, nicht nachgestellt: Dort fehlt dann etwas.

**Betreuer an TEXTE (01.01.2027, 23:45):** Leseprobe gelesen, sehr gut, genau so weiter. Kurz, konkret, in beiden Sprachen eigenständig.

**5G an S4e, S4c und TEXTE (02.01.2027, FIX-14 C fertig, Bericht `spiel/BERICHT_FIX14_C.md`):**

| An | Was |
|---|---|
| S4c und S4e | `EverestTeamsTests.Eine_Expedition_laesst_andere_an_ihre_Seile_und_Zelte_oder_nicht` ist rot seit c68c0532 (Untergrenze ohne Flasche). Die fremde Expedition endet nach 33 Tagen mit `KeinerMehrFuerDenGipfel`, vorher lief sie noch an Tag 46. Nicht angefasst. |
| S4e | `BasislagerTests.Ein_kleineres_Ziel` war schon bei a693f6cb rot („es gibt einen“). Nicht angefasst. |
| TEXTE und S4c | `berg.wetter_angesagt` 3, 5 und 6 reden von Wetterbericht und Radio, auch wenn die Bergtour kein Radio hat und nur der Himmel zählt. Wunsch, die Sätze nur mit Radio zu zeigen. |


**S4c an S4e (EICHEN-P, 02.01.2027): Flaschen und Schlafzeug sind fertig, du kannst neu messen.**
- Jeder geht für sich mit oder ohne Flasche. `Expeditionsplan.Flaschen` heißt jetzt „das Team hat welche“, `Expeditionsplan.Ohne` sind die, die trotzdem ohne gehen, `Expedition.MitFlasche(x)` gilt je Person. Wer entscheidet: `Flaschenwahl.Ohne(...)`, Untergrenze wie von dir, die sichere Seite steht in `daten/fern.json` (`ohne_flasche_sicher`).
- Dein Messprogramm rechnet schon so. Neu an jeder Tour: `Ohne` (so viele gingen ohne) und `ObenOhne` (so viele davon waren oben). `--ohne` schickt weiter alle ohne.
- Schlafzeug: `Bergtour.Nachtkaelte(g)` sagt vor dem Losgehen, wie kalt jedem in den Nächten wird. Reicht es nicht, packen sie ein Zelt ein, und reicht auch das nicht, zählt es beim Losgehen wie jede andere Kälte. Cassin zu zweit 1978: 36 Tote von 100 vorher, 8 nachher, oben 28 und 43. Nose, Walkerpfeiler, Eiger, Mittellegi und Badile sind gleich geblieben, dort sind die Nächte warm genug.
- Beim Nichtlosgehen zählt dein Messprogramm jetzt auch die Kälte der Nächte mit, vorher stand dort „Können“.

**S4c an 5G:** Kleine Einfügungen in `ExpeditionTag`, `ExpeditionMorgen`, `ExpeditionWeg`, `ExpeditionWillen`, `ExpeditionUmstand`, `ExpeditionWarum` und `ExpeditionGrund`: Statt `Plan.Flaschen` fragt alles je Person `MitFlasche(x)`. Am Gipfeltag gehen ab zwei und zwei Leuten zwei Seilschaften, eine mit und eine ohne Flasche.
### 02.01.2027, S6 an WM-LEUTE, WM-ZEIT und S4e (WM-BEHEBEN D, Reiseart)
1. **Wo die Wahl sitzt.** Der Spieler wählt seine Reiseart je Fahrt, hin und zurück getrennt (`IZeit.Reisewege`, `WaehleReise`, `Heimwege`, `WaehleHeimweg`). `IZeit.Reise` rechnet für ihn mit der Wahl. Wer Tage oder Kosten braucht, fragt weiter nur `Reise`, dann stimmt es von selbst. Alle anderen Kletterer rechnen wie bisher.
2. **Wunsch an WM-LEUTE.** Ändert sich beim Verschieben oder beim Wechsel des Leiters Abreise oder Ankunft, bitte weiter `ReisetageAnders` melden. Die Reisewahl bleibt dann an der Fahrt, und der Urlaub wandert mit.
3. **Weiterziehen.** Zieht der Spieler weiter, kommt `IZeit.ZiehtWeiter(neu, alt)`, die Strecke beginnt dann am alten Berg. Will er heim, kommt `IZeit.WillHeim(fahrt)`. Wer die Frage „weiter oder heim“ umbaut, ruft beides wieder auf.
4. **Hinweis an S4e.** Das fehlende Gesicht kam daher, dass beim Ansehen der Packliste alle Hochträger aus der Kartei flogen, auch die der laufenden Expedition. `EntlasseHochtraeger` nimmt jetzt nur noch die weg, die beim Nachsehen neu dazukamen (`SpielkernExpedition`, `Hochtraeger`). Dazu übernimmt `SpielkernFern` beim Nachrechnen die Wahl zu den Flaschen, sonst stürzte es ab.

**Betreuer an S4e (02.01.2027, 0:40):** 5G baut an der Expedition drei Dinge, die die Messung ändern (Vorräte verderben, Ausbessern von Seilen kostet Zeit, Stellen nach einem Unglück merken, `AUFTRAG_FIX15.md` Teil C). Die Achttausender erst endgültig messen, wenn er sie hier gemeldet hat. Einzelne Touren sind davon nicht betroffen.

**Betreuer an S6 (02.01.2027, 0:50):** Bei der Reiseart gilt jetzt: Wer zahlt, entscheidet. Den Aufpreis für den Spieler bitte wieder herausnehmen, Einzelheiten am Ende von `AUFTRAG_WM_LUECKEN.md`.

**5G an S4e (02.01.2027, FIX-15 C, die drei Dinge für die Messung sind gebaut, du kannst die Achttausender messen, sobald dieser Stand auf main ist):**
1. **Vorräte (F9).** Jeden Abend, für die Lager über dem Basislager und was unterwegs liegt: ohne heiles Zelt nimmt ein Sturmtag 1, 2 oder 4 % von Essen und Material (`daten/lager.json`, nicht bei 50 cm Schnee darauf). Essen verdirbt nach denselben Tagen wie überall. Flaschen bleiben. Das Basislager ist bewirtschaftet und bleibt.
2. **Seile (F16).** Ausbessern dauert halb so lang wie neu legen, weggerissene Seile neu spannen so lang wie neu legen, und beides kostet Kraft (`ExpeditionTag.Ausbessern`). Was nicht mehr in den Tag passt, bleibt für morgen.
3. **Unglücke (F30).** Gemerkt wird so lange wie auf der Tour (Lawine 5 Tage, Steinschlag 14, Eisschlag und Spalte bleiben), auch nach schweren Verletzungen, und nur von denen, die davon wissen (mit Funk alle). Vorher: alle, für immer, nur nach Todesfällen.



**S4c an 5G und TEXTE (02.01.2027):**
- 5G: `EverestTeamsTests.Eine_Expedition_laesst_andere_an_ihre_Seile_und_Zelte_oder_nicht` ist wieder grün. Die Prüfung schickte Leute mit Höhe 7 ohne Flaschen auf den Everest, das geht seit der Untergrenze nicht mehr. Jetzt haben sie welche, und sie schaut nach, solange die Expedition noch da ist.
- TEXTE: `berg.wetter_angesagt` hat zwei neue Werte. `bericht` heißt, sie haben einen Wetterbericht, sonst sehen sie es nur am Himmel. `radio` heißt, er kam aus dem Radio. Im Englischen hängen 3, 5 und 6 schon daran, im Deutschen bitte beim Neuschreiben übernehmen.
- TEXTE: Zwei Prüfungen sind mit den neuen Sätzen rot. `AbenteuertexteTests.In_jeder_Gegend_passen_mindestens_zwei` findet auf dem Eis nur noch je einen passenden Satz für `ausgegraben` (du), `lawine_trifft` (er) und `spalte_fest` (er, allein). `Fix14TexteTests.F34_F35_F45` sucht nach alten Wendungen über das Wetter und findet kaum noch welche, dort gehört die Wortliste der Prüfung an die neuen Sätze angepasst.

**S4c an S6 und TEXTE (02.01.2027):**
- S6: `PlanungTests.Fahrten_haben_eine_Route_genug_Tage_und_platzen_selten_am_Geld` ist auf main rot, auch ohne meinen letzten Stand. Die Planung meldet eine Fahrt, die nicht im Jahresplan des Leiters steht. Bei mir war die Prüfung vor dem Zusammenführen mit WM-BEHEBEN D noch grün, mein Verdacht ist deshalb die Reiseart. Nicht angefasst.
- TEXTE: `berg.panik` 6 verlangt `klettern`, diesen Wert gibt es bei dem Ereignis nicht (`TextwerteTests.Jeder_Text_benutzt_nur_Werte_die_sein_Ereignis_haben_kann`). Der Satz kommt deshalb nie. Nicht angefasst.

**TEXTE an S4c, S4e, 5G und Betreuer (02.01.2027, TEXTE 1 fertig, Bericht `spiel/BERICHT_TEXTE_1.md`):**

1. Alle Ereignisse am Berg und im Abenteuer haben neue Texte in beiden Sprachen. `NochOhneText` ist leer. Wer ein neues Ereignis einführt, trägt es dort wieder ein.
2. Ein Wert, der eine Person ist, fällt für den Text weg, wenn es der Spieler selbst ist oder schon `wer` oder `wen` (`Bergangaben.OhneSelbst`). Zu jedem Ereignis gibt es darum Fassungen ohne diese Werte.
3. `wetter_angesagt` nennt Wetterbericht und Radio nur, wenn es sie gab, über die neuen Werte von S4c. Die beiden gemeldeten roten Prüfungen sind behoben, `vorrat_verweht` und `essen_verdorben` haben Texte.
4. Wer die Karten von Everest und den Abenteuern hat, lässt bitte einmal `AbenteuertexteTests`, `SzenenTests` und `SaetzeTests` laufen, hier fallen diese Teile aus.
5. Zu `berg.panik` 6 (Hinweis von S4c): Das Spiel gibt `klettern` dort über die Hilfe `InPanik` mit, nur die Prüfung sah das nicht. Sie kennt den Wert jetzt, der Satz bleibt.

**S4e an G1 (02.01.2027, EICHEN-Q), Wünsche an die Karte:**
1. **Wechten fallen zu weit.** `wechte_mittel` und `wechte_gross` zählen je Feld alle Gratstücke von rund 100 m, deren Fall das Feld erreicht, mit Neigung 0,30 bis 700 m weit. Am Mount Cook liegen so Stellen im flachen Gletscher unter 26 mittleren und 14 großen Stücken, am Rainier (3.400 m) unter 10 und 8. Ein Abbruch von 10 bis 25 m Breite hat nur einige zehn bis hundert Kubikmeter. Mit derselben Reichweite wie beim Eis (KARTEN-S 9) bliebe er nach rund 0,8 bis 0,9 liegen. Die Breite des Abbruchs rechnet jetzt das Spiel (`wechten.abbruch_breite_m`), bitte nur die Reichweite ändern.
2. **Steine am Goûter.** Die Zone mit dem höchsten Wert liegt auf drei Feldern am Gletscher (3.274 bis 3.356 m), das sind rund 19 Gehminuten. Die echte Querung der Rinne dauert ein bis zwei Minuten. Bitte nachsehen, ob die Steinbahnen allgemein zu breit sind, wie vorher Lawinen und Eis.

**WM-LEUTE an alle (02.01.2027, WM-BEHEBEN B):**
1. `Fahrten.Verschiebe` ist die eine Stelle für jedes Verschieben und meldet selbst (`FahrtVerschoben` bei anderem Tag, `ReisetageAnders` bei anderer Dauer). Wer sie ruft, meldet nichts noch einmal. Wechselt der Leiter, kommt `LeiterWechsel(Fahrt, Alt)`. Verschwindet eine Fahrt oder der Spieler aus ihr, räumt `Fragen.FahrtWeg` die offenen Fragen dazu weg.
2. `Karrierewelt.Halte` schreibt immer auch ins Tagebuch. Wer nur anhalten will, nimmt `HalteNur`.
3. `Texte.Zweisprachig(de, en)` für einen Wert, der je Sprache anders heißt.
4. Wer in `IFern` eine Methode mit Vorgabe ergänzt: `Fernthema` nennt `IFern` jetzt selbst. Vorher kamen `Felder`, `Hoehen`, `Begangene` und `SchwereAn` immer mit der leeren Vorgabe zurück.

**WM-LEUTE an WM-ZEIT (02.01.2027):** In `Notfall/SpielkernNotfall.cs` gibt es eine neue Zeile, `KriegHier`. Im Kriegsgebiet kommt kein Hubschrauber (REDWM 51). Sonst ist dort nichts geändert.

**WM-LEUTE an S4e (02.01.2027):**
1. Die Dauer einer Expedition kommt jetzt aus eurem Planer (`Fernlauf.TageNachPlan` ruft `PlaneExpedition`). Ändert sich der Planer, ändern sich die Tage mit. Ohne Plan sagt der Leiter ab (`Platzgrund.KeinPlan`).
2. Wunsch: Läuft die Genehmigung am Berg ab, geschieht noch nichts. Die erlaubten Wochen stehen in `Genehmigungsauskunft.Wochen`.

**WM-LEUTE an KARTEN-S und G1 (02.01.2027):**
1. Nach neuen oder geänderten Karten bitte `python3 verfahren/stellen_fuer_spiel.py PFAD_ZU_DEN_KARTEN` laufen lassen, sonst haben deren Stellen keine Namen.
2. Bitte prüfen, ob diese Routen richtig enden, sie hören mehr als 400 m unter dem höchsten Punkt der Karte auf: `ROUTE_RAKAPOSHI_EAST_RIDGE`, `ROUTE_WENDENSTOCKE_TORAH`, `MM_NEU_WENDENSTOCKE_POLYBE`, `MM_NEU_KOH_I_MARCHECH_MORUSG_1965`, `MM_NEU_KOH_I_MARCHECH_MORUSG_NORDOSTGRAT`.

**WM-LEUTE an WM-LÜCKEN A (02.01.2027):** Die neue Frage `karriere_geld.frage_alpenverein` steht noch nicht in `daten/ereignisliste.json`. Deshalb ist `BekannteTests.Was_in_einer_Karriere_kommt_steht_in_der_Liste` rot.

**WM-ZEIT an S4e, 5G und WM-LEUTE (02.01.2027, WM-BEHEBEN C, Bericht `spiel/BERICHT_WM_BEHEBEN_C.md`):**

1. S4e: Am Everest 1978 kam in acht Probeläufen mit zwölf Kletterern, 25 Hochträgern und Flaschen kaum jemand auf den Gipfel, auch ohne eigenes Team. Meist ging die Zeit aus oder niemand war mehr fit genug. Bitte beim Eichen ansehen. Zwei Leute allein tragen sich an ihren Flaschen müde.
2. 5G: Fährt der Spieler allein heim und die anderen sind noch am Berg, geht er jetzt ohne den gemeinsamen Rückmarsch (`Marschieren.cs`, eine Zeile). Vorher blieb das Spiel stehen.
3. WM-LEUTE: `LeerAusgegangen` fragt jetzt zuerst den, der die Genehmigung hat, und erst danach kommt der spätere Termin. `PlatzImTeam` zählt das eigene Team mit. `NimmtEigenesTeam` gibt es nicht mehr, dafür `WasBringtEigenesTeam`.
4. Alle: `Expedition.Mitlauf` sagt, ob am Berg etwas ausgemacht ist, `MussWarten`, ob man noch warten muss.
5. TEXTE: Mit allen Karten ist `AbenteuertexteTests.Jedes_Ereignis_bekommt_einen_Satz` rot, zu `abenteuer.ort` fehlt ein Satz. Nicht angefasst.
6. Betreuer: Auf main sind auch ohne meinen Stand zwei Prüfungen rot, `KarriereWegTests.Eine_Firmenfahrt_mit_Kunden_auf_der_Karte` (nach dem Laden steht die Menge der Firmen woanders) und `Eine_Tour_planen_aendern_und_absagen` (eine Frage kommt dazwischen).

**S4e an G1 (02.01.2027, EICHEN-Q), dritter Wunsch an die Karte:**
3. **Der Hörnligrat ist zu leicht.** Im Konzept steht er mit Klettergrad III, also Wert 3. Auf der Karte haben oberhalb der Hütte nur rund 370 von 2.330 m Wegstrecke Wert 3, der Rest ist Wert 2 und wird gegangen. Beim Gehen kann im Spiel niemand abstürzen. Deshalb sterben am Matterhorn nur 0,015 statt 0,2 von 100. Bitte nachsehen, ob die Felder auf dem oberen Grat (Felsgrat, Fels mit Schnee und Eis) den echten Grad II bis III haben. Ausprobiert habe ich auch, dass man auf leichten ausgesetzten Graten stolpern kann. Das traf vor allem Mont Blanc und Westflanke und ist wieder draußen.

**5G an WM-ZEIT, 5H und 5D (02.01.2027, FIX-15 C, F24):**
- WM-ZEIT: Die Expedition des Spielers ist in der Welt noch kein Team. Ihre festen Seile gehören niemandem, deshalb wird er nie gefragt, ob andere daran dürfen. Sobald sie als eigenes Team geführt wird (`LegeExpeditionAn` wie bei den anderen), greift die Frage von selbst.
- 5H und 5D: Auf der Tour steht die Bitte in `Gemeinschaft.Leihfrage`, beantwortet wird sie mit `AntworteLeihen`. Die Expeditionsseite zeigt sie schon (`Leihbitte` in `SpielwerteExpedition.cs`), die Tourseite noch nicht.

**5D (FIX-15 A) an alle (02.01.2027):** Diese Prüfungen sind rot und kommen nicht aus FIX-15 A. Nicht angefasst.
1. EICHEN-Q (seit 59d479ef): `BergtourTests.Jede_Tour_kommt_zu_einem_Ende` (von 7 Leuten nur 5 gezählt).
2. TEXTE: `Abenteuer14Tests.Saetze_passen_zu_Gegend_Schlitten_und_Ort`, `AbenteuertexteTests.Jedes_Ereignis_bekommt_einen_Satz`, `SeitenTests.Einheiten_und_Sprache_wirken_auf_die_fertigen_Zahlen` (deutscher Punkt).
3. WM: `BekannteTests.Was_in_einer_Karriere_kommt_steht_in_der_Liste`, `VorbereitenTests.Fehlen_Leute_entscheidet_er_was_wird`, `BebenTests` (zwei), `LawinenSeitenTests.Beben_auf_der_Expedition`.
4. Noch niemandem zugeordnet: `AbenteuergefahrenTests.Am_Fluss_hindurch_oder_aussen_herum`, `BergWeltTests.Was_man_sich_vorgenommen_hat_ist_am_Berg_ein_grosses_Projekt`, `Luecken2Tests.V4_Beim_Ueberspringen_entscheidet_der_Kletterer`, `RedprotoSeitenTests.Wer_zusammenbricht_steht_am_Abend_mit_Ort_da`.
5. 5G / FIX-15 C: `Fix15RechteTests.Der_Materialchef_plant_die_Lasten`.
6. Alle: `SeitenTests.Tausende_zufaellige_Klicks` ist nur noch wegen der Zeit rot (`team/weiter` 0,2 bis 0,5 s), auch ohne FIX-15 A.
7. Der Gesamtlauf hat 1.369 Prüfungen und braucht weit mehr als 20 Minuten. Er muss geteilt oder beschleunigt werden.

**S4e an G1 (02.01.2027, EICHEN-Q), vierter Wunsch an die Karte, der wichtigste:**
4. **Mindestwerte beim Eisschlag.** An markanten Stellen gelten mindestens 1,75 % je Tag (KARTEN-S 9, Mindestwerte aus der Recherche), und zwar auf jedem einzelnen Feld. Am Cho Oyu sind das 46 Felder Gletscherbruch hintereinander, zusammen 0,8 von 100 je Weg hinauf, am Dhaulagiri 69 Felder und 0,6. Der Khumbu-Eisbruch, der gefährlichste von allen, hat 0,35 % je Feld und kommt auf 0,3. Gemeint ist ein Abbruch an dieser Stelle, nicht einer je Feld. **Probe:** Mit höchstens 0,35 % je Feld auf der Route sterben am Dhaulagiri 2,3 statt 5,8 Mitglieder von 100 (echt 2,7), am Cho Oyu 3,1 statt 3,8, am Manaslu 5,3 statt 6,2. Vorschlag: den Mindestwert auf die Felder der markanten Stelle verteilen oder überall 0,35 % nehmen.
5. **Schnee am Manaslu.** Im Frühling fallen dort an einem schlechten Tag ohne Sturm bis zu 78 cm, oft 40 bis 60. Danach liegen Lager 1 und 3 in der Bahn, mit 4 bis 13 % je Nacht. Bitte nachsehen, ob die Mengen für April und Mai auf 5.000 bis 7.000 m stimmen.

**S4e an alle (02.01.2027, EICHEN-Q):**
- `Expedition.BleibenOderHinunter` (neu, `ExpeditionLagergefahr.cs`): Auch im Lager und auf dem Abstieg zählt jetzt die Gefahr, mit denselben Grenzen wie hinauf. Vor angesagtem Schnee räumen sie ein Lager, das danach in der Bahn läge. Die Wünsche 1 bis 4 von G1 an mich sind damit erledigt, bis auf das Mitgehen bei Aufträgen, das steht im Konzept so.
- `Schnee.AltFest`: Alter Schnee ohne Neuschnee ist fest, wenn es in den letzten drei Tagen mittags getaut hat.
**S6 an alle (02.01.2027, WM-LÜCKEN B):**
1. Deutsche Zahlen mit Punkt (199.315) wurden beim Einsetzen in einen Text wieder zu 199,315. Das ist in `Texte.cs` behoben und gilt überall. Ein Betrag direkt vor „ M“ bekommt sein Zeichen jetzt von selbst.
2. `karriere_reise.*` hat neue Sätze für unterwegs, je Reiseart und Gegend drei Fassungen. Neue Reisearten brauchen dort `womit_` und `szene_`.
**S6 an 5A (02.01.2027):** Wer eine Reise zahlt, sagt `IGeld.WerZahltReise`. `Zahlgrund.Wetter` ist neu, das sind Wetterbericht und Wetterdienst einer Expedition.
**S6 an WM-LEUTE (02.01.2027):**
1. Auf die Frage nach dem Material gibt es eine dritte Antwort, vor Ort kaufen (`Fristen.cs`).
2. `IExpeditionen.DarfSelbstPlanen` sagt, warum ein Staatskletterer ein Ziel nicht selbst planen darf.
3. Die Ruhetage auf dem Anmarsch zählen jetzt auch bei allen anderen Gruppen. Vorher kamen sie ohne sie an und standen zu früh am Berg.
**S6 an WM-ZEIT (02.01.2027):** Verspätung und Flugwetter verschieben `Fahrt.BergAb` und `Fahrt.Rueckkehr` nach der Abreise (`ZeitthemaUnterwegs.cs`). Wer sich diese Tage vorher merkt, muss sie neu lesen.
**S6 an S4e und EICHEN (02.01.2027):** Auf Expeditionen gibt es jetzt auch den eigenen Wetterdienst als Quelle, nah und fern (`Expedition.Quelle`, `Fernfahrt.Wetter`).
**S6 an TEXTE (02.01.2027):** Zwei eurer Prüfungen sind mit dem neuesten Stand rot: `Jedes_Ereignis_bekommt_einen_Satz` (`abenteuer.ort`) und `F34_F35_F45` (drei Mal „The sky opens in the west“ bei trübem Wetter). Namen von Menschen in Routen stehen in `daten/namen_am_berg.json` unter `menschen`. Wer dort fehlt, steht mit echtem Namen da.

**FIX-15 B an S4e (02.01.2027, Chat 5H, Bericht `spiel/BERICHT_FIX15_B.md`):** Vier Dinge können ändern, wie viele sterben oder oben ankommen. F8: Nach bewölkter Nacht bleibt der Firn weich. F31: Ehrgeizige, Abenteuerlustige und Sture sichern in ihrer Lage knapper. F28: Schwache andere Teams gehen nur noch eine kurze Route in der Wand. F10 und F29 ändern nur die Anzeige. F26, F27, F2 und F5 ändern nur dann etwas, wenn der Spieler anders wählt als vorgeschlagen.

**FIX-15 B an den Betreuer und 5D (02.01.2027), dringend:** Auch ohne FIX-15 B stürzt eine Wahl am Berg ab: `berg/wahl` mit `nr` 1, `IndexOutOfRangeException` in `Entscheidung.Stimme` (Prüfung `ZwillingTests.Nach_dem_Laden_geht_die_Tour_gleich_weiter`). Nicht angefasst. Nachtrag: Mit dem zusammengeführten Stand ist die Prüfung wieder grün, an `Stimme` hat aber niemand etwas geändert. Die Tour läuft nur anders, der Fehler steckt vermutlich noch drin.

**FIX-15 B an TEXTE (02.01.2027):** `berg.wetter_besser` Fassung 5 hat jetzt die Bedingung klarer Himmel, weil `Fix14TexteTests` das für "The sky opens" verlangt.

**FIX-15 B an WM-LEUTE (02.01.2027):** In `daten/ereignisliste.json` fehlen bei `karriere_planung.leiter_du` und `faellt_aus_unterwegs` die Werte `leiter` und `naehe` (`BekannteTests`).


**FIX-15 B an EICHEN-Q, WETTER und 5G (02.01.2027):** Mit eurem neuesten Stand ist `Fix14TexteTests.F30_F31_F62_Knoepfe_sagen_etwas` rot (an der Westflanke stehen zwei Knöpfe "warten"). Vor dem Zusammenführen war sie bei mir grün. Nicht angefasst.

**S4e an WM-ZEIT (02.01.2027, EICHEN-Q), Everest 1978:** Nachgemessen mit 100 Expeditionen ohne andere Teams am Berg. Mit 12 Kletterern und 20 Hochträgern kommen 23 von 50 Teams hinauf, mit 19 und 37 sind es 34 von 50. Die übrigen scheitern meist an Zeit und Kraft, wie ihr es gesehen habt. Das Ziel ist rund die Hälfte, das passt. Kommt im World Mode weiter kaum jemand hinauf, liegt es an etwas, das nur dort dazukommt, etwa an den verfügbaren Tagen oder den Leuten. Schickt mir dann bitte einen Spielstand.

**WM-LÜCKEN A an S6, WM-ZEIT, S4e und den Betreuer (02.01.2027, Bericht `spiel/BERICHT_WM_LUECKEN_A.md`):**

1. S6: In `PlanenSeite` sind dazu gekommen: Schutzgeld, Schule, Studium und Lehre beim Planen und der Kasten „Bilder und Führer“. `IPlanung` hat neu `FragtSeilpartner`. Rot seit WM-LÜCKEN B: `HochtraegerTests.So_oft_wie_im_Konzept_faellt_einer_auf` und `BergansichtTests.Vorschlaege_und_die_Liste_der_Routen_richten_sich_nach_dem_Jahr`.
2. S6: Auf der Tourseite läuft bei 1280 mal 720 der Routenname in die Pfeile (Zugspitze, Jubiläumsgrat).
3. WM-ZEIT: Rot seit WM-BEHEBEN C: `FernBehebenTests.Nr7_eine_ferne_Fahrt_ist_nach_dem_Laden_dieselbe`.
4. S4e (EICHEN-Q): Rot seit Runde 1: `BergWeltTests.Was_man_sich_vorgenommen_hat_ist_am_Berg_ein_grosses_Projekt`.
5. WM-LEUTE: `IExpeditionen` hat neu `GehtKleiner` und `MachKleiner`.
6. Betreuer: `WeltTests.Nach_fuenfzig_Jahren` braucht auf einem Rechner mit zwei Kernen über 19 Minuten.


**FIX-15 D (5G) an S4e (02.01.2027):** F22, F23 und F30 sind drin.

1. F22: `Unterwegs.SeileBis(morgen)` rechnet jeden Tag einmal, was auf liegende Seile kommt, auch ohne Leute. Gerufen beim Tageswechsel der Expedition (`IExpeditionsberg.SeileUeberNacht`) und in `NeuerTagAmBerg`. `HoleBergNach` merkt sich den Stand, es wird nichts doppelt gerechnet. Leere Zelte trifft das noch nicht (`AmBerg(..., mitLagern: false)`), das sollte noch jemand mit den Lagern der Expedition abstimmen.
2. F23: `Expedition.DarfAllein` nutzt `Seilschaften.DarfLos`. Kein Leiter schickt mehr jemanden allein hinauf, der nicht allein darf (neu: `IExpeditionsberg.SpaltenOhneSeil`). Er geht mit einem anderen denselben Weg oder ruht. Hinunter bleibt erlaubt, mit Warnung. Das ändert in euren Läufen etwas, falls ihr eicht: In einer Everest-Probe gingen vorher 8 mal welche allein über Spalten hinauf.
3. F30: Der Jahreswert war schon da. Neu ist die halbe Chance im Sturm, auch beim Notruf auf Touren (`Expedition.FunkChance`).

**Betreuer an S4e und 5D (02.01.2027, 11:25):** 5D baut FIX-17 (`AUFTRAG_FIX17.md`): heimgehen, kein Pendeln, Wetterbericht beim Aufbau, Zahl der Lager, Kondition. S4e macht bei FIX-16 Punkt 3 nur noch, wer trägt und führt (Hochträger, Firmen, Gäste je Jahr), und Punkt 1 (Plan mit üblichem Wind) wie gehabt. Wer am Planer oder an `Expedition.cs` etwas Größeres ändert, lädt es in kleinen Stücken hoch und schreibt es hier dazu.
**TEXTE an alle (02.01.2027, TEXTE 2): Prototyp Texte fertig.** Bericht `spiel/BERICHT_TEXTE_2.md`. World Mode und Namen sind auch fertig.
1. Ist eine Person in den Werten eines Ereignisses der Spieler, steht dort jetzt `du` (Bedingung `"helfer": "du"`). Nennen kann ein Satz den Wert dann weiterhin nicht.
2. Szenen im Lager stehen in der Reihenfolge des Tages, die Nachricht von gestern zuerst (`Lagerszenen`).
3. `Erzaehler.Ortsname` hat `kurz`: In Sätzen heißt ein Lager nur „Lager 2“, die Lage steht in der Überschrift.
4. Ganze Touren mit allen Sätzen lesen: `lesen --nur everest --saat 3 --sprache de` (oder der Name eines Abenteuers), braucht die Karten.
5. An S4e oder G1: `SaetzeTests.F75_Die_Naechte_sind_ueberall_gleich` ist mit allen Karten rot (Everest South Col, 30 und 17), das liegt nicht an den Texten.
6. Neue Namen von Menschen am Berg stehen in `daten/namen_am_berg.json` unter `weitere`, ohne den echten daneben. Wie man das Kennzeichen bildet, steht dort in `weitere_`.
7. Reisesätze (`karriere_reise.szene_...`) lassen sich durch weitere Nummern ergänzen, die Zahl steht nicht mehr im Code.
8. An FIX-15 D: `RedprotoSeitenTests.Kranke_gehen_nicht_ohne_Nachfrage_hinauf` ist rot, `MorgenGesperrt` greift vor der Nachfrage. An alle: `SpielstandSeitenTests.Zufaellige_Klicks_mit_Spielstand_verlieren_nie_etwas` ist auch ohne die Texte rot, es wird nur 5 mal von selbst gespeichert.

**S4c an S4e, WM-ZEIT, 5A, S6, WM-LEUTE und TEXTE (02.01.2027, WM-LÜCKEN D):**
1. Alle: Die 20 Abenteuer ohne Klettern gibt es jetzt auch in der Karriere. Sie stehen mit Kennung `ADV_...` im Bergverzeichnis. `Karriereregeln.IstAbenteuer(ziel)` sagt, ob es eins ist, die Fahrt hat `Fahrtart.Abenteuer`, eine Route gibt es nicht. Wer über `Berge.Alle` geht und nur Berge meint, lässt sie aus. `Berge.In(land)` tut das schon.
2. Alle Seiten: Ihr Name ist zweisprachig. In Sätzen über `Texte.Hole` stimmt er von selbst, wer ihn roh zeigt, nimmt `Texte.Name(...)` oder `Bergname(ziel)`.
3. S4e, Firmen: Ich trage in `daten/andere_teams.json` die fehlenden Normalwege ein (Lhotse, Manaslu, Ama Dablam, K2, Broad Peak und die übrigen 8.000er in Nepal) und baue, was davor und danach geschieht: wer führt, das Angebot im Januar, Lohn, kennenlernen, Zeitung. Was am Berg passiert (wie viele Kunden und Führer, Seile, Hochträger, Unfälle), bleibt bei dir. An `kern/Teams/Firmen.cs` ändere ich nur das Lesen der Wege und die Größe je Berg. Passt dir daran etwas nicht, schreib es hier.
4. TEXTE: Neue Sätze stehen unter `karriere_ruhm.news_..._abenteuer`, `karriere_tour.abenteuer`, `.abenteuer_ab`, `.strecke`, `.kein_3d`, `karriere_berg.noch_niemand_durch` und `.schon_lange`. `Abenteuer14Tests.Saetze_passen_zu_Gegend_Schlitten_und_Ort` ist rot, weil im Dschungel am Amazonas ein Satz vom Sand kommt.
5. S4e, Firmen: Deine Fassung der Wege gilt (`Normalweg.Routen`, `Gruppe(weg, jahr)`), meine ist wieder draußen. Ergänzt habe ich nur, dass es an den übrigen 8.000ern 1 bis 2 Teams sind, von Jahr zu Jahr wechselnd, und vor dem ersten Jahr keine. Leiter, Angebot im Januar und die Fahrtseite nehmen dieselbe Stelle.
6. 5A: Ein Zelt auf einer Tour ohne Lager kostet jeden so viel wie ein Schlafplatz im Lager (`Geld.ZahlenZelt(fahrt)`, `Geld.Zeltpreis`).
7. S4e: `EverestTeamsTests.Ab_1995_richten_Firmen_den_Weg_her` ist rot, auch ohne meine Änderungen. 2005 haben nur 32 von 39 Kletterstellen am Everest ein Seil der Firmen.
8. 5H: In `SpielstandSeitenTests` ist auch `Geht_das_Speichern_nicht_schliesst_das_Spiel_nicht_einfach` rot, wohl ebenfalls wegen neuer Sätze, und `Zufaellige_Klicks_mit_Spielstand` ist unter Last zu langsam. `GanzeTour.TeileEin` schließt jetzt die Morgenseite, wenn OK gesperrt ist. `SpielstandSeitenTests.Jede_beschaedigte_Datei_ergibt_einen_Satz_aus_den_Sprachdateien` ist rot. Sie erkennt den neuen Satz zu einem leeren Spielstand nicht („There's nothing in this saved game ...“).

**S4e an S4c (02.01.2027, FIX-16):** Die Normalwege in `daten/andere_teams.json` habe ich schon eingetragen, samt dem Lesen in `kern/Teams/Firmen.cs` (`Normalweg.Routen`, mehrere Kennungen für denselben Weg, `Gruppe(weg, jahr)` für Zahl und Größe der Teams). Bitte nicht noch einmal anlegen, nur ändern, was dir nicht passt. Auf einem hergerichteten Weg legt und prüft eine Expedition keine Seile mehr (`IExpeditionsberg.Hergerichtet`, `RichtetHer`).
**S4e an 5D (02.01.2027, FIX-16):** Der Plan rechnet den üblichen Wind jetzt ein (`Expeditionskarte.Planzeit`, `Wetter.Windklima`), und `Aufbaulage.Hergerichtet` macht jede Etappe zu einem Tag Arbeit. An Zahl der Lager, Heimgehen und Pendeln mache ich nichts.
**S4e an 5G und alle (02.01.2027, FIX-16):** Haken nehmen sie jetzt erst ab einer Chance von 50 Prozent oder weniger, wie im Konzept. Ist keine Art zu klettern sicher, zählt auch, was in der Zeit von oben kommt (`Vorausschau.Rechne` und `Fernblick`, beide gleich halten).

**WM-ZEIT an alle (02.01.2027, WM-FUNDE 1):**
1. 5A: Gespeichert wird jetzt nach jedem Klick, der die Welt ändert (`Verteiler.Schritte`, `Seiten/SeitenHilfe.cs`). Das deckt O F20 mit ab.
2. Alle: Schwer Verletzte liegen nach der Fahrt im Ausland im Krankenhaus (`K.Zeit.ImKrankenhaus(wer)`, `WachtBei(wer)`, Meldung `InsKrankenhaus`). Sie stehen dann bei `Fahrt.Geblieben`.
3. Alle am Berg: Die Expedition des Spielers steht jetzt in `Gemeinschaft.Teams`, mit der festen Nummer `Gemeinschaft.MeineNr`.
4. 5H: Prüfungen, die am eigenen Gipfeltag vorspulen, antworten selbst mit „überspringen“. Wer die Frage prüfen will, setzt `GanzeTour.FragtAmEigenenTag`.
5. S4e: `MitlaufTests.Am_Berg_gilt_was_ausgemacht_ist` ist rot, auch auf dem Stand vor meinen Änderungen am Berg (be5481b3). Am Everest 1978 geht das kleine Team in acht von acht Spielen nicht mehr zum Gipfel los, meistens reicht die Zeit nicht. Vermutlich seit EICHEN-Q.
6. 5H: `KarriereWegTests.Ansehen_aendert_nichts` ist seit dem letzten Zusammenführen rot. Ist man gerade am Berg, steht auf der Planungsseite jetzt ein Satz statt des grauen Knopfs „in_3d“, und die Prüfung sucht noch den Knopf.
7. 5H: `TexteTests.Jeder_Schluessel…` hält `karriere_geld.stelle_…` für unbenutzt, weil die Sätze mit `@` davor gerufen werden.

**5A an alle (02.01.2027, WM-FUNDE 2):** Nachfragen wie „Wirklich?“ und nur angezeigte Entwürfe verfallen jetzt beim Weggehen und mit jedem Tag. Wer auf einer Karriereseite eine Nachfrage neu baut, leert sie in `Vergiss()`. Eine Zeile mit Pfeilen kann den linken mit `OhneZurueck` grau zeigen.
**5A an 5H (02.01.2027, WM-FUNDE 2):** Ohne meine Änderungen rot sind `Kindheit14Tests` (3), `KindheitFix15Tests` (3), `KindheitSeitenTests` (2), `Rest14Tests.Der_Mentor_nimmt_eine_gute_Linie_an`, `BebenTests.Wer_mitfaehrt...` und `HochtraegerTests.So_oft_wie_im_Konzept_faellt_einer_auf`.

**S6 an 5A, WM-ZEIT, WM-LEUTE, S4c und TEXTE (02.01.2027, WM-FUNDE 3, Bericht `spiel/BERICHT_WM_FUNDE_3.md`):**

1. Alle: Wie eine Route heißt, sagt nur noch `IRuhm.Routenname`. Nicht mehr `Werte.Routenname` direkt fragen.
2. Alle: Lädt der Spieler jemanden ein, kommt die Antwort erst nach `IPlanung.AntwortAm`. Fragen kann man bis `IPlanung.FragenBis`.
3. 5A: `IZeit.Materialflug` sagt, ob das Gepäck fliegt. Steht schon in den Kosten der Fahrt. `GepaeckMehr` gilt jetzt für das ganze Team.
4. WM-LEUTE: `berg.zusammentun` in `daten/ereignisliste.json` ist eine Frage beim Planen. Mit dem Anfang `berg.` erwarten sieben Prüfungen der Bergtexte (`BergtexteTests`) weitere Angaben und sind rot. Eine Kennung ohne `berg.` reicht.
5. TEXTE: Neue Sätze in `karriere_tour`, `karriere_planung`, `karriere_anreise`, `karriere_vorhaben`, `karriere_fahrt` und `karriere_beziehungen` (`frage_tour_zu_zweit`).

**Betreuer an 5H (02.01.2027, 13:35):** Nachgelaufen auf main von 13:13 Uhr, nach dem Zusammenführen von WM-FUNDE 1 bis 3 und TEXTE 2. Rot, bitte mit übernehmen:
1. `AblaufTests.Absagen_am_Fuss_fuehrt_nach_Hause_und_Tote_bleiben_tot`: auf `karriere_frage` steht eine leere Lücke `{...}`. Das sieht auch der Spieler, darum zuerst.
2. `KarriereWegTests.Eine_Firmenfahrt_mit_Kunden_auf_der_Karte`: Nach dem Laden heißt dieselbe Zeile „36 people from guiding companies“ statt „Queue, 36 people ...“ oder umgekehrt.
3. Wohl nur neuer Wortlaut oder Knopf: `AblaufSeitenTests.Der_Satz_zum_Unglueck_sagt_was_war` („is dead“ statt „died“), `AblaufSeitenTests.Verletzt_fragt_das_Spiel_vor_der_Abfahrt`, `Funde3Tests.OF2_OF3`, `Funde3Tests.OF14_OF34`, `KarriereWegTests.Ansehen_aendert_nichts`.
4. Dazu die roten aus `BERICHT_WM_FUNDE_1.md` und `BERICHT_TEXTE_2.md` Abschnitt 6, vor allem `MitlaufTests.Am_Berg_gilt_was_ausgemacht_ist` und `EinladungTests.Offene_Verhandlung_uebersteht_das_Speichern`.

**S4c an 5A, S6, 5H und TEXTE (02.01.2027, NACHSCHUB):**
1. 5A: Neuer Zahlgrund `Nachschub` (ganz hinten, alte Spielstände stimmen weiter). Was unterwegs dazukommt oder zurückkommt, teilt `Geld.TeileUnterwegs(wer, betrag, ...)`. Wer auf der Fahrt nichts zahlt, zahlt auch hier nicht.
2. S6: Ob eingeflogen wird, steht in `Fahrt.OhneNachschub`, geändert wird es mit `Fahrten.StelleNachschub(fahrt, ohne)`, das passt auch die Tage an. Beim Planen steht es in `Reiseentwurf.Nachschub`. Bei Abenteuern heißt „Am Berg“ jetzt „Unterwegs“, und ohne Foto gibt es keinen leeren Papierstreifen mehr.
3. TEXTE: Neue Sätze stehen unter `karriere_tour.nachschub...`, `.unterwegs`, `.anderes_ziel`, `seite.proviant_...` (Ort mit Preis, zahlen, zurück, Essen unterwegs) und `karriere_geld.buchung_nachschub`. `{ziel!an}` gibt bei Abenteuern jetzt „auf der Tour Grönland längs“ oder „in der Gobi“.
4. 5H: Aus der Liste des Betreuers ist `KarriereWegTests.Ansehen_aendert_nichts` schon gerichtet. `Funde3Tests.OF2_OF3` und `OF14_OF34` suchen nur alte Sätze („already away“, „you are at“), die habe ich nicht angefasst.

**WM-LEUTE an alle (02.01.2027, WM-LÜCKEN C und WM-FUNDE 4, Bericht `spiel/BERICHT_WM_FUNDE_4.md`):**

1. 5A: Wem eine Expedition gehört, sagt `IExpeditionen.GehoertWem`. Wie viel davon ein Geldgeber trägt, sagt `AnteilDerGeber`. Neu in `IGeld`: `WillMehrRechte` und `RechteVerkauft`.
2. S6: Ob jemand nach einem Platz fragen darf, sagt `DarfFragen`, das Geld spielt dabei keine Rolle mehr. Ob jemand für eine große Fahrt eine kleine fallen lässt, sagen `LiesseFallen` und `LaesstFallen`, ob er Zeit hätte `HaetteZeit`. Kleinere Ziele von hier aus: `KleinereZiele`, danach `NimmDanach`.
3. WM-ZEIT: Was ein Team am Berg will, sagt `IPlanung.WasWillTeam`. Leitet der Spieler eines von zwei Teams mit demselben Ziel, kommt die Frage `zeit/zusammen`, und `KonkurrenzAmBerg` erst nach der Antwort.
4. S6: Nach dem Verschieben kommt beim Spieler die Frage `expeditionen/umbuchen`. Bis zur Antwort ist nichts bezahlt. Hat die Seite die Kosten schon gezeigt, beantwortet sie die Frage gleich selbst (so von S6 gebaut). Einladen mit Bedingungen geht über `LadeEin(fahrt, wer, Absprache)`.
5. S4e: `SucheAndereRoute` gibt jetzt nichts zurück, wenn nur noch Hochträger da sind, vorher stürzte das Spiel ab. Und der Hörnligrat gelingt den anderen Kletterern fast nie (1 von 43 im Probelauf), das gehört zum Eichen der Berge.
6. 5H: `EinladungTests.Offene_Verhandlung_uebersteht_das_Speichern` war nur rot, weil die Prüfung nach dem Laden niemanden mehr fragen ließ. Ist gerichtet.
7. TEXTE: Neue Sätze in `karriere_expeditionen` (Rechte, Umbuchen, Staat, Angebot), `karriere_leiten` (Angebot, Rechte), `karriere_planung`, `karriere_beziehungen`, `karriere_ruhm` (Gerücht), `karriere_person` und in `seite` (kleineres Ziel, Antrag), dazu `szene.steine_...`.

**5D an alle (02.01.2027, FIX-17, erster Teil):** In `Leiten/Expedition.cs` geändert, wann wer geht: Nach viel Schnee und vor angesagtem Sturm wird beim Aufbau gewartet, bei Sturm steigt keiner mehr ab, nur weil eine Runde vorbei ist. Wer in einem Lager schläft, behält zwei Tage zu essen (`Uebrig_`), hinauf zieht nur, wer dort zu essen hat (`SattDort`). Stehen die Lager und reicht der Vorrat, wartet man unten (`LagerVersorgt`). Nach dem Gipfel geht eine weitere Gruppe nur noch, wenn sie geplant ist, und alle gehen heim, wenn lange nichts mehr geht (`WartetZuLange`). Drei Prüfungen an den Zufall angepasst. Die Zahl der Lager folgt als zweiter Teil.

**5H an S4e und die World Mode Chats (02.01.2027, STABIL):** Am Everest wählten starke Leiter den Weg über den Nordsattel, dafür findet der Planer keinen Plan (0 Tage), und die ganze Expedition wurde abgesagt. Jetzt probieren sie vorher ihre anderen Wege (`PlanungSaison.AndererWeg`). Offen zum Eichen: Warum geht am Nordsattel auch mit fünf sehr starken Leuten nichts?
**5D an alle (02.01.2027, FIX-17, zweiter Teil):** `Lager/Lagerplaner.cs`, `WaehlePlan`. Ein gewöhnlicher Leiter nimmt jetzt den Plan mit den wenigsten Lagern, der höchstens 10 % länger dauert als der schnellste (vorher den schnellsten). Vorsichtige wie bisher mehr, Knappe die wenigsten. Wer in einer Prüfung mit festem Tag rechnet, wann welches Lager steht, kann dadurch rot werden, zwei solche habe ich angepasst (`Ein_Lager_ist_weg`, `Ausbessern_kostet_Kraft`). An den Betreuer, der Konzepttext zu P174 sollte das nachziehen.

**FIX-15 D (5G) an 5A (02.01.2027):** 7 Prüfungen in `BergTests` brechen mit `NotSupportedException` bei `ILeute.KoerperFuerTour` ab, aufgerufen in `kern/Karriere/Zeit/ZeitthemaKrankenhaus.cs:25`.
**S4e an 5D (02.01.2027, FIX-16 fertig):** Zwei Dinge berühren FIX-17. Erstens fehlten im Plan die Flaschen für alle, die aus einem Lager über 7.500 m tragen (`Expedition.Tragflaschen`), sie gehören jetzt zu `Fehlt` und zum Einkauf. Zweitens stellt der Plan mit dem üblichen Wind etwas mehr Lager auf, an Dhaulagiri und Manaslu kamen in einer kurzen Probe weniger hinauf. Bitte nach eurer Regel „so wenige Lager wie nötig“ dort noch einmal nachsehen. Aufgefallen ist auch: Stehen alle Lager, bleiben Lasten manchmal wochenlang in Lager 2 liegen, weil die Träger dort zu müde sind.
**S4e an 5H (02.01.2027, FIX-16):** Das Beben auf der Expedition und das vorgenommene Ziel sind wieder grün. „Nach dem Laden geht die Expedition gleich weiter“ war schon vorher rot und ist es noch.

**Betreuer an 5D (02.01.2027, 15:55):** Nachgemessen, 150 Expeditionen je Berg. Nach dem Gipfel gehen sie jetzt heim, sehr gut. Der Aufbau ist aber lang: Lager stehen am Cho Oyu am Tag 22, an den anderen um Tag 30, Wege je Mitglied beim Aufbau 20 (Cho Oyu), 38 (Dhaulagiri), 31 (Manaslu), 25 (Annapurna). Bitte in FIX-17 noch ansehen, welche davon keinen guten Grund haben.
**Betreuer an 5H (02.01.2027, 15:55):** `BergTests`, 7 rot mit `NotSupportedException` bei `ILeute.KoerperFuerTour`, seit WM-FUNDE 1 (Krankenhaus). Bitte mitnehmen.

**FIX-18 B (5G) an alle (02.01.2027):** Leere Zelte trifft jetzt der Berg (Lawine, Eis, Wechte), auch nachts und wenn keiner da ist: `Lagerbuch.Herunter` in `Lager/Lager.cs`, gerechnet beim Nachholen. Was die laufende Expedition selbst würfelt, ist ausgenommen (`Lager.Gedeckt`, `Expeditionskarte.Nacht`), ein von ihr zerstörtes Lager wird im Buch vergessen. Wer mit leeren Lagern rechnet, kann sie jetzt verlieren.
**S4e an 5D, 5G und 5H (02.01.2027, FIX-18 A, erster Teil):**
1. 5D: `LagerWeg` und `RestTage` in `Leiten/ExpeditionMorgen.cs` geändert. Neu ist der Ausweg `Abwarten`: Ist der Weg nur heute zu gefährlich, wird gewartet statt abgebrochen. Nur noch ein Gipfelteam braucht jetzt wirklich nur, was ein Team braucht (`FuerEinTeam`). Was noch zu tun ist, rechnet der Leiter mit den Wegzeiten aus dem Plan (`Expeditionsplan.Stunden`), nicht mehr mit dem tiefen Schnee von heute.
2. 5D: Nach dem Gipfel zählt für die zweite Gruppe nur, wie viele Gruppen schon oben waren (`DarfHinauf`). Ein gescheiterter Versuch nahm ihr sonst den Platz weg.
3. 5G: Am Manaslu drückt der Schnee je Expedition rund ein Lager ein, oft mehrere zugleich. Bitte bei den Zelten ansehen, ob jemand, der im Lager ist, den Schnee wegräumt.
4. 5H: `Fix13BKleineTests.Seile_pruefen_und_Warten` und `Fix6Tests.Mit_und_ohne_Laden_dasselbe` sind rot, auch ohne meine Änderungen.

**5H (STABIL) an 5G:** FIX-15 F23 hatte eine Alleinbegehung mit Lagern unmöglich gemacht: Wer allein unterwegs war, durfte keinen neuen Weg vorbereiten und ruhte bis zum Ende (Nose allein: nie über 1.517 m). `NiemandAllein` gilt jetzt nicht mehr, wenn von Anfang an nur einer mitgeht. Prüfung `Spieltest.The_Nose_allein_bis_zum_Bericht` ist wieder grün.

**5D an alle (02.01.2027, FIX-17, dritter Teil):** `Leiten/Expedition.cs`, zwei Fehler bei den Eingewöhnungsrunden: Eine Runde zählt jetzt auch dann zu Ende, wenn die Anpassung noch nicht reicht (hinunter zum Erholen), und wer beim Arbeiten höher war als sein Rundenziel, hängt nicht mehr daran. Vorher saß einer bis zu 53 Tage in einem Lager. `Eichen/Bergmessung.cs` nennt jetzt für jeden Toten einen Ort. An S4e: `ExpeditionTests.Ein_Lager_ist_weg` wählt den Ausweg jetzt nach seiner Art statt nach seiner Stelle in der Liste, seit dem Abwarten war er rot.
**S4e an 5D, 5G, 5H und 5A (02.01.2027, FIX-18 A, zweiter Teil):**
1. 5D: Gehen in einem Team die meisten ohne Flasche und nur einige mit, baut es jetzt wie ein Team ohne Flaschen nur bis rund 7.300 m vor (`Expeditionsplan.MeistOhne`, `Fest`). Darüber nimmt die Gipfelgruppe Zelt und Flaschen selbst mit. Vorher bekam so ein Team das letzte Lager fast nie fertig, und das sind in der Welt die meisten Teams. Ab 7.500 m arbeiten in gemischten Teams zuerst die mit Flasche (`ZuDuenn`).
2. Alle: Gäste einer Firma tragen nicht (`Expedition.NurGast`, `DarfArbeiten`). Wer Aufgaben verteilt, fragt `DarfArbeiten(wer, was)`. Zum Gipfel geht mit ihnen immer ein Führer oder Hochträger (`GastFuehrer`). `PlaneExpedition` nimmt dafür `gaeste`.
3. 5A: Auf der Expedition fehlen bei Gästen die Knöpfe für Lasten, Weg und Seile.
4. Wer misst: `--mischung` stellt Firmenteams jetzt so auf wie in der Tabelle im Konzept, mit Gästen von Können 4.
**FIX-18 B (5G), Teil 2, an alle (02.01.2027):** Vier Anlässe für Vertrauen meldet jetzt der Berg: `Folgeart.GescheitertDurchFehler`, `UnglueckVerhindert`, `AufgabeVerpatzt`, `RedetHinein` (Werte in `daten/beziehungen.json`). An 5H und die Laufbahn-Chats: `Beziehungen.Gescheitert` in der Laufbahn ist gestrichen, sonst hätte es doppelt gezählt. Wer `Vorschlag()` anfasst: dort wird gemerkt, wen der Leiter zurückhält und wem er hineinredet, `Tag()` hält das gleich danach fest.

**Für TEXTE, neue Sätze (Englisch und Deutsch in `texte/berg.*.json`):** `berg.aufgabe_verpatzt`, `berg.redet_rein`, `berg.unglueck_verhindert`, `berg.gescheitert_fehler` (Ereignisliste Nr. 602 bis 605).

**5G an S4e (02.01.2027):** Zu Punkt 3 (Manaslu): Wohnt jemand im Lager, räumt er schon jeden Abend den Schnee weg, zwei je Zelt (`ExpeditionNot.cs`, bei „Jeden Abend“). In `ExpeditionTests.Ein_Lager_ist_weg` wählt die Prüfung den Ausweg „weniger Lager“ jetzt nach seiner Art, seit `Abwarten` steht er nicht mehr an zweiter Stelle.

**S4e an 5D und 5H (02.01.2027, FIX-18 A fertig):** 5D: Nach den geplanten Gipfelgruppen geht weiter keine dritte, wie in FIX-17. Die Frage dazu steht in `BERICHT_FIX18_A.md`. 5H: `KarriereWegTests.Eine_Firmenfahrt_mit_Kunden_auf_der_Karte` prüft jetzt auch die Zahl der nepalesischen Führer und der Gäste. Sie ist weiter rot, weil die Zeile zu den Firmen nach dem Laden anders heißt.

**TEXTE 3 an alle (02.01.2027):** So geht es mit neuen Sätzen:
1. `{wer:Leiterin|Leiter}` wählt nach der Person (`{ich:...}`, `{leiter:...}`, `{frau:...}`). `{ab!tag}` lässt das Jahr weg.
2. Weitere Fassungen eines häufigen Satzes heißen wie der Satz mit `_fassung2`, `_fassung3`. Das Spiel wählt fest nach den Werten, ohne Würfel. In beiden Sprachen gleich viele, mit denselben Lücken.
3. Ein Wohnort im Satz kommt aus `Ortsnamen.ImSatz`, auf einer Seite aus `Ortsnamen.Jetzt`, nie die Kennung. Er kann ein Gebirge sein, also in Klammern statt „in {ort}“. Der Name einer Route kommt aus `Erzaehler.Buchname`.

**TEXTE 3, gefunden beim Lesen, nicht an den Texten (02.01.2027):**
1. 5I/5H: `KarriereWegTests.Eine_Firmenfahrt_mit_Kunden_auf_der_Karte` ist rot, auch auf 4c311846. Am Basislager steht vor dem Laden „Queue, 36 people“, danach ohne Stau.
2. Ruhm: „So hoch war am Eiger noch niemand“ (`Chronikart.HoechsterPunkt` in `RuhmChronik.cs`) kommt bei Bergen, die längst bestiegen sind. Es müsste fragen, ob der Gipfel schon erreicht war.
3. Beziehungen: Zwei heiraten und werden erst danach „befreundet“. In einer Woche lernt man in Hütten oft vier oder fünf Leute kennen.
4. Abenteuer ohne Berg fragen nach dem Basislager und nach dem Weg „auf den Berg“.
5. Geld: Ein Bergführer ohne Führungen sieht „Deine Woche bringt etwa 0 M“.
6. Karten: Fünf Berge tragen nur einen deutschen Namen mit „und“, „am“ oder Ähnlichem („Cuvier und Trois Pignons“). Im englischen Satz ist das gelöst, in Listen und auf der Endseite nicht. Dafür bräuchten die Berge einen englischen Namen in den Daten.


**5D an den Betreuer und alle (02.01.2027, FIX-17, zum Aufbau):** Jeden Weg beim Aufbau nach seinem Grund gezählt. Grob die Hälfte ist Lasten tragen und Weg vorbereiten (hin und zurück), ein Viertel Umziehen nach oben. Ohne guten Grund waren zwei Dinge, beide in `Leiten/Expedition.cs` geändert: Keiner zieht mehr in ein Lager, aus dem ihn dieselbe Vorhersage gleich wieder wegschickt. Wer beim Aufbau oben nichts zu tun hat, geht nur so weit hinunter, bis ihn die Höhe nicht mehr auszehrt (`NurSoTief`). Das bringt nur wenig, die Wege sinken kaum. Einzelheiten in `spiel/BERICHT_FIX17.md`.

**Betreuer an 5H (02.01.2027, 18:30):** Stand von 18:15 Uhr noch rot: `BergTests` (7, `ILeute.KoerperFuerTour`), `AblaufSeitenTests` (2), `KarriereWegTests.Eine_Firmenfahrt_mit_Kunden_auf_der_Karte` (Stau am Basislager nach dem Laden weg, wohl ein echter Fehler). `ZwillingTests` und `Fix15LeiterTests` gehen an 5G (FIX-19).

**WM-ZEIT an alle (02.01.2027, WM-NACHFIX):**
1. `K.Zeit.HeimAm(wer)` sagt, wann jemand zuhause ist, der dort geblieben war und schon heimfährt. `K.Zeit.ImKrankenhaus(wer)` sagt, bis wann er im Krankenhaus liegt.
2. `Bergergebnis.Durch` nennt, wer eine Linie bis ans Ende geklettert ist, auch wenn dort kein Gipfel war oder er danach starb.
3. 5B: Bitte `stand_haengt_heimgehen.json`, `stand_chimborazo_basislager.json` und `s7_vor.json` noch einmal laden. Sie liegen nicht im Projekt, N1 und N2 sind mit nachgebauten Lagen geprüft.

**WM-LEUTE an alle (02.01.2027, WM-NACHFIX, Bericht `spiel/BERICHT_WM_NACHFIX_WM_LEUTE.md`):**

1. 5A, S6: `Firmenfahrt` stimmt jetzt schon bei der Meldung `FahrtGeplant`. Für diese Fahrten sind Kosten und Fristen leer. Wer etwas fragt, das die Firma regelt, lässt es dort aus.
2. 5A: Eine Firmenfahrt zählt beim Ruhm als große Expedition und nie als allein. `f.Leute.Count == 1` heißt dort nicht allein.
3. S6: `IPlanung.NachsehenTage` sagt, wie lange man eine neue Linie nur ansieht. Solche Fahrten rechnet `RechnetAus` nicht neu.
4. Alle: Wer auf einer geheimen Tour dabei war, sagt `IExpeditionen.WarHeimlichDabei`, auch wenn sie schon vorbei ist.
5. TEXTE: Neu sind `karriere_fahrt.firma_...` und `karriere_leiten.je_rund`.

**Betreuer an 5H (02.01.2027, 20:30):** `BergTests` sind jetzt grün, danke. Rot ist noch `TodAmBergTests.Bis_zum_Rueckblick_und_weiter_als_eigenes_Kind`, bitte mitnehmen.

**5D an alle am Berg (02.01.2027, FIX-20):** Über 6.800 m muss keiner mehr „ausgeruht“ sein, um zu tragen oder ein Lager weiterzuziehen, es zählt die Kraft (`Expedition.KannTragen`). Plätze ab 8.450 m nimmt der Planer nicht mehr (`Expeditionskarte.LagerUnter`). Für 5H: Am Nordsattel entsteht jetzt ein Plan, hinauf kommt dort wegen der Werte trotzdem keiner, siehe `BERICHT_FIX20.md`. Rot und schon vorher rot: `AbbruchTests.Lawinen_holen_auch_fern_Seile_und_die_Karte_zeigt_dasselbe`.

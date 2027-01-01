# Bericht Prüfer 7 (RED5-F), echter Lauf am Prototyp

Die Datei heißt 7F, weil auf `BERICHT_REDPROTO_7.md` schon ein anderer Chat schreibt. Dessen Bericht habe ich nicht gelesen.

## Kurz gesagt

- Drei Funde, alle rund um Speichern und Laden. Zwei sind schwer (ein Spielstand geht kaputt oder verschwindet), einer ist klein.
- Der Auftraggeber hat den zweiten Teil am 1.1. beendet, weil RED5-H den Prototyp prüft. Die vier Listen sind deshalb **nicht fertig**.
- Was unten unter „Verdacht“ steht, ist nicht fertig nachgeprüft.

## Funde

Die Kindheit ist nur erreichbar, wenn „New career“ eingeschaltet ist (`MM_KARRIERE=1`). Funde 1 und 2 treffen so jeden, der sie spielt.

### 1. Speichern beim Anlegen der Kindheitsfigur zerstört den Spielstand (Schwere A, Art 3)

- **Was der Spieler erlebt:** Er beginnt die Kindheit, drückt auf einer der vier Seiten zum Anlegen der Figur im Menü „Save“. Das Spiel meldet, es sei gespeichert. Beim Laden heißt es „The saved game is broken (teams).“ Ein vorher gespeicherter guter Stand der Kindheit ist dabei ersetzt worden und weg, ohne Rückfrage.
- **Nachstellen:** Start, Karriere, Kindheit, Menü, Speichern, Spiel neu starten, Laden. Geht auf allen vier Seiten. `Werkzeug nach anlegen` und `Werkzeug nach alter_stand`.
- **Erwartet:** Der Stand lädt auf derselben Seite, oder Speichern ist dort nicht möglich. **Bekommen:** kaputter Stand.
- **Ursache:** `kern/Seiten/Spiel/Spielwerte.cs` 114. Beim Anlegen gibt es schon ein Team, aber noch ohne Person. Das Laden lehnt jedes leere Team ab.
- **Wo noch:** Beim neuen Bergsteiger in der Einzeltour nicht (dort steht das Team schon, nachgestellt).
- **Vorschlag:** Beim Laden ein leeres Team erlauben, solange eine Figur gerade angelegt wird.

### 2. Eine Einzeltour löscht die gespeicherte Kindheit ohne Rückfrage (Schwere A, Art 3)

- **Was der Spieler erlebt:** Er speichert seine Kindheit, beginnt später eine Einzeltour und geht los. Die Tour speichert von selbst und überschreibt die Kindheit. Sie ist weg, niemand hat gefragt.
- **Nachstellen:** Start, Karriere, Kindheit, viermal Weiter, Speichern. Neu starten, neue Tour, Weiter, Weiter, Los. `Werkzeug nach kindheit_dann_tour`: vorher Datei „Helmut Resch, Berchtesgaden“, nachher nur „Adolf Koller, El Capitan“.
- **Erwartet:** Frage wie bei einer angefangenen Tour, oder eine eigene Datei. **Bekommen:** stilles Ersetzen.
- **Ursache:** `kern/Seiten/SpielkernSeiten.cs` 110 und 136 merken sich nur eine laufende Tour. Eine Kindheit zwischen zwei Touren zählt nicht.
- **Wo noch:** Auch „Save“ von Hand auf den Seiten vor der Tour (gleiche Prüfung). Fund 1 ist derselbe Verlust auf anderem Weg.
- **Vorschlag:** Jede neue Tour und jede neue Laufbahn bekommt eine eigene Datei. Die Funktion dafür gibt es schon (`NeuerSpielstand`), die Startseite benutzt sie nicht.

### 3. Nach dem Laden nennt die Rückfrage zu den Lagern einen falschen Grund (Schwere C, Art 3)

- **Was der Spieler erlebt:** Beim Aufbruch heißt es, die Lagerplätze lägen weiter auseinander, als man an einem Tag schafft. Nach Speichern, Neustart und Laden heißt es bei derselben Frage, es gebe gar keinen Platz für Lager.
- **Nachstellen:** `Werkzeug frage knopf 0 500`, Spiel 67.
- **Erwartet:** derselbe Grund. **Bekommen:** „There is no place for camps on this route.“
- **Ursache:** `kern/Leiten/SpielkernLeiten.cs` 77 und 109. Der Grund (`KeinPlan`) wird nicht gespeichert, nach dem Laden gilt der erste Wert der Liste („kein Platz“).
- **Wo noch:** Nach dem Code auch beim Grund „zu gefährlich“ (nicht nachgestellt). Von 105 geladenen Rückfragen in Einzeltouren wichen 6 ab, alle mit diesem Grund. Von 1047 in Expeditionsläufen keine.
- **Vorschlag:** Den Grund zusammen mit der Frage speichern.
- **Alt:** Das ist Fund 92 aus `RED5_FUNDE.md`, nach dem Laden ist er wieder da.

## Verdacht (nicht fertig geprüft)

1. **Kindheit, nach dem Laden läuft die nächste Tour anders** (Art 3). Spiel 30 im Werkzeug `kgleich`, einmal Laden nach Klick 93 genügt. Beim Start der Tour weichen Höhenglück, Frostglück und Anpassung ab, die Tour dauert anders lang. Ursache offen. Ob der Spieler das merkt, ist nicht geklärt.
2. **Kindheit, nach dem Laden andere Erzählsätze** (Art 3). Spiel 3 in `kgleich`. Sieht aus wie alter Fund 115. Bei den Abenteuern kam das in 507 Spielen nicht mehr vor.
3. **Alter Fund 56 wohl nicht behoben, die Gruppe vergisst den Anführer** (Art 3). Nur im Code gesehen, `kern/Entscheiden/BergtourSpeicher.cs` setzt `Berggruppe.Leiter` beim Laden nicht. Das Prüfskript dazu (`Leiter.cs`) ist geschrieben, aber nicht gelaufen.
4. **Kindheit, Seite zum Zeichnen der Route.** Der automatische Spieler kam in Spiel 1 nach 5000 Klicks nicht zum Ende, ganz ohne Laden. Ob ein Mensch dort festhängen kann, ist nicht untersucht.
5. **Kindheit, Tod des Freundes.** Reine Vermutung, nicht ausprobiert. Seine Nummer könnte in einem Team stehen bleiben und den Spielstand unbrauchbar machen.

## Alte Funde zum Laden nachgesehen

- Nicht behoben: 92 (siehe Fund 3), 56 (siehe Verdacht 3, nur im Code).
- Fund 42 (offene Meldungen fehlen): im Code behoben, die Meldungen werden jetzt gespeichert.
- Neu würfeln durch Laden bei offener Frage: in 26 Spielen kein anderer Verlauf.
- Fund 17 (Route ändern nach dem Laden): Die Abfahrtszeit blieb in 3 von 3 Fällen gleich, der Fehler selbst ist nicht sicher geprüft.
- Alle übrigen alten Funde: nicht geprüft.

## Gleiches Spiel mit und ohne Laden dazwischen

| Art | Spiele | Mal geladen | Unterschiede |
|---|---|---|---|
| Einzeltour | 79 | 982 | 1 (Fund 3) |
| Abenteuer | 507 | 1518 | 0 |
| Expedition | 118 | 314 | 0 |
| Szenen | 102 | 388 | 0 |
| Kindheit | etwa 31 | etwa 140 | Fund 1, Verdacht 1 und 2 |

## Je Art eine Zeile

- **Art 3 und 28 (Speichern):** Funde 1 bis 3. Die Liste aller Angaben ist nicht ausgewertet.
- **Art 3 und 15 (Bilanz):** Kein Fund. Geprüft nur das Heimbringen in der Expedition (6000 Fälle) und das Essen über 6 Nächte.
- **Art 10 und 18 (Grenzwerte):** nicht geprüft.
- **Art 14 (Wer noch da ist):** nicht geprüft.

## Nicht geprüft

- **Speichern:** 2346 Angaben aufgelistet, 2012 an 1418 Haltepunkten verstellt. 532 kamen nach dem Laden richtig zurück. 1282 nicht, darunter auch Regeln und Ausgerechnetes, das gar nicht gespeichert werden muss. Nicht sortiert. Ebenso nicht ausgewertet: 19 Mal scheiterte das Speichern, 50 Mal das Laden, 129 Mal anderes.
- **Grenzwerte:** 6946 Vergleiche aufgelistet, geprüft 0 von 6946.
- **Wer noch da ist:** an diesem Stand nichts geprüft.
- **Neue Teile** (Rettung als Einsatz, Festsitzen, kleine Lawinen, Erdbeben, Abstieg, Alter und Verschleiß, Lagernamen, Aufteilen, mehrere Ziele, Laden mit Rückfrage): nicht gezielt geprüft.

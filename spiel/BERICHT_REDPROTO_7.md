# RED5-H, Prüfer 7 (Zustand), Prototyp

## Kurz gesagt

**Die Prüfung ist nicht vollständig. Nur die Bilanz ist ganz durch, in den drei anderen Listen sind noch viele Zeilen offen.** Am Spiel wurde nichts geändert.

Sechs Fehler sind nachgestellt.

1. In der Kindheit gilt ein erzählter Nebel oder ein erzähltes Gewitter erst richtig, nachdem man gespeichert und geladen hat (Fund 6, neu und am wichtigsten).
2. Teilt sich eine Gruppe, um zu helfen, entsteht Medizin aus nichts (Fund 1).
3. Nach einem Todesfall rechnet das Spiel die Gehzeiten noch mit dem Toten (Fund 5).
4. Die Antwort auf die Frage nach dem Versorgen ist nach dem Laden vergessen (Fund 2).
5. Im Sturm stehen mehr Zelte, als Material da ist (Fund 3).
6. Nach dem Laden fehlt der Satz über die Sturmnacht (Fund 4).

## Wie viel geprüft ist

Alle Zeilen

| Liste | Zeilen | geprüft | Verdacht | offen | gestrichen | gehört nicht dazu |
|---|--:|--:|--:|--:|--:|--:|
| Speichern | 2368 | 1375 | 27 | 369 | 0 | 597 |
| Bilanz | 394 | 394 | 0 | 0 | 0 | 0 |
| Wer noch da ist | 3617 | 689 | 5 | 2923 | 0 | 0 |
| Grenzwerte | 7027 | 2307 | 0 | 1351 | 3369 | 0 |

Nur die wichtigen Zeilen (Leben, Leute, Beziehungen, Geld, Essen, Sauerstoff, alles Angezeigte)

| Liste | Zeilen | geprüft | Verdacht | offen | gestrichen | gehört nicht dazu |
|---|--:|--:|--:|--:|--:|--:|
| Speichern | 1136 | 801 | 16 | 181 | 0 | 138 |
| Bilanz | 394 | 394 | 0 | 0 | 0 | 0 |
| Wer noch da ist | 2488 | 496 | 5 | 1987 | 0 | 0 |
| Grenzwerte | 5328 | 1165 | 0 | 794 | 3369 | 0 |

Was „geprüft“ hier heißt

- **Speichern** Das Feld wurde verändert oder beim Spielen beobachtet, gespeichert, geladen und verglichen. Bei 753 Feldern ging ein erfundener Wert beim Laden verloren, die echten Werte aus den Testspielen kamen aber immer gleich zurück (teils nur ein oder zweimal verglichen). 176 reine Zwischenrechnungen sind nur über Spiele mit und ohne Laden auf Tour und im Abenteuer beurteilt. Bei einer davon war das Urteil falsch (Fund 6, dort in der Kindheit).
- **Bilanz** Geprüft je Funktion, nicht je einzelner Programmzeile.
- **Wer noch da ist** Die Stelle lief mit einem Toten oder Entfernten, ohne Absturz, und sie siebt ihn aus oder die Zeile wurde angesehen. 450 Stellen, deren Liste schon vorher gesiebt wird und bei denen nie ein Toter ankam, zählen als offen.
- **Grenzwerte** Beide Antworten (ja und nein) kamen vor, ohne Absturz. Ob die Richtung stimmt, ist nicht für jede Zeile einzeln angesehen.
- **Von Hand hergestellt** wurde nur bei der Bilanz. Bei den anderen drei Listen heißt „offen“, dass die Lage in den Testspielen nicht vorkam und nicht eigens gebaut wurde. Nachtrag Punkt 3 ist dort also nicht erfüllt.

Zusätzliche Testläufe von gut anderthalb Stunden haben nur noch 27 Zeilen bei „Wer noch da ist“ und 57 bei den Grenzwerten geschlossen. Mehr Zufallsläufe helfen also kaum noch.

In den Läufen mit künstlich verstellten Werten gab es Abstürze, die nur durch die Verstellung entstehen (aus der Mannschaftsliste gestrichene Person, Ödem ohne Leiden, verstellte Spielregel). Sie sind kein Fund.

## Alte Funde

**Behoben und nachgeprüft** 7, 8, 17, 18, 41, 42, 43, 44, 45, 56, 57, 59, 60, 61, 105, 106, 114, 115, 116, 117, 118, F129.

**Nicht behoben**

- **58** Auf einzelnen Touren werden Fixseil und Steigklemmen mitgepackt, obwohl man sie dort nicht benutzen kann (`Werkzeug.dll seil 200`, 269 Wegstücke, 0 gelegt). Vorschlag, sie nicht einzupacken.

## Fragen an den Auftraggeber

- **Was soll mit den offenen Zeilen geschehen?** Mein Vorschlag ist ein eigener Folgeauftrag, der sie von Hand nachstellt, zuerst „Wer noch da ist“, weil dort schon ein Fund liegt.
- **Fixseile in der Expedition kosten nichts.** Im Lager zählen die 15 kg Seil als Material, beim Legen wird nichts abgezogen. Vorschlag, so lassen.

Die Listen mit dem Ergebnis je Zeile liegen in `spiel/redproto7/ergebnisse/listen/`, die Werkzeuge in `spiel/redproto7/`. `Werkzeug.dll` wird mit `dotnet build -c Release spiel/redproto7/lauf` gebaut.

---

## Funde

### 1. Medizin entsteht aus nichts, wenn sich eine Gruppe zum Helfen teilt
- **Art** 3 (Bilanz), Schwere B
- **Was der Spieler erlebt** Die Gruppe hat keine Medizin mehr. Ein Teil geht helfen (kein leichter Weg). Danach hat jeder Helfer wieder eine.
- **Nachstellen** `Werkzeug.dll medizin 18`: 3 von 3 Fällen mit Vorrat 0 gehen auf 1.
- **Erwartet** 0 bleibt 0. **Bekommen** 1 je Helfer.
- **Ursache** `kern/Notfall/BergtourEinsatz.cs` GehHin setzt die Medizin der neuen Gruppe und ruft dann `Beginne`, und `kern/Entscheiden/Bergtour.cs` Beginne füllt 0 wieder auf.
- **Wo noch** Rückweg in derselben Datei (Zeile 123), nur Verdacht.
- **Vorschlag** Aufgefüllt wird nur beim Aufbruch zur Tour, nicht beim Teilen.

### 2. Antwort auf „versorgen“ geht beim Speichern verloren
- **Art** 3 (Speichern), Schwere B
- **Was der Spieler erlebt** Er antwortet auf die Frage, speichert, lädt, und wird noch einmal gefragt.
- **Nachstellen** `Werkzeug.dll notlade 240` und `270`: „ohne versorgen“ 10 von 10, „versorgen“ 3 von 3 erneut gefragt (etwa Spiel 8 und 29).
- **Erwartet** Antwort bleibt. **Bekommen** Frage steht wieder da.
- **Ursache** `Versorgt1` in `kern/Notfall/Notlage.cs` steht nicht im Spielstand.
- **Wo noch** Die anderen beiden Notfallfragen (Schutz, Zurück) sind in Ordnung.
- **Vorschlag** Feld mitspeichern.

### 3. Im Sturm stehen mehr Zeltplätze, als Material im Lager ist
- **Art** 3 (Bilanz), Schwere C
- **Nachstellen** `Werkzeug.dll zelte 150`: Spiel 0, Tag 22, Lager 2: 11 Zelte (22 Plätze), 51 kg Material (reicht für 12), 21 Leute. Bei `zelte 300`: 15 von 1929 Lagertagen.
- **Ursache** `kern/Leiten/Expeditionskarte.cs` Nacht() stellt Zelte nach Kopfzahl auf, ohne auf das Material zu sehen.
- **Vorschlag** Höchstens so viele, wie das Material trägt.

### 4. Nach dem Laden fehlt der Satz über die Sturmnacht
- **Art** 3 (Speichern), Schwere C
- **Was der Spieler erlebt** Am Morgen steht da, wer das Zelt gehalten hat. Nach Speichern und Laden fehlt der Satz.
- **Nachstellen** `Werkzeug.dll natur knopf 12 1 9 aus.tsv 450`, Haltepunkt 226.
- **Ursache** `Expedition.Sturmnacht` (`kern/Leiten/ExpeditionNot.cs`) steht nicht im Spielstand.
- **Vorschlag** Feld mitspeichern.

### 5. Ein Toter klettert beim Planen der Zeiten noch mit
- **Art** 14 (Wer noch da ist), Schwere B
- **Was der Spieler erlebt** Nach einem Todesfall sind die angesagten Gehzeiten falsch, mal viel zu kurz, mal zu lang. Beispiel zu zweit: angesagt 21 Stunden hinauf, ohne den Toten gerechnet wären es 61.
- **Nachstellen** `Werkzeug.dll totplan 40`: in 31 von 31 Gruppen ändert der Tote die Zeit. `totplan2 150 szenen` und `totplan2 60 knopf`: Das Spiel rechnet selbst neue Pläne, in allen 8 steht der Tote (etwa Szenen-Spiel 99, Knopf-Spiel 39).
- **Erwartet** Gerechnet wird mit denen, die leben. **Bekommen** Der Tote zählt als Seilpartner und mit seinem Tempo.
- **Ursache** `kern/Entscheiden/Bergtour.cs` Reihe() nimmt `g.Leute` statt der Lebenden. Das Gehen selbst nimmt nur Lebende.
- **Wo noch** `BergtourEntscheiden.cs:416` (Zählt die Seile auch der Toten), nur Verdacht.
- **Vorschlag** In Reihe() nur die Lebenden.

### 6. Erzählter Nebel und erzähltes Gewitter wirken erst nach Speichern und Laden
- **Art** 3 (Speichern), Schwere B
- **Was der Spieler erlebt** Kindheit, Tour mit dem Mentor mit 14. Die Seite sagt, der Nebel ist da, aber gegangen wird wie bei klarer Sicht. Speichert und lädt er danach, zählt der Nebel, und die Tour läuft anders weiter.
- **Nachstellen** `Werkzeug.dll kindgezielt 9 "Nothing but grey"`: Ohne Laden endet die Tour normal, mit einmal Laden auf dieser Seite hat Peter Almer statt einer leichten eine mittelschwere Wunde. `Werkzeug.dll kindspur 2 "Towers of cloud"`: Beim Gewitter werden nach dem Laden 4 Würfel mehr gezogen. Bei 81 einzelnen Ladepunkten in drei Spielen liefen 8 anders, alle nach Nebel oder Gewitter (`kindjede 9`, `kindwuerfel 2 3`, `kindwuerfel 32 3`).
- **Erwartet** Mit und ohne Laden dasselbe Spiel, der Nebel zählt sofort.
- **Bekommen** Bis zum Laden rechnet das Spiel mit dem alten Wetter.
- **Ursache** `kern/Karriere/Leute/Kindheit/Lehrtour.cs:119-120` setzt Nebel und Gewitter und verwirft nur die Vorausschau. Das gemerkte Wetter in `kern/Bewegung/Verhaeltnisse.cs:39` bleibt stehen.
- **Wo noch** Beide Stellen, an denen die Geschichte das Wetter setzt (Nebel und Gewitter), sind nachgestellt.
- **Vorschlag** Beim Setzen auch das gemerkte Wetter verwerfen. Gegenprobe in einer Wegwerfkopie, danach liefen die Spiele mit und ohne Laden gleich. **Achtung**, dann bekommt Peter Almer in Spiel 9 auch ohne Laden die mittelschwere Wunde, und der Prüflauf des Spiels verlangt für diese Tour höchstens leicht. Das muss mit angesehen werden.

## Verdacht

Nicht als Fund nachgestellt.

- Kindheit, `ganze-kindheit --ab 53 --zahl 1` wird nie fertig. Der Mentor lehnt die gezeichnete Linie immer wieder als viel zu schwer ab (`SpielwerteKindheit.cs:258`, `BergansichtLinien.cs:302`).
- Ist die 3D Ansicht beim Klick auf „The ledge is gone“ nicht offen, fällt die Lektion zum Neuzeichnen ohne Hinweis weg (`Lehrtour.cs:132`). Nur mit dem Werkzeug nachgestellt.
- Bei der Suche zählen Vorräte und Biwaksack eines Toten mit (`Notfall/BergtourSuche.cs:93`).
- Tote zählen mit, wenn es um Funk und Wetterbericht geht (`Entscheiden/BergtourTempo.cs:70`).
- 27 gemerkte Werte sind nach dem Laden anders, ohne dass eine Folge beobachtet wurde (Liste `speichern.tsv`, Ergebnis Verdacht).

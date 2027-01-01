# RED5-H, Prüfer 7 (Zustand), Prototyp

**ZWISCHENSTAND. Noch nicht abgegeben, die Zahlen zu den Listen folgen.**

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

## Fragen an den Auftraggeber
- **Fixseile in der Expedition kosten nichts.** Im Lager zählen die 15 kg Seil als Material, beim Legen wird nichts abgezogen. Vorschlag: so lassen.

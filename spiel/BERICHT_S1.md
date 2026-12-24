# Bericht S1, Welt am Berg

Stand 24.12.2026, Zwischenstand. Auftrag in `spiel/AUFTRAG_S1.md`.

| Paket | Stand |
|---|---|
| S1.1 Gelände | fertig |
| S1.2 Jahr und Stand der Welt | fertig |
| S1.3 Wetter | fertig |
| S1.4 Eigene Karte | offen |

## S1.1 Gelände, für die Oberfläche (S6)

- `Spielkern.Starte()` liest nur noch `daten/` und die Liste der Gegenden. Eine Gegend wird erst geladen, wenn man sie auswählt, mit `Spielkern.Betrete(ordner)`. Die Auswahl steht in `Spielkern.Gegenden` (Name, Ordner, Zahl der Felder und Routen, und ob sie auf dem Rechner liegt).
- Danach steht alles in `Spielkern.Gelaende`: Angaben je Feld, `Nachbarn(feld)`, `Route(kennung)`, `RoutenAmZiel(berg)`, `RoutenAmFeld(feld)`, `PlatzInRoute`, `AbschnittAn`, `OrteAmFeld`, `OrteInDerNaehe`, `FelderInDerNaehe`, `Gipfel`, `WandVon(feld)`, `WandNachKurz`.
- Vor der Auswahl sind `Massiv` und `Gelaende` leer. Die leere Seite aus S0 zeigt dann 0 Felder.

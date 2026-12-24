# Bericht RED-C, Runde 2: Fehler im Code von S4 und S5

Geprüft ist der feste Stand `b38cdf39`. Am Spiel, an den Daten und am Konzept ist nichts geändert. Alle Funde unter A, B und C sind wirklich ausgelöst, die eigenen Prüfprogramme liegen außerhalb des Projekts. **Zwischenstand, die Verdrehungen und einige Läufe fehlen noch.**

## Bisher sicher

1. **Wer einem anderen Team hilft, dessen Spiel ist vorbei.** Sagt der Spieler Ja, endet die Tour in den Szenen sofort, und im Bericht steht zum Beispiel „umgekehrt und heil unten“. In Wirklichkeit ist die Gruppe noch am Berg (`Szenen/Szenenfolge.cs:55` und `:89`).
2. **Ausweg „Weniger Lager“, danach falscher Gipfel.** Die Strecke zwischen den Lagern wird nicht neu eingeteilt. Am Everest endete der Gipfelgang bei 7.933 m und zählte als Gipfel, der Berg hat 8.831 m (`Leiten/ExpeditionMorgen.cs:108`).
3. **Spielstand, der sich nicht mehr laden lässt.** Geht eine geteilte Gruppe zu den anderen zurück, um zu helfen, bleibt ihr alter Führer eingetragen, obwohl niemand mehr in ihr ist (`Notfall/BergtourNotfall.cs:198`, `Entscheiden/BergtourSpeicher.cs:92`).
4. **Tod ohne Eintrag.** Stirbt jemand, während die Gruppe ihr Lager für die Nacht baut, steht das nirgends (`Entscheiden/BergtourGehen.cs:208`).
5. **Sauerstoff vermehrt sich.** Wird ein Gipfelgang abgesagt, kommen die Flaschen zurück ins Lager und bleiben zugleich voll am Körper (`Leiten/ExpeditionTag.cs:168` und `:180`).

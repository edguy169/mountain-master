# RED5, Prüfer 4 (Gleichheit), Arten 1, 2, 9 und 17

Stand: Zwischenbericht 1. Geprüfter Stand: Zweig red5, Commit 6e7076e. Am Spiel wurde nichts geändert, Prüfskripte liegen in spiel/red5/b/.

## Kurz für den Auftraggeber

1. An großen Wänden und hohen Bergen spielt das Spiel nach anderen Regeln, sobald deine Figur dabei ist. Wer die Tour bis zum Ende überspringt, kommt mit derselben Seilschaft bis zu dreimal so oft oben an wie ohne Spielerfigur.
2. Deine Figur wird nie schneeblind. Sie bekommt nur den Satz, dass die Brille fehlt, und sonst passiert nichts.

## Funde

### F1 (Art 1, Schwere A) Mit Spielerfigur fällt das Übernachten und das Umkehren nach dem ersten Tag weg

**Was der Spieler erlebt.** Bei „ganz überspringen“ soll seine Figur entscheiden wie alle anderen. Tatsächlich schläft eine Seilschaft mit ihm nicht von allein in der Wand, rechnet auch nie die Prüfung „wir haben nicht einmal die Hälfte geschafft, wir kehren um“, und plant an hohen Bergen keine Nächte.

**Nachstellen.**
    export MM_KARTEN=<Karten>
    spiel/red5/b/gleich_bauen.sh
    dotnet /home/claude/work/g/bin/Gleich.dll spur "The Nose 1963" 6 3 1
Saat 1, drei Leute, Stufe 6: mit Spieler oben nach 172,5 Stunden, ohne Spieler Umkehr und unten nach 13,8 Stunden.

**Messung,** je 200 Paare (gleiche Leute, gleiche Saat, Spielweise ganz überspringen): `dotnet .../Gleich.dll tour 200 "<Tour>" 2`

| Tour, Stufe, Leute | oben mit Spieler | oben ohne | Tote mit | Tote ohne | Ausgang verschieden |
|---|---|---|---|---|---|
| Nose 1963, 6, 2 | 117 | 130 | 1 | 1 | 55 |
| Nose 1963, 4, 2 | 0 | 0 | 3 | 1 | 2 |
| Nose 1963, 6, 3 | 107 | 34 | 0 | 0 | 103 |
| Nose 1975, 6, 2 | 164 | 109 | 1 | 1 | 95 |
| Nose 1975, 4, 2 | 35 | 30 | 3 | 0 | 25 |
| Nose 1975, 6, 3 | 173 | 72 | 0 | 0 | 111 |
| Eiger Nordwand, 6, 2 | 9 | 11 | 19 | 22 | 9 |
| Eiger Nordwand, 4, 2 | 0 | 0 | 9 | 10 | 1 |
| Eiger Nordwand, 6, 3 | 2 | 2 | 27 | 30 | 5 |
| Eiger Westflanke, alle drei | 115, 0, 117 | 115, 0, 117 | 2, 0, 1 | 2, 0, 1 | 0 |

**Erwartet.** Konzept, Abschnitt Überspringen: „Es gelten dieselben Regeln“ und der Kletterer entscheidet wie alle anderen.

**Ursache, gemessen.** spiel/kern/Entscheiden/BergtourSchlafen.cs Zeile 82 (`leute.Any(l => l.Spieler)` in SchlaeftImFels) und Zeile 17 (dasselbe in PlaneNaechte). Gegenprobe: In einer Kopie ist jede Stelle, die nach dem Spieler fragt, einzeln abschaltbar (spiel/red5/b/stellen_bauen.sh). Mit Zeile 82 abgeschaltet sind alle Läufe an der Nose 1963 gleich (je 6 Paare). Mit Zeile 17 abgeschaltet sind alle Läufe an der Matterhorn Nordwand gleich (je 4 Paare). Mit beiden sind es am Peutereygrat 23 von 24 (ein Rest, Ursache offen).

**Wo noch.** Dieselbe Bauart (Regel fällt weg, weil ein Spieler in der Gruppe ist) in Leiten/ExpeditionTag.cs:318 und Leiten/SpielkernSpaehen.cs:37. Noch nicht gemessen.

**Vorschlag.** An beiden Stellen nicht „ist ein Spieler dabei“ fragen, sondern „wird der Spieler hier wirklich gefragt“ (FragtSpieler). Beim Überspringen gilt dann für alle dasselbe.

### F2 (Art 1, Schwere A) Die Spielerfigur wird ohne Brille nie schneeblind

**Was der Spieler erlebt.** Er verliert die Brille, liest „Die Sonne steht auf dem Schnee, und man hat keine Brille“ und merkt danach nie etwas davon.

**Nachstellen.** `dotnet .../Gleich.dll brille 30` (erste Figur ohne Brille, dieselbe Saat einmal als Spieler, einmal als anderer).

| Tour (je 30) | schneeblind als Spieler | schneeblind als anderer | Warnsatz beim Spieler |
|---|---|---|---|
| Eiger Westflanke | 0 | 21 | 24 |
| Mont Blanc Peuterey | 0 | 4 | 29 |
| Matterhorn Nordwand | 0 | 0 | 29 |
| Eiger Nordwand | 0 | 0 | 1 |

**Erwartet.** Konzept, Tabelle Schneeblindheit: nur ohne Brille in der Sonne, nach 5 Stunden brennen die Augen. Gilt für jeden.

**Ursache.** spiel/kern/Entscheiden/BergtourHelfen.cs Zeile 86: die Wirkung (`_k.OhneBrille`) steht hinter `if (!m.Spieler)`. Eine andere Stelle, die Schneeblindheit setzt, gibt es nicht (gesucht nach OhneBrille und Zustandsart.Schneeblind).

**Wo noch.** OhneBrille hat nur diesen einen Aufrufer. In Expedition und Abenteuer ruft ihn niemand auf (dort also auch nicht für die anderen).

**Vorschlag.** Die Wirkung für alle rechnen, der Satz bleibt zusätzlich beim Spieler.

## Stand je Art

| Art | Stand |
|---|---|
| 1 Sonderweg | Bergtour gemessen (F1, F2). Expedition und Abenteuer offen |
| 2 Nur an einer Stelle repariert | offen |
| 9 Anzeige passt nicht zur Rechnung | offen |
| 17 Falsche Reihenfolge | offen |

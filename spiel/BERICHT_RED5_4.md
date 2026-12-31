# RED5, Prüfer 4 (Gleichheit), Arten 1, 2, 9 und 17

Stand: Zwischenbericht 2. Geprüfter Stand: Zweig red5, Commit 6e7076e. Am Spiel wurde nichts geändert, Prüfskripte liegen in spiel/red5/b/.

## Kurz für den Auftraggeber

1. An großen Wänden und hohen Bergen spielt das Spiel nach anderen Regeln, sobald deine Figur dabei ist. Wer die Tour bis zum Ende überspringt, kommt mit derselben Seilschaft bis zu dreimal so oft oben an wie ohne Spielerfigur.
2. Deine Figur wird nie schneeblind. Sie bekommt nur den Satz, dass die Brille fehlt, und sonst passiert nichts.
3. In der Expedition dreht deine Figur beim Gipfelgang nie von selbst um und wird auch nicht gewarnt. Am Everest ohne Flaschen stirbt sie dadurch als Mitglied in 10 von 80 Läufen, als anderer Kletterer nur in 2.
4. Als Mitglied wirst du in der Expedition nie gefragt, ob du heimgehen oder weitermachen willst.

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

### F3 (Art 1, Schwere A) Die Spielerfigur dreht beim Gipfelgang nie um und sieht die Einschätzung nicht

**Was der Spieler erlebt.** Andere kehren um, wenn die Kraft nicht mehr für den Rückweg reicht. Seine Figur steigt weiter, ohne Frage und ohne Warnung.

**Nachstellen.**
    export MM_KARTEN=<Karten>; export JAHR=1980
    spiel/red5/b/stellen_bauen.sh /home/claude/work/s2
    dotnet /home/claude/work/s2/bin/Gleich.dll exp 80 2 0              (wie das Spiel ist)
    AUS=90 dotnet /home/claude/work/s2/bin/Gleich.dll exp 80 2 0       (mit abgeschalteter Spielerabfrage)
Everest, 4 Kletterer, keine Träger, Können 8, ohne Flaschen.

**Messung,** je 80 Läufe mit denselben Saaten. "Figur 2" ist die Figur, die im Fall "Mitglied" der Spieler ist.

| Fall | Gipfel | Tote | Figur 2 tot | gleich wie ohne Spieler |
|---|---|---|---|---|
| kein Spieler | 17 | 17 | 2 | 80 |
| Spieler Mitglied, wie das Spiel ist | 23 | 29 | 10 | 68 |
| Spieler Leiter, wie das Spiel ist | 24 | 22 | (nicht der Spieler) | 62 |
| Spieler Mitglied, Stelle 90 aus | 17 | 20 | 5 | 77 |
| Spieler Leiter, Stelle 90 aus | 17 | 18 | (nicht der Spieler) | 75 |

Der Rest von 5 gegen 2 kommt aus anderen Stellen, darunter F4.

**Erwartet.** Konzept Zeilen 8391 bis 8397: jeder schätzt beim Gipfelgang, ob es noch für den Rückweg reicht. "Der Spieler bekommt dieselbe Einschätzung zu sehen und darf sie ignorieren."

**Ursache, gemessen.** spiel/kern/Leiten/ExpeditionTag.cs Zeile 282 (`!Von(p.Nummer).M.Spieler &&` in der Liste `knapp`). Eine Frage oder ein Text mit der Einschätzung kommt dafür nirgends vor (gesucht in den Expeditionstexten).

**Wo noch.** ExpeditionTag.cs:322 und SpielkernLeiten.cs:81: mit Spieler gibt es nie die schnelle Art für den Gipfeltrupp und nie den schnellen Plan (Verdacht, der schnelle Zug kommt in nur 2 von 100 Läufen vor).

**Vorschlag.** Dem Spieler die Einschätzung als Frage zeigen (umkehren oder weiter). Wird er nicht gefragt (überspringen), entscheidet seine Figur wie alle anderen.

### F4 (Art 1, Schwere B) Als Mitglied wird der Spieler nie gefragt, ob er heimgeht oder weitermacht

**Was der Spieler erlebt.** Andere gehen heim, wenn sie genug haben, oder steigen nach einem Todesfall aus. Er bleibt immer dabei, ohne Knopf dafür.

**Nachstellen.** `JAHR=1980 AUS=alle dotnet .../Gleich.dll expdiff 2 1 1,27,28,31,36,37`: alle sechs Saaten laufen wie ohne Spieler. Mit `AUS=90` allein werden 27, 31, 36 und 37 gleich, 1 und 28 erst mit den Stellen 34 bis 44.

**Erwartet.** Der Spieler trifft diese Wahl selbst.

**Ursache.** spiel/kern/Leiten/ExpeditionMorgen.cs Zeilen 59 und 121 (`!x.M.Spieler`). Die passenden Wege GehHeim, MeldetSich und LehntAb ruft niemand auf (siehe BERICHT_RED5_2.md, F2).

**Wo noch.** Dieselbe Art (Spieler wird ausgenommen, eine Frage fehlt) siehe die Einteilung unten.

**Vorschlag.** Beide Momente als Frage an den Spieler.

## Einteilung aller Stellen, die nach dem Spieler fragen

76 Stellen im Rechenkern (ohne Karriere, Kindheit und Anzeige), Liste mit Datei und Zeile in spiel/red5/b/spielerstellen.tsv. Gemessen sind nur die mit Fundnummer, die anderen sind gelesen.

| Einteilung | Zahl |
|---|---|
| nur Frage stellen oder Anzeige | 18 |
| Spieler wählt selbst statt seines Charakters | 38 |
| rechnet anders, als Sicht des Spielers erklärbar | 6 |
| rechnet anders, Fund (F1, F2) | 4 |
| rechnet anders, Verdacht (Stelle 52: erfährt im selben Lager mehr) | 1 |
| Regel fällt weg (F3, F4, schnelle Art) | 7 |
| hängt an "Selbst einteilen", das nie an ist | 2 |

## Expedition im Vergleich (Art 1)

Everest, gleiche Saat ohne Spieler, als Mitglied und als Leiter, Jahr 1963.

| Fall | Läufe | Gipfel ohne / Mitglied / Leiter | Tote ohne / Mitglied / Leiter | gleich Mitglied / Leiter |
|---|---|---|---|---|
| 12 Kletterer, 20 Träger, mit Flaschen | 50 | 28 / 28 / 30 | 15 / 15 / 17 | 49 / 39 |
| 8 Kletterer, 4 Träger, mit Flaschen | 30 | 0 / 0 / 0 | 2 / 2 / 3 | 29 / 19 |
| 4 Kletterer ohne Flaschen (Wahl für alle gleich, AUS=61) | 40 | 26 / 26 / 26 | 2 / 2 / 2 | 40 / 30 |

Die Unterschiede beim Leiter kommen aus den Fragen, die die Probe immer gleich beantwortet (Lager: erster Weg). 1963 greift F3 kaum, 1980 deutlich.

## Stand je Art

| Art | Stand |
|---|---|
| 1 Sonderweg | Bergtour gemessen (F1, F2), Expedition gemessen (F3, F4), alle Stellen eingeteilt. Abenteuer offen |
| 2 Nur an einer Stelle repariert | offen |
| 9 Anzeige passt nicht zur Rechnung | offen |
| 17 Falsche Reihenfolge | offen |

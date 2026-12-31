# RED5, Prüfer 4 (Gleichheit), Arten 1, 2, 9 und 17

Stand: Schlussbericht, alle Punkte 5 bis 8 bearbeitet. Geprüfter Stand: Zweig red5, Commit 6e7076e. Am Spiel wurde nichts geändert, Prüfskripte liegen in spiel/red5/b/.

## Kurz für den Auftraggeber

1. **Am schwersten:** Stehen drei oder mehr Gruppen an derselben engen Stelle, stellen sich die Wartenden immer wieder hintereinander an und keine geht los. Von drei gleich starken Teams kommt dann nur das erste hinauf (10 von 30 statt 30 von 30). Das kann auch deine Gruppe treffen.
2. An großen Wänden und hohen Bergen spielt das Spiel nach anderen Regeln, sobald deine Figur dabei ist. Wer die Tour bis zum Ende überspringt, kommt mit derselben Seilschaft bis zu dreimal so oft oben an wie ohne Spielerfigur.
3. Deine Figur wird nie schneeblind. Sie bekommt nur den Satz, dass die Brille fehlt, und sonst passiert nichts.
4. In der Expedition dreht deine Figur beim Gipfelgang nie von selbst um und wird auch nicht gewarnt. Am Everest ohne Flaschen stirbt sie dadurch als Mitglied in 10 von 80 Läufen, als anderer Kletterer nur in 2.
5. Im Abenteuer kann deine Gruppe viel früher Hilfe rufen als eine Gruppe ohne dich. In 400 gleichen Läufen starben ohne dich 30 Leute, mit dir 6.
6. Als Mitglied wirst du in der Expedition nie gefragt, ob du heimgehen oder weitermachen willst.
7. Die Schneebrille und die Handschuhe kann man nur auf einer Bergtour verlieren. In Expeditionen und Abenteuern wird deshalb nie jemand schneeblind.
8. In der Expedition steht oft "Das dauert noch ungefähr 1 Tag" oder 2 oder 3. In 25 von 59 Fällen dauerte es mehr als doppelt so lang, einmal 21 statt 3 Tage. Die Zeiten bis zum Gipfel am Berg und im Abenteuer passen dagegen meistens.
9. Wenn sich eine Gruppe teilt, stehen manche Meldungen mit einer früheren Uhrzeit hinter späteren.

10. Ist die ausgemachte Zeit zum Umkehren da, rät das Spiel deiner Figur zum Weitergehen, obwohl sie beim Überspringen umkehren würde. Am Eiger über die Westflanke führt das in 200 Touren zu 7 statt 2 Toten.

Die Reihenfolge der Leute in der Liste ändert am Gesamtergebnis nichts.

## Funde

### F8 (Art 17 und 18, Schwere A) Ab zwei Wartenden kommt an der engen Stelle keiner mehr los

**Was der Spieler erlebt.** Er schickt weitere Teams auf seine Route. Die Gruppen stehen stundenlang an derselben Stelle, oft mehr als einen Tag, bei voller Kraft, und kehren dann um. Geht der Spieler selbst 20 Minuten nach zwei anderen Teams los, hängt er auch fest.

**Nachstellen.** Gleich.dll aus `./stellen_bauen.sh` (spiel/red5/b), Karte Eiger, 1966, Saat 9 bis 18, gutes Wetter am Starttag, je 2 Leute, 4 Tage lang gerechnet.

| Lauf | Gruppen oben | mehr als 6 Stunden an einer Stelle |
|---|---|---|
| `teamzahl 10 Mittellegi 7`, 1 Team | 10 von 10 | 0 |
| 2 Teams gleichzeitig | 20 von 20 | 0 |
| 3 Teams gleichzeitig | 10 von 30 | 20 |
| 4 Teams gleichzeitig | 10 von 40 | 30 |
| 3 Teams, je 20 Minuten Abstand | 16 von 30 | 16 |
| `teammenue 10 Mittellegi`, 3 Teams mit den Startzeiten, die das Spiel selbst vergibt (alle 03:30) | 10 von 30 | 20 |
| `teammenue 10 Westflanke`, 3 gleich starke | 10 von 30 | 20 |
| `teammenue 10 Westflanke`, Stärke 6, 7, 8 (Start 02:00, 04:00, 05:00) | 18 von 30 | 20 |
| `teamspieler 10 Mittellegi 0.33`, Spieler 20 Minuten nach 2 Teams | Spieler 1 von 10 (allein oder nach 1 Team 10 von 10) | Spieler 10 |

`teamspur 0 Mittellegi 7 4` mit `SCHRITTE=2`: Das zweite Team steht vom 01.07. 03:29 bis 02.07. 05:23 an Stelle 0, wartet immer wieder rund 86 Minuten, hat volle Kraft und geht dann hinunter.

**Erwartet.** Konzept Zeile 15206: "An einer Engstelle geht zuerst, wer zuerst da ist." Zeile 10472: Sie warten, das kostet Zeit. Also warten, bis die vordere Gruppe durch ist, und dann gehen.

**Ursache, gegengeprüft.** spiel/kern/Teams/Gemeinschaft.cs, `Besetzt`: Wer wartet, bekommt einen Platz in der Schlange (`_reserviert`). Beim nächsten Nachsehen zählt er auch die Plätze derer mit, die sich nach ihm angestellt haben, und wartet hinter ihnen. Die tun dasselbe. In einer Kopie ohne diese Zeile: `teammenue` Mittellegi 3 gleiche Teams 30 von 30 statt 10, Westflanke 30 statt 10, kein Warten über 6 Stunden mehr. (Die Zeile einfach zu streichen ist nicht die Lösung, dann gibt es keine Schlange mehr.)

**Wo noch.** Jede Gruppe in der Nähe des Spielers geht durch `Besetzt`, auch die Gruppen, die das Spiel selbst hinschickt: `teamspiel 5 massiv_06_eiger_moench_jungfrau 1990 7` gibt bei 1.373 Gruppen 8 mit mehr als 6 Stunden an einer Stelle (längstens 90,5 Stunden), in der Kopie ohne die Zeile noch 1 (10,4 Stunden). 1966: 3 von 803. Expeditionen mit mehreren Teams: nicht gemessen.

**Vorschlag.** Beim Warten nur die zählen, die früher da waren als man selbst (Ankunftszeit merken, bei Gleichstand die Teamnummer). Gilt für alle gleich.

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

### F5 (Art 1, Schwere A) Im Abenteuer hat eine Gruppe mit Spielerfigur mehr Auswahl, auch die anderen in der Gruppe

**Was der Spieler erlebt.** Seine Gruppe darf schon früh Hilfe rufen, umkehren oder pausieren. Der Rat schlägt das vor und die Gruppe stimmt mit. Gruppen ohne ihn dürfen erst rufen, wenn sie allein nicht mehr herauskommen, und sterben dann mit Funkgerät im Gepäck.

**Nachstellen.**
    export MM_KARTEN=<Karten>
    spiel/red5/b/stellen_bauen.sh /home/claude/work/s2
    G=/home/claude/work/s2/bin/Gleich.dll
    dotnet $G abent 10 4                       (400 Paare, auch mit 2 und 1 statt 4)
    dotnet $G abspur antarktis_quer 5 0 4      (ein Paar: ohne Spieler 4 Tote, mit Spieler alle 4 gerettet)
Die Probe beantwortet jede Frage mit dem Rat des Spiels.

**Messung,** je 400 Paare (20 Abenteuer, Können 5 und 8, 10 Saaten).

| Leute | Paare verschieden | Tote ohne / mit | gerettet ohne / mit | am Ziel ohne / mit |
|---|---|---|---|---|
| 4 | 37 | 30 / 6 | 16 / 68 | 1463 / 1431 |
| 2 | 39 | 8 / 0 | 14 / 46 | 744 / 720 |
| 1 | 85 | 10 / 13 | 4 / 18 | 333 / 325 |

Am stärksten an Antarktis quer, 4 Leute: 20 Tote ohne, 0 mit.

**Gegenprobe.** Alle Spielerabfragen aus (`AUS=alle`): 0 von 400 verschieden. Nur Stelle 2 aus (`AUS=2`): Tote 30 gegen 30, gerettet 16 gegen 28. Nur die Hauptfrage aus (`AUS=3`): die drei nachgesehenen Antarktis Paare sind gleich, im Ganzen bleiben Tote 30 gegen 26 und gerettet 16 gegen 44, also ändern die zusätzlichen Möglichkeiten auch die Beschlüsse der anderen.

**Erwartet.** Dieselben Möglichkeiten für alle. Konzept Zeile 7988: "muss umkehren oder Hilfe rufen", ohne Unterschied.

**Ursache, gemessen.** spiel/kern/Abenteuer/AbenteuerEntscheiden.cs Zeile 84 und folgende: `spielerDabei` schaltet Pause, Zum Wasser, Umkehren, Hilfe rufen und Allein frei. Die ersten vier stehen danach auch für die anderen zur Abstimmung.

**Wo noch.** Zeile 26 derselben Datei (mit Spieler wird nicht von selbst zum nächsten Wasser gegangen).

**Vorschlag.** Wann Hilfe rufen und Umkehren offen stehen, für alle gleich regeln. Will das Spiel dem Spieler mehr erlauben, dann nur als seine eigene Wahl, ohne dass die anderen dadurch anders abstimmen. Die Frage, ob andere zu spät rufen, gehört mit entschieden.

### F4 (Art 1, Schwere B) Als Mitglied wird der Spieler nie gefragt, ob er heimgeht oder weitermacht

**Was der Spieler erlebt.** Andere gehen heim, wenn sie genug haben, oder steigen nach einem Todesfall aus. Er bleibt immer dabei, ohne Knopf dafür.

**Nachstellen.** `JAHR=1980 AUS=alle dotnet .../Gleich.dll expdiff 2 1 1,27,28,31,36,37`: alle sechs Saaten laufen wie ohne Spieler. Mit `AUS=90` allein werden 27, 31, 36 und 37 gleich, 1 und 28 erst mit den Stellen 34 bis 44.

**Erwartet.** Der Spieler trifft diese Wahl selbst.

**Ursache.** spiel/kern/Leiten/ExpeditionMorgen.cs Zeilen 59 und 121 (`!x.M.Spieler`). Die passenden Wege GehHeim, MeldetSich und LehntAb ruft niemand auf (siehe BERICHT_RED5_2.md, F2).

**Wo noch.** Dieselbe Art (Spieler wird ausgenommen, eine Frage fehlt) siehe die Einteilung unten.

**Vorschlag.** Beide Momente als Frage an den Spieler.

### F6 (Art 2 und 1, Schwere B) Verlorene Brille, verlorene Handschuhe und Schneeblindheit gibt es nur auf der Bergtour

**Was der Spieler erlebt.** Wochen auf dem Eis, in der Expedition oder am Südpol, und nie geht eine Brille oder ein Handschuh verloren.

**Nachstellen.** `dotnet .../Gleich.dll abbrille 10` und `dotnet .../Gleich.dll expbrille 15`.

| Bereich | Läufe | Leute | Tage | Brille weg | Handschuh weg | schneeblind |
|---|---|---|---|---|---|---|
| Abenteuer (20 Ziele, Können 5 und 8) | 400 | 1.600 | 37.153 Gruppentage | 0 | 0 | 0 |
| Expedition Everest (vier Besetzungen) | 60 | 840 | 3.228 | 0 | 0 | 0 |

**Erwartet.** Konzept Zeile 1334: Schneeblindheit ohne Brille in der Sonne auf Schnee, "zum Beispiel wenn sie verloren geht". Keine Einschränkung auf Bergtouren.

**Ursache.** Verlieren gibt es nur in spiel/kern/Bewegung/UnterwegsWurf.cs:297 (Methode Versuche, Aufrufer nur BergtourGehen.cs und BergtourNotfall.cs). `OhneBrille` ruft nur BergtourHelfen.cs:86.

**Wo noch.** Füße am Bauch wärmen (BergtourEreignisse.cs, WaermenFuesse) gibt es auch nur auf der Bergtour (Verdacht, nicht gemessen).

**Vorschlag.** Verlieren und Sonne auf Schnee an einer gemeinsamen Stelle rechnen, die alle drei Bereiche je Tag aufrufen.

### F10 (Art 1 und 9, Schwere B) Zur ausgemachten Umkehrzeit rät das Spiel der eigenen Figur zum Weitergehen

**Was der Spieler erlebt.** Er entscheidet selbst. Die Frage „Es ist die ausgemachte Zeit zum Umkehren“ kommt, als Rat der eigenen Figur steht Weitergehen da. Dieselbe Figur wäre beim ganzen Überspringen an dieser Stelle umgekehrt. Wer dem Rat folgt, kommt öfter oben an und stirbt öfter.

**Nachstellen.** `spiel/red5/b/stellen_bauen.sh <Ordner>`, dann `dotnet <Ordner>/bin/Gleich.dll weisen 200` und dasselbe mit `UMKEHR=1` (beantwortet nur die Umkehrzeit mit Umkehren, sonst immer den Rat). Einzelfall: `weisespur Westflanke 11`.

**Messung,** je 200 Touren zu zweit, dieselbe Figur und Saat, die Figur ist der Spieler.

| Eiger Westflanke 1966 | oben | Tote | anderer Ausgang als beim Überspringen |
|---|---|---|---|
| ganz überspringen | 115 | 2 | |
| selbst, immer der Rat | 152 | 7 | 37 |
| selbst, Rat, aber zur Umkehrzeit umkehren | 117 | 2 | 2 |

**Erwartet.** Konzept, „Genaue Werte zu P177“: Ist die Umkehrzeit erreicht, rechnet zuerst der Gruppenführer, er hält sich an Absprachen, solange ihn mehr bindet als zieht. Abschnitt Überspringen: „Es gelten dieselben Regeln“. Der Rat der eigenen Figur muss diese Rechnung also mitzählen. Die Wahl bleibt beim Spieler.

**Ursache, gemessen.** spiel/kern/Entscheiden/BergtourEntscheiden.cs, `Abgesprochen` (Zeile 280 und folgende): Wer selbst entscheidet, wird mit `l.Spieler && Spielweise != Spielweise.Ueberspringen` ganz übersprungen. Der Rat (`w[sp]`, Zeile 266 und folgende) wird ohne die Absprache gerechnet.

**Wo noch.** „Bei Gefahr fragen“ läuft durch dieselbe Zeile (gelesen). Der Knopf zum Überspringen bis zum Ende wählt den angezeigten Rat (Szenen/Szenenfolge.cs, `BisZumEnde`, gelesen, nicht nachgestellt). An der Nose bleiben auch mit der Gegenprobe Unterschiede (1963: 139 oben statt 117), Ursache offen. Weil die eigene Figur übersprungen wird, gibt es für sie auch keine Meldung, dass die Absprache gebrochen wurde (gelesen).

**Vorschlag.** Die Absprache auch für die eigene Figur rechnen und als Rat zeigen, die Antwort dem Spieler lassen.

### F7 (Art 9, Schwere C) "Das dauert noch ungefähr N Tage" zählt Arbeitstage, liest sich aber als Kalendertage

**Was der Spieler erlebt.** Die Ansage zum Weg nennt 1 bis 3 Tage, oft wird es viel länger.

**Nachstellen.** `dotnet .../Gleich.dll expdauer 8` (32 Expeditionen am Everest, die Ansage beim ersten Mal je Lager gegen die Tage, bis der Weg dorthin fertig ist).

| angesagt | Fälle | wirklich, Mitte | längstens |
|---|---|---|---|
| 1 Tag | 25 | 2 | 8 |
| 2 Tage | 17 | 5 | 14 |
| 3 Tage | 17 | 4 | 21 |

Zusammen: 22 genau oder früher, 12 bis doppelt so lang, 25 mehr als doppelt. 3 Ansagen, bei denen der Weg nie fertig wurde.

**Erwartet.** Die Zahl meint, was der Spieler liest, oder der Satz sagt, dass es Arbeitstage bei gutem Wetter sind.

**Ursache.** spiel/kern/Leiten/ExpeditionGrund.cs, Methode `Am`: `Mal` ist die Restarbeit am Weg in Tagen, ohne Sturm, Ruhe und fehlende Leute. spiel/kern/Seiten/Spiel/SpielwerteGrund.cs:20 zeigt sie als `seite.grund_dauer`.

**Wo noch.** Nur diese Ansage.

**Vorschlag.** Den Satz ändern ("noch etwa N Tage Arbeit") oder schlechte Tage der Vorhersage mitzählen.

### F9 (Art 17, Schwere C) Nach einer Teilung der Gruppe laufen die Uhrzeiten in der Meldungsliste zurück

**Nachstellen.** `Gleich.dll tourreihe 100` (6 Touren, Saat 0 bis 99, drei Besetzungen): 77 von 78.686 Meldungen in 68 Touren tragen eine frühere Zeit als die Meldung davor, bis zu 6,3 Stunden. Beispiel Nose 1963, Saat 63, Stufe 6, 3 Leute: "Platz erreicht" um 04:30, danach "Biwak im Seil" um 03:41.

**Erwartet.** Meldungen in der Reihenfolge der Ereignisse.

**Ursache.** Alle 77 Fälle stammen aus Touren mit mindestens zwei Gruppen, keiner aus einer Tour mit einer Gruppe. Die Gruppen werden nacheinander gerechnet und hängen ihre Meldungen in dieser Reihenfolge an (Entscheiden/Bergtour.cs:261, `Melde`).

**Wo noch.** Ob der Spieler die Liste in den Szenen so zu sehen bekommt: Verdacht, nicht nachgestellt.

**Vorschlag.** Beim Anzeigen nach Zeit sortieren.

## Dieselbe Regel an mehreren Orten

| Geprüft | Ergebnis |
|---|---|
| Ferne Rechnung (Blatt) gegen Karte, `fern --paare` für Eiger, Mont Blanc, Yosemite, je 100 Touren | in Ordnung im Mittel: oben 169 gegen 171, Tote 5 gegen 5, in 224 von 300 in allem gleich |
| Schneeblindheit, Ausrüstung verlieren | nur Bergtour (F2, F6) |
| Rückweg reicht nicht, umkehren | Expedition nimmt den Spieler aus (F3) |
| Hilfe rufen | Abenteuer: verschieden mit und ohne Spieler (F5) |
| Gipfeltrupp heimgehen oder weitermachen | Expedition: Spieler nie gefragt (F4) |

**Art 2, frühere Korrekturen.** Die Geschichte des Zweigs ist ein einziger Stand. Gefunden wurden 10 Korrekturen, die im Code mit dem alten Verhalten beschrieben sind (EICHEN-B bis F, FIX-7, SPIELTEST-1). Die Schwesterstellen sind gelesen (Fels gegen Eis bei Teamwahl, Absturz ohne Rückweg in der gemeinsamen Einigung), ein neuer Fund daraus gibt es nicht. Den alten Fehler an jeder Schwesterstelle selbst auszulösen, ist nicht gemacht, außer: 1.200 Abenteuerpaare ohne Absturz.

## Angezeigte Zeiten gegen die Rechnung (Art 9)

| Anzeige | gemessen | Ergebnis |
|---|---|---|
| Bergtour, Zeit bis zum Gipfel bei jeder Frage (`Gleich.dll tourzeit 20`, 6 Touren, Saat 0 bis 19, zu zweit und zu dritt) | 2.565 Fragen, Mitte wirklich/angezeigt 1,01, ein Zehntel unter 0,80, ein Zehntel über 1,37 | in Ordnung im Mittel. Ausreißer an der Eiger Westflanke, weil Nächte wegen Wetter dazukommen (nachgesehen: Saat 0, 11 Stunden angesagt, 50 gebraucht, zwei Biwaks) |
| Abenteuer, "noch etwa N Tage bis ans Ziel" beim ersten Mal (`abzeit 10 4`) | 66 Vergleiche, Mitte 1,03, 22 mehr als 20 % länger | in Ordnung im Mittel |
| Prozentzahlen für Gefahr oder Chance | in den Texten gibt es keine, Gefahr steht nur in Worten | nichts zu vergleichen |

Nicht geprüft: die Zahl der Nächte in der Routenübersicht, die Dauer der einzelnen Schritte, die gezeichneten Linien gegen den gegangenen Weg, die Gefahrenworte gegen 1.000 Würfe.

## Reihenfolge der Leute (Art 17)

Dieselben Leute und Saaten, die Liste einmal normal, einmal umgedreht.

| geprüft | Paare | normal | umgedreht | Ergebnis |
|---|---|---|---|---|
| Bergtour, ganze Liste (`tourreihe 100`) | 1.800 | 576 mal oben, 54 Tote | 577, 65 | in Ordnung |
| Peuterey allein nachgerechnet, weil dort 10 gegen 18 Tote standen (`NUR=Peuterey tourreihe 500`) | 1.500 | 270 oben, 72 Tote | 272, 68 | war Zufall, in Ordnung |
| Abenteuer, ganzes Team (`abreihe 10 4` und `abreihe 10 2`) | 800 | gleich | alle 800 Wege gleich | in Ordnung |
| Expedition, Leiter bleibt vorn (`expreihe 24 0` bis `3`, `START=24 expreihe 48 0`) | 144 | Expeditionen mit Gipfel 58, Tote 23 | 56, 26 | in Ordnung im Ganzen |

Beobachtung ohne Fund: In der großen Expedition (12 Kletterer) kommen die vorderen in der Liste öfter auf den Gipfel als die hinteren (46 gegen 27, umgedreht 39 gegen 20, 72 Paare). Vermutlich entscheidet bei gleichem Können die Reihenfolge, nicht einzeln nachgestellt.

Nicht geprüft: die Reihenfolge der Meldungen in Expedition und Abenteuer.

## Einteilung aller Stellen, die nach dem Spieler fragen

76 Stellen im Rechenkern (ohne Karriere, Kindheit und Anzeige), Liste mit Datei und Zeile in spiel/red5/b/spielerstellen.tsv. Gemessen sind nur die mit Fundnummer, die anderen sind gelesen.

| Einteilung | Zahl |
|---|---|
| nur Frage stellen oder Anzeige | 18 |
| Spieler wählt selbst statt seines Charakters | 37 |
| rechnet anders, als Sicht des Spielers erklärbar | 6 |
| rechnet anders, Fund (F1, F2, F5) | 5 |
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
| 1 Sonderweg | Bergtour gemessen (F1, F2), Expedition gemessen (F3, F4), Abenteuer gemessen (F5, 1.200 Paare), Spielweisen verglichen (F10, je 200 an 4 Touren), alle Stellen eingeteilt |
| 2 Nur an einer Stelle repariert | 10 beschriebene Korrekturen, Schwestern gelesen, F6 als Regel an nur einem Ort |
| 9 Anzeige passt nicht zur Rechnung | F7, F10, Zeiten am Berg (2.565) und im Abenteuer (66) passen im Mittel |
| 17 Falsche Reihenfolge | F8, F9. Reihenfolge der Leute: 1.800 Bergtouren, 800 Abenteuer, 144 Expeditionen. Reihenfolge der Teams: 1 bis 4 Teams, je 10 Tage |

## Nicht geprüft

Reihenfolge der Meldungen in Expedition und Abenteuer. Engstellen in Expeditionen mit mehreren Teams. Der schnelle Gipfelplan mit und ohne Spieler (F3, „Wo noch“). Die unter F1 genannten weiteren Stellen (ExpeditionTag.cs:318, SpielkernSpaehen.cs:37). Woher die restlichen Unterschiede der Spielweisen an der Nose kommen (F10). Frühere Fehler sind nicht an jeder Schwesterstelle selbst ausgelöst.

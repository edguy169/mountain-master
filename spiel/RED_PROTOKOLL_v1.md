# RED-Protokoll v1 für Mountain Master

Stand 31.12.2026. Grundlage sind „Fehlerarten beim Coding mit Agents v3" (Knesset Tycoon), alle Berichte RED bis RED-E und 39 Punkte aus dem Spielen des Auftraggebers. Ersetzt für neue Prüfungen den Aufbau in `spiel/AUFTRAG_RED.md`. Die Funde dort bleiben gültig.

## 1. Warum die alten Prüfungen immer dasselbe verpasst haben

Bisher gab es zwei Fragen: Ist der Code richtig (RED-C)? Steht jede Regel aus dem Konzept im Code (RED-K)? Beides wurde vom Code oder vom Text aus geprüft. Niemand hat gefragt, was beim Spieler ankommt.

| Verpasst | Warum | Gegenmittel hier |
|---|---|---|
| Funk und Wetterbericht nie eingeschaltet, dazu elf weitere Regeln | Gelesen und mit „Stimmt" abgehakt | „Stimmt" nur, wenn die Stelle in einem ganzen Spiel über die Knöpfe gelaufen ist |
| Vorhandene Route lässt sich beim Wechseln nicht wählen, Rückweg läuft in eine Ecke | Zufallsspieler klickt nur, bis nichts abstürzt | Prüfer spielt mit einer Absicht und vergleicht Erwartung und Ergebnis |
| Free Solo mit Knoten im Text, Tod ohne Grund | Texte prüfte niemand gegen die Lage | Jeder Satz wird mit dem Zustand verglichen, in dem er kam |
| Wetter 30 km daneben, East Ledges als große Wand | Zahlen sahen glaubwürdig aus | Eingangsdaten und Messgrößen an bekannten Fällen gegenprüfen |
| Weiterspielen stürzt immer ab | Die Prüfung lief mit einer Attrappe statt dem echten Geld | Prüfungen auf Attrappen durchsehen |
| Bessere Ausrüstung macht Cassin tödlicher | Nur einzelne Zielwerte verglichen | Richtungstests: Wird es besser, wenn es besser werden muss? |

## 2. Grundregeln für alle Prüfer

1. **Nur prüfen, nichts ändern.** Geprüft wird ein fester Stand in einer eigenen Kopie (`git worktree`).
2. **Lesen ist kein Beweis.** Ein Fund ist nachgestellt oder heißt „Verdacht". Ein „in Ordnung" braucht genauso einen Lauf, mit Befehl und Zahl der Fälle.
3. **Nicht vorher lesen:** `MERKLISTE_NAECHSTE_VERSION.md`, `BERICHT_RED*`, `RED_K_LISTE*`, `BRUECKE.md` ab „Absprachen" und Berichte der anderen Prüfer. Sonst findet man nur, was schon bekannt ist.
4. **Jede Fehlerart bekommt eine Antwort.** Am Ende steht je Art: Funde, oder was versucht wurde und wie oft. Eine leere Zeile heißt „nicht geprüft" und ist rot.
5. **Bei jedem Fund: Wo noch?** Alle Stellen auflisten, die dasselbe tun, auch wenn sie heute richtig sind.
6. **Keine Erklärung ohne Messung.** Ist die Ursache nicht am laufenden Spiel gezeigt, steht dort „Ursache offen".
7. **Keine Sonderregel vorschlagen.** Jeder Vorschlag muss für alle Berge, Stile, Leute und den Spieler gleich gelten.
8. **Schon entschieden** ist, was in Konzept und Aufträgen steht. Offene Zahlen stehen in `ZAHLEN_OFFEN.md` und sind kein Fund, falsche Richtung schon.
9. Keine Unteragenten, keine Webseiten, keine GitHub Actions, kein Lauf über 20 Minuten. Nicht anhalten, Zwischenstände hochladen.

**Schwere.** A Absturz, Spielstand kaputt oder klar falsches Ergebnis. B Regel fehlt, wirkt nicht oder der Spieler wird übergangen. C klein.

**Form je Fund.** Nummer, Art, Schwere, was der Spieler erlebt, Schritte zum Nachstellen (mit Saat oder Spielstand), erwartet, bekommen, Ursache mit Datei oder „offen", wo noch, Vorschlag.

## 3. Die Fehlerarten

1 bis 21 stammen aus Knesset Tycoon, 26 bis 32 sind bei Mountain Master dazugekommen. 22 bis 25 betreffen die Zusammenarbeit und stehen in Abschnitt 6.

| Nr. | Art | Bei uns schon passiert oder naheliegend | So wird gesucht | Prüfer |
|---|---|---|---|---|
| 1 | Sonderweg für den Spieler | Spieler und andere Teams entscheiden, planen und sterben nach getrennten Zweigen | Alle Stellen, die nach dem Spieler fragen (rund 500 Zeilen), einteilen in „nur Frage stellen" und „rechnet anders". Dann dieselbe Figur mit derselben Saat einmal als Spieler, einmal als anderer Kletterer, 200 Touren, Gipfel, Tote, Dauer und Gründe vergleichen | 4 |
| 2 | Nur an einer Stelle repariert | Verhandeln, Umkehren, Wetterblick gibt es am Berg, fern, in der Expedition und im Abenteuer | Die letzten 40 Korrekturen nehmen, je Korrektur die Schwesterstellen suchen und den alten Fehler dort auslösen | 4 |
| 3 | Übergang nur halb ausgeführt | Weiterspielen mit neuer Figur, Abbruch der Tour, Leiter stirbt, Route wechseln, Basislager verlegen | Liste aller Übergänge, je Übergang was mitwandern muss (Leute, Körper, Seile, Lager, Last, Essen, Flaschen, Funk, Wissen, Geld, Beziehungen, Rekorde, Meldungen), vorher und nachher vergleichen | 3 |
| 4 | Seltene Kombination | Solo mit Lagern, Free solo mit steilem Abstieg, neue Route plus Überschreitung, Abenteuer nach Tour | Tabelle aller Wahlen (Stil, Leute, Seil, Sauerstoff, Route bekannt oder neu, Saison, Jahr, Gelände, Rolle). Jedes Paar kommt mindestens einmal vor, 150 Spiele bis zum Bericht | 3 |
| 5 | Stilles Ausweichen | Kein Abstieg gefunden, also irgendwohin. Kein Text, also irgendein Satz | Alle Ersatzwerte und leeren Fänge im Kern (rund 600 Zeilen) durchzählen lassen: Welche greifen in echten Spielen, wie oft, und merkt es jemand? Jeder häufige braucht Meldung oder Begründung | 2 |
| 6 | Entscheidung ohne den Spieler | Expedition endet nach dem Gipfel von allein, Krankheit verschweigen | Zuerst aus Konzept und gesundem Menschenverstand eine Liste, was man selbst bestimmen will. Dann im Spiel jede Entscheidung mitschreiben, die über die eigene Figur oder das eigene Team fiel, und fragen, wer sie traf | 1 |
| 7 | Keine Rückmeldung | „No summit, just an anchor", niemand sagt, dass Seile verlegt wurden | Nach jedem Klick: Was hat sich im Zustand geändert, was davon steht auf dem Bildschirm? Änderung ohne Anzeige ist ein Fund | 1 |
| 8 | Folgen vorher unsichtbar | Stil gewählt, ohne zu wissen, dass er Lager bedeutet | Vor jeder Bestätigung aufschreiben, was man erwartet. Danach vergleichen. Konnte man es nicht wissen, ist es ein Fund | 1 |
| 9 | Anzeige passt nicht zur Rechnung | Angst vor einer Stelle, die er locker schafft. Leichter Rückweg gezeigt, anderer gegangen | Jede angezeigte Chance, Dauer, Gefahr und Linie gegen das echte Ergebnis aus 1.000 Würfen oder den gegangenen Weg halten | 4 |
| 10 | Falscher Ersatzwert | Wandhöhe samt Wanderweg gezählt | Für jede Größe in Wertung, Planung und Warnung in einem Satz aufschreiben, womit gerechnet wird. An drei Fällen prüfen, wo die bequeme und die richtige Größe auseinandergehen | 5 |
| 11 | Falscher Zeitraum | Gefahr der ersten Stunde für 37 Stunden, „seit wann" bei Schnee, Rekord, Müdigkeit | Jede Zahl mit Dauer oder Summe: ab wann, bis wann, was passiert an Mitternacht, Monatswechsel, Jahreswechsel, Rückkehrtag | 5 |
| 12 | Läuft, ist aber Unsinn | 7 bis 10 ohne Seil ohne ein einziges Ereignis, Tag endet um 11 Uhr | 60 Spiele ganz lesen, wie ein Bergsteiger ein Tourenbuch liest. Jede Stelle markieren, über die er lachen würde | 1 und 5 |
| 13 | Stimmt im Mittel, einzeln falsch | Eichwerte passen, die einzelne Tour nicht | Je Messberg die 5 schnellsten, 5 langsamsten, 5 tödlichsten und 5 zufällige Verläufe Tag für Tag ansehen | 5 |
| 14 | Abgeschaltetes kommt zurück | Tote, verlassene Lager, aufgelöste Teams, abgesagte Fahrten | 40 Dinge entfernen (Tod, Trennung, Abbau, Absage, Aufhören) und nach einem Tag, einem Monat und 5 Jahren überall suchen | 3 |
| 15 | Der letzte Eintrag gewinnt | Route unter zwei Namen, zwei Karten mit derselben Nummer | Feste Summen nach jedem Schritt prüfen (siehe Abschnitt 5). Doppelte Kennungen in allen Daten suchen | 3 |
| 16 | Prüfung kommt nach der Zusage | Geplant und gepackt, dann „geht nicht" | Alles, was erst nach der Bestätigung ablehnen kann, auflisten und auslösen | 1 |
| 17 | Falsche Reihenfolge | Wer zuerst gerechnet wird, lebt sicherer. Nachricht vor dem Ereignis | Leute und Teams in anderer Reihenfolge rechnen, Ergebnis muss gleich gut sein. Meldungen gegen den Zeitpunkt des Ereignisses halten | 4 |
| 18 | Harte Sperre statt Abstufung | „Wetter zu schlecht" bei Wolken, Route nicht wählbar | Jede Ablehnung im Spiel sammeln: Grund angezeigt? Wäre ein Nachteil passender als ein Verbot? Knapp davor und knapp dahinter vergleichen | 2 |
| 19 | Versteckt eingeschaltet | Annahmen im Code (rund 340 Stellen mit ANNAHME) | Liste aller Annahmen und Schalter mit Stand und Entscheidung. Ohne Entscheidung ist es ein Fund | 2 |
| 20 | Beschriftung falsch herum | Leichter und schwerer, hinauf und hinunter, früher und später | Jeden Schalter und jede Richtung einmal betätigen, Text gegen Wirkung | 1 |
| 21 | Meldung ohne Zusammenhang | Tödlicher Sturz ohne Grund | Jede Meldung aus den gelesenen Spielen: wer, was, wo, warum, was nun? | 1 |
| 26 | Gebaut, aber nie angeschlossen | Funk, Anmarsch, Last abnehmen | Mitzählen, welche Zeile in ganzen Spielen nie lief. Jede Wahl aus dem Konzept im Spiel suchen und zeigen, dass sie etwas ändert | 2 |
| 27 | Eingangsdaten falsch | Wetter am falschen Ort, falscher Vergleichswert (Everest 50 statt 22) | Je Datei in `daten/` und `spiel/wetter/` 10 bekannte Fälle von Hand prüfen, dazu Extremwerte, Lücken, Einheiten, Lage auf der Karte | 5 |
| 28 | Nach dem Laden anders | Andere Würfe, ein Haken mehr, anderer Routenname | In jeder Lage speichern, laden, weiterspielen, gegen den ungespeicherten Lauf vergleichen. Auch das Anzeigen vergleichen | 3 |
| 29 | Text passt nicht zur Lage | Knoten beim Free solo, Gipfelsatz an Arbeitstagen | Zu jedem Satz Bedingungen prüfen: Seil, allein, Wand, Schnee, Tageszeit, Gipfel, Tote. 3.000 gezeigte Sätze mit Zustand ausgeben und widersprechende suchen | 1 |
| 30 | Falsche Richtung | Cassin 1978 tödlicher als 1965, mehr Können bringt nichts | Richtungstests, siehe Abschnitt 5 | 5 |
| 31 | Prüfung prüft nichts | Attrappe statt echtem Geld, 27 von 60 verdrehten Stellen unbemerkt | Prüfungen mit Attrappen oder abgeschalteten Teilen auflisten. 40 Stellen verdrehen, wie viele fallen auf? | 6 |
| 32 | Zwei Regeln widersprechen sich | Konzept trennt Stil und Seil, die Auswahl wirft sie zusammen | Bei jedem Fund beide Stellen im Konzept nennen. Neue Entscheidungen gegen ältere Absätze halten | 2 |

## 4. Die sechs Prüfer

| Prüfer | Blick | Arten |
|---|---|---|
| **1 Spieler** | Spielt über die echten Knöpfe und sieht jeden Bildschirm an. Vergleicht Erwartung und Ergebnis | 6, 7, 8, 12, 16, 20, 21, 29 |
| **2 Schalter** | Was ist an, was ist aus, was weicht still aus, was sperrt | 5, 18, 19, 26, 32 |
| **3 Übergänge** | Was wandert mit, was bleibt übrig, was kommt zurück | 3, 4, 14, 15, 28 |
| **4 Gleichheit** | Gilt überall dieselbe Regel, und zeigt das Spiel, was es rechnet | 1, 2, 9, 17 |
| **5 Verstand** | Stimmen Daten, Richtung und einzelne Verläufe | 10, 11, 12, 13, 27, 30 |
| **6 Gegenprüfer** | Beginnt, wenn 1 bis 5 fertig sind. Stellt jeden Fund selbst nach, streicht falsche, fasst doppelte zusammen, sucht „wo noch", prüft die Lücken | 31 und alle |

1 bis 5 laufen gleichzeitig. Sparsamer geht es mit drei Chats: 1 allein, 2 mit 4, 3 mit 5, danach 6.

**Prüfer 1 spielt mit Absicht.** Mindestens 24 ganze Spiele, je drei mit diesen Leuten. Vor jedem Spiel steht in einem Satz, was er will.

| Wer | Will |
|---|---|
| Neuling | Leichter Berg, versteht keine Fachwörter |
| Kletterer | El Capitan in einem Zug, danach dieselbe Route Free solo |
| Entdecker | Eigene Linie malen, benennen, wiederholen |
| Leiter | Everest mit großem Team, Funk, Trägern |
| Mitglied | Fährt nur mit, will auch einmal nein sagen und heimgehen |
| Vorsichtiger | Dreht um, wartet, nimmt den leichten Rückweg |
| Rücksichtsloser | Ignoriert jede Warnung |
| Abenteurer | Pol, Wüste, danach gleich wieder los |

In jedem Spiel mindestens einmal umkehren, abbrechen, die Route wechseln, speichern und laden, eine Warnung übergehen. Von jeder neuen Seite ein Bild. Aufschreiben: gewollt, geklickt, erwartet, bekommen.

## 5. Feste Prüfsteine

**Muss nach jedem Schritt stimmen (Prüfer 3).**

- Jeder ist genau an einem Ort, lebt oder ist tot, und Tote handeln nicht.
- Seile, Flaschen, Essen, Material: vorher gleich nachher plus verbraucht plus zurückgelassen.
- Die Uhr läuft nie zurück, jede Tour endet am Ausgangspunkt, im Lager oder mit dem Tod.
- Jede Felderfolge besteht aus Nachbarn, auch der Abstieg.
- Jeder Tod hat Ort, Zeit und Ursache, und alle drei stehen im Bericht.
- Geld und Schulden gehen auf. Jede Kennung gibt es einmal.

**Richtungstests (Prüfer 5).** Nur eine Sache ändern, je 400 Touren an Matterhorn, Eiger-Nordwand, El Capitan, Denali, Everest.

| Mehr davon | Muss |
|---|---|
| Können, passende Ausrüstung, Kenntnis der Route, spätere Jahre | nicht mehr Tote und nicht weniger Gipfel bringen |
| Steilheit, Müdigkeit, Neuschnee, Wind, Nässe, brüchiger Fels | gefährlicher werden |
| Waghalsigkeit | mehr Gipfel und mehr Tote bringen |
| Einschätzungsvermögen | weniger böse Überraschungen, nicht weniger Mut |
| Free solo statt Seil | schneller und deutlich tödlicher sein |
| Fehler in der Planung | nie ein Vorteil sein |

**Klarer Menschenverstand (Prüfer 1 und 5).** Kein Tag endet ohne Grund vor dem Nachmittag. Niemand geht ohne Grund einen schwereren Weg zurück. Niemand lässt zurück, was er zum Überleben braucht. Bewölkung hält keinen auf. Eine Route über Wanderwege ist keine große Wand.

## 6. In der Zusammenarbeit (Arten 22 bis 25)

Gilt für Prüfer, Baumeister und Betreuer.

- **22 Baut ohne Auftrag.** Ja zur Idee ist kein Ja zum Bauen. Der Betreuer gibt Aufträge erst aus, wenn der Auftraggeber es sagt.
- **23 Erklärt ohne nachzustellen.** Am laufenden Spiel zeigen oder „offen" sagen.
- **24 Grüne Prüfungen gelten als fertig.** Ein Paket ist erst fertig, wenn es im ganzen Spiel über die Knöpfe gelaufen ist.
- **25 Vorschlag wird zur Sonderregel.** Vor jedem Vorschlag fragen, ob er überall gilt.

## 7. Probe des Protokolls

Bevor wir uns darauf verlassen, muss es zeigen, dass es findet.

1. **Alter Stand.** Lauf auf dem Stand, den der Auftraggeber gespielt hat, ohne die Merkliste zu kennen. Der Betreuer vergleicht danach mit den Punkten 4 bis 38 und mit RED-E.
2. **Eingebaute Fehler.** Der Betreuer baut in eine Kopie ohne Verlauf 20 Fehler ein, je einen aus verschiedenen Arten, und hält die Liste zurück.
3. **Bestanden** ist es, wenn mindestens 80 % aus beidem gefunden werden und keine Art leer ausgeht. Für jeden verpassten Fehler wird das Suchen in der Tabelle geändert, dann kommt v2.

## 8. Wann es läuft

- **Klein,** nach jedem größeren Paket: Prüfer 1 mit 6 Spielen und Prüfer 2, nur für das Neue.
- **Ganz,** vor jeder Fassung, die der Auftraggeber bekommt, und nach dem World Mode.
- Findet der Auftraggeber beim Spielen etwas, das keine Art abdeckt, bekommt das Protokoll eine neue Zeile.

## 9. Ergebnis

Je Prüfer `spiel/BERICHT_RED5_<Nummer>.md`, der Gegenprüfer schreibt `spiel/BERICHT_RED5.md`: Funde nach Schwere, je Art eine Zeile (gefunden, versucht, Zahl der Fälle), was nicht geprüft werden konnte. Für den Auftraggeber eine Seite in einfachen Worten.

## Nachtrag 01.01.2027: Was fehlt, findet nur, wer vom Konzept ausgeht

Im World Mode blieben die Wahl der Reiseart und das halb gebaute eigene Team auf fremder Genehmigung liegen. Art 6 und Art 26 („Jede Wahl aus dem Konzept im Spiel suchen“) hätten beides finden müssen. Art 6 gehört Prüfer 1, und der lief im World Mode noch nicht. Prüfer 2 hat bei Art 26 gezählt, was nie läuft, aber nicht die Wahlen aus dem Konzept durchgesehen, und der Betreuer hat das so abgenommen.

Ab jetzt:
1. **Feste Liste „Konzept zum Spieler“** wie bei den Listenprüfern 7 bis 9. Eine Zeile je Regel und je Teil einer Regel: rechnet das Spiel sie, kann der Spieler wählen, erfährt er es. Nachweis ist der Weg über die Knöpfe. Auftrag `AUFTRAG_REDWM_KONZEPT.md`, für den Prototyp dieselbe Liste vor dem Paket.
2. **Keine Abnahme ohne diese Liste.** Zeilen mit „kommt noch“ oder „nicht geprüft“ bleiben offen und stehen im Arbeitsplan, bis sie geprüft sind.
3. **Der Betreuer prüft je Bericht,** ob jede zugeteilte Fehlerart wirklich so gesucht wurde, wie es im Protokoll steht.

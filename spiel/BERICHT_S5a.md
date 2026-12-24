# Bericht S5a, Szenen am Berg (S5.1)

Stand 24.12.2026. Auftrag in `spiel/AUFTRAG_S4_2.md`, Konzept v449 (P36, P38, P39, P167, P325, Kapitel 4).

## Kurz gesagt

Eine Tour läuft jetzt als Text durch, vom Losgehen bis zum Bericht. Geprüft an The Nose, der Eiger-Nordwand, der Westflanke und am Jebel Rum im Wadi Rum. 520 ganze Touren mit verschieden starken Teams und allen drei Spielweisen liefen ohne Lücke, ohne Platzhalter und ohne einen Satz, der kurz hintereinander zweimal kommt.

| Teil | Stand | Wo |
|---|---|---|
| Wann eine Szene kommt, wann ein Satz reicht | fertig | `kern/Szenen/Szenenfolge.cs`, Regeln in `daten/szenen.json` |
| Was sich am Berg geändert hat | fertig | `kern/Szenen/Beobachter.cs` |
| Passender Satz, Namen, Orte, Uhrzeiten, keine Wiederholung | fertig | `kern/Szenen/Erzaehler.cs` |
| Selbst spielen, Frag mich, ganz überspringen, Umschalten, Voreinstellung | fertig | `Szenenfolge.cs`, kleiner Anschluss in `kern/Entscheiden` |
| Tagebuch, Heute, Bericht mit Gründen | fertig | `kern/Szenen/Tourende.cs` |
| Fragen im Notfall und Fragen anderer Teams (zusammen gehen, helfen) | angeschlossen | S4c und S4d kamen während der Arbeit dazu |
| Jeder Tag einer Expedition als kurze Szene | fertig, ohne Auswahl | `kern/Szenen/Lagerszenen.cs` |
| Spielstand | fertig | eigener Teil, ältere Stände laden weiter |
| Kurze englische Namen für Orte und Routen | drei Karten | `daten/namen_am_berg.json` |

## So viele Szenen kommen

| Tour | Szenen je Tour | davon mit Frage |
|---|---|---|
| The Nose 1975 | 16 | 12 |
| Eiger-Nordwand 1966 | 11 | 8 |
| Eiger-Westflanke 1966 | 5 | 3 |
| Wadi Rum, Hammad's Way 1986 | 6 | 4 |

Mittel aus 12 Touren mit verschieden starken Teams, viele davon kehren früh um. An The Nose würde die Tour ohne die Regeln für Szenen 24 Mal fragen, mit ihnen 15 Mal. Ein starkes Team hat auf der Westflanke oft nur eine einzige Frage, so wie es das Konzept für leichte Routen will.

## Wann was passiert

| Lage | Was der Spieler sieht |
|---|---|
| Etwas passiert (Sturz, Stein, Verletzung, Gewitter, Umkehr) | eine Szene |
| Eine echte Entscheidung | eine Szene mit Knöpfen, dazu was die anderen wollen |
| Gipfel, Hütte, Lager | eine Szene |
| Das Stück ist leicht, der Kletterer fühlt sich wohl, alle sind sich einig | keine Frage, höchstens ein Satz in der nächsten Szene |
| Wieder gleich schwer wie eben | keine Frage, es bleibt bei der letzten Wahl |
| Boden, Wetter, erkannte Gefahren, Müdigkeit | ein Satz in der nächsten Szene |

„Frag mich, wenn es gefährlich wird“ hält an, wenn sich der Kletterer nicht mehr wohlfühlt, jemand verletzt ist oder Hilfe braucht oder der Plan nicht mehr zu schaffen ist. Vorher hielt es nur beim ersten Grund an.

## Ereignisse aus S5T

In der Liste stehen 320 Ereignisse am Berg. 255 davon kennt das Spiel jetzt, 235 löst es aus. Von den 151, die nach S5T fehlten, sind 86 drin: 57 mit diesem Paket, die anderen mit S4c, S4d und S4e. Es fehlen noch 65, weil keine Regel im Code sie auslöst.

| Wer sie auslösen wird | Noch nicht in der Liste des Spiels |
|---|---|
| S4c Notfall | keine_hilfe, hubschrauber_wartet, hubschrauber_da, suche_nichts, suche_aufgegeben, haelt_durch, leeres_lager, noch_jemand_da, todgeglaubter_zurueck, toter_gefunden, unfall_gehoert, medizin, tabletten, tabletten_zu_viel |
| S4d Andere Teams | steine_losgetreten, ausrede, huette_voll, lager_verlassen |
| S4e Expedition | posten_frei, warnung_funk, erzaehlt_vom_berg, versprechen_gebrochen, luege_gemerkt, partner_faellt_aus, treffpunkt, funk_meldung, funk_nichts_von_ihnen, melden_ja, melden_nein, hinterher, leiter_sagt_ja, anders_als_abgemacht, zelt_eng, zelt_freunde, zelt_beschaedigt, lager_verschneit, depot_gefunden, depot_weg, fixseile_weg, zelte_flachgelegt, entschuldigung_abgelehnt, last_abgenommen, dank |
| Bewegung am Berg (S3, kern/Bewegung und kern/Gefahren) | stelle_schwerer_als_gedacht, stelle_leichter_als_gedacht, andere_steigt_vor, ziehen, haken_reisst, bohrhaken, kein_zurueck, sackgasse, spur_weg, blitz_nah, lawine_obenauf, graben, seil_kuerzer, will_seil, rennt_davon, anderer_abstieg, ueberschreitung |
| Körper und Lager (S3b) | flicken_misslingt, fuesse_waermen, alte_verletzung, winterraum |
| Leben zuhause und Beziehungen | recht_behalten |

Diese 20 stehen schon in der Liste des Spiels, passieren aber noch nie.

| Wer sie auslösen wird | Ereignisse |
|---|---|
| S4e Expedition | altes_fixseil, auftrag, auftrag_erledigt, leiter_sagt_nein, plan_steht, zelt_gesichert, zelt_kaputt |
| S4c Notfall | ausgegraben, verschuettet |
| S4d Andere Teams | andere_ueber_ihnen |
| Bewegung am Berg | falsch_abgestiegen, fixseil_reisst, griff_bricht, lawine, vorgipfel, wechte_bricht |
| Körper und Lager | flasche_kaputt, schneehoehle_misslingt, sonne_auf_schnee, teil_geflickt |

Wer eines davon auslöst, meldet es wie alle anderen. Der Satz kommt dann von selbst, und der Platz in der Rangfolge steht in `daten/szenen.json`.

## Beispiele

Zum Selbstansehen im Ordner `spiel/kern.tests`: `dotnet run -c Release -- szenen --nur nose --saat 1`. Dazu gehen `--weise 0` bis `2`, `--stufe`, `--leute`, `--sprache de`, `--bricht 1` (einem bricht das Bein) und `--andere` (mit anderen Teams).

Hier wählt der Spieler immer, was sein Kletterer rät (Stern).

### Wadi Rum, Hammad's Way, ganz mit Knöpfen

```
[1] 13. 10.  Around 7 am, a spot at 1,110 m
  You check the knots, the straps and the sky, in that order. Then you go. The ground is all rubble. Every stone has its own idea of where to go.
    - Go on, about 9 hours to the top  (I feel fine about this.) *
    - Turn back  (I feel fine about this.)

[2] 13. 10.  Around 7 am, a spot at 1,160 m
  You tie in and tug at each other's knots. It is the nearest thing to a prayer you have. Everything you do not need stays here. Everything you will miss later stays here too. The holds get smaller from here. You blow on your fingers and look for the first one.
    - Go on, about 9 hours to the top  (I feel fine about this.) *
    - Turn back, less than an hour to get down  (I feel fine about this.)
    x Use pitons to pull up  (Nobody has etriers with them.)

[3] 13. 10.  Around 3 pm, Jebel Rum
  You are up, and you can see everything there is. It is a great deal. You start down, and your shadows go ahead, long and thin.
  Felipe: "See that one, over there? Nobody has ever been up it from this side."

[4] 13. 10.  Around 6 pm, a spot at 1,180 m
  Felipe leans against the mountain a little too often.
  Down goes quickly here. You let gravity do its share. The wall stands up. Your heels hang over nothing.
    - Climb down, about an hour to get down  (I feel fine about this.) *
    - Bivouac until morning, about 13 hours to get down  (I feel fine about this.)
    - Take a break, about 2 hours to get down  (I feel fine about this.)

[5] 13. 10.  Around 6 pm, a spot at 1,100 m
  You are down. Everything is loud and green and smells of something. That was it. The mountain is still standing, and so are you.

--- Report ---
  How it ended: You were on top and came back down
  Route: Up Hammad's Way, down Hammad's Way
  Time: 11 hours
  Summit: Jebel Rum, 13 October, around 3 pm
  Injuries and frostbite: none
  Style: Alpine style
  Climbed: Free
  Level: 6
  Standing among climbers: 40
  Fame: 0
```

### The Nose 1975, nur der Text

```
[1] 12. 6.  Around 6 am, a spot at 1,300 m
  You check the knots, the straps and the sky, in that order. Then you go. Everybody has to go behind a rock once more. Then there are no excuses left. Everybody has stopped at the same place, and everybody is looking up.

[2] 12. 6.  Around 6 am, a spot at 1,300 m
  You uncoil the rope and tie in. From here on you belong together, like it or not. The next steps go up more than they go forward.
  You try it left, you try it right. Then you are back where you started, only more tired.

[3] 12. 6.  Around 2 pm, a spot at 1,630 m
  Up. Your hands shake a bit, now that they are allowed to. Dolt Tower at last. A place to turn round in, and that is a luxury.
  The crack is too wide for a hand and too narrow for anything else. You slide back out of it.

[4] 13. 6.  Around 1 am, a spot at 1,830 m
  Felipe is at the end. Every step is a separate piece of work. Somebody asks who has the lamp. Everybody starts to rummage.
  Felipe: "I'll pull on the gear. You can close your eyes if it hurts you."

[5] 13. 6.  Around 2 am, a spot at 1,830 m
  Felipe hangs there for a while. Then the boots come down again, one after the other.
  Felipe: "That's enough. We stay here tonight."

[6] 13. 6.  Around 7 am, a spot at 1,960 m
  The hammock sways. Under it there is a good deal of evening. You are over the lip. The arms are finished and the rest of you is delighted.
  Felipe: "We nail it. Nobody's giving us marks."

[7] 13. 6.  Around 4 pm, a spot at 1,960 m  (red stripe)
  You say one thing. Felipe says the opposite. It is a lonely place for a quarrel.
  You kneel in the place where you stopped. It is quite comfortable, and that is the worst of it.

[8] 13. 6.  Around 4 pm, a spot at 1,960 m
  You look at the watch. 4 pm. You had hoped it would be earlier.
  Felipe: "Give me the hammer. I'm not doing that by hand."

[9] 13. 6.  Around 4 pm, a spot at 2,020 m
  You find the last hold, and it is a good one. For a moment that is all you want from life. You want one thing, Felipe wants the other. You look at each other and wait for somebody to blink. The holds get smaller from here. You blow on your fingers and look for the first one.

[10] 13. 6.  Around 7 pm, a spot at 2,090 m
  You get to Camp VI with the last of the daylight. That stone up ahead. As far as the stone. Then you will find another stone.

[11] 13. 6.  Around 8 pm, the top of the Nose
  You hug each other, clumsily, in all those clothes. Somebody is crying and says it is the wind. You still see enough. In a little while you will not. Down. The knees know what is coming and say so.

[12] 14. 6.  Around 7 am, a spot at 1,230 m
  You put on everything you have and look for the place where the stones hurt least. Felipe sways. You take hold of a sleeve, just in case.
  You turn round once more. There it stands. From down here you would not think it.

--- Report ---
  How it ended: You were on top and came back down
  Route: Up The Nose, down East Ledges
  Time: 2 days and 1 hour
  Top of the route: the top of the Nose, 13 June, around 8 pm
  Injuries and frostbite: none
  Style: Alpine style
  Climbed: With aid
  Level: 7
  Standing among climbers: 140
  Fame: 0
```

### Eiger-Nordwand 1966, einer stürzt ab, nur der Text

```
[1] 18. 7.  Around 3 am, a spot at 2,250 m
  The boots are stiff and so are you. It gets better after the first rise. You are at the start and it is still dark. Up there is only a blacker black. The holds get smaller from here. You blow on your fingers and look for the first one.
  Felipe: "Why through the middle, if there's an outside?"

[2] 18. 7.  Around 3 am, a spot at 2,280 m
  You go around it. It costs time, and time is cheaper than some other things. Done. You look down once and decide that once is enough.
  Felipe: "I'm still in. Only just."

[3] 18. 7.  Around 7 am, a spot at 2,730 m
  A thin red line, then a bright one. You switch off the lamp and feel like a new person.
  Others have been here. They left metal in the wall, and you help yourselves.
  Felipe: "Come on. It won't get any easier by standing about."

[4] 18. 7.  Around 8 am, the Swallow's Nest  (red stripe)
  Felipe falls without a word. It takes a long time until you hear anything, and then you wish you had not. Felipe is lying down there and does not move. There is no need to hurry any more. Your hands are shaking. You look at them until they are embarrassed. You keep hearing Felipe's way of coughing. It is only the wind.

[5] 18. 7.  Around 9 am, the Swallow's Nest
  The axe goes in, holds, and comes out again with a plate of ice. You retreat.

[6] 18. 7.  Around 9 am, the Stollenloch
  You reach the Swallow's Nest and put the packs down where they cannot roll away. The angle eases and the ice lets you go. Your calves are on fire.

[7] 18. 7.  Around 10 am, a spot at 3,130 m
  You look at the moves and go through them in your head. There is nobody to ask.

[8] 18. 7.  Around 11 am, a spot at 3,020 m
  Backwards down the wall, step by step, with one hand that must not let go.
  You turn round. Nobody to explain it to. That is the good thing about being alone.

[9] 18. 7.  Around 12 pm, the Swallow's Nest
  The rope is stuck. You flick it, you shake it, you call it names. You arrive at the Swallow's Nest and look at the time. It is 12 pm. Face to the rock, one step, then the next. Down is up, only blind.

[10] 18. 7.  Around 3 pm, a spot at 2,640 m
  You pull over the edge and sit down for the time it takes to grin.
  Your legs do what you tell them, but they want to have it said twice.

[11] 18. 7.  Around 6 pm, a spot at 2,400 m
  You pull, and the rope comes. You pull, and the rope does not come. It has caught on something up there.

[12] 18. 7.  Around 8 pm, a spot at 2,280 m
  You have been running on nothing for some time. Now that is used up too.

[13] 18. 7.  Around 8 pm, a spot at 2,250 m
  You are down. There is a pack here that nobody will come to collect.

--- Report ---
  How it ended: You turned back and got down, but not everybody did
  Route: the 1938 Heckmair Route
  Time: 17 hours
  Highest point: 3,093 m
  Injuries and frostbite: none
  Deaths: Felipe (fall)
  Standing among climbers: 0
  Fame: 0
```

### Eiger-Westflanke 1966, ganz übersprungen, deutsches Spiel

```
Ausgang: Du warst oben und bist wieder unten
Linie: Hinauf eure eigene Linie, hinunter Üblicher Abstieg über die Westflanke
Dauer: 16 Stunden
Gipfel: Eiger, 8. Juli, gegen 13 Uhr
Verletzungen und Erfrierungen: keine
Warum: Gegen 4 Uhr (Außen herum). Das nächste Stück war zu schwer und zu riskant.
```

## Für die Oberfläche (S6)

| Aufruf | Wozu |
|---|---|
| `Kern.BeginneSzenen()` | nach dem Losgehen, danach steht alles in `Kern.Szenen` |
| `Szenen.Weiter()` | die nächste Szene, nichts mehr heißt, die Tour ist zu Ende |
| `Szenen.Waehle(knopf)` | der Spieler nimmt einen Knopf |
| `Szenen.Kopf`, `Szenen.Text`, `Szenen.Weiterknopf` | fertige Texte für Kopfzeile, Sätze und Knöpfe |
| `Szenen.Heute()`, `Szenen.Zeile(nr)`, `Szenen.Bericht()` | Heute, Tagebuch, Bericht |
| `Szenen.Spielweise`, `Kern.Voreinstellung` | umschalten und voreinstellen |
| `Kern.BeginneLagerszenen`, `Lagerszenen.Tag()` | in einer Expedition nach jedem Tag |

`Gesagt` heißt, der Satz gehört mit Bild über die Auswahl. `Notfall` heißt roter Streifen. Ein Knopf mit `Geht` falsch ist grau und nennt den Grund.

## Prüfungen und Tempo

14 Prüfungen in `kern.tests/Szenen`, zusammen gut zwei Minuten.

- Kein Platzhalter, höchstens vier Sätze, keine Wiederholung innerhalb von 12 Sätzen, jeder Knopf sagt etwas anderes, jede Zeile im Bericht ist gefüllt.
- Das Erzählen ändert nichts an der Tour, der Würfel des Spiels wird nicht berührt.
- Gespeichert und geladen geht es Wort für Wort gleich weiter, auch mitten in einer Frage und im Notfall.
- Die nächste Szene kam auf diesem Rechner nach höchstens 0,5 Sekunden (erlaubt ist 1). Unterwegs wird keine Datei gelesen oder geschrieben.

- Ein Gesamtlauf am Ende: 465 Prüfungen in Ordnung, 2 rot. Beide gehörten zu diesem Paket (ein Ereignis, das S4e in der Zwischenzeit dazugetan hatte, und die Schreibweise von Schlüsseln im Code). Behoben und danach einzeln grün. Kein Test kam in die Nähe von 20 Minuten.

## Annahmen

Alle Zahlen stehen in `daten/szenen.json` und sind dort als Annahme markiert.

- Dieselbe Fassung eines Satzes kommt frühestens nach 40 Sätzen wieder, im Notfall nach 14.
- Von den höchstens vier Sätzen erzählen höchstens zwei vom Weg.
- Zuerst steht, was seit der letzten Szene war, dann das Neueste. Ausgesucht wird nach Wichtigkeit.
- Bei gleich schweren Stellen wird wieder gefragt, wenn dieselbe Wahl um 5 Punkte gefährlicher geworden ist, außerdem beim ersten und danach bei jedem dritten Fehlversuch.
- Leicht heißt, der Kletterer ist an der schwersten Stelle noch drei Punkte besser. Dann ist „Frag mich, wenn es gefährlich wird“ voreingestellt.
- Eine Vorhersage am Berg gibt es nur mit Funkgerät.
- Fragt ein anderes Team, ob man zusammen geht, entscheidet der Spieler auch bei „Frag mich, wenn es gefährlich wird“ selbst.
- Ab 48 Stunden steht die geschätzte Dauer in Tagen.

## Fragen mit Vorschlag

| Nr. | Worum es geht | Vorschlag |
|---|---|---|
| 1 | Die Tour soll enden, wenn alle wieder am Ausgangspunkt sind (P323). Sie endet heute am Fuß des Abstiegs. An The Nose ist das ein anderer Ort als der, an dem man losging | Der Weg zurück zum Ausgangspunkt kostet Zeit und wird in einem Satz erzählt. Gehört in die Tour selbst, nicht in die Szenen |
| 2 | Die geschätzte Dauer springt manchmal, etwa von 5 auf 14 Stunden. Reicht die Kraft nicht, rechnet der Kletterer eine ganze Nacht dazu | Auf dem Knopf steht dann „about 5 hours and a night“ |
| 3 | Kurze englische Namen gibt es nur für drei Karten. Auf allen anderen steht der Name aus der Karte ohne den Teil in Klammern | Die Karten bekommen den englischen Namen gleich beim Bauen, wie in `BERICHT_S5T.md` entschieden. Dann fällt `daten/namen_am_berg.json` weg |
| 4 | Grau mit Grund ist bisher nur „mit Haken“, wenn niemand Trittleitern hat. Warum etwas anderes nicht geht, sagt die Tour noch nicht | Die Tour nennt den Grund je Möglichkeit, dann kommen weitere graue Knöpfe von selbst dazu |
| 5 | Im deutschen Spiel sind die Sätze am Berg noch englisch, Knöpfe und Bericht deutsch | So lassen bis S7.3 |

## Geändert außerhalb von kern/Szenen

| Datei | Was |
|---|---|
| `kern/Entscheiden/Bergereignis.cs` | 57 Ereignisse mehr |
| `kern/Entscheiden/BergtourEntscheiden.cs`, `BergtourGehen.cs` | jeder Unfall einzeln gemeldet, misslungener Versuch in der Spalte, „Frag mich“ auch bei Verletzten und wenn der Plan nicht mehr geht |
| `kern/Spielkern.cs`, `kern/Texte.cs` | Szenen im Spielstand, englische Uhrzeit und Namen in englischen Sätzen |
| `daten/szenen.json`, `daten/namen_am_berg.json` | neu |
| `spiel/texte/en.json`, `de.json` | Texte unter `szene.` |

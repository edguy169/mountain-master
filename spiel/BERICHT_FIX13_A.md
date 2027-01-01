# Bericht FIX-13 Teil A, Am Berg entscheiden und Abstieg

Stand 01.01.2027. Auftrag `spiel/AUFTRAG_FIX13.md`, Funde aus `spiel/RED5_FUNDE.md`, dazu Punkt 50 der Merkliste. Chat WM-ZEIT.

## Kurz gesagt

- **Alle 33 Funde sind behoben oder mit Beleg abgehakt.** Abgehakt ohne Änderung sind 50 und 58, schon durch FIX-12 behoben war ein Teil von 4, 35 und 60.
- **Umkehren heißt umkehren.** Weigert sich jemand, wird vorher gefragt.
- **Jeder Abstieg kommt aus einer einzigen Rechnung,** für alle Routen und alle Teams. Er endet im Tal oder dort, wo man losging.
- **Gipfel und Route werden getrennt gewertet.** Endet die Route knapp daneben, geht man das Stück noch hinauf.
- **Vier Fragen** stehen am Ende. Der Vorschlag ist jeweils schon eingebaut.

## Die Funde

| Nr. | Stand | Was der Spieler jetzt sieht | Wo noch gefunden | Prüfung |
|---|---|---|---|---|
| 1 | Behoben | „Umkehren“ gilt für ihn immer. Weigern sich die anderen, kommt vorher die Frage, ob er mit ihnen geht oder allein umkehrt | Auch beim Abstieg, und die Rückfrage ging beim Speichern verloren | `Fix13Tests.Wer_umkehren_waehlt`, `Was_der_Spieler_waehlt`, `Fix13KnoepfeTests.Umkehren_ueber_den_Knopf` |
| 3 | Behoben | Auch eine gekürzte oder gemalte Route führt beim Abstieg hinunter, nicht erst hinauf | Routenwechsel unterwegs, andere Teams, Etappenblätter der fernen Berge | `Fix13WegeTests`, dazu alle Routen und 418 neue Linien (unten) |
| 4 | Zum Teil schon behoben (FIX-12), Rest behoben | Wer allein ein Seil dabeihat, sichert sich in steilem, schwerem Gelände immer, auch der Beste | Die schnelle Rechnung für ferne Touren | `Fix13Tests.Allein_mit_Seil`, `Fix13RestTests.Auch_der_Beste` |
| 7 | Behoben | Wer sich trennt, behält Umkehrzeit, halbe Rationen, Ziel und alles andere | Abenteuer | `Fix13Tests.Wer_sich_trennt`, `Auch_im_Abenteuer` |
| 10 | Behoben | Beim Überspringen schläft und entscheidet seine Gruppe wie jede andere | Nachtplan nach dem Laden | `Fix13Tests.Uebersprungen_ist_die_Tour_dieselbe` |
| 13 | Behoben | Im Abenteuer haben alle Gruppen dieselbe Auswahl, auch beim Wasser | Zwei Stellen | Messung vorher und nachher, siehe unten |
| 14 | Behoben | Hört die Route weit unter dem Gipfel auf, steht im Bericht „Ende der Route“, und gewertet wird nur die Route | Expedition, ferne Touren, Rekorde | `Fix13WegeTests.Weit_unter_dem_Gipfel`, `Fix13KnoepfeTests.Die_Nose` |
| 15 | Behoben | Endet die Route knapp neben dem Gipfel, geht man das Stück noch hinauf, war oben und bekommt das Ansehen | Gipfel ohne Wert, weil die Höhe nicht passte. Jetzt hat jedes Ziel einen Wert | `Fix13WegeTests.Knapp_neben_dem_Gipfel`, `Das_Stueck_zum_Gipfel_uebersteht` |
| 21 | Behoben | Nach der Nose geht es über die East Ledges ins Tal, nach der Eiger-Nordwand über die Westflanke zur Bahn | Alle Wände mit leichtem Weg | `Fix13WegeTests.Vom_El_Capitan`, `Eiger_Abstieg` |
| 23 | Behoben | Vor jeder langen Pause wird gefragt. Kein Klick kostet mehr ungefragt Tage | Nach jedem Zusammenbruch | `Fix13KleineTests.Vor_langen_Pausen` |
| 25 | Behoben | Allein ohne Seil geht es los, wenn es dämmert | Gilt für alle Teams | `Fix13KleineTests.Allein_ohne_Seil_beginnt` |
| 35 | Tour schon behoben (FIX-12), Expedition behoben | Auch auf der Expedition lernt man, was neben dem Weg liegt | Beim Tragen eines Verletzten fehlt es noch, das liegt im Ordner der Bergrettung (Anfrage an S4c) | `Fix13RestTests.Auf_der_Expedition_lernt_man` |
| 38 | Behoben | Wollen die anderen wegen Essen oder Krankheit umkehren, ist das ihr Rat, er wird gefragt | Tote und Kranke in der Gruppe | `Fix13Tests.Was_der_Spieler_waehlt` |
| 47 | Behoben | Auch auf Expedition und Abenteuer gehen Handschuhe und Brillen verloren, mit Folgen für Finger und Augen. Man wärmt sich dort auch die Füße | Ersatz im Basislager und im Dorf | `Fix13KleineTests.Verloren_wird_ueberall`, `Auch_am_Pol` |
| 48 | Behoben | Zur Umkehrzeit rät die eigene Figur, was abgemacht ist | „Bei Gefahr fragen“ und Überspringen | `Fix13Tests.Zur_Umkehrzeit` |
| 49 | Behoben | Wer heim will, vergleicht den ganzen Weg zurück mit dem ganzen Weg oben drüber und nimmt den sichereren | Siehe Messung 49 | Messung |
| 50 | Mit Beleg abgehakt | Nichts geändert | Siehe Messung 50 | Messung |
| 51 | Behoben | Kurz über dem Start gehen sie heim, statt tagelang zu warten | | `Fix13KleineTests.Angeboten_wird_nur` |
| 52 | Behoben | Andere Seilschaften gehen vormittags weiter, wenn es sich bei Tag ausgeht | | `Fix13RestTests.Vormittags` |
| 54 | Behoben | Unten an Straße oder Bahn ist die Tour zu Ende, auch wenn sie woanders begann | Andere Teams, ferne Touren, geladene Spielstände | `Fix13WegeTests`, `EreignisTests` |
| 58 | Mit Beleg abgehakt | Fixseile verlangt die Packliste nur im Expeditionsstil, und dort legt sie, wer den Weg vorbereitet | Frage 2 | `Fix13RestTests.Fixseile` |
| 60 | Tour schon behoben (FIX-12), Rest behoben | Auch auf Expedition und Abenteuer hilft man zuerst, der Schreck kommt am Abend oder am nächsten Morgen | Unfälle in der Nacht | `Fix13RestTests.Der_Schreck` |
| 63 | Behoben | Der Satz nennt die abgemachte Zeit | Beide genannten Stellen | `Fix13Tests.Zur_Umkehrzeit` |
| 68 | Behoben | Am Haken hochziehen gibt es nur, wo es frei wirklich schwer ist | | `Fix13KleineTests.Haken_nur` |
| 78 | Behoben | Es heißt „kurz bleiben“ und „eine Weile bleiben“ | | über die Knöpfe gesehen |
| 79 | Behoben | „Biwak bis morgen“ erst gegen Abend oder wenn jemand am Ende ist | | `Fix13KleineTests.Angeboten_wird_nur` |
| 85 | Behoben | „Halbe Rationen“ nur, solange etwas da ist | | `Fix13KleineTests.Halbe_Rationen` |
| 101 | Behoben | Der Satz sagt jetzt, was gemeint ist: Zurück wäre schlimmer als weiter | | Text |
| 103 | Behoben | An einem Grenzberg kommt die Rettung von der Seite, auf der man ist | Auch die Expedition | `Fix13KleineTests.Die_Rettung` |
| 107 | Behoben | „Daran arbeiten sie noch ungefähr N Tage. Ruhetage und schlechtes Wetter kommen dazu“ | | Text |
| 108 | Behoben | Erzählt wird nach der Uhr | Tour, Expedition, Abenteuer | `Fix13RestTests.Erzaehlt_wird` |
| 109 | Behoben | Jeder Berg hat das Wetter seiner eigenen Gegend | 20 Karten, auch nach dem Laden und auf fernen Touren | `Fix13KleineTests.Das_Wetter` |
| 113 | Behoben | Kein „du bist an der Hütte“ beim Losgehen | | `Fix13KleineTests.Angeboten_wird_nur` |

## Alle Abstiege

**Alle Routen aller Karten.** 8.463 Routen auf 320 Karten gerechnet, bei keiner ein Fehler. Jede endet dort, wo man losging (6.806), oder unten in einem anderen Tal (1.657).

Nach Punkt 50 der Merkliste habe ich aufgelistet, was mehr als 100 m wieder hinaufführt oder länger dauert als nötig, zusammen 384 Routen. Die ganze Liste steht in `spiel/abstiege_zum_ansehen.csv`. Ich habe sie durchgesehen und die auffälligsten einzeln nachgerechnet.

- **306 Routen** führen mehr als 100 m höher hinauf als der eigene Weg zurück. Bei 282 davon ist man so trotzdem schneller unten. Bei den übrigen 24 dauert es etwas länger, dafür geht es nicht durch eine schwere Wand zurück.
- **85 Routen** dauern mehr als ein Viertel länger als der eigene Weg zurück, weil der schwerer oder gefährlicher ist. Bei der Hälfte geht es um höchstens eine halbe Stunde, die größten zwei sind Wände mit Wert 7 und 8 im Hindukusch (rund 7 Stunden mehr).
- **10 Routen** dauern hinunter länger als hinauf, fast alle sind kurze Felsen, an denen man außen herum geht.

Die größten Gegenanstiege, je Karte und Umweg einmal:

| Karte | Route | Hinauf | Hinunter | davon wieder hinauf | Eigener Weg zurück |
|---|---|---|---|---|---|
| dhaulagiri | Südwestgrat, neue Route, vierte Besteigung nach der Zählung der Datenbank | 42,4 h | 17,4 h | 1608 m | 33,4 h |
| everest | Südwand | 68,7 h | 22,9 h | 981 m | 73,6 h |
| shishapangma | Südwestwand, Slowenische Route | 38,5 h | 14,8 h | 803 m | 24,0 h |
| central hindu kush koh e bandaka | Nordwestwand | 22,1 h | 10,2 h | 971 m | 14,9 h |
| kangchenjunga | Von Sikkim über den Kabrugletscher und den Nordgrat | 69,8 h | 13,4 h | 1221 m | 72,4 h |
| rolwaling cho oyu | Südwand Peine Prolongée | 54,3 h | 20,1 h | 822 m | 37,0 h |
| kangchenjunga | Südgrat von Sikkim | 71,5 h | 14,1 h | 1255 m | 77,4 h |
| shishapangma | Südwand, Mittelrinne | 39,5 h | 18,1 h | 721 m | 25,7 h |
| nanga parbat | Mazeno-Grat und Südwestgrat, Erstbesteigung | 103,6 h | 31,3 h | 1374 m | 107,5 h |
| eiger moench jungfrau | Nordwand, Kato-Route | 28,3 h | 11,8 h | 640 m | 17,3 h |
| everest | Nordostwand | 47,8 h | 18,6 h | 855 m | 29,2 h |
| cordillera blanca huascaran sur | Mirton Novice Extreme | 23,6 h | 10,1 h | 627 m | 17,3 h |

Länger hinunter als hinauf:

| Karte | Route | Hinauf | Hinunter | davon wieder hinauf | Eigener Weg zurück |
|---|---|---|---|---|---|
| fontainebleau | Le Toit du Cul de Chien | 0,0 h | 0,1 h | 0 m | 0,1 h |
| nideggen in der eifel | Weg der Jugend | 0,3 h | 0,4 h | 0 m | 0,1 h |
| allgaeuer und lechtaler alpen | Nordwestgrat des Ostgipfels | 1,7 h | 2,1 h | 0 m | 1,2 h |
| tuolumne | Eichorn Pinnacle, North Face | 0,7 h | 0,9 h | 0 m | 0,7 h |
| fraenkische schweiz | Devil's Crack | 0,4 h | 0,5 h | 0 m | 0,1 h |
| tanigawa gebirge | Sechste Rinne rechter Ast | 3,2 h | 3,7 h | 262 m | 2,8 h |
| neuseelaendische alpen mount earnslaw | Wright Robertson Route | 3,9 h | 4,1 h | 32 m | 3,4 h |
| lake district | Deep Ghyll | 0,5 h | 0,6 h | 0 m | 0,6 h |
| lake district | Mickledore Grooves | 0,7 h | 0,9 h | 0 m | 0,7 h |
| white mountains und maine mount washington | Abstieg über den Lion Head Trail | 1,1 h | 1,7 h | 596 m | 1,7 h |

**Ferne Berge.** Wo der Spieler nicht ist, rechnet das Spiel auf kleinen Auszügen der Karten. Die sind alle neu geschrieben, damit auch dort jeder den Weg hinunter findet, den es auf der Karte gibt. Nachgeprüft für die Jahre 1985 und 2020 an allen 8.463 Routen: Der Weg ist derselbe wie auf der Karte, nur am Meru Peak 1985 bei drei Routen nicht. Eine ferne Tour geht jetzt in 411 von 420 Vergleichen genauso aus wie auf der Karte.

**Neue Linien.** 418 Linien an 30 Bergen, verlangt waren 300: vom Spiel vorgeschlagen, auf Gipfel, Grat und in die Wand gemalt, gekürzt. Keine endet falsch. 38 führen mehr als 100 m wieder hinauf oder dauern länger als der eigene Weg, die habe ich durchgesehen. Auch dort geht es auf dem leichteren Weg hinunter statt durch die Wand.

## Gipfel oder Route, einmal durchgezählt

8.634 Routen auf allen Karten. Bei der Prüfung waren es 386, die weit darunter enden, und 1.344 knapp daneben. Seitdem sind Routen dazugekommen, und gezählt wird jetzt auch, wie man dort weiterkäme.

| Ende der Route | mehr als 250 m unter dem Gipfel | näher am Gipfel | Was zählt |
|---|---|---|---|
| Genau auf einem Gipfel | 12 (ein Nebengipfel) | 5.238 | Gipfel und Route |
| Knapp daneben, das letzte Stück geht man hinauf | 0 | 1.759 | Gipfel und Route |
| Steht schon oben, die Karte ist nur ungenau | 6 | 694 | Gipfel und Route |
| Hört unter dem Gipfel auf | 328 | 518 | nur die Route |
| Hört mitten in der Wand auf | 56 | 23 | nur die Route |

Jeder Gipfel, auf den eine Route führt, hat jetzt einen Wert. Vorher bekam man an manchen Felsen nichts, zum Beispiel am Teufelsturm.

## Messungen

**Vorher und nachher.** Je 6.000 Seilschaften, vorher ist der heutige Stand ohne diesen Auftrag. Nichts wurde nachgedreht.

| | Oben vorher | Oben nachher | Tote von 100 vorher | Tote von 100 nachher |
|---|---|---|---|---|
| Eiger-Nordwand | 66 % | 68 % | 4,09 ± 0,19 | 4,15 ± 0,19 |
| El Capitan, The Nose | 61 % | 61 % | 0,20 ± 0,04 | 0,15 ± 0,04 |
| Matterhorn, Hörnligrat | 56 % | 60 % | 0,12 ± 0,03 | 0,16 ± 0,04 |
| Matterhorn-Nordwand | 95 % | 91 % | 0,81 ± 0,09 | 0,74 ± 0,08 |
| Mont Blanc | 52 % | 51 % | 0,16 ± 0,03 | 0,17 ± 0,03 |
| Eiger-Westflanke | 47 % | 57 % | 0,50 ± 0,07 | 0,33 ± 0,05 |

Die Zahl der Toten bleibt im Rahmen des Zufalls, an der Westflanke sind es eher weniger. An der Westflanke kommen mehr hinauf. Dort kehrten fast alle um, weil die Zeit nicht reichte, und der Abstieg ist jetzt kürzer, weil er an der Bahn endet. Am Hörnligrat ist es vermutlich dasselbe, einzeln nachgerechnet habe ich es nicht.

**Abenteuer (Fund 13).** Je 200 Gruppen auf allen Abenteuern, fast gleich. Nur am Amazonas zu Fuß kommen weniger ans Ziel, 77 statt 83 von 100 bei mittlerem und 88 statt 93 bei hohem Können.

**Fund 49, waghalsig oder vorsichtig.** Je 5.000 Seilschaften mit demselben Können, gerechnet vor den letzten kleinen Änderungen.

| | Oben | Tote von 100 |
|---|---|---|
| Nordwand, waghalsig | 87 % | 3,5 |
| Nordwand, gewöhnlich | 68 % | 4,0 |
| Nordwand, vorsichtig | 42 %, und nur die Hälfte geht überhaupt los | 3,4 |
| The Nose, waghalsig | 95 % | 0,22 |
| The Nose, gewöhnlich | 94 % | 0,21 |
| The Nose, vorsichtig | 97 % | 0,11 |

Waghalsig ist also nicht sicherer. Dass Vorsicht an der Nordwand so wenig bringt, liegt am Rückzug: Wer im letzten Viertel umkehrt, ist meist schon am Ende seiner Kraft und dann noch lange unter den Steinen, von 100 sterben etwa 4. Die Figuren verglichen bisher nur das nächste Stück. Jetzt vergleichen sie den ganzen Weg. Das ändert wenig, weil in den meisten Fällen beide Wege etwa gleich gefährlich sind.

**Fund 50, Denali.** Je 2.400 Expeditionen, gerechnet vor der letzten Änderung.

| Können | Leute oben | Tote von 100 | Tote auf 100, die oben waren |
|---|---|---|---|
| 4 | 27 % | 0,37 | 1,4 |
| 6 | 73 % | 0,43 | 0,6 |
| 8 | 82 % | 0,61 | 0,7 |
| 10 | 100 % | 0,55 | 0,6 |

Es stimmt, dass Bessere mit weniger Lagern gehen und einen längeren Gipfeltag haben. Es sterben aber vor allem deshalb mehr, weil viel mehr von ihnen hinaufgehen. Auf 100 Leute am Gipfel gerechnet sterben sie nicht öfter. Deshalb habe ich an der Lagerwahl nichts geändert.

## Alle Stellen, die nach dem Spieler fragen

Ich habe jede Stelle im Kern angesehen, die wissen will, ob der Spieler dabei ist. Entschieden wird jetzt überall danach, ob er hier gerade gefragt wird. Wird er es nicht, entscheidet seine Figur wie jede andere.

- **Geändert:** Übernachten, Umkehren, Umkehrzeit, Essen knapp, Wasser und Auswahl im Abenteuer, Nachtplan.
- **Bleibt so:** Stellen, die nur erzählen, speichern oder eine Frage stellen. Und solche, an denen er vorher auf einer Seite gefragt wird, zum Beispiel ob man sich die Route erst ansieht oder wer auf der Expedition was tut.
- **Bei der Bergrettung** (S4c) nur gelesen, dort wird schon so gefragt.

## Über die echten Knöpfe gespielt

Von „Single climb“ bis zum Bericht, mit denselben Klicks wie im Fenster.

- **Eiger-Nordwand, umkehren:** Auf 3.610 m „Turn back“ gedrückt, sie gehen hinunter. Im Bericht steht „umgekehrt und heil unten“, höchster Punkt 3.572 m, kein Gipfel.
- **Eiger-Nordwand bis oben:** Gipfel gegen 13 Uhr, hinunter über die Westflanke, Ende an der Kleinen Scheidegg gegen 18 Uhr.
- **The Nose:** Der Bericht nennt das Ende der Route, nicht den Gipfel. Hinunter über die East Ledges, Ende unten im Tal. Vorher seilte man die Nose ab.
- **Allein ohne Seil am El Capitan:** Losgehen um 4 Uhr, wenn es dämmert.

Zwei davon laufen jetzt als Prüfung mit (`Fix13KnoepfeTests`).

## Offen und weitergegeben

Alles steht in `spiel/BRUECKE.md`.

- **S6:** Der Auftrag sagt, wer beim Alleingang eine andere Zeit will, stellt sie ein. Der Kern kann das, auf der Seite fehlt noch die Zeile dafür.
- **S4c:** Wer einen Verletzten trägt, lernt nur den Weg, nicht was daneben liegt. Das gehört zu Fund 35 und liegt im Ordner der Bergrettung, dort habe ich nichts geändert.
- **P323 im Konzept** muss noch angepasst werden. Vorschlag für den Inhalt: Eine Tour endet unten im Tal, an Straße, Bahn oder Ort, auf dem sinnvollen Weg, oder dort, wo man losging, wenn das kaum länger ist. Die Heimfahrt ist ein Satz. Ich habe das Konzept nicht selbst geändert.

## Endprüfung

Nach dem Zusammenführen mit FIX-13 B, C und E, RETTUNG und KARTEN-S 7 habe ich die Prüfungen zu Berg, Abstieg, Notfall, fernen Touren, Kindheit und Expedition noch einmal laufen lassen. Zu diesem Teil ist keine rot. Der ganze Kern lief vorher in Teilen einmal durch.

Diese Prüfungen waren zuletzt noch rot und gehören nicht zu diesem Teil:

- Flaschen auf der Expedition (`Fix6Tests.Fund_5`, bei S4e gemeldet)
- Beschädigte Spielstände und zwei Prüfungen mit wilden Klicks (bei S6 gemeldet)
- Zu wenige Sätze für „ausgegraben“ (bei S4c gemeldet)
- `Spieltest.The_Nose_mit_zu_wenig_Koennen`, schon vor diesem Auftrag

## Fragen

1. **Oben drüber statt zurück (Fund 49).** Wer hoch in der Wand umkehren will, geht jetzt über den Gipfel, wenn der ganze Weg so sicherer ist. Als Spieler bekommst du das als Rat, und drückst du auf umkehren, kehrst du um. Vorschlag: so lassen.
2. **Fixseile (Fund 58).** Auf Touren ohne Lager gibt es keine, nur auf Expeditionen. Der Fund schlug vor, sie überall als Wahl anzubieten. Vorschlag: so lassen, weil man Seile nur hängen lässt, wenn man denselben Weg öfter geht.
3. **Wann ist es knapp neben dem Gipfel?** Zu Fuß höchstens 250 m höher und 1 km weit, kletternd eine Seillänge. Vorschlag: so lassen.
4. **Zurück zum Start oder ins nächste Tal?** Sie gehen zum Ausgangspunkt zurück, wenn das höchstens ein Viertel mehr kostet. Vorschlag: so lassen.

Alle neuen Zahlen stehen als Startwert in `spiel/ZAHLEN_OFFEN.md`. Geeicht wurde nichts.

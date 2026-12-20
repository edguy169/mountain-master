# Prüfung am Konzept, Lauf A, alles für eine Tour im Prototyp (v2)

Geprüft am 20.12.2026 an `konzept/Konzept_v428.txt`. Am Konzept, an den Daten und an den Programmen wurde nichts geändert. Die Zeilen beziehen sich auf diese Datei.

Geprüft wurde alles, was eine einzelne Tour vom Planen bis zurück ins Tal braucht (P135). Gelesen sind die Zeilen 66 bis 135, 469 bis 555, 992 bis 1400, 2855 bis 5520, 5509 bis 9735, 9735 bis 10300 in Auszügen, 14532 bis 15330, 16561 bis 16900, 17995 bis 18030 und 18310 bis 19300. Mit dem Text verglichen sind die Daten `entscheiden_am_berg.json`, `wissen_und_wege.json`, `leiten.json`, `anmarsch.json`, `ausruestung.json`, `achttausender_zuschlag.json` und die Programme `entscheiden.py`, `karte.py`, `leiten.py`, `krise.py`, `expedition_probe.py`, `akklimatisieren_probe.py`, `ueberschreitung.py` und `lagerplan/gehzeit.py`.

## Ergebnis

| Schwere | Zahl | Bedeutung |
|---|---|---|
| blockiert | 2 | Ohne Antwort lässt sich die Regel nicht bauen |
| stört | 6 | Man kann bauen, müsste aber raten oder baut etwas Falsches |
| klein | 18 | Ungenau, Rechenfehler in Beispielen oder nur im Programm geregelt |
| zusammen | 26 | 17 Lücken, 6 Widersprüche, 3 Fehler |

Den Prototyp betreffen 23 der 26 Funde, davon blockieren ihn 2 (Nr. 1 und 2). Eine Entscheidung brauchen die Funde 1 und 4.

Von den 61 Funden aus v1 sind 59 behoben. Nr. 13 und Nr. 47 sind nur zum Teil behoben, der Rest steht als Nr. 17 und Nr. 16 unten.

## Alle Funde

| Nr. | Art | Schwere | Zeilen und P-Nummer | Was falsch ist | Vorschlag | Braucht Entscheidung | Prototyp |
|---|---|---|---|---|---|---|---|
| 1 | Lücke | blockiert | 997 bis 1000, 1081 bis 1191 (P121), 9532 bis 9564 (P72), 4739 bis 4741, 4759 bis 4762 (P184, P192), 4262 bis 4264 (P236), 14881 bis 14882 (P170) | Am Berg zählen laut 997 drei Fragen, ob einer noch gehen kann, ob er noch klettern kann und ob er sofort runter muss. Für keine Verletzung steht das irgendwo. Die Rettung (P72) hängt aber genau daran (begleiten, tragen, ablassen), ebenso Rückmarsch, Kriechen (P192) und Aufteilen. Was „benommen“ und „kaum ansprechbar“ bewirken, steht auch nicht da. Offen ist außerdem, welche Stufe zählt, wenn jemand mehrere Verletzungen hat, etwa bei „höchstens leicht verletzt“ (P236) oder „bis mittel verletzt“ (P170). | Startwerte. Nicht mehr gehen kann, wer Beinbruch ab mittel, Knie schwer, Rücken ab schwer, irgendeine sehr schwere Verletzung, Hirnödem, schwere Unterkühlung hat oder kaum ansprechbar ist. Nicht mehr klettern (ab Wert 3) kann dazu, wer Handgelenk, Hand oder Schulter ab mittel hat oder benommen ist. Sofort runter muss jeder ab schwer verletzt, mit Ödem oder ab 72 auf der Krankheitsskala (P175). Benommene entscheiden nicht selbst, ihre Stimme zählt nicht, und sie gehen nur mit Begleitung. Bei mehreren Verletzungen zählt die schwerste. | ja | ja |
| 2 | Lücke | blockiert | 6211 bis 6212 (P96), 7433 bis 7434, 9137 bis 9138, 3503 bis 3516 (P69), 3688 bis 3690 (P98), 14840 bis 14851 | Wie schnell man an liegenden Fixseilen hinauf und hinunter kommt, was das an Energie kostet und ob man dabei stürzen kann, steht nirgends. Es heißt nur, feste Seile sparen Zeit und es zählen „fast nur noch Ausdauer und Kraft“. Der Planer (P98) rechnet aber jede Etappe in Stunden, und bei Belagerung und Lastentragen geht fast alles über Fixseile. Auch in den Programmen gibt es dafür nichts. | Startwerte. Hinauf am Fixseil zählt wie Gehen bergauf nach P96 mit Wert 2 (also 1,3-mal so lang) bis 60 Grad, steiler die Zeit „ohne Seil“ der Stelle. Fürs Tempo zählen Ausdauer 70 % und Kraft 30 %. Energie wie Klettern (6 je Stunde bei mittlerer Ausdauer). Einen Sturz gibt es nur, wenn das Seil reißt (P99). Hinunter am Fixseil geht halb so lang wie hinauf. Die Last zählt wie überall. | nein | ja |
| 3 | Lücke | stört | 14644 bis 14646, 14612 bis 14616 (P170), karte.py (unterwegs) | Die Reserve für den Rückweg teilt durch „die Stunden, die er noch braucht“. Ob das nur der Weg bis zum Ziel ist oder auch der Rückweg, steht nicht da. Das Programm nimmt das 1,6-fache der Zeit bis zum Ziel. Das ändert jede Entscheidung am Berg. | Gezählt wird die Zeit bis zum Ziel und von dort zurück bis zum nächsten sicheren Platz, so wie er beides auf seiner Karte schätzt. Kennt er den Rückweg nicht, nimmt er das 1,6-fache der Zeit bis zum Ziel wie im Programm (Startwert). | nein | ja |
| 4 | Lücke | stört | 999, 7170 bis 7171 (Überleben), 14570 bis 14571, 15033 bis 15034 (P170), 4866 bis 4880 (P120), 1351 bis 1369 | Versorgen kommt dreimal als Möglichkeit vor (Medizin, Wärme, Verbinden, Schienen), hat am Berg aber keine Wirkung. Bekannt ist nur, dass Verbinden ab Überleben 2 und Schienen ab 3 gehen, dass Medizin Schmerztabletten bezahlt und dass versorgte Wunden sich seltener entzünden. Damit lässt sich beim Helfen (P170) „versorgen“ nicht von „nichts tun“ unterscheiden. | Startwerte. Eine Einheit Medizin am Berg ist eine Schmerztablette nach P121. Verbinden dauert 30 Minuten und macht aus 10 % Entzündung 2 % (steht schon). Schienen dauert 1 Stunde und zählt bei Bein, Knie, Handgelenk und Schulter eine Stufe leichter für Gehen und Klettern (siehe Nr. 1). Wärme heißt Zelt oder Schlafsack, dann gelten die Werte aus P63. Wer versorgt ist, hält nach der Tabelle bei P178 eine Spalte besser durch. | ja | ja |
| 5 | Lücke | stört | 18003 bis 18026 (P80), 4372 bis 4378, 4429 bis 4432 (P177), 7540 bis 7541, 14566 bis 14568 (P170) | Die Vorhersage stimmt mit einer Chance je Tag. Was sie zeigt, wenn sie falsch ist, steht nicht da, und auch nicht, in welcher Form sie überhaupt etwas sagt (gut und schlecht, oder auch Sturm). Am Berg kippt das Wetter als Lage, wann man das kommen sieht, steht nur als Vorschlag in der Probetour („1 oder 4 Stunden vorher“). Ob der gilt, ist offen. | Die Vorhersage nennt je Tag die Phase aus P302, also gut, schlecht oder Sturm. Ist sie falsch, nennt sie die Nachbarphase (gut statt schlecht, schlecht statt gut oder Sturm). Den Umschwung am Berg merkt man mit Risikoeinschätzung ab 8 vier Stunden vorher, mit 5 zwei Stunden und bis 3 eine Stunde (Startwerte). Den Vorschlag aus 7540 damit für gültig erklären. | nein | ja |
| 6 | Widerspruch | stört | 18804 bis 18833 (P301), 19236 bis 19252, 8494 bis 8622 (P101 bis P103), 5643 (P221) | Für die Gefahr gibt es drei Maße nebeneinander. P101 bis P103 rechnen die echte Gefahr aus dem Gelände. P301 hat Stufen von 0 bis 10 mit „Chance, dass es einen dort trifft“, aber ohne Bezug, ob je Durchgang, je Stunde oder je Tag. Bei den unkletterbaren Bereichen stehen dazu vier eigene Stufen je Stunde (sicher bis Schusslinie). Wofür welches gilt, steht nicht da. Die Schätzung nach P301 fließt aber in die Gefahr in P170 ein. | Im Spiel kommt die Gefahr nur aus P101 bis P104. Die Stufen aus P301 sind die Schätzung davon und gelten je Stunde im Feld, genau wie Steinschlag in P103. Die vier Stufen bei den unkletterbaren Bereichen als Testwerte der Proben kennzeichnen. | nein | ja |
| 7 | Lücke | stört | 14609 bis 14610 (P170), 7429 bis 7430, 6251 bis 6256, 6345 (P96), 6515 | Im Abstieg gibt es „abklettern“ als Wahl. Ob die Chance an einer Stelle beim Abklettern dieselbe ist wie hinauf und wie lange es dauert, steht nicht da. Geregelt sind nur Gehen bergab (1,67-mal so schnell) und Abseilen (P125). | Startwerte. Abklettern zählt wie Hinaufklettern an derselben Stelle mit einem halben Punkt Abzug ab Wert 3 und dauert 1,2-mal so lang. Bis Wert 2 gilt Gehen bergab nach P96. | nein | ja |
| 8 | Lücke | stört | 6664 bis 6693 (P44), 6734 bis 6738, 6794 bis 6806 (P71), 6884, 6298 bis 6316 (P96) | Die Chance an einer Stelle steht nur für ganze Summen. Die Zuschläge und Abzüge kommen aber in halben und viertel Punkten (Nerven, Einüben, Energie). Wie zwischen zwei Zeilen gerechnet wird, steht nicht da. Nachgerechnet lässt sich die Tabelle ohne Seil (acht gleich schwere Stellen) damit nur ungefähr treffen. Gleichmäßig gerechnet kommen bei Grad 6, gleich gut, Nerven 8 rund 42 bis 52 % statt 48 % heraus, bei Grad 4 nur 5 bis 7 % statt 11 %. Ob die Abzüge für Energie 30, 20, 10 und 0 Stufen sind oder gleichmäßig wachsen, ist auch offen. | Zwischen zwei Zeilen wird nicht geradlinig gerechnet, sondern über das Verhältnis von Klappen zu Nichtklappen. Damit trifft man die Tabelle ohne Seil bei Grad 6 und 7. Die Zeilen für Grad 4 und 5 dann mit dieser Rechnung neu machen. Abzüge für Energie wachsen gleichmäßig zwischen den genannten Werten. | nein | ja |
| 9 | Fehler | klein | 16788 bis 16799 (P316), 16673 bis 16675 (P127), 16707 bis 16717 (P318), ueberschreitung.py (Zeilen 36 bis 38), achttausender_zuschlag.json | Im Beispiel Lhotse-Überschreitung 1963 zählt der Lhotse auf dem Normalweg nur 200. Bis Ende 1962 waren dort aber erst 2 Leute oben. Also gilt die erste Wiederholung auf dem Berg (mal 2), und das sind 400. Zusammen als Erster sind es dann 4.300 statt 3.900. Ohne Flasche kommt zur ersten Wiederholung noch „ohne Sauerstoff“ mal 2 dazu, das sind rund 16.700 statt 14.700. Das Programm prüft die falschen Zahlen. | Zahlen im Text und im Programm berichtigen. | nein | ja |
| 10 | Fehler | klein | 7338 bis 7349, entscheiden.py (stunden_bis_leer) | Bei Ausdauer 10 steht „leer nach 27 Stunden“. Mit 3,8 Energie je Stunde sind es 26. Das Programm übernimmt die 27. | Auf 26 berichtigen. | nein | ja |
| 11 | Fehler | klein | 4947 bis 4949 (P163), 9467 bis 9469 (P66) | Spitzenhochträger (Kraft 6) tragen auf 7.500 m laut Tabelle 21 kg. Nach der Formel (36 kg mal 0,62 mal 0,9) sind es 20 kg. Alle anderen Zahlen der Tabelle stimmen. | Auf 20 kg berichtigen. | nein | ja |
| 12 | Widerspruch | klein | 6201 bis 6209, 7271 bis 7273 | Die Firnflanke mit 400 m dauert knietief über 7.000 m einmal 12 Stunden und einmal rund 13. Nach P96 und P58 sind es 13. | Die ältere Tabelle bei 6209 auf 13 berichtigen. | nein | nein |
| 13 | Widerspruch | klein | 6687, 6298 bis 6316, 6345 (P96), lagerplan/gehzeit.py | Das Planerprogramm rechnet bei einem Punkt unter der Stelle mit 1,2-facher Zeit, die Tabelle der Chance sagt 1,3. Außerdem zählt dort die Höhe bergab voll, laut Text nur halb. Die Tabelle in P96 lässt die Zeile für -1 ganz aus. | Text gilt. Die Zeile -1 mit 1,3 in P96 aufnehmen, das Programm beim Bau angleichen. | nein | nein |
| 14 | Widerspruch | klein | 5911 bis 5912 (P179), 5650 bis 5659, 5663 bis 5664, 5683 bis 5684 (P221, P224), wissen_und_wege.json | Wie weit man sich vom Bild aus irrt, steht dreimal verschieden da. P179 nennt fest 1,5 Punkte und 2 Stufen, P221 eine Tabelle nach Orientierung und Risikoeinschätzung (1,7 bis 1,1 Punkte, 2,5 bis 1 Stufe), P224 sagt „1,1 bis 1,8“. Die Daten haben nur die festen Werte. | Die Tabelle aus P221 gilt. In P179 auf sie verweisen, in P224 „1,1 bis 1,7“ schreiben und die Daten nach Fähigkeit führen. | nein | ja |
| 15 | Widerspruch | klein | 5012 bis 5013 (P215), 19662 bis 19672 (P319) | Für Nebengipfel kommen laut P215 „eine oder zwei“ echte Routen hinein. Nach P319 kommen im Himalaya und Karakorum alle echten Routen hinein. Betrifft im Prototyp etwa Lhotse Shar. | P319 gilt, weil neuer. In P215 darauf verweisen. | nein | nein |
| 16 | Lücke | klein | 4621 bis 4622 (P178), 4462 bis 4463 (P177) | Rest von v1 Nr. 47. Wer auf eigene Faust zum Gipfel geht, „verliert beim Leiter Vertrauen“, aber wie viel, steht nicht da. | Wie bei der gebrochenen Umkehrzeit, also zählt es wie ein gebrochenes Wort, und ging es gut, kostet es nur 5 Vertrauen. | nein | ja |
| 17 | Lücke | klein | 15066 bis 15071 (P170, P179), entscheiden.py (findet_vermissten), wissen_und_wege.json | Rest von v1 Nr. 13. Die Grenzen der Suche (nie unter 1,5 %, nie über 94 %) und der Wert für Wind mit Schnee (60 Felder je Stunde) stehen nur in Programm und Daten. Umgekehrt fehlt Nebel in den Daten bei den Feldern je Stunde. | Beides in den Text, Nebel in den Daten wie Schneefall (80 Felder). | nein | ja |
| 18 | Lücke | klein | 14628 bis 14630, 14558 bis 14564 (P170), 9724 bis 9726 (P151) | In der Gefahr auf dem Stück zählen Sturz, Stein, Lawine, Serac und Spalte. Wechte und altes Seil fehlen, obwohl beide eine eigene Lage „Gefahr voraus“ auslösen. Der Zuschlag von 10 Punkten für Vorsichtige, Ängstliche und Verantwortungsbewusste, wenn keine Rettung kommen kann, fehlt in der Tabelle von P170 und in den Daten. | Wechte (P114) und Fixseil (P99) in die Summe aufnehmen. Die 10 Punkte als eigene Zeile in P170 und in entscheiden_am_berg.json eintragen. | nein | ja |
| 19 | Lücke | klein | 14650 bis 14664 (P170), 7962 bis 7970, 8038 (P63), entscheiden.py (gefahr) | „Kälte und Erfrierung leicht, mittel, schwer“ hat nur eine Zeile, es gibt aber zwei Skalen (Unterkühlung ab 34, 60, 82 und Erfrierung ab 40, 70, 100). Wie es „dem Schlechtesten in der Gruppe“ geht, ist nur im Programm festgelegt (die höchste Stufe aus Verletzung, Kälte und Höhe). Sehr schwer verletzt fehlt im Text, in den Daten zählt es wie schwer. | Es zählt die schlimmere der beiden Kälteskalen, tief erfroren als mittel. Den Satz aus dem Programm übernehmen und „sehr schwer wie schwer“ dazuschreiben. | nein | ja |
| 20 | Widerspruch | klein | 7110 bis 7115, 14588, 15072 bis 15075 (P170) | Nach der Tabelle der Fähigkeiten verfehlt man die Linie nur auf unbekanntem Gelände. Nach P170 verirrt man sich bei Nacht, Nebel und Sturm auch auf bekannten Routen, nur bei guter Sicht dort nie. | Die Linie verfehlt man bei jeder Sicht nur auf unbekanntem Gelände (Zeitverlust, Stelle 1 schwerer). Bei Nacht, Nebel oder Sturm wird daraus „verirrt“, dann auch auf bekannten Routen. | nein | ja |
| 21 | Lücke | klein | 7353 bis 7369, 7062 bis 7070, 7183 bis 7195 | Eine Pause bringt in der ersten Stunde 8, „jede weitere 4, dann 2“. Ab wann 2 gilt, fehlt. Wie die Höhe die Nacht verkürzt, steht nur fürs Zelt, nicht für Hütte, Biwak, Windmauer oder Hängematte. | Zweite und dritte Stunde je 4, danach 2. Andere Plätze verlieren in der Höhe im selben Verhältnis wie das Zelt (auf 7.300 m also 12 von 40). | nein | ja |
| 22 | Lücke | klein | 6152 bis 6156, 14570 bis 14573 (P170) | Beim Hunger löst „eine Stufe schlimmer“ eine Lage aus, die Stufen sind aber nicht festgelegt. Ab 1,5 fehlenden Rationen „sinkt die Ausdauer“, ab 3 auch Kraft und Nerven, ohne Zahl. | Startwerte. Stufen leicht ab 0,5, mittel ab 3 und schwer ab 10 fehlenden Rationen. Ab 1,5 Ausdauer 0,5 weniger, ab 3 dazu Kraft und Nerven je 0,5. | nein | ja |
| 23 | Lücke | klein | 8048 bis 8077, 8095 bis 8110 (P64), akklimatisieren_probe.py | Die Anpassung steht als Anteil je Woche, gerechnet wird aber jeden Tag. Wie, steht nur im Programm (je Tag 1 minus (1 minus Wochenanteil) hoch ein Siebtel). Ebenso, wie das Glück der Tour gezogen wird (Dreieck zwischen 0,75 und 1,35 mit 1 in der Mitte). | Beides in den Text übernehmen. | nein | ja |
| 24 | Lücke | klein | 3610 bis 3613 (P99), 6706 bis 6727 (P71), 7084 bis 7085, 6951 | Rutscht jemand ohne Seil im Firn oder im Gehgelände aus, ist offen, was dann gilt. Die Absturztabelle nach Grad gilt fürs Klettern. Ob man sich mit dem Pickel fängt, steht nur beim gerissenen Fixseil (harter Firn 10 %, weicher 50 %). „Einen Rutsch im Firn halten“ bei Eis hat keine Zahl. | Die Werte aus P99 gelten für jeden Sturz im Firn, dazu 5 % mehr je Punkt Eis über 5. Wer sich nicht fängt, stürzt ab. | nein | ja |
| 25 | Lücke | klein | 6539 bis 6549 (P37), 6592 bis 6616 (P124) | Gehen zwei gleichzeitig am Seil, zählt „Haken oder Schlingen dazwischen“. Wie viele Teile dann stecken, steht nicht da. Die Regel in P124 gilt fürs Sichern im Vorstieg. | Startwert. Ein Teil je 25 m, wo das Feld Sicherung zulässt, die Zeit dafür nach P124. | nein | ja |
| 26 | Lücke | klein | 9115 bis 9116 (P139), 1221 bis 1229 | Der Helm macht Gehirnerschütterungen „halb so oft“, wie das gewürfelt wird, fehlt. Prellung, Knie, Hand und Gesicht teilen sich bei leichten und mittleren Verletzungen „die Hälfte der Fälle“, aber nur als Vorschlag und ohne Verteilung. | Wird mit Helm eine Gehirnerschütterung gezogen, wird zu 50 % neu gezogen. Die vier leichten Arten bekommen je 12,5 %, der Rest der Tabelle zählt halb. Als Startwert festlegen. | nein | ja |

## Die 61 Funde aus v1

Die Zeilen beziehen sich auf v428.

| v1 | Stand | Wo in v428 |
|---|---|---|
| 1 | behoben | 14612 bis 14618 |
| 2 | behoben | 4535 bis 4539 |
| 3 | behoben | 14606 bis 14607, 4440 bis 4444 |
| 4 | behoben | 14891 bis 14894, entscheiden.py |
| 5 | behoben | 15011 bis 15015 |
| 6 | behoben | 14644 bis 14646, entscheiden.py (Rest siehe Nr. 3) |
| 7 | behoben | 15072 bis 15078 |
| 8 | behoben | 14893, 15097 bis 15103 |
| 9 | behoben | 4210 bis 4214, 4248 bis 4250 |
| 10 | behoben | 4250 bis 4256 |
| 11 | behoben | 4391 bis 4397, 4623 bis 4624 |
| 12 | behoben | 14887 bis 14889, 4189 bis 4195 |
| 13 | teilweise | 15066 bis 15071, Rest siehe Nr. 17 |
| 14 | behoben | 14641 bis 14642, 8720, Daten |
| 15 | behoben | 14570 bis 14577 |
| 16 | behoben | 14729 bis 14732 |
| 17 | behoben | 3225 bis 3228, 15127 |
| 18 | behoben | 3251 bis 3253 |
| 19 | behoben | 14704 bis 14707, Daten und entscheiden.py |
| 20 | behoben | 4444, leiten.py |
| 21 | behoben | 4666 bis 4669 |
| 22 | behoben | 14957 bis 14967 |
| 23 | behoben | 3423 bis 3428, 15006 bis 15011 |
| 24 | behoben | 4282 bis 4284, 3765, 4829 |
| 25 | behoben | 14881 bis 14883 |
| 26 | behoben | 4104 bis 4109 |
| 27 | behoben | 15033 bis 15035 |
| 28 | behoben | 3985 bis 3990 |
| 29 | behoben | 3944 bis 3949 |
| 30 | behoben | 4583 bis 4584 |
| 31 | behoben | 14907 bis 14909 |
| 32 | behoben | 14725 bis 14728 |
| 33 | behoben | 6022 bis 6023, 14714 bis 14715 |
| 34 | behoben | 14691, 14698 bis 14702, 14659 bis 14660 |
| 35 | behoben | 14711 bis 14716, Programm passt |
| 36 | behoben | 14744 bis 14760, 3288 |
| 37 | behoben | 14720 bis 14721 |
| 38 | behoben | 15027, 8172 bis 8174 |
| 39 | behoben | 4551 bis 4552, krise.py |
| 40 | behoben | 3579 bis 3580, 8707 bis 8708 |
| 41 | behoben | 4249, leiten.py |
| 42 | behoben | 4431, leiten.json |
| 43 | behoben | 15076 bis 15078 |
| 44 | behoben | 4576 bis 4578 |
| 45 | behoben | 3457 bis 3460 |
| 46 | behoben | 4233, 4436 bis 4437, 4529 bis 4531, 3455 |
| 47 | teilweise | 3450 bis 3452, Rest siehe Nr. 16 |
| 48 | behoben | 15156 |
| 49 | behoben | 3903 bis 3905 |
| 50 | behoben | 4711 bis 4712 |
| 51 | behoben | 8891, versuche.json |
| 52 | behoben | 486 bis 487, 505, 544 bis 545, 8275, 4259 bis 4260 |
| 53 | behoben | 3552 |
| 54 | behoben | 8329 bis 8333 |
| 55 | behoben | 4552 bis 4554 |
| 56 | behoben | 3372, leiten.py |
| 57 | behoben | 4231 bis 4232 |
| 58 | behoben | 4274 bis 4275 |
| 59 | behoben | 4298 bis 4301 |
| 60 | behoben | 1010, 4793 |
| 61 | behoben | entscheiden.py, expedition_probe.py |

## Nachgerechnet und richtig

Gehzeiten und das Hüttenbeispiel (P96), Schnell gehen, Höhe beim Klettern, Umkehrzeit und Aufbruch am Everest (P176, P177, P302), Fixseile altern und Prüfen (P69), Erkennen von Schäden (P99, P104), Rückmarsch und Heimweg allein (P184, P192), Lasten nach Kraft und Höhe (P66) bis auf Nr. 11, Hochträger auf 6.500 m, Beispiel Südsattel, Rettung vom Südsattel (P72), Versicherung, Lawine und Verschüttung (P72), Seracs (P102), Spalten mit Alpen- und Khumbu-Probe (P112), Spalte allein (P113), Auszehrung und Festsitzen (P60, P61), Unterkühlung (P63), Spurenarbeit und Schnee in der Spur (P58), Firnflanke, Abseilen (P125), Griffausbruch ohne Seil, Chance mit bis zu fünf Versuchen, Höhenabzug nach Fähigkeit, Bild erkennen (P221), Verletzungsanteile (alle Spalten 100 %), Everest 1963 im Wert, Profil Höhe mit 50 Punkten.

## Was nicht geprüft werden konnte

- Die Tage im Planer (3716 bis 3849), die 250 kg im letzten Lager und die Proben zu Höhenkrankheit, Erfrierungen und Ödem. Dafür müssten die Proben neu laufen, und dafür war kein Auftrag.
- Die Erkennung vom Basislager und vom Tal (8731 bis 8739) und die Gefahren an echten Bergen (8766 bis 8817). Dafür braucht es das Gelände.
- Die Verweise mit § auf das alte Regelwerk, es liegt nicht im Repo.
- Ob die Zahlen gut zusammenwirken. Das ist Eichen.

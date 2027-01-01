# RED Prototyp, Prüfer 9, Oberfläche
**Stand: 1. Januar 2027. Fertig.**

## Das Wichtigste in einfachen Worten
61 Funde. 1 davon schwer (A), 23 mittel (B), 37 klein (C). Kein Absturz, kein kaputter Spielstand.

1. Ein gestorbener Partner bleibt in der Mannschaft. Er bekommt einen Rucksack und steht auf der nächsten Tour in der Seilschaft (21).
2. Nach Rettung, Suche oder Tod stimmt das Erzählte oft nicht. Namen fehlen, die Reihenfolge ist falsch, man liest „nur du“ und gleich dahinter, dass andere da sind (1, 2, 5, 24). Bei zwei gleichen Vornamen weiß man nicht, wer gestorben ist (8).
3. Der Bericht verschweigt oder verdreht. Bei mehreren Zielen sieht man nur das erste (3). Der Todestag kann einen Tag zu früh stehen (4). Bei Toten steht „keine Verletzungen“ (23).
4. Man wird nicht oder zu spät gewarnt. Ein Partner mit Beinbruch geht wieder mit (22), eine Tour startet, obwohl niemand vorsteigen kann (9), es ist weniger Essen gepackt als Nächte angesagt sind (33).
5. Knöpfe überraschen. Ein Doppelklick am Berg trifft zwei Entscheidungen (42). „Rush through“ ist meist nicht schneller (38). Auf dem Abstieg wird weiter Aufstieg angeboten (49). Ein Pfeil nach links geht vorwärts (52).
6. Texte und Kästen sind oft abgeschnitten, ohne Zeichen, dass es weitergeht (13, 14, 19, 32, 39, 47). Lange Namen liegen übereinander (58).
7. Das deutsche Spiel ist halb englisch (12). Das ist so geplant, sieht aber wie ein Fehler aus.

Gut ist: Jede Seite hat einen Weg zurück. Laden bringt die Seite wieder (eine Ausnahme, 57). Nur Ansehen ändert nichts Sichtbares. In den anderen Bildschirmgrößen ist jede Seite gleich aufgebaut, auf Englisch und auf Deutsch verglichen. 2910 Rucksäcke nachgerechnet, alle Gewichte stimmen.

**Was du entscheiden solltest.** Nichts Dringendes. Zu 12 (halb deutsch) mein Vorschlag, bis Deutsch fertig ist, die Sprachwahl Deutsch auszublenden.

Gespielt wurde unter Linux mit dem echten Spielkern und der echten Oberfläche, bedient über die Knöpfe. Am Spiel wurde nichts geändert. Bauen ging mit 0 Warnungen und 0 Fehlern. Wo etwas in einen Spielstand geschrieben wurde (lange Namen, ein Toter, ein Beinbruch), steht es dabei.

## Geprüfte Zeilen je Liste
Die Listen erzeugt [listen.py](redproto9/listen.py).

| Liste | Zeilen | davon wirklich im Spiel geprüft | Rest |
|---|---|---|---|
| [1 Seiten und Zustände](redproto9/listen/1_seiten.md) | 665 Felder | 370 (284 ohne Fund, 34 mit Fund, 52 Vergrößerung nur nachgestellt) | 162 gibt es nicht, 133 nicht im Prototyp |
| [2 Knöpfe](redproto9/listen/2_knoepfe.md) | 151 Auswahlen, 703 Knopfzeilen, 75 Pfeilpaare | 137 Auswahlen, 661 Knopfzeilen (588 einmal und zweimal gedrückt, 73 nur in Läufen), 75 Pfeilpaare | 14 Auswahlen nicht im Prototyp oder nicht drückbar, 42 Knöpfe grau (Liste 5) |
| [3 Ansehen ändert nichts](redproto9/listen/3_ansehen.md) | 161 | 161 | 0 |
| [4 Dieselbe Zahl überall](redproto9/listen/4_zahlen.md) | 123 Vergleiche | 123 | Geld zeigt der Prototyp nicht |
| [5 Was nicht geht](redproto9/listen/5_was_nicht_geht.md) | 101 | 101 | 0 |
| [6 Wege](redproto9/listen/6_wege.md) | 35 Seiten | 28 | 7 nicht im Prototyp. Laden nach Linie und 3D nicht nachgestellt |
| [7 Meldungen](redproto9/listen/7_meldungen.md) | 2347 | 1589 am Bildschirm gesehen | **704 nie ausgelöst, davon nur den Wortlaut gelesen.** 54 sind bloße Wortbausteine |
| [8 Einheitlich](redproto9/listen/8_einheitlich.md) | 29 | 29 | 0 |

Die schwächste Stelle ist Liste 7. Bei den 704 Meldungen weiß ich nicht, ob sie im richtigen Augenblick kommen und wie sie auf dem Bildschirm aussehen.

## Je Fehlerart
| Art | gesucht mit | Funde |
|---|---|---|
| 7 Keine Rückmeldung | 703 Knopfzeilen, vorher und nachher verglichen | 18, 56 |
| 8 Folgen vorher unsichtbar | alle Knöpfe, Dauer am Berg 45 mal verglichen, jeder Doppelklick | 35, 38, 42 |
| 9 Anzeige passt nicht zur Rechnung | Liste 4. Chancen aus 1000 Würfen habe ich nicht nachgerechnet, der Prototyp zeigt keine Prozente | 4, 10, 23, 33, 36, 49, 60, 61 |
| 16 Prüfung kommt nach der Zusage | Liste 5 | 9, 22, 34 |
| 17 Falsche Reihenfolge | Tagebücher und „Danach“ aller Läufe. Leute in anderer Reihenfolge rechnen ist Sache eines anderen Prüfers | 2 |
| 18 Harte Sperre ohne Grund | 101 graue Wahlen | 26, 48, 55 |
| 20 Beschriftung falsch herum | 75 Pfeilpaare, jeder Schalter | 52 |
| 21 Meldung ohne Zusammenhang | 1589 gesehene Meldungen | 1, 3, 5, 6, 7, 8, 24, 25, 28, 30, 31, 40, 41, 44, 45, 53 |
| Oberfläche (abgeschnitten, übereinander, Sprache, Wortwahl) | alle Bilder angesehen | 11, 12, 13, 14, 15, 16, 17, 19, 20, 21, 27, 29, 32, 37, 39, 43, 46, 47, 50, 51, 54, 57, 58, 59 |

## Nicht behoben (aus RED5)
| Alte Nummer | Stand | hier |
|---|---|---|
| 62 Krank, aber „ausgeruht“ | bei Höhenkrankheit steht weiter „rested“ | 45 |
| 75 Nächte widersprechen sich | Plan, Karte und Essen passen nicht zusammen | 33 |
| 108 Uhrzeiten laufen zurück | in 43 geöffneten Tagebüchern richtig, nur kurz vor Mitternacht falsch | 4 |
| 119 Höhen in Namen ohne Umrechnung | bei einzelnen Lagern noch Meter | 61 |

Die anderen 31 alten Oberflächenfehler. **Selbst gesehen, behoben:** 24, 27, 30, 32, 33, 34, 39, 64, 74, 77, 81, 84, 86, 88, 89, 90, 93, 95, 97, 98, 114, 117, 120, 127, 132. **Nicht selbst nachgestellt** (es gibt dafür Prüfungen im Projekt, ich habe sie nicht als Beweis genommen): 40, 42, 73, 82, 87, 96.

## Was ich nicht prüfen konnte, nur unter Windows zu sehen
- Das Fenster selbst, Vollbild und Fenstermodus.
- Die echte Vergrößerung auf 125 und 150 %. Ich habe nur gleich große Flächen nachgestellt.
- Der Knopf „Open the folder with saved games“.
- Ob „Quit“ und das Kreuz das Programm wirklich schließen.
- Die echten Gesichter und das Gelände im Bericht. Die Gesichter hatte ich für die langen Läufe ausgeschaltet.

## Fünf Aufgaben als Neuling

Siehe [aufgaben.md](redproto9/aufgaben.md).

## Funde

Schwere A heißt Absturz, kaputter Spielstand oder klar falsches Ergebnis. B heißt etwas fehlt, geht nicht oder der Spieler wird übergangen. C heißt klein.
„Startzahl“ ist die Zahl, mit der man dasselbe Spiel noch einmal bekommt. Der Name dahinter ist der Lauf in [spieler.py](redproto9/spieler.py).

### 1. Namen fehlen in „Was danach geschah“ (B, Art 21)
Startzahl 12 (exp_everest_de), Expedition zum Everest, später Notfall am Nuptse.
Erwartet war, wer gesucht und wer gefunden hat. Zu sehen ist „ging mit anderen los, um dich zu suchen.“ und „hat dich gefunden, als du noch gelebt hast.“
Ursache in `kern/Notfall/Nachspiel.cs`. Der Name wird nur unter Leuten gesucht, die nicht zur eigenen Gruppe gehörten. Sucht ein eigener Partner, bleibt er leer.
Wo noch: alle Sätze mit Namen an dieser Stelle (gefunden, tot gefunden).
Vorschlag: den Namen auch für eigene Partner einsetzen.

![](redproto9/bilder/F01_F02_danach.jpg)

### 2. „Was danach geschah“ ist nicht der Reihe nach (C, Art 17)
Derselbe Lauf. Oben steht der 20. August, darunter der 26. und 27. Juli.
Ursache in derselben Datei. Die erste Zeile wird immer oben eingefügt, egal von wann sie ist.
Bild siehe Fund 1.

### 3. Bericht mit mehreren Zielen zeigt nur das erste (B, Art 21)
Startzahl 3 (tour_nose_de) und 12 (exp_everest_de), auch mit drei Zielen in der Prüfung des Projekts.
Zu sehen ist Ziel 1 und darunter nichts, was auf mehr hinweist. Der Kasten zeigt 600 von 1756 Bildpunkten. Bild und Unterschrift links gehören zum letzten Berg.
Vorschlag: oben eine Zeile je Ziel mit Ausgang, und das Bild passend zum gewählten Ziel.

![](redproto9/bilder/F03_bericht_ziele.jpg)

### 4. Todestag im Bericht einen Tag zu früh (B, Art 9)
Startzahl 5 (tour_eiger_de). Am 8. März gegen 23 Uhr lebt die Figur noch. Am 9. März ist sie tot. Im Bericht steht „8. März, 0 Uhr“.
Ursache in `kern/Seiten/Formate.cs` (Todeshergang). Die Uhrzeit wird auf volle Stunden gerundet. Aus kurz vor Mitternacht wird 0 Uhr, der Tag bleibt der alte.
Wo noch: im Tagebuch. Im Lauf ret_voraus steht „12 am, César goes down to get help for you“ ganz unten unter dem 1. Juli, hinter „8 pm“, gehört also an den Anfang des 2. Juli. Dazu jede Stelle, die so rundet, zum Beispiel `SpielwerteAbenteuer.cs` (nur gelesen, Verdacht).

![](redproto9/bilder/F04_a_tot_am_9.jpg)
![](redproto9/bilder/F04_b_bericht.jpg)

### 5. „Nur du“ und trotzdem sind andere da (B, Art 21)
Startzahl 12 (exp_everest_de). Im selben Absatz steht auf Englisch, dass niemand kommt und nur du da bist, und auf Deutsch „Mitsuo und andere sind bei dir.“
Vorschlag: den Satz über das Alleinsein nur zeigen, wenn wirklich niemand da ist.

![](redproto9/bilder/F05_nur_du.jpg)

### 6. „Ihr seid noch da“, obwohl man allein ist (C, Art 21)
Startzahl 12 (exp_everest_de). Der Satz steht in `texte/de.json` nur in der Mehrzahl.
Wo noch: „Der Sturm geht weiter. Ihr bleibt im Zelt.“ bei einem, der allein durch Neuseeland läuft (Lauf abt_3). Beim Alleingang durch die Antarktis steht „Jemandem geht es nicht gut.“, gemeint ist man selbst (abt_5).

![](redproto9/bilder/F06_ihr_allein.jpg)

### 7. Zwölf Absagen als eine riesige Überschrift (B, Art 21)
Startzahl 12 (exp_everest_de). Das Fenster besteht fast nur aus fetter großer Schrift, immer derselbe Satz je Person.
Vorschlag: kurze Überschrift, darunter je Grund eine Zeile mit den Namen.

![](redproto9/bilder/F07_frage.jpg)

### 8. Gleiche Vornamen sind nicht unterscheidbar (B, Art 21)
Startzahl 12 (exp_everest_de). Im Fenster aus Fund 7 heißt es „Krzysztof sagt“ und „Krzysztof kommt nicht mit“. Gestartet wird „ohne Krzysztof“, danach ist ein Krzysztof dabei. Es sind zwei verschiedene Leute.
Vorschlag: bei Gleichheit den Nachnamen mit nennen.

![](redproto9/bilder/F08_zwei_krzysztof.jpg)

Am schlimmsten ist es bei einem Toten. Es gibt Guoqiang Feng und Guoqiang Jia. Die Meldung heißt „Guoqiang has died. Last place: Camp 3.“, und in der Seilschaft steht „Guoqiang rested“. Man kann nicht wissen, wer gestorben ist (Jia ist es, Feng lebt).

![](redproto9/bilder/F08_guoqiang_tot.jpg)

Auch unter den Hochträgern am Makalu stehen zwei „Gang“ und zwei „Guangming“ nebeneinander im Fenster „Who does what today?“.

![](redproto9/bilder/F08_zwei_gang.jpg)

### 9. Tour startet, obwohl niemand vorsteigen kann (B, Art 16)
Startzahl 6 (tour_allein). Beim Packen steht „Ready for the camps“. Gleich nach dem Start heißt es, so komme man nicht weiter, Eisklettern 3 sei nötig und der Beste habe 2.
Vorschlag: das schon vor dem Start sagen.

![](redproto9/bilder/F09_a_packen.jpg)
![](redproto9/bilder/F09_b_geht_nicht.jpg)

### 10. Lagerhöhen verschieden (C, Art 9)
Startzahl 6 (tour_allein). Beim Packen Lager 1 auf 10.531 ft und Lager 2 auf 11.483 ft, im Höhenbild 10.484 ft und 11.505 ft. Bilder siehe Fund 9.

### 11. Nach dem Umstellen bleibt der Bericht halb englisch (B)
Neuling, Aufgabe 5, Startzahl 7. Nach dem Wechsel auf Deutsch und Fuß steht „Bericht“ als Überschrift, die Zeilen bleiben englisch, der höchste Punkt bleibt in Metern. Im Bild daneben stehen Fuß.

![](redproto9/bilder/F11_bericht_englisch.jpg)

### 12. Deutsches Spiel ist halb englisch (Absicht, sieht wie Fehler aus, B)
Geschichten, Sätze der Partner, Tagebuch und „Heute“ sind englisch, teils mitten im deutschen Absatz. Laut `BERICHT_PENDELN.md` und `BERICHT_S5T.md` kommt Deutsch erst später.
Bild siehe Fund 5.

### 13. Abgeschnittene Kästen ohne Zeichen zum Schieben (C)
Zum Beispiel „Wo und wann“. „Bescheid gesagt“ ist halb weg, darunter liegen weitere Zeilen. Dasselbe bei Routenliste, Rucksäcken, Bericht, Tagebuch und Team. In der Routenliste kann auch die gerade gewählte Route außerhalb des Sichtbaren liegen, man sieht nur ihren Rand (El Capitan, Lauf nosede).

![](redproto9/bilder/F13_rollkasten.jpg)

### 14. „Was jetzt?“ drückt den Rest zusammen (C, bei 12 Leuten B)
Das Höhenbild wird winzig und unlesbar. Bei 12 Leuten ist der Teamkasten nach der Rückkehr leer. Bei 3 Leuten ist der dritte abgeschnitten.

![](redproto9/bilder/F14_profil_klein.jpg)
![](redproto9/bilder/F14_b_team_leer.jpg)
![](redproto9/bilder/F14_c_karte_platt.jpg)

### 15. Wetterwörter kleben aneinander (C)
„wechselhaftwechselhaft“. Außerdem läuft der Routenname über die Gipfelbeschriftung.

![](redproto9/bilder/F15_wetterwoerter.jpg)

### 16. Beschriftung links abgeschnitten (C)
Im Höhenbild steht „tufer des Nuptse-Gletschers“.

![](redproto9/bilder/F16_profil_abgeschnitten.jpg)

### 17. „Blass heißt unsicher“ rechts abgeschnitten (C)
Im Bericht, auf jeder Karte links unten. Bild siehe Fund 1.

### 18. „Undo“ tut nichts (C, Art 7)
Neuling, Aufgabe 3. Der Knopf sieht benutzbar aus. Solange man selbst keinen Punkt gesetzt hat, passiert nichts.

![](redproto9/bilder/F18_undo.jpg)

### 19. Namen im Team werden gekürzt oder verschwinden (B)
Steht ein langer Zustand daneben, wird der Name gekürzt, manchmal bis auf zwei Buchstaben.

Auch ein einzelner Mensch mit viel Platz daneben wird zu „Al...“, oder der Name fehlt ganz (Startzahl 25, abt_5). Deshalb Schwere B.

![](redproto9/bilder/F19_name_gekuerzt.jpg)
Auf der Seite am Berg bleibt von „Saburo“ nur „S“ (Durchlauf Startzahl 202).
In der Rettung bleibt von „Ernst“ nur „Er...“, obwohl rechts daneben alles frei ist.

![](redproto9/bilder/F19_name_Er.jpg)

![](redproto9/bilder/F19_b_name_weg.jpg)
![](redproto9/bilder/F19_name_nur_S.jpg)
![](redproto9/bilder/F19_allein_nur_R.jpg)

Auch auf der Seite eines Abenteuers wird aus „Donald“ ein „Do...“, weil „frostbitten toes“ daneben steht.

![](redproto9/bilder/F19_name_nur_Do.jpg)

### 20. „Damit fühle ich mich wohl.“ unter fast jeder Antwort (C)
Auch unter „Rufen und Zeichen geben“ im Notfall. Bild siehe Fund 5.

### 21. Toter Partner bleibt in der Mannschaft (A)
Startzahl 48 (ret_partner). Der Partner bricht sich in der Wand ein Bein, man steigt allein ab. Danach zeigt die Expedition ihn als „tot“ am Ausgangspunkt. Beim Packen bekommt er Ausrüstung, und am 14. Juni steht er in der Seilschaft.
Erwartet war, dass er nicht mehr mitgeplant wird. Das Bein wurde mit der Prüfhilfe gebrochen, alles danach lief normal.
Ursache offen.
Vorschlag: Tote aus Mannschaft, Packen und Seilschaft nehmen und in einem Satz sagen, was aus ihnen wurde.

![](redproto9/bilder/F21_a_tot_im_team.jpg)
![](redproto9/bilder/F21_b_tot_am_berg.jpg)

### 22. Partner mit Beinbruch geht ohne Warnung mit (B, Art 16)
Startzahl 41 (ret_voraus_de). Im Team steht klein „Beinbruch“. Darüber steht „Alles ist gepackt. Los ginge es gegen 7 Uhr.“ Man geht los und hat sofort wieder den Notfall um ihn.
Vorschlag: vor dem Losgehen fragen.

![](redproto9/bilder/F22_beinbruch_losgehen.jpg)

Gleicher Art bei der Suche am Everest. Bei Hugh steht „broken leg, frostbitten toes“. Im Text ist er „up again“, kniet neben Michel, und eine Wahl heißt „Go down and get help“.

### 23. „Verletzungen keine“, obwohl der Tote verletzt war (B, Art 9)
Startzahl 25 (abt_5) und 5 (tour_eiger_de). Vorher stand beim Namen „Verletzung an Hand oder Finger“ oder „erfrorene Zehen“. Beim Abenteuer steht als Todesgrund sogar „Verletzungen“.
Ursache für Abenteuer in `kern/Seiten/Spiel/SpielwerteAbenteuer.cs`, die Liste nimmt nur Lebende auf. Für Bergtouren nicht nachgesehen.

![](redproto9/bilder/F23_keine_verletzungen.jpg)

### 24. Tagebuch schreibt nach dem Tod weiter (B, Art 21)
Startzahl 47 (ret_suche). Gestorben am 1. April. Am 2. April steht „You draw it in the snow with a stick“, als täte man es selbst.

![](redproto9/bilder/F24_tagebuch_nach_tod.jpg)

### 25. „Opa ist zufrieden“, obwohl Opa nicht dabei ist (C, Art 21)
Kindheit, Startzahl 31 (kind_1_de). In der Seilschaft stehen nur das Kind, Hermann und Piero.

![](redproto9/bilder/F25_opa.jpg)

### 26. Grauer Knopf „Das ist mein Plan“ ohne Grund (C, Art 18)
Kindheit, Wochenplan. Nirgends steht, dass man erst einen Tag verteilen muss.
Wo noch: Auf der Seite Charakter werden Eigenschaften grau, sobald das Gegenteil gewählt ist (zum Beispiel „Furchtlos“, wenn „Neigt zu Panik“ oder „Ängstlich“ an ist). Warum, steht auch dort nicht.

![](redproto9/bilder/F26_plan_grau.jpg)

### 27. Hinweiskasten verdeckt die Rucksäcke (C)
Kindheit, erstes Packen.

![](redproto9/bilder/F27_kasten_verdeckt.jpg)

### 28. Die eigene Figur redet mit sich selbst (B, Art 21)
Startzahl 1, The Nose 1968 im Juni mit Lagern und Fixseilen, jeden Tag nur „1 day“ drücken. Am fünften Tag steht da „Not me, you say to Stanislav“. Stanislav ist man selbst. Schon am zweiten Tag heißt es, man lehne ab und sage danach selbst an, wie es weitergeht.
Erwartet war, dass so ein Satz nur kommt, wenn ein anderer leitet. Gefragt wird man dabei auch nicht, es genügt, den Tag verstreichen zu lassen.
Ursache in `kern/Leiten/ExpeditionTag.cs`. Das Ablehnen wird gemeldet, ohne zu prüfen, ob der Ablehnende selbst der Leiter ist.
Wo noch: dieselbe Meldung an drei weiteren Stellen in `ExpeditionLager.cs` und `ExpeditionMorgen.cs` (nur gelesen, Verdacht).
Nachstellen mit [nachstellen_notme.py](redproto9/nachstellen_notme.py).

![](redproto9/bilder/F28_not_me.jpg)

### 29. „Normal Route: Normal Route“ (C)
Englisch, Liste der bekannten Routen, zum Beispiel am Cho Oyu. In den Karten heißen 107 von 9079 Routen „Leichtester Weg: Normalweg …“ oder ähnlich.
Ursache in `kern/Seiten/Spiel/titel.json`. Beide deutschen Wörter werden zu „Normal Route“.
Vorschlag: das doppelte Wort einmal weglassen.

![](redproto9/bilder/F29_normal_route.jpg)

### 30. Fehlermeldung beim Speichern zeigt Programmtext (C, Art 21)
Lässt sich nicht speichern, steht im Fenster „The file '/tmp/…/spielstand' already exists.“ Das ist der rohe Text des Rechners, auch im deutschen Spiel auf Englisch, und er sagt nicht, was man tun kann. Der Fall wurde von der Prüfung des Projekts künstlich hergestellt.
Ursache in `kern/Seiten/SpielkernSeiten.cs` und `kern/Spielstand/SpielkernStaende.cs`, die Meldung des Rechners wird eingesetzt.
Vorschlag: ein eigener Satz, zum Beispiel ob der Ordner schreibgeschützt oder voll ist.

![](redproto9/bilder/F30_speichern_meldung.jpg)

Beim Laden ist es ähnlich (kaputte Dateien von Hand erzeugt). Bei einem halben Spielstand steht auf der Startseite „line 1, position 69031, Expected end of string … BytePositionInLine: 69030“. Fehlt ein Teil, steht ein innerer Name da („one part is missing (szenen_lager)“). Und jedes Mal heißt es „The running game stays as it is“, obwohl auf der Startseite gar kein Spiel läuft. Bei kaputten Einstellungen erscheint derselbe Rechnertext.

![](redproto9/bilder/F30_laden_halb.jpg)

![](redproto9/bilder/F30_laden_kaputt.jpg)

Genauso bei einer kaputten Karte. Auf der Startseite steht dann mit dem Dateinamen „Expected depth to be zero at the end of the JSON payload …“.
### 31. „Fehlt in den Rucksäcken“ sagt nicht, bei wem (C, Art 21)
Legt man die Steigklemmen eines Partners ins Basislager, steht nur „Steigklemmen. Damit steigt ihr an den Fixseilen hinauf.“ Man selbst hat welche, also muss man die Karten durchsehen.
Vorschlag: den Namen mit nennen.

![](redproto9/bilder/F31_fehlt_wem.jpg)

### 32. Wer selbst einteilt, sieht den Knopf zum Einteilen nicht (B)
Expedition zum Everest mit zehn Leuten, Startzahl 1. Man stellt oben im Teamkasten auf selbst einteilen. Danach stehen alle in einer einzigen Gruppe, und „Change“ darunter ist abgeschnitten. Nur der obere Rand des Knopfs ist noch zu sehen. Oben steht nur, dass ohne Anweisung jeder frei hat, aber nicht, wo man die Anweisung gibt.
Erwartet war, dass man nach dem Umstellen sofort einteilen kann.
Ursache offen. Man kommt an den Knopf, indem man im Kasten schiebt, darauf weist nichts hin (wie Fund 13).
Vorschlag ist, den Knopf oben neben den Umschalter zu setzen.
Dazu gehört, dass der Umschalter selbst nur den Zustand nennt („Your climber assigns“, danach „You assign“). Dass man ihn drücken kann, um zu wechseln, sagt er nicht (C).

![](redproto9/bilder/F32_einteilen_change_weg.jpg)

### 33. Es ist weniger Essen gepackt, als der Plan Nächte ansagt (B, Art 9)
Kindheit mit 15 Jahren am Hochkalter. Im Plan stehen 7 Nächte unterwegs, auf der Karte am Berg 6 Nächte bis oben, gepackt ist Essen für 6 Tage.
Auch bei der einzelnen Tour, zum Beispiel am Makalu (31 Nächte, Essen für 19 Tage), am Taboche (32 Nächte, 10 Tage) oder am Nordpfeiler des Eiger (25 Nächte, 17 Tage). Gesehen an allen 16 hohen Bergen, für die beides angezeigt wurde. An den 3 niedrigen Bergen mit Nächten passte es. Gezählt mit `gezielt.py essen_naechte`.
Erwartet war Essen für alle Nächte und einen Tag mehr, so steht es als Regel im Programm. Wenn ein Teil der Nächte unten am Lager verbracht wird, sagt das Spiel das nirgends.
Ursache für niedrige Berge in `kern/Teams/SpielkernTeams.cs`. Unterhalb der Höhe, ab der man sich anpassen muss, wird das Essen nur aus der Gehzeit geschätzt, die Nächte aber anders gerechnet. Ursache bei den hohen Bergen offen.
Vorschlag ist, beide Zahlen aus derselben Rechnung zu nehmen oder dazuzuschreiben, wo die übrigen Nächte gegessen wird.

![](redproto9/bilder/F33_a_essen_plan.jpg)
![](redproto9/bilder/F33_b_naechte_karte.jpg)
![](redproto9/bilder/F33_c_makalu.jpg)

### 34. „Start climb“ sieht drückbar aus und tut nichts (C, Art 16)
Kindheit mit 15 Jahren. Die gewählte Tour dauert länger als die Ferien. Beim ersten Blick auf die Rucksäcke steht das nirgends. Drückt man „Start climb“, bleibt die Seite stehen. Der Hinweis, dass die Tour zu lang ist, steht erst nach einem weiteren Handgriff unten in einem Kasten, und der Knopf bleibt hell.
Erwartet war, dass die zu lange Tour schon bei „Wo und wann“ auffällt oder der Knopf grau ist und den Grund nennt.
Ursache in `kern/Seiten/Spiel/SpielwerteEigene.cs` und `SpielwerteTour.cs` (nur gelesen, Verdacht, dass der Hinweis erst nach dem Packen berechnet wird).

![](redproto9/bilder/F34_a_ohne_hinweis.jpg)
![](redproto9/bilder/F34_b_nach_druck.jpg)

### 35. Zweimal auf eine Route gedrückt, und nichts ist mehr gewählt (C, Art 8)
Liste der bekannten Routen, El Capitan. Ein Druck wählt die Route, ein zweiter nimmt die Wahl zurück. Dann fehlen die Angaben zur Route und der Knopf zum Planen. Wer aus Gewohnheit doppelt klickt, steht vor einer Seite ohne Weg nach vorn außer einer neuen Wahl, und nichts sagt das.
Das Abwählen ist vermutlich Absicht.

![](redproto9/bilder/F35_route_doppelt.jpg)

### 36. Dieselbe Höhe steht zweimal verschieden da (C, Art 9)
Makalu, Planung. Im Höhenbild steht „the Base Camp in the Barun Valley at 4,850 m 4,848 m“, der Name beginnt außerdem klein. Am Hochkalter steht oben 1,658 m und in der Karte darunter „A spot at 1,660 m“, obwohl der Platz die Blaueishütte ist.
Wo das noch vorkommt, sind alle Lager, deren Name schon eine Höhe enthält, und jeder Startplatz ohne eigene Geschichte.
Vorschlag ist, die Höhe nur einmal zu zeigen und am Start den Namen des Orts zu nehmen.
Bild siehe Fund 33.

### 37. Nur Ansehen schreibt etwas in den Spielstand (C)
Profil öffnen, ganzes Tagebuch öffnen oder „Change the route“ öffnen und zurückgehen. Auf dem Schirm ist alles wie vorher, im gespeicherten Stand ist danach etwas anders (welches Profil zuletzt offen war, welches Blatt, ein Entwurf der Linie).
Man merkt davon nichts, und es wird auch nicht nach Ungespeichertem gefragt. Aufgeführt, weil die Regel für diese Prüfung Wort für Wort denselben Stand verlangt.

### 38. „Schnell durch“ dauert genauso lang oder länger als „Weitergehen“ (B, Art 8)
Am Berg stehen beide Knöpfe untereinander, jeder mit seiner Dauer. In den Läufen dieser Prüfung war das 45 Mal der Fall. 28 Mal stand bei beiden dieselbe Zeit, 8 Mal war „Schnell durch“ sogar länger (zum Beispiel 16 statt 15 Stunden, Mont Blanc), nur 9 Mal kürzer.
Erwartet war, dass schnell auch schneller ist, oder dass dasteht, was man sonst davon hat und was es kostet.
Ursache offen. Die beiden Zeiten werden getrennt vorausberechnet (`kern/Entscheiden/BergtourEntscheiden.cs` Zeile 137 und 138). Ob der Unterschied vom Zufall in dieser Rechnung kommt, ist nicht nachgeprüft.
Vorschlag ist, den Knopf nur anzubieten, wenn er wirklich Zeit spart.

![](redproto9/bilder/F38_schnell_laenger.jpg)

### 39. Auf Deutsch ragt die Warnung aus dem Knopf und wird abgeschnitten (B)
Hat eine Wahl zwei Warnungen („Mir wird das zu heiß, aber es könnte gehen. So lange reicht unser Essen nicht.“), läuft die Zeile rechts über den Kasten und den Bildschirmrand hinaus. Das Wichtigste, dass das Essen nicht reicht, ist nicht zu Ende zu lesen.
Nachstellen mit einer Tour am Mont Blanc mit zwölf Leuten auf Deutsch und Fuß (Lauf `tour_zwoelf_de`).
Erwartet war ein Umbruch in die nächste Zeile.
Ursache in `oberflaeche/stil.css`, Zeile 257. Die Warnzeile darf nicht umbrechen (`white-space: nowrap`).
Wo noch, überall, wo unter einem Knopf zwei Sätze stehen.

![](redproto9/bilder/F39_text_abgeschnitten.jpg)

### 40. In „Was danach geschah“ fehlt bei der letzten Zeile das Datum (C, Art 21)
„Deine Leiche wurde geborgen.“ steht ohne Tag da, alle Zeilen darüber haben einen.
Gesehen nach einem tödlichen Absturz am Eiger. Vielleicht ist der Tag absichtlich unbekannt, dann sollte das dastehen.

![](redproto9/bilder/F40_ohne_datum.jpg)

### 41. „Ganze Tour“ öffnet am Anfang ein leeres Fenster (C, Art 21)
Direkt nach dem Losgehen steht am Berg der Kasten „Heute“ mit dem Knopf „Ganze Tour“. Drückt man ihn, kommt ein Fenster mit der Überschrift und sonst nichts. Man weiß nicht, ob etwas nicht geladen hat.
Erwartet war ein Satz wie „Noch nichts passiert“.

![](redproto9/bilder/F41_leeres_tagebuch.jpg)

### 42. Ein Doppelklick am Berg trifft zwei Entscheidungen (B, Art 8)
Man drückt am Berg auf „Go on“ und aus Gewohnheit doppelt. Der zweite Druck trifft den Knopf, der in diesem Augenblick neu an derselben Stelle erscheint, hier „Look for the way“ (den Weg suchen). Diese Entscheidung ist getroffen, ohne dass man sie je gesehen hat, und zurück geht es nicht. Bei anderem Stand kann dort auch Umkehren oder Biwakieren liegen.
Nachstellen mit `redproto9/doppel_berg.py` (El Capitan, Startzahl 1, losgehen).
Erwartet war, dass ein zweiter Druck kurz nach dem ersten nichts tut.
Wo noch, beim Wählen einer Gegend geht das Fenster durch den zweiten Druck gleich wieder auf.
Vorschlag ist, neue Knöpfe erst nach einem kurzen Augenblick annehmen zu lassen.

![](redproto9/bilder/F42_a_ein_klick.jpg)
![](redproto9/bilder/F42_b_doppelklick.jpg)

### 43. Die Gipfelbeschriftung steht mitten in der Überschrift (C)
Im Lager zeigt die Zeichnung vom Berg oben links den Namen von Berg und Route und am Gipfel noch einmal Name und Höhe. Reicht die Überschrift weit nach rechts und liegt der Gipfel hoch im Bild, steht beides übereinander (Gunnbjørn Fjeld, South Side and Southeast Ridge, erste Besteigung).
Erwartet war, dass beides lesbar ist. Vorschlag ist, der Zeichnung oben so viel Platz zu lassen, wie die Überschrift braucht.
Dasselbe bei El Capitan mit eigener Linie und bei Mount Bursik auf Deutsch („Ende der Route“ steht auf dem Wort „Besteigung“).

![](redproto9/bilder/F43_gipfel_in_ueberschrift.jpg)
![](redproto9/bilder/F43_berg_name_und_ende_der_route.jpg)

Auf der Seite Expedition läuft bei einem langen Routennamen die Höhenlinie der Zeichnung durch die Überschrift (Cerro Kishtwar, Northwest Face).

![](redproto9/bilder/F43_routenname_ueber_hoehenbild.jpg)

Auch der Knopf „In 3D ansehen“ liegt auf einer Beschriftung (The Titan, die Höhe am Standort ist nicht lesbar).

![](redproto9/bilder/F43_knopf_ueber_hoehe.jpg)

### 44. Planung zeigt acht Gesichter für neun Leute und bei den Rollen ein Gesicht ohne Wort (C, Art 21)
Startzahl 1, Mount Everest mit neun Leuten, Seite Planung. Bei „Who“ stehen neun Namen und acht Gesichter. Bei „Roles“ steht nur ein Gesicht, ohne Namen und ohne Rolle. Wer was ist, sieht man erst nach „Change“.
Vorschlag ist, bei den Rollen „Name, Rolle“ zu schreiben und bei mehr als acht Leuten „und weitere“ hinter die Gesichter zu setzen.
(Die Gesichter sind im Bild leer, weil das Zeichnen beim Prüfen ausgeschaltet war.)

![](redproto9/bilder/F44_planung_gesichter.jpg)

### 45. Der Partner kommt nicht allein hinunter und steht als „ausgeruht“ da (C, Art 21)
Lauf tour_nose (El Capitan, The Nose). „Isao will not get down alone.“ Rechts steht bei Isao ein grüner Haken mit „rested“. Warum er nicht allein hinunterkommt, steht nirgends.
Erwartet war, dass die Meldung oder die Zeile bei seinem Namen den Grund nennt (Regel 21, wer, was, warum).
Ursache offen.

![](redproto9/bilder/F45_kann_nicht_allein_ausgeruht.jpg)

Dasselbe bei Höhenkrankheit. Martin ist laut Text krank („altitude sickness (mild)“), oben und im Team steht trotzdem „rested“.

![](redproto9/bilder/F45_krank_ausgeruht.jpg)

### 46. Ein langer Routenname ragt aus seinem Kasten (C)
Seite Team, Auswahl der Route für ein zweites Team (Piz Bernina). Der Name läuft über drei Zeilen und steht oben und unten über den Rand des Kastens hinaus.
Erwartet war, dass der Kasten mitwächst oder der Name kleiner wird. Dasselbe bei „Route of the First Ascent: North Flank and West Ridge“ (Puncak Trikora).

![](redproto9/bilder/F46_routenname_aus_kasten.jpg)

### 47. Ein langer Zustand läuft aus dem Bild (B)
Am Berg mit vier Leuten. Bei Nicolás steht „Verletzung an Hand oder Finger“. Der Text läuft rechts über den Kasten und aus dem Bild, sein Name ist ganz weg. Man sieht weder, wen es getroffen hat, noch den ganzen Zustand.
Erwartet war, dass Name und Zustand untereinander stehen, wenn sie nicht nebeneinander passen.

Dasselbe bei der Rettung (Everest, Suche). Die beiden Verletzten, um die es gerade geht, stehen ohne Namen da, nur Gesicht und halber Zustand.

![](redproto9/bilder/F47_zustand_aus_dem_bild.jpg)
![](redproto9/bilder/F47_rettung_namen_weg.jpg)

Unterwegs ohne Klettern schreibt sich der Zustand quer über den Nachbarn, beides ist nicht mehr lesbar.

![](redproto9/bilder/F47_text_ueber_name.jpg)

### 48. „Am Berg“ steht leer in „Wer macht heute was?“ (C, Art 18)
Die linke Spalte hat nur die Überschrift, darunter nichts und kein Satz, warum.
Erwartet war ein kurzer Grund (etwa, dass es an diesem Berg oben noch nichts zu tun gibt) oder gar keine Spalte.

![](redproto9/bilder/F48_am_berg_leer.jpg)

### 49. Auf dem Abstieg schickt das Spiel weiter nach oben (B, Art 9)
Everest, die Expedition ist auf dem Rückweg. Oben steht „The way down“ und „Keep going down“. Gleichzeitig steht unter „What now?“: „Your job today: Move up to camp, Camp 2“, daneben „Next up: Camp 4. Camps still missing: 5.“ und „Tomorrow: Move up to camp“. Drückt man „Go“, steigt die Figur wirklich auf.
Erwartet war, dass auf dem Rückweg keine Aufstiegsarbeit mehr angeboten wird, oder dass dasteht, dass nicht alle umkehren und warum.
Diesen Stand hat das Spiel selbst erspielt (Probe mit dem Programm, ohne Nachhelfen). Ob im Spiel selbst etwas falsch rechnet oder nur die Anzeige, habe ich nicht geprüft.

![](redproto9/bilder/F49_abstieg_und_aufsteigen.jpg)
![](redproto9/bilder/F49_nach_go.jpg)

### 50. Deutsche Ortsnamen in der englischen Fassung (C)
Bei der Suche am Everest steht als Überschrift „Westkar“, mitten in englischem Text. Dieselbe Gegend heißt eine Zeile weiter „Western Cwm“. In den Karten haben rund 3000 von 17000 Orten einen Namen mit deutschen Wörtern ohne englische Fassung (grob über Wörter gezählt, darunter auch echte Eigennamen, die so bleiben dürfen).
Erwartet war der englische Name, wo es einer ist, der nur beschreibt.

![](redproto9/bilder/F50_westkar.jpg)

### 51. Im Kasten „Plan“ wird die Überschrift zusammengequetscht (C)
„Prepare the route“ steht in drei Zeilen untereinander, weil der Text daneben lang ist.
Erwartet war der lange Text unter der Zeile.

![](redproto9/bilder/F51_plan_gequetscht.jpg)

### 52. Bei „What matters to you“ geht auch der Pfeil nach links vorwärts (B, Art 20)
Seite Ziel. Von „The summit“ führt der rechte Pfeil zu „The route“. Der linke Pfeil führt dann nicht zurück, sondern weiter zu „Both“.
Erwartet war zurück zu „The summit“. Alle anderen geprüften Pfeile gehen in beide Richtungen richtig.
Im Programm zählt dieser eine Eintrag immer um eins hoch, egal welcher Pfeil gedrückt wird (`kern/Seiten/Spiel/SpielwerteZiel.cs`, Fall „worum“).

![](redproto9/bilder/F52_pfeil_links.jpg)

### 53. Im Bericht steht unter „selbst entschieden“, was die anderen wollten (C, Art 21)
Die Überschrift heißt „What you decided on your own, and why“. Darunter steht „Around 9 am (Turn back). The others wanted it that way.“
Erwartet war, dass dort nur eigene Entscheidungen stehen oder die Überschrift „Was unterwegs entschieden wurde“ sagt.

![](redproto9/bilder/F53_selbst_entschieden.jpg)

### 54. „Stays at Starting point“ (C)
Seite Packen, dritter Kasten. „Starting“ steht mitten im Satz groß und ohne „the“. Auf Deutsch stimmt es („Ausgangspunkt, bleibt hier“).
Erwartet war „Stays at the starting point“.

![](redproto9/bilder/F54_starting_point.jpg)

### 55. Der Kranke darf Lasten tragen, aber nicht trainieren (C, Art 18)
Martin hat Höhenkrankheit. Im Fenster „Who does what today?“ sind „Train“ und „A short climb nearby“ grau mit „Not while sick or hurt.“. Gleichzeitig bietet dasselbe Fenster ihm „Carry loads, Camp 1“ (etwa 18 Stunden, allein) und „Move up to camp“ an.
Vielleicht Absicht. Für den Spieler sieht es falsch aus, weil nirgends steht, warum Lasten tragen krank gehen soll.

![](redproto9/bilder/F55_krank_lasten.jpg)

### 56. Laden tut nichts und sagt nichts (C, Art 7)
Fehlt im Spielstand der ganze Inhalt (von Hand erzeugt), bleibt man nach „Load“ auf der Startseite und es erscheint keine Meldung.
Erwartet war ein Satz, dass der Spielstand beschädigt ist, wie bei den anderen Schäden.

![](redproto9/bilder/F56_laden_still.jpg)

### 57. Nach dem Laden fehlen hinter „Whole trip“ die Beschriftungen (C)
Am Berg ist „Whole trip“ offen, man beendet das Spiel und drückt „Load“. Das Fenster ist wieder da, aber dahinter sind die drei Knöpfe oben leer, und „Backpacks“, „Rope team“, „Today“ und „Whole trip“ fehlen. Nach dem Schließen des Fensters ist alles wieder da.
Erwartet war dieselbe Seite wie vorher, mit Text.
Vermutete Ursache in `oberflaeche/seite.js` und `bausteine.js`. Es gibt nur einen Vorrat an Wörtern, und die des Fensters ersetzen die der Seite darunter.
Dazu gehört eine Kleinigkeit auf der Routenseite. Nach dem Laden ist keine Route mehr gewählt, Linie, Angaben und Knopf zum Planen sind weg.
Alle anderen offenen Fenster und Fragen kommen nach dem Laden richtig wieder. Nur das Menü bleibt zu, das ist so gewollt. In meiner ersten Fassung stand hier mehr, das war ein Fehler in meinem Test (ich hatte vor dem Laden nicht richtig beendet).
![](redproto9/bilder/F57_leer.jpg)
![](redproto9/bilder/F57_route.jpg)

### 58. Lange Namen liegen im Rollenfenster übereinander (B)
Das Spiel lässt 30 Zeichen für Vor- und Nachnamen zu. Mit langen Namen stehen im Fenster „Who is in charge of what?“ sechs Namen ineinander, keiner ist lesbar.
Die langen Namen sind hier in den Spielstand geschrieben. Selbst eintippen kann man sie auch.

![](redproto9/bilder/F58_rollen_lange_namen.jpg)

### 59. Langer Name läuft aus dem Knopf (C)
Auf der Routenseite läuft „Let Maximiliano-Wolfgang suggest“ rechts aus dem Knopf und aus dem Bild, „suggest“ fehlt ganz.
Auch auf der Karte ist die Reihe der Namen links abgeschnitten.

![](redproto9/bilder/F59_name_zu_lang.jpg)

### 60. Grüner Haken beim höchsten Punkt, obwohl die Tour gescheitert ist (C, Art 9)
El Capitan, allein losgegangen, noch am Start vom Steinschlag getroffen. Im Bericht steht „You did not come back“, darunter „Highest point“ mit grünem Haken. Der Haken sieht aus wie „geschafft“, er steht aber bei der Höhe des Startplatzes.
Erwartet war der Haken nur beim erreichten Gipfel.
Ursache in `kern/Szenen/Tourende.cs`, die Zeile „höchster Punkt“ bekommt dieselbe Art wie die Zeile „Gipfel“.
![](redproto9/bilder/F60_haken.jpg)

### 61. Auf „Fuß“ steht ein Lager trotzdem in Metern (C, Art 9)
Mount Everest, Südsattel-Route, Einstellung „Feet and Fahrenheit“. Beim Packen stehen alle Lager in Fuß, nur „Camp 4, on the Lhotse Face at 7,150 m“ steht in Metern, mitten zwischen 22,572 ft und 24,573 ft.
Erwartet war Fuß. Die Höhe steckt fest im Namen des Lagers. Das ist der alte Fehler 119, er ist nur zum Teil behoben.
Ursache offen. Wo noch, jeder Lagername aus den Karten, der eine Höhe enthält (siehe auch Fund 36).
![](redproto9/bilder/F61_meter.jpg)

## Verdacht, nicht sicher nachgestellt

Am Everest kam die Frage „You are too ill or too badly hurt to stay at base camp“ (zu krank fürs Basislager), während dahinter noch stand, dass der Kranke in Lager 1 ist. Darunter wird „I carry on“ angeboten, also weitermachen, was zu „zu krank zum Bleiben“ nicht passt. Einmal gesehen.

![](redproto9/bilder/V1_zu_krank.jpg)

## Nur mit künstlichem Fall gesehen, nicht gewertet

Lässt die Prüfhilfe alle auf einmal oder nur die eigene Figur sterben, fragt das Spiel den Toten „Wie ist der Plan?“, und der Bericht nennt keinen Tod, sondern „umgekehrt“ oder „heil unten“. Darunter erzählt „Was danach geschah“ vom eigenen Tod. Nachgelesen liegt das an der Prüfhilfe, weil sie den Tod am Spielablauf vorbei setzt. Bei echten Toden in den Läufen stimmte der Bericht.

In meinen Bildern sind die Gesichter einfarbige Flächen, weil ich das Zeichnen der Gesichter für die langen Läufe ausgeschaltet hatte. Das ist kein Fund.


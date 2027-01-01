# Bericht RETTUNG (und FIX-13 Teil D)

Stand 01.01.2027, Chat S4c. Alle Punkte 0 bis 7 sind gebaut, dazu die Funde 2, 16 und 61. Geeicht wurde nichts. Durchgespielt wurde über die echten Knöpfe, mit `python3 spiel/probe_oberflaeche.py --nur rettung`. Damit nicht hunderte Touren nötig waren, stellt das Testprogramm die Notlage her, danach wird nur noch geklickt.

## Was jetzt anders ist

| Punkt | Im Spiel |
|---|---|
| 0 Lawinen | Ursache waren die alten Karten, zu wenige Hänge in den Prüfungen und ein Regelfehler. Beide Prüfungen messen jetzt an mehreren Hängen. Annapurna und K2 sind neu gemessen, `BERICHT_LAWINEN.md` ist berichtigt |
| 1 Bemerkt werden | Vor dem Losgehen steht auf „Wo und wann“ die Zeile „Bescheid gesagt“. Wer nichts sagt, den sucht niemand. Von selbst erkennt die Not nur, wer ganz nah ist, sonst braucht es Rufen, Zeichen, Fernglas oder Funk |
| 2 Festsitzen | Geht es weder hinauf noch hinunter, kann man stehen bleiben und um Hilfe rufen. Auf einem Band hält man Stunden durch, an kleinen Griffen Minuten. Mit und ohne Seil und für alle gleich |
| 3 Wie schnell Hilfe kommt | Loskommen, Fahrt oder Flug, Zustieg und Weg in der Wand, je nach Ort und Jahr. An der Nose ist jemand 1972 nach einem Alarm am Morgen am Nachmittag beim Verletzten, 2013 schon am Vormittag |
| 4 Einsatz | Oben steht das Ziel: Lage klären, wer geht, was ihr mitnehmt, hinkommen, finden, versorgen, hinunterbringen oder warten. Daneben steht in jedem Schritt der Knopf „Einsatz abbrechen“. Es gilt für das eigene Team, für andere Teams und wenn man selbst Hilfe braucht |
| 4 Suche der Expedition | Kommt jemand nicht zurück, sagt der Spieler, ob er selbst geht oder die anderen. Der Leiter kann auch warten oder aufhören. Geht er selbst, weiß er nicht, wo sie liegen. Ist jemand gefunden, tragen sie ihn, oft über Tage |
| 5 Nach dem Unglück | Erst was geschah, dann die Frage, dann das Ergebnis, nach Lawine, Spaltensturz und Absturz. Niemand gräbt mehr von allein |
| 6 Nach dem eigenen Tod | Bei der einzelnen Tour steht im Bericht der Knopf „What happened after“. Er zeigt nur, was die anderen wissen. Wer nie gefunden wird, gilt dort als vermisst. Im World Mode ist nur der Kern da, die Seite ist als Anfrage 98 eingetragen |
| 7 Zwei Fehler | Siehe Funde 2 und 16 |

## Die drei Funde aus RED 5

| Nr. | Stand | Was der Spieler jetzt sieht | Wo noch gefunden | Prüfung |
|---|---|---|---|---|
| 2 | behoben | Warten vor dem Losgehen zählt nicht mehr. Gesucht wird erst, wenn er nach dem wirklichen Losgehen überfällig ist | Auch „wach seit“ und die Höchstdauer der Tour rechneten vom alten Beginn, ebenfalls behoben | `WieSchnellTests` |
| 16 | behoben | Wer gefunden wird und nicht allein hinunterkommt, wird geholt. Kommt der Hubschrauber nicht so hoch, erfährt er es über Funk, sonst steht es später unter „What happened after“ | Alle Berge und Teams | `WieSchnellTests` |
| 61 | behoben | Es zählt nur, was gemeldet oder gesehen wurde. Wer verletzt gemeldet ist, auf den hofft man kürzer | Einzelne Tour und Expedition | `WieSchnellTests` |

Zu Fund 16 ehrlich: Mit dem Werkzeug des Gegenprüfers am Mana Peak werden jetzt 2 von 40 gefunden, vorher 4, und auch diese 2 sterben. Sie liegen auf 6.760 m, zu hoch für den Hubschrauber.

## Vergleichsfälle

| Fall | Ergebnis |
|---|---|
| Free Solo, festgesessen auf einem Band, 2010 | Hält im Mittel 8 Stunden, 12 von 12 werden geholt |
| Free Solo, an kleinen Griffen | Hält im Mittel 17 Minuten, dafür kommt jede Hilfe zu spät |
| Free Solo auf einem Band, 1965 | Niemand kommt rechtzeitig, er muss es wagen |
| Allein, ohne Bescheid | Niemand sucht ihn, er bleibt vermisst |
| Nose, Camp V, Alarm am Morgen | 1972 im Mittel gegen 16 Uhr, 2013 gegen 9:30 Uhr |
| Verschüttet, flach | Ein Helfer rettet 20 von 100, vier retten 27, ohne Helfer überleben 10 |
| Vermisste am Everest | Alle 8 Paare lebend gefunden, 3 davon erst nach mehreren Tagen, weil Sturm war |
| Spieler hilft, eigenes Team | In 4 von 4 Fällen bis zum Ende gespielt |
| Spieler hilft einem anderen Team | 3 von 3 Fällen |
| Spieler bricht ab | Geht in jedem Schritt, die Tour geht danach zu Ende |

## Vorher und nachher

| Berg | Teams oben vorher | nachher | Tote von 100 vorher | nachher | Gerettet vorher | nachher |
|---|---|---|---|---|---|---|
| Everest Süd, 400 Expeditionen | 67 % | 66 % | 0,95 | 0,96 | nicht gezählt | nicht gezählt |
| K2 Abruzzi, 400 Expeditionen | 74 % | 73 % | 2,8 | 2,8 | nicht gezählt | nicht gezählt |
| Eiger-Nordwand, 3.000 Touren | 67 % | 68 % | 3,6 | 4,0 | 45 | 41 |
| The Nose, 6.000 Touren | 61 % | 61 % | 0,10 | 0,17 | 16 | 8 |
| Mont Blanc, 6.000 Touren | 52 % | 52 % | 0,15 | 0,15 | 16 | 17 |

Alle Unterschiede bei den Toten liegen im Zufall. An der Nose sind es aber 20 statt 12 Tote und nur halb so viele Gerettete, das sollte in der Eichrunde mit mehr Touren nachgemessen werden. Bis jemand in Sicherheit ist, dauert es am Mont Blanc im Mittel 3,5 statt 6,0 Stunden, an der Nordwand 56 statt 63.

## Nebenbei gefunden und behoben

- Nach einem Absturz durch eine kleine Lawine oder ein Beben wäre das Spiel am Bericht abgestürzt, weil die Texte fehlten.
- Lag jemand unter dem Schnee, stand auf der Seite „ausgeruht“ und ein Satz, der nicht passte. Jetzt steht dort, wo er liegt.
- Lud man einen Spielstand, während alle bei einem Verletzten waren und sich die Karte inzwischen geändert hatte, ließ er sich nicht öffnen.
- Bei der Hilfe stand als Dauer „bis unten“, obwohl es zum Verletzten ging.

## Fragen, mein Vorschlag ist jeweils eingebaut

1. **Yosemite.** Ab wann gibt es die Kletterer im Camp 4, die Leute aus der Wand holen? Vorschlag: ab 1967, davor dauert es drei Stunden länger.
2. **Hubschrauber am El Capitan.** Ab wann holt er jemanden direkt aus der steilen Wand? Vorschlag: ab 2011, davor setzt er die Retter oben ab.
3. **Wer sagt niemandem Bescheid?** Vorschlag: nur wer allein geht und waghalsig oder furchtlos ist. Der Spieler entscheidet selbst.
4. **Vermisst ohne Bescheid.** Vorschlag: nach 1 Tag, wenn man mit jemandem zusammenlebt, nach 3 Tagen durch Freunde, nach 14 Tagen, wenn man allein lebt.
5. **Wie lange steht man ohne Seil?** Vorschlag: mit mittleren Werten 10 Stunden auf einem Band und 20 Minuten an kleinen Griffen.
6. **Beim Hinunterbringen neu fragen.** Vorschlag: alle vier Stunden, damit man es sich anders überlegen kann.
7. **Helfer verunglücken auf dem Weg.** Vorschlag: ja, mit derselben Gefahr wie jeder andere, und dann kehren sie um.

Alle neuen Zahlen stehen in `ZAHLEN_OFFEN.md`.

## Bilder

| | |
|---|---|
| ![Bescheid gesagt](fotos/rettung/0_bescheid.jpg) | ![Wer geht](fotos/rettung/1_wer_geht.jpg) |
| ![Versorgen](fotos/rettung/2_versorgen.jpg) | ![Abbrechen](fotos/rettung/3_abbrechen.jpg) |
| ![Verschüttet](fotos/rettung/4_verschuettet.jpg) | ![Festsitzen](fotos/rettung/5_festsitzen.jpg) |
| ![Rufen](fotos/rettung/6_rufen.jpg) | ![Suchfrage](fotos/rettung/7_suchfrage.jpg) |
| ![Suche](fotos/rettung/8_suche.jpg) | ![Was danach geschah](fotos/rettung/9_danach.jpg) |
| ![Ohne Bescheid](fotos/rettung/10_danach_ohne.jpg) | |

## Prüfungen

Ein Gesamtlauf, 1.280 Prüfungen grün. Die roten habe ich danach einzeln wiederholt:

| Prüfung | Was es war |
|---|---|
| Zufällige Klicks auf allen Seiten, zwei Prüfungen | Echter Fehler: „Einsatz abbrechen“ ohne laufenden Einsatz brachte eine Fehlermeldung. Behoben, beide grün |
| Sauerstoff abgeben, Überspringen | Die Prüfungen kannten die neue Frage nach dem Versorgen und die Gefahr unterwegs noch nicht. Angepasst, grün |
| Vier Prüfungen mit Zeitgrenze | Der Rechner war ausgelastet, allein laufen sie in der Zeit |
| Vereine und Staaten | War schon vor meinen Änderungen genauso rot, steht für den World Mode in `BRUECKE.md` |
| Zufällige Klicks in der Kindheit | Auf diesem Rechner fehlen Karten einiger Heimatregionen, deshalb wird zu selten geladen |
| Welt nach fünfzig Jahren | **Noch rot, zweimal.** Verglichen werden zwei Wochen 2013 mit zwei Wochen 1963. 2013 dauern sie jetzt 1,0 Sekunden, vor RETTUNG 0,95. Der Anfang schwankt von Lauf zu Lauf zwischen 0,3 und 0,9 Sekunden, und wenn er schnell ist, wird die Prüfung rot. Mit dem Stand vor RETTUNG war sie einmal grün. Der ganze Lauf dauert 8 % länger. Ich halte es für die schwankende Messung, sicher ist es nicht |

**Nach dem Zusammenführen mit FIX-13 Teil A bis C und den neuen Karten** habe ich die betroffenen Prüfungen noch einmal laufen lassen. Dabei kamen zwei Fehler beim Laden heraus, beide behoben: Nach dem Laden mitten in der Not stand der eigene Kletterer ohne seine Frage da, und eine Gruppe konnte nach dem Laden um eine Stelle verrutscht sein. Alle Prüfungen zur Rettung sind grün. Rot sind dort noch fünf andere, die in meinem Gesamtlauf davor grün waren und aus der laufenden Arbeit an FIX-13 Teil B und C kommen dürften. Sie stehen für S4e und S6 in `BRUECKE.md`. Einen zweiten Gesamtlauf gab es nicht, erlaubt war einer.

# Bericht RED-C, Fehler im Code

Geprüft ist der feste Stand `b8935ad`, am 24.12.2026. Alle neun Punkte sind durch. Nach Punkt 8 gab es einen Zwischenstand, nicht nach jedem Punkt. Am Spiel, an den Daten und am Konzept ist nichts geändert. Jeder Fund ist wirklich ausgelöst, die eigenen Prüfprogramme liegen außerhalb des Projekts.

| Schwere | Zahl der Funde |
|---|---|
| A, Ergebnis klar falsch oder Spielstand kaputt | 4 |
| B, Regel fehlt oder rechnet anders | 12 |
| C, Kleinigkeit | 12 |

## Die wichtigsten zuerst

1. **A1.** Wer von einem Stein oder von Eis schwer getroffen wird, wird im selben Augenblick noch einmal vom selben getroffen. In 439 von 439 Fällen.
2. **A2.** Wer in den Einstellungen das Spiel schließt oder speichert, kommt nach dem Laden nicht mehr in seine laufende Tour.
3. **A3.** Der Windschutz von Lagern sucht auf der falschen Seite, Norden und Süden sind vertauscht. Am Eiger ist jeder fünfte Lagerplatz falsch, im Yosemite-Tal mehr als jeder vierte.
4. **A4.** Lässt sich ein Spielstand nur halb lesen, ist danach das laufende Spiel ein Gemisch aus beiden.
5. **Punkt 9.** Von 60 verdrehten Stellen im Code fielen 27 keiner einzigen Prüfung auf.

## A

### A1. Derselbe Stein trifft zweimal
- **Stelle** `kern/Gefahren/Gefahrenlage.cs:130`, dort steht `t >= von`. Nach einem Unfall geht es genau zu der Zeit weiter, zu der der Stein kam, also zählt er noch einmal.
- **Eingabe** Eiger 1966, zwei Leute mit Können 5 warten ab 6 Uhr zwölf Stunden. Nach dem Treffer rufen die Überlebenden sofort wieder `Warte` auf, für einen Bruchteil einer Sekunde.
- **Ergebnis** Feld 551 am 02.07.1966, um 15,864 Uhr Steinschlag, schwer verletzt. Beim Weitermachen um 15,864 Uhr wieder Steinschlag, schwer verletzt. So war es bei 341 von 341 Steinschlägen, 97 von 97 Eisschlägen und einer von einer Lawine von oben.
- **Soll** Ein Stein trifft einmal.
- **Folge** Nach jedem schweren Treffer bleiben die anderen dort, um zu helfen oder zu entscheiden. Dann trifft es sofort wieder. Beim Eisschlag würfeln dabei alle Überlebenden noch einmal, ob sie sterben. Gehen sie dagegen eine Stelle mit mehreren Feldern neu an und lag der Treffer weiter hinten, passiert es nicht.

### A2. Aus den Einstellungen gespeichert, die Tour ist nicht mehr erreichbar
- **Stelle** `kern/Seiten/SpielkernSeiten.cs:47` und `:54`, `kern/Seiten/SeitenHilfe.cs:113` bis `120`. Gespeichert wird nur die Seite, nicht wohin „Zurück“ führt.
- **Eingabe** Tour starten, Menü, Einstellungen, Spiel schließen. Neu starten, Laden, Zurück.
- **Ergebnis** Laden zeigt die Einstellungen. Zurück führt auf die Startseite, obwohl die Tour noch läuft. Im Menü gibt es keinen Weg zur Tour. Klickt man auf „Neue Tour“, ist die alte weg.
- **Soll** Nach dem Laden ist man wieder in der Tour (P325).

### A3. Windschutz sucht auf der falschen Seite
- **Stelle** `kern/Lager/Lagerregeln.cs:156`, `dy = Math.Cos(a)`. In der Karte läuft y aber nach Süden, es muss `-Math.Cos(a)` heißen. So machen es auch `Sicht.cs:39` und `Kletternde.cs:50`.
- **Eingabe** Alle Felder, auf denen man ein Lager bauen kann. Verglichen mit derselben Regel und der richtigen Richtung.

| Gegend | Wind aus | Lagerfelder | Falsch | Davon geschützt und ausgesetzt ganz vertauscht |
|---|---|---|---|---|
| Yosemite | 250 Grad | 20.431 | 5.585 (27 %) | 1.460 |
| Eiger | 283 Grad | 151.238 | 29.836 (20 %) | 8.563 |

- **Beispiel** Yosemite Feld 54 gilt als geschützt und ist ausgesetzt. Eiger Feld 167 gilt als ausgesetzt und ist geschützt.
- **Soll** Konzept P118, geschützt ist ein Platz, wenn das Gelände gegen den Wind um mehr als 15 m ansteigt.
- **Folge** Schnee auf dem Lager, Schäden am Zelt und verwehte Vorräte stimmen an diesen Plätzen nicht. Keine Prüfung hat es bemerkt.

### A4. Halb geladener Spielstand
- **Stelle** `kern/Spielkern.cs:101` bis `111`. Die Teile werden nacheinander übernommen. Bricht ein späterer ab, bleiben die früheren schon ersetzt.
- **Eingabe** Laufende Tour 1975 mit einem Lager. Geladen wird eine Datei mit dem Jahr 1990, deren Liste der Kletterer kaputt ist.
- **Ergebnis** Die Meldung kommt richtig. Danach steht das Spiel aber im Jahr 1990 ohne Lager, mit den Leuten von vorher. Speichert man jetzt, steht dieses Gemisch in der Datei.
- **Soll** Geht das Laden nicht, läuft das alte Spiel unverändert weiter.
- Von 113 künstlich beschädigten Ständen war das Spiel danach bei 39 halb verändert.

## B

### B1. Eigene Haken verschwinden auf Routen, die es offiziell noch nicht gibt
- **Stelle** `kern/Bewegung/Steckend.cs:177`, Routen mit späterem Jahr oder ohne Jahr werden übersprungen. `Setzt` (Zeile 213) trägt die Haken aber genau dort ein.
- **Eingabe** 500 Haken an einer Stelle jeder Route setzen, danach nachsehen.

| Gegend, Jahr | Routen mit Hakenstellen | Haken danach nicht da |
|---|---|---|
| Yosemite 1963 | 52 | 37 |
| Yosemite 1975 | 52 | 19 |
| Eiger 1963 | 19 | 19 |
| Eiger 1975 | 19 | 17 |

- **Beispiel** Muir Wall (Erstbegehung 1965) im Jahr 1963, Feld 47398, vorher 0 gute Haken, nachher 0.
- **Soll** „Jede echte Tour im Spiel zählt mit, auch auf neuen Linien“ (AUFTRAG_S3, S3.7). Gerade wer eine Route vor den echten Erstbegehern macht, bekommt also nichts.

### B2. Nach dem Laden andere Würfe für neue Lager
- **Stelle** `kern/Lager/SpielkernLager.cs:50`. Sind alle Lager abgebaut, wird die Zählnummer nicht gespeichert, und nach dem Laden geht es wieder bei 1 los. An der Nummer hängen die festen Würfe.
- **Eingabe** Ein Lager bauen und abbauen, speichern, laden, 53 neue Lager bauen und 40 Tage warten, einmal mit und einmal ohne Laden.
- **Ergebnis** Bei 8 von 53 Lagern sind andere Zelte beschädigt. Feld 46692, ohne Laden ist das dritte Zelt angeschlagen, nach dem Laden keins.
- **Soll** Genau gleich.

### B3. Nach dem Laden steckt ein Haken mehr
- **Stelle** `kern/Bewegung/Steckend.cs:234` rundet beim Speichern auf drei Stellen, Zeile 160 zählt nur ganze Haken.
- **Eingabe** Verbrauch von fünf echten Stellen im Yosemite-Tal, zusammen 8,99954 Haken, an The Nose 1963.
- **Ergebnis** Ohne Laden 8 neue Haken, nach dem Laden 9. Auch mit 62,99998 und 64,99982.
- **Soll** Genau gleich. Selten, rund einmal in 2.000 Speicherungen je Route.

### B4. Beschädigte Datei ohne verständliche Meldung
- **Stelle** `kern/Seiten/SpielkernSeiten.cs:77` fängt nur eine Fehlerart ab.
- **Eingabe** Im Spielstand ist der Zähler des Würfels 700, oder die Art des Würfels fehlt, oder ein Eintrag steht doppelt da, oder die laufende Tour ist eine Zahl.
- **Ergebnis** Der Fehler landet in der Brücke als „Im Kern ist etwas schiefgegangen“, der Spieler bekommt keinen Text aus den Sprachdateien. Bei der kaputten Tour ist das Spiel danach auch halb verändert.
- **Soll** Meldung „Spielstand beschädigt“ wie bei allen anderen Schäden.

### B5. Beenden schließt, obwohl das Speichern nicht ging
- **Stelle** `kern/Seiten/SpielkernSeiten.cs:85`.
- **Eingabe** Laufende Tour, der Ordner lässt sich nicht beschreiben, Beenden.
- **Ergebnis** Das Fenster geht zu, es gibt keinen Spielstand und keinen Hinweis. Beim Knopf „Speichern“ kommt die Meldung richtig.
- **Soll** Erst sagen, dass es nicht ging, und fragen.

### B6. Abfrage beim Gehen kennt keine Hindernisse
- **Stelle** `kern/Bewegung/Unterwegs.cs:208`. Beim Klettern wird geprüft, ob es geht, beim Gehen nicht.
- **Eingabe und Ergebnis** 80 kg im Rucksack, die Abfrage sagt „geht, Chance 100 %, Dauer unendlich“, und die Gefahr ist keine Zahl mehr (NaN). Der Versuch sagt richtig „zu viel Last“. Einer tot, die Abfrage sagt 0,34 Stunden und 100 %, der Versuch sagt „kann nicht mehr“.
- **Soll** Abfrage und Versuch sagen dasselbe. Die unendliche Dauer würde S4 beim Vergleichen von Wegen stören.

### B7. Spaltengefahr gilt immer für den Ersten in der Liste
- **Stelle** `kern/Bewegung/Unterwegs.cs:247` bis `259`. Beim Würfeln zählt, wer wirklich vorn geht (`UnterwegsWurf.cs:63`), und zu zweit reißt es den Partner in 15 % der Stürze mit.
- **Eingabe** Eiger, Feld 25815, 500 m Gletscher am gemeinsamen Seil, 40.000 Würfe. Einer hat Risikoeinschätzung 9, der andere 1.

| Vorn geht | Abfrage für den Guten und den Schwachen | Gewürfelt |
|---|---|---|
| der Gute | 0,016 % und 0 % | 0,028 % und 0,008 % |
| der Schwache | 0,016 % und 0 % | 0,023 % und 0,073 % |

- **Soll** Die Abfrage weiß, wer vorn geht, und auch der Zweite hat eine Gefahr. Bei Wechten steht im Code dieselbe Annahme, dort kamen im Versuch zu wenige Fälle für einen Beleg zusammen.

### B8. Lawine reißt das Lager nicht mit
- **Stelle** `kern/Lager/Lager.cs:192` `Zerstoere` ruft im ganzen Kern niemand auf, auch nicht `UnterwegsWurf.cs:154`, wo die Lawine Spuren und Fixseile löscht.
- **Eingabe** Eiger, Feld 28226 am 18.01.1966, Lager mit zwei Zelten, zwei Leute lösen dort eine Lawine aus.
- **Ergebnis** Das Lager steht am nächsten Tag unbeschädigt da.
- **Soll** P118, nach Lawine, Eisschlag oder Wechte ist das Lager ganz weg. In keinem Auftrag steht, dass das später angeschlossen wird.

### B9. Hang gilt nach der Lawine noch als voll
- **Stelle** `kern/Bewegung/Verhaeltnisse.cs:138` bis `147` rechnet mit der vollen Stunde, `kern/Welt/Schnee.cs:302` übergeht Lawinen, die danach kamen. Dazu merkt Zeile 144 nicht, wenn derselbe Hang zum zweiten Mal abgeht, weil sie nur die Zahl der Hänge vergleicht.
- **Eingabe** Eiger, Hang 5081, Lawine am 18.01.1966 um 10:40 Uhr.
- **Ergebnis** Bis 10:59 weiter 65,0 cm Neuschnee, erst ab 11:01 sind es 0,4 cm. Beim zweiten Abgang desselben Hangs um 10:00 bleiben um 12:12 Uhr 16,3 cm stehen. Fragt man zwischendurch nach einer anderen Stunde, sind es 2,6 cm. Eine Abfrage ändert hier also das Ergebnis.
- **Soll** Der Hang ist sofort leer (P101). Bis zur vollen Stunde kann dieselbe Lawine sonst noch einmal losgehen.

### B10. Fast leere Flasche hilft die ganze Rast
- **Stelle** `kern/Koerper/Koerperregeln.cs:269` bis `275`. `Atme` gibt zurück, wie lange die Flasche reicht, `Raste` beachtet es nicht. `Schlafe` und `SitzeFest` beachten es bei der Energie, dort zählt nur noch die Kälte die ganze Zeit mit Flasche (am Code gelesen).
- **Eingabe** 8 Stunden Rast im Zelt auf 8.000 m, Energie 40.
- **Ergebnis** Ohne Flasche 42,08, mit einer Flasche für drei Minuten 50,14, mit einer für drei Stunden auch 50,14.
- **Soll** Nur die Zeit mit Sauerstoff zählt mit, so wie beim Gehen (Zeile 208).

### B11. Kurze Warnung löscht die lange
- **Stelle** `kern/Welt/EigeneKarte.cs:145` überschreibt jede ältere Warnung.
- **Eingabe** Eisschlag an Tag 100, Steinschlag an derselben Stelle an Tag 110.
- **Ergebnis** Vorher 3 Stufen für immer, danach 2 Stufen bis Tag 124. Ab Tag 125 weiß er nichts mehr vom Eisschlag.
- **Soll** Konzept, „nach einem Serac 3 und bei einer Spalte 2 für immer“. Die Vorlage in Python macht denselben Fehler, deshalb zeigt ihn der Vergleich nicht.

### B12. Wer zuerst gerechnet wird, lebt sicherer
- **Stelle** `kern/Bewegung/UnterwegsWurf.cs:201`. Dass jemand oben klettert, wird erst eingetragen, wenn seine Seilschaft gerechnet ist.
- **Eingabe** Zwei Seilschaften zur selben Stunde übereinander, Felder 598 und 444 am Eiger.
- **Ergebnis** Unten zuerst gerechnet 0,007 % Steinschlag, oben zuerst gerechnet 0,015 %.
- **Soll** Dieselbe Gefahr, egal in welcher Reihenfolge. Für S4 wichtig, sobald mehrere Seilschaften zugleich unterwegs sind.

## C

| Nr. | Stelle | Eingabe und Ergebnis | Soll |
|---|---|---|---|
| C1 | `kern/Gefahren/Treffer.cs:38` | Lawine über eine Wand, Abfrage 90,0 % tot, gewürfelt 92,3 bis 92,6 % (400.000 Würfe) | gleich |
| C2 | `kern/Bewegung/Fixseile.cs:104` | Seil nach 30 Wochen ausgebessert, ohne es vorher anzusehen. 1.070 von 1.500 sind sofort wieder angeschlagen, weil die alten Wochen nachgeholt werden | frisch ausgebessert ist gut |
| C3 | `kern/Bewegung/Unterwegs.cs:225` | Dauer „im Mittel“ zählt immer die ganze Kletterzeit, auch wenn es selten klappt. Eiger, Feld 2131, Klappt 17 %, Abfrage 4,26 h, gewürfelt 2,97 h. Mit der Zeit wächst auch die gezeigte Gefahr | Mittel über alle Ausgänge |
| C4 | `kern/Bewegung/Unterwegs.cs:248` | Gefahr der ersten Stunde gilt für die ganze Stelle. 37 Stunden mit Haken ab 11 Uhr, Steintreffer 0,021 statt 0,028 | Stunde für Stunde wie beim Würfeln |
| C5 | `kern/Seiten/Formate.cs:34` | minus 0,5 wird als „1“ gezeigt, minus 0,05 mit einer Stelle als „0.1“. Betrifft Temperaturen wie minus 0,5 Grad | „−1“ und „−0.1“ |
| C6 | `kern/Daten/DatenLader.cs:33` | `massive/index.json` ist von einem anderen Programm gesperrt, der Start bricht mit einem Fehler ab. Bei allen anderen Dateien kommt eine Meldung | Meldung |
| C7 | `kern/Texte.cs:89` | `en.json` ist leer (0 Byte), der Start meldet „in Ordnung“, überall steht `[allgemein.zurueck]` und Ähnliches | Fehler melden |
| C8 | `oberflaeche/bausteine.js:71` | Bricht der Finger auf einem Pfeil ab (`pointercancel`, etwa beim Wischen), blättert er von selbst weiter, 61 Klicks in 6 Sekunden, bis man woanders tippt. Mit der Maus nicht | anhalten |
| C9 | `kern/Bewegung/UnterwegsWurf.cs:63` | Leere Gruppe beim Gehen, Teilen durch null. Beim Klettern anderer Abbruch, die Abfrage beim Gehen sagt dagegen „geht“ | „geht nicht“ |
| C10 | `kern/Bewegung/UnterwegsWurf.cs:267` | Warten mit minus 1 Stunde gibt minus 1 Stunde zurück, die Uhr liefe rückwärts | ablehnen |
| C11 | `kern/Bewegung/UnterwegsWurf.cs:283` | Nach einer Stelle zählt für den Körper bis zu 76 m andere Höhe, als das nächste Feld hat (Eiger, leichtester Weg, Stelle 4 endet auf 2.551 statt 2.474 m). Auf den ganzen Weg gleicht es sich aus | Höhe des Felds |
| C12 | `kern.tests/Welt/WetterTests.cs`, `Alte_Woche_so_schnell_wie_junge` | Misst Zeit. Auf dem unveränderten Stand dreimal von dreimal rot (1,6 bis 2,0 s statt höchstens 0,2 s), während nebenher ein anderes Programm rechnete | mehrmals messen |

## Die neun Punkte

| Punkt | Was gemacht wurde | Ergebnis |
|---|---|---|
| 1 Grenzen | Leere Gruppe, einer, 100 Leute, alle tot, Können 0, 1 und 10, Jahre 1962 bis 2021, 29. Februar, Silvester, Licht von Pol zu Pol, 0 und 10.000 Stunden, 16.786 Packlisten über alle Jahre und Stile | B6, C5, C9, C10. Sonst nichts. 1962 und 2021 werden sauber abgelehnt |
| 2 Speichern | 284 Mal mitten in Touren gespeichert, geladen und beide Läufe verglichen, 113 beschädigte Dateien | Direkt nach dem Laden immer gleich. Danach 4 Abweichungen, alle erklärt durch B2 und B3. Dazu A2, A4, B4 |
| 3 Gleicher Würfel | 739 Schritte dreifach, zweimal gleich und einmal mit 25 Fragen vor jedem Schritt | Zweimal gerechnet immer gleich. Fragen ändert nichts, außer in B9. Reihenfolge siehe B12 |
| 4 Andere Rechner | Neun Ländereinstellungen, darunter Deutsch, Türkisch, Schwedisch, Arabisch. Umlaute, Leerzeichen und Sonderzeichen im Pfad, gesperrte, fehlende und leere Dateien | Überall dasselbe Ergebnis. B5, C6, C7 |
| 5 Zusammenspiel | Stücke am Stück und geteilt, Höhen, Flasche, Lawine und Lager | Energie, Kälte und Nässe gehen glatt auf, Einheiten passen. B8, B10, C11 |
| 6 Zufall gegen Chance | 44 Stellen mit 8 Arten zu gehen, je bis 3.000 Würfe, dazu Lawine, Spalte, Griff, Verirren und Abseilen einzeln mit bis zu 400.000 | Bei einem Versuch und hoher Chance stimmen Steine, Eis, Lawinen, Spalten, Wechten und Blitz für die, die vorn gehen. Abweichungen B7, C1, C3, C4 |
| 7 Jede Route | Alle 138 Routen in beiden Karten hinauf und hinunter, 1963 und 2020 | Alle 124 mit Linie kommen durch, längste Rechnung 0,2 s. 14 haben keine Linie |
| 8 Tempo und Speicher | 600 Touren über 30 Jahre | siehe unten |
| 9 Prüfungen | 60 Stellen verdreht | 27 unbemerkt, siehe unten |

### Punkt 8, Tempo und Speicher

Gemessen am Eiger, während ein zweites Programm rechnete.

| Nach | Touren | Rechenzeit bis dahin | Arbeitsspeicher | Spielstand | Speichern und Laden |
|---|---|---|---|---|---|
| 1 Jahr | 20 | 3 s | 725 MB | 62 KB | 1,3 s |
| 10 Jahren | 200 | 22 s | 1.066 MB | 258 KB | 1,4 s |
| 30 Jahren | 600 | 39 s | 715 MB | 675 KB | 1,2 s |

Nichts wächst schneller als die Zahl der Leute. 300 Schritte am Berg fassen keine einzige Datei an.

### Punkt 9, Prüfungen, die nichts prüfen

60 Stellen verdreht. 29 fielen bei den 204 Prüfungen auf, 4 nur beim Vergleich mit Python (`proben`), **27 blieben unbemerkt**.

| Nr. | Stelle | Was verdreht wurde | Aufgefallen |
|---|---|---|---|
| 1 | `Welt/Schnee.cs:279` | Steiler Hang behält vollen Neuschnee | nur beim Vergleich mit Python |
| 2 | `Welt/Wetter.cs:200` | Nacht wärmer als Tag | ja, Wetter Licht Last und Ausrüstung ändern die Summe |
| 3 | `Welt/Vorhersage.cs:51` | Risikoeinschätzung macht Vorhersage schlechter | ja, Vorhersage stimmt so oft wie im Konzept |
| 4 | `Welt/Tageslicht.cs:11` | Sommer und Winter beim Licht vertauscht | ja, Tageslicht wie im Konzept |
| 5 | `Welt/Umkreis.cs:46` | Umkreis 5 % zu groß | ja, In der Nähe findet dasselbe wie alles durchsehen |
| 6 | `Welt/Sicht.cs:49` | Grat darf 60 m im Weg stehen | nur beim Vergleich mit Python |
| 7 | `Welt/EigeneKarte.cs:159` | Erzähltes nicht eine Stufe schlechter | ja, Klettern Zuschauen Bilder und Erzählen |
| 8 | `Welt/Lernen.cs:48` | Schlechte Sicht egal beim Klettern | **nein** |
| 9 | `Welt/Wegsuche.cs:289` | Weniger Lager weniger gefährlich | nur beim Vergleich mit Python |
| 10 | `Welt/Gelaende.cs:163` | Höhenunterschied rückwärts falsches Vorzeichen | ja, Nachbarn gelten in beide Richtungen |
| 11 | `Bewegung/Bewegungsregeln.cs:154` | Kürzere Gehzeit zählt ganz | ja, Gehzeiten wie im Konzept |
| 12 | `Bewegung/Bewegungsregeln.cs:206` | Nervenabzug verkehrt | ja, Chance an einer Stelle wie im Konzept |
| 13 | `Bewegung/Stellenrechnung.cs:95` | Abklettern leichter | ja, Gefragt und gewürfelt passen zusammen |
| 14 | `Bewegung/Stellenrechnung.cs:92` | Dunkel bekannt und unbekannt vertauscht | ja, Wetter Licht Last und Ausrüstung ändern die Summe |
| 15 | `Bewegung/Stellenrechnung.cs:186` | Höhe halb bergauf statt bergab | ja, Tiefer Schnee und Spur am Gletscher |
| 16 | `Bewegung/Sicherung.cs:64` | Stand hängt nur an einem Teil | **nein** |
| 17 | `Bewegung/Sicherung.cs:157` | Ohne Seil, Höhe über Boden egal | ja, Was zwischen beiden liegt |
| 18 | `Bewegung/Unterwegs.cs:55` | Verirren nachts nicht häufiger | **nein** |
| 19 | `Bewegung/Unterwegs.cs:127` | Ziehen bringt nichts | ja, Was zwischen beiden liegt |
| 20 | `Bewegung/Unterwegs.cs:251` | Einzeln queren hilft in der Aussicht nicht | **nein** |
| 21 | `Bewegung/UnterwegsWurf.cs:214` | Seil leidet nie | **nein** |
| 22 | `Bewegung/UnterwegsWurf.cs:109` | Große Wechte reißt öfter beide mit | **nein** |
| 23 | `Bewegung/UnterwegsWurf.cs:142` | Blitz, mittel zählt schwer | **nein** |
| 24 | `Bewegung/UnterwegsWurf.cs:249` | Abseilen zu fünft so schnell wie zu zweit | **nein** |
| 25 | `Bewegung/Fixseile.cs:89` | Fixseil altert im Eisbruch normal | **nein** |
| 26 | `Gefahren/Gefahrenlage.cs:85` | Steinschlag doppelt auch am Abend | **nein** |
| 27 | `Gefahren/Gefahrenlage.cs:94` | Randkluft zählt nicht als ganze Stelle | ja, Bruchharsch Randkluft und Wechsel der Sicherung |
| 28 | `Gefahren/Treffer.cs:68` | Bestes statt schlechtestes Suchgerät | **nein** |
| 29 | `Gefahren/Wechten.cs:32` | Wechte nach dem Sturm sofort wieder fest | **nein** |
| 30 | `Gefahren/Treffer.cs:117` | Hinausklettern wird nicht schwerer | ja, Aus der Spalte kommen |
| 31 | `Koerper/Koerperregeln.cs:176` | Fehlversuch kostet keine Kraft | ja, Gehen und Klettern kosten Energie wie in der Tabelle |
| 32 | `Koerper/Koerperregeln.cs:248` | Ohne Essen gleiche Erholung | **nein** |
| 33 | `Koerper/Abzuege.cs:113` | Dauerschäden am selben Teil zählen doppelt | ja, Heilen Rückfall und Dauerschaden |
| 34 | `Koerper/Abzuege.cs:138` | Schlechte Verfassung kostet nichts | ja, Wer müde ist klettert schlechter |
| 35 | `Koerper/Hoehe.cs:51` | Tagsüber oben zählt wie schlafen | **nein** |
| 36 | `Koerper/Kaelte.cs:52` | Biwaksack hilft nicht gegen Frost | ja, Die Tabellen der Kälte |
| 37 | `Koerper/Krankheiten.cs:116` | Infarkt über 8.000 m nicht häufiger | **nein** |
| 38 | `Koerper/Krankheiten.cs:138` | Zwei Gifte nicht schlimmer | ja, Tabletten |
| 39 | `Koerper/Verletzungen.cs:87` | Alter Helm so gut wie neuer | ja, Welche Verletzung ein Sturz oder Treffer bringt |
| 40 | `Koerper/Verletzungen.cs:292` | Pflege heilt nicht schneller | ja, Heilen Rückfall und Dauerschaden |
| 41 | `Koerper/Verletzungen.cs:222` | Versorgt hält nicht länger durch | ja, Sturm auf 8300 m mit einem Verletzten |
| 42 | `Lager/Lager.cs:263` | Abdecken hilft nicht | **nein** |
| 43 | `Lager/Lager.cs:267` | Seile im Lager altern nicht | **nein** |
| 44 | `Lager/Lagerregeln.cs:156` | Windrichtung **berichtigt** (A3), die Prüfungen merken den Unterschied nicht | **nein** |
| 45 | `Lager/Lagerplaner.cs:160` | Flaschen für die Nacht zu knapp | ja, Was in den Lagern liegen muss |
| 46 | `Lager/Packliste.cs:126` | Auslaufpreis gilt nicht | **nein** |
| 47 | `Kletterer/Teamwahl.cs:71` | Große Wand erst ab 900 m | ja, Jede Route in Yosemite bekommt ein passendes Team |
| 48 | `Kletterer/Startregeln.cs:50` | Kader Grenze ein Jahr verschoben | **nein** |
| 49 | `Bewegung/Steckend.cs:110` | Haken ein Jahr früher weg | ja, Beliebt und vierzig Jahre niemand |
| 50 | `Bewegung/Seilschaften.cs:68` | Beim Seillegen tragen alle nach | nur beim Vergleich mit Python |
| 51 | `Seiten/Formate.cs:64` | Mittag heißt 0 pm | **nein** |
| 52 | `Koerper/Sauerstoff.cs:43` | Flasche zeigt eine Stufe zu wenig | ja, Die Flasche reicht gut fünf Stunden und geht dann aus |
| 53 | `Gefahren/Kletternde.cs:50` | Falllinie bei Steinen von oben gespiegelt | ja, Steine von oben |
| 54 | `Koerper/SpielkernKoerper.cs:50` | Helm kommt beim Körper nicht an | **nein** |
| 55 | `Koerper/SpielkernKoerper.cs:50` | Wetter in doppelter Höhe | **nein** |
| 56 | `Welt/Weltjahr.cs:89` | Hütten stehen schon vor dem Bau | ja, Orte und Hochträger nach Jahr |
| 57 | `Bewegung/UnterwegsWurf.cs:309` | Wer sichert, steht nie still | **nein** |
| 58 | `Koerper/Koerperregeln.cs:217` | Stunden über 8.000 m zählen nicht | **nein** |
| 59 | `Bewegung/Stellenrechnung.cs:81` | Brüchiger Fels nicht schwerer | **nein** |
| 60 | `Kletterer/Vorlagen.cs:36` | Frauenanteil 1980 falsch | **nein** |


Jede unbemerkte Stelle ist ein Fund, eine Lücke in den Prüfungen, aber kein Fehler im Spiel. Gezählt sind sie hier und nicht oben in der Tabelle. Am dünnsten geprüft sind Zufälle am Berg (Blitz, Wechten, Seil, Suchgerät, Verirren), das Altern von Lagern und Seilen und die Übergabe vom Weg an den Körper. Dort kam nicht einmal der Helm oder das Wetter in doppelter Höhe jemandem komisch vor (Nr. 54 und 55). Prüfungen, die nur die Zeit messen, sind nicht mitgezählt, siehe C12.

## Vermutungen, nicht ausgelöst oder nicht sicher ein Fehler

- `kern/Lager/Lagerplaner.cs:145`. Gibt es nur ein Lager, plant der Planer dort keine Flaschen und nichts für den Gipfeltag ein, weil es als großes Lager zählt. Ob das so sein soll, steht im Konzept nicht klar.
- `kern/Bewegung/SpielkernBewegung.cs`. Wird für ein neues Jahr eine neue Welt gebaut, gehen gesetzte Haken, Fixseile und Lager verloren. Das kommt wohl mit der Karriere, steht aber noch nirgends als Aufgabe.
- Eingeübte Routen, die zuletzt benutzte Sicherung, das Gepäck und wer an einer Stelle schon oben ist, stehen nicht im Spielstand. Wer eine Tour speichert, muss sie in S4 dazulegen, sonst rechnet es nach dem Laden anders.
- Klettern 100 Leute an einer Stelle, dauert es so lange wie mit drei. Vermutlich teilt S4 sie auf.
- Fehlt im Spielstand ein ganzer Teil, etwa die Welt oder die Lager, lädt er ohne Meldung. Für alte Stände ist das gewollt, bei neuen fällt ein Schaden so nicht auf.

## Was nicht geprüft werden konnte

- Alles unter Windows. Fenster, WebView2, `start.bat`, Dateisperren und Rechte von Windows sind nur am Code gelesen. Ländereinstellungen und gesperrte Dateien sind unter Linux nachgestellt.
- Langsame Platte, nur am Code gelesen. Geschrieben wird erst daneben und dann ausgetauscht, das ist richtig so.
- Eine dritte Karte gibt es in diesem Stand nicht, in `massive/` liegen nur Yosemite und Eiger.
- Südhalbkugel und Polartag nur beim Licht. Eine Karte dort fehlt, der Schnee auf der Südhalbkugel ist nur am Code gelesen.
- Echter Touchscreen, C8 ist mit nachgemachten Fingertipps in Chrome ausgelöst.
- Genaue Zeiten, weil der zweite Prüfer gleichzeitig rechnete.

## Gelesene Dateien

- [x] `spiel/kern`, oberste Ebene. Bruecke, Einstellungen, Spielkern, Tempo, Texte, Zufall, kern.csproj
- [x] `kern/Bewegung`, alle 15 Dateien
- [x] `kern/Daten`, alle 7 Dateien, dazu `daten_pflicht.json`
- [x] `kern/Gefahren`, alle 5 Dateien
- [x] `kern/Kletterer`, alle 15 Dateien
- [x] `kern/Koerper`, alle 13 Dateien
- [x] `kern/Lager`, alle 6 Dateien
- [x] `kern/Seiten`, alle 10 Dateien und die 4 Programmdateien in `Beispiel`
- [x] `kern/Spielstand`, beide Dateien
- [x] `kern/Welt`, alle 23 Dateien
- [x] `spiel/fenster`, alle 4 Dateien
- [x] `spiel/oberflaeche`, index.html, stil.css, bruecke.js, seite.js, bausteine.js, kopfzeichner.js, seiten_vorher.js, seiten_tour.js, gesicht/druck.js, gesicht/kopf.js, gesicht/licht.js
- [ ] Nur überflogen, weil Daten oder Hilfsprogramme. `beispiel.json`, `beispiel_tour.json`, `gesichter_beispiel.json`, `everest_zeichnen.py`, `nose_zeichnen.py`, `gesichter_bauen.py`
- [ ] Nicht gelesen, weil fremd oder nicht lesbar. `fremd/three.js`, Schriften, Bilder, `kopf.bin.gz`

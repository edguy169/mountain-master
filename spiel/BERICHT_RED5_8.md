# Bericht RED5, Prüfer 8 (Worte und Zahlen)

## Für den Auftraggeber in einfachen Worten

Stand: Alle fünf Listen sind durchgearbeitet: angezeigte Zahlen, Meldungen, Sätze, Konzept gegen Spiel und Fehlerwege. Was davon nicht geprüft werden konnte, steht bei jeder Liste.

Die Umrechnung zwischen Meter und Fuß, Celsius und Fahrenheit stimmt bei den Zahlen, die das Spiel selbst ausrechnet. Deutsch und Englisch zeigen dieselben Werte. Gefunden habe ich:

1. Wer schwer krank ist (zum Beispiel Lungenentzündung), wird als „ausgeruht“ angezeigt.
2. Nach einer Expedition ohne Gipfel steht als höchster Punkt nur das höchste Lager, auch wenn jemand viel höher war.
3. Der Satz zur Umkehrzeit nennt die Uhrzeit von jetzt statt der abgemachten.
4. Im Abenteuer bleiben in der Einstellung Fuß viele Sätze bei Kilometern.
5. Im englischen Spiel sind viele Namen von Lagern und Hütten halb deutsch.
6. Bei der Zahl 1 steht die Mehrzahl („1 Stunden“).
7. In der Expedition sagt dir das Spiel nie, dass du selbst krank bist, taube Füße hast, verletzt bist oder deine Sauerstoffflasche leer ist.
8. Brichst du eine Expedition ab, weil die Zeit nicht reicht, steht im Abschlussbericht „Es geht nicht mehr weiter“.
9. Der Satz zum Rückweg am Ende einer Tour kann nie erscheinen.
10. Ein Satz zum Abladen der Last (Depot) wird nirgends ausgelöst.
11. 122 fertige Texte ruft das Programm nie ab, zum Beispiel warum eine Arbeit im Lager heute nicht geht.
12. Beim Packen kann man Tragtiere wählen, das hat keine Wirkung.
13. Wer allein unterwegs ist, liest manchmal Sätze über Begleiter („ihr umarmt euch“, „jemand schnarcht“).
14. Zu zweit kommt ein Satz, der „ihr alle“ sagt.
15. „Du wachst auf“ kann mitten im Klettern kommen.
16. Im Abenteuer ist vom Schlitten die Rede, obwohl alles getragen wird.
17. Nach einem Überfall heißt es „die drei netten Männer von gestern Abend“, die man nie getroffen hat.
18. Seile am Berg altern je Monat statt je Woche und halten dadurch viel zu lange. Neben Nummer 30 der schwerste Fund.
19. Im Alpinstil kann man keine Hochträger mitnehmen, obwohl bis zu zwei vorgesehen sind.
20. Wer frei klettert, darf sich trotzdem immer an einem Haken hochziehen.
21. Schäden an den Seilen findet die Expedition immer. Das vorgesehene Übersehen fehlt.
22. Das Spiel sagt nach jeder Kontrolle, Seile seien ausgebessert, auch wenn nichts kaputt war.
23. Beim Vorbeigehen an Wänden lernt man nichts dazu.
24. Im Abenteuer stehen an manchen Tagen bis zu 18 Sätze, vorgesehen sind vier.
25. Lawinen, Spaltenstürze und brechende Wechten sind seltener als im Konzept.
26. Sauerstoffflaschen wiegen auch ab 1982 noch 6 kg statt 3,8.
27. Beim Planen sieht man nicht, ob der Gipfeltag als Winter zählt.
28. Eine Regel, die noch nicht beschlossen ist, läuft schon: Wer an einem Tag einmal erschöpft war, verbraucht danach ein Zehntel mehr Kraft.
29. Drei Notizen im Programm sind veraltet (ohne Folgen für das Spiel).
30. Ist bei nur einem Abenteuer die Kartenbeschreibung kaputt, startet das ganze Spiel nicht.
31. Geht im Spiel intern etwas schief, sieht der Spieler nichts. Der Klick tut einfach nichts, oder es steht noch das Alte da.
32. Ist die Routendatei eines Berges kaputt, fehlt der Berg ohne ein Wort in der Auswahl. Bei Abenteuern geht es genauso.
33. Ein halber Spielstand wird wie ein heiler geladen. Fehlt darin ein Mensch mit seinen Beschwerden, ist er wieder gesund.
34. Fehlt eine deutsche Textdatei, erscheinen die Sätze still auf Englisch.
35. Fehlt in den Spieldaten ein Eintrag, sagt das Spiel nicht welcher. Oft startet es dann gar nicht.
36. Lassen sich die Einstellungen nicht speichern, sagt das niemand.

**Am dringendsten** sind Nummer 18 (Seile), 30 (Spiel startet nicht), 31 und 32 (Fehler bleiben unsichtbar).

**Noch eine Entscheidung für dich:** Waren die selteneren Gefahren (Nummer 25) Absicht? Mein Vorschlag: Wenn ja, die Zahlen ins Konzept übernehmen, sonst im Spiel zurückstellen.

**Eine Entscheidung für dich:** In der Einstellung Fuß bleiben Gewichte in Kilogramm. Im Konzept stehen dafür nur Fuß und Fahrenheit. Mein Vorschlag: so lassen und ins Konzept schreiben „Gewichte immer in Kilogramm“.

**Eine Entscheidung für dich:** Heute ist im Programm festgelegt, dass innere Fehler nie auf der Seite erscheinen (Nummer 31). Mein Vorschlag: einen kurzen Satz zeigen, „Das ging nicht, der Grund steht im Protokoll“.

## So stellt man nach

`export MM_KARTEN=<Karten>`, dann `dotnet build -c Release spiel/red5/g/lauf -o /tmp/lauf`. Im Folgenden heißt `lauf` `dotnet /tmp/lauf/lauf.dll`. Aufruf: `lauf <Ordner des Spiels> <Sprache> <Einheiten> <Saat> <Klicks> <tour|expedition|abenteuer|alles> <Ausgabe>`. Der Lauf drückt zufällig Knöpfe und ist bei gleicher Saat gleich.

## Funde nach Schwere

### F21 · Art 11 · Schwere A · Fixseile altern je Monat statt je Woche
- **Erlebt:** Seile, die wochenlang am Berg hängen, bleiben viel länger gut als vorgesehen und reißen seltener.
- **Nachstellen:** `... --filter Fixseil`. Die vorhandene Prüfung `Fixseile_altern_und_reissen` ist rot.
- **Erwartet:** nach zehn Wochen 0,34. **Bekommen:** 0,08.
- **Ursache:** `spiel/kern/Bewegung/Fixseile.cs`, `Altere` teilt die Tage durch 30.
- **Wo noch:** Jede Expedition und Tour mit stehenden Seilen (gleiche Funktion). Verschleiß der gekauften Ausrüstung rechnet in Jahren und stimmt.
- **Vorschlag:** Durch 7 teilen.

### F30 · Art 26 · Schwere A · Ein kaputtes Abenteuer verhindert den Start
- **Erlebt:** Das Spiel startet nicht. Das Fenster meldet „Das Spiel konnte nicht starten“ mit einem englischen Fachsatz ohne Dateinamen (Fensterteil nur gelesen, `fenster/Hauptfenster.cs` 109).
- **Nachstellen:** `dotnet run -c Release --project spiel/red5/g/abent` (nur Kopien in /tmp). Ergebnis in `liste5_abenteuer.tsv`: „Start abgebrochen bei 21 von 21“, je eine kaputte `karte.json`. Ebenso bei `karte.json` = `{}` und bei kaputter `index.json` des Kartenprojekts (`liste5_gezielt.tsv`).
- **Erwartet:** Dieses eine Abenteuer fehlt mit Meldung, der Rest geht. So sagt es auch der Kommentar in `SpielwerteAbenteuer.cs` 76. **Bekommen:** gar kein Spiel.
- **Ursache:** `Abenteuer/Abenteuerkarte.cs` 105 bis 116 (`Liste`) liest ohne Auffangen. Das Auffangen in `SpielwerteAbenteuer.cs` 76 kommt zu spät.
- **Wo noch:** dieselbe Funktion liest auch die `index.json` des Kartenprojekts. Die Bergkarten fangen ihre Fehler selbst (`Daten/DatenLader.cs`).
- **Vorschlag:** Je Abenteuer auffangen und melden.

### F1 · Art 10 und 7 · Schwere B · Krank, aber „ausgeruht“
- **Erlebt:** Ein Mann mit schwerer Lungenentzündung steht als „rested“ in der Liste.
- **Nachstellen:** `G_KOERPER=1 lauf . en meter 3 700 expedition aus.tsv`, Zeilen `!KOERPER` ab Schritt 656 (Jack).
- **Erwartet:** Das Leiden steht beim Namen. **Bekommen:** „rested“ oder „tired“. Weitere Fälle: Saat 5 Schritt 291 und 1139, Saat 2 Schritt 160 (eigene Figur).
- **Ursache:** `spiel/kern/Seiten/Spiel/SpielwerteTour.cs` Zeile 99 bis 103 zeigt ein Leiden nur, wenn `Koerperregeln.Schlimmste` anschlägt. Die zählt nur Verletzungen, Schlaganfall und Herzinfarkt (`Koerper/Verletzungen.cs` 229).
- **Wo noch:** eigene Zustandsangabe unten, Leute am Berg, Leute in der Expedition. Die Verletztenlisten am Ende (`Szenen/Tourende.cs` 49, `SpielwerteExpedition.cs` 324, `SpielwerteAbenteuer.cs` 315) nennen ebenfalls keine Krankheiten.
- **Vorschlag:** Für alle dieselbe Regel: Das schwerste Leiden jeder Art erscheint beim Namen.

### F2 · Art 10 · Schwere B · „Höchster Punkt“ ist das höchste Lager
- **Nachstellen:** `G_HOCH=1 lauf . en meter 2 1200 expedition aus.tsv`, Zeile `!HOCH` in Schritt 198.
- **Erwartet:** die höchste Stelle, an der jemand war. **Bekommen:** 1.453 m, obwohl das Basislager auf 1.483 m liegt und vom Berg umgekehrt wurde.
- **Ursache:** `SpielwerteExpedition.cs` 323 nimmt die Höhe des höchsten aufgebauten Lagers.
- **Wo noch:** Keine zweite Stelle mit „höchster Punkt“ in der Expedition. Die einzelne Tour hat eine eigene Zeile (`Szenen/Tourende.cs` 48), sie wird in Liste 3 mitgeprüft.
- **Vorschlag:** Die höchste betretene Stelle mitschreiben und diese zeigen.

### F3 · Art 9 und 29 · Schwere B · Umkehrzeit nennt die jetzige Uhrzeit
- **Nachstellen:** `lauf . en meter 2 578 alles aus.tsv`, Schritt 578.
- **Erwartet:** die abgemachte Zeit (12:30 am Mittag). **Bekommen:** „12 am was only a number“, es war 23:37.
- **Ursache:** `Entscheiden/BergtourEntscheiden.cs` 289 (`berg.umkehrzeit_gebrochen`) und `Entscheiden/Bergtour.cs` 177 (`berg.umkehrzeit`) geben `Uhr(g)` mit, also die Zeit von jetzt.
- **Wo noch:** die beiden Stellen. Die Expedition gibt die abgemachte Zeit mit (`Leiten/ExpeditionTag.cs` 302 und 305) und ist richtig.
- **Verdacht dazu (Art 17):** Die Frage kam erst elf Stunden nach der abgemachten Zeit. Ursache offen.

### F4 · Art 9 · Schwere B · Kilometer in der Einstellung Fuß
- **Nachstellen:** `lauf . en fuss 1 1500 alles aus.tsv`, Schritt 214.
- **Erwartet:** Meilen wie überall sonst. **Bekommen:** „767 km. You say the number out loud once and then not again.“
- **Ursache:** `Abenteuer/Abenteuererzaehler.cs` (`Lies`) setzt die Kilometer unverändert ein, „km“ steht fest im Satz.
- **Wo noch:** alle Sätze mit `{km}` in `texte/abenteuer.en.json` (in `liste1_teil_b.tsv` als „Fund F4“), auf der Abenteuerseite und im Tagebuch.
- **Vorschlag:** Entfernungen überall über dieselbe Umrechnung einsetzen.

### F7 · Art 7 und 26 · Schwere B · Expedition: eigene Körpermeldungen werden nie gesagt
- **Erlebt:** Die eigene Figur wird krank, und der Tag erzählt nur von Lager und Aufträgen.
- **Nachstellen:** Massenlauf (siehe unten) `massen expedition 0 1`: Zeile `K … 42 Krank … True`, die Sätze von Tag 42 sind nur `lager_erreicht` und `auftrag`.
- **Erwartet:** Eine Meldung wie auf der Tour. **Bekommen:** nichts. In 200 Expeditionen, gezählt: Satz innerhalb von 3 Tagen bei Flasche leer 0 von 159, krank 0 von 129, taub 0 von 18, geheilt 0 von 13, zusammengebrochen 0 von 10, verletzt 0 von 9, unterkühlt 0 von 7, erfroren 0 von 4, Ödem 0 von 2, schlimmer 0 von 2, erschöpft 5 von 89. Höhenkrank 21 von 28 und Tod 7 von 7 haben eigene Geschehnisse.
- **Ursache:** `Leiten/Expedition.cs` 59 sammelt die Meldungen, keine Stelle liest sie. Tour (`Szenen/Beobachter.cs`) und Abenteuer (`Abenteuer/AbenteuerTag.cs`) lesen ihre.
- **Wo noch:** die Meldungen der anderen Leute ebenso. Nur manches sieht man nebenbei (schwere Verletzung beim Namen, Grundzeile „du bist nicht gesund“). Zusammen mit F1 bleibt eine Krankheit ganz unsichtbar.
- **Vorschlag:** Dieselbe Übersetzung von Meldung zu Geschehnis wie auf der Tour verwenden.

### F12 · Art 10 · Schwere B · Abbruch wegen Zeit heißt „Es geht nicht mehr weiter“
- **Nachstellen:** `massen absage 1 20`: Der Spieler leitet, das Spiel meldet, dass die Zeit nicht reicht, dann wird wie mit dem Knopf abgebrochen. 17 von 17 gefragten Läufen enden als `KriseOhneAusweg` (3 Läufe wurden nie gefragt).
- **Erwartet:** „abgebrochen, die Zeit hätte nicht gereicht“ (Text ist da). **Bekommen:** „es geht nicht mehr weiter“.
- **Ursache:** Der Knopf (`SpielwerteExpedition.cs` 114 und 292) ruft `BrichAb`, und `Leiten/ExpeditionMorgen.cs` 233 kennt nur „fertig“ und „kein Ausweg“.
- **Wo noch:** Der zweite Abbrechen-Knopf (`SpielwerteGrund.cs` 36, keiner kann weiter) passt. War jemand oben, heißt es „fertig“, das passt auch.
- **Vorschlag:** Den Grund beim Abbrechen mitgeben.

### F18 · Art 26 und 32 · Schwere B · Alpinstil ohne Hochträger
- **Erlebt:** Beim Stil „Alpinstil“ kann man keine Hochträger mitnehmen.
- **Nachstellen:** Neue Tour, Expedition wählen, Ziel Annapurna, Stil auf „Alpine style“ stellen. Die Zeile für Träger fehlt. (Über `bruecke-stdio` mit Seiten `start/neue_tour`, `ziel/start_fragen`, `zeile_aendern`.)
- **Erwartet:** Konzept „Expedition und Stil“: bis zu 2. **Bekommen:** 0.
- **Ursache:** `spiel/kern/Seiten/Spiel/SpielwerteZiel.cs`, `Traeger`.
- **Wo noch:** Belagerung (13 bis 40) und unterstützt (1 bis 12) haben eine Zeile.

### F19 · Art 3 und 26 · Schwere B · Am Haken hochziehen geht immer
- **Erlebt:** Wer „frei“ klettert, darf sich jederzeit an einem Haken hochziehen.
- **Nachstellen:** `G_FREI=1 G_WAHL=1 massen tour 4 5 aus.tsv`, erste Szene an der Nose.
- **Erwartet:** Konzept Zeilen 3220 bis 3262 (P126): nur in Not, höchstens einmal je Seillänge. **Bekommen:** Von 756 Entscheidungen bieten 190 den Haken an, 50 davon ohne Not.
- **Ursache:** `BergtourEntscheiden.cs` prüft „frei“ und Not nicht.
- **Wo noch:** 43 von 167 ersten Szenen.

### F20 · Art 26 und 20 · Schwere B · Schäden an Fixseilen: Bemerken nie angeschlossen
- **Erlebt:** Eine Expedition findet jeden Schaden an ihren Seilen sofort.
- **Nachstellen:** `--filter Fixseil` und Suche nach `Bemerkt(`, `BemerktChance`, `BessereAus`: kein Aufruf außerhalb der Prüfung. Gemessen mit `spiel/red5/g/werte`.
- **Erwartet:** P99, bemerken mit 50, 67, 89, 100 % je nach Können (Risiko 3, 5, 8, 10). **Bekommen:** Immer 100 %. Der ungenutzte Code wäre auch falsch herum (89, 74, 50, 20 %).
- **Ursache:** `spiel/kern/Bewegung/Fixseile.cs` Zeilen 127 bis 138.
- **Wo noch:** Gleiche Art F23, F26.
- **Vorschlag:** Anschließen und die Richtung umdrehen.

### F23 · Art 26 und 3 · Schwere B · Im Vorbeigehen lernt man nichts
- **Erlebt:** Wer an Wänden und Flanken vorbeigeht, kennt sie danach nicht besser. In der Expedition werden auch gekletterte Stücke nicht gemerkt.
- **Nachstellen:** In einer Kopie Mitschreiben in `Lernen.Vorbeigehen` und `EigeneKarte.Geklettert`: 200 Touren 0 und 10590 Aufrufe, 40 Expeditionen 0 und 0.
- **Erwartet:** Konzept P221 (Zeilen 5612 bis 5666): nach jedem Abschnitt, bis 5 km.
- **Ursache:** `spiel/kern/Welt/Lernen.cs` wird nur von Prüfungen gerufen. `Geklettert` nur in `BergtourGehen.cs` und `BergtourNotfall.cs`.
- **Wo noch:** Spürbar vor allem auf unbekannten Linien. Die Lagerstrecken am Everest Normalweg sind schon vorher bekannt.

### F25 · Art 9 und 32 · Schwere B · Lawine, Spalte, Wechte: andere Zahlen als im Konzept
- **Erlebt:** Diese drei Gefahren treffen seltener als vorgesehen.
- **Nachstellen:** `dotnet run` in `spiel/red5/g/werte` (Ausgabe `ergebnis.txt`).
- **Erwartet und bekommen:**

| Fall | Konzept | Spiel |
|---|---|---|
| Lawine selbst ausgelöst, ruhig (37 Grad, 280 m) | 1 zu 20.000 | 1 zu 100.000 |
| Lawine selbst ausgelöst, mäßig | 1 zu 5.000 | 1 zu 20.000 |
| Spalte je 100 m (alle drei Stufen) | Beispiel 1 zu 3.000 | 1 zu 10.000 |
| Wechte bricht, frisch | 1 zu 200 | 1 zu 500 |
| Wechte bricht, weich | 1 zu 100 | 1 zu 333 |
| Wechte bricht, durchgeweicht | 1 zu 10 | 1 zu 100 |

- **Ursache:** `daten/gefahren.json`. `verfahren/bau.py` rechnet bei der Lawine selbst mit den Konzeptzahlen.
- **Wo noch:** Spalte gilt auch im Abenteuer (`AbenteuerTag.cs`). Große Lawinen und Lawinen von selbst stimmen.
- **Frage an dich:** War das Absicht zum Eichen? Ich finde dazu keinen Beschluss. Vorschlag: Wenn ja, die Zahlen ins Konzept, sonst die Daten zurück.

### F26 · Art 26 · Schwere B · Sauerstoffflaschen werden nie leichter
- **Erlebt:** Auch 1996 wiegt eine volle Flasche 6 kg, das Team braucht zu viele Träger und Gänge.
- **Nachstellen:** `G_KG=1 massen expedition 0 30 aus.tsv`: Jahre 1963 bis 1996, jedes Mal 6,00 kg.
- **Erwartet:** ab 1982 3,8 kg (Konzept und `daten/werte_nach_jahr.json`).
- **Ursache:** `Weltjahr.SauerstoffflascheKg` liest nur eine Prüfung. Der Planer nimmt fest 6 (`Expeditionsplaner.Plane`, Aufruf in `SpielkernLeiten.cs`).
- **Wo noch:** Auch die Notflaschen rechnen fest mit 6 kg (`Leiten/ExpeditionWeg.cs`, `MitNotflaschen`, nur gelesen). Alle Werte nach Jahr geprüft (`jahreswerte_genutzt.sh`), die übrigen wirken, die Ödemmittel über einen zweiten Weg.

### F28 · Art 19 · Schwere B · Eine nicht beschlossene Regel ist eingeschaltet
- **Erlebt:** Nach der ersten völligen Erschöpfung des Tages kostet jeder Schritt und jede Kletterstunde ein Zehntel mehr, auch nach einer Erholung.
- **Nachstellen:** `dotnet run -c Release --project spiel/red5/g/ersch` (5 Ausdauerwerte, 3 Dauern).
- **Erwartet:** Ohne Entscheidung kein Aufschlag. Die Notiz im Programm sagt selbst „noch nicht entschieden, im Standard aus“, im Konzept steht die Regel nicht (gesucht nach „erschöpft“, 9 Stellen).
- **Bekommen:** Faktor 1,100 in 15 von 15 Fällen.
- **Ursache:** `Koerper/Koerperregeln.cs`, `Nimm`, die Zeile hat keinen Schalter. Der Merker fällt erst am Tagesende weg.
- **Wo noch:** Gesucht nach „Vorschlag“ und „aus“ in den Notizen: keine zweite Stelle. Der Merker wirkt auch auf die Lungenentzündung, das steht so im Konzept.
- **Vorschlag:** Zeile ausschalten, oder die Regel beschließen und ins Konzept schreiben.

### F31 · Art 7 · Schwere B · Innere Fehler sieht der Spieler nie
- **Erlebt:** Ein Klick tut nichts, oder die Seite zeigt noch das Alte. Beispiel: Ist beim Abenteuer in der Gobi die Route leer, bleibt beim Weiterblättern „Across the Ténéré“ stehen, gewählt ist schon die Gobi. „Weiter“ geht durch, „Los“ tut nichts.
- **Nachstellen:** `dotnet run -c Release --project spiel/red5/g/abent`, Abschnitte „route.json leer“ und „gelaende.mma fehlt“.
- **Erwartet:** ein Satz, dass etwas nicht ging. **Bekommen:** Antwort nur an `bruecke/fehler`, das schreibt `oberflaeche/bruecke.js` 36 in die Konsole. Ins Protokoll kommt es (`fenster/Hauptfenster.cs`, nur gelesen).
- **Ursache:** so festgelegt („nie auf die Seite“), dazu wechselt der Kern die Wahl, bevor feststeht, dass die neue Seite gelingt.
- **Wo noch:** jede Meldung „Im Kern ist etwas schiefgegangen“: fehlende Dateneinträge (117 von 585 Fällen erst beim Spielen), beschädigte Datendateien, Spielstände aus F33.
- **Vorschlag:** Kurzer Satz auf der Seite, und die alte Wahl behalten, wenn die neue scheitert.

### F32 · Art 5 · Schwere B · Berg oder Abenteuer verschwindet still
- **Erlebt:** Der Berg steht nicht mehr in der Auswahl. Kein Wort dazu.
- **Nachstellen:** `liste5_gezielt.tsv`, Zeilen „Berg in der Tourauswahl“: heil 81 Routen am El Capitan, bei kaputter, leerer oder fehlender `routen.json` 0, „Start: keine Meldung“.
- **Erwartet:** Meldung beim Start oder im Protokoll. **Bekommen:** nichts.
- **Ursache:** `Seiten/Spiel/Reiseziele.cs` (`Lies`) gibt `Massiv.LiesNurRouten` einen Bericht, der gleich weggeworfen wird (`new LadeBericht()`), und lässt Ordner ohne Datei aus.
- **Wo noch:** Abenteuer mit `karte.json` ohne `laenge_km` fehlt ebenso still (`SpielwerteAbenteuer.cs` 76, ausgelöst). Fehlende Routendatei eines Abenteuers nur gelesen. Fehlt `massiv.json`, greift dieselbe Auslassung (nur gelesen).
- **Vorschlag:** Den Bericht in die Startmeldungen übernehmen.

### F5 · Art 9 · Schwere C · Namen halb deutsch, Höhen im Namen ohne Umrechnung
- **Nachstellen:** `lauf namen . liste.tsv` mit Zeilen aus Kartenordner, Tabulator, Name (Ergebnis liegt in `spiel/red5/g/namen_englisch.tsv`). Im Spiel zum Beispiel Saat 2, Ansicht am Berg.
- **Bekommen:** „Lager der Briten 1953 on etwa 18.000 Fuß“, „Biwak on 6800 m on der South Face“. Geprüft 2168 von 2168 Lager- und Hüttennamen: 711 halb übersetzt (erkannt an einem deutschen Wort neben geändertem Text), 276 mit deutschem Wort ganz unverändert (meist nur „Basislager“), 69 mit einer Höhe im Namen.
- **Ursache:** `Seiten/Spiel` Titel und `Szenen/Erzaehler.cs` 44 übersetzen nur einzelne Wörter.
- **Wo noch:** Schilder am Berg, Lagernamen in Sätzen und Listen.
- **Vorschlag:** Die englischen Namen in `daten/namen_am_berg.json` oder in den Karten mitführen. Höhen nicht in den Namen schreiben.

### F6 · Art 9 · Schwere C · Keine Einzahl
- **Gesehen:** „about 1 hours to the top“ (47 mal), „Fixed rope, 1 rolls“ (17 mal), „0 of 1 camps“ (198 mal), „1 daily rations“ (1 mal).
- **Stellen:** `seite.grund_gipfeltag`, `seite.grund_gipfeltag_lang`, `seite.spiel_teil_fixseil`, `seite.ablauf_von_lagern`, `seite.spiel_rationen`, in beiden Sprachen.
- **Wo noch:** `seite.pack_flaschen` (im Spiel nicht mit 1 gesehen).
- **Vorschlag:** Eine gemeinsame Stelle, die Einzahl und Mehrzahl wählt.

### F8 · Art 26 · Schwere C · Der Satz zum Rückweg erscheint nie
- **Nachstellen:** `massen tour 15 16`: Szene 4 hat das Geschehnis `berg.rueckweg`, kein Satz dazu, auch nicht im Tagebuch. In den Massenläufen 0 von 135 Touren.
- **Ursache:** `Szenen/Szenenfolge.cs`, „Am Ende zählt nur noch, wie es ausging“, streicht Sätze zum Weg am Tourende. Dieses Geschehnis gibt es aber nur am Tourende.
- **Wo noch:** Andere gestrichene Sätze (Weg, Wetter, Gefahr, Seil) kommen sonst vor, nur dieser nie.
- **Vorschlag:** Diesen Satz von der Streichung ausnehmen.

### F9 · Art 26 · Schwere C · Depot wird nie ausgelöst
- **Nachstellen:** `grep -rn '"berg.depot"' spiel/kern` findet nur die Anlage (`Entscheiden/Bergereignis.cs` 271). 3 Texte liegen bereit.
- **Wo noch:** Von 377 Geschehnissen nur dieses.

### F10 · Art 26 · Schwere C · 122 Texte, die nie abgerufen werden
- **Nachstellen:** `python3 spiel/red5/g/liste2_ohne_abruf.py .` (Liste der Schlüssel). Gesucht: Aufrufe der Zuordnungen in `spiel/kern` (auch Karriere und Seiten) und der Schlüssel als Wort sonst im Programm und in der Oberfläche.
- **Was fehlt dem Spieler:** vor allem, warum etwas nicht geht. Arbeit im Lager (14, die Auswahl verschwindet einfach), Zug am Berg (Hindernis 10, Alleingehen 6, Seil 3, Ausgang 5, Unfall 8, Spalte 5), Leiten (Absage, Einwand, Heimgehen, Gipfelstart, Versuch, Ziel, Planänderung, Erzählen, unten bleiben, Aufgabe), Haltung der Leute 7, Stand der Gruppe 8, Spielweise 3, Rettungsstufe 5.
- **Vorschlag:** Je Gruppe entscheiden: zeigen oder streichen. Zuerst die Gründe im Lager.

### F11 · Art 26 · Schwere C · Wahl der Tragtiere ohne Wirkung
- **Nachstellen:** `lauf . en meter 3 300 expedition aus.tsv`, Packliste zeigt „7 yaks“ mit Pfeilen.
- **Erwartet:** Im Prototyp gibt es keinen Anmarsch (Konzept Seite 360), also auch keine Wahl dafür. **Bekommen:** eine Wahl, die nur ihre eigene Anzeige ändert.
- **Ursache:** `SpielwertePacken.cs` 72 bis 88, die gewählte Zahl liest sonst niemand.
- **Wo noch:** Der Anmarsch selbst ist gebaut und wird nur von Prüfungen gestartet. Das passt zum Konzept.

### F13 · Art 29 · Schwere C · Allein unterwegs, der Satz spricht von anderen
- **Erlebt:** Wer allein klettert, liest zum Beispiel „Du wartest am Haken, dicht gedrängt, wie an der Bushaltestelle“.
- **Nachstellen:** `massen tour 72 73 aus.tsv` (Nose, allein, Szene 11, `berg.abseilen_12`). `massen passt 0 0 aus.tsv spiel/red5/g/liste3_passt.tsv` fragt das Programm selbst: alle Zeilen „passt“.
- **Erwartet:** Der Satz kommt nur mit Begleitung. **Bekommen:** Er kommt auch allein.
- **Ursache:** Die Fassung hat keine Bedingung zur Zahl der Leute (`spiel/texte/berg.en.json`, `abenteuer.en.json`).
- **Wo noch:** `gelaende_neu_57` (Seilschwung, „first or last“), `neue_stelle_8` („over your heads“), `wird_hell_7` („everybody is proud“), `wird_steiler_4` („the chatter“), `platz_erreicht_8`, `biwak_11` („You move close together“), `nacht_7` („Somebody snores“), `gipfel_4`, `gipfel_13` („You hug each other“), `andere_waren_hier_3`, `abenteuer.tag_packeis_11`, `abenteuer.kurzer_tag_1`. Auf Deutsch `berg.pendel_1` („Über euch“) und `pendel_daneben_7` („an euch vorbei“, auch wenn man nur zu zweit ist).
- **Vorschlag:** Diesen Fassungen die Bedingung „gruppe“ oder „allein“ geben, wie bei den anderen.

### F14 · Art 29 · Schwere C · Zu zweit, aber „you all say“
- **Nachstellen:** `massen passt ...` wie oben, Zeile `abenteuer.kurzer_tag_21` mit zwei Leuten.
- **Erwartet:** erst ab drei. **Bekommen:** auch zu zweit. In den Läufen 4 mal.
- **Wo noch:** Alle Sätze mit „all of you“ und „everybody“ gesucht. Sonst nur unklare Fälle (siehe Liste).

### F15 · Art 29 · Schwere C · „Du wachst auf“ mitten im Klettern
- **Nachstellen:** `massen tour 517 518 aus.tsv`, Szene 6, `berg.wetter_besser_8` um 9.54 Uhr, nach Stunden in der Wand.
- **Erwartet:** nur nach einer Nacht. **Bekommen:** jeder helle Morgen.
- **Wo noch:** `berg.wetter_kippt_2` sagt „heute Morgen war das noch nicht da“ und darf schon am Morgen kommen (mit `passt` geprüft).

### F16 · Art 3 und 29 · Schwere C · Schlitten, obwohl alles getragen wird
- **Erlebt:** Man wählt beim Proviant „tragen“ und liest trotzdem vom Schlitten.
- **Nachstellen:** `G_GETRAGEN=1 massen abenteuer 0 60 aus.tsv`, Südpol, Tag 8: „The sled is a dog that does not want to come along.“
- **Wo noch:** `abenteuer.tag_eis_3` und `_6`, `tag_packeis_1` und `_6`, `tier_15`. In 260 Läufen ohne Schlitten alle fünf gesehen.
- **Ursache:** Es gibt keine Bedingung „mit Schlitten“, obwohl das Abenteuer das weiß (`Abenteuer/Abenteuer.cs` 43).
- **Vorschlag:** Bedingung einführen oder die Sätze ohne Schlitten schreiben.

### F17 · Art 21 und 29 · Schwere C · „Die drei netten Männer von gestern Abend“, die es nicht gab
- **Nachstellen:** `massen abenteuer 0 400 aus.tsv`, Lauf 272, Tag 109, `abenteuer.ueberfall_8`.
- **Erwartet:** nur, wenn man die drei am Vortag getroffen hat. **Bekommen:** in 24 von 24 Fällen gab es am Vortag keine solche Begegnung.
- **Wo noch:** Keine zweite Rückbeziehung auf ein bestimmtes früheres Treffen gefunden.

### F22 · Art 21 · Schwere C · „Fixseile ausgebessert“, obwohl nichts kaputt war
- **Erlebt:** Nach jeder Kontrolle heißt es, die Seile seien ausgebessert.
- **Nachstellen:** `massen expedition`: Von 465 Tagen mit dem Satz hatten 363 weder altes noch weggerissenes Seil.
- **Erwartet:** nur nach einem Schaden.
- **Ursache:** `ExpeditionTag.cs` Zeile 56.
- **Wo noch:** Offen, die anderen Meldungen aus Liste 2 hatten den Fehler nicht.

### F24 · Art 32 · Schwere C · Abenteuer zeigt mehr als vier Sätze am Tag
- **Erlebt:** Lange Textblöcke, manchmal derselbe Satz zweimal.
- **Nachstellen:** `massen abenteuer`, zum Beispiel Lauf `211:neuseeland:leute=5:koennen=7`, Tag 27 (18 Sätze).
- **Erwartet:** Konzept Zeile 6103: höchstens vier, nichts doppelt. **Bekommen:** 833 von 24824 Tagen über vier, 9 Tage mit wortgleicher Wiederholung.
- **Ursache:** `SpielwerteAbenteuer.cs` Zeile 244 zeigt alles.
- **Wo noch:** Tour (994 Szenen) und Expedition (3753 Szenen) halten sich daran.

### F27 · Art 26 · Schwere C · Planen zeigt nicht, ob der Gipfeltag als Winter zählt
- **Erlebt:** Wer einen Wintergipfel will, erfährt es erst hinterher.
- **Nachstellen:** In `spiel/texte/de.json` und `en.json` nach „Winter“ suchen: kein Text zum Planen, nur Vorliebe, Auszeichnung, Bericht und Karrierepunkte. In `kern/Seiten` wird Winter beim Planen nirgends bestimmt.
- **Erwartet:** Konzept Zeile 14071: Man sieht es beim Planen.
- **Ursache:** nicht gebaut.
- **Wo noch:** Tour und Expedition. Die Karriere habe ich nicht geprüft.
- **Vorschlag:** Beim gewählten Datum eine Zeile „zählt als Winter“ zeigen.

### F29 · Art 3 · Schwere C · Drei veraltete Notizen
- **Erlebt:** nichts.
- **Nachstellen:** (a) `Notfall/SpielkernNotfall.cs` 22 sagt zur Liste der anderen Teams „bis dahin leer“ und wartet auf ein Paket. Die Liste wird nie gefüllt, die Helfer kommen inzwischen über `Teams/Gemeinschaft.cs` 59. (b) `Wert/Rekordbuch.cs` 49 sagt, die Karte vom Everest gebe es noch nicht, sie liegt im Kartenprojekt. (c) `Daten/DatenLader.cs` 48 sagt, Abenteuerkarten könne das Spiel noch nicht laden, Abenteuer werden aber gespielt.
- **Erwartet:** Notiz und Spiel sagen dasselbe.
- **Ursache:** Notiz nicht nachgezogen.
- **Wo noch:** siehe Liste 4, zweiter Teil.
- **Vorschlag:** Notizen streichen, leere Liste bei (a) entfernen.

### F33 · Art 5 · Schwere C · Halber Spielstand gilt als heil
- **Erlebt:** Laden klappt ohne Meldung, danach ist der Stand ein anderer oder jeder Klick tut nichts.
- **Nachstellen:** `dotnet run -c Release --project spiel/red5/g/fehler -- aus.tsv`, Zeilen „geladen … anders“.
- **Erwartet:** „Spielstand ist kaputt“. **Bekommen:** in 26 Fällen geladen und anders: Körper einer Person fehlt (17, sie ist dann frisch und gesund), Teil `stand` fehlt oder ist leer (6), `werte.tour` fehlt (3). Bei Tour und Expedition kommt danach bei `stand` und `werte.tour` beim Weiterspielen ein innerer Fehler (6).
- **Ursache:** `Koerper/SpielkernKoerper.cs` und die anderen Ladestellen legen Fehlendes neu an.
- **Wo noch:** 77 weitere fehlende Angaben werden auch geschluckt, der Stand war in der geprüften Lage danach gleich. Die Kennung der Tour (3) ist ohne Belang.
- **Vorschlag:** Fehlen Körper, `stand` oder `werte.tour`, als kaputt melden.

### F34 · Art 5 · Schwere C · Fehlende oder leere Textdateien bleiben still
- **Nachstellen:** `liste5_daten.tsv` (`dotnet run -c Release --project spiel/red5/g/daten -- aus.tsv`).
- **Erlebt:** Ohne `berg.de.json` oder `gegenden.de.json` erscheinen die Sätze auf Englisch. Keine Meldung, kein Eintrag.
- **Erwartet:** Eintrag im Protokoll. **Bekommen:** „KEINE Meldung beim Start“ bei fehlender Datei (`berg.de`, `gegenden.de`, `gegenden.en`) und bei leerem Inhalt (`de`, `berg.de`, `berg.en`, `abenteuer.en`, `gegenden.de`).
- **Ursache:** `Texte.cs` nimmt still die andere Sprache.
- **Wo noch:** die Textdateien der Karriere (nicht Teil des Auftrags). Kaputte deutsche Dateien stehen nur als Hinweis im Protokoll, das ist genug.
- **Vorschlag:** Beim Start melden, wenn eine erwartete Datei fehlt oder leer ist.

### F35 · Art 21 · Schwere C · Fehlt ein Eintrag, nennt das Spiel ihn nicht
- **Nachstellen:** `dotnet run -c Release --project spiel/red5/g/schluessel -- aus_0.tsv 0 2` und `… 1 2` (nur Kopien in /tmp).
- **Erlebt:** „The given key was not present in the dictionary“, ohne Datei und ohne Namen.
- **Bekommen:** 585 Einträge einzeln weggelassen: 310 Mal bricht der Start ab (0 Mal mit Datei oder Name), 117 Mal Fehler erst beim Spielen, 158 Mal nichts, **0 Mal** eine Startmeldung. Leerer Inhalt einer ganzen Datei: 32 Abbrüche beim Start.
- **Ursache:** Die Datendateien werden mit `GetProperty` gelesen, ein fehlender Eintrag wird nicht mit Datei und Name abgefangen.
- **Wo noch:** Daten der Karriere und `routen.json` nicht einzeln geprüft.
- **Vorschlag:** Eine Stelle, die beim Fehlschlag Datei und Eintrag nennt.

### F36 · Art 7 · Schwere C · Einstellungen nicht gespeichert, niemand erfährt es
- **Nachstellen:** `liste5_gezielt.tsv`, Zeile „im Menü gewechselt“: Die Einstellung wirkt, die Datei ist nicht schreibbar, „Meldung auf der Seite ''“, Protokoll leer.
- **Erwartet:** Satz oder Protokoll. **Bekommen:** nichts, beim nächsten Start gilt das Alte.
- **Ursache:** `Seiten/Drueber.cs` 95 beachtet das Ergebnis von `Speichere()` nicht.
- **Wo noch:** Beim Beenden ohne laufende Tour wird das Ergebnis des Speicherns auch nicht beachtet (`SpielkernSeiten.cs` 188, nur gelesen).
- **Vorschlag:** Denselben Satz zeigen wie beim Spielstand.

## Verdacht (nicht nachgestellt)

- **V1 (Art 26):** Der blasse Punkt „zuletzt gesehen um …“ am Berg kann nie erscheinen. Die einzige Stelle, die andere Leute anlegt (`SpielwerteTour.cs` 167), gibt nie einen Zeitpunkt mit. Nur gelesen.
- **V2 (Art 9):** Das Schild am selbst gebauten Lager („Camp 7“, `Bergansicht.cs` 251) zeigt eine laufende Nummer der ganzen Gegend, nicht die Nummer deines Lagers. In den Probespielen nicht erreicht.
- **V3:** Die Knöpfe im Notfall (`Szenenfolge.cs` 256) kamen nie vor.
- **V4 (Art 9):** „a thousand feet“ (King Swing, deutsch „dreihundert Metern“) und „about three metres“ (Robbe) stehen fest im Text und rechnen nicht um. Kamen in keinem Probespiel.
- **V5:** 55 Texte mit Zahl kamen in keinem Probespiel vor (in `liste1_teil_b.tsv` markiert). Sie werden in Liste 2 und 3 weiter verfolgt.
- **V6 (Art 10):** Die Vorratstage am Berg zählen den, der am meisten hat (`SpielwerteTour.cs` 112), die Expeditionsseite den Schnitt. In 6 Probespielen kein Unterschied gesehen.
- **V7:** „Everything is packed. You could leave around 12 am.“ erscheint sehr oft, die Touren beginnen dann wirklich um Mitternacht. Kein Anzeigefehler, Ursache offen.
- V12: 88 Sätze setzen etwas voraus, das ihre Bedingung nicht verlangt, ich habe sie aber nicht in der falschen Lage gesehen oder konnte es aus dem Lauf nicht ablesen. 33 setzen einen Gegenstand oder eine Vorgeschichte voraus (Zelt, Seil, Stange, Kocher, Hängematte, Gewehr), 22 eine Tageszeit oder Dauer, 17 einen Ort („in der Wand“, „in der Rinne“), 8 ein Wetter, 6 Begleitung, 2 Sonstiges. Alle mit Grund in `red5/g/liste3.tsv`.

- V13 (Art 11): `Leiten/Marsch.cs` 229 nimmt für die Nahrungssuche auf dem Anmarsch immer Dezember bis Februar als Winter, auch auf der Südhalbkugel. `SpielkernNotfall.cs` 49 und `AbenteuerTag.cs` 211 beachten den Süden. Nicht nachgestellt, weil es im Prototyp keinen Anmarsch zum Anklicken gibt.
- **V14** Sind alle Namen vergeben, tut „neu würfeln“ nichts und sagt nichts (`Kletterer/NeuerKletterer.cs` 213). Nur mit künstlich winzigen Namenslisten erreicht.
- **V15** Bei unlesbarem Spielstand sagt der Start nichts, und eine neue Tour könnte ihn ohne Frage überschreiben (`SpielkernSeiten.cs` 43, nur gelesen).
- **V16** 55 Einträge der Spieldaten liest das Programm unter diesem Namen nirgends (`liste5_schluessel_still.tsv`). Ob dahinter Regeln fehlen, ist nicht geprüft.

## Liste 1: Anzeigen

- **Teil A, Stellen im Programm, die eine Zahl zeigen:** geprüft 250 von 250 (`red5/g/liste1_teil_a.tsv`). 216 stimmt, 11 Fund, 4 Verdacht, 19 ohne angezeigte Zahl (innerer Schlüssel, toter Code, Fehltreffer). 242 liefen in Probespielen.
- **Teil B, Texte mit Zahl oder Einheit:** 244 von 244 eingeordnet (`red5/g/liste1_teil_b.tsv`). 159 stimmt, 28 Fund, 57 Verdacht.
- **Umrechnung:** je 6 Spiele in allen vier Einstellungen (Saat 1 bis 6, 1500 Klicks), `red5/g/vergleich.py`. 31.591 Werte in Metern, 9.928 Temperaturen, 10.908 Entfernungen gegen eigene Rechnung, 8.994 Gewichte unverändert. 149.808 Textpaare Deutsch gegen Englisch mit gleichen Zahlen, Abweichung nur bei Zahlen in Namen.
- **Was „stimmt“ heißt:** die Stelle lief, die Zeile ist gelesen (die Zahl ist das, was danebensteht), die Umrechnung ist im Vergleich geprüft. Dauer im Schlussbericht der Expedition gegen den Kalender: 18 von 18 gleich.
- **Kein Anzeigefehler, nur nebenbei:** In `Formate.Grad` fehlt bei Fahrenheit die Zahl 32. Niemand ruft die Stelle auf.

- **V8 (Art 5):** Bist du selbst vorn und hast kaum Sicherung, kommt kein Satz (alle Texte reden über einen anderen). In den Massenläufen 65 mal gesucht und nichts gefunden. Kann Absicht sein.
- **V9 (Art 5):** Ein bleibender Schaden wird weder auf der Tour noch im Abenteuer als Meldung gesagt. Nur gelesen.
- **V10:** 83 Geschehnisse haben eine Abrufstelle, kamen aber in keinem Lauf beim Spieler vor (in `liste2_teil_a.tsv`).
- **V11:** 27 Texte zum Anmarsch liegen für später bereit (im Prototyp kein Anmarsch).

## Liste 2: Meldungen

- **Teil A, Geschehnisse:** geprüft 377 von 377 (`red5/g/liste2_teil_a.tsv`): 292 stimmt, 2 Fund (F8, F9), 83 Verdacht. Je Geschehnis: wie oft beim Spieler, wie oft mit Satz, Abrufstelle.
- **Teil B, Texte aus `en.json` und `gegenden.en.json` ohne Karriere:** geprüft 1928 von 1928 (`red5/g/liste2_teil_b.tsv`): 1779 stimmt (Abrufstelle vorhanden), 122 Fund (F10), 27 Verdacht (V11). Die Sätze vom Berg und aus den Abenteuern hängen an den Geschehnissen aus Teil A.
- **Änderungen am Zustand:** Stand der Expedition, Haltegrund, Tagesarbeit und Grund des Tages haben je einen Text (Anzahl im Programm gleich Anzahl der Texte). Körpermeldungen: Expedition F7, sonst V9.
- **Wichtige Geschehnisse, die stimmen:** In der Expedition wurde alles selbst Miterlebte zu Tod (9 von 9), Lagerverlust (1 von 1) und kaputtem Zelt (4 von 4) gesagt. Auf der Tour stehen Sturz, Tod und verlorene Ausrüstung im Tagebuch, auch wenn die Szene übersprungen wurde.
- **Massenlauf:** ganze Spiele ohne Oberfläche, `red5/g/massen/`. Er braucht Mitschreibstellen, die `kopie.py` nur in eine Kopie setzt (Aufruf steht oben in der Datei). Gelaufen: rund 850 Touren, 200 Expeditionen, 3000 Abenteuer. Danach `liste2_ergebnis.py`.

## Liste 3: Sätze

Geprüft 3022 von 3022 (Berg 2311, Abenteuer 572, Szenentexte 139), jeden einzeln gelesen. Deutsche Sätze gibt es nur 36 (Pendel), auch die gelesen. Ergebnis je Satz in `red5/g/liste3.tsv`: stimmt, Fund (F13 bis F17) oder Verdacht mit Grund.

„Stimmt“ heißt hier: Beim Lesen keine Voraussetzung gefunden, die die Bedingung offen lässt. Ob das Ereignis selbst immer zur richtigen Zeit ausgelöst wird, habe ich nicht für jeden Satz einzeln im Lauf geprüft. Gegenprobe für die verdächtigen Sätze: rund 4.300 Probespiele (`red5/g/liste3_belege.py`).

## Liste 4: Konzept und Kommentare

**Erster Teil, Zahlen und Tabellen aus den Kapiteln zum Berg, zur Expedition und zum Abenteuer:** geprüft 1150 von 2093 Zeilen. Davon 1111 stimmt, 39 Fund (F18 bis F26). 242 Zeilen gehören zur Karriere oder zum Aufbau der Welt. **701 Zeilen sind nicht geprüft**, vor allem Ergebnisse von Probeläufen, Werte, die in den Karten stecken, und Beispielrechnungen. Gründe je Zeile in `red5/g/liste4_zeilen.tsv`.

**Zweiter Teil, Kapitel Fähigkeiten, Eigenschaften, Verletzungen und Anreise** (fehlten im ersten Teil): geprüft 151 von 314 Zeilen, alle stimmt. 162 gehören zur Karriere oder zur Welt, 1 nicht geprüft. Liste: `red5/g/liste4_zeilen_koerper.tsv`.

„Stimmt“ heißt bei den meisten Zeilen: Die Zahl im Konzept steht so in den Spieldaten. Ob das Programm jeden dieser Werte auch benutzt, habe ich nur an einem Teil nachgestellt (Gefahren, Wetter, Sauerstoff, Gefühlte Kälte, Seile, Erschöpfung). F18 bis F26 zeigen, dass „steht in den Daten“ allein nicht reicht.

**Kommentare:** 297 Notizen im Programm sagen, was gilt oder noch fehlt (`red5/g/liste4_kommentare.tsv`, gesucht nach den Wörtern in `red5/g/kommentare.py`). Gegen das Verhalten geprüft habe ich die, die etwas als ausgeschaltet, leer oder noch nicht gebaut bezeichnen (F28, F29). Bei 12 Notizen mit festen Regeln habe ich nur den Programmtext daneben gelesen, er passt. **Die übrigen sind nicht nachgestellt.**

## Liste 5: Fehlerwege
Liste der Stellen aus dem Programm: `g/fehlerstellen.py`. Ergebnis je Stelle: `g/liste5_stellen.tsv`.

**Auffangstellen: geprüft 61 von 69.** stimmt 56, Fund 3 (F31, F32, F36), Verdacht 10 (davon 8 nicht ausgelöst: das Windows-Fenster läuft hier nicht). Dass eine Stelle wirklich lief, ist mit Zählmarken in einer Kopie gemessen (`g/fang.py`), für die Oberfläche im Browser (`g/liste5_js.py`).

**Ersatzstellen (etwas Fehlendes wird ersetzt): nicht einzeln geprüft, 0 von 1031 Zeilen.** Das sind vor allem `??` und Nachschlagen in Listen, meist gewöhnlicher Ablauf. Stattdessen wurde das Fehlende von außen erzeugt:

| Was beschädigt | Fälle | Ergebnis |
|---|---|---|
| Spielstand, Feld für Feld (Tour, Expedition, Abenteuer) | 535 | 429 gemeldet, 106 geladen (F33), 0 Abstürze, 0 Mal der laufende Stand verändert |
| Jede Datei in `daten` und `texte`: weg, kaputt, leer | 414 | F34, F35 |
| Jeder Eintrag der oberen Ebene in 67 Datendateien | 585 | F35, V16 |
| Kartendateien, gesperrte Dateien, Einstellungen, Server | `liste5_gezielt.tsv` | F32, F36 |
| Ein Abenteuer unter 21 | 21 | F30, F31 |

**Entscheidung mit Vorschlag:** Die 1031 Ersatzzeilen einzeln zu prüfen wäre ein eigener Auftrag (mitzählen, welche in ganzen Spielen greifen). Vorschlag: dafür einen eigenen Prüfer ansetzen.

## Je Fehlerart
| Art | Funde | Was versucht wurde |
|---|---|---|
| 3 Übergang nur halb | F16, F19, F23, F29 | beim Lesen der Listen 3 und 4; die Übergänge selbst nicht als eigene Liste |
| 5 Stilles Ausweichen | F32, F33, F34 | 61 Auffangstellen, 1555 Beschädigungen (Stand, Dateien, Einträge); 1031 Ersatzzeilen nicht einzeln |
| 7 Keine Rückmeldung | F1, F7, F31, F36 | 377 Geschehnisse, 1928 Texte, 69 Auffangstellen |
| 9 Anzeige passt nicht zur Rechnung | F3, F4, F5, F6, F25 | 250 Anzeigestellen, 244 Texte mit Zahl |
| 10 Falscher Ersatzwert | F1, F2, F12 | wie bei 9 |
| 11 Falscher Zeitraum | F21 | Liste 4, dazu 18 Dauern gegen den Kalender |
| 12 Läuft, ist aber Unsinn | keine eigenen | 3022 Sätze einzeln gelesen; ganze Spiele nicht wie ein Tourenbuch gelesen, also **nicht geprüft** |
| 16 Prüfung nach der Zusage | keine | **nicht geprüft**, keine Liste aller Zusagen gebildet |
| 17 Falsche Reihenfolge | keine, ein Verdacht bei F3 | nur nebenbei, also **nicht geprüft** |
| 19 Versteckt eingeschaltet | F28 | 297 Notizen im Programm, davon die zu „aus“ und „fehlt noch“ |
| 20 Beschriftung falsch herum | F20 | Schalter nicht einzeln betätigt, also nur teilweise |
| 21 Meldung ohne Zusammenhang | F17, F22, F35 | 3022 Sätze, 585 fehlende Einträge |
| 26 Gebaut, nie angeschlossen | F7, F8 bis F11, F18, F19, F20, F23, F26, F27, F30 | 377 Geschehnisse, 1928 Texte, Liste 4 |
| 29 Text passt nicht zur Lage | F3, F13 bis F17 | 3022 Sätze, rund 4300 Probespiele |
| 32 Zwei Regeln widersprechen sich | F18, F24, F25 | Liste 4, 1150 Zeilen |

**Nicht geprüft**, weil sie nicht zu meinen fünf Listen gehören: Art 1, 2, 4, 6, 8, 13, 14, 15, 18, 22, 23, 24, 25, 27, 28, 30, 31.

## Nebenbei

Beim Einrichten habe ich in der Verlaufsliste des Zweigs die Überschriften anderer Prüfer gesehen. Ihre Berichte habe ich nicht gelesen.

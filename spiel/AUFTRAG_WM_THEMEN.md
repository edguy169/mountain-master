# Auftrag World Mode, die Themen

Stand 31.12.2026. Zeit, Leute, Geld, Beziehungen, Ruhm und Planung sind fertig und geprüft. **Freigegeben sind jetzt Thema 5, Expeditionen, und die Ereignisse zuhause** (beide ganz unten). Danach kommen die Seiten. Plan `konzept/Codingplan_World_Mode_v16.md`, Konzept `konzept/Konzept_v455.txt`.

## Für alle Themen

**Lesen, mehr nicht:** `REGELN.md` nur, wenn du an Karten kommst (das ist nicht vorgesehen), sonst `spiel/WM_GERUEST.md`, die Regeln für alle in `spiel/AUFTRAG_WM.md`, der eigene Anschluss, die eigenen Zeilen in `spiel/WM_ANFRAGEN.md` und im Konzept die P-Nummern des Pakets, an dem du gerade bist (mit grep suchen, nicht das ganze Konzept lesen).

**Wo gebaut wird**

- Nur im eigenen Ordner in `spiel/kern/Karriere/`, dazu eigene Prüfungen in `spiel/kern.tests/Karriere/<Thema>/`, eigene Texte `spiel/texte/karriere_<thema>.en.json` und `.de.json`, eigene Zahlen in `daten/`.
- **Die Regeln am Berg sind tabu**, denn daneben wird geeicht. Das sind `kern/Bewegung`, `Gefahren`, `Koerper`, `Entscheiden`, `Leiten`, `Lager`, `Notfall`, `Linien`, `Wert`, `Welt`, `Karriere/Fern` und ihre Zahlen in `daten/`. Brauchst du dort etwas, kommt eine Zeile in `spiel/WM_ANFRAGEN.md`, und du baust mit einem Platzhalter weiter. Fällt dir dort eine Zahl auf, kommt sie in `spiel/EICHEN.md`.
- `kern/Seiten` und `spiel/oberflaeche` gehören dem Thema Seiten. Auch dafür nur Anfragen.
- Einen neuen Eintrag im eigenen Anschluss darf man dazulegen. Ändern oder streichen nur, wenn kein anderes Thema ihn benutzt.

**Wie gebaut wird**

- Vorlagen in `verfahren/spiel/*_probe.py` geben vor, was herauskommen soll. Gleiche Würfel, gleiches Ergebnis. Widerspricht die Vorlage dem Konzept, gilt das Konzept.
- Gerechnet wird nur, wer gerade etwas entscheidet oder am Berg ist. Niemals alle Leute durchgehen (P117, P343). Beim Spielen wird keine Datei gelesen.
- Regeln gelten für den Spieler und alle anderen gleich. Der Unterschied ist nur, dass der Spieler einzelne Buchungen und Tage sieht (P145).
- Speichern und Laden mittendrin geht genau gleich weiter, auch bei offener Frage.
- Texte kurz, einfach und in Umgangssprache, Englisch und Deutsch, ohne Gedankenstriche. Im Spiel steht nie, dass etwas geschätzt ist.
- Fehlt eine Regel, wird sie sinnvoll ergänzt, im Code als ANNAHME markiert und im Bericht als Frage mit Vorschlag vorgelegt. Vorher prüfen, ob eine vorhandene Regel das schon abdeckt. Nicht anhalten.

**Fertig heißt**

- Jeder Punkt des Pakets im Konzept ist gebaut oder steht mit Grund als Anfrage in der Liste. Im Bericht steht je P-Nummer eine Zeile (gebaut, Anfrage, Annahme).
- Alle Anfragen an das eigene Thema sind beantwortet und auf erledigt gesetzt.
- Alle Datendateien des Pakets werden wirklich benutzt (Tabelle „Damit nichts liegen bleibt“ im Plan).
- **Der Spieler merkt es.** Für jeden Punkt steht im Bericht, wo er ihn im Spiel sieht oder benutzt, und wer das baut, falls es noch fehlt.
- Eigene Prüfungen grün, die gemeinsamen in `WeltTests` auch. Zwei Wochen mit 1.000 Leuten bleiben unter 2 Sekunden, auch nach 50 Jahren.
- Nur die betroffenen Prüfungen laufen lassen, höchstens ein Gesamtlauf ganz am Ende.
- Nach jedem Paket hochladen, die Zeile in `STAND.md` ändern und den Bericht `spiel/BERICHT_WM_<THEMA>.md` ergänzen. Danach ohne Halt weiter zum nächsten Paket.

## Thema 1, Zeit (WM0.2, WM0.3, WM0.4)

Ordner `Zeit/`, Bericht `spiel/BERICHT_WM_ZEIT.md`.

1. **Reisen zuerst (WM0.3**, P73, P74, P76, P131, P132, P244**).** Daten in `daten/orte.json`, `anmarsch.json`, `reisezeit.json`, `abgelegenheit.json`, `wissen_und_wege.json`. Wege, Kosten und Dauer je Jahr vom Wohnort aus, mit Schiff und Flug, Hausberge, Anmarsch und Träger, gute Monate. Vorlagen `anmarsch_probe`, `reisezeit_probe`, `heimweg_probe`.
2. **Welt im Takt (WM0.2**, P91, P93, P115, P116, P117, P122, P167, P345**).** Die ferne Rechnung gibt es schon (`Karriere/Fern`), sie wird nur benutzt. Zu bauen ist, wer nah und wer fern ist, was zwei Teams am selben Berg miteinander zu tun haben und dass die Folgen einer Tour in die Welt kommen (Anfragen 2, 10, 11 und 12). Vorlagen `am_selben_berg_probe`, `etappen_probe`.
3. **Alle Karten (WM0.4**, P115, P118, P312, P329**).** Karten laden und wieder vergessen, Nachbarstücke, verlassene Lager, was vorher am Berg war. Höchstens drei Gebiete zugleich im Speicher. Vorlage `karten_probe`. Fehlt eine Karte im Kartenordner, rechnet das Spiel dort fern und stürzt nicht ab.
4. **Messen.** Eine Woche im Hochsommer mit 1.000 Leuten, 1963 und 2013. Für alle fernen Teams sind 0,5 Sekunden das Ziel. Was darüber liegt, mit Ursache in den Bericht.

Probe am Ende: Welt ohne Spieler von 1963 bis 1973. Wie viele Touren, Gipfel, Verletzte und Tote je Jahr, an welchen Bergen, als kleine Tabelle. Nichts daran drehen.

## Thema 2, Leute (WM1.1, WM1.3, WM1.4, WM1.2, WM1.5)

Ordner `Leute/`, Bericht `spiel/BERICHT_WM_LEUTE.md`. Die Namen im Spiel sind erfunden. Nirgends im Code, in Texten oder im Bericht steht, wer in Wirklichkeit gemeint ist.

1. **Die Welt am 1. Januar 1963 (WM1.1**, P204, P209, P212, P230, P274, P199**).** Vorgefertigte und gewürfelte Kletterer, ihre Erfolge, Partner und Bekannten, schon geplante Expeditionen. Daten `figuren_*`, `bekannte_zum_start`, `beziehungen_1963`, `erfolge_bis_1962`, `expeditionen_zum_start`, `startansehen_1963`, `lebenstraum_1963`, `frauen`, `hall_of_fame_*`. Vorlagen `figuren`, `bekannte`, `startansehen`, `zum_start`, `frauen` (jeweils `_probe`). Was anderen Themen gehört (Vertrauen, Ansehen, Traum, Expedition), wird über deren Anschluss übergeben.
2. **Lernen und Form (WM1.3**, P55, P56, P57, P62, P95**).** Lernen auf Touren (Meldung `AmBergGelernt`) und im Training, mit Passung, Talent, Schwerpunkt und Bremse, Form verlieren und zurückholen, einüben. Vorlage `talent_und_bedeutung_probe`. Anfrage 8.
3. **Körper für eine Tour.** Aus Form, Alter und Verletzungen den Körper zu Beginn einer Tour aufbauen, auch für ferne Touren (Anfragen 5 und 9).
4. **Älter werden (WM1.4**, P121, P210, P299, P322**).** Kraft, Krankheiten, Herz und Schlaganfall, Dauerschäden, Rückfall, natürlicher Tod. Daten `altern`, `schlaganfall`, `verfassung`. Vorlagen `altern_probe`, `schlaganfall_probe`.
5. **Nachwuchs und Herkunft (WM1.2**, P73, P81, P82, P153, P197, P205**).** Neue Kletterer je Land und Jahrzehnt, Wohnorte, umziehen, Kinder, die selbst klettern. Daten `herkunft`, `namen`, `orte`, `umziehen`, `kinder_klettern`. Vorlagen `umziehen_probe`, `zweite_generation_probe`.
6. **Kindheit und Jugend (WM1.5**, P35, P186, P188**).** Tutorial ab etwa 4 Jahren, erste Skills und Kontakte, sieben Startregionen, oder gleich erwachsen anfangen. Nur der Kern mit Fragen und Folgen, die Seiten macht Thema 8. Daten `kindheit`. Vorlage `jugend_probe`.

Probe am Ende: 50 Jahre ohne Spieler. Je Jahrzehnt, wie viele leben, wie alt sie sind, wie gut die besten zehn sind, woran sie sterben. Nichts daran drehen.

## Thema 6, Geld (WM5.1, WM5.2, WM5.3, WM5.4)

Ordner `Geld/`, Bericht `spiel/BERICHT_WM_GELD.md`.

1. **Beruf und Urlaub (WM5.1**, P79, P89, P90, P218, P228, P271**).** Berufe je Land, Arbeitswoche, Urlaub, kündigen, Bergführer, Saisonarbeit, Profi, dazu Länder mit festem Staatsgehalt. Daten `karriere`, `lohn_und_leben`, `saisonarbeit`, `markt_regionen`. Vorlagen `geld_probe`, `profi_probe`.
2. **Haushalt (WM5.2**, P151, P162, P220, P264**).** Lohn, Miete, Haus, Kredit, Lebensstandard, Absicherung für die Rettung. Daten `lebensstandard`, `rettung_regionen`. Vorlagen `geld_probe`, `lebensstandard_probe`, `familienkosten_probe`. Bei den anderen Kletterern gilt eine feste Summe im Monat (P145).
3. **Ausrüstung kaufen (WM5.3**, P31, P139, P141, P223**).** 13 Teile, Preise und was es wann und wo gibt, Zustand und flicken, Bilder und Bücher vom Berg. Daten `ausruestung`, `neuerungen_news`. Was jemand hat, geht als `Ausstattung` an den Berg, Verlorenes kommt danach weg (Anfrage 6).
4. **Geldgeber (WM5.4**, P142 bis P149, P153 bis P157, P249, P251, P252, P294**).** Firmen, Stiftungen, Förderer, Vereine und Staat mit Bedingungen und Rechten. Ansehen und Ruhm kommen über den Anschluss von Thema 7, solange dort ein Platzhalter steht, reicht der. Daten `geld_auftreiben`, `vereine_und_leiter`. Vorlagen `stiftung_probe`, `rechte_probe`.

Probe am Ende: Je ein Lehrer, Arbeiter, Bergführer, Student und Profi aus fünf Ländern (Deutschland, USA, Großbritannien, Polen, Nepal), 1963 bis 1983 ohne Spieler. Konto, Lohn, Wohnung und wer pleitegeht, als kleine Tabelle. Nichts daran drehen.

## Für Beziehungen, Ruhm und Planung zusätzlich

- Zeit, Leute und Geld sind echt. Zwischen den drei neuen Themen antwortet bis zur Abgabe der Platzhalter. Nach jedem Paket den Stand holen, was die anderen schon haben, benutzen und den eigenen Platzhalter dafür streichen.
- Am Berg arbeitet daneben S4e (FIX-9). Dessen Ordner bleiben tabu, auch `Karriere/Fern`.
- `Zeit/`, `Leute/` und `Geld/` nur ändern, wenn dort ein Platzhalter für das eigene Thema herausfliegt. Danach deren Prüfungen laufen lassen.
- Gerechnet wird Regel für Regel aus dem Konzept. Am Ende noch einmal jede P-Nummer des Themas mit dem Code vergleichen, bevor der Bericht „fertig“ sagt.

## Thema 3, Beziehungen (WM2.1, WM2.2, WM5.5, WM5.6, WM4.5)

Ordner `Beziehungen/`, Bericht `spiel/BERICHT_WM_BEZIEHUNGEN.md`. Anfragen 23, 29, 38.

1. **Beziehungen (WM2.1**, P48 bis P53, P130**).** Vertrauen und Sympathie über Jahre, Streit, Rivalen, Freunde des Betroffenen. Am Berg rechnet S4e schon, dieselben Regeln gelten zuhause. Daten `beziehungen`, `beziehungen_1963`. Vorlage `kletterpaar_probe`.
2. **Kennenlernen (WM2.2**, P87, P198, P305, P306**).** Klettergarten, Hütte, Verein, Tour, wen man kennt und was man voneinander weiß. Daten `kennen`, `kennenlernen`, `leute_kennenlernen`, `eigenschaften_aenderungen`. Vorlagen `begegnung`, `kennenlernen`, `kennen`, `zusammen_weg` (jeweils `_probe`).
3. **Privatleben (WM5.5**, P195, P196, P200, P201, P202, P255, P256, P257, P259 bis P263, P265, P266, P272, P307**).** Partner, Hochzeit, Kinder, Trennung, Angst um den Kletterer, Tod in der Familie, der Partner fährt mit, zusammenziehen, umziehen mit Familie. Daten `partner`, `heirat_und_kinder`, `familie_npc`, `glaube`. Vorlagen `partner`, `familie`, `kinder`, `trennung`, `glaube`.
4. **Mentor (WM5.6**, P273**).** Einen finden und selbst einer werden. Wer aus der Kindheit kommt, behält seine Mentoren. Daten `mentor`. Vorlagen `mentor`, `mentor_welt`.
5. **Unfaire Tricks und Geschichten (WM4.5**, P238, P239, P240**).** Absprachen brechen, erzählen, lügen, Streit um Gipfel. Daten `erzaehlen`. Vorlagen `tricks`, `erzaehlen`.

Probe am Ende: 50 Jahre ohne Spieler. Je Jahrzehnt, wie viele Freunde, Partner und Rivalen jemand hat, wie viele heiraten, Kinder bekommen und sich trennen. Nichts daran drehen.

## Thema 7, Ruhm (WM6.1, WM6.2, WM6.3, WM6.5, WM6.4)

Ordner `Ruhm/`, Bericht `spiel/BERICHT_WM_RUHM.md`. Anfragen 32, 41. Die Namen im Spiel sind erfunden, nirgends steht, wer in Wirklichkeit gemeint ist.

1. **Ansehen und Ruhm (WM6.1**, P32, P33, P34, P86, P88, P127, P189, P190, P191, P315 bis P318, P332**).** Szene und Öffentlichkeit, Rückgang, Sammelziele, große Preise, Erste Frau, Erster aus dem Land. Der Wert einer Tour kommt aus `kern/Wert`, nicht noch einmal bauen. Daten `startansehen_1963`, `bergwerte`, `tourwert`. Vorlagen `ansehen`, `ansehen_beispiele`, `ruhm`, `direttissima`.
2. **Chronik (WM6.2**, P32, P211, P337**).** Wer was wann als Erster gemacht hat, Namen für neue Routen, eigene Geschichte jeder Figur. Daten `tote_bis_1962`, `hall_of_fame_tote`, `hall_of_fame_lebende`, `personen_geschichte`, `erstbesteigungen`. Vorlage `namen`.
3. **News und Post (WM6.3**, P194, P327**).** Zeitung der Szene und persönliche Post getrennt, Neuerungen in der Welt. Daten `neuerungen_news`. Vorlage `news`.
4. **Karriereende (WM6.5**, P22, P199, P280, P289 bis P292, P295, P296**).** Ruhiger werden, Halbrente, Rente, Ehrungen, Tod und in derselben Welt weiterspielen, Comeback, mit dem eigenen Kind weiterspielen. Daten `ruhiger_werden`. Vorlage `ruhiger`.
5. **Vermarktung (WM6.4**, P253, P254, P293, P294**).** Bücher, Vorträge, Rechte, Film. Danach in `daten/geld.json` `name_bringt_geld_bis_thema_ruhm` und `buecher_von_selbst_bis_thema_ruhm` auf false. Vorlagen `buch`, `angebote`.

Probe am Ende: 50 Jahre ohne Spieler. Wann fallen die großen Ziele, wer steht je Jahrzehnt ganz oben, wie viele hören auf und in welchem Alter. Nichts daran drehen.

## Thema 4, Planung (WM3.1, WM3.2, WM3.3, WM3.4)

Ordner `Planung/`, Bericht `spiel/BERICHT_WM_PLANUNG.md`. Anfragen 11, 21, 33, 39.

1. **Ziele und Lebenstraum (WM3.1**, P30, P59, P216, P229, P267, P270, P280**).** Was jemand will und wie wichtig es ihm ist, Traum aufgeben oder verschieben, was die Leute 1963 im Kopf bremst. Daten `ziele`, `lebenstraum_1963`, `bedeutung_des_kletterns`, `nach_erlebnis`. Vorlagen `ziele`, `ziel`, `traum_weg`, `bedeutung`.
2. **Saison und Jahre planen (WM3.2**, P85, P217, P218, P228, P268, P288, P343**).** Was dieses Jahr und die nächsten Jahre dran ist, Zeit, Geld und Familie, Wochenendtouren mit halben Reisetagen am Freitag und Sonntag, fester Partner im Wochenplan, umziehen wollen. Vorher fragen, ob das Geld reicht. Heute platzen Fahrten, weil der Platzhalter das nicht tut (`spiel/BERICHT_FIX10.md`, drei Welten). Vorlagen `saison`, `planen`.
3. **Route aussuchen und vorbereiten (WM3.3**, P183, P219, P221 bis P227, P231, P285, P286**).** Wissen über den Berg, Bilder, erkunden, mehrere Versuche, weiterziehen, besseres Angebot, Konkurrenten am selben Ziel. Genug Reservetage für das Wetter (Anfrage 11). Daten `route_aussuchen`, `versuche`, `weiterziehen`, `umplanen`, `wissen_lernen`. Vorlagen `route_waehlen`, `versuche`, `weiterziehen`, `angebote`, `umplanen`.
4. **Mitkommen und absagen (WM3.4**, P149, P233, P235, P247, P298**).** Wen man fragt, wer zusagt, wer absagt, was es auslöst. Daten `mitkommen`, `absagen`. Vorlagen `mitkommen`, `absagen`, `einladung`.
5. Stiftungen verlangen eine Route jetzt von allen, nicht nur vom Spieler (Frage 1 in `spiel/BERICHT_FIX10.md`).

Probe am Ende: 50 Jahre ohne Spieler. Je Jahrzehnt, wie viele Touren ein Hobbykletterer, ein guter und einer der Besten im Jahr macht, wohin sie fahren, wie viele Fahrten platzen und warum, und wie viele je auf einen Berg über 6.000 m kommen (Anfrage 33). Nichts daran drehen.

## Nachtrag zu Thema 4, was einer überhaupt klettert (P350, 26.12.2026, freigegeben, WM Zeit)

Vom Auftraggeber: Dass drei von vier Leuten auf Berge über 6.000 m fahren, liegt nicht zuerst am Preis, sondern daran, dass viele darauf gar keine Lust haben. Dasselbe gilt für jede andere Art zu klettern.

1. **P350 bauen,** Konzept v455, direkt vor „Wer nach neuen Routen sucht (P219)“. Es betrifft große Projekte, Merkliste und neue Routen, erreichbare Ziele am Geburtstag, Weiterziehen, besseres Angebot, Ersatzziele (P286), Umziehen und die Antwort auf Einladungen (P298). Überall dieselbe eine Abfrage, ob ein Ziel zu seiner Art passt.
2. **Talent zählt mit** (Schwerpunkt Höhe, Fels und Big Wall), nicht nur die Vorlieben.
3. **Der Schritt nach oben** (`WieGross`, 1.000 m aus P216) hört bei 6.000 m auf, wenn große Höhe nicht zu ihm passt.
4. **Vorschläge für den Spieler** nach Talent und bisherigen Touren. Verboten wird ihm nichts.
5. **Prüfungen.** Ein Felskletterer mit genug Können und Geld plant nie von sich aus einen Achttausender, außer es ist sein Lebenstraum. Ein Höhenbergsteiger plant keine neue Route am El Capitan als großes Projekt. Eine große Wand ab 6.000 m, etwa die Trango-Türme, verlangt Können in Fels und Höhe. Wer beides kann, darf sie planen, wenn ihm eins von beiden liegt, dann gefällt sie ihm halb so gut, liegt ihm beides, zählt sie voll. Gesperrt wird niemand wegen seiner Art, es entscheidet das Können. Jeder findet weiter genug Ziele, keiner sitzt nur noch zuhause.
6. **Probe** über 50 Jahre ohne Spieler wie im Bericht, vorher und nachher: wer je über 6.000 m war, nach Talent getrennt, Touren im Jahr, Zahl der verschiedenen Berge, neue Routen an El Capitan und an Bergen über 6.000 m nach Talent, dazu wer große Wände ab 6.000 m plant. Nichts daran drehen.

Ergebnis in `spiel/BERICHT_WM_PLANUNG.md`, eigener Abschnitt.

**Für Thema 5, Expeditionen (31.12.2026, aus RED-E):** Anmarsch und Rückmarsch (`BeginneAnmarsch`, `BeginneRueckmarsch`, `MarschTag`, `Marsch.cs`) sind gebaut, aber nirgends angeschlossen. In der Karriere anschließen.

## Thema 5, Expeditionen (WM4.1, WM4.2, WM4.3, WM4.4), freigegeben am 31.12.2026, Chat WM-ZEIT

Ordner `Expeditionen/`, Bericht `spiel/BERICHT_WM_EXPEDITIONEN.md`. Anfragen 13, 22, 34, 40, 59, 66. Es gilt alles unter „Für alle Themen“, dazu die Regel „Der Spieler ist dabei“ am Ende von `REGELN.md`.

**Tabu sind neben den Regeln am Berg jetzt auch** `kern/Seiten` und `spiel/oberflaeche` (S4e und S6 arbeiten dort). Was dort nötig ist, wird eine Zeile in `spiel/WM_ANFRAGEN.md`.

**Neue Zahlen:** Fehlt ein Wert, den nächstliegenden vorhandenen nehmen und in `spiel/ZAHLEN_OFFEN.md` eintragen (wo, was damit im Spiel passiert, Vorschlag). Nichts eichen.

0. **Reste aus FIX-11 (Fragen 3 und 4 im Bericht, angenommen).** Wer nach der Tour dort bleibt, fehlt zuhause wie auf einer langen Fahrt (P226, Partner). Auch andere bleiben oder ziehen weiter, wenn sie Zeit und Geld haben, nach derselben Regel wie der Spieler, zuerst die ohne Familie und Stelle.
1. **Einladungen und eigene Expeditionen (WM4.1**, P84, P92, P133, P232, P234, P241, P242, P243, P245, P248**).** Einladung mit Rechten und Pflichten, Team zusammenstellen, Größe, Stil, Hochträger, Flaschen und Lager mit echten Kosten (Anfragen 13, 40, 66), vorbereiten, einlagern, Liste mit Fristen. Verhandeln mit Angebot und Gegenangebot, versprochene Aufgabe und Höhe (F12 aus RED4-K). Freie Plätze und Mentoren, Posten im Basislager für den Partner, fester Platz im Gipfelteam (Anfrage 59). Anmarsch und Rückmarsch anschließen (`BeginneAnmarsch`, `BeginneRueckmarsch`, `MarschTag`, `Marsch.cs`, alles gebaut, nirgends gerufen). Daten `einladung`, `einlagern`, `organisieren`, `organisatoren_und_gaeste`. Vorlagen `einladung`, `organisieren`, `einlagern`, `expedition` (jeweils `_probe`).
2. **Genehmigungen (WM4.2**, P12, P75, P185, P281 bis P284**).** Länder, Sperrjahre, Warteliste, Umbuchen zur halben Gebühr (P247, Anfrage 66), ohne Genehmigung gehen und die Folgen. Krieg in der Gegend (P76, Anfragen 22 und 40). Daten `genehmigungen`, `ohne_genehmigung`. Vorlagen `genehmigung_probe`, `ohne_genehmigung_probe`.
3. **Vereine, Staaten und Firmen (WM4.3**, P83, P127, P147, P149, P156, P161, P166, P187, P250, P251, P275 bis P279, P287**).** Alpenvereine und Kader, große Leiter, Organisatoren, Nachwuchsexpeditionen, zahlende Gäste, Firmen am Everest, Ostblock und China. Die 20 Expeditionen vom 1. Januar 1963 (Anfrage 34). Große fremde Expeditionen kommen auf die Karte des Spielers, wenn er am selben Berg ist (Anfrage 22). Daten `vereine_und_leiter`, `firmen_am_berg`. Vorlagen `verein_probe`, `vereine_probe`.
4. **Hochträger werden Bergsteiger (WM4.4**, P18, P163, P165**).** Daten `hochtraeger`.

**Ganze Spiele:** Für jede Frage, die der Spieler bekommt, läuft mindestens eine Karriere ohne Seiten vom Anfang (eingeladen werden, selbst einladen, verhandeln, beantragen, abgelehnt werden) bis zur Heimkehr durch. Kein Platzhalter bleibt übrig, die Liste der gestrichenen steht im Bericht.

**Gegenprobe:** Am Ende 30 eigene Stellen verdrehen, mindestens 26 müssen auffallen.

**Probe am Ende:** 50 Jahre ohne Spieler. Je Jahrzehnt, wie viele Expeditionen auf Berge ab 6.000 m gehen, wie groß sie sind, Stil, Hochträger, Flaschen, Kosten je Kopf, wer bezahlt, wie viele am Geld oder an der Genehmigung scheitern, Gipfel und Tote. Nichts daran drehen.

5. **Nachmeldung vom 31.12.2026, zuletzt machen:** Erdbeben und ihre Folgen für Expeditionen, `spiel/AUFTRAG_LAWINEN.md` Teil 2.

## Ereignisse zuhause (WM7.3), freigegeben am 31.12.2026, Chat WM-LEUTE

Bericht `spiel/BERICHT_WM_EREIGNISSE.md`. Grundlage sind die 136 Einträge in `daten/ereignisliste.json`, deren Kennung nicht mit `berg.` anfängt oder die keine haben (Zuhause, News, Planung, Post, Nach einer Tour und so weiter). Es gilt alles unter „Für alle Themen“, dazu die Regel „Der Spieler ist dabei“ am Ende von `REGELN.md`.

1. **Abgleich.** Je Eintrag: Gibt es ihn schon als Frage, Meldung, Brief oder Zeitung, wer löst ihn aus, erfährt der Spieler Grund und Folge? Ergebnis als Tabelle im Bericht (fertig, fehlt, halb). Erst danach bauen.
2. **Fehlende bauen,** im Ordner des Themas, zu dem die Regel gehört, mit den Regeln, die es schon gibt. Auswahl wie in der Liste, jede Antwort muss etwas anderes bewirken. Was zu Expeditionen, Einladung, Genehmigung oder Basislager gehört, macht WM-ZEIT gerade. Diese Einträge nur in der Tabelle kennzeichnen.
3. **Werte mitgeben.** Jedes Ereignis bekommt eine Kennung und reicht weiter, was das Spiel weiß (wer, wo, wann, wie viel, warum). Die Ereignisliste bekommt Kennung und Werte eingetragen.
4. **Unterschiede.** Ein Ereignis, das je nach Grund, Beziehung oder Charakter anders ausgeht, bekommt dafür Bedingungen, damit später verschiedene Texte möglich sind.
5. **Lücken.** Wo sich für den Spieler etwas ändert und niemand sagt es, kommt ein neuer Eintrag in die Liste.
6. **Häufigkeit.** Kein Ereignis kommt ständig, keins nie. Zehn Karrieren über 30 Jahre, je Eintrag wie oft. Was nie kommt oder nervt, in den Bericht, keine Zahlen drehen.

**Texte:** Nur schlichte Arbeitstexte, ein Satz je Fall, der sagt, was ist. `spiel/TEXTREGELN.md` gilt. Das Feld `beispiel` in der Liste ist kein Vorbild. Die fertigen Texte in beiden Sprachen macht der Textchat.

**Gegenprobe:** 30 eigene Stellen verdrehen, mindestens 26 müssen auffallen.

7. **Nachmeldung vom 31.12.2026, zuletzt machen:** Schuld nach einer Lawine und Erdbeben zuhause, `spiel/AUFTRAG_LAWINEN.md` Teil 3.

## Ereignisse zuhause, Nachtrag (Chat WM-LEUTE, 31.12.2026)

Geprüft und angenommen. Fragen 1 bis 5 wie vorgeschlagen.

1. **Verträge mit Firmen.** Läuft ein Vertrag aus, bekommt den Platz, wer dann das höchste Ansehen hat. Wer bisher drin war, kann ihn behalten, wenn er es ist. Gilt für alle, auch den Spieler.
2. **Bücher und Filme in der Zeitung.** Alle eines Monats in einer Zeile, nur Bestseller bekommen eine eigene.
3. **Antworten mit derselben Wirkung** (Abschnitt 7, „Aufgefallen“): Strafe von 0 M, verschieben oder absagen, die vier Forderungen bei einer Einladung. Jede bewirkt etwas Eigenes oder steht nur zur Wahl, wenn es sie gibt. Der Chat WM-ZEIT arbeitet dort gerade nicht.
4. **Die zwei unbemerkten Stellen** der Gegenprobe (leeres Versprechen kostet nichts, Polizei bis 1983) bekommen eine Prüfung.
5. **`KindheitSeitenTests.Alle_sieben_Regionen`** ist rot, in Kalifornien kommt die Antwort „Säcke nachziehen“ nie vor. Ursache finden und beheben.

Danach fünf Karrieren über 30 Jahre: Findet ein Star jetzt eine Firma, wie viele Zeilen im Jahr kommen in die Zeitung. Bericht ergänzen.

# Auftrag World Mode, die Themen

Stand 25.12.2026. Vorbereitet und vom Auftraggeber gewünscht sind **Zeit, Leute und Geld**. Die übrigen fünf (Beziehungen, Planung, Expeditionen, Ruhm, Seiten) folgen erst nach zwei Prüfungen (RED 3). Plan `konzept/Codingplan_World_Mode_v11.md`, Konzept `konzept/Konzept_v451.txt`.

## Für alle Themen

**Lesen, mehr nicht:** `REGELN.md` nur, wenn du an Karten kommst (das ist nicht vorgesehen), sonst `spiel/WM_GERUEST.md`, die Regeln für alle in `spiel/AUFTRAG_WM.md`, der eigene Anschluss, die eigenen Zeilen in `spiel/WM_ANFRAGEN.md` und im Konzept die P-Nummern des Pakets, an dem du gerade bist (mit grep suchen, nicht das ganze Konzept lesen).

**Wo gebaut wird**

- Nur im eigenen Ordner in `spiel/kern/Karriere/`, dazu eigene Prüfungen in `spiel/kern.tests/Karriere/<Thema>/`, eigene Texte `spiel/texte/karriere_<thema>.en.json` und `.de.json`, eigene Zahlen in `daten/`.
- **Die Regeln am Berg sind tabu**, denn daneben wird geeicht. Das sind `kern/Bewegung`, `Gefahren`, `Koerper`, `Entscheiden`, `Leiten`, `Lager`, `Notfall`, `Linien`, `Wert`, `Welt`, `Karriere/Fern` und ihre Zahlen in `daten/`. Brauchst du dort etwas, kommt eine Zeile in `spiel/WM_ANFRAGEN.md`, und du baust mit einem Platzhalter weiter. Fällt dir dort eine Zahl auf, kommt sie in `spiel/EICHEN.md`.
- `kern/Seiten` und `spiel/oberflaeche` gehören bis zur Abgabe S4b, danach dem Thema Seiten. Auch dafür nur Anfragen.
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

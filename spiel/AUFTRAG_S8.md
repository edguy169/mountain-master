# Auftrag S8, Abenteuer ohne Klettern

Stand 24.12.2026, freigegeben ist S8.1. S8.2 (Seiten) folgt, wenn S6.4 und S8.1 abgenommen sind.

## S8.1 Abenteuer im Kern

Konzept v450, Abschnitt „Abenteuer ohne Klettern“ (P46, P331, P339, P344), dazu alles, worauf dort verwiesen wird. Ordner `spiel/kern/Abenteuer/`, Prüfungen in `spiel/kern.tests/Abenteuer/`, Zahlen in `daten/abenteuer.json` (neu, Startwerte als solche markiert).

- **Laden.** Karten `abenteuer_*` aus dem Kartenprojekt (`karte.json`, `gelaende.mma`, `route.json`). Es sind 20, `abenteuer_amazonas_fluss` ist gestrichen und wird nicht geladen, auch nicht aus `massivliste.json` und `routen.json`. Bei Grönland quer endet die Route am Ende von Austmannadalen bei km 480.
- **Tage.** Gespielt wird in Tagen. Tempo, Last, Energie, Erholung, Höhe, Wetter, Kälte, Hitze, Durst, Krankheiten und Verletzungen kommen aus den vorhandenen Regeln des Kerns, nichts davon doppelt bauen. Neu sind nur die Regeln aus P344: 8 Stunden am Tag, Pausentage, Packeis, Dschungel, Schlitten, Wasser und Brunnen, Kamele, bestellter Nachschub, Essen in Dörfern.
- **Gefahren** je Abschnitt aus `route.json` (Spalten, Wind, Kälte und so weiter), mit den vorhandenen Regeln verbinden, wo es sie gibt. Sturmtage sitzt man aus.
- **Entscheiden.** Weiter, Pause, umkehren, Hilfe rufen, Vorräte einteilen, jemanden zurücklassen, mit denselben Regeln wie am Berg (P170, Charakter, Gruppe). Auch andere Kletterer und Teams können ein Abenteuer machen, ohne Spieler.
- **Notfall** über die Schnittstelle von S4c, wo es dort Rettung gibt. Sonst hilft nur, wer dabei ist.
- **Wert.** Feste Werte aus P344 mal Rekorde (Erster, Schnellster, Winter, allein). Wer Erster ist, steht in `route.json` und muss vor dem Startjahr liegen, sonst ist der Platz frei. Fahrten mit Motor zählen nicht.
- **Szenen.** Ein ruhiger Tag ist ein Satz, eine Szene gibt es, wenn sich etwas ändert (P39). Ereignisse melden wie am Berg, vorhandene Sätze benutzen. Welche Sätze fehlen, als Liste in den Bericht.
- **Speichern und Laden** mitten in einem Abenteuer geht genau gleich weiter.

**Rechnen und vergleichen.** Je Abenteuer 200 Durchläufe mit zwei Teams (Können 5 und 8): Tage, wie viele ankommen, Tote. Zum Vergleich Südpol 45 bis 69 Tage, Nordpol 58, Grönland quer 25 bis 49, Taklamakan 59, Amazonas zu Fuß rund 860, Patagonien längs 53 bis 98 mit vielen Sturmtagen. Was nicht passt, in `spiel/EICHEN.md`, nicht an den Zahlen drehen.

**Fertig heißt:** Südpol, Taklamakan und Amazonas laufen als Text ganz durch, alle 20 lassen sich starten und beenden, Beispiele im Bericht `spiel/BERICHT_S8.md`. Regeln, die im Konzept fehlen, nicht erfinden, sondern als Frage mit Vorschlag vorlegen.

## Abnahme S8.1 (24.12.2026)

Angenommen, alle 18 Fragen gelten wie vorgeschlagen. Offen fürs Eichen: Es stirbt fast niemand und in Patagonien, Neuseeland und auf Grönland geht es zu schnell (U1 bis U8). Das wird erst nach S8.1b neu beurteilt, weil dort noch elf Gefahren fehlen.

## S8.1b Gefahren und Sätze der Abenteuer (freigegeben)

1. **Die elf Gefahren** nach Frage 1: Flüsse, Wildwasser, offenes Wasser, Drift, brechendes Eis, Lawinen, Steinschlag, steile Stellen, Eis am Weg, Tiere, Menschen. Kleine Chance je Abschnitt und Stufe, Folgen mit den vorhandenen Regeln vom Berg. Wer es kann, merkt es vorher und weicht aus (Orientierung, Risikoeinschätzung, Überleben). Fluss: Umweg von einem Tag oder hindurch und nass, mit der Gefahr mitgerissen zu werden. Drift: schiebt je Nacht ein paar Kilometer zurück oder vor. Tiere und Menschen als Szene, selten mit Folgen. Zahlen in `daten/abenteuer.json`, als Startwerte.
2. **Fragen 2, 3, 4, 13, 18:** Verletzten auf dem Schlitten mit zwei Helfern ziehen, Kamel trägt einen Verletzten, Kamele sterben ohne Wasser nach rund 10 Tagen, Sturm im Dschungel ist nur Regen, Rettung an den Polen ab den Jahren mit Flügen selten.
3. **Sätze.** Alle 24 fehlenden Ereignisse auf Englisch in `spiel/texte/`, im selben Ton wie `berg.en.json` (trocken, einfach, du-Form). Die mit „häufig“ mit mindestens 12 Fassungen, die anderen mit 4 bis 6. Dazu eigene Fassungen für Nebel, Hitze und Zelt in der Wüste und Sätze zu den elf Gefahren. Keine Gedankenstriche.
4. **Neu rechnen:** dieselbe Tabelle mit 200 Durchläufen, dazu Tote und Rettungen. Vergleich mit echten Unglücken nur als Hinweis in `EICHEN.md`, nicht an Zahlen drehen.
5. **Nebenbei:** Die Prüfung der Höhen erwartet in der Fränkischen Schweiz 2 m, die neue Karte hat 1 m. Nachziehen.

## Abnahme S8.1b (24.12.2026)

Angenommen, die Fragen 19 bis 28 gelten wie vorgeschlagen. Mit S8.2 kommen dazu: Einstellung für Flüsse (20), Hilfe aus dem Dorf (26), seltene Rettung auf Grönland ab 2010 (25), englische Ortsnamen (28). Rot seit den Textänderungen aus FIX-5c: `In_jeder_Gegend_passen_mindestens_zwei`, zu `berg.verschuettet` fehlt eine zweite Fassung für jemanden, der allein ist. Das ergänzt FIX-5c.

# S8.2, Abenteuer auf den Seiten (S4b, freigegeben am 25.12.2026, 15:10 Uhr)

S6 ist mit den Seiten fertig. Wie man eine neue Art Tour in die Auswahl hängt, steht am Ende der Nachträge in `spiel/BERICHT_S6.md`, was der Kern liefert, in `spiel/BERICHT_S8.md` („S8.2 (Seiten)“).

1. **Auswahl vor der Tour.** Neben Klettern und Expedition gibt es Abenteuer. Alle 21 stehen mit Karte, Länge und dem Jahr zur Wahl, ab dem man hinkommt (`AbenteuerAb`). Team, Packliste, ziehen oder tragen, Nachschub nach Jahr.
2. **Auf Tour.** Reliefkarte mit Route, eigener Position, Tagesziel und Orten, daneben Vorräte, Kraft und Wetter. Weiter um einen Tag oder bis etwas passiert, umkehren, Fragen beantworten.
3. **Szenen und Texte** wie am Berg, dieselben Bausteine und derselbe Stil der Seiten. Nichts Neues erfinden, wo es am Berg schon etwas gibt.
4. **Bericht** am Ende: Strecke, Tage, Erster und Rekorde, Verletzte, Tote, gerettet oder umgekehrt.
5. **Dazu aus S8.1b:** Einstellung für Flüsse (20), Rettung auf Grönland ab 2010 (25), Hilfe aus dem Dorf (26), englische Ortsnamen (28).
6. **Speichern und Laden** mittendrin, auch bei offener Frage.
7. **Probe.** Jedes der 21 Abenteuer einmal ganz über die Oberfläche, dazu 100 mit zufälligen Entscheidungen, jede zweite mit Laden mittendrin. Kein Abbruch, keine Sackgasse. Jede neue Seite an Bildschirmfotos in beiden Größen, Englisch und Deutsch.

Auf den Seiten steht nirgends, dass etwas geschätzt ist (`REGELN.md`). Keine kleinen Unterzeilen, die nur wiederholen, was schon dasteht. Tragtiere und Reittiere gibt es nicht, solange der Auftraggeber sie nicht entschieden hat, was S8.1 im Kern schon hat, bleibt.

Bericht `spiel/BERICHT_S8.md` ergänzen, mit Bildern in `spiel/fotos/`.

## Nachtrag zu S8.2 (25.12.2026, 16:15 Uhr)

1. **Rand der Reliefkarte.** Am Bild von Neuseeland endet das Gelände in einer Treppe aus Quadraten. Der Rand soll bei allen 21 Karten weich ins Papier auslaufen, keine Ecken und Stufen, auch in der Ansicht „Around you“. Meer läuft genauso weich aus. Die Karten selbst werden dafür nicht neu gebaut.
2. **Meinung zu den Möglichkeiten.** Bei der Frage am Fluss steht unter „Go through“ und „Go around it“ derselbe Satz „I feel fine about this“, obwohl darüber vor Gefahr gewarnt wird. Die Meinung muss zur Gefahr passen, so wie sie dieser Kletterer einschätzt, und die Möglichkeiten müssen sich unterscheiden, wenn eine gefährlicher ist. Dieselbe Rechnung und dieselben Sätze wie am Berg benutzen. Alle Gefahren der Abenteuer daraufhin durchsehen. Schätzt der Kletterer beides wirklich gleich ein, darf auch dasselbe dastehen.

# Bericht RED5, Prüfer 8 (Worte und Zahlen)

## Für den Auftraggeber in einfachen Worten

Stand: Zwischenbericht. Liste 1 (angezeigte Zahlen) ist fertig, die Listen 2 bis 5 folgen.

Die Umrechnung zwischen Meter und Fuß, Celsius und Fahrenheit stimmt bei den Zahlen, die das Spiel selbst ausrechnet. Deutsch und Englisch zeigen dieselben Werte. Gefunden habe ich:

1. Wer schwer krank ist (zum Beispiel Lungenentzündung), wird als „ausgeruht“ angezeigt.
2. Nach einer Expedition ohne Gipfel steht als höchster Punkt nur das höchste Lager, auch wenn jemand viel höher war.
3. Der Satz zur Umkehrzeit nennt die Uhrzeit von jetzt statt der abgemachten.
4. Im Abenteuer bleiben in der Einstellung Fuß viele Sätze bei Kilometern.
5. Im englischen Spiel sind viele Namen von Lagern und Hütten halb deutsch.
6. Bei der Zahl 1 steht die Mehrzahl („1 Stunden“).

**Eine Entscheidung für dich:** In der Einstellung Fuß bleiben Gewichte in Kilogramm. Im Konzept stehen dafür nur Fuß und Fahrenheit. Mein Vorschlag: so lassen und ins Konzept schreiben „Gewichte immer in Kilogramm“.

## So stellt man nach

`export MM_KARTEN=<Karten>`, dann `dotnet build -c Release spiel/red5/g/lauf -o /tmp/lauf`. Im Folgenden heißt `lauf` `dotnet /tmp/lauf/lauf.dll`. Aufruf: `lauf <Ordner des Spiels> <Sprache> <Einheiten> <Saat> <Klicks> <tour|expedition|abenteuer|alles> <Ausgabe>`. Der Lauf drückt zufällig Knöpfe und ist bei gleicher Saat gleich.

## Funde nach Schwere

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

## Verdacht (nicht nachgestellt)

- **V1 (Art 26):** Der blasse Punkt „zuletzt gesehen um …“ am Berg kann nie erscheinen. Die einzige Stelle, die andere Leute anlegt (`SpielwerteTour.cs` 167), gibt nie einen Zeitpunkt mit. Nur gelesen.
- **V2 (Art 9):** Das Schild am selbst gebauten Lager („Camp 7“, `Bergansicht.cs` 251) zeigt eine laufende Nummer der ganzen Gegend, nicht die Nummer deines Lagers. In den Probespielen nicht erreicht.
- **V3:** Die Knöpfe im Notfall (`Szenenfolge.cs` 256) kamen nie vor.
- **V4 (Art 9):** „a thousand feet“ (King Swing, deutsch „dreihundert Metern“) und „about three metres“ (Robbe) stehen fest im Text und rechnen nicht um. Kamen in keinem Probespiel.
- **V5:** 55 Texte mit Zahl kamen in keinem Probespiel vor (in `liste1_teil_b.tsv` markiert). Sie werden in Liste 2 und 3 weiter verfolgt.
- **V6 (Art 10):** Die Vorratstage am Berg zählen den, der am meisten hat (`SpielwerteTour.cs` 112), die Expeditionsseite den Schnitt. In 6 Probespielen kein Unterschied gesehen.
- **V7:** „Everything is packed. You could leave around 12 am.“ erscheint sehr oft, die Touren beginnen dann wirklich um Mitternacht. Kein Anzeigefehler, Ursache offen.

## Liste 1: Anzeigen

- **Teil A, Stellen im Programm, die eine Zahl zeigen:** geprüft 250 von 250 (`red5/g/liste1_teil_a.tsv`). 216 stimmt, 11 Fund, 4 Verdacht, 19 ohne angezeigte Zahl (innerer Schlüssel, toter Code, Fehltreffer). 242 liefen in Probespielen.
- **Teil B, Texte mit Zahl oder Einheit:** 244 von 244 eingeordnet (`red5/g/liste1_teil_b.tsv`). 159 stimmt, 28 Fund, 57 Verdacht.
- **Umrechnung:** je 6 Spiele in allen vier Einstellungen (Saat 1 bis 6, 1500 Klicks), `red5/g/vergleich.py`. 31.591 Werte in Metern, 9.928 Temperaturen, 10.908 Entfernungen gegen eigene Rechnung, 8.994 Gewichte unverändert. 149.808 Textpaare Deutsch gegen Englisch mit gleichen Zahlen, Abweichung nur bei Zahlen in Namen.
- **Was „stimmt“ heißt:** die Stelle lief, die Zeile ist gelesen (die Zahl ist das, was danebensteht), die Umrechnung ist im Vergleich geprüft. Dauer im Schlussbericht der Expedition gegen den Kalender: 18 von 18 gleich.
- **Kein Anzeigefehler, nur nebenbei:** In `Formate.Grad` fehlt bei Fahrenheit die Zahl 32. Niemand ruft die Stelle auf.

## Nebenbei

Beim Einrichten habe ich in der Verlaufsliste des Zweigs die Überschriften anderer Prüfer gesehen. Ihre Berichte habe ich nicht gelesen.

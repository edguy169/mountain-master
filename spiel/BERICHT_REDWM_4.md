# RED World Mode, Prüfer 4 (Gleichheit)

## Für den Auftraggeber, in einfachen Worten

Ich habe geprüft, ob für deine Figur dasselbe gilt wie für alle anderen. An mehreren Stellen gilt es nicht. Am Spiel habe ich nichts geändert.

**Schwer**

1. Wer Schulden hat, soll sparsam leben. Deine Figur isst trotzdem normal und kommt aus den Schulden nicht heraus. Nach drei Jahren steht sie bei minus 157 M, dieselbe Figur als anderer Kletterer bei plus 3.119 M.

**Mittel**

2. Die Bank leiht deiner Figur am Anfang viel weniger als anderen.
3. Mit Kredit und Schulden bekommt nur deine Figur noch einen neuen Kredit.
4. Fragst du dich, ob du ohne Genehmigung gehen sollst, zeigt das Spiel eine zu kleine Gefahr an (3 statt 13 von 100).
5. Stirbt auf einer fernen Tour jemand in der Lawine, hat das unter den Leuten keine Folgen.
6. Freunde nehmen einander auf kleine Touren mit. Deine Figur nehmen sie nie mit, und sie wird auch nicht gefragt.
7. Ist ein Platz am Berg vergeben, bekommst du vier Auswege. Andere werden nur um ein Jahr verschoben, und manchmal platzt ihre Expedition dadurch.

**In Ordnung, soweit geprüft**
Eine gespeicherte und neu geladene Welt läuft genauso weiter. Ob jemand früher oder später gerechnet wird, brachte bei den gewöhnlichen Leuten keinen Vorteil.

**Deine Entscheidungen**

1. Soll die Bank für alle gleich rechnen? Mein Vorschlag ist ja, und wer noch kein Jahr im Spiel ist, zählt mit seinem heutigen Lohn.
2. Soll beim neuen Kredit trotz Schulden eine Regel für alle gelten? Mein Vorschlag ist, dass nur eine offene Rate sperrt, so wie es im Konzept steht.

**Was ich nicht prüfen konnte**
Die Seiten des World Mode gibt es noch nicht. Viele Stellen, an denen das Programm nach deiner Figur fragt, habe ich nur gelesen.

---

Bauen: `cd spiel/redwm/b && ./bauen.sh`, ausführen aus dem Wurzelordner mit `MM_KARTEN` auf die Karten: `dotnet <Ziel>/bin/Wm.dll <Probe> ...`.

## Funde nach Schwere

Schwere A: 4.1. Schwere B: 4.3 bis 4.8. Schwere C: keiner. 4.2 ist ein Verdacht.

### 4.1 (A) Wer Schulden hat, isst trotzdem „normal“ und kommt nicht heraus (nur die eigene Figur)
- Art 1 und 9. Konzept § „Wenn das Geld ausgeht“: Solange man Schulden offen hat, lebt man sparsam.
- Nachstellen: Saat 1, 150 Leute, Figur GERMAN, 20, Student (Lohn 300). `WM_LAND=GERMAN dotnet Wm.dll geld 150 1 3 Spieler` und `... Anderer`.
- Erwartet: sparsam (100 M Essen), Konto erholt sich. Das Spiel zeigt auch „Sparsam, 100 M, +140 im Monat“.
- Bekommen: jeden Monat Lohn +300, Wohnen -60, Essen -280 (normal). Nach drei Jahren Konto -157, dieselbe Figur als anderer Kletterer +3119.
- Ursache: `Karriere/Geld/GeldHaushalt.cs` SpielerKosten bucht Einnahmen vor dem Essen. Jede Buchung ruft `Schulden` (GeldKonto.cs), der Lohn löscht `SchuldenSeit`, danach fragt `WieErLebt` und findet keine Schulden.
- Wo noch: alles, was `SchuldenSeit` liest. Die 12 Monate bis zur kleineren Wohnung beginnen jeden Monat neu (jeden Monat eine neue Vormerkung `geld/schulden`). Partnerlohn, Fixum und Raten laufen in derselben Reihenfolge vor dem Essen.
- Vorschlag: Lebensart einmal vor allen Buchungen des Monats bestimmen.

### 4.2 (Verdacht, B) Ohne Seiten plant die eigene Figur wie alle, beim Geld aber nicht
- Art 1. `PlanungSpieler.cs` und `Planungsthema.cs` behandeln den Spieler ohne Seiten wie jeden anderen. `Geldthema.IstSpieler` fragt nicht nach den Seiten. Darum gibt es für die eigene Figur weder den Wechsel auf sparsam noch das Flicken nach fernen Touren (`GeldAusruestung.cs:237`), und sie kann beides auch nicht selbst wählen, solange die Seiten fehlen.
- Nur gelesen, nicht nachgestellt.
- Wo noch: Versicherung, Ausrüstung und Kredit vor einer Fahrt (`GeldFahrt.cs:218` bis `:229`) macht das Programm nur für andere von selbst.
- Vorschlag: ohne Seiten auch beim Geld wie jeden anderen behandeln.

### 4.3 (B) Die Bank leiht der eigenen Figur am Anfang viel weniger als derselben Figur ohne Spieler
- Art 1. Konzept „Was als Monatslohn zählt“: alle Einnahmen der letzten 12 Monate, geteilt durch 12.
- Nachstellen: `WM_LAND=GERMAN dotnet Wm.dll kredit 150 1`.
- Erwartet: gleicher Rahmen. Bekommen (5 Jahre, Student mit gleichem Lohn): Februar 1963 294 M gegen 3.529 M, Juli 1963 1.524 gegen 3.529, Februar 1964 3.289 gegen 3.529.
- Ursache: `Karriere/Geld/GeldKredit.cs` Banklohn. Spieler: Summe der Buchungen der letzten 12 Monate. Andere: heutiger Lohn, sofort voll.
- Wo noch: derselbe Lohn trägt den Wohnungskauf (`BesterKredit`) und `TrautSichKredit`. Auch nach einem Wechsel des Berufs zu erwarten (noch nicht nachgestellt).
- Vorschlag (Entscheidung nötig): für beide gleich rechnen, und wer noch keine 12 Monate im Spiel ist, bekommt den heutigen Lohn als Vorgeschichte.

### 4.4 (B) Mit Kredit und Schulden bekommt nur die eigene Figur einen neuen Kredit
- Art 1. Nachstellen: derselbe Befehl, letzte Zeile je Figur (100 M Kredit, dann eine teure Rettungsrechnung).
- Bekommen: Spieler bei Konto −60.097 weiter bis 3.148 M auf 5 Jahre, der andere bei −58.981 nichts.
- Ursache: `GeldKredit.cs` Kreditrahmen sperrt nur, wenn `!IstSpieler(wer)`.
- Wo noch: im Konzept steht nur die Sperre bei offener Rate, die gilt für beide.
- Vorschlag (Entscheidung nötig): eine Regel für beide. Ich würde die Sperre für beide streichen, weil sie im Konzept nicht steht.

### 4.5 (B) Die gezeigte Gefahr, ohne Genehmigung erwischt zu werden, ist zu klein
- Art 9. Nachstellen: `dotnet Wm.dll erwischt 150 1` (zwei Expeditionen am Denali, Juni 1965, dieselbe Fahrt 2.000 mal gewürfelt).
- Erwartet: gewürfelt wie angezeigt. Bekommen: abgelegen angezeigt 3 %, gewürfelt 13,2 %. Bekannter Berg angezeigt 20 %, gewürfelt 31,4 %.
- Ursache: `Karriere/Expeditionen/Genehmigungen.cs` (`Ohne`) rechnet mit 0 anderen Expeditionen, `Heimlich.cs` (`FliegtAuf`) zählt je weitere Expedition am Berg 10 Punkte dazu.
- Wo noch: dieselbe Frage heißt beim Aufbruch ohne Genehmigung überall so. Ob die eigene Figur ohne Seiten (`MachtHeimlich`) mit derselben Zahl abwägt, ist nicht geprüft.
- Vorschlag: die anderen, die zur selben Zeit dort angemeldet sind, mitrechnen, oder „mindestens … %“ sagen.

### 4.6 (B) Lawinen auf den Touren der anderen haben keine Folgen unter den Leuten
- Art 1. `Karriere/Beziehungen/Lawine.cs` sagt in Zeile 6: „Für den Spieler und alle anderen gleich“ (P94, P239, P248). Gemeint sind Schuld, Vorwürfe, Gerede, Selbstvorwürfe, Ruf „rücksichtslos“.
- Nachstellen: `WM_LAND=GERMAN dotnet Wm.dll lawine 250 2 1980` und `... lawine 250 3 1980` (dazu `lawine 200 1 1967`).
- Erwartet: Wo eine Lawine jemanden erfasst, kommt die Meldung `LawineAmBerg`. Bekommen: rund 15.000 ferne Touren, 4 Tote durch Lawinen, 0 Meldungen, 0 Fahrten mit eingetragener Lawine. In allen Zählläufen wurde `GingVor` und `NurPech` kein einziges Mal erreicht.
- Ursache, zwei Stellen: `Karriere/Fern/Fernthema.cs` (`KommHeim`) gibt `a.Lawinen` nicht weiter, gemeldet wird nur aus `Zeit/ZeitthemaBerg.cs` (Karte des Spielers und Teams bei ihm). Die gewöhnliche Fernrechnung (`FernblickKlettern.cs`) kennt die Lawine nur als Gefahr und legt gar keinen Eintrag an. Das zweite ist gelesen, nicht einzeln gemessen.
- Dazu Art 2: Bis Stand 7dfdb03 legte `Lawine.Angenommen` nach jedem Lawinentod selbst eine Meldung an, auch fern. Dieser Ersatz wurde entfernt, weil „der Berg es jetzt meldet“. Das stimmt nur für die Karte. Seitdem hat auch ein ferner Lawinentod keine Folgen.
- Wo noch: `WM_ANFRAGEN.md` Nr. 80 steht auf erledigt („von der Karte und aus der Ferne“). Seile und Lager, die eine Lawine fern holt, fehlen laut Nr. 24 ebenfalls, das ist dort bekannt.
- Vorschlag: In `KommHeim` melden wie in `ZeitthemaBerg.Folgen` und in der Fernrechnung bei jedem Treffer einen Eintrag anlegen.

### 4.7 (B, Art 1) Beim Mitbringen auf kleine Touren wird die eigene Figur immer übergangen

- **Was der Spieler erlebt:** Ein Mitkletterer fragt den Leiter, ob ein Freund noch mitdarf. Ist dieser Freund die eigene Figur, passiert nichts. Er wird weder mitgenommen noch gefragt.
- **Nachstellen:** `Wm.dll mitbringen 150 <Saat>`, Saaten 2, 4, 6, 7, 8. Zwei andere planen eine Tour im Sommer 1963, der Mitkletterer hat als einzigen engen Freund die Figur. Dieselbe Welt einmal mit der Figur als Spieler, einmal als anderer.
- **Erwartet:** Konzept „Freunde von Freunden“: Wer die Tour plant, entscheidet. Ist die Figur gemeint, wird sie gefragt, ob sie mitwill.
- **Bekommen:** Als anderer 43 von 43 Mal mitgenommen. Als Spieler 0 von 43, keine Frage. (Saaten 1, 3, 5: die Figur hätte in beiden Fällen keine Zeit, dort ohne Aussage.)
- **Ursache:** `Beziehungen/Kennen.cs`, `BringtJemandMit`: `if (f.Leute.Contains(freund) || IstSpieler(freund) || ...) continue;`
- **Wo noch:** Dieselbe Zeile überspringt auch die Figur als Mitkletterer (`IstSpieler(w)`). Das ist richtig, denn die Figur soll selbst entscheiden, aber eine Frage „willst du jemanden mitbringen“ gibt es dafür nicht (nur gelesen, nicht nachgestellt).
- **Vorschlag:** Die eigene Figur nicht überspringen, sondern ihr die Einladung als Frage stellen.

### 4.8 (B, Art 1) Ist der Platz vergeben, bekommt die Figur vier Auswege, alle anderen nur „ein Jahr später“

- **Was der Spieler erlebt:** Will seine Expedition an einen vergebenen Platz, darf er den nächsten freien Termin nehmen, beim anderen Leiter anfragen, ohne Genehmigung gehen oder absagen. Ein anderer Leiter wird nur um ein Jahr verschoben, auch wenn im selben Herbst frei wäre. Fällt das neue Jahr in eine Sperre, platzt seine Expedition ganz.
- **Nachstellen:** `Wm.dll leer 150 <Saat> <Jahr>`. Eine Expedition holt sich Everest Süd im April, dann will eine zweite dasselbe, einmal mit der Figur als Leiter, einmal mit einem anderen.
- **Erwartet:** Konzept P288: Wer leer ausgeht, nimmt den nächsten freien Termin, fragt beim anderen an, sucht sich ein anderes Ziel oder geht heimlich. Ohne Unterschied.
- **Bekommen:**

| Lauf | Figur als Leiter | Anderer als Leiter |
|---|---|---|
| April 1964, Saaten 1, 2, 3 | Frage mit vier Wegen, freier Termin September 1964 | 3 von 3 auf April 1965 geschoben (Nepal ab 1965 gesperrt), Expedition geplatzt |
| April 1971, Saat 3 (Saaten 1 und 2: die Probe bekam keine freien Leute) | Frage mit vier Wegen, freier Termin September 1971 | auf April 1972 geschoben |

- **Ursache:** `Expeditionen/Genehmigungen.cs`, Zeile 21 und `Abgelehnt`: für andere nur `VerschiebeUmEinJahr`, sonst `SageAb`. `FrageLeer` gibt es nur für die Figur.
- **Wo noch:** „Mit eigenem Team unter fremder Genehmigung“ kommt in allen Zählläufen nie vor, weil nur die Figur fragen kann. Fahrten anderer mit Herkunft `planung` haben in Zeile 21 gar keine Antwort auf eine Ablehnung (gelesen, nicht nachgestellt).
- **Dazu Art 2:** Stand 201d53b hat genau das repariert („nächster Termin nur, wenn der Antrag dann geht“), aber nur für `NaechsterFreier`, also nur für die Figur. `PlanungSaison.Verschiebe` (ein Jahr später, für andere und für die Figur bei `fehlt_jahr`) prüft die Genehmigung im neuen Jahr nicht.
- **Vorschlag:** Andere wählen aus denselben vier Wegen. „Ein Jahr später“ nur, wenn der Antrag dann geht.

## Messung: dieselbe Figur, dieselbe Saat, zehn Jahre
150 Leute, je Saat einmal als Spieler und einmal als anderer (`Wm.dll viele 150 1 4 10` und `150 5 8 10`).
Touren je gelebtem Monat: Spieler im Mittel 0,43, als anderer 0,54. Bei 6 von 8 Figuren hat der andere mehr. Acht Figuren sind wenig, nach dem ersten Unterschied laufen die Würfel auseinander.

## Verdacht (nur gelesen, nicht nachgestellt)
- **V4 (C, Art 9)** „Ohne gehen“ nennt die ganze Geldstrafe. Bezahlt wird nur der Anteil je Kopf (`Expeditionen/Heimlich.cs`, `Bestraft`). Die Anzeige wäre dann zu hoch.
- Dazu 4.2.

## Arten
| Art | Gefunden | Versucht und Zahl der Fälle |
|---|---|---|
| 1 Sonderweg Spieler | 6 Funde (4.1, 4.3, 4.4, 4.6, 4.7, 4.8), 1 Verdacht (4.2) | 642 Stellen sortiert (`redwm/b/spielerabfragen.tsv`): 104 sagen oder fragen nur, 32 prüfen nur, ob die Figur lebt, 180 schließen aus oder rechnen anders (gelesen, Verdächtiges nachgestellt), 326 sind Zweige für die Figur (nicht einzeln nachgestellt). Proben: `geld`, `kredit`, `viele` (8 Figuren, 10 Jahre), `lawine` (rund 15.000 ferne Touren), `mitbringen` (43 Lagen), `leer` (4 Lagen). Für Arbeit, Altern, Sterben und Ansehen ohne Fund nur gelesen, darum nicht „in Ordnung“ |
| 2 nur an einer Stelle behoben | 2 Treffer (in 4.6 und 4.8) | Letzte Korrekturen angesehen. Bohrhaken nach dem Laden (1699dea): `laden 150 1 1966 3`, `2 1972 2`, `3 1969 2`, ganzer Spielstand gleich. Partnername ohne Partner (7dfdb03) und Namen mit Strich (a4f15cf, c2aab28): übrige Stellen nur gelesen |
| 9 angezeigt gegen gerechnet | 2 Funde (4.1, 4.5), 1 Verdacht (V4) | `erwischt 150 1`, je 2.000 Würfe. Prozent beim späteren Erzählen: Anzeige und Wurf nutzen dieselbe Rechnung (gelesen). Kreditraten und Dauerangaben nicht gegen den Verlauf gemessen |
| 17 Reihenfolge | 0 Funde | `drittel 420 <Saat> 1967` mit `AB_NUMMER=190`, Saaten 1, 7, 23, je rund 50 Paare: Touren früher gegen später 15,1 zu 20,0, 16,9 zu 17,0, 18,3 zu 17,6, keine feste Richtung. Genehmigung im selben Monat: erst Staat und Verein, dann Ansehen, wie im Konzept (gelesen). Ereignisse ferner Touren werden an ihrem Tag verbucht (gelesen) |

## Was nicht geprüft werden konnte
- Die Seiten des World Mode und das Spielen der eigenen Expedition auf der Karte (noch nicht gebaut).
- Die 326 Zweige für die Figur einzeln.
- Ob die Welt richtig geeicht ist. Das ist noch offen und kein Fund.

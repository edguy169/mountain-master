# Bericht RED3-C, Code (World Mode Schritt 1)

Stand 25.12.2026. Auftrag `spiel/AUFTRAG_RED.md`, Runde 3, Teil RED3-C. Geprüft wurde `6753f0c3` in einer eigenen Kopie. Geändert wurde nichts. Den Bericht RED3-K habe ich nicht gelesen.

## Kurz gesagt

**2 Funde der Schwere A, 6 der Schwere B, 3 der Schwere C.** Dazu 10 von 37 verdrehten Stellen, die keine Prüfung merkt.

Das Gerüst hält gut: 10 Welten bis 2020 mit 200 Leuten und eine mit 843 Leuten liefen ohne Absturz, ohne langsamer zu werden und ohne dass die Vormerkliste wächst. Die 134 Prüfungen in `kern.tests/Karriere` sind ohne Änderung alle grün.

| Nr. | Schwere | Fund |
|---|---|---|
| A1 | A | Nach dem Laden, und schon durch bloßes Nachfragen, kann die Welt anders weiterlaufen |
| A2 | A | Wer am Rückkehrtag gleich wieder los soll, fliegt aus der neuen Fahrt (rund ein Ausfall je 100 Fahrten) |
| B1 | B | Selbst genommener Urlaub und eine Fahrt, die sich überschneiden, werden doppelt abgezogen |
| B2 | B | Krankheitstage während einer abgesagten Fahrt werden nie vom Lohn abgezogen |
| B3 | B | Der selbst gewählte Beruf springt später von allein auf den alten zurück |
| B4 | B | Eine Fahrt im nächsten Jahr nimmt den Förderbeitrag aus diesem Jahr |
| B5 | B | Eistraining zuhause ist auf der Südhalbkugel nicht um sechs Monate verschoben |
| B6 | B | Klettergarten im Wochenplan zählt wie Training zuhause, über Fels 6 lernt man dort nichts |
| C1 | C | Bei einer Trennung verschwindet die Hälfte der Kreditschuld |
| C2 | C | Zu spät zurück: Studenten zahlen auch für Studientage, und immer durch 11 geteilt |
| C3 | C | Alter eigener Kinder ist rund um Schaltjahre einen Tag falsch |

## Schwere A

### A1. Die ferne Rechnung behält ein veraltetes Blatt

**Stellen:** `kern/Karriere/Fern/Ferngegend.cs:15` (`_blatt ??=`), `:30` (`Eigener`), `Fernthema.cs:131` (`TrageEin` legt das Blatt nicht weg), `:85` (`Raeume` legt Gegenden je nach Speicherdruck weg).

Das aufgeschlagene Blatt merkt sich, welche Routen beim Aufschlagen schon begangen waren. Klettert danach jemand eine Linie zum ersten Mal, bleibt sie in diesem Blatt unbekannt. Expeditionen rechnen über `Eigener` mit diesem alten Blatt, solange es offen bleibt. Nach dem Laden wird das Blatt neu gebaut, und dort ist die Route bekannt.

**Was folgt:**

1. Speichern und Laden ändert den Verlauf. Saat 1, 300 Leute, alle Themen echt, gespeichert am 2.7.1964: Am 15.7.1964 endet die Expedition 327 am Baba Tangi (Route `..._47`, erstmals begangen am 21.8.1963) ohne Laden nach 2 Versuchen am Tag 717181, mit Laden nach 1 Versuch am Tag 717182. Lernpunkte, Sympathie, Seile und Lager sind verschieden. Werden vorher alle Gegenden mit `Schliesse()` weggelegt, ist der Stand bis Oktober 1964 gleich.
2. Nachfragen ändert den Verlauf. Saat 3, 300 Leute, zwei gleiche Welten, in einer alle paar Wochen 500 Runden aller Fragen: Am 22.8.1967 ist eine Rückkehr verschieden (Tag 16431 gegen 16424). Die Fragen selbst ändern den Stand nicht. Werden vor jedem Tag alle Gegenden weggelegt, bleiben beide Welten bis 1972 gleich. Es liegt also am selben offenen Blatt: Schon `K.Fern.Routen` schlägt es auf oder legt andere weg.
3. Die Route gilt für diese Expeditionen nicht "ab dem nächsten Jahr" als bekannt (P168). In Saat 1 steht bei der 1963 begangenen Route im offenen Blatt 1964 noch kein Jahr.

**Sollte sein:** Mit und ohne Laden, mit und ohne Nachfragen derselbe Stand.

Bei über 470 weiteren Malen Speichern und Laden (21 Welten, mit und ohne Spieler, bis 1968 bis 1975) kam keine Abweichung. Die vorhandenen Prüfungen "nach dem Laden gleich" und "Fragen ändert nichts" finden es nicht.

### A2. Am Rückkehrtag gleich wieder los geht nicht

**Stellen:** `kern/Karriere/Geruest/Fahrten.cs:86-88` (`Frei`: "Am Tag der Rückkehr darf sie schon wieder los"), `:194` (`Weiter`: `Laufende(w)` führt zu `NochUnterwegs`), `:226` (`VomBerg` legt die Vormerkung für die Heimkehr neu an).

Die neue Fahrt wurde meist geplant, bevor die alte vom Berg zurück war. Ihre Vormerkung hat deshalb die kleinere Nummer und kommt am selben Morgen zuerst dran. Die alte läuft dann noch, und die Leute fliegen aus der neuen.

**Eingabe:** 200 Leute, Saat 1, zwei Fahrten für dieselben zwei Leute, die zweite mit Abreise am Rückkehrtag der ersten (1, 2 oder 3 Bergtage).
**Kam heraus:** `NichtDabei` beide `NochUnterwegs`, `FahrtGeplatzt NiemandDa`, am selben Morgen danach "erste Fahrt vorbei".
**Sollte sein:** Die zweite Fahrt beginnt.

**Wie oft von allein:** je Welt mit 200 Leuten bis 2020 rund 90 bis 115 Ausfälle einzelner Leute bei rund 12.500 Fahrten, mit 843 Leuten 585 bei 62.800. Der Code macht für die eigene Figur keinen Unterschied.

## Schwere B

### B1. Urlaub doppelt

`kern/Karriere/Geld/GeldUrlaub.cs:184-194` (`FreiFuer`). Nur wenn der eigene Urlaub die Fahrt ganz umschließt, gehört er zur Fahrt. Bei teilweiser Überschneidung gibt es einen zweiten Eintrag, und die gemeinsamen Tage zählen zweimal.

**Eingabe:** Hilfsarbeiter, 600 M, 11 Urlaubstage. `NimmFrei` 4.3. bis 15.3.1963, dann Fahrt ab 11.3. für 10 Tage (zurück 21.3.).
**Kam heraus:** Lohn für März 406 M (ausgezahlt am 1.4.), ohne den eigenen Urlaub 600 M.
**Sollte sein:** 13 verschiedene Arbeitstage, 11 bezahlt, also rund 545 M.

### B2. Krankheitstage verschwinden

`GeldUrlaub.cs:247-258` (`LiegtKrank` überspringt Tage in `g.Frei`), danach gibt `NichtMehrFrei` (`:196`) die Freizeit zurück, ohne die Krankheitstage nachzuholen.

**Eingabe:** Hilfsarbeiter, verletzt 3.1. bis 30.4.1963.
**Kam heraus:** ohne Fahrt 2.295 M Lohn abgezogen. War vorher eine Fahrt 11.3. bis 21.3. geplant (er fällt dann als verletzt aus), sind es nur 2.074 M.
**Sollte sein:** beide Male 2.295 M.

### B3. Beruf springt zurück

`kern/Karriere/Geld/GeldBeruf.cs:177` (`WechsleBeruf` lässt `Wartet` stehen), `:9` (`geld/stelle` setzt dann den wartenden Beruf). Nur `Kuendige` und der Wechsel der anderen (`Folge`) leeren `Wartet`.

**Eingabe:** Spieler ist Lehrer, zieht 1968 von Österreich in die USA (wird Hilfsarbeiter, bis der Abschluss gilt), wählt selbst "Bau".
**Kam heraus:** Am 1.5.1969 wechselt er von allein von Bau zu Lehrer.
**Sollte sein:** Er bleibt beim gewählten Beruf.

Derselbe Weg gilt nach einer Kündigung wegen Fehltagen (`:227`): Wer sich sofort selbst etwas anderes sucht, ist einen Monat später wieder in der alten Stelle. Diesen zweiten Fall habe ich nur am Code gesehen.

### B4. Förderbeitrag vom falschen Jahr

`kern/Karriere/Geld/GeldGeber.cs:361-375` (`FuelleVertraege` nimmt `v.Rest` von heute, auch wenn die Abreise im nächsten Jahr liegt). `KannBezahlen` rechnet dagegen für nächstes Jahr mit dem vollen neuen Beitrag.

**Eingabe:** Saat 1, 300 Leute, Ernst Fässler, Beitrag 2.500 M. Vertrag mit Wilhelmine Tannhof. Am 15.11.1964 Rest 2.500, Fahrt mit Abreise 10.1.1965 geplant.
**Kam heraus:** am 20.12.1964 Rest 0, am 5.1.1965 wieder 2.500. Die Januarfahrt läuft mit dem Geld von 1964, und 1965 gibt es noch einmal den vollen Betrag.
**Sollte sein:** Konzept, Regeln für den Expeditionstopf: "Ein Jahresbudget gilt bis Jahresende". Die Fahrt 1965 nimmt das Geld von 1965.

### B5. Eistraining auf der Südhalbkugel

`kern/Karriere/Leute/LeuteLernen.cs:73` (`R.Daheim(f, K.Heute.Month)` ohne Halbkugel). Konzept, Absatz "Der alte Berufsplan bleibt" (P14): Auf der Südhalbkugel sind auch die Ferien, die Führungen "und das Eistraining zuhause" um sechs Monate verschoben.

**Eingabe:** Mann in Neuseeland, 20 Trainingstage Eis.
**Kam heraus:** im Juli (dort Winter) 3,433 zu 3,433, im Januar (dort Sommer) 3,532 zu 3,820.
**Sollte sein:** umgekehrt.

### B6. Klettergarten ist Training zuhause

`kern/Karriere/Anschluss/Platzhalter/ZeitPlatzhalter.cs:10` meldet "klettergarten" als `Trainiert(Fels)` an, das echte Thema Zeit erbt das. `Trainiert` deckelt mit den Werten für zuhause (`LeuteLernen.cs:73-76`, Fels höchstens 6).

**Folge:** Wer Fels 6 hat, lernt an jedem Samstag im Klettergarten nichts. P56 sagt: Über 6 muss man "in den Klettergarten", und das sind kleine Touren, bei denen man stürzen kann. Nur am Code belegt.

## Schwere C

**C1.** `GeldHaushalt.cs:263`: Bei `Getrennt` wird nur der Kredit von `wer` halbiert, der Partner bekommt die andere Hälfte nicht. Gemeldet mit `Getrennt(x, y)` nach einem Kredit von 1.000 M: Kreditschuld beider zusammen danach 500 M, Konten unverändert. Sollte 1.000 bleiben (P202). Noch meldet kein Thema eine Trennung, der Fehler wird mit dem Thema Beziehungen sichtbar.

**C2.** `GeldUrlaub.cs:225-235` (`Verspaetet`): zählt bei Studenten jeden Diensttag, also auch Studientage, und teilt den Lohn des Nebenjobs immer durch 11. `LiegtKrank` (`:256-257`) zählt richtig nur Nebentage und teilt durch `Nebenjob`. Nur am Code belegt.

**C3.** `LeuteKinder.cs:44`: vergleicht den Tag im Jahr. Geboren am 1.3.1964 (Tag 61), am 1.3.1971 (Tag 60) gilt das Kind als 6 statt 7. Nur am Code gesehen.

## Vermutungen (nicht ausgelöst, keine Funde)

1. Geld aus einem Fördervertrag, das schon bezahlt war, kommt bei Absage nicht in den Vertrag zurück. `GeldFahrt.cs:205` gibt nur das eigene Geld zurück.
2. Fällt der Leiter vor der Abreise aus, werden die Reisetage nicht für den Wohnort des neuen Leiters neu gerechnet (`Fahrten.Heraus`).

## Prüfungen, die nichts merken

37 Stellen verdreht, je Stelle zuerst die passenden Prüfungen, dann alle anderen aus `kern.tests/Karriere` (ohne die 50-Jahre-Prüfung, die 5 Minuten braucht). **10 blieben unbemerkt:**

| Verdreht | Datei |
|---|---|
| Verletzte fahren trotzdem los | `Geruest/Fahrten.cs`, `Weiter` |
| Vertragsgeld aus dem Topf wird unterwegs nie benutzt | `Geld/GeldKonto.cs`, `Zahle` |
| Eingeladene zahlen mit | `Geld/GeldFahrt.cs`, `Teile` |
| Krank kostet keinen Lohn | `Geld/GeldUrlaub.cs`, `LiegtKrank` |
| Niemand stirbt im Alter | `Leute/LeuteGesundheit.cs`, `Altere` |
| China nimmt beim Nachwuchs immer auf | `Leute/LeuteNachwuchs.cs` |
| Raub nimmt kein Geld | `Zeit/ZeitthemaGefahr.cs` |
| Kein Schutzgeld | `Zeit/ZeitthemaGefahr.cs` |
| Speichern vergisst, was die Welt von einer fernen Fahrt schon weiß | `Fern/Fernfahrt.cs`, `Bekannt` |
| Speichern vergisst das Buchungsbuch des Spielers | `Geld/GeldKonto.cs` |

Zwei weitere wurden nur von Prüfungen bemerkt, die eigentlich etwas anderes prüfen: ferne Verletzungen ohne Ausfall, Bergführer sterben nie beim Führen.

## Was gehalten hat

- **Ganze Welten:** kein Abbruch, niemand doppelt, keine negativen Alter, keine zwei laufenden Fahrten, keine Kasse ohne Fahrt. 843 Leute 1963 bis 2020 in 281 Sekunden, je Jahr gleich schnell. Spielstand 2,5 MB.
- **Fahrten nur mit Toten** laufen zu Ende (36 in der großen Welt). Das ist so gebaut ("Wer unterwegs stirbt, bleibt stehen"). Niemand stand auf einem Gipfel, der vorher gestorben war.
- **Überschneidungen** von Fahrten gibt es selten, wenn jemand später heimkommt als geplant. Er fällt dann aus der nächsten.
- **Konto des Spielers:** 9 Welten bis 1975 mit zufälligen Fahrten, Absagen, Berufswechseln, Krediten und Käufen. Kontostand und Buchungen passten an jedem Schritt.
- **Speichern und Laden** (außer A1): eigene Figur am Berg am Eiger, in Yosemite und am Everest, offene Einladungen, Entführung, Tod der eigenen Figur auf Reise und am Berg, ganze Kindheit (141 gültige Durchläufe, 139 bis 1963, 2 gestorben).
- **Sonderfälle:** ein Land ganz ausgestorben (Norwegen, China, Russland, Deutschland), neue Organisatoren in China 1968, Geburtstag am 29. Februar (am Code).

## Nicht geprüft

- Regeln am Berg, Seiten, die fünf Themen mit Platzhaltern.
- Speichern mitten in der Kindheit über den Spielstand, das ist noch nicht angeschlossen (`WM_ANFRAGEN.md` 28). Geprüft habe ich nur `Kindheit.Speichern` und `Laden`.
- Geld anderer Leute Buchung für Buchung, sie führen kein Buch. Hier nur die einzelnen Fälle oben.
- Kinder und Trennung im laufenden Spiel, das kommt erst mit Thema 3.
- Nicht gezielt ausgelöst: Umziehen über die Ostblockgrenze nach 1989 und ein Vertragsende mitten in einer Fahrt.

## Nachstellen

Eigene Programme lagen außerhalb des Projekts (ein Konsolenprojekt mit Verweis auf `kern` und die Dateien aus `kern.tests`). Das Wichtige:

```csharp
// A1, erster Teil
var k = Weltprobe.Neu(300, 1, Themenwahl.Echt); var r = new Random(1);
var d = k.Heute.AddDays(r.Next(1, 40));
while (d < new DateOnly(1964, 7, 2)) { Weltprobe.Laufe(k, d); Weltprobe.NachDemLaden(k);
    var d2 = d.AddDays(r.Next(5, 90)); Weltprobe.Laufe(k, d2); d = d2.AddDays(r.Next(30, 250)); }
Weltprobe.Laufe(k, new DateOnly(1964, 7, 2));
var k2 = Weltprobe.NachDemLaden(k);
// Beide Tag für Tag: ab 15.7.1964 ist Weltprobe.Stand verschieden.

// A2
var k = Weltprobe.Neu(200, 1, Themenwahl.Echt);
var w = k.Bestand.Lebende.Where(p => k.Leute.KannKlettern(p.Nummer) && k.Fahrten.Von(p.Nummer).Count == 0)
    .Select(p => p.Nummer).Take(2).ToArray();
string ziel = k.Regeln.Berge.Alle.First(b => k.Zeit.IstHausberg(w[0], b.Id)).Id;
var f1 = k.Fahrten.Plane(new Fahrtplan("geruest", Fahrtart.Tour, ziel, "", w[0], w, k.Heute.AddDays(3), 2)).Fahrt!;
var f2 = k.Fahrten.Plane(new Fahrtplan("geruest", Fahrtart.Tour, ziel, "", w[0], w, f1.Rueckkehr, 2)).Fahrt!;
Weltprobe.Laufe(k, f2.Abreise.AddDays(1));   // f2 ist geplatzt
```

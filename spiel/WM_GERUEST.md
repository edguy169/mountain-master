# Das Gerüst des World Mode

Stand WM-G, 24.12.2026. Gilt für alle acht Themen. Wer etwas baut, liest nur diese Datei, seinen Anschluss und seine Pakete im Plan v5.

## So ist es gebaut

Alles liegt in `spiel/kern/Karriere/`. `Karrierewelt` (in den Themen kurz `K`) hält das Gerüst und die acht Themen.

| Ordner | Was dort liegt | Wer ändert |
|---|---|---|
| `Geruest/` | Kalender, Vormerkliste, Bestand, Fahrten, Meldungen, Fragen, Spielstand | niemand, Wünsche in `WM_ANFRAGEN.md` |
| `Anschluss/IGeld.cs` und so weiter | je Thema eine Datei: was man es fragen und worum man es bitten kann, dazu seine Meldungen | nur das Thema, dem sie gehört. Dazulegen ja, ändern oder streichen erst nach Absprache |
| `Anschluss/Platzhalter/` | einfache feste Antworten, damit alles sofort läuft | niemand |
| `Zeit/`, `Leute/`, `Beziehungen/`, `Planung/`, `Expeditionen/`, `Geld/`, `Ruhm/`, `kern/Seiten/Karriere/` | die echten Themen | nur der eigene Chat |
| `Fern/` | ferne Touren ohne Karte (WM-E), angeschlossen wie ein Thema über `IFern` | der Chat von WM-E |
| `Beispiel/Postkarten.cs` | ein kleines fertiges Thema zum Abschauen | niemand |

## Wem was gehört

Ändern darf eine Angabe nur, wem sie gehört. Alle anderen fragen oder bitten über den Anschluss.

| Thema | Besitzt | Fragt andere | Meldet |
|---|---|---|---|
| Gerüst | Datum, Wochenplan, wer lebt, Geburtstage, alle Fahrten von bis, offene Fragen an den Spieler | alle | `Geburtstag`, `PersonDazu`, `MonatVorbei`, `JahrBeginnt`, `FahrtGeplant`, `FahrtBeginnt`, `AmBergAngekommen`, `VomBergZurueck`, `FahrtVorbei`, `FahrtGeplatzt`, `NichtDabei` |
| 1 Zeit | Wege und Reisetage, gute Monate, wer am Berg genau und wer fern gerechnet wird, geladene Karten, verlassene Lager | Können (2), Vertrauen (3), Ausrüstung (6), ferne Touren | `Gipfel`, `KarteGewechselt`, `Verspaetung`, `Zwischenfall`, `Freigekommen`, `KonkurrenzAmBerg`, `WarSchonJemandOben` |
| Ferne Touren (WM-E) | Etappenblätter, Routen und mögliche Linien, was sich an ihnen in der Welt geändert hat | wie Thema 1 | nichts, es ruft `K.Zeit.BeendeBerg` |
| 2 Leute | Können und Form, Gesundheit, Tod, Nachwuchs, Wohnort, Kindheit | Beruf (6), Fahrten (Gerüst), Bedeutung des Kletterns (4) | `Gestorben`, `Verletzt`, `Genesen`, `Umgezogen`, `KoennenGestiegen` |
| 3 Beziehungen | Vertrauen, Sympathie, wer wen kennt, Partner, Kinder, Mentor, gebrochene Absprachen | Charakter (Kletterer), Fahrten, Geld (6) | `Kennengelernt`, `Zerstritten`, `Zusammengekommen`, `Geheiratet`, `KindGeboren`, `Getrennt`, `MentorGefunden`, `AbspracheGebrochen` |
| 4 Planung | Lebenstraum, Ziele, wie wichtig Klettern ist, Jahresplan, Route, wer mitkommt | Reise und Monate (1), Können (2), Familie (3), Genehmigung (5), Geld und Urlaub (6), Rekorde (7) | `ZielGesetzt`, `TraumGeaendert`, `TraumErfuellt`, `Zugesagt`, `Abgesagt` |
| 5 Expeditionen | Einladungen, große Teams, Genehmigungen, Vereine, Staaten, Firmen, Hochträger, eingelagertes Material | Ansehen (7), Geld (6), Zusagen (4), Reise (1) | `Eingeladen`, `ExpeditionAngekuendigt`, `GenehmigungEntschieden`, `HochtraegerAufgestiegen` |
| 6 Geld | Konto, Beruf, Arbeitstage, Urlaub, Wohnung, Ausrüstung, Geldgeber | Ansehen und Ruhm (7), Partner und Kinder (3), Wohnort (2) | `BerufGewechselt`, `GeldAus`, `VertragGeschlossen`, `VertragBeendet` |
| 7 Ruhm | Ansehen, Ruhm, Lebenswerk, Chronik, wer wo der Erste war, News, Post, Bücher, aktiv oder Rente | hört fast alle Meldungen, Fahrten | `RekordGeschafft`, `Geehrt`, `KarriereGeaendert`, `BuchErschienen`, `PostDa` |
| 8 Seiten | nur, was gerade gezeigt wird | alle | nichts |

## Eine Person, viele Angaben

- Alle stehen in `K.Bestand`, jeder als `Mensch`, aufgebaut auf dem vorhandenen `Kletterer`. Jeder hat eine Nummer, sie ist überall der Schlüssel. Wer stirbt, bleibt mit Namen stehen.
- Ein Thema hängt mit `NeueAngaben` seine eigenen Werte an Personen. Sie werden von selbst gespeichert, und kein anderes Thema sieht sie.
- `Kommt(mensch)` läuft einmal für jeden, am Anfang für alle und später für jeden Neuen. Dort legt man die Angaben an.
- **Nie alle durchgehen.** Wer etwas je Person prüfen will, nimmt `Geburtstag` oder eine eigene Vormerkung (P343). Die Prüfung `Welt_geht_nicht_staendig_alle_durch` zählt mit.

## Ein Tag

Zwischen zwei Klicks ist es immer morgens. `Weiter(tage)`, `BisZu(datum)` und `BisEtwasPassiert()` machen je Tag dasselbe.

1. Der Spieler lebt seinen Tag nach dem Wochenplan. Er kann ihn vorher für einzelne Tage ändern. Auf einer Fahrt entfällt das.
2. Der nächste Tag beginnt. Was auf ihn vorgemerkt ist, kommt dran, in der Reihenfolge, in der es vorgemerkt wurde.
3. Meldungen, die dabei entstehen, gehen an alle, die sie hören wollen.
4. Hat jemand `K.Halte(...)` gerufen, bleibt das Spiel an diesem Morgen stehen (Termin, Einladung, Unfall bei Freunden, Geld aus, Verletzung verheilt, Frage). Termine und Fragen halten immer, den Rest kann man abschalten.

Andere Leute haben keinen Wochenplan (P145). Bei ihnen zählt nur, wann etwas beginnt oder endet. Geld, Training und Form rechnet man erst nach, wenn jemand fragt.

**Zuhause, Reise, Berg.** Eine `Fahrt` wird mit `K.Fahrten.Plane(...)` eingetragen, für zwei Leute im Klettergarten genauso wie für eine Expedition. Das Gerüst sorgt dafür, dass niemand zweimal zugleich weg ist, und führt sie durch: geplant, Hinreise, am Berg, Rückreise, vorbei. Am Berg rechnet Thema 1, weit weg mit den fernen Touren. Ist der Spieler dabei, übernimmt der Prototyp: Das Spiel hält mit `AmBerg`, nach jedem Tag am Berg ruft die Seite `Kern.KarriereFolgtDemBerg()`, am Ende `Kern.KarriereVomBerg(...)`. So bleibt es immer dieselbe Zeit (P78).

## Regeln, damit es zusammenpasst

- **Fragen ändert nichts.** Eine Methode, die eine Antwort gibt, würfelt nicht mit `Wuerfel` und schreibt nichts um, sonst hinge die Geschichte davon ab, welche Seite man anschaut. Muss doch gewürfelt werden, dann mit `Fest(anlass, person, tag)`, das gibt immer dieselbe Zahl.
- **Eigene Würfel.** Jedes Thema hat seinen eigenen. Ändert ein Thema etwas, bleiben die Würfe der anderen gleich.
- **Bitten statt schreiben.** Wer jemanden sterben lässt, ruft `K.Leute.Stirbt(...)`, wer Geld ausgibt, `K.Geld.Zahle(...)`.
- **Meldungen kommen danach.** `Melde(...)` kehrt sofort zurück, die anderen hören es, wenn der laufende Schritt fertig ist. Was man sofort braucht, fragt man.
- **Kennungen mit Schrägstrich** (`geld/lohn`), damit sie niemand mit Textschlüsseln verwechselt. Texte haben je Thema eigene Dateien, `spiel/texte/karriere_geld.en.json` und `.de.json`, und ihre Schlüssel beginnen wie die Datei, etwa `karriere_geld.lohn`. So schreibt niemand in der Datei eines anderen.
- **Fragen an den Spieler** gehen über `K.Fragen.Stelle(...)`, immer mit einem Vorschlag und mit dem, was gilt, wenn er nicht antwortet.

## Ein Thema bauen

1. Im eigenen Ordner liegt schon eine Klasse, zum Beispiel `Geld/Geldthema.cs`. Sie erbt vom Platzhalter, deshalb läuft alles vom ersten Tag an. Man ersetzt Methode für Methode mit `override`. Sind alle ersetzt, erbt man direkt von `Thema`.
2. In `Verbinde()` sagt man, was man hören will (`Auf<Gestorben>(...)`) und was an eigenen Vormerkungen zu tun ist (`Faellig("geld/lohn", ...)`).
3. `NeueWelt()` läuft einmal beim Start, danach `Kommt(mensch)` für jeden.
4. **Spielstand.** `Version` auf 1 setzen, sobald eigene Angaben dazukommen, und bei jeder Änderung hochzählen. In `Hebe` steht der Schritt von einer Version zur nächsten. Fehlt der Teil in einem alten Stand, ruft das Gerüst `Nachtragen()`, das legt ihn für die laufende Welt neu an.

   Eine Karriere und eine einzelne Tour stehen nie im selben Spielstand (vom Auftraggeber am 24.12.2026 entschieden). `Kern.NeuerSpielstand()` speichert, was läuft, und fängt leer an, `Kern.LadeStand(...)` wechselt, `Kern.Spielstaende` ist die Liste. Eine Tour innerhalb der Karriere gehört zur Karriere und steht bei ihr.
5. **Prüfen.** In `kern.tests/Karriere/<Thema>/`. `Weltprobe.Neu(...)` baut eine Welt, in der nur das eigene Thema echt ist, die anderen antworten mit Platzhaltern. Eine neue Frage im Anschluss kommt auch in `Fragen_aendert_nichts`. Die gemeinsamen Prüfungen in `WeltTests` müssen grün bleiben. `Weltprobe.Zeiten` zeigt, welches Thema wie viel Zeit braucht.

Das ganze Beispiel steht in `Beispiel/Postkarten.cs`: Wer auf einem Gipfel war, schreibt seinen Bekannten, die Karte kommt zehn Tage später an, und jeder zählt seine Karten. Der Kern davon:

```csharp
protected override void Verbinde()
{
    _karten = NeueAngaben("karten", (Zaehler z) => z.Zahl, n => new Zaehler { Zahl = n.GetValue<int>() });
    Auf<Gipfel>(m => { foreach (int wer in m.Oben) foreach (int freund in K.Beziehungen.Bekannte(wer)) Merke(K.Heute.AddDays(10), "beispiel/karte", freund); });
    Faellig("beispiel/karte", v => _karten[v.Wer].Zahl++);
}
```

## Fehlt etwas?

Eine Zeile in `spiel/WM_ANFRAGEN.md`: wer, was, von wem. Bis zur Antwort mit einem eigenen Platzhalter weiterbauen. Nach jedem Paket den Stand holen, Anfragen an das eigene Thema beantworten und Platzhalter tauschen.

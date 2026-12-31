# Bericht RED5, Prüfer 7 (Zustand)

Stand: Zwischenbericht nach Liste 1 (Speichern). Listen 2 bis 4 folgen.

## Für den Auftraggeber (in einfachen Worten)

Geprüft wurde bisher eine Frage: Geht beim Speichern und Laden etwas verloren?

Das meiste bleibt erhalten. Kaputte oder veränderte Spielstände haben das laufende Spiel in keinem Versuch beschädigt. Diese Dinge stimmen aber nicht:

**Schwer (A)**
1. Wer am Startpunkt speichert, lädt und dann die Route ändert, bekommt beim Losgehen eine Fehlermeldung. Beim zweiten Versuch geht es mit der alten Route los.
2. Im Abenteuer: Steht eine Frage offen und man öffnet das Spiel neu, ist die Frage weg und ein ganzer Tag läuft von selbst ab.

**Mittel (B)**
3. Rasten bringt immer gleich viel. Nach dem Konzept soll die erste Stunde am meisten bringen und jede weitere weniger. So bringen 6 Stunden etwa doppelt so viel wie gedacht.
4. In der Expedition vergisst die Gruppe nach dem Laden, wer ihr Anführer ist. Dadurch halten manche die Umkehrzeit anders ein.

**Klein (C)**
5. Der Hinweis "keine Lager möglich" und ein paar Fenster sind nach dem Laden zu.
6. Nach dem Laden stehen teils andere Erzählsätze da.
7. Beim Erschaffen einer Figur ändert sich nach dem Laden, aus welchem Volk neue Gesichter gewürfelt werden.
8. Im Bericht einer frei gekletterten Route fehlt nach dem Laden das Wort "frei".
9. Am Berg heißt derselbe Ort nach dem Laden manchmal anders.

**Was diese Liste nicht beweist:** Nur 165 Angaben konnten einzeln absichtlich verstellt und wiedergefunden werden. Bei den meisten anderen stützt sich "stimmt" darauf, dass in vielen gespielten und neu geladenen Ständen nichts abwich. 282 Angaben kamen in keinem Lauf vor und sind nicht geprüft.

## Liste 1: Speichern

Erzeugt aus dem Programm (`spiel/red5/f/stellen`): alle veränderlichen Felder aller Klassen des Kerns ohne Karriere und Kindheit. **Geprüft 1692 von 1974**, nicht geprüft 282.

| Ergebnis | Felder |
|---|---|
| stimmt: verstellt, gespeichert, geladen, gleich | 165 |
| stimmt: nach dem Anlegen nie geändert, in gespielten Ständen gleich | 499 |
| stimmt: wird geändert, in gespielten Ständen gleich (schwacher Nachweis) | 812 |
| stimmt: weicht ab, ist aber Zwischenspeicher, Anzeige oder Tageswert | 209 |
| Fund | 7 |
| Verdacht: in keinem Lauf erreicht | 279 |
| Verdacht: mit eigenem Grund (NurFrei, Zählwoche, Fixseilwoche) | 3 |

Jede Zeile steht mit Ergebnis und Grund in `spiel/red5/f/liste1/felder_ergebnis.tsv`. Die Gründe für die 209 abweichenden sind nach Gruppen vergeben, nicht Feld für Feld nachgemessen.

Läufe dazu:
- `gleich knopf 0` (ohne Erzähltext): 126 Spiele, 16152 Klicks, 2519 mal geladen, 15 abweichend (Fenster "route" zu, F6, F8, F9).
- `gleich abenteuer 0`: 872 Spiele, 25612 Klicks, 4267 mal geladen, 2 abweichend (beide F4).
- `ladbar`: 320 Spiele, 3399 mal gespeichert und geladen, kein Fehler außer F2.
- `kaputt`: 1709 absichtlich beschädigte Spielstände, 852 abgelehnt, 857 geladen, kein anderer Fehler, laufendes Spiel nie verändert.
- Laden mit offener Frage am Berg (`wuerfeln 40 3`): 36 Spiele, gleich.

Befehle laufen so (im Hauptordner, `MM_KARTEN` gesetzt):
`dotnet build -c Release spiel/red5/f/werkzeug` und `dotnet spiel/red5/f/werkzeug/bin/Release/net10.0/Werkzeug.dll <Befehl>`

## Funde

### F1 · A · Art 28 (auch 11, 15): Nach dem Laden lässt sich die Route nicht sauber ändern
- **Erlebt:** Am Startpunkt Spiel schließen, öffnen, "Route ändern", packen, "los". Fehlermeldung über ein unmögliches Datum. Zweites "los" kommt mit der alten Route zurück.
- **Schritte:** `route 8 4` (Saaten 1 bis 4: mit Laden 4 von 4 Fehler, ohne Laden 0).
- **Erwartet:** wie ohne Laden.
- **Ursache:** `_tourtag` (Koerper/SpielkernKoerper.cs:46) wird nicht gespeichert. Teams/SpielkernTeams.cs:133 rechnet damit, Seiten/Spiel/SpielkernTour.cs:50 setzt es nur bei neuer Tour.
- **Wo noch:** SpielwerteExpedition.cs:96 liest es nach der Erkundung (Verdacht). Auch ohne Laden nimmt der Aufbruch den Tag der letzten begonnenen Tour (Verdacht).
- **Vorschlag:** Den Tag der Tour beim Aufbruch mitgeben, statt ihn nebenher zu merken.

### F4 · A · Art 28 (auch 3): Offene Frage im Abenteuer wird beim Öffnen selbst beantwortet
- **Erlebt:** "Umkehren" wählen, eine neue Frage zur Ausrüstung erscheint, Spiel schließen und öffnen. Die Frage ist weg, ein Tag ist vergangen.
- **Schritte:** `abfrage 380 36` (aus dem 8.10.1979 wird der 9.10., Essen 48 auf 46,33, Wasser 50 auf 40) und `abfrage 392 49` (Wahl zwischen "zum Wasser" und "umkehren" geht verloren).
- **Erwartet:** dieselbe Frage, derselbe Tag.
- **Ursache:** Seiten/Spiel/SpielwerteAbenteuer.cs:336 rechnet den Tag neu, um die Frage wieder zu stellen. Der gemerkte Befehl beantwortet sie dabei.
- **Häufigkeit:** 2 von 4267 Ladungen.
- **Wo noch:** Entscheiden/Bergtour.cs:132 rechnet ebenfalls neu; dort kein Unterschied gesehen. Expedition und Anmarsch speichern ihre Fragen.
- **Vorschlag:** Die offene Frage selbst speichern.

### F3 · B · Art 26 (auch 30): Rasten nimmt nicht ab
- **Erlebt:** Jede Stunde Rast bringt gleich viel.
- **Schritte:** `rast`: Stunde 1 bis 6 je 7,94, zusammen 47,62.
- **Erwartet:** Konzept Zeile 7492 und 7683: erste Stunde 8, zweite und dritte 4, danach 2, also 24.
- **Ursache:** Koerper/Koerperregeln.cs:280 nimmt immer nur den ersten Wert aus daten/koerper.json "pause".
- **Wo noch:** jede Rast (Tour, Expedition, Anmarsch, Abenteuer, Sitzen beim Fest) und die Vorschau BergtourZeit.cs:47. `Koerper.RastStunden` wird zudem nicht gespeichert; das zählt, sobald die Abnahme wirkt.
- **Vorschlag:** Nach gerasteten Stunden abstufen und den Zähler mitspeichern.

### F7 · B · Art 28 (auch 3): Gruppe vergisst ihren Anführer
- **Erlebt:** Nach dem Laden mitten in einer Expeditionsetappe halten manche die Umkehrzeit anders ein.
- **Schritte:** `fuehrung 8`: 118 mal geladen, 116 mal Anführer weg, 7 von 1539 Entscheidungen anders (z. B. Expedition 0, Kletterer 7, 1,5 h bis zum Gipfel).
- **Erwartet:** Anführer bleibt.
- **Ursache:** `Berggruppe.Leiter` fehlt in Entscheiden/BergtourSpeicher.cs (gesetzt in Leiten/SpielkernLeiten.cs:196, benutzt in BergtourEntscheiden.cs:288).
- **Wo noch:** Teilgruppen erben das Feld (BergtourAndere.cs:66, BergtourEntscheiden.cs:392).
- **Vorschlag:** Nummer des Anführers mitspeichern.

### F2 · C · Art 28: Hinweis und Fenster sind nach dem Laden zu
- **Erlebt:** Die Frage "keine Lager möglich" vor Tourbeginn ist weg. Auch die Fenster "Route" und "Morgen" sind geschlossen.
- **Schritte:** `knopf 65` (Halt 201); `gleich knopf 0` (Fenster "route", 8 Fälle).
- **Ursache:** Seiten/SpielkernSeiten.cs:77 stellt die Frage nur bei laufender Tour wieder her.
- **Wo noch:** nur diese eine Frage kommt ohne laufende Tour (SpielwerteTour.cs:41). Ob im Fenster "Morgen" eine noch nicht bestätigte Auswahl verloren geht, ist nicht geprüft.
- **Vorschlag:** Hinweis auch ohne laufende Tour wiederherstellen.

### F5 · C · Art 28: Andere Erzählsätze nach dem Laden
- **Schritte:** `gleich knopf 0` mit Text: etwa 18 von 28 Spielen weichen nur im Text ab.
- **Ursache:** Der Erzähler merkt sich Benutztes nicht (`_eig`, `_luecke`). Satzwiederholungen sind möglich (Verdacht).
- **Wo noch:** Abenteuererzähler `_dran`, `_zahl` (Verdacht).
- **Vorschlag:** Die beiden Merker mitspeichern.

### F6 · C · Art 28: Namensliste der neuen Figur geht verloren
- **Erlebt:** Nach dem Laden würfelt "Aussehen" Gesichter nach der häufigsten Liste der Heimatstadt.
- **Schritte:** `gleich knopf 0`, Spiel 51, Klick 10.
- **Ursache:** `NeuerKletterer._liste` (Kletterer/NeuerKletterer.cs:28) wird nicht gespeichert.
- **Wo noch:** Talent und Züge (NeuerKletterer.cs:226), Namensliste fertiger Kletterer (:360), Bearbeiten in SpielwerteNeu.cs:19 (alle nur gelesen).
- **Vorschlag:** Mitspeichern.

### F8 · C · Art 28 (auch 9): "frei" fehlt im Bericht
- **Erlebt:** "El Capitan, The Nose, free" wird nach dem Laden zu "El Capitan, The Nose".
- **Schritte:** `bericht 88 209`.
- **Ursache:** Die freie Linie ist nach dem Laden nicht mehr gewählt. Beteiligt ist VergissFreieLinie (SpielwerteFrei.cs:31, gerufen in SpielwerteZiel.cs:83); der genaue Weg ist Verdacht.
- **Wo noch:** Zeile "Route" auf der Expeditionsseite (SpielwerteExpedition.cs:265).
- **Vorschlag:** Im Bericht festhalten, dass frei geklettert wurde, statt es aus der Zielwahl zu lesen.

### F9 · C · Art 28 (auch 9): Derselbe Ort heißt anders
- **Erlebt:** "Camp 1 above the Icefall" steht nach dem Laden als "A spot at 6,050 m" da. Zeit, Kraft und Würfel sind gleich.
- **Schritte:** `ladebei 94 257 239` (ein Laden bei Klick 239, sichtbar 18 Klicks später).
- **Ursache:** offen.
- **Wo noch:** offen.

## Geprüft und kein Fund (Auswahl)
Vermisste Tote der Expedition, eigene Karte (nur doppeltes Wissen wird weggelassen), Expeditionskarte, gemerkte Schlafplätze, "bis wohin der Weg bekannt ist", Rundenplan (wird nach dem Planen nie mehr gelesen).

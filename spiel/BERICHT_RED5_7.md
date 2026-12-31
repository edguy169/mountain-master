# Bericht RED5, Prüfer 7 (Zustand)

Stand: Zwischenbericht nach Liste 2 (Speichern, Mengen). Listen 3 und 4 folgen.

## Für den Auftraggeber (in einfachen Worten)

Geprüft wurden bisher zwei Fragen: Geht beim Speichern und Laden etwas verloren? Verschwinden oder entstehen beim Spielen Essen, Material, Leute und andere Dinge von selbst?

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

**Dinge und Leute beim Spielen**

Essen, Medizin, Funk, Flaschen und Leute bleiben beim Aufbrechen, Ankommen und Teilen von Gruppen vollzählig. Niemand stand doppelt in einer Gruppe. Diese Dinge stimmen nicht:

10. Wählt man in der Expedition "ein Lager weniger", ist alles weg, was in diesem Lager lag (B).
11. Bleibt eine Last unterwegs liegen und wird später geholt, sind Essen und Flaschen darin zu Baumaterial geworden (B).
12. Festes Seil wird eingepackt und getragen, kann auf einer Tour aber nie gelegt werden (B).
13. Der Fußmarsch zum Basislager ist gebaut, wird im Spiel aber nie gestartet (B). Falls das so gewollt ist, braucht es nur eine Notiz.

**Was die erste Liste nicht beweist:** Nur 165 Angaben konnten einzeln absichtlich verstellt und wiedergefunden werden. Bei den meisten anderen stützt sich "stimmt" darauf, dass in vielen gespielten und neu geladenen Ständen nichts abwich. 282 Angaben kamen in keinem Lauf vor und sind nicht geprüft.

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

## Liste 2: Bilanz

Erzeugt aus dem Programm (`spiel/red5/f/stellen`, Liste in `spiel/red5/f/zaehler/stellen.tsv`): alle Stellen, die Essen, Wasser, Flaschen, Material, Medizin, Zelte, Funk, Seile oder Leute ändern. 358 Zeilen, davon 17 in Karriere oder Kindheit (nicht im Auftrag). **Geprüft 262 von 341**, Verdacht 79.

| Ergebnis | Stellen |
|---|---|
| stimmt | 252 |
| Fund (F10, F11) | 10 |
| Verdacht: in 1.967 Spielen nie erreicht | 38 |
| Verdacht: Vorräte im Tourenlager (nie abgelegt) | 33 |
| Verdacht: Anmarsch (F13) | 8 |

Jede Zeile mit Ergebnis steht in `spiel/red5/f/liste2/stellen_ergebnis.tsv`.

So wurde gemessen: In einer Messkopie (nur Zählen, Ablauf unverändert) wurde vor und nach jeder Methode mit solchen Stellen alles nachgezählt, was in Lagern, bei Gruppen und bei Leuten liegt. 207 Spiele über Knöpfe, 267 Expeditionen, 1203 Abenteuer, 290 Szenen. Die Rohzahlen liegen als `bz_*.tsv` daneben.

"stimmt" heißt: Die Stelle lief, und der Bestand änderte sich dort nur so, wie es zum Vorgang passt (Start, Verbrauch, Verlust, Nachkaufen) oder gar nicht. Ob die verbrauchte Menge die richtige Höhe hat, prüft diese Liste nicht.

Geld: Außerhalb der Karriere bewegt sich keines. Gesucht nach Geld, Kasse, Budget, Konto, Lohn, Preis; einzige Stelle ist der Kamelkauf (SpielkernAbenteuer.cs:69 und 75), und der zählt nur in der Karriere.

## Funde aus Liste 2

### F10 · B · Art 3: Gestrichenes Lager nimmt alles mit
- **Erlebt:** Frage in der Expedition mit "ein Lager weniger" beantworten. Essen, Flaschen, Material und Depot dieses Lagers sind weg. Die Leute rücken ein Lager tiefer.
- **Schritte:** `lagerweg 0` (auch 3 und 6): mit 50 Essen, 5 Flaschen und 100 kg im Lager fehlen danach genau diese.
- **Erwartet:** Die Sachen kommen ins Lager darunter oder bleiben liegen und sind holbar.
- **Ursache:** Leiten/ExpeditionMorgen.cs:151 entfernt das Lager (`Lager.RemoveAt`), ohne den Inhalt zu übergeben.
- **Wo noch:** "andere Route" (Expedition.cs:105) lässt Lager weg, die nicht auf dem neuen Weg liegen; das ist als Zurücklassen verständlich und hier nicht gezählt.
- **Vorschlag:** Inhalt dem Lager darunter geben.

### F11 · B · Art 3 (auch 10): Liegen gebliebenes Essen wird zu Material
- **Erlebt:** Schafft eine Trage-Gruppe nicht alles, liegt der Rest als Depot am Weg. Beim Holen ist alles Material.
- **Schritte:** `depot 0` (auch 1 und 3): Unten fehlen rund 29 Essen, bis zu 1 Flasche und 26 kg Material, oben kommen 60 kg Material an.
- **Erwartet:** Essen bleibt Essen, Flaschen bleiben Flaschen.
- **Häufigkeit:** In 207 plus 267 Spielen 237 mal Essen verwandelt, zusammen rund 4000 Portionen.
- **Ursache:** Leiten/ExpeditionTag.cs:91 legt nur das Gewicht ab (`DepotKg`), Zeile 86 bucht es als `MaterialKg` zurück.
- **Wo noch:** nur dieses Depot; das Umtragen ganzer Lager (ExpeditionZelt.cs:43) behält die Sorten.
- **Vorschlag:** Depot nach Sorten führen.

### F12 · B · Art 26: Festes Seil kann nicht gelegt werden
- **Erlebt:** Die Packliste verlangt Fixseil, es wiegt und kostet. Am Berg gibt es keine Wahl, es zu legen.
- **Schritte:** `seil 200`: 83 Spiele, Spiel 8 hat 12 Stück im Rucksack; auf 1091 Stücken Weg wurde nie eines gelegt.
- **Erwartet:** Konzept Zeile 3216: Partner dürfen Fixseile selbst legen.
- **Ursache:** `FixseilLegen` (Bewegung/Vorgehen.cs:21) wird nirgends eingeschaltet. Gesucht in allen Kerndateien, nur Lesestellen.
- **Wo noch:** die ganze Regel dahinter (Unterwegs.cs:114, 116, 164; UnterwegsWurf.cs:282, 421). Seile hängen nur durch die Expedition und durch andere Teams.
- **Vorschlag:** Als Wahl an Kletterstellen anbieten, wenn Fixseil im Rucksack ist.

### F13 · B · Art 26: Anmarsch wird nie gestartet
- **Erlebt:** Die Expedition beginnt gleich im Basislager.
- **Schritte:** Suche nach `BeginneAnmarsch`: Aufrufe nur in Prüfungen (kern.tests). In den 267 Expeditionen und in den Knopfspielen lief kein Marschtag.
- **Erwartet:** Konzept Zeile 3023: Der Anmarsch führt ins Basislager.
- **Ursache:** Keine Seite ruft ihn auf.
- **Wo noch:** Rückmarsch (`BeginneRueckmarsch`), Marschfragen, Träger und Tiere.
- **Vorschlag (Entscheidung nötig):** Wenn der Anmarsch bewusst noch fehlt, als offen notieren; sonst anschließen.

## Verdacht aus Liste 2
- **Vorräte im Tourenlager:** `Lagerbuch.LegeAb` und `BaueAb` haben keinen Aufrufer. Konzept Zeile 9285 sagt, angebrochene Flaschen könne man im Lager lassen. Ob das auf Touren gewollt ist, ist offen.
- **Festes Seil ohne Kosten in der Expedition:** Beim Vorbereiten des Weges hängen neue Stücke, Material oder Flaschen ändern sich dabei nicht. Konzept Zeile 9538 nennt eine Einheit Material je Stück. Ob das in der Bedarfsrechnung schon steckt, ist nicht geklärt.
- **Helfer aus dem Lager:** Wer bei einem Notfall aus einem Lager dazukommt, steht danach wieder dort und arbeitet am selben Tag auch seinen eigenen Auftrag (nur gelesen, Leiten/SpielkernLeiten.cs:246).

## Geprüft und kein Fund (Auswahl)
Vermisste Tote der Expedition, eigene Karte (nur doppeltes Wissen wird weggelassen), Expeditionskarte, gemerkte Schlafplätze, "bis wohin der Weg bekannt ist", Rundenplan (wird nach dem Planen nie mehr gelesen).

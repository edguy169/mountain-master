# Bericht FIX-5c, Rekorde und Szenen

Stand 24.12.2026. Auftrag `spiel/AUFTRAG_FIX.md` (FIX-5, Teil c), Funde aus `spiel/BERICHT_RED2_K.md`.

## Kurz gesagt

Alle sieben Funde sind behoben. Eine Expedition erzählt nur noch, was der eigene Kletterer erlebt, dazu höchstens eine Nachricht am Tag, wenn sie ihn erreicht. Welche Gipfel Anfang 1963 frei sind und wie berühmt sie sind, kommt jetzt aus den beiden neuen Listen. Am Ausgang der Touren ändert sich nichts.

## Je Fund

| Fund | Behoben | Wo | Womit geprüft |
|---|---|---|---|
| A1 Expedition erzählt, was andere tun | Mit you steht nur da, wobei er dabei war: beteiligt, mit der Gruppe unterwegs oder zu dieser Uhrzeit in diesem Lager. Was andere tun, kommt als Nachricht in der dritten Person, über Funk, durch jemanden, der dabei war und jetzt im selben Lager ist, oder durch das Fernglas | `kern/Szenen/Miterlebt.cs` (neu), `Lagerszenen.cs` | `Eine_Expedition_erzaehlt_nur_was_der_Spieler_erlebt`, ohne die Korrektur rot mit 242 falschen Sätzen in vier Expeditionen |
| A2 Alle Gipfel am Everest gelten 1963 als bestiegen | Frei Ende 1962 und Jahr aus `erstbesteigungen.json`, Berühmtheit aus `bergwerte.json`. Eine Route ohne Jahr und ein Versuch machen einen freien Gipfel nicht bestiegen. Nebengipfel gehören zu dem Gebirge, in dem ihr Hauptgipfel liegt | `kern/Wert/Wertregeln.cs`, `Rekordbuch.cs`, `kern/Szenen/Beobachter.cs` | `Am_Everest_sind_1963_die_richtigen_Gipfel_noch_frei` und `Freie_Gipfel_und_Beruehmtheit_kommen_aus_den_Listen`, beide ohne die Korrektur rot |
| C1 Everybody zu zweit, both zu dritt | Zwei neue Bedingungen, genau zwei und mindestens drei. Neben den neun genannten Fassungen hatten rund 60 weitere denselben Fehler, die sind auch berichtigt, einige umgeschrieben | `kern/Bergtexte.cs`, `texte/berg.en.json` | `Die_Saetze_passen_zur_Zahl_der_Leute`, und `In_jeder_Lage_passen_genug_Fassungen` prüft jetzt auch zu zweit und zu dritt |
| C2 Alte Sätze als neue Rede | Was jemand vor mehr als einer halben Stunde sagte, steht nicht mehr über der Auswahl | `kern/Szenen/Szenenfolge.cs`, `daten/szenen.json` | `Rede_Ort_und_Tageszeit_passen_zur_Szene` |
| C3 Falscher Ort im Kopf | Sind sie schon weiter, fällt der Satz weg. Stehen sie noch dort, nennt der Kopf jetzt den Absatz mit Namen, vorher stand an der Nose fast immer nur die Höhe | `kern/Szenen/Szenenfolge.cs` | dieselbe Prüfung |
| C4 Deutsche Namen im englischen Text | Die Everest-Karte hat eine eigene Liste. Für alle anderen Karten übersetzen Muster die Beschreibungen, etwa Nordgrat oder Lager 4. Was sich nicht übersetzen lässt, heißt im Satz the route oder nennt die Höhe. Eigennamen bleiben | `daten/namen_am_berg.json`, `kern/Szenen/Erzaehler.cs` | `Im_englischen_Text_steht_kein_deutscher_Name` über acht Karten |
| C5 Sätze passen nicht zu Ort und Zeit | `zurueck_3`, `wird_dunkel_10` und die Sätze zur Hängematte und zum Hängen im Seil stimmen jetzt überall und zu jeder Zeit. Vier Sätze, in denen die Sonne schon weg ist, kommen nur noch am Abend und in der Nacht | `texte/berg.en.json` | dieselbe Prüfung wie C2, dazu die Prüfungen der Bergtexte |

## Vorher und nachher, derselbe Stand

Verglichen wurde derselbe Stand (`0b787fe`, vor den neuen Wetterwerten aus FIX-W) einmal mit und einmal ohne diese Korrekturen, mit denselben Startzahlen, zu zweit bis zu viert.

| Lauf | Ergebnis der Touren | Alte Reden | Falscher Ort im Kopf | Falsche Zahl der Leute |
|---|---|---|---|---|
| The Nose, 1.000 | gleich (6 Tote, im Schnitt 38,3 Stunden) | 512 von 8.966, jetzt 0 | 3.172 von 3.296, jetzt 0 von 2.583 | 1.430, jetzt höchstens 1 |
| Eiger-Nordwand, 1.000 | gleich (98 Mal oben, 126 Tote) | 1.543 von 7.053, jetzt 0 | 874 von 1.304, jetzt 0 von 511 | 999, jetzt höchstens 1 |
| Westflanke, 1.000 | gleich (664 Mal oben, 23 Tote) | 453 von 3.736, jetzt 0 | 5 von 5, jetzt 0 | 777, jetzt 0 |

| 30 Expeditionen am Everest | Vorher | Nachher |
|---|---|---|
| Leute oben, Tote, Tage | 2, 10, 1.825 | 2, 10, 1.825 |
| Erzählte Ankünfte, davon ohne ihn | 1.301, davon 1.196 | 150, davon 0 |
| Alle Sätze ohne ihn | 1.833 von 4.523 | 0 von 1.155 |
| Nachrichten über andere | keine | 70 |
| Tage mit einer Szene | 1.675 | 727 |

Am Everest gibt es dadurch deutlich weniger zu lesen, denn übrig ist nur, was er selbst erlebt.

## Was sich an den Bergen ändert

- Am Everest sind Anfang 1963 von 143 Gipfeln 131 frei, vorher keiner. Eine Erstbesteigung zählt dort jetzt mal 5.
- 37 Gipfel haben eine andere Berühmtheit als bisher. Beispiele für den Ruhm: Jungfrau 25 auf 100, Cerro Torre 50 auf 100, Half Dome 50 auf 100, Ama Dablam 50 auf 100.
- Ob am Gipfel steht, dass schon andere hier waren oder dass sie die Ersten sind, sagt dieselbe Liste.

## Fragen, so ist es jetzt eingebaut

| Nr. | Frage | Vorschlag, schon eingebaut |
|---|---|---|
| 1 | Welche Neuigkeiten von anderen sind eine Nachricht wert? | Gipfel, Umkehr, neues Lager, verlorenes Lager, schwer verletzt, vermisst, gefunden, tot. Kleinigkeiten wie Lasten oder ein geflicktes Zelt nicht |
| 2 | Der Funk kommt tagelang nicht durch. Was erfährt er dann? | Gipfel, Unglück und ein verlorenes Lager warten, bis ihn jemand oder der Funk erreicht. Umkehr und neues Lager sind am nächsten Tag keine Nachricht mehr |
| 3 | Ein Nebengipfel in einem abgelegenen Gebirge steht noch in keiner Liste | Er gilt als frei, so wie die Listen es bei allen anderen halten (P215). Das trifft gerade rund 150 Gipfel im Himalaya, deren Karten erst nach den Listen fertig wurden |
| 4 | Ein Berg war vor 1963 bestiegen, aber niemand kennt das Jahr | Er zählt wie oft gemacht. Mit bekanntem Jahr und ohne weitere Routen zählt er als einmal gemacht |

## Übergabe

- **An S6:** `kern/Seiten/Spiel/SpielwerteExpedition.cs` nimmt vor `Lagerszenen.Tag()` alles weg, was der Spieler nicht miterlebt hat (`Bekommtmit`). Das macht jetzt `Lagerszenen` selbst und genauer. Solange die Zeile mit `RemoveAll` dort steht, kommen im Spiel keine Nachrichten über andere an. Sie kann ersatzlos weg.
- **An den Kartenbau:** Beschreibungen von Orten übersetzt das Spiel selbst. Nur wer einen schöneren englischen Namen will, trägt ihn in `daten/namen_am_berg.json` ein.
- **An FIX-W:** Im Gesamtlauf auf dem neuesten Stand sind neun Prüfungen rot, die auf meinem Stand vor den neuen Wetterwerten alle grün waren. Sie warten auf ein bestimmtes Wetter oder zählen genau mit und brauchen neue Startzahlen oder einen Blick: `N59_Bruechiger_Fels…`, `Luecke_Unterwegs_einzeln_queren_hilft`, `Fixseile_altern_und_reissen`, `Die_genannten_Routen`, `Gespeichert_und_geladen…` (andere Teams), `Mit_dem_Fernglas_gefunden`, `Das_Packeis_treibt_vor_und_zurueck`, `Am_Suedpol_ist_man_nach_sieben_bis_neun_Wochen`, `Jedes_Ereignis_bekommt_einen_Satz`. Beim Packeis lohnt der genaue Blick: Dort treibt es in der ganzen Prüfung kein einziges Mal.
- **An WM-E:** Seit `1affe45` ist die Prüfung der Textschlüssel rot. Sie hält die Dateinamen `felder.mmf` und `nachbarn.mmn` für Schlüssel ohne Text.

## Prüfungen

Ein Gesamtlauf auf dem neuesten Stand. Er brach einmal ab, weil der Speicher hier nicht reichte, der Rest lief danach Gruppe für Gruppe weiter. 602 Prüfungen, 593 in Ordnung, 9 rot, keine davon durch diese Korrekturen.

## Abnahme durch den Betreuer (24.12.2026)

Angenommen, die sechs neuen Prüfungen sind auch hier grün. Alle vier Fragen gelten wie vorgeschlagen. Die neun roten Prüfungen nach den neuen Wetterwerten macht FIX-W, die Prüfung der Textschlüssel macht WM-E. Die Übergabe an S6 steht in `spiel/AUFTRAG_S6.md`.

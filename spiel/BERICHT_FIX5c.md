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

ERGEBNISTABELLE

## Was sich an den Bergen ändert

- Am Everest sind Anfang 1963 von 143 Gipfeln 131 frei, vorher keiner. Eine Erstbesteigung zählt dort jetzt mal 5.
- 37 Gipfel haben eine andere Berühmtheit als bisher. Beispiele für den Ruhm: Jungfrau 25 auf 100, Cerro Torre 50 auf 100, Half Dome 50 auf 100, Ama Dablam 50 auf 100.
- Ob am Gipfel steht, dass schon andere hier waren oder dass sie die Ersten sind, sagt dieselbe Liste.

## Fragen, so ist es jetzt eingebaut

| Nr. | Frage | Vorschlag, schon eingebaut |
|---|---|---|
| 1 | Welche Neuigkeiten von anderen sind eine Nachricht wert? | Gipfel, Umkehr, neues Lager, verlorenes Lager, schwer verletzt, vermisst, gefunden, tot. Kleinigkeiten wie Lasten oder ein geflicktes Zelt nicht |
| 2 | Der Funk kommt tagelang nicht durch. Was erfährt er dann? | Gipfel, Unglück und ein verlorenes Lager warten, bis ihn jemand oder der Funk erreicht. Umkehr und neues Lager sind am nächsten Tag keine Nachricht mehr |
| 3 | Ein Nebengipfel in einem abgelegenen Gebirge steht noch in keiner Liste | Er gilt als frei, so wie die Listen es bei allen anderen halten (P215). Das trifft gerade 112 Gipfel am Kangchendzönga, bis D1 sie nachträgt |
| 4 | Ein Berg war vor 1963 bestiegen, aber niemand kennt das Jahr | Er zählt wie oft gemacht. Mit bekanntem Jahr und ohne weitere Routen zählt er als einmal gemacht |

## Übergabe

- **An S6:** `kern/Seiten/Spiel/SpielwerteExpedition.cs` nimmt vor `Lagerszenen.Tag()` alles weg, was der Spieler nicht miterlebt hat (`Bekommtmit`). Das macht jetzt `Lagerszenen` selbst und genauer. Solange die Zeile mit `RemoveAll` dort steht, kommen im Spiel keine Nachrichten über andere an. Sie kann ersatzlos weg.
- **An den Kartenbau:** Beschreibungen von Orten übersetzt das Spiel selbst. Nur wer einen schöneren englischen Namen will, trägt ihn in `daten/namen_am_berg.json` ein.

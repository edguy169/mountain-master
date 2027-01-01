# Bericht TEXTWERTE und FIX-14 Teil D (Chat S4c, 01.01.2027)

Das Spiel gibt den Texten jetzt mit, was es weiß. An den Regeln und Zahlen am Berg hat sich nichts geändert. 64 Touren, 16 Expeditionen und 16 Abenteuer enden vorher und nachher gleich (`dotnet run -- gleich`).

## Die zehn Punkte

| Punkt | Ergebnis |
|---|---|
| 1 Werte mitgeben | Fertig. Alle Zeilen aus TEXTLISTE A bis D durchgegangen. Jeder Wert kommt von der Stelle, an der das Spiel ihn rechnet. Was es nicht gibt, steht in `TEXTLISTE.md` Abschnitt F |
| 2 Erst nachsehen (28) | Fertig. Ergebnis je Zeile in Abschnitt F. Keine neue Regel gebaut |
| 3 Orte in drei Stufen | Fertig. Name, sonst Geländeart, dazu Höhe, Meter bis zum nächsten Platz, links oder rechts und der Gipfel gegenüber. Die Meter über dem Partner gibt es nicht. Wendungen in beiden Sprachen in `daten/orte_am_berg.json`, den Rest füllt TEXTE |
| 4 Merken | Fertig. Mit `vorher` verlangt ein Text etwas von dieser Tour, mit derselben Person und wie lange es her ist. Wird gespeichert und geladen |
| 5 Einmal je Tour | Fertig, Kennzeichen `einmal` |
| 6 Verluste | Fertig, Kennzeichen `verlust` |
| 7 Alle dasselbe | Fertig für Tour, Expedition und Abenteuer. Der World Mode nutzt dieselben Ereignisse |
| 8 Verzeichnis | Fertig, `spiel/TEXTWERTE.md`, aus dem Programm mit `dotnet run -- textwerte` |
| 9 Prüfung | Fertig, `kern.tests/Texte/TextwerteTests.cs` |
| 10 Alte Texte | Laufen weiter |

**Verluste:** Abziehen lassen sich Hammer, Handschuhe, Brille, Pickel und Essen. Auf Abenteuern nur Handschuhe, Brille und Essen. Einen eigenen Vorrat an Brennstoff gibt es nicht, er steckt in der Ration.

**Neue Ereignisse, für die TEXTE noch Sätze schreiben muss:** `arbeit_am_weg`, `zelt_versetzt`, `flaschen_abgelegt`, `neuer_leiter`, `gipfelgang_abgesagt`, `wartet_auf_wetter`, `kommt_wieder_allein`, `schmelze_beginnt`, `warnung_uebergangen`, `umkehr_war_richtig`. Bis dahin bleibt es an diesen Stellen still. Nur bei `kommt_wieder_allein` steht so lange der Satz zum Lager.

**Gestrichen:** `luege_gemerkt` und `anders_als_abgemacht`. Am Berg gibt es keine Lüge und keine gebrochene Abmachung.

## FIX-14 Teil D

| Fund | Ergebnis |
|---|---|
| 10 | Behoben. Die Überschrift heißt „Was unterwegs entschieden wurde und warum“ |
| 13 | Behoben. Wer allein ist, liest eigene Sätze |
| 29 | Behoben. Der Grund steht neben dem Namen |
| 30 | Behoben. Kurzes Warten heißt jetzt anders als langes |
| 31 | Behoben. Eine Meinung steht nur da, wenn jemand Bedenken hat |
| 34, 35 | Behoben. Wetter wird beim Anzeigen noch einmal geprüft |
| 37 | Behoben. Nach einem Verlust nichts Heiteres, neben einer Notlage nur Passendes |
| 38 | Behoben. „Alte Verletzung“ nur, wenn auf dieser Tour keine dazukam |
| 40 | Behoben. Das Tagebuch endet mit dem eigenen Tod, auch im Lager |
| 44 | Behoben. Der Einstieg kommt nur am Fuß der Kletterei |
| 45 | Behoben, soweit es an Wetter, Uhrzeit, allein oder Verletzung lag. Rest unten |
| 47 | Behoben. Alle Toten in einer Zeile, der Satz mit den Stiefeln nur mit Zelt und ab drei Leuten |
| 48 | Behoben. Genannt wird der Tag des Sturms, sonst heißt es wechselhaft |
| 49 | Gestrichen. Genannt wird der Platz, an dem das Kletterstück beginnt, dort liegt er nach dem Sturz. Ort und Tiefe passen zusammen |
| 50 | Behoben. Heißen zwei gleich, steht überall der ganze Name |
| 53 | Ortsnamen behoben. Von 8.665 ist keiner mehr halb übersetzt. Dass das deutsche Spiel noch halb englisch ist, bleibt wie geplant |
| 56 | Behoben. „Weniger als eine Stunde“ |
| 59 | Behoben. Kein doppelter Name, kein großer Anfang mitten im Satz |
| 61 | Behoben. Durst stand schon da, jetzt auch Höhenkrankheit ab mittlerer Stufe |
| 62 | Behoben. Vormittags heißt es „Hier rasten bis morgen früh“ |
| 63 | Behoben. „Von hier ging es nicht weiter“ zählt nicht mehr als Entscheidung |
| 103 | Behoben. Der Name steht dabei |
| 108 | Ereignisse und Antworten vom Anmarsch zeigt der World Mode schon. Neu ist die Zeile „Nächster Tag“ auf der Reiseseite |

**Nur Wortlaut, bleibt für TEXTE:**

- `karriere_kindheit.t11_wetter_um9_folge`: Aufbruch in der Hitze bei 4 Grad.
- Deutsche Sätze, die noch englisch sind.

## Prüfungen

| Was | Ergebnis |
|---|---|
| Dieselben Touren enden gleich | 96 von 96 gleich, gegen den Stand vor TEXTWERTE. Nach dem Zusammenführen mit FIX-14 B noch einmal gegen den Stand der anderen ohne meine letzte Änderung, wieder 96 von 96 |
| Neue Prüfungen | `TextwerteTests` 12 und `Fix14TexteTests` 8, alle grün. Die 8 zu FIX-14 waren auf dem alten Stand alle rot |
| Betroffene Prüfungen | In Teilen gelaufen, je unter 20 Minuten. Zwei durch diesen Auftrag oder FIX-14 B rot gewordene sind behoben: der halb übersetzte Name „Basislager Rongbuk-Gletscher 1924“ und die Prüfung zum Ödem, die jemanden schon vor dem Aufbruch verletzte |
| Nicht fertig geworden | `SeitenTests`, die letzte Klasse im letzten Teil, brach an der Zeitgrenze ab. Bis dahin war nichts Neues rot |

**Rot geblieben, nicht von diesem Auftrag:**

| Prüfung | Warum |
|---|---|
| `FixTests.K8_Ein_leerer_Hang_ist_ruhig` | Rot schon vor TEXTWERTE, findet auf den neuen Karten keinen leeren Hang am Eiger |
| `BasislagerTests.Ein_kleineres_Ziel` | Rot schon vor TEXTWERTE, findet kein kleineres Ziel |
| `KindheitSeitenTests.Zufaellige_Klicks_jede_zweite_mit_Laden_mittendrin` | Stand schon vorher auf der Liste, auf diesem Rechner fehlen Karten einiger Regionen |
| `SpielstandSeitenTests.Zufaellige_Klicks_mit_Spielstand_verlieren_nie_etwas` | Stand schon vorher auf der Liste, an S6 gemeldet |

## Fragen mit Vorschlag, so eingebaut

| Frage | Vorschlag |
|---|---|
| Wie viel Essen ist weg, wenn im Satz etwas verschüttet wird? | Ein Viertel der Tagesration |
| Was wird erzählt, wenn die eigene Figur murrt, sich weigert oder widerspricht? | Nichts, das hat der Spieler gerade selbst gewählt |
| Ab wann heißt es „auf besseres Wetter warten“? | Ab 8 Stunden, darunter „kurz abwarten“ |
| Sollen hängender Sack, schlechter Stand, verfehlter Griff, müde Unterarme und ein übriger Tag Ereignisse werden? | Vorerst nein, dafür braucht jedes erst eine eigene Regel |

Die Zahlen dazu stehen in `ZAHLEN_OFFEN.md`. Sie gelten nur für Texte und Beschriftungen. Nur das Essen ändert etwas am Berg, sobald TEXTE einen solchen Satz schreibt. Bisher gibt es keinen.

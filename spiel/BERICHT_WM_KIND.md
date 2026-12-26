# Bericht Kindheit als echtes Tutorial (WM-KIND)

Stand 26.12.2026. Auftrag `spiel/AUFTRAG_KINDHEIT.md`, Konzept v452 (P35, P81, P186, P188). Bilder in `spiel/fotos/kindheit/`.

## Was man jetzt spielt

Im Startmenü führt **New career** zu zwei Wegen: mit vier Jahren anfangen oder gleich mit 18. Wer die Kindheit nimmt, baut seinen Jungen mit denselben Seiten wie jeden Kletterer, nur wählt er statt Land und Alter eine der sieben Regionen und einen Ort darin.

| Alter | Was man wirklich tut |
|---|---|
| 7 | Karte drehen, losgehen, Tempo wählen, Pause, essen, trinken, oben sein, heimgehen |
| 9 | Im nächsten Klettergarten anseilen, sichern, klettern, ins Seil fallen, abseilen |
| 11 | Wetterbericht lesen, Aufbruchszeit wählen, das Gewitter kommt, umkehren oder nass werden |
| 12 | Dieselbe Stelle frei und mit Haken, beides nebeneinander, Standplatz, Steinschlag, abseilen |
| 13 | Steigeisen, Seil, der Mentor bricht ein, Flaschenzug, Lawinenhang. Danach der Wochenplan mit den Pfeilen, ab da jederzeit zu ändern |
| 14 | Berg und Route selbst aussuchen, packen, Nacht draußen, Nebel, vorsteigen, Hand verbinden, das Band ist weg und **man zeichnet den Weg auf der Karte neu**. In Kalifornien Säcke nachziehen und eine Nacht in der Wand |
| 15 | Schlafhöhe wählen, Kopfweh erkennen, warten, weiter oder absteigen |
| 15 bis 17 | Eigene Touren mit derselben Planung wie später, so viele man will |
| 16 | Prüfung mit einem der Besten auf einer Route, die einen Punkt schwerer ist als das eigene Können. Vorsteigen (bis zu fünf Versuche) oder ehrlich nein sagen |
| 17 | Erst der leichte hohe Berg, dann das eigentliche Ziel, mit zwei Nächten |
| 18 | Mit dem Mentor eine Wand ansehen, eine neue Linie wählen oder zeichnen und sie im Sommer gehen. Danach der Rückblick |

Was noch nicht dran war, fehlt auf den Seiten. Der Mentor zeigt, was als Nächstes kommt, die Stelle leuchtet. Falsche Antworten sind erlaubt, dann sagt er etwas dazu und man wählt noch einmal. Jede feste Tour lässt sich überspringen.

**Regie.** Auf festen Touren bis 17 ist das Wetter gut, außer die Geschichte will es anders. Niemand stirbt, höchstens eine leichte Verletzung kommt vor. Eigene Touren und die neue Route mit 18 laufen ganz nach den normalen Regeln, dort kann man sterben. Gerechnet wird am Berg überall mit denselben Zahlen wie sonst. Die Eingriffe sind kleine Haken, die ohne Kindheit leer sind.

**Das Gesicht** ist von Anfang an das selbst gewählte, nur als Kind, und wird mit jedem Jahr älter. Mit 18 ist es genau das vom Anfang. Beim Freund ist es genauso. Bart gibt es erst mit 17.

**Speichern** geht jederzeit, auch mitten auf einer Tour. Wer beim Neuzeichnen lädt, steht wieder vor dem Band. Wer beim Bericht lädt, ist wieder in der Geschichte.

**R1 ist behoben:** Wer mit 15 weiter zur Schule geht, fängt mit 18 als Student an und hat das Abitur. Eine Prüfung dafür gibt es.

## Ersetzte Ziele

| Region, Alter | Im Konzept | Jetzt |
|---|---|---|
| Bayern, 7 | Jenner | Schneibstein |
| Bayern, 12 | Fleischbank Nordgrat | Fleischbank, Herrweg |
| Schweiz, 11 | Schwarzhorn bei Grindelwald | Schilthorn |
| Frankreich, 7 | Brévent | Aiguillette des Posettes |
| Frankreich, 11 | Mont Buet | Mont Rogneux |
| Frankreich, 12 | Aiguille de l'Index | Aiguille de l'M |
| Rockies, 7 | Green Mountain | Estes Cone |
| Rockies, 13 | Andrews Glacier | Taylor Peak über den Andrews Glacier |
| Kalifornien, 14 | Royal Arches | Middle Cathedral Rock, Kat Walk |

Der Aletschgletscher geht auf den Kranzberg, das Blaueis über die Blaueisscharte auf den Hochkalter, der Palisade Glacier auf den Mount Sill, die Kreuzberge auf den dritten. Mit 14 stehen je Region zwei bis sechs leichte Ziele zur Wahl (`daten/kindheit.json`, `auswahl_mit_14`), die Wände für die neue Route stehen unter `neue_route`.

## Geprüft

| Was | Ergebnis |
|---|---|
| Alle sieben Regionen von 4 bis 18 mit jeder festen Tour, zwei eigenen Touren und der neuen Route, nur über die Knöpfe der Oberfläche | grün, 150 bis 390 Klicks je Region |
| Liste „Was man danach einmal gemacht hat“ | jeder Punkt wurde mit dem echten Knopf gemacht, auch das Neuzeichnen auf der Karte |
| Alle Ziele, die man mit 14 wählen kann | grün, rund 100 Durchgänge |
| 50 Kindheiten mit zufälligen Klicks, jede zweite mit Laden | grün, 543 mal geladen, kein Abbruch, keine Sackgasse, zwei sind auf einer eigenen Tour gestorben |
| Alles überspringen, gleich mit 18, weiter zur Schule | grün |
| Bilder | Bayern ganz auf Deutsch in 1920 mal 1080, Kalifornien ganz auf Englisch in 1280 mal 720, jede Tour angesehen. Die anderen fünf Regionen sind gespielt, aber nicht einzeln fotografiert |
| Einzelne Tour ohne Kindheit | 14 Touren, 3 Abenteuer, 4 Expeditionen und 20 Zufallstouren mit und ohne meinen Umbau gerechnet, alle Ergebnisse gleich |
| Ein Gesamtlauf am Ende (26.12.2026, Stand 8fe3eda8) | gut 830 Prüfungen grün, 13 rot. Einzeln nachgerechnet sind zwei davon grün, die übrigen elf sind ohne meinen Umbau genauso rot, neun davon rund um Expeditionen und Leute (dort läuft gerade EICHEN-C) und zwei wegen Karten und Dateirechten. Kurz vor Schluss brach der Lauf ab, weil der Speicher nicht reichte (ich hatte nebenher schon nachgerechnet). Die letzten Prüfungen liefen deshalb einzeln und sind hier mitgezählt. |

Beim Ansehen der Bilder und beim Vergleich kamen noch Fehler heraus, alle sind behoben: Der Mentor brach sich mit 13 manchmal das Bein, auf festen Touren gab es Rekorde und Ruhm im Bericht, in Kalifornien fiel er weit über dem Gletscher in die Spalte, ein Bild fehlte, wenn man die Tour mit 14 überspringt, und wer eine einzelne Tour im Bericht lud, landete bei der Auswahl statt im Bericht.

Der dauerhafte Test spielt 14 zufällige Kindheiten statt 50, damit er kurz bleibt. Alle 50 laufen mit `ganze-kindheit --wild --laden 12 --zahl 50`, das dauert rund zehn Minuten.

## Offene Fragen, mit Vorschlag

1. **Eigene Touren im Jahr:** Selbst planen kann man bis 50 Tage im Jahr, das ist die Spalte „Alles fürs Klettern". Den Rest rechnet wie bisher die Frage, wie oft und wie schwer. Vorschlag: so lassen.
2. **Zeit für eigene Touren:** bis 125 km zwei Tage, darüber einer, im Juli und August zwei Wochen. Zwei Wochen sind eine Annahme.
3. **Gleich mit 18:** Die Kindheit läuft dann von selbst und ohne schlimme Folgen ab. Die neue Route und den Rückblick bekommt man auch.
4. **Tod mit 15 bis 18:** Man fängt neu an, wie im Konzept. In der Kindheit ist Speichern und Laden trotzdem immer frei. Vorschlag: so lassen, es ist das Tutorial.
5. **Die Stimmungstexte der echten Szenen gibt es nur auf Englisch.** Auf festen Touren sieht man sie nicht, dort ist alles in beiden Sprachen da. Auf eigenen Touren und mit 18 stehen sie im deutschen Spiel auf Englisch, so wie im Prototyp auch.
6. **Riss mit Haken in Kalifornien mit 13:** Das Konzept hat dort im Frühling eine eigene Tour am Tahquitz. Frei und mit Haken lernt man in jeder Region mit 12, deshalb gibt es sie nicht extra.
7. **Der Freund im Wochenplan:** Einzutragen, dass er mittrainiert, geht noch nicht. Er übt wie bisher von selbst.

## Für die, die daran weiterbauen

- Die Touren stehen in `kern/Karriere/Leute/Kindheit/Lehrplan.cs`, eine Zeile je Sache, die man lernt. Texte in `texte/karriere_kindheit.*`, der Schlüssel ist immer Tour, Lektion, Antwort.
- Ablauf in `Lehrtour.cs`, Haken am Berg in `kern/Entscheiden/Regie.cs`, Seiten in `kern/Seiten/Spiel/SpielwerteKindheit.cs`, `SpielwerteEigene.cs` und `SpielwerteSchluss.cs`, Anzeige in `oberflaeche/seiten_kindheit.js`.
- Durchspielen in der Testkonsole: `ganze-kindheit --region Bayern --stark --eigene 2 --zeigen`, mit `--wild --laden 12` klickt es zufällig und lädt mittendrin, mit `--nur 14` geht es nur diese Tour.
- Fotos: `KIND_REGION=0 KIND_AB=14 KIND_BIS=14 KIND_SPRACHE=de python3 spiel/probe_oberflaeche.py --nur kindheit --fotos ORDNER`.
- Wenn World Mode fertig ist, geht es statt zum Rückblick mit `KarriereNachKindheit` weiter. Die Frage nach der ersten neuen Route stellt die Welt dann selbst, die Seite hier fällt weg oder wird dafür benutzt.


## Abnahme durch den Betreuer (26.12.2026)

Alle elf Prüfungen zur Kindheit grün, zwölf Bilder angesehen. Angenommen, alle sieben Fragen wie vorgeschlagen. Zu 5: Die deutschen Texte kommen mit WM7.4. Zu 7: Den Freund im Wochenplan eintragen macht das Thema Seiten.

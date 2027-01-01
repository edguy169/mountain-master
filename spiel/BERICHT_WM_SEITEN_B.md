# Bericht WM-SEITEN Teil B: Zuhause, Fragen, Planung, Reise, zum Berg und zurück, Führungen (Chat WM-ZEIT, 01.01.2027)

## Kurz

- Alle Seiten aus Teil B sind im Spiel und lassen sich über die echten Knöpfe bedienen. Der World Mode bleibt im Menü gesperrt, hinein kommt man nur mit den Proben.
- Man kann eine Tour zuhause planen, hinfahren, hineingehen, mit eigener Ausrüstung packen, auf denselben Seiten wie bei der einzelnen Tour klettern und wieder heimfahren. Dasselbe geht mit einer Expedition samt Anmarsch und Rückmarsch, mit einer Führung und mit einem Team für eine Firma.
- Statt der Zeichnung klebt überall das Foto aus der 3D Ansicht mit der Route.
- Die Seiten rechnen nichts selbst. Ansehen ändert am Spielstand nichts, das prüft eine feste Prüfung.

## Je Seite ein Bild

Alle in `spiel/fotos/wm/`, Englisch in 1920x1080, mit `_de` auf Deutsch in 1280x720.

| Seite | Bild | Was man dort tut |
|---|---|---|
| Zuhause | `zuhause.jpg` | 1 Tag, 1 Woche, bis etwas geschieht, was jetzt ansteht, Woche, nächste Fahrt, Rückblick, Führungen |
| Eine Frage | `frage.jpg` | Antworten oder später. Was die Figur tun würde, steht neben der Antwort |
| Planung | `planung.jpg`, `planung_traum.jpg` | Lebenstraum aussuchen, zwei Jahre im Überblick, geplante Fahrten, Ideen, andere Ziele |
| Tour planen | `tour_planen.jpg`, `tour_auskunft.jpg` | Berg suchen oder Vorschlag nehmen, Route, Monat, Tage, Stil, Partner, Ausrüstung kaufen |
| Routen und neue Linie | `tour_routen.jpg` | Dieselbe 3D Seite wie bei der einzelnen Tour |
| Eine Fahrt | `fahrt.jpg` | Verschieben, Leute fragen, Genehmigung beantragen, Fristen, absagen |
| Reise | `reise.jpg`, `reise_marsch.jpg` | Ankommen, Anmarsch mit Ruhetagen, Rückmarsch, Heimfahrt |
| Weiterziehen | `weiterziehen.jpg` | Zum nächsten Berg, dort bleiben oder heim |
| Packen | `packen.jpg` | Was die Leute wirklich besitzen |
| Am Berg | `am_berg.jpg` | Dieselben Seiten wie bei der einzelnen Tour |
| Führung | `fuehrung.jpg` | Jede Führung spielen oder überspringen, dazu eine Einstellung für alle |
| Für eine Firma führen | `firma.jpg` | Mit Kunden und anderen Führern am Everest, oder es ausgehen lassen |

## Die rote Prüfung vom Anfang

`ResteTests.Wer_dort_bleibt_fehlt_zuhause` war selbst falsch, nicht das Spiel. Nach dem Laden hat sie vergessen, dass der Spieler gefragt werden will. Darum entschied die Figur allein und fuhr nach 110 Tagen heim. Mit der Einstellung stimmt alles: 196 statt 28 Tage weg, die Freundschaft leidet, wie sie soll.

## Anfragen

Erledigt sind 1, 19, 36, 64, 76, 77, 79, 85 und aus 42 die Führungen. Neu sind 113 bis 116.

## Was im Kern geändert ist

Nur was die Seiten brauchen, die Liste steht in `BRUECKE.md` unter den Absprachen.

## Nebenbei gefunden

- **Verhungern beim Vorspulen.** „Bis etwas geschieht“ hielt bei knappem Essen nur einmal an. Danach konnte ein ganzes Team in einem Klick verhungern, auch in der einzelnen Tour. Jetzt hält es ohne Essen jeden Tag an.
- **Verdurstet in Lager 1.** In einer Probe für eine Firma starben sechs Leute am selben Morgen, weil das Gas im Lager zu Ende war. Gedrückt hat ein Zufallsspieler. Anfrage 116 an S4e.
- **Zwei Namen für dieselbe Route.** Am Matterhorn stand zuhause „Schmidinger Route“ und am Berg „Schmid Route“. Jetzt gilt überall der Name von der Karte.

## Fragen mit Vorschlag

1. **Den nächsten Berg vor Ort selbst aussuchen?** Heute schlägt die Figur einen vor. Vorschlag: später eine kleine Liste mit Bergen in der Nähe (Anfrage 113).
2. **Ein Kunde stirbt auf einer Führung.** Zurzeit hat das keine Folgen für den Bergführer. Vorschlag: Der Ruf leidet, und für eine Weile kommen weniger Kunden. Zahlen gibt es dafür noch keine (Anfrage 115).
3. **Ansehen für übersprungene Führungen.** Gespielte zählen, übersprungene noch nicht. Vorschlag: gleich behandeln, so steht es auch im Konzept (Anfrage 114).
4. **Team einer Firma.** Kunden und Führer kommen aus der Tabelle für den Everest, auch an anderen Bergen. Vorschlag: so lassen.

## Was noch fehlt und zu anderen Teilen gehört

- Wochenplan ändern, Post, Arbeit und Geld, Wohnung, Familie: Teil D.
- Am Berg gehen Fragen erst im Lager auf, nicht mitten in der Wand. Das ist Absicht.

## Geprüft

- Jede Seite im Browser über die echten Knöpfe bedient, in 1280x720 und 1920x1080, auf Deutsch und Englisch. Nichts abgeschnitten, keine Fehler. Ganze Wege: eine Tour, eine Expedition, eine Führung, eine Fahrt für eine Firma.
- Ein Gesamtlauf aller Prüfungen. Er brach einmal wegen Speichermangel ab, der Rest lief danach weiter, es wurde nichts ausgelassen. Was rot war, ist einzeln nachgeprüft.
- Rot bleiben drei Prüfungen, die nicht aus dieser Arbeit kommen:
  - `AbenteuertexteTests.In_jeder_Gegend_passen_mindestens_zwei`, zwei fehlende Sätze, liegt beim Textchat.
  - `SeitenTests.Tausende_zufaellige_Klicks`, Team würfeln dauert zu lange, von S4e gemeldet.
  - `MengenTests.Speicher_Spielstand_und_Zeit`, auf diesem Rechner 6 statt 5 Sekunden, auf dem Stand vor dieser Arbeit genauso.

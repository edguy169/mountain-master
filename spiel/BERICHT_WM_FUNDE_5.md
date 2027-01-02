# Bericht WM-LÜCKEN Teil D und WM-FUNDE Teil 5 (Chat S4c, 02.01.2027)

Abenteuer und Firmen im World Mode. Auftrag `spiel/AUFTRAG_WM_LUECKEN.md` Teil D und `spiel/AUFTRAG_WM_FUNDE.md` Zeile 5.

## Ergebnis je Nummer

| Nummer | Ergebnis | Was jetzt im Spiel passiert |
|---|---|---|
| F31 Abenteuer im World Mode | **behoben** | Alle 20 Abenteuer stehen in der Karriere. Man kann davon träumen, sie planen, Partner fragen, hinreisen, bezahlen, sie erleben und danach Ruhm und einen Eintrag im Tourenbuch bekommen. Unterwegs läuft das Abenteuer aus dem Prototyp |
| F31, andere Kletterer | **behoben** | Sie träumen davon, planen, suchen Partner und gehen nach denselben Regeln wie der Spieler. Die Zeitung hat eigene Sätze dafür |
| F10 Firmen an weiteren Bergen | **behoben** | Ab 2010 auch am Lhotse, Manaslu und an der Ama Dablam, ab 2015 am K2, am Broad Peak und an Kangchenjunga, Makalu, Dhaulagiri und Annapurna |
| F10, was schon da war | **war schon behoben** | Firmen am Everest und Cho Oyu, echter Bergführer als Leiter, Angebot im Januar, Lohn, die Firma zahlt Reise und Genehmigung, Ablehnen schadet nicht, man lernt den Leiter am selben Berg kennen |
| F10, als Gast mitgehen | **gestrichen** | Im Konzept steht ausdrücklich, dass man sich dort nicht einkaufen kann und Kunden namenlos sind |
| K B3 Gefahr bei Abenteuern | **behoben** | Zählt jetzt, was jemand selbst kann. Grönland ist für einen Erfahrenen harmlos und für einen Anfänger zu gefährlich, der sagt dann ab |
| K B29 Keine Abenteuer in der Karriere | **behoben** | Siehe F31. Reicht das Können für den Traum noch nicht, kommt erst ein kleineres Abenteuer |
| Zelt (EICHEN-P, Frage 4) | **eingebaut** | Ein Zelt auf einer Tour ohne Lager kostet jeden so viel wie ein Schlafplatz im Lager (1963 sind das 125 M). Der Preis steht beim Packen. Bezahlt wird er nach der Tour. Wer von Staat, Firma oder Expedition bezahlt wird, zahlt nichts |

## Wer zahlt, entscheidet

Das gilt auch hier für alle gleich. Abenteuer laufen über dieselbe Kasse wie jede andere Fahrt. Kamele zahlt die gemeinsame Kasse. Bei Firmen zahlt die Firma.

## Geprüft

- Neue feste Prüfungen in `kern.tests/Karriere/AbenteuerWeltTests.cs`, `kern.tests/Karriere/Expeditionen/FirmenWegeTests.cs` und zwei in `KarriereWegTests` (Planen und ein ganzes Abenteuer über die Knöpfe).
- Probelauf mit 400 Leuten von 1963 bis 1990: 68 Abenteuer geplant, 19 davon abgesagt, meist weil zu wenige mitkamen.
- Mitten im Abenteuer gespeichert und geladen geht es genauso weiter.
- Betroffene Prüfungen laufen, darunter Geld, gleiche Welt für alle, Seiten der Karriere, Haushalt, Reisen, Chronik, Vereine, Andrang am Berg und alte Spielstände. Alle in Ordnung bis auf die zwei unten.
- Neu geprüft: Gehen andere zum Südpol, zum Nordpol oder durch die Antarktis, steht es danach beim Spieler in der Zeitung.
- **Rot und nicht aus diesem Auftrag:**
  - `EverestTeamsTests.Ab_1995_richten_Firmen_den_Weg_her`: 2005 haben nur 32 von 39 Kletterstellen am Everest ein Seil der Firmen. Das war vor meinen Änderungen genauso, bei S4e gemeldet.
  - Drei aus `SpielstandSeitenTests`: Zwei erkennen umgeschriebene Sätze nicht, eine beschwert sich über langsames Laden, während zwei große Läufe gleichzeitig liefen. Bei 5H gemeldet.
- Nebenbei gerichtet: Die Prüfung zum Zelt suchte noch den alten Namen der Cassin Ridge. Die Prüfungen für eine Firmenfahrt und für ein eigenes Team bei einer großen Expedition blieben auf der Seite hängen, auf der man morgens die Aufgaben verteilt, wenn eine Aufgabe gesperrt ist. Beide laufen wieder durch.

## Fragen, jeweils mit Vorschlag

Alles ist so eingebaut wie vorgeschlagen und im Code als Annahme markiert, wenn nichts anderes dasteht.

| Nr. | Worum es geht | Vorschlag |
|---|---|---|
| 1 | Unterwegs Nachschub bestellen kostet in der Karriere noch nichts | **Noch nicht eingebaut.** Je Ort ein Flug mit dem Kleinflugzeug, den Preis gibt es schon |
| 2 | Die Reise zum Nordpol kostet nur rund 700 M, weil im Konzept kein Preis steht | **Noch nicht geändert.** Zu den offenen Zahlen legen |
| 3 | Mit wie vielen Leuten andere losziehen | Zu zweit |
| 4 | Wer Lust auf ein Abenteuer hat | Leute in Halbrente, Abenteuerlustige und wer davon träumt |
| 5 | Wem gehören die Kamele | Allen zusammen. Was übrig ist, wird am Ende verkauft. Wer gerettet wird, lässt sie zurück |
| 6 | Was man dabei lernt | Orientierung, je schwerer das Abenteuer, desto mehr |
| 7 | Wie viele Firmen es vor 2020 an den neuen Bergen gibt | Von Anfang an so viele wie 2020, denn das Konzept nennt nur diese Zahl. Bei „1 bis 2“ wechselt es jedes Jahr |
| 8 | Wann die Firmen an den neuen Bergen da sind | K2 und Broad Peak im Sommer, die übrigen in Nepal im Frühjahr |
| 9 | Von welchem Berg das Angebot im Herbst kommt | Zufällig, wo mehr Firmen sind, öfter |
| 10 | Im alten Text standen 21 Abenteuer, im Spiel gibt es 20 | Der Text sagt jetzt 20 |

## Für andere

- Was Hochträger, Gäste und Führer am Berg tun, baut S4e. Die neuen Wege der Firmen hatte er zur selben Zeit eingetragen, es gibt sie nur einmal. Abgesprochen in `spiel/BRUECKE.md`.
- Im Dschungel am Amazonas kommt ein Satz vom Sand. Das ist bei TEXTE gemeldet.

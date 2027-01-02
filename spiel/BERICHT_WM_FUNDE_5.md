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

---

# Nachtrag NACHSCHUB (Chat S4c, 02.01.2027)

Frage 1 von oben ist eingebaut. Frage 2, die Reise zum Nordpol, steht in `spiel/ZAHLEN_OFFEN.md`.

## Ergebnis je Punkt

| Punkt | Ergebnis | Was jetzt im Spiel passiert |
|---|---|---|
| 1 Nachschub kostet | **gebaut** | Auf dem Eis fliegt je Ort ein Kleinflugzeug, 1963 für 500 M, 2020 für 300 M. In Wüste und Dschungel kauft man das Essen unterwegs, 2 M je Person und Tag, derselbe Preis wie auf jeder Tour |
| 2 Preis beim Planen | **gebaut** | Beim Planen steht eine Zeile „Nachschub“ mit Flügen und Preis. Man kann ihn dort weglassen und bis zum Zahltag auf der Seite der Fahrt noch ändern. Der Betrag zählt in die gemeinsame Kasse. Fehlt das Geld, steht es da, auch wenn es ohne Nachschub reichen würde |
| 2 beim Packen | **gebaut** | An jedem Ort steht der Preis. Wer sich umentscheidet, zahlt den Unterschied oder bekommt ihn zurück. Reicht das Geld nicht, steht es da, und man kommt so nicht los |
| 3 Andere Kletterer | **gebaut** | Sie zahlen dasselbe. Fehlt jemandem das Geld, lassen sie die Flüge weg und sind dafür länger unterwegs. Reicht es auch dann nicht, läuft es wie bei jeder Fahrt |
| 4 Ganz durchgespielt | **gemacht** | Grönland längs mit einem Flug und der Amazonas zu Fuß mit Einkaufen in den Dörfern, beide bis nach Hause, unterwegs mehrmals gespeichert und geladen |

Ohne Nachschub dauert es länger: Grönland längs 127 statt 107 Tage, die Antarktis 173 statt 149. Das sagt die Seite sofort an.

## Was beim Durchspielen falsch aussah und behoben ist

- Im Dschungel zogen sie bei Hitze mitten in der Nacht los. Jetzt gehen sie, sobald es hell ist. In 48 Läufen kamen vorher wie nachher 44 an, niemand starb.
- In den Dörfern tauschte man auf Englisch alle paar Wochen sein zweites Messer. Jetzt kauft man.
- Beim Planen stand „Erstbesteigung“ und „Zeit am Berg“, obwohl es keinen Berg gibt. Jetzt „Zum ersten Mal geschafft“ und „Unterwegs“.
- Der Knopf zum Merken einer Route ist bei Abenteuern weg, und der leere Papierstreifen ohne Foto auch.
- „An Grönland längs“ heißt jetzt „auf der Tour Grönland längs“, und man ist in der Ténéré, nicht an ihr.

## Geprüft

- Vier neue feste Prüfungen: was es kostet und wer verzichtet, das Planen über die Knöpfe, und die beiden ganzen Abenteuer.
- Die Seiten zum Planen, zur Fahrt, zur Ankunft und zum Packen auf Deutsch im Browser angesehen (`probe_oberflaeche.py --nur karriere_nachschub`).
- Probelauf mit 400 Leuten von 1963 bis 1990, mit den neuen Kosten: 76 Abenteuer geplant, 26 davon abgesagt. Ohne die Kosten waren es im letzten Bericht 68 und 19, es ziehen also weiter Leute los.
- Betroffene Prüfungen laufen, darunter Abenteuer, Geld, Geldgeber, Planen, Reisen, Seiten der Karriere, ganze Expeditionen und alte Spielstände.
- **Rot und nicht aus diesem Auftrag:** zwei aus `Funde3Tests` (`OF2_OF3` und `OF14_OF34`), sie suchen Sätze, die TEXTE umgeschrieben hat. Bei 5H gemeldet.
- Alte Spielstände laden weiter. Wer dort schon ein Abenteuer bezahlt hat, zahlt nichts nach.
- Nebenbei gerichtet: Die Prüfung `Ansehen_aendert_nichts` suchte noch einen Knopf, den es am Berg nicht mehr gibt.

## Fragen, jeweils mit Vorschlag

Alles ist so eingebaut wie vorgeschlagen und steht in `spiel/ZAHLEN_OFFEN.md`.

| Nr. | Worum es geht | Vorschlag |
|---|---|---|
| 1 | Wer bestellt Nachschub? In Alaska kämen sie mit und ohne nach 13 Tagen an, die zwei Flüge würden aber 1.000 M kosten | Von sich aus bestellt nur, wer dadurch früher ankommt. Der Spieler darf trotzdem |
| 2 | Wo wird geflogen und wo gekauft? | Auf dem Eis geflogen. In Wüste, Dschungel und im Grand Canyon gibt es Leute, dort kauft man |
| 3 | Wann zahlt man in den Dörfern? | Das Essen für die geplanten Tage zahlt die Kasse vorher. Abgerechnet wird am Ende: Mehr kostet nach, für nicht gekaufte Tage gibt es Geld zurück |
| 4 | Was passiert mit den Flügen, wenn man nach dem Zahltag absagt? | Das Geld ist weg, wie bei Fracht und Genehmigung |

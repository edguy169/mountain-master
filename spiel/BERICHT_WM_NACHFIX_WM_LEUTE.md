# Bericht WM-NACHFIX, Leiten und Leute (Chat WM-LEUTE, 02.01.2027)

## Kurz

Alle acht Funde sind behoben. Schwere A war keiner dabei. Ein neuer Fehler kam beim Prüfen dazu und ist auch behoben.

| Fund | Schwere | Ergebnis | Was jetzt gilt |
|---|---|---|---|
| 5E N4 | B | behoben | Führst du für eine Firma, regelt sie alles. Keine Fragen mehr zu Stil, Kosten, Leuten, Fracht oder Genehmigung. Auf der Fahrtseite steht, was die Firma zahlt und was du verdienst. Absagen ohne guten Grund hat Folgen, und die stehen vorher da |
| 5I N3 | B | behoben | Fehlendes Essen zählt je Kopf, wie auf dem Rucksack daneben. Nach einem Tod oder einer Rückkehr zählt, was die anderen wirklich noch haben |
| 5E C28 | C | behoben | Wer auf einer geheimen Tour dabei war, schweigt auch nach der Rückkehr und am 1. Januar. Ist die Tour bekannt, sagt er es |
| 5E C21 | C | behoben | Große Leiter sehen sich eine neue Linie jetzt zu viert an, bevor sie mit der großen Expedition kommen, Vereine und Staat ebenso. Kleine Gruppen fahren gleich hin, wie im Konzept. Im Probelauf bis 1968 gab es fünf solche Fahrten, vorher keine |
| 5E N12 | C | behoben | Wen du von seiner Seite aus einlädst, der steht beim Planen immer da, mit Antwort und Grund, und lässt sich wieder streichen |
| 5B N4 | C | behoben | Auf dem Knopf steht der Name des Gastes |
| 5I N24 | C | behoben | Auf der Weltkarte stehen Knöpfe und Legende untereinander, nichts verdeckt sich mehr. Im Browser angesehen, deutsch und englisch, groß und klein |
| 5I N42 | C | behoben | Bei den Anteilen steht dieselbe Summe wie darunter, der Anteil heißt „rund“, wenn er aufgerundet ist |

## Dazu gefunden und behoben

- **Firmenführer galten als Alleingänger.** Wer 1996 ein Team von Kunden auf den Everest führte, bekam die Erstbegehung allein angerechnet, mit rund 51.000 Ansehen. Jetzt zählt es wie eine große Expedition mit Trägern und Flaschen, rund 400. Das betraf auch alle anderen Kletterer.

## Zu entscheiden (gebaut ist jeweils der Vorschlag)

1. **Was Absagen bei einer Firma kostet.** Das Konzept sagt nur, dass Ablehnen nicht schadet. Zum Absagen nach der Zusage steht dort nichts. Vorschlag: Es zählt wie beim Verein als schlechte Tour, und im nächsten Januar fragt ihn keine Firma.
2. **Was man nach dem Erkunden weiß.** Vorschlag: Vom Fuß der Wand bleibt so viel verdeckt wie auf einem gekauften Bild. Wer beides hat, weiß fast alles.

## Geprüft

- Neun neue Prüfungen in `NachfixLeuteTests`, alle grün. Die Firmenfahrt ist über die echte Seite geprüft, die Weltkarte im Browser.
- Eine Karriere von 1963 bis 1985 mit 44 Mal Laden, ohne Absturz.
- Grün sind auch die Prüfungen zu Einladung, Aufstellung, Genehmigung, Staat, Vereinen, Firmen, Beziehungen, Texten und Seiten. Eine suchte nur einen alten Wortlaut und ist angepasst.
- Rot war schon vorher und ist nicht von hier: `KarriereWegTests.Eine_Firmenfahrt_mit_Kunden_auf_der_Karte` (der Stau am Basislager fehlt nach dem Laden, steht schon bei 5H).

# Prüfer 3, Übergänge im World Mode (Kern), Stand 01.01.2027

## Für den Auftraggeber in einfachen Worten

Geprüft habe ich, ob beim Wechsel von einer Lage in die nächste alles mitkommt. Gefunden sind acht Fehler. Am Spiel ist nichts geändert.

Das Wichtigste zuerst.

1. **Absturz.** Wird eine selbst geleitete Expedition mit zu wenigen Leuten nach vorn verlegt, stürzt das Spiel Wochen später ab. Heute bietet das Spiel selbst nur das Verlegen nach hinten an. Der Fehler trifft also erst, sobald eine Seite das Vorverlegen erlaubt.
2. **Neuer Leiter, keine Genehmigung.** Fällt vor der Abreise der Leiter aus, fährt die Expedition manchmal ohne die nötige Genehmigung los, und nichts passiert.
3. **Du übernimmst die Leitung und hörst nichts mehr.** Keine Erinnerungen und keine Nachfrage, wenn Leute fehlen.
4. **Umzug.** Eine schon geplante Fahrt rechnet weiter mit der Anreise vom alten Wohnort, etwa 32 Tage statt 2.
5. **Verschobene Fahrt.** Der Urlaub bleibt am alten Datum gebucht.
6. **Nach dem Aufhören** kann man eine alte Anfrage noch annehmen und steht wieder als Leiter in einer Tour. Am Abreisetag wird man still gestrichen.
7. **Anfragen von Toten** bleiben offen.
8. **Toter Organisator** bleibt Organisator.

In Ordnung waren in meinen Proben Speichern und Laden, der Übergang zum Berg und zurück, das Weiterspielen mit neuer Figur oder mit dem Kind und doppelte Nummern.

Entscheiden musst du nichts. Zwei Fragen mit Vorschlag stehen ganz unten.

## Funde nach Schwere

Werkzeug bauen mit `cd spiel/redwm/p3/pruef && dotnet build -c Release`. Aufruf immer `MM_KARTEN=<Karten> dotnet bin/Release/net10.0/pruef.dll <Befehl> --repo <Ordner>`. Ein Teil der Proben stellt die Lage von Hand her (Tod, Ausfall, Geburt).

### Fund 1. Art 3 und 4, Schwere A. Absturz durch alte Erinnerung

- Erlebnis: Das Spiel bricht mit „Die Frist ist schon vorbei“ ab.
- Nachstellen: `frist --zahl 20 --raus 1 --erst-spaeter 500 --tage 400`. Auch im Zufallsspiel aufgetreten (`laden --zahl 8` ohne `--nur-spaeter`).
- Erwartet: Nach dem Verlegen gelten nur die neuen Erinnerungen. Bekommen: 20 von 20 Abstürze. Gegenprobe ohne Vorverlegen und mit kleinem Vorziehen (500 auf 490 Tage) 0 von 20.
- Ursache: `Expeditionen/Fristen.cs`. Beim Verschieben werden neue Erinnerungen angelegt, die alten bleiben. `Erinnert` fängt nur den Fall „inzwischen später“ ab und stellt sonst eine Frage mit einer Frist in der Vergangenheit.
- Reichweite: Kein heutiger Spielweg verlegt nach vorn, nur `K.Fahrten.Verschiebe` (der Eingang, den die Seiten benutzen können). Bei 36 Speicherpunkten mit Verlegen nur nach hinten kein Absturz.
- Wo noch: `FrageMaterial` rechnet genauso. Dort habe ich keinen Absturz ausgelöst (Verdacht).
- Vorschlag: Beim Verschieben die alten Erinnerungen streichen.

### Fund 2. Art 3, Schwere B. Expedition fährt nach Leiterwechsel ohne Genehmigung los

- Erlebnis: Eine Expedition, für die eine Genehmigung nötig ist, fährt ohne sie und nicht heimlich los. Keine Absage, keine Strafe.
- Nachstellen: `ohr --ab 1 --zahl 1 --bis 1979 --je 8 --nur-spaeter 1 --fahrt 5555`. Beim Planen braucht Leiter 51 für den Shivling keine Genehmigung, vier Wochen später leitet 99, jetzt wäre eine nötig, am 17.04.1978 fährt sie trotzdem.
- Erwartet: Mit dem neuen Leiter wird neu geprüft, ohne Genehmigung keine Abreise. Bekommen: 4 solche Abreisen bei rund 1900 Expeditionsabreisen (Saaten 1, 5, 104). Bei allen neu nachgeprüften (104, 5) hatte der Leiter gewechselt.
- Ursache: `Expeditionen/Genehmigungen.cs`, die Prüfung vor Abreise wird nur bei `FahrtGeplant` und `FahrtVerschoben` vorgemerkt. `Fahrten.Heraus` meldet einen neuen Leiter niemandem.
- Wo noch: gleiche Ursache wie Fund 3. Auch eine Einladung hängt am Leiter (nicht nachgestellt, Verdacht). Wechsel des Ziels vor der Abreise habe ich nicht eigens geprüft.
- Vorschlag: Die Fahrt meldet „Leiter gewechselt“, darauf hören Genehmigung und Erinnerungen.

### Fund 3. Art 3, Schwere B. Nach Übernahme der Leitung keine Erinnerungen

- Erlebnis: Der Leiter fällt aus, du leitest. Es kommt keine Frage bei zu wenigen Leuten, fast nie die Materialfrage und kaum ein Halt vor Fristen.
- Nachstellen: `nachfolge --zahl 20`.
- Erwartet: wie bei eigener Leitung. Bekommen: eigene Leitung 20 von 20 mit Frage nach fehlenden Leuten, 20 Materialfragen, 41 Halte. Nach Übernahme 0, 1 und 2.
- Ursache: Erinnerungen entstehen nur beim Aufstellen und Verschieben (`Fristen.cs`, `FristenFuer`), ein Leiterwechsel ruft das nicht auf.
- Wo noch: jeder Weg, auf dem der Spieler erst später Leiter wird.
- Vorschlag: wie Fund 2.

### Fund 4. Art 3, Schwere B. Umzug ändert die Anreise geplanter Fahrten nicht

- Erlebnis: Von Delhi nach San Francisco gezogen, die geplante Fahrt zum Half Dome rechnet weiter 32 Tage Anreise, neu geplant wären es 2.
- Nachstellen: `umzug`.
- Erwartet: neuer Weg. Bekommen: 7 von 7 Fahrten behalten die alten Tage. Urlaub und Heimkehr hängen daran.
- Ursache: Die Reisetage werden beim Planen, Verschieben und Leiterwechsel gerechnet (`Geruest/Fahrten.cs`), bei `Umgezogen` nicht.
- Wo noch: Expeditionen rechnen mit derselben Stelle (nicht eigens nachgestellt).
- Vorschlag: Bei Umzug des Leiters geplante Fahrten neu rechnen, wenn alle dann noch Zeit haben.

### Fund 5. Art 3, Schwere B. Urlaub bleibt nach Verschieben am alten Datum

- Erlebnis: Fahrt um ein Jahr verschoben, die alten Wochen gelten weiter als frei.
- Nachstellen: `urlaub --zahl 30`.
- Erwartet: alter Urlaub zurück. Bekommen: 22 von 22 bleiben die alten Tage frei, 14 von 22 fehlen sie im Urlaubsrest. Gegenprobe Absage 0 von 22.
- Ursache: `Geld/GeldUrlaub.cs` hört `FahrtVerschoben` nicht, erst bei Abfahrt wird umgebucht.
- Wo noch: „ein Jahr später“ aus dem Spiel selbst und der spätere Termin bei der Genehmigung gehen denselben Weg.
- Vorschlag: Beim Verschieben neu buchen.

### Fund 6. Art 14, Schwere C. Alte Anfragen nach dem Aufhören

- Erlebnis: Nach dem Aufhören steht noch eine Anfrage zu einer Tour da. Nimmt man sie an, ist man wieder Leiter einer geplanten Fahrt, bekommt Fragen dazu und wird am Abreisetag ohne Wort gestrichen, die anderen fahren.
- Nachstellen: `ende --ab 5 --zahl 12`.
- Erwartet: Die Anfrage verschwindet. Bekommen: in 6 von 10 Fällen offene Tourfrage und danach wieder eine Fahrt. Ohne Antwort passiert nichts (`--ohne 1`).
- Ursache: Beim Aufhören (`Ruhm/RuhmRueckblick.cs`) werden offene Fragen nicht zurückgezogen.
- Wo noch: offen blieben auch `beziehungen/fuersprache` und `expeditionen/gegenangebot`. Siehe Fund 7.
- Vorschlag: Beim Aufhören Fragen zu Fahrten zurückziehen.

### Fund 7. Art 14, Schwere C. Anfragen von Toten bleiben offen

- Erlebnis: Eine Frage steht weiter da, obwohl der Fragende gestorben ist.
- Nachstellen: `tote --zahl 8 --nur-spaeter 1`.
- Erwartet: Die Frage verschwindet. Bekommen: 6 Fragen bei 61 erzwungenen Todesfällen (`beziehungen/mitbringen`, `expeditionen/gegenangebot`).
- Ursache: Beim Tod werden Fragen mit diesem Absender nicht entfernt.
- Wirkung bei Annahme: Das Gegenangebot wird abgefangen. Beim Mitbringen käme der Freund laut Code noch dazu (Verdacht).
- Vorschlag: gemeinsam mit Fund 6 in der Fragenverwaltung.

### Fund 8. Art 14, Schwere C. Toter Organisator

- Erlebnis: Die Expedition wird weiter von einem Toten organisiert, auch am Berg.
- Nachstellen: `orga --zahl 4 --bis 1968`.
- Erwartet: ein neuer oder der Leiter. Bekommen: 30 von 30 bleiben beim Toten, 14 davon gingen so an den Berg.
- Ursache: `Expeditionen/Vereine.cs` gibt beim Tod Ämter ab, das Feld in der Expedition bleibt.
- Wo noch: Ein Organisator, der aufhört, läuft durch dieselbe Stelle (nicht nachgestellt, Verdacht).
- Vorschlag: Beim Tod die Aufgabe weitergeben.

## Je Art eine Zeile

| Art | Gefunden | Versucht und Zahl der Fälle |
|---|---|---|
| 3 halber Übergang | Funde 1 bis 5 | `frist` 20, `nachfolge` 40, `umzug` 7, `urlaub` 22, Ereignisprobe `ohr` 10 Karrieren |
| 4 seltene Kombination | Fund 1 | Zufallsspiel, Sonderfälle am Berg 12, Kind als Nachfolger 6, Aufhören mit offenen Fragen 10 |
| 14 Entferntes taucht wieder auf | Funde 6, 7, 8 | 61 erzwungene Tode, 10 Nachfolgen mit neuer Figur, 6 mit Kind, Nachschau über Jahre |
| 15 letzter Eintrag, Summen, Kennungen | nichts | Post, Verträge, Vermarktung und Personen ohne doppelte Nummer, Buchungen gegen Kontostand an rund 25.000 Spielertagen gleich |
| 28 nach dem Laden anders | nichts | `laden --zahl 8 --nur-spaeter 1` und mit `--ab 20`, 69 Speicherpunkte sofort und bis 20 Wochen gleich, dazu Laden am Berg 2 |

## Liste der Übergänge

Zahlen aus `ohr` sind die Summe über die Karrieren mit den Saaten 2, 4, 5 und 101 bis 106 bis höchstens 1985.

| Übergang | Muss mitwandern | Ergebnis |
|---|---|---|
| losfahren, heimkommen | Leute, Urlaub, Geld, Genehmigung, Material | 65.942 Rückkehren vom Berg ohne Absturz, Genehmigung siehe Fund 2 |
| dort bleiben | Person, Heimkehr | 3392 Fälle nach zwei Jahren nachgesehen, keiner hängt |
| verschieben | Erinnerungen, Urlaub, Genehmigung | Funde 1 und 5 |
| absagen, platzen | Urlaub, Geld, Plätze | Absage gibt Urlaub zurück (22 von 22) |
| Leiter fällt aus | Leitung, Genehmigung, Erinnerungen, Reisetage | Funde 2 und 3 |
| umziehen | Partner, Wohnung, geplante Fahrten | Fund 4, sonst 439 Umzüge ohne Auffälligkeit |
| Beruf wechseln | Lohn, Urlaub | 2167 Wechsel ohne Absturz, Geldsummen gleich, keine eigene Probe zum Urlaubsanspruch |
| Vertrag endet | Zahlungen | 1150 Enden, kein beendeter Vertrag lief weiter |
| zusammenziehen, heiraten, trennen | Partner beidseitig, Haushalt | 696 Heiraten, 138 Trennungen, nie einseitig |
| Kind | Elternteile, Nachfolge | 1278 Geburten, Weiterspielen mit Kind 6 von 6 sauber |
| Partner, Freund, Mentor stirbt | Listen, Post, Fragen, Fahrten | Fund 7, sonst sauber (61 Fälle) |
| Organisator stirbt | Aufgabe | Fund 8 |
| verletzt | Teilnahme | Verletzte fallen bei Abfahrt raus, keine Auffälligkeit |
| vermisst, gefunden | Person, Chronik | 57 Funde ohne Absturz, keine eigene Probe auf die Chronik |
| aufhören | Fahrten, Ämter, Fragen | Fund 6 |
| Comeback | Klettern wieder erlaubt | 16 bei anderen Leuten ohne Auffälligkeit, für den Spieler selbst keinen Eingang gefunden |
| eigener Tod, neue Figur | nichts vom Alten | 10 von 10 sauber |
| weiter mit dem Kind | Erbe, keine alten Fragen | 6 von 6 sauber |
| Genehmigung verfällt, Land schließt | keine Abreise ohne | nur die Fälle aus Fund 2 |
| Erdbeben | Tote, Vermisste | 878 Beben, kein Toter lebt weiter |
| zum Berg und zurück | Verletzung, Tod, Beziehung, Stand | `naht` 12 Sonderfälle sauber, vorhandene Prüfungen `tests --filter BergTests` 9 von 9, ferne Touren in allen Läufen ohne Auffälligkeit |

## Verdacht, Grenzen, für andere

- Verdacht. Kommt der Spieler verspätet heim, wird er aus der nächsten Fahrt gestrichen. Eine Meldung dazu habe ich im Code nicht gefunden.
- Für Prüfer 4, nicht untersucht. In den Läufen geht das Konto des Spielers oft ins Minus (bis etwa 3300 M schon 1963).
- Grenzen. Die langen Läufe enden 1985 oder beim Tod, nicht 2000. Eigene Expeditionen auf der Karte sind nicht gebaut und nicht geprüft. Alle Zahlen sind aus einer Welt mit 100 bis 200 Leuten.

## Fragen mit Vorschlag

1. Soll das Spiel das Vorverlegen einer Fahrt überhaupt erlauben? Vorschlag, ja, dann Fund 1 beheben. Wenn nein, den Eingang nur nach hinten zulassen.
2. Soll es für den Spieler nach dem Aufhören ein Comeback geben? Vorschlag, erst im Konzept nachsehen, ich habe es dort nicht geprüft.

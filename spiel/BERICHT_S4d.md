# Bericht S4d, andere Teams

Stand 24.12.2026. Auftrag und Nachtrag in `spiel/AUFTRAG_S4_2.md`, Konzept v449 (P80, P91, P93, P104, P115, P116, P118, P119, P122, P140, P163, P165, P166, P169, P170, P180, P285, P328, P340).

## Kurz gesagt

Der Spieler ist nicht mehr allein am Berg. Alle Teams klettern nach denselben Regeln wie er, auf einer gemeinsamen Uhr. Alles ist hochgeladen.

Der eine Gesamtlauf hatte 470 Prüfungen, 468 in Ordnung und 2 rot (knapp 9 Minuten, unter Linux). Bei einer fehlte ein Text von mir, der ist nachgetragen. Die andere kam von einem Text der Szenen und ist mit dem neuesten Stand grün. Danach kamen volle Hütten, alte Lager und Besuche dazu, dafür liefen nur noch die betroffenen Prüfungen, alle grün. Unter Windows ist nichts gelaufen.

## Nachtrag S4.6b, Ausreden und Tempo

Stand 24.12.2026, abends. Beide Punkte sind fertig.

**1. Steine losgetreten.** Klettert jemand über anderen, kommen doppelt so viele Steine herunter. Das Spiel weiß jetzt bei jedem zusätzlichen Stein, wer ihn losgetreten hat.

| Wer | Was er tut | Folge für die Beziehung |
|---|---|---|
| Verantwortungslose | reden sich heraus | Wer die Ausrede durchschaut, verliert 5 Vertrauen |
| Stolze | reden sich heraus, außer bei engen Freunden (Sympathie ab 68, P297) | wie oben, bei Freunden wie unten |
| Alle anderen | geben es zu | Zählt als Entschuldigung, 2 Vertrauen und 8 Sympathie dazu, wenn der andere ihm mit mindestens 40 vertraut |

- Eine Ausrede durchschaut, wer die Gefahr erkennt oder ihm ohnehin nicht traut (P130). Alle anderen glauben ihm, und es ändert sich nichts.
- Wer nur danebenstand, reagiert mit 55 %, wie überall.
- Beide Ereignisse werden gemeldet, auch wenn der Spieler selbst der Schuldige ist. Für seine eigenen Ausreden gab es noch keine Sätze, drei englische sind dazugekommen.
- Mit Hobbyleuten entsteht keine Beziehung, es gibt sie nur für diese eine Tour.

**2. Umwege schneller suchen.** Ein Tag am Eiger mit 100 Leuten dauert jetzt im Schnitt 1,7 statt 3,7 Sekunden, gemessen an sieben Tagen, der langsamste 2,1. Der allererste Tag nach dem Start braucht einmalig länger, 6,0 statt 7,2 Sekunden.

- Die Karte eines Kletterers wird nur noch gelesen, wenn er seit dem letzten Mal etwas Neues weiß.
- Das Einlesen selbst ist schneller, weil Zufallszahlen für unbekannte Felder übersprungen statt ausgerechnet werden.
- **Das Ergebnis ist gleich geblieben.** 400 Teams an acht Tagen, vorher und nachher gerechnet, jede Tour gleich bis auf die letzte Stelle.
- Dafür habe ich außer `kern/Linien` auch zwei kleine Stellen in `kern/Zufall.cs` und `kern/Welt/EigeneKarte.cs` geändert. Dort steckte der größte Teil der Zeit fürs Einlesen.

**Geprüft** mit `--filter SteineUndTempoTests` (vier neue Prüfungen) und den betroffenen Prüfungen, alle grün. Rot ist nur `In_der_Oberflaeche_steht_kein_Text`. Die Prüfung hält in `seiten_tour.js` die Zeile „berglinie offen“ für einen Text. Das gehört zu S6, ich habe es nicht angefasst. Einen Gesamtlauf gab es für den Nachtrag nicht, unter Windows ist nichts gelaufen.

| Nr. | Frage | Vorschlag, so ist es eingebaut |
|---|---|---|
| 9 | Wie viel kostet eine Ausrede? Das Konzept sagt nur, dass es schlechter wird | So viel wie etwas Verschwiegenes, das herauskommt, also 5 Vertrauen und keine Sympathie |

**Noch offen, aus dem Bericht von S4e.** Schwere Tage, an denen Leute zusammenwachsen oder streiten, zählen bei den anderen Teams noch nicht. Das stand nicht im Nachtrag, deshalb ist es nicht eingebaut.

## Was jetzt geht

- **Hobbygruppen** kommen jeden Tag nach Berg, Jahr, Monat und Wetter, klettern eine bekannte Route und verschwinden wieder. Wer am Berg bleibt, behält seinen Namen. An beliebten Wegen liegt im Sommer eine Spur.
- **Eigene Teams** lassen sich auf eine Route, auf eine gezeichnete Linie, an eine Wand oder als Expedition mit Lagern anlegen.
- **Kurze Routen (Nachtrag).** Ein Team, das nur weiß, an welche Wand es will, sucht sich eine kurze Route, wenn ihm die ganze Wand zu schwer ist oder es nur einen Tag hat. Am Ende seilt es ab. Die Prüfung dazu klettert Central Pillar of Frenzy und eine neue Linie am El Capitan, speichert und lädt einmal im Aufstieg und einmal vor dem Abseilen, und das Team kommt wieder unten an.
- **Firmen am Everest** ab 1995. Sie legen Seile bis oben, treten eine Spur und machen Stau. An ihren Seilen darf jeder klettern. Geprüft auf der echten Everest-Karte.
- **Engstellen.** Wer zuerst da ist, geht zuerst. Ist die hintere Gruppe viel schneller, wird sie vorgelassen, außer sie sind Konkurrenten.
- **Steine und Lawinen.** Wer über anderen klettert, macht es für die darunter gefährlicher. Eine losgetretene Lawine trifft alle, die in ihrer Bahn sind.
- **Treffen.** Wer herunterkommt, erzählt vom Weg, je nachdem, wie gern er den anderen hat. Andere warnen vor dem, was eben heruntergekommen ist.
- **Zusammengehen.** Zuerst lose, an einer schweren Stelle auch an einem Seil. Der Gipfel steht danach bei beiden Teams.
- **Seile und Zelte anderer** nur mit Erlaubnis. In Not und wenn die Expedition vorbei ist, darf jeder.
- **Helfen.** Wer in Rufweite, in Sicht oder über Funk davon erfährt, kann helfen. Ob er es sich traut, rechnet der Notfall von S4c.
- **Der Spieler wird gefragt**, ob er mit anderen weitergeht und ob er helfen will. Bis zur Antwort steht die Uhr.
- **Volle Hütten, alte Lager, Besuch im Nachbarlager** sind drin.
- Mitten in allem gespeichert und geladen geht es genau gleich weiter, auch bei offener Frage und wenn Helfer unterwegs sind.

## Gemessen

**Ein Tag am Eiger mit 100 Leuten** dauerte zuerst 3,6 bis 4,8 Sekunden, mit dem Nachtrag S4.6b im Schnitt noch 1,7. Die Grenze ist 5.

**Weit weg gegen genau gerechnet**, je 200 Touren zu zweit mit denselben Würfeln.

| Route | Können | Oben, genau und weit weg | Tote, genau und weit weg | Stunden |
|---|---|---|---|---|
| Westflanke | 4 | 0 und 0 | 0 und 0 | gleich |
| Westflanke | 6 | 185 und 185 | 11 und 11 | gleich |
| Mittellegigrat | 5 | 187 und 187 | 12 und 12 | gleich |
| Nordwand | 6 | 7 und 7 | 37 und 38 | gleich |
| Nordwand | 8 | 112 und 112 | 25 und 25 | gleich |

**Zwei Teams am Mittellegigrat**, je 12 Tage.

| Vorn und hinten | Gewartet | Vorgelassen |
|---|---|---|
| Können 7 und 7 | 102 mal | 0 |
| Können 5 und 8 | 2 mal | 8 mal |
| Können 5 und 8, beide wollen Erste sein | 107 mal | 0 |

**Hobbygruppen am Eiger, Juli 1990.** 355 Gruppen mit 1.109 Leuten, 64 waren oben, 81 gingen gar nicht erst los, 2 Tote. Dass so wenige hinaufkommen, steht als T8 in `spiel/EICHEN.md`.

**Beinbruch in der Westflanke**, achtmal mit einem Viererteam in der Nähe. Es half jedes Mal jemand, und alle kamen lebend hinunter. Ohne die anderen kamen sie dort auch hinunter, sogar schneller (T10).

**Firmen.** 420 Teams, 392 oben, 1 Toter je 100 Leute.

**Belastung.** 100 gewürfelte Lagen am Eiger mit je 20 Teams über vier Tage, teils zwischendurch gespeichert und geladen, ohne einen Fehler.

## Fragen

| Nr. | Frage | Vorschlag, so ist es eingebaut |
|---|---|---|
| 1 | Ab wann wird jemand gröber gerechnet? Das Konzept rechnet im ganzen Kartenstück genau | Ab 5 km vom Spieler, wenn sie an einem anderen Berg sind. Das Ergebnis ist dasselbe, es fehlen nur Begegnungen und Stau |
| 2 | Wie weit hört man andere? | 300 m |
| 3 | Was ist eine Engstelle? | Jede Kletterstelle, an der zwei Gruppen dieselben Felder brauchen |
| 4 | Wann passt eine Route zu Hobbyleuten? | Der Erste ist der schwersten Stelle gewachsen, die anderen höchstens einen Punkt darunter |
| 5 | Wann gehen zwei Gruppen an ein Seil? | Lose sofort, wenn beide wollen. Ans gemeinsame Seil erst an einer Kletterstelle, wenn es dort für einen sicherer wird |
| 6 | Wer gibt zu, dass er Steine losgetreten hat, und wer redet sich heraus? Das Konzept sagt nur, was es mit der Beziehung macht | Verantwortungslose und Stolze reden sich heraus, alle anderen geben es zu. Eingebaut mit S4.6b |
| 7 | In Yosemite gibt es nie Hobbygruppen, weil in den Daten an allen Zielen dieser Karte „nie jemand“ steht. Soll das so sein? | Beim Eichen ansehen (T9) |
| 8 | Eine geschaffte Route kennt nach einem halben Jahr jeder (K160). Wo gehört das hin? | Ins Leben zuhause, am Berg vergeht nie so viel Zeit |

## Annahmen

- **Gröber gerechnet wird mit denselben Würfeln** in ganzen Etappen statt mit einem Wurf je Etappe. So bleibt es sicher gleich. Firmen und Expeditionen haben weiter einen Wurf je Etappe.
- **Hobbygruppen** haben eins bis fünf Leute, jede Größe gleich oft, und gehen nur bekannte Routen, auch bekannte kurze.
- **Firmen.** Zahlen zwischen den Jahren im Konzept werden gerundet, Führer haben Können 7, los geht es um sieben, zum Gipfel um Mitternacht.
- **Langes Warten.** Ab einer Stunde reden sie neu, ob es noch passt.
- **Fremde Hilfe beim Aufstieg.** Wem es hinauf zu gefährlich wird, der kehrt um. Als Hilfe zählt das Zusammengehen erst, wenn er allein nicht mehr hinunterkommt.
- **Volle Hütte.** Reicht es nicht für die ganze Gruppe, schlafen alle auf dem Boden.
- **Steigklemmen** nimmt jedes Team mit, wenn am Weg schon Seile hängen.
- **Nachbarn im Basislager** sind alle im Umkreis von 1 km.
- **Eigene Teams schauen sich den Weg erst an**, wenn sie zu wenig wissen, wie es S4e gebaut hat. Hobbygruppen nicht, sie kennen ihren Weg.

## Für andere Chats

- **S6, Tagesablauf.** Mit `BeginneMitAnderen` fängt es an, dann `SchrittAmBerg` statt des Schritts der eigenen Tour. Fragen der anderen stehen in `Gemeinschaft.Frage`, die Antwort geht an `Gemeinschaft.Antworte`. An Tagen einer Expedition ohne eigene Tour einmal am Tag `NeuerTagAmBerg` aufrufen. Zum Schluss `BeendeMitAnderen`.
- **S6, Teams anlegen (P328).** `LegeTeamAn` für eine Route oder Linie, `LegeTeamAnDerWandAn` für eine Wand, `LegeExpeditionAn` für eine Expedition. Wollen mehrere am selben Tag auf dieselbe Route, sagt `Gemeinschaft.WerZuerst`, wer wann geht.
- **Kleine Änderungen in `kern/Entscheiden`.** Ein neuer Gruppenstand für Leute, die gerade bei einem anderen Team mitgehen, dazu ein Fehler behoben. Teilte sich eine Gruppe und gab es für sie gemeinsam kein Weiter, brach das Spiel ab.

## Zum Nachsehen

`--filter AndrangTests`, `--filter MehrereTeamsTests`, `--filter TeamsMiteinanderTests`, `--filter KurzeRoutenAndererTests`, `--filter EverestTeamsTests`, `--filter SteineUndTempoTests`. Zusammen gut zwei Minuten. Die Everest-Prüfungen brauchen das Kartenprojekt daneben. Alle neuen Zahlen stehen in `daten/andere_teams.json`.

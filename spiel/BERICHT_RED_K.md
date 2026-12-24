# Bericht RED-K, Konzept gegen Code

Stand 24.12.2026. Geprüft ist der Stand `b8935ad` gegen das Konzept v448 und die Entscheidungen vom 24.12.2026. Gelesen wurde immer erst das Konzept, dann gesucht, ob es im Code steht, wirklich benutzt wird und richtig rechnet. Alle 647 Regeln mit Beleg stehen in `spiel/RED_K_LISTE.md`, die Nummern mit K meinen diese Liste.

## Kurz

Die großen Tabellen für Klettern, Körper, Kälte, Höhe, Wetter und Gefahren rechnen fast überall genau wie im Konzept. Gefunden wurden keine Fehler der Schwere A, 16 der Schwere B und 14 der Schwere C.

A heißt Absturz oder klar falsches Ergebnis, B heißt eine Regel fehlt oder rechnet anders, C ist eine Kleinigkeit.

| Ergebnis | Regeln |
|---|---|
| Stimmt | 396 |
| Kommt noch | 173 |
| Offen | 41 |
| Vergessen | 11 |
| Halb | 11 |
| Falsch | 8 |
| Fehlt | 6 |
| Widerspruch | 1 |

„Offen“ heißt nicht geprüft oder nur gelesen. Ein paar Funde betreffen mehrere Regeln, deshalb sind es weniger Funde als Regeln.

## Schwere B, das Wichtigste zuerst

1. **Windschutz der Lager ist gespiegelt** (K533, P118). Das Spiel sucht den Berg, der vor dem Wind schützt, auf der falschen Seite. Norden und Süden sind vertauscht, denn in der Karte läuft y nach Süden (`FORMAT.md`). Am Eiger mit Hauptwind aus 283 Grad sind 1.003 von 4.309 Lagerplätzen falsch eingestuft. Davon hängen Schnee, Schäden am Zelt und verlorene Vorräte ab. Stelle: `spiel/kern/Lager/Lagerregeln.cs`, `Schutz`, dort steht `dy = Math.Cos(a)` statt minus.
2. **Allein mit Seil geht nicht** (K423, P140, P126). Im Konzept sichert sich, wer allein geht, selbst und nimmt Seil und Haken mit. Im Code stürzt er trotzdem immer ganz ab, und mit Haken klettern darf er gar nicht. An einer Stelle mit Fels 7 meldet das Spiel „keine Sicherung“, zu zweit klappt dieselbe Stelle. Stelle: `Unterwegs.Plane` und `Sicherung.SichernMoeglich`, beide verlangen zwei Leute.
3. **Niemand ist am Anfang an die Höhe angepasst** (K591, P323). Man soll an die Höhe des Ausgangspunkts angepasst sein. Jeder beginnt aber mit 2.500 m, und von außen lässt sich das nicht setzen. Im Everest-Basislager gäbe das mit Höhe 5 rund 61 von 100 Punkten Höhenkrankheit am ersten Tag. Es steht in keinem Paket. Stelle: `Koerperregeln.BeginneTour`.
4. **Hochträger gibt es nur als Zahl** (K144, K145, K147, K423, P163, P165, P140). Der Prototyp soll Hochträger haben. Der Kern weiß nur, wie viele gute es je Saison gibt. Ihre vier Stufen mit Punkten und Mindestwerten liest niemand, und bei „unterstützt“ kommt ihre Ausrüstung nicht auf die Packliste (The Nose zu viert 4.662 M wie ohne Träger). Kein Paket nennt das. Stelle: `Weltjahr.Hochtraeger`, `Packliste.Baue`, `daten/hochtraeger.json`.
5. **Zwei Modi und Speichern von selbst** (K002, K623, P22, P325). Es gibt keine Wahl zwischen endgültigem Tod und freiem Speichern. Gespeichert wird nur über das Menü und beim Beenden, nicht nach jeder Entscheidung und jedem Tag. Beim Beenden wird der einzige Spielstand überschrieben. Kein Paket nennt die Modi. Stelle: `spiel/kern/Seiten/SpielkernSeiten.cs`, `Beende`.
6. **Kaputter Spielstand überschreibt halb die laufende Tour** (K629, § 68). Ist ein Spielstand kaputt, kommt eine Meldung, aber die Welt ist dann schon ausgetauscht. Mit einem beschädigten Eintrag bei Kletterern, Körper oder Lager jeweils nachgestellt. Danach passen Welt und Leute nicht mehr zusammen. Stelle: `Spielkern.Uebernehme`, es lädt der Reihe nach.
7. **Leere Lager trifft nie eine Lawine** (K364, P118, § 13). Lawinen, Eis und Steine werden nur dort gerechnet, wo Leute sind. Ein Lager ohne Leute und seine Fixseile bleiben immer heil. Auch wenn oben jemand getroffen wird, bleibt das Lager stehen. Die Regel zum Zerstören ist da, wird aber nur in Tests benutzt. Stelle: `Lagerbuch.Zerstoere`, `UnterwegsWurf.Lawine`.
8. **Ein leerer Hang bleibt von selbst gefährlich** (K370, P101). Nach einer Lawine soll der Hang ruhig sein, bis neuer Schnee kommt. Selbst löst man dann auch weniger aus. Von selbst kommt aber weiter genauso viel. Nachgestellt am Eiger, Feld 19538, 5. Januar 1966, vorher und nachher 0,001 am Tag. Stelle: `Gefahrenlage.LawinenJeTag`, es nimmt den Schnee der ganzen Höhenstufe.
9. **Stützen fehlt** (K212, P322). Wer nur gestützt gehen kann, braucht einen Helfer, beide sind doppelt so langsam, und ab Wert 1 geht es nicht mehr. Der Körper sagt nur „nur gestützt“, danach passiert nichts. Stelle: `Koerperregeln.Fortkommen`, in `Unterwegs` fragt es niemand ab.
10. **Nichts fällt herunter** (K191, P125). Nach einem Fehlversuch soll mit 2 %, mit tauben Fingern mit 5 % ein Teil verloren gehen. Das gibt es nicht. Die tauben Hände sind vorbereitet, aber niemand fragt danach. Stelle: `Koerper.TaubeHaende`, fehlt in `UnterwegsWurf`.
11. **Ausrüstung nutzt sich nie ab** (K190, K419, K420, P139). Seil 1 %, Stoff 0,5 % und Metall 0,25 % je Einsatztag und das Altern nach der Lebensdauer fehlen. Auf einer Expedition von zwei Monaten macht das etwas aus. Kein Paket nennt es. Stelle: `Ausruestungsteil.HaeltJahre` wird gelesen und nie benutzt.
12. **Fixseile halten jeden Steinschlag aus** (K103, P10). Lawine und Eisschlag nehmen sie mit, Steinschlag nie, in acht nachgestellten Treffern kein Schaden. Dass viel Neuschnee sie begräbt und man sie ausgraben muss, fehlt. Stelle: `UnterwegsWurf.Einschlag`, `Fixseile.Beschaedige` ruft niemand auf.
13. **Schrauben halten im weichen Eis so gut wie im kalten** (K275, K565). Weiches Eis kostet richtig einen Punkt. Die Schraube hält aber warm und kalt gleich oft, 95 von 100 Mal. Das Konzept nennt dafür keine Zahl. Auch der Punkt Abzug für Blankeis, wo sonst Firn liegt, fehlt. Stelle: `Sicherung.TeilHier`, `Stellenrechnung.ImEis`.
14. **Vor der Tour fehlen Seil, Tempo und Frei** (K075, P126). Auf der Seite mit Ort und Zeit wählt man nur den Stil. Die Schalter für Frei, Tempo und Seil sind auf keiner Seite, und kein Paket nennt sie für die Seiten. Stelle: `spiel/kern/Seiten/Beispiel/Beispielwerte.cs`, `Ziel`.
15. **Zu wenige Sherpas** (K028, P207). In Nepal sollen zwei von drei Kletterern Sherpas sein und 90 % davon aus dem Khumbu. Gewürfelt werden 19 und 55 %. Stelle: `Anlage.WuerfleOrt`, der Eintrag `sherpas` in `daten/eigenschaften_verteilung.json` wird nicht gelesen.
16. **Routen heißen wie echte Menschen** (K491, P211). Was nach einem Menschen heißt, soll im Spiel einen erfundenen Namen tragen, also Heckmoser-Route statt Heckmair-Route. In der Karte stehen die echten Namen, und eine Liste der erfundenen gibt es nicht. Vor einer Veröffentlichung wichtig. Stelle: `massive/*/routen.json`, im Kern keine Übersetzung.

## Schwere C

17. **Einüben fehlt** (K257, P71). Die Tabelle von einmal geklettert bis drei Jahre geübt gibt es nicht, nur einen leeren Platz dafür. Stelle: `Geher.Eingeuebt`.
18. **Fels und Eis je nach Jahreszeit** (K263, P97). Der Anteil ist im Januar derselbe wie im August. Stelle: `Gelaende.AnteilEis`.
19. **Notbehelf und fehlende Teile** (K269, K294). Die 2,25 Punkte gelten nur für den Pickel, und ein Notbehelf für einen Punkt fehlt. Stelle: `Stellenrechnung.ImEis`.
20. **Essen reicht mit Überleben nicht länger** (K295). Das Konzept nennt es ohne Zahl. Stelle: `Lagerregeln.RationJeTag`.
21. **Guter harter Firn** (K278). Der halbe Punkt mehr, wenn die Tritte gut halten, fehlt. Stelle: `Stellenrechnung.ImEis`.
22. **Älter werden** (K062, § 10.6). Steile Wände und kleine Tritte lassen im Alter nicht nach, und Dauerschäden machen nur bei der Erholung älter. Im Prototyp ist höchstens jemand 40. Stelle: `Koerperregeln.Abzug`.
23. **Leichter Schlaf** (K016, P15). Dass leichte Schläfer Gefahren eher merken, fehlt. Stelle: `Koerpermerkmale`.
24. **Abgerissene Hütten** (K527, P169). Sie verschwinden nicht, die Karte kennt nur das Baujahr. Stelle: `Weltjahr.Steht`, `Bergort`.
25. **Risikoeinschätzung 1 und 2** (K382, P104). Erkannt werden 16,7 und 33,3 % statt 20 und 35 %, ab 3 stimmt alles. Stelle: `daten/wissen_lernen.json`, `Wissensregeln.Erkennt`.
26. **Punkte junger Sherpas** (K441, P152). Mit 20 bis 23 sollen es 30 bis 65 sein. Jeder vierte hat nur 20, und 65 kommt nie. Stelle: `Anlage.WuerflePunkte`.
27. **Zahl der Wetterzonen** (K223, P11). In den Daten stehen 184 Zonen und 70 Großwetterlagen, im Konzept 186 und 71, an anderer Stelle dort 187. Stelle: `daten/wetter.json`.
28. **Vergleichsrouten in der Karte** (K320). Eiger-Nordwand Eis 5 statt 6, Mittellegigrat Eis 3 statt 2. Die anderen 18 sind nicht verglichen. Stelle: `massive/massiv_06_eiger_moench_jungfrau/routen.json`.
29. **Firmen am Everest ab 1995** (K490, P166). Fertige Seile und Spuren in der Saison stehen in keinem Paket. Stelle: nicht vorhanden.
30. **Konzept widerspricht sich** (K626, P325 und P211). Einmal gibt es nur drei Einstellungen, einmal dazu den Schalter für echte Routennamen. Das muss der Auftraggeber entscheiden. Stelle: `spiel/kern/Einstellungen.cs` hat drei.

## Vermutungen, nicht als Fund gezählt

- Beim Klettern mit Haken zählen nasser Fels und ein schwerer Rucksack nicht als Abzug (`Stellenrechnung.MitHaken`). Ob das gewollt ist, sagt das Konzept nicht.
- Bei der Tabelle „allein aus der Spalte“ kommt bei Können 9 und 30 m Tiefe 36 statt 44 % heraus. Mit den Zahlen des Konzepts sind in dieser Rechnung höchstens rund 42 % möglich, der Fehler liegt wohl in der Tabelle.
- Bei einem von 16 nachgestellten Eisschlägen blieb das Fixseil liegen. Vielleicht war es eine Wechte, die der Code auch als Eisschlag meldet. Nicht geklärt.

## Was nicht geprüft werden konnte

- Ganze Touren mit Umkehren, also die Proben zu Everest, Eiger, Mittellegigrat, Krankheit und Ödem. Das Umkehren kommt erst mit S4.1, die Regeln stehen auf „Kommt noch“.
- Werte, die fest in der Karte stehen, etwa wie oft ein Serac bricht oder wie schwer ein Grad ist. Dafür müsste man den Kartenbau prüfen.
- Alles, was nur unter Windows läuft, und die Wartezeiten auf dem Rechner des Auftraggebers.
- Die Seiten zeigen bisher nur Beispielwerte. Genau angesehen wurden Expedition und Am Berg.
- Karten von Süden und vom Everest gibt es noch nicht.
- Einige Regeln sind nur gelesen oder nicht Zeile für Zeile verglichen, sie stehen in der Liste auf „Offen“.

## Womit geprüft wurde

Eigene kleine Programme gegen den Kern, sie liegen außerhalb des Projekts und werden nicht hochgeladen. Damit man die Funde nachmachen kann, steht bei jedem die Stelle im Code und die Lage. Die eigenen Prüfungen des Projekts liefen auch. 202 waren in Ordnung, zwei waren rot. Beide nur wegen der Zeit. Eine war beim zweiten Lauf grün, die andere (`Gefragt_und_gewuerfelt_passen_zusammen`) brauchte zweimal rund 6 statt 5 Sekunden, während ein zweiter Prüfer auf demselben Rechner lief. Die Proben gegen die Python Vorlagen waren alle gleich.

# Auftrag TEXTE, alle Texte am Berg in einem Zug (Auftraggeber, 01.01.2027, 23:12, Chat TEXTE)

Der Ton ist entschieden (`TEXTREGELN.md`, besonders Abschnitt 10, und `TEXTPROBEN_3.md` als Vorbild). Was jedes Ereignis mitgibt, steht in `TEXTWERTE.md`, was es nicht gibt, in `TEXTLISTE.md` Abschnitt F.

1. **Umfang:** `TEXTLISTE.md` Teil A bis D ganz, in dieser Reihenfolge, ohne Halt dazwischen:
   1. Sturz, Seil, Haken. Treffer und Gefahren. Verletzung, Krankheit, Erfrierung, Erschöpfung. Not und Rettung samt Rettung in Schritten, `tot`, `seilschaft_tot`, `abschied`, `zurueckgelassen`, `bleibt_bei_ihm`, `kommt_wieder_allein`
   2. Weg und Gelände, Wand, Schnee, Fels, Wetter, Zeit
   3. Rest von Körper und Kopf, Entscheiden und Team, Rückmeldung auf eigene Entscheidungen, kleine Fehler
   4. Gipfel und Ende, andere Teams
   5. Lager und Vorrat, Leiter und Funk, was in der Expedition heute still geschieht (zuletzt, dort baut S4e noch)
   6. Texte der Abenteuer und die Ereignisse aus Teil D, die nie kommen, soweit sie jetzt kommen können
   Ausgenommen ist der World Mode, der kommt danach.
2. **Leseprobe:** zuerst `sturz_gehalten`, `sturz`, `absturz`, `tot`, `braucht_hilfe`, `gerettet`, sofort hochladen. Der Betreuer liest sie, **gewartet wird darauf nicht.** Vor jedem neuen Abschnitt nachsehen, ob in `spiel/BRUECKE.md` Anmerkungen stehen, und sie ab da beachten, auch in schon Geschriebenem.
3. **Wie viele Fassungen:** nach Regel 7 und danach, wie oft das Ereignis in 1.000 Touren kommt. Häufige brauchen viele, seltene zwei bis vier gute. Zu jedem Ereignis Fassungen, die ohne Werte auskommen.
4. **Englisch und Deutsch,** jede Sprache für sich geschrieben, nicht übersetzt. Dateien `spiel/texte/berg.en.json` und `berg.de.json`. Die neuen ersetzen die alten Sätze dieses Ereignisses.
5. **Bei Toten und Schwerverletzten** sachlich und knapp, keine Scherze, kein Pathos. Keine genauen Anleitungen, was jemand sich antut, das kommt im Spiel nicht vor.
6. **Prüfen:** `TextwerteTests`, `BergtexteTests`. Nach jedem Abschnitt eine ganze Tour am Stück lesen, in der er vorkommt (`dotnet run -- saetze` oder wie in `TEXTREGELN.md` beschrieben) und aufschreiben, was sich wiederholt hat und geändert ist.
7. Fehlt ein Wert, den ein Text bräuchte, kommt er in den Bericht. Keine Regeln des Spiels ändern.

**Gleich gut bis zum Schluss:** Lieber wenige gute Fassungen als viele, die sich nur in Wörtern unterscheiden. Merkt er, dass er sich wiederholt, liest er die Vorbilder in `TEXTPROBEN_3.md` noch einmal und schreibt den Abschnitt neu.

Bericht `spiel/BERICHT_TEXTE_1.md`.

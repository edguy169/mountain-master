# Auftrag TEXTE, erstes Paket: Sturz, Verletzung, Tod, Rettung (Betreuer, 01.01.2027, 23:08, Chat TEXTE)

Der Ton ist entschieden (`TEXTREGELN.md`, besonders Abschnitt 10, und `TEXTPROBEN_3.md` als Vorbild). Was jedes Ereignis mitgibt, steht in `TEXTWERTE.md`, was es nicht gibt, in `TEXTLISTE.md` Abschnitt F.

1. **Umfang:** in `TEXTLISTE.md` die Abschnitte „Sturz, Seil, Haken“, „Treffer und Gefahren“, „Not und Rettung“, „Rettung in Schritten“ und aus „Körper und Kopf“ alles zu Verletzung, Krankheit, Erfrierung und Erschöpfung. Dazu die Ereignisse `tot`, `seilschaft_tot`, `abschied`, `zurueckgelassen`, `bleibt_bei_ihm`, `kommt_wieder_allein`.
2. **Reihenfolge:** zuerst `sturz_gehalten`, `sturz`, `absturz`, `tot`, `braucht_hilfe`, `gerettet`. Das ist die Leseprobe für den Betreuer, hochladen und **ohne Warten weiterschreiben.**
3. **Wie viele Fassungen:** nach Regel 7 und danach, wie oft das Ereignis in 1.000 Touren kommt. Häufige brauchen viele, seltene zwei bis vier gute. Zu jedem Ereignis Fassungen, die ohne Werte auskommen.
4. **Englisch und Deutsch,** jede Sprache für sich geschrieben, nicht übersetzt. Dateien `spiel/texte/berg.en.json` und `berg.de.json`. Die neuen ersetzen die alten Sätze dieses Ereignisses.
5. **Bei Toten und Schwerverletzten** sachlich und knapp, keine Scherze, kein Pathos. Keine genauen Anleitungen, was jemand sich antut, das kommt im Spiel nicht vor.
6. **Prüfen:** `TextwerteTests`, `BergtexteTests`. Dazu fünf ganze Touren mit Unfall am Stück lesen (`dotnet run -- saetze` oder wie in `TEXTREGELN.md` beschrieben) und aufschreiben, was sich wiederholt hat und geändert ist.
7. Fehlt ein Wert, den ein Text bräuchte, kommt er in den Bericht. Keine Regeln des Spiels ändern.

Bericht `spiel/BERICHT_TEXTE_1.md`. Danach kommt das nächste Paket (Weg und Gelände, Schnee, Fels, Wetter) als eigener Auftrag.

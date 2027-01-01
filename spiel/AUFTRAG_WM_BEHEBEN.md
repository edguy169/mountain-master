# Auftrag WM-BEHEBEN, die 82 Punkte aus der Prüfung des World Mode (freigegeben, Auftraggeber, 01.01.2027)

Liste mit Ursache, „Wo noch“ und Vorschlag: `spiel/BERICHT_REDWM.md`. Wie man einen Fund nachstellt, steht in den Berichten auf dem Zweig `redwm` unter der alten Nummer. Die Vorschläge in der Liste gelten als entschieden, ebenso die Fragen 1 bis 4.

**Nach Ursachen, nicht Zeile für Zeile.** Zu jeder Gruppe steht in der Liste unter „Gemeinsam“ eine Lösung an einer Stelle. Die zuerst bauen, dann prüfen, welche Punkte damit erledigt sind, dann den Rest. Zu jeder Gruppe eine feste Prüfung, die vorher rot war. Nach jeder Behebung „Wo noch“ absuchen.

**Grundsatz:** Wo der Spieler betroffen ist, geschieht nichts, ohne dass er gefragt wird oder es erfährt. Für alle Kletterer gilt dasselbe.

## Teil A, Leben zuhause (WM-LEUTE)

| Gruppe | Nummern |
|---|---|
| Wege nur für die eigene Figur | 10 bis 15 |
| Nach dem Laden fehlt etwas | 8, 9 |
| Stille Änderungen zuhause | 24, 28 |
| Umzug | 29, 30 |
| Trennung | 31, 32 |
| Aufgehört oder tot | 33 bis 37 |
| Geld verschwindet oder entsteht | 38 bis 41, 43, 44 |
| Regeln nicht angeschlossen | 52, 54, 56, 58 |
| Anzeige oder Satz falsch | 63, 64, 66 bis 70 |
| Sprache und Kleinkram | 72 bis 81 |

Dazu: Erbe, Kredit auf dem Haus geht mit dem Haus an den Erben, und Partner ist nur, wer verheiratet ist oder zusammen wohnt (`AUFTRAG_WM_SEITEN.md`, letzter Abschnitt). Beim Übernehmen einer vorhandenen Figur sagen, dass das Privatleben neu beginnt (Frage 1). Wer beim Systemwechsel im Westen bleibt, zahlt keine Umzugskosten (Frage 2).

## Teil B, Fahrten und Expeditionen (WM-LEUTE, geändert 01.01.2027, 20:55, früher WM-ZEIT)

| Gruppe | Nummern |
|---|---|
| Alter Versuch gilt als Route | 1 |
| Verschieben, eine gemeinsame Stelle | 2 bis 6 |
| Nach dem Laden fehlt etwas | 7 |
| Platz vergeben | 16 |
| Stille Änderungen an einer Fahrt | 17 bis 23, 25 bis 27 |
| Gebühr bei einer neuen Sperre | 42 |
| Namen in den Daten | 45 bis 47 |
| Regeln nicht angeschlossen | 48 bis 51, 53, 55, 57 |
| Anzeige oder Satz falsch | 59 bis 62, 65, 71 |
| Kaputte Kartendatei melden | 82 |

Dazu: Versicherung zurückzahlen, solange noch niemand abgereist ist (Frage 3). Merkliste 54 (Stellen nach Erstbegehern benennen) und 58 (Einlagern geht immer), Amt im Verein abgeben, die angenommenen Fragen 2 bis 4 aus `BERICHT_WM_EXPEDITIONEN.md`, Anfragen 114 und 115.

**Berührung der Teile:** Teil B baut die gemeinsame Stelle für Verschieben, Absagen und Leiterwechsel in `Geruest/Fahrten.cs`, Teil A die für Trennung, Tod, Aufhören und Umzug. Wer die Stelle des anderen braucht, trägt es in `BRUECKE.md` ein und hört auf dessen Meldung.

## Fertig heißt

Jeder Punkt behoben oder mit Grund offen, die Probe aus dem Bericht läuft jetzt richtig, dazu feste Prüfungen je Gruppe. Eine Karriere von 1963 bis 2000 ohne Absturz. Bericht `spiel/BERICHT_WM_BEHEBEN_A.md` oder `_B.md` mit einer Zeile je Nummer.

# Teil C, eigenes Team auf fremder Genehmigung ganz bauen (Auftraggeber, 01.01.2027, 22:20, Chat WM-ZEIT, ab 23:45)

Konzept P235, Vorbild Messner und Habeler 1978 am Everest. Ein eigenes Team mit eigenem Plan schließt sich einer großen Expedition an.

**Gebaut (Betreuer, nachgesehen):** Den Leiter anschreiben und mit eigenem Team fragen (`Einladen.cs`), sein Ja oder Nein (`PlanungMitkommen.cs`, `NimmtEigenesTeam`), die Genehmigung mitbenutzen und die Gebühr teilen (`Genehmigungen.cs`, `UnterDach`). Das Team bleibt eine eigene Fahrt mit eigenem Plan.

**Fehlt, soweit zu sehen:**
1. **Was man ausmacht:** Geld oder Hilfe, Hilfe bis wohin, was man mitbenutzt (Basislager, Lager, Fixseile), wer zuerst zum Gipfel darf. Als Angebot und Gegenangebot, von beiden Seiten.
2. **Am Berg gilt es:** zuerst die Hilfe, danach entscheidet das Team selbst. Wer vorher losgeht, bricht sein Wort. Lager und Seile sind ohne neue Frage frei, soweit ausgemacht. Eigener Entschluss zu Flaschen.
3. **Andere tun es auch:** untereinander, und sie fragen den Spieler, wenn er die Genehmigung hat. Auch weit weg vom Spieler benutzen sie dann Lager und Seile der großen Expedition (heute benutzen ferne Teams fremde Lager nie, `Fern/Bergzustand.cs`).
4. **Höchstzahl, erlaubte Berge und Routen** der Genehmigung gelten für beide zusammen. Prüfen, ob das schon so ist.
5. Der Spieler kann von sich aus fragen, nicht nur, wenn die Frage aufgeht. Prüfen.

**Berührung:** S4c baut Flaschen für jeden einzeln, S4e eicht nur noch, 5G behebt Fehler in der Expedition, WM-LEUTE hat Verschieben und Absagen (`Geruest/Fahrten.cs`), S6 die Reiseart. Bericht `spiel/BERICHT_WM_BEHEBEN_C.md`.

# Teil D, Reiseart selbst wählen (Auftraggeber, 01.01.2027, 22:50, Chat S6, läuft neben Teil B)

Fehler: Das Konzept (P73) kennt acht Reisearten mit Preis und Tempo, im Spiel nimmt aber immer das Programm die günstigste (`ZeitthemaReisen.cs`, `Plan`), auch für den Spieler.

1. **Beim Planen einer Fahrt wählt der Spieler,** womit er fährt: alle Arten, die es von dort zu dieser Zeit gibt, je mit Preis, Dauer und wie viel Gepäck frei ist. Auch Trampen, wenn er genug Geld hat. Vorgeschlagen ist, was das Spiel heute nimmt. Was nicht geht, ist grau mit Grund (übers Meer, zu wenig Geld, kein eigenes Auto).
2. **Hin und zurück getrennt.** Dieselbe Wahl bei der Heimfahrt und beim Weiterziehen. Auch der Flug zum Berg statt zu Fuß ist seine Wahl, wo es ihn gibt.
3. **Alles rechnet damit:** Kosten, Urlaub, Ankunft, Abreise, Gepäck und Fracht, Heimkehr. Kommt er zu spät für das Team, sagt das Spiel es vorher. Bis zur Abreise kann er umentscheiden.
4. **Mitfahren im Auto** bei einem Partner, oder selbst jemanden mitnehmen, ist eine eigene Zeile, das rechnet das Spiel schon.
5. **Alle anderen** entscheiden weiter selbst wie bisher.
6. **Wo noch:** Absuchen, wo der World Mode sonst etwas still für den Spieler entscheidet, das eine echte Wahl wäre (Geld, Zeit, Leute, Risiko). Das sucht seit 23:00 Uhr RED auf dem Zweig `redwm` (Prüfer K1, K2 und 1), hier also nur aufschreiben, was nebenbei auffällt.

**Berührung mit Teil B (WM-LEUTE):** Verschieben, Absagen und Leiterwechsel in `Geruest/Fahrten.cs` gehören WM-LEUTE. S6 ändert dort nichts, sondern hört auf die Meldungen und trägt Wünsche in `BRUECKE.md` ein. Ändert sich durch die Reiseart Abreise oder Ankunft, gilt dieselbe Stelle wie nach einem Umzug (`Fahrten.NachUmzug`, Meldung `ReisetageAnders`).

**Vorher, zwei kleine Fehler im Prototyp:**
1. `Eine_Expedition_mit_Anmarsch_und_Rueckmarsch_ueber_die_Knoepfe` (Pumori 1964) ist rot: Auf der Seite für den nächsten Tag fehlt bei jemandem das Gesicht.
2. `Wer_nach_dem_King_Swing_umkehrt_kommt_hinunter` ist rot, auch mit den alten Karten. Die Prüfung ruft eine Rechnung auf, die jetzt andere Angaben braucht. Erst nachsehen, ob das Spiel oder die Prüfung falsch ist.

Bericht `spiel/BERICHT_WM_BEHEBEN_D.md`.

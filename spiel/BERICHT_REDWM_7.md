# Prüfbericht 7 (Zustand), World Mode Kern

**Stand 01.01.2027.** Liste 3 (Grenzen) wurde auf Entscheidung des Auftraggebers gekürzt: Fristen, Leute und übrige Rechenschritte sind dort nur zum Teil geprüft.

## Eine Seite für den Auftraggeber

Geprüft wurde, ob beim Speichern etwas verloren geht, ob Geld, Urlaub, Ausrüstung und Verträge aufgehen, ob Grenzen richtig greifen und ob Tote oder Ausgeschiedene irgendwo falsch auftauchen. Am Spiel wurde nichts geändert.

**Was gut ist**

Tote verschwinden sauber. In allen Versuchen stand kein Toter auf einer geplanten Fahrt, in einer Partnerschaft, in den Vorschlägen zum Mitkommen oder in einem Amt.

**Die wichtigsten Fehler**

1. Ein Spiel kann hängen bleiben. Sind alle vorgeschlagenen Namen für eine neue Route vergeben, kommt dieselbe Frage immer wieder (Fund 1).
2. Schulden wachsen wieder an. Wer eine Figur übernimmt, die schon Raten gezahlt hat, schuldet plötzlich wieder fast alles (Fund 2).
3. Wird eine bezahlte Fahrt um ein Jahr verschoben, wird trotzdem am alten Tag kassiert, und Leute fliegen aus dem Team (Fund 3). Auch Urlaub und Fördergeld wandern nicht mit (Funde 7 und 8).
4. Nach dem Laden ist nicht alles wie vorher. Der gewählte Stil einer großen Tour und die Erinnerung an Rettungen gehen verloren (Funde 4, 5, 6).
5. Wer beschlossen hat aufzuhören, plant trotzdem weiter neue Fahrten, teils jahrelang (Fund 9).
6. Nach einer Trennung bleibt manches hängen. Die Ex reist weiter als Begleitung mit, das Geld dafür ist weg, und sie gilt teils weiter als Familie (Funde 10 und 18).

**Was bei den Grenzen geprüft ist**

Von 2.091 Stellen mit einer möglichen Grenze sind 408 nachgerechnet. 407 stimmen, eine ist Fund 19. Bei Geld sowie Verboten und Erlaubnissen ist alles nachgerechnet bis auf zwei Stellen bei Geld.

**Was nicht geprüft ist**

1.681 Stellen sind nicht geprüft, gestrichen: 186 Fristen, 149 bei Leuten und 1.346 übrige Rechenschritte. Sie wurden weder nachgerechnet noch einzeln gelesen. Dort können noch Fehler stecken. Zwei Stellen bei Geld blieben außerdem offen (siehe unten).

Weitere 397 Zeilen haben nach Einordnung eines Skripts keine Grenze. Nur zwei davon habe ich von Hand angesehen.

**Zwei Entscheidungen für dich, jeweils mit Vorschlag**

- Wer eine vorhandene Figur übernimmt, verliert eine Partnerin, die nur als Name existiert, samt Kindern und Unterhalt. Das ist offenbar Absicht. Vorschlag ist, es so zu lassen und beim Übernehmen zu sagen, dass das Privatleben neu beginnt.
- Wer beim Systemwechsel im Westen bleibt, zahlt trotzdem Umzugskosten und kann dadurch ins Minus rutschen. Vorschlag ist, in diesem Fall keine Umzugskosten zu verlangen.

## Funde nach Schwere

Alle Befehle vom Wurzelordner mit `Werkzeug.dll <Befehl>` aus `spiel/redwm/f/werkzeug`. Die Ausgaben liegen in `spiel/redwm/f/funde/` und `liste4/`.

### Schwere A

**Fund 1. Art 1 und 18. Frage nach dem Routennamen kommt endlos wieder.**
- Spieler erlebt eine Frage mit nur einer Antwort („andere“), die danach sofort neu kommt.
- Nachstellen mit `namen 31 151` (Half Dome, 15 Namen vergeben, dreimal neu gefragt). Wird automatisch geantwortet, stürzt das Programm ab.
- Erwartet wird ein Ersatzname. Bekommen wird dieselbe Frage.
- Ursache in `Ruhm/RuhmGeschichte.cs` (FrageNachName, um Zeile 73 bis 95).
- Wo noch? Andere Figuren haben einen Ersatz („Name Route 2“, `Fern/Fernthema.cs`, NameFuer). Nur der Spielerweg hat keinen.
- Vorschlag ist, denselben Ersatz auch beim Spieler zu nehmen.

**Fund 2. Art 1 und 3. Restschuld springt beim Übernehmen hoch.**
- Nachstellen mit `kredit 1` (Restschuld 41.084 wird 64.500), `kredit 2` (19.742 wird 20.000), `trenn 3` (7.392 wird 8.696, 3.098 wird 6.549).
- Erwartet wird die alte Restschuld.
- Ursache in `Geld/GeldKredit.cs`. Bei anderen Figuren wird „schon bezahlt“ nicht mitgeführt, beim Spieler wird damit gerechnet.
- Wo noch? Beim Teilen der Schulden nach einer Trennung.

**Fund 3. Art 11. Zahlfrist wandert nicht mit der Fahrt.**
- Nachstellen mit `frist 5 6` (12 unbezahlte verschobene Fahrten, bei 5 am alten Tag kassiert, 2 Leute herausgeflogen, darunter Leiter), `schieb 5`, `schieb 9`.
- Erwartet wird die Frist zum neuen Termin.
- Wo noch? Siehe Funde 7 und 8.

**Fund 4. Art 28. Stil einer großen Tour geht beim Laden verloren.**
- `stilfund 5 1`. Geplant „ohne Seil“, nach dem Laden „üblich“, die Fahrt endet einen Tag später.
- Ursache in `Fern/Fernfahrt.cs`, der Stil wird nicht gespeichert.

**Fund 5. Art 28. Rettung vergessen.**
- `rettfund 2 3`. Ohne Laden steht „Gerettet 7, Retter 6“ in der Chronik, nach dem Laden nichts.
- Ursache in `Ruhm/RuhmTouren.cs` Zeilen 13 und 18.
- Wo noch? Fund 6. Die Probe bricht nach dem zweiten Fall wegen eines Fehlers im Prüfwerkzeug ab, die zwei Fälle davor sind vollständig.

### Schwere B

**Fund 6. Art 28. „Zurückgelassen“ vergessen.**
- `rettfund 2 3`. Der schlechte Ruf fehlt nach dem Laden (1 wird 0).
- Ursache in `Beziehungen/NachDerTour.cs` Zeile 32.

**Fund 7. Art 3 und 11. Urlaub bleibt beim alten Termin.**
- `schieb 2`, `schieb 5`, `schieb 9`. Fahrt um ein Jahr verschoben, freie Tage bleiben im alten Jahr.
- Wo noch? Funde 3 und 8.

**Fund 8. Art 3 und 11. Fördergeld verfällt bei verschobener und abgesagter Fahrt.**
- `topf 3 schieb`, `topf 4 schieb`. Rest 3.566 (2.822, 2.500, 5.000) wird 0. Ohne Verschieben bleibt er erhalten (`topf 3`).
- Wo noch? Funde 3 und 7.

**Fund 9. Art 3. Wer aufhören will, plant weiter Neues.**
- `rentner2 3 0`, `rentner2 8 0`. Bei 20 von 20 kommen nach dem Entschluss neue Fahrten dazu. Mehr als ein Jahr danach noch 14 selbst angesetzte Fahrten von 3 Leuten (Saat 3) und 17 von 2 (Saat 8). Je 2 von 10 sind nach drei Jahren noch nicht in Rente.
- `rentner2 3 1`, `rentner2 8 1`. Fallen die letzten Fahrten aus, passiert nichts, weil nur eine beendete Fahrt den Ruhestand auslöst.
- Erwartet laut Konzept P291 wird, dass nur Angefangenes zu Ende gebracht wird.
- Ursache in `Ruhm/RuhmKarriere.cs` Zeilen 20 und 67. Die Planung fragt den Entschluss nicht ab.
- Wo noch? Auch beim Aufhören aus Altersgründen (Zeile 70).

**Fund 10. Art 3. Begleitung im Basislager bleibt nach der Trennung.**
- `begleitung 3`. Ohne Trennung kommen 5.932 zurück, nach der Trennung sind sie weg.
- `exbasis 1`. In 6 von 6 Fällen ist die Ex weiter als Begleitung vermerkt und lernt nach der Fahrt das Team kennen.
- Ursache in `Beziehungen/Privatleben.cs` (TrenneSpieler und SpielerIstWitwer legen alles neu an, die Begleitung bleibt).
- Wo noch? Tod des Partners (Geld).

**Fund 11. Art 3. Urlaub nach weitem Umzug doppelt.**
- `urlaub 3`, `urlaub 4`. Anspruch 19 Tage, 27 bezahlt.
- Ursache in `Geld/GeldBeruf.cs` um Zeile 261.

**Fund 12. Art 3. Buchvorschuss wird doppelt zurückgeholt.**
- `buchrest 3`, 4 von 4 Fällen. Unverbrauchtes geht an den Verlag zurück, danach wird der volle Vorschuss noch einmal verlangt.

**Fund 13. Art 3. Bezahlter Mitfahrer fällt aus, sein Lohn verschwindet.**
- `restgeld2 3`, `restgeld2 5`. 3.000 gehen an niemanden. Bei Absage verlieren die Zahler ihren Anteil am Lohn.
- Ursache in `Geld/GeldFahrt.cs` (Teile, um Zeile 119).
- Wo noch? Vermutlich Reisegeld für Eingeladene (nicht nachgestellt, Verdacht).
- Vorschlag ist, den nicht verdienten Lohn an die Zahler zurückzugeben.

**Fund 14. Art 3. Gutschrift für die gesparte Heimreise bleibt nach der Absage.**
- `weiter 7`, 4 Fälle (69, 72, 8, 275).
- Ursache in `Planung/PlanungRoute.cs` Zeilen 223 bis 226.

### Schwere C

**Fund 15. Art 3. Geliehenes Stück geht am Berg verloren, der Verleiher behält es.**
- `ausstellen 3`, `ausstellen 8`. Zusammen 1 erwartet, 2 bekommen. Ursache in `Geld/GeldAusruestung.cs` um Zeile 200.

**Fund 16. Art 7. Ohne Geld verschwindet Gepäck ohne Meldung.**
- `lagern 3`. 500 kg mit 0 M, weder Lager noch Ware noch Frage.

**Fund 17. Art 9. Anzeige der Haushaltskosten passt nicht.**
- `restgeld2 3`. Mit Partner mit eigenem Konto angezeigt 30 und 280, gebucht 15 und 140.

**Fund 18. Art 3. Ex-Ehepartner bleibt Familie.**
- `exfamilie 3`, `exfamilie 8`. Bei Ehen, die schon zu Spielbeginn bestanden, gilt der Ex nach der Trennung weiter als Angehöriger.
- Ursache in `Beziehungen/Familie.cs` Zeile 171, das Merkmal wird nie entfernt. Später geschlossene Ehen setzen es gar nicht.

**Fund 19. Art 9. Falscher Grund bei einer Absage.**
- `grenze26b 1`, 3 Personen (78, 81, 225). Wer gesund ist, aber in Rente oder in Babypause, und gefragt wird mitzukommen, sagt „Ich bin noch nicht wieder gesund.“
- Erwartet wird ein Grund, der zur Lage passt.
- Ursache in `Planung/PlanungMitkommen.cs` Zeile 26. Die Abfrage auf Gesundheit greift zuerst, die Zeile für die Rente dahinter wird nie erreicht.
- Wo noch? Dieselbe Funktion beantwortet auch, wer mitkäme und was jemand sagt.
- Vorschlag ist, Rente und Babypause vor der Gesundheit abzufragen.

## Verdacht (nicht nachgestellt oder nicht sicher ein Fehler)

- V1. Art 11. Gelerntes aus einer Tour in der Nähe wird täglich geleert, bevor das Team zurück ist.
- V2. Art 32. Fördergeld desselben Jahres verfällt zur Hälfte, im nächsten Jahr bleibt der Rest (`Geld/GeldGeber.cs` 383).
- V3. Alpenverein. Im Dezember austreten und wieder eintreten kostet noch einmal 50 (`geldstellen 3`).
- V4. Eine unterstützte Expedition hatte 4 Kletterer bei Plan 3 (Saat 41, Fahrt 4230).
- V5. Bei der Polizei und beim großen Feiern passiert ohne Geld stillschweigend weniger (nur gelesen).
- V6. Fristen unter 14 Tagen bekommen vielleicht keine Erinnerung (nur gelesen).
- Nebenbei. Versicherung wird bei Absage nicht erstattet (Konzept schweigt).

## Fragen an den Auftraggeber

Siehe oben auf der ersten Seite (Übernehmen einer Figur, `Beziehungsthema` SpielerWechselt; Umzugskosten beim Bleiben im Westen, `Expeditionen/Staat.cs` 141, `sprung 11`).

## Je Fehlerart

| Art | Funde | Wie gesucht |
|---|---|---|
| 1 Sonderweg Spieler | 1, 2 | Liste 2 und 3 |
| 3 Übergang nur halb | 2, 7 bis 15, 18 | alle vier Listen |
| 6 Entscheidung ohne Spieler | keiner | nur nebenbei |
| 7 Keine Rückmeldung | 16 | Liste 2 |
| 9 Anzeige passt nicht | 17, 19 | Liste 2 und 3 |
| 10 Falscher Ersatzwert | keiner | Liste 3, nur 408 Stellen nachgerechnet |
| 11 Falscher Zeitraum | 3, 7, 8 | Liste 2 |
| 14 Abgeschaltetes kommt zurück | keiner | Liste 4 |
| 18 Harte Sperre | 1 | Liste 3 und Läufe |
| 28 Nach dem Laden anders | 4, 5, 6 | Liste 1 |
| 5, 15, 19, 26, 29, 30, 32 | keiner (32 nur V2) | nicht gezielt gesucht |

## Listen, geprüft x von y

| Liste | Zeilen | Ergebnis |
|---|---|---|
| 1 Speichern | 3.079 | 881 stimmt, 4 Fund, 2.194 ohne eigenen Stand |
| 2 Bilanz | 253 | 174 stimmt, 41 nur mitgezählt, 14 Fund, 3 Verdacht, 21 keine Stelle |
| 2 davon wichtig (Geld, Schulden, Leute, Plätze) | 165 | 115 stimmt, 41 nur mitgezählt, 8 Fund, 1 Verdacht |
| 3 Grenzwerte | 2.488 | 407 stimmt, 1 Fund, 397 keine Grenze, 1.681 nicht geprüft, gestrichen, 2 nicht geprüft |
| 3 davon Geld | 198 | 172 stimmt, 1 Fund, 23 keine Grenze, 2 nicht geprüft |
| 3 davon Verbote und Erlaubnisse | 119 | 114 stimmt, 5 keine Grenze |
| 3 davon Fristen | 283 | 79 stimmt, 18 keine Grenze, 186 nicht geprüft, gestrichen |
| 3 davon Leute | 309 | 35 stimmt, 125 keine Grenze, 149 nicht geprüft, gestrichen |
| 3 davon übrige Rechenschritte | 1.579 | 7 stimmt, 226 keine Grenze, 1.346 nicht geprüft, gestrichen |
| 4 Wer noch da ist | 1.040 | 102 stimmt, 83 Speicher je Person, 544 ohne Personen, 3 Fund, 308 nicht erreicht |

„Nur mitgezählt“ heißt, die Summe ging nach jedem Schritt auf, die einzelne Stelle wurde nicht für sich gerechnet.

## Was nicht geprüft werden konnte

- Liste 3, die gestrichenen Stellen. Die Proben sind `grenze`, `grenze2` bis `grenze40`, die Ausgaben liegen in `spiel/redwm/f/liste3/`, jede Zeile mit ihrem Stand in `liste3/ergebnis.tsv`.
- `Zeit/ZeitthemaBerg.cs` 150 (Geld): braucht eine große fremde Expedition auf der Karte des Spielers, nicht nachgestellt.
- `Fern/Fernblick.cs` 236 (Geld): die Schwelle wählt nur den Speicherplatz in der Sichtrechnung, nicht nachgestellt.
- Bei einer Probe (`grenze36`) gab es 10 Abweichungen zu `Expeditionen/Leiter.cs` 32: Das Geld reichte, ein späterer Schritt lehnte trotzdem ab. Nach meiner Einordnung kein Fehler.
- Bei Fotos unter Bekannten (`Geld/GeldAusruestung.cs` 289) kam keine passende Lage zustande.
- 308 Listen in Liste 4, meist Ergebnisobjekte einzelner Bergereignisse, Kindheit und Arbeitsspeicher von Rechnungen.
- Nicht gebaute Teile laut Abschnitt 11.

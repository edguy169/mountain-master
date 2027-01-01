# Notizen RED Prototyp, Prüfer 1 (Arbeitsstand)

Bedienung: treiber.py (echte Knöpfe in Chrome, echter Kern). Notlagen werden, wo nötig, mit der Probe
der Programmierer (kern.tests/Rettung/Notprobe.cs, Zeile "!not ...") hergestellt, danach nur Knöpfe.

## Spiele
1. g01 Saat 201, Eiger Westflanke 1966, zu fünft. Ziel: Verletzten holen und hinunterbringen. Notlage "voraus".
   gespeichert/geladen gleich; umgekehrt nach der Rettung; Warnung übergangen (Aufbruch im Sturm). Ende: Bericht.
2. g02 Saat 202, Eiger Westflanke 1985, zu viert. Ziel: Rettung anfangen und abbrechen. Notlage "partner".
   gespeichert/geladen mitten im Einsatz gleich; abgebrochen; Warnung übergangen. Ende: Bericht.
3. g03 Saat 203, Everest Südsattel 1975, Belagerung, 8+20, ohne Sauerstoff, selbst eingeteilt. Ziel: Vermisste suchen.
   Notlage "fehlt". gespeichert/geladen bei offener Frage gleich; abgeblasen. Ende: Bericht.

## Vorläufige Funde (Saat, Stelle)
F01 B Bericht verschweigt die Rettung, "You turned back" obwohl gerettet (g01, g02).
F02 A abgebrochene Rettung: Zurückgelassener steht mit Beinbruch am Startplatz im Team (g02, Saat 202, 3.7.1985).
F03 B Abbruch: "Nobody to explain it to. That is the good thing about being alone." beim Zurücklassen; "snow is hard and quick" bei Gewitter (g02).
F04 B "Sauerstoff: Nein", Packseite plant trotzdem Flaschen, 36 in Lager 8 (g03).
F05 = alt 93 nicht behoben: Packseite 8 Lager (5.930 bis 8.360), Expedition 10 Lager (6.123 bis 8.565).
F06 B "Hans and Hans", gleiche Vornamen, Frage "Treat the injuries first" dreimal ohne Namen (g03).
F07 B Tag 12: "Nobody else is coming along any more", 5 gesund, niemand auf bleibt unten; Grund nicht genannt.
    Verdacht Ursache: ohne Flasche 1975 "unmöglich" (HaeltFuerMoeglich), ExpeditionMorgen.cs 203.
F08 B Nach der Rettung: Mann mit Beinbruch bricht wieder mit auf, niemand sagt etwas; "Wait for better weather about 96 hours" am Bahnhof "too dangerous" (g01).
F09 C Rettung: Regen-Satz bei clear (berg.fels_nass), Nachtsatz um 7 Uhr (berg.nacht), "still dark" um 8 Uhr (g03), "That was the whole thing" (g01), "No summit today"/"up again" mit Beinbruch (g03).
F10 C "Go along with the others" ohne zu sagen, was die anderen wollen (g01 Saat 201 15 Uhr, g02).
F11 B/C "goes down to get help" nennt einen, zwei verschwinden aus der Seilschaft (g01, g02), nachprüfen.
F12 C Packen: Charles Ryan trägt zweimal "Piton set with hammer"; drei Aid ladders für Westflanke (g01).

## Alte Funde bisher
18 behoben (Frage nach Laden bleibt offen). 37 behoben (selbst einteilen geht). 93 nicht behoben.

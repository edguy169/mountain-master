F1 (A, Art 28/11) _tourtag (Koerper/SpielkernKoerper.cs:49) nicht gespeichert; Teams/SpielkernTeams.cs:133 Aufbruch nimmt ihn; SpielkernTour.cs:50-52 StelleGruppe(neu=false). Repro: Werkzeug route 8 4 (4/4 Fehler "un-representable DateTime", ohne Laden ok); danach Routenwechsel verloren, alte Route. Wo noch: NachErkundung (SpielwerteExpedition.cs:96) - nur gelesen, nicht nachgestellt. Ohne Laden: nimmt Tag des letzten BeginneTour statt übergebenen Tag.
F2 (C, Art 28) Offene Frage "keine Lager möglich" vor Tourbeginn ist nach Laden weg. Seiten/SpielkernSeiten.cs:77 stellt "ueber=frage" nur wenn TourLaeuft. Repro: Werkzeug knopf 65 (Halt 201), auch ladbar knopf 74/52, 85/13. Wo noch: nur diese Frage kommt ohne laufende Tour (SpielwerteTour.cs:41).
NICHT Fund: szenen 28 Halt 4 (Frage weg nach Laden) - entsteht nur durch eingeschleusten Beinbruch während offener Frage.
NICHT Fund: leere Routenliste nach Laden - Ansicht lädt noch (laedt=true).
NICHT Fund: Würfeln beim Laden mit offener Frage: 36 Spiele, Verlauf gleich (Werkzeug wuerfeln 40).
OK Kaputt-Test: 1709 beschädigte Dateien in 7 Spielständen (6 gelaufen), 852 abgelehnt ohne Spur im laufenden Spiel, 857 geladen; 0 danach verändert, 0 andere Ausnahme. Werkzeug kaputt.
OK Ladbar knopf: siehe lA.log; expedition/szenen/abenteuer Spiele 0-38 ohne Ladefehler (ab 39 Arbeitsspeicher des Werkzeugs voll).

F3 (B, Art 26, auch 30): Pause nimmt nicht ab. daten/koerper.json pause [8,4,4,2], Koerperregeln.cs:280 nimmt immer _pause[0]. Konzept Z. 7492-7495 und 7683. Befehl Werkzeug rast: 1..6 h je Stunde 7.94; 6 h = 47.62 statt 24.
 Wo noch: Raste (Tour, Expedition ExpeditionTag 352/425, Marsch 228, Abenteuer AbenteuerTag 123/201, AbenteuerNot 93, SitzeFest unter 7000 m = 16 h Rast), Vorausschau BergtourZeit.cs:47.
 Dazu: RastStunden wird nicht gespeichert (vor 3, nach Laden 0). Heute ohne Wirkung, wirkt sobald F3 behoben ist.
_tote: stimmt (nur nach Ende nicht leer, gelesen + tote 40 Spiele).

F4 (A, Art 28, auch 3): Abenteuer, offene Frage + Laden = Frage weg, ein Tag vergeht von allein. SpielwerteAbenteuer.cs:336 StelleFrageWieder ruft t.Tag(As.Wunsch); der gemerkte Befehl beantwortet die Frage. Nachstellen: abfrage 380 36 (Frage Anlass Ausruestung, nur Umkehren; nach Laden Tag+1, Essen 48->46,3, Wasser 50->40, km zurück), abfrage 392 49 (Wahlen ZumWasser/Umkehren, Spieler verliert die Wahl). gleich abenteuer 0..692: 2 von 693 Spielen.
 Wo noch: Berg StelleFrageWieder (Bergtour.cs:132, Mach(g) neu) - geprüft über gleich knopf, kein Unterschied. Expedition/Marsch speichern Fragen selbst.
F5 (C, Art 28): Nach dem Laden andere/wiederholte Erzählsätze (Erzaehler._eig, _luecke nicht gespeichert). gleich knopf: ~18 von 28 Spielen; ohne Textfelder kein Unterschied in Zahlen/Knöpfen.
F2 Ergänzung: auch Fenster "morgen" und "route" sind nach dem Laden zu (knopf 0 Klick 222, knopf 1 Klick 22, knopf 3 Klick 8).

F6 (C, Art 28): NeuerKletterer._liste (Namensherkunft) nicht gespeichert. Nach Laden würfelt das Aussehen aus einer anderen Herkunft (gleich knopf 51 Klick 9/10: RUSSISCH -> null, Gesicht asiatisch statt europäisch). Wo noch: Talent/Schwerpunkt und Eigenschaften würfeln (NeuerKletterer.cs:226/245), fertiger Kletterer bekommt Namensliste (:360), gelesen.

F7 (B, Art 28, auch 3): Berggruppe.Leiter wird nicht gespeichert (BergtourSpeicher.cs; gesetzt SpielkernLeiten.cs:196). Befehl fuehrung 8: 118-mal geladen, 116-mal Leiter weg; 7 von 1539 Umkehrzeit-Entscheidungen anders (z.B. expedition 0, Kletterer 7: vorher hält er nicht, nachher doch). Benutzt in BergtourEntscheiden.cs:288. Wo noch: Neben/Spalte kopieren den Leiter (BergtourAndere.cs:66, BergtourEntscheiden.cs:392).

F8 (C, Art 28, auch 9): Nach freiem Klettern einer Route mit Pendeln steht im Bericht "..., free"; nach Zumachen und Öffnen fehlt ", free" (Gleich knopf 88, Befehl bericht 88 209). Ursache: beim Laden geht die freie Linie (Planlinie.Umgeht) verloren; VergissFreieLinie (SpielwerteZiel.cs:83, SpielwerteFrei.cs:31) ist beteiligt (Verdacht für den genauen Weg). Wo noch: Zeile Route auf der Expeditionsseite (SpielwerteExpedition.cs:265).

F9 (C, Art 28, auch 9): Am Berg heißt derselbe Ort nach einem Laden anders: "Camp 1 above the Icefall" wird zu "A spot at 6,050 m" (Zeit, Kraft, Würfel gleich). Befehl nachlauf 94 239 257 bzw. ladebei 94 257 239 (ein einziges Laden bei Klick 239 auf der Expeditionsseite reicht, 18 Klicks später sichtbar). Ursache offen.

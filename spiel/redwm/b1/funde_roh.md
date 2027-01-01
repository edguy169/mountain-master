## F-A Packseite Kindheit: "Start climb" tut nichts (Art 7/16), C
Karriere als Kind, erste selbst geführte Tour (1959, Hochkalter). Knopf hell und aktiv, Klick ändert nichts, keine Meldung. Erst nach Umpacken geht es.
Ursache KinderLos(): if (l.Jetzt is { Id: "packen" }) return Packliste; (SpielwerteKindheit.cs:198). Feld "grund" der Packliste wird nicht gefüllt.
Dazu: Georg sagt "Look who has too much", aber niemand hat zu viel (zu_viel=false, 8.7/11.4/8.4 kg). Foto k1b/016. Zweimal gesehen.
## F-B "the the Schneibstein", "the the Blaueis glacier" (Art 29), C
## Beobachtung: nach Steinschlag Route geändert (Georg zu Ende gezeichnet): Szene "you drew it", Bericht "Route · the normal route" (Art 29/12), C, Text prüfen
## Beobachtung: "Standing among climbers · about 8" / "Level · 3" ohne Erklärung (Art 21)
## F-C Art 6: Übergang Kindheit -> Welt: Wochenplan wird still auf Standard gesetzt (5x Ausdauer abends + Klettergarten), mein Trainingsplan (8 Fels, 3 Ausdauer) weg. B. daten/karriere.json wochenplan_am_anfang; SpielkernKindheit.cs:23. Beruf "Tradesperson": welches Handwerk wurde nie gefragt.
## F-B2 "the the Oberreintal" (zweimal, 16 und 17 Jahre) -> F-B
## F-D "You have no money." bei 1,805 M auf dem Konto (Autokauf; Art 29/21), C. WohnungSeite.cs:41, wo noch AusruestungSeite.cs:65 (Zuwenig). Foto k1b/k1_kzu_wohnung
## prüfen: Wohnung "Buy" rechnet heimlich mit Kredit (WohnungSeite.cs:34 KaufeWohnung(.., kredit)); "1,275 M short" bei 14,400 M und 1,805 M unverständlich
## F-E A: Tourseite Knopf "Buy it, 0 M" bucht in Wahrheit 520 M ab (1,805 -> 1,285), ohne Meldung
K1b, 2.1.1963, Fahrt Totenkirchl Dülfer Route (Vorschlag angenommen). Kauft biwaksack, nachzug, Hängematte, Daunenschlafsack, Steigklemmen, Trittleitern (6 Buchungen 180/60/60/30/150/40).
Ursache Blattseite.cs:148/149: Liste aus Braucht(ich,ziel,route,art), Preis aus FehlendeAusruestung(ich,ziel,art) = Braucht(..,"",..) (GeldAusruestung.cs:152-157). Foto k1b/031_fahrt.
Dazu Art 12: Bigwall-Ausrüstung (Trittleitern, Steigklemmen, Nachzugsystem, Schlafplatz in der Wand) für klassische Kletterroute.

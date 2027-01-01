# RED Prototyp gegen das Konzept, Prüfer K2 (K531 bis K1057)

Fester Stand 9b87585d. Am Spiel ist nichts geändert.

## In einfachen Worten

Vieles kommt beim Spieler an: Lager im Schnee und Sturm, Linien selbst ziehen, Haken in den Routen, Punkte und Rekorde, die Wahl zwischen Abstiegen. An mehreren Stellen rechnet das Spiel aber etwas selbst, was der Spieler wählen sollte:

* Die Umkehrzeit legt das Spiel allein fest.
* Wer eine Seillänge vorsteigt und wer an Engstellen überholen darf, entscheidet das Spiel.
* Auf der Expedition hat man als Leiter am Gipfeltag nichts zu sagen, und um fremde Seile oder Lager fragt das Spiel selbst.
* Wer nicht Leiter ist, kann trotzdem den eigenen Auftrag ändern, auch auf "Go for the summit".
* Ohne Funk sieht und führt man alle Gruppen wie mit Funk.
* Die Gruppe macht beim Planen keine Gegenvorschläge, und ein Anführer zählt nicht.
* Einen Schaden am fest verlegten Seil bekommt man nicht zu sehen.

## Wie geprüft wurde

Jede Zeile hat eine Stelle im Programm als Nachweis. Der größere Teil ist im Programm und in den Zahlen nachgeschlagen, durchgeklickt habe ich nur einen Teil (Szenen, Spiel als Mitglied, Spiel ohne Funk). Der Fund 23 war falsch und ist gestrichen, deshalb fehlt die Nummer.

## Lücken der Regelliste (Stichprobe)

* Die Abenteuer stehen gar nicht in der Liste, obwohl man sie spielen kann. Stichprobe: Nachschub, Kamele, Essen, Schlitten, Funk und Alleingang kann man wählen.
* Der Streik der Träger fehlt in der Liste. Im Spiel gibt es ihn mit allen drei Wahlen.
* "Ein Nachbarberg geht auch" zum Anpassen fehlt in der Liste und im Spiel (Fund 25).

## Noch zu entscheiden

1. Für die echten Routennamen sieht das Konzept einen Schalter vor, die Einstellungen haben keinen (K626). Mein Vorschlag: so lassen, bis die Namen übersetzt sind.
2. Über 6800 m macht das Spiel erst nach drei Lasten hintereinander zwei Tage Pause, nicht nach jeder (K697). Schon als Frage 5 im Bericht zum Everest gestellt. Mein Vorschlag: so lassen.

**Stand:** 527 von 527 Zeilen geprüft, 0 offen. Davon sind 21 nicht über das Spiel prüfbar (Karriere, Geld, Zielzahlen, Technik). Funde: 0 schwer (A), 14 mittel (B), 17 klein (C).

## Funde

| Nr | Schwere | Regel | Was fehlt | Was der Spieler merkt | Nachweis | Vorschlag |
| --- | --- | --- | --- | --- | --- | --- |
| F1 | B | K666 | Die Umkehrzeit kann man nirgends einstellen, und vor dem Losgehen steht sie nirgends. Reserve nur bei der Expedition, "Lager wenige, normal, viele" gar nicht. Die Planung nennt keinen Grund für ihre Vorschläge. | Man erfährt die Umkehrzeit erst, wenn sie da ist. Das Spiel hat sie allein festgelegt. | Bergtour.SetzeUmkehrzeit (kern/Entscheiden/Bergtour.cs 264), SpielkernLeiten.cs 225. Ziel-Seite und Planung haben keine Zeile dafür. | Auf der Ziel-Seite eine Zeile Umkehrzeit in Stundenschritten, vorbelegt mit dem Vorschlag. |
| F2 | B | K669 | Beim Planen bringen Begleiter nie einen eigenen Weg ein. | Man hört nur "ohne uns" oder plant neu. Ein Gegenvorschlag kommt nie. | SpielwerteGruppe.Einwand_vor_dem_Start ruft Gruppenplan.Plane immer mit nurIdee. | Gegenvorschlag der Gruppe als weitere Antwort auf der Einwand-Seite. |
| F4 | B | K672 | Der Anführer einer Gruppe ab vier wird berechnet und dann nicht übernommen. | Eine gewöhnliche Tour hat keinen Anführer, auch wenn einer weit vorne liegt. | Gruppenergebnis.Anfuehrer aus Lagerplaner.Anfuehrer wird nie gelesen. Einen Führer gibt es nur beim Anschluss an andere (BergtourAndere.cs 60). | Beim Start der Tour in die Gruppe übernehmen. |
| F5 | B | K674, K675 | Die Regeln, in welcher Reihenfolge ein Plan geändert wird, ruft niemand auf. Ebenso Ruhetage, Rückschlag, Erkunden vorab. | Klappt ein Plan nicht, schlägt niemand vor, früher zu starten, mehr Reserve oder mehr Leute mitzunehmen oder die Route zu wechseln. | Umplanen.Aenderungen, Ruhetage, Rueckschlag, FaehrtHin, ErstErkunden ohne Aufrufer. Nur WasJetzt wird benutzt. | Nach einer gescheiterten Tour die Vorschläge in dieser Reihenfolge anbieten. |
| F9 | B | K539 (S4e) | Vorräte in den Lagern der Expedition verderben nie und verwehen nie. Verloren geht nur, wenn Lawine, Eis oder Sturm das Lager zerstören | Essen und Flaschen liegen beliebig lange unversehrt. | Lagerbuch.LegeAb, Iss, BaueAb werden nie erreicht. Die Lager führen eigene Zahlen, nur Zerstörung oder Essen nimmt etwas weg. | Die Lager der Expedition an das Lagerbuch anschließen. |
| F13 | B | K680, K706, K717 (S4e) | Wer nicht leitet, kann auf der Expedition im Morgenblatt seinen eigenen Auftrag frei ändern, auch auf 'Go for the summit'. Es fragt niemanden und zählt nicht als Ablehnen | Als einfaches Mitglied ignoriert man den Leiter ohne Folgen und macht sich selbst zum Gipfelteam, statt sich zu melden | SpielwerteExpedition.DarfEinteilen (eigene Gruppe reicht) und MorgenFertig ohne LehntAb; ExpeditionMorgen.SchickeZumGipfel prüft den Leiter nicht. Nachgespielt: redprotoK2/lauf2 'mitglied' an Cho Oyu, Mont Blanc, Marmolada (Gipfelteam danach nur das eigene Mitglied) | Für Nichtleiter: anderes als den Befehl wie 'Stay here today' zählen lassen, Gipfel nur als Melden beim Leiter |
| F17 | B | K703, K702 (S4e) | Ohne Funk sieht man trotzdem jede Gruppe in jedem Lager, und als Leiter gibt man ihnen Befehle | Die Wahl 'Radios' hat kaum Folgen, man führt auch ohne Funk wie mit | Expeditionsseite 'gruppen' und SpielwerteExpedition.DarfEinteilen fragen den Funk nicht. Nachgespielt: redprotoK2/lauf2 'funk 5' (Funk Nein, Spieler im Lager 1 befiehlt dem Basislager) | Ohne Funk bei anderen Lagern nur letzten bekannten Stand zeigen und Befehle erst bei Wiedersehen |
| F19 | B | K719 (S4e) | Die Dauerliste für ruhige Tage gibt es nicht zum Anklicken. Das Programm liest sie, aber niemand füllt sie | Man muss jeden ruhigen Tag neu wählen oder ruht einfach | Expeditionsteile.cs 91 Dauerliste, nur Laden/Speichern, kein Knopf in der Brücke | Im Morgenblatt 'Do this on quiet days' anbieten |
| F21 | B | K754 (S4e) | Will die Gipfelgruppe nach der Umkehrzeit weiter, soll sie den Leiter über Funk fragen. Ist der Spieler Leiter, wird er nie gefragt, das Spiel antwortet selbst | Als Leiter im Basislager hat man oben am Gipfeltag nichts zu sagen, man liest nur danach, was war | ExpeditionTag.cs 396 bis 410; in SpielwerteExpedition.Frage gibt es keine Funkfrage | Eine Frage 'Let them go on / Call them down' einbauen |
| F24 | B | K779, K780 (S4e) | Um Erlaubnis für fremde Seile, Spur oder Lager fragt das Spiel selbst und antwortet auch selbst. Der Spielerleiter wird nie gefragt und kann nichts anbieten | Ob man andere an die eigenen Seile lässt oder für fremde etwas gibt, entscheidet man nie; man liest nur 'erlaubt' oder 'abgelehnt' | Teilen.Darf/FragNach (kern/Teams/Teilen.cs 62 bis 74); Teamfragenart kennt nur Zusammen und Helfen | Beim Spielerleiter eine Teamfrage stellen (ja, nein, mit Gegenleistung) |
| F26 | B | K922 | Wer vorsteigt, wählt immer das Spiel (der Beste an der Stelle). Nach einem Fehlversuch gibt es kein 'ein anderer steigt vor', auch nicht an einer neuen Stelle | Man kann weder sich selbst noch den Partner vorschicken | Vorgehen.Vorn wird am Berg nie gesetzt, Person.cs Was hat keine solche Wahl; Konzept Tabelle 'Alle Lagen am Berg' | Bei Neue Stelle und Gescheitert eine Wahl 'wer geht vor' |
| F27 | B | K895 | An Engstellen entscheidet das Spiel, ob man vorbeilässt oder überholt, auch für den Spieler | Man liest nur, dass überholt oder vorgelassen wurde, und wird nicht gefragt | Teams/Gemeinschaft.cs Besetzt (Vorlassen automatisch), keine Teamfrage dafür; Konzept: Andere Gruppe in der Nähe, vorbeilassen, überholen | Ist der Spieler in einer der beiden Gruppen, fragen |
| F28 | B | K997,K1050 | Andere Teams gehen am Berg des Spielers nie eine kurze Route in der Wand mit Abseilen | In einer Wand trifft man nie ein Team, das nur ein Stück klettert und abseilt | SpielkernTeams.LegeTeamAnDerWandAn wird nirgends aufgerufen (SpielwerteTour.cs 44 legt nur ganze Routen an) | Beim Anlegen anderer Teams diese Funktion nutzen |
| F32 | B | K1026 | (S4e) Wer am fest verlegten Seil einen Schaden bemerkt, bekommt keine Wahl (trotzdem dranhängen, selbst klettern, flicken, umkehren). Das Spiel merkt sich nur, dass jemand zum Ausbessern geschickt werden soll. | Man erfährt nicht, dass das Seil vor einem angescheuert ist, und kann nichts dagegen tun. | ExpeditionTag.cs 162, Expeditionskarte.cs 264 bis 272. "Flicken" kommt am Berg als Wahl nirgends vor (Person.cs 53, nie benutzt). | Beim Bemerken eine Szene mit den vier Wahlen zeigen. |
| F3 | C | K671 | Die Aufgaben ohne Chef (Route, Wetter, Packen) werden berechnet und nirgends benutzt. | Man erfährt nie, wer was übernommen hat, und es ändert nichts. | Gruppenergebnis.Aufgaben wird gesetzt und nie gelesen. | Auf der Team-Seite anzeigen und beim Packen und Wetter verwenden, oder im Konzept streichen. |
| F6 | C | K919 | Das Können anderer soll man erst nur ungefähr kennen. Man sieht es sofort genau. | Bei jedem Fremden stehen alle zehn Werte als Zahl. | Team-Seite. daten/kennen.json liest nur die Karriere. | Spanne 3, nach ein bis zwei gemeinsamen Touren 1, dann genau. |
| F7 | C | K593 | Der Pfeil für die Stufe wirkt nicht auf "Random team". | Man stellt Elite ein, würfelt ein Team und bekommt trotzdem eine andere Stufe. | SpielwerteTeam.TeamWuerfeln ruft Gewuerfelt immer ohne Stufe. Über "aus Vorlage" geht es einzeln. | Eine Zeile "Stufe: passend zur Route oder fest" und sie beim Würfeln beachten. |
| F8 | C | K567 | Eine bewölkte Nacht lässt den Schnee nicht weich bleiben. | Nach bedeckter Nacht ist der Firn morgens so hart wie nach klarer. | Welt/Schnee.cs Weich rechnet nur mit der Temperatur. | Bei bewölkter Nacht die Zeit bis hart verlängern. |
| F10 | C | K599, K835, K837 | Szenen haben bis zu acht Sätze statt höchstens vier. "Turn back" zeigt neben den anderen Wahlen keine Dauer. | Lange Textblöcke, und man weiß nicht, wie lange das Umkehren braucht. | 40 Läufe über die Knöpfe: bei mehreren Wahlen steht an "Go on", "Bivouac" und "Go around it" eine Zeit, an "Turn back" nicht. | Nach vier Sätzen abschneiden, auch beim Umkehren die Zeit bis unten zeigen. |
| F11 | C | K947 | Die 6 Punkte für die passende Rolle bekommt weiterhin niemand. | Wer in der Gruppe etwa fürs Wetter zuständig ist, hat dabei nicht mehr Gewicht. | Bergtour.Rolle wird nirgends gesetzt. | Aus den Aufgaben von F3 setzen. |
| F12 | C | K985 | Dass weit entfernte Teams auf der Route einen Verschollenen finden, kommt im Spiel nie vor. | Ein Toter abseits der eigenen Wege wird von anderen nie gefunden. | Verschollene.FernVorbei ruft nur eine Prüfung auf. | Beim Jahreswechsel oder bei anderen Gruppen aufrufen. |
| F14 | C | K680 (S4e) | Vertraut der Leiter dem Spieler, soll er ihm einen Teil der Planung geben können (zum Beispiel alle Lasten). Das gibt es nicht | Als Mitglied plant man nie selbst etwas, egal wie sehr der Leiter einem vertraut | SpielwerteExpedition.KannEinteilen nur für den Leiter, Materialchef hat nur Eignung (Rollen.cs) | Ab hohem Vertrauen dem Materialchef die Lasten zum Einteilen geben |
| F15 | C | K686 (S4e) | Auf Anpassungsrunde schicken kann man nur, wenn der Vorschlag heute von diesem Lager schon eine enthält | Will man selbst jemanden zum Anpassen hinaufschicken, fehlt der Knopf oft. Man kann nur die Zahl der Runden in der Planung stellen | SpielwerteExpedition.Aufgaben: Anpassen kommt nur über x.Vorschlag() in die Liste | 'Acclimatize' immer anbieten, wenn das nächste Lager steht |
| F16 | C | K689 (S4e) | Dass Ausbessern halb so lang dauert wie neu legen, rechnet niemand. Die Zahl 0,5 wird gelesen und nie benutzt. Gerissene oder angeschlagene Seile werden beim Prüfen in der reinen Gehzeit wieder gut | Kaum etwas, Seile sind nach dem Prüfgang sofort heil | daten/bewegung.json ausbessern_mal, Bewegungsregeln.AusbessernMal ohne Aufrufer; ExpeditionTag.cs 68 bis 70 | Beim Prüfen je beschädigtem Stück die halbe Legezeit dazuzählen |
| F18 | C | K714 (S4e) | Reden, Mut machen und Streit klären soll niemand befehlen können. Der Leiter kann im Morgenblatt andere dafür einteilen | Man schickt Leute zum Reden oder Versöhnen wie zum Tragen | SpielwerteExpedition.MorgenFertig teilt diese drei für alle gewählten Leute ein, ohne Prüfung | Diese drei nur für die eigene Figur anbieten |
| F20 | C | K734 (S4e) | Auch wenn der Spieler leitet, führt das Spiel seine Gespräche jeden Tag selbst (Mut machen, Streit klären), ungefragt | Man hat als Leiter schon geredet, ohne es gewählt zu haben; das Blatt 'Talk to someone' kommt obendrauf | ExpeditionMorgen.Gespraeche (Zeile 108), läuft auch bei Spielerleiter und bei Selbst einteilen | Beim Spielerleiter nur vorschlagen, ausführen über das Morgenblatt |
| F22 | C | K738 (S4e) | Wann am Gipfeltag losgegangen wird, legt das Spiel allein fest, auch wenn der Spieler führt | Die Uhrzeit, von der alles abhängt, kann man nicht früher oder später legen | Leiterregeln.Aufbruch, ExpeditionWillen.cs 91, keine Frage und keine Zeile dazu; Konzept um Zeile 3355 gibt die Wahl früher oder später | Beim Gipfeltag die vorgeschlagene Uhrzeit zeigen und verschieben lassen |
| F25 | C | Lücke, Konzept um Zeile 4030 (P173) | 'Ein Nachbarberg geht auch' (erste Anpassungsrunde auf einem leichten Berg daneben) gibt es nicht und steht in keiner Regelzeile | Man passt sich immer nur am eigenen Berg an, auch wenn der Weg zu Lager 1 gefährlich ist | Kein Nachbarberg in kern/Leiten | Als Wahl in die Anpassungszeile der Planung, oder in die Regelliste als offen |
| F29 | C | K808 | Bei der Wahl des Weges hinunter steht nichts über Gefahr, und kein Weg wird als der sicherste bekannte vorgeschlagen. Die Liste ist nach Länge geordnet. | Man wählt den Abstieg nach Zeit, Seil und Grad, nicht danach, wie gefährlich er ist. | SpielwerteZurueck.cs 128 bis 150 (Abstiege, Abstiegssatz). | Je Weg die Meinung des Kletterers zur Gefahr dazuschreiben und den sichersten markieren. |
| F30 | C | K813, K822 | (S4e) In der Expedition merken sich nach einem tödlichen Unglück alle die Stelle dauerhaft und für jede Ursache gleich, statt nach Ursache befristet (Lawine 5 Tage, Steinschlag 2 Wochen) und nur wer davon weiß. | Nach einer Lawine bleibt die Stelle für die ganze Expedition gleich gefährlich, auch für Leute, die nichts davon gehört haben. | ExpeditionTag.cs 17 bis 25 (MerkeBahn, Gemerkt mal 2). Das befristete Merken (EigeneKarte.Passiert) wird nur auf der Einzeltour gerufen. | In der Expedition dieselbe Regel wie auf der Einzeltour benutzen. |
| F31 | C | K843 | Wie lange der Vorsteiger sichert und wie schnell er geht, ändert sich nur bei Waghalsigen und Vorsichtigen. Ehrgeizig, abenteuerlustig und stur wirken nicht, obwohl das Konzept sie nennt. | Ein ehrgeiziger oder sturer Vorsteiger legt genauso viel Sicherung wie ein gewöhnlicher. | Geher.cs 136 bis 142 (Wagemut), Sicherung.cs 68. | Dieselben Werte wie bei der Gefahrengrenze auch auf die Sicherungszeit anwenden. |

## Alle Zeilen

Rechnet und Spieler: ja, halb, nein, Strich heißt nicht prüfbar, leer heißt noch offen.

| Nr | Rechnet | Spieler | Fund | Nachweis |
| --- | --- | --- | --- | --- |
| K531 | ja | ja | - | Lagerregeln/Lagerbuch, Expeditionskarte.Nacht, ExpeditionNot (Meldungen zelt_beschaedigt, zelt_kaputt, lager_verschneit, lager_weg) |
| K532 | ja | ja | - | Lagerregeln/Lagerbuch, Expeditionskarte.Nacht, ExpeditionNot (Meldungen zelt_beschaedigt, zelt_kaputt, lager_verschneit, lager_weg) |
| K533 | ja | ja | - | Lagerregeln/Lagerbuch, Expeditionskarte.Nacht, ExpeditionNot (Meldungen zelt_beschaedigt, zelt_kaputt, lager_verschneit, lager_weg) |
| K534 | ja | ja | - | Lagerregeln/Lagerbuch, Expeditionskarte.Nacht, ExpeditionNot (Meldungen zelt_beschaedigt, zelt_kaputt, lager_verschneit, lager_weg) |
| K535 | ja | halb | - | Flachlegen macht der Leiter selbst vor Sturm (ExpeditionNot, Meldung zelte_flachgelegt); keine Wahl, Konzept nennt keine |
| K536 | ja | ja | - | Lagerregeln/Lagerbuch, Expeditionskarte.Nacht, ExpeditionNot (Meldungen zelt_beschaedigt, zelt_kaputt, lager_verschneit, lager_weg) |
| K537 | ja | ja | - | Lagerregeln/Lagerbuch, Expeditionskarte.Nacht, ExpeditionNot (Meldungen zelt_beschaedigt, zelt_kaputt, lager_verschneit, lager_weg) |
| K538 | ja | ja | - | Lagerregeln/Lagerbuch, Expeditionskarte.Nacht, ExpeditionNot (Meldungen zelt_beschaedigt, zelt_kaputt, lager_verschneit, lager_weg) |
| K539 | nein | nein | F9 | Lagerbuch.LegeAb/Iss nie erreicht; Expedition.Lager[].Rationen verdirbt und weht nie |
| K540 | ja | ja | - | Lagerregeln/Lagerbuch, Expeditionskarte.Nacht, ExpeditionNot (Meldungen zelt_beschaedigt, zelt_kaputt, lager_verschneit, lager_weg) |
| K541 | ja | ja | - | Lagerregeln/Lagerbuch, Expeditionskarte.Nacht, ExpeditionNot (Meldungen zelt_beschaedigt, zelt_kaputt, lager_verschneit, lager_weg) |
| K542 | ja | - | - | Kartenbau, Stücke 40x40 km in massive/ |
| K543 | ja | - | - | heute keine zwei gleichen Routen in massiv_01 und massiv_06 nachgezählt |
| K544 | ja | ja | - | Nachgerechnet (Vorprüfung Welt); merkbar über Wege und Stellen |
| K545 | ja | ja | - | Schnee je Höhenstufe, Spuren: Szenensätze berg.spuren, berg.fremde_spur (texte/berg.en.json) |
| K546 | ja | ja | - | Schnee je Höhenstufe, Spuren: Szenensätze berg.spuren, berg.fremde_spur (texte/berg.en.json) |
| K547 | ja | ja | - | Nachgerechnet (Vorprüfung Welt); merkbar über Wege und Stellen |
| K548 | ja | ja | - | Schnee.Weich; Sätze berg.firn_hart, berg.schnee_weich, berg.bruchharsch |
| K549 | ja | ja | - | Nachgerechnet (Vorprüfung Welt); merkbar über Wege und Stellen |
| K550 | ja | ja | - | Welt/Wetter (nachgerechnet); Wetter in der Kopfleiste und im Wetterbericht |
| K551 | ja | ja | - | Welt/Wetter (nachgerechnet); Wetter in der Kopfleiste und im Wetterbericht |
| K552 | ja | ja | - | Welt/Wetter (nachgerechnet); Wetter in der Kopfleiste und im Wetterbericht |
| K553 | ja | ja | - | Welt/Wetter (nachgerechnet); Wetter in der Kopfleiste und im Wetterbericht |
| K554 | ja | ja | - | Welt/Wetter (nachgerechnet); Wetter in der Kopfleiste und im Wetterbericht |
| K555 | ja | ja | - | Welt/Wetter (nachgerechnet); Wetter in der Kopfleiste und im Wetterbericht |
| K556 | ja | ja | - | Wetter.Dunkel; Lampe in der 3D-Ansicht, Szenen bei Dunkelheit |
| K557 | ja | ja | - | Welt/Wetter (nachgerechnet); Wetter in der Kopfleiste und im Wetterbericht |
| K558 | ja | ja | - | Welt/Wetter (nachgerechnet); Wetter in der Kopfleiste und im Wetterbericht |
| K559 | ja | - | - | Kartenwert, Kartenbau bau.py |
| K560 | - | - | - | Karriere |
| K561 | ja | ja | - | Schnee je Höhenstufe, Spuren: Szenensätze berg.spuren, berg.fremde_spur (texte/berg.en.json) |
| K562 | ja | ja | - | Schnee je Höhenstufe, Spuren: Szenensätze berg.spuren, berg.fremde_spur (texte/berg.en.json) |
| K563 | ja | ja | - | Sätze für fels_nass, fels_vereist, fels_bruechig, eis_weich, eis_hart, blankeis vorhanden |
| K564 | ja | ja | - | Sätze für fels_nass, fels_vereist, fels_bruechig, eis_weich, eis_hart, blankeis vorhanden |
| K565 | ja | ja | - | Sätze für fels_nass, fels_vereist, fels_bruechig, eis_weich, eis_hart, blankeis vorhanden |
| K566 | ja | ja | - | Schnee.Weich; Sätze berg.firn_hart, berg.schnee_weich, berg.bruchharsch |
| K567 | nein | nein | F8 | Schnee.Weich nur nach Temperatur; Wolken zählen nicht |
| K568 | ja | ja | - | Schnee.Weich; Sätze berg.firn_hart, berg.schnee_weich, berg.bruchharsch |
| K569 | ja | ja | - | Steinschlag nach Sonne, Geländeformen stehen im Feld (seite.feld_f_*) |
| K570 | ja | ja | - | Steinschlag nach Sonne, Geländeformen stehen im Feld (seite.feld_f_*) |
| K571 | ja | ja | - | Kartenwert; Yosemite 37 von 37 Routen genau nach Tabelle; Ziel zeigt "Schwerste Stelle" |
| K572 | ja | ja | - | Stellenrechnung, Steckend; am Berg Wahl, beliebig viele Versuche |
| K573 | ja | ja | - | Kartenwert; Yosemite 37 von 37 Routen genau nach Tabelle; Ziel zeigt "Schwerste Stelle" |
| K574 | ja | ja | - | Stellenrechnung, Steckend; am Berg Wahl, beliebig viele Versuche |
| K575 | ja | ja | - | Kartenwert; Yosemite 37 von 37 Routen genau nach Tabelle; Ziel zeigt "Schwerste Stelle" |
| K576 | ja | ja | - | Stellenrechnung, Steckend; am Berg Wahl, beliebig viele Versuche |
| K577 | ja | ja | - | Stellenrechnung, Steckend; am Berg Wahl, beliebig viele Versuche |
| K578 | ja | ja | - | Stellenrechnung, Steckend; am Berg Wahl, beliebig viele Versuche |
| K579 | ja | - | - | Kartenbau bau.py waende_sperren |
| K580 | ja | ja | - | kern/Seiten/Berg Bergansicht (anschauen, Linie, Tour), schritt_zurueck |
| K581 | ja | ja | - | kern/Seiten/Berg Bergansicht (anschauen, Linie, Tour), schritt_zurueck |
| K582 | ja | ja | - | kern/Seiten/Berg Bergansicht (anschauen, Linie, Tour), schritt_zurueck |
| K583 | ja | ja | - | Welt/Wissen; Feld-Antwort mit nie gesehen, unsicher, ziemlich sicher |
| K584 | ja | ja | - | .amberg mit .ansicht 833 px und Szenenspalte |
| K585 | ja | ja | - | daten/ansicht_am_berg.json, Bergansicht.Licht und Leute |
| K586 | ja | ja | - | daten/ansicht_am_berg.json, Bergansicht.Licht und Leute |
| K587 | ja | - | - | heute keine zwei gleichen Routen in massiv_01 und massiv_06 nachgezählt |
| K588 | ja | ja | - | massiv_01_everest ist da, Ziel-Seite Gebiet wählbar |
| K589 | ja | ja | - | Ziel-Seite Jahr, Team-Seite Vorlagen, team_dazu, Bericht am Ende |
| K590 | ja | ja | - | Ziel-Seite Jahr, Team-Seite Vorlagen, team_dazu, Bericht am Ende |
| K591 | ja | - |  | Koerperregeln.cs 160 NachAnmarsch am Ausgangspunkt |
| K592 | ja | ja | - | Ziel-Seite Jahr, Team-Seite Vorlagen, team_dazu, Bericht am Ende |
| K593 | ja | halb | F7 | TeamWuerfeln ruft Gewuerfelt mit stufe null: der Stufenpfeil wirkt nicht auf "Random team" |
| K594 | ja | - |  | NeuerKletterer.cs 204, Startregeln.cs 40, Vorlagen.cs 13 |
| K595 | ja | ja |  | Tour endet am Ausgangspunkt mit Bericht, in Läufen nachgespielt |
| K596 | ja | ja | - | Ziel-Seite Jahr, Team-Seite Vorlagen, team_dazu, Bericht am Ende |
| K597 | - | - | - | Blindprobe neuer Linien, keine Regel für Knöpfe; siehe K1021 |
| K598 | ja | ja | - | Seiten Expedition und Am Berg vorhanden |
| K599 | ja | halb | F10 | 108 Touren: Szenen bis 8 Sätze; "Go on" und "Turn back" ohne Dauer. Graue Knöpfe nennen den Grund |
| K600 | ja | ja | - | 108 Touren: keine doppelte Anzeige gefunden (Packgründe nur beim Draufzeigen) |
| K601 | ja | ja | - | Seiten Ziel, Team, Expedition, Am Berg: höchstens sechs Bereiche |
| K602 | ja | ja | - | daten/gesichter.json, Porträts unterwegs und nach Jahrzehnt |
| K603 | ja | ja | - | daten/gesichter.json, Porträts unterwegs und nach Jahrzehnt |
| K604 | ja | ja | - | daten/gesichter.json, Porträts unterwegs und nach Jahrzehnt |
| K605 | ja | ja | - | daten/gesichter.json, Porträts unterwegs und nach Jahrzehnt |
| K606 | ja | ja | - | daten/gesichter.json, Porträts unterwegs und nach Jahrzehnt |
| K607 | ja | ja | - | daten/gesichter.json, Porträts unterwegs und nach Jahrzehnt |
| K608 | ja | ja | - | daten/gesichter.json, Porträts unterwegs und nach Jahrzehnt |
| K609 | ja | ja | - | Aussehen-Seite: Typ, Gesicht von 30, Haar, Farbe, Bart, Brille, Kopfbedeckung |
| K610 | ja | ja | - | Aussehen-Seite nur Pfeile und Würfel |
| K611 | ja | ja | - | Einstellungen: Sprache, Einheiten, Anzeige |
| K612 | ja | ja | - | 108 Touren: keine internen Namen auf den Seiten gesehen |
| K613 | ja | - | - | Spielstand und Würfel, nicht über Knöpfe zu sehen (Vorprüfung nachgerechnet) |
| K614 | ja | ja | - | Einstellungen: Sprache, Einheiten, Anzeige |
| K615 | - | - | - | Tempoziel, nicht über Knöpfe prüfbar (Windows fehlt) |
| K616 | ja | ja | - | BRUECKE.md, BergSeiten liefert Zeilen je Feld |
| K617 | ja | ja | - | Routenseite: "schaffst du", "schwer für dich", "noch zu schwer" |
| K618 | ja | ja | - | Tagebuch, Bericht, Packliste je Person, neuer Kletterer in vier Schritten |
| K619 | ja | ja | - | Tagebuch, Bericht, Packliste je Person, neuer Kletterer in vier Schritten |
| K620 | ja | ja | - | Tagebuch, Bericht, Packliste je Person, neuer Kletterer in vier Schritten |
| K621 | ja | ja | - | Tagebuch, Bericht, Packliste je Person, neuer Kletterer in vier Schritten |
| K622 | ja | ja | - | Gesichter, Speichern nach jeder Entscheidung |
| K623 | ja | ja | - | Gesichter, Speichern nach jeder Entscheidung |
| K624 | ja | - | - | Spielstand und Würfel, nicht über Knöpfe zu sehen (Vorprüfung nachgerechnet) |
| K625 | ja | ja | - | Klick auf Feld (BergSeiten "feld"): Gelände, frei, mit Haken, Gefahren, Form und Grad, Schlafplatz |
| K626 | ja | ja | - | Drei Einstellungen wie beschlossen; Schalter Routennamen siehe Entscheidung oben |
| K627 | - | - | - | Technik, nicht über Knöpfe prüfbar; kein Netzzugriff im Kern, Windows nicht hier |
| K628 | ja | - | - | Spielstand und Würfel, nicht über Knöpfe zu sehen (Vorprüfung nachgerechnet) |
| K629 | ja | - | - | Spielstand und Würfel, nicht über Knöpfe zu sehen (Vorprüfung nachgerechnet) |
| K630 | ja | - | - | Spielstand und Würfel, nicht über Knöpfe zu sehen (Vorprüfung nachgerechnet) |
| K631 | ja | - | - | Spielstand und Würfel, nicht über Knöpfe zu sehen (Vorprüfung nachgerechnet) |
| K632 | ja | ja | - | Haken (nachgerechnet); Sätze berg.alte_haken, berg.haken_stecken |
| K633 | ja | ja | - | Haken (nachgerechnet); Sätze berg.alte_haken, berg.haken_stecken |
| K634 | ja | ja | - | Haken (nachgerechnet); Sätze berg.alte_haken, berg.haken_stecken |
| K635 | ja | ja | - | Haken (nachgerechnet); Sätze berg.alte_haken, berg.haken_stecken |
| K636 | ja | ja | - | Haken (nachgerechnet); Sätze berg.alte_haken, berg.haken_stecken |
| K637 | ja | ja | - | Haken (nachgerechnet); Sätze berg.alte_haken, berg.haken_stecken |
| K638 | - | - | - | Karriere bzw. Geld, nicht im Prototyp |
| K639 | ja | ja | - | Welt und Gefahren (nachgerechnet) |
| K640 | ja | ja | - | Welt und Gefahren (nachgerechnet) |
| K641 | ja | ja | - | Gefahrenlage.Spalten, bewegung.json umstellen_minuten 5 |
| K642 | ja | ja | - | Übernachten im Seil, Durchnässt: koerper.durchnaesst, Szenensätze |
| K643 | ja | ja | - | Übernachten im Seil, Durchnässt: koerper.durchnaesst, Szenensätze |
| K644 | ja | ja | - | Übernachten im Seil, Durchnässt: koerper.durchnaesst, Szenensätze |
| K645 | ja | ja | - | Lagerregeln Schneehöhle, Meldung lager.schneehoehle_misslungen |
| K646 | ja | ja | - | Welt und Gefahren (nachgerechnet) |
| K647 | ja | ja | - | Verhaeltnisse.Schneegrenzen je Monat |
| K648 | ja | ja | - | Bericht unterscheidet Ausgang; Frei bleibt ohne Hochziehen |
| K649 | ja | ja | - | Wahl "Rush through" am Berg |
| K650 | ja | ja | - | (S4e) Stil "Siege" mit Hochträgern auf der Ziel-Seite |
| K651 | ja | ja | - | Ziel-Seite Zeile "frei" und Stil allein ohne Seil |
| K652 | ja | ja | - | Ziel-Seite Zeile "frei" und Stil allein ohne Seil |
| K653 | ja | ja | - | Ziel-Seite Zeile "frei" und Stil allein ohne Seil |
| K654 | ja | ja | - | Am Berg "Use pitons to pull up", "Go on", "Turn back"; ohne Leiter grau mit Grund |
| K655 | ja | ja | - | Am Berg "Use pitons to pull up", "Go on", "Turn back"; ohne Leiter grau mit Grund |
| K656 | ja | ja | - | Am Berg "Use pitons to pull up", "Go on", "Turn back"; ohne Leiter grau mit Grund |
| K657 | ja | ja | - | Am Berg "Use pitons to pull up", "Go on", "Turn back"; ohne Leiter grau mit Grund |
| K658 | ja | ja | - | Am Berg "Use pitons to pull up", "Go on", "Turn back"; ohne Leiter grau mit Grund |
| K659 | ja | ja | - | Bericht unterscheidet Ausgang; Frei bleibt ohne Hochziehen |
| K660 | ja | ja | - | (S4e) Rollen-Seite mit Pfeilen und "vorschlagen" |
| K661 | ja | ja | - | (S4e) Rollen-Seite mit Pfeilen und "vorschlagen" |
| K662 | ja | ja | - | (S4e) Rollen-Seite mit Pfeilen und "vorschlagen" |
| K663 | ja | ja | - | (S4e) ExpeditionMorgen, Nachrichten nur mit Funk oder Boten |
| K664 | ja | ja | - | (S4e) Expedition-Seite "einteilen" |
| K665 | ja | ja | - | (S4e) ExpeditionMorgen, Nachrichten nur mit Funk oder Boten |
| K666 | halb | nein | F1 | Bergtour.SetzeUmkehrzeit entscheidet still; keine Wahl, vorher nie gezeigt |
| K667 | ja | halb | F22 | Auf der Expedition wird zur Uhrzeit nie gefragt |
| K668 | ja | ja | - | Idee stammt vom Spieler, er plant |
| K669 | halb | nein | F2 | SpielwerteGruppe.Einwand_vor_dem_Start ruft Plane mit nurIdee: Begleiter schlagen nie Wege vor |
| K670 | ja | ja | - | Absager bleiben weg, Gründe werden gezeigt |
| K671 | ja | nein | F3 | Gruppenergebnis.Aufgaben wird berechnet und nirgends benutzt |
| K672 | ja | nein | F4 | Gruppenergebnis.Anfuehrer wird berechnet und nicht übernommen |
| K673 | ja | ja |  | Zielseite worum, Umplanen.WasJetzt, linien.json neu_ab_anteil |
| K674 | nein | nein | F5 | Umplanen.Aenderungen, Ruhetage, Rueckschlag, FaehrtHin, ErstErkunden nie aufgerufen |
| K675 | nein | nein | F5 | Umplanen.Aenderungen, Ruhetage, Rueckschlag, FaehrtHin, ErstErkunden nie aufgerufen |
| K676 | ja | ja |  | SpielkernSpaehen.cs 70 bis 84, Knöpfe 'Wie weiter' |
| K677 | ja | ja |  | Zielseite worum, Umplanen.WasJetzt, linien.json neu_ab_anteil |
| K678 | ja | ja |  | Zielseite worum, Umplanen.WasJetzt, linien.json neu_ab_anteil |
| K679 | ja | ja |  | Zielseite Zeile What matters to you (SpielwerteZiel.cs 140), geht als Gewichte in die Expedition |
| K680 | ja | halb | F13 | SpielwerteExpedition.cs 239/375/404; redprotoK2/lauf2 mitglied |
| K681 | ja | - |  | Expeditionsplaner.cs 108, ExpeditionTag.cs 343; Irrtum ist keine Wahl |
| K682 | ja | ja |  | Planungszeile Reserve vor dem Start (SpielwerteExpedition 435); Charakterreserve Expeditionsplaner.cs 72 |
| K683 | ja | - |  | Expedition.cs 177 Verplant, Expeditionsplaner.Pech |
| K684 | ja | ja |  | Selbst einteilen (KannEinteilen), Essen je Lager auf der Karte, Zustand je Mann, Reserve vor dem Start |
| K685 | ja | - |  | Eichprobe zur Quote, kein Fund |
| K686 | ja | halb | F15 | Morgenblatt, SpielwerteExpedition.Aufgaben |
| K687 | ja | ja |  | Pause und Ausgeruhte: Expedition.KannArbeiten 182, Vorschlag 300ff; Nachweis im Spiel Jetzt-Zeile |
| K688 | ja | ja |  | Expedition.Vorschlag, Lagerplaner.Bedarf 184, Expeditionsplaner.Einteilen 126; Morgenblatt mit Warnung 'solo' |
| K689 | nein | - | F16 | Bewegungsregeln.AusbessernMal ohne Aufrufer |
| K690 | ja | ja |  | Expedition.Vorschlag, Lagerplaner.Bedarf 184, Expeditionsplaner.Einteilen 126; Morgenblatt mit Warnung 'solo' |
| K691 | ja | ja |  | Expedition.Vorschlag, Lagerplaner.Bedarf 184, Expeditionsplaner.Einteilen 126; Morgenblatt mit Warnung 'solo' |
| K692 | ja | ja |  | Expedition.Vorschlag, Lagerplaner.Bedarf 184, Expeditionsplaner.Einteilen 126; Morgenblatt mit Warnung 'solo' |
| K693 | ja | ja |  | Expedition.Vorschlag, Lagerplaner.Bedarf 184, Expeditionsplaner.Einteilen 126; Morgenblatt mit Warnung 'solo' |
| K694 | ja | ja |  | Expedition.Vorschlag, Lagerplaner.Bedarf 184, Expeditionsplaner.Einteilen 126; Morgenblatt mit Warnung 'solo' |
| K695 | ja | ja |  | Expedition.Vorschlag, Lagerplaner.Bedarf 184, Expeditionsplaner.Einteilen 126; Morgenblatt mit Warnung 'solo' |
| K696 | ja | ja |  | Expedition.Vorschlag, Lagerplaner.Bedarf 184, Expeditionsplaner.Einteilen 126; Morgenblatt mit Warnung 'solo' |
| K697 | halb | - |  | Oben: Pause erst nach 3 Lasten 2 Tage (Eichen Everest Frage 5, noch offen) |
| K698 | ja | ja |  | Expedition.Vorschlag, Lagerplaner.Bedarf 184, Expeditionsplaner.Einteilen 126; Morgenblatt mit Warnung 'solo' |
| K699 | ja | - |  | Expedition.Bereit und GemeinsameRuhe (Expedition.cs 411) |
| K700 | ja | - |  | Expedition.Bereit und GemeinsameRuhe (Expedition.cs 411) |
| K701 | ja | - |  | Eichprobe, kein Fund |
| K702 | ja | ja |  | Marsch und Expedition im Kalender |
| K703 | ja | halb | F17 | redprotoK2/lauf2 funk 5 |
| K704 | ja | ja |  | Lagerliste ExpeditionLager.cs 142, Morgenblatt 'im_lager' mit Grund wenn es nicht geht |
| K705 | ja | ja |  | ExpeditionLager.cs (KannHeute 150, Freizeit 175, ImLager 190), ExpeditionTag.cs 535 Ruhetag; Morgenblatt; Absagen und Heim in der Planung |
| K706 | ja | halb | F13 | Melden beim Gipfelteam; Morgenblatt umgeht die Zustimmung |
| K707 | ja | ja |  | ExpeditionLager.cs (KannHeute 150, Freizeit 175, ImLager 190), ExpeditionTag.cs 535 Ruhetag; Morgenblatt; Absagen und Heim in der Planung |
| K708 | ja | ja |  | ExpeditionLager.cs (KannHeute 150, Freizeit 175, ImLager 190), ExpeditionTag.cs 535 Ruhetag; Morgenblatt; Absagen und Heim in der Planung |
| K709 | ja | ja |  | ExpeditionLager.cs (KannHeute 150, Freizeit 175, ImLager 190), ExpeditionTag.cs 535 Ruhetag; Morgenblatt; Absagen und Heim in der Planung |
| K710 | ja | ja |  | ExpeditionLager.cs (KannHeute 150, Freizeit 175, ImLager 190), ExpeditionTag.cs 535 Ruhetag; Morgenblatt; Absagen und Heim in der Planung |
| K711 | ja | ja |  | ExpeditionLager.cs (KannHeute 150, Freizeit 175, ImLager 190), ExpeditionTag.cs 535 Ruhetag; Morgenblatt; Absagen und Heim in der Planung |
| K712 | ja | ja |  | ExpeditionLager.cs (KannHeute 150, Freizeit 175, ImLager 190), ExpeditionTag.cs 535 Ruhetag; Morgenblatt; Absagen und Heim in der Planung |
| K713 | ja | ja |  | ExpeditionLager.cs (KannHeute 150, Freizeit 175, ImLager 190), ExpeditionTag.cs 535 Ruhetag; Morgenblatt; Absagen und Heim in der Planung |
| K714 | ja | halb | F18 | MorgenFertig |
| K715 | ja | ja |  | ExpeditionLager.cs (KannHeute 150, Freizeit 175, ImLager 190), ExpeditionTag.cs 535 Ruhetag; Morgenblatt; Absagen und Heim in der Planung |
| K716 | ja | ja |  | ExpeditionLager.cs (KannHeute 150, Freizeit 175, ImLager 190), ExpeditionTag.cs 535 Ruhetag; Morgenblatt; Absagen und Heim in der Planung |
| K717 | ja | ja |  | ExpeditionLager.cs (KannHeute 150, Freizeit 175, ImLager 190), ExpeditionTag.cs 535 Ruhetag; Morgenblatt; Absagen und Heim in der Planung |
| K718 | ja | ja |  | ExpeditionLager.cs (KannHeute 150, Freizeit 175, ImLager 190), ExpeditionTag.cs 535 Ruhetag; Morgenblatt; Absagen und Heim in der Planung |
| K719 | halb | nein | F19 | Dauerliste ohne Knopf |
| K720 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K721 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K722 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K723 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K724 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K725 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K726 | ja | - |  | Eichprobe, kein Fund |
| K727 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K728 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K729 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K730 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K731 | ja | - |  | Eichproben, kein Fund |
| K732 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K733 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K734 | ja | halb | F20 | ExpeditionMorgen.Gespraeche |
| K735 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K736 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K737 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K738 | ja | nein | F22 | Leiterregeln.Aufbruch ohne Wahl |
| K739 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K740 | ja | ja |  | ExpeditionSuche.cs SucheVermisste: Meldung berg.vermisst erst nach 1 oder 2 Tagen |
| K741 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K742 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K743 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K744 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K745 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K746 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K747 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K748 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K749 | ja | - |  | Eichproben, kein Fund |
| K750 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K751 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K752 | ja | halb | F1 | Umkehrzeit nicht stellbar |
| K753 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K754 | ja | nein | F21 | keine Funkfrage an den Spielerleiter |
| K755 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K756 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K757 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K758 | ja | - |  | Eichproben, kein Fund |
| K759 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K760 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K761 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K762 | ja | - |  | Eichproben, kein Fund |
| K763 | - | - |  | Geld, kein Fund |
| K764 | ja | ja |  | ExpeditionSuche.cs SucheVermisste: Meldung berg.vermisst erst nach 1 oder 2 Tagen |
| K765 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K766 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K767 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K768 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K769 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K770 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K771 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K772 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K773 | ja | - |  | Eichproben, kein Fund |
| K774 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K775 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K776 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K777 | - | - | - | Proben mit Zielzahlen (Eichwerte, Geld), laut Auftrag kein Fund |
| K778 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K779 | ja | nein | F24 | Teilen.cs 62 bis 74 |
| K780 | ja | nein | F24 | Teilen.cs 62 bis 74 |
| K781 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K782 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K783 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K784 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K785 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K786 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K787 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K788 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K789 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K790 | ja | ja |  | kern/Leiten (Akklimatisierungsplaner, Leiterregeln, Aufbruch, Gipfelwahl, ExpeditionNot/Suche/Morgen); Wahlen über Planung, Morgenblatt und Fragen |
| K791 | ja | ja |  | Marsch.cs, SpielkernNotfall.cs 54-64 (Heimweg.Gehe, Boten) |
| K792 | ja | ja |  | Marsch.cs, SpielkernNotfall.cs 54-64 (Heimweg.Gehe, Boten) |
| K793 | ja | ja |  | Marsch.cs, SpielkernNotfall.cs 54-64 (Heimweg.Gehe, Boten) |
| K794 | ja | ja |  | Marsch.cs, SpielkernNotfall.cs 54-64 (Heimweg.Gehe, Boten) |
| K795 | - | - |  | Rechenprobe |
| K796 | ja | ja |  | Gipfelwahl.SagtJa, Knopf 'melden', berg.melden_nein mit Grund |
| K797 | ja | ja |  | Gipfelwahl.SagtJa, Knopf 'melden', berg.melden_nein mit Grund |
| K798 | ja | ja |  | ExpeditionSpaehen.cs 31-64 (SchautErst, Spaehen, Erkunden bis 3 Tage), Lagerliste |
| K799 | ja | ja |  | ExpeditionSpaehen.cs 31-64 (SchautErst, Spaehen, Erkunden bis 3 Tage), Lagerliste |
| K800 | ja | ja |  | ExpeditionMorgen ZuGefaehrlich (Spielerleiter selbst), koerper.json arzt, Verletzungen.cs |
| K801 | ja | ja |  | ExpeditionMorgen ZuGefaehrlich (Spielerleiter selbst), koerper.json arzt, Verletzungen.cs |
| K802 | ja | ja |  | hochtraeger.json, ExpeditionTag 48 |
| K803 | ja | ja |  | hochtraeger.json, ExpeditionTag 48 |
| K804 | ja | ja |  | hochtraeger.json, ExpeditionTag 48 |
| K805 | ja | ja |  | hochtraeger.json, ExpeditionTag 48 |
| K806 | ja | ja |  | Tourwertung, tourwert.json bergwert, Wertregeln.cs 178-191 |
| K807 | ja | ja |  | Tourwertung, tourwert.json bergwert, Wertregeln.cs 178-191 |
| K808 | ja | halb | F29 | SpielwerteZurueck.cs 128-150 |
| K809 | ja | ja |  | KannUmplanen/KannAbstieg, BergansichtLinien.cs 352-370, Linienplaner |
| K810 | ja | ja |  | KannUmplanen/KannAbstieg, BergansichtLinien.cs 352-370, Linienplaner |
| K811 | ja | ja |  | KannUmplanen/KannAbstieg, BergansichtLinien.cs 352-370, Linienplaner |
| K812 | ja | ja |  | KannUmplanen/KannAbstieg, BergansichtLinien.cs 352-370, Linienplaner |
| K813 | halb | ja | F30 | BergtourGehen.cs 170 befristet, ExpeditionTag.cs 17-25 anders |
| K814 | ja | ja |  | Linienplaner, GrauHoechstens, EigeneKarte.ErzaehltVon, erkunden_tage |
| K815 | ja | ja |  | Linienplaner, GrauHoechstens, EigeneKarte.ErzaehltVon, erkunden_tage |
| K816 | ja | ja |  | Erzaehlen.cs 20-52 |
| K817 | ja | ja |  | Erzaehlen.cs 20-52 |
| K818 | ja | ja |  | Linienplaner, GrauHoechstens, EigeneKarte.ErzaehltVon, erkunden_tage |
| K819 | ja | halb | F17 | EigeneKarte.Erfaehrt, ohne Funk trotzdem alles zu sehen |
| K820 | ja | ja |  | Linienplaner, GrauHoechstens, EigeneKarte.ErzaehltVon, erkunden_tage |
| K821 | ja | ja |  | Linienplaner, GrauHoechstens, EigeneKarte.ErzaehltVon, erkunden_tage |
| K822 | halb | ja | F30 | BergtourGehen.cs 170 befristet, ExpeditionTag.cs 17-25 anders |
| K823 | ja | ja |  | entscheiden_am_berg.json suche |
| K824 | ja | ja |  | Szenenfolge.cs 203-231 (Nebensache), Erzaehler.Uhr |
| K825 | ja | ja |  | Szenenfolge.cs 203-231 (Nebensache), Erzaehler.Uhr |
| K826 | ja | ja |  | Szenenfolge.cs 203-231 (Nebensache), Erzaehler.Uhr |
| K827 | ja | ja |  | Gewarnt, warnung_rufen, warnung_funk |
| K828 | ja | ja |  | Szenenfolge.cs 203-231 (Nebensache), Erzaehler.Uhr |
| K829 | ja | ja |  | Szenenfolge.cs 203-231 (Nebensache), Erzaehler.Uhr |
| K830 | ja | ja |  | Szenenfolge.cs, Knopf spielweise |
| K831 | ja | ja |  | Szenenfolge.cs 61-62, Tourende.cs 69 |
| K832 | ja | ja |  | Szenenfolge.cs, Tourende.cs |
| K833 | ja | ja |  | Szenenfolge.cs 61-62, Tourende.cs 69 |
| K834 | ja | ja | - | (S4e) 29 Everest-Läufe: Sätze über andere nennen den Namen, Ankunft nur bei eigener Beteiligung (dazu:) |
| K835 | halb | halb | F10 | Szenen mit mehr als 4 Sätzen |
| K836 | ja | halb | - | "Way down" zeigt deutsche Routennamen; bekannt als Fund 53 (Texte) |
| K837 | ja | halb | F10 | Szenenfolge.cs 378-405, Probe lauf2 |
| K838 | ja | ja |  | Texte berg.heiterer_moment, berg.markante_stelle |
| K839 | ja | ja |  | Texte berg.heiterer_moment, berg.markante_stelle |
| K840 | ja | ja | - | ereignisliste; Sturmfrage hinaus/drinnen |
| K841 | ja | ja |  | Szenenwahlen, szenen.json, Bewegung |
| K842 | ja | ja | - | ereignisliste; Sturmfrage hinaus/drinnen |
| K843 | halb | ja | F31 | Sicherung.cs 68, Geher.cs 140 |
| K844 | ja | ja |  | Sicherung.cs Bohrhaken, berg.kaum_sicherung Beobachter.cs 152 |
| K845 | ja | ja |  | Sicherung.cs Bohrhaken, berg.kaum_sicherung Beobachter.cs 152 |
| K846 | ja | ja |  | Szenenwahlen, szenen.json, Bewegung |
| K847 | ja | ja |  | Unterwegs.cs 115-118 und 287 |
| K848 | ja | ja |  | Unterwegs.cs 115-118 und 287 |
| K849 | ja | ja |  | bewegung.json, koerper.json naesse, lager.json schneehoehle |
| K850 | ja | ja |  | Steckend.cs 180-200, haken.json |
| K851 | ja | ja |  | Steckend.cs 180-200, haken.json |
| K852 | ja | ja |  | Steckend.cs 180-200, haken.json |
| K853 | ja | ja |  | haken.json, Hakenbuch |
| K854 | ja | ja |  | haken.json, Hakenbuch |
| K855 | ja | ja |  | Steckend.cs 180-200, haken.json |
| K856 | - | - | - | Proben mit Zielzahlen, laut Auftrag kein Fund |
| K857 | ja | ja |  | bewegung.json, koerper.json naesse, lager.json schneehoehle |
| K858 | ja | ja |  | bewegung.json, koerper.json naesse, lager.json schneehoehle |
| K859 | ja | ja |  | ExpeditionTag.cs 360-376, Meinung in Szenen |
| K860 | ja | ja |  | verfassung.json, koerper.json, Gemuet.cs Erlebt/Tag, Aufrufe in BergtourGehen, Marsch, ExpeditionTag, LeuteGesundheit |
| K861 | ja | ja |  | verfassung.json, koerper.json, Gemuet.cs Erlebt/Tag, Aufrufe in BergtourGehen, Marsch, ExpeditionTag, LeuteGesundheit |
| K862 | ja | ja |  | verfassung.json, koerper.json, Gemuet.cs Erlebt/Tag, Aufrufe in BergtourGehen, Marsch, ExpeditionTag, LeuteGesundheit |
| K863 | ja | ja |  | verfassung.json, koerper.json, Gemuet.cs Erlebt/Tag, Aufrufe in BergtourGehen, Marsch, ExpeditionTag, LeuteGesundheit |
| K864 | ja | ja |  | verfassung.json, koerper.json, Gemuet.cs Erlebt/Tag, Aufrufe in BergtourGehen, Marsch, ExpeditionTag, LeuteGesundheit |
| K865 | ja | ja |  | verfassung.json, koerper.json, Gemuet.cs Erlebt/Tag, Aufrufe in BergtourGehen, Marsch, ExpeditionTag, LeuteGesundheit |
| K866 | ja | ja |  | verfassung.json, koerper.json, Gemuet.cs Erlebt/Tag, Aufrufe in BergtourGehen, Marsch, ExpeditionTag, LeuteGesundheit |
| K867 | ja | ja |  | verfassung.json, koerper.json, Gemuet.cs Erlebt/Tag, Aufrufe in BergtourGehen, Marsch, ExpeditionTag, LeuteGesundheit |
| K868 | ja | ja |  | verfassung.json, koerper.json, Gemuet.cs Erlebt/Tag, Aufrufe in BergtourGehen, Marsch, ExpeditionTag, LeuteGesundheit |
| K869 | - | - |  | Rechenproben |
| K870 | - | - |  | Rechenproben |
| K871 | ja | ja |  | verfassung.json, Gemuet.cs, BergtourEntscheiden.cs 251, Meldungen berg.schreck/schock/panik |
| K872 | ja | ja |  | verfassung.json, Gemuet.cs, BergtourEntscheiden.cs 251, Meldungen berg.schreck/schock/panik |
| K873 | ja | ja |  | verfassung.json, Gemuet.cs, BergtourEntscheiden.cs 251, Meldungen berg.schreck/schock/panik |
| K874 | ja | ja |  | verfassung.json, Gemuet.cs, BergtourEntscheiden.cs 251, Meldungen berg.schreck/schock/panik |
| K875 | ja | ja |  | verfassung.json, Gemuet.cs, BergtourEntscheiden.cs 251, Meldungen berg.schreck/schock/panik |
| K876 | ja | ja |  | verfassung.json, Gemuet.cs, BergtourEntscheiden.cs 251, Meldungen berg.schreck/schock/panik |
| K877 | ja | ja |  | verfassung.json, Gemuet.cs, BergtourEntscheiden.cs 251, Meldungen berg.schreck/schock/panik |
| K878 | - | - | - | Proben mit Zielzahlen, laut Auftrag kein Fund |
| K879 | ja | - |  | BergtourGehen NahDaneben, Gemeinschaft |
| K880 | ja | ja |  | Tourende.cs Todeshergang im Bericht |
| K881 | ja | halb | F17 | Notfallregeln, Funk; auf der Expedition ohne Funk trotzdem alles sichtbar |
| K882 | ja | ja |  | Nothandlung, notfall.json, rettung_regionen.json, werte_nach_jahr.json, Notfallregeln.Fliegt |
| K883 | ja | ja |  | Nothandlung, notfall.json, rettung_regionen.json, werte_nach_jahr.json, Notfallregeln.Fliegt |
| K884 | - | - |  | Rechenbeispiel oder Statistik |
| K885 | ja | ja |  | Nothandlung, notfall.json, rettung_regionen.json, werte_nach_jahr.json, Notfallregeln.Fliegt |
| K886 | ja | ja |  | Nothandlung, notfall.json, rettung_regionen.json, werte_nach_jahr.json, Notfallregeln.Fliegt |
| K887 | ja | ja |  | Nothandlung, notfall.json, rettung_regionen.json, werte_nach_jahr.json, Notfallregeln.Fliegt |
| K888 | ja | ja |  | Nothandlung, notfall.json, rettung_regionen.json, werte_nach_jahr.json, Notfallregeln.Fliegt |
| K889 | ja | ja |  | andere_teams.json, wie_viel_los.json, firmen_am_berg.json, Teams/Gemeinschaft |
| K890 | - | - |  | Rechenbeispiel oder Statistik |
| K891 | ja | - |  | andere_teams.json, Hobbyleute.cs, Gemeinschaft.cs |
| K892 | ja | - |  | andere_teams.json, Hobbyleute.cs, Gemeinschaft.cs |
| K893 | ja | - |  | andere_teams.json, Hobbyleute.cs, Gemeinschaft.cs |
| K894 | ja | ja |  | Teamfrage Helfen, Hilft |
| K895 | ja | halb | F27 | Gemeinschaft.Besetzt |
| K896 | - | - |  | Rechenbeispiel oder Statistik |
| K897 | ja | ja |  | andere_teams.json, wie_viel_los.json, firmen_am_berg.json, Teams/Gemeinschaft |
| K898 | ja | ja |  | andere_teams.json, wie_viel_los.json, firmen_am_berg.json, Teams/Gemeinschaft |
| K899 | ja | ja |  | andere_teams.json, wie_viel_los.json, firmen_am_berg.json, Teams/Gemeinschaft |
| K900 | ja | ja |  | andere_teams.json, wie_viel_los.json, firmen_am_berg.json, Teams/Gemeinschaft |
| K901 | ja | ja |  | andere_teams.json, wie_viel_los.json, firmen_am_berg.json, Teams/Gemeinschaft |
| K902 | ja | ja |  | andere_teams.json, wie_viel_los.json, firmen_am_berg.json, Teams/Gemeinschaft |
| K903 | ja | ja |  | beziehungen.json, Beziehungen.cs |
| K904 | ja | ja |  | beziehungen.json, Beziehungen.cs |
| K905 | ja | ja |  | beziehungen.json, Beziehungen.cs |
| K906 | ja | ja |  | beziehungen.json, Beziehungen.cs |
| K907 | ja | ja |  | beziehungen.json, Beziehungen.cs |
| K908 | ja | ja |  | beziehungen.json, Beziehungen.cs |
| K909 | ja | ja |  | beziehungen.json, Beziehungen.cs |
| K910 | - | - | - | Karriere bzw. Geld, nicht im Prototyp |
| K911 | ja | ja |  | eigenschaften_wirkung.json, Entscheidung.cs 53-54, Beziehungen.cs 46, Glaube.cs |
| K912 | ja | ja |  | Beziehungen.cs 44, ExpeditionMorgen.cs 247-258 |
| K913 | ja | ja |  | eigenschaften_wirkung.json, Entscheidung.cs 53-54, Beziehungen.cs 46, Glaube.cs |
| K914 | ja | ja |  | eigenschaften_wirkung.json, Entscheidung.cs 53-54, Beziehungen.cs 46, Glaube.cs |
| K915 | ja | ja |  | eigenschaften_wirkung.json, Entscheidung.cs 53-54, Beziehungen.cs 46, Glaube.cs |
| K916 | ja | ja |  | eigenschaften_wirkung.json, Entscheidung.cs 53-54, Beziehungen.cs 46, Glaube.cs |
| K917 | ja | ja |  | Beziehungen.cs 44, ExpeditionMorgen.cs 247-258 |
| K918 | ja | ja |  | eigenschaften_wirkung.json, Entscheidung.cs 53-54, Beziehungen.cs 46, Glaube.cs |
| K919 | nein | nein | F6 | Team-Seite zeigt fremde Fähigkeiten auf den Punkt; daten/kennen.json liest nur die Karriere |
| K920 | ja | ja | F26 | Entscheidungsregeln.cs Lagenart, Szenen mit Wahlen |
| K921 | ja | ja | F26 | Entscheidungsregeln.cs Lagenart, Szenen mit Wahlen |
| K922 | halb | halb | F26 | kein 'anderer steigt vor' |
| K923 | ja | ja |  | BergtourEntscheiden.cs Wahlen je Lage |
| K924 | ja | ja |  | BergtourEntscheiden.cs Wahlen je Lage |
| K925 | ja | ja |  | Pause, Flasche, Tabletten (BergtourHelfen.NimmTablette) |
| K926 | ja | ja |  | BergtourEntscheiden.cs Wahlen je Lage |
| K927 | ja | ja |  | BergtourEntscheiden.cs Wahlen je Lage |
| K928 | ja | ja |  | Nothandlung, Notfallfrage |
| K929 | ja | ja |  | Was.Bleiben kurz/lang, Abseilen/Umweg/Biwak |
| K930 | ja | ja |  | Was.Bleiben kurz/lang, Abseilen/Umweg/Biwak |
| K931 | ja | ja |  | entscheiden_am_berg.json, Entscheidung.cs |
| K932 | ja | ja |  | entscheiden_am_berg.json, Entscheidung.cs |
| K933 | ja | ja |  | entscheiden_am_berg.json, Entscheidung.cs |
| K934 | ja | ja |  | entscheiden_am_berg.json, Entscheidung.cs |
| K935 | ja | ja |  | entscheiden_am_berg.json, Entscheidung.cs |
| K936 | ja | ja |  | entscheiden_am_berg.json, Entscheidung.cs |
| K937 | ja | ja |  | entscheiden_am_berg.json, Entscheidung.cs |
| K938 | ja | ja |  | entscheiden_am_berg.json, Entscheidung.cs |
| K939 | ja | ja |  | entscheiden_am_berg.json, Entscheidung.cs |
| K940 | ja | ja |  | entscheiden_am_berg.json, Entscheidung.cs |
| K941 | ja | ja |  | entscheiden_am_berg.json, Entscheidung.cs |
| K942 | ja | ja |  | entscheiden_am_berg.json, Entscheidung.cs |
| K943 | ja | ja |  | entscheiden_am_berg.json, Entscheidung.cs |
| K944 | ja | ja |  | entscheiden_am_berg.json, Entscheidung.cs |
| K945 | ja | ja |  | entscheiden_am_berg.json, Entscheidung.cs |
| K946 | ja | ja |  | BergtourGehen.cs 170-172, Entscheidung.cs 172 |
| K947 | ja | halb | F11 | Bergtour.Rolle wird nirgends gesetzt, 6 Punkte bekommt niemand |
| K948 | ja | ja |  | entscheiden_am_berg.json, BergtourEntscheiden.cs |
| K949 | ja | ja |  | entscheiden_am_berg.json, BergtourEntscheiden.cs |
| K950 | ja | ja |  | BergtourGehen.cs 170-172, Entscheidung.cs 172 |
| K951 | - | - |  | Rechenbeispiele |
| K952 | ja | ja |  | entscheiden_am_berg.json, BergtourEntscheiden.cs |
| K953 | ja | ja |  | entscheiden_am_berg.json, BergtourEntscheiden.cs |
| K954 | ja | ja |  | entscheiden_am_berg.json, BergtourEntscheiden.cs |
| K955 | ja | ja |  | entscheiden_am_berg.json, BergtourEntscheiden.cs |
| K956 | - | - |  | Rechenbeispiele |
| K957 | ja | ja |  | Entscheidung.cs 227-262, BergtourEntscheiden.cs 425, ExpeditionSpaehen.cs 118 |
| K958 | ja | ja |  | Entscheidung.cs 227-262, BergtourEntscheiden.cs 425, ExpeditionSpaehen.cs 118 |
| K959 | ja | ja |  | Entscheidung.cs 227-262, BergtourEntscheiden.cs 425, ExpeditionSpaehen.cs 118 |
| K960 | ja | ja |  | Entscheidung.cs 227-262, BergtourEntscheiden.cs 425, ExpeditionSpaehen.cs 118 |
| K961 | ja | ja |  | Was.Allein, Teams/Begegnung.cs, Teamfrage |
| K962 | ja | ja |  | Entscheidung.cs 227-262, BergtourEntscheiden.cs 425, ExpeditionSpaehen.cs 118 |
| K963 | ja | ja |  | Was.Allein, Teams/Begegnung.cs, Teamfrage |
| K964 | ja | ja |  | Was.Allein, Teams/Begegnung.cs, Teamfrage |
| K965 | ja | ja |  | Was.Allein, Teams/Begegnung.cs, Teamfrage |
| K966 | ja | ja |  | Was.Allein, Teams/Begegnung.cs, Teamfrage |
| K967 | - | - |  | Rechenbeispiele |
| K968 | ja | ja |  | entscheiden_am_berg.json, Umplanen.WasJetzt, Nothandlung |
| K969 | ja | ja |  | entscheiden_am_berg.json, Umplanen.WasJetzt, Nothandlung |
| K970 | ja | ja |  | entscheiden_am_berg.json, Umplanen.WasJetzt, Nothandlung |
| K971 | ja | ja |  | entscheiden_am_berg.json, Umplanen.WasJetzt, Nothandlung |
| K972 | ja | ja |  | entscheiden_am_berg.json, Umplanen.WasJetzt, Nothandlung |
| K973 | ja | ja |  | suche_vermisst, suche_verirrt, verirren, Flaschenplan-Wahl |
| K974 | ja | ja |  | suche_vermisst, suche_verirrt, verirren, Flaschenplan-Wahl |
| K975 | ja | ja |  | suche_vermisst, suche_verirrt, verirren, Flaschenplan-Wahl |
| K976 | ja | ja |  | suche_vermisst, suche_verirrt, verirren, Flaschenplan-Wahl |
| K977 | ja | ja |  | suche_vermisst, suche_verirrt, verirren, Flaschenplan-Wahl |
| K978 | ja | ja |  | suche_vermisst, suche_verirrt, verirren, Flaschenplan-Wahl |
| K979 | ja | ja |  | suche_vermisst, suche_verirrt, verirren, Flaschenplan-Wahl |
| K980 | ja | ja |  | Szenenwahlen, Stimme |
| K981 | ja | - | - | Proben; Projektprüfung zu den zehn Lagen vorhanden, Regeln einzeln nachgerechnet |
| K982 | ja | - | - | Proben; Projektprüfung zu den zehn Lagen vorhanden, Regeln einzeln nachgerechnet |
| K983 | ja | - | - | Proben; Projektprüfung zu den zehn Lagen vorhanden, Regeln einzeln nachgerechnet |
| K984 | ja | ja |  | verschollen.json, Verschollene.cs, ZeitthemaBerg.cs 255 |
| K985 | ja | - | F12 | Verschollene.FernVorbei ruft nur eine Prüfung auf, im Spiel nie |
| K986 | ja | ja |  | verschollen.json, Verschollene.cs, ZeitthemaBerg.cs 255 |
| K987 | ja | ja |  | verschollen.json, Verschollene.cs, ZeitthemaBerg.cs 255 |
| K988 | ja | ja |  | tourwert.json, Tourwertung.cs, Bericht/Welt |
| K989 | ja | ja |  | tourwert.json, Tourwertung.cs, Bericht/Welt |
| K990 | ja | ja |  | Tourwertung.cs, Rekordbuch.cs 195-213, Leistung.cs, tourwert.json |
| K991 | ja | ja |  | tourwert.json, Tourwertung.cs, Bericht/Welt |
| K992 | ja | ja |  | tourwert.json, Tourwertung.cs, Bericht/Welt |
| K993 | ja | ja |  | Tourwertung.cs, Rekordbuch.cs 195-213, Leistung.cs, tourwert.json |
| K994 | ja | ja |  | Tourwertung.cs, Rekordbuch.cs 195-213, Leistung.cs, tourwert.json |
| K995 | ja | ja |  | Tourwertung.cs, Rekordbuch.cs 195-213, Leistung.cs, tourwert.json |
| K996 | ja | ja |  | Tourwertung.cs, Rekordbuch.cs 195-213, Leistung.cs, tourwert.json |
| K997 | halb | nein | F28 | LegeTeamAnDerWandAn ohne Aufrufer |
| K998 | ja | ja |  | tourwert.json, Tourwertung.cs, Bericht/Welt |
| K999 | ja | ja |  | tourwert.json, Tourwertung.cs, Bericht/Welt |
| K1000 | ja | ja |  | Tourwertung.cs, Rekordbuch.cs 195-213, Leistung.cs, tourwert.json |
| K1001 | ja | ja |  | Tourwertung.cs, Rekordbuch.cs 195-213, Leistung.cs, tourwert.json |
| K1002 | ja | ja |  | Tourwertung.cs, Rekordbuch.cs 195-213, Leistung.cs, tourwert.json |
| K1003 | ja | ja |  | Tourwertung.cs, Rekordbuch.cs 195-213, Leistung.cs, tourwert.json |
| K1004 | ja | ja |  | Tourwertung.cs, Rekordbuch.cs 195-213, Leistung.cs, tourwert.json |
| K1005 | ja | ja |  | Tourwertung.cs, Rekordbuch.cs 195-213, Leistung.cs, tourwert.json |
| K1006 | ja | ja |  | tourwert.json, Tourwertung.cs, Bericht/Welt |
| K1007 | ja | ja |  | Tourwertung.cs, Rekordbuch.cs 195-213, Leistung.cs, tourwert.json |
| K1008 | ja | ja |  | Tourwertung.cs, Rekordbuch.cs 195-213, Leistung.cs, tourwert.json |
| K1009 | ja | ja |  | Tourwertung.cs, Rekordbuch.cs 195-213, Leistung.cs, tourwert.json |
| K1010 | - | - |  | Beispieltabelle |
| K1011 | ja | ja |  | tourwert.json, Tourwertung.cs, Bericht/Welt |
| K1012 | ja | ja |  | tourwert.json, Tourwertung.cs, Bericht/Welt |
| K1013 | ja | ja |  | tourwert.json, Tourwertung.cs, Bericht/Welt |
| K1014 | ja | ja |  | tourwert.json, Tourwertung.cs, Bericht/Welt |
| K1015 | ja | ja |  | Tourwertung.cs, Rekordbuch.cs 195-213, Leistung.cs, tourwert.json |
| K1016 | ja | ja |  | tourwert.json, Tourwertung.cs, Bericht/Welt |
| K1017 | ja | ja |  | Tourwertung.cs, Wertregeln.cs, Leistung.cs, Linienplanung |
| K1018 | ja | ja |  | tourwert.json, Tourwertung.cs, Bericht/Welt |
| K1019 | ja | ja |  | Tourwertung.cs, Rekordbuch.cs 195-213, Leistung.cs, tourwert.json |
| K1020 | ja | - | - | Kartenbau waende_sperren und Linienvorschlag; Blindprobe kein Knopf |
| K1021 | ja | - | - | Kartenbau waende_sperren und Linienvorschlag; Blindprobe kein Knopf |
| K1022 | ja | ja |  | Lagerplaner.cs 100-170 |
| K1023 | ja | ja |  | Lagerplaner.cs 100-170 |
| K1024 | - | - | - | Proben mit Zielzahlen, laut Auftrag kein Fund |
| K1025 | ja | ja |  | Lagerplaner.cs 100-170 |
| K1026 | halb | nein | F32 | ExpeditionTag.cs 162 |
| K1027 | ja | ja |  | Tourwertung.cs, Massiv.cs 444, SpielkernSeiten.cs 125-150, Zusammenhalt.cs, Kletternde.cs, Vorausschau.cs 268 |
| K1028 | ja | halb | F7 | Gruppenwahl |
| K1029 | ja | ja |  | Bergtour, Tourende.cs, Tagebuch |
| K1030 | ja | ja | F7 | SpielwerteTour.cs 44, Teamwahl |
| K1031 | ja | ja |  | Bergtour, Tourende.cs, Tagebuch |
| K1032 | ja | ja |  | Bergtour, Tourende.cs, Tagebuch |
| K1033 | ja | ja |  | Tourwertung.cs, Massiv.cs 444, SpielkernSeiten.cs 125-150, Zusammenhalt.cs, Kletternde.cs, Vorausschau.cs 268 |
| K1034 | ja | ja |  | Tourwertung.cs, Massiv.cs 444, SpielkernSeiten.cs 125-150, Zusammenhalt.cs, Kletternde.cs, Vorausschau.cs 268 |
| K1035 | ja | ja |  | Tourwertung.cs, Massiv.cs 444, SpielkernSeiten.cs 125-150, Zusammenhalt.cs, Kletternde.cs, Vorausschau.cs 268 |
| K1036 | ja | ja |  | Tourwertung.cs, Massiv.cs 444, SpielkernSeiten.cs 125-150, Zusammenhalt.cs, Kletternde.cs, Vorausschau.cs 268 |
| K1037 | ja | ja |  | Tourwertung.cs, Massiv.cs 444, SpielkernSeiten.cs 125-150, Zusammenhalt.cs, Kletternde.cs, Vorausschau.cs 268 |
| K1038 | ja | ja |  | Tourwertung.cs, Massiv.cs 444, SpielkernSeiten.cs 125-150, Zusammenhalt.cs, Kletternde.cs, Vorausschau.cs 268 |
| K1039 | ja | ja |  | koerper.json merkt_gefahr_mal, BergtourSuche.cs 103, SpielkernSteine, BergtourHelfen.cs |
| K1040 | ja | ja |  | bewegung.json, Kleinkram, Expeditionskarte.Zerstoert, Kletternde.cs |
| K1041 | ja | ja |  | koerper.json merkt_gefahr_mal, BergtourSuche.cs 103, SpielkernSteine, BergtourHelfen.cs |
| K1042 | ja | ja |  | Tourwertung.cs, Massiv.cs 444, SpielkernSeiten.cs 125-150, Zusammenhalt.cs, Kletternde.cs, Vorausschau.cs 268 |
| K1043 | ja | ja |  | Tourwertung.cs, Massiv.cs 444, SpielkernSeiten.cs 125-150, Zusammenhalt.cs, Kletternde.cs, Vorausschau.cs 268 |
| K1044 | ja | - |  | Speichert, ExpeditionSuche.cs |
| K1045 | ja | ja |  | koerper.json merkt_gefahr_mal, BergtourSuche.cs 103, SpielkernSteine, BergtourHelfen.cs |
| K1046 | ja | ja |  | koerper.json merkt_gefahr_mal, BergtourSuche.cs 103, SpielkernSteine, BergtourHelfen.cs |
| K1047 | ja | ja |  | koerper.json merkt_gefahr_mal, BergtourSuche.cs 103, SpielkernSteine, BergtourHelfen.cs |
| K1048 | ja | ja |  | bewegung.json, Kleinkram, Expeditionskarte.Zerstoert, Kletternde.cs |
| K1049 | ja | ja |  | bewegung.json, Kleinkram, Expeditionskarte.Zerstoert, Kletternde.cs |
| K1050 | halb | nein | F28 | LegeTeamAnDerWandAn ohne Aufrufer |
| K1051 | ja | ja |  | bewegung.json, Kleinkram, Expeditionskarte.Zerstoert, Kletternde.cs |
| K1052 | ja | ja |  | bewegung.json, Kleinkram, Expeditionskarte.Zerstoert, Kletternde.cs |
| K1053 | ja | ja |  | Tourwertung.cs, Massiv.cs 444, SpielkernSeiten.cs 125-150, Zusammenhalt.cs, Kletternde.cs, Vorausschau.cs 268 |
| K1054 | ja | ja |  | bewegung.json, Kleinkram, Expeditionskarte.Zerstoert, Kletternde.cs |
| K1055 | ja | ja |  | bewegung.json, Kleinkram, Expeditionskarte.Zerstoert, Kletternde.cs |
| K1056 | ja | ja |  | bewegung.json, Kleinkram, Expeditionskarte.Zerstoert, Kletternde.cs |
| K1057 | ja | ja |  | Tourwertung.cs, Massiv.cs 444, SpielkernSeiten.cs 125-150, Zusammenhalt.cs, Kletternde.cs, Vorausschau.cs 268 |

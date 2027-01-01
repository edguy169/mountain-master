# RED Prototyp gegen das Konzept, Prüfer K2 (K531 bis K1057)

Fester Stand 9b87585d. Am Spiel ist nichts geändert. **Dies ist ein Zwischenbericht.**

## In einfachen Worten

Vieles kommt beim Spieler an: Lager im Schnee und Sturm, die 3D-Ansicht mit allem Wissen der Figur, Schwierigkeitsgrade, Aussehen der Figur. An mehreren Stellen rechnet das Spiel aber etwas, das nie beim Spieler ankommt. Die Umkehrzeit legt es allein fest. Die Gruppe macht keine Gegenvorschläge, hat keinen Anführer und schlägt nach einem gescheiterten Plan keine Änderung vor. Vorräte in den Lagern halten ewig.

## Noch zu entscheiden

Für die echten Routennamen sieht das Konzept einen Schalter vor, die Einstellungen haben keinen (K626). Mein Vorschlag: so lassen, bis die Namen übersetzt sind.

**Stand:** 80 von 527 Zeilen geprüft, 447 offen. Davon sind 15 nicht über das Spiel prüfbar (Karriere, Geld, Zielzahlen, Technik). Funde: 0 schwer (A), 5 mittel (B), 7 klein (C).

## Funde

| Nr | Schwere | Regel | Was fehlt | Was der Spieler merkt | Nachweis | Vorschlag |
| --- | --- | --- | --- | --- | --- | --- |
| F1 | B | K666 | Die Umkehrzeit kann man nirgends einstellen, und vor dem Losgehen steht sie nirgends. Reserve nur bei der Expedition, "Lager wenige, normal, viele" gar nicht. Die Planung nennt keinen Grund für ihre Vorschläge. | Man erfährt die Umkehrzeit erst, wenn sie da ist. Das Spiel hat sie allein festgelegt. | Bergtour.SetzeUmkehrzeit (kern/Entscheiden/Bergtour.cs 264), SpielkernLeiten.cs 225. Ziel-Seite und Planung haben keine Zeile dafür. | Auf der Ziel-Seite eine Zeile Umkehrzeit in Stundenschritten, vorbelegt mit dem Vorschlag. |
| F2 | B | K669 | Beim Planen bringen Begleiter nie einen eigenen Weg ein. | Man hört nur "ohne uns" oder plant neu. Ein Gegenvorschlag kommt nie. | SpielwerteGruppe.Einwand_vor_dem_Start ruft Gruppenplan.Plane immer mit nurIdee. | Gegenvorschlag der Gruppe als weitere Antwort auf der Einwand-Seite. |
| F4 | B | K672 | Der Anführer einer Gruppe ab vier wird berechnet und dann nicht übernommen. | Eine gewöhnliche Tour hat keinen Anführer, auch wenn einer weit vorne liegt. | Gruppenergebnis.Anfuehrer aus Lagerplaner.Anfuehrer wird nie gelesen. Einen Führer gibt es nur beim Anschluss an andere (BergtourAndere.cs 60). | Beim Start der Tour in die Gruppe übernehmen. |
| F5 | B | K674, K675 | Die Regeln, in welcher Reihenfolge ein Plan geändert wird, ruft niemand auf. Ebenso Ruhetage, Rückschlag, Erkunden vorab. | Klappt ein Plan nicht, schlägt niemand vor, früher zu starten, mehr Reserve oder mehr Leute mitzunehmen oder die Route zu wechseln. | Umplanen.Aenderungen, Ruhetage, Rueckschlag, FaehrtHin, ErstErkunden ohne Aufrufer. Nur WasJetzt wird benutzt. | Nach einer gescheiterten Tour die Vorschläge in dieser Reihenfolge anbieten. |
| F9 | B | K539 (S4e) | Vorräte in den Lagern der Expedition verderben nie, verwehen nie und gehen im Eisbruch nicht verloren. | Essen und Flaschen liegen beliebig lange unversehrt. | Lagerbuch.LegeAb, Iss, BaueAb werden nie erreicht. Die Lager führen eigene Zahlen, nur Zerstörung oder Essen nimmt etwas weg. | Die Lager der Expedition an das Lagerbuch anschließen. |
| F3 | C | K671 | Die Aufgaben ohne Chef (Route, Wetter, Packen) werden berechnet und nirgends benutzt. | Man erfährt nie, wer was übernommen hat, und es ändert nichts. | Gruppenergebnis.Aufgaben wird gesetzt und nie gelesen. | Auf der Team-Seite anzeigen und beim Packen und Wetter verwenden, oder im Konzept streichen. |
| F6 | C | K919 | Das Können anderer soll man erst nur ungefähr kennen. Man sieht es sofort genau. | Bei jedem Fremden stehen alle zehn Werte als Zahl. | Team-Seite. daten/kennen.json liest nur die Karriere. | Spanne 3, nach ein bis zwei gemeinsamen Touren 1, dann genau. |
| F7 | C | K593 | Der Pfeil für die Stufe wirkt nicht auf "Random team". | Man stellt Elite ein, würfelt ein Team und bekommt trotzdem eine andere Stufe. | SpielwerteTeam.TeamWuerfeln ruft Gewuerfelt immer ohne Stufe. Über "aus Vorlage" geht es einzeln. | Eine Zeile "Stufe: passend zur Route oder fest" und sie beim Würfeln beachten. |
| F8 | C | K567 | Eine bewölkte Nacht lässt den Schnee nicht weich bleiben. | Nach bedeckter Nacht ist der Firn morgens so hart wie nach klarer. | Welt/Schnee.cs Weich rechnet nur mit der Temperatur. | Bei bewölkter Nacht die Zeit bis hart verlängern. |
| F10 | C | K599 | Szenen haben bis zu acht Sätze statt höchstens vier. "Go on" und "Turn back" zeigen keine Dauer. | Lange Textblöcke, und man weiß nicht, wie lange Weitergehen oder Umkehren braucht. | 108 Touren über die Knöpfe: 59 verschiedene zu lange Texte, Dauer fehlt 75 mal bei Go on und 27 mal bei Turn back. | Beim Zusammensetzen nach vier Sätzen abschneiden, Dauer bis zur nächsten Stelle anzeigen. |
| F11 | C | K947 | Die 6 Punkte für die passende Rolle bekommt weiterhin niemand. | Wer in der Gruppe etwa fürs Wetter zuständig ist, hat dabei nicht mehr Gewicht. | Bergtour.Rolle wird nirgends gesetzt. | Aus den Aufgaben von F3 setzen. |
| F12 | C | K985 | Dass weit entfernte Teams auf der Route einen Verschollenen finden, kommt im Spiel nie vor. | Ein Toter abseits der eigenen Wege wird von anderen nie gefunden. | Verschollene.FernVorbei ruft nur eine Prüfung auf. | Beim Jahreswechsel oder bei anderen Gruppen aufrufen. |

## Alle Zeilen

Rechnet und Spieler: ja, teil, nein, Strich heißt nicht prüfbar, leer heißt noch offen.

| Nr | Rechnet | Spieler | Fund | Nachweis |
| --- | --- | --- | --- | --- |
| K531 | ja | ja | - | Lagerregeln/Lagerbuch, Expeditionskarte.Nacht, ExpeditionNot (Meldungen zelt_beschaedigt, zelt_kaputt, lager_verschneit, lager_weg) |
| K532 | ja | ja | - | Lagerregeln/Lagerbuch, Expeditionskarte.Nacht, ExpeditionNot (Meldungen zelt_beschaedigt, zelt_kaputt, lager_verschneit, lager_weg) |
| K533 | ja | ja | - | Lagerregeln/Lagerbuch, Expeditionskarte.Nacht, ExpeditionNot (Meldungen zelt_beschaedigt, zelt_kaputt, lager_verschneit, lager_weg) |
| K534 | ja | ja | - | Lagerregeln/Lagerbuch, Expeditionskarte.Nacht, ExpeditionNot (Meldungen zelt_beschaedigt, zelt_kaputt, lager_verschneit, lager_weg) |
| K535 | ja | teil | - | Flachlegen macht der Leiter selbst vor Sturm (ExpeditionNot, Meldung zelte_flachgelegt); keine Wahl, Konzept nennt keine |
| K536 | ja | ja | - | Lagerregeln/Lagerbuch, Expeditionskarte.Nacht, ExpeditionNot (Meldungen zelt_beschaedigt, zelt_kaputt, lager_verschneit, lager_weg) |
| K537 | ja | ja | - | Lagerregeln/Lagerbuch, Expeditionskarte.Nacht, ExpeditionNot (Meldungen zelt_beschaedigt, zelt_kaputt, lager_verschneit, lager_weg) |
| K538 | ja | ja | - | Lagerregeln/Lagerbuch, Expeditionskarte.Nacht, ExpeditionNot (Meldungen zelt_beschaedigt, zelt_kaputt, lager_verschneit, lager_weg) |
| K539 | nein | nein | F9 | Lagerbuch.LegeAb/Iss nie erreicht; Expedition.Lager[].Rationen verdirbt und weht nie |
| K540 | ja | ja | - | Lagerregeln/Lagerbuch, Expeditionskarte.Nacht, ExpeditionNot (Meldungen zelt_beschaedigt, zelt_kaputt, lager_verschneit, lager_weg) |
| K541 | ja | ja | - | Lagerregeln/Lagerbuch, Expeditionskarte.Nacht, ExpeditionNot (Meldungen zelt_beschaedigt, zelt_kaputt, lager_verschneit, lager_weg) |
| K542 | ja | - | - | Kartenbau, Stücke 40x40 km in massive/ |
| K543 | ja | - | - | heute keine zwei gleichen Routen in massiv_01 und massiv_06 nachgezählt |
| K544 |  |  |  |  |
| K545 |  |  |  |  |
| K546 |  |  |  |  |
| K547 |  |  |  |  |
| K548 |  |  |  |  |
| K549 |  |  |  |  |
| K550 |  |  |  |  |
| K551 |  |  |  |  |
| K552 |  |  |  |  |
| K553 |  |  |  |  |
| K554 |  |  |  |  |
| K555 |  |  |  |  |
| K556 |  |  |  |  |
| K557 |  |  |  |  |
| K558 |  |  |  |  |
| K559 | ja | - | - | Kartenwert, Kartenbau bau.py |
| K560 | - | - | - | Karriere |
| K561 |  |  |  |  |
| K562 |  |  |  |  |
| K563 |  |  |  |  |
| K564 |  |  |  |  |
| K565 |  |  |  |  |
| K566 |  |  |  |  |
| K567 | nein | nein | F8 | Schnee.Weich nur nach Temperatur; Wolken zählen nicht |
| K568 |  |  |  |  |
| K569 |  |  |  |  |
| K570 |  |  |  |  |
| K571 | ja | ja | - | Kartenwert; Yosemite 37 von 37 Routen genau nach Tabelle; Ziel zeigt "Schwerste Stelle" |
| K572 |  |  |  |  |
| K573 | ja | ja | - | Kartenwert; Yosemite 37 von 37 Routen genau nach Tabelle; Ziel zeigt "Schwerste Stelle" |
| K574 |  |  |  |  |
| K575 | ja | ja | - | Kartenwert; Yosemite 37 von 37 Routen genau nach Tabelle; Ziel zeigt "Schwerste Stelle" |
| K576 |  |  |  |  |
| K577 |  |  |  |  |
| K578 |  |  |  |  |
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
| K591 |  |  |  |  |
| K592 | ja | ja | - | Ziel-Seite Jahr, Team-Seite Vorlagen, team_dazu, Bericht am Ende |
| K593 | ja | teil | F7 | TeamWuerfeln ruft Gewuerfelt mit stufe null: der Stufenpfeil wirkt nicht auf "Random team" |
| K594 |  |  |  |  |
| K595 |  |  |  |  |
| K596 | ja | ja | - | Ziel-Seite Jahr, Team-Seite Vorlagen, team_dazu, Bericht am Ende |
| K597 | - | - | - | Blindprobe neuer Linien, keine Regel für Knöpfe; siehe K1021 |
| K598 | ja | ja | - | Seiten Expedition und Am Berg vorhanden |
| K599 | ja | teil | F10 | 108 Touren: Szenen bis 8 Sätze; "Go on" und "Turn back" ohne Dauer. Graue Knöpfe nennen den Grund |
| K600 | ja | ja | - | 108 Touren: keine doppelte Anzeige gefunden (Packgründe nur beim Draufzeigen) |
| K601 |  |  |  |  |
| K602 |  |  |  |  |
| K603 |  |  |  |  |
| K604 |  |  |  |  |
| K605 |  |  |  |  |
| K606 |  |  |  |  |
| K607 |  |  |  |  |
| K608 |  |  |  |  |
| K609 | ja | ja | - | Aussehen-Seite: Typ, Gesicht von 30, Haar, Farbe, Bart, Brille, Kopfbedeckung |
| K610 |  |  |  |  |
| K611 |  |  |  |  |
| K612 |  |  |  |  |
| K613 |  |  |  |  |
| K614 |  |  |  |  |
| K615 | - | - | - | Tempoziel, nicht über Knöpfe prüfbar (Windows fehlt) |
| K616 | ja | ja | - | BRUECKE.md, BergSeiten liefert Zeilen je Feld |
| K617 | ja | ja | - | Routenseite: "schaffst du", "schwer für dich", "noch zu schwer" |
| K618 |  |  |  |  |
| K619 |  |  |  |  |
| K620 |  |  |  |  |
| K621 |  |  |  |  |
| K622 |  |  |  |  |
| K623 |  |  |  |  |
| K624 |  |  |  |  |
| K625 | ja | ja | - | Klick auf Feld (BergSeiten "feld"): Gelände, frei, mit Haken, Gefahren, Form und Grad, Schlafplatz |
| K626 |  |  |  |  |
| K627 | - | - | - | Technik, nicht über Knöpfe prüfbar; kein Netzzugriff im Kern, Windows nicht hier |
| K628 |  |  |  |  |
| K629 |  |  |  |  |
| K630 |  |  |  |  |
| K631 |  |  |  |  |
| K632 |  |  |  |  |
| K633 |  |  |  |  |
| K634 |  |  |  |  |
| K635 |  |  |  |  |
| K636 |  |  |  |  |
| K637 |  |  |  |  |
| K638 | - | - | - | Karriere bzw. Geld, nicht im Prototyp |
| K639 |  |  |  |  |
| K640 |  |  |  |  |
| K641 | ja | ja | - | Gefahrenlage.Spalten, bewegung.json umstellen_minuten 5 |
| K642 |  |  |  |  |
| K643 |  |  |  |  |
| K644 |  |  |  |  |
| K645 |  |  |  |  |
| K646 |  |  |  |  |
| K647 | ja | ja | - | Verhaeltnisse.Schneegrenzen je Monat |
| K648 |  |  |  |  |
| K649 |  |  |  |  |
| K650 |  |  |  |  |
| K651 |  |  |  |  |
| K652 |  |  |  |  |
| K653 |  |  |  |  |
| K654 |  |  |  |  |
| K655 |  |  |  |  |
| K656 |  |  |  |  |
| K657 |  |  |  |  |
| K658 |  |  |  |  |
| K659 |  |  |  |  |
| K660 |  |  |  |  |
| K661 |  |  |  |  |
| K662 |  |  |  |  |
| K663 |  |  |  |  |
| K664 |  |  |  |  |
| K665 |  |  |  |  |
| K666 | teil | nein | F1 | Bergtour.SetzeUmkehrzeit entscheidet still; keine Wahl, vorher nie gezeigt |
| K667 |  |  |  |  |
| K668 | ja | ja | - | Idee stammt vom Spieler, er plant |
| K669 | teil | nein | F2 | SpielwerteGruppe.Einwand_vor_dem_Start ruft Plane mit nurIdee: Begleiter schlagen nie Wege vor |
| K670 | ja | ja | - | Absager bleiben weg, Gründe werden gezeigt |
| K671 | ja | nein | F3 | Gruppenergebnis.Aufgaben wird berechnet und nirgends benutzt |
| K672 | ja | nein | F4 | Gruppenergebnis.Anfuehrer wird berechnet und nicht übernommen |
| K673 |  |  |  |  |
| K674 | nein | nein | F5 | Umplanen.Aenderungen, Ruhetage, Rueckschlag, FaehrtHin, ErstErkunden nie aufgerufen |
| K675 | nein | nein | F5 | Umplanen.Aenderungen, Ruhetage, Rueckschlag, FaehrtHin, ErstErkunden nie aufgerufen |
| K676 |  |  |  |  |
| K677 |  |  |  |  |
| K678 |  |  |  |  |
| K679 | ja | ja | - | Ziel-Seite Zeile "worum" |
| K680 |  |  |  |  |
| K681 |  |  |  |  |
| K682 |  |  |  |  |
| K683 |  |  |  |  |
| K684 |  |  |  |  |
| K685 | - | - | - | Proben mit Zielzahlen (Eichwerte, Geld), laut Auftrag kein Fund |
| K686 |  |  |  |  |
| K687 |  |  |  |  |
| K688 |  |  |  |  |
| K689 |  |  |  |  |
| K690 |  |  |  |  |
| K691 |  |  |  |  |
| K692 |  |  |  |  |
| K693 |  |  |  |  |
| K694 |  |  |  |  |
| K695 |  |  |  |  |
| K696 |  |  |  |  |
| K697 |  |  |  |  |
| K698 |  |  |  |  |
| K699 |  |  |  |  |
| K700 |  |  |  |  |
| K701 | - | - | - | Proben mit Zielzahlen (Eichwerte, Geld), laut Auftrag kein Fund |
| K702 |  |  |  |  |
| K703 |  |  |  |  |
| K704 |  |  |  |  |
| K705 |  |  |  |  |
| K706 |  |  |  |  |
| K707 |  |  |  |  |
| K708 |  |  |  |  |
| K709 |  |  |  |  |
| K710 |  |  |  |  |
| K711 |  |  |  |  |
| K712 |  |  |  |  |
| K713 |  |  |  |  |
| K714 |  |  |  |  |
| K715 |  |  |  |  |
| K716 |  |  |  |  |
| K717 |  |  |  |  |
| K718 |  |  |  |  |
| K719 |  |  |  |  |
| K720 |  |  |  |  |
| K721 |  |  |  |  |
| K722 |  |  |  |  |
| K723 |  |  |  |  |
| K724 |  |  |  |  |
| K725 |  |  |  |  |
| K726 | - | - | - | Proben mit Zielzahlen (Eichwerte, Geld), laut Auftrag kein Fund |
| K727 |  |  |  |  |
| K728 |  |  |  |  |
| K729 |  |  |  |  |
| K730 |  |  |  |  |
| K731 | ja | ja | - | (S4e) ExpeditionMorgen.Kranke; Spieler wird gefragt "Tell the leader" (SpielwerteExpedition 238) |
| K732 |  |  |  |  |
| K733 |  |  |  |  |
| K734 |  |  |  |  |
| K735 |  |  |  |  |
| K736 |  |  |  |  |
| K737 |  |  |  |  |
| K738 |  |  |  |  |
| K739 |  |  |  |  |
| K740 |  |  |  |  |
| K741 |  |  |  |  |
| K742 |  |  |  |  |
| K743 |  |  |  |  |
| K744 |  |  |  |  |
| K745 |  |  |  |  |
| K746 |  |  |  |  |
| K747 |  |  |  |  |
| K748 |  |  |  |  |
| K749 | ja | ja | - | (S4e) Hochträger auf der Ziel-Seite wählbar |
| K750 |  |  |  |  |
| K751 |  |  |  |  |
| K752 |  |  |  |  |
| K753 |  |  |  |  |
| K754 |  |  |  |  |
| K755 |  |  |  |  |
| K756 |  |  |  |  |
| K757 |  |  |  |  |
| K758 |  |  |  |  |
| K759 |  |  |  |  |
| K760 |  |  |  |  |
| K761 |  |  |  |  |
| K762 |  |  |  |  |
| K763 | - | - | - | Karriere bzw. Geld, nicht im Prototyp |
| K764 |  |  |  |  |
| K765 |  |  |  |  |
| K766 |  |  |  |  |
| K767 |  |  |  |  |
| K768 |  |  |  |  |
| K769 |  |  |  |  |
| K770 |  |  |  |  |
| K771 |  |  |  |  |
| K772 |  |  |  |  |
| K773 | - | - | - | Proben mit Zielzahlen (Eichwerte, Geld), laut Auftrag kein Fund |
| K774 |  |  |  |  |
| K775 |  |  |  |  |
| K776 |  |  |  |  |
| K777 | - | - | - | Proben mit Zielzahlen (Eichwerte, Geld), laut Auftrag kein Fund |
| K778 |  |  |  |  |
| K779 |  |  |  |  |
| K780 |  |  |  |  |
| K781 |  |  |  |  |
| K782 |  |  |  |  |
| K783 |  |  |  |  |
| K784 |  |  |  |  |
| K785 |  |  |  |  |
| K786 |  |  |  |  |
| K787 |  |  |  |  |
| K788 |  |  |  |  |
| K789 |  |  |  |  |
| K790 |  |  |  |  |
| K791 |  |  |  |  |
| K792 |  |  |  |  |
| K793 |  |  |  |  |
| K794 |  |  |  |  |
| K795 |  |  |  |  |
| K796 |  |  |  |  |
| K797 |  |  |  |  |
| K798 |  |  |  |  |
| K799 |  |  |  |  |
| K800 |  |  |  |  |
| K801 |  |  |  |  |
| K802 |  |  |  |  |
| K803 |  |  |  |  |
| K804 |  |  |  |  |
| K805 |  |  |  |  |
| K806 |  |  |  |  |
| K807 |  |  |  |  |
| K808 |  |  |  |  |
| K809 |  |  |  |  |
| K810 |  |  |  |  |
| K811 |  |  |  |  |
| K812 |  |  |  |  |
| K813 |  |  |  |  |
| K814 |  |  |  |  |
| K815 |  |  |  |  |
| K816 |  |  |  |  |
| K817 |  |  |  |  |
| K818 |  |  |  |  |
| K819 |  |  |  |  |
| K820 |  |  |  |  |
| K821 |  |  |  |  |
| K822 |  |  |  |  |
| K823 |  |  |  |  |
| K824 |  |  |  |  |
| K825 |  |  |  |  |
| K826 |  |  |  |  |
| K827 |  |  |  |  |
| K828 |  |  |  |  |
| K829 |  |  |  |  |
| K830 |  |  |  |  |
| K831 |  |  |  |  |
| K832 |  |  |  |  |
| K833 |  |  |  |  |
| K834 | ja | ja | - | (S4e) 29 Everest-Läufe: Sätze über andere nennen den Namen, Ankunft nur bei eigener Beteiligung (dazu:) |
| K835 |  |  |  |  |
| K836 | ja | teil | - | "Way down" zeigt deutsche Routennamen; bekannt als Fund 53 (Texte) |
| K837 |  |  |  |  |
| K838 |  |  |  |  |
| K839 |  |  |  |  |
| K840 | ja | ja | - | ereignisliste; Sturmfrage hinaus/drinnen |
| K841 |  |  |  |  |
| K842 | ja | ja | - | ereignisliste; Sturmfrage hinaus/drinnen |
| K843 |  |  |  |  |
| K844 |  |  |  |  |
| K845 |  |  |  |  |
| K846 |  |  |  |  |
| K847 |  |  |  |  |
| K848 |  |  |  |  |
| K849 |  |  |  |  |
| K850 |  |  |  |  |
| K851 |  |  |  |  |
| K852 |  |  |  |  |
| K853 |  |  |  |  |
| K854 |  |  |  |  |
| K855 |  |  |  |  |
| K856 | - | - | - | Proben mit Zielzahlen, laut Auftrag kein Fund |
| K857 |  |  |  |  |
| K858 |  |  |  |  |
| K859 |  |  |  |  |
| K860 |  |  |  |  |
| K861 |  |  |  |  |
| K862 |  |  |  |  |
| K863 |  |  |  |  |
| K864 |  |  |  |  |
| K865 |  |  |  |  |
| K866 |  |  |  |  |
| K867 |  |  |  |  |
| K868 |  |  |  |  |
| K869 |  |  |  |  |
| K870 |  |  |  |  |
| K871 |  |  |  |  |
| K872 |  |  |  |  |
| K873 |  |  |  |  |
| K874 |  |  |  |  |
| K875 |  |  |  |  |
| K876 |  |  |  |  |
| K877 |  |  |  |  |
| K878 | - | - | - | Proben mit Zielzahlen, laut Auftrag kein Fund |
| K879 |  |  |  |  |
| K880 |  |  |  |  |
| K881 |  |  |  |  |
| K882 |  |  |  |  |
| K883 |  |  |  |  |
| K884 |  |  |  |  |
| K885 |  |  |  |  |
| K886 |  |  |  |  |
| K887 |  |  |  |  |
| K888 |  |  |  |  |
| K889 |  |  |  |  |
| K890 |  |  |  |  |
| K891 |  |  |  |  |
| K892 |  |  |  |  |
| K893 |  |  |  |  |
| K894 |  |  |  |  |
| K895 |  |  |  |  |
| K896 |  |  |  |  |
| K897 |  |  |  |  |
| K898 |  |  |  |  |
| K899 |  |  |  |  |
| K900 |  |  |  |  |
| K901 |  |  |  |  |
| K902 |  |  |  |  |
| K903 |  |  |  |  |
| K904 |  |  |  |  |
| K905 |  |  |  |  |
| K906 |  |  |  |  |
| K907 |  |  |  |  |
| K908 |  |  |  |  |
| K909 |  |  |  |  |
| K910 | - | - | - | Karriere bzw. Geld, nicht im Prototyp |
| K911 |  |  |  |  |
| K912 |  |  |  |  |
| K913 |  |  |  |  |
| K914 |  |  |  |  |
| K915 |  |  |  |  |
| K916 |  |  |  |  |
| K917 |  |  |  |  |
| K918 |  |  |  |  |
| K919 | nein | nein | F6 | Team-Seite zeigt fremde Fähigkeiten auf den Punkt; daten/kennen.json liest nur die Karriere |
| K920 |  |  |  |  |
| K921 |  |  |  |  |
| K922 |  |  |  |  |
| K923 |  |  |  |  |
| K924 |  |  |  |  |
| K925 |  |  |  |  |
| K926 |  |  |  |  |
| K927 |  |  |  |  |
| K928 |  |  |  |  |
| K929 |  |  |  |  |
| K930 |  |  |  |  |
| K931 |  |  |  |  |
| K932 |  |  |  |  |
| K933 |  |  |  |  |
| K934 |  |  |  |  |
| K935 |  |  |  |  |
| K936 |  |  |  |  |
| K937 |  |  |  |  |
| K938 |  |  |  |  |
| K939 |  |  |  |  |
| K940 |  |  |  |  |
| K941 |  |  |  |  |
| K942 |  |  |  |  |
| K943 |  |  |  |  |
| K944 |  |  |  |  |
| K945 |  |  |  |  |
| K946 |  |  |  |  |
| K947 | ja | teil | F11 | Bergtour.Rolle wird nirgends gesetzt, 6 Punkte bekommt niemand |
| K948 |  |  |  |  |
| K949 |  |  |  |  |
| K950 |  |  |  |  |
| K951 |  |  |  |  |
| K952 |  |  |  |  |
| K953 |  |  |  |  |
| K954 |  |  |  |  |
| K955 |  |  |  |  |
| K956 |  |  |  |  |
| K957 |  |  |  |  |
| K958 |  |  |  |  |
| K959 |  |  |  |  |
| K960 |  |  |  |  |
| K961 |  |  |  |  |
| K962 |  |  |  |  |
| K963 |  |  |  |  |
| K964 |  |  |  |  |
| K965 |  |  |  |  |
| K966 |  |  |  |  |
| K967 |  |  |  |  |
| K968 |  |  |  |  |
| K969 |  |  |  |  |
| K970 |  |  |  |  |
| K971 |  |  |  |  |
| K972 |  |  |  |  |
| K973 |  |  |  |  |
| K974 |  |  |  |  |
| K975 |  |  |  |  |
| K976 |  |  |  |  |
| K977 |  |  |  |  |
| K978 |  |  |  |  |
| K979 |  |  |  |  |
| K980 |  |  |  |  |
| K981 | ja | - | - | Proben; Projektprüfung zu den zehn Lagen vorhanden, Regeln einzeln nachgerechnet |
| K982 | ja | - | - | Proben; Projektprüfung zu den zehn Lagen vorhanden, Regeln einzeln nachgerechnet |
| K983 | ja | - | - | Proben; Projektprüfung zu den zehn Lagen vorhanden, Regeln einzeln nachgerechnet |
| K984 |  |  |  |  |
| K985 | ja | - | F12 | Verschollene.FernVorbei ruft nur eine Prüfung auf, im Spiel nie |
| K986 |  |  |  |  |
| K987 |  |  |  |  |
| K988 |  |  |  |  |
| K989 |  |  |  |  |
| K990 |  |  |  |  |
| K991 |  |  |  |  |
| K992 |  |  |  |  |
| K993 |  |  |  |  |
| K994 |  |  |  |  |
| K995 |  |  |  |  |
| K996 |  |  |  |  |
| K997 |  |  |  |  |
| K998 |  |  |  |  |
| K999 |  |  |  |  |
| K1000 |  |  |  |  |
| K1001 |  |  |  |  |
| K1002 |  |  |  |  |
| K1003 |  |  |  |  |
| K1004 |  |  |  |  |
| K1005 |  |  |  |  |
| K1006 |  |  |  |  |
| K1007 |  |  |  |  |
| K1008 |  |  |  |  |
| K1009 |  |  |  |  |
| K1010 |  |  |  |  |
| K1011 |  |  |  |  |
| K1012 |  |  |  |  |
| K1013 |  |  |  |  |
| K1014 |  |  |  |  |
| K1015 |  |  |  |  |
| K1016 |  |  |  |  |
| K1017 |  |  |  |  |
| K1018 |  |  |  |  |
| K1019 |  |  |  |  |
| K1020 | ja | - | - | Kartenbau waende_sperren und Linienvorschlag; Blindprobe kein Knopf |
| K1021 | ja | - | - | Kartenbau waende_sperren und Linienvorschlag; Blindprobe kein Knopf |
| K1022 |  |  |  |  |
| K1023 |  |  |  |  |
| K1024 | - | - | - | Proben mit Zielzahlen, laut Auftrag kein Fund |
| K1025 |  |  |  |  |
| K1026 |  |  |  |  |
| K1027 |  |  |  |  |
| K1028 |  |  |  |  |
| K1029 |  |  |  |  |
| K1030 |  |  |  |  |
| K1031 |  |  |  |  |
| K1032 |  |  |  |  |
| K1033 |  |  |  |  |
| K1034 |  |  |  |  |
| K1035 |  |  |  |  |
| K1036 |  |  |  |  |
| K1037 |  |  |  |  |
| K1038 |  |  |  |  |
| K1039 |  |  |  |  |
| K1040 |  |  |  |  |
| K1041 |  |  |  |  |
| K1042 |  |  |  |  |
| K1043 |  |  |  |  |
| K1044 |  |  |  |  |
| K1045 |  |  |  |  |
| K1046 |  |  |  |  |
| K1047 |  |  |  |  |
| K1048 |  |  |  |  |
| K1049 |  |  |  |  |
| K1050 |  |  |  |  |
| K1051 |  |  |  |  |
| K1052 |  |  |  |  |
| K1053 |  |  |  |  |
| K1054 |  |  |  |  |
| K1055 |  |  |  |  |
| K1056 |  |  |  |  |
| K1057 |  |  |  |  |

# Mountain Master Coding-Plan World Mode v16

31.12.2026

## Wo es steht

Die Pause vom 26.12.2026 ist vorbei. Schritt 1 bis 6 sind fertig, zuletzt FIX-11.

| Schritt | Was | Stand |
| --- | --- | --- |
| 7 | Expeditionen, Seiten, Ereignisse zuhause mit schlichten Arbeitstexten | Expeditionen freigegeben, Seiten warten auf S4e und S6 |
| Texte | Englisch und Deutsch, macht der Textchat nach den Texten am Berg | wartet |
| 8a | RED für den Kern (Regeln ohne Seiten): Schalter, Übergänge, Gleichheit, die zwei Listenprüfer, Gegenprüfer | sobald Expeditionen und Ereignisse abgenommen sind, neben dem Prototyp |
| 8b | RED für die Seiten: Spieler und Verstand, ganze Karrieren über die Knöpfe | sobald die Seiten stehen |
| 8c | Welt eichen, Probekarrieren, zuletzt fertig zum Veröffentlichen (Installer, Updates) | wartet, bis der Expedition Mode geeicht ist |

## Ziel und Umfang

Der World Mode ist die Karriere rund um die Touren aus dem Prototyp. Man fängt als Kind oder als Erwachsener an, lebt, arbeitet, plant und klettert ab 1963, und alle anderen Kletterer tun dasselbe. Er ist fertig, wenn eine ganze Karriere vom Anfang bis zum Ende rund läuft und die Welt daneben glaubwürdig Geschichte schreibt.

| Was schon da ist | Woher |
| --- | --- |
| Alle Regeln, fertig besprochen und geprüft | Konzept v452, Punkte 8 bis 11 und 9.2a bis 9.8 |
| Rund 70 Probeprogramme mit Zahlen | verfahren/spiel/ |
| Daten zu Kletterern, Ländern, Löhnen, Vereinen, Geldgebern, Orten und Namen | daten/ |
| Entwürfe aller Seiten | oberflaeche/ |
| Alles am Berg | Prototyp, Coding-Plan v9 |

## Pakete in Reihenfolge

41 Pakete in neun Strängen. Die Reihenfolge folgt P135: zuerst Kalender, dann andere Kletterer und Chronik, zuletzt Alltag und Geld.

| Nr. | Paket | Was es kann | Konzept | Vorlage in verfahren/spiel | Braucht |
| --- | --- | --- | --- | --- | --- |
| WM0.1 | Kalender | Wochenplan und Tage, Jahreszeiten, Übergang zwischen Zuhause, Reise und Berg, Speichern | P77, P78, P11, P246 | jahreszeit | S4e |
| WM0.2 | Welt im Takt | Gerechnet wird nur, wer am Berg ist oder gerade etwas entscheidet. Wer zuhause ist, kostet nichts, Geld und Training werden nachgerechnet, wenn sie jemand braucht. Fern nur das Ergebnis je Etappe, nah genau | P91, P93, P115, P116, P117, P122, P167 | am_selben_berg, etappen | WM0.1, S4d |
| WM0.3 | Reisen | Wege, Kosten und Dauer je Jahr, Anmarsch, Hausberge, gute Reisezeit | P73, P74, P76, P131, P132, P244 | anmarsch, reisezeit | WM0.1 |
| WM0.4 | Alle Karten | Gegenden nachladen und wieder vergessen, Nachbarstücke, verlassene Lager, was vorher am Berg war | P312, P329, P115, P118 | karten | WM0.2 |
| WM1.1 | Die Welt am 1. Januar 1963 | 149 vorgefertigte und viele gewürfelte Kletterer, ihre Erfolge, Partner, Bekannte und schon geplanten Expeditionen | P204, P209, P212, P230, P274 | figuren, bekannte, startansehen, zum_start, frauen | S2 |
| WM1.2 | Nachwuchs und Herkunft | Neue Kletterer je Land und Jahrzehnt, Wohnorte, umziehen, Kinder, die selbst klettern | P73, P81, P82, P153, P197, P205 | umziehen, zweite_generation | WM1.1 |
| WM1.3 | Lernen und Form | Lernen auf Touren und im Training, Form verlieren, einüben, bei der Arbeit lernen und Form halten | P55, P56, P57, P62 | talent_und_bedeutung | S3 |
| WM1.4 | Älter werden | Kraft, Krankheiten, Herz und Schlaganfall, natürlicher Tod | P121, P210, P299, P322 | altern, schlaganfall | WM1.3 |
| WM1.5 | Kindheit und Jugend | Tutorial ab etwa 4 Jahren, erste Skills und Kontakte, sieben Startregionen, oder gleich erwachsen anfangen | P35, P186, P188 | jugend | WM1.3, WM2.1 |
| WM2.1 | Beziehungen | Vertrauen und Sympathie über Jahre, Streit, Rivalen, Freunde des Betroffenen | P48, P49, P50, P51, P52, P53, P130 | kletterpaar | S4e |
| WM2.2 | Kennenlernen | Klettergarten, Hütte, Verein, Tour, wen man kennt und was man voneinander weiß. Verschlossene brauchen doppelt so viele Abende (FIX-11) | P87, P198, P305, P306, P297 | begegnung, kennenlernen, kennen, zusammen_weg | WM2.1 |
| WM3.1 | Ziele und Lebenstraum | Was jemand will und wie wichtig es ihm ist, Traum aufgeben oder verschieben, was die Leute 1963 im Kopf bremst, obwohl sie es könnten | P216, P229, P267, P270, P280, P30, P59 | ziele, traum_weg, bedeutung | WM1.1 |
| WM3.2 | Saison und Jahre planen | Was dieses Jahr und die nächsten Jahre dran ist, Zeit, Geld und Familie, Wochenendtouren mit halben Reisetagen am Freitag und Sonntag, fester Partner im Wochenplan, wo und wovon man lebt, umziehen wollen | P217, P218, P228, P288, P343, P85, P268 | saison | WM3.1, WM0.1 |
| WM3.3 | Route aussuchen und vorbereiten | Wissen über den Berg, Bilder, erkunden, mehrere Versuche, weiterziehen, besseres Angebot | P219, P221, P222, P223, P224, P225, P226, P227, P231, P183, P285, P286, P350 | route_waehlen, versuche, weiterziehen, angebote, umplanen | WM3.2, S4b |
| WM3.4 | Mitkommen und absagen | Wen man fragt, wer zusagt, wer absagt, was es auslöst | P149, P233, P235, P247, P298 | mitkommen, absagen, einladung | WM3.2, WM2.1 |
| WM4.1 | Einladungen und eigene Expeditionen | Einladung mit Rechten und Pflichten, Team zusammenstellen, Größe, vorbereiten, einlagern, Liste, bis wann was erledigt sein muss. Verhandeln und zusagen (Angebot und Gegenangebot, versprochene Aufgabe und Höhe) | P84, P133, P232, P241, P242, P243, P245, P248, P92, P234 | organisieren, teamgroesse, einlagern | WM3.4 |
| WM4.2 | Genehmigungen | 12 Länder, Sperrjahre, Warteliste, ohne Genehmigung gehen und die Folgen | P12, P75, P281, P282, P283, P284 | genehmigung, ohne_genehmigung | WM4.1 |
| WM4.3 | Vereine, Staaten und Firmen | Alpenvereine, Kader, große Leiter, Firmen am Everest, Ostblock und China: Pass, Westgäste, Trainingsjahr und Sommer in der Sowjetunion, Expeditionen je Jahr, im Westen bleiben | P127, P166, P250, P275, P276, P277, P278, P279, P287, P83, P187 | verein, vereine | WM4.1 |
| WM4.4 | Hochträger werden Bergsteiger | Vom Träger zur eigenen Figur | P18, P163, P165 | keine | WM4.1 |
| WM4.5 | Unfaire Tricks und Geschichten | Absprachen brechen, erzählen, lügen, Streit um Gipfel | P238, P239, P240 | tricks, erzaehlen | WM2.1 |
| WM5.1 | Beruf und Urlaub | Berufe je Land, Arbeitswoche, Urlaub, kündigen, Bergführer, Saisonarbeit, Profi | P79, P89, P90, P218, P228, P271 | geld, profi | WM0.1 |
| WM5.2 | Haushalt | Lohn, Miete, Haus, Kredit, Lebensstandard, Absicherung für die Rettung | P151, P162, P220, P264 | geld, lebensstandard, familienkosten | WM5.1 |
| WM5.3 | Ausrüstung kaufen | 13 Teile, Preise und was es wo gibt, flicken, Bilder und Bücher | P31, P141, P139, P223 | keine | WM5.2 |
| WM5.4 | Geldgeber | Firmen, Stiftungen, Förderer, Vereine und Staat, Bedingungen und Rechte | P142, P143, P144, P145, P146, P147, P148, P153, P154, P155, P156, P157, P249, P251, P252, P294 | stiftung, rechte | WM5.2, WM6.1 |
| WM5.5 | Privatleben | Partner, Hochzeit, Kinder, Trennung, Angst um den Kletterer, Tod in der Familie, der Partner fährt mit, zusammenziehen, umziehen mit Familie, der Partner gewinnt Vertrauen | P195, P196, P200, P202, P255, P257, P265, P272, P201, P256, P259, P260, P261, P262, P263, P266, P307 | partner, partner_gefahr, familie, kinder, trennung, glaube | WM2.1, WM5.2 |
| WM5.6 | Mentor | Einen Mentor finden und selbst einer werden | P273 | mentor, mentor_welt | WM2.1 |
| WM6.1 | Ansehen und Ruhm über Jahre | Szene und Öffentlichkeit, Rückgang, Sammelziele, große Preise, Erste Frau, Erster aus dem Land | P32, P33, P34, P86, P88, P127, P189, P190, P191, P316, P317, P318, P315, P332 | ansehen, ansehen_beispiele, ruhm, direttissima | S4b, WM1.1 |
| WM6.2 | Chronik | Wer was wann als Erster gemacht hat, eigene Namen für neue Routen, eigene Geschichte jeder Figur | P32, P211, P337 | namen | WM6.1 |
| WM6.3 | News und Nachrichten | Zeitung der Szene und persönliche Post, getrennt, Neuerungen in der Welt | P194, P327 | news | WM6.2 |
| WM6.4 | Vermarktung | Bücher, Vorträge, Rechte, Film | P253, P254, P293, P294 | buch, angebote | WM6.1, WM5.2 |
| WM6.5 | Karriereende | Ruhiger werden, Halbrente, Rente, Ehrungen, Tod und in derselben Welt weiterspielen, aus der Halbrente zurückkommen, mit dem eigenen Kind weiterspielen | P22, P280, P289, P290, P291, P292, P295, P199, P296 | ruhiger | WM3.1, WM1.4 |
| WM7.1 | Zuhause und Planung | Den Freund im Wochenplan eintragen, Stürzen im Klettergarten zuhause, nach der Kindheit in die Karriere. Home, Planung, Reise, Kletterer, neue Route nach den Entwürfen, New career und Liste der Spielstände im Menü, von der Karriere auf die Karte des Bergs und zurück, mit eigener Ausrüstung (Anfragen 1, 7, 19, 36, 42 in `spiel/WM_ANFRAGEN.md`) | P304 | Entwürfe in oberflaeche/ | WM0.1 |
| WM7.2 | Welt und Archiv | Welt, Berg mit Geschichte, alle Kletterer, eigene Geschichte | P304 | Entwürfe in oberflaeche/ | WM6.2 |
| WM7.5 | Kindheit als Tutorial | Alle festen Touren von 7 bis 17 wirklich auf der Karte klettern und dabei jede Bedienung selbst lernen, eigene Touren von 15 bis 17, Seiten und Bilder. Auftrag `spiel/AUFTRAG_KINDHEIT.md`, eigener Chat, läuft schon vor den übrigen Seiten | P35, P186, P188 | jugend | WM1.5, S6 |
| WM7.6 | Führungen selbst spielen | Als Bergführer mit seinen Kunden wirklich auf die Karte gehen oder die Führung überspringen, einstellbar für alle und für jede einzelne. Der Kern rechnet sie schon (Anfrage 42) | P36, P90 | keine | WM7.1, WM5.1 |
| WM7.3 | Ereignisse zuhause | Liste der Ereignisse durchgehen, fehlende bauen, mit schlichten Arbeitstexten. Die fertigen Texte macht der Textchat | P40, P230, P258 | keine | WM3 bis WM6 |
| WM7.4 | Deutsche Texte | Alles übersetzen, wenn die englischen Texte feststehen | P330 | keine | WM7.3 |
| WM8.1 | RED 5 | Zwei Prüfungen, Fehler im Code und Konzept gegen Code. Danach beheben | alle | keine | WM0 bis WM7 |
| WM8.2 | Probekarrieren | Viele Karrieren und viele Welten bis 2020 laufen lassen, ohne und mit Spieler | P117 | Arbeitspunkte A5, A6, A7, A16, A27, A30, A33, A34, A43, A44, A45, A46, A51 | WM8.1 |
| WM8.3 | Eichen | Alle Startwerte an echten Zahlen einstellen, in vier Stufen (Umwelt, Fähigkeiten, Eigenschaften, Gegenprobe), siehe Ende von `spiel/AUFTRAG_EICHEN.md` | A48 | Eichliste in spiel/EICHEN.md | WM8.2 |
| WM8.4 | Fertig zum Veröffentlichen | Installer mit allen Karten, Namen prüfen, Updates ohne kaputte Spielstände | P313, P324, A8 (mehr Kletterer aus Nepal und Pakistan), A9, A41 (Sperrjahre), A42 (Urlaub je Land) | keine | WM8.3 |

## Ablauf

Entschieden am 24.12.2026. Statt sechs Wellen gibt es acht Themen mit je einem Chat. Geändert am 25.12.2026: Zuerst laufen Zeit, Leute und Geld, weil die anderen auf ihnen aufbauen, danach kommen zwei Prüfungen (RED 3) und erst dann die übrigen fünf. Die Berge werden daneben geeicht (`spiel/AUFTRAG_EICHEN.md`), die Themen ändern deshalb nichts an den Regeln am Berg. Fehlt etwas aus einem anderen Thema, baut man mit einem Platzhalter weiter und tauscht ihn später.

| Schritt | Wer | Was | Wann |
| --- | --- | --- | --- |
| Gerüst | 1 Chat | WM0.1 und alle Anschlüsse zwischen den Themen, mit Platzhaltern | seit 24.12.2026, neben RED |
| Ferne Touren (WM-E) | 1 Chat | Etappenblatt je Karte, damit Touren weit weg ohne Karte gerechnet werden, mögliche neue Routen, Gleichheitstest | seit 24.12.2026, neben RED |
| Daten | 2 Chats mit Sonnet | A28, A29, A50 und A39, A40, A47 | fertig am 24.12.2026 |
| Erste drei Themen | 3 Chats | Zeit, Leute, Geld (`spiel/AUFTRAG_WM_THEMEN.md`) | neben dem Eichen der Berge, vorbereitet am 25.12.2026 |
| Kindheit | 1 Chat | WM7.5, Kindheit als echtes Tutorial | neben RED 3 und dem Eichen |
| RED 3 | 2 Prüfungen | Fehler im Code und Konzept gegen Code, für Gerüst, ferne Touren, Zeit, Leute und Geld. Danach beheben | wenn die ersten drei Themen angenommen sind |
| FIX-9 | 1 Chat | Welt und Berg verbinden (`spiel/AUFTRAG_FIX.md`) | nach dem Eichen der Berge |
| FIX-10 | 1 Chat | Funde aus RED 3 und herrenlose Anfragen | wenn beide Prüfer fertig sind |
| Karten berichtigen | 1 Chat | Fehler aus dem Eichen, auf allen Karten (`verfahren/AUFTRAG_KARTEN_EICHEN.md`) | seit 26.12.2026, neben FIX-9 |
| EICHEN-D | 1 Chat | Berge eichen, letzte Runde | nach den Karten und FIX-9 |
| Zweite Themen | 3 Chats | Beziehungen, Ruhm, Planung (`spiel/AUFTRAG_WM_THEMEN.md`) | freigegeben am 26.12.2026 |
| RED 4 | 2 Prüfungen | Beziehungen, Ruhm und Planung, Fehler im Code und Konzept gegen Code. Danach beheben (vom Auftraggeber am 25.12.2026 entschieden) | wenn die drei Themen angenommen sind |
| FIX-11 | WM-ZEIT | Funde aus RED 4 | fertig und angenommen am 31.12.2026 |
| **7 Letzte Themen** | mehrere Chats | Expeditionen (WM4), Seiten (WM7.1, WM7.2, WM7.6) und Ereignisse zuhause (WM7.3) mit schlichten Arbeitstexten | Expeditionen freigegeben am 31.12.2026. Seiten, sobald S4e und S6 fertig sind |
| Prüfer | 1 Chat | setzt laufend zusammen, testet das Ganze, schreibt auf, was rot ist und wem es gehört | mit den Themen |
| Abnahme | Betreuer | prüft, legt Fragen vor | danach |
| Texte | der Chat, der die Texte am Berg überarbeitet | Alle Texte des World Mode, Englisch und Deutsch (WM7.4 und der Textteil von WM7.3), nach `spiel/TEXTREGELN.md` | nach den Texten am Berg |
| **8 Schluss** | | In dieser Reihenfolge: RED für das Ganze und beheben (WM8.1), Welt eichen (WM8.3), Probekarrieren (WM8.2), zuletzt fertig zum Veröffentlichen mit Installer und Updates (WM8.4) | erst, wenn der Expedition Mode fertig geeicht ist. Er ist die Voraussetzung für die Welt |

Geändert am 31.12.2026 (Auftraggeber): RED für den World Mode wartet nicht mehr auf das Eichen, sondern läuft neben dem Prototyp (8a und 8b). Funde, die nur an ungeeichten Zahlen hängen, kommen in `spiel/ZAHLEN_OFFEN.md` und zählen nicht als Fehler.

Nachgemeldet am 31.12.2026 (Auftraggeber): Erdbeben (Saison, Rettung, Zeitung, Folgen zuhause) und Schuld nach einer Lawine gehören zu Schritt 7, WM4.1 und WM7.3. Auftrag `spiel/AUFTRAG_LAWINEN.md` Teil 2 und 3.

Geändert am 31.12.2026 (Auftraggeber): Seiten und Ereignisse zuhause gehören zu Schritt 7, die Texte in beiden Sprachen macht der Textchat, Schritt 8 wartet auf das Eichen des Expedition Mode.

| Thema | Ordner in spiel/kern/Karriere/ | Pakete in dieser Reihenfolge |
| --- | --- | --- |
| 1 Zeit | Zeit/ | WM0.2, WM0.3, WM0.4 |
| 2 Leute | Leute/ | WM1.1, WM1.3, WM1.4, WM1.2, WM1.5 |
| 3 Beziehungen | Beziehungen/ | WM2.1, WM2.2, WM5.5, WM5.6, WM4.5 |
| 4 Planung | Planung/ | WM3.1, WM3.2, WM3.3, WM3.4 |
| 5 Expeditionen | Expeditionen/ | WM4.1, WM4.2, WM4.3, WM4.4 |
| 6 Geld | Geld/ | WM5.1, WM5.2, WM5.3, WM5.4 |
| 7 Ruhm | Ruhm/ | WM6.1, WM6.2, WM6.3, WM6.5, WM6.4 |
| 8 Seiten | kern/Seiten/Karriere/ und oberflaeche/ | WM7.1, WM7.2, WM7.6 |

Ergänzt am 25.12.2026 aus RED 3 (Konzept gegen Code): Fünf Dinge standen im Konzept, aber in keinem Paket. Sie gehören jetzt zu WM1.3, WM3.2, WM4.3 und WM6.5.

## Damit nichts liegen bleibt

Abgeglichen am 25.12.2026: alle 349 Entscheidungen im Konzept, alle Datendateien, alle Seitenentwürfe, alle offenen Anfragen und alle Arbeitspunkte.

**Diese Datendateien liest das Spiel noch nicht.** Ein Paket ist erst fertig, wenn es seine Datei benutzt.

| Paket | Datei in daten/ |
| --- | --- |
| WM2.2 | kennen, kennenlernen, leute_kennenlernen, eigenschaften_aenderungen |
| WM3.1 | nach_erlebnis |
| WM3.3 | route_aussuchen, weiterziehen |
| WM4.1 | einladung, einlagern, organisieren |
| WM4.2 | ohne_genehmigung |
| WM4.3 | vereine_und_leiter |
| WM5.5 | heirat_und_kinder |
| WM6.2 | tote_bis_1962, hall_of_fame_tote, personen_geschichte |
| WM6.3 | neuerungen_news |
| WM6.5 | ruhiger_werden |
| WM7.3 | ereignisliste |

**Offene Anfragen an Themen, die schon fertig sind,** gehen an die Aufräumaufträge, damit sie nicht herrenlos sind.

| Auftrag | Anfragen |
| --- | --- |
| WM-KIND | 28 |
| FIX-9, nach dem Eichen | 3, 12, 17, 18, 24, 26, 27, 43 |
| FIX-10, nach RED 3 | 2 und 30 (Folgen der Tour des Spielers), 25, 35, 36 (Kern), 37 |

Alle übrigen offenen Zeilen gehören zu einem Thema, das noch kommt (Beziehungen 23, 29, 38. Planung 11, 21, 33, 39. Expeditionen 13, 22, 34, 40. Ruhm 32, 41. Seiten 1, 7, 19, 42). Jedes Thema schließt seine Zeilen, sonst wird es nicht abgenommen.

## Tests und Abnahme

Es gelten alle Regeln aus dem Coding-Plan des Prototyps (kein Test über 20 Minuten, keine Dateizugriffe beim Spielen, nur eigene Proben, keine GitHub Actions). Dazu kommt:

| Was | Wie | Rot, wenn |
| --- | --- | --- |
| Tempo der Welt | Zwei Spielwochen in einer Welt mit 1.000 Leuten, eine ruhige und eine im Hochsommer. Einmal 1963 und einmal nach 50 Jahren | über 2 Sekunden oder später langsamer als am Anfang |
| Spielstand | Nach 10, 30 und 57 Jahren | er schneller wächst als die Zahl der Leute und Ereignisse in der Chronik |
| Glaubwürdige Geschichte | 20 Welten ohne Spieler bis 2020 | die großen Ziele viel zu früh oder nie fallen |
| Ganze Karriere | Feste Probekarrieren für Elite, Regional und Hobby | sie hängen bleibt, sich widerspricht oder etwas unmöglich wird |

## Was noch fehlt oder riskant ist

| Punkt | Was | Vorschlag |
| --- | --- | --- |
| Daten | Bergwerte (A28), Erstbesteigungen (A29), Anmärsche (A39), Orte (A40), Tote bis 1962 (A50) und erstes Dorf (A47) | Fertig am 24.12.2026, vieles geschätzt, siehe recherche/BERICHT_D1.md und BERICHT_D2.md |
| Ereignisse | Viele Lagen zuhause haben noch keinen Text (A49, A10) | Erst zählen, wie oft eine Lage vorkommt, dann schreiben |
| Tempo | Normale Wochen sind unkritisch, der Vortest brauchte 0,04 Sekunden (P117). Seit P343 planen die Leute übers Jahr verteilt, voll wird es nur im Hochsommer | Die Hochsommerwoche in WM0.2 messen |
| Größe | Alle Karten zusammen sollen höchstens rund 6 GB haben (P329) | Nach der dritten Kartenwelle messen, sonst Grundspiel und Kartenpaket |
| Zahlen | Fast alles sind Startwerte | Die Berge werden schon jetzt geeicht, der World Mode erst am Ende (WM8.3) |

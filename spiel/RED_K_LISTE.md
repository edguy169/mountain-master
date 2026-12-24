# RED-K, Liste aller Regeln im Prototyp

Geprüfter Stand `b8935ad`. Vom Konzept v448 aus gelesen, von vorn bis hinten. Die Zeile meint `konzept/Konzept_v450.txt`, S3 meint die Entscheidungen vom 24.12.2026 in `spiel/AUFTRAG_S3.md`. Zahlenreihen stehen in der Reihenfolge der Tabelle im Konzept.

| Ergebnis | Zahl |
|---|---|
| Stimmt | 444 |
| Kommt noch | 132 |
| Offen | 41 |
| Vergessen | 5 |
| Halb | 11 |
| Falsch | 8 |
| Fehlt | 5 |
| Widerspruch | 1 |

## Übersprungene Kapitel und Grund

Alles wurde gelesen. Diese Teile stehen nicht als Regel in der Liste, weil sie im Prototyp nicht vorkommen (P323, Coding-Plan „Nicht drin“).

| Zeilen | Thema | Grund |
|---|---|---|
| 191 bis 403 | Lernen, Lernpunkte, Berufe | Karriere |
| 958 bis 992 | Passt jemand zu einem Schwerpunkt (Vereine) | Karriere |
| 1409 bis 2012 | Zeit zuhause, Wochenplan, Geld, Wohnen, Beruf, Urlaub, Kredit | Karriere |
| 2125 bis 2380 | Löhne je Land, Staat plant, Pass, Leben im Kader | Karriere |
| 2381 bis 2858 | Kindheit und Jugend | Karriere |
| 2881 bis 3163 | Reisen, Anmarsch, Fracht | fällt weg, die Tour beginnt am Ausgangspunkt |
| 5043 bis 5488 | Genehmigungen, Sperrjahre, Kriegsgebiete | fällt weg |
| 7860 bis 7926 | Abenteuer ohne Klettern | keine Karte im Prototyp |
| 9779 bis 9852 | Kosten der Rettung und Versicherung | Geld |
| 9917 bis 10103 | Feste Figuren, Organisatoren, Gäste | Szene |
| 10444 bis 10516, 10700 bis 12430 | Geld der anderen, Beziehungen außerhalb der Tour, Partner, Kinder | Szene und Familie |
| 12587 bis 13336 | Klettern ohne Genehmigung, Ruf, Einladungen, Verträge | Karriere |
| 13368 bis 14180, 14292 bis 14694 | Ziele, Saisonplanung, Beruf, Familie und Risiko | Karriere |
| 15445 bis 16540 | Kosten, Geldgeber, Vereine, Firmen | Karriere |
| 17650 bis 18130 | News, Karriereende, Halbrente, Alterstod | Karriere |
| 20018 bis 20498 | Übernahme, Lücken, Arbeitspunkte | keine Spielregeln |
| 20785 bis 20796 | Vorlagen und Recherche | allgemeine Hinweise, Vorlagen stehen unter P323 |

Regeln für Pakete, die noch nicht dran sind (S4, S5, S7), stehen in der Liste, dort aber in größeren Blöcken.


## Die Regeln

| Nr. | P | Zeile | Regel und Sollwert | Ergebnis | Beleg |
|---|---|---|---|---|---|
| K001 | §59, P323 | 8-40 | Nach dem Start passiert nichts nur, weil es wirklich passiert ist; keine Erfolgsprozente für den Spieler, gute Kletterer schätzen nur besser | Stimmt | Kein Text und keine Seite nennt eine Chance, 932 Texte durchsucht |
| K002 | P22 | 56 | Zwei Modi: einer speichert automatisch und der Tod ist endgültig, der andere darf jederzeit speichern und laden | Stimmt | FIX-3, S4e: `SpielkernSeiten`, gespeichert wird auch nach jedem Tag am Berg, im Basislager und auf dem Marsch, `BasislagerTests.Speichern_nach_jedem_Tag` |
| K003 | P5 | 67 | Zehn Fähigkeiten von 1 bis 10: Fels, Eis, Ausdauer, Kraft, Höhe, Überleben, Orientierung, Risikoeinschätzung, Nerven, Führung | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K004 | P56, §7.5 | 126-135 | Talentstufen fünf (niedrig, normal, gut, Elite, außergewöhnlich). Grenze: niedrig bis gut überall 8, Elite 9, außergewöhnlich 10 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K005 | §7.5 | 136-180 | Schwerpunkte sieben. Hauptfeld und verwandte Felder je Schwerpunkt mit den Grenzen für Elite und Außergewöhnlich, alles andere bis 8 (Tabelle, 7 Zeilen) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K006 | §7.5 | 136 | Allrounder: nirgends 10; Elite 4 der verwandten bis 9; außergewöhnlich alle acht verwandten (alle außer Kraft und Höhe) bis 9 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer`, mit K005 |
| K007 | P15 | 407 | 66 Eigenschaften, 50 Charakter und 16 Körper. Höhentalent und schlechter Höhentyp gibt es nicht | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K008 | P15 | 410 | Je Kletterer 3 bis 6 vom Charakter und höchstens 2 vom Körper, Gegensätze schließen sich aus | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer`, mit K037 |
| K009 | P15 | 420 | Kälteresistent / kälteempfindlich: kühlt 12 % langsamer / schneller aus | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K010 | P15 | 422 | Hitzeresistent / hitzeempfindlich: Hitze trifft 12 % schwächer / stärker | Offen | Nur gelesen, dabei kein Fehler gesehen |
| K011 | P15 | 424 | Tiefe / flache Reserven: Abzüge bei wenig Energie 18 % kleiner / größer | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K012 | P15 | 429 | Schnelle / langsame Erholung: 12 % mehr / weniger aus derselben Pause | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K013 | P15, P121 | 431 | Robust: Rückfälle und Dauerschäden 12 % seltener, verletzungsanfällig 15 % öfter, beim Sturz selbst keine Wirkung | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K014 | P15 | 435 | Starker / schwacher Magen: Durchfall 25 % seltener / 30 % öfter | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K015 | P15, P60 | 440 | Appetit in der Höhe / keiner: Auszehrung 12 % langsamer / schneller | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K016 | P15 | 448 | Leichter Schlaf: Nächte stören 15 % mehr, Gefahren merkt er 20 % eher. Tiefer Schlaf: 15 % weniger, 22 % seltener | Stimmt | S4.4b und S4.4c: Bei einer Lawine und beim Zelt im Lager wachen nachts 50, 60 und 39 % rechtzeitig auf, geprüft |
| K017 | P15 | 457 | Furchtlos, abgebrüht, gefühlskalt, ruhig unter Druck getrennt: Schreck durch Gefahr, Trauer, Hilfe für Partner, Panik im Notfall | Kommt noch | S4.1 |
| K018 | P15 | 477 | Charakter am Berg: waghalsig/vorsichtig, stur, geduldig, Panik, entschlossen, optimistisch, anpassungsfähig, diszipliniert, stolz wirken auf Umkehr, Warten, Tempo | Kommt noch | S4.1 |
| K019 | P150 | 586 | Vorlieben: mag 2 bis 4 aus 12 Arten, Gegend 0 bis 2 aus 4, macht nie 0 bis 2 aus 4. Was er nie macht, macht er nie | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer`, mit K037 |
| K020 | P206 | 606-614 | Reihenfolge Herkunft, Talent, Körper, Charakter, nie, mag, Gegend | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer`, mit K021 |
| K021 | P206 | 609 | Körper 0, 1, 2 mit 20, 60, 20 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K022 | P206 | 610 | Charakter 3, 4, 5, 6 mit 15, 35, 35, 15 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K023 | P206 | 611 | Nie macht 0, 1, 2 mit 65, 30, 5 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K024 | P206 | 612 | Mag 2, 3, 4 mit 35, 45, 20 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K025 | P206 | 613 | Gegend 0, 1, 2 mit 50, 40, 10 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K026 | P206 | 616-641 | Schwerpunkt je Region, Tabelle 11 Zeilen mal 7 Spalten | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K027 | P207 | 642-650 | Sherpas: Höhe 58, Ausdauer 15, Überleben 10, Eis 5, Allrounder 5, Leitung 5, Fels 2 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K028 | P207 | 652 | In Nepal zwei von drei Kletterern Sherpa, 90 % davon im Khumbu, Rest Kathmandu. Andere Nepalesen nach Zeile Nepal, Indien | Falsch | B. Gewürfelte Nepalesen sind zu 19 % Sherpas statt zu zwei Dritteln, davon 55 statt 90 % aus dem Khumbu (`Anlage.WuerfleOrt`) |
| K029 | P207, P310 | 655 | Sherpas in Indien wohnen in Darjeeling, dort gut die Hälfte Sherpa | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer`, mit K445 |
| K030 | P207 | 658 | Sherpas haben nie niedriges Talent und starten mit mehr Punkten | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer`, mit K440 |
| K031 | P207 | 661 | Spieler darf als Sherpa starten und das Talent frei wählen | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer`, mit K066 |
| K032 | P206 | 663-697 | Talent zieht Eigenschaften und Vorlieben: typisch 4-mal, öfter 1,4- bis 2-mal, selten ein Fünftel (Tabelle 7 Zeilen, dazu Verbote: Fels meidet nie Bigwall, Eis meidet nie Winter) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer`, mit K038 |
| K033 | P206 | 698-703 | Region zieht Vorlieben: Osteuropa und Sowjetunion 2-mal Winter, Nord- und Südamerika 2-mal Bigwall, China bis Pakistan 2-mal große Höhe und selten Bigwall, frei allein; Japaner öfter Alpen, Himalaya; Sowjets, Pakistaner öfter kälteresistent, Afrikaner öfter hitzeresistent | Offen | Nicht geprüft. Gewichte nicht Zeile für Zeile verglichen |
| K034 | P208 | 703-916 | Körper und Charakter bei Vorlieben: öfter 1,4, seltener gut halb, kaum ein Fünftel (große Tabelle) | Offen | Nicht geprüft. Gewichte nicht Zeile für Zeile verglichen |
| K035 | P208 | 917 | Zehn Eigenschaften ohne Wirkung auf Vorlieben | Offen | Nicht geprüft. Gewichte nicht Zeile für Zeile verglichen |
| K036 | P208 | 921-930 | Vorlieben ziehen sich an: Himalaya zu große Höhe 2-mal, allein zu frei allein 2-mal; Grundhäufigkeit angesehene, berühmte Ziele, allein, Tempo gut halb, frei allein ein Drittel; neue Routen bei Gewürfelten rund 31 % | Offen | Nicht geprüft. Gewichte nicht Zeile für Zeile verglichen |
| K037 | P208 | 931-940 | Was nie zusammen vorkommt: Aufopfernd und egoistisch, ängstlich und abenteuerlustig, waghalsig und ängstlich, wetteifernd und ohne Ehrgeiz; Alpinstil und Belagerung; mögen und nie machen; frei allein und nie allein; Felskletterer, nur Fels und nie Bigwall; nur Fels und große Höhe, Himalaya, Winter, Belagerung; ängstlich, Panik und frei allein | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K038 | P206 | 942-957 | Probe Westeuropa, Anteile der Vorlieben je Talent (Vergleichstabelle) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K039 | P16 | 994 | 28 Zustände mit Schweregraden, dazu Krankheiten | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper`, mit K044 |
| K040 | §10.1 | 999 | Wie schlimm es ist, weiß auch der Betroffene nicht immer; behandeln nur wer da ist, es kann und Material hat; alte Verletzung kann schlimmer werden | Offen | Nur gelesen, dabei kein Fehler gesehen |
| K041 | P16 | 1005 | Heilzeit leicht 10 Tage, mittel 35, schwer 90 (Brüche 115), sehr schwer 180 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K042 | P121 | 1015 | Abzug sinkt während der Heilung täglich gleichmäßig; je Bergtag Rückfall mit einem Zehntel vom Rest (Hälfte 5 %, Viertel 2,5 %, Zehntel 1 %), dann eine Stufe schlimmer und Heilung von vorn | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K043 | P121 | 1064-1078 | Dauerschaden eine Stufe unter der Verletzung, höchstens Mittel; nur Zehen, Finger, Hand, Bein, Knie, Kopf, Rücken; Abzüge bei Fels und Eis zählen erst ab Feldwert 5; mehrere zählen zusammen | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K044 | P16 | 1081-1192 | Tabelle der 26 Zustände, Abzüge je Stufe (leicht, mittel, schwer, sehr schwer), Gibt es nicht beachten | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K045 | P16 | 1085 | Sehr schwer bei Quetschung, Rücken, innere Verletzung, Blitz, Hirnödem, Vergiftung macht kaum ansprechbar; benommen bei Gehirnerschütterung, Blitz, Unterkühlung, Hirnödem schwer, Vergiftung schwer; Hitze schwer kaum ansprechbar | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K046 | P16 | 1195-1220 | Welche Verletzung: Tabelle Sturz, Steinschlag, Eisschlag, Lawine, Spalte in Prozent (11 Zeilen) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K047 | P16 | 1222 | Anzahl: leicht 1, mittel 1 bis 2, schwer 1 bis 3, sehr schwer 2 bis 4. Erste hat die gewürfelte Stufe, jede weitere eine weniger, jede Art nur einmal | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K048 | P16 | 1225 | „Leicht verletzt“ halb leicht, halb mittel. „Schwer verletzt“ zwei Drittel schwer, ein Drittel sehr schwer | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K049 | P16 | 1228 | Gibt es die Stufe nicht, wird neu gezogen | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper`, mit K047 |
| K050 | P16 | 1229 | Prellung, Knie, Hand, Gesicht teilen sich bei leicht und mittel die Hälfte (je 12,5 %), Rest halb. Mit Helm wird Gehirnerschütterung zu 50 % neu gezogen | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K051 | P65 | 1234 | Durchfall: 8 % je Woche Anreise und Anmarsch, 2 % je Woche Basislager; 3 bis 5 Tage, Erholung halb, Anpassung steht | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K052 | P65 | 1241 | Höhenhusten: je Woche über 5.000 m ab der dritten; Höhe 3: 15 %, 5: 10 %, 8: 4 %, 10: 1 %; Nächte ein Viertel weniger; 3 % je Woche Rippenbruch; eine Woche unter 4.500 m weg | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K053 | P65 | 1246 | Lungenentzündung: 5 % nach völliger Erschöpfung oder starker Unterkühlung; Ausdauer minus 3; 2 bis 4 Wochen; oben nach einer Woche täglich 10 % Tod | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K054 | P65 | 1257 | Entzündete Wunde: 10 % je offene Verletzung ohne Versorgung, 2 % mit; jede Woche ohne Behandlung eine Stufe schlimmer | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K055 | P65, P210 | 1260-1275 | Schlaganfall halb so oft wie Herzinfarkt; Herzinfarkt je Jahr mit 45 0,015 %, 55 0,055 %, 65 0,18 %; beim Klettern 2,25-mal, über 8.000 m noch 3-mal; am Berg wie schweres Hirnödem | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K056 | P210 | 1276-1312 | Nach einem Schlaganfall je Tag 4.300 m 0,5 %, 5.300 1, 6.300 2, 7.300 4, 8.300 8 % (nur Edward Hilliard, im Prototyp nicht) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K057 | P65 | 1324 | Durst: nach 1, 2, 3 Tagen ohne Wasser leicht, mittel, schwer; ab 5 Tagen tödlich; über 35 Grad doppelt so schnell; ohne Ration im Schnee kein Wasser, im Tal schon | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K058 | P65 | 1328 | Hitze erst ab 35 Grad; ein ganzer Tag Gehen leicht; ab 40 Grad nach mehreren Tagen Hitzschlag; Schatten und Nachtmarsch helfen | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K059 | P65 | 1333 | Schneeblindheit nur ohne Brille in der Sonne auf Schnee: 5 Stunden leicht, ganzer Tag schwer (1 bis 3 Tage) | Stimmt | Zahlen nachgerechnet. S4.4c: Die Brille kann am Berg verloren gehen, `Bergtour.Blendet` |
| K060 | P65 | 1345 | Aufputschmittel: je Schlaf 1, 2, 3 geben 20, 28, 30 mehr gefühlte Energie; 2 leichte, 3 schwere Vergiftung, 4 Zusammenbruch, sehr schwer; je 1 Medizin; echte Energie sinkt weiter | Stimmt | Zahlen nachgerechnet. S4.4c: Wer sie nimmt, steht in `BergtourHelfen.cs` |
| K061 | P121 | 1353-1377 | Schmerztabletten: 1, 2, 3 senken Verletzungsabzug um 30, 48, 58 %; 2 leichte, 3 schwere, 4 Zusammenbruch; heilen nichts, helfen nicht gegen Höhe, Kälte, Krankheit; beide Arten vergiftet eine Stufe schlimmer | Stimmt | Zahlen nachgerechnet. S4.4c: Wer sie nimmt, steht in `BergtourHelfen.cs` |
| K062 | §10.6 | 1386-1410 | Altersgrenzen Erholung, Kraft, Ausdauer, steile Wände, kleine Tritte bei 35, 45, 55, 65, 70, 75, 80 Jahren, dazwischen gerade; Dauerschaden 0,3 Jahre, höchstens 3 | Halb | C. Die Spalten für steile Wände und kleine Tritte fehlen, Dauerschäden machen nur bei der Erholung älter (`Koerperregeln.Abzug`) |
| K063 | P62 | 1469 | Form: ohne Üben sinken Fels, Eis, Ausdauer, Kraft (nur Karriere) | Kommt noch | Karriere, nicht im Prototyp |
| K064 | P186 | 2041-2060 | Neuer Kletterer: Alter 18 bis 23 frei, jedes der 35 Länder, jeder Wohnort des Landes | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K065 | P186 | 2050 | Können mit 18 und 19: 14, 20 oder 30 Punkte; 20 bis 23: 20, 30, 40 oder 50 Punkte | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K066 | P186 | 2060 | Sherpa 20 oder 30 Punkte, 20 bis 23 auch 65. Sowjetunion bis 1989 und China immer: nur 20 bis 23 Jahre, 30 bis 50 Punkte | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K067 | P186 | 2057 | Im Staatskader (Sowjetunion bis 1989, China) sind Talent niedrig und normal gesperrt | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K068 | P186 | 2067 | China nimmt 1966 bis 1972 niemanden auf | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K069 | P82 | 2073 | Erst Land würfeln (Anteile je Jahrzehnt), dann Wohnort (194 Verknüpfungen); Südkorea nur Seoul oder Daegu | Kommt noch | Karriere, nicht im Prototyp |
| K070 | P82 | 2081 | Wohnort: Stadt 60 %, häufige Region 36 %, seltene 4 %; Nepal und Pakistan 10, 81, 9 %. Ohne seltene Region kommt ihr Anteil zu den häufigen | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K071 | P82 | 2093-2121 | Städte je Land (Liste) | Kommt noch | Karriere, nicht im Prototyp |
| K072 | P82 | 2123 | Hausberge bis 250 km Fahrweg: von Anfang an 90 % der Felder bekannter Routen bekannt | Kommt noch | Karriere, nicht im Prototyp |
| K073 | P89 | 1938 | Hobbykletterer am Seil schaffen höchstens Stufe 6 (nur Karriere, Kunden) | Kommt noch | Karriere, nicht im Prototyp |
| K074 | §66 | 2865 | Auf- und Abstieg getrennt planen, vorgeschlagen wird der sicherste bekannte Rückweg | Kommt noch | S4.3 |
| K075 | §20 | 3169 | Fünf getrennte Wahlen: Organisation, Stil, Seil und Partner, Tempo, Frei | Halb | B. Auf den Seiten vor der Tour wählt man nur den Stil. Seil, Tempo und Frei fehlen (`ZielSeite`) |
| K076 | P126 | 3184 | Allein ohne Seil: derselbe Zuschlag wie allein und nicht mehr; kein Partner, nichts hält einen Sturz | Offen | Nur gelesen, dabei kein Fehler gesehen |
| K077 | P71 | 3187 | Schnell gehen: wer knapp gut genug ist, macht mehr Fehler, wer viel Reserve hat, ist schneller aus der Gefahr | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, mit K270 |
| K078 | P29 | 3194-3218 | Sechs Arten mit Größe: allein 1/0, allein ohne Seil 1/0, Alpinstil 2 bis 4/bis 2, selbstständig 1 bis 6/0, unterstützt 2 bis 8/1 bis 12, Belagerung 8 bis 20/13 bis 40. Nur Plan, kein Verbot | Kommt noch | S4.2 |
| K079 | P126 | 3220 | Schalter Frei: an heißt nie am Haken hochziehen; Haken zum Sichern immer erlaubt | Kommt noch | S4.1 |
| K080 | P126 | 3230 | Schalter aus: Haken und Leiter erst erlaubt, wo die Chance frei bei 50 % oder weniger liegt | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, erlaubt bis 50 %, mit K330 |
| K081 | P126 | 3234 | Allein ohne Seil: Schalter immer an | Kommt noch | S4.1 |
| K082 | P126 | 3238 | Notfallentscheidung nur bei Schalter an, höchstens einmal je Stelle, bei nicht geschaffter Stelle oder Gefahr (Sturm, Dunkelheit, schwere Verletzung, Energie unter 20) | Kommt noch | S4.1 |
| K083 | P126 | 3242 | Noch einmal probieren: bleibt frei, kostet rund 25 Minuten und Energie | Kommt noch | S4.1 |
| K084 | P126 | 3250 | Nach dem Hochziehen ist der Schalter für den Rest der Tour aus | Kommt noch | S4.1 |
| K085 | P126 | 3252 | Hochziehen nur, wo ein Haken steckt oder man welche hat; allein ohne Seil nur an steckendem Haken mit Wert 3, danach zählt die Tour als normales Allein | Kommt noch | S4.1 |
| K086 | P126 | 3255 | Andere ziehen sich in Gefahr erst hoch, wenn alles andere über ihrer Grenze liegt | Kommt noch | S4.1 |
| K087 | P126 | 3261 | Es zählt, was passiert ist: Schalter aus und nicht hochgezogen ist trotzdem frei | Kommt noch | S4.1 |
| K088 | P171, P120 | 3263-3297 | Rollen ab vier Leuten, der Beste je Fähigkeit (60 und 40 %), Kletterchef Fels oder Eis mit Risikoeinschätzung, Seilchef Fels oder Eis mit Überleben, Materialchef und Arzt Überleben, Verbindung Führung | Kommt noch | S4.2 |
| K089 | §26 | 3298 | Jede Gruppe weiß nur, was sie wissen kann; gleiche Regeln für alle | Stimmt | Gelesen in `spiel/kern/Welt` und die Probe Karte und Wissen gibt mit der Vorlage dasselbe |
| K090 | P67 | 3307-3330 | Planen lassen oder selbst einteilen; jede Gruppe hat einen Führer, der unterwegs entscheidet | Kommt noch | S4.2 |
| K091 | P182 | 3333-3353 | Vorschlag der Figur mit groben Schritten: Uhrzeit je Stunde, Reserve knapp/normal/Spielraum, Zahl der Lager, Umkehrzeit je Stunde, eine Akklimatisierungsrunde mehr oder weniger; Punkte und Prozente nie sichtbar | Kommt noch | S4.2 |
| K092 | P182 | 3354-3398 | Gruppen ohne Chef: wer plant, Einigen (Orientierung und Risiko je 40, Überleben 20 %, Planer +7), Aufgaben, Anführer ab vier (10 je Führung, Abstand 15) | Kommt noch | S4.2 |
| K093 | P183 | 3399-3448 | Gipfel und Route zwei Gewichte, Routenwechsel nach Tabelle, Wechsel erst ab 30 % neuen Feldern | Kommt noch | S4.2 |
| K094 | P68 | 3452-3490 | Leiter irrt bei Tagen: Führung 2, 4, 6, 8, 10 sind 35, 25, 15, 8, 3 %; Reserve mutig 10, normal 30, vorsichtig 50 %, stur halb; schickt Müde los 25, 18, 10, 5, 2 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K095 | P68 | 3475-3486 | Tabelle, wie oft das Essen im hohen Lager ausgeht (6 Tage), je Führung und Mut | Kommt noch | S4.2 |
| K096 | P69 | 3507-3517 | Zelt für zwei zu zweit aufstellen: flacher Schnee oder Gletscher 1 h, steiler Schnee 2,5 h, steiles Eis oder Fels 4 h | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K097 | P69 | 3518 | Über 7.000 m oder bei Sturm dauert der Aufbau anderthalbmal so lang | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K098 | P69 | 3519 | Fixseile legen dauert 1,8-mal so lang wie die Stelle im Vorstieg | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K099 | P69, P163 | 3520 | Zum Seilelegen nur, wer nach allen Abzügen mindestens einen Punkt besser ist als die Stelle | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K100 | P10 | 3522 | Fixseil je 50 m mit Zustand gut, angeschlagen, kaputt; jede Woche kann es eine Stufe schlechter werden | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K101 | P10 | 3526-3546 | Seil je 50 m: 1963 4 kg und 4 % je Woche, 1970 3,5 kg 3 %, 1990 2,5 kg 2 %, 2010 2 kg 1,5 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K102 | P10 | 3547 | Gletscherbruch dreimal so hoch, trockene geschützte Felswand halb | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K103 | P10 | 3549 | Viel Neuschnee begräbt Fixseile (ausgraben), Lawine und Steinschlag können sie sofort abreißen | Halb | B. Lawine und Eisschlag nehmen Fixseile mit, Steinschlag nie. Begraben und Ausgraben fehlt (`UnterwegsWurf.Einschlag`) |
| K104 | P99 | 3552 | Ausbessern dauert halb so lang wie neu legen | Kommt noch | S4.2, Fixseile ausbessern gibt es, die halbe Zeit (`AusbessernMal`) nutzt noch niemand |
| K105 | P99 | 3555 | Riss: angeschlagen 1 zu 5.000 je Belastung, gut nie, kaputt sofort. Schaden je zur Hälfte sichtbar oder versteckt, einmal gewürfelt | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K106 | P99 | 3570-3583 | Risikoeinschätzung 1, 2, 3, 5, 8, 9, 10 sieht sichtbare Schäden 20, 35, 50, 67, 89, 95, 100 %; versteckte gezielt 10, 17, 25, 33, 45, 55, 67 %, dazwischen gerade | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K107 | P99 | 3584 | Bei Dunkelheit, Nebel oder Sturm beides halb | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K108 | P99 | 3591 | Seile vom Vorjahr gelten immer als verdächtig | Kommt noch | Karriere, nicht im Prototyp |
| K109 | P99 | 3595 | Reißt es, fällt man bis zum nächsten Anker; der hält 1963 zu 60 %, mit späteren Eisschrauben 95 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K110 | P99 | 3598-3608 | Anker hält: 40 unverletzt, 35 leicht, 20 schwer, 5 % tot | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K111 | P99 | 3611-3622 | Anker hält nicht: steile Wand oder Eis tödlich, harter Firn 10 % fangen sich, weicher Firn 50 %, flach nichts | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K112 | P99 | 3617 | Im Firn (jeder Sturz, auch ohne Seil) 5 % mehr je Punkt Eis über 5 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K113 | P99 | 3624-3628 | Nach dem Riss fehlt das Seil, Last des Abgestürzten ist weg | Offen | Nur gelesen |
| K114 | P98 | 3689-3703 | Lagerplatzwahl: nur Plätze, die der Leiter für flach und sicher hält; höchster guter Platz in 6 h mit halber Last für den Langsamsten; unter 60 % der möglichen Höhe bis 9 h; sonst enger Platz oder Stufe graben; letztes Lager, wenn Gipfel und zurück höchstens 16 h | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K115 | P174 | 3704-3735 | Lagerzahl als Taktik: viele 4 h, normal 6 h, wenige bis 9 h; nimmt den Plan mit den meisten Lagern, höchstens 10 % länger als der schnellste; vorsichtige 25 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K116 | P98 | 3738-3756 | Was in welchem Lager liegt: darunter Zelte für höchstens 10, 2 Tage; großes Lager 55 % des Teams, 15 Tage, 40 kg; darüber ein Viertel (2 bis 6), 3 Tage, 15 kg, 2 Flaschen; letztes Gipfelgruppe und Helfer, 3 Tage, 10 kg, 3 Flaschen je Gipfelmann und 4 für die Helfer | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K117 | P98 | 3753 | Schlafplatz wiegt 4 kg, ein Tag Essen und Brennstoff 1 kg | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K118 | P98 | 3759-3800 | Aufgaben einteilen nach Teamgröße (2 bis 3, 4 bis 7, ab 8) | Kommt noch | S4.2 |
| K119 | P309 | 3796 | Niemand geht am Berg allein; allein nur gesund, bei Tag und guter Sicht, bekannter Weg ohne Spalten oder mit Fixseilen bis zum Ende. Aus Zweierseilschaft Übriggebliebener bleibt oder geht als Dritter mit. Spieler darf mit Warnung | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K120 | P98 | 3805-3825 | Bei Wind nur unter 6.800 m tragen, bei Sturm alle im Zelt; nach fünf Lasten ein Ruhetag, über 6.800 m zwei nach jeder; gemeinsame Ruhe 1963 2/3 Tage, 1970 1/1, 1980 nur Müde | Kommt noch | S4.2 |
| K121 | P98 | 3827-3857 | Probe Dauer der Expeditionen (Everest 4 Kletterer 84 Tage, 8+4 55, 12+20 41, 19+37 40, K2 55, 7.000er 23, 6.500er 20) | Kommt noch | S4.2 |
| K122 | P78 | 3860-3913 | Basislager in Tagen, drei Teile; Weiter, bis etwas passiert | Stimmt | S4e: `kern/Leiten/ExpeditionLager.cs`, Lage ansehen, Liste und „Weiter, bis etwas passiert“, `BasislagerTests` |
| K123 | P119 | 3918 | Ein Ruhetag mit der Nacht im Zelt gibt rund 70 Energie, Verfassung +1,7 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K124 | P119 | 3937 | Flicken: ein Teil am Tag eine Stufe besser, kaputt bleibt kaputt | Stimmt | S4e: `Expedition.Flicke`, `BasislagerTests.Was_man_an_einem_Tag_tun_kann` |
| K125 | P119 | 3943-3994 | Reden, Mut machen, Aufträge im Basislager | Stimmt | S4e: `kern/Leiten/ExpeditionLager.cs`, `BasislagerTests.Was_man_an_einem_Tag_tun_kann` |
| K126 | P173 | 4003-4058 | Akklimatisierungsrunden: 900 m über Basislager 1 bis 2 Nächte und 3 Tage unten; 900 m über Runde 1, 2 Nächte, 4 Tage; rund 7.300 m 1 Nacht, 5 Tage; nie im letzten Lager | Kommt noch | S4.2 |
| K127 | P173 | 4045-4056 | Beim Gipfelgang höhenkrank ab 46 (vier Lager, drei Runden, ohne Flasche): Höhe 3 60/38/20 %, 4 21/7/fast nie, 5 fast nie, 6 nie | Kommt noch | S4.2 |
| K128 | P175 | 4063-4148 | Training, Kranke, Verschweigen, Auffallen, Reden mit Werten | Kommt noch | S4.2 |
| K129 | P176 | 4150-4180 | Vorratsplan mit Reserve 10, 30, 50 %; wer ohne Flasche geht, eine Notflasche | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K130 | P176 | 4230 | Sauerstoff: je Stunde Steigen 3 Teile, je Nacht 8, Flasche 16. Zwei Gipfelleute und zwei Helfer am Everest 21 Flaschen, knapp 18, Spielraum 25 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K131 | P176 | 4183-4268 | Gruppenführer, Aufbruch bis 13 Uhr oder 9 Uhr, Funk, Depot, Seile wöchentlich prüfen, Hochträger weigern sich, Aufgaben abgeben | Kommt noch | S4.2 |
| K132 | P176 | 4250 | Seile prüfen: nach zehn Wochen 1963 ohne Prüfen jedes dritte nicht gut, mit 3 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K133 | P236 | 4267-4295 | Wer zum Gipfel geht, Wert 0 bis 100 | Kommt noch | S4.2 |
| K134 | P237 | 4296-4375 | Wie viele zusammen zum Gipfel gehen (steil ohne Fixseil zwei, mit vier, Grat acht) | Kommt noch | S4.2 |
| K135 | P177 | 4374-4470 | Losgehen, Umkehrzeit, zweiter Versuch, freie Hand, bindet und zieht mit Punkten | Kommt noch | S4.2 |
| K136 | P178 | 4471-4610 | Wenn etwas schiefgeht: Auswege, Geld, überfällig, Rettung, nach Todesfall | Kommt noch | S4.2 |
| K137 | P178 | 4541-4556 | Wie lange jemand durchhält, je Höhe: im Zelt 7, 5, 4, 2 Tage; Biwakzeug 6, 4, 2, 1; ohne alles 5, 3, 1, 0,5; Ödem höchstens 2 Tage, mit Flasche steht es | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K138 | P178 | 4612-4663 | Auf eigene Faust zum Gipfel, Punkte | Kommt noch | S4.2 |
| K139 | P180 | 4665-4706 | Andere Expeditionen: Seile, Spur, Lager teilen | Kommt noch | S4.2 |
| K140 | P181 | 4712-4727 | Aufhören, heimgehen (allein 2 Gehtage, Überleben ab 6 bis 4), Lager abbauen | Kommt noch | S4.2 |
| K141 | P192 | 4754-4793 | Allein zurück ins leere Lager, Heimweg, Überleben findet Essen, Hunger ab 20 fehlenden Rationen tödlich | Stimmt | S4c: Dorf, Tempo, Essen finden, Hunger, Bote und ob noch jemand im Lager ist, geprüft gegen die Tabelle, `kern/Notfall/Heimweg.cs`. S4e: gestartet, wenn die Expedition weg ist, `SpielkernHeimweg.cs` |
| K142 | P171 | 4851-4870 | Beobachten, erkunden (zwei Leute höchstens drei Tage), Route ändern, höchstens 14 Tage zuschauen | Stimmt | S4e: `kern/Leiten/ExpeditionSpaehen.cs` und `SpielkernSpaehen.cs`, `SpaehenTests` |
| K143 | P120 | 4872-4892 | Arzt behandelt wie Überleben 9; merkt mit 10 % je Punkt und Tag; pflegt 5 % schneller je Punkt; 2,2 % weniger Dauerschäden je Punkt | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K144 | P163 | 4911-4937 | Hochträger vier Stufen: 14, 21, 29, 43 M; Punkte 20/30/40 (65/30/5), 20/30/40/50 (5/60/30/5), 40/50/65/80 (15/60/24/1), 50/65/80/100 (10/65/24/1); Höhe und Kraft mindestens 3, 4, 5, 6 | Stimmt | FIX-2 und S4e: `Spielkern.StelleHochtraeger`, `BasislagerTests.Hochtraeger_sind_Leute` |
| K145 | P163 | 4940-4970 | Leistung je Stufe: trägt auf 6.500 m 15, 19, 22, 25 kg, auf 7.500 m 13, 15, 18, 20; Fixseile flach, 40, 60, 75 Grad; angepasst sicher bis 7.900, 8.200, 8.450, 8.600 m | Stimmt | FIX-2 und S4e: Hochträger sind Leute mit eigenem Können, Traglast und Seile legen folgen daraus, `Expedition.LegtSeile` |
| K146 | P163 | 4958 | Hochträger gehen nie mit zum Gipfel | Stimmt | S4a, S4e: Das Gipfelteam besteht nur aus Kletterern, `Expedition.GehtEsLos` |
| K147 | P165 | 4977 | Hochträger kommen aus dem Land des Zugangs, Spitzenleute im Himalaya immer Sherpas | Stimmt | FIX-2 und S4e: `HeureHochtraeger`, die Expedition benutzt es |
| K148 | P164 | 4980-4994 | Zahl der sehr guten und Spitzenleute je Region und Jahr (Tabelle), China 1963 keine, Südamerika 1963 und 1970 keine | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K149 | §39 | 5004 | Überschreitung bleibt eine Tour, nichts wird zurückgesetzt; Vorgipfel zählt nicht als Hauptgipfel | Kommt noch | S4.5 |
| K150 | P215 | 5010-5030 | Jeder Nebengipfel ist ein eigenes Ziel: benannt ab 30 m Scharte, ohne Namen ab 100 m „Punkt 5.812“ | Offen | Nicht geprüft. Wert der Karte, nicht nachgerechnet |
| K151 | P215, P211 | 5020 | Alpen und erschlossene Gebirge gelten 1963 als bestiegen (gewürfelter Name), Himalaya und Karakorum unbestiegen, wenn nichts bekannt ist | Offen | Nicht geprüft. Wert der Karte, nicht nachgerechnet |
| K152 | §66 | 5031-5042 | Drei Arten Abstieg: andere Route, Abseilen, einfacher Weg; Vorschlag sicherster; Notabstieg geht immer | Kommt noch | S4.3 |
| K153 | P168 | 5499 | Der Kletterer kennt nur sein Wissen, die Wegsuche nie den echten Berg | Stimmt | Gelesen in `spiel/kern/Welt` und die Probe Karte und Wissen gibt mit der Vorlage dasselbe |
| K154 | P333 | 5499-5511 | Linie ziehen, Kette von Feldern, Lücken füllen und markieren, schwerste und gefährlichste Stellen, bis zu zwei Umwege, zwei oder drei Vorschläge | Kommt noch | S4.3 |
| K155 | P168 | 5519 | Orientierung entscheidet, wie viel man aus einem Foto liest | Stimmt | Gelesen in `spiel/kern/Welt` und die Probe Karte und Wissen gibt mit der Vorlage dasselbe |
| K156 | P168 | 5524-5545 | Drei Schichten: gekletterte Routen ziemlich sicher, alles andere grau; selbst geklettert oder direkt daneben bekannt; Fernglas ziemlich sicher; Bilder unsicher; erzählt eine Stufe schlechter | Stimmt | Gelesen in `spiel/kern/Welt` und die Probe Karte und Wissen gibt mit der Vorlage dasselbe |
| K157 | P168 | 5546 | Zwei Sorten Wissen getrennt: wie schwer und wie gefährlich; Lagerplätze ebenso | Stimmt | Gelesen in `spiel/kern/Welt` und die Probe Karte und Wissen gibt mit der Vorlage dasselbe |
| K158 | P168 | 5562 | Wie oft etwas kommt, lernt man nur durch Zuschauen; wer heil durchgeht, weiß es noch nicht | Stimmt | Gelesen in `spiel/kern/Welt` und die Probe Karte und Wissen gibt mit der Vorlage dasselbe |
| K159 | P168 | 5566 | Schnee kennt man nur bis zum nächsten Wetter, Seracs, Rinnen und Fels dauerhaft | Stimmt | Gelesen in `spiel/kern/Welt` und die Probe Karte und Wissen gibt mit der Vorlage dasselbe |
| K160 | P168 | 5568 | Geschaffte Route kennt nach einem halben Jahr jeder; Treffer durch Lawine oder Serac kennt danach jeder | Kommt noch | Leben zuhause, am Berg vergeht kein halbes Jahr (Frage 8 in `spiel/BERICHT_S4d.md`) |
| K161 | P335 | 5571 | Wege, Pfade und Straßen kennt jeder, nie grau. Leichtester Weg und üblicher Abstieg bekannt, sobald der Berg bestiegen ist, auch ohne Jahr. Andere Route ohne Jahr gilt als unbekannt | Stimmt | Gelesen in `spiel/kern/Welt` und die Probe Karte und Wissen gibt mit der Vorlage dasselbe |
| K162 | P168 | 5588 | Graue Felder hinnehmen: vorsichtig 5 %, normal 15 %, abenteuerlustig 30 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K163 | P221 | 5607-5616 | Auf der Route und direkt daneben: Schwierigkeit sofort bekannt; Gefahr bis 300 m alle Stellen mal Risikoeinschätzung | Stimmt | Gelesen in `spiel/kern/Welt` und die Probe Karte und Wissen gibt mit der Vorlage dasselbe |
| K164 | P221 | 5612 | Im Vorbeigehen bis 5 km je Abschnitt bei freier Sicht: Sucher zwei Drittel, mag neue Routen ein Drittel, andere nichts; Gefahr für alle ein Drittel mal Risikoeinschätzung | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K165 | P221 | 5625-5647 | Bild 10 M, ganze Bergseite unsicher; Fernglas ein Tag Basislager, ziemlich sicher, zwei Drittel der Stellen mal Risikoeinschätzung; Zuschauen: Anfang bis 2 Stufen daneben, nach 2 Tagen 1, nach 14 Tagen genau | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K166 | P221 | 5648 | Schwierigkeit einmal je Feld und Tour gewürfelt, Gefahr einmal je Stelle, Ort und Tag; bei Nacht und Sturm aus der Ferne nichts | Stimmt | Gelesen in `spiel/kern/Welt` und die Probe Karte und Wissen gibt mit der Vorlage dasselbe |
| K167 | P104, P221 | 5651 | Risikoeinschätzung erkennt mit 3 die Hälfte, 5 zwei Drittel, 8 89 %, 10 alles | Stimmt | Gelesen in `spiel/kern/Welt` und die Probe Karte und Wissen gibt mit der Vorlage dasselbe |
| K168 | P221 | 5658 | Sucher mit Fernglas im Rucksack: ihre zwei Drittel sind ziemlich sicher statt unsicher | Stimmt | Gelesen in `spiel/kern/Welt` und die Probe Karte und Wissen gibt mit der Vorlage dasselbe |
| K169 | P221 | 5664-5675 | Vom Bild, Orientierung 3, 5, 8, 10: bis 1,7, 1,5, 1,3, 1,1 daneben; Stellen erkannt 33, 44, 59, 67 %; Häufigkeit 2,5, 2, 1,5, 1 Stufen daneben | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K170 | P221 | 5679 | Mit Fernglas Schwierigkeit bis 0,5 daneben, Häufigkeit halb so weit wie beim Bild | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K171 | P221 | 5682 | Mehrere Bilder derselben Seite machen es nicht genauer | Stimmt | Gelesen in `spiel/kern/Welt` und die Probe Karte und Wissen gibt mit der Vorlage dasselbe |
| K172 | P221 | 5684 | Pessimisten schätzen schwerer und gefährlicher, Optimisten leichter, um die halbe Spanne | Stimmt | Gelesen in `spiel/kern/Welt` und die Probe Karte und Wissen gibt mit der Vorlage dasselbe |
| K173 | P224 | 5686-5706 | Ab Wert 6: Bild zeigt große Risse und gute Risse, Fernglas auch dünne, daneben alles. Ohne sichtbaren Riss Schätzung nach Steilheit, glatte Platte 2 Punkte drauf, andere Wand 1 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K174 | P223 | 5729-5759 | Bilder kaufen, nach Bildern fragen (Zuhause) | Kommt noch | Karriere, nicht im Prototyp |
| K175 | P80, P223 | 5735 | Bilder 1963 in Alpen und USA 80 %, Himalaya 40 %, sonst 20 % der Bergseiten, später mehr | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, mit K511 |
| K176 | P238 | 5762-5822 | Erzählen: wer wie viel sagt, Schätzung wird enger, Beispiele 4 bis 7 und 5 bis 8 gibt 5 bis 7, nie enger als ziemlich sicher | Kommt noch | S4.2 |
| K177 | P222 | 5828-5893 | Kurzer Weg für Kletterer weit weg: Prozent unbekannt je Linie | Stimmt | Gelesen in `spiel/kern/Welt` und die Probe Karte und Wissen gibt mit der Vorlage dasselbe |
| K178 | P179 | 5894-5925 | Jeder entscheidet auf eigener Karte mit letztem bekanntem Stand; Älteres überschreibt nie Neueres; Irrtum bleibt gleich, bis er mehr weiß | Stimmt | Gelesen in `spiel/kern/Welt` und die Probe Karte und Wissen gibt mit der Vorlage dasselbe |
| K179 | P179 | 5924 | Wo etwas abging, kommt es gefährlicher vor: Lawine 2 Stufen fünf Tage, Steinschlag 2 zwei Wochen, Serac 3 und Spalte 2 für immer; nur wer davon weiß | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K180 | P178, P179 | 5932-5943 | Vermisste finden in vier Stunden: 84, 80, 34, 4, 3 % | Stimmt | S4c: 84, 80 und 3 % nachgerechnet, bei der Richtung hängt es an der Zahl der Felder, `Notfallregeln.Findet` |
| K181 | P167, P1 | 5955-6050 | Szenen nur mit Grund; Warnung, wenn jemand die Gefahr erkennt, einen erreicht und es eine andere Möglichkeit gibt | Halb | `kern/Szenen/Szenenfolge.cs`, Szenen nur mit Grund. Erkennt jemand aus der Gruppe eine Gefahr, steht es im Text, die anderen Möglichkeiten stehen auf den Knöpfen. Andere Teams rufen (S4d). Über Funk aus dem Lager warnt noch niemand |
| K182 | P38 | 5961 | Gerechnet in Minuten, gezeigt volle Stunden | Stimmt | `Erzaehler.Uhr`, Prüfung `Namen_Orte_und_Uhrzeiten_stimmen` |
| K183 | P36 | 6022-6053 | Drei Arten zu spielen: selbst, fragen bei Gefahr, ganz überspringen, gleiche Regeln; umschalten jederzeit; Voreinstellung | Stimmt | `Szenenfolge.Spielweise`, `Voreinstellung`, Prüfungen `Frag_mich_…` und `Das_Erzaehlen_aendert_nichts_an_der_Tour` |
| K184 | P39 | 6054-6121 | Ereignisse aus der Lage, höchstens vier Sätze, nur was der Kletterer bemerkt, kein Satz kurz hintereinander zweimal | Stimmt | `Beobachter.cs`, `Erzaehler.cs`, Prüfung `Ganze_Touren_laufen_als_Text_durch` |
| K185 | P54 | 6131 | Verfassung 0 bis 100; Nerven 1 trifft 1,6-fach, 5 normal, 10 0,2-fach; Erschöpfte bis 1,75-mal | Kommt noch | S4.1 |
| K186 | P54 | 6137 | Unter 20 Verfassung klettert man einen Punkt schlechter | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K187 | P170 | 6141-6158 | Uneinigkeit im Team, wer nicht will, Teilung oder Umkehr | Kommt noch | S4.1 |
| K188 | Verirren | 6158 | Verirren aus Orientierung, Sicht, Gelände, Müdigkeit, Kenntnis; nachts 1,42-mal, schnell 1,22-mal | Stimmt | S3 und S4a: `Unterwegs.VerfehltChance`, geprüft in `Fix4Tests` und `FixTests`. Müdigkeit zählt über den Abzug bei der Orientierung |
| K189 | P192 | 6161 | Hunger in fehlenden Tagesrationen: ab 0,5 spürbar, ab 1,5 Ausdauer minus 0,5, ab 3 auch Kraft und Nerven je 0,5, ab 5 Ausdauer und Kraft 1, ab 10 zwei, ab 20 tot; Stufen leicht 0,5, mittel 3, schwer 10 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K190 | §28 | 6172 | Ausrüstung nutzt sich langsam ab, geht vor allem durch Stürze und Schläge kaputt; schlechter Zustand versagt eher | Vergessen | B. Ausrüstung nutzt sich weder im Einsatz noch durch Alter ab, `HaeltJahre` liest niemand |
| K191 | P125 | 6177 | Nach einem Fehlversuch geht mit 2 % ein Teil verloren, mit tauben Fingern 5 %; im Fels Hammer oder Handschuh, im Eis Pickel oder Handschuh, für den Rest der Tour weg | Stimmt | Gebaut mit FIX-1, S4.4b: auf ganzen Touren gesehen (`berg.teil_verloren`) |
| K192 | P118 | 6183 | Lager im Sturm werden schlechter je nach Schutz des Platzes; wer da ist, kann sichern oder abwarten | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager`, mit K534 |
| K193 | Griff | 6187 | Griff bricht aus nach Festigkeit; in brüchigem Fels schützt Können nur zum Teil | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand, mit K256 |
| K194 | P125 | 6194 | Blitz nur im Gewitter und auf Gratfeldern und Gipfeln, 0,15 % je Stunde; 20 % sterben, sonst vier Stufen gleich wahrscheinlich | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K195 | P2 | 6205 | Zustandsblatt je Route: Schnee, Spur, Seile, Lager; bleibt für alle auch Monate später | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand, mit K630 |
| K196 | P4 | 6209-6220 | Firnflanke 400 Hm: normal 3 h, knietief 6 h, mit Spur 4 h, über 7.000 m 13 h | Offen | Nicht geprüft. Verhältnisse stimmen, die 3 Stunden hängen an einer Flanke, die das Konzept nicht nennt |
| K197 | P96 | 6221-6228 | Hinauf am Fixseil bis 60 Grad wie Gehen mit Wert 2 (1,3-mal), steiler Zeit ohne Seil; Tempo 70 % Ausdauer 30 % Kraft; hinunter halb so lang; Sturz nur, wenn das Seil reißt | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K198 | P38 | 6241 | Eichen: Gesamtzeit normaler Touren darf 25 % danebenliegen | Kommt noch | S7.1, Probe über ganze Touren, braucht das Umkehren aus S4.1 |
| K199 | P96 | 6258 | Tempo-Mischung Fels 72 % Fels und 28 % Ausdauer, Eis 68 % Eis und 32 % Ausdauer, gemischt nach Anteil | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K200 | P96 | 6264 | Zeit = Grundzeit mal Können mal Seil mal Gangart mal Umstände; bis Wert 2 gegangen, ab 3 geklettert | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung`, mit K204 |
| K201 | P96 | 6268-6285 | Gehen: Mischung 62 % Ausdauer 38 % Orientierung; bergauf 150 Hm und 50 je Punkt; bergab 1,67-mal; eben 3,25 km und 0,25 je Punkt; längere Zeit ganz, kürzere halb (Tabelle 5 Zeilen) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K202 | P96 | 6287 | Gelände Wert 2 dauert 1,3-mal so lang wie ein guter Weg | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K203 | P96 | 6289 | Beispiel 1.200 m hoch, 5 km: Wert 3 gut 4,5 h, 5 gut 3,5 h, 10 gut 2 h | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K204 | P96 | 6293-6310 | Klettern je 100 m bei 1 Punkt Vorsprung, Wert 3 bis 9: ohne Seil 17, 22, 26, 32, 38, 72, 144; gleichzeitig 21, 28, 33, 40, 48, 90, 180; gesichert 42, 55, 65, 80, 95, 180, 360 Minuten | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K205 | P96 | 6313-6331 | Zeit nach Summe: +7 0,7, +5 0,8, +3 0,9, +1 1, 0 1,1, -1 1,3, -2 1,45, -4 2,2, dazwischen gerade | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K206 | P96 | 6333-6337 | Schnell gehen nach Wert der Mischung 4 bis 10: 100, 92, 85, 75, 65, 55, 45 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K207 | P96 | 6339-6358 | Höhe: 3.000 normal, 4.000 1,1/1,1, 5.000 1,3/1,3, 6.000 1,6/1,5, 7.000 2,2/1,7, 8.000 3,7/2,6, 8.500 4,9/3,3, 8.850 5,5/3,7 (ohne/mit Flasche) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K208 | P96 | 6360 | Beim Klettern und bergab zählt nur die Hälfte vom Höhenzuschlag | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K209 | P96 | 6362 | Ausrüstung: Fels und leichtes Eis 1963 1,3-mal, ab 1970 1,15, ab 1980 1,05, ab 1990 normal; im Eis ab Wert 5 die Zeile zum geraden Pickel | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K210 | P322 | 6375-6400 | Tabelle Verletzt unterwegs, Zeitfaktor Gehen und Klettern ab Wert 3 je Zustand und Stufe | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K211 | P322 | 6402 | Mehrere Faktoren mal, „geht nicht“ gilt immer | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K212 | P322 | 6404 | Nur gestützt: beide doppelt so lang, Helfer zahlt Energie wie volle Last; ab Wert 1 im Gelände geht es nicht mehr | Fehlt | B. Stützen gibt es nicht, nur der Hinweis „nur gestützt“ in `Koerper.Gehen` |
| K213 | P322 | 6407 | Abseilen geht trotzdem, außer bei Hand, Handgelenk, Schulter, benommen, kaum ansprechbar mit geht nicht | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K214 | P322 | 6410 | Sofort hinunter bei Ödem, schwerer Unterkühlung, Verletzung ab schwer; Benommene entscheiden nicht selbst | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K215 | P326 | 6420 | Verbinden: ab Überleben 2, 30 Minuten, eine Medizin, Entzündung 2 statt 10 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K216 | P326 | 6424 | Schienen: ab Überleben 3, 1 Stunde, kein Material, Bein, Knie, Handgelenk, Schulter eine Stufe leichter | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K217 | P326 | 6433 | Wärme: jeder, Zelt oder Schlafsack | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, im Zelt warm, mit K337 |
| K218 | P326 | 6435 | Höhenmedizin: jeder, eine Medizin, Hirnödem ab 1976, Lungenödem ab 1990, 12 Stunden nicht schlimmer | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K219 | P326, P178 | 6439 | Versorgt (verbunden oder geschient und warm) hält eine Spalte länger durch | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K220 | P96 | 6447-6466 | Probe an echten Zeiten (Mont Blanc 3:23, Eiger Steck 2:43, zu zweit 3:23, Messner und Habeler 8:10, 1950 14:20, Matterhorn 1:38, Everest 7:55) | Kommt noch | S7.1, Probe über ganze Touren, braucht das Umkehren aus S4.1 |
| K221 | P71 | 6473-6489 | Schnell: Energie 1,5-mal, je Punkt Ausdauer über 4 0,05 weniger (10 gleich 1,2); Fehler 1,25-mal; Gefahren nach Zeit; Lawine selbst auslösen 1,35-mal | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K222 | P71 | 6490-6496 | Vorsichtig: Zeit 1,5-mal, Energie 1,1-mal, Fehler 0,7-mal; nur wo mindestens zwei Punkte besser | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K223 | P11 | 6503 | Wetter je Zone, 186 Zonen, 71 Großwetterlagen, Monatswerte | Falsch | C. `daten/wetter.json` hat 184 Zonen und 70 Großwetterlagen statt 186 und 71 |
| K224 | P11 | 6535 | Vorhersage kann falsch sein, das Wetter selbst ändert sich nicht | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt`, mit K514 |
| K225 | P246, P11 | 6543 | Jahreszeiten im Süden gedreht | Offen | Nicht geprüft. Keine Karte im Süden |
| K226 | §18 | 6552 | Feldwerte 1 bis 10, 0 heißt nicht gebraucht; 9 nur mit Beleg, 10 auf keiner Route | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K227 | §18.3 | 6573 | Steinschlag, Wetter, Höhe, Müdigkeit, Jahr ändern den Feldwert nicht | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand, mit K273 |
| K228 | P37 | 6612 | Seilarten Tempo: ohne Seil 0,4-mal, gleichzeitig halb so lang wie gesichert | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K229 | P37 | 6625-6637 | Gleichzeitig hält: Grat mit Zacken 85 %, Haken dazwischen je 25 m nach P124, weicher Firn 40 bis 60 %, harter Firn oder Eis 10 %, glatte Wand 5 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K230 | P37 | 6638 | Unter etwa 50 % ist das Seil schlechter als keins; Kletterer schätzt den Halt selbst und kann sich irren | Kommt noch | S4.1 |
| K231 | P37 | 6643 | Wechsel der Sicherung kostet Zeit (entschieden 5 Minuten) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K232 | P124 | 6654-6664 | Haken halten 1963, 1980, 2000: gute Risse 70, 90, 95; dünne 45, 70, 80; kaum 15, 30, 40; Bohrhaken 80, 95, 99; Klemmkeile 78, 55, 21 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K233 | P124 | 6664-6671 | Gehaltener Sturz: nichts 63, 75, 80; leicht 25, 20, 16,7; schwer 10, 4,5, 3; tot 2, 0,5, 0,3 %, hängt am Seil | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K234 | P124 | 6671 | Brüchiger Fels: jedes Teil hält 0,6-mal so oft | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K235 | P124 | 6672 | Jedes ausgerissene Teil verdoppelt die Chance auf schwer verletzt oder tot | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K236 | P124 | 6674 | Reißen alle, muss der Stand halten, zwei Teile, versagt nur, wenn beide reißen, dann fällt die ganze Seilschaft | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K237 | P124 | 6681-6697 | Minuten je Teil: Haken und Eishaken 1963 5, 1980 3, ab 2000 2, Bohrhaken 40, steckt schon 0,5; dünne Risse 1,5-mal, kaum Risse und dünnes Eis 3-mal, nicht bei Bohrhaken und Steckenden | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K238 | P124 | 6699-6711 | Zeit fürs Sichern je 50 m: leicht (2 Punkte besser) 15, normal 30, schwer (gleich oder schlechter) 60 Minuten | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung`, mit K237 |
| K239 | P124 | 6712 | Geteilt durch Gefahrwert: waghalsig 1,4, vorsichtig 0,77, dazu ehrgeizig, abenteuerlustig, stur; schnell wie waghalsig, vorsichtig wie vorsichtig | Kommt noch | S4.1 |
| K240 | P124, P96 | 6717 | 30 Minuten je Seillänge stecken schon in der Kletterzeit, Mehr oder Weniger kommt dazu | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K241 | P124 | 6722 | Beim Sturz zählt nur, was bis dahin unter ihm steckt | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung`, mit K242 |
| K242 | P124 | 6728-6736 | Vorsteiger stirbt bei Sturz in festem Fels: gute Risse 5, 0,7, 0,3; dünne 17, 2,4, 0,8; kaum 63, 32, 15 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K243 | P124 | 6720 | Bohrhaken setzt er nur, wo sonst nichts hineingeht und er weiter will | Kommt noch | S4.1 |
| K244 | P125 | 6742 | Abseilen: Seillänge zu zweit 20 Minuten, ein Haken, außer es steckt ein Stand | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K245 | P125 | 6745 | Seil klemmt mit 2 % je Seillänge, im Sturm oder brüchigem Fels 5 %; noch einmal hinauf oder abschneiden und nur halbes Seil | Stimmt | Zahlen nachgerechnet. S4.4b: hinauf oder abschneiden entscheiden sie nach der Gefahr, das halbe Seil verdoppelt die Zeit, `BergtourEreignisse.SeilKlemmt` |
| K246 | P125 | 6747 | Tödlicher Fehler 1 zu 50.000 je Seillänge, wenig Energie fünfmal, Dunkel und Sturm je doppelt | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K247 | P44 | 6754, 6775-6788 | Chance beim ersten Versuch: +3 immer, +2 99,5, +1 97, 0 85, -1 50, -2 15, -3 3, -4 0,5 %, dazwischen über das Verhältnis Klappen zu Nichtklappen | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K248 | P44 | 6775-6788 | Mit fünf Versuchen: 0 fast immer, -1 97, -2 56, -3 14, -4 3 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K249 | P44 | 6775-6788 | Sturz je Versuch: +3 nie, +2 0,015, +1 0,05, 0 0,2, -1 1,2, -2 4, -3 8, -4 12 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K250 | P105 | 6766 | Eine Stelle ist rund 100 m Weg, das schwerste Feld zählt, Zeit nach Metern; kleine Wand eine einzige Stelle | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K251 | P44 | 6793 | Fehlversuch ohne Sturz kostet rund 25 Minuten und etwas Energie | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K252 | P71 | 6803-6821 | Ohne Seil wird ein Fehlversuch zum Absturz: bis 3 1 %, 4 2, 5 5, 6 20, 7 60, 8 90, 9 und 10 95 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K253 | P71 | 6824 | Absturz tödlich; nur auf den ersten 5 m verletzt, bis 10 m schwer | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K254 | P71 | 6826 | Wer nach allen Abzügen drei Punkte besser ist, macht keinen eigenen Fehler | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung`, mit K247 |
| K255 | P71 | 6831-6838 | Nerven ohne Seil: 10 null, je Punkt ein Viertel, unter 6 ein halber (8 0,5, 6 1, 4 2); bei +1 zwei Drittel, +2 ein Drittel, ab +3 nichts; Einüben zählt mit | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K256 | P71 | 6839 | Griff bricht: vorsichtig hält sich 98, normal 90, schnell 75 %; ohne Seil wirft leichter Stein in der Hälfte, schwerer immer aus der Wand | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K257 | P71 | 6845-6875 | Einüben ab Grad 7: nie 0, Flash 0,25, einmal 0,5, 1 Woche 0,75, 1 Monat 1, 3 Monate 1,5, 1 Jahr 2, 3 Jahre 2,5; dazwischen gerade; bis Grad 6 höchstens 0,5 | Fehlt | C. Die Tabelle fürs Einüben gibt es nicht, `Geher.Eingeuebt` setzt nur ein Test |
| K258 | P71 | 6878-6892 | Probe Freerider ohne Seil, Tote je Fels und Nerven (Tabelle 5 mal 7) | Offen | Nicht geprüft. Ganze Wände ohne Seil nicht nachgerechnet |
| K259 | P71 | 6896-6906 | Probe acht gleich schwere Stellen ohne Seil, Tote mit Nerven 8 und 5 (Tabelle 4 mal 4) | Offen | Nicht geprüft. Ganze Wände ohne Seil nicht nachgerechnet |
| K260 | P71, Griff | 6908-6922 | Griff bricht je 100 m: fest 0,02, normal 0,1, brüchig 0,5, sehr brüchig 2 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K261 | Können | 6925-6945 | Welches Können: Fels 90/10 mit Kraft, Überhang, Riss und Dach 75/25, Eis und Firn 85/15; Mixed schwächere Seite zwei Drittel, stärkere ein Drittel | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K262 | P97 | 6946-6973 | Mixed: Anteil zählt nur für die Zeit; Fels 5 70 % und Eis 6 30 % gesichert rund 1 h 10. Chancen 85, rund 60, 99,5, rund 98 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K263 | P97 | 6959 | Wetter und Jahreszeit verschieben den Anteil Fels zu Eis | Fehlt | C. Der Anteil Eis ist eine feste Zahl der Karte (`Gelaende.AnteilEis`) |
| K264 | Zuschläge | 6981 | Energie 30, 20, 10, 0: -0,5, -1, -2, -2,5, dazwischen gleichmäßig | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K265 | Zuschläge | 6983 | Sturm oder Gewitter -1,5 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand, mit K273 |
| K266 | Zuschläge | 6989 | Dunkel -1, auf bekannter Route oder Firn -0,5 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K267 | Zuschläge | 6993 | Schwerer Rucksack -0,5 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K268 | Zuschläge | 6995 | Route schon geklettert +0,5, eingeübt bis +2,5 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K269 | Zuschläge | 7000 | Anderes wichtiges Teil der Ausrüstung fehlt -2,25 | Halb | C. Die 2,25 Punkte gelten nur für den Pickel (`Stellenrechnung.ImEis`) |
| K270 | Zuschläge | 7001 | Schnell gehen: Fehler 1,25-mal | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K271 | Zuschläge | 7006 | Fels nass bis -1,4 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K272 | Zuschläge | 7010 | Vereister Fels wird Fels mit Eis, mit Steigeisen und Pickel -1, ohne -3 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K273 | Zuschläge | 7013 | Brüchiger Fels -0,5, dazu Griffe | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K274 | Zuschläge | 7015 | Klamme Finger bei großer Kälte -0,5 am Fels | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K275 | Zuschläge | 7024 | Eis sehr kalt -0,5 bis -1; weich über null -1 und Schrauben halten schlecht; dünn -1,5; Blankeis -1; Neuschnee auf Eis -0,5; Stufen oder guter Trittfirn +1 | Halb | B. Weiches Eis kostet einen Punkt, Schrauben halten warm aber gleich gut (0,95). Blankeis statt Firn fehlt (`Sicherung.TeilHier`, `Stellenrechnung.ImEis`) |
| K276 | Zuschläge | 7037 | Keine Steigeisen -4 ab etwa 35 Grad; stumpfe -0,5 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K277 | Zuschläge | 7042 | Gerader Pickel wie 1963: -1 an Wert 5, -2 an 6, -3 ab 7, dazu dreimal so lang | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K278 | Zuschläge | 7050-7058 | Schnee: harter Firn 0, +0,5 wenn die Tritte halten; weich -0,5; Bruchharsch -0,5; tiefer Neuschnee keine Punkte | Halb | C. Harter Firn mit guten Tritten gibt nie einen halben Punkt mehr (`Stellenrechnung.ImEis`) |
| K279 | Höhe | 7062-7078 | Höhenabzug nach Fähigkeit 1, 3, 5, 7, 8, 10 auf 7.000, 8.000, 8.800 m (Tabelle), bis 6.000 null, dazwischen gleichmäßig | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K280 | Höhe | 7067-7078 | Mehrverbrauch nach Höhe: 1 ein Viertel höher, 5 Standard, 8 ein Fünftel geringer, 10 knapp ein Drittel geringer | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K281 | Höhe | 7079 | Mit Flasche halbiert sich der Abzug | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K282 | Höhe | 7080 | Nicht angepasst: je fehlende 1.000 m ein weiterer Punkt; angepasst höchstens bis 7.000 m | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K283 | Höhe | 7086-7096 | Energie in der Höhe ohne/mit Flasche: 6.000 1,3/1,3, 7.000 1,7/1,2, 8.000 2,3/1,4, 8.850 2,9/1,5; Verlust je Stunde 0, fast 0, 0,4, 1,1, im Sitzen ein Fünftel weniger | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K284 | Höhe | 7098-7122 | Probe Everest: 5 bis 10 ohne Flasche Gipfel 1, 15, 59, 93, fast 100, 100; heil 0, 2, 22, 74, 93, 100; mit Flasche fast 100 % | Kommt noch | S7.1, Probe über ganze Touren, braucht das Umkehren aus S4.1 |
| K285 | Höhe | 7134 | Über etwa 6.400 m zählen vom Bodenverbrauch rund 70 % (4 wird 2,9, 9 wird 6,5) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K286 | Höhe | 7143-7152 | Probe nach Boden am Gipfeltag (Tabelle 6 Zeilen) | Kommt noch | S7.1, Probe über ganze Touren, braucht das Umkehren aus S4.1 |
| K287 | Höhe | 7156-7172 | Nacht im Zelt ohne/mit Flasche: bis 6.000 40/40, 7.300 12/22, 7.900 4/17, 8.400 0/10 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K288 | Fähigkeiten | 7187-7193 | Eis hält Rutsch im Firn; Kraft: je Punkt mehr hält den Partner in 5 von 100 Stürzen öfter, wenn die Haken ausreißen | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K289 | Nerven | 7198 | Verfassung unter 40 ein Viertel länger, unter 20 ein Punkt schlechter, unter 10 nur noch runter | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K290 | Orientierung | 7207-7216 | Leichteste Linie verfehlt: mit 5 auf unbekanntem Gelände 5 % der Stellen, je Punkt weniger ein Drittel öfter, Stelle 1 schwerer und Zeit; bei Nacht, Nebel, Sturm auch auf bekannten Routen | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K291 | Risiko | 7219 | Risikoeinschätzung je Punkt rund ein Achtel seltener oder öfter getroffen | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand, mit K380 |
| K292 | Tempo | 7230-7241 | Mischung: Weg und Geröll 62/38 Ausdauer/Orientierung, Schnee und Gletscher 58/22/20 Ausdauer/Eis/Orientierung, Fels 72/28, Eis 68/32 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K293 | Überleben | 7251 | Schneehöhle dauert mit Überleben 2, 5, 8 rund 5, 3, 2 Stunden; klappt 60, 85, ab 8 immer (entschieden 24.12.) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K294 | Überleben | 7265 | Notbehelf für Kaputtes kostet nur 1 Punkt statt 2,25 | Fehlt | C. Kein Notbehelf im Kern |
| K295 | Überleben | 7259 | Brennstoff und Essen reichen mit Überleben länger | Fehlt | C. Überleben ändert den Verbrauch an Essen und Gas nicht. Das Konzept nennt keine Zahl |
| K296 | Überleben | 7280 | Sturm im Lager: Überleben bis zu ein Viertel weniger Schaden, freischaufeln und abspannen | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K297 | Nacht | 7286-7300 | Energie der Nacht: im Seil 10, ohne Schutz 25, Windmauer 30, Schneehöhle 40, Zelt 40, Hütte 60, zuhause 80 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K298 | Fähigkeiten | 7302-7324 | Probe: zwei Kletterer mit 6, 50 Stunden, eine Fähigkeit auf 3 oder 9 (Tabelle) | Kommt noch | S7.1, Probe über ganze Touren, braucht das Umkehren aus S4.1 |
| K299 | Ausdauer | 7338-7352 | Energie je Stunde und Zeit: Weg oder fester Firn 4/1, Schutt 5/1,3, Bruchharsch 6/1,5, Blankeis ohne Sicherung 6/1,5, Klettern 6, gesichert 4,5 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K300 | P58 | 7353-7357 | Fünf Schneestufen: unter 10 cm keiner, 10 bis 30 knöchel, 30 bis 70 knie, 70 bis 110 hüft, darüber brust | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K301 | P58 | 7358-7370 | Schneetabelle Spuren und fertige Spur: Energie 5, 9, 10, 11 und 4, 4,5, 5, 5,5; Zeit 1,15, 2, 3,5, 6 und fast normal, 1,3, 1,5, 1,8 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K302 | P58 | 7378-7391 | Platz in der Reihe, Energie erster bis vierter je Schneetiefe (Tabelle 4 mal 4) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K303 | P58 | 7392 | Alle so langsam wie der Erste; abwechseln: knietief zu zweit 7,5, zu viert 6; hüfttief 8,5, knapp 7 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K304 | P58 | 7399-7411 | Spur bleibt liegen für alle: neuer Schnee unter 10 cm wie vorher, 10 bis 30 knöcheltief, über 30 weg | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K305 | P58 | 7412-7427 | Wind verweht je Tag: windstill 0, leicht 1, kräftig 5, Sturm 15 cm, Schneefall der ganze Neuschnee; nach 6 Wochen immer weg | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K306 | P58 | 7427 | Bei 10 bis 30 cm entscheidet die Orientierung, ob man die Spur trifft | Stimmt | Gelesen in `spiel/kern/Welt` und die Probe Karte und Wissen gibt mit der Vorlage dasselbe |
| K307 | Ausdauer | 7430 | Fehlversuch kostet 3 Energie | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K308 | Ausdauer | 7433-7449 | Energie je Stunde Klettern: Ausdauer 1 10, 2 8,8, 4 6,7, 6 5,4, 8 4,5, 10 3,8 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K309 | Erholung | 7454-7470 | Pause: erste Stunde 8, zweite und dritte je 4, danach 2; in der Höhe im selben Verhältnis weniger; ab 7.000 m kaum | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K310 | P44 | 7476-7491 | Probe Wand mit acht Stellen am Seil (+2 bis -2): 100, 100, 99, 36, 0 % oben | Kommt noch | S7.1, Probe über ganze Touren, braucht das Umkehren aus S4.1 |
| K311 | P44 | 7493-7510 | Probe Mittellegigrat mit Können 4, 5, 6, 8: 54, 96, 100, 100 %, 19, 14, 10, 8 h | Kommt noch | S7.1, Probe über ganze Touren, braucht das Umkehren aus S4.1 |
| K312 | P45 | 7514-7527 | Seilschaft: gesichert der Bessere vor, der Nachsteiger hat 1 Punkt mehr; gleichzeitig zählt der Schwächere; ohne Seil jeder für sich | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K313 | P45 | 7528 | Ziehen gibt dem Zweiten noch 1 Punkt, kostet 4 und 2 Energie und beide 20 Minuten | Stimmt | Zahlen nachgerechnet. S4.4b: gezogen wird, wenn es im Mittel schneller geht, `Vorausschau` |
| K314 | P45 | 7530 | Sturz des Zweiten am Seil von oben fast immer harmlos | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K315 | P45 | 7531 | Quergang: kein Bonus für den Zweiten, nicht ziehen, pendelt bei Sturz | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K316 | P45 | 7532 | Abklettern ab Wert 3 mit einem halben Punkt Abzug, 1,2-mal so lang, bis Wert 2 Gehen bergab; der Schwächere zuerst mit Seil von oben | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K317 | P45 | 7541 | Tempo und Umkehr hängen am Langsameren | Kommt noch | S4.1 |
| K318 | P45 | 7544-7603 | Proben Ziehen und Partner (Tabellen) | Kommt noch | S7.1, Probe über ganze Touren, braucht das Umkehren aus S4.1 |
| K319 | Wetter | 7644 | Wetter kommen sehen: Risikoeinschätzung ab 8 4 h vorher, 5 zwei, bis 3 eine Stunde | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K320 | A1 | 7655-7710 | 20 Vergleichsrouten mit Sollwerten Fels und Eis (Eiger-Nordwand 5 und 6, Mittellegi 4 und 2) | Falsch | C. In der Karte hat die Eiger-Nordwand Eis 5 statt 6 und der Mittellegigrat Eis 3 statt 2. Nur diese beiden Routen verglichen |
| K321 | P96 | 7716-7753 | Probe Zeiten heute: Eiger-Nordwand 21,5 h, Mittellegigrat 4,5 h; an Wert 3 die Hälfte gesichert, darüber alles | Kommt noch | S7.1, Probe über ganze Touren, braucht das Umkehren aus S4.1 |
| K322 | P44 | 7760-7772 | Probe Wer kommt hoch: Eiger-Nordwand 100, 93, 57 % | Kommt noch | S7.1, Probe über ganze Touren, braucht das Umkehren aus S4.1 |
| K323 | Haken | 7776 | Mit Haken zählt 55 % Fels, 30 % Risikoeinschätzung, 15 % Ausdauer | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K324 | Haken | 7781-7794 | Mit Haken Wert und Stunden je 100 m 1963: stecken 3 und 2, gute Risse 4 und 6, dünne 6 und 10, kaum 8 und 15, nur Bohrhaken 4 und 37 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K325 | Haken | 7795 | Braucht Seil, Trittleitern, Hammer, Haken | Offen | Nur gelesen, dabei kein Fehler gesehen |
| K326 | Haken | 7797 | Energie halb so viel je Stunde wie beim freien Klettern | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K327 | Haken, P139 | 7799 | Satz von 60 Haken mit Felssicherung rund 10 kg; je 100 m gehen 1963 fünf verloren, später weniger | Stimmt | Zahlen in `daten/ausruestung.json` gegen die Tabelle im Konzept verglichen, 23 Modelle |
| K328 | Haken | 7803 | Große Wände: Hälfte der Zeit dazu für Säcke; neue Linie doppelt so lang | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K329 | Haken, P70 | 7815-7830 | Dauer mit Haken ab 1963 1, 1970 15 % kürzer, 1980 35 %, 2000 40 %; steckende bleiben bei 2 h; Nose 6,5, 5,5/4,5, 4,5/4, 4/3,5 Tage | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K330 | P126, P170 | 7811 | Schalter aus: Haken ab Chance frei 50 % oder weniger; waghalsige probieren oft trotzdem | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K331 | Goûter | 7845 | Goûter höchstens 0,2 Tote je 1.000 Durchgänge | Kommt noch | S7.1, Probe über ganze Touren, braucht das Umkehren aus S4.1 |
| K332 | §3.4 | 7936 | Kein Limit für Wachzeit; ohne Essen darf man rasten, es hilft weniger | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K333 | P60 | 7966-7984 | Auszehrung je Woche mit Höhe 5: 2, 5, 10, 20, 35, 70 je Höhenstufe, mal Faktor 2, 1,75, 1,5, 1,25, 1, 0,8, 0,6, 0,4, 0,25, 0,1; gezählt nach Schlafhöhe | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K334 | P60 | 7986 | Mit Flasche die Hälfte; Basislager 10 je Woche zurück, unter 4.500 m 25; Obergrenze nie unter 30 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K335 | P61 | 7994-8013 | Festsitzen je Tag mit Höhe 5, 8, 9, 10: 5/2/1/0,5, 19/8/5/2, 38/15/10/4, 60/24/15/6; Schneehöhle ohne Schlafsack doppelt, Flasche halb; nicht für die einzelne Durchgangsnacht | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K336 | P61 | 8018-8030 | Probe Sturm auf 8.000 m und 8.300 m (Tabelle 4 mal 4) | Kommt noch | S7.1, Probe über ganze Touren, braucht das Umkehren aus S4.1 |
| K337 | P63 | 8042-8055 | Frostpunkte je Stunde Bewegung/Stehen/Zelt: bis -10 0/0/0, -20 0/3/0, -30 0,5/6/0, -45 1,5/9/0, kälter 5/15/0,5 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K338 | P63 | 8056-8077 | Faktoren: über 7.500 m ohne Flasche 1,5, Energie unter 30 1,5, nass 2, Handschuh weg 4 (nur diese Hand), kälteresistent 0,88/1,12, Kunststoffschuhe ab 1980 0,7, Zufall 0,7 bis 1,3 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K339 | P63 | 8079-8090 | Ab 20 taub, 40 leicht (2 Wochen), 70 tief (6 Wochen), 100 schwer (4 Monate) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K340 | P63 | 8091 | Hände sammeln halb; Biwaksack zählt nächste wärmere Zeile; Wärme nimmt 5 je Stunde, ab 40 bleibt der Schaden | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K341 | P63 | 8096 | Gegenseitig wärmen senkt 5 je Stunde | Stimmt | Zahlen nachgerechnet. S4.4b: geschieht im Biwak von selbst, `BergtourEreignisse.WaermenFuesse` |
| K342 | P63 | 8101-8112 | Probe Erfrierungen (5 Zeilen) | Kommt noch | S7.1, Probe über ganze Touren, braucht das Umkehren aus S4.1 |
| K343 | P63 | 8138-8153 | Unterkühlung je Stunde: Tabelle 5 mal 4 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K344 | P63 | 8154 | Ab 34 leicht, 60 mittel, 82 schwer; drei Stunden bei 100 tot | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K345 | P63 | 8156 | Energie unter 30 1,2-mal, durchnässt 2-mal, kälteresistent 0,88, empfindlich 1,12; im warmen Lager 1,4 je Stunde zurück | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K346 | P64 | 8164-8185 | Anpassung: Beginn 2.500 m, Lücke je Woche 60, 66, 71, 80, 85 % bei Höhe 1, 3, 5, 8, 10; Ankunft Basislager 4.250 bis 4.840 m, eine Woche später 4.880 bis 5.230 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K347 | P64 | 8187 | Grenze der Anpassung 6.600 mit 1, 6.800 mit 3, ab 5 7.000 m | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K348 | P64 | 8189 | Nur hochgehen und unten schlafen bringt knapp die Hälfte; täglich 1 minus (1 minus Wochenanteil) hoch ein Siebtel; Glück 0,75 bis 1,35, am häufigsten 1 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K349 | P64 | 8194 | Verlust unter 3.000 m je Woche ein Drittel des Gewonnenen | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K350 | P64 | 8202-8212 | Verträgt 850, 1.150, 1.450, 1.900, 2.200 m mehr bei Höhe 1, 3, 5, 8, 10 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K351 | P64 | 8213 | Krankheit je Tag 45 mal (Schlafhöhe minus Anpassung mal Glück minus Stück) durch 1.000; Erholung höchstens 40 je Tag | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K352 | P64 | 8218-8226 | Ab 24 Höhe und Ausdauer 0,5; ab 46 Höhe 1,5, Ausdauer 1, Nerven 0,5; ab 72 Höhe 2,5, Ausdauer 2, Nerven 1 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K353 | P64 | 8227 | Glück bis Höhe 5 0,75 bis 1,35, mit 8 0,9 bis 1,15, mit 10 immer 1 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K354 | P64 | 8230 | Ödem ab 72 15 % je Tag, bei 100 30 %; Lunge und Hirn je Hälfte; erster Tag schwer, danach sehr schwer; oben 50 % Tod je Tag; 1.000 m tiefer gerettet; Flasche hält auf | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K355 | P64 | 8234 | Kleiner Rest: über 4.500 m und zwei Dinge gleichzeitig schief 0,2 % je Tag | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K356 | P64 | 8241 | Mit Flasche zählt die Lücke über 6.000 m halb; es zählt der gelernte Wert | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K357 | P64 | 8245-8258 | Wie oft krank (Tabelle 6 mal 6) | Kommt noch | S7.1, Probe über ganze Touren, braucht das Umkehren aus S4.1 |
| K358 | P64 | 8264-8286 | Wie oft Ödem, Sprint (Tabellen) | Kommt noch | S7.1, Probe über ganze Touren, braucht das Umkehren aus S4.1 |
| K359 | P68, §9.4 | 8291 | Rückweg: Irrtum wie beim Leiter, aber nach Überleben; Sture halbe Reserve | Kommt noch | S4.1 |
| K360 | P54 | 8318-8422 | Verfassung: Verlust = Grundwert mal Nähe mal Charakter mal Nerven mal Erschöpfung mal Leiter, alle Tabellen | Kommt noch | S4.1 |
| K361 | P54 | 8424-8470 | Leiter 10 % je Punkt über 5, höchstens 45; Trauer höchstens 80, sinkt 10 im Monat usw. | Kommt noch | S4.1 |
| K362 | P129 | 8476-8546 | Schreck 15 Minuten, Schock, Panik mit Dauer, Auslösern und Chancen | Kommt noch | S4.1 |
| K363 | P7 | 8548 | Keine Zielwerte für Gipfel und Todesfälle im Code | Stimmt | Alle Texte und der ganze Kern durchsucht, 932 Texte in zwei Sprachen, nichts gefunden |
| K364 | §13 | 8590-8600 | Nur was da ist, kann passieren; Gefahren auch ohne Zuschauer; wer zusammen dort ist, erlebt dasselbe; jede Stunde zählt, auch beim Tragen und Bauen | Halb | B. Gefahren gibt es nur, wo Leute sind. Ein leeres Lager trifft nie eine Lawine, `Lagerbuch.Zerstoere` ruft im Spiel niemand auf |
| K365 | §13.2 | 8612 | Im Modus mit Laden bleibt ein entstandenes Ereignis nach dem Laden bestehen | Stimmt | Prüfung `Gespeichert_und_geladen_erzaehlt_es_genauso_weiter` |
| K366 | P101 | 8634 | Neuschnee der letzten Tage, bei Wind auf der Leeseite 1,6-mal, Luv 0,6-mal; halbiert sich in rund anderthalb Tagen, bei Kälte langsamer | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K367 | P101 | 8641-8651 | Stufen unter 10, 10 bis 30, 30 bis 60, über 60 cm; je Querung 1 zu 20.000, 5.000, 1.000, 200; von selbst je Tag und Hang 1 zu 100.000, 10.000, 1.000, 100 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K368 | P101 | 8653-8663 | Steilheit selbst ausgelöst: unter 30 nie, 30 bis 35 ein Viertel, 35 bis 40 1, 40 bis 50 doppelt, steiler halb | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K369 | P101 | 8660 | Einzeln queren dauert länger und trifft höchstens einen | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K370 | P101 | 8662 | Abgegangener Hang ist leer und ruhig bis neuer Schnee | Halb | B. Nach einem Abgang löst man selbst kaum noch etwas aus, von selbst kommt dort aber genauso viel (`Gefahrenlage.LawinenJeTag`) |
| K371 | P101 | 8670 | Die Stufe zeigt das Spiel nie, nur Anzeichen | Stimmt | Alle Texte und der ganze Kern durchsucht, 932 Texte in zwei Sprachen, nichts gefunden |
| K372 | P101 | 8674 | Geht es über eine Felswand, sterben 9 von 10 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K373 | P101 | 8676 | Triebschnee: an jedem Windtag wandert die Hälfte des lockeren Schnees nach Lee | Offen | Nur gelesen, dabei kein Fehler gesehen |
| K374 | P102 | 8697-8706 | Serac bricht: 3 ha alle 2 Monate, 10 ha 3 Wochen, 100 ha 2 Tage; unter 3 ha keiner; ab 48 Grad | Offen | Nicht geprüft. Wert der Karte, nicht nachgerechnet |
| K375 | P102 | 8707-8720 | 55 % voll getroffen, davon 98 % tot; am Rand 20, 50, 85 % nach Steilheit unter 30, 30 bis 40, darüber; gesamt 63, 76, 92 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K376 | P102 | 8719 | Fixseile in der Bahn sind weg | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren. In 15 von 16 Treffern war das Seil weg, der eine Rest ist nicht geklärt |
| K377 | P103 | 8727-8737 | Steinschlag je Stunde bei halbem Hektar: 0,5, 0,12, 0,025, 0,005 % nach Festigkeit, mehr Fels entsprechend | Offen | Nicht geprüft. Wert der Karte, nicht nachgerechnet |
| K378 | P103 | 8738 | Gefroren ein Fünftel, Nachmittag doppelt; 40 % sterben, sonst zwei Drittel leicht, ein Drittel schwer; schwerer Treffer wirft ohne Seil immer | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K379 | P111 | 8749-8760 | Spaltenstufen unter 1, 1 bis 3, 3 bis 8, über 8 % | Offen | Nicht geprüft. Wert der Karte, nicht nachgerechnet |
| K380 | P112 | 8780-8794 | Einbruch je 100 m für den Ersten nach Stufe und Risikoeinschätzung (Tabelle 3 mal 5) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K381 | P112 | 8798-8808 | Morgens gefroren ein Drittel, weich doppelt, in Spur die Hälfte, Ski ein Drittel, Nacht oder Nebel nur halb erkannt | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K382 | P104 | 8820-8828 | Sehen nur bei freier Sicht im Gelände, dann Risikoeinschätzung 20, 35, 50, 67, 89, 95, 100 % | Falsch | C. Risikoeinschätzung 1 und 2 erkennt 16,7 und 33,3 statt 20 und 35 % (`daten/wissen_lernen.json`) |
| K383 | P104 | 8831-8840 | Bis 300 m voll, weiter mit Fernglas bis 5 km zwei Drittel, ohne ein Drittel; Nacht, Nebel, Sturm nah die Hälfte, weiter nichts | Stimmt | Gelesen in `spiel/kern/Welt` und die Probe Karte und Wissen gibt mit der Vorlage dasselbe |
| K384 | P104 | 8843 | In der Gruppe zählt der Beste, der gerade hinschauen kann; gewürfelt einmal je Stelle, Ort und Tag | Kommt noch | S4.1 |
| K385 | P104 | 8846 | Seracs und Rinnen dauerhaft gemerkt, Schneegefahr nur bis Schnee oder Wind | Stimmt | Gelesen in `spiel/kern/Welt` und die Probe Karte und Wissen gibt mit der Vorlage dasselbe |
| K386 | P102 | 8874-8882 | Probe Flaschenhals (K2, nicht im Prototyp) | Kommt noch | Karriere, nicht im Prototyp |
| K387 | P101 | 8921-8934 | Probe Steinschlag tot je Besteigung: Eiger-Nordwand 2,4 bis 4,2 %, Mittellegigrat 0,01 % | Kommt noch | S7.1, Probe über ganze Touren, braucht das Umkehren aus S4.1 |
| K388 | P8, P72 | 8955 | Schneelawine: 50 % obenauf, 27 teilweise, 13 flach, 10 tief; Mitreißen verletzt 30 % leicht, 10 % schwer, tötet 5 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K389 | P72 | 8958-8973 | Verschüttet lebt noch nach 10, 15, 20, 30, 60, 120, 180 Minuten: 91, 70, 50, 31, 20, 7, 6 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K390 | P72 | 8979-8990 | Ausgraben flach und tief: 1963 zwei 40/120, einer 60/180; ab 1980 15/35, 20/50; ab 2000 10/20, 13/30 Minuten | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K391 | P72 | 8990 | Teilweise Verschütteter kommt allein frei, flach zu 10 %, tief nie; drei graben wie zwei; Suchgeräte nur, wenn beide eins haben | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K392 | P72, P113 | 9008-9019 | Spaltensturz Tiefe 5, 8, 15, 30 m: tot 1, 2, 6, 25; schwer 3, 5, 12, 35; leicht 18, 30, 42, 32; heil 78, 63, 40, 8 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K393 | P113 | 9021 | Ohne Seil 8 m 50 %, 15 m 35 %, 30 m 15 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K394 | P113 | 9022 | Am Seil hält die Gruppe nach 3 bis 5 m: zu zweit 70, zu dritt 90, ab vier 98 %; hält der einzelne Partner nicht, liegt er in der Hälfte mit drin | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K395 | P113 | 9026-9050 | Weg heraus: zwei ziehen rund 1 h fast immer; einer 60/40 Überleben/Kraft, 3 h, Wert 5; selbst am Seil 60/40, Wert 4, nicht mit schwerer Verletzung; Ausgang suchen je Punkt Überleben 5 %, höchstens 45, leicht verletzt 0,7, schwer 0,1; hinausklettern zwei Drittel Eis, ein Drittel Kraft | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K396 | P113 | 9053-9062 | Spaltenwand: eng 35 % Wert 4, steil 45 % Wert 6, überhängend 20 % Wert 8; dunkel ab 15 m halber, ab 30 m ganzer Punkt; Rückfall; je Versuch halber Punkt, nach vier Schluss; gerader Pickel | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren`, mit K397 |
| K397 | P113 | 9069-9082 | Probe allein aus der Spalte (Tabelle 4 mal 3); mit 5 sterben allein rund 60 %, zu zweit 15, zu dritt 2, zu viert 1 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K398 | P114 | 9088 | Gratfelder 10 bis 20 m breit; Breite verrät nie die Wechte | Offen | Nicht geprüft. Wert der Karte, nicht nachgerechnet |
| K399 | P114 | 9105-9116 | Wechte bricht je 100 m für den Ersten: klein 1 zu 5.000, mittel 1.500, groß 500; erkannt oder frische Spur ein Zehntel | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K400 | P114 | 9118-9134 | Zustand: fest ein Drittel und 1 zu 10.000; frisch doppelt, 1 zu 200; weich doppelt, 1 zu 100; durchgeweicht fünfmal, 1 zu 10 je Tag; mittlere von selbst ein Drittel, kleine nie | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K401 | P114 | 9134 | Abgebrochen ist sie weg bis zum nächsten Sturm; Nacht und Nebel halb erkannt; nach Sturm und Neuschnee ist die Spur weg | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K402 | P114 | 9137 | Bruch ohne Seil Absturz, mit Seil hält der Partner 60 %, große reißt in einem Drittel beide mit | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K403 | P114 | 9143 | Nicht erkannt: „keine Wechte gesehen“ auf jedem Schneegrat, Planer weicht nur erkannten aus | Kommt noch | S6.3 |
| K404 | P114 | 9154 | Von selbst brechend trifft sie Felder darunter; Tabelle Rand beim Eisschlag, mittlere halb so viele Tote | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K405 | P114 | 9160-9171 | Probe 1,5 km Wechten (Tabelle 3 mal 3), frische Spur 1 zu 2.100 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K406 | P9 | 9177 | Flasche 16 Teile, beim Gehen 3 je Stunde, im Schlaf 1; Anzeige voll, drei Viertel, halb, ein Viertel, leer | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K407 | P10 | 9188 | Jedes Teil hat Bauart und Zustand gut, angeschlagen, kaputt | Offen | Nur gelesen, dabei kein Fehler gesehen |
| K408 | P139 | 9201-9300 | Markt: 13 Teile, 23 Modelle mit Jahren, Preis, Gewicht, Wirkung (Tabelle) | Stimmt | Zahlen in `daten/ausruestung.json` gegen die Tabelle im Konzept verglichen, 23 Modelle |
| K409 | P139 | 9213-9221 | Seil: Nylon 1963 bis 1984, dehnbar 1980 bis 2004, modern ab 2000 mit Sturztabelle und Gewicht 3,5, 3,5, 3 kg | Stimmt | Zahlen in `daten/ausruestung.json` gegen die Tabelle im Konzept verglichen, 23 Modelle |
| K410 | P139 | 9226 | Eishaken hält 60 %, Eisschraube 95 % | Stimmt | Zahlen in `daten/ausruestung.json` gegen die Tabelle im Konzept verglichen, 23 Modelle |
| K411 | P139 | 9235 | Helm: Gehirnerschütterung halb so oft, angeschlagen nur ein Viertel seltener | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K412 | P139 | 9238-9256 | Felssicherung: 1963 5 Minuten 70/45/15, 5 verloren; 1970 4 Minuten 78/55/21, 15 % kürzer, 3; 1980 3 Minuten 90/70/30, 35 %, 2; 2000 2 Minuten 95/80/40, 40 %, 2 | Stimmt | Zahlen in `daten/ausruestung.json` gegen die Tabelle im Konzept verglichen, 23 Modelle |
| K413 | P139 | 9255 | Nachzugsystem: Gepäck zählt nicht als Last, 50 % mehr Zeit, angeschlagen 75 % | Stimmt | Zahlen in `daten/ausruestung.json` gegen die Tabelle im Konzept verglichen, 23 Modelle |
| K414 | P139 | 9263 | Daune durchnässt kühlt doppelt so schnell, Kunstfaser ab 1980 nicht | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper`, mit K345 |
| K415 | P139 | 9268-9290 | Hängematte 30 Energie ab 60 Grad, 30 Minuten, im Sturm durchnässt; Portaledge 1980 40, ab 70 Grad, 1 h, durchnässt; ab 1986 mit Sturmzelt wie Zelt | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K416 | P139 | 9289 | Suchgerät ab 1980 15/35, ab 2000 10/20 Minuten | Stimmt | Zahlen in `daten/ausruestung.json` gegen die Tabelle im Konzept verglichen, 23 Modelle |
| K417 | P139 | 9303-9345 | Fehlt oder angeschlagen: Tabelle 13 Teile mit Lebensdauer (Seil 7 J reißt 1 zu 100, Steigeisen 24, Pickel 30, Eisgeräte 20, Helm 8, Felssicherung 28 0,9-mal, Klemmen 18 1 zu 5.000, Nachzug 16, Leitern 18 10 % länger, Biwaksack 10, Schlafsack 12, Schlafplatz 12, Suchgerät 10 1 zu 10) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K418 | P139 | 9347 | Es zählt das Modell, nicht das Jahr; nur das Klettertempo bis 1990 hängt am Jahr | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand, mit K209 |
| K419 | P139 | 9359 | Abnutzung je Einsatztag: Seil 1 %, Stoff und Kunststoff 0,5 %, Metall 0,25 %; nach gehaltenem Sturz Seil 10 % | Stimmt | FIX-2 und S4e: `Expedition.NutzeAb` ruft `Abnutzung`, `BasislagerTests.Ausruestung_nutzt_sich_ab` |
| K420 | P139 | 9362 | Nach der Lebensdauer angeschlagen und nicht mehr flickbar | Vergessen | B. Ausrüstung nutzt sich weder im Einsatz noch durch Alter ab, `HaeltJahre` liest niemand |
| K421 | P139 | 9368 | Im Team zählt das beste Modell bei Seil, Felssicherung, Nachzugsystem, Trittleitern, Schlafplatz; sonst braucht jeder eigenes, Partner gibt Ersatz | Offen | Nur gelesen, dabei kein Fehler gesehen |
| K422 | P140 | 9378-9415 | Packliste aus den Feldern: Regeln für 14 Teile (Seil je Zweierseilschaft, Steigeisen ab 35 Grad, Pickel Schnee ab 25 Grad, Eisgeräte ab Eis 5, Helm Steinschlag oder Fels ab 3, Trittleitern bei frei 50 % oder weniger und Schalter aus, Suchgerät ab 1980 bei Lawinenhängen usw.) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager`, mit K425 |
| K423 | P140 | 9417-9441 | Stil ändert die Liste: ohne Seil, allein, Alpinstil keine Fixseile, selbstständig Fixseile Fels ab 45, Eis ab 40 Grad, unterstützt Hochträger ausgerüstet | Falsch | B. Wer allein mit Seil klettert, fällt wie ohne Seil und darf keine Haken nutzen (`Unterwegs.Plane`, `Sicherung.SichernMoeglich`). Dazu fehlt die Ausrüstung der Hochträger in `Packliste.Baue` |
| K424 | P140 | 9443 | Ein Stück Fixseil 50 m, 4 kg, eine Einheit Material | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager`, mit K425 |
| K425 | P140 | 9446-9458 | Probe Packliste: Nose 962 M 22 kg; mit Fixseilen 4.662 M, 22 Stück, 132 kg; Freerider 127 M 4 kg; Eiger 740 M 15 kg; Eiger 1966 8.440 M 40 Stück 226 kg; Everest 12.304 M 34 Stück 307 kg | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K426 | P141 | 9468-9560 | Was es wo gibt (Einkauf, nur Karriere) | Kommt noch | Karriere, nicht im Prototyp |
| K427 | P30 | 9562 | Schuhe, Kleidung, Gurt zählen nicht als Last | Offen | Nur gelesen, dabei kein Fehler gesehen |
| K428 | P66 | 9575-9590 | Tragen: 9 kg plus 4,5 je Punkt Kraft, mal 0,88 ab 4.500, 0,76 ab 6.000, 0,62 ab 7.000, 0,48 ab 8.000; Schnee 0,9, steiles Eis und Fels 0,72, Bigwall 0,55; höchstens ein Drittel darüber (Tabelle 4 mal 5) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K429 | P66 | 9591-9607 | Last ein Viertel, halb, drei Viertel, voll, ein Drittel zu viel: Zeit 1,05, 1,17, 1,36, 1,65, 2,2; Energie 1,02, 1,05, 1,17, 1,35, 2,2 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K430 | P66 | 9610 | Rucksack leicht bis ein Drittel, schwer über drei Vierteln, dann halber Punkt weniger beim Klettern | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung`, mit K267 |
| K431 | P65, P66 | 9615-9630 | Gewichte: Essen und Gas 1 kg je Tag, Material 4 kg je Schlafplatz, Flasche 6 kg, ab 1982 3,8 kg, Fixseil 4 kg | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K432 | P13 | 9640 | Funk nur Handgerät zu Handgerät oder Station, Wetter stört; Pflicht nirgends | Stimmt | S4c: `Bergtour.Benachrichtige`, gehört wird nur, wo jemand ein Gerät hat, viermal je Meldung mit dem Wert des Jahres. S4e gibt den Gruppen einer Expedition Funk mit, sonst die Vorbereitung |
| K433 | P72 | 9653-9663 | Reihenfolge Hilfe: selbst, Begleitung, tragen, außen | Stimmt | S4c: `kern/Notfall/BergtourNotfall.cs`, geprüft auf ganzen Touren |
| K434 | P72 | 9665-9682 | Tragen: gehen 1 bis 2 halb; flach 6 halb; Schnee 4 300 m/h; steil 3 150 m/h; über 7.000 2 mehr und halb; über 8.000 nur mit Mithilfe 50 m/h | Stimmt | S4c: `Notfallregeln.Bringe`, Beispiel Südsattel mit fünf Leuten und rund zwei Tagen nachgerechnet |
| K435 | P151 | 9685-9750 | Rettung von außen je Region und Jahr (Alpen und Yosemite Bergrettung immer; Nepal 1963 niemand, 1970 bis 2000 selten, ab 2010 schnell); nur bei Tag und gutem Wetter | Stimmt | S4c: `Notfallregeln.Dienst`, alle Regionen und Jahre, Beispiel Everest 1963, 1980 und 2020 geprüft. Welche Karte zu welcher Zeile gehört, ist teils angenommen |
| K436 | P209, P152 | 9857-9875 | Feste Figuren der Welt (Karriere) | Kommt noch | Karriere, nicht im Prototyp |
| K437 | §61.6 | 10138-10148 | Talent gewürfelt: 40, 30, 20, 9, 1 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K438 | §61.6 | 10150-10156 | Punkte je Wert: 1, 2, 3, 4, 5, 6, 8, 10, 13, 16 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K439 | P152 | 10158-10178 | Punkte je Altersgruppe (Tabelle) und höchster Wert je Stufe 3, 4, 5, 6, 7, nach Talent | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K440 | P152 | 10181 | Mit 18 und 19 hat niemand niedriges Talent (gewürfelte) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K441 | P152 | 10184 | Vorher ausgesiebt: Sherpas 20/30, mit 20 bis 23 30 bis 65; Sowjetunion mit 20 bis 23 mindestens gutes Talent, 30 bis 50 bis 1989, China immer; Niedriges nie bei Chinesen und bis 1989 Sowjetunion, ab 24 Osteuropa | Falsch | C. Gewürfelte Sherpas von 20 bis 23 haben zu 25 % nur 20 Punkte und nie 65 (`Anlage.WuerflePunkte`) |
| K442 | P186 | 10187 | Spieler: Punkte selbst verteilen, dieselben Grenzen für Werte | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer`, mit K066 |
| K443 | Profil | 10192-10212 | Profil Gewichte (8 Zeilen) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer`, mit K444 |
| K444 | Profil | 10214 | Verteilung: Gewicht 10 plus Tabelle, größte Summe aus Gewicht mal Wert minus 0,55 mal Wert zum Quadrat; Beispiel Höhe mit 50 Punkten: Höhe und Ausdauer 6, Fels und Eis 4, sonst 5; bei Gleichstand Los | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K445 | P310 | 10220-10258 | Namen nach Heimat, Geburtsjahr und Stadt; Ötztaler 85/15, Dolomiten 52/30/18, Berner Alpen 75/20/5, Khumbu 70/30, Kenia 50/50; kein Name zweimal; echte Bergsteiger gesperrt; Mailand nur Italiener, Bozen 55/41/4 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K446 | P91 | 10292-10300 | Hobbyleute: Grundniveau 2, 3, 4 mit 25, 45, 30 %; je Fähigkeit halb gleich, je Viertel eins darunter oder darüber, höchstens 4; ab 3 Stärke 15 % eine 5, 7 % zwei, 3 % eine 6 | Stimmt | S4d: `AndrangTests.Hobbyleute_wie_im_Konzept` |
| K447 | P93 | 10301-10335 | Am Berg sind alle gleich; weit weg nur Ergebnis je Etappe | Stimmt | S4d: alle Teams haben eine eigene `Bergtour` mit denselben Regeln, weit weg bleibt nur das Ergebnis je Etappe, `TeamsMiteinanderTests.In_der_Ferne_kommt_dasselbe_heraus` |
| K448 | P116 | 10340-10370 | Mehrere Teams: gemeinsame Uhr, Reihenfolge des Tages, Wirkung aufeinander (Lawine, Steinschlag von oben, Engstelle) | Stimmt | S4d: `Gemeinschaft`, `MehrereTeamsTests` (gemeinsame Uhr, Engstelle, Steine von oben, Lawine) |
| K449 | P122 | 10391-10416 | Gleichheitstest: genau und kurz höchstens 5 % Unterschied | Stimmt | S4d: gleiche Würfel, 200 Touren je Zeile an fünf Zeilen, höchstens 1 Toter Unterschied, `TeamsMiteinanderTests.In_der_Ferne_kommt_dasselbe_heraus` |
| K450 | P117 | 10419-10432 | Spielwoche höchstens 2 Sekunden, alte Jahre kosten nichts, ein Wurf je Etappe | Kommt noch | Karriere, nicht im Prototyp |
| K451 | P167 | 10433-10441 | Etappen: neu an Platz, Wechsel Gehen und Klettern, zwei Punkte schwerer oder leichter, Rand einer Gefahrenzone, spätestens vier Stunden; unter halber Stunde zur Nachbaretappe; Nose 12 Etappen | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K452 | P94 | 10520-10593 | Schwere Tage: zusammenwachsen oder Streit | Stimmt | S4e: `Zusammenhalt.Schwer`, `daten/beziehungen.json`, auf jeder Tour des Spielers, die Touren anderer Teams noch nicht |
| K453 | P93, P80 | 10602-10636 | Hobbygruppen nach Andrang: Berner Alpen 19 bis 42, Sierra 6 bis 17, Himalaya 0; Gewicht Bergwert mal Schwere mal Zustieg; Wetter 1,2, 0,55, 0,2, 0; über 6.000 m nie | Stimmt | S4d: `AndrangTests.Wie_viele_es_wo_sind`, `Am_Eiger_im_Sommer` |
| K454 | P199 | 10640-10647 | Anteil Frauen 5, 5, 10, 15, 15, 15, 20 % je Jahrzehnt; Spieler wählt frei | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K455 | P274 | 10648-10700 | Wer Frauen mitnimmt (Karriere) | Kommt noch | Karriere, nicht im Prototyp |
| K456 | P130 | 10802-10817 | Beziehung aus Vertrauen und Sympathie 0 bis 100, Beginn 50, Vertrauen höchstens 30 über Sympathie | Stimmt | S4e: `kern/Leiten/Beziehungen.cs` |
| K457 | P130 | 10879-10957 | Was wie viel ändert (Tabellen, z. B. gerettet +28/+27, zurückgelassen -20/-24), nur Beteiligte 55 %, vom Hören 30 % | Stimmt | S4e: `Beziehungen.Trage`, alles aus Expedition und Marsch. Gerettet und zurückgelassen trägt S4c ein, `BergtourNotfall.Dankt` |
| K458 | P305 | 10826-10876 | Können anderer schätzt man in Spannen 3, 1, genau nach 0, 1 bis 2, ab 3 gemeinsamen Touren | Kommt noch | S4.1 |
| K459 | P204 | 11424-11449 | Partner, Truppe und Bekannte zum Start (Karriere; im Prototyp nur Vertrauen im gewürfelten Team) | Kommt noch | S4.1 |
| K460 | P130 | 12418-12430 | Was jemand glaubt: erkennt die Wahrheit nach Risikoeinschätzung, sonst nach Vertrauen ab 50 | Stimmt | S4e: `Expedition.SchlechtGefuehrt`, wer es erkennt oder dem Leiter ohnehin misstraut, trägt es ihm nach |
| K461 | P216 | 13337-13366 | Wie groß ein Ziel ist: Schritte (Stufe, 1.000 m, erstes Mal, noch niemand, unmöglich) und Zuordnung locker, normal, großes Projekt, Lebenstraum | Kommt noch | S4.5 |
| K462 | P243 | 13808 | In steilem Fels und Eis dauert es zu dritt an einem Seil 1,3-mal so lang wie zu zweit | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K463 | P243 | 13808 | Auf Gletscher und in tiefem Schnee sind drei oder vier besser (Spaltensturz, Spuren) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung`, mit K394 |
| K464 | P246 | 13950-13982 | Jahreszeiten Norden, Süden, Tropen (bis 23,5 Grad); Winterbegehung 21. Dezember bis 20. März, im Süden 21. Juni bis 22. September, in den Tropen nie; es zählt der Gipfeltag | Kommt noch | S4.5 |
| K465 | P244 | 13904-13945 | Gute Reisezeit je Gegend (Everest April, Mai, September bis November; Nordalpen Mai bis September) | Kommt noch | Karriere, nicht im Prototyp |
| K466 | P239, P240 | 12431-12586 | Unfaire Tricks am Berg (Absprache brechen) mit Punkten | Kommt noch | Karriere, nicht im Prototyp |
| K467 | P225 | 14182-14290 | Mehrere Versuche: noch ein Versuch, wenn Zeit für 4 Ruhetage, Verfassung ab 40, Obergrenze ab 70, höchstens leicht verletzt, Stelle höchstens 2 zu schwer | Kommt noch | S4.2 |
| K468 | P170 | 14696-14790 | Entscheiden am Berg: Ablauf in sieben Schritten, alle Lagen mit Auswahl und Stimmengewicht | Kommt noch | S4.1 |
| K469 | P170 | 14790-14846 | Wie gefährlich kommt es ihm vor: Punktetabelle (Am Berg 8; Chance 0,05/0,3/1/5 % gleich 10/25/45/70; je fehlendem Punkt 5,5; Fehlversuch 12; Wetter 7/9/16/20; Reserve 10/25/40; Nacht 15; Verletzung 4/12/24; Kälte 8/20/36; Höhe 8/16/25) und Aufschläge | Kommt noch | S4.1 |
| K470 | P170 | 14848-14885 | Was er in Kauf nimmt: 25, 40, 55, 70 mal Eigenschaften, höchstens 95 | Kommt noch | S4.1 |
| K471 | P170 | 14886-14910 | Was er will, vier Schritte; was kein anderer freiwillig macht | Kommt noch | S4.1 |
| K472 | P170 | 14911-14995 | Gewicht der Stimmen, Führer, wer mitmacht | Kommt noch | S4.1 |
| K473 | P170 | 14997-15007 | Je Seil: Fels und steiles Eis 2 bis 3, zu dritt 1,3-mal so lang; Grat und Firn 2 bis 4; Gletscher 3 bis 6 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung`, mit K475 |
| K474 | P170 | 15008 | Jede Seilschaft braucht einen, der die schwerste bekannte Stelle vorsteigen kann, dann gehen zusammen, die sich mögen | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K475 | P309 | 15010-15024 | Aufteilen: Klettern zu zweit, bei ungerader Zahl einmal zu dritt; Gletscher drei bis sechs, zu zweit nur wenn sonst keiner; Fixseile zwei vorn, ab vier wechseln zwei Seilschaften; Lasten Trupps bis sieben; neu gemischt beim Geländewechsel | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K476 | P309 | 15025-15030 | Fixseile: 1,3-fach gilt nicht; Beispiel 500 m, 40 kg, Kraft 6 auf 6.500 m: zu zweit 1,7-mal, zu dritt 1,2-mal, zu viert keine Bremse durch Last | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K477 | P170 | 15037-15070 | Warum man sich teilt; Verletzter nie allein; vermisst nach 3 Stunden | Kommt noch | S4.2 |
| K478 | P170 | 15078-15108 | Zusammenschließen mit anderen Gruppen | Stimmt | S4d: `Begegnung.cs`, `TeamsMiteinanderTests.Zusammen_am_Seil_und_beide_waren_oben`, `Der_Spieler_wird_gefragt` |
| K479 | P285 | 15112-15180 | Konkurrenten am selben Berg, Punkte | Stimmt | S4d: `Konkurrenz.cs`, `AndrangTests.Konkurrenten`, höchstens 2 Punkte neben der Tabelle |
| K480 | P286 | 15182-15196 | Wenn das Ziel nicht mehr geht: vier Schritte | Kommt noch | S4.2 |
| K481 | P170 | 15200-15244 | Helfen: Aussicht, Grenze je Nähe 50, 60, 85, 90, 100 | Stimmt | S4a und S4c: `Entscheidung.GrenzeRettung` und `Bergtour.EntscheideNot`, alle fünf Zeilen der Tabelle geprüft |
| K482 | P170 | 15245-15250 | Vermisste suchen: 8 % plus 4,5 Orientierung, 2,5 Überleben, 5,5 je Stunde, Ort 12, Plan 8, Richtung 4; Felder je Stunde 200, 160, 60, 80, 40; 1,5 bis 94 % | Stimmt | S4c: `Notfallregeln.Findet` und `Bergtour.Runde`, geprüft mit allen Wetterarten |
| K483 | P170 | 15251-15262 | Verirren: Orientierung 5 5 % der Stellen, je Punkt weniger ein Drittel öfter, mehr ein Viertel seltener, nachts 1,42, schnell 1,22; zurück finden 18 % plus 6,5 und 2,5 je Stunde | Stimmt | S3, S4a und S4c: `VerfehltChance` und `FindetWeg`, alle Zahlen geprüft |
| K484 | P170 | 15265 | Essen strecken: halbe Rationen, wenn es nicht bis einen Tag nach Ende reicht | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K485 | P170 | 15267 | Flasche nach Plan: nie, Notfall, Gipfeltag, ab Lager | Kommt noch | S4.1 |
| K486 | P170 | 15269 | Sauerstoffgerät kaputt je Einsatztag 2 % bis 1979, danach 1 %; Flicken 10 % je Punkt Überleben | Stimmt | S4.4b: `BergtourEreignisse.Atemgeraet`, die drei Zahlen geprüft |
| K487 | P170 | 15272-15284 | Der Spieler sieht keine Punkte und darf alles | Kommt noch | S4.1 |
| K488 | P170 | 15285-15333 | Proben Entscheiden (Tabelle 10 Lagen) | Kommt noch | S4.1 |
| K489 | P18 | 15348-15385 | Hochträger wird Bergsteiger (Ereignis nach Führung des Leiters) | Kommt noch | Karriere, nicht im Prototyp |
| K490 | P166 | 15386-15445 | Firmen am Everest ab 1995: fertige Seile und Spur in der Saison | Vergessen | C. Firmen am Everest ab 1995 stehen in keinem Paket |
| K491 | P211 | 16720-16737 | Routennamen im Spiel mit erfundenen Namen (Hilliard Step, Salvard Wall), Berge und Orte echt; Schalter im Menü für echte Routennamen, nie für Menschen | Vergessen | B. Routen tragen echte Namen von Menschen, erfundene Namen und Umschalter fehlen |
| K492 | P211 | 16597-16625 | Berg und Route zeigen, wer sie wann als Erster gemacht hat; unsichere Jahre „um 1910“ | Kommt noch | Karriere, nicht im Prototyp |
| K493 | P308 | 16560-16588 | Verschwunden: ohne Zeugen und ohne Fund; Wiederfinden 50 % bis 20 m, 20 % bis 100 m, bei Nacht 20 % bis 5 m | Stimmt | S4c: `kern/Notfall/Verschollene.cs`, geprüft mit der Probe aus dem Konzept (37 % bis 2020) |
| K494 | P127, P317 | 16752-16788 | Bergwert Tabelle, Ruhm und Szene (9 Zeilen) | Kommt noch | S4.5 |
| K495 | P127, P332 | 16790-16826 | Stufen dazu: Höhe 1/1/2/3, Gefahr 1/2/3 ab 1, 3, 6 %, Winter 1 (über 8.000 m 2), mehrere gescheitert 1; je Gruppe nur die höchste; fremde Fixseile eine weniger | Kommt noch | S4.5 |
| K496 | P127 | 16827-16850 | Stufe zu Faktor: bis 4 0,2, 5 0,5, 6 1, 7 2, 8 3, 9 5, 10 7, 11 10, 12 15, 13 23, weiter mal 1,5 | Kommt noch | S4.5 |
| K497 | P127 | 16853-16888 | Rekorde, Tabelle mit Erster, erste Wiederholung, danach | Kommt noch | S4.5 |
| K498 | P318 | 16888-16920 | Zuschlag am Achttausender: unter 50 mal 2, 50 bis 199 mal 1,5, ab 200 keiner | Kommt noch | S4.5 |
| K499 | P193 | 16921-16955 | Direttissima mal 1,5; höchstens ein Zehntel Abweichung, ab 300 m, höchstens 3 Bohrhaken je 100 m | Kommt noch | S4.5 |
| K500 | P316 | 16956-17018 | Überschreitungen, Rechenweg und was zählt | Kommt noch | S4.5 |
| K501 | P126 | 17019-17076 | Rang der Expedition und Zuschlag, ab 6.000 m; es zählt, was passiert ist | Kommt noch | S4.5 |
| K502 | P47 | 17077-17205 | Frei oder mit Haken im Wert, Beispiele (rund 30 Rechnungen) | Kommt noch | S4.5 |
| K503 | P189 | 17207-17238 | Anteile im Team 100, 80, 40, 25, 10 % | Kommt noch | S4.5 |
| K504 | P190 | 17267-17297 | Höchster Punkt: 3, 10, 25 % | Kommt noch | S4.5 |
| K505 | P127 | 17298-17350 | Große Preise 40.000 bis 1.500 | Kommt noch | S4.5 |
| K506 | P127 | 17361-17408 | Sammelziele (Karriere) | Kommt noch | Karriere, nicht im Prototyp |
| K507 | P191 | 17540-17645 | Ruhm = (Berg mal Rekorde plus ein Zehntel der Preise) mal Vermarktung; Schlagzeile allein 0,1 | Kommt noch | S4.5 |
| K508 | P297 | 18055-18105 | Zusätzliche Wirkungen der Eigenschaften (vertrauensvoll 60, misstrauisch 40 bei Fremden, unsicher und bescheiden 10 % weniger Gefahr) | Kommt noch | S4.1 |
| K509 | P80 | 18136 | Gleitende Werte ändern sich jedes Jahr gleichmäßig, Stufenwerte springen am 1. Januar (1963, 1970, 1980, 1990, 2000, 2010, 2020) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K510 | P80 | 18157 | Namenlose Gruppen mal 1, 1,15, 1,35, 1,6, 1,85, 2,05, 2,2 | Stimmt | S4d: `Teamregeln.Los`, `AndrangTests.Wie_viele_es_wo_sind` |
| K511 | P80 | 18161-18169 | Bilder von Bergseiten: Alpen und USA 80 bis 100, Himalaya 40 bis 100, sonst 20 bis 98 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K512 | P80 | 18180-18189 | Funk: Station kg 3 bis 1,4, Handgerät kg 1,5 bis 0,4, Spruch kommt durch 62, 64, 66, 69, 71, 74, 76 %; jede Stunde neu, im Sturm halb | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K513 | P80 | 18199 | Hubschrauber rettet bis 4.200, 4.800, 5.500, 6.000, 6.200, 7.000, 7.000 m | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K514 | P80 | 18202 | Vorhersage nennt je Tag gut, schlecht oder Sturm; falsch heißt Nachbarphase | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K515 | P80 | 18206-18216 | Trefferquote Radio je Jahrzehnt und Abstand (4 mal 7) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K516 | P80 | 18222 | Eigener Wetterdienst 8, 7, 6, 5 Punkte besser | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K517 | P80 | 18225 | Ohne Bericht nur der Himmel 55, 40, 32, 28 % in jedem Jahr | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K518 | P80 | 18227 | Je Punkt Risikoeinschätzung über oder unter 5 in den ersten drei Tagen 2 Punkte, danach 1 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K519 | P80 | 18229 | Abgelegene Berge (Himalaya, Karakorum, Pamir, Tien Shan, Patagonien, Alaska) 6 Punkte weniger, Antarktis 8; nie über 94 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K520 | P195, P242 | 18241-18320 | Block im Kopf: ohne Sauerstoff, frei über VI+, Achttausender im Winter, Alpinstil ganz oben; nur Visionäre; der Spieler hat keinen | Kommt noch | S4.1 |
| K521 | §60 | 18400 | Ausrüstung von 1963 macht die Stelle nicht schwerer | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand, mit K273 |
| K522 | P20 | 18472-18500 | Feldinhalt: Höhe, Steilheit, Richtung, Gletscher, Gefahren, Griffe, Festigkeit, Belag, Anteil Fels und Eis | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand, mit K544 |
| K523 | P136 | 18510-18516 | Ab 30 % neuen Feldern neue Route, darunter Variante, nichts neu Wiederholung | Kommt noch | S4.3 |
| K524 | P23 | 18526-18536 | Lagerplätze: gut mehrere Zelte, eng ein kleines Zelt, flache Meter Notbiwak, steil Sitzbiwak | Offen | Nur gelesen, dabei kein Fehler gesehen |
| K525 | P23, §29.2 | 18535 | Bauen kostet eine Einheit Material (4 kg) je Schlafplatz | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager`, mit K117 |
| K526 | P118 | 18538 | Lager bleibt, bis abgebaut oder zerstört; ein Zelt schützt nicht vor Lawine, Eis, Stein | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager`, mit K535 |
| K527 | P169 | 18541, 18553, 18582 | Hütten stehen nur, wenn es sie im Jahr gab; ab Baujahr da, ab Abriss weg | Halb | C. Abgerissene Hütten verschwinden nicht, `Bergort` kennt nur das Baujahr |
| K528 | P169 | 18561-18580 | Plätze: echte Zahl, sonst 40 bewirtschaftet und 10 Biwakschachtel; voll heißt 40 statt 60 Energie; im Winter nur kleiner Raum mit 10 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K529 | P123 | 18593-18617 | Was wo geht: mehrere Zelte guter Platz, Zelt enger Platz oder gegrabene Stufe, Schneehöhle genug Schnee, Biwaksack überall, Hängematte Fels ab 60, Portaledge ab 70 Grad, an dem Haken halten | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager`, mit K415 |
| K530 | P123 | 18617 | Sonst zwei Bohrhaken je 40 Minuten, bleiben stecken | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K531 | P123 | 18624-18634 | Schlafplatz in der Wand: Seil 10, Hängematte 30 ab 1963, Portaledge 40 ab 1980, mit Sturmzelt ab 1986 wie Zelt; Kälte und Aufbau | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K532 | P123, P338 | 18635 | Regen und Sturm in Hängematte und Portaledge ohne Sturmzelt durchnässt, Kälte doppelt | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K533 | P118 | 18650-18667 | Schutz des Platzes nach Gelände bis 200 m gegen den Wind: geschützt über 15 m Anstieg, ausgesetzt Grat, Sattel oder Gefälle; Schnee bleibt 1,5, 1, 0,2-mal | Falsch | B. `Lagerregeln.Schutz`, Nord und Süd vertauscht. Am Eiger 1.003 von 4.309 Lagerplätzen falsch eingestuft |
| K534 | P118 | 18674-18680 | Zelt eine Stufe schlechter: Sturmtag 5, 15, 35; Orkantag 10, 30, 70; anderer Tag 0,3; je 50 cm Schnee sicher | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K535 | P118 | 18682-18687 | Bewohnt ein Fünftel, flachgelegt ein Fünftel ohne Schneelast (30 Minuten, Aufstellen halb); ab 1980 0,7-mal; Lawine, Eis, Wechte weg | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K536 | P118 | 18688 | Schnee auf dem Lager: Neu- und Triebschnee mal Platz, davon die Hälfte; über null 3 cm, Regen 6 cm weniger | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K537 | P118 | 18692-18706 | Finden und Freilegen: bis 50 cm 30 Minuten, bis 150 1 h, bis 5 m 1 h je Meter und 5 % je Punkt Orientierung (höchstens 45, Stange doppelt), darüber verloren; allein doppelt, über 7.000 m 1,5 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K538 | P118 | 18711-18724 | Angeschlagen verträgt eine Stufe, flicken Überleben ab 3 in 1 h; kaputt wie Windmauer 30 und Biwaksack | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K539 | P118 | 18728-18749 | Vorräte: Essen verdirbt über 5.000 nie, ab 3.000 2 Jahre, darunter 2 Monate; weht je Sturmtag 1, 2, 4 % nur bei kaputtem Zelt und unter 50 cm; Flasche 1 von 16 im Jahr; Depot abgedeckt ein Fünftel; Eisbruch 1 Jahr, Gletscher 3 Jahre | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K540 | P118 | 18757 | Reihenfolge je Tag: Lawine, Schnee, Schneelast, Sturm, Vorräte | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager`, mit K536 |
| K541 | P118 | 18773-18781 | Probe stehen gelassene Zelte nach 1, 4, 8 Wochen (Tabelle), flachgelegt nach 4 Wochen 92, 81, 62 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K542 | P25, P312 | 18785-18830 | Gebiet bis 30 km, Stück 40 mal 40 km, Nachbarfelder am Rand, geladen werden Stück und Nachbarn | Offen | Nicht geprüft. Wert der Karte, nicht nachgerechnet |
| K543 | P105 | 18834-18860 | Felder: neu bei Änderung, spätestens nach 100 m; echte Routen haben nie alle Felder gemeinsam | Kommt noch | Speicherauftrag Punkt 9 (`verfahren/AUFTRAG_SPEICHER.md`), zwei Paare am Eiger haben genau dieselben Felder |
| K544 | P109 | 18862-18888 | Keine Lücken: Wanderweg 0, Gehgelände 0, Klettern 1 bis 10, Wasser kein Klettern; von jedem Feld zu jedem anderen | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K545 | P58 | 18892-18912 | Schnee je Zone, 300-m-Höhenstufe, 8 Richtungen, 3 Steilheiten, kein Feld speichert Schnee; erst gerechnet, wenn jemand hinkommt | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt`, mit K547 |
| K546 | P58 | 18906 | Spur im Feld mit Zählerstand, ab 30 cm oder 6 Wochen gelöscht | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt`, mit K304 |
| K547 | P58 | 18913 | Neuschnee setzt sich mit Halbwertszeit 1,5 Tage; über null 3 cm am Tag weniger, Regen 6 cm; steile Felder behalten ein Viertel | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K548 | P58 | 18915 | Weich: Ost ab 9, Süd ab 12, West ab 15 Uhr, im Süden Nord statt Süd; hart nach zwei Stunden Frost | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K549 | P58 | 18918 | Wo es taut und friert, ist der Fels bis zum Herbst eine Stufe brüchiger | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K550 | P302 | 18919 | Phasen je Großwetterlage, drei Schritte am Tag, nur Welt und Datum | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt`, mit K558 |
| K551 | P302 | 18924-18945 | Gute Phase Fenster mal 0,3 bis 1,7, Wind 0,2 bis 1; schlecht 0,5 bis 1,3, 30 % plus 50 % mal Niederschlag, sonst 40 % Nebel; Anteil 5 % plus 35 % mal Niederschlag plus 30 % mal Sturm; Sturm 40 % mal Sturmwert, 1,3 bis 2,1, 80 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt`, mit K558 |
| K552 | P302 | 18946 | Temperatur: Tabelle nach Breite auf 5.500 m, 6,5 Grad je 1.000 m, gut plus 2, schlecht minus 4, Zufall bis 4; nachts minus 3, Tag plus 3 über 4.000 m, unter 2.000 m 6, bei schlechtem Wetter ein Drittel | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K553 | P302 | 18951 | Wind 8 plus 8 je 1.000 m, mal 0,15 plus 1,5 mal Windwert hoch 1,5 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K554 | P302 | 18953 | Unter 1 Grad Schnee; je Schritt 1 bis 4 cm, Sturm oder Gewitter 3 bis 10, mal 0,3 plus 0,8 mal Niederschlagswert; Regen in mm gleich | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K555 | P302 | 18956 | Gewitter ab 8 Uhr, nur wenn die Nullgradgrenze über 3.000 m liegt; 20 % schlecht, 4 % gut mal Niederschlagswert | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K556 | P303 | 18958 | Dunkel bei Sonne mehr als 6 Grad unter dem Horizont; Everest Mai 4:45 bis 19:15, Eiger Dezember 7 bis 17, Denali Juni nie dunkel | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K557 | P302 | 18983-19001 | Wind und gefühlte Temperatur, fünf Windstufen (Tabelle) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K558 | P302 | 19004-19024 | Probe zwölf Jahre (9 Zeilen: Everest Mai 45 % gute Tage, Eiger Januar 176 cm, El Capitan Juli 81 % usw.) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K559 | P301 | 19031-19060 | Häufigkeit Stufen 0 bis 10: 0, 1 zu 100.000, 33.000, 10.000, 3.300, 1.250, 500, 200, 1, 2, 4 % je Stunde | Kommt noch | S6.3 |
| K560 | P115 | 19064-19100 | Nachholen: höchstens ein Jahr, Reihenfolge Schnee, Teams, Natur, Altern; fester Wurf je Ort und Tag, gleich bei Streifen und ganzer Region | Kommt noch | Karriere, nicht im Prototyp |
| K561 | P115 | 19095 | An beliebten Normalwegen entscheidet der Andrang, ob eine Spur liegt (Matterhorn im August fast immer, abgelegene Wand nie) | Stimmt | S4d: `Andrang.LegeSpuren`, `AndrangTests.Am_Eiger_im_Sommer` |
| K562 | P115 | 19105-19118 | Was ein Team vorfindet zählt mit: alte Spur schneller und weniger Spalten und Wechten, altes Fixseil, altes Lager | Stimmt | S4d: Spur, Fixseil und Lager bleiben für alle, `EverestTeamsTests.Eine_Expedition_laesst_andere_an_ihre_Seile_und_Zelte_oder_nicht` |
| K563 | Boden | 19127-19148 | Bodenarten: harter Firn, tiefer Neuschnee, Bruchharsch, Triebschnee, Blankeis, vereister Fels, nasser Fels, Schutt | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand, mit K278 |
| K564 | Boden | 19162-19188 | Regen auf Fels bis 1,4 schwerer, klar rund 17 h, nach Dauerregen fast 2 Tage, bei Wolken doppelt; nasser Fels und Kälte vereist rund einen Tag; Frost und Tauen brüchiger, Haken halten schlechter | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K565 | Boden | 19186 | Wärme, Regen oder Sturm: Eis weich, Schrauben halten schlechter; große Kälte splittert | Halb | B. Weiches Eis kostet einen Punkt, Schrauben halten warm aber gleich gut (0,95). Blankeis statt Firn fehlt (`Sicherung.TeilHier`, `Stellenrechnung.ImEis`) |
| K566 | Boden, S3a 5 | 19190 | Nach klarer Nacht ist Firn hart, in der Sonne erst Bruchharsch, dann Matsch | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand, mit K278 |
| K567 | Boden | 19194 | Nach bewölkter Nacht friert es schlecht, der Schnee ist schon morgens weich | Offen | Nur gelesen, dabei kein Fehler gesehen |
| K568 | Boden | 19191 | Osthänge morgens, Süd mittags, West nachmittags weich, Nord bleibt am längsten hart, Südhalbkugel umgekehrt | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand, mit K548 |
| K569 | Boden | 19195 | Steine lösen sich vor allem, wenn die Sonne in die Wand kommt | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand, mit K378 |
| K570 | Bausteine | 19196-19262 | 20 Geländebausteine mit gefragtem Können, Gefahr und was einen Sturz hält | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K571 | Grade | 19307-19330 | UIAA zu Wert: I 1 bis VII 7, VIII bis X 8, XI 9, XII 10 | Offen | Nicht geprüft. Wert der Karte, nicht nachgerechnet |
| K572 | P128 | 19332-19345 | Spiegelglatt ab 70 Grad frei 9 oder 10, geht nur mit Bohrhaken; Griffe stecken schon im Wert | Offen | Nicht geprüft. Wert der Karte, nicht nachgerechnet |
| K573 | Grade | 19347-19370 | Eis nach Steilheit: 30 1, 40 2, 50 3, 60 4, 60 bis 75 5, 80 6, 90 7, lange senkrecht 8, WI7 9; keine 10 im Eis | Offen | Nicht geprüft. Wert der Karte, nicht nachgerechnet |
| K574 | Grade | 19375 | Eishaken von 1963 halten rund 60 %, spätere Schrauben 95 % | Offen | Nur gelesen, dabei kein Fehler gesehen |
| K575 | Grade | 19389-19407 | Mixed-Grade M3 bis M11 zu Fels und Eis (8 Zeilen) | Offen | Nicht geprüft. Wert der Karte, nicht nachgerechnet |
| K576 | P43 | 19425 | Keine Grenze, wie oft man es versuchen darf | Offen | Nur gelesen, dabei kein Fehler gesehen |
| K577 | P41 | 19429 | Eine 9 rechnet beim Klettern wie eine 11, eine 10 wie eine 13, im Eis genauso; mehr als vier Punkte darunter immer 0,1 % | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung` |
| K578 | P41 | 19435-19458 | Probe 8, 9, 10 an 9 und 10 über fünf Stellen (3, 15, 50, 0,1, 0,5, 3 %); nach etwa 17 Versuchen am Tag ist die Energie weg | Stimmt | Nachgerechnet mit eigenem Programm, Teil Bewegung, `spiel/kern/Bewegung`, mit K247 |
| K579 | P41 | 19458-19465 | Kein Weg leichter als die leichteste echte Route der Wand | Kommt noch | S4.3 |
| K580 | P106 | 19516-19530 | Drei Zustände der 3D-Ansicht: anschauen, Route malen, Route gewählt | Kommt noch | S6.3 |
| K581 | P107 | 19532-19575 | Farbe für Schwierigkeit, Muster für Gefahr in drei Stufen, nur was der Kletterer weiß | Kommt noch | S6.3 |
| K582 | P108 | 19576-19584 | Route malen: Wand von vorn, Feld für Feld, zurücknehmen | Kommt noch | S6.3 |
| K583 | P110 | 19585-19621 | Vier Wissensstufen: grau, unsicher (4 bis 7), ziemlich sicher (5 bis 6), bekannt; Mitte geschätzt, Breite doppelter Fehler auf ganze Punkte gerundet, Bild 2 bis 3 breit, Fernglas 1 | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K584 | P303 | 19619-19662 | Während der Tour: Berg links 60 %, Szene rechts, Punkt, eigene Linie durchgezogen und gestrichelt | Kommt noch | S6.3 |
| K585 | P303 | 19651 | Bei Nebel, Schneefall, Sturm Blick nur bis 300 m; nachts mit Lampe 50 m | Kommt noch | S6.3 |
| K586 | P303 | 19653 | Andere Leute sieht man mit Fernglas bis 5 km, ohne bis 1 km, nachts und bei schlechter Sicht bis 300 m, wenn kein Grat im Weg ist | Kommt noch | S6.3 |
| K587 | P336 | 19815-19823 | Keine zwei gleichen Routen; leichtester Weg und Abstieg verweisen und bringen keine eigenen Rekorde | Kommt noch | Speicherauftrag Punkt 9 (`verfahren/AUFTRAG_SPEICHER.md`), zwei Paare am Eiger haben genau dieselben Felder |
| K588 | P329, P135 | 19857-19868 | Prototyp: Yosemite, Eiger mit 23 Bergen, Everest-Gegend; einzelne Touren | Kommt noch | Karte Everest fehlt noch |
| K589 | P323 | 19909-19915 | Tour beginnt am Ausgangspunkt (Basislager, Hütte, Zeltplatz), alles davor fällt weg | Stimmt | `Tourverlauf.Ausgangspunkt`, die erste Szene ist das Losgehen |
| K590 | P323 | 19917 | Jahr frei von 1963 bis 2020 mit Ausrüstung, Hochträgern, Wissen und Routen dieses Jahres | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt`, mit K512 |
| K591 | P323 | 19932 | Angepasst ist man an die Höhe des Ausgangspunkts wie nach normalem Anmarsch | Vergessen | B. Jeder beginnt angepasst auf 2.500 m statt auf die Höhe des Ausgangspunkts (`Koerperregeln.BeginneTour`) |
| K592 | P323 | 19933 | Vorlagen Amateur 4, guter 5, sehr gut 6, Land vorn 7, Elite 8; Schwerpunkt auf der Stufe, andere 2 darunter, mindestens 1; Talent und Charakter gewürfelt | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K593 | P334 | 19936-19946 | Gewürfeltes Team passt zur Route, niedrigste Stufe zum Wohlfühlen, höchstens 7, sonst genau einer Elite; Schwerpunkt zur Route; Spielerfigur zählt nicht; Stufe umstellbar; große Wände 300 m ab 5, 600 m ab 6 (S2.6) | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K594 | P334 | 19946 | Alter 20 bis 40, Elite ab 25; Allrounder überall 1 unter der Stufe | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K595 | P323 | 19949 | Tour endet, wenn alle am Ausgangspunkt oder tot sind, dann Bericht | Stimmt | S4.4b: Die Tour endet erst am Ausgangspunkt, der Weg dorthin kostet Zeit und Kraft, `BergtourEreignisse.GehenZurueck`, geprüft an The Nose |
| K596 | P328 | 19951-19957 | Hobbygruppen nach Andrang, eigene weitere Teams anlegbar | Stimmt | S4d: `LegeTeamAn`, `LegeTeamAnDerWandAn`, `LegeExpeditionAn`, `MehrereTeamsTests.Hobbygruppen_kommen_klettern_und_gehen_wieder` |
| K597 | P136 | 19958-19984 | Neue Linien: realistisch, Blindprobe | Kommt noch | S4.3 |
| K598 | P304 | 20499-20640 | Vier Hauptseiten, Expedition und Am Berg; Wichtiges höchstens drei Dinge; Aufbau der Seiten | Stimmt | Seiten im Kern gelesen, Texte gezählt, Fotos von Expedition und Am Berg angesehen, bisher nur Beispielwerte |
| K599 | P304 | 20622-20636 | Am Berg: höchstens vier Sätze, Dauer je Möglichkeit, Warnung, Graues nennt den Grund; Notfall roter Streifen | Stimmt | Seiten im Kern gelesen, Texte gezählt, Fotos von Expedition und Am Berg angesehen, bisher nur Beispielwerte |
| K600 | P304 | 20660 | Nichts doppelt, keine erklärenden Unterzeilen | Offen | Nicht geprüft. Braucht Windows oder alle Seiten |
| K601 | P304 | 20673 | Höchstens sechs Bereiche je Seite, Schiefer und Papier, Farbe immer mit Zeichen und Wort | Stimmt | Seiten im Kern gelesen, Texte gezählt, Fotos von Expedition und Am Berg angesehen, bisher nur Beispielwerte |
| K602 | P310, P314 | 20685-20689 | Neues Bild 1970, 1980, 1990, 2000, 2010, danach alle zehn Jahre nur das Alter | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K603 | P310 | 20690 | Kopf, Hautton, Haarfarbe, Brille bleiben; dicker Schnauzer nur jeder zehnte mit Schnauzer | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K604 | P310 | 20694-20702 | Miene aus dem Charakter (lächeln, grimmig, skeptisch, ruhig), bei jedem Dritten passt sie nicht | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K605 | P310 | 20703 | Müde bei Energie unter 30, schwer verletzt, Verfassung unter 40; eine Woche Lächeln nach großem Projekt | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K606 | P314 | 20709-20717 | Bart unterwegs: bis Tag 3 wie zu Hause, ab 4 Stoppeln, ab 14 kurzer Bart, ab 40 Vollbart; Schnauzer bleibt bis zum kurzen Bart; Haare 1 cm im Monat | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K607 | P311, P325 | 20718 | Frisuren nur in bestimmten Jahrzehnten, gleiche Gewichte; lange Haare für Männer in jedem Jahrzehnt | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K608 | P313 | 20722 | Helm auf dem Bild 1963 jeder 25., ab 2010 jeder siebte; Kapuze immer 6 %; bis 1989 glatte Schale | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K609 | P311 | 20734-20756 | Baukasten: Herkunft, 30 Gesichter je Herkunft und Geschlecht, Frisuren des Jahrzehnts, kein Grau, Bart 6 Arten, bei Frauen keine Zeile, Kopfbedeckungen | Offen | Nur gelesen, dabei kein Fehler gesehen |
| K610 | P311 | 20757 | Zufall würfelt das ganze Aussehen; keine Regler | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer`, mit K602 |
| K611 | P330 | 20765 | Englisch und Deutsch umschaltbar, Texte getrennt vom Programm | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K612 | §53 | 20778 | Interne Namen und Abkürzungen sieht der Spieler nie | Stimmt | Alle Texte und der ganze Kern durchsucht, 932 Texte in zwei Sprachen, nichts gefunden |
| K613 | P313 | 20828 | Spielstand mit Version, Schritt für Schritt aktualisiert, vorher Sicherung; nur was gebraucht wird | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K614 | P324 | 20835 | Fuß und Fahrenheit umschaltbar, Meter und Celsius voreingestellt; kein Ton | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K615 | P324 | 20839 | Klick 0,2 s, Szene 1 s, Kopf 0,5 s, Gegend 5 s, Spielstand 10 s | Offen | Nicht geprüft. Braucht Windows oder alle Seiten |
| K616 | P325 | 20845 | Feste Liste je Seite, der Kern liefert je Feld Wissensstufe, Spanne, erkannte Gefahren, Schnee; Oberfläche rechnet nichts | Kommt noch | S6.3 |
| K617 | P325 | 20850 | Schaffst du: höchstens gleich „schaffst du“, 1 bis 2 darüber „schwer für dich“, mehr „noch zu schwer“; mit Haken der Hakenwert | Kommt noch | Karriere, nicht im Prototyp |
| K618 | P325 | 20858 | Tagebuch je Szene eine Zeile | Stimmt | `Szenenfolge.Tagebuch`, `Zeile`, Prüfung `Tagebuch_und_Heute` |
| K619 | P325 | 20864 | Bericht: Linie, Ausgang, Dauer, Gipfel, Verletzungen, Neues, Nachlesen, Neue Tour | Stimmt | `Szenenfolge.Bericht`, die gegangene Linie steht im `Tourverlauf`. Die Seite mit den Knöpfen Nachlesen und Neue Tour gehört zu S6 |
| K620 | P325 | 20867 | Packliste eine Spalte je Person, Gewicht oben | Stimmt | Seiten im Kern gelesen, Texte gezählt, Fotos von Expedition und Am Berg angesehen, bisher nur Beispielwerte |
| K621 | P325 | 20870 | Neuer Kletterer im Prototyp in vier Schritten: Heimat, Aussehen, Talent mit Können (P186), Charakter; Beruf und Geld fallen weg | Stimmt | Seiten im Kern gelesen, Texte gezählt, Fotos von Expedition und Am Berg angesehen, bisher nur Beispielwerte |
| K622 | P325 | 20874-20882 | 7 Aussehen mal 2 mal 30 Gesichter; Miene einmal beim Entstehen; Köpfe in löschbarer Datei | Stimmt | Nachgerechnet mit eigenem Programm, Teil Kletterer, `spiel/kern/Kletterer` |
| K623 | P325 | 20883 | Mit endgültigem Tod nach jeder Entscheidung, jedem Tag und beim Beenden speichern; Würfelstand gespeichert | Stimmt | FIX-3, S4e: `BasislagerTests.Speichern_nach_jedem_Tag`, `MarschTests.Fragen_und_speichern` |
| K624 | P325 | 20886 | Ein eigener Würfel gleich in Python und C# | Stimmt | Probe Würfel, Python und C# gleich |
| K625 | P325 | 20888 | Klick auf Feld zeigt Gelände, frei, mit Haken, Gefahren in Worten, Steilheit, Schlafplatz | Kommt noch | S6.3 |
| K626 | P325 | 20895-20900 | 1600 mal 900 im Verhältnis 16 zu 9; drei Einstellungen Sprache, Einheiten, Anzeige | Widerspruch | C. P325 will nur drei Einstellungen, P211 dazu einen Schalter für echte Routennamen |
| K627 | P325 | 20903 | WebView2 ab Windows 10, alles ohne Internet | Offen | Nicht geprüft. Braucht Windows oder alle Seiten |
| K628 | §70 | 20924 | Anschauen verändert nichts und würfelt nichts | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K629 | §68 | 20921, 20927 | Eine Aktion klappt ganz oder gar nicht; nichts entsteht umsonst | Falsch | B. Ein kaputter Spielstand wird gemeldet, die alte Tour ist dann aber schon halb überschrieben (`Spielkern.Uebernehme`) |
| K630 | §74 | 20930 | Laden ergibt genau denselben Stand | Stimmt | Nachgerechnet mit eigenem Programm, Teil Zuschläge, Welt und Spielstand |
| K631 | §67 | 20936 | Kein Berg bekommt eigenen Programmcode | Stimmt | Alle Texte und der ganze Kern durchsucht, 932 Texte in zwei Sprachen, nichts gefunden |
| K632 | P337 | S3-1 | Haken lässt nur zurück, wer selbst setzt, und nur wo nichts steckt; alle 2 m einer; verliert je 100 m 5, 3 (ab 1970), 2 (ab 1980); höchstens 50 Plätze je 100 m | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K633 | P337 | S3-1 | Bohrhaken setzt nur die erste Seilschaft an glatten Stellen, sie bleiben | Offen | Nicht geprüft. Nur gelesen |
| K634 | P337 | S3-1 | Reihenfolge glatte Stellen, Standplätze, schwerste Stellen, Rest; fester Wurf je Ort; nur Strecken mit Haken und deren Stände | Offen | Nicht geprüft. Nur gelesen |
| K635 | P337 | S3-1 | Zahl der Seilschaften aus Andrang, Bekanntheit, Schwierigkeit; echte Zahlen gehen vor | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt`, mit K632 |
| K636 | P337 | S3-1 | Alter: bis 28 Jahre gut, 28 bis 56 angeschlagen (wer Haken hat, schlägt neu; sonst hält er 0,6-mal so oft), über 56 leer | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt` |
| K637 | P337 | S3-1 | Bohrhaken altern gleich; auf beliebten Routen nach 28 Jahren ersetzt, sonst bis eine Seilschaft mit Bohrzeug kommt | Offen | Nicht geprüft. Nur gelesen |
| K638 | P337 | S3-1 | Karriere: Spielstand merkt je Route nur Zahl je Jahrzehnt; jede Tour im Spiel zählt mit, auch neue Linien | Kommt noch | Karriere, nicht im Prototyp |
| K639 | P103 | S3-2 | In brüchigem Fels doppelt so viel Steinschlag, solange jemand darüber klettert; der eigene Vorsteiger zählt nicht | Stimmt | Nachgerechnet mit eigenem Programm, Teil Gefahren, `spiel/kern/Gefahren` |
| K640 | Boden | S3-3 | Harter Firn wird in der Sonne erst Bruchharsch, dann weich | Stimmt | Nachgerechnet mit eigenem Programm, Teil Welt, `spiel/kern/Welt`, mit K278 |
| K641 | Randkluft | S3-4 | Randkluft wie eine Stelle mit wenigen Spalten; Wechsel der Sicherung 5 Minuten | Offen | Nur gelesen, dabei kein Fehler gesehen |
| K642 | P98 | S3-5 | Im Seil übernachten, Fortschritt bleibt | Kommt noch | S4.1 |
| K643 | P338 | S3-N1 | Durchnässt nach zwei Stunden Regen im Freien, dazu Hängematte und Portaledge ohne Sturmzelt | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K644 | P338 | S3-N1 | Trocken nach Stunden (Überleben 2, 5, 8): Sonne 5, 4, 3; Hütte 7,5, 6, 4,5; Zelt 15, 12, 9; draußen bei Frost oder Regen nie; dazwischen gerade, unter 2 und über 8 fest | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K645 | Schneehöhle | S3-N2 | Klappt mit Überleben 2 zu 60, 5 zu 85 %, ab 8 immer; misslingt sie, ist die Zeit weg | Stimmt | Nachgerechnet mit eigenem Programm, Teil Lager, `spiel/kern/Lager` |
| K646 | P64 | S3-N3 | Das Glück der Tour ändert auch, wie schnell man sich anpasst | Stimmt | Nachgerechnet mit eigenem Programm, Teil Körper, `spiel/kern/Koerper` |
| K647 | Firn | S1.5-3 | Schneegrenze je Höhenstufe und Monat, darüber harter Firn | Offen | Nur gelesen, dabei kein Fehler gesehen |

# Runde 2, Regeln für S4 und S5

Geprüfter Stand `b38cdf39`, Konzept v450. Erst wurde das Konzept gelesen und diese Liste geschrieben, danach der Code geöffnet. Die Regeln ab K648 teilen die groben Blöcke der ersten Runde (Zeilen „Kommt noch“ mit S4 und S5) in einzelne Regeln auf. Die Spalte Ergebnis oben in der ersten Liste haben die Bauchats selbst weitergeführt, das gilt hier nicht als Beweis. Wo Runde 2 nachgeprüft hat, steht dort „R2“ im Beleg.

Nicht aufgenommen sind Geld, Genehmigung, Verträge, Sponsoren, Bilder kaufen, Beruf, Familie, Kader und Halbrente (nur Karriere) sowie Abenteuer (S8) und die Oberfläche (S6).

| Ergebnis | Runde 1 (K001 bis K647) | Runde 2 (ab K648) |
|---|---|---|
| Stimmt | 444 | 0 |
| Halb | 11 | 0 |
| Falsch | 8 | 0 |
| Fehlt | 5 | 0 |
| Vergessen | 5 | 0 |
| Widerspruch | 1 | 0 |
| Offen | 41 | 0 |
| Kommt noch | 132 | 0 |
| Noch nicht geprüft | 0 | 410 |

| Nr. | P | Zeile | Regel und Sollwert | Paket | Ergebnis | Beleg |
|---|---|---|---|---|---|---|
| K648 | §21.1 | 3189 | Gescheiterter Versuch, neuer Versuch und Wiederholung werden unterschieden | S4.5 | Noch nicht geprüft |  |
| K649 | §20.3 | 3187 | Schnell: knapp gut genug macht mehr Fehler, mit Reserve schneller aus der Gefahr | S4.1 | Noch nicht geprüft |  |
| K650 | P29, P243 | 3213 | Zur Belagerung gehören Hochträger und drei Leute immer im Basislager, von sich aus kein Vorteil | S4.2 | Noch nicht geprüft |  |
| K651 | P126 | 3222 | Frei an: niemand zieht sich hoch, Haken zum Sichern immer erlaubt | S4.1 | Noch nicht geprüft |  |
| K652 | P126, P170 | 3229 | Frei aus: Haken und Leiter erst erlaubt, wo die Chance frei bei 50 % oder weniger liegt, dann entscheidet der Charakter | S4.1 | Noch nicht geprüft |  |
| K653 | P126 | 3234 | Allein ohne Seil: Schalter immer an, vor dem Start herausnehmen macht normales Allein | S4.1 | Noch nicht geprüft |  |
| K654 | P126 | 3238 | Notfallentscheidung nur bei Schalter an, höchstens einmal je Stelle, wenn sie nicht klappt oder bei Sturm, Dunkelheit, schwerer Verletzung, Energie unter 20 | S4.1 | Noch nicht geprüft |  |
| K655 | P126 | 3242 | Auswahl: noch einmal probieren (frei, rund 25 Minuten und Energie), hochziehen, umkehren | S4.1 | Noch nicht geprüft |  |
| K656 | P126 | 3250 | Nach dem Hochziehen ist frei für den Rest der Tour aus, keine zweite Frage | S4.1 | Noch nicht geprüft |  |
| K657 | P126 | 3252 | Hochziehen braucht einen Haken, steckend oder dabei; allein ohne Seil nur steckend, Wert 3, danach normales Allein | S4.1 | Noch nicht geprüft |  |
| K658 | P126 | 3255 | Andere ziehen sich in Gefahr erst hoch, wenn alles andere über der Grenze liegt; klappt nur die Stelle nicht, noch einmal oder umdrehen | S4.1 | Noch nicht geprüft |  |
| K659 | P126 | 3261 | Schalter aus und niemand zog sich hoch: Tour zählt trotzdem als frei | S4.5 | Noch nicht geprüft |  |
| K660 | §23 | 3265 | Rollen erst ab vier Leuten, einer darf mehrere haben, allein keine; Rolle macht weder stärker noch trägt man mehr | S4.2 | Noch nicht geprüft |  |
| K661 | P171 | 3288 | Rollen: der Beste je Fähigkeit, bei Gleichstand mehr Vertrauen; zwei Fähigkeiten 60 und 40 %; Stellvertreter und Verbindung Führung, Kletterchef Fels/Eis und Risiko, Seilchef Fels/Eis und Überleben, Materialchef und Arzt Überleben | S4.2 | Noch nicht geprüft |  |
| K662 | P171 | 3291 | Fällt jemand aus, rückt der Nächstbeste nach; der Leiter kann Rollen jederzeit ändern | S4.2 | Noch nicht geprüft |  |
| K663 | §26 | 3299 | Jede Gruppe weiß nur, was sie wissen kann, ohne Funk erfährt man es erst, wenn jemand kommt | S4.2 | Noch nicht geprüft |  |
| K664 | P67 | 3305 | Planen lassen oder selbst einteilen, wer leitet, kann jederzeit wechseln | S4.2 | Noch nicht geprüft |  |
| K665 | P67 | 3326 | Jede Gruppe hat einen Führer, der unterwegs entscheidet; wer, wohin und Last kommt vom Leiter | S4.2 | Noch nicht geprüft |  |
| K666 | P182 | 3336 | Vorschlag mit Begründung, umstellen in groben Schritten: Uhrzeit je Stunde, Reserve drei Stufen, Lager drei Stufen, Umkehrzeit eine Stunde, Akklimatisieren eine Runde; keine Punkte sichtbar | S4.2 | Noch nicht geprüft |  |
| K667 | P182 | 3351 | Nach dem Losgehen gefragt wird nur, wenn es etwas ausmacht | S4.2 | Noch nicht geprüft |  |
| K668 | P182 | 3359 | Ohne Chef plant, wer vorschlug; keine Lust, Führung unter 3 oder verantwortungslos, dann der mit der besten Führung | S4.2 | Noch nicht geprüft |  |
| K669 | P182 | 3373 | Einigen beim Planen: Orientierung und Risiko je 40, Überleben 20 %, Planer +7 | S4.2 | Noch nicht geprüft |  |
| K670 | P182 | 3379 | Keine Einigung: wer sich nach P170 weigern würde, sagt ab | S4.2 | Noch nicht geprüft |  |
| K671 | P182 | 3383 | Aufgaben ohne Chef: Route Orientierung, Wetter Risikoeinschätzung, Packen Überleben, zu zweit zusammen | S4.2 | Noch nicht geprüft |  |
| K672 | P182 | 3388 | Anführer ab vier: 10 je Punkt Führung plus Vertrauen der anderen, Abstand 15; am Berg +7; bei fünf Freunden knapp jede dritte Gruppe | S4.2 | Noch nicht geprüft |  |
| K673 | P183 | 3400 | Gipfel und Route haben eigene Gewichte, für die Grenze am Berg zählt das höhere | S4.2 | Noch nicht geprüft |  |
| K674 | P183 | 3405 | Routenwechsel: Gipfel zwei Stufen wichtiger ja, eine Stufe nur notfalls, gleich erst wenn gar nichts geht, Training auch anderer Gipfel | S4.2 | Noch nicht geprüft |  |
| K675 | P183 | 3421 | Klappt der Plan nicht, zuerst früher los, mehr Reserve, mehr Leute, dann erst die Route | S4.2 | Noch nicht geprüft |  |
| K676 | P183, P286 | 3427 | Wer da ist, sucht dort weiter: Suche nach P286, Grenze P170 mit dem Gewicht des neuen Ziels | S4.2 | Noch nicht geprüft |  |
| K677 | P183 | 3436 | Verfassung unter 40 geht heim, nur zum Spaß klettern ab 60 | S4.2 | Noch nicht geprüft |  |
| K678 | P183, P136 | 3442 | Erst ab 30 % neuen Feldern zählt ein Umweg als Wechsel | S4.3 | Noch nicht geprüft |  |
| K679 | P183 | 3447 | Der Spieler wählt Gipfel, Route, beides oder egal | S4.2 | Noch nicht geprüft |  |
| K680 | P68 | 3454 | Planen nur der Leiter; Mitglied bekommt Auftrag, darf ablehnen, ohne Grund wie egoistisch gehandelt | S4.2 | Noch nicht geprüft |  |
| K681 | P68 | 3458 | Irrtum des Leiters bei Tagen: Führung 2, 4, 6, 8, 10 meist bis 35, 25, 15, 8, 3 %, in beide Richtungen | S4.2 | Noch nicht geprüft |  |
| K682 | P68 | 3461 | Reserve mutig 10, normal 30, vorsichtig 50 %; Sture überall die halbe, auch Aufbruch, Umkehrzeit, Sauerstoff | S4.2 | Noch nicht geprüft |  |
| K683 | P68, P98 | 3466 | Müde trotzdem losgeschickt: Führung 2, 4, 6, 8, 10 mit 25, 18, 10, 5, 2 % | S4.2 | Noch nicht geprüft |  |
| K684 | P68 | 3470 | Wer selbst einteilt, sieht Essen und Müdigkeit und bestimmt die Reserve | S4.2 | Noch nicht geprüft |  |
| K685 | P68 | 3475 | Hohes Lager für sechs Tage, Essen zu früh aus: Führung 2 48/31/20, 6 44/20/8, 10 39/16/5 % | S4.2 | Noch nicht geprüft |  |
| K686 | P68 | 3488 | Aufträge: Lasten, Lager, unterstützen, Weg, Seile, anpassen, trainieren, klettern, Gipfel, Rückzug, hinunterbringen | S4.2 | Noch nicht geprüft |  |
| K687 | P68 | 3503 | Wer zurück ist, braucht Pause, der Leiter nimmt Ausgeruhte, wenn genug da sind; Sturm sichert Lager, Wind unten, gutes Wetter Lasten vor | S4.2 | Noch nicht geprüft |  |
| K688 | P163 | 3519 | Seile legt nur, wer nach allen Abzügen mindestens einen Punkt besser ist, auch Hochträger | S4.2 | Noch nicht geprüft |  |
| K689 | P99 | 3552 | Ausbessern dauert halb so lang wie neu legen | S4.2 | Noch nicht geprüft |  |
| K690 | P98 | 3740 | Lagerinhalt: darunter Zelte für höchstens 10 und je 2 Tage; groß 55 % des Teams, 15 Tage, 40 kg; darüber ein Viertel (2 bis 6), 3 Tage, 15 kg, 2 Flaschen; letztes Gipfelgruppe und Helfer, 3 Tage, 10 kg, 3 Flaschen je Gipfelmann und 4 für Helfer | S4.2 | Noch nicht geprüft |  |
| K691 | P98 | 3754 | Schlafplatz 4 kg, Tag Essen und Gas 1 kg, dazu Reserve; jedes Lager bekommt auch, was weiter hinauf muss | S4.2 | Noch nicht geprüft |  |
| K692 | P98 | 3758 | Leute einteilen: Weg vier Starke in zwei Seilschaften, Trupps bis 7 Hochträger, Führer Kletterer oder Hochträger ab Führung 5, erste Gipfelgruppe geschont, zweite, Helfer, Reserve | S4.2 | Noch nicht geprüft |  |
| K693 | P98 | 3784 | Teamgröße 2 bis 3 alle alles, 4 bis 7 eine Seilschaft vor und ein bis zwei Gipfelgruppen, ab 8 alles und mindestens zwei | S4.2 | Noch nicht geprüft |  |
| K694 | P309 | 3796 | Niemand geht am Berg allein, außer gesund, bei Tag, guter Sicht, bekanntem Weg ohne Spalten oder mit Fixseil; der Spieler darf sich mit Warnung allein losschicken; gilt nicht für Alleintouren | S4.2 | Noch nicht geprüft |  |
| K695 | P309 | 3799 | Fällt aus einer Zweierseilschaft einer aus, bleibt der andere oder geht als Dritter mit | S4.2 | Noch nicht geprüft |  |
| K696 | P98 | 3805 | Gutes Wetter alle, Wind Tragen nur unter 6.800 m, Sturm alle im Zelt | S4.2 | Noch nicht geprüft |  |
| K697 | P98 | 3808 | Pause unten nach jeder fünften Last ein Tag, über 6.800 m nach jeder zwei Tage | S4.2 | Noch nicht geprüft |  |
| K698 | P98 | 3810 | Niemand trägt höher, als er angepasst ist; bei Ausfall rechnet der Planer mit dem, was oben liegt | S4.2 | Noch nicht geprüft |  |
| K699 | P98 | 3814 | Zum Gipfel erst, wenn alle Lager voll sind und gutes Wetter erwartet wird | S4.2 | Noch nicht geprüft |  |
| K700 | P98 | 3816 | Gemeinsame Ruhe nach 10 Arbeitstagen und vor dem steilen Teil: 1963 2 und 3, 1970 1 und 1, 1980 nur Müde | S4.2 | Noch nicht geprüft |  |
| K701 | P98 | 3827 | Probe Dauer: Everest 4 84, 8+4 55, 12+20 41, 19+37 40; K2 11+10 55; 7.000er 4 23; 6.500er 2 20 Tage | S4.7 | Noch nicht geprüft |  |
| K702 | P78 | 3860 | Expeditionsmodus vom ersten Anmarschtag bis zum Rückmarsch, im Kalender; Gruppe unterwegs rechnet in Stunden | S4.7 | Noch nicht geprüft |  |
| K703 | P78 | 3866 | Tag im Basislager: Lage ansehen, Gruppen losschicken, selbst etwas tun; andere Gruppen nur, so weit der Funk reicht | S4.7 | Noch nicht geprüft |  |
| K704 | P78 | 3874 | Neun Tätigkeiten: ausruhen, trainieren, kleine Tour, Fernglas, reden, versorgen, flicken, Buch, andere Teams | S4.7 | Noch nicht geprüft |  |
| K705 | P78 | 3899 | Weiter bis etwas passiert hält bei gutem Wetter, Gruppe zurück, Auftrag, krank, Notruf, Essen knapp | S4.7 | Noch nicht geprüft |  |
| K706 | P78, P119 | 3904 | Man kann sich für eine Gruppe oder den Gipfel melden, Zustimmung nach Vertrauen und Können | S4.7 | Noch nicht geprüft |  |
| K707 | P78 | 3906 | Kleine Touren: Basislager ist Hütte oder Zeltplatz; Tagestour ohne diese Ebene | S4.7 | Noch nicht geprüft |  |
| K708 | P78 | 3909 | Der Leiter kann jeden Tag Schluss machen oder ein zweites Ziel angehen, ein Mitglied heimgehen; ohne Grund egoistisch | S4.7 | Noch nicht geprüft |  |
| K709 | P119 | 3917 | Ausruhen mit Nacht rund 70 Energie, Verfassung +1,7; Trainieren halber Tag, über 5.000 m nichts | S4.7 | Noch nicht geprüft |  |
| K710 | P119 | 3936 | Flicken: ein Teil eine Stufe besser, auch Zelt oder Seil, kaputt bleibt kaputt | S4.7 | Noch nicht geprüft |  |
| K711 | P119 | 3943 | Reden Vertrauen und Sympathie +1, höchstens einmal je Woche und Person | S4.7 | Noch nicht geprüft |  |
| K712 | P119 | 3946 | Mut machen +1 bis Führung 4, +2 bis 7, +3 ab 8, einmal je Woche und Person | S4.7 | Noch nicht geprüft |  |
| K713 | P119 | 3949 | Streit klären gelingt ab Vertrauen 40, sonst nach einer Woche wieder | S4.7 | Noch nicht geprüft |  |
| K714 | P119 | 3914 | Reden, Mut machen, Streit klären kann niemand befehlen | S4.7 | Noch nicht geprüft |  |
| K715 | P119 | 3979 | Reihenfolge der Aufträge: Kranke, oben gebraucht, Gipfelleute und Müde ruhen, flicken, Fernglas bei unbekannter Route oder Schnee, Akklimatisierungsrunde, frei; höchstens einer am Tag | S4.7 | Noch nicht geprüft |  |
| K716 | P119 | 3990 | Freie: flicken, solange etwas angeschlagen ist, sonst ruhen; Gesellige reden oder besuchen | S4.7 | Noch nicht geprüft |  |
| K717 | P119 | 3994 | Ablehnen ohne Folgen bei krank oder wenig Energie; andere drücken sich, wenn undiszipliniert oder unabhängig und Vertrauen unter 50 | S4.7 | Noch nicht geprüft |  |
| K718 | P119 | 3997 | Lagerarbeit bringt beim Leiter nur +1 Vertrauen je Woche | S4.7 | Noch nicht geprüft |  |
| K719 | P119 | 4000 | Dauerliste für ruhige Tage | S4.7 | Noch nicht geprüft |  |
| K720 | P173 | 4009 | Runden: 900 m über Basislager 1 bis 2 Nächte und 3 Tage unten; 900 m darüber 2 und 4; rund 7.300 m 1 und 5 | S4.7 | Noch nicht geprüft |  |
| K721 | P173 | 4019 | Nie über rund 7.300 m und nie im letzten Lager zum Anpassen schlafen | S4.7 | Noch nicht geprüft |  |
| K722 | P173 | 4023 | Everest Höhe 5: vier Lager drei Runden, zwei Lager vier; 7.000er ein bis zwei, 6.000er meist keine | S4.7 | Noch nicht geprüft |  |
| K723 | P173 | 4027 | So viele Runden, wie der Einzelne braucht, sonst letzte wiederholt; Höhe 8 am Everest kaum welche; Arbeit oben zählt mit | S4.7 | Noch nicht geprüft |  |
| K724 | P173 | 4034 | Kopfweh heißt runter und Runde noch einmal; wer alles leicht wegsteckt, darf eine auslassen | S4.7 | Noch nicht geprüft |  |
| K725 | P173 | 4036 | Mit Flasche wird geplant, als gäbe es keine | S4.7 | Noch nicht geprüft |  |
| K726 | P173 | 4044 | Ernsthaft höhenkrank beim Gipfelgang: Höhe 3 60/38/20, 4 21/7/fast nie, 5 fast nie, 6 nie | S4.7 | Noch nicht geprüft |  |
| K727 | P175 | 4068 | Kranke: ab 24 nicht höher, nach einer Nacht nicht besser runter; ab 46 runter; ab 72 oder Ödem sofort, nie allein, auch nachts | S4.7 | Noch nicht geprüft |  |
| K728 | P175 | 4107 | Trainieren bis 5.000 m, ab 70 Energie, gesund, ohne Aufgabe | S4.7 | Noch nicht geprüft |  |
| K729 | P175 | 4109 | Grenze des Leiters 40; waghalsig 56, vorsichtig 31; egoistisch, verantwortungslos ein Viertel mehr; mitfühlend, verantwortungsbewusst 15 % weniger; Arzt 2 je Überleben über 5 und 1 je 5 Vertrauen über 50; über Nacht nicht besser 10 weniger; ab 72 jeder | S4.7 | Noch nicht geprüft |  |
| K730 | P175 | 4117 | Verschweigen ab 30: Gipfel 5/20/30; ehrgeizig, stolz 15; wetteifernd, verantwortungslos 10; misstrauisch 5; ohne Ehrgeiz, bescheiden, verantwortungsbewusst -15; ängstlich, vorsichtig -10; -1 je 5 Vertrauen über 50; -1 je 2 Punkte über 24 | S4.7 | Noch nicht geprüft |  |
| K731 | P175 | 4137 | Bei großem Projekt verschweigen 15 % aller und 46 % der Ehrgeizigen und Stolzen | S4.7 | Noch nicht geprüft |  |
| K732 | P175 | 4138 | Auffallen: Arzt 10 % je Überleben und Tag, Zeltnachbar 5 %; Freunde erst ab 36, Konfliktscheue nie; Vertrauen des Leiters -5 | S4.7 | Noch nicht geprüft |  |
| K733 | P175 | 4102 | Der Spieler darf schweigen und sieht seine Anzeichen immer; ab 46 sieht es jeder | S4.7 | Noch nicht geprüft |  |
| K734 | P175 | 4141 | Gespräche des Leiters je Tag 1, ab Führung 5 zwei, ab 8 drei, gesellig +1, verschlossen -1; erst Streit (Sympathie unter 35), dann Verfassung unter 50, dann Vertrauen unter 40; merkt es mit 10 % je Führung | S4.7 | Noch nicht geprüft |  |
| K735 | P176 | 4153 | Reserve 10, 30, 50 % gleich für Essen, Brennstoff, Seile, Zelte, Sauerstoff | S4.2 | Noch nicht geprüft |  |
| K736 | P176 | 4159 | Sauerstoff: Steigen 3 Teile je Stunde, Nacht 8, Flasche 16; zwei Gipfelleute und zwei Helfer am Everest 21, knapp 18, Spielraum 25; wer ohne geht, eine für den Notfall | S4.2 | Noch nicht geprüft |  |
| K737 | P176 | 4180 | Wird es knapp: Flaschen zuerst Kranke und Verletzte, dann Gipfelleute, dann Helfer | S4.2 | Noch nicht geprüft |  |
| K738 | P176 | 4190 | Aufbruch: ankommen mit Reserve bis 13 Uhr, gefährliche Stellen bis 9 Uhr; frühestens 19, spätestens 7 Uhr; Undisziplinierte 30 Minuten später; passt es nicht, ein Lager dazwischen | S4.2 | Noch nicht geprüft |  |
| K739 | P176 | 4242 | Eisbruch 5 Stunden, 4 gefährlich: 4:30, 3:30, 3 Uhr; Gipfeltag 12 Stunden: 23:30, 21, 19 Uhr | S4.2 | Noch nicht geprüft |  |
| K740 | P176 | 4195 | Funk morgens und abends, bis zu vier Versuche; zwei verpasste Meldungen überfällig; am Treffpunkt nach 3 Stunden; ohne Funk vereinbarter Tag | S4.2 | Noch nicht geprüft |  |
| K741 | P176 | 4234 | Gruppenführer: schwerste Stelle selbst können; 10 je Führung, Vertrauen der Gruppe, halb das des Leiters, Streit -20, verantwortungslos -15, geborener Anführer +10 | S4.2 | Noch nicht geprüft |  |
| K742 | P176 | 4250 | Depot unter 30 Energie, beim Umkehren oder wenn man nur ohne Last vor Dunkelheit ankommt | S4.2 | Noch nicht geprüft |  |
| K743 | P176 | 4211 | Seile prüfen nach Sturm, Lawine, viel Neuschnee, sonst wöchentlich; nach zehn Wochen 1963 mit Prüfen 3 % nicht gut | S4.2 | Noch nicht geprüft |  |
| K744 | P176 | 4254 | Hochträger weigern sich unter -10; einer bleibt unten, Last bleibt liegen; ab der Hälfte alle unten; dann anderer Weg, doppelter Lohn (8 Punkte), lassen | S4.2 | Noch nicht geprüft |  |
| K745 | P176 | 4262 | Aufgaben je Tag 2 plus eine halbe je Führung; abgeben ab Vertrauen 55, kontrollierend 75, gelassen 45; Rest nächster Tag; Kontrollierende reden mit 10 % rein | S4.2 | Noch nicht geprüft |  |
| K746 | P236 | 4267 | Gipfel: nur Obergrenze Energie ab 70, höchstens leicht verletzt, keine Stelle mehr als 2 zu schwer; erst Versprochene, dann Leiter bei großem Projekt, dann Beste; egoistisch oder verantwortungslos Freunde | S4.2 | Noch nicht geprüft |  |
| K747 | P236 | 4288 | Beste: Mittel aus Höhe, Ausdauer, Können für die schwerste Stelle mal 10 mal Obergrenze; einer muss die schwerste Stelle vorsteigen können | S4.2 | Noch nicht geprüft |  |
| K748 | P237 | 4297 | Gipfelgruppe: steil ab Wert 3 oder unbekannt ohne Fixseil 2 (3 nur Rest), mit Fixseil 4, Grat und Firn 8, leichter Schnee ohne Grenze; enger Lagerplatz 2; Plan höchstens ein Zehntel länger; ab 8 Leuten 2 Helfer | S4.2 | Noch nicht geprüft |  |
| K749 | P237 | 4353 | Mit 6 und 2 Hochträgern 50 Tage zu zweit, 56 zu viert; im Alpinstil gehen alle zusammen | S4.2 | Noch nicht geprüft |  |
| K750 | P177 | 4378 | Losgehen so, dass der Gipfeltag ins gute Wetter fällt; waghalsig 1 guter Tag, normal davor auch, vorsichtig dazu Abstieg; geduldig +1, ungeduldig -1; bei 4 Tagen Luft reicht der Gipfeltag; letzter Tag außer Sturm | S4.2 | Noch nicht geprüft |  |
| K751 | P177 | 4386 | Gewartet wird im Basislager, länger auch tiefer im Tal | S4.7 | Noch nicht geprüft |  |
| K752 | P177 | 4439 | Umkehrzeit Dunkelheit minus Abstieg mit Reserve; Everest 5 Stunden: normal 12, waghalsig 13, vorsichtig 11 Uhr | S4.2 | Noch nicht geprüft |  |
| K753 | P177 | 4392 | Zweiter Versuch: ausgeruhtes Team sofort, wer oben war 4 Tage unten; Obergrenze ab 70, höchstens leicht verletzt, mindestens zwei außer allein | S4.2 | Noch nicht geprüft |  |
| K754 | P177 | 4396, 4444 | Freie Hand ab Vertrauen 60 und Risikoeinschätzung 6, kontrollierend 75, gelassen 50; sonst über Funk fragen, nach vier Versuchen selbst entscheiden | S4.2 | Noch nicht geprüft |  |
| K755 | P177 | 4406 | Wetter kippt: bis 6.500 m mehrere Tage, bis 7.500 m 1 bis 2 Tage, rund 8.000 m eine Nacht mehr (mit Sauerstoff zwei), darüber gar nicht; ist der Abstieg gefährlicher, bleibt man | S4.2 | Noch nicht geprüft |  |
| K756 | P177 | 4446 | Umkehrzeit halten: bindet 28, Vertrauen 1 je 5 über 50, diszipliniert/verantwortungsbewusst je 10 (Gegenteil -10), treu 5, stur/unabhängig/egoistisch je -8; zieht 12 oder 20, 2 Stunden 8, 1 Stunde 15, ehrgeizig 6, Rivale 6 | S4.2 | Noch nicht geprüft |  |
| K757 | P177, P297 | 4449 | Leiter oben: ohne Zeile Vertrauen; ohne Leiter jeder für sich; Leiter Freund (Sympathie ab 58) und treu hält immer | S4.2 | Noch nicht geprüft |  |
| K758 | P177 | 4466 | Umkehrzeit eingehalten: großes Projekt 74 und 48 %, Lebenstraum 45 und 21 % | S4.2 | Noch nicht geprüft |  |
| K759 | P177 | 4468 | Kommt es heraus wie gebrochenes Wort, ging es gut nur 5 Vertrauen | S4.2 | Noch nicht geprüft |  |
| K760 | P178 | 4511 | Auswege vom ehrgeizigsten zum kleinsten: wie geplant oder reparieren, weniger Lager, andere Route, Nachschub, ein Gipfelteam, Schluss; auf eigener Karte | S4.2 | Noch nicht geprüft |  |
| K761 | P178 | 4517 | Der erste, der sich ausgeht und unter der Grenze liegt; Sture halbe Reserve, Starre ohne andere Route; danach das Team fragen | S4.2 | Noch nicht geprüft |  |
| K762 | P178 | 4521 | Lager zerstört, 22/15/10 Tage Bedarf: normal 40 repariert, 25 weniger Lager, 18 schneller Versuch, 12 Schluss; vorsichtig 18 Schluss; waghalsig 25 meist alles, 18 weniger, 12 schnell | S4.2 | Noch nicht geprüft |  |
| K763 | P178 | 4533 | Selbst zahlen bis 10, 40, 80 % des Ersparten, sonst Hochträger heim, sonst Schluss | S4.2, Geld | Noch nicht geprüft |  |
| K764 | P178 | 4540 | Überfällig nach zwei Meldungen, ohne Funk einen Tag nach Verabredung | S4.4 | Noch nicht geprüft |  |
| K765 | P178 | 4547 | Durchhalten Tabelle: 7+Essen/6/5; 5+Essen/4/3; 4/2/1; 2/1/0,5 Tage | S4.4 | Noch nicht geprüft |  |
| K766 | P178 | 4542 | Schwer Verletzte höchstens Biwakzeug, sehr schwer ohne alles; Ödem höchstens 2 Tage, mit Flasche bleibt es stehen | S4.4 | Noch nicht geprüft |  |
| K767 | P178 | 4557 | Suchen nie allein, wer sich den Weg traut; ohne Aussicht nur Engste unter halber Grenze, ein einzelner Enger darf einen Freund mitnehmen | S4.4 | Noch nicht geprüft |  |
| K768 | P178 | 4562 | Rettung von außen: zu wenig Helfer, dauert länger als er durchhält, über 8.000 m ohne Mithilfe; Funk sofort, Bote doppelt so schnell wie Anmarsch | S4.4 | Noch nicht geprüft |  |
| K769 | P178 | 4565 | Nach Todesfall 3 Tage Pause, enge Freunde 5 | S4.2 | Noch nicht geprüft |  |
| K770 | P178 | 4568 | Abzüge: Route 12, Fehler 5, Krankheit 3, weitere Tote je 2,5 höchstens 40, zweites Unglück in drei Wochen 14 und 10 Tage; Bekannter 4, Team 8, Freund 20, eng 40; mitfühlend 1,4, treu 1,2, abgebrüht 0,6, gefühlskalt 0,5 | S4.2 | Noch nicht geprüft |  |
| K771 | P178 | 4585 | Bis -10 weiter, bis -20 unten, darunter heim; Hochträger +8, mit mehr Lohn noch 8; mehr als die Hälfte der Hochträger weg, alle hören auf; Leiter muss wollen und zwei Kletterer übrig | S4.2 | Noch nicht geprüft |  |
| K772 | P178 | 4588 | Leiter tot: Stellvertreter, sonst beste Führung | S4.2 | Noch nicht geprüft |  |
| K773 | P178 | 4592 | Probe weiter: 1963 USA 99, Japan 1970 88, Kanada 1982 70, Frankreich 1974 20 %, 2014 nie | S4.2 | Noch nicht geprüft |  |
| K774 | P178 | 4634 | Eigene Faust: jemand vorne oder Enttäuschung mit ehrgeizig, wetteifernd, egoistisch, unabhängig; Energie ab 60, nicht höhenkrank; Teamspieler, Treue, Verantwortungsbewusste nur für ganz Enge | S4.2 | Noch nicht geprüft |  |
| K775 | P178 | 4641 | Punkte: ohne Auftrag -42, allein -10, Vertrauen und Pflicht dagegen, nicht ausgewählt 8, Bruder oder enger Freund 54, Rivale 18, Freund 14 | S4.2 | Noch nicht geprüft |  |
| K776 | P178 | 4627 | Danach: Gipfel zählt, Leiter -5 Vertrauen, wem der Gipfel entging wie gebrochenes Wort | S4.2 | Noch nicht geprüft |  |
| K777 | P178 | 4661 | Jede neunte große Expedition ohne Enge; bei Bruder vorne zwei von drei | S4.2 | Noch nicht geprüft |  |
| K778 | P180 | 4672 | Andere Expedition: Absprache außer Rivalen; wer am wenigsten Zeit hat zuerst, andere je einen Tag später | S4.6 | Noch nicht geprüft |  |
| K779 | P180 | 4684 | Erlaubnis ab Summe 0: Grund 5, 1 je 2 Sympathie über 50, Seile 15, Material 10, Wissen 5, gesellig/Teamspieler je 5, misstrauisch -5, egoistisch -15, selbe Erstbesteigung -40; in Not nie fragen | S4.6 | Noch nicht geprüft |  |
| K780 | P180 | 4703 | Fremde rund 85 % ja; mit Sympathie 35 ein Viertel, mit Seilelegen 85 % | S4.6 | Noch nicht geprüft |  |
| K781 | P181 | 4713 | Zweites Ziel: mindestens zwei wollen, Obergrenze ab 70, Tage samt Reserve | S4.7 | Noch nicht geprüft |  |
| K782 | P181 | 4717 | Unter 40 Vertrauen nicht in einer Gruppe, unter 30 nicht über das Basislager, unter 20 heim | S4.7 | Noch nicht geprüft |  |
| K783 | P181 | 4719 | Allein heim höchstens 2 Gehtage, Überleben ab 6 bis 4; sonst Begleitung; Essen für den Weg; krank wartet | S4.7 | Noch nicht geprüft |  |
| K784 | P181 | 4723 | Abbauen von oben nach unten, je 15 kg ab 50 Energie, Weg unter der Grenze eines normalen Ziels; Rest gehört dem Finder | S4.7 | Noch nicht geprüft |  |
| K785 | P184 | 4741 | Rückmarsch ein Fünftel weniger Gehtage, Everest 1963 18 statt 22; keine Höhenpausen; Regenzeit mehr kaputte Wege | S4.7 | Noch nicht geprüft |  |
| K786 | P184 | 4743 | Träger einer je 30 kg, je Getragenem 6 dazu | S4.7 | Noch nicht geprüft |  |
| K787 | P184 | 4745 | Verletzte, die gehen, halb so langsam dazu, getragen doppelt so lang; nie allein | S4.7 | Noch nicht geprüft |  |
| K788 | P184 | 4748 | Packen 2 Tage, Träger zum ausgemachten Tag, wer früher fertig ist, funkt oder schickt Boten | S4.7 | Noch nicht geprüft |  |
| K789 | P192 | 4754 | Allein zurück ins leere Lager: die anderen sind 3 Tage Pause (enge Freunde 5) plus 2 Tage Packen noch da | S4.4 | Noch nicht geprüft |  |
| K790 | P192 | 4759 | Im leeren Lager liegt, was zurückblieb; andere Expedition hilft | S4.4 | Noch nicht geprüft |  |
| K791 | P192 | 4765 | Allein losgehen ohne die Grenze von 4 Gehtagen; gesund ein Drittel schneller, verletzt halb so langsam dazu, kriechend ein Fünftel der Etappe | S4.4 | Noch nicht geprüft |  |
| K792 | P192 | 4769 | Erstes Dorf meist 3 Gehtage, Nanga Parbat 1, K2 7, Antarktis keins; dort Essen und Leute | S4.4 | Noch nicht geprüft |  |
| K793 | P192 | 4773 | Bote doppelt so schnell; sobald die Nachricht da ist, ist die Trauer vorbei | S4.4 | Noch nicht geprüft |  |
| K794 | P192 | 4778 | Unter 4.000 m je Punkt Überleben über 2 ein Zehntel Tagesration, im Winter nichts; Hunger ab 20 tödlich | S4.4 | Noch nicht geprüft |  |
| K795 | P192 | 4782 | Ohne Essen bis zum Dorf: Everest gesund 2, verletzt 4 bis 5, kriechend 15 Tage | S4.4 | Noch nicht geprüft |  |
| K796 | P119, P236 | 4833 | Leiter sagt Ja: besser um mehr als 5 50 % / ja / ja, gleich nein / 50 % / ja, schlechter nein / nein / 25 % (Vertrauen unter 40, bis 70, darüber) | S4.7 | Noch nicht geprüft |  |
| K797 | P119 | 4845 | Er nennt den Grund, neu gewürfelt erst bei einer Änderung | S4.7 | Noch nicht geprüft |  |
| K798 | P171 | 4850 | Beobachten am Anfang, nach Schneefall, vor Gefahrenzonen; der Beste, der frei ist; bis 5, 15, 30 % unbekannt, höchstens 14 Tage | S4.7 | Noch nicht geprüft |  |
| K799 | P171 | 4861 | Erkundungstour: zwei Leute, höchstens drei Tage zum besten Aussichtsplatz | S4.3 | Noch nicht geprüft |  |
| K800 | P171 | 4864 | Route ändern, wenn zu gefährlich, nicht weitergeht oder Lager zerstört; reicht es nicht, kleineres Ziel | S4.2 | Noch nicht geprüft |  |
| K801 | P120 | 4872 | Arzt: Beruf Arzt wie Überleben 9; ohne Rolle macht es der Beste; merkt es mit 10 % je Punkt und Tag; heilt 5 % schneller je Punkt; Dauerschäden 2,2 % weniger je Punkt | S4.7 | Noch nicht geprüft |  |
| K802 | P163 | 4936 | Hochträger gehen nie mit zum Gipfel | S4.2, S4.8 | Noch nicht geprüft |  |
| K803 | P163 | 4909 | Hochträger vier Stufen mit Punkten 20/30/40, 20/30/40/50, 40/50/65/80, 50/65/80/100 (Anteile Tabelle) und Mindestwerten 3, 4, 5, 6 für Höhe und Kraft | S4.8 | Noch nicht geprüft |  |
| K804 | P165 | 4973 | Hochträger aus dem Land des Zugangs, Spitzenleute im Himalaya immer Sherpas aus Nepal | S4.8 | Noch nicht geprüft |  |
| K805 | P164 | 4976 | Sehr gute und Spitze je Region und Jahr begrenzt (Himalaya 1963 60 und 15), einfache und solide immer genug | S4.8 | Noch nicht geprüft |  |
| K806 | §39 | 5004 | Überschreitung ist eine Tour, nichts wird zurückgesetzt; Vorgipfel zählt nicht als Hauptgipfel, steht in der Chronik | S4.5 | Noch nicht geprüft |  |
| K807 | P215 | 5024 | Nebengipfel ohne Einordnung Wert 5, ab 7.000 m 25; Szene 10, ab 7.000 m 50, ab 8.000 m 70; Preise nur an den 14 Hauptgipfeln | S4.5 | Noch nicht geprüft |  |
| K808 | §66 | 5031 | Abstieg: andere Route, Abseilen, einfacher Weg; vorgeschlagen der sicherste bekannte, Ruhm zählt nicht | S4.3 | Noch nicht geprüft |  |
| K809 | §66.7 | 5036 | Wechsel unterwegs braucht einen Grund; Notabstieg geht immer | S4.3 | Noch nicht geprüft |  |
| K810 | P333 | 5501 | Linie ziehen wird Kette anliegender Felder, Lücken füllt der Kletterer mit seinem Wissen und markiert sie | S4.3 | Noch nicht geprüft |  |
| K811 | P333 | 5504 | Schwerste und gefährlichste Stellen markiert, je bis zu zwei Umwege in bekannten Feldern mit Meinung, ein Klick übernimmt | S4.3 | Noch nicht geprüft |  |
| K812 | P136 | 5507 | Unbekanntes ist als unbekannt markiert; der Kletterer schlägt zwei oder drei Linien vor, auch neue; dass der Vorschlag gut ist, sagt das Spiel nicht | S4.3 | Noch nicht geprüft |  |
| K813 | P168 | 5567 | Trifft Lawine oder Serac jemanden, kennt danach jeder die Stelle | S4.6 | Noch nicht geprüft |  |
| K814 | P168 | 5581 | Linie durch alles, was nicht grau ist; Lücken nennt er; gescheiterter Versuch macht bis zum Umkehrpunkt bekannt | S4.3 | Noch nicht geprüft |  |
| K815 | P168 | 5591 | Andere gehen nur bei höchstens 5, 15, 30 % unbekannt los | S4.6 | Noch nicht geprüft |  |
| K816 | P238 | 5762 | Erzählen: Sympathie 50 alles, wetteifernd oder egoistisch ab 68, darunter nur Lebensgefahr; eigenes Ziel dort nur Lebensgefahr; gefühlskalt mit eigenem Ziel nichts | S4.6 | Noch nicht geprüft |  |
| K817 | P238 | 5786 | Schätzungen: 4 bis 7 und 5 bis 8 gibt 5 bis 7; 4 bis 7 und 6 bis 7 gibt 6 bis 7; Grau und 5 bis 8 gibt 5 bis 8; 3 bis 5 und 7 bis 8 gibt 7 bis 8 ab Vertrauen 50; nie enger als ziemlich sicher | S4.6 | Noch nicht geprüft |  |
| K818 | P179 | 5894 | Entschieden wird auf der eigenen Karte; Umweg nur, wenn bekannt oder sichtbar | S4.1 | Noch nicht geprüft |  |
| K819 | P179 | 5913 | Lager, Seile, Schnee, Leute: jeder kennt nur seinen letzten Stand; Neues durch Funk, Bote, Fernglas oder selbst | S4.2 | Noch nicht geprüft |  |
| K820 | P179 | 5916 | Kennt einer einen Umweg, erklärt er ihn, die anderen schätzen ihn eine Stufe unsicherer | S4.1 | Noch nicht geprüft |  |
| K821 | P179 | 5919 | Zu viel Grau auf der anderen Route heißt erkunden, 3 Tage mehr | S4.2 | Noch nicht geprüft |  |
| K822 | P179 | 5923 | Gefährlicher nach einer Lawine 2 Stufen fünf Tage, Steinschlag 2 Stufen zwei Wochen, Serac 3 und Spalte 2 für immer, nur für Wissende | S4.1 | Noch nicht geprüft |  |
| K823 | P179 | 5932 | Vermisste in vier Stunden gefunden: heute gesehen 84, Plan und Meldung 80, Richtung ein Tag 34, drei Tage 4, nichts 3 % | S4.4 | Noch nicht geprüft |  |
| K824 | P167 | 5955 | Szene nur mit Grund, keine festen Haltepunkte; angezeigt werden volle Stunden, gegen 6 Uhr | S5.1 | Noch nicht geprüft |  |
| K825 | P167 | 5966 | Mehrere gleich schwere Stellen hintereinander: einmal fragen, erst wieder, wenn schwerer oder etwas schiefgeht | S5.1 | Noch nicht geprüft |  |
| K826 | P167 | 5971 | Gründe: es passiert etwas, wirklich etwas zu entscheiden, ein Ort der zählt (Lager, Hütte, Gipfel) | S5.1 | Noch nicht geprüft |  |
| K827 | P167 | 5986 | Warnung, wenn irgendjemand die Gefahr erkennt, erreicht und es eine andere Möglichkeit gibt: Gruppe, Basislager oder Lager über Funk, anderes Team in Rufweite oder Funk | S5.1 | Noch nicht geprüft |  |
| K828 | P167 | 6003 | Ohne andere Möglichkeit höchstens ein Nebensatz; kommt der Stein, immer eine Szene | S5.1 | Noch nicht geprüft |  |
| K829 | P167 | 6009 | Leichte beherrschte Route vielleicht ganz ohne Entscheidung, an der Grenze an jeder Schlüsselstelle | S5.1 | Noch nicht geprüft |  |
| K830 | P36 | 6026 | Drei Einstellungen: selbst, frag bei Gefahr (hält ab Schritt 2 aus P170), ganz überspringen; umschalten jederzeit | S5.1 | Noch nicht geprüft |  |
| K831 | P36 | 6038 | Überspringen ist weder sicherer noch gefährlicher; gefragt auch bei Verletzung, Hilfe oder nicht mehr schaffbarem Plan | S5.1 | Noch nicht geprüft |  |
| K832 | P36 | 6050 | Voreingestellt leichte Touren frag bei Gefahr, sonst selbst spielen | S5.1 | Noch nicht geprüft |  |
| K833 | P36 | 6053 | Danach kurzer Bericht, was war und warum er so entschied | S5.1 | Noch nicht geprüft |  |
| K834 | P39 | 6078 | Nur was im Spiel wirklich ist, steht im Text; man liest nur, was der Kletterer bemerkt | S5.1, S5.2 | Noch nicht geprüft |  |
| K835 | P39 | 6081 | Höchstens vier Sätze je Szene, das Wichtigste zuerst | S5.1 | Noch nicht geprüft |  |
| K836 | P39 | 6083 | Ganze Sätze, kein Satz kurz hintereinander zweimal, Texte auf Englisch | S5.2 | Noch nicht geprüft |  |
| K837 | P39 | 6086 | Auswahl nur, was geht, mit geschätzter Dauer; jede Möglichkeit bedeutet etwas anderes; im Abstieg kein Knopf Umkehren | S5.1 | Noch nicht geprüft |  |
| K838 | §40 | 6089 | Schöne, ruhige und lustige Momente hängen an einer Lage und ändern nur die Stimmung | S5.2 | Noch nicht geprüft |  |
| K839 | §42 | 6096 | Markante Stellen ergänzen den normalen Text mit ein oder zwei Sätzen | S5.2 | Noch nicht geprüft |  |
| K840 | P258 | 6105 | Liste mit allen Lagen (`daten/ereignisliste.json`), Umfang Richtung 1.000 Sätze | S5.2 | Noch nicht geprüft |  |
| K841 | Verirren | 6157 | Verirren nach Orientierung, Sicht, Gelände, Müdigkeit, Kenntnis; nachts 1,42-mal, schnell 1,22-mal | S4.4 | Noch nicht geprüft |  |
| K842 | P118 | 6183 | Lager im Sturm: hinausgehen und sichern oder abwarten | S5.1 | Noch nicht geprüft |  |
| K843 | P124 | 6712 | Zeit fürs Sichern geteilt durch Gefahrwert waghalsig 1,4, vorsichtig 0,77, dazu ehrgeizig, abenteuerlustig, stur; Tempo ebenso | S4.1 | Noch nicht geprüft |  |
| K844 | P124 | 6720 | Bohrhaken nur, wo sonst nichts geht und er weiter will | S4.1 | Noch nicht geprüft |  |
| K845 | P124 | 6723 | Vor gefährlichen Stellen sagt der Vorsteiger Bescheid, wenn er es erkennt: weiter, Haken, anderer Weg, umkehren | S5.1 | Noch nicht geprüft |  |
| K846 | P44 | 7530 | Ziehen +1, Vorderer 4, Zweiter 2 Energie, beide 20 Minuten; nicht im Quergang | S4.1 | Noch nicht geprüft |  |
| K847 | P45 | 7535 | Abklettern: der Schwächere zuerst, der Bessere zuletzt; wer vorgeht, je Stelle neu | S4.1 | Noch nicht geprüft |  |
| K848 | P45 | 7541 | Tempo und Umkehr hängen am Langsameren und Müderen | S4.1 | Noch nicht geprüft |  |
| K849 | P339 | 7352 | Sand: 6 Energie je Stunde, 1,5-mal so lang wie ein guter Weg, fester Wüstenboden wie Geröll oder Weg | FIX | Noch nicht geprüft |  |
| K850 | P337 | 7836 | Haken lässt nur zurück, wer selbst setzt und wo nichts steckt: rund alle 2 m, Verlust je 100 m 5, ab 1970 3, ab 1980 2 | FIX | Noch nicht geprüft |  |
| K851 | P337 | 7839 | Bohrhaken nur die erste Seilschaft an glatten Stellen | FIX | Noch nicht geprüft |  |
| K852 | P337 | 7840 | Reihenfolge: glatte Stellen, Standplätze, schwerste Stellen, Rest | FIX | Noch nicht geprüft |  |
| K853 | P337 | 7842 | Bis 28 Jahre gut, bis 56 angeschlagen (0,6-mal so oft) und mit eigenen Haken ersetzt, älter zählen sie nicht | FIX | Noch nicht geprüft |  |
| K854 | P337 | 7846 | Bohrhaken auf beliebten Routen nach 28 Jahren ersetzt, sonst nur mit Bohrzeug | FIX | Noch nicht geprüft |  |
| K855 | P337 | 7848 | Zahl der Seilschaften aus Andrang, Bekanntheit, Schwierigkeit; echte Zahlen gehen vor; jede Tour im Spiel zählt mit | FIX | Noch nicht geprüft |  |
| K856 | P337 | 7854 | Probe: Nose 1960 6,5 Tage, Salathé 1961 rund 10, 1962 5 Tage | S7.1 | Noch nicht geprüft |  |
| K857 | P338 | 8202 | Durchnässt nach zwei Stunden Regen; trocknen Sonne 5/4/3, Hütte 7,5/6/4,5, Zelt 15/12/9 Stunden bei Überleben 2/5/8, draußen bei Frost oder Regen gar nicht | FIX | Noch nicht geprüft |  |
| K858 | P338 | 8215 | Schneehöhle 60, 85, 100 %; Essen und Gas reichen mit Überleben 5 10 %, mit 8 20 % länger | FIX | Noch nicht geprüft |  |
| K859 | §9.4 | 8353 | Rückweg schätzt jeder beim Gipfelgang selbst, Irrtum wie P68 mit Überleben, Sture halbe Reserve; andere drehen um, der Spieler sieht die Einschätzung | S4.1 | Noch nicht geprüft |  |
| K860 | P54 | 8365 | Verfassung unter 40 ein Viertel länger, unter 20 einen Punkt schlechter, unter 10 will nur runter | S4.1 | Noch nicht geprüft |  |
| K861 | P54 | 8376 | Verlust ist das Produkt aus Grundwert, Nähe, Charakter, Nerven, Erschöpfung, Leiter | S4.1 | Noch nicht geprüft |  |
| K862 | P54 | 8382 | Grundwerte: Tod daneben 30, Tod gehört 15, Rettung gescheitert 15, zurückgelassen 10, fast gestorben 10, schwer verletzt 3,5, selbst 0,5/3/7/14, beinahe abgestürzt 8, gefährliche Stelle 1, Ziel nicht 1,5/5/10, allein 2 je Tag, Sturm 2 je Tag ab dem dritten | S4.1 | Noch nicht geprüft |  |
| K863 | P54 | 8418 | Gut: Ziel 1,5/5/10, zurück 2,5, gerettet 5, Ruhetag 1,7, volles Lager ab fünf 0,5 | S4.1 | Noch nicht geprüft |  |
| K864 | P54 | 8435 | Charakter von 1 aus, zwischen -0,5 und 2, unter 0 wird es ein Plus ohne Nerven und Erschöpfung (Tabelle 6 Zeilen mit Kleinstwerten) | S4.1 | Noch nicht geprüft |  |
| K865 | P54 | 8462 | Volles Lager: gesellig +1, verschlossen und unabhängig je -1 am Tag | S4.1 | Noch nicht geprüft |  |
| K866 | P54 | 8469 | Nähe 0,75/1/1,2/1,45; Nerven 2 1,5, 4 1,2, 5 1, 6 0,84, 8 0,52, 10 0,2; Energie 1/1,05/1,15/1,3/1,5/1,75 | S4.1 | Noch nicht geprüft |  |
| K867 | P54 | 8483 | Leiter 10 % je Punkt über 5, höchstens 45 % | S4.1 | Noch nicht geprüft |  |
| K868 | P54 | 8486 | Trauer höchstens 80, Deckel 100 minus Trauer, sinkt 10 im Monat, verschlossen 15, gesellig 20, ehrgeizig 5 und 10 nach Tour, 25 nach großem Projekt | S4.1 | Noch nicht geprüft |  |
| K869 | P54 | 8503 | Probe 1: 46/74/98, gesellig 0/38/76, gesellig geduldig 20/55/87, verschlossen 96/100/100, unabhängig 100 | S4.1 | Noch nicht geprüft |  |
| K870 | P54 | 8517 | Probe 2: 20/38, abgebrüht 5/23, mitfühlend 30/58 | S4.1 | Noch nicht geprüft |  |
| K871 | P129 | 8540 | Schreck 15 Minuten; Schock eine Stunde, danach runter bis zum Morgen; Panik 1, 2, 3 Stunden | S4.1 | Noch nicht geprüft |  |
| K872 | P129 | 8552 | Reaktion je Anlass und Charakter (Tabelle 5 mal 3), furchtlos erschrickt beim eigenen Beinahe-Absturz nicht | S4.1 | Noch nicht geprüft |  |
| K873 | P129 | 8568 | Schreck und Schock warten, bis nichts Dringendes mehr ist, Panik nicht | S4.1 | Noch nicht geprüft |  |
| K874 | P129 | 8573 | Im Schock Abzüge der mittleren Panik; andere gehen an dem Tag nicht mehr hoch, den eigenen darf man schicken | S4.1 | Noch nicht geprüft |  |
| K875 | P129 | 8578 | In Panik auch für den eigenen kein Weiter nach oben, runter nur geführt oder danach | S4.1 | Noch nicht geprüft |  |
| K876 | P129 | 8584 | Beruhigen halbiert, ab Führung 7 ein Viertel, am sicheren Platz sofort vorbei | S4.1 | Noch nicht geprüft |  |
| K877 | P129 | 8587 | Panik: ab 40 nach Schock 5 % leicht, 20 bis 39 15 % leicht, 10 bis 19 30 % mittel, unter 10 50 % schwer; neigt zu Panik eine Zeile tiefer, ruhig unter Druck nie | S4.1 | Noch nicht geprüft |  |
| K878 | P7 | 8607 | Keine Zielwerte für Gipfel oder Tote | S4.1 | Noch nicht geprüft |  |
| K879 | §13 | 8652 | Gefahren auch ohne Zuschauer, wer zusammen dort ist, erlebt dasselbe, jede Stunde zählt | S4.6 | Noch nicht geprüft |  |
| K880 | §13 | 8631 | Nach einem Tod ist nachvollziehbar, wie es dazu kam | S5.1 | Noch nicht geprüft |  |
| K881 | P13 | 9702 | Funk Handgerät zu Handgerät oder nächstem Lager mit Station, Basislager verständigt Nachbargruppen und Rettung | S4.4 | Noch nicht geprüft |  |
| K882 | P72 | 9716 | Reihenfolge der Hilfe: selbst, Begleitung (einer oder zwei), tragen mit genug Leuten, außen | S4.4 | Noch nicht geprüft |  |
| K883 | P72 | 9728 | Tragen: gehen 1 bis 2 halb; flach 6 halb; Schnee 4 300 m/h; steil 3 150 m/h; über 7.000 m zwei mehr und halb; über 8.000 m nur mit Mithilfe, 50 m/h | S4.4 | Noch nicht geprüft |  |
| K884 | P72 | 9742 | Beispiel Südsattel: 1.500 m, 75 m je Stunde, fünf Leute rund zwei Tage | S4.4 | Noch nicht geprüft |  |
| K885 | P151 | 9747 | Stufen: zu Fuß selber Tag bis Fuß; selten 1 bis 3 Tage; schnell selber Tag am Seil; Bergrettung 6 Leute in 1 bis 3 Stunden, ab 1970 Hubschrauber am Seil | S4.4 | Noch nicht geprüft |  |
| K886 | P151 | 9769 | Region und Jahr, Tabelle 10 Zeilen mal 6 Jahre | S4.4 | Noch nicht geprüft |  |
| K887 | P151, P80 | 9802 | Hubschrauber 4.200 m 1963 bis 7.000 m ab 2010, nur bei Tag, nie bei Sturm, Schneefall, Nebel | S4.4 | Noch nicht geprüft |  |
| K888 | P151 | 9806 | Retter sind ein normales Team mit 40 oder 50 Punkten, Leiter 50 oder 65, können umkehren und verunglücken | S4.4 | Noch nicht geprüft |  |
| K889 | P91 | 10354 | Hobbyleute: 2, 3, 4 mit 25, 45, 30 %; Fähigkeiten halb gleich, je Viertel 1 darunter oder darüber, höchstens 4; ab 3 15 % eine 5, 7 % zwei, 3 % eine 6 | S4.6 | Noch nicht geprüft |  |
| K890 | P91 | 10362 | Schnitt eine 3, höchstens 4,2; jeder Sechste eine 5, jeder Fünfzigste eine 6 | S4.6 | Noch nicht geprüft |  |
| K891 | P91 | 10333 | Hobbyleute gehen nur bekannte Routen, die zu ihrem Können passen | S4.6 | Noch nicht geprüft |  |
| K892 | P93, P116 | 10371 | Genau gerechnet nur im Stück des Spielers und den Nachbarn, sonst Ergebnis je Etappe mit denselben Chancen | S4.6 | Noch nicht geprüft |  |
| K893 | P116 | 10404 | Gemeinsame Uhr je Gebiet, morgens planen, dann nach Uhrzeit, abends steht fest | S4.6 | Noch nicht geprüft |  |
| K894 | P116 | 10412 | Geht etwas schief: wer kann rechtzeitig, merkt es, will helfen; wer hilft, bricht den Plan ab | S4.6 | Noch nicht geprüft |  |
| K895 | P116 | 10421 | Wirkungen: Spur, Seile, Lager benutzbar; ausgelöste Lawine trifft die darunter; mehr Steinschlag durch Kletterer oben; Engstelle wartet; Erstbesteigung dem Ersten | S4.6 | Noch nicht geprüft |  |
| K896 | P116 | 10437 | Hilfe je Notfall: verschüttet nur dabei, Spalte oder schwer ein paar Stunden, vermisst über Tage | S4.6 | Noch nicht geprüft |  |
| K897 | P328, P80 | 10665 | Hobbygruppen am schönen Tag 1963 und 2020: Wallis 31/68, Mont Blanc 25/55, Berner Alpen 19/42, Dolomiten 15/32, Sierra 6/17, Himalaya 0/0 | S4.6 | Noch nicht geprüft |  |
| K898 | P80 | 10689 | Gewicht Bergwert mal Schwere (bis 3 1, 4 0,6, 5 0,2, 6 0,03, darüber 0) mal Zustieg (2 h 1, 4 h 0,5, 8 h 0,2, weiter 0,05) | S4.6 | Noch nicht geprüft |  |
| K899 | P80 | 10696 | Wetter 1,2, 0,55, 0,2, Sturm niemand; nur passende Jahreszeit; über 6.000 m nie | S4.6 | Noch nicht geprüft |  |
| K900 | P166 | 15469 | Firmen: Everest Süd und Nord Frühjahr ab 1995, fertige Seile und Spur bis oben in der Saison | S4.6 | Noch nicht geprüft |  |
| K901 | P166 | 15486 | Teams Süd 2/3/7/12, Nord 2/3/3/3; Kunden 8/8/10/10; ausländische Führer 3/2/1/1; nepalesische 7/8/12/15 (1995, 2000, 2010, 2020) | S4.6 | Noch nicht geprüft |  |
| K902 | P166 | 15503 | Seile und Spur darf jeder benutzen, zählt wie fremde Fixseile; außerhalb der Saison ist der Berg wie immer; Stau an Engstellen | S4.6 | Noch nicht geprüft |  |
| K903 | P94 | 10585 | Schwere Tage: passendes Paar 20 % wächst zusammen, sonst 5 %; Streit 1 %, Gegensatz 6 bis 23 % (Tabelle 10 Zeilen) | S4.7 | Noch nicht geprüft |  |
| K904 | P94 | 10649 | Zusammengewachsen +6 und +9; weiterer Streit derselben zwei auf derselben Tour zählt doppelt | S4.7 | Noch nicht geprüft |  |
| K905 | P130 | 10842 | Vertrauen und Sympathie beginnen bei 50, Vertrauen höchstens 30 über Sympathie; Freund 57/58, enger 67/68, bester 77/78 | S4.7 | Noch nicht geprüft |  |
| K906 | P130 | 10952 | Beziehungstabelle 1: +4/+5, +8/+9, +28/+27, +6/+9, +7/+3, -11/-10, -7/-10, -7/-14, -20/-24, +2/+8, -17/-14, -28/-27 | S4.7 | Noch nicht geprüft |  |
| K907 | P130 | 10983 | Beziehungstabelle 2 (Berg und Camp, 17 Zeilen) | S4.7 | Noch nicht geprüft |  |
| K908 | P130 | 11023 | Ziehen, Last abnehmen, Sauerstoff teilen, Kranke pflegen zählen wie geholfen | S4.4, FIX-5 | Noch nicht geprüft |  |
| K909 | P130 | 11028 | Nur dabei 55 %, nur gehört 30 % und nur, wenn er dem Betroffenen nahesteht | S4.7 | Noch nicht geprüft |  |
| K910 | P298 | 13338 | Einladung: Vertrauen ab 40 und ein Grund | Karriere | Noch nicht geprüft |  |
| K911 | P297 | 18177 | Vertrauensvoll 60, misstrauisch 40 bei Fremden | S4.1 | Noch nicht geprüft |  |
| K912 | P297 | 18188 | Treu: gebrochenes Wort zählt doppelt, bricht einem Freund nie das Wort | S4.2 | Noch nicht geprüft |  |
| K913 | P297 | 18193 | Streitlustig: schwerer Streit zählt für beide anderthalbmal | S4.7 | Noch nicht geprüft |  |
| K914 | P297 | 18204 | Unsicher nach gescheiterter Tour 10 % weniger, bescheiden 10 % weniger, wenn andere zusehen | S4.1 | Noch nicht geprüft |  |
| K915 | P297 | 18207 | Abgebrüht verliert bei Mitfühlenden 5 Sympathie, wenn jemand stirbt | S4.7 | Noch nicht geprüft |  |
| K916 | P297 | 18210 | Stolz entschuldigt sich nur bei engen Freunden, bescheiden immer | S4.7 | Noch nicht geprüft |  |
| K917 | P297 | 18220 | Kein gebrochenes Wort bei Krankheit, Not oder zu großer Gefahr | S4.2 | Noch nicht geprüft |  |
| K918 | P195 | 18358 | Block im Kopf: ohne Flasche 1963 bis 8.517 m, frei VI+, kein Achttausender im Winter, Alpinstil bis 7.760 m; nur Visionäre oder Vertrauen ab 60 zum Leiter; Spieler zählt als visionär | S4.1 | Noch nicht geprüft |  |
| K919 | P305 | 10898 | Können anderer: Spanne 3, nach 1 bis 2 Touren 1, ab 3 genau; stolz +1, bescheiden -1; am Berg zählt das echte | S4.2 | Noch nicht geprüft |  |
| K920 | P170 | 14773 | Ablauf in sieben Schritten; nur Bemerktes wird entschieden | S4.1 | Noch nicht geprüft |  |
| K921 | P170 | 14782 | Neue Stelle nur, wenn schwerer und weniger als 3 Punkte besser; Können Fels/Eis 60, Risiko 40 % | S4.1 | Noch nicht geprüft |  |
| K922 | P170 | 14790 | Gescheitert nach jedem Fehlversuch: noch einmal, anderer vor, rasten, Haken, Umweg, umkehren | S4.1 | Noch nicht geprüft |  |
| K923 | P170 | 14794 | Gefahr voraus: durch, warten, Umweg, umkehren; Risiko 70, Überleben 30 % | S4.1 | Noch nicht geprüft |  |
| K924 | P170 | 14808 | Wetter oder Dunkelheit: weiter, warten, biwakieren, umkehren; je 50 % | S4.1 | Noch nicht geprüft |  |
| K925 | P170 | 14812 | Körper: Energie unter 45 und 25, Kälte, Höhe, Hunger, Verletzung; Überleben 50, Höhe 30, Risiko 20 % | S4.1 | Noch nicht geprüft |  |
| K926 | P170 | 14821 | Ausrüstung kaputt: flicken, ohne weiter, umkehren; Überleben 70, Risiko 30 % | S4.1 | Noch nicht geprüft |  |
| K927 | P170 | 14826 | Verirrt: Weg suchen, warten, zurück; Orientierung 70, Risiko 30 % | S4.1, S4.4 | Noch nicht geprüft |  |
| K928 | P170 | 14829 | Not oder vermisst: Überleben 50, Risiko 30, Nerven 20 % | S4.4 | Noch nicht geprüft |  |
| K929 | P170 | 14839 | Gipfel: gleich runter, kurz, bis eine Stunde; 50/30/20 % | S4.1 | Noch nicht geprüft |  |
| K930 | P170 | 14846 | Abstieg vor jeder schweren Stelle: abklettern, abseilen, leichterer Weg, biwakieren | S4.1 | Noch nicht geprüft |  |
| K931 | P170 | 14850 | Voraus nur mit eigenem Wissen; Stück bis zum nächsten Platz; Umweg höchstens dreimal so lang | S4.1 | Noch nicht geprüft |  |
| K932 | P170 | 14867 | Gefahr: am Berg 8; Chance 0,05/0,3/1/5 % gleich 10/25/45/70; Vorsichtige, Ängstliche, Verantwortungsbewusste +10 ohne Rettung | S4.1 | Noch nicht geprüft |  |
| K933 | P170 | 14876 | Stelle 5,5 je fehlendem Punkt; Fehlversuch 12; Wetter 7/9/16/20 | S4.1 | Noch nicht geprüft |  |
| K934 | P170 | 14883 | Reserve ab 1,5 0, ab 1,25 10, ab 1 25, darunter 40; Rückweg unbekannt 1,6-fache Zeit; Nacht 15 | S4.1 | Noch nicht geprüft |  |
| K935 | P170 | 14893 | Verletzung 4/12/24; Kälte 8/20/36; Höhe 8/16/25; Schlechtester 3/6/11; Vorräte 6 und 5 | S4.1 | Noch nicht geprüft |  |
| K936 | P170 | 14909 | Aufschläge Energie unter 70/45/25/10 4/7/16/26 %, Verfassung unter 65/40/20 2/5/11 %, Verletzung 4/10/30 % | S4.1 | Noch nicht geprüft |  |
| K937 | P170 | 14912 | Optimisten Wetter, Nacht, Rückweg 15 % milder, Pessimisten 15 % schlimmer | S4.1 | Noch nicht geprüft |  |
| K938 | P170 | 14918 | Erkannte Gefahr zählt voll, nicht erkannte gar nicht; erkennt sie einer, wissen es alle | S4.1 | Noch nicht geprüft |  |
| K939 | P170 | 14923 | Grenze 25, 40, 55, 70 | S4.1 | Noch nicht geprüft |  |
| K940 | P170 | 14935 | Mal: waghalsig 1,4, vorsichtig 0,77, ehrgeizig 1,28, ohne Ehrgeiz 0,78 ab großem Projekt, abenteuerlustig 1,3 neu, stur 1,25 ab halber Gehzeit, wetteifernd 1,2 Rivale oder Rekord, stolz 1,1 andere in Sicht; höchstens 95 | S4.1 | Noch nicht geprüft |  |
| K941 | P170 | 14957 | Wille Schritt 1: das Schnellste mindestens 10 unter der Grenze, auch Warten; entschlossen 5, unentschlossen 15 | S4.1 | Noch nicht geprüft |  |
| K942 | P170 | 14960 | Schritt 2 Ungefährlichstes zum Ziel ohne Warten, 3 warten, 4 Ungefährlichstes von allem, erst hier Haken gegen Plan oder Flasche | S4.1 | Noch nicht geprüft |  |
| K943 | P170 | 14966 | Abstieg: kein Umkehren, schnellster wohler Weg, sonst ungefährlichster; Gipfel gleich hinunter | S4.1 | Noch nicht geprüft |  |
| K944 | P170 | 14970 | Ungeduldige warten erst zuletzt, Starre denken an Umweg und Haken erst, wenn der Plan nicht passt | S4.1 | Noch nicht geprüft |  |
| K945 | P170 | 14975 | Niemand freiwillig nach oben im Sturm, schwer verletzt, im Schock, Verfassung unter 10, Reserve unter 0,9, Stelle 3 zu schwer, was er nie macht | S4.1 | Noch nicht geprüft |  |
| K946 | P170 | 14979 | Beinahe-Unfall: Schreck, Verfassung, kennt die Gefahr | S4.1 | Noch nicht geprüft |  |
| K947 | P170 | 14986 | Stimme: Können 42, Führung 22, Wissen 13, Vertrauen 10, Auftrag 20, Freunde 7, Rolle 6 | S4.1 | Noch nicht geprüft |  |
| K948 | P170 | 15008 | Energie unter 50/30/15 82/62/35 %, Verfassung noch einmal | S4.1 | Noch nicht geprüft |  |
| K949 | P170 | 15011 | Führer umstimmen nur mit mehr Gewicht, je Weiterem +5 höchstens 10, stur +10, selbstsicher/kontrollierend/starr +5, gelassen -5, unsicher -10 | S4.1 | Noch nicht geprüft |  |
| K950 | P170 | 15016 | Führer denkt für alle, egoistische und verantwortungslose nur für sich | S4.1 | Noch nicht geprüft |  |
| K951 | P170 | 15019 | Beispiel Anna 84 und 71, Carl 61 | S4.1 | Noch nicht geprüft |  |
| K952 | P170 | 15024 | Mitmachen: Grenze minus Gefahr, Vertrauen 1 je 5, Führung 2 je Punkt, geborener Anführer +5, Auftrag 5/10/0, unsicher +5, selbstsicher -5, unabhängig -5 | S4.1 | Noch nicht geprüft |  |
| K953 | P170 | 15044 | 0 geht mit, bis -10 murrt, bis -20 widerspricht (Konfliktscheue murren), darunter weigert | S4.1 | Noch nicht geprüft |  |
| K954 | P170 | 15055 | Allein weiter nur mindestens 10 unter der Grenze samt Punkten; Teamspieler und Treue nie | S4.1 | Noch nicht geprüft |  |
| K955 | P170, P309 | 15064 | Seilschaften: Fels 2 bis 3 (zu dritt 1,3-mal), Grat 2 bis 4, Gletscher 3 bis 6; einer kann vorsteigen; nach Gelände neu gemischt | S4.2 | Noch nicht geprüft |  |
| K956 | P309 | 15089 | Fixseile: zwei vorn, ab vier zwei Seilschaften im Wechsel, 1,3 gilt nicht; Beispiel 40 kg zu zweit 1,7, zu dritt 1,2, zu viert 1 | S4.2 | Noch nicht geprüft |  |
| K957 | P170 | 15105 | Teilen: Weigerung, Verletzter mit einem oder zweien, Zeit knapp, Hilfe holen durch Schnellste, Weg eine Stunde ansehen | S4.2, S4.4 | Noch nicht geprüft |  |
| K958 | P170 | 15127 | Teilen nur mit Vorsteiger je Teil, Verletzter nie allein außer Hütte oder Lager bis mittel, unter 72, ohne Ödem | S4.4 | Noch nicht geprüft |  |
| K959 | P170 | 15134 | Treffpunkt: 3 Stunden später vermisst; im Lager zwei Meldungen oder ein Tag | S4.4 | Noch nicht geprüft |  |
| K960 | P341 | 15138 | Weigert sich einer und teilen geht nicht, erst suchen, wobei alle mitmachen (Pause, Biwak, Haken), dann umkehren | S4.1 | Noch nicht geprüft |  |
| K961 | P170 | 15144 | Nur der Spieler darf trotzdem allein weiter; kommt der andere nicht sicher hinunter, ist er zurückgelassen | S4.4 | Noch nicht geprüft |  |
| K962 | P342 | 15147 | Alle zwei Wochen rechnet der Leiter nach, ob die Zeit für den Gipfel reicht, sonst kleineres Ziel oder Abbruch | S4.7 | Noch nicht geprüft |  |
| K963 | P170 | 15153 | Zusammenschließen ab 5 Punkten weniger Gefahr, gesellig und Teamspieler 5 weniger, unabhängig 5 mehr; beide müssen wollen | S4.6 | Noch nicht geprüft |  |
| K964 | P170 | 15161 | Nein bei unter 80 % Tempo, Schwächster 2 zu schlecht, Vertrauen unter 30 (misstrauisch 40); langsame vordere lässt vorbei | S4.6 | Noch nicht geprüft |  |
| K965 | P170 | 15169 | Lose oder fest (Seil oder Rettung, Führer mit mehr Gewicht); namenlose nur lose; endet am nächsten Lager | S4.6 | Noch nicht geprüft |  |
| K966 | P285 | 15182 | Konkurrenten nach Ziel; Grundwert 5, Sympathie, Wichtigkeit 0/-5/-12/-20, zu schwer 20, 80 % 15, -10, Rivale -15, Eigenschaften | S4.6 | Noch nicht geprüft |  |
| K967 | P285 | 15238 | Beide Ja: 1/0, 38/4, 81/67, 98/94, 4/1 % | S4.6 | Noch nicht geprüft |  |
| K968 | P286 | 15257 | Ziel weg: anders, eigenes anderes Ziel, Freund oder Spaß ab 60, heim unter 40 | S4.2 | Noch nicht geprüft |  |
| K969 | P170 | 15278 | Aussicht gut, gering bei halbem Weg, keine darunter; Irrtum nach Überleben | S4.4 | Noch nicht geprüft |  |
| K970 | P170 | 15282 | Hilfe: runterbringen, versorgen, rufen; rufen macht jeder | S4.4 | Noch nicht geprüft |  |
| K971 | P170 | 15289 | Grenze: Fremder 50, Bekannter 60, Team 85, Freund 90, eng 100; Projekt -5, Traum -10 bei Fremden; geringe Aussicht -15 und -10 | S4.4 | Noch nicht geprüft |  |
| K972 | P170 | 15300 | Treue und Aufopfernde bis 100 für Eigene, egoistisch und gefühlskalt 0,8; Fremde 1,35, 1,2, 0,65, zusammen 0,5 bis 1,5 | S4.4 | Noch nicht geprüft |  |
| K973 | P170 | 15312 | Keine Aussicht: Eigene bleiben unter halber Grenze, andere gehen, Gehen ist nicht zurückgelassen; der Spieler entscheidet selbst | S4.4 | Noch nicht geprüft |  |
| K974 | P170 | 15318 | Suchen in 4 Stunden: 8 plus 4,5 Orientierung, 2,5 Überleben, 5,5 je Stunde, 12/8/4; Felder 200/160/60/80/40; Wind -5, Schnee -10, Sturm -20; 1,5 bis 94 % | S4.4 | Noch nicht geprüft |  |
| K975 | P170 | 15325 | Verirren: Orientierung 5 5 %, je Punkt weniger ein Drittel mehr, mehr ein Viertel weniger, Nacht 1,42, schnell 1,22; bekannte Route bei guter Sicht nie | S4.4 | Noch nicht geprüft |  |
| K976 | P170 | 15330 | Zurückfinden 18 plus 6,5 Orientierung, 2,5 je Stunde, 3,5 Gegend; 4 bis 96 %; Wind -8, Schnee und Nebel -20, Sturm -30, Nacht -12 | S4.4 | Noch nicht geprüft |  |
| K977 | P170 | 15337 | Halbe Rationen, wenn Vorräte nicht bis einen Tag nach dem geplanten Ende reichen | S4.1 | Noch nicht geprüft |  |
| K978 | P170 | 15338 | Flasche nach Plan (nie, Notfall, Gipfeltag, ab Lager), gegen den Plan nur Schritt 4 | S4.1 | Noch nicht geprüft |  |
| K979 | P170 | 15341 | Atemgerät je Tag 2 % bis 1979, danach 1 %, flicken 10 % je Überleben | S4.4 | Noch nicht geprüft |  |
| K980 | P170 | 15345 | Der Spieler sieht keine Punkte; führt er, ist seine Wahl der Plan; führt er nicht, eine Stimme; er darf alles | S4.1 | Noch nicht geprüft |  |
| K981 | P170 | 15363 | Proben: zehn Lagen mal drei Charaktere | S4.1 | Noch nicht geprüft |  |
| K982 | P170 | 15391 | Everest 8.500 m: 15 Uhr gehen 54 von 100 weiter, mit Schnee und Wind einer, um 11 und 13 Uhr fast alle | S4.1 | Noch nicht geprüft |  |
| K983 | P170 | 15394 | Viererteams bei schlechtem Wetter rund 30 % uneinig; guter Expeditionsführer setzt sich zu 83 % durch, unter Freunden rund 30 %; Trennung 7 und 18 % | S4.1 | Noch nicht geprüft |  |
| K984 | P308 | 16653 | Verschwunden: keine Zeugen und Suche ohne Fund; Todesart verschwunden, letzter Ort, ob oben offen, Wertung nur höchster gesehener Punkt | S4.4 | Noch nicht geprüft |  |
| K985 | P308 | 16665 | Finden bis 20 m 50 %, bis 100 m 20 %, bei Nacht, Nebel, Sturm bis 5 m 20 %; unter Neuschnee nie; weit weg auf der Route 50, daneben 0,5 % | S4.4 | Noch nicht geprüft |  |
| K986 | P308 | 16670 | Erschöpft oder erfroren 90 % auf der Route, abgestürzt 20 %; Lawine und Spalte erst nach 40 bis 90 Jahren | S4.4 | Noch nicht geprüft |  |
| K987 | P308 | 16673 | Beim Finden immer die Ursache, in der Hälfte wie weit; Chronik wird berichtigt | S4.4 | Noch nicht geprüft |  |
| K988 | P317 | 16836 | Bergwert Tabelle 100/100, 50/100, 100/70, 50/70, 25/70, 25/50, 25/40, 10/20, 5/10 | S4.5 | Noch nicht geprüft |  |
| K989 | P127, P332 | 16878 | Stufen dazu: Höhe 1/1/2/3, Gefahr 1/2/3 ab 1/3/6 %, Winter 1 oder 2, mehrere gescheitert 1; je Gruppe höchste; fremde Fixseile eine weniger | S4.5 | Noch nicht geprüft |  |
| K990 | P127 | 16904 | Gefahr gerechnet mit einem, der die Gefahren kennt und ausweicht; ohne Seil zählt der Absturz | S4.5 | Noch nicht geprüft |  |
| K991 | P127 | 16916 | Faktor 0,2/0,5/1/2/3/5/7/10/15/23, weiter mal 1,5 | S4.5 | Noch nicht geprüft |  |
| K992 | P340 | 16940 | Länge: Höhenmeter durch 500, höchstens 1; Beispiele 630, 186, 67, 26 | S4.5 | Noch nicht geprüft |  |
| K993 | P340 | 16955 | Erster auf dem Gipfel bekommt vollen Wert, egal wie kurz | S4.5 | Noch nicht geprüft |  |
| K994 | P340 | 16957 | Routen in der Wand zählen als Route ohne Gipfel, am Ende abseilen; Ende steht vorher fest und muss abseilbar sein; umkehren ist Versuch | S4.3, S4.5 | Noch nicht geprüft |  |
| K995 | P340 | 16968 | Verlängern bringt neue Meter, mindestens die Wiederholung der kurzen; Preis für schwersten Grad nur bis oben | S4.5 | Noch nicht geprüft |  |
| K996 | P340 | 16972 | Teil einer längeren zählt nur die lange; Verbinden ist leichtere Variante | S4.5 | Noch nicht geprüft |  |
| K997 | P340 | 16975 | Andere nehmen kurze Routen, wenn die Wand zu schwer ist oder nur ein Tag bleibt | S4.6 | Noch nicht geprüft |  |
| K998 | P127 | 16979 | Rekorde, Tabelle zehn Zeilen | S4.5 | Noch nicht geprüft |  |
| K999 | P127 | 17003 | Rekorde multiplizieren sich, Berg oder Route nur der höhere; später Winter und Überschreitung 1,1, ohne Sauerstoff 1,5 | S4.5 | Noch nicht geprüft |  |
| K1000 | P318 | 17013 | Achttausender unter 50 Leuten 2, bis 199 1,5, danach keiner; nicht mit Berg- oder Routenrekord; nur 14 Hauptgipfel; zählt Menschen | S4.5 | Noch nicht geprüft |  |
| K1001 | P193 | 17046 | Direttissima 1,5 obendrauf; höchstens ein Zehntel der Wandhöhe Abweichung, ab 300 m, einmal je Wand, höchstens 3 Bohrhaken je 100 m ohne Stände | S4.5 | Noch nicht geprüft |  |
| K1002 | P316 | 17085 | Überschreitung: jeder Gipfel einzeln, Summe, dann 2/1,5/1,1; Lhotse 4.300 plus 5.000 | S4.5 | Noch nicht geprüft |  |
| K1003 | P316 | 17113 | Zählt ab zwei Gipfeln ohne Abstieg ins Lager; einzelner Berg ab 7.000 m, wenn Abstieg höchstens 30 % gleiche Felder | S4.5 | Noch nicht geprüft |  |
| K1004 | P316 | 17122 | Neu, wenn mindestens die Hälfte der Verbindungen neu ist; in den Alpen gelten Nachbarn bis 6 als gemacht | S4.5 | Noch nicht geprüft |  |
| K1005 | P316 | 17138 | Ruhm bei Überschreitung: Berg mal Rekorde summiert, mal 2 oder 1,5 | S4.5 | Noch nicht geprüft |  |
| K1006 | P126 | 17145 | Rang: Belagerung ab 13 Hochträger oder fremde Fixseile, unterstützt 1,05, selbstständig 1,1, Alpinstil 1,25, allein und ohne Seil 1,5; Rang 2 bis 4 erst ab 6.000 m | S4.5 | Noch nicht geprüft |  |
| K1007 | P126 | 17169 | Es zählt, was passiert ist; Rekord für Rang ab 3, nicht an Unbestiegenen; Berg 2/1,5, Route 1,5/1,1 | S4.5 | Noch nicht geprüft |  |
| K1008 | P47 | 17199 | Frei voller Wert, mit Haken Hakenwert, Bohrhaken 4; schwerste Stelle bestimmt die Stufe; ganz frei nur ohne Hochziehen; Fixseile zählen nicht | S4.5 | Noch nicht geprüft |  |
| K1009 | P47 | 17222 | Erste freie Begehung 1,25 im Jahr 1963, je erste freie ab Grad 7 weltweit +0,05, höchstens 2, Berg 0,25 mehr, Sachsen 2 | S4.5 | Noch nicht geprüft |  |
| K1010 | P127 | 17243 | Beispieltabelle rund 25 Rechnungen (20, 70, 200, 210, 420, 500, 2.918, 6.890, 8.438, 17.200, 22.590, 26.050) | S4.5 | Noch nicht geprüft |  |
| K1011 | P189 | 17333 | Anteile 100, 80, 40, 25, 10 %; ohne Chef jeder oben voll; hochgeführter Leiter wie Teilnehmer; beste Rolle | S4.5 | Noch nicht geprüft |  |
| K1012 | P190 | 17390 | Höchster Punkt 3/10/25 %, unter zwei Dritteln nur, wenn schon jemand dran war und man höher kommt; ohne Preise | S4.5 | Noch nicht geprüft |  |
| K1013 | P190 | 17415 | An Achttausendern auch für Winter und ohne Sauerstoff, nur der höchste (550 und 260) | S4.5 | Noch nicht geprüft |  |
| K1014 | P127 | 17424 | Große Preise 40.000, 10.000, 25.000, 15.000, 5.000, 1.500 mit allen Bedingungen | S4.5 | Noch nicht geprüft |  |
| K1015 | P127 | 17470 | Große Wand mindestens 300 m mit Stellen ab 8; Weltgrenze allein, allein im Winter, frei, ab 8, unter 7.000 m; Preise vor 1963 vergeben | S4.5 | Noch nicht geprüft |  |
| K1016 | P191 | 17667 | Ruhm (Berg mal Rekorde plus ein Zehntel Preise) mal Vermarktung, nur Schlagzeile 0,1; ohne Rekord keiner, Drama 2 | S4.5 | Noch nicht geprüft |  |
| K1017 | P191 | 17732 | Erste Frau, erster aus dem Land (Everest, nur Ruhm mal 5) | S4.5 | Noch nicht geprüft |  |
| K1018 | P191 | 17742 | Für tot gehalten und zurück feste 300 | S4.5 | Noch nicht geprüft |  |
| K1019 | P136 | 18623 | Ab 30 % neuen Feldern neue Route, darunter Variante, nichts neu Wiederholung | S4.3 | Noch nicht geprüft |  |
| K1020 | P41 | 19560 | Kein Weg leichter als die leichteste echte Route der Wand | S4.3 | Noch nicht geprüft |  |
| K1021 | P136 | 20054 | Neue Linien folgen einer Form, haben Biwakplätze, nicht leichter als die leichteste echte, nicht ohne Grund unter Seracs; verschiedene Kletterer finden Verschiedenes | S4.3 | Noch nicht geprüft |  |
| K1022 | P174 | 3704 | Drei Pläne: 4, 6, 9 Stunden je Etappe; genommen der mit den meisten Lagern, der höchstens ein Zehntel länger dauert; mutig wenige, vorsichtig ein Viertel mehr Zeit | S4.2 | Noch nicht geprüft |  |
| K1023 | P98 | 3688 | Lager: höchster guter Platz, den der Langsamste mit halber Last in 6 Stunden schafft; unter 60 % bis 9 Stunden; enger Platz oder Stufe; höchstens 16 Stunden am Gipfeltag | S4.2 | Noch nicht geprüft |  |
| K1024 | P174 | 3722 | Everest Tage nach Lagerzahl, Tabelle 4 mal 5 (60/62/80/101/132 und so weiter) | S4.7 | Noch nicht geprüft |  |
| K1025 | P98 | 3736 | Großes Lager ist der letzte gute Platz, bevor Felder ab Wert 3 kommen | S4.2 | Noch nicht geprüft |  |
| K1026 | P99 | 3586 | Wer den Seilschaden merkt: trotzdem, selbst klettern, flicken, umkehren; andere erfahren es über Funk oder im Lager | S4.1 | Noch nicht geprüft |  |
| K1027 | P323 | 20006 | Tour beginnt am Ausgangspunkt, auch umplanen und anderer Berg im Gebiet | S4.3, S4.7 | Noch nicht geprüft |  |
| K1028 | P334 | 20037 | Gewürfeltes Team: niedrigste Stufe, auf der sich die Leute wohlfühlen (P170), höchstens im Land vorn, sonst einer Elite; höchstens 1 unter der schwersten Stelle; Spieler nicht mitgezählt | S4.1 | Noch nicht geprüft |  |
| K1029 | P323 | 20046 | Tour endet am Ausgangspunkt oder wenn alle tot sind, dann Bericht | S5.1 | Noch nicht geprüft |  |
| K1030 | P328 | 20048 | Weitere Teams selbst anlegen, sie entscheiden nach denselben Regeln | S4.6 | Noch nicht geprüft |  |
| K1031 | P325 | 20949 | Tagebuch je Szene: Uhrzeit, Ort, Möglichkeit, Ergebnis und Linie | S5.1 | Noch nicht geprüft |  |
| K1032 | P325 | 20956 | Bericht: Linie, Ausgang, Dauer, Gipfel, Verletzungen und Erfrierungen, Neues | S5.1 | Noch nicht geprüft |  |
| K1033 | P325, P22 | 20975 | Endgültiger Tod: speichern nach jeder Entscheidung, jedem Tag, beim Beenden | S4.8 | Noch nicht geprüft |  |
| K1034 | Abnahme S4b | AUFTRAG_S4 | Verlängern, Preis nur bis oben, Ziellinie beim Losgehen gesetzt, Umplanen ändert sie nicht | S4.5 | Noch nicht geprüft |  |
| K1035 | Abnahme S4b | AUFTRAG_S4 | Bei Überschreitungen zählt die Länge nur für den ersten Gipfel | S4.5 | Noch nicht geprüft |  |
| K1036 | Abnahme S4b | AUFTRAG_S4 | Gelände aus der gröbsten Stufe mit 20 m oder feiner, Klettergärten die feinste | S4.5 | Noch nicht geprüft |  |
| K1037 | Auftrag S4a | AUFTRAG_S4 | Haken bleiben auch beim Sichern stecken (10, 6, 4 %) | S4.1 | Noch nicht geprüft |  |
| K1038 | Auftrag S4a, P98 | AUFTRAG_S4 | Im Seil, in der Hängematte oder im Portaledge übernachten, Fortschritt bleibt | S4.1 | Noch nicht geprüft |  |
| K1039 | Nachtrag S4.4b | AUFTRAG_S4_2 | Nachts rechtzeitig wach 50, leichter Schlaf 60, tiefer 39 %, Lawine und Zelt | S4.4 | Noch nicht geprüft |  |
| K1040 | Nachtrag S4.4b | AUFTRAG_S4_2 | Rückweg zum Ausgangspunkt kostet Zeit und Kraft und ist ein Ereignis | S4.4 | Noch nicht geprüft |  |
| K1041 | Nachtrag S4.4b | AUFTRAG_S4_2 | Fernglas hilft in jeder Suchrunde | S4.4 | Noch nicht geprüft |  |
| K1042 | Nachtrag S4e | AUFTRAG_S4_2 | Gut zusammengearbeitet einmal je Woche ab drei Tagen im selben Trupp | S4.7 | Noch nicht geprüft |  |
| K1043 | Nachtrag S4e | AUFTRAG_S4_2 | Schwere Tage auf jeder Tour | S4.7 | Noch nicht geprüft |  |
| K1044 | Nachtrag S4e | AUFTRAG_S4_2 | In Lagern `RechneTagMitNotfall`, grobe Gruppen werden überfällig und gesucht, Gruppen haben Funk und Medizin | S4.7 | Noch nicht geprüft |  |
| K1045 | Nachtrag S4.6b | AUFTRAG_S4_2 | Losgetretene Steine: Verantwortungslose und Stolze reden sich heraus, andere geben es zu | S4.6 | Noch nicht geprüft |  |
| K1046 | Nachtrag S4.4c | AUFTRAG_S4_2 | Schmerztabletten ab mittel verletzt eine am Tag, Aufputschmittel nur waghalsig mit wenig Energie nah am Ziel, Spieler wählt | S4.4 | Noch nicht geprüft |  |
| K1047 | Nachtrag S4.4c | AUFTRAG_S4_2 | Schneebrille kann mit abreißen, mit Warnung | S4.4 | Noch nicht geprüft |  |
| K1048 | Nachtrag S4.4c | AUFTRAG_S4_2 | Einer rennt davon gibt es nicht mehr | S4.4 | Noch nicht geprüft |  |
| K1049 | Nachtrag S4.4c | AUFTRAG_S4_2 | Last abnehmen: der Stärkste die halbe Last, wenn er ihn mag oder führt, zählt wie geholfen | S4.4 | Noch nicht geprüft |  |
| K1050 | Nachtrag S4d | AUFTRAG_S4_2 | Andere Teams klettern kurze Routen, seilen ab, auch nach Laden | S4.6 | Noch nicht geprüft |  |
| K1051 | FIX K13 | AUFTRAG_FIX | Eisschrauben im weichen Eis 0,6-mal, Blankeis statt Firn -1 | FIX-1 | Noch nicht geprüft |  |
| K1052 | FIX K20 | AUFTRAG_FIX | Essen und Gas mit Überleben 5 10, 8 20, 2 0 % länger | FIX-2 | Noch nicht geprüft |  |
| K1053 | FIX K2 | AUFTRAG_FIX | Allein mit Seil sichert sich selbst und darf mit Haken klettern | FIX-1 | Noch nicht geprüft |  |
| K1054 | FIX K3 | AUFTRAG_FIX | Angepasst an den Ausgangspunkt | FIX-2 | Noch nicht geprüft |  |
| K1055 | FIX K4 | AUFTRAG_FIX | Hochträger als Leute mit vier Stufen, Ausrüstung auf der Packliste | FIX-2 | Noch nicht geprüft |  |
| K1056 | FIX K7, K8 | AUFTRAG_FIX | Gefahren zerstören Lager und Seile ohne Leute; leerer Hang bleibt ruhig bis Neuschnee | FIX-1 | Noch nicht geprüft |  |
| K1057 | S3.7-2 | AUFTRAG_S3 | In brüchigem Fels doppelt so viel Steinschlag, solange jemand darüber klettert | S3.7 | Noch nicht geprüft |  |

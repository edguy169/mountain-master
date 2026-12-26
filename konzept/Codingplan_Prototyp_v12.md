# Mountain Master Coding-Plan Prototyp v12

Dec 21, 2026 · @Pascal

v10 (27.12.2026): Neu ist S7.4, Tour auf Zeit. Die Lücke hat der Auftraggeber beim Spielen gefunden, die Prüfungen nicht. v11: S7.4 braucht eine eigene Zeitschätzung für schnelles Gehen. v12: Zeitschätzung und Nutzung durch die Figuren werden jetzt gebaut (EICHEN-D, Punkt 21). Der Rest von S7.4 kommt mit der nächsten Prototyp-Fassung oder dem World Mode.

## Ziel und Umfang

Der Prototyp ist alles außer dem World Mode (24.12.2026). Man spielt eine einzelne Tour, eine Expedition oder ein Abenteuer, vom ersten bis zum letzten Tag (P78, P135, P323). Er ist fertig, wenn eine Tour in jedem der drei Gebiete und ein Abenteuer von Anfang bis Ende rund laufen. Dann geht er als kostenlose Testversion auf itch.io.

| Drin | Nicht drin |
| --- | --- |
| Start, Single climb (Ort und Zeit, Team, Packliste), New climber in vier Schritten, Expedition, Am Berg mit 3D, Notfall, Bericht | Karriere, Kalender zu Hause, Geld, Urlaub, Genehmigung, Packen zu Hause |
| Drei Gebiete: Yosemite-Tal, Eiger, Mönch und Jungfrau, Everest-Gegend | Alle anderen Karten |
| Expeditionsmodus mit Anmarsch, Tagen im Basislager und Rückmarsch (P78, P119, P120) | Beruf und Alltag |
| Abenteuer ohne Klettern, zuerst der Südpol (P46, P331) | Nichts, alle 21 kommen dazu, sobald ihre Karte da ist |
| Jahr 1963 bis 2020 frei, mit Ausrüstung, Hochträgern und Routenwissen dieses Jahres | Szene, News, Partner, Familie, Vereine, Geldgeber |
| Alles, was man vom Ausgangspunkt aus kann: Linien malen, umplanen, erkunden, Lager bauen, anderen Berg im Gebiet angehen. Dazu Hobbygruppen nach dem Andrang und selbst angelegte Teams (P328) | Große Expeditionen aus der echten Geschichte, außer man legt sie selbst an |
| Ruhm und Ansehen der Tour als Zahl im Bericht | Was die Zahl in einer Karriere auslöst |

Geschrieben wird von Anfang an so, wie es im fertigen Spiel bleibt. Was der Prototyp weglässt, fällt nur in der Auswahl weg, nicht im Kern.

## Technik und Aufbau

Der Aufbau steht in P313 und ist derselbe wie bei All From Nothing. Neu festgelegt wird hier nur, wie die Teile zusammen gebaut und geprüft werden.

| Teil | Womit | Woher es kommt |
| --- | --- | --- |
| Rechenkern | C# mit .NET 10 | Die Programme in verfahren/spiel, übertragen. Ihre Proben müssen in C# dasselbe ergeben |
| Oberfläche | HTML, JavaScript, three.js in WebView2 ab Windows 10 | Die Entwürfe in oberflaeche/ (P304, P325), die 3D-Ansicht in ansicht/, der Zeichner in oberflaeche/gesichter/live/ |
| Daten | JSON aus daten/ und die Dateien der Massive | Liegen schon vor. Der Kern liest sie beim Start, die Oberfläche bekommt nur, was der Kern ihr gibt |
| Werkzeuge | Python und C | Bauen Karten und prüfen Werte, nicht im Spiel |

- **Brücke.** Kern und Oberfläche reden nur über Nachrichten in JSON. Je Seite gibt es eine feste Liste, was der Kern liefert, und Klicks gehen nur als Auswahl zurück (P325).
- **Würfel.** Ein eigener kleiner Würfel, der in Python und C# gleich rechnet (P325). Er kommt als Erstes, weil sonst keine Probe in C# dasselbe ergibt.
- **Spielstand.** Gespeichert wird nach jeder Entscheidung, jedem Tag und beim Beenden, mit dem Stand des Würfels. Jeder Stand kennt seine Version.
- **Tempo.** Jede Probe misst ihre Zeit mit. Grenzen aus P324: Klick 0,2 s, nächste Szene 1 s, Kopf 0,5 s, Gegend laden 5 s, Spielstand laden 10 s.

## Pakete in Reihenfolge

Der Prototyp hat 40 Pakete in neun Strängen. S0 kommt zuerst. Danach laufen S1, S2 und S6 nebeneinander, S3 bis S5 bauen aufeinander auf, S8 sind die Abenteuer, S7 ist die Abnahme und kommt zuletzt. Ein Paket ist so geschnitten, dass ein Auftrag es in einem Lauf fertig bekommt.

| Nr. | Paket | Was es kann | Konzept | Vorlage in verfahren/spiel | Braucht |
| --- | --- | --- | --- | --- | --- |
| S0.1 | Gerüst | Lösung in .NET 10, Fenster mit WebView2, eine leere Seite | P313 | keine | nichts |
| S0.2 | Brücke | Nachrichten in JSON zwischen Kern und Oberfläche, je Seite eine feste Liste. Alle Texte kommen aus Sprachdateien, English und Deutsch umschaltbar | P325 | keine | S0.1 |
| S0.3 | Würfel | Eigener Würfel, gleich in Python und C#. Die Python-Proben werden darauf umgestellt | P325 | alle Proben | S0.1 |
| S0.4 | Daten laden | Alle JSON aus daten/ und ein Massiv einlesen, Fehler beim Start melden | P313 | karten\_probe | S0.1 |
| S0.5 | Spielstand | Speichern und Laden mit Version und Würfelstand, Sicherung vor Update | P313, P325 | keine | S0.3 |
| S0.6 | Probenvergleich und Tempo | Jede Probe läuft in Python und C#, Ergebnis und Zeit werden verglichen | P313, P324 | keine | S0.3 |
| S1.1 | Gelände | Felder, Routen, Orte und Wandnetze eines Massivs im Kern, Nachbarn je Feld | P109, P312 | karte | S0.4 |
| S1.2 | Jahr und Stand der Welt | Ausrüstung, Hochträger und bekannte Routen eines Jahres, was es 1963 schon gab | P323, P140, P163 | erfolge\_bis\_1962 | S1.1 |
| S1.3 | Wetter | Wetter je Tag und Zone, Vorhersage, Tageslicht | P302, P303 | wetter | S0.3 |
| S1.4 | Eigene Karte | Was jeder Kletterer weiß, Spanne und Irrtum je Feld, Fernglas, Wissen lernen | P168, P179, P221 | karte, wissen\_lernen | S1.1 |
| S1.5 | Schnee | Schnee je Klasse, setzen, tauen, weich und hart, Spuren, Neuschnee je Hang. Dazu, was jeder kennt | P58, P101, P335 | keine | S1.3, S1.4 |
| S2.1 | Kletterer | Zehn Fähigkeiten, Talent, Schwerpunkt, 66 Eigenschaften mit Gegensätzen | P206, Kapitel 2 | eigenschaften\_probe | S0.4 |
| S2.2 | Neuer Kletterer | Heimat, Aussehen, Talent mit Punkten, Charakter, Zufall je Schritt | P186, P311 | namen | S2.1 |
| S2.3 | Vorlagen und Zufallsteam | Amateur 4 bis Elite 8, Schwerpunkt auf der Stufe, Rest 2 darunter. Gewürfeltes Team passt zur Route, vorerst nach der schwersten Stelle | P323, P334 | keine | S2.1 |
| S2.4 | Aussehen | Alle Angaben für den Zeichner, Frisuren je Jahrzehnt, Bart und Haare unterwegs, Alter | P310, P314, P325 | gesichter | S2.1 |
| S3.1 | Gehen und Klettern | Gehzeit, Chance an einer Stelle, Abklettern, Tempo, Lasten | P44, P58, P71, P96 | entscheiden, etappen\_probe | S1.1, S2.1 |
| S3.2 | Seil und Sicherung | Sichern, gehaltener Sturz, Fixseile, Abseilen, Seilschaften | P99, P124, P125, P309 | nicht\_allein | S3.1 |
| S3.3 | Körper | Energie, Erholung, Hunger, Kälte, Höhe und Anpassung, Krankheiten | P63, P64, P65 | akklimatisieren\_probe | S3.1, S1.3 |
| S3.4 | Verletzt und versorgt | Verletzungen, Gehen und Klettern damit, Versorgen, Höhenmedizin | P121, P322, P326 | keine | S3.3 |
| S3.5 | Gefahren | Lawine, Serac, Steinschlag, Spalte, Wechte, altes Seil, was man davon sieht | P101 bis P104, P114 | entscheiden | S3.1, S1.4 |
| S3.6 | Lager und Vorräte | Zelt, Biwak, Hängematte, Lager bauen, Planer für Vorräte und Packliste | P66, P69, P98, P140, P182 | packliste, planen\_probe | S3.3 |
| S4.1 | Entscheiden am Berg | Möglichkeiten, Gefahr, Reserve, Grenze, Stimme, Umkehr. Gewürfeltes Team danach auf die Route abstimmen. Tabletten nehmen und was sie mit einem machen | P54, P129, P170, P177, P334 | entscheiden, entscheiden\_probe | S3.1 bis S3.6 |
| S4.2 | Leiten | Plan des Leiters, Gruppen, Seilschaften einteilen, umplanen | P67, P68, P225 | leiten, gruppe\_probe, umplanen\_probe | S4.1 |
| S4.3 | Neue Linien | Linie malen, gezogene Linie zur Kette von Feldern machen und Lücken füllen, schwerste Stellen markieren, Umwege um eine Stelle, Linie selbst finden, Erkundung | P136, P333 | route\_waehlen\_probe | S4.1, S1.4 |
| S4.4 | Notfall | Vermisste suchen, Rettung, Verirren, verschwunden, Heimweg | P178, P192, P308 | verschollen, heimweg\_probe | S4.1 |
| S4.5 | Wert der Tour | Stufe, Rekorde, Überschreitung, Ansehen und Ruhm für den Bericht | P127, P316 bis P318 | ueberschreitung, ansehen\_probe, ruhm\_probe | S4.1 |
| S4.6 | Andere Teams | Hobbygruppen nach dem Andrang von Region, Jahr und Monat, selbst angelegte Teams, alle mit denselben Regeln am Berg. Dazu Firmen am Everest ab 1995 | P80, P93, P116, P328 | am\_selben\_berg\_probe, begegnung\_probe | S4.1, S4.2 |
| S4.7 | Expeditionsmodus | Anmarsch, Tage im Basislager mit allem, was man dort tun kann, Aufträge des Leiters, Arzt, Rasten und Weiterspringen bis etwas passiert, Rückmarsch | P78, P119, P120, P173 | anmarsch\_probe, akklimatisieren\_probe | S4.2 |
| S4.8 | Vergessenes aus der Konzeptprüfung | Hochträger als Leute, zwei Modi beim Speichern, Abnutzung. Schon erledigt in FIX-2 und FIX-3 (24.12.2026), S4e schließt es nur an | P22, P139, P140, P163, P165 | keine | erledigt |
| S5.1 | Szenen | Ablauf am Berg, wann eine Szene kommt, Überspringen, Tagebuch | P303, P325 | keine | S4.1 |
| S5.2 | Texte | Ereignisse am Berg auf Englisch, die Bausteine aus Kapitel 4 | A13, A49 | keine | S5.1 |
| S6.1 | Seiten vor der Tour | Start, Single climb, Team mit weiteren Teams, New climber, Packliste, Menü und Einstellungen nach den Entwürfen | P323, P325 | Entwürfe | S0.2 |
| S6.2 | Seiten auf Tour | Expedition, Am Berg, Notfall, Bericht | P303, P304, P325 | Entwürfe | S0.2 |
| S6.3 | 3D-Ansicht im Spiel | ansicht/ an die Brücke hängen, Werte je Feld vom Kern, Bauliste aus STAND.md, Linie mit gedrückter Maustaste ziehen | P106, P107, P325, P333 | ansicht/app.js | S0.2, S1.1 |
| S8.1 | Abenteuer im Kern | Reliefkarte und Route laden, Tagesstrecke nach Boden, Vorräte ziehen oder tragen, Nachschub nach Jahr, Gefahren je Abschnitt, Umkehren, Erster und Rekorde | P46, P96, P331 | keine | S4.1 |
| S8.2 | Abenteuer auf den Seiten | Auswahl vor der Tour, Reliefkarte mit Route, Tagesziel und eigener Position, Szenen und Bericht | P304, P331 | verfahren/landschaft/suedpol | S8.1, S6.2 |
| S8.3 | Karten der Abenteuer | Südpol ist fertig, die anderen 20 mit demselben Programm | P331 | verfahren/landschaft/suedpol | nichts |
| RED 2 | Zwei Prüfungen für S4 und S5 | RED-C sucht Fehler im Code und verdreht wieder Stellen, RED-K vergleicht jede Regel im Konzept mit dem Code, auch die 41 offenen Regeln der ersten Runde. Danach FIX | alle | keine | S4, S5.1 |
| S7.1 | Probetouren | Je Gebiet eine Tour von unten bis oben, dazu feste Szenarien für jede Regel | P135 | alle | alles |
| S7.2 | Paket für itch.io | Installer, Einstellungen, Beenden, Testversion | P313, P324 | keine | S7.1 |
| S7.3 | Deutsche Texte | Alle Texte auf Deutsch, wenn die englischen nach den Probetouren feststehen | P330 | keine | S7.1 |
| S7.4 | Tour auf Zeit (Speed) | Im Single Climb wählbar. Die Uhr läuft sichtbar mit, man sieht die bisherige Bestzeit und wie man dagegen liegt, eine neue Bestzeit steht im Bericht und in der Chronik. Wertung für Bestzeiten gibt es im Kern schon, es fehlt die Wahl und alles, was der Spieler davon sieht. Dazu eine eigene Zeitschätzung, wie schnell man wohin kommt (leichtes Gepäck, schnelle Gangart, wenig Rast, gleichzeitiges Klettern), denn die heutige Schätzung des Leiters rechnet immer mit zwei gewöhnlichen Leuten in üblicher Gangart. Freigegeben ist nur Zeitschätzung und Nutzung durch die Figuren (EICHEN-D, Punkt 21), alles Sichtbare noch nicht | P38, P96, P97, Ablauf einer Tour | keine | nächste Version |

Die Seiten in S6 werden zuerst mit festen Beispielwerten gebaut und hängen sich an den Kern, sobald das passende Paket fertig ist.

## Tests und Abnahme

Ein Paket ist fertig, wenn seine Proben in C# dasselbe ergeben wie in Python und kein Test länger als 20 Minuten braucht. Ein Test, der länger läuft, ist allein deshalb rot und wird umgebaut.

| Was | Wie | Wann |
| --- | --- | --- |
| Probe je Paket | Gleicher Würfel, gleiche Eingaben, gleiches Ergebnis wie die Python-Vorlage | Bei jedem Paket, nur seine eigenen Proben |
| Feste Szenarien | Feste Welt, feste Leute, feste Lage, z. B. Sturm auf 8.300 m mit einem Verletzten. Prüfen eine Regel, nicht den Zufall | Ab S3, jede Regel mindestens eins |
| Tempo | Zeit je Szene und je Spieltag wird bei jedem Test mitgeschrieben, Grenzen aus P324 | Immer, rot wenn über der Grenze |
| Gesamtlauf | Alle Proben einmal | Höchstens einmal am Ende eines Strangs |
| Probetouren | The Nose 1975, Eiger-Nordwand 1966, Everest Südsattel 1963, jeweils mit erstelltem und mit gewürfeltem Team, dazu der Südpol 1989 | S7.1 |
| Dateizugriffe | Zählt, wie oft das Spiel während einer Spielwoche und während einer Szene Dateien liest oder schreibt | Immer, rot bei jedem Zugriff außer Speichern und Laden einer neuen Gegend |
| Alte gegen junge Woche | Dieselbe Spielwoche einmal kurz nach dem Start und einmal aus einem Spielstand nach rund 30 Spieljahren. Den alten Spielstand einmal erzeugen und danach wiederverwenden | Ab S2 bei jedem Paket, rot wenn die alte Woche langsamer ist |
| Spielstand und Arbeitsspeicher | Größe des Spielstands und Arbeitsspeicher nach 1, 10 und 30 Spieljahren | Ab S2 bei jedem Paket, rot wenn etwas schneller wächst als die Zahl der Leute |
| Windows | Bauen und Starten auf dem PC des Entwicklers | Wenn es im Fenster etwas zu sehen gibt, also am Ende von S6 und S7 |

GitHub Actions gibt es nicht, sie kosten Geld. Echte Fehler werden sofort behoben und nicht in einen späteren Strang geschoben.

## Tempo und Speicher von Anfang an

Ein Spiel wird nicht am Ende schnell gemacht, sondern bleibt es von Anfang an. Die Regeln stehen im Konzept (P117, P145, P324), dazu kommen die Erfahrungen aus einem früheren Projekt, wo zu spät gemessen wurde.

- **Einmal lesen.** Die Dateien aus daten/ werden beim Start einmal gelesen, eine Gegend einmal beim Betreten. Danach arbeitet das Spiel nur im Speicher. Während einer Spielwoche oder einer Szene liest und schreibt es keine Datei.
- **Schreiben nur beim Speichern.** Nichts wird zwischendurch auf die Platte geschrieben, auch kein Protokoll je Schritt. Beim Speichern wird der Stand einmal geschrieben.
- **Alte Jahre kosten nichts.** Woche 2.000 ist so schnell wie Woche 2. Mehr Zeit darf nur durch mehr Leute entstehen, und nur im selben Verhältnis (P117).
- **Nur speichern, was später gebraucht wird.** Beim Spieler der Verlauf, bei allen anderen nur der aktuelle Stand (P145). Ein Verlaufswert kommt nur in den Spielstand, wenn das Spiel ihn später wirklich ausliest.
- **Kein Suchen in langen Listen in Schleifen.** Was oft gebraucht wird, liegt einmal nachgeschlagen bereit, zum Beispiel die Nachbarn eines Felds oder die Leute an einem Berg.
- **Messen statt hoffen.** Die Tests oben laufen bei jedem Paket mit. Rot heißt sofort umbauen, nicht später.

## Arbeitsweise

Jeder Strang läuft in einem eigenen Chat mit dem Repo, Schritt für Schritt wie beim Kartenbau. Dieser Chat schreibt die Aufträge, prüft die Ergebnisse gegen das Konzept und gibt den nächsten Schritt frei.

| Welle | Stränge gleichzeitig | Warum so |
| --- | --- | --- |
| 1 | S0 | Alles andere baut auf Gerüst, Brücke und Würfel auf |
| 2 | S1, S2, S6 | Getrennte Ordner, keine Konflikte. S6 baut die Seiten mit festen Beispielwerten |
| 3 | S3, dazu S6 weiter | S3 braucht Gelände und Kletterer |
| 4 | S4, dazu S5.2 Texte | Die Texte hängen nur an der Liste der Ereignisse, nicht am Code |
| 5 | S5.1, S8, S6 an den Kern hängen | Erst jetzt gibt es echte Szenen |
| 6 | S7 | Probetouren und Paket |

- **Ordner.** Der Kern liegt in spiel/kern/, je Strang ein Unterordner. Die Oberfläche in spiel/oberflaeche/. Die Python-Vorlagen bleiben, wo sie sind.
- **Fertig heißt** Proben gleich, Tempo unter der Grenze, keine Dateizugriffe während des Spielens, Spielstand und Speicher wachsen nicht mit der Spieldauer, Bericht in STAND.md, alles auf GitHub. Erst dann gibt es den nächsten Auftrag.
- **Windows.** Am Ende von S6 und S7 bekommt der Entwickler eine Datei zum Doppelklicken, die baut, startet und das Ergebnis in eine Textdatei schreibt.
- **Kartenbau und Recherche** laufen in ihren Chats weiter. Der Prototyp nimmt zuerst Yosemite, dann Eiger, Everest kommt zuletzt dazu.

## Was noch fehlt oder riskant ist

Ein Punkt braucht noch eine Entscheidung, die Größe der Karten. Der Rest ist Arbeit, die im Plan schon ihren Platz hat.

| Punkt | Was | Vorschlag |
| --- | --- | --- |
| Größe der Karten | Yosemite 37 MB, Eiger rund 300 MB, Everest geschätzt rund 330 MB, zusammen rund 670 MB für die Testversion | Vor dem Bau der Everest-Gegend ein Ziel für alle Karten festlegen und das Verfahren darauf umbauen |
| Everest-Karte | Noch nicht gebaut, die Recherche läuft | Der Prototyp wird mit Yosemite und Eiger gebaut, Everest kommt in S7 dazu |
| Regeln für Abenteuer | Das Konzept nennt Tempo und Vorräte nur grob, feste Werte fehlen (A28) | Kommen vor S8.1 ins Konzept v449, Eichen später |
| Englische Texte | Die Liste der Ereignisse beginnt erst bei P230, die Ereignisse am Berg fehlen noch (A49) | Als eigener Schreibauftrag in Welle 4, nur was am Berg passiert |
| Proben umstellen | Die Python-Proben würfeln mit dem Zufall von Python | Nur die rund 25 Proben, die der Prototyp braucht, in S0.3 umstellen, den Rest später |
| Zeichner der Gesichter | Teile davon liegen noch außerhalb des Repos | In S2.4 ins Repo holen und die Pfade umstellen |
| Startwerte | Fast alle Zahlen sind Startwerte | Die Probetouren in S7.1 sind der erste Eichlauf. Was auffällt, kommt als Befund zurück ins Konzept |

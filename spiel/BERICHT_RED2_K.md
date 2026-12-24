# Bericht RED-K, Runde 2, Konzept gegen Code

Stand 24.12.2026. Geprüft ist der Stand `b38cdf39` gegen das Konzept v450 und die Entscheidungen aus den Abnahmen. Erst kamen alle Regeln für S4 und S5 in die Liste, danach wurde der Code geöffnet. Alle Regeln mit Beleg stehen in `spiel/RED_K_LISTE.md`, die Nummern mit K meinen diese Liste.

## Kurz

Die Tabellen sitzen. Gefahr, Mut, Stimmen, Verfassung, Panik, Umkehrzeit, Vertrauen, Rettung und der Wert einer Tour geben fast überall genau die Zahlen aus dem Konzept. Die Fehler liegen dort, wo das Ergebnis weitergereicht wird. Eine Regel ist gerechnet, aber niemand fragt sie, oder der Text weiß nicht, wen er meint.

**2 Funde der Schwere A, 8 der Schwere B, 28 der Schwere C.**

A heißt Absturz oder klar falsches Ergebnis, B heißt eine Regel fehlt oder rechnet anders, C ist eine Kleinigkeit.

| Ergebnis | Neue Regeln für S4 und S5 (410) | Alte Liste, Stand jetzt (647) |
|---|---|---|
| Stimmt | 346 | 542 |
| Halb | 23 | 5 |
| Falsch | 5 | 4 |
| Fehlt | 10 | 4 |
| Vergessen | 0 | 1 |
| Widerspruch | 0 | 1 |
| Offen | 14 | 37 |
| Kommt noch | 12 | 53 |

Von den neuen Regeln sind 73 mit eigenen Programmen nachgerechnet. Die übrigen auf „Stimmt“ sind im Code gelesen und mit den Zahlen im Konzept verglichen, das steht je Zeile dabei. „Offen“ heißt nicht nachgerechnet.

## Schwere A

1. **Am Everest erzählt das Spiel dem Spieler, was andere getan haben** (K834, P39). „You reach Camp 4“ steht da, obwohl der eigene Kletterer im Basislager sitzt. In 13 Expeditionen (12 Kletterer, 20 Hochträger, Saat 0, 4, 8 bis 48) war er bei 531 von 574 erzählten Ankünften nicht dabei. Auch „You are up, and you can see everything there is“ kam zweimal, und beide Male war er nicht oben. Beispiel Saat 12, 26. Mai: Oben waren Nummer 1 und 11, der Spieler ist Nummer 2 und in Lager 0. Dasselbe gilt für neue Lager, Lasten, Fernglas, Flicken und zerrissene Zelte („It is snowing on your sleeping bags“). Soll: Man liest nur, was der eigene Kletterer tut oder bemerkt. Stelle: `kern/Szenen/Lagerszenen.cs` Zeile 25. Dort wird nur `Bemerkt` geprüft, das ist in der Expedition immer leer. Wer dabei war, steht in `Dazu`. Lagerereignisse wie Zelt und Fernglas brauchen dazu noch die Leute am Ort.
2. **Am Everest gibt es keine Erstbesteigung mehr zu holen** (K151, P215). 1963 gelten alle 143 Gipfel der Karte als bestiegen. Soll: Im Himalaya sind sie unbestiegen, wenn nichts anderes bekannt ist. Zwei Ursachen.
   - 126 Nebengipfel zählen als erschlossenes Gebirge wie in den Alpen, auch der Changtse. Sie stehen inzwischen mit eigener Kennung `NEBEN_…` in der Massivliste, geprüft wird aber, ob die Kennung mit `OBJ_HIMALAYA` beginnt. Stelle: `kern/Wert/Wertregeln.cs` Zeile 168. In Alaska ist es genauso, dort sind es 123.
   - Lhotse Shar (echt 1970), Lhotse Middle (echt 2001), Taboche, Cholatse und Lobuche East gelten als bestiegen, weil ihr üblicher Abstieg in der Karte kein Jahr hat. Eine Route ohne Jahr zählt als oft gemacht. Stelle: `kern/Wert/Rekordbuch.cs`, `Aus`, Zeilen um 82.
   - Folge: Wer dort als Erster steht, bekommt für den Berg mal 1 statt mal 5.

## Schwere B, das Wichtigste zuerst

1. **Der Umweg sieht viel kürzer aus, als er ist** (K837, P39, P170). Beim Weitergehen rechnet das Spiel die Nächte mit, beim Umweg nicht. Eiger Saat 3 um 17:30 Uhr: „Go on, about 4 days to the top“, daneben „Go around it, about 9 hours to the top“. In 50 Touren am Eiger war der Umweg 102 von 111 Mal mit weniger als der halben Zeit angegeben. Nachdem er gewählt war, stand in 43 von 47 Fällen gleich darauf wieder viel mehr da. Es trifft auch die Entscheidung, denn die Kletterer nehmen das Schnellste, bei dem sie sich wohlfühlen. Am Eiger rieten sie 50 Mal dazu. Stelle: `kern/Entscheiden/BergtourEntscheiden.cs` Zeile 163, für den Abstieg Zeile 168. Das ist nicht dasselbe wie die Frage 2 in `BERICHT_S5a.md`.
2. **In Panik darf der Spieler weiter nach oben** (K875, P129). Soll: Auch der eigene Kletterer kann in Panik nicht weiter, hinunter geht es nur geführt oder danach. Nachgestellt am Eiger, zehn Touren, Panik schwer für drei Stunden. In allen zehn stand „Weiter“ zur Wahl, und er kletterte ein bis zwei Stellen höher. Stelle: `BergtourEntscheiden.cs`, die Frage an den Spieler kennt keine Sperre.
3. **Nach dem Hochziehen bleibt der Schalter Frei an** (K656, K084, P126). Soll: Wer sich einmal hochzieht, für den ist frei für den Rest der Tour vorbei, eine zweite Frage gibt es nicht. The Nose, zwölf Touren frei geplant, elfmal hochgezogen. Danach kam Haken noch 45 Mal, jedes Mal wieder als Stilbruch. Die anderen nehmen Haken deshalb weiter nur als letztes Mittel. Stelle: `Berggruppe.Frei` lässt sich nach dem Start nicht ändern.
4. **Wer vor 6 Uhr losgeht, ist um 6 Uhr hungrig** (K977, P170). Um 6 Uhr wird der Tag davor abgerechnet, an dem es die Tour noch nicht gab. Eiger Saat 4, Start 3:00 Uhr: Um 6:01 Uhr fehlt fast eine halbe Ration, es gibt halbe Rationen und Hunger, und in Saat 3 dazu „Kairat is getting thin in the face“. Halbe Rationen vor 8 Uhr am ersten Morgen kamen in 21 von 50 Touren am Eiger. Start 7:00 Uhr in Wadi Rum: Nach sieben Stunden fehlt nichts. Stelle: `kern/Entscheiden/Bergtour.cs` Zeile 68.
5. **Rollen im Team fehlen** (K661, K662, K660, K088, P171, P120). Kletterchef, Seilchef, Materialchef, Verbindung und Stellvertreter gibt es nirgends, nur den Arzt. Damit bekommt auch niemand die 6 Punkte Gewicht für die passende Rolle, und niemand rückt nach. Stelle: `BergtourEntscheiden.cs` Zeile 249 gibt immer keine Rolle weiter.
6. **Rivale, Rekord und Zuschauer wirken nie** (K940, K914, P170, P297). Wetteifernd 1,2-mal, stolz 1,1-mal und bescheiden 0,9-mal sind gerechnet, aber niemand sagt, wann es gilt. Dasselbe bei Unsicheren nach einer gescheiterten Tour. In der Expedition fehlt auch das 1,3 der Abenteuerlustigen auf neuen Routen. Stelle: `Bergtour.Rivale`, `Bergtour.Zuschauer` und `NachScheitern` setzt nur das Laden, `ExpeditionTag.cs` um Zeile 189.
7. **Keine Rettung macht niemanden vorsichtiger** (K932, P151, P170). Vorsichtige, Ängstliche und Verantwortungsbewusste sollen 10 Punkte dazurechnen, wo keine Rettung kommt. Mit der Hand eingesetzt rechnet es richtig (18 statt 8), im Spiel setzt es niemand. Stelle: `Moeglichkeit.KeineRettung`.
8. **Die Flasche muss nur bis zum nächsten Platz reichen** (K934, P170). Soll: bis zum Ziel und zurück zum nächsten sicheren Platz. Wer noch 4 Stunden Sauerstoff hat und je 2 Stunden hin und zurück braucht, hat nach dem Konzept eine Reserve von 1, das sind 25 Punkte. Im Code ist es 2 und damit nichts. Aus dem Code gelesen, nicht an einer Tour nachgestellt. Stelle: `BergtourEntscheiden.cs` um Zeile 107.

## Schwere C

**Texte**

1. **Zahl der Leute** (K840). Zu zweit steht 163 Mal „Everybody“ oder „the others“, etwa „you can feel how relieved the others are“. Zu dritt und zu viert sagt jemand 19 Mal „both“, etwa „But we'll both be here in the morning“. Die Bedingungen kennen nur allein oder Gruppe. Fassungen: `einstieg_10`, `neue_stelle_5`, `umkehr_10`, `wird_dunkel_8`, `abstieg_lang_9`, `nacht_8`, `will_biwakieren_6`, `will_biwakieren_8`, `muede_17`.
2. **Alte Sätze als neue Rede.** 83 von 969 wörtlichen Sätzen sind mehr als eine halbe Stunde alt und stehen trotzdem über der Auswahl. Eiger Saat 3, Szene 9: Kairat sagt „Let's go down“ und gleich danach „Your mountain, your idea. Go on“, der zweite Satz ist anderthalb Stunden alt. Stelle: `Szenenfolge.Baue`.
3. **Falscher Ort im Kopf.** Am Eiger kommt „The Swallow's Nest. You could stay here“ 37 Mal, wenn sie schon 33 m höher am Stollenloch stehen. Der Kopf nennt das Stollenloch.
4. **Deutsche Namen im englischen Text** (K836). „Südsattel“ und „Basislager Süd im Khumbu“ stehen in 384 von 2.074 Szenen am Everest. Die Karte fehlt in `daten/namen_am_berg.json`.
5. **Sätze, die nicht zu Ort und Zeit passen.** „Everything is loud and green“ 16 Mal in der Wüste von Wadi Rum (`zurueck_3`). „These days are short. It is hardly afternoon“ im Juni um 18 Uhr (`wird_dunkel_10`). „In the hammock … evening“ und „You will spend the night“ in 31 von 65 Fällen, wenn das Biwak bei Tag anfängt.

**Am Berg**

6. Nebel mit Wind zählt 9 statt 16 Punkte (K933, `Vorausschau.Grob`).
7. Auf Grat und Firnhang gehen fünf oder sechs an einem Seil statt zwei bis vier (K955, `BergtourGehen.cs` Zeile 21, nachgestellt an der Westflanke).
8. Auf dem Gipfel kann man nicht kurz oder bis zu einer Stunde bleiben (K929).
9. Beinahe gestorben kostet die anderen keine Verfassung, im Konzept 10 (K862).
10. Treu beim festen Partner 0,25 wird nie benutzt (K864).
11. Im vollen Lager bekommen Gesellige 1,0 statt 1,5 am Tag, Verschlossene 0 statt minus 0,5 (K865).
12. Vermisste werden immer mit 80 % gesucht, als sei ihr Plan bekannt. „Heute gesehen“ und „nur die Richtung“ gibt es nicht (K823).
13. Dass weit entfernte Teams einen Toten finden, ruft niemand auf (K985, `Verschollene.FernVorbei`).
14. Der Bote aus dem Dorf holt die Expedition nie ein (K793, `Heimwegregeln.BoteErreicht`).

**Expedition**

15. Beim Gipfelgang kann ein Treuer dem Leiter das Wort brechen, auch wenn der sein Freund ist (K757, `ExpeditionTag.cs` Zeile 188). Auf einer Tour stimmt es.
16. Nur der Gipfeltag beginnt nachts. Alle anderen Etappen starten um 7 Uhr, auch durch den Eisbruch, im Konzept 3:30 Uhr (K738). An der Gefahr ändert das heute nichts, das Eis fällt dort rund um die Uhr gleich oft.
17. Die Regel für die Zahl der Flaschen (18, 21, 25) stimmt, aber niemand benutzt sie (K736).
18. Wer knappe Flaschen zuerst bekommt, ist nicht geregelt (K737).
19. Die Regel fürs Depot benutzt niemand (K742).
20. Aufgaben je Tag und Abgeben benutzt niemand (K745).
21. Nach einem Todesfall machen auch enge Freunde nur drei statt fünf Tage Pause (K769).
22. Im Sturm wird das Zelt von selbst gesichert, der Spieler wird nicht gefragt (K842).

**Menschen**

23. Vertrauensvoll beginnt bei Fremden nicht bei 60, misstrauisch nicht bei 40 (K911).
24. Ein gebrochenes Wort zählt bei treuen Leuten nicht doppelt (K912).
25. Abgebrühte verlieren nach einem Todesfall nichts bei den Mitfühlenden (K915).
26. Stolze und Bescheidene entschuldigen sich im Lager wie alle, die Regel gilt nur bei losgetretenen Steinen (K916).
27. Den Block im Kopf vor dem, was 1963 als unmöglich galt, gibt es nicht (K918, P195).
28. Das Können anderer sieht man nie als Spanne (K919, P305), `daten/kennen.json` liest niemand.

Umplanen und Einigen vor der Tour (K666 bis K675) sind fertig gerechnet, aber noch nirgends angeschlossen. Das zählt nicht als Fund und steht auf „Kommt noch“. Es gehört in den Auftrag für S6.4.

## Vermutungen, nicht als Fund gezählt

- Beim Anpassen am Everest werden in einer eigenen Rechnung mehr krank als im Konzept (Höhe 4 nach drei Runden 33 statt 21 %). Die Rechnung bildet den Plan nur grob nach.
- Acht gleich schwere Stellen ohne Seil sind in Grad 4 und 5 in einer einfachen Rechnung nur halb so tödlich wie in der Tabelle.
- Der Führer sucht nur einmal neu, wenn sein Plan für einen aus der Gruppe nicht geht. Der zweite Plan könnte wieder nicht gehen.
- „Rush through“ dauert auf den Knöpfen am Eiger manchmal länger als „Go on“.

## Die ganzen Touren

200 Touren, je 50 an Eiger (Heckmair), Yosemite (Nose), Wadi Rum und Everest, mit einem bis vier Leuten, passenden und zu schwachen Teams, jede vierte mit anderen Teams am Berg. Am Everest 50 Expeditionen in vier Größen. Kein Absturz, keine Tour blieb hängen, nie mehr als vier Sätze in einer Szene. Kein Satz kam wieder, bevor 14 andere dazwischen waren. Gelesen wurden alle Fassungen, die vorkamen, mit Zahl der Leute, Tageszeit, Richtung und Gelände daneben. Selten vorkommende Fassungen hat niemand gesehen.

Die Zeiten beim Weitergehen passen gut. An der Nose sagte die erste Schätzung meist drei Tage, echt waren es 51 bis 84 Stunden.

## Die 41 offenen Regeln aus Runde 1

12 sind jetzt geprüft und stimmen (K010, K033, K034, K035, K036, K076, K225, K574, K576, K633, K634, K637). Eine ist falsch (K151, Fund A2). 28 bleiben offen (K040, K113, K150, K196, K258, K259, K325, K373, K374, K377, K379, K398, K407, K421, K427, K524, K542, K567, K571, K572, K573, K575, K600, K609, K615, K627, K641, K647). Meist sind es Werte, die der Kartenbau festlegt, oder sie brauchen Windows. Einige sind nur gelesen, dabei fiel nichts auf.

Dazu alle Funde aus Runde 1, die FIX behoben haben will. Die alten Prüfprogramme liefen noch einmal am neuen Stand. Windschutz, Schrauben im weichen Eis, kaputter Spielstand, junge Sherpas, Risikoeinschätzung, Essen und Trocknen sind nachgerechnet richtig. Der Rest ist im Code nachgelesen.

Die Entscheidungen aus den Abnahmen (K1034 bis K1057) und P337 bis P343 sind eingebaut. Ohne eigene Rechnung geprüft sind dabei die Haken (P337), nur gelesen.

## Was nicht geprüft wurde

- Oberfläche (S6.4), Abenteuer (S8), alles unter Windows.
- Proben über viele Läufe: wie oft Gruppen uneinig sind, wie viele am Everest auf 8.500 m umkehren, die Dauer der Expeditionen je Teamgröße. Dass es am Everest länger dauert als geplant, steht schon als T3 in `spiel/EICHEN.md`.
- Werte, die fest in der Karte stehen, etwa Grade, Spalten und wie oft ein Serac bricht.
- Deutsche Fassungen der Sätze (S7.3).

## Womit geprüft wurde

Eigene Programme gegen den Kern, außerhalb des Projekts. Touren gebaut wie mit `kern.tests szenen`, der Spieler wählt immer, was sein Kletterer rät. Geändert wurde nichts am Code. Den Bericht von RED-C Runde 2 habe ich nicht gelesen.

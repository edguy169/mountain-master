# Prüfer 8 (Worte und Zahlen), World Mode, Kern

Abgegeben. Stand des Programms: Zweig redwm, 8dc079f0. Am Spiel ist nichts geändert.

## Für den Auftraggeber

**Geprüft:** alles rund um die Karriere im World Mode: was das Spiel dir sagt, welche Zahlen es nennt und ob es sich an das Konzept hält. Der Berg selbst nicht.

**Ergebnis:** 33 Fehler. 19 davon spürt man deutlich, 14 sind klein. Dazu 10 Verdachtsfälle, die ich nicht vorführen konnte.

**1. Das Spiel schweigt, wo du etwas wissen müsstest**
- Deine geplante Fahrt fällt aus und keiner sagt es (F19).
- Jemand springt ab oder der Leiter wechselt, ohne ein Wort (F20).
- Du lädst jemanden zu einer Tour ein und bekommst keine Antwort (F21).
- Du hast einen Herzinfarkt und liest nur, dass dein Konto leer ist (F22).
- Wer das Anhalten bei Einladungen abschaltet, erfährt die Antworten gar nicht mehr (F31).

**2. Regeln aus dem Konzept wirken nicht**
- Im Krieg kommt trotzdem der Hubschrauber, und zu Hause stört der Krieg niemanden (F28, F29).
- Verschollene werden nie gefunden (F30).
- Bei der Versicherung schwindeln hat keine Folgen (F32).
- Eine Genehmigung läuft nie ab (F25).
- Am Kilimandscharo zahlt man nie, am kleinen Yala Peak dagegen wie für einen großen Berg (F23, F24).

**3. Falscher Start**
- Sechs Expeditionen von 1963 gehen eine andere Route als vorgesehen. Die Deutschen am Nanga Parbat stehen auf dem Normalweg statt in der Rupalflanke (F33).

**4. Falsche Angaben**
- Angezeigt werden 5 Jahre Sperre, es werden 10 (F12).
- Die Frachtpreise passen nicht zu dem, was abgebucht wird (F13).
- „Kein Geld da“, obwohl nur das Team voll ist (F6).
- Ein Buch wird angemahnt, das es nicht gibt (F16).
- Auf einem Antwortknopf steht „{wer}“ statt eines Namens (F10).
- Du wählst „Strafe zahlen“, hast das Geld nicht, und nichts passiert (F3).

**Die kleinen Fehler** sind vor allem Sprache: „1 Freunde“, ein Datum als 1977-07-24, deutsche Wörter im englischen Text und umgekehrt, „sein Wort“ bei einer Frau.

**Was stimmt:** Die Monatsabrechnung ging in allen 143 nachgerechneten Monaten auf.

**Was ich nicht geprüft habe:** die Oberfläche (noch nicht gebaut), ob die Welt gut eingestellt ist, Speichern und Laden. Viele Sätze habe ich gelesen, aber nicht im Spiel erlebt.

**Von dir brauche ich:** nichts.

## Funde nach Schwere

| Schwere | Zahl | Nummern |
|---|---|---|
| A (Absturz, Spielstand kaputt, klar falsch) | 0 | keine gefunden, Absturz und Spielstand waren nicht Teil meiner Listen |
| B (Regel fehlt oder wirkt nicht, Spieler übergangen) | 19 | F3, F6, F10, F12, F13, F16, F19, F20, F21, F22, F23, F24, F25, F28, F29, F30, F31, F32, F33 |
| C (klein) | 14 | F1, F2, F4, F5, F7, F8, F9, F11, F14, F15, F17, F18, F26, F27 |

## Je Fehlerart eine Zeile

| Art | Worum es geht | Funde | Versucht |
|---|---|---|---|
| 1 | Sonderweg für den Spieler | F16 | nicht gezielt geprüft (Prüfer 4) |
| 2 | Nur an einer Stelle repariert | keine | nicht geprüft (Prüfer 4) |
| 3 | Übergang nur halb ausgeführt | F19 | nicht gezielt geprüft (Prüfer 3) |
| 4 | Seltene Kombination | keine | nicht geprüft (Prüfer 3) |
| 5 | Stilles Ausweichen | F33 | 1.391 von 1.391 Stellen gelesen. Verdacht V9, V10 |
| 6 | Entscheidung ohne den Spieler | keine | nicht geprüft (Prüfer 1) |
| 7 | Keine Rückmeldung | F3, F19, F20, F21, F22, F31 | 97 Meldungsarten, 65 Änderungssorten aus 6 Spielläufen. Verdacht V3, V4 |
| 8 | Folgen vorher unsichtbar | F12 | nicht gezielt geprüft (Prüfer 1) |
| 9 | Anzeige passt nicht zur Rechnung | F1, F8, F9, F11, F12, F13, F14, F17 | 211 von 211 Sätzen mit Zahl, 143 Monatsabrechnungen. Verdacht V1, V2 |
| 10 | Falscher Ersatzwert | F11, F24 | nur nebenbei bei Liste 3 und 5 |
| 11 | Falscher Zeitraum | keine | nur nebenbei bei Liste 3. Verdacht V7 |
| 12 | Läuft, ist aber Unsinn | keine | nicht gezielt geprüft (Prüfer 1 und 5) |
| 13 | Stimmt im Mittel, einzeln falsch | keine | nicht geprüft (Prüfer 5) |
| 14 | Abgeschaltetes kommt zurück | F31 | nur der Schalter zum Anhalten (1 Fall) |
| 15 | Der letzte Eintrag gewinnt | keine | nicht geprüft (Prüfer 3) |
| 16 | Prüfung kommt nach der Zusage | keine | nicht geprüft (Prüfer 1). Verdacht V5 |
| 17 | Falsche Reihenfolge | keine | nicht geprüft (Prüfer 4) |
| 18 | Harte Sperre statt Abstufung | keine | nicht geprüft (Prüfer 2) |
| 19 | Versteckt eingeschaltet | keine | 937 von 937 Kommentaren gelesen, rund 45 im Programm nachgesehen |
| 20 | Beschriftung falsch herum | F5 | beim Lesen der 2003 Sätze mitgeprüft |
| 21 | Meldung ohne Zusammenhang | keine | beim Lesen der 2003 Sätze mitgeprüft, nicht eigens gezählt |
| 26 | Gebaut, aber nie angeschlossen | F23, F25, F26, F27, F28, F29, F30, F32 | 135 ungelesene Namen in den Daten, Konzept in 13 von 13 Stücken. Verdacht V7, V8 |
| 27 | Eingangsdaten falsch | F23, F24, F33 | 125 Bergnamen, 167 Heimatorte, 35 Länder, 20 Startfahrten |
| 28 | Nach dem Laden anders | F8 | nur Sprachwechsel. Speichern und Laden nicht geprüft (Prüfer 3) |
| 29 | Text passt nicht zur Lage | F1, F2, F4, F5, F6, F7, F10, F13, F14, F15, F16, F18 | 2003 von 2003 Sätzen neben ihrer Bedingung gelesen |
| 30 | Falsche Richtung | keine | nicht geprüft (Prüfer 5) |
| 31 | Prüfung prüft nichts | keine | nicht geprüft (Prüfer 6) |
| 32 | Zwei Regeln widersprechen sich | F28 | nur nebenbei beim Konzept |

## So stellt man die Funde nach

```
export MM_KARTEN=<Ordner der Karten>
RED_ZIEL=/tmp/redwmbau python3 spiel/redwm/g/baue.py
dotnet /tmp/redwmbau/spiel/kern.tests/bin/Release/net10.0/MountainMaster.Tests.dll red ziel --repo . --faelle <Name>
```

Gebaut wird in einer Kopie, am Spiel ändert sich nichts. Die Welt ist die Prüfwelt mit Saat 80 (`spiel/redwm/g/cs/Ziel.cs`). Der Fall stellt nur die Lage her, der Satz kommt aus dem Spiel.

Die Fälle einzeln oder in kleinen Gruppen aufrufen: Sehr viele in einem Lauf füllen den Speicher (jeder Fall baut eine eigene Welt, nicht weiter untersucht). `fund` braucht rund 7 Minuten, alle anderen zusammen weniger. Vor der Abgabe sind alle Fälle noch einmal gelaufen.

## Funde Schwere B

### F3 · Art 7 · Schwere B · Strafe „zahlen“ tut nichts
- **Der Spieler erlebt:** Die Frage bietet „20000 M zahlen“ an, er hat 552 M. Wählt er es, passiert nichts, keine Meldung, die Frage ist weg. Die Sperre bleibt, ohne dass er es erfährt.
- **Nachstellen:** Fall `strafe_ohne_geld`.
- **Erwartet:** Entweder die Antwort nicht anbieten oder sagen, dass das Geld nicht reicht und wann wieder gefragt wird.
- **Ursache:** Expeditionen/Heimlich.cs, die Antwort zahlt nur, wenn das Geld da ist, und hat sonst keinen Zweig. Erst im Januar wird wieder gefragt, und auch nur mit genug Geld.
- **Wo noch (nur im Programm gelesen):** beim Einlagern nach der Expedition. Wer „einlagern“ wählt und die Miete nicht hat, bekommt sein Material still heimgeschickt. Reicht auch dafür das Geld nicht, ist es ohne ein Wort weg (Expeditionen/Einlagern.cs, `LagereEin`, `SchickHeim`).

### F6 · Art 29 · Schwere B · „Dafür ist kein Geld da“, obwohl Geld da ist
- **Der Spieler erlebt:** Er verlangt Lohn. Der Leiter hat 504915 M und sagt, dafür sei kein Geld da. Der wahre Grund: Das Team ist voll und er wird nicht gebraucht.
- **Nachstellen:** Fall `leiter_nein_geld`.
- **Erwartet:** Der Grund, der wirklich gilt.
- **Ursache:** Expeditionen/Einladen.cs, `Reagiere`: Drei Gründe (nicht gebraucht, Lohn zu hoch, kein Geld) bekommen denselben Satz.
- **Wo noch:** Dieselbe Stelle bei der Bitte, umsonst mitzufahren.
- **Vorschlag:** Ein eigener Satz für „wir sind genug“.

### F10 · Art 29 · Schwere B · Antwortknopf zeigt „{wer}“
- **Der Spieler liest:** „{wer} erst einen Antrag machen“ / „Ask {wer} to marry you first“.
- **Nachstellen:** Spiellauf 12, Frage zum Zusammenziehen.
- **Ursache:** Privatleben.cs, `Stelle(…)` gibt den Antworten keine Werte mit.
- **Wo noch:** Alle Antworten mit Platzhalter geprüft, nur diese läuft über `Stelle`.

### F12 · Art 9, 8 · Schwere B · Zu kurze Sperre angezeigt
- **Der Spieler erlebt:** Er wurde schon einmal ohne Genehmigung erwischt. Bei der nächsten Wahl steht „5 Jahre Sperre“. Geht er ohne und wird erwischt, sind es 10.
- **Nachstellen:** Fall `wiederholt`.
- **Ursache:** Genehmigungen.cs `Ohne()` nimmt immer die erste Sperrdauer, Heimlich.cs `Bestraft` beim zweiten Mal die längere.
- **Wo noch:** Beide Fragen, die „Ohne gehen“ anbieten. Dort steht außerdem die Strafe des ganzen Teams (bezahlt wird der Anteil) und in Tibet fehlt die Haft (aus dem Programm gelesen).

### F13 · Art 9, 29 · Schwere B · Frachtpreise passen nicht zur Abbuchung
- **Der Spieler erlebt:** Zur Wahl steht Schiff 75 M oder Flugzeug 1166 M. Beim Schiff wird nichts abgebucht, beim Flugzeug 273 M. Liegen die 150 kg schon im Lager am Ort, fragt das Spiel trotzdem nach denselben 150 kg und denselben Preisen und bucht dann nichts ab.
- **Nachstellen:** Fall `material`.
- **Erwartet:** Der Betrag, der wirklich dazukommt, oder der Hinweis „fürs ganze Team, das Schiff ist schon eingerechnet“. Gelagertes abgezogen.
- **Ursache:** Fristen.cs: Die Frage rechnet Kilo mal Preis, die Abbuchung nur den Aufpreis, ohne Gelagertes, geteilt durch die Zahler.
- **Wo noch:** Keine zweite Frage zur Fracht.

### F16 · Art 29, 1 · Schwere B · „Du hast das Buch nicht fertig geschrieben“ ohne Buch
- **Der Spieler liest:** diesen Satz mit Rückzahlung von 426 M. Ausgelaufen ist ein Exklusivvertrag mit einer Zeitung, kein Buch.
- **Nachstellen:** `RED_MIT=geliefert … red lesen --saat 11 --jahre 15`, 24.07.1977 (Vertrag 606, Exklusivrechte, 426 M).
- **Ursache:** GeldMedien.cs: Die Frist läuft für alle Verträge, `NichtGeliefert` sagt immer „Buch“.
- **Wo noch:** Filmverträge (aus dem Programm gelesen). Die Warnung ein halbes Jahr vorher kommt nur beim Buch, bei Exklusivvertrag und Film also gar keine.

### F19 · Art 7, 3 · Schwere B · Die geplante Fahrt platzt, der Spieler erfährt nichts
- **Der Spieler erlebt:** Seine Tour ist einfach weg. Verschieben wird ihm gemeldet, Absagen nicht.
- **Nachstellen:** `red ziel --faelle platzt` (Leiter ohne Geld): Stand „Geplatzt“, 0 Meldungen, 0 Fragen. In Spielläufen: Lauf 11, 24.04.1965, und Lauf 13, 05.05.1964.
- **Erwartet:** Ein Satz, dass und warum die Fahrt ausfällt. **Bekommen:** Nichts.
- **Ursache:** Auf `FahrtGeplatzt` hören acht Stellen, keine schreibt dem Spieler. Nur einzelne Absender tun es (Beben).
- **Wo noch:** kein Geld, keine Genehmigung, zu wenige Leute (PlanungSaison.cs, Genehmigungen.cs, Heimlich.cs, Fristen.cs). Ein schon ausgezahlter Medienvorschuss wird dabei ebenfalls ohne Wort zurückgeholt (GeldMedien.cs, `MedienGeplatzt`, aus dem Programm gelesen).
- **Vorschlag:** An einer Stelle für jede geplatzte Fahrt mit dem Spieler einen Satz mit Grund schreiben.

### F20 · Art 7 · Schwere B · Jemand springt ab oder der Leiter wechselt, ohne ein Wort
- **Der Spieler erlebt:** Einer fehlt in seiner Gruppe, oder plötzlich führt ein anderer oder er selbst.
- **Nachstellen:** `red ziel --faelle leiter_wird`: Leiter verletzt, neuer Leiter, 0 Meldungen. In Spielläufen wird der Spieler selbst still zum Leiter (Lauf 11, 30.03.1991; Lauf 12, 23.05.1968), 14 solche Beispiele; Mitreisende fallen still weg, 73 mal.
- **Ursache:** Auf `NichtDabei` hört keine Stelle, die etwas schreibt (Fahrten.cs, `Heraus`).
- **Wo noch:** Am Abreisetag bleiben Verletzte und noch Reisende ebenso still zurück (Fahrten.cs, Zeile 221).
- **Vorschlag:** Wie F19, ein Satz für jeden Ausfall und jeden Leiterwechsel.

### F21 · Art 7 · Schwere B · Einladung zur Tour ohne Antwort
- **Der Spieler erlebt:** Er lädt jemanden ein. Es kommt weder ein Ja noch ein Nein. Bei Ja steht die Person irgendwann einfach in der Gruppe.
- **Nachstellen:** `red ziel --faelle einladung` (vier Nein, 0 Sätze) und `--faelle einladung_ja` (Ja, dabei, 0 Sätze).
- **Erwartet:** „{wer} kommt mit“ oder „kommt nicht mit“, wie bei der Expedition. **Bekommen:** Nichts.
- **Ursache:** Einladen.cs, `expeditionen/antwort` tut nur das Dazunehmen; den Text gibt es nur im Weg für Expeditionen (`Sagt`).
- **Wo noch:** Auch beim Planen einer Tour mit Wunschleuten werden die Antworten nur als Zeichen `Zugesagt`/`Abgesagt` geschickt, auf die niemand hört (PlanungSpieler.cs, `Plane`; ob die Oberfläche das später zeigt, ist offen).

### F22 · Art 7 · Schwere B · Herzinfarkt ohne Meldung
- **Der Spieler erlebt:** Er ist monatelang krank und liest nur „Dein Konto ist leer.“
- **Nachstellen:** `red ziel --faelle herz`: krank bis 03.07.1963, kein Satz zur Krankheit, kein Brief.
- **Ursache:** LeuteGesundheit.cs, `HerzOderSchlaganfall`: Auf `HerzOderSchlag` hört niemand. Einen Text dazu gibt es nicht.
- **Wo noch:** Schlaganfall (derselbe Weg). Zu Hause gibt es im Kern überhaupt keinen Satz, dass der Spieler krank oder verletzt ist.

### F23 · Art 27, 26 · Schwere B · Am Kilimandscharo zahlt man nie, und ein Führer ist nie nötig
- **Der Spieler erlebt:** 1995 kostet der Kilimandscharo keinen Eintritt. Das Konzept (Zeile 5288) verlangt 100 M und ab 1991 einen Bergführer.
- **Nachstellen:** `red ziel --faelle genehm`: Kilimandscharo 1995 „nicht nötig, 0 M“, zum Vergleich Aconcagua 1995 „100 M“.
- **Ursache:** `daten/genehmigungen.json` schreibt „Kilimandscharo“, die Bergliste „Kilimanjaro“ (Genehmigungsregeln.cs vergleicht den Namen). Die Führerpflicht liest gar keine Stelle.
- **Wo noch:** F24. `python3 spiel/redwm/g/liste4_berge.py` findet 18 Namen ohne Berg. 16 davon sind kleine Nepalgipfel, die nicht in der Bergliste stehen (ob sie beim Bauen dazukommen, habe ich nicht geprüft). Gesperrte Berge: 23 von 23 gefunden.

### F24 · Art 27, 10 · Schwere B · Am Yala Peak wird eine Expeditionsgenehmigung verlangt
- **Der Spieler erlebt:** 2005 braucht er für den kleinen Yala Peak zwei Monate Vorlauf und zahlt 500 M.
- **Nachstellen:** `red ziel --faelle genehm`: Yala Peak 2005 „nötig, 2 Monate, 500 M“, zum Vergleich Imja Tse „100 M, kein Antrag“.
- **Ursache:** Die Regel nennt „Yala“, die Bergliste „Yala Peak“.
- **Wo noch:** siehe F23.

### F25 · Art 26 · Schwere B · Eine Genehmigung läuft nie ab
- **Der Spieler erlebt:** Er plant 200 Tage am K2, obwohl die Erlaubnis laut Konzept 12 Wochen gilt.
- **Nachstellen:** `red ziel --faelle dauer`: am Berg 03.05.2005 bis 18.11.2005, angenommen.
- **Ursache:** `gueltig_wochen` steht in `daten/genehmigungen.json`, keine Stelle liest es.
- **Wo noch:** alle Länder mit Wochenangabe (6, 8 und 12 Wochen).

### F28 · Art 26, 32 · Schwere B · Im Kriegsgebiet kommt trotzdem der Hubschrauber
- **Der Spieler erlebt:** Am Noshaq 1990 oder am Pik Slesova 2000 herrscht Krieg, die Rettung per Hubschrauber gibt es trotzdem.
- **Nachstellen:** `red ziel --faelle krieg`: beide melden "Krieg" und "Hubschrauber True".
- **Erwartet (Konzept, Kriegsgebiete):** Es kommt kein Hubschrauber.
- **Ursache:** Die Rettung richtet sich nur nach Gegend und Jahr (`Notfallregeln.Dienst`), nach Krieg fragt nur die Versicherung.
- **Wo noch:** alle Kriegsgegenden, in denen es sonst einen Hubschrauber gibt (Hoher Hindukusch 1979 bis 2002, Pamir-Alai 2000 bis 2001). Gilt auch für die Teams fern vom Spieler.

### F29 · Art 26 · Schwere B · Partner und Familie stört der Krieg nicht
- **Der Spieler erlebt:** Er will in ein Kriegsgebiet, die Familie ist genauso einverstanden wie im Frieden.
- **Nachstellen:** `red ziel --faelle krieg_partner`: Noshaq 1975 (sicher) und 1990 (Krieg), beide Male "Einverstanden".
- **Erwartet (Konzept, Kriegsgebiete):** Partner und Familie raten ab.
- **Ursache:** Die Gefahrenstufe (`Privatleben.Klingt`) kennt Höhe, Dauer, Wand, Tote, Winter und Alleingang, keinen Krieg.
- **Wo noch:** alle Kriegsgegenden. Auch der Ärger zu Hause nach der Tour rechnet mit derselben Stufe.

### F30 · Art 26 · Schwere B · Verschollene können nie gefunden werden
- **Der Spieler erlebt:** Wer in der Welt verschwindet, bleibt für immer verschwunden. Niemand stolpert je über ihn, die Chronik wird nie berichtigt.
- **Nachstellen:** `red ziel --faelle fund`: Welt mit 1.000 Leuten, 1963 bis 1977. 383 Tote am Berg und 20 Verschollene, im Merkbuch der Liegengebliebenen stehen 0.
- **Erwartet (Konzept, Verschollene):** Wer auf derselben Route vorbeikommt, findet ihn manchmal, das gilt für alle. Dann erfährt man die Ursache, und eine Erstbesteigung wird berichtigt. Das gilt auch für die vor 1963 Verschwundenen.
- **Ursache:** Die ferne Welt trägt ihre Toten nicht ins Merkbuch ein (`Fernthema`), und die Regel für vorbeikommende Gruppen (`Verschollene.FernVorbei`) wird nirgends aufgerufen. Die Karriere liest auch nirgends, ob jemand gefunden wurde.
- **Wo noch:** alle Toten aus fernen Touren, auch die nicht verschollenen. Die Verschollenen von vor 1963 stehen beim Start auch nicht im Merkbuch. Findet der Spieler selbst einen auf einer eigenen Tour, ändert das in Chronik und Nachrichten nichts (nur im Programm gesehen).

### F31 · Art 7, 14 · Schwere B · Wer das Anhalten ausschaltet, verliert die Nachricht ganz
- **Der Spieler erlebt:** Er will bei Einladungen nicht mehr angehalten werden. Danach erfährt er gar nicht mehr, wer zusagt oder absagt und warum. Die Leute stehen einfach im Team oder fehlen.
- **Nachstellen:** `red ziel --faelle halt_aus`: vier Expeditionen nacheinander, abwechselnd mit und ohne Anhalten. Mit Anhalten kommen „kommt mit“ und „kommt nicht mit“ samt Grund an, ohne Anhalten kein einziger Satz, obwohl einmal jemand mitgekommen ist.
- **Erwartet (Konzept, Vorspulen):** „Was davon stört, kann man abschalten“ betrifft das Anhalten, nicht die Auskunft.
- **Ursache:** `Karrierewelt.Halte` legt den Satz nur ab, wenn für diesen Grund angehalten wird. Sonst fällt er weg, ein zweiter Weg für die Meldung fehlt.
- **Wo noch (nur im Programm gesehen):** alle Antworten auf Einladungen und Anschreiben, der verlorene Gipfelplatz, „jemand will dasselbe als Erster“ und „ein anderer war schon oben“ (`PlanungSpieler`), und beim Grund „Geld aus“ der Satz, dass der Geldgeber weg ist (`GeldFahrt`, Krieg).

### F32 · Art 26 · Schwere B · Bei der Versicherung darf man folgenlos schwindeln
- **Der Spieler erlebt:** Er gibt eine harmlose Tour an, klettert etwas anderes und wird trotzdem bezahlt.
- **Nachstellen:** `red ziel --faelle schwindel`: versichert mit schwerster Stelle 1 und „nicht allein“, dann allein losgegangen. Rettung für 5.000 M, vom Konto geht nichts ab.
- **Erwartet (Konzept, Versicherung):** „Wer die Normalroute angibt und dann allein die Wand klettert, bekommt im Ernstfall nichts.“ Ein Kommentar im Programm sagt dasselbe (`Anschluss/IGeld.cs`, `Versichere`).
- **Ursache:** Die Angaben werden nicht gespeichert, nur dass es eine Versicherung gibt. Das Zeichen „geschwindelt“ beim Bezahlen der Rettung setzt niemand (`ZeitthemaBerg`, `GeldKredit.BezahleRettung`).
- **Wo noch (nur im Programm gesehen):** auch Winter und Höhe der Stelle. Beim Abschließen wird „ohne Seil“ nicht mitgegeben, obwohl allein ohne Seil niemand versichern soll.

### F33 · Art 27, 5 · Schwere B · Sechs Expeditionen von 1963 gehen eine ganz andere Route

- **Der Spieler erlebt:** Die Deutschen unter Karl Hellerkamm, die laut Spiel und Konzept die Rupalflanke am Nanga Parbat erkunden, stehen im Spiel auf dem Normalweg von 1953. Ebenso am Denali die zwei Teams der Wickersham Wall (Überschreitung), am Mount Foraker (Westgrat von 1934 statt Südostgrat), an der Siula Grande (Nordgrat statt Ostwand) und am Engels Peak (Südwandrinne statt Südostgrat). Gemeldet wird nichts.
- **Nachstellen:** `baue.py`, dann `... red ziel --faelle startnamen`. Zeilen `START` mit "Route fehlt" (6) und die zugehörigen Zeilen `FAHRT`.
- **Erwartet:** die Route aus `expeditionen_zum_start.json` und dem Konzept.
- **Bekommen:** eine andere, bekannte Route desselben Bergs.
- **Ursache:** `LeuteExpeditionen.cs:70` sucht eine Route, deren Name das Wort aus den Daten enthält. Gibt es keine, wird es still leer, und die Planung wählt später selbst.
- **Wo noch:** Nur diese Stelle sucht so. Geprüft: alle 20 Startfahrten finden Berg, Leiter und Leute; die Lebensträume mit fester Wand finden ihre Wand.

## Funde Schwere C

### F1 · Art 29, 9 · Schwere C · Falsche Mehrzahl bei der Zahl 1
- **Der Spieler liest:** „Mit deinen 1 Freunden kostet es 60 M.“, „1 Freunde waren auf eurer Hochzeit.“, „wartet jetzt seit 1 Jahren auf eine Hochzeit“, „Du hast 1 Arbeitstage verpasst.“, „Matthias Schober have already said yes.“
- **Nachstellen:** Fälle `ein_freund`, `ein_jahr`, `ein_arbeitstag`, `leiter_nein_geld` (letzter Satz auf Englisch).
- **Erwartet:** Ein Satz für die Einzahl, wie es ihn anderswo gibt (`arbeit_ein_tag`, `training_ein_tag`).
- **Ursache:** `Texte.Hole` kennt keine Mehrzahl. Zuhause.cs (Hochzeit), Privatleben.cs (hingehalten, beim ersten Mal immer 1), GeldUrlaub.cs (Fehltage ab 1), Einladen.cs (`mit_dabei`).
- **Wo noch (nicht nachgestellt):** frage_fehlt, frage_arbeit, frage_geldsorgen, frage_auftritt, frage_antrag, leer_spaet, leer_leute, ohne_gehen, amt_hoert, erwischt, die Erdbebenmeldungen der Zeitung, frage_lesung_buch, platz_verloren.
- **Dazu im Spiellauf gesehen:** „Du warst 1 Tage weg.“, „noch 1 Lesungen“.
- **Vorschlag:** Für jeden dieser Sätze eine zweite Fassung für 1, oder eine gemeinsame Regel in `Texte.Hole`.

### F2 · Art 29 · Schwere C · Ein Student hat „gekündigt“
- **Der Spieler liest:** „… hat gekündigt und lebt jetzt vom Klettern.“, obwohl der Freund studiert hat (oder arbeitslos war).
- **Nachstellen:** Fall `student_profi`.
- **Erwartet:** „Gekündigt“ nur, wenn es vorher eine Arbeit gab.
- **Ursache:** Beziehungen/Bekannte.cs, die Meldung fragt nicht, was er vorher war.
- **Wo noch:** Keine zweite Meldung zum Wechsel ins Profileben gefunden.

### F4 · Art 29 · Schwere C · „am liebsten auf den Berg“ ohne diese Möglichkeit
- **Der Spieler liest:** „… will mit zu Mount Everest, am liebsten auf den Berg.“ Die Partnerin klettert nicht, „Mit auf den Berg“ wird nicht angeboten.
- **Nachstellen:** Fall `mitkommen`.
- **Erwartet:** Der Satz mit dem Berg nur, wenn die Antwort dazu da ist.
- **Ursache:** Beziehungen/Privatleben.cs, der Satz hängt an der Art des Partners, die Antwort an „klettert und passt“.
- **Wo noch:** Gleiche Lage bei kletternden Partnern, die für das Ziel nicht reichen (aus dem Programm gelesen).

### F5 · Art 29, 20 · Schwere C · „sein Wort“ bei einer Frau
- **Der Spieler liest:** „Helga Schirmer hat sein Wort gebrochen.“
- **Nachstellen:** Fall `wort_frau`.
- **Erwartet:** „ihr Wort“ oder ein Satz ohne Fürwort.
- **Ursache:** Ein Satz für beide Geschlechter (Beziehungen/Streit.cs, `wort_gebrochen`).
- **Wo noch (aus Satz und Programm, nicht nachgestellt):** traut_2, will_geld_blufft, hat_kein_geld, leiter_nein_koennen, frage_anschreiben, eigenes_team, eigenes_team_nein, macht_nicht_heimlich. Auf Englisch dazu stil_0, nimmt_nicht_an, eigenes_team_ja, frage_mentor_angebot.

### F7 · Art 29 · Schwere C · „Das hast du selbst entschieden“ nach einer Verletzung
- **Der Spieler liest (Kindheit):** „Bis oben hat es nicht gereicht, aber das hast du selbst entschieden.“, obwohl er verletzt zurückkommt.
- **Nachstellen:** Fall `kind_verletzt`.
- **Erwartet:** Der Satz nur bei einer freiwilligen Umkehr.
- **Ursache:** Leute/Kindheit/KindheitTouren.cs, `NachEigenerTour` schaut nur, ob er oben war.
- **Wo noch:** Gleicher Weg, wenn der Freund dabei stirbt (aus dem Programm gelesen).

### F8 · Art 28, 9 · Schwere C · Nach dem Sprachwechsel bleibt Text in der alten Sprache
- **Der Spieler erlebt:** Er stellt auf Deutsch um. In offenen Fragen steht weiter „July“, die ganze Einladung samt Absagegrund bleibt englisch.
- **Nachstellen:** Fälle `mitkommen` („im July 1963“) und `leiter_nein_geld` (die deutsche Zeile ist englisch). Die Fragen wurden auf Englisch erzeugt und auf Deutsch gezeigt.
- **Erwartet:** Gespeichert wird der Schlüssel, übersetzt wird beim Anzeigen.
- **Auch:** „Das letzte Schiff geht am 29. February.“ in deutschen Spielläufen (Fristen.cs).
- **Ursache:** Werte werden schon beim Erzeugen übersetzt: `Monat()` und `T()` in Einladen.cs, PlanungSpieler.cs, Staat.cs, Fristen.cs.
- **Wo noch:** Überall, wo ein Monat in einem Satz steht. In der Kindheit die Zielnamen (KindheitSzenen.cs, aus dem Programm gelesen).

### F9 · Art 9 · Schwere C · Datum als 1977-07-24
- **Der Spieler liest:** „Dein Buch muss am 1977-07-24 fertig sein.“, „bis zum 1977-07-28“.
- **Nachstellen:** Spielläufe (`lesen.sh 11 12`).
- **Erwartet:** Ein Datum in der Schreibweise der Sprache.
- **Ursache:** `Datum()` in Beziehungen/Zuhause.cs, `Tagwort()` in Geld/GeldEreignisse.cs, eigene Umwandlung in Privatleben.cs, Mentor.cs, RuhmEreignisse.cs.
- **Wo noch:** du_schwanger, partner_schwanger, probetour_geplant, reise_geplant, tour_ausgemacht, frage_geld_fehlt (in `liste3.tsv`).

### F11 · Art 9, 10 · Schwere C · „höchstens 0 M“
- **Der Spieler liest:** „2882 M leiht dir die Bank nicht. Bei deinem Lohn sind es höchstens 0 M.“, kurz nachdem die Bank 1423 M angeboten hatte.
- **Nachstellen:** Fall `bank_spaeter`, auch in Spiellauf 11.
- **Ursache:** GeldEreignisse.cs, die 0 steht fest im Programm.
- **Wo noch:** Keine zweite Stelle mit fester Zahl gefunden.

### F14 · Art 9, 29 · Schwere C · Angebote über 0 M
- **Der Spieler liest:** „Höchstens 0 M nehmen“, „0 M anbieten“ (auf eine Forderung von 1 M).
- **Nachstellen:** Spielläufe 12, 13, 15.
- **Ursache:** Zuhause.cs `WillGemeinsamesGeld` (erlaubt 0), Einladen.cs (Hälfte von 1).
- **Wo noch:** Keine weitere Antwort mit 0 gesehen.

### F15 · Art 29 · Schwere C · „verkauft sich ordentlich. Es bringt 0 M“
- **Der Spieler liest:** genau das, obwohl der Verlag vorher 625 M Vorschuss gezahlt hat.
- **Nachstellen:** Spiellauf 11, 28.01.1977.
- **Ursache:** RuhmVermarktung.cs `Erscheint`: Das Urteil wird gewürfelt, der Betrag kommt aus dem Wert der Geschichte, und der war beim Erscheinen 0.
- **Wo noch:** Dasselbe beim Film (aus dem Programm gelesen).

### F17 · Art 9 · Schwere C · „Fels etwa 1.5“ auf Deutsch
- **Nachstellen:** Spielläufe 11, 13, 15 (Frage, wen man mitnimmt).
- **Ursache:** Kommazahlen werden immer mit Punkt geschrieben (`Texte.Werte`).
- **Wo noch:** Nur in diesem Satz gesehen.

### F18 · Art 29 · Schwere C · Deutsche Namen im englischen Text
- **Der Spieler liest:** „Sowjetunion charges 0 M.“, „is staying in Schweiz“, „left over in Kaukasus“, „If you stay in Österreich“.
- **Nachstellen:** Spielläufe 11, 12, 15.
- **Ursache:** Länder und Gebiete gehen als deutsches Wort in den Satz.
- **Wo noch:** antrag_ja, frage_antrag, frage_einlagern, miete_bezahlt, frage_westen, news_im_westen.

### F26 · Art 26 · Schwere C · Drei Folgen für die Stimmung gibt es nicht
- **Der Spieler erlebt:** „Aufgabe verpatzt“, „durch ihn gescheitert“ und „alle in Gefahr gebracht“ ändern das Verhältnis nie (Konzept um Zeile 11030).
- **Nachstellen:** `python3 spiel/redwm/g/liste4_daten.py`: die drei Werte aus `beziehungen_karriere.json` liest niemand. Unter den Anlässen in `daten/beziehungen.json` fehlen sie auch.
- **Ursache:** offen (vielleicht liefert der Berg diese Anlässe noch nicht).
- **Wo noch:** Die offene Liste, Zeile 73, nennt nur andere Anlässe.
- **Dazu (gleiche Art):** Fünf weitere Zeilen derselben Konzepttabelle gibt es im Programm gar nicht: am Wetter gescheitert (0 und +0,5), beim Weitergehen oder Umkehren recht behalten (+5 und +0,5), Leiter hat ein Unglück verhindert (+8 und +4), Leiter redet in die Aufgabe rein (−5 und −8), als Hochträger entdeckt (+8 und +6). Die Arten der Ereignisse (`Folgeart`, `Berganlassart`) kennen sie nicht.

### F27 · Art 26 · Schwere C · Die 12-Leute-Grenze der Trekkingberge gilt nie
- **Der Spieler erlebt:** Er kann mit 16 Leuten auf einen Trekkingberg in Nepal, obwohl höchstens 12 erlaubt sind.
- **Nachstellen:** `red ziel --faelle gross`: Imja Tse, April 2005, angenommen mit 16 Leuten.
- **Erwartet (Konzept, Genehmigungstabelle):** höchstens 12.
- **Ursache:** `hoechstens_leute` wird bei den einzelnen Bergen nicht geladen (Genehmigungsregeln.cs, `_einzelne`).
- **Wo noch:** alle 18 Trekkingberge und die Liste ab 2002. Bei den Länderregeln (15, 12) greift die Grenze beim Antrag.

## Verdacht (nicht nachgestellt)

- **V1 · Art 9:** `neue_sperre` sagt „die Gebühr kommt zurück“. Im Programm wird bei einer neuen Sperre nirgends etwas zurückgebucht (Genehmigungen.cs, `NeueSperren`). Einen Spielweg dorthin habe ich nicht gefunden. Ist der Spieler nur im Team, kommt danach noch „Antrag abgelehnt“.

- **V2 · Art 9:** `er_bank_nein_raten` sagt „Vom letzten Kredit sind noch X M offen“. X sind nur die rückständigen Raten, nicht die Restschuld.

- **V3 · Art 7:** Verspätete Anreise, Freilassung nach einer Entführung, Weiterziehen zum nächsten Berg, größere Bekanntheit und ein erreichtes kleines Ziel schicken nur ein Zeichen, auf das niemand einen Satz schreibt. Nicht durchgespielt.

- **V4 · Art 7:** Nach einer Tour verschwindet verlorene oder kaputte Ausrüstung (in den Läufen viermal das Seil) ohne Satz im Kern. Ob der Tourbericht am Berg das nennt, habe ich nicht geprüft.
- **V5:** Die Höchstzahl der Leute (15, 12) wird nur beim Antrag geprüft, nicht mehr bei der Entscheidung am Monatsende. Wer dazwischen dazukommt, zählt nicht. In 14 Jahren Spiel kam es nicht vor (43 Expeditionen, zu groß nur die feste erste).
- **V6:** Beim Umschreiben vor Ort werden die Wartetage des Amts ausgerechnet, aber nirgends benutzt. Das Team zieht offenbar sofort weiter (nur im Programmtext gesehen).
- **V7 · Art 26, 11 (Schwere C):** Ein Kommentar sagt, solange es keine eigenen Nachrichten gibt, wisse die Gegend von jeder Tour (`Beziehungen/Kennen.cs`). Die Nachrichten sind gebaut, das Programm verbreitet trotzdem alles. Ob das so bleiben soll, steht nirgends.
- **V8 · Art 26 (Schwere C):** Zwei Werte in `privatleben_karriere.json` (zusammen weg bis Ziel 1 Tag, erkundigt sich bei Neuigkeit 1000) liest niemand. Was sie bewirken sollen, steht nicht im Konzept.
- **V9 · Art 5 (Schwere C):** Ist im Spielstand ein gespeichertes Stück einer fernen Gegend beschädigt, wird es still weggelassen (`Ferngegend.cs:22`). Neue Routen oder Seile wären dann ohne Meldung weg.
- **V10 · Art 5 (Schwere C):** Lässt sich eine Kartendatei nicht lesen, merkt sich das Programm den Fehler, zeigt ihn aber nirgends (`Blattregal.cs:30`). Die Berge darauf verhalten sich wie Berge ohne Karte.

## Liste 1: Meldungen

`python3 spiel/redwm/g/liste1.py` erzeugt `spiel/redwm/g/liste1.tsv` (nach `lesen.sh 11 12 13 14 15 16`).

- **Meldungsarten:** 97 von 97 eingeordnet, je mit Absender und Hörern.
- **Änderungen in sechs Spielläufen:** 65 von 65 Sorten eingeordnet. Stumme Fälle mit Fund: F19, F20, F21.
- **Texte:** 2003 von 2003. In den Läufen kamen 639. Von den übrigen sind 550 Kindheit (dort nicht durchgespielt), 511 zusammengesetzt und 303 wörtlich im Programm. Nach Auslösern ohne Anschluss gesucht (Zeichen ohne Absender, Fälligkeit ohne Vormerkung, Antwort ohne Frage): 0 Treffer. Das beweist nicht, dass jeder der 814 Sätze im Spiel erreichbar ist.

## Liste 2: Sätze

`python3 spiel/redwm/g/liste2.py` erzeugt `spiel/redwm/g/liste2.tsv`, eine Zeile je Satz mit Stelle, Ergebnis und Wortlaut.

- **Gelesen neben seiner Bedingung: 2003 von 2003 Sätzen.** Dabei kam bei 1960 nichts heraus. „Stimmt“ heißt dort gelesen, nicht ausgeführt.
- **Funde und Verdacht:** 43 Sätze tragen einen Vermerk.
- Wie viele Sätze beim Durchspielen wirklich kamen, steht in Liste 1.

## Liste 3: Anzeigen

`python3 spiel/redwm/g/liste3.py` erzeugt `spiel/redwm/g/liste3.tsv`, eine Zeile je Satz mit Zahl.

- **Geprüft: 211 von 211 Sätzen mit Zahl.** 169 stimmen, 32 tragen einen Fund, 9 stimmen mit Einschränkung („wohl“), 1 ist Verdacht. 118 kamen auch in den Spielläufen vor.
- „Stimmt“ heißt: Zahl mit der Rechnung im Programm verglichen. Von Hand nachgestellt sind die Funde, dazu die Monatsabrechnung an 143 Monaten (Fall `monat`, keine Abweichung).
- Beide Sprachen nennen in jedem dieser Sätze dieselben Zahlfelder.

## Liste 4: Konzept und Kommentare

`liste4_daten.py`, `liste4_berge.py` und `liste4_kommentare.py` in `spiel/redwm/g` erzeugen die Listen.

- **Konzept:** alle 13 Textstücke zum World Mode gelesen und die Zahlen und Tabellen mit Programm und Daten verglichen. Nicht geprüft: die Zahlen zum Erzeugen der Welt und alles, was erst geeicht wird.
- **Zahlen in den Daten:** 100 Dateien, 97.452 Zahlen. 135 Namen liest das Programm nicht wörtlich, alle 135 haben ein Ergebnis in `liste4_daten.tsv`: 55 wirken trotzdem, 29 wirken anders gebaut, 35 gehören zum Berg, 7 sind nur Angaben, 5 sind Funde (F23, F25, F26), 2 warten auf die Oberfläche, 2 sind Verdacht (V8).
- **Bergnamen:** 125 von 125 verglichen, 18 ohne Berg (F23, F24).
- **Kommentare:** 937 von 937 gelesen (828 sagen, was gilt, 109, was aus oder noch nicht da ist). Bei rund 45 mit klar prüfbarer Regel im Programm nachgesehen, daraus F31 und F32. Die übrigen beschreiben Aufbau und Zweck und sind nur gelesen, nicht ausgeführt.
- **Hält:** ein Platz je Leiter und Berg (`horten`), Zelt für Aussteiger erst ab 3 Punkten, Träger im Krieg doppelt, Geschwister und Zwillinge bei 75, niemand stirbt unter 40 an Altersschwäche.

## Liste 5: Fehlerwege

`liste5.py` findet jede Stelle unter `spiel/kern/Karriere`, die einen Fehler auffängt oder Fehlendes ersetzt. `liste5_urteil.py` schreibt das Ergebnis je Zeile nach `liste5_ergebnis.tsv`.

- **Gelesen:** 1.391 von 1.391 Zeilen. 5 fangen Fehler auf, die übrigen ersetzen Fehlendes, brechen still ab oder haben einen letzten Fall.
- **Zusätzlich im laufenden Programm geprüft:**
  - 315 Vorgaben in den Anschlüssen (`vorgaben`): jede wird von einem echten Teil ersetzt.
  - 93 Vormerkungen und 36 Fragearten (Textsuche): jede hat einen Empfänger.
  - 35 Länder von Leuten: alle haben eigene Lohn-, Urlaubs- und Marktwerte.
  - 167 Heimatorte (`heimat`): alle bekannt.
  - 20 Startfahrten (`startnamen`): F33.
- **Ergebnis:** 1 Fund (F33), 2 Verdacht (V9, V10). Die meisten Zeilen sind nur gelesen, nicht einzeln ausgeführt. "Gelesen" heißt: nichts Auffälliges im Code.

## Anhang: Nicht World Mode

Am Berg selbst habe ich nichts Meldenswertes gefunden, er war nicht Teil der Prüfung.

## Entscheidungen, die ich brauche

Keine.

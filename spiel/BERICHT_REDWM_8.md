# Prüfer 8 (Worte und Zahlen), World Mode, Kern

**Zwischenstand. Noch nicht abgegeben.** Listen 2 und 3 sind durch, die Listen 1, 4 und 5 sind offen.

Stand des Programms: Zweig redwm, 8dc079f0.

## So stellt man die Funde nach

```
export MM_KARTEN=<Ordner der Karten>
RED_ZIEL=/tmp/redwmbau python3 spiel/redwm/g/baue.py
dotnet /tmp/redwmbau/spiel/kern.tests/bin/Release/net10.0/MountainMaster.Tests.dll red ziel --repo . --faelle <Name>
```

Gebaut wird in einer Kopie, am Spiel ändert sich nichts. Die Welt ist die Prüfwelt mit Saat 80 (`spiel/redwm/g/cs/Ziel.cs`). Der Fall stellt nur die Lage her, der Satz kommt aus dem Spiel.

## Funde

### F1 · Art 29, 9 · Schwere C · Falsche Mehrzahl bei der Zahl 1
- **Der Spieler liest:** „Mit deinen 1 Freunden kostet es 60 M.“, „1 Freunde waren auf eurer Hochzeit.“, „wartet jetzt seit 1 Jahren auf eine Hochzeit“, „Du hast 1 Arbeitstage verpasst.“, „Matthias Schober have already said yes.“
- **Nachstellen:** Fälle `ein_freund`, `ein_jahr`, `ein_arbeitstag`, `leiter_nein_geld` (letzter Satz auf Englisch).
- **Erwartet:** Ein Satz für die Einzahl, wie es ihn anderswo gibt (`arbeit_ein_tag`, `training_ein_tag`).
- **Ursache:** `Texte.Hole` kennt keine Mehrzahl. Zuhause.cs (Hochzeit), Privatleben.cs (hingehalten, beim ersten Mal immer 1), GeldUrlaub.cs (Fehltage ab 1), Einladen.cs (`mit_dabei`).
- **Wo noch (nicht nachgestellt):** frage_fehlt, frage_arbeit, frage_geldsorgen, frage_auftritt, frage_antrag, leer_spaet, leer_leute, ohne_gehen, amt_hoert, erwischt, die Erdbebenmeldungen der Zeitung, frage_lesung_buch, platz_verloren.
- **Vorschlag:** Für jeden dieser Sätze eine zweite Fassung für 1, oder eine gemeinsame Regel in `Texte.Hole`.

### F2 · Art 29 · Schwere C · Ein Student hat „gekündigt“
- **Der Spieler liest:** „… hat gekündigt und lebt jetzt vom Klettern.“, obwohl der Freund studiert hat (oder arbeitslos war).
- **Nachstellen:** Fall `student_profi`.
- **Erwartet:** „Gekündigt“ nur, wenn es vorher eine Arbeit gab.
- **Ursache:** Beziehungen/Bekannte.cs, die Meldung fragt nicht, was er vorher war.
- **Wo noch:** Keine zweite Meldung zum Wechsel ins Profileben gefunden.

### F3 · Art 7 · Schwere B · Strafe „zahlen“ tut nichts
- **Der Spieler erlebt:** Die Frage bietet „20000 M zahlen“ an, er hat 552 M. Wählt er es, passiert nichts, keine Meldung, die Frage ist weg. Die Sperre bleibt, ohne dass er es erfährt.
- **Nachstellen:** Fall `strafe_ohne_geld`.
- **Erwartet:** Entweder die Antwort nicht anbieten oder sagen, dass das Geld nicht reicht und wann wieder gefragt wird.
- **Ursache:** Expeditionen/Heimlich.cs, die Antwort zahlt nur, wenn das Geld da ist, und hat sonst keinen Zweig. Erst im Januar wird wieder gefragt, und auch nur mit genug Geld.
- **Wo noch:** Offen, gehört zu Liste 5.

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

### F6 · Art 29 · Schwere B · „Dafür ist kein Geld da“, obwohl Geld da ist
- **Der Spieler erlebt:** Er verlangt Lohn. Der Leiter hat 504915 M und sagt, dafür sei kein Geld da. Der wahre Grund: Das Team ist voll und er wird nicht gebraucht.
- **Nachstellen:** Fall `leiter_nein_geld`.
- **Erwartet:** Der Grund, der wirklich gilt.
- **Ursache:** Expeditionen/Einladen.cs, `Reagiere`: Drei Gründe (nicht gebraucht, Lohn zu hoch, kein Geld) bekommen denselben Satz.
- **Wo noch:** Dieselbe Stelle bei der Bitte, umsonst mitzufahren.
- **Vorschlag:** Ein eigener Satz für „wir sind genug“.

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

### F10 · Art 29 · Schwere B · Antwortknopf zeigt „{wer}“
- **Der Spieler liest:** „{wer} erst einen Antrag machen“ / „Ask {wer} to marry you first“.
- **Nachstellen:** Spiellauf 12, Frage zum Zusammenziehen.
- **Ursache:** Privatleben.cs, `Stelle(…)` gibt den Antworten keine Werte mit.
- **Wo noch:** Alle Antworten mit Platzhalter geprüft, nur diese läuft über `Stelle`.

### F11 · Art 9, 10 · Schwere C · „höchstens 0 M“
- **Der Spieler liest:** „2882 M leiht dir die Bank nicht. Bei deinem Lohn sind es höchstens 0 M.“, kurz nachdem die Bank 1423 M angeboten hatte.
- **Nachstellen:** Fall `bank_spaeter`, auch in Spiellauf 11.
- **Ursache:** GeldEreignisse.cs, die 0 steht fest im Programm.
- **Wo noch:** Keine zweite Stelle mit fester Zahl gefunden.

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

### F16 · Art 29, 1 · Schwere B · „Du hast das Buch nicht fertig geschrieben“ ohne Buch
- **Der Spieler liest:** diesen Satz mit Rückzahlung von 426 M. Ausgelaufen ist ein Exklusivvertrag mit einer Zeitung, kein Buch.
- **Nachstellen:** `RED_MIT=geliefert … red lesen --saat 11 --jahre 15`, 24.07.1977 (Vertrag 606, Exklusivrechte, 426 M).
- **Ursache:** GeldMedien.cs: Die Frist läuft für alle Verträge, `NichtGeliefert` sagt immer „Buch“.
- **Wo noch:** Filmverträge (aus dem Programm gelesen). Die Warnung ein halbes Jahr vorher kommt nur beim Buch, bei Exklusivvertrag und Film also gar keine.

### F17 · Art 9 · Schwere C · „Fels etwa 1.5“ auf Deutsch
- **Nachstellen:** Spielläufe 11, 13, 15 (Frage, wen man mitnimmt).
- **Ursache:** Kommazahlen werden immer mit Punkt geschrieben (`Texte.Werte`).
- **Wo noch:** Nur in diesem Satz gesehen.

### F18 · Art 29 · Schwere C · Deutsche Namen im englischen Text
- **Der Spieler liest:** „Sowjetunion charges 0 M.“, „is staying in Schweiz“, „left over in Kaukasus“, „If you stay in Österreich“.
- **Nachstellen:** Spielläufe 11, 12, 15.
- **Ursache:** Länder und Gebiete gehen als deutsches Wort in den Satz.
- **Wo noch:** antrag_ja, frage_antrag, frage_einlagern, miete_bezahlt, frage_westen, news_im_westen.

## Verdacht (nicht nachgestellt)

- **V1 · Art 9:** `neue_sperre` sagt „die Gebühr kommt zurück“. Im Programm wird bei einer neuen Sperre nirgends etwas zurückgebucht (Genehmigungen.cs, `NeueSperren`). Einen Spielweg dorthin habe ich nicht gefunden. Ist der Spieler nur im Team, kommt danach noch „Antrag abgelehnt“.

- **V2 · Art 9:** `er_bank_nein_raten` sagt „Vom letzten Kredit sind noch X M offen“. X sind nur die rückständigen Raten, nicht die Restschuld.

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

## Entscheidungen, die ich brauche

Keine.

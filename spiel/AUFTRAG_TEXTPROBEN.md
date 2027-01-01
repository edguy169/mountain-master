# Auftrag TEXTPROBEN, 40 Texte zur Ansicht (31.12.2026, freigegeben, neuer Chat TEXTE)

Schritt 2 aus dem Ablauf der Texte, vorgezogen. Der Auftraggeber liest die 40 und sagt, ob der Ton stimmt. Seine Anmerkungen werden Regeln, danach erst wird alles neu geschrieben. Am Spiel ändert dieser Auftrag nichts.

**Lesen, mehr nicht:** `spiel/TEXTREGELN.md` ganz, `spiel/TEXTLISTE.md` Teil A bis C (Lagen und welche Werte sie bekommen), dazu im Konzept die Stelle zur gewählten Lage, wenn etwas unklar ist. **Nicht lesen:** `spiel/TEXTPRUEFUNG.md`, die bisherigen Texte in `spiel/texte/`, das Feld `beispiel` in `daten/ereignisliste.json`.

**Mischung**

| Zahl | Was |
|---|---|
| 8 | Unfall und Tod, darunter Sturz mit und ohne Seil, Steinschlag, Lawine, Rettung |
| 8 | Alltag: Rast, Morgen, Lager, Last tragen, Kochen, Weitergehen |
| 8 | Wetter und Gelände |
| 8 | jemand spricht, mindestens fünf verschiedene Charaktere |
| 4 | bekannte Stellen, nur Sicheres aus `verfahren/BERUEHMTE_STELLEN.md` |
| 4 | heiter oder ruhig |

Darin mindestens sechs allein, sechs ohne Seil oder ohne Gipfel (Arbeitstag, Umkehr), vier in einer Expedition, vier an einer Wand. Fünf Lagen bekommen zwei Fassungen, damit man sieht, wie sich Fassungen unterscheiden. Zusammen bleiben es 40 Texte.

**Werte:** Als hätte das Spiel sie schon mitgegeben, so wie es in der Textliste bei der Lage steht. Mit echten Namen, Orten, Uhrzeiten und Metern ausgeschrieben, damit es sich liest wie im Spiel. Keine echten lebenden Personen.

**Sprachen:** Englisch zuerst, alle 40. Danach Deutsch, frei nach denselben Regeln geschrieben, nicht übersetzt. In beiden Sprachen keine Gedankenstriche.

**Ergebnis:** `spiel/TEXTPROBEN.md`. Je Text: Nummer, Lage in einem Satz auf Deutsch (wer, wo, wann, was ist passiert), Englisch, Deutsch. Keine Erklärungen, warum ein Text gut ist. Am Ende eine kurze Liste, wo eine Regel in `TEXTREGELN.md` beim Schreiben im Weg stand.

# Zweite Runde (31.12.2026, freigegeben, Chat TEXTE)

Der Auftraggeber hat zu den ersten 40 zwei Dinge gesagt. Beides wird jetzt an zehn Lagen gezeigt, bevor alles geschrieben wird.

1. **Der Ort kommt aus der Karte.** Kein Text baut einen Berg oder Ort fest ein. Drei Stufen, die beste vorhandene gewinnt:
   - **Name:** Die Karte kennt den Ort, an dem man ist oder der als Nächstes kommt.
   - **Gelände:** Sie kennt nur die Art des Abschnitts (Kamin, Rinne, Grat, Platte, Firnhang, Band), den eigenen und den nächsten.
   - **Gemessen:** Höhe, Meter bis zum nächsten Platz, Himmelsrichtung, Name des Gipfels gegenüber.
   Der Text behauptet nur, was die Karte weiß.
2. **Vor der Entscheidung aufhören** (Regel 6 in `TEXTREGELN.md`, neu). Was der Spieler tut, entscheidet er danach selbst.

**Zehn Lagen aus der ersten Runde:** 1, 3, 6, 10, 14, 17, 22, 23, 25, 34. Nummer 34 zeigt eine bekannte Stelle, dort sind Gelände und Gemessen dieselbe Lage auf einer Route ohne bekannte Stelle.

**Je Lage:** die Vorlage mit Platzhaltern (Englisch und Deutsch), darunter drei ausgeschriebene Beispiele, je eines für Name, Gelände und Gemessen, auf drei verschiedenen Bergen. Gibt es danach eine Wahl für den Spieler, stehen ihre Antworten darunter, und zu einer der Antworten der Folgetext. Bei 3 und 6 zu jeder Antwort.

**Wendungen:** Für die benutzten Orte und Geländearten die fertigen Wendungen in beiden Sprachen als kleine Tabelle: wo, wohin, von wo, mit Artikel und Fall. Dazu ein Vorschlag, wie viele Wendungen es im Ganzen braucht. Geländearten stehen in `spiel/texte/gegenden.de.json` und in den Abschnitten der Karten, kurze Namen in `daten/namen_am_berg.json`. Diese beiden Dateien und `routen.json` darf man dafür ansehen.

**Deutsch:** Der Erzähler schreibt neutrales Hochdeutsch, ohne süddeutsche Wörter und Wendungen. Mundart nur, wenn jemand spricht, der von dort kommt, und nur ein Wort. Bergsteigerwörter (Firn, Kar, Kamin, Stand) bleiben. Das ist ein Vorschlag des Betreuers, der Auftraggeber sieht es an den Proben.

**Ergebnis:** `spiel/TEXTPROBEN_2.md`, am Ende wieder die kurze Liste, wo eine Regel im Weg stand und wo ein Wert fehlt.

# Dritte Runde (01.01.2027, freigegeben, Chat TEXTE)

**Urteil des Auftraggebers zur zweiten Runde:** viel besser, teils ein bisschen holprig. Der Ton ist damit entschieden. Diese Runde probt nur noch, ob die Texte auch beim zehnten Mal gut sind.

1. **Drei häufige Lagen mit je acht Fassungen:** 10 (Rast), 1 (Sturz in den Haken), 17 (Regen in der Wand). Regel 7: In jeder Fassung geschieht etwas anderes. Es darf nicht jedes Mal die linke Ferse, die linke Hand oder der nasse Ärmel sein. Finden sich keine acht verschiedenen Dinge, weniger schreiben und sagen, woran es lag. Je Fassung die Bedingung, unter der sie passt.
2. **Eine Tour am Stück:** Eiger Nordwand, August 1966, mit Anton, von 3 Uhr früh bis zum Biwak, rund 25 Meldungen, so wie man sie im Spiel nacheinander liest. Ruhige und gefährliche gemischt, mindestens drei Entscheidungen des Spielers mit Antworten und Folgetext. Orte aus der Karte. Darunter mindestens zwei Fassungen aus Punkt 1.
3. **Neu schreiben:** Lage 1 („kommst 9 m tiefer zum Hängen“ sagt niemand) und Lage 23 (klingt nach Navigationsgerät).

**Darauf achten:** nicht jede Meldung beginnt mit Ort oder Uhrzeit, der Satzbau wechselt, nicht jede Meldung hat drei Sätze, Zahlen nur, wenn sie dem Spieler etwas nützen. Zum Schluss die Tour einmal am Stück lesen und aufschreiben, was sich wiederholt hat und geändert wurde.

**Ergebnis:** `spiel/TEXTPROBEN_3.md`, die Tour zuerst. Je Meldung Englisch, darunter Deutsch.

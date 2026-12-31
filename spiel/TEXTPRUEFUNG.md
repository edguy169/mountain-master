# Textprotokoll v2, Teil 2: Prüfen

Stand 31.12.2026. Nur für den Prüfer und den Auftraggeber. Der Schreiber bekommt Teil 1 (`spiel/TEXTREGELN.md`) und je Text die Nummer und die Frage, nie diese Liste.

## 1. Was die Leute stört, und wie es bei uns aussieht

Gezählt mit `spiel/texte_zaehlen.py` in 2.293 Texten am Berg (31.12.2026). Zusätzlich 60 zufällige von Hand gelesen, rund 40 davon müssen neu.

| Nr. | Was stört | Bei uns | Beispiel aus unserem Spiel | Was der Prüfer fragt |
|---|---|---|---|---|
| 1 | **Pointe am Schluss.** Der letzte Satz soll klug klingen. In Listen von Lektoren eines der sichersten Zeichen | 42 % enden mit einem Satz bis 7 Wörter, 20 % kommentieren im letzten Satz | „It was not even angry.“ | Fehlt etwas, wenn der letzte Satz weg ist? Wenn nein, weg damit |
| 2 | **Schein-Tiefe, Lebensweisheit** | 4 % nach Zählung, von Hand mehr | „Nothing happens, which is the best thing that can happen.“ | Könnte der Satz auf einem Kalender stehen? |
| 3 | **Erst verneinen, dann behaupten.** Das am häufigsten genannte Zeichen überhaupt, auf Reddit regelrecht verhasst | 1 % | „It is not healing, it is doing the opposite.“ | Hat jemand das Verneinte behauptet? |
| 4 | **Schiefe Vergleiche.** Klingen gut, stimmen beim zweiten Lesen nicht | 4 % | „The screw is standing in it like a spoon.“ | Sieht man danach besser, was los ist? |
| 5 | **Dinge mit Willen** | Zählung findet nur 1 %, von Hand deutlich mehr | „The good weather has had enough. You can see it packing.“ | Tut hier ein Ding etwas, das nur Menschen tun? |
| 6 | **Dreierreihe aus Gewohnheit** | 8 % | „thin, black in the face, and alive“ | Sind es wirklich drei Dinge? |
| 7 | **Stakkato.** Kurze Sätze hintereinander für Dramatik | 6 % | „Boots off.“ und Ähnliches | Hängen die Sätze zusammen und stehen trotzdem getrennt? |
| 8 | **Gleicher Takt.** Alles gleich lang und gleich gebaut | 74 % haben genau zwei Sätze, 44 % fangen mit You oder dem Namen an | erst Aussage, dann Dreh | Zehn Texte am Stück lesen. Hört man das Muster? |
| 9 | **Vage bleiben.** Gut gebaute Sätze ohne Inhalt | Nur 5 % nennen Ort, Uhrzeit oder Zahl, 17 % sagen nobody, somebody, something oder nothing | „Something is not where it should be.“ | Weiß man danach, was passiert ist? |
| 10 | **Rätsel statt Auskunft** | von Hand oft, vor allem bei Sturz und Tod | „There is a great deal of air, and it is all yours.“ | Würde ein Zwölfjähriger verstehen, dass er abstürzt? |
| 11 | **Alle reden gleich,** schlagfertig und ruhig | oft | „I'd give my left boot for a fried egg. The right one, if there's bacon.“ | Name abdecken. Hört man, wer spricht? |
| 12 | **Gefühle über Körperzeichen,** Atem, Blick, Zittern | mittel | „You try to look as if you had expected it.“ | Geschieht etwas, oder schaut nur einer? |
| 13 | **Wetter und Berg spiegeln die Stimmung** | mittel | „This is not your day. You know it, and the mountain knows it.“ | Ist das Beobachtung oder Kulisse? |
| 14 | **Glattes Ende.** Alles löst sich auf | selten | „That is good.“ | Tröstet der Text ungefragt? |
| 15 | **Überhöhung.** Kleines wird bedeutend | mittel | „It is the hardest work there is, and nobody sees you do it.“ | Ist die Lage wirklich so groß? |
| 16 | **Passt nicht zur Lage.** Spieler nehmen das als Beweis, dass keiner gelesen hat, und misstrauen danach dem ganzen Spiel | aus den Spielnotizen bekannt | Knoten beim Free Solo | Bedingungen gegen den Text halten |
| 17 | **Übersetztes Englisch** und keine Kurzformen | oft | „The stand goes.“ (belay) | Würde ein englischer Kletterer das sagen? |
| 18 | **Modewörter** (delve, testament, tapestry, whisper, dance, relentless) und Gedankenstriche | kommen kaum vor | | Nur zählen |

**Nicht verwechseln.** Ein kurzer Satz, ein Vergleich oder eine Dreierreihe ist für sich nichts Schlechtes, Menschen schreiben das auch. Störend wird es durch die Häufung. Deshalb gibt es keine verbotenen Wörter, sondern Zählung und Lesen. Wer nur die Zählung drückt, ersetzt eine Masche durch die nächste.

## 2. Warum unsere Texte so geworden sind

1. **289 von 329 Ereignissen am Berg geben dem Text nichts mit** außer Namen. Beim Sturz kennt der Text weder Ursache noch Höhe noch Verletzung. Wer nichts weiß, macht Sprüche.
2. **Die Vorbilder waren selbst Sprüche.** Das Feld `beispiel` in der Ereignisliste steckt voller Pointen („Schuhe aus. Mehr verlangst du nicht vom Leben“), und der Auftrag hieß, so zu schreiben.
3. **Acht Fassungen auf Vorrat** für Lagen, in denen immer dasselbe geschieht. Der Unterschied kann dann nur noch im Witz liegen.

Mit neuen Sätzen allein kommt derselbe Ton zurück. Darum zuerst die Werte, dann die Texte.

## 3. Ablauf

| Schritt | Wer | Was |
|---|---|---|
| 1 | Programmierer | Den Ereignissen mitgeben, was das Spiel schon weiß: Ursache, Meter, Verletzung, Ort, Uhrzeit, Gerät, Gegenüber. Beginnt mit Sturz, Absturz, Tod, Verletzung, Treffer, Rettung, Nicht geschafft, Umkehr |
| 2 | Schreiber | 40 Proben nach Teil 1, gemischt: 8 Unfall und Tod, 8 Alltag, 8 Wetter und Gelände, 8 Gesprochenes, 4 bekannte Stellen, 4 heiter oder ruhig |
| 3 | Prüfer (anderer Chat) | Abschnitt 4, dann zurück oder weiter |
| 4 | Auftraggeber | Liest die 40. Seine Anmerkungen werden Regeln in Teil 1 |
| 5 | Schreiber | Rest in Paketen zu 100, häufige Ereignisse zuerst. Der erste schlechte Text wird sofort ersetzt, sonst schreibt er sich selbst ab |
| 6 | Prüfer | Jedes Paket. Alte Texte bleiben, bis das neue Paket angenommen ist |
| 7 | Deutsch | Erst nach dem Englischen, frei nach Teil 1 geschrieben, nicht wörtlich übersetzt |

Gute alte Texte bleiben stehen. Wer schreibt, muss nicht alles ändern.

## 4. Prüfung je Paket

1. **Lesen, blind.** Der Prüfer sieht nur Lage und Text, nicht ob alt oder neu. Je Text fünf Fragen, jede mit Ja oder Nein:
   - Weiß ich, was passiert ist und warum?
   - Ist der letzte Satz nötig?
   - Stimmt jedes Wort mit der Lage überein?
   - Würde ein Kletterer es so sagen?
   - Kann ich es zum zehnten Mal lesen, ohne dass es nervt?
   Ein Nein genügt für „neu schreiben“.
2. **Am Stück lesen.** 30 Texte in der Reihenfolge einer echten Tour. Fällt ein Muster auf, geht das Paket zurück, auch wenn jeder Text für sich gut ist.
3. **Zählen** mit `python3 spiel/texte_zaehlen.py`. Startwerte, nach den 40 Proben anpassen:

| Was | Heute | Höchstens |
|---|---|---|
| Schlusssatz kommentiert | 20 % | 3 % |
| Kurzer Schlusssatz | 42 % | 20 % |
| Angehängtes „, and …“ am Ende | 11 % | 3 % |
| nobody, somebody, something, nothing | 17 % | 5 % |
| Vergleich | 4 % | 1 % |
| Dreierreihe | 8 % | 4 % |
| Verneint, dann behauptet, Lebensweisheit, Dinge mit Willen | 1 bis 4 % | 0, außer jemand sagt es und es passt zu ihm |
| Nennt Ort, Uhrzeit, Zahl oder eine Ursache | 5 % (ohne Ursache) | mindestens 40 % |

4. **Mischprobe.** 10 neue Texte unter 10 alte mischen und dem Auftraggeber zeigen. Er soll sagen, welche nach KI klingen.

## 5. Woher das kommt

| Quelle | Was daraus stammt |
|---|---|
| Yahoo Tech, Zusammenfassung von Reddit-Diskussionen (yahoo.com/news/articles/forget-em-dash-redditors-share-213114718.html) | 3, 7, gestellte Fragen, Ankündigungen |
| Matthew Vollmer, A Field Guide to AI Tells (matthewvollmer.substack.com), sammelt Aussagen von Lektoren und Studien | 1, 2, 6, 8, 9, 11, 13, 14, 15 |
| Thing of Things, On the AI Fiction Turing Test, mit Lesern besprochene KI-Geschichten | 4, 10, Details ohne Folge, Schlusspointe ohne Grund |
| Justis Mills, AI can't write good fiction | 4, 9, immer die naheliegendste Wahl |
| Player Perceptions of Generative AI in Games, Auswertung von 508.192 Steam-Bewertungen (arxiv.org/html/2608.11539v1) | 16, ein Fehler färbt auf das ganze Spiel ab |
| Carnegie Mellon, Studie in PNAS 2025, und University College Cork 2025 | 8, gleichförmiger Stil über alle Textarten |
| Slop-Liste nach Modellen aus Rollenspiel-Foren (promptplay.io) und AI Clichés Corpus (aistoryhub.co) | 12, 18, und dass genannte Verbote das Verbotene eher hervorrufen |
| Writing Standards von ClanGen, einem Spiel mit Zufallsereignissen wie unserem (clangen.io/docs) | kurz und klar, weil man es oft liest, ein scharfes Detail, muss zu jeder Lage passen |
| Failbetter Games, Narrative Snippets | Länge bei Texten, die wiederkommen |
| Eigene Zählung und Handprobe | Spalte „Bei uns“, Abschnitt 2 |

**Grenze.** Reddit selbst ließ sich nicht öffnen, die Aussagen von dort kommen aus Zusammenfassungen. Auch die Seite der Wikipedia ging nicht auf, ihre Liste ist über v1 und über Berichte darüber eingeflossen.

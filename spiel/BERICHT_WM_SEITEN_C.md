# Bericht WM-SEITEN, Teil C, die Leute (WM-LEUTE, 01.01.2027)

Alle sechs Punkte sind gebaut. Jede Seite ist über die echten Knöpfe bedient, in 1280 mal 720 und 1920 mal 1080, auf Englisch und Deutsch, nichts ist abgeschnitten.

## Was man jetzt machen kann

1. Jeden Kletterer ansehen, sich selbst, andere und Tote, mit Profil und Geschichte.
2. Alle Kletterer durchsuchen, filtern und sortieren.
3. Im Profil sehen, wie man zueinander steht, und miteinander reden. Geht etwas nicht, steht der Grund vorher da. Die Antwort steht gleich auf der Seite.
4. Die eigene Geschichte, das Leben und das Tagebuch nachlesen.
5. Aufhören oder sterben, den Rückblick lesen und mit jemand Neuem oder dem eigenen Kind weiterspielen.
6. Eine Karriere beginnen, aus der Kindheit heraus oder gleich als Erwachsener.

## Was ich dabei geändert habe

- Eine Frage aus der Karriere ging auch über den Einstellungen im Hauptmenü auf. Das ist weg.
- Ein neuer Kletterer mitten im Jahr war bis zu ein Jahr älter, als auf der Seite stand. Jetzt stimmt es.
- Im Kern des World Mode kamen nur Auskünfte dazu, die nichts verändern, und das Ausrechnen von What happened after. Alles steht in `BRUECKE.md`.

## Fragen mit Vorschlag

1. **Eine alte Tour nachlesen.** Das Spiel hebt nur die Eckdaten auf, nicht den Ablauf Tag für Tag. Vorschlag: bei eigenen Touren den Bericht mit aufheben (Anfrage 117).
2. **Die Farbe hinter dem Gesicht** zeigt auch bei Fremden, wie es ihnen gerade geht. Das kann die Figur eigentlich nicht wissen. Vorschlag: nur bei Leuten, die man kennt, bei Fremden immer die normale Farbe.
3. **Direkt aus dem Profil einladen** wie im Entwurf geht noch nicht. Der Knopf merkt vor, dass man bei der nächsten Fahrt zuerst dort fragt. Vorschlag: so lassen, eingeladen wird beim Planen.
4. **Startgeld.** Im Konzept stehen keine Beträge. Vorschlag steht in `ZAHLEN_OFFEN.md`.

## Was nicht dazugehört und noch fehlt

- Die Freunde im Wochenplan und die Warnung der Familie beim Planen (Anfrage 56, Punkte 4 und 7).
- Die Liste der Spielstände baut S6 (Anfrage 7). Bis dahin überschreibt eine neue Karriere den einen Spielstand.

## Geprüft

Feste Prüfungen: `LeuteseitenTests` (9), `KarriereseitenTests` (3). Ansehen ändert nichts, bei anderen steht nie eine Zahl, jeder Grund stimmt mit dem überein, was beim Drücken geschieht, Laden erhält alles. Mit 1.000 Leuten steht jede Seite in höchstens 0,2 Sekunden. Bedienung im Fenster: `probe_wm_leute.py`.

Nicht im Fenster geklickt, sondern nur im Rechenkern geprüft: der Übergang aus der Kindheit in die Welt (über Start at 18). Die Zeilen auf dem Bild zu What happened after sind Beispiele, ein echter Tod am Berg mit dieser Seite danach ist noch nicht im Fenster durchgespielt.

Rot, aber nicht von diesem Teil: `SeitenTests.Tausende_zufaellige_Klicks` (die Teamseite der einzelnen Tour braucht länger als 0,2 Sekunden, auf dem Stand davor genauso), `KindheitSeitenTests.Dasselbe_Gesicht` (Prüfung passt nicht mehr zu den neuen Porträtfarben, S6) und `AbenteuertexteTests.In_jeder_Gegend` (fehlende Sätze, schon länger bekannt).

## Bilder

**Climbers, du selbst.** Können mit Balken und Zahlen, Charakter, Gesundheit, beste Touren.

![Climbers, du selbst](fotos/wm/wm_climbers_you.jpg)

**Climbers, jemand anderes.** Alles in Worten, und nur, was die Figur weiß.

![Climbers, jemand anderes](fotos/wm/wm_climbers_friend.jpg)

**Climbers, Tote.** Auch die Toten von vor 1963, aus der besten Zeit.

![Climbers, Tote](fotos/wm/wm_climber_dead_profile.jpg)

**Geschichte.** Touren und Leben, zum Filtern und Umdrehen.

![Geschichte](fotos/wm/wm_your_history.jpg)

**Eine Tour nachlesen.** Was die Chronik davon weiß.

![Eine Tour nachlesen](fotos/wm/wm_your_climb.jpg)

**Tagebuch.** Die letzten Zeilen aus dem Alltag.

![Tagebuch](fotos/wm/wm_diary.jpg)

**Du und jemand anderes.** Nach der nächsten Tour, nach Plänen, Bergen und Fotos fragen, entschuldigen, Mentor, Treffen.

![Du und jemand anderes](fotos/wm/wm_friend_talk.jpg)

**Privatleben.** Partner, Kinder, zusammen wegfahren, aufhören.

![Privatleben](fotos/wm/wm_private_life.jpg)

**Alle Kletterer.** Suchen, sechs Filter, jedes Land, jede Spalte sortiert.

![Alle Kletterer](fotos/wm/wm_all_climbers.jpg)

**Karriereende.** Rückblick und wie es weitergeht.

![Karriereende](fotos/wm/wm_career_end.jpg)

**What happened after.** Erst nach dem Beenden.

![What happened after](fotos/wm/wm_what_happened_after.jpg)

**Neue Karriere.** Kindheit, mit 18 oder als Erwachsener, und ob der Tod endgültig ist.

![Neue Karriere](fotos/wm/wm_new_career.jpg)

**Als Erwachsener anfangen.** Jedes Land, 18 bis 23, Beruf und Startgeld.

![Als Erwachsener anfangen](fotos/wm/wm_start_as_adult.jpg)

**Als eigenes Kind weiter.** In derselben Welt.

![Als eigenes Kind weiter](fotos/wm/wm_as_your_child.jpg)


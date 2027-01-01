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

Die vier Fragen aus Teil C sind entschieden und eingebaut, siehe Nacharbeit.

## Nacharbeit (01.01.2027)

Alle zehn Punkte und die drei Entscheidungen sind drin.

| Punkt | Was jetzt da ist |
|---|---|
| Neue Karriere | Zwei Karten, als Kind oder als Erwachsener. „Start at 18“ sieht der Spieler nicht mehr |
| Startgeld | Nicht mehr wählbar. Gewürfelt nach Beruf und Alter wie bei allen anderen |
| Knöpfe | Keine Erklärung mehr daneben. Geblieben sind Preise, zwei Warnungen (schlecht über jemanden reden, mit dem Klettern aufhören) und der Grund, warum etwas nicht geht |
| Einladen | „Invite on a climb“ öffnet die Planung, der Gefragte ist im Team und bleibt es, egal welcher Berg es wird |
| Wer bei den Kindern bleibt | Mit Namen, und nur, was gerade geht. Ist Anna zuhause, steht dort nur „Anna goes back to work“. Auch die Frage nach der Babypause nennt jetzt Namen |
| „wrote to you“ | Nur solange ein Brief ungelesen in der Post liegt |
| Artikel | „on the Eiger“, aber „on Mount Everest“, auf Deutsch „am Eiger“ und „an der Jungfrau“, in allen Sätzen der Karriere |
| Farbe hinter dem Gesicht | Bei Freunden, Bekannten aus der Nähe und Leuten auf derselben Tour wie heute, bei anderen Bekannten wie beim letzten Mal, bei Fremden normal |
| Bericht eigener Touren | Wird aufgehoben, mit Tagebuch. Zu lesen unter History |
| Freunde und Familie | Freunde und Seilpartner kann man im Wochenplan wählen (hat S6 gebaut, nachgesehen). Beim Planen und auf der geplanten Fahrt steht, was der Partner dazu sagt |
| Erbe | Gilt für alle Kletterer, wie im Auftrag. Geprüft ist, dass genau so viel verteilt wird, wie da war |
| Echter Tod | Im Fenster gespielt: am Eiger abgestürzt, Bericht, Rückblick, What happened after, und in einem zweiten Lauf weiter als Tochter |
| Porträtprüfung | War schon angepasst, läuft |

**Beim Durchspielen gefunden und behoben**

- Auf dem Knopf stand „your daughter Hester“, danach hieß sie Hedwig. Jetzt behält das Kind seinen Namen.
- Mit dem Kind eines chinesischen Kletterers ging es zwischen 1966 und dem Ende der Sperre gar nicht weiter. Jetzt geht es.
- Bei einem Toten stand oben noch „On the way home“.

**Aufgefallen, nicht von diesem Auftrag.** Plant jemand aus China eine Tour in die Alpen, steht dort „Permit: Not needed“ in Orange und daneben „You will not get a permit“. Gemeint ist wohl, dass er nicht ausreisen darf. Steht für WM-ZEIT in `BRUECKE.md`.

## Fragen mit Vorschlag

1. **Kredit auf dem Haus.** Er zählt beim Erbe als Schuld. Reicht das Geld nicht dafür, erbt niemand etwas, auch das Haus nicht. Vorschlag: Der Kredit geht mit dem Haus an den Erben, nur die anderen Schulden werden vorher bezahlt. Gebaut ist die Regel wörtlich.
2. **Ein Haus, mehrere Kinder,** oder der Erbe hat schon ein eigenes. Gebaut: Es wird verkauft und das Geld geteilt. Vorschlag: so lassen.
3. **Partner** ist jeder, mit dem man zusammen ist, auch ohne Hochzeit und ohne gemeinsame Wohnung. Vorschlag: nur wer verheiratet ist oder zusammen wohnt.
4. **Auto, Bücher und Bilder** kommen in der Regel nicht vor und verfallen. Vorschlag: so lassen.

## Geprüft

Feste Prüfungen: `LeuteseitenTests` (9), `KarriereseitenTests` (3). Ansehen ändert nichts, bei anderen steht nie eine Zahl, jeder Grund stimmt mit dem überein, was beim Drücken geschieht, Laden erhält alles. Mit 1.000 Leuten steht jede Seite in höchstens 0,2 Sekunden. Bedienung im Fenster: `probe_wm_leute.py`.

Nacharbeit: `ErbeTests` (7), `TodAmBergTests` (1), `BergartikelTests` (1), `LeuteseitenTests` (12), `WeiterspielenTests` (5). Im Fenster alle Abläufe aus `probe_wm_leute.py`, in beiden Sprachen und Größen, der Tod am Berg auf Englisch in groß.

Nicht im Fenster geklickt: der Übergang aus der ganzen Kindheit in die Welt, der ist nur im Rechenkern geprüft. Einen Gesamtlauf aller Prüfungen habe ich nicht gemacht, nur die betroffenen.

Rot, aber nicht von diesem Teil: `SeitenTests.Tausende_zufaellige_Klicks` (Teamseite der einzelnen Tour, zuletzt bei Teil C gelaufen) und `AbenteuertexteTests.In_jeder_Gegend` (fehlende Sätze, schon länger bekannt).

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

**What happened after.** Erst nach dem Beenden, hier nach einem echten Absturz.

![What happened after](fotos/wm/wm_death_what_happened_after.jpg)

**Neue Karriere.** Als Kind oder als Erwachsener, und ob der Tod endgültig ist.

![Neue Karriere](fotos/wm/wm_new_career.jpg)

**Als Erwachsener anfangen.** Jedes Land, 18 bis 23, mit Beruf.

![Als Erwachsener anfangen](fotos/wm/wm_start_as_adult.jpg)

**Als eigenes Kind weiter.** In derselben Welt.

![Als eigenes Kind weiter](fotos/wm/wm_as_your_child.jpg)

**Einladen.** Erst wohin, dann der Plan mit ihr im Team.

![Einladen](fotos/wm/wm_invite_planned.jpg)

**Die Partnerin sagt etwas zum Plan.**

![Warnung beim Planen](fotos/wm/wm_partner_warns.jpg)

**Der aufgehobene Bericht der letzten Tour.**

![Bericht](fotos/wm/wm_death_climb_to_read.jpg)

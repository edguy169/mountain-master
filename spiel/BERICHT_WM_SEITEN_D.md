# Bericht WM-SEITEN Teil D: Seiten aus den Entwürfen, Welt und Berg, Spielstände (Chat S6, 01.01.2027)

## Kurz

- Alle Seiten aus den 13 Entwürfen sind im Spiel, dazu Welt, Berg mit Geschichte und Mentoren. Der World Mode bleibt im Menü gesperrt.
- Jede Seite ist von Zuhause, Welt, Kletterer oder Planung aus erreichbar und hat einen Weg zurück.
- Der Grund hinter jedem Kopf zeigt den Zustand, entschieden an einer Stelle im Kern.
- Jede Tour und jede Karriere hat ihren eigenen Spielstand. Load zeigt eine Liste.
- An den Regeln ist nichts geändert, nur eine Todesnachricht hält das Spiel jetzt an, so wie verlangt.

## Je Seite ein Bild

Alle in `spiel/fotos/wm/`, Englisch in 1920x1080, mit `_de` auf Deutsch in 1280x720.

| Seite | Bild |
|---|---|
| Zuhause mit den neuen Wegen | `wm_home.jpg` |
| Ausrüstung (daheim, eingelagert, dabei) | `wm_gear.jpg`, `wm_gear_stored.jpg`, `wm_gear_with_you.jpg` |
| Deine Woche | `wm_week.jpg`, `wm_week_one_day.jpg` |
| Arbeit und Geld, mit laufender Arbeit | `wm_work.jpg`, `wm_work_deal.jpg` |
| Blatt Kredit | `wm_loan.jpg` |
| Blatt Bücher und Filme | `wm_books.jpg`, `wm_books_deal.jpg` |
| Wohnen und umziehen | `wm_flat.jpg`, `wm_moving.jpg` |
| Familie | `wm_family.jpg` |
| Tagebuch | `wm_diary_book.jpg` |
| Post | `wm_mail.jpg`, `wm_mail_offer.jpg`, `wm_mail_answer.jpg` |
| Kalender | `wm_calendar.jpg` |
| Zeitung | `wm_news.jpg` |
| Genehmigungen | `wm_permits.jpg` |
| Expedition leiten | `wm_lead.jpg`, `wm_lead_ask.jpg` |
| Vereine und Stiftungen | `wm_clubs.jpg` |
| Hall of Fame | `wm_hall_of_fame.jpg`, `wm_hall_of_fame_early.jpg` |
| Mentoren | `wm_mentors.jpg` |
| Welt | `wm_world.jpg`, `wm_world_friends.jpg`, `wm_world_search.jpg` |
| Ein Berg mit Geschichte | `wm_mountain.jpg`, `wm_mountain_climbs.jpg`, `wm_mountain_news.jpg` |
| Spielstände | `wm_saved_games.jpg` (nur Englisch) |

## Die Änderungen an den Entwürfen

| Verlangt | So ist es |
|---|---|
| Keine eigene Stiftung | Es gibt nur Vereine und Stiftungen, die man um Geld bittet |
| Post nur mit Einladungen, Antworten und Angeboten | Alles andere steht im Tagebuch, auch Gerüchte, dort mit einem Knopf zum Planen |
| Gelesen und ungelesen | Ein Brief gilt erst als gelesen, wenn man ihn anklickt. Nur die Seite zu öffnen ändert nichts |
| Briefe in der Ichform | Ja, mit schlichten Arbeitssätzen für TEXTE (`karriere_post.ich_...`) |
| Bücher und Filme, Kredit | Kasten und eine Zeile, beide öffnen ein Blatt über der Seite |
| Schreiben im Wochenplan | Ja, nur mit laufendem Buchvertrag (Merkliste 59) |
| Einzelne Teile beim Eingelagerten | Die Seite kann es, der Kern liefert noch keine (Merkliste 58) |
| Sperre ohne Genehmigung | Kommt aus dem Kern |
| Gesicht für frühere Tote | Ja, aus dem Namen gewürfelt und immer gleich, auch auf der Seite Kletterer |

## Fragen mit Vorschlag

1. **Mittelschwere Verletzung.** Deine Farben nennen leicht und schwer verletzt. Was dazwischen liegt, ist jetzt Gelb. Vorschlag: so lassen.
2. **Ab wann ist jemand müde?** Der Kern kennt dafür keine Grenze. Gelb gilt jetzt unter 40 von 100 bei der Verfassung. Vorschlag: so lassen.
3. **Eingelagertes heimschicken oder verschenken.** Beides geht bisher nur als Frage nach einer Expedition. Die Knöpfe stehen da und sagen das. Vorschlag: mit Merkliste 58 bauen.
4. **Was ist unterwegs dabei?** Der Kern weiß nur, was man besitzt, nicht wo es liegt. Die Seite zeigt unterwegs alles. Vorschlag: auch mit Merkliste 58.
5. **Amt im Verein abgeben.** Das kann der Kern noch nicht, deshalb fehlt der Knopf. Vorschlag: der Chat, der den Kern behebt, baut es dazu.
6. **Nur ein Spielstand da.** Load lädt ihn dann gleich, ohne Liste. Vorschlag: so lassen.

## Aufgefallen

- Im Beispielleben kam in zwei Versuchen mit 60 und 90 Tagen keine einzige Einladung von selbst, obwohl die Figur fünf Freunde hat. Geplant war eine Expedition im Jahr darauf. Ob das so gedacht ist, habe ich nicht untersucht. Für die Bilder der Post habe ich Einladung, Angebot und Antworten selbst hineingelegt.
- Der Monat in einer Einladung bleibt in der Sprache, in der sie ankam. Wer danach umschaltet, liest „im July“.
- Die Partnerin Heike hat im Bild einen Männerhut. Der Kopf kommt aus dem Spiel, ich habe ihn nicht geändert.
- Die Zeitung nennt viele kleine Klettergärten. Das kommt aus dem Kern.

## Prüfungen

- Neu sind vier feste Prüfungen (`LebensseitenTests`): Öffnen und Verlassen ändert den Spielstand nicht, jeder Knopf geht, Kaufen und Woche wirken, Post und Genehmigung. In der Probe mit allen Knöpfen sind zwei ausgenommen: Absagen und die Routen in 3D.
- Im Fenster läuft ein ganzer Weg über die echten Knöpfe, in beiden Größen und Sprachen, ohne Meldung (`--nur wm_welt`).
- Nur die betroffenen Prüfungen sind gelaufen, kein Gesamtlauf. Grün sind Ruhm, Porträtfarben, Spielstände, kleine Seiten, Kindheit, Karriereende, die Brücke und alle Seiten der Karriere.
- `Eine_gesperrte_Liste_der_Gegenden_wird_gemeldet` ist auf meinem Rechner rot, weil dort ein Kartenordner neben den Testdateien liegt. In einem leeren Ordner ist sie grün.
- Weiter rot und nicht von diesem Teil ist `AbenteuertexteTests.In_jeder_Gegend_passen_mindestens_zwei`, zwei fehlende Sätze für den Textchat.
- `Zufaellige_Klicks_mit_Spielstand_verlieren_nie_etwas` war einmal rot, weil das Würfeln eines Teams bis zu 2 Sekunden dauerte, im letzten Lauf grün. Das Zeitproblem ist bekannt (S4e in `BRUECKE.md`).

- Mitbehoben: In der Kindheit stand seit den neuen Artikeln vor Bergen eine leere Stelle statt des Bergnamens.

## Zahlen

Für das Spiel sind keine neuen dazugekommen. Für die Anzeige hebt der Spielstand höchstens 60 beantwortete Bitten auf.

## Anfragen

Erledigt sind 7, 42, 44, 45, 47, 78, 86, 102, 103, 104, 106 bis 110 und 112. Zum Teil 56, 100, 105 und 111. Offen bleibt 101.

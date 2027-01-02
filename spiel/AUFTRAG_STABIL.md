# Auftrag STABIL, alle Prüfungen grün (Betreuer, 02.01.2027, 10:45, Chat 5H)

In der Nacht haben 15 Chats gleichzeitig gebaut. Jeder nennt rote Prüfungen, „die anderen gehören“ (BERICHT_FIX15_B: 41, WM_LUECKEN_A: rund 50). Ab jetzt gehören sie einem Chat.

1. **Umgebung zuerst:** beide Projekte holen, `MM_KARTEN` auf die Karten zeigen lassen, damit keine Prüfung wegen fehlender Karten rot ist oder übersprungen wird. Zahl der übersprungenen Prüfungen nennen.
2. **Ganzer Lauf in Stücken** unter 20 Minuten, bei knappem Speicher einzeln. Liste aller roten in `spiel/ROTE_PRUEFUNGEN.md` mit Ursache: Spiel falsch, Prüfung veraltet, zu langsam, Umgebung.
3. **Zuerst der Absturz** in `Entscheidung.Stimme` nach dem Laden einer Tour (`ZwillingTests`). Der Fehler steckt noch drin, auch wenn die Prüfung ihn nicht mehr trifft.
4. **Dann alle roten beheben.** Ist die Prüfung veraltet, anpassen und den Grund dazuschreiben. Nie eine Prüfung weicher machen, nur damit sie grün wird.
5. **Langsame:** jede über 20 Minuten umbauen (`WeltTests.Nach_fuenfzig_Jahren`), der ganze Lauf soll in Stücken von höchstens 20 Minuten gehen, mit einem Befehl je Stück.
6. **Speicher:** Das Spiel wächst nach einigen Spieljahren auf 3 bis 5 GB (`BERICHT_REDWM_1.md`, Nebenbeobachtungen). Ursache suchen und beheben.
7. Gehört eine Stelle einem Chat, der gerade daran baut, kurz in der Brücke absprechen, trotzdem selbst beheben, wenn es klein ist.

Bericht `spiel/BERICHT_STABIL.md`.

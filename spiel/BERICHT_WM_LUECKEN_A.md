# WM LÜCKEN, Teil A: Geld, Wohnen, Alltag (Chat 5A, 02.01.2027)

## Kurz

Alle 19 Nummern aus Teil A sind erledigt. Achtzehn habe ich gebaut, F17 gab es schon. Zu jeder gebauten Gruppe gibt es eine feste Prüfung (`kern.tests/Karriere/Beheben/LueckenATests.cs`).

## Je Nummer

| Nummer | Was jetzt geht |
|---|---|
| F15 | Beim Wohnungskauf wählt der Spieler, ob und wie viel er leiht, und sieht vorher Rate, Rest im Monat und was auf dem Konto bleibt, auch wenn der Partner den Kauf anregt. |
| F7 | Nach einer Trennung entscheidet er, ob er das Zuhause behält und den anderen auszahlt oder ob verkauft wird. |
| F8 | Mehrere Kinder kann er an einem Tag mitnehmen und den Tag selbst wählen. |
| F11 | Fehlt ihm als Leiter Geld, kann er kleiner gehen oder um ein Jahr verschieben. |
| F12 | Bei Lesungen sieht er, wie viele Urlaubstage sie kosten, oder trägt die Tage selbst ein. |
| F17 | War schon da, geführte Gipfel bringen bereits Ansehen. |
| F18 | Bei Wohnung und Essen steht, was es mit der Erholung macht. |
| F20 | Wer in die Alpen will, wird gefragt, ob er dem Alpenverein beitritt, und findet den Beitritt auch auf der Seite Arbeit. |
| F22 | Der feste Partner sagt Ja oder Nein, und fehlt er, steht der Grund im Tagebuch. |
| F23 | Man kann einen Monat oder bis zu einem Datum vorspulen und wählt selbst, wann angehalten wird. |
| F24 | Das Schutzgeld in Nepal steht vorher beim Planen. |
| F26 | Einzelne Urlaubstage klickt man im Kalender an. |
| F27 | Beim Planen steht, dass ein Lehrer erst in den Ferien fort kann und wann das ist. |
| F28 | Ob Krankenhaus oder daheim auskurieren, wählt der Spieler und sieht, was es bringt. |
| F29 | Beim Kauf mit einem Knopf gibt es auch das Billigste. |
| F30, B11 | Auf der Tourseite kauft er Bilder und Führer, mit Preis und Postlaufzeit. |
| C3 | Reicht das Zelt oder die Wohnung nicht mehr, erfährt er es und wählt die neue Wohnung. |
| B12 | Das eigene Haus kann er beleihen, der Partner muss mit unterschreiben. |
| B7 | Beim Planen steht, was Studium oder Lehre mit der Fahrt machen. |

## Wo etwas zu entscheiden war (mein Vorschlag ist eingebaut)

1. **Haus nach der Trennung.** Wer behält, zahlt die Hälfte von dem, was ein Verkauf bringen würde. Vorschlag: so lassen.
2. **Umziehen müssen.** Vorgeschlagen ist die kleinste Wohnung, die reicht. Vorschlag: so lassen.
3. **Kredit aufs Haus.** Dafür gilt der lange Kredit wie beim Kauf, und der Partner muss zustimmen. Vorschlag: so lassen.

## Noch offen, nicht Teil dieser Nummern

1. Der halbe Preis auf Hütten für Vereinsmitglieder fehlt, weil das Spiel noch keine Hüttenkosten kennt.
2. Im Fenster zur Ausrüstung einer Tour kauft der Knopf weiter das Neueste.
3. Die Seite zur Anreise und das Gespräch mit einer Person sagen nichts zu Schule oder Studium.
4. Für das Daheimbleiben steht kein Preis fürs Krankenhaus dabei, weil das Spiel dafür keinen kennt.
5. Auf der Tourseite läuft bei kleinem Bildschirm der Name der Route in die Pfeile (gesehen bei Zugspitze, Jubiläumsgrat, 1280 mal 720).

## Gesamtlauf

Gelaufen sind alle Prüfdateien zum Leben und zu den Seiten, je Datei einzeln. Nicht gelaufen sind die Prüfungen zum Berg, zur Bewegung und zum Eichen.

1. Meine 18 Prüfungen und die Geldprüfungen sind grün.
2. Keine der neu roten Prüfungen kommt aus meiner Arbeit. Auf dem neuesten Stand sind von den neu roten noch vier rot: Bergwelt (seit EICHEN-Q), Hochträger und Bergansicht (seit WM-LÜCKEN B), ferne Fahrt nach dem Laden (seit WM-BEHEBEN C).
3. Rund 50 Prüfungen waren schon vor meiner Arbeit rot. Die Meldungen deuten bei vielen auf Bergkarten, die auf diesem Rechner fehlen.
4. Acht rote Prüfungen gab es vor meiner Arbeit noch nicht, sie kamen mit den Arbeiten anderer Chats.
5. `BekannteTests` ist noch rot, es fehlen zwei Werte aus WM BEHEBEN B. Meine eigenen fehlenden Einträge sind nachgetragen.
6. `WeltTests.Nach_fuenfzig_Jahren` habe ich nach 19 Minuten abgebrochen, sie ist also nicht geprüft. Vorschlag: so umbauen, dass sie unter 20 Minuten bleibt.

# Bericht WM-BEHEBEN Teil C, eigenes Team bei einer großen Expedition (Chat WM-ZEIT, 02.01.2027)

Auftrag `AUFTRAG_WM_BEHEBEN.md` Teil C, Konzept P235. Vorbild sind Messner und Habeler 1978 am Everest.

## Die fünf Punkte

| Punkt | Ergebnis |
|---|---|
| 1 Aushandeln | Gebaut. Geld, Hilfe bis zu einem Lager, was man mitbenutzt und wer zuerst zum Gipfel darf. Jeder Punkt ist ein Knopf und lässt sich ändern, bis es passt. Der Leiter sagt ja, nein oder macht ein Gegenangebot, darauf kann der Spieler noch einmal antworten, dann gilt ja oder nein. Umgekehrt genauso, wenn jemand den Spieler fragt |
| 2 Am Berg | Gebaut. Beide haben ihre Zelte an denselben Plätzen. Was einer an Seilen legt und an Lagern aufbaut, gilt für beide, ohne neue Frage. Zuerst die Hilfe, dann der eigene Weg. Will der Spieler vorher zum Gipfel, fragt das Spiel nach, und geht er trotzdem, ist sein Wort gebrochen. Dasselbe gilt für die große Expedition, wenn sie dem Team den Vortritt versprochen hat. Ob es Flaschen nimmt, entscheidet das Team wie jede eigene Fahrt selbst |
| 3 Andere | Gebaut. Wer leer ausgeht, fragt zuerst den, der die Genehmigung hat, auch den Spieler. Erst danach sucht er einen späteren Termin. Weit weg benutzen sie die Lager und Seile der großen Expedition, Tag für Tag so, wie sie dort wirklich standen |
| 4 Genehmigung für beide | War noch nicht so, jetzt gebaut. Die Höchstzahl zählt beide zusammen, auch wenn später noch jemand dazukommt. Der Berg muss darauf stehen, und wo sie nur für eine Route gilt (Nepal ab 2000), muss es dieselbe sein. Verschiebt sich die große Expedition, reist das Team mit, fällt sie aus, fällt es auch aus |
| 5 Von sich aus fragen | Ging nur, wenn die Frage zufällig kam, und eine Zusage ohne eigene Fahrt hatte keine Wirkung. Jetzt steht auf der Seite Genehmigungen bei jedem Berg, wer eine hat, mit einem Knopf für das eigene Team. Geht es nicht, steht der Grund dabei. Nach einer Zusage führt ein Knopf gleich zum Planen |

## Dabei gefunden und behoben

| Fehler | Ergebnis |
|---|---|
| Spielstand kaputt | Ging eine fremde Expedition auf der Karte zu Ende, ließ sich ein danach gespeicherter Spielstand nicht mehr laden. Behoben |
| Allein heim | Fuhr der Spieler vor seinem Team heim, blieb das Spiel nach dem Bericht stehen. Behoben |
| Fremde mögen | Ein Leiter mochte auch jeden, den er gar nicht kannte, und sagte deshalb immer ja. Jetzt muss er ihn kennen |

## Feste Prüfungen

- `EigenesTeamTests` (5): fragen und jeden Punkt ändern, Gegenangebote, andere fragen den Spieler und einander, Höchstzahl mit Berg und Route, weit weg.
- `MitlaufTests` (2): am Everest 1978 gilt, was ausgemacht ist, und wer vorher losgeht, bricht sein Wort.
- `KarriereWegTests.Ein_eigenes_Team_bei_einer_grossen_Expedition_ueber_die_Knoepfe`: einmal als Team und einmal als Leiter, vom Weg zum Berg bis nach Hause, mit Speichern und Laden.
- Im Browser `probe_oberflaeche.py --nur wm_mitlauf`, Bilder in `fotos/wm/`.

## Fragen, schon so eingebaut

1. Auf einer Genehmigung läuft höchstens ein eigenes Team mit. **Vorschlag:** So lassen.
2. Die Hilfe ist getan, wenn das ausgemachte Lager mit Seilen steht und das Team dafür mindestens einen Tag gearbeitet hat. **Vorschlag:** So lassen.
3. Läuft die Zeit am Berg ab, darf jeder gehen, ohne sein Wort zu brechen. Auf jemanden, der vorher nicht mehr fertig wird, wartet auch keiner. **Vorschlag:** So lassen.
4. Ist nichts ausgemacht, entscheidet der Leiter. Wetteifernde und Egoistische wollen zuerst gehen, den anderen ist es gleich. **Vorschlag:** So lassen.
5. Wer als Leiter eines fremden Teams egoistisch ist, geht schon, sobald er selbst so weit ist. **Vorschlag:** So lassen.
6. Essen und Flaschen trägt jedes Team selbst hinauf, geteilt werden Zelte und Seile. **Vorschlag:** So lassen.
7. Weit weg wird die große Expedition zuerst gerechnet und merkt von der Hilfe nichts. Auf der Karte des Spielers hilft das Team wirklich. **Vorschlag:** So lassen.

8. Andere fragen nur, wenn sie selbst keine Genehmigung bekommen haben. Das ist selten, in einer Probe mit 500 Leuten und 27 Jahren kam es unter 450 Expeditionen einmal vor, dabei fragten sie noch nur Bekannte, jetzt fragen sie jeden. **Vorschlag:** Auch wer sich die eigene Genehmigung nicht leisten kann, soll fragen. Das hängt am Absagen und Verschieben von WM-LEUTE, deshalb noch nicht gebaut.

## Was mir auffiel

- Zwei Leute allein schaffen den Everest mit Flaschen fast nie, weil sie die Flaschen selbst hinauftragen müssen. Zu viert mit sechs Hochträgern geht es besser. Das gehört zum Eichen (`BRUECKE.md`).

# Bericht TEXTE 3, Nachziehen (Chat TEXTE, 02.01.2027)

**Stand:** Punkte 1 bis 3 sind fertig. Punkt 4, zweimal ganz lesen, läuft.

## 1. Neue Sätze der anderen Chats

88 neue Sätze je Sprache waren seit TEXTE 2 dazugekommen, aus Beziehungen, Expeditionen, Leiten, Planung, Nachschub und der Seite am Berg. Rund 50 davon sind geändert.

- Fragen sagen jetzt auch hier, was die Antwort bewirkt, zum Beispiel beim Umbuchen der Genehmigung, bei den Rechten an der Geschichte und wenn ein Kind nicht klettern will.
- Das englische „the state“ für Kader und Weigerung ist gesprochen und nicht mehr wie ein Brief.

## 2. Die 295 älteren Namen

- Sie liegen jetzt genauso wie die neuen, in einer einzigen Liste mit 1374 erfundenen Namen. Die echten stehen dort nicht mehr.
- **Beleg, dass sich nichts ändert:** 109.952 Namen von Routen, Orten und Abschnitten aus allen Karten, einmal mit der alten und einmal mit der neuen Liste, mit und ohne Erstbegeher. Das Ergebnis ist Zeichen für Zeichen gleich. Nachmachen lässt es sich mit `bergnamen` in `kern.tests`.
- Eine neue Prüfung achtet darauf, dass dort kein echter Name mehr dazukommt.

## 3. Wörter für Personen

- Berufe haben auf Deutsch eine weibliche Form, das Spiel wählt nach der Person. Dasselbe gilt für Leiter, Kletterer, Arzt und Stellvertreter im Team, Mentor, Rivale, Partner, Retter, Hochträger, Bergführer, die Aufgaben auf der Expedition und für Ziele wie „Als Erste auf einem Achttausender“.
- Wo es ohne Endung geht, steht ein Wort für alle, etwa „noch am Anfang“ statt „Anfänger“.
- Gruppen („die Kletterer“, „Hochträger“) und allgemeine Regeln („Nur der Leiter darf ...“) bleiben, wie sie sind.
- **So schreibt man es:** `{wer:Leiterin|Leiter}` nimmt das erste Wort, wenn die Person hinter `wer` eine Frau ist. `{ich:...}` gilt für den Spieler, `{leiter:...}` für den Leiter der laufenden Expedition, `{frau:...}` für die Person, die die Seite mitgibt.

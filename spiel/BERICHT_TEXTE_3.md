# Bericht TEXTE 3, Nachziehen (Chat TEXTE, 02.01.2027)

**Stand:** Fertig, alle vier Punkte.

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

## 4. Zweimal am Stück gelesen

Gelesen habe ich ganze Karrieren, so wie das Spiel sie zeigt: Kalender, Fragen, Tagebuch, Briefe, Zeitung, Reisen, Berge und das Ende.

- **Englisch:** ein Kletterer aus München, 1963 bis Januar 1968, mit Partnerin, Kind, Trennung, Kündigung, Arbeit als Bergführer, Reisen nach Nepal, Südamerika und Afrika, Expedition zum Pumori. Er bleibt am Torre Norte del Paine verschollen.
- **Deutsch:** eine Kletterin aus München, 1963 bis Juli 1968, mit Familie, Trennung, Beruf, Einladungen und Expeditionen. Dazu ein zweiter Durchgang bis zum Tod am Schaufelsen im Oktober 1966, weil die erste am Ende noch lebte.
- Mehrere kürzere Läufe in beiden Sprachen für Stellen, die in den langen nicht vorkamen.

**Was sich wiederholte**

- Häufige Sätze haben jetzt mehrere Fassungen: Einladungen, neue Bekanntschaften, Freundschaften, Streit über lange Reisen, das Heimkommen, Grüße und Glückwünsche per Post. Derselbe Anlass zeigt immer dieselbe Fassung, auch nach dem Laden.

**Was falsch oder hölzern klang**

- Berge und Routen stehen richtig im Satz: „zum Grand Capucin, Voie des Suisses, und ...“, „zu den Wendenstöcken“, „von der Laliderer Spitze“. Zusätze in Klammern fallen im Satz weg.
- Gebirge, in denen jemand wohnt, standen auf Deutsch englisch da („Dolomites“) und einmal sogar als Kennung. 58 davon haben jetzt einen deutschen Namen.
- Sätze mit einem Ort passen auch, wenn der Ort ein Gebirge ist oder „Straße am Berg“ heißt.
- Im Brief zur Beerdigung fehlte der Name. Der Brief über einen Toten hatte ohne Berg eine Lücke.
- Zweimal „M“ hintereinander bei Geld, doppelte Jahreszahlen, falsche englische Datumsangaben.
- Fragen zum Lebenstraum, zum Lagern der Ausrüstung, zur Verletzung vor der Abreise und zu neuen Werten sagen klarer, worum es geht.

## Geprüft

Grün sind die Prüfungen für Texte, Personenwörter, Artikel, Leuteseiten, Bekannte, Einladungen, Verein, Planung, Ruhm und Speichern. Drei Prüfungen schauten auf alten Wortlaut, sie sind angepasst. Rot bleibt `KarriereWegTests.Eine_Firmenfahrt_mit_Kunden_auf_der_Karte` (Stau am Basislager vor und nach dem Laden verschieden). Sie ist es auch auf dem Stand vor TEXTE 3 und liegt nicht an den Texten, steht in `spiel/BRUECKE.md`.

Keine Regel des Spiels ist geändert. Geändert sind im Programm nur Stellen, die Wörter in Sätze einsetzen.

## Zu entscheiden

**Echte Namen außerhalb der Namensliste.** In `daten/routen.json` stehen bei 443 Routen der echte und der erfundene Name nebeneinander. Das braucht der Schalter für echte Namen (P211). Ähnliche Zeilen gibt es in den Unterlagen der Recherche, in einem Hilfsprogramm unter `verfahren/` und in älteren Ständen des Projekts.
Mein Vorschlag: so lassen, solange das Projekt nicht öffentlich ist, und vor der Veröffentlichung prüfen, dass das fertige Spiel nur das enthält, was es braucht. Bis zu einer Entscheidung ist daran nichts geändert.

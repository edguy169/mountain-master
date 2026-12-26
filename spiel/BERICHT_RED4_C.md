# RED4-C: Fehler im Code von Beziehungen, Ruhm und Planung

**ZWISCHENBERICHT, die Prüfung läuft weiter.** Stand 26.12.2026. Geprüft wird e99533fd.

Schwere: A stürzt ab oder zerstört, B Regel falsch oder fehlt, C Kleinigkeit.

Bisher: 2 A, 15 B, 1 C. Dazu 1 A als Nebenfund außerhalb des Auftrags.

## Funde

### F1 (A) Weiterspielen stürzt immer ab

* Stelle: `spiel/kern/Karriere/Ruhm/RuhmRueckblick.cs`, `Weiterspielen.Uebergib`. Der Fehler wird in `Geld/Geldstand.cs` Zeile 112 ausgelöst.
* Nachstellen: Welt mit allen echten Themen, Spieler. Am ersten Tag `K.Ruhm.HoereAuf()`, dann `Weiterspielen.MitNeuem(kern, neu)`. Ebenso nach dem Tod und mit `MitKind`.
* Erwartet: Die neue Figur spielt weiter. Bekommen: `SpielstandException spielstand.kaputt` (System.Int64 kann nicht zu System.Int32 werden).
* Ursache: `Uebergib` gibt den Stand aus dem Speicher direkt an `Uebernehme`. Das Geld schreibt Zahlen als `long`, gelesen wird mit `GetValue<int>()`. Über eine Datei ginge es gut.
* Warum keine Prüfung rot wird: `KarriereendeTests` baut die Welt ohne das echte Geld (`Ruhmprobe.Neu` mit `geld: false`).
* Vorschlag: In `Uebergib` den Stand erst in Text schreiben und wieder lesen. Die Prüfung mit allen echten Themen laufen lassen.

### F2 (A) Die neue Figur kann eine erfundene Vergangenheit haben, dann stürzt die Monatsabrechnung ab

* Liegt hinter F1 und zeigt sich, sobald F1 behoben ist.
* Stelle: `Beziehungen/Familie.cs` `KommtFamilie` (Abbruch nur bei `IstSpieler`) und `Partnername`, Absturz in `Beziehungen/Privatleben.cs` Zeile 410 `SpielerPartnerarbeit`.
* Grund: Die neue Figur kommt mit `Bestand.Nimm` in die Welt, bevor sie der Spieler ist. Sie wird wie jeder andere ausgewürfelt und kann schon Partner und Kinder haben. Der Partner ist nur ein Name (Nummer 0). Für den Spieler wird `K.Bestand[0]` gelesen.
* Nachstellen: F1 umgehen (Stand über Text laden). Welt Saat 2, deutsche Spielerin, sie stirbt 1968, neue Figur. Beim nächsten Monatsende: `KeyNotFoundException Person 0 gehört nicht zur Welt`.
* Häufigkeit: Von 200 gewürfelten neuen Figuren (18 bis 23 Jahre) hatten 33 sofort einen Partner und 14 Kinder.
* Außerdem gegen P198 („beim Spieler steht nichts fest“).
* Vorschlag: Für die neue Spielfigur das Leben leer anlegen, wie beim ersten Spieler. Beim Weiterspielen mit dem Kind genauso.

### F3 (B) Nach dem Weiterspielen kommt kein Traum und kein erster Tourenvorschlag

* Liegt hinter F1. Wirkt, sobald die Seiten Fragen stellen (`FragtSpieler`).
* Stelle: `Planung/Planungsthema.cs` `Kommt`, `Planung/PlanungSpieler.cs` Zeile 10. „planung/spieler“ wird nur vorgemerkt, wenn jemand schon beim Dazukommen der Spieler ist. Beim Weiterspielen ist er da noch ein gewöhnlicher Kletterer.
* Nachstellen: Fragen einschalten, Figur stirbt oder hört auf, neue Figur, vier Jahre laufen. Im Spielstand steht nie „planung/spieler“, und `planung/traum` wird nicht gefragt. Vorschläge kommen erst, wenn sie vorher bei jemand anderem mitgefahren ist. Im Lauf Saat 2 (deutsche Spielerin, Tod 1968) hatte die neue Figur bis 1980 keine einzige Tour.
* Vorschlag: Beim Übernehmen dasselbe vormerken wie beim ersten Spieler.

### F4 (B) Nach dem Tod der alten Figur hat die neue keinen Alltag mehr

* Liegt hinter F1.
* Stelle: `Beziehungen/NachDerTour.cs` Zeile 26, 27 und 193. „beziehungen/tag“ wird nur bei `WeltSteht` angestoßen und hängt sich danach selbst an, aber nur solange der Spieler lebt.
* Folge: Nach einem Tod reißt die Kette. `TagDesSpielers` läuft nie mehr: kein Klettergarten aus dem Wochenplan, kein Privatleben (Kennenlernen, Partnerfragen, `TagPrivat`). Nach dem Aufhören (alte Figur lebt) läuft die Kette weiter.
* Nachstellen: Saat 3, Figur stirbt nach 30 Tagen, neue Figur. Im Spielstand kommt „beziehungen/tag“ null Mal vor. Beim Aufhören einmal.
* Vorschlag: Beim Übernehmen die Vormerkung neu setzen, wenn keine da ist.

### F5 (B) Ein Mann als Spieler kann sein Kind nie mitnehmen

* Stelle: `Beziehungen/Familie.cs` `BekommtKind` (der Vater bekommt `KindGeboren` mit `Zweiter=true`) und `Leute/LeuteKinder.cs` Zeile 22 (`if (!m.Zweiter) MerkeKind`). `MerkeKind` legt den Kinderstand nur an, wenn der Elternteil der Spieler ist. Die Schwangerschaft liegt immer bei der Frau.
* Nachstellen: Saat 3, Spieler ist ein Mann, Paar mit einer Kletterin, Kind kommt. `K.Leute.Kind(ich, 1)` gibt nichts. Dasselbe mit einer Spielerin: Kind ist da.
* Folge: Kein Mitnehmen, keine Ausflüge mit dem Kind (P200). Aus dem Code folgt außerdem: Mit 18 meldet `KindKlettert` die Mutter als Elternteil, `Ruhm/RuhmRueckblick.cs` Zeile 15 verwirft das, und `MitKind` würde ein zweites, neues Kind erfinden.
* Vorschlag: Beim Spieler als zweitem Elternteil den Kinderstand trotzdem anlegen.

### F6 (B) Zur Beerdigung gehen bewirkt fast nie etwas

* Stelle: `Ruhm/RuhmPost.cs` `Abschied`, `Beziehungen/Beziehungsthema.cs` Zeile 33 („beziehungen/vergessen“ am Tag nach dem Tod).
* Nachstellen: Spieler und ein Freund kennen den Toten. Antwort „zur Beerdigung“ am Todestag: Sympathie 50 auf 55. Drei Tage später: bleibt 50, weil der Freund den Toten schon nicht mehr kennt. Die Frage kommt erst nach der Tour und darf 14 Tage offen sein.
* Vorschlag: Beim Stellen der Frage die Freunde des Toten festhalten.

### F7 (B) Eine Schwangerschaft verschwindet, wenn der Vater stirbt oder sich beide trennen

* Stelle: `Beziehungen/Familie.cs` `Ende`, `l.WirdKind.Clear()`; aufgerufen aus `Trenne` und `PartnerGestorben`. `TrenneName` ebenso.
* Nachstellen: Saat 3, schwangere Spielerin. Ohne alles: 1 Kind. Vater stirbt: 0. Trennung: 0.
* Erwartet: Das Kind kommt, es bleibt bei der Mutter (P202).
* Vorschlag: Termine innerhalb der nächsten neun Monate stehen lassen.

### F8 (B) Wer erst später zu einer Fahrt dazukommt: Der Partner wird nie gefragt und hält es für verschwiegen

* Stelle: `Beziehungen/Privatleben.cs` Zeile 84 (nur `FahrtGeplant`), `Geruest/Fahrten.cs` `Dazu` meldet nichts, `NachTourPrivat` nimmt ohne Eintrag `Gesagt.Nichts`.
* Nachstellen: Saat 3, Spielerin mit Partner. Expedition zum Nanga Parbat. Von Anfang an dabei: Frage `beziehungen/gefahr`. Mit `K.Fahrten.Dazu` dazugekommen (so läuft „planung/dazu“, Mitbringen und Fürsprache): keine Frage.
* Folge (aus dem Code): Passiert etwas, gilt es als verschwiegen, der Partner ist verärgert. Auch „mitkommen“ wird nie gefragt.
* Vorschlag: `ErfaehrtPlan` auch beim Dazukommen aufrufen.

### F9 (B) Kinder mit dem neuen Partner zählen nach einer Trennung nicht

* Stelle: `Beziehungen/Familie.cs`, Merker `KinderWeg` gilt für alle Kinder zusammen und wird bei einer neuen Geburt oder Partnerschaft nicht zurückgesetzt.
* Nachstellen: Saat 3, Spieler Mann: Kind, Trennung (Kind bleibt bei ihr), neue Partnerin, Kind. `Kinder(ich)` ist 0, `KinderVon(ich)` hat 2 Geburtstage.
* Folge: Er zahlt auch für das Kind, das bei ihm lebt, als wäre es weg, und hat daheim keine Kinder.
* Vorschlag: Je Kind merken, wo es lebt.

### F10 (B) Nach dem Geständnis behält der Unschuldige den schlechten Ruf

* Stelle: `Beziehungen/Tricks.cs` `StehtRede` baut das Geheimnis mit `Seit = heute` neu, `Folge` streicht den Ruf mit `Remove(g.Seit)` und findet den Tag nicht. Der alte Tag steht nicht in der Angabe der Frage.
* Nachstellen: Saat 3, Spieler beschuldigt ein Opfer, 20 Tage später fliegt es auf, Antwort „gibt zu“. Schlechter Ruf des Opfers vorher 1, nachher 1.
* Vorschlag: `Seit` in die Angabe der Frage mit aufnehmen.

### F11 (B) Glaubt man dem Leugnen, wird man jedes Jahr wieder wegen derselben Sache gefragt

* Stelle: `Beziehungen/Tricks.cs` `StehtRede` (Geheimnis kommt zurück) und `MitwisserReden` (jeden 1. Januar).
* Nachstellen: Saat 3, ein Trick mit einem Mitwisser, der den Spieler nicht leiden kann, immer „streitet ab“, Vertrauen bleibt. Gefragt am 6.1.1963, 1.1.1964, 1965, 1966, 1967, 1968.
* Vorschlag: Ein geglaubtes Leugnen erledigt diesen Mitwisser.

### F12 (B) „Eigener Weg“ verlangt immer eine neue Route, auch wenn nur der Winter geht

* Stelle: `Planung/PlanungSpieler.cs` Zeile 13 setzt `EigeneArt = 1`. Für alle anderen rechnet `PlanungZiele.cs` Zeile 282 eine 1 (neue Route) oder 2 (Winter).
* Aus dem Code gelesen. Der Spieler kann so ein Ziel bekommen, das es nicht gibt.
* Vorschlag: Dieselbe Rechnung wie in `NachSchnellerem`.

### F13 (B) Nach einem Umzug zurück gilt man weiter als getrennt lebend

* Stelle: `Beziehungen/Privatleben.cs` Zeile 481: `ZiehenUm` hört sofort auf, wenn man wieder in den Ort des Partners zieht. `AlleinSeit` wird nur in Zeile 485 zurückgesetzt, dort kommt man dann nicht hin.
* Aus dem Code gelesen. Folge: Der Partner zählt dauerhaft als weit weg, ohne Lohnanteil (Zeile 410) und nicht zusammenwohnend (Zeile 371).
* Vorschlag: Beim Zusammentreffen im selben Ort `AlleinSeit = 0`.

### F14 (C) „Nennt ein anderes Ziel“ wird wie Verschweigen geprüft statt wie Lügen

* Stelle: `Beziehungen/Tricks.cs` Zeile 52: `GegenDieArt(Trick.PlanVerheimlichen, …)`. P240: Ausweichen kostet nichts, ein falsches Ziel ist gelogen.
* Folge: Die 10 Verfassung für „gegen die eigene Art“ hängen an der falschen Probe.
* Vorschlag: `Trick.FalschesErzaehlen`.

### F15 (B) Kinder, die geboren wurden, als ein Elternteil selbst noch ein Kind war

* Stelle: `Beziehungen/Familie.cs` `Verheiratet1963` (Zeile 158 bis 167) gibt beiden die Kinder der Frau, `BringtPartnerMit` (Zeile 280) gibt dem erfundenen Partner alle Kinder des Leiters.
* Nachstellen: Welt ohne Spieler. Saat 4, Start 1963: Michel Vaudrin (geb. 27.11.1936) hat Kinder vom 11.11.1950, 1953, 1956 und 1959, beim ersten war er 14. Das ist jede neue Welt mit diesem Ehepaar, soweit für seine Frau Kinder gewürfelt werden. Saat 2 bis 1970: Hedwig Schmid (geb. 24.9.1934), mitgebracht von Gerhard Lenz, hat ein Kind vom 4.5.1950, sie war 15.
* Erwartet: Zum gemeinsamen Kind wird nur, was geboren ist, als beide erwachsen waren. Das Konzept (P203) nennt das Paar nur „Ehepaar“, ohne Kinder.
* Folge: Solche Kinder zählen beim Unterhalt, beim Alltag und können später selbst klettern.
* Vorschlag: Beim Zusammenlegen Kinder weglassen, bei denen einer der beiden unter 18 war.

### F16 (B) Geladene Welt läuft anders weiter

* Stelle: `Planung/PlanungSaison.cs` Zeile 297 bis 303, der Merker `_orte` wird bei einer neuen Route nicht geleert.
* Nachstellen: Saat 7, deutsche Spielerin, am 19.12.1980 speichern und laden. Nach höchstens 20 Tagen zieht eine Figur in der geladenen Welt in eine andere Gegend als in der durchgelaufenen (Silvretta statt Walliser Alpen). 1 von 52 Proben.
* Inzwischen behoben in `cffa232c`. Gegengeprüft: mit dieser Korrektur auf dem Prüfstand 0 von 52 anders.

### F17 (B) Beim Kind zählt nicht der berühmtere Elternteil, sondern die Mutter

* Stelle: `Ruhm/RuhmEhrung.cs` Zeile 49 `Gehoer` nimmt nur `Elternteil(wer)`. Das ist ein einziger Eintrag, und klettern beide Eltern, ist es immer die Mutter (`Leute/LeuteKinder.cs` Zeile 22, `Beziehungen/Familie.cs` Zeile 250). Die Meldung „fängt an zu klettern“ (`Ruhm/RuhmNews.cs` Zeile 27) rechnet genauso.
* Erwartet: Konzept P197 (Zeile 11442): Für das Kind zählt bis 25 das Lebenswerk des berühmteren Elternteils.
* Folge: Ist der Vater die Legende und die Mutter eine unbekannte Kletterin, hört niemand auf das Kind, und seine Einladungen und die Meldung bleiben aus. Aus dem Code gelesen.
* Vorschlag: Bei beiden das größere Lebenswerk nehmen (über den Partner bei der Geburt).

### F18 (B) Wird die Fahrt abgesagt, ist das Geld für den Partner im Basislager weg

* Stelle: `Beziehungen/Privatleben.cs` Zeile 590 bis 592 `NimmtPartnerMit` zahlt Selbstkosten und Reise sofort mit `Geld.Zahle`, am Kostentopf der Fahrt vorbei. Bei `FahrtGeplatzt` (Zeile 87) kommt nichts zurück.
* Nachstellen: Saat 3, Spieler leitet eine Nanga-Expedition, Partnerin klettert nicht, „komm mit“ wählen, Fahrt absagen. Konto 201.359, nach der Zusage 199.092, nach der Absage weiter 199.092.
* Erwartet: Konzept (bei den Absagen): Bis zur Abreise ist alles bis auf die Ausrüstung zurückzuholen. Die Kletterer bekommen ihr Geld zurück.
* Vorschlag: Den Betrag merken und bei Absage zurückgeben, oder erst bei der Abreise abbuchen.

## Nebenfund außerhalb des Auftrags

### N1 (A) Absturz am Berg beim Anrufen um Hilfe

* Inzwischen auch von WM-PLANUNG gemeldet (`WM_ANFRAGEN` 72, offen).
* Stelle: `spiel/kern/Notfall/BergtourNotfall.cs` Zeile 201 `Angerufen`, `wer.Lebende.First(l => l.Koerper.EntscheidetMit)`: Die Gruppe, die anrufen soll, hat keinen mehr, der entscheiden kann. `InvalidOperationException`.
* Nachstellen: Volle Welt, 200 Leute, Saat 2, deutsche Spielerin, alle Fragen an, am 27.9.1986 bei einer fernen Expedition (`Fernthema.RechneNeue`).
* Vorschlag: Wie in Zeile 197 auf eine leere Auswahl achten.

## Was geprüft wurde

* Alle Dateien in `Beziehungen`, `Ruhm`, `Planung` und die drei Anschlüsse ganz gelesen.
* Punkt 1 und 2 laufen noch, 3, 5, 6 gemacht, 4 teilweise, 7 läuft.

## Bekannt, kein Fund

* Ohne Seiten ist `FragtSpieler` immer falsch, heute erreicht den Spieler keine Frage (`WM_ANFRAGEN` 64). Für die Fragenprüfung wurde es in einer eigenen Kopie eingeschaltet.

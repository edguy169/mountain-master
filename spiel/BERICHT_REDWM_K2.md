# Bericht REDWM K2, Regeln K332 bis K669 gegen das Konzept

Stand `redwm` mit festem Spielstand 307b44a2. Am Spiel wurde nichts geändert.

## Kurz gesagt

Alle 338 Zeilen haben jetzt zwei Antworten (rechnet das Spiel sie, kann der Spieler wählen und erfährt er es). Sie stehen einzeln in `redwm/k2/zeilen.tsv`.

**Wie gründlich.** Rund 135 Zeilen habe ich einzeln im Programm geprüft. Rund 200 Zeilen sind nur gruppenweise geprüft. Bei ihnen stammt die Antwort zur Rechnung aus der alten Prüfung („Stimmt“), und für die Spielerseite habe ich je Thema nachgesehen, auf welcher Seite man es sieht oder wählt, nicht jede Regel für sich. Zahlen habe ich bei diesen Zeilen nicht neu nachgemessen. Vier Funde sind über die Knöpfe nachgestellt (Einladen, Kind, Lüge, Student), die anderen sind im Programm gelesen.

**Ergebnis.** Nichts stürzt ab. 15 Lücken, bei denen eine Regel fehlt oder der Spieler nicht mitreden darf, 8 kleine, 2 Verdachtsfälle.

Das Wichtigste in einfachen Worten

1. Als Expeditionsleiter lädt man mit einem Klick ein. Art, Geld, Aufgabe und Höhe bestimmt das Spiel.
2. Als Leiter kann man die Rechte an Buch und Film weder festlegen noch nachverhandeln.
3. Reicht die Zeit für den Gipfel nicht, kann man nur weitermachen oder abbrechen. Die Leiter des Spiels suchen sich ein kleineres Ziel, der Spieler nicht.
4. Mit dem Kind losziehen kann still ins Leere laufen. Der Tag ist verplant, es passiert nichts, und niemand sagt warum.
5. Vor einer Lüge warnt die eigene Figur nicht. Sie beschwert sich erst danach, dann ist die Strafe schon da.
6. Ob man Fehler zugibt und ob man sich am Berg mit einem fremden Team zusammentut, entscheidet das Spiel allein.
7. Wer beim Planen studiert oder lernt, erfährt nicht, dass die Reise das Studium verschiebt oder ein Lehrjahr kostet.

## Schwere A

Keine.

## Schwere B

### B1 Rechte an Buch und Film als Leiter (K638, K639, K640)
* **Fehlt.** Der Leiter wählt keine Stufe, und das einmalige Nachverhandeln gibt es im Spiel nicht.
* **Der Spieler merkt.** Er sieht die Rechte nur, wenn ein anderer ihn einlädt.
* **Nachweis.** `grep -rn 'SetzeRechte\|VerhandeltRechte' spiel --include=*.cs` findet Aufrufe nur in `kern.tests`. Die Stufe setzt `Karriere/Geld/GeldRechte.cs:14-27`.
* **Wo noch.** Jede Expedition, die der Spieler leitet.
* **Vorschlag.** Auf der Leiten Seite die Stufe vor dem ersten Einladen wählen lassen, auf der Einladung einen Knopf zum Nachverhandeln.

### B2 Ziel nicht mehr zu schaffen (K470)
* **Fehlt.** Ein anderes Ziel wählen. Das Konzept nennt anderes Ziel, Freund oder kleiner Gipfel, heim.
* **Der Spieler merkt.** Die Meldung, dass die Zeit nicht reicht, mit nur „Weiter versuchen“ und „Abbrechen“.
* **Nachweis.** `Seiten/Spiel/SpielwerteExpedition.cs:249`. „Ein anderer Berg hier“ gibt es nur außerhalb der Karriere (`SpielwerteZurueck.cs:75`). Leiter des Spiels wechseln in `Leiten/ExpeditionSpaehen.cs:117-129`.
* **Wo noch.** Auch die Regel P342 (zu schwache Expedition merkt es), siehe Nachtrag.
* **Vorschlag.** Dritten Knopf „Kleineres Ziel“ mit Auswahl anbieten.

### B3 Gefahr bei Abenteuern (K655)
* **Fehlt.** Die Grenze 40 für Abenteuer (mit Charakter 51 oder 56). Die Gefahr eines Abenteuers richtet sich nicht nach dem eigenen Können.
* **Der Spieler merkt.** Mitkommende sagen bei einem Abenteuer zu, als wäre es ein leichter Berg.
* **Nachweis.** `Karriere/Planung/PlanungZiele.cs:311` gibt bei Abenteuern 0 Gefahr. `PlanungMitkommen.cs:30-33` rechnet ohne Route mit dem Wert 1 für Luft.
* **Wo noch.** Alle Abenteuerziele.
* **Vorschlag.** Gefahr aus Ausdauer und Kälte gegen die Stufe des Abenteuers rechnen und die Grenze 40 anwenden.

### B4 Einladen ohne Bedingungen (K471, K485, K486), nachgestellt
* **Fehlt.** Als Leiter Art der Teilnahme, Geld, Aufgabe, Höhe und eigenes Team wählen, und etwas versprechen.
* **Der Spieler merkt.** Ein Klick auf „Fragen“, sofort steht da „gefragt“.
* **Nachweis.** Versuch `redwm/k2/K2Probe_Knoepfe.cs.txt`, `K2_A_Leiter_laedt_ein`. Knöpfe vorher „Ask someone“, dann „Ask“, danach „Oldřich Němec asked“, keine Auswahl. `Karriere/Expeditionen/Einladen.cs:34` setzt die üblichen Bedingungen.
* **Wo noch.** Leiten Seite, Hallen Seite, Fahrt Seite.
* **Vorschlag.** Nach „Fragen“ ein Blatt mit den Bedingungen, vorausgefüllt mit den üblichen.

### B5 Zusammentun mit einem fremden Team (K468)
* **Fehlt.** Die Wahl. Außerdem wird nur geprüft, ob jemand Erster sein will, nicht allein oder schneller.
* **Der Spieler merkt.** Nur eine Mitteilung, wenn nicht geteilt wird. Wird geteilt, liest er es erst in der Zeitung.
* **Nachweis.** `Karriere/Zeit/ZeitthemaBerg.cs:276-285` entscheidet aus den Eigenschaften der Figur.
* **Vorschlag.** Als Frage stellen, mit der Meinung der Figur.

### B6 Fehler zugeben oder herausreden (K352, K359)
* **Fehlt.** Die Wahl nach einem selbst ausgelösten Steinschlag.
* **Der Spieler merkt.** Die Figur redet sich heraus oder nicht, ohne ihn zu fragen.
* **Nachweis.** `Teams/SpielkernSteine.cs:14` und `:33`.
* **Vorschlag.** Frage „Zugeben oder herausreden“.

### B7 Studium und Lehre beim Planen (K428, K433), nachgestellt
* **Fehlt.** Der Hinweis, dass sich das Studium verschiebt oder ein Lehrjahr verloren geht.
* **Der Spieler merkt.** Als Student bei einer Reise im Mai nur „You lose 27 M of pay“.
* **Nachweis.** Versuch `K2_C_Student_plant`. `Seiten/Karriere/PlanenSeite.cs:99-102`. `Urlaubsauskunft` (`Anschluss/IGeld.cs:157`) kennt die Verschiebung gar nicht, obwohl `Geld/GeldUrlaub.cs:115` und `:125` sie ausrechnet.
* **Wo noch.** Fahrt Seite und jede Stelle, die die Urlaubsauskunft zeigt.
* **Vorschlag.** Die Verschiebung mitgeben und als eigene Zeile zeigen.

### B8 Mit dem eigenen Kind los (K557, K558), nachgestellt
* **Fehlt.** Die Rückmeldung, dass das Kind nicht will, und das Zwingen mit seinen Folgen (Sympathie, 10 % beim Klettern mit 18).
* **Der Spieler merkt.** Ein Kind von 3 Jahren und ein unwilliges Kind von 8 Jahren lassen sich einplanen. Danach passiert nichts und steht nirgends etwas.
* **Nachweis.** Versuch `redwm/k2/K2Probe_Kind.cs.txt`. Fall 3 Jahre und Fall 8 Jahre unwillig, Stufen 0 auf 0, kein Eintrag. Gegenprobe 8 Jahre willig, Stufen 0 auf 1, Eintrag im Tagebuch. `Beziehungen/Privatleben.cs:461` ruft das Mitnehmen nie mit Zwang.
* **Wo noch.** „Noch zu klein“ steht bei einem Dreijährigen nur in Monaten, in denen er nicht will (`WocheSeite.cs:59`).
* **Vorschlag.** Unter 7 den Knopf immer sperren. Will das Kind nicht, sagt es das, und der Spieler wählt lassen oder trotzdem mitnehmen.

### B9 Meinung der Figur vor einer Lüge (K501), nachgestellt
* **Fehlt.** Die Figur soll vorher sagen, dass sie so etwas nie täte.
* **Der Spieler merkt.** Beim Knopf steht nur „If it comes out, it falls back on you“. Erst nach der Tat kommt „That wasn't like you“ samt Strafe.
* **Nachweis.** Versuch `K2_B_Luege_ueber_Dritte`. `Beziehungen/Tricks.cs:72-76`.
* **Wo noch.** Falsche Auskunft über Berge und Pläne läuft über dieselbe Stelle.
* **Vorschlag.** Den Satz in die Nachfrage vor dem Knopf setzen.

### B10 Absprache brechen (K499, K500)
* **Fehlt.** Vorher die Warnung mit Rückfrage. Nachher das Weitererzählen und Zur Rede stellen, wie bei den anderen Tricks.
* **Der Spieler merkt.** Als Leiter kann er jemanden, dem ein Gipfelplatz versprochen war, weglassen, ohne dass ihn die Seite daran erinnert. Die Beziehung leidet und der Ruf auch, aber niemand spricht ihn darauf an.
* **Nachweis.** `Seiten/Spiel/SpielwerteExpedition.cs:410` schickt ohne Hinweis los. `grep -rn 'GegenDieAbsprache' spiel/kern` zeigt keine Stelle, die so eine Tat anlegt, nur `kern.tests` tun es. Der Text `frage_zur_rede_gegendieabsprache` ist nie erreichbar.
* **Wo noch.** Auch Leute des Spiels werden dafür nie zur Rede gestellt.
* **Vorschlag.** Versprochene in der Auswahl markieren, einmal nachfragen, und den Bruch als Tat anlegen.

### B11 Bild oder Buch kaufen (K451, K454)
* **Fehlt.** Kauf auf einer Seite.
* **Der Spieler merkt.** Er kann nur jemanden um ein Bild bitten.
* **Nachweis.** `grep -rn 'BestelleBild\|BestelleBuch' spiel/kern` findet als Aufrufer nur die Planung der Leute des Spiels (`Planung/PlanungRoute.cs:130`).
* **Vorschlag.** Auf der Tour Seite bei jeder Linie „Bild kaufen“ und „Führer kaufen“ mit Preis und Lieferzeit.

### B12 Haus beleihen (K541)
* **Fehlt.** Kredit aufs Haus für eine Expedition.
* **Nachweis.** `Geldstufe.KreditAufsHaus` wird nirgends erzeugt, nur abgefragt (`Planung/PlanungSaison.cs:77` kennt ihn nicht).
* **Wo noch.** Auch Leute des Spiels beleihen ihr Haus nie.
* **Vorschlag.** Als Möglichkeit beim Bezahlen anbieten, wenn ein Haus da ist.

### B13 Vorwurf nach dem Überleben (K495)
* **Fehlt.** Der Vorwurf wegen Flaschen, Essen oder Zelt.
* **Nachweis.** In `Beziehungen/Tricks.cs` gibt es nur „Dem Opfer die Schuld geben“ (ab Zeile 237).
* **Vorschlag.** Nach Touren mit Todesfall als eigenen Anlass ergänzen.

### B14 Antrag am Berg (K546)
* **Fehlt.** Am Berg fragen.
* **Nachweis.** Der einzige Weg ist `Seiten/Karriere/FamilieSeite.cs:37`.
* **Vorschlag.** Knopf am Berg, wenn der Partner dabei ist.

### B15 Genehmigung umbuchen (K492)
* **Fehlt.** Die Wahl. Das Spiel bucht um und nimmt die halbe Gebühr.
* **Der Spieler merkt.** Eine Mitteilung hinterher.
* **Nachweis.** `Karriere/Expeditionen/Genehmigungen.cs:154-160`.
* **Vorschlag.** Fragen „Umbuchen für die halbe Gebühr oder verfallen lassen“.

### B16 Nebenjob im Studium wird vom Spiel gesetzt (K63, Konzeptzeile 1731)
- **Fehlt:** Neben dem Studium geht laut Konzept einfache Teilzeitarbeit. Ob und wie viele Tage, kann der Spieler nicht wählen. Das Spiel setzt selbst 11 Tage (`Geld/GeldBeruf.cs:64, 81, 188`, dort als Annahme vermerkt). `Geldthema.SetzeNebenjob` (`GeldBeruf.cs:196`) rufen nur Prüfungen.
- **Der Spieler merkt:** Auf der Arbeitsseite gibt es nur „kündigen“ oder einen anderen Beruf, der das Studium beendet. Auf der Wochenseite steht an Werktagen nur „Student“.
- **Nachweis (nachgestellt):** Probelauf als Student, Seiten `karriere_arbeit` und `karriere_woche` ausgelesen.
- **Wo noch:** Lehre und Schule nicht geprüft.
- **Vorschlag:** Auf der Arbeitsseite wählen lassen, ob man nebenher gar nicht, wenig oder viel arbeitet.

### B17 Alpenverein kann man nicht beitreten (K198 aus dem Teil von 5A, Konzeptzeile 9883)
- **Fehlt:** Mitgliedschaft für 50 M im Jahr, eine Rettung im Jahr in den Alpen, Hütten halber Preis. `Geldthema.SetzeAlpenverein` (`Geld/GeldKredit.cs:117`) rufen nur Prüfungen. Selbsttätig treten nur die Leute des Spiels bei (`GeldHaushalt.cs:365`), für den Spieler endet die Jahresfrage vorher.
- **Der Spieler merkt:** Der Alpenverein kommt nirgends vor.
- **Nachweis:** Gelesen. Kein Text dazu in `texte/en*.json`, Suche über alle Karriereseiten im Probelauf ohne Treffer.
- **Wo noch:** keine.
- **Vorschlag:** Eintrag auf der Arbeits- oder Wohnungsseite, beitreten und austreten.

### B18 Tabletten kann der Spieler nicht nehmen (Konzeptzeilen 1356 bis 1378)
- **Fehlt:** Schmerzmittel und Aufputschmittel am Berg. `Spielkern.NimmTablette` (`Leiten/SpielkernLeiten.cs:253`) und `Bergtour.NimmTablette` (`BergtourHelfen.cs:42-44`) rufen nur Prüfungen. Das selbsttätige Einnehmen schließt den Spieler aus (`ExpeditionLager.cs:86`).
- **Der Spieler merkt:** Medizin liegt im Gepäck, aber es gibt keinen Knopf dafür.
- **Nachweis:** Gelesen. Kein Knopf und kein Text in Seiten, `texte` und `oberflaeche`.
- **Wo noch:** Tour und Expedition.
- **Vorschlag:** Knopf beim Ausruhen, sobald Medizin dabei ist.

### B19 Freigepäck je Fahrzeug zählt nie (K170, K171 aus dem Teil von 5A, dort „Stimmt“)
- **Fehlt:** Wie viel frei mitgeht, hängt laut Konzept vom Fahrzeug ab. `Reiseregeln.Freigepaeck` wird von keiner Rechnung gerufen. `Geld/GeldFahrt.cs:73` berechnet fest 80 kg Übergepäck, geteilt durch 4, je Person.
- **Der Spieler merkt:** Mit großem Auto, Schiff oder Flugzeug kostet das Gepäck gleich.
- **Nachweis:** Gelesen.
- **Wo noch:** alle Reisen mit Expeditionsgepäck.
- **Vorschlag:** Freigrenze des gewählten Fahrzeugs abziehen.

### B20 Verletzt nach Hause fehlt (Konzeptzeilen 4796 bis 4815, nicht in der Liste)
- **Fehlt:** Krankenhaus ab „schwer“, ein Begleiter, schwer Verletzte müssen fliegen, liegend braucht zwei Plätze, ohne Versicherung zahlt man das Krankenhaus im Ausland selbst. `Heimwegregeln.Verletzt` (`Notfall/Heimweg.cs:83`) wird nie gerufen, und im Geld gibt es keine Krankenhausrechnung.
- **Der Spieler merkt:** Nach einem schweren Unfall kostet die Heimreise nichts Besonderes, die Versicherung macht dabei keinen Unterschied.
- **Nachweis:** Gelesen. Nur die Sperrtage zu Hause gibt es (`LeuteGesundheit`).
- **Wo noch:** Tour und Expedition.
- **Vorschlag:** Die vorhandene Regel bei der Heimreise rufen und die Rechnung buchen.

### B21 Flug zum Basislager entscheidet das Spiel (K159, K161 aus dem Teil von 5A, dort „Stimmt“, Konzeptzeilen 2958 bis 2966)
- **Fehlt:** Wahl zwischen Fliegen und Gehen mit dem Nachteil, dass die Höhenanpassung fehlt, und die Möglichkeit, nur Material fliegen zu lassen. `ZeitthemaReisen.cs` (Plan, um Zeile 70 bis 87) fliegt selbst, wenn es schneller ist und sich rechnet. Material allein fliegt nie (`Bergflugregeln.MaterialKg` wird nie benutzt).
- **Der Spieler merkt:** Er wird nicht gefragt und bezahlt den Flug mit.
- **Nachweis (nachgestellt ohne Knöpfe):** Probelauf mit viel Geld, bei 161 Zielen ist die Reise kürzer als der Fußmarsch, ohne Rückfrage.
- **Wo noch:** Touren mit denselben Zielen.
- **Vorschlag:** Auf der Planungsseite wählen lassen, mit Preis, gesparten Tagen und dem Hinweis auf die Höhe.

## Schwere C

| Nr | Regel | Was fehlt oder stört | Nachweis | Vorschlag |
|---|---|---|---|---|
| C1 | K456 | Der Satz, dass man Griffe vom Bild nicht erkennt, kommt nie | `Welt/Wissensregeln.cs:119` rechnet, sagt nichts | Satz ergänzen |
| C2 | K426 | Vorschläge der Figur ohne Begründung und ohne Mitkommende | `Seiten/Karriere/PlanenSeite.cs:55-56` | Eine Zeile Warum |
| C3 | K440 | Bei Partner oder Kind wird der Spieler aus dem Zelt in eine kleine Wohnung gesetzt und bezahlt den Umzug, ohne Mitteilung vom Spiel | `Geld/GeldHaushalt.cs:135-140` | Mitteilen und Wohnung wählen lassen |
| C4 | K455 | Wer nach einem Bild fragt, verrät nichts (nach einem Berg fragen verrät den Plan) | `Geld/GeldAusruestung.cs:294-309`, `Beziehungen/Tricks.cs:124` | Auch beim Bild den Plan merken |
| C5 | K482 | Der Grund eines Neins soll erst ab Sympathie 68 kommen, er kommt immer | `Seiten/Karriere/LeitenSeite.cs:37` | Grenze anwenden |
| C6 | K364 | Eine zweite Fassung nimmt das erste Urteil nie zurück | `Beziehungen/NachDerTour.cs`, `Tricks.cs:351` | Beim vertrauteren Erzähler neu urteilen |
| C7 | K355 | Lange im Zelt wirkt nicht stärker, nur einmal ab 3 Sturmtagen | `Leiten/Zusammenhalt.cs:33`, `ExpeditionTag.cs:536` | Je weiterem Tag noch einmal |
| C8 | K411, K431 | Bei Leuten des Spiels wechselt die Bedeutung des Kletterns nur beim großen Traum, nicht schon bei verbauten Touren | `Planung/PlanungSaison.cs:52` und `:120` | Wie im Konzept zwei Stufen |
| C9 | (Sammelziele) | Der Stand der Sammelziele wird nie gezeigt (das Konzept verlangt die Anzeige nicht ausdrücklich) | `Ruhm/RuhmTouren.cs:171`, nur Prüfungen | Im Tagebuch zeigen |
| C10 | K161 | Bei Verspätung auf der Reise kommt der Satz (Anschluss verpasst, Straße gesperrt) nie, das Ereignis hört niemand | `Zeit/ZeitthemaReisen.cs:106` | Satz in der Reiseszene |
| C11 | (Konzept Seite 186) | Der Hinweis, dass man in den Staatskader kann, erscheint nie | `NeuerKletterer.cs:191`, nur Prüfungen | Beim Erzeugen zeigen |
| C12 | (Konzeptzeilen 4491 und 4534) | Wird das Geld auf der Expedition knapp (Hochträger heimschicken oder zahlen), kommt nie vor | `Krisenregeln.cs:88`, nur Prüfungen. Ob das Geld unterwegs überhaupt knapp werden kann, ist offen | Regel anschließen oder streichen |

## Verdacht oder offen

* **K551 Verdacht.** Wer mit dem Hauskauf wartet, dessen Anzahlung zählt bei der nächsten Tour womöglich nicht als Geld fürs Haus (`Beziehungen/Zuhause.cs:224-232`). Nicht nachgestellt.
* **K437 offen.** Ob bei weniger als einem Jahr Geld zuerst noch die große Tour kommt, habe ich nicht belegen können (`Geld/GeldJahresfrage.cs`). Dafür braucht es einen Versuch mit einer Figur des Spiels in genau dieser Lage.

Schon früher gemeldet und nicht neu gezählt sind K348 und K349 (`BERICHT_REDWM.md` Nr. 56).

## Nachtrag, Regeln die in der Liste fehlen (Stichprobe)

Die Liste selbst habe ich nicht angefasst, damit sich die beiden Prüfer nicht in die Quere kommen.

| Konzept | Regel | Rechnet | Spieler |
|---|---|---|---|
| P92 | Liste mit Fristen zum Vorbereiten, Erinnerung zwei Wochen vorher | ja | ja (`Seiten/Karriere/FahrtSeite.cs:34`) |
| P277 | Wann ein Kletterer Vereinschef wird | ja | ja, Frage an den Spieler (`Expeditionen/Vereine.cs:106`) |
| P321 | Wer vom Klettern leben kann und wem es alles ist | ja, Zahlen nicht geprüft | nichts zu wählen |
| P342 | Zu schwache Expedition merkt es | ja für Leute des Spiels | nein, siehe B2 |
| P350 | Was einer überhaupt klettert | ja für Leute des Spiels | wählt selbst |

## Noch zu wissen

* K661 steht weiter auf „halb“. Die Verteilung nach Alter ist schon früher als noch nicht abgestimmt gemeldet.
* Die Versuche in `redwm/k2/*.cs.txt` laufen in einer Kopie des Projekts. Die Datei dort nach `spiel/kern.tests/` legen und `dotnet run -c Release --project kern.tests -- tests --filter K2_` aufrufen.

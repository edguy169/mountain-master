# Auftrag S6: Oberfläche

Stand 24.12.2026. Freigegeben vom Auftraggeber. Grundlage sind der Coding-Plan (`konzept/Codingplan_Prototyp_v10.md`) und das Konzept (`konzept/Konzept_v455.txt`, per Suche nach der P-Nummer). Bei Widerspruch gilt `konzept/`.

## Regeln für diesen Chat

- Zuerst `CLAUDE.md`, `REGELN.md`, `STAND.md` lesen, dann diesen Auftrag, den Coding-Plan mit dem Abschnitt „Tempo und Speicher von Anfang an“, `spiel/BERICHT_S0.md` und den vorhandenen Code in `spiel/`.
- Antworten an den Auftraggeber auf Deutsch, kurz, ohne Fachwörter und ohne Gedankenstriche. Er programmiert nicht.
- Gemacht wird nur dieser Strang. Darin nicht von sich aus anhalten, auch nicht wegen vollem Gesprächsspeicher: dann Zwischenstand in den Bericht und weiterarbeiten.
- Paket für Paket: bauen, prüfen, hochladen, nächstes Paket.
- Keine Regeln erfinden. Ist etwas im Konzept nicht geregelt, kommt es als Frage mit Vorschlag in den Bericht, und es geht mit einer markierten Annahme weiter.
- Keine Unteragenten, keine GitHub Actions, keine Schlüssel im Repo. Kein Test über 20 Minuten. Nur die eigenen Proben laufen lassen, höchstens ein Gesamtlauf am Ende.
- Die Python-Vorlagen in `verfahren/spiel/` bleiben unverändert. Findest du dort einen Fehler oder einen Widerspruch zum Konzept, kommt er in den Bericht.
- Kein Text für den Spieler im Code, alles über `spiel/texte/en.json` und `de.json`.

## Drei Stränge gleichzeitig

S1, S2 und S6 laufen nebeneinander in eigenen Chats. Jeder arbeitet nur in seinen Ordnern:

| Strang | Ordner |
|---|---|
| S1 Welt am Berg | `spiel/kern/Welt/`, `spiel/kern/Daten/`, Tests `spiel/kern.tests/Welt/` |
| S2 Kletterer | `spiel/kern/Kletterer/`, Tests `spiel/kern.tests/Kletterer/` |
| S6 Oberfläche | `spiel/oberflaeche/`, `spiel/fenster/`, `spiel/kern/Seiten/`, `spiel/BRUECKE.md` |

Gemeinsame Dateien (`Spielkern.cs`, `Program.cs` der Tests, `texte/*.json`, `daten_pflicht.json`) nur mit kleinen Einfügungen ändern. Texte beginnen mit dem Namen des Strangs (`welt.`, `kletterer.`, `seite.`). Vor jedem Hochladen `git pull --rebase`, danach bauen und die eigenen Tests laufen lassen. Bei einem Konflikt beide Seiten erhalten.

## Antworten auf die Fragen aus S0

Würfel, Einstellungen, Texte für Entwickler und die Nachricht ohne Nummer bleiben, wie sie sind. Die verschobenen Zahlen der vier Proben sind geprüft und in Ordnung. Statt der fehlenden Datei von `erfolge_bis_1962` gilt das fertige Ergebnis `daten/erfolge_bis_1962.json`, die Probe selbst wird nicht übertragen.

## Vorlagen

Die Bilder in `oberflaeche/` zeigen, wie es aussehen soll, der Aufbau dazu liegt als HTML in `oberflaeche/entwurf_html/`. Bild und Konzept gehen vor. Personen und Zahlen darauf sind Beispiele. Alle Texte im Spiel sind Englisch, Deutsch wird mitgefüllt. Keine kleinen Unterzeilen, die nur wiederholen, was schon dasteht.

## Die Pakete

| Nr. | Paket | Konzept | Vorlage | Fertig heißt |
|---|---|---|---|---|
| S6.0 | Protokoll | Coding-Plan, Tempo | `spiel/fenster/Protokoll.cs` | Das Fensterprotokoll sammelt im Speicher und schreibt einmal beim Schließen, auch nach einem Absturz des Spiels |
| S6.1 | Seiten vor der Tour | P323, P325, P330 | `prototype_start, climb, team, home, look, talent, character, packing, menu, settings .png` | Alle Seiten mit festen Beispielwerten, durchklickbar von Start bis zur Packliste. Menü oben rechts mit Speichern, Laden, Einstellungen, Beenden. Einstellungen für Sprache, Einheiten und Anzeige |
| S6.2 | Seiten auf Tour | P303, P304, P325 | `expedition_basecamp, expedition_plan, expedition_tomorrow, on_the_mountain, emergency, question, prototype_report .png` | Expedition, Am Berg, Notfall und Bericht mit festen Beispielwerten. Der Platz für die 3D-Ansicht ist da, noch mit einem Standbild |
| S6.3 | 3D-Ansicht im Spiel | P106, P107, P325, P333 | `ansicht/`, `new_route.png` | Erst anfangen, wenn S1.1 hochgeladen ist und Schritt 4c fertig ist. Ist es dann noch nicht so weit, S6.3 weglassen und nach S6.2 berichten |

- Die Oberfläche rechnet keine Spielregeln. Jede Seite bekommt fertige Werte über die Brücke, die Beispielwerte liegen im Kern unter `spiel/kern/Seiten/Beispiel/`, damit später nur diese Stelle durch echte Werte ersetzt wird.
- Köpfe zeichnet der Zeichner aus `oberflaeche/gesichter/live/`, höchstens 0,5 s je Kopf, ein gezeichneter Kopf wird behalten und nicht noch einmal gezeichnet. three.js, Schriften und Bilder liegen im Spiel, nichts kommt aus dem Internet.
- Skaliert wird immer in 16:9 (`daten/oberflaeche.json`).
- Prüf jede Seite selbst an einem Bildschirmfoto in 1920 mal 1080 und 1280 mal 720, auf Englisch und Deutsch, gegen die Vorlage. Nichts darf abgeschnitten sein oder sich überlappen. Die Fotos kommen in `spiel/fotos/`, je Seite eins.

## Tempo, bei jedem Paket

Dateien nur beim Start und beim Betreten einer Gegend lesen, geschrieben wird nur beim Speichern. Nachschlagen statt in Schleifen suchen. Jede Probe schreibt ihre Zeit mit, und ein Zähler prüft, dass während der Rechnung keine Datei gelesen oder geschrieben wird. Rot wird sofort umgebaut.

## Bericht

`spiel/BERICHT_S6.md`: je Paket fertig oder nicht, was geprüft wurde, Zeiten, Abweichungen von der Vorlage, Annahmen, Fragen mit Vorschlag. Dazu in `STAND.md` die eigene Zeile pflegen. Danach auf die nächste Freigabe warten.

## Nachtrag S6.3, 3D-Ansicht im Spiel (freigegeben 24.12.2026)

FIX-3 und Schritt 4c sind angenommen, S6.3 kann beginnen.

1. **Ansicht einhängen.** `ansicht/` läuft im Spiel auf der Seite Am Berg und beim Aussuchen der Route, an der Brücke statt über einen eigenen Server. Sie liest die gepackten Karten aus 4c. Es gibt nur ein Programm für die Ansicht, keine zweite Fassung im Spiel.
2. **Werte je Feld kommen vom Kern**, mit dem, was der Kletterer weiß (S1.4), nicht was wirklich dort ist. Ein Klick auf ein Feld zeigt, was im Konzept unter P325 steht, Häufigkeit nur in Worten.
3. **Bauliste** aus `STAND.md` abarbeiten (eigener Punkt, Kamera, Nebel und Nacht, andere Leute, verirrt, Schnee, Tageszeit, Lager, Fixseile, Spuren). Die Muster für Spalten und Wechten zeichnet der Kartenbau am Everest, hier nur lesen, was die Karte liefert.
4. **Linie mit gedrückter Maustaste ziehen (P333).** Der Kern dafür ist fertig, `Linienplaner` mit `AusStrich`, `Tippe`, `Zuruecknehmen`, `Markiere`, `Umwege`, `Vorschlaege`, `Beurteile` (siehe `spiel/BERICHT_S4b.md`). Dazu Umwege per Klick und „3 fields never seen“.
5. **Wert der Tour** beim Planen (`Tourwertung.Schaetze`) und im Bericht (`Tourbericht.Zeilen`).
6. **Tempo.** Eine Gegend ist in unter 5 Sekunden da (P324), beim Drehen flüssig, auch am Eiger. Kein Zugriff aufs Internet.
7. Jede Seite an Bildschirmfotos prüfen, beide Größen, Englisch und Deutsch.

Was S4a noch nicht liefert (Entscheidungen, Fragen), bleibt mit Beispielwerten stehen und wird mit S5.1 angeschlossen. Bericht in `spiel/BERICHT_S6.md` ergänzen, danach warten.

Frage aus FIX-3: Am Anfang steht „Tod endgültig“, wie vorgeschlagen.

## Abnahme S6.3 (24.12.2026)

Angenommen, 406 Prüfungen und alle Proben grün. Fragen: Spielstände bleibt einer, „West Germany“ und „East Germany“ bis 1990 ja, Fragen 1, 3 und 4 zu S6.3 so lassen, englische Routennamen kommen mit den Karten. Die Gesichter zur Auswahl macht der Betreuer mit dem Auftraggeber neu.

## Nachtrag S6.4, die Seiten an das Spiel hängen (24.12.2026)

Die Beispielwerte verschwinden Seite für Seite, dafür kommen die echten Werte aus dem Kern (`ISeitenwerte`). Am Ende spielt man eine ganze Tour vom Start bis zum Bericht.

1. **Vor der Tour.** Ort, Zeit, Route, eigene Linie, Team, neuer Kletterer, weitere Teams, Packliste, Modus. Losgehen startet die echte Tour (S4a).
2. **Routen dürfen in der Wand enden (P340).** Der Knopf „Not at the top yet“ sperrt nicht mehr. Stattdessen steht dort, dass die Route in der Wand endet, es keinen Gipfel gibt und man abseilt. Der Wert zeigt die Länge mit, eine neue Route mit 354 m am El Capitan ist nicht 630 wert.
3. **Am Berg.** Szenen, Entscheidungen, Gespräche und „Only danger“ und „Skip to the end“ aus S5a, sobald sie da sind. Bis dahin die Ereignisse aus S4a in einfacher Form.
4. **Expedition und Basislager** aus S4e, dazu Fernglas, Beobachten und Erkunden als Aktion für den Spieler.
5. **Notfall** aus S4c, **andere Teams** auf Karte und Liste aus S4d.
6. **Bericht** aus S4b mit dem, was wirklich passiert ist.
7. **Everest** mit der echten Karte `massiv_01_everest`, das Standbild fällt weg. Karten kommen aus dem Kartenprojekt (`werkzeug/karten_holen.sh`). Sobald das läuft, sagt der Bericht Bescheid, dann verschwindet `massive/` aus diesem Projekt.
8. **Laden.** Der Eiger braucht als erste Gegend 8,3 Sekunden, erlaubt sind 5. Messen, woran es liegt, und verbessern.
9. **Probe.** Ein Programm spielt über die Oberfläche 200 ganze Touren mit zufälligen Entscheidungen, mit Speichern und Laden mittendrin. Kein Abbruch, keine Sackgasse, kein Beispielwert mehr.

Reihenfolge nach dem, was in den Paketen schon fertig ist. Fehlt etwas aus S4c, S4d, S4e oder S5a, mit dem nächsten Punkt weitermachen und später zurückkommen. Fremde Ordner nur aufrufen, kleine Anschlüsse sofort hochladen.

## Nachtrag aus FIX-5b (24.12.2026), nach S6.4

Zwei Seiten fehlen noch: Rollen im Team vergeben (`Expedition.Rollen`, `GibRolle`) und die Frage im Sturm, wer hinausgeht und die Zelte sichert (`Sturmfrage`, `AntworteSturm`). Texte auf Deutsch und Englisch sind da (`Leitentexte.Schluessel(Teamrolle)`, `Leitentexte.Sturm`).

**Aus FIX-5c:** In `kern/Seiten/Spiel/SpielwerteExpedition.cs` fällt die Zeile weg, die vor `Lagerszenen.Tag()` mit `RemoveAll` und `Bekommtmit` alles streicht. Sonst kommen keine Nachrichten über andere an.

**Aus FIX-6:** Nach dem Abbrechen steigt die Expedition erst ab (`Expedition.ZiehtAb`). Im Kopf der Seite „Abstieg“ zeigen, und „Weiter“ läuft von selbst bis unten durch und hält nur an, wenn etwas passiert.

## Freigabe der Nachträge (25.12.2026, 12:00 Uhr)

Der Nachtrag aus FIX-5b samt den Punkten aus FIX-5c und FIX-6 ist freigegeben. Dazu:

1. **Pendeln** (S4b, `spiel/BERICHT_PENDELN.md`): Knöpfe und Texte auf der Seite Am Berg ansehen, ob alles ankommt, was der Kern liefert.
2. **Allein weiter** (S4e): Die Frage „Außer dir geht keiner mehr mit. Gehst du allein weiter?“ auf der Expeditionsseite prüfen.
3. **Alle 320 Karten.** Beim Aussuchen vor der Tour alle Gebirge aus dem Kartenprojekt anbieten, auch die Karten der letzten Nacht. Zehn Karten aus verschiedenen Gegenden öffnen (darunter eine Kletterwand, ein Vulkan, eine aus der Antarktis und die größte), je eine Tour losgehen lassen. Fehler der Karten in den Bericht, nicht selbst beheben, dort arbeitet der Betreuer.
4. **Nächte einzeln nennen (Z1)**, wenn der Kletterer schätzt, wie lange es noch dauert.

Danach folgt S8.2, die Seiten für die Abenteuer, das macht S4b. Deshalb am Ende im Bericht in wenigen Zeilen, wie man eine neue Art Tour in die Auswahl hängt.

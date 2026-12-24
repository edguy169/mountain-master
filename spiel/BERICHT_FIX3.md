# Bericht FIX-3, Spielstand, Seiten, Oberfläche

Stand 24.12.2026. Alle zehn Funde waren am neuen Stand noch da und sind behoben, keiner war falsch. Das Fenster ist nur übersetzt, unter Windows lief es noch nicht.

## Die Funde

Die Prüfungen ohne Ortsangabe stehen in `kern.tests/Seiten/SpielstandSeitenTests.cs`.

| Fund | Behoben, wie | Prüfung, die ihn jetzt bemerkt |
|---|---|---|
| A2 Tour nach dem Laden weg | Gespeichert wird die Seite im Spiel und nie die Einstellungen. Läuft eine Tour, geht es nach dem Laden immer in der Tour weiter, auch bei alten Spielständen | `Aus_den_Einstellungen_gespeichert_...`, `Ein_alter_Spielstand_mit_den_Einstellungen_...` |
| A4 mit K6 halb geladen | Laden geht ganz oder gar nicht. Vorher merkt sich der Kern alles, was er hält, und stellt es bei einem Fehler genau so wieder her (`Spielstand/Abzug.cs`). Neue Teile aus S4 und S5 sind von selbst dabei | `Geht_das_Laden_nicht_...`, 13 Schäden |
| B4 kein verständlicher Satz | Jeder Schaden an der Datei ergibt einen Satz aus den Sprachdateien. Falsche Nummern fallen schon beim Laden auf | `Jede_beschaedigte_Datei_...`, 12 Dateien |
| B5 Beenden trotz Fehler | Das Spiel bleibt offen, nennt den Grund und fragt. Auch beim Kreuz am Fenster | `Geht_das_Speichern_nicht_...`, `Das_Kreuz_am_Fenster_...` |
| C5 Minus fehlt | Es wird einmal gerundet, daraus kommen Ziffern und Minus | `Zahlen_unter_null_...` |
| C6 gesperrte Liste der Gegenden | Meldung statt Abbruch | `Eine_gesperrte_Liste_...` |
| C7 leeres Englisch | Wird als Fehler gemeldet. Fehlt Englisch ganz, zeigt das Spiel die deutschen Texte, damit man die Meldung lesen kann | `Leeres_oder_fehlendes_Englisch_...` |
| C8 Pfeil blättert weiter | Hält auch an, wenn der Finger abbricht oder das Fenster verschwindet | `probe_oberflaeche.py`, Abschnitt `halten` |
| K5 zwei Modi | Siehe unten | sechs Prüfungen, dazu 6.000 wilde Klicks mit Speichern, Laden, Beenden und Neustart, Abschnitt `spielstand` der Probe |
| K14 Seil, Tempo, Frei | Drei Zeilen auf der Seite mit Route und Stil, auch im Spielstand | `Seil_Tempo_und_Frei_...` |

A2, A4, B4, C5 bis C8 waren vorher wegen des Fehlers rot. Für B5, K5 und K14 fehlten die Seiten, dort waren die Prüfungen rot, weil es die Wahl noch nicht gab. Die Prüfung zu B5 habe ich danach noch einmal mit dem eingebauten alten Fehler laufen lassen, sie schlägt an.

Die vier unbemerkten Stellen aus Punkt 9 von RED-C liegen in `Welt/` und `Bewegung/`, also nicht in meinen Ordnern.

## Die zwei Modi (K5)

| | Tod endgültig | Tod nicht endgültig |
|---|---|---|
| Speichern | von selbst beim Losgehen, nach jeder Entscheidung, nach jedem Tag und beim Beenden | nur wenn man es selbst tut |
| Laden auf Tour | geht nicht, nur von der Startseite aus, um weiterzuspielen | jederzeit |
| Beenden | speichert und schließt | fragt, wenn es etwas Ungespeichertes gibt |

- Gewählt wird in der letzten Zeile auf der Seite mit Ort und Zeit. Es gilt ab dem Losgehen.
- Wer mitten in einer Frage aufhört, bekommt sie nach dem Laden wieder gestellt.
- Es gibt nur einen Spielstand. Würde eine andere, noch laufende Tour überschrieben, fragt das Spiel vorher.
- Speichern dauert mit 1.000 Kletterern und 50 Lagern in der Mitte 0,02 s, höchstens 0,08 s.

**Für S4a und S5.1.** Nach jeder Entscheidung und jedem Tag `Spielkern.NachEntscheidung()` aufrufen, auch nach der, mit der die Tour endet. Den Rest macht die Funktion selbst. Was über einen Knopf läuft, meldet die Seite mit `Entscheidung(...)` statt `Auswahl(...)` an, dann passiert es von allein.

## Dabei noch gefunden und behoben

- Ein langsamer Klick auf „Weiter“ direkt nach dem Schreiben eines Namens ging verloren (Prüfung in `halten`).
- Mit einer Nachricht am Knopf vorbei kam man auf Tour in „New climber“ und von dort nicht zurück.

## Annahmen (so eingebaut)

- Am Anfang steht „endgültig“, weil das Konzept diesen Modus zuerst nennt. Alte Spielstände bleiben beim freien Speichern.
- Ohne Seil gibt es nur beim Stil „Alone“. Dann ist Frei immer an. Nimmt man es heraus, wird normales Allein daraus (P126).
- Fährt Windows herunter, fragt das Spiel nicht. Gespeichert wird dann nur mit endgültigem Tod.
- Seil, Tempo und Frei wirken noch nicht auf die Beispieltouren, das kommt mit S5.1.

## Geprüft

| Was | Ergebnis |
|---|---|
| Ein Gesamtlauf auf dem gemeinsamen Stand | 322 Prüfungen und alle Proben grün, 2 min 50 s |
| Alle Seiten vor und auf der Tour, Englisch und Deutsch, zwei Größen | nichts abgeschnitten, nichts übereinander. Geänderte Seiten selbst angesehen |
| 144 Seitenwechsel | Mitte 0,03 s, längster 0,14 s, Grenze 0,2 s |

Neue Fotos in `spiel/fotos/`: `ziel`, `menue_von_selbst`, `rueckfrage_beenden`, `rueckfrage_nicht_gespeichert`, `rueckfrage_andere_tour`.

## Frage mit Vorschlag

Soll am Anfang „Tod endgültig“ eingestellt sein? Vorschlag: ja, mit einem Klick wechselt man.

## Offen

Unter Windows prüfen: das Kreuz am Fenster, das Herunterfahren und ein abgestürztes Bild (`spiel/start.bat`).

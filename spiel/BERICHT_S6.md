# Bericht S6, Oberfläche

Stand 24.12.2026. Protokoll, Seiten vor der Tour und Seiten auf Tour sind fertig und hochgeladen. Die 3D-Ansicht (S6.3) ist nicht angefangen, weil Schritt 4c laut `STAND.md` noch nicht fertig ist. Alles lief unter Linux mit Chrome und dem echten Kern. Das Fenster selbst ist nur übersetzt und lief noch nie unter Windows.

## Die Pakete

| Paket | Stand | Geprüft |
|---|---|---|
| S6.0 Protokoll | fertig | Sammelt im Speicher, schreibt einmal beim Schließen. Ein echter Absturz in einem eigenen Prozess wird noch geschrieben. Wird das Spiel im Taskmanager abgeschossen, geht das Protokoll verloren |
| S6.1 Vor der Tour | fertig | Start, Ziel, Team, vier Schritte für einen neuen Kletterer, Packliste, Profil, Menü, Einstellungen |
| S6.2 Auf Tour | fertig | Expedition, Wer macht morgen was, Planung, Frage, Am Berg, Notfall, Rucksäcke, ganze Tour und Vorräte zum Nachlesen, Bericht |
| S6.3 3D-Ansicht | nicht angefangen | Wartet auf Schritt 4c. Am Platz der Ansicht steht ein Standbild |

Alle Seiten zeigen feste Beispielwerte. Sie liegen nur unter `spiel/kern/Seiten/Beispiel/`, die Stelle für die echten Werte ist `ISeitenwerte`. Es gibt zwei Beispieltouren. Yosemite und Eiger zeigen die Nose, der Everest zeigt den Südsattel.

## Geprüft

| Prüfung | Ergebnis |
|---|---|
| Jede Seite in 1920 mal 1080 und 1280 mal 720, Englisch und Deutsch | nichts abgeschnitten, nichts übereinander |
| Vergleich mit den Vorlagen am Bildschirmfoto | gemacht, Abweichungen stehen unten |
| 20.000 zufällige Klicks über alle Seiten | kein Abbruch, jede Seite erreichbar, keine Datei gelesen oder geschrieben |
| Speichern und Laden, beim neuen Kletterer und mitten auf beiden Touren | gleiche Seite, gleiche Werte |
| Nichts aus dem Internet | bestätigt |
| Gesamtlauf aller Prüfungen und Proben | 114 Prüfungen und alle Proben grün. Danach kamen noch die Seite Expedition für Wandtouren und eine Prüfung fürs Speichern auf Tour dazu. Dafür liefen nur die Prüfungen für Seiten, Texte und Brücke, alle grün |

## Zeiten

| Was | Gemessen | Grenze |
|---|---|---|
| Seitenwechsel auf Tour, 99 gemessen | Mitte 0,06 s, längster 0,197 s (Am Berg) | 0,2 s |
| Seitenwechsel vor der Tour | Mitte 0,04 s, längster 0,16 s | 0,2 s |
| Kopf zeichnen | hier 6 bis 14 s, **über der Grenze** | 0,5 s |
| Gesamtlauf | 2 min 19 s | 20 min |

- **Köpfe.** Dieser Rechner hat keine Grafikkarte, deshalb sagt die Zeit nichts über einen normalen PC. Ob 0,5 s eingehalten werden, zeigt erst der Lauf unter Windows. Das Protokoll schreibt jede Zeit mit. Allein der Teil ohne Grafikkarte brauchte hier meist 0,3 bis 0,9 s, die Grenze kann also auch auf einem normalen PC knapp werden. Ein gezeichneter Kopf wird behalten.
- **Am Berg.** Der längste Wechsel liegt nur knapp unter der Grenze.

## Abweichungen von den Vorlagen

| Seite | Abweichung | Grund |
|---|---|---|
| Alle | Zeichen fürs Menü auf jeder Seite, auch wo die Vorlage keins hat | so in der Vorlage vom Menü |
| Expedition, Planung, Am Berg | World, Climbers und Geld fehlen | gibt es im Prototyp nicht (P323) |
| Planung | Genehmigung, Anreise, Träger, Geld, Urlaub und Kosten fehlen, rechts stehen die Termine | ebenso |
| Expedition | Everest statt Noshaq | der Noshaq ist nicht im Prototyp |
| Expedition an einer Wand | Seite ohne Vorlage, El Capitan von der Seite mit Camp 4 und den Schlafplätzen | im Konzept steht die Seite für jede Tour über einen Tag |
| Am Berg, Everest | gezeichneter Berg als Standbild | Karte fehlt noch |
| Expedition, Am Berg | „See it in 3D“ und „Change the route“ sind grau mit dem Grund daneben | kommt mit S6.3 |
| Team | Seite für weitere Teams (P328) selbst gestaltet | keine Vorlage |
| Packliste | zu schwerer Rucksack mit Zeichen und Wort | nie nur Farbe |
| Bericht | Haken beim Ausgang | nie nur Farbe |

## Annahmen (im Spiel so eingebaut)

- Laden ist grau, solange es keinen Spielstand gibt.
- Beenden speichert nur, wenn eine Tour läuft.
- Im Profil öffnet „Edit“ dieselben vier Schritte wie beim neuen Kletterer, aber nur vor der Tour.
- Ein Rucksack gilt im Beispiel ab 18 kg als zu schwer. Die echte Grenze hängt an der Kraft und steht im Konzept.
- Solange die eigene Seilschaft am Berg ist, lässt sich auf der Seite Expedition keine Zeit vorspulen. Es geht mit der Szene weiter.
- Wer eine Frage mit dem Kreuz schließt, hat nichts geantwortet.

## Fragen mit Vorschlag

1. **Wie viele Spielstände?** Heute gibt es einen, Speichern überschreibt ihn. Vorschlag: im Prototyp bei einem bleiben.
2. **Gesichter zur Auswahl.** Die Liste `daten/gesichter_auswahl.json` wurde ausgesucht, bevor sich der Würfel für die Gesichter geändert hat. Zu denselben Nummern gehören jetzt andere Gesichter. Vorschlag: die Auswahl einmal neu machen.
3. **Deutschland.** Die Kletterer aus S2 kommen aus „Germany“, die Vorlage nennt „West Germany“. Vorschlag: bis 1990 „West Germany“ und „East Germany“ zeigen.

## Offen

- `spiel/start.bat` einmal unter Windows laufen lassen und `spiel/windows_lauf.txt` zurückgeben.
- S6.3, sobald Schritt 4c fertig ist.

Fotos liegen in `spiel/fotos/`, je Seite eins.

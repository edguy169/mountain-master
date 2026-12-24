# Auftrag Hinüberpendeln (P346, S4b, freigegeben am 24.12.2026, 23:05 Uhr)

Bisher klettert man am King Swing Feld für Feld durch glatten Fels. Neu ist eine eigene Bewegung. Die Regel steht schon im Konzept (Docs), in `konzept/` kommt sie mit v451. Bis dahin gilt dieser Text:

- **Wann es geht.** Fester Stand, Wand mindestens 60 Grad steil, höchstens 30 m seitlich und tiefer als der Stand liegt ein Riss, ein Band oder ein Absatz.
- **Ablauf.** Ablassen 20 Minuten wie eine Seillänge Abseilen (P125). Dann Versuche, je 10 Minuten und Kraft wie eine Kletterstelle.
- **Chance.** Normale Tabelle für eine Stelle (P44) mit Fels. Bis 10 m zählt das Pendel als Wert 3, bis 20 m als 4, bis 30 m als 5 (geändert um 23:07 Uhr, vorher 4, 5, 6). Statt eines Sturzes schlägt man an und verletzt sich wie bei einem Sturz ins Seil.
- **Die anderen** lassen sich danach am Seil hinüber, je 20 Minuten, ohne Versuch.
- **Nicht frei** (P47, P126). Bohrhaken braucht es keine.
- **Rückweg.** Nur mit hängen gelassenem Seil. Sonst drüben weiter hinauf oder abseilen.
- **Für alle gleich.** Auch andere Teams pendeln, und die Suche nach neuen Linien denkt daran.

## Zu bauen

1. **Kern.** Eigene Bewegung in `kern/Bewegung`, auf Abseilen und Klettern aufgebaut, Zahlen in `daten/bewegung.json`. Ein Weg darf ein Pendel enthalten, also zwei Felder verbinden, die sich nicht berühren. Vorgehen, Entscheidungen, Spielstand, Zeitplan, Rückzug und Liniensuche (`kern/Linien`) müssen es kennen. Wer ohne Seil oder allein ohne Selbstsicherung geht, kann nicht pendeln.
2. **Karte Yosemite.** Eagle Ledge liegt bei uns rund 90 m rechts vom Boot Flake. In echt liegt sie vom Betrachter aus links, rund 30 m entfernt und etwas tiefer. Wegpunkt berichtigen, die Linie der Nose ab dort neu setzen (Camp IV mitprüfen) und bei allen Routen, die dieses Stück teilen. Am Gelände ändert sich nichts, nur an den Routen.
3. **Pendel in den Routen eintragen.** Im Yosemite The Nose (Pendel zu den Stovelegs und King Swing), North America Wall, Mirage, Never Never Land, Cosmos, South Seas, Neptune, Grape Race und Quo Vadis. Schreibweise in `FORMAT.md` festhalten, alte Karten ohne Pendel laden unverändert weiter.
4. **Andere Karten nur auflisten.** In der Recherche nennen rund 30 Dateien ein Pendel (Suche nach „Pendel“, „pendulum“). Liste in den Bericht, dort noch nichts ändern, denn heute Nacht werden diese Karten gebaut.
5. **Texte.** Vorschlag, gelungen, danebengegriffen, angeschlagen und Hinüberlassen, Deutsch und Englisch, King Swing mit eigenem Satz.

**Prüfungen.** Der King Swing geht mit Pendel. Eine Tour auf der Nose 1963 läuft damit durch, mitten im Pendel gespeichert und geladen. Nicht frei nach dem Pendel. Zu weit, zu flach oder nach oben geht nicht. Rückzug danach findet einen Weg hinunter. Vergleich je 1.000 Touren The Nose 1963 und 1975, Können 4 und 6, vorher und nachher auf demselben Stand.

**Ordner.** S4c arbeitet gleichzeitig in `kern/Entscheiden`, `kern/Notfall`, `kern/Leiten` und `kern/Teams`. Dort nur kleine Anschlüsse, vorher frisch holen. Bericht `spiel/BERICHT_PENDELN.md`.

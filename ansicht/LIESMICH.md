# Ansicht

Eine Ansicht für alle Massive, für den Kartenbau und fürs Spiel. Sie liest `massive/index.json` und die Ordner der Massive nach `FORMAT.md`.

- `berg.js` ist die Ansicht selbst und das einzige Programm dafür. Das Spiel bindet sie über `spiel/oberflaeche/berg3d.js` ein (siehe `spiel/BRUECKE.md`). Wer hier etwas ändert, ändert beides.
- `app.js`, `index.html` und `texte.js` sind die eigenständige Seite mit Knöpfen, Feldkarte und Routenliste. Dort sieht man die Wahrheit der Karte, im Spiel nur, was der Kletterer weiß.
- Lokal starten: `python3 ansicht/server.py`, dann `http://127.0.0.1:8765/` öffnen.
- Bildschirmfotos: Server starten, dann `python3 ansicht/foto.py '[{"name":"bild","js":"MM.zustand(1)"}]'`, die Bilder liegen in `/tmp/fotos/`. `MM.A` ist die Ansicht aus `berg.js`.
- Als Artifact werden `index.html`, `app.js`, `berg.js`, `texte.js` und der Ordner `massive/` unter denselben Namen veröffentlicht.

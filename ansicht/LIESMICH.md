# Ansicht

Eine Seite für alle Massive. Sie liest `massive/index.json` und die Ordner der Massive nach `FORMAT.md`.

- Lokal starten: `python3 ansicht/server.py`, dann `http://127.0.0.1:8765/` öffnen.
- Bildschirmfotos: Server starten, dann `python3 ansicht/foto.py '[{"name":"bild","js":"MM.zustand(1)"}]'`, die Bilder liegen in `/tmp/fotos/`.
- Texte stehen in `texte.js`, alles andere in `app.js`.
- Als Artifact werden `index.html`, `app.js`, `texte.js` und der Ordner `massive/` unter denselben Namen veröffentlicht.

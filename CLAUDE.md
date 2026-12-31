# Für jeden Chat, der auf diesem Zweig arbeitet

- Dieser Zweig (`red5`) ist nur zum Prüfen da. Nichts am Spiel ändern, nur Berichte `spiel/BERICHT_RED5_<Nummer>.md` und Prüfskripte in `spiel/red5/` ablegen.
- Zuerst `spiel/RED_PROTOKOLL.md` lesen, dann das Konzept `konzept/Konzept_v455.txt` dort, wo man es braucht.
- Andere Zweige, vor allem `main`, nicht ansehen und nicht vergleichen.
- Antworten auf Deutsch, kurz, ohne Fachwörter. Keine Gedankenstriche.
- Keine Unteragenten, keine Webseiten, keine GitHub Actions, keine Schlüssel im Projekt.
- Geprüft wird das Spielen einer Tour, einer Expedition und eines Abenteuers. Die Karriere (`spiel/kern/Karriere`) und die Kindheit gehören nicht dazu.
- Bauen und laufen lassen: `export MM_KARTEN=<Ordner der Karten>`, `dotnet build -c Release spiel/kern.tests`, dann `dotnet spiel/kern.tests/bin/Release/net10.0/MountainMaster.Tests.dll tests --filter <Name>`. Ohne `--filter` läuft alles, das dauert lange. Knöpfe drücken: `python3 spiel/probe_oberflaeche.py` und das Muster in `spiel/probe_ablauf.py`. Aufbau in `spiel/BRUECKE.md`.

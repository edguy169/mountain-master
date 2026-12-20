# Oberfläche

Entwürfe der Hauptseiten (Konzept P304), auf Englisch wie das Spiel. `home.png`, `world.png` `mountain.png` und `new_route.png` zeigen den Stand.
`bau.py`, `welt.py` und `mountain.py` erzeugen die Seiten, `karte.py` die Weltkarte aus `daten/massivliste.json`, `elcap_fotos.py` macht die Bilder aus der echten 3D-Ansicht, `stich.py` die Zeichnung eines Bergs aus Höhendaten.
`amberg.py` baut die Seite am Berg (`on_the_mountain.png`, `emergency.png`), `nose_fotos.py` macht das Bild dazu aus der 3D-Ansicht.
`klick.py` baut daraus die Vorschau zum Durchklicken (`ansehen.html`).
Die Entwürfe sind Vorlagen für Aussehen und Aufbau, kein Spielcode. Personen, Geld und Termine darauf sind Beispiele.
`neu_kletterer.py` baut die Seite New climber (`new_climber.png`, P311), die Köpfe dazu `gesichter/baukasten.py`. Die kleinen Gesichter auf allen Seiten macht `gesichter/ui_leute.py`.

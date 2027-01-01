# Oberfläche

Entwürfe der Hauptseiten (Konzept P304), auf Englisch wie das Spiel. `home.png`, `world.png` `mountain.png` und `new_route.png` zeigen den Stand.
`bau.py`, `welt.py` und `mountain.py` erzeugen die Seiten, `karte.py` die Weltkarte aus `daten/massivliste.json`, `elcap_fotos.py` macht die Bilder aus der echten 3D-Ansicht, `stich.py` die Zeichnung eines Bergs aus Höhendaten.
`amberg.py` baut die Seite am Berg (`on_the_mountain.png`, `emergency.png`), `nose_fotos.py` macht das Bild dazu aus der 3D-Ansicht.
`klick.py` baut daraus die Vorschau zum Durchklicken (`ansehen.html`).
Die Entwürfe sind Vorlagen für Aussehen und Aufbau, kein Spielcode. Personen, Geld und Termine darauf sind Beispiele.
`neu_kletterer.py` baut die Seite New climber (`new_climber.png`, P311), die Köpfe dazu `gesichter/baukasten.py`. Die kleinen Gesichter auf allen Seiten macht `gesichter/ui_leute.py`.

Entwürfe für den Prototyp (P323, P325): `prototyp.py` baut Start, Single climb (Where and when, Team, Packing), New climber in vier Schritten (Home, Look, Talent, Character, ohne den Schritt Start) und den Bericht, dazu Menü und Einstellungen. Die Bilder heißen `prototype_*.png`.

Entwürfe für den World Mode (WM-SEITEN Teil A, 01.01.2027): `wm_seiten.py` baut die 13 fehlenden Seiten ohne Netz, die Ausrüstung mit drei Reitern in drei Bildern. Bilder `gear_home`, `gear_stored`, `gear_with_you`, `week`, `work_money`, `flat`, `family`, `mail`, `calendar`, `newspaper`, `permits`, `lead_expedition`, `club`, `hall_of_fame`, `mentor` (alle `.png`), alle zusammen in `wm_uebersicht.png`. `wm_portraets.py` färbt den Grund der vorhandenen Gesichter nach dem Zustand, `wm_koepfe.py` zeichnet neue Gesichter mit dem Zeichner aus dem Spiel.

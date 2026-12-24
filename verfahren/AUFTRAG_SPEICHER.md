# Auftrag Schritt 4c: Karten kleiner machen

Stand 21.12.2026. Zwischenschritt nach Schritt 4. Schritt 4 ist fertig, der Auftraggeber hat 4c am 21.12.2026 freigegeben. Gemacht wird es von einem Opus-Chat, nicht von dem Chat, der die Karten gebaut hat. Deshalb zuerst das Vorhandene lesen (`REGELN.md`, die Programme in `verfahren/` und `werkzeug/`, `massive/massiv_06_eiger_moench_jungfrau/offen.md`) und darauf aufbauen, nichts neu erfinden.

## Warum

Hochgerechnet aus Yosemite (34 MB für 87 km²) und Eiger (rund 300 MB für 1.481 km²) käme die ganze Welt auf 20 bis 44 GB. Ziel sind höchstens 5 GB für alle Karten. Im Yosemite-Tal sind 43 % das Gelände in 3D, 36 % die Wandnetze, 25 % Felder und Nachbarn, 3 % Bilder. Die Felder sind also nicht das Problem, sondern das, was man in 3D sieht, und das ist überall gleich fein.

## Was sich nicht ändert

- Keine Wand und kein Berg fällt weg. Neue Routen müssen überall gehen (P136, P319). Jede Wand ab rund 70 Grad und 80 m behält ihr Netz.
- Felder, Routen, Werte und Prüfungen bleiben genau gleich. Nur was die Ansicht zeichnet, wird gröber.
- Die Grenze bleibt im Tal (REGELN.md Abschnitt 1).

## Was zu tun ist

1. **Messen.** Die Eiger-Karte aufteilen wie oben: Gelände, Wandnetze, Felder, Nachbarn, Bilder, Sonstiges, je in MB und Prozent.
2. **Gelände in Stufen.** Fein bleibt es an Routen, Lagern, Hütten, Wegen, Zustiegen, am Wandfuß und überall, wo es steiler als rund 30 Grad ist. Grob wird es im Wald, auf Almen, im Tal und am Kartenrand. Der Bereich vom Fuß der Berge bis zum Talboden bekommt die gröbste Stufe. Die Felder liegen weiter genau so auf dem Gelände wie vorher, es darf keine Lücke und keinen Sprung an den Übergängen geben.
3. **Felder und Nachbarn gepackt speichern.** Im Yosemite-Tal werden aus 8,4 MB so rund 3 MB. Das Spiel entpackt beim Laden. Die Ladezeit einer Gegend bleibt unter 5 Sekunden (P324).
4. **Vergleich der Wandnetze.** Am El Capitan ein Bild derselben Wand mit dem heutigen Punktabstand (rund 2 m) und mit 4 m, gleicher Blick, gleiche Felder. Der Auftraggeber entscheidet danach, welcher Abstand gilt. Bis dahin bleibt es bei 2 m.
5. **Neu bauen und messen.** Yosemite und Eiger mit dem neuen Verfahren bauen, beide Prüfungen müssen wieder ja sagen. Größe vorher und nachher je Teil, MB je km², Bauzeit, Ladezeit.

6. **Lawinen eichen (A18).** Am Eiger haben 65 % aller Felder die höchste Stufe der Anzeige, auch Talböden, und die Ausläufe reichen schon bei Stufe 1 über drei Viertel der Fläche. Nach A18 werden die Gefahren beim Bauen jeder Region gegen die echten Routen gehalten, also jetzt hier und nicht erst am Everest. Ziel: flache Talböden, Almen und Wald ohne Lawinenstufe, die höchste Stufe nur in Hängen und Rinnen, die echte Routen als lawinengefährlich nennen, die üblichen Normalwege meist niedrig. Die Zahlen vorher und nachher kommen in den Bericht. Beim Yosemite genauso prüfen.
7. **Entschieden zu `massiv_06/offen.md`.** Die Grenze im Tal bleibt, also 1.481 km². Die 13 Felsrouten über Eis bleiben vorerst so. Die drei Routen mit unpassenden Wegpunkten bessert später die Recherche nach.
8. **Steiles Gelände in der Ansicht (Folgeauftrag vom 21.12.2026).** An steilen Stellen ohne Wandnetz und am Rand von Wandnetzen zeigt die 3D-Ansicht verzerrtes Gelände. Am El Capitan rechts der Hauptwand sind das lange senkrechte Streifen und darunter dunkle Zacken. Ursache: Das Luftbild wird von oben auf das Gelände gelegt und zieht sich an fast senkrechten Flächen in die Länge. Am Rand eines Wandnetzes weicht das Gelände nur halb in den Berg zurück (Maske mit smoothstep in `ansicht/app.js`) und schaut in Zacken hervor. Ziel: Steiles Gelände zeigt kein gestrecktes Luftbild mehr, sondern die Felsstruktur, die es schon für die Wandnetze gibt. Am Rand eines Netzes gibt es keine Zacken, keine Löcher und keine doppelten Flächen mehr. Felder, Werte und Routen bleiben unverändert. Im Bericht ein Bild derselben Stelle vorher und nachher.

8. **Alle Routen hinein, damit die Eiger-Karte danach fertig ist (Nachtrag 24.12.2026).** Vor dem letzten Bau `git pull --rebase`. Die Recherche in `recherche/massiv_06/` ist jetzt vollständig: 250 Einträge an 23 Bergen, in der Karte stehen erst 67 an drei Bergen. Alle kommen hinein, auch die 13, die bisher keine Abschnitte hatten (Lauper-Routen, Nollen, Guggi und andere). Die Blindprobe ist gespeichert (`blindprobe.json`), nach dem Bau kurz vergleichen, wie viele der echten Routen sie gefunden hat (Konzept „Blindprobe“, unter 30 % andere Felder gilt als gefunden).
9. **Keine zwei gleichen Routen (P336, Konzept v447).** Zwei Routen am selben Berg dürfen nie genau dieselben Felder haben. Heute gleich sind Spit Verdonesque Édenté und Deep Blue Sea sowie Eigersanction und Le Chant du Cygne. Die mit geschätztem Verlauf bekommt eine eigene Linie in der Nähe, wenn Wand, Länge und schwerste Stelle passen, sonst fliegt die schlechter belegte aus der Karte. Ähnliche Routen und Varianten bleiben. Leichtester Weg und üblicher Abstieg, die einer Route folgen, sind keine eigenen Routen, sie bekommen nur einen Verweis auf sie (Feld `folgt`). Die Prüfung `widerspruch.py` meldet gleiche Routen ab jetzt als Fehler. Gilt genauso für Yosemite.

10. **Steinschlag nach der Festigkeit des Felses (P103, Nachtrag 24.12.2026).** `steinlast` in `verfahren/bau.py` rechnet mit höchstens dem 1,5-fachen zwischen festem und brüchigem Fels. Im Konzept (P103) sind es vier Stufen, getroffen je Stunde bei einem halben Hektar steilem Fels darüber: sehr brüchig 0,5 %, brüchig 0,12 %, normal 0,025 %, fest 0,005 %. Diese Stufen gelten, je nach Festigkeit des Felses, aus dem die Steine kommen. Der feste Granit am El Capitan muss dadurch viel ruhiger werden als der Eiger. Die Stufen der Anzeige danach neu setzen. Dabei prüfen, ob `stein` je Feld in Prozent je Stunde steht (so liest es das Spiel), und den Satz in `FORMAT.md` berichtigen.
11. **Eiger-Westflanke nachsehen.** Das Spiel findet dort oben 14 Stellen mit Wert 3, dadurch stürzen zwei Amateure auf dem leichtesten Weg zu oft tödlich. Mit der Recherche vergleichen und nur berichtigen, wenn die Quellen leichteres Gelände zeigen.

## Bericht

Eine Tabelle je Karte mit den Größen vorher und nachher, dazu die beiden Vergleichsbilder der Wand und je ein Bild vom groben Rand neben einem feinen Hang. Alles hochladen, `STAND.md` pflegen, dann auf Freigabe warten.

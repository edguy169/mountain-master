# Gesichter, Probe v1

Noch nicht beschlossen (To-do 6.3, L42). Die Köpfe kommen aus dem freien Grundkörper von MakeHuman (Daten unter CC0, github.com/makehumancommunity/makehuman, hier nicht enthalten), werden mit Blender (`pip install bpy`) belichtet und in `druck.py` in einen zweifarbigen Holzschnitt verwandelt. `leute.py` enthält die Beispiele.

**So zeichnet das Spiel selbst (P313).** In `live/` liegt der Zeichner fürs Spiel, ohne Blender. `kopf.bin.gz` (1,1 MB) enthält den Grundkopf und alle Formregler, `export.py` erzeugt sie. `kopf.js` setzt Kopf, Haare, Bart, Kleidung, Mütze, Hut, Helm und Kapuze zusammen und belichtet sie auf der Grafikkarte (three.js), `druck.js` macht daraus den Druck des Jahrzehnts. `live_bau.py` und `seite.js` bauen die Testseite New climber. Die Programme eine Ebene höher (Blender) sind nur noch Vorlage.

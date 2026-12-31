# Liste 4b: jeder Bergname in den Regeln für Genehmigungen und Sperren gegen die Namen der Bergliste.
import json
m = json.load(open("daten/massivliste.json", encoding="utf-8-sig"))
namen = {z[k] for x in m for z in x["ziele"] for k in ("name", "id")}
d = json.load(open("daten/genehmigungen.json", encoding="utf-8-sig"))
gesamt = 0; fehlt = []
def gehe(o, pfad, datei):
    global gesamt
    if isinstance(o, dict):
        for k, v in o.items():
            if k in ("berge", "ausser") and isinstance(v, list):
                for n in v:
                    if isinstance(n, str):
                        gesamt += 1
                        if n not in namen: fehlt.append((datei, pfad + "." + k, n))
            gehe(v, pfad + "." + k, datei)
    elif isinstance(o, list):
        for i, v in enumerate(o): gehe(v, f"{pfad}.{i}", datei)
import glob
for f in sorted(glob.glob("daten/*.json")):
    if f.endswith(("massivliste.json",)): continue
    if f[6:-5] in ("genehmigungen", "expeditionen", "planung", "umplanen", "ziele", "ruhm", "verschollen", "leute", "bedeutung_des_kletterns", "route_aussuchen", "firmen_am_berg", "karriere_figuren", "lebenstraum_1963"):
        gehe(json.load(open(f, encoding="utf-8-sig")), "", f[6:-5])
print(gesamt, "Bergnamen geprüft,", len(fehlt), "gibt es in der Bergliste nicht")
for x in fehlt: print(" ", x)

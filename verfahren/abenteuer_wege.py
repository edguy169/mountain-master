"""Packt die Wege der Abenteuer aus den fertigen Karten nach daten/etappen/abenteuer, ohne Gelände, und trägt Start und höchsten Punkt in daten/massivliste.json ein.
Damit kann im World Mode jedes Abenteuer gerechnet werden, auch wenn die Karte auf dem Rechner fehlt, so wie die Etappenblätter bei den Bergen.
Aufruf: python3 verfahren/abenteuer_wege.py ORDNER_DER_KARTEN"""
import glob, gzip, json, os, re, sys

WURZEL = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..")
aus = os.path.join(WURZEL, "daten", "etappen", "abenteuer"); os.makedirs(aus, exist_ok=True)
regeln = {x["ziel"] for x in json.load(open(os.path.join(WURZEL, "daten", "abenteuer.json"), encoding="utf-8"))["abenteuer"]["liste"]}
liste = os.path.join(WURZEL, "daten", "massivliste.json"); text = open(liste, encoding="utf-8").read()
for pfad in sorted(glob.glob(os.path.join(sys.argv[1], "abenteuer_*", "karte.json"))):
    k = json.load(open(pfad, encoding="utf-8")); r = json.load(open(os.path.join(os.path.dirname(pfad), k["route"]), encoding="utf-8"))
    if k["ziel"] not in regeln: continue
    p = r["punkte"]; weg = {"karte": {n: k[n] for n in ("ziel", "name", "nr", "ordner", "raster")} | {"verzeichnis": {"boden": k["verzeichnis"]["boden"]}},
        "route": {n: r[n] for n in ("kennung", "abschnitte", "wegpunkte", "stationen", "erste", "erste_vermerk", "anreise", "rekorde") if n in r} | {"punkte": {n: [round(x, 3 if n in ("km", "lat") else 1) for x in p[n]] for n in ("km", "z", "x", "y", "spalten", "lat")}}}
    roh = json.dumps(weg, ensure_ascii=False, separators=(",", ":")).encode(); open(os.path.join(aus, k["kurz"] + ".json.gz"), "wb").write(gzip.compress(roh, 9, mtime=0))
    # Die Lage ist der Start, denn dorthin reist man
    w = r["wegpunkte"][0]; i = text.index('"id": "' + k["ziel"] + '"'); j = text.index("}", i); alt = text[i:j]
    neu = re.sub(r'"hoehe": [^,]*,', f'"hoehe": {float(round(max(p["z"])))},', alt); neu = re.sub(r'"lat": [^,]*,', f'"lat": {round(w["lat"], 5)},', neu); neu = re.sub(r'"lon": [^,]*,', f'"lon": {round(w["lon"], 5)},', neu); neu = re.sub(r'"koord": "[^"]*"', '"koord": "gut"', neu)
    text = text[:i] + neu + text[j:]; print(k["kurz"], len(roh) // 1024, "KB")
json.loads(text); open(liste, "w", encoding="utf-8").write(text)

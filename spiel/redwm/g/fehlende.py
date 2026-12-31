"""Liste 1, Teil "zusammengesetzte Texte aus den Daten": gibt es zu jedem Wert aus den Daten einen Text? Aufruf: python3 spiel/redwm/g/fehlende.py"""
import json, glob, os
w = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", ".."))
L = lambda n: json.load(open(f"{w}/daten/{n}.json", encoding="utf-8-sig"))
T = {s: {} for s in ("de", "en")}
for s in T:
    for f in glob.glob(f"{w}/spiel/texte/*.{s}.json"): T[s].update(json.load(open(f, encoding="utf-8-sig")))
def pruefe(titel, schluessel):
    schluessel = sorted(set(schluessel)); fehlt = [k for k in schluessel if not all(k in T[s] and T[s][k] for s in T)]
    print(f"{titel}: geprüft {len(schluessel)} von {len(schluessel)}, ohne Text {len(fehlt)}", *fehlt)
def klein(x): return x.lower().replace("ö", "oe").replace("ä", "ae").replace("ü", "ue")
g = L("genehmigungen")
pruefe("Länder in der Zeitung (Land wechselt zwischen offen und zu)", ["karriere_ruhm.land_" + klein(x) for x in {a["land"] for a in g["laender"] if len({b["art"] == "zu" for b in g["laender"] if b["land"] == a["land"]}) > 1}])
def suche(e, name):
    if isinstance(e, dict):
        for k, v in e.items():
            if k == name: yield v
            yield from suche(v, name)
    elif isinstance(e, list):
        for v in e: yield from suche(v, name)
pruefe("Medizinmeldungen", ["karriere_ruhm.news_medizin_%d" % n["jahr"] for x in suche(L("versorgen_am_berg"), "news") for n in x])

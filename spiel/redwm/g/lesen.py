"""Lesedatei je Ordner: Programm ohne Leerzeilen und Klammerzeilen, hinter jeder Zeile die deutschen Sätze, die sie baut. Aufruf: lesen.py"""
import json, glob, re, os
hier = os.path.dirname(os.path.abspath(__file__)); spiel = os.path.abspath(os.path.join(hier, "..", ".."))
de = {}
for f in glob.glob(spiel + "/texte/karriere_*.de.json"): de.update(json.load(open(f, encoding="utf-8-sig")))
gezeigt = set(); os.makedirs("/tmp/redwm_lesen", exist_ok=True)
ordner = sorted(glob.glob(spiel + "/kern/Karriere/*/"))
for o in ordner:
    name = os.path.basename(o.rstrip("/"))
    with open(f"/tmp/redwm_lesen/{name}.txt", "w", encoding="utf-8") as aus:
        for p in sorted(glob.glob(o + "**/*.cs", recursive=True)):
            aus.write(f"\n=== {os.path.relpath(p, o)}\n")
            for i, z in enumerate(open(p, encoding="utf-8-sig").read().split("\n")):
                t = z.strip()
                if not t or t in ("{", "}", "};", ");") or t.startswith("using ") or t.startswith("namespace "): continue
                zusatz = ""
                if not t.startswith("//"):
                    for m in re.finditer(r'"(@?[a-z0-9_.]+)"', t):
                        k = m.group(1).lstrip("@")
                        if "." not in k and name == "Expeditionen": k = "karriere_expeditionen." + k
                        if k in de and k not in gezeigt: gezeigt.add(k); zusatz += f" ⟪{de[k]}⟫"
                aus.write(f"{i+1} {re.sub(r'^ +', ' ' * ((len(z) - len(z.lstrip())) // 4 - 1), z.rstrip())}{zusatz}\n")
print(len(gezeigt), "Sätze direkt an der Zeile")

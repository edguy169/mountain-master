# Liste 4a: jede Zahl in den Regeldateien der Karriere, deren Name im Programm nirgends als Text vorkommt.
import json, glob, re, collections
alle = {f: open(f, encoding="utf-8-sig").read() for f in glob.glob("spiel/kern/**/*.cs", recursive=True)}
code = "".join(s for f, s in alle.items() if "Platzhalter" not in f)
strs = set(re.findall(r'"((?:[^"\\\n]|\\.)*)"', code))
teile = {p for s in strs for p in re.split(r"[./ ]", s)}
kar = "".join(s for f, s in alle.items() if "/Karriere/" in f)
dateien = sorted(f for f in glob.glob("daten/*.json") if re.search(r'"' + re.escape(f[6:-5]) + r'(\.json)?"', kar))
gesamt = 0; offen = collections.OrderedDict()
def gehe(o, pfad, datei):
    global gesamt
    if isinstance(o, dict):
        for k, v in o.items():
            zahl = isinstance(v, (int, float)) and not isinstance(v, bool) or isinstance(v, list) and v and all(isinstance(x, (int, float)) for x in v)
            if zahl:
                gesamt += 1
                if re.fullmatch(r"[a-z][a-z0-9_]{3,}", k) and k not in teile:
                    offen.setdefault((datei, re.sub(r"\.\d+(?=\.|$)", "", pfad + "." + k)), v)
            gehe(v, pfad + "." + k, datei)
    elif isinstance(o, list):
        for v in o: gehe(v, pfad, datei)
for f in dateien: gehe(json.load(open(f, encoding="utf-8-sig")), "", f[6:-5])
if __name__ == "__main__":
    print(len(dateien), "Dateien,", gesamt, "Zahlen,", len(offen), "Namen ohne Leser")
    for (d, p), v in offen.items(): print(d + p, "=", str(v)[:40])

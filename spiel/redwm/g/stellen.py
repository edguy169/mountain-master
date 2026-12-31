"""Liste aller Texte: zu jedem Schlüssel die Stellen im Programm, die ihn bauen (wörtlich oder aus einem Anfang zusammengesetzt).
Schreibt stellen.tsv und je Thema eine Lesedatei /tmp/redwm_lauf/lese_<thema>.txt mit Methode und deutschen Sätzen nebeneinander."""
import json, glob, re, os, collections
hier = os.path.dirname(os.path.abspath(__file__)); spiel = os.path.abspath(os.path.join(hier, "..", ".."))
en, de = {}, {}
for f in sorted(glob.glob(spiel + "/texte/karriere_*.en.json")): en.update(json.load(open(f, encoding="utf-8-sig")))
for f in sorted(glob.glob(spiel + "/texte/karriere_*.de.json")): de.update(json.load(open(f, encoding="utf-8-sig")))
dateien = sorted(glob.glob(spiel + "/kern/**/*.cs", recursive=True))
zeilen = {p: open(p, encoding="utf-8-sig").read().split("\n") for p in dateien}
woertlich = collections.defaultdict(list); anfang = collections.defaultdict(list)
for p, l in zeilen.items():
    for i, z in enumerate(l):
        if z.strip().startswith("//"): continue
        for m in re.finditer(r'"(@?karriere_[a-z0-9_]*\.?[a-zA-Z0-9_]*)"', z):
            s = m.group(1).lstrip("@")
            if s in en: woertlich[s].append((p, i))
            else: anfang[s].append((p, i))
for p, l in zeilen.items():
    if os.sep + "Expeditionen" + os.sep not in p: continue
    for i, z in enumerate(l):
        if z.strip().startswith("//"): continue
        for m in re.finditer(r'"([a-z0-9_]+)"', z):
            s = "karriere_expeditionen." + m.group(1)
            if s in en: woertlich[s].append((p, i))
            elif m.group(1).endswith("_"): anfang[s].append((p, i))
def methode(p, i):
    """Vom Zeilenindex i zurück bis zum Kopf der Methode (Einrückung 4), vor bis zur schließenden Klammer."""
    l = zeilen[p]; a = i
    while a > 0 and not re.match(r"^    [^ \t{}/\[]", l[a]): a -= 1
    b = i
    if l[a].rstrip().endswith(";") and b == a: return a, a
    b = a
    tiefe, offen = 0, False
    while b < len(l):
        c = re.sub(r'"(?:[^"\\]|\\.)*"', '""', l[b]); c = c.split("//")[0]
        tiefe += c.count("{") - c.count("}")
        if "{" in c: offen = True
        if offen and tiefe <= 0: break
        if not offen and c.rstrip().endswith(";"): break
        b += 1
    return a, min(b, len(l) - 1)
aus = []; ohne = []
for k in sorted(en):
    orte = woertlich.get(k, [])
    art = "wörtlich" if orte else ""
    if not orte:
        passt = [a for a in anfang if k.startswith(a) and not re.fullmatch(r"karriere_[a-z]*[._]?", a)]
        if passt:
            a = max(passt, key=len); orte = anfang[a]; art = "Anfang " + a
    if not orte: ohne.append(k)
    aus.append((k, art, ";".join(f"{os.path.relpath(p, spiel)}:{i+1}" for p, i in orte[:4]), de.get(k, ""), en[k]))
with open(hier + "/stellen.tsv", "w", encoding="utf-8") as f:
    for r in aus: f.write("\t".join(x.replace("\t", " ").replace("\n", "\\n") for x in r) + "\n")
print(len(en), "Texte;", sum(1 for r in aus if r[1] == "wörtlich"), "wörtlich;", sum(1 for r in aus if r[1].startswith("Anfang")), "zusammengesetzt;", len(ohne), "ohne Stelle")

# Methoden, die Texte bauen
meth = collections.defaultdict(set)
for k, orte in list(woertlich.items()) + [(a, o) for a, o in anfang.items() if not re.fullmatch(r"karriere_[a-z]*[._]?", a)]:
    for p, i in orte:
        if "Anschluss" in p and "Platzhalter" in p: continue
        a, b = methode(p, i); meth[(p, a, b)].add(k)
ges = sum(len("\n".join(zeilen[p][a:b+1])) for p, a, b in meth)
print(len(meth), "Methoden mit Texten,", ges, "Zeichen")

def saetze_zu(keys):
    out = []
    for k in sorted(keys):
        if k in en: out.append(k)
        else: out.extend(x[0] for x in aus if x[0].startswith(k) and x[1] == "Anfang " + k)
    return out
schon = set(); os.makedirs("/tmp/redwm_lesen", exist_ok=True)
for (p, a, b) in sorted(meth):
    thema = os.path.basename(os.path.dirname(p))
    if thema in ("Kindheit",): thema = "Kindheit"
    with open(f"/tmp/redwm_lesen/m_{thema}.txt", "a", encoding="utf-8") as f:
        # Kopfkommentar mitnehmen
        c = a
        while c > 0 and zeilen[p][c-1].strip().startswith("///"): c -= 1
        f.write(f"\n=== {os.path.basename(p)}:{a+1}\n")
        for z in zeilen[p][c:b+1]:
            if z.strip() in ("{", "}", "};", ""): continue
            f.write(re.sub(r"^ +", lambda m: " " * (len(m.group()) // 4 - 1), z) + "\n")
        for k in saetze_zu(meth[(p, a, b)]):
            if k in schon: continue
            schon.add(k); f.write(f"   » {k.split('.',1)[1]}: {de.get(k,'')}\n")
rest = [k for k in en if k not in schon]
print(len(schon), "Sätze in den Lesedateien,", len(rest), "nicht")
open("/tmp/redwm_lesen/m_rest.txt", "w").write("\n".join(f"{k}: {de[k]}" for k in sorted(rest)))

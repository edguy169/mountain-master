"""Gemeinsame Lader fuer die Pruefprogramme der Listen. Liest nur, schreibt nichts."""
import json, re, os
R = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
def J(p): return json.load(open(os.path.join(R, p), encoding='utf-8'))
karten = J('daten/karten.json'); massiv = J('daten/massivliste.json'); routen = J('daten/routen.json')
stuecke = {s['nr']: s for g in karten['gebiete'] for s in g['stuecke']}
ziel = {}   # id -> (massivnr, zielobjekt, massivobjekt)
for m in massiv:
    for z in m['ziele']:
        ziel.setdefault(z['id'], []).append((m['nr'], z, m))
LISTEN = {'WELLE1': 'recherche/LISTE_WELLE1.md', 'GRUNDSPIEL': 'recherche/LISTE_GRUNDSPIEL.md', 'WELT': 'recherche/LISTE_WELT.md'}
RE_ST = re.compile(r'^#{2,3} Stück (\S+) (.*?) \((\d+) Ziele, (\d+) Einträge\)(.*)$')
RE_BL = re.compile(r'^#{1,2} Block (.*?)(?: \(Phase (\d): (\d+) Stücke, (\d+) Ziele, (\d+) Einträge\))?$')
RE_IT = re.compile(r'^- \[( |x)\] (.*), (\d+), `(.*)`$')
def parse(name):
    """-> Liste von Einträgen {liste, block, stueck, zeile, name, n, pfad, haken}, dazu Kopfzeilen der Stücke und Blöcke"""
    items, sk, bk = [], {}, {}
    block = None; st = None
    for i, l in enumerate(open(os.path.join(R, LISTEN[name]), encoding='utf-8'), 1):
        l = l.rstrip('\n')
        m = RE_BL.match(l)
        if m and l.startswith(('# Block', '## Block')):
            block = m.group(1).split(' ')[0] if name == 'WELT' else m.group(1)
            bk[block] = dict(zeile=i, kopf=l, phase=m.group(2), st=m.group(3), z=m.group(4), e=m.group(5)); continue
        m = RE_ST.match(l)
        if m:
            st = m.group(1); sk[st] = dict(zeile=i, name=m.group(2), z=int(m.group(3)), e=int(m.group(4)), rest=m.group(5), block=block); continue
        m = RE_IT.match(l)
        if m:
            items.append(dict(liste=name, block=block, stueck=st, zeile=i, haken=m.group(1), name=m.group(2), n=int(m.group(3)), pfad=m.group(4)))
        elif l.startswith('- ['):
            items.append(dict(liste=name, block=block, stueck=st, zeile=i, haken='?', name=l, n=-1, pfad=''))
    return items, sk, bk
def zid(pfad): return os.path.basename(pfad)[:-5]

"""RED5-A. Stellt für die Saaten aus vielspiel.py nur den Aufbau nach und schreibt, ob ein Seil gepackt ist.
Aufruf: python3 seilpack.py <viel.jsonl> <ausgabe.json>   (nur Saaten mit einem Satz über das Seil)"""
import sys, json, re, random, time
import vielspiel as v

def seil(saat):
    r = random.Random(saat); g = v.Spiel(saat)
    try:
        g.roh('start', 'start_fragen'); g.lies_bis_start(); g.an('start', 'neue_tour')
        for zeile, n in (('gebiet', r.randrange(40)), ('berg', r.randrange(8)), ('monat', r.randrange(12)), ('route', r.randrange(6)), ('stil', r.randrange(3)), ('frei', r.randrange(2))):
            for _ in range(n): g.an('ziel', 'zeile_aendern', {'zeile': zeile, 'richtung': 1})
        g.an('ziel', 'weiter')
        if g.seite == 'route':
            rs = g.werte['route'].get('routen', [])
            if rs: g.an('route', 'waehlen', {'id': r.choice(rs[:8]).get('id', '')})
            else:
                g.an('route', 'vorschlagen')
                if g.seite == 'linie': g.an('linie', 'vorschlag', {'nr': 0}); g.an('linie', 'planen')
            if g.seite == 'route': g.an('route', 'planen')
        if g.seite == 'team':
            if r.random() < .4 and len(g.werte['team']['leute']) > 1: g.an('team', 'weg', {'nr': 1})
            g.an('team', 'weiter')
        if g.seite != 'packliste': return None
        return any(re.search('rope', t['name'], re.I) for s in g.werte['packliste']['spalten'] for t in s['teile'])
    finally: g.ende()

if __name__ == '__main__':
    saaten = []
    for z in open(sys.argv[1]):
        d = json.loads(z)
        if d['art'] == 'berg' and re.search(r'\b(rope|ropes|belay|abseil\w*)\b', ' '.join(d['text']) if isinstance(d['text'], list) else d['text']) and d['saat'] not in saaten: saaten.append(d['saat'])
    aus, anfang = {}, time.time()
    for s in saaten:
        if time.time() - anfang > 1000: break
        aus[s] = seil(s)
        json.dump(aus, open(sys.argv[2], 'w'))
    print(len(saaten), 'Saaten,', len(aus), 'nachgestellt, ohne Seil:', sum(1 for x in aus.values() if x is False), 'mit:', sum(1 for x in aus.values() if x))

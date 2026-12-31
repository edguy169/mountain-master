# Vergleicht die am Knopf versprochene Dauer mit der Zeit, die wirklich verging.
# Aufruf: python3 zeitvergleich.py /pfad/zu/den/spielordnern
import json, re, sys, glob, datetime

def zeitpunkt(l):
    d = re.match(r'\w+, (\d+) (\w+) (\d+)', l['datum'])
    u = re.match(r'about (\d+) (am|pm)', l['uhr'])
    if not d or not u: return None
    mon = datetime.datetime.strptime(d[2], '%B').month
    h = int(u[1]) % 12 + (12 if u[2] == 'pm' else 0)
    return datetime.datetime(int(d[3]), mon, int(d[1]), h)

def stunden(t):
    m = re.match(r'about (an|a|\d+)(?: and a half)? (minutes?|hours?|days?)( and a half)?', t)
    if not m: m = re.match(r'about (an|a|\d+) ()', t)
    if not m: return None
    n = 1 if m[1] in ('a', 'an') else int(m[1])
    if ' and a half' in t: n += .5
    e = m[2]
    return n / 60 if e.startswith('minute') else n * 24 if e.startswith('day') else n

faelle = schlecht = 0
for f in sorted(glob.glob(sys.argv[1] + '/*/kern.jsonl')):
    letzter = None; offen = None
    for zeile in open(f):
        if zeile.startswith('AN '):
            m = json.loads(zeile[3:])
            if m.get('seite') == 'berg' and m.get('art') == 'wahl' and letzter:
                w = [x for x in letzter['wahl'] if x['nr'] == m['daten']['nr']]
                if w: offen = (w[0], zeitpunkt(letzter['leiste']), letzter['leiste'])
            continue
        m = json.loads(zeile)
        if m.get('seite') == 'berg' and m.get('art') == 'werte' and 'wahl' in m.get('daten', {}):
            letzter = m['daten']
            if offen:
                w, t0, l0 = offen; offen = None
                t1 = zeitpunkt(letzter['leiste']); s = stunden(w['zeit']) if w['zeit'] else None
                if t0 and t1 and s is not None:
                    faelle += 1
                    ist = (t1 - t0).total_seconds() / 3600
                    if ist > s + 3 and ist > 2 * s:
                        schlecht += 1
                        print(f.split('/')[-2], '|', w['name'], w['zeit'], '|', l0['datum'], l0['uhr'], '->', letzter['leiste']['datum'], letzter['leiste']['uhr'], f'| {ist:.0f} h |', letzter['titel'])
print('Klicks mit Dauerangabe:', faelle, ' davon mindestens doppelt so lang und 3 h länger:', schlecht)

"""RED5-D: P1-14 und P1-48. Zählt Tage, an denen die Seite Sturm meldet, die Kopfzeile aber Regen, Wolken oder Nebel zeigt."""
import json, collections
from hilf import *
zahl = collections.Counter(); bsp = []
for saat, berg, monat in [(118, 'Kangchenjunga', 'June'), (108, 'Kangchenjunga', 'July'), (102, 'Everest', 'June'), (7, 'Everest', 'July')]:
    g = neu(saat); stelle(g, 'art', 'Exped', 6); stelle(g, 'berg', berg, 40) or stelle(g, 'gebiet', berg, 300); stelle(g, 'monat', monat, 12); stelle(g, 'stil', 'Siege', 8)
    g.an('ziel', 'weiter')
    for _ in range(5):
        if g.seite == 'route': g.an('route', 'waehlen', {'id': g.werte['route']['routen'][0]['id']}); g.an('route', 'planen')
        elif g.seite == 'team': g.an('team', 'gewuerfelt'); g.an('team', 'weiter')
        elif g.seite == 'packliste': g.an('packliste', 'los')
        elif g.seite == 'frage': g.an('frage', 'antwort', {'nr': 0})
    for i in range(150):
        if g.seite == 'frage': g.an('frage', 'antwort', {'nr': 0}); continue
        if g.seite == 'berg':
            m = [w for w in g.werte['berg']['wahl'] if w['geht'] and 'Turn back' not in w['name']]
            if not m: print('  keine Wahl am Berg', i, g.werte['berg']['titel']); break
            g.an('berg', 'wahl', {'nr': m[0]['nr']}); continue
        if g.seite != 'expedition': print('  Seite', g.seite, 'nach', i); break
        e = g.werte['expedition']; t = json.dumps({k: v for k, v in e.items() if k != 'wetter'}, ensure_ascii=False).lower()
        kopf = str(e['leiste'].get('wetter', ''))
        if i == 0: print(berg, monat, 'Kopf:', kopf)
        zahl['Tage'] += 1
        if 'storm is raging' in t:
            w = kopf.split(', ')[-1]; zahl['Sturm, Kopf ' + w] += 1
            if w not in ('storm', 'blizzard', 'snow', 'thunderstorm') and len(bsp) < 5: bsp.append((saat, berg, e['leiste']['datum'], kopf))
        j = e['jetzt']
        if j and 'Set out' in j[0]['knoepfe']: g.an('expedition', 'jetzt', {'nr': j[0]['nr'], 'knopf': j[0]['knoepfe'].index('Set out')})
        elif e.get('kann_vorspulen'): g.an('expedition', 'vorspulen', {'wie': 'tag'})
        elif j: g.an('expedition', 'jetzt', {'nr': j[0]['nr'], 'knopf': 0})
        else: print("Halt an Tag", i, g.seite, e.get("jetzt"), e.get("heute"), e.get("kann_vorspulen")); break
    g.ende()
print(dict(zahl)); print(bsp)

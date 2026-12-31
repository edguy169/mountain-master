"""RED5-D: P1-27, P1-51 nachspielen. Aufruf: python3 rest.py 27|51"""
import json, sys, os
from hilf import *

def zu_start(g, stil=None, monat=None, team_wuerfeln=False, art=None, berg=None, route=None, allein=False):
    if art: stelle(g, 'art', art, 6)
    stelle(g, 'berg', berg, 60) or stelle(g, 'gebiet', berg, 320)
    if stil: stelle(g, 'stil', stil, 8)
    if monat: stelle(g, 'monat', monat, 14)
    print({z['id']: z['wert'] for z in g.werte['ziel']['zeilen']})
    g.an('ziel', 'weiter')
    for _ in range(6):
        if g.seite == 'route':
            rs = g.werte['route']['routen']
            r = next((x for x in rs if route and route.lower() in x.get('name', '').lower()), rs[0])
            g.an('route', 'waehlen', {'id': r['id']}); g.an('route', 'planen')
        elif g.seite == 'team':
            if team_wuerfeln: g.an('team', 'team_wuerfeln')
            if allein:
                for i in range(len(g.werte['team']['leute']) - 1, 0, -1): g.an('team', 'weg', {'nr': i})
            g.an('team', 'weiter')
        elif g.seite == 'packliste': g.an('packliste', 'los')
        elif g.seite == 'frage': g.an('frage', 'antwort', {'nr': 0})

def p27(wie):
    g = neu(111); zu_start(g, 'porter', 'May', True, 'Exped', 'Annapurna')
    gesehen = []
    for i in range(80):
        if g.seite == 'frage': g.an('frage', 'antwort', {'nr': 0}); continue
        if g.seite == 'berg':
            b = g.werte['berg']; m = [w for w in b['wahl'] if w['geht'] and 'Turn back' not in w['name']]
            if not m: break
            print('  BERG', b['leiste']['datum'], b['leiste']['uhr'], b['leiste']['ort'], '|', b['titel'], '|', b['text'][:500], namen); g.an('berg', 'wahl', {'nr': m[0]['nr']}); continue
        if g.seite != 'expedition': break
        e = g.werte['expedition']; t = json.dumps(e, ensure_ascii=False)
        for stueck in t.split('"'):
            if 'on the top' in stueck or 'reached the summit' in stueck or 'the summit at' in stueck:
                if stueck not in gesehen: gesehen.append(stueck); print('   ', e['leiste']['datum'], '|', stueck[:200])
        stand = e['leiste']['datum'] + str(e.get('heute')) + str(e['jetzt'])
        if e['jetzt'] and 'Set out' in e['jetzt'][0]['knoepfe']: g.an('expedition', 'jetzt', {'nr': e['jetzt'][0]['nr'], 'knopf': e['jetzt'][0]['knoepfe'].index('Set out')})
        elif e.get('kann_vorspulen'): g.an('expedition', 'vorspulen', {'wie': wie})
        elif e['jetzt']: g.an('expedition', 'jetzt', {'nr': e['jetzt'][0]['nr'], 'knopf': 0})
        else: break
        if g.seite == 'expedition':
            n = g.werte['expedition']
            if n['leiste']['datum'] + str(n.get('heute')) + str(n['jetzt']) == stand:
                if not n['jetzt']: break
                g.an('expedition', 'jetzt', {'nr': n['jetzt'][0]['nr'], 'knopf': 0})
    print(wie, '| Gipfelsaetze:', len(gesehen), '| Ende', g.seite, g.werte.get(g.seite, {}).get('leiste', {}).get('datum'))
    if g.seite == 'bericht': print('   Bericht:', json.dumps(g.werte['bericht'], ensure_ascii=False)[:600])
    g.ende()

def p51():
    g = neu(121); zu_start(g, None, 'Dec', False, None, 'K2', 'Abruzzi', True)
    for i in range(60):
        if g.seite == 'frage': g.an('frage', 'antwort', {'nr': 0}); continue
        if g.seite == 'expedition':
            e = g.werte['expedition']
            if not e['jetzt']: break
            g.an('expedition', 'jetzt', {'nr': e['jetzt'][0]['nr'], 'knopf': 0}); continue
        if g.seite != 'berg': break
        b = g.werte['berg']; w = [x for x in b['wahl'] if x['geht'] and any(s in x['name'] for s in ('Bivouac', 'Stay', 'Wait', 'Rest', 'Sleep'))]
        w = w or [x for x in b['wahl'] if x['geht']]
        if not w: break
        print('  ', b['leiste']['datum'], b['leiste']['uhr'], b['leiste']['ort'], '->', w[0]['name'])
        g.an('berg', 'wahl', {'nr': w[0]['nr']})
    print('Ende', g.seite)
    if g.seite == 'bericht': print(json.dumps(g.werte['bericht'], ensure_ascii=False)[:1500])
    g.ende()

def p46():
    g = neu(117); zu_start(g, None, None, False, None, 'Mont Blanc', 'Go')
    print('Seite', g.seite, '| Route', g.werte['ziel']['zeilen'][4]['wert'])
    e = g.werte['expedition']; j = e['jetzt'][0]; g.an('expedition', 'jetzt', {'nr': j['nr'], 'knopf': j['knoepfe'].index('Change the route')})
    print('  nach Change the route: Seite', g.seite, [r.get('name') for r in g.werte.get('route', {}).get('routen', [])])
    r = next(x for x in g.werte['route']['routen'] if 'ter' in x.get('name', '') and 'Go' in x.get('name', '')); g.an('route', 'waehlen', {'id': r['id']}); g.an('route', 'planen')
    w = 0
    for i in range(40):
        if g.seite == 'frage': print('  FRAGE', json.dumps(g.werte['frage'], ensure_ascii=False)[:700]); g.an('frage', 'antwort', {'nr': 0}); continue
        if g.seite == 'berg':
            b = g.werte['berg']; namen = [x['name'] for x in b['wahl']]
            if 'Go and help' in namen: print('  HILFE', b['leiste']['datum'], b['leiste']['ort'], '|', b['titel'], '|', b['text'][:900], namen); break
            m = [x for x in b['wahl'] if x['geht'] and 'Turn back' not in x['name']]
            if not m: break
            print('  BERG', b['leiste']['datum'], b['leiste']['uhr'], b['leiste']['ort'], '|', b['titel'], '|', b['text'][:500], namen); g.an('berg', 'wahl', {'nr': m[0]['nr']}); continue
        e = g.werte['expedition']
        namen = [(j['nr'], j['knoepfe']) for j in e['jetzt']]
        print(' ', e['leiste']['datum'], [j['titel'] for j in e['jetzt']], e['jetzt'][0]['knoepfe'] if e['jetzt'] else None)
        warte = [(j['nr'], k) for j in e['jetzt'] for k, n in enumerate(j['knoepfe']) if 'Wait' in n]
        raus = [(j['nr'], k) for j in e['jetzt'] for k, n in enumerate(j['knoepfe']) if 'Set out' in n]
        if warte and w < 3: w += 1; g.an('expedition', 'jetzt', {'nr': warte[0][0], 'knopf': warte[0][1]})
        elif raus: g.an('expedition', 'jetzt', {'nr': raus[0][0], 'knopf': raus[0][1]})
        else: break
    g.ende()

def p47():
    g = neu(119); stelle(g, 'berg', 'Eiger', 320) or stelle(g, 'gebiet', 'Eiger', 320); stelle(g, 'route', 'Japanese', 30)
    print({z['id']: z['wert'] for z in g.werte['ziel']['zeilen']}); g.an('ziel', 'weiter')
    for _ in range(4):
        if g.seite == 'route': r = next(x for x in g.werte['route']['routen'] if 'Japanese' in x.get('name', '')); g.an('route', 'waehlen', {'id': r['id']}); g.an('route', 'planen')
        elif g.seite == 'team': g.an('team', 'weiter')
    w = g.werte['packliste']; print(list(w)); print(json.dumps(w, ensure_ascii=False)[:2500])
    g.ende()

{'46': p46, '47': p47}[sys.argv[1]]()

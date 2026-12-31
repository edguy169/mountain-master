"""RED5-A. Liegt ein Hochlager auf Gipfelhoehe? Viele Expeditionen starten und die Lagerhoehen aus dem Spielstand lesen.
Aufruf: python3 gipfellager.py <erste_saat> <anzahl>"""
import sys, json, random, os
from vielspiel import Spiel
n_exp = 0; treffer = []; berge = set()
for saat in range(int(sys.argv[1]), int(sys.argv[1]) + int(sys.argv[2])):
    r = random.Random(saat); g = Spiel(saat)
    try:
        g.roh('start', 'start_fragen'); g.lies_bis_start(); g.an('start', 'neue_tour')
        for zeile, n in (('gebiet', r.randrange(70)), ('berg', r.randrange(8)), ('route', r.randrange(3))):
            for _ in range(n): g.an('ziel', 'zeile_aendern', {'zeile': zeile, 'richtung': 1})
        for i in range(6):
            ziel = {z['id']: z['wert'] for z in g.werte['ziel']['zeilen']}
            if ziel.get('stil') == 'With porters': break
            g.an('ziel', 'zeile_aendern', {'zeile': 'stil', 'richtung': 1})
        ziel = {z['id']: z['wert'] for z in g.werte['ziel']['zeilen']}
        g.an('ziel', 'weiter')
        if g.seite == 'route':
            rs = g.werte['route'].get('routen', [])
            if rs: g.an('route', 'waehlen', {'id': rs[0].get('id', '')})
            if g.seite == 'route': g.an('route', 'planen')
        if g.seite == 'team': g.an('team', 'weiter')
        if g.seite == 'packliste': g.an('packliste', 'los')
        p = g.ordner + '/spielstand.json'
        if g.seite == 'expedition' and os.path.exists(p):
            e = json.load(open(p))['stand'].get('expedition')
            if e:
                h = [round(x['hoehe']) for x in e['lager']][1:]
                if h:
                    n_exp += 1; berge.add(ziel.get('berg'))
                    if h[-1] >= round(e['gipfel_m']) - 30: treffer.append((saat, ziel.get('berg'), ziel.get('route'), h[-1], round(e['gipfel_m'])))
    except Exception as x:
        print('saat', saat, 'Fehler', repr(x)[:100])
    finally:
        g.ende()
print('Expeditionen mit Lagern:', n_exp, 'Berge:', len(berge), 'Lager auf Gipfelhoehe:', len(treffer))
for t in treffer: print(t)

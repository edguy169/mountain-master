"""RED5-D, P1-1: Route am Berg so kuerzen, dass sie dort endet, wo man steht. Geht 'Abstieg' dann nach oben?
Aufruf: python3 abstieg_hinauf.py <erste_saat> <anzahl> <gebiet> <berg> <route> [schritte]"""
import sys
from hilf import *
faelle = hoch = 0
for saat in range(int(sys.argv[1]), int(sys.argv[1]) + int(sys.argv[2])):
    g = neu(saat)
    try:
        if not stelle(g, 'gebiet', sys.argv[3]): print('gebiet fehlt'); break
        if not stelle(g, 'berg', sys.argv[4]): print('berg fehlt', wert(g,'berg')); break
        if not stelle(g, 'route', sys.argv[5], 40): print('route fehlt', wert(g,'route')); break
        stelle(g, 'monat', os.environ.get('MONAT', 'June'), 12); stelle(g, 'jahr', os.environ.get('JAHR', '1975'), 80)
        ziel = (wert(g, 'berg'), wert(g, 'route'))
        g.an('ziel', 'weiter')
        if g.seite == 'team':
            for i in range(len(g.werte['team']['leute']) - 1, 0, -1): g.an('team', 'weg', {'nr': i})
            g.an('team', 'weiter')
        if g.seite == 'packliste': g.an('packliste', 'los')
        if g.seite == 'expedition': g.an('expedition', 'jetzt', {'nr': 0, 'knopf': 0})
        if g.seite != 'berg': print(saat, 'nicht am Berg', g.seite); continue
        for i in range(int(sys.argv[6]) if len(sys.argv) > 6 else 3):
            if os.environ.get('SPUR') and (g.seite != 'berg' or not g.werte['berg']['wahl']): print('    Seite', g.seite, kurz(g))
            if g.seite == 'berg' and g.werte['berg']['wahl']:
                nn = [w['name'] for w in g.werte['berg']['wahl']]
                g.an('berg', 'wahl', {'nr': nn.index('Go on') if 'Go on' in nn else 0})
                if os.environ.get('SPUR'): print('   ', kurz(g))
        b = g.werte['berg']
        if g.seite != 'berg' or not b.get('umplanen'): print(saat, 'kein Umplanen', kurz(g)); continue
        vor = hoehe(b); g.an('berg', 'umplanen'); g.an('linie', 'loeschen'); g.an('linie', 'planen')
        if g.seite != 'berg': print(saat, 'nach planen Seite', g.seite, {k: g.werte.get('linie', {}).get(k) for k in ('felder','grund','meinung','umplanen','oben')}); continue
        faelle += 1; print(saat, ziel, 'vor', vor, '|', kurz(g))
        hoechst = start = hoehe(g.werte['berg']) or vor
        for i in range(30):
            if g.seite != 'berg': break
            b = g.werte['berg']; namen = [w['name'] for w in b['wahl']]
            nr = namen.index('Climb down') if 'Climb down' in namen else (0 if namen else None)
            if nr is None: break
            g.an('berg', 'wahl', {'nr': nr})
            if g.seite == 'berg': hoechst = max(hoechst, hoehe(g.werte['berg']) or 0)
        print(saat, 'Start Abstieg', start, 'hoechste Stelle danach', hoechst)
        if hoechst > start + 50: hoch += 1
    finally:
        g.ende()
print('Faelle', faelle, 'davon Abstieg zuerst hinauf', hoch)

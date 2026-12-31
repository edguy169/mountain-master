"""RED5-A. Alle Routen am Nanga Parbat und ein paar andere Achttausender: Hoehe des obersten Lagers gegen Gipfel."""
import json
from vielspiel import Spiel
def lauf(gebiet, routenr, berg_nr=0, saat=112, mitglieder=0):
    zahl = 1
    g = Spiel(saat)
    try:
        g.roh('start', 'start_fragen'); g.lies_bis_start(); g.an('start', 'neue_tour')
        ziel = lambda: {z['id']: z['wert'] for z in g.werte['ziel']['zeilen']}
        for i in range(80):
            if ziel()['gebiet'] == gebiet: break
            g.an('ziel', 'zeile_aendern', {'zeile': 'gebiet', 'richtung': 1})
        for i in range(berg_nr): g.an('ziel', 'zeile_aendern', {'zeile': 'berg', 'richtung': 1})
        for i in range(routenr): g.an('ziel', 'zeile_aendern', {'zeile': 'route', 'richtung': 1})
        for i in range(6):
            if ziel()['stil'] == 'With porters': break
            g.an('ziel', 'zeile_aendern', {'zeile': 'stil', 'richtung': 1})
        z = ziel(); g.an('ziel', 'weiter')
        fragen = []
        while g.seite == 'frage' and len(fragen) < 3:
            fragen.append(g.werte['frage'].get('titel', '')[:120] + ' ' + str(g.werte['frage'].get('antworten'))); g.an('frage', 'antwort', {'nr': 0})
        if fragen: print(fragen)
        if g.seite == 'team':
            if mitglieder: g.an('team', 'team_wuerfeln')
            zahl = len(g.werte['team']['leute']); g.an('team', 'weiter')
        if g.seite == 'packliste': g.an('packliste', 'los')
        while g.seite == 'frage' and len(fragen) < 4:
            fragen.append(g.werte['frage'].get('titel', '')[:160] + ' ' + str(g.werte['frage'].get('antworten'))); g.an('frage', 'antwort', {'nr': 0})
        if fragen and routenr == 0: print(zahl, fragen)
        if g.seite != 'expedition': return z['berg'], z['route'], g.seite
        import os
        if not os.path.exists(g.ordner + '/spielstand.json'): return z['berg'], z['route'][:40], zahl, g.seite
        e = json.load(open(g.ordner + '/spielstand.json'))['stand'].get('expedition')
        if not e: return z['berg'], z['route'], 'ohne Lager'
        return z['berg'], z['route'][:40], zahl, [round(x['hoehe']) for x in e['lager']], 'Gipfel', round(e['gipfel_m'])
    finally:
        g.ende()
if __name__ == '__main__':
    for mit in (1,):
        print('--- Mannschaft gewuerfelt' if mit else '--- nur ich')
        for gebiet, routen in (('Nanga Parbat', 3), ('Everest Region, Khumbu', 2), ('Baltoro, K2', 2), ('Manaslu', 2), ('Dhaulagiri', 2)):
            for r in range(routen): print(lauf(gebiet, r, mitglieder=mit))

"""RED5-A. Folgt das Spiel, wenn ich 'Turn back' waehle? Viele Touren, beim ersten 'Turn back' ab dem 2. Bild klicken.
Aufruf: python3 umkehr.py <erste_saat> <anzahl> <allein 0|1>"""
import sys, json, random, re
from vielspiel import Spiel
def hoehe(b):
    m = re.search(r'([\d,]+) m', b['leiste']['ort']); return int(m[1].replace(',', '')) if m else None
def uhr(b):
    return b['leiste']['datum'].split(',')[0][:3] + ' ' + b['leiste']['uhr']
def main():
    allein = int(sys.argv[3]); faelle = []; klicks = 0; wieviele = {}
    for saat in range(int(sys.argv[1]), int(sys.argv[1]) + int(sys.argv[2])):
        r = random.Random(saat); g = Spiel(saat)
        try:
            g.roh('start', 'start_fragen'); g.lies_bis_start(); g.an('start', 'neue_tour')
            for zeile, n in (('gebiet', r.randrange(70)), ('berg', r.randrange(8)), ('route', r.randrange(3))):
                for _ in range(n): g.an('ziel', 'zeile_aendern', {'zeile': zeile, 'richtung': 1})
            ziel = {z['id']: z['wert'] for z in g.werte['ziel']['zeilen']}
            g.an('ziel', 'weiter')
            if g.seite == 'team':
                if not allein: g.an('team', 'team_wuerfeln')
                else:
                    for i in range(len(g.werte['team']['leute']) - 1, 0, -1): g.an('team', 'weg', {'nr': i})
                g.an('team', 'weiter')
            if g.seite == 'packliste': g.an('packliste', 'los')
            n = 0
            while g.seite == 'frage' and n < 4: g.an('frage', 'antwort', {'nr': 0}); n += 1
            if g.seite == 'expedition':
                e = g.werte['expedition']
                if not e['jetzt'] or not e['jetzt'][0]['knoepfe'] or e['jetzt'][0]['knoepfe'][0] != 'Set out': continue
                g.an('expedition', 'jetzt', {'nr': e['jetzt'][0]['nr'], 'knopf': 0})
            for schritt in range(12):
                if g.seite != 'berg': break
                b = g.werte['berg']; namen = [w['name'] for w in b['wahl']]
                if 'Turn back' in namen and schritt >= 1:
                    h0 = hoehe(b); u0 = uhr(b); zeit = b['wahl'][namen.index('Turn back')]['zeit']
                    k = len(b.get('leute', [])); wieviele[k] = wieviele.get(k, 0) + 1; g.an('berg', 'wahl', {'nr': namen.index('Turn back')}); klicks += 1
                    if g.seite == 'berg':
                        c = g.werte['berg']; h1 = hoehe(c); nn = [w['name'] for w in c['wahl']]
                        if h1 is not None and h0 is not None and h1 > h0 + 30:
                            faelle.append((saat, ziel['berg'], ziel['route'][:40], h0, h1, u0, uhr(c), zeit, c['text'][:80]))
                    break
                if not namen: break
                g.an('berg', 'wahl', {'nr': 0})
        except Exception as x:
            print('saat', saat, 'Fehler', repr(x)[:100])
        finally:
            g.ende()
    print('Allein' if allein else 'Zu mehreren', '| Turn back geklickt:', klicks, '| danach hoeher:', len(faelle), '| Leute je Klick:', wieviele)
    for f in faelle: print(f)
if __name__ == '__main__': main()

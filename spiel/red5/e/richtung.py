# Art 30: eine Sache aendern und vergleichen. Aufruf vom Projektordner: python3 spiel/red5/e/richtung.py [berg ...]
import json, subprocess, sys, os, time
L = 'spiel/red5/e/Lauf/bin/Release/net10.0/Lauf.dll'
W = json.load(open('daten/wetter.json'))['zonen']
BERGE = {'matterhorn': ('PENNINE_ALPS_VALAIS_ALPS', 3000, (1965, 1985, 2015)), 'nordwand7': ('BERNESE_ALPS', 3000, (1975, 1990, 2015)),
         'nose': ('YOSEMITE_VALLEY', 3000, (1970, 1990, 2020)), 'denali': ('ALASKA_RANGE', 800, (1965, 1980, 2015)), 'everest': ('KHUMBU_MAHALANGUR_HIMAL', 300, (1963, 1995, 2015))}
def mal(z, feld, f, hoch=None):
    a = [min(hoch, x * f) if hoch else x * f for x in W[z][feld]]
    return f'wetter.zonen.{z}.{feld}=' + json.dumps([round(x, 3) for x in a], separators=(',', ':'))
for berg in (sys.argv[1:] or list(BERGE)):
    zone, zahl, jahre = BERGE[berg]
    var = [('normal', {}, [])]
    var += [(f'jahr {j}', {}, ['--jahr', str(j)]) for j in jahre]
    var += [('weniger_stein', {'KARTE': 'Stein:0-9000:0.02'}, []), ('flacher', {'KARTE': 'Steil:0-9000:55'}, [])]
    for feld, name, hoch in (('schnee_mal', 'neuschnee', None), ('wind', 'wind', 1.0), ('niederschlag', 'naesse', 1.0)):
        var += [(f'{name} x0.3', {}, ['--setze', mal(zone, feld, .3, hoch)]), (f'{name} x2', {}, ['--setze', mal(zone, feld, 2, hoch)])]
    for name, env, arg in var:
        t = time.time()
        r = subprocess.run(['timeout', '1100', 'dotnet', L, 'richt', '--berg', berg, '--zahl', str(zahl), '--name', name.replace(' ', '_'), *arg], capture_output=True, text=True, env={**os.environ, **env})
        print(r.stdout.strip() or f'{berg} {name} FEHLER {r.returncode} {r.stderr[-300:]}', f'| {time.time()-t:.0f} s', flush=True)

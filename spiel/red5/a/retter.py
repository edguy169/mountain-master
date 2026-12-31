"""RED5-A. 'The rescuers have found you alive' beim ersten Bild. Eiger Westflanke, Saat 116, mit n Tagen Warten."""
from vielspiel import Spiel
import sys
def lauf(saat, warten, blicke=False, gebiet='Eiger'):
    g = Spiel(saat)
    try:
        g.roh('start', 'start_fragen'); g.lies_bis_start(); g.an('start', 'neue_tour')
        for i in range(80):
            if {z['id']: z['wert'] for z in g.werte['ziel']['zeilen']}['gebiet'].startswith(gebiet): break
            g.an('ziel', 'zeile_aendern', {'zeile': 'gebiet', 'richtung': 1})
        g.an('ziel', 'weiter'); g.an('team', 'weiter'); g.an('packliste', 'los')
        if blicke:
            for k in (2, 3): g.an('expedition', 'jetzt', {'nr': 0, 'knopf': k})
        for i in range(warten): g.an('expedition', 'jetzt', {'nr': 0, 'knopf': 1})
        g.an('expedition', 'jetzt', {'nr': 0, 'knopf': 0})
        return g.werte['berg']['text']
    finally:
        g.ende()
for gebiet in ('Eiger', 'Snowdonia'):
    for warten in (0, 2, 3, 4, 5):
        n = k = 0
        for saat in range(200, 206):
            t = lauf(saat, warten, gebiet=gebiet); n += 1
            if 'rescuers' in t: k += 1
        print(gebiet, 'Warten', warten, 'Tage: Retter beim ersten Schritt', k, 'von', n, flush=True)

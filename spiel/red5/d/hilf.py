"""RED5-D: gemeinsame Hilfe. Dieselben Nachrichten wie die Knoepfe, aufbauend auf red5/a/vielspiel.py."""
import os, sys, re, json
HIER = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, os.path.join(HIER, '..', 'a'))
from vielspiel import Spiel

def neu(saat):
    g = Spiel(saat); g.roh('start', 'start_fragen'); g.lies_bis_start(); g.an('start', 'neue_tour'); return g

def wert(g, id): return {z['id']: z['wert'] for z in g.werte['ziel']['zeilen']}.get(id, '')

def stelle(g, zeile, text, n=200):
    """Die Zeile 'zeile' auf der Zielseite drehen, bis der Wert mit 'text' beginnt oder ihn enthaelt."""
    for _ in range(n):
        if text.lower() in wert(g, zeile).lower(): return True
        g.an('ziel', 'zeile_aendern', {'zeile': zeile, 'richtung': 1})
    return False

def hoehe(b):
    m = re.search(r'([\d,]+) m', b['leiste']['ort']); return int(m[1].replace(',', '')) if m else None

def kurz(g):
    b = g.werte['berg']; l = b['leiste']
    return f"{l['datum'].split(',')[0][:3]} {l['uhr']} | {l['ort']} | {b['titel']} | {[w['name']+'/'+w['zeit'] for w in b['wahl']]}"

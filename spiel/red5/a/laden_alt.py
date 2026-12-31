"""RED5-A. Lädt den Spielstand eines fertig gespielten Spiels in einem frischen Kern (auf einer Kopie) und vergleicht mit dem letzten Bild.
Aufruf: python3 laden_alt.py <spielordner> ..."""
import sys, json, shutil, subprocess, os, re
import vielspiel as v

for ordner in sys.argv[1:]:
    saat = int(re.search(r'saat (\d+)', open(ordner + '/klicks.log').readline())[1])
    g = v.Spiel(saat)
    try:
        shutil.copytree(ordner + '/spieler', g.ordner, dirs_exist_ok=True)
        g.roh('start', 'start_fragen'); g.lies_bis_start()
        g.an('start', 'laden')
        w = g.werte.get(g.seite, {})
        alt = None
        for z in open(ordner + '/kern.jsonl'):
            m = json.loads(z)
            if m.get('art') == 'werte' and m.get('seite') == g.seite: alt = m['daten']
        def kurz(d): return d and {k: d.get(k) for k in ('leiste', 'titel', 'text', 'zeilen') if d.get(k)}
        neu, a = kurz(w), kurz(alt)
        print(os.path.basename(ordner), 'Seite', g.seite, 'gleich' if neu == a else 'ANDERS')
        if neu != a:
            for k in sorted(set(neu or {}) | set(a or {})):
                if (neu or {}).get(k) != (a or {}).get(k): print('  ', k, '\n     vorher', json.dumps((a or {}).get(k), ensure_ascii=False)[:300], '\n     geladen', json.dumps((neu or {}).get(k), ensure_ascii=False)[:300])
    finally: g.ende()

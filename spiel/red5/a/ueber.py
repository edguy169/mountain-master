"""RED5-A. Spielt wie vielspiel.py, bis "the way down leads over the top" kommt, und drückt dann so lange "Turn back" (wenn angeboten).
Aufruf: python3 ueber.py <saat> ..."""
import sys, io, json
import vielspiel as v

class Halt(Exception): pass

for saat in map(int, sys.argv[1:]):
    class S(v.Spiel):
        def satz(s, b): return b['text'] if isinstance(b['text'], str) else ' '.join(b['text'])
        def an(s, seite, art, daten=None):
            super().an(seite, art, daten)
            if s.seite == 'berg' and 'way down leads over the top' in s.satz(s.werte['berg']):
                l = s.werte['berg']['leiste']; print('Saat', saat, 'Satz bei', l['datum'], l['uhr'], l['ort'])
                for n in range(8):
                    b = s.werte['berg']; w = next((w for w in b['wahl'] if w['name'] == 'Turn back' and w['geht']), None)
                    if not w:
                        w = next((w for w in b['wahl'] if w['name'] == 'Go on' and w['geht']), None)
                        if not w: break
                        print('   [Go on]')
                    super().an('berg', 'wahl', {'nr': w['nr']})
                    if s.seite != 'berg': print('   Seite', s.seite, json.dumps(s.werte.get('bericht', {}).get('zeilen'), ensure_ascii=False)[:300]); break
                    b = s.werte['berg']; l = b['leiste']; print('   nach Turn back:', l['datum'], l['uhr'], l['ort'], '|', s.satz(b)[:160])
                raise Halt
    alt = v.Spiel; v.Spiel = S
    v.spiele(saat, io.StringIO()); v.Spiel = alt

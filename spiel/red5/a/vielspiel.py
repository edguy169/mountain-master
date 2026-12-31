"""RED5-A. Spielt viele Touren ohne Oberfläche (dieselben Nachrichten, die die Knöpfe schicken).
Aufruf: python3 vielspiel.py <ausgabe.jsonl> <erste_saat> <anzahl>
Je Spiel: zufälliges Ziel, Losgehen, am Berg zufällige Wahl (meist weiter). Schreibt jeden gezeigten Satz mit Lage."""
import sys, os, json, subprocess, random, tempfile, shutil, datetime, re
HIER = os.path.dirname(os.path.abspath(__file__)); SPIEL = os.path.dirname(os.path.dirname(HIER)); REPO = os.path.dirname(SPIEL)
DLL = os.environ.get('MM_DLL', SPIEL + '/kern.tests/bin/Release/net10.0/MountainMaster.Tests.dll')
AUS = 'texte wissen schnee bild gesicht berg3d'.split()

class Spiel:
    def __init__(s, saat):
        s.ordner = tempfile.mkdtemp()
        s.p = subprocess.Popen(['dotnet', DLL, 'bruecke-stdio', '--repo', REPO, '--einstellungen', s.ordner, '--saat', str(saat)],
                               stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.DEVNULL)
        s.seite = 'start'; s.werte = {}
    def roh(s, seite, art, daten=None):
        s.p.stdin.write((json.dumps({'seite': seite, 'art': art, 'daten': daten or {}}) + '\n').encode()); s.p.stdin.flush()
    def lies_bis_start(s):
        while True:
            z = s.p.stdout.readline()
            if not z: raise RuntimeError('Kern beendet')
            m = json.loads(z)
            if m['art'] == 'zeige': s.seite = m['daten']['seite']
            elif m['art'] == 'werte':
                if m['seite'] == 'start': return
                s.werte[m['seite']] = m['daten']
    def an(s, seite, art, daten=None):
        s.roh(seite, art, daten); s.roh('start', 'start_fragen'); s.lies_bis_start()
        vor = s.seite
        if vor != 'start': s.roh(vor, 'start_fragen'); s.roh('start', 'start_fragen'); s.lies_bis_start()
    def ende(s):
        s.p.kill(); s.p.wait(); shutil.rmtree(s.ordner, ignore_errors=True)

def zeit(l):
    d = re.match(r'\w+, (\d+) (\w+) (\d+)', l['datum']); u = re.match(r'about (\d+) (am|pm)', l['uhr'])
    if not d or not u: return None
    return datetime.datetime(int(d[3]), datetime.datetime.strptime(d[2], '%B').month, int(d[1]), int(u[1]) % 12 + (12 if u[2] == 'pm' else 0))

def spiele(saat, aus):
    r = random.Random(saat); g = Spiel(saat)
    def log(**k): aus.write(json.dumps(dict(saat=saat, **k), ensure_ascii=False) + '\n')
    try:
        g.roh('start', 'start_fragen'); g.lies_bis_start()
        g.an('start', 'neue_tour')
        for zeile, n in (('gebiet', r.randrange(40)), ('berg', r.randrange(8)), ('monat', r.randrange(12)), ('route', r.randrange(6)), ('stil', r.randrange(3)), ('frei', r.randrange(2))):
            for _ in range(n): g.an('ziel', 'zeile_aendern', {'zeile': zeile, 'richtung': 1})
        ziel = {z['id']: z['wert'] for z in g.werte['ziel']['zeilen']}
        log(art='ziel', ziel=ziel)
        g.an('ziel', 'weiter')
        if g.seite == 'route':
            rs = g.werte['route'].get('routen', [])
            if rs: g.an('route', 'waehlen', {'id': r.choice(rs[:8]).get('id', '')})
            else:
                g.an('route', 'vorschlagen')
                if g.seite == 'linie': g.an('linie', 'vorschlag', {'nr': 0}); g.an('linie', 'planen')
            if g.seite == 'route': g.an('route', 'planen')
        if g.seite == 'team':
            leute = len(g.werte['team']['leute'])
            if r.random() < .4 and leute > 1: g.an('team', 'weg', {'nr': 1})
            log(art='team', leute=len(g.werte['team']['leute']), grund=g.werte['team'].get('grund'))
            g.an('team', 'weiter')
        if g.seite == 'packliste':
            log(art='pack', werte=[[t['name'] for t in c['teile']] for c in g.werte['packliste'].get('rucksaecke', [])], fehlt=g.werte['packliste'].get('fehlt'))
            g.an('packliste', 'los')
        if g.seite != 'expedition':
            log(art='halt', seite=g.seite); return
        letzt = None
        for schritt in range(70):
            if g.seite == 'expedition':
                e = g.werte['expedition']
                log(art='expedition', leiste={k: e['leiste'].get(k) for k in ('datum', 'uhr', 'ort', 'wetter')}, jetzt=e['jetzt'], heute=e.get('heute'))
                if not e['jetzt']: break
                j = e['jetzt'][0]; k = 0
                if r.random() < .1 and len(j['knoepfe']) > 1: k = 1
                g.an('expedition', 'jetzt', {'nr': j['nr'], 'knopf': k})
            elif g.seite == 'berg':
                b = g.werte['berg']; l = b['leiste']; t = zeit(l)
                if letzt and t and letzt[1]:
                    log(art='dauer', wahl=letzt[0], soll=letzt[2], ist=(t - letzt[1]).total_seconds() / 3600, von=letzt[3], nach=l['datum'] + ' ' + l['uhr'], titel=b['titel'], text=b['text'])
                log(art='berg', leiste={k: l.get(k) for k in ('datum', 'uhr', 'ort', 'wetter')}, titel=b['titel'], text=b['text'], zitate=b.get('zitate'), leute=b.get('leute'),
                    wahl=[[w['name'], w['zeit'], w['meinung'], w['geht']] for w in b['wahl']], essen=b.get('essen'), bis=b.get('bis_ziel'))
                moeglich = [w for w in b['wahl'] if w['geht']]
                if not moeglich: break
                w = moeglich[0] if r.random() < .82 else r.choice(moeglich)
                letzt = (w['name'], t, w['zeit'], l['datum'] + ' ' + l['uhr'])
                g.an('berg', 'wahl', {'nr': w['nr']})
            elif g.seite == 'bericht':
                b = g.werte.get('bericht', {})
                log(art='bericht', titel=b.get('titel'), zeilen=[[z['name'], z['wert']] for z in b.get('zeilen', [])]); break
            else:
                log(art='halt', seite=g.seite); break
    except Exception as e:
        log(art='fehler', fehler=repr(e), seite=g.seite)
    finally:
        g.ende()

if __name__ == '__main__':
    with open(sys.argv[1], 'a') as aus:
        for saat in range(int(sys.argv[2]), int(sys.argv[2]) + int(sys.argv[3])):
            spiele(saat, aus); aus.flush()

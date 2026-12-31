"""RED5-D: P8-F1. Tour beginnen, der eigenen Figur im Spielstand (Testkopie) eine schwere Krankheit eintragen, neu laden, Anzeige lesen."""
import sys, json, os, subprocess, shutil, tempfile
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from hilf import *
import vielspiel
def lauf(krank):
    g = neu(101)
    g.an('ziel', 'weiter')
    for _ in range(4):
        if g.seite == 'team': g.an('team', 'weiter')
        elif g.seite == 'packliste': g.an('packliste', 'los')
    f = os.path.join(g.ordner, 'spielstand.json'); d = json.load(open(f))
    ich = sorted(d['stand']['koerper'], key=int)[0]
    if krank: d['stand']['koerper'][ich]['leiden'] = [[krank, 3, 100.0, 10.0, 1, 0, -1, 0]]
    json.dump(d, open(os.path.join(tempfile.gettempdir(), 'red5d_stand.json'), 'w'))
    seite = g.seite; g.p.kill(); g.p.wait()
    shutil.copy(os.path.join(tempfile.gettempdir(), 'red5d_stand.json'), f)
    g.p = subprocess.Popen(['dotnet', vielspiel.DLL, 'bruecke-stdio', '--repo', vielspiel.REPO, '--einstellungen', g.ordner, '--saat', '101'], stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.DEVNULL)
    g.werte = {}; g.roh('start', 'start_fragen'); g.lies_bis_start(); g.an('start', 'laden')
    w = g.werte.get(g.seite, {}); l = w.get('leiste', {})
    print(krank or 'gesund', '| Seite', g.seite, '| Zustand', l.get('zustand'), '| Leute', json.dumps(w.get('gruppen') or w.get('team'), ensure_ascii=False)[:250])
    g.ende()

NAMEN="Knoechel Beinbruch Knie Handgelenk Hand Schulter Rippen Ruecken Gehirnerschuetterung Gesicht InnereVerletzung Quetschung OffeneWunde Prellung Blitz ErfroreneFinger ErfroreneZehen Unterkuehlung Durst Hitze Schneeblindheit Lungenoedem Hirnoedem Panik Vergiftung Hoehenkrankheit Hunger Durchfall Hoehenhusten Lungenentzuendung Schlaganfall Herzinfarkt".split()
def alle():
    import subprocess, shutil
    g = neu(101); g.an('ziel', 'weiter')
    for _ in range(4):
        if g.seite == 'team': g.an('team', 'weiter')
        elif g.seite == 'packliste': g.an('packliste', 'los')
    f = os.path.join(g.ordner, 'spielstand.json'); grund = open(f).read(); g.p.kill(); g.p.wait()
    for name in NAMEN:
        d = json.loads(grund); ich = sorted(d['stand']['koerper'], key=int)[0]
        d['stand']['koerper'][ich]['leiden'] = [[name, 3, 100.0, 10.0, 1, 0, -1, 0]]
        open(f, 'w').write(json.dumps(d))
        g.p = subprocess.Popen(['dotnet', vielspiel.DLL, 'bruecke-stdio', '--repo', vielspiel.REPO, '--einstellungen', g.ordner, '--saat', '101'], stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.DEVNULL)
        g.werte = {}; g.roh('start', 'start_fragen'); g.lies_bis_start(); g.an('start', 'laden')
        l = g.werte.get(g.seite, {}).get('leiste', {})
        print(name, '->', l.get('zustand', {}).get('text'), flush=True)
        g.p.kill(); g.p.wait()
alle()

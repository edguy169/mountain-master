"""Python-Seite der Probe: würfelt mit der unveränderten Vorlage verfahren/spiel/eigenschaften_probe.py und fasst alles
in Prüfsummen zusammen. Gegenstück: EigenschaftenProbe.cs. Aufruf vom Hauptordner aus mit --json oder --voll."""
import sys, json, time, hashlib, pathlib
sys.path.insert(0, str(pathlib.Path(__file__).resolve().parents[3] / 'verfahren/spiel'))
import eigenschaften_probe as P
from zufall import Zufall

N = 2000


def lauf(voll=False):
    r = Zufall(1)
    D = P.D
    gruppen, erste = {}, []

    def gruppe(name, region, talent, big_wall):
        zeilen = []
        for _ in range(N):
            t, hat = P.kletterer(r, region, talent, big_wall)
            zeilen.append(t + '|' + ','.join(hat))
        gruppen[name] = hashlib.sha256('\n'.join(zeilen).encode()).hexdigest()
        if voll:
            erste.extend(zeilen[:2])

    for t in D['talent_wirkt']:
        gruppe('talent ' + t, 'Westeuropa', t, False)
    for g in D['talent_je_region']:
        gruppe('region ' + g, g, None, False)
    gruppe('profil big wall', 'Westeuropa', 'Höhe', True)
    erg = {'gruppen': gruppen, 'danach': r.random()}
    if voll:
        erg['erste'] = erste
    return erg


if __name__ == '__main__':
    voll = '--voll' in sys.argv
    t = time.perf_counter()
    erg = lauf(voll)
    print(json.dumps({'probe': 'eigenschaften', 'ergebnis': erg, 'zeit_s': round(time.perf_counter() - t, 4)}, ensure_ascii=False))

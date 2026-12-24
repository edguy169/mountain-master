"""Probe zu S1.1: Gelände von Yosemite und Eiger, gelesen mit verfahren/spiel/karte.py (berg_aus_massiv). Gegenstück ist GelaendeProbe.cs.
Verglichen werden alle Felder und alle Schritte zwischen Nachbarn, als Prüfsumme. Aufruf: python3 gelaende_probe.py --json"""
import sys, os, json, time, hashlib, gzip, struct
import numpy as np
WURZEL = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..')
sys.path.insert(0, os.path.join(WURZEL, 'verfahren', 'spiel'))
import karte
sys.path.insert(0, os.path.join(WURZEL, 'verfahren'))
import packung                                          # gepackte Karten seit Schritt 4c

def summe(a): return hashlib.sha256(np.ascontiguousarray(a).tobytes()).hexdigest()

def stufe_im_spiel(ordner):
    """Die Stufe der Höhen, die das Spiel nimmt (S4.5c): die gröbste mit höchstens 20 m je Punkt, im Klettergarten die feinste"""
    M = json.load(open(os.path.join(ordner, 'massiv.json'), encoding='utf8')); R = [s['res'] for s in M['pyramide']['stufen']]
    return len(R) - 1 if M.get('art') == 'Klettergarten' else next((i for i, r in enumerate(R) if r <= 20), len(R) - 1)

def hoehen(ordner, stufe):
    """Höhengitter wie in wissen_lernen.Sicht, nur ohne den leeren Rand"""
    M = json.load(open(os.path.join(ordner, 'massiv.json'), encoding='utf8')); K = [f[:-4].split('_') for f in os.listdir(os.path.join(ordner, 'gelaende')) if f.startswith('%d_' % stufe) and f.endswith('.mmk')]
    K = [(int(x), int(y)) for _, x, y in K]; H = np.zeros((max(y for _, y in K) * 512 + 513, max(x for x, _ in K) * 512 + 513), '<f4')
    kacheln = packung.Kacheln(ordner, M)
    for X, Y in K:
        q, z0, dz, _ = kacheln.roh(stufe, X, Y); H[Y * 512:Y * 512 + 513, X * 512:X * 512 + 513] = z0 + q.astype('u4') * dz
    return H

def netze(ordner):
    M = json.load(open(os.path.join(ordner, 'massiv.json'), encoding='utf8')); h = hashlib.sha256(); zahl = 0
    for d in [M['wandnetze_datei']] if 'wandnetze_datei' in M else M['wandnetze_dateien']:
        b = packung.mmw_roh(open(os.path.join(ordner, d), 'rb').read()); L = struct.unpack('<I', b[4:8])[0]
        for w in json.loads(b[8:8 + L]):
            p = w['nu'] * w['nv']; a = 8 + L + w['von']; da = np.frombuffer(b, 'u1', p, a + 8 * p); f = np.frombuffer(b, '<u4', p, a + 9 * p)
            h.update(np.where(da != 0, f, 4294967295).astype('<u4').tobytes()); zahl += 1
    return [zahl, h.hexdigest()]

def lauf():
    R = {}
    for name in ('massiv_09_yosemite', 'massiv_06_eiger_moench_jungfrau'):
        o = os.path.join(WURZEL, 'massive', name); b, sp = karte.berg_aus_massiv(o); i = np.lexsort((b.nach, b.von))
        rt = json.load(open(os.path.join(o, 'routen.json'), encoding='utf8')); nach = {r['id']: r for r in rt}
        for r in rt:
            if r.get('folgt'): r['felder'] = nach[r['folgt']]['felder']      # Verweis auf eine Route (P336)
        echt = [r for r in rt if len(r['felder']) > 1]
        R[name] = dict(felder=int(b.n), schritte=len(b.von), von=summe(b.von[i].astype('<i4')), nach=summe(b.nach[i].astype('<i4')), stunden=summe(b.stunden[i].astype('<f8')), laenge=summe(b.laenge[i].astype('<f4')),
                       schwer=summe(b.schwer.astype('u1')), gefahr=summe(b.gefahr.astype('<f4')), hoehe=summe(b.hoehe.astype('<f4')), platz=summe(b.platz.astype('u1')),
                       routen=[[r['id'], len(r['felder']), int(b.schwer[r['felder']].max())] for r in echt], gitter=summe(hoehen(o, stufe_im_spiel(o))), netze=netze(o))
    return R

if __name__ == '__main__':
    t = time.time(); r = lauf(); print(json.dumps({'ergebnis': r, 'zeit_s': round(time.time() - t, 3)}, ensure_ascii=False))

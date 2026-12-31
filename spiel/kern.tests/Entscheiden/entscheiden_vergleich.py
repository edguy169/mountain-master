"""Probe zu S4.1: Entscheiden am Berg wie in verfahren/spiel/entscheiden.py, mit denselben gewürfelten Leuten und Lagen. Gegenstück ist EntscheidenProbe.cs."""
import sys, os, json, time
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..', 'verfahren', 'spiel'))
import entscheiden as E
from zufall import Zufall
EIG = ('waghalsig', 'vorsichtig', 'stur', 'ungeduldig', 'wetteifernd', 'unabhaengig', 'teamspieler', 'egoistisch', 'geborener_anfuehrer', 'konfliktscheu', 'treu', 'optimistisch', 'pessimistisch', 'selbstsicher', 'unsicher', 'starr',
       'mitfuehlend', 'gefuehlskalt', 'verantwortungsbewusst', 'verantwortungslos', 'ehrgeizig', 'ohne_ehrgeiz', 'stolz', 'bescheiden', 'entschlossen', 'unentschlossen', 'kontrollierend', 'gelassen', 'gesellig', 'misstrauisch', 'aufopfernd', 'abenteuerlustig')
K = ('fels', 'eis', 'ausdauer', 'kraft', 'hoehe', 'ueberleben', 'orientierung', 'risiko', 'nerven', 'fuehrung')
ARTEN = ('weiter', 'umweg', 'haken', 'warten', 'umkehren', 'allein')
WETTER = ('gut', 'wind', 'schnee', 'wind_schnee', 'sturm', 'nebel', 'gewitter')
ZIEL = ('training', 'normal', 'gross', 'traum')
NAH = ('fremder', 'bekannter', 'team', 'freund', 'eng')
LAGE = ('stelle', 'gefahr', 'wetter', 'koerper', 'ausruestung', 'verirrt', 'not', 'planen', 'rueckzug')
HALTUNG = {'dafür': 'Dafuer', 'geht mit': 'GehtMit', 'murrt': 'Murrt', 'widerspricht': 'Widerspricht', 'weigert sich': 'WeigertSich', 'kehrt mit um': 'KehrtMitUm', 'geht allein weiter': 'GehtAlleinWeiter'}
def z(x): return '%.6f' % x

def person(r, n):
    e = [x for x in EIG if r.random() < .12]
    k = {x: r.randint(1, 10) for x in K}
    p = E.Person(str(n), e, energie=r.randint(0, 100), verfassung=r.randint(0, 100), verletzt=r.choice((0, 0, 0, 0, 1, 1, 2, 3, 4)), kalt=r.choice((0, 0, 0, 1, 2, 3)), hoehenkrank=r.choice((0, 0, 0, 1, 2, 3)), **k)
    p.v_ = [r.randint(0, 100) for _ in range(6)]
    p.vertrauen = {str(i): v for i, v in enumerate(p.v_)}
    return p

def sicht(r):
    """Was allen gemeinsam ist: Art und Dauer. Chance, Summe und Reserve schätzt jeder für sich."""
    n = r.randint(2, 6); l = []
    for i in range(n):
        a = ARTEN[i] if r.random() < .7 else r.choice(ARTEN)
        l.append((a, r.randint(1, 20) / 2., r.choice(WETTER), r.random() < .2, r.random() < .1, r.random() < .1))
    if all(a[0] != 'umkehren' for a in l): l.append(('umkehren', 3., 'gut', False, False, False))
    return l
def moegl(r, s):
    return [E.Moeglichkeit(a, h, chance=r.choice((0., .0004, .0006, .002, .004, .012, .03, .06)), summe=None if r.random() < .4 else r.randint(-8, 6) / 2., fehlversuche=r.choice((0, 0, 0, 1, 2, 3)), wetter=w,
                           rueckweg=r.randint(16, 48) / 20., nacht=nacht, vorrat_knapp=v, weg_weit=g, zum_ziel=a != 'umkehren', allein=a == 'allein', stilbruch=a == 'haken' and nacht) for a, h, w, nacht, v, g in s]

def lauf():
    r = Zufall('entscheiden'); L = []
    for t in range(1500):
        n = r.randint(1, 5); g = [person(r, i) for i in range(n)]; s = sicht(r); ms = {p.name: moegl(r, s) for p in g}
        gz = {p.name: E.grenze(p, r.choice(ZIEL), r.random() < .3, r.random() < .3, r.random() < .3, r.random() < .3, r.choice((1., .85)), r.random() < .3) for p in g}
        f = g[0] if r.random() < .6 else None; art = r.choice(('freunde', 'expedition')); lage = r.choice(LAGE); rolle = r.choice(g) if r.random() < .3 else None
        ab = r.random() < .2; feld = r.choice(('fels', 'eis')); auf = r.random() < .5; wi = {p.name: r.random() for p in g}
        try: e = E.gruppe_entscheidet(g, ms, gz, lage, f, art, rolle, wi, auf, feld, ab)
        except IndexError: L.append('nichts'); continue                                   # die Vorlage kennt den Fall nicht, dass gar nichts erlaubt ist
        x = ['|'.join(z(gz[p.name]) for p in g), '|'.join(z(E.gefahr(p, m, g)) for p in g for m in ms[p.name]), str(e['plan']), '|'.join(str(e['wunsch'][p.name][0]) for p in g), '|'.join(HALTUNG[e['haltung'][p.name]] for p in g),
             '|'.join(z(E.stimme(p, g, lage, f, art, rolle, wi[p.name], feld)) for p in g)]
        q = g[0]; ziel = r.choice(ZIEL); nah = r.choice(NAH); au = r.choice(('gut', 'gering')); form = [(str(i), m) for i, m in enumerate(ms[q.name])]
        x.append(E.helfen(q, nah, ziel, form, au, g)); x.append(z(E.grenze_rettung(q, nah, ziel, au))); x.append(E.helfen(q, nah, ziel, [], 'keine', g, form[0][1]))
        if n > 1:
            a = [r.randint(0, 100) for _ in range(4)]; tempo = r.choice((.6, 1., 1.6)); ok, _ = E.zusammenschliessen(g[0], g[1], *a, tempo_ab=tempo, schwaechste_summe=r.choice((-3, 0)), rivalen=r.random() < .2, naehe_ab=nah, naehe_ba=nah, ziel=ziel)
            x.append(str(ok))
            wege = [dict(summe_bester=r.randint(-1, 3), allein_gefahr=r.randint(0, 80), grenze=55, sicherer_platz=r.random() < .2) for _ in range(2)]; sachen = r.random() < .8
            w = E.weigerung_aufloesen(g, e, wege[0], wege[1], sachen, ab, ms)
            x.append({'alle': 'AlleZusammen', 'teilen': 'Teilen', 'alle kehren um': 'AlleKehrenUm', 'zusammen das Ungefährlichste': 'ZusammenDasUngefaehrlichste %s' % w[1]}[w[0]])
        L.append(' '.join(x))
    SUCHEN = WETTER + ('nebel',)                       # Wind und Nebel zusammen kennt die Vorlage nicht, beim Suchen zählt davon nur der Nebel (P176)
    F = [z(E.findet_weg(o, b, h, w, n)) for o in (1, 5, 9) for b in (0, 5) for h in (1, 4) for w in SUCHEN for n in (False, True)] + [z(E.findet_vermissten(o, 5, k, h, w)) for o in (1, 5, 9) for k in (0, .4, 1) for h in (1, 6) for w in SUCHEN]
    return {'lagen': L, 'suchen': F}

if __name__ == '__main__':
    t = time.time(); r = lauf(); print(json.dumps({'ergebnis': r, 'zeit_s': round(time.time() - t, 3)}, ensure_ascii=False))

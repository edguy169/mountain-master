"""Probe zu S4.2: Leiten und Krisen wie in verfahren/spiel/leiten.py und krise.py, mit denselben gewürfelten Leuten und Lagen. Gegenstück ist LeitenProbe.cs."""
import sys, os, json, math, time
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..', 'verfahren', 'spiel'))
import entscheiden as E, krise as KR, leiten as L
from zufall import Zufall
EIG = ('waghalsig', 'vorsichtig', 'stur', 'ungeduldig', 'geduldig', 'wetteifernd', 'unabhaengig', 'teamspieler', 'egoistisch', 'geborener_anfuehrer', 'konfliktscheu', 'treu', 'starr', 'mitfuehlend', 'gefuehlskalt', 'abgebrueht', 'verantwortungsbewusst', 'verantwortungslos',
       'ehrgeizig', 'ohne_ehrgeiz', 'stolz', 'bescheiden', 'kontrollierend', 'gelassen', 'gesellig', 'verschlossen', 'misstrauisch', 'aengstlich', 'diszipliniert', 'undiszipliniert')
K = ('fels', 'eis', 'ausdauer', 'kraft', 'hoehe', 'ueberleben', 'orientierung', 'risiko', 'nerven', 'fuehrung')
ZIEL = ('training', 'normal', 'gross', 'traum'); NAH = ('fremder', 'bekannter', 'team', 'freund', 'eng'); WETTER = ('gut', 'wind', 'schnee', 'sturm')
def z(x): return '-' if x is None else '%.6f' % (x + 0.)
def b(x): return '1' if x else '0'
def nr(p): return '-' if p is None else p.name

def person(r, n):
    e = [x for x in EIG if r.random() < .12]; k = {x: r.randint(1, 10) for x in K}
    p = E.Person(str(n), e, energie=r.randint(0, 100), verfassung=r.randint(0, 100), verletzt=r.choice((0, 0, 0, 0, 1, 2, 3)), kalt=0, hoehenkrank=0, **k); p.vertrauen = {str(i): r.randint(0, 100) for i in range(6)}; return p
def moegl(r, allein=False):
    return E.Moeglichkeit('weiter', r.randint(2, 20) / 2., chance=r.choice((0., .0006, .004, .012)), summe=r.randint(-4, 6) / 2., wetter=r.choice(WETTER), rueckweg=r.randint(18, 40) / 20., allein=allein)

def lauf():
    r = Zufall('leiten'); A = []
    for t in range(1200):
        n = r.randint(2, 6); g = [person(r, i) for i in range(n)]; f, p = g[0], g[1]; x = []; kr = r.randint(0, 100); ziel = r.choice(ZIEL); nah = r.choice(NAH)
        x.append({'nichts': '0', 'nicht höher': '1', 'runter': '2', 'sofort runter': '3'}[L.kranker(f, kr, r.randint(0, 100) if r.random() < .5 else None, r.random() < .1, p if r.random() < .5 else None)])
        x.append(b(L.verschweigt(p, kr, ziel, f, r.random() < .8))); w = L.faellt_auf(kr, p if r.random() < .5 else None, g[-1] if r.random() < .5 else None, nah, r); x.append({None: '0', 'jeder sieht es': '1', 'Arzt': '2', 'Zeltnachbar': '3'}[w])
        sym = {(g[i].name, g[j].name): r.randint(0, 100) for i in range(n) for j in range(i + 1, n)}; zu = {q.name: r.randint(0, 20) for q in g if r.random() < .5}
        x.append(','.join('%s%s' % ({'Streit klären': 0, 'Mut machen': 1, 'reden': 2}[a], w if isinstance(w, str) else '+'.join(w)) for a, w in L.mit_wem_reden(f, g[1:], {q.name: q.verfassung for q in g}, sym, zu, 20, r)))
        x.append(nr(L.gruppenfuehrer(g[1:], r.randint(1, 10), f, r.choice(('eis', 'fels')), [(g[1].name, g[-1].name)] if n > 2 and r.random() < .3 else [])))
        x.append(z(L.aufbruch(f, r.randint(2, 30) / 2., r.randint(1, 10) / 2. if r.random() < .5 else None))); x.append(b(L.depot(p, r.randint(1, 12), r.randint(1, 8), r.randint(1, 12), r.random() < .1))); x.append(b(L.seile_pruefen(r.randint(0, 10), r.random() < .1, r.random() < .1, r.randint(0, 50), r.random() < .1)))
        m = moegl(r); an = [moegl(r) for _ in range(r.randint(0, 2))]; w, mm = L.weigerung(g[1:], f, m, an, r.random() < .5); x.append({'gehen': 'Gehen', 'gehen den anderen Weg': 'AndererWeg', 'gehen für doppelten Lohn': 'DoppelterLohn', 'bleiben unten': 'BleibenUnten'}[w] + (str([i for i, q in enumerate(an) if q is mm][0]) if w == 'gehen den anderen Weg' else ''))
        s, a, li = L.abgeben(f, r.randint(0, 14), g[1:]); x.append('%d/%s/%d' % (s, '+'.join(a), li)); x.append(str(L.sauerstoff(f, [(r.randint(0, 30), r.randint(0, 3)) for _ in range(3)])))
        vh = [r.choice(('gut', 'gut', 'schlecht', 'sturm')) for _ in range(r.randint(1, 9))]; x.append({'los': 'Los', 'warten': 'Warten', 'zu spät': 'ZuSpaet'}[L.gipfelstart(f, vh, r.randint(1, 6), r.randint(2, 20), r.randint(4, 10))])
        ge = r.random() < .1; w = L.wie_lange_warten(r.randint(4000, 8800), r.randint(0, 10), r.randint(0, 3), ge); x.append('-' if ge else z(w)); x.append(z(L.umkehrzeit(f, r.randint(34, 42) / 2., r.randint(1, 12) / 2.)))
        st = KR.Stand(r.randint(2, 40), r.randint(1, 10), r.randint(0, 20), r.randint(0, 30), r.randint(0, 3000)); leu = [(q, r.randint(40, 100)) for q in g]; x.append('+'.join(q.name for q in L.zweiter_versuch(f, st, r.randint(2, 12), r.randint(0, 10), leu, r.random() < .3)))
        x.append(b(L.freie_hand(f, p))); f_naehe = r.random() < .3; p.naehe = {f.name: 'freund'} if f_naehe else {}; x.append(b(L.haelt_absprache(p, f if r.random() < .7 else None, ziel, r.randint(0, 8) / 2., r.random() < .2)))
        x.append(b(L.alleingang(p, ziel, moegl(r, True), f, r.randint(0, 40), r.random() < .5, r.choice((None, 'freund', 'rivale', 'eng'))))); x.append(b(L.darf_mitbenutzen(f, p, r.randint(0, 100), [q for q in ('hilft_seile_legen', 'material', 'geld', 'wissen') if r.random() < .3], r.random() < .2, r.random() < .1)))
        x.append('+'.join(L.wer_zuerst([(str(i), r.randint(1, 5), r.randint(0, 3)) for i in range(4)]))); x.append('+'.join(str(ZIEL.index(q)) for q in L.erste_verloren(None, r.choice(ZIEL), r.choice(ZIEL), 'route' if r.random() < .5 else 'gipfel', r.random() < .5)))
        x.append(b(L.zweites_ziel(f, st, r.randint(1, 30), r.randint(0, 3000), r.random() < .8, [(q, r.randint(40, 100), r.random() < .8) for q in g]))); x.append({'macht mit': '0', 'nicht mit ihm hoch': '1', 'bleibt unten': '2', 'geht heim': '3'}[L.macht_noch_mit(p, f)])
        ok, gr = L.kann_heim(p, r.randint(1, 6), r.random() < .3, r.randint(0, 10), r.randint(0, 2000), r.randint(0, 2000), r.randint(0, 40)); x.append({'': '0', 'krank nicht allein': '1', 'zu weit allein': '2', 'zu wenig Essen': '3', 'kein Geld für die Reise': '4'}[gr])
        ho, bl = L.abbauen(f, [(i, r.randint(5, 80), 0, r.randint(5, 60), r.randint(1, 4)) for i in range(3)], r.randint(1, 10), g); x.append(' '.join('%d:%d' % (q, kg) for q, kg in ho) + '/' + ' '.join('%d:%d' % (q, kg) for q, kg in bl))
        x.append('%d/%d/%d' % L.rueckmarsch(r.randint(3, 22), r.randint(0, 900), r.randint(0, 2), r.randint(0, 1), r.randint(0, 12), r.random() < .5))
        pl = [moegl(r) for _ in range(3)] + [E.Moeglichkeit('zurück', 4., zum_ziel=False)]; gz = {q.name: E.grenze(q, r.choice(ZIEL)) for q in g}; plan, kommt, ab = L.plan_einigen(g, {q.name: pl for q in g}, f, gz); x.append('%d/%s/%s' % (plan, '+'.join(kommt), '+'.join(ab)))
        # Krisen
        wege = [KR.Ausweg(str(i), r.randint(2, 30), r.randint(10, 80), r.randint(1, 8), r.randint(0, 15), r.randint(0, 20), r.randint(0, 2000), r.choice((0, 0, 10)), r.random() < .3) for i in range(4)]; route = r.choice(ZIEL) if r.random() < .6 else None
        w, nein = KR.leiter_waehlt(f, st, wege, ziel, r.randint(-20, 20) / 10., r.random() < .5, route); x.append((w.name if w else '-') + '/' + '+'.join(q + {'zu starr': 'ZuStarr', 'Zeit': 'Zeit', 'Leute': 'Leute', 'Sauerstoff': 'Sauerstoff', 'Geld': 'Geld', 'zu gefährlich': 'ZuGefaehrlich'}[v] for q, v in nein))
        w, tr = KR.geld_knapp(f, r.randint(0, 5000), r.randint(0, 8000), ziel, r.randint(0, 20), r.randint(1, 20), r.randint(1, 40)); x.append('%s%d' % ({'zahlt selbst': 0, 'schickt Hochträger heim': 1, 'Schluss': 2}[w], tr)); h = r.randint(4000, 8800); sc = r.choice(('zelt', 'biwak', 'nichts')); vl = r.randint(0, 4); oe = r.random() < .2; es = r.randint(0, 5)
        x.append(z(KR.haelt_durch(h, sc, es, vl, oe))); au = KR.aussicht(h, sc, r.randint(0, 6), r.randint(1, 4), es, r.randint(0, 4) if r.random() < .5 else None, vl, oe); x.append(au); nahe = {q.name: r.choice(NAH) for q in g}; x.append('+'.join(q.name for q in KR.suchtrupp(g, nahe, ziel, r.randint(5, 90), au)))
        w, he, gr = KR.von_aussen(r.choice(('geht', 'liegt')), r.choice(('flach', 'schnee', 'steil')), h, r.randint(0, 8), r.randint(1, 5), r.randint(1, 6), r.random() < .3); x.append('%s%d' % ({'schaffen es selbst': 0, 'über 8.000 m bekommt ihn keiner herunter': 1, 'zu wenig Leute': 2, 'dauert zu lange': 3}[gr], he))
        w, a = KR.nach_tod(p, ziel, nah, r.choice(('route', 'fehler', 'krankheit')), r.randint(1, 6), r.randint(10, 50), [f], f, r.random() < .5, r.random() < .3, r.random() < .3, r.randint(1, 2)); x.append({'macht weiter': '0', 'bleibt unten': '1', 'geht heim': '2'}[w] + z(a))
        A.append(' '.join(x))
    return {'lagen': A}

if __name__ == '__main__':
    t = time.time(); r = lauf(); print(json.dumps({'ergebnis': r, 'zeit_s': round(time.time() - t, 3)}, ensure_ascii=False))

"""Probe zu S1.5: Schnee je Klasse, weich und hart, Spuren, nach den Regeln im Konzept (P58, P101) unabhängig gerechnet. Gegenstück ist SchneeProbe.cs."""
import sys, os, json, time, math
from datetime import date, timedelta
WURZEL = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..')
sys.path.insert(0, os.path.join(WURZEL, 'verfahren', 'spiel'))
import wetter as W

START = date(1963, 1, 1); D = json.load(open(os.path.join(WURZEL, 'daten', 'schnee.json'), encoding='utf8')); STUFEN = list(W.W['windstufen_kmh'])
# Zone, Hauptwind, Südhalbkugel, Höhenstufe, Saat, Tag
FAELLE = [('BERNESE_ALPS', 283, 0, 10, 1, (1963, 1, 1)), ('BERNESE_ALPS', 283, 0, 10, 1, (1963, 1, 20)), ('BERNESE_ALPS', 283, 0, 12, 3, (1964, 5, 12)), ('BERNESE_ALPS', 283, 0, 7, 3, (1964, 8, 3)),
          ('KHUMBU_MAHALANGUR_HIMAL', 280, 0, 26, 2, (1965, 5, 8)), ('CHALTEN_MASSIF', 270, 1, 7, 4, (1964, 1, 15)), ('CHALTEN_MASSIF', 270, 1, 4, 4, (1964, 11, 2)), ('YOSEMITE_VALLEY', 250, 0, 8, 5, (1964, 3, 6))]

def lauf():
    R = []; P = {}
    for zone, wind, sued, st, saat, tag in FAELLE:
        lage = W.Z[zone]['grosswetterlage']; ph = P.setdefault((lage, saat), W.phasen(lage, saat, START, 1100)); T = (date(*tag) - START).days; merk = {}
        def wetter(d, s):
            while d < 0: d += 365
            if (d, s) not in merk:
                x = W.schritt(zone, (st + .5) * D['klassen']['hoehenstufe_m'], START + timedelta(days=d), s, next(p for p in ph if p[1] > d + s / 3), W.Zufall(f'{saat}|{zone}|{d}|{s}'), W.schneefall(saat, zone, d, s))
                merk[d, s] = (x['grad'], STUFEN.index(x['stufe']), x['regen_mm'], x['schnee_cm'], x['nebel'] or x['bewoelkt'])
            return merk[d, s]
        breite = W.Z[zone]['breite']; hell = {}
        def sonnig(d):                                       # LAWINEN L3
            grad, _, regen, neu, grau = wetter(d, 1)
            if grad <= D['setzen']['sonne_ab_grad'] or regen or neu or grau: return False
            while d < 0: d += 365
            t = START + timedelta(days=d)
            if t not in hell: hell[t] = W.hell(breite, t) is not None
            return hell[t]
        sonnenhang = [(D['weich']['ab_uhr'][(12 - i) % 8 if sued and i < 8 else i]) < 16 for i in range(9)]
        cos = [math.cos(math.radians(45 * i - wind - 180)) for i in range(8)] + [0]; wi = D['wind']
        faktor = [1 + ((wi['zur_abgewandten_seite_mal'] - 1) if c > 0 else (1 - wi['zur_windseite_mal'])) * c for c in cos]
        geht = [wi['wandert_je_windtag'] * (1 - c) / 2 for c in cos[:8]] + [0]; lee = [max(0, c) for c in cos]; steil = D['liegen_bleibt_in_steilen_feldern']
        liegt, rutscht, zaehlt = [0.] * 9, [0.] * 9, [0.] * 9; erg = {'schnee': []}
        for d in range(T // D['rueckblick']['block_tage'] * D['rueckblick']['block_tage'] - D['rueckblick']['vorlauf_tage'], T + 3):
            sonne = sonnig(d); hd = [D['setzen']['sonne_halbwert_tage'] if sonne and i else D['setzen']['halbwert_tage'] for i in sonnenhang]
            wetter_heute = [wetter(d, s) for s in range(3)]; getaut = 0; windtag = False
            for s, (grad, wst, regen, neu, _) in enumerate(wetter_heute):
                hk = [D['setzen']['kaelte_halbwert_tage']] * 9 if grad < D['setzen']['kaelte_unter_grad'] else hd; bei_wind = wst >= wi['ab_windstufe']
                liegt, rutscht, zaehlt = [x * 2 ** (-1 / 3 / h) for x, h in zip(liegt, hd)], [x * 2 ** (-1 / 3 / h) for x, h in zip(rutscht, hd)], [x * 2 ** (-1 / 3 / h) for x, h in zip(zaehlt, hk)]
                if bei_wind and not windtag:
                    a, b = sum(x * g for x, g in zip(liegt, geht)), sum(x * g for x, g in zip(zaehlt, geht)); windtag = True
                    liegt = [x * (1 - g) + a * l / sum(lee) for x, g, l in zip(liegt, geht, lee)]; rutscht = [x * (1 - g) + a * l / sum(lee) * steil for x, g, l in zip(rutscht, geht, lee)]
                    zaehlt = [x * (1 - g) + b * l / sum(lee) for x, g, l in zip(zaehlt, geht, lee)]
                ziel = D['tauen_cm_am_tag']['regen'] if regen else D['tauen_cm_am_tag']['ueber_null'] if s == 1 and grad > 0 else 0; ab = max(0, ziel - getaut); getaut += ab
                f = faktor if bei_wind else [1] * 9
                liegt, rutscht, zaehlt = ([max(0, x - ab) + neu * k * m for x, k in zip(v, f)] for v, m in ((liegt, 1), (rutscht, steil), (zaehlt, 1)))
            if d >= T: erg['schnee'].append([[round(x * 1e6) for x in v] for v in (liegt, rutscht, zaehlt)])
        # weich und hart, jede halbe Stunde an drei Tagen, vorwärts gerechnet
        uhr = D['weich']['ab_uhr']; uhr = [uhr[(12 - i) % 8] for i in range(8)] + uhr[8:] if sued else uhr; weich = []
        for r in range(9):
            w = False; frost = 0; t = ''
            for hh in range((T - 4) * 48, (T + 3) * 48):                                      # hh: halbe Stunden, Stand am Ende der halben Stunde
                d, s = hh // 48, hh % 48 // 16; grad = wetter(d, s)[0]; ende = (hh % 48 + 1) / 2
                frost = frost + .5 if grad < 0 else 0
                if frost >= D['weich']['hart_nach_stunden_frost']: w = False
                if grad > 0 and s == 1 and ende >= uhr[r]: w = True
                if d >= T: t += 'w' if w else 'h'
            weich.append(t)
        erg['weich'] = weich
        # Spuren, getreten am ersten Tag um 10 Uhr, Stand jeden Tag um 10 Uhr, bis sie weg sind
        sp = D['spur']; erg['spur'] = []
        for r in (0, 2, 4, 6, 8):
            for st_ in (1, steil):
                n = 0; l = []
                for t in range(1, sp['weg_nach_tagen'] + 1):
                    for d, s, q in ((T + t - 1, 1, .75), (T + t - 1, 2, 1), (T + t, 0, 1), (T + t, 1, .25)):
                        _, wst, _, neu, _ = wetter(d, s); n += q * max(neu * (faktor[r] if wst >= wi['ab_windstufe'] else 1) * st_, sp['wind_cm_am_tag'][wst] / 3)
                    if n >= sp['weg_ab_cm'] or t == sp['weg_nach_tagen']: break
                    l.append(round(n * 1e6))
                erg['spur'].append([len(l), l[-1] if l else 0])
        R.append(erg)
    return R

if __name__ == '__main__':
    t = time.time(); r = lauf(); print(json.dumps({'ergebnis': {'faelle': r}, 'zeit_s': round(time.time() - t, 3)}, ensure_ascii=False))

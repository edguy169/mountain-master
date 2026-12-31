"""RED5-A. Zählt die gezeigten Sätze aus den Massenläufen und sucht Widersprüche zur Lage (Art 29).
Aufruf: python3 saetze.py <viel*.jsonl> ...
Gibt je Suchmuster die Zahl der Treffer und bis zu fünf Beispiele mit Saat und Lage aus. Die Treffer werden danach von Hand gelesen."""
import sys, json, re, collections

def uhr(u):
    m = re.match(r'about (\d+) (am|pm)', u or '')
    return None if not m else int(m[1]) % 12 + (12 if m[2] == 'pm' else 0)

def grad(w):
    m = re.match(r'([−-]?\d+) °C', w or '')
    return None if not m else int(m[1].replace('−', '-'))

MUSTER = [
    ('allein, aber Mehrzahl', r"\b(we|We|us|You both|you both|Both of you|both of you|your minds|the two of you)\b", lambda s: s['leute'] == 1),
    ('kein Seil gepackt, Satz mit Seil', r"\b(rope|ropes|belay|abseil\w*)\b", lambda s: s['seil'] is False),
    ('nachts, Satz mit Sonne', r"\b[Tt]he sun\b|[Ss]unshine|Sun on your", lambda s: s['uhr'] is not None and (s['uhr'] >= 22 or s['uhr'] <= 2)),
    ('mittags, Satz mit Nacht', r"\b(moon|stars|[Dd]awn|[Ss]unrise|head ?lamp|in the dark)\b", lambda s: s['uhr'] is not None and 10 <= s['uhr'] <= 15),
    ('klar, Satz mit Niederschlag', r"(it is snowing|It snows|[Ss]now is falling|[Rr]ain(s|ing)?\b|patters)", lambda s: s['wetter'].endswith(', clear')),
    ('Sturm oder Schnee, Satz mit Sonne', r"Sun on your|blue sky|[Nn]ot a cloud|[Tt]he sun is|warm sun", lambda s: re.search(r', (snow|storm|blizzard|rain|thunderstorm)', s['wetter']) is not None),
    ('warm, Satz mit Frost', r"\b(frost\w*|frozen|freez\w+|numb)\b", lambda s: s['grad'] is not None and s['grad'] >= 8),
    ('kalt, Satz mit Hitze', r"\b(sweat\w*|heat|hot sun|shirt)\b", lambda s: s['grad'] is not None and s['grad'] <= -10),
    ('Wanderweg, Satz mit Wand', r"\b[Tt]he wall\b|on the face\b", lambda s: re.search(r'(Track|Path|Trail|way|weg)', s['route']) is not None),
]

def main(dateien):
    saetze = 0; verschieden = set(); treffer = collections.defaultdict(list); schirme = 0; spiele = 0
    for datei in dateien:
        ziel, seil, leute = {}, {}, {}
        for zeile in open(datei):
            r = json.loads(zeile); k = r.get('saat')
            if r['art'] == 'ziel': ziel[k] = r['ziel']; spiele += 1
            elif r['art'] == 'team': leute[k] = r['leute']
            elif r['art'] == 'pack': seil[k] = any(re.search(r'\bRope\b', n, re.I) for c in r['werte'] for n in c)
            elif r['art'] == 'berg':
                l = r['leiste']; schirme += 1
                s = dict(uhr=uhr(l.get('uhr')), wetter=l.get('wetter') or '', grad=grad(l.get('wetter')), seil=seil.get(k),
                         leute=len(r.get('leute') or []) or leute.get(k), route=ziel.get(k, {}).get('route', ''))
                text = r['text'] if isinstance(r['text'], str) else ' '.join(r['text'])
                for satz in re.split(r'(?<=[.!?”])\s+', text.strip()):
                    if not satz: continue
                    saetze += 1; verschieden.add(satz)
                    for name, muster, gilt in MUSTER:
                        if re.search(muster, satz) and gilt(s):
                            treffer[name].append((satz, f"Saat {k}, {l.get('datum')} {l.get('uhr')}, {l.get('ort')}, {l.get('wetter')}, {s['leute']} Leute, {r['titel']}"))
    print('Spiele', spiele, 'Schirme', schirme, 'Sätze', saetze, 'verschiedene', len(verschieden))
    for name, _, _ in MUSTER:
        t = treffer[name]; arten = collections.Counter(x for x, _ in t)
        print(f'\n== {name}: {len(t)} Treffer, {len(arten)} verschiedene Sätze')
        for satz, n in arten.most_common(8):
            print(f'  {n}x {satz}\n      z. B. {next(o for x, o in t if x == satz)}')

main(sys.argv[1:])

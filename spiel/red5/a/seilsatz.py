"""RED5-A. Sätze über das Seil in Spielen, in denen laut seilpack.py keins gepackt ist. Aufruf: python3 seilsatz.py viel_a seil_viel_a.json viel_c seil_viel_c.json"""
import sys, json, re, collections
t = collections.Counter(); bsp = {}; spiele = set()
for viel, seil in zip(sys.argv[1::2], sys.argv[2::2]):
    ohne = {int(k) for k, v in json.load(open(seil)).items() if v is False}
    for z in open(viel + '.jsonl'):
        d = json.loads(z)
        if d['art'] != 'berg' or d['saat'] not in ohne: continue
        text = d['text'] if isinstance(d['text'], str) else ' '.join(d['text'])
        for s in re.split(r'(?<=[.!?”])\s+', text):
            if re.search(r'\b(rope|ropes|belay|abseil\w*)\b', s):
                t[s] += 1; spiele.add((viel, d['saat'])); bsp.setdefault(s, f"{viel} Saat {d['saat']}, {d['leiste'].get('datum')} {d['leiste'].get('uhr')}, {d['leiste'].get('ort')}, {len(d.get('leute') or [])} Leute")
print(len(spiele), 'Spiele ohne Seil mit solchen Sätzen')
for s, n in t.most_common(): print(n, s, '|', bsp[s])

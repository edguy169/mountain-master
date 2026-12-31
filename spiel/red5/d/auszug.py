"""RED5-D: je Fund die Zeilen 'Wo noch' und 'Vorschlag' aus den Berichten. python3 auszug.py <Bericht> <Nr> ..."""
import re, sys
s = open(sys.argv[1], encoding='utf-8').read()
for nr in sys.argv[2:]:
    m = re.search(r'^### %s\b.*?(?=^##|\Z)' % re.escape(nr), s, re.M | re.S)
    if not m: print('??', nr); continue
    z = m[0].split('\n'); print('##', z[0][4:110])
    for i, l in enumerate(z):
        if re.search(r'Wo noch|Vorschlag|Entscheidung', l):
            t = l
            if len(l) < 25 and i + 1 < len(z): t = l + ' ' + z[i + 1]
            print('  ', t[:330])

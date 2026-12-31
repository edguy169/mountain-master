#!/usr/bin/env python3
"""Liste 4, zweiter Teil: jeder Kommentar, der sagt, was gilt oder ausgeschaltet ist. Aufruf im Wurzelordner."""
import re,glob
woerter=r"ausgeschaltet|abgeschaltet|abschaltbar|eingeschaltet|\bgilt\b|\bgelten\b|noch nicht|noch kein|derzeit|vorerst|bis dahin|vorl(ae|ä)ufig|TODO|FIXME|\bfehlt noch|nicht angeschlossen|wird nicht|passiert nicht|z(ae|ä)hlt nicht|wirkt nicht|nicht gebaut|nicht eingebaut|sp(ae|ä)ter gebaut|im Moment|zur Zeit|momentan"
n=0
for f in sorted(glob.glob('spiel/kern/**/*.cs',recursive=True)+glob.glob('spiel/oberflaeche/**/*.js',recursive=True)+glob.glob('spiel/ansicht/**/*.js',recursive=True)):
    if '/Karriere/' in f or '/bin/' in f or '/obj/' in f or 'Kindheit' in f: continue
    for i,l in enumerate(open(f,encoding='utf-8'),1):
        m=re.search(r'(^\s*(///|//|\*|/\*)|(?<![:"\'])//)(.*)',l)
        if m and re.search(woerter,m.group(3),re.I):
            n+=1; print(f"{n}\t{f}:{i}\t{m.group(3).strip()}")

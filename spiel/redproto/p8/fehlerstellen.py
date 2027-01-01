#!/usr/bin/env python3
"""Liste 5: jede Stelle, die einen Fehler auffaengt oder etwas Fehlendes ersetzt. Aufruf im Wurzelordner."""
import re,glob,sys
catch=re.compile(r'\bcatch\b|\.catch\(')
ersatz=re.compile(r'TryGetValue|TryGetProperty|TryParse|GetValueOrDefault|File\.Exists|Directory\.Exists|FirstOrDefault|\?\?')
art=sys.argv[1] if len(sys.argv)>1 else 'catch'
n=0
for f in sorted(glob.glob('spiel/kern/**/*.cs',recursive=True)+glob.glob('spiel/fenster/**/*.cs',recursive=True)+glob.glob('spiel/oberflaeche/**/*.js',recursive=True)):
    if '/Karriere/' in f or '/bin/' in f or '/obj/' in f or 'Kindheit' in f or 'three' in f: continue
    for i,l in enumerate(open(f,encoding='utf-8'),1):
        s=l.strip()
        if s.startswith('//'): continue
        if (catch if art=='catch' else ersatz).search(s): n+=1; print(f"{n}\t{f}:{i}\t{s[:260]}")

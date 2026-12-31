# Fuer jede nie gelaufene Methode: wer ruft sie im Spiel (kern, fenster) und wer nur in Tests? Aufruf im Ordner spiel: python3 -I red5/b/verweise.py abdeckung.txt
import sys,os,re,collections
def lies(d):
    for r,_,fs in os.walk(d):
        if '/obj' in r or '/bin' in r: continue
        for f in fs:
            if f.endswith('.cs'):
                p=os.path.join(r,f)
                yield p,[l for l in open(p,encoding='utf-8-sig').read().split('\n') if not l.lstrip().startswith('//')]
kern=dict(lies('kern')); tests=dict(lies('kern.tests')); fenster=dict(lies('fenster'))
def ruft(menge,name,datei,zeile):
    pat=re.compile(r'(?<![\w])'+re.escape(name)+r'\b\s*(<[^()]*>)?\s*(\(|\)|,|;)')
    defn=re.compile(r'\b(public|private|internal|protected|static|override|virtual)\b[^=;(]*?\b'+re.escape(name)+r'\s*(<[^()]*>)?\s*\(')
    out=[]
    for p,L in menge.items():
        for i,l in enumerate(L):
            l=l.split(' //')[0]; l=re.sub(r'<see\w* [^>]*>','',l)
            for m in pat.finditer(l):
                d=defn.search(l)
                if d and d.end()>=m.start() and d.start()<=m.start(): continue
                out.append(p); break
    return out
in_bereich=False
for z in open(sys.argv[1]):
    if z.startswith('## Nie gerufene'): in_bereich=True; continue
    if not in_bereich: continue
    t=z.split()
    if len(t)<4: continue
    datei,zeile=t[0].split(':'); name=t[3].split('.')[-1]
    if not re.match(r'^[A-Za-z_]\w*$',name) or name in ('ctor','cctor','Speichern','Laden','Von','Tag','Weg','Neu') or '..' in t[3]: continue
    k=ruft(kern,name,datei,zeile)+ruft(fenster,name,datei,zeile); te=ruft(tests,name,datei,zeile)
    if not k: print(f'{datei}:{zeile}\t{t[3]}\tim Spiel 0 Aufrufer\tTests {len(te)}')

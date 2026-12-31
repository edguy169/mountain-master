#!/usr/bin/env python3
"""Hält die vier Läufe (en/de x meter/fuss) Zeile für Zeile gegeneinander.
Aufruf: vergleich.py <Ordner der Läufe> <Saat> [<Saat> ...]"""
import sys,re,collections
ORD=sys.argv[1]
def lies(s,e,n):
    d={}
    for l in open(f'{ORD}/{s}_{e}_{n}.tsv',encoding='utf-8'):
        t,p,a,pf,v=l.rstrip('\n').split('\t',4)
        k=(t,p,a,pf); i=0
        while k+(i,) in d: i+=1
        d[k+(i,)]=v
    return d
def wert(x,sp):
    x=x.replace('\u2212','-')
    x=x.replace(',','') if sp=='en' else x.replace('.','').replace(',','.')
    return float(x)
ZAHL=r'[\u2212-]?\d[\d.,]*(?<![.,])'
EINH={'en':[('m',r'm(?![a-zA-Z])'),('ft',r'ft\b'),('km',r'km\b'),('mi',r'(?:mi|miles?)\b'),('C','°C'),('F','°F'),('kg',r'kg\b')],
      'de':[('m',r'(?:m(?![a-zA-ZäöüÄÖÜ])|Meter\w*)'),('ft',r'Fuß\b'),('km',r'(?:km\b|Kilometer\w*)'),('mi',r'Meile\w*'),('C','°C'),('F','°F'),('kg',r'(?:kg\b|Kilo\w*)')]}
def messungen(v,sp):
    if len(v)>1500: return []   # Kartendaten (Farbtöne der Wand), keine Anzeige
    out=[]
    for name,muster in EINH[sp]:
        for m in re.finditer(r'('+ZAHL+r')[ \u00a0-]?'+muster,v):
            out.append((m.start(),name,wert(m.group(1),sp),m.group(1)))
    return sorted(out)
PAAR={'m':('ft',lambda x:x/0.3048,0.5/0.3048+0.51),'km':('mi',lambda x:x/1.609344,0.82),'C':('F',lambda x:x*1.8+32,0.9+0.51),'kg':('kg',lambda x:x,0.01)}
funde=collections.defaultdict(list); zahl=collections.Counter()
def merke(art,k,*w): funde[(art,re.sub(r'\[\d+\]','[]',k[3]),k[1])].append((k,)+w)
for n in sys.argv[2:]:
    L={(s,e):lies(s,e,n) for s in('en','de') for e in('meter','fuss')}
    for s in('en','de'):
        a,b=L[(s,'meter')],L[(s,'fuss')]
        for k,v in a.items():
            if k not in b: zahl['ohne Gegenstück '+s]+=1; continue
            u=b[k]; ma=messungen(v,s); mb=messungen(u,s)
            if not ma and not mb:
                if v!=u and len(v)<=1500: merke('anders ohne Einheit',k,v,u)
                continue
            zahl['Texte mit Einheit '+s]+=1; zahl['Maße '+s]+=len(ma)
            if len(ma)!=len(mb): merke('Zahl der Maße verschieden',k,v,u); continue
            for (_,e1,x,_),(_,e2,y,_) in zip(ma,mb):
                if e1 not in PAAR: merke('im Metermodus schon '+e1,k,v,u); continue
                ziel,f,tol=PAAR[e1]
                if e2!=ziel: merke(f'nicht umgerechnet ({e1})',k,v,u)
                elif e1!='kg' and '.massstab.' not in k[3] and abs(f(x)-y)>tol+ (0.05 if e1=='km' else 0): merke(f'falsch umgerechnet ({e1})',k,v,u)
                else: zahl['richtig umgerechnet '+e1]+=1
    # Sprache: dieselben Zahlen
    for e in('meter','fuss'):
        a,b=L[('en',e)],L[('de',e)]
        for k,v in a.items():
            if k not in b: zahl['ohne Gegenstück Sprache']+=1; continue
            u=b[k]
            def nur(t,sp):
                t=re.sub(r'(\d+) ?(am|pm)\b',lambda m:str(int(m.group(1))%12+(12 if m.group(2)=='pm' else 0)),t) if sp=='en' else t
                return sorted(wert(x,sp) for x in re.findall(r'\d+(?:[.,]\d+)*',t))
            if len(v)<=1500 and re.search(r'\d',v+u):
                zahl['Sprachpaare mit Ziffer']+=1
                if nur(v,'en')!=nur(u,'de'): merke('Sprache: Zahlen verschieden',k,v,u)
print(dict(zahl))
for (art,pf,seite),l in sorted(funde.items()):
    print(f'\n## {art} | {seite} {pf} | {len(l)}x')
    seen=set()
    for x in l:
        sig=re.sub(r'\d','',x[1])
        if sig in seen: continue
        seen.add(sig); print('   ',x[0][0],x[0][4] if len(x[0])>4 else '',' || '.join(str(y)[:170] for y in x[1:]))
        if len(seen)>=2: break

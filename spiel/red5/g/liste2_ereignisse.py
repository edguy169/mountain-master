#!/usr/bin/env python3
"""Liste 2 Teil A: jedes Ereignis aus den festen Listen. Wo wird es ausgelöst, hat es Text, kam der Text in Probespielen?
Aufruf: liste2_ereignisse.py <spiel> <gezeigte_saetze.txt>"""
import sys,re,json,glob,os
spiel,saetze=sys.argv[1:3]
def flat(d,p=''):
    o={}
    for k,v in d.items():
        if isinstance(v,dict):
            if 'text' in v: o[p+k]=v['text']
            else: o.update(flat(v,p+k+'.'))
        elif isinstance(v,list):
            for i,x in enumerate(v): o[p+k+f'.{i}']=x.get('text',x) if isinstance(x,dict) else x
        else: o[p+k]=v
    return o
T={}
for f in ('en.json','berg.en.json','abenteuer.en.json'): T.update(flat(json.load(open(f'{spiel}/texte/{f}'))))
D={}
for f in ('de.json','berg.de.json'): D.update(flat(json.load(open(f'{spiel}/texte/{f}'))))
src={}
for f in glob.glob(f'{spiel}/kern/**/*.cs',recursive=True):
    r=os.path.relpath(f,spiel+'/kern')
    if r.startswith(('Karriere','obj','bin')): continue
    src[r]=open(f,encoding='utf-8').read().split('\n')
defs={'Entscheiden/Bergereignis.cs','Abenteuer/Abenteuerereignis.cs'}
ids=[]
for d in sorted(defs):
    for l in src[d]:
        m=re.search(r'new\("((?:berg|abenteuer)\.[a-z0-9_]+)"',l)
        if m: ids.append(m.group(1))
blob=open(saetze,encoding='utf-8').read()
def gezeigt(v):
    teile=[t for t in re.split(r'\{[a-z_]+\}',v)]
    lang=max(teile,key=len)
    if len(lang)<10: return None
    return lang.lower() in blob_l
blob_l=blob.lower()
for i in ids:
    stellen=[f'{r}:{n+1}' for r,L in src.items() for n,l in enumerate(L) if f'"{i}"' in l and not (r in defs and re.search(r'new\("'+re.escape(i)+'"',l))]
    var=[v for k,v in T.items() if (k==i or k.startswith(i+'.')) and isinstance(v,str)]
    g=[gezeigt(v) for v in var]
    print('\t'.join([i,str(len(var)),str(sum(1 for x in g if x)),str(sum(1 for k in D if k==i or k.startswith(i+'.'))),' '.join(stellen)]))

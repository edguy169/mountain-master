# Aufruf im Ordner liste3: python3 ordnen.py
import collections
V=[l.rstrip('\n').split('\t') for l in open('vergleiche.tsv')]
ids=[l.rstrip('\n').split('\t') for l in open('grenzen_ids.tsv')]
assert len(V)==len(ids) and all(a[0]==b[1] for a,b in zip(V,ids)), 'Listen passen nicht zusammen'
n=len(V); kl=[0]*n; gl=[0]*n; gr=[0]*n; nah=[None]*n
for f in ['v_knopf','v_exp','v_ab','v_sz']:
    for l in open(f+'.tsv'):
        p=l.rstrip('\n').split('\t'); i=int(p[0]); kl[i]+=int(p[1]); gl[i]+=int(p[2]); gr[i]+=int(p[3])
        if len(p)>4 and p[4]: nah[i]=float(p[4]) if nah[i] is None else min(nah[i],float(p[4]))
def klasse(i):
    art=V[i][2]
    if art.startswith('for '): return 'Schleife'
    if ids[i][2]!='gemessen': return 'ohne Messung'
    s=kl[i]+gl[i]+gr[i]
    if not s: return 'nie erreicht'
    wahr={'<':kl[i],'<=':kl[i]+gl[i],'>':gr[i],'>=':gr[i]+gl[i]}[art]
    if wahr==0 or wahr==s: return 'immer gleich'
    if gl[i]: return 'Grenze getroffen'
    return 'Grenze nie getroffen'
K=[klasse(i) for i in range(n)]

"""Vergleicht die vor dem Einbau gespeicherten Linien vom El Capitan (recherche/massiv_09/blindprobe_el_capitan.json) mit den danach eingebauten Routen (P319, zweiter Test).
Aufruf: python3 verfahren/blindprobe_el_capitan.py
Gefunden gilt eine Route, wenn weniger als 30 % der Felder einer Linie andere sind. Daneben steht, wie viele es sind, wenn auch ein Nachbarfeld der Route zählt.
Neue Felder vom Nachtrag zählen als das alte Feld, aus dem sie geschnitten sind, denn die Linien kennen nur die alten Nummern.
Zum Einordnen: dieselbe Rechnung mit Linien, die um ein Stück seitlich verschoben sind. Finden die verschobenen gleich viel, ist der Fund nur Zufall."""
import sys,os,json,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from scipy.spatial import cKDTree
from pruefen import Daten
D=Daten(9);F=D.F;W=os.path.join(H,'..','recherche','massiv_09');B=json.load(open(os.path.join(W,'blindprobe_el_capitan.json'),encoding='utf8'));alt=D.kopf['felder_beim_bau'];xyz=np.stack([F['x'],F['y'],F['z']],1).astype('f8')
a=np.r_[D.N['a'],D.N['b']].astype(int);b=np.r_[D.N['b'],D.N['a']].astype(int);nb={}
for x,y in zip(a.tolist(),b.tolist()):nb.setdefault(x,set()).add(y)
def herkunft(f):      # altes Feld, aus dem ein neues geschnitten ist: der nächste alte Nachbar in derselben Wand
    if f<alt:return f
    k=[g for g in nb[f] if g<alt and F['wand'][g]==F['wand'][f]];return min(k,key=lambda g:np.linalg.norm(xyz[g]-xyz[f]))
st=json.load(open(os.path.join(W,'OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_EL_CAPITAN.json'),encoding='utf8'));neu={r['id'] for r in st['routen'] if r.get('nachtrag')}
R=[r for r in D.routen if 'EL_CAPITAN' in r['ziel'] and r['felder']];S={}
for r in R:k={herkunft(f) for f in r['felder']};S[r['id']]=(k,k|{g for f in k for g in nb[f]})
L=[(l,np.array(l['felder'])) for l in B['linien']];wand=np.flatnonzero((F['wand']==np.bincount(F['wand'][L[0][1]]).argmax())&(np.arange(D.n)<alt));baum=cKDTree(xyz[wand]);d=np.linalg.svd(np.c_[xyz[wand][:,:2]-xyz[wand][:,:2].mean(0)],full_matrices=False)[2][0]
def test(linien):
    e={}
    for r in R:e[r['id']]=min(((1-np.isin(f,list(S[r['id']][0])).mean(),1-np.isin(f,list(S[r['id']][1])).mean(),i) for i,f in enumerate(linien)),key=lambda t:(t[1],t[0])) if linien else (1,1,0);e[r['id']]=(min(1-np.isin(f,list(S[r['id']][0])).mean() for f in linien),)+e[r['id']][1:]
    return e
E=test([f for _,f in L]);z=lambda E,ids,i:sum(E[x][i]<.3 for x in ids);alle={r['id'] for r in R}
aus=dict(linien=len(L),eigene_felder_noetig=0.7,gruppen=[])
for n,ids in (('schon in der Karte',alle-neu),('neu nachgetragen',alle&neu)):
    v=[]
    for m in (-120,-90,-60,60,90,120):
        X=[wand[baum.query(xyz[f]+np.r_[d*m,0])[1]] for _,f in L];e=test(X);v.append((z(e,ids,0),z(e,ids,1)))
    v=np.array(v);g=dict(gruppe=n,routen=len(ids),gefunden=z(E,ids,0),direkt_daneben=z(E,ids,1),verschoben_gefunden=round(float(v[:,0].mean()),1),verschoben_daneben=round(float(v[:,1].mean()),1));aus['gruppen'].append(g);print(g)
aus['routen']=[dict(name=r['name'],neu=r['id'] in neu,gleiche_felder=round(1-E[r['id']][0],2),mit_nachbarn=round(1-E[r['id']][1],2),linie=L[E[r['id']][2]][0]['nr'],fels_linie=int(L[E[r['id']][2]][0]['fels']),fels_route=int(r['wert_fels'])) for r in sorted(R,key=lambda r:E[r['id']][1])]
nah=[x for x in aus['routen'] if x['mit_nachbarn']>.7]
for x in aus['routen'][:14]:print(x)
print('nah',len(nah),'Fels höchstens 1 daneben',sum(abs(x['fels_linie']-x['fels_route'])<=1 for x in nah))
fe=np.concatenate([f for _,f in L]);auf=set().union(*[S[i][0] for i in alle]);v0=set().union(*[S[i][0] for i in alle-neu]);aus['felder_der_linien_auf_echten_routen']=dict(vorher=round(float(np.isin(fe,list(v0)).mean()),2),nachher=round(float(np.isin(fe,list(auf)).mean()),2),wand_auf_routen=round(len(auf)/len(wand),2));print(aus['felder_der_linien_auf_echten_routen'])
json.dump(aus,open(os.path.join(W,'blindprobe_el_capitan_vergleich.json'),'w',encoding='utf8'),ensure_ascii=False,indent=1,default=lambda x:round(float(x),2) if isinstance(x,np.floating) else int(x))

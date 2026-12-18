# Kennt nur einer den Umweg? (P179) Testgelände aus karte_probe.py, vier Leute, vor ihnen ist gerade eine Lawine abgegangen
import time,io,contextlib
import numpy as np
from karte_probe import *
from leiten import gemeinsam
i0=int(np.flatnonzero(L==P['lager2'])[0]);i1=int(np.flatnonzero(L==P['suedsattel'])[0]);hier,ziel=P['lager2'],P['suedsattel'];plan=L[i0:i1+1]
ka=set(int(f) for f in plan[6:30]);yy,xx=np.divmod(np.arange(B.n),w)
for f in list(ka)[::3]:ka|=set(np.flatnonzero((abs(yy-f//w)<=4)&(abs(xx-f%w)<=4)).tolist())
ka-={hier,ziel}
ch=lambda g:[0,.00001,.00003,.0001,.0003,.0008,.002,.005,.01,.02,.04][int(round(g))]
def lauf(kenner,vertrauen=60):
    G=[Person('Anna',(),eis=7,fels=6,fuehrung=8),Person('Ben',('waghalsig',),eis=7,fels=6),Person('Carl',('vorsichtig',),eis=6,fels=6),Person('Dora',(),eis=7,fels=6,orientierung=8)]
    for p in G:p.vertrauen={o.name:vertrauen for o in G}
    K={p.name:szene(p.name,0) for p in G}
    if kenner:K[kenner].lerne(np.arange(B.n),3)
    for k in K.values():k.passiert(ka,1,'lawine')
    def finde(p):
        V=[('weiter',plan)]
        for r in wege(p,K[p.name],hier,ziel,meiden=list(ka),wieviele=1,tag=1):
            if r['geht']:V.append(('umweg',r['felder']))
        return V+[('zurück',wege(p,K[p.name],hier,P['lager1'],wieviele=1,grau_egal=True,tag=1)[0]['felder'])]
    def schaetze(p,art,l):
        sch,gef=K[p.name].schaetzt(p,1);l=np.asarray(l);t=stunden(B,l,sch);c=1-np.prod([1-ch(gef[f]) for f in l]);gr=float((K[p.name].s[l]==0).mean())
        return E.Moeglichkeit(art,t,chance=float(c),summe=float(p.k['eis']-sch[l].max()),rueckweg=12/max(.5,t*(1.6 if art!='zurück' else 1)),zum_ziel=art!='zurück',weg_weit=gr>merkmal(p,W['grau_hoechstens']))
    V,M=gemeinsam(G,K,finde,schaetze);e=E.gruppe_entscheidet(G,M,{p.name:E.grenze(p,'gross') for p in G},'gefahr',fuehrer=G[0],art='expedition',auftrag=True,feld='eis',wissen={p.name:float((K[p.name].s[np.asarray(V[-1][1])]>0).mean()) for p in G})
    return V,M,e,G
if __name__=='__main__':
    for k in(None,'Dora','Anna'):
        t=time.time();V,M,e,G=lauf(k);print('\nDen Umweg kennt',k or 'niemand','| Vorschläge',[(a,p.name) for a,_,p in V],'%.1f s'%(time.time()-t))
        for p in G:print('  %-5s'%p.name,', '.join('%s Gef %d'%(m.art,E.gefahr(p,m)) for m in M[p.name]),'| will',M[p.name][e['wunsch'][p.name][0]].art,'|',e['haltung'][p.name])
        print('   Gruppe macht:',V[e['plan']][0])

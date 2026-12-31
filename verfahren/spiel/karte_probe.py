import os,time,json
import numpy as np
from entscheiden import Person
from zufall import Zufall
import entscheiden as E, krise as KR
from karte import *
d=np.load(os.path.join(os.path.dirname(os.path.abspath(__file__)),'everest_sued_60m.npz'));z=d['z'].astype(float);s=d['s'];g=d['g'];h,w=z.shape;idx=np.arange(h*w).reshape(h,w)
P={str(n):int(o[0]*w+o[1]) for n,o in zip(d['namen'],d['orte'])}
sch=np.select([s<30,s<40,s<50,s<60,s<70],[1,2,3,5,6],8)
V=[];N=[];T=[];LA=[]
for oy,ox in((0,1),(1,0),(1,1),(1,-1),(0,-1),(-1,0),(-1,-1),(-1,1)):
    A=(slice(max(0,-oy),h-max(0,oy)),slice(max(0,-ox),w-max(0,ox)));B=(slice(max(0,oy),h+min(0,oy)),slice(max(0,ox),w+min(0,ox)))
    dz=z[B]-z[A];V.append(idx[A].ravel());N.append(idx[B].ravel());LA.append(np.full(dz.size,60*np.hypot(oy,ox)));T.append((60*np.hypot(oy,ox)/3500+np.maximum(dz,0)/350+np.maximum(-dz,0)/900).ravel())
B=Berg(np.concatenate(V),np.concatenate(N),np.concatenate(T),sch.ravel(),g.ravel(),z.ravel(),(s<20).ravel(),np.concatenate(LA))
def alles(name):
    a=Wissen(B,name);a.lerne(np.arange(B.n),3);return a
normal=Person('Leiter',eis=7,fels=6,fuehrung=7)
t0=time.time();a=alles('alles');st=[P['basis'],P['lager1'],P['lager2'],P['lhotse'],P['suedsattel'],P['gipfel']];L=[]
for x,y in zip(st,st[1:]):
    r=wege(normal,a,x,y,wieviele=1,grau_egal=True)[0]['felder'];L+=list(r if not L else r[1:])
L=np.array(L);t1=time.time()
def foto(wi,anteil,seed):                               # zusammenhängende Flecken statt einzelner Felder
    from scipy.ndimage import gaussian_filter
    q=gaussian_filter(np.array(Zufall(seed).gaussreihe(h*w)).reshape(h,w),9).ravel();wi.lerne(np.flatnonzero(q<=np.quantile(q,anteil)),1)
def szene(name,anteil,seed=3):
    wi=Wissen(B,name);foto(wi,anteil,seed);wi.lerne(L,2);return wi
if __name__=='__main__':
    print('Felder',B.n,'Normalweg',len(L),'Felder, gerechnet in %.2f s'%(t1-t0),'schwerste',B.schwer[L].max(),'Lager auf',[int(B.hoehe[i]) for i in st[1:-1]])
    i0=int(np.flatnonzero(L==P['lager2'])[0]);i1=int(np.flatnonzero(L==P['lhotse'])[0]);kaputt=[int(f) for f in L[i0+6:i1+1]];lager=st[1:-1]
    # die Lawine trifft die ganze Breite unter der Lhotse-Flanke, nicht nur die Linie
    yy,xx=np.divmod(np.arange(B.n),w);ka=set(kaputt)
    for f in kaputt[::3]:ka|=set(np.flatnonzero((abs(yy-f//w)<=4)&(abs(xx-f%w)<=4)).tolist())
    ka-= {P['lager2']}
    print('\n1 DASSELBE UNGLÜCK, VERSCHIEDENE KARTEN. Lawine nimmt den Weg in der Lhotse-Flanke und Lager 3 mit')
    F={'kennt nur den Normalweg':szene('a',0),'Fotos von 1963 (40 %)':szene('b',.4),'Fotos von 2000 (85 %)':szene('c',.85),'dazu eine Woche Fernglas':szene('d',.4)}
    fg=F['dazu eine Woche Fernglas'];q=[f for f in range(0,B.n) if np.hypot(yy[f]-P['lager2']//w,xx[f]-P['lager2']%w)<45 and sieht(B,P['lager2'],f,w)];fg.lerne(q,2);print('   Vom Lager 2 aus sieht man',len(q),'Felder')
    F['kennt alles (Prüfwert)']=alles('x')
    for n,wi in F.items():
        for f in lager:wi.erfaehrt(('lager',int(f)),'steht',10)
        wi.erfaehrt(('lager',P['lhotse']),'weg',30);wi.passiert(ka,30,'lawine')
        for e in((),('vorsichtig',),('waghalsig','abenteuerlustig')):
            p=Person('L',e,eis=7,fels=6,fuehrung=7);t=time.time();A,Z=auswege(p,wi,P['basis'],P['gipfel'],L,lager,[],list(ka),30);dt=time.time()-t
            x,nein=KR.leiter_waehlt(p,KR.Stand(24,10,20),A,'normal',0)
            print('  %-26s %-11s'%(n,e[0] if e else 'normal'),'|',', '.join('%s %d T Gef %d'%(o.name.replace('reparieren und weiter wie geplant','reparieren').replace('erst erkunden, dann andere Route','erst erkunden'),round(o.tage),o.gefahr) for o in A),'| nimmt:',x.name if x else 'Schluss','(%.2f s)'%dt)
    print('\n2 WER ES NOCH NICHT WEISS, PLANT MIT DEM ALTEN STAND')
    for funk in(True,False):
        wi=szene('m',.4);bote=szene('n',.4)
        for f in lager:wi.erfaehrt(('lager',int(f)),'steht',10)
        bote.erfaehrt(('lager',P['lhotse']),'weg',30)
        for tag in(30,31,32,33):
            if tag>=(30 if funk else 32):wi.erzaehlt_von(bote,dinge=[('lager',P['lhotse'])])
            weg=wi.stand[('lager',P['lhotse'])][0]=='weg';A,Z=auswege(normal,wi,P['basis'],P['gipfel'],L,lager,[],list(ka) if weg else [],tag)
            print('  ','Funk ' if funk else 'ohne ','Tag',tag,'glaubt Lager 3',wi.stand[('lager',P['lhotse'])][0],'| rechnet mit',round(A[0].tage),'Tagen')
    print('\n3 ERZÄHLEN: eine Stufe schlechter, alter Stand überschreibt keinen neuen')
    x=Wissen(B,'x');y=alles('y');x.erzaehlt_von(y);print('   bekannt wird zu',W['stufen'][x.s.max()]);x.erfaehrt('seil','kaputt',5);y.erfaehrt('seil','gut',3);x.erzaehlt_von(y);print('   Seil bei x',x.stand['seil'][:2])
    print('\n4 VERMISSTE SUCHEN, Orientierung 6, Überleben 6, vier Stunden');such=Person('S',orientierung=6,ueberleben=6)
    for n,v,li in(('heute gesehen',('gesehen',P['suedsattel']),L),('Plan bekannt, letzte Meldung vom Lager 2',('meldung',P['lager2']),L),('nur Richtung, seit 1 Tag',('meldung',P['lager2']),None),('nur Richtung, seit 3 Tagen',('meldung',P['lager2']),None),('gar nichts',None,None)):
        wi=szene('s',.4);tg=33 if '3 T' in n else 31
        if v:wi.erfaehrt(('gruppe','A'),v,tg if 'heute' in n else 30)
        fe,o=weiss_ort(wi,'A',li,tg);r=[];
        for wt in('gut','schnee'):wi.abgesucht=set();r.append(round(100*findet(such,wi,fe,o,4,wt)[0]))
        wi.abgesucht=set();gut=1.
        for _ in range(3):gut*=1-findet(such,wi,fe,o,4)[0]
        print('   %-44s %5d Felder, bei gutem Wetter %2d %%, bei Schnee %2d %%, nach 3 guten Tagen %2d %%'%(n,len(fe),*r,100*(1-gut)))
    print('\n5 NEUE LINIEN vom Basislager zum Südsattel');
    for n in('kennt nur den Normalweg','Fotos von 1963 (40 %)','kennt alles (Prüfwert)'):
        print('  ',n,[('%.0f h, Gefahr %d, schwerste %.0f, grau %d %%, %d Lücken'%(r['stunden'],r['gefahr'],r['schwerste'],100*r['grau'],len(r['luecken']))) for r in wege(normal,F[n],P['basis'],P['suedsattel'])])
    print('\n6 UNTERWEGS, gerade ist vor ihnen in der Lhotse-Flanke eine Lawine abgegangen. Was jeder auf seiner Karte findet')
    ch=lambda g:[0,.00001,.00003,.0001,.0003,.0008,.002,.005,.01,.02,.04][int(round(g))]
    for n in('kennt nur den Normalweg','Fotos von 1963 (40 %)','dazu eine Woche Fernglas','kennt alles (Prüfwert)'):
        for e in((),('vorsichtig',),('waghalsig',)):
            p=Person('p',e,eis=7,fels=6);u=unterwegs(p,F[n],P['lager2'],P['suedsattel'],P['lager1'],L[int(np.flatnonzero(L==P['lager2'])[0]):int(np.flatnonzero(L==P['suedsattel'])[0])+1],ch,tag=30,tageslicht=10)
            m,ha,gg=E.wunsch(p,[x for x,_ in u],E.grenze(p,'gross'));print('   %-26s %-10s'%(n,e[0] if e else 'normal'),', '.join('%s %.0f h Gef %d'%(x.art,x.stunden,E.gefahr(p,x)) for x,_ in u),'| will',m.art)
    print('\n7 AM FERTIGEN MASSIV, El Capitan im Yosemite-Tal, vom Fuß der Nose zum Gipfel')
    O=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../massive/massiv_09_yosemite');t=time.time();Y,sp=berg_aus_massiv(O)
    R=json.load(open(os.path.join(O,'routen.json'),encoding='utf8'));ec=[r for r in R if r.get('wand')=='elcap' and r['felder']];nose=next(r for r in ec if r['name']=='The Nose');a,b=nose['felder'][0],nose['felder'][-1]
    wand=[f for f in range(Y.n) if abs(sp['x'][f]-sp['x'][a])<1500 and abs(sp['y'][f]-sp['y'][a])<1200]
    print('   Felder',Y.n,'geladen in %.1f s'%(time.time()-t))
    for n,tun in (('kennt nur die Nose',lambda q:q.lerne(nose['felder'],2)),('kennt alle Routen von 1963',lambda q:[q.lerne(r['felder'],2) for r in ec if r['jahr'] and r['jahr']<=1963]),('dazu Fotos der Wand',lambda q:(q.lerne(wand,1),[q.lerne(r['felder'],2) for r in ec if r['jahr'] and r['jahr']<=1963])),('kennt alles (Prüfwert)',lambda q:q.lerne(np.arange(Y.n),3))):
        for fe in(8,5):
            q=Wissen(Y,n);tun(q);t=time.time();r=wege(Person('k',fels=fe),q,a,b,'fels');t=time.time()-t
            print('   %-28s Fels %d:'%(n,fe),' | '.join('schwerste %.0f, grau %d %%, %s'%(x['schwerste'],100*x['grau'],'geht' if x['geht'] else 'zu viel unbekannt') for x in r) or 'keine Linie','(%.1f s)'%t)

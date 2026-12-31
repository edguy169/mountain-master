# Probe 3.1: aus Feldern werden Stellen (rund 100 m Weg), aus Stellen Etappen. Aufruf: python3 etappen_probe.py [Teil des Namens]
import sys as _s,os as _o;_s.path.insert(0,_o.path.join(_o.path.dirname(_o.path.abspath(__file__)),'..'));import packung as PK      # gepackte Kartendateien (Schritt 4c)
import json,math,sys,os
import numpy as np
H=os.path.dirname(os.path.abspath(__file__)); M=os.path.join(H,'../../massive/massiv_09_yosemite')
KL={3:42,4:55,5:65,6:80,7:95,8:180,9:360,10:360}   # Minuten je 100 m gesichert, 1 Punkt besser (P96)
MAXMIN=240; KURZ=30
def minuten(l,hm,w):
    if w>=3: return l/100*KL[w]
    a,b=abs(hm)/(400 if hm>0 else 670)*60, l/4500*60
    return max(a,b)+min(a,b)/2
def stellen(f):
    # f: Liste (länge, höhenmeter, wert, gefahr, platz). Neue Stelle ab 100 m, beim Wechsel gehen/klettern und hinter einem Platz
    out=[];c=None
    for l,hm,w,g,p in f:
        if c and (c['l']+l/2>100 or (c['w']>=3)!=(w>=3) or c['p']): out.append(c);c=None
        if not c: c=dict(l=0,hm=0,w=0,g=0,p='')
        c['l']+=l;c['hm']+=hm;c['w']=max(c['w'],w);c['g']=max(c['g'],g);c['p']=p or c['p']
    if c: out.append(c)
    for s in out: s['min']=minuten(s['l'],s['hm'],s['w'])
    return out
def etappen(st):
    out=[];c=None
    for s in st:
        grund=''
        if c:
            if c['p']: grund='Platz'
            elif (c['w']>=3)!=(s['w']>=3): grund='Gelände'
            elif s['w']>=3 and s['w']>=c['w']+2: grund='schwerer'
            elif c['w']>=3 and s['w']<=c['letzt']-2 and s['w']<=c['w']-2: grund='leichter'
            elif (c['g']>=2)!=(s['g']>=2): grund='Gefahr'
            elif c['min']+s['min']>MAXMIN: grund='lang'
        if grund: out.append(c);c=None
        if not c: c=dict(l=0,hm=0,w=0,g=0,p='',min=0,n=0,grund=grund)
        for k in('l','hm','min'): c[k]+=s[k]
        c['w']=max(c['w'],s['w']);c['g']=max(c['g'],s['g']);c['p']=s['p'];c['letzt']=s['w'];c['n']+=1
    out.append(c)
    # zu kurze gehen im Nachbarn auf, außer sie sind schwerer oder gefährlicher als beide Nachbarn
    i=0
    while len(out)>1 and i<len(out):
        e=out[i];nb=[out[j] for j in(i-1,i+1) if 0<=j<len(out)]
        if e['min']<KURZ and not(all(e['w']>=n['w']+2 for n in nb) or all(e['g']>=2>n['g'] for n in nb)):
            j=i-1 if i and (i==len(out)-1 or not out[i-1]['p']) else i+1
            if j>=len(out): j=i-1
            a,b=(out[j],e) if j<i else (e,out[j])
            n=dict(a);n.update(l=a['l']+b['l'],hm=a['hm']+b['hm'],min=a['min']+b['min'],w=max(a['w'],b['w']),g=max(a['g'],b['g']),p=b['p'],n=a['n']+b['n'])
            out[min(i,j):max(i,j)+1]=[n];i=0
        else: i+=1
    return out
def zeige(name,e):
    print('\n%s: %d Etappen, %.1f Stunden'%(name,len(e),sum(x['min'] for x in e)/60))
    for x in e: print('   %5d m Weg %5d Hm  Wert %d  Gefahr %d  %4.1f h  %2d Stellen  %-9s %s'%(x['l'],x['hm'],x['w'],x['g'],x['min']/60,x['n'],x['grund'],x['p']))
def yosemite():
    d=json.load(open(M+'/felder.json'));b=PK.felder_roh(M+'/');n=d['n'];C={}
    for s in d['spalten']: C[s['name']]=np.frombuffer(b,dtype='<'+s['typ'],count=n,offset=s['von'])
    R=json.load(open(M+'/routen.json'));R=R if isinstance(R,list) else R['routen']
    O=json.load(open(M+'/orte.json'));O=O if isinstance(O,list) else O['orte']
    ort={o['feld']:o['name'] for o in O if o['art'] in('lager','gipfel','huette')}
    out={}
    for r in R:
        F=r['felder']
        if len(F)<2: continue
        P=np.array([[C['x'][i],C['y'][i],C['z'][i]] for i in F]);D=np.linalg.norm(np.diff(P,axis=0),axis=1);k=r['laenge_m']/max(1,D.sum())
        seg=[(D[i-1]/2 if i else 0)+(D[i]/2 if i<len(D) else 0) for i in range(len(F))]
        dz=[(P[min(i+1,len(F)-1)][2]-P[max(i-1,0)][2])/2 for i in range(len(F))]
        f=[(seg[i]*k,dz[i],int(max(C['fels'][j],C['eis'][j])),int(max(C['gefahr_stein'][j],C['gefahr_law'][j],C['gefahr_serac'][j])),ort.get(j,'')) for i,j in enumerate(F)]
        out[r['name']]=(r,etappen(stellen(f)),f)
    return out
HAND={
'Matterhorn, Hörnligrat':[(400,250,3,1,''),(450,300,3,1,''),(200,140,3,1,'Solvayhütte'),(120,80,4,1,''),(300,180,3,1,''),(100,70,3,1,''),(120,80,4,1,''),(250,130,3,1,'Gipfel')],
'Eiger, Heckmair-Route':[(900,600,3,2,''),(40,35,5,1,''),(80,30,4,1,''),(40,5,5,1,'Schwalbennest'),(120,90,4,2,''),(70,60,5,2,''),(400,250,4,2,''),(120,90,5,1,'Todesbiwak'),(80,40,4,2,''),(200,160,5,1,''),(50,45,6,1,'Biwak über der Rampe'),(80,30,4,1,''),(40,35,6,1,''),(140,10,4,1,''),(130,100,4,2,''),(250,200,6,2,''),(200,130,4,1,''),(250,80,3,1,'Gipfel')],
'Everest, Südsattel':[(2500,600,2,3,'Lager 1'),(3500,400,1,1,'Lager 2'),(1500,300,2,1,''),(900,600,3,2,'Lager 3'),(900,450,3,1,''),(500,250,3,1,'Südsattel'),(800,450,3,1,''),(600,350,3,1,''),(60,10,3,1,''),(20,12,4,1,''),(200,60,3,1,'Gipfel')]}
def teile(f): # lange Stücke in 100 m zerlegen
    o=[]
    for l,h,w,g,p in f:
        n=max(1,round(l/100)); o+=[(l/n,h/n,w,g,p if i==n-1 else '') for i in range(n)]
    return o
if __name__=='__main__':
    Y=yosemite();such=sys.argv[1:] or ['The Nose','Snake Dike','East Ledges','Steck','Regular North','Cable Route','Kat Walk']
    for k,(r,e,f) in Y.items():
        if any(s in k for s in such): zeige(k+' (%d Abschnitte von Hand)'%len(r['abschnitte']),e)
    for k,f in HAND.items(): zeige(k,etappen(stellen(teile(f))))
    z=[len(e) for _,e,_ in Y.values()]; h=[x['min']/60 for _,e,_ in Y.values() for x in e]
    print('\nAlle',len(z),'Routen: Etappen je Route im Schnitt %.1f, von %d bis %d. Dauer je Etappe im Schnitt %.1f h, längste %.1f h, unter 30 min %d von %d'%(np.mean(z),min(z),max(z),np.mean(h),max(h),sum(x<.5 for x in h),len(h)))

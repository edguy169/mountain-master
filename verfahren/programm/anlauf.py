"""Routen mit Linie, die nur ein Feld haben, bekommen das Feld vor dem Einstieg dazu: python3 anlauf.py ORDNER [KARTENPROJEKT]
Mit einem einzigen Feld kann man im Spiel nicht klettern (der Kern braucht einen Anfang und ein Ende). Das kommt an niedrigen Felsen vor, wo die Formregeln keine zwei Felder übereinander zulassen.
Ändert routen.json und die Spalte routen in felder.mmf, sonst nichts. Nach jedem Neubau eines Klettergartens noch einmal laufen lassen, vor den Prüfungen. Ein zweiter Lauf ändert nichts."""
import sys,os,json,math,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.join(H,'..'));import packung as PK
def lauf(ordner,projekt):
    from pyproj import Transformer
    O=os.path.join(projekt,ordner)+'/';p=O+'routen.json';t=open(p,encoding='utf8').read();R=json.loads(t);F=PK.felder(O);fj=json.load(open(O+'felder.json',encoding='utf8'));KA=PK.Kacheln(O);M=KA.kopf;ST=M['pyramide']['stufen'];u=M['ursprung'];T=Transformer.from_crs(M['epsg'],4326,always_xy=True)
    N=PK.nachbarn(O);nb={};E={i for r in R if len(r['felder'])==1 for i in r['felder']};zahl=F['routen'].copy();fertig=[];nicht=[]
    for a,b in zip(N['a'].tolist(),N['b'].tolist()):
        if a in E:nb.setdefault(a,set()).add(b)
        if b in E:nb.setdefault(b,set()).add(a)
    def punkte(x,y,w):      # Feldnummern und Höhen im Umkreis w, feinste vorhandene Stufe
        for s in range(len(ST)-1,-1,-1):
            res=ST[s]['res'];r=int(math.ceil(w/res));i0,j0=int(round(y/res)),int(round(x/res));P=[]
            for Y in range(max(0,(i0-r)//512),(i0+r)//512+1):
                for X in range(max(0,(j0-r)//512),(j0+r)//512+1):
                    if not os.path.exists(O+'gelaende/%d_%d_%d.mmk'%(s,X,Y)):continue
                    z,f=KA(s,X,Y);a,b=max(0,i0-r-Y*512),min(512,i0+r+1-Y*512);c,d=max(0,j0-r-X*512),min(512,j0+r+1-X*512)
                    if a<b and c<d:ii,jj=np.mgrid[a:b,c:d];P.append(np.stack([(jj+X*512).ravel()*res,(ii+Y*512).ravel()*res,z[a:b,c:d].ravel(),f[a:b,c:d].ravel().astype('f8')],1))
            if P:P=np.concatenate(P);
            if len(P) and np.hypot(P[:,0]-x,P[:,1]-y).min()<=2*res:return P
        return np.zeros((0,4))
    for r in R:
        if r.get('folgt') or r.get('gleich_wie') or r.get('ohne_linie') or len(r['felder'])!=1:continue
        f=r['felder'][0];x,y,z=r['linie'][0];P=punkte(x,y,60);best=None
        for streng in(True,False):
            for g in nb.get(f,()):
                if F['art'][g]==3 or streng and (F['wand'][g]>0 or F['fels'][g]>2):continue
                q=P[P[:,3]==g]
                if not len(q):continue
                q=q[q[:,2]<=min(max(z+3,F['zmin'][f]+4),max(r['linie'][-1][2],z)-1 if r['linie'][-1][2]>z else r['linie'][-1][2]-1)]
                if not len(q):continue
                d=np.hypot(q[:,0]-x,q[:,1]-y);k=int(np.argmin(np.abs(d-(d.min()+4))));w=d.min()+2*max(0,abs(q[int(d.argmin()),2]-z)-3)
                if best is None or w<best[0]:best=(w,g,q[k])
            if best:break
        if not best:nicht.append(r['name']);continue
        _,g,q=best;X,Y,Z=[round(float(v),1) for v in q[:3]];r['felder']=[int(g),f]
        if not any(a.get('abseilen') for a in r['abschnitte']):zahl[g]+=1
        r['linie']=[[X,Y,Z]]+r['linie']
        if r.get('linie_wand'):r['linie_wand']=[[r['linie_wand'][0][0],Z]]+r['linie_wand']
        for a in r['abschnitte']:
            if a['felder_bis']>=a['felder_von']:a['felder_von']+=1;a['felder_bis']+=1
        r['abschnitte']=[dict(name='Vor dem Einstieg',von=round(Z),bis=round(Z),baustein='Weg und Geröll',fels=0,eis=0,haken=0,markant=False,felder_von=0,felder_bis=0)]+r['abschnitte']
        lo,la=T.transform(u[0]+X,u[1]-Y);r['wegpunkte']=[dict(name='Vor dem Einstieg',x=X,y=Y,z=round(Z),lat=round(la,6),lon=round(lo,6),genau='geschätzt')]+r['wegpunkte'];r['laenge_m']=int(round((r.get('laenge_m') or 0)+math.dist((X,Y,Z),(x,y,z))));fertig.append((r['name'],r['felder'],int(F['fels'][g]),int(F['wand'][g]),round(math.dist((X,Y),(x,y)),1),round(Z-z,1)))
    if fertig:
        roh=bytearray(PK.felder_roh(O));s=next(s for s in fj['spalten'] if s['name']=='routen');roh[s['von']:s['von']+zahl.nbytes]=zahl.tobytes();open(O+'felder.mmf','wb').write(PK.felder_packen(bytes(roh),fj['spalten'],fj['n']));open(p,'w',encoding='utf8').write(json.dumps(R,ensure_ascii=False)+t[len(t.rstrip()):])
    print(ordner,'ergänzt',len(fertig),*fertig,sep='\n   ')
    if nicht:print('   kein Feld davor gefunden:',nicht)
if __name__=='__main__':lauf(sys.argv[1],sys.argv[2] if len(sys.argv)>2 else os.path.join(H,'..','..','..','mountain-master-maps'))

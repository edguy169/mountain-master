"""Kleine Hilfe zum Ändern der Konfig: from k import *; with K(2) as c: c['...']=..."""
import json,os
H=os.path.dirname(os.path.abspath(__file__))
class K:
    def __init__(s,nr):s.f=os.path.join(H,'..','..','konfig','massiv_%02d.json'%nr)
    def __enter__(s):s.c=json.load(open(s.f,encoding='utf8'));return s.c
    def __exit__(s,t,*a):
        if t is None:json.dump(s.c,open(s.f,'w',encoding='utf8'),ensure_ascii=False,indent=1)
def gipfel(c,name,la,lo,suche=40,grund=None):
    g=next(g for g in c['gipfel'] if g['name']==name);g.update(lat=la,lon=lo,suche_m=suche)
    if grund:g['lage']=grund
class Karte:
    """Wegpunkte nach dem Bild von lage.py kasten setzen: Karte(NR,la0,lo0,la1,lo1).setz(c,{Name:(x,y[,z])}). x,y sind Punkte im Bild. Gesucht wird die nächste Stelle mit der Höhe
    aus der Recherche (oder z) im Umkreis; gibt es sie nicht, bleibt die Stelle und die Höhe des Geländes gilt. grat=True nimmt die höchste Stelle im Umkreis von 60 m"""
    def __init__(s,nr,la0,lo0,la1,lo1,px=1700):
        import numpy as np;from pyproj import Transformer
        s.np=np;s.nr=nr;c=json.load(open(K(nr).f));A=os.path.expanduser('~/mm_arbeit/%02d/'%nr);s.z=np.load(A+'z.npy',mmap_mode='r');s.a=json.load(open(A+'gitter.json'))['ziel'];s.T=Transformer.from_crs(4326,c['epsg'],always_xy=True);s.TI=Transformer.from_crs(c['epsg'],4326,always_xy=True)
        rc=lambda la,lo:(lambda x,y:((s.a[5]-y)/10-.5,(x-s.a[2])/10-.5))(*s.T.transform(lo,la));s.rc=rc;i0,j0=rc(la1,lo0);i1,j1=rc(la0,lo1);s.i0=max(int(i0),0);s.j0=max(int(j0),0);i1=min(int(i1),s.z.shape[0]);j1=min(int(j1),s.z.shape[1]);s.f=px/max(i1-s.i0,j1-s.j0)
    def punkt(s,x,y,z=None,r=400,grat=False,la_lo=False):
        np=s.np
        if la_lo:i,j=(int(round(v)) for v in s.rc(x,y))
        else:i,j=int(round(s.i0+y/s.f)),int(round(s.j0+x/s.f))
        n=int(r/10)
        if grat:
            q=np.asarray(s.z[i-6:i+7,j-6:j+7]);u=np.unravel_index(q.argmax(),q.shape);i,j=i-6+int(u[0]),j-6+int(u[1])
        if z is not None and abs(s.z[i,j]-z)>15:
            q=np.asarray(s.z[max(i-n,0):i+n+1,max(j-n,0):j+n+1]);w=np.argwhere(np.abs(q-z)<8)
            if len(w):
                d=np.hypot(w[:,0]-min(i,n),w[:,1]-min(j,n));u=w[d.argmin()];i,j=max(i-n,0)+int(u[0]),max(j-n,0)+int(u[1])
        lo,la=s.TI.transform(s.a[2]+(j+.5)*10,s.a[5]-(i+.5)*10);return round(la,5),round(lo,5),int(round(float(s.z[i,j])))
    def setz(s,c,P,**kw):
        import bau
        soll={p['name']:p['z'] for D in bau.recherche(dict(c,wegpunkte_berichtigt={},zwischenpunkte=[])) for p in D.get('orte',[])+[p for r in D['routen'] for p in r['wegpunkte']]}
        for n,v in P.items():
            assert n in soll,n;z=v[2] if len(v)>2 else soll[n];r=s.punkt(v[0],v[1],z,**kw);c['wegpunkte_berichtigt'][n]=[r[0],r[1],int(z) if abs(r[2]-z)<=20 else r[2]];print('  ',n[:60],'Soll',z,'gesetzt',r)
    def strahl(s,c,gipfel,R):
        """Turmrouten: R {Ende der Kennung: Himmelsrichtung der Wand oder Liste je Wegpunkt}. Vom Gipfel aus in dieser Richtung hinunter, bis die Höhe des Wegpunkts erreicht ist"""
        import bau,math
        np=s.np;i0,j0=s.rc(*gipfel);alle={r['id']:r for D in bau.recherche(dict(c,wegpunkte_berichtigt={},zwischenpunkte=[])) for r in D['routen']}
        for k,v in R.items():
            ids=[i for i in alle if i.endswith(k) and not(alle[i].get('folgt') or alle[i].get('gleich_wie'))];assert len(ids)==1,(k,ids);r=alle[ids[0]];n=len(r['wegpunkte']);w=v if isinstance(v,list) else [v]*n;t=[]
            for p,g in zip(r['wegpunkte'],w):
                if g is None:continue
                q=[(i0-d*math.cos(math.radians(g))/2,j0+d*math.sin(math.radians(g))/2) for d in range(0,500)];h=np.array([float(s.z[int(round(a)),int(round(b))]) for a,b in q]);tr=np.flatnonzero(h<=p['z']);x=int(tr[0]) if len(tr) else int(h.argmin());a,b=q[x];lo,la=s.TI.transform(s.a[2]+(round(b)+.5)*10,s.a[5]-(round(a)+.5)*10);c['wegpunkte_berichtigt'][ids[0]+'|'+p['name']]=[round(la,5),round(lo,5),int(p['z']) if abs(h[x]-p['z'])<60 else int(h[x])];t.append('%d/%d@%dm'%(p['z'],h[x],x*5))
            print('  ',k,' '.join(t))

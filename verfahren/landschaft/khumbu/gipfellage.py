"""Liegt jeder Gipfel der Konfig auf dem höchsten Punkt? python3 gipfellage.py NN [setzen]
Je Ziel die höchsten selbständigen Spitzen in 3 km Umkreis (gesäuberte Höhen vor dem Nachformen) und benannte Gipfel aus OpenStreetMap.
setzen: rückt jeden Gipfel auf die Spitze, die nach Höhe und Entfernung am besten passt, und schreibt sie in die Konfig (nur wenn der Rest unter 60 m liegt)"""
import sys,os,json,numpy as np
from scipy import ndimage as ndi
from laden import konfig,arbeit,H
def lauf(nr,setzen=False):
    from pyproj import Transformer
    K=konfig(nr);A=arbeit(nr);a=json.load(open(A+'gitter.json'))['ziel'];z=np.load(A+'z_sauber.npy',mmap_mode='r');lo_=np.load(A+'loch.npy',mmap_mode='r');res=K['res'];T=Transformer.from_crs(4326,K['epsg'],always_xy=True);TI=Transformer.from_crs(K['epsg'],4326,always_xy=True)
    rc=lambda la,lo:(lambda x,y:(int((a[5]-y)/res),int((x-a[2])/res)))(*T.transform(lo,la));osm=[p for p in json.load(open(A+'osm.json'))['punkte'] if p.get('natural')=='peak'] if os.path.exists(A+'osm.json') else []
    for g in K['gipfel']:
        i,j=rc(g['lat'],g['lon']);r=300;i0,j0=max(i-r,0),max(j-r,0);s=np.asarray(z[i0:i+r+1,j0:j+r+1]);m=(s==ndi.maximum_filter(s,41));p=np.argwhere(m);p=p[np.argsort(-s[m])][:60];L=[]
        for q in p:
            la,lo=TI.transform(a[2]+(j0+q[1]+.5)*res,a[5]-(i0+q[0]+.5)*res)[::-1];d=np.hypot(q[0]+i0-i,q[1]+j0-j)*res;L.append((float(s[tuple(q)]),d,la,lo,bool(lo_[i0+q[0],j0+q[1]])))
        best=min(L,key=lambda q:abs(q[0]-g['z'])+q[1]*.08+(0 if q[0]>g['z']-250 else 500));os_=[]
        for q in osm:
            u,v=rc(q['la'],q['lo']);d=np.hypot(u-i,v-j)*res
            if d<3000 and q.get('name') and 0<=u<z.shape[0] and 0<=v<z.shape[1]:os_.append('%s/%s %s %dm (Modell %d) %.5f %.5f'%(q['name'],q.get('name:en',''),q.get('ele'),d,z[u,v],q['la'],q['lo']))
        print('==',g['name'],g['z'],'am Punkt',int(z[i,j]),'| gewählt %d in %d m (%.5f %.5f) Lücke %s'%best,'| höchste:',' '.join('%d@%d'%(q[0],q[1]) for q in L[:5]));print('    OSM:',' ; '.join(os_[:7]))
        if setzen and abs(best[0]-g['z'])<60 and best[1]>15:g.update(lat=round(best[2],6),lon=round(best[3],6),suche_m=40,lage='auf die höchste Stelle der gemessenen Höhen gerückt, %d m neben der Kartenliste'%best[1])
    if setzen:json.dump(K,open(os.path.join(H,'..','..','konfig','massiv_%02d.json'%nr),'w',encoding='utf8'),ensure_ascii=False,indent=1)
if __name__=='__main__':lauf(int(sys.argv[1]),'setzen' in sys.argv)

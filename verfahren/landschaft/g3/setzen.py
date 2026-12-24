"""Setzt geschaetzte Wegpunkte neu, wo die Recherche nicht zum Gelaende passt: python3 setzen.py NN
Liest wegpunkte/routen_NN.py (je Route Punkte in Metern des Gitters, x nach Osten, y nach Sueden, wahlweise Name und Zahl der Abschnitte, die dort enden),
nimmt die Hoehe aus dem Gelaende und schreibt alles mit Laenge und Breite in die Konfig (wegpunkte_neu). Danach haengt nichts mehr an den Metern."""
import sys,os,json,importlib.util,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import laden as LA
from scipy import ndimage as ndi
from pyproj import Transformer
def setzen(nr):
    s=importlib.util.spec_from_file_location('r',os.path.join(H,'wegpunkte','routen_%d.py'%nr));m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
    kf=os.path.join(H,'..','..','konfig','massiv_%02d.json'%nr);K=json.load(open(kf,encoding='utf8'));K.pop('wegpunkte_neu',None);json.dump(K,open(kf,'w',encoding='utf8'),ensure_ascii=False,indent=1)
    A=LA.arbeit(nr);g=json.load(open(A+'gitter.json'))['ziel'];z=np.load(A+'z.npy',mmap_mode='r');T=Transformer.from_crs(4326,K['epsg'],always_xy=True);TI=Transformer.from_crs(K['epsg'],4326,always_xy=True);res=K['res']
    hoehe=lambda x,y:float(ndi.map_coordinates(np.asarray(z[int(y/res)-3:int(y/res)+5,int(x/res)-3:int(x/res)+5]),[[y/res-.5-int(y/res)+3],[x/res-.5-int(x/res)+3]],order=1)[0])
    alle={r['id']:r for D in LA.recherche(nr) for r in D['routen']};neu={};linien={}
    for i,P in m.ROUTEN.items():
        c=[k for k in alle if k.replace('ROUTE_','').endswith(i) and not (alle[k].get('folgt') or alle[k].get('gleich_wie'))]
        if len(c)!=1:raise SystemExit('Kennung %s passt auf %s'%(i,c))
        r=alle[c[0]];ab=r['abschnitte'];q=[];enden=[];k=0;xy=[]
        for p in P:
            if p=='S':la_,lo_=r['wegpunkte'][0]['lat'],r['wegpunkte'][0]['lon'];X,Y=T.transform(lo_,la_);p=(X-g[2],g[5]-Y,r['wegpunkte'][0]['name'])
            if isinstance(p,str):p=m.PUNKTE[p] if p in m.PUNKTE else sys.exit('Punkt %s fehlt'%p)
            x,y=p[:2];name=next((v for v in p[2:] if isinstance(v,str)),None);e=next((v for v in p[2:] if isinstance(v,int)),0);zz=round(hoehe(x,y));lo,la=TI.transform(g[2]+x,g[5]-y);q.append([name or 'Punkt auf %d m'%zz,round(la,6),round(lo,6),zz]);xy.append((x,y))
            for _ in range(e):enden.append(zz);k+=1
        if enden and k not in(len(ab)-1,len(ab)):raise SystemExit('%s: %d Enden bei %d Abschnitten %s'%(i,k,len(ab),[a['name'] for a in ab]))
        if not enden:      # keine Enden angegeben: die alten Hoehen der Abschnitte zwischen den gleichnamigen Punkten umrechnen
            alt={w['name']:w['z'] for w in r['wegpunkte']};pa=[(alt[v[0]],v[3]) for v in q if v[0] in alt]
            if any(b<=a for a,b in zip([v[0] for v in pa],[v[0] for v in pa][1:])) or len(pa)<2:raise SystemExit('%s: alte Punkte nicht steigend %s'%(i,pa))
            enden=[round(float(v)) for v in np.interp([a['bis_z'] for a in ab],[v[0] for v in pa],[v[1] for v in pa])]
            if any(b<=a for a,b in zip([v[1] for v in pa],[v[1] for v in pa][1:])):print('   !! nicht steigend',i,pa)
        neu[c[0]]=dict(punkte=q,enden=enden[:len(ab)-1]);linien[c[0]]=(r['name'],xy);print(i[-34:],[v[3] for v in q],'Enden',enden)
    K['wegpunkte_neu']=neu;K['wegpunkte_grund']=m.GRUND
    for n,v in getattr(m,'ORTE',{}).items():
        lo,la=TI.transform(g[2]+v[0],g[5]-v[1]);K.setdefault('orte_korrektur',{})[n]=dict(lat=round(la,6),lon=round(lo,6),z=v[2] if len(v)>2 else round(hoehe(*v[:2])))
    for n,v in getattr(m,'GIPFEL',{}).items():
        lo,la=TI.transform(g[2]+v[0],g[5]-v[1])
        for q in K['gipfel']:
            if q['name']==n:q.update(lat=round(la,6),lon=round(lo,6))
    json.dump(K,open(kf,'w',encoding='utf8'),ensure_ascii=False,indent=1);json.dump(linien,open(A+'linien.json','w'));return linien
if __name__=='__main__':setzen(int(sys.argv[1]))

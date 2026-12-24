"""Setzt die Wegpunkte der Recherche auf das gebaute Gelände (Wadi Rum): python3 routen_lage.py 128
Alle Lagen in der Recherche sind geschätzt. In der Ostwand standen 14 Routen je 10 m nebeneinander, ihre Reihenfolge von Süd nach Nord bleibt, verteilt werden sie auf die ganze Wand.
Das Gelände gilt (Auftrag): Höhen der Wegpunkte kommen aus dem Modell, die Abschnitte werden im selben Verhältnis gestreckt. Die alten Werte bleiben in der Recherche stehen
(wegpunkte_recherche, abschnitte_recherche), ein zweiter Lauf geht immer von ihnen aus."""
import sys,os,json,copy,numpy as np
from scipy import ndimage as ndi
from pyproj import Transformer
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from laden import konfig,arbeit
nr=int(sys.argv[1]);K=konfig(nr);A=arbeit(nr);z=np.load(A+'z.npy');G=json.load(open(A+'gitter.json'))['ziel'];res=K['res'];T=Transformer.from_crs(4326,K['epsg'],always_xy=True)
def hoehe(la,lo):
    X,Y=T.transform(lo,la);return float(ndi.map_coordinates(z,[[(G[5]-Y)/res-.5],[(X-G[2])/res-.5]],order=1)[0])
def saeule(la,lo_o,lo_w,mind=150):
    """Ostwand auf einer Breite, von Ost nach West: Längen und Höhen, Fuß und Oberkante des steilen Teils (über 60 Grad im Mittel)"""
    n=int((lo_o-lo_w)*96800/2);lo=np.linspace(lo_o,lo_w,n);h=np.array([hoehe(la,o) for o in lo]);d=(lo[0]-lo[1])*96800
    g=np.r_[0,np.cumsum(np.diff(h)-d*np.tan(np.radians(58)))];mn=np.minimum.accumulate(g);b=int(np.argmax(g-mn));a=int(np.argmin(g[:b+1]));assert h[b]-h[a]>mind,(la,h[a],h[b]);return lo,h,a,b
def wandpunkt(la,frac,*q):
    lo,h,a,b=saeule(la,*q);k=a+int(np.argmax(np.maximum.accumulate(h[a:b+1])>=h[a]+frac*(h[b]-h[a])-.5));return la,float(lo[k]),float(h[k])
f=os.path.join(H,'..','..','..','recherche','massiv_%02d'%nr,K['recherche_datei']);D=json.load(open(f,encoding='utf8'));L=json.load(open(os.path.join(H,'lage.json'),encoding='utf8'))
for r in D['routen']:
    e=L['routen'].get(r['id'])
    if e is None:print('ohne Eintrag',r['id']);continue
    alt=r.setdefault('wegpunkte_recherche',copy.deepcopy(r['wegpunkte']))
    ab=r.setdefault('abschnitte_recherche',copy.deepcopy(r['abschnitte']));r['abschnitte']=copy.deepcopy(ab)
    if 'abschnitte' in e:      # Abschnitte, die das Gelände so nicht zeigt (Abseilstellen von 5 bis 20 m), zusammengefasst: [von, bis, Änderungen]
        r['abschnitte']=[dict(ab[v],**dict(dict(bis_z=ab[b]['bis_z']),**c)) for v,b,c in e['abschnitte']]
        if e.get('offen') and e['offen'] not in r['offen']:r['offen']+=' '+e['offen']
    zalt=[[a['von_z'],a['bis_z']] for a in r['abschnitte']]
    neu=[];mitz=[]
    if 'breite' in e:      # Route in einer Wand: gerade nach oben, jeder Wegpunkt im Verhältnis seiner alten Höhe
        q=e.get('von_bis',[35.4135,35.4085]);u,o=e['z']
        for i,p in enumerate(alt):
            fr=(p['z']-u)/(o-u);la=e['breite']+(e.get('nach',0.)*i/(len(alt)-1));x=wandpunkt(la,min(fr,1.),*q);neu.append(dict(p,lat=round(x[0],6),lon=round(x[1],6),z=round(x[2])));mitz.append((p['z'],x[2]))
        for la,lo,name in e.get('danach',[]):neu.append(dict(alt[-1],name=name,lat=la,lon=lo,z=round(hoehe(la,lo))));mitz[-1]=(alt[-1]['z'],neu[-1]['z'])
    else:
        for w in e['punkte']:      # [Nummer des alten Wegpunkts oder null, Breite, Länge]
            p=dict(alt[w[0]]) if w[0] is not None else dict(name='Zwischenpunkt',genau='geschätzt');h=hoehe(w[1],w[2]);p.update(lat=round(w[1],6),lon=round(w[2],6),z=round(h));neu.append(p)
            if w[0] is not None:mitz.append((alt[w[0]]['z'],h))
    if 'punkte' in e:      # die gerade Linie zwischen zwei Wegpunkten liefe über einer Stufe durch die Luft: Zwischenpunkte am Fuß und an der Kante, wo das Gelände mehr als 15 m abweicht
        w2=[neu[0]]
        for p,q in zip(neu,neu[1:]):
            t=np.linspace(0,1,25);hz=np.array([hoehe(p['lat']+(q['lat']-p['lat'])*x,p['lon']+(q['lon']-p['lon'])*x) for x in t]);ix=[0,24]
            for _ in range(5):
                d=np.abs(hz-np.interp(t,t[ix],hz[ix]));k=int(d.argmax())
                if d[k]<15:break
                ix=sorted(ix+[k])
            for k in ix[1:-1]:w2.append(dict(name='Zwischenpunkt',genau='geschätzt',lat=round(p['lat']+(q['lat']-p['lat'])*t[k],6),lon=round(p['lon']+(q['lon']-p['lon'])*t[k],6),z=round(hz[k])))
            w2.append(q)
        neu=w2
    r['wegpunkte']=neu;mitz=sorted(mitz+[tuple(x) for x in e.get('hoehen',[])]);a_=np.array(mitz);a_[:,1]=np.maximum.accumulate(a_[:,1]);zs=lambda v:int(round(float(np.interp(v,a_[:,0],a_[:,1]))))
    for a,(v,b) in zip(r['abschnitte'],zalt):a['von_z'],a['bis_z']=zs(v),zs(b)
    r['abschnitte'][-1]['bis_z']=max(r['abschnitte'][-1]['bis_z'],neu[-1]['z']);t=' Lage und Höhen am 24.12.2026 auf das gebaute Gelände gesetzt.'
    if t not in r['offen']:r['offen']+=t
    print(r['name'][:28].ljust(28),[p['z'] for p in neu],'alt',[p['z'] for p in alt])
for o in D['orte']:
    if o['name'] in L.get('orte',{}):
        o.setdefault('lage_recherche',[o['lat'],o['lon'],o['z']]);o['lat'],o['lon']=L['orte'][o['name']]
        if o['art']!='gipfel' or o['name']!='Gipfel Jebel Rum':o['z']=round(hoehe(o['lat'],o['lon']))
    if o['name'] in L.get('orte_art',{}):o['art']=L['orte_art'][o['name']]
    print(o['name'],o['z'],round(hoehe(o['lat'],o['lon'])))
json.dump(D,open(f,'w',encoding='utf8'),ensure_ascii=False,indent=1)

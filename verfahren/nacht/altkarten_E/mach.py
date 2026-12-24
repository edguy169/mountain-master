import sys,json,copy,math,numpy as np
sys.argv=[sys.argv[0]]+sys.argv[1:]
import korr as Q
from korr import *
S=RN.Karte(nr);D=vor();lp=json.load(open('/tmp/lp_%s.json'%{'06':'06_eiger_moench_jungfrau','303':'06_bluemlisalp','33':'33_ecrins'}[k]))[0]
NICHT=('Mutthornhütte','Nässijoch','Baltschiederjoch','Hollandiahütte')
from pyproj import Transformer
rueck=Transformer.from_crs(S.K['epsg'],4326,always_xy=True)
def zpt(la,lo):x,y,z,f,g=hoehe(S,la,lo);z=np.asarray(z);return float(z[z.shape[0]//2,z.shape[1]//2])
def grat(gi,ziel_z,b0,b1,rmax=900):
    """höchster Punkt je Kreis um den Gipfel zwischen zwei Himmelsrichtungen, erster Kreis unter ziel_z"""
    x,y=S.lokal(*gi);Z,f,g=S.gelaende(x-rmax,y-rmax,x+rmax,y+rmax)[:3];n=Z.shape[0];r=2*rmax/n;c=n//2
    for R in range(20,rmax-20,10):
        P=[(Z[int(c-R/r*math.cos(math.radians(b))),int(c+R/r*math.sin(math.radians(b)))],b) for b in range(b0,b1+1,2)];z,b=max(P)
        if z<=ziel_z:
            u=S.K['ursprung'];X=u[0]+x+R*math.sin(math.radians(b));Y=u[1]-(y-R*math.cos(math.radians(b)));lo,la=rueck.transform(X,Y);return [round(la,5),round(lo,5),round(float(z))]
neu={}
for o in lp['orte']:
    if o['urteil'] in('FALSCH','PRÜFEN') and not any(o['ort'].startswith(n) for n in NICHT):
        z=zpt(*o['dort']);neu[stamm(o['ort'])]=(o['dort'][0],o['dort'][1],o['z'] if abs(z-o['z'])<=15 else round(z),o)
A=[]
def setz(r,p,la,lo,z,grund):
    if abs(p['lat']-la)<3e-5 and abs(p['lon']-lo)<3e-5:return
    alt=p['z'];i=r['wegpunkte'].index(p)
    if z!=alt:
        for a in r['abschnitte']:
            for q in('von_z','bis_z'):
                if a.get(q)==alt:a[q]=z
    A.append(dict(route=r['id'],name=r['name'],punkt=p['name'],i=i,alt=[p['lat'],p['lon'],alt],neu=[la,lo,z],grund=grund));p.update(lat=la,lon=lo,z=z)
for d in D:
    for r in d['routen']:
        for p in r['wegpunkte']:
            q=neu.get(stamm(p['name']))
            if q and math.hypot((p['lat']-q[0])*111200,(p['lon']-q[1])*76800)<4000:setz(r,p,q[0],q[1],q[2],'Landkarte (OpenStreetMap)')
        n=r['name']
        if n.startswith('Von der Geltenhütte über den Col du Brochet'):
            W=r['wegpunkte'];g=(W[-1]['lat'],W[-1]['lon'])
            for i,z,b0,b1 in((4,3080,195,235),(5,3200,170,225)):q=grat(g,z,b0,b1);setz(r,W[i],*q,'Südgrat nach den Höhen')
        if 'Jungfrau' in str(d.get('name','')) or 'JUNGFRAU' in str(d['ziel']):
            for p in r['wegpunkte']:
                if p['name']=='Beginn Firngrat':q=grat((46.5368,7.9626),4050,90,175);setz(r,p,*q,'Südostgrat nach den Höhen')
json.dump(D,open('/root/nacht/altk/re_%s_neu.json'%k,'w'),ensure_ascii=False);json.dump([A,{a:b[:3] for a,b in neu.items()}],open('/root/nacht/altk/aend_%s.json'%k,'w'),ensure_ascii=False,indent=0)
print(len(A),'Punkte in',len({a['route'] for a in A}),'Routen')
for a in A:
    if a['grund'][:3]!='Lan' or 'Rottals' in a['punkt'] or 'Wetters' in a['punkt'] or 'Brochet' in a['punkt']:print(a)
if '--lauf' in sys.argv:
    alt=vor();sf=S.O+'recherche_stand.json';json.dump({r['id']:RN.kennzahlen(r) for d in alt for r in d['routen'] if r['id'] in {x['id'] for x in S.routen}},open(sf,'w'),ensure_ascii=False,indent=0,sort_keys=True)
    # Orte zuerst
    from pruefen import Daten
    O=json.load(open(S.O+'orte.json'));n=0
    for e in O:
        q=neu.get(stamm(e['name']))
        if e['art']!='gipfel' and q:
            x,y,z,f,g=hoehe(S,q[0],q[1]);z=np.asarray(z);f=np.asarray(f);c=z.shape[0]//2
            if math.hypot(x-e['x'],y-e['y'])<4000 and f[c,c]>=0:e.update(x=round(x,1),y=round(y,1),z=q[2],hoehe_echt=q[2],hoehe_modell=round(float(z[c,c])),feld=int(f[c,c]),herkunft='belegt');n+=1
    json.dump(O,open(S.O+'orte.json','w'),ensure_ascii=False);print('Orte versetzt',n)
    neuD=json.load(open('/root/nacht/altk/re_%s_neu.json'%k));RN.recherche=lambda nr,stand=None:neuD
    sys.exit(RN.lauf(nr,'--probe' in sys.argv))

"""Prüft, was die beiden Prüfprogramme nicht merken (Nachtrag vom 24.12.2026): python3 seiten.py ORDNER NN
1. Himmelsrichtung im Namen der Route und der Abschnitte gegen die Seite, auf der die Felder vom Gipfel aus liegen, bei Wänden auch gegen die Richtung, in die der Hang schaut.
2. Lage jeder Hütte gegen OpenStreetMap."""
import sys,os,json,re,math,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import packung as PK
from laden import arbeit
O=sys.argv[1].rstrip('/')+'/';A=arbeit(int(sys.argv[2]));fj=json.load(open(O+'felder.json'));b=PK.felder_roh(O);F={c['name']:np.frombuffer(b,'<'+c['typ'],fj['n'],c['von']) for c in fj['spalten']};R=json.load(open(O+'routen.json'))
RI={'nord':0,'nordnordost':22,'nordost':45,'ostnordost':67,'ost':90,'ostsüdost':112,'südost':135,'südsüdost':157,'süd':180,'südsüdwest':202,'südwest':225,'westsüdwest':247,'west':270,'westnordwest':292,'nordwest':315,'nordnordwest':337}
KU={'nnw':337,'nne':22,'nno':22,'wnw':292,'wsw':247,'ssw':202,'sso':157,'nw':315,'sw':225,'so':135,'no':45}
def richt(t):
    t=t.lower();aus=[]
    for m in re.finditer(r'\b((?:nord|süd|ost|west|-)+)[ -]?(wand|grat|flanke|pfeiler|sporn|seite|couloir|rippe|westrippe|eiswand|rinne|westwand|diagonale)',t):
        k=m.group(1).replace('-','')
        if k in RI:aus.append((RI[k],m.group(2),m.group(0)))
    for m in re.finditer(r'\b(nnw|nne|nno|wnw|wsw|ssw|sso|nw|sw|so|no)-(wand|grat|flanke|rippe)',t):aus.append((KU[m.group(1)],m.group(2),m.group(0)))
    return aus
du=lambda a,b:abs((a-b+180)%360-180);n=0
for r in R:
    k=np.array(r['felder'],int)
    if len(k)<4:continue
    w=richt(r['name'])
    if not w:continue
    x,y,z=[F[c][k].astype(float) for c in 'xyz'];g=r['wegpunkte'][-1];ob=np.flatnonzero(z>=g['z']-600)
    if len(ob)<3:ob=np.arange(len(k)//2,len(k))
    d=np.hypot(x[ob]-g['x'],y[ob]-g['y']);ob=ob[d>40] if (d>40).sum()>=2 else ob;vx,vy=x[ob].mean()-g['x'],-(y[ob].mean()-g['y']);az=math.degrees(math.atan2(vx,vy))%360
    a=np.radians(F['richtung'][k[ob]].astype(float)*2);ha=math.degrees(math.atan2(np.sin(a).mean(),np.cos(a).mean()))%360
    ab=min(du(az,q[0]) for q in w);hb=min(du(ha,q[0]) for q in w);wand='grat' not in w[0][1] and 'rippe' not in w[0][1]
    s_=(ab>50 and (not wand or hb>45)) or (wand and hb>75) or ab>80
    n+=1
    if s_ or '-v' in sys.argv:print('%s %-24s | %-60s | soll %s | liegt vom Gipfel aus %3.0f, Hang schaut %3.0f'%('!!' if s_ else '  ',r['ziel'].split('ALPS_')[-1].split('|')[-1][:24],r['name'][:60],sorted({q[0] for q in w}),az,ha))
print('Routen mit Himmelsrichtung',n)
# Hütten
T=json.load(open(O+'massiv.json'));from pyproj import Transformer
P=Transformer.from_crs(4326,T['epsg'],always_xy=True);osm=json.load(open(A+'osm.json'))['punkte'];hu=[]
for p in osm:
    if p.get('tourism') in('alpine_hut','wilderness_hut','hotel','restaurant','hostel','guest_house') or p.get('amenity') in('shelter','restaurant') or p.get('aerialway')=='station' or re.search('ütte|Rifugio|Biv|Biwak|Cabane|Capanna|Refuge',p.get('name','')):
        E_,N_=P.transform(p['lo'],p['la']);hu.append((p.get('name','?'),E_-T['ursprung'][0],T['ursprung'][1]-N_))
seh={}
for q in [dict(name=o['name'],x=o['x'],y=o['y']) for o in json.load(open(O+'orte.json')) if o['art'] in ('huette','biwak','ort')]+[w for r in R for w in r.get('wegpunkte',[]) if re.search('ütte|Rifugio|Biv|Biwak|Cabane|Capanna|Refuge|Bergstation|station|Hohsaas|Längflue|allalin|Fluhalp',w['name'] or '')]:
    key=(q['name'],round(q['x'],-1),round(q['y'],-1))
    if key in seh:continue
    seh[key]=1;c=sorted((math.hypot(h[1]-q['x'],h[2]-q['y']),h[0]) for h in hu)[:2];print('Hütte %-50s nächste laut Karte: %s'%(q['name'][:50],', '.join('%s %d m'%(h[1],h[0]) for h in c)))

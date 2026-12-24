"""Nachtrag 24.12.2026: Liegt jede Route auf der Bergseite, die ihr Name nennt, und steht jede Hütte an ihrem Platz? Liest die fertige Karte.   python3 seiten.py NN
Wand, Pfeiler, Kante: Himmelsrichtung der steilen Felder (ab 50 Grad) gegen die Richtung im Namen. Grat und Flanke: Lage der letzten 500 m vom Gipfel aus.
Dieselbe Frage geht an die Recherche (Lage der unteren Wegpunkte vom Gipfel aus). Hütten, Pässe und Bahnen: gegen OpenStreetMap."""
import os,sys,json,re,math,glob,difflib,numpy as np,xml.etree.ElementTree as ET
H=os.path.dirname(os.path.abspath(__file__));sys.path.append(os.path.join(H,'..','..'))
import pruefen as P
sys.path.insert(0,H)
R_={'nordost':45,'südost':135,'südwest':225,'nordwest':315,'nord':0,'ost':90,'süd':180,'west':270}
def seite(t):
    m=re.search(r'(nordost|südost|südwest|nordwest|nord|ost|süd|west)(wand|kante|flanke|grat|pfeiler|sporn|seite|schlucht|ecke)',t.lower());return (R_[m[1]],m[0]) if m else None
def diff(a,b):return abs((a-b+180)%360-180)
def m(a,b):return math.hypot((a[0]-b[0])*111200,(a[1]-b[1])*111200*math.cos(math.radians(a[0])))
def peil(a,b):return math.degrees(math.atan2((b[1]-a[1])*math.cos(math.radians(a[0])),b[0]-a[0]))%360      # Richtung von a nach b
def karte():
    """Hütten, Pässe, Bahnen und Gipfel mit Namen aus den aufgehobenen Kacheln, auch wenn sie als Gebäude gezeichnet sind"""
    o={}
    for f in glob.glob(os.path.expanduser('~/mm_daten/osm_kacheln/*')):
        if f.endswith('.zuviel'):continue
        R=ET.fromstring(open(f,'rb').read());N={e.get('id'):(float(e.get('lat')),float(e.get('lon'))) for e in R if e.tag=='node' and e.get('lat')}
        for e in R:
            if e.tag not in('node','way'):continue
            t={k.get('k'):k.get('v') for k in e.findall('tag')}
            if not t.get('name') or t.get('highway') or not(t.get('tourism') in('alpine_hut','wilderness_hut') or t.get('aerialway')=='station' or t.get('natural') in('saddle','peak','water') or t.get('mountain_pass') or (t.get('building') and re.search('Rifugio|Bivacco|Hütte',t['name']))):continue
            q=[N[e.get('id')]] if e.tag=='node' else [N[n.get('ref')] for n in e.findall('nd') if n.get('ref') in N]
            if q:o[e.tag+e.get('id')]=(t['name'],float(np.mean([p[0] for p in q])),float(np.mean([p[1] for p in q])))
    return list(o.values())
def main(nr):
    D=P.Daten(nr);F=D.F;import laden;K=laden.konfig(nr);L=laden.recherche(nr);neu={r['id']:(d,r) for d in L for r in d['routen']};alt={};ao={}
    for f in glob.glob(os.path.join(H,'..','..','..','recherche',K.get('recherche','massiv_%02d'%nr),'*.json')):
        d=json.load(open(f))
        for r in d.get('routen',[]):alt[r['id']]=(d,r)
        for o in d.get('orte',[]):ao.setdefault(o['name'],o)
    falsch=weit=n=0;schlecht=[]
    for r in D.routen:
        i=r['id'];n+=1;r0,r1=alt[i][1],neu[i][1];w=max(min(m((q['lat'],q['lon']),(p['lat'],p['lon'])) for q in r1['wegpunkte']) for p in r0['wegpunkte']);weit+=w>100;s=seite(r['name'])
        if not r.get('felder') or s is None:continue
        k=np.array(r['felder']);z=r['linie'][-1]
        if re.search('grat|flanke|seite',s[1]):
            d=np.hypot(F['x'][k]-z[0],F['y'][k]-z[1]);q=k[(d<500)&(d>40)];a=np.arctan2(F['x'][q]-z[0],z[1]-F['y'][q]);g=np.ones(len(q));soll=75
        else:q=k[F['steil'][k]>=50];a=F['richtung'][q]*2.*math.pi/180;g=F['steil'][q].astype(float);soll=60 if 'wand' in s[1] else 90
        if not len(q):continue
        ri=math.degrees(math.atan2((np.sin(a)*g).sum(),(np.cos(a)*g).sum()))%360;gp=next((o['lat'],o['lon']) for o in sorted(({'lat':g_['lat'],'lon':g_['lon']} for g_ in [r1['wegpunkte'][-1]]),key=str));W=[p for p in r0['wegpunkte'][1:-1] if m((p['lat'],p['lon']),gp)<1500] or r0['wegpunkte'][:1];b=[math.radians(peil(gp,(p['lat'],p['lon']))) for p in W];ra=math.degrees(math.atan2(np.sin(b).sum(),np.cos(b).sum()))%360
        fa=diff(ra,s[0])>60;falsch+=fa;gut=diff(ri,s[0])<=soll;print('%-3s %-16s Karte %3d Grad  Recherche %3d Grad %s  %s'%('ok' if gut else '!!',s[1],ri,ra,'(falsche Seite)' if fa else '',r['name'][:90]))
        if not gut:schlecht.append(r['name'])
    print('Routen',n,'| falsche Bergseite: Recherche',falsch,'Karte',len(schlecht),schlecht,'| über 100 m berichtigt',weit)
    O=karte();norm=lambda t:set(re.findall(r'[a-zà-ù]{4,}',t.lower()))-{'rifugio','bivacco','hütte','forcella','passo','capanna','ruine','monte','cima','ehemaliges','della','delle','degli','dell'}
    def passt(a,b):return any(x==y or difflib.SequenceMatcher(None,x,y).ratio()>.88 for x in a for y in b)
    ber=0
    for nm,o in ao.items():
        z=next((q for d in L for q in d['orte'] if q['name']==nm),None)
        if z is None or o['art']=='gipfel':continue
        v=m((o['lat'],o['lon']),(z['lat'],z['lon']));ber+=v>100;c=min(((m((z['lat'],z['lon']),(b,l)),t) for t,b,l in O if passt(norm(nm),norm(t))),default=None)
        print('ORT %-7s %-45s berichtigt um %5d m, Landkarte %s'%(o['art'],nm[:45],v,'%d m (%s)'%c if c and c[0]<3000 else 'kennt ihn nicht'))
    print('Orte über 100 m berichtigt',ber)
if __name__=='__main__':main(int(sys.argv[1]))

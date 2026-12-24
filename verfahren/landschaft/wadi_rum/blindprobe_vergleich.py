"""Vergleicht die Linien der Blindprobe (recherche/massiv_06/blindprobe.json, vor der Recherche gespeichert) mit den echten Routen: python3 verfahren/blindprobe_vergleich.py 6
Gefunden gilt eine echte Route, wenn weniger als 30 % der Felder einer gesuchten Linie anders sind (Konzept, Blindprobe). Die Linien beginnen erst am Fuß des Bergs, die echten Routen
an der Hütte, verglichen wird deshalb die gesuchte Linie mit der ganzen echten Route. Die Feldnummern von damals gelten nicht mehr, jedes Feld der Linie wird über seinen Ort gefunden.
Dazu steht, wie viele es sind, wenn eine Linie bis 60 m daneben noch als derselbe Weg zählt."""
import sys,os,json,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from scipy.spatial import cKDTree
from pruefen import Daten
from pyproj import Transformer
nr=int(sys.argv[1]);D=Daten(nr);O=D.O;K=D.kopf;T=Transformer.from_crs(4326,K['epsg'],always_xy=True);F=D.F;B=json.load(open(os.path.join(H,'..','..','..','recherche','massiv_%02d'%nr,'blindprobe.json'),encoding='utf8'))
xyz=np.stack([F['x'],F['y'],F['z']],1).astype('f8');baum=cKDTree(xyz);Z=json.load(open(os.path.join(H,'konfig','massiv_%02d.json'%nr),encoding='utf8'));ziel={g['name']:g['id'] for g in Z['gipfel']}
def ort(p):X,Y=T.transform(p['lon'],p['lat']);return X-K['ursprung'][0],K['ursprung'][1]-Y,p['z']
R={};[R.setdefault(r['ziel'],[]).append(r) for r in D.routen if r['felder']];leicht={r['folgt'] for r in D.routen if r.get('folgt')}
aus=[];ges=[0,0,0,0,0];dF=[];dE=[]
for b in B['berge']:
    zi=ziel.get(b['berg']) or next((v for k,v in ziel.items() if b['berg'] in k or k in b['berg']),None);ro=R.get(zi,[]);tr={}
    for l in b['linien']:
        p=np.array([ort(q) for q in l['wegpunkte']]);f=baum.query(p)[1]
        for r in ro:
            k=np.array(r['felder']);anders=1-np.isin(f,k).mean();nah=1-(cKDTree(xyz[k]).query(p)[0]<=60).mean();a=tr.get(r['id'],(1,1,None));tr[r['id']]=(min(a[0],anders),min(a[1],nah),l if nah<a[1] else a[2])
    fe=[r for r in ro if tr[r['id']][0]<.3];na=[r for r in ro if tr[r['id']][1]<.3];no=[r for r in ro if r['id'] in leicht]
    for r in na:
        l=tr[r['id']][2];zmin=l['einstieg_z'];k=[q for q in r['felder'] if F['z'][q]>=zmin-20]
        if k:dF.append(l['schwerste_stelle_fels']-int(F['fels'][k].max()));dE.append(l['schwerste_stelle_eis']-int(F['eis'][k].max()))
    aus.append(dict(berg=b['berg'],linien=len(b['linien']),echte=len(ro),gefunden=[r['name'] for r in fe],nah=[r['name'] for r in na],normalweg=bool(no) and any(r in na for r in no)))
    for i,v in enumerate((len(b['linien']),len(ro),len(fe),len(na),int(bool(no) and any(r in na for r in no)))):ges[i]+=v
    print('| %s | %d | %d | %d | %d | %s |'%(b['berg'],len(b['linien']),len(ro),len(fe),len(na),'ja' if aus[-1]['normalweg'] else 'nein'))
print('| zusammen | %d | %d | %d | %d | %d von %d |'%(*ges,len(aus)));dF=np.array(dF);dE=np.array(dE);print('Schwierigkeit geschätzt minus echt, Fels:',np.bincount(dF+8)[:17].tolist() if len(dF) else '','höchstens 1 daneben %.0f %%'%(100*(abs(dF)<=1).mean()),'Eis höchstens 1 daneben %.0f %%'%(100*(abs(dE)<=1).mean()))
json.dump(aus,open(os.path.join(H,'..','..','..','recherche','massiv_%02d'%nr,'blindprobe_vergleich.json'),'w',encoding='utf8'),ensure_ascii=False,indent=1)

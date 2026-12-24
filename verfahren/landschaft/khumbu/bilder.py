"""Die drei Bilder einer Karte: python3 bilder.py NN ZIEL NAME "Route Übersicht" "Berg" GRAD_VON WAND_ENTF "Route Wand" ["Wandname für von vorn"]
Schreibt ~/mm_arbeit/NN/bilder.json für fotos.py: Übersicht mit einer Route, die wichtigste Wand in 3D aus der Himmelsrichtung GRAD_VON, die Wand von vorn mit Route."""
import sys,os,json,math,subprocess
from laden import konfig,arbeit,H
nr=int(sys.argv[1]);ziel,name,ru,berg,az,ent,rw=sys.argv[2],sys.argv[3],sys.argv[4],sys.argv[5],float(sys.argv[6]),float(sys.argv[7]),sys.argv[8];wn=sys.argv[9] if len(sys.argv)>9 else ''
O=os.path.join(H,'..','..','..','massive',konfig(nr)['ordner'])+'/';g=next(o for o in json.load(open(O+'orte.json')) if o['art']=='gipfel' and o['name']==berg);K=json.load(open(O+'massiv.json'));r=next(r for r in json.load(open(O+'routen.json')) if ru in r['name'] and r['linie'])
def blick(z,a,e,h):a=math.radians(a);return 'MM.blick(%f,%f,%f,%f,%f,%f)'%(z[0]+math.sin(a)*e,z[2]+h,z[1]-math.cos(a)*e,z[0],z[2],z[1])
m=r['linie'][len(r['linie'])*2//3];W=K['waende']
# Wand von vorn: die mit den meisten Feldern der Route, wenn kein Name angegeben ist
sys.path.append(os.path.join(H,'..','..'));from pruefen import Daten
import numpy as np
D=Daten(nr);R=next(r for r in D.routen if rw in r['name'] and r['felder']);wa=D.F['wand'][np.array(R['felder'])];z_=np.bincount(wa[wa>0]) if (wa>0).any() else np.zeros(1);kz=[K['wandnetze'][q-1] for q in np.argsort(-z_) if q>0 and z_[q]>0];li=[w['wand'] for w in W];i=next((i for i,w in enumerate(W) if wn and w['name']==wn),next((li.index(k) for k in kz if k in li),0));print('Wand von vorn',W[i]['name'],'Felder der Route darin',int(z_.max()))
json.dump([dict(name='Uebersicht_%s_v1'%name,js="MM.zustand(2);MM.route(%s);%s"%(json.dumps(ru),blick(m,az,ent*2.2,ent*1.1))),dict(name='%s_3D_v1'%name,js="MM.zustand(0);MM.route('---');%s"%blick([g['x'],g['y'],g['z']-ent*.15],az,ent,ent*.22)),dict(name='%s_von_vorn_Route_v1'%name,js="MM.zustand(2);MM.route(%s);%s"%(json.dumps(rw),'MM.wandAuf(%d)'%i))],open(arbeit(nr)+'bilder.json','w'),ensure_ascii=False)
subprocess.run([sys.executable,os.path.join(H,'fotos.py'),str(nr),ziel,arbeit(nr)+'bilder.json'])

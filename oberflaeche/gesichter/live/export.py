"""Packt den freien Grundkopf (MakeHuman, CC0) und alle benutzten Formregler klein für die Ansicht im Browser"""
import sys,json,struct,gzip;sys.path.insert(0,'/home/claude/kopf');sys.path.insert(0,'/home/claude/mountain-master/verfahren/spiel')
import numpy as np
import types
sys.modules.setdefault('bpy',types.ModuleType('bpy')) if '--ohne' in sys.argv else None
from wuerfel import *
from mhk import lade,ziel,kopf
from leute import P as LEUTE,MIENE,E_
L=['DEUTSCH','ENGLISCH','JAPANISCH','SHERPA','INDISCH','SUEDTIROL','FRANZOESISCH','POLNISCH']
from gesichter import aussehen
import namen
listen=sorted(json.load(open('/home/claude/mountain-master/daten/namen.json')).get('listen',{})) or L
R=set();proben=[]
for l in listen:
    for z in range(60):
        try:a=aussehen(z,1963-20-z%50,1963+(z%6)*10-(z%6==0)*0,l,bool(z%4==0));p=bau(a);R|={k for k,v in p['form'].items() if abs(v)>1e-4};proben.append(p) if z<6 else None
        except Exception as e:print(l,z,repr(e)[:90]);break
for q in LEUTE.values():R|=set(q['form'])
for m in MIENE.values():R|={E_+k for k in m}
import os
for r_ in('caucasian','african','asian'):
    for g_ in('male','female'):
        for a_ in('baby','child'):R.add(f'macrodetails/{r_}-{g_}-{a_}')
for g_ in('male','female'):
    for a_ in('baby','child'):
        for w_ in('averageweight','minweight'):R.add(f'macrodetails/universal-{g_}-{a_}-averagemuscle-{w_}')
R|={'head/head-age-incr','cheek/l-cheek-trans-down','cheek/r-cheek-trans-down','cheek/l-cheek-inner-decr','cheek/r-cheek-inner-decr','eyes/l-eye-bag-height-incr','eyes/r-eye-bag-height-incr','eyes/l-eye-height2-decr','eyes/r-eye-height2-decr','nose/nose-scale-vert-incr','mouth/mouth-upperlip-volume-decr'}
R=sorted(R);print(len(R),'Regler',len(proben),'Proben')
V,F=lade();nehm=set()
for p in proben+list(LEUTE.values()):
    v,_=kopf(p['form']);v=B(v);hz=np.mean([v[np.unique(np.concatenate([np.array(x) for x in F[f'helper-{k}-eye']]))].mean(0) for k in'lr'],axis=0)[2]
    for i,f in enumerate(F['body']):
        if i not in nehm and v[f][:,2].mean()>hz-2.62 and abs(v[f][:,0]).max()<3.2:nehm.add(i)
fl={'body':[F['body'][i] for i in sorted(nehm)]}
for k in('helper-l-eye','helper-r-eye','helper-l-eyelashes-1','helper-l-eyelashes-2','helper-r-eyelashes-1','helper-r-eyelashes-2','helper-upper-teeth','helper-lower-teeth'):fl[k]=F[k]
idx=sorted({i for q in fl.values() for f in q for i in f});q={a:b for b,a in enumerate(idx)};print(len(idx),'Punkte',len(fl['body']),'Flächen')
blob=b'';kopfz={'n':len(idx),'punkte':{str(k):q[k] for k in(343,455,523,491,7129)},'flaechen':{},'regler':{}}
def ab(a):
    global blob
    o=len(blob);blob+=a.tobytes();blob+=b'\0'*(-len(blob)%4);return o
kopfz['v']=ab(B(V[idx]).astype('<f4'))
for k,f in fl.items():
    a=np.array([[q[i] for i in (x if len(x)==4 else x+[x[-1]])] for x in f],'<u2');kopfz['flaechen'][k]=[ab(a),len(a)]
for n in R:
    i,d=ziel(n);m=np.array([x in q for x in i],bool);i=i[m];d=B(d[m]) if m.any() else np.zeros((0,3));g=(abs(d)>2e-4).any(1);i=i[g];d=d[g]
    s=max(1e-9,abs(d).max() if len(d) else 1);kopfz['regler'][n]=[ab(np.array([q[x] for x in i],'<u2')),len(i),float(s),ab(np.round(d/s*32767).astype('<i2'))]
j=json.dumps(kopfz,separators=(',',':')).encode();j+=b' '*(-len(j)%4);roh=struct.pack('<I',len(j))+j+blob;open('kopf.bin.gz','wb').write(gzip.compress(roh,9));print(len(roh)//1024,'KB roh',len(gzip.compress(roh,9))//1024,'KB gepackt')
# Vergleichsleute
def kind(p,alter,rasse='caucasian',ges='male'):
    q=copy.deepcopy(p);t=min(1,max(0,(alter-1)/10)) if alter<11 else 1;j=max(0,(alter-11)/9) if alter>11 else 0;w={}
    for k,v in q['form'].items():
        if not k.startswith('macro'):w[k]=v*(.25+.75*j)*(0 if k.startswith(('eyebrows/eyebrows-trans','chin/chin-bones','neck/')) and j<.4 else 1)
    for n,g in(('baby',1-t),('child',t*(1-j)),('young',t*j)):
        if g>0:w[f'macrodetails/{rasse}-{ges}-{n}']=g;w[f'macrodetails/universal-{ges}-{n}-averagemuscle-averageweight']=g
    q['form']=w;q['falten']=.1;q['kind']=1-j;return q
from baukasten import p_
aus={'toni':mit(LEUTE['toni'],'laechelt'),'ray':mit(LEUTE['ray'],'ruhig'),'anna':mit(LEUTE['anna'],'ruhig'),'sepp':mit(LEUTE['sepp'],'laechelt'),'pasang':mit(LEUTE['pasang'],'ruhig')}
for g,f,b in((0,0,0),(1,1,3),(2,2,4),(3,3,1)):aus[f'bk{g}{f}{b}']=p_(g,f,b)
for a_ in(4,7,10,13,16):aus[f'k{a_}']=mit(kind(dict(LEUTE['toni'],haar=.46,seiten=.4,kragen='roll',bart=0),a_),'laechelt')
for a_ in(5,9,14):aus[f'm{a_}']=mit(kind(LEUTE['anna'],a_,'caucasian','female'),'laechelt')
json.dump(aus,open('leute.json','w'),default=float);print(list(aus))

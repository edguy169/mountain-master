"""Baut gesichter_beispiel.json: die 30 Gesichter je Herkunft und Geschlecht aus daten/gesichter_auswahl.json als Formregler für den Zeichner.
Nur Beispielwerte für die Seiten (S6). Fällt weg, sobald S2.4 die Angaben für den Zeichner im Kern rechnet.
Aufruf: python3 spiel/kern/Seiten/Beispiel/gesichter_bauen.py"""
import sys,os,json,gzip,types
H=os.path.dirname(os.path.abspath(__file__));R=os.path.abspath(os.path.join(H,'..','..','..','..'))
for n in('belichte','druck'):sys.modules[n]=types.ModuleType(n)      # Blender und PIL werden hier nicht gebraucht
sys.modules['druck'].zeit=None
sys.path[:0]=[R+'/verfahren/spiel',R+'/oberflaeche/gesichter']
from gesichter import form,G
from leute import mk,MIENE,E_
from wuerfel import HAUT,TON,KL
z=gzip.open(R+'/oberflaeche/gesichter/live/kopf.bin.gz').read();RN=list(json.loads(z[4:4+int.from_bytes(z[:4],'little')])['regler']);RI={n:i for i,n in enumerate(RN)}
A=json.load(open(R+'/daten/gesichter_auswahl.json',encoding='utf8'))['gesichter'];GE={}
for t in G['typen']:
    for fr in(0,1):
        L=[]
        for q in A[f'{t}{fr}']:
            f=mk('female' if fr else 'male',G['typen'][t]['kopf'],alt=0,mager=q['mager'])
            for k,v in form(q['seed'],bool(fr)).items():f[k]=f.get(k,0)+v
            for l in'lr':
                for n in(2,3):f[f'eyes/{l}-eye-height{n}-incr']=.6 if fr else .38
            L.append([x for k,v in f.items() if abs(v)>.01 and k in RI for x in(RI[k],round(v,2))])
        GE[f'{t}{fr}']=L
D=dict(regler=RN,typen={t:dict(haut=HAUT[Y['haut']],ton=TON[Y['haut']],kraus=Y.get('haar')=='kraus') for t,Y in G['typen'].items()},jacken=KL,miene={m:{E_+k:v for k,v in w.items()} for m,w in MIENE.items()},gesichter=GE)
json.dump(D,open(H+'/gesichter_beispiel.json','w'),separators=(',',':'));print(os.path.getsize(H+'/gesichter_beispiel.json')//1024,'KB',{k:len(v) for k,v in GE.items()})

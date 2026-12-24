"""Liegt jede Route auf der Seite, die ihr Name nennt? python3 seiten.py NN   (Nachtrag vom 24.12.2026 in AUFTRAG_GRUNDSPIEL_KARTEN.md)
Himmelsrichtung im Namen (Nordwand, Südwestgrat ...) gegen die Richtung der gebauten Linie vom Gipfel aus, gemessen im oberen Teil der Route (bis 1.500 m unter dem Gipfel).
Mehr als 60 Grad Unterschied wird gemeldet. Der Rest wird am Bild angesehen."""
import sys,json,os,re,math,numpy as np
from laden import konfig,H
W={'nordnordost':22,'nordnordwest':338,'südsüdost':157,'südsüdwest':202,'westnordwest':292,'westsüdwest':247,'ostnordost':67,'ostsüdost':112,'nordost':45,'nordwest':315,'südost':135,'südwest':225,'nord':0,'süd':180,'ost':90,'west':270}
def richtungen(n):
    o=[];s=n.lower()
    for m in re.finditer(r'\b(%s)(?=(lich|seite|wand|grat|flanke|pfeiler|sporn|rippe|säule|kante|schulter|gipfel|westl)?)'%'|'.join(sorted(W,key=len,reverse=True)),s):
        r=s[m.end():]
        if r.startswith(('gipfel','sattel','col')):continue
        if re.match(r'(seite|wand|grat|flanke|pfeiler|sporn|rippe|säule|kante|couloir|rinne|schulter)',r):o.append(W[m.group(1)])
    return o
def lauf(nr):
    K=konfig(nr);O=os.path.join(H,'..','..','..','massive',K['ordner'])+'/';R=json.load(open(O+'routen.json'));orte=json.load(open(O+'orte.json'));G={g['id']:next(o for o in orte if o['name']==g['name'] and o['art']=='gipfel') for g in K['gipfel']};n=f=0
    for r in R:
        if r.get('folgt') or not r.get('linie'):continue
        t=richtungen(r['name'])
        if not t:continue
        L=np.array(r['linie'],float);g=G[r['ziel']];e=L[-1] if r.get('art')!='ATTEMPT' and np.hypot(L[-1][0]-g['x'],L[-1][1]-g['y'])<2500 else np.array([g['x'],g['y'],g['z']]);q=L[(L[:,2]>e[2]-1500)&(np.hypot(L[:,0]-e[0],L[:,1]-e[1])>120)]
        if not len(q):q=L[:max(1,len(L)//2)]
        w=np.arctan2(q[:,0]-e[0],-(q[:,1]-e[1]));a=np.degrees(np.arctan2(np.sin(w).mean(),np.cos(w).mean()))%360;d=min(abs((a-x+180)%360-180) for x in t);n+=1
        if d>60:f+=1;print('  Seite?',r['id'][-40:],'|',r['name'][:60],'| Name',t,'Linie %.0f Grad'%a)
    print('Routen mit Himmelsrichtung im Namen',n,'davon auf anderer Seite',f)
if __name__=='__main__':lauf(int(sys.argv[1]))

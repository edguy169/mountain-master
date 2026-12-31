"""Kalkwände der Dolomiten: gebankter grauer Fels mit Bändern und guten Griffen, gelbe glatte und überhängende Zonen, tiefe Kamine. Aufgerufen von bau.py (statistik), wenn die Konfig "dolomit" hat.
Die Bankung läuft waagerecht durch die ganze Wand (alle rund 25 m Höhe wechselt sie), anders als die senkrechten Risse im Granit. Alles hier ist geschätzt, echte Routen gehen vor."""
import os,json,numpy as np
H=os.path.dirname(os.path.abspath(__file__))
def griffe(stm,stl,bank,riss,tief,relief):
    """stm mittlere, stl leichte Steilheit je Feld, bank und riss Rauschen 0 bis 1 (klein heißt gut), relief Streuung der Steilheit (gestuft oder glatt)"""
    v=.6*bank+.4*riss-np.clip((relief-4)/40,0,.2)
    g=np.where(stm<70,np.select([v<.3,v<.72],[2,3],4),np.where(stm<83,np.select([v<.2,v<.6,v<.86],[2,3,4],5),np.select([v<.12,v<.4,v<.68],[2,3,4],5)))
    g=np.where(stl<50,2,g);return np.where(tief,np.minimum(g,3),g).astype('u1')
def gelb(stm,relief,hoch):
    """gelb ist, was fast senkrecht und ohne Stufen ist, in Wänden ab 150 m. Dort bricht der Fels frisch aus: brüchig, glatt, keine Absätze"""
    return (stm>=84)&(relief<6)&(hoch>=150)
class Zonen:
    """Zonen von Hand (Konfig zonen): Dächer und gelbe Überhänge, die ein Höhenmodell von oben nicht zeigen kann. Lage als Meter entlang einer Wand aus lage.json und Höhe"""
    def __init__(s,K,lokal):
        s.Z=[]
        if not K.get('zonen'):return
        f=os.path.join(H,'..','konfig','lage_%s.json'%K['_schluessel']);f=f if os.path.exists(f) else os.path.join(H,'..',K['_alt']['lage']);L=json.load(open(f,encoding='utf8'))['waende']
        for z in K.get('zonen',[]):
            w=L[z['wand']];a=np.array(lokal(*w['links']));b=np.array(lokal(*w['rechts']));l=float(np.hypot(*(b-a)));e=(b-a)/l;s.Z.append((z,a,e,np.array([e[1],-e[0]]),float(w.get('tief',500))))      # y zeigt im lokalen Netz nach Süden
    def setzen(s,F,sl,blick):
        x,y,z=F['x'][sl],F['y'][sl],F['z'][sl]
        for q,a,e,d,t in s.Z:
            u=(x-a[0])*e[0]+(y-a[1])*e[1];v=(x-a[0])*d[0]+(y-a[1])*d[1];vorn=(blick[:,0]*d[0]+blick[:,1]*d[1])<-.5      # nur Felder, die zum Betrachter schauen
            m=(u>=q['s'][0])&(u<=q['s'][1])&(z>=q['z'][0])&(z<=q['z'][1])&(v>=0)&(v<=t)&vorn&(F['art'][sl]==2)&(F['steil'][sl]>=68)
            i=np.flatnonzero(m)+sl.start
            if not len(i):continue
            F['steil'][i]=np.maximum(F['steil'][i],q['steil']);F['steil_schwer'][i]=np.maximum(F['steil_schwer'][i],q['steil']);F['griffe'][i]=np.clip(F['griffe'][i],q['griffe'][0],q['griffe'][1]);F['fest'][i]=q.get('fest',2);F['gestein'][i]=q.get('gestein',1)
            F['baustein'][i]=17 if q['steil']>=95 else 16;F['lager'][i]=0;F['fels'][i]=np.where(F['griffe'][i]==5,10,np.clip(8+(F['griffe'][i]==4)-(F['griffe'][i]<=2),1,8))

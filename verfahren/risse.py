"""Risse einzelner Felder, die in der Konfig festgelegt sind (Schlüssel `risse`, je Eintrag Lage, Wert 1 gut bis 4 keine, Grund).
bau.py setzt sie am Ende jedes Neubaus. In der fertigen Karte: python3 verfahren/risse.py 09 (mit --probe nur zeigen). Höhen, Form und Schwierigkeit bleiben."""
import os,sys,json,numpy as np
def setzen(F,liste,lokal):
    """Je Eintrag das nächste Kletterfeld in einer Wand zur Lage, höchstens 15 m weit weg. Gibt (Eintrag, Feld, alt) zurück"""
    aus=[];ok=(F['fels']>=6)&(F['art']==2)&(F['wand']>0);P=[np.asarray(F[c],'f8') for c in 'xyz']
    for e in liste:
        x,y=lokal(e['lat'],e['lon']);d=np.where(ok,np.sqrt((P[0]-x)**2+(P[1]-y)**2+(P[2]-e['z'])**2),1e18);f=int(np.argmin(d))
        if d[f]>15:print('  Hinweis: kein Kletterfeld bei',e);continue
        aus.append((e,f,int(F['haken'][f])));F['haken'][f]=e['risse'];F['h_haken'][f]=1
    return aus
if __name__=='__main__':
    H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H);os.chdir(os.path.join(H,'..'))
    import routen_nachtragen as RN
    nr=int(sys.argv[1]);K=RN.Karte(nr);C=json.load(open('verfahren/konfig/massiv_%02d.json'%nr,encoding='utf8'))
    for e,f,alt in setzen(K.F,C.get('risse',[]),K.lokal):print('Feld',f,'(Konfig',e.get('feld'),') Risse',alt,'->',e['risse'])
    if '--probe' not in sys.argv:print('geschrieben:',K.schreibe(json.load(open(K.O+'recherche_stand.json'))))

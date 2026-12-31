"""Trägt nach, was unter den Wechten liegt, ohne die Karte neu zu bauen (Schritt 4d, Punkt 6): python3 verfahren/wechten_nachtragen.py NN [--probe]
Bis 24.12.2026 suchte gefahren.py den Abbruch bei Nord und Süd auf der falschen Seite des Grats. Betroffen sind nur zwei Spalten je Feld, wechte_mittel und wechte_gross.
Wo Wechten hängen und wohin, bleibt. Gebraucht werden die Arbeitsdaten des Baus (~/mm_arbeit/NN).
Zur Sicherheit rechnet das Programm zuerst die alten, falschen Werte nach. Nur wenn sie zur Karte passen, sind Raster und Mittelung dieselben wie beim Bau, und die neuen werden geschrieben."""
import sys,os,json,numpy as np,cv2
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import packung as PK,gefahren as G
from pruefen import Daten
from laden import konfig,arbeit
NAMEN=('wechte_mittel','wechte_gross')
def je_feld(D,R,k):
    """Mittel je Feld wie statistik in bau.py: Gelände über die freien Gitterpunkte, Wandnetze über ihre Netzpunkte"""
    res=D.kopf['raster']['res'];n=D.n;c=np.zeros(n);S={a:np.zeros(n) for a in R};fein=len(D.kopf['pyramide']['stufen'])-1;m=cv2.imread(D.O+D.kopf['maske'],0)>127;h,w=next(iter(R.values())).shape
    for X,Y in D.kopf['pyramide']['vorhanden'][str(fein)]:
        z,f=D.kachel(fein,X,Y);f=f[:512,:512].astype(np.int64);i0,j0=Y*512,X*512;M=m[i0:i0+512,j0:j0+512];f=f[:M.shape[0],:M.shape[1]];i,j=np.nonzero(~M[:f.shape[0],:f.shape[1]]&(f<n));l=f[i,j];c+=np.bincount(l,minlength=n);r,q=np.minimum((i+i0)//k,h-1),np.minimum((j+j0)//k,w-1)
        for a in R:S[a]+=np.bincount(l,R[a][r,q].astype('f8'),n)
    for kurz in D.kopf['wandnetze']:
        w_=D.wand(kurz);g=w_['g'];l=np.asarray(w_['feld'])[g].astype(np.int64);r=np.clip(np.round(w_['Y'][g]/res).astype(int),0,m.shape[0]-1)//k;q=np.clip(np.round(w_['X'][g]/res).astype(int),0,m.shape[1]-1)//k;r,q=np.minimum(r,h-1),np.minimum(q,w-1);c+=np.bincount(l,minlength=n)
        for a in R:S[a]+=np.bincount(l,R[a][r,q].astype('f8'),n)
    return {a:np.minimum(np.round(S[a]/np.maximum(c,1)),255).astype('u1') for a in R}
def lauf(nr,probe):
    D=Daten(nr);A=arbeit(nr);K=konfig(nr);res=K['res']
    if not (D.F['wechte']>=2).any() and not any(D.F[a].any() for a in NAMEN):print('keine mittleren oder großen Wechten in dieser Karte, nichts zu tun');return 0
    z5=np.load(A+'z.npy',mmap_mode='r');e5=np.load(A+'eis.npy',mmap_mode='r') if os.path.exists(A+'eis.npy') else None;gi=json.load(open(A+'gitter.json'))
    def grob(a,k):h,w=a.shape[0]//k*k,a.shape[1]//k*k;return np.mean(np.asarray(a[:h,:w]).reshape(h//k,k,w//k,k),axis=(1,3))
    k=int(round(25./res));z=grob(z5,k).astype('f4');q=int(round(10/res));z10=grob(z5,q).astype('f4');e10=(grob(e5,q)>.5) if e5 is not None else np.zeros(z10.shape,bool);r=G.wechten(z10,e10,K,gi.get('B') or K['grenzen']);L=G.kern();L_=lambda f:G.wechtenfall(L,z,float(k*res),r['stufe'],r['nach'],f)
    neu_r=L_(False);neu=je_feld(D,neu_r,k)
    if all((neu[a]==D.F[a]).all() for a in NAMEN):print('schon nachgetragen, nichts zu tun');return 0
    alt=je_feld(D,L_(True),k);gleich=[float((alt[a]==D.F[a]).mean()) for a in NAMEN];print('alte Werte nachgerechnet, gleich mit der Karte:',[round(100*x,3) for x in gleich],'%',flush=True)
    if min(gleich)<.99:print('passt nicht zur Karte, nichts geschrieben');return 1
    F={a:np.array(b) for a,b in D.F.items()};an=np.zeros(D.n,bool);g0=np.zeros(D.n,bool);g1=g0.copy()
    for a in NAMEN:an|=neu[a]!=F[a];g0|=F[a]>0;g1|=neu[a]>0;F[a]=neu[a]
    ro=[r for r in D.routen if r['felder']];tr=[r for r in ro if an[r['felder']].any()];dazu=[r['name'] for r in ro if g1[r['felder']].any() and not g0[r['felder']].any()];weg=[r['name'] for r in ro if g0[r['felder']].any() and not g1[r['felder']].any()]
    b=dict(felder_geaendert=int(an.sum()),felder_unter_wechten_vorher=int(g0.sum()),felder_unter_wechten_nachher=int(g1.sum()),neu_darunter=int((g1&~g0).sum()),nicht_mehr_darunter=int((g0&~g1).sum()),routen_geaendert=len(tr),routen=len(ro),routen_neu_darunter=dazu,routen_nicht_mehr_darunter=weg);print(json.dumps(b,ensure_ascii=False,indent=0))
    if probe:return 0
    fj=D.fj;d=b''.join(F[c['name']].astype('<'+c['typ']).tobytes() for c in fj['spalten']);open(D.O+'felder.mmf','wb').write(PK.felder_packen(d,fj['spalten'],D.n))
    E=np.load(A+'gefahr.npz');X={a:E[a] for a in E.files};X.update(neu_r);np.savez_compressed(A+'gefahr.npz',**X);json.dump(b,open(D.O+'wechten_nachtrag.json','w'),ensure_ascii=False,indent=1);print('geschrieben');return 0
if __name__=='__main__':sys.exit(lauf(int(sys.argv[1]),'--probe' in sys.argv))

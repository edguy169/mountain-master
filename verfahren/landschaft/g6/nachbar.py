"""Rand zu einer schon fertigen Nachbarkarte, die ein Rechteck auf demselben Gitter ist (P312, G6): python3 nachbar.py SCHLUESSEL
Trägt in beiden Karten je Randfeld das Feld gegenüber ein (das mit der längsten gemeinsamen Kante) und vergleicht die Höhen links und rechts der Grenze.
Geändert werden nur rand.bin und rand.json beider Karten. Sonst ändert sich an der Nachbarkarte nichts."""
import sys,os,json,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
from laden import konfig,nachbarrechteck,arbeit
from pruefen import Daten
import packung as PK
R_=np.dtype([('feld','<u4'),('stueck','<u2'),('frei','<u2'),('nachbarfeld','<u4')])
def karte(ordner):
    D=Daten.__new__(Daten);D.O=os.path.join(H,'..','..','..','massive',ordner)+'/';D.kopf=json.load(open(D.O+'massiv.json'));D.n=D.kopf['felder'];return D
def paare(nr):
    K=konfig(nr);A=karte(K['ordner']);B=karte(K['grenze']['nachbarkarte']);i0,i1,j0,j1=nachbarrechteck(nr);res=K['res'];ny,nx=A.kopf['raster']['ny'],A.kopf['raster']['nx'];fa,fb=A.kopf['pyramide']['stufen'][-1]['stufe'],B.kopf['pyramide']['stufen'][-1]['stufe'];P=[];dz=[]
    def zeile(D,st,a,b,c,d_):      # Zeilen a bis b, Spalten c bis d_ (ohne Ende)
        Z,F,_,(p,q)=D.fenster(st,c*res,a*res,(d_-1)*res+.1,(b-1)*res+.1);return Z[a-p:b-p,c-q:d_-q],F[a-p:b-p,c-q:d_-q]
    h,w=i1-i0,j1-j0
    for name,eig,fremd in (('Nord',(i0-1,i0,j0,j1),(0,1,0,w)),('Süd',(i1,i1+1,j0,j1),(h-1,h,0,w)),('West',(i0,i1,j0-1,j0),(0,h,0,1)),('Ost',(i0,i1,j1,j1+1),(0,h,w-1,w))):
        a,b,c,d_=eig;a2,b2,c2,d2=max(a,0),min(b,ny),max(c,0),min(d_,nx)
        if a2>=b2 or c2>=d2:continue
        z1,f1=zeile(A,fa,a2,b2,c2,d2);o=(fremd[0]+a2-a,fremd[1]-(b-b2),fremd[2]+c2-c,fremd[3]-(d_-d2));z2,f2=zeile(B,fb,*o);z1,f1,z2,f2=(q.ravel() for q in (z1,f1,z2,f2));ok=(f1<A.n)&(f2<B.n)
        if ok.any():P.append(np.stack([f1[ok],f2[ok]],1).astype(np.int64));dz.append((name,int(ok.sum()),float(np.abs(z1[ok]-z2[ok]).max()),float(np.median(np.abs(z1[ok]-z2[ok])))))
    a2,b2,c2,d2=max(i0,0),min(i1,ny),max(j0,0),min(j1,nx);za=zeile(A,fa,a2,b2,c2,d2)[0];zb=zeile(B,fb,a2-i0,b2-i0,c2-j0,d2-j0)[0];rd=np.zeros(za.shape,bool)
    if i0>=0:rd[0]=True
    if i1<=ny:rd[-1]=True
    if j0>=0:rd[:,0]=True
    if j1<=nx:rd[:,-1]=True
    eig=A.gebiet();nah=np.zeros(za.shape,bool);g=np.pad(eig,1)[a2:b2+2,c2:d2+2];nah=(g[:-2,1:-1]|g[2:,1:-1]|g[1:-1,:-2]|g[1:-1,2:])&rd
    print('Gemeinsame Randpunkte',int(nah.sum()),'größter Unterschied der gespeicherten Höhen %.3f m'%float(np.abs(za-zb)[nah].max()))
    return A,B,np.concatenate(P),dz
def eintragen(D,ich,paar,anderes):
    """paar: (eigenes Feld, fremdes Feld) je Gitterpunkt an der Grenze, anderes: Nummer des Nachbarstuecks"""
    u,c=np.unique(paar,axis=0,return_counts=True);o=np.lexsort((-c,u[:,0]));u=u[o];_,ix=np.unique(u[:,0],return_index=True);best=dict(zip(u[ix,0].tolist(),u[ix,1].tolist()))
    J=json.load(open(D.O+'rand.json'));k=[n['stueck'] for n in J['nachbarn']].index(anderes);r=np.fromfile(D.O+'rand.bin',R_).copy();weg=(r['stueck']==k+1);r['stueck'][weg]=0;r['nachbarfeld'][weg]=0xFFFFFFFF
    da={int(f):i for i,f in enumerate(r['feld'])};fehl=[f for f in best if f not in da];assert not fehl,('Felder an der Grenze fehlen in rand.bin',fehl[:9])
    for f,g in best.items():r['stueck'][da[f]]=k+1;r['nachbarfeld'][da[f]]=g
    J['nachbarn'][k].update(gebaut=True,felder=len(best));J['felder_ohne_nachbarstueck']=int((r['stueck']==0).sum());J['hinweis']=J.get('hinweis','').split(' Solange')[0].split('Solange')[0]+' Das Nachbarstück %s ist gebaut, je Randfeld dort steht das Feld gegenüber. Randfelder ohne Nachbarstück haben 4294967295.'%anderes;J['hinweis']=J['hinweis'].strip()
    r.tofile(D.O+'rand.bin');json.dump(J,open(D.O+'rand.json','w'),ensure_ascii=False);print('Stück',ich,'Randfelder',len(r),'davon an Stück',anderes,len(best),flush=True)
if __name__=='__main__':
    nr=sys.argv[1];A,B,P,dz=paare(nr);a,b=A.kopf['stueck']['nr'],B.kopf['stueck']['nr']
    for n,m,mx,md in dz:print('Seite',n,'Punkte',m,'Höhenunterschied von Punkt zu Punkt über die Grenze: größter %.1f m, mittlerer %.2f m'%(mx,md))
    eintragen(A,a,P,b);eintragen(B,b,P[:,::-1],a)

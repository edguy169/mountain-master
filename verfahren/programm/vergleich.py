"""Vergleicht eine Karte oder Probe mit der fertigen Karte derselben Gegend: python3 vergleich.py ORDNER_NEU ORDNER_FERTIG [BILD.png]
Zahlen über der gemeinsamen Fläche (nur Felder, deren Mitte in beiden Gebieten liegt): Felder, Größe, Art, Untergrund, Schwierigkeit, Gefahren, Höhen, Wandnetze, Routen mit ihrem Wert. Dazu ein Bild nebeneinander."""
import sys,os,json,numpy as np,cv2
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import packung as PK
class Lese:
    def __init__(s,O):
        s.O=O.rstrip('/')+'/';s.k=json.load(open(s.O+'massiv.json',encoding='utf8'));fj=json.load(open(s.O+'felder.json',encoding='utf8'));b=PK.felder_roh(s.O);s.n=fj['n'];s.F={c['name']:np.frombuffer(b,'<'+c['typ'],s.n,c['von']) for c in fj['spalten']};s.v=fj['verzeichnis'];s.routen=json.load(open(s.O+'routen.json',encoding='utf8'));s.orte=json.load(open(s.O+'orte.json',encoding='utf8'))
        s.u=s.k['ursprung'];s.r=s.k['raster']['res'];s.X=s.u[0]+s.F['x'];s.Y=s.u[1]-s.F['y'];sg=s.k.get('stueck');g=sg.get('gebiet') if isinstance(sg,dict) else None;s.g=cv2.imread(s.O+g,0)>127 if g else np.ones((s.k['raster']['ny'],s.k['raster']['nx']),bool)
    def drin(s,X,Y):
        i=np.round((s.u[1]-Y)/s.r).astype(int);j=np.round((X-s.u[0])/s.r).astype(int);o=(i>=0)&(j>=0)&(i<s.g.shape[0])&(j<s.g.shape[1]);o[o]=s.g[i[o],j[o]];return o
    def raster(s,x0,y1,w,h,r):
        """Höhen und Feldnummern eines Rechtecks in Weltkoordinaten"""
        py=s.k['pyramide'];S=py['stufen'][-1];K=PK.Kacheln(s.O,s.k);vh={tuple(v) for v in py['vorhanden'][str(S['stufe'])]} if 'vorhanden' in py else None;j=np.round((x0+np.arange(w)*r-s.u[0])/s.r).astype(int);i=np.round((s.u[1]-(y1-np.arange(h)*r))/s.r).astype(int);Z=np.full((h,w),np.nan,'f4');F=np.full((h,w),-1,np.int64)
        for Y in np.unique(i//512):
            for X in np.unique(j//512):
                if vh is not None and (int(X),int(Y)) not in vh or X<0 or Y<0:continue
                try:z,f=K(S['stufe'],int(X),int(Y))
                except (KeyError,FileNotFoundError,IndexError):continue
                a=np.flatnonzero((i//512==Y)&(i-Y*512<z.shape[0]));b=np.flatnonzero((j//512==X)&(j-X*512<z.shape[1]));q=np.ix_(a,b);p=np.ix_(i[a]-Y*512,j[b]-X*512);Z[q]=z[p];F[q]=np.where(f[p]<s.n,f[p].astype(np.int64),-1)
        return Z,F
def teil(a,m,n,g):o=np.bincount(a[m],g[m],n);return (o/max(o.sum(),1)*100).round(1).tolist()
def main(a,b,bild=None):
    N,A=Lese(a),Lese(b);r=max(N.r,A.r);out=dict(neu=N.k['ordner'],fertig=A.k['ordner']);mn=A.drin(N.X,N.Y);ma=N.drin(A.X,A.Y);t=lambda *x:print('%-34s %s'%(x[0],' | '.join(str(q) for q in x[1:])))
    print('neu',N.k['ordner'],'gegen fertig',A.k['ordner'])
    for n,s,m in (('neu',N,mn),('fertig',A,ma)):
        F=s.F;g=F['flaeche'].astype('f8');gel=m&(F['wand']==0);kl=m&(F['art']==2);q=dict(felder=int(m.sum()),gelaende=int(gel.sum()),wandfelder=int((m&(F['wand']>0)).sum()),km2=round(float(g[gel].sum())/1e6,2),flaeche_mitte=round(float(np.median(g[gel])) if gel.any() else 0),art=teil(F['art'],m,4,g),boden=teil(F['boden'],m,10,g),fels=teil(F['fels'],kl,11,g),eis=teil(F['eis'],kl,8,g),lawine=teil(F['gefahr_law'],m,4,g),stein=teil(F['gefahr_stein'],m,4,g),serac=teil(F['gefahr_serac'],m,4,g),spalten=teil(F['spalten'],m,4,g),wechte=teil(F['wechte'],m,4,g),gestein=teil(F['gestein'],m,max(len(s.v['gestein']),1),g),fest=teil(F['fest'],m,4,g),netze=len(np.unique(F['wand'][m]))-1);out[n]=q
    for k in out['neu']:t(k,out['neu'][k],out['fertig'][k])
    R={x['id']:x for x in A.routen};n=0;gl=0;an=[]
    for x in N.routen:
        y=R.get(x['id'])
        if y is None or not x.get('felder') or not y.get('felder'):continue
        kx,ky=[np.array(q['felder']) for q in (x,y)];ganz=mn[kx].all() and ma[ky].all();n+=1;w=[(int(s.F['fels'][k][m[k]].max(initial=0)),int(s.F['eis'][k][m[k]].max(initial=0))) for s,k,m in ((N,kx,mn),(A,ky,ma))];v=[tuple(q[k] or 0 for k in ('wert_fels','wert_eis')) for q in (x,y)];ok=(v[0]==v[1]) if ganz else (w[0]==w[1]);gl+=ok
        if not ok:an.append('%s: neu Fels %d Eis %d, fertig Fels %d Eis %d%s'%(x['name'][:60],*(v[0] if ganz else w[0]),*(v[1] if ganz else w[1]),'' if ganz else ' (nur der Teil im Ausschnitt)'))
    out['routen']=dict(gemeinsam=n,gleich=gl,anders=an);t('Routen gemeinsam, gleich schwer',n,gl);[print('   anders:',q) for q in an[:25]]
    x0=max(N.u[0],A.u[0]);x1=min(N.u[0]+N.k['groesse'][0],A.u[0]+A.k['groesse'][0]);y1=min(N.u[1],A.u[1]);y0=max(N.u[1]-N.k['groesse'][1],A.u[1]-A.k['groesse'][1]);s=max(1,int(np.ceil(max(x1-x0,y1-y0)/r/1100)));rr=r*s;w,h=int((x1-x0)//rr)+1,int((y1-y0)//rr)+1;B=[]
    ra=[q.raster(x0,y1,w,h,rr) for q in (N,A)];d=ra[0][0]-ra[1][0];g=np.isfinite(d)&(ra[0][1]>=0)&(ra[1][1]>=0)
    if g.any():q=np.abs(d[g]);out['hoehe']=dict(mitte=round(float(np.median(d[g])),2),haelfte_unter=round(float(np.median(q)),2),p95=round(float(np.percentile(q,95)),1),groesste=round(float(q.max())));t('Höhen neu minus fertig',out['hoehe'])
    if bild:
        for (Z,F),L in zip(ra,(N,A)):
            z=np.where(np.isfinite(Z),Z,np.nanmin(Z));gy,gx=np.gradient(z,rr);nz=1/np.sqrt(1+gx*gx+gy*gy);sch=np.clip(.35+.75*(-gx*nz*.5+gy*nz*-.6+nz*.62),.15,1.1);bo=np.array([[120,120,125],[150,145,130],[90,150,90],[50,100,60],[245,245,250],[190,220,240],[135,125,110],[200,150,70],[170,140,90],[140,200,235]],'f4')
            f=np.maximum(F,0);c=bo[L.F['boden'][f]];v=np.maximum(L.F['fels'][f],L.F['eis'][f]);k=(L.F['art'][f]==2)&(v>=3);far=cv2.applyColorMap((np.clip((v-2)/8,0,1)*255).astype('u1'),cv2.COLORMAP_AUTUMN)[...];far=far[...,:].astype('f4');c=np.where(k[...,None],c*.45+far[:,:,[0,1,2]]*[.55,.55,.55],c);im=c*sch[...,None];im[F<0]*=.45
            e=np.zeros(F.shape,bool);e[:,1:]|=F[:,1:]!=F[:,:-1];e[1:]|=F[1:]!=F[:-1]
            if s==1:im[e]*=.72
            im=np.clip(im,0,255).astype('u1').copy()
            for x in L.routen:
                P=np.array([[(L.u[0]+p[0]-x0)/rr,(y1-(L.u[1]-p[1]))/rr] for p in x.get('linie') or []])
                if len(P)>1:cv2.polylines(im,[np.round(P*8).astype(np.int32).reshape(-1,1,2)],False,(0,0,230),1,cv2.LINE_AA,3)
            cv2.putText(im,'neu' if L is N else 'fertig',(12,34),cv2.FONT_HERSHEY_SIMPLEX,1,(255,255,255),2,cv2.LINE_AA);B.append(im)
        cv2.imwrite(bild,np.hstack([B[0],np.full((h,8,3),255,'u1'),B[1]]))
    return out
if __name__=='__main__':main(*sys.argv[1:4])

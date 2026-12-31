"""Alle Höhenquellen an einer Stelle. In der Konfig steht unter hoehen ein Name oder eine Liste, die beste zuerst, zum Beispiel ["frankreich","schweiz","aosta","copernicus"].
Jede weitere Quelle füllt nur, was noch fehlt. An der Naht wird sie an die vorige angeglichen, der Unterschied läuft über rund 150 m aus, dort bleibt keine Stufe.
Eine neue Quelle ist eine neue Datei in diesem Ordner (siehe basis.py). Erlaubt ist nur, was frei, ohne Anmeldung und auch für Verkauf zu haben ist. Die Himalaya-Daten der NASA sind nur ein Anschluss."""
import os,sys,json,inspect,importlib,cv2,numpy as np
from scipy import ndimage as ndi
ALT={'usgs1m':['usa_1m','usa'],'montblanc':['frankreich','schweiz','aosta','frankreich_alt'],'g2':['schweiz','aosta','piemont'],'dolomiten':['suedtirol_fels','venetien','italien5'],'oesterreich_suedtirol':['oesterreich','suedtirol'],'copernicus_wand':['copernicus'],'hma':['nasa_hma'],'ign_lidar':['frankreich'],'tinitaly':['italien']}      # Namen aus älteren Konfigs
def liste(K):
    L=K.get('hoehen_quellen') or K.get('hoehen') or 'copernicus';L=[L] if isinstance(L,str) else list(L);o=[]
    for i,n in enumerate(L):
        if n=='frankreich' and 'ign_lidar' in L[:i]:n='frankreich_alt'
        if n=='usa' and str(K.get('epsg','')) in ('32603','32604','32605','32606','32607','32608') and K.get('alaska',True):n='alaska'
        o+=ALT.get(n,[n])
    return list(dict.fromkeys(o))
def modul(n):
    try:return importlib.import_module('quellen.'+n)
    except ModuleNotFoundError as e:
        if e.name!='quellen.'+n:raise
        raise SystemExit('Höhenquelle %s gibt es nicht. Vorhanden: %s'%(n,', '.join(sorted(f[:-3] for f in os.listdir(os.path.dirname(__file__)) if f.endswith('.py') and f[0]!='_' and f!='basis.py'))))
def verschiebung(ref,z,was,RES):
    """Nuth und Kääb: dh / tan(Hang) hängt als Kosinus von der Himmelsrichtung ab. Ergebnis in Metern, um die z nach Osten und Norden zu schieben ist, und die Höhe"""
    ok=np.isfinite(ref)&np.isfinite(z);ii,jj=np.nonzero(ok);print(was,'gemeinsame Punkte',len(ii),flush=True)
    if len(ii)<5000:return 0.,0.,0.
    i0,i1,j0,j1=ii.min(),ii.max()+1,jj.min(),jj.max()+1;R=ref[i0:i1,j0:j1];Z=z[i0:i1,j0:j1];gy,gx=np.gradient(R,RES);t=np.hypot(gx,gy);dx=dy=dh=0.;yy,xx=np.indices(R.shape,dtype='f4')
    for lauf in range(6):
        V=cv2.remap(Z.astype('f4'),xx-np.float32(dx/RES),yy+np.float32(dy/RES),cv2.INTER_LINEAR,borderMode=cv2.BORDER_CONSTANT,borderValue=float('nan'));d=V-R;s=np.isfinite(d)&np.isfinite(t)&(t>.36)&(t<1.4)&(np.abs(d)<60);m=np.median(d[s]);s&=np.abs(d-m)<3*1.48*np.median(np.abs(d[s]-m))+1
        # d = -(dh/dx*ex + dh/dy*ey) + c, kleinste Quadrate
        A=np.stack([gx[s],-gy[s],np.ones(int(s.sum()))],1);c,*_=np.linalg.lstsq(A,d[s],rcond=None);dx+=c[0];dy+=c[1];dh=-c[2]
    print(was,'verschoben um Ost %.2f Nord %.2f m, Höhe %.2f m, übrig (Median der Beträge) %.2f m'%(dx,dy,dh,np.median(np.abs(d[s]-c[2]))),flush=True);return dx,dy,dh
def schieben(z,dx,dy,dh,RES):
    aus=np.empty_like(z)
    for r in range(0,z.shape[0],2000):
        h=min(2000,z.shape[0]-r);yy,xx=np.indices((h,z.shape[1]),dtype='f4');a=max(0,r-20);b=min(z.shape[0],r+h+20);aus[r:r+h]=cv2.remap(z[a:b],xx-np.float32(dx/RES),yy+np.float32(r-a+dy/RES),cv2.INTER_LINEAR,borderMode=cv2.BORDER_CONSTANT,borderValue=float('nan'))+dh
    return aus
def zusammen(z,a,res,weit=150.):
    """a an z angleichen, wo z aufhört: Unterschied an der Grenze, längs der Grenze geglättet, nach innen auslaufend"""
    leer=np.isnan(z);a=np.asarray(a);da=np.isfinite(a);beide=~leer&da
    if not beide.any():z[leer]=a[leer];return z,{}
    st=dict(gemeinsam=int(beide.sum()),mittel=round(float(np.median((z-a)[beide])),2),p5=round(float(np.percentile((z-a)[beide],5)),1),p95=round(float(np.percentile((z-a)[beide],95)),1));neu=leer&da
    if neu.any():
        k=4;h,w=z.shape;d=np.where(beide,z-a,0)[:h//k*k,:w//k*k].reshape(h//k,k,w//k,k).sum((1,3));n=beide[:h//k*k,:w//k*k].reshape(h//k,k,w//k,k).sum((1,3)).astype('f4')
        s=40/res/k;D=ndi.gaussian_filter(d,s);N=ndi.gaussian_filter(n,s);u=np.where(N>1e-3,D/np.maximum(N,1e-3),0).astype('f4')
        dist,ix=ndi.distance_transform_edt(n<=0,return_indices=True);u=ndi.gaussian_filter(u[ix[0],ix[1]],1)*np.exp(-dist*k*res/weit)
        # direkt an der Kante zählt der genaue Unterschied des nächsten gemeinsamen Punkts, nach 30 m der geglättete. Streifen für Streifen, sonst reicht der Speicher nicht
        rd=int(80/res);alt=z.copy()
        for r0 in range(0,h,1000):
            a0,a1=max(r0-rd,0),min(r0+1000+rd,h);sl=slice(a0,a1);n_=neu[sl].copy();n_[:r0-a0]=False;n_[min(r0+1000,h)-a0:]=False;i,j=np.nonzero(n_)
            if not len(i):continue
            v=ndi.map_coordinates(u,[(i+a0+.5)/k-.5,(j+.5)/k-.5],order=1,mode='nearest');b_=beide[sl]
            if b_.any():
                dn,jx=ndi.distance_transform_edt(~b_,return_indices=True);g=np.exp(-dn[i,j]*res/12.);nah=g>1e-3;ii,jj=jx[0][i,j],jx[1][i,j];un=np.where(nah,alt[sl][ii,jj]-a[sl][ii,jj],0);v=np.where(nah,v*(1-g)+un*g,v)
            z[a0+i,j]=a[sl][i,j]+v
    return z,st
def loecher(z,tief=15.):
    """Fehler in den Rohdaten: einzelne Punkte, die mehr als 15 m tiefer liegen als alles 25 bis 32 m ringsum (in der Lombardei fünf Stellen, die tiefste 250 m). Sie werden aus der Umgebung gefüllt"""
    import cv2
    yy,xx=np.indices((13,13))-6;r=np.hypot(yy,xx);k=((r>=5)&(r<=6.5)).astype('u1');m=z<cv2.erode(z,k)-tief;lab,n=ndi.label(m,np.ones((3,3)));zahl=0
    for s in ndi.find_objects(lab):
        i0,i1,j0,j1=max(s[0].start-9,0),min(s[0].stop+9,z.shape[0]),max(s[1].start-9,0),min(s[1].stop+9,z.shape[1]);t=z[i0:i1,j0:j1].copy();u=ndi.binary_dilation(m[i0:i1,j0:j1],iterations=4);t[u]=t[~u].mean()
        for _ in range(600):t[u]=((np.roll(t,1,0)+np.roll(t,-1,0)+np.roll(t,1,1)+np.roll(t,-1,1))/4)[u]
        z[i0:i1,j0:j1]=t;zahl+=1
    print('Löcher in den Rohdaten gefüllt',zahl,flush=True);return z
def hoehen(K,A,B,ziel,form,res,dom=None):
    """Höhen aus allen Quellen der Konfig. dom: Gebiet, das gebraucht wird. Schreibt quelle.npy (je Punkt die Nummer in der Liste ab 1) und hoehen_bericht.json"""
    L=liste(K);da=None if dom is None else dom>0;q=np.zeros(form,'u1');z=None;R=[]
    for n,name in enumerate(L,1):
        fehlt=None if z is None else np.isnan(z)&(da if da is not None else True)
        if fehlt is not None and not fehlt.any():break
        M=modul(name);f=A+'roh_%s.npy'%name
        if os.path.exists(f) and np.load(f,mmap_mode='r').shape!=tuple(form):os.remove(f)      # die Grenze wurde geändert, die alten Höhen passen nicht mehr zum Gitter
        if not os.path.exists(f):
            bereich=da
            if fehlt is not None:      # nur wo noch etwas fehlt, dazu ein Streifen von rund 400 m zum Angleichen
                g=max(1,int(round(40/res)));k=fehlt[::g,::g];k=ndi.binary_dilation(k,iterations=10);bereich=np.kron(k,np.ones((g,g),bool))[:form[0],:form[1]]
                if da is not None:bereich&=da
            p=inspect.signature(M.hoehen).parameters;zu={k:v for k,v in (('K',K),('A',A)) if k in p};a=M.hoehen(B,K['epsg'],ziel,form,res,bereich,**zu);np.save(f+'.teil.npy',a.astype('f4'));os.replace(f+'.teil.npy',f);del a
        a=np.load(f,mmap_mode='r')
        if (K.get('quelle_ohne') or {}).get(name):      # Kästen [Süd, West, Nord, Ost], in denen diese Quelle falsch ist (kaputte Flicken im ArcticDEM oder im Alaska-Radar). Dort füllt die nächste, die Naht wird angeglichen
            from pyproj import Transformer
            T=Transformer.from_crs(4326,K['epsg'],always_xy=True);a=np.array(a)
            for s_,w_,n_,e_ in K['quelle_ohne'][name]:
                E=[T.transform(lo,la) for la in (s_,n_) for lo in (w_,e_)];j0,j1=[int((v-ziel.c)/res) for v in (min(e[0] for e in E),max(e[0] for e in E))];i0,i1=[int((ziel.f-v)/res) for v in (max(e[1] for e in E),min(e[1] for e in E))];a[max(i0,0):max(i1,0),max(j0,0):max(j1,0)]=np.nan
            print('Höhen aus',name,'in',len(K['quelle_ohne'][name]),'Kästen ausgelassen',flush=True)
        deckt=float(np.isfinite(a)[da].mean() if da is not None else np.isfinite(a).mean());st={}
        if z is None:z=np.array(a);q[np.isfinite(z)]=n
        else:
            if name in K.get('hoehen_schieben',[]):a=schieben(np.array(a),*verschiebung(z,np.array(a),name,res),res)      # ältere Laserdaten liegen manchmal um Meter daneben
            neu=np.isnan(z)&np.isfinite(a);q[neu]=n;z,st=zusammen(z,a,res)
        R.append(dict(quelle=name,name=M.NAME,lizenz=M.LIZENZ,deckt_prozent=round(deckt*100,1),naht=st));print('Höhen aus',name,'decken %.1f %% des Stücks'%(deckt*100),st,flush=True)
    for r,n in zip(R,range(1,99)):r['anteil_prozent']=round(float((q[da] if da is not None else q).ravel()[::3].__eq__(n).mean())*100,1)
    np.save(A+'quelle.npy',q);json.dump(R,open(A+'hoehen_bericht.json','w',encoding='utf8'),ensure_ascii=False,indent=1)
    return loecher(z) if res>=2 and L[0] not in ('copernicus','nasa_hma','alaska') else z
# ---------- welche Quelle passt wo ----------
# Kästen (Süd, West, Nord, Ost) nur grob. Zu viel schadet nicht: wo eine Quelle nichts hat, gilt die nächste. Reihenfolge ist die Güte
GEBIETE=[('katalonien',(40.5,0.15,42.9,3.35)),('grossbritannien',(49.8,-8.7,61.0,1.8)),('schweiz',(45.8,5.9,47.85,10.5)),('frankreich',(41.3,-1.9,49.2,9.6)),('spanien',(35.9,-9.4,43.9,4.4)),('aosta',(45.45,6.78,46.0,7.95)),('oesterreich',(46.35,9.5,49.05,17.2)),('slowenien',(45.4,13.35,46.9,16.65)),('slowakei',(47.7,16.8,49.65,22.6)),('polen',(49.0,14.1,54.9,24.2)),('suedtirol_fels',(46.2,10.35,47.1,12.5)),('trentino',(45.65,10.4,46.55,11.97)),
 ('venetien',(45.6,11.0,46.7,13.1)),('lombardei',(45.3,8.5,46.65,10.65)),('piemont',(44.05,6.6,46.5,9.0)),('frankreich_alt',(41.3,-1.9,49.2,9.6)),('bayern',(47.25,9.9,50.6,13.9)),('italien5',(36.6,6.6,47.1,18.6)),('italien',(36.6,6.6,47.1,18.6)),('norwegen',(57.9,4.4,71.3,31.2)),
 ('alaska',(51.,-180.,71.5,-130.)),('usa',(24.,-125.,49.4,-66.)),('kanada',(41.6,-141.,70.,-52.)),('neuseeland',(-47.6,166.,-34.,179.)),('neuseeland_8m',(-47.6,166.,-34.,179.)),('japan',(24.,122.,45.7,146.)),('arktis',(60.,-180.,84.,180.)),('antarktis',(-90.,-180.,-60.,180.)),('spanien',(27.5,-18.4,29.5,-13.3))]
def vorschlag(la0,lo0,la1,lo1):
    """Quellen für einen Kasten, die beste zuerst, am Ende immer Copernicus"""
    o=[n for n,(s,w,n_,e) in GEBIETE if la1>=s and la0<=n_ and lo1>=w and lo0<=e];return [n for n in dict.fromkeys(o)]+['copernicus']

"""Klettergarten (REGELN Abschnitt 7): Felsen aus dem Laserscan (1 m) mit eigenem feinem Wandnetz, dazu ein kleines Stück echter Umgebung.
Der Laserscan kommt vom USGS (Schalter laserscan: Adressen der Kacheln), aus den Dateien in quellen/ (Schalter scan_quellen: Namen) oder sonst aus Bayern (DGM1). Aufgerufen, wenn die Konfig felsen hat.
  python3 klettergarten.py KARTE laden    Höhen, Bild, OSM, Gebiet und Einheiten nach ~/mm_arbeit/SCHLUESSEL/
  python3 klettergarten.py KARTE wege     die Wege zwischen den Felsen als eigene Einheiten
Koordinaten in der Konfig: Meter nach Osten und Norden vom Nullpunkt des Felsens. Im Raster wie überall x nach Osten, y nach Süden."""
import sys,os,json,math,glob,pickle,time,numpy as np,cv2
from scipy import ndimage as ndi
from scipy.spatial import cKDTree
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H);sys.path.insert(0,os.path.join(H,'..','..','werkzeug'))
from laden import konfig,arbeit,V,P as WURZEL
import form
DS=.5;DH=.5      # Punktabstand im Wandnetz in Metern. 4 m wären bei 15 m Wandhöhe vier Zeilen
SCHUERZE=1.5     # so weit reicht das Netz unter den Wandfuß in den Boden, KAPPE so weit oben über die Kante nach hinten: Netz und Gelände überdecken sich, es bleibt keine Lücke
KAPPE=.75
PMIN=6.3         # kleinstes Feld im Wandnetz in Metern je Richtung, kleiner lässt die Formregel nicht zu
# ---------- Rohdaten ----------
SCAN={};KON={}
def kon():
    """Konfig der Karte, an der gerade gebaut wird (erstes Argument des Programms)"""
    if not KON:KON.update(konfig(sys.argv[1]))
    return KON
def bayern(kx,ky):
    """eine Kachel des bayerischen Laserscans (1 km, 1 m), None wenn es sie nicht gibt"""
    import requests,rasterio
    A=os.path.expanduser('~/mm_daten/dgm1_bayern/');os.makedirs(A,exist_ok=True);f=A+'dgm_%d_%d.tif'%(kx,ky)
    if not os.path.exists(f):
        for v in range(4):
            try:r=requests.get('https://download1.bayernwolke.de/a/dgm/dgm1/%d_%d.tif'%(kx,ky),timeout=120);break
            except requests.RequestException:time.sleep(4);r=None
        if r is None or r.status_code!=200:return None
        open(f+'.teil','wb').write(r.content);os.replace(f+'.teil',f)
    with rasterio.open(f) as d:z=d.read(1).astype('f4');z[z<-100]=np.nan;assert abs(d.transform.c-kx*1000)<.01 and abs(d.transform.f-(ky+1)*1000)<.01,(f,d.transform);return z
def quelle(kx,ky):
    """eine Kachel (1 km, 1 m) im Netz der Karte aus den Höhenquellen unter scan_quellen (Dateien in quellen/, die beste zuerst, jede weitere füllt Lücken), dazu nachgebaute Felsen"""
    import importlib;from pyproj import Transformer;from rasterio.transform import from_origin
    K=kon();e=K['epsg'];Z=None;TI=Transformer.from_crs(e,4326,always_xy=True);E=[TI.transform(x,y) for x in (kx*1000-65,kx*1000+1065) for y in (ky*1000-65,ky*1000+1065)];B=(min(q[1] for q in E),min(q[0] for q in E),max(q[1] for q in E),max(q[0] for q in E))
    for n in K['scan_quellen']:
        o=os.path.expanduser('~/mm_daten/scan_1m/');os.makedirs(o,exist_ok=True);f=o+'%s_%d_%d_%d.npy'%(n,e,kx,ky)
        if not os.path.exists(f):a=np.asarray(importlib.import_module('quellen.'+n).hoehen(B,e,from_origin(kx*1000-60,ky*1000+1060,1,1),(1120,1120),1,None,**(dict(K=dict(felsen=1)) if n=='copernicus' else {})),'f4')[60:-60,60:-60];np.save(f+'.teil.npy',a);os.replace(f+'.teil.npy',f)
        a=np.load(f);Z=a if Z is None else np.where(np.isnan(Z),a,Z)
        if np.isfinite(Z).all():break
    return Z
def nachbauen(Z,x0,y1):
    """Felsen ohne Laserscan (Schalter nachbau): aus Umriss, Höhe und Steilheit geformt und in die Umgebung gestellt. Umriss als [[lat, lon], ...]. hoehe_m über dem Fuß oder z_oben, steil_grad (80), rau_m (1,2: wie unregelmäßig die
    Wände sind), oben_m (3: wie weit die Kante oben gerundet ist), kuppe_m (0: wie viel höher die Mitte ist), boden_m (30: so weit um den Fels gilt der Boden der Umgebung, grobe Höhen haben den Fels verschmiert)"""
    from pyproj import Transformer;import bau as BA
    T=Transformer.from_crs(4326,kon()['epsg'],always_xy=True)
    for nr,f in enumerate(kon().get('nachbau',[])):
        c=np.array([T.transform(q[1],q[0]) for q in f['umriss']]);bm=int(f.get('boden_m',30));rd=bm+90      # immer im selben Fenster um den Fels gerechnet, gleich aus welcher Kachel
        a0,a1,b0,b1=math.floor(c[:,0].min())-rd,math.ceil(c[:,0].max())+rd,math.floor(c[:,1].min())-rd,math.ceil(c[:,1].max())+rd
        if a1<=x0 or a0>=x0+Z.shape[1] or b1<=y1-Z.shape[0] or b0>=y1:continue
        G=grund(a0,b0,a1,b1);m=np.zeros(G.shape,'u1');cv2.fillPoly(m,[np.round(np.stack([c[:,0]-a0-.5,b1-c[:,1]-.5],1)*8).astype(np.int32)],1,shift=3);m=m>0;aussen=ndi.distance_transform_edt(~m)
        w=(aussen>bm).astype('f4');s=18.;N=ndi.gaussian_filter(w,s);bo=ndi.gaussian_filter(np.where(w>0,G,0),s)/np.maximum(N,1e-4);weit=N<2e-3
        if weit.any():ix=ndi.distance_transform_edt(weit,return_distances=False,return_indices=True);bo=ndi.gaussian_filter(bo[ix[0],ix[1]],6)
        g=np.clip((aussen-bm*.4)/(bm*.6),0,1);boden=bo*(1-g)+G*g;yy,xx=np.mgrid[0:G.shape[0],0:G.shape[1]];X=(xx+a0)*1.;Y=(b1-yy)*1.;ra=float(f.get('rau_m',1.2));n1=BA.rausch(X/11.,Y/11.,31+nr)-.5;n2=BA.rausch(X/4.5,Y/4.5,77+nr)-.5
        mk,ra0=m,0.
        if f.get('vorn_grad') is not None:      # Wand am Hang: vorn und seitlich steil, nach hinten eine Rampe zum Gehen (hinten_grad, 28)
            w_=math.radians(float(f['vorn_grad']));ex,ey=math.sin(w_),math.cos(w_);tt=X*ex+Y*ey;hi=float(tt[m].min());mk=m.copy();[np.logical_or(mk,ndi.shift(m.astype('u1'),(ey*q_,-ex*q_),order=0)>0,out=mk) for q_ in range(4,64,6)];ra0=np.maximum(tt-hi,0)*math.tan(math.radians(float(f.get('hinten_grad',28))))
        d=ndi.distance_transform_edt(mk)+2*ra*(1.4*n1+.6*n2)*m;fuss=float(np.median(boden[m]));h=float(f['z_oben'])-fuss if f.get('z_oben') else float(f['hoehe_m']);tief=ndi.distance_transform_edt(m);mitte=tief/max(tief.max(),1)
        oben=fuss+h-float(f.get('kuppe_m',0))*(1-mitte)+ra*1.5*n1;rg=(aussen>1)&(aussen<bm+4);A_=np.stack([X[rg]-a0,Y[rg]-b0,np.ones(int(rg.sum()))],1);co=np.linalg.lstsq(A_,boden[rg],rcond=None)[0];eb=co[0]*(X-a0)+co[1]*(Y-b0)+co[2];boden=np.where(m,np.minimum(boden,eb+ra0),boden) if mk is not m else boden;oben=oben if mk is m else np.minimum(oben,eb+ra0);q=float(f.get('oben_m',3));wand=boden+np.maximum(d,0)*math.tan(math.radians(float(f.get('steil_grad',80))));k=np.clip((oben-wand)/q,-1,1);form=np.where(oben-wand>q,wand,np.where(wand-oben>q,oben,(oben+wand)/2-q*(1+k*k)/4))
        neu=np.where(m,np.maximum(form,boden),boden);i0,i1,j0,j1=max(b0,y1-Z.shape[0]),min(b1,y1),max(a0,x0),min(a1,x0+Z.shape[1]);t=Z[y1-i1:y1-i0,j0-x0:j1-x0];A=aussen[b1-i1:b1-i0,j0-a0:j1-a0];n=neu[b1-i1:b1-i0,j0-a0:j1-a0];t[:]=np.where(A<=bm,np.where(A<=0,np.maximum(n,t if f.get('nur_heben') else -1e9),n),t)
    return Z
def osm_holen(u,**k):
    """Antwort der Landkarte, mit Wiederholung: der Dienst sagt bei Andrang für kurze Zeit ab"""
    import time,requests
    for v in range(8):
        try:
            r=requests.get(u,**k)
            if r.ok and r.content.lstrip()[:1]==b'<' and b'<osm' in r.content[:600]:return r.content
        except requests.RequestException:pass
        time.sleep(10*(v+1))
    raise RuntimeError('Die Landkarte antwortet nicht: '+u)
def grund(x0,y0,x1,y1):
    """Höhen aus scan_quellen ohne nachgebaute Felsen"""
    Z=np.full((y1-y0,x1-x0),np.nan,'f4')
    for kx in range(x0//1000,(x1-1)//1000+1):
        for ky in range(y0//1000,(y1-1)//1000+1):
            k=quelle(kx,ky);a0,a1=max(x0,kx*1000),min(x1,kx*1000+1000);b0,b1=max(y0,ky*1000),min(y1,ky*1000+1000);Z[y1-b1:y1-b0,a0-x0:a1-x0]=k[(ky+1)*1000-b1:(ky+1)*1000-b0,a0-kx*1000:a1-kx*1000]
    return Z
def fein(x0,y0,x1,y1):
    """Laserscan des USGS (3DEP, 1 m) als Raster, Zelle (i,j) hat ihre Mitte bei x0+j+.5, y1-i-.5. Die Kacheln (10 km) liegen in ~/mm_daten/usgs_1m/, welche gelten, steht in der Konfig unter laserscan (die erste hat Vorrang)"""
    import rasterio
    from rasterio.windows import Window
    x0,y0,x1,y1=[int(round(v)) for v in (x0,y0,x1,y1)];Z=np.full((y1-y0,x1-x0),np.nan,'f4')
    if kon().get('scan_quellen'):Z=nachbauen(grund(x0,y0,x1,y1),x0,y1)
    elif not kon().get('laserscan'):
        for kx in range(x0//1000,(x1-1)//1000+1):
            for ky in range(y0//1000,(y1-1)//1000+1):
                k=bayern(kx,ky)
                if k is None:continue
                a0,a1=max(x0,kx*1000),min(x1,kx*1000+1000);b0,b1=max(y0,ky*1000),min(y1,ky*1000+1000);Z[y1-b1:y1-b0,a0-x0:a1-x0]=k[(ky+1)*1000-b1:(ky+1)*1000-b0,a0-kx*1000:a1-kx*1000]
    elif not SCAN:
        for u in kon()['laserscan']:
            f=os.path.expanduser('~/mm_daten/usgs_1m/')+u.split('/')[-1]
            if u.startswith('punktwolke:'):      # schmaler Fels, den das Höhenmodell des USGS als Gegenstand gelöscht hat (punktwolke.py)
                import punktwolke;f=punktwolke.kachel(kon(),u[11:])
            if not os.path.exists(f):import requests;os.makedirs(os.path.dirname(f),exist_ok=True);q=requests.get(u,timeout=900);q.raise_for_status();open(f+'.teil','wb').write(q.content);os.replace(f+'.teil',f)
            SCAN[f]=rasterio.open(f)
    for d in SCAN.values():
        a,b=round(d.transform.c),round(d.transform.f);assert abs(d.transform.a-1)<1e-6;i0,i1,j0,j1=max(b-y1,0),min(b-y0,d.height),max(x0-a,0),min(x1-a,d.width)
        if i1<=i0 or j1<=j0:continue
        q=d.read(1,window=Window(j0,i0,j1-j0,i1-i0)).astype('f4');q[(q==np.float32(d.nodata))|(q<-200)]=np.nan;t_=Z[i0-(b-y1):i1-(b-y1),j0-(x0-a):j1-(x0-a)];m=np.isnan(t_)&np.isfinite(q);t_[m]=q[m]
    for P_ in kon().get('scan_flicken',[]):      # an schmalen Nadeln hat der Laserscan oben Löcher, innerhalb dieses Umrisses werden sie bis 9 m Breite aufgefüllt
        c=np.array(P_,float);m=np.zeros(Z.shape,'u1');cv2.fillPoly(m,[np.round(np.stack([c[:,0]-x0-.5,y1-c[:,1]-.5],1)).astype(np.int32)],1);m=m>0
        if m.any():
            ii,jj=np.nonzero(m);q=(slice(max(0,ii.min()-12),ii.max()+13),slice(max(0,jj.min()-12),jj.max()+13));b=np.nan_to_num(Z[q],nan=float(np.nanmedian(Z)));Z[q]=np.where(m[q],ndi.median_filter(ndi.grey_closing(b,(9,9)),3),Z[q])
    return Z
def dgm1(kx,ky):
    Z=fein(kx*1000,ky*1000,kx*1000+1000,ky*1000+1000);return None if np.isnan(Z).all() else Z
def netz_fuer(W):
    """Punktabstand und kleinstes Feld je Fels aus der Konfig: hohe Wände brauchen kein Netz mit 0,5 m"""
    global DS,DH,PMIN
    K=kon();DS=DH=float(W.get('netz_m',K.get('netz_m',.5)));PMIN=float(W.get('feld_min_m',K.get('feld_min_m',6.3)))
def wegpunkte_utm(K):
    """Die Verbindungswege aus dem Wegenetz von OpenStreetMap (gesucht mit brouter.de), je Weg eine Linie alle 2 m im Netz der Karte"""
    from pyproj import Transformer
    T=Transformer.from_crs(4326,K['epsg'],always_xy=True);W=json.load(open(os.path.join(V,K['_alt'].get('wege') or 'konfig/wege_%s.json'%K['_schluessel']),encoding='utf8'));o=[]
    for n in K['wege_zwischen']:
        c=np.array(W[n],float);x,y=T.transform(c[:,0],c[:,1]);p=np.stack([x,y],1);d=np.r_[0,np.cumsum(np.hypot(*np.diff(p,axis=0).T))];k=np.r_[True,np.diff(d)>0];s=np.arange(0,d[-1],2.);o.append(np.stack([np.interp(s,d[k],p[k,0]),np.interp(s,d[k],p[k,1])],1))
    return o
def felslinie(K,f):
    """Mitte der Umgebung eines Felsens: die Fußlinie, bei selbst gesuchter Linie zwei Punkte aus der Konfig"""
    return np.array(f.get('fuss') or f['such'],float)+np.array(f['nullpunkt'],float)
def laden_kg(nr):
    import daten as d
    from rasterio.transform import from_origin
    from pyproj import Transformer
    K=konfig(nr);A=arbeit(nr);res=K['res'];TI=Transformer.from_crs(K['epsg'],4326,always_xy=True);W=wegpunkte_utm(K);F=[felslinie(K,f) for f in K['felsen']];alle=np.concatenate(W+F);r=max(f['umkreis_m'] for f in K['felsen'])+K['streifen_m']+50
    x0=math.floor((alle[:,0].min()-r)/100)*100;y1=math.ceil((alle[:,1].max()+r)/100)*100;x1=math.ceil((alle[:,0].max()+r)/100)*100;y0=math.floor((alle[:,1].min()-r)/100)*100;w,h=int((x1-x0)/res),int((y1-y0)/res);ziel=from_origin(x0,y1,res,res);form_=(h,w)
    E=[TI.transform(x,y) for x in (x0,x1) for y in (y0,y1)];B=(min(e[1] for e in E),min(e[0] for e in E),max(e[1] for e in E),max(e[0] for e in E));json.dump(dict(ziel=list(ziel)[:6],form=list(form_),B=B),open(A+'gitter.json','w'));print('Gitter',form_,'Kasten',[round(v,4) for v in B],flush=True)
    px=lambda p:np.round(np.stack([(p[:,0]-x0)/res-.5,(y1-p[:,1])/res-.5],1)).astype(np.int32)
    # Gebiet: um jeden Fels alles bis zum Umkreis, dazu die Wege dazwischen
    E_=np.zeros(form_,'u1');inf=[];NAH=np.full(form_,1e9,'f4')      # liegen Felsen nah beieinander, gehört jede Stelle zum nächsten
    for i,(f,l) in enumerate(zip(K['felsen'],F)):
        m=np.zeros(form_,'u1');cv2.polylines(m,[px(l).reshape(-1,1,2)],False,1,1);p=px(l);R=int(f['umkreis_m']/res);a0,a1=max(p[:,1].min()-R-3,0),p[:,1].max()+R+4;b0,b1=max(p[:,0].min()-R-3,0),p[:,0].max()+R+4;t=ndi.distance_transform_edt(m[a0:a1,b0:b1]==0)
        yy,xx=np.mgrid[a0:a1,b0:b1];rand=R*(1+.10*np.sin(np.arctan2(yy-p[:,1].mean(),xx-p[:,0].mean())*3+i));t2=t*res+f.get('abstand_plus',0);k_=(t<=rand)&(t2<NAH[a0:a1,b0:b1]);NAH[a0:a1,b0:b1][k_]=t2[k_];E_[a0:a1,b0:b1][k_]=i+1      # Rand leicht geschwungen, kein Kreis
    del NAH;nf=len(F);nah=np.zeros(form_,'u1');k=int(K['streifen_m']/res)
    for i in range(nf):
        ii,jj=np.nonzero(E_==i+1);inf.append(dict(nr=i+1,name=K['felsen'][i]['kurz'],zeilen=[int(ii.min()),int(ii.max())+1],spalten=[int(jj.min()),int(jj.max())+1],km2=round(len(ii)*res*res/1e6,3)))
        s=(slice(max(ii.min()-k-2,0),ii.max()+k+3),slice(max(jj.min()-k-2,0),jj.max()+k+3));nah[s]|=(ndi.distance_transform_edt(E_[s]!=i+1)<=k).astype('u1')
    weg=np.zeros(form_,'u1');stk=[];dick=int(round(K['weg_breite_m']/res))
    for l in W:
        t=np.unique(px(l),axis=0,return_index=True)[1]
        for a in range(0,len(l),int(K['weg_einheit_m']/2)):stk.append(l[a:a+int(K['weg_einheit_m']/2)+2])
    for q,l in enumerate(stk):
        m=np.zeros(form_,'u1') if q==0 else m*0;cv2.polylines(m,[px(l).reshape(-1,1,2)],False,1,dick,cv2.LINE_4);m[(E_>0)]=0
        lab,n=ndi.label(m[(s:=(slice(max(px(l)[:,1].min()-5,0),px(l)[:,1].max()+6),slice(max(px(l)[:,0].min()-5,0),px(l)[:,0].max()+6)))])
        if not n:continue
        nr_=len(inf)+1;E_[s][lab>0]=nr_;ii,jj=np.nonzero(lab>0);ii=ii+s[0].start;jj=jj+s[1].start;inf.append(dict(nr=nr_,name='weg',weg=True,zeilen=[int(ii.min()),int(ii.max())+1],spalten=[int(jj.min()),int(jj.max())+1],km2=round(len(ii)*res*res/1e6,3)))
    # nur was in einem Stück zusammenhängt (die Wege kreuzen sich, einzelne Zellen fallen weg)
    n,lab=cv2.connectedComponents((E_>0).astype('u1'),connectivity=4,ltype=cv2.CV_32S);gr=sum(np.bincount(lab[r:r+1024].ravel(),minlength=n) for r in range(0,h,1024));gr[0]=0;print('Stücke',sorted(gr[1:].tolist(),reverse=True)[:6]);E_[(lab!=gr.argmax())]=0;del lab
    dom=nah*np.uint8(2);dom[E_>0]=1;np.save(A+'einheit.npy',E_);np.save(A+'dom.npy',dom);json.dump(inf,open(A+'einheiten.json','w'));np.save(A+'wegstuecke.npy',np.array(stk,dtype=object),allow_pickle=True);print('Einheiten',len(inf),'Fläche km²',round(float((dom==1).sum())*res*res/1e6,2),flush=True)
    c=max(cv2.findContours((dom==1).astype('u1'),cv2.RETR_EXTERNAL,cv2.CHAIN_APPROX_SIMPLE)[0],key=len);c=cv2.approxPolyDP(c,1.5,True)[:,0].astype(float);c=np.concatenate([c,c[:1]])
    # Höhen: grob überall, dann der Laserscan in jeder Kilometerkachel, die das Gebiet berührt
    zg,zl,_=d.dem(*B,K['epsg'],20,hma=False);g=list(zl)[:6];zg=np.nan_to_num(zg,nan=float(np.nanmedian(zg))).astype('f4');z=np.lib.format.open_memmap(A+'z.npy','w+','f4',(h,w))
    xx=(((x0+(np.arange(w)+.5)*res)-g[2])/20-.5).astype('f4')
    for r in range(0,h,1024):      # in Streifen, eine breite Karte mit 1 m passt sonst nicht in den Speicher
        yy=((g[5]-(y1-(np.arange(r,min(h,r+1024))+.5)*res))/20-.5).astype('f4');m_=len(yy)
        for c0 in range(0,w,16000):q=xx[c0:c0+16000];z[r:r+m_,c0:c0+16000]=cv2.remap(zg,np.broadcast_to(q[None],(m_,len(q))).copy(),np.broadcast_to(yy[:,None],(m_,len(q))).copy(),cv2.INTER_LINEAR,borderMode=cv2.BORDER_REPLICATE)
    n=0;fehlt=[]
    for kx in range(int(x0//1000),int(x1//1000)+1):
        for ky in range(int(y0//1000),int(y1//1000)+1):
            a0,a1=max(int((y1-(ky+1)*1000)/res),0),min(int((y1-ky*1000)/res),h);b0,b1=max(int((kx*1000-x0)/res),0),min(int((kx*1000+1000-x0)/res),w)
            if a1<=a0 or b1<=b0 or not (dom[a0:a1,b0:b1]>0).any():continue
            q=dgm1(kx,ky)
            if q is None:fehlt.append((kx,ky));continue
            q=q if res==1 else q.reshape(500,2,500,2).mean((1,3)) if res==2 else cv2.resize(q,None,fx=1/res,fy=1/res,interpolation=cv2.INTER_AREA);oi=a0-int((y1-(ky+1)*1000)/res);oj=b0-int((kx*1000-x0)/res);t=q[oi:oi+a1-a0,oj:oj+b1-b0];ok=np.isfinite(t);z[a0:a1,b0:b1][ok]=t[ok];n+=1
    z.flush();print('Höhen',z.shape,'Kacheln Laserscan',n,'fehlen',fehlt,flush=True)
    lo,la=TI.transform(x0+(c[:,0]+.5)*res,y1-(c[:,1]+.5)*res);json.dump(dict(regel='Umgebung der Felsen (rund 100 m um jeden Fels) und die Wege dazwischen. Im Klettergarten gibt es keine Grenze im Tal.',km2=round(float((dom==1).sum())*res*res/1e6,2),linie=[[round(float(a),5),round(float(b),5),int(round(float(z[int(q),int(p)])))] for a,b,(p,q) in zip(la,lo,c)]),open(A+'grenze.json','w'));print('Randlinie',len(c),'Punkte',flush=True)
    del z,dom,E_
    if not os.path.exists(A+'bild.npy'):
        rb=K['bild_res'];zb=from_origin(x0,y1,rb,rb);info={};fb=(int(h*res//rb),int(w*res//rb));b=d.bild(*B,K['epsg'],zb,fb,monate=K['bild_monate'],info=info)
        leer=b.sum(2)<=0
        if leer.mean()>.01:      # die Karte liegt auf zwei Bahnen des Satelliten: für den leeren Teil noch einmal eigens suchen
            import requests
            ii,jj=np.nonzero(leer);k_=int(np.argmin(np.abs(jj-np.percentile(jj,10))+np.abs(ii-np.median(ii))));lo_,la_=TI.transform(x0+jj[k_]*rb,y1-ii[k_]*rb);q=requests.post('https://earth-search.aws.element84.com/v1/search',json=dict(collections=['sentinel-2-l2a'],intersects=dict(type='Point',coordinates=[lo_,la_]),datetime='2019-01-01T00:00:00Z/2026-10-31T00:00:00Z',limit=100,sortby=[dict(field='properties.eo:cloud_cover',direction='asc')],query={'eo:cloud_cover':{'lt':20}}),timeout=90).json()['features'];tage=[];S2=[]
            for x in q:
                g_=x['properties']['datetime'][:10]
                if int(g_[5:7]) in K['bild_monate'] and g_ not in tage:tage.append(g_)
            for g_ in tage[:4]:
                i2={}
                try:S2.append(d.bild(*B,K['epsg'],zb,fb,zeit=g_+'/'+g_,info=i2,wolken=30));info['aufnahmen']+=i2.get('aufnahmen',[])
                except RuntimeError as e_:print('Bild',g_,repr(e_)[:80])
            S2=np.stack(S2);S2[S2<=0]=np.nan;b2=np.nan_to_num(np.nanmedian(S2,0));ok=(~leer)&(b2.sum(2)>0)
            for c_ in range(3):b2[...,c_]*=np.median(b[ok][:,c_])/np.median(b2[ok][:,c_])      # Helligkeit an die erste Bahn angleichen
            k_=leer&(b2.sum(2)>0);b[k_]=b2[k_];leer&=~k_;print('Bild, leerer Teil danach %.3f'%leer.mean(),flush=True)
        info['datum']='2019 bis 2026, Juni bis September';np.save(A+'bild.npy',b);json.dump(info,open(A+'bild.json','w'),default=str);print('Bild',b.shape,b.dtype,flush=True)
    if not os.path.exists(A+'boden.json'):      # was wächst dort: Umrisse von Wald, Wiese und Fels aus OpenStreetMap. Zehn Meter je Bildpunkt sind für ein Stück von 200 m zu grob
        import requests,xml.etree.ElementTree as ET
        O=[]
        for f,l in zip(K['felsen'],F):
            r=f['umkreis_m']+30;e=[TI.transform(x,y) for x in (l[:,0].min()-r,l[:,0].max()+r) for y in (l[:,1].min()-r,l[:,1].max()+r)];X=ET.fromstring(osm_holen('https://api.openstreetmap.org/api/0.6/map',params=dict(bbox='%f,%f,%f,%f'%(min(v[0] for v in e),min(v[1] for v in e),max(v[0] for v in e),max(v[1] for v in e))),headers={'User-Agent':'MountainMasterResearch/1.0'},timeout=120));N={q.get('id'):(float(q.get('lat')),float(q.get('lon'))) for q in X.findall('node')};WY={q.get('id'):[N[a_.get('ref')] for a_ in q.findall('nd') if a_.get('ref') in N] for q in X.findall('way')}
            def art(t):
                v=(t.get('landuse'),t.get('natural'));return 'Wald' if v[0]=='forest' or v[1] in('wood','scrub') else 'Wiese' if v[0] in('meadow','grass','farmland','farmyard') or v[1] in('grassland','heath') else 'Fels' if v[1] in('bare_rock','rock') else None
            for q in X.findall('way'):
                t={a_.get('k'):a_.get('v') for a_ in q.findall('tag')};k_=art(t)
                if k_ and len(WY[q.get('id')])>3:O.append(dict(art=k_,linien=[WY[q.get('id')]],fels=f['kurz']))
            for q in X.findall('relation'):
                t={a_.get('k'):a_.get('v') for a_ in q.findall('tag')};k_=art(t)
                if k_:O.append(dict(art=k_,relation=q.get('id'),linien=[],fels=f['kurz']))
        for o in O:
            if 'relation' in o:      # große Waldflächen sind Relationen, ihre Ränder einzeln holen
                X=ET.fromstring(osm_holen('https://api.openstreetmap.org/api/0.6/relation/%s/full'%o['relation'],headers={'User-Agent':'MountainMasterResearch/1.0'},timeout=120));N={q.get('id'):(float(q.get('lat')),float(q.get('lon'))) for q in X.findall('node')};WY={q.get('id'):[a_.get('ref') for a_ in q.findall('nd')] for q in X.findall('way')};R=[WY[m.get('ref')] for q in X.findall('relation') if q.get('id')==o['relation'] for m in q.findall('member') if m.get('type')=='way' and m.get('ref') in WY];ring=[]
                while R:      # Stücke zu geschlossenen Ringen verbinden
                    c_=R.pop(0)
                    while c_[0]!=c_[-1]:
                        k_=next((i for i,x in enumerate(R) if x[0]==c_[-1] or x[-1]==c_[-1]),None)
                        if k_ is None:break
                        x=R.pop(k_);c_=c_+(x[1:] if x[0]==c_[-1] else x[::-1][1:])
                    ring.append([N[i] for i in c_ if i in N])
                o['linien']=ring;time.sleep(.5)
        json.dump(O,open(A+'boden.json','w'));print('Boden aus OpenStreetMap',[(o['art'],o['fels'],len(o['linien'])) for o in O],flush=True)
    if not os.path.exists(A+'osm.json'):
        O=dict(punkte=[],wege=[],wasser_flaechen=[],wasser_linien=[])
        for f,l in zip(K['felsen'],F):
            r=f['umkreis_m']+60;e=[TI.transform(x,y) for x in (l[:,0].min()-r,l[:,0].max()+r) for y in (l[:,1].min()-r,l[:,1].max()+r)];q=d.osm_alles(min(v[1] for v in e),min(v[0] for v in e),max(v[1] for v in e),max(v[0] for v in e),1)
            for k_ in O:O[k_]+=q[k_]
        json.dump(O,open(A+'osm.json','w'),default=str);print('OSM',{k_:len(v) for k_,v in O.items()},flush=True)
# ---------- Wandnetz aus dem Laserscan ----------
def abstand(c,mind):
    """Mitten mit Mindestabstand, so nah wie möglich an den gewünschten (kleinste Quadrate, Reihenfolge bleibt)"""
    c=np.asarray(c,float);o=np.argsort(c,kind='stable');v=c[o]-mind*np.arange(len(c));bl=[]
    for x in v:
        bl.append([x,1])
        while len(bl)>1 and bl[-2][0]>bl[-1][0]:b=bl.pop();a=bl.pop();bl.append([(a[0]*a[1]+b[0]*b[1])/(a[1]+b[1]),a[1]+b[1]])
    r=np.concatenate([np.full(n,m) for m,n in bl])+mind*np.arange(len(c));out=np.empty(len(c));out[o]=r;return out
def fusslinie(s,W):
    """Fußlinie im Netz der Karte. Steht in der Konfig nur such, sucht das Programm den Abbruch selbst (eine lange Wand, die ungefähr von West nach Ost läuft und nach Süden schaut)"""
    n0=np.array(W['nullpunkt'],float)
    if W.get('fuss'):return np.array(W['fuss'],float)+n0
    (xa,ya),(xb,yb)=np.array(W['such'],float)+n0;Z=fein(xa-30,min(ya,yb)-60,xb+30,max(ya,yb)+80);oben=max(ya,yb)+80;ab=ndi.uniform_filter(ndi.maximum_filter(Z,(5,3))-ndi.minimum_filter(Z,(5,3)),(3,5));x=np.arange(xa,xb,2.);y=[]
    for q in x:
        j=int(q-(xa-30));soll=np.interp(q,[xa,xb],[ya,yb]) if not W.get('mitte') else np.interp(q-n0[0],*zip(*W['mitte']))+n0[1];i=np.arange(ab.shape[0]);yy=oben-i-.5;g=ab[:,j]*np.exp(-((yy-soll)/14)**2);y.append(yy[int(np.argmax(g))])
    y=ndi.gaussian_filter1d(ndi.median_filter(np.array(y),9),2.);t=np.gradient(np.stack([x,y],1),axis=0);t/=np.linalg.norm(t,axis=1)[:,None];return np.stack([x,y],1)+6*np.stack([t[:,1],-t[:,0]],1)      # 6 m vor die Wand (rechts der Laufrichtung, die Wand liegt links)
def wand(s,W,wi):
    """Wandnetz eines Felsens: Säulen alle 1 m entlang der Fußlinie, waagerecht in den Fels, je Höhe der Punkt, an dem der Laserscan diese Höhe erreicht.
    Wer vor der Wand steht, läuft die Fußlinie von links nach rechts ab, der Fels liegt also links der Laufrichtung."""
    if W.get('ohne_netz'):return None      # eine Platte unter rund 55 Grad zeigt das Gelände mit 1 m genau genug
    netz_fuer(W);nab=int(W.get('absatz_m',2)*4)
    p=fusslinie(s,W);zu=bool(W.get('rund'))
    if zu:p=np.concatenate([p,p[:1]])
    d=np.r_[0,np.cumsum(np.hypot(*np.diff(p,axis=0).T))];nu=int(d[-1]/DS)+(0 if zu else 1);ss=np.arange(nu)*DS*(d[-1]/DS/nu if zu else 1);md='wrap' if zu else 'nearest';B=np.stack([np.interp(ss,d,p[:,k]) for k in (0,1)],1);gl=W.get('glatt',2.)
    B=np.stack([ndi.gaussian_filter1d(B[:,k],gl/2/DS,mode=md) for k in (0,1)],1);t=np.roll(B,-1,0)-np.roll(B,1,0) if zu else np.gradient(B,axis=0);n=np.stack([-t[:,1],t[:,0]],1);n=np.stack([ndi.gaussian_filter1d(n[:,k]/np.linalg.norm(n,axis=1),gl/DS,mode=md) for k in (0,1)],1);n/=np.linalg.norm(n,axis=1)[:,None]      # n zeigt in den Fels (links)
    if W.get('oben'):      # zu jedem Punkt der Fußlinie ein Punkt an der Oberkante: so laufen die Säulen an runden Pfeilern nicht übereinander
        o_=np.array(W['oben'],float)+np.array(W['nullpunkt'],float);o_=np.concatenate([o_,o_[:1]]) if zu else o_;O_=np.stack([np.interp(ss,d,o_[:,k]) for k in (0,1)],1);O_=np.stack([ndi.gaussian_filter1d(O_[:,k],4/DS,mode=md) for k in (0,1)],1);n=O_-B;weit=np.linalg.norm(n,axis=1);n/=weit[:,None]
    r=max(45,float(W.get('tiefe',16))+10);x0,y0=np.floor(B.min(0))-r;x1,y1=np.ceil(B.max(0))+r;Z=fein(x0,y0,x1,y1);bei=lambda x,y:ndi.map_coordinates(Z,[y1-y-.5,x-x0-.5],order=1,mode='nearest')
    T=float(W.get('tiefe',16));tt=np.arange(-1.,T,.25);P=bei(B[:,0,None]+n[:,0,None]*tt,B[:,1,None]+n[:,1,None]*tt);k=4;gr=np.zeros_like(P);gr[:,k:-k]=(P[:,2*k:]-P[:,:-2*k])/(2*k*.25);u0=np.zeros(nu);u1=np.zeros(nu);ia=np.zeros(nu,int);ib=np.zeros(nu,int);steil=W.get('ab_steigung',1.25)
    for u in range(nu):      # steiler Teil der Säule: Stücke ab rund 50 Grad, Absätze bis 2 m dazwischen gehören dazu, das höchste zählt
        m=gr[u]>steil;
        if W.get('oben') and W.get('oben_plus') is not None:m=m&(tt<weit[u]+W['oben_plus'])      # die Säule endet kurz hinter ihrem Punkt an der Oberkante
        m=ndi.binary_closing(np.pad(m,nab+4),np.ones(nab+1))[nab+4:-nab-4];l,c=ndi.label(m)
        if not c:ia[u]=ib[u]=len(tt)//2;continue
        o=[(q[0].start,q[0].stop-1) for q in ndi.find_objects(l)];a,b=max(o,key=lambda q:P[u,q[1]]-P[u,q[0]]);ia[u],ib[u]=max(a-1,0),min(b+1,len(tt)-1)
    fu=P[np.arange(nu),ia];ob=P[np.arange(nu),ib]
    def glatt(v,lo):      # keine einzelnen Zacken, sonst entstehen Schlitze im Netz
        k=lambda m:int(m/DS)//2*2+1;v=ndi.median_filter(v,k(5),mode=md);return ndi.grey_closing(v,k(7),mode=md) if lo else ndi.grey_opening(v,k(7),mode=md)
    fu2=glatt(fu,False)-SCHUERZE
    # Oberkante: nie höher als der Fels (sonst stehen oben Platten in der Luft) und nirgends steiler als 2 zu 1, dann gibt es weder Zacken noch Schlitze
    ob2=ndi.median_filter(ob,int(1.5/DS)//2*2+1,mode=md);kk=np.arange(-int(8/DS),int(8/DS)+1);ob2=np.min([np.roll(ob2,q) if zu else ob2[np.clip(np.arange(nu)-q,0,nu-1)] for q in kk]+W.get('flanke',2.)*DS*np.abs(kk)[:,None],0);ob2=np.minimum(ndi.gaussian_filter1d(ob2,.8/DS,mode=md),ob+.25)
    h0=math.floor(fu2.min());nv=int((math.ceil(ob2.max())-h0)/DH)+1;hh=h0+np.arange(nv)*DH;g=(hh[:,None]>=fu2[None])&(hh[:,None]<=ob2[None])
    hoch=ob2-fu2;mind=W.get('mind_hoehe',7.5);gut=hoch>=mind;l,c=ndi.label(gut)
    if zu:gut[:]=True
    else:
        o=max(ndi.find_objects(l),key=lambda q:hoch[q[0]].sum())[0];gut[:]=False;gut[o]=True
    if os.environ.get('MM_DBG'):print('hoch',[(int(ss[q]),int(hoch[q]),int(ob[q]),int(fu[q])) for q in range(0,nu,8)],'gut',np.flatnonzero(gut)[[0,-1]])
    g&=gut[None];WT=np.full((nv,nu),np.nan)
    for u in np.flatnonzero(gut):
        a,b=ia[u],ib[u];a=max(0,a-6);b=min(len(tt)-1,b+6);env=np.maximum.accumulate(P[u,a:b+1])+1e-4*np.arange(b-a+1);WT[:,u]=np.interp(hh,env,tt[a:b+1])
    WT0=np.where(np.isfinite(WT),WT,np.nanmedian(WT))
    if (~gut).any():ug=np.flatnonzero(gut);WT0=WT0[:,ug[np.abs(np.arange(nu)[:,None]-ug[None]).argmin(1)]]
    we_=W.get('weich',.7);WT=ndi.gaussian_filter(WT0,(we_/DH,we_/DS),mode=('nearest',md));sl=slice(None) if zu else slice(int(np.flatnonzero(gut)[0]),int(np.flatnonzero(gut)[-1])+1)
    WT,g,ss_,B,n=WT[:,sl],g[:,sl],ss[sl],B[sl],n[sl];nu=g.shape[1];zl=np.flatnonzero(g.any(1));WT,g,hh=WT[zl[0]:zl[-1]+1],g[zl[0]:zl[-1]+1],hh[zl[0]:zl[-1]+1];nv=len(hh);ZZ=np.broadcast_to(hh[:,None],g.shape).astype('f4')
    # Randpunkte des Netzes müssen auf der Geländefläche der Karte liegen (so misst es die Prüfung): was daneben liegt, fällt mit ein paar Säulen Rand weg
    a_=s.aff
    for _ in range(60):
        rd=g&~(np.pad(g,1)[2:,1:-1]&np.pad(g,1)[:-2,1:-1]&np.pad(g,1)[1:-1,2:]&np.pad(g,1)[1:-1,:-2]);v_,u_=np.nonzero(rd);t_=WT[v_,u_];x=((B[u_,0]+n[u_,0]*t_-a_[2])/a_[0]-.5);y=((B[u_,1]+n[u_,1]*t_-a_[5])/a_[4]-.5);i,j=y.astype(int),x.astype(int);Q=np.stack([s.z[i,j],s.z[i+1,j],s.z[i,j+1],s.z[i+1,j+1]]);h_=hh[v_];zt=h_<Q.min(0)-DH-2.;zh=h_>Q.max(0)+DH+2.
        if _>0 and not (zt|zh).any():break      # der erste Durchgang läuft immer, damit auch ohne Wegschneiden keine schmalen Kerben (Schlitze) bleiben
        for k in np.flatnonzero(zt|zh):
            uu=np.arange(u_[k]-1,u_[k]+2)%nu if zu else slice(max(0,u_[k]-1),u_[k]+2)
            s_=np.flatnonzero(g[:,u_[k]])
            if not len(s_):continue
            if v_[k]-s_[0]<s_[-1]-v_[k]:g[:v_[k]+1,uu]=False      # weg kommt die kürzere Seite
            else:g[v_[k]:,uu]=False
        for _q in range(nv):      # auch nach dem Wegschneiden ist die Oberkante nirgends steiler, sonst entstehen Schlitze
            ob_=np.where(g.any(0),nv-1-np.argmax(g[::-1],0),-1);un_=np.where(g.any(0),np.argmax(g,0),nv);m_=max(1,int(round(W.get('flanke',2.))));lk=np.roll(ob_,1);re=np.roll(ob_,-1)
            if not zu:lk[0]=re[-1]=nv+9
            lk[lk<0]=nv+9;re[re<0]=nv+9;gr=np.minimum(lk,re)+m_
            en=np.where(ob_<0,nv+9,ob_);ker=ndi.maximum_filter1d((ndi.grey_closing(en,5,mode=md)>en).astype('u1'),5,mode=md)>0;gr=np.where(ker,np.minimum(gr,ndi.minimum_filter1d(en,5,mode=md)),gr);zuv=ob_>gr      # Kerben sind unten mindestens fünf Säulen breit
            uf=np.where(un_>=nv,-9,un_);lk=np.roll(uf,1);re=np.roll(uf,-1)      # dasselbe am Wandfuß
            if not zu:lk[0]=re[-1]=-9
            gu=np.maximum(lk,re)-m_;ker=ndi.maximum_filter1d((ndi.grey_opening(uf,5,mode=md)<uf).astype('u1'),5,mode=md)>0;gu=np.where(ker,np.maximum(gu,ndi.maximum_filter1d(uf,5,mode=md)),gu);zuu=(uf<gu)&(uf>=0)
            if not (zuv.any() or zuu.any()):break
            g&=(np.arange(nv)[:,None]<=np.where(zuv,gr,nv)[None])&(np.arange(nv)[:,None]>=np.where(zuu,gu,-1)[None])
        z_=g.sum(0)*DH
        if not zu:
            l,c=ndi.label(z_>=mind-1)
            if c>1 and os.environ.get('MM_DBG'):print('teilt',_,[(q[0].start,q[0].stop) for q in ndi.find_objects(l)],[(int(a),float(hh[b])) for a,b in zip(u_[zt|zh],v_[zt|zh])][:12])
            o=max(ndi.find_objects(l),key=lambda q:z_[q[0]].sum())[0];g[:,:o.start]=False;g[:,o.stop:]=False
    if not zu and not g.any(0).all():uu=np.flatnonzero(g.any(0));sl=slice(uu[0],uu[-1]+1);WT,g,ss_,B,n,ZZ=WT[:,sl],g[:,sl],ss_[sl],B[sl],n[sl],ZZ[:,sl];nu=g.shape[1]
    zl=np.flatnonzero(g.any(1));WT,g,hh,ZZ=WT[zl[0]:zl[-1]+1],g[zl[0]:zl[-1]+1],hh[zl[0]:zl[-1]+1],ZZ[zl[0]:zl[-1]+1];nv=len(hh)
    l,c=ndi.label(g)
    if c>1:g=l==np.bincount(l[l>0]).argmax()
    # Kappe: die oberste Zeile liegt ein Stück hinter der Kante auf dem Fels, auf einem schmalen Turm höchstens bis zum höchsten Punkt
    WS=WT.copy();obv=np.array([np.flatnonzero(g[:,u])[-1] for u in range(nu)]);k_=np.zeros(nu)
    for u in range(nu):
        t_=WT[obv[u],u]+np.arange(.25,KAPPE+.01,.25);z_=bei(B[u,0]+n[u,0]*t_,B[u,1]+n[u,1]*t_);z0_=hh[obv[u]];ok=np.flatnonzero((z_<z0_-1.2)|(z_>z0_+1.6));e_=ok[0] if len(ok) else len(t_);k_[u]=t_[e_-1]-WT[obv[u],u] if e_ else 0
        if zu and e_:k_[u]=min(k_[u],t_[int(np.argmax(z_[:e_]))]-WT[obv[u],u]+.5)
    k_=ndi.gaussian_filter1d(ndi.minimum_filter1d(k_,3,mode=md),1.,mode=md)
    dn=(np.roll(n,-1,0)-np.roll(n,1,0) if zu else np.gradient(n,axis=0)*2);dB=(np.roll(B,-1,0)-np.roll(B,1,0) if zu else np.gradient(B,axis=0)*2);lB=np.hypot(*dB.T)+1e-6;kr=np.maximum(-(dn*dB).sum(1)/lB**2,1e-3);k_=np.clip(np.minimum(k_,.9/kr-WT[obv,np.arange(nu)]),0,None)      # an engen Ecken laufen die Säulen zusammen, dort endet die Kappe vor dem Schnittpunkt
    # die Kappe biegt sich auf den obersten 1,5 m nach hinten, überall in derselben Tiefe unter der wahren Kante, sonst gäbe es Rippen
    oc=np.clip(ndi.gaussian_filter1d(obv.astype(float),2.,mode=md)*DH,(obv-.2)*DH,(obv+1)*DH);an=np.clip((np.arange(nv)[:,None]*DH-(oc[None]-1.5))/1.,0,1);an[obv,np.arange(nu)]=1
    WT=WT+an*k_[None];n1=np.maximum(np.roll(obv,1),np.roll(obv,-1)) if zu else np.maximum(np.r_[obv[0],obv[:-1]],np.r_[obv[1:],obv[-1]])
    kante=np.stack([B[:,q]+n[:,q]*WT[obv,np.arange(nu)] for q in (0,1)],1);vers=np.zeros((2,)+g.shape)
    for u in range(nu):      # neben einer höheren Säule läuft die Kante schräg zu deren oberstem Punkt hinauf statt in Stufen
        o_=[q%nu if zu else q for q in (u-1,u+1) if zu or 0<=q<nu];o_=max(o_,key=lambda q:obv[q])
        for v in range(obv[u]+1,n1[u]+1):
            f_=(v-obv[u])/(obv[o_]-obv[u]);WT[v,u]=WT[obv[u],u];g[v,u]=True;WS[v,u]=WS[obv[u],u];vers[:,v,u]=(kante[o_]-kante[u])*f_
    # Steilheit aus dem Verlauf der Säule, tiefer als die Nachbarschaft heißt Rinne oder Verschneidung
    dt=np.gradient(ndi.gaussian_filter1d(WS,1./DH,axis=0),axis=0)/DH;st=np.degrees(np.arctan2(1.,np.maximum(dt,0))).astype('f4');st[~g]=0
    tief=(ndi.gaussian_filter1d(WS,1.5/DS,axis=1,mode=md)-ndi.gaussian_filter1d(WS,9/DS,axis=1,mode=md));tief=np.where(g,tief,0).astype('f4')
    import bau as BA
    sm=np.broadcast_to(ss_[None],g.shape).astype('f4');riss=BA.rausch(sm/9.,ZZ/5.,48+wi)*.6+BA.rausch(sm/21.,ZZ/3.,57+wi)*.4      # Kalk: Löcher und waagerechte Bänder, geschätzt
    w=dict(name=W['name'],kurz=W['kurz'],W=W,nu=nu,nv=nv,ds=float(ss[1]-ss[0]),dh=DH,h0=float(hh[0]),s0=float(ss_[0]),g=g,Z=ZZ,WT=WT,B=B,nn=n,steil=st,form=tief,riss=riss,grat=np.zeros(g.shape,bool),gest=np.zeros(g.shape,'u1'),fest=np.full(g.shape,s.K['gestein']['fest'],'u1'),sm=sm,wi=wi,zu=zu,fest_form=True,vers=vers,kante_xy=B+n*WS[obv,np.arange(nu)][:,None])
    lage(s,w,WT);nu_=np.stack([n[:,0],-n[:,1]],1);w['nor']=nu_.astype('f4');bl=W['blick'] if 'blick' in W else int(round(math.degrees(math.atan2(n[:,0].sum(),n[:,1].sum()))))%360;W['ansichten']=[dict(name=W['name'],blick_grad=bl,s=[round(float(ss_[0]),1),round(float(ss_[-1]),1)])];felder_teilen(s,w);return w
def lage(s,w,WT):
    """Punkte im Raster der Karte (x nach Osten, y nach Süden) aus der Tiefe je Säule"""
    a=s.aff;X=w['B'][None,:,0]+w['nn'][None,:,0]*WT+w['vers'][0];Y=w['B'][None,:,1]+w['nn'][None,:,1]*WT+w['vers'][1];w['X']=(((X-a[2])/a[0]-.5)*s.res).astype('f4');w['Y']=(((Y-a[5])/a[4]-.5)*s.res).astype('f4');w['X'][~w['g']]=np.nan;w['Y'][~w['g']]=np.nan
    w['flaeche']=form.wandflaeche(w['X'],w['Y'],w['g'],w['ds'],w['dh'])
def ruhig(z):
    """Nur für die Ausgabe: steile Blöcke ohne Netz (Neigung über rund 45 Grad) leicht geglättet, sonst stehen dort bei 1 m Gitter Sägezähne"""
    z=np.array(z,'f4');gx=cv2.Sobel(z,cv2.CV_32F,1,0,scale=.125);gy=cv2.Sobel(z,cv2.CV_32F,0,1,scale=.125);m=np.clip((np.hypot(gx,gy)-.9)/.6,0,1);m=cv2.GaussianBlur(m,(0,0),1.);return z+m*(cv2.GaussianBlur(z,(0,0),.9)-z)
def unterbau(s):
    """Gelände unter und direkt vor den Netzen: das Gitter der Karte (2 m) ist für kleine Felsen zu grob, seine schrägen Dreiecke schauten neben und vor der feinen Wand heraus.
    Unter dem Netz liegt es deshalb tiefer als die Wand (tiefster Punkt des Laserscans im Umkreis von 2,5 m, nie unter dem Wandfuß), vor dem Fuß zählt nur der Boden und nicht der Fels daneben.
    Rückgabe Fenster und Höhen für die Ausgabe. Felder und Werte ändern sich nicht."""
    z=ruhig(s.z);z_ruhig=z.copy();a=s.aff;res=s.res
    for w in s.W:
        g=w['g'];zu=w['zu'];nu=w['nu'];un=np.argmax(g,0);iu=np.arange(nu);fx,fy=w['X'][un,iu],w['Y'][un,iu];ks=int(round(SCHUERZE/w['dh']));uf=np.minimum(un+ks,g.shape[0]-1);fx=np.where(np.isfinite(w['X'][uf,iu]),w['X'][uf,iu],fx);fy=np.where(np.isfinite(w['Y'][uf,iu]),w['Y'][uf,iu],fy);fz=w['h0']+uf*w['dh']      # Wandfuß ohne Schürze
        x0,x1=np.nanmin(w['X'])-12,np.nanmax(w['X'])+12;y0,y1=np.nanmin(w['Y'])-12,np.nanmax(w['Y'])+12;j0,j1=max(1,int(x0/res)),min(s.nx-2,int(x1/res)+1);i0,i1=max(1,int(y0/res)),min(s.ny-2,int(y1/res)+1);ii,jj=np.mgrid[i0:i1,j0:j1];px,py=jj*res,ii*res
        ue=np.round(a[2]+(j0+.5)*a[0]-8);un_=np.round(a[5]+(i1+.5)*a[4]-8);Z=fein(ue,un_,np.round(a[2]+(j1+.5)*a[0]+8),np.round(a[5]+(i0+.5)*a[4]+8));zo=un_+Z.shape[0];mi=ndi.minimum_filter(Z,footprint=np.hypot(*np.mgrid[-3:4,-3:4])<=(1.05 if s.res<=1 else 2.6))
        E=a[2]+(jj+.5)*a[0];N=a[5]+(ii+.5)*a[4];q=lambda A,o=1:ndi.map_coordinates(A,[zo-N-.5,E-ue-.5],order=o,mode='nearest');tief=q(mi);kl=q(ndi.minimum_filter(Z,3) if res>1 else Z)
        d,k=cKDTree(np.stack([fx,fy],1)).query(np.stack([px.ravel(),py.ravel()],1));d=d.reshape(px.shape);k=k.reshape(px.shape);v=(px-fx[k])*w['nor'][k,0]+(py-fy[k])*w['nor'][k,1]      # v: wie weit hinter der Fußlinie
        netz=np.zeros(s.z.shape,'u1');s.fuellen(netz,w);netz=netz[i0:i1,j0:j1]>0;rand=np.minimum(k,nu-1-k)*w['ds']<(1.6 if zu else 2.)
        alt=z[i0:i1,j0:j1];neu=alt.copy();unter=(netz|((v>0)&(d<1.5*res)))&~rand;neu[unter]=np.minimum(alt,np.maximum(fz[k]-.4,tief-w['W'].get('_unterbau_m',.2)))[unter];vor=(~netz)&(v<=.3)&(d<2*res)&~(rand&(v>0));neu[vor]=np.minimum(alt,np.minimum(kl+.2,fz[k]+.3))[vor]
        kb=w['kante_xy'];kx=((kb[:,0]-a[2])/a[0]-.5)*res;ky=((kb[:,1]-a[5])/a[4]-.5)*res;kq=cKDTree(np.stack([kx,ky],1)).query(np.stack([px.ravel(),py.ravel()],1))[1].reshape(px.shape);hd_=(px-kx[kq])*w['nor'][kq,0]+(py-ky[kq])*w['nor'][kq,1];hint=unter&(hd_>w['W'].get('_kante_m',.1));neu[hint]=alt[hint]      # hinter der Oberkante bleibt der Fels stehen, sonst schaut man von hinten in eine hohle Schale
        if w['W'].get('_kante_m'):kz_=w['h0']+(g.shape[0]-1-np.argmax(g[::-1],0))*w['dh'];f_=np.where(alt>kz_[kq]-4,np.clip((w['W']['_kante_m']-hd_)/1.5,0,1),1.)[unter];neu[unter]=alt[unter]+(neu[unter]-alt[unter])*f_      # vor der Oberkante taucht das Gelände allmählich unter das Netz, sonst steht oben eine Reihe Zacken
        rd=g&~(np.pad(g,1)[2:,1:-1]&np.pad(g,1)[:-2,1:-1]&np.pad(g,1)[1:-1,2:]&np.pad(g,1)[1:-1,:-2]);v_,u_=np.nonzero(rd);h_=w['h0']+v_*w['dh'];yi,xi=(w['Y'][v_,u_]/res).astype(int)-i0,(w['X'][v_,u_]/res).astype(int)-j0;ok=(yi>=0)&(xi>=0)&(yi<neu.shape[0]-1)&(xi<neu.shape[1]-1)
        for y_,x_,q_ in zip(yi[ok],xi[ok],h_[ok]):      # am Rand des Netzes muss das Gelände bis zur Wand reichen
            t_=neu[y_:y_+2,x_:x_+2]
            if q_>t_.max()+w['dh']+2.5:np.maximum(t_,np.minimum(np.maximum(alt[y_:y_+2,x_:x_+2]+4,s.z[i0+y_:i0+y_+2,j0+x_:j0+x_+2]),q_-.3),out=t_)
            if q_>t_.max()+w['dh']+2.8:t_[np.unravel_index(int(np.argmax(t_)),t_.shape)]=q_-w['dh']-2.8      # reicht das nicht, kommt wenigstens die höchste Ecke bis knapp unter die Kante
        for y_,x_,q_ in zip(yi[ok],xi[ok],h_[ok]):      # an einer senkrechten Wand liegen Fuß und Oberkante über derselben Zelle: am Fuß bleibt wenigstens eine Ecke unten
            t_=neu[y_:y_+2,x_:x_+2]
            if q_<t_.min()-w['dh']-2.8:t_[np.unravel_index(int(np.argmin(t_)),t_.shape)]=q_+w['dh']+2.8
        z[i0:i1,j0:j1]=neu
    s.z_netz=np.abs(z-z_ruhig)>.001      # hier hat ein Netz das Gelände geändert, das gilt vor dem Fenster eines Nachbarfelsens
    return z
def gelaende_stueckweise(O,z,ids,dom,res,bild=None,bild_bis=-1,bild_kb=10):
    """Schreibt die Pyramide wie packung.gelaende (MMK2), aber Kachel für Kachel, damit eine 34 km breite Karte mit 1 m in den Speicher passt.
    Fein ist alles im Stück und in seinem Streifen, sonst zählt die grobe Stufe. Kacheln gibt es nur, wo dom über null ist."""
    import packung as PK
    KA=PK.KACHEL;ny,nx=z.shape;nst=PK.stufen_zahl(nx,ny);z0=float(math.floor(min(float(z[r:r+2048].min()) for r in range(0,ny,2048))/10)*10-10);zs=.1;stufen=[];vorh={};mb=0;zahl=[];eltern={};k10=max(1,int(10/res))
    for s_ in range(nst):
        f=2**(nst-1-s_);n_y=len(range(0,ny,f));n_x=len(range(0,nx,f));stufen.append(dict(stufe=s_,res=float(res*f),nx=n_x,ny=n_y));vorh[str(s_)]=[];im=None
        if bild is not None and s_<=bild_bis:im=cv2.resize(bild,(math.ceil(nx/f),math.ceil(ny/f)),interpolation=cv2.INTER_AREA if f>bild_kb else cv2.INTER_LINEAR)
        neu={};n0=nn=0
        for Y in range(math.ceil((n_y-1)/KA)):
            for X in range(math.ceil((n_x-1)/KA)):
                a0,a1=Y*KA*f,min(ny,(Y*KA+KA)*f+1);b0,b1=X*KA*f,min(nx,(X*KA+KA)*f+1)
                if not (dom[a0:a1,b0:b1]>0).any():continue
                hz=np.empty((len(range(a0,a1,f)),len(range(b0,b1,f))),'f4');st=max(f,1024//f*f)
                for r in range(a0,a1,st):      # Mittel über f mal f, jeder f-te Punkt, in Streifen
                    e=min(a1,r+st);p0,p1=max(0,r-f),min(ny,e+f);q0,q1=max(0,b0-f),min(nx,b1+f);t=np.asarray(z[p0:p1,q0:q1]);t=cv2.blur(t,(f,f),borderType=cv2.BORDER_REPLICATE) if f>1 else t;t=t[r-p0:e-p0:f,b0-q0:b1-q0:f];hz[(r-a0)//f:(r-a0)//f+len(t)]=t
                pad=lambda a:np.pad(a,((0,KA+1-a.shape[0]),(0,KA+1-a.shape[1])),mode='edge');qt=np.round((pad(hz).astype('f8')-z0)/zs).astype(np.int64);it=pad(ids[a0:a1:f,b0:b1:f]);assert qt.min()>=0 and qt.max()<65536
                if s_==0:rek=qt;d=PK.mmk2(qt,it,z0,zs)
                else:
                    e=eltern[(X//2,Y//2)];h0=(X&1)*256;v0=(Y&1)*256;pr=PK.hoch(e[v0:v0+257,h0:h0+257]);r=qt-pr
                    if s_>nst-3:      # grob ist zwei Stufen unter der feinsten
                        m_=max(1,k10//f);o1,o2=max(0,a0//f-m_)*f,max(0,b0//f-m_)*f;nah=pad(cv2.dilate((dom[o1:a1+m_*f:f,o2:b1+m_*f:f]>0).astype('u1'),np.ones((2*m_+1,)*2,'u1'))[(a0-o1)//f:,(b0-o2)//f:][:hz.shape[0],:hz.shape[1]]);r[nah==0]=0;n0+=int((nah==0).sum())
                    nn+=r.size;rek=pr+r;d=PK.mmk2(rek,it,z0,zs,e,X,Y)
                if s_<nst-1:neu[(X,Y)]=rek
                open(O+'gelaende/%d_%d_%d.mmk'%(s_,X,Y),'wb').write(d);mb+=len(d);vorh[str(s_)].append([X,Y])
                if im is not None:fn=O+'gelaende/%d_%d_%d.jpg'%(s_,X,Y);cv2.imwrite(fn,PK.ausschnitt(im,X,Y,KA)[:KA,:KA],[cv2.IMWRITE_JPEG_QUALITY,84]);mb+=os.path.getsize(fn)
        eltern=neu;zahl.append(dict(stufe=s_,kacheln=len(vorh[str(s_)]),ohne_eigene_hoehe=round(n0/max(nn,1),3)));print('Stufe',s_,'Kacheln',len(vorh[str(s_)]),flush=True)
    return stufen,vorh,z0,zs,mb,zahl,dict(fein=1.,mittel=0.,grob=0.)
def mass(w,lab=None):
    lab=w['lab'] if lab is None else lab;g=lab>=0;l=lab[g];n=int(l.max())+1;S,lo,hi=form.summen(l,w['X'][g],w['Y'][g],w['Z'][g],w['flaeche'][g],n);return form.masse(S,lo-DH/2,hi+DH/2)
def recherche(s,W):
    """Recherche eines Felsens. Nennen mehrere Felsen dieselbe Datei, bekommt jeder nur seine Routen (linien, wand). Verweise gehen mit ihrem Ziel, Orte und Routen ohne Wand gehören zum ersten"""
    D=json.load(open(os.path.join(WURZEL,'recherche','massiv_%02d'%s.K['nr'],W['recherche']+'.json'),encoding='utf8'));D['ziel']=W.get('ziel',D['ziel']);G=[q for q in s.K['felsen'] if q['recherche']==W['recherche']]
    if len(G)<2:return D
    N={k:i for i,q in enumerate(G) for k in [q['kurz']]+[x.get('kurz') for x in q.get('teile',[])]};ich=next(i for i,q in enumerate(G) if q['kurz']==W['kurz']);L=s.K['linien']
    def zu(i,n=0):
        l=L.get(i)
        if isinstance(l,str) and l.startswith('folgt:') and n<5:return zu(l[6:],n+1)
        return N.get(str(l.get('wand') or l.get('fels')).split(':')[0],0) if isinstance(l,dict) else 0
    return dict(D,routen=[r for r in D['routen'] if zu(r['id'])==ich],orte=D['orte'] if ich==0 else [])
def saeule_bei(s,w,xy):
    q=np.array(xy,float)+np.array(w['W']['nullpunkt'],float);u=int(np.argmin(np.hypot(*(w['B']-q).T)));return u
def felder_teilen(s,w):
    """Streifen nebeneinander, darin Felder übereinander. Um jede echte Route ein Streifen, dazwischen beginnt ein neuer dort, wo der Fels sich ändert (Kante oder Rinne),
    übereinander dort, wo die Wand flacher wird. Kein Feld unter 7 m."""
    g=w['g'];nv,nu=g.shape;W=w['W'];X=np.nan_to_num(w['X']);oben=np.array([np.flatnonzero(g[:,u])[-1] if g[:,u].any() else 0 for u in range(nu)]);unten=np.array([np.flatnonzero(g[:,u])[0] if g[:,u].any() else 0 for u in range(nu)]);hoch=(oben-unten+1)*DH
    v7=(unten+.75*(oben-unten)).astype(int);xm=np.stack([w['X'][v7,np.arange(nu)],w['Y'][v7,np.arange(nu)]],1);q=np.r_[0,np.cumsum(np.hypot(*np.diff(xm,axis=0).T))];L=float(q[-1])+DS      # wahre Breite in der Wand, in der Mitte gemessen
    ro=W.get('streifen',[]);c=np.array([q[saeule_bei(s,w,r['bei'])] for r in ro],float);br=W.get('breite',PMIN+.4);soll=c.copy()
    # Knicke der Wand: Kanten und Rinnen, dort beginnt am liebsten ein neuer Streifen
    kn=np.abs(ndi.gaussian_filter1d(np.nanmean(np.where(g,w['form'],np.nan),0),1./DS));kn=kn/max(kn.max(),1e-6);wert=np.interp(np.arange(0,L,.5),q,kn);gr=lambda lo,hi:(lo+hi)/2 if hi<=lo else (lambda a:a[int(np.argmax(np.interp(a,np.arange(0,L,.5),wert)))])(np.arange(lo,hi+.01,.5))
    if len(c):c=np.clip(abstand(np.clip(c,br/2,L-br/2),br),br/2,None);u_=max(0,c.max()+br/2-L);c=-abstand(-np.minimum(c,L-br/2),br) if u_>0 else c
    ecken=[0.];o=np.argsort(c) if len(c) else [];name=[]
    def luecke(a,b):      # a bis b mit Streifen von rund 11 m füllen
        n=int(round((b-a)/W.get('breite_m',11.))) if b-a>=PMIN+.2 else 0
        if n==0 and b-a>=PMIN+.2:n=1
        for k in range(1,n):x=a+(b-a)*k/n;ecken.append(gr(x-1.6,x+1.6));name.append(None)
        if n:ecken.append(b);name.append(None)
        return n
    for i,k in enumerate(o):
        a=ecken[-1];l_=c[k]-br/2
        if i==0 or True:
            if l_-a>=PMIN+.2:luecke(a,l_)
        nach=c[o[i+1]]-br/2 if i+1<len(o) else L;r_=c[k]+br/2
        if nach-r_<PMIN+.2:r_=(r_+nach)/2 if i+1<len(o) else L
        ecken.append(r_);name.append(ro[k]['name'])
    if L-ecken[-1]>=PMIN+.2:luecke(ecken[-1],L)
    zz=np.arange(nv);rel=(zz[:,None]-unten[None])/np.maximum(oben-unten,1)[None];st_=np.where(g,w['steil'],np.nan)
    def bilden(ecken,reihen):
        """Felder aus den Streifengrenzen und der Zahl der Reihen je Streifen (None heißt so viele, wie passen)"""
        ek=np.array(ecken,float);ek[-1]=L+1;N=len(ek)-1;wob=np.stack([(bau_rausch(zz*DH/6.,np.full(nv,round(ek[k]*2)*.7),7+w['wi'])-.5)*1.2 for k in range(N+1)],1);wob[:,0]=wob[:,-1]=0      # keine schnurgeraden Grenzen
        lab=np.full(g.shape,-1,np.int32);sn=np.stack([np.clip(np.searchsorted(ek+wob[v],q,side='right')-1,0,N-1) for v in range(nv)]);num=0;S=[]
        for k in range(N):
            uu=np.flatnonzero((sn==k).any(0));sl=slice(uu[0],uu[-1]+1) if len(uu) else slice(0,1);m=(sn[:,sl]==k)&g[:,sl];ho=hoch[sl];hm=float(np.median(ho[m.any(0)])) if m.any() else 0;nr=len(W['reihen_z'])+1 if W.get('reihen_z') else reihen[k] or (int(np.clip(round(hm/W['hoehe_m']),1,40)) if W.get('hoehe_m') else int(np.clip(hm//PMIN,1,5)));rl=rel[:,sl];gr_=[0.]
            if nr>1:
                fl=np.array([np.nanmean(a_) if np.isfinite(a_).any() else 90 for a_ in (np.where(m&(np.abs(rl-t_)<.04),st_[:,sl],np.nan) for t_ in np.linspace(0,1,21))])
                for j in range(1,nr):      # Reihen trennen sich an einem Absatz, wenn einer in der Nähe ist
                    t_=j/nr;sp=max(0.,min(1/nr-PMIN/hm,.5/nr));kand=np.linspace(max(t_-sp/2,0),t_+sp/2,7);gr_.append(float(kand[int(np.argmin(np.interp(kand,np.linspace(0,1,21),fl)+np.abs(kand-t_)*20))]))
            we=(bau_rausch(np.arange(nu)[sl]*DS/5.,np.full(ho.shape,k*1.7),11)-.5)*1.2/np.maximum(ho,1);r_=np.zeros(m.shape,int)
            for j in range(1,nr):r_+=(w['h0']+zz[:,None]*DH+1.5*we[None]>=W['reihen_z'][j-1]) if W.get('reihen_z') else (rl+we[None]>=gr_[j]-.25/max(hm,1))      # reihen_z: Grenzen in festen Höhen statt nach Anteil der Wandhöhe (schlanker Turm am Hang)
            la=lab[:,sl]
            for j in range(nr):la[m&(r_==j)]=num+j
            S.append(dict(name=name[k],von=num,zahl=nr,hoehe=hm,breite=float(min(ek[k+1],L)-ek[k]),mitte=float((ek[k]+min(ek[k+1],L))/2)));num+=nr
        return lab,S
    def not_(lab,S):
        n=S[-1]['von']+S[-1]['zahl'];M=mass(w,lab);v=np.maximum(0,10.15-M['W'])+3*np.maximum(0,M['L']/np.maximum(M['W'],.1)-2.85);v=np.r_[v,np.full(max(0,n-len(v)),50.)];v[:len(M['N'])][M['N']==0]=50.;return v,M
    # Grenzen und Reihen so lange verschieben, bis jedes Feld die Formregel hält (nicht zu schmal, nicht zu lang)
    reihen=[(next(r['reihen'] for r in ro if r['name']==n_) if n_ and any(r['name']==n_ and r.get('reihen') for r in ro) else None) for n_ in name];ecken[-1]=L;lab,S=bilden(ecken,reihen);v,M=not_(lab,S)
    start=(list(ecken),list(reihen),list(name));namen_r=[r['name'] for r in ro];fest_r={r['name'] for r in ro if r.get('reihen')}
    def preis(v,S,mehr):return 8*v.sum()+(20*(v>0).sum())*(1 if mehr else 0)+sum((lambda d_:.3*d_+.12*max(d_-3,0)**2)(abs(x['mitte']-c[namen_r.index(x['name'])])) for x in S if x['name'])+sum(.8*max(0,x['breite']-13)+1.2*max(0,x['hoehe']/x['zahl']-9.5) for x in S)-1.*len(v)
    import hashlib
    merk=os.path.join(s.A,'streifen_%s_%s.pkl'%(w['kurz'],hashlib.md5((json.dumps({k:W[k] for k in W if not k.startswith('_') and k!='ansichten'},sort_keys=True)+open(os.path.join(H,'klettergarten.py'),encoding='utf8').read().split('def felder_teilen')[1].split('def bau_rausch')[0]).encode()+np.nan_to_num(w['X']).tobytes()).hexdigest()[:10]))
    if W.get('suche') and os.path.exists(merk):ecken,reihen,name=pickle.load(open(merk,'rb'));lab,S=bilden(ecken,reihen);v,M=not_(lab,S)
    elif W.get('suche'):      # kurze Wände: viele Zufallsschritte mit festem Startwert, möglichst viele Felder, die alle die Formregel halten
        z=np.random.default_rng(W['suche_start'] if 'suche_start' in W else 5);jetzt=(preis(v,S,True),ecken,reihen,name,lab,S,v,M);gut_=jetzt;NZ=int(W['suche'])
        for i in range(NZ):
            T_=6.*(1-i/NZ)**2+.02;e_,r2,n2=list(jetzt[1]),list(jetzt[2]),list(jetzt[3]);a_=z.random()
            if a_<.7:
                for _ in range(z.integers(1,4)):k=int(z.integers(1,len(e_)-1)) if len(e_)>2 else 0;e_[k]+=float(z.normal(0,1.6)) if k else 0
            elif a_<.85:
                k=int(z.integers(len(r2)))
                if n2[k] in fest_r:continue
                q_=jetzt[5][k]['zahl']+int(z.choice([-1,1]));r2[k]=q_ if 1<=q_<=min(5,jetzt[5][k]['hoehe']/5.2) else None
            elif a_<.95 and len(e_)>3:
                k=int(z.integers(1,len(e_)-1))
                if n2[k-1] and n2[k]:continue
                e_,r2,n2=e_[:k]+e_[k+1:],r2[:k-1]+[r2[k-1] if n2[k-1] else r2[k]]+r2[k+1:],n2[:k-1]+[n2[k-1] or n2[k]]+n2[k+1:]
            else:
                k=int(z.integers(len(r2)))
                if e_[k+1]-e_[k]<2*PMIN:continue
                x=e_[k]+(e_[k+1]-e_[k])*float(z.uniform(.4,.6));e_=e_[:k+1]+[x]+e_[k+1:];links=z.random()<.5;r2=r2[:k]+[(r2[k] if n2[k] in fest_r and links else None),(r2[k] if n2[k] in fest_r and not links else None)]+r2[k+1:];n2=n2[:k]+([n2[k],None] if links else [None,n2[k]])+n2[k+1:]
            if min(np.diff(e_))<4.5:continue
            name=n2;lab2,S2=bilden(e_,r2);v2,M2=not_(lab2,S2);p2=preis(v2,S2,True)
            if p2<jetzt[0] or z.random()<math.exp(min(0,(jetzt[0]-p2)/T_)):
                jetzt=(p2,e_,r2,n2,lab2,S2,v2,M2)
                if p2<gut_[0]:gut_=jetzt
        _,ecken,reihen,name,lab,S,v,M=gut_;pickle.dump((ecken,reihen,name),open(merk,'wb'))
    runde=0
    for runde in range(60):
        if v.sum()<=0:break
        f=int(np.argmax(v));k=next(i for i,x in enumerate(S) if x['von']<=f<x['von']+x['zahl']);best=None;zuege=[]
        for kk in {k,max(k-1,0),min(k+1,len(S)-1)}:
            for d_ in (.4,.8,1.5,2.5,4.):
                for s1,s2 in ((1,0),(0,1),(1,1),(-1,1),(1,-1)):
                    e_=list(ecken)
                    if 0<kk:e_[kk]-=s1*d_
                    if kk+1<len(e_)-1:e_[kk+1]+=s2*d_
                    zuege.append((e_,list(reihen),list(name)))
        if S[k]['zahl']>1 and not (name[k] and any(r['name']==name[k] and r.get('reihen') for r in ro)):r2=list(reihen);r2[k]=S[k]['zahl']-1;zuege.append((list(ecken),r2,list(name)))
        for i in (k,k+1):      # mit dem Nachbarstreifen ohne Route zusammenlegen
            if 0<i<len(ecken)-1 and (name[i-1] is None or name[i] is None):zuege.append((ecken[:i]+ecken[i+1:],reihen[:i-1]+[reihen[i-1] if name[i-1] else reihen[i]]+reihen[i+1:],name[:i-1]+[name[i-1] or name[i]]+name[i+1:]))
        alt=name
        for e_,r2,n2 in zuege:
            if min(np.diff(e_))<4.:continue
            name=n2;lab2,S2=bilden(e_,r2);v2,M2=not_(lab2,S2);wert_=v2.sum()+.05*sum(abs(x['mitte']-c[[r['name'] for r in ro].index(x['name'])]) for x in S2 if x['name'])+.15*(len(S)-len(S2))+.1*(len(v)-len(v2))
            if best is None or wert_<best[0]-1e-9:best=(wert_,e_,r2,n2,lab2,S2,v2,M2)
        name=alt
        if best is None or best[6].sum()>=v.sum()-1e-6:break
        _,ecken,reihen,name,lab,S,v,M=best
    for _ in range(4):      # kleine abgetrennte Reste an der Kante kommen zum Feld daneben
        rest=np.zeros(g.shape,bool)
        for f in range(S[-1]['von']+S[-1]['zahl']):
            l_,c_=ndi.label(lab==f)
            if c_>1:k_=np.bincount(l_.ravel());k_[0]=0;rest|=(l_>0)&(l_!=k_.argmax())
        if not rest.any():break
        ii=ndi.distance_transform_edt(rest|~g,return_distances=False,return_indices=True);lab[rest]=lab[ii[0][rest],ii[1][rest]]
    v,M=not_(lab,S)
    w['streifen']=S;w['lab']=lab;w['lab0']=lab.copy();num=S[-1]['von']+S[-1]['zahl'];w['n']=num;w['q']=q;eng,ho=form.verstoss(M,np.zeros(len(M['N']),bool));W['_verschoben']={r['name']:round(abs(next(x['mitte'] for x in S if x['name']==r['name'])-q_),1) for r,q_ in zip(ro,soll)}
    print('  Fels',w['name'],'Netz',nu,'mal',nv,'Punkte',int(g.sum()),'Wandhöhe %d bis %d m, Breite %d m'%(hoch[g.any(0)].min(),hoch.max(),L),'Streifen',len(S),'Felder',num,'zu schmal',int(eng.sum()),'Runden',runde,[(x['name'],x['zahl']) for x in S if x['name']],flush=True)
    for f in np.flatnonzero(eng):k=next(i for i,x in enumerate(S) if x['von']<=f<x['von']+x['zahl']);print('     zu schmal: Feld',f,'Streifen',k,S[k]['name'],'W %.1f L %.1f N %d'%(M['W'][f],M['L'][f],M['N'][f]))
def bau_rausch(a,b,saat):
    import bau as BA
    return BA.rausch(np.asarray(a,float),np.asarray(b,float),saat)
# ---------- Routen ----------
import spur as SP
def routen(s):
    """Alle Routen der Recherche in die Felder der Wandnetze. Welche Streifen und Reihen eine Route nimmt, steht in der Konfig unter linien (Name:* alle Reihen, Name:L so viele, wie die Route lang ist,
    Name:0 unterste, Name:-1 oberste). Teilen sich Routen ein Feld, gilt der leichteste Wert. Wo Recherche und Laserscan sich widersprechen, gelten die Höhen des Laserscans."""
    import bau as BA
    F=s.F;K=s.K;W=K['felsen'][s.einheit-1];D=recherche(s,W);s.routen_out=[];s.raus=[];s.verschoben=[];st={}
    for w in s.W:
      g=w['g'];neu={}
      for k in range(int(w['lab0'].max())+1):      # die Felder haben inzwischen andere Nummern
          l=w['lab'][g&(w['lab0']==k)];l=l[l>=0]
          if not len(l):      # das ganze Feld ist beim Glätten verschwunden, dann gilt das nächste
              v_,u_=[int(q.mean()) for q in np.nonzero(w['lab0']==k)] if (w['lab0']==k).any() else (0,0);V_,U_=np.nonzero(w['lab']>=0);l=w['lab'][V_,U_][[int(np.argmin((V_-v_)**2+(U_-u_)**2))]]
          neu[k]=int(np.bincount(l).argmax())+w['off']
      st.update({x['name']:[neu[x['von']+j] for j in range(x['zahl'])] for x in w['streifen'] if x['name']})
    # der Rand zum Band gegenüber (Alter Weg am Krottenseer Turm): Übertritt vom Massiv auf den Turm
    for u in W.get('uebertritt',[]):
        a=st[u['streifen']][u['reihe']];x,y=np.array(u['bei'],float)+np.array(W['nullpunkt'],float);q=s.aff;j=int((x-q[2])/q[0]);i=int((y-q[5])/q[4]);b=int(s.feld_bei(i,j));lu=max(F['zmin'][a],F['zmin'][b])-min(F['zmax'][a],F['zmax'][b]);print('  Übertritt',a,b,'Höhen %.0f bis %.0f und %.0f bis %.0f'%(F['zmin'][a],F['zmax'][a],F['zmin'][b],F['zmax'][b]),flush=True)
        if lu<=5 and a!=b:s.P=np.concatenate([s.P,[[min(a,b),max(a,b)]]]);s.Pl=np.r_[s.Pl,np.uint16(max(2,round(math.dist((F['x'][a],F['y'][a]),(F['x'][b],F['y'][b])))))];s.Pdz=np.r_[s.Pdz,np.int16(round(float(F['z'][max(a,b)]-F['z'][min(a,b)])))]
    nb={}
    for a,b in s.P.tolist():nb.setdefault(a,set()).add(b);nb.setdefault(b,set()).add(a)
    def kurz(a,b,frei):
        vor={a:None};q=[a]
        for x in q:
            if x==b:break
            for y in sorted(nb.get(x,())):
                if y not in vor and frei(y):vor[y]=x;q.append(y)
        if b not in vor:return None
        o=[b]
        while vor[o[-1]] is not None:o.append(vor[o[-1]])
        return o[::-1]
    ein={};setz={}
    for r in D['routen']:
        L=K['linien'][r['id']]
        if isinstance(L,str):continue
        if isinstance(L,dict):
            k2,ai,pts=SP.spur(s,W,r,L,nb,kurz);ein[r['id']]=(r,k2,ai,pts)
            for f,j in zip(k2,ai):
                if not r['abschnitte'][j].get('abseilen'):setz.setdefault(f,[]).append((r['abschnitte'][j]['fels'],r['wert_fels'],j,r))
            continue
        hm=r['wegpunkte'][-1]['z']-r['wegpunkte'][0]['z'];ket=[]
        for q in L:
            n,wo=q.split(':');f=st[n]
            if wo=='*':ket+=f
            elif wo=='L':fu=F['zmin'][f[0]];ket+=[x for k,x in enumerate(f) if k==0 or F['zmin'][x]<fu+hm-2.5]
            else:ket.append(f[int(wo)])
        k2=[ket[0]]
        for x in ket[1:]:
            if x in k2:continue
            if x not in nb[k2[-1]]:
                z=kurz(k2[-1],x,lambda y:F['wand'][y]>0)
                if z is None:raise SystemExit('Route %s: keine Verbindung %d %d'%(r['name'],k2[-1],x))
                k2+=[y for y in z[1:-1] if y not in k2]
            k2.append(x)
        # Abschnitt je Feld nach der Höhe im Verhältnis zur Route
        z0,z1=float(F['zmin'][k2[0]]),float(max(F['zmax'][f] for f in k2));a0,a1=r['wegpunkte'][0]['z'],r['wegpunkte'][-1]['z'];zu=lambda z:z0+(z-a0)/(a1-a0)*(z1-z0);AB=r['abschnitte'];ai=[]
        for i,f in enumerate(k2):
            t=(i+.5)/len(k2);j=next((j for j,a in enumerate(AB) if t<=(a['bis_z']-a0)/(a1-a0)+1e-6),len(AB)-1);ai.append(max(j,ai[-1] if ai else 0))
        if len(AB)<=len(k2):      # jeder Abschnitt bekommt mindestens ein Feld
            for j in range(len(AB)):
                if j not in ai:
                    for i in range(len(k2)):
                        if ai.count(ai[i])>1 and (ai[i]>j or i==len(k2)-1 or ai[i+1]>j):ai[i]=j;break
            ai=sorted(ai)
        ein[r['id']]=(r,k2,ai,zu);
        for f,j in zip(k2,ai):
            if not AB[j].get('abseilen'):setz.setdefault(f,[]).append((AB[j]['fels'],r['wert_fels'],j,r))
    for f,(v,_,j,r) in SP.werte(D,K,ein,setz).items():
        a=r['abschnitte'][j];ste=int(a.get('steil_grad') or F['steil'][f]);b=a['baustein']
        if v<=0 or (v<=1 and F['wand'][f]==0 and F['boden'][f]==8):continue      # ein Fußweg bleibt ein Weg, als Fels wäre er zu schmal
        if F['wand'][f]==0:ste=int(F['steil'][f]);b=('Platte' if ste<60 else 'Steile Wand') if ste<75 and b=='Dach und Überhang' else b      # im Gelände gilt die gemessene Neigung
        b='Leichter Fels' if b=='Weg und Geröll' else b;b='Steile Wand' if b=='Felsgrat' else b      # eine Pfeilerkante in der Wand ist kein Grat
        if b=='Leichter Fels' and (v>5 or ste>75):b='Steile Wand'
        if b=='Steile Wand' and ste<60:b='Platte'
        F['art'][f]=2;F['fels'][f]=v;F['h_fels'][f]=1;F['steil'][f]=ste;F['steil_leicht'][f]=min(ste,90)-min(5,ste);F['steil_schwer'][f]=max(ste,min(ste+8,135)) if F['wand'][f] else max(ste,F['steil_schwer'][f]);F['griffe'][f]=a.get('griffe') or 3;F['h_griffe'][f]=1;F['fest'][f]=BA.FEST.index(a['fest']);F['h_fest'][f]=1;F['baustein'][f]=BA.BAUSTEIN.index(b);F['haken'][f]=(a.get('haken') or 2) if v>=6 else 0;F['h_haken'][f]=1 if a.get('haken') else 3
        if K.get('griffe_passend') and F['wand'][f]==0 and v<=2 and ste>45:F['griffe'][f]=2      # leichter Weg über steiles Blockwerk: das geht nur mit großen Griffen
        if b in('Riss','Verschneidung'):F['haken'][f]=min(F['haken'][f],2)
        F['lager'][f]=0;F['boden'][f]=0
    F['routen'][:]=0
    for r in D['routen']:
        L=K['linien'][r['id']];kopf=dict(id=r['id'],ziel=D['ziel'],name=r['name'],jahr=r.get('jahr'),erstbegeher=(', '.join(r['erstbegeher']) if isinstance(r.get('erstbegeher'),list) else r.get('erstbegeher')),art=r.get('art','ROUTE'),wichtig=r.get('wichtig'),grad_original=r.get('grad_original'),grad_uiaa=r.get('grad_uiaa'),wert_fels=r['wert_fels'],wert_eis=0,stufe=r.get('stufe'));rest={k:r[k] for k in ('vor_1963','jahr_genau','mixed','rang_bis_1962','frei_bis_1962','linie_art') if k in r}
        if L=='ohne':s.routen_out.append(dict(kopf,wand=None,laenge_m=0,hoehenmeter=0,felder=[],wegpunkte=[],abschnitte=[],linie=[],linie_wand=[],quellen=r['quellen'],offen=r['offen'],ohne_linie=True,**rest));continue      # ohne Angaben zum Verlauf in der Recherche: nur der Name (FORMAT.md, ohne_linie)
        if isinstance(L,str) and L.startswith('folgt:'):s.routen_out.append(dict(kopf,wand=None,laenge_m=0,hoehenmeter=0,felder=[],wegpunkte=[],abschnitte=[],linie=[],linie_wand=[],quellen=r['quellen'],offen=r['offen'],folgt=L[6:],**rest));continue
        if isinstance(L,dict):
            _,k2,ai,pts=ein[r['id']];w,li,lw,ab,ii=SP.ausgabe(s,r,k2,ai,pts)
        elif L=='pfad':
            p=np.array(W['pfad'],float)+np.array(W['nullpunkt'],float);q=s.aff;d=np.r_[0,np.cumsum(np.hypot(*np.diff(p,axis=0).T))];t=np.arange(0,d[-1],1.);xy=np.stack([((np.interp(t,d,p[:,0])-q[2])/q[0]-.5)*s.res,((np.interp(t,d,p[:,1])-q[5])/q[4]-.5)*s.res],1);k2=[]
            for x,y in xy:
                f=int(s.feld_bei(int(round(y/s.res)),int(round(x/s.res))))
                if (not k2 or k2[-1]!=f) and f not in k2:k2.append(f)
            k3=[k2[0]]
            for f in k2[1:]:
                if f not in nb[k3[-1]]:
                    z=kurz(k3[-1],f,lambda y:F['art'][y]<2)
                    if z is None:continue
                    for y in z[1:-1]:k3=k3[:k3.index(y)+1] if y in k3 else k3+[y]      # läuft der Weg in ein Feld zurück, fällt die Schleife weg
                k3=k3[:k3.index(f)+1] if f in k3 else k3+[f]
            k2=k3;print('  Pfad',r['name'],'Felder',k2,'Art',F['art'][k2].tolist(),'Fels',F['fels'][k2].tolist(),flush=True)
            for f in k2:
                if F['art'][f]==2:F['art'][f]=1;F['fels'][f]=0;F['griffe'][f]=0;F['haken'][f]=0;F['baustein'][f]=0      # der Pfad ist belegt, dort geht man
            zz=s.zbei(xy[:,0],xy[:,1]);li=[[round(float(x),1),round(float(y),1),round(float(z),1)] for (x,y),z in zip(xy[::4],zz[::4])];n=max(1,len(k2)-1);ab=[];AB=r['abschnitte'];h=float(zz.max()-zz[0])
            for j,a in enumerate(AB):von,bis=(0,n-1) if j==0 else (n,len(k2)-1);ab.append(dict(name=a['name'],von=round(li[0][2]) if j==0 else round(li[-1][2]-3),bis=round(li[-1][2]-3) if j==0 else round(li[-1][2]),baustein=a['baustein'],fels=0,eis=0,haken=0,markant=a.get('markant',False),felder_von=von,felder_bis=bis))
            lw=[];ii=[0,len(li)*2//3,len(li)-1]
        else:
            _,k2,ai,zu=ein[r['id']];AB=r['abschnitte'];pts=[];w=s.W[int(F['wand'][k2[0]])-1];g=w['g']
            for i,f in enumerate(k2):      # durch die Mitte jedes Felds, unten ab dem Wandfuß, oben bis zur Oberkante
                m=g&(w['lab']+w['off']==f);vv,uu=np.nonzero(m);u=int(np.median(uu));v_=np.flatnonzero(m[:,u]) if m[:,u].any() else vv
                if i==0:pts.append((int(v_.min()),u))
                pts.append((int(np.median(v_)),u))
                if i==len(k2)-1:pts.append((int(v_.max()),u))
            weg=[]
            for (v0,u0),(v1,u1) in zip(pts[:-1],pts[1:]):
                n=max(abs(v1-v0),abs(u1-u0),1)
                for t in range(n):
                    v,u=round(v0+(v1-v0)*t/n),round(u0+(u1-u0)*t/n)
                    if g[v,u]:weg.append((v,u))
            weg.append(pts[-1]);weg=weg[::2]+[weg[-1]];li=[[round(float(w['X'][q]),1),round(float(w['Y'][q]),1),round(float(w['Z'][q]),1)] for q in weg];lw=[[round(float(w['sm'][q]),1),round(float(w['Z'][q]),1)] for q in weg];ab=[]
            for j,a in enumerate(AB):
                ix=[i for i,x in enumerate(ai) if x==j];e=dict(name=a['name'],von=round(float(F['zmin'][k2[ix[0]]])) if ix else round(zu(a['von_z'])),bis=round(float(F['zmax'][k2[ix[-1]]])) if ix else round(zu(a['bis_z'])),baustein=a['baustein'],fels=a['fels'],eis=0,haken=a.get('haken',0),markant=a.get('markant',False),felder_von=ix[0] if ix else 0,felder_bis=ix[-1] if ix else -1)
                if a.get('abseilen'):e.update(abseilen=True,hoehe_m=round(li[-1][2]-li[0][2]),unten=li[0],oben=li[-1])
                ab.append(e)
            ii=[0]+[int(round((len(li)-1)*(q['z']-r['wegpunkte'][0]['z'])/max(1,r['wegpunkte'][-1]['z']-r['wegpunkte'][0]['z']))) for q in r['wegpunkte'][1:-1]]+[len(li)-1]
        if not any(a.get('abseilen') for a in ab):F['routen'][k2]+=1
        wp=[]
        for q,i in zip(r['wegpunkte'],ii):la,lo=s.welt(li[i][0],li[i][1]);wp.append(dict(name=q['name'],x=li[i][0],y=li[i][1],z=round(li[i][2]),lat=round(float(la),6),lon=round(float(lo),6),genau='geschätzt'))
        zus=' Höhen aus dem Laserscan (Wandfuß %d m, Ende %d m), die Recherche nannte %d bis %d m.'%(li[0][2],li[-1][2],r['wegpunkte'][0]['z'],r['wegpunkte'][-1]['z'])+(' '+W['lage_quelle'] if W.get('lage_quelle') else '')
        s.routen_out.append(dict(kopf,wand=None if L=='pfad' or w is None else w['kurz'],laenge_m=int(round(sum(math.dist(a,b) for a,b in zip(li,li[1:])))),hoehenmeter=int(round(li[-1][2]-li[0][2])),felder=[int(f) for f in k2],wegpunkte=wp,abschnitte=ab,linie=li,linie_wand=lw,quellen=r['quellen'],offen=(r['offen'] or '').strip()+zus,**rest))
    for r in s.routen_out:      # schwerste Stelle gleich Grad?
        if not r['felder']:continue
        o=[f for i,f in enumerate(r['felder']) if not any(a.get('abseilen') and a['felder_von']<=i<=a['felder_bis'] for a in r['abschnitte'])];mx=int(F['fels'][o].max()) if o else 0;print('  ',r['name'],'Felder',r['felder'],'Werte',F['fels'][r['felder']].tolist(),'' if mx==r['wert_fels'] else 'GRAD %d PASST NICHT'%r['wert_fels'],flush=True)
    for w in s.W:
      g=w['g']
      for f in range(w['off'],w['off']+w['n']):      # Steilheit im Netz passend zum Feld, für die Ansicht
          if F['routen'][f]:m=g&(w['lab']+w['off']==f);w['steil'][m]=np.clip(w['steil'][m]+min(90,float(F['steil'][f]))-w['steil'][m].mean(),40,90)
    # Überhänge: der Laserscan schaut von oben und sieht sie nicht. Wo die Recherche über 90 Grad nennt, wölbt sich das Netz nach außen (geschätzt, höchstens 2,5 m), Fuß und Kante bleiben liegen
    for w in s.W:
        g=w['g'];am=np.zeros(g.shape)
        for f in range(w['off'],w['off']+w['n']):
            if F['routen'][f] and F['steil'][f]>91:am[g&(w['lab']+w['off']==f)]=min(2.5,.5*math.tan(math.radians(F['steil'][f]-90))*float(F['zmax'][f]-F['zmin'][f])+.3)
        if not am.any():continue
        un=np.argmax(g,0);ob=g.shape[0]-1-np.argmax(g[::-1],0);t=np.clip((np.arange(g.shape[0])[:,None]-un[None])/np.maximum(ob-un,1)[None],0,1);am=ndi.gaussian_filter(am,(3/DH,1.2/DS),mode=('nearest','wrap' if w['zu'] else 'nearest'))*np.sin(np.pi*t**1.4);am[~ndi.binary_erosion(np.pad(g,1,mode='wrap')[1:-1] if w['zu'] else np.pad(g,1),np.ones((3,3)))[(slice(None) if w['zu'] else slice(1,-1)),1:-1]]=0
        if w['zu']:r_=np.clip(np.minimum(np.arange(g.shape[1]),g.shape[1]-1-np.arange(g.shape[1]))*DS/2.5,0,1);am=am*(r_*r_*(3-2*r_))[None]      # freier Turm: an der Naht (erste und letzte Säule) keine Wölbung, sonst liegt sie neben dem Gelände
        w['X']=(w['X']-am*w['nor'][None,:,0]).astype('f4');w['Y']=(w['Y']-am*w['nor'][None,:,1]).astype('f4');w['woelbung']=float(am.max())
    for r in s.routen_out:      # die Linie liegt auf der gewölbten Wand
        if r.get('wand') and r['felder']:
            w=s.W[int(F['wand'][r['felder'][0]])-1]
            for p,(q,h) in zip(r['linie'],r['linie_wand']):v=int(round((h-w['h0'])/w['dh']));u=int(np.argmin(np.abs(w['sm'][0]-q)));p[:2]=[round(float(w['X'][v,u]),1),round(float(w['Y'][v,u]),1)] if 0<=v<w['nv'] and w['g'][v,u] and math.hypot(w['X'][v,u]-p[0],w['Y'][v,u]-p[1])<4 else p[:2]
    for o in D['orte']:
        if o['art']=='gipfel':continue
        o=dict(o,**K.get('orte_lage',{}).get(o['name'],{}))      # berichtigte Lage aus der Konfig, die Recherche bleibt
        x,y=s.lokal(o['lat'],o['lon']);i_,j_=int(round(y/s.res)),int(round(x/s.res))
        if not(0<=i_<s.aus.shape[0] and 0<=j_<s.aus.shape[1]) or s.aus[i_,j_]:print('ACHTUNG, Ort außerhalb des Gebiets, weggelassen:',o['name'],'(umkreis_m größer machen oder orte_lage setzen)');continue
        f=int(s.feld_bei(i_,j_));s.orte.append(dict(art=o['art'],name=o['name'],x=round(float(x),1),y=round(float(y),1),z=o['z'],feld=f,hoehe_echt=o['z'],hoehe_modell=round(float(F['z'][f])),baujahr=None,lager=None,quelle=o.get('quelle'),herkunft='belegt' if o.get('genau')=='belegt' else 'geschätzt'))
# ---------- Wege zwischen den Felsen ----------
def wege(nr):
    """Je Einheit 2 km Weg: Felder von höchstens 250 m Länge, 6 m breit, Wanderweg mit Schwierigkeit 0"""
    import bau as BA
    K=konfig(nr);A=arbeit(nr);res=float(K['res']);E_=np.load(A+'einheit.npy',mmap_mode='r');z=np.load(A+'z.npy',mmap_mode='r');inf=json.load(open(A+'einheiten.json'));W=wegpunkte_utm(K);a=json.load(open(A+'gitter.json'))['ziel'];P=[];sp=[]
    if not W:return      # keine Wege zwischen den Felsen
    for q,l in enumerate(W):
        ks=int(K['weg_stueck_m']/2);n=max(1,round(len(l)/ks));P.append(l);sp.append(np.minimum((np.arange(len(l))*n//len(l)),n-1)+(sp[-1].max()+1 if sp else 0))
    P=np.concatenate(P);sp=np.concatenate(sp);B=cKDTree(P)
    for e in inf:
        if not e.get('weg'):continue
        i0,i1,j0,j1=max(0,e['zeilen'][0]-2),e['zeilen'][1]+2,max(0,e['spalten'][0]-2),e['spalten'][1]+2;m=np.array(E_[i0:i1,j0:j1])==e['nr']
        if not m.any():raise SystemExit('Einheit %d ist leer'%e['nr'])
        Z=np.array(z[i0:i1,j0:j1],'f4');ii,jj=np.nonzero(m);x=a[2]+(jj+j0+.5)*res;y=a[5]-(ii+i0+.5)*res;lab=np.full(m.shape,-1,np.int32);lab[ii,jj]=sp[B.query(np.stack([x,y],1))[1]];_,lab[ii,jj]=np.unique(lab[ii,jj],return_inverse=True);n=form.cc(lab)
        gy,gx=np.gradient(Z,res);nz=1/np.sqrt(1+gx*gx+gy*gy);st=np.minimum(np.degrees(np.arccos(nz)),40);l=lab[ii,jj];c=np.bincount(l,minlength=n).astype('f8');mit=lambda v:np.bincount(l,v.astype('f8'),n)/c;F={}
        for k,t in [('x','f4'),('y','f4'),('z','f4'),('flaeche','f4'),('zmin','f4'),('zmax','f4'),('serac','f4'),('stein','f4'),('law_hang','u4'),('law_1','u2'),('law_2','u2'),('law_3','u2'),('law_4','u2'),('routen','u2'),('wand','u2')]:F[k]=np.zeros(n,t)
        for k in 'steil steil_leicht steil_schwer richtung art baustein boden gletscher gestein griffe haken fest fels eis anteil_eis lager law_richtung law_wand spalten spalten_richtung randkluft h_spalten grat wechte wechte_richtung wechte_mittel wechte_gross gefahr_law gefahr_stein gefahr_serac h_griffe h_haken h_fels h_eis h_fest h_gestein h_lager h_wechte weitab'.split():F[k]=np.zeros(n,'u1')
        F['spalten_richtung'][:]=255;F['wechte_richtung'][:]=255;[F[k].__setitem__(slice(None),3) for k in ('h_spalten','h_wechte','h_griffe','h_haken','h_fest','h_eis')];F['h_fels'][:]=2;F['h_gestein'][:]=1;F['h_lager'][:]=2
        F['x'][:]=mit(jj*res);F['y'][:]=mit(ii*res);F['z'][:]=mit(Z[ii,jj]);F['steil'][:]=np.round(mit(st[ii,jj]));F['steil_leicht'][:]=F['steil']//2;F['steil_schwer'][:]=np.minimum(F['steil']+6,49);F['flaeche'][:]=np.bincount(l,res*res/nz[ii,jj],n);F['richtung'][:]=np.where(F['steil']<3,255,np.round((np.degrees(np.arctan2(mit(-gx[ii,jj]),mit(gy[ii,jj])))%360)/2)%180);F['boden'][:]=8;F['lager'][:]=np.where(F['steil']<8,2,1)
        zlo=(Z+ndi.minimum_filter(Z,3))/2;zhi=(Z+ndi.maximum_filter(Z,3))/2;lo,hi=form.spanne(l,zlo[ii,jj],zhi[ii,jj],n);F['zmin'][:]=lo;F['zmax'][:]=hi;Q=[]
        for p,q in ((lab[:,:-1],lab[:,1:]),(lab[:-1],lab[1:])):
            k=(p!=q)&(p>=0)&(q>=0);Q.append(np.stack([np.minimum(p[k],q[k]),np.maximum(p[k],q[k])],1))
        Q=np.unique(np.concatenate(Q),axis=0).astype(np.int64);d=[F[k][Q[:,1]].astype('f8')-F[k][Q[:,0]] for k in 'xyz'];E=dict(einheit=e['nr'],fen=(i0,i1,j0,j1),n0=n,nf=n,F=F,P=Q,Pl=np.clip(np.sqrt(d[0]**2+d[1]**2+d[2]**2),1,65535).astype('u2'),Pdz=np.round(d[2]).astype('i2'),ids=lab,maske_bild=np.zeros(m.shape,'u1'),W=[],routen=[],raus=[],verschoben=[],orte=[],dx=j0*res,dy=i0*res,felsfarbe=None,sekunden=0,speicher_mb=0,warn=[])
        pickle.dump(E,open(A+'einheit_%02d.pkl'%e['nr'],'wb'),protocol=4);print('Weg',e['nr'],'Felder',n,'höchstens %d m hoch'%(hi-lo).max(),flush=True)
if __name__=='__main__':
    nr=sys.argv[1]
    if 'laden' in sys.argv:laden_kg(nr)
    if 'wege' in sys.argv:
        wege(nr)

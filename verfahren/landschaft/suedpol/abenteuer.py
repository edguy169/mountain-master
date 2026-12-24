"""Baut die grobe Reliefkarte eines Abenteuers (P331). Beschreibung in LIESMICH.md, Format in FORMAT.md, Abschnitt Abenteuer.
   python3 abenteuer.py KURZ            alles (hoehen, boden, spalten, route, ausgabe)
   python3 abenteuer.py KURZ SCHRITT    nur ein Schritt
   python3 abenteuer.py KURZ neu        Route und Ausgabe, das Laden nur, wenn sich der Rahmen geändert hat
Einstellungen in konfig/KURZ.json, Angaben zur Route aus recherche/abenteuer/. Zwischenstände in ~/mm_arbeit/abenteuer_KURZ/."""
import sys,os,json,math,time,resource,numpy as np
from concurrent.futures import ThreadPoolExecutor
from pyproj import CRS,Transformer,Geod
H=os.path.dirname(os.path.abspath(__file__));W=os.path.abspath(os.path.join(H,'..','..','..'));sys.path[:0]=[H]
import format as F
A=json.load(open(H+'/arten.json',encoding='utf8'));GEOD=Geod(ellps='WGS84');BO={n:i for i,n in enumerate(A['boden'])}
kurz=sys.argv[1];K=json.load(open(f'{H}/konfig/{kurz}.json',encoding='utf8'));R=json.load(open(f"{W}/recherche/abenteuer/{K['ziel']}.json",encoding='utf8'))
O=os.path.expanduser(f'~/mm_arbeit/abenteuer_{kurz}/');os.makedirs(O,exist_ok=True);RES=float(K.get('res',500));KA=F.KACHEL
os.environ.update(GDAL_HTTP_MAX_RETRY='4',GDAL_HTTP_RETRY_DELAY='2',GDAL_DISABLE_READDIR_ON_OPEN='EMPTY_DIR',CPL_VSIL_CURL_ALLOWED_EXTENSIONS='.tif')
import rasterio,requests
S=requests.Session();ZIEL=F.karten()

# ---------- Netz ----------
def wp_lage(q):
    k=K.get('wegpunkte',{}).get(q['name'],{});return (k.get('lon',q['lon']),k.get('lat',q['lat']))
def netz():
    """Norden liegt oben. Nahe den Polen dreht sich die Karte so, dass die Route senkrecht läuft, sonst liegt ihre Mitte in der Mitte"""
    p=R['wegpunkte'];la=np.array([q['lat'] for q in p]);pol=any(abs(q['lat'])>89.9 for q in p[1:-1]);lo=np.radians([q['lon'] for q in p if abs(q['lat'])<89.9]);m=math.degrees(math.atan2(np.sin(lo).mean(),np.cos(lo).mean()));m=p[0]['lon'] if pol else m   # über den Pol hinweg: der Start liegt oben
    if abs(la).max()>75:
        s=np.sign(la[abs(la).argmax()]);return '+proj=stere +lat_0=%d +lat_ts=%.2f +lon_0=%.2f +datum=WGS84 +units=m'%(90*s,s*(abs(la).min()+abs(la).max())/2,m)
    return '+proj=laea +lat_0=%.2f +lon_0=%.2f +datum=WGS84 +units=m'%((la.min()+la.max())/2,m)
PROJ=netz();C=CRS.from_proj4(PROJ);HIN=Transformer.from_crs(4326,C,always_xy=True);ZUR=Transformer.from_crs(C,4326,always_xy=True)
def grossweg(P,schritt):
    """Punkte entlang der kürzesten Verbindung über die Erde"""
    L=[P[0]]
    for a,b in zip(P,P[1:]):
        d=GEOD.inv(a[0],a[1],b[0],b[1])[2];n=max(1,int(math.ceil(d/schritt)));L+=GEOD.npts(a[0],a[1],b[0],b[1],n-1) if n>1 else [];L.append(b)
    return np.array(L)
def rahmen():
    """Gitter und Kacheln: ein Streifen links und rechts der Route, dazu 15 km um jede Station"""
    from scipy.spatial import cKDTree
    b=K.get('breite_km',100)*1000;b=min(b,max(15000,500*R['laenge_km']));P=np.array(HIN.transform(*grossweg([wp_lage(q) for q in R['wegpunkte']],2000).T)).T
    if K.get('spur_im_rahmen'):P=np.vstack([P,np.array(HIN.transform([q['lon'] for q in K['spur']['punkte']],[q['lat'] for q in K['spur']['punkte']])).T])      # Umweg, der weit neben der Geraden liegt
    T=np.array(HIN.transform([s['lon'] for s in R['stationen']],[s['lat'] for s in R['stationen']])).T.reshape(-1,2);k=KA*RES
    alles=np.vstack([P-b,P+b]+([T-15000,T+15000] if len(T) else []));x0,y0=np.floor(alles.min(0)/k)*k;x1,y1=np.ceil(alles.max(0)/k)*k;nc,nr=int(round((x1-x0)/k)),int(round((y1-y0)/k))
    c,r=np.meshgrid(np.arange(nc),np.arange(nr));m=np.c_[x0+(c.ravel()+.5)*k,y1-(r.ravel()+.5)*k];ok=cKDTree(P).query(m)[0]<b+k*.5
    if len(T):ok|=np.array([(np.maximum(abs(T-q)-k/2,0)**2).sum(1).min()<15000**2 for q in m])
    return dict(x0=float(x0),y1=float(y1),nx=nc*KA+1,ny=nr*KA+1,kacheln=[[int(a),int(e)] for a,e,o in zip(c.ravel(),r.ravel(),ok) if o],breite=b)
G=rahmen()
def maske():
    m=np.zeros((G['ny'],G['nx']),bool)
    for c,r in G['kacheln']:m[r*KA:r*KA+KA+1,c*KA:c*KA+KA+1]=1
    return m
def gitter_ll():
    m=maske();j,i=np.nonzero(m);lo,la=ZUR.transform(G['x0']+i*RES,G['y1']-j*RES);return m,j,i,np.array(lo),np.array(la)
def zelle(x,y):return np.round((np.asarray(x)-G['x0'])/RES).astype(int),np.round((G["y1"]-np.asarray(y))/RES).astype(int)

# ---------- 1 Höhen und Untergrund ----------
def hoehen():
    """Copernicus 90 m, frei, ganze Erde bis zu den Polen, Höhen über dem Meer. Jeder Punkt ist das Mittel seiner Zelle"""
    for n in('fluss','wege','spalten','quelle'):              # gehört zum alten Rahmen
        if os.path.exists(O+n+'.npy'):os.remove(O+n+'.npy')
    m,j,i,lo,la=gitter_ll();T=sorted({(int(a),int(b)) for a,b in zip(np.floor(np.clip(la,-90,89.999)),np.floor((lo+180)%360-180))});print(len(G['kacheln']),'Kacheln,',m.sum(),'Punkte,',len(T),'Höhenkacheln');n=m.size
    su=np.zeros(n);an=np.zeros(n,'u4');fehlt=[]
    def eins(t):
        a,b=t;s='Copernicus_DSM_COG_30_%s%02d_00_%s%03d_00_DEM'%('N' if a>=0 else 'S',abs(a),'E' if b>=0 else 'W',abs(b));u=f'https://copernicus-dem-90m.s3.amazonaws.com/{s}/{s}.tif'
        for v in range(5):
            try:
                q=S.get(u,timeout=90)
                if q.status_code==404:return t,None
                if q.ok:break
            except requests.RequestException:pass
            time.sleep(2*v+1)
        else:raise RuntimeError('Höhenkachel nicht geladen '+s)
        k=max(1,int(RES/93/2.5))
        with rasterio.MemoryFile(q.content) as f,f.open() as d:
            z=d.read(1,out_shape=(math.ceil(d.height/k),math.ceil(d.width/k)),resampling=rasterio.enums.Resampling.average);tr=d.transform*d.transform.scale(d.width/z.shape[1],d.height/z.shape[0])
        c,r=np.meshgrid(np.arange(z.shape[1])+.5,np.arange(z.shape[0])+.5);x,y=HIN.transform(tr.c+c*tr.a,tr.f+r*tr.e);I,J=zelle(x,y);ok=(I>=0)&(J>=0)&(I<G['nx'])&(J<G['ny'])&np.isfinite(z)
        ix=(J*G['nx']+I)[ok];return t,(np.unique(ix,return_inverse=True),z[ok])
    with ThreadPoolExecutor(6) as p:
        for t,e in p.map(eins,T):
            if e is None:fehlt.append(t);continue
            (ix,inv),z=e;su[ix]+=np.bincount(inv,z);an[ix]+=np.bincount(inv).astype('u4')
    z=np.where(an>0,su/np.maximum(an,1),np.nan).reshape(m.shape);meer=np.zeros(m.shape,bool)
    f=set(fehlt);mm=np.array([(int(a),int(b)) in f for a,b in zip(np.floor(np.clip(la,-90,89.999)),np.floor((lo+180)%360-180))]);z[j[mm],i[mm]]=np.where(np.isnan(z[j[mm],i[mm]]),0,z[j[mm],i[mm]]);meer[j[mm],i[mm]]=1
    leer=np.isnan(z)&m;print('ohne Höhenkachel (Meer):',int(mm.sum()),'Punkte, ohne Messpunkt:',int(leer.sum()))
    if np.isnan(z).any():
        from scipy.ndimage import distance_transform_edt as edt
        ix=edt(np.isnan(z),return_distances=False,return_indices=True);z=np.where(np.isnan(z),z[ix[0],ix[1]],z)
    np.save(O+'z.npy',z.astype('f4'));np.save(O+'meer.npy',meer);json.dump(dict(hoehenkacheln=len(T)-len(fehlt),rahmen=G),open(O+'laden.json','w'))
def add(ebene):
    """Karten des SCAR (Antarctic Digital Database), frei mit Namensnennung"""
    f=O+ebene+'.json'
    if not os.path.exists(f):
        T=Transformer.from_crs(C,3031,always_xy=True);x=G['x0']+np.array([0,G['nx']]*2)*RES;y=G['y1']-np.array([0,0,G['ny'],G['ny']])*RES;X,Y=T.transform(x,y)
        q=S.get('https://maps.bas.ac.uk/antarctic/wfs',params=dict(service='WFS',version='2.0.0',request='GetFeature',outputFormat='application/json',srsName='EPSG:3031',typeNames='add:'+ebene,bbox='%f,%f,%f,%f,EPSG:3031'%(min(X),min(Y),max(X),max(Y))),timeout=400);q.raise_for_status();assert q.json()['features'];open(f,'wb').write(q.content)
    return json.load(open(f))['features']
def anteil(formen,fein=5):
    """Anteil jeder Zelle, den die Umrisse bedecken (in fünfmal feinerem Gitter gezählt)"""
    from rasterio.features import rasterize;from rasterio.warp import transform_geom
    if not formen:return np.zeros((G['ny'],G['nx']),'f4')
    r=RES/fein;g=[transform_geom('EPSG:3031',C.to_wkt(),q) for q in formen];a=rasterize(g,(G['ny']*fein,G['nx']*fein),transform=rasterio.Affine(r,0,G['x0']-RES/2,0,-r,G['y1']+RES/2),dtype='u1')
    return a.reshape(G['ny'],fein,G['nx'],fein).mean((1,3),dtype='f4')
def boden():
    z=np.load(O+'z.npy');meer=np.load(O+'meer.npy');b=np.zeros(z.shape,'u1');q=K.get('boden_quelle','welt');eis=np.zeros(z.shape,bool)
    if q=='antarktis':
        fels=anteil([f['geometry'] for f in add('antarctic_landsat_rock')]);ger=anteil([f['geometry'] for f in add('antarctic_moraine_high')]);k=add('antarctic_coastline_polygon_high');schelf=anteil([f['geometry'] for f in k if f['properties']['surface'] in('ice shelf','ice tongue')]);land=anteil([f['geometry'] for f in k if f['properties']['surface'] in('land','rumple')])
        b[:]=BO['Schnee'];b[(land+schelf)<.5]=BO['Wasser'];b[schelf>=.5]=BO['Schelfeis'];b[ger>=.3]=BO['Geröll'];b[fels>=.3]=BO['Fels'];eis=np.isin(b,[BO['Schnee'],BO['Schelfeis']])
    else:                                      # ESA WorldCover 10 m, ganze Erde ohne Antarktis, 25 Stichproben je Punkt
        m,j,i,lo,la=gitter_ll();b[:]=BO['Wasser'];kahl=BO[K.get('kahl','Geröll')];TAB={0:'Wasser',10:'Wald',20:'Gebüsch',30:'Wiese',40:'Acker',50:'Siedlung',60:'kahl',70:'Schnee',80:'Wasser',90:'Sumpf',95:'Wald',100:'Wiese'};NAM=sorted(set(TAB.values()));Lu=np.full(256,NAM.index('Wasser'),'u1')
        for k,v in TAB.items():Lu[k]=NAM.index(v)
        zahl=np.zeros((len(la),len(NAM)),'u1');lo=(lo+180)%360-180;ta,to=np.floor(la/3).astype(int)*3,np.floor(lo/3).astype(int)*3
        def eins(t):
            u='/vsicurl/https://esa-worldcover.s3.eu-central-1.amazonaws.com/v200/2021/map/ESA_WorldCover_10m_2021_v200_%s%02d%s%03d_Map.tif'%('N' if t[0]>=0 else 'S',abs(t[0]),'E' if t[1]>=0 else 'W',abs(t[1]))
            w=np.nonzero((ta==t[0])&(to==t[1]))[0];a=None
            for v in range(5):
                try:
                    with rasterio.open(u) as d:n=min(d.width,int(334000/(RES/4)));a=d.read(1,out_shape=(n,n),resampling=rasterio.enums.Resampling.nearest);break
                except rasterio.errors.RasterioIOError as e:
                    if '404' in str(e) or 'does not exist' in str(e):break
                    time.sleep(3*v+2)
            else:raise RuntimeError('Untergrund nicht geladen '+u)
            for dy in range(-2,3):
                for dx in range(-2,3):
                    y=la[w]+dy*RES/5/111320;x=lo[w]+dx*RES/5/111320/np.maximum(.02,np.cos(np.radians(la[w])));k=np.full(len(w),NAM.index('Wasser')) if a is None else Lu[a[np.clip(((t[0]+3-y)/3*n).astype(int),0,n-1),np.clip(((x-t[1])/3*n).astype(int),0,n-1)]];zahl[w,k]+=1
        with ThreadPoolExecutor(2 if RES<250 else 4) as p:list(p.map(eins,sorted(set(zip(ta,to)))))
        art=np.array([kahl if v=='kahl' else BO[v] for v in NAM])[zahl.argmax(1)];was=zahl[:,NAM.index('Wasser')]/25;art[was>=.4]=BO['Wasser'];b[j,i]=art;fl=np.zeros(z.shape,'f4');fl[j,i]=was;np.save(O+'wasser.npy',fl)
        ohne=np.abs(la)>82.7;b[j[ohne],i[ohne]]=np.where(z[j[ohne],i[ohne]]>3,BO['Schnee'],BO['Wasser'])      # so weit im Norden gibt es keine Karte des Untergrunds
        if kahl!=BO['Fels']:gy,gx=np.gradient(z,RES);b[(b==kahl)&(np.hypot(gx,gy)>.45)]=BO['Fels']
        if any(a['boden']=='Packeis' for a in R['abschnitte']):b[(b==BO['Wasser'])&(z<5)]=BO['Packeis']
        eis=b==BO['Schnee']
    np.save(O+'boden.npy',b);np.save(O+'eis.npy',eis);m=maske();print('Boden',{n:round(float((b[m]==v).mean()),4) for n,v in BO.items() if (b[m]==v).any()})

# ---------- 2 Spalten ----------
def spalten():
    """Gemessen, wo es Fließgeschwindigkeiten gibt (NASA ITS_LIVE, 120 m). Eis reißt, wo es auseinandergezogen wird, gleiche Grenzen wie werkzeug/spalten.py.
    Wo die Messung fehlt oder zu ungenau ist, wird aus der Steilheit geschätzt, geeicht an der gemessenen Gegend derselben Karte"""
    from scipy.ndimage import gaussian_filter,map_coordinates;from rasterio.windows import from_bounds
    z=np.load(O+'z.npy');eis=np.load(O+'eis.npy');m=maske();st=np.zeros(z.shape,'u1');qu=np.where(eis,2,0).astype('u1');reg=K.get('gletscher_region')
    if reg is None or not (eis&m).any():np.save(O+'spalten.npy',st);np.save(O+'quelle.npy',qu);return
    u='/vsicurl/https://its-live-data.s3.amazonaws.com/velocity_mosaic/v2.1/static/cog/ITS_LIVE_velocity_120m_RGI%02dA_0000_V02.1_%s.tif';zw=[]
    for c,r in G['kacheln']:
        s=np.s_[r*KA:r*KA+KA+1,c*KA:c*KA+KA+1]
        if eis[s].any():zw.append(s)
    offen={}
    for k in('vx','vy','v_error','count'):offen[k]=rasterio.open(u%(reg,k))
    d0=offen['vx'];T=Transformer.from_crs(C,d0.crs,always_xy=True);dehn=np.full(z.shape,np.nan,'f4');px=d0.res[0]
    for s in zw:
        jj,ii=np.mgrid[s];X,Y=T.transform(G['x0']+ii*RES,G['y1']-jj*RES);w=from_bounds(X.min()-3000,Y.min()-3000,X.max()+3000,Y.max()+3000,d0.transform).round_offsets().round_lengths();D={k:d.read(1,window=w,boundless=True,fill_value=d.nodata).astype('f4') for k,d in offen.items()}
        ok=(D['vx']!=d0.nodata)&(D['vy']!=d0.nodata)&(D['v_error']!=offen['v_error'].nodata)&(D['v_error']<4)&(D['count']>=500)&(D['count']!=offen['count'].nodata)
        if ok.mean()<.02:continue
        sg=max(2.,RES/px*.7);g=lambda a:gaussian_filter(np.where(ok,a,0),sg)/np.maximum(gaussian_filter(ok.astype('f4'),sg),1e-3);VX,VY=g(D['vx']),g(D['vy']);xy,xx=np.gradient(VX,px);yy,yx=np.gradient(VY,px);xy,yy=-xy,-yy;e=(xx+yy)/2+np.hypot((xx-yy)/2,.5*(xy+yx));gut=gaussian_filter(ok.astype('f4'),sg)>.8
        # größter Wert im Umkreis der Zelle, denn eine Karte mit 500 m darf ein schmales Spaltenfeld nicht verschlucken
        from scipy.ndimage import maximum_filter
        e=maximum_filter(np.where(gut,e,0),max(1,int(RES/px)));t=d0.window_transform(w);co=[(t.f-Y)/px-.5,(X-t.c)/px-.5];v=map_coordinates(e,co,order=0,mode='nearest');o=map_coordinates(gut.astype('u1'),co,order=0,mode='nearest')>0;dehn[s]=np.where(o,v,dehn[s])
    gem=np.isfinite(dehn)&eis&m;st[gem]=np.digitize(dehn[gem],(.01,.03,.08));qu[gem]=1
    zs=gaussian_filter(z,300/RES);gy,gx=np.gradient(zs,RES);steil=np.degrees(np.arctan(np.hypot(gx,gy)));A_=st[gem];B=steil[gem];rest=eis&m&~gem;e={}
    print('Eis gemessen %.1f %%, Stufen dort'%(100*gem.sum()/max(1,(eis&m).sum())),np.bincount(A_,minlength=4)/max(1,len(A_)))
    for a,b in((0,.5),(.5,1),(1,2),(2,3),(3,5),(5,8),(8,12),(12,90)):
        w=(B>=a)&(B<b)
        if w.sum()>50:print('  steil %4.1f bis %4.1f Grad: %6d Punkte, Spalten ab 1 %.2f, ab 2 %.2f, ab 3 %.2f'%(a,b,w.sum(),(A_[w]>0).mean(),(A_[w]>1).mean(),(A_[w]>2).mean()))
    # Grenze der Steilheit je Stufe: ab dort hat in der gemessenen Gegend mindestens die Hälfte der Punkte diese Stufe
    for n in(1,2,3):
        g=next((x for x in np.arange(4,25,.25) if ((B>=x)&(B<x+1)).sum()>50 and (A_[(B>=x)&(B<x+1)]>=n).mean()>=.5),K.get('steil_grenzen',[12,24,90])[n-1]);e[n]=float(g)
    e[2]=max(e[2],e[1]+1);e[3]=max(e[3],e[2]+1);st[rest]=np.digitize(steil[rest],(e[1],e[2],e[3]));print('geschätzt ab Steilheit',e,'Stufen dort',np.bincount(st[rest],minlength=4)/max(1,rest.sum()))
    np.save(O+'spalten.npy',st);np.save(O+'quelle.npy',qu);json.dump(dict(gemessen=float(gem.sum()/(eis&m).sum()),grenzen=e),open(O+'spalten.json','w'))
if __name__=='__main__':
    from route import route,ausgabe;ICH=sys.modules['__main__']
    SCH=dict(hoehen=hoehen,boden=boden,spalten=spalten,route=lambda:route(ICH),ausgabe=lambda:ausgabe(ICH))
    zf=O+'zeiten.json';Z=json.load(open(zf)) if os.path.exists(zf) else {}
    liste=[sys.argv[2]] if len(sys.argv)>2 else list(SCH);lf=O+'laden.json';passt=os.path.exists(lf) and json.load(open(lf)).get('rahmen')==json.loads(json.dumps(G))
    if liste==['neu']:liste=[n for n in SCH if n in('route','ausgabe') or not passt or not os.path.exists(O+dict(hoehen='z',boden='boden',spalten='quelle')[n]+'.npy')]      # nur was fehlt oder nicht mehr zum Rahmen passt
    elif 'hoehen' not in liste:assert passt,'Rahmen hat sich geändert, erst mit dem Schritt neu bauen'
    for n in liste:
        t=time.time();print('==',n,flush=True);SCH[n]();Z[n]=[round(time.time()-t,1),round(resource.getrusage(resource.RUSAGE_SELF).ru_maxrss/1024)];json.dump(Z,open(zf,'w'));print('   %.1f s, %d MB Speicher'%tuple(Z[n]),flush=True)

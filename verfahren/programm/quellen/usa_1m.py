"""Laserscan des USGS mit 1 m, für Karten in den USA, wo die Wände genau stimmen sollen. Welche Kacheln gelten, steht in der Konfig unter laserscan (Adresse oder nur der Dateiname, die erste geht vor),
sie liegen in ~/mm_daten/usgs_1m/ und werden bei Bedarf geladen (je 300 bis 400 MB). Je Zelle des Gitters wird gemittelt. An schmalen Nadeln (Konfig nadeln: lat, lon, m, anteil) zählt der höhere Teil der Zelle,
sonst schneidet das Mitteln die Spitze ab. Was der Scan nicht deckt, füllt die nächste Quelle, zum Beispiel hoehen: ["usa_1m","usa"]."""
NAME='3D Elevation Program, Laserscan 1 m, U.S. Geological Survey';LIZENZ='gemeinfrei'
import os,re,numpy as np
ORDNER=os.path.expanduser('~/mm_daten/usgs_1m/')
def datei(u):
    n=u.split('/')[-1];f=ORDNER+n
    if not os.path.exists(f):
        import requests
        if '/' not in u:
            m=re.match(r'USGS_1M_\d+_x\d+y\d+_(.+)\.tif$',n) or re.match(r'USGS_one_meter_x\d+y\d+_(.+)\.tif$',n)
            if not m:raise SystemExit('Kachel des Laserscans mit unbekanntem Namen, bitte die ganze Adresse eintragen: '+u)
            u='https://prd-tnm.s3.amazonaws.com/StagedProducts/Elevation/1m/Projects/%s/TIFF/%s'%(m[1],n)
        os.makedirs(ORDNER,exist_ok=True);t='%s.%d.teil'%(f,os.getpid())
        with requests.get(u,timeout=120,stream=True) as r:
            r.raise_for_status()
            with open(t,'wb') as o:
                for b in r.iter_content(1<<20):o.write(b)
        os.replace(t,f);print('Laserscan geladen',n,flush=True)
    return f
def kasten(u):
    """Lage der Kachel aus ihrem Namen (x44y446: ab 440 km Ost bis 4.460 km Nord), damit nur geladen wird, was gebraucht wird"""
    m=re.search(r'_x(\d+)y(\d+)_',u);return None if not m else (int(m[1])*1e4-10,int(m[2])*1e4-1e4-10,int(m[1])*1e4+1e4+10,int(m[2])*1e4+10)
def fenster(K,x0,y0,x1,y1):
    """Höhen mit 1 m im Kasten (Meter, ganze Zahlen), erste Zeile im Norden"""
    import rasterio
    from rasterio.windows import from_bounds
    A=np.full((int(y1-y0),int(x1-x0)),np.nan,'f4')
    for u in K['laserscan']:
        k=kasten(u)
        if not np.isnan(A).any():break
        if u.startswith('punktwolke:') or (k and (x0>=k[2] or x1<=k[0] or y0>=k[3] or y1<=k[1])):continue
        with rasterio.open(datei(u)) as q:
            assert (q.crs.to_epsg() or 0)%100==int(K['epsg'])%100,'Kachel in einer anderen Zone als die Karte: '+u
            if x0>=q.bounds.right or x1<=q.bounds.left or y0>=q.bounds.top or y1<=q.bounds.bottom:continue
            a=q.read(1,window=from_bounds(x0,y0,x1,y1,q.transform).round_offsets().round_lengths(),boundless=True,fill_value=q.nodata).astype('f4');a[(a==np.float32(q.nodata))|(a<-200)]=np.nan;m=np.isnan(A);A[m]=a[m]
    return A
def hoehen(B,epsg,ziel,form,res,da=None,K={}):
    from pyproj import Transformer
    if not K.get('laserscan'):raise SystemExit('Für usa_1m fehlt laserscan in der Konfig (Namen der Kacheln)')
    k=int(round(res));assert abs(k-res)<1e-6 and abs(ziel.c-round(ziel.c))<1e-6,'usa_1m braucht ein Gitter in ganzen Metern'
    T=Transformer.from_crs(4326,epsg,always_xy=True);nad=[(*T.transform(q['lon'],q['lat']),q['m'],q.get('anteil',.8)) for q in K.get('nadeln',[])];h,w=form;z=np.full(form,np.nan,'f4');xa,yb=ziel.c,ziel.f
    for r in range(0,h,250):
        n=min(250,h-r);y1=yb-r*res
        for c in range(0,w,500):
            m_=min(500,w-c)
            if da is not None and not da[r:r+n,c:c+m_].any():continue
            x0=xa+c*res;a=fenster(K,x0,y1-n*res,x0+m_*res,y1).reshape(n,k,m_,k).transpose(0,2,1,3).reshape(n,m_,k*k);zahl=np.isfinite(a).sum(2);ok=zahl>=k*k*.6;s=np.where(ok,np.nansum(a,2)/np.maximum(zahl,1),np.nan)
            for x,y,R,ant in nad:
                i0,i1=max(int((y1-y-R)//res),0),min(int((y1-y+R)//res)+1,n);j0,j1=max(int((x-R-x0)//res),0),min(int((x+R-x0)//res)+1,m_)
                if i1>i0 and j1>j0:
                    t=a[i0:i1,j0:j1];g=ok[i0:i1,j0:j1];s_=s[i0:i1,j0:j1];s_[g]=np.nanquantile(t[g],ant,axis=1)
            z[r:r+n,c:c+m_]=s
    return z

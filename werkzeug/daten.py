"""Daten holen fuer ein Massiv. Alles getestet am 17.12.2026.
dem(la0,lo0,la1,lo1,epsg,res)  -> Hoehen als Raster (HMA 8 m wo vorhanden, sonst Copernicus 30 m)
gletscher(...)                 -> Maske Eis ja/nein (Randolph Glacier Inventory 6.2)
bild(...)                      -> Satellitenbild Sentinel-2, 10 m, wenig Wolken
osm(...)                       -> Huetten, Gipfel, Wege, Kletterfelsen aus OpenStreetMap
NASA-Schluessel als eine Zeile 'Authorization: Bearer ...' in ~/.nasa.hdr (chmod 600), nie in Ausgaben oder Pakete schreiben."""
import os,re,math,glob,json,subprocess,zipfile,numpy as np,rasterio,requests
from rasterio.merge import merge
from rasterio.warp import reproject,Resampling,transform_bounds,transform as tp
from rasterio.transform import from_origin
from rasterio.features import rasterize
from rasterio.windows import from_bounds
from pyproj import Transformer
O=os.environ.get('MM_DATEN',os.path.expanduser('~/mm_daten'));os.makedirs(O,exist_ok=True);KEY=os.path.expanduser('~/.nasa.hdr')
os.environ['GDAL_DISABLE_READDIR_ON_OPEN']='EMPTY_DIR'
def holen(u,f,kopf=()):
    f=os.path.join(O,f)
    if not os.path.exists(f):      # mehrere Karten laden oft zugleich dieselbe Kachel: einer lädt, die anderen warten
        import fcntl
        os.makedirs(os.path.dirname(f),exist_ok=True)
        with open(f+'.sperre','w') as sp:
            fcntl.flock(sp,fcntl.LOCK_EX)
            if not os.path.exists(f):t='%s.%d.teil'%(f,os.getpid());subprocess.run(['curl','-sSfL','--retry','3',*kopf,'-o',t,u],check=True);os.replace(t,f)
        try:os.remove(f+'.sperre')
        except OSError:pass
    return f
def gitter(la0,lo0,la1,lo1,epsg,res):
    T=Transformer.from_crs(4326,epsg,always_xy=True);X,Y=zip(*[T.transform(a,b) for a in(lo0,lo1) for b in(la0,la1)])
    x0,y1=math.floor(min(X)/100)*100,math.ceil(max(Y)/100)*100;w,h=int((max(X)-x0)//res),int((y1-min(Y))//res)
    return from_origin(x0,y1,res,res),(h,w)
def copernicus(la0,lo0,la1,lo1):
    o=[]
    for la in range(math.floor(la0),math.floor(la1)+1):
        for lo in range(math.floor(lo0),math.floor(lo1)+1):
            n='Copernicus_DSM_COG_10_%s%02d_00_%s%03d_00_DEM'%('N' if la>=0 else 'S',abs(la),'E' if lo>=0 else 'W',abs(lo))
            try:o.append(holen('https://copernicus-dem-30m.s3.amazonaws.com/%s/%s.tif'%(n,n),n+'.tif'))
            except subprocess.CalledProcessError:pass   # Meer
    return o
def auf(src,crs,st,ziel,epsg,form,nod=None,art=Resampling.cubic):
    z=np.full(form,np.nan,'f4');reproject(src,z,src_transform=st,src_crs=crs,dst_transform=ziel,dst_crs='EPSG:%d'%epsg,src_nodata=nod,dst_nodata=np.nan,resampling=art);return z
def hma_kachel(la0,lo0,la1,lo1):
    """Namen der 8-m-Kacheln fuer Himalaya und Karakorum ueber die NASA-Suche (ohne Schluessel)"""
    r=requests.get('https://cmr.earthdata.nasa.gov/search/granules.json',params=dict(short_name='HMA_DEM8m_MOS',bounding_box='%f,%f,%f,%f'%(lo0,la0,lo1,la1),page_size=50)).json()['feed']['entry']
    return [l['href'] for e in r for l in e['links'] if l['href'].startswith('https') and re.search(r'tile-\d+\.tif$',l['href'])]
def dem(la0,lo0,la1,lo1,epsg,res=10,hma=True):
    ziel,form=gitter(la0,lo0,la1,lo1,epsg,res);m=.02;fs=[rasterio.open(f) for f in copernicus(la0-m,lo0-m,la1+m,lo1+m)];a,at=merge(fs,bounds=(lo0-m,la0-m,lo1+m,la1+m));z=auf(a[0],'EPSG:4326',at,ziel,epsg,form);q=np.zeros(form,bool)
    if hma and os.path.exists(KEY):
        for u in dict.fromkeys(hma_kachel(la0,lo0,la1,lo1)):
            with rasterio.open(holen(u,u.split('/')[-1],['-H','@'+KEY,'-c',O+'/ck','-b',O+'/ck'])) as d:
                w=from_bounds(*transform_bounds('EPSG:4326',d.crs,lo0-m,la0-m,lo1+m,la1+m),d.transform).round_offsets().round_lengths()
                try:w=w.intersection(rasterio.windows.Window(0,0,d.width,d.height))
                except rasterio.errors.WindowError:continue
                h=auf(d.read(1,window=w),d.crs,d.window_transform(w),ziel,epsg,form,d.nodata,Resampling.average if res>8 else Resampling.bilinear)
            ok=np.isfinite(h)&~q
            if ok.sum()<100:continue
            v=np.nanmedian(z[ok]-h[ok])          # andere Nullhoehe (Ellipsoid), rund 25 bis 40 m
            h=h+v;ok&=np.abs(h-z)<250            # Ausreisser raus
            z[ok]=h[ok];q|=ok;print(u.split('/')[-1],'angehoben um %.1f m, deckt %.0f %%'%(v,ok.mean()*100))
    return z,ziel,q
RG=dict(zip(range(1,20),'Alaska WesternCanadaUS ArcticCanadaNorth ArcticCanadaSouth GreenlandPeriphery Iceland Svalbard Scandinavia RussianArctic NorthAsia CentralEurope CaucasusMiddleEast CentralAsia SouthAsiaWest SouthAsiaEast LowLatitudes SouthernAndes NewZealand AntarcticSubantarctic'.split()))
def gletscher(la0,lo0,la1,lo1,epsg,ziel,form,region):
    """region: Zahl aus RG, z. B. 15 Everest, 14 Karakorum und Nanga Parbat, 11 Alpen, 17 Anden, 1 Alaska, 18 Neuseeland, 8 Norwegen, 13 Tien Shan"""
    import geopandas as gpd
    n='%02d_rgi62_%s'%(region,RG[region]);d=os.path.join(O,n)
    if not glob.glob(d+'/**/*.shp',recursive=True) or not glob.glob(d+'/**/*.dbf',recursive=True):      # fehlt der Ordner oder wurde beim Aufräumen eine Datei gelöscht
        g=holen('https://cluster.klima.uni-bremen.de/~oggm/rgi/rgi62.zip','rgi62.zip')      # 402 MB, einmal (Spiegel, die alte glims-Adresse ist tot)
        with zipfile.ZipFile(g) as z:z.extract(n+'.zip',O)
        with zipfile.ZipFile(os.path.join(O,n+'.zip')) as z:z.extractall(d)
    s=[x for x in glob.glob(d+'/**/*.shp',recursive=True)][0];k=gpd.read_file(s,bbox=(lo0,la0,lo1,la1)).to_crs(epsg)
    return rasterize(k.geometry,out_shape=form,transform=ziel).astype(bool) if len(k) else np.zeros(form,bool)
def bild(la0,lo0,la1,lo1,epsg,ziel,form,zeit='2019-01-01/2026-10-31',monate=None,wolken=8,anzahl=6,nir=False,einzeln=None,info=None):
    """Farbbild 0..1 (rot, gruen, blau), mehrere Aufnahmen uebereinander, Median je Pixel. monate z. B. (10,11) im Himalaya, (8,9) in den Alpen.
    nir=True      liefert zusaetzlich das nahe Infrarot (fuer Pflanzen), Rueckgabe dann (bild, nir)
    einzeln=f     f(szene, sonne_azimut, sonne_hoehe) wird auf jede Aufnahme (h, w, 3) angewandt, bevor der Median gebildet wird (z. B. Schatten herausteilen)
    info={}       wird mit Aufnahmen, Datum und Sonnenstand gefuellt
    Gerechnet wird sparsam (16 Bit, zeilenweise), damit auch 20 Mio. Punkte in wenig Speicher gehen."""
    J=dict(collections=['sentinel-2-l2a'],bbox=[lo0,la0,lo1,la1],datetime='/'.join(t+('T00:00:00Z' if i==0 else 'T23:59:59Z') for i,t in enumerate(zeit.split('/'))),limit=100,sortby=[dict(field='properties.eo:cloud_cover',direction='asc')],query={'eo:cloud_cover':{'lt':wolken}})
    f=requests.post('https://earth-search.aws.element84.com/v1/search',json=J,timeout=90).json()
    if 'features' not in f:raise RuntimeError(str(f)[:400])
    g=f;f=g['features']
    for _ in range(5):      # weitere Seiten: sonst fuellen die Aufnahmen einer trockenen Nachbarkachel die ersten 100 Treffer
        w=next((l for l in g.get('links',[]) if l.get('rel')=='next' and l.get('body')),None)
        if not w:break
        g=requests.post(w['href'],json=w['body'],timeout=90).json()
        if not g.get('features'):break
        f+=g['features']
    if monate:f=[x for x in f if int(x['properties']['datetime'][5:7]) in monate]
    f.sort(key=lambda x:((x['properties'].get('s2:nodata_pixel_percentage') or 0)>50,x['properties']['eo:cloud_cover']));K={}      # halb leere Aufnahmen zuletzt, sonst bleibt ein Teil der Kachel ohne Bild
    for x in f:K.setdefault(x['properties'].get('grid:code',x['id'][4:9]),[]).append(x)
    S=os.path.join(O,'s2');os.makedirs(S,exist_ok=True);sch='%d_%d_%d_%d_%d'%(ziel.c,ziel.f,ziel.a*100,form[0],form[1])
    def band(x,c):
        """ein Band einer Aufnahme auf das Raster, 16 Bit (0 = keine Daten), im Rohdatenordner aufgehoben"""
        p=os.path.join(S,'%s_%s_%s.npy'%(x['id'],c,sch))
        if os.path.exists(p):return np.load(p)
        with rasterio.open(x['assets'][c]['href']) as d:
            w=from_bounds(*transform_bounds('EPSG:4326',d.crs,lo0,la0,lo1,la1),d.transform).round_offsets().round_lengths()
            try:w=w.intersection(rasterio.windows.Window(0,0,d.width,d.height))
            except rasterio.errors.WindowError:return None
            a=auf(d.read(1,window=w).astype('f4'),d.crs,d.window_transform(w),ziel,epsg,form,0,Resampling.bilinear)
        # ab 2022 liegen die Werte um 1000 hoeher (Verarbeitung 04.00), earth-search gleicht das meist schon aus
        v=x['properties'];off=1000 if (str(v.get('s2:processing_baseline','0'))>='04.00' and v.get('earthsearch:boa_offset_applied') is False) else 0
        a=np.where(np.isfinite(a),np.clip(a-off,1,65535),0).astype('u2');np.save(p,a);return a
    o=[];N=None;inf=[]
    for k,xs in K.items():
        n=leer=0
        for x in xs:
            if n>=anzahl:break
            b=[]
            for c in('red','green','blue'):
                try:b.append(band(x,c))
                except (rasterio.errors.RasterioIOError,KeyError):b.append(None);break      # einzelne Aufnahmen fehlen im Speicher, dann gilt die naechste
            if any(y is None for y in b):continue
            if (b[0]>0).mean()<.02:
                leer+=1
                if leer>(3 if n else 14):break      # die Kachel streift den Ausschnitt nur am Rand. Manche Überflüge treffen nur einen Zipfel der Kachel, deshalb erst nach 14 aufgeben (Marmolada)
                continue
            v=x['properties'];az,el=v.get('view:sun_azimuth'),v.get('view:sun_elevation');a=np.stack(b,-1)
            if einzeln is not None and az is not None:
                ok=a[...,0]>0;a=np.clip(einzeln(a.astype('f4')/10000,az,el)*10000,1,65535).astype('u2');a[~ok]=0
            o.append(a);n+=1;inf.append(dict(id=x['id'],datum=v['datetime'][:10],wolken=v['eo:cloud_cover'],sonne_azimut=az,sonne_hoehe=el,kachel=k));print(x['id'],v['eo:cloud_cover'],flush=True)
            if nir and n==1:
                q=band(x,'nir')
                if q is not None:N=q if N is None else np.where(N>0,N,q)
    if not o:raise RuntimeError('kein Satellitenbild gefunden, wolken oder monate lockern')
    if info is not None:info['aufnahmen']=inf
    B=np.zeros(form+(3,),'f4');st=256
    for r in range(0,form[0],st):
        t=np.stack([a[r:r+st] for a in o]).astype('f4');t[t==0]=np.nan
        with np.errstate(all='ignore'):B[r:r+st]=np.nan_to_num(np.nanmedian(t,0)/10000)
    B=np.clip(B,0,1.5)
    return (B,(np.zeros(form,'f4') if N is None else N.astype('f4')/10000)) if nir else B
def osm_alles(la0,lo0,la1,lo1,teile=4,name=None):
    """Alles Noetige aus der normalen OSM-Schnittstelle (Overpass ist von hier nicht erreichbar). Kleine Kacheln, lehnt der Server eine ab, wird sie geviertelt.
    Liefert dict(punkte=[...], wege=[dict(art, name, linie=[(la,lo),...])], wasser_flaechen=[[(la,lo),...]], wasser_linien=[dict(art, linie)]).
    name: Dateiname zum Aufheben im Rohdatenordner."""
    import xml.etree.ElementTree as E,time
    p=os.path.join(O,name) if name else None
    if p and os.path.exists(p):return json.load(open(p))
    P={};W={};FL={};WL={};REL={}
    def ringe(T):
        """Ufer aus mehreren Stücken zu geschlossenen Ringen verbinden, sonst wird aus einem halben See Wiese (Berg Lake, Kinney Lake)"""
        T=[list(map(tuple,t)) for t in T];aus=[]
        while T:
            l=T.pop(0);weiter=True
            while weiter and l[0]!=l[-1]:
                weiter=False
                for i,t in enumerate(T):
                    if t[0]==t[-1]:continue
                    if t[0]==l[-1]:l=l+t[1:]
                    elif t[-1]==l[-1]:l=l+t[::-1][1:]
                    elif t[-1]==l[0]:l=t[:-1]+l
                    elif t[0]==l[0]:l=t[::-1][:-1]+l
                    else:continue
                    T.pop(i);weiter=True;break
            aus.append(l)
        return aus
    WEG=('path','footway','track','bridleway','steps','cycleway','pedestrian','unclassified','residential','service','tertiary','secondary','primary','trunk','road','living_street','via_ferrata')
    def kachel(b,tiefe=0):
        for versuch in range(3):
            try:
                r=requests.get('https://api.openstreetmap.org/api/0.6/map',params=dict(bbox='%f,%f,%f,%f'%b),headers={'User-Agent':'MountainMasterResearch/1.0'},timeout=120);break
            except requests.RequestException:time.sleep(5);r=None
        if r is None or r.status_code!=200:
            if tiefe<3 and (r is None or r.status_code in(400,509,500,502,503,504)):
                mx,my=(b[0]+b[2])/2,(b[1]+b[3])/2;time.sleep(2)
                for q in((b[0],b[1],mx,my),(mx,b[1],b[2],my),(b[0],my,mx,b[3]),(mx,my,b[2],b[3])):kachel(q,tiefe+1)
            else:print('OSM',b,r.status_code if r is not None else 'kein Netz')
            return
        X=E.fromstring(r.content);N={}
        for n in X.findall('node'):
            N[n.get('id')]=(float(n.get('lat')),float(n.get('lon')));t={x.get('k'):x.get('v') for x in n.findall('tag')}
            if t.get('natural') in('peak','saddle','cliff','cave_entrance','glacier') or t.get('tourism') in('alpine_hut','wilderness_hut','camp_site','hotel','guest_house','hostel') or t.get('place') in('village','hamlet','town','locality') or t.get('mountain_pass')=='yes' or 'climbing' in t or t.get('sport')=='climbing':P[n.get('id')]=dict(la=float(n.get('lat')),lo=float(n.get('lon')),**t)
        for w in X.findall('way'):
            t={x.get('k'):x.get('v') for x in w.findall('tag')};l=[N[x.get('ref')] for x in w.findall('nd') if x.get('ref') in N]
            if len(l)<2:continue
            i=w.get('id')
            if t.get('highway') in WEG:W[i]=dict(art=t['highway'],name=t.get('name',''),linie=l)
            elif t.get('natural')=='water' or t.get('waterway')=='riverbank' or t.get('water'):FL[i]=l
            elif t.get('waterway') in('river','stream'):WL[i]=dict(art=t['waterway'],linie=l)
            else:FL['_'+i]=l           # vielleicht Aussenrand eines Sees, der als Relation gespeichert ist
        for q in X.findall('relation'):
            t={x.get('k'):x.get('v') for x in q.findall('tag')}
            if t.get('natural')=='water' or t.get('water'):REL[q.get('id')]=['_'+m.get('ref') for m in q.findall('member') if m.get('type')=='way' and m.get('role') in('outer','')]
        time.sleep(1)
    for i in range(teile):
        for j in range(teile):kachel((lo0+(lo1-lo0)*i/teile,la0+(la1-la0)*j/teile,lo0+(lo1-lo0)*(i+1)/teile,la0+(la1-la0)*(j+1)/teile))
    fl=[v for k,v in FL.items() if not k.startswith('_')]+[l for M in REL.values() for l in ringe([FL[k] for k in dict.fromkeys(M) if k in FL])]
    o=dict(punkte=list(P.values()),wege=list(W.values()),wasser_flaechen=fl,wasser_linien=list(WL.values()))
    if p:json.dump(o,open(p,'w'))
    return o
def osm(la0,lo0,la1,lo1,teile=4):
    """Punkte mit Namen (Gipfel, Scharten, Huetten, Kletterfelsen). Wege und Wasser liefert osm_alles()."""
    return osm_alles(la0,lo0,la1,lo1,teile)['punkte']

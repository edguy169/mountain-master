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
    if not os.path.exists(f):
        subprocess.run(['curl','-sSfL','--retry','3',*kopf,'-o',f+'.teil',u],check=True);os.rename(f+'.teil',f)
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
    if not os.path.isdir(d):
        g=holen('https://www.glims.org/RGI/rgi62_files/rgi62.zip','rgi62.zip')      # 402 MB, einmal
        with zipfile.ZipFile(g) as z:z.extract(n+'.zip',O)
        with zipfile.ZipFile(os.path.join(O,n+'.zip')) as z:z.extractall(d)
    s=[x for x in glob.glob(d+'/**/*.shp',recursive=True)][0];k=gpd.read_file(s,bbox=(lo0,la0,lo1,la1)).to_crs(epsg)
    return rasterize(k.geometry,out_shape=form,transform=ziel).astype(bool) if len(k) else np.zeros(form,bool)
def bild(la0,lo0,la1,lo1,epsg,ziel,form,zeit='2019-01-01/2026-10-31',monate=None,wolken=8,anzahl=6):
    """Farbbild 0..1 (rot, gruen, blau), mehrere Aufnahmen uebereinander, Median je Pixel. monate z. B. (10,11) im Himalaya, (8,9) in den Alpen"""
    J=dict(collections=['sentinel-2-l2a'],bbox=[lo0,la0,lo1,la1],datetime='/'.join(t+('T00:00:00Z' if i==0 else 'T23:59:59Z') for i,t in enumerate(zeit.split('/'))),limit=100,sortby=[dict(field='properties.eo:cloud_cover',direction='asc')],query={'eo:cloud_cover':{'lt':wolken}})
    f=requests.post('https://earth-search.aws.element84.com/v1/search',json=J,timeout=90).json()
    if 'features' not in f:raise RuntimeError(str(f)[:400])
    f=f['features']
    if monate:f=[x for x in f if int(x['properties']['datetime'][5:7]) in monate]
    f.sort(key=lambda x:x['properties']['eo:cloud_cover']);K={}
    for x in f:K.setdefault(x['properties'].get('grid:code',x['id'][4:9]),[]).append(x)
    o=[]
    for x in [y for k in K.values() for y in k[:anzahl]]:
        b=[]
        for c in('red','green','blue'):
            with rasterio.open(x['assets'][c]['href']) as d:
                w=from_bounds(*transform_bounds('EPSG:4326',d.crs,lo0,la0,lo1,la1),d.transform).round_offsets().round_lengths()
                try:w=w.intersection(rasterio.windows.Window(0,0,d.width,d.height))
                except rasterio.errors.WindowError:break
                b.append(auf(d.read(1,window=w).astype('f4'),d.crs,d.window_transform(w),ziel,epsg,form,0,Resampling.bilinear))
        if len(b)==3:o.append(np.stack(b,-1));print(x['id'],x['properties']['eo:cloud_cover'])
    return np.clip(np.nanmedian(np.stack(o),0)/10000,0,1.5)
def osm(la0,lo0,la1,lo1,teile=4):
    """Punkte mit Namen aus der normalen OSM-Schnittstelle (Overpass ist von hier nicht erreichbar). Kleine Kacheln, sonst lehnt der Server ab."""
    import xml.etree.ElementTree as E,time;P={}
    for i in range(teile):
        for j in range(teile):
            b=(lo0+(lo1-lo0)*i/teile,la0+(la1-la0)*j/teile,lo0+(lo1-lo0)*(i+1)/teile,la0+(la1-la0)*(j+1)/teile)
            r=requests.get('https://api.openstreetmap.org/api/0.6/map',params=dict(bbox='%f,%f,%f,%f'%b),headers={'User-Agent':'MountainMasterResearch/1.0'},timeout=90)
            if r.status_code!=200:print('OSM',b,r.status_code);continue
            for n in E.fromstring(r.content).findall('node'):
                t={x.get('k'):x.get('v') for x in n.findall('tag')}
                if t.get('natural') in('peak','saddle','cliff','cave_entrance') or t.get('tourism') in('alpine_hut','wilderness_hut','camp_site') or 'climbing' in t or t.get('sport')=='climbing':P[n.get('id')]=dict(la=float(n.get('lat')),lo=float(n.get('lon')),**t)
            time.sleep(1)
    return list(P.values())

"""Schritt 1: Rohdaten eines Massivs laden und als Raster in ~/mm_arbeit/NN/ ablegen."""
import sys,os,json,math,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.join(H,'..','..','..','werkzeug'))
def konfig(nr):
    K=json.load(open(os.path.join(H,'..','..','konfig','massiv_%02d.json'%int(nr)),encoding='utf8'))
    if os.environ.get('MM_PROBE'):K['ordner']='probe_'+os.environ['MM_PROBE']      # kleiner Ausschnitt zum Ausprobieren (ausschnitt.py), eigener Arbeitsordner und eigener Ausgabeordner
    return K
def arbeit(nr):
    p=os.path.expanduser('~/mm_arbeit/%02d%s/'%(int(nr),os.environ.get('MM_PROBE','')));os.makedirs(p,exist_ok=True);return p
def laden(nr,neu=False):
    import daten as d,laender
    K=konfig(nr);A=arbeit(nr);B=K['grenzen'];ziel,form=d.gitter(*B,K['epsg'],K['res'])
    json.dump(dict(ziel=list(ziel)[:6],form=list(form)),open(A+'gitter.json','w'))
    if neu or not os.path.exists(A+'z.npy'):
        if K.get('hoehen') and hasattr(laender,K['hoehen']):   # eine Quelle direkt, ohne Angleichung an Copernicus (die ist an steilen Waenden falsch)
            z=getattr(laender,K['hoehen'])(B,K['epsg'],ziel,form,K['res']).astype('f4')
            if np.isnan(z).any():
                z0,_,_=d.dem(*B,K['epsg'],K['res']);z[np.isnan(z)]=z0[np.isnan(z)]
        else:z=laender.beste_hoehen(*B,K['epsg'],K['res'])[0]
        np.save(A+'z.npy',z.astype('f4'));print('Hoehen',z.shape,float(np.nanmin(z)),float(np.nanmax(z)),flush=True)
    if neu or not os.path.exists(A+'bild.npy'):
        try:
            info={};b=d.bild(*B,K['epsg'],ziel,form,monate=K.get('bild_monate'),info=info);np.save(A+'bild.npy',b);json.dump(info,open(A+'bild.json','w'),default=str);print('Bild',getattr(b,'shape',None),flush=True)
        except Exception as e:print('Bild geht nicht',repr(e)[:200],flush=True)
    if neu or not os.path.exists(A+'osm.json'):
        try:
            o=d.osm_alles(*B);json.dump(o,open(A+'osm.json','w'),default=str);print('OSM',{k:len(v) for k,v in o.items()} if isinstance(o,dict) else type(o),flush=True)
        except Exception as e:print('OSM geht nicht',repr(e)[:200],flush=True)

def laden_30m(K,B,ziel,form):
    """Copernicus 30 m auf das feine Gitter. Kubisch und danach leicht geglättet (15 m), sonst sieht man in steilen Flanken die Treppen der 30-m-Zellen"""
    import daten as d
    from scipy import ndimage as ndi
    from rasterio.merge import merge
    import rasterio
    from rasterio.warp import Resampling
    m=.02;fs=[rasterio.open(f) for f in d.copernicus(B[0]-m,B[1]-m,B[2]+m,B[3]+m)];a,at=merge(fs,bounds=(B[1]-m,B[0]-m,B[3]+m,B[2]+m));z=d.auf(a[0],'EPSG:4326',at,ziel,K['epsg'],form,None,Resampling.cubic_spline)
    for q in K.get('loecher',[]):z=loch(z,q,ziel,K)
    return ndi.gaussian_filter(z,1.5).astype('f4')
def loch(z,q,ziel,K):
    """Copernicus hat an sehr steilen Gipfeln Löcher, die nur glatt aufgefüllt sind. Dort gelten die Höhen von ALOS World 3D (30 m, frei auch für Verkauf, mit Nennung der JAXA).
    Am Rand des Lochs wird der Unterschied weich hineingezogen, damit keine Stufe entsteht."""
    import urllib.request,rasterio
    from rasterio.warp import reproject,Resampling
    from pyproj import Transformer
    from scipy import ndimage as ndi
    D=os.path.expanduser('~/mm_daten/alos/');os.makedirs(D,exist_ok=True);api='https://planetarycomputer.microsoft.com/api/';m=.02
    S=json.load(urllib.request.urlopen(api+'stac/v1/search?collections=alos-dem&bbox=%f,%f,%f,%f'%(q['lon0']-m,q['lat0']-m,q['lon1']+m,q['lat1']+m),timeout=60));al=np.full(z.shape,np.nan,'f4')
    for f in S['features']:
        p=D+f['id']+'.tif'
        if not os.path.exists(p):urllib.request.urlretrieve(json.load(urllib.request.urlopen(api+'sas/v1/sign?href='+f['assets']['data']['href'],timeout=60))['href'],p)
        r=rasterio.open(p);a=r.read(1).astype('f4');a[a<-100]=np.nan;t=np.full(z.shape,np.nan,'f4');reproject(a,t,src_transform=r.transform,src_crs=4326,dst_transform=ziel,dst_crs=K['epsg'],resampling=Resampling.bilinear,src_nodata=np.nan,dst_nodata=np.nan);al=np.where(np.isfinite(t),t,al)
    T=Transformer.from_crs(4326,K['epsg'],always_xy=True);E=[~ziel*T.transform(lo,la) for la in (q['lat0'],q['lat1']) for lo in (q['lon0'],q['lon1'])];i0,i1=int(min(e[1] for e in E)),int(max(e[1] for e in E));j0,j1=int(min(e[0] for e in E)),int(max(e[0] for e in E))
    g=60;s=(slice(max(0,i0-g),i1+g),slice(max(0,j0-g),j1+g));c,a=z[s],al[s];a=np.where(np.isfinite(a),a,c);M=np.zeros(c.shape,bool);M[g:-g,g:-g]=True
    dist,ix=ndi.distance_transform_edt(M,return_indices=True);dd=ndi.gaussian_filter(c-a,4)[ix[0],ix[1]]*np.exp(-dist*K['res']/110.);aus=np.where(M,a+dd,c)
    print('Loch gefüllt',c.shape,'geändert bis',round(float(np.abs(aus-c).max())),'m',flush=True);z=z.copy();z[s]=aus;return z

def laden_stueck(nr,was=('z','eis','bild','osm')):
    """Ein Stück aus daten/karten.json (P312): Grenze im Tal aus groben Höhen, dazu 2 km Streifen der Nachbarn. Alles als Raster in ~/mm_arbeit/NN/.
    dom.npy: 1 eigenes Stück, 2 Streifen der Nachbarn (wird mitgerechnet, aber nicht gespeichert), 0 außerhalb."""
    import daten as d,laender,grenze
    from scipy import ndimage as ndi
    from rasterio.features import rasterize
    from rasterio.transform import from_origin
    from pyproj import Transformer
    K=konfig(nr);A=arbeit(nr);KA=json.load(open(os.path.join(H,'..','..','..','daten','karten.json')));st=next(s for g in KA['gebiete'] for s in g['stuecke'] if s['nr']==K['stueck']);b=st['grenzen']
    if not os.path.exists(A+'grob.npy'):
        B0=(b[0]-.05,b[1]-.1,b[2]+.06,b[3]+.09);z,zl,_=d.dem(*B0,K['epsg'],30,hma=False);np.save(A+'grob.npy',z);json.dump(dict(ziel=list(zl)[:6],form=list(z.shape),B=B0),open(A+'grob.json','w'))
    if not os.path.exists(A+'grenze.json'):(grenze.stueck_punkte if K.get('grenze_punkte') else grenze.stueck)(nr)
    G=json.load(open(A+'grob.json'));stg=np.load(A+'stueck.npy');x0,y1,rg=G['ziel'][2],G['ziel'][5],G['ziel'][0];fern=ndi.distance_transform_edt(~stg)*rg<=2000;rr,cc=np.nonzero(fern)
    Ti=Transformer.from_crs(K['epsg'],4326,always_xy=True);T=Transformer.from_crs(4326,K['epsg'],always_xy=True)
    xa,xb,ya,yb=x0+cc.min()*rg-100,x0+cc.max()*rg+100,y1-rr.max()*rg-100,y1-rr.min()*rg+100;res=K['res'];xa,yb=math.floor(xa/100)*100,math.ceil(yb/100)*100;w,h=int((xb-xa)//res),int((yb-ya)//res);ziel=from_origin(xa,yb,res,res);form=(h,w)
    mj=os.path.join(H,'..','..','..','massive',K['ordner'],'massiv.json')
    if os.path.exists(mj):      # Neubau: dasselbe Gitter wie der gespeicherte Stand, damit Felder und ihre Nummern an derselben Stelle bleiben
        M0=json.load(open(mj))
        if M0.get('raster',{}).get('res')==res:xa,yb=M0['ursprung'][0]-res/2,M0['ursprung'][1]+res/2;w,h=M0['raster']['nx'],M0['raster']['ny'];xb,ya=xa+w*res,yb-h*res;ziel=from_origin(xa,yb,res,res);form=(h,w)
    E=[Ti.transform(x,y) for x in (xa,xb) for y in (ya,yb)];B=(min(e[1] for e in E),min(e[0] for e in E),max(e[1] for e in E),max(e[0] for e in E))
    json.dump(dict(ziel=list(ziel)[:6],form=list(form),B=B),open(A+'gitter.json','w'));print('Gitter',form,'Kasten',[round(v,4) for v in B],flush=True)
    if not os.path.exists(A+'dom.npy'):
        L=json.load(open(A+'grenze.json'))['linie'];xy=[T.transform(lo,la) for la,lo,_ in L];dom=rasterize([dict(type='Polygon',coordinates=[xy+[xy[0]]])],out_shape=form,transform=ziel,dtype='uint8')
        k=6;kl=dom[::k,::k]>0;str_=(ndi.distance_transform_edt(~kl)*res*k<=2000)&~kl;dom[np.kron(str_,np.ones((k,k),bool))[:h,:w]&(dom==0)]=2;np.save(A+'dom.npy',dom);print('Stück km²',round(float((dom==1).sum())*res*res/1e6,1),'mit Streifen',round(float((dom>0).sum())*res*res/1e6,1),flush=True)
    if 'z' in was and not os.path.exists(A+'z.npy'):
        if K.get('hoehen')=='copernicus':      # 30 m auf 5 m, danach die Türme nach Beschreibung nachformen (tuerme.py)
            z=laden_30m(K,B,ziel,form);np.save(A+'z_roh.npy',z)
            if os.path.exists(os.path.join(H,'tuerme.py')):
                import tuerme;z=tuerme.formen(nr,z)
        else:z=laender.schweiz(B,K['epsg'],ziel,form,res)
        print('Höhen fehlen',int(np.isnan(z).sum()),flush=True)
        if np.isnan(z).any():      # Rand außerhalb der Schweiz oder fehlende Kachel: aus den groben Höhen
            zg=np.load(A+'grob.npy');i,j=np.nonzero(np.isnan(z));z[i,j]=ndi.map_coordinates(np.nan_to_num(zg),[((y1-(yb-(i+.5)*res))/rg-.5),((xa+(j+.5)*res-x0)/rg-.5)],order=1)
        np.save(A+'z.npy',z.astype('f4'));print('Höhen',z.shape,float(z.min()),float(z.max()),flush=True);del z
    if 'eis' in was and K.get('rgi') and not os.path.exists(A+'eis.npy'):
        e=d.gletscher(*B,K['epsg'],ziel,form,K['rgi']);np.save(A+'eis.npy',e);print('Gletscher km²',round(float(e.sum())*res*res/1e6,1),flush=True)
        if K.get('tuerme'):
            import tuerme;tuerme.eis_setzen(nr)
    if 'bild' in was and not os.path.exists(A+'bild.npy'):
        try:
            rb=K.get('bild_res',res);zb=from_origin(xa,yb,rb,rb);fb=(int(h*res//rb),int(w*res//rb));info={};bi=d.bild(*B,K['epsg'],zb,fb,monate=K.get('bild_monate'),info=info);np.save(A+'bild.npy',bi);json.dump(info,open(A+'bild.json','w'),default=str);print('Bild',getattr(bi,'shape',None),getattr(bi,'dtype',None),flush=True)
        except Exception as e_:print('Bild geht nicht',repr(e_)[:300],flush=True)
    if 'osm' in was and not os.path.exists(A+'osm.json'):
        try:
            o=d.osm_alles(*B,name='osm_%02d.json'%int(nr));json.dump(o,open(A+'osm.json','w'),default=str);print('OSM',{k_:len(v) for k_,v in o.items()},flush=True)
        except Exception as e_:print('OSM geht nicht',repr(e_)[:300],flush=True)
if __name__=='__main__':
    if konfig(sys.argv[1]).get('stueck') and konfig(sys.argv[1]).get('kachel_km'):laden_stueck(int(sys.argv[1]),tuple(sys.argv[2:]) or ('z','eis','bild','osm'))
    else:laden(sys.argv[1],'neu' in sys.argv)

"""Schritt 1: Rohdaten eines Massivs laden und als Raster in ~/mm_arbeit/NN/ ablegen."""
import sys,os,json,math,glob,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.join(H,'..','..','..','werkzeug'))
def konfig(nr):
    """Konfig der Karte, dazu ihre Wegdatei massiv_SCHLUESSEL_wege.json mit den von Hand berichtigten Lagen (wege, orte_zusatz, orte_berichtigt)"""
    p=os.path.join(H,'..','..','konfig','massiv_%s'%nr);K=json.load(open(p+'.json',encoding='utf8'))
    if os.path.exists(p+'_wege.json'):K['_wege']=json.load(open(p+'_wege.json',encoding='utf8'))
    return K
def ziele(nr):
    """Kennungen der Ziele dieses Stuecks aus daten/karten.json. In einem Rechercheordner koennen Ziele mehrerer Stuecke liegen (G6)"""
    K=konfig(nr);KA=json.load(open(os.path.join(H,'..','..','..','daten','karten.json')));return next(s for g in KA['gebiete'] for s in g['stuecke'] if s['nr']==K['stueck'])['ziele']
def recherche(nr):
    """Recherchedateien nur der eigenen Ziele, aus allen Ordnern der Konfig (G6)"""
    K=konfig(nr);Z=set(ziele(nr));out=[]
    for n in K.get('recherche',[K['nr']]):
        for f in sorted(glob.glob(os.path.join(H,'..','..','..','recherche','massiv_%02d'%n,'*.json'))):
            if os.path.basename(f)[:-5] in Z:out.append(json.load(open(f,encoding='utf8')))
    return out
def arbeit(nr):
    p=os.path.expanduser('~/mm_arbeit/%s/'%nr);os.makedirs(p,exist_ok=True);return p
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

def nachbarrechteck(nr):
    """Zeilen und Spalten der fertigen Nachbarkarte (ein Rechteck auf demselben Gitter) im eigenen Raster, None ohne Nachbarkarte (G6)"""
    K=konfig(nr);n=K.get('grenze',{}).get('nachbarkarte')
    if not n:return None
    kn=json.load(open(os.path.join(H,'..','..','..','massive',n,'massiv.json')));G=json.load(open(arbeit(nr)+'gitter.json'));r=K['res'];assert kn['raster']['res']==r
    j=(kn['ursprung'][0]-(G['ziel'][2]+r/2))/r;i=((G['ziel'][5]-r/2)-kn['ursprung'][1])/r;assert abs(i-round(i))<1e-6 and abs(j-round(j))<1e-6,'die Gitter liegen nicht genau aufeinander'
    return int(round(i)),int(round(i))+kn['raster']['ny'],int(round(j)),int(round(j))+kn['raster']['nx']
def an_nachbarkarte(nr,dom,alt=None):
    """Die Grenze zur fertigen Nachbarkarte liegt genau auf deren Rand: kein Punkt doppelt, keine Lücke. alt: Stand davor (Punkte des eigenen Stücks am Rand bleiben es)"""
    R=nachbarrechteck(nr)
    if R is None:return dom
    i0,i1,j0,j1=R;k=15;h,w=dom.shape;a,b,c,d_=max(i0-k,0),min(i1+k,h),max(j0-k,0),min(j1+k,w)
    dom[max(i0,0):i1,max(j0,0):j1][dom[max(i0,0):i1,max(j0,0):j1]==1]=2
    if alt is None:      # am Anfang: ein Streifen von 60 m um das Rechteck gehoert zum eigenen Stueck, wo dieses auf 100 m herankommt
        import cv2
        q=(dom[a:b,c:d_]==1).astype('u1');nah=cv2.dilate(q,np.ones((31,31),'u1'))>0;inn=np.zeros(nah.shape,bool);inn[i0-a:i1-a,j0-c:j1-c]=True;t=dom[a:b,c:d_];t[nah&~inn]=1
    return dom
def bild_teile(d,K,xa,yb,rb,fb,info,zeilen=900):
    """Satellitenbild in Streifen, damit der Speicher reicht (G6). Ein großes Stück liegt in mehreren Aufnahmen, jede stünde sonst in voller Größe im Speicher"""
    from rasterio.transform import from_origin
    from pyproj import Transformer
    if fb[0]*fb[1]<16e6:
        zb=from_origin(xa,yb,rb,rb);return d.bild(*ecken(K,xa,yb-fb[0]*rb,xa+fb[1]*rb,yb),K['epsg'],zb,fb,monate=K.get('bild_monate'),info=info)
    out=np.zeros(fb+(3,),'f4');info['aufnahmen']=[]
    for r in range(0,fb[0],zeilen):
        n=min(zeilen,fb[0]-r);y=yb-r*rb;i_={};out[r:r+n]=d.bild(*ecken(K,xa,y-n*rb,xa+fb[1]*rb,y),K['epsg'],from_origin(xa,y,rb,rb),(n,fb[1]),monate=K.get('bild_monate'),info=i_,anzahl=5);info['aufnahmen']+=[a for a in i_['aufnahmen'] if a not in info['aufnahmen']]
    return out
def ecken(K,xa,ya,xb,yb):
    from pyproj import Transformer
    Ti=Transformer.from_crs(K['epsg'],4326,always_xy=True);E=[Ti.transform(x,y) for x in (xa,xb) for y in (ya,yb)];return min(e[1] for e in E),min(e[0] for e in E),max(e[1] for e in E),max(e[0] for e in E)
def scan(K,B,ziel,form,res):
    """Laserscan des USGS mit 1 m (G8 Tahquitz), auf das Gitter gemittelt. Kacheln der Konfig (laserscan, die erste hat Vorrang) liegen in ~/mm_arbeit/usgs/.
    Was fehlt, kommt aus der nächsten Kachel und zuletzt aus dem Bilddienst des USGS. Jede Quelle wird an der Naht auf die schon vorhandenen Höhen gezogen (Unterschied geglättet, läuft auf 300 m aus), damit keine Stufe bleibt"""
    import rasterio,laender,requests
    from rasterio.warp import reproject,Resampling
    from scipy import ndimage as ndi
    P=os.path.expanduser('~/mm_arbeit/usgs/');os.makedirs(P,exist_ok=True);z=np.full(form,np.nan,'f4')
    def dazu(neu,name):
        ok=np.isfinite(neu)&(neu>-100)&(neu<9000);leer=np.isnan(z)
        if not (ok&leer).any():return
        beide=ok&~leer
        if beide.any():
            d=z[beide]-neu[beide];print('  ',name,'Unterschied in der Überdeckung Mitte %.2f m, 95 %% unter %.2f m'%(np.median(d),np.percentile(np.abs(d-np.median(d)),95)),flush=True)
            m=float(np.median(d));q=np.zeros(form,'f4');q[beide]=np.clip(d-m,-15,15);g=ndi.gaussian_filter(beide.astype('f4'),12);q=np.where(g>1e-3,ndi.gaussian_filter(q,12)/np.maximum(g,1e-3),0)
            ab,ix=ndi.distance_transform_edt(~beide,return_indices=True);kor=m+q[ix[0],ix[1]]*np.clip(1-ab*res/300,0,1)
        else:kor=0.
        w=ok&leer;z[w]=(neu+kor)[w];print('  ',name,'neu gefüllt km²',round(float(w.sum())*res*res/1e6,2),'noch leer km²',round(float(np.isnan(z).sum())*res*res/1e6,2),flush=True)
    for u in K['laserscan']:
        f=P+u.split('/')[-1]
        if not os.path.exists(f):
            with requests.get('https://prd-tnm.s3.amazonaws.com/StagedProducts/Elevation/1m/Projects/'+u,stream=True,timeout=600) as r:
                r.raise_for_status()
                with open(f+'.teil','wb') as o:
                    for b in r.iter_content(1<<20):o.write(b)
            os.replace(f+'.teil',f)
        neu=np.full(form,np.nan,'f4')
        with rasterio.open(f) as d:reproject(rasterio.band(d,1),neu,src_nodata=d.nodata,dst_transform=ziel,dst_crs='EPSG:%d'%K['epsg'],dst_nodata=np.nan,resampling=Resampling.average,warp_mem_limit=512)
        dazu(neu,u.split('/')[-1])
    if np.isnan(z).any():dazu(laender.usa(B,K['epsg'],ziel,form,res).astype('f4'),'Bilddienst USGS')
    return z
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
        rg_=K.get('grenze',{}).get('rand_grad',[.05,.1,.06,.09]);B0=(b[0]-rg_[0],b[1]-rg_[1],b[2]+rg_[2],b[3]+rg_[3]);z,zl,_=d.dem(*B0,K['epsg'],30,hma=False);np.save(A+'grob.npy',z);json.dump(dict(ziel=list(zl)[:6],form=list(z.shape),B=B0),open(A+'grob.json','w'))
    if not os.path.exists(A+'grenze.json'):grenze.stueck(nr)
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
        k=6;kl=dom[::k,::k]>0;str_=(ndi.distance_transform_edt(~kl)*res*k<=2000)&~kl;dom[np.kron(str_,np.ones((k,k),bool))[:h,:w]&(dom==0)]=2;dom=an_nachbarkarte(nr,dom);np.save(A+'dom.npy',dom);print('Stück km²',round(float((dom==1).sum())*res*res/1e6,1),'mit Streifen',round(float((dom>0).sum())*res*res/1e6,1),flush=True)
    if 'z' in was and not os.path.exists(A+'z.npy'):
        z=scan(K,B,ziel,form,res) if K['hoehen']=='scan' else getattr(laender,K['hoehen'])(B,K['epsg'],ziel,form,res);print('Höhen fehlen',int(np.isnan(z).sum()),flush=True)
        if np.isnan(z).any():      # Rand außerhalb der Schweiz oder fehlende Kachel: aus den groben Höhen
            zg=np.load(A+'grob.npy');i,j=np.nonzero(np.isnan(z));z[i,j]=ndi.map_coordinates(np.nan_to_num(zg),[((y1-(yb-(i+.5)*res))/rg-.5),((xa+(j+.5)*res-x0)/rg-.5)],order=1)
        np.save(A+'z.npy',z.astype('f4'));print('Höhen',z.shape,float(z.min()),float(z.max()),flush=True);del z
    if K.get('feine_wand') and not os.path.exists(A+'fein.npy'):      # G8 Tahquitz: der Laserscan mit 1 m rund um den Fels, für die Wandnetze
        import rasterio
        x,y=T.transform(*K['feine_wand']['mitte'][::-1]);r_=K['feine_wand']['umkreis_m']+80;x0f,y1f=math.floor(x-r_),math.floor(y+r_);n=int(2*r_);aus=np.full((n,n),np.nan,'f4')
        for u in K['laserscan']:
            with rasterio.open(os.path.expanduser('~/mm_arbeit/usgs/')+u.split('/')[-1]) as d_:
                q=d_.read(1,window=rasterio.windows.from_bounds(x0f,y1f-n,x0f+n,y1f,d_.transform).round_offsets().round_lengths(),boundless=True,fill_value=d_.nodata)[:n,:n];m=np.isnan(aus)&(q>-100)&(q<9000);aus[m]=q[m]
            if not np.isnan(aus).any():break
        assert not np.isnan(aus).any();np.save(A+'fein.npy',aus);json.dump(dict(x0=x0f,y1=y1f,n=n),open(A+'fein.json','w'));print('Laserscan am Fels',aus.shape,float(aus.min()),float(aus.max()),flush=True)
    if 'eis' in was and K.get('rgi') and not os.path.exists(A+'eis.npy'):
        e=d.gletscher(*B,K['epsg'],ziel,form,K['rgi']);np.save(A+'eis.npy',e);print('Gletscher km²',round(float(e.sum())*res*res/1e6,1),flush=True)
    if 'bild' in was and not os.path.exists(A+'bild.npy'):
        try:
            rb=K.get('bild_res',res);zb=from_origin(xa,yb,rb,rb);fb=(int(h*res//rb),int(w*res//rb));info={};bi=bild_teile(d,K,xa,yb,rb,fb,info);np.save(A+'bild.npy',bi);json.dump(info,open(A+'bild.json','w'),default=str);print('Bild',getattr(bi,'shape',None),getattr(bi,'dtype',None),flush=True)
        except Exception as e_:print('Bild geht nicht',repr(e_)[:300],flush=True)
    if 'osm' in was and not os.path.exists(A+'osm.json'):
        try:
            alt_get=d.requests.get
            def geduldig(u,**k_):      # G6: bei zu vielen Anfragen (429, 509) warten und noch einmal, sonst fehlt die Kachel in der Karte
                import time
                for i_ in range(12):
                    r_=alt_get(u,**k_)
                    if r_.status_code not in (429,509):return r_
                    w_=min(600,int(r_.headers.get('Retry-After') or 60*(i_+1)));print('OSM bittet um Pause',w_,'s',flush=True);time.sleep(w_+2)
                raise RuntimeError('OSM lehnt ab, Karte wäre unvollständig')
            d.requests.get=geduldig
            o=d.osm_alles(*B,name='osm_%s.json'%nr);json.dump(o,open(A+'osm.json','w'),default=str);print('OSM',{k_:len(v) for k_,v in o.items()},flush=True)
        except Exception as e_:print('OSM geht nicht',repr(e_)[:300],flush=True)
if __name__=='__main__':
    if konfig(sys.argv[1]).get('stueck') and konfig(sys.argv[1]).get('kachel_km'):laden_stueck(sys.argv[1],tuple(sys.argv[2:]) or ('z','eis','bild','osm'))
    else:laden(sys.argv[1],'neu' in sys.argv)

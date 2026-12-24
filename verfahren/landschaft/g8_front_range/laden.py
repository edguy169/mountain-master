"""Schritt 1: Rohdaten eines Massivs laden und als Raster in ~/mm_arbeit/NN/ ablegen."""
import sys,os,json,math,glob,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.join(H,'..','..','..','werkzeug'))
def konfig(nr):return json.load(open(os.path.join(H,'..','..','konfig','massiv_%s.json'%nr)))
def ziele(nr):
    """Kennungen der Ziele dieses Stuecks aus daten/karten.json. In einem Rechercheordner koennen Ziele mehrerer Stuecke liegen (G6)"""
    K=konfig(nr);KA=json.load(open(os.path.join(H,'..','..','..','daten','karten.json')));return next(s for g in KA['gebiete'] for s in g['stuecke'] if s['nr']==K['stueck'])['ziele']
def recherche(nr):
    """Recherchedateien nur der eigenen Ziele, aus allen Ordnern der Konfig (G6)"""
    K=konfig(nr);Z=set(ziele(nr));out=[]
    for n in K.get('recherche',[K['nr']]):
        for f in sorted(glob.glob(os.path.join(H,'..','..','..','recherche','massiv_%02d'%n,'*.json'))):
            if os.path.basename(f)[:-5] in Z:out.append(json.load(open(f,encoding='utf8')))
    return berichtigt(nr,out)
def berichtigt(nr,D_):
    """Lagen, Werte und Gefahren der Recherche fuer diese Karte berichtigt. Die Recherche selbst bleibt, wie sie ist.
    massiv_NN_wege.json: je Route die Wegpunkte und der Punkt, an dem jeder Abschnitt endet, je Ort die Lage. Konfig: abschnitt_korrektur und route_wert (mit Grund).
    Steinschlag aus der Recherche gilt nur bei bruechigem Fels, in Rinnen oder wo er eigens beschrieben ist (Nachtrag vom 24.12.2026), Eisschlag, Wechten und Spalten nur, wo es Eis gibt"""
    import re
    K=konfig(nr);f=os.path.join(H,'..','..','konfig','massiv_%s_wege.json'%nr);W=json.load(open(f,encoding='utf8')) if os.path.exists(f) else dict(routen={},orte={})
    for D in D_:
        for r in D['routen']:
            q=W['routen'].get(r['id'])
            if q:
                r['wegpunkte']=[dict(p) for p in q['wegpunkte']];r['ende_punkt']=q['ende_punkt'];z=[p['z'] for p in r['wegpunkte']];e=[0]+q['ende_punkt']
                for a,i,j in zip(r['abschnitte'],e,e[1:]):a['von_z'],a['bis_z']=z[i],z[j]
                if q.get('verlauf'):r['verlauf']=q['verlauf']
                r['offen']=re.sub(r'(Die Wegpunkte sind auf dem Höhenraster[^.]*\.|Das Raster zeigt den schmalen Turm nur mit 3632 m\.)\s*','',str(r.get('offen') or ''));r['offen']='Lage am Laserscan, an der Landkarte und nach Beschreibungen gesetzt, zwischen den bekannten Stellen geschätzt. '+r['offen']
            for a in r['abschnitte']:
                g=a.get('gefahr')
                if g=='stein' and not(a.get('fest') in ('brüchig','sehr brüchig') or a.get('baustein')=='Rinne' or re.search('steinschl|brüchig|schutt',str(a['name']).lower())):a['gefahr']=None
                if g in ('serac','wechte','spalten') and not K.get('eisgefahr_recherche'):a['gefahr']=None
            for k in K.get('route_korrektur',[]):
                if k['route']==r['id']:
                    r['wert_fels']=k['fels']
                    for a,v in zip(r['abschnitte'],k['abschnitte']):a['fels']=v
        for o in D.get('orte',[]):
            q=W['orte'].get(o['name'])
            if q:o['lat'],o['lon'],o['z']=q['lat'],q['lon'],q['z'];o['lager']=q.get('lager',o.get('lager'))
        D['orte']=[o for o in D.get('orte',[]) if o['name'] not in K.get('orte_ohne',[])]
    if K.get('orte_dazu'):D_[0]['orte']+=[dict(o) for o in K['orte_dazu']]
    return D_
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
def laser1m(nr,ziel,form,res):
    """Laserscan des USGS mit 1 m (Kacheln in ~/mm_arbeit/usgs/, Namen in der Konfig unter laserscan, die erste gilt zuerst), je Zelle des Gitters gemittelt.
    An schmalen Nadeln (Konfig nadeln: lat, lon, m, anteil) zählt der höhere Teil der Zelle, sonst schneidet das Mitteln die Spitze ab. Was der Scan nicht deckt,
    kommt aus dem Bilddienst des USGS und wird an der Naht angeglichen (der Unterschied läuft über 200 m aus)."""
    import rasterio,daten as d,laender
    from rasterio.windows import from_bounds
    from scipy import ndimage as ndi
    from pyproj import Transformer
    K=konfig(nr);T=Transformer.from_crs(4326,K['epsg'],always_xy=True);xa,yb=ziel.c,ziel.f;h,w=form;k=int(res);z=np.full(form,np.nan,'f4');her=np.zeros(form,'u1');U=os.path.expanduser('~/mm_arbeit/usgs/');nad=[(*T.transform(q['lon'],q['lat']),q['m'],q.get('anteil',.8)) for q in K.get('nadeln',[])]
    for nn,t in enumerate(K['laserscan'],1):
        with rasterio.open(U+t) as q:
            for r in range(0,h,500):
                n=min(500,h-r);y1=yb-r*res;b=q.bounds
                if y1<=b.bottom or y1-n*res>=b.top:continue
                a=q.read(1,window=from_bounds(xa,y1-n*res,xa+w*res,y1,q.transform).round_offsets().round_lengths(),boundless=True,fill_value=q.nodata).astype('f4');a[(a==q.nodata)|(a<500)]=np.nan
                a=a.reshape(n,k,w,k).transpose(0,2,1,3).reshape(n,w,k*k);ok=np.isfinite(a).sum(2)>=k*k*.6
                with np.errstate(all='ignore'):
                    import warnings;warnings.simplefilter('ignore');m=np.nanmean(a,2)
                    for x,y,R,ant in nad:
                        i0,i1=int((y1-y-R)//res),int((y1-y+R)//res)+1;j0,j1=int((x-R-xa)//res),int((x+R-xa)//res)+1;i0,i1=max(i0,0),min(i1,n)
                        if i1>i0:m[i0:i1,j0:j1]=np.nanquantile(a[i0:i1,j0:j1],ant,axis=2)
                s=z[r:r+n];f=ok&np.isnan(s);s[f]=m[f];her[r:r+n][f]=nn
    print('Laserscan deckt',round(100*float(np.isfinite(z).mean()),2),'% des Rasters',flush=True);dom=np.load(arbeit(nr)+'dom.npy');leer=np.isnan(z);print('  im eigenen Stück fehlen',int((leer&(dom==1)).sum()),'Zellen, im Streifen',int((leer&(dom==2)).sum()),flush=True)
    np.save(arbeit(nr)+'z_herkunft.npy',her)
    if (leer&(dom>0)).any():
        Ti=Transformer.from_crs(K['epsg'],4326,always_xy=True);E=[Ti.transform(x,y) for x in (xa,xa+w*res) for y in (yb-h*res,yb)];g=laender.usa((min(e[1] for e in E),min(e[0] for e in E),max(e[1] for e in E),max(e[0] for e in E)),K['epsg'],ziel,form,res).astype('f4')
        dist,ix=ndi.distance_transform_edt(leer,return_indices=True);dz=np.where(leer,0,z-g);dz[~np.isfinite(dz)]=0;dz=ndi.uniform_filter(dz,5);kor=dz[ix[0],ix[1]]*np.clip(1-dist*res/200,0,1);z[leer]=(g+kor)[leer];print('  Rest aus dem Bilddienst, größte Angleichung',round(float(np.abs(kor[leer&(dom>0)]).max()),1),'m',flush=True)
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
        z=(laser1m(nr,ziel,form,res) if K['hoehen']=='usgs1m' else getattr(laender,K['hoehen'])(B,K['epsg'],ziel,form,res));print('Höhen fehlen',int(np.isnan(z).sum()),flush=True)
        if np.isnan(z).any():      # Rand außerhalb der Schweiz oder fehlende Kachel: aus den groben Höhen
            zg=np.load(A+'grob.npy');i,j=np.nonzero(np.isnan(z));z[i,j]=ndi.map_coordinates(np.nan_to_num(zg),[((y1-(yb-(i+.5)*res))/rg-.5),((xa+(j+.5)*res-x0)/rg-.5)],order=1)
        np.save(A+'z.npy',z.astype('f4'));print('Höhen',z.shape,float(z.min()),float(z.max()),flush=True);del z
    if 'eis' in was and K.get('rgi') and not os.path.exists(A+'eis.npy'):
        e=d.gletscher(*B,K['epsg'],ziel,form,K['rgi'])
        for q in K.get('eis_dazu',[]):      # Eis, das im Gletscherarchiv fehlt (Konfig, mit Grund): Mittellinie und Breite in Metern
            import cv2
            L=np.array([[(x-xa)/res-.5,(yb-y)/res-.5] for x,y in (T.transform(lo,la) for la,lo in q['linie'])],np.int32).reshape(-1,1,2);m=np.zeros(form,'u1');cv2.polylines(m,[L],False,1,int(q['breite']/res));e=np.where(m>0,1,e).astype(e.dtype)
        np.save(A+'eis.npy',e);print('Gletscher km²',round(float(e.sum())*res*res/1e6,1),flush=True)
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

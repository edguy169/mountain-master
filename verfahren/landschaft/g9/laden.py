"""Schritt 1: Rohdaten eines Massivs laden und als Raster in ~/mm_arbeit/NN/ ablegen."""
import sys,os,json,math,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.join(H,'..','..','..','werkzeug'))
def konfig(nr):
    """Konfig der Karte, dazu ihre Wegdatei massiv_SCHLUESSEL_wege.json mit den von Hand berichtigten Lagen (wegpunkte_berichtigt, zwischenpunkte, orte_zusatz)"""
    p=os.path.join(H,'..','..','konfig','massiv_%s'%nr);K=json.load(open(p+'.json',encoding='utf8'))
    if os.path.exists(p+'_wege.json'):K.update(json.load(open(p+'_wege.json',encoding='utf8')))
    K['_schluessel']=nr;return K
def ziele(nr):
    """Kennungen der Ziele dieses Stücks. In recherche/massiv_14 liegen die Ziele von drei Stücken"""
    K=konfig(nr);KA=json.load(open(os.path.join(H,'..','..','..','daten','karten.json')));return next(s for g in KA['gebiete'] for s in g['stuecke'] if s['nr']==K['stueck'])['ziele']
def recherchedateien(nr):
    K=konfig(nr);return [os.path.join(H,'..','..','..','recherche','massiv_%02d'%K['nr'],z+'.json') for z in sorted(ziele(nr))]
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

def hma(K,A,B,ziel,form,res):
    """NASA HMA 8 m, an Copernicus angeglichen, Lücken aus Copernicus (daten.dem). q: wo die NASA misst. Ausreißer räumt hoehen_putzen.py weg"""
    import daten as d
    from rasterio.transform import from_origin
    z,zl,q=d.dem(*B,K['epsg'],res);j0=int(round((ziel.c-zl.c)/res));i0=int(round((zl.f-ziel.f)/res));o=np.full(form,np.nan,'f4');oq=np.zeros(form,'u1');h,w=z.shape
    a0,a1=max(0,-i0),min(form[0],h-i0);b0,b1=max(0,-j0),min(form[1],w-j0);o[a0:a1,b0:b1]=z[a0+i0:a1+i0,b0+j0:b1+j0];oq[a0:a1,b0:b1]=q[a0+i0:a1+i0,b0+j0:b1+j0]
    c,cl,_=d.dem(*B,K['epsg'],res,hma=False);oc=np.full(form,np.nan,'f4');oc[a0:a1,b0:b1]=c[a0+i0:a1+i0,b0+j0:b1+j0];np.save(A+'z_nasa.npy',o);np.save(A+'q_nasa.npy',oq);np.save(A+'z_cop.npy',oc);return o
def amt(K,A,B,ziel,form,res):
    """Höhen des USGS (Alaska, IfSAR 5 m) über den Bilddienst, zum Vergleich Copernicus und ArcticDEM (beide frei). Säubern in hoehen_putzen.py"""
    import daten as d,laender
    from rasterio.transform import from_origin
    for n,f in (('z_usgs',lambda:laender.usa(B,K['epsg'],ziel,form,res)),('z_arktis',lambda:laender.arktis(B,K['epsg'],ziel,form,res))):
        if not os.path.exists(A+n+'.npy'):o=f();np.save(A+n+'.npy',o.astype('f4'));print(n,'fehlt %.2f %%'%(np.isnan(o).mean()*100),flush=True);del o
    c,cl,_=d.dem(*B,K['epsg'],res,hma=False);j0=int(round((ziel.c-cl.c)/res));i0=int(round((cl.f-ziel.f)/res));o=np.full(form,np.nan,'f4');h,w=c.shape;a0,a1=max(0,-i0),min(form[0],h-i0);b0,b1=max(0,-j0),min(form[1],w-j0);o[a0:a1,b0:b1]=c[a0+i0:a1+i0,b0+j0:b1+j0];np.save(A+'z_cop.npy',o);return np.load(A+'z_usgs.npy')
def tage(K,A,xa,yb,hm,wm):
    """Satellitenbild aus genau genannten Tagen (Konfig bild_tage: Tag, Adressen der Kacheln): Median je Punkt. Der gemeinsame Weg fand für Alaska keine ladbaren Aufnahmen"""
    import rasterio
    from rasterio.vrt import WarpedVRT
    from rasterio.transform import from_origin
    from rasterio.enums import Resampling
    from rasterio.windows import Window
    rb=K.get('bild_res',K['res']);nh,nw=int(hm//rb),int(wm//rb);zt=from_origin(xa,yb,rb,rb);out=np.lib.format.open_memmap(A+'bild_teil.npy','w+','f4',(nh,nw,3));V={t:[[WarpedVRT(rasterio.open(u+b+'.tif'),crs='EPSG:%d'%K['epsg'],transform=zt,width=nw,height=nh,resampling=Resampling.bilinear,src_nodata=0,nodata=0) for b in ('B04','B03','B02')] for u in U] for t,U in K['bild_tage'].items()}
    from concurrent.futures import ThreadPoolExecutor
    for r0 in range(0,nh,512):
        n=min(512,nh-r0);f=Window(0,r0,nw,n)
        def tag(L):
            o=np.full((n,nw,3),np.nan,'f4')
            for v in L:
                a=np.stack([x.read(1,window=f) for x in v],-1).astype('f4');m=(a.min(2)>0)&np.isnan(o[...,0]);o[m]=a[m]/10000
            return o
        with ThreadPoolExecutor(5) as p:S=np.stack(list(p.map(tag,V.values())))
        out[r0:r0+n]=np.clip(np.nan_to_num(np.nanmedian(S,0)),0,1.6)
    out.flush();os.replace(A+'bild_teil.npy',A+'bild.npy');json.dump(dict(aufnahmen=sorted(K['bild_tage'])),open(A+'bild.json','w'));print('Bild',out.shape,'aus',sorted(K['bild_tage']),flush=True)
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
        gr_=K.get('grob_rand',[.05,.1,.06,.09]);B0=(b[0]-gr_[0],b[1]-gr_[1],b[2]+gr_[2],b[3]+gr_[3]);z,zl,_=d.dem(*B0,K['epsg'],30,hma=False);np.save(A+'grob.npy',z);json.dump(dict(ziel=list(zl)[:6],form=list(z.shape),B=B0),open(A+'grob.json','w'))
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
        k=6;kl=dom[::k,::k]>0;str_=(ndi.distance_transform_edt(~kl)*res*k<=2000)&~kl;dom[np.kron(str_,np.ones((k,k),bool))[:h,:w]&(dom==0)]=2;np.save(A+'dom.npy',dom);print('Stück km²',round(float((dom==1).sum())*res*res/1e6,1),'mit Streifen',round(float((dom>0).sum())*res*res/1e6,1),flush=True)
    if 'z' in was and not os.path.exists(A+'z.npy'):
        z=amt(K,A,B,ziel,form,res);print('Höhen fehlen',int(np.isnan(z).sum()),flush=True)
        if np.isnan(z).any():      # Rand außerhalb der Schweiz oder fehlende Kachel: aus den groben Höhen
            zg=np.load(A+'grob.npy');i,j=np.nonzero(np.isnan(z));z[i,j]=ndi.map_coordinates(np.nan_to_num(zg),[((y1-(yb-(i+.5)*res))/rg-.5),((xa+(j+.5)*res-x0)/rg-.5)],order=1)
        np.save(A+'z.npy',z.astype('f4'));print('Höhen',z.shape,float(z.min()),float(z.max()),flush=True);del z
    if 'eis' in was and K.get('rgi') and not os.path.exists(A+'eis.npy'):
        e=d.gletscher(*B,K['epsg'],ziel,form,K['rgi']);np.save(A+'eis.npy',e);print('Gletscher km²',round(float(e.sum())*res*res/1e6,1),flush=True)
    if 'bild' in was and not os.path.exists(A+'bild.npy'):
        try:
            if K.get('bild_tage'):raise StopIteration      # von Hand gewählte klare Tage, siehe tage()
            rb=K.get('bild_res',res);zb=from_origin(xa,yb,rb,rb);fb=(int(h*res//rb),int(w*res//rb));info={};nt=K.get('bild_teile',1);bi=np.zeros(fb+(3,),'f4');auf_=[]
            for t_ in range(nt):      # in Streifen, sonst liegen alle Aufnahmen des ganzen Kastens zugleich im Speicher
                r0,r1=fb[0]*t_//nt,fb[0]*(t_+1)//nt;E_=[Ti.transform(x,y) for x in (xa,xb) for y in (yb-r1*rb,yb-r0*rb)];inf_={};bi[r0:r1]=d.bild(min(e[1] for e in E_),min(e[0] for e in E_),max(e[1] for e in E_),max(e[0] for e in E_),K['epsg'],from_origin(xa,yb-r0*rb,rb,rb),(r1-r0,fb[1]),monate=K.get('bild_monate'),anzahl=K.get('bild_anzahl',6),info=inf_);auf_+=inf_['aufnahmen']
            info['aufnahmen']=auf_;np.save(A+'bild.npy',bi);json.dump(info,open(A+'bild.json','w'),default=str);print('Bild',getattr(bi,'shape',None),getattr(bi,'dtype',None),flush=True)
        except StopIteration:tage(K,A,xa,yb,h*res,w*res)
        except Exception as e_:print('Bild geht nicht',repr(e_)[:300],flush=True)
    if 'osm' in was and not os.path.exists(A+'osm.json'):
        try:
            o=d.osm_alles(*B,name='osm_%s.json'%nr);json.dump(o,open(A+'osm.json','w'),default=str);print('OSM',{k_:len(v) for k_,v in o.items()},flush=True)
        except Exception as e_:print('OSM geht nicht',repr(e_)[:300],flush=True)
if __name__=='__main__':
    if konfig(sys.argv[1]).get('stueck') and konfig(sys.argv[1]).get('kachel_km'):laden_stueck(sys.argv[1],tuple(sys.argv[2:]) or ('z','eis','bild','osm'))
    else:laden(sys.argv[1],'neu' in sys.argv)

"""Schritt 1: Rohdaten eines Massivs laden und als Raster in ~/mm_arbeit/NN/ ablegen."""
import sys,os,json,math,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.join(H,'..','..','..','werkzeug'))
def konfig(nr):return json.load(open(os.path.join(H,'..','..','konfig','massiv_%02d.json'%int(nr))))
def arbeit(nr):
    p=os.path.expanduser('~/mm_arbeit/%02d/'%int(nr));os.makedirs(p,exist_ok=True);return p
def aufnahmen(ids,B,epsg,ziel,form,name=''):
    """Mittel genau genannter Sentinel-2-Aufnahmen (Median je Punkt). In den Tropen gibt es fast nie ein wolkenfreies ganzes Bild, deshalb werden die am Berg klaren von Hand gewählt"""
    import daten as d,rasterio
    from rasterio.warp import transform_bounds,Resampling
    from rasterio.windows import from_bounds
    O=[];V=[]
    for i in ids:
        teil=i.split('_');k=teil[1];u='/vsicurl/https://sentinel-cogs.s3.us-west-2.amazonaws.com/sentinel-s2-l2a-cogs/%d/%s/%s/%s/%d/%s/'%(int(k[:2]),k[2],k[3:],teil[2][:4],int(teil[2][4:6]),i);b=[]
        for c in ('B04','B03','B02'):
            with rasterio.open(u+c+'.tif') as s:
                w=from_bounds(*transform_bounds('EPSG:4326',s.crs,B[1]-.003,B[0]-.003,B[3]+.003,B[2]+.003),s.transform).round_offsets().round_lengths();b.append(d.auf(s.read(1,window=w).astype('f4'),s.crs,s.window_transform(w),ziel,epsg,form,0,Resampling.bilinear))
        O.append(np.stack(b,-1)/10000);print('Aufnahme',i,'fehlt %.2f %%'%(np.isnan(O[-1]).mean()*100),'hell',round(float(np.nanmedian(O[-1])),3),flush=True)
    return np.clip(np.nan_to_num(np.nanmedian(np.stack(O),0)),0,1.5).astype('f4')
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
        if K.get('formen'):      # Vulkan: verwaschene Felswände nachformen (vulkan.py)
            import vulkan;from pyproj import Transformer
            T=Transformer.from_crs(4326,K['epsg'],always_xy=True);r=K['res'];lok=lambda la,lo:(lambda X,Y:(X-ziel.c-r/2,ziel.f-Y-r/2))(*T.transform(lo,la));np.save(A+'z_roh.npy',z.astype('f4'));z,_=vulkan.formen(z.astype('f4'),r,K,lok)
        np.save(A+'z.npy',z.astype('f4'));print('Hoehen',z.shape,float(np.nanmin(z)),float(np.nanmax(z)),flush=True)
    if neu or not os.path.exists(A+'bild.npy'):
        try:
            info={}
            if K.get('bild_aufnahmen'):
                from rasterio.transform import from_origin
                rb=K.get('bild_res',K['res']);k=int(round(rb/K['res']));b=aufnahmen(K['bild_aufnahmen'],B,K['epsg'],from_origin(ziel.c,ziel.f,rb,rb),(-(-form[0]//k),-(-form[1]//k)));info=dict(aufnahmen=K['bild_aufnahmen'],datum=', '.join(sorted(i.split('_')[2] for i in K['bild_aufnahmen'])))
            else:b=d.bild(*B,K['epsg'],ziel,form,monate=K.get('bild_monate'),info=info)
            np.save(A+'bild.npy',b);json.dump(info,open(A+'bild.json','w'),default=str);print('Bild',getattr(b,'shape',None),flush=True)
        except Exception as e:print('Bild geht nicht',repr(e)[:200],flush=True)
    if K.get('rgi') and (neu or not os.path.exists(A+'eis.npy')):      # Gletscher, bisher nur bei großen Stücken geladen
        e=d.gletscher(*B,K['epsg'],ziel,form,K['rgi']);np.save(A+'eis_archiv.npy',e);print('Gletscher km² laut Archiv',round(float(e.sum())*K['res']**2/1e6,2),flush=True)
        if K.get('vulkan',{}).get('eis_heute'):
            import vulkan;e=vulkan.eis_heute(e,np.load(A+'bild.npy'),np.load(A+'z.npy'),K['res']);print('Gletscher km² heute',round(float(e.sum())*K['res']**2/1e6,2),flush=True)
        np.save(A+'eis.npy',e)
    if neu or not os.path.exists(A+'osm.json'):
        try:
            o=d.osm_alles(*B);json.dump(o,open(A+'osm.json','w'),default=str);print('OSM',{k:len(v) for k,v in o.items()} if isinstance(o,dict) else type(o),flush=True)
        except Exception as e:print('OSM geht nicht',repr(e)[:200],flush=True)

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
        z=laender.schweiz(B,K['epsg'],ziel,form,res);print('Höhen fehlen',int(np.isnan(z).sum()),flush=True)
        if np.isnan(z).any():      # Rand außerhalb der Schweiz oder fehlende Kachel: aus den groben Höhen
            zg=np.load(A+'grob.npy');i,j=np.nonzero(np.isnan(z));z[i,j]=ndi.map_coordinates(np.nan_to_num(zg),[((y1-(yb-(i+.5)*res))/rg-.5),((xa+(j+.5)*res-x0)/rg-.5)],order=1)
        np.save(A+'z.npy',z.astype('f4'));print('Höhen',z.shape,float(z.min()),float(z.max()),flush=True);del z
    if 'eis' in was and K.get('rgi') and not os.path.exists(A+'eis.npy'):
        e=d.gletscher(*B,K['epsg'],ziel,form,K['rgi']);np.save(A+'eis.npy',e);print('Gletscher km²',round(float(e.sum())*res*res/1e6,1),flush=True)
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

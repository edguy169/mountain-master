"""Satellitenbild aus von Hand gewählten Aufnahmen, wo die selbst gewählten nicht taugen (Tropen immer wolkig, Alaska ohne ladbare Mittel)."""
import os,json,numpy as np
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
def klar(K,A,xa,yb,h,w,res):
    """Wolkenfreies Bild für Berge, die auf keiner Aufnahme ganz frei sind (Konfig bild_klar: Zahl der Aufnahmen, zum Beispiel 40, oder Liste ihrer Namen). Erst wird grob nachgesehen, wie frei der
    Berg selbst auf jeder Aufnahme ist, dann zählt je Bildpunkt nur, was dort weder Wolke noch Wolkenschatten ist. Wo es immer hell ist (Gletscher, Firn), gilt eine der dunkelsten Aufnahmen,
    damit weder Wolken noch Neuschnee den Gletscher größer machen. Vom Sangay (114.1), dort bewährt"""
    import daten as d,rasterio,laden,requests,cv2,time
    from rasterio.warp import transform_bounds,Resampling
    from rasterio.windows import from_bounds,Window
    from rasterio.transform import from_origin
    from concurrent.futures import ThreadPoolExecutor
    rb=K.get('bild_res',res);fb=(int(h*res//rb),int(w*res//rb));B=laden.ecken(K,xa,yb-h*res,xa+w*res,yb);ziel=from_origin(xa,yb,rb,rb);wahl=K['bild_klar']
    def adresse(i):t=i.split('_');k=t[1];return '/vsicurl/https://sentinel-cogs.s3.us-west-2.amazonaws.com/sentinel-s2-l2a-cogs/%d/%s/%s/%s/%d/%s/'%(int(k[:-3]),k[-3],k[-2:],t[2][:4],int(t[2][4:6]),i)
    def lies(i,c,grob=0):
        for v in range(4):
            try:
                with rasterio.open(adresse(i)+c+'.tif') as s:
                    f=from_bounds(*transform_bounds('EPSG:4326',s.crs,B[1]-.003,B[0]-.003,B[3]+.003,B[2]+.003),s.transform).round_offsets().round_lengths().intersection(Window(0,0,s.width,s.height))
                    if grob:return s.read(1,window=f,out_shape=(max(1,int(f.height*10/grob)),max(1,int(f.width*10/grob)))).astype('f4')/10000
                    return d.auf(s.read(1,window=f).astype('f4'),s.crs,s.window_transform(f),ziel,K['epsg'],fb,0,Resampling.bilinear)/10000
            except rasterio.errors.WindowError:return None
            except Exception as e:
                if v==3:print('Aufnahme geht nicht',i,repr(e)[:80],flush=True)
                time.sleep(2)
    if isinstance(wahl,(int,float)):
        n=int(wahl);J=dict(collections=['sentinel-2-l2a'],bbox=[B[1],B[0],B[3],B[2]],datetime='2018-01-01T00:00:00Z/2026-10-31T23:59:59Z',limit=100,query={'eo:cloud_cover':{'lt':85}},sortby=[dict(field='properties.eo:cloud_cover',direction='asc')]);F=[];u='https://earth-search.aws.element84.com/v1/search'
        for _ in range(4):
            g=requests.post(u,json=J,timeout=120).json();F+=g.get('features',[]);l=next((q for q in g.get('links',[]) if q.get('rel')=='next' and q.get('body')),None)
            if not l:break
            u,J=l['href'],l['body']
        ids=sorted({f['id'] for f in F if not K.get('bild_monate') or int(f['properties']['datetime'][5:7]) in K['bild_monate']})
        def frei(i):
            b=lies(i,'B02',100)
            return -1. if b is None else float(((b>0)&(b<.1)).mean())
        with ThreadPoolExecutor(8) as p:q=list(p.map(frei,ids))
        kach={}
        for f,i in sorted(zip(q,ids),reverse=True):kach.setdefault(i.split('_')[1],[]).append((f,i))      # je Kachel die freiesten, sonst bleibt ein Teil der Karte leer (Popocatépetl)
        je=max(15,n//max(1,len(kach)));ids=[i for l in kach.values() for f,i in l[:je] if f>.02];print('Aufnahmen geprüft',len(q),'genommen',len(ids),'am Berg frei bis %.0f %%'%(max(q)*100),flush=True)
    else:ids=list(wahl)
    O=np.lib.format.open_memmap(A+'klar_teil.npy','w+','f4',(len(ids),)+fb+(3,));O[:]=np.nan
    def lege(t):
        b=[lies(t[1],c) for c in ('B04','B03','B02')]
        if all(q is not None for q in b):O[t[0]]=np.stack(b,-1)
    with ThreadPoolExecutor(4) as p:list(p.map(lege,enumerate(ids)))
    out=np.zeros(fb+(3,),'f4');N=np.zeros(fb,'i2');ke=np.ones((9,9),'u1');R,P=300,8;np.seterr(all='ignore');import warnings;warnings.simplefilter('ignore')
    for r in range(0,fb[0],R):
        a,b=max(0,r-P),min(fb[0],r+R+P);o=np.array(O[:,a:b]);mx=o.max(3);hell=o.sum(3);k=(o[...,2]<.085)&(mx<.22)&(mx>.012);k=np.stack([cv2.erode(q.astype('u1'),ke)>0 for q in k])      # Abstand zum Wolkenrand
        md=np.nanmedian(np.where(k,hell,np.nan),0);k&=~((k.sum(0)>=4)&(hell<.6*md));n=k.sum(0);m=np.nan_to_num(np.nanmedian(np.where(k[...,None],o,np.nan),0));leer=n==0
        if leer.any():
            yy,xx=np.where(leer);s=np.where(np.isnan(o[:,yy,xx,2]),9,o[:,yy,xx,2]);j=np.argsort(s,0)[min(len(ids)-1,max(1,len(ids)//5))];j=np.where(s[j,np.arange(len(yy))]>8,s.argmin(0),j);m[yy,xx]=np.nan_to_num(o[j,yy,xx])
        out[r:r+R]=m[r-a:r-a+R];N[r:r+R]=n[r-a:r-a+R]
    del O;os.remove(A+'klar_teil.npy');print('ohne klaren Blick oder immer hell %.1f %%, unter vier Aufnahmen %.1f %%'%((N==0).mean()*100,(N<4).mean()*100),flush=True)
    return np.clip(out,0,1.5).astype('f4'),dict(aufnahmen=ids,datum='%s bis %s'%(min(i.split('_')[2] for i in ids)[:4],max(i.split('_')[2] for i in ids)[:4]),hinweis='je Bildpunkt nur wolkenfreie Aufnahmen gemittelt')

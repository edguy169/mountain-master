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

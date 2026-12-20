P_=__import__('os').path.join(__import__('os').path.dirname(__import__('os').path.abspath(__file__)),'..','..','daten','')
# hoechster Punkt im Umkreis von 1,0 km laut weltweitem Hoehenraster (Copernicus 30 m), gelesen wird nur das noetige Fenster
import os,math,json,sys
os.environ.update(GDAL_DISABLE_READDIR_ON_OPEN='EMPTY_DIR',GDAL_HTTP_MULTIPLEX='YES',GDAL_HTTP_MAX_RETRY='3',CPL_VSIL_CURL_ALLOWED_EXTENSIONS='.tif',AWS_NO_SIGN_REQUEST='YES')
import rasterio,numpy as np
from rasterio.windows import from_bounds
from concurrent.futures import ThreadPoolExecutor
def kachel(a,o):
    n='Copernicus_DSM_COG_10_%s%02d_00_%s%03d_00_DEM'%('N' if a>=0 else 'S',abs(a),'E' if o>=0 else 'W',abs(o))
    return f'/vsicurl/https://copernicus-dem-30m.s3.amazonaws.com/{n}/{n}.tif'
def hoch(la,lo,r=1.0):
    dl=r/111.2;do=dl/max(.1,math.cos(math.radians(la)));b=None
    for a in {math.floor(la-dl),math.floor(la+dl)}:
        for o in {math.floor(lo-do),math.floor(lo+do)}:
            try:
                with rasterio.open(kachel(a,o)) as d:
                    w=from_bounds(max(lo-do,d.bounds.left),max(la-dl,d.bounds.bottom),min(lo+do,d.bounds.right),min(la+dl,d.bounds.top),d.transform).round_offsets().round_lengths()
                    if w.width<1 or w.height<1:continue
                    z=d.read(1,window=w);i=np.unravel_index(z.argmax(),z.shape);x,y=d.xy(i[0]+w.row_off,i[1]+w.col_off)
                    if b is None or z.max()>b[0]:b=(float(z.max()),round(y,5),round(x,5))
            except Exception as e:pass
    return b
if __name__=='__main__':
    d=json.load(open(P_+'massivliste.json'))
    L=[(z['id'],z['lat'],z['lon']) for x in d for z in x['ziele'] if z['lat']!='' and x['art']!='Durchquerung']
    with ThreadPoolExecutor(12) as e:R=dict(zip([l[0] for l in L],e.map(lambda l:hoch(l[1],l[2]),L)))
    json.dump(R,open('hoehe.json','w'));print('fertig',len(R),sum(v is None for v in R.values()))

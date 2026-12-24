"""Berge mit eigener Schartenhöhe im groben Ausschnitt, zum Setzen von grenze_dazu und grenze_aussen: python3 gipfelliste.py NN la0 lo0 la1 lo1 [ab_m]"""
import sys,json,numpy as np,grenze
from laden import konfig,arbeit
from scipy import ndimage as ndi
from pyproj import Transformer
nr=int(sys.argv[1]);b=[float(v) for v in sys.argv[2:6]];ab=float(sys.argv[6]) if len(sys.argv)>6 else 200;K=konfig(nr);A=arbeit(nr);G=json.load(open(A+'grob.json'));z=np.nan_to_num(np.load(A+'grob.npy'));TI=Transformer.from_crs(K['epsg'],4326,always_xy=True);zs=ndi.gaussian_filter(z,2)
for (r,c),h,p in sorted(grenze.selbstaendig(ndi.maximum_filter(zs,3)[1::3,1::3],ab),key=lambda q:-q[1]):
    lo,la=TI.transform(G['ziel'][2]+(c*3+1.5)*G['ziel'][0],G['ziel'][5]-(r*3+1.5)*G['ziel'][0])
    if b[0]<la<b[2] and b[1]<lo<b[3]:print(round(h),round(p),'%.4f %.4f'%(la,lo))

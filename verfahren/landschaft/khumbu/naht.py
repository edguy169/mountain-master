"""Passen zwei fertige Karten an ihrer Grenze zusammen? python3 naht.py ORDNER_A ORDNER_B   Verglichen werden die gespeicherten Höhen auf beiden Seiten der Grenze, je Punkt im Gebiet dessen, dem er gehört"""
import json,numpy as np,sys,os,nachbar
from scipy import ndimage as ndi
M=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','..','massive')
def lauf(oa,ob):
    K=json.load(open(os.path.join(M,oa,'massiv.json')));KB=json.load(open(os.path.join(M,ob,'massiv.json')));r=K['raster']['res'];aff=[r,0,K['ursprung'][0]-r/2,0,-r,K['ursprung'][1]+r/2];form=(K['raster']['ny'],K['raster']['nx']);a=nachbar.lesen(K['stueck']['nr'],aff,form,K['epsg'],('gebiet','z'));b=nachbar.lesen(KB['stueck']['nr'],aff,form,K['epsg'],('gebiet','z'));e=np.ones((3,3),bool)
    for n,x,y in (('Punkte von '+oa,a,b),('Punkte von '+ob,b,a)):
        m=x['gebiet']&ndi.binary_dilation(y['gebiet'],e)&np.isfinite(x['z'])&np.isfinite(y['z']);d=np.abs(x['z'][m]-y['z'][m]);p=np.argwhere(m)[np.argsort(-d)[:4]];print(n,int(m.sum()),'Mittel %.2f'%d.mean(),'über 1 m',int((d>1).sum()),'über 3 m',int((d>3).sum()),'höchstens %.1f'%d.max(),p.tolist())
lauf(*sys.argv[1:3])

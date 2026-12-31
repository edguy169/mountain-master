"""Höhen aus einer schon fertigen Karte derselben Gegend (auf 0,1 m gerundet, in flachem Gelände gröber). Für Proben, wenn die Rohdaten nicht noch einmal zu haben sind."""
NAME='Höhen der fertigen Karte';LIZENZ='wie dort angegeben'
import numpy as np
def hoehen(B,epsg,ziel,form,res,da=None,K={}):
    import nachbar,packung as PK
    o=nachbar.ordner(K['stueck'])
    if o is None:raise SystemExit('Keine fertige Karte zu Stück %s'%K['stueck'])
    O,k=o;r=k['raster']['res'];assert k['epsg']==epsg and r==res;dj=int(round((k['ursprung'][0]-res/2-ziel.c)/res));di=int(round((ziel.f-(k['ursprung'][1]+res/2))/res));z=np.full(form,np.nan,'f4');py=k['pyramide'];st=py['stufen'][-1]['stufe'];KL=PK.Kacheln(O,k);NY,NX=k['raster']['ny'],k['raster']['nx']
    for X,Y in py['vorhanden'][str(st)] if 'vorhanden' in py else [(x,y) for y in range((NY+511)//512) for x in range((NX+511)//512)]:
        i0,j0=Y*512+di,X*512+dj;h,w=min(512,NY-Y*512),min(512,NX-X*512);a,b=max(0,i0),max(0,j0);c,e=min(form[0],i0+h),min(form[1],j0+w)
        if c>a and e>b:z[a:c,b:e]=KL(st,X,Y)[0][a-i0:c-i0,b-j0:e-j0]
    return z

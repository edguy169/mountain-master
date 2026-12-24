"""Fertige Nachbarstuecke (P312): Gebiet, Hoehen und Feldnummern eines schon gebauten Stuecks auf dem Gitter des neuen.
Beide Gitter liegen im selben UTM-Netz auf Vielfachen der Aufloesung, die Punkte fallen also genau aufeinander."""
import sys,os,json,numpy as np
H=os.path.dirname(os.path.abspath(__file__));M=os.path.join(H,'..','..','..','massive')
def ordner(stueck):
    """Ordner eines fertigen Stuecks oder None"""
    for e in json.load(open(os.path.join(M,'index.json'),encoding='utf8')):
        p=os.path.join(M,e['ordner'],'massiv.json')
        if os.path.exists(p):
            k=json.load(open(p,encoding='utf8'))
            if str((k.get('stueck') or {}).get('nr'))==str(stueck):return os.path.join(M,e['ordner'])+'/',k
    return None
def lesen(stueck,aff,form,epsg,was=('gebiet',)):
    """aff: ziel aus gitter.json (Kante der ersten Zelle), form: (ny,nx). Rueckgabe dict mit gebiet (bool), z (f4, nan wo nichts ist), feld (u4)"""
    import cv2,packung as PK
    o=ordner(stueck)
    if o is None:return None
    O,K=o;res=K['raster']['res']
    if K['epsg']!=epsg or abs(res-aff[0])>1e-9:raise SystemExit('Nachbar %s hat ein anderes Netz'%stueck)
    dj=(K['ursprung'][0]-res/2-aff[2])/res;di=(aff[5]-(K['ursprung'][1]+res/2))/res;assert abs(dj-round(dj))<1e-6 and abs(di-round(di))<1e-6,'Gitter versetzt';dj,di=int(round(dj)),int(round(di));ny,nx=form;r=dict(kopf=K,ordner=O,versatz=(di,dj))
    def ein(a,ziel):      # a liegt im Nachbargitter
        i0,j0=max(0,di),max(0,dj);i1,j1=min(ny,di+a.shape[0]),min(nx,dj+a.shape[1])
        if i1>i0 and j1>j0:ziel[i0:i1,j0:j1]=a[i0-di:i1-di,j0-dj:j1-dj]
        return ziel
    g=cv2.imread(O+K['stueck']['gebiet'],0)>127;r['gebiet']=ein(g,np.zeros(form,bool))
    if 'z' in was or 'feld' in was:
        py=K['pyramide'];st=py['stufen'][-1]['stufe'];KL=PK.Kacheln(O,K);Z=np.full(form,np.nan,'f4');F=np.full(form,0xFFFFFFFF,np.uint32);NY,NX=K['raster']['ny'],K['raster']['nx']
        for X,Y in py['vorhanden'][str(st)]:
            i0,j0=Y*512+di,X*512+dj;h=min(512,NY-Y*512);w=min(512,NX-X*512);a,b=max(0,i0),max(0,j0);c,d=min(ny,i0+h),min(nx,j0+w)
            if c<=a or d<=b:continue
            z,f=KL(st,X,Y);Z[a:c,b:d]=z[a-i0:c-i0,b-j0:d-j0];F[a:c,b:d]=f[a-i0:c-i0,b-j0:d-j0]
        r['z']=Z;r['feld']=F
    return r

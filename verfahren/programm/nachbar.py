"""Fertige Nachbarstücke (P312): ihr Gebiet steht fest, das neue Stück schließt genau daran an, mit denselben Höhen am Rand.
Gesucht wird in massive/ und im Kartenprojekt daneben. Beide Gitter liegen im selben Netz auf Vielfachen der Auflösung, die Punkte fallen also genau aufeinander.
  python3 nachbar.py eintragen ORDNER_FERTIG STUECK_NEU    trägt in einem fertigen Stück die Felder des neuen Nachbarn ein (nur rand.bin und rand.json)"""
import sys,os,json,numpy as np
from laden import MASSIVE,FERTIG,probe,stueck_daten
def ordner(stueck):
    """(Ordner, Kopf) eines fertigen Stücks oder None"""
    for M in (MASSIVE,FERTIG):
        if not os.path.exists(os.path.join(M,'index.json')):continue
        for e in json.load(open(os.path.join(M,'index.json'),encoding='utf8')):
            p=os.path.join(M,e['ordner'],'massiv.json')
            if os.path.exists(p) and not e['ordner'].startswith('probe_'):
                k=json.load(open(p,encoding='utf8'));s=k.get('stueck') or {}
                if str(s.get('nr') if isinstance(s,dict) else s)==str(stueck):return os.path.join(M,e['ordner'])+'/',k
    return None
def lesen(stueck,aff,form,epsg,was=('gebiet',)):
    """aff: ziel aus gitter.json (Kante der ersten Zelle), form: (ny,nx). Rückgabe dict mit gebiet (bool), z (f4, nan wo nichts ist), feld (u4). None, wenn es das Stück nicht gibt oder sein Netz nicht passt"""
    import cv2,packung as PK
    o=ordner(stueck)
    if o is None or probe():return None
    O,K=o;res=K['raster']['res'];dj=(K['ursprung'][0]-res/2-aff[2])/res;di=(aff[5]-(K['ursprung'][1]+res/2))/res
    if K['epsg']!=epsg or abs(res-aff[0])>1e-9 or abs(dj-round(dj))>1e-6 or abs(di-round(di))>1e-6:print('Nachbar',stueck,'hat ein anderes Netz oder eine andere Auflösung, die Grenze läuft wie ohne ihn',flush=True);return None
    dj,di=int(round(dj)),int(round(di));ny,nx=form;r=dict(kopf=K,ordner=O,versatz=(di,dj));NY,NX=K['raster']['ny'],K['raster']['nx']
    i0,j0,i1,j1=max(0,di),max(0,dj),min(ny,di+NY),min(nx,dj+NX);r['gebiet']=np.zeros(form,bool)
    if i1<=i0 or j1<=j0:return None
    gb=(K.get('stueck') or {}).get('gebiet') if isinstance(K.get('stueck'),dict) else None
    r['gebiet'][i0:i1,j0:j1]=(cv2.imread(O+gb,0)>127)[i0-di:i1-di,j0-dj:j1-dj] if gb else True      # ältere Karten sind ein volles Rechteck
    if 'z' in was or 'feld' in was:
        py=K['pyramide'];st=py['stufen'][-1]['stufe'];KL=PK.Kacheln(O,K);Z=np.full(form,np.nan,'f4');F=np.full(form,0xFFFFFFFF,np.uint32);vh=py['vorhanden'][str(st)] if 'vorhanden' in py else [(x,y) for y in range((NY+511)//512) for x in range((NX+511)//512)]
        for X,Y in vh:
            i0,j0=Y*512+di,X*512+dj;h=min(512,NY-Y*512);w=min(512,NX-X*512);a,b=max(0,i0),max(0,j0);c,e=min(ny,i0+h),min(nx,j0+w)
            if c<=a or e<=b:continue
            z,f=KL(st,X,Y);Z[a:c,b:e]=z[a-i0:c-i0,b-j0:e-j0];F[a:c,b:e]=f[a-i0:c-i0,b-j0:e-j0]
        r['z']=Z;r['feld']=F
    return r
def nummern(K):
    if not K.get('stueck') or probe():return []
    return [n['stueck'] for n in stueck_daten(K['stueck']).get('nachbarn',[])]
def anschliessen(K,A,G,dom):
    """Das eigene Stück schließt genau an fertige Nachbarn an: keine Zelle doppelt, Spalten bis 300 m dazwischen kommen zum eigenen Stück. fest.npy: Gebiet aller fertigen Nachbarn"""
    import cv2
    from scipy import ndimage as ndi
    res=K['res'];fest=np.zeros(dom.shape,bool);e=np.ones((3,3),'u1')
    for sn in nummern(K):
        N=lesen(sn,G['ziel'],dom.shape,K['epsg'])
        if N is None:continue
        g=N['gebiet'];dom[g]=0;k=int(150/res);spalt=(cv2.morphologyEx(((dom>0)|g).astype('u1'),cv2.MORPH_CLOSE,cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(2*k+1,2*k+1)))>0)&(dom==0)&~g&~fest;lab,n=ndi.label(spalt);a=np.zeros(n+1,bool);b=np.zeros(n+1,bool)
        a[np.unique(lab[(cv2.dilate((dom>0).astype('u1'),e)>0)&spalt])]=True;b[np.unique(lab[(cv2.dilate(g.astype('u1'),e)>0)&spalt])]=True;gut=a&b;gut[0]=False;dom[gut[lab]]=1;fest|=g;print('Nachbar',sn,'ist fertig, Spalt an der Grenze geschlossen, Punkte',int(gut[lab].sum()),flush=True)
    if fest.any():lab,_=ndi.label(dom);dom[lab!=np.bincount(lab[lab>0]).argmax()]=0;np.save(A+'fest.npy',fest)
    return dom
def hoehen_angleichen(K,G,z,weit=150.):
    """am Rand gelten die gespeicherten Höhen des Nachbarn, der Unterschied läuft über 150 m aus"""
    from scipy import ndimage as ndi
    for sn in nummern(K):
        N=lesen(sn,G['ziel'],z.shape,K['epsg'],('gebiet','z'))
        if N is None:continue
        g=N['gebiet'];ii,jj=np.nonzero(g[::4,::4]);k=int(weit/K['res'])+8;s=(slice(max(ii.min()*4-k,0),ii.max()*4+k),slice(max(jj.min()*4-k,0),jj.max()*4+k));gs=g[s];zn=N['z'][s];t=z[s];da=np.isfinite(zn);d=np.where(da,zn-t,0).astype('f4')
        dist,ix=ndi.distance_transform_edt(~(gs&da),return_indices=True);u=np.where(da,d,d[ix[0],ix[1]]);r=(dist>0)&(dist<3);print('Höhen am Nachbarn',sn,'Unterschied vorher in der Mitte %.2f m, 95 %% unter %.2f m'%(tuple(np.percentile(np.abs(u[r]),[50,95])) if r.any() else (0,0)),flush=True);t+=(u*np.clip(1-dist*K['res']/weit,0,1)).astype('f4')
    return z
def eintragen(ordner,neu):
    O=ordner.rstrip('/')+'/';K=json.load(open(O+'massiv.json',encoding='utf8'));res=K['raster']['res'];form=(K['raster']['ny'],K['raster']['nx']);aff=[res,0,K['ursprung'][0]-res/2,0,-res,K['ursprung'][1]+res/2]
    ich=lesen(K['stueck']['nr'],aff,form,K['epsg'],('gebiet','feld'));an=lesen(neu,aff,form,K['epsg'],('gebiet','feld'));z={}
    g=ich['gebiet'];n=an['gebiet'];print('Ueberschneidung Punkte',int((g&n).sum()))
    for a,b in (((slice(None),slice(None,-1)),(slice(None),slice(1,None))),((slice(None),slice(1,None)),(slice(None),slice(None,-1))),((slice(None,-1),slice(None)),(slice(1,None),slice(None))),((slice(1,None),slice(None)),(slice(None,-1),slice(None)))):
        m=g[a]&n[b]
        for f,q in zip(ich['feld'][a][m].tolist(),an['feld'][b][m].tolist()):z.setdefault(f,{});z[f][q]=z[f].get(q,0)+1
    R=np.frombuffer(open(O+'rand.bin','rb').read(),[('feld','<u4'),('stueck','<u2'),('frei','<u2'),('nachbarfeld','<u4')]).copy();J=json.load(open(O+'rand.json',encoding='utf8'));k=[x['stueck'] for x in J['nachbarn']].index(neu)+1
    alt=int((R['stueck']==k).sum());R['stueck'][R['stueck']==k]=0;R['nachbarfeld'][R['stueck']==0]=0xFFFFFFFF;wo={int(f):i for i,f in enumerate(R['feld'])};fehlt=[f for f in z if f not in wo]
    for f,q in z.items():
        if f in wo:R['stueck'][wo[f]]=k;R['nachbarfeld'][wo[f]]=max(q,key=q.get)
    J['nachbarn'][k-1].update(gebaut=True,felder=int((R['stueck']==k).sum()))
    for i,x in enumerate(J['nachbarn']):x['felder']=int((R['stueck']==i+1).sum())
    J['felder_ohne_nachbarstueck']=int((R['stueck']==0).sum());open(O+'rand.bin','wb').write(R.tobytes());json.dump(J,open(O+'rand.json','w',encoding='utf8'),ensure_ascii=False)
    print('Felder am neuen Nachbarn vorher',alt,'jetzt',J['nachbarn'][k-1]['felder'],'nicht als Randfeld gefuehrt',len(fehlt))
if __name__=="__main__" and sys.argv[1]=="eintragen":eintragen(sys.argv[2],sys.argv[3])

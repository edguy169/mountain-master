"""Alles, was die geladenen Höhen verändert, an einer Stelle und in fester Reihenfolge. Jeder Schritt läuft nur, wenn sein Schalter in der Konfig steht:
  Quelle nasa_hma oder alaska   Ausreißer weg, Lücken zu, Gipfel auf ihre Höhe (hoehen_putzen.py)
  wandform                      steile Wände aus 30-m-Höhen nachformen (wandform.py), schonen: Linien, die so flach bleiben wie gemessen
  formen                        einzelne Felswände und Kraterränder schärfen (vulkan.py)
  tuerme mit profil             freistehende Granitnadeln nach Beschreibung (tuerme.py)
  grat_nachformen, tuerme ohne profil, spitzen_kappe, gipfel_heben   (hoehen_putzen.py)
Zuletzt gelten am Rand die Höhen fertiger Nachbarstücke."""
import os,json,numpy as np
def wandmaske(K,nur,form,a,res,T):
    """Raster 1, wo Wände nachgeformt werden dürfen. In gewöhnlichem Hochgebirge macht das Nachformen die groben Höhen schlechter (gemessen am Eiger, an den Grandes Jorasses, der Meije und dem Ortler), an belegten Kletterwänden besser"""
    import cv2,recherche
    m=np.zeros(form,'u1');px=lambda la,lo:(lambda X,Y:((X-a[2])/res-.5,(a[5]-Y)/res-.5))(*T.transform(lo,la))
    if nur=='routen':
        for D in recherche.recherche(K):
            for r in D['routen']:
                if r.get('folgt') or r.get('gleich_wie') or r.get('linie_art') not in ('wand','pfeiler','rinne',None):continue
                H=[(q['von_z'],q['bis_z']) for q in r['abschnitte'] if int(q.get('fels') or 0)>=5 and not q.get('abseilen')];P=[p for p in r['wegpunkte'] if any(min(h)-60<=p['z']<=max(h)+60 for h in H)]
                if len(P)>1:cv2.polylines(m,[np.round([px(p['lat'],p['lon']) for p in P]).clip(-30000,30000).astype(np.int32).reshape(-1,1,2)],False,1,max(1,int(300/res)))
    else:
        for la,lo,r in nur:x,y=px(la,lo);cv2.circle(m,(int(round(x)),int(round(y))),int(r/res),1,-1)
    return m
def anwenden(nr,K,A,G,z,dom):
    import quellen,nachbar,hoehen_putzen as HP
    res=float(K['res']);L=quellen.liste(K);np.save(A+'z_roh.npy',z.astype('f4'));z=z.astype('f4')
    if L[0]=='nasa_hma' and os.path.exists(A+'q_nasa.npy') and os.path.exists(quellen.modul('nasa_hma').d.KEY):z=HP.putzen_nasa(K,A,G,z)
    if L[0]=='alaska':z=HP.putzen_alaska(K,A,G,z)
    if K.get('hoehen')=='copernicus_wand' or K.get('wandform') is not None:
        import wandform,cv2
        from pyproj import Transformer
        from scipy import ndimage as ndi
        T=Transformer.from_crs(4326,K['epsg'],always_xy=True);a=G['ziel'];sch=np.zeros(z.shape,'u1')
        for w in (K.get('wandform') or {}).get('schonen',[]):q=np.array([[(X-a[2])/res-.5,(a[5]-Y)/res-.5] for X,Y in (T.transform(lo,la) for la,lo in w['linie'])]);cv2.polylines(sch,[np.round(q).astype(np.int32)],False,1,int(2*w.get('breit',45)/res))
        nur=(K.get('wandform') or {}).get('nur')      # nur an belegten Wänden: "routen" (rund um Abschnitte ab Fels 5 in Wänden) oder eine Liste [Breite, Länge, Umkreis in m]
        if nur is not None:sch=np.maximum(sch,1-wandmaske(K,nur,z.shape,a,res,T))
        z2,_=wandform.nachformen(z,res,K.get('wandform'),ndi.gaussian_filter(sch.astype('f4'),12/res));an=lambda z:round(float((np.hypot(*np.gradient(z,res))>2.14).mean()),4);print('Wände nachgeformt: Anteil über 65 Grad vorher',an(z),'nachher',an(z2),flush=True);z=z2.astype('f4')
    if K.get('formen'):
        import vulkan
        from pyproj import Transformer
        T=Transformer.from_crs(4326,K['epsg'],always_xy=True);a=G['ziel'];lok=lambda la,lo:(lambda X,Y:(X-a[2]-res/2,a[5]-Y-res/2))(*T.transform(lo,la));z,_=vulkan.formen(z,res,K,lok)
    if any('profil' in t for t in K.get('tuerme',[])):import tuerme;z=tuerme.formen(nr,z)
    heben=K.get('gipfel_heben',L[0] in ('nasa_hma','alaska'))
    if heben or K.get('grat_nachformen') or K.get('spitzen_kappe') or any('profil' not in t for t in K.get('tuerme',[])):z=HP.nachformen(K,G,z.copy(),heben)
    if dom is not None:z=nachbar.hoehen_angleichen(K,G,z)
    return z

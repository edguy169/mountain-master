"""Schritt 1: Rohdaten eines Massivs laden und als Raster in ~/mm_arbeit/NN/ ablegen."""
import sys,os,json,math,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.join(H,'..','..','..','werkzeug'))
def konfigdatei(nr):
    f=os.path.join(H,'..','..','konfig','massiv_%02d.json'%int(nr))
    if not os.environ.get('MM_PROBE'):return f
    p=os.path.join(H,'..','..','konfig','massiv_%d.json'%(9000+int(nr)))      # Probe: eigene Kopie, damit die Wandwerte der Probe nicht in die echte Konfig kommen (wird nicht hochgeladen)
    if not os.path.exists(p) or os.path.getmtime(p)<os.path.getmtime(f):open(p,'w',encoding='utf8').write(open(f,encoding='utf8').read())
    return p
def konfig(nr):
    K=json.load(open(konfigdatei(nr),encoding='utf8'))
    if os.environ.get('MM_PROBE'):K['ordner']='probe_'+os.environ['MM_PROBE'];K['nr']=9000+int(nr)      # kleiner Ausschnitt zum Ausprobieren (ausschnitt.py), eigener Arbeits- und Ausgabeordner
    return K
def arbeit(nr):
    p=os.path.expanduser('~/mm_arbeit/%02d%s/'%(int(nr),os.environ.get('MM_PROBE','')));os.makedirs(p,exist_ok=True);return p
def recherche(K):
    """Recherchedateien des Stücks. Mehrere Stücke teilen sich einen Ordner (massiv_07), genommen werden nur die Ziele, die in daten/karten.json zu diesem Stück gehören,
    dazu Dateien ohne Ziel aus der Liste (Orte ohne Berg), wenn die Konfig sie nennt (recherche_dazu)"""
    import glob
    KA=json.load(open(os.path.join(H,'..','..','..','daten','karten.json'),encoding='utf8'));st=next(s for g in KA['gebiete'] for s in g['stuecke'] if s['nr']==K['stueck']);zi=set(st['ziele'])|set(K.get('recherche_dazu',[]));aus=[]
    for f in sorted(glob.glob(os.path.join(H,'..','..','..','recherche','massiv_%02d'%K.get('recherche_nr',K['nr']),'*.json'))):
        D=json.load(open(f,encoding='utf8'))
        if isinstance(D,dict) and D.get('ziel') in zi:steinschlag(D);aus.append(D)
    return aus
def steinschlag(D):
    """Nachtrag vom 24.12.2026: Steinschlag aus der Recherche gilt nur, wo der Fels brüchig heißt, die Stelle eine Rinne ist oder die Gefahr dort eigens beschrieben ist. Sonst zählt die Rechnung aus dem Gelände"""
    import re
    for r in D.get('routen',[]):
        for a in r.get('abschnitte',[]):
            if a.get('gefahr')=='stein' and not (a.get('fest') in ('brüchig','sehr brüchig') or a.get('baustein')=='Rinne' or re.search('teinschlag|ouloir|Rinne|rinne|brüchig|lose|locker',a.get('name') or '')):a['gefahr']=None
def nachbar_gebaut(K):
    """fertige Nachbarstücke: Liste aus (Stück, Ordner, Kopf). Gesucht in massive/ und im Kartenprojekt daneben (P312)"""
    KA=json.load(open(os.path.join(H,'..','..','..','daten','karten.json'),encoding='utf8'));st=next(s for g in KA['gebiete'] for s in g['stuecke'] if s['nr']==K['stueck']);aus=[]
    for n in st.get('nachbarn',[]):
        for W in (os.path.join(H,'..','..','..','massive'),os.path.join(H,'..','..','..','..','mountain-master-maps')):
            ixf=os.path.join(W,'index.json')
            if not os.path.exists(ixf):continue
            for e in json.load(open(ixf)):
                kf=os.path.join(W,e['ordner'],'massiv.json')
                if e['ordner'].startswith('probe_') or not os.path.exists(kf):continue
                M=json.load(open(kf,encoding='utf8'))
                if (M.get('stueck') or {}).get('nr')==n['stueck'] and not any(a[0]==n['stueck'] for a in aus):aus.append((n['stueck'],os.path.join(W,e['ordner']),M))
    return aus
def nachbar_maske(K,ziel,form):
    """Raster in der Lage des eigenen Gitters: 0 frei, sonst Platz des fertigen Nachbarstücks in nachbar_gebaut ab 1"""
    import cv2
    m=np.zeros(form,'u1');res=K['res']
    for k,(sn,O,M) in enumerate(nachbar_gebaut(K)):
        g=cv2.imread(os.path.join(O,M['stueck']['gebiet']),0)>127;assert M['epsg']==K['epsg'] and M['raster']['res']==res;dj=(M['ursprung'][0]-res/2-ziel[2])/res;di=(ziel[5]-(M['ursprung'][1]+res/2))/res;assert abs(di-round(di))<1e-6 and abs(dj-round(dj))<1e-6;di,dj=int(round(di)),int(round(dj))
        a0,a1=max(0,di),min(form[0],di+g.shape[0]);b0,b1=max(0,dj),min(form[1],dj+g.shape[1])
        if a1>a0 and b1>b0:q=m[a0:a1,b0:b1];q[g[a0-di:a1-di,b0-dj:b1-dj]]=k+1
        print('Nachbarstück',sn,'ist gebaut, im Ausschnitt km²',round(float((m==k+1).sum())*res*res/1e6,1),flush=True)
    return m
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
        np.save(A+'z.npy',z.astype('f4'));print('Hoehen',z.shape,float(np.nanmin(z)),float(np.nanmax(z)),flush=True)
    if neu or not os.path.exists(A+'bild.npy'):
        try:
            info={};b=d.bild(*B,K['epsg'],ziel,form,monate=K.get('bild_monate'),info=info);np.save(A+'bild.npy',b);json.dump(info,open(A+'bild.json','w'),default=str);print('Bild',getattr(b,'shape',None),flush=True)
        except Exception as e:print('Bild geht nicht',repr(e)[:200],flush=True)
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
        B0=(b[0]-.1,b[1]-.12,b[2]+.12,b[3]+.12);z,zl,_=d.dem(*B0,K['epsg'],30,hma=False);np.save(A+'grob.npy',z);json.dump(dict(ziel=list(zl)[:6],form=list(z.shape),B=B0),open(A+'grob.json','w'))
    if not os.path.exists(A+'grenze.json'):grenze.stueck_punkte(nr)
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
        k=6;kl=dom[::k,::k]>0;str_=(ndi.distance_transform_edt(~kl)*res*k<=2000)&~kl;dom[np.kron(str_,np.ones((k,k),bool))[:h,:w]&(dom==0)]=2
        nm=nachbar_maske(K,list(ziel)[:6],form)
        if nm.any():      # ein Nachbar ist fertig: seine Grenze gilt, dazwischen bleibt keine Lücke (bis 400 m)
            dom[(nm>0)&(dom==1)]=2;frei=(nm==0)&(dom!=1);q=4;dn=ndi.distance_transform_edt(~(nm[::q,::q]>0))*q*res;de=ndi.distance_transform_edt(~(dom[::q,::q]==1))*q*res;lue=((dn<=400)&(de<=400)&(dn+de<=500));lue=np.kron(lue,np.ones((q,q),bool));lb=np.zeros(form,bool);lb[:lue.shape[0],:lue.shape[1]]=lue[:h,:w];lb&=frei;dom[lb]=1;print('Lücke zum Nachbarstück geschlossen, Punkte',int(lb.sum()),flush=True)
            lab,n_=ndi.label(dom==1);gr_=np.bincount(lab.ravel());gr_[0]=0;dom[(lab>0)&(lab!=gr_.argmax())]=2
        np.save(A+'nachbar.npy',nm);np.save(A+'dom.npy',dom);print('Stück km²',round(float((dom==1).sum())*res*res/1e6,1),'mit Streifen',round(float((dom>0).sum())*res*res/1e6,1),flush=True)
    if 'z' in was and not os.path.exists(A+'z.npy'):
        import hoehen      # ein gemeinsames Höhenbild für beide Stücke (hoehen.py), daraus der Ausschnitt
        gz=json.load(open(hoehen.O+'g2_z.json'));Z=np.load(hoehen.O+'g2_z.npy',mmap_mode='r');di,dj=int(round((gz['ziel'][5]-yb)/res)),int(round((xa-gz['ziel'][2])/res));assert di>=0 and dj>=0 and di+h<=Z.shape[0] and dj+w<=Z.shape[1],(di,dj,h,w,Z.shape)
        z=np.array(Z[di:di+h,dj:dj+w]);assert not np.isnan(z).any()
        np.save(A+'z.npy',z.astype('f4'));print('Höhen',z.shape,float(z.min()),float(z.max()),flush=True);del z
    if 'eis' in was and K.get('rgi') and not os.path.exists(A+'eis.npy'):
        e=d.gletscher(*B,K['epsg'],ziel,form,K['rgi']);np.save(A+'eis.npy',e);print('Gletscher km²',round(float(e.sum())*res*res/1e6,1),flush=True)
    if 'bild' in was and not os.path.exists(A+'bild.npy'):
        try:
            import shutil      # in vier Streifen, alle Aufnahmen auf einmal brauchen mehr als 7 GB
            rb=K.get('bild_res',res);fb=(int(h*res//rb),int(w*res//rb));info={'aufnahmen':[]};bi=np.zeros(fb+(3,),'f4');n_=-(-fb[0]//4)
            for r0 in range(0,fb[0],n_):
                hh=min(n_,fb[0]-r0);inf={};q0=Ti.transform(xa,yb-r0*rb);q=[Ti.transform(x,y) for x in (xa,xb) for y in (yb-r0*rb,yb-(r0+hh)*rb)];BS=(min(e[1] for e in q),min(e[0] for e in q),max(e[1] for e in q),max(e[0] for e in q))
                bi[r0:r0+hh]=d.bild(*BS,K['epsg'],from_origin(xa,yb-r0*rb,rb,rb),(hh,fb[1]),monate=K.get('bild_monate'),info=inf);info['aufnahmen']+=[x for x in inf['aufnahmen'] if x not in info['aufnahmen']];shutil.rmtree(os.path.join(d.O,'s2'),ignore_errors=True)
            info['datum']=', '.join(sorted({x['datum'] for x in info['aufnahmen']}));np.save(A+'bild.npy',bi);json.dump(info,open(A+'bild.json','w'),default=str);print('Bild',bi.shape,info['datum'],flush=True)
        except Exception as e_:print('Bild geht nicht',repr(e_)[:300],flush=True)
    if 'osm' in was and not os.path.exists(A+'osm.json'):
        try:
            import requests,time      # der Server bremst (429), wenn mehrere Chats zugleich laden: warten statt Kachel auslassen. Fertige Antworten bleiben liegen
            alt_get=requests.get;import hashlib;ab_=os.path.join(d.O,'osm_roh');os.makedirs(ab_,exist_ok=True)
            class Fertig:
                def __init__(s,c):s.status_code=200;s.content=c
            def geduldig(u,**k):
                f=os.path.join(ab_,hashlib.md5(json.dumps(k.get('params'),sort_keys=True).encode()).hexdigest())
                if os.path.exists(f):return Fertig(open(f,'rb').read())
                for v in range(40):
                    r=alt_get(u,**k)
                    if r.status_code!=429:break
                    time.sleep(min(20*(v+1),120))
                if r.status_code==200:open(f,'wb').write(r.content)
                return r
            requests.get=geduldig
            o=d.osm_alles(*B,name='osm_%02d.json'%int(nr));requests.get=alt_get;json.dump(o,open(A+'osm.json','w'),default=str);print('OSM',{k_:len(v) for k_,v in o.items()},flush=True)
        except Exception as e_:print('OSM geht nicht',repr(e_)[:300],flush=True)
if __name__=='__main__':
    if konfig(sys.argv[1]).get('stueck') and konfig(sys.argv[1]).get('kachel_km'):laden_stueck(int(sys.argv[1]),tuple(sys.argv[2:]) or ('z','eis','bild','osm'))
    else:laden(sys.argv[1],'neu' in sys.argv)

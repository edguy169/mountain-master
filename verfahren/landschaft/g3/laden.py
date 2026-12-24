"""Schritt 1: Rohdaten eines Massivs laden und als Raster in ~/mm_arbeit/NN/ ablegen."""
import sys,os,json,math,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.join(H,'..','..','..','werkzeug'))
def konfig(nr):return json.load(open(os.path.join(H,'..','..','konfig','massiv_%02d.json'%int(nr))))
def arbeit(nr):
    p=os.path.expanduser('~/mm_arbeit/%02d/'%int(nr));os.makedirs(p,exist_ok=True);return p
def recherche(nr):
    """Recherchedateien der Ziele dieses Stuecks. Mehrere Stuecke koennen denselben Rechercheordner haben (3.2 und 3.3), die Konfig nennt ihn unter recherche"""
    import glob
    K=konfig(nr);zi={g['id'] for g in K.get('gipfel',[])};o=[]
    for f in sorted(glob.glob(os.path.join(H,'..','..','..','recherche',K.get('recherche','massiv_%02d'%int(nr)),'*.json'))):
        D=json.load(open(f,encoding='utf8'))
        if isinstance(D,dict) and D.get('ziel') in zi and D.get('routen') is not None:o.append(D)
    fehlt=zi-{D['ziel'] for D in o}
    if fehlt:print('Ziele ohne Recherche',sorted(fehlt),flush=True)
    return berichtigt(K,o)
def berichtigt(K,L):
    """wegpunkte_korrektur und abschnitt_korrektur aus der Konfig, je mit Grund. Die Recherche selbst bleibt, wie sie ist"""
    for D in L:
        for r in D['routen']:
            N=K.get('wegpunkte_neu',{}).get(r['id'])
            if N:      # setzen.py: Lage neu bestimmt, Abschnitte enden an den Hoehen dieser Punkte
                r['wegpunkte']=[dict(name=n,lat=la,lon=lo,z=z,genau='geschätzt') for n,la,lo,z in N['punkte']];ab=r['abschnitte'];von=N['punkte'][0][3]
                if N['enden']:
                    for a,b in zip(ab,N['enden']+[N['punkte'][-1][3]]):a['von_z']=von;a['bis_z']=b;von=b
                r['offen']=((r.get('offen') or '')+' '+K.get('wegpunkte_grund','')).strip()
            for k in K.get('wegpunkte_korrektur',{}).get(r['id'],[]):
                if k.get('neu'):r['wegpunkte'].insert(k['nach']+1,dict(name=k['name'],lat=k['lat'],lon=k['lon'],z=k['z'],genau='geschätzt'))
                elif k.get('weg'):r['wegpunkte']=[p for p in r['wegpunkte'] if p['name']!=k['name']]
                else:
                    p=next(p for p in r['wegpunkte'] if p['name']==k['name']);p.update({a:k[a] for a in ('lat','lon','z') if a in k});p['genau']='geschätzt'
                r['offen']=((r.get('offen') or '')+' '+k['grund']).strip()
            if K.get('stein_nur_beschrieben'):      # die Recherche setzt Steinschlag ueberall als Vorgabe: hoch nur, wo der Fels bruechig heisst oder die Stelle eine Rinne ist, sonst zaehlt die Rechnung aus dem Gelaende
                import re
                for a in r['abschnitte']:
                    if a.get('gefahr')=='stein':
                        if a.get('fest')=='sehr brüchig' or re.search('teinschlag|schlechtem Fels|morsch',a['name']):a['gefahr_stufe']=3
                        elif a.get('fest')=='brüchig' or re.search('brüchig|lose|Schutt|Couloir|Rinne|chlucht',a['name']):a['gefahr_stufe']=2
                        else:a['gefahr']=None
                    elif a.get('gefahr')=='lawine':a['gefahr_stufe']=3 if 'Lawinenkegel' in a['name'] else 2
                    elif a.get('gefahr')=='serac':a['gefahr_stufe']=2
            for k in K.get('abschnitt_korrektur',{}).get(r['id'],[]):
                a=next(a for a in r['abschnitte'] if a['name']==k['name']);a.update({q:v for q,v in k.items() if q not in ('name','grund')});r['offen']=((r.get('offen') or '')+' '+k['grund']).strip()
            for q,v in K.get('routen_korrektur',{}).get(r['id'],{}).items():
                if q=='grund':r['offen']=(r.get('offen') or '')+' '+v
                else:r[q]=v
        for o in D.get('orte',[]):
            k=K.get('orte_korrektur',{}).get(o['name'])
            if k:o.update(k)
    return L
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
        r_=K.get('kasten_rand',[.05,.1,.06,.09]);B0=(b[0]-r_[0],b[1]-r_[1],b[2]+r_[2],b[3]+r_[3]);z,zl,_=d.dem(*B0,K['epsg'],30,hma=False);np.save(A+'grob.npy',z);json.dump(dict(ziel=list(zl)[:6],form=list(z.shape),B=B0),open(A+'grob.json','w'))
    if not os.path.exists(A+'grenze.json'):grenze.stueck(nr)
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
        import nachbar
        for sn in [n_['stueck'] for n_ in st.get('nachbarn',[])]:
            N=nachbar.lesen(sn,list(ziel)[:6],form,K['epsg'])
            if N is None:continue
            g=N['gebiet'];dom[g]=0;nah=ndi.distance_transform_edt(dom==0)*res;k_=int(150/res);e_=np.ones((3,3),'u1');import cv2
            spalt=(cv2.morphologyEx(((dom>0)|g).astype('u1'),cv2.MORPH_CLOSE,cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(2*k_+1,2*k_+1)))>0)&(dom==0)&~g;lab_,n_l=ndi.label(spalt);gut=np.zeros(n_l+1,bool)
            r1=cv2.dilate((dom>0).astype('u1'),e_)>0;r2=cv2.dilate(g.astype('u1'),e_)>0;a_=np.zeros(n_l+1,bool);b_=np.zeros(n_l+1,bool);a_[np.unique(lab_[r1&spalt])]=True;b_[np.unique(lab_[r2&spalt])]=True;gut=a_&b_;gut[0]=False;dom[gut[lab_]]=1
            lab_,_=ndi.label(dom);dom[(lab_!=np.bincount(lab_[lab_>0]).argmax())]=0;print('Nachbar',sn,'ist fertig, Spalt an der Grenze geschlossen, Punkte',int(gut[lab_ if False else ndi.label(spalt)[0]].sum()),flush=True);np.save(A+'fest.npy',g)
        k=6;kl=dom[::k,::k]>0;str_=(ndi.distance_transform_edt(~kl)*res*k<=2000)&~kl;dom[np.kron(str_,np.ones((k,k),bool))[:h,:w]&(dom==0)]=2;np.save(A+'dom.npy',dom);print('Stück km²',round(float((dom==1).sum())*res*res/1e6,1),'mit Streifen',round(float((dom>0).sum())*res*res/1e6,1),flush=True)
    if 'z' in was and not os.path.exists(A+'z.npy'):
        import quellen
        z=quellen.hoehen(K,B,ziel,form,res);print('Höhen fehlen',int(np.isnan(z).sum()),flush=True)
        if np.isnan(z).any():      # Rand ohne feine Daten: aus den groben Höhen, der Unterschied läuft über 200 m weich aus, damit keine Stufe entsteht
            zg=np.load(A+'grob.npy');leer=np.isnan(z);dist,ix=ndi.distance_transform_edt(leer,return_indices=True)
            for r0 in range(0,h,1000):
                m=leer[r0:r0+1000];i,j=np.nonzero(m);i=i+r0
                if not len(i):continue
                g_=lambda a,b_:ndi.map_coordinates(np.nan_to_num(zg),[((y1-(yb-(a+.5)*res))/rg-.5),((xa+(b_+.5)*res-x0)/rg-.5)],order=1)
                ni,nj=ix[0][i,j],ix[1][i,j];u=z[ni,nj]-g_(ni,nj);u=np.where(np.isfinite(u),np.clip(u,-60,60),0) if not leer.all() else 0
                z[i,j]=g_(i,j)+u*np.exp(-dist[i,j]*res/200)
        import nachbar
        for sn in [n_['stueck'] for n_ in st.get('nachbarn',[])]:      # im Gebiet eines fertigen Nachbarn gelten genau dessen gespeicherte Höhen
            N=nachbar.lesen(sn,list(ziel)[:6],form,K['epsg'],('gebiet','z'))
            if N is None:continue
            g=N['gebiet']&np.isfinite(N['z']);d_=np.abs(z[g]-N['z'][g]);rd=g&ndi.binary_dilation(~N['gebiet'],iterations=2)&(np.load(A+'dom.npy')>0);print('Höhen des Nachbarn',sn,'übernommen, Punkte',int(g.sum()),'Unterschied vorher im Mittel und höchstens',round(float(d_.mean()),2),round(float(d_.max()),2),'am Rand',round(float(np.abs(z[rd]-N['z'][rd]).mean()),2) if rd.any() else None,flush=True);z[g]=N['z'][g]
        import quellen;quellen.loecher(z);np.save(A+'z.npy',z.astype('f4'));print('Höhen',z.shape,float(z.min()),float(z.max()),flush=True);del z
    if 'eis' in was and K.get('rgi') and not os.path.exists(A+'eis.npy'):
        e=d.gletscher(*B,K['epsg'],ziel,form,K['rgi']);np.save(A+'eis.npy',e);print('Gletscher km²',round(float(e.sum())*res*res/1e6,1),flush=True)
    if 'bild' in was and not os.path.exists(A+'bild.npy'):
        try:
            rb=K.get('bild_res',res);zb=from_origin(xa,yb,rb,rb);fb=(int(h*res//rb),int(w*res//rb));info={};bi=d.bild(*B,K['epsg'],zb,fb,monate=K.get('bild_monate'),info=info);np.save(A+'bild.npy',bi);json.dump(info,open(A+'bild.json','w'),default=str);print('Bild',getattr(bi,'shape',None),getattr(bi,'dtype',None),flush=True)
        except Exception as e_:print('Bild geht nicht',repr(e_)[:300],flush=True)
    if 'osm' in was and not os.path.exists(A+'osm.json'):
        try:
            import time,types,requests as rq      # der OSM-Dienst bremst mit 429: warten und noch einmal, sonst fehlen ganze Kacheln
            def holen(*a,**k_):
                for v in range(12):
                    r=rq.get(*a,**k_)
                    if r.status_code!=429:return r
                    time.sleep(30)
                return r
            d.requests=types.SimpleNamespace(get=holen,post=rq.post,RequestException=rq.RequestException)
            o=d.osm_alles(*B,name='osm_%02d.json'%int(nr));json.dump(o,open(A+'osm.json','w'),default=str);print('OSM',{k_:len(v) for k_,v in o.items()},flush=True)
        except Exception as e_:print('OSM geht nicht',repr(e_)[:300],flush=True)
if __name__=='__main__':
    if konfig(sys.argv[1]).get('stueck') and konfig(sys.argv[1]).get('kachel_km'):laden_stueck(int(sys.argv[1]),tuple(sys.argv[2:]) or ('z','eis','bild','osm'))
    else:laden(sys.argv[1],'neu' in sys.argv)

"""Route, Gefahren und Ausgabe eines Abenteuers. Aufgerufen von abenteuer.py (M ist dieses Programm mit Netz, Gitter und Einstellungen)."""
import json,math,os,numpy as np
def art_von(M,text):
    """Gefahrentext der Recherche zu Art und Stufe 1 bis 3. Ein Text kann zwei Arten nennen"""
    t=text.lower();L=[]
    for k,a in M.A['gefahren'].items():
        if t in a.get('genau',[]) or (any(w in t for w in a['worte']) and not any(w in t for w in a.get('nicht',[]))):L.append(k)
    st=1 if any(w in t for w in M.A['stufe_leicht']) else 3 if any(t.startswith(w) or ' '+w in t for w in M.A['stufe_schwer']) else 2
    return L,st
def wegpunkte(M):
    """Recherche plus Berichtigungen aus der Konfig, dazwischen belegte Lagerplätze (spur) als Stützpunkte ohne eigene Kilometer"""
    W=[]
    for i,p in enumerate(M.R['wegpunkte']):
        q=dict(p);q['art']='start' if i==0 else 'ziel' if i==len(M.R['wegpunkte'])-1 else 'punkt';k=M.K.get('wegpunkte',{}).get(p['name'],{});q.update({a:b for a,b in k.items() if a!='grund'});q['berichtigt']=k.get('grund');W.append(q)
    x,y=M.HIN.transform([q['lon'] for q in W],[q['lat'] for q in W]);S=[[] for _ in W]
    for s in M.K.get('spur',{}).get('punkte',[]):
        if not s.get('in_linie'):continue
        a=np.array(M.HIN.transform(s['lon'],s['lat']));best=None                      # in das Stück, dessen Umweg am kleinsten ist
        for i in range(len(W)-1):
            p,q=np.array([x[i],y[i]]),np.array([x[i+1],y[i+1]]);u=np.linalg.norm(a-p)+np.linalg.norm(a-q)-np.linalg.norm(p-q)
            if best is None or u<best[0]:best=(u,i,np.dot(a-p,q-p)/max(1,np.dot(q-p,q-p)))
        S[best[1]].append((best[2],a))
    return W,np.c_[x,y],[[a for _,a in sorted(s,key=lambda v:v[0])] for s in S]
def kosten(M,z,b,sp):
    """wie viel mühsamer ein Meter ist als in der Ebene, nur damit die Linie Spalten, Fels und Steilem ausweicht"""
    from scipy.ndimage import gaussian_filter,maximum_filter
    gy,gx=np.gradient(z,M.RES);st=np.degrees(np.arctan(np.hypot(gx,gy)));c=1+np.array([0,.6,4,12])[sp]+np.clip(st-3,0,30)*.25;B=M.BO
    c[(b==B['Wasser'])]+=8;c[(b==B['Fels'])]+=3
    if any(a['boden']=='Wasser' for a in M.R['abschnitte']):c[b==B['Wasser']]=1
    return c.astype('f4')
def weg(M,c,p,q):
    """billigster Weg im Gitter (16 Richtungen), danach gerade gezogen, wo das nicht teurer ist. p und q in Metern im Netz"""
    from scipy.sparse import coo_matrix;from scipy.sparse.csgraph import dijkstra
    (a,b),(e,f)=M.zelle(*p),M.zelle(*q);d=math.hypot(a-e,b-f);r=int(max(8,min(60,.2*d)));i0,i1,j0,j1=max(0,min(a,e)-r),min(c.shape[1],max(a,e)+r+1),max(0,min(b,f)-r),min(c.shape[0],max(b,f)+r+1);C=c[j0:j1,i0:i1];h,w=C.shape;N=np.arange(h*w).reshape(h,w)
    if d<3:return [tuple(p),tuple(q)]
    # nur ein Streifen um die Gerade, sonst wird es bei langen Stücken zu groß
    J,I=np.mgrid[j0:j1,i0:i1];ab=abs((e-a)*(b-J)-(a-I)*(f-b))/d;C=np.where(ab<=r,C,np.inf);Z=[];S=[];V=[]
    for dx,dy in((1,0),(0,1),(1,1),(1,-1),(2,1),(2,-1),(1,2),(1,-2)):
        s=np.s_[max(0,-dy):h-max(0,dy),0:w-dx];t=np.s_[max(0,-dy)+dy:h-max(0,dy)+dy,dx:w];v=(C[s]+C[t])/2*math.hypot(dx,dy);ok=np.isfinite(v);Z.append(N[s][ok]);S.append(N[t][ok]);V.append(v[ok])
    A=coo_matrix((np.concatenate(V),(np.concatenate(Z),np.concatenate(S))),shape=(h*w,h*w)).tocsr();s,t=N[b-j0,a-i0],N[f-j0,e-i0];D,P=dijkstra(A,directed=False,indices=s,return_predecessors=True)
    assert np.isfinite(D[t]),'kein Weg';L=[t]
    while L[-1]!=s:L.append(P[L[-1]])
    L=[(n%w+i0,n//w+j0) for n in L[::-1]]
    def preis(u,v):
        n=max(2,int(math.hypot(u[0]-v[0],u[1]-v[1])*2));x=np.round(np.linspace(u[0],v[0],n)).astype(int);y=np.round(np.linspace(u[1],v[1],n)).astype(int);return c[y,x].mean()*math.hypot(u[0]-v[0],u[1]-v[1])
    G=np.r_[0,np.cumsum([preis(u,v) for u,v in zip(L,L[1:])])];o=[0]
    while o[-1]<len(L)-1:
        k=o[-1];n=len(L)-1;schritt=max(1,(n-k)//60);cand=list(range(n,k+1,-schritt))+[k+1]
        o.append(next(m for m in cand if m==k+1 or preis(L[k],L[m])<=(G[m]-G[k])*1.01+.05))
    X=[(M.G['x0']+L[k][0]*M.RES,M.G['y1']-L[k][1]*M.RES) for k in o];X[0],X[-1]=tuple(p),tuple(q);return X
def route(M):
    from scipy.ndimage import map_coordinates,distance_transform_edt,gaussian_filter
    G,R,O=M.G,M.R,M.O;z,b,sp,qu,eis=[np.load(O+n+'.npy') for n in('z','boden','spalten','quelle','eis')];c=kosten(M,z,b,sp);W,P,S=wegpunkte(M);erd=lambda L:float(M.GEOD.line_length(*M.ZUR.transform([p[0] for p in L],[p[1] for p in L])))
    br=sorted({float(a[k]) for a in R['abschnitte'] for k in('von_km','bis_km')}|{float(w['km']) for w in W});X=[];KM=[];teile=[]
    for i in range(len(W)-1):
        L=[tuple(P[i])]
        for q in S[i]+[P[i+1]]:L+=weg(M,c,L[-1],tuple(q))[1:]
        l=[0.]
        for u,v in zip(L,L[1:]):l.append(l[-1]+erd([u,v]))
        l=np.array(l)
        k0,k1=W[i]['km'],W[i+1]['km'];marken=[k for k in br if k0<=k<=k1];teile.append(dict(von=W[i]['name'],bis=W[i+1]['name'],km=round(k1-k0,2),linie_km=round(l[-1]/1000,2),luft_km=round(erd([P[i],P[i+1]])/1000,2)));La=np.array(L)
        for u,v in zip(marken,marken[1:]):
            s0,s1=(u-k0)/(k1-k0)*l[-1],(v-k0)/(k1-k0)*l[-1];n=max(1,math.ceil((s1-s0)/M.RES));t=np.linspace(s0,s1,n+1)[0 if not X else 1:];X+=list(np.c_[np.interp(t,l,La[:,0]),np.interp(t,l,La[:,1])]);KM+=list(k0+t/l[-1]*(k1-k0))
    X=np.array(X);KM=np.round(np.array(KM),4);x=X[:,0]-G['x0'];y=G['y1']-X[:,1];co=[y/M.RES,x/M.RES];Zp=map_coordinates(z,co,order=1);A=np.array([next(i for i,a in enumerate(R['abschnitte']) if k<=a['bis_km']+1e-6) for k in KM])
    # Spalten nach der Recherche: der Abschnitt nennt sie, die Messung zeigt sie aber nicht (schneebedeckt, zu langsames Eis oder keine Messung).
    # Eis reißt beim Übergang in steileres Gelände, also dort, wo die Fläche am steilsten ist und sich nach außen wölbt
    zs=gaussian_filter(z,500/M.RES);gy,gx=np.gradient(zs,M.RES);kr=-(np.gradient(gx,M.RES)[1]+np.gradient(gy,M.RES)[0]);wert=np.hypot(gx,gy)*(1+(kr>0));nah=np.ones(z.shape,bool);I,J=M.zelle(X[:,0],X[:,1]);nah[J,I]=0;ab,ix=distance_transform_edt(nah,return_indices=True);na=np.full(z.shape,-1);na[J,I]=A;na=np.where(ab*M.RES<=5000,na[ix[0],ix[1]],-1);bericht=[]
    for i,a in enumerate(R['abschnitte']):
        st=max([s for t in a['gefahren'] for k,s in [art_von(M,t)] if 'spalten' in k],default=0)
        if not st:continue
        f=(na==i)&eis;vor=float((sp[f]>0).mean());soll={1:.05,2:.15,3:.3}[st]
        for stufe,teil in((1,soll),(2,soll/4 if st>1 else 0)):
            if not teil or not f.any():continue
            m=f&(wert>=np.quantile(wert[f],1-teil))&(sp<stufe);sp[m]=stufe;qu[m]=3
        bericht.append(dict(abschnitt=a['name'],stufe=st,anteil_vorher=round(vor,4),anteil=round(float((sp[f]>0).mean()),4)))
    np.save(O+'spalten_fertig.npy',sp);np.save(O+'quelle_fertig.npy',qu);json.dump(dict(W=W,P=P.tolist(),X=X.tolist(),km=KM.tolist(),z=Zp.tolist(),ab=A.tolist(),teile=teile,spalten=bericht),open(O+'route.json','w'))
    for t in teile:print('  %-40s Recherche %6.1f km, Linie %6.1f, Luftlinie %6.1f'%(t['bis'][:40],t['km'],t['linie_km'],t['luft_km']))
    for t in bericht:print('  Spalten',t)
    J_,I_=np.round(co[0]).astype(int),np.round(co[1]).astype(int);print('  Punkte',len(X),'Spalten an der Linie',np.bincount(sp[J_,I_],minlength=4))
def orte(M):
    TY={'Mountain':'berg','Peak':'berg','Summit':'berg','Nunatak':'berg','Hill':'berg','Pillar':'berg','Range':'gebirge','Massif':'gebirge','Inlet':'bucht','Ice rise':'eis','Watercourse':'eis','Glacier':'eis'};L=[]
    if M.K.get('landmarken_suche')=='antarktis':
        f=M.O+'namen.json'
        if not os.path.exists(f):
            la=[p['lat'] for p in M.R['wegpunkte']];q=M.S.get('https://data.aad.gov.au/geoserver/aadc/ows',params=dict(service='WFS',version='1.0.0',request='GetFeature',typeName='aadc:SCAR_CGA_PLACE_NAMES_SIMPLIFIED',outputFormat='json',CQL_FILTER='place_name_mapping IN (%s)'%','.join("'%s'"%n.replace("'","''") for n in M.K['landmarken'])),timeout=200);q.raise_for_status();open(f,'wb').write(q.content)
        D={}
        for e in json.load(open(f))['features']:
            p=e['properties'];x,y=M.HIN.transform(p['longitude'],p['latitude']);i,j=M.zelle(x,y)
            if not(0<=i<M.G['nx'] and 0<=j<M.G['ny'] and M.maske()[j,i]):continue
            o=D.setdefault(p['place_name_mapping'],dict(name=p['place_name_mapping'],lat=round(p['latitude'],4),lon=round(p['longitude'],4),art='landschaft',hoehe_echt=None));o['hoehe_echt']=o['hoehe_echt'] or p['altitude'];t=TY.get(p['feature_type_name']);o['art']=t or o['art']
        fehlt=[n for n in M.K['landmarken'] if n not in D];print('  Namen nicht auf der Karte:',fehlt);L=[D[n] for n in M.K['landmarken'] if n in D];[o.update(quelle='SCAR Composite Gazetteer of Antarctica') for o in L]
    else:L=[dict(o) for o in M.K.get('landmarken',[])]
    return L
def ausgabe(M):
    G,R,K,O=M.G,M.R,M.K,M.O;z,b,sp,qu=[np.load(O+n+'.npy') for n in('z','boden','spalten_fertig','quelle_fertig')];D=json.load(open(O+'route.json'));X=np.array(D['X']);x=X[:,0]-G['x0'];y=G['y1']-X[:,1];km=np.array(D['km']);A=np.array(D['ab']);m=M.maske();ORD='abenteuer_'+M.kurz;Zi=M.ZIEL+'/'+ORD;os.makedirs(Zi,exist_ok=True)
    z0=math.floor(float(z[m].min())/10)*10.;schritt=.1 if z[m].max()-z0<6500 else .2;open(Zi+'/gelaende.mma','wb').write(M.F.packen(z,b,sp,qu,G['kacheln'],z0,schritt));g=M.F.Gelaende(Zi+'/gelaende.mma');P=[g.punkt(a,e,M.RES) for a,e in zip(x,y)];hz=np.array([p[0] for p in P]);lo,la=M.ZUR.transform(X[:,0],X[:,1]);runden=lambda a,n:[round(float(v),n) for v in a]
    from scipy.ndimage import gaussian_filter1d
    def auf_ab(h):
        h=gaussian_filter1d(h,2,mode='nearest') if len(h)>8 else h;d=np.diff(h);return int(round(d[d>0].sum())),int(round(-d[d<0].sum()))
    nah=lambda lat,lon:(lambda p:(int(np.argmin(np.hypot(X[:,0]-p[0],X[:,1]-p[1]))),float(np.hypot(X[:,0]-p[0],X[:,1]-p[1]).min()),float(p[0]-G['x0']),float(G['y1']-p[1])))(M.HIN.transform(lon,lat))
    wp=[]
    for w,p in zip(D['W'],D['P']):
        i=int(np.argmin(abs(km-w['km'])));wp.append(dict(name=w['name'],art=w['art'],km=w['km'],punkt=i,x=round(p[0]-G['x0'],1),y=round(G['y1']-p[1],1),z=round(P[i][0],1),hoehe_recherche=w['z'],lat=w['lat'],lon=w['lon'],genau=w['genau'],**({'ab_jahr':w['ab_jahr']} if 'ab_jahr' in w else {}),**({'berichtigt':w['berichtigt']} if w.get('berichtigt') else {})))
    ab=[]
    for i,a in enumerate(R['abschnitte']):
        v,n=int(np.argmin(abs(km-a['von_km']))),int(np.argmin(abs(km-a['bis_km'])));ge={}
        for t in a['gefahren']:
            k,s=art_von(M,t);assert k,'Gefahr ohne Art: '+t
            for e in k:
                if e not in ge or ge[e]['stufe']<s:ge[e]=dict(art=e,stufe=s,text=t)
        u,d=auf_ab(hz[v:n+1]);s=np.array([p[2] for p in P[v:n+1]]);ab.append(dict(name=a['name'],von_km=a['von_km'],bis_km=a['bis_km'],punkt_von=v,punkt_bis=n,boden=a['boden'],hoehe_von=round(hz[v],1),hoehe_bis=round(hz[n],1),aufstieg_m=u,abstieg_m=d,spalten_anteil=round(float((s>0).mean()),3),gefahren=list(ge.values())))
    st=[]
    for t in K.get('stellen',[]):
        i,j=sorted((nah(*t['von'])[0],nah(*t['bis'])[0]));st.append(dict(name=t['name'],art=t['art'],stufe=t['stufe'],punkt_von=i,punkt_bis=j,von_km=round(km[i],1),bis_km=round(km[j],1),herkunft=t['herkunft'],quelle=t['quelle']))
    sta=[]
    for s in R['stationen']:
        e={**s,**K.get('stationen',{}).get(s['name'],{})};i,d,sx,sy=nah(s['lat'],s['lon']);sta.append(dict(name=s['name'],baujahr=e.get('baujahr'),abriss=e.get('abriss'),x=round(sx,1),y=round(sy,1),z=round(g.punkt(sx,sy,M.RES)[0],1),lat=s['lat'],lon=s['lon'],naechster_punkt=i,km=round(km[i],1),abstand_m=int(round(d)),an_der_route=bool(d<=2000),herkunft=e.get('herkunft','belegt'),**{k:e[k] for k in('quelle','bemerkung') if k in e}))
    ort=orte(M)
    for o in ort:
        i,d,sx,sy=nah(o['lat'],o['lon']);o.update(x=round(sx,1),y=round(sy,1),z=round(g.punkt(sx,sy,M.RES)[0],1),km=round(km[i],1),abstand_km=round(d/1000,1))
    spu=[dict(tag=s['tag'],lat=s['lat'],lon=s['lon'],in_linie=s['in_linie'],abstand_km=round(nah(s['lat'],s['lon'])[1]/1000,1)) for s in K.get('spur',{}).get('punkte',[])]
    u,d=auf_ab(hz);rt=dict(kennung=K['route'],ziel=K['ziel'],name=R['name'],start=wp[0]['name'],ende=wp[-1]['name'],laenge_km=R['laenge_km'],aufstieg_m=u,abstieg_m=d,erste=K.get('erste'),
      punkte=dict(n=len(x),x=runden(x,1),y=runden(y,1),z=runden(hz,1),km=runden(km,3),lat=runden(la,5),lon=runden(lo,5),spalten=[p[2] for p in P],spalten_quelle=[p[3] for p in P]),
      wegpunkte=wp,abschnitte=ab,stellen=st,stationen=sta,orte=ort,rekorde=R['rekorde'],jahreszeit=R['jahreszeit'],stand_1963=R['stand_1963'],anreise=R['anreise'],varianten=R.get('varianten',''),quellen=list(dict.fromkeys(R['quellen']+[s['quelle'] for s in st]+([K['spur']['quelle']] if 'spur' in K else []))))
    json.dump(rt,open(Zi+'/route.json','w',encoding='utf8'),ensure_ascii=False,separators=(',',':'))
    open(Zi+'/offen.md','w',encoding='utf8').write('# Offen und geschätzt, '+K['name']+'\n\n'+''.join('- '+t+'\n' for t in K.get('offen',['Nichts eingetragen.'])))
    la_=json.load(open(O+'laden.json'));q=[dict(was='Höhen',name='Copernicus GLO-90 (ESA, DLR, Airbus)',genau='90 m, gemittelt auf %d m, Höhe über dem Meer'%M.RES)]
    if K.get('boden_quelle')=='antarktis':q+=[dict(was='Fels, Moränen und Schelfeis',name='SCAR Antarctic Digital Database, British Antarctic Survey (CC BY 4.0)'),dict(was='Namen',name='SCAR Composite Gazetteer of Antarctica')]
    else:q+=[dict(was='Untergrund',name='ESA WorldCover 2021 (CC BY 4.0)')]
    if os.path.exists(O+'spalten.json'):q+=[dict(was='Spalten',name='NASA MEaSUREs ITS_LIVE v2.1, 120 m',anteil=round(json.load(open(O+'spalten.json'))['gemessen'],3))]
    Ze=json.load(open(O+'zeiten.json')) if os.path.exists(O+'zeiten.json') else {}
    k=dict(format=1,nr=K['nr'],ordner=ORD,kurz=M.kurz,ziel=K['ziel'],name=K['name'],art='Abenteuer',version=K.get('version',1),netz=dict(proj4=M.PROJ,norden='oben',beschreibung='polar' if 'stere' in M.PROJ else 'flächentreu um die Mitte der Route'),ursprung=[G['x0'],G['y1']],raster=dict(res=M.RES,nx=G['nx'],ny=G['ny']),groesse=[(G['nx']-1)*M.RES,(G['ny']-1)*M.RES],streifen_m=G['breite'],
      zmin=round(float(z[m].min()),1),zmax=round(float(z[m].max()),1),gelaende=dict(datei='gelaende.mma',kachel=M.KA,kacheln=len(G['kacheln'])),route='route.json',laenge_km=R['laenge_km'],punkte=int(m.sum()),
      verzeichnis=dict(boden=M.A['boden'],gefahren={a:v['name'] for a,v in M.A['gefahren'].items()},spalten=['keine','wenige','viele','sehr viele'],spalten_quelle=['kein Eis','gemessen','nach der Steilheit geschätzt','nach der Recherche gesetzt']),
      quellen=q,bau=dict(sekunden=round(sum(v[0] for v in Ze.values()),1),speicher_mb=max([v[1] for v in Ze.values()],default=0),hoehenkacheln=la_['hoehenkacheln'],teile=D['teile'],spalten=D['spalten'],spur=dict(was=K.get('spur',{}).get('was'),punkte=spu)))
    json.dump(k,open(Zi+'/karte.json','w',encoding='utf8'),ensure_ascii=False,indent=1);mb=sum(os.path.getsize(Zi+'/'+f) for f in('karte.json','route.json','gelaende.mma'))/1e6
    f=M.ZIEL+'/index.json';I=json.load(open(f,encoding='utf8')) if os.path.exists(f) else [];e=dict(nr=K['nr'],ordner=ORD,name=K['name'],art='Abenteuer',welle=K['welle'],felder=0,routen=1,mb=round(mb,2),version=k['version'],laenge_km=R['laenge_km'])
    i=next((i for i,x in enumerate(I) if x['nr']==K['nr']),len(I));I[i:i+1]=[e];open(f,'w',encoding='utf8').write(json.dumps(I,ensure_ascii=False,indent=1))
    print('  %.2f MB, %d Punkte im Gelände, %d an der Linie, Aufstieg %d m, Abstieg %d m'%(mb,m.sum(),len(x),u,d));[print('  Spur Tag',s['tag'],s['abstand_km'],'km neben der Linie',s['in_linie']) for s in spu]

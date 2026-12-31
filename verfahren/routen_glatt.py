"""Schlussprüfung der Routen auf der fertigen Karte, ohne sie neu zu bauen. Felder, Höhen und Nachbarn bleiben, nur routen.json und die Werte der Felder auf den Routen ändern sich.
    python3 verfahren/routen_glatt.py ORDNER [KARTENPROJEKT] [suchen] [probe] [nur=TEXT] [bild=DATEI.json] [lagen=karte|BASIS.json]
ORDNER ist der Ordnername der Karte (massiv_01_everest), KARTENPROJEKT sonst ../mountain-master-maps. suchen: nur melden, nichts rechnen. probe: rechnen, nicht schreiben. nur=: nur Routen, deren Name oder Kennung TEXT enthält.
1. Zacken: Zwischen zwei Wegpunkten sucht sich die Linie den kürzesten Weg auf der Oberfläche (Gelände und Wandnetze zusammen). Weicht die gespeicherte Linie davon ab und ist sie dort um ein Viertel länger,
   wird dieses Stück ersetzt. Wegpunkte und unsichtbare Zwischenpunkte der Recherche und der Konfig bleiben Punkte der Linie, echte Querungen und Umwege also auch. Pendel, Abseilstellen und leichtes Gelände
   (alle Werte unter 3, dort sucht der Bau selbst den leichtesten Weg) bleiben, wie sie sind.
   lagen=: vorher werden Routen, deren Lage in der Recherche oder Konfig berichtigt wurde, dort neu gelegt, der Rest der Linie bleibt. karte vergleicht mit den Punkten der Karte (nur Eiger und Yosemite), sonst mit einer Datei von „basis“.
2. Haken: Werte, die in der Recherche berichtigt sind, kommen auf die Felder der Route.
3. Pendel: stehen sie in der Recherche (pendel mit von und nach) und noch nicht in der Karte, wird das Stück zwischen den beiden Wegpunkten herausgenommen.
Danach gelten dieselben Prüfungen wie in routen_nachtragen.py. Führt ein neues Stück zu einem Fehler, bleibt die alte Linie dieser Route."""
import sys,os,json,math,copy,time,numpy as np
from scipy.spatial import cKDTree
from scipy.sparse import coo_matrix
from scipy.sparse.csgraph import dijkstra
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import pruefen as PR,routen_nachtragen as RN,widerspruch as WI,pendel as PE
def verloren(L0,L1,W):
    """Wegpunkte, an denen die Linie vorher vorbeikam (unter 400 m) und danach mehr als 80 m weiter weg ist. Gemessen auch zwischen den Punkten der Linie"""
    if not len(W):return []
    def ab(L):
        a,v=np.asarray(L,float)[:-1,:2],np.diff(np.asarray(L,float)[:,:2],axis=0);t=np.clip(((W[:,None]-a)*v).sum(2)/np.maximum((v*v).sum(1),1e-9),0,1);return np.linalg.norm(W[:,None]-a-t[...,None]*v,axis=2).min(1)
    d0,d1=ab(L0),ab(L1);return np.flatnonzero((d0<400)&(d1>d0+80)).tolist()
def spitzen(r,ab=30.):
    """Zacken allein aus der Linie: die Punkte, zu denen sie hinausläuft und von denen sie gleich zurückkommt"""
    P=np.array([q[:3] for q in r.get('linie') or []],float);aus=[];i=0
    if len(P)<4:return aus
    d=np.r_[0,np.cumsum(np.linalg.norm(np.diff(P,axis=0),axis=1))]
    while i<len(P)-2:
        je=int(np.searchsorted(d,d[i]+600,'right'));c=np.linalg.norm(P[i+2:je]-P[i],axis=1);w=d[i+2:je]-d[i];j=np.flatnonzero((w>45)&(c<.4*w))
        if len(j):
            j=int(j[-1])+i+2;m=i+1+int(np.linalg.norm(P[i+1:j]-(P[i]+P[j])/2,axis=1).argmax())
            if np.linalg.norm(P[m]-(P[i]+P[j])/2)>ab:aus.append(P[m,:2].tolist())
            i=j
        else:i+=1
    return aus
class Karte(RN.Karte):
    def __init__(s,O,J):
        RN.Karte.__init__(s,None,O,J);s.R={r['id']:r for D in J['R'] for r in D['routen']};s.datei=J.get('datei');N=s.D.N;a,b=N['a'].astype(np.int64),N['b'].astype(np.int64);s.key=np.sort(np.minimum(a,b)*s.n+np.maximum(a,b));s.ort={o['feld'] for o in s.orte if o['art']!='gipfel'};s.zu=(s.F['art']==3)|(s.F['art']==0)|(s.F['h_lager']==1);s.zu[list(s.ort)]=True      # Wasser, Wege, Lager und Hütten umgeht ein schwerer Abschnitt
    def nachbar(s,a,b):
        k=np.minimum(a,b)*s.n+np.maximum(a,b);i=np.searchsorted(s.key,k);return (a==b)|(s.key[np.minimum(i,len(s.key)-1)]==k)
    # ---------- Oberfläche ----------
    def wolke(s,x0,y0,x1,y1,z0,z1,weit):
        """alle Punkte der sichtbaren Oberfläche im Kasten: Gelände ohne die Löcher der Wände, dazu die Wandnetze auf rund 5 m (bei großen Karten auf die Rasterweite) ausgedünnt"""
        F=s.F;P=[];Q=[];ab=max(5.,s.res)
        m=(F['wand']>0)&(F['x']>x0-60)&(F['x']<x1+60)&(F['y']>y0-60)&(F['y']<y1+60)&(F['zmax']>z0)&(F['zmin']<z1)
        for wi in np.unique(F['wand'][m]).tolist():
            k=s.netz(wi-1);g=k['g'];v,u=np.nonzero(g);a,b=max(1,int(round(ab/k['dh']))),max(1,int(round(ab/k['ds'])));h=(v%a==0)&(u%b==0)
            if a>1 or b>1:      # der Rand bleibt dicht, sonst reißt der Übergang zum Gelände ab
                r=np.pad(g,1);r=~(r[:-2,1:-1]&r[2:,1:-1]&r[1:-1,:-2]&r[1:-1,2:]);h|=r[v,u]&((v+u)%max(min(a,b),1)==0)
            v,u=v[h],u[h];p=np.stack([k['X'][v,u],k['Y'][v,u],k['Z'][v,u]],1).astype('f8');q=(p[:,0]>x0)&(p[:,0]<x1)&(p[:,1]>y0)&(p[:,1]<y1)&(p[:,2]>z0)&(p[:,2]<z1);P.append(p[q]);Q.append(np.c_[np.full(q.sum(),wi-1),v[q],u[q],k['feld'][v[q],u[q]]])
        Z,fe,frei,i0,j0=s.gelaende(x0,y0,x1,y1);d=max(1,int(round(ab/s.res)));i,j=np.nonzero(frei&(fe>=0)&(Z>z0)&(Z<z1));h=((i+i0)%d==0)&((j+j0)%d==0);i,j=i[h],j[h];P.append(np.stack([(j+j0)*s.res,(i+i0)*s.res,Z[i,j]],1).astype('f8'));Q.append(np.c_[np.full(len(i),-1),i+i0,j+j0,fe[i,j]]);return np.concatenate(P),np.concatenate(Q).astype(np.int64),ab
    def kuerzest(s,A,E):
        """kürzester Weg auf der Oberfläche von A nach E, nah an der geraden Linie. Rückgabe Punkte und ihre Felder"""
        W=140.;P,Q,ab=s.wolke(min(A[0],E[0])-W,min(A[1],E[1])-W,max(A[0],E[0])+W,max(A[1],E[1])+W,min(A[2],E[2])-120,max(A[2],E[2])+120,W);v=E[:2]-A[:2];t=np.clip(((P[:,:2]-A[:2])@v)/max(v@v,1e-6),0,1);la=np.hypot(*(P[:,:2]-A[:2]-t[:,None]*v).T);m=la<W;P,Q,la=P[m],Q[m],la[m]
        if len(P)<3 or len(P)>400000:return None
        b=cKDTree(P);(da,a),(de,e)=b.query(A),b.query(E)
        if max(da,de)>4*ab:return None
        p=b.query_pairs(2.3*ab,output_type='ndarray');p=p[s.nachbar(Q[p[:,0],3],Q[p[:,1],3])];st=s.zu[Q[:,3]];l=np.linalg.norm(P[p[:,0]]-P[p[:,1]],axis=1)*(1+(la[p[:,0]]+la[p[:,1]])/80.)*(1+4*(st[p[:,0]]|st[p[:,1]]));G=coo_matrix((l,(p[:,0],p[:,1])),shape=(len(P),)*2).tocsr();d,vor=dijkstra(G,directed=False,indices=a,return_predecessors=True)
        if not np.isfinite(d[e]):return None
        w=[e]
        while w[-1]!=a:w.append(int(vor[w[-1]]))
        w=np.array(w[::-1]);return P[w],Q[w]
    # ---------- Zacken einer Route ----------
    def punkte_der_route(s,r,L,dm):
        """Stellen der Linie, an denen ein Wegpunkt liegt, der Reihe nach. Dazu kommen Zwischenpunkte der Recherche und der Konfig, wenn die Linie bei ihnen vorbeiläuft"""
        W=[(np.array([w['x'],w['y']],float),w.get('z'),80.) for w in r['wegpunkte'] if w.get('x') is not None];q=s.R.get(r['id']);nm=[w['name'] for w in r['wegpunkte']]
        if q and q.get('wegpunkte'):
            M=[];i=0
            for p in q['wegpunkte']:
                if p['name'] in nm[i:]:k=nm.index(p['name'],i);M+=W[i:k+1];i=k+1
                else:M.append((np.array(s.lokal(p['lat'],p['lon'])),p['z'],150.))
            W=M+W[i:]
        aus=[0];i=0
        for w,z,nah in W:
            d=np.hypot(L[i:,0]-w[0],L[i:,1]-w[1]);d3=d if z is None else np.hypot(d,np.minimum(np.abs(L[i:,2]-z),200)*.7);k=int(d3.argmin())
            # die Linie kommt vielleicht später noch einmal vorbei: die erste gute Stelle zählt
            g=np.flatnonzero(d3<=d3[k]+6);k=int(g[0]) if len(g) else k
            if d[k]<=nah:i+=k;aus.append(i)
        return sorted(set(aus+[len(L)-1]))
    def alte_felder(s,L,r):
        """Glied der Kette je Punkt der Linie, -1 wo das Feld nicht in der Kette ist"""
        lo,hi=L.min(0),L.max(0);wo={f:i for i,f in enumerate(r['felder'])};aus=np.full(len(L),-1);F=s.F;m=np.unique(F['wand'][r['felder']]);T=[];Q=[]
        for wi in m[m>0].tolist():k=s.netz(wi-1);g=k['g'];T.append(np.stack([k['X'][g],k['Y'][g],k['Z'][g]],1));Q.append(k['feld'][g])
        if T:d,i=cKDTree(np.concatenate(T)).query(L);wf=np.concatenate(Q)[i]
        else:d=np.full(len(L),1e9);wf=np.zeros(len(L),int)
        for a in range(0,len(L),60):      # in Stücken, lange Routen brauchen sonst zu viel Speicher
            l=L[a:a+61];Z,fe,frei,i0,j0=s.gelaende(l[:,0].min()-30,l[:,1].min()-30,l[:,0].max()+30,l[:,1].max()+30)
            for n in range(len(l)):
                i,j=int(round(l[n,1]/s.res))-i0,int(round(l[n,0]/s.res))-j0;f=int(wf[a+n]) if d[a+n]<2.5 else int(fe[i,j]) if 0<=i<Z.shape[0] and 0<=j<Z.shape[1] else -1;aus[a+n]=wo.get(f,-1)
        g=-1
        for n in range(len(L)):      # nur aufsteigend
            if aus[n]>=0:
                if aus[n]<g:aus[n]=-1
                else:g=aus[n]
        return aus
    def zacken(s,r):
        """[(erster, letzter Punkt der alten Linie, neue Punkte, neue Felder, alte Länge, neue Länge, größter Abstand)]"""
        L=np.array([p[:3] for p in r.get('linie') or []],float);q=s.R.get(r['id']) or {}
        if len(L)<4 or not r['felder'] or r.get('verlauf')=='gelaende' or q.get('verlauf')=='gelaende':return L,[]
        d=np.r_[0,np.cumsum(np.linalg.norm(np.diff(L,axis=0),axis=1))];S=s.punkte_der_route(r,L,d);aus=[];gl=None;ab=r['abschnitte'];sperr=PE.spruenge(r);ex=max(8.,1.6*s.res);frei_='dem leichtesten Weg von Wegpunkt' in (r.get('offen') or '')      # solche Routen gehen mit Absicht um Hindernisse herum
        for a,e in zip(S,S[1:]):
            if e-a<2 or d[e]-d[a]<45:continue
            c=np.linalg.norm(L[e]-L[a]);
            if d[e]-d[a]<1.05*c or c>6000:continue      # schon gerade
            if gl is None:gl=s.alte_felder(L,r)
            k=[x for x in gl[a:e+1] if x>=0]
            if len(k)<2:continue
            js=[x for x in ab if x['felder_bis']>=x['felder_von'] and x['felder_von']<=k[-1] and x['felder_bis']>=k[0]]
            if any(x.get('abseilen') for x in js) or any(k[0]<=g<k[-1] for g in sperr) or max((max(int(x['fels'] or 0),int(x['eis'] or 0)) for x in js),default=0)<3:continue
            w=s.kuerzest(L[a],L[e])
            if w is None:continue
            P,Q=w;dn=np.r_[0,np.cumsum(np.linalg.norm(np.diff(P,axis=0),axis=1))];bn=cKDTree(P);ds,ix=bn.query(L[a:e+1]);n=a
            while n<=e:
                if ds[n-a]<=ex:n+=1;continue
                i=n
                while i>a and (ds[i-a]>.6*ex or gl[i]<0):i-=1
                j=n
                while j<e and (ds[j-a]>.6*ex or gl[j]<0):j+=1
                x,y=(0 if i==a else int(ix[i-a])),(len(P)-1 if j==e else int(ix[j-a]));lo=d[j]-d[i];tief=float(ds[i-a:j-a+1].max())
                if y>x or np.linalg.norm(L[j]-L[i])<ex:
                    y=max(x,y);ln=dn[y]-dn[x]+np.linalg.norm(P[x]-L[i])+np.linalg.norm(P[y]-L[j])
                    if lo>(1.12 if lo<150 else 1.25)*ln and lo-ln>7 and gl[i]>=0 and gl[j]>=gl[i]:
                        fa=max(float(s.F['steil'][f]) for f in r['felder'][gl[i]:gl[j]+1]);fn=[int(f) for f in Q[x:y+1,3]]
                        leicht=max(max(int(q_['fels'] or 0),int(q_['eis'] or 0)) for q_ in js)
                        gr=lambda x:float(np.mean(s.F['grat'][np.array(x)]>0));grob=frei_ or gr(r['felder'][gl[i]:gl[j]+1])>gr(fn)+.3      # Umweg um ein Hindernis oder oben auf dem Grat: nur echte Schleifen weg
                        if tief>200 and lo<3*ln:n=max(j,n)+1;continue      # ein weiter Bogen ist kein Zacken, den hat jemand gewollt
                        if grob and lo<2*ln:n=max(j,n)+1;continue
                        if max(float(s.F['steil'][f]) for f in fn)<=max(fa+10,(0,0,0,58,66,75,85,95,140,140,140)[min(leicht,10)]) and not any(s.zu[f] for f in fn if f not in r['felder']):aus.append((i,j,P[x:y+1],fn,int(gl[i]),int(gl[j]),lo,float(ln),tief))
                n=max(j,n)+1
        # einzelne spitze Knicke, die zu klein sind, um oben aufzufallen: über höchstens drei Punkte davor und danach abkürzen
        st=set(S)
        for m in range(2,len(L)-2):
            u,v=L[m]-L[m-1],L[m+1]-L[m];lu,lv=np.linalg.norm(u),np.linalg.norm(v)
            if min(lu,lv)<ex or u@v>.5*lu*lv or m in st or any(q_[0]<=m<=q_[1] for q_ in aus):continue
            if gl is None:gl=s.alte_felder(L,r)
            be=None
            for i in range(max(0,m-4),m):
                for j in range(m+1,min(len(L),m+5)):
                    if gl[i]<0 or gl[j]<gl[i] or any(i<x<j for x in st) or any(q_[0]<j and i<q_[1] for q_ in aus) or d[j]-d[i]>150:continue
                    w=d[j]-d[i]-np.linalg.norm(L[j]-L[i])
                    if be is None or w>be[0]+3:be=(w,i,j)
            if be is None or be[0]<6:continue
            _,i,j=be;js=[x for x in ab if x['felder_bis']>=x['felder_von'] and x['felder_von']<=gl[j] and x['felder_bis']>=gl[i]]
            if any(x.get('abseilen') for x in js) or any(gl[i]<=g<gl[j] for g in sperr) or max((max(int(x['fels'] or 0),int(x['eis'] or 0)) for x in js),default=0)<3:continue
            w=s.kuerzest(L[i],L[j])
            if w is None:continue
            P,Q=w;lo=d[j]-d[i];ln=float(np.linalg.norm(np.diff(P,axis=0),axis=1).sum()+np.linalg.norm(P[0]-L[i])+np.linalg.norm(P[-1]-L[j]));fn=[int(f) for f in Q[:,3]]
            if lo>1.1*ln and max(float(s.F['steil'][f]) for f in fn)<=max(float(s.F['steil'][f]) for f in r['felder'][gl[i]:gl[j]+1])+10 and not any(s.zu[f] for f in fn if f not in r['felder']):aus.append((i,j,P,fn,int(gl[i]),int(gl[j]),lo,ln,float(cKDTree(P).query(L[m])[0])))
        aus.sort(key=lambda q_:q_[0]);z=[]
        wq=np.array([[w['x'],w['y']] for w in r['wegpunkte'] if w.get('x') is not None],float).reshape(-1,2)
        for q_ in aus:      # keine zwei Stücke übereinander
            if verloren(L,np.concatenate([L[:q_[0]+1],q_[2],L[q_[1]:]]),wq):continue      # hin zu einem Wegpunkt und wieder zurück ist kein Zacken
            if not z or q_[0]>=z[-1][1]:z.append(q_)
        return L,z
    # ---------- berichtigte Lagen ----------
    def umlegen(s,r,basis,melde):
        """Punkte, deren Lage in der Recherche oder der Konfig berichtigt ist: nur die Stücke der Linie bis zum nächsten Wegpunkt davor und danach werden neu gelegt. basis: Lagen vorher, sonst zählt, was in der Karte steht"""
        q=s.R.get(r['id'])
        if not q or not r['felder'] or not q.get('wegpunkte'):return None
        D=next(D for D in s.J['R'] if any(x is q for x in D['routen']));m=lambda a,b:math.hypot((a[0]-b[0])*111200,(a[1]-b[1])*111200*math.cos(math.radians(a[0])));alt=None if basis is None else basis.get(r['id'])
        if basis is not None and (alt is None or not RN.geaendert(dict(R=[dict(routen=[q])]),{r['id']:alt})):return None
        q=copy.deepcopy(q);RN.nummern(q['wegpunkte']);RN.nummern(r['wegpunkte']);P=s.verlauf(D,q);wn=q.get('_wpn') or q['wegpunkte'];wx=q['_wp'];W={w['_nm']:n for n,w in enumerate(r['wegpunkte'])};al={}
        if basis is None:al={w['_nm']:(w['lat'],w['lon'],w['z']) for w in r['wegpunkte']}
        elif len(alt)==len(q['wegpunkte']):al={w['_nm']:a for w,a in zip(q['wegpunkte'],alt)}
        else:      # Punkte kamen dazu oder fielen weg: was noch an derselben Stelle liegt, ist unverändert
            i=0
            for w in q['wegpunkte']:
                g=next((x for x in range(i,len(alt)) if m((w['lat'],w['lon']),alt[x])<5),None)
                if g is not None:al[w['_nm']]=alt[g];i=g+1
        bew=[n for n,w in enumerate(wn) if w['_nm'] not in al or m((w['lat'],w['lon']),al[w['_nm']])>20 or abs((w['z'] or 0)-(al[w['_nm']][2] or 0))>30]
        if not bew:return None
        dab={x['_nm'] for x in wn};bq=[w['_nm'] for w in q['wegpunkte'] if w['_nm'] in al and m((w['lat'],w['lon']),al[w['_nm']])>20]
        if any(k not in dab for k in bq):melde.append('%s: ein Wegpunkt hat am neuen Platz keine passende Höhe, bleibt'%r['name']);return None
        L=np.array([p[:3] for p in r['linie']],float);gl=s.alte_felder(L,r);pp=np.array([o['p'] for o in P]);ip=[];i=0
        for x,y in wx:i+=int(np.hypot(pp[i:,0]-x,pp[i:,1]-y).argmin());ip.append(i)
        ia=[];i=0
        for w in wn:
            v=r['wegpunkte'][W[w['_nm']]] if w['_nm'] in W else None
            if v is None:ia.append(None);continue
            i+=int(np.hypot(L[i:,0]-v['x'],L[i:,1]-v['y']).argmin());ia.append(i)
        Z=[];k=0
        while k<len(bew):
            a=e=bew[k]
            while k+1<len(bew) and bew[k+1]==e+1:k+=1;e=bew[k]
            k+=1;v,h=a-1,e+1
            while v>=0 and (v in bew or ia[v] is None):v-=1
            while h<len(wn) and (h in bew or ia[h] is None):h+=1
            i=0 if v<0 else ia[v];j=len(L)-1 if h>=len(wn) else ia[h];pa=0 if v<0 else ip[v];pe_=len(P)-1 if h>=len(wn) else ip[h];art=[]
            if v<0:art.append('vorn')
            else:
                while i>0 and gl[i]<0:i-=1
            if h>=len(wn):art.append('hinten')
            else:
                while j<len(L)-1 and gl[j]<0:j+=1
            ga=0 if v<0 else int(gl[i]);gb=len(r['felder'])-1 if h>=len(wn) else int(gl[j])
            if ga<0 or gb<ga or pe_<=pa or any(ga<=g<gb for g in PE.spruenge(r)):melde.append('%s: neue Lage passt nicht in die Linie, bleibt'%r['name']);return None
            st=[o for o in P[pa:pe_+1] if s.feld(o)>=0];Z.append((i,j,np.array([o['p'] for o in st]),[int(s.feld(o)) for o in st],ga,gb,*art))
        X={w['_nm']:(x,y,w) for w,(x,y) in zip(wn,wx)};wp=[dict(w,x=round(X[w['_nm']][0],1),y=round(X[w['_nm']][1],1),z=X[w['_nm']][2]['z'],lat=X[w['_nm']][2]['lat'],lon=X[w['_nm']][2]['lon']) if w['_nm'] in {wn[b]['_nm'] for b in bew} else dict(w) for w in r['wegpunkte']]
        neu_={(r['wegpunkte'][W[k]]['name'],r['wegpunkte'][W[k]]['x'],r['wegpunkte'][W[k]]['y']):k for k in (wn[b]['_nm'] for b in bew) if k in W}
        for x_ in wp:      # derselbe Punkt steht in manchen Karten zweimal in der Liste
            k=neu_.get((x_['name'],x_.get('x'),x_.get('y')))
            if k:x_.update({a:b for a,b in next(y for y in wp if y['_nm']==k).items() if a in ('x','y','z','lat','lon')})
        fest_=np.array([[w['x'],w['y']] for w,v in zip(wp,r['wegpunkte']) if w.get('x') is not None and (w['x'],w['y'])==(v.get('x'),v.get('y'))],float).reshape(-1,2)
        for n_,w in enumerate(wn):      # neuer Punkt, den die Karte noch nicht kennt: hinter seinen Vorgänger
            if w['_nm'] in W or w.get('zwischen'):continue
            vo=next((x['_nm'] for x in reversed(wn[:n_]) if any(y['_nm']==x['_nm'] for y in wp)),None);i=next((k for k,y in enumerate(wp) if y['_nm']==vo),-1)+1;wp.insert(i,dict(name=w['name'],x=round(X[w['_nm']][0],1),y=round(X[w['_nm']][1],1),z=w['z'],lat=w['lat'],lon=w['lon'],genau=w.get('genau'),_nm=w['_nm']))
        vorher=json.loads(json.dumps({a:b for a,b in r.items() if not a.startswith('_')}));kette=s.zusammen(r,L,Z);v=RN.verschoben(vorher,dict(linie=kette[2],wegpunkte=wp),spitzen(vorher))
        if v:melde.append('%s: neue Lage nicht eingebaut, die Linie läge bei %s über 100 m neben der alten, obwohl sich dort keine Lage ändert, bleibt'%(r['name'],v[:2]));return False
        if verloren(L,kette[2],fest_):melde.append('%s: neue Lage nicht eingebaut, die Linie käme an einem anderen Wegpunkt nicht mehr vorbei, bleibt'%r['name']);return False
        if not s.aendern(r,kette,melde):return False
        r['wegpunkte']=wp
        return True
    # ---------- einsetzen ----------
    def zusammen(s,r,L,Z):
        """neue Kette, Abschnitte und Linie. Rückgabe Eintrag und die Menge der neuen Felder"""
        k=list(r['felder']);sek=[None]*len(k);ab=r['abschnitte']
        for x,a in enumerate(ab):
            for i in range(a['felder_von'],a['felder_bis']+1):
                if 0<=i<len(k):sek[i]=x
        for i in range(len(k)):
            if sek[i] is None:sek[i]=sek[i-1] if i else next((x for x in sek if x is not None),0)
        ke=[];se=[];li=[];st=0;von=0;neu=set();pn={g:None for g in PE.spruenge(r)}
        def anh(f,x,o=None):
            if ke and ke[-1]==f:return
            ke.append(f);se.append(x)
            if o in pn:pn[o]=f
        for i,j,P,fn,a,b,*art in Z:
            vorn,hinten='vorn' in art,'hinten' in art      # der Anfang oder das Ende der Route selbst liegt neu
            if vorn:mitte=[fn[0]]
            else:
                for o in range(von,a+1):anh(k[o],sek[o],o)
                mitte=[k[a]]
            for f in fn+([] if hinten else [k[b]]):
                if f==mitte[-1]:continue
                if f not in s.nb(mitte[-1]):mitte+=s.bfs(mitte[-1],f)[1:-1]
                mitte.append(f)
            for q,f in enumerate(mitte[0 if vorn else 1:None if hinten else -1] if len(mitte)>1 or vorn or hinten else []):
                x=sek[min(b,max(a,int(round(a+(b-a)*(q+1)/max(len(mitte)-1,1)))))];anh(f,x);neu.add(f)
            von=len(k) if hinten else b;li+=([] if vorn else L[st:i+1].round(1).tolist())+[[round(float(c),1) for c in p] for p in P[0 if vorn else 1:None if hinten else -1]];st=len(L) if hinten else j
        for o in range(von,len(k)):anh(k[o],sek[o],o)
        li+=L[st:].round(1).tolist();kk=[];ss=[];wo={}
        for f,x in zip(ke,se):      # keine Schleifen
            if f in wo:
                for g in kk[wo[f]+1:]:del wo[g]
                del kk[wo[f]+1:],ss[wo[f]+1:]
            else:wo[f]=len(kk);kk.append(f);ss.append(x)
        return kk,ss,li,neu&set(kk),pn
    def einsetzen(s,r,kk,ss,li,pn=None):
        ab=r['abschnitte'];lauf=[]
        for i,x in enumerate(ss):
            if lauf and lauf[-1][0]==x:lauf[-1][2]=i
            else:lauf.append([x,i,i])
        aus=[dict(ab[x],felder_von=a,felder_bis=b) for x,a,b in lauf];da={x for x,_,_ in lauf};aus+=[dict(a,felder_von=0,felder_bis=-1) for x,a in enumerate(ab) if x not in da and not a.get('abseilen')];js=[x for x,_,_ in lauf]+[x for x,a in enumerate(ab) if x not in da and not a.get('abseilen')]
        for p in r.get('pendel') or []:
            f=(pn or {}).get(p['glied'])
            if f is not None:p['glied']=kk.index(f)
        r.update(felder=[int(f) for f in kk],abschnitte=aus);L=np.array(li,float);h=np.r_[True,np.abs(np.diff(L,axis=0)).max(1)>.05];L=L[h];r['linie']=[[round(float(c),1) for c in p] for p in L]
        r['laenge_m']=int(np.linalg.norm(np.diff(L,axis=0),axis=1).sum())
        if r.get('wand') in s.kurz and r.get('linie_wand'):
            k=s.netz(s.kurz.index(r['wand']));g=k['g'];v,u=np.nonzero(g);d,i=cKDTree(np.stack([k['X'][g],k['Y'][g],k['Z'][g]],1)).query(L);r['linie_wand']=[[round(float(k['s0']+u[q]*k['ds']),1),round(float(k['Z'][v[q],u[q]]),1)] for q,e in zip(i,d) if e<2.5] or r['linie_wand']
    def angaben(s,r,a):
        """Abschnitt der Karte mit Festigkeit, Griffen, Gefahr und Haken aus der Recherche"""
        q=next((x for x in (s.R.get(r['id']) or {}).get('abschnitte') or [] if x['name']==a['name']),{});return dict({x:q.get(x) for x in ('fest','griffe','gefahr')},**{x:a.get(x) for x in ('name','baustein','fels','eis','haken','markant')})
    def aendern(s,r,neu_kette,melde):
        """setzt Kette und Linie ein, zählt die Routen je Feld und gibt den neuen Feldern den Wert ihres Abschnitts. False: passt nicht, alles bleibt"""
        F=s.F;kk,ss,li,neu,pn=neu_kette;ohne=lambda r_:{f for a in r_['abschnitte'] if not a.get('abseilen') for f in r_['felder'][a['felder_von']:a['felder_bis']+1]};alt=ohne(r);sich=copy.deepcopy({k:v for k,v in r.items() if not k.startswith('_')});s.einsetzen(r,kk,ss,li,pn);jetzt=ohne(r);weg=alt-jetzt;dazu=jetzt-alt
        betr=np.array(sorted(alt|jetzt));s.betr.setdefault(r['id'],set()).update(alt|jetzt);FS={k:v[betr].copy() for k,v in F.items()}
        def zurueck(g):
            for k,v in FS.items():F[k][betr]=v
            for x in list(r):
                if x not in sich:del r[x]
            r.update(sich);melde.append('%s: %s'%(r['name'],g));return False
        for f in weg:F['routen'][f]-=1
        for f in dazu:F['routen'][f]+=1
        ort={o['feld'] for o in s.orte if o['art']!='gipfel'}
        for f in weg:
            if F['routen'][f]==0:s.grund(f)
        for a in r['abschnitte']:
            if a.get('abseilen'):continue
            for f in r['felder'][a['felder_von']:a['felder_bis']+1]:
                if f not in dazu:continue
                af,ae=int(a['fels'] or 0),int(a['eis'] or 0);an=[q for q,_ in s.ueber(f,r)]
                if not(af or ae) or F['art'][f]==3 or (F['art'][f]!=2 and (max(af,ae)<3 or f in ort or F['h_lager'][f]==1 or (F['art'][f]==0 and (af<3 or an)))):continue
                if not an:s.setze(f,s.angaben(r,a),af,ae);continue
                nf=min(af,int(F['fels'][f])) if af and F['fels'][f] else int(F['fels'][f]) or af;ne=min(ae,int(F['eis'][f])) if ae and F['eis'][f] else int(F['eis'][f])
                if (nf,ne)!=(int(F['fels'][f]),int(F['eis'][f])):
                    al={k:F[k][f] for k in F};s.setze(f,s.angaben(r,a),nf,ne,haken=int(a.get('haken') or 0) or None)
                    if any(not s.hat_wert(q) for q in an):
                        for k in F:F[k][f]=al[k]
        s.haken_leicht(sorted(dazu));w=(int(r['wert_fels'] or 0),int(r['wert_eis'] or 0));m=s.maxwert(r)
        for sp,x in (('fels',0),('eis',1)):      # nirgends schwerer als ihr Grad, und die schwerste Stelle bleibt
            if m[x]>w[x] and s.r_wert.get(r['id'],m)[x]<=w[x]:
                for a in r['abschnitte']:
                    if a.get('abseilen'):continue
                    for f in r['felder'][a['felder_von']:a['felder_bis']+1]:
                        if F[sp][f]>w[x] and F['art'][f]==2:v=[int(F['fels'][f]),int(F['eis'][f])];v[x]=w[x];s.setze(f,dict(s.angaben(r,a),baustein=None,griffe=None,gefahr=None,fest=None),*v)
            if s.maxwert(r)[x]<w[x]:
                k=[(int(F['steil'][f]),f,a) for a in r['abschnitte'] if not a.get('abseilen') and int(a[sp] or 0)==w[x] for f in r['felder'][a['felder_von']:a['felder_bis']+1] if F['art'][f]==2 and all(int(q['wert_'+sp] or 0)>=w[x] for q,_ in s.ueber(f,r))]
                if k:_,f,a=max(k,key=lambda t:t[0]);v=[int(F['fels'][f]),int(F['eis'][f])];v[x]=w[x];s.setze(f,s.angaben(r,a),*v)
        if s.maxwert(r)!=s.r_wert.get(r['id'],w) and s.maxwert(r)!=w:return zurueck('schwerste Stelle wäre %s statt %s, bleibt'%(s.maxwert(r),w))
        z=[q['name'] for f in dazu for q,_ in s.ueber(f,r) if s.maxwert(q)!=s.r_wert.get(q['id'],s.maxwert(q))]
        if z:return zurueck('%s verlöre die schwerste Stelle, bleibt'%z[0])
        if any(F['art'][f]!=2 and f not in ort and F['h_lager'][f]!=1 for a in r['abschnitte'] if int(a['fels'] or 0)>=3 for f in r['felder'][a['felder_von']:a['felder_bis']+1] if f in dazu):return zurueck('liefe im schweren Abschnitt über einen Weg, bleibt')
        if any(q is not r and q['ziel']==r['ziel'] and q['felder'] and set(q['felder'])==set(r['felder']) for q in s.routen):return zurueck('hätte dieselben Felder wie eine andere Route, bleibt')
        return True
    # ---------- Haken und Pendel ----------
    def haken(s,melde):
        F=s.F;n=0
        for r in s.routen:
            q=s.R.get(r['id'])
            if not q or not r['felder']:continue
            for a in r['abschnitte']:
                b=next((x for x in q.get('abschnitte') or [] if x['name']==a['name']),None)
                if b is None or a.get('abseilen'):continue
                h=int(b.get('haken') or 0) if not isinstance(b.get('haken'),str) else 0;al=a.get('haken') or 0
                if h==al or h>4:continue
                a['haken']=h
                if int(a['fels'] or 0)<6:continue
                for f in r['felder'][a['felder_von']:a['felder_bis']+1]:
                    if F['fels'][f]<6 or F['art'][f]!=2:continue
                    hs=[int(x.get('haken') or 0) for _,x in s.ueber(f)];hs=[x for x in hs if 0<x<=4];v=min(hs) if hs else (1,1,2,3,4)[max(int(F['griffe'][f]),1)-1]
                    if int(F['baustein'][f]) in (13,15):v=min(v,2)
                    if F['haken'][f]!=v:F['haken'][f]=v;F['h_haken'][f]=1 if hs else 3;n+=1
        return n
    def pendel_hoehe(s,r,p,melde):
        """Von dem Pendel ist nur die Höhe bekannt (hoehe, dazu seite links oder rechts mit Blick zur Wand): Stand ist das steile Feld der Route in dieser Höhe, Ziel ein Feld bis 28 m daneben und etwas tiefer, von dort führt der kürzeste Weg zurück auf die Linie"""
        F=s.F;k=r['felder'];L=np.array([q[:3] for q in r['linie']],float);gl=s.alte_felder(L,r);sek={}
        for x,a in enumerate(r['abschnitte']):
            for i in range(a['felder_von'],a['felder_bis']+1):sek[i]=x
        kand=sorted((i for i in range(1,len(k)-2) if F['steil'][k[i]]>=PE.WAND_AB and F['art'][k[i]]==2 and i in sek and not r['abschnitte'][sek[i]].get('abseilen') and abs(float(F['z'][k[i]])-p['hoehe'])<90 and (gl==i).any()),key=lambda i:abs(float(F['z'][k[i]])-p['hoehe']))[:12];drin=set(k)
        for i in kand:
            f=k[i];dx,dy,dz=F['x']-F['x'][f],F['y']-F['y'][f],F['z'][f]-F['z'];hd=np.hypot(dx,dy);m=(hd>=8)&(hd<=28)&(dz>=2)&(dz<=16)&(F['steil']>=55)&(F['art']==2)
            if p.get('seite'):az=math.radians(float(F['richtung'][f]) if 'richtung' in F else 0);li=-dx*math.cos(az)-dy*math.sin(az);m&=(li if p['seite']=='links' else -li)>.5*hd      # links mit Blick zur Wand
            for q in sorted((int(q) for q in np.flatnonzero(m) if int(q) not in drin),key=lambda q:abs(hd[q]-15))[:5]:
                c=next((c for c in range(i+1,len(k)-1) if F['z'][k[c]]>F['z'][f]+15 and (gl==c).any() and c in sek),None)
                if c is None or c-i>14:continue
                w=s.kuerzest(np.array([F['x'][q],F['y'][q],F['z'][q]],float),L[int(np.flatnonzero(gl==c)[0])])
                if w is None or np.linalg.norm(np.diff(w[0],axis=0),axis=1).sum()>120:continue
                mitte=[q]
                for g in [int(x) for x in w[1][:,3]]+[k[c]]:
                    if g==mitte[-1]:continue
                    if g not in s.nb(mitte[-1]):mitte+=s.bfs(mitte[-1],g)[1:-1]
                    mitte.append(g)
                mitte=mitte[:-1]
                if len(set(mitte))<len(mitte) or set(mitte)&(set(k[:i+1])|set(k[c:])) or any(s.zu[g] or F['steil'][g]>max(95,F['steil'][f]+10) for g in mitte):continue
                ia,ic=int(np.flatnonzero(gl==i)[-1]),int(np.flatnonzero(gl==c)[0]);kk=k[:i+1]+mitte+k[c:];ss=[sek.get(j,sek[i]) for j in range(i+1)]+[sek[i]]*len(mitte)+[sek.get(j,sek[c]) for j in range(c,len(k))];alt=json.loads(json.dumps({a:b for a,b in r.items() if not a.startswith('_')}));FS={a:b.copy() for a,b in F.items()}
                if not s.aendern(r,(kk,ss,L[:ia+1].round(1).tolist()+w[0].round(1).tolist()+L[ic:].round(1).tolist(),set(mitte),{x['glied']:k[x['glied']] for x in r.get('pendel') or []}),[]):continue
                r['pendel']=sorted((r.get('pendel') or [])+[dict(glied=i,name=p.get('name'),seitlich_m=int(round(float(hd[q]))),tiefer_m=max(1,int(round(float(dz[q])))))],key=lambda x:x['glied'])
                if not PE.fehler(r,F):return True
                for a in F:F[a][:]=FS[a]
                r.pop('pendel',None);r.update(alt)
        melde.append('%s: Pendel %s nicht eingesetzt, kein Platz auf rund %d m'%(r['name'],p.get('name'),p['hoehe']));return False
    def pendel(s,melde):
        aus=[]
        for r in s.routen:
            for p in (s.R.get(r['id']) or {}).get('pendel') or []:
                if 'von' not in p:
                    if r['felder'] and r['id'] not in s.aus and not any(x.get('name')==p.get('name') for x in r.get('pendel') or []) and s.pendel_hoehe(r,p,melde):aus.append(r['id']);print('  Pendel',p.get('name'),'in',r['name'],flush=True)
                    continue
                if not r['felder'] or any(x.get('name')==p.get('name') for x in r.get('pendel') or []):continue
                W={w['name']:w for w in r['wegpunkte']};q={w['name']:w for w in s.R[r['id']]['wegpunkte']};L=np.array(r['linie'],float);gl=s.alte_felder(L,r);o=[]
                for n in (p['von'],p['nach']):
                    if n in W:o.append(np.array([W[n]['x'],W[n]['y'],W[n]['z']],float))
                    elif n in q:o.append(np.array([*s.lokal(q[n]['lat'],q[n]['lon']),q[n]['z']],float))
                if len(o)<2:melde.append('Pendel %s: Wegpunkt fehlt'%p.get('name'));continue
                a=int(np.linalg.norm(L-o[0],axis=1).argmin());b=a+int(np.linalg.norm(L[a:]-o[1],axis=1).argmin())
                while a>0 and gl[a]<0:a-=1
                while b<len(L)-1 and (gl[b]<0 or gl[b]==gl[a]):b+=1
                ga,gb=int(gl[a]),int(gl[b])
                if ga<0 or gb<=ga:melde.append('Pendel %s: Stand und Ziel im selben Feld'%p.get('name'));continue
                alt=copy.deepcopy({k:v for k,v in r.items() if not k.startswith('_')});sek=[None]*len(r['felder'])
                for x,t in enumerate(r['abschnitte']):
                    for i in range(t['felder_von'],t['felder_bis']+1):sek[i]=x
                fw=set(r['felder'][ga+1:gb]);kk=r['felder'][:ga+1]+r['felder'][gb:];ss=[x if x is not None else 0 for x in sek[:ga+1]+sek[gb:]];s_=[x for x in r.get('pendel') or []];pn={x['glied']:r['felder'][x['glied']] for x in s_};s.einsetzen(r,kk,ss,L[:a+1].tolist()+L[b:].tolist(),pn);r['pendel']=sorted(s_+[dict(glied=ga,name=p.get('name'),seitlich_m=p['seitlich_m'],tiefer_m=p['tiefer_m'])],key=lambda x:x['glied'])
                fe=PE.fehler(r,s.F)
                if fe or s.maxwert(r)!=s.r_wert[r['id']]:r.pop('pendel',None);r.update(alt);melde.append('Pendel nicht eingesetzt: '+'; '.join(fe or ['schwerste Stelle ginge verloren']));continue
                for f in fw:
                    s.F['routen'][f]-=1
                    if s.F['routen'][f]==0:s.grund(f)
                aus.append(r['id']);print('  Pendel',p.get('name'),'in',r['name'],flush=True)
        return aus
    def raus(s,Z):
        """schreibt routen.json und, wenn sich Werte ändern, die Felder"""
        import packung as PK
        O=s.O;F=s.F;sp=[];von=0;bl=[]
        def ab(n,d):d=d.encode() if isinstance(d,str) else d;open(O+n+'.neu','wb').write(d);os.replace(O+n+'.neu',O+n)
        if any((F[k]!=s.D.F[k]).any() for k in F):
            for c in s.D.fj['spalten']:b=F[c['name']].astype('<'+c['typ']).tobytes();sp.append(dict(name=c['name'],typ=c['typ'],von=von));bl.append(b);von+=len(b)
            ab('felder.mmf',PK.felder_packen(b''.join(bl),sp,s.n));ab('felder.json',json.dumps(dict(s.D.fj,n=s.n,spalten=sp),ensure_ascii=False))
        ab('routen.json',json.dumps([{k:([{a:b for a,b in w.items() if a!='_nm'} for w in v] if k=='wegpunkte' else v) for k,v in r.items() if not k.startswith('_')} for r in s.routen],ensure_ascii=False))
        if getattr(s,'kfg_neu',False) and s.datei:
            K=json.load(open(s.datei,encoding='utf8'));[K.setdefault(k,{}).update(s.kfg.get(k,{})) for k in ('leichteste_frei','leichteste_frei_grund')];json.dump(K,open(s.datei,'w',encoding='utf8'),ensure_ascii=False,indent=1)
def lauf(ordner,Z,suchen=False,probe=False,nur=None,merk=None,basis=None):
    O=os.path.join(os.path.abspath(Z),ordner)+'/';J=RN.bau_recherche(ordner);aus=set();vorher=None
    for runde in range(6):
        s=Karte(O,J);s.aus=aus;s.betr={};melde=[];s.r_wert={r['id']:s.maxwert(r) for r in s.routen if r['felder']};z=s.zaehle();s.F['routen']=z.astype(s.F['routen'].dtype);F0={k:v.copy() for k,v in s.F.items()}
        if vorher is None:vorher=set(s.pruefe([],set())) if not suchen else set()
        gef=[];ge=[];um=[]
        if not suchen:
            if basis:
                b=None if basis=='karte' else json.load(open(basis)).get(ordner,{})
                for r in s.routen:
                    if r['id'] not in aus and s.umlegen(r,b,melde):um.append(r['id'])
                ge+=um
        for r in s.routen:
            if r['id'] in aus or (nur and nur.lower() not in (r['name']+r['id']).lower()):continue
            L,q=s.zacken(r)
            if not q:continue
            gef.append(dict(id=r['id'],name=r['name'],z=[dict(ort=L[i+int(np.argmax(np.linalg.norm(L[i:j+1]-(L[i]+L[j])/2,axis=1)))].round().astype(int).tolist(),alt=round(lo),neu=round(ln),ab=round(t)) for i,j,_,_,_,_,lo,ln,t in q],alt=r['linie']))
            if suchen:continue
            if s.aendern(r,s.zusammen(r,L,q),melde):ge.append(r['id']);gef[-1]['neu']=r['linie'];gef[-1]['gut']=1
        pe=[]
        if not suchen:pe=s.pendel(melde);ge+=pe
        if runde==0:erst=gef
        if suchen:break
        n=s.haken(melde);we=np.zeros(s.n,bool)
        for k in s.F:
            if k!='routen':we|=s.F[k]!=F0[k]
        waende={int(w)-1 for w in np.unique(s.F['wand'][we]) if w}
        t1=time.time();s.sperren(waende,melde);t2=time.time();Fe=[f for f in s.pruefe([],waende) if f not in vorher];leicht=[(m[5:m.rindex(': Wert')],int(m.split('Wert ')[1].split()[0]),int(m.split('statt ')[1].split(',')[0])) for m in melde if m.startswith('Wand ') and ': Wert' in m];Fe+=['Wand %s würde leichter: %d statt %d'%x for x in leicht];print('   Wände',len(waende),'sperren %.0f s, prüfen %.0f s'%(t2-t1,time.time()-t2),flush=True)
        if not Fe:break
        print('Runde',runde+1,len(Fe),'Fehler:',*Fe[:5],sep='\n   ',flush=True);nochmal=set()      # Routen, die zum Fehler gehören, behalten ihre alte Linie
        for f in Fe:
            if 'würde leichter' in f:      # eine Route mit leichterem Abschnitt liefe jetzt durch die Wand und machte sie leichter: diese Routen behalten ihre alte Linie
                nm,_,soll=next(x for x in leicht if f=='Wand %s würde leichter: %d statt %d'%x)
                for r in s.routen:
                    if r['id'] in ge and any(we[q] and s.F['wand'][q]>0 and s.F['fels'][q]<soll and WI.wandname(s.D,int(s.F['wand'][q])-1)==nm for q in r['felder']):nochmal.add(r['id'])
                if nochmal:continue
            num={int(x) for x in __import__('re').findall(r'\d+',f.split('Feld',1)[-1])} if 'Feld' in f else set()
            for r in s.routen:
                if r['id'] in ge and r['id'] not in aus and (r['name'] in f or num&(set(r['felder'])|s.betr.get(r['id'],set())) or ('Wand' in f and any(WI.wandname(s.D,int(w)-1) in f for w in np.unique(s.F['wand'][r['felder']]) if w))):nochmal.add(r['id'])
        if not nochmal or runde==4:print('NEIN, die Karte bleibt, wie sie ist');return 1,erst
        aus|=nochmal
    v=sum(len(g['z']) for g in erst);print('%s: Zacken %d in %d Routen gefunden'%(ordner,v,len(erst)),end='')
    if suchen:
        print()
        for g in gef:print('  %-40s'%g['name'][:40],[(q['ort'],q['alt'],q['neu'],q['ab']) for q in g['z']])
    else:
        print(', berichtigt %d in %d Routen, Haken auf %d Feldern, Pendel %d, Routen mit neuer Lage %d, Felder mit anderem Wert %d, alte Linie behalten %d'%(sum(len(g['z']) for g in gef if g.get('gut')),sum(1 for g in gef if g.get('gut')),n,len(pe),len(um),int(we.sum()),len(erst)-sum(1 for g in gef if g.get('gut'))));[print('  ',m) for m in melde]
        if not probe:
            s.raus(Z);f=s.O+'recherche_stand.json'
            if os.path.exists(f):      # was jetzt eingebaut ist
                st=json.load(open(f));ro={r['id']:r for D in J['roh'] for r in D['routen']};fertig={r['id'] for r in s.routen}-set(aus);nein={m.split(':')[0] for m in melde if 'bleibt' in m}
                for r in s.routen:
                    if r['id'] in fertig and r['id'] in ro and r['id'] in st and r['name'] not in nein:st[r['id']]=RN.kennzahlen(ro[r['id']])
                json.dump(st,open(f,'w'),ensure_ascii=False,indent=0,sort_keys=True)
    if merk:json.dump(erst if suchen else gef,open(merk,'w'),ensure_ascii=False)
    return 0,gef
if __name__=='__main__':
    a=sys.argv[1:]
    if a[:1]==['basis']:      # Lagen aller Routen festhalten, bevor jemand die Recherche ändert: routen_glatt.py basis DATEI ORDNER ...
        B=json.load(open(a[1])) if os.path.exists(a[1]) else {}
        for o in a[2:]:
            try:B[o]={r['id']:[[p['lat'],p['lon'],p['z']] for p in r['wegpunkte']] for D in RN.bau_recherche(o)['R'] for r in D['routen']}
            except Exception as e:print(o,str(e)[-200:])
        json.dump(B,open(a[1],'w'));print(len(B),'Karten');sys.exit()
    if not a:raise SystemExit(__doc__)
    o=a.pop(0);opt={q.split('=')[0]:(q.split('=',1)+[None])[1] for q in a if q.split('=')[0] in ('suchen','probe','nur','bild','lagen')};a=[q for q in a if q.split('=')[0] not in opt]
    sys.exit(lauf(o,a[0] if a else os.path.join(H,'..','..','mountain-master-maps'),'suchen' in opt,'probe' in opt,opt.get('nur'),opt.get('bild'),opt.get('lagen'))[0])

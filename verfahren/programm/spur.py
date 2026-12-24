"""Eine Route aus ihren Wegpunkten in Felder übersetzen (Auftrag G8). klettergarten.py ruft es auf, wenn unter linien in der Konfig Angaben statt Streifen stehen:
  {"wand": Kurzname des Netzes, "bei": [[x, y], ...], "von": 0, "bis": 1, "hoehen": [...]}   oder   {"hang": 1, "bei": [...]}"""
import numpy as np
def spur(s,W,r,L,nb,kurz):
    """bei: Lage der Wegpunkte in Metern vom Nullpunkt, ohne bei gelten die Punkte der Recherche (versatz verschiebt sie). Im Netz zählt die Höhe im Verhältnis zur ganzen Route:
    von und bis sagen, welchen Teil der Wandhöhe sie nimmt, hoehen legt sie je Wegpunkt fest, spalten begrenzt sie auf Meter von bis entlang der Wand).
    Rückgabe: Felder, Abschnitt je Feld, Punkte (Netz, Stelle, x, y, z, Abschnitt, Wegpunkt als Kommazahl)"""
    F=s.F;WP=r['wegpunkte'];n=len(WP);AB=r['abschnitte'];a=s.aff;n0=np.array(W['nullpunkt'],float);t=np.linspace(0,1,n)
    if L.get('bei'):b=np.array(L['bei'],float);q=np.linspace(0,1,len(b));xy=np.stack([np.interp(t,q,b[:,k]) for k in (0,1)],1)+n0
    else:xy=np.array([s.T.transform(p['lon'],p['lat']) for p in WP])+np.array(L.get('versatz',[0,0]),float)
    absch=lambda q:min(int(q/(n-1)*len(AB)+1e-6),len(AB)-1);roh=[];wand=bool(L.get('wand'))
    ha=n-1-L.get('hang_ab',0) if wand else n-1      # die letzten hang_ab Wegstücke laufen oben über das Gelände weiter
    hb=L.get('hang_bis',0) if wand else n-1      # so viele Wegstücke laufen erst über das Gelände
    if wand:
        wi=next(i for i,w in enumerate(s.W) if w['kurz']==L['wand']);w=s.W[wi];g=w['g'];nu=w['nu'];un=np.argmax(g,0);ob=g.shape[0]-1-np.argmax(g[::-1],0);zz=np.array([p['z'] for p in WP],float);iu=np.arange(nu);q=[]
        fr=np.array(L['hoehen'],float) if L.get('hoehen') else L.get('von',0.)+(zz-zz.min())/max(zz.max()-zz.min(),1)*(L.get('bis',1.)-L.get('von',0.))
        for k in range(n):
            v=np.round(un+(ob-un)*np.clip(fr[k],0,1)).astype(int);px=((xy[k,0]-a[2])/a[0]-.5)*s.res;py=((xy[k,1]-a[5])/a[4]-.5)*s.res;e_=np.hypot(w['X'][v,iu]-px,w['Y'][v,iu]-py);sm=w['sm'][0];e_=np.where((sm>=L['spalten'][0])&(sm<=L['spalten'][1]),e_,1e6) if L.get('spalten') else e_;u=int(np.nanargmin(e_));q.append((int(v[u]),u,float(fr[k])))
        for k in range(hb,ha):
            du=q[k+1][1]-q[k][1]
            if w['zu']:du=(du+nu//2)%nu-nu//2
            m=max(abs(du),abs(q[k+1][0]-q[k][0]),1)
            for i in range(m+(k==ha-1)):
                f_=i/m;u=int(round(q[k][1]+du*f_));u=u%nu if w['zu'] else min(max(u,0),nu-1);v=int(round(un[u]+(ob[u]-un[u])*np.clip(q[k][2]+(q[k+1][2]-q[k][2])*f_,0,1)))
                if g[v,u]:roh.append((wi,(v,u),float(w['X'][v,u]),float(w['Y'][v,u]),float(w['Z'][v,u]),absch(k+f_),k+f_,int(w['lab'][v,u]+w['off'])))
    vor=[];nach=[]
    for vor_,k_ in ((vor,range(hb)),(nach,range(ha,n-1))):
        for k in k_:      # umweg: Zwischenpunkte eines Wegstücks im Gelände
            zug=[xy[k]]+[np.array(p_,float)+n0 for p_ in L.get('umweg',{}).get(str(k),[])]+[xy[k+1]];le=np.r_[0,np.cumsum([float(np.hypot(*(b_-a_))) for a_,b_ in zip(zug,zug[1:])])];m=max(1,int(le[-1]/s.res))
            for i in range(m+(k==n-2)):
                p=[np.interp(i/m*le[-1],le,[q_[c_] for q_ in zug]) for c_ in (0,1)];x=((p[0]-a[2])/a[0]-.5)*s.res;y=((p[1]-a[5])/a[4]-.5)*s.res;vor_.append((-1,None,x,y,float(s.zbei([x],[y])[0]),absch(k+i/m),k+i/m,int(s.feld_bei(int(round(y/s.res)),int(round(x/s.res))))))
    if L.get('weiter') and roh:      # nach dem Ende im Netz noch ein Stück über das Gelände, gehört zum letzten Abschnitt
        zug=[np.array([(roh[-1][2]/s.res+.5)*a[0]+a[2],(roh[-1][3]/s.res+.5)*a[4]+a[5]])]+[np.array(p_,float)+n0 for p_ in L['weiter']]
        for a_,b_ in zip(zug,zug[1:]):
            m=max(1,int(np.hypot(*(b_-a_))/s.res))
            for i in range(1,m+1):p=a_+(b_-a_)*i/m;x=((p[0]-a[2])/a[0]-.5)*s.res;y=((p[1]-a[5])/a[4]-.5)*s.res;nach.append((-1,None,x,y,float(s.zbei([x],[y])[0]),len(AB)-1,float(n-1),int(s.feld_bei(int(round(y/s.res)),int(round(x/s.res))))))
    roh=vor+roh+nach;k2=[];ai=[]
    def dazu(f,j):
        if f in k2:k=k2.index(f)+1;del k2[k:],ai[k:]      # eine Schleife fällt weg
        else:k2.append(f);ai.append(j)
    for q in roh:
        f,j=q[7],q[5]
        if f<0 or (k2 and f==k2[-1]) or (q[0]<0 and F['wand'][f]):continue
        if k2 and f not in k2 and f not in nb.get(k2[-1],()):
            z=kurz(k2[-1],f,lambda y:(hb>0 or ha<n-1 or L.get('weiter')) and wand or bool(F['wand'][y])==wand)
            if z is None:print('   ',r['name'],'keine Verbindung',k2[-1],f,flush=True);continue
            for y in z[1:-1]:dazu(y,j)
        dazu(f,j)
    if len(AB)<=len(k2):      # jeder Abschnitt bekommt mindestens ein Feld
        for j in range(len(AB)):
            if j in ai:continue
            c=[i for i in range(len(k2)) if ai.count(ai[i])>1 and ((ai[i]>j and (i==0 or ai[i-1]<j)) or (ai[i]<j and (i==len(k2)-1 or ai[i+1]>j)))]
            if c:ai[c[0]]=j
    if L.get('fuss_dazu'):      # das Feld, in dem die Abseilstelle unten ankommt, gehört zur Abseilstelle (es enthält die Wand darüber)
        for i in range(1,len(ai)):
            if ai[i]>ai[i-1] and AB[ai[i]].get('abseilen') and ai.count(ai[i-1])>1:ai[i-1]=ai[i];break
    return [int(f) for f in k2],[int(j) for j in np.maximum.accumulate(ai)],[q[:7] for i,q in enumerate(roh) if q[0]<0 or i%3==0 or i==len(roh)-1]
def werte(D,K,ein,setz):
    """Welcher Abschnitt den Wert eines Felds bestimmt: der leichteste, aber jede Route behält ihre schwerste Stelle. Nehmen leichtere Routen dasselbe Feld, bekommt ein Feld, das keine leichtere braucht, den Wert"""
    wahl={}
    for f,L in setz.items():L.sort(key=lambda q:(q[0],q[1]));wahl[f]=L[0]
    for r in sorted(D['routen'],key=lambda r:r['wert_fels'] or 0):
        if r['id'] not in ein or not isinstance(K['linien'][r['id']],dict):continue
        k2=ein[r['id']][1];mein={f:q for f in k2 for q in setz.get(f,[]) if q[3] is r}
        if not mein or max(wahl[f][0] for f in mein)>=r['wert_fels']:continue
        kand=[(abs(mein[f][0]-r['wert_fels']),i,f) for i,f in enumerate(k2) if f in mein and all(q[3]['wert_fels']>=r['wert_fels'] for q in setz[f])]
        if not kand:print('   ',r['name'],'hat kein eigenes Feld für seine schwerste Stelle',flush=True);continue
        wahl[min(kand)[2]]=(r['wert_fels'],r['wert_fels'],max(range(len(r['abschnitte'])),key=lambda j:r['abschnitte'][j]['fels']),r)
    return wahl
def ausgabe(s,r,k2,ai,pts):
    """Linie, Linie in der Wand, Abschnitte und die Stelle jedes Wegpunkts auf der Linie"""
    AB=r['abschnitte'];li=[[round(q[2],1),round(q[3],1),round(q[4],1)] for q in pts];wn=next((q[0] for q in pts if q[0]>=0),-1);w=s.W[wn] if wn>=0 else None;lw=[[round(float(w['sm'][q[1]]),1) if q[1] else None,li[i][2]] for i,q in enumerate(pts)] if w is not None else [];ab=[]
    if lw:
        s0=next(q[0] for q in lw if q[0] is not None)
        for q in lw:
            if q[0] is None:q[0]=s0
            s0=q[0]
    for j,a in enumerate(AB):
        ix=[i for i,x in enumerate(ai) if x==j];o=[i for i,q in enumerate(pts) if q[5]==j] or [len(pts)-1];e=dict(name=a['name'],von=round(li[o[0]][2]),bis=round(li[o[-1]][2]),baustein=a['baustein'],fels=a['fels'],eis=0,haken=a.get('haken') or 0,markant=a.get('markant',False),felder_von=ix[0] if ix else 0,felder_bis=ix[-1] if ix else -1)
        if a.get('abseilen'):e.update(abseilen=True,hoehe_m=round(abs(li[o[-1]][2]-li[o[0]][2])),unten=li[o[0]],oben=li[o[-1]])
        ab.append(e)
    n=len(r['wegpunkte']);ii=[int(np.argmin([abs(q[6]-k) for q in pts])) for k in range(n)];ii[0]=0;ii[-1]=len(li)-1;return w,li,lw,ab,ii

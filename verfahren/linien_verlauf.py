"""Verlauf einer Wandroute berichtigen, die auf der Karte schnurgerade ist (KARTEN-S 3, 31.12.2026). Kein Neubau, Felder und Nummern bleiben.
    python3 verfahren/linien_verlauf.py ORDNER [--projekt DIR] [--probe] [--nur TEXT] [--bild DIR]
Die Verläufe stehen in verfahren/verlauf/*.txt, je Zeile:   KENNUNG | sicher oder geschätzt | Grundlage | Punkte      oder   KENNUNG | gerade | Grund   oder   KENNUNG | unbekannt | was fehlt
Ein Punkt ist  Höhe:Seite  in m, von vorn gesehen rechts positiv, gemessen von der bisherigen Linie auf dieser Höhe, oder  Höhe@KENNUNG  (auf der Linie einer anderen Route), wahlweise mit  =Name  eines Wegpunkts, der dort liegt.
Höhe/Karte:Seite  legt den Punkt auf der Karte auf die zweite Höhe (für ein Band, das dort etwas tiefer liegt). Höhe!Spalte  legt ihn fest auf diese Stelle im Wandnetz. Zwei Punkte auf fast gleicher Höhe sind ein Quergang. Vor dem ersten und nach dem letzten Punkt bleibt die Linie, wie sie war. Steht beim ersten Punkt  fuß:Seite , rückt der Einstieg am Wandfuß mit, beim letzten  ende:Seite  der Ausstieg.
'pendel VON>NACH' am Ende der Punkte (Höhen) trägt ein Hinüberpendeln ein. Abschnitte, Werte, Haken, Wegpunkte, Orte und Lager wandern mit, die Gefahren der Felder bleiben."""
import sys,os,json,re,glob,math,collections,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import routen_nachtragen as RN,karten_eichen as KE,pendel as PE,stellen as ST,stellen_lesen as SL
T=KE.T;GEF=('serac','stein','gefahr_serac','gefahr_stein','gefahr_law','law_1','law_2','law_3','law_4')
def lesen():
    D={}
    for f in sorted(glob.glob(os.path.join(H,'verlauf','*.txt'))):
        o=None;af='KARTEN-S 4' if '_s4_' in f else 'KARTEN-S 3'
        for l in open(f,encoding='utf8'):
            l=l.strip()
            if l.startswith('## '):o=l[3:].strip();D.setdefault(o,{});continue
            if not l or l[0]=='#':continue
            t=[x.strip() for x in l.split(' | ')];assert t[0] not in D[o],t[0];D[o][t[0]]=dict(art=t[1],grund=t[2],punkte=t[3] if len(t)>3 else '',auftrag=af)
    return D
def punkte(t):
    aus=[];pe=[]
    if ' pendel ' in t:t,p=t.split(' pendel ');pe=[tuple(float(x) for x in q.split('>')) for q in p.split()]
    for x in re.findall(r'(fuß|ende|[\d./]+)([:@!])([^\s=]+)(?:="([^"]+)")?',t):aus.append(x)
    return aus,pe
def abweichung(w):
    w=[q for q in w if q and q[0] is not None]
    if len(w)<3:return 0
    (u0,z0),(u1,z1)=w[0][:2],w[-1][:2];L=math.hypot(u1-u0,z1-z0) or 1;return round(max(abs((q[0]-u0)*(z1-z0)-(q[1]-z0)*(u1-u0))/L for q in w))
def alte_seite(w):
    """seitliche Lage der bisherigen Linie auf einer Höhe"""
    A=np.array([q[:2] for q in w],float);z=np.maximum.accumulate(A[:,1]);return lambda h:float(np.interp(h,z,A[:,0]))
def eine(S,r,v,melde,alle):
    """neue Felderkette einer Route"""
    F=S.F;wi=S.kurz.index(r['wand']);nz=S.netz(wi);fe=nz['feld'];s_=alte_seite(r['linie_wand']);pk,pe=punkte(v['punkte']);P=[];name={}
    zw=[q[1] for q in r['linie_wand']];z0,z1=min(zw),max(zw)
    zu_u=lambda s:min(max(int(round((s-nz['s0'])/nz['ds'])),0),nz['nu']-1);zu_v=lambda z:min(max(int(round((z-nz['h0'])/nz['dh'])),0),nz['nv']-1)
    fuss=False;m=np.flatnonzero(F['wand']==wi+1);a_=F['richtung'][m].astype(float);ok=a_!=255;a_=a_[ok]*np.pi/90;nx,ny=np.sin(a_).sum(),np.cos(a_).sum();g_=nz['g']&(np.abs(np.gradient(np.nan_to_num(nz['X'].astype(float)),axis=1))<20);dx=float(np.median(np.gradient(np.nan_to_num(nz['X'].astype(float)),axis=1)[g_]));dy=-float(np.median(np.gradient(np.nan_to_num(nz['Y'].astype(float)),axis=1)[g_]));vz=1. if dx*-ny+dy*nx>0 else -1.      # rechts von vorn gesehen ist im Wandnetz plus oder minus
    for h,a,w,n in pk:
        if h=='ende':continue
        if h=='fuß':
            s=s_(z0)+vz*float(w) if a==':' else float(w) if a=='!' else alte_seite(alle[w]['linie_wand'])(z0);u=zu_u(s);g=np.flatnonzero(nz['g'][:,u]);zf=nz['h0']+g*nz['dh'];zz=float(zf[np.argmin(np.abs(zf-z0))]);fuss=True;P.append((s,zz,zz))
            continue
        z,zr=[float(x) for x in(h.split('/')*2)[:2]] if '/' in h else (float(h),)*2;s=s_(z)+vz*float(w) if a==':' else float(w) if a=='!' else alte_seite(alle[w]['linie_wand'])(z);P.append((s,z,zr))
        if n:name[n]=len(P)-1
    if pk and pk[-1][0]=='ende':      # der Ausstieg am Rand rückt mit
        s=s_(z1)+vz*float(pk[-1][2]);g=np.flatnonzero(nz['g'][:,zu_u(s)]);zf=nz['h0']+g*nz['dh'];zz=float(zf[np.argmin(np.abs(zf-z1))]);P.append((s,max(zz,P[-1][1]+1),max(zz,P[-1][1]+1)))
    if not fuss:P=[(s_(z0),z0,z0)]*(P[0][1]>z0)+P;name={n:i+(len(P)-len(pk)) for n,i in name.items()}
    if P[-1][1]<z1 and pk[-1][0]!='ende':P.append((s_(z1),z1,z1))
    for h,a,w,n in pk:
        if a=='@' and alle[w]['wand']!=r['wand']:raise ValueError('%s: %s liegt an einer anderen Wand'%(r['name'],w))
    # Stützpunkte: zwischen den Punkten folgt die Linie der alten, um den Abstand versetzt
    L=[]
    for i,((a,za,ra),(b,zb,rb)) in enumerate(zip(P,P[1:])):
        n=max(int(math.hypot(b-a,zb-za)/2),1);da,db=a-s_(za),b-s_(zb)
        for q in range(n+(i==len(P)-2)):t=q/n;z=za+(zb-za)*t;L.append((s_(z)+da+(db-da)*t,z,i+t,ra+(rb-ra)*t))
    g=nz['g']&(fe>=0);Z=[]
    for s,z,t,zr in L:
        u,w=zu_u(s),zu_v(zr)
        if not g[w,u]:
            R=10;a,b=max(w-R,0),max(u-R,0);c=np.argwhere(g[a:w+R+1,b:u+R+1])
            if not len(c):continue
            q=c[np.argmin((c[:,0]+a-w)**2+(c[:,1]+b-u)**2)];w,u=int(q[0]+a),int(q[1]+b)
        if not Z or Z[-1][:2]!=(w,u):Z.append((w,u,z,t))
    # Schleifen heraus: ein Feld kommt nur einmal vor
    ke=[];wo=[]
    for i,(w,u,z,t) in enumerate(Z):
        f=int(fe[w,u])
        if f in ke:
            j=ke.index(f);ke=ke[:j+1];wo=wo[:j+1];wo[j].append(i)
        else:ke.append(f);wo.append([i])
    # Lücken an den Ecken schließen
    k2=[ke[0]];w2=[wo[0]];tm=[]
    for f,w in zip(ke[1:],wo[1:]):
        a=k2[-1]
        if f not in S.nb(a):
            q=[a];V={a:None};erl=set(ke)-{f}
            while q and f not in V:
                x=q.pop(0)
                for y in sorted(S.nb(x)):
                    if y not in V and (y==f or y not in erl and F['wand'][y]==wi+1 and len(q)<400):V[y]=x;q.append(y)
            if f not in V:raise ValueError('%s: keine Verbindung %d zu %d'%(r['name'],a,f))
            p=[V[f]]
            while p[-1]!=a:p.append(V[p[-1]])
            for y in p[::-1][1:]:k2.append(y);w2.append(w[:1])
        k2.append(f);w2.append(w)
    ke,wo=k2,w2
    return dict(kette=ke,wo=wo,Z=Z,P=P,nz=nz,name=name,pendel=pe,s=s_,wi=wi,fuss=fuss,z=(z0,z1),vz=vz,ende=pk[-1][0]=='ende')
def lauf(o,projekt,probe=False,nur=None,bild=None):
    V={k:v for k,v in lesen().get(o,{}).items() if v['art'] not in('gerade','unklar','unbekannt') and (not nur or nur in k)};d=os.path.join(os.path.abspath(projekt),o)+'/'
    if not V:print(o,'nichts zu tun');return 0
    try:J=RN.bau_recherche(o)
    except SystemExit:J=None
    S=RN.Karte(None,d,J or {'K':{}});F=S.F;F0={k:v.copy() for k,v in F.items()};alle={r['id']:json.loads(json.dumps({k:v for k,v in r.items() if k[0]!='_'})) for r in S.routen};vor={r['id'] for r in S.routen if r.get('felder') and not S.hat_wert(r)};altf=S.pruefe([],set());melde=[];ber=[];fest_orte=json.load(open(d+'orte.json',encoding='utf8'))
    gef=S.gefahr;S.gefahr=lambda *a:None;O=S.orte;baen=ST.baender(S)[0] if 'band' in F else None;bewegt=False;alt_lager={}
    X=lambda f:np.array([F['x'][f],F['y'][f],F['z'][f]],float)
    for i,v in V.items():
        r=next(x for x in S.routen if x['id']==i);t=' Nachtrag 31.12.2026 (%s): Verlauf berichtigt'%v.get('auftrag','KARTEN-S 3')
        if t in (r.get('offen') or ''):print('  schon berichtigt',i);continue
        if v['punkte'].startswith('kette '):      # Stück ohne Wandnetz: die Felder stehen fest, das letzte liegt schon auf der Route
            q=v['punkte'].split();dm=int(q[1]);ke=[int(x) for x in q[2:]];k=r['felder'];a1=k.index(ke[-1]);alt=k[:a1+1]
            if any(b not in S.nb(a) for a,b in zip(ke,ke[1:])) or set(ke[:-1])&set(k[a1:]):raise ValueError(r['name']+': die Felder hängen nicht zusammen')
            sek=[next((n for n,b in enumerate(r['abschnitte']) if b['felder_von']<=x<=b['felder_bis']),-1) for x in range(a1+1)];ns=[min(max(next((n for n,b in enumerate(r['abschnitte']) if F['z'][f]<=b['bis']),0),sek[0]),sek[-1]) for f in ke];ns[-1]=sek[-1]
            for x in range(1,len(ns)):ns[x]=max(ns[x],ns[x-1])
            vs=[];wv={c:F[c].copy() for c in F};lw0=[list(x) for x in r['linie_wand']];w0=r['wand']
            for wn,wp in enumerate(r['wegpunkte'][:-1]):
                if wn and not F['z'][ke[0]]<wp['z']<F['z'][ke[-1]]:continue
                f=ke[0] if wn==0 else min(ke,key=lambda f:abs(float(F['z'][f])-wp['z']));y=X(f);lo,la=S.T.transform(S.K['ursprung'][0]+y[0],S.K['ursprung'][1]-y[1],direction='INVERSE');vs.append(dict(name=wp['name'],z=wp['z'],x=round(y[0],1),y=round(y[1],1),lat=round(la,6),lon=round(lo,6)))
            KE.verlegen(S,r,dict(alt=alt,felder=ke,abschnitte=ns,verschoben=vs,stelle='Verlauf',hinweis=t.strip()+', '+v['grund'][:1].lower()+v['grund'][1:]+' Richtung nach der Quelle, Meter geschätzt.'),melde)
            for f in set(ke)-set(alt):
                if S.ueber(f,r):
                    for c in wv:
                        if c!='routen':F[c][f]=wv[c][f]
            r['wand'],r['linie_wand']=w0,lw0;alle[i]=json.loads(json.dumps({k:v for k,v in r.items() if k[0]!='_'}));ber.append(dict(id=i,name=r['name'],wichtig=r.get('wichtig'),vorher=0,nachher=dm,art=v['art'],grund=v['grund'],felder=(len(alt),len(ke)),alt=[],neu=[],wand=None,vz=1));continue
        E=eine(S,r,v,melde,alle);k=r['felder'];nz=E['nz'];ke=E['kette'];wi=E['wi']
        A=[n for n,f in enumerate(k) if F['wand'][f]==wi+1]
        a0,a1=A[0],A[-1]      # das Stück in der Wand
        if not E['fuss']:
            while ke[0]!=k[a0] and ke[0] in k[a0:a1]:a0=k.index(ke[0])
        if ke[-1] in k:a1=k.index(ke[-1])
        if a1+1<len(k):E['ende']=False      # über der Wand geht es weiter, dort bleibt das Ende
        rest=set(k[:a0])|set(k[a1+1:])
        while len(ke)>2 and ke[0] in rest:ke.pop(0);E['wo'].pop(0)
        while len(ke)>2 and ke[-1] in rest:ke.pop();E['wo'].pop()
        vorn=hinten=[]      # Zustieg zum neuen Einstieg oder Anschluss oben, über die leichtesten Felder
        sp=PE.spruenge(r)
        if a0 and ke[0] not in S.nb(k[a0-1]) and a0-1 not in sp:vorn=[int(f) for f in S.gelweg(k[a0-1],ke[0])[1:-1]]
        if a1+1<len(k) and ke[-1] not in S.nb(k[a1+1]) and a1 not in sp:hinten=[int(f) for f in S.gelweg(ke[-1],k[a1+1])[1:-1]]
        if set(vorn+hinten)&(rest|set(ke)) or len(vorn)+len(hinten)>8 or len(set(vorn+hinten))<len(vorn+hinten):raise ValueError('%s: Anschluss fehlt %s %s'%(r['name'],vorn,hinten))
        if set(ke)&rest:raise ValueError(r['name']+': kreuzt den Rest der Route')
        sek=[next((n for n,b in enumerate(r['abschnitte']) if b['felder_von']<=q<=b['felder_bis']),-1) for q in range(len(k))];s0,s1=sek[a0],sek[a1]
        ab=[n for n in range(s0,s1+1)];hz=[float(np.median([E['Z'][q][2] for q in w])) for w in E['wo']];ns=[];x=s0
        for f,z in zip(ke,hz):
            while x<s1 and z>r['abschnitte'][x]['bis']+1:x+=1
            ns.append(x)
        for n in ab:      # jeder Abschnitt behält mindestens ein Feld
            if n not in ns and any(y==n for y in sek[a0:a1+1]):
                m=[q for q,y in enumerate(ns) if ns.count(y)>1 and (q==0 or ns[q-1]<=n) and (q==len(ns)-1 or ns[q+1]>=n)]
                if m:ns[min(m,key=lambda q:abs(hz[q]-(r['abschnitte'][n]['von']+r['abschnitte'][n]['bis'])/2))]=n
        ns=[sek[a0-1]]*len(vorn)+ns+[sek[a1+1] if a1+1<len(k) else -1]*len(hinten);ke=vorn+ke+hinten;E['wo']=[[]]*len(vorn)+E['wo']+[[]]*len(hinten)
        alt=k[a0:a1+1];vs=[];LA=np.array(r['linie_wand'],float);al_=np.array([X(f) for f in alt]);neu_wp={}
        zell=lambda z,n=None:min(range(len(E['Z'])),key=(lambda q:abs(E['Z'][q][3]-E['name'][n])) if n in E['name'] else (lambda q:abs(E['Z'][q][2]-z)))
        for wn,wp in enumerate(r['wegpunkte']):
            if wp.get('zwischen') and False:continue
            if not E['z'][0]-1<=wp['z']<=E['z'][1]+1:continue
            if wn==0 and not E['fuss']:continue
            if wn==len(r['wegpunkte'])-1 and not E['ende']:continue
            if np.hypot(al_[:,0]-wp['x'],al_[:,1]-wp['y']).min()>60:continue      # Punkte des Zustiegs liegen woanders
            q=0 if wn==0 else len(E['Z'])-1 if wn==len(r['wegpunkte'])-1 else zell(wp['z'],wp['name']);w,u=E['Z'][q][:2];xy=(float(nz['X'][w,u]),float(nz['Y'][w,u]))
            if math.hypot(xy[0]-wp['x'],xy[1]-wp['y'])<12 or abs(E['Z'][q][2]-wp['z'])>40:continue
            andere=[y['name'] for y in S.routen if y is not r and y['id'] not in V and any(p['name']==wp['name'] and p['z']==wp['z'] and p['x']==wp['x'] for p in y['wegpunkte'])]
            if andere and any(x['name']==wp['name'] for x in O):raise ValueError('%s: Wegpunkt %s gehört auch zu %s, neuer Abstand %.0f m'%(r['name'],wp['name'],andere,math.hypot(xy[0]-wp['x'],xy[1]-wp['y'])))
            lo,la=S.T.transform(S.K['ursprung'][0]+xy[0],S.K['ursprung'][1]-xy[1],direction='INVERSE');vs.append(dict(name=wp['name'],z=wp['z'],x=round(xy[0],1),y=round(xy[1],1),lat=round(la,6),lon=round(lo,6)))
        lw0=[list(q) for q in r['linie_wand']];l0=[list(q) for q in r['linie']];pe0=r.get('pendel') or [];alt_sek=sek;wp_alt={(w['name'],w['z']):(w['x'],w['y']) for w in r['wegpunkte']}
        pw=[(k[p['glied']],k[p['glied']+1],p) for p in pe0]
        wv={c:F[c].copy() for c in('fels','eis','griffe','haken','baustein','art','boden','steil','steil_schwer','anteil_eis','fest','h_fels','h_eis','h_griffe','h_haken','h_fest')}
        KE.verlegen(S,r,dict(alt=alt,felder=ke,abschnitte=ns,verschoben=vs,stelle='Verlauf',hinweis=t.strip()+', '+v['grund'][:1].lower()+v['grund'][1:]+' Richtung %s, Meter geschätzt.'%('nach der Quelle' if v['art']=='sicher' else 'nur zum Teil belegt' if v['art']=='unsicher' else 'nach der Angabe')),melde)
        for f in set(ke)-set(alt):      # Felder, über die schon andere Routen gehen, behalten ihre Werte, außer sie wären schwerer als diese Route
            if S.ueber(f,r):
                for c in wv:F[c][f]=wv[c][f]
        # Linie und Wandlinie genau
        L=np.array(l0,float);i0=int(np.linalg.norm(L-X(alt[0]),axis=1).argmin()) if a0 else 0
        if a0:i0=int(np.linalg.norm(L-X(k[a0-1]),axis=1).argmin())+1
        i1=int(np.linalg.norm(L-X(k[a1+1]),axis=1).argmin())-1 if a1+1<len(k) else len(l0)-1
        m=[[round(float(nz['X'][w,u]),1),round(float(nz['Y'][w,u]),1),round(float(nz['h0']+w*nz['dh']),1)] for w,u,_,_ in E['Z']]
        ende=l0[i1+1:] if a1+1<len(k) else [l0[-1]]*(math.dist(l0[-1],m[-1])>3 and not E['ende'])
        pz=lambda q:[[round(float(c),1) for c in X(f)] for f in q];r['linie']=(l0[:i0] if a0 else [])+pz(vorn)+m+pz(hinten)+ende;r['laenge_m']=int(sum(math.dist(a,b) for a,b in zip(r['linie'],r['linie'][1:])));r['linie_wand']=[[round(float(nz['s0']+u*nz['ds']),1),round(float(nz['h0']+w*nz['dh']),1)] for w,u,_,_ in E['Z']]
        # Pendel
        pn=[]
        for a,b,p in pw:
            kk=r['felder']
            if a in kk and b in kk and kk.index(b)==kk.index(a)+1:p['glied']=kk.index(a);pn.append(p)
            else:melde.append('PENDEL verloren %s %s'%(r['name'],p))
        for za,zb in E['pendel']:
            c=[(abs(F['z'][a]-za)+abs(F['z'][b]-zb),q) for q,(a,b) in enumerate(zip(r['felder'],r['felder'][1:])) if F['z'][b]<F['z'][a] and F['steil'][a]>=PE.WAND_AB and q not in {x['glied'] for x in pn}]
            if not c:melde.append('PENDEL geht nicht '+r['name']);continue
            if min(c)[0]>40:melde.append('PENDEL geht nicht '+r['name']);continue
            q=min(c)[1];a,b=r['felder'][q:q+2];pn.append(dict(glied=q,seitlich_m=round(min(30.,math.hypot(F['x'][a]-F['x'][b],F['y'][a]-F['y'][b]))),tiefer_m=round(max(1.,float(F['z'][a]-F['z'][b])))))
        if pn:r['pendel']=sorted(pn,key=lambda q:q['glied'])
        # kurze schwere Stellen: nur so viele Felder schwer, wie die Recherche sagt
        neu=set(ke)-set(alt)
        for q_ in KE.plan(F,r):
            f,q=q_[0],q_[1:]
            if f in neu and not S.ueber(f,r):
                e={c:F[c][f] for c in F};S.setze(f,dict(q[2],baustein=None,griffe=None,gefahr=None,fest=None),q[0],q[1],haken=int(e['haken']) if q[0]>=6 else None)
                if not S.hat_wert(r):
                    for c in F:F[c][f]=e[c]
        # Orte und Lager
        aw=set(alt)-set(ke)
        for x in O:
            if x['feld'] not in alt or x['art']=='gipfel' or x.get('stelle') in('Scharte','Sattel','Grat','Gipfel'):continue      # eine Scharte bleibt, wo sie ist
            sein=x.get('route')==i or any(x['name']==n or str(x['name']).startswith(n) for n,_ in wp_alt)
            fremd=[y for y,_ in S.ueber(x['feld'],r)]
            if not sein:continue
            if any(p['name']==x['name'] for y in S.routen if y is not r and y['id'] not in V for p in y['wegpunkte']):continue
            q=zell(x['z'],x['name']);w,u=E['Z'][q][:2];f=next((ke[n] for n,y in enumerate(E['wo']) if q in y),None)
            if f is None:f=min(ke,key=lambda f:abs(float(F['z'][f])-x['z']))
            if x['feld'] in ke and (x.get('eigen') or abs(float(F['z'][x['feld']])-x['z'])<45):f=x['feld']      # sein Feld liegt noch auf der Route
            if x.get('felder') and x.get('route')==i:
                n_=next((n for n,b in enumerate(r['abschnitte']) if b['felder_von']<=r['felder'].index(f)<=b['felder_bis']),None)
                x['felder']=[int(y) for y in r['felder'][r['abschnitte'][n_]['felder_von']:r['abschnitte'][n_]['felder_bis']+1]]
            if f!=x['feld']:
                a_=x['feld'];x.update(feld=int(f),x=round(float(nz['X'][w,u]),1),y=round(float(nz['Y'][w,u]),1),hoehe_modell=round(float(F['z'][f])));bewegt=True;alt_lager.setdefault(a_,0);F['lager'][f]=max(F['lager'][f],F0['lager'][a_]) if x['art']=='lager' or F0['lager'][a_]>=2 and not fremd else F['lager'][f]
                if F['lager'][f]!=F0['lager'][f]:F['h_lager'][f]=1
        for p in vs:      # Biwak nur als Wegpunkt
            pass
        alle[i]=json.loads(json.dumps({k:v for k,v in r.items() if k[0]!='_'}))
        ber.append(dict(id=i,name=r['name'],wichtig=r.get('wichtig'),vorher=abweichung(lw0),nachher=abweichung(r['linie_wand']),art=v['art'],grund=v['grund'],felder=(len(alt),len(ke)),alt=lw0,neu=r['linie_wand'],wand=wi,vz=E['vz']))
    for a_ in alt_lager:
        if not any(x['feld']==a_ for x in O):F['lager'][a_]=min(F['lager'][a_],1)
    S.gefahr=gef
    if ber and baen is not None:      # Bänder: was aus Wegpunkten und Orten kommt, zieht mit um
        b2=ST.baender(S)[0];m=b2!=baen;F['band'][m]=b2[m];liste={s['name']:s for s in SL.lesen()};ids={b['id'] for b in ber}
        for x in O:
            if x.get('route') not in ids or not x.get('stelle'):continue
            s=liste.get(x.get('stelle_name') or x['name'])
            if s:
                for c in('was','folge'):x[c]=s[c]
                if 'laenge_m' in x and 'laenge_m' in s['setze']:x['laenge_m']=s['setze']['laenge_m']
            if x['stelle']=='Band' or s and 'band' in s['setze']:F['band'][x['feld']]=max(int(F['band'][x['feld']]),2 if F['art'][x['feld']]<=1 else 1)
            if s and s['setze'].get('ganze_laenge') and F['wand'][x['feld']]:      # ein Band über mehrere Felder: alle, durch die der Quergang läuft
                r=next(y for y in S.routen if y['id']==x['route']);nz=S.netz(int(F['wand'][x['feld']])-1);h=float(F['z'][x['feld']]) if x.get('eigen') else x['z'];ff=[]
                for a_,b_ in r['linie_wand']:
                    if abs(b_-h)<=nz['dh']*.6:
                        g_=int(nz['feld'][int(round((b_-nz['h0'])/nz['dh'])),int(round((a_-nz['s0'])/nz['ds']))])
                        if g_ in r['felder'] and g_ not in ff:ff.append(g_)
                for g_ in ff:F['band'][g_]=max(F['band'][g_],1)
                x['felder']=ff
    if not ber:print(o,'nichts geändert');return 0
    S.gefahr=lambda *a:None;KE.ausgleichen(S,vor)
    for k in GEF:
        if k in F:F[k][:]=F0[k]
    gg=np.zeros(S.n,bool)
    for c in('fels','eis','griffe','haken','baustein','art','routen'):gg|=F[c]!=F0[c]
    waende={int(w)-1 for w in np.unique(F['wand'][gg]) if w};S.sperren(waende,melde);Fe=[x for x in S.pruefe([],waende) if x not in altf]
    for b in ber:print('  %s | seitlich %d statt %d m | Felder %d statt %d | %s, rechts %+d'%(b['name'][:60],b['nachher'],b['vorher'],b['felder'][1],b['felder'][0],b['art'],b['vz']))
    for m in melde:
        if not m.startswith('Verlegt'):print('   ',m[:220])
    if bild:malen(S,ber,bild,o)
    if Fe:print('  NEIN',str(Fe)[:1500]);return 1
    if not probe:
        ix=os.path.join(os.path.abspath(projekt),'index.json');vorher={f:open(f,'rb').read() for f in(ix,d+'massiv.json') if os.path.exists(f)};S.schreibe(None)
        for f,b in vorher.items():open(f,'wb').write(b)
        if O!=fest_orte:json.dump(O,open(d+'orte.json','w',encoding='utf8'),ensure_ascii=False,**(dict(indent=0) if open(d+'orte.json',encoding='utf8').read(3)[1:2]=='\n' else {}))
        bf=os.path.join(H,'verlauf','ergebnis.json');B=json.load(open(bf,encoding='utf8')) if os.path.exists(bf) else {}
        for b in ber:B[b['id']]=dict(karte=o,name=b['name'],wichtig=b['wichtig'],vorher=b['vorher'],nachher=b['nachher'],art=b['art'],grund=b['grund'])
        json.dump(B,open(bf,'w',encoding='utf8'),ensure_ascii=False,indent=0)
    print('%s: %d Routen berichtigt'%(o,len(ber)),flush=True);return 0
def malen(S,ber,ziel,o,rand=60):
    import cv2;os.makedirs(ziel,exist_ok=True)
    for b in ber:
        if b['wand'] is None:continue
        nz=S.netz(b['wand']);A=np.array([q[:2] for q in b['alt']+b['neu']],float);u0,u1=[int((s-nz['s0'])/nz['ds']) for s in(A[:,0].min()-rand,A[:,0].max()+rand)];v0,v1=[int((z-nz['h0'])/nz['dh']) for z in(A[:,1].min()-40,A[:,1].max()+40)];u0,v0=max(u0,0),max(v0,0);u1,v1=min(u1,nz['nu']-1),min(v1,nz['nv']-1)
        X,Y,Z=[np.nan_to_num(nz[c][v0:v1+1,u0:u1+1].astype(float)) for c in 'XYZ'];g=nz['g'][v0:v1+1,u0:u1+1];fe=nz['feld'][v0:v1+1,u0:u1+1];Q=np.stack([X,Y,Z],2);N=np.cross(np.gradient(Q,axis=1),np.gradient(Q,axis=0));N/=np.linalg.norm(N,axis=2,keepdims=True)+1e-9;m=np.median(N[g],0);l=m+np.array([0,0,.6]);t=np.cross(m,[0,0,1]);l=l+.6*t;l/=np.linalg.norm(l);h=np.clip((N@l)*170+40,0,255);h[~g]=20;im=cv2.cvtColor(h.astype('u1'),cv2.COLOR_GRAY2BGR);sc=max(2,min(8,int(1100/max(im.shape[:2]))));im=cv2.resize(im,None,fx=sc,fy=sc,interpolation=cv2.INTER_LINEAR);ff=cv2.resize(fe.astype('f8'),None,fx=sc,fy=sc,interpolation=cv2.INTER_NEAREST);k=(ff!=np.roll(ff,1,0))|(ff!=np.roll(ff,1,1));im[k]=(im[k]*.75).astype('u1')
        P=lambda w:np.array([[(q[0]-nz['s0'])/nz['ds']-u0+.5,(q[1]-nz['h0'])/nz['dh']-v0+.5] for q in w])*sc
        for x in S.routen:
            if x.get('wand')==S.kurz[b['wand']] and x.get('linie_wand') and x['id']!=b['id']:cv2.polylines(im,[P(x['linie_wand']).astype('i4')],False,(200,160,90),1,cv2.LINE_AA)
        cv2.polylines(im,[P(b['alt']).astype('i4')],False,(60,60,255),2,cv2.LINE_AA);cv2.polylines(im,[P(b['neu']).astype('i4')],False,(60,230,60),2,cv2.LINE_AA);cv2.imwrite(os.path.join(ziel,'%s.png'%b['id'][-60:]),im[::-1])
if __name__=='__main__':
    a=sys.argv[1:]
    if not a:raise SystemExit(__doc__)
    w=lambda n,s=None:a[a.index(n)+1] if n in a else s
    sys.exit(lauf(a[0],w('--projekt',os.path.join(H,'..','..','mountain-master-maps')),'--probe' in a,w('--nur'),w('--bild')))

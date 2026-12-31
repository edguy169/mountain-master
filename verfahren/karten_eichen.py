"""Auftrag KARTEN-E: zwei Fehler auf fertigen Karten suchen und berichtigen, ohne neu zu bauen. Feldnummern, Linien und Gelände bleiben, geändert werden nur Werte an Feldern.
    python3 verfahren/karten_eichen.py liste [KARTE ...]     zählt beide Fehler, ändert nichts, schreibt /tmp/karten_eichen.json
    python3 verfahren/karten_eichen.py richte KARTE [--probe]   berichtigt eine Karte
1. Kurze schwere Stelle (programm/stelle.py): nur so viele Felder sind schwer, wie die Stelle lang ist, der Rest so schwer, wie es die Recherche für den übrigen Abschnitt sagt.
2. Steine auf flachem Gletscher weit vor einer Wand: dort hört die Gefahr auf.
Von Hand im Abschnitt der Recherche: stelle_m, stelle_zahl, sonst_fels, sonst_eis, neigung (Eis zählt je Feld nach der eigenen Steilheit), eis_ab_40 (Firn über 40 Grad ist Eis 3), stein_hoechstens, fixseile."""
import sys,os,json,glob,math,time,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import importlib.util
_s=importlib.util.spec_from_file_location('stelle',os.path.join(H,'programm','stelle.py'));T=importlib.util.module_from_spec(_s);_s.loader.exec_module(T)
import packung as PK
KP=os.path.join(H,'..','..','mountain-master-maps');RE=os.path.join(H,'..','recherche');STEIN=(.01,.04,.12)
_R=None
def recherche():
    """alle Abschnitte der Recherche: {Route: {Name des Abschnitts: [Abschnitt, ...]}}"""
    global _R
    if _R is None:
        _R={}
        for f in sorted(glob.glob(os.path.join(RE,'*','*.json'))):
            try:D=json.load(open(f,encoding='utf8'))
            except ValueError:continue
            if not isinstance(D,dict):continue
            for r in D.get('routen',[]):
                if isinstance(r,dict) and r.get('id'):
                    q=_R.setdefault(r['id'],{})
                    for a in r.get('abschnitte') or []:q.setdefault(a['name'],[]).append(a)
    return _R
def abschnitte(r):
    """(Abschnitt der Karte mit den Angaben der Recherche, Felder) einer Route, ohne Abseilstellen. Fels und Eis gelten, wie sie in der Karte stehen (samt Berichtigungen der Konfig)"""
    q=recherche().get(r['id'],{})
    for b in r['abschnitte']:
        if b.get('abseilen') or b['felder_bis']<b['felder_von']:continue
        k=q.get(b['name'],[]);a=dict(min(k,key=lambda x:abs(T.ganz(x['von_z'])-b['von'])+abs(T.ganz(x['bis_z'])-b['bis']))) if k else {};a.update(name=b['name'],fels=b.get('fels') or 0,eis=b.get('eis') or 0)
        a.setdefault('von_z',b['von']);a.setdefault('bis_z',b['bis']);yield b,a
def wege(F,k):
    X=np.c_[F['x'][k],F['y'][k],F['z'][k]].astype(float);d=np.linalg.norm(np.diff(X,axis=0),axis=1) if len(k)>1 else np.zeros(0);return (np.r_[d/2,0]+np.r_[0,d/2]).tolist() if len(k)>1 else [float(np.sqrt(F['flaeche'][k[0]]))]
def plan(F,r):
    """was sich an den Feldern einer Route ändern soll: Liste (Feld, Fels, Eis, Abschnitt)"""
    aus={}
    for b,a in abschnitte(r):
        k=r['felder'][b['felder_von']:b['felder_bis']+1];kl=[f for f in k if F['art'][f]==2]
        if not kl:continue
        if a.get('eis_ab_40'):
            for f in kl:
                if F['steil'][f]>40 and F['eis'][f]==2 and F['fels'][f]==0:aus[f]=(0,3,a)
        x=dict(art='neigung',fels=a['fels'],eis=a['eis']-1) if a.get('neigung') else T.stelle(a)
        if not x:continue
        wf,we=T.ganz(a['fels']),T.ganz(a['eis'])
        if x['art']=='neigung':
            h=[f for f in kl if F['eis'][f]==we]
            if len(h)<2:continue
            st=max(h,key=lambda f:F['steil'][f])
            for f in h:
                v=max(we-1,T.tab_eis(int(F['steil'][f])))
                if f!=st and v<we:aus[f]=(int(F['fels'][f]),v,a)
            continue
        sp='fels' if x['fels']<wf else 'eis';w=int(max(F[sp][f] for f in kl));rest=x[sp]
        if w<=rest:continue
        l=wege(F,k);i_=[i for i,f in enumerate(k) if F['art'][f]==2];stelle={kl[j] for j in T.stellen_waehlen([l[i] for i in i_],[int(F[sp][f]) for f in kl],[int(F['steil'][f]) for f in kl],x['n'],x['m'])}
        for f in kl:
            if f in stelle:continue
            nf,ne=min(int(F['fels'][f]),x['fels']) if x['fels']<wf else int(F['fels'][f]),min(int(F['eis'][f]),x['eis']) if x['eis']<we else int(F['eis'][f])
            if (nf,ne)!=(int(F['fels'][f]),int(F['eis'][f])) and max(nf,ne)>0:aus[f]=(nf,ne,a)
    return [(f,)+v for f,v in aus.items()]
def steine(F,N,routen):
    """(Felder, auf denen die Steine liegen bleiben; {Feld: Höchstwert} von Hand)"""
    be=set();ho={}
    for r in routen:
        if not r.get('felder'):continue
        for b,a in abschnitte(r):
            k=r['felder'][b['felder_von']:b['felder_bis']+1]
            if T.stein_auf_eis(a):be|=set(k)
            if a.get('stein_hoechstens') is not None:
                for f in k:ho[f]=float(a['stein_hoechstens'])
    return T.stein_auslauf(F,N['a'],N['b'],be),ho
def zaehle(o):
    d=os.path.join(KP,o)+'/';F=PK.felder(d);N=PK.nachbarn(d);R=json.load(open(d+'routen.json',encoding='utf8'));z=dict(karte=o,routen_schwer=0,felder_schwer=set(),routen_stein=0,felder_stein_route=set(),steil=[])
    for r in R:
        if not r.get('felder'):continue
        p=plan(F,r)
        if p:z['routen_schwer']+=1;z['felder_schwer']|={q[0] for q in p}
        for b,a in abschnitte(r):      # Frage für den Bericht: Gelände viel steiler als in der Recherche
            k=np.array(r['felder'][b['felder_von']:b['felder_bis']+1]);sg=T.ganz(a.get('steil_grad'))
            if len(k)>=4 and 20<=sg<=50 and np.median(F['steil'][k])>=sg+25:z['steil'].append((r['id'],a['name'][:80],sg,int(np.median(F['steil'][k])),len(k),int((F['wand'][k]>0).sum())))
    e,ho=steine(F,N,R);z['felder_stein']=len(e);z['felder_stein_sichtbar']=int((F['gefahr_stein'][e]>0).sum());g=np.zeros(len(F['z']),bool);g[e]=F['gefahr_stein'][e]>0
    for r in R:
        t=[f for f in r.get('felder') or [] if g[f] or (f in ho and F['stein'][f]>ho[f])]
        if t:z['routen_stein']+=1;z['felder_stein_route']|=set(t)
    for k in ('felder_schwer','felder_stein_route'):z[k]=len(z[k])
    return z
def hoch(fn,z):
    os.makedirs('/tmp/ke',exist_ok=True);json.dump(z,open('/tmp/ke/'+fn,'w'),ensure_ascii=False,default=int)
def richte(o,probe=False):
    t0=time.time();import routen_nachtragen as RN,widerspruch as WI
    from importlib import import_module
    d=os.path.join(os.path.abspath(KP),o)+'/';hol='''import sys,json;sys.path.insert(0,sys.argv[1]);import laden;D=laden._dateien();k=[q for q in D if json.load(open(D[q],encoding='utf8')).get('ordner')==sys.argv[2]];K=laden.konfig(k[0]);K.pop('_wege',None);print('@@'+json.dumps(dict(K=K,datei=D[k[0]]),default=str))'''
    import subprocess;q=subprocess.run([sys.executable,'-c',hol,os.path.join(H,'programm'),o],capture_output=True,text=True)
    if '@@' not in q.stdout:print('KEINE KONFIG',o,q.stderr[-200:]);return None
    S=RN.Karte(None,d,json.loads(q.stdout.split('@@',1)[1]));F=S.F;F0={k:v.copy() for k,v in F.items()};melde=[];bericht=[];mitte={}
    vor=[r['id'] for r in S.routen if r.get('felder') and not S.hat_wert(r)];alt=S.pruefe([],set())
    for r in S.routen:      # Angaben der Recherche, die auf die Karte gehören: feste Seile, berichtigte Werte
        for b in r['abschnitte']:
            a=next((a for b_,a in abschnitte(dict(r,abschnitte=[b]))),None)
            if a and a.get('fixseile') and not b.get('fixseile'):b['fixseile']=True;melde.append('Feste Seile eingetragen: %s, %s'%(r['name'],b['name']))
    werte_neu(S,melde)
    um=umleiten(S,o,melde)
    if any(u and u.get('verlegt') for u in um):ausgleichen(S,set(vor))
    for r in S.routen:
        if not r.get('felder'):continue
        for f,nf,ne,a in plan(F,r):
            e={k:F[k][f] for k in F};leichter=nf<F['fels'][f] or ne<F['eis'][f]
            S.setze(f,dict(a,baustein=None,griffe=None,gefahr=None,fest=None),nf,ne,haken=int(e['haken']) if nf>=6 else None)
            if not S.hat_wert(r) or any(q['id'] not in vor and not S.hat_wert(q) for q,_ in S.ueber(f,r)):
                for k in F:F[k][f]=e[k]
                melde.append('Feld %d bleibt, dort liegt die schwerste Stelle einer Route'%f);continue
            mitte.setdefault(r['id'],[]).append(f)
    N=S.D.N;e,ho=steine(F,N,S.routen);F['stein'][e]=0;F['gefahr_stein'][e]=0
    for f,h in ho.items():
        if F['stein'][f]>h:F['stein'][f]=h;F['gefahr_stein'][f]=int(np.digitize(h,STEIN))
    g=np.zeros(S.n,bool)
    for k in ('fels','eis','griffe','haken','baustein','art','routen'):g|=F[k]!=F0[k]
    waende={int(w)-1 for w in np.unique(F['wand'][g]) if w};S.sperren(waende,melde);Fe=[x for x in S.pruefe([],waende) if x not in alt];gs=(F['stein']!=F0['stein'])|(F['gefahr_stein']!=F0['gefahr_stein']);g2=np.zeros(S.n,bool)
    for k in ('fels','eis'):g2|=F[k]!=F0[k]
    z=dict(karte=o,umgeleitet=um,routen=len(mitte),felder_wert=int(g2.sum()),leichter=int(((F['fels']<F0['fels'])|(F['eis']<F0['eis'])).sum()),felder_stein=int((F['gefahr_stein']!=F0['gefahr_stein']).sum()),stein_route=int(((F['gefahr_stein']!=F0['gefahr_stein'])&(F['routen']>0)).sum()),fehler=Fe,hinweise=melde,offen_vorher=alt[:5],je_route={k:len(v) for k,v in mitte.items()},dateien=[])
    if Fe:print('NEIN',o,Fe[:6],flush=True)
    elif not probe:
        ix=os.path.join(os.path.abspath(KP),'index.json');vorher={f:open(f,'rb').read() for f in (ix,d+'massiv.json') if os.path.exists(f)};z['dateien']=[x for x in S.schreibe(None) if x!='massiv.json']
        for f,b in vorher.items():open(f,'wb').write(b)      # Zahl der Felder und Routen ist gleich geblieben
    z['sekunden']=round(time.time()-t0);print('%s: %d Routen, %d Felder mit neuem Wert (%d leichter), %d Felder ohne Steine (%d auf Routen), %d s, %s'%(o,z['routen'],z['felder_wert'],z['leichter'],z['felder_stein'],z['stein_route'],z['sekunden'],'NEIN' if Fe else ' '.join(z['dateien']) or 'nichts geändert'),flush=True)
    for m in sorted(set(melde))[:6]:print('   ',m)
    hoch(o+('.probe' if probe else '')+'.json',z);return z
def werte_neu(S,melde):
    """ein Abschnitt, dessen Wert in der Recherche berichtigt wurde (wert_berichtigt): Felder und Kopf der Route folgen"""
    for r in S.routen:
        q=recherche().get(r['id'],{});n=0
        for b in r['abschnitte']:
            for a in q.get(b['name'],[]):
                if not a.get('wert_berichtigt') or (T.ganz(b.get('fels')),T.ganz(b.get('eis')))==(T.ganz(a['fels']),T.ganz(a['eis'])):continue
                n|=1*(T.ganz(b.get('fels'))!=T.ganz(a['fels']))|2*(T.ganz(b.get('eis'))!=T.ganz(a['eis']));b['fels'],b['eis']=a['fels'],a['eis']
        if not n:continue
        ab=[b for b in r['abschnitte'] if not b.get('abseilen')]
        if n&1:r['wert_fels']=max(T.ganz(b.get('fels')) for b in ab)
        if n&2:r['wert_eis']=max(T.ganz(b.get('eis')) for b in ab)
        melde.append('%s hat jetzt Fels %d, Eis %d'%(r['name'],r['wert_fels'],r['wert_eis']))
        r['_neu']=True
    for r in S.routen:
        if r.get('folgt') and not r.get('felder'):
            o=next((x for x in S.routen if x['id']==r['folgt']),None)
            if o is not None and o.get('_neu'):r['wert_fels'],r['wert_eis']=o['wert_fels'],o['wert_eis']
    for r in S.routen:
        if not r.get('_neu'):continue
        for b,a in abschnitte(r):
            if not a.get('wert_berichtigt'):continue
            for f in r['felder'][b['felder_von']:b['felder_bis']+1]:
                for sp in ('fels','eis'):
                    if S.F['art'][f]==2 and S.F[sp][f]>T.ganz(b[sp])>0:S.F[sp][f]=T.ganz(b[sp])
def verlegen(S,r,u,melde):
    """ein Stück einer Route auf andere Felder, mit Abschnitten, Linie, Wandlinie, Wegpunkten und Werten"""
    F=S.F;k=r['felder'];p,alt=u['felder'],u['alt'];i=k.index(alt[0]);j=i+len(alt)-1;X=lambda f:np.array([F['x'][f],F['y'][f],F['z'][f]],float);sek=[-1]*len(k)
    for x,b in enumerate(r['abschnitte']):
        for q in range(b['felder_von'],b['felder_bis']+1):sek[q]=x
    kk=k[:i]+p+k[j+1:];ss=sek[:i]+u['abschnitte']+sek[j+1:];r['felder']=[int(f) for f in kk]
    for x,b in enumerate(r['abschnitte']):h=[t for t,y in enumerate(ss) if y==x];b['felder_von'],b['felder_bis']=(h[0],h[-1]) if h else (0,-1)
    for y in r.get('pendel') or []:
        if y['glied']>=j:y['glied']+=len(p)-len(alt)
    z=S.zaehle();w=set(alt)|set(p)
    for f in w:F['routen'][f]=z[f]
    A=np.array(r['linie'],float);t0=int(np.linalg.norm(A-X(alt[0]),axis=1).argmin());t1=t0+int(np.linalg.norm(A[t0:]-X(alt[-1]),axis=1).argmin());r['linie']=r['linie'][:t0]+[[round(float(c),1) for c in X(f)] for f in p]+r['linie'][t1+1:]
    r['laenge_m']=int(sum(math.dist(a,b) for a,b in zip(r['linie'],r['linie'][1:])))
    wd=np.bincount(F['wand'][r['felder']].astype(int));wd[0]=0
    if not wd.any():r['wand']=None;r['linie_wand']=[]
    else:
        wi=int(wd.argmax())-1;nz=S.netz(wi)
        def mitte(f):
            v,c=np.nonzero(nz['feld']==f);return [round(float(nz['s0']+c.mean()*nz['ds']),1),round(float(X(f)[2]),1)] if len(v) else None
        if r['wand']!=S.kurz[wi]:r['wand']=S.kurz[wi];r['linie_wand']=[m for m in map(mitte,r['felder']) if m]
        else:
            weg=set(alt[1:-1])-set(p);lw=[];ein=False;neu=[m for f in p if F['wand'][f]==wi+1 for m in [mitte(f)] if m]
            for q in r['linie_wand']:
                c=min(max(int(round((q[0]-nz['s0'])/nz['ds'])),0),nz['nu']-1);v=min(max(int(round((q[1]-nz['h0'])/nz['dh'])),0),nz['nv']-1)
                if int(nz['feld'][v,c]) in weg:
                    if not ein:lw+=neu;ein=True
                    continue
                lw.append(q)
            r['linie_wand']=lw
    for v in u['verschoben']:
        for wp in r['wegpunkte']:
            if wp['name']==v['name'] and wp['z']==v['z']:wp.update({q:v[q] for q in ('x','y','lat','lon')})
    t=' '+u['hinweis'] if u.get('hinweis') else ' Nachtrag 26.12.2026 (KARTEN-E): Ein Stück der Linie lief durch viel steileres Gelände als in der Recherche und liegt jetzt auf dem sanfteren Gelände daneben, Lage geschätzt.'
    if t not in (r.get('offen') or ''):r['offen']=(r.get('offen') or '')+t
    for q,f in zip(u['abschnitte'],p):      # Werte des Abschnitts auf die neuen Felder
        if f in alt or q<0:continue
        a=next((a for _,a in abschnitte(dict(r,abschnitte=[r['abschnitte'][q]]))),None)
        if a is None:continue
        af,ae=T.ganz(a['fels']),T.ganz(a['eis'])
        if max(af,ae)>=3 or F['art'][f]==2:
            if max(af,ae)==0:
                if F['boden'][f] in (4,5):ae=1
                else:af=1
            if af==0:ae=min(ae,max(T.tab_eis(int(F['steil'][f])),2 if F['steil'][f]<=40 else 3))
            an=S.ueber(f,r)
            if an:af,ae=(min(af,int(F['fels'][f])) if F['fels'][f] else af),(min(ae,int(F['eis'][f])) if F['eis'][f] and ae else ae)
            if max(af,ae)>0:S.setze(f,a,af,ae)
    for sp in ('fels','eis'):      # die schwerste Stelle des Abschnitts bleibt so schwer, wie die Recherche sagt
        for q in sorted(set(u['abschnitte'])-{-1}):
            b=r['abschnitte'][q];m=[f for f in r['felder'][b['felder_von']:b['felder_bis']+1] if F['art'][f]==2]
            if m and T.ganz(b[sp])>=3 and max(F[sp][f] for f in m)<T.ganz(b[sp]):f=max(m,key=lambda f:(len(S.ueber(f,r))==0,F['steil'][f]));S.setze(f,dict(name='',baustein=None),T.ganz(b['fels']),T.ganz(b['eis']))
    for f in alt:
        if F['routen'][f]==0:S.grund(f)
    melde.append('Verlegt: %s, %s, %d statt %d Felder'%(r['name'],u['stelle'][:50],len(p),len(alt)));return dict(route=r['id'],vorher=len(alt),jetzt=len(p),verlegt=True)
def ausgleichen(S,vor):
    """nach dem Verlegen: Kein Feld ist schwerer als die schwerste Stelle einer Route, die darüber führt, und jede Route hat ihre schwerste Stelle in einem Abschnitt, der sie nennt"""
    F=S.F;N=dict(name='',baustein=None);auf={}
    R=[r for r in S.routen if r.get('felder') and r['id'] not in vor]
    def ohne(r):
        for b in r['abschnitte']:
            if not b.get('abseilen'):
                for f in r['felder'][b['felder_von']:b['felder_bis']+1]:yield b,f
    for r in R:
        for b,f in ohne(r):auf.setdefault(f,[]).append((r,b))
    for _ in range(6):
        fertig=True
        for r in R:
            if S.hat_wert(r):continue
            fertig=False;W=dict(fels=T.ganz(r['wert_fels']),eis=T.ganz(r['wert_eis']))
            for b,f in ohne(r):
                if F['art'][f]!=2:continue
                nf,ne=min(int(F['fels'][f]),W['fels']),min(int(F['eis'][f]),W['eis'])
                if (nf,ne)!=(int(F['fels'][f]),int(F['eis'][f])):
                    if max(nf,ne)==0:nf,ne=(0,1) if W['eis'] else (1,0)
                    S.setze(f,N,nf,ne)
            for sp in ('fels','eis'):
                w=W[sp];k=[(b,f) for b,f in ohne(r) if F['art'][f]==2 or w<3]
                if not k or w==0 or max(int(F[sp][f]) for _,f in k)>=w:continue
                gut=lambda f:all(T.ganz(q['wert_'+sp])>=w for q,_ in auf[f]);n=max(T.ganz(b[sp]) for b,_ in k);m=[(b,f) for b,f in k if T.ganz(b[sp])>=min(w,n) and gut(f)] or [(b,f) for b,f in k if gut(f)]
                if not m:continue
                b,f=max(m,key=lambda t:(-len(auf[t[1]]),int(F[sp][t[1]]),int(F['steil'][t[1]])));o='eis' if sp=='fels' else 'fels';v={sp:w,o:int(F[o][f]) if F['art'][f]==2 else 0};S.setze(f,N,v['fels'],v['eis'])
        if fertig:break
def umleiten(S,o,melde):
    """Nur für Stellen aus karten_eichen_wege.json: ein Stück einer Route läuft in der Karte durch eine Wand, die es dort in echt nicht hinaufgeht. Es bekommt die sanften Felder daneben.
    Die Felder selbst, ihre Nummern und das Gelände bleiben"""
    import heapq
    aus=[];F=S.F
    for u in json.load(open(os.path.join(H,'karten_eichen_wege.json'),encoding='utf8')).get(o,[]):
        r=next(x for x in S.routen if x['id']==u['route']);k=r['felder'];X=lambda f:np.array([F['x'][f],F['y'][f],F['z'][f]],float)
        if u.get('felder'):      # Folgeauftrag: das neue Stück steht schon fest (linien_steil.py)
            if u['von'] in k and k[k.index(u['von']):k.index(u['von'])+len(u['alt'])]==u['alt']:aus.append(verlegen(S,r,u,melde))
            continue
        if u['von'] not in k or u['bis'] not in k:melde.append('Umleitung von %s: die Karte ist neu gebaut, andere Feldnummern'%r['name']);continue
        i,j=k.index(u['von']),k.index(u['bis'])
        if not (F['wand'][k[i:j+1]]>0).any():continue      # schon umgeleitet
        D={k[i]:0.};V={};q=[(0.,k[i])]
        while q:
            d,f=heapq.heappop(q)
            if f==k[j]:break
            if d>D[f]:continue
            for g in S.nb(f):
                e=d+float(np.linalg.norm(X(f)-X(g)))*(1+(float(F['steil'][g])/45.)**u['hoch'])
                if e<D.get(g,1e18):D[g]=e;V[g]=f;heapq.heappush(q,(e,g))
        p=[k[j]]
        while p[-1]!=k[i]:p.append(V[p[-1]])
        p=p[::-1];alt=k[i:j+1];sek=[next(x for x,b in enumerate(r['abschnitte']) if b['felder_von']<=q_<=b['felder_bis']) for q_ in range(len(k))]
        s0,s1=sek[i],sek[j];neu=[];x=s0
        for f in p:
            while x<s1 and F['z'][f]>r['abschnitte'][x]['bis']:x+=1
            neu.append(x)
        neu[-1]=s1;kk=k[:i]+p+k[j+1:];ss=sek[:i]+neu+sek[j+1:]
        if len(set(kk))!=len(kk):melde.append('Umleitung von %s kreuzt sich selbst'%r['name'])
        for f in set(k):F['routen'][f]-=1
        for f in set(kk):F['routen'][f]+=1
        r['felder']=[int(f) for f in kk]
        for x,b in enumerate(r['abschnitte']):
            h=[q_ for q_,y in enumerate(ss) if y==x];b['felder_von'],b['felder_bis']=(h[0],h[-1]) if h else (0,-1)
        L=np.array(r['linie'],float);t=lambda f:int(np.linalg.norm((L-X(f))*[1,1,1],axis=1).argmin());a0,a1=t(k[i]),t(k[j]);r['linie']=r['linie'][:a0]+[[round(float(c),1) for c in X(f)] for f in p]+r['linie'][a1+1:]
        r['laenge_m']=int(sum(math.dist(a,b) for a,b in zip(r['linie'],r['linie'][1:])))
        w=np.bincount(F['wand'][r['felder']].astype(int));w[0]=0
        if not w.any():r['wand']=None;r['linie_wand']=[]
        P=np.array([X(f) for f in alt]);inv=[]
        for wp in r['wegpunkte'][1:-1]:
            if np.hypot(P[:,0]-wp['x'],P[:,1]-wp['y']).min()<60 and X(k[i])[2]<wp['z']<X(k[j])[2]:
                f=min(p,key=lambda f:abs(float(F['z'][f])-wp['z']));y=X(f);lo,la=S.T.transform(S.K['ursprung'][0]+y[0],S.K['ursprung'][1]-y[1],direction='INVERSE');wp.update(x=round(y[0],1),y=round(y[1],1),lat=round(la,6),lon=round(lo,6));inv.append((wp['name'],wp['lat'],wp['lon']))
        r['offen']=(r.get('offen') or '')+' Nachtrag 26.12.2026 (KARTEN-E): '+u['grund']+' Die Linie läuft jetzt dort.'
        for q_,f in enumerate(p):      # Werte des Abschnitts auf die neuen Felder
            b=r['abschnitte'][neu[q_]];a=next((a for b_,a in abschnitte(dict(r,abschnitte=[b]))),None)
            if a is None or f in (k[i],k[j]):continue
            af,ae=T.ganz(a['fels']),T.ganz(a['eis'])
            if max(af,ae)>=3 or F['art'][f]==2:
                if af==0:ae=min(ae,max(T.tab_eis(int(F['steil'][f])),2 if F['steil'][f]<=40 else 3))      # Firn zählt nach seiner Steilheit, höchstens wie der Abschnitt
                an=S.ueber(f,r)
                if an:af,ae=(min(af,int(F['fels'][f])) if F['fels'][f] else af),(min(ae,int(F['eis'][f])) if F['eis'][f] and ae else ae)
                if max(af,ae)>0:S.setze(f,a,af,ae)
        for sp in ('fels','eis'):      # die schwerste Stelle liegt auf dem steilsten passenden Feld
            for q_ in sorted(set(neu)):
                b=r['abschnitte'][q_];m=[f for f,y in zip(p,neu) if y==q_ and F['art'][f]==2]
                if m and T.ganz(b[sp])>=3 and max(F[sp][f] for f in m)<T.ganz(b[sp]):f=max(m,key=lambda f:(len(S.ueber(f,r))==0,F['steil'][f]));S.setze(f,dict(name='',baustein=None),T.ganz(b['fels']),T.ganz(b['eis']))
        for f in alt:
            if F['routen'][f]==0:S.grund(f)
        aus.append(dict(route=r['id'],vorher=len(alt),jetzt=len(p),steil_vorher=int(F['steil'][alt].max()),steil_jetzt=int(F['steil'][p].max()),punkte=inv));melde.append('Umgeleitet: %s, %d statt %d Felder, steilstes %d statt %d Grad'%(r['name'],len(p),len(alt),F['steil'][p].max(),F['steil'][alt].max()))
    return aus
if __name__=='__main__':
    if sys.argv[1]=='liste':
        L=[a for a in sys.argv[2:] if not a.startswith('--')] or sorted(os.path.basename(x) for x in glob.glob(os.path.join(KP,'massiv_*')) if os.path.exists(x+'/felder.mmf'))
        from multiprocessing import Pool
        recherche()
        with Pool(2) as p:Z=list(p.imap(zaehle,L))
        json.dump(Z,open('/tmp/karten_eichen.json','w'),ensure_ascii=False,default=int);print(len(Z),'Karten')
    else:sys.exit(0 if (lambda z:z is not None and not z['fehler'])(richte(sys.argv[2],'--probe' in sys.argv)) else 1)

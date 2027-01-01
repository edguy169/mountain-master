"""Auf einem eingetragenen Weg geht man, man klettert nicht (FIX-13 Teil E, Funde 22 und 76, 01.01.2027). Kein Neubau: Felder, Nummern und Gelände bleiben, karte.py ruft es am Ende jedes Baus.
    python3 verfahren/wanderwege.py pruefe [ORDNER ...] [--projekt DIR]     zählt Felder auf Wegabschnitten, die schwerer sind als der Abschnitt, Rückgabe 1, wenn es welche gibt
    python3 verfahren/wanderwege.py richte ORDNER [--projekt DIR] [--probe]
Weg ist ein Abschnitt mit baustein „Weg und Geröll“. Abseilstellen und Stücke, die selbst Drahtseile, Ketten, Leitern oder Fixseile nennen, bleiben, wie sie sind.
1. Liegt die Linie dort auf Kletterfeldern, sucht sie zwischen den belegten Punkten den Weg, auf dem man geht: zuerst Wanderwege der Landkarte, dann ihre eigenen Gehfelder, dann sanftes Gelände daneben (höchstens WEIT m).
2. Was danach noch schwerer ist, liegt am groben Gelände (Stufen, Kehren, schmaler Weg im steilen Hang). Diese Felder bekommen den Wert des Abschnitts und sind dort höchstens so steil, wie ein Weg sein darf (50 Grad, wie steile_wege in bau.py).
Ein Feld, auf dem eine andere Route ihre schwerste Stelle hat, behält seinen Wert, der Weg geht dann daneben vorbei oder die Stelle rückt auf das nächste Feld derselben Kletterei."""
import sys,os,re,json,glob,math,time,heapq,collections,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import packung as PK
WEIT=300.;WEIT_WAND=600.;AB=3
SEIL=re.compile(r'drahtseil|stahlseil|fixseil|fixed rope|\bketten?\b|klettersteig|versichert|\bleitern?\b|ferrata|attrezzata',re.I)
PFAD=re.compile(r'weg\b|wege\b|pfad|steig\b|steige\b|straße|trail|track|piste|promenade|serpentinen|kehren|sentiero|sentier|klamm',re.I)
ganz=lambda v:int(v or 0)
wert=lambda b:max(ganz(b.get('fels')),ganz(b.get('eis')))
def ist_weg(b):return b.get('baustein')=='Weg und Geröll' and not b.get('abseilen') and b['felder_bis']>=b['felder_von'] and not SEIL.search(b['name'])
def zu_schwer(F,f,b):return max(int(F['fels'][f]),int(F['eis'][f]))>max(wert(b),AB-1)
def funde(F,R):
    """[(Route, Abschnitt, Glied, Feld)]"""
    return [(r,b,i,r['felder'][i]) for r in R if r.get('felder') for b in r['abschnitte'] if ist_weg(b) for i in range(b['felder_von'],b['felder_bis']+1) if zu_schwer(F,r['felder'][i],b)]
def suche(S,k,i,j,gesperrt,neu):
    """bester Weg von k[i] nach k[j]: wenig Kletterfelder, gern auf Wanderwegen, ohne große Umwege"""
    F=S.F;X=S.X;alt=k[i:j+1];a,b=alt[0],alt[-1];aset=set(alt);schwer=lambda f:max(int(F['fels'][f]),int(F['eis'][f]))
    from scipy.spatial import cKDTree
    ob=cKDTree(X[alt][:,:2]);weit=WEIT_WAND if any(F['wand'][f]>0 and F['steil'][f]>50 and zu_schwer_(F,f) for f in alt) else WEIT;la=laenge(X,alt)
    def teuer(f,hart):
        if schwer(f)>=AB:return hart*(1+float(F['steil'][f])/60)
        if F['art'][f]==0:return .7
        st=float(F['steil'][f]);return (1. if f in aset or f in neu else 1.8)*(1+max(0.,st-25)/25)+(.5 if F['gletscher'][f] and f not in aset else 0)
    for hart in (30.,10.,4.):
        D={a:0.};V={};q=[(0.,a)];fern={}
        while q:
            d,f=heapq.heappop(q)
            if f==b:break
            if d>D[f]:continue
            for g in S.nb(f):
                if g!=b and (g in gesperrt or (F['art'][g]==3 and g not in aset)):continue
                if g not in fern:fern[g]=ob.query(X[g,:2])[0]
                if fern[g]>weit:continue
                l=float(np.linalg.norm(X[f]-X[g]));e=d+l*(teuer(f,hart)+teuer(g,hart))/2+.5*abs(X[g,2]-X[f,2])
                if e<D.get(g,1e18):D[g]=e;V[g]=f;heapq.heappush(q,(e,g))
        if b not in V:return None
        p=[b]
        while p[-1]!=a:p.append(V[p[-1]])
        p=[int(f) for f in p[::-1]]
        if p==alt:return None
        n0,n1=sum(schwer(f)>=AB for f in alt[1:-1]),sum(schwer(f)>=AB for f in p[1:-1])
        if laenge(X,p)<=1.8*la+150 and auf(X,p)<=auf(X,alt)+80 and n1<n0:return p
    return None
zu_schwer_=lambda F,f:max(int(F['fels'][f]),int(F['eis'][f]))>=AB
laenge=lambda X,k:float(np.linalg.norm(np.diff(X[k],axis=0),axis=1).sum()) if len(k)>1 else 0.
auf=lambda X,k:float(min(np.clip(np.diff(X[k][:,2]),0,None).sum(),np.clip(-np.diff(X[k][:,2]),0,None).sum())) if len(k)>1 else 0.
def strecken(r):
    """zusammenhängende Wegabschnitte unter 3, als (erstes Glied, letztes Glied)"""
    L=[]
    for b in sorted((b for b in r['abschnitte'] if b['felder_bis']>=b['felder_von']),key=lambda b:b['felder_von']):
        if ist_weg(b) and wert(b)<AB:
            if L and L[-1][1]==b['felder_von']-1:L[-1][1]=b['felder_bis']
            else:L.append([b['felder_von'],b['felder_bis']])
    return L
def form_gut(S,f):P=S.punkte(f);return f not in S.ort and S.gut(P,np.ones(len(P[0]),bool),bool(S.F['grat'][f]))
AUTO=('Stück auf dem Weg','Letzte Meter am Gipfel','Flaches Gelände am Ende','Flaches Gelände vor dem Einstieg','Flacher Gletscher dazwischen')
def eigene_felder(S,r,immer=False):
    """Stufe 0. Hat eine Kletterstelle direkt nach (oder vor) einem Wegabschnitt kein eigenes Feld, gehören ihr die Kletterfelder an dessen Ende. Sind dort keine, bekommt sie dessen letztes Feld"""
    F=S.F;k=r['felder'];B=[b for b in r['abschnitte'] if b['name'] not in AUTO and not b.get('abseilen')];n=0
    for vor in (False,True):
        L=B[::-1] if vor else B
        for x,w in enumerate(L):
            if not ist_weg(w) or wert(w)>=AB:continue
            e=[]
            for b in L[x+1:]:
                if b['felder_bis']<b['felder_von'] and wert(b)>=AB:e.append(b)
                elif b['felder_bis']<b['felder_von']:continue
                else:break
            v,h=w['felder_von'],w['felder_bis']
            if not e or h-v<1:continue
            g=list(range(v,h+1)) if not vor else list(range(h,v-1,-1));t=[]
            for i in g[:0:-1]:
                f=k[i]
                if F['art'][f]==2 and (zu_schwer_(F,f) or F['wand'][f]>0):t.append(i)
                else:break
            if not immer and not t and not any(zu_schwer_(F,f) for f in k[v:h+1]):continue      # an dieser Strecke ist nichts zu richten
            if not t:      # das letzte Feld. Ist es ein schmaler Weg, der als Kletterfeld keine Form hätte, gehören noch die davor dazu
                for i in g[:0:-1]:
                    t.append(i)
                    if F['art'][k[i]]!=3 and form_gut(S,k[i]):break
                    if len(t)==4:t=[];break
            if not t:continue
            t=t[::-1];m=min(len(t),len(e),max(1,sum(F['art'][k[i]]==2 or form_gut(S,k[i]) for i in t)));e=e if m==len(e) else sorted(sorted(e,key=lambda b:-wert(b))[:m],key=lambda b:[id(y) for y in e].index(id(b)))
            z=[float(F['z'][k[i]]) for i in t];zu=[];lo=0
            for q,i in enumerate(t):      # nach der Höhe, der Reihe nach, jede Stelle bekommt wenigstens eins
                c=min(range(len(e)),key=lambda y:abs((ganz(e[y]['von'])+ganz(e[y]['bis']))/2-z[q]));lo=max(lo,min(c,zu[-1]+1 if zu else 0),len(e)-(len(t)-q));lo=min(lo,len(e)-1,(zu[-1]+1) if zu else 0);zu.append(lo)
            for y,b in enumerate(e):
                i_=[i for i,c in zip(t,zu) if c==y]
                if i_:b['felder_von'],b['felder_bis']=min(i_),max(i_)
            if vor:w['felder_von']=max(t)+1
            else:w['felder_bis']=min(t)-1
            ok=lambda i:F['art'][k[i]]==2 or form_gut(S,k[i])      # schmale Wegstücke an den Enden bleiben beim Weg
            for b in e:
                for seite in (0,1):
                    while b['felder_bis']>b['felder_von'] and not ok(b['felder_bis'] if seite else b['felder_von']):
                        i=b['felder_bis'] if seite else b['felder_von'];N=next((c for c in r['abschnitte'] if ist_weg(c) and (c['felder_von']==i+1 if seite else c['felder_bis']==i-1)),None)
                        if N is None:break
                        if seite:b['felder_bis']-=1;N['felder_von']-=1
                        else:b['felder_von']+=1;N['felder_bis']+=1
            n+=1
            for b in e:
                if b['felder_bis']<b['felder_von']:continue
                h_=[f for f in k[b['felder_von']:b['felder_bis']+1]]
                if max(int(F['fels'][f]) for f in h_)<min(3,ganz(b.get('fels'))) and max(int(F['eis'][f]) for f in h_)<min(3,ganz(b.get('eis')) or 3) and all(not ist_weg(a) for f in h_ for _,a in S.ueber(f,r)):
                    h_=[f for f in h_ if F['art'][f]==2 or form_gut(S,f)]
                    if not h_:continue
                    f=max(h_,key=lambda f:F['steil'][f]);wf,we=ganz(b.get('fels')),ganz(b.get('eis'))
                    if f not in S.ort and all(ganz(q['wert_fels'])>=wf and ganz(q['wert_eis'])>=we for q,_ in S.ueber(f,r)):S.setze(f,dict(b,gefahr=None),wf,we)
    return n
def verlege_route(S,KE,LS,G,r,fest,neu,melde):
    """legt alle Wegstrecken einer Route, die über Kletterfelder laufen"""
    n=0
    for mal in range(12):
        k=r['felder'];F=S.F;X=S.X;tat=False
        pend={x for p in r.get('pendel') or [] for x in (p['glied'],p['glied']+1)};sp={x for i,(a,b) in enumerate(zip(k,k[1:])) if b not in S.nb(a) for x in (i,i+1)};zahl=collections.Counter(k)
        for v,b in strecken(r):
            lo,hi=max(v-1,0),min(b+1,len(k)-1);halt={lo,hi}|{x for x in pend|sp if lo<=x<=hi}
            for w in r['wegpunkte'][1:-1]:      # belegte Punkte bleiben auf der Linie. Liegt der Punkt selbst auf einem Kletterfeld, gilt das nächste Gehfeld daneben
                if w['name']=='Zwischenpunkt' or w.get('x') is None:continue
                d=np.hypot(X[k[lo:hi+1],0]-w['x'],X[k[lo:hi+1],1]-w['y'])+.3*abs(X[k[lo:hi+1],2]-w['z']);i=lo+int(d.argmin())
                if d.min()<150 and not zu_schwer_(F,k[i]):halt.add(i)
            halt=sorted(x for x in halt if zahl[k[x]]==1 or x in (lo,hi))
            for i,j in zip(halt,halt[1:]):
                if j-i<2 or not any(zu_schwer_(F,f) for f in k[i+1:j]) or (r['id'],k[i],k[j]) in S.versucht:continue
                S.versucht.add((r['id'],k[i],k[j]))
                if k[i]==k[j] or k.index(k[i])!=i or len(k)-1-k[::-1].index(k[j])!=j:continue
                p=suche(S,k,i,j,(set(k[:i]+k[j+1:])|G.gipfel)-{k[i],k[j]},neu)
                if p is None:continue
                se=LS.lage(r);alt=k[i:j+1];q=LS.zuordnen(X,p,alt,se[i:j+1])
                wg={x for x,b_ in enumerate(r['abschnitte']) if ist_weg(b_) and wert(b_)<AB}
                for t in range(1,len(q)-1):      # dazwischen liegt nur Weg, nichts davon gehört zur Kletterei am Rand
                    if q[t] not in wg:q[t]=next((y for y in q[t-1::-1] if y in wg),None) if t else None
                    if q[t] is None:q[t]=next((y for y in se[i:j+1] if y in wg),se[i])
                if set(x for x in se[i:j+1] if x>=0)-set(q):continue      # ein Abschnitt verlöre alle Felder
                v_,_=LS.punkte(G,r,alt,p,fest)
                mal0=[t for t,x in enumerate(k) if x==alt[0]]
                if mal0[0]!=i:continue
                weg=max(float(np.hypot(X[alt][:,0]-X[f,0],X[alt][:,1]-X[f,1]).min()) for f in p)
                KE.verlegen(S,r,dict(felder=p,alt=alt,abschnitte=q,verschoben=v_,stelle='Weg',hinweis='Nachtrag 01.01.2027 (FIX-13 E): Auf einem Wegabschnitt lief ein Stück der Linie über Kletterfelder, es liegt jetzt auf dem Weg oder dem Gehgelände daneben, Lage geschätzt.'),[])
                neu|=set(p);S.verlegt.append((r['id'],r['name'],len(alt),sum(F['art'][f]==0 for f in p),len(p),round(weg),round(laenge(X,alt)),round(laenge(X,p)),str(p[0])+'-'+str(p[-1])));n+=1;tat=True;break
            if tat:break
        if not tat:break
    return n
def auf_weg(S,f,b,pfad,geteilt=False):
    """ein Kletterfeld auf einem Weg bekommt den Wert des Abschnitts"""
    F=S.F;wf,we=ganz(b.get('fels')),ganz(b.get('eis'));nf,ne=min(int(F['fels'][f]),wf),min(int(F['eis'][f]),we)
    if max(nf,ne)==0 and max(wf,we)>0:nf,ne=(wf,0) if F['fels'][f]>=F['eis'][f] and wf or not we else (0,we)
    if max(nf,ne)==0 and geteilt:nf,ne=(1,0) if F['fels'][f] or not F['eis'][f] else (0,1)      # eine Kletterroute läuft auch darüber: Kraxeln statt Gehen, 1 ist noch kein Klettern
    if F['steil'][f]>50 and max(wf,we)<AB:F['steil'][f]=50;F['steil_leicht'][f]=min(int(F['steil_leicht'][f]),50);F['steil_schwer'][f]=min(int(F['steil_schwer'][f]),60)
    if max(nf,ne)>0:S.setze(f,dict(baustein=None),nf,ne);return
    eis=bool(F['gletscher'][f]) or F['boden'][f] in (4,5)
    for s in ('fels','eis','griffe','haken','band'):
        if s in F:F[s][f]=0
    F['anteil_eis'][f]=0;F['h_fels'][f]=1;F['h_eis'][f]=1;F['art'][f]=0 if pfad and not eis else 1;F['baustein'][f]=1 if F['gletscher'][f] else 0
    if F['art'][f]==0:F['boden'][f]=8
    elif F['boden'][f] in (0,8):F['boden'][f]=1
def senke(S,melde):
    """Stufe 2. Rückgabe Zahl der Felder"""
    F=S.F;n=0;bleibt=[]
    for r,b,i,f in funde(F,S.routen):
        if not zu_schwer(F,f,b):continue
        k=r['felder'];alt={s:F[s][f] for s in F};andere=[(q,a) for q,a in S.ueber(f,r)]
        vor={id(q):S.hat_wert(q) for q,_ in andere}
        pfad=bool(PFAD.search(b['name'])) or any(F['art'][x]==0 for x in k[max(0,i-3):i+4])
        auf_weg(S,f,b,pfad,any(wert(a)>=AB for _,a in andere));ok=True
        for q,a in andere:
            if vor[id(q)] and not S.hat_wert(q) and not rueck_wert(S,q,f):ok=False
        if not ok:
            for s in F:F[s][f]=alt[s]
            bleibt.append((r,b,f));continue
        n+=1;S.gesenkt.append((r['id'],r['name'],b['name'],f,int(alt['fels']),int(alt['eis']),int(alt['steil'])))
    return n,bleibt
def nebenfeld(S,r,sp,w):
    """Alle Kletterfelder einer Route gehören auch leichteren Routen: sie weicht bei ihrer schwersten Stelle auf ein freies Kletterfeld direkt daneben aus"""
    F=S.F;k=r['felder'];se=S.LS.lage(r);A=r['abschnitte'];h=[(ganz(b['von'])+ganz(b['bis']))/2 for b in A if not b.get('abseilen') and not ist_weg(b) and ganz(b.get(sp))>=w];best=None
    ok=[x for x,b in enumerate(A) if not b.get('abseilen') and not ist_weg(b) and wert(b)>=2];pend={x for p in r.get('pendel') or [] for x in (p['glied'],p['glied']+1)}
    for i in range(len(k)-1):
        for j in (i+1,i+2):
            if j>=len(k) or k.count(k[i])>1 or k.count(k[j])>1 or pend&{i,i+1,j}:continue
            y=se[i+1] if j==i+2 else (se[j] if se[j] in ok else se[i])
            if y not in ok or j==i+2 and sum(x==y for x in se)<1:continue
            for g in S.nb(k[i])&S.nb(k[j]):
                if g in k or F['art'][g]!=2 or F['routen'][g] or g in S.ort:continue
                c=(ganz(A[y].get(sp))<w,abs(float(F['z'][g])-h[0]))
                if best is None or c<best[0]:best=(c,i,j,g,y)
    if best is None:return False
    _,i,j,g,y=best;alle=[q for q in S.routen if q.get('felder')==k];alt=k[i:j+1]
    for q in alle:
        s_=S.LS.lage(q);S.KE.verlegen(S,q,dict(felder=[alt[0],g,alt[-1]],alt=alt,abschnitte=[s_[i],y,s_[j]],verschoben=[],stelle='Schwerste Stelle',hinweis='Nachtrag 01.01.2027 (FIX-13 E): Die schwerste Stelle lag auf einem Wegfeld, sie liegt jetzt auf einem eigenen Feld in der Kletterei, Lage geschätzt.'),[])
    b=A[y];S.setze(g,dict(b,gefahr=None),w if sp=='fels' else ganz(b.get('fels')),w if sp=='eis' else ganz(b.get('eis')));return S.maxwert(r)[0 if sp=='fels' else 1]==w
def rueck_wert(S,r,ohne=None):
    """Eine Kletterroute, deren schwerste Stelle auf einem Wegfeld lag: die Stelle rückt auf das steilste Feld in dem Abschnitt, der sie nennt. Nennt keiner sie, war der Wert nur vom Gelände abgelesen und sinkt mit"""
    F=S.F
    for sp in ('fels','eis'):
        w=ganz(r['wert_'+sp]);ist=S.maxwert(r)[0 if sp=='fels' else 1]
        if ist==w:continue
        if ist>w:      # eine andere Route hat hier ihre schwere Stelle bekommen: nirgends schwerer als ihr Grad
            for b in r['abschnitte']:
                for f in r['felder'][b['felder_von']:b['felder_bis']+1] if not b.get('abseilen') else []:
                    if F[sp][f]>w and F['art'][f]==2:
                        nf,ne=(w,int(F['eis'][f])) if sp=='fels' else (int(F['fels'][f]),w);S.setze(f,dict(baustein=None),*((nf,ne) if max(nf,ne)>0 else (1,0)))
            ist=S.maxwert(r)[0 if sp=='fels' else 1]
            if ist==w:continue
        m=[(b,f) for b in r['abschnitte'] if not b.get('abseilen') and ganz(b.get(sp))>=w for f in r['felder'][b['felder_von']:b['felder_bis']+1] if f!=ohne and F['art'][f] in (1,2) and f not in S.ort]
        gut=lambda m:[(b,f) for b,f in m if all(ganz(q['wert_'+sp])>=w and not ist_weg(a) for q,a in S.ueber(f,r))]
        m=gut(m)
        if not m and w>=AB:      # alle Felder der Stelle teilt sie mit leichteren Routen: das nächste eigene Feld in der Kletterei zählt
            for weniger in (1,2,3):
                m=m or gut([(b,f) for b in r['abschnitte'] if not b.get('abseilen') and not ist_weg(b) and ganz(b.get(sp))>=max(w-weniger,2) for f in r['felder'][b['felder_von']:b['felder_bis']+1] if f!=ohne and F['art'][f]==2 and f not in S.ort])
        if not m and w>=AB:      # die Stelle hat auf der Karte kein eigenes Feld: das nächste in der Höhe, das nur zur Kletterei gehört
            h=[(ganz(b['von'])+ganz(b['bis']))/2 for b in r['abschnitte'] if not b.get('abseilen') and not ist_weg(b) and ganz(b.get(sp))>=w]
            x=gut([(b,f) for b in r['abschnitte'] if not b.get('abseilen') and not ist_weg(b) and wert(b)>=2 for f in r['felder'][b['felder_von']:b['felder_bis']+1] if f!=ohne and F['art'][f]==2 and f not in S.ort]) if h else []
            if x:m=[min(x,key=lambda t:abs(float(F['z'][t[1]])-h[0]))]
        if not m:
            if any(ganz(b.get(sp))>=w and not b.get('abseilen') and not ist_weg(b) for b in r['abschnitte']):
                if w>=AB and nebenfeld(S,r,sp,w):continue
                if w>=AB and eigene_felder(S,r,True) and S.maxwert(r)[0 if sp=='fels' else 1]==w:continue
                return False
            r['wert_'+sp]=ist;continue
        b,f=max(m,key=lambda t:(F['art'][t[1]]==2,int(F[sp][t[1]]),int(F['steil'][t[1]])));o='eis' if sp=='fels' else 'fels';v={sp:w,o:int(F[o][f])};S.setze(f,dict(b,gefahr=None),v['fels'],v['eis'])
    return S.hat_wert(r)
def richte(o,P,probe=False):
    t0=time.time();P=os.path.abspath(P);d=os.path.join(P,o)+'/';F=PK.felder(d);R=json.load(open(d+'routen.json',encoding='utf8'))
    if not funde(F,R):print(o,'nichts zu tun');return dict(karte=o)
    import routen_nachtragen as RN,karten_eichen as KE,linien_steil as LS,widerspruch as WI
    import subprocess;hol='''import sys,json;sys.path.insert(0,sys.argv[1]);import laden;D=laden._dateien();k=[q for q in D if json.load(open(D[q],encoding='utf8')).get('ordner')==sys.argv[2]];K=laden.konfig(k[0]);K.pop('_wege',None);print('@@'+json.dumps(dict(K=K,datei=D[k[0]]),default=str))'''
    q=subprocess.run([sys.executable,'-c',hol,os.path.join(H,'programm'),o],capture_output=True,text=True);J=json.loads(q.stdout.split('@@',1)[1]) if '@@' in q.stdout else dict(K={},datei=None)
    S=RN.Karte(None,d,J);F=S.F;F0={k:v.copy() for k,v in F.items()};alt=S.pruefe([],set());W0={r['id']:(r['wert_fels'],r['wert_eis']) for r in S.routen};kaputt={r['id'] for r in S.routen if r.get('felder') and not S.hat_wert(r)}
    S.X=np.c_[F['x'],F['y'],F['z']].astype(float);S.verlegt=[];S.gesenkt=[];S.versucht=set();S.ort={x['feld'] for x in S.orte if x.get('feld') is not None}
    class G:pass
    G=G();G.X=S.X;G.T=S.T;G.u=S.K['ursprung'];G.gipfel={int(x['feld']) for x in S.orte if x['art']=='gipfel' and x.get('feld') is not None}
    vor=len(funde(F,S.routen));routen={r['id'] for r,*_ in funde(F,S.routen)};rest=len({r['id'] for r,b,_,_ in funde(F,S.routen)});fn=LS.fest_namen();neu=set();melde=[];KE.recherche()
    S.eig={r['id'] for r in S.routen if r['id'] in routen and eigene_felder(S,r)};S.eigen=len(S.eig);S.KE=KE;S.LS=LS
    for r in sorted(S.routen,key=lambda r:0 if 'NORMAL' in r['id'] or 'LEICHTESTER' in r['id'] else 1):
        if r['id'] in routen:verlege_route(S,KE,LS,G,r,fn.get(r['id'],set()),neu,melde)
    for m in range(4):
        n,bleibt=senke(S,melde)
        for r in S.routen:
            if r.get('felder') and r['id'] not in kaputt and not S.hat_wert(r):
                if not rueck_wert(S,r):melde.append('Wert von %s passt nicht: %s statt %s'%(r['name'],S.maxwert(r),(r['wert_fels'],r['wert_eis'])))
        if not n:break
    for r in S.routen:      # ein Feld, das auch zu einer Kletterstelle gehört, bleibt Kletterfeld, aber so leicht, dass man dort geht
        for b in r['abschnitte'] if r.get('felder') else []:
            if b.get('abseilen') or wert(b)<AB:continue
            for f in r['felder'][b['felder_von']:b['felder_bis']+1]:
                if F['art'][f] in (0,1) and f not in S.ort and (F0['art'][f]==2 or r['id'] in S.eig) and form_gut(S,f):S.setze(f,dict(baustein=None),*((1,0) if ganz(b.get('fels')) else (0,1)))
    for f in np.flatnonzero((F['art']==1)&(F0['art']==2)):      # ein schmales Feld, auf dem man jetzt geht, hat als Weg die richtige Form
        if f not in S.ort and not form_gut(S,f):F['art'][f]=0;F['boden'][f]=8;F['baustein'][f]=0;F['fels'][f]=F['eis'][f]=0
    for r in S.routen:
        if r.get('folgt') and not r.get('felder'):
            q=next((x for x in S.routen if x['id']==r['folgt']),None)
            if q is not None and W0[r['id']]==W0.get(q['id']):r['wert_fels'],r['wert_eis']=q['wert_fels'],q['wert_eis']
    g=np.zeros(S.n,bool)
    for k in ('fels','eis','griffe','haken','baustein','art','routen'):g|=F[k]!=F0[k]
    waende={int(w)-1 for w in np.unique(F['wand'][g]) if w};S.sperren(waende,melde)
    Fe=[x for x in S.pruefe([],waende) if x not in alt];L=funde(F,S.routen)
    z=dict(karte=o,vorher=vor,routen=len(routen),verlegt=S.verlegt,gesenkt=S.gesenkt,eigen=S.eigen,rest=[(r['id'],b['name'],int(f)) for r,b,_,f in L],felder=int(g.sum()),fehler=Fe,melde=sorted(set(melde)),werte=[(r['id'],r['name'],W0[r['id']],(r['wert_fels'],r['wert_eis'])) for r in S.routen if W0[r['id']]!=(r['wert_fels'],r['wert_eis'])])
    if not probe and not Fe:
        ix=os.path.join(P,'index.json');merk={f:open(f,'rb').read() for f in (ix,d+'massiv.json') if os.path.exists(f)};z['dateien']=[x for x in S.schreibe(None) if x!='massiv.json']
        for f,b in merk.items():open(f,'wb').write(b)
    os.makedirs('/tmp/ww',exist_ok=True);json.dump(z,open('/tmp/ww/%s.json'%o,'w'),ensure_ascii=False,default=int)
    print('%s: %d Felder auf %d Routen, %d Stücke verlegt, %d Felder gesenkt (%d verschiedene), Rest %d, %d Routen mit neuem Wert, %d s %s'%(o,vor,len(routen),len(S.verlegt),len(S.gesenkt),len({x[3] for x in S.gesenkt}),len(L),len(z['werte']),time.time()-t0,'NEIN '+str(Fe[:5]) if Fe else ''),flush=True)
    for m in z['melde'][:5]:print('   ',m)
    return z
if __name__=='__main__':
    a=sys.argv[1:];P=a[a.index('--projekt')+1] if '--projekt' in a else os.path.join(H,'..','..','mountain-master-maps');K=[os.path.basename(x.rstrip('/')) for x in a if os.path.basename(x.rstrip('/')).startswith('massiv_')] or sorted(os.path.basename(x) for x in glob.glob(os.path.join(P,'massiv_*')) if os.path.exists(x+'/routen.json'))
    if a[0]=='richte':sys.exit(1 if any(richte(o,P,'--probe' in a).get('fehler') for o in K) else 0)
    n=m=0;wo=[]
    for o in K:
        L=funde(PK.felder(os.path.join(P,o)),json.load(open(os.path.join(P,o,'routen.json'),encoding='utf8')))
        if L:n+=len(L);m+=len({r['id'] for r,*_ in L});wo.append(o);print('%s  %d Felder, %d Routen'%(o,len(L),len({r['id'] for r,*_ in L})))
    print(len(K),'Karten,',n,'Kletterfelder auf Wegen,',m,'Routen,',len(wo),'Karten betroffen');sys.exit(1 if n else 0)

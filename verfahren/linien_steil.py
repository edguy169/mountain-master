"""Folgeauftrag KARTEN-E (26.12.2026): Linien, die in der Karte viel steiler laufen als in der Recherche.
    python3 verfahren/linien_steil.py suche [KARTE ...] [--merken]    sucht für jede Stelle sanfteres Gelände daneben, mit --merken steht der Vorschlag danach in karten_eichen_wege.json
Berichtigt wird danach mit karten_eichen.py richte KARTE. Verschoben wird nur zwischen festen Punkten: Einstieg, Gipfel, belegte Wegpunkte, Abseilstellen und Pendel bleiben auf der Linie.
Angenommen wird ein neues Stück nur, wenn alles stimmt: Neigung höchstens 15 Grad über der Recherche, höchstens 300 m neben der alten Linie, kein großer Umweg, kein Auf und Ab,
kein neues gemeinsames Feld und keine neue Kreuzung mit einer anderen Route (läuft eine auf genau demselben Stück, geht sie mit), die Nachbarabschnitte bleiben so steil, wie sie sind, und ein Grat bleibt ein Grat, eine Rinne eine Rinne."""
import sys,os,json,glob,heapq,numpy as np
from scipy.spatial import cKDTree
from pyproj import Transformer
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import karten_eichen as KE
T,PK=KE.T,KE.PK
WEIT=300.;MEHR=15
GRAT_GEMEINSAM=False      # erst mit Freigabe: eine Linie darf auf einem Grat bis zu drei Felder einer Route dazubekommen, die dort schon mitläuft
FEST=('belegt','genau','ca','True',True)
def fest_namen():
    """Wegpunkte, die in der Recherche belegt sind, je Route"""
    aus={}
    for f in glob.glob(os.path.join(KE.RE,'*','*.json')):
        try:D=json.load(open(f,encoding='utf8'))
        except ValueError:continue
        if isinstance(D,dict):
            for r in D.get('routen',[]):
                if isinstance(r,dict) and r.get('id'):aus.setdefault(r['id'],set()).update(p['name'] for p in r.get('wegpunkte') or [] if p.get('genau') in FEST)
    return aus
class Gegend:
    def __init__(s,o):
        d=os.path.join(KE.KP,o)+'/';s.o=o;s.F=F=PK.felder(d);N=PK.nachbarn(d);K=json.load(open(d+'massiv.json',encoding='utf8'));s.u=K['ursprung'];s.T=Transformer.from_crs(4326,K['epsg'],always_xy=True);s.R=[r for r in json.load(open(d+'routen.json',encoding='utf8')) if r.get('felder')];n=len(F['z'])
        a=np.r_[N['a'],N['b']].astype(np.int64);b=np.r_[N['b'],N['a']].astype(np.int64);k=np.argsort(a,kind='stable');s.b=b[k];s.st=np.searchsorted(a[k],np.arange(n+1))
        s.X=np.c_[F['x'],F['y'],F['z']].astype(float);s.steil=F['steil'].astype(float);s.baum=cKDTree(s.X[:,:2]);s.auf={}
        for q,r in enumerate(s.R):
            for f in r['felder']:s.auf.setdefault(f,set()).add(q)
        s.wege=set(np.flatnonzero(F['art']==0).tolist());s.gesperrt=set(np.flatnonzero(F['art']==3).tolist())|{int(x['feld']) for x in json.load(open(d+'orte.json',encoding='utf8')) if x.get('feld') is not None and x['art']=='gipfel'}
    def nb(s,f):return s.b[s.st[f]:s.st[f+1]].tolist()
    def ruecken(s,k):
        """wie viel höher (Grat) oder tiefer (Rinne) die Felder liegen als ihre Umgebung in 90 m"""
        w=[]
        for f in k:
            q=[g for g in s.baum.query_ball_point(s.X[f,:2],90.) if g!=f];w.append(s.X[f,2]-np.mean(s.X[q,2]) if q else 0.)
        return float(np.mean(w))
def lage(r):
    """zu jedem Glied der Kette sein Abschnitt (-1 ohne)"""
    s=[-1]*len(r['felder'])
    for x,b in enumerate(r['abschnitte']):
        for q in range(b['felder_von'],b['felder_bis']+1):s[q]=x
    return s
def kreuzt(A,B,ohne=None):
    """Zahl der Kreuzungen zweier Linien in der Draufsicht, wo sie sich auch in der Höhe treffen (25 m). ohne: Mitten der Felder, die beide schon teilen, dort liegen sie ohnehin beieinander"""
    A,B=np.asarray(A,float)[:,:3],np.asarray(B,float)[:,:3]
    if len(A)<2 or len(B)<2:return 0
    lo,hi=A.min(0)-1,A.max(0)+1;p,q=B[:-1],B[1:];m=((np.maximum(p,q)>=lo)&(np.minimum(p,q)<=hi)).all(1);p,q=p[m],q[m];n=0
    for a,b in zip(A[:-1],A[1:]):
        d=b[:2]-a[:2];e=q[:,:2]-p[:,:2];det=d[0]*e[:,1]-d[1]*e[:,0]
        with np.errstate(all='ignore'):
            w=p[:,:2]-a[:2];t=(w[:,0]*e[:,1]-w[:,1]*e[:,0])/det;u=(w[:,0]*d[1]-w[:,1]*d[0])/det;z=np.abs(a[2]+t*(b[2]-a[2])-(p[:,2]+u*(q[:,2]-p[:,2])));m_=(abs(det)>1e-9)&(t>0)&(t<1)&(u>0)&(u<1)&(z<25)
        if ohne is not None and len(ohne) and m_.any():m_[m_]=np.array([np.linalg.norm(ohne-(a+v*(b-a)),axis=1).min()>30 for v in t[m_]])
        n+=int(m_.sum())
    return n
def pfad(G,a,b,alt,ziel,verboten,steif):
    X,S=G.X,G.steil;ob=cKDTree(X[alt][:,:2]);ri=np.sign(X[b,2]-X[a,2]);D={a:0.};V={};q=[(0.,a)];fern={}
    while q:
        d,f=heapq.heappop(q)
        if f==b:break
        if d>D[f]:continue
        for g in G.nb(f):
            if g in verboten and g!=b:continue
            if g not in fern:fern[g]=ob.query(X[g,:2])[0]
            if fern[g]>WEIT:continue
            dz=(X[g,2]-X[f,2])*ri;l=float(np.linalg.norm(X[f]-X[g]));e=d+l*(1+(max(0.,S[g]-ziel-5)/12.)**2*steif)+(-3*dz if dz<0 else 0)
            if e<D.get(g,1e18):D[g]=e;V[g]=f;heapq.heappush(q,(e,g))
    if b not in V:return None
    p=[b]
    while p[-1]!=a:p.append(V[p[-1]])
    return p[::-1]
laenge=lambda X,k:float(np.linalg.norm(np.diff(X[k],axis=0),axis=1).sum())
verlust=lambda X,k:float(np.clip(-np.diff(X[k][:,2])*np.sign(X[k[-1],2]-X[k[0],2]),0,None).sum())
def zuordnen(X,p,alt,sek):
    """Abschnitt je neuem Feld: wie weit man auf der alten Strecke gekommen ist, nach der Höhe und der Lage, nie zurück"""
    A=X[alt];Q=[];lo=0
    for f in p:d=np.hypot(A[:,0]-X[f,0],A[:,1]-X[f,1])*.5+abs(A[:,2]-X[f,2]);d[:lo]=1e9;lo=int(d.argmin());Q.append(sek[lo])
    Q[0],Q[-1]=sek[0],sek[-1];return Q
def dreh(G,k):
    """mittlere Himmelsrichtung der Hänge (Spalte richtung zählt halbe Grad)"""
    w=np.radians(G.F['richtung'][k].astype(float)*2);return np.exp(1j*w).mean()
def pruefe(G,r,k,sek,i,j,p,x,ab,erlaubt,geteilt=False):
    """None, wenn das neue Stück p statt k[i..j] taugt, sonst der Grund"""
    X,S=G.X,G.steil;alt=k[i:j+1];neu=zuordnen(X,p,alt,sek[i:j+1]);sg=T.ganz(ab[x]['steil_grad'])
    if len(set(k[:i]+p+k[j+1:]))<len(k[:i]+p+k[j+1:]):return 'kreuzt sich selbst',neu
    if set(sek[i:j+1])-set(neu):return 'ein Abschnitt verliert alle Felder',neu
    voll=lambda y:[f for f,q in zip(k[:i],sek[:i]) if q==y]+[f for f,q in zip(p,neu) if q==y]+[f for f,q in zip(k[j+1:],sek[j+1:]) if q==y]
    for y in set(neu):
        if y<0 or y not in ab:continue
        m1=np.median(S[voll(y)]);m0=np.median(S[[f for f,q in zip(k,sek) if q==y]]);w=T.ganz(ab[y].get('steil_grad'))
        if y==x:
            if geteilt:
                m1=np.median(S[[f for f,q in zip(p,neu) if q==x]]);m0=np.median(S[[f for f,q in zip(alt,sek[i:j+1]) if q==x]])
                if m0<=sg+MEHR:return 'steil',neu
            G.tief.append(int(m1))
            if m1>sg+MEHR:return 'steil',neu
        elif w and ((m1>max(m0+3,w+MEHR)) or (m1<m0-10 and m1<w-10)):return 'verdirbt einen Nachbarabschnitt',neu
    if laenge(X,p)>1.8*laenge(X,alt)+60:return 'Umweg',neu
    if verlust(X,p)>verlust(X,alt)+40:return 'Auf und Ab',neu
    bau=str(ab[x].get('baustein'));t=ab[x]['name'].lower();weg=float(cKDTree(X[alt][:,:2]).query(X[p][:,:2])[0].max())
    if weg>100 and sg>=30:
        a_,b_=dreh(G,alt),dreh(G,p)
        if abs(a_)>.5 and abs(b_)>.5 and abs(np.angle(a_/b_))>np.radians(60):return 'andere Bergseite',neu
    if bau in ('Felsgrat','Firngrat') or 'grat' in t.split(' zum ')[0].split(' zur ')[0]:
        if (weg>60 and G.ruecken(p)<G.ruecken(alt)+3) or G.ruecken(p)<G.ruecken(alt)-6 or G.F['grat'][p].astype(bool).mean()<G.F['grat'][alt].astype(bool).mean()-.15:return 'Grat',neu
    elif bau=='Rinne':
        if G.ruecken(p)>G.ruecken(alt)+6:return 'Rinne',neu
    A=np.array(r['linie'],float);t0=int(np.linalg.norm(A-X[alt[0]],axis=1).argmin());t1=t0+int(np.linalg.norm(A[t0:]-X[alt[-1]],axis=1).argmin());davor,danach=A[max(0,t0-1):t1+2],np.vstack([A[max(0,t0-1):t0],X[p],A[t1+1:t1+2]])
    for q,o in enumerate(G.R):
        if q in erlaubt:continue
        g=sorted(set(k)&set(o['felder']));g=X[g] if g else None
        if kreuzt(danach,o['linie'],g)>kreuzt(davor,o['linie'],g):return 'kreuzt eine andere Route',neu
    return None,neu
def teilt(k,alt):
    """läuft eine andere Route auf genau demselben Stück? Dann geht sie mit"""
    return alt[0] in k and k[k.index(alt[0]):k.index(alt[0])+len(alt)]==alt
def schneide(G,q,alt):
    """Ein Grat hat nur eine Schneide: Felder einer anderen Route, die vorher und nachher schon auf demselben Gratstück mitläuft. Höchstens drei davon darf die Linie dazubekommen"""
    f_=set();r_=set()
    for o in {o for f in alt for o in G.auf[f]}-{q}:
        k=G.R[o]['felder'];g=[k.index(f) for f in alt if f in k]
        if len(g)>=2:f_|=set(k[min(g):max(g)+1]);r_.add(o)
    return f_,r_
def eine(G,q,x,fn,frei=False,teilen=False):
    """sucht für Abschnitt x der Route q. Rückgabe (Vorschlag oder None, Gründe)"""
    r=G.R[q];k=r['felder'];sek=lage(r);X=G.X;ab={}
    for y,b in enumerate(r['abschnitte']):
        a=next((a for _,a in KE.abschnitte(dict(r,abschnitte=[b]))),None)
        if a is not None:ab[y]=a
    halt={0,len(k)-1}
    for y,b in enumerate(r['abschnitte']):
        if b.get('abseilen') and b['felder_bis']>=b['felder_von']:halt|=set(range(max(0,b['felder_von']-1),min(len(k),b['felder_bis']+2)))
    for p in r.get('pendel') or []:halt|={p['glied'],p['glied']+1}
    for i,(a,b) in enumerate(zip(k,k[1:])):
        if b not in G.nb(a):halt|={i,i+1}
    Pk=X[k];namen=[]
    for w in r['wegpunkte'][1:-1]:
        if w.get('genau') in FEST or w['name'] in fn.get(r['id'],()):
            i=int((np.hypot(Pk[:,0]-w['x'],Pk[:,1]-w['y'])+.3*abs(Pk[:,2]-w['z'])).argmin());halt.add(i);namen.append((i,w['name']))
    v,b_=r['abschnitte'][x]['felder_von'],r['abschnitte'][x]['felder_bis'];sg=T.ganz(ab[x]['steil_grad']);gr={};best=None;tief=G.tief=[]
    innen=[n for i,n in namen if v<=i<=b_]
    mehr=set()
    if teilen:      # wo eine andere Route dazukommt oder abzweigt: beide Stücke zählen für sich, das gemeinsame geht gemeinsam
        for t in range(v,b_):
            a_,c_=G.auf[k[t]],G.auf[k[t+1]]
            if a_!=c_:mehr.add(t if len(a_)>len(c_) else t+1)
        halt|=mehr
    grenzen=sorted(halt|{v,b_});stuecke=[(a,b) for a,b in zip(grenzen,grenzen[1:]) if a>=v and b<=b_ and b-a>=2]
    for a,b in stuecke:
        # jedes Stück zwischen festen Punkten, auch etwas über den Abschnitt hinaus
        for vo in (0,2,5,10,20):
            for na in (0,2,5,10,20):
                i,j=a,b
                while i>a-vo and i not in halt:i-=1
                while j<b+na and j not in halt:j+=1
                if (vo and i==a) or (na and j==b):continue
                alt=k[i:j+1]
                drin={o for f in alt for o in G.auf[f]};mit={o for o in drin if o!=q and teilt(G.R[o]['felder'],alt)}
                auch,dabei=schneide(G,q,alt) if GRAT_GEMEINSAM and 'grat' in str(ab[x].get('baustein')).lower() else (set(),set())
                for steif in (.5,2.,8.):
                    p=pfad(G,k[i],k[j],alt,sg,(set(k)-set(alt))|G.gesperrt if frei else Sperre(G,mit|{q},(set(k)-set(alt))|(G.wege-set(alt) if any(max(T.ganz(ab[y].get('fels')),T.ganz(ab[y].get('eis')))>=3 for y in set(sek[i:j+1]) if y in ab) else set()),alt,auch),steif)
                    if p is None or p==alt:g='kein anderer Weg frei' if p is None else 'steil';gr[g]=gr.get(g,0)+1;continue
                    g,neu=pruefe(G,r,k,sek,i,j,p,x,ab,range(len(G.R)) if frei else mit|{q}|dabei,len(stuecke)>1)
                    if g:gr[g]=gr.get(g,0)+1;continue
                    if not frei and len(set(p)&auch-set(alt))>3:g='das sanftere Gelände gehört schon einer anderen Route';gr[g]=gr.get(g,0)+1;continue
                    if any(len(set(p[1:-1])&(set(G.R[o]['felder'])-set(alt))) for o in mit):gr['kreuzt sich selbst']=gr.get('kreuzt sich selbst',0)+1;continue
                    med=float(np.median(G.steil[p]));w=(abs(med-sg)>MEHR,len(alt)+laenge(X,p)/60+max(0,med-sg-5)+float(cKDTree(X[alt][:,:2]).query(X[p][:,:2])[0].max())/8)
                    if best is None or w<best[0]:best=(w,i,j,p,neu,mit)
    return best,gr,innen,ab,sek
class Sperre:
    """Felder, auf die das neue Stück nicht darf: jede andere Route, die nicht mitgeht, der Rest der eigenen Linie, fremde Gipfel, Wasser"""
    def __init__(s,G,mit,eigen,alt,auch=()):s.G,s.d,s.e,s.a=G,mit,eigen,set(alt)|set(auch)
    def __contains__(s,f):return f not in s.a and (f in s.e or f in s.G.gesperrt or bool(s.G.auf.get(f,set())-s.d))
def steil(G):
    """alle Stellen einer Karte: [(Route, Abschnitt, Soll, Mitte jetzt)]"""
    return [(q,x,sg,m) for q,r in enumerate(G.R) for x,sg,m in T.zu_steil(G.F,r,{y:next((a for _,a in KE.abschnitte(dict(r,abschnitte=[b]))),None) for y,b in enumerate(r['abschnitte'])})]
def karte(o):
    fn=fest_namen();G=Gegend(o);aus=[];um=[]
    L=steil(G);L.sort(key=lambda t:0 if any(w in G.R[t[0]]['id'] for w in ('LEICHTESTER','NORMAL')) else 1);X=G.X
    for q,x,sg,m0 in L:
        r=G.R[q];ist=lambda:int(np.median(G.steil[r['felder'][r['abschnitte'][x]['felder_von']:r['abschnitte'][x]['felder_bis']+1]]))
        if ist()<=sg+MEHR:aus.append(dict(karte=o,route=r['id'],titel=r['name'],x=x,name=r['abschnitte'][x]['name'],sg=sg,vorher=m0,jetzt=ist(),grund=None,weg=None,mit=0));continue      # mit einer anderen Stelle zusammen gelöst
        z=None
        for mal in range(8):      # feste Punkte teilen den Abschnitt, dann kommt ein Stück nach dem anderen dran
            b,gr,innen,ab,sek=eine(G,q,x,fn)
            if b is None:
                b2=eine(G,q,x,fn,False,True)
                if b2[0] is not None:b=b2[0]
            if z is None:z=dict(karte=o,route=r['id'],titel=r['name'],x=x,name=r['abschnitte'][x]['name'],sg=sg,vorher=m0,gruende=gr,belegt=innen,bau=ab[x].get('baustein'),weg=0,mit=0,stuecke=0)
            if b is None:break
            _,i,j,p,neu,mit=b;alt=r['felder'][i:j+1];z['stuecke']+=1;z['weg']=max(z['weg'],int(cKDTree(X[alt][:,:2]).query(X[p][:,:2])[0].max()));z['mit']=max(z['mit'],len(mit))
            for o_ in [q]+sorted(mit):
                s=G.R[o_];t=s['felder'].index(alt[0]);se=lage(s);n_=neu if o_==q else zuordnen(X,p,alt,se[t:t+len(alt)]);v_,d_=punkte(G,s,alt,p,fn.get(s['id'],()))
                um.append(dict(route=s['id'],von=int(alt[0]),bis=int(alt[-1]),alt=[int(f) for f in alt],felder=[int(f) for f in p],abschnitte=[int(v) for v in n_],stelle=r['abschnitte'][x]['name'],soll=sg,vorher=m0,verschoben=v_,dazu=d_));umhaengen(G,o_,t,t+len(alt)-1,p,n_)
            if ist()<=sg+MEHR:break
        z['sanftest']=min(G.tief) if G.tief else None
        if ist()>=sg+T.ZU_STEIL and eine(G,q,x,fn,True)[0]:gr={'das sanftere Gelände gehört schon einer anderen Route':1}
        z['jetzt']=int(np.median(G.steil[r['felder'][r['abschnitte'][x]['felder_von']:r['abschnitte'][x]['felder_bis']+1]]));z['grund']=None if z['jetzt']<sg+T.ZU_STEIL else (max(gr,key=gr.get) if gr else 'zwischen festen Punkten');aus.append(z)
    return aus,um
def punkte(G,r,alt,p,fest):
    """geschätzte Wegpunkte des alten Stücks auf das neue, dazu Zwischenpunkte, damit auch ein Neubau dort entlanggeht. Rückgabe (verschoben, dazu)"""
    X=G.X;von=[];dazu=[];A=X[alt];Q=X[p];P=X[r['felder']];ort=lambda f:[round(v,6) for v in G.T.transform(G.u[0]+X[f,0],G.u[1]-X[f,1],direction='INVERSE')[::-1]]
    platz=lambda w:int((np.hypot(P[:,0]-w['x'],P[:,1]-w['y'])+.3*abs(P[:,2]-w['z'])).argmin());i=r['felder'].index(alt[0]);j=i+len(alt)-1;vor=r['wegpunkte'][0];belegt=[]
    for w in r['wegpunkte'][1:-1]:
        q=platz(w)
        if q<=i:vor=w
        if not i<q<j or w.get('genau') in FEST or w['name'] in fest:continue
        f=p[1+int((abs(Q[1:-1,2]-w['z'])+.3*np.hypot(Q[1:-1,0]-w['x'],Q[1:-1,1]-w['y'])).argmin())] if len(p)>2 else p[0];la,lo=ort(f);alt_=[w['name'],w['z']];w.update(x=round(float(X[f,0]),1),y=round(float(X[f,1]),1),lat=la,lon=lo);von.append(dict(name=alt_[0],z=alt_[1],lat=la,lon=lo,x=w['x'],y=w['y']));belegt.append(p.index(f))
    if not von and laenge(X,p)>100:
        for t in sorted({len(p)//3,2*len(p)//3}-{0}):f=p[t];la,lo=ort(f);dazu.append(dict(nach=vor['name'],nach_z=vor['z'],lat=la,lon=lo,z=int(X[f,2])))
    return von,dazu
def umhaengen(G,q,i,j,p,neu):
    """neue Kette und neue Abschnitte einer Route, nur im Speicher"""
    r=G.R[q];k=r['felder'];se=lage(r);alt=k[i:j+1];kk=k[:i]+p+k[j+1:];ss=se[:i]+list(neu)+se[j+1:];r['felder']=kk
    for x,b in enumerate(r['abschnitte']):h=[t for t,y in enumerate(ss) if y==x];b['felder_von'],b['felder_bis']=(h[0],h[-1]) if h else (0,-1)
    for y in r.get('pendel') or []:
        if y['glied']>=j:y['glied']+=len(p)-len(alt)
    A=np.array(r['linie'],float);t0=int(np.linalg.norm(A-G.X[alt[0]],axis=1).argmin());t1=max(t0,t0+int(np.linalg.norm(A[t0:]-G.X[alt[-1]],axis=1).argmin()));r['linie']=r['linie'][:t0]+G.X[p].tolist()+r['linie'][t1+1:]
    for f in alt:G.auf[f].discard(q)
    for f in kk:G.auf.setdefault(f,set()).add(q)
if __name__=='__main__':
    from multiprocessing import Pool
    L=[a for a in sys.argv[2:] if not a.startswith('--')] or sorted({z['karte'] for z in json.load(open('/tmp/steil1.json'))});KE.recherche()
    with Pool(2) as P:Z=list(P.imap(karte,L,chunksize=1))
    json.dump([a for a,_ in Z],open('/tmp/linien_stellen.json','w'),ensure_ascii=False,indent=0);W=os.path.join(H,'karten_eichen_wege.json')
    if '--merken' in sys.argv:
        J=json.load(open(W,encoding='utf8'))
        for o,(_,u) in zip(L,Z):
            if u or o in J:J[o]=[v for v in J.get(o,[]) if not v.get('felder')]+u
        open(W,'w',encoding='utf8').write('{\n'+',\n'.join(' %s: [\n%s\n ]'%(json.dumps(o),',\n'.join('  '+json.dumps(v,ensure_ascii=False) for v in u)) for o,u in J.items() if u)+'\n}\n')
    A=[z for a,_ in Z for z in a];import collections;print(len(A),'Stellen,',sum(z['grund'] is None for z in A),'gelöst',collections.Counter(z['grund'] for z in A))

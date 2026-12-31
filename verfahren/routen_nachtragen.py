"""Schritt 4d: Routen in die fertige Karte nachtragen, ohne sie neu zu bauen.
    python3 verfahren/routen_nachtragen.py NN            vergleicht die Recherche mit der Karte und ändert nur neue, geänderte und weggefallene Routen
    python3 verfahren/routen_nachtragen.py NN --probe    dasselbe, schreibt aber nichts
    python3 verfahren/routen_nachtragen.py ORDNER --projekt ../mountain-master-maps [--geaendert BASIS.json]   Karte aus dem gemeinsamen Programm, gesucht nach dem Ordner. Neu gerechnet werden nur die Routen,
        deren Lage anders ist als in BASIS.json (Lagen vor der Berichtigung, schreibt routen_glatt.py basis). Mit --nur=TEXT nur Routen, deren Name oder Kennung TEXT enthält
    python3 verfahren/routen_nachtragen.py NN --stand [STAND [DATEI]]   merkt sich die Recherche (aus einem Git-Stand) als eingebaut, ohne etwas zu ändern

Was eingebaut ist, steht in recherche_stand.json neben der Karte: je Route drei Kennzahlen (Linie, Werte, übrige Angaben). Weicht die Recherche davon ab, wird die Route angefasst.
Der Verlauf geht über die vorhandenen Felder. Werte ändern sich nur auf der Route. Geteilt wird ein Feld nur, wenn zwei Routen dort mindestens einen Punkt auseinanderliegen oder
mitten im Feld ein Abschnitt mit anderem Wert beginnt, und nur, wenn beide Teile die Formregeln halten. Alle alten Feldnummern bleiben, neue Felder stehen am Ende.
Die Spalte wand sagt, zu welchem Netz ein Feld gehört. felder_von und felder im Kopf eines Netzes nennen nur die Felder vom Bau.
Lagen: Gerechnet wird mit den Punkten, mit denen auch der Bau rechnet (Recherche samt allen Berichtigungen der Konfig, programm/recherche.py), nie mit den rohen Lagen. Verschiebt sich eine Linie irgendwo um mehr als 100 m,
ohne dass sich dort die Lage in der Recherche geändert hat oder ein Zacken war, bleibt die Route, wie sie ist, und wird gemeldet.
Geprüft wird vor dem Schreiben: Kette ohne Lücke, schwerste Stelle, Form der geteilten Felder, alle Regeln aus widerspruch.py, keine Wand zu leicht, keine gleichen Routen (P336).
Ist etwas falsch, bleibt die Karte, wie sie ist."""
import sys,os,json,gzip,struct,math,glob,hashlib,subprocess,time,types,heapq,numpy as np,cv2
from scipy.spatial import cKDTree
from scipy import ndimage as ndi
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import packung as PK,form,bau as B,widerspruch as WI,pendel as PE,pruefen as PR,io
from pruefen import Daten
from laden import konfig
from pyproj import Transformer
LEER=0xFFFFFFFF
# ---------- was steht in der Recherche, was ist eingebaut ----------
def kennzahlen(r):
    h=lambda x:hashlib.sha256(json.dumps(x,sort_keys=True,ensure_ascii=False).encode()).hexdigest()[:16]
    li=[[(p['lat'],p['lon'],p['z']) for p in r['wegpunkte']],r.get('verlauf'),r.get('folgt') or r.get('gleich_wie'),[(a['von_z'],a['bis_z']) for a in r['abschnitte']]]+([r['pendel']] if r.get('pendel') else [])
    we=[[{k:a.get(k) for k in ('baustein','fels','eis','griffe','haken','fest','markant','gefahr','abseilen','hoehe_m')} for a in r['abschnitte']],r.get('wert_fels'),r.get('wert_eis')]
    ko=[{k:r.get(k) for k in KOPF},[a['name'] for a in r['abschnitte']],[p['name'] for p in r['wegpunkte']]]
    return dict(linie=h(li),werte=h(we),kopf=h(ko))
KOPF=('name','jahr','erstbegeher','art','wichtig','grad_original','grad_uiaa','stufe','quellen','offen');EXTRA=('vor_1963','jahr_genau','endet_unter_gipfel','mixed','rang_bis_1962','frei_bis_1962','linie_art')
KOPF=KOPF+EXTRA
def recherche(nr,stand=None):
    d='recherche/massiv_%02d/'%nr;W=os.path.join(H,'..')
    if stand:
        namen=[n for n in subprocess.run(['git','ls-tree','--name-only',stand,d],capture_output=True,text=True,cwd=W,check=True).stdout.split('\n') if n.endswith('.json') and not n.startswith('"')]
        dat=[json.loads(subprocess.run(['git','show',stand+':'+n],capture_output=True,text=True,cwd=W,check=True).stdout) for n in namen]
    else:dat=[json.load(open(f,encoding='utf8')) for f in sorted(glob.glob(os.path.join(W,d,'*.json')))]
    return [D for D in dat if isinstance(D,dict) and 'routen' in D and 'ziel' in D]
def folgt(D,r):
    """leichtester Weg oder Abstieg, der einer Route folgt (P336), wie in bau.py"""
    leicht=lambda x:str(x['name']).startswith(B.LEICHT_ABSTIEG)
    if not leicht(r):return None
    if r.get('folgt') or r.get('gleich_wie'):z=r.get('folgt') or r.get('gleich_wie')
    else:
        w=sorted((p['lat'],p['lon']) for p in r['wegpunkte']);z=next((o['id'] for o in D['routen'] if o is not r and not leicht(o) and sorted((p['lat'],p['lon']) for p in o['wegpunkte'])==w),None)
    for _ in range(5):
        o=next((o for o in D['routen'] if o['id']==z),None);n=folgt(D,o) if o is not None and o is not r else None
        if not n:break
        z=n
    return z
def festhalten(nr,ordner,routen):
    """nach einem Bau: diese Recherche ist eingebaut (ausgabe.py und stueck.py rufen das auf). Pendel kennt der Bau nicht, sie kommen erst beim nächsten Nachtragen in die Karte (P346)"""
    drin={r['id'] for r in routen};mit={r['id'] for r in routen if r.get('pendel')};s={r['id']:kennzahlen(r if r['id'] in mit else {k:v for k,v in r.items() if k!='pendel'}) for D in recherche(nr) for r in D['routen'] if r['id'] in drin};json.dump(s,open(ordner+'recherche_stand.json','w'),ensure_ascii=False,indent=0,sort_keys=True)
HOLEN='''import sys,os,json;sys.path.insert(0,sys.argv[1]);import laden,recherche as RC,io,contextlib
D=laden._dateien();k=[q for q in D if json.load(open(D[q],encoding='utf8')).get('ordner')==sys.argv[2]]
if not k:json.dump(dict(K=None,R=[],roh=[],datei=None),open(sys.argv[3],'w'));sys.exit()
f=''
with contextlib.redirect_stdout(io.StringIO()):
    K=laden.konfig(k[0]);roh=json.loads(json.dumps(RC.recherche(K,True)))
    try:R=RC.recherche(K)
    except Exception as e:R=[];f=repr(e)[:300]
K.pop('_wege',None);json.dump(dict(K=K,f=f,datei=D[k[0]],roh=roh,R=R),open(sys.argv[3],'w'),default=str)'''
def bau_recherche(ordner):
    """Recherche, wie sie der Bau benutzt, samt Konfig. Eigener Prozess, weil laden.py und bau.py im gemeinsamen Programm gleich heißen. roh: ohne die Berichtigungen der Konfig"""
    t='/tmp/recherche_%d.json'%os.getpid();r=subprocess.run([sys.executable,'-c',HOLEN,os.path.join(H,'programm'),ordner,t],capture_output=True,text=True)
    if not os.path.exists(t):raise RuntimeError('Recherche von %s nicht lesbar: %s'%(ordner,(r.stderr or r.stdout)[-300:]))
    J=json.load(open(t));os.remove(t)
    if J.get('f'):raise RuntimeError('Recherche von %s: %s'%(ordner,J['f']))
    return J
class Karte:
    def __init__(s,nr,O=None,J=None):
        """nr: Karte in massive/ nach der alten Nummer. Oder O: Ordner einer beliebigen Karte, J: bau_recherche dazu"""
        if O:nr=json.load(open(O+'massiv.json'))['nr'];PR.open=lambda f,*a,**k:io.StringIO(json.dumps([dict(nr=nr,ordner=os.path.abspath(O))])) if str(f).endswith('index.json') else open(f,*a,**k)
        s.nr=nr;s.D=Daten(nr);D=s.D;s.O=D.O;s.K=D.kopf;s.J=J;s.kfg=konfig(nr) if J is None else J.get('K') or {};s.n=s.n_alt=D.n;s.F={k:np.array(v) for k,v in D.F.items()};s.routen=D.routen;s.orte=D.orte;s.res=s.K['raster']['res']
        a=np.r_[D.N['a'],D.N['b']].astype(np.int64);b=np.r_[D.N['b'],D.N['a']].astype(np.int64);o=np.argsort(a,kind='stable');s._b=b[o];s._st=np.searchsorted(a[o],np.arange(D.n+1));s.nbx={}
        s.T=Transformer.from_crs(4326,s.K['epsg'],always_xy=True);s.netze={};s.geteilt=[];s.ge_f=set();s.tief=len(s.K['pyramide']['stufen'])-1;s.maske=None
        s.stueck=bool(s.kfg.get('kachel_km'));s.kurz=s.K.get('wandnetze',[]);R=np.frombuffer(open(s.O+s.K['stueck']['rand_felder'],'rb').read(),[('feld','<u4'),('stueck','<u2'),('frei','<u2'),('nachbarfeld','<u4')]) if s.K.get('stueck') else np.zeros(0,[('feld','<u4')])
        s.fest=set(R['feld'].tolist())|{o['feld'] for o in s.orte}      # Randfelder und Felder mit einem Ort werden nie geteilt
        s.liste={w['kurz']:w for w in s.K.get('wandnetze_liste',[])};s.dateien=s.K.get('wandnetze_dateien') or [s.K.get('wandnetze_datei')]
    def lokal(s,la,lo):
        X,Y=s.T.transform(lo,la);u=s.K['ursprung'];return X-u[0],u[1]-Y
    def nb(s,f):return s.nbx[f] if f in s.nbx else set(s._b[s._st[f]:s._st[f+1]].tolist())
    def netz(s,wi):
        """Wandnetz Nummer wi (Spalte wand minus 1), Feldnummern veränderbar"""
        if wi not in s.netze:
            k=s.D.wand(s.kurz[wi]);k['feld']=np.array(k['feld']).astype(np.int64);k['feld'][~k['g']]=-1;k['Z']=np.broadcast_to((k['h0']+np.arange(k['nv'])*k['dh'])[:,None],k['g'].shape).astype('f4');k['ar']=form.wandflaeche(k['X'],k['Y'],k['g'],k['ds'],k['dh']);k['neu']=False;s.netze[wi]=k
        return s.netze[wi]
    def gelaende(s,x0,y0,x1,y1):
        """Höhen, Felder und ob die Zelle zum Gelände (nicht zu einem Wandnetz) gehört"""
        if s.maske is None:s.maske=cv2.imread(s.O+s.K['maske'],0)>127
        Z,f,r,(i0,j0)=s.D.fenster(s.tief,max(x0,0),max(y0,0),x1,y1);f=f.astype(np.int64);f[f==LEER]=-1
        for a,b,p in s.geteilt:      # schon geteilte Felder
            m=f==a
            if m.any():
                ii,jj=np.nonzero(m);q=np.stack([(jj+j0)*r,(ii+i0)*r,Z[m]],1);n=p[1][p[0].query(q)[1]];f[ii[n],jj[n]]=b
        return Z,f,~s.maske[i0:i0+Z.shape[0],j0:j0+Z.shape[1]],i0,j0
    # ---------- Verlauf ----------
    def ort_nahe(s,wp):
        """Baum über alle Punkte der Wandnetze, die um die Wegpunkte liegen, und das Gelände darunter"""
        x=np.array([p[0] for p in wp]);y=np.array([p[1] for p in wp]);F=s.F;m=(F['wand']>0)&(F['x']>x.min()-250)&(F['x']<x.max()+250)&(F['y']>y.min()-250)&(F['y']<y.max()+250);T=[]
        for wi in np.unique(F['wand'][m]).tolist():
            k=s.netz(wi-1);g=k['g'];vu=np.argwhere(g);T.append((np.stack([k['X'][g],k['Y'][g],k['Z'][g]*3],1),np.c_[np.full(len(vu),wi-1),vu]))
        G=s.gelaende(x.min()-300,y.min()-300,x.max()+300,y.max()+300)
        return (cKDTree(np.concatenate([t[0] for t in T])),np.concatenate([t[1] for t in T])) if T else None,G
    def gelweg(s,fa,fb):      # leichtester Weg über die Felder, wie in bau.py
        F=s.F
        if fa==fb:return [fa]
        P=lambda f:(float(F['x'][f]),float(F['y'][f]),float(F['z'][f]));A,E=P(fa),P(fb);gr=math.dist(A[:2],E[:2])*1.7+500;dist={fa:0.};vor={};q=[(0.,fa)]
        while q:
            d,f=heapq.heappop(q)
            if f==fb:break
            if d>dist[f]:continue
            p=P(f)
            for g in s.nb(f):
                o=P(g)
                if math.dist(o[:2],A[:2])+math.dist(o[:2],E[:2])>gr:continue
                e=d+(1+(float(F['steil'][g])/40.)**4+(30. if F['wand'][g]>0 else 0.)+(50. if F['art'][g]==3 else 0.))*math.dist(o,p)
                if e<dist.get(g,1e18):dist[g]=e;vor[g]=f;heapq.heappush(q,(e,g))
        if fb not in vor:return s.bfs(fa,fb)
        w=[fb]
        while w[-1]!=fa:w.append(vor[w[-1]])
        return w[::-1]
    def bfs(s,a,b):
        vor={a:None};q=[a]
        for x in q:
            if x==b:break
            for y in sorted(s.nb(x)):
                if y not in vor:vor[y]=x;q.append(y)
        if b not in vor:raise RuntimeError('Felder %d und %d hängen nicht zusammen'%(a,b))
        w=[b]
        while vor[w[-1]] is not None:w.append(vor[w[-1]])
        return w[::-1]
    def hand(s,ziel):      # Nummer des von Hand gesetzten Netzes, durch das die Routen dieses Ziels laufen
        for w in s.kfg.get('waende',[]):
            if w.get('recherche')==ziel:return next(i for i,k in enumerate(s.kurz) if k==w['kurz'] or k[:1]=='e' and k[3:]==w['kurz'])      # das gemeinsame Programm setzt die Einheit davor (e01elcap)
        return None
    def verlauf(s,D,r,versatz=0.):
        """Punkte der Linie: je Punkt Ort, Abschnitt und Netzpunkt (Netz, Zeile, Säule) oder Feld im Gelände"""
        ab=r['abschnitte'];wp=[(*s.lokal(p['lat'],p['lon']),float(p['z'])) for p in r['wegpunkte']];P=[];gel=r.get('verlauf')=='gelaende';pe=PE.paare(r);h=None if gel else s.hand(D['ziel']);ob=np.array([a['bis_z'] for a in ab])
        if h is not None:      # von Hand gesetzte Wand: gerade Linie in der Wand zwischen den Wegpunkten, Abschnitte nach der Höhe (wie bau.py, routen)
            k=s.netz(h);g=k['g'];vu=np.argwhere(g);b3=cKDTree(np.stack([k['X'][g],k['Y'][g],k['Z'][g]*3],1));b2=cKDTree(np.stack([vu[:,1]*k['ds'],vu[:,0]*k['dh']],1));px=[tuple(vu[b3.query([x,y,z*3])[1]]) for x,y,z in wp];weg=[];n=sum(max(abs(a[0]-b[0]),abs(a[1]-b[1]),1) for a,b in zip(px,px[1:]));q=0;nm=[p['name'] for p in r['wegpunkte']];spr={}
            for n_,((v0,u0),(v1,u1)) in enumerate(zip(px,px[1:])):
                m=max(abs(v1-v0),abs(u1-u0),1);x_=pe.get((nm[n_],nm[n_+1]))
                if x_:spr[len(weg)+1]=x_
                for i in range(1 if x_ else m):
                    t=q/n;q+=1;v=int(round(v0+(v1-v0)*i/m));u=int(round(u0+(u1-u0)*i/m+versatz/k['ds']*min(1.,t/.08,(1-t)/.08)))      # eigene Linie daneben: an Einstieg und Ausstieg gleich, dazwischen versetzt
                    if not(0<=u<g.shape[1] and 0<=v<g.shape[0] and g[v,u]):v,u=vu[b2.query([u*k['ds'],v*k['dh']])[1]]
                    if not weg or weg[-1]!=(v,u):weg.append((int(v),int(u)))
            weg.append(tuple(int(x) for x in px[-1]));ai=np.maximum.accumulate(np.clip(np.searchsorted(ob,[k['h0']+v*k['dh'] for v,u in weg],side='left'),0,len(ab)-1))
            for q,((v,u),j) in enumerate(zip(weg,ai)):P.append(dict(p=(float(k['X'][v,u]),float(k['Y'][v,u]),float(k['Z'][v,u])),j=int(j),n=(h,v,u),f=None,pendel=spr.get(q)))
            r['_wp']=[(float(k['X'][a]),float(k['Y'][a])) for a in px];return P
        N,(Z,fe,frei,i0,j0)=s.ort_nahe(wp);res=s.res;korr=0;W=[];nam=[]
        for (x,y,z),p in zip(wp,r['wegpunkte']):      # passt ein Wegpunkt nicht zum Gelände, gilt die nächste Stelle mit seiner Höhe, höchstens 600 m weit (wie bau.py)
            i,j=int(round(y/res))-i0,int(round(x/res))-j0
            if not(0<=i<Z.shape[0] and 0<=j<Z.shape[1]):continue
            if abs(float(Z[i,j])-z)>40:
                korr+=1;c=np.argwhere(np.abs(Z-z)<=8)
                if not len(c):continue
                d=np.hypot(c[:,0]-i,c[:,1]-j)
                if d.min()*res>600:continue
                a,b=c[d.argmin()];x,y=(b+j0)*res,(a+i0)*res
            W.append((x,y,z));nam.append(p)
        r['_korr']=korr;r['_wpn']=nam;zs=[w[2] for w in W];ende=[];t=0.
        for q_,a in enumerate(ab):
            b=float(a['bis_z'])
            if q_==len(ab)-1:ende.append(len(zs)-1.);break
            w=next((float(i) for i in range(int(t)+1,len(zs)) if abs(zs[i]-b)<=5),None)
            if w is None:w=next((i+(b-zs[i])/(zs[i+1]-zs[i]) for i in range(int(t),len(zs)-1) if (zs[i]-b)*(zs[i+1]-b)<0 and i+(b-zs[i])/(zs[i+1]-zs[i])>=t),None)
            t=t if w is None else w;ende.append(t)
        ende=np.array(ende);sek=lambda t,z:int(np.clip(np.searchsorted(ende,t-1e-6) if s.stueck else np.searchsorted(ob,z,side='left'),0,len(ab)-1));mx=lambda a:max(int(a.get('fels') or 0),int(a.get('eis') or 0))
        def punkt(x,y,z,nurgel):
            i=int(np.clip(round(y/res)-i0,0,Z.shape[0]-1));j=int(np.clip(round(x/res)-j0,0,Z.shape[1]-1))
            if N is not None and not nurgel:
                d,q=N[0].query([x,y,z*3]);wi,v,u=map(int,N[1][q]);k=s.netz(wi)
                oben=frei[i,j] and not k['g'][v+1:v+3,u].any() and z>float(k['Z'][v,u])-k['dh'] and math.hypot(x-float(k['X'][v,u]),y-float(k['Y'][v,u]))>15      # die Linie läuft über den oberen Rand des Netzes hinaus: das Gelände gilt, nicht eine Säule weiter drüben (Zacken an der Spitzkoppe)
                if (d<60 and not oben) or not frei[i,j]:return dict(p=(float(k['X'][v,u]),float(k['Y'][v,u]),float(k['Z'][v,u])),n=(wi,v,u),f=None)
            return dict(p=(x,y,float(Z[i,j])),n=None,f=int(fe[i,j]))
        for a_ in range(len(W)-1):
            A,E=W[a_],W[a_+1];x_=pe.get((nam[a_]['name'],nam[a_+1]['name']))
            if x_:      # Pendel: nur der Stand, der nächste Punkt liegt drüben
                for t_,w_ in ((a_,A),(a_+1,E)):o=punkt(*w_,False);o['j']=sek(t_,w_[2]);o['pendel']=x_ if t_>a_ else None;P.append(o)
                continue
            leicht=gel or (s.stueck and max(mx(ab[q]) for q in range(sek(a_+1e-5,A[2]),sek(a_+1-1e-5,E[2])+1))<=2)
            if leicht:
                k=s.gelweg(punkt(*A,True)['f'],punkt(*E,True)['f'])
                for q,f in enumerate(k):P.append(dict(p=tuple(float(s.F[c][f]) for c in 'xyz'),n=None,f=f,j=sek(a_+q/max(len(k)-1,1),float(s.F['z'][f]))))
            else:
                m=max(2,int(math.dist(A,E)/6));dx,dy=E[0]-A[0],E[1]-A[1];l=max(math.hypot(dx,dy),1e-6)
                for q in range(m+1):
                    t=q/m;g_=(a_+t)/(len(W)-1);v_=versatz*min(1.,g_/.08,(1-g_)/.08);z=A[2]+(E[2]-A[2])*t;o=punkt(A[0]+dx*t-dy/l*v_,A[1]+dy*t+dx/l*v_,z,False)
                    if o['n'] is None and o['f']<0:continue
                    o['j']=sek(a_+t,z);P.append(o)
        r['_wp']=[punkt(*w,gel)['p'][:2] for w in W];return P
    def feld(s,o):return int(s.netz(o['n'][0])['feld'][o['n'][1],o['n'][2]]) if o['n'] else s.neu_im_gelaende(o)
    def neu_im_gelaende(s,o):
        f=o['f']
        for a,b,(baum,neu) in s.geteilt:
            if f==a and s.F['wand'][a]==0 and neu[baum.query(o['p'])[1]]:f=b
        return f
    def kette(s,P):
        ket=[];sek=[];s._pendel={}
        for o in P:
            f=s.feld(o);x=o.get('pendel')
            if ket and ket[-1]==f:continue
            if x:s._pendel[ket[-1],f]=x
            elif ket and f not in s.nb(ket[-1]):
                for g in s.bfs(ket[-1],f)[1:-1]:ket.append(g);sek.append(o['j'])
            ket.append(f);sek.append(o['j'])
        k=[];j=[];wo={}      # keine Schleifen
        for f,q in zip(ket,sek):
            if f in wo:
                for g in k[wo[f]+1:]:del wo[g]
                del k[wo[f]+1:],j[wo[f]+1:]
            else:wo[f]=len(k);k.append(f);j.append(q)
        return k,j
    # ---------- Felder teilen ----------
    def punkte(s,f):
        """alle Punkte eines Felds: Ort (n,3), Fläche, Gitterstelle, Steilheit"""
        F=s.F
        if F['wand'][f]>0:
            k=s.netz(int(F['wand'][f])-1);v,u=np.nonzero(k['feld']==f);return np.stack([k['X'][v,u],k['Y'][v,u],k['Z'][v,u]],1).astype('f8'),k['ar'][v,u].astype('f8'),np.stack([v,u],1),k['steil'][v,u].astype('f8'),k['Z'][v,u]-k['dh']/2,k['Z'][v,u]+k['dh']/2
        d=400.;Z,fe,frei,i0,j0=s.gelaende(F['x'][f]-d,F['y'][f]-d,F['x'][f]+d,F['y'][f]+d);r=s.res;i,j=np.nonzero((fe==f)&frei);gy,gx=np.gradient(Z,r);q=np.hypot(gx,gy);lo=(Z+ndi.minimum_filter(Z,3))/2;hi=(Z+ndi.maximum_filter(Z,3))/2
        return np.stack([(j+j0)*r,(i+i0)*r,Z[i,j]],1).astype('f8'),(r*r*np.sqrt(1+q*q))[i,j].astype('f8'),np.stack([i+i0,j+j0],1),np.degrees(np.arctan(q))[i,j].astype('f8'),np.maximum(lo[i,j],F['zmin'][f]),np.minimum(hi[i,j],F['zmax'][f])
    def gut(s,P,m,frei):
        p,ar,ij,_,lo,hi=P;p=p[m]
        if len(p)<3:return False
        b=np.zeros(np.ptp(ij[m],axis=0)+1,bool);q=ij[m]-ij[m].min(0);b[q[:,0],q[:,1]]=True
        if ndi.label(b)[1]!=1:return False
        S,_,_=form.summen(np.zeros(len(p),np.int64),p[:,0],p[:,1],p[:,2],ar[m],1);M=form.masse(S,np.array([float(lo[m].min())]),np.array([float(hi[m].max())]))
        return frei or (M['W'][0]>=form.BREIT+.1 and M['L'][0]/M['W'][0]<=form.LANG-.05 and M['H'][0]<=form.HOCH-.3)
    def teile(s,f,neu_bei,alt_bei,hoehe=None):
        """teilt Feld f: der Teil bei der neuen Linie wird ein neues Feld, die alte Nummer bleibt bei der alten Linie. Rückgabe neue Nummer oder None, wenn kein Teil die Regeln hält"""
        if f in s.fest or s.F['art'][f]==3 or s.F['weitab'][f]:return None
        P=s.punkte(f);p=P[0]
        if len(p)<8:return None
        kand=[]
        if hoehe is not None:kand+=[p[:,2]>=hoehe+d for d in (0,4,-4,8,-8)]
        else:
            nb_,ab_=np.array(neu_bei),np.array(alt_bei);kand.append(cKDTree(nb_).query(p)[0]<cKDTree(ab_).query(p)[0])
            for ax in np.linalg.eigh(np.cov((p-p.mean(0)).T)+1e-9*np.eye(3))[1].T:      # sonst ein gerader Schnitt zwischen beiden Linien
                t,tn,ta=(p-p.mean(0))@ax,(nb_-p.mean(0))@ax,(ab_-p.mean(0))@ax
                for vz in (1,-1):
                    if (vz*tn).min()>(vz*ta).max():
                        a_,b_=(vz*ta).max(),(vz*tn).min();kand+=[vz*t>a_+(b_-a_)*q for q in (.5,.3,.7,.1,.9)]
        frei=bool(s.F['grat'][f] or s.F['art'][f]==0)
        for m in kand:
            if m.any() and not m.all() and s.gut(P,m,frei) and s.gut(P,~m,frei):
                if hoehe is None:
                    b=cKDTree(p);i_n=b.query(nb_)[1];i_a=b.query(ab_)[1]
                    if not m[i_n].all() or m[i_a].any():continue
                return s.trenne(f,P,m)
        return None
    def trenne(s,f,P,m):
        F=s.F;g=s.n;s.n+=1;p,ar,ij,st,lo,hi=P;alt=s.nb(f)
        for k in F:F[k]=np.append(F[k],F[k][f]).astype(F[k].dtype)
        F['routen'][g]=0;baum=cKDTree(p);s.geteilt.append((f,g,(baum,m.copy())))
        for h,q in ((f,~m),(g,m)):
            F['x'][h],F['y'][h],F['z'][h]=p[q].mean(0);F['flaeche'][h]=ar[q].sum();F['zmin'][h]=lo[q].min();F['zmax'][h]=hi[q].max()
            if F['steil'][h]<95 and not(F['art'][h]==1 and F['wand'][h]>0):t=np.sort(st[q]);F['steil'][h]=round(t.mean());F['steil_leicht'][h]=min(round(t[int(len(t)*.3)]),F['steil'][h]);F['steil_schwer'][h]=max(round(t[min(int(len(t)*.9),len(t)-1)]),F['steil'][h])
        if F['wand'][f]>0:k=s.netz(int(F['wand'][f])-1);k['feld'][ij[m][:,0],ij[m][:,1]]=g;k['neu']=True
        # Nachbarn: jeder alte Nachbar grenzt an den Teil, dem er am nächsten ist, und an beide, wenn beide fast gleich nah sind
        A,Bm=cKDTree(p[~m]),cKDTree(p[m]);nf,ng={g},{f}
        for q in alt:
            pq=s.punkte(q)[0]
            if not len(pq):pq=np.array([[F['x'][q],F['y'][q],F['z'][q]]])
            da,db=A.query(pq)[0].min(),Bm.query(pq)[0].min();sp=1.5 if F['wand'][q]==F['wand'][f] else 5.
            if da<=db+sp:nf.add(q)
            if db<=da+sp:ng.add(q)
            n=set(s.nb(q));n.discard(f)
            if q in nf:n.add(f)
            if q in ng:n.add(g)
            s.nbx[q]=n
        s.nbx[f]=nf;s.nbx[g]=ng;s.ge_f|={f,g}
        for r in s.routen:      # Ketten der Routen, die durch das alte Feld laufen, bleiben ohne Lücke
            if f in r['felder']:s.flicke(r,f,g)
        return g
    def flicke(s,r,f,g):
        k=r['felder'];i=k.index(f);v,n=(k[i-1] if i else None),(k[i+1] if i+1<len(k) else None)
        for neu in ([f],[g,f],[f,g],[g]):
            if (v is None or neu[0] in s.nb(v) or i-1 in PE.spruenge(r)) and (n is None or neu[-1] in s.nb(n) or i in PE.spruenge(r)):break
        else:raise RuntimeError('Route %s bekommt eine Lücke'%r['name'])
        r['felder']=k[:i]+neu+k[i+1:]
        if len(neu)==2:
            for x in r.get('pendel') or []:x['glied']+=x['glied']>=i
            for a in r['abschnitte']:
                if a['felder_bis']<a['felder_von']:continue
                if a['felder_von']>i:a['felder_von']+=1
                if a['felder_bis']>=i:a['felder_bis']+=1
        if g in neu:s.F['routen'][g]+=1
        if f not in neu:s.F['routen'][f]-=1
    # ---------- Werte ----------
    def ueber(s,f,ausser=None):
        """(Route, Abschnitt) aller anderen Routen durch ein Feld, ohne Abseilen"""
        aus=[]
        for r in s.routen:
            if r is ausser or not r['felder'] or f not in s._fs(r):continue
            i=r['felder'].index(f)
            for a in r['abschnitte']:
                if a['felder_von']<=i<=a['felder_bis'] and not a.get('abseilen'):aus.append((r,a));break
        return aus
    def _fs(s,r):
        k=tuple(r['felder'])
        if r.get('_k')!=k:r['_k']=k;r['_f']=set(k)
        return r['_f']
    def linie_im_feld(s,r,f,P):
        """Punkte der gespeicherten Linie einer Route in diesem Feld"""
        L=np.array(r['linie'],'f8');D=[]
        for a,b in zip(L,L[1:]):
            n=max(int(np.linalg.norm(b-a)/3),1);D+=[a+(b-a)*q/n for q in range(n)]
        D.append(L[-1]);D=np.array(D);d,i=cKDTree(P[0]).query(D);D=D[d<4.5];return D.tolist() if len(D) else [P[0][np.argmin(np.linalg.norm(L[:,None]-P[0][None],axis=2).min(0))].tolist()]
    def setze(s,f,a,wf,we,haken=None):
        """Werte einer echten Route auf ein Feld, wie setze() in bau.py"""
        F=s.F;BS=B.BAUSTEIN;st=int(F['steil'][f]);F['h_fels'][f]=1;F['h_eis'][f]=1
        if a.get('baustein') in BS:F['baustein'][f]=BS.index(a['baustein'])
        if F['baustein'][f]==17 and (F['grat'][f] or F['lager'][f]>=2):F['baustein'][f]=16 if st>=60 else 12
        b=int(F['baustein'][f]);F['fels'][f]=wf;F['eis'][f]=we;eisb=F['boden'][f] in (4,5);F['art'][f]=2
        if F['boden'][f]==8:F['boden'][f]=0
        if a.get('fest') in B.FEST:F['fest'][f]=B.FEST.index(a['fest']);F['h_fest'][f]=1
        s.gefahr(f,a)
        if we>0 and wf==0:
            if b not in range(1,10):b=6 if st>=50 else 4
            if b in range(1,7) and not eisb:F['boden'][f]=4
            F['baustein'][f]=b;F['griffe'][f]=0;F['haken'][f]=0;F['anteil_eis'][f]=100;return
        if we>0:
            if not eisb and not F['gletscher'][f] and b not in (7,8,9,19):b=19
            F['anteil_eis'][f]=50
        else:
            F['anteil_eis'][f]=0
            if b in (1,2,3,4,5,6,7,8,9,19):b=10
            if eisb:F['boden'][f]=0
        if b==0:b=10
        if b==17 and st<75:F['steil'][f]=95;F['steil_schwer'][f]=max(F['steil_schwer'][f],95);F['law_hang'][f]=0
        if b==16 and st<60:b=12
        if b==10 and (wf>5 or st>75):b=16 if st>=60 else 12
        F['baustein'][f]=b;F['griffe'][f]=int(a['griffe']) if a.get('griffe') else 1+int(np.argmin([abs(int(B.wert_fels(np.array([float(st)]),np.array([q]))[0])-wf)+.01*abs(q-3) for q in range(1,6)]));F['h_griffe'][f]=1 if a.get('griffe') else 3
        hk=(haken if haken is not None else int(a.get('haken') or 0)) if wf>=6 else 0
        if wf>=6 and hk==0:hk=(1,1,2,3,4)[int(F['griffe'][f])-1]
        if b in (13,15) and hk>2:hk=2
        F['haken'][f]=hk;F['h_haken'][f]=1 if a.get('haken') else 3
    def gefahr(s,f,a):
        F=s.F
        if a.get('gefahr')=='lawine':
            lv=3 if a.get('markant') else 2
            for q in range(1 if lv==3 else 2,5):F['law_%d'%q][f]=max(int(F['law_%d'%q][f]),1)
            F['gefahr_law'][f]=max(int(F['gefahr_law'][f]),lv)
        if a.get('gefahr')=='stein':
            lv=3 if a.get('markant') else 2
            if F['gefahr_stein'][f]<lv:F['gefahr_stein'][f]=lv;F['stein'][f]=max(float(F['stein'][f]),B.STEIN[lv-1]*1.05)
    def grund(s,f):
        """Feld, über das keine Route mehr führt: der Fels zählt wieder nach Steilheit und Griffen"""
        F=s.F
        if F['art'][f]!=2 or F['fels'][f]==0:return
        g=max(int(F['griffe'][f]),1);F['fels'][f]=int(B.wert_fels(np.array([float(F['steil'][f])]),np.array([g]))[0]);F['h_fels'][f]=2;F['h_griffe'][f]=3;F['h_haken'][f]=3;F['haken'][f]=0 if F['fels'][f]<6 else (1,1,2,3,4)[g-1]
        if F['baustein'][f]==10 and (F['fels'][f]>5 or F['steil'][f]>75):F['baustein'][f]=16 if F['steil'][f]>=60 else 12
        if F['baustein'][f] in (13,14,15) and (g>=4 or F['haken'][f]>=3):F['baustein'][f]=16 if F['steil'][f]>=70 else 12      # ohne die Route ist ein Riss mit kleinen Leisten eine glatte Wand
    def werte(s,r,e,melde):
        """Werte der Recherche auf die Kette der Route e. r ist der Eintrag der Recherche"""
        F=s.F;gel=r.get('verlauf')=='gelaende';ort={o['feld'] for o in s.orte if o['art']!='gipfel'};wf_,we_=int(r.get('wert_fels') or 0),int(r.get('wert_eis') or 0);sek={}
        for j,a in zip(e['_js'],e['abschnitte']):
            for i in range(a['felder_von'],a['felder_bis']+1):sek[i]=(r['abschnitte'][j],a)
        for i,f in enumerate(e['felder']):
            if i not in sek or sek[i][1].get('abseilen'):continue
            a=sek[i][0];af,ae=int(a.get('fels') or 0),int(a.get('eis') or 0)
            if not(af or ae) or F['art'][f]==3:continue
            if gel and max(af,ae)<4 and F['steil'][f]>60:continue
            if F['art'][f]!=2 and (max(af,ae)<3 or f in ort or F['h_lager'][f]==1 or F['art'][f]==0):continue
            andere=s.ueber(f,e);s.gefahr(f,a)
            if not andere:
                if (int(F['fels'][f]),int(F['eis'][f]))!=(af,ae) or F['h_fels'][f]!=1:s.setze(f,a,af,ae)
                elif af>=6 and a.get('haken') and F['haken'][f]!=a['haken']:F['haken'][f]=a['haken'];F['h_haken'][f]=1
                continue
            # geteiltes Feld: es zählt die leichteste Route (REGELN Abschnitt 6), bei den Haken der beste Riss
            nf,ne=min(af,int(F['fels'][f])) if af and F['fels'][f] else int(F['fels'][f]) or af,min(ae,int(F['eis'][f])) if ae and F['eis'][f] else int(F['eis'][f])
            if (nf,ne)!=(int(F['fels'][f]),int(F['eis'][f])):
                alt={k:F[k][f] for k in F};s.setze(f,a,nf,ne,haken=int(a.get('haken') or 0) or None)
                if any(not s.hat_wert(q) for q,_ in andere):      # eine andere Route verlöre ihre schwerste Stelle: das Feld bleibt
                    for k in F:F[k][f]=alt[k]
        s.haken_leicht([f for f in e['felder']])
        for sp,w in (('fels',wf_),('eis',we_)):      # schwerste Stelle: sie braucht ein Feld, das keine leichtere Route benutzt
            if not w:continue
            k=[f for i,f in enumerate(e['felder']) if i in sek and not sek[i][1].get('abseilen')]
            for i,f in enumerate(e['felder']):
                if i in sek and F[sp][f]>w and F['art'][f]==2:      # nirgends schwerer als ihr Grad
                    nf,ne=(w,int(F['eis'][f])) if sp=='fels' else (int(F['fels'][f]),w);alt={k_:F[k_][f] for k_ in F};s.setze(f,dict(sek[i][0],baustein=None,griffe=None,gefahr=None,fest=None),nf,ne)
                    if any(not s.hat_wert(q) for q,_ in s.ueber(f,e)):
                        for k_ in F:F[k_][f]=alt[k_]
            if max(int(F[sp][f]) for f in k)<w:
                kand=[i for i,f in enumerate(e['felder']) if i in sek and int(sek[i][0].get(sp) or 0)==w and F['art'][f]==2 and all(int(q['wert_'+sp] or 0)>=w for q,_ in s.ueber(f,e))]
                if kand:
                    i=max(kand,key=lambda i:(int(F[sp][e['felder'][i]]),int(F['steil'][e['felder'][i]])));f=e['felder'][i];s.setze(f,sek[i][0],int(sek[i][0].get('fels') or 0) if sp=='fels' else int(F['fels'][f]),w if sp=='eis' else int(F['eis'][f]))
            if max(int(F[sp][f]) for i,f in enumerate(e['felder']) if i in sek and not sek[i][1].get('abseilen'))<w and s.eigene_stelle(r,e,sp,w):F=s.F
        return s.hat_wert(e)
    def eigene_stelle(s,r,e,sp,w):
        """Die schwerste Stelle liegt nur auf Feldern, die auch leichtere Routen benutzen: ein Feld zwischen den Linien teilen, der eigene Teil bekommt den Wert"""
        kand=[]
        for j,b in zip(e['_js'],e['abschnitte']):
            a=r['abschnitte'][j]
            if int(a.get(sp) or 0)!=w or b.get('abseilen'):continue
            kand+=[(i,a) for i in range(b['felder_von'],b['felder_bis']+1) if s.F['art'][e['felder'][i]]==2]
        for i,a in sorted(kand,key=lambda t:-int(s.F['steil'][e['felder'][t[0]]])):
            f=e['felder'][i];andere=[q for q,_ in s.ueber(f,e) if int(q['wert_'+sp] or 0)<w]
            if not andere:continue
            sich=s.merke();P=s.punkte(f)
            if not len(P[0]):continue
            g=s.teile(f,s.linie_im_feld(e,f,P),[x for q in andere for x in s.linie_im_feld(q,f,P)])
            if g is None:continue
            if g not in e['felder']:      # die Kette muss durch den eigenen Teil gehen
                k=e['felder'];i=k.index(f);v,n=(k[i-1] if i else None),(k[i+1] if i+1<len(k) else None);n_=next((t for t in ([g],[g,f],[f,g]) if (v is None or t[0] in s.nb(v)) and (n is None or t[-1] in s.nb(n))),None)
                if n_ is None:s.zurueck(sich);continue
                e['felder']=k[:i]+n_+k[i+1:];s.F['routen'][g]+=1
                if f not in n_:s.F['routen'][f]-=1
                if len(n_)==2:
                    for x in e.get('pendel') or []:x['glied']+=x['glied']>=i
                    for b in e['abschnitte']:
                        if b['felder_bis']<b['felder_von']:continue
                        if b['felder_von']>i:b['felder_von']+=1
                        if b['felder_bis']>=i:b['felder_bis']+=1
            if any(int(q['wert_'+sp] or 0)<w for q,_ in s.ueber(g,e)):s.zurueck(sich);continue
            wf,we=int(a.get('fels') or 0),int(a.get('eis') or 0);s.setze(g,a,w if sp=='fels' else wf,w if sp=='eis' else we)
            if s.hat_wert(e) or max(int(s.F[sp][x]) for x in e['felder'])==w:return True
            s.zurueck(sich)
        return False
    def maxwert(s,e):
        ohne=set()
        for a in e['abschnitte']:
            if a.get('abseilen'):ohne|=set(range(a['felder_von'],a['felder_bis']+1))
        k=np.array([f for i,f in enumerate(e['felder']) if i not in ohne],int);return (int(s.F['fels'][k].max()),int(s.F['eis'][k].max())) if len(k) else (0,0)      # nur Abseilen
    def hat_wert(s,e):return s.maxwert(e)==(int(e['wert_fels'] or 0),int(e['wert_eis'] or 0))
    def haken_leicht(s,felder):
        """Führen mehrere Routen über ein Feld, zählt für die Haken die, die dort die besten Risse nennt (EICHEN.md L2: auf einer Route mit A2 gibt es höchstens dünne Risse)"""
        n=0
        for f in felder:
            if s.F['fels'][f]<6 or s.F['art'][f]!=2:continue
            h=[int(a.get('haken') or 0) for _,a in s.ueber(f)];h=[x for x in h if x]
            if h and s.F['haken'][f]>min(h) and s.F['h_haken'][f]==1 or (h and s.F['haken'][f]>min(h) and s.F['wand'][f]>0):s.F['haken'][f]=min(h);s.F['h_haken'][f]=1;n+=1
        return n
    # ---------- eine Route einsetzen oder herausnehmen ----------
    def heraus(s,e):
        """nimmt eine Route aus der Karte. Felder ohne andere Route bekommen wieder den Wert des Geländes, wenn die Linie wegfällt"""
        ab=set()
        for a in e['abschnitte']:
            if a.get('abseilen'):ab|=set(range(a['felder_von'],a['felder_bis']+1))
        w=[f for i,f in enumerate(e['felder']) if i not in ab]
        for f in set(w):s.F['routen'][f]-=1
        s.routen.remove(e);return set(w)
    def kopf(s,D,r):
        return dict(id=r['id'],ziel=D['ziel'],name=r['name'],jahr=r.get('jahr'),erstbegeher=r.get('erstbegeher'),art=r.get('art','ROUTE'),wichtig=r.get('wichtig'),grad_original=r.get('grad_original'),grad_uiaa=r.get('grad_uiaa'),wert_fels=r.get('wert_fels'),wert_eis=r.get('wert_eis',0) or 0,stufe=r.get('stufe'),quellen=r.get('quellen',[]),offen=r.get('offen') or '',**{k:r[k] for k in EXTRA if k in r})
    def hinein(s,D,r,melde):
        """setzt eine Route ein: Verlauf, Felder teilen, wo es nötig ist, Werte. Rückgabe Eintrag oder None"""
        for versatz in (0,12,-12,20,-20,32,-32,48,-48,64,-64,90,-90,120,-120):      # dieselben Felder wie eine andere (P336) oder kein Platz für die schwerste Stelle: eigene Linie daneben
            sich=s.merke();P=s.verlauf(D,r,versatz)
            if len(P)<2:return None
            n0=s.n;s.teile_wo_noetig(r,P);k,j=s.kette(P);e=s.eintrag(D,r,P,k,j)
            gleich=next((q for q in s.routen if q['ziel']==e['ziel'] and q['felder'] and set(q['felder'])==set(k)),None)
            if gleich is None:
                s.routen.append(e)
                for f in set(f for i,f in enumerate(k) if not any(a.get('abseilen') and a['felder_von']<=i<=a['felder_bis'] for a in e['abschnitte'])):s.F['routen'][f]+=1
                if s.werte(r,e,melde):
                    if versatz:e['offen']+=' Die Linie ist geschätzt und hatte in der Karte keinen eigenen Platz. Sie verläuft deshalb bis %d m daneben.'%abs(versatz);melde.append('%s um %d m versetzt'%(r['name'],versatz))
                    s.neu_f[r['name']]=s.n-n0;return e
                grund='schwerste Stelle %s statt %s'%(s.maxwert(e),(e['wert_fels'],e['wert_eis']))
            else:grund='gleiche Felder wie '+gleich['name']
            s.zurueck(sich)
        melde.append('%s nicht eingesetzt: %s'%(r['name'],grund));return None
    def merke(s):
        import copy
        return dict(F={k:v.copy() for k,v in s.F.items()},n=s.n,nbx={k:set(v) for k,v in s.nbx.items()},ge=list(s.geteilt),gf=set(s.ge_f),routen=[(r,list(r['felder']),copy.deepcopy(r['abschnitte'])) for r in s.routen],netze={i:(k['feld'].copy(),k['neu']) for i,k in s.netze.items()} if len(s.netze)<4 else {i:(k['feld'].copy(),k['neu']) for i,k in s.netze.items()})
    def zurueck(s,m):
        s.F=m['F'];s.n=m['n'];s.nbx=m['nbx'];s.geteilt=m['ge'];s.ge_f=m['gf'];s.routen=[r for r,_,_ in m['routen']]
        for r,f,a in m['routen']:r['felder']=f;r['abschnitte']=a
        for i,(f,n) in m['netze'].items():s.netze[i]['feld']=f;s.netze[i]['neu']=n
        for i in [i for i in s.netze if i not in m['netze']]:del s.netze[i]
    def teile_wo_noetig(s,r,P):
        F=s.F;ab=r['abschnitte'];w=lambda a:(int(a.get('fels') or 0),int(a.get('eis') or 0));gel=r.get('verlauf')=='gelaende'
        if gel:return
        for f in dict.fromkeys(s.feld(o) for o in P):
            if F['art'][f]!=2:continue
            hier=[o for o in P if s.feld(o)==f];js=[o['j'] for o in hier];wa=[w(ab[j]) for j in js];andere=s.ueber(f)
            if andere:
                alt=(int(F['fels'][f]),int(F['eis'][f]));h=max(set(wa),key=wa.count)
                if max((abs(x-y) for x,y in zip(h,alt) if x and y),default=0)>=1:
                    pk=s.punkte(f);al=[q for x,_ in andere for q in s.linie_im_feld(x,f,pk)];g=s.teile(f,[o['p'] for o in hier],al)
                    if g is not None:F=s.F
            elif len(set(wa))>1:      # mitten im Feld beginnt ein Abschnitt mit anderem Wert
                i=next(i for i in range(1,len(wa)) if wa[i]!=wa[i-1]);s.teile(f,None,None,hoehe=(hier[i-1]['p'][2]+hier[i]['p'][2])/2);F=s.F
    def eintrag(s,D,r,P,k,j):
        F=s.F;e=s.kopf(D,r);h=[o for o in P if o['n']];wi=None
        if h:
            z=np.bincount(F['wand'][k].astype(int));z[0]=0;wi=int(z.argmax())-1 if z.any() else None
        L=[[round(c,1) for c in o['p']] for o in P];st=max(1,len(L)//300);lin=L[::st]+[L[-1]];nz=s.netz(wi) if wi is not None else None
        lw=[[round(float(nz['s0']+o['n'][2]*nz['ds']),1),round(float(o['p'][2]),1)] for o in P if o['n'] and o['n'][0]==wi][::st] if wi is not None else []
        ab=[];js=[];ra=r['abschnitte'];steil=lambda i,q:r.get('verlauf')=='gelaende' and F['steil'][k[i]]>60 and max(int(ra[q].get('fels') or 0),int(ra[q].get('eis') or 0))<4
        q=list(j)      # ein Wanderweg in einem schweren Abschnitt gehört zum nächsten leichten (wie bau.py)
        le=[x for x,a in enumerate(ra) if max(int(a.get('fels') or 0),int(a.get('eis') or 0))<3 and not a.get('abseilen')]
        for i,f in enumerate(k):
            if F['art'][f]==0 and le and q[i] not in le:q[i]=min(le,key=lambda x:abs(x-q[i]))
        lauf=[]
        for i in range(len(k)):
            m=bool(ra[q[i]].get('abseilen')) or steil(i,q[i])
            if lauf and lauf[-1][0]==q[i] and lauf[-1][3]==m:lauf[-1][2]=i
            else:lauf.append([q[i],i,i,m])
        for x,a in enumerate(ra):
            b=dict(name=a['name'],von=a['von_z'],bis=a['bis_z'],baustein=a['baustein'],fels=a['fels'],eis=a.get('eis',0),haken=a.get('haken',0),markant=a.get('markant',False));t=[l for l in lauf if l[0]==x]
            if not t:ab.append(dict(b,felder_von=0,felder_bis=-1));js.append(x)
            for _,v,z,m in t:
                if m:
                    fu,fo=k[v],k[z];u=[round(float(F['x'][fu]),1),round(float(F['y'][fu]),1),round(float(F['zmin'][fu]),1)];o=[round(float(F['x'][fo]),1),round(float(F['y'][fo]),1),round(float(F['zmax'][fo]),1)]
                    ab.append(dict(b,name=a['name'] if a.get('abseilen') else 'Abseilstelle',von=int(u[2]),bis=int(o[2]),baustein='Steile Wand',fels=0,eis=0,haken=0,markant=False,felder_von=v,felder_bis=z,abseilen=True,hoehe_m=int(round(o[2]-u[2])),unten=u,oben=o))
                else:ab.append(dict(b,felder_von=v,felder_bis=z))
                js.append(x)
        wn=r.get('_wpn') or r['wegpunkte'];e.update(wand=s.kurz[wi] if wi is not None else None,laenge_m=int(sum(math.dist(a,b) for a,b in zip(lin,lin[1:]))),hoehenmeter=int(lin[-1][2]-lin[0][2]),felder=[int(f) for f in k],wegpunkte=[dict(name=p['name'],x=round(x,1),y=round(y,1),z=p['z'],lat=p['lat'],lon=p['lon'],genau=p.get('genau')) for p,(x,y) in zip(wn,r['_wp'])],abschnitte=ab,linie=lin,linie_wand=lw,_js=js)
        pl=[dict(glied=i,name=x.get('name'),seitlich_m=x['seitlich_m'],tiefer_m=x['tiefer_m']) for i,q_ in enumerate(zip(e['felder'],e['felder'][1:])) for x in [s._pendel.get(q_)] if x and not (q_[1] in s.nb(q_[0]) and s.F['z'][q_[1]]>=s.F['z'][q_[0]])]      # liegt das Ziel auf der Karte nicht tiefer, aber gleich daneben, klettert man hinüber
        if pl:e['pendel']=pl
        if len(pl)<len(r.get('pendel') or []):print('  HINWEIS %s: %d von %d Pendeln haben in der Karte keinen Platz (Stand und Ziel liegen im selben Feld)'%(r['name'],len(r['pendel'])-len(pl),len(r['pendel'])))
        if r.get('_korr'):e['offen']+=' %d von %d Wegpunkten lagen nicht auf ihrer Höhe und sind an die nächste Stelle mit dieser Höhe verschoben.'%(r['_korr'],len(r['wegpunkte']))
        return e
    def nur_werte(s,D,r,e,melde):
        """Linie bleibt, Werte ändern sich: Felder ohne andere Route bekommen die neuen Werte, die übrigen die leichteren"""
        alt=[dict(a) for a in e['abschnitte']];ra=r['abschnitte'];js=[]
        for a in e['abschnitte']:
            j=min(range(len(ra)),key=lambda j:(abs(ra[j]['von_z']-a['von'])+abs(ra[j]['bis_z']-a['bis']) if not a.get('abseilen') or ra[j].get('abseilen') else 1e9));js.append(j)
            if not a.get('abseilen'):a.update(name=ra[j]['name'],baustein=ra[j]['baustein'],fels=ra[j]['fels'],eis=ra[j].get('eis',0),haken=ra[j].get('haken',0),markant=ra[j].get('markant',False))
        e.update(s.kopf(D,r));e['_js']=js
        for a,b in zip(alt,e['abschnitte']):      # wird ein Abschnitt schwerer oder leichter, wandern die Werte mit, die er vorher gesetzt hat
            for sp in ('fels','eis'):
                x,y=int(a[sp] or 0),int(b[sp] or 0)
                if x==y or not y:continue
                for f in e['felder'][b['felder_von']:b['felder_bis']+1]:
                    if s.F['art'][f]!=2 or not s.F[sp][f]:continue
                    q=[int(c[sp] or 0) for _,c in s.ueber(f,e) if int(c[sp] or 0)];z=min([y]+q)
                    if y>x and s.F[sp][f]==x or y<x and s.F[sp][f]>z:
                        v=int(s.F[sp][f]);s.F[sp][f]=z
                        if any(not s.hat_wert(o) for o,_ in s.ueber(f,e)):s.F[sp][f]=v
        if not s.werte(r,e,melde):melde.append('%s: schwerste Stelle ist %s statt %s'%(r['name'],s.maxwert(e),(e['wert_fels'],e['wert_eis'])));return False
        return True
    # ---------- Wände und Prüfung ----------
    def paare(s):
        """Nachbarpaare mit Weglänge und Höhenunterschied, geändert nur an geteilten Feldern"""
        N=s.D.N
        if not s.nbx:return N
        ge=np.zeros(s.n,bool);ge[list(s.ge_f)]=True;bleibt=N[~(ge[N['a']]|ge[N['b']])];neu=sorted({(min(f,q),max(f,q)) for f in s.ge_f for q in s.nb(f)});r=np.zeros(len(neu),PK.SATZ);r['a']=[a for a,_ in neu];r['b']=[b for _,b in neu];F=s.F
        a,b=r['a'].astype(int),r['b'].astype(int);d=[F[k][b].astype('f8')-F[k][a] for k in 'xyz'];r['l']=np.clip(np.sqrt(d[0]**2+d[1]**2+d[2]**2),1,65535).astype('u2');r['dz']=np.clip(np.round(d[2]),-32768,32767).astype('i2')
        q=np.concatenate([bleibt,r]);return q[np.lexsort((q['b'],q['a']))]
    def ansicht(s):
        """dieselbe Karte als Daten-Objekt für die Regeln in widerspruch.py"""
        d=types.SimpleNamespace(n=s.n,F=s.F,N=s.paare(),routen=[r for r in s.routen],orte=s.orte,kopf=s.K,fj=s.D.fj,O=s.O);return d
    def sperren(s,waende,melde):
        """Keine Wand zu leicht: waende_sperren aus bau.py, nur für die betroffenen Wände"""
        N=s.paare();kfg_neu=False
        for wi in sorted(waende):
            F=s.F;m=np.flatnonzero(F['wand']==wi+1)
            if not len(m) or F['zmax'][m].max()-F['zmin'][m].min()<150:continue
            lok=np.full(s.n,-1,np.int64);lok[m]=np.arange(len(m));rf=[r for r in s.routen if r['felder'] and r.get('art')!='ATTEMPT' and (F['wand'][r['felder']]==wi+1).any()];zus=np.unique(np.concatenate([np.array(r['felder']) for r in rf])) if rf else np.zeros(0,np.int64);zus=zus[lok[zus]<0];lok[zus]=len(m)+np.arange(len(zus));al=np.r_[m,zus].astype(np.int64)
            f={k:v[al].copy() for k,v in F.items()};f['wand']=np.where(np.arange(len(al))<len(m),1,0);a,b=lok[N['a']],lok[N['b']];q=(a>=0)&(b>=0)&(a<len(m))&(b<len(m));name=WI.wandname(s.D,wi)
            M=types.SimpleNamespace(F=f,P=np.stack([a[q],b[q]],1),K=dict(leichteste_frei={name:v for n,v in s.kfg.get('leichteste_frei',{}).items() if n==name}),routen_out=[dict(felder=lok[np.array(r['felder'])].tolist(),art=r.get('art')) for r in rf],W=[dict(off=0,n=len(m))],einheit=None,wandname=lambda w:name)
            B.Massiv.waende_sperren(M)
            for k in ('griffe','fels','haken','baustein'):F[k][m]=f[k][:len(m)]
            for o in M.sperren['offen']:
                if len(o)>3:      # der leichteste Weg liegt ganz auf Feldern echter Routen: ihr Wert gilt für die Wand, mit Grund in der Konfig
                    s.kfg.setdefault('leichteste_frei',{})[name]=o[3];s.kfg.setdefault('leichteste_frei_grund',{})[name]='Nachtrag von Routen: Der leichteste Weg liegt ganz auf Feldern echter Routen (%s), seine schwerste Stelle ist %d.'%(', '.join(r['name'] for r in rf[:4]),o[3]);kfg_neu=True;melde.append('Wand %s: Wert %d statt %d, weil echte Routen so hindurchführen'%(name,o[3],o[1]))
        if kfg_neu:s.kfg_neu=True
    def zaehle(s):
        """wie viele Routen durch jedes Feld führen, ohne Abseilstellen"""
        z=np.zeros(s.n,np.int64)
        for r in s.routen:
            ab=set()
            for a in r['abschnitte']:
                if a.get('abseilen'):ab|=set(range(a['felder_von'],a['felder_bis']+1))
            z[np.unique([f for i,f in enumerate(r['felder']) if i not in ab]).astype(int)]+=1
        return z
    def pruefe(s,neue,waende):
        """alles, was sich geändert haben kann. Rückgabe Liste der Fehler"""
        Fe=[];F=s.F;D=s.ansicht()
        for r in s.routen:
            k=r['felder']
            if not k:continue
            if any(b not in s.nb(a) and i not in PE.spruenge(r) for i,(a,b) in enumerate(zip(k,k[1:]))):Fe.append('Lücke in '+r['name'])
            Fe+=PE.fehler(r,F)
            if not s.hat_wert(r):Fe.append('%s: schwerste Stelle %s statt %s'%(r['name'],s.maxwert(r),(r['wert_fels'],r['wert_eis'])))
        z=s.zaehle();ab_=np.flatnonzero(z!=F['routen']);Fe+=['Zahl der Routen im Feld %d: %d statt %d'%(f,F['routen'][f],z[f]) for f in ab_[:5]]
        for f in sorted(s.ge_f):
            P=s.punkte(f)
            if not s.gut(P,np.ones(len(P[0]),bool),bool(F['grat'][f] or F['art'][f]==0)):Fe.append('Form von Feld %d'%f)
            if len(s.nb(f))<2:Fe.append('Feld %d ganz umschlossen'%f)
        z_=WI.Z(F,s.n);Fe+=['%s: Feld %s'%(n,np.flatnonzero(m)[:5].tolist()) for art,n,m,_ in WI.regeln(D,z_) if art=='FEHLER' and m.any()]
        if hasattr(D,'_lf'):del D._lf
        D._lf=s.kfg.get('leichteste_frei',{})
        for w in sorted(waende):Fe+=['Wand %s zu leicht: %d statt %d'%(t['name'],t['ist'],t['soll']) for t in WI.durchstiege(D,z_,w)]
        return Fe+WI.abseilstellen(D,z_)+['Gleiche Routen '+t for t in WI.gleiche_routen(D)]
    # ---------- Schreiben ----------
    def schreibe(s,stand):
        O=s.O;F=s.F;g=[]
        def ab(n,d):
            if isinstance(d,str):d=d.encode()
            if os.path.exists(O+n) and open(O+n,'rb').read()==d:return
            open(O+n+'.neu','wb').write(d);os.replace(O+n+'.neu',O+n);g.append(n)
        fj=s.D.fj;sp=[];von=0;bl=[]
        for c in fj['spalten']:b=F[c['name']].astype('<'+c['typ']).tobytes();sp.append(dict(name=c['name'],typ=c['typ'],von=von));bl.append(b);von+=len(b)
        if any(len(F[k])!=len(s.D.F[k]) or (F[k]!=s.D.F[k]).any() for k in F):ab('felder.mmf',PK.felder_packen(b''.join(bl),sp,s.n));ab('felder.json',json.dumps(dict(fj,n=s.n,spalten=sp),ensure_ascii=False))
        if s.geteilt:
            N=s.paare();ab('nachbarn.mmn',PK.nachbarn_packen(N));ab('nachbarn.json',json.dumps(dict(n=len(N),satz=12,datei='nachbarn.mmn')));s.schreibe_netze(ab);s.schreibe_bilder(ab);s.schreibe_kacheln(ab)
        ab('routen.json',json.dumps([{k:v for k,v in r.items() if not k.startswith('_')} for r in s.routen],ensure_ascii=False));K=dict(s.K);K['felder']=s.n;K['routen']=len(s.routen);K['felder_beim_bau']=s.K.get('felder_beim_bau',s.n_alt);ab('massiv.json',json.dumps(K,ensure_ascii=False,indent=1));stand is None or ab('recherche_stand.json',json.dumps(stand,ensure_ascii=False,indent=0,sort_keys=True))
        ixf=os.path.join(os.path.abspath(O),'..','index.json');I=json.load(open(ixf));e=next(x for x in I if x['ordner']==os.path.basename(os.path.abspath(O)));e['felder']=s.n;e['routen']=len(s.routen);json.dump(I,open(ixf,'w'),ensure_ascii=False,indent=1)
        if getattr(s,'kfg_neu',False):
            f=(s.J or {}).get('datei') or os.path.join(H,'konfig','massiv_%02d.json'%s.nr);K=json.load(open(f,encoding='utf8'));[K.setdefault(k,{}).update(s.kfg.get(k,{})) for k in ('leichteste_frei','leichteste_frei_grund')];json.dump(K,open(f,'w',encoding='utf8'),ensure_ascii=False,indent=1)
        return g
    def schreibe_netze(s,ab):
        for di,fn in enumerate(s.dateien):
            if not any(k['neu'] and k['_d']==di for k in s.netze.values()):continue
            ks=[k for k in s.D._wk.values() if k['_d']==di];ks.sort(key=lambda k:k['von']);nach={k['kurz']:k for k in s.netze.values()};bl=[]
            for k in ks:
                w=nach.get(k['kurz']) or s.D.wand(k['kurz']);fe=np.array(w['feld']);fe=np.where(w['g'],fe,LEER);bl.append((w['X'],w['Y'],w['g'].astype('u1'),fe.astype('<u4'),w['steil']))
            ab(fn,PK.mmw_packen([{a:b for a,b in k.items() if not a.startswith('_')} for k in ks],bl))
    def schreibe_bilder(s,ab):
        """Bilder von vorn: wo ein geteiltes Feld zu sehen ist, entscheidet der nächste Punkt des Felds in der Bildebene"""
        dat=s.K.get('ansichten_dateien') or ([s.K['ansichten_datei']] if s.K.get('ansichten_datei') else []);alt=np.array(sorted({a for a,_,_ in s.geteilt}))
        for fn in dat:
            d=bytearray(gzip.decompress(open(s.O+fn,'rb').read()));l=struct.unpack('<I',d[4:8])[0];neu=False
            for k in json.loads(bytes(d[8:8+l])):
                n=k['nu']*k['nv'];o=8+l+k['von'];fe=np.frombuffer(bytes(d[o:o+4*n]),'<u4').reshape(k['nv'],k['nu']).astype(np.int64)
                if not np.isin(fe,alt).any():continue
                w=s.D.wand(k['wand']);v,u=np.nonzero(w['g']);A=np.c_[u,np.ones(len(u))];cx=np.linalg.lstsq(A,w['X'][v,u],rcond=None)[0];cy=np.linalg.lstsq(A,w['Y'][v,u],rcond=None)[0];e=np.array([cx[0],cy[0]]);e/=np.hypot(*e);a0=e@np.array([cx[1],cy[1]])-w['s0']      # Richtung entlang der Wand
                for a,b,(baum,m) in s.geteilt:
                    vv,uu=np.nonzero(fe==a)
                    if not len(vv):continue
                    p=baum.data;q=np.stack([p[:,:2]@e,p[:,2]],1);z=np.stack([a0+k['s0']+uu*k['ds'],k['h0']+vv*k['dh']],1);h=m[cKDTree(q).query(z)[1]];fe[vv[h],uu[h]]=b
                d[o:o+4*n]=fe.astype('<u4').tobytes();neu=True
            if neu:ab(fn,gzip.compress(bytes(d),6))
    def schreibe_kacheln(s,ab):
        """Feldnummern in den Kacheln aller Stufen, nur wo ein geteiltes Feld liegt. Höhen bleiben Byte für Byte"""
        py=s.K['pyramide'];KA=py['kachel']
        nach={}
        for a,b,(baum,m) in s.geteilt:
            p=baum.data;x0,y0=p[:,:2].min(0)-60;x1,y1=p[:,:2].max(0)+60
            for S in py['stufen']:
                r=S['res'];vh={tuple(v) for v in py['vorhanden'][str(S['stufe'])]}
                for Y in range(max(int(y0/r)//KA-1,0),int(y1/r)//KA+1):
                    for X in range(max(int(x0/r)//KA-1,0),int(x1/r)//KA+1):
                        if (X,Y) in vh:nach.setdefault((S['stufe'],X,Y),[]).append((a,b,baum,m))
        for (st,X,Y),L in nach.items():
            fn='gelaende/%d_%d_%d.mmk'%(st,X,Y);d=gzip.decompress(open(s.O+fn,'rb').read());n=struct.unpack('<H',d[4:6])[0];ids=np.frombuffer(d,'<u4',n*n,16+2*n*n).reshape(n,n).copy();r=py['stufen'][st]['res'];neu=False;z=None
            for a,b,baum,m in L:
                i,j=np.nonzero(ids==a)
                if not len(i):continue
                if z is None:z=s.D.kachel(st,X,Y)[0]
                h=m[baum.query(np.stack([(X*KA+j)*r,(Y*KA+i)*r,z[i,j]],1))[1]];ids[i[h],j[h]]=b;neu|=bool(h.any())
            if neu:ab(fn,gzip.compress(d[:16+2*n*n]+ids.tobytes(),6))
def nummern(W):
    """gleiche Namen in einer Route auseinanderhalten (zweimal „Oberaletschgletscher“)"""
    z={}
    for w in W:z[w['name']]=z.get(w['name'],0)+1;w['_nm']='%s#%d'%(w['name'],z[w['name']])
    return W
def verschoben(alt,e,zack=()):
    """Stellen, an denen die neue Linie über 100 m neben der alten liegt, ohne dass sich ein Wegpunkt daneben bewegt hat und ohne dass dort ein Zacken war. alt: Eintrag vorher"""
    L0,L1=(np.array([p[:3] for p in x['linie']],float) for x in (alt,e));W0={w['_nm']:(w['x'],w['y']) for w in nummern([dict(w) for w in alt['wegpunkte']])};W=[(w['x'],w['y'],w['_nm']) for w in nummern([dict(w) for w in e['wegpunkte']])]
    if len(L0)<2 or len(L1)<2:return []
    dicht=lambda L:np.concatenate([a+(b-a)*np.linspace(0,1,max(int(np.linalg.norm(b-a)/15),1),endpoint=False)[:,None] for a,b in zip(L,L[1:])]+[L[-1:]]);b0,b1=dicht(L0)[:,:2],dicht(L1)[:,:2];st=[];i=0
    for x,y,_ in W:i+=int(np.hypot(b1[i:,0]-x,b1[i:,1]-y).argmin());st.append(i)
    be=[nm not in W0 or math.dist((x,y),W0[nm])>20 for x,y,nm in W];namen={w[2] for w in W};aus=[]
    if any(k not in namen for k in W0):return []      # ein Punkt fiel weg: die Linie ist mit Absicht anders
    for q in np.flatnonzero(cKDTree(b0).query(b1)[0]>100):
        k=int(np.searchsorted(st,q))
        if any(be[m] for m in (k-1,k) if 0<=m<len(W)) or any(be[m] and (math.dist(b1[q],W[m][:2])<600 or (W[m][2] in W0 and math.dist(b1[q],W0[W[m][2]])<600)) for m in range(len(W))) or any(math.dist(b1[q],z)<250 for z in zack):continue
        aus.append(b1[q].round().astype(int).tolist())
    return aus
def geaendert(J,basis):
    """Kennungen der Routen, deren Punkte (mit allen Berichtigungen) anders liegen als in basis {Kennung: [[Breite, Länge, Höhe], ...]}"""
    g=lambda a,b:len(a)!=len(b) or any(math.hypot((x[0]-y[0])*111200,(x[1]-y[1])*111200*math.cos(math.radians(x[0])))>5 or abs((x[2] or 0)-(y[2] or 0))>5 for x,y in zip(a,b))
    return [r['id'] for D in J['R'] for r in D['routen'] if r['id'] in basis and g([[p['lat'],p['lon'],p['z']] for p in r['wegpunkte']],basis[r['id']])]
def lauf(nr,probe=False,projekt=None,basis=None,nur=None):
    t0=time.time();I=None if projekt else json.load(open(os.path.join(H,'..','massive','index.json')));ordner=nr if projekt else next(x['ordner'] for x in I if x['nr']==nr);O=os.path.join(os.path.abspath(projekt or os.path.join(H,'..','massive')),ordner)+'/';J=bau_recherche(ordner);S=Karte(None,O,J);sf=S.O+'recherche_stand.json';wahl=None
    if basis or nur:wahl=set(geaendert(J,basis or {}))|{r['id'] for D in J['R'] for r in D['routen'] if nur and nur.lower() in (r['id']+r['name']).lower()}
    elif not os.path.exists(sf):print('recherche_stand.json fehlt. Zuerst mit --stand festhalten, welche Recherche eingebaut ist, oder mit --geaendert oder --nur sagen, welche Routen neu gerechnet werden.');return 2
    stand=json.load(open(sf)) if os.path.exists(sf) else {};mit_stand=os.path.exists(sf);ist={r['id']:r for r in S.routen};ziele={g.get('id') for g in S.kfg.get('gipfel',[])}|{r['ziel'] for r in S.routen};soll={};melde=[];S.neu_f={};T={};roh={r['id']:r for D in (J['roh'] if projekt else recherche(nr)) for r in D['routen']}
    for D in J['R']:      # Punkte und Abschnitte wie im Bau, also mit den Berichtigungen der Konfig
        for r in D['routen']:
            if D['ziel'] in ziele:soll[r['id']]=(D,r)
    neu=[];linie=[];werte=[];kopf=[];weg=[]
    for i,(D,r) in soll.items():
        k=kennzahlen(roh.get(i,r))
        if wahl is not None:
            if i in wahl and i in ist and ist[i]['felder']:linie.append(i)
            elif i in wahl and i not in ist and nur and nur.lower() in (i+r['name']).lower():neu.append(i)      # neue Route auf einer Karte ohne recherche_stand.json
            continue
        if i not in ist:
            if stand.get(i)!=k:neu.append(i)      # was beim letzten Mal keinen Platz fand, wird erst wieder versucht, wenn sich die Recherche ändert
        elif k['linie']!=stand.get(i,{}).get('linie'):linie.append(i)
        elif k['werte']!=stand[i]['werte']:werte.append(i)
        elif k['kopf']!=stand[i]['kopf']:kopf.append(i)
    for i,r in ist.items() if wahl is None else ():
        if i not in soll and not r.get('folgt') and not str(r['name']).startswith(B.LEICHT_ABSTIEG):weg.append(i)      # fehlt nur der leichteste Weg oder der Abstieg, bleibt der Verweis der Karte
    print('Routen in der Karte %d. Neu %d, Linie geändert %d, Werte geändert %d, nur Angaben geändert %d, weggefallen %d'%(len(ist),len(neu),len(linie),len(werte),len(kopf),len(weg)),flush=True)
    z=S.zaehle();ab_=np.flatnonzero(z!=S.F['routen'])
    if len(ab_):print('Zahl der Routen im Feld berichtigt (Fehler vom Bau):',[(int(f),int(S.F['routen'][f]),int(z[f])) for f in ab_[:8]]);S.F['routen']=z.astype(S.F['routen'].dtype)
    F0={k:v.copy() for k,v in S.F.items()};frei=set();rang={'A':0,'B':1,'C':2};ordn=lambda i:(rang.get(soll[i][1].get('stufe'),2),rang.get(soll[i][1].get('wichtig'),2));waende=set()
    for i in weg:frei|=S.heraus(ist[i]);stand.pop(i,None);print('weggefallen',ist[i]['name'],flush=True)
    vorher={i:json.loads(json.dumps({k:v for k,v in ist[i].items() if not k.startswith('_')})) for i in linie};bleibt=[]
    for i in sorted(neu+linie,key=ordn):
        D,r=soll[i];t=time.time();z=folgt(D,r);sich=S.merke() if i in vorher else None
        if i in vorher:
            if ist[i]['felder']:frei_=S.heraus(ist[i])
            else:S.routen.remove(ist[i]);frei_=set()
        if z:e=S.kopf(D,r);e.update(folgt=z,wand=None,laenge_m=0,hoehenmeter=0,felder=[],wegpunkte=[],abschnitte=[],linie=[],linie_wand=[]);S.routen.append(e)
        else:
            e=S.hinein(D,r,melde)
            if i in vorher and vorher[i]['felder']:      # Sperre: nichts verschiebt sich, was sich nicht verschieben soll
                import routen_glatt as RG
                q=verschoben(vorher[i],e,RG.spitzen(vorher[i])) if e else [];g='kein Platz' if e is None else 'Linie läge bei %s über 100 m neben der alten, ohne dass sich dort die Lage geändert hat'%q[:2] if q else None
                if g:S.zurueck(sich);melde.append('%s bleibt, wie sie war: %s'%(r['name'],g));bleibt.append(i);continue
            if e:print('  %-34s %3d Felder, %d neue, %.1f s'%(r['name'][:34],len(e['felder']),S.neu_f.get(r['name'],0),time.time()-t),flush=True)
        frei|=frei_ if i in vorher else set();stand[i]=kennzahlen(roh.get(i,r));T[i]=time.time()-t
    linie=[i for i in linie if i not in bleibt]
    for i in werte:
        D,r=soll[i];e=next(x for x in S.routen if x['id']==i);t=time.time()
        if e['felder']:S.nur_werte(D,r,e,melde)
        else:e.update(S.kopf(D,r))
        stand[i]=kennzahlen(roh.get(i,r));T[i]=time.time()-t
    for i in kopf:
        D,r=soll[i];e=next(x for x in S.routen if x['id']==i);k=S.kopf(D,r)
        for w in ('wert_fels','wert_eis'):k.pop(w)
        e.update(k);stand[i]=kennzahlen(roh.get(i,r))
    ohne=[f for f in frei if S.F['routen'][f]==0]
    for f in ohne:S.grund(f)
    if neu or linie or werte or weg or '--haken' in sys.argv:
        al=sorted({f for r in S.routen if r['felder'] for f in r['felder']}) if '--haken' in sys.argv else sorted({f for i in neu+linie+werte for r in S.routen if r['id']==i for f in r['felder']});h=S.haken_leicht(al);print('Haken auf den besten Riss einer Route gesetzt:',h,'Felder',flush=True)
    ge=np.zeros(S.n,bool);ge[S.n_alt:]=True
    for k in S.F:ge[:S.n_alt]|=S.F[k][:S.n_alt]!=F0[k]
    waende={int(w)-1 for w in np.unique(S.F['wand'][ge]) if w}|{int(w)-1 for i in neu+linie+werte for r in S.routen if r['id']==i and r['felder'] for w in np.unique(S.F['wand'][r['felder']]) if w}
    S.sperren(waende,melde);nur=[k for k in S.F if k!='routen'];we=np.zeros(S.n_alt,bool)
    for k in nur:we|=S.F[k][:S.n_alt]!=F0[k]
    Fe=S.pruefe(neu+linie,waende);print('Alte Felder mit geänderten Werten %d, neue Felder %d, betroffene Wände %d, Zeit je Route im Mittel %.1f s'%(we.sum(),S.n-S.n_alt,len(waende),np.mean(list(T.values())) if T else 0),flush=True)
    for m in melde:print('  Hinweis',m)
    for f in Fe[:30]:print('  FEHLER',f)
    if Fe:print('NACHTRAG: nein, %d Fehler, die Karte bleibt, wie sie ist'%len(Fe));return 1
    if not probe:g=S.schreibe(stand if mit_stand else None);print('Geänderte Dateien',len(g),g[:12])
    print('NACHTRAG: ja, %.0f Sekunden'%(time.time()-t0));return 0
if __name__=='__main__':
    opt=lambda n:next((sys.argv[i+1] if '=' not in q else q.split('=',1)[1] for i,q in enumerate(sys.argv) if q.split('=')[0]=='--'+n),None)
    if not sys.argv[1].isdigit():
        ba=opt('geaendert');sys.exit(lauf(sys.argv[1],'--probe' in sys.argv,opt('projekt') or os.path.join(H,'..','..','mountain-master-maps'),json.load(open(ba)).get(sys.argv[1],{}) if ba else None,opt('nur')))
    nr=int(sys.argv[1])
    if '--stand' in sys.argv:
        a=sys.argv[sys.argv.index('--stand')+1:];D_=Daten(nr);drin={r['id'] for r in D_.routen};sf=D_.O+'recherche_stand.json';s=json.load(open(sf)) if os.path.exists(sf) and len(a)>1 else {}
        s.update({r['id']:kennzahlen(r) for D in recherche(nr,a[0] if a else None) if len(a)<2 or a[1] in D['ziel'] for r in D['routen'] if r['id'] in drin});json.dump(s,open(sf,'w'),ensure_ascii=False,indent=0,sort_keys=True);print('festgehalten',len(s),'Routen');sys.exit(0)
    sys.exit(lauf(nr,'--probe' in sys.argv))

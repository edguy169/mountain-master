"""Bänder und berühmte Stellen auf einer fertigen Karte (KARTEN-S, 31.12.2026). Kein Neubau nötig, läuft in Sekunden bis wenigen Minuten, karte.py ruft es am Ende jedes Baus.
    python3 verfahren/stellen.py richte ORDNER [--projekt DIR] [--probe] [--nur]     ORDNER unter DIR (sonst das Kartenprojekt), --probe schreibt nichts, --nur trägt nur Bänder, Stellen und die Güte der Lager nach und lässt alle anderen Werte, Felder und Routen, wie sie sind (Weg A)
    python3 verfahren/stellen.py zaehle ORDNER [--projekt DIR]               wie viele Bänder und Stellen die Karte hat

1. Spalte band in felder.json (u1). Kann man hier in der Wand stehen und entlanglaufen? Etwas anderes als Griffe.
     0 nein   1 über das Feld läuft ein Band, das schmaler ist als das Feld, sonst bleibt es Kletterei   2 das ganze Feld ist ein Band
   Woher: a) aus dem Gelände. Im Wandnetz ist ein Band eine Stelle, an der die Wand auf einer Zeile um mehrere Meter zurückspringt, darüber und darunter steil, mindestens LANG_M lang.
              Im Gelände von oben ein Gehfeld mit steilem Fels darüber und darunter.
          b) aus den Routen: Wegpunkte und Orte, die Ledge, Terrasse, Leiste, Band, Absatz heißen, und eingetragene Lagerplätze im Fels.
   Alte Karten ohne die Spalte laden weiter, dort ist überall 0.
2. Berühmte Stellen aus verfahren/stellen/beruehmt_*.txt (Schreibweise in stellen_lesen.py) als Ort in orte.json, art markant, dazu stelle (was es ist), was, folge, route, felder, breite_m, laenge_m, engpass.
   Die Werte des Felds werden geprüft und, wo setze es sagt, gesetzt. "eigen" schneidet ein schmales Band als eigenes Feld aus der Wand (REGELN, Ausnahme für echte Bänder)."""
import sys,os,re,json,math,glob,numpy as np
from scipy import ndimage as ndi
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import stellen_lesen as SL
KP=os.path.join(H,'..','..','mountain-master-maps')
# ANNAHMEN, stehen in spiel/ZAHLEN_OFFEN.md
BREIT_M=2.;LANG_M=12.;STEIL_UM=65.;TERRASSE_M2=4000.
SERAC=(1/2000.,1/300.,1/60.)
BAND=re.compile(r'(\bledges?\b|terrassen?\b|\bleisten?\b|\bsims\b|felssims|absatz\b|\bbänder\b|\bband\b|\w+band\b|\bcengia\b|\bvire\b)',re.I)
KEIN=re.compile(r'(felsb[aä]nd|gelbes band|schieferband|eisband|serakband|bänderweg|^(unter|über|unterm|hinter|oberkante|fuß|rücken|abzweig|gletscher|schneehang|ende|quergang|risse?|zur?|von|vor)\b|\bunter (dem|der|den)\b|\büber (dem|der|den)\b|\bfuß (des|der)\b)',re.I)
def ist_band(n):
    n=re.sub(r'\(.*?\)','',n).strip();m=BAND.search(n)
    return bool(m) and not KEIN.search(n[:m.end()])      # „Band unter der Wand“ ist ein Band, „Unter dem Band“ nicht
def baender_im_netz(k,res):
    """Maske der Bandpunkte eines Wandnetzes. Zurückgesprungen wird waagerecht um d je Zeile (dh hoch). Ein Band springt weiter zurück als die Wand ringsum"""
    g=k['g'];X=np.where(g,k['X'],np.nan);Y=np.where(g,k['Y'],np.nan);dh=k['dh'];d=np.full(g.shape,np.nan);K=max(1,int(round(res/2/dh)))      # grobe Höhen verschmieren ein Band über mehrere Zeilen
    if g.shape[0]<8 or g.shape[1]<3:return np.zeros(g.shape,bool)
    d[:-1]=np.hypot(X[1:]-X[:-1],Y[1:]-Y[:-1]);ok=np.isfinite(d);n=int(round(20/dh));D=np.full(g.shape,np.nan);D[:-K]=np.hypot(X[K:]-X[:-K],Y[K:]-Y[:-K])
    um=np.where(ok,d,0)
    def mittel(v0,v1):      # Rücksprung je Zeile im Mittel zwischen v0 und v1 Zeilen daneben, nan ohne genug Wand
        s=np.zeros(g.shape);c=np.zeros(g.shape)
        for v in range(v0,v1+1):
            a=np.roll(um,-v,0);b=np.roll(ok,-v,0).copy()
            if v>0:b[-v:]=False
            else:b[:-v]=False
            s+=np.where(b,a,0);c+=b
        return np.where(c>=max(2,(v1-v0+1)//2),s/np.maximum(c,1),np.nan)
    oben,unten=mittel(K+1,K+n),mittel(-1-n,-2);steil=dh/math.tan(math.radians(STEIL_UM));breit=max(BREIT_M,res*.4)      # grobe Höhen zeigen nur breite Bänder
    m=ok&(oben<=steil)&(unten<=steil)&(D-K*np.fmax(oben,unten)>=breit)
    l,q=ndi.label(m,np.ones((3,3)))
    for i,s in enumerate(ndi.find_objects(l),1):
        if (s[1].stop-s[1].start)*k['ds']<LANG_M:m[l==i]=False
    return m
def paar_nachbarn(S):
    N=S.paare();return np.r_[N['a'],N['b']].astype(np.int64),np.r_[N['b'],N['a']].astype(np.int64)
def baender(S):
    """Spalte band für die ganze Karte. Rückgabe band und Zahlen je Herkunft"""
    F=S.F;b=np.zeros(S.n,'u1');z={}
    fels=(F['boden']!=5)&(F['boden']!=4)&(F['boden']!=7)&(F['gletscher']==0)
    for wi in range(len(S.kurz)):
        k=S.netz(wi);m=baender_im_netz(k,S.res)
        if not m.any():continue
        v,u=np.nonzero(m);f=k['feld'][v,u];sp=np.unique(np.stack([f,u],1),axis=0);nr,n=np.unique(sp[:,0],return_counts=True);b[nr[(n*k['ds']>=LANG_M*.6)&(nr>=0)]]=1
    b[~(fels&(F['art']==2))]=0;z['aus dem Gelände, in der Wand']=int((b==1).sum())
    A,B=paar_nachbarn(S);st=(F['art']==2)&(F['steil']>=55)&fels;h=np.zeros(S.n,bool);t=np.zeros(S.n,bool);q=st[B]&(F['z'][B]>F['z'][A]+4);h[A[q]]=True;q=st[B]&(F['z'][B]<F['z'][A]-4);t[A[q]]=True
    g=(F['art']<=1)&fels&h&t&(F['grat']==0)&(F['flaeche']<=TERRASSE_M2)&(F['steil']<=40);b[g]=2;z['Gehfeld zwischen steilem Fels']=int(g.sum())
    n=0
    for r in S.routen:      # aus den Routen
        if not r['felder']:continue
        K=np.array(r['felder'],dtype=np.int64);P=np.stack([F['x'][K],F['y'][K],F['z'][K]*3.],1)
        for p in r['wegpunkte']:
            if not ist_band(p['name'] or ''):continue
            f=int(K[np.argmin(np.linalg.norm(P-np.array([p['x'],p['y'],p['z']*3.]),axis=1))])
            if fels[f] and abs(F['z'][f]-p['z'])<60 and F['steil'][f]>=40 and b[f]==0:b[f]=1;n+=1
    z['aus Wegpunkten der Routen']=n;n=0
    for o in S.orte:
        f=o['feld']
        if o['art']=='gipfel' or not 0<=f<S.n or not fels[f] or abs(F['z'][f]-o['z'])>60 or b[f]:continue
        if ist_band(o['name']) or (isinstance(o.get('lager'),(int,float)) and o['lager']>=2 and F['steil'][f]>=40 and F['wand'][f]>0):b[f]=1 if F['art'][f]==2 else 2;n+=1
    z['aus eingetragenen Orten']=n;return b,z
BELEGT=set()      # Felder, deren Art eine Stelle schon bestimmt hat
BAU={'Kamin':14,'Riss':13,'Verschneidung':15,'Dach':17,'Platte':12,'Quergang':18,'Rinne':7}
def suche(S,s,ziel):
    """(Route, Feld, alle Felder der Stelle, wie gefunden) auf der Karte. Zuerst der Name eines Wegpunkts, dann eines Abschnitts, sonst die Höhe auf der Route"""
    F=S.F;w=re.compile(s['such'],re.I);RT=[r for r in S.routen if r['ziel']==ziel and r['felder'] and (s['route']=='*' or re.search(s['route'],r['name'],re.I) or re.search(s['route'],r['id'],re.I))];RT.sort(key=lambda r:(r.get('wichtig') or 'C',r.get('art')=='ATTEMPT',len(r['name'])))
    if not RT:return None
    for r in RT if s['setze'].get('suche')!='abschnitt' else []:
        K=np.array(r['felder'],dtype=np.int64);P=np.stack([F['x'][K],F['y'][K],F['z'][K]*3.],1)
        for p in sorted(r['wegpunkte'],key=lambda p:abs(p['z']-s['z'])):
            if w.search(p['name'] or '') and abs(p['z']-s['z'])<=80:return r,int(K[np.argmin(np.linalg.norm(P-np.array([p['x'],p['y'],p['z']*3.]),axis=1))]),None,'Wegpunkt'
    for r in RT:
        for a in r['abschnitte']:
            k=r['felder'][a['felder_von']:a['felder_bis']+1]
            if w.search(a['name'] or '') and k and min(a['von'],a['bis'])-150<=s['z']<=max(a['von'],a['bis'])+150:return r,int(k[int(np.argmin(np.abs(F['z'][k]-s['z'])))]),[int(x) for x in k],'Abschnitt'
    r=RT[0];K=np.array(r['felder'],dtype=np.int64);i=int(np.argmin(np.abs(F['z'][K]-s['z'])))
    return (r,int(K[i]),None,'Höhe') if abs(F['z'][K[i]]-s['z'])<=60 else None
def suche_name(S,s,ziel):
    """Weg A: Die Stelle steht unter ihrem Namen in den Daten, nur an einer anderen Route des Bergs oder bis 250 m höher oder tiefer als in der Liste (so weit sucht auch stellen_lesen.py)"""
    F=S.F;w=re.compile(s['such'],re.I);RT=[r for r in S.routen if r['ziel']==ziel and r['felder']];nah=lambda z:abs(z-s['z'])<=250;c=[]
    passt=lambda r:s['route']=='*' or bool(re.search(s['route'],r['name'],re.I) or re.search(s['route'],r['id'],re.I))
    for r in RT:
        K=np.array(r['felder'],dtype=np.int64);P=np.stack([F['x'][K],F['y'][K],F['z'][K]*3.],1)
        for p in r['wegpunkte']:
            if w.search(p['name'] or '') and nah(p['z']):
                e=np.linalg.norm((P-np.array([p['x'],p['y'],p['z']*3.]))*[1,1,1/3],axis=1)
                if e.min()<=150:c.append((not passt(r),0,abs(p['z']-s['z']),(r,int(K[e.argmin()]),None,'Wegpunkt')))
        for a in r['abschnitte']:
            k=r['felder'][a['felder_von']:a['felder_bis']+1]
            if k and w.search(a['name'] or '') and min(a['von'],a['bis'])-250<=s['z']<=max(a['von'],a['bis'])+250:c.append((not passt(r),1,0,(r,int(k[int(np.argmin(np.abs(F['z'][k]-s['z'])))]),[int(x) for x in k],'Abschnitt')))
    if c:return min(c,key=lambda q:q[:3])[3]
    for x in S.orte:
        if x['art'] not in('gipfel','verweis') and w.search(alter_name(x) or '') and nah(x['z']) and RT and 0<=x['feld']<S.n:
            r=next((r for r in RT if passt(r)),None)
            if r and min(np.hypot(F['x'][q]-x['x'],F['y'][q]-x['y']) for q in r['felder'])<1500:return r,int(x['feld']),None,'Ort'
def schneide(S,r,f,s):
    """schmales Band als eigenes Feld an der Oberkante des Felds f, dort wo die Route ins nächste Feld geht. Rückgabe die neue Nummer oder None"""
    F=S.F;k=r['felder'];i=k.index(f)
    if F['wand'][f]==0 or i+1>=len(k) or f in S.fest:return None
    n=S.netz(int(F['wand'][f])-1);fe=n['feld'];c=max(3,int(round(s['setze'].get('laenge_m',12)/n['ds'])));nx=k[i+1];best=None;L=np.array(r['linie']);p=L[np.argmin(np.abs(L[:,2]-s['z']))]
    for u in range(fe.shape[1]-c+1):
        for v in np.flatnonzero((fe[:-1,u]==f)&(fe[1:,u]==nx)).tolist():
            if not (fe[v,u:u+c]==f).all():continue
            mu=u+(c-1 if s['setze'].get('seite')=='links' else 0);e=float(np.hypot(n['X'][v,mu]-p[0],n['Y'][v,mu]-p[1]))+1.5*abs(float(n['Z'][v,mu])-s['z'])
            if best is None or e<best[0]:best=(e,v,u)
    if best is None:return None
    _,v,u=best;P=S.punkte(f);ij=P[2];m=(ij[:,0]==v)&(ij[:,1]>=u)&(ij[:,1]<u+c);g=S.trenne(f,P,m)
    if g not in r['felder']:
        i=r['felder'].index(f);nach=r['felder'][i+1]
        if nach not in S.nb(g):S.nbx[g]=set(S.nb(g))|{nach};S.nbx[nach]=set(S.nb(nach))|{g};S.ge_f|={g,nach}      # Zeile darüber gehört zum nächsten Feld, also grenzen sie aneinander
        r['felder'].insert(i+1,g);F['routen'][g]+=1
        for a in r['abschnitte']:
            if a['felder_bis']<a['felder_von']:continue
            if a['felder_von']>i:a['felder_von']+=1
            if a['felder_bis']>i:a['felder_bis']+=1
            elif a['felder_bis']==i:a['felder_bis']+=1
        for a,b in zip(r['abschnitte'],r['abschnitte'][1:]):
            if a['felder_bis']>=b['felder_von']>a['felder_von']:b['felder_von']=a['felder_bis']+1
        for q in r.get('pendel') or []:q['glied']+=q['glied']>i
    for x,w in dict(art=1,fels=0,eis=0,griffe=0,haken=0,anteil_eis=0,baustein=0,steil=30,steil_leicht=20,steil_schwer=35,lager=0,h_fels=1).items():F[x][g]=w
    return g
def setze(S,s,r,f,felder,melde):
    """prüft und setzt die Werte am Feld der Stelle"""
    F=S.F;q=s['setze'];alle=felder or [f]
    if s['art'] in BAU and f not in BELEGT and F['art'][f]==2 and (F['eis'][f]==0 or s['art']=='Rinne') and F['baustein'][f]!=BAU[s['art']] and (F['fels'][f]>0)==(s['art']!='Rinne' or F['fels'][f]>0) and F['gletscher'][f]==0:
        if s['art']!='Dach' or F['wand'][f]>0:
            if s['art'] in ('Riss','Verschneidung') and F['haken'][f]>=3:F['haken'][f]=2      # wo ein Riss ist, hält auch ein Haken
            F['baustein'][f]=BAU[s['art']];BELEGT.add(f);melde.append('%s: Feld %d ist jetzt %s'%(s['name'],f,s['art']))
            if s['art']=='Dach':F['steil'][f]=max(F['steil'][f],95);F['steil_schwer'][f]=max(F['steil_schwer'][f],95)
    for k in ('fels','eis','haken'):
        if k in q and F['art'][f]==2 and F[k][f]<q[k]:
            grenze=min([int(x.get('wert_'+k) or 0) for x in S.routen if x['felder'] and f in S._fs(x)] or [10]) if k!='haken' else 9
            if q[k]<=grenze:melde.append('%s: %s %d statt %d'%(s['name'],k,q[k],F[k][f]));F[k][f]=q[k]
            if k=='fels' and F['griffe'][f]==0:F['griffe'][f]=3
    if q.get('lager') and F['lager'][f]<q['lager']:melde.append('%s: Lagerplatz %d statt %d'%(s['name'],q['lager'],F['lager'][f]));F['lager'][f]=q['lager'];F['h_lager'][f]=1
    st=q.get('serac_min',0)
    for x in alle:
        if F['gefahr_serac'][x]<st:F['gefahr_serac'][x]=st;F['serac'][x]=max(float(F['serac'][x]),SERAC[st-1]*1.05);melde.append('%s: Eisschlag Stufe %d auf Feld %d eingetragen'%(s['name'],st,x))
LAGER=re.compile(r'\blagerplatz|\bbiwakpl[aä]tz|letzter flacher platz|letztes lager|erstes hohes lager|einziges lager|^lager\b|notunterkunft|biwakschachtel',re.I)
def ist_lager(s):
    """Die Liste sagt, dass man an dieser Stelle lagern kann"""
    return s['art']=='Lagerplatz' or bool(re.search(r'^lager\b|biwak\b|biwakschachtel',s['name'],re.I)) or any(LAGER.search(s[k]) for k in('was','folge')) and not re.search(r'kaum biwak|platz von lager',s['folge'],re.I)
def guete(name):return 1 if re.search(r'biwak|bivouac|schneehöhle|eishöhle',name,re.I) else 2      # wie in recherche.py: ein bekanntes Lager ohne Angabe ist ein enger Platz, ein Biwak ein Notbiwak
def alter_name(x):return x.get('geschichte') or x['name']      # seit KARTEN-S 6 heißen Lagerplätze nach dem Ort, Biwak und Nummer stehen im alten Namen
def lager_richten(S,J,melde):
    """Güte der Lagerplätze (0 Sitzbiwak, 1 Notbiwak, 2 enger, 3 guter Platz). In einem Teil der Recherche stand dort die Nummer des Lagers oder die Zahl der Betten (KARTEN-S 2). Rückgabe Zahl der berichtigten Orte"""
    F=S.F;nr=set();n=0;zu={}
    for D in J.get('roh') or []:
        O=D.get('orte') or [];z=lambda o:isinstance(o.get('lager'),(int,float))
        if any(z(q) and q['lager']>3 and q['art']=='lager' for q in O):nr|={(o['name'],o['z']) for o in O if z(o) and (re.search(r'\b(Lager|Camp) %d\b'%o['lager'],o['name']) or o['lager']==0)}
    for x in S.orte:
        f=x['feld'];w=x.get('lager');zahl=isinstance(w,(int,float));g=None
        if x['art'] not in('lager','huette'):continue
        if zahl and w>3 or F['lager'][f]>3 and not zahl:g=3 if x['art']=='huette' else guete(alter_name(x))
        elif x['art']=='lager' and zahl and ((alter_name(x).split(' | ')[0],x['z']) in nr or w==0 and re.search(r'asislager|campingplatz|fuß des berges',alter_name(x),re.I)):g=guete(alter_name(x))
        elif x['art']=='lager' and not zahl and F['lager'][f]==0:g=guete(alter_name(x))
        if g is None:continue
        if g!=w or F['lager'][f]!=g:zu[f]=max(zu.get(f,0),g);n+=1;melde.append('Lagerplatz %s: %d statt %s'%(x['name'][:60],g,w if zahl else int(F['lager'][f])))
        if zahl:x['lager']=g
    for x in S.orte:      # teilen sich mehrere Orte ein Feld, gilt der beste Platz
        if x['feld'] in zu and x['art'] in('lager','huette') and isinstance(x.get('lager'),(int,float)):zu[x['feld']]=max(zu[x['feld']],int(x['lager']))
    for f,g in zu.items():F['lager'][f]=g;F['h_lager'][f]=1
    m=F['lager']>3
    if m.any():melde.append('Lagerplatz mit unmöglichem Wert auf %d weiteren Feldern, jetzt enger Platz'%int(m.sum()));F['lager'][m]=2
    return n
def lager_fehlt(F,orte):
    """Prüfung: ein Lagerplatz, an dem man nach den Werten nicht lagern kann, oder ein unmöglicher Wert. Rückgabe Namen"""
    aus=['Feld %d: Lagerwert %d'%(f,F['lager'][f]) for f in np.flatnonzero(F['lager']>3)[:5]]
    for x in orte:
        if not 0<=x['feld']<len(F['lager']) or F['lager'][x['feld']]>0:continue
        if x.get('stelle') and ist_lager(dict(art=x['stelle'],name=x['name'],was=x.get('was') or '',folge=x.get('folge') or '')) or x['art']=='lager' and not (x.get('lager')==0 and not re.search(r'asislager',alter_name(x),re.I)):aus.append(alter_name(x))      # Güte 0 aus der Recherche ist ein Sitzbiwak
    return aus
def lauf(o,projekt=KP,probe=False,nur=False):
    import routen_nachtragen as RN
    d=os.path.join(os.path.abspath(projekt),o)+'/'
    try:J=RN.bau_recherche(o)
    except SystemExit:J={'K':{}}
    J=J or {'K':{}};S=RN.Karte(None,d,J);F=S.F;melde=[];n0=S.n
    schon={x['name']:x['feld'] for x in S.orte if x.get('stelle') and x.get('quelle')=='verfahren/stellen' and x.get('eigen')}
    S.orte[:]=[x for x in S.orte if not (x.get('stelle') and x.get('quelle')=='verfahren/stellen')]      # noch einmal gelaufen: alte Markierungen weg
    for x in S.orte:[x.pop(k,None) for k in ('stelle','was','folge','route','felder','breite_m','laenge_m','engpass','eigen','stelle_name')]
    S.fest=set(np.frombuffer(open(S.O+S.K['stueck']['rand_felder'],'rb').read(),[('feld','<u4'),('a','<u2'),('b','<u2'),('c','<u4')])['feld'].tolist())|{x['feld'] for x in S.orte} if S.K.get('stueck') else {x['feld'] for x in S.orte}
    if 'band' in F:del F['band']
    vorher={k:v.copy() for k,v in F.items()};lg=lager_richten(S,J,melde)
    if S.kfg.get('risse') and not nur:      # von Hand festgelegte Risse der Konfig (risse.py), das gemeinsame Programm setzt sie nicht selbst
        import risse;[melde.append('Riss der Konfig: Feld %d, Haken %d statt %d'%(f,e['risse'],a)) for e,f,a in risse.setzen(F,S.kfg['risse'],S.lokal) if a!=e['risse']]
    b,z=baender(S);F['band']=b;Z=SL.karten();da=[];fehlt=[];offen=[];wert=[]
    namen={k:D['name'] for k,D in Z.items()};ziele={r['ziel'] for r in S.routen}
    FELS={'Riss','Kamin','Verschneidung','Dach','Platte','Quergang','Fels','Band'};L_=[]
    for s in SL.lesen():
        t=SL.berg(s,namen)
        if t is not None and t in ziele:
            q=suche(S,s,t)
            if nur and (q is None or q[3]=='Höhe'):n_=suche_name(S,s,t);q=n_+(1,) if n_ else q      # +1: über den Namen gefunden, das Feld muss dazu passen
            L_.append((s,t,q))
    if nur:L_.sort(key=lambda q:q[2] is not None and q[2][3]=='Höhe')      # erst, was in den Daten beim Namen steht
    voll={x['feld']:x['name'] for x in S.orte if x['art'] not in('gipfel','verweis')}
    for s,t,q in L_:
        if q is None:fehlt.append(s['name']);offen.append((s['name'],s['z'],'keine passende Route oder Höhe auf der Karte'));continue
        if nur and q[3]=='Höhe' and (not s['sicher'] or s['route']=='*'):offen.append((s['name'],s['z'],'Höhe nur geschätzt' if not s['sicher'] else 'keine bestimmte Route'));continue      # unsichere Lagen stehen im Bericht, nicht im Spiel
        mk=next((x for x in S.orte if x['art']=='markant' and not x.get('stelle') and x['name']!=s['name'] and x['name'].startswith(s['name']+' (') and abs(x['z']-s['z'])<120),None)      # derselbe Ort mit langem Namen aus der Recherche
        if nur and len(q)>4 and s['art'] in FELS-{'Band'} and (F['art'][q[1]]!=2 or F['fels'][q[1]]==0):offen.append((s['name'],s['z'],'das Feld bei diesem Namen passt nicht zur Stelle'));continue
        q=q[:4]
        if nur and q[3]=='Höhe':
            f_=q[1];n_=voll.get(f_)
            if n_ and not n_.startswith(s['name']):offen.append((s['name'],s['z'],'an dieser Höhe liegt schon '+n_[:50]));continue
            if s['art'] in FELS and (F['fels'][f_]==0 or F['art'][f_]!=2 and s['art']!='Band') or s['art'] in('Eisfeld','Eisabbruch') and F['eis'][f_]==0 and F['gletscher'][f_]==0:offen.append((s['name'],s['z'],'das Feld an dieser Höhe passt nicht zur Stelle'));continue
        if mk and not nur:mk['name']=s['name']
        r,f,felder,wie=q;e=s['setze'];alt=mk if nur and mk else next((x for x in S.orte if x['name']==s['name'] and abs(x['z']-s['z'])<300 and x['art'] not in('gipfel','verweis')),None)
        if e.get('eisabbruch') or s['art']=='Eisabbruch':
            kb=[x for x in S.kfg.get('eisbrueche',[]) if x['name'].startswith(s['name'])]
            if kb:      # die Kante selbst liegt neben der Route: das Feld mitten auf der Linie der Konfig
                P=np.array([S.lokal(la,lo) for la,lo in kb[0]['linie']]);p=P.mean(0);m=np.flatnonzero(np.hypot(F['x']-p[0],F['y']-p[1])<120);m=m[(F['baustein'][m]==6)] if (F['baustein'][m]==6).any() else m;f=int(m[np.argmin(np.hypot(F['x'][m]-p[0],F['y'][m]-p[1]))]);felder=[int(x) for x in m];wie='Eisabbruch der Konfig'
        if felder and ('eis' in e or 'fels' in e):      # im Abschnitt lieber ein Feld, an dem der Wert schon stimmt
            m=[x for x in felder if all(F[k][x]>=e[k] for k in ('eis','fels') if k in e) and abs(F['z'][x]-s['z'])<120];f=min(m,key=lambda x:abs(F['z'][x]-s['z'])) if m else f
        if e.get('flach'):      # Rücken oder Sattel: das flachste Feld im Umkreis, die Route läuft oft am Rand vorbei
            m=np.flatnonzero((np.hypot(F['x']-F['x'][f],F['y']-F['y'][f])<e['flach'])&(np.abs(F['z']-s['z'])<100)&(F['wand']==0)&(F['art']!=3))
            if len(m):f=int(m[np.argmin(F['steil'][m]+np.abs(F['z'][m]-s['z'])/20)])
        if e.get('eigen') and not nur:
            g=schon.get(s['name'])      # beim zweiten Lauf gibt es das eigene Feld schon
            if g is None:
                w_=[x for x in r['felder'] if F['wand'][x]>0 and x not in S.fest];f=min(w_,key=lambda x:abs(F['zmax'][x]-s['z'])) if w_ else f      # die Oberkante eines Felds, die der Höhe am nächsten liegt
                g=schneide(S,r,f,s)
            if g is not None and g in r['felder']:      # das Band gehört zu dem Abschnitt, der seinen Namen trägt
                i=r['felder'].index(g)
                for a_,b_ in zip(r['abschnitte'],r['abschnitte'][1:]):
                    if a_['felder_bis']==i and a_['felder_von']<i and b_['felder_von']==i+1 and re.search(s['such'],b_['name'],re.I) and not re.search(s['such'],a_['name'],re.I):a_['felder_bis']-=1;b_['felder_von']-=1
            if g is not None:f=g;melde.append('%s: eigenes Feld %d'%(s['name'],g));wie='eigenes Feld'
        if s['art']=='Eisabbruch' and wie!='Eisabbruch der Konfig':      # die Eiskante selbst: das steilste Eis nahe dem Ort, sonst bleibt das Feld der Route
            c=alt['feld'] if alt else f;m=np.flatnonzero((np.hypot(F['x']-F['x'][c],F['y']-F['y'][c])<250)&(np.abs(F['z']-s['z'])<130)&((F['gletscher']>0)|(F['boden']==5)|(F['boden']==4))&(F['steil']>=48)&(F['eis']>0)&(F['fels']==0))
            if len(m):f=int(m[np.argmax(F['steil'][m].astype(float)-np.hypot(F['x'][m]-F['x'][c],F['y'][m]-F['y'][c])/20)])
        if nur and wie=='Ort' and not alt:alt=next((x for x in S.orte if x['feld']==f and re.search(s['such'],x['name'],re.I) and not x.get('stelle')),None)
        if e.get('schnee_daneben'):      # Schneefleck in der Felswand: das flachste Feld neben der Route, über das keine Route geht. Einzige Stelle, an der das Feld selbst ein anderes wird
            sys.path.append(os.path.join(H,'programm'));import stelle as LT
            g_=int(alt['feld']) if alt and F['boden'][alt['feld']]==4 and F['fels'][alt['feld']]==0 else min((g for x in (felder or [f]) for g in S.nb(x) if F['routen'][g]==0 and F['art'][g]==2),key=lambda g:F['steil'][g]);f=int(g_)
            if F['fels'][f]:S.setze(f,dict(name=s['name'],baustein='Firnhang'),0,LT.tab_eis(int(F['steil'][f])));vorher={k:F[k].copy() for k in vorher};melde.append('%s: Feld %d ist jetzt Schnee, Eis %d'%(s['name'],f,F['eis'][f]))
        if alt and e.get('umzug') and alt['feld']!=f and wie!='Höhe':melde.append('%s: rückt auf Feld %d'%(s['name'],f));alt.update(feld=int(f),x=round(float(F['x'][f]),1),y=round(float(F['y'][f]),1),hoehe_modell=round(float(F['z'][f])))
        if nur and alt:f=alt['feld']
        elif alt and alt['feld']!=f and (s['art']=='Eisabbruch' or abs(F['z'][alt['feld']]-s['z'])>40):
            a_=alt['feld']
            if F['lager'][a_]>=2 and not any(x is not alt and x['feld']==a_ for x in S.orte):F['lager'][f]=max(F['lager'][f],F['lager'][a_]);F['h_lager'][f]=1;F['lager'][a_]=1      # der Lagerplatz zieht mit um
            alt.update(feld=int(f),x=round(float(F['x'][f]),1),y=round(float(F['y'][f]),1),hoehe_modell=round(float(F['z'][f])))      # der Ort lag neben der Route
        elif alt and wie!='eigenes Feld':f=alt['feld']
        if nur:      # Weg A: die Werte der Felder bleiben, was nicht passt, steht im Bericht
            wert+=[(s['name'],k,int(F[k][f]),e[k]) for k in('fels','eis','haken') if k in e and F['art'][f]==2 and F[k][f]<e[k]]
            if e.get('serac_min') and max(int(F['gefahr_serac'][x]) for x in (felder or [f]))<e['serac_min']:wert.append((s['name'],'Eisschlag',int(F['gefahr_serac'][f]),e['serac_min']))
            if e.get('lager') and F['lager'][f]<e['lager']:melde.append('%s: Lagerplatz %d statt %d'%(s['name'],e['lager'],F['lager'][f]));F['lager'][f]=e['lager'];F['h_lager'][f]=1
        else:setze(S,s,r,f,felder,melde)
        if ist_lager(s) and F['lager'][f]==0:g_=guete(s['name']+' '+s['was']+' '+s['folge']) if not re.search('hütte',s['name']+s['was'],re.I) else 3;F['lager'][f]=g_;F['h_lager'][f]=1;melde.append('%s: Lagerplatz %d statt 0'%(s['name'],g_))
        if s['art']=='Band' or 'band' in e:F['band'][f]=max(F['band'][f],2 if (F['art'][f]<=1) else 1)
        x=alt if alt else dict(art='markant',name=s['name'],x=round(float(F['x'][f]),1),y=round(float(F['y'][f]),1),z=s['z'],feld=int(f),hoehe_echt=s['z'],hoehe_modell=round(float(F['z'][f])),baujahr=None,lager=None,unterkunft=None,quelle='verfahren/stellen',herkunft='belegt' if s['sicher'] and wie in('Wegpunkt','Abschnitt','Ort') else 'geschätzt')
        if alt and nur and alt.get('stelle'):x=dict(art='markant',name=s['name'],x=x['x'],y=x['y'],z=x['z'],feld=int(f),hoehe_echt=x.get('hoehe_echt'),hoehe_modell=x.get('hoehe_modell'),baujahr=None,lager=None,unterkunft=None,quelle='verfahren/stellen',herkunft='geschätzt');S.orte.append(x)      # ein Ort trägt nur eine Stelle
        x.update(stelle=s['art'],was=s['was'],folge=s['folge'],route=r['id'],**{k:e[k] for k in ('breite_m','laenge_m','engpass','eigen') if k in e})
        if x['name']!=s['name']:x['stelle_name']=s['name']      # der Ort hieß in der Recherche schon anders und behält seinen Namen
        voll.setdefault(int(f),s['name'])
        if felder and len(felder)>1:x['felder']=felder
        if not alt and not any(y is x for y in S.orte):S.orte.append(x)
        da.append((s['name'],s['z'],f,wie,{k:int(F[k][f]) for k in ('z','steil','art','baustein','fels','eis','haken','griffe','lager','band','gefahr_law','gefahr_stein','gefahr_serac')}))
    if len(S.F['band'])<S.n:F['band']=np.append(F['band'],np.zeros(S.n-len(F['band']),'u1'))
    if not any(c['name']=='band' for c in S.D.fj['spalten']):S.D.fj['spalten'].append(dict(name='band',typ='u1',von=0,einheit='',herkunft='berechnet'))
    S.D.F.setdefault('band',np.zeros(0,'u1'));kl=(F['art']==2)&(F['wand']>0)
    print(o,'Bänder:',z,'| schmal',int((F['band']==1).sum()),'ganzes Feld',int((F['band']==2).sum()),'von',int(kl.sum()),'Wandfeldern')
    print('  Stellen markiert',len(da),'nicht gefunden',fehlt)
    for x in da:print('   ',x)
    for m in melde:print('  *',m)
    for x in offen:print('  offen',x)
    for x in wert:print('  Wert passt nicht',x)
    lf=lager_fehlt(F,S.orte)
    if lf:print('  Lagerplatz ohne Güte',lf);return 1
    if nur:      # nichts darf sich geändert haben außer Band und Lager
        an=[k for k in vorher if k not in('lager','h_lager','band') and not np.array_equal(vorher[k],F[k])]
        if an or S.n!=n0:print('  NEIN, geändert',an,S.n,n0);return 1
    json.dump(dict(karte=o,schmal=int((F['band']==1).sum()),ganz=int((F['band']==2).sum()),stellen=[x[0] for x in da],offen=offen,wert=wert,lager=lg+sum('Lagerplatz' in m and ':' in m and not m.startswith('Lagerplatz') for m in melde)),open('/tmp/stellen_%s.json'%o,'w'),ensure_ascii=False)
    Fe=[x for x in ([] if nur else S.pruefe([],set())) if not re.match(r'Form von Feld (%s)$'%'|'.join(str(x['feld']) for x in S.orte),x)] if S.geteilt or melde else []
    if Fe:print('  NEIN',Fe[:8]);return 1
    if not probe:
        ix=[os.path.join(os.path.abspath(projekt),'index.json'),d+'massiv.json'];bl=[open(q,'rb').read() for q in ix];g=S.schreibe(None)
        if nur:
            for q,b_ in zip(ix,bl):open(q,'wb').write(b_)
        t=json.dumps(S.orte,ensure_ascii=False)
        if open(d+'orte.json',encoding='utf8').read().strip()!=t:open(d+'orte.json','w',encoding='utf8').write(t);g.append('orte.json')
        print('  geschrieben',len(g),'Dateien')
    print('  JA');return 0
if __name__=='__main__':
    a=[x for x in sys.argv[1:] if not x.startswith('--')];p=sys.argv[sys.argv.index('--projekt')+1] if '--projekt' in sys.argv else KP
    if p in a:a.remove(p)
    sys.exit(lauf(a[1],p,'--probe' in sys.argv or a[0]=='zaehle','--nur' in sys.argv))

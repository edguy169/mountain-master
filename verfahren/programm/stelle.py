"""Kurze schwere Stellen (Auftrag KARTEN-E, 26.12.2026): Wie lang ist die schwere Stelle eines Abschnitts, und wie schwer ist der Rest?
stelle(a) liest das aus dem Abschnitt der Recherche. Eigene Angaben gehen vor: stelle_m (Länge der schweren Stelle), sonst_fels und sonst_eis (Wert des übrigen Abschnitts).
Steht nichts davon da, zählt der Text (Name des Abschnitts). Nur wenn er eine kurze Stelle, einzelne Seillängen oder eine Höchstneigung nennt, gibt es eine Angabe, sonst None.
Rückgabe: dict(art 'stelle' oder 'neigung', n Zahl der Stellen, m Länge je Stelle, fels und eis Wert des Rests). Bei 'neigung' (Eis bis N Grad) zählt je Feld die eigene Steilheit, höchstens einen Wert unter dem Abschnitt."""
import re,math
def ganz(x):
    try:return int(x or 0)
    except (TypeError,ValueError):return 0
def tab_fels(st):return next((w for g,w in ((35,1),(45,2),(60,3),(67,4),(75,5),(82,6),(89,7)) if st<=g),8)      # Konzept, Wie schwer ein Feld ist
def tab_eis(st):return next((w for g,w in ((30,1),(40,2),(50,3),(60,4),(75,5),(82,6)) if st<=g),7)      # Konzept, Im Eis
ROEM={'I':1,'II':2,'III':3,'IV':4,'V':5,'VI':6,'VII':7,'VIII':8,'IX':8,'X':8,'XI':9}
FR={'3':3,'4a':4,'4b':4,'4c':5,'5a':5,'5b':5,'5c':6,'6a':6,'6b':7,'6c':8}
YDS=((3,3),(5,4),(7,5),(9,6),(10,7),(12,8))
ZAHL={'ein':1,'eine':1,'einer':1,'einem':1,'einen':1,'zwei':2,'drei':3,'vier':4,'zweite':1,'letzte':1}
GRAD=re.compile(r'(?<![\w.,-])(?:(?P<r>VIII|VII|VI|IV|IX|XI|X|V|III|II|I)(?:\+|-|−|\b)(?![\w])|5\.(?P<y>\d+)[a-d]?|(?P<f>[4-9][abc])\+?(?!\w)|(?P<u>[2-7])(?: plus| minus|\+)(?!\w))')
def grade(t):
    o=[]
    for m in GRAD.finditer(t):
        vor=t[max(0,m.start()-9):m.start()]
        if re.search(r'(Lager|Camp|Biwak|Teil|Mt\.|Turm|Stufe|Sektor|Peak|Kopf|A)\s$',vor):continue      # Lager IV ist kein Grad
        w=ROEM[m['r']] if m['r'] else next((v for g,v in YDS if int(m['y'])<=g),8) if m['y'] else min(FR.get(m['f'],9 if m['f'][0]=='9' else 8)+(m['f']=='6a' and t[m.end()-1]=='+'),9) if m['f'] else int(m['u'])
        o.append((m.start(),m.end(),w,0 if m['r'] or m['u'] else 1))
    return o
STELLE=re.compile(r'(?:\b(?P<n>ein|eine|einer|einem|einen|zwei|drei|vier|einzelne[rnms]?|kurze[rnms]?)\s+(?:kurze[rnms]?\s+|einzelne[rnms]?\s+|schwere[rnms]?\s+|technisch\s+|schwierige[rnms]?\s+|künstliche[rnms]?\s+)*)?(?P<s>(?:Schlüssel|Fels|Kletter|Misch|Mixed)?[Ss]tellen?|Schlüssellängen?|Schlüssel|Seillängen?|Längen?|SL)\b')
KURZ=re.compile(r'\b(?:mit|ein|eine|einem|einer|einen|dann|und|auf|über|zuletzt|an)\s+(?:\w+\s+){0,1}?kurze[rnms]?,?\s+(?:[\w-]+\s+){0,3}?(?:\w*[Ss]telle|\w*[Rr]iss|\w*[Aa]ufschwung|\w*[Üü]berhang|\w*[Ss]teilstufe|\w*[Ww]andstelle|\w*[Ss]tufe|\w*[Kk]amin)\b|\bkurz\s+(?:bis\s+|rund\s+)?\d\d\b|einzelne[nrm]?\s+\w*[Ss]tellen')
METER=re.compile(r'(?<![\d.])(\d+(?:[.,]\d+)?)\s*(m|Metern?)\b(?!\s*(?:Fixseil|Stahlseil|Höhe|unter|über|lang))')
def laenge(a):
    if a.get('laenge_m'):return float(a['laenge_m'])
    h=abs((a.get('bis_z') or 0)-(a.get('von_z') or 0));return h/max(math.sin(math.radians(max(ganz(a.get('steil_grad')) or 45,12))),.2)
def _rest(a,wf,we,unten):
    """Wert des Rests: was der Text nennt, sonst nach der Neigung des Abschnitts, höchstens zwei Werte leichter"""
    st=ganz(a.get('steil_grad')) or 45
    if wf>=we:
        nf=min(wf-1,unten) if unten else min(wf-1,max(tab_fels(st),wf-2));return nf,min(we,max(nf,3)) if we>=wf and re.search(r'\bM\d|[Mm]ix|[Mm]isch|schottisch',str(a.get('name'))) else we
    return wf,max(min(we-1,tab_eis(st)),we-1)
def stelle(a):
    wf,we=ganz(a.get('fels')),ganz(a.get('eis'));w=max(wf,we)
    if a.get('stelle_m') is not None:      # von Hand
        if not a['stelle_m']:return None      # 0 heißt: der ganze Abschnitt ist so schwer
        nf,ne=_rest(a,wf,we,None);nf=ganz(a['sonst_fels']) if a.get('sonst_fels') is not None else nf;ne=ganz(a['sonst_eis']) if a.get('sonst_eis') is not None else ne
        return dict(art='stelle',n=ganz(a.get('stelle_zahl')) or 1,m=float(a['stelle_m']),fels=min(nf,wf),eis=min(ne,we))
    if w<3 or a.get('abseilen'):return None
    t=str(a.get('name') or '');t0=re.sub(r'\([^)]*(?:m\b|Fuß|Höhe)[^)]*\)','',t);L=laenge(a)
    if re.search(r'Gesamtgrad|[Gg]anze Route|anhaltend|durchgehend|ohne leichte',t):return None
    if wf>=3 and wf>=we:
        G=grade(t0);best=None
        for m in STELLE.finditer(t0):
            hin=[g for g in G if (0<=g[0]-m.end()<=16 and not re.search(r'[,;:.] ',t0[m.end():g[0]])) or (0<=m.start()-g[1]<=3 and ',' not in t0[g[1]:m.start()])]      # „V+, Schlüsselstelle“ meint den ganzen Abschnitt
            if not hin or 'Platzhalter' in t or re.search(r'viele\b[^,;]*$',t0[:m.start()]):continue
            g=max(hin,key=lambda g:g[2])
            if g[2]<wf-g[3]:continue      # nicht die schwerste Stelle
            vor=t0[:m.start()];lang=re.search(r'[lL]änge|SL$',m['s']);n=ZAHL.get((m['n'] or '').lower(),0)
            if lang:      # eine Seillänge zählt nur, wenn sie ausdrücklich einzeln genannt ist und nicht der ganze Abschnitt so heißt
                if not('chlüssel' in m['s'] or re.search(r'(schwerste|schwersten)\s*$',vor) or (n and len(vor)>8)) or re.match(r'\W*(\w+ ){0,2}$',vor):continue
                n=n or (2 if m['s'].endswith('n') else 1);mm=45.
            else:
                if len(vor)<3 and len(t0)-m.end()<8 and not m['n']:n=0
                n=n or (max(2,min(6,round(L/150))) if m['s'].endswith('n') else 1);mm=12.
            if best is None or n*mm>best[0]*best[1]:best=(n,mm,g)
        if best and best[0]*best[1]<.5*L:
            u=[g[2] for g in G if g[2]<wf and g is not best[2]];nf,ne=_rest(a,wf,we,max(u) if u else None);return dict(art='stelle',n=best[0],m=best[1],fels=nf,eis=ne)
    k=KURZ.search(t0)
    if k:
        if we>wf and not re.search(r'Eis|Firn|Schnee|Grad|steil|senkrecht|Stelle|Aufschwung|Stufe',t0[k.start():k.end()+25]):k=None
    if k:
        e=t0[k.start():k.end()+22];mm=METER.search(e) or METER.search(t[k.start():k.end()+40]);m_=float(mm[1].replace(',','.')) if mm else 15.*(2 if re.search('einzelne',e) else 1)
        u=[g[2] for g in grade(t0) if g[2]<wf] if wf>=we else []
        n_=2 if 'einzelne' in e else 1
        if m_<.5*L:nf,ne=_rest(a,wf,we,max(u) if u else None);return dict(art='stelle',n=n_,m=m_/n_,fels=nf,eis=ne)
    if we>=3 and wf<=we and L>=60:      # „Firnhang bis 60 Grad“: das ist die steilste Stelle, nicht der ganze Hang. „50 bis 60 Grad“ gilt dagegen für den ganzen Abschnitt
        m=re.search(r'(?:\b(\d\d)\s*)?\bbis (?:zu |rund |etwa )?(\d\d) Grad',t0)
        if m and not m[1] and not re.search(r'\d\d (?:Grad )?$',t0[:m.start()]) and tab_eis(int(m[2]))>=we:return dict(art='neigung',m=None,fels=wf,eis=we-1)
    return None
# ---------- auf die Felder ----------
def stellen_waehlen(laengen,wert,steil,n,m):
    """Welche Felder eines Abschnitts die schwere Stelle tragen: n Stellen von je m Metern, dort, wo das Feld schon am schwersten und steilsten ist. Mindestens ein Feld.
    laengen: Weg je Feld in Metern, wert: jetziger Wert, steil: Steilheit. Rückgabe Menge der Plätze in der Liste"""
    N=len(laengen);aus=set();n=max(1,min(n,N))
    if m<=max(laengen):      # jede Stelle passt in ein Feld
        return set(sorted(range(N),key=lambda i:(-wert[i],-steil[i],i))[:n])
    ziel=n*m;best=None
    for i in range(N):
        s=0.;j=i
        while j<N and s<ziel:s+=laengen[j];j+=1
        k=(max(wert[i:j]),sum(wert[i:j])/(j-i),sum(steil[i:j])/(j-i))
        if s>=ziel*.8 or j-i==N:best=max(best,(k,-i,j)) if best else (k,-i,j)
    return set(range(-best[1],best[2])) if best else set(range(N))
FELS_NEBEN=45      # ab dieser Steilheit ist ein Nachbarfeld aus Fels eine Wand, aus der Steine kommen
def stein_auslauf(F,a,b,belegt=()):
    """Steine bleiben auf flachem Gletscher und Firn liegen (unter 30 Grad, so steil muss es für die Reibung in kern.c sein). Rückgabe: Felder, auf denen die Gefahr aufhört.
    a, b: Nachbarpaare. Direkt am Fuß einer Felswand bleibt sie, ebenso auf Feldern, für die die Recherche Steinschlag auf dem Gletscher nennt (belegt)"""
    import numpy as np
    fl=(F['steil']<30)&((F['gletscher']>0)|np.isin(F['boden'],(4,5)))&((F['stein']>0)|(F['gefahr_stein']>0));fe=(F['steil']>=FELS_NEBEN)&(F['boden']==0)&(F['gletscher']==0)&(F['art']!=3)
    a=np.asarray(a).astype(np.int64);b=np.asarray(b).astype(np.int64);nah=np.zeros(len(fl),bool);nah[a[fe[b]]]=True;nah[b[fe[a]]]=True;fl&=~nah
    if len(belegt):fl[np.array(sorted(belegt),np.int64)]=False
    return np.flatnonzero(fl)
def stein_auf_eis(a):
    """nennt die Recherche Steinschlag ausdrücklich in einem Abschnitt, der selbst über Gletscher oder Firn führt?"""
    return a.get('gefahr')=='stein' and a.get('baustein') in ('Flacher Gletscher','Gletscherbruch','Randkluft','Firnhang') and bool(re.search('teinschl|Steine',str(a.get('name'))))
def weich(a,felder,steil,wert):
    """beim Bau: Felder eines Abschnitts, die leichter sind als seine schwere Stelle. felder: Felder des Abschnitts der Reihe nach mit Weglänge [(Feld, Meter)]. Rückgabe {Feld: (Fels, Eis)}"""
    wf,we=ganz(a.get('fels')),ganz(a.get('eis'));x=dict(art='neigung',fels=wf,eis=we-1) if a.get('neigung') else stelle(a)
    if not x or len(felder)<2:return {}
    k=[f for f,_ in felder];st=[int(steil[f]) for f in k]
    if x['art']=='neigung':m=max(range(len(k)),key=lambda i:st[i]);return {f:(wf,max(we-1,tab_eis(s))) for i,(f,s) in enumerate(zip(k,st)) if i!=m and max(we-1,tab_eis(s))<we}
    b=stellen_waehlen([l for _,l in felder],[int(wert[f]) for f in k],st,x['n'],x['m']);return {f:(x['fels'],x['eis']) for i,f in enumerate(k) if i not in b}
def steine_beim_bau(F,P,routen,R):
    """beim Bau, wenn Felder, Nachbarn P und Routen feststehen (stueck.py): Steine enden auf flachem Gletscher, dazu die Höchstwerte von Hand (stein_hoechstens). R: Recherche"""
    import numpy as np
    A={r['id']:{a['name']:a for a in r['abschnitte']} for D in R for r in D['routen']};be=set();ho={}
    for r in routen:
        for b in r.get('abschnitte') or []:
            a=A.get(r['id'],{}).get(b['name'])
            if a is None or b.get('abseilen') or b['felder_bis']<b['felder_von']:continue
            k=r['felder'][b['felder_von']:b['felder_bis']+1]
            if stein_auf_eis(a):be|=set(k)
            if a.get('stein_hoechstens') is not None:ho.update({f:float(a['stein_hoechstens']) for f in k})
            if a.get('fixseile'):b['fixseile']=True
    e=stein_auslauf(F,P[:,0],P[:,1],be);F['stein'][e]=0;F['gefahr_stein'][e]=0
    for f,h in ho.items():
        if F['stein'][f]>h:F['stein'][f]=h;F['gefahr_stein'][f]=int(np.digitize(h,(.01,.04,.12)))
    return len(e)
# ---------- Linie viel steiler als in der Recherche ----------
ZU_STEIL=25
def zu_steil(F,r,A):
    """Abschnitte einer Route, deren Felder in der Mitte mindestens 25 Grad steiler sind, als die Recherche sagt (20 bis 50 Grad, ab vier Feldern). A: {Platz des Abschnitts: Angaben der Recherche}.
    Meist hat ein geschätzter Punkt die Linie in eine Wand gezogen. Rückgabe [(Platz, Soll, Ist)]"""
    import numpy as np
    aus=[]
    for x,b in enumerate(r.get('abschnitte') or []):
        a=A.get(x);k=r['felder'][b['felder_von']:b['felder_bis']+1] if b['felder_bis']>=b['felder_von'] else []
        if a is None or b.get('abseilen') or len(k)<4:continue
        sg=ganz(a.get('steil_grad'));m=float(np.median(F['steil'][np.array(k)]))
        if 20<=sg<=50 and m>=sg+ZU_STEIL:aus.append((x,sg,int(m)))
    return aus
def linien_melden(F,routen,R):
    """beim Bau: meldet jede Linie, die viel steiler läuft als in der Recherche. Leer heißt, alles passt"""
    A={r['id']:{a['name']:a for a in r['abschnitte']} for D in R for r in D['routen']};aus=[]
    for r in routen:
        if not r.get('felder'):continue
        q=A.get(r['id'],{})
        for x,sg,m in zu_steil(F,r,{x:q.get(b['name']) for x,b in enumerate(r['abschnitte'])}):aus.append('%s, %s: %d statt %d Grad'%(r['name'],r['abschnitte'][x]['name'][:70],m,sg))
    print('Linien viel steiler als in der Recherche:',len(aus),'(danach linien_steil.py suche ORDNER --merken und neu legen)' if aus else '',flush=True)
    for t in aus:print('   ZU STEIL',t,flush=True)
    return aus

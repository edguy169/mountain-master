"""Widerspruchspruefung fuer alle Felder eines Massivs.
   python3 verfahren/widerspruch.py NN            prueft jedes Feld gegen alle Regeln und schreibt widerspruch.txt
   python3 verfahren/widerspruch.py NN --stichprobe   schreibt 40 Felder aus, so wie der Spieler sie sieht, zum Durchlesen (20 zufaellige, 20 seltsame)
   python3 verfahren/widerspruch.py NN --selbst   Selbsttest: baut in jede Regel absichtlich einen Fehler ein und schaut, ob er gefunden wird
Jede Regel ist eine Zeile in regeln(). Findet jemand einen Fehler, den das Programm nicht kennt, kommt zuerst hier eine neue Zeile dazu, danach wird der Fehler behoben.
FEHLER muss 0 sein, sonst ist das Massiv nicht fertig. HINWEIS heisst ansehen, kann aber stimmen."""
import sys,os,json,collections,numpy as np
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from pruefen import Daten
BEISPIELE=5
class Z:            # Spalten mit Namen, fehlende Spalten sind 0
    def __init__(s,F,n):s.F={k:np.array(v) for k,v in F.items()};s.n=n
    def __getattr__(s,k):
        if k in('F','n'):raise AttributeError(k)
        v=s.F.get(k)      # nicht bei jedem Zugriff ein neues Feld aus Nullen anlegen, bei 750.000 Feldern dauert die Pruefung sonst Stunden
        if v is None:v=s.F[k]=np.zeros(s.n)
        return v
def grundwert(steil):   # Konzept "Wie schwer ein Feld ist": von, bis je Steilheit
    return np.select([steil<=45,steil<=60,steil<=75,steil<=90],[1,3,4,6],8),np.select([steil<=45,steil<=60,steil<=75,steil<=90],[2,3,5,7],8)
def regeln(D,f):
    V=D.fj['verzeichnis'];nr=lambda art,*namen:[V[art].index(x) for x in namen if x in V[art]]
    ist=lambda sp,art,*namen:np.isin(getattr(f,sp),nr(art,*namen))
    ort=np.zeros(D.n,bool);ort[[o['feld'] for o in D.orte if o['art']!='gipfel' and o.get('feld') is not None]]=True
    dz=f.zmax-f.zmin;kl=f.art==2;route=f.routen>0;lo,hi=grundwert(f.steil.astype(int));g=f.griffe.astype(int)
    eis=ist('boden','boden','Firn','Eis');fels=kl&(f.fels>0)
    a,b=D.N['a'].astype(np.int64),D.N['b'].astype(np.int64);spalt=np.maximum(f.zmin[a],f.zmin[b])-np.minimum(f.zmax[a],f.zmax[b]);luecke=np.zeros(D.n);np.maximum.at(luecke,a,spalt);np.maximum.at(luecke,b,spalt)
    w=np.maximum(f.fels,f.eis);mx=np.zeros(D.n);mi=np.full(D.n,99.);np.maximum.at(mx,a,w[b]);np.maximum.at(mx,b,w[a]);np.minimum.at(mi,a,w[b]);np.minimum.at(mi,b,w[a])
    R=[]
    F_=lambda name,maske,kaputt=None:R.append(('FEHLER',name,maske,kaputt));H_=lambda name,maske,kaputt=None:R.append(('HINWEIS',name,maske,kaputt))
    # Form und Hoehe
    F_('Steil ab 60 Grad, aber unter 5 m Höhenunterschied',(f.steil>=60)&(dz<5),dict(steil=90,zmin=1609,zmax=1609))
    F_('Höhe liegt nicht zwischen tiefstem und höchstem Punkt',(f.z<f.zmin-1)|(f.z>f.zmax+1)|~np.isfinite(f.z),dict(z=-500))
    F_('Höher als 110 m',(dz>110)&(f.art!=3)&(f.art!=0),dict(zmin=1000,zmax=1300,art=2))
    F_('Zwischen zwei Nachbarfeldern fehlen mehr als 15 m Höhe',luecke>15,dict(zmin=9000,zmax=9010,z=9005))
    F_('Mittlere Steilheit liegt nicht zwischen leichtester und steilster Stelle',(f.steil_leicht.astype(int)>f.steil.astype(int)+1)|(f.steil_schwer.astype(int)<f.steil.astype(int)-1),dict(steil_leicht=89,steil=20))
    # Schwierigkeit
    F_('Spiegelglatt ab 70 Grad, aber frei unter 9 (ohne echte Route)',fels&~route&(g==5)&(f.steil>=70)&(f.fels<9),dict(art=2,griffe=5,steil=85,fels=6,routen=0))
    F_('Schwierigkeit passt nicht zu Steilheit und Griffen (ohne echte Route)',fels&~route&(g>0)&((f.fels<lo-np.select([g<=2,g==3],[2,1],0))|((f.fels>hi+np.select([g<=2,g==3,g==4],[0,1,2],3))&~((g==5)&(f.steil>=70)&(f.fels>=9)))),dict(art=2,griffe=3,steil=85,fels=2,routen=0))
    F_('Klettern ohne Schwierigkeit',kl&(f.fels==0)&(f.eis==0),dict(art=2,fels=0,eis=0))
    F_('Schwierigkeit, obwohl man dort geht oder Wasser ist',~kl&((f.fels>0)|(f.eis>0)),dict(art=1,fels=4))
    F_('Gehgelände steiler als 50 Grad',((f.art==0)|(f.art==1))&(f.steil>50),dict(art=1,steil=70,fels=0,eis=0))
    F_('Fels ohne Angabe zu Griffen',fels&(g==0),dict(art=2,fels=5,griffe=0))
    F_('Wert 9 oder 10 auf einer echten Route ohne Beleg',route&(w>=9)&(f.h_fels!=1),dict(routen=1,fels=9,h_fels=3,art=2))
    F_('Eis gibt es nur bis 9',f.eis>9,dict(eis=10))
    F_('Gehfeld in einem Abschnitt ab Fels 3 einer echten Route (ohne eingetragenes Band oder Lager)',gehfelder(D,f,ort))      # Nachtrag vom 17.12.2026: Plattenrouten am Half Dome standen auf Gehgelände mit Fels 0
    # Haken
    F_('Fels ab 6 ohne Angabe zu Haken',fels&(f.fels>=6)&(f.haken==0),dict(art=2,fels=7,haken=0))
    F_('Haken-Angabe, obwohl der Fels unter 6 ist',(f.haken>0)&(f.fels<6),dict(haken=2,fels=3))
    F_('Spiegelglatt ab 70 Grad, aber nicht „nur mit Bohrhaken“ (ohne echte Route)',fels&~route&(g==5)&(f.steil>=70)&(f.haken!=4),dict(art=2,griffe=5,haken=1,fels=9,steil=85,routen=0))
    F_('Riss oder Verschneidung, aber kaum Risse oder nur Bohrhaken',ist('baustein','baustein','Riss','Verschneidung')&(f.haken>=3),dict(baustein='Riss',haken=4,fels=8))
    F_('Riss oder Verschneidung, aber kleine Leisten oder spiegelglatt (ohne echte Route)',ist('baustein','baustein','Riss','Verschneidung')&~route&(g>=4),dict(baustein='Riss',griffe=5,routen=0,art=2,fels=5,steil=60,haken=0))      # gefunden beim Lesen der Stichprobe am 17.12.2026, nach dem Sperren zu leichter Wände
    # Gelaende
    F_('Steile Wand unter 60 Grad',ist('baustein','baustein','Steile Wand')&(f.steil<60),dict(baustein='Steile Wand',steil=30))
    F_('Dach oder Überhang unter 75 Grad',ist('baustein','baustein','Dach und Überhang')&(f.steil<75),dict(baustein='Dach und Überhang',steil=40))
    F_('Leichter Fels mit Wert über 5 oder steiler als 75 Grad',ist('baustein','baustein','Leichter Fels')&((f.fels>5)|(f.steil>75)),dict(baustein='Leichter Fels',fels=8,steil=85))
    F_('Weg und Geröll steiler als 50 Grad',ist('baustein','baustein','Weg und Geröll')&(f.steil>50),dict(baustein='Weg und Geröll',steil=70))
    F_('Wiese, Wald, Geröll, Moräne, Sand oder Weg steiler als 65 Grad',ist('boden','boden','Wiese','Wald','Geröll','Moräne','Sand','Weg')&(f.steil>65),dict(boden='Wald',steil=85))
    F_('Wasser steiler als 35 Grad',ist('boden','boden','Wasser')&(f.steil>35),dict(boden='Wasser',steil=80))
    F_('Eis-Schwierigkeit ohne Firn, Eis oder vereisten Fels',(f.eis>0)&~eis&(f.gletscher==0)&~ist('baustein','baustein','Fels mit Schnee und Eis','Steiles und dünnes Eis','Raueis und Eispilz','Rinne'),dict(eis=5,boden='Wiese',gletscher=0,baustein='Platte'))
    F_('Spalten oder Randkluft ohne Gletscher',((f.spalten>0)|(f.randkluft>0))&(f.gletscher==0),dict(spalten=2,gletscher=0))
    vs=ist('baustein','baustein','Verschneidung')&(f.wand>0)&~route;nw=max(int(((f.wand>0)&~route).sum()),1)      # gefunden beim Lesen der Stichprobe am 17.12.2026: am Rand jedes Wandnetzes stand Verschneidung
    F_('Mehr als ein Viertel der Felder in Wandnetzen ist Verschneidung (ohne echte Route)',vs&(vs.sum()/nw>.25))
    # Grat und Wechten
    F_('Grat in einer Wand von vorn oder steiler als 70 Grad',(f.grat>0)&((f.steil>70)|((f.wand>0)&(f.steil>60))),dict(grat=1,steil=88))
    F_('Wechte ohne Grat oder ohne Richtung',(f.wechte>0)&((f.grat==0)|(f.wechte_richtung==255)),dict(wechte=2,grat=0))
    # Lager
    F_('Guter Platz steiler als 35 Grad (ohne belegten Ort)',(f.lager==3)&(f.steil>35)&~ort,dict(lager=3,steil=80))
    F_('Enger Platz steiler als 55 Grad (ohne belegten Ort)',(f.lager==2)&(f.steil>55)&~ort,dict(lager=2,steil=80))
    # Gefahr: wer mehr Treffer hat, darf keine kleinere Stufe haben
    for sp,st in(('stein','gefahr_stein'),('serac','gefahr_serac')):
        x,s=getattr(f,sp),getattr(f,st);m=np.zeros(D.n,bool)
        for k in(1,2,3):
            if (s==k).any():m|=(s<k)&(x>np.percentile(x[s==k],50)+1e-9)
        F_('Gefahrenstufe passt nicht zu den Treffern, '+sp,m,{sp:1e6,st:0} if (s>0).any() else None)
    F_('Lawinenhang steiler als 65 Grad',(f.law_hang>0)&(f.steil>65),dict(law_hang=1,steil=85))
    # Nur Hinweise
    H_('Alle Nachbarn mindestens 4 Punkte leichter oder schwerer',kl&(mi<99)&((w-mx>=4)|(mi-w>=4)))
    k=[f.art,np.minimum(f.steil//15,5),f.fels,f.eis,f.griffe,f.haken,f.baustein,f.boden,f.grat>0];s=np.zeros(D.n,np.int64)
    for x in k:s=s*23+np.asarray(x).astype(np.int64)
    u,inv,c=np.unique(s,return_inverse=True,return_counts=True);H_('Kombination, die es im ganzen Massiv höchstens zweimal gibt',c[inv.ravel()]<=2)
    return R
def gehfelder(D,f,ort):
    """Felder einer Route, die in einem Abschnitt ab Fels 3 liegen (felder_von bis felder_bis) und trotzdem Gehgelaende oder Wanderweg sind. Ausnahme: ein eingetragener Ort (Band, Lagerplatz) oder ein belegter Lagerplatz."""
    m=np.zeros(D.n,bool)
    for r in D.routen:
        k=np.array(r['felder'],dtype=np.int64)
        for a in r['abschnitte']:
            if a.get('fels',0)>=3 and a.get('felder_bis',-1)>=a.get('felder_von',0):m[k[a['felder_von']:a['felder_bis']+1]]=True
    return m&(f.art!=2)&~ort&(f.h_lager!=1)
def abseilstellen(D,f):
    """Nachtrag 2 vom 17.12.2026: Abseilen hat nichts mit der Kletterschwierigkeit zu tun. Ein Abschnitt mit abseilen braucht ein Feld ab 50 Grad, und Anfang und Ende liegen uebereinander
    (waagerecht nicht weiter auseinander als die Abseilstelle hoch ist, mindestens 20 m Spielraum). Gibt die Fehler als Texte zurueck."""
    T=[]
    for r in D.routen:
        k=np.array(r['felder'],dtype=np.int64)
        for a in r['abschnitte']:
            if not a.get('abseilen'):continue
            q=k[a['felder_von']:a['felder_bis']+1] if a.get('felder_bis',-1)>=a.get('felder_von',0) else k[:0]
            if not len(q):T.append('Route %s, %s von %s bis %s m: kein Feld'%(r['name'],a['name'],a.get('von'),a.get('bis')));continue
            if f.steil[q].max()<50:T.append('Route %s, %s von %s bis %s m: steilstes Feld nur %d Grad (Felder %s)'%(r['name'],a['name'],a.get('von'),a.get('bis'),f.steil[q].max(),' '.join(map(str,q[:8]))))
            u,o=a.get('unten'),a.get('oben')
            if not u or not o:T.append('Route %s, %s: Anfang oder Ende fehlt'%(r['name'],a['name']));continue
            w=float(np.hypot(o[0]-u[0],o[1]-u[1]));h=float(o[2]-u[2])
            if h<=0 or w>max(20.,h):T.append('Route %s, %s von %s bis %s m: Anfang und Ende liegen nicht übereinander (%d m hoch, %d m auseinander)'%(r['name'],a['name'],a.get('von'),a.get('bis'),h,w))
    return T
def gleiche_routen(D):
    """P336: Zwei Routen am selben Berg duerfen nie genau dieselben Felder haben. Leichtester Weg und ueblicher Abstieg, die einer Route folgen, haben keine eigenen Felder, nur den Verweis folgt."""
    seh={};T=[]
    for r in D.routen:
        if len(r['felder']):seh.setdefault((r['ziel'],frozenset(int(x) for x in r['felder'])),[]).append(r['name'])
    for (z,_),n in seh.items():
        if len(n)>1:T.append('%s: %s'%(z,' und '.join(n)))
    da={r['id'] for r in D.routen if len(r['felder'])}
    for r in D.routen:
        if r.get('folgt') and (len(r['felder']) or r['folgt'] not in da):T.append('%s: %s verweist auf %s, die Route gibt es nicht oder der Verweis hat eigene Felder'%(r['ziel'],r['name'],r['folgt']))
    return T
def wandname(D,k):      # wand im Feld zaehlt die Wandnetze, nicht die Ansichten (El Capitan hat ein Netz und zwei Ansichten)
    if not hasattr(D,'_wn'):D._wn={}
    kurz=D.kopf['wandnetze'][k]
    if not D._wn:
        for x in D.kopf['waende']:D._wn.setdefault(x['wand'],x['name'])
    return D._wn.get(kurz,kurz)
def mindestwert(D,f,k,m):
    """So schwer muss der leichteste freie Weg durch Wand k mindestens sein (Konzept, Damit die Berge nicht zu leicht werden).
    Erst die Konfig (leichteste_frei, genauer Name der Wand), dann die leichteste recherchierte Route in der Wand, sonst geschaetzt aus der mittleren Steilheit."""
    name=wandname(D,k)
    if not hasattr(D,'_lf'):
        kf=os.path.join(os.path.dirname(os.path.abspath(__file__)),'konfig','massiv_%02d.json'%D.kopf['nr']);D._lf=json.load(open(kf,encoding='utf8')).get('leichteste_frei',{}) if os.path.exists(kf) else {}
    for n,v in D._lf.items():
        if name==n:return int(v),'Konfig'
    W=np.maximum(f.fels,f.eis);oben=float(f.zmax[m].max());oben-=.12*(oben-float(f.zmin[m].min()))      # nur Routen, die oben ankommen, und keine Versuche: alles andere ist kein Weg durch die Wand (gefunden am 17.12.2026 mit den Routen im Tal)
    r=[int(W[q].max()) for q in (np.array(x['felder'],dtype=np.int64) for x in D.routen if x.get('art')!='ATTEMPT') if len(q) and (f.wand[q]==k+1).mean()>.5 and f.zmax[q[f.wand[q]==k+1]].max()>oben]
    if r:return min(r),'leichteste echte Route'
    st=np.average(f.steil[m],weights=np.maximum(f.flaeche[m],1));return (8 if st>=80 else 7 if st>=75 else 6 if st>=70 else 5),'geschätzt aus %d Grad'%st
def durchstiege(D,f,nur=None):
    """Sucht in jeder Wand ab 150 m den freien Weg von unten nach oben, dessen schwerste Stelle am leichtesten ist. Gibt die Waende zurueck, in denen er zu leicht ist."""
    import heapq
    W=np.maximum(f.fels,f.eis).astype(int);nb=[[] for _ in range(D.n)];T=[]
    for i,j in zip(D.N['a'].tolist(),D.N['b'].tolist()):
        if f.wand[i] and f.wand[i]==f.wand[j]:nb[i].append(j);nb[j].append(i)
    for k in range(len(D.kopf['wandnetze'])):
        if nur is not None and k!=nur:continue
        m=np.flatnonzero(f.wand==k+1)
        if not len(m):continue
        z0,z1=float(f.zmin[m].min()),float(f.zmax[m].max());H=z1-z0
        if H<150:continue
        soll,woher=mindestwert(D,f,k,m);dist={int(i):(W[i],int(W[i]>=soll)) for i in m if f.zmin[i]<z0+.15*H};q=[(d,i) for i,d in dist.items()];heapq.heapify(q);par={};ziel=None
        while q:
            d,i=heapq.heappop(q)
            if d!=dist[i]:continue
            if f.zmax[i]>z1-.12*H:ziel=i;break
            for j in nb[i]:
                e=(max(d[0],W[j]),d[1]+1)
                if j not in dist or e<dist[j]:dist[j]=e;par[j]=i;heapq.heappush(q,(e,j))
        if ziel is None or dist[ziel][0]>=soll:continue
        w=[ziel]
        while w[-1] in par:w.append(par[w[-1]])
        T.append(dict(wand=k,name=wandname(D,k),hoehe=H,ist=int(dist[ziel][0]),soll=soll,woher=woher,weg=w[::-1]))
    return T
def beschreibe(D,f,i):
    V=D.fj['verzeichnis'];return 'Feld %d (x %d, y %d) %.0f bis %.0f m, %d Grad, %s, Boden %s, Fels %d, Eis %d, Griffe %d, Haken %d, Lager %d'%(i,f.x[i],f.y[i],f.zmin[i],f.zmax[i],f.steil[i],V['baustein'][int(f.baustein[i])],V['boden'][int(f.boden[i])],f.fels[i],f.eis[i],f.griffe[i],f.haken[i],f.lager[i])
def pruefen(nr,aus=True):
    D=Daten(nr);f=Z(D.F,D.n);T=[];fe=0;alle=np.zeros(D.n,bool)
    for art,name,m,_ in regeln(D,f):
        i=np.flatnonzero(m)
        if art=='FEHLER':fe+=len(i);alle|=m
        if len(i):
            T.append('%s %6d  %s'%(art,len(i),name));z=i[np.linspace(0,len(i)-1,min(BEISPIELE,len(i))).astype(int)];T+=['             '+beschreibe(D,f,j) for j in z]
    zu=durchstiege(D,f);fe+=len(zu)      # ganze Waende, nicht einzelne Felder
    if zu:T.append('FEHLER %6d  Wand, durch die frei ein leichterer Weg führt als die leichteste echte Route'%len(zu));T+=['             %s, %d m hoch, leichtester Weg %d statt mindestens %d (%s), Felder %s'%(x['name'],x['hoehe'],x['ist'],x['soll'],x['woher'],' '.join(map(str,x['weg'][:12]))+(' ...' if len(x['weg'])>12 else '')) for x in sorted(zu,key=lambda x:(x['ist']-x['soll'],-x['hoehe']))]
    ab=abseilstellen(D,f);fe+=len(ab)
    if ab:T.append('FEHLER %6d  Abseilstelle ohne steiles Feld oder Anfang und Ende nicht übereinander'%len(ab));T+=['             '+x for x in ab]
    gl=gleiche_routen(D);fe+=len(gl)
    if gl:T.append('FEHLER %6d  Routen am selben Berg mit genau denselben Feldern (P336)'%len(gl));T+=['             '+x for x in gl]
    # Routen
    for r in D.routen:
        k=np.array(r['felder'],dtype=np.int64);z=f.z[k];ab=float(np.max(np.maximum.accumulate(z)-z)) if len(k) else 0
        if ab>150:T.append('HINWEIS        Route %s geht zwischendurch %d m bergab'%(r['name'],ab))
    T=['Widersprüche im Massiv %d, %d Felder geprüft, %d Regeln'%(nr,D.n,len(regeln(D,f))),'Felder mit mindestens einem Fehler: %d'%alle.sum()]+T+['WIDERSPRUCHSFREI: '+('ja' if fe==0 else 'nein')]
    open(D.O+'widerspruch.txt','w',encoding='utf8').write('\n'.join(T)+'\n')
    if aus:print('\n'.join(T))
    return fe==0
def selbsttest(nr):
    D=Daten(nr);V=D.fj['verzeichnis'];ok=0;R=regeln(D,Z(D.F,D.n));feld=D.n//2;sch=[]
    for q,(art,name,m,kap) in enumerate(R):
        if not kap:continue
        F={k:np.array(v) for k,v in D.F.items()}
        for k,v in kap.items():
            if k in F:F[k][feld]=V[k].index(v) if isinstance(v,str) else v
        if regeln(D,Z(F,D.n))[q][2][feld]:ok+=1
        else:sch.append(name)
    n=sum(1 for r in R if r[3])
    wa=D.F['wand'].copy();wa[np.isin(wa,np.unique(wa[D.F['routen']>0]))]=0      # Waende ohne echte Route, die groesste davon auf Schwierigkeit 1 setzen
    if (wa>0).any():
        k=int(np.bincount(wa)[1:].argmax());F={q:np.array(v) for q,v in D.F.items()};m=wa==k+1;F['fels'][m]=1;F['eis'][m]=0;n+=1
        if durchstiege(D,Z(F,D.n),k):ok+=1
        else:sch.append('Leichter Weg durch die Wand')
    q=next((i for i,x in enumerate(R) if x[1].startswith('Gehfeld in einem Abschnitt ab Fels 3')),None);kand=[int(x['felder'][a['felder_von']]) for x in D.routen for a in x['abschnitte'] if a.get('fels',0)>=3 and a.get('felder_bis',-1)>=a.get('felder_von',0)]
    ort={o['feld'] for o in D.orte if o['art']!='gipfel'};kand=[i for i in kand if D.F['art'][i]==2 and i not in ort and D.F['h_lager'][i]!=1]
    if q is not None and kand:      # ein Kletterfeld in einem schweren Abschnitt zu Gehgelaende machen
        F={k_:np.array(v) for k_,v in D.F.items()};F['art'][kand[0]]=1;F['fels'][kand[0]]=0;n+=1
        if regeln(D,Z(F,D.n))[q][2][kand[0]]:ok+=1
        else:sch.append('Gehfeld in einem schweren Abschnitt')
    kand=[np.array(x['felder'],dtype=np.int64)[a['felder_von']:a['felder_bis']+1] for x in D.routen for a in x['abschnitte'] if a.get('abseilen') and a.get('felder_bis',-1)>=a.get('felder_von',0)]
    if kand:      # eine Abseilstelle flach machen
        F={k_:np.array(v) for k_,v in D.F.items()};F['steil'][kand[0]]=30;n+=1
        if len(abseilstellen(D,Z(F,D.n)))>len(abseilstellen(D,Z(D.F,D.n))):ok+=1
        else:sch.append('Abseilstelle ohne steiles Feld')
    mit=[x for x in D.routen if len(x['felder'])]
    if mit:      # eine Route doppelt eintragen
        alt=D.routen;vor=len(gleiche_routen(D));D.routen=alt+[dict(mit[0],name='Kopie',id='KOPIE')];n+=1
        if len(gleiche_routen(D))>vor:ok+=1
        else:sch.append('Zwei gleiche Routen')
        D.routen=alt
    print('Selbsttest: %d von %d eingebauten Fehlern gefunden'%(ok,n));[print('  NICHT GEFUNDEN',s) for s in sch];return not sch
def stichprobe(nr):
    D=Daten(nr);f=Z(D.F,D.n);r=np.random.default_rng(D.n);sel=np.zeros(D.n,bool)
    for art,_,m,_ in regeln(D,f):
        if art=='HINWEIS':sel|=m
    kl=np.flatnonzero(f.art==2);i=np.flatnonzero(sel);a=r.choice(kl,min(20,len(kl)),False);b=r.choice(i,min(20,len(i)),False)
    print('Zufällig');[print('  '+beschreibe(D,f,j)) for j in a];print('Seltsam');[print('  '+beschreibe(D,f,j)) for j in b];return True
if __name__=='__main__':
    nr=int(sys.argv[1]);sys.exit(0 if (selbsttest(nr) if '--selbst' in sys.argv else stichprobe(nr) if '--stichprobe' in sys.argv else pruefen(nr)) else 1)

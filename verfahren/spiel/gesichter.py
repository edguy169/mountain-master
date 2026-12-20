"""P310: Wie sieht jemand aus? Aus einer Zahl entsteht ein Gesicht, das ein Leben lang dasselbe bleibt, nur älter wird.
Das Programm liefert nur Angaben. Gezeichnet wird in oberflaeche/gesichter/."""
import json,os,random
from namen import N as NAMEN
G=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','gesichter.json'),encoding='utf8'))
KOPF=['oval','round','square','rectangular','triangular','invertedtriangular','diamond']
# Regler mit zwei Richtungen: (Ordner, Name, minus, plus, wie stark)
REGLER=[('nose','nose-hump','decr','incr',1.0),('nose','nose-scale-vert','decr','incr',.9),('nose','nose-scale-horiz','decr','incr',.8),('nose','nose-scale-depth','decr','incr',.8),('nose','nose-point','down','up',.9),('nose','nose-volume','decr','incr',.7),('nose','nose-curve','concave','convex',.8),('nose','nose-width2','decr','incr',.7),('nose','nose-point-width','decr','incr',.8),
 ('chin','chin-width','decr','incr',.7),('chin','chin-prominent','decr','incr',.8),('chin','chin-height','decr','incr',.7),('chin','chin-bones','decr','incr',.7),('mouth','mouth-scale-horiz','decr','incr',.6),('mouth','mouth-lowerlip-volume','decr','incr',.7),('mouth','mouth-upperlip-volume','decr','incr',.5),('mouth','mouth-trans','down','up',.5),
 ('forehead','forehead-scale-vert','decr','incr',.5),('forehead','forehead-temple','decr','incr',.6),('eyebrows','eyebrows-trans','down','up',.6),('eyebrows','eyebrows-angle','down','up',.7),('head','head-fat','decr','incr',.45),('neck','neck-scale-horiz','decr','incr',.5)]
PAAR=[('cheek','cheek-bones','decr','incr',.8),('cheek','cheek-volume','decr','incr',.5),('ears','ear-scale','decr','incr',.8),('ears','ear-wing','decr','incr',.9),('eyes','eye-scale','decr','incr',.35),('eyes','eye-trans','in','out',.5),('eyes','eye-corner2','down','up',.6),('eyes','eye-eyefold','down','up',.6),('eyes','eye-bag','decr','incr',.5)]
SCHIEF=['brown-1','cheek-1','ear-1','ear-2','eye-1','eye-3','eye-5','jaw-1','jaw-2','mouth-1','mouth-2','nose-1','nose-2','nose-3','temple-1']
def jahrzehnt(jahr):return str(min(2010,max(1960,jahr//10*10)))
def form(zahl,frau=False):
    """Kopf ohne Alter, immer gleich"""
    r=random.Random(zahl*7919+1);g=lambda s:max(-1,min(1,r.gauss(0,.48)))*s;F={f'head/head-{r.choice(KOPF)}':r.uniform(.25,.7)}
    for o,n,a,b,s in REGLER:
        x=g(s*(.75 if frau else 1));F[f'{o}/{n}-{b if x>0 else a}']=abs(x)
    for o,n,a,b,s in PAAR:
        x=g(s*(.75 if frau else 1))
        for l in'lr':F[f'{o}/{l}-{n}-{b if x>0 else a}']=max(0,abs(x)+r.uniform(-.06,.06))
    for n in r.sample(SCHIEF,3):F[f'asym/asym-{n}-{r.choice("lr")}']=r.uniform(.25,.6)
    return F
def miene(zahl,eigenschaften,jz):
    r=random.Random(zahl*31+int(jz));M=G['miene'];z={m:sum(e in M[m] for e in eigenschaften) for m in('laechelt','grimmig','skeptisch')};b=max(z.values());best=[m for m in z if z[m]==b]
    m=best[0] if b and len(best)==1 else M['sonst']
    return r.choice([x for x in('laechelt','grimmig','skeptisch','ruhig') if x!=m]) if r.random()<M['passt_nicht'] else m
def miene_jetzt(vom_charakter,energie=100,verfassung=100,schwer_verletzt=False,tage_seit_grossem_erfolg=None):
    """So schaut jemand gerade. Gilt auch für den Spieler"""
    if energie<30 or schwer_verletzt or verfassung<40:return 'muede'
    if tage_seit_grossem_erfolg is not None and tage_seit_grossem_erfolg<=7:return 'laechelt'
    return vom_charakter
def aussehen(zahl,geboren,jahr,liste='DEUTSCH',frau=False,eigenschaften=()):
    """Alles, was der Zeichner braucht. jahr ist das Jahr, in dem das Bild entsteht"""
    jz=jahrzehnt(jahr);f=random.Random(zahl*104729+5);r=random.Random(zahl*13+int(jz)*101);alter=jahr-geboren;ty=NAMEN['typ'][liste];Y=G['typen'][ty];dunkles=ty!='europa'
    grau=f.uniform(*G['grau_ab_jahre']);hf=None if dunkles else f.choices(*zip(*NAMEN['haarfarbe'][liste].items()))[0];haar0=.012 if dunkles else G['haartoene'][hf];weiss=max(0,min(1,(alter-grau)/G['weiss_nach_jahren']))
    kahl=0
    if not frau and f.random()<G['kahl_anteil_maenner']:kahl=max(0,min(1,(alter-f.uniform(*G['kahl_ab_jahre']))/25))
    else:f.random()
    brille=f.random()<G['brille_anteil'];kopf=r.choices(*zip(*G['auf_dem_kopf'][jz].items()))[0]
    if brille and kopf=='stirn':kopf='nichts'
    lo,hi=G['haar_laenge'][jz];bart=not frau and alter>=18 and r.random()<G['bart_anteil'][jz]*(.5 if ty in('ostasien','zentralasien','anden') else 1);wahl=lambda q:r.choices(*zip(*q.items()))[0];art=wahl(G['bart_arten']) if bart else None
    if art=='schnauz':art='schnauz_'+f.choices(*zip(*G['schnauz_arten'].items()))[0]
    return dict(zahl=zahl,jahrzehnt=jz,alter=alter,frau=frau,typ=ty,herkunft=Y['kopf'],haut=Y['haut'],kraus=Y.get('haar')=='kraus',form=form(zahl,frau),rot=hf=='RED',haarton=round(haar0+(.36-haar0)*weiss,3),haar=round(r.uniform(lo,hi)*(1.5 if frau else 1),2),zurueck=frau and r.random()<.6,scheitel=f.choice([-1,1])*f.uniform(.15,.4),kahl=round(kahl,2),bart=art,brille=brille,kopf=kopf,miene=miene(zahl,eigenschaften,jz),
        dreh=r.choice([-1,1])*r.uniform(8,32),kipp=r.uniform(-4,4),kragen=r.choice(['roll','jacke','jacke']))
def bart_jetzt(bart,tage,frau=False,alter=30):
    """Bart nach so vielen Tagen seit dem Aufbruch von zu Hause (P314). Zu Hause ist tage 0"""
    if frau or alter<18:return bart
    neu=next((b for t,b in reversed(G['bart_unterwegs']['ab_tag']) if tage>=t),None);rang=lambda b:0 if b is None else 1 if b=='stoppeln' else 2 if b.startswith('schnauz') else 3 if b=='kurz' else 4
    return neu if rang(neu)>rang(bart) else bart
def haar_jetzt(haar,wirr,tage):
    """Haare nach so vielen Tagen seit dem Aufbruch von zu Hause (P314). Sie wachsen und werden wirrer"""
    H=G['haar_unterwegs'];m=tage/30
    return round(haar+min(H['hoechstens']['haar'],H['je_monat']['haar']*m),3),round(wirr+min(H['hoechstens']['wirr'],H['je_monat']['wirr']*m),3)
if __name__=='__main__':
    assert haar_jetzt(.4,.06,0)==(.4,.06) and haar_jetzt(.4,.06,60)==(.45,.12) and haar_jetzt(.04,.03,400)==(.19,.15)
    assert [bart_jetzt(None,t) for t in(0,3,4,13,14,39,40)]==[None,None,'stoppeln','stoppeln','kurz','kurz','vollbart']
    assert [bart_jetzt('schnauz_normal',5),bart_jetzt('schnauz_normal',14),bart_jetzt('vollbart',20),bart_jetzt(None,50,frau=True),bart_jetzt(None,50,alter=16)]==['schnauz_normal','kurz','vollbart',None,None]
    a=[aussehen(5,1940,j) for j in(1963,1970,1985,1999,2008,2015,2031)]
    assert all(x['form']==a[0]['form'] for x in a) and a[-1]['haarton']>a[0]['haarton']
    L=[aussehen(i,1935+i%10,1963) for i in range(3000)];s={json.dumps(x['form'],sort_keys=True) for x in L};assert len(s)==3000
    # wie ähnlich sind sich zwei Leute? mittlerer Abstand der beiden ähnlichsten unter 300
    V=[x['form'] for x in L[:300]];d=lambda p,q:sum(abs(p.get(k,0)-q.get(k,0)) for k in p.keys()|q.keys());m=sorted(d(V[i],V[j]) for i in range(300) for j in range(i));print('Abstand der ähnlichsten zwei',round(m[0],1),'Mitte',round(m[len(m)//2],1))
    from collections import Counter
    print('1963',Counter(x['bart'] for x in L),Counter(x['kopf'] for x in L));M=[aussehen(i,1940,2000) for i in range(2000)];print('2000, 60 Jahre alt, kahl ab halb',sum(x['kahl']>.5 for x in M)/2000,'weiß oder grau',sum(x['haarton']>.3 for x in M)/2000)
    e=Counter(miene(i,('SOCIABLE','STUBBORN','OPTIMISTIC'),'1960') for i in range(2000));print('gesellig, optimistisch, stur',e);assert e['laechelt']>1200
    b=Counter(x['bart'] for x in L);assert b['schnauz_fett']<.02*len(L)
    from itertools import chain
    K={v['kuerzel'] for v in json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','kuerzel.json'),encoding='utf8'))['eigenschaften'].values()};assert all(e in K for m in('laechelt','grimmig','skeptisch') for e in G['miene'][m])
    assert all(aussehen(1,1940,1963,k)['typ'] in G['typen'] for k in NAMEN['listen'])
    print('Haarfarben Schweden',Counter(aussehen(i,1940,1963,'SKANDINAVISCH_SE')['haarton'] for i in range(1000)).most_common(4))
    assert [miene_jetzt('grimmig'),miene_jetzt('laechelt',energie=20),miene_jetzt('ruhig',verfassung=39),miene_jetzt('grimmig',tage_seit_grossem_erfolg=3),miene_jetzt('grimmig',verfassung=10,tage_seit_grossem_erfolg=1)]==['grimmig','muede','muede','laechelt','muede']
    print('ok')

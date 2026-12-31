"""P310: Wie heißt jemand? Die Heimat bestimmt die Namensliste, und die Liste bestimmt auch das Aussehen. So passen Name, Gesicht und Gegend immer zusammen."""
import json,os,hashlib
from zufall import Zufall
N=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','namen.json'),encoding='utf8'))
SPERR=set(N['gesperrt'])
def anteile(land,heimat,jahr):
    """Wie oft welche Liste. jahr ist das Jahr, in dem jemand mit 18 anfängt"""
    H=N['heimat'][land];A={k:float(v) for k,v in H[heimat].items()};T=N['mit_der_zeit'].get(land)
    if T:
        J=sorted(map(int,T));a=max([j for j in J if j<=jahr] or J[:1]);b=min([j for j in J if j>=jahr] or J[-1:]);w=(jahr-a)/(b-a) if b>a else 0
        Z={k:T[str(a)].get(k,0)*(1-w)+T[str(b)].get(k,0)*w for k in {*T[str(a)],*T[str(b)]}};rest=1-sum(Z.values())/100;A={k:v*rest for k,v in A.items()}
        for k,v in Z.items():A[k]=A.get(k,0)+v
    return A
def kultur(zahl,land,heimat,geboren):
    A=anteile(land,heimat,max(1963,geboren+18));k=sorted(A);return Zufall(zahl*6151+3).choices(k,[A[x] for x in k])[0]
def echt(name):return hashlib.sha256(name.lower().encode()).hexdigest()[:12] in SPERR
def passt(v,geboren):
    z=N['vornamen_zeit'].get(v);return not z or z.get('von',0)<=geboren<=z.get('bis',9999)
def name(zahl,liste,frau=False,geboren=1940,land=None,vergeben=(),nachname=None):
    """nachname: geerbt von den Eltern. vergeben: alle Namen, die Lebende schon tragen"""
    r=Zufall(zahl*9277+11);L=N['listen'][liste]
    V=N['listen']['ENGLISCH'] if land in N['vorname_englisch'] and liste not in('ENGLISCH','FRANZOESISCH') and r.random()<.8 else L
    vor=[v for v in V['w' if frau else 'm'] if passt(v,geboren)]
    for versuch in range(400):
        v=r.choice(vor);n=nachname if nachname is not None else r.choice(L['n'])
        if isinstance(n,list):n=n[1 if frau else 0]
        if liste=='SHERPA' and nachname is None and r.random()<.2:n=''
        if not n and ' ' not in v:
            w=r.choice([x for x in L['w' if frau else 'm'] if ' ' not in x and x!=v]);v=f'{v} {w}'
        if versuch>250 and V is L and ' ' not in v:v=f'{v} {r.choice([x for x in vor if x!=v and " " not in x])}'
        g=f'{v} {n}'.strip()
        if v!=n and g not in vergeben and not echt(g):return g
    raise ValueError(('keine freien Namen',liste,land))
if __name__=='__main__':
    from collections import Counter
    D=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','herkunft.json'),encoding='utf8'));O=D['wohnort']['liste']
    # ein ganzes Spiel, 620 zum Start und bis 2020 jedes Jahr 42 neue
    for spiel in range(3):
        r=Zufall(spiel);V=set();G=[];z=spiel*100000
        def neu(jahr,alter):
            global z;z+=1;j=str(min([1963,1970,1980,1990,2000,2010,2020],key=lambda q:abs(q-jahr)));P=D['anteile_prozent'];l=r.choices(list(P),[P[k][j] for k in P])[0];o=[x for x in O if x['herkunft']==l];S=[h for h in N['heimat'][l] if not h.startswith('SUB_')];o=r.choice(S) if not o or r.random()<(.1 if l in('NEPALESE','PAKISTANI') else .6) else r.choices(o,[9 if x['wie_oft']=='häufig' else 1 for x in o])[0]['gegend'];f=r.random()<.1;k=kultur(z,l,o,jahr-alter);n=name(z,k,f,jahr-alter,l,V);V.add(n);G.append((l,o,k,n,jahr))
        for _ in range(620):neu(1963,r.randint(18,45))
        for j in range(1964,2021):
            for _ in range(42):neu(j,18)
        assert len({g[3] for g in G})==len(G)
    def zeig(l,teil,jahr,n=8,alter=25):
        o=teil if teil in N['heimat'][l] else next(x['gegend'] for x in O if x['herkunft']==l and teil in x['gegend']);A=anteile(l,o,max(1963,jahr-alter+18));print(l,teil,jahr,{k:round(v) for k,v in sorted(A.items(),key=lambda q:-q[1])});print('   ',', '.join(name(i+7000,kultur(i+7000,l,o,jahr-alter),i%6==5,jahr-alter,l) for i in range(n)))
    for q in(('ITALIAN','Bozen',1963),('ITALIAN','Mailand',1963),('SOUTH_KOREAN','Seoul',1975),('SPANISH','Bilbao',1975),('INDIAN','Darjeeling',1963),('ITALIAN','OETZTAL',1963),('ITALIAN','OETZTAL',2010),('ITALIAN','ALPS__DOLOMITES',1963),('ITALIAN','MONT_BLANC',1963),('SWISS','BERNESE',1963),('SWISS','MONT_BLANC',1963),('AUSTRIAN','',1963),('GERMAN','WETTER',1963),('GERMAN','SAXON',1963),('SPANISH','PYRENEES',1975),('SOUTH_AFRICAN','CAPE',1963),('SOUTH_AFRICAN','CAPE',2015),('KENYAN','MOUNT_KENYA',1963),('NEPALESE','KHUMBU',1963),('INDIAN','KANGCHENJUNGA_HIMAL',1963),('CHINESE','MAHALANGUR',1975),('PERUVIAN','',1980),('KYRGYZ','',1975),('POLISH','',1980),('AMERICAN','YOSEMITE_VALLEY',2015)):zeig(*q)
    e=Counter(k for i in range(4000) for k in [kultur(i,'ITALIAN','SUB_EUROPE__ALPS__OETZTAL_ALPS',1940)]);assert .82<e['SUEDTIROL']/4000<.88
    assert echt('Reinhold Messner') and not any(echt(g[3]) for g in G) and set(N['typ'])==set(N['listen'])
    import re
    assert len(N['heimat'])==35 and all(any(not h.startswith('SUB_') for h in v) for v in N['heimat'].values())
    print('ok')

"""Das Wetter eines Tages (P302). Je Großwetterlage wechseln sich gute und schlechte Phasen ab, daraus wird je Zone und Höhe das Wetter von je acht Stunden."""
import json,os,math
from zufall import Zufall
from datetime import date,timedelta
W=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../daten/wetter.json'),encoding='utf8'));Z=W['zonen'];LAGEN={}
for k,z in Z.items():LAGEN.setdefault(z['grosswetterlage'],[]).append(k)
def hoehenfaktor(h):
    T=W['niederschlag']['hoehenfaktor']
    if h<=T[0][0]:return T[0][1]
    for (a,x),(b,y) in zip(T,T[1:]):
        if h<=b:return x+(y-x)*(h-a)/(b-a)
    return T[-1][1]
def mittel(lage,was,m):return sum(Z[k][was][m] for k in LAGEN[lage])/len(LAGEN[lage])
def phasen(lage,saat,start,tage):
    """Liste (Beginn in Tagen, Ende, Art, Stärke 0 bis 1, Temperatur). Dieselbe Saat gibt immer dasselbe Wetter."""
    r=Zufall(f'{saat}|{lage}');t=-r.random()*5;R=[];gut=True;P=W['phasen']['anteil_schlecht'];T=W['temperatur']
    while t<tage:
        m=(start+timedelta(days=max(0,t))).month-1;g=mittel(lage,'fenster_tage',m);p=P['grund']+P['niederschlag']*mittel(lage,'niederschlag',m)+P['sturm']*mittel(lage,'sturm',m)
        l=(g if gut else g*p/(1-p))*r.uniform(.3,1.7);art='gut' if gut else 'sturm' if r.random()<W['phasen']['sturmphase_anteil_mal']*mittel(lage,'sturm',m) else 'schlecht'
        R.append((t,t+l,art,r.random(),(T['gute_phase'] if gut else T['schlechte_phase'])+r.uniform(-1,1)*T['zufall_je_phase']));t+=l;gut=not gut
    return R
def t5500(breite,tag):
    L=W['temperatur']['auf_5500_m'];a,b=next((x,y) for x,y in zip(L,L[1:]) if x[0]<=breite<=y[0]);f=(breite-a[0])/(b[0]-a[0]);m,am=(a[i]+(b[i]-a[i])*f for i in(1,2))
    return m+am*math.cos(2*math.pi*(tag.timetuple().tm_yday-(206 if breite>=0 else 25))/365)
def grundtemperatur(z,hoehe,tag):
    """Mittel an diesem Tag. Zonen mit gemessenen Bodenwerten (P302, FIX-W) rechnen damit, 1.000 m darüber gilt wieder die übliche Rechnung."""
    J=W['temperatur']['je_1000_m'];b=z.get('boden')
    if not b or hoehe>=b['hoehen'][-1]+W['temperatur']['boden_uebergang_m']:return t5500(z['breite'],tag)+J*(hoehe/1000-5.5)
    H=b['hoehen'];x=(tag.timetuple().tm_yday-15.5)*12/365;i=math.floor(x);f=x-i;g=lambda j:b['grad'][j][i%12]+(b['grad'][j][(i+1)%12]-b['grad'][j][i%12])*f
    if hoehe<=H[0]:return g(0)+J*((hoehe-H[0])/1000)
    if hoehe>=H[-1]:o=H[-1]+W['temperatur']['boden_uebergang_m'];u=g(len(H)-1);return u+(t5500(z['breite'],tag)+J*(o/1000-5.5)-u)*((hoehe-H[-1])/(o-H[-1]))
    j=next(j for j in range(len(H)) if H[j+1]>hoehe);u=g(j);return u+(g(j+1)-u)*((hoehe-H[j])/(H[j+1]-H[j]))
def luftwechsel(z,m):
    """Wie weit ein Umschwung andere Luft bringt, 1 bis 0. Im Monsun und in den Tropen kommt der Niederschlag aus derselben warmen Luft, es wird dabei nicht kälter (WETTER Punkt 2)."""
    L=W['temperatur']['luftwechsel']
    if 'boden' in z:return 1      # dort steckt der Umschwung schon in den gemessenen Monatswerten
    if abs(z['breite'])<W['niederschlag']['schauer']['tropen_bis_grad']:return L['tropen']
    return 1-(1-L['monsun'])*min(1,(z['monsun']['chance'][m] if 'monsun' in z else 0)/L['voller_monsun_ab_chance'])
def gefuehlt(t,v):return t if v<5 or t>10 else 13.12+.6215*t-11.37*v**.16+.3965*t*v**.16
def stufe(v):return [n for n,g in W['windstufen_kmh'].items() if v>=g][-1]
def schauer(z,m,art,blitz,leicht,regen,r):
    """Von wann bis wann es in diesen acht Stunden regnet (B5). Ein Teil des Regens im Sommer dauert nur zwei bis drei Stunden, ebenso Gewitterregen und die leichten Niederschläge im Monsun. Die Menge ist dieselbe."""
    S=W['niederschlag']['schauer'];b=z['breite'];sommer=abs(b)<S['tropen_bis_grad'] or (m if b>=0 else (m+6)%12)+1 in S['sommer_monate'];p=1 if leicht or blitz else S['anteil'] if sommer and art!='sturm' else 0
    if p==0:return 0,8
    x=r.random()
    if x>=p:return 0,8
    lo,hi=S['stunden'];y=x/p*(hi-lo+1);d=lo+int(y);v=int((y-int(y))*(9-d));return v,v+d
def schritt(zone,hoehe,tag,s,ph,r,schneefall):
    """Wetter von acht Stunden. schneefall: Zufall nur dafür, ob es wirklich schneit (LAWINEN L2). s: 0 Nacht bis 8 Uhr, 1 Tag bis 16 Uhr, 2 Abend bis Mitternacht. ph: Phase. r: Zufall nur für diese Zone und diesen Schritt."""
    z=Z[zone];m=tag.month-1;_,_,art,st,dt=ph;T=W['temperatur'];N=W['niederschlag'];V=W['wind_kmh'];km=hoehe/1000
    g=T['tag_nacht'];am=g['bis_2000_m']+(g['ab_4000_m']-g['bis_2000_m'])*min(1,max(0,(hoehe-2000)/2000));am*=1 if art=='gut' else g['bei_schlechtem_wetter_mal'];am*=z['boden']['tag_nacht_mal'] if 'boden' in z else 1
    t=grundtemperatur(z,hoehe,tag)+dt*luftwechsel(z,m)+(-am,am,0)[s]
    lo,hi=V[art];v=(8+8*km)*(.15+1.5*z['wind'][m]**1.5)*(lo+(hi-lo)*st)*(1+r.uniform(-1,1)*V['zufall_je_schritt'])
    nass=art!='gut' and r.random()<(N['in_der_sturmphase'] if art=='sturm' else N['chance_je_schritt']['grund']+N['chance_je_schritt']['niederschlag']*z['niederschlag'][m])
    mo=z.get('monsun');leicht=art=='gut' and s>0 and mo is not None and mo['chance'][m]>0 and r.random()<mo['chance'][m]        # im Monsun schneit es auch in guten Phasen fast jeden Nachmittag kurz (W2)
    warm=t+6.5*(km-W['gewitter']['null_grad_grenze_mindestens_m']/1000)>0;blitz=s>0 and warm and r.random()<W['gewitter']['gut' if art=='gut' else 'schlecht']*z['niederschlag'][m];nass=nass or blitz
    hm=hoehenfaktor(hoehe)/hoehenfaktor(z['hoehe_bezug']) if z.get('hoehe_bezug') else 1
    a=r.uniform(*N['cm_schnee']['sturm' if art=='sturm' or blitz else 'normal'])*(.3+.8*z['niederschlag'][m])*(mo['menge_mal'][m] if mo else 1)*(lambda f:f[m] if isinstance(f,list) else f)(z.get('schnee_mal',1))*hm if nass else N['monsun_leicht']*hm*(lambda f:f[m] if isinstance(f,list) else f)(z.get('schnee_mal',1)) if leicht else 0
    if (nass or leicht) and z.get('hoehe_bezug'):a=max(1,a)
    bewoelkt=False
    if nass and not blitz and t<N['schnee_unter_grad']:                    # wenige große Schneefälle statt jeden zweiten Tag ein bisschen (LAWINEN L2)
        F=N['schneefall'];i=sum(st>=x for x in F['staerke_bis']);c=F[art]['chance_mal'][i];a=a*F[art]['menge_mal'][i]*z.get('schneefall_mal',1)/c;bewoelkt=schneefall.random()>=c
        if z.get('hoehe_bezug'):a=max(1,a)
    nass=nass or leicht
    nebel=art!='gut' and not nass and r.random()<W['nebel_chance_bei_schlechtem_wetter_ohne_niederschlag']
    nass=nass and not bewoelkt
    regen=round(a) if nass and t>=N['schnee_unter_grad'] else 0;von,bis=schauer(z,m,art,blitz,leicht,regen,r) if leicht or regen else (0,8)
    return dict(grad=round(t,1),wind=round(v),stufe=stufe(v),gefuehlt=round(gefuehlt(t,v),1),regen_mm=regen,schnee_cm=round(a) if nass and t<N['schnee_unter_grad'] else 0,gewitter=blitz,nebel=nebel,phase=art,von=von,bis=bis,bewoelkt=bewoelkt)
def schneefall(saat,zone,d,s):return Zufall(f'schneefall|{saat}|{zone}|{d}|{s}')
def verlauf(zone,hoehe,start,tage,saat=1):
    P=phasen(Z[zone]['grosswetterlage'],saat,start,tage);i=0;R=[]
    for d in range(tage):
        for s in range(3):
            while P[i][1]<=d+s/3:i+=1
            R.append((start+timedelta(days=d),s,schritt(zone,hoehe,start+timedelta(days=d),s,P[i],Zufall(f'{saat}|{zone}|{d}|{s}'),schneefall(saat,zone,d,s))))
    return R
def sonne(breite,tag,stunde):
    """Wie hoch die Sonne steht, in Grad (P303). Die Uhr geht nach der Sonne, um 12 steht sie am höchsten."""
    n=tag.timetuple().tm_yday;d=math.radians(-23.44*math.cos(2*math.pi*(n+10)/365));b=math.radians(breite)
    return math.degrees(math.asin(math.sin(b)*math.sin(d)+math.cos(b)*math.cos(d)*math.cos(math.radians(15*(stunde-12)))))
def dunkel(breite,tag,stunde):return sonne(breite,tag,stunde)<-W['licht']['dunkel_wenn_sonne_unter_horizont_grad']
def hell(breite,tag):
    """Von wann bis wann man ohne Lampe etwas sieht. (0,24) heißt immer, None heißt nie."""
    h=[m/60 for m in range(1440) if not dunkel(breite,tag,m/60)]
    return (h[0],h[-1]+1/60) if h else None
def guter_tag(drei):return all(x['schnee_cm']+x['regen_mm']==0 and not x['nebel'] and x['wind']<60 for x in drei)
if __name__=='__main__':
    import sys
    F=[('Everest, Gipfel','KHUMBU_MAHALANGUR_HIMAL',8849),('K2, Gipfel','BALTORO_MUZTAGH',8611),('Eiger, Gipfel','BERNESE_ALPS',3967),('Cerro Torre, Gipfel','CHALTEN_MASSIF',3128),('Denali, Gipfel','ALASKA_RANGE',6190),('El Capitan, oben','YOSEMITE_VALLEY',2300)];J=12
    print('%-20s %-5s %6s %8s %7s %8s %8s %9s %8s'%('Wo','Monat','Grad','gefühlt','km/h','gut','Fenster','Schnee','Gewitter'))
    E={}
    for n,z,h in F:
        V=verlauf(z,h,date(1963,1,1),365*J)
        for mo in(1,5,7,10):
            T=[[V[3*d+s][2] for s in range(3)] for d in range(365*J) if V[3*d][0].month==mo];X=[x for t in T for x in t];g=[guter_tag(t) for t in T];L=[];k=0
            for a in g+[False]:
                if a:k+=1
                elif k:L.append(k);k=0
            w=lambda a:sum(x[a] for x in X)/len(X);E[n,mo]=(w('grad'),sum(g)/len(g));print('%-20s %-5d %6.0f %8.0f %7.0f %7.0f%% %8.1f %6.0f cm %7.0f%%'%(n,mo,w('grad'),w('gefuehlt'),w('wind'),100*sum(g)/len(g),sum(L)/max(1,len(L)),sum(x['schnee_cm'] for x in X)/J,100*sum(any(x['gewitter'] for x in t) for t in T)/len(T)))
    assert -30<E['Everest, Gipfel',5][0]<-22 and E['Everest, Gipfel',5][1]>1.25*E['Everest, Gipfel',7][1] and E['K2, Gipfel',7][1]>E['K2, Gipfel',1][1] and E['Cerro Torre, Gipfel',1][1]<.45 and E['Everest, Gipfel',1][1]<.2
    assert verlauf('BERNESE_ALPS',3967,date(1963,1,1),9)==verlauf('BERNESE_ALPS',3967,date(1963,1,1),9)
    tags=lambda z,h,m:(lambda X:sum(X)/len(X))([v[2]['grad'] for v in verlauf(z,h,date(1963,1,1),3650) if v[0].month in m and v[1]==1])
    assert -34<tags('SOUTH_POLE',2835,(11,12))<-28 and -29<tags('NORTH_POLE',0,(3,4))<-20 and -14<tags('GREENLAND_ICE_SHEET',2607,(5,6,7))<-2 and -32<tags('ELLSWORTH_MOUNTAINS',4892,(12,1))<-24
    uhr=lambda x:'%d:%02d'%divmod(round(60*x),60)
    for n,b in(('Everest',28),('K2',36),('Eiger',46.6),('Denali',63),('Cerro Torre',-49.3)):
        print('%-12s'%n,*('%s %s bis %s'%(k,*map(uhr,hell(b,date(1963,m,21)))) for k,m in(('Januar',1),('Mai',5),('Juli',7),('Dezember',12))),sep='  ')
    assert hell(63,date(1963,6,21))==(0,24) and abs(sonne(0,date(1963,3,21),12)-90)<1.5 and 8.5<hell(46.6,date(1963,12,21))[1]-hell(46.6,date(1963,12,21))[0]<10
    print('ok')

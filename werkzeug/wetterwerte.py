"""Monatswerte der Wetterzonen aus Messdaten (P302). Schreibt niederschlag, sturm, wind und fenster_tage in daten/wetter.json.
ERSTE STUFE (24.12.2026, erledigt). Das Ergebnis ist der Stand vor FIX-W. Danach kommt werkzeug/wettermessung.py, sie berichtigt Sturm, Wind und
Temperatur an Stationen und taeglichem Wind. Diese Stufe nicht noch einmal schreiben lassen, sie rechnet auf den vorhandenen Werten weiter.
Aufruf: python3 werkzeug/wetterwerte.py [--schreiben]
Quellen, frei, NOAA PSL: Niederschlag GPCP 1991 bis 2020, Wind NCEP 1991 bis 2020 je Hoehe, Luftdruck NCEP je Tag (2012, 2014, 2016, 2018, 2020).
- Niederschlag: Verlauf ueber das Jahr aus GPCP. Menge im Jahr wie im alten Stand, mindestens GPCP mal Hoehe (1 bis 1.500 m, 1,5 auf 4.000 m, 0,7 ab 7.000 m), hoechstens 2,5-mal GPCP.
  Ausserhalb der Tropen im Winter bis 25 % mehr, im Sommer weniger, weil es dann staerker am Berg staut (Annahme). Der Wert je Monat ist so gesucht, dass die Rechnung in wetter.py diese Menge ergibt.
- Sturm: wie stark sich der Luftdruck in 24 Stunden aendert. In den Tropen (unter 20 Grad) haengt er am Regen, bis 40 Grad gemischt. Jahresmittel wie im alten Stand.
- Wind: gemessener Wind auf Gipfelhoehe (85 %) samt Tiefdruckwetter.
- Fenster: Jahresmittel wie im alten Stand, kuerzer in schlechten Monaten, im selben Verhaeltnis wie dort."""
import json,math,os,re,subprocess,sys
import numpy as np,netCDF4
R=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..')+'/'
O_=os.environ.get('MM_DATEN',os.path.expanduser('~/mm_daten'))+'/klima';os.makedirs(O_,exist_ok=True)
def hol(p):
    f=O_+'/'+p.split('/')[-1]
    if not os.path.exists(f):subprocess.run(['curl','-sSfL','--retry','3','-o',f,'https://downloads.psl.noaa.gov/Datasets/'+p],check=True)
    return f
W=json.load(open(R+'daten/wetter.json'));Z=W['zonen']
M=json.load(open(R+'daten/massivliste.json'));O={z['id']:z for m in M for z in m['ziele']}
P={}
for b,z in W['berge'].items():
    o=O.get(b)
    if o and o.get('lat') not in (None,''):P.setdefault(z,[]).append((float(o['lat']),float(o['lon']),float(o.get('hoehe') or 0)))
# auch ueber Namensteil im id, falls berge fehlt
for i,o in O.items():
    for k in Z:
        if k in i and o.get('lat') not in (None,'') and i not in W['berge']:P.setdefault(k,[]).append((float(o['lat']),float(o['lon']),float(o.get('hoehe') or 0)))
LAGE={k:(float(np.median([q[0] for q in v])),float(np.median([q[1] for q in v])),float(np.percentile([q[2] for q in v],60))) for k,v in P.items()}
TAGE=np.array([31,28.25,31,30,31,30,31,31,30,31,30,31])
def gpcp():
    d=netCDF4.Dataset(hol('gpcp/precip.mon.ltm.1991-2020.nc'));return np.array(d['precip'][:12]),np.array(d['lat'][:]),np.array(d['lon'][:])
G,gla,glo=gpcp()
def bil(F,la0,lo0,la,lo):
    i=np.interp(la,la0 if la0[0]<la0[-1] else la0[::-1],np.arange(len(la0)));i=i if la0[0]<la0[-1] else len(la0)-1-i
    d=lo0[1]-lo0[0];j=((lo-lo0[0])%360)/d;i0=int(min(max(math.floor(i),0),len(la0)-2));j0=int(math.floor(j))%len(lo0);j1=(j0+1)%len(lo0);a=i-i0;b=j-math.floor(j)
    return (1-a)*(1-b)*F[...,i0,j0]+(1-a)*b*F[...,i0,j1]+a*(1-b)*F[...,i0+1,j0]+a*b*F[...,i0+1,j1]
def regen(la,lo):return bil(G,gla,glo,la,lo)*TAGE
# Sturm: mittlerer Betrag der Druckaenderung in 24 Stunden, auf Breite umgerechnet (sin 60/sin breite, wie ueblich), Monatswert
def sturmfeld():
    s=[[] for _ in range(12)]
    for y in(2012,2014,2016,2018,2020):
        d=netCDF4.Dataset(hol(f'ncep.reanalysis.dailyavgs/surface/slp.{y}.nc'));x=np.array(d['slp'][:],float);x=x/100 if x.mean()>5000 else x
        t=netCDF4.num2date(d['time'][:],d['time'].units);dx=np.abs(x[2:]-x[:-2])/2
        for m in range(12):s[m].append(dx[[k for k in range(len(dx)) if t[k+1].month==m+1]].mean(0))
    F=np.array([np.mean(a,0) for a in s]);la=np.array(d['lat'][:]);lo=np.array(d['lon'][:]);return F,la,lo
def modell_mm(N,S,warm=0):
    """erwarteter Niederschlag je Tag (cm Schnee oder mm), Rechnung wie wetter.py ohne Gewitter"""
    N=np.asarray(N,float);S=np.asarray(S,float);p=np.clip(.05+.35*N+.3*S,0,.93);st=.4*S
    return 3*p*(st*.8*6.5+(1-st)*np.clip(.3+.5*N,0,1)*2.5)*(.3+.8*N)
F,la,lo=sturmfeld()
U,V=[netCDF4.Dataset(hol(f'ncep.reanalysis.derived/pressure/{k}wnd.mon.ltm.1991-2020.nc')) for k in'uv'];LV=np.array(U['level'][:],float);u=np.array(U['uwnd'][:12]);v=np.array(V['vwnd'][:12]);wla,wlo=np.array(U['lat'][:]),np.array(U['lon'][:])
def windms(a,b,h):
    p=1013.25*(1-2.25577e-5*h)**5.25588;L=np.log(LV[::-1]);o=[]
    for x in(u,v):
        y=np.array([bil(x[:,i],wla,wlo,a,b) for i in range(len(LV))])[::-1];o.append([np.interp(math.log(p),L,y[:,m]) for m in range(12)])
    return np.hypot(*np.array(o))
HAND={'ALASKA_YUKON':(61,-141,4000),'AMAZON_BASIN':(-3,-62,100),'ANTARCTIC_INTERIOR_TRANSIT':(-85,-60,2500),'EUROPEAN_GLACIERS':(61.7,7.0,1700),'GOBI':(43,105,1200),'GRAND_CANYON':(36.1,-112.1,1500),'GREENLAND_ICE_SHEET':(70,-40,2500),'KARAKORAM':(36,76,6500),'NORTH_POLE':(89,0,0),'SAHARA_TRANSIT':(23,5,500),'SOUTH_GEORGIA_ANTARCTIC_TRANSIT':(-54.4,-36.7,1000),'SOUTH_POLE':(-89,0,2835),'TAKLAMAKAN':(39,83,1200),'TENERE':(18,11,500),'THAR_DESERT':(27,71,200),'YOSEMITE_VALLEY':(37.74,-119.57,2500)}
LAGE.update({k:x for k,x in HAND.items() if k not in LAGE})
bad=lambda N,S:np.clip(.05+.35*N+.3*S,0,.93)
# wie stark haengt das Fenster im alten Stand am Anteil schlechter Tage (je Zone um den Mittelwert)
X=[];Y=[]
for z in Z.values():
    p=bad(np.array(z['niederschlag']),np.array(z['sturm']));g=np.log(z['fenster_tage']);X+=list(p-p.mean());Y+=list(g-g.mean())
b=float(np.dot(X,Y)/np.dot(X,X));print('Fenster: Steigung',round(b,2),'Korrelation',round(np.corrcoef(X,Y)[0,1],2))
def hoehenmal(h):return float(np.interp(h,[1500,4000,7000],[1,1.5,.7]))
def loese(f,ziel,lo_,hi):
    for _ in range(50):
        m=(lo_+hi)/2
        if f(m)<ziel:lo_=m
        else:hi=m
    return m
E={}
for k,z in Z.items():
    if k not in LAGE:print('bleibt wie es war:',k);continue
    a,bb,h=LAGE[k];So=np.array(z['sturm']);alt=modell_mm(z['niederschlag'],So)*TAGE;r=np.maximum(regen(a,bb),.5);s=bil(F,la,lo,a,bb)
    jahr=max(min(alt.sum(),2.5*r.sum()),hoehenmal(h)*r.sum());ww=min(1,max(0,(abs(a)-20)/20));q_=r*(1+.25*ww*(1 if a>0 else -1)*np.cos(2*math.pi*(np.arange(12)-.5)/12));mm=q_/q_.sum()*jahr   # im Winter staut es staerker am Berg als im Sommer (Annahme)
    w=min(1,max(0,(abs(a)-20)/20));form=w*s/s.mean()+(1-w)*(.5+.5*r/r.mean());S=np.clip(So.mean()*form/form.mean(),.1,.95)
    N=np.array([loese(lambda n:float(modell_mm(n,S[m])*TAGE[m]),mm[m],0,1.5) for m in range(12)])
    p=bad(N,S);g=np.exp(np.log(z['fenster_tage']).mean()+b*(p-p.mean()));g=np.clip(g,1.2,12)
    ms=windms(a,bb,h);ziel=.85*3.6*np.sqrt(ms**2+(2.5*np.minimum(s,5))**2)
    mal=(1-p)*.6+p*(.4*S*1.7+(1-.4*S)*.9);grund=(8+8*h/1000)*mal
    wi=np.array([loese(lambda x:(.15+1.5*x**1.5)*grund[m],ziel[m],.05,1.6) for m in range(12)])
    E[k]=dict(fenster_tage=[round(float(x),1) for x in g],niederschlag=[round(float(x),3) for x in N],sturm=[round(float(x),3) for x in S],wind=[round(float(x),3) for x in wi],_=dict(mm=[round(float(x)) for x in mm],alt=[round(float(x)) for x in alt],kmh=[round(float(x)) for x in ziel]))
if '--schreiben' in sys.argv:
    for k,e in E.items():
        for f in('fenster_tage','niederschlag','sturm','wind'):Z[k][f]=e[f]
    W['quelle']='P302, Startwerte. Monatswerte der Zonen aus Messdaten von NOAA (GPCP und NCEP), gerechnet mit werkzeug/wetterwerte.py. Rechnung in verfahren/spiel/wetter.py'
    t=json.dumps(W,ensure_ascii=False,indent=1);t=re.sub(r'\[[^\[\]{}]*\]',lambda m:'['+', '.join(x.strip() for x in m[0][1:-1].split(','))+']' if '"' not in m[0] else m[0],t)      # Zahlenreihen in eine Zeile
    open(R+'daten/wetter.json','w',encoding='utf8').write(t);print('geschrieben')
for k in('BERNESE_ALPS','KHUMBU_MAHALANGUR_HIMAL','BALTORO_MUZTAGH','YOSEMITE_VALLEY','ALASKA_RANGE','CHALTEN_MASSIF'):print(k,'mm',E[k]['_']['mm'],'frueher',E[k]['_']['alt'],'km/h',E[k]['_']['kmh'])

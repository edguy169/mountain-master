"""Zweite Stufe der Wetterwerte (FIX-W, P302): Sturm, Wind und Temperatur der Wetterzonen an Messdaten.
Aufruf: python3 werkzeug/wettermessung.py [--schreiben]        Ohne --schreiben nur die Vergleichstabelle.
Start ist immer der Stand vor FIX-W (git 33fd1476), ein zweiter Lauf gibt also dasselbe. Beim ersten Mal laedt es rund 1 GB, eine Datei nach der anderen, behalten werden nur die Auszuege.
Quellen, frei, NOAA:
- PSL, NCEP/NCAR Reanalyse 1: taeglicher Wind 2012, 2016, 2020 je Hoehe, Temperatur 1991 bis 2020 je Hoehe und in 2 m, Niederschlag GPCP 1991 bis 2020
- NCEI, Global Summary of the Day: Tageswerte der Stationen 2008, 2012, 2016, 2019
Rechnung:
- Wind: Mittel mal 0,92 (bis 4.000 m) bis 0,85 (ab 7.000 m). Sturmtag, wenn das Tagesmittel mal 1,2 (bis 4.000 m) bis 1,0 (ab 7.000 m) 60 km/h erreicht. Geeicht an 14 Bergstationen
  (Saentis, Corvatsch, Jungfraujoch, Sonnblick, Lomnicky stit, Kasprowy, Kredarica, Omu, Musala, Cairngorm und andere). In MESS und unter 1.200 m zaehlen die Stationen selbst.
- Gesucht werden je Grosswetterlage und Monat Sturmwert und Windwert, bei denen das Spiel Wind und Sturmtage trifft. Der Niederschlagswert wird nachgestellt, die Menge bleibt.
- Fenster bleiben wie sie waren (Konzept, Tabelle bei den Wetterzonen), schlechte Phasen werden durch den Sturmwert laenger.
- Unter 22 Grad Breite bleibt alles, Sturm heisst dort Gewitter. Bis 35 Grad (Himalaya, Anden) bleibt der Sturmwert, nur der Wind wird berichtigt, weil es dort bei klarem Himmel stuermt.
- Boden: Wo die uebliche Rechnung um mehr als 5 Grad danebenliegt und ueberall ab 58 Grad Breite stehen gemessene Monatswerte je Hoehe in der Zone."""
import csv,io,json,math,os,re,subprocess,sys,urllib.request,urllib.error
from concurrent.futures import ThreadPoolExecutor
import numpy as np
R=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..')+'/';K=os.environ.get('MM_DATEN',os.path.expanduser('~/mm_daten'))+'/klima/';os.makedirs(K,exist_ok=True)
START='33fd1476';PSL='https://downloads.psl.noaa.gov/Datasets/';GSOD='https://www.ncei.noaa.gov/data/global-summary-of-the-day/access/';JAHRE=(2008,2012,2016,2019)
damals=lambda f:json.loads(subprocess.run(['git','-C',R,'show',START+':daten/'+f],check=True,capture_output=True).stdout)       # auch die Liste der Berge, sonst wandern die Zonen mit jeder neuen Karte
W=damals('wetter.json');Z=W['zonen']
def lade(url,ziel):
    if not os.path.exists(ziel):subprocess.run(['curl','-sSfL','--retry','3','-m','1500','-o',ziel+'.teil',url],check=True);os.replace(ziel+'.teil',ziel)
    return ziel

# ---- Wo die Zonen liegen, wie in wetterwerte.py ----
O={z['id']:z for m in damals('massivliste.json') for z in m['ziele']};P={}
for b,z in W['berge'].items():
    o=O.get(b)
    if o and o.get('lat') not in (None,''):P.setdefault(z,[]).append((float(o['lat']),float(o['lon']),float(o.get('hoehe') or 0)))
LAGE={k:(float(np.median([q[0] for q in v])),float(np.median([q[1] for q in v])),float(np.percentile([q[2] for q in v],60))) for k,v in P.items()}
HAND=eval(re.search(r'^HAND=(.*)$',open(R+'werkzeug/wetterwerte.py',encoding='utf8').read(),re.M)[1]);LAGE.update({k:x for k,x in HAND.items() if k not in LAGE});LAGE={k:LAGE[k] for k in Z}
LAGEN={}
for k,z in Z.items():LAGEN.setdefault(z['grosswetterlage'],[]).append(k)

# ---- Taeglicher Wind und Temperatur aus der Reanalyse ----
LV=np.array([1000,925,850,700,600,500,400,300.]);HL=44330*(1-(LV/1013.25)**.1903)
def ecken(a,o):i=(90-a)/2.5;j=(o%360)/2.5;i0=min(int(i),71);j0=int(j)%144;return i0,j0,(j0+1)%144,i-i0,j-int(j)
def punkt(F,a,o):i,j,k,p,q=ecken(a,o);return (1-p)*((1-q)*F[...,i,j]+q*F[...,i,k])+p*((1-q)*F[...,i+1,j]+q*F[...,i+1,k])
def wind_tage():
    import netCDF4,datetime
    f=K+'wind_tage_zonen.npz';orte=json.dumps({k:v[:2] for k,v in LAGE.items()})
    if os.path.exists(f):
        d=np.load(f)
        if str(d['orte'])==orte:return d['v'],d['monat']
    T=[];M=[]
    for y in(2012,2016,2020):
        uv=[]
        for v in('uwnd','vwnd'):
            g=lade(PSL+f'ncep.reanalysis.dailyavgs/pressure/{v}.{y}.nc',K+'gross.nc');d=netCDF4.Dataset(g);X=np.zeros((len(LAGE),d[v].shape[0],8),np.float32)
            for l in range(8):
                F=np.array(d[v][:,l])
                for n,(a,o,_) in enumerate(LAGE.values()):X[n,:,l]=punkt(F,a,o)
            d.close();os.remove(g);uv.append(X)
        T.append(np.hypot(*uv)*3.6);M+=[(datetime.date(y,1,1)+datetime.timedelta(i)).month for i in range(T[-1].shape[1])]
    np.savez_compressed(f,v=np.concatenate(T,1),monat=np.array(M),orte=orte);return np.concatenate(T,1),np.array(M)
def temperatur():
    import netCDF4
    d=netCDF4.Dataset(lade(PSL+'ncep.reanalysis.derived/pressure/air.mon.ltm.1991-2020.nc',K+'air.mon.ltm.1991-2020.nc'));A=np.array(d['air'][:12,:8],float);A=A-273.15 if A.mean()>100 else A
    e=netCDF4.Dataset(lade(PSL+'ncep.reanalysis.derived/surface_gauss/air.2m.mon.ltm.1991-2020.nc',K+'air.2m.mon.ltm.1991-2020.nc'));B=np.array(e['air'][:12],float).squeeze();B=B-273.15 if B.mean()>100 else B
    return A,B[:,int(np.argmin(abs(np.array(e['lat'][:])-88.5)))].mean(1)
SP,MO=wind_tage();LUFT,POL2M=temperatur();ZN=list(LAGE)
def freier_wind(k,h):return np.array([np.interp(h,HL,x) for x in SP[ZN.index(k)]])
def freie_luft(k,h):
    F=punkt(LUFT,*LAGE[k][:2]);return np.array([np.interp(h,HL,F[m]) if h<HL[-1] else F[m][-1]-6.5*(h-HL[-1])/1000 for m in range(12)])

# ---- Stationen ----
STAT={};GUT=set()       # GUT: laeuft in den Jahren durch, nur daraus wird gesucht
for r in csv.DictReader(open(lade('https://www.ncei.noaa.gov/pub/data/noaa/isd-history.csv',K+'isd-history.csv'))):
    try:
        if r['LAT'] and r['ELEV(M)'] and float(r['ELEV(M)'])>-100:
            i=r['USAF']+r['WBAN'];GUT|={i} if r['BEGIN']<='20120101' and r['END']>='20160101' else set();STAT[i]=(r['STATION NAME'].title(),float(r['LAT']),float(r['LON']),float(r['ELEV(M)']))
    except ValueError:pass
GUT.add('89009090001');STAT['89009090001']=('Amundsen-Scott (Suedpol)',-90.,0.,2835.)
MERK=K+'stationen_monat.json';SM=json.load(open(MERK)) if os.path.exists(MERK) else {}
def _hol(x):
    s,y=x
    for _ in range(4):
        try:
            with urllib.request.urlopen(f'{GSOD}{y}/{s}.csv',timeout=60) as f:t=f.read().decode('utf8','replace')
            o=[];g=lambda r,n,f:(lambda v:None if v>=f else v)(float(r[n].replace('*','')))
            for r in csv.DictReader(io.StringIO(t)):o.append((int(r['DATE'][5:7]),g(r,'TEMP',9999),g(r,'MAX',9999),g(r,'MIN',9999),g(r,'WDSP',999),g(r,'MXSPD',999),g(r,'PRCP',99.9),r['FRSHTT'].strip().zfill(6)))
            return o
        except urllib.error.HTTPError:return []
        except OSError:pass
    raise SystemExit('nicht erreichbar: '+s)
def stationen(L):
    """Monatswerte: Grad, halbe Tagesspanne, Wind km/h, Anteil Tage mit 60 km/h (hoechstes Zehnminutenmittel), Anteil Tage mit Niederschlag. None, wenn weniger als 20 Tage da sind."""
    L=[s for s in dict.fromkeys(L) if s not in SM]
    with ThreadPoolExecutor(8) as p:D=list(p.map(_hol,[(s,y) for s in L for y in JAHRE]))
    for n,s in enumerate(L):
        X=[r for i in range(len(JAHRE)) for r in D[n*len(JAHRE)+i]];o=[]
        for m in range(1,13):
            x=[r for r in X if r[0]==m];mi=lambda v:round(float(np.mean(v)),3) if len(v)>=20 else None
            o.append([mi([(r[1]-32)/1.8 for r in x if r[1] is not None]),mi([(r[2]-r[3])/3.6 for r in x if r[2] is not None and r[3] is not None]),mi([r[4]*1.852 for r in x if r[4] is not None]),mi([r[5]*1.852>=60 for r in x if r[5] is not None]),mi([r[7][1]=='1' or r[7][2]=='1' or (r[6] or 0)*25.4>=1 for r in x])])
        SM[s]=o
    if L:json.dump(SM,open(MERK,'w'))
def reihe(s,i):
    v=np.array([np.nan if x[i] is None else x[i] for x in SM[s]],float);g=np.where(~np.isnan(v))[0]
    if len(g)<9:return None
    return np.interp(np.arange(12),np.concatenate([g-12,g,g+12]),np.tile(v[g],3))
def km(a,b,c,d):a,b,c,d=map(math.radians,(a,b,c,d));return 12742*math.asin(min(1,math.sqrt(math.sin((c-a)/2)**2+math.cos(a)*math.cos(c)*math.sin((d-b)/2)**2)))
NAH={k:sorted((km(a,o,s[1],s[2]),i) for i,s in STAT.items() if i in GUT)[:12] for k,(a,o,h) in LAGE.items()}
A1,A2=['06730099999','11146099999'],['11146099999','06680099999','06791099999']
MESS={'NORTH_POLE':(['04301099999'],0),'SOUTH_POLE':(['89009090001','89799099999','89324099999','89272099999'],2500),'ANTARCTIC_INTERIOR_TRANSIT':(['89009090001','89799099999','89324099999','89272099999'],2500),'GREENLAND_ICE_SHEET':(['04464099999'],2098),
 'QUEEN_MAUD_LAND':(['89004099999'],1000),'SCOTTISH_HIGHLANDS':(['03065099999','03041099999'],1190),'HIGH_TATRAS':(['11930099999','12650099999'],2300),'SOUTHERN_CARPATHIANS':(['15280099999'],2509),'RILA':(['15615099999'],2927),
 'PIRIN':(['15615099999'],2927),'JULIAN_ALPS':(['14008099999','11146099999'],2800),'EUROPEAN_GLACIERS':(['01362099999'],1894),'LAKE_DISTRICT':(['03227099999'],847),'SNOWDONIA':(['03227099999'],847)}
for l,(s,h) in {'ALPS_WESTERN':(A1,3340),'ALPS_CENTRAL':(A1,3340),'ALPS_EASTERN':(A2,2970),'ALPS_SOUTH_CENTRAL':(A2,2970)}.items():
    for k in LAGEN[l]:MESS[k]=(s,h)
# Boden: feste Stationen (von unten nach oben), sonst sucht es selbst. Zahl = freie Luft in dieser Hoehe
BODEN={'SAHARA_TRANSIT':['62271099999','60680599999'],'NORTH_POLE':['POL'],'SOUTH_POLE':['89022099999','89314099999','89009090001'],'ANTARCTIC_INTERIOR_TRANSIT':['89022099999','89314099999','89009090001','89606099999'],'ELLSWORTH_MOUNTAINS':['89022099999','89324099999',3500],
 'TRANSANTARCTIC_MOUNTAINS':['89866099999',2000,3500],'QUEEN_MAUD_LAND':['89512099999','89004099999',2500],'ANTARCTIC_PENINSULA':['89063099999',1500,2500],'SOUTH_GEORGIA_ANTARCTIC_TRANSIT':['88903099999',1500],
 'GREENLAND_ICE_SHEET':['04231099999','04464099999','04416099999'],'GREENLAND':['04390099999',1500,2500],'ELLESMERE_ISLAND':['71355099999',1500,2500],'EUROPEAN_GLACIERS':['01362099999'],
 'SCOTTISH_HIGHLANDS':['03044099999','03065099999'],'LAKE_DISTRICT':['03212099999','03227099999'],'SNOWDONIA':['03302099999','03305099999',1000]}
stationen([i for v in NAH.values() for _,i in v[:5]]+[s for v,_ in MESS.values() for s in v]+[s for v in BODEN.values() for s in v if isinstance(s,str) and s!='POL'])

def regen(a,o):
    import netCDF4
    d=netCDF4.Dataset(lade(PSL+'gpcp/precip.mon.ltm.1991-2020.nc',K+'precip.mon.ltm.1991-2020.nc'));i=int(np.argmin(abs(np.array(d['lat'][:])-a)));j=int(np.argmin(abs(np.array(d['lon'][:])-o%360)));return np.array(d['precip'][:12,i,j],float)*np.array([31,28.25,31,30,31,30,31,31,30,31,30,31])
REGEN_NO=regen(61.7,7.)*1.1       # Jostedalsbreen lag in der ersten Stufe versehentlich in den Alpen, Menge deshalb neu (1.700 m, Faktor 1,1 wie dort)
glatt=lambda x:(np.roll(x,1)+2*np.asarray(x,float)+np.roll(x,-1))/4
def messung(k):
    """Wind und Anteil Sturmtage je Monat auf einer Hoehe, dazu die Quelle"""
    h=LAGE[k][2] or 400;L=[]
    if k in MESS:L,h=MESS[k]
    elif h<1200:L=[i for d,i in NAH[k][:5] if d<120 and abs(STAT[i][3]-h)<700 and reihe(i,2) is not None and reihe(i,3) is not None][:3]
    if L:V=np.mean([reihe(i,2) for i in L],0);Q=np.mean([reihe(i,3) for i in L],0);q='Stationen '+', '.join(STAT[i][0] for i in L)+' (NOAA GSOD)'
    else:
        x=freier_wind(k,h);a=np.interp(h,[4000,7000],[.92,.85]);c=np.interp(h,[4000,7000],[1.2,1.]);V=[x[MO==m].mean()*a for m in range(1,13)];Q=[(x[MO==m]*c>=60).mean() for m in range(1,13)];q='NCEP, taeglicher Wind'
    return glatt(V),glatt(Q),h,q

# ---- Was das Spiel daraus macht, Rechnung wie wetter.py ----
q40=np.linspace(.0125,.9875,40);_c={}
Gs=np.concatenate([np.arange(2,20,1.),np.arange(20,60,2.),np.arange(60,240,5.)])
def ueber60(G):
    """Anteil Tage ab 60 km/h in einer guten, schlechten und Sturmphase beim Grundwert G"""
    if G not in _c:mx=1+.15*(2*q40**(1/3)-1);_c[G]=[float(np.mean(np.outer(a+(b-a)*q40,mx)*G>=60)) for a,b in((.2,1),(.5,1.3),(1.3,2.1))]
    return _c[G]
def spiel(p,f,G):
    g,b,s=ueber60(G);return G*((1-p)*.6+p*((1-f)*.9+f*1.7)),(1-p)*g+p*((1-f)*b+f*s),(1-p)*g+p*((1-f)*b+f),(1-p)*g     # Wind, Tage ab 60, Tage ab 60 oder Sturmphase, davon in guten Phasen
def menge(N,S):p=np.clip(.05+.35*N+.3*S,0,.93);st=.4*S;return 3*p*(st*.8*6.5+(1-st)*min(1,.3+.5*N)*2.5)*(.3+.8*N)
def nfuer(ziel,S):
    a,b=0,2.
    for _ in range(40):
        m=(a+b)/2;a,b=(m,b) if menge(m,S)<ziel else (a,m)
    return m
def grundwert(w,h):return (8+8*h/1000)*(.15+1.5*w**1.5)
def bestes(p,f,V,Q,klar):
    o=None
    for G in Gs:
        w,a,u,g=spiel(p,f,G);e=(a-Q)**2+.5*(u-Q)**2+.08*math.log(w/max(V,4))**2+(0 if klar else 2*g*g)
        if o is None or e<o[0]:o=(e,G)
    return o
T={k:messung(k) for k in Z};NEU=json.loads(json.dumps(Z));tag=np.array([31,28.25,31,30,31,30,31,31,30,31,30,31])
for l,ks in LAGEN.items():
    breite=np.mean([abs(LAGE[k][0]) for k in ks])
    if breite<22:continue
    fest=breite<35
    for m in range(12):
        S0=np.mean([Z[k]['sturm'][m] for k in ks]);alt={k:menge(Z[k]['niederschlag'][m],Z[k]['sturm'][m]) for k in ks};r=None
        if 'EUROPEAN_GLACIERS' in alt:alt['EUROPEAN_GLACIERS']=REGEN_NO[m]/tag[m]
        for S in [None] if fest else np.round(np.arange(.05,2.01,.05),3):
            N={k:Z[k]['niederschlag'][m] if fest else nfuer(alt[k],S) for k in ks};s=S0 if fest else S;p=.05+.35*np.mean(list(N.values()))+.3*s
            if p>.88 and not fest:continue
            b={k:bestes(p,min(1,.4*s),T[k][0][m],T[k][1][m],fest) for k in ks};e=sum(x[0] for x in b.values())+.004*len(ks)*(s-S0)**2
            if r is None or e<r[0]:r=(e,s,N,b)
        for k in ks:
            n=NEU[k];h=T[k][2];n['wind'][m]=round(max(0,(r[3][k][1]/(8+8*h/1000)-.15)/1.5)**(2/3),3)
            if not fest:n['sturm'][m]=round(float(r[1]),3);n['niederschlag'][m]=round(r[2][k],3)

# ---- Temperatur am Boden ----
L5=W['temperatur']['auf_5500_m']
def formel(b,h):
    a,c=next((x,y) for x,y in zip(L5,L5[1:]) if x[0]<=b<=y[0]);f=(b-a[0])/(c[0]-a[0]);m,am=(a[i]+(c[i]-a[i])*f for i in(1,2));return np.array([m+am*math.cos(2*math.pi*(30.4167*i+15.5-(206 if b>=0 else 25))/365)-6.5*(h/1000-5.5) for i in range(12)])
def anteil(z,m,Z_):
    ks=LAGEN[z['grosswetterlage']];S=np.mean([Z_[k]['sturm'][m] for k in ks]);return .05+.35*np.mean([Z_[k]['niederschlag'][m] for k in ks])+.3*S,.4*S
ABW={}
for k,z in NEU.items():
    a,o,h=LAGE[k];b=z['breite'];h=h or 400;nah=[(d,i) for d,i in NAH[k][:5] if reihe(i,0) is not None and STAT[i][3]<max(h,600)+400]
    ab=float(np.abs(formel(b,h)-freie_luft(k,h)).max()) if h>=1000 else 0.;st=[float(np.abs(formel(b,STAT[i][3])-reihe(i,0)).max()) for d,i in nah if d<(300 if h<1500 else 60) and (h<1500 or abs(STAT[i][3]-h)<500)];ABW[k]=max([ab]+st[:1])
    if k not in BODEN and ABW[k]<=5 and abs(a)<58:continue
    L=BODEN.get(k)
    if L is None:
        if h<1500 and nah:nah.sort(key=lambda x:x[0]+abs(STAT[x[1]][3]-h)/10)          # lieber etwas weiter weg als in falscher Hoehe
        L=[nah[0][1]] if nah else [];u=STAT[L[0]][3] if L else 0;L+=[x for x in(1500,3000) if x>u+800 and (x<=h or x==1500 and h>800)]
    if not L:continue
    H=[];G=[];q=[];hub=[]
    for x in L:
        if x=='POL':H.append(0);G.append(POL2M);q.append('NCEP in 2 m, 88,5 Nord');hub.append(3)
        elif isinstance(x,str):H.append(round(STAT[x][3]));G.append(reihe(x,0));q.append(STAT[x][0]);y=reihe(x,1);hub+=[] if y is None else [float(y.mean())]
        else:H.append(x);G.append(freie_luft(k,x));q.append(f'freie Luft {x} m (NCEP)')
    aus=[2*(1-p)-4*p for p in(anteil(z,m,NEU)[0] for m in range(12))]          # gute Phasen 2 Grad waermer, schlechte 4 kaelter. Damit das Monatsmittel stimmt, wird das abgezogen
    z['boden']=dict(hoehen=H,grad=[[round(float(g[m]-aus[m]),1) for m in range(12)] for g in G],tag_nacht_mal=round(min(1,math.cos(math.radians(a))/.5,(np.mean(hub) if hub else 6)/6),2),quelle='; '.join(q))
for k,z in NEU.items():V,Q,h,q=T[k];z['messung']=dict(hoehe=round(h),wind_kmh=[round(float(x)) for x in V],sturmtage=[round(float(x),2) for x in Q],quelle=q)

# ---- Tabelle: gemessen, vorher, jetzt ----
def lauf(z,Z_,m,h):p,f=anteil(z,m,Z_);return spiel(p,f,grundwert(z['wind'][m],h))
def nass(z,Z_,m):p,f=anteil(z,m,Z_);q=min(1,.3+.5*z['niederschlag'][m]);return p*((1-f)*(1-(1-q)**3)+f*.992)
def phasen_grad(z,Z_):return np.array([2-6*anteil(z,m,Z_)[0] for m in range(12)])
def zeilen():
    for k in Z:
        V,Q,h,q=T[k];b=NEU[k].get('boden');hh=max(h,0);H=round(b['hoehen'][-1] if b and b['hoehen'][-1]<=hh else b['hoehen'][0]) if b else round(hh)
        neu_=(np.array(b['grad'][b['hoehen'].index(H)]) if b else formel(Z[k]['breite'],H))+phasen_grad(NEU[k],NEU);alt=formel(Z[k]['breite'],H)+phasen_grad(Z[k],Z)
        mess=neu_ if b else freie_luft(k,H);c,w=int(np.argmin(mess)),int(np.argmax(mess));a=[lauf(Z[k],Z,m,h) for m in range(12)];n=[lauf(NEU[k],NEU,m,h) for m in range(12)]
        L=[i for d,i in NAH[k][:5] if d<120 and reihe(i,4) is not None and reihe(i,4).mean()>.02];L=sorted(L,key=lambda i:abs(STAT[i][3]-LAGE[k][2]))[:2]
        yield dict(zone=k,H=H,h=round(h),kalt=(mess[c],alt[c],neu_[c]),warm=(mess[w],alt[w],neu_[w]),sturm=[100*x for x in(Q.mean(),np.mean([x[2] for x in a]),np.mean([x[2] for x in n]))],wind=[V.mean(),np.mean([x[0] for x in a]),np.mean([x[0] for x in n])],nass=[100*np.mean([reihe(i,4).mean() for i in L]) if L else None,100*np.mean([nass(Z[k],Z,m) for m in range(12)]),100*np.mean([nass(NEU[k],NEU,m) for m in range(12)])],boden=bool(b))
if __name__=='__main__':
    print('| Zone | Höhe Grad | kältester Monat | wärmster Monat | Höhe Sturm | Sturmtage % | Wind km/h | Niederschlagstage % |\n|---|---|---|---|---|---|---|---|')
    f=lambda x:' / '.join('?' if v is None else '%.0f'%v for v in x)
    for r in sorted(zeilen(),key=lambda r:-(2*max(abs(r['kalt'][0]-r['kalt'][1]),abs(r['warm'][0]-r['warm'][1]))+abs(r['sturm'][0]-r['sturm'][1]))):print(f"| {r['zone']}{' *' if r['boden'] else ''} | {r['H']} | {f(r['kalt'])} | {f(r['warm'])} | {r['h']} | {f(r['sturm'])} | {f(r['wind'])} | {f(r['nass'])} |")
    if '--schreiben' in sys.argv:
        W['zonen']=NEU;W['temperatur']['boden_uebergang_m']=1000
        W['quelle']='P302, Startwerte. Monatswerte aus Messdaten von NOAA: Niederschlag GPCP (werkzeug/wetterwerte.py), Sturm, Wind und Temperatur am Boden aus NCEP und Stationen (werkzeug/wettermessung.py), Quelle je Zone unter messung und boden. Rechnung in verfahren/spiel/wetter.py'
        W['temperatur']['boden']='Zonen mit "boden" haben gemessene Monatswerte (Monatsmitte) auf diesen Höhen, dazwischen gleichmäßig. Darunter 6,5 Grad je 1.000 m, darüber auf 1.000 m Übergang zur üblichen Rechnung. tag_nacht_mal gilt für den Unterschied zwischen Tag und Nacht'
        t=json.dumps(W,ensure_ascii=False,indent=1);t=re.sub(r'\[[^\[\]{}]*\]',lambda m:'['+', '.join(x.strip() for x in m[0][1:-1].split(','))+']' if '"' not in m[0] else m[0],t);open(R+'daten/wetter.json','w',encoding='utf8').write(t);print('geschrieben')

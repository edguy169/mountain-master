import sys,numpy as np,cv2,json
sys.path.insert(0,'/home/claude/mountain-master/werkzeug')
import daten as d
from pyproj import Transformer
B=(37.7180,-119.6640,37.7420,-119.6120);RES=4
ziel,form=d.gitter(*B,32611,RES)
z=np.load('/root/mm_arbeit/elcap/z.npy')
T=Transformer.from_crs(4326,32611,always_xy=True);TI=Transformer.from_crs(32611,4326,always_xy=True)
def ll2ij(lat,lon):
    x,y=T.transform(lon,lat);c,r=~ziel*(x,y);return r,c
def ij2ll(r,c):
    x,y=ziel*(c,r);lon,lat=TI.transform(x,y);return lat,lon
gy,gx=np.gradient(z,RES);slope=np.degrees(np.arctan(np.hypot(gx,gy)))
def zat(r,c):
    r=np.clip(r,0,z.shape[0]-1.001);c=np.clip(c,0,z.shape[1]-1.001);i=int(r);j=int(c);a=r-i;b=c-j
    return z[i,j]*(1-a)*(1-b)+z[i+1,j]*a*(1-b)+z[i,j+1]*(1-a)*b+z[i+1,j+1]*a*b
z=z-10.9   # die Angleichung an Copernicus war hier falsch (Gipfel 2317.5 statt 2307)
P=np.array([(600,60),(585,75),(545,150),(530,220),(522,292),(560,345),(600,385),(625,408),(668,397),(679,381),(690,352),(760,340),(830,345),(880,350),(905,372)],float)  # (spalte,zeile) Wandfuss von West nach Ost
TOE=7
def kurve(step=5.0):
    pts=[];ss=[]
    seg=np.hypot(*np.diff(P,axis=0).T)*RES; cum=np.concatenate([[0],np.cumsum(seg)]); s0=cum[TOE]
    for s in np.arange(0,cum[-1],step):
        k=min(np.searchsorted(cum,s,side='right')-1,len(P)-2); t=(s-cum[k])/seg[k]
        pts.append(P[k]+(P[k+1]-P[k])*t); ss.append(s-s0)
    pts=np.array(pts); ss=np.array(ss)
    # geglaettete Tangente
    from scipy.ndimage import uniform_filter1d
    tan=np.gradient(uniform_filter1d(pts,size=11,axis=0,mode='nearest'),axis=0); tan/=np.hypot(tan[:,0],tan[:,1])[:,None]
    nor=np.stack([tan[:,1],-tan[:,0]],1)   # nach links der Laufrichtung (West nach Ost) = bergwaerts (Norden)
    return ss,pts,nor
SS,PT,NO=kurve()
def saeule(s,aussen=-120,innen=560,dt=2.0):
    k=int(np.argmin(np.abs(SS-s))); p=PT[k]; n=NO[k]
    t=np.arange(aussen,innen,dt); c=p[0]+n[0]*t/RES; r=p[1]+n[1]*t/RES
    zz=np.array([zat(rr,cc) for rr,cc in zip(r,c)]); return t,r,c,zz
def fuss_kante(s):
    t,r,c,zz=saeule(s); sl=np.degrees(np.arctan(np.gradient(zz,t)))
    from scipy.ndimage import uniform_filter1d
    sm=uniform_filter1d(sl,size=9)
    st=np.where(sm>58)[0]
    if len(st)==0: return None
    # groesster zusammenhaengender steiler Abschnitt (Luecken bis 30 m erlaubt)
    grp=np.split(st,np.where(np.diff(st)>15)[0]+1); g=max(grp,key=lambda g:zz[g[-1]]-zz[g[0]])
    return t,r,c,zz,g[0],g[-1]
def punkt(s,h):
    """Ort in der Wand: Saeule s (m vom Fuss der Nose, West negativ), Hoehe h. Liefert lat,lon,z"""
    f=fuss_kante(s)
    t,r,c,zz,a,b=f
    lo=max(a-40,0); hi=min(b+60,len(zz)-1)
    idx=np.arange(lo,hi+1); k=idx[np.argmin(np.abs(zz[idx]-h))]
    # erste Ueberschreitung von unten bevorzugen
    for i in range(lo,hi):
        if (zz[i]-h)*(zz[i+1]-h)<=0: k=i if abs(zz[i]-h)<abs(zz[i+1]-h) else i+1; break
    lat,lon=ij2ll(r[k],c[k]); return round(lat,5),round(lon,5),round(float(zz[k]),0)

import json
# verlaessliche Saeulen fuer Fuss und Kante (ohne die Ecke an der Nose)
GS=list(range(-1540,1110,20))
FK={}
for s in GS:
    f=fuss_kante(s)
    if f:
        t,r,c,zz,a,b=f
        if -560<s<800 and (zz[a]>1560 or zz[b]<1950): continue
        FK[s]=(float(zz[a]),float(zz[b]))
ks=sorted(FK); FU=lambda s: float(np.interp(s,ks,[FK[k][0] for k in ks])); KA=lambda s: float(np.interp(s,ks,[FK[k][1] for k in ks]))
def ort(s,h):
    t,r,c,zz=saeule(s,-140,600,2.0); k=None
    for i in range(len(zz)-1):
        if zz[i]<=h<zz[i+1] or (i==0 and zz[0]>h): k=i; break
    if k is None: k=int(np.argmin(np.abs(zz-h)))
    la,lo=ij2ll(r[k],c[k])
    # In der steilen Wand springt das 4-m-Gitter bis 190 m von einer Zelle zur naechsten. Es zaehlt die gesuchte Hoehe, nicht die der unteren Zelle.
    z_=h if k+1<len(zz) and min(zz[k],zz[k+1])-2<=h<=max(zz[k],zz[k+1])+2 else zz[k]
    return round(la,5),round(lo,5),int(round(float(z_))),(float(c[k]),float(r[k]))
MP='https://www.mountainproject.com/route/';CH='https://climbing-history.org/crag/8023/el-capitan';SWF='https://www.mountainproject.com/area/113804909/southwest-face';SEF='https://www.mountainproject.com/area/113804935/southeast-face';GR='https://gripped.com/?p=39445';SP='https://www.summitpost.org/mountain/150993';WK='https://en.wikipedia.org/wiki/El_Capitan'
R=[]
def route(id,name,jahr,erst,gorig,guiaa,fels,art,stufe,wichtig,wp,ab,quellen,offen,lage=None,typ='ROUTE'):
    W=[];top=None
    for n,s,h,g in wp:
        if h=='F': h=FU(s)+4
        if h=='T': h=KA(s)
        la,lo,z,_=ort(s,h); W.append(dict(name=n,lat=la,lon=lo,z=z,genau=g,saeule_m=s))
    A=[];von=W[0]['z']
    for a in ab:
        n,bis,bs,fe,st,gr,fs,mk,gf=a
        if bis=='T': bis=W[-1]['z']
        A.append(dict(name=n,von_z=int(von),bis_z=int(bis),baustein=bs,fels=fe,eis=0,steil_grad=st,griffe=gr,fest=fs,markant=mk,gefahr=gf,alle_tage=None,quelle=quellen[0])); von=bis
    R.append(dict(id='ROUTE_EL_CAPITAN_'+id,name=name,art=typ,wichtig=wichtig,jahr=jahr,erstbegeher=erst,grad_original=gorig,grad_uiaa=guiaa,wert_fels=fels,wert_eis=0,mixed=None,linie_art=art,lage_m_von_nose=wp[0][1] if lage is None else lage,wegpunkte=W,abschnitte=A,stufe=stufe,quellen=quellen,offen=offen))
G='geschätzt';B='belegt'
KO='Koordinaten und Höhen der Wegpunkte sind aus der Lage in der Wand und der Zahl der Seillängen geschätzt und auf das Höhenmodell gesetzt. '
# 1 The Nose
route('THE_NOSE','The Nose',1958,'Warren Harding, Wayne Merry, George Whitmore','VI 5.9 C2, frei 5.14a (Lynn Hill 1993), 31 Seillängen, rund 900 m','frei X+, sonst VI und A2',8,'pfeiler','A','A',
 [('Einstieg am Fuß der Nose',-15,'F',G),('Sickle Ledge',-35,1420,G),('Stovelegs',-10,1530,G),('Dolt Tower',0,1620,G),('El Cap Tower',5,1745,G),('Boot Flake',10,1805,G),('Eagle Ledge nach dem King Swing',-25,1800,G),('Camp IV',-25,1895,G),('Great Roof',-10,1945,G),('Camp V',0,2005,G),('Camp VI',5,2065,G),('Changing Corners',5,2095,G),('Ausstieg',0,'T',G)],
 [('Platten und Risse zur Sickle Ledge',1420,'Riss',7,70,3,'fest',False,None),('Pendel und Stovelegs zum Dolt Tower',1620,'Riss',6,80,2,'fest',True,None),('Risse und Kamine zum El Cap Tower',1745,'Kamin',6,82,2,'fest',False,None),('Texas Flake, Boot Flake und King Swing',1805,'Quergang',7,85,3,'fest',True,None),('Graue Bänder zu Camp IV',1895,'Riss',7,78,3,'fest',False,None),('Great Roof und Pancake Flake',2005,'Dach und Überhang',8,90,4,'fest',True,None),('Glowering Spot zu Camp VI',2065,'Verschneidung',8,88,3,'fest',False,None),('Changing Corners und Bohrhakenleiter zum Ausstieg','T','Verschneidung',8,90,5,'fest',True,None)],
 [MP+'105924807/the-nose',CH,WK],KO+'Freie Grade der einzelnen Abschnitte teils geschätzt.')
SAL=[('Einstieg Free Blast',-110,'F',G),('Half Dollar',-100,1500,G),('Mammoth Terraces',-95,1650,G),('Heart Ledges',-150,1625,G),('Hollow Flake Ledge',-210,1745,G)]
# 2 Salathe
route('SALATH_WALL','Salathé Wall',1961,'Royal Robbins, Tom Frost, Chuck Pratt','VI 5.9 C2, frei 5.13b (Skinner, Piana 1988), 35 Seillängen, rund 1060 m Kletterstrecke','frei X-, sonst VI und A2',8,'wand','A','A',
 SAL+[('The Ear',-250,1865,G),('The Alcove',-265,1905,G),('El Cap Spire',-270,1940,G),('The Block',-300,2040,G),('Sous le Toit',-315,2080,G),('Salathé Roof',-325,2105,G),('Long Ledge',-335,2160,G),('Ausstieg',-343,'T',G)],
 [('Free Blast, Platten und Half Dollar zu den Mammoth Terraces',1650,'Platte',8,68,4,'fest',False,None),('Abseilen zu den Heart Ledges, Hollow Flake',1745,'Kamin',6,85,2,'fest',True,None),('Kamine und The Ear zur Alcove',1905,'Kamin',6,88,2,'fest',True,None),('El Cap Spire, Sewer und The Block',2040,'Riss',7,88,3,'fest',False,None),('Sous le Toit und Salathé Roof',2105,'Dach und Überhang',8,90,4,'fest',True,None),('Headwall zur Long Ledge',2160,'Riss',8,90,3,'fest',True,None),('Letzte Längen zum Ausstieg','T','Riss',7,80,3,'fest',False,None)],
 [MP+'106154042/salathe-wall',CH,'https://en.wikipedia.org/wiki/Salath%C3%A9_Wall'],KO)
# 3 Freerider
route('FREERIDER','Freerider',1998,'Alexander Huber, Thomas Huber','VI 5.13a frei, 30 Seillängen, rund 1000 m Kletterstrecke','IX+',8,'wand','B','A',
 SAL+[('Monster Offwidth',-245,1860,G),('The Alcove',-265,1905,G),('El Cap Spire',-270,1940,G),('Boulder Problem bzw. Teflon Corner',-275,1975,G),('The Block',-300,2040,G),('Enduro Corner',-310,2070,G),('Round Table Ledge',-325,2100,G),('Quergang nach links',-365,2110,G),('Ausstieg',-380,'T',G)],
 [('Free Blast zu den Mammoth Terraces (5.11)',1650,'Platte',8,68,4,'fest',False,None),('Heart Ledges und Hollow Flake',1745,'Kamin',6,85,2,'fest',True,None),('Monster Offwidth zur Alcove',1905,'Riss',8,88,2,'fest',True,None),('El Cap Spire und Boulder Problem',1975,'Steile Wand',8,88,5,'fest',True,None),('Sewer und The Block',2040,'Verschneidung',8,88,3,'fest',False,None),('Enduro Corner zur Round Table Ledge',2100,'Verschneidung',8,90,3,'fest',True,None),('Quergang nach links und Ausstiegsrisse','T','Quergang',8,82,3,'fest',False,None)],
 [MP+'106261545/freerider',CH,'https://www.mountainproject.com/area/105833392/el-capitan'],KO+'Die Quelle nennt Grad, Länge und dass die Route der Salathé mit Varianten folgt. Wo sie abzweigt und die Grade der einzelnen Längen sind geschätzt.')
# 4 Golden Gate
route('GOLDEN_GATE','Golden Gate',2000,'Alexander Huber, Thomas Huber','VI 5.13a bzw. E8 frei, rund 40 Seillängen','IX+ bis X-',8,'wand','B','A',
 SAL+[('Monster Offwidth bzw. The Ear',-250,1865,G),('Abzweig von der Salathé',-250,1900,G),('Tower to the People',-230,1990,G),('Golden Desert',-225,2050,G),('A5 Traverse',-215,2100,G),('Ausstieg',-230,'T',G)],
 [('Free Blast zu den Mammoth Terraces',1650,'Platte',8,68,4,'fest',False,None),('Heart Ledges und Hollow Flake',1745,'Kamin',6,85,2,'fest',False,None),('Kamine und Offwidth bis zum Abzweig',1900,'Riss',8,88,2,'fest',False,None),('Neue Längen zum Tower to the People',1990,'Steile Wand',8,88,4,'fest',True,None),('Golden Desert',2050,'Verschneidung',8,90,4,'fest',True,None),('A5 Traverse und Ausstieg','T','Quergang',8,88,4,'fest',True,None)],
 [CH,'https://www.bergsteigen.com/news/neuigkeiten/yes-we-did-it/',SWF],KO+'Belegt sind Jahr, Erstbegeher und Grad. Der Verlauf im oberen Teil (Abzweig, Tower to the People, Golden Desert, A5 Traverse) ist aus dem Gedächtnis eingetragen und nicht an einer Quelle geprüft.')
# 5 Heart Route
route('HEART_ROUTE','Heart Route',1970,'Chuck Kroger, Scott Davis','VI 5.9 A4, frei 5.13b V10 (26 Seillängen)','frei X-, sonst VI und A4',8,'wand','B','B',
 [('Einstieg links der Salathé',-240,'F',G),('Unterer Rand des Herzens',-215,1560,G),('Im Herzen',-225,1700,G),('Kreuzung mit der Salathé',-215,1770,G),('Tower to the People',-230,1990,G),('A5 Traverse',-215,2100,G),('Ausstieg',-230,'T',G)],
 [('Platten zum Herzen',1560,'Platte',8,70,4,'fest',False,None),('Durch das Herz',1770,'Dach und Überhang',8,88,4,'fest',True,None),('Mittlere Wand zum Tower to the People',1990,'Riss',8,88,3,'fest',False,None),('A5 Traverse',2100,'Quergang',8,90,5,'fest',True,None),('Ausstieg','T','Riss',7,82,3,'fest',False,None)],
 [CH,GR,SWF,'https://publications.americanalpineclub.org/articles/12197127500/Heart-Route-El-Capitan'],KO+'Belegt sind Jahr, Erstbegeher, Grad und die freie Begehung. Der Verlauf ist geschätzt, der Bericht im American Alpine Journal war nicht abrufbar.')
# 6 Magic Mushroom
route('MAGIC_MUSHROOM','Magic Mushroom',1972,'Hugh Burton, Steve Sutton','VI 5.10 A4 (Erstbegehung), heute 5.7 A3, frei 5.14a (Caldwell, Sjong 2008), 31 Seillängen','frei X+, sonst V+ und A3',8,'wand','B','B',
 [('Einstieg',-130,'F',G),('Mammoth Terraces',-95,1650,G),('Gray Ledges',-120,1800,G),('Mittlere Wand',-190,1950,G),('Obere Verschneidungen',-200,2080,G),('Ausstieg',-205,'T',G)],
 [('Untere Platten zu den Mammoth Terraces',1650,'Platte',8,68,4,'fest',False,None),('Zu den Gray Ledges',1800,'Riss',7,80,3,'fest',False,None),('Dünne Risse der mittleren Wand',1950,'Steile Wand',8,90,5,'fest',True,None),('Obere Verschneidungen',2080,'Verschneidung',8,90,4,'fest',True,None),('Ausstieg','T','Riss',8,85,3,'fest',False,None)],
 [CH,GR,SWF],KO+'Belegt sind Jahr, Erstbegeher, Grade und Zahl der Seillängen. Der Verlauf ist geschätzt.')
# 7 Shield
route('THE_SHIELD','The Shield',1972,'Charlie Porter, Gary Bocarde','VI 5.8 A3 (clean C4), 30 Seillängen, rund 880 m','VI- und A3',8,'wand','A','A',
 [('Einstieg Free Blast',-110,'F',G),('Mammoth Terraces',-95,1650,G),('Gray Ledges',-115,1800,G),('Shield Roof',-150,1930,G),('The Groove',-160,1990,G),('Triple Cracks',-165,2030,G),('Chickenhead Ledge',-165,2090,G),('Ausstieg über die Muir Wall',-160,'T',G)],
 [('Free Blast zu den Mammoth Terraces',1650,'Platte',8,68,4,'fest',False,None),('Muir-Längen zu den Gray Ledges',1800,'Riss',7,80,3,'fest',False,None),('Zum Shield Roof',1930,'Dach und Überhang',8,90,4,'fest',True,None),('Überhängende Headwall mit Groove und Triple Cracks',2090,'Steile Wand',8,90,5,'fest',True,None),('Von der Chickenhead Ledge zum Ausstieg','T','Riss',7,82,3,'fest',False,None)],
 [MP+'107429493/the-shield',CH,'https://publications.americanalpineclub.org/articles/13201213116'],KO+'Rein technische Route, der freie Wert ist geschätzt.')
# 8 Muir
route('MUIR_WALL','Muir Wall',1965,'Yvon Chouinard, TM Herbert','VI 5.9 A4 (Erstbegehung), heute 5.10 C3-, 33 Seillängen','VI+ und A3',8,'wand','B','A',
 [('Einstieg bei Moby Dick',-70,'F',G),('Untere Risse',-80,1500,G),('Gray Ledges',-110,1800,G),('Obere Verschneidungen',-120,1950,G),('Hohe Wand',-130,2080,G),('Ausstieg',-135,'T',G)],
 [('Untere Risse und Platten',1650,'Riss',7,72,3,'fest',False,None),('Zu den Gray Ledges',1800,'Riss',7,80,3,'fest',False,None),('Durchgehende Verschneidungen',1950,'Verschneidung',8,88,3,'fest',True,None),('Dünne Risse der oberen Wand',2080,'Steile Wand',8,90,4,'fest',False,None),('Ausstieg','T','Riss',7,82,3,'fest',False,None)],
 [CH,SWF,GR,'https://gripped.com/profiles/original-muir-wall-route-on-el-cap-climbed-in-record-time/'],KO+'Belegt sind Jahr, Erstbegeher, Grad und Seillängen. Der Verlauf ist geschätzt.')
# 9 Dihedral Wall
route('DIHEDRAL_WALL','Dihedral Wall',1962,'Ed Cooper, Jim Baldwin, Glen Denny','VI 5.8 C3-, frei 5.14a (Caldwell 2004), 26 Seillängen, rund 900 m','frei X+, sonst VI- und A3',8,'wand','A','A',
 [('Einstieg am rechten Ende der Great Slab',-400,'F',G),('Untere Verschneidung',-410,1600,G),('Biwakband nach Länge 9',-412,1720,G),('The Flake',-415,1830,G),('Obere Verschneidungen',-420,1960,G),('Thanksgiving Ledge',-430,2090,G),('Ausstieg',-430,'T',G)],
 [('Rampe und linke Verschneidung',1600,'Verschneidung',7,78,3,'fest',False,None),('Verschneidungen zum Biwakband',1720,'Verschneidung',8,85,4,'fest',False,None),('The Flake und nasse Länge',1960,'Verschneidung',8,88,4,'fest',True,None),('Zur Thanksgiving Ledge',2090,'Riss',7,85,3,'fest',False,None),('Ausstieg','T','Leichter Fels',6,70,2,'fest',False,None)],
 [MP+'119775252/dihedral-wall',CH,SP],KO)
# 10 Excalibur
route('EXCALIBUR','Excalibur',1975,'Charlie Porter, Hugh Burton','VI 5.9 A3 (auch 5.8 A3), 28 Seillängen, rund 820 m','VI und A3',8,'wand','B','B',
 [('Einstieg rechts der Dihedral Wall',-330,'F',G),('Untere Wand',-335,1650,G),('Mittlere Risse',-350,1900,G),('Obere Wand',-365,2080,G),('Ausstieg',-370,'T',G)],
 [('Untere Platten und Risse',1650,'Riss',7,80,3,'fest',False,None),('Breite Risse der mittleren Wand',1900,'Riss',8,88,2,'fest',True,None),('Obere Wand',2080,'Steile Wand',8,90,4,'fest',False,None),('Ausstieg','T','Riss',7,80,3,'fest',False,None)],
 [SWF,SP,GR,'https://publications.americanalpineclub.org/articles/13201213116'],KO+'Belegt sind Jahr, Erstbegeher, Grad und Seillängen. Der Verlauf ist geschätzt. Rein technische Route, der freie Wert ist geschätzt.')
# 11 Aquarian
route('AQUARIAN_WALL','Aquarian Wall',1971,'Jim Bridwell, Kim Schmitz','VI 5.7 C2+ (Erstbegehung 5.9 A4), 20 Seillängen, rund 600 m','V+ und A2',7,'wand','B','B',
 [('Einstieg zwischen West Buttress und Dihedral Wall',-500,'F',G),('Timbuktu',-505,1720,G),('Kahuna Ledge',-500,1900,G),('Dachlänge',-505,1990,G),('Thanksgiving Ledge',-510,2080,G),('Ausstieg über den West Buttress',-540,'T',G)],
 [('Bohrhaken- und Nietenleitern nach Timbuktu',1720,'Platte',7,80,5,'fest',False,None),('Steile Längen zur Kahuna Ledge',1900,'Steile Wand',7,88,4,'fest',False,None),('Dachlänge',1990,'Dach und Überhang',7,90,4,'fest',True,None),('Zur Thanksgiving Ledge',2080,'Riss',7,85,3,'fest',False,None),('Freier Ausstieg über den West Buttress','T','Leichter Fels',6,70,2,'fest',False,None)],
 [MP+'123368030/aquarian-wall','https://publications.americanalpineclub.org/articles/12197212601',SWF],KO+'Rein technische Route, der freie Wert ist nach der Regel für A2 gesetzt.')
# 12 West Buttress
route('WEST_BUTTRESS','West Buttress',1963,'Layton Kor, Steve Roper','VI 5.9 A3 (auch 5.10 A3+), frei 5.13c (Caldwell 2003), 21 Seillängen, rund 610 m','frei X, sonst VI und A3',8,'pfeiler','B','B',
 [('Einstieg',-560,'F',G),('Untere Risse',-565,1750,G),('Mittlerer Pfeiler',-570,1950,G),('Thanksgiving Ledge',-570,2085,G),('Ausstieg',-570,'T',G)],
 [('Untere Risse',1750,'Riss',7,80,3,'fest',False,None),('Mittlerer Pfeiler',1950,'Steile Wand',8,88,4,'fest',True,None),('Zur Thanksgiving Ledge',2085,'Riss',8,85,3,'fest',False,None),('Ausstieg','T','Leichter Fels',6,70,2,'fest',False,None)],
 [CH,SWF,GR,'https://publications.americanalpineclub.org/articles/12196407900/El-Captians-West-Buttress'],KO+'Belegt sind Jahr, Erstbegeher, Grad und Seillängen. Der Verlauf ist geschätzt, der Bericht im American Alpine Journal war nicht abrufbar.')
# 13 Lurking Fear
route('LURKING_FEAR','Lurking Fear',1976,'Dave Bircheff, Phil Bircheff, Jim Pettigrew','VI 5.7 C2, frei 5.13c (Caldwell, Rodden 2000), 19 Seillängen, rund 610 m','frei X, sonst V+ und A2',8,'wand','A','A',
 [('Einstieg in der linken Verschneidung',-620,'F',G),('Window Pane Flake',-620,1650,G),('Milky Wave Headwall',-618,1690,G),('Pillar of No Despair',-615,1830,G),('Biwakplatz',-615,1900,G),('Thanksgiving Ledge',-600,2085,G),('Ausstieg bei der Limber Pine',-600,'T',G)],
 [('Verschneidung und Window Pane Flake',1650,'Verschneidung',7,78,3,'fest',False,None),('Milky Wave Headwall und Hakenquergänge',1830,'Steile Wand',8,88,5,'fest',True,None),('Risssysteme zum Biwakplatz',1900,'Riss',7,85,3,'fest',False,None),('Obere Risse zur Thanksgiving Ledge',2085,'Riss',7,82,3,'fest',False,None),('Leichte Platten zum Ausstieg','T','Platte',5,55,3,'fest',False,None)],
 [MP+'106110258/lurking-fear',CH,SWF],KO)
# 14 West Face
route('WEST_FACE','West Face',1967,'TM Herbert, Royal Robbins','V 5.11c frei (Jardine, Price 1979), Erstbegehung 5.9 A4, rund 20 Seillängen','VIII-',8,'wand','B','B',
 [('Einstieg in der Rinne an der Westseite',-760,'F',G),('Untere Risse',-755,1850,G),('Mittlere Wand',-750,1980,G),('Thanksgiving Ledge',-740,2100,G),('Ausstieg',-745,'T',G)],
 [('Untere Risse und Verschneidungen',1850,'Riss',8,75,3,'fest',False,None),('Mittlere Wand',1980,'Steile Wand',8,80,3,'fest',True,None),('Zur Thanksgiving Ledge',2100,'Riss',7,75,3,'fest',False,None),('Ausstieg','T','Leichter Fels',5,60,2,'fest',False,None)],
 [GR,CH,'https://www.mountainproject.com/area/105833392/el-capitan','https://publications.americanalpineclub.org/articles/12196807300'],KO+'Belegt sind Jahr, Erstbegeher und Grade. Der Verlauf ist geschätzt, der Bericht im American Alpine Journal war nicht abrufbar.')
# 15 Wall of Early Morning Light
route('WALL_OF_EARLY_MORNING_LIGHT','Wall of Early Morning Light',1970,'Warren Harding, Dean Caldwell','VI 5.9 A2+ (auch 5.7 A3), 24 bis 27 Seillängen','VI und A3',8,'wand','B','B',
 [('Einstieg rechts von Mescalito',190,'F',G),('Schräg links hinauf',165,1500,G),('The Dihedrals',150,1650,G),('Obere Dihedrals',125,1820,G),('Wino Tower',115,1960,G),('Ausstieg',110,'T',G)],
 [('Bohrhakenleitern der unteren Wand',1500,'Platte',8,85,5,'fest',False,None),('Schräg links zu den Dihedrals',1650,'Quergang',8,88,5,'fest',False,None),('The Dihedrals',1960,'Verschneidung',8,90,4,'fest',True,None),('Vom Wino Tower zum Ausstieg','T','Riss',8,88,4,'fest',False,None)],
 ['https://climbing-history.org/climb/4994/wall-of-early-morning-light',CH,MP+'108170851/new-dawn',GR,'https://www.yosemiteclimbing.org/weekly-newsletter/edition29'],KO+'Belegt sind Jahr, Erstbegeher, Grad, der Einstieg rechts von Mescalito, die Dihedrals und der Wino Tower. Die genaue Linie ist geschätzt. Rein technische Route, der freie Wert ist geschätzt.')
# 16 Dawn Wall
route('DAWN_WALL','The Dawn Wall',2015,'Tommy Caldwell, Kevin Jorgeson','VI 5.14d frei, 32 Seillängen, rund 760 m','XI',9,'wand','A','A',
 [('Einstieg Mescalito',150,'F',G),('Ende der gemeinsamen Längen mit Mescalito',150,1450,G),('Länge 7 bis 11',145,1560,G),('Molar Traverse, Länge 12',130,1650,G),('Schlüsselquergang, Länge 14 und 15',110,1700,G),('Dyno bzw. Loop Pitch, Länge 16',100,1730,G),('New Dawn, Länge 19',105,1830,G),('Wino Tower, Länge 22',105,1960,G),('Ship\'s Bow, Länge 29',120,2080,G),('Ausstieg',120,'T',G)],
 [('Erste fünf Längen von Mescalito',1450,'Riss',8,85,3,'fest',False,None),('Längen 6 bis 11 (bis 5.14a)',1620,'Steile Wand',8,90,5,'fest',False,None),('Molar Traverse (5.14b)',1670,'Quergang',8,90,5,'fest',True,None),('Schlüsselquergang, Länge 14 und 15 (5.14d)',1715,'Quergang',9,90,5,'fest',True,None),('Dyno bzw. Loop Pitch und Länge 17',1790,'Steile Wand',8,90,5,'fest',True,None),('Zum Wino Tower',1960,'Verschneidung',8,90,4,'fest',False,None),('Obere Wand zum Ship\'s Bow',2080,'Riss',8,88,3,'fest',False,None),('Ausstieg','T','Riss',8,85,3,'fest',False,None)],
 [MP+'109951912/the-dawn-wall',CH,SEF],KO+'Wert 9 nur an den beiden Längen mit 5.14d, wie in der Quelle belegt.')
# 17 Mescalito
route('MESCALITO','Mescalito',1973,'Charlie Porter, Hugh Burton, Steve Sutton, Chris Nelson','VI 5.9+ A3 (auch 5.8 A3), 26 Seillängen, rund 850 m','VI und A3',8,'wand','B','A',
 [('Einstieg rechts der Nose',150,'F',G),('Seagull',155,1550,G),('Molar Traverse',140,1650,G),('Mittlere Wand',150,1850,G),('Bismarck',155,1960,G),('Ship\'s Bow',150,2080,G),('Ausstieg',150,'T',G)],
 [('Untere Platten und Quergänge',1550,'Platte',8,85,4,'fest',False,None),('Seagull und Molar Traverse',1650,'Quergang',8,90,5,'fest',True,None),('Dünne technische Risse',1850,'Steile Wand',8,90,5,'fest',False,None),('Bismarck und obere Risse',2080,'Riss',8,90,3,'fest',True,None),('Ausstieg','T','Riss',7,85,3,'fest',False,None)],
 [MP+'105996954/mescalito',CH,SEF,GR],KO+'Belegt sind Jahr, Erstbegeher, Grad, Länge und die Lage rechts der Nose und links der Pacific Ocean Wall. Die Zwischenpunkte sind geschätzt. Rein technische Route, der freie Wert ist geschätzt.')
# 18 Reticent
route('RETICENT_WALL','Reticent Wall',1995,'Steve Gerberding, Scott Stowe, Laurie Reddel','VI 5.9 A5 (auch A4+), 21 Seillängen','VI und A5',8,'wand','C','B',
 [('Einstieg zwischen New Dawn und Mescalito',115,'F',G),('Untere Wand',115,1550,G),('Mittlere Wand',110,1750,G),('Obere Wand',100,1950,G),('Ausstieg',95,'T',G)],
 [('Untere Wand',1550,'Steile Wand',8,88,5,'fest',False,None),('Dünne Nähte der mittleren Wand',1750,'Steile Wand',8,90,5,'fest',True,None),('Obere Wand',1950,'Steile Wand',8,90,5,'fest',True,None),('Ausstieg','T','Riss',8,88,4,'fest',False,None)],
 ['https://climbing-history.org/climb/4201/reticent-wall',CH,SP,MP+'201039061/reticent-wall'],KO+'Belegt sind Jahr, Erstbegeher und Grad. Die Lage zwischen New Dawn und Mescalito und der ganze Verlauf sind geschätzt, die Seite zur Route war wegen einer Zugriffsgrenze nicht abrufbar. Rein technische Route, der freie Wert ist geschätzt.')
# 19 Tribal Rite
route('TRIBAL_RITE','Tribal Rite',1978,'Walter Rosenthal, Tom Carter, Allan Bard','VI 5.8 A3+ (auch A4), 29 Seillängen mit dem Zustieg über die Nose','VI- und A3',8,'wand','B','B',
 [('Zustieg über die Nose, Einstieg am Fuß der Nose',-15,'F',G),('Dolt Tower',0,1620,G),('Boot Flake, Beginn der eigenen Linie',10,1805,G),('Headwall rechts der oberen Nose',40,1950,G),('The Porch',55,2060,G),('Ausstieg',60,'T',G)],
 [('Zustieg über die Nose bis zur Boot Flake',1805,'Riss',7,80,3,'fest',False,None),('Steile Headwall rechts der oberen Nose',1950,'Steile Wand',8,90,5,'fest',True,None),('RURP-Länge und The Porch',2060,'Steile Wand',8,90,5,'fest',True,None),('Ausstieg','T','Riss',8,88,4,'fest',False,None)],
 [MP+'112555626/tribal-rite',SEF,SP],KO+'Die alte Liste nennt 1979, die Quelle Oktober 1978. Rein technische Route, der freie Wert ist geschätzt.',lage=10)
# 20 Pacific Ocean Wall
route('PACIFIC_OCEAN_WALL','Pacific Ocean Wall',1975,'Jim Bridwell, Billy Westbay, Jay Fiske, Fred East','VI 5.9 A4 (heute 5.9+ A3+ R), 28 Seillängen, rund 850 m','VI und A4',8,'wand','B','A',
 [('Einstieg links des dunklen Diorits',250,'F',G),('Untere Wand',255,1600,G),('Mittlere Wand',260,1800,G),('Island in the Sky',265,1950,G),('Ausstieg',270,'T',G)],
 [('Untere Längen',1600,'Steile Wand',8,88,5,'fest',False,None),('Dünne Nähte und hohle Schuppen',1800,'Steile Wand',8,90,5,'normal',True,None),('Dächer der mittleren Wand',1950,'Dach und Überhang',8,90,5,'fest',True,None),('Obere Wand mit breitem Riss','T','Riss',8,90,2,'fest',False,None)],
 [MP+'122154623/pacific-ocean-wall','https://en.wikipedia.org/wiki/Jim_Bridwell','https://deserttowersbook.com/powall',SEF],KO+'Belegt sind Jahr, Erstbegeher, Grad, Länge und die Lage links des Diorits. Die Zwischenpunkte sind geschätzt. Rein technische Route, der freie Wert ist geschätzt.')
# 21 Sea of Dreams
route('SEA_OF_DREAMS','Sea of Dreams',1978,'Jim Bridwell, Dale Bard, Dave Diegelman','VI 5.9 A4 (Erstbegehung A5), 26 Seillängen, rund 730 m','VI und A4',8,'wand','B','A',
 [('Einstieg zwischen Pacific Ocean Wall und North America Wall',300,'F',G),('Hook or Book',310,1600,G),('Mittlere Wand im Diorit',340,1800,G),('Obere Wand',360,2000,G),('Ausstieg',370,'T',G)],
 [('Untere Hakenlängen',1600,'Steile Wand',8,88,5,'fest',True,None),('Dünne Nähte durch den Diorit',1800,'Steile Wand',8,90,5,'brüchig',True,None),('Obere Wand',2000,'Steile Wand',8,90,5,'normal',False,None),('Ausstieg','T','Riss',8,88,4,'fest',False,None)],
 [MP+'126186126/sea-of-dreams',CH,SP,SEF],KO+'Belegt sind Jahr, Erstbegeher, Grad und Länge. Der Verlauf ist geschätzt. Rein technische Route, der freie Wert ist geschätzt.')
# 22 North America Wall
route('NORTH_AMERICA_WALL','North America Wall',1964,'Royal Robbins, Tom Frost, Chuck Pratt, Yvon Chouinard','VI 5.8 A3 (clean C3), 28 Seillängen','VI- und A3',8,'wand','B','A',
 [('Einstieg links unter dem Diorit',345,'F',G),('Mazatlan Ledge',350,1500,G),('Calaveras Ledges',370,1620,G),('Big Sur Ledge',400,1750,G),('Black Dihedral',430,1850,G),('Black Cave',440,1930,G),('Cyclops Eye',450,2000,G),('Igloo',455,2060,G),('Ausstieg',455,'T',G)],
 [('Untere Längen zur Mazatlan Ledge',1500,'Riss',7,85,3,'fest',False,None),('Quergänge und Pendel zu den Calaveras Ledges und Big Sur',1750,'Quergang',8,88,4,'normal',True,None),('Black Dihedral im Diorit',1930,'Verschneidung',8,90,3,'brüchig',True,'stein'),('Black Cave und Cyclops Eye',2000,'Dach und Überhang',8,90,4,'brüchig',True,None),('Igloo und Ausstieg','T','Riss',7,85,3,'normal',False,None)],
 [MP+'106312050/north-america-wall',CH,GR,'https://peakvisor.com/peak/el-capitan.html','https://publications.americanalpineclub.org/articles/12196533100'],KO+'Belegt sind Jahr, Erstbegeher, Grad, Länge, der wandernde Verlauf am Diorit und das Gestein. Namen und Lage der Bänder sind aus dem Gedächtnis eingetragen, der Bericht im American Alpine Journal war nicht abrufbar. Rein technische Route, der freie Wert ist geschätzt.')
# 23 Tangerine Trip
route('TANGERINE_TRIP','Tangerine Trip',1973,'Charlie Porter, Jean-Paul de St. Croix','VI 5.9 A3+ (clean C3), rund 18 Seillängen','VI und A3',8,'wand','B','A',
 [('Einstieg im überhängenden Ostteil',540,'F',G),('Untere Verschneidungen',545,1650,G),('Mittlere Quergänge',550,1850,G),('Ausstieg',550,'T',G)],
 [('Steile untere Verschneidungen',1650,'Verschneidung',8,90,4,'fest',False,None),('Quergänge und Hängestände',1850,'Quergang',8,90,5,'fest',True,None),('Obere Headwall und Ausstieg','T','Steile Wand',8,90,4,'fest',False,None)],
 [SP,CH,'https://publications.americanalpineclub.org/articles/13201213116',SEF],KO+'Belegt sind Jahr, Erstbegeher und Grad. Zahl der Seillängen und Verlauf sind geschätzt. Rein technische Route, der freie Wert ist geschätzt.')
# 24 Zodiac
route('ZODIAC','Zodiac',1972,'Charlie Porter','VI 5.7 C3 (Erstbegehung A3), frei 5.13d (Huber, Huber 2003), 16 Seillängen, rund 545 m','frei X, sonst V+ und A3',8,'wand','A','A',
 [('Einstieg östlich des Pipe Boulder',650,'F',G),('Black Tower',650,1560,G),('Offene Verschneidung über Länge 9',655,1700,G),('Nipple',655,1760,G),('Mark of Zorro',655,1830,G),('Peanut Ledge',655,1900,G),('Ausstieg',655,'T',G)],
 [('Haken- und Bohrhakenstart mit kleinem Dach',1560,'Steile Wand',8,90,5,'fest',False,None),('Steile untere Wand',1700,'Verschneidung',8,90,4,'fest',False,None),('Nipple',1760,'Dach und Überhang',8,90,4,'fest',True,None),('Mark of Zorro und mittlere Verschneidungen',1900,'Verschneidung',8,90,4,'fest',True,None),('Ausstieg','T','Riss',8,88,3,'fest',False,None)],
 [MP+'106152347/zodiac',CH,GR,SEF],KO+'Black Tower, Mark of Zorro und Peanut Ledge stehen nicht in der gelesenen Quelle und sind aus dem Gedächtnis eingetragen.')
# 25 East Buttress
route('EAST_BUTTRESS','East Buttress',1953,'Allen Steck, Will Siri, Bill Long, Willi Unsoeld','IV 5.10b, rund 11 bis 13 Seillängen, rund 350 m','VII-',7,'pfeiler','B','A',
 [('Einstieg am Ostpfeiler',1000,'F',G),('Untere Kamine',1000,1570,G),('Mittlere Verschneidungen',1000,1680,G),('Oberer Pfeiler',1000,1780,G),('Ausstieg',1000,'T',G)],
 [('Kamin und Schlüssellänge am Einstieg',1570,'Kamin',7,80,3,'fest',True,None),('Mittlere Verschneidungen und Wandkletterei',1680,'Verschneidung',6,78,3,'fest',False,None),('Risse am oberen Pfeiler',1780,'Riss',6,75,2,'fest',False,None),('Gebrochener Fels zum Rand','T','Leichter Fels',5,65,2,'normal',False,None)],
 ['https://www.mountainproject.com/area/105833392/el-capitan',CH],KO+'Belegt sind Jahr, Grad und Allen Steck als Erstbegeher. Die übrigen Namen, die Zahl der Seillängen und der Verlauf sind aus dem Gedächtnis eingetragen und geschätzt.')
# Orte
O=[]
def o(art,name,s,h,lager=None,genau=G,quelle=MP+'105924807/the-nose'):
    if h=='T': h=KA(s)
    la,lo,z,_=ort(s,h); O.append(dict(art=art,name=name,lat=la,lon=lo,z=z,genau=genau,baujahr=None,lager=lager,quelle=quelle))
gl,gn=ll2ij(37.7340,-119.6377); O.append(dict(art='gipfel',name='El Capitan',lat=37.7340,lon=-119.6377,z=2307,genau=B,baujahr=None,lager=3,quelle=WK))
S2=MP+'106154042/salathe-wall'
for a in [('lager','Sickle Ledge',-35,1420,2),('lager','Dolt Tower',0,1620,3),('lager','El Cap Tower',5,1745,3),('lager','Camp IV',-25,1895,1),('lager','Camp V',0,2005,2),('lager','Camp VI',5,2065,2),('markant','Great Roof',-10,1945,None)]: o(*a)
for a in [('lager','Mammoth Terraces',-95,1650,3),('lager','Heart Ledges',-150,1625,3),('lager','Hollow Flake Ledge',-210,1745,2),('lager','The Alcove',-265,1905,3),('lager','El Cap Spire',-270,1940,3),('lager','The Block',-300,2040,2),('lager','Long Ledge',-335,2160,1),('markant','Salathé Roof',-325,2105,None)]: o(*a,quelle=S2)
o('lager','Round Table Ledge',-325,2100,2,quelle=MP+'106261545/freerider'); o('lager','Gray Ledges',-115,1800,2,quelle=MP+'107429493/the-shield'); o('lager','Chickenhead Ledge',-165,2090,2,quelle=MP+'107429493/the-shield'); o('markant','Shield Roof',-150,1930,None,quelle=MP+'107429493/the-shield')
o('lager','Thanksgiving Ledge',-600,2085,3,quelle=MP+'106110258/lurking-fear'); o('lager','Timbuktu',-505,1720,3,quelle=MP+'123368030/aquarian-wall'); o('lager','Kahuna Ledge',-500,1900,2,quelle=MP+'123368030/aquarian-wall')
o('lager','Wino Tower',105,1960,2,quelle=MP+'109951912/the-dawn-wall'); o('lager','Big Sur Ledge',400,1750,2,quelle=MP+'106312050/north-america-wall'); o('lager','Cyclops Eye',450,2000,2,quelle=MP+'106312050/north-america-wall'); o('lager','Peanut Ledge',655,1900,1,quelle=MP+'106152347/zodiac')
o('ort','Fuß der Nose',-5,FU(-5)+2,3); o('ort','Ausstieg der Nose',0,'T',3)
out=dict(ziel='OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_EL_CAPITAN',name='El Capitan',hoehe=2307,lat=37.7340,lon=-119.6377,
 hinweis='Wegpunkte sind in der Wand über eine Säule (Meter vom Fuß der Nose entlang des Wandfußes, West negativ, Ost positiv) und eine Höhe festgelegt und daraus auf das Höhenmodell (USGS 3DEP, 4 m Gitter) gerechnet. Das Feld saeule_m je Wegpunkt hält die Säule fest.',
 gestein=[dict(was='Südwestwand und der größte Teil der Südostwand',gestein='Granit (El-Capitan-Granit)',fest='fest',quelle='https://peakvisor.com/peak/el-capitan.html'),
          dict(was='Oberste Wandteile und Gipfelbereich',gestein='Granit (Taft-Granit)',fest='fest',quelle=WK),
          dict(was='Dunkler Fleck der North America Wall in der Südostwand, etwa 1500 bis 2000 m',gestein='Diorit',fest='brüchig',quelle='https://peakvisor.com/peak/el-capitan.html')],
 orte=O,routen=R)
json.dump(out,open('/home/claude/mountain-master/recherche/massiv_09/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_EL_CAPITAN.json','w'),ensure_ascii=False,indent=1)
# Pruefung und Kontrollbild
import collections
print(len(R),'Routen',collections.Counter(r['stufe'] for r in R))
img=cv2.imread('karte.png');img=img[150:470,400:1000].copy();img=cv2.resize(img,None,fx=2.4,fy=2.4,interpolation=cv2.INTER_LINEAR)
col=[(255,255,255),(0,255,255),(255,128,0),(0,255,0),(255,0,255),(128,255,255)]
for i,r in enumerate(R):
    zs=[w['z'] for w in r['wegpunkte']]; bad=sum(1 for a,b in zip(zs,zs[1:]) if b<a-40)
    ab=r['abschnitte']; lu=[a for a,b in zip(ab,ab[1:]) if a['bis_z']!=b['von_z']]+[a for a in ab if a['bis_z']<=a['von_z']]
    d=[round(float(np.hypot(*(np.array(ll2ij(a['lat'],a['lon']))-np.array(ll2ij(b['lat'],b['lon']))))*RES)) for a,b in zip(r['wegpunkte'],r['wegpunkte'][1:])]
    print(r['id'][17:][:22].ljust(22),r['stufe'],'z',zs[0],'->',zs[-1],'abst max',max(d),'rueckw',bad,'luecken',len(lu),'ab',ab[0]['von_z'],ab[-1]['bis_z'])
    pts=[((np.array(ll2ij(w['lat'],w['lon']))[::-1]-np.array([400,150]))*2.4).astype(int) for w in r['wegpunkte']]
    for a,b in zip(pts,pts[1:]): cv2.line(img,tuple(int(v) for v in a),tuple(int(v) for v in b),col[i%6],2)
    cv2.putText(img,str(i+1),(int(pts[0][0])-6,int(pts[0][1])+16),0,0.5,(0,0,0),3);cv2.putText(img,str(i+1),(int(pts[0][0])-6,int(pts[0][1])+16),0,0.5,col[i%6],1)
cv2.imwrite('kontrolle.png',img)

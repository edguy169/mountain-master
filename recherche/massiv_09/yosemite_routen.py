"""Schreibt die Recherche für die übrigen Ziele im Yosemite-Tal (Schritt 3) und trägt am El Capitan Abstieg und leichtesten Weg nach.
Fakten (Jahr, Erstbegeher, Grad) stehen in der Tabelle unten mit Quelle. Die Lage der Linien ist geschätzt: je Route ein Punkt oben
(vom Gipfel aus versetzt), die Richtung, in die die Wand schaut, und daraus eine Linie die Wand hinunter. Die Höhen der Wegpunkte
kommen gleich aus dem Höhenmodell (Arbeitsordner ~/mm_arbeit/09), damit kein Wegpunkt neben seiner Höhe liegt.
Aufruf: python3 recherche/massiv_09/yosemite_routen.py"""
import sys,os,json,math,numpy as np
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,os.path.join(H,'..','..','verfahren'))
import bau
M=bau.Massiv(9);res=M.res
MP='https://www.mountainproject.com/area/105833395/half-dome';SP='https://www.summitpost.org/mountain/150378';TC='https://www.thecrag.com/en/climbing/united-states/yosemite-national-park'
import pruefen
DAT=pruefen.Daten(9);DAT.wand(DAT.kopf['wandnetze'][0])
from skimage.graph import route_through_array
_gy,_gx=np.gradient(M.z,res);_st=np.degrees(np.arctan(np.hypot(_gx,_gy)));_mk=np.load(os.path.expanduser('~/mm_arbeit/09/stand.npz'))['maske']
from scipy import ndimage as _ndi
_st3=_ndi.uniform_filter(_st,3)
KOST=(1+(_st/22.)**3+np.where(_mk,400.,0.))[::2,::2]      # Kosten je 8 m: steil ist teuer, ein Wandnetz fast verboten. Höhere Kosten für die Netze geben kilometerlange Umwege, die es in echt nicht gibt
def linie(netz=None,bei=None,z0=None,z1=None,hoch=None,pts=None,n=5,pfad=False,fest=False):
    """Wegpunkte von unten nach oben. Mit netz: die Säule des Wandnetzes, die dem Punkt bei (x,y) am nächsten liegt, von ihrem Fuß (oder z0) bis zu ihrem Kopf (oder z1, oder hoch Meter über dem Fuß).
    Mit pts: eine Linie über das Gelände durch diese Punkte (x,y), die Höhen aus dem Höhenmodell."""
    out=[];linie.abseil=[]
    if netz:
        w=DAT.wand(netz);g=w['g'];vv,uu=np.nonzero(g);u=int(uu[np.argmin(np.hypot(w['X'][g]-bei[0],w['Y'][g]-bei[1]))]);v=np.flatnonzero(g[:,u]);zz=w['h0']+v*w['dh']
        a=zz[0] if z0 is None else max(z0,zz[0]);e=zz[-1] if z1 is None else min(z1,zz[-1])
        if hoch:e=min(e,a+hoch)
        for q in np.linspace(a,e,n):
            k=v[np.argmin(np.abs(zz-q))];lat,lon=M.welt(float(w['X'][k,u]),float(w['Y'][k,u]));out.append(dict(lat=round(lat,6),lon=round(lon,6),z=int(round(w['h0']+k*w['dh'])),genau='geschätzt'))
    else:
        P=np.array(pts,float)
        if pfad:      # Abstieg oder Wanderweg: der bequemste Weg zwischen den Punkten, an den Wandnetzen vorbei und so flach wie möglich
            Q=[]
            for (xa,ya),(xb,yb) in zip(pts,pts[1:]):
                w_,_=route_through_array(KOST,(int(ya/8),int(xa/8)),(int(yb/8),int(xb/8)),fully_connected=True,geometric=True);Q+=[(j*8.+4,i*8.+4) for i,j in w_]
            P=np.array(Q,float);zp=M.zbei(P[:,0],P[:,1]).astype(float);steil=_st3[(P[:,1]/res).astype(int).clip(0,M.ny-1),(P[:,0]/res).astype(int).clip(0,M.nx-1)]>=60;i=0
            while i<len(P):      # Abseilstellen: wo der Weg über Gelände ab 60 Grad führt (Nachtrag 2 zum Auftrag, Abseilen hat nichts mit der Kletterschwierigkeit zu tun)
                if steil[i]:
                    j=i
                    while j+1<len(P) and (steil[j+1] or (j+2<len(P) and steil[j+2])):j+=1
                    a_,b_=max(i-1,0),min(j+1,len(P)-1);lo,hi=float(zp[a_:b_+1].min()),float(zp[a_:b_+1].max())
                    if hi-lo>=10:linie.abseil.append((lo,hi))
                    i=j+1
                else:i+=1
        d=np.r_[0,np.cumsum(np.hypot(*np.diff(P,axis=0).T))]
        for q in (d if fest else np.linspace(0,d[-1],n)):      # fest: die Wegpunkte sind genau die angegebenen Punkte
            x=float(np.interp(q,d,P[:,0]));y=float(np.interp(q,d,P[:,1]));lat,lon=M.welt(x,y);out.append(dict(lat=round(lat,6),lon=round(lon,6),z=int(round(float(M.zbei(np.array([x]),np.array([y]))[0]))),genau='geschätzt'))
    return out,out[0]['z'],out[-1]['z']
# Lage der Linien: Wandnetz (Kürzel aus dem letzten Bau) und ein Punkt (x,y) im Modell, dessen nächste Säule die Linie ist, oder eine Linie über das Gelände
def k(a):return (12412-.707*a,4132+.707*a)      # Half Dome: a Meter vom Gipfel die Kante entlang nach Südwesten
GEO={'ROUTE_HALF_DOME_REGULAR_NORTHWEST_FACE':dict(netz='a002',bei=k(30)),'ATTEMPT_HALF_DOME_1954_062':dict(netz='a002',bei=k(20),hoch=56,n=3),'ROUTE_HALF_DOME_DIRECT_NORTHWEST_FACE':dict(netz='a002',bei=k(110)),
 'ROUTE_HALF_DOME_TIS_SA_ACK':dict(netz='a002',bei=k(180)),'ROUTE_HALF_DOME_ZENITH':dict(netz='a002',bei=k(250)),'ROUTE_HALF_DOME_BIG_CHILL':dict(netz='a002',bei=k(320)),'ROUTE_HALF_DOME_BUSHIDO':dict(netz='a002',bei=k(390)),'ROUTE_HALF_DOME_JET_STREAM':dict(netz='a002',bei=k(450)),
 'ROUTE_HALF_DOME_GROWING_UP':dict(netz='a006',bei=(12221,4656)),'ROUTE_HALF_DOME_SOUTHERN_BELLE':dict(netz='a006',bei=(12374,4527)),'ROUTE_HALF_DOME_KARMA':dict(netz='a006',bei=(12527,4398)),
 'ROUTE_HALF_DOME_SOUTHWEST_FACE':dict(pts=[(11800,4680),(12180,4405),(12430,4155)]),'ROUTE_HALF_DOME_SNAKE_DIKE':dict(pts=[(11860,4710),(12205,4425),(12430,4155)]),'ROUTE_HALF_DOME_BLONDIKE':dict(pts=[(11982,4746),(12235,4445),(12430,4155)]),'ROUTE_HALF_DOME_AUTOBAHN':dict(pts=[(12116,4766),(12290,4465),(12430,4155)]),
 'MM_NEU_HALF_DOME_CABLE_ROUTE':dict(pts=[(13000,3900),(12620,4040),(12435,4140)],pfad=True),
 'ROUTE_MIDDLE_CATHEDRAL_ROCK_EAST_BUTTRESS':dict(netz='a005',bei=(3456,7054),hoch=340),'ROUTE_MIDDLE_CATHEDRAL_ROCK_CENTRAL_PILLAR_OF_FRENZY':dict(netz='a005',bei=(3395,7031),hoch=150,n=4),'ROUTE_MIDDLE_CATHEDRAL_ROCK_STONERS_HIGHWAY':dict(netz='a005',bei=(3335,7038),hoch=300),
 'ROUTE_MIDDLE_CATHEDRAL_ROCK_PARADISE_LOST':dict(netz='a005',bei=(3216,7055),hoch=210),'ROUTE_MIDDLE_CATHEDRAL_ROCK_DIRECT_NORTH_BUTTRESS':dict(netz='a005',bei=(3130,7100)),'ROUTE_MIDDLE_CATHEDRAL_ROCK_NORTH_FACE':dict(netz='a005',bei=(2977,7162)),
 'MM_NEU_MIDDLE_CATHEDRAL_KAT_WALK':dict(pts=[(3760,6980),(3200,7366)],pfad=True),
 'ROUTE_WASHINGTON_COLUMN_SOUTH_FACE':dict(netz='a014',bei=(9960,3877)),'ROUTE_WASHINGTON_COLUMN_TEN_DAYS_AFTER':dict(netz='a014',bei=(10035,3850)),'ROUTE_WASHINGTON_COLUMN_PROW':dict(netz='a014',bei=(10085,3790)),'ROUTE_WASHINGTON_COLUMN_ASTROMAN':dict(netz='a014',bei=(10150,3735)),
 'MM_NEU_WASHINGTON_COLUMN_NORTH_DOME_GULLY':dict(pts=[(10650,3950),(10048,3806)],pfad=True),
 'ROUTE_LOST_ARROW_SPIRE_LOST_ARROW_CHIMNEY':dict(netz='a009',bei=(7100,2835),z1=2036),'ROUTE_LOST_ARROW_SPIRE_LOST_ARROW_SPIRE_TIP_DIRECT_TYROLEAN_ROUTE':dict(netz='a009',bei=(7100,2835),z0=2070,n=3),'ROUTE_LOST_ARROW_SPIRE_LOST_ARROW_DIRECT':dict(netz='a009',bei=(7125,2840)),
 'MM_NEU_LOST_ARROW_SEILQUERGANG':dict(pts=[(7100,2830),(7100,2795),(7100,2760)],n=3),
 'ROUTE_MOUNT_WATKINS_SOUTH_FACE':dict(netz='a004',bei=(13625,1444)),'ROUTE_MOUNT_WATKINS_BOB_LOCKE_MEMORIAL_BUTTRESS':dict(netz='a004',bei=(13825,1294)),'ROUTE_MOUNT_WATKINS_NORTHWEST_FACE':dict(netz='a004',bei=(13425,1594)),
 'MM_NEU_MOUNT_WATKINS_NORDRUECKEN':dict(pts=[(13000,300),(13936,36)],pfad=True),
 'ROUTE_SENTINEL_ROCK_STECKSALATH':dict(netz='a019',bei=(6960,5850),z0=1640),'ROUTE_SENTINEL_ROCK_CHOUINARDHERBERT':dict(netz='a019',bei=(7050,5830),z0=1640),'ROUTE_SENTINEL_ROCK_WEST_FACE':dict(netz='a040',bei=(6882,5945)),
 'MM_NEU_SENTINEL_ROCK_ABSTIEGSRINNE':dict(pts=[(7350,5600),(6972,5912)],pfad=True),
 'ROUTE_LEANING_TOWER_WEST_FACE':dict(netz='a167',bei=(2228,7666)),'ROUTE_LEANING_TOWER_ROULETTE':dict(netz='a167',bei=(2228,7705)),'ROUTE_LEANING_TOWER_JESUS_BUILT_MY_HOT_ROD':dict(netz='a167',bei=(2228,7625)),
 'MM_NEU_LEANING_TOWER_ABSTIEG':dict(pts=[(2420,7500),(2245,7690)],pfad=True),
 'MM_NEU_EL_CAPITAN_EAST_LEDGES':dict(pts=[(4400,5850),(4000,5380)],pfad=True),'MM_NEU_EL_CAPITAN_WANDERWEG':dict(pts=[(3168,4300),(3168,5184)],pfad=True)}
# Half Dome, Südwestseite: in OpenStreetMap steht der Pfad, auf dem man vom Ende der Kletterei über die Platten zum Gipfel geht. Er beginnt auf 2.424 m, dort endet der Snake Dike.
# Die Kletterteile der vier Plattenrouten liegen in der Falllinie darunter (50 bis 75 Grad steil), danach folgen alle diesem Pfad. Auch die Stahlseile stehen in OpenStreetMap.
PF=[(11932,4728),(12070,4636),(12101,4587),(12152,4563),(12186,4531),(12221,4446),(12284,4373),(12329,4344),(12371,4279),(12403,4150)]
GEO.update({'ROUTE_HALF_DOME_SNAKE_DIKE':dict(pts=[(11877,4901),(11871,4839),(11902,4784)]+PF,fest=True),'ROUTE_HALF_DOME_SOUTHWEST_FACE':dict(pts=[(11838,4910),(11850,4800),(11880,4690)]+PF,fest=True),
 'ROUTE_HALF_DOME_BLONDIKE':dict(pts=[(11965,4900),(11955,4800),(12000,4690)]+PF[1:],fest=True),'ROUTE_HALF_DOME_AUTOBAHN':dict(pts=[(12100,4860),(12100,4750),(12100,4680)]+PF[2:],fest=True),
 'MM_NEU_HALF_DOME_CABLE_ROUTE':dict(pts=[(13000,3900),(12850,3990),(12697,4072),(12648,4093),(12607,4114),(12564,4132),(12522,4151),(12436,4185),(12403,4150)],fest=True)})
AB={'ROUTE_HALF_DOME_SNAKE_DIKE':[('Platten zum Dike',2240,'Platte',5,0),('Der Dike',2424,'Platte',4,0),('Gipfelplatten',1.,'Leichter Fels',2,0)],
 'ROUTE_HALF_DOME_SOUTHWEST_FACE':[('Platten und Risse',2290,'Riss',6,1),('Steile Platten',2410,'Platte',7,2),('Gipfelplatten',1.,'Leichter Fels',2,0)],
 'ROUTE_HALF_DOME_BLONDIKE':[('Platten',2300,'Platte',6,3),('Dike und Platten',2475,'Platte',7,4),('Gipfelplatten',1.,'Leichter Fels',2,0)],
 'ROUTE_HALF_DOME_AUTOBAHN':[('Platten',2300,'Platte',6,3),('Schwere Platten',2500,'Platte',8,4),('Ausstieg über die Platten',1.,'Leichter Fels',2,0)],
 'MM_NEU_HALF_DOME_CABLE_ROUTE':[('Stufen am Subdome',2562,'Leichter Fels',1,0),('Platte mit den Stahlseilen',1.,'Platte',2,0)],
 'MM_NEU_EL_CAPITAN_EAST_LEDGES':[('Zustieg durch den Wald',.3,'Weg und Geröll',1,0),('Bänder und Rinnen',1.,'Leichter Fels',2,0)],
 'MM_NEU_MIDDLE_CATHEDRAL_KAT_WALK':[('Rinne',.6,'Rinne',2,0),('Bänder des Kat Walk',1.,'Leichter Fels',2,0)]}
_pf=' Der obere Teil folgt dem Pfad über die Platten zum Gipfel, wie er in OpenStreetMap steht. Der Kletterteil liegt in der Falllinie darunter, seine genaue Lage ist geschätzt.'
OFFEN={'ROUTE_HALF_DOME_SNAKE_DIKE':' Das Ende der Kletterei auf 2.424 m ist der Anfang des Pfads in OpenStreetMap.'+_pf,'ROUTE_HALF_DOME_SOUTHWEST_FACE':_pf,'ROUTE_HALF_DOME_BLONDIKE':_pf,'ROUTE_HALF_DOME_AUTOBAHN':_pf,
 'MM_NEU_HALF_DOME_CABLE_ROUTE':' Die Lage der Stahlseile stammt aus OpenStreetMap.','MM_NEU_EL_CAPITAN_EAST_LEDGES':' Die schwerste Stelle (3) setzt das Programm auf das steilste Kletterfeld des Wegs.','MM_NEU_MIDDLE_CATHEDRAL_KAT_WALK':' Die schwerste Stelle (3) setzt das Programm auf das steilste Kletterfeld des Wegs.'}
def route(id,name,jahr,wer,grad,uiaa,wert,art_l,wichtig,stufe,rang,frei,geo,abschn,quellen,offen,art='ROUTE',gel=False,punkte=('Einstieg','unteres Drittel','Wandmitte','oberes Drittel','Ausstieg')):
    g_=dict(GEO[id]);gel=gel or 'pts' in g_;abschn=AB.get(id,abschn);offen=offen+OFFEN.get(id,'')
    if g_.get('pfad'):g_['n']=14
    wp,zu,zo=linie(**g_)
    for i,p in enumerate(wp):p['name']=punkte[i] if len(punkte)==len(wp) else ('Beginn' if i==0 else 'Ende' if i==len(wp)-1 else 'Punkt %d'%i)
    if zo<zu+20:zu,zo=min(p['z'] for p in wp),max(p['z'] for p in wp)
    ab=[];z0=zu
    for nm,f,bs,fe,hk in abschn:
        z1=int(round(f if f>10 else zu+f*(zo-zu)));ab.append(dict(name=nm,von_z=z0,bis_z=z1,baustein=bs,fels=fe,eis=0,griffe=0,haken=hk if fe>=6 else 0,fest='fest',markant=fe==wert and fe>=6,gefahr=None,quelle=quellen[0] if quellen else None));z0=z1
    if linie.abseil:      # Abseilstellen als eigene Abschnitte dazwischensetzen
        R=[];
        for lo,hi in sorted(linie.abseil):
            lo,hi=max(int(lo)-3,zu),min(int(hi)+3,zo)
            if R and lo<=R[-1][1]:R[-1]=(R[-1][0],max(R[-1][1],hi))
            elif hi>lo:R.append((lo,hi))
        gr=sorted({zu,zo}|{a['von_z'] for a in ab}|{a['bis_z'] for a in ab}|{v for q in R for v in q});neu=[]
        for a_,b_ in zip(gr,gr[1:]):
            m_=(a_+b_)/2;ist=any(lo<=m_<=hi for lo,hi in R)
            if ist:
                if neu and neu[-1].get('abseilen'):neu[-1]['bis_z']=b_;neu[-1]['hoehe_m']=b_-neu[-1]['von_z']
                else:neu.append(dict(name='Abseilstelle',von_z=a_,bis_z=b_,baustein='Steile Wand',fels=0,eis=0,griffe=0,haken=0,fest='fest',markant=False,gefahr=None,quelle=None,abseilen=True,hoehe_m=b_-a_))
            else:
                q=next((x for x in ab if x['von_z']<=m_<=x['bis_z']),ab[-1]);neu.append(dict(q,von_z=a_,bis_z=b_))
        ab=neu;offen+=' Abseilstellen stehen dort, wo der Weg im Höhenmodell über Gelände ab 60 Grad führt. Die Felder behalten dort ihre eigene Schwierigkeit, im Aufstieg muss man sie klettern.'
    r=dict(id=id,name=name,art=art,wichtig=wichtig,jahr=jahr,erstbegeher=wer,rang_bis_1962=rang,frei_bis_1962=frei,grad_original=grad,grad_uiaa=uiaa,wert_fels=wert,wert_eis=0,mixed=None,linie_art=art_l,wegpunkte=wp,abschnitte=ab,stufe=stufe,quellen=quellen,
        offen='Lage der Linie geschätzt, die Höhen der Wegpunkte stammen aus dem Höhenmodell. Abschnitte nach Dritteln geschätzt, haken aus dem technischen Grad. '+offen)
    if gel:r['verlauf']='gelaende'
    return r
def rim(S,a,b):      # Punkt am Wandrand: vom Gipfel a Meter quer zur Blickrichtung (nach rechts, wenn man aus der Wand herausschaut)
    return (S[0]+a*math.cos(math.radians(b)),S[1]+a*math.sin(math.radians(b)))
W3=lambda w,h=2,u='Riss',m='Steile Wand',o='Riss':[('Unterer Teil',.33,u,max(w-2,5) if w>=7 else w,1 if u in('Riss','Verschneidung','Kamin') else h),('Mittlerer Teil',.7,m,w,h),('Oberer Teil',1.,o,max(w-1,5) if w>=7 else w,min(h,2) if o in('Riss','Verschneidung') else h)]
Z={}
def ziel(oid,name,hoehe,S,routen,orte=()):
    lat,lon=M.welt(*S);Z[oid]=dict(ziel=oid,name=name,hoehe=hoehe,lat=round(lat,5),lon=round(lon,5),gestein=[dict(was='ganze Wand',gestein='Granit',fest='fest',quelle=None)],orte=list(orte),routen=routen)
P='OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_'
# ---------------- Half Dome ----------------
S=(12412.,4132.);nw=lambda *a,**k:None      # a Meter nach Südwesten entlang der Kante
A4='Technische Route, der freie Grad ist nicht bekannt, als Wert zählt A3 und mehr gleich 8.'
hd=[route('ROUTE_HALF_DOME_REGULAR_NORTHWEST_FACE','Regular Northwest Face',1957,'Royal Robbins, Mike Sherrick, Jerry Gallwas','VI 5.9 C1, frei 5.12 (23 Seillängen, rund 670 m)','frei IX-, sonst VI und A1',8,'wand','A','B',4,False,nw(40),
   [('Risse im linken, gegliederten Wandteil',.4,'Riss',6,1),('Robbins Traverse und Kamine',.7,'Kamin',6,1),('Zickzack-Risse und Thank God Ledge',1.,'Riss',8,2)],['https://en.wikipedia.org/wiki/Regular_Northwest_Face_of_Half_Dome','https://www.mountainproject.com/route/105912416/regular-northwest-face-of-half-dome-rnwf'],'Erste Route des Grads VI in den USA. Rang bis 1962 aus allgemein bekanntem Wissen (fünf Tage in einem Zug).'),
 route('ATTEMPT_HALF_DOME_1954_062','Versuch 1954 in der Nordwestwand',1954,None,'Versuch, Umkehr nach rund 55 m','VI und A1',6,'wand','B','C',None,None,nw(30,f1=.09,n=3),[('Erste Risse',1.,'Riss',6,1)],['https://en.wikipedia.org/wiki/Regular_Northwest_Face_of_Half_Dome'],'Wer 1954 dabei war, steht in der gelesenen Quelle nicht. Höchster Punkt rund 175 Fuß.',art='ATTEMPT',punkte=('Einstieg','Mitte','höchster Punkt')),
 route('ROUTE_HALF_DOME_DIRECT_NORTHWEST_FACE','Direct Northwest Face',1963,'Royal Robbins, Dick McCracken','VI 5.9 A5 (Erstbegehung), heute 5.10 A3+, frei 5.13c/d (Skinner, Piana 1993)','frei X, sonst VI+ und A3',8,'wand','A','B',None,None,nw(110),W3(8,2,'Riss','Steile Wand','Verschneidung'),['https://www.mountainproject.com/route/127036236/northwest-face-direct',SP],'Erstbegehung im Juni 1963, also nach Spielbeginn.'),
 route('ROUTE_HALF_DOME_TIS_SA_ACK','Tis-sa-ack',1969,'Royal Robbins, Don Peterson','VI 5.9 A4 (22 Seillängen, rund 550 m)','VI und A4',8,'wand','A','B',None,None,nw(180),W3(8,3,'Riss','Steile Wand','Riss'),['https://en.wikipedia.org/wiki/Half_Dome',TC],A4),
 route('ROUTE_HALF_DOME_ZENITH','Zenith',1978,'Jim Bridwell, Kim Schmitz','VI 5.9 A4 (21 Seillängen)','VI und A4',8,'wand','A','B',None,None,nw(250),W3(8,3,'Riss','Steile Wand','Dach und Überhang'),[TC,'https://www.planetmountain.com/en/news/climbing/help-jim-bridwell.html'],A4+' Führt oben durch das Dach des Visor.'),
 route('ROUTE_HALF_DOME_BIG_CHILL','Big Chill',1987,'Jim Bridwell, Peter Mayfield, Sean Plunkett, Steve Bosque','VI 5.9 A4','VI und A4',8,'wand','A','B',None,None,nw(320),W3(8,3),[SP,'https://en.wikipedia.org/wiki/Half_Dome'],A4),
 route('ROUTE_HALF_DOME_BUSHIDO','Bushido',1977,'Jim Bridwell, Dale Bard','VI 5.9 A4','VI und A4',8,'wand','A','B',None,None,nw(390),W3(8,3),[TC,'https://www.planetmountain.com/en/news/climbing/help-jim-bridwell.html'],A4+' Liegt im rechten Wandteil an der Bushido-Rinne.'),
 route('ROUTE_HALF_DOME_JET_STREAM','Jet Stream',1989,'Sean Plunkett, Bill Russell','VI 5.9 A4','VI und A4',8,'wand','A','B',None,None,nw(450),W3(8,3),[SP,'https://publications.americanalpineclub.org/articles/12200017600'],A4+' Ganz rechts in der Nordwestwand.'),
 route('ROUTE_HALF_DOME_SOUTHWEST_FACE','Southwest Face',1946,'John Salathé, Anton Nelson','5.10 frei (7 Seillängen), Erstbegehung mit Haken','VII-',7,'wand','A','B',4,False,dict(top=S,b=250,lauf=450),[('Platten und Risse',.5,'Riss',6,1),('Steile Platten',1.,'Platte',7,2)],['https://www.mountainproject.com/route/106186913/the-southwest-face'],'Rang bis 1962 aus allgemein bekanntem Wissen.'),
 route('ROUTE_HALF_DOME_SNAKE_DIKE','Snake Dike',1965,'Eric Beck, Jim Bridwell, Chris Fredericks','5.7 R (8 Seillängen), danach lange Platten zum Gipfel','V+',5,'flanke','A','B',None,None,dict(top=S,b=225,lauf=560),[('Platten zum Dike',.25,'Platte',5,0),('Der Dike',.6,'Platte',4,0),('Gipfelplatten',1.,'Leichter Fels',2,0)],['https://www.mountainproject.com/route/105836362/snake-dike'],''),
 route('ROUTE_HALF_DOME_AUTOBAHN','Autobahn',1985,'Charles Cole, Rusty Reno, John Middendorf','5.11+ R','VIII',8,'wand','A','B',None,None,dict(top=S,b=205,lauf=520),[('Platten',.4,'Platte',6,3),('Schwere Platten',.8,'Platte',8,4),('Ausstieg',1.,'Leichter Fels',3,0)],['https://www.mountainproject.com/route/105939157/autobahn',SP],''),
 route('ROUTE_HALF_DOME_BLONDIKE','Blond Ike',2008,None,'Grad nicht belegt, geschätzt 5.10 R','VII (geschätzt)',7,'flanke','A','C',None,None,dict(top=S,b=215,lauf=540),[('Platten',.4,'Platte',6,3),('Dike und Platten',.8,'Platte',7,4),('Gipfelplatten',1.,'Leichter Fels',2,0)],[MP],'Erstbegeher und Grad standen in keiner gelesenen Quelle, beides ist geschätzt.'),
 route('ROUTE_HALF_DOME_SOUTHERN_BELLE','Southern Belle',1987,'Dave Schultz, Walt Shipley (frei 1988 Schultz, Scott Cosgrove)','V 5.12d R/X','IX+',8,'wand','A','B',None,None,dict(top=S,b=170),[('Risse im unteren Teil',.35,'Riss',7,1),('Glatte Platten mit weiten Hakenabständen',.85,'Platte',8,4),('Ausstieg',1.,'Platte',6,3)],[MP,'https://publications.americanalpineclub.org/articles/12200810400/Growing-Up-On-the-South-Face-of-Half-Dome-Yosemite'],'Erstbegeher aus allgemein bekanntem Wissen.'),
 route('ROUTE_HALF_DOME_KARMA','Karma',1986,'Dave Schultz, Ken Yager, Jim Campbell','V 5.11d A0 R/X','VIII+',8,'wand','A','B',None,None,dict(top=S,b=155),[('Unterer Teil',.4,'Platte',7,3),('Der große Dike',.85,'Platte',8,4),('Ausstieg',1.,'Platte',6,3)],['https://publications.americanalpineclub.org/articles/13201216723'],'Erstbegeher aus allgemein bekanntem Wissen.'),
 route('ROUTE_HALF_DOME_GROWING_UP','Growing Up',2007,'Sean Jones, Doug Robinson','VI 5.13a A0 (21 Seillängen)','X-',8,'wand','A','B',None,None,dict(top=S,b=185),[('Verschneidungen im unteren Teil',.45,'Verschneidung',7,2),('Platten im oberen Teil',1.,'Platte',8,4)],['https://publications.americanalpineclub.org/articles/12200810400/Growing-Up-On-the-South-Face-of-Half-Dome-Yosemite'],''),
 route('MM_NEU_HALF_DOME_CABLE_ROUTE','Weg mit den Stahlseilen (Cable Route)',1875,'George Anderson','Wanderweg mit Stahlseilen über eine Platte von rund 45 Grad, ohne Seile etwa 5.4','II',2,'flanke','A','B',5,None,dict(top=S,b=72,lauf=620),[('Stufen am Subdome',.55,'Leichter Fels',1,0),('Platte mit den Stahlseilen',1.,'Platte',2,0)],['https://en.wikipedia.org/wiki/Half_Dome'],'Leichteste Route und üblicher Abstieg. Anderson stieg 1875 allein mit selbst gesetzten Ösen auf, die Stahlseile gibt es seit 1919. Steht nicht in daten/routen.json.',gel=True,punkte=('Unter dem Subdome','Subdome','Sattel','Seile','Gipfel'))]
ziel(P+'HALF_DOME','Half Dome',2694,S,hd,[dict(art='markant',name='Stahlseile am Half Dome',lat=M.welt(S[0]+150,S[1]-40)[0],lon=M.welt(S[0]+150,S[1]-40)[1],z=2620,genau='geschätzt',baujahr=1919,lager=None,quelle='https://en.wikipedia.org/wiki/Half_Dome')])
# ---------------- Middle Cathedral Rock ----------------
S=(3200.,7364.);mc=lambda *a,**k:None
ziel(P+'MIDDLE_CATHEDRAL_ROCK','Middle Cathedral Rock',2026,S,[
 route('ROUTE_MIDDLE_CATHEDRAL_ROCK_EAST_BUTTRESS','East Buttress',1954,'Warren Harding, Jack Davis, Bob Swift','IV 5.10c oder 5.9 A0 (11 Seillängen)','VII',7,'pfeiler','A','B',4,False,mc(350,35,f1=.8),[('Risse am Pfeilerfuß',.4,'Riss',6,1),('Bohrhakenleiter oder schwere Platte',.5,'Platte',7,4),('Risse und Verschneidungen',1.,'Verschneidung',6,1)],['https://summitpost.org/east-buttress-middle-cathedral-rock/198534','https://publications.americanalpineclub.org/articles/12196541701'],'Erstbegeher und Rang aus allgemein bekanntem Wissen. Endet am Kat Walk unter dem Gipfel.'),
 route('ROUTE_MIDDLE_CATHEDRAL_ROCK_CENTRAL_PILLAR_OF_FRENZY','Central Pillar of Frenzy',1973,'Jim Bridwell, Roger Breedlove, Ed Barry','5.9 (5 Seillängen), danach wird abgeseilt','VI',6,'pfeiler','A','B',None,None,mc(220,30,f1=.3,n=4),[('Risse am Pfeiler',1.,'Riss',6,1)],['https://www.mountainproject.com/route/105862930/central-pillar-of-frenzy'],'Erstbegeher aus allgemein bekanntem Wissen.',punkte=('Einstieg','zweite Länge','vierte Länge','Abseilstelle')),
 route('ROUTE_MIDDLE_CATHEDRAL_ROCK_STONERS_HIGHWAY',"Stoner's Highway",1973,'Kevin Worrall, John Long, George Meyers','5.10c R (rund 10 Seillängen)','VII',7,'wand','A','B',None,None,mc(170,28,f1=.6),[('Platten',.5,'Platte',6,3),('Schwere Platten',1.,'Platte',7,4)],['https://www.edhartouni.net/middle-cathedral-commentary.html'],'Erstbegeher aus allgemein bekanntem Wissen.'),
 route('ROUTE_MIDDLE_CATHEDRAL_ROCK_PARADISE_LOST','Paradise Lost',1972,'Ray Jardine','5.10a PG13 (7 Seillängen)','VI+',6,'wand','A','B',None,None,mc(60,15,f1=.4),[('Platten und Risse',1.,'Riss',6,1)],['https://www.mountainproject.com/route/108134044/paradise-lost'],'Der Partner von Jardine stand in keiner gelesenen Quelle.'),
 route('ROUTE_MIDDLE_CATHEDRAL_ROCK_DIRECT_NORTH_BUTTRESS','Direct North Buttress',1962,'Yvon Chouinard, Steve Roper','V 5.10b (17 Seillängen, rund 515 m), frei 1965 (Sacherer, Beck)','VII-',7,'pfeiler','A','A',4,False,mc(0,10),[('Platten und Risse am Pfeilerfuß',.3,'Riss',7,2),('Pfeiler',.7,'Riss',6,1),('Kamine zum Ausstieg',1.,'Kamin',6,1)],['https://www.mountainproject.com/route/105874557/direct-north-buttress-dnb','https://publications.americanalpineclub.org/articles/12196347703'],'Die alte Liste nennt 1961, die Quellen Juni 1962.'),
 route('ROUTE_MIDDLE_CATHEDRAL_ROCK_NORTH_FACE','North Face',1959,'Bob Kamps, Chuck Pratt, Steve Roper','V, Erstbegehung mit Haken in zweieinhalb Tagen, Grad nicht belegt','VI und A3 (geschätzt)',8,'wand','A','B',4,False,mc(-150,350),W3(8,2),['https://publications.americanalpineclub.org/articles/12196012402'],'Der Grad stand nicht in der gelesenen Quelle, als Wert zählt A3 gleich 8 (geschätzt).'),
 route('MM_NEU_MIDDLE_CATHEDRAL_KAT_WALK','Kat Walk und Rinne zum Higher Cathedral Rock',None,None,'Kletterei im 4. Grad der amerikanischen Skala, Bänder und eine Rinne','III',3,'rinne','A','C',None,None,mc(60,95,lauf=520),[('Rinne',.6,'Rinne',2,0),('Bänder des Kat Walk',1.,'Leichter Fels',3,0)],['https://summitpost.org/cathedral-rocks-spires/climbers-log/151611/d-5754'],'Leichteste Route und üblicher Abstieg, Verlauf und Grad geschätzt. Steht nicht in daten/routen.json.',gel=True)])
# ---------------- Washington Column ----------------
S=(10048.,3800.)
ziel(P+'WASHINGTON_COLUMN','Washington Column',1800,S,[
 route('ROUTE_WASHINGTON_COLUMN_SOUTH_FACE','South Face',1964,'Layton Kor, Chris Fredericks','V 5.8 C1 (Erstbegehung F9 A3, rund 370 m)','VI- und A1',6,'wand','A','A',None,None,dict(top=(S[0]-60,S[1]),b=180),[('Risse zum Dinner Ledge',.3,'Riss',6,1),('Kor Roof',.4,'Dach und Überhang',6,1),('Risse und Kamin zum Ausstieg',1.,'Riss',6,1)],['https://publications.americanalpineclub.org/articles/12196532900/South-Face-of-Washington-Column'],'Technische Route, als Wert zählt A1 gleich 6.'),
 route('ROUTE_WASHINGTON_COLUMN_ASTROMAN','Astroman (East Face)',1959,'Warren Harding, Glen Denny, Chuck Pratt','V 5.11c frei (Bachar, Kauk, Long 1975), Erstbegehung technisch','VIII-',8,'wand','A','B',3,False,dict(top=(S[0],S[1]-60),b=95),[('Risse und Boulder-Länge',.3,'Riss',8,1),('Enduro Corner und Harding Slot',.65,'Verschneidung',8,1),('Changing Corners und Ausstieg',1.,'Riss',8,2)],['https://www.yosemiteclimbing.org/weekly-newsletter/edition29','https://www.mountainproject.com/route/105845493/astroman'],'Rang bis 1962 aus allgemein bekanntem Wissen (mehrere Anläufe mit Fixseilen).'),
 route('ROUTE_WASHINGTON_COLUMN_PROW','The Prow',1969,'Royal Robbins, Glen Denny','V 5.6 C2 (12 Seillängen, rund 370 m)','V und A2',7,'pfeiler','A','B',None,None,dict(top=S,b=135),W3(7,2,'Riss','Steile Wand','Riss'),['https://publications.americanalpineclub.org/articles/12197012403/North-America-United-States-California-Yosemite-The-Prow-Washington-Column'],'Technische Route, als Wert zählt A2 gleich 7.'),
 route('ROUTE_WASHINGTON_COLUMN_TEN_DAYS_AFTER','Ten Days After',1987,'John Barbella, Eric Brand','VI 5.8 A2 (13 Seillängen, rund 340 m)','VI- und A2',7,'wand','A','B',None,None,dict(top=(S[0]-20,S[1]),b=155),W3(7,2),['https://bigwalladventures.se/ten-days-after/',TC],'Technische Route, als Wert zählt A2 gleich 7.'),
 route('MM_NEU_WASHINGTON_COLUMN_NORTH_DOME_GULLY','North Dome Gully',None,None,'Abstieg über Bänder und eine Rinne, 3. Grad der amerikanischen Skala','II',2,'rinne','A','C',None,None,dict(top=S,b=60,lauf=700),[('Rinne',.6,'Rinne',2,0),('Bänder zum Gipfel',1.,'Leichter Fels',2,0)],['https://www.summitpost.org/mountain/151630'],'Leichteste Route und üblicher Abstieg, Verlauf geschätzt. Steht nicht in daten/routen.json.',gel=True)])
# ---------------- Lost Arrow Spire ----------------
S=(7100.,2835.)
ziel(P+'LOST_ARROW_SPIRE','Lost Arrow Spire',2114,S,[
 route('ROUTE_LOST_ARROW_SPIRE_LOST_ARROW_CHIMNEY','Lost Arrow Chimney',1947,'John Salathé, Anton Nelson','V 5.10a frei (Pratt, Sacherer 1964), Erstbegehung 5.5 A3 in fünfeinhalb Tagen','VI+',6,'rinne','A','A',4,False,dict(top=(S[0]-15,S[1]),b=180),[('Kamine im unteren Teil',.55,'Kamin',6,1),('Enger Kamin und Risse zur Scharte',1.,'Kamin',6,2)],['https://publications.americanalpineclub.org/articles/12200202400/1947-The-Lost-Arrow','https://www.mountainproject.com/route/107871190/lost-arrow-chimney'],'Die alte Liste nennt 1954, das war die zweite Begehung. Eingetragen ist der Kamin bis unter die Scharte, die Spitze steht als eigene Route.'),
 route('ROUTE_LOST_ARROW_SPIRE_LOST_ARROW_SPIRE_TIP_DIRECT_TYROLEAN_ROUTE','Lost Arrow Spire Tip',1946,'Fritz Lippmann, Jack Arnold, Anton Nelson, Robin Hansen','5.7 C2 oder frei 5.12b (2 Seillängen ab der Scharte), Rückweg als Seilquergang zum Rand','frei IX, sonst V+ und A2',7,'pfeiler','A','A',4,False,dict(top=S,b=180,f0=.88,n=3),[('Spitze ab der Scharte',1.,'Steile Wand',7,2)],['https://www.mountainproject.com/route/105912192/lost-arrow-tip','https://en.wikipedia.org/wiki/Lost_Arrow_Spire'],'1946 über ein geworfenes Seil vom Rand aus erreicht. Leichteste Route auf die Spitze. Technische Route, als Wert zählt A2 gleich 7. Rang bis 1962 aus allgemein bekanntem Wissen.',punkte=('Scharte','Salathé Ledge','Spitze')),
 route('ROUTE_LOST_ARROW_SPIRE_LOST_ARROW_DIRECT','Lost Arrow Direct',1968,'Pat Callis, Warren Harding','V 5.8 A3, frei bis 5.11 (16 Seillängen, rund 425 m)','VI- und A3',8,'wand','B','B',None,None,dict(top=(S[0]+15,S[1]),b=180),W3(8,2),['https://www.mountainproject.com/route/107313025/lost-arrow-spire-direct'],'Die alte Liste nennt 1947, die Quelle den 21. Juni 1968. Technische Route, als Wert zählt A3 gleich 8.'),
 route('MM_NEU_LOST_ARROW_SEILQUERGANG','Seilquergang von der Spitze zum Rand',1946,None,'Abstieg am gespannten Seil zum Talrand','I',1,'flanke','A','C',None,None,dict(top=(S[0],S[1]-60),b=180,lauf=60,n=3),[('Seilquergang',1.,'Quergang',1,0)],['https://en.wikipedia.org/wiki/Lost_Arrow_Spire'],'Üblicher Abstieg. Steht nicht in daten/routen.json.',gel=True,punkte=('Spitze','Mitte','Talrand'))])
# ---------------- Mount Watkins ----------------
S=(13936.,36.)
ziel(P+'MOUNT_WATKINS','Mount Watkins',2590,S,[
 route('ROUTE_MOUNT_WATKINS_SOUTH_FACE','South Face',1964,'Warren Harding, Chuck Pratt, Yvon Chouinard','VI 5.9 mit Haken (Erstbegehung im Juli 1964), heute frei 5.13','frei X-, sonst VI und A2',8,'wand','A','B',None,None,dict(top=S,b=170),W3(8,2,'Riss','Steile Wand','Verschneidung'),['https://publications.americanalpineclub.org/articles/12196533900/The-South-Face-of-Mount-Watkins'],'Der freie Grad aus allgemein bekanntem Wissen.'),
 route('ROUTE_MOUNT_WATKINS_BOB_LOCKE_MEMORIAL_BUTTRESS','Bob Locke Memorial Buttress',1978,'Jim Bridwell und Gefährten','VI 5.11 A4 (geschätzt)','VIII und A4',8,'pfeiler','B','C',None,None,dict(top=(S[0]-250,S[1]),b=200),W3(8,3),['https://www.bergfieber.de/berge/bergsteiger/bios/bridwell.htm'],'Grad und Gefährten standen in keiner gelesenen Quelle, der Grad ist geschätzt.'),
 route('ROUTE_MOUNT_WATKINS_NORTHWEST_FACE','Northwest Face',1975,None,'Grad nicht belegt, geschätzt VI 5.9 A3','VI und A3 (geschätzt)',8,'wand','C','C',None,None,dict(top=(S[0]-150,S[1]-100),b=300),W3(8,2),[],'Erstbegeher, Jahr und Grad stammen nur aus der alten Liste und sind nicht belegt. Die Nordwestseite des Bergs liegt außerhalb des Modells, die Linie steht deshalb am linken Rand der großen Wand über dem Tenaya Canyon.'),
 route('MM_NEU_MOUNT_WATKINS_NORDRUECKEN','Rücken von Norden',None,None,'Wandern ohne Weg über den flachen Rücken','I',1,'grat','A','C',None,None,dict(top=S,b=20,lauf=900),[('Rücken',1.,'Leichter Fels',1,0)],[],'Leichteste Route und üblicher Abstieg, Verlauf geschätzt. Steht nicht in daten/routen.json.',gel=True)])
# ---------------- Sentinel Rock ----------------
S=(6972.,5908.)
ziel(P+'SENTINEL_ROCK','Sentinel Rock',2145,S,[
 route('ROUTE_SENTINEL_ROCK_STECKSALATH','Steck-Salathé',1950,'Allen Steck, John Salathé','V 5.10b frei, Erstbegehung mit Haken in fünf Tagen','VII-',7,'wand','A','A',4,False,dict(top=S,b=350),[('Risse zum Flying Buttress',.4,'Riss',6,1),('Wilson Overhang und Kamine',.75,'Kamin',7,1),('The Narrows und Ausstieg',1.,'Kamin',6,1)],['https://publications.americanalpineclub.org/articles/12195116800'],'Der freie Grad und der Rang bis 1962 aus allgemein bekanntem Wissen.'),
 route('ROUTE_SENTINEL_ROCK_CHOUINARDHERBERT','Chouinard-Herbert',1962,'Yvon Chouinard, TM Herbert','V 5.11c frei oder 5.9 A2','VIII-',8,'wand','A','B',4,False,dict(top=(S[0]+60,S[1]),b=10),[('Risse im unteren Teil',.45,'Riss',6,1),('Afro-Cuban Flakes und Dach',.75,'Dach und Überhang',8,2),('Risse zum Ausstieg',1.,'Riss',6,1)],['https://publications.americanalpineclub.org/articles/12196332800'],'Der freie Grad und der Rang bis 1962 aus allgemein bekanntem Wissen.'),
 route('ROUTE_SENTINEL_ROCK_WEST_FACE','West Face',1960,'Yvon Chouinard, Tom Frost','VI 5.8 A3 (Erstbegehung Juni 1960)','VI- und A3',8,'wand','B','B',4,False,dict(top=S,b=280),W3(8,2),['https://publications.americanalpineclub.org/articles/12196136903/North-America-United-States-CaliforniaYosemite-West-Face-of-Sentinel-Rock'],'Erstbegeher und Rang aus allgemein bekanntem Wissen. Technische Route, als Wert zählt A3 gleich 8.'),
 route('MM_NEU_SENTINEL_ROCK_ABSTIEGSRINNE','Rinne auf der Südostseite',None,None,'Abstieg über die Scharte hinter dem Gipfel und eine Rinne, 3. bis 4. Grad der amerikanischen Skala','III',3,'rinne','A','C',None,None,dict(top=S,b=130,lauf=600),[('Rinne',.7,'Rinne',2,0),('Fels zur Scharte und zum Gipfel',1.,'Leichter Fels',3,0)],[],'Leichteste Route und üblicher Abstieg, Verlauf und Grad geschätzt. Steht nicht in daten/routen.json.',gel=True)])
# ---------------- Leaning Tower ----------------
S=(2204.,7544.)
ziel(P+'LEANING_TOWER','Leaning Tower',1787,S,[
 route('ROUTE_LEANING_TOWER_WEST_FACE','West Face',1961,'Warren Harding, Glen Denny, Al MacDonald','V 5.7 C2 (11 Seillängen), frei 5.13b','frei X-, sonst V+ und A2',8,'wand','A','B',3,False,dict(top=S,b=280),[('Bohrhakenleiter im überhängenden Wandfuß',.3,'Dach und Überhang',7,4),('Ahwahnee Ledge und Risse',.7,'Riss',7,2),('Überhängende Risse zum Ausstieg',1.,'Dach und Überhang',8,2)],['https://publications.americanalpineclub.org/articles/12196221104','https://www.mountainproject.com/user/107194281/harry-marinakis/ticks'],'Rang bis 1962 und freier Grad aus allgemein bekanntem Wissen (Fixseile über Monate).'),
 route('ROUTE_LEANING_TOWER_ROULETTE','Roulette',1984,None,'VI A4 (geschätzt), fertig am 7. März 1984','A4',8,'wand','B','C',None,None,dict(top=(S[0],S[1]-50),b=285),W3(8,3,'Steile Wand','Dach und Überhang','Steile Wand'),['https://c498469.r69.cf2.rackcdn.com/1985/184_lower48_aaj1985.pdf'],'Erstbegeher und Grad standen in keiner gelesenen Quelle. '+A4),
 route('ROUTE_LEANING_TOWER_JESUS_BUILT_MY_HOT_ROD','Jesus Built My Hot Rod',1992,'Eric Kohl, Pete Rasmussen','VI A4 (9 Seillängen, geschätzt)','A4',8,'wand','B','C',None,None,dict(top=(S[0],S[1]+50),b=275),W3(8,3,'Steile Wand','Dach und Überhang','Steile Wand'),['https://publications.americanalpineclub.org/articles/12199413604/North-America-United-States-California-Yosemite-Climbing-1991-1993'],'Der Grad stand in keiner gelesenen Quelle. '+A4),
 route('MM_NEU_LEANING_TOWER_ABSTIEG','Abseilen durch die Rinne auf der Südseite',None,None,'Abstieg mit mehreren Abseilstellen und leichtem Fels','II',2,'rinne','A','C',None,None,dict(top=S,b=150,lauf=320),[('Rinne',.7,'Rinne',2,0),('Fels zum Gipfel',1.,'Leichter Fels',2,0)],[],'Üblicher Abstieg und leichtester Weg, Verlauf geschätzt. Steht nicht in daten/routen.json.',gel=True)])
for oid,d in Z.items():
    for r in d['routen']:
        z=[p['z'] for p in r['wegpunkte']];assert all(a['bis_z']>=a['von_z'] for a in r['abschnitte']),r['name']
    json.dump(d,open(os.path.join(H,oid+'.json'),'w',encoding='utf8'),ensure_ascii=False,indent=1);print(d['name'],len(d['routen']),[(r['name'][:18],r['wegpunkte'][0]['z'],r['wegpunkte'][-1]['z']) for r in d['routen']])
# ---------------- El Capitan: Abstieg und leichtester Weg ----------------
f=os.path.join(H,P+'EL_CAPITAN.json');D=json.load(open(f,encoding='utf8'));D['routen']=[r for r in D['routen'] if not r['id'].startswith('MM_NEU_')];S=(3160.,5220.)
D['routen']+=[route('MM_NEU_EL_CAPITAN_EAST_LEDGES','East Ledges',None,None,'Abstieg über Bänder mit Abseilstellen, 3. Grad der amerikanischen Skala','III',3,'flanke','A','C',None,None,dict(top=(S[0]+1150,S[1]+230),b=155,lauf=450),[('Bänder und Abseilstellen',.6,'Leichter Fels',3,0),('Platten zum Rand',1.,'Leichter Fels',2,0)],[],'Üblicher Abstieg, Verlauf geschätzt. Steht nicht in daten/routen.json.',gel=True),
 route('MM_NEU_EL_CAPITAN_WANDERWEG','Wanderweg von Norden',None,None,'Wanderweg über die Hochfläche','I',1,'flanke','A','C',None,None,dict(top=S,b=10,lauf=900),[('Hochfläche',1.,'Leichter Fels',1,0)],[],'Leichtester Weg auf den Gipfel, Verlauf geschätzt. Steht nicht in daten/routen.json.',gel=True)]
json.dump(D,open(f,'w',encoding='utf8'),ensure_ascii=False,indent=1);print('El Capitan',len(D['routen']))
# ---------------- Was 1963 im Tal stand ----------------
NPS='https://home.nps.gov/yose/learn/historyculture/mission-66.htm'
TAL=[('lager','zeltplatz','Camp 4 (Zeltplatz der Kletterer)',37.74167,-119.6025,1941,3,'https://en.wikipedia.org/wiki/Camp_4_(Yosemite)','belegt'),
 ('lager','zeltplatz','Camp 7 (Lower River)',37.7420,-119.5760,1941,3,'https://marydonahue.org/?p=5590','geschätzt'),('lager','zeltplatz','Camp 15 (Upper River)',37.7410,-119.5720,1941,3,'https://marydonahue.org/?p=5590','geschätzt'),
 ('lager','zeltplatz','Camp 14 (Lower Pines)',37.7397,-119.5665,1941,3,'https://marydonahue.org/?p=5590','geschätzt'),('lager','zeltplatz','Camp 11 (Upper Pines)',37.7363,-119.5630,1941,3,'https://marydonahue.org/?p=5590','geschätzt'),
 ('lager','zeltplatz','Camp 12 (North Pines)',37.7420,-119.5650,1941,3,'https://marydonahue.org/?p=5590','geschätzt'),
 ('huette','unterkunft','Housekeeping Camp (Camp 16)',37.7405,-119.5795,1941,3,'https://marydonahue.org/?p=5590','geschätzt'),
 ('huette','unterkunft','Yosemite Lodge',37.7430,-119.5985,1959,3,'https://nps.gov/yose/learn/historyculture/valley-lodge-m66.htm','geschätzt'),
 ('huette','unterkunft','Ahwahnee Hotel',37.7461,-119.5741,1927,3,None,'geschätzt'),('huette','unterkunft','Camp Curry',37.7377,-119.5720,1899,3,None,'geschätzt'),
 ('huette','unterkunft','Glacier Point Hotel',37.7285,-119.5740,1917,3,None,'geschätzt'),
 ('ort','einkauf','Village Store (Laden und Restaurant)',37.7478,-119.5858,1959,None,'https://www.nps.gov/yose/learn/historyculture/village-store-m66.htm','geschätzt'),
 ('ort','einkauf','Degnan\'s (Laden und Bäckerei)',37.7482,-119.5850,1958,None,'https://home.nps.gov/yose/historyculture/degnans.htm','geschätzt'),
 ('ort','rettung','Verwaltung des Parks und Ranger (Rettung)',37.7486,-119.5872,1924,None,None,'geschätzt'),('ort','rettung','Lewis Memorial Hospital',37.7493,-119.5805,1929,None,None,'geschätzt'),
 ('ort','strasse','Straße von El Portal (Highway 140) an der Pohono Bridge',37.7170,-119.6655,1926,None,None,'geschätzt'),('ort','strasse','Big Oak Flat Road, Einmündung im Tal',37.7185,-119.6680,1940,None,None,'geschätzt'),
 ('ort','strasse','Wawona Road am Bridalveil Fall (Tunnel von 1933)',37.7166,-119.6510,1933,None,None,'geschätzt'),('ort','strasse','Northside Drive an der El Capitan Meadow',37.7240,-119.6350,None,None,None,'geschätzt'),
 ('ort','strasse','Southside Drive am Cathedral Beach',37.7195,-119.6330,None,None,None,'geschätzt'),('ort','strasse','Straße zum Mirror Lake',37.7460,-119.5560,None,None,None,'geschätzt'),
 ('ort','strasse','Glacier Point Road, Ende am Glacier Point',37.7290,-119.5745,1936,None,None,'geschätzt'),
 ('ort','weg','Yosemite Falls Trail, Beginn bei Camp 4',37.7423,-119.6020,1877,None,None,'geschätzt'),('ort','weg','Four Mile Trail, Beginn im Tal',37.7340,-119.6020,1872,None,None,'geschätzt'),
 ('ort','weg','Happy Isles, Beginn des John Muir Trail',37.7325,-119.5580,1938,None,None,'geschätzt'),('ort','weg','Snow Creek Trail, Beginn hinter dem Mirror Lake',37.7560,-119.5380,None,None,None,'geschätzt')]
orte=[]
for art,dienst,name,lat,lon,bj,lg,qu,gen in TAL:
    x,y=M.lokal(lat,lon);orte.append(dict(art=art,dienst=dienst,name=name,lat=lat,lon=lon,z=int(round(float(M.zbei(np.array([x]),np.array([y]))[0]))),genau=gen,baujahr=bj,lager=lg,quelle=qu))
json.dump(dict(ziel='MM_TAL_YOSEMITE_1963',name='Yosemite-Tal, was 1963 dort stand',orte=orte,routen=[],
  offen='Lage der meisten Orte auf rund 200 m geschätzt, Höhen aus dem Höhenmodell. Die Zeltplätze stehen auf der Karte des Parks von 1941, ihr Baujahr ist das späteste mögliche. Yosemite Lodge gibt es seit 1914, eingetragen ist der Neubau von 1959. '
        'Baujahre ohne Quelle (Ahwahnee 1927, Camp Curry 1899, Glacier Point Hotel 1917, Verwaltung 1924, Krankenhaus 1929, Straßen 1926, 1933, 1936, 1940, Wege 1872, 1877, 1938) aus allgemein bekanntem Wissen, noch nicht einzeln nachgelesen. '
        'Für die Talstraßen, die Straße zum Mirror Lake und den Snow Creek Trail fehlt das Baujahr, alle drei sind älter als 1963. Eine eigene Rettungsgruppe gab es 1963 nicht, gerettet haben die Ranger und andere Kletterer. Kletterausrüstung gab es im Tal nicht zu kaufen, eine Bergsteigerschule mit Laden erst ab 1969.'),
  open(os.path.join(H,'MM_TAL_YOSEMITE_1963.json'),'w',encoding='utf8'),ensure_ascii=False,indent=1);print('Tal',len(orte),[(o['name'][:14],o['z']) for o in orte])

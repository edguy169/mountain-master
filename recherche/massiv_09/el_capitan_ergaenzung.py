# Fakten je neuer Route, wird von el_capitan_ergaenzen.py ausgefuehrt. Von links nach rechts.
PRE='MM_NEU_EL_CAPITAN_'
ALT=[r for r in daten['routen'] if not r.get('nachtrag')]
BY={r['id'].replace('ROUTE_EL_CAPITAN_','').replace(PRE,''):r for r in daten['routen']}
NEU=[];FEHLT=[]
# haeufige Quellen
MP='https://www.mountainproject.com/route/';MB='https://montblanclines.com/product-page/el-capitan'
SP='https://www.summitpost.org/el-capitan/150993';AAJ='https://publications.americanalpineclub.org/articles/'
KO='Lage der Wegpunkte geschätzt (Säule und Höhe nach der Beschreibung, auf das Höhenmodell gesetzt).'

def S(name,bis,baustein,fels,steil,griffe,haken,fest='fest',markant=False,gefahr=None,q=None):
    "ein Abschnitt, bis = Hoehe oder 'T'"
    return dict(name=name,bis_z=bis,baustein=baustein,fels=fels,eis=0,steil_grad=steil,griffe=griffe,fest=fest,markant=markant,gefahr=gefahr,alle_tage=None,quelle=q,haken=haken)

def _punkt(n,s,h):
    if h=='F': h=FU(s)+4
    if h=='T': h=KA(s)
    la,lo,z,_=ort(s,h)
    return dict(name=n,lat=la,lon=lo,z=z,genau='geschätzt',saeule_m=s)

def von(rid,bis=None,ab=None):
    "Wegpunkte einer vorhandenen Route: vom Einstieg bis zum Punkt 'bis', oder ab dem Punkt 'ab' bis oben"
    W=BY[rid]['wegpunkte'];n=[w['name'] for w in W]
    def i(x):
        k=[j for j,m in enumerate(n) if m.startswith(x)]
        assert k,(rid,x,n);return k[0]
    a=i(ab) if ab else 0; b=i(bis) if bis else len(W)-1
    return [dict(w,_von=rid) for w in W[a:b+1]]

def _abschnitte_von(rid,z0,z1):
    "Abschnitte der vorhandenen Route zwischen den Hoehen z0 und z1"
    out=[]
    for a in BY[rid]['abschnitte']:
        lo,hi=max(a['von_z'],z0),min(a['bis_z'],z1)
        if hi-lo>=8: out.append(dict(a,von_z=lo,bis_z=hi))
    return out

def R(key,name,jahr,wer,grad,guiaa,punkte,abschnitte,quellen,offen,gesucht,stufe='B',wichtig='B',linie='wand'):
    """punkte: Liste aus (Name,Saeule,Hoehe) oder von(...). abschnitte: Liste aus S(...) fuer das eigene Stueck.
    Gemeinsame Stuecke am Anfang und Ende uebernehmen die Abschnitte der vorhandenen Route."""
    W=[]
    for p in punkte:
        W+= p if isinstance(p,list) else [dict(p)] if isinstance(p,dict) else [_punkt(*p)]
    herk=[w.pop('_von',None) for w in W]
    za,ze=W[0]['z'],W[-1]['z']
    A=[];unten=za
    # gemeinsamer Anfang
    k=0
    while k<len(W) and herk[k] is not None and herk[k]==herk[0]: k+=1
    if k>1:
        A+=_abschnitte_von(herk[0],za,W[k-1]['z']); unten=A[-1]['bis_z'] if A else za
    # gemeinsames Ende
    m=len(W)
    while m>0 and herk[m-1] is not None and herk[m-1]==herk[-1]: m-=1
    ende=[]
    if m<len(W)-1 and m>=k:
        ende=_abschnitte_von(herk[-1],W[m]['z'],ze)
    oben=ende[0]['von_z'] if ende else ze
    for a in abschnitte:
        bis=oben if a['bis_z']=='T' else min(int(a['bis_z']),oben)
        if bis-unten<8: continue
        a=dict(a,von_z=int(unten),bis_z=int(bis));a['quelle']=a['quelle'] or quellen[0];A.append(a);unten=bis
    if A and A[-1]['bis_z']!=oben: A[-1]['bis_z']=oben
    if ende: ende[0]=dict(ende[0],von_z=A[-1]['bis_z'] if A else za)
    A+=ende
    zs=[w['z'] for w in W]
    off=offen+' '+KO
    if any(y<x for x,y in zip(zs,zs[1:])) and 'runter' not in off:
        off+=' Zwischendurch geht es kurz runter (Pendel oder Quergang).'
    NEU.append(dict(id=PRE+key,name=name,art='ROUTE',wichtig=wichtig,jahr=jahr,erstbegeher=wer,rang_bis_1962=None,frei_bis_1962=None,
        vor_1963=False if jahr else None,grad_original=grad,grad_uiaa=guiaa,wert_fels=max(a['fels'] for a in A),wert_eis=0,mixed=None,linie_art=linie,
        lage_m_von_nose=W[0]['saeule_m'],verzweigt_von=sorted({h for h in herk if h}) or None,wegpunkte=W,abschnitte=A,stufe=stufe,quellen=quellen,gesucht=gesucht,offen=off,nachtrag=True))
    BY[key]=NEU[-1]

def F(name,grad,grund):
    "nur Name und Grad, kein Verlauf"
    FEHLT.append(f'{name} ({grad}): {grund}')

# ---------------------------------------------------------------- Routen

W=MP;EC='https://climbing-history.org/crag/8023/el-capitan'

# --- Westwand, links der West Face
R('REACH_FOR_THE_SKY','Reach for the Sky',1989,'Jim Beyer (allein)','VI 5.11 A4',"frei VII+ und A4",
  [('Einstieg über den Klemmblöcken in der Rinne',-860,'F'),('Untere Freikletterwand',-830,1900),('Quergang zur Salami Ledge',-790,2000)]+[('Salami Ledge, rechtes Ende',-765,2040)]+von('WEST_FACE',ab='Thanksgiving'),
  [S('Freikletterei mit Cliffstellen',2000,'Steile Wand',8,80,4,2),S('Weg zur Salami Ledge',2040,'Steile Wand',8,75,4,2)],
  [AAJ+'12199117001',MB],
  'Belegt: Beginn einige hundert Yards links der West Face über den großen Klemmblöcken der Rinne, 8 Bohrhaken, zu neun Zehnteln frei, Anschluss an die West Face am rechten Ende der Salami Ledge. Dazwischen ist der Verlauf geschätzt.',
  ['Reach for the Sky El Capitan West Face Jim Beyer 1989 route'],stufe='C',wichtig='C')

R('MR_MIDWEST','Mr. Midwest',1985,'Bill Russell, Doug McDonald','VI 5.10 A3, frei 5.13b (Bissell, King 2016), 15 Seillängen',"frei X",
  [('Einstieg rund 60 m oberhalb der West Face',-810,'F'),('Goldene Verschneidung',-800,1800),('Breite Verschneidung, Quergang zur West Face',-762,1860),('El Cap Arms',-785,1940),('Stand an der West Face',-752,1980),('Black Corner',-725,2030)]+von('WEST_FACE',ab='Thanksgiving'),
  [S('Platte und goldene Verschneidung',1800,'Verschneidung',8,85,4,2),S('Breite Verschneidung und große Schuppe',1900,'Verschneidung',8,85,3,1),S('Goldene Wand und El Cap Arms',1940,'Steile Wand',8,85,4,2),
   S('Rinne und Quergang zur West Face',1980,'Quergang',8,85,3,2),S('Black Corner und Platte',2040,'Verschneidung',8,80,4,2),S('Dach und überhängender Riss zur Thanksgiving Ledge','T','Dach und Überhang',8,95,3,1)],
  [W+'119449092/mr-midwest',AAJ+'12198615703','https://gripped.com/profiles/alex-honnold-returns-to-el-capitan'],
  'Verlauf aus der Beschreibung der freien Länge für Länge. Die letzten Längen über der Thanksgiving Ledge sind nicht beschrieben, hier wie bei der West Face.',
  ['Mr. Midwest El Capitan west face route Russell McDonald 1985 free Mountain Project'],stufe='B')

R('MIRAGE','Mirage',1976,'Jim Bridwell, Kim Schmitz, Jim Pettigrew','VI 5.9 A4',"V+ und A4",
  [('Einstieg unten in der El Cap Gully',-690,'F'),('Drei Pendel nach rechts zur linksseitigen Verschneidung',-665,1700),('Dehnender Bogen',-675,1780),('Dach und Verschneidungssystem',-685,1940),('Oberes Ende der Bogenverschneidung',-690,2010),('Thanksgiving Ledge',-700,2095),('Ausstieg',-710,'T')],
  [S('Pendel und Verschneidung mit Bohrstiften',1700,'Verschneidung',8,85,4,2),S('Dehnender Bogen und Querung',1800,'Verschneidung',8,90,4,2,fest='normal'),S('Verschneidungen und Hakenlängen',1900,'Verschneidung',8,85,4,2),
   S('Dach und Verschneidungen',2010,'Verschneidung',7,85,3,1),S('Rinne und Risslänge zur Thanksgiving Ledge',2095,'Riss',7,75,3,2),S('Vier freie Längen zum Ausstieg','T','Leichter Fels',6,60,2,0)],
  [W+'105877594/mirage','https://americanalpineclub.org/publications/aaj/north-america-united-states-california-yosemite-valley-el-capitan-mirage/',MB],
  'Lage zwischen West Face und Lurking Fear belegt, Längenbeschreibung von einem Wiederholer. Das Jahrbuch nennt 33 Bohrlöcher.',
  ['Mirage El Capitan 1976 Bridwell Schmitz Pettigrew route starts'])

F('Realm of the Flying Monkeys','VI 5.10 A3, Bosque und McDevitt 1985','bekannt ist nur, dass sie an einem großen Bogen im unteren Viertel die West Face verlässt und rechts von Mr. Midwest bleibt')
F('Controlled Burn','A4, Jim Beyer 2021','nur der Einstieg zwischen Lurking Fear und Lost World ist beschrieben')

# --- Südwestseite
R('SQUEEZE_PLAY','Squeeze Play',1982,'Corbett, Edmondson, Albuschkat','VI 5.9 A3, 18 Seillängen, rund 520 m',"V+ und A3",
  [('Einstieg der Lost World rechts der Lurking Fear',-590,'F'),('Breite Platte mit Nieten',-592,1700),('Fuß der zwei großen Verschneidungen',-590,1800),('Linke Verschneidung, Schlüssellänge 8',-593,1870),('Band unter dem West Buttress Quergang',-575,1990),('Thanksgiving Ledge',-585,2085),('Ausstieg bei der Limber Pine',-600,2162)],
  [S('Frei und technisch in flacheren Rissen',1650,'Riss',7,75,3,1),S('Platte und Nietenleiter',1800,'Platte',7,70,4,4),S('Linke große Verschneidung',1900,'Verschneidung',8,85,4,2),S('Weg zum Band unter dem West Buttress',1990,'Riss',7,80,3,1),
   S('West Buttress Quergang zur Thanksgiving Ledge',2085,'Quergang',7,75,3,1),S('Leichte Platten zum Ausstieg','T','Platte',5,55,3,0)],
  [W+'108092932/squeeze-play',MB,SP],
  'Verlauf bis zum Band unter dem West Buttress beschrieben, der Ausstieg folgt dem üblichen Weg mit Lurking Fear.',
  ['Squeeze Play El Capitan 1982 Corbett Edmondson Albuschkat route','Lost World Squeeze Play El Capitan route description Thanksgiving Ledge West Buttress pitches topo'])

F('Lost World','VI 5.10 A3+, Folsom, Anderson, Warburton 1975','bekannt sind nur die gemeinsamen ersten Längen mit Squeeze Play und der gerade Riss darüber, nicht der obere Teil')
F('Hole World','VI 5.9 A4, Eric Kohl 1990','kein Verlauf gefunden')
F('For Your Eyes Only / Octopussy','VI 5.9 A3, Dan und Sue McDevitt 1988','kein Verlauf gefunden')

R('NEVER_NEVER_LAND','Never Never Land',1978,'Bruce Hawkins, Mark Chapman','VI 5.9 A3, 20 Seillängen, rund 610 m',"V+ und A3",
  von('AQUARIAN_WALL',bis='Timbuktu')+[('Flache senkrechte Verschneidung',-525,1800),('Long Ledge',-528,1870),('Pinnacle of Hammerdom',-532,1945),('Rampe und Riss',-540,2020),('Thanksgiving Ledge',-550,2085),('Ausstieg über den West Buttress',-562,'T')],
  [S('Haken und Pendel zur Verschneidung',1800,'Quergang',8,85,4,2),S('Verschneidungsriss',1870,'Verschneidung',7,85,3,2),S('Weiter zur Pinnacle of Hammerdom',1945,'Riss',7,85,3,2),S('Rampe und durchgehender Riss',2085,'Riss',7,75,3,1),S('Ausstieg','T','Leichter Fels',5,60,2,0)],
  [W+'108082293/never-never-land',MB],
  'Gemeinsamer Anfang mit der Aquarian Wall bis Timbuktu. Ausstieg über der Thanksgiving Ledge ist nicht beschrieben.',
  ['Never Never Land El Capitan 1978 Hawkins Chapman route description pitches'])


R('WINGS_OF_STEEL','Wings of Steel',1982,'Richard Jensen, Mark Smith','VI 5.10+ A4+, 13 eigene Seillängen',"VII und A4",
  [('Einstieg an der großen Platte (King Slab)',-455,'F'),('Untere Platte mit Cliffstellen',-448,1600),('Obere Platte',-460,1770),('Bathook Traverse, Länge 12',-475,1870)]+von('AQUARIAN_WALL',ab='Kahuna'),
  [S('Große Platte, fast nur Cliffs',1770,'Platte',8,70,5,3,markant=True,gefahr=None),S('Bathook Traverse und Anschluss an die Aquarian Wall',1900,'Quergang',8,80,5,3)],
  [W+'118007757/wings-of-steel',MB,SP],
  'Belegt sind die große Platte unten, der Bathook Traverse in Länge 12 und der Anschluss an die Aquarian Wall in Länge 13. Rein technisch, der Wert ist aus A4 abgeleitet.',
  [],stufe='B')

R('HORSE_CHUTE','Horse Chute',1974,'Charlie Porter, Hugh Burton','VI 5.8 A3, 22 Seillängen',"VI und A3",
  von('DIHEDRAL_WALL',bis='Untere Verschneidung')+[('Frog Spawn Bogen',-440,1720),('Dachquergang zur großen Verschneidung',-458,1800),('Die große Verschneidung',-462,1880),('Truck Stop Ledge',-458,1960),('Dächer rechts, zurück zur Dihedral Wall',-432,2030)]+von('DIHEDRAL_WALL',ab='Thanksgiving'),
  [S('Links unter dem Dreiecksdach weg, Bänder und freie Stellen',1720,'Riss',7,80,3,1),S('Frog Spawn Bogen und Dachquergang',1800,'Dach und Überhang',8,95,3,1,markant=True),S('Die große Verschneidung',1960,'Verschneidung',8,88,3,1,markant=True),
   S('Dächer rechts zurück',2030,'Dach und Überhang',8,95,3,1),S('Gemeinsame Längen zur Thanksgiving Ledge',2090,'Verschneidung',8,85,3,1)],
  [W+'200457535/horse-chute','https://www.mountainproject.com/forum/message/202828209',MB],
  'Die ersten fünf Längen sind die der Dihedral Wall, dann links am Dreiecksdach. Höhen der eigenen Punkte geschätzt.',
  ['"Horse Chute" El Capitan Porter Burton 1974 route Dihedral Wall start'])

F('Horse Play','VI A3, Grossman und Harrington 1984','Ausstiegsvariante der Horse Chute, ab Truck Stop Ledge nur als schräg links hinauf beschrieben')

R('COSMOS','Cosmos',1972,'Jim Dunn (allein)','VI 5.9 A4, 26 Seillängen, rund 880 m',"V+ und A4",
  [('Einstieg links an La Escuela',-378,'F'),('Risse schräg links, vier Längen',-397,1590),('Band über Länge 6',-386,1660),('Pendel nach links',-395,1730),('The Window',-398,1780),('Biwakband unter Stand 14',-394,1850),('Schmutzige Risse der oberen Wand',-388,1980),('Thanksgiving Ledge an der Einmündung',-400,2086)]+von('WEST_BUTTRESS',ab='Thanksgiving'),
  [S('Geschwungene Risse',1590,'Riss',7,82,3,1),S('Nieten, Cliffs und Heads',1730,'Steile Wand',8,88,5,3),S('Pendel und Riss zum Window',1780,'Riss',7,85,3,2),S('Weiter zum Biwakband',1850,'Riss',7,85,3,2),
   S('Geradliniges Haken mit Gras und Schmutz',2086,'Riss',7,80,3,1,fest='normal'),S('Quergang über die Thanksgiving Ledge und Ausstieg','T','Quergang',6,60,2,0)],
  [W+'201938467/cosmos','https://Summitpost.Org/la-escuela-11b-or-10a-c1/700852',MB],
  'Lage zwischen Dihedral Wall und Excalibur aus dem Einstieg an La Escuela geschlossen. Höhen der Wegpunkte aus den Seillängen geschätzt.',
  ['"La Escuela" El Capitan base climbs location Dihedral Wall Cosmos'])

F('Winds of Change','VI 5.10 A5, Richard Jensen allein 1991','bekannt ist nur, dass sie an der Pinnacle of Hammerdom vorbeikommt')
F('Timbuktu Left','VI 5.10 A3, Fabrizio Perlotto 1988','kein Verlauf gefunden')

# --- Herz und Triple Direct
Q_HERZ='El Corazon El Capitan Huber 2001 free route Heart Son of Heart Sunkist pitches AAJ'
R('SON_OF_HEART','Son of Heart',1971,'Rick Sylvester, Claude Wreford-Brown','VI 5.10 A3, 31 Seillängen, rund 850 m',"VI+ und A3",
  von('SALATH_WALL',bis='Heart Ledges')+[('Rechte Seite des Herzens',-180,1690),('Band über Länge 16',-177,1735),('Heartbreak Hotel',-182,1800),('Kierkegaard und Nietzsche Kamin',-190,1900),('Coffin Corner unter dem großen Dach',-193,1985),('Tonsillectomy Traverse',-178,2030),('Steile obere Wand',-182,2100),('Ausstieg',-185,'T')],
  [S('Rechte Seite des Herzens mit grasigen Rissen',1735,'Riss',7,80,3,1,fest='normal'),S('Verschneidungen zum Heartbreak Hotel',1800,'Verschneidung',8,85,3,2),S('Cliffstellen und weite Längen',1860,'Riss',8,85,3,2),
   S('Kierkegaard und Nietzsche Kamin',1960,'Kamin',7,88,3,0),S('Coffin Corner und großes Dach',2030,'Dach und Überhang',8,95,3,2,markant=True),S('Steile obere Längen','T','Steile Wand',8,90,3,2)],
  [W+'201938943/son-of-heart',MB,SP],
  'Verlauf aus der Beschreibung bis zu den oberen Längen. Die letzten Längen sind nicht beschrieben.',
  [Q_HERZ],stufe='B')

R('SUNKIST','Sunkist',1978,'Bill Price, Dale Bard','VI 5.9 A4, 30 Seillängen, rund 880 m',"V+ und A3+",
  von('SALATH_WALL',bis='Mammoth Terraces')+von('MAGIC_MUSHROOM',ab='Gray Ledges',bis='Gray Ledges')+[('Eigene Linie links über den Gray Ledges',-145,1860),('Goldene Headwall links der Shield Headwall',-175,1960)]+von('SON_OF_HEART',ab='Tonsillectomy'),
  [S('Längen der Magic Mushroom zu den Gray Ledges',1800,'Verschneidung',8,85,3,1),S('Eigenes Gelände links der Shield Headwall',1920,'Steile Wand',8,88,3,2),S('Glatte goldene Wand mit feinem Riss',2030,'Riss',8,95,3,2,markant=True)],
  [W+'120725764/sunkist','https://climbing-history.org/crag/8023/el-capitan',MB],
  'Anfang über Free Blast und vier Längen der Magic Mushroom, Ende mit den letzten fünf Längen der Son of Heart. Belegter Schwierigkeitsgrad in der Liste 5.7 A3+, auf Mountain Project höher.',
  [Q_HERZ],stufe='B')

R('TRIPLE_DIRECT','Triple Direct',1969,'Jim Bridwell, Kim Schmitz','VI 5.9 C2, 30 Seillängen, rund 970 m',"V+ und A2",
  von('SALATH_WALL',bis='Mammoth Terraces')+von('MUIR_WALL',ab='Gray Ledges',bis='Gray Ledges')+[('Muir Wall unter dem Shield Roof',-118,1870),('Quergang zur Nose',-65,1885)]+von('THE_NOSE',ab='Camp IV'),
  [S('Muir Wall zu den Gray Ledges',1800,'Riss',7,85,3,1),S('Muir Wall bis unter das Shield Roof',1870,'Verschneidung',7,85,3,1),S('Drei Längen Quergang zum Camp IV',1895,'Quergang',7,85,3,1)],
  [W+'106141505/triple-direct','https://Summitpost.org/el-capitan-triple-direct-in-1980/433425',MB],
  'Verbindet Salathé (Längen 1 bis 10), Muir Wall und Nose. Das Jahr 1969 und die Erstbegeher sind belegt.',
  [],stufe='A')

R('EL_CORAZON','El Corazón',2001,'Alexander Huber, Thomas Huber','VI 5.13b frei, 35 Seillängen',"IX+",
  von('SALATH_WALL',bis='Heart Ledges')+von('SON_OF_HEART',ab='Rechte Seite',bis='Coffin Corner')+von('HEART_ROUTE',ab='Tower to the People'),
  [S('Herz und Verschneidungen der Son of Heart',1800,'Verschneidung',8,85,4,2),S('Weite Längen und Kamine',1960,'Kamin',8,88,3,0),S('Dachquergang',1990,'Dach und Überhang',8,95,4,2,markant=True)],
  [W+'125021755/el-corazon','https://climbing-history.org/climb/1597','https://www.planetmountain.com/en/news/climbing/alexander-huber-and-el-corazon.html'],
  'Belegt ist die Verbindung aus Salathé, Flight of the Albatross, Son of Heart und Heart Route. An welchen Stellen genau gewechselt wird, ist geschätzt.',
  [Q_HERZ],stufe='C',wichtig='B')

F('Jolly Roger','VI 5.11 A5, Cole und Grossman 1979, 23 Seillängen','Einstieg über Little John und eigener Ausstieg sind belegt, der Verlauf dazwischen ist nicht beschrieben')

# --- zweite Runde (24.12.2026)
CH='https://climbing-history.org/climb/'
R('FLIGHT_OF_THE_ALBATROSS','Flight of the Albatross',1993,'John Middendorf, Will Oxx','VI 5.10 A4, 28 Seillängen, rund 880 m',"VII und A4",
  von('SALATH_WALL',bis='Mammoth Terraces')+von('MAGIC_MUSHROOM',ab='Gray Ledges',bis='Gray Ledges')+[('Whipper Will, Länge nach rechts',-140,1880),('Eigene Längen links vom Shield',-150,1960),('Walk the Plank',-158,2045)]+von('THE_SHIELD',ab='Chickenhead'),
  [S('Längen der Magic Mushroom',1830,'Verschneidung',8,85,3,1),S('Whipper Will nach rechts',1900,'Quergang',8,90,4,2,markant=True),S('Eigene Längen zwischen Mushroom und Shield',2000,'Steile Wand',8,92,4,2),
   S('Walk the Plank und zurück zum Shield',2090,'Steile Wand',8,92,5,3,markant=True),S('Ausstieg über den Shield','T','Riss',8,85,3,1)],
  [W+'120096557/flight-of-the-albatross',CH+'3500',MB],
  'Belegt: Free Blast, sechs Längen der Magic Mushroom, Whipper Will nach rechts, Lage links vom Shield, fünf eigene Längen, Ausstieg über den Shield.',[])

R('GRAPE_RACE','Grape Race',1975,'Charlie Porter, Bev Johnson','V 5.9 A2+, 12 Seillängen bis zur Nose, rund 455 m',"V+ und A2+",
  von('THE_NOSE',bis='Sickle')+[('Länge 4, links aufwärts',-55,1470),('Nietenleitern, Länge 5 bis 7',-60,1560),('Teetotaler Variante, Länge 8',-55,1660),('Pendel in Länge 12',-45,1770)]+von('THE_NOSE',ab='Eagle Ledge'),
  [S('Länge 4 mit guten Kanten',1500,'Steile Wand',7,85,3,1),S('Nietenleitern',1600,'Steile Wand',7,88,4,4),S('Schwach ausgeprägte Linie bis Länge 11',1740,'Riss',7,85,4,2),S('Nieten, Pendel und Cliffs zur Nose',1800,'Quergang',7,82,4,2)],
  [W+'117928495/grape-race',MB,SP],
  'Beginnt mit dreieinhalb Längen der Nose und mündet nach Länge 12 wieder in sie. Darüber folgt die Nose.',[],stufe='B',wichtig='C')

R('NEW_DAWN','New Dawn',1972,'Charlie Porter (allein)','VI 5.7 A2+, 25 Seillängen, rund 760 m',"V und A2+",
  [('Einstieg zwischen Nose und Mescalito',60,'F'),('Untere Risse',55,1450),('Länge 10, Quergang zur Nose möglich',45,1620),('Biwak, Länge 11',60,1660),('Quergang in die Wall of Early Morning Light, Länge 14',95,1760)]+von('WALL_OF_EARLY_MORNING_LIGHT',ab='Obere Dihedrals'),
  [S('Überhängende Längen mit alten Hakenspuren',1600,'Riss',7,92,3,1),S('Länge 8 bis 11',1700,'Riss',7,88,3,1),S('Weg in die Wall of Early Morning Light',1820,'Quergang',7,85,3,2)],
  [W+'108170851/new-dawn',CH+'6567',MB],
  'Belegt: unterer Teil eigenständig, Länge 10 nahe der Nose, ab etwa Länge 14 Übergang in die Wall of Early Morning Light und deren obere Verschneidungen. SummitPost nennt andere Erstbegeher.',[],stufe='B')

R('SOUTH_SEAS','South Seas',1979,'Charlie Row, Bill Price, Guy Thompson','VI 5.9 A3+, rund 760 m mit der oberen Pacific Ocean Wall',"V+ und A3+",
  [('Einstieg aus der Nische',235,'F'),('Rampe, Länge 3',232,1490),('The Great White Shark, Länge 7',238,1640),('The Rubber Band Man, Länge 8',243,1700)]+von('PACIFIC_OCEAN_WALL',ab='Mittlere Wand'),
  [S('Sehr steil aus der Nische',1470,'Dach und Überhang',8,100,4,2),S('Rampe und Kopfhaken',1600,'Riss',8,85,3,2),S('Breiter Riss The Great White Shark',1660,'Kamin',7,88,3,0),S('Pendel und feine Risse bis zur Pacific Ocean Wall',1800,'Riss',8,90,3,2)],
  [W+'112196417/south-seas',MB,SP],
  'Zehn eigene Längen belegt, danach Pacific Ocean Wall. Die Höhe der Einmündung ist geschätzt.',[],stufe='B')

R('EL_NINO','El Niño',1998,'Alexander Huber, Thomas Huber','VI 5.13c, rund 25 Seillängen, rund 760 m',"X",
  [('Einstieg rechts am Footstool',325,'F'),('The Black Dike, Länge 3',335,1500),('Galapagos, Länge 5',348,1560)]+von('NORTH_AMERICA_WALL',ab='Calaveras',bis='Cyclops')+[('Dolphin Chimney, Länge 20',452,2045),('Ausstieg',452,'T')],
  [S('Verschneidung am Footstool',1450,'Verschneidung',5,80,3,0),S('Schwere Längen im dunklen Diorit',1620,'Steile Wand',8,92,4,0,markant=True),S('Calaveras Ledges bis Big Sur Ledge',1750,'Steile Wand',8,88,3,0),
   S('Black Dihedral und Black Cave',1930,'Verschneidung',8,92,3,0,markant=True),S('Slalom und Dolphin Chimney',2045,'Kamin',8,88,3,0),S('Leichtere Längen zum Gipfel','T','Leichter Fels',6,60,2,0)],
  [W+'122243044/el-nino',CH+'2315',MB],
  'Länge für Länge belegt, frei geklettert. Gemeinsame Bänder und Höhlen wie bei der North America Wall. Lage der unteren Längen geschätzt.',[],stufe='B')

R('CONTINENTAL_DRIFT','Continental Drift',1997,'Steve Gerberding, Conrad Anker, Kevin Thaw','VI 5.10 A4, 15 Seillängen, rund 760 m',"VII und A4",
  [('Einstieg beim Footstool',330,'F'),('Dunkler Diorit, Biwak Länge 6',362,1650),('Biwak Länge 10',378,1850),('Barcode Headwall, Biwak Länge 12',385,1960),('Ausstieg',388,'T')],
  [S('Loser Diorit, viele gebohrte Cliffstellen',1800,'Steile Wand',8,90,4,3,fest='brüchig'),S('Weg zur Headwall',1900,'Steile Wand',8,88,4,2),S('Barcode Headwall','T','Steile Wand',8,92,4,2,markant=True)],
  [W+'125197903/continental-drift',MB],
  'Belegt sind der Einstieg beim Footstool, der Weg durch den Diorit und die Barcode Headwall darüber. Seitliche Lage geschätzt.',[],stufe='C')

R('ATLANTIC_OCEAN_WALL','Atlantic Ocean Wall',1985,'John Middendorf, John Barbella','VI 5.10 A5, 24 Seillängen, rund 760 m',"VII und A5",
  von('TANGERINE_TRIP',bis='Einstieg')+[('El Cap Tree',518,1565),('Dach über dem Baum',512,1630),('Boston Tea Party Ledge',498,1780),('Einmündung in den New Jersey Turnpike',490,1860),('Obere Längen mit Iron Hawk',492,1960),('Ausstieg über Platten',495,'T')],
  [S('Anderthalb Längen des Tangerine Trip und Weg zum Baum',1565,'Riss',8,85,3,1),S('Dach und dehnende Schuppen',1700,'Dach und Überhang',8,95,4,2,fest='brüchig'),S('Lose Quergänge bis Boston Tea Party',1780,'Quergang',8,92,4,2,fest='brüchig'),
   S('New Jersey Turnpike und Iron Hawk',2000,'Riss',8,90,3,2),S('Kühne Platten zum Ausstieg','T','Platte',7,65,4,0)],
  [W+'123613063/atlantic-ocean-wall',AAJ+'12198615703',CH+'3499'],
  'Belegt: Zustieg über Tangerine Trip zum El Cap Tree, Dach darüber, Boston Tea Party, Einmündung in den New Jersey Turnpike und Iron Hawk bis oben.',[],stufe='B')

R('AURORA','Aurora',1981,'Greg Child, Peter Mayfield','VI 5.8 A4, 16 Seillängen, rund 640 m',"V+ und A4",
  von('TANGERINE_TRIP',bis='Einstieg')+[('Ende der gemeinsamen Längen mit Tangerine Trip',541,1545),('Langer Quergang nach links zur Bat Cave',515,1660),('Bat Flake',515,1730),('Finger of Fate, rechts vorbei',522,1850),('Zurück in den Tangerine Trip',546,1940)]+von('TANGERINE_TRIP',ab='Ausstieg'),
  [S('Dreieinhalb Längen mit Tangerine Trip',1545,'Riss',8,95,3,1),S('Ansteigender Quergang',1660,'Quergang',8,92,4,2),S('Bat Cave und Bat Flake',1760,'Kamin',8,90,3,0,markant=True),S('Am Finger of Fate vorbei',1940,'Riss',8,90,4,2),S('Ausstieg mit Tangerine Trip','T','Verschneidung',8,85,3,1)],
  [W+'126717787/aurora',MB],
  'Verlauf in der Reihenfolge der genannten Merkmale belegt, Lage geschätzt.',[],stufe='B')

R('LOST_IN_AMERICA','Lost in America',1985,'Greg Child, Randy Leavitt','VI 5.10 A5, rund 820 m',"VII und A5",
  [('Einstieg zwischen Tangerine Trip und Zenyatta Mondatta',575,'F'),('The Big Country',577,1520),('The Bay of Pigs, Band nach Länge 6',580,1670),('Biwak auf Höhe des großen Bogens',576,1780),('Fußband unter der Headwall',585,1850),('Ende der Verschneidung, Übergang in Zenyatta',595,1935),('Ausstieg mit Zenyatta Mondatta',600,'T')],
  [S('Glatte Wand The Big Country',1600,'Steile Wand',8,92,5,3),S('Brüchiger Quarz und Hakenquergang',1850,'Quergang',8,92,4,2,fest='brüchig'),S('Überhängende Headwall mit Verschneidung',1935,'Verschneidung',8,100,4,2,markant=True),S('Letzte 300 Fuß mit Zenyatta','T','Riss',8,85,3,1)],
  [AAJ+'12198706000',CH+'6050',W+'116185557/lost-in-america'],
  'Bericht eines Erstbegehers im Jahrbuch. Genaue Lage der Zenyatta Mondatta nicht beschrieben.',[],stufe='C')

R('SHORTEST_STRAW','The Shortest Straw',1990,'Rick Lovelace (allein)','VI 5.8 A4, 15 Seillängen, rund 550 m',"V+ und A4",
  [('Einstieg in der flachen Verschneidung links des Zodiac',628,'F'),('Länge 3, ansteigender Quergang',626,1550),('Band in Länge 7',624,1700),('Großer loser Block, Länge 10',630,1820),('Dehnendes Dach, Länge 11',642,1875)]+von('ZODIAC',ab='Peanut Ledge'),
  [S('Dach und Kopfhaken',1550,'Dach und Überhang',8,95,4,2),S('Lose Längen und Rampe',1700,'Verschneidung',8,90,4,2,fest='brüchig'),S('Nieten, Cliffs und dehnendes Dach',1900,'Steile Wand',8,92,4,3)],
  [W+'107216299/the-shortest-straw',MB],
  'Länge für Länge belegt, mündet bei der Peanut Ledge in den Zodiac.',[],stufe='B')

F('Zenyatta Mondatta','VI 5.6 A4, Bridwell, Mayfield, Row 1981, 16 Seillängen','Einstieg am El Cap Pipe links vom Zodiac belegt, der Verlauf ist nicht beschrieben')
F('Native Son','VI 5.9 A4, Johnson und Shipley 1987, 17 Seillängen','nur Einstieg zwischen Highway to Hell und El Cap Tree und einzelne Längennamen')
F('Virginia','VI 5.8 A3, Bosque und Clance 1992, 7 Seillängen','nur eine kurze Einstiegsvariante zum Tangerine Trip')
F('Scorched Earth','VI 5.8 A4, Leavitt und Slater 1987, 15 Seillängen','kein Verlauf beschrieben')

# --- dritte Runde (24.12.2026)
R('GENESIS','Genesis',1989,'Eric Brand, Doug Englekirk','VI 5.11b A4+',"VII+ und A4+",
  von('NEW_DAWN',bis='Biwak')+[('El Cap Towers, Beginn der eigenen Linie',50,1740),('The Great Flood, Nietenleiter',65,1820),('Golden Corner mit Dach',85,1910)]+von('WALL_OF_EARLY_MORNING_LIGHT',ab='Wino'),
  [S('Kleines Dach und gebohrte Cliffstellen',1780,'Dach und Überhang',8,95,4,2),S('Dehnende Schuppe The Blade und The Great Flood',1850,'Steile Wand',8,90,4,3,fest='brüchig'),S('Nasse Platte und schwerste Länge',1900,'Steile Wand',8,88,5,3,markant=True),S('Golden Corner bis in die Wall of Early Morning Light',1960,'Verschneidung',8,92,4,2)],
  ['https://americanalpineclub.org/publications/aaj/north-america-united-states-california-yosemite-el-capitan-genesis-1989/',MB],
  'Bericht eines Erstbegehers: Zustieg über Armageddon und New Dawn, ab den El Cap Towers eigene Längen, Ende in der Wall of Early Morning Light. Untere Längen hier wie New Dawn.',[])

R('THE_PROPHET','The Prophet',2010,'Leo Houlding, Jason Pickles','VI 5.13d',"X",
  [('Einstieg mit Bad to the Bone',718,'F'),('Ende der fünf Längen mit Bad to the Bone',718,1610),("Devil's Dyno und Quergang",730,1770),('A1 Beauty',750,1830),("Obere Längen mit Eagle's Way",750,1890),('Ausstieg',750,'T')],
  [S('Lange gefährliche Längen',1770,'Steile Wand',8,88,5,0,gefahr=None),S('Seitsprung und Quergang',1830,'Quergang',8,90,5,0,markant=True),S('Feiner Riss A1 Beauty',1880,'Riss',8,92,4,2,markant=True),S("Letzte Längen mit Eagle's Way",'T','Riss',8,80,3,1)],
  ['https://climbing-history.org/climb/2309','https://www.planetmountain.com/en/news/interviews/leo-houlding-interview-after-the-prophet-on-el-capitan.html',MB],
  "Belegt: Beginn mit Bad to the Bone, Quergang, A1 Beauty und Ende mit Eagle's Way. Seitliche Lage geschätzt.",[],stufe='C')

F('Born Under a Bad Sign','VI 5.10 A5, Price und Washick 1979, 14 Seillängen','nur die Lage rechts der Lunar Eclipse ist genannt')
F('Lunar Eclipse','VI 5.7 A4, Barbella und Schneider 1982, 18 Seillängen','Einstieg rund 60 m hinter dem Zodiac belegt, der Verlauf ist nicht beschrieben')

# --- vierte Runde (24.12.2026)
AAJ85='https://americanalpineclub.org/publications/aaj/north-america-united-states-california-yosemite-yosemite-valley-1985/'
UKCN='https://www.ukclimbing.com/articles/page.php?id=16062'
HNQ='https://gripped.com/?p=39445'

R('HOCKEY_NIGHT','Hockey Night in Canada',1980,'Perry Beckham, Scott Flavelle, Dave Lane','VI 5.10 A3',"VI+ und A3",
  von('WALL_OF_EARLY_MORNING_LIGHT',bis='Einstieg')+[('Nach links auf Schuppen und Risse',172,1450),('The Blackhawk, hier abgebrochen und zurück',168,1700)]+von('MESCALITO',ab='Mittlere',bis='Mittlere')+von('WALL_OF_EARLY_MORNING_LIGHT',ab='Wino'),
  [S('Erste Länge der Wall of Early Morning Light und Linksquerung',1500,'Verschneidung',8,90,4,2),S('Bis zum Blackhawk',1750,'Steile Wand',8,92,4,2),S('Über die Mescalito hinüber',1960,'Steile Wand',8,90,4,2),S('Alte Dawn Wall nach oben','T','Riss',8,88,3,1)],
  [HNQ,MB],
  'Belegt: Beginn mit der ersten Länge der Wall of Early Morning Light, nach links bis zum Ende des Blackhawk, rund 18 m zurück, über die Mescalito in die alte Dawn Wall. Seillängenzahl nicht genannt. Ein Erstbegeher nennt die Route selbst eher einen Umbau als eine neue Route.',
  ['Seite geöffnet: '+HNQ+' (Hockey Night in Canada)'],stufe='C')

R('SPACE','Space',1985,'Charles Cole (allein)','VI 5.10 A4 (im Jahrbuch A5)',"VI+ und A4",
  [('Einstieg rechts der Mescalito',182,'F'),('Kopfhakenleiter am linken Rand der Nische',212,1420)]+von('MESCALITO',ab='Seagull',bis='Bismarck')+[('Obere eigene Längen links der Mescalito',135,2050),('Ausstieg',132,'T')],
  [S('Unterer Teil und Kopfhakenleiter',1450,'Dach und Überhang',8,95,4,2),S('Schräg zur Mescalito',1550,'Steile Wand',8,90,4,2),S('Gemeinsamer Mittelteil mit der Mescalito',1960,'Steile Wand',8,90,4,2),S('Eigener Ausstieg links','T','Steile Wand',8,90,4,2)],
  [AAJ85,UKCN,MB],
  'Belegt nur grob: beginnt rechts der Mescalito, hat den Mittelteil mit ihr gemeinsam und endet links von ihr. Die Kopfhakenleiter in Länge 3 an der Nische stammt aus einem Bericht zur Neptune. Wo genau sie in die Mescalito mündet, ist geschätzt.',
  ['Seite geöffnet: '+AAJ85+' (Space)','Seite geöffnet: '+UKCN+' (Space, Länge 3 und 8)'],stufe='C')

R('NEPTUNE','Neptune',2021,'Brandon Adams, Kristoffer Wickstrom','VI 5.10 A4, 22 Seillängen, rund 900 m',"VI+ und A4",
  [('Einstieg über die Platte der Wall of Early Morning Light',196,'F'),('Fuß von Space, linker Rand der Nische',206,1390)]+von('SPACE',ab='Kopfhaken',bis='Kopfhaken')
  +[('Länge 6, Stück der Dawn Direct',226,1520),('Länge 9, hinüber ins Gelände der Tempest',240,1650)]+von('SOUTH_SEAS',ab='The Rubber',bis='The Rubber')
  +[('Pillar of the Community, Länge 11',250,1750)]+von('PACIFIC_OCEAN_WALL',ab='Mittlere',bis='Island')+[('Every Man for Himself und Zyklopenauge, Länge 18',276,2020),('Ausstieg mit der Tempest',284,'T')],
  [S('Platte mit Haken und Pendel',1390,'Platte',7,75,4,4),S('Überhängende Kopfhakenleiter',1450,'Dach und Überhang',8,95,4,2),S('Dünne Ritzen und Cliffs',1800,'Steile Wand',8,90,5,3),S('Gemeinsame Längen mit der Pacific Ocean Wall',1950,'Steile Wand',8,90,4,2),S('Lose steile Längen und Ausstieg','T','Steile Wand',8,92,4,2,fest='brüchig')],
  [UKCN,MP+'120817875/neptune'],
  'Länge für Länge belegt aus dem Bericht eines Wiederholers: Platte, Space, Dawn Direct, Gelände der Tempest, South Seas, Pillar of the Community, Pacific Ocean Wall bis Island in the Sky, dann über Every Man for Himself und drei Längen der Tempest. Seitliche Lage geschätzt, die Tempest ist noch nicht eingetragen.',
  ['Seite geöffnet: '+MP+'120817875/neptune (Neptune)','Seite geöffnet: '+UKCN+' (Neptune)'])

# --- fuenfte Runde (24.12.2026, nur Suchtreffer, Seiten noch nicht geoeffnet)
CHD=CH+'6378';CHS=CH+'6381/the-shaft'

R('DIRECT_LINE','The Direct Line (Platinum Wall)',2017,'Rob Miller, Roby Rudolf','VI 5.13+, 39 Seillängen, rund 914 m',"X",
  von('THE_NOSE',bis='Einstieg')+[('Glatte Platten links der Nose',-58,1420)]+von('SALATH_WALL',ab='Half',bis='Half')+[('Standing Rock',-72,1700),('Triple Direct Ledge unter Camp IV',-38,1870),('Quergang unter dem Muir-Dach',-95,1900)]+von('MUIR_WALL',ab='Obere',bis='Obere')+[('Kante zwischen Muir Wall und Nose',-105,2060),('Ausstieg neben der Muir Wall',-122,'T')],
  [S('Lange technische Plattenlängen',1700,'Platte',8,85,5,4),S('Hinauf zum Triple Direct Ledge',1870,'Steile Wand',8,90,5,4),S('Schwerer Quergang unter dem Dach',1950,'Quergang',8,92,5,4,markant=True),S('Kante und Ausstieg','T','Steile Wand',8,92,5,4)],
  [AAJ+'13201214580',CHD,'https://explorersweb.com/first-female-free-ascent-of-el-capitans-platinum-wall/'],
  'Belegt: Beginn links der Nose, 22 Plattenlängen, über den Half Dollar und Standing Rock zum Triple Direct Ledge, obere Hälfte über die PreMuir oder The Shaft, gebohrte Längen an der Kante zwischen Muir und Nose. Seitliche Lage geschätzt.',
  ['The Direct Line Platinum Wall El Capitan Rob Miller pitches route description'],stufe='C')

R('THE_SHAFT','The Shaft',2001,'Tommy Caldwell, Nick Sagar','VI 5.13c, 33 Seillängen',"X",
  von('MUIR_WALL',bis='Obere')+[('Große Verschneidung als Umgehung der oberen Muir Wall',-145,2000),('Langer Quergang nach links',-178,2070)]+von('THE_SHIELD',ab='Ausstieg'),
  [S('Große Verschneidung mit losem Block',2030,'Verschneidung',8,92,4,2,fest='brüchig'),S('Langer Quergang nach links',2075,'Quergang',8,92,5,1,markant=True),S('Letzte Längen mit dem Shield','T','Riss',8,90,4,2)],
  [CHS,'https://www.planetmountain.com/en/news/climbing/much-mayr-and-guido-unterwurzacher-repeat-the-shaft-on-el-capitan-yosemite.html'],
  'Belegt: freie Variante der Muir Wall, umgeht deren obere Längen durch ein großes Verschneidungssystem, langer Quergang nach links, Ende mit den letzten Längen des Shield. Genaue Lage geschätzt.',
  ['The Shaft El Capitan 5.13c Caldwell Sagar Muir Wall variation pitches Shield headwall'],stufe='C')

R('PREMUIR','PreMuir',2007,'Rob Miller, Justen Sjong','VI 5.13c, 33 Seillängen',"X",
  von('MUIR_WALL',bis='Gray')+[('Eigene freie Längen neben der Muir Wall',-128,1880)]+von('THE_SHAFT',ab='Obere'),
  [S('Eigene schwere Längen',1950,'Steile Wand',8,92,5,2)],
  [CH+'5423','https://www.planetmountain.com/en/news/climbing/amity-warme-repeats-premuir-wall-el-capitan-yosemite.html'],
  'Belegt: folgt Längen der Muir Wall, von The Shaft und vom Shield, dazu eigene Längen im Grad 5.13. Wo die eigenen Längen liegen, ist geschätzt.',
  ['PreMuir El Capitan free route Sjong Miller follows Muir Wall pitches'],stufe='C')

R('SECRET_PASSAGE','The Secret Passage',2008,'Nicolas Favresse, Sean Villanueva','VI 5.13c, 15 Seillängen',"X",
  [("Einstieg mit Eagle's Way rechts des Zodiac",688,'F'),("Untere Längen mit Eagle's Way",700,1620),("Ende der Längen mit Eagle's Way",706,1720),('Feiner versteckter Riss, hinüber zur Bad to the Bone',722,1800),('Obere Längen mit Bad to the Bone',732,1880),('Ausstieg',736,'T')],
  [S("Steile Längen mit Eagle's Way",1720,'Riss',8,95,4,2),S('Feiner Riss The Secret Passage',1810,'Riss',8,95,5,2,markant=True),S('Längen mit Bad to the Bone','T','Steile Wand',8,95,5,2)],
  ['https://planetmountain.com/en/news/climbing/favresse-and-villanueva-discover-the-secret-passage-new-route-on-el-capitan-yosemite.html','https://www.ukclimbing.com/news/item.php?id=70070'],
  "Belegt: rechts nahe dem Zodiac, erst Eagle's Way, dann eigene Längen und die oberen Längen der Bad to the Bone, durchgehend überhängend. Eine Quelle nennt 2006 als Jahr. Lage geschätzt.",
  ['Secret Passage El Capitan Favresse Villanueva free route pitches Nose AAJ'],stufe='C')

R('LOST_IN_TRANSLATION','Lost in Translation',2006,'Nicolas Favresse, Ivo Ninov','V 5.12c R, 10 Seillängen, rund 400 m',"IX",
  [('Einstieg an der äußersten Ostwand',925,'F'),('Längen mit der Waterfall Route',934,1580),('Längen mit Get Whacked und Dark Star',944,1690),('Längen mit Chinese Water Torture',952,1770),('Ausstieg',948,'T')],
  [S('Weit gesicherte Längen an kleinen Klemmgeräten','T','Riss',8,88,4,2,gefahr=None)],
  ['https://www.ukclimbing.com/news/item.php?id=28814','https://www.planetmountain.com/en/news/climbing/favresse-and-ninov-lost-in-translation-on-el-capitan.html'],
  'Belegt: äußerste Ostwand, benutzt Längen der Waterfall Route, von Get Whacked, Dark Star und Chinese Water Torture, meist weit gesichert. Lage zwischen diesen Routen geschätzt. In den letzten Jahren gab es dort laut Forum einen Felssturz.',
  ['Lost in Translation El Capitan Favresse Ninov 2006 free route location'],stufe='C')

PMA='https://planetmountain.com/en/news/climbing/el-capitan-peter-zabrok-and-sean-warren-make-long-awaited-first-repeat-of-adrift-in-yosemite.html'
AAJH=AAJ+'12199922300'

R('ADRIFT','Adrift',1994,'Steve Quinlan, Paul Pritchard','VI 5.11 A3+, rund 1000 m',"VII und A3",
  von('DAWN_WALL',bis='Länge 7')+[('Schräge Schwächezone nach rechts',195,1680),('Querung über die Pacific Ocean Wall Seite',238,1760)]+von('PACIFIC_OCEAN_WALL',ab='Mittlere'),
  [S('Schräg nach rechts oben',1800,'Quergang',8,92,4,2,markant=True),S('Obere Längen der Pacific Ocean Wall','T','Steile Wand',8,90,4,2)],
  [PMA,'https://gripped.com/?p=21356'],
  'Belegt von einem Erstbegeher: die ersten 8 Längen der heutigen freien Dawn Wall, dann an einer schrägen Schwäche nach rechts zur Pacific Ocean Wall. Dass mit Free Dawn die Dawn Wall gemeint ist, ist angenommen. Eine Liste nennt 1995 statt 1994.',
  ['Adrift El Capitan 1995 Pritchard Quinlan new route American Alpine Journal'],stufe='B')

R('HEAVY_METAL','Heavy Metal and Tinker Toys',1998,'Boulos Ayad, Jim Bridwell, Tyson Hausdoerffer','VI 5.9 A4+, 19 Seillängen',"V+ und A4",
  [('Einstieg rund 10 m rechts der Continental Drift',342,'F'),('Erste Längen, meist nach rechts',385,1520),('Lose Schuppen und Kupferköpfe',432,1640),('Zurück zum Gulf Stream',470,1730)]+von('ATLANTIC_OCEAN_WALL',ab='Boston'),
  [S('Ernste erste Länge mit Sturz zum Boden',1520,'Steile Wand',8,92,4,2,markant=True,gefahr=None),S('Nach rechts über lose Schuppen',1780,'Quergang',8,90,4,2,fest='brüchig'),S('Mit Atlantic Ocean Wall und New Jersey Turnpike','T','Steile Wand',8,90,4,2)],
  [AAJH,AAJ85],
  'Belegt: beginnt rund 10 m rechts von Wyoming Sheep Ranch und Continental Drift, 11 eigene Längen meist nach rechts, dann 2 Längen Atlantic Ocean Wall und der New Jersey Turnpike bis oben. Seitliche Lage geschätzt.',
  ['Gerberding El Capitan new route Gulf Stream Kaos Heavy Metal and Tinker Toys Every Man for Himself AAJ','Gulf Stream El Capitan Gerberding 1999 New Jersey Turnpike Boston Tea Party route'])
F('Slacker’s Toil','VI 5.9 A5, Jim Beyer 2001, gut vier Seillängen Variante','laut Jahrbuch eine Variante zu Surgeon General und Lunar Eclipse, Verlauf nicht beschrieben')
F('Welcome to Afghanistan','A4 bis A5, Jim Bridwell, rund 10 Seillängen','im Jahrbuch nur ganz rechts an der Wand genannt, Verlauf nicht beschrieben')

R('READY_TO_GO','Ready to Go',2018,'Jim Beyer (allein)','VI A6, 16 Seillängen',"A3+",
  [('Einstieg rechts der Lurking Fear',-605,'F'),('Hinüber nach links zur Mirage',-645,1700)]+von('MIRAGE',ab='Dehnender',bis='Dach und')+[('Zurück nach rechts zum West Buttress',-625,2020)]+von('WEST_BUTTRESS',ab='Thanksgiving'),
  [S('Eigene Längen bis zur Mirage',1780,'Platte',8,80,5,3),S('Gemeinsame Längen mit der Mirage',1940,'Verschneidung',8,88,4,2),S('Querung zum West Buttress',2085,'Quergang',8,85,5,3),S('Ausstieg mit dem West Buttress','T','Riss',7,75,3,2)],
  [AAJ+'13201215024'],
  'Belegt: beginnt rechts der Lurking Fear (5.7 C2), teilt in der Wandmitte mehrere Längen mit der Mirage, endet auf dem West Buttress. Lage der Querungen geschätzt.',
  ['Bellagio El Capitan Schneider 2019 Mirage Lurking Fear new route pitches'],stufe='C')

R('MEDITERRANEO','Mediterraneo',1982,'José Luis, Miguel Angel, Carlos und Javier Gallego','VI 5.10 A5',"VII und A5",
  [('Einstieg zwischen Magic Mushroom und Salathé',-120,'F'),('Unterer Teil zwischen Magic Mushroom und Salathé',-108,1500),('Höhe der Mammoth Terraces',-103,1650),('Hinauf, noch links der Muir Wall',-112,1730),('Hinüber nach rechts zwischen Muir Wall und Nose',-62,1860),('Oberer Teil zwischen Muir Wall und Nose',-58,1990),('Ausstieg',-60,'T')],
  [S('Untere Wand zwischen den Nachbarrouten',1650,'Steile Wand',8,85,5,3),S('Mittlerer Teil und Querung nach rechts',1860,'Quergang',8,90,5,2),S('Obere Wand links der Nose','T','Riss',8,90,4,2)],
  [AAJ+'12198417102'],
  'Belegt durch das Jahrbuch: unten zwischen Magic Mushroom und Salathé, oben zwischen Muir Wall und Nose. Wo genau dazwischen und wo die Querung liegt, ist geschätzt.',
  ['AAJ 1984 El Capitan False Shield Bermuda Dunes Cole Schneider new route Southwest face'],stufe='C')

R('EPHEMERON','Ephemeron',2018,'Brandon Adams, Kristoffer Wickstrom','VI 5.10 A4, 22 Seillängen',"VI+ und A4",
  [('Eigener Einstieg rechts der Nose',75,'F'),('Zwei Längen mit Central Scrutinizer',35,1455),('Wand des Dolt Tower',14,1615),('Jardine Traverse an der Nose',-14,1765),('Länge vor der Eagle Ledge',-30,1815)]+von('THE_NOSE',ab='Camp IV',bis='Camp IV')+[('Um das Great Roof herum',8,1955)]+von('THE_NOSE',ab='Camp V',bis='Camp V')+von('MEDITERRANEO',ab='Oberer',bis='Oberer')+[('Neues Gelände zum Ausstieg',-48,'T')],
  [S('Eigene Längen am Einstieg',1455,'Steile Wand',8,85,5,3),S('Längen mit Central Scrutinizer und Dolt Tower',1615,'Steile Wand',8,88,5,2),S('Dünne Ritzen bis Camp IV',1895,'Riss',8,90,5,2),S('Rechts um das Great Roof',2005,'Dach und Überhang',8,95,4,2,markant=True),S('Obere Längen zum Ausstieg','T','Steile Wand',8,90,4,2)],
  [AAJ+'13201214977','https://americanalpineclub.org/publications/aaj/el-capitan-ephemeron/','https://gripped.com/?p=25203'],
  'Belegt: eigener Einstieg rechts der Nose, nach rund 500 Fuß zwei Längen mit Central Scrutinizer, Dolt Tower, Jardine Traverse, Camp IV, um das Great Roof zum Camp V, dort verlässt sie die Nose, folgt Mediterraneo und geht durch neues Gelände zum Gipfel. Die Lage der oberen Längen ist geschätzt.',
  ['Ephemeron El Capitan Adams Wickstrom pitches Dolt Tower Camp V finish','Seite geöffnet: https://americanalpineclub.org/publications/aaj/el-capitan-ephemeron/ (Ephemeron)'],stufe='C')

R('IRON_HAWK','Iron Hawk',1978,'Dale Bard, Ron Kauk','VI 5.10 A4, rund 600 m',"VI+ und A4",
  von('ATLANTIC_OCEAN_WALL',bis='El Cap Tree')+[('Erste fünf Längen nach Westen',476,1690),('Mittlere Wand, vier Längen nach Westen',458,1845),('Wieder nach Osten',484,1915)]+von('ATLANTIC_OCEAN_WALL',ab='Obere'),
  [S('Ansteigende Querung nach Westen',1690,'Quergang',8,90,4,2),S('Steile mittlere Wand',1845,'Steile Wand',8,92,5,2),S('Längen zurück nach Osten',1960,'Riss',8,90,4,2),S('Platten zum Ausstieg','T','Platte',7,65,4,0)],
  ['https://gripped.com/?p=40751',SP],
  'Belegt: die ersten fünf Längen queren nach Westen, in der Wandmitte nochmals vier Längen nach Westen, dann nach Osten. Zustieg über den El Cap Tree, oberer Teil gemeinsam mit der Atlantic Ocean Wall. Maße geschätzt.',
  ['Iron Hawk El Capitan route description pitches El Cap Tree traverse Bard Kauk','Seite geöffnet: https://gripped.com/?p=40751 (Iron Hawk)'],stufe='C')

F('Bellagio','VI 5.9+ R A4, Steve Schneider 2019','nur die Lage zwischen Mirage und Lurking Fear ist genannt')


R('TEMPEST','Tempest',1993,'Hornibrook, Lloyd, Jarrett','VI 5.8 A4+, 20 Seillängen',"A3+",
  [('Einstieg zwischen Mescalito und Pacific Ocean Wall',216,'F'),('Untere glatte Wand',224,1545)]+von('NEPTUNE',ab='Länge 9',bis='Länge 9')+[('Mittlere Wand zwischen den Nachbarrouten',232,1850),('Obere Wand, hinüber über die Pacific Ocean Wall',262,1995)]+von('NEPTUNE',ab='Ausstieg'),
  [S('Glatte überhängende untere Wand',1650,'Steile Wand',8,95,5,2),S('Mittlere Wand',1850,'Steile Wand',8,95,5,2),S('Obere Wand und Querung',1995,'Quergang',8,92,5,2),S('Letzte drei Längen, auch von Neptune genutzt','T','Riss',8,90,4,2)],
  ['https://planetmountain.com/en/news/alpinism/el-cap-tempest-repeated.html',MP+'120817875/neptune'],
  'Belegt: zwischen Pacific Ocean Wall und Mescalito, 20 Längen an der rund 95 Grad steilen glatten Wand, Neptune nutzt Gelände um Länge 9 und die letzten Längen. Der Verlauf dazwischen ist geschätzt.',
  ['AAJ 1993 El Capitan Tempest Hornibrook Lloyd Jarrett new route Pacific Ocean Wall Mescalito','Seite geöffnet: '+MP+'120817875/neptune (Neptune)'],stufe='C')

F('Verano Magico','VI 5.10 A4, Gallego 1985','nicht beschrieben, laut climbing-history undokumentiert und nie wiederholt')
F('Cardiac Arrest','VI 5.8 A3, Tippett 2025','bekannt ist nur, dass sie teilweise wie Verano Magico verläuft')

F('Dorn Direct','VI 5.9 A4, Yaniro und Olevsky 1977','in den Routenlisten genannt, ein Verlauf wurde nicht gefunden')
F('False Shield','VI 5.9 A4, Charles Cole 1984','laut SuperTopo-Liste eine Variante, ein Verlauf wurde nicht gefunden')
F('Turning Point','VI 5.11 A4+, Steve Grossman 1984','im SuperTopo-Forum nur Entstehung und einzelne Stellen der unteren Längen, keine Lage an der Wand')
F('Competitive Edge (The Real Nose)','VI 5.10+ A4, Cole und Grossman 1984','in den Routenlisten genannt, ein Verlauf wurde nicht gefunden')
F('The Central Scrutinizer','VI 5.11c A4+, Grossman und Ladin 1988','nur bekannt, dass Ephemeron rechts der Nose zwei Längen mit ihr teilt')
F('Kaos','VI 5.7 A4+, Gerberding und Bengston 1993','rockclimbing.com nennt nur Südostwand, 16 Längen und dünnes Nageln')

R('EVERY_MAN_FOR_HIMSELF','Every Man for Himself',1999,'Mark Bowling, Steve Gerberding, Scott Stowe','VI 5.8 A3',"A2",
  [('Einstieg rechts von Gollum, zwischen den zwei Nachbarrouten',300,'F')]+von('PACIFIC_OCEAN_WALL',ab='Untere',bis='Untere')+[('Hinüber Richtung North America Wall',335,1700),('Zurück zwischen beiden Routen',305,1850)]+von('PACIFIC_OCEAN_WALL',ab='Island'),
  [S('Unterer Teil bis zur Pacific Ocean Wall',1600,'Steile Wand',7,88,4,2),S('Schlängeln zwischen den Nachbarrouten',1850,'Quergang',7,92,4,2),S('Oberer Teil zurück zur Pacific Ocean Wall','T','Riss',7,90,3,2)],
  [AAJ+'12200016902'],
  'Belegt: beginnt rechts von Gollum und schlängelt sich durch Pacific Ocean Wall und North America Wall. Welche Längen wo liegen, ist geschätzt. Die Routenlisten nennen 5.9 A4.',
  ['Allied Forces El Capitan Wiik 1999 new route','Gerberding El Capitan new route Gulf Stream Kaos Heavy Metal and Tinker Toys Every Man for Himself AAJ'],stufe='C')


R('ATLANTIS','Atlantis',2005,'David Turner (allein)','VI 5.9 A4',"A3+",
  [('Einstieg in der Nische links der Block Party',228,'F'),('Oberkante der Nische nach zwei Längen',228,1430)]+von('SOUTH_SEAS',ab='The Great White',bis='The Great White')+von('SPACE',ab='Molar',bis='Molar')+[('Bobo Ledge',190,1840)]+von('PACIFIC_OCEAN_WALL',ab='Island',bis='Island')+[('Links am Black Tower',264,2030)]+von('PACIFIC_OCEAN_WALL',ab='Ausstieg'),
  [S('Aus der Nische',1430,'Verschneidung',8,90,4,2),S('Bis unter den Great White Shark',1640,'Steile Wand',8,92,4,2),S('Schlüsselstelle nach links und drei Längen mit Space',1660,'Quergang',8,95,4,2,markant=True),S('Neues Gelände zum Bobo Ledge',1840,'Steile Wand',8,92,4,2),S('Zur Island in the Sky und links am Black Tower hinaus','T','Riss',8,90,4,2)],
  ['https://americanalpineclub.org/publications/aaj/north-america-united-states-california-yosemite-valley-el-capitan-atlantis-porcelain-wall-house-of-cards/'],
  'Belegt: Start in der Nische links der Block Party, unter dem Great White Shark der South Seas nach links zu Space, drei Längen dort, Bobo Ledge bei zwei Dritteln, Island in the Sky, links am Black Tower hinaus. Teilt auch einige Längen mit Tempest, welche ist nicht genannt. Lage dazwischen geschätzt.',
  ['Seite geöffnet: https://americanalpineclub.org/publications/aaj/north-america-united-states-california-yosemite-valley-el-capitan-atlantis-porcelain-wall-house-of-cards/ (Atlantis)'],stufe='B')

F('Block Party','VI 5.9 A4, David Turner 2005','bekannt ist nur, dass sie in der Nische rechts neben Atlantis liegt')

R('ALLIED_FORCES','Allied Forces',1999,'Mark Bowling, Steve Gerberding, Al Swanson','VI 5.9 A3',"A2",
  [('Einstieg links der Mirage in der El Cap Gully',-712,'F'),('Untere eigene Längen',-708,1800)]+von('MIRAGE',ab='Dach und',bis='Dach und')+[('Gerade hinauf, nun rechts der Mirage',-678,2040),('Ausstieg',-680,'T')],
  [S('Eigene Längen links der Mirage',1900,'Platte',7,82,4,2),S('Rund 30 m gemeinsam mit der Mirage',1945,'Verschneidung',7,88,3,1),S('Gerade zum Ausstieg','T','Steile Wand',7,85,3,2)],
  ['https://americanalpineclub.org/publications/aaj/north-america-contiguous-united-states-california-yosemite-valley-various-activity/'],
  'Belegt: beginnt links der Mirage, teilt hoch oben rund 100 Fuß mit ihr, geht dann gerade hinauf und endet rechts davon. Maße geschätzt.',
  ['Allied Forces El Capitan Wiik 1999 new route','Seite geöffnet: https://americanalpineclub.org/publications/aaj/north-america-contiguous-united-states-california-yosemite-valley-various-activity/ (Allied Forces)'],stufe='B')

R('DARK_STAR','Dark Star',1999,'Jim Bridwell, Giovanni Groaz','VI 5.10 A5, 10 Seillängen',"A3+",
  [('Einstieg zwischen Chinese Water Torture und East Buttress',860,'F'),('Mittlere Längen',865,1700),('Ausstieg',870,'T')],
  [S('Erste Länge, die Schlüsselstelle',1560,'Steile Wand',8,88,5,2,markant=True),S('Weitere Längen rechts an der Wand','T','Riss',8,85,4,2)],
  ['https://americanalpineclub.org/publications/aaj/north-america-contiguous-united-states-california-yosemite-valley-various-activity/'],
  'Belegt: zehn Längen zwischen Chinese Water Torture und East Buttress, die erste Länge ist die schwerste. Wo genau dazwischen die Linie liegt, ist geschätzt.',
  ['Allied Forces El Capitan Wiik 1999 new route','Seite geöffnet: https://americanalpineclub.org/publications/aaj/north-america-contiguous-united-states-california-yosemite-valley-various-activity/ (Dark Star)'],stufe='C')

R('NEW_JERSEY_TURNPIKE','New Jersey Turnpike',1977,'Hawkins, Ron Kauk, Dale Bard, Burton','VI 5.10 A4',"VI+ und A4",
  [('Einstieg beim Footstool, rechts von Heavy Metal',362,'F'),('Untere Wand',415,1610)]+von('HEAVY_METAL',ab='Zurück zum',bis='Zurück zum')+von('ATLANTIC_OCEAN_WALL',ab='Boston'),
  [S('Untere Längen ab dem Footstool',1610,'Steile Wand',8,90,4,2),S('Nach rechts zum Treffpunkt mit Heavy Metal',1780,'Riss',8,90,4,2),S('Obere acht Längen, später auch Atlantic Ocean Wall','T','Steile Wand',8,88,4,2)],
  [AAJH,AAJ85,AAJ+'12199901800'],
  'Belegt: Die oberen acht Längen nutzt auch die Atlantic Ocean Wall, Heavy Metal kommt von links dazu, Einstiegsbereich am Footstool. Der untere Verlauf ist geschätzt.',
  ['New Jersey Turnpike El Capitan 1977 Kauk Bard Hawkins Burton route starts pitches','Gulf Stream El Capitan Gerberding 1999 New Jersey Turnpike Boston Tea Party route'],stufe='C')

MPF='https://www.mountainproject.com/forum/message/'
ZAB='Zabrok big wall porn post El Cap photos Surgeon General Sheep Ranch Sticky Rice pitches'

R('BAD_SEED','Bad Seed',1988,'Bill Russell, Troy Johnson','VI 5.9 A4',"VI und A4",
  [('Einstieg kurz rechts des Zodiac',668,'F'),('Hakenquergang Skid Row',690,1600),('Rampen der Länge Time Bomb',702,1690),("Quergang unter dem Devil's Brow",726,1770)]+von('THE_PROPHET',ab='A1 Beauty'),
  [S('Flacher, schuttiger Einstieg',1520,'Leichter Fels',6,65,3,2),S('Hakenquergang Skid Row',1620,'Quergang',8,90,5,3),S('Lose Schuppen und Rampen bis Time Bomb',1720,'Steile Wand',8,90,5,3,fest='brüchig',markant=True),S("Quergang unter dem Dach Devil's Brow",1800,'Dach und Überhang',8,95,4,2,markant=True),S("A1 Beauty und Ende mit Eagle's Way",'T','Riss',8,88,4,2)],
  [MPF+'124751908',MPF+'124752343',MPF+'124745639'],
  "Belegt: Beginn kurz rechts vom Zodiac über flachen Fels, Hakenquergang in Länge 5, lose Schuppen in Länge 6, Rampen in Länge 7, Quergang unter dem Devil's Brow in Länge 9, dann A1 Beauty mit Eagle's Way. Seitliche Lage und Höhen geschätzt.",
  ['Bad Seed El Capitan 1988 Russell Troy Johnson aid route',ZAB,'Bad to the Bone El Capitan A4 Smith Painkiher pitches','Seite geöffnet: https://www.mountainproject.com/forum/message/124745639 (Bad Seed)'])

R('BAD_TO_THE_BONE','Bad to the Bone',1984,'Jay Smith, Lidija Painkiher','VI 5.9+ A4',"VI und A4",
  von('THE_PROPHET',bis='Ende der fünf')+von('SECRET_PASSAGE',ab='Feiner'),
  [S('Untere fünf Längen, später vom Prophet genutzt',1610,'Steile Wand',8,88,5,2),S('Mittlere Wand',1810,'Riss',8,92,5,2),S('Obere Längen, später von The Secret Passage genutzt','T','Steile Wand',8,95,5,2,markant=True)],
  ['http://publications.americanalpineclub.org/articles/12198519304','http://www.supertopo.com/climbers-forum/1634712/Leo-Houlding-Jason-Pickles-on-The-Prophet'],
  "Belegt: die Linie liegt zwischen Eagle's Way und Born Under a Bad Sign, The Prophet folgt ihr unten fünf Längen, The Secret Passage nutzt ihre oberen Längen. Der mittlere Teil und die Maße sind geschätzt.",
  ['Bad to the Bone El Capitan A4 Smith Painkiher pitches','Bad Seed El Capitan 1988 Russell Troy Johnson aid route',ZAB],stufe='C')

R('WYOMING_SHEEP_RANCH','Wyoming Sheep Ranch',1984,'John Barbella, Rob Slater','VI 5.8 A4',"V+ und A4",
  [('Einstieg neben der Continental Drift',332,'F'),('Leiter nach rechts in Länge 4',352,1520)]+von('NORTH_AMERICA_WALL',ab='Calaveras',bis='Calaveras')+von('SEA_OF_DREAMS',ab='Mittlere',bis='Obere')+von('NORTH_AMERICA_WALL',ab='Cyclops'),
  [S('Feine Haken und Quergang in den ersten Längen',1620,'Quergang',8,85,5,3),S('Welcome to Wyoming und Gumbie’s Gallows',1800,'Steile Wand',8,90,5,3,markant=True),S('Splittriger Fels beim Blue Room und glatte Wand',2000,'Steile Wand',8,92,5,3,fest='brüchig'),S('Cyclops Eye und das Dach darüber',2060,'Dach und Überhang',8,98,4,2,markant=True),S('Letzte Längen mit Sea of Dreams','T','Riss',7,85,3,2)],
  ['https://olivertippett.substack.com/p/alone-on-the-ranch','https://www.summitpost.org/mountain/150993'],
  'Belegt durch einen Alleinbegeher: Leiter nach rechts in Länge 4, Calaveras Ledge in Länge 7, beim Blue Room neben Sea of Dreams, Cyclops Eye, Dach, Igloo, oben Sea of Dreams. Seitliche Lage und Höhen geschätzt.',
  ['Wyoming Sheep Ranch El Capitan Barbella Slater route Calaveras Cyclops Eye',ZAB,'Seite geöffnet: https://olivertippett.substack.com/p/alone-on-the-ranch (Wyoming Sheep Ranch)'])

R('GULF_STREAM','Gulf Stream',1993,'Steve Gerberding, John Harpole, Jay Smith','VI 5.9 A4, 17 Seillängen',"VI und A4",
  [('Einstieg links vom alten Start der Atlantic Ocean Wall',480,'F'),('Feine Strukturen am Ostrand der Nordamerikakarte',474,1600)]+von('HEAVY_METAL',ab='Zurück',bis='Zurück')+von('ATLANTIC_OCEAN_WALL',ab='Einmündung',bis='Einmündung')+[('Eigene Längen zum Ausstieg',478,1980),('Ausstieg',476,'T')],
  [S('Feine Haken am Ostrand der Nordamerikakarte',1750,'Steile Wand',8,90,5,3,markant=True),S('Gemeinsame Längen mit Atlantic Ocean Wall',1900,'Steile Wand',8,90,4,2),S('Eigene Längen zum Ausstieg','T','Steile Wand',8,88,4,2)],
  ['https://americanalpineclub.org/publications/aaj/north-america-united-states-california-el-capitan-gulf-stream-new-route-on-the-east-face/','https://www.summitpost.org/mountain/150993'],
  'Belegt: weitgehend eigene Linie am Ostrand der North America Wall, mündet über der 14. Sicherung in die Atlantic Ocean Wall und verlässt sie an der 18. Sicherung. Seitliche Lage und Höhen geschätzt.',
  ['Gulf Stream El Capitan Gerberding Harpole route North America Wall','Seite geöffnet: https://americanalpineclub.org/publications/aaj/north-america-united-states-california-el-capitan-gulf-stream-new-route-on-the-east-face/ (Gulf Stream)'])

R('STICKY_RICE','Sticky Rice',2003,'K. Lee, K. Kim','VI 5.6 A4',"V und A4",
  [('Einstieg links vom Tangerine Trip',528,'F'),('Großes Band des El Cap Tree',518,1565),('Lose Schuppen zum Pfeiler',528,1650),('Dokdo Flake',536,1760)]+von('TANGERINE_TRIP',ab='Mittlere'),
  [S('Dach und Hakenquergang zum Band',1565,'Quergang',8,90,5,3),S('Lose Schuppen und gehauene Kopferleitern',1760,'Steile Wand',8,92,4,3,fest='brüchig'),S('Ende der eigenen Längen',1850,'Steile Wand',8,90,4,3),S('Obere Hälfte mit Tangerine Trip','T','Riss',8,88,4,2)],
  ['https://olivertippett.substack.com/p/pushing-the-worst-route-on-el-cap'],
  'Belegt durch die Wiederholer: acht eigene Längen, dabei ein Stück auf der Route El Cap Tree, dann Einmündung in den Tangerine Trip bis zum Ausstieg. Lage und Höhen geschätzt.',
  ['Sticky Rice El Capitan route location pitches Kevin Lee 2003',ZAB,'Seite geöffnet: https://olivertippett.substack.com/p/pushing-the-worst-route-on-el-cap (Sticky Rice)'])

F('Plastic Surgery Disaster','VI 5.8 A5, Eric Kohl 1991, 13 Seillängen','belegt ist nur, dass sie am Dach Devil’s Brow vorbeiführt, Einstieg und Verlauf sind nicht beschrieben')
F('Surgeon General','VI 5.9 A5, Kohl und Shipley 1990','Verlauf nicht beschrieben, nur einzelne Beobachtungen von unten')
F('Waterfall Route','Teske und Polk 1975','liegt laut Forumsbericht unter dem Wasserfall Horsetail, Verlauf nicht beschrieben')

AAJP='https://americanalpineclub.org/publications/aaj/'
NQ='American Alpine Journal 1998 Yosemite new El Capitan routes Hollinger Disorderly Conduct Highway to Hell'

R('QUO_VADIS','Quo Vadis',2002,'Jacek Czyż (allein)','VI 5.9+ A4+, 22 Seillängen, rund 900 m',"VI und A4",
  [('Einstieg zwischen Muir Wall und Dorn Direct',-62,'F'),('Schlüssellänge 6 an Cliffs',-75,1520),('Rechts an den Mammoth Terraces vorbei',-88,1660),('Erste Kreuzung der Muir Wall',-122,1800),('Zweite Kreuzung der Muir Wall',-112,1950),('Hohe Wand',-128,2080),('Ausstieg über das letzte Dach',-142,'T')],
  [S('Pendel und Cliffs der Schlüssellänge',1550,'Steile Wand',8,88,5,3,markant=True),S('Weit gesicherte Längen bis zu den Mammoth Terraces',1700,'Steile Wand',8,88,5,3),S('Mittlere Wand mit Kreuzungen der Muir Wall',1950,'Riss',8,90,4,2),S('Obere Wand',2090,'Steile Wand',8,92,4,2),S('Direktausstieg und letztes Dach','T','Dach und Überhang',8,95,4,2)],
  ['https://www.mountainproject.com/route/106683500/quo-vadis'],
  'Belegt: Einstieg zwischen Muir Wall und Dorn Direct, an den Mammoth Terraces vorbei, noch mehrmals über die Muir Wall, Ausstieg im Dach. Die Lage dazwischen und die Höhen sind geschätzt.',
  ['Quo Vadis El Capitan Czyz route pitches start','Seite geöffnet: https://www.mountainproject.com/route/106683500/quo-vadis (Quo Vadis)'],stufe='C')

R('DISORDERLY_CONDUCT','Disorderly Conduct',1998,'Warren Hollinger, Miles Smart, Bart Groendycke','VI 5.9 A4+, 22 Seillängen',"VI und A4",
  von('NEW_DAWN',bis='Biwak')+[('Über dem Boot Flake, links von Genesis hinaus',35,1810),('Eigene steile Längen',45,1930)]+von('WALL_OF_EARLY_MORNING_LIGHT',ab='Obere Dihedrals'),
  [S('Gemeinsame Längen mit New Dawn',1660,'Riss',7,90,3,2),S('Eigene Längen über dem Boot Flake',1950,'Steile Wand',8,92,5,3,markant=True),S('Obere Längen zum Ausstieg','T','Verschneidung',8,90,4,2)],
  [AAJP+'north-america-united-states-california-yosemite-valley-various-activity/','https://www.ukhillwalking.com/logbook/hills/el_capitan_ca_yosemite_and_tuolumne-8023/disorderly_conduct-709948'],
  'Belegt: teilt Längen mit New Dawn und zweigt über dem Boot Flake links von Genesis ab. Der obere Teil ist geschätzt.',
  [NQ,'Ned’s Excellent Adventure Disorderly Conduct El Capitan Hollinger 1998 routes','Seite geöffnet: '+AAJP+'north-america-united-states-california-yosemite-valley-various-activity/ (Disorderly Conduct)'],stufe='C')

R('HIGHWAY_TO_HELL','Highway to Hell',1998,'Gabor Berecz, Thomas Tivadar','VI 5.9 A5',"VI und A5",
  [('Einstieg nahe Iron Hawk',496,'F'),('The Guillotine, erste Länge',494,1520),('Sieben eigene Längen',488,1700)]+von('ATLANTIC_OCEAN_WALL',ab='Boston'),
  [S('The Guillotine',1520,'Steile Wand',8,92,5,3,markant=True),S('Eigene Längen in natürlichen Strukturen neben Iron Hawk',1780,'Riss',8,92,5,2),S('Mit Atlantic Ocean Wall zum Ausstieg','T','Steile Wand',8,90,4,2)],
  [AAJP+'north-america-united-states-california-yosemite-valley-el-capitan-highway-to-hell/'],
  'Belegt: nahe Iron Hawk, sieben neue Längen, mündet nahe der 11. Sicherung in die Atlantic Ocean Wall. Seitliche Lage und Höhen geschätzt.',
  [NQ,'Seite geöffnet: '+AAJP+'north-america-united-states-california-yosemite-valley-el-capitan-highway-to-hell/ (Highway to Hell)'],stufe='C')

R('EAGLES_WAY',"Eagle's Way",1976,'Mark Chapman, Mike Graham, Orey','VI 5.8 A3, 14 Seillängen, rund 515 m',"VI- und A3",
  von('SECRET_PASSAGE',bis='Ende')+von('THE_PROPHET',ab='A1 Beauty'),
  [S('Freie und technische Quergänge unten',1620,'Quergang',7,80,3,1),S('Steile Headwall mit dünnen Rissen',1800,'Riss',8,95,4,2,markant=True),S('C1 Beauty und Ausstieg','T','Riss',8,88,3,1)],
  ['https://mountainproject.com/route/117712929/eagles-way'],
  "Belegt: rechts vom Zodiac, große Strukturen rechts außen an der Wand, steile Headwall, Splitterriss C1 Beauty. Gleiche Punkte wie bei The Secret Passage und The Prophet, seitliche Lage geschätzt.",
  ['Seite geöffnet: https://mountainproject.com/route/117712929/eagles-way (Eagle\'s Way)'],stufe='C')

F('Nightmare on California Street','VI 5.10 A5, Gardner und Hollinger 1998','laut Jahrbuch zwischen Sea of Dreams und Wyoming Sheep Ranch, die Längen sind nicht beschrieben')
F('Ned’s Excellent Adventure','VI 5.10 A4+, Law und Hollinger 1998','ein Begeher stieg von dort in Lost in America um, der Verlauf ist nicht beschrieben')
F('Martyr’s Brigade','VI 5.11 A5, Jim Beyer 2002','nur Berichte über abgeschlagene Haken an der Wall of Early Morning Light, Verlauf nicht beschrieben')
F('Bermuda Dunes','VI 5.11c A4+, Schneider und Barbella 1984','nur bekannt, dass Freerider das Stück Monster Offwidth von ihr nutzt')
F('Heartland','VI 5.10 A4+, Barbella und Brand 1987','in den Routenlisten genannt, ein Verlauf wurde nicht gefunden')
F('Ring of Fire','VI 5.10 A5, Smith und Jensen 1996','in den Routenlisten genannt, ein Verlauf wurde nicht gefunden')
F('Pacemaker','VI 5.9 A4, Bosque, Corbett, Barnett und Siler 1982','in den Routenlisten genannt, ein Verlauf wurde nicht gefunden')
F('On the Waterfront','VI 5.9 A4, Bosque, Corbett und Schneider 1986','nur Namen einzelner Längen gefunden, keine Lage')
F('High Plains Dripper','VI 5.11 A5, Kohl und Humphrey 1989','nur Namen einzelner Längen und ein Verweis auf eine Handskizze an der Südostwand')
F('Pressure Cooker','VI 5.10 A4, Eric Kohl 1990','nur Namen einzelner Längen gefunden, keine Lage')
F('Get Whacked','VI 5.10 A5, Eric Kohl 1992','nur Name und Grad in den Routenlisten')
F('Hamas Fights for Freedom','VI 5.9 A5+, Jim Beyer 2014','in den Routenlisten genannt, ein Verlauf wurde nicht gefunden')
F('Chinese Water Torture','VI 5.11 A4, McConachie und J. Smith 1981','nur als Nachbar von Dark Star ganz rechts genannt, Verlauf nicht beschrieben')
F('Snake','Franek und Walace 1983','nur der Name in einer Routenliste')
F('Iron-Son','Variante','nur als Verbindung von Iron Hawk und Native Son genannt')

# Nachgetragene eigene Suchen (24.12.2026), nur wirklich ausgefuehrte Suchen
SUCHEN_NACH = {
  'Wings of Steel': ['Wings of Steel El Capitan pitches topo Great Slab'],
  'Triple Direct': ['Triple Direct El Capitan pitches topo Salathe Muir Nose link'],
  'Flight of the Albatross': ['Flight of the Albatross El Capitan pitches route description'],
  'Grape Race': ['Grape Race El Capitan route pitches Tribal Rite approach Porter Johnson'],
  'New Dawn': ['New Dawn El Capitan pitches topo trip report Porter'],
  'South Seas': ['South Seas El Capitan Bridwell route pitches Great White Shark'],
  'El Niño': ['El Niño El Capitan free route pitches topo North America Wall variation Huber'],
  'Continental Drift': ['Continental Drift El Capitan route pitches description Footstool'],
  'Atlantic Ocean Wall': ['Atlantic Ocean Wall El Capitan pitches topo trip report'],
  'Aurora': ['Aurora El Capitan Mayfield Child route pitches trip report'],
  'Lost in America': ['Lost in America El Capitan route pitches description'],
  'The Shortest Straw': ['The Shortest Straw El Capitan route pitches trip report'],
  'Genesis': ['Genesis El Capitan Englekirk Brand route topo pitches'],
  'The Prophet': ['The Prophet El Capitan Houlding pitches description'],
  'Hockey Night in Canada': ['Hockey Night in Canada El Capitan route pitches Zabrok'],
  'Space': ['Space route El Capitan A4 pitches Dawn Wall description'],
  'Son of Heart': ['Son of Heart El Capitan route pitches description'],
  'Sunkist': ['Sunkist El Capitan route pitches trip report'],
  'El Corazón': ['El Corazón El Capitan free route pitches topo Huber'],
  'Ready to Go': ['"Ready to Go" Mediterraneo El Capitan route pitches'],
  'Mediterraneo': ['"Ready to Go" Mediterraneo El Capitan route pitches'],
}
for _r in NEU:
    for _q in SUCHEN_NACH.get(_r['name'],[]):
        if _q not in _r['gesucht']: _r['gesucht'].append(_q)
SUCHEN_2 = {
 "Atlantis": [
  "Atlantis El Capitan Dave Turner route pitches topo",
  "Atlantis El Capitan second ascent Zabrok trip report",
  "Atlantis route El Capitan A4 solo 2005 location right of Sea of Dreams",
  "gripped Atlantis Yosemite A4 repeated pitches description"
 ],
 "Eagle's Way": [
  "Eagle's Way El Capitan pitches trip report",
  "Eagle's Way El Capitan Chapman Graham Orey 1976 route",
  "Eagle's Way aid route topo Zodiac east ledges hooking pitches",
  "Eagle's Way El Capitan Supertopo description solo"
 ],
 "Ready to Go": [
  "Ready to Go El Capitan Bellagio topo Lurking Fear Lost World",
  "Controlled Burn Ready to Go El Capitan new route Schneider pitches",
  "American Alpine Journal Ready to Go El Capitan 2018 new route southwest face"
 ],
 "Mediterraneo": [
  "Mediterraneo El Capitan Gallego brothers 1982 route",
  "Hermanos Gallego El Capitan 1982 vía Mediterráneo Yosemite",
  "Mediterraneo route El Capitan between Muir Wall and Nose pitches"
 ],
 "Every Man for Himself": [
  "Every Man for Himself El Capitan route pitches",
  "\"Every Man for Himself\" El Capitan 1999 first ascent aid route",
  "American Alpine Journal 2000 Every Man for Himself Yosemite El Capitan"
 ],
 "Allied Forces": [
  "Allied Forces El Capitan route pitches description",
  "\"Allied Forces\" El Capitan 1999 new route aid first ascent",
  "Allied Forces Yosemite El Cap trip report A4"
 ]
}
for _r in NEU:
    for _q in SUCHEN_2.get(_r['name'],[]):
        if _q not in _r['gesucht']: _r['gesucht'].append(_q)
SUCHEN_3 = {
 "Ready to Go": [
  "Seite geöffnet: https://www.mountainproject.com/route/114450000/ready-to-go (Ready to Go)"
 ],
 "Dark Star": [
  "Dark Star El Capitan Bridwell Groaz route pitches",
  "\"Dark Star\" El Capitan Chinese Water Torture East Buttress 1999 A5",
  "Giovanni Groaz Jim Bridwell Dark Star El Capitan nuova via"
 ],
 "Quo Vadis": [
  "Quo Vadis El Capitan route pitches 2002",
  "\"Quo Vadis\" El Capitan first ascent aid route West Buttress",
  "American Alpine Journal Quo Vadis Yosemite El Capitan new route Slovenian"
 ],
 "Highway to Hell": [
  "Highway to Hell El Capitan aid route pitches",
  "\"Highway to Hell\" El Capitan 1998 first ascent southeast face",
  "American Alpine Journal Highway to Hell Yosemite El Capitan 1998 new route"
 ],
 "Reach for the Sky": [
  "Reach for the Sky El Capitan route pitches 1989",
  "\"Reach for the Sky\" El Capitan first ascent aid southwest face"
 ],
 "Mr. Midwest": [
  "Mr. Midwest El Capitan free route pitches description",
  "Mr. Midwest route El Capitan 1985 aid first ascent left of West Face"
 ],
 "Mirage": [
  "Mirage El Capitan 1976 route pitches El Cap Gully",
  "Mirage El Cap aid route trip report West Buttress Lurking Fear"
 ],
 "Never Never Land": [
  "Never Never Land El Capitan route pitches topo",
  "Never Never Land El Cap trip report solo Muir Salathe"
 ],
 "Wings of Steel": [
  "Wings of Steel El Capitan second ascent Ammon McNeely line description",
  "Wings of Steel Jensen Smith Aquarian Wall Great Slab route location"
 ]
}
for _r in NEU:
    for _q in SUCHEN_3.get(_r['name'],[]):
        if _q not in _r['gesucht']: _r['gesucht'].append(_q)
SUCHEN_4 = {
 "Mr. Midwest": [
  "Mr. Midwest Bissell King first free ascent El Capitan 2016 pitches"
 ],
 "Triple Direct": [
  "Triple Direct El Capitan pitch by pitch Mammoth Terraces Grey Ledges Camp IV",
  "Triple Direct El Cap trip report Muir section to the Nose traverse"
 ],
 "Cosmos": [
  "Cosmos El Capitan Jim Dunn 1972 solo route line",
  "Cosmos El Cap aid route pitches Salathe left side trip report"
 ],
 "Horse Chute": [
  "Horse Chute El Capitan route 1974 pitches Dihedral Wall",
  "Horse Chute El Cap Porter first ascent line description West Buttress"
 ],
 "Flight of the Albatross": [
  "Flight of the Albatross El Capitan 1993 Kohl route pitches",
  "Flight of the Albatross El Cap Heart Route Salathe aid line description"
 ],
 "Grape Race": [
  "Grape Race El Capitan Nose variation 1975 Porter pitches Gray Bands",
  "Grape Race to Tribal Rite El Cap trip report"
 ],
 "New Dawn": [
  "New Dawn El Capitan Charlie Porter 1972 route line El Cap Tower",
  "New Dawn El Cap trip report Wall of Early Morning Light approach pitches"
 ],
 "South Seas": [
  "South Seas El Capitan route description Pacific Ocean Wall start Black Tower pitches",
  "South Seas El Cap 1979 Sutton Bermudez first ascent"
 ],
 "El Niño": [
  "El Niño El Capitan free route pitch by pitch North America Wall Huber variation",
  "El Niño El Cap topo Black Cave Royal Arch free climbing report"
 ],
 "Continental Drift": [
  "Continental Drift El Capitan 1997 route pitches New Jersey Turnpike",
  "Continental Drift El Cap aid route first ascent Gerberding Footstool"
 ],
 "Atlantic Ocean Wall": [
  "Atlantic Ocean Wall El Capitan 1985 Middendorf Bosque route pitches"
 ]
}
for _r in NEU:
    for _q in SUCHEN_4.get(_r['name'],[]):
        if _q not in _r['gesucht']: _r['gesucht'].append(_q)
SUCHEN_5 = {
 "Squeeze Play": [
  "Squeeze Play El Capitan aid route pitches southwest face"
 ],
 "Son of Heart": [
  "Son of Heart El Capitan 1970 Rick Sylvester Claude Wreford-Brown route line"
 ],
 "Sunkist": [
  "Sunkist El Capitan 1978 Dale Bard route description pitches"
 ],
 "El Corazón": [
  "El Corazon El Capitan Huber free route pitch list Beak Flake"
 ],
 "Atlantic Ocean Wall": [
  "Atlantic Ocean Wall El Cap second ascent trip report A5 pitches"
 ],
 "Aurora": [
  "Aurora El Capitan 1981 Peter Mayfield Greg Child route pitches",
  "Aurora El Cap aid route trip report southeast face Tangerine Trip side"
 ],
 "Lost in America": [
  "Lost in America El Capitan 1985 Randy Leavitt route pitches",
  "Lost in America El Cap trip report A5 North America Wall side"
 ],
 "The Shortest Straw": [
  "The Shortest Straw El Capitan route pitches topo first ascent",
  "Shortest Straw El Cap aid trip report Ribbon side West Buttress"
 ],
 "Genesis": [
  "Genesis El Capitan free route Leo Houlding pitches Dawn Wall side"
 ]
}
for _r in NEU:
    for _q in SUCHEN_5.get(_r['name'],[]):
        if _q not in _r['gesucht']: _r['gesucht'].append(_q)
SUCHEN_6 = {
 "Genesis": [
  "Genesis El Capitan 1989 Englekirk Brand aid route line"
 ],
 "The Prophet": [
  "The Prophet Houlding pitch names Devil's Dyno El Capitan topo",
  "The Prophet El Cap second ascent Trotter Stanhope pitches A1 Beauty"
 ],
 "Hockey Night in Canada": [
  "Hockey Night in Canada El Capitan 1980 Beckham Flavelle route"
 ],
 "Neptune": [
  "Neptune El Capitan newest aid route first ascent line pitches Tom Evans"
 ],
 "The Direct Line (Platinum Wall)": [
  "The Direct Line Platinum Wall pitch by pitch Rob Miller Muir roof traverse"
 ]
}
for _r in NEU:
    for _q in SUCHEN_6.get(_r['name'],[]):
        if _q not in _r['gesucht']: _r['gesucht'].append(_q)
SUCHEN_7 = {
 "The Shaft": [
  "The Shaft El Capitan free route 2024 first free ascent pitches",
  "The Shaft El Cap Muir variation pitch-by-pitch topo 5.13"
 ],
 "PreMuir": [
  "PreMuir El Capitan Sjong Miller free Muir Wall line description",
  "PreMuir Wall El Cap free ascent crux pitches headwall"
 ],
 "The Secret Passage": [
  "The Secret Passage El Capitan Favresse Villanueva line pitches Bad to the Bone Eagle's Way",
  "Secret Passage second ascent Whittaker McManus pitch descriptions El Cap"
 ]
}
for _r in NEU:
    for _q in SUCHEN_7.get(_r['name'],[]):
        if _q not in _r['gesucht']: _r['gesucht'].append(_q)
SUCHEN_8 = {
 "The Direct Line (Platinum Wall)": [
  "Direct Line El Capitan free topo slab pitches start Pine Line Triple Direct Ledge"
 ],
 "Lost in Translation": [
  "Lost in Translation El Capitan Favresse Ninov free route roof line",
  "Lost in Translation El Cap 2006 ground-up single push Ninov pitches"
 ],
 "Adrift": [
  "Adrift El Capitan aid route first ascent pitches line",
  "Adrift El Cap southeast face route trip report topo"
 ],
 "Heavy Metal and Tinker Toys": [
  "Heavy Metal and Tinker Toys El Capitan 11 pitch route Continental Drift start"
 ]
}
for _r in NEU:
    for _q in SUCHEN_8.get(_r['name'],[]):
        if _q not in _r['gesucht']: _r['gesucht'].append(_q)
SUCHEN_9 = {
 "Ephemeron": [
  "Ephemeron El Capitan route pitches first ascent line near Zodiac"
 ],
 "Iron Hawk": [
  "Iron Hawk El Capitan A4 pitch by pitch trip report"
 ],
 "Tempest": [
  "Tempest El Capitan aid route first ascent 1990s line southeast face"
 ],
 "New Jersey Turnpike": [
  "New Jersey Turnpike El Capitan route North America Wall area pitches"
 ],
 "Bad Seed": [
  "Bad Seed El Capitan new route Ribbon Falls side first ascent"
 ],
 "Gulf Stream": [
  "Gulf Stream El Capitan route Bermuda Dunes Pacific Ocean Wall area first ascent"
 ],
 "Sticky Rice": [
  "Sticky Rice El Capitan route first ascent",
  "Sticky Rice El Cap aid line pitches Horse Chute topo"
 ]
}
for _r in NEU:
    for _q in SUCHEN_9.get(_r['name'],[]):
        if _q not in _r['gesucht']: _r['gesucht'].append(_q)

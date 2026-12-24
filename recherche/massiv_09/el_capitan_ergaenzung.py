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
F('Ready to Go','VI A6, Jim Beyer 2018, 17 Seillängen','Verlauf steht nur auf einem Topo, das nicht lesbar ist')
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
  ['"Winds of Change" El Capitan Richard Jensen 1991 route King Swing slab'],stufe='B')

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
  [Q_HERZ],stufe='A')

R('EL_CORAZON','El Corazón',2001,'Alexander Huber, Thomas Huber','VI 5.13b frei, 35 Seillängen',"IX+",
  von('SALATH_WALL',bis='Heart Ledges')+von('SON_OF_HEART',ab='Rechte Seite',bis='Coffin Corner')+von('HEART_ROUTE',ab='Tower to the People'),
  [S('Herz und Verschneidungen der Son of Heart',1800,'Verschneidung',8,85,4,2),S('Weite Längen und Kamine',1960,'Kamin',8,88,3,0),S('Dachquergang',1990,'Dach und Überhang',8,95,4,2,markant=True)],
  [W+'125021755/el-corazon','https://climbing-history.org/climb/1597','https://www.planetmountain.com/en/news/climbing/alexander-huber-and-el-corazon.html'],
  'Belegt ist die Verbindung aus Salathé, Flight of the Albatross, Son of Heart und Heart Route. An welchen Stellen genau gewechselt wird, ist geschätzt.',
  [Q_HERZ],stufe='C',wichtig='B')

F('Jolly Roger','VI 5.11 A5, Cole und Grossman 1979, 23 Seillängen','Einstieg über Little John und eigener Ausstieg sind belegt, der Verlauf dazwischen ist nicht beschrieben')

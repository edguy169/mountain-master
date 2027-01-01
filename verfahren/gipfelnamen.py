"""Jeder Gipfel einer Karte hat seinen eigenen Namen (FIX-13 Teil E, Fund 106, 01.01.2027). Das Spiel findet einen Gipfel über Name und Höhe, zwei gleiche „Punkt 5.625 (5625 m)“ wären für es derselbe Berg.
    python3 verfahren/gipfelnamen.py [ORDNER ...] [--projekt DIR] [--probe]     ohne ORDNER alle Karten. Dazu die Listen in daten/ (massivliste, erstbesteigungen, bergwerte)
Der erste behält Namen und Kennung, damit alte Spielstände ihren Berg finden. Die anderen bekommen die Himmelsrichtung dazu, vom ersten aus gesehen: „Punkt 5.625 Ost (5625 m)“. Ein zweiter Lauf ändert nichts."""
import sys,os,re,json,glob,math,collections
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
WIND=('Nord','Nordost','Ost','Südost','Süd','Südwest','West','Nordwest');GLEICH_M=40      # so weit auseinander hält Wertregeln.Angabe zwei Höhen für denselben Gipfel
def dazu(name,wort):
    m=re.match(r'^(.*?)( \([\d.]+ m\))$',name);return (m.group(1)+' '+wort+m.group(2)) if m else name+' '+wort
def neue_namen(L):
    """L: [(Name, Höhe, Ost in m, Nord in m)] in der Reihenfolge der Karte. Rückgabe {Platz: neuer Name}"""
    G=collections.defaultdict(list);aus={};da={l[0] for l in L}
    for i,l in enumerate(L):G[l[0]].append(i)
    for n,I in G.items():
        for q,i in enumerate(I):
            e=next((j for j in I[:q] if j not in aus and abs(L[j][1]-L[i][1])<GLEICH_M),None)
            if e is None:continue
            w=WIND[int(round(math.degrees(math.atan2(L[i][2]-L[e][2],L[i][3]-L[e][3]))/45))%8];neu=dazu(n,w);z=2
            while neu in da:neu=dazu(n,'%s %d'%(w,z));z+=1
            da.add(neu);aus[i]=neu
    return aus
def karte(p,probe=False):
    import karten_angaben
    t=open(p,encoding='utf8').read();A=json.loads(t);O=json.loads(t);I=[i for i,o in enumerate(O) if o['art']=='gipfel'];aus=neue_namen([(O[i]['name'],O[i].get('hoehe_echt') or O[i]['z'],O[i]['x'],-O[i]['y']) for i in I]);um=[]
    for q,n in aus.items():um.append((O[I[q]]['name'],n));O[I[q]]['name']=n
    if um and not probe:karten_angaben.schreib(p,(A,O),t)
    return um
def slug(n):
    for a,b in (('Ä','AE'),('Ö','OE'),('Ü','UE'),('É','E'),('È','E')):n=n.upper().replace(a,b)
    return re.sub(r'[^A-Z0-9]+','_',n).strip('_')
def listen(probe=False):
    """dieselben Namen in daten/. Zwei Ziele eines Stücks mit gleicher Kennung: das zweite bekommt Namen und Kennung neu"""
    d=os.path.join(H,'..','daten');lies=lambda f:open(os.path.join(d,f),encoding='utf8').read();t=lies('massivliste.json');M=json.loads(t);um={}
    for m in M:
        S=collections.defaultdict(list)
        for z in m['ziele']:
            if str(z['id']).startswith('NEBEN_') and z.get('lat') is not None:S[z.get('stueck')].append(z)
        for st,Z in S.items():
            for i,n in neue_namen([(z['name'],float(z['hoehe']),float(z['lon'])*111320*math.cos(math.radians(float(z['lat']))),float(z['lat'])*111320) for z in Z]).items():
                z=Z[i];k=z['id'];z['name']=n;z['id']='NEBEN_%s_%s_%d'%(str(st).replace('.','_'),slug(n),z['hoehe']);um[k,round(float(z['lat']),6),round(float(z['lon']),6)]=(z['id'],n)
    if um and not probe:
        open(os.path.join(d,'massivliste.json'),'w',encoding='utf8').write(json.dumps(M,ensure_ascii=False,indent=0)+'\n')
        for f in ('erstbesteigungen.json','bergwerte.json'):
            Z=lies(f).split('\n');n=0      # ein Ziel je Zeile
            for q,l in enumerate(Z):
                if not l.strip().startswith('{"ziel"'):continue
                e=json.loads(l.strip().rstrip(','));k=(e['ziel'],round(float(e.get('lat') or 0),6),round(float(e.get('lon') or 0),6))
                if k in um:e['ziel'],e['name']=um[k];Z[q]=l[:len(l)-len(l.lstrip())]+json.dumps(e,ensure_ascii=False)+(',' if l.rstrip().endswith(',') else '');n+=1
            open(os.path.join(d,f),'w',encoding='utf8').write('\n'.join(Z));print(f,n,'Einträge')
    return um
if __name__=='__main__':
    a=sys.argv[1:];P=a[a.index('--projekt')+1] if '--projekt' in a else os.path.join(H,'..','..','mountain-master-maps');pr='--probe' in a;K=[os.path.basename(x.rstrip('/')) for x in a if os.path.basename(x.rstrip('/')).startswith('massiv_')] or sorted(os.path.basename(x) for x in glob.glob(os.path.join(P,'massiv_*')));n=0
    for k in K:
        u=karte(os.path.join(P,k,'orte.json'),pr);n+=len(u)
        for x in u:print('%s  %s -> %s'%(k,*x))
    L=listen(pr);print(n,'Gipfel auf den Karten,',len(L),'Ziele in den Listen neu benannt')

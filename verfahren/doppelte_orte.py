"""Ein Ort, der auf einer Karte zweimal steht, wird einer, und zwei verschiedene Orte bekommen verschiedene Namen (KARTEN-S 6, 31.12.2026). Baut nichts neu.
    python3 verfahren/doppelte_orte.py [KARTE ...] [--projekt DIR] [--probe]
Die Entscheidungen stehen in lagernamen/doppelte.txt, je Karte:
    gleich: NAME ;HÖHE | NAME ;HÖHE => bleibender Name [;HÖHE]          der erste Eintrag bleibt und bekommt alle Eigenschaften der anderen
    name: NAME ;HÖHE => neuer Name                              zwei verschiedene Orte mit gleichem Namen
    hoehe: NAME ;HÖHE => NAME ;HÖHE                          nur Höhe und Feld auf der Route berichtigen
Dazu ohne Liste: Zwei Lagerplätze auf demselben Feld und bis 60 m gleich hoch sind ein Lagerplatz.
Nummern der Orte bleiben: Aus dem überzähligen Eintrag wird ein Verweis (art verweis, verweis = Nummer des bleibenden, gleicher Name, gleiche Höhe). Alte Spielstände finden so noch ihren Ort, gezeigt oder gezählt wird er nirgends. Er steht auf der alten Stelle, damit sich auch die Felder der Etappenblätter nicht verschieben.
Feld und Höhe: Gehört der Ort zu einer Route, gilt ein Feld auf ihr. Von den angegebenen Höhen gilt die, die im Gelände passt, passt keine auf 40 m, die Höhe des Geländes."""
import sys,os,re,json,glob,math,collections
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import packung,karten_angaben
LISTE=os.path.join(H,'lagernamen','doppelte.txt')
def lies():
    D=collections.defaultdict(list);k=None
    def ort(t):n,z=t.rsplit(' ;',1);return n.strip(),float(z)
    for z in open(LISTE,encoding='utf8') if os.path.exists(LISTE) else []:
        z=z.rstrip('\n')
        if not z or z[0]=='#':continue
        if z.startswith('massiv_'):k=z;continue
        art,r=z.split(': ',1);a,b=r.split(' => ');D[k].append((art,[ort(x) for x in a.split(' | ')],b.strip()))
    return D
def finde(O,n,z,schon=()):
    c=[(abs(o['z']-z),i) for i,o in enumerate(O) if o['art']!='verweis' and i not in schon and o['name']==n and abs(o['z']-z)<2]
    return min(c)[1] if c else None
def beste(I,O,F,R,z=None):
    """(Nummer des Eintrags oder Feld auf der Route, Höhe)"""
    schlaf=[i for i in I if O[i]['feld']>=0 and F['lager'][O[i]['feld']]>0 and O[i].get('stelle')]      # an einer berühmten Stelle, an der man lagern kann, bleibt das Feld mit dem Lagerplatz
    ri=next((O[i]['route'] for i in I if O[i].get('route')),None);auf=set(next((r.get('felder') or [] for r in R if r['id']==ri),[]));c=[i for i in I if O[i]['feld'] in auf] or I[:1]
    if O[I[0]]['art'] in('gipfel','scharte','huette','sattel','pass'):c=schlaf if schlaf and O[I[0]]['art']=='scharte' else I[:1]      # die liegen, wo sie sind
    if z is not None:
        if schlaf:return schlaf[0],None,z
        k=[f for f in auf if math.hypot(float(F['x'][f])-O[I[0]]['x'],float(F['y'][f])-O[I[0]]['y'])<800];return (I[0],None,z) if not k else (None,min(k,key=lambda f:abs(float(F['z'][f])-z)),z)
    if O[I[0]]['art'] in('lager','biwak'):return I[0],None,O[I[0]]['z']
    p=[(abs(O[j]['z']-float(F['z'][O[i]['feld']])) if O[i]['feld']>=0 else 0,I.index(i),I.index(j),i,j) for i in c for j in I];d,_,_,i,j=min(p)
    if O[I[0]]['art']=='gipfel':return I[0],None,O[I[0]]['z']
    return i,None,O[j]['z'] if d<=40 or O[i]['feld']<0 else int(round(float(F['z'][O[i]['feld']])/10.))*10
def lauf(k,projekt,probe=False,D=None):
    d=os.path.join(projekt,k);D=(D if D is not None else lies()).get(k,[]);p=os.path.join(d,'orte.json');text=open(p,encoding='utf8').read();A,O=json.loads(text),json.loads(text);prt=os.path.join(d,'routen.json');rt=open(prt,encoding='utf8').read();RA,R=json.loads(rt),json.loads(rt);F=packung.felder(d);melde=[];um=[];weg=set()
    def zusammen(I,name,hoch=None):
        I=sorted(I,key=lambda i:O[i]['art']!='gipfel')      # ein Gipfel bleibt immer Gipfel
        q=O[I[0]];alt=[(O[i]['name'],O[i]['x'],O[i]['y'],O[i]['z']) for i in I];i,ff,z=beste(I,O,F,R,hoch);frei=[{e:O[x][e] for e in('x','y','feld','hoehe_modell')} for x in I];auch=list(q.get('auch') or [])
        for j in I[1:]:
            for e,w in O[j].items():
                if q.get(e) is None and w is not None and e not in('auch','geschichte'):q[e]=w
            if O[j]['art'] in('lager','biwak') and q['art'] in('lager','biwak') and isinstance(O[j].get('lager'),int) and isinstance(q.get('lager'),int):q['lager']=max(q['lager'],O[j]['lager'])
            if q['art']=='lager' and O[j]['art']=='lager' and O[j].get('baujahr') and q.get('baujahr'):q['baujahr']=min(q['baujahr'],O[j]['baujahr'])
            if q['art']=='markant' and O[j].get('herkunft')=='belegt':q['herkunft']='belegt'
            for n in [O[j].get('geschichte') or O[j]['name']]+(O[j].get('auch') or []):
                if n!=q['name'] and n not in auch:auch.append(n)
        if ff is None:
            for e in('x','y','feld','hoehe_modell'):q[e]=O[i][e]
        else:q.update(x=round(float(F['x'][ff]),1),y=round(float(F['y'][ff]),1),feld=int(ff),hoehe_modell=round(float(F['z'][ff])))
        if name and name!=q['name'] and q['name'] not in auch:auch.insert(0,q['name'])
        q['z']=q['hoehe_echt']=z;q['name']=name or q['name'];auch=[x for x in auch if x!=q['name']]
        if auch:q['auch']=auch
        auf=set(next((r.get('felder') or [] for r in R if r['id']==q.get('route')),[]));n=next((n for n,w in enumerate(frei) if w['feld']==q['feld']),None);n=n if n is not None else next((n for n,w in enumerate(frei) if w['feld'] in auf),0);frei.pop(n)      # die übrigen alten Stellen bekommen die Verweise, so bleiben die Etappenblätter gleich
        for j in I[1:]:
            v=dict(art='verweis',name=q['name'],z=q['z'],hoehe_echt=q['z'],**frei.pop(0),baujahr=None,lager=None,quelle=O[j].get('quelle'),herkunft=O[j].get('herkunft'),verweis=I[0],geschichte=O[j].get('geschichte') or O[j]['name']);O[j]=v;weg.add(j)
        um.append((alt,q));melde.append('gleich  %s %s <- %s'%(q['name'],q['z'],', '.join('%s %s'%(a[0],a[3]) for a in alt)))
    for art,L,name in D:
        I=[];name,_,hoch=name.partition(' ;');hoch=float(hoch) if hoch else None;hoch=int(hoch) if hoch and hoch==int(hoch) else hoch
        for n,z in L:
            i=finde(O,n,z,I)
            if i is None:
                if not any(o['name']==name for o in O):melde.append('FEHLT %s %s %s'%(k,n,z))
            else:I.append(i)
        if art=='name' and I:alt=(O[I[0]]['name'],O[I[0]]['x'],O[I[0]]['y'],O[I[0]]['z']);O[I[0]]['name']=name;um.append(([alt],O[I[0]]));melde.append('name    %s %s -> %s'%(alt[0],alt[3],name))
        elif art=='hoehe' and I or art=='gleich' and len(I)>1:zusammen(I,name,hoch)
    G=collections.defaultdict(list)
    for i,o in enumerate(O):
        if o['art']=='lager' and o['feld']>=0:G[o['feld']].append(i)
    for f,I in G.items():
        while I:
            J=[i for i in I if abs(O[i]['z']-O[I[0]]['z'])<=60];I=[i for i in I if i not in J]
            if len(J)>1:zusammen(J,None)
    wp=0
    for r in R:
        W=r.get('wegpunkte') or []
        for n,w in enumerate(W):
            for alt,q in um:
                if q['art']=='lager' and not q.get('stelle') or w.get('x') is None:continue
                a=next((a for a in alt if a[0]==w['name'] and (len(alt)>1 or True) and math.hypot(w['x']-a[1],w['y']-a[2])<600 and abs((w['z'] or a[3])-a[3])<300),None)
                if a is None:continue
                neu=dict(w,name=q['name'])
                if len(alt)>1 and w['z'] is not None:
                    v=[x['z'] for x in W[:n] if x.get('z') is not None];h=[x['z'] for x in W[n+1:] if x.get('z') is not None];ok=lambda z:(not v or (z-v[-1])*((w['z']-v[-1]) or 1)>=0) and (not h or (h[0]-z)*((h[0]-w['z']) or 1)>=0)
                    if ok(q['z']):neu['z']=q['z']
                    else:melde.append('  Wegpunkt %s bleibt auf %s in %s'%(w['name'],w['z'],r['id']))
                if neu!=w:
                    if neu['z']!=w['z']:
                        for s in r.get('abschnitte') or []:
                            for e in('von','bis'):
                                if s.get(e)==w['z']:s[e]=neu['z']
                    W[n]=neu;wp+=1
                break
    if not probe:
        if O!=A:karten_angaben.schreib(p,(A,O),text)
        if R!=RA:karten_angaben.schreib(prt,(RA,R),rt)
    return melde,wp,len(weg)
if __name__=='__main__':
    a=sys.argv[1:];P=a[a.index('--projekt')+1] if '--projekt' in a else os.path.join(H,'..','..','mountain-master-maps');K=[os.path.basename(x.rstrip('/')) for x in a if os.path.basename(x.rstrip('/')).startswith('massiv_')] or sorted(os.path.basename(x) for x in glob.glob(os.path.join(P,'massiv_*')) if os.path.exists(x+'/routen.json'))
    D=lies();n=w=0
    for k in K:
        m,x,v=lauf(k,P,'--probe' in a,D);n+=v;w+=x
        if m:print('##'+k,x,'Wegpunkte');print('\n'.join('  '+z for z in m))
    print(n,'Einträge zusammengelegt,',w,'Wegpunkte angeglichen')

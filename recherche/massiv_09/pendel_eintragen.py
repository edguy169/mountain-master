"""Auftrag PENDEL (24.12.2026, Konzept P346): Lage der Eagle Ledge berichtigen und die Pendel am El Capitan eintragen, in der Recherche und in der Karte 09.
Nach el_capitan_wegpunkte.py und el_capitan_ergaenzung.py laufen lassen, die beiden kennen noch die alte Lage.
Geändert werden nur Routen und die Orte Camp IV und Great Roof. Höhen, Form, Schwierigkeit und Risse der Felder bleiben, wie sie sind (auch dort, wo eine Route wegfällt oder dazukommt).
Warum die Lage falsch war: Oberhalb der Kante kreuzen sich die Säulen des Wandnetzes. Säule -25 (Eagle Ledge, Camp IV) landete dadurch rechts statt links vom Boot Flake.
Belege: Der King Swing geht vom Boot Flake nach links zur Eagle Ledge (Topo der Nose, Mountain Project 105924807, Google Street View El Capitan). Seine Weite rund 30 m nach dem Auftrag, wie viel tiefer ist geschätzt.
Bei der Grape Race ist nur das Stück ab Länge 12 berichtigt. Länge 4 bis 11 liegt in der Karte weiter rechts der Nose, in echt links. Das zu ändern hieße, zwei Felder ohne Route neu zu bewerten.
Bei allen anderen Pendeln ist nur belegt, dass es sie gibt und in welcher Länge. Weite und Tiefe sind dort aus den Feldern der Karte geschätzt."""
import os,sys,json,math,numpy as np
H=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..');sys.path.insert(0,os.path.join(H,'verfahren'));os.chdir(H)
import routen_nachtragen as RN,pendel as PE
from pyproj import Transformer
Q='recherche/massiv_09/OBJ_NORTH_AMERICA_WESTERN_CORDILLERA_SIERRA_NEVADA_EL_CAPITAN.json'
K=RN.Karte(9);F=K.F;T=Transformer.from_crs(K.K['epsg'],4326,always_xy=True);U=K.K['ursprung'];wi=K.kurz.index(next(r for r in K.routen if r['name']=='The Nose')['wand']);N=K.netz(wi)
def welt(f,z=None):lo,la=T.transform(U[0]+float(F['x'][f]),U[1]-float(F['y'][f]));return dict(lat=round(la,6),lon=round(lo,6),z=int(round(float(F['z'][f]) if z is None else z)))
def seitlich(a,b):
    s=math.dist([float(F[c][a]) for c in 'xy'],[float(F[c][b]) for c in 'xy']);br=float(F['flaeche'][b])/max(5.,float(F['zmax'][b]-F['zmin'][b]));return int(round(s-min(s/2,br/2)))
EAGLE='Eagle Ledge nach dem King Swing';LINKS=[49124,49168,49238,70588,49315,49372];ROOF=[49387,49420,49411,49447,49487,49488,49532];Z_EAGLE=1790      # links hinauf, wo die Karte Risse kennt
# Je Route: ab welchem Feld die alte Kette ersetzt wird, was kommt, bei welchem Feld die alte weitergeht, und wo gependelt wird: (Stand, Ziel, Name, seitlich, tiefer, Name des Stands, Name des Ziels)
PLAN={
 'The Nose':[(48517,[48506,48556],48557,[(48556,48557,None,None,None,'Pendelstand über der Sickle Ledge','Beginn der Stovelegs')]),
             (49090,[49125,49205]+LINKS+ROOF,49527,[(49205,49124,'King Swing',30,15,'Boot Flake',EAGLE)])],
 'North America Wall':[(48752,[48745,48791],48826,[(48752,48745,None,None,None,'Pendelstand über der Mazatlan Ledge','Risse rechts nach dem Pendel')])],
 'Mirage':[(49002,[48992],49074,[(49002,48992,None,None,None,'Pendelstand der drei Pendel','Drei Pendel nach rechts zur linksseitigen Verschneidung')])],
 'Never Never Land':[(49037,[49120,49166],49104,[(49166,49104,None,None,None,'Pendelstand über Timbuktu','Nach dem Pendel zur Verschneidung')])],
 'Cosmos':[(70581,[49109],49063,[(49109,49063,None,None,None,'Pendelstand unter dem Window','Pendel nach links')])],
 'South Seas':[(48927,[48937],70591,[(48937,70591,None,None,None,'Pendelstand über dem Great White Shark','Feine Risse nach dem Pendel')])],
 'Neptune':[(70597,[70615,48481],48474,[(48481,48474,None,None,None,'Pendelstand auf der Platte','Platte nach dem Pendel')])],
 'Quo Vadis':[(70606,[48487],48490,[(48487,48490,None,None,None,'Pendelstand der Schlüssellänge','Schlüssellänge nach dem Pendel')])],
 'Grape Race':[(49055,[49090,49125]+LINKS+ROOF,49527,[(49125,49124,None,None,None,'Pendel in Länge 12',EAGLE)])],
 'Triple Direct':[(49295,[49276,49315,49372]+ROOF,49527,[])],
 'Ephemeron':[(49035,[49090,49125]+LINKS+[49333,49411],49447,[])],
 'The Direct Line':[(49035,[49090,49125,49204,49247,49276,49333,49382],49411,[])],
}
# neue Lage der Wegpunkte, sonst bleiben sie: Name -> (Feld, Höhe)
CAMP={'Camp IV':(49372,1895),'Great Roof':(49420,1945)}
WEG={'The Nose':dict(CAMP,**{EAGLE:(49124,Z_EAGLE)}),
 'Grape Race':dict(CAMP,**{EAGLE:(49124,Z_EAGLE),'Pendel in Länge 12':(49125,1785)}),
 'Triple Direct':dict(CAMP,**{'Quergang zur Nose':(49276,1875)}),
 'Ephemeron':dict({'Camp IV':CAMP['Camp IV']},**{'Jardine Traverse an der Nose':(49125,1775),'Länge vor der Eagle Ledge':(49168,1810),'Um das Great Roof herum':(49411,1945)}),
 'The Direct Line':{'Triple Direct Ledge unter Camp IV':(49276,1870)}}
ENDE={'Mirage':{'Pendel und Verschneidung mit Bohrstiften':48992},'The Nose':{'Texas Flake, Boot Flake und King Swing':49124,'Graue Bänder zu Camp IV':49372},'Grape Race':{'Schwach ausgeprägte Linie bis Länge 11':49055,'Nieten, Pendel und Cliffs zur Nose':49124,'Graue Bänder zu Camp IV':49372},
 'Triple Direct':{'Drei Längen Quergang zum Camp IV':49372},'Ephemeron':{'Dünne Ritzen bis Camp IV':49372},'The Direct Line':{'Hinauf zum Triple Direct Ledge':49276,'Schwerer Quergang unter dem Dach':49433}}
D=json.load(open(Q,encoding='utf8'));vorher={r['id']:RN.kennzahlen(r) for r in D['routen']};mal=[]
nahpunkt=lambda f:int(np.argmin(np.where(N['g'],(N['X']-F['x'][f])**2+(N['Y']-F['y'][f])**2+(N['Z']-F['z'][f])**2,1e18)))
for name,teile in PLAN.items():
    e=next(r for r in K.routen if r['name'].startswith(name) and r['felder']);r=next(x for x in D['routen'] if x['id']==e['id'])
    if r.get('pendel') or (name in ('Triple Direct','Ephemeron','The Direct Line') and 49276 in e['felder'] and 49267 not in e['felder'] and 49248 not in e['felder']):print(name,'ist schon eingetragen');continue
    k=list(e['felder']);sek=[next((j for j,a in enumerate(e['abschnitte']) if a['felder_von']<=i<=a['felder_bis']),0) for i in range(len(k))];neu_f=[];pe=[]
    L=e['linie'];lw=e['linie_wand'];sprung={}
    for a,mitte,b,p in teile:
        i=k.index(a);j=len(k)-1-k[::-1].index(b);s0=sek[i];s1=sek[j];z=[float(F['z'][f]) for f in mitte]
        k[i+1:j]=mitte;sek[i+1:j]=[next((q for q in range(s0,s1) if float(F['z'][f])<float(e['abschnitte'][q]['bis'])),s1) for f in mitte]
        pk=lambda f:min(range(len(L)),key=lambda q:math.dist(L[q],[float(F[c][f]) for c in 'xyz']));u,v=pk(a),pk(b);v=max(v,u);c=[[round(float(F[c_][f]),1) for c_ in 'xyz'] for f in mitte];L=L[:u+1]+c+L[v:]
        if lw:
            q=[(nahpunkt(f)%N['g'].shape[1],f) for f in mitte];lw=lw[:u+1]+[[round(float(N['s0']+x*N['ds']),1),round(float(F['z'][f]),1)] for x,f in q]+lw[v:]
        pe+=p
    assert all(k.count(f)<=max(1,e['felder'].count(f)) for f in k),(name,'Schleife',[f for f in k if k.count(f)>1])
    for ab,f in ENDE.get(name,{}).items():      # welcher Abschnitt bis wohin reicht, wo die Höhe es nicht sagt
        j=next(q for q,a in enumerate(e['abschnitte']) if a['name']==ab);i=k.index(f)
        for q in range(len(k)):
            if q<=i and sek[q]>j:sek[q]=j
            if q>i and sek[q]<=j:sek[q]=j+1
    sek=np.maximum.accumulate(sek).tolist()
    for j,a in enumerate(e['abschnitte']):
        ix=[i for i,q in enumerate(sek) if q==j];a['felder_von'],a['felder_bis']=(ix[0],ix[-1]) if ix else (0,-1)
    e['felder']=k;e['linie']=L;e['linie_wand']=lw;e['laenge_m']=int(sum(math.dist(a,b) for a,b in zip(L,L[1:])));e['pendel']=[];r['pendel']=[]
    # Wegpunkte in Recherche und Karte
    for liste,karte in ((r['wegpunkte'],False),(e['wegpunkte'],True)):
        def punkt(n,f,z):w=welt(f,z);w=dict(name=n,x=round(float(F['x'][f]),1),y=round(float(F['y'][f]),1),**w) if karte else dict(name=n,**w);w['genau']='geschätzt';return w
        for w in liste:
            if w['name'] in WEG.get(name,{}):f,z=WEG[name][w['name']];w.update({q:x for q,x in punkt(w['name'],f,z).items()});w.pop('saeule_m',None)
        for a,b,pn,se,ti,nv,nn in pe:
            for n,f in ((nv,a),(nn,b)):
                if any(w['name']==n for w in liste):
                    if n not in WEG.get(name,{}) and n!='Boot Flake':w=next(w for w in liste if w['name']==n);w.update(punkt(n,f,None))
                    continue
                w=punkt(n,f,None);i=k.index(f);lage=lambda w:min(range(len(k)),key=lambda q:math.dist([float(F[c][k[q]]) for c in 'xyz'],[*K.lokal(w['lat'],w['lon']),w['z']]));q=next((q for q,x in enumerate(liste) if lage(x)>=i),len(liste));liste.insert(q,w)
    for a,b,pn,se,ti,nv,nn in pe:
        g=k.index(a);assert k[g+1]==b,(name,a,b);x=dict(name=pn,seitlich_m=se or min(30,seitlich(a,b)),tiefer_m=ti or max(1,int(round(float(F['z'][a]-F['z'][b])))));e['pendel'].append(dict(glied=g,**x));r['pendel'].append(dict(von=nv,nach=nn,**x,genau='belegt, Tiefe geschätzt' if pn else 'Pendel belegt, Weite und Tiefe geschätzt'))
    if name in WEG and 'Lage links vom Boot Flake' not in (r.get('offen') or ''):
        t=' Eagle Ledge, Camp IV und Great Roof liegen seit dem 24.12.2026 links vom Boot Flake (Lage links vom Boot Flake belegt, Meter geschätzt).';r['offen']=(r.get('offen') or '')+t;e['offen']=(e.get('offen') or '')+t
    if not e['pendel']:del e['pendel'];del r['pendel']
    for x,y in zip(range(len(k)),range(1,len(k))):assert k[y] in K.nb(k[x]) or x in PE.spruenge(e),(name,k[x],k[y],'keine Nachbarn')
    fe=PE.fehler(e,F);assert not fe,fe;assert K.hat_wert(e),(name,K.maxwert(e),e['wert_fels']);mal.append(e['id']);print(name,len(k),'Glieder',e['laenge_m'],'m',e.get('pendel'),[(a['name'][:20],a['felder_von'],a['felder_bis']) for a in e['abschnitte']])
for o in K.orte:
    if o['name'] in CAMP:f,z=CAMP[o['name']];o.update(x=round(float(F['x'][f]),1),y=round(float(F['y'][f]),1),z=z,feld=f,hoehe_echt=z,hoehe_modell=int(round(float(F['z'][f]))))
for o in D.get('orte',[]):
    if o['name'] in CAMP:o.update(welt(*CAMP[o['name']]))
F['routen'][:]=K.zaehle()
for a in range(len(K.routen)):
    for b in range(a):
        x,y=K.routen[a],K.routen[b];assert not(x['felder'] and x['id'] in mal and set(x['felder'])==set(y['felder'])),('gleiche Felder',x['name'],y['name'])
if '--probe' in sys.argv or not mal:sys.exit()
json.dump(D,open(Q,'w',encoding='utf8'),ensure_ascii=False,indent=1);stand=json.load(open(K.O+'recherche_stand.json'))
for r in D['routen']:
    if r['id'] in mal:stand[r['id']]=RN.kennzahlen(r)
print('geschrieben:',K.schreibe(stand));json.dump(K.orte,open(K.O+'orte.json','w',encoding='utf8'),ensure_ascii=False,indent=0)

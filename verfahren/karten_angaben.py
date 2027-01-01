"""Angaben in fertige Karten schreiben, ohne neu zu bauen (KARTEN-S 5, 31.12.2026).
    python3 verfahren/karten_angaben.py [KARTE ...] [--projekt DIR] [--probe]      ohne Karte alle
1. Routen, die in verfahren/verlauf/ den Vermerk "unbekannt" haben, bekommen in routen.json "verlauf":"unbekannt", allen anderen wird die Angabe genommen. Das Spiel zählt solche Routen nicht als Direttissima, klettern kann man sie.
2. Baujahre klar jüngerer Hütten (Merkliste 51) aus der Liste HUETTEN. Hütten, die schon ein Baujahr haben, und alte Hütten bleiben."""
import sys,os,json,glob
H=os.path.dirname(os.path.abspath(__file__));sys.path.insert(0,H)
import linien_verlauf as L
HUETTEN={('massiv_01_everest','Thugla, Unterkunft der Amerikaner 2015'):2015,      # Jahr im Namen
 ('massiv_213_rila','Everest 84 am Eissee'):1984,      # Jahr im Namen
 ('massiv_78_kanadische_rockies_mount_assiniboine','R.C. Hind Hut'):1971,      # Lagerliste: nicht 1963, Hütte von 1971
 ('massiv_08_tre_cime','Rifugio Tissi'):1963,      # Lagerliste: nicht im März 1963, eröffnet im Lauf des Jahres 1963
 ('massiv_96_ecuadorian_andes_illiniza_sur','Refugio Nuevos Horizontes'):1965,      # Lagerliste: 1965 gebaut, 1963 war dort nur ein Lagerplatz (FIX-13 E, Fund 110)
 ('massiv_89_mount_kenya','Austrian Hut'):1973}      # Lagerliste: erst 1972/73 gebaut (Fund 110)
DAZU={'massiv_89_mount_kenya':[('Firmin Hut','Austrian Hut',1959,'daten/lager_und_huetten.json')]}      # neben dieser Hütte stand schon eine ältere (Lagerliste: 1959 am selben Platz gebaut). Neue Orte kommen ans Ende, damit die Nummern bleiben
def schreib(p,D,alt):
    t=next((s for s in(json.dumps(D[0],ensure_ascii=False,indent=i) for i in(None,0,1,2)) if s==alt.rstrip('\n')),None);assert t is not None,p
    i=next(i for i in(None,0,1,2) if json.dumps(D[0],ensure_ascii=False,indent=i)==alt.rstrip('\n'));neu=json.dumps(D[1],ensure_ascii=False,indent=i)+('\n' if alt.endswith('\n') else '')
    open(p+'.neu','w',encoding='utf8').write(neu);os.replace(p+'.neu',p)
def lauf(k,projekt,probe=False,V=None):
    V=V if V is not None else L.lesen();u={i for i,v in V.get(k,{}).items() if v['art']=='unbekannt'};d=os.path.join(projekt,k);n=0;p=os.path.join(d,'routen.json');alt=open(p,encoding='utf8').read();A,R=json.loads(alt),json.loads(alt);da=set()
    for r in R:
        if r['id'] in u:da.add(r['id']);n+=r.get('verlauf')!='unbekannt';r['verlauf']='unbekannt'
        elif 'verlauf' in r:del r['verlauf'];n+=1
    if u-da:print('  FEHLT auf der Karte',k,u-da)
    if n and not probe:schreib(p,(A,R),alt)
    h=0;p=os.path.join(d,'orte.json')
    if any(q[0]==k for q in HUETTEN) or k in DAZU:
        alt=open(p,encoding='utf8').read();A,O=json.loads(alt),json.loads(alt)
        for o in O:
            j=HUETTEN.get((k,o['name']))
            if j and o['art']=='huette' and o.get('baujahr') is None:o['baujahr']=j;h+=1
        for neu,bei,j,q in DAZU.get(k,[]):
            b=next((o for o in O if o['name']==bei),None)
            if b and not any(o['name']==neu for o in O):O.append(dict(b,name=neu,baujahr=j,quelle=q));h+=1
        if h and not probe:schreib(p,(A,O),alt)
    if n or h:print('%s: %d Routen mit neuer Angabe, %d Hütten mit Baujahr'%(k,n,h),flush=True)
    return n,h
if __name__=='__main__':
    a=sys.argv[1:];P=a[a.index('--projekt')+1] if '--projekt' in a else os.path.join(H,'..','..','mountain-master-maps');K=[x for x in a if x.startswith('massiv_')] or sorted(os.path.basename(x) for x in glob.glob(os.path.join(P,'massiv_*')) if os.path.exists(x+'/routen.json'));V=L.lesen()
    E=[lauf(k,P,'--probe' in a,V) for k in K if os.path.exists(os.path.join(P,k,'routen.json'))];print(sum(e[0] for e in E),'Routen,',sum(e[1] for e in E),'Hütten')

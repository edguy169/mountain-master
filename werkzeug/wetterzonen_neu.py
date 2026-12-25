"""Neue Wetterzonen fuer Karten, deren Gegend noch keine hatte (Schlusspruefung 25.12.2026), und Zuordnung der Berge ohne Zone.
Aufruf: python3 werkzeug/wetterzonen_neu.py [--schreiben]
Rechnet mit werkzeug/wettermessung.py, dort stehen Quellen und Rechenweg. Jede neue Zone hat eine eigene Grosswetterlage, damit sich an den alten Zonen nichts aendert.
Fenster (Laenge guter Phasen) kommen von einer aehnlichen Gegend (Annahme), Niederschlag ist GPCP mal Hoehe wie in wetterwerte.py."""
import json,os,sys,subprocess,numpy as np
R=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..')+'/'
JETZT=json.load(open(R+'daten/wetter.json'))
# Kennung: Name, Breite, Laenge, Hoehe, aehnliche Gegend
ZONEN={'KHIBINY':('Khibiny Mountains',67.7,33.5,1100,'SCANDINAVIAN_MOUNTAINS'),'CRIMEAN_MOUNTAINS':('Crimean Mountains',44.45,34.1,1230,'APENNINES'),'GRAMPIANS_ARAPILES':('Grampians and Arapiles',-36.85,142.1,450,'WARRUMBUNGLES'),
'CALANQUES':('Calanques',43.2,5.5,350,'VERDON_GORGE'),'CORNWALL':('Cornwall',50.15,-5.65,70,'SNOWDONIA'),'SOUTHWEST_GERMANY':('Southwest Germany',48.7,8.4,560,'NORTHERN_FRANCONIAN_JURA'),'COLORADO_FRONT_RANGE':('Colorado Front Range',39.95,-105.3,2050,'BLACK_CANYON_GUNNISON'),
'FONTAINEBLEAU':('Fontainebleau',48.4,2.6,120,'NORTHERN_FRANCONIAN_JURA'),'WHITE_MOUNTAINS_MAINE':('White Mountains and Maine',44.7,-70.8,1450,'SCANDINAVIAN_MOUNTAINS'),'SHAWANGUNKS':('Shawangunks',41.7,-74.2,360,'NORTHERN_FRANCONIAN_JURA'),
'KENYA_RIFT_VALLEY':('Kenyan Rift Valley',-0.9,36.4,1950,'NDOTO_MOUNTAINS'),'JOSHUA_TREE':('Joshua Tree',34.0,-116.15,1330,'ZION_CANYON'),'KRAKOW_JURA':('Krakow Jura',50.6,19.5,390,'SAXON_SWITZERLAND'),'SIERRA_DE_GUADARRAMA':('Sierra de Guadarrama',40.75,-3.9,1700,'IBERIA_SIERRA_NEVADA'),
'EIFEL':('Eifel',50.7,6.5,300,'NORTHERN_FRANCONIAN_JURA'),'PEAK_DISTRICT':('Peak District',53.35,-1.6,400,'LAKE_DISTRICT'),'VIENNA_WOODS':('Vienna Woods',48.0,16.0,680,'NORTHERN_FRANCONIAN_JURA'),'STOLBY':('Stolby',55.9,92.8,650,'ALTAI'),
'RISHIRI':('Rishiri',45.2,141.2,1650,'JAPAN'),'DAISEN':('Daisen',35.4,133.5,1650,'JAPAN'),'NORTH_ISLAND_VOLCANOES':('North Island Volcanoes',-39.3,174.9,2600,'NEW_ZEALAND_SOUTHERN_ALPS'),'MONTSERRAT':('Montserrat',41.6,1.8,1100,'CORSICA'),
'BARILOCHE_LAKE_DISTRICT':('Bariloche',-41.2,-71.7,2700,'NEW_ZEALAND_SOUTHERN_ALPS'),'CEDERBERG':('Cederberg',-32.45,19.2,1850,'CAPE_PENINSULA')}
# Was in der Kennung des Ziels steht -> Zone (von oben nach unten, die erste gilt)
ZU=[('NEU|Mont Blanc|','MONT_BLANC_MASSIF'),('NEU|Walliser Alpen|','PENNINE_ALPS_VALAIS_ALPS'),('Chibinen','KHIBINY'),('Krimgebirge','CRIMEAN_MOUNTAINS'),('Tasmanien','TASMANIA'),('Adersbach','SAXON_SWITZERLAND'),('Böhmisches','SAXON_SWITZERLAND'),('Arapiles','GRAMPIANS_ARAPILES'),
('Calanques','CALANQUES'),('Cornwall','CORNWALL'),('Donautal','SOUTHWEST_GERMANY'),('Pfälzer','SOUTHWEST_GERMANY'),('Eldorado','COLORADO_FRONT_RANGE'),('Fontainebleau','FONTAINEBLEAU'),('Franconia Notch','WHITE_MOUNTAINS_MAINE'),('White Mountains','WHITE_MOUNTAINS_MAINE'),
('Hell’s Gate','KENYA_RIFT_VALLEY'),('Joshua Tree','JOSHUA_TREE'),('Krakauer','KRAKOW_JURA'),('La Pedriza','SIERRA_DE_GUADARRAMA'),('Nideggen','EIFEL'),('Peak District','PEAK_DISTRICT'),('Peilstein','VIENNA_WOODS'),('Shawangunks','SHAWANGUNKS'),('Stolby','STOLBY'),('Suesca','COLOMBIAN_ANDES'),
('Karwendel','KARWENDEL'),('Allgäuer','LECHTAL_ALPS'),('Gesäuse','ENNSTAL_ALPS'),('Urner','URI_ALPS'),('Alpstein','RATIKON'),('Écrins','ECRINS_MASSIF'),('Vercors','ECRINS_MASSIF'),('Cottische','ECRINS_MASSIF'),('Grigna','BREGAGLIA_RANGE'),('Stubaier','STUBAI_ALPS'),('Sächsische','SAXON_SWITZERLAND'),
('Fränkische','NORTHERN_FRANCONIAN_JURA'),('|Daisen','DAISEN'),('|Rishiri','RISHIRI'),('Ogawayama','JAPAN'),('Hida-','JAPAN'),('Tanigawa','JAPAN'),('Akaishi','JAPAN'),('in Japan','JAPAN'),('Fiordland','NEW_ZEALAND_SOUTHERN_ALPS'),('Neuseeländische','NEW_ZEALAND_SOUTHERN_ALPS'),
('Arthur','NEW_ZEALAND_SOUTHERN_ALPS'),('Nordinsel','NORTH_ISLAND_VOLCANOES'),('Steiner','JULIAN_ALPS'),('Montserrat','MONTSERRAT'),('Pedraforca','PYRENEES'),('Bow Valley','CANADIAN_ROCKIES'),('Transili','ALA_ARCHA_KYRGYZ_ALA_TOO'),('Bariloche','BARILOCHE_LAKE_DISTRICT'),
('Cordón del Plata','PRINCIPAL_CORDILLERA'),('Cajón del Maipo','PRINCIPAL_CORDILLERA'),('Cederberg','CEDERBERG')]
fehlt=sorted({r['ziel'] for m in sorted(os.listdir(R+'../mountain-master-maps')) if m.startswith('massiv_') for r in json.load(open(R+'../mountain-master-maps/'+m+'/routen.json'))}-set(JETZT['berge']))
neu={}
for t in fehlt:
    z=next((z for s,z in ZU if s in t),None)
    if z is None:print('OHNE ZONE',t)
    else:neu[t]=z
print(len(fehlt),'Berge ohne Zone,',len(neu),'zugeordnet; ungenutzt:',set(ZONEN)-set(neu.values()))
Q=open(R+'werkzeug/wettermessung.py',encoding='utf8').read();teil=Q[:Q.index('# ---- Tabelle')]
import re
def ersetze(a,b):
    global teil
    assert a in teil,a;teil=teil.replace(a,b,1)
ersetze("W=damals('wetter.json');Z=W['zonen']","W=JETZT;Z=VORLAGE")
i=teil.index('O={z[');j=teil.index('LAGEN={}');teil=teil[:i]+'LAGE=dict(ORTE)\n'+teil[j:]
ersetze("'wind_tage_zonen.npz'","'wind_tage_neu.npz'")
i=teil.index("MESS={'NORTH_POLE'");j=teil.index('# Boden: feste');teil=teil[:i]+"MESS={'WHITE_MOUNTAINS_MAINE':(['72613014755'],1910),'PEAK_DISTRICT':([],0)};MESS.pop('PEAK_DISTRICT')\n"+teil[j:]
i=teil.index("BODEN={'SAHARA");j=teil.index('stationen([i for v');teil=teil[:i]+'BODEN={}\n'+teil[j:]
ersetze("REGEN_NO=regen(61.7,7.)*1.1","VOR=vorlage(regen,Z,LAGE)")
VORLAGE={k:{**json.loads(json.dumps({f:JETZT['zonen'][v][f] for f in('fenster_tage','niederschlag','sturm','wind')})),'name':n,'grosswetterlage':k,'breite':a} for k,(n,a,o,h,v) in ZONEN.items()};ORTE={k:(a,o,h) for k,(n,a,o,h,v) in ZONEN.items()}
def vorlage(regen,Z,LAGE):
    tag=np.array([31,28.25,31,30,31,30,31,31,30,31,30,31])
    for k,(a,o,h) in LAGE.items():
        r=np.maximum(regen(a,o),.5);w=min(1,max(0,(abs(a)-20)/20));q=r*(1+.25*w*(1 if a>0 else -1)*np.cos(2*np.pi*(np.arange(12)-.5)/12));mm=q/q.sum()*r.sum()*np.interp(h,[1500,4000,7000],[1,1.5,.7])/tag
        for m in range(12):
            S=Z[k]['sturm'][m];x,y=0,2.
            for _ in range(40):
                n=(x+y)/2;p=min(.93,.05+.35*n+.3*S);st=.4*S;g=3*p*(st*.8*6.5+(1-st)*min(1,.3+.5*n)*2.5)*(.3+.8*n);x,y=(n,y) if g<mm[m] else (x,n)
            Z[k]['niederschlag'][m]=round(n,3)
        print(k,'Niederschlag im Jahr',round(float((mm*tag).sum())),'mm')
__file__=R+'werkzeug/wettermessung.py'
exec(compile(teil,'wettermessung',  'exec'))
for k in NEU:
    z=NEU[k];h=LAGE[k][2];b=z.get('boden');A=[anteil(z,m,NEU) for m in range(12)]
    s=[spiel(p,f,grundwert(z['wind'][m],T[k][2]))[2] for m,(p,f) in enumerate(A)];g=[(np.array(b['grad']).mean(0) if b else formel(z['breite'],h))[m]+2-6*A[m][0] for m in(0,6)]
    print(f"{k:24} schlecht {np.mean([a[0] for a in A]):.2f} Sturmtage {100*np.mean(s):.0f} % (gemessen {100*np.mean(T[k][1]):.0f}) Januar {g[0]:.0f} Juli {g[1]:.0f} Grad | {T[k][3]}")
if '--schreiben' in sys.argv:
    W=json.load(open(R+'daten/wetter.json'));W['zonen'].update({k:{'name':z['name'],'grosswetterlage':z['grosswetterlage'],'breite':z['breite'],**{x:y for x,y in z.items() if x not in('name','grosswetterlage','breite')}} for k,z in NEU.items()});W['berge'].update(neu)
    t=json.dumps(W,ensure_ascii=False,indent=1);t=re.sub(r'\[[^\[\]{}]*\]',lambda m:'['+', '.join(x.strip() for x in m[0][1:-1].split(','))+']' if '"' not in m[0] else m[0],t);open(R+'daten/wetter.json','w',encoding='utf8').write(t);print('geschrieben')

"""Macht aus den Angaben von verfahren/spiel/gesichter.py ein Bild"""
import sys,random;sys.path.insert(0,'/home/claude/mountain-master/verfahren/spiel')
from leute import *
from gesichter import aussehen
from druck import zeit
HAUT=dict(hell=(.55,.33,.23),mittel=(.46,.27,.17),braun=(.32,.165,.095),dunkel=(.15,.072,.042))
TON=dict(hell=1,mittel=.96,braun=.84,dunkel=.70)
KRAUS={'1960':.07,'1970':.30,'1980':.16,'1990':.07,'2000':.05,'2010':.10}
KL={'1960':[(.16,.16,.15),(.30,.26,.18),(.10,.12,.16),(.45,.40,.30)],'1970':[(.75,.20,.03),(.70,.45,.05),(.30,.14,.05),(.20,.25,.08)],'1980':[(.02,.42,.50),(.65,.03,.35),(.80,.60,.02),(.30,.10,.50)],'1990':[(.05,.22,.18),(.28,.05,.30),(.08,.10,.30),(.5,.5,.5)],'2000':[(.45,.04,.03),(.05,.12,.35),(.5,.5,.5),(.12,.12,.13)],'2010':[(.03,.14,.30),(.55,.18,.03),(.10,.12,.14),(.6,.6,.6)]}
def bau(a):
    r=random.Random(a['zahl']);alt=max(0,min(.95,(a['alter']-22)/58));f=mk('female' if a['frau'] else 'male',a['herkunft'],alt=alt,mager=r.uniform(0,.35));
    for k,v in a['form'].items():f[k]=f.get(k,0)+v
    for k,v in ((f'eyes/{l}-eye-height{n}-incr',(.6 if a['frau'] else .38)) for l in 'lr' for n in(2,3)):f[k]=v
    h=a['haarton'];w=min(1,h/.62);farb=tuple(round(h*(q*(1-w)+w),3) for q in((2.6,.75,.25) if a['rot'] else (1.35,.85,.50) if h>.015 else (1,1,1)));b=a['bart'];j,u=r.sample(KL[a['jahrzehnt']],2)
    p=dict(seed=a['zahl'],form=f,haut=HAUT[a['haut']],haarton=farb,bartton=farb,haar=a['haar'],seiten=r.uniform(.22,.5)*(2 if a['frau'] else 1),scheitel=a['scheitel'],nachvorn=r.uniform(-.7,.2),wirr=r.uniform(.04,.11),zurueck=a['zurueck'],kahl=a['kahl'],ansatz=r.uniform(-.05,.08)+.06*alt,falten=.3+2.2*alt,dreh=a['dreh'],kipp=a['kipp'],licht=dict(himmel=.24,sonne=7,von=((-38 if a['dreh']>0 else 34)+r.uniform(-12,12),r.uniform(32,46))),kragen=a['kragen'],jacke=j,pulli=u,iris=r.choice([.05,.08,.2,.3]) if a['typ']=='europa' else (.035,.018,.010))
    if a['kraus']:p.update(kraus=True,haar=KRAUS[a['jahrzehnt']]*r.uniform(.7,1.3)*(1.5 if a['frau'] else 1),dichte=90000,zurueck=False)
    if b=='stoppeln':p.update(bart=.028,bartdichte=15000)
    elif b=='vollbart':p.update(bart=r.uniform(.08,.22))
    elif b:
        t=b.split('_')[1];p.update(bartart=t,bart=dict(schmal=.030,normal=.050,fett=.10)[t],bartdichte=dict(schmal=2600,normal=5000,fett=9000)[t])
    if a['kopf'] in('muetze','hut','stirnband'):p.update(kopfbedeckung=a['kopf'],hutton=r.choice(KL[a['jahrzehnt']]))
    if a['brille']:p['brille']='duenn'
    if a['kopf']=='stirn':p['brille']='stirn'
    return mit(p,a['miene'])
def bild(a,raus,gr=640,samples=24):
    person(bau(a),raus+'_roh.png',gr=gr,samples=samples);zeit(raus+'_roh.png',int(a['jahrzehnt']),seed=a['zahl'],farbe=random.Random(a['zahl']).choice(['blau','ocker','rost','moos']),ton=TON[a['haut']]).save(raus+'.png')
if __name__=='__main__':
    T=[('DEUTSCH',0,30),('DEUTSCH',0,31),('DEUTSCH',0,32),('DEUTSCH',0,1),('ENGLISCH',0,2),('FRANZOESISCH',1,3),('JAPANISCH',0,4),('SUEDTIROL',0,5),('INDISCH',0,6),('POLNISCH',0,7),('ENGLISCH',1,8),('OESTERREICH',0,9),('SHERPA',0,10),('SCHWEIZ',0,11),('BASKISCH',0,12)]
    s=sys.argv[1:] and [int(x) for x in sys.argv[1:]]
    for l,f,z in T:
        if not s or z in s:a=aussehen(z,1963-20-z*3%34,1963,l,bool(f));a.update({30:dict(bart='schnauz_schmal',kopf='nichts',alter=30),31:dict(bart='schnauz_normal',kopf='nichts',alter=38),32:dict(bart='schnauz_fett',kopf='nichts',alter=48)}.get(z,{}));print('##',z,a['alter'],a['bart'],a['kopf'],a['miene'],a['kahl'],flush=True);bild(a,f'/home/claude/kopf/w_{z}')

"""Probe zu P281 bis P284: Wer klettert ohne Genehmigung, und wie oft wird er erwischt?"""
import json,os,random
import eigenschaften_probe as P
D=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','ohne_genehmigung.json')));W=D['wer_macht_es'];E=D['erwischt_am_berg']
def macht(eig,ziel,art,nicht_erlaubt=True,rivale=False):
    v=W['vorsicht']['immer']+sum(W['vorsicht'].get(x,0) for x in eig)+W['schwere'][art]
    t=W['versuchung'].get(ziel,0)+6*nicht_erlaubt*(ziel!='normal')+6*rivale+sum(W['versuchung'].get(x,0) for x in eig)
    return t>v
def erwischt(art,andere=0,traeger=False):return min(E['hoechstens'],E[art]+andere*E['je_weitere_expedition_am_berg']+traeger*E['traeger_oder_hochtraeger_dabei'])
def erzaehlt(eig,profi=False,plant_dort=False):
    R=D['danach']['wer_erzaehlt'];a=len(eig&set(R['sofort']))+profi;b=len(eig&set(R['schweigt']))
    return a>b if a!=b else not plant_dort
def strafe(gebuehr,jahr,schon_mal=False):return gebuehr*(2 if jahr>=1978 else 1),D['strafe']['noch_einmal' if schon_mal else 'sperre_jahre']
if __name__=='__main__':
    r=random.Random(3);L=[{x.lower() for x in P.kletterer(r,'Westeuropa')[1]} for _ in range(12000)]
    for a in W['schwere']:print('%-22s'%a,*['%s %4.1f %%'%(n,100*sum(macht(e,z,a) for e in L)/len(L)) for n,z in(('normale Tour','normal'),('| großes Projekt','gross'),('| Lebenstraum','traum'))])
    print('zu zweit, beide müssen wollen, Traum, bekannter Berg: %.1f %%'%(100*sum(macht(a,'traum','bekannter berg') and macht(b,'gross','bekannter berg') for a,b in zip(L[::2],L[1::2]))/(len(L)/2)))
    for t,a in(('Kleiner Berg, zu zweit',('klein und abgelegen',)),('Broad Peak 1982, zwei weitere Expeditionen',('bekannter berg',2)),('Everest mit fünf anderen',('bekannter berg',5)),('Bekannter Berg mit Trägern',('bekannter berg',0,True)),('Everest über Tibet 1962',('gesperrte grenze',))):print('%-46s%3.0f %%'%(t,100*erwischt(*a)))
    A=D['danach']['erzaehlt']['amt_greift_durch']
    for a in A:print('%-22s am Berg allein %2.0f %% | wenn er erzählt, insgesamt bestraft %2.0f %%'%(a,100*erwischt(a),100*(1-(1-erwischt(a))*(1-A[a]))))
    print('Es erzählen sofort: %.0f %%, wenn sie dort noch etwas vorhaben %.0f %%'%(100*sum(erzaehlt(e) for e in L)/len(L),100*sum(erzaehlt(e,plant_dort=True) for e in L)/len(L)))
    assert strafe(3000,1982)==(6000,5) and strafe(1000,1974)==(1000,5) and strafe(1000,1990,True)[1]==10 and erwischt('bekannter berg',9)==.7

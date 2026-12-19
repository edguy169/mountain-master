"""Probe zu P267 bis P270: Was bedeutet jemandem das Klettern, wovon lebt er, und was ändert eine Familie?"""
import json,os,random
from collections import Counter
import eigenschaften_probe as P
H=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten')
D=json.load(open(os.path.join(H,'bedeutung_des_kletterns.json')));G=json.load(open(os.path.join(H,'entscheiden_am_berg.json')))
B,F,Z=D['bedeutung'],D['familie_und_risiko'],D['wo_und_wovon']
pkt=lambda e,t:sum(x in e for x in t['plus'])-sum(x in e for x in t['minus'])
def punkte(e,talent='normal'):
    p=pkt(e,B)+B['talent'].get(talent,0);return max(0,p) if talent in B['nie_hobby'] else p
def bedeutung(e,talent='normal'):
    p=punkte(e,talent);return 'lebensinhalt' if p>=B['lebensinhalt_ab'] else 'sehr_wichtig' if p>=B['sehr_wichtig_ab'] else 'hobby'
def berufe(r,leute,talente,tabelle):
    """Die Anteile kommen aus der Tabelle, wer fürs Klettern lebt, bekommt eher die freien Berufe."""
    R=B['berufe']['frei_bis_fest'];n=len(leute);T=sum(tabelle.values())
    j=sorted((r.choices(list(tabelle),list(tabelle.values()))[0] for _ in range(n)),key=lambda x:next(i for i,k in enumerate(R) if x in k)+r.random()*.9)
    o=sorted(range(n),key=lambda i:-(punkte(leute[i],talente[i])+r.uniform(0,B['berufe']['zufall'])));a=[None]*n
    for i,x in zip(o,j):a[i]=x
    return a
def weniger(e,talent='normal',kinder=False,partner=False,geld_knapp=False):
    b=bedeutung(e,talent);p=pkt(e,F)+(F['hobby'] if b=='hobby' else F['lebensinhalt'] if b=='lebensinhalt' else 0)
    x=0 if p<0 else F['weniger_gefahr_mit_kindern'][str(min(2,p))]
    return x*(1 if kinder else F['nur_partner'] if partner else 0)*(D['profi_muss_verdienen']['dann_familie_mal'] if geld_knapp else 1)
def grenze(e,ziel,ab=0):
    g=G['grenze'];x=G['ziel'][ziel]*(g['waghalsig'] if 'waghalsig' in e else 1)*(g['vorsichtig'] if 'vorsichtig' in e else 1)
    if ziel in('gross','traum'):x*=(g['ehrgeizig'] if 'ehrgeizig' in e else 1)*(g['ohne_ehrgeiz'] if 'ohne ehrgeiz' in e else 1)
    return min(G['deckel'],x)*(1-ab)
def gibt_zelt_auf(e):return any(x in e for x in Z['aus_dem_zelt_wenn_geld_reicht_und'])
if __name__=='__main__':
    r=random.Random(4);L=[{x.lower() for x in P.kletterer(r,'Westeuropa')[1]} for _ in range(6000)];n=len(L);A=dict(niedrig=40,normal=30,gut=20,elite=9,aussergewoehnlich=1);K=r.choices(list(A),list(A.values()),k=n);s=[bedeutung(e,t) for e,t in zip(L,K)]
    print('Bedeutung in %:',{k:round(100*v/n) for k,v in Counter(s).items()})
    T={'Büro':19,'Handwerk':15,'Hilfsarbeit':15,'Lehrer':12,'Bergführer':10,'Ingenieur':9,'Saisonarbeit':6,'Teilzeit':4,'Arzt':4,'Anwalt':2,'Kameramann':3}
    j=berufe(r,L,K,T);gr={'frei':('Saisonarbeit','Bergführer','Teilzeit','Kameramann'),'einfach':('Hilfsarbeit','Handwerk','Büro'),'studiert':('Lehrer','Ingenieur','Arzt','Anwalt')}
    for k in('lebensinhalt','sehr_wichtig','hobby'):
        m=[a for a,b in zip(j,s) if b==k];print('%-13s'%k,{g:round(100*sum(a in x for a in m)/len(m)) for g,x in gr.items()},'Arzt oder Anwalt',round(100*sum(a in('Arzt','Anwalt') for a in m)/len(m)))
    li=[e for e,b in zip(L,s) if b=='lebensinhalt'];print('Lebensinhalt, mietet mit genug Geld: %d %%'%(100*sum(map(gibt_zelt_auf,li))/len(li)))
    q=lambda need,**k:round(100*sum(grenze(e,'traum',weniger(e,t,**k))>=need for e,t in zip(L,K))/n)
    for need in(40,50,60,65):print('Traum mit Gefahr',need,'allein, Partner, Kinder, Kinder und Geld knapp in %:',q(need),q(need,partner=True),q(need,kinder=True),q(need,kinder=True,geld_knapp=True))
    assert q(65)>q(65,kinder=True) and weniger({'egoistisch'},kinder=True)==0 and bedeutung({'ehrgeizig','unabhängig'})=='lebensinhalt'

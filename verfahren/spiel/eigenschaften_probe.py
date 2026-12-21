"""Probe: Talent, Körper, Charakter und Vorlieben der Reihe nach würfeln (P206)."""
import json,pathlib,collections
from zufall import Zufall
D=json.loads((pathlib.Path(__file__).parents[2]/'daten/eigenschaften_verteilung.json').read_text())
AUS={frozenset(x) for x in D['schliesst_aus']};MAL={frozenset(x[:2]):x[2] for x in D['wirkt_auf']};FELS=set(D['nur_mit_felstalent_oder_profil_big_wall'])
def anzahl(r,art):
    a=D['anzahl'][art];return int(r.choices(list(a),list(a.values()))[0])
def kletterer(r,region,talent=None,profil_big_wall=False):
    t=D['talent_je_region'][region];talent=talent or r.choices(list(t),list(t.values()))[0]
    hat=[]
    for art in('Körper','Charakter','Macht nie','Mag','Mag eine Gegend'):
        for _ in range(anzahl(r,art)):
            w={}
            for k,g in D['grundgewicht'][art].items():
                if k in hat or (k in FELS and talent!='Fels und Big Wall' and not profil_big_wall) or any(frozenset((k,h)) in AUS for h in hat):continue
                g*=D['talent_wirkt'][talent].get(k,1)*D['region_wirkt'][region].get(k,1)
                for h in hat:g*=MAL.get(frozenset((k,h)),1)
                w[k]=g
            if sum(w.values())>0:hat.append(r.choices(list(w),list(w.values()))[0])
    return talent,hat
if __name__=='__main__':
    r=Zufall(1);n=6000
    print('Talent je Region in %')
    for g,t in D['talent_je_region'].items():s=sum(t.values());print(' ',g,{k:round(100*v/s) for k,v in t.items()})
    print('Je Talent in Westeuropa in %')
    for t in D['talent_wirkt']:
        c=collections.Counter(x for _ in range(n) for x in kletterer(r,'Westeuropa',t)[1])
        print(' ',t);
        for art in D['grundgewicht']:print('    ',art,[(k,round(100*c[k]/n)) for k in sorted(D['grundgewicht'][art],key=lambda k:-c[k])][:8 if art!='Mag' else 11])
    print('Je Region in %')
    for g in D['talent_je_region']:
        c=collections.Counter(x for _ in range(n) for x in kletterer(r,g)[1]);print(' ',g,[(k,round(100*c[k]/n)) for k in('Kälteresistent','Mag neue Routen','Mag Erstbesteigungen','Mag Alpinstil','Mag Belagerung','Mag Winter','Mag Bigwall','Mag große Höhe','Mag allein',"Mag frei allein","Mag Tempo","Mag Himalaya",'Visionär')])

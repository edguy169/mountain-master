"""P308: Was man über einen Toten weiß, wo er liegt, und wer ihn findet."""
import json,os
from zufall import Zufall
V=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','verschollen.json'),encoding='utf8'));F=V['spaeter_gefunden']
def todesart(ursache,gesehen,gefunden):return ursache if gesehen or gefunden else 'verschwunden'
class Toter:
    """Beim Tod weit weg wird gewürfelt, wo er liegt. In der Nähe des Spielers steht das Feld schon fest"""
    def __init__(s,r,jahr,ursache):
        s.begraben_bis=jahr+r.randint(*F['gletscher_jahre']) if ursache in F['begraben'] else None
        s.auf_route=s.begraben_bis is None and r.random()<(F['weit_weg_liegt_auf_der_route']['abgestürzt'] if ursache=='abgestürzt' else F['weit_weg_liegt_auf_der_route']['erschöpft, erfroren oder krank'])
    def offen(s,jahr):return s.begraben_bis is None or jahr>=s.begraben_bis
def in_der_naehe(r,abstand_m,jahr,toter,schlechte_sicht=False,neuschnee=False,verdeckt=False):
    """Gruppe in der Nähe, auch die des Spielers. Gemessen in Metern, denn Felder sind verschieden groß"""
    if neuschnee or verdeckt or not toter.offen(jahr):return False
    N=F['in_der_naehe'];T=N['nacht_nebel_sturm_m' if schlechte_sicht else 'gute_sicht_m']
    return r.random()<next((w for m,w in sorted(((int(a),b) for a,b in T.items())) if abstand_m<=m),0)
def fern(r,jahr,toter):
    """Eine Gruppe weit weg auf derselben Route"""
    w=F['gruppen_weit_weg_auf_derselben_route'];return toter.offen(jahr) and r.random()<(w['liegt auf der Route'] if toter.auf_route else w['liegt daneben'])
if __name__=='__main__':
    r=Zufall(4);assert todesart('Lawine',False,False)=='verschwunden'
    for n,je in(('Normalweg, 20 Gruppen im Jahr',20),('große Wand, 1 Gruppe im Jahr',1),('abgelegen, alle 10 Jahre eine',.1)):
        Z={}
        for u in('abgestürzt','erschöpft','Spalte'):
            k=0
            for _ in range(2000):
                t=Toter(r,1970,u);k+=any(fern(r,j,t) for j in range(1971,2021) for _ in range(int(je)+(r.random()<je%1)))
            Z[u]=round(k/20)
        print('%-32s bis 2020 gefunden in %%:'%n,Z)
    t=Toter(r,1963,'erschöpft');q=lambda m,**k:round(100*sum(in_der_naehe(r,m,1970,t,**k) for _ in range(20000))/20000)
    print('gute Sicht auf 10, 60 und 150 m:',[q(m) for m in(10,60,150)],'im Nebel auf 3, 10 und 60 m:',[q(m,schlechte_sicht=True) for m in(3,10,60)])
    assert q(150)==0 and q(10,schlechte_sicht=True)==0 and q(10,neuschnee=True)==0;print('ok')

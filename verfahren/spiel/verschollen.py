"""P308: Was man über einen Toten weiß, wo er liegt, und wer ihn findet."""
import json,os,random
V=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','verschollen.json'),encoding='utf8'));F=V['spaeter_gefunden']
def todesart(ursache,gesehen,gefunden):return ursache if gesehen or gefunden else 'verschwunden'
class Toter:
    """Beim Tod weit weg wird gewürfelt, wo er liegt. In der Nähe des Spielers steht das Feld schon fest"""
    def __init__(s,r,jahr,ursache):
        s.begraben_bis=jahr+r.randint(*F['gletscher_jahre']) if ursache in F['begraben'] else None
        s.auf_route=s.begraben_bis is None and r.random()<(F['weit_weg_liegt_auf_der_route']['abgestürzt'] if ursache=='abgestürzt' else F['weit_weg_liegt_auf_der_route']['erschöpft, erfroren oder krank'])
    def offen(s,jahr):return s.begraben_bis is None or jahr>=s.begraben_bis
def feld(r,abstand,jahr,toter,schlechte_sicht=False):
    """Gruppe in der Nähe, auch die des Spielers. abstand: 0 auf seinem Feld, 1 daneben"""
    w={0:F['findet_ihn_je_gruppe']['auf seinem Feld'],1:F['findet_ihn_je_gruppe']['auf einem Feld daneben']}.get(abstand,0)
    return toter.offen(jahr) and not schlechte_sicht and r.random()<w
def fern(r,jahr,toter):
    """Eine Gruppe weit weg auf derselben Route"""
    w=F['gruppen_weit_weg_auf_derselben_route'];return toter.offen(jahr) and r.random()<(w['liegt auf der Route'] if toter.auf_route else w['liegt daneben'])
if __name__=='__main__':
    r=random.Random(4);assert todesart('Lawine',False,False)=='verschwunden'
    for n,je in(('Normalweg, 20 Gruppen im Jahr',20),('große Wand, 1 Gruppe im Jahr',1),('abgelegen, alle 10 Jahre eine',.1)):
        Z={}
        for u in('abgestürzt','erschöpft','Spalte'):
            k=0
            for _ in range(2000):
                t=Toter(r,1970,u);k+=any(fern(r,j,t) for j in range(1971,2021) for _ in range(int(je)+(r.random()<je%1)))
            Z[u]=round(k/20)
        print('%-32s bis 2020 gefunden in %%:'%n,Z)
    t=Toter(r,1963,'erschöpft');print('ok')

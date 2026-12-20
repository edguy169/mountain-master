"""P257 und P307: Bis zu welcher Stufe bleibt der Partner ruhig, und wie wächst sein Vertrauen?"""
import json,os
G=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','partner.json'),encoding='utf8'))['gefahr'];V=G['vertrauen']
def charakter(eig):return G['ruhig_bis']+sum(e in G['plus'] for e in eig)-sum(e in G['minus'] for e in eig)
class Grenze:
    def __init__(s,eig=(),vorher=1):
        """vorher: höchste Stufe in den zwei Jahren, bevor man ein Paar wurde"""
        s.start=charakter(eig);s.oben=min(4,V['hoechstens']['normal']+s.start-G['ruhig_bis']);s.wert=max(s.start,min(vorher,s.oben));s.gut=0;s.letzter={}
    def ruhig(s,kind=False):return s.wert-(G['minus_kind_unter_6'] if kind else 0)
    def aerger(s,stufe,kind=False,monat=None):
        """monat: laufender Monat. Dieselbe oder eine kleinere Stufe regt ihn höchstens einmal in zwölf Monaten auf"""
        d=max(0,stufe-s.ruhig(kind))
        if not d:return 0
        if monat is not None:
            if any(k>=stufe and monat-m<G['dieselbe_stufe_hoechstens_einmal_in_monaten'] for k,m in s.letzter.items()):return 0
            s.letzter[stufe]=monat
        return G['darueber_sympathie'][min(d,3)-1]
    def heimgekommen(s,stufe,ehrlich=True,gesund=True,alle_leben=True,aufgeflogen=False,kind=False):
        if aufgeflogen or not gesund or not alle_leben:s.wert=s.start;s.gut=0;return
        if ehrlich and stufe>s.ruhig(kind):
            s.gut+=1
            if s.gut>=V['je_touren'] and s.wert<s.oben:s.wert+=V['dann_mehr'];s.gut=0
def leben(eig,vorher,stufe,je_jahr,jahre=10):
    """Sympathie nach jedem Jahr, wenn man je_jahr Touren dieser Stufe macht"""
    g=Grenze(eig,vorher);x=75;L=[]
    for m in range(jahre*12):
        x=min(80,x+1)
        if m%12<je_jahr:x-=g.aerger(stufe,monat=m);g.heimgekommen(stufe)
        if m%12==11:L.append(x)
        if x<45:return L+['denkt ans Gehen']
    return L
if __name__=='__main__':
    for n,e in(('normal',()),('ängstlich',('ängstlich',)),('abenteuerlustig',('abenteuerlustig',))):
        for v in(1,4):
            print('%-16s kannte einen mit Stufe %d, sechsmal im Jahr ohne Seil:'%(n,v),leben(e,v,4,6))
    assert 'denkt ans Gehen' not in leben((),4,4,6) and 'denkt ans Gehen' in leben(('ängstlich',),1,4,6)
    g=Grenze((),3);assert g.aerger(3)==0 and g.aerger(3,True)==5 and g.aerger(4)==5
    g.heimgekommen(3,gesund=False);assert g.aerger(3)==5
    assert Grenze(('abenteuerlustig',),4).aerger(4)==0 and Grenze(('waghalsig','furchtlos'),1).aerger(4)==0
    print('ok')

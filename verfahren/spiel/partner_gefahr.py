"""P257 und P307: Bis zu welcher Stufe bleibt der Partner ruhig, und wie wächst sein Vertrauen?"""
import json,os
G=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','partner.json'),encoding='utf8'))['gefahr'];V=G['vertrauen']
def charakter(eig):return G['ruhig_bis']+sum(e in G['plus'] for e in eig)-sum(e in G['minus'] for e in eig)
class Grenze:
    def __init__(s,eig=(),vorher=1):
        """vorher: höchste Stufe in den zwei Jahren, bevor man ein Paar wurde"""
        s.start=charakter(eig);s.wert=max(s.start,min(vorher,V['hoechstens_stufe']));s.gut=0
    def ruhig(s,kind=False):return s.wert-(G['minus_kind_unter_6'] if kind else 0)
    def aerger(s,stufe,kind=False):
        d=max(0,stufe-s.ruhig(kind));return G['darueber_sympathie'][min(d,3)-1] if d else 0
    def heimgekommen(s,stufe,ehrlich=True,gesund=True,alle_leben=True,aufgeflogen=False,kind=False):
        if aufgeflogen or not gesund or not alle_leben:s.wert=s.start;s.gut=0;return
        if ehrlich and stufe>s.ruhig(kind):
            s.gut+=1
            if s.gut>=V['je_touren'] and s.wert<V['hoechstens_stufe']:s.wert+=V['dann_mehr'];s.gut=0
if __name__=='__main__':
    for n,e in(('normal',()),('ängstlich',('ängstlich',)),('abenteuerlustig',('abenteuerlustig',))):
        for v in(1,3):
            g=Grenze(e,v);L=[]
            for j in range(8):L.append(-g.aerger(3));g.heimgekommen(3)
            print('%-16s kannte einen mit Stufe %d, jedes Jahr eine gefährliche Tour:'%(n,v),L)
    g=Grenze((),3);assert g.aerger(3)==0 and g.aerger(3,True)==5 and g.aerger(4)==5
    g.heimgekommen(3,gesund=False);assert g.aerger(3)==5
    g=Grenze(('waghalsig','furchtlos'),1);assert g.aerger(4)==0
    print('ok')

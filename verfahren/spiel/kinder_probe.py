"""Probe: eigenen Kindern das Klettern beibringen (P200)."""
import json,pathlib
D=json.loads((pathlib.Path(__file__).parents[2]/'daten/kinder_klettern.json').read_text());C=D['chance_mit_18']
def chance(stufen,eigenschaften=(),gezwungen=0,talent='Normal'):
    e=set(eigenschaften)
    if talent=='Niedrig' or e&set(C['nie']):return 0
    je=C['je_stufe_abenteuerlustig'] if 'Abenteuerlustig' in e else C['je_stufe']
    je+=C['je_stufe_bonus']*min(len(e&set(C['bonus'])),C['bonus_hoechstens'])+C['je_stufe_abzug']*len(e&set(C['abzug']))
    return round(min(1,max(0,C['nie_mitgenommen']+max(0,je)*stufen+C['gezwungen_je_tour']*gezwungen)),2)
def naechste_stufe(geschafft,alter):
    """Stufen gehen nur der Reihe nach, jede ab ihrem Alter."""
    return geschafft if geschafft<len(D['stufen']) and alter>=D['stufen'][geschafft]['ab'] else None
def gemeinsam(kinder):
    """kinder = [(geschafft, alter)]. Man macht, was für das Kind mit der niedrigsten Stufe passt."""
    s=[naechste_stufe(g,a) for g,a in kinder]
    return None if all(x is None for x in s) else min(x if x is not None else g-1 for x,(g,a) in zip(s,kinder))
if __name__=='__main__':
    for e in((),('Abenteuerlustig',),('Ehrgeizig',),('Ehrgeizig','Furchtlos'),('Leicht entmutigt',),('Ängstlich',),('Ängstlich','Abenteuerlustig')):
        print(e or 'nichts davon',[chance(n,e) for n in range(6)])
    assert naechste_stufe(1,8) is None and naechste_stufe(1,11)==1 and naechste_stufe(5,17) is None
    print('Kinder mit 7, 10 und 12 zusammen:',D['stufen'][gemeinsam([(0,7),(1,10),(2,12)])]['was'])

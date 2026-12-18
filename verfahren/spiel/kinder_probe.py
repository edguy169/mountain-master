"""Probe: eigenen Kindern das Klettern beibringen (P200)."""
import json,pathlib
D=json.loads((pathlib.Path(__file__).parents[2]/'daten/kinder_klettern.json').read_text());C=D['chance_mit_18']
def chance(stufen,passend,unpassend=0,gezwungen=0,talent='Normal'):
    if talent=='Niedrig':return 0
    je=max(0,C['je_stufe']+C['je_stufe_und_passender_eigenschaft']*min(passend,C['passende_hoechstens'])+C['je_stufe_und_unpassender_eigenschaft']*unpassend)
    return round(max(0,C['grund']+je*stufen+C['gezwungen_je_tour']*gezwungen),2)
def naechste_stufe(geschafft,alter):
    """Stufen gehen nur der Reihe nach, jede ab ihrem Alter."""
    return geschafft if geschafft<len(D['stufen']) and alter>=D['stufen'][geschafft]['ab'] else None
def gemeinsam(kinder):
    """kinder = [(geschafft, alter)]. Man macht, was für das Kind mit der niedrigsten Stufe passt."""
    s=[naechste_stufe(g,a) for g,a in kinder]
    return None if all(x is None for x in s) else min(x if x is not None else g-1 for x,(g,a) in zip(s,kinder))
if __name__=='__main__':
    for t,a in(('nie mitgenommen, passt gut',(0,2)),('alle Stufen, passt gut',(5,2)),('alle Stufen, weder noch',(5,0)),('zwei Stufen, passt etwas',(2,1)),('alle Stufen, ängstlich',(5,0,1)),('alle Stufen, ängstlich, dreimal gezwungen',(5,0,1,3))):print(t,chance(*a))
    assert naechste_stufe(1,8) is None and naechste_stufe(1,11)==1 and naechste_stufe(5,17) is None
    print('Kinder mit 7, 10 und 12 zusammen:',D['stufen'][gemeinsam([(0,7),(1,10),(2,12)])]['was'])

"""Probe zu P252: Welche Stiftung kann ein Team fragen, und was bekommt es?"""
import json, os, sys
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from ziele_probe import schritte
S=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','geld_auftreiben.json')))['stiftungen']
def passt(fokus,t):
    if fokus=='Talente':return sum(a<S['talente']['unter_jahren'] for _,a in t['team'])>=len(t['team'])*S['talente']['anteil_im_team']
    return fokus in t['ziel']
def antwort(land,t):
    "None = Ja, sonst der Grund für das Nein"
    if land not in{l for l,_ in t['team']}:return 'niemand aus dem Land'
    if not passt(S['laender'][land],t):return 'passt nicht zum Fokus'
    if t.get('bezahlt'):return 'Verein oder Staat bezahlt schon'
    # Sie kennt nur die Chronik: schwerste Stufe, höchster Punkt. Für jeden die Schritte (P216), der Beste zählt
    if min(schritte(*c,*t['berg'][:2],t['berg'][2] if c[1]<6000 else 0,t['berg'][3]) for c in t['chronik'])>=S['nein']['zu_weit_ab_schritten']:return 'zu weit weg von allem, was sie bisher gemacht haben'
def anteil(beantragt):lo,hi=S['anteil'];return min(hi,max(lo,S['budget_im_jahr']/2/beantragt))
def zuschuss(kosten,beantragt):return round(min(S['hoechstens'],kosten*anteil(beantragt)))
if __name__=='__main__':
    A=[(6,4800)];H=[(6,7050)]                                     # nur Alpen oder schon auf einem 7.000er
    T={'Vier Deutsche, 30 Jahre, neue Route':dict(team=[('Deutschland',30)]*4,ziel=['Neues'],chronik=A,berg=(6,7200,1,True)),
       'Drei Deutsche und ein Österreicher, neue Route am 7.000er, kennen nur die Alpen':dict(team=[('Deutschland',30)]*3+[('Österreich',30)],ziel=['Neues'],chronik=A,berg=(6,7200,1,True)),
       'Zwei Spanier und ein Schweizer, 7.000er':dict(team=[('Spanien',28)]*2+[('Schweiz',35)],ziel=['Höhe'],chronik=A,berg=(6,7200,1,False)),
       'Dieselben Österreicher, neue Linie am Everest':dict(team=[('Österreich',30)]*4,ziel=['Neues'],chronik=A,berg=(7,8849,1,True)),
       'Neue Linie am Everest, waren schon auf einem 7.000er':dict(team=[('Österreich',30)]*4,ziel=['Neues'],chronik=H,berg=(7,8849,1,True))}
    for n,t in T.items():
        a={l:antwort(l,t) or 'Ja' for l in S['laender'] if l in{x for x,_ in t['team']}};print(n,a)
    for b in(40000,150000,400000):print('Alle wollen zusammen',b,'M: 7.000er für 13.500 M bekommt',zuschuss(13500,b),'Everest für 127.000 M',zuschuss(127000,b))
    assert [antwort('Österreich',t) is None for t in T.values()]==[False,True,False,False,True] and antwort('Deutschland',T['Vier Deutsche, 30 Jahre, neue Route'])

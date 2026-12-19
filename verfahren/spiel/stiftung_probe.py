"""Probe zu P252: Welche Stiftung kann ein Team fragen, und was bekommt es?"""
import json, os
S=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','daten','geld_auftreiben.json')))['stiftungen']
def passt(fokus,t):
    if fokus=='Talente':return sum(a<S['talente']['unter_jahren'] for _,a in t['team'])>=len(t['team'])*S['talente']['anteil_im_team']
    return fokus in t['ziel']
def antwort(land,t):
    "None = Ja, sonst der Grund für das Nein"
    if land not in{l for l,_ in t['team']}:return 'niemand aus dem Land'
    if not passt(S['laender'][land],t):return 'passt nicht zum Fokus'
    if t.get('bezahlt'):return 'Verein oder Staat bezahlt schon'
    if t['stelle']-t['bester']>=S['nein']['zu_schwer_punkte_ueber_dem_besten']:return 'zu schwer für das Team'
def anteil(beantragt):lo,hi=S['anteil'];return min(hi,max(lo,S['budget_im_jahr']/2/beantragt))
def zuschuss(kosten,beantragt):return round(min(S['hoechstens'],kosten*anteil(beantragt)))
if __name__=='__main__':
    T={'Vier Deutsche, 30 Jahre, neue Route':dict(team=[('Deutschland',30)]*4,ziel=['Neues'],stelle=6,bester=6),
       'Drei Deutsche und ein Österreicher, neue Route':dict(team=[('Deutschland',30)]*3+[('Österreich',30)],ziel=['Neues'],stelle=6,bester=6),
       'Zwei Spanier und ein Schweizer, 7.000er':dict(team=[('Spanien',28)]*2+[('Schweiz',35)],ziel=['Höhe'],stelle=5,bester=6),
       'Vier junge Franzosen, viel zu schwer':dict(team=[('Frankreich',21)]*4,ziel=['Große Wände'],stelle=9,bester=6)}
    for n,t in T.items():
        a={l:antwort(l,t) or 'Ja' for l in S['laender'] if l in{x for x,_ in t['team']}};print(n,a)
    for b in(40000,150000,400000):print('Alle wollen zusammen',b,'M: 7.000er für 13.500 M bekommt',zuschuss(13500,b),'Everest für 127.000 M',zuschuss(127000,b))
    assert antwort('Österreich',T['Drei Deutsche und ein Österreicher, neue Route']) is None and antwort('Deutschland',T['Vier Deutsche, 30 Jahre, neue Route'])

"""Wann ein anderer bei einer Einladung Ja sagt (P298)."""
import json,os,random
import entscheiden as E, eigenschaften_probe as P
H=os.path.dirname(os.path.abspath(__file__));D=json.load(open(os.path.join(H,'../../daten/einladung.json'),encoding='utf8'));G=D['gruende']
U=str.maketrans({'ä':'ae','ö':'oe','ü':'ue','ß':'ss',' ':'_'})
def person(r):
    s,e=P.kletterer(r,'Westeuropa');v={x[4:] for x in e if x.startswith('Mag ')};return E.Person('x',{x.lower().translate(U) for x in e}),v,{x for x in e if x.startswith('Macht ')}
def antwort(p,mag,tour,gefahr,vertrauen,sympathie,ziel=None,summe=None,expedition=False,fuer_grosses_ziel=False,passt=True,macht_nicht=False):
    """tour: Vorlieben, die sie trifft. ziel: 'gross' oder 'traum', wenn sie das für ihn ist. summe: sein Können minus schwerste Stelle."""
    if macht_nicht or not passt:return 'geht nicht',None
    if vertrauen<D['vertrauen_ab']:return 'traut dem Leiter nicht',None
    gr=[]
    if ziel:gr.append(('ziel',ziel))
    if mag&set(tour):gr.append(('mag','normal'))
    if sympathie>=G['freund']['sympathie_ab']:gr.append(('freund','normal'))
    if (fuer_grosses_ziel or (summe is not None and summe<=G['training']['hoechstens_leichter'])) and not(expedition and not fuer_grosses_ziel):gr.append(('training','training'))
    if not gr:return 'keine Lust, nur gegen Geld',None
    for g,z in gr:
        if gefahr<=E.grenze(p,z):return 'ja',g
    return 'zu gefährlich',None
if __name__=='__main__':
    r=random.Random(7);L=[person(r) for _ in range(5000)]
    F=[('Wochenende, so schwer wie sein Können, Bekannter',dict(tour=(),gefahr=18,vertrauen=50,sympathie=52,summe=0)),
       ('Dasselbe, zwei Punkte zu leicht für ihn',dict(tour=(),gefahr=12,vertrauen=50,sympathie=52,summe=2)),
       ('Dasselbe, aber ein Freund fragt',dict(tour=(),gefahr=12,vertrauen=60,sympathie=60,summe=2)),
       ('Neue Route in den Alpen, Gefahr 35, Bekannter',dict(tour=('neue Routen','Alpen'),gefahr=35,vertrauen=50,sympathie=52,summe=0)),
       ('Dieselbe, ein Freund fragt',dict(tour=('neue Routen','Alpen'),gefahr=35,vertrauen=60,sympathie=60,summe=0)),
       ('Belagerung am 7.000er, Gefahr 35, Fremder leitet',dict(tour=('Belagerung','große Höhe','Himalaya'),gefahr=35,vertrauen=50,sympathie=50,expedition=True)),
       ('Dieselbe, es ist sein großes Projekt',dict(tour=('Belagerung','große Höhe','Himalaya'),gefahr=35,vertrauen=50,sympathie=50,expedition=True,ziel='gross')),
       ('Dieselbe, er traut dem Leiter nicht',dict(tour=('Belagerung','große Höhe','Himalaya'),gefahr=35,vertrauen=35,sympathie=50,expedition=True,ziel='gross'))]
    W=[]
    for n,k in F:
        a=[antwort(p,m,**k)[0] for p,m,_ in L];W.append(sum(x=='ja' for x in a)/len(a));print(f'{n:52s}',{x:f'{100*a.count(x)/len(a):.0f} %' for x in sorted(set(a))})
    assert W[0]>.8 and W[1]==0 and W[2]>.95 and W[4]>W[3] and W[6]>W[5] and W[7]==0
    print('ok')
